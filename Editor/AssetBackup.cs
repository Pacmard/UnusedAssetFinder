using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>
    /// Moves asset files out of the project into a backup folder next to Assets, and back.
    ///
    /// Each file travels with its .meta, so a restored asset keeps its GUID and every
    /// reference to it keeps working. The backup mirrors the original folder layout:
    /// &lt;project&gt;/UnusedAssets_Backup/&lt;session&gt;/Assets/...
    ///
    /// Plain file operations only — callers refresh the AssetDatabase afterwards.
    /// </summary>
    public static class AssetBackup
    {
        public const string FolderName = "UnusedAssets_Backup";

        public class Session
        {
            public string Name;
            public string FullPath;
            public int FileCount;
            public long SizeBytes;
        }

        public class RestoreResult
        {
            public int Restored;

            /// <summary>Project paths that were not restored because something already exists there.</summary>
            public readonly List<string> Conflicts = new List<string>();

            public readonly List<string> Errors = new List<string>();
        }

        public static string ProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        public static string BackupRoot => Path.Combine(ProjectRoot, FolderName);

        /// <summary>Existing backup sessions, newest first.</summary>
        public static List<Session> ListSessions()
        {
            var sessions = new List<Session>();
            if (!Directory.Exists(BackupRoot)) return sessions;

            foreach (var dir in Directory.GetDirectories(BackupRoot))
            {
                var session = new Session { Name = Path.GetFileName(dir), FullPath = dir };
                foreach (var file in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
                {
                    if (IsMeta(file)) continue;
                    session.FileCount++;
                    session.SizeBytes += new FileInfo(file).Length;
                }
                if (session.FileCount > 0) sessions.Add(session);
            }

            sessions.Sort((a, b) => string.CompareOrdinal(b.Name, a.Name));
            return sessions;
        }

        /// <summary>
        /// Permanently deletes one backup session. Refuses anything that is not a folder
        /// directly inside the backup folder.
        /// </summary>
        public static void DeleteSession(string sessionPath)
        {
            var root = Path.GetFullPath(BackupRoot);
            var full = Path.GetFullPath(sessionPath);
            if (!string.Equals(Path.GetDirectoryName(full), root, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Not a backup session: " + sessionPath);
            }

            if (Directory.Exists(full)) Directory.Delete(full, true);
            if (Directory.Exists(root) && !Directory.EnumerateFileSystemEntries(root).Any()) Directory.Delete(root);
        }

        /// <summary>
        /// Moves the given assets (project-relative paths such as "Assets/Tex/a.png") into a new
        /// backup session. Paths that could not be moved are added to <paramref name="failed"/>.
        /// Returns the session folder, or null when nothing was moved.
        /// </summary>
        public static string MoveToBackup(IEnumerable<string> assetPaths, List<string> failed)
        {
            var projectRoot = ProjectRoot;
            var sessionName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            var sessionPath = Path.Combine(BackupRoot, sessionName);
            for (int n = 2; Directory.Exists(sessionPath); n++)
            {
                sessionPath = Path.Combine(BackupRoot, sessionName + "_" + n);
            }

            var moved = 0;
            foreach (var assetPath in assetPaths)
            {
                var source = Path.Combine(projectRoot, assetPath);
                var target = Path.Combine(sessionPath, assetPath);
                try
                {
                    if (!File.Exists(source)) throw new FileNotFoundException("File not found.", source);
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    MoveWithMeta(source, target);
                    moved++;
                }
                catch (Exception e)
                {
                    failed?.Add(assetPath);
                    Debug.LogWarning($"Unused Asset Finder: could not move '{assetPath}' to the backup: {e.Message}");
                }
            }

            return moved > 0 ? sessionPath : null;
        }

        /// <summary>
        /// Moves every file of a backup session back to where it came from. A file whose original
        /// location is occupied stays in the backup and is reported as a conflict.
        /// </summary>
        public static RestoreResult Restore(string sessionPath)
        {
            var result = new RestoreResult();
            if (!Directory.Exists(sessionPath)) return result;

            var projectRoot = ProjectRoot;
            var files = Directory.EnumerateFiles(sessionPath, "*", SearchOption.AllDirectories)
                .Where(f => !IsMeta(f))
                .ToList();

            foreach (var file in files)
            {
                var relative = file.Substring(sessionPath.Length).TrimStart('\\', '/');
                var target = Path.Combine(projectRoot, relative);
                var projectPath = relative.Replace('\\', '/');
                try
                {
                    if (File.Exists(target) || Directory.Exists(target))
                    {
                        result.Conflicts.Add(projectPath);
                        continue;
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    MoveWithMeta(file, target);
                    result.Restored++;
                }
                catch (Exception e)
                {
                    result.Errors.Add($"{projectPath}: {e.Message}");
                }
            }

            DeleteEmptyDirectories(sessionPath);
            if (Directory.Exists(BackupRoot) && !Directory.EnumerateFileSystemEntries(BackupRoot).Any())
            {
                Directory.Delete(BackupRoot);
            }
            return result;
        }

        /// <summary>
        /// Deletes the folders the given asset paths lived in when they are now empty, walking
        /// up towards Assets (never deleting Assets itself). Returns the deleted folders.
        /// </summary>
        public static List<string> RemoveEmptyParentFolders(IEnumerable<string> removedAssetPaths)
        {
            var projectRoot = ProjectRoot;
            var deleted = new List<string>();

            // Deepest first, so a parent is checked after its children are gone.
            var folders = removedAssetPaths
                .Select(p => Path.GetDirectoryName(p)?.Replace('\\', '/'))
                .Where(f => !string.IsNullOrEmpty(f))
                .Distinct()
                .OrderByDescending(f => f.Length)
                .ToList();

            foreach (var start in folders)
            {
                var folder = start;
                while (!string.IsNullOrEmpty(folder) &&
                       !string.Equals(folder, "Assets", StringComparison.OrdinalIgnoreCase) &&
                       folder.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
                {
                    var full = Path.Combine(projectRoot, folder);
                    if (!Directory.Exists(full) || Directory.EnumerateFileSystemEntries(full).Any()) break;

                    try
                    {
                        Directory.Delete(full);
                        var meta = full + ".meta";
                        if (File.Exists(meta)) File.Delete(meta);
                        deleted.Add(folder);
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"Unused Asset Finder: could not remove empty folder '{folder}': {e.Message}");
                        break;
                    }

                    folder = Path.GetDirectoryName(folder)?.Replace('\\', '/');
                }
            }

            return deleted;
        }

        private static bool IsMeta(string path)
        {
            return path.EndsWith(".meta", StringComparison.OrdinalIgnoreCase);
        }

        // The .meta goes first: if the asset itself then fails to move, the .meta is put back
        // and the asset is left exactly as it was.
        private static void MoveWithMeta(string source, string target)
        {
            var sourceMeta = source + ".meta";
            var targetMeta = target + ".meta";
            var metaMoved = false;

            if (File.Exists(sourceMeta))
            {
                File.Move(sourceMeta, targetMeta);
                metaMoved = true;
            }

            try
            {
                File.Move(source, target);
            }
            catch
            {
                if (metaMoved) File.Move(targetMeta, sourceMeta);
                throw;
            }
        }

        private static void DeleteEmptyDirectories(string root)
        {
            if (!Directory.Exists(root)) return;
            foreach (var dir in Directory.GetDirectories(root))
            {
                DeleteEmptyDirectories(dir);
            }
            if (!Directory.EnumerateFileSystemEntries(root).Any()) Directory.Delete(root);
        }
    }
}
