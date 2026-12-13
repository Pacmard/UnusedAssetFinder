using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>
    /// Which textures take the most video memory and disk space, and whether anything uses
    /// them. Changes nothing in the project.
    /// </summary>
    public class TextureReportWindow : EditorWindow
    {
        private const float RowHeight = 34f;

        private static GUIStyle _rightStyle;

        private readonly List<TextureReport.Item> _shown = new List<TextureReport.Item>();

        [NonSerialized] private List<TextureReport.Item> _items;
        [NonSerialized] private Vector2 _scroll;
        [NonSerialized] private string _search = "";
        [NonSerialized] private string _summary;
        [NonSerialized] private string _error;
        [NonSerialized] private bool _stale;
        [SerializeField] private bool _onlyUsed = true;
        [SerializeField] private int _sort; // 0 video memory, 1 file size, 2 name

        private static string Title => L.T("Texture Report");

        [MenuItem("Tools/Unused Asset Finder/Texture Report", priority = 2)]
        public static void Open()
        {
            var window = GetWindow<TextureReportWindow>();
            window.minSize = new Vector2(560, 360);
            window.Show();
        }

        private void OnEnable()
        {
            titleContent = new GUIContent(Title);
            EditorApplication.projectChanged += MarkStale;
        }

        private void OnDisable()
        {
            EditorApplication.projectChanged -= MarkStale;
        }

        private void MarkStale()
        {
            if (_items == null || _stale) return;
            _stale = true;
            Repaint();
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                L.T("Shows which textures take the most video memory and disk space, as imported for the current build platform. The scan opens every scene to find out which textures are in use.") + "\n" +
                L.T("This is a report: nothing is changed. Video memory is an estimate from the imported size and format."),
                MessageType.Info);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(L.T("Build Report"), GUILayout.Height(30)))
                {
                    Build();
                    GUIUtility.ExitGUI();
                }
                EditorHelpers.DrawLanguagePopup(GUILayout.Width(110), GUILayout.Height(30));
            }

            if (!string.IsNullOrEmpty(_error)) EditorGUILayout.HelpBox(_error, MessageType.Error);
            if (!string.IsNullOrEmpty(_summary)) EditorGUILayout.HelpBox(_summary, MessageType.None);
            if (_stale)
            {
                EditorGUILayout.HelpBox(L.T("The project changed after this report was made. Run it again."), MessageType.Warning);
            }
            if (_items == null) return;

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                EditorGUI.BeginChangeCheck();
                _search = GUILayout.TextField(_search, EditorStyles.toolbarSearchField, GUILayout.MinWidth(100));
                _onlyUsed = GUILayout.Toggle(_onlyUsed,
                    new GUIContent(L.T("Only Used"), L.T("Hide textures that nothing uses; Unused Assets can remove those.")),
                    EditorStyles.toolbarButton);
                _sort = EditorGUILayout.Popup(_sort,
                    new[] { L.T("Sort: video memory"), L.T("Sort: file size"), L.T("Sort: name") },
                    EditorStyles.toolbarPopup, GUILayout.Width(170));
                if (EditorGUI.EndChangeCheck()) Refilter();

                GUILayout.FlexibleSpace();
                if (GUILayout.Button(L.T("Save as CSV…"), EditorStyles.toolbarButton)) SaveCsv();
            }

            DrawList();
        }

        private void Build()
        {
            if (!EditorHelpers.ReadyToScan(Title)) return;

            _error = null;
            List<TextureReport.Item> items;
            try
            {
                var scan = AssetUsageScanner.Scan(new AssetUsageScanner.Options
                {
                    Kinds = AssetKinds.Textures,
                    OnProgress = EditorHelpers.CancelableProgress(Title),
                });

                var paths = scan.UsedCandidatePaths.Concat(scan.Unused.Select(u => u.Path)).ToList();
                var progress = EditorHelpers.CancelableProgress(Title);
                items = TextureReport.Measure(paths, scan.IsUsed, progress);

                // An incomplete scan lists used textures as unused; say so rather than show wrong labels.
                if (items != null && scan.BlockingError != null) _error = scan.BlockingError;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                _error = L.F("The scan failed: {0} See the Console for details.", e.Message);
                return;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            if (items == null) return; // cancelled: keep the previous report

            _items = items;
            _stale = false;
            _scroll = Vector2.zero;
            Refilter();
        }

        private void Refilter()
        {
            _shown.Clear();
            if (_items == null) return;

            foreach (var item in _items)
            {
                if (_onlyUsed && !item.Used) continue;
                if (!string.IsNullOrEmpty(_search) && item.Path.IndexOf(_search, StringComparison.OrdinalIgnoreCase) < 0) continue;
                _shown.Add(item);
            }

            _shown.Sort((a, b) =>
            {
                var order = _sort == 0 ? b.VideoMemoryBytes.CompareTo(a.VideoMemoryBytes)
                    : _sort == 1 ? b.FileBytes.CompareTo(a.FileBytes)
                    : 0;
                return order != 0 ? order : string.CompareOrdinal(a.Path, b.Path);
            });

            var used = _items.Where(i => i.Used).ToList();
            _summary = L.F("Textures in use: {0}, video memory {1}, on disk {2}. Not used: {3}, on disk {4}.",
                used.Count,
                EditorUtility.FormatBytes(used.Sum(i => i.VideoMemoryBytes)),
                EditorUtility.FormatBytes(used.Sum(i => i.FileBytes)),
                _items.Count - used.Count,
                EditorUtility.FormatBytes(_items.Where(i => !i.Used).Sum(i => i.FileBytes)));
        }

        private static string Describe(TextureReport.Item item)
        {
            var text = $"{item.Width}×{item.Height}  {item.Format}";
            if (item.MipCount > 1) text += "  " + L.T("mipmaps");
            if (item.SourceWidth > item.Width || item.SourceHeight > item.Height)
            {
                text += "  " + L.F("(source {0}×{1})", item.SourceWidth, item.SourceHeight);
            }
            if (!item.Compressed && Mathf.Max(item.Width, item.Height) >= 1024) text += "  " + L.T("⚠ not compressed");
            if (!item.Used) text += "  " + L.T("⚠ not used");
            return text;
        }

        private void DrawList()
        {
            if (_rightStyle == null)
            {
                _rightStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
            }

            var viewRect = GUILayoutUtility.GetRect(0, float.MaxValue, 0, float.MaxValue,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            var width = Mathf.Max(0, viewRect.width - 16);
            _scroll = GUI.BeginScrollView(viewRect, _scroll, new Rect(0, 0, width, _shown.Count * RowHeight));

            if (Event.current.type != EventType.Layout)
            {
                int first = Mathf.Max(0, Mathf.FloorToInt(_scroll.y / RowHeight));
                int last = Mathf.Min(_shown.Count - 1, Mathf.CeilToInt((_scroll.y + viewRect.height) / RowHeight));
                for (int i = first; i <= last; i++)
                {
                    var item = _shown[i];
                    var y = i * RowHeight;
                    var textWidth = width - 8 - 240;

                    GUI.Label(new Rect(8, y + 1, textWidth, 16),
                        Path.GetFileName(item.Path) + "   " + Describe(item), EditorStyles.boldLabel);
                    GUI.Label(new Rect(8, y + 17, textWidth, 14), item.Path, EditorStyles.miniLabel);

                    GUI.Label(new Rect(width - 236, y + 2, 160, 15),
                        L.F("video memory {0}", EditorUtility.FormatBytes(item.VideoMemoryBytes)), _rightStyle);
                    GUI.Label(new Rect(width - 236, y + 17, 160, 15),
                        L.F("file {0}", EditorUtility.FormatBytes(item.FileBytes)), _rightStyle);

                    if (GUI.Button(new Rect(width - 70, y + (RowHeight - 20f) / 2f, 66, 20), L.T("Show")))
                    {
                        var obj = AssetDatabase.LoadMainAssetAtPath(item.Path);
                        if (obj != null)
                        {
                            EditorGUIUtility.PingObject(obj);
                            Selection.activeObject = obj;
                        }
                    }
                }
            }

            GUI.EndScrollView();
        }

        private void SaveCsv()
        {
            var path = EditorUtility.SaveFilePanel(L.T("Save as CSV…"), AssetBackup.ProjectRoot, "texture-report.csv", "csv");
            if (string.IsNullOrEmpty(path)) return;

            var text = new StringBuilder(
                "Path,Type,Used,Width,Height,SourceWidth,SourceHeight,Format,Compressed,MipLevels,VideoMemoryBytes,FileBytes,MaxSize\n");
            foreach (var i in _shown)
            {
                text.Append(EditorHelpers.Field(i.Path, ',')).Append(',')
                    .Append(i.TypeName).Append(',')
                    .Append(i.Used ? "yes" : "no").Append(',')
                    .Append(i.Width).Append(',').Append(i.Height).Append(',')
                    .Append(i.SourceWidth).Append(',').Append(i.SourceHeight).Append(',')
                    .Append(i.Format).Append(',')
                    .Append(i.Compressed ? "yes" : "no").Append(',')
                    .Append(i.MipCount).Append(',')
                    .Append(i.VideoMemoryBytes).Append(',')
                    .Append(i.FileBytes).Append(',')
                    .Append(i.MaxSize).Append('\n');
            }

            try
            {
                File.WriteAllText(path, text.ToString(), new UTF8Encoding(true));
            }
            catch (Exception e)
            {
                EditorUtility.DisplayDialog(Title, L.F("Could not save the file: {0}", e.Message), L.T("OK"));
            }
        }
    }
}
