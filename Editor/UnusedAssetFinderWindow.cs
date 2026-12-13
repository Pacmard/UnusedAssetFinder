using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Pacmard.UnusedAssetFinder
{
    public class UnusedAssetFinderWindow : EditorWindow
    {
        private class Entry
        {
            public string Path;
            public string Name;
            public string Folder;
            public string TypeName;
            public string PathLabel; // path + optional script-usage warning, precomputed
            public long Size;
            public bool Risky;       // lives where scripts commonly load assets by name
            public bool Selected;
        }

        // One flattened row of the virtualized list: a header (type group or folder) or an entry.
        private class Row
        {
            public Entry Entry;        // null for a header
            public string Key;         // foldout state key
            public string Label;
            public int Depth;
            public bool DefaultOpen;
            public bool SelectsRisky;  // header checkbox also ticks risky entries
            public int Start, End;     // header: range of its entries in _ordered
            public float Height;
        }

        private class FolderNode
        {
            public string Name;
            public string Path;
            public readonly Dictionary<string, FolderNode> Children = new Dictionary<string, FolderNode>();
            public readonly List<Entry> Entries = new List<Entry>();
            public int Count;
            public long Size;
        }

        // Stored in <project>/UserSettings so the settings travel with the project folder and
        // survive domain reloads, editor restarts and moving the project to another path.
        [Serializable]
        private class Settings
        {
            public List<string> excludeFolders = new List<string>();
            public bool treatPrefabsAsUsed = true;
            public int kinds = (int)(AssetKinds.Materials | AssetKinds.Textures);
            public bool deleteToRecycleBin;
            public bool removeEmptyFolders = true;
            public bool folderView;
            public bool sortBySize;
        }

        private const float RowHeight = 34f;
        private const float HeaderHeight = 20f;
        private const float IndentWidth = 14f;
        private const string Title = "Unused Asset Finder";
        private const string RiskyGroupKey = "type:!risky";
        private const long LargeBackupBytes = 1L << 30;

        // Folders whose assets are commonly loaded by scripts or the editor rather than referenced.
        private static readonly string[] ScriptUsedFolders =
            { "/Editor/", "/Resources/", "/Editor Default Resources/", "/Gizmos/" };

        // Same order as the AssetKinds bits.
        private static string[] KindNames()
        {
            return new[]
            {
                L.T("Materials"), L.T("Textures"), L.T("Models"), L.T("Meshes"), L.T("Animations"), L.T("Audio"), L.T("Prefabs"),
            };
        }

        private static GUIStyle _sizeStyle;

        private readonly List<Entry> _entries = new List<Entry>();
        private readonly List<string> _warnings = new List<string>();
        private readonly Dictionary<string, bool> _foldouts = new Dictionary<string, bool>();
        private readonly Dictionary<string, int> _folderTotals = new Dictionary<string, int>();
        private Settings _settings = new Settings();

        // Rebuilt only when data/search/foldouts change; only rows inside the scroll viewport
        // are drawn. Projects can easily have 30k+ unused entries — laying them all out with
        // GUILayout every repaint is what made the naive version crawl.
        private readonly List<Row> _rows = new List<Row>();
        private readonly List<Entry> _ordered = new List<Entry>(); // filtered entries in display order

        // Scan results are not serializable, so they do not survive a domain reload (script
        // recompile, entering Play Mode). Unity would still restore the plain fields below,
        // leaving a "scanned" window with an empty list — [NonSerialized] resets them together.
        [NonSerialized] private float[] _rowOffsets = { 0f };
        [NonSerialized] private bool _rowsDirty;
        [NonSerialized] private Vector2 _scroll;
        [NonSerialized] private bool _hasScanned;
        [NonSerialized] private AssetUsageScanner.Result _result;
        [NonSerialized] private string _scannedSettingsKey;
        [NonSerialized] private string _summary = "";
        [NonSerialized] private string _notice;         // outcome of the last delete/restore
        [NonSerialized] private string _blockingError;  // set when the scan was incomplete: deletion is unsafe
        [NonSerialized] private bool _stale;            // the project changed after the scan: deletion is unsafe
        [NonSerialized] private bool _ownChange;        // the tool itself is scanning or deleting right now
        [NonSerialized] private int _missingScripts;
        [NonSerialized] private bool _missingScriptsAcknowledged;
        [NonSerialized] private string _search = "";
        [NonSerialized] private int _sceneCount;
        [NonSerialized] private int _totalCandidates;
        [NonSerialized] private bool _showSettings = true;
        [NonSerialized] private Object _whyObject;
        [NonSerialized] private string _whyText;
        [NonSerialized] private int _backupCount;
        [NonSerialized] private long _backupBytes;
        [NonSerialized] private int _prefabOnlyCount;   // kept only by prefabs that are in no scene
        [NonSerialized] private long _prefabOnlyBytes;

        private static string ProjectRoot => AssetBackup.ProjectRoot;
        private static string SettingsPath => Path.Combine(ProjectRoot, "UserSettings", "UnusedAssetFinder.json");

        [MenuItem("Tools/Unused Asset Finder/Unused Assets", priority = 0)]
        public static void Open()
        {
            var window = GetWindow<UnusedAssetFinderWindow>();
            window.titleContent = new GUIContent(Title);
            window.minSize = new Vector2(560, 480);
            window.Show();
        }

        private void OnEnable()
        {
            LoadSettings();
            RefreshBackupInfo();
            EditorApplication.projectChanged += MarkStale;
            EditorSceneManager.sceneSaved += OnSceneChanged;
            EditorSceneManager.sceneDirtied += OnSceneChanged;
        }

        private void OnDisable()
        {
            EditorApplication.projectChanged -= MarkStale;
            EditorSceneManager.sceneSaved -= OnSceneChanged;
            EditorSceneManager.sceneDirtied -= OnSceneChanged;
        }

        // Backups can be deleted in the file manager while the window is open.
        private void OnFocus() => RefreshBackupInfo();

        private void OnSceneChanged(Scene scene) => MarkStale();

        // A list computed before the project changed may name assets that are in use by now.
        // Unity raises these events synchronously, inside the call that causes the change, so a
        // plain flag held for the duration of our own scan/deletion is enough to tell them apart.
        private void MarkStale()
        {
            if (_ownChange || !_hasScanned || _stale) return;
            _stale = true;
            Repaint();
        }

        private void LoadSettings()
        {
            _settings = new Settings();
            try
            {
                if (File.Exists(SettingsPath))
                {
                    JsonUtility.FromJsonOverwrite(File.ReadAllText(SettingsPath), _settings);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"{Title}: could not read {SettingsPath}: {e.Message}");
            }
            if (_settings.excludeFolders == null) _settings.excludeFolders = new List<string>();
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
                File.WriteAllText(SettingsPath, JsonUtility.ToJson(_settings, true));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"{Title}: could not save {SettingsPath}: {e.Message}");
            }
        }

        private void RefreshBackupInfo()
        {
            try
            {
                var sessions = AssetBackup.ListSessions();
                _backupCount = sessions.Count;
                _backupBytes = sessions.Sum(s => s.SizeBytes);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"{Title}: could not read the backup folder: {e.Message}");
            }
        }

        // Everything that changes what a scan reports. Compared with the value at scan time
        // to tell the user when the list no longer matches the settings on screen.
        private string ScanSettingsKey()
        {
            return _settings.kinds + "|" + _settings.treatPrefabsAsUsed + "|" + string.Join(";", _settings.excludeFolders);
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                L.T("Finds asset files that nothing uses: no scene in Assets, no prefab (option below), no project setting, no asset in a Resources folder, no AssetBundle or Addressables entry. References are followed through materials, animations and components of any package (VRChat SDK, VRCFury, Modular Avatar), including asset GUIDs and paths stored as text.") +
                "\n" +
                L.T("Not tracked: assets that only code refers to. Add such folders to the exclusion list."),
                MessageType.Info);

            using (new EditorGUILayout.HorizontalScope())
            {
                _showSettings = EditorGUILayout.Foldout(_showSettings, L.T("Settings"), true);
                GUILayout.FlexibleSpace();
                EditorHelpers.DrawLanguagePopup(GUILayout.Width(110));
            }
            if (_showSettings) DrawSettings();

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(_hasScanned ? L.T("Rescan Project") : L.T("Scan Project"), GUILayout.Height(30)))
                {
                    RunScan();
                    GUIUtility.ExitGUI();
                }
                if (GUILayout.Button(L.T("Backups…"), GUILayout.Height(30), GUILayout.Width(130)))
                {
                    ShowBackupMenu();
                }
                if (GUILayout.Button(L.T("Clean Import Cache…"), GUILayout.Height(30), GUILayout.Width(170)))
                {
                    ImportCacheCleaner.Run();
                    GUIUtility.ExitGUI();
                }
            }

            if (_backupBytes >= LargeBackupBytes)
            {
                EditorGUILayout.HelpBox(
                    L.F("The backup folder holds {0} in {1} backup(s). Delete the ones you no longer need via 'Backups…'.",
                        EditorUtility.FormatBytes(_backupBytes), _backupCount),
                    MessageType.Warning);
            }

            if (!string.IsNullOrEmpty(_summary))
            {
                EditorGUILayout.HelpBox(_summary, MessageType.None);
            }

            if (_prefabOnlyCount > 0 && _result != null)
            {
                // Projects full of imported outfits keep most of their weight here: every
                // package ships prefabs, and those prefabs hold its materials and textures.
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.HelpBox(
                        L.F("{0} more file(s), {1}, are needed only by prefabs that are not placed in any scene. They are not listed because every prefab is treated as used.",
                            _prefabOnlyCount, EditorUtility.FormatBytes(_prefabOnlyBytes)),
                        MessageType.Info);

                    var label = new GUIContent(L.T("List them too"));
                    if (GUILayout.Button(label, GUILayout.Width(GUI.skin.button.CalcSize(label).x + 12f), GUILayout.Height(38)))
                    {
                        ListPrefabOnlyAssets();
                        GUIUtility.ExitGUI();
                    }
                }
            }

            if (!string.IsNullOrEmpty(_notice))
            {
                EditorGUILayout.HelpBox(_notice, MessageType.Info);
            }

            if (!string.IsNullOrEmpty(_blockingError))
            {
                EditorGUILayout.HelpBox(_blockingError, MessageType.Error);
            }

            if (_stale)
            {
                EditorGUILayout.HelpBox(
                    L.T("The project or a scene changed after this scan, so the list may name assets that are in use now. Rescan before deleting."),
                    MessageType.Error);
            }
            else if (_hasScanned && _scannedSettingsKey != ScanSettingsKey())
            {
                EditorGUILayout.HelpBox(L.T("The settings changed after this scan. Rescan to apply them."), MessageType.Info);
            }

            foreach (var warning in _warnings)
            {
                EditorGUILayout.HelpBox(warning, MessageType.Warning);
            }

            if (!_hasScanned) return;

            DrawWhyUsed();

            EditorGUILayout.Space();
            if (_rowsDirty) RebuildRows();
            DrawToolbar();
            DrawList();
            DrawDeleteArea();
        }

        // ------------------------------------------------------------------ settings

        private void DrawSettings()
        {
            DrawExcludeFolders();

            EditorGUI.BeginChangeCheck();

            var labelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = EditorHelpers.LabelWidth(L.T("Asset types to check"), L.T("When deleting"));

            var kinds = EditorGUILayout.MaskField(
                new GUIContent(L.T("Asset types to check"), L.T("Which kinds of files may be listed as unused.")),
                _settings.kinds, KindNames());

            var prefabs = EditorGUILayout.ToggleLeft(
                new GUIContent(L.T("Treat every prefab, and everything it references, as used (recommended)"),
                    L.T("When off, assets used only by prefabs that are not placed in any scene are listed as unused.")),
                _settings.treatPrefabsAsUsed);

            var deleteMode = EditorGUILayout.Popup(
                new GUIContent(L.T("When deleting"),
                    L.T("The backup folder keeps .meta files, so restored assets keep their GUIDs and references.")),
                _settings.deleteToRecycleBin ? 1 : 0,
                new[] { L.F("Move to {0} (restorable)", AssetBackup.FolderName), L.T("Move to Recycle Bin") });

            var removeEmpty = EditorGUILayout.ToggleLeft(L.T("Remove folders left empty"), _settings.removeEmptyFolders);

            EditorGUIUtility.labelWidth = labelWidth;

            if (EditorGUI.EndChangeCheck())
            {
                _settings.kinds = kinds;
                _settings.treatPrefabsAsUsed = prefabs;
                _settings.deleteToRecycleBin = deleteMode == 1;
                _settings.removeEmptyFolders = removeEmpty;
                SaveSettings();
            }
        }

        private static bool IsMissingFolder(string folder)
        {
            var normalized = AssetUsageScanner.NormalizeFolder(folder);
            return normalized.Length > 0 && !AssetDatabase.IsValidFolder(normalized);
        }

        private void DrawExcludeFolders()
        {
            var folders = _settings.excludeFolders;
            EditorGUILayout.LabelField(L.T("Excluded folders (e.g. shader libraries with bundled default textures)"), EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope("box"))
            {
                for (int i = 0; i < folders.Count; i++)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUI.BeginChangeCheck();
                        folders[i] = EditorGUILayout.TextField(folders[i]);
                        if (EditorGUI.EndChangeCheck()) SaveSettings();

                        // A mistyped folder excludes nothing, silently.
                        if (IsMissingFolder(folders[i]))
                        {
                            GUILayout.Label(
                                new GUIContent(L.T("⚠ not found"), L.T("No such folder in this project (expected e.g. Assets/Shaders). It excludes nothing.")),
                                EditorStyles.miniLabel, GUILayout.Width(90));
                        }

                        if (GUILayout.Button("×", GUILayout.Width(24)))
                        {
                            folders.RemoveAt(i);
                            SaveSettings();
                            GUIUtility.ExitGUI();
                        }
                    }
                }

                if (GUILayout.Button(L.T("+ Add Folder")))
                {
                    var folder = EditorUtility.OpenFolderPanel(L.T("Select folder to exclude"), Application.dataPath, "");
                    if (!string.IsNullOrEmpty(folder))
                    {
                        var projectRoot = ProjectRoot.Replace('\\', '/').TrimEnd('/');
                        folder = folder.Replace('\\', '/').TrimEnd('/');
                        // Compare with the trailing slash: "C:/Proj2" must not match project "C:/Proj".
                        if (folder.StartsWith(projectRoot + "/", StringComparison.OrdinalIgnoreCase))
                        {
                            var relative = folder.Substring(projectRoot.Length + 1);
                            if (!folders.Any(f => string.Equals(f, relative, StringComparison.OrdinalIgnoreCase)))
                            {
                                folders.Add(relative);
                                SaveSettings();
                            }
                        }
                        else
                        {
                            EditorUtility.DisplayDialog(Title, L.T("The folder must be inside the current project."), L.T("OK"));
                        }
                    }
                    GUIUtility.ExitGUI();
                }
            }
        }

        // ------------------------------------------------------------------ scan

        private void RunScan()
        {
            if (!EditorHelpers.ReadyToScan(Title)) return;

            _entries.Clear();
            _warnings.Clear();
            _folderTotals.Clear();
            _result = null;
            _blockingError = null;
            _notice = null;
            _summary = "";
            _whyText = null;
            _hasScanned = false; // stays false if the scan throws, instead of showing an empty list
            _stale = false;
            _missingScriptsAcknowledged = false;
            _prefabOnlyCount = 0;
            _prefabOnlyBytes = 0;
            _rowsDirty = true;

            AssetUsageScanner.Result result;
            _ownChange = true;
            try
            {
                result = AssetUsageScanner.Scan(new AssetUsageScanner.Options
                {
                    ExcludeFolders = _settings.excludeFolders,
                    TreatPrefabsAsUsed = _settings.treatPrefabsAsUsed,
                    Kinds = (AssetKinds)_settings.kinds,
                    OnProgress = EditorHelpers.CancelableProgress(Title),
                });
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                _blockingError = L.F("The scan failed: {0} See the Console for details.", e.Message);
                return;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                _ownChange = false;
            }

            _result = result;
            _scannedSettingsKey = ScanSettingsKey();
            _warnings.AddRange(result.Warnings);
            _blockingError = result.BlockingError;
            _missingScripts = result.MissingScriptCount;

            var missingFolders = _settings.excludeFolders.Where(IsMissingFolder).ToList();
            if (missingFolders.Count > 0)
            {
                _warnings.Add(L.F("These excluded folders do not exist and excluded nothing: {0}",
                    string.Join(", ", missingFolders.Select(f => $"'{f}'"))));
            }

            AddEntries(result.Unused);
            foreach (var item in result.Unused) CountInFolders(item.Path, 1);
            foreach (var path in result.UsedCandidatePaths) CountInFolders(path, 1);

            _prefabOnlyCount = result.UsedOnlyByUnplacedPrefabs.Count;
            _prefabOnlyBytes = result.UsedOnlyByUnplacedPrefabs.Sum(item => FileSize(item.Path));

            _hasScanned = true;
            _sceneCount = result.ScannedScenePaths.Count;
            _totalCandidates = result.TotalCandidates;
            _scroll = Vector2.zero;
            _rowsDirty = true;
            UpdateSummary();
            UpdateWhyUsed();
        }

        private void AddEntries(IEnumerable<AssetUsageScanner.UnusedItem> items)
        {
            var riskySuffix = "  " + L.T("⚠ may be used by scripts");
            foreach (var item in items)
            {
                var risky = ScriptUsedFolders.Any(f => item.Path.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0);
                _entries.Add(new Entry
                {
                    Path = item.Path,
                    Name = Path.GetFileNameWithoutExtension(item.Path),
                    Folder = FolderOf(item.Path),
                    TypeName = item.TypeName,
                    PathLabel = risky ? item.Path + riskySuffix : item.Path,
                    Size = FileSize(item.Path),
                    Risky = risky,
                });
            }
        }

        // Switches to "prefabs count only when placed in a scene" using the scan already
        // made: the files kept only by unplaced prefabs join the list.
        private void ListPrefabOnlyAssets()
        {
            var items = _result.UsedOnlyByUnplacedPrefabs.ToList();
            _result.StopCountingUnplacedPrefabs();

            _settings.treatPrefabsAsUsed = false;
            SaveSettings();
            _scannedSettingsKey = ScanSettingsKey();

            // Already counted in the folder totals, as files in use.
            AddEntries(items);
            _prefabOnlyCount = 0;
            _prefabOnlyBytes = 0;
            _rowsDirty = true;
            UpdateSummary();
            UpdateWhyUsed();
        }

        private static string FolderOf(string assetPath)
        {
            var slash = assetPath.LastIndexOf('/');
            return slash < 0 ? "" : assetPath.Substring(0, slash);
        }

        private static long FileSize(string assetPath)
        {
            try
            {
                return new FileInfo(Path.Combine(ProjectRoot, assetPath)).Length;
            }
            catch
            {
                return 0;
            }
        }

        // Per-folder totals of checked files (used and unused), counted in every ancestor folder.
        private void CountInFolders(string assetPath, int delta)
        {
            for (var folder = FolderOf(assetPath); folder.Length > 0; folder = FolderOf(folder))
            {
                _folderTotals.TryGetValue(folder, out var count);
                _folderTotals[folder] = count + delta;
            }
        }

        private void UpdateSummary()
        {
            _summary = L.F("Scenes scanned: {0}. Files checked: {1}. Used: {2}. Unused: {3} ({4}).",
                _sceneCount, _totalCandidates, _totalCandidates - _entries.Count, _entries.Count,
                EditorUtility.FormatBytes(_entries.Sum(e => e.Size)));
        }

        // ------------------------------------------------------------------ why is it used

        private void DrawWhyUsed()
        {
            EditorGUI.BeginChangeCheck();
            _whyObject = EditorGUILayout.ObjectField(
                new GUIContent(L.T("Why is it used?"), L.T("Drop any asset here to see what keeps it out of the list.")),
                _whyObject, typeof(Object), false);
            if (EditorGUI.EndChangeCheck()) UpdateWhyUsed();

            if (!string.IsNullOrEmpty(_whyText))
            {
                EditorGUILayout.HelpBox(_whyText, MessageType.None);
            }
        }

        private void UpdateWhyUsed()
        {
            _whyText = null;
            if (_whyObject == null || _result == null) return;

            var path = AssetDatabase.GetAssetPath(_whyObject);
            if (string.IsNullOrEmpty(path)) return;

            var explanation = _result.Explain(path);
            if (explanation == null)
            {
                _whyText = path + "\n" + (_entries.Any(e => e.Path == path)
                    ? L.T("Nothing uses it: it is in the list below.")
                    : L.T("The last scan found nothing that uses it."));
                return;
            }

            var text = new StringBuilder(path);
            foreach (var link in explanation.Chain) text.Append("\n  ").Append(L.F("← used by {0}", link));
            text.Append("\n  ").Append(L.F("Reason: {0}", explanation.Root ?? L.T("a reference the scan did not record")));
            _whyText = text.ToString();
        }

        // ------------------------------------------------------------------ list model

        private bool IsOpen(string key, bool defaultOpen)
        {
            return _foldouts.TryGetValue(key, out var open) ? open : defaultOpen;
        }

        private int CompareEntries(Entry a, Entry b)
        {
            if (_settings.sortBySize && a.Size != b.Size) return b.Size.CompareTo(a.Size);
            return string.Compare(a.Path, b.Path, StringComparison.Ordinal);
        }

        private void RebuildRows()
        {
            _rowsDirty = false;
            _rows.Clear();
            _ordered.Clear();

            var filtered = new List<Entry>();
            foreach (var e in _entries)
            {
                if (!string.IsNullOrEmpty(_search) &&
                    e.Path.IndexOf(_search, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    // Entries hidden by the search must not be deleted along with the visible ones.
                    e.Selected = false;
                    continue;
                }
                filtered.Add(e);
            }

            if (_settings.folderView) BuildFolderRows(filtered);
            else BuildTypeRows(filtered);

            _rowOffsets = new float[_rows.Count + 1];
            float y = 0f;
            for (int r = 0; r < _rows.Count; r++)
            {
                _rowOffsets[r] = y;
                y += _rows[r].Height;
            }
            _rowOffsets[_rows.Count] = y;
        }

        private void BuildTypeRows(List<Entry> filtered)
        {
            var groups = filtered.Where(e => !e.Risky)
                .GroupBy(e => e.TypeName)
                .Select(g => new { Name = g.Key, Entries = g.ToList(), Size = g.Sum(e => e.Size) });
            groups = _settings.sortBySize
                ? groups.OrderByDescending(g => g.Size).ThenBy(g => g.Name, StringComparer.Ordinal)
                : groups.OrderBy(g => g.Name, StringComparer.Ordinal);

            foreach (var group in groups)
            {
                AddGroup("type:" + group.Name,
                    $"{group.Name} ({group.Entries.Count}, {EditorUtility.FormatBytes(group.Size)})",
                    group.Entries, selectsRisky: false);
            }

            // Kept apart, and skipped by Select All: only a look at the project's scripts can
            // tell whether one of these is loaded by name.
            var risky = filtered.Where(e => e.Risky).ToList();
            if (risky.Count > 0)
            {
                AddGroup(RiskyGroupKey,
                    L.F("⚠ May be used by scripts — not included in Select All ({0}, {1})",
                        risky.Count, EditorUtility.FormatBytes(risky.Sum(e => e.Size))),
                    risky, selectsRisky: true);
            }
        }

        private void AddGroup(string key, string label, List<Entry> entries, bool selectsRisky)
        {
            entries.Sort(CompareEntries);
            var header = new Row
            {
                Key = key, Label = label, DefaultOpen = true, SelectsRisky = selectsRisky,
                Height = HeaderHeight, Start = _ordered.Count,
            };
            _rows.Add(header);
            _ordered.AddRange(entries);
            header.End = _ordered.Count;

            if (!IsOpen(key, true)) return;
            foreach (var e in entries) _rows.Add(new Row { Entry = e, Height = RowHeight });
        }

        private void BuildFolderRows(List<Entry> filtered)
        {
            var root = new FolderNode { Name = "", Path = "" };
            foreach (var e in filtered)
            {
                var node = root;
                var path = "";
                foreach (var part in e.Folder.Split('/'))
                {
                    path = path.Length == 0 ? part : path + "/" + part;
                    if (!node.Children.TryGetValue(part, out var child))
                    {
                        child = new FolderNode { Name = part, Path = path };
                        node.Children.Add(part, child);
                    }
                    child.Count++;
                    child.Size += e.Size;
                    node = child;
                }
                node.Entries.Add(e);
            }

            foreach (var child in SortedChildren(root)) EmitFolder(child, 0, true);
        }

        private IEnumerable<FolderNode> SortedChildren(FolderNode node)
        {
            return _settings.sortBySize
                ? node.Children.Values.OrderByDescending(c => c.Size).ThenBy(c => c.Name, StringComparer.Ordinal)
                : node.Children.Values.OrderBy(c => c.Name, StringComparer.Ordinal);
        }

        private void EmitFolder(FolderNode node, int depth, bool visible)
        {
            // "Assets/Vendor/Pack" reads better as one row than as three nested single-child folders.
            var name = node.Name;
            while (node.Entries.Count == 0 && node.Children.Count == 1)
            {
                node = node.Children.Values.First();
                name += "/" + node.Name;
            }

            var label = L.F("{0} — {1} unused", name, node.Count);
            if (string.IsNullOrEmpty(_search) && _folderTotals.TryGetValue(node.Path, out var total) && total > 0)
            {
                label = total == node.Count
                    ? L.F("{0} — every checked file unused ({1})", name, total)
                    : L.F("{0} — {1} of {2} unused ({3}%)", name, node.Count, total, 100 * node.Count / total);
            }
            label += ", " + EditorUtility.FormatBytes(node.Size);

            var key = "folder:" + node.Path;
            var header = new Row
            {
                Key = key, Label = label, Depth = depth, DefaultOpen = depth == 0,
                Height = HeaderHeight, Start = _ordered.Count,
            };
            if (visible) _rows.Add(header);
            var open = visible && IsOpen(key, header.DefaultOpen);

            foreach (var child in SortedChildren(node)) EmitFolder(child, depth + 1, open);

            node.Entries.Sort(CompareEntries);
            foreach (var e in node.Entries)
            {
                // Always part of the header's range, so its checkbox reaches collapsed entries too.
                _ordered.Add(e);
                if (open) _rows.Add(new Row { Entry = e, Depth = depth + 1, Height = RowHeight });
            }
            header.End = _ordered.Count;
        }

        // ------------------------------------------------------------------ list drawing

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                var newSearch = GUILayout.TextField(_search, EditorStyles.toolbarSearchField, GUILayout.MinWidth(100));
                if (newSearch != _search)
                {
                    _search = newSearch;
                    _rowsDirty = true;
                }

                EditorGUI.BeginChangeCheck();
                var folderView = GUILayout.Toggle(_settings.folderView,
                    new GUIContent(L.T("By Folder"), L.T("Group the list by folder instead of by asset type.")),
                    EditorStyles.toolbarButton);
                var sortBySize = GUILayout.Toggle(_settings.sortBySize,
                    new GUIContent(L.T("Largest First"), L.T("Sort by file size instead of by name.")),
                    EditorStyles.toolbarButton);
                if (EditorGUI.EndChangeCheck())
                {
                    _settings.folderView = folderView;
                    _settings.sortBySize = sortBySize;
                    SaveSettings();
                    _rowsDirty = true;
                }

                GUILayout.FlexibleSpace();
                if (GUILayout.Button(new GUIContent(L.T("Select All"), L.T("Selects everything shown except assets that may be used by scripts.")),
                        EditorStyles.toolbarButton))
                {
                    foreach (var e in _ordered) e.Selected = !e.Risky;
                }
                if (GUILayout.Button(L.T("Deselect All"), EditorStyles.toolbarButton))
                {
                    foreach (var e in _ordered) e.Selected = false;
                }
                if (EditorGUILayout.DropdownButton(new GUIContent(L.T("Export")), FocusType.Passive, EditorStyles.toolbarDropDown))
                {
                    var menu = new GenericMenu();
                    menu.AddItem(new GUIContent(L.T("Copy list to clipboard")), false, CopyListToClipboard);
                    menu.AddItem(new GUIContent(L.T("Save as CSV…")), false, SaveListAsCsv);
                    menu.ShowAsContext();
                }
            }
        }

        private void DrawList()
        {
            var viewRect = GUILayoutUtility.GetRect(0, float.MaxValue, 0, float.MaxValue,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            var totalHeight = _rowOffsets[_rows.Count];
            var contentWidth = Mathf.Max(0, viewRect.width - 16);
            _scroll = GUI.BeginScrollView(viewRect, _scroll, new Rect(0, 0, contentWidth, totalHeight));

            if (_rows.Count > 0 && Event.current.type != EventType.Layout)
            {
                int first = Array.BinarySearch(_rowOffsets, 0, _rows.Count, _scroll.y);
                if (first < 0) first = Mathf.Max(0, ~first - 1);
                var viewBottom = _scroll.y + viewRect.height;

                for (int r = first; r < _rows.Count && _rowOffsets[r] < viewBottom; r++)
                {
                    if (_rows[r].Entry == null) DrawHeaderRow(_rows[r], _rowOffsets[r], contentWidth);
                    else DrawEntryRow(_rows[r], _rowOffsets[r], contentWidth);
                }
            }

            GUI.EndScrollView();
        }

        private void DrawHeaderRow(Row row, float y, float width)
        {
            var x = 4 + row.Depth * IndentWidth;

            // The checkbox stands for "everything this header would select": all entries of the
            // risky group, the non-risky ones elsewhere.
            int selected = 0, selectable = 0, selectableSelected = 0;
            for (int j = row.Start; j < row.End; j++)
            {
                var e = _ordered[j];
                if (e.Selected) selected++;
                if (row.SelectsRisky || !e.Risky)
                {
                    selectable++;
                    if (e.Selected) selectableSelected++;
                }
            }
            var all = selectable > 0 && selectableSelected == selectable;

            EditorGUI.showMixedValue = selected > 0 && !all;
            EditorGUI.BeginChangeCheck();
            var newAll = EditorGUI.Toggle(new Rect(x, y + 2, 16, 16), all);
            EditorGUI.showMixedValue = false;
            if (EditorGUI.EndChangeCheck())
            {
                for (int j = row.Start; j < row.End; j++)
                {
                    var e = _ordered[j];
                    e.Selected = newAll && (row.SelectsRisky || !e.Risky);
                }
            }

            var open = IsOpen(row.Key, row.DefaultOpen);
            var label = selected > 0 ? L.F("{0}  [{1} selected]", row.Label, selected) : row.Label;
            var newOpen = EditorGUI.Foldout(new Rect(x + 20, y + 2, width - x - 24, HeaderHeight - 4), open, label, true);
            if (newOpen != open)
            {
                _foldouts[row.Key] = newOpen;
                _rowsDirty = true;
                Repaint();
            }
        }

        private void DrawEntryRow(Row row, float y, float width)
        {
            if (_sizeStyle == null)
            {
                _sizeStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
            }

            var entry = row.Entry;
            var x = 8 + row.Depth * IndentWidth;
            var textWidth = width - x - 22 - 150;

            entry.Selected = EditorGUI.Toggle(new Rect(x, y + (RowHeight - 16f) / 2f, 16, 16), entry.Selected);
            GUI.Label(new Rect(x + 22, y + 1, textWidth, 16), entry.Name, EditorStyles.boldLabel);
            GUI.Label(new Rect(x + 22, y + 17, textWidth, 14), entry.PathLabel, EditorStyles.miniLabel);
            GUI.Label(new Rect(width - 146, y + (RowHeight - 16f) / 2f, 70, 16), EditorUtility.FormatBytes(entry.Size), _sizeStyle);

            if (GUI.Button(new Rect(width - 70, y + (RowHeight - 20f) / 2f, 66, 20), L.T("Show")))
            {
                // Assets are loaded only on demand — never for merely being listed.
                var obj = AssetDatabase.LoadMainAssetAtPath(entry.Path);
                if (obj != null)
                {
                    EditorGUIUtility.PingObject(obj);
                    Selection.activeObject = obj;
                }
            }
        }

        // ------------------------------------------------------------------ export

        private string BuildExport(char separator)
        {
            var text = new StringBuilder();
            text.Append(string.Join(separator.ToString(), "Path", "Type", "SizeBytes", "MayBeUsedByScripts")).Append('\n');
            foreach (var e in _ordered)
            {
                text.Append(EditorHelpers.Field(e.Path, separator)).Append(separator)
                    .Append(EditorHelpers.Field(e.TypeName, separator)).Append(separator)
                    .Append(e.Size).Append(separator)
                    .Append(e.Risky ? "yes" : "no").Append('\n');
            }
            return text.ToString();
        }

        private void CopyListToClipboard()
        {
            EditorGUIUtility.systemCopyBuffer = BuildExport('\t');
            ShowNotification(new GUIContent(L.F("Copied {0} rows", _ordered.Count)));
        }

        private void SaveListAsCsv()
        {
            var path = EditorUtility.SaveFilePanel(L.T("Save as CSV…"), ProjectRoot, "unused-assets.csv", "csv");
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                // BOM so spreadsheet apps read non-ASCII paths correctly.
                File.WriteAllText(path, BuildExport(','), new UTF8Encoding(true));
            }
            catch (Exception e)
            {
                EditorUtility.DisplayDialog(Title, L.F("Could not save the file: {0}", e.Message), L.T("OK"));
            }
        }

        // ------------------------------------------------------------------ delete

        private bool DeletionAllowed =>
            string.IsNullOrEmpty(_blockingError) && !_stale && (_missingScripts == 0 || _missingScriptsAcknowledged);

        private void DrawDeleteArea()
        {
            if (_missingScripts > 0)
            {
                _missingScriptsAcknowledged = EditorGUILayout.ToggleLeft(
                    L.F("{0} component(s) have missing scripts and could not be read. I have checked that they do not need the assets I am deleting.",
                        _missingScripts),
                    _missingScriptsAcknowledged);
            }

            var selectedCount = 0;
            long selectedSize = 0;
            foreach (var e in _entries)
            {
                if (!e.Selected) continue;
                selectedCount++;
                selectedSize += e.Size;
            }

            GUI.enabled = selectedCount > 0 && DeletionAllowed;
            var label = _settings.deleteToRecycleBin
                ? L.F("Move Selected to Recycle Bin ({0}, {1})", selectedCount, EditorUtility.FormatBytes(selectedSize))
                : L.F("Move Selected to Backup Folder ({0}, {1})", selectedCount, EditorUtility.FormatBytes(selectedSize));
            if (GUILayout.Button(label, GUILayout.Height(32)))
            {
                DeleteSelected();
                GUIUtility.ExitGUI();
            }
            GUI.enabled = true;
        }

        private void DeleteSelected()
        {
            if (!DeletionAllowed) return;

            var selectedEntries = _entries.Where(e => e.Selected).ToList();
            var selectedPaths = selectedEntries.Select(e => e.Path).Distinct().ToArray();
            if (selectedPaths.Length == 0) return;

            var toRecycleBin = _settings.deleteToRecycleBin;
            var byType = string.Join(", ", selectedEntries
                .GroupBy(e => e.TypeName)
                .Select(g => $"{g.Key}: {g.Count()}"));
            var size = EditorUtility.FormatBytes(selectedEntries.Sum(e => e.Size));
            var riskyCount = selectedEntries.Count(e => e.Risky);

            var message =
                (toRecycleBin
                    ? L.F("Move {0} asset(s), {1}, to the Recycle Bin?", selectedPaths.Length, size)
                    : L.F("Move {0} asset(s), {1}, to the {2} folder?", selectedPaths.Length, size, AssetBackup.FolderName)) +
                $"\n({byType})\n\n" +
                (riskyCount > 0 ? L.F("⚠ {0} of them may be used by scripts.", riskyCount) + "\n\n" : "") +
                (toRecycleBin
                    ? L.T("This can only be undone manually via the Recycle Bin.")
                    : L.T("'Backups…' brings them back with their references intact."));

            if (!EditorUtility.DisplayDialog(Title, message, L.T("Move"), L.T("Cancel"))) return;

            MoveOut(selectedPaths, toRecycleBin);
        }

        private void MoveOut(string[] selectedPaths, bool toRecycleBin)
        {
            var failed = new List<string>();
            string session = null;
            // Our own deletion raises projectChanged; it does not make the rest of the list stale.
            _ownChange = true;
            try
            {
                EditorUtility.DisplayProgressBar(Title, L.T("Moving assets…"), 0.5f);
                if (toRecycleBin)
                {
                    // Batched: one AssetDatabase operation instead of one per file — orders of
                    // magnitude faster when deleting thousands of assets.
                    AssetDatabase.MoveAssetsToTrash(selectedPaths, failed);
                }
                else
                {
                    session = AssetBackup.MoveToBackup(selectedPaths, failed);
                }

                if (_settings.removeEmptyFolders)
                {
                    var failedPaths = new HashSet<string>(failed);
                    AssetBackup.RemoveEmptyParentFolders(selectedPaths.Where(p => !failedPaths.Contains(p)));
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                AssetDatabase.Refresh();
                _ownChange = false;
            }

            // Deleted assets were unused, so removing them cannot change the used-set of the
            // remaining ones — update the list in place instead of re-scanning every scene.
            var movedSet = new HashSet<string>(selectedPaths);
            movedSet.ExceptWith(failed);
            var deletedCount = 0;
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                var e = _entries[i];
                if (movedSet.Contains(e.Path))
                {
                    CountInFolders(e.Path, -1);
                    _entries.RemoveAt(i);
                    deletedCount++;
                }
            }
            _totalCandidates -= deletedCount;
            _rowsDirty = true;
            UpdateSummary();
            RefreshBackupInfo();

            if (deletedCount > 0)
            {
                _notice = (session != null
                              ? L.F("Moved {0} file(s) to {1}. 'Backups…' brings them back.",
                                  deletedCount, AssetBackup.FolderName + "/" + Path.GetFileName(session))
                              : L.F("Moved {0} file(s) to the Recycle Bin.", deletedCount)) +
                          " " + L.T("Their import caches stay in Library/Artifacts until 'Clean Import Cache'.");
            }

            if (failed.Count > 0)
            {
                EditorUtility.DisplayDialog(Title,
                    L.F("{0} file(s) could not be moved:", failed.Count) + "\n\n" + string.Join("\n", failed.Take(10)),
                    L.T("OK"));
            }
        }

        // ------------------------------------------------------------------ backups

        private void ShowBackupMenu()
        {
            var menu = new GenericMenu();
            var sessions = AssetBackup.ListSessions();
            if (sessions.Count == 0)
            {
                menu.AddDisabledItem(new GUIContent(L.T("No backups yet")));
            }
            foreach (var session in sessions)
            {
                var captured = session;
                var name = L.F("{0}  ({1} file(s), {2})", session.Name, session.FileCount, EditorUtility.FormatBytes(session.SizeBytes));
                menu.AddItem(new GUIContent(name + "/" + L.T("Restore")), false, () => RestoreSession(captured));
                menu.AddItem(new GUIContent(name + "/" + L.T("Delete permanently…")), false, () => DeleteSessions(new[] { captured }));
            }

            menu.AddSeparator("");
            if (sessions.Count > 0)
            {
                menu.AddItem(new GUIContent(L.T("Show backup folder")), false,
                    () => EditorUtility.RevealInFinder(AssetBackup.BackupRoot));
                menu.AddItem(
                    new GUIContent(L.F("Delete all backups ({0})…", EditorUtility.FormatBytes(sessions.Sum(s => s.SizeBytes)))),
                    false, () => DeleteSessions(sessions));
            }
            else
            {
                menu.AddDisabledItem(new GUIContent(L.T("Show backup folder")));
            }
            menu.ShowAsContext();
        }

        private void DeleteSessions(IList<AssetBackup.Session> sessions)
        {
            var files = sessions.Sum(s => s.FileCount);
            var size = EditorUtility.FormatBytes(sessions.Sum(s => s.SizeBytes));
            var what = sessions.Count == 1 ? sessions[0].Name : L.F("{0} backups", sessions.Count);

            if (!EditorUtility.DisplayDialog(Title,
                    L.F("Permanently delete {0} ({1} file(s), {2})?", what, files, size) + "\n\n" +
                    L.T("The files will not go to the Recycle Bin. This cannot be undone."),
                    L.T("Delete"), L.T("Cancel")))
            {
                return;
            }

            var errors = new List<string>();
            foreach (var session in sessions)
            {
                try
                {
                    AssetBackup.DeleteSession(session.FullPath);
                }
                catch (Exception e)
                {
                    errors.Add($"{session.Name}: {e.Message}");
                }
            }

            RefreshBackupInfo();
            _notice = L.F("Deleted {0} backup(s).", sessions.Count - errors.Count);
            if (errors.Count > 0)
            {
                EditorUtility.DisplayDialog(Title, string.Join("\n", errors.Take(8)), L.T("OK"));
            }
            Repaint();
        }

        private void RestoreSession(AssetBackup.Session session)
        {
            if (!EditorUtility.DisplayDialog(Title,
                    L.F("Move {0} file(s) from {1} back into the project?", session.FileCount, AssetBackup.FolderName + "/" + session.Name),
                    L.T("Restore"), L.T("Cancel")))
            {
                return;
            }

            AssetBackup.RestoreResult result;
            try
            {
                EditorUtility.DisplayProgressBar(Title, L.T("Restoring assets…"), 0.5f);
                result = AssetBackup.Restore(session.FullPath);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                // Not our "own change": restored assets are back in the project, so the
                // current list is out of date and must be marked stale.
                AssetDatabase.Refresh();
            }

            RefreshBackupInfo();
            _notice = L.F("Restored {0} file(s) from {1}.", result.Restored, session.Name);
            if (result.Conflicts.Count > 0 || result.Errors.Count > 0)
            {
                EditorUtility.DisplayDialog(Title,
                    _notice + "\n\n" +
                    (result.Conflicts.Count > 0
                        ? L.F("{0} file(s) stayed in the backup because something already exists at their path:", result.Conflicts.Count) +
                          "\n" + string.Join("\n", result.Conflicts.Take(8)) + "\n\n"
                        : "") +
                    (result.Errors.Count > 0
                        ? L.F("{0} file(s) failed:", result.Errors.Count) + "\n" + string.Join("\n", result.Errors.Take(8))
                        : ""),
                    L.T("OK"));
            }
            Repaint();
        }
    }
}
