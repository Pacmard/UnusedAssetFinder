using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>
    /// Reclaims the disk space that import caches of deleted assets keep in Library/Artifacts.
    /// </summary>
    public static class ImportCacheCleaner
    {
        private static string ProjectRoot => AssetBackup.ProjectRoot;

        // Unsaved Prefab Mode edits are lost when the editor exits.
        private static bool ConfirmNotInPrefabMode(string action)
        {
            if (PrefabStageUtility.GetCurrentPrefabStage() == null) return true;
            EditorUtility.DisplayDialog(L.T("Clean Import Cache"), action, L.T("OK"));
            return false;
        }

        public static void Run()
        {
            // Import caches of deleted assets stay in Library/Artifacts while the editor runs.
            // Unity removes unused artifacts by itself on the next start when "Remove unused
            // Artifacts on Restart" is enabled (the default), so a plain restart is the cheap
            // first step. The full rebuild deletes the whole cache and forces a complete reimport;
            // it is the fallback for when a restart does not reclaim the space.
            var gcEnabled = EditorUserSettings.artifactGarbageCollection;

            var choice = EditorUtility.DisplayDialogComplex(
                L.T("Clean Import Cache"),
                L.T("Caches of deleted assets stay in Library/Artifacts until the editor restarts.") + "\n\n" +
                L.T("Restart Editor: Unity removes unused caches on startup.") + " " +
                (gcEnabled
                    ? L.T("(Project Settings → Editor → Remove unused Artifacts on Restart is ON.)")
                    : L.T("This is currently OFF: enable Project Settings → Editor → Remove unused Artifacts on Restart first.")) +
                "\n\n" +
                L.T("Full Rebuild: deletes the entire import cache and reimports the whole project. Use it only if a restart did not free the space; on big projects it takes a long time."),
                L.T("Restart Editor"), L.T("Cancel"), L.T("Full Rebuild…"));

            if (choice == 1) return;
            if (!ConfirmNotInPrefabMode(L.T("Exit Prefab Mode before restarting the editor."))) return;

            if (choice == 0)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                AssetDatabase.SaveAssets();
                EditorApplication.OpenProject(ProjectRoot);
                return;
            }

            FullCacheRebuild();
        }

        private static void FullCacheRebuild()
        {
            // The artifact database is locked while the editor runs, hence the restart dance:
            // a detached PowerShell script waits for the editor to exit, deletes the cache and
            // starts the editor again.
            var projectRoot = ProjectRoot;

            if (Application.platform != RuntimePlatform.WindowsEditor)
            {
                EditorUtility.DisplayDialog(
                    L.T("Clean Import Cache"),
                    L.T("The automatic full rebuild is Windows-only. To do it manually:\n1. Close the editor.\n2. In the project folder, delete Library/Artifacts, Library/ArtifactDB and Library/SourceAssetDB.\n3. Reopen the project — Unity will reimport it and rebuild a fresh cache."),
                    L.T("OK"));
                return;
            }

            if (!EditorUtility.DisplayDialog(
                    L.T("Clean Import Cache"),
                    L.T("This will:\n1. Close the editor immediately (scenes are saved first).\n2. Delete Library/Artifacts, ArtifactDB and SourceAssetDB.\n3. Reopen the project — Unity will reimport everything.\n\nThe result is written to Logs/UnusedAssetFinder_CleanCache.log.\n\nContinue?"),
                    L.T("Clean and Restart"), L.T("Cancel")))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            AssetDatabase.SaveAssets();

            // PowerShell single-quoted literal: only ' needs escaping, everything else is verbatim.
            string Q(string s) => "'" + s.Replace("'", "''") + "'";

            // Relaunch with the arguments this editor was started with (Unity Hub passes licensing
            // and session arguments), making sure the project path is among them.
            var args = Environment.GetCommandLineArgs().Skip(1)
                .Select(a => string.Equals(a, "-createProject", StringComparison.OrdinalIgnoreCase) ? "-projectPath" : a)
                .ToList();
            if (!args.Any(a => string.Equals(a, "-projectPath", StringComparison.OrdinalIgnoreCase)))
            {
                args.Add("-projectPath");
                args.Add(projectRoot);
            }
            // Start-Process joins the list with spaces, so arguments containing spaces need quotes.
            string A(string a) => Q(a.IndexOfAny(new[] { ' ', '\t' }) >= 0 && !a.StartsWith("\"") ? "\"" + a + "\"" : a);

            var lib = Path.Combine(projectRoot, "Library");
            var logDir = Path.Combine(projectRoot, "Logs");
            Directory.CreateDirectory(logDir);
            var pid = System.Diagnostics.Process.GetCurrentProcess().Id;

            var databases = new[] { "ArtifactDB", "ArtifactDB-lock", "SourceAssetDB", "SourceAssetDB-lock" }
                .Select(f => Q(Path.Combine(lib, f)));

            var script =
                $"$log = {Q(Path.Combine(logDir, "UnusedAssetFinder_CleanCache.log"))}\n" +
                "function Log($m) { Add-Content -LiteralPath $log -Value ('{0} {1}' -f (Get-Date -Format s), $m) -Encoding UTF8 }\n" +
                $"Wait-Process -Id {pid} -ErrorAction SilentlyContinue\n" +
                "Start-Sleep -Seconds 2\n" +
                "try {\n" +
                // Databases first: if one is still locked, stop before touching the artifacts,
                // so the database never points at files that are gone.
                $"  foreach ($f in @({string.Join(",", databases)})) {{\n" +
                "    if (Test-Path -LiteralPath $f) { Remove-Item -LiteralPath $f -Force -ErrorAction Stop }\n" +
                "  }\n" +
                $"  $artifacts = {Q(Path.Combine(lib, "Artifacts"))}\n" +
                "  if (Test-Path -LiteralPath $artifacts) { Remove-Item -LiteralPath $artifacts -Recurse -Force -ErrorAction Stop }\n" +
                "  Log 'Import cache removed.'\n" +
                "} catch {\n" +
                "  Log ('Cleanup stopped: ' + $_.Exception.Message)\n" +
                "}\n" +
                "try {\n" +
                $"  Start-Process -FilePath {Q(EditorApplication.applicationPath)} -ArgumentList @({string.Join(",", args.Select(A))}) -ErrorAction Stop\n" +
                "} catch {\n" +
                "  Log ('Could not restart the editor: ' + $_.Exception.Message)\n" +
                "}\n" +
                "Remove-Item -LiteralPath $PSCommandPath -Force -ErrorAction SilentlyContinue\n";

            var scriptPath = Path.Combine(Path.GetTempPath(), $"UnusedAssetFinder_CleanCache_{pid}.ps1");
            // BOM so PowerShell 5.1 reads non-ASCII project paths correctly.
            File.WriteAllText(scriptPath, script, new System.Text.UTF8Encoding(true));

            // The script's first step waits for this editor to exit. If PowerShell is gone
            // within a moment, it never ran (blocked by policy, missing, ...): closing the
            // editor now would leave the user with nothing reopening it.
            System.Diagnostics.Process process = null;
            string startError = null;
            try
            {
                process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{scriptPath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                });
            }
            catch (Exception e)
            {
                startError = e.Message;
            }

            if (process == null || process.WaitForExit(1000))
            {
                EditorUtility.DisplayDialog(
                    L.T("Clean Import Cache"),
                    L.T("PowerShell could not run the cleanup script (it may be blocked by a system policy).") +
                    (startError != null ? "\n" + startError : "") +
                    "\n\n" + L.T("Nothing was deleted and the editor stays open."),
                    L.T("OK"));
                return;
            }

            EditorApplication.Exit(0);
        }
    }
}
