using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>
    /// Finds asset files under Assets whose contents are byte-for-byte identical — the same
    /// texture shipped with three versions of an avatar, for example.
    ///
    /// Reads files only; nothing is imported, loaded or changed.
    /// </summary>
    public static class DuplicateScanner
    {
        public class Group
        {
            public long FileSize;
            public readonly List<string> Paths = new List<string>();

            /// <summary>True when the copies' .meta files differ in more than their GUID.</summary>
            public bool ImportSettingsDiffer;

            /// <summary>Space taken by every copy but one.</summary>
            public long WastedBytes => FileSize * (Paths.Count - 1);
        }

        // Scripts and assemblies are code, not content: identical copies of those are a
        // compile problem rather than wasted space, and removing one is a different decision.
        private static readonly HashSet<string> SkippedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".meta", ".cs", ".dll", ".asmdef", ".asmref",
        };

        /// <summary>
        /// Groups of identical files of at least <paramref name="minFileSize"/> bytes, the
        /// group wasting the most space first. Returns null when cancelled.
        /// </summary>
        /// <param name="onProgress">Receives a label and 0..1 progress; return true to cancel.</param>
        public static List<Group> Find(long minFileSize, Func<string, float, bool> onProgress = null,
            string rootFolder = "Assets")
        {
            // Files of different sizes cannot be identical, so only same-size files are read.
            var bySize = new Dictionary<long, List<string>>();
            foreach (var file in EnumerateAssetFiles(rootFolder))
            {
                long size;
                try
                {
                    size = new FileInfo(file).Length;
                }
                catch
                {
                    continue;
                }
                if (size == 0 || size < minFileSize) continue;

                if (!bySize.TryGetValue(size, out var list)) bySize[size] = list = new List<string>();
                list.Add(file);
            }

            var candidates = bySize.Where(kv => kv.Value.Count > 1).ToList();
            long totalBytes = candidates.Sum(kv => kv.Key * kv.Value.Count);
            long doneBytes = 0;

            var groups = new List<Group>();
            using (var md5 = MD5.Create())
            {
                foreach (var candidate in candidates)
                {
                    var byHash = new Dictionary<string, Group>();
                    foreach (var path in candidate.Value)
                    {
                        if (onProgress != null &&
                            onProgress(path, totalBytes == 0 ? 1f : (float)((double)doneBytes / totalBytes)))
                        {
                            return null;
                        }

                        string hash;
                        try
                        {
                            using (var stream = File.OpenRead(path))
                            {
                                hash = BitConverter.ToString(md5.ComputeHash(stream));
                            }
                        }
                        catch
                        {
                            continue; // locked or unreadable: cannot be compared
                        }
                        finally
                        {
                            doneBytes += candidate.Key;
                        }

                        if (!byHash.TryGetValue(hash, out var group))
                        {
                            byHash[hash] = group = new Group { FileSize = candidate.Key };
                        }
                        group.Paths.Add(path);
                    }

                    groups.AddRange(byHash.Values.Where(g => g.Paths.Count > 1));
                }
            }

            foreach (var group in groups)
            {
                group.Paths.Sort(StringComparer.Ordinal);
                group.ImportSettingsDiffer = MetaFilesDiffer(group.Paths);
            }

            groups.Sort((a, b) =>
            {
                var bySaving = b.WastedBytes.CompareTo(a.WastedBytes);
                return bySaving != 0 ? bySaving : string.CompareOrdinal(a.Paths[0], b.Paths[0]);
            });
            return groups;
        }

        private static IEnumerable<string> EnumerateAssetFiles(string rootFolder)
        {
            if (!Directory.Exists(rootFolder)) yield break;

            var pending = new Stack<string>();
            pending.Push(rootFolder);
            while (pending.Count > 0)
            {
                var folder = pending.Pop();

                string[] files, folders;
                try
                {
                    files = Directory.GetFiles(folder);
                    folders = Directory.GetDirectories(folder);
                }
                catch
                {
                    continue;
                }

                foreach (var file in files)
                {
                    var name = Path.GetFileName(file);
                    if (IsHiddenFromUnity(name) || SkippedExtensions.Contains(Path.GetExtension(name))) continue;
                    yield return file.Replace('\\', '/');
                }

                foreach (var sub in folders)
                {
                    if (!IsHiddenFromUnity(Path.GetFileName(sub))) pending.Push(sub);
                }
            }
        }

        // Unity does not import these, so they are not assets.
        private static bool IsHiddenFromUnity(string name)
        {
            return name.StartsWith(".", StringComparison.Ordinal) || name.EndsWith("~", StringComparison.Ordinal);
        }

        private static bool MetaFilesDiffer(List<string> paths)
        {
            string first = null;
            foreach (var path in paths)
            {
                string meta;
                try
                {
                    // Everything but the GUID line, which is different by definition.
                    meta = string.Join("\n", File.ReadAllLines(path + ".meta")
                        .Where(line => !line.StartsWith("guid:", StringComparison.Ordinal)));
                }
                catch
                {
                    continue;
                }

                if (first == null) first = meta;
                else if (meta != first) return true;
            }
            return false;
        }
    }
}
