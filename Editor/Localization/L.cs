using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>
    /// Interface text lookup. The English text is the key: <c>L.T("Scan Project")</c> returns
    /// the translation for the chosen language, or the English text itself when the language
    /// is English or the text has no translation.
    ///
    /// The language is a per-user editor preference, not a project setting.
    /// </summary>
    public static class L
    {
        /// <summary>Language names as shown in the picker; index 0 is English.</summary>
        public static readonly string[] LanguageNames =
        {
            "English", "Русский", "日本語", "简体中文", "한국어", "Deutsch", "Español", "Português",
        };

        private const string PrefKey = "Pacmard.UnusedAssetFinder.Language";
        private const int FollowSystem = -1;

        private static int _current = int.MinValue;

        /// <summary>Stored choice: an index into <see cref="LanguageNames"/>, or -1 to follow the system language.</summary>
        public static int Setting
        {
            get => EditorPrefs.GetInt(PrefKey, FollowSystem);
            set
            {
                EditorPrefs.SetInt(PrefKey, value);
                _current = Resolve(value);
            }
        }

        /// <summary>Language in effect: an index into <see cref="LanguageNames"/>.</summary>
        public static int Current
        {
            get
            {
                if (_current == int.MinValue) _current = Resolve(Setting);
                return _current;
            }
        }

        /// <summary>Uses a language without storing it as the user's choice (for tests).</summary>
        public static void Use(int languageIndex)
        {
            _current = Resolve(languageIndex);
        }

        public static string T(string english)
        {
            var language = Current;
            if (language == 0 || english == null) return english;
            return Translations.Table.TryGetValue(english, out var translations) &&
                   !string.IsNullOrEmpty(translations[language - 1])
                ? translations[language - 1]
                : english;
        }

        public static string F(string english, params object[] args)
        {
            return string.Format(T(english), args);
        }

        private static int Resolve(int setting)
        {
            if (setting >= 0 && setting < LanguageNames.Length) return setting;

            switch (Application.systemLanguage)
            {
                case SystemLanguage.Russian: return 1;
                case SystemLanguage.Japanese: return 2;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional: return 3;
                case SystemLanguage.Korean: return 4;
                case SystemLanguage.German: return 5;
                case SystemLanguage.Spanish: return 6;
                case SystemLanguage.Portuguese: return 7;
                default: return 0;
            }
        }
    }
}
