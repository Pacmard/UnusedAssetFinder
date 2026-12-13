using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Pacmard.UnusedAssetFinder.Tests
{
    public class DuplicateScannerTests
    {
        private const string Root = "Assets/__UnusedAssetFinderTests_Duplicates";

        [OneTimeSetUp]
        public void CreateFiles()
        {
            AssetDatabase.DeleteAsset(Root);
            Directory.CreateDirectory(Root + "/Sub");

            // Three identical files, one of them imported with different settings.
            File.WriteAllText(Root + "/big1.txt", new string('a', 500));
            File.WriteAllText(Root + "/Sub/big2.txt", new string('a', 500));
            File.WriteAllText(Root + "/Sub/big3.txt", new string('a', 500));
            // Two identical smaller files with the same settings.
            File.WriteAllText(Root + "/small1.txt", "hello hello");
            File.WriteAllText(Root + "/Sub/small2.txt", "hello hello");
            // Same size as the small pair, different contents.
            File.WriteAllText(Root + "/other.txt", "hello hellp");
            AssetDatabase.Refresh();

            var importer = AssetImporter.GetAtPath(Root + "/Sub/big3.txt");
            importer.userData = "imported differently";
            importer.SaveAndReimport();
        }

        [OneTimeTearDown]
        public void DeleteFiles()
        {
            AssetDatabase.DeleteAsset(Root);
        }

        [Test]
        public void Find_GroupsIdenticalFiles_LargestSavingFirst()
        {
            var groups = DuplicateScanner.Find(0, null, Root);

            Assert.AreEqual(2, groups.Count);

            CollectionAssert.AreEqual(
                new[] { Root + "/Sub/big2.txt", Root + "/Sub/big3.txt", Root + "/big1.txt" }, groups[0].Paths);
            Assert.AreEqual(500, groups[0].FileSize);
            Assert.AreEqual(1000, groups[0].WastedBytes);
            Assert.IsTrue(groups[0].ImportSettingsDiffer);

            CollectionAssert.AreEqual(new[] { Root + "/Sub/small2.txt", Root + "/small1.txt" }, groups[1].Paths);
            Assert.AreEqual(11, groups[1].WastedBytes);
            Assert.IsFalse(groups[1].ImportSettingsDiffer);
        }

        [Test]
        public void Find_IgnoresFilesBelowTheMinimumSize()
        {
            var groups = DuplicateScanner.Find(100, null, Root);

            Assert.AreEqual(1, groups.Count);
            Assert.AreEqual(500, groups[0].FileSize);
        }

        [Test]
        public void Find_ReturnsNullWhenCancelled()
        {
            Assert.IsNull(DuplicateScanner.Find(0, (label, progress) => true, Root));
        }

        [Test]
        public void Find_MissingFolder_FindsNothing()
        {
            Assert.IsEmpty(DuplicateScanner.Find(0, null, Root + "/NoSuchFolder"));
        }
    }

    public class TextureReportTests
    {
        private const string Root = "Assets/__UnusedAssetFinderTests_Textures";

        // 1x1 PNG.
        private static readonly byte[] Png = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

        [OneTimeTearDown]
        public void DeleteFiles()
        {
            AssetDatabase.DeleteAsset(Root);
        }

        [Test]
        public void VideoMemory_UncompressedTexture()
        {
            Assert.AreEqual(1024L * 1024 * 4, TextureReport.VideoMemory(1024, 1024, 1, GraphicsFormat.R8G8B8A8_UNorm));
        }

        [Test]
        public void VideoMemory_BlockCompressedTexture_WithAndWithoutMipmaps()
        {
            // DXT1: 8 bytes per 4x4 block.
            Assert.AreEqual(256L * 256 * 8, TextureReport.VideoMemory(1024, 1024, 1, GraphicsFormat.RGBA_DXT1_SRGB));

            // 11 mip levels, 1024 down to 1; levels smaller than a block still take one block.
            long blocks = 65536 + 16384 + 4096 + 1024 + 256 + 64 + 16 + 4 + 1 + 1 + 1;
            Assert.AreEqual(blocks * 8, TextureReport.VideoMemory(1024, 1024, 11, GraphicsFormat.RGBA_DXT1_SRGB));
        }

        [Test]
        public void VideoMemory_NoFormat_IsZero()
        {
            Assert.AreEqual(0, TextureReport.VideoMemory(64, 64, 1, GraphicsFormat.None));
        }

        [Test]
        public void Measure_ReadsImportedTexture()
        {
            Directory.CreateDirectory(Root);
            File.WriteAllBytes(Root + "/tex.png", Png);
            File.WriteAllText(Root + "/notATexture.txt", "text");
            AssetDatabase.Refresh();

            var items = TextureReport.Measure(
                new[] { Root + "/tex.png", Root + "/notATexture.txt", Root + "/missing.png" },
                path => path.EndsWith("tex.png"));

            Assert.AreEqual(1, items.Count, "assets that are not textures are skipped");
            var item = items[0];
            Assert.AreEqual(Root + "/tex.png", item.Path);
            Assert.AreEqual("Texture2D", item.TypeName);
            Assert.IsTrue(item.Used);
            Assert.AreEqual(1, item.Width);
            Assert.AreEqual(1, item.Height);
            Assert.AreEqual(1, item.SourceWidth);
            Assert.AreEqual(Png.Length, item.FileBytes);
            Assert.Greater(item.VideoMemoryBytes, 0);
            Assert.Greater(item.MaxSize, 0);
            Assert.IsNotEmpty(item.Format);
        }

        [Test]
        public void Measure_ReturnsNullWhenCancelled()
        {
            Assert.IsNull(TextureReport.Measure(new[] { "Assets/a.png" }, null, (label, progress) => true));
        }
    }

    public class LocalizationTests
    {
        private static readonly Regex Placeholder = new Regex(@"\{\d+\}");

        [TearDown]
        public void BackToEnglish()
        {
            L.Use(0);
        }

        [OneTimeTearDown]
        public void BackToTheUsersLanguage()
        {
            L.Use(L.Setting);
        }

        [Test]
        public void EveryInterfaceText_HasEveryTranslation()
        {
            var used = InterfaceTextsInSource();
            Assert.Greater(used.Count, 100, "the source scan found suspiciously few texts");

            var problems = new List<string>();
            foreach (var text in used)
            {
                if (!Translations.Table.TryGetValue(text, out var translations))
                {
                    problems.Add("no translations: " + text);
                    continue;
                }

                if (translations.Length != L.LanguageNames.Length - 1)
                {
                    problems.Add("wrong number of translations: " + text);
                    continue;
                }

                for (int i = 0; i < translations.Length; i++)
                {
                    var language = L.LanguageNames[i + 1];
                    if (string.IsNullOrWhiteSpace(translations[i]))
                    {
                        problems.Add($"empty {language} translation: {text}");
                    }
                    else if (Placeholders(translations[i]) != Placeholders(text))
                    {
                        problems.Add($"{language} translation has different placeholders: {text}");
                    }
                    else if (translations[i].Count(c => c == '\n') != text.Count(c => c == '\n'))
                    {
                        problems.Add($"{language} translation has different line breaks: {text}");
                    }
                    else
                    {
                        // Would throw on stray braces.
                        string.Format(translations[i], "a", "b", "c", "d", "e", "f");
                    }
                }
            }

            foreach (var key in Translations.Table.Keys)
            {
                if (!used.Contains(key)) problems.Add("translated but not used anywhere: " + key);
            }

            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        [Test]
        public void Lookup_ReturnsTheChosenLanguage_AndFallsBackToEnglish()
        {
            L.Use(0);
            Assert.AreEqual("Cancel", L.T("Cancel"));

            L.Use(1);
            Assert.AreEqual("Отмена", L.T("Cancel"));
            Assert.AreEqual("Причина: x", L.F("Reason: {0}", "x"));
            Assert.AreEqual("a text without translation", L.T("a text without translation"));

            L.Use(2);
            Assert.AreEqual("キャンセル", L.T("Cancel"));

            L.Use(L.LanguageNames.Length - 1);
            Assert.AreEqual("Cancelar", L.T("Cancel"));
        }

        [Test]
        public void EightLanguages()
        {
            Assert.AreEqual(8, L.LanguageNames.Length);
            Assert.AreEqual("English", L.LanguageNames[0]);
        }

        private static string Placeholders(string text)
        {
            return string.Join(",", Placeholder.Matches(text).Cast<Match>().Select(m => m.Value).Distinct().OrderBy(v => v));
        }

        /// <summary>Every string literal passed to L.T( or L.F( in the package's editor code.</summary>
        private static HashSet<string> InterfaceTextsInSource()
        {
            // Installed as a package: its real folder. Copied into Assets: next to the scanner script.
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(L).Assembly);
            var folder = package != null
                ? Path.Combine(package.resolvedPath, "Editor")
                : Path.GetDirectoryName(Path.GetFullPath(AssetDatabase.FindAssets("AssetUsageScanner t:MonoScript")
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .First(p => p.EndsWith("/AssetUsageScanner.cs"))));

            var texts = new HashSet<string>();
            foreach (var file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
            {
                var name = Path.GetFileName(file);
                if (name == "L.cs" || name.StartsWith("Translations")) continue;

                var source = File.ReadAllText(file);
                foreach (Match call in Regex.Matches(source, @"\bL\.(?:T|F)\("))
                {
                    var text = ReadConcatenatedLiterals(source, call.Index + call.Length);
                    Assert.IsNotNull(text,
                        $"{name}: L.T / L.F must be given a string literal so the text can be translated");
                    texts.Add(text);
                }
            }
            return texts;
        }

        // Reads "a" + "b" + ... starting at the given position; null when it is not a literal.
        private static string ReadConcatenatedLiterals(string source, int i)
        {
            var text = new StringBuilder();
            while (true)
            {
                while (char.IsWhiteSpace(source[i])) i++;
                if (source[i] != '"') return null;
                i++;

                while (source[i] != '"')
                {
                    if (source[i] != '\\')
                    {
                        text.Append(source[i++]);
                        continue;
                    }

                    switch (source[i + 1])
                    {
                        case 'n': text.Append('\n'); i += 2; break;
                        case 't': text.Append('\t'); i += 2; break;
                        case 'u':
                            text.Append((char)Convert.ToInt32(source.Substring(i + 2, 4), 16));
                            i += 6;
                            break;
                        default: text.Append(source[i + 1]); i += 2; break;
                    }
                }
                i++;

                while (char.IsWhiteSpace(source[i])) i++;
                if (source[i] != '+') return text.ToString();
                i++;
            }
        }
    }
}
