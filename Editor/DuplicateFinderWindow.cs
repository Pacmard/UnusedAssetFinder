using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>Report of identical asset files. Changes nothing in the project.</summary>
    public class DuplicateFinderWindow : EditorWindow
    {
        private class Row
        {
            public DuplicateScanner.Group Group; // header row when Path is null
            public string Path;
            public string Label;
        }

        private const float HeaderHeight = 22f;
        private const float PathHeight = 20f;

        private readonly List<Row> _rows = new List<Row>();

        [NonSerialized] private List<DuplicateScanner.Group> _groups;
        [NonSerialized] private float[] _rowOffsets = { 0f };
        [NonSerialized] private Vector2 _scroll;
        [NonSerialized] private string _search = "";
        [NonSerialized] private string _summary;
        [NonSerialized] private bool _stale;
        [SerializeField] private int _minSizeKb = 16;

        private static string Title => L.T("Duplicate Files");

        [MenuItem("Tools/Unused Asset Finder/Duplicate Files", priority = 1)]
        public static void Open()
        {
            var window = GetWindow<DuplicateFinderWindow>();
            window.minSize = new Vector2(520, 360);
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
            if (_groups == null || _stale) return;
            _stale = true;
            Repaint();
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                L.T("Lists files under Assets with identical contents, such as the same texture shipped with several packages.") + "\n" +
                L.T("This is a report: nothing is changed. Copies that nothing uses are listed by Unused Assets; to drop a copy that is in use, first point whatever uses it at another copy."),
                MessageType.Info);

            using (new EditorGUILayout.HorizontalScope())
            {
                var labelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = EditorHelpers.LabelWidth(L.T("Ignore files smaller than (KB)"));
                _minSizeKb = Mathf.Max(0, EditorGUILayout.IntField(
                    new GUIContent(L.T("Ignore files smaller than (KB)")), _minSizeKb,
                    GUILayout.Width(EditorGUIUtility.labelWidth + 70)));
                EditorGUIUtility.labelWidth = labelWidth;
                GUILayout.FlexibleSpace();
                EditorHelpers.DrawLanguagePopup(GUILayout.Width(110));
            }

            if (GUILayout.Button(L.T("Find Duplicates"), GUILayout.Height(30)))
            {
                Find();
                GUIUtility.ExitGUI();
            }

            if (!string.IsNullOrEmpty(_summary)) EditorGUILayout.HelpBox(_summary, MessageType.None);
            if (_stale)
            {
                EditorGUILayout.HelpBox(L.T("The project changed after this report was made. Run it again."), MessageType.Warning);
            }
            if (_groups == null) return;

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                var newSearch = GUILayout.TextField(_search, EditorStyles.toolbarSearchField, GUILayout.MinWidth(100));
                if (newSearch != _search)
                {
                    _search = newSearch;
                    RebuildRows();
                }
                GUILayout.FlexibleSpace();
                if (GUILayout.Button(L.T("Save as CSV…"), EditorStyles.toolbarButton)) SaveCsv();
            }

            DrawList();
        }

        private void Find()
        {
            List<DuplicateScanner.Group> groups;
            try
            {
                groups = DuplicateScanner.Find(_minSizeKb * 1024L, EditorHelpers.CancelableProgress(Title));
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                _summary = L.F("The scan failed: {0} See the Console for details.", e.Message);
                return;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            if (groups == null) return; // cancelled: keep the previous report

            _groups = groups;
            _stale = false;
            _scroll = Vector2.zero;
            _summary = L.F("Sets of identical files: {0}. Files in them: {1}. Space taken by the extra copies: {2}.",
                groups.Count, groups.Sum(g => g.Paths.Count), EditorUtility.FormatBytes(groups.Sum(g => g.WastedBytes)));
            RebuildRows();
        }

        private void RebuildRows()
        {
            _rows.Clear();
            foreach (var group in _groups ?? new List<DuplicateScanner.Group>())
            {
                if (!string.IsNullOrEmpty(_search) &&
                    !group.Paths.Any(p => p.IndexOf(_search, StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    continue;
                }

                var label = L.F("{0} copies × {1} — {2} extra", group.Paths.Count,
                    EditorUtility.FormatBytes(group.FileSize), EditorUtility.FormatBytes(group.WastedBytes));
                if (group.ImportSettingsDiffer) label += "   " + L.T("⚠ import settings differ");
                _rows.Add(new Row { Group = group, Label = Path.GetFileName(group.Paths[0]) + " — " + label });
                foreach (var path in group.Paths) _rows.Add(new Row { Group = group, Path = path });
            }

            _rowOffsets = new float[_rows.Count + 1];
            float y = 0f;
            for (int r = 0; r < _rows.Count; r++)
            {
                _rowOffsets[r] = y;
                y += _rows[r].Path == null ? HeaderHeight : PathHeight;
            }
            _rowOffsets[_rows.Count] = y;
        }

        private void DrawList()
        {
            var viewRect = GUILayoutUtility.GetRect(0, float.MaxValue, 0, float.MaxValue,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            var width = Mathf.Max(0, viewRect.width - 16);
            _scroll = GUI.BeginScrollView(viewRect, _scroll, new Rect(0, 0, width, _rowOffsets[_rows.Count]));

            if (_rows.Count > 0 && Event.current.type != EventType.Layout)
            {
                int first = Array.BinarySearch(_rowOffsets, 0, _rows.Count, _scroll.y);
                if (first < 0) first = Mathf.Max(0, ~first - 1);
                var bottom = _scroll.y + viewRect.height;

                for (int r = first; r < _rows.Count && _rowOffsets[r] < bottom; r++)
                {
                    var row = _rows[r];
                    var y = _rowOffsets[r];
                    if (row.Path == null)
                    {
                        GUI.Label(new Rect(4, y + 3, width - 8, 18), row.Label, EditorStyles.boldLabel);
                        continue;
                    }

                    GUI.Label(new Rect(20, y + 1, width - 96, 18), row.Path, EditorStyles.label);
                    if (GUI.Button(new Rect(width - 70, y, 66, 18), L.T("Show")))
                    {
                        var obj = AssetDatabase.LoadMainAssetAtPath(row.Path);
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
            var path = EditorUtility.SaveFilePanel(L.T("Save as CSV…"), AssetBackup.ProjectRoot, "duplicate-files.csv", "csv");
            if (string.IsNullOrEmpty(path)) return;

            var text = new StringBuilder("Set,Path,SizeBytes,ImportSettingsDiffer\n");
            for (int i = 0; i < _groups.Count; i++)
            {
                foreach (var file in _groups[i].Paths)
                {
                    text.Append(i + 1).Append(',')
                        .Append(EditorHelpers.Field(file, ',')).Append(',')
                        .Append(_groups[i].FileSize).Append(',')
                        .Append(_groups[i].ImportSettingsDiffer ? "yes" : "no").Append('\n');
                }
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
