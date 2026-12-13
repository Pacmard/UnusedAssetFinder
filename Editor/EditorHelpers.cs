using System;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>Pieces shared by the tool windows.</summary>
    internal static class EditorHelpers
    {
        /// <summary>
        /// A scan opens every scene in turn. Returns false (after telling the user why) when
        /// that cannot be done now, or when the user chose not to save their open scenes.
        /// </summary>
        public static bool ReadyToScan(string title)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog(title,
                    L.T("Exit Play Mode before scanning: scenes cannot be opened in Play Mode."), L.T("OK"));
                return false;
            }

            // Unsaved Prefab Mode edits are lost when scenes get replaced.
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                EditorUtility.DisplayDialog(title, L.T("Exit Prefab Mode before scanning."), L.T("OK"));
                return false;
            }

            return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        }

        public static Func<string, float, bool> CancelableProgress(string title)
        {
            return (label, progress) => EditorUtility.DisplayCancelableProgressBar(title, label, progress);
        }

        /// <summary>Language picker; its first entry follows the system language.</summary>
        public static void DrawLanguagePopup(params UnityEngine.GUILayoutOption[] options)
        {
            var names = new string[L.LanguageNames.Length + 1];
            names[0] = "Auto";
            Array.Copy(L.LanguageNames, 0, names, 1, L.LanguageNames.Length);

            var index = L.Setting + 1;
            if (index < 0 || index >= names.Length) index = 0;

            var chosen = EditorGUILayout.Popup(index, names, options);
            if (chosen != index) L.Setting = chosen - 1;
        }

        /// <summary>
        /// Label column wide enough for the given labels: translations are often longer than
        /// the English text the default width was chosen for.
        /// </summary>
        public static float LabelWidth(params string[] labels)
        {
            var width = 150f;
            foreach (var label in labels)
            {
                width = Math.Max(width, EditorStyles.label.CalcSize(new UnityEngine.GUIContent(label)).x + 12f);
            }
            return width;
        }

        /// <summary>One field of a delimiter-separated line, quoted when it has to be.</summary>
        public static string Field(string value, char separator)
        {
            value = value ?? "";
            return value.IndexOfAny(new[] { separator, '"', '\n' }) < 0
                ? value
                : "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
