// Wrapped in UNITY_EDITOR so the file can live anywhere in Assets, not only under an Editor folder.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoothSlop.UnusedAssetFinder
{
    public class UnusedAssetFinderWindow : EditorWindow
    {
        private class Entry
        {
            public string Path;
            public string Name;
            public string TypeName;
            public string PathLabel; // path + optional script-usage warning, precomputed
            public bool Selected;
        }

        // One flattened row of the virtualized list; Entry == null means a group header.
        private class Row
        {
            public Entry Entry;
            public string GroupName;
            public string Label;
            public float Height;
        }

        private const float RowHeight = 34f;
        private const float HeaderHeight = 20f;

        private readonly List<Entry> _entries = new List<Entry>();
        private readonly List<string> _excludeFolders = new List<string>();
        private readonly List<string> _warnings = new List<string>();
        private readonly Dictionary<string, bool> _groupFoldout = new Dictionary<string, bool>();

        // Rebuilt only when data/search/foldouts change; only rows inside the scroll viewport
        // are drawn. Projects can easily have 30k+ unused entries — laying them all out with
        // GUILayout every repaint is what made the naive version crawl.
        private readonly List<Row> _rows = new List<Row>();
        private readonly List<Entry> _filteredEntries = new List<Entry>();
        private float[] _rowOffsets = { 0f };
        private bool _rowsDirty;

        private Vector2 _scroll;
        private bool _hasScanned;
        private string _summary = "";
        private string _search = "";
        private int _sceneCount;
        private int _totalCandidates;

        [MenuItem("Tools/Unused Asset Finder")]
        public static void Open()
        {
            var window = GetWindow<UnusedAssetFinderWindow>();
            window.titleContent = new GUIContent("Unused Asset Finder");
            window.minSize = new Vector2(520, 420);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Scans every scene in Assets and finds material and texture files that are not used anywhere:\n" +
                "not on scene objects, not inside materials, not via Animator/AnimationClip (including animated " +
                "material swaps), not in linked ScriptableObjects (VRChat SDK menus, VRCFury / Modular Avatar configs, etc.).\n" +
                "Assets used only inside prefabs that are never referenced by a scene will be reported as unused.\n" +
                "Note: references made from code (Resources.Load etc.) are not tracked — consider adding Editor/Resources " +
                "folders with tooling textures to the exclusion list.",
                MessageType.Info);

            DrawExcludeFolders();

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(_hasScanned ? "Rescan Project" : "Scan Project", GUILayout.Height(30)))
                {
                    RunScan();
                }
                if (GUILayout.Button("Clean Import Cache…", GUILayout.Height(30), GUILayout.Width(170)))
                {
                    CleanImportCache();
                }
            }

            if (!string.IsNullOrEmpty(_summary))
            {
                EditorGUILayout.HelpBox(_summary, MessageType.None);
            }

            foreach (var warning in _warnings)
            {
                EditorGUILayout.HelpBox(warning, MessageType.Warning);
            }

            if (!_hasScanned) return;

            EditorGUILayout.Space();
            if (_rowsDirty) RebuildRows();
            DrawToolbar();
            DrawList();
            DrawDeleteButton();
        }

        private void DrawExcludeFolders()
        {
            EditorGUILayout.LabelField("Excluded folders (e.g. shader libraries with bundled default textures)", EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope("box"))
            {
                for (int i = 0; i < _excludeFolders.Count; i++)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        _excludeFolders[i] = EditorGUILayout.TextField(_excludeFolders[i]);
                        if (GUILayout.Button("×", GUILayout.Width(24)))
                        {
                            _excludeFolders.RemoveAt(i);
                            GUIUtility.ExitGUI();
                        }
                    }
                }

                if (GUILayout.Button("+ Add Folder"))
                {
                    var folder = EditorUtility.OpenFolderPanel("Select folder to exclude", Application.dataPath, "");
                    if (!string.IsNullOrEmpty(folder))
                    {
                        var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/').TrimEnd('/');
                        folder = folder.Replace('\\', '/');
                        if (folder.StartsWith(projectRoot))
                        {
                            _excludeFolders.Add(folder.Substring(projectRoot.Length).TrimStart('/'));
                        }
                        else
                        {
                            EditorUtility.DisplayDialog("Error", "The folder must be inside the current project.", "OK");
                        }
                    }
                }
            }
        }

        private void RunScan()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.Log("Unused Asset Finder: scan cancelled (there are unsaved scene changes).");
                return;
            }

            _entries.Clear();
            _warnings.Clear();

            AssetUsageScanner.Result result;
            try
            {
                result = AssetUsageScanner.Scan(_excludeFolders, (path, progress) =>
                {
                    EditorUtility.DisplayProgressBar("Unused Asset Finder", $"Scanning scene: {path}", progress);
                });
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            _warnings.AddRange(result.Warnings);

            foreach (var item in result.Unused)
            {
                var risky = item.Path.Contains("/Editor/") || item.Path.Contains("/Resources/");
                _entries.Add(new Entry
                {
                    Path = item.Path,
                    Name = Path.GetFileNameWithoutExtension(item.Path),
                    TypeName = item.TypeName,
                    PathLabel = risky ? item.Path + "  ⚠ may be used by scripts" : item.Path,
                });
            }

            _entries.Sort((a, b) =>
            {
                var typeCompare = string.Compare(a.TypeName, b.TypeName, StringComparison.Ordinal);
                return typeCompare != 0 ? typeCompare : string.Compare(a.Path, b.Path, StringComparison.Ordinal);
            });

            _hasScanned = true;
            _sceneCount = result.ScannedScenePaths.Count;
            _totalCandidates = result.TotalCandidates;
            _scroll = Vector2.zero;
            _rowsDirty = true;
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            _summary = $"Scenes scanned: {_sceneCount}. " +
                       $"Total material/texture files in project: {_totalCandidates}. " +
                       $"Used: {_totalCandidates - _entries.Count}. Unused: {_entries.Count}.";
        }

        private void RebuildRows()
        {
            _rowsDirty = false;
            _rows.Clear();
            _filteredEntries.Clear();

            foreach (var e in _entries)
            {
                if (!string.IsNullOrEmpty(_search) &&
                    e.Path.IndexOf(_search, StringComparison.OrdinalIgnoreCase) < 0 &&
                    e.Name.IndexOf(_search, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }
                _filteredEntries.Add(e);
            }

            // _entries is sorted by (TypeName, Path), so type groups are contiguous.
            int i = 0;
            while (i < _filteredEntries.Count)
            {
                var typeName = _filteredEntries[i].TypeName;
                int start = i;
                while (i < _filteredEntries.Count && _filteredEntries[i].TypeName == typeName) i++;

                if (!_groupFoldout.TryGetValue(typeName, out var open)) open = true;
                _rows.Add(new Row { GroupName = typeName, Label = $"{typeName} ({i - start})", Height = HeaderHeight });

                if (open)
                {
                    for (int j = start; j < i; j++)
                    {
                        _rows.Add(new Row { Entry = _filteredEntries[j], Height = RowHeight });
                    }
                }
            }

            _rowOffsets = new float[_rows.Count + 1];
            float y = 0f;
            for (int r = 0; r < _rows.Count; r++)
            {
                _rowOffsets[r] = y;
                y += _rows[r].Height;
            }
            _rowOffsets[_rows.Count] = y;
        }

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                var newSearch = GUILayout.TextField(_search, EditorStyles.toolbarSearchField, GUILayout.MinWidth(150));
                if (newSearch != _search)
                {
                    _search = newSearch;
                    _rowsDirty = true;
                }

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Select All", EditorStyles.toolbarButton, GUILayout.Width(90)))
                {
                    foreach (var e in _filteredEntries) e.Selected = true;
                }
                if (GUILayout.Button("Deselect All", EditorStyles.toolbarButton, GUILayout.Width(90)))
                {
                    foreach (var e in _filteredEntries) e.Selected = false;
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
                    DrawRow(_rows[r], _rowOffsets[r], contentWidth);
                }
            }

            GUI.EndScrollView();
        }

        private void DrawRow(Row row, float y, float width)
        {
            if (row.Entry == null)
            {
                if (!_groupFoldout.TryGetValue(row.GroupName, out var open)) open = true;
                var newOpen = EditorGUI.Foldout(new Rect(4, y + 2, width - 8, HeaderHeight - 4), open, row.Label, true);
                if (newOpen != open)
                {
                    _groupFoldout[row.GroupName] = newOpen;
                    _rowsDirty = true;
                    Repaint();
                }
                return;
            }

            var entry = row.Entry;
            entry.Selected = EditorGUI.Toggle(new Rect(8, y + (RowHeight - 16f) / 2f, 16, 16), entry.Selected);
            GUI.Label(new Rect(30, y + 1, width - 112, 16), entry.Name, EditorStyles.boldLabel);
            GUI.Label(new Rect(30, y + 17, width - 112, 14), entry.PathLabel, EditorStyles.miniLabel);

            if (GUI.Button(new Rect(width - 78, y + (RowHeight - 20f) / 2f, 74, 20), "Ping"))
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

        private void DrawDeleteButton()
        {
            var selectedCount = _entries.Count(e => e.Selected);
            GUI.enabled = selectedCount > 0;
            if (GUILayout.Button($"Move Selected to Recycle Bin ({selectedCount})", GUILayout.Height(32)))
            {
                DeleteSelected();
            }
            GUI.enabled = true;
        }

        private void DeleteSelected()
        {
            var selectedPaths = _entries.Where(e => e.Selected).Select(e => e.Path).Distinct().ToArray();
            if (selectedPaths.Length == 0) return;

            if (!EditorUtility.DisplayDialog(
                    "Confirm Deletion",
                    $"Move {selectedPaths.Length} asset(s) to the Recycle Bin?\n" +
                    "This can only be undone manually via the Recycle Bin.",
                    "Delete", "Cancel"))
            {
                return;
            }

            var failed = new List<string>();
            try
            {
                EditorUtility.DisplayProgressBar("Unused Asset Finder", "Moving assets to the Recycle Bin...", 0.5f);
                // Batched: one AssetDatabase operation instead of one per file — orders of
                // magnitude faster when deleting thousands of assets.
                AssetDatabase.MoveAssetsToTrash(selectedPaths, failed);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                AssetDatabase.Refresh();
            }

            // Deleted assets were unused, so removing them cannot change the used-set of the
            // remaining ones — update the list in place instead of re-scanning every scene.
            var failedSet = new HashSet<string>(failed);
            var deletedCount = 0;
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                var e = _entries[i];
                if (e.Selected && !failedSet.Contains(e.Path))
                {
                    _entries.RemoveAt(i);
                    deletedCount++;
                }
            }
            _totalCandidates -= deletedCount;
            _rowsDirty = true;
            UpdateSummary();

            if (deletedCount > 0)
            {
                _warnings.Add(
                    "Deleted assets leave orphaned import caches in Library/Artifacts — " +
                    "use 'Clean Import Cache' to reclaim that disk space.");
            }

            if (failed.Count > 0)
            {
                EditorUtility.DisplayDialog(
                    "Some Files Could Not Be Deleted",
                    $"{failed.Count} file(s) could not be moved to the Recycle Bin:\n\n" +
                    string.Join("\n", failed.Take(10)),
                    "OK");
            }
        }

        private void CleanImportCache()
        {
            // Unity 2022 never garbage-collects Library/Artifacts: caches of deleted assets and
            // stale revisions from old reimports stay on disk forever. There is no API to purge
            // them per-asset (the GUID→artifact mapping lives in the closed ArtifactDB), so the
            // only reliable way to reclaim the space is rebuilding the cache from scratch — and
            // ArtifactDB is locked while the editor runs, hence the restart dance below.
            var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

            if (Application.platform != RuntimePlatform.WindowsEditor)
            {
                EditorUtility.DisplayDialog(
                    "Clean Import Cache",
                    "Automatic cleanup is Windows-only. To reclaim the space manually:\n" +
                    "1. Close the editor.\n" +
                    "2. In the project folder, delete Library/Artifacts, Library/ArtifactDB and Library/SourceAssetDB.\n" +
                    "3. Reopen the project — Unity will reimport it and rebuild a fresh cache.",
                    "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog(
                    "Clean Import Cache",
                    "Unity never cleans up caches of deleted assets in Library/Artifacts, so they accumulate forever.\n\n" +
                    "This will:\n" +
                    "1. Close the editor immediately (scenes are saved first).\n" +
                    "2. Delete Library/Artifacts, ArtifactDB and SourceAssetDB.\n" +
                    "3. Reopen the project — Unity will reimport it, rebuilding a fresh cache for the " +
                    "remaining assets only. On big projects the reimport can take a long time.\n\n" +
                    "Continue?",
                    "Clean and Restart", "Cancel"))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            AssetDatabase.SaveAssets();

            // PowerShell single-quoted literal: only ' needs escaping, everything else is verbatim.
            string Q(string s) => "'" + s.Replace("'", "''") + "'";

            var lib = Path.Combine(projectRoot, "Library");
            var pid = System.Diagnostics.Process.GetCurrentProcess().Id;
            var script =
                $"Wait-Process -Id {pid} -ErrorAction SilentlyContinue\n" +
                "Start-Sleep -Seconds 1\n" +
                $"Remove-Item -LiteralPath {Q(Path.Combine(lib, "Artifacts"))} -Recurse -Force -ErrorAction SilentlyContinue\n" +
                $"Remove-Item -LiteralPath {Q(Path.Combine(lib, "ArtifactDB"))},{Q(Path.Combine(lib, "ArtifactDB-lock"))}," +
                $"{Q(Path.Combine(lib, "SourceAssetDB"))},{Q(Path.Combine(lib, "SourceAssetDB-lock"))} -Force -ErrorAction SilentlyContinue\n" +
                $"Start-Process -FilePath {Q(EditorApplication.applicationPath)} -ArgumentList '-projectPath', {Q("\"" + projectRoot + "\"")}\n" +
                "Remove-Item -LiteralPath $MyInvocation.MyCommand.Path -Force -ErrorAction SilentlyContinue\n";

            var scriptPath = Path.Combine(Path.GetTempPath(), "UnusedAssetFinder_CleanCache.ps1");
            // BOM so PowerShell 5.1 reads non-ASCII project paths correctly.
            File.WriteAllText(scriptPath, script, new System.Text.UTF8Encoding(true));

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{scriptPath}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
            });

            EditorApplication.Exit(0);
        }
    }
}
#endif
