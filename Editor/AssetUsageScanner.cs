using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Pacmard.UnusedAssetFinder
{
    // Kinds of asset files the scan can report as unused.
    [Flags]
    public enum AssetKinds
    {
        None = 0,
        Materials = 1 << 0,
        Textures = 1 << 1,
        Models = 1 << 2,
        Meshes = 1 << 3,
        Animations = 1 << 4,
        Audio = 1 << 5,
        Prefabs = 1 << 6,
    }

    // Determines which asset files in the project are never actually used.
    //
    // Roots of the search:
    //  - every scene under Assets: the full object-reference graph reachable from scene content
    //    (components, materials, animator controllers/clips, ScriptableObjects, prefab instances
    //    and their source prefabs, scene lighting data, etc.);
    //  - project settings (player icons, splash logos, cursor, render pipeline assets, preloaded assets);
    //  - everything inside Resources folders (always built, loadable by name);
    //  - assets assigned to an AssetBundle;
    //  - Addressables settings (groups and the assets entered in them);
    //  - optionally every prefab in the project, placed in a scene or not.
    //
    // Besides object references, text fields are checked for asset GUIDs and asset paths
    // (Addressables AssetReference and similar): whatever they name counts as used.
    //
    // Candidates are tracked as paths, not loaded objects: on large projects loading every
    // texture just to list it would cost gigabytes of memory. Only assets actually referenced
    // by scanned scenes get loaded (Unity loads those while opening the scenes anyway).
    //
    // Deliberately has zero compile-time dependency on VRCFury / Modular Avatar / VRChat SDK:
    // walking generic SerializedObject/SerializedProperty data covers any component type,
    // including third-party ones, without needing their assemblies referenced.
    //
    // Not tracked: references made from code (names built at run time, Resources.Load, ...).
    public static class AssetUsageScanner
    {
        public struct UnusedItem
        {
            public string Path;
            public string TypeName;
        }

        public class Options
        {
            // Folders whose assets are never listed. Scenes inside them are still
            // scanned: skipping a scene could only make used assets look unused.
            public IEnumerable<string> ExcludeFolders;

            // Count every prefab, and everything it references, as used.
            public bool TreatPrefabsAsUsed = true;

            public AssetKinds Kinds = AssetKinds.Materials | AssetKinds.Textures;

            // Folders whose assets are configuration that ships with the project even though
            // no scene references it. Everything in them is read like scene content.
            public IEnumerable<string> SettingsFolders = new[] { "Assets/AddressableAssetsData" };

            // Receives a label and 0..1 progress; return true to cancel.
            public Func<string, float, bool> OnProgress;
        }

        public class Result
        {
            public readonly List<UnusedItem> Unused = new List<UnusedItem>();
            public int TotalCandidates;

            // Candidate files that turned out to be used (for per-folder statistics).
            public readonly List<string> UsedCandidatePaths = new List<string>();

            // Candidate files that count as used only because of Options.TreatPrefabsAsUsed:
            // nothing needs them except prefabs that are not placed in any scene. Empty when the
            // option is off (they are in Unused then).
            public readonly List<UnusedItem> UsedOnlyByUnplacedPrefabs = new List<UnusedItem>();

            public readonly List<string> ScannedScenePaths = new List<string>();
            public readonly List<string> FailedScenePaths = new List<string>();
            public readonly List<string> Warnings = new List<string>();

            // Components whose script is missing; their references could not be read.
            public int MissingScriptCount;

            // Non-null when the scan could not see every scene, so the Unused list may contain
            // assets that are actually in use. Deleting based on such a result is unsafe.
            public string BlockingError;

            internal HashSet<string> UsedPaths = new HashSet<string>();
            internal Dictionary<string, Reason> Reasons = new Dictionary<string, Reason>();

            // What was in use before unplaced prefabs were counted; null when they never were.
            internal HashSet<string> UsedWithoutUnplacedPrefabs;

            // Turns the result into what a scan with Options.TreatPrefabsAsUsed off
            // would have given, without scanning again: files in
            // UsedOnlyByUnplacedPrefabs move to Unused.
            public void StopCountingUnplacedPrefabs()
            {
                if (UsedWithoutUnplacedPrefabs == null) return;

                UsedPaths = UsedWithoutUnplacedPrefabs;
                UsedWithoutUnplacedPrefabs = null;

                Unused.AddRange(UsedOnlyByUnplacedPrefabs);
                Unused.Sort((a, b) => string.CompareOrdinal(a.Path, b.Path));
                UsedOnlyByUnplacedPrefabs.Clear();
                UsedCandidatePaths.RemoveAll(path => !UsedPaths.Contains(path));
            }

            public bool IsUsed(string assetPath)
            {
                return assetPath != null && UsedPaths.Contains(assetPath);
            }

            // Why an asset counts as used, or null when the scan found nothing using it.
            public Explanation Explain(string assetPath)
            {
                if (!IsUsed(assetPath)) return null;

                var explanation = new Explanation();
                var seen = new HashSet<string> { assetPath };
                var current = assetPath;
                while (Reasons.TryGetValue(current, out var reason))
                {
                    if (reason.ViaAsset == null)
                    {
                        explanation.Root = reason.Note;
                        break;
                    }

                    explanation.Chain.Add(reason.ViaAsset);
                    if (!seen.Add(reason.ViaAsset)) break;
                    current = reason.ViaAsset;
                }
                return explanation;
            }
        }

        public class Explanation
        {
            // Asset files leading to the asset, nearest referrer first.
            public readonly List<string> Chain = new List<string>();

            // What keeps the last asset of the chain (or the asset itself, when the chain is
            // empty): a scene object, a project setting, a Resources folder, ... May be null.
            public string Root;
        }

        // Why an asset path counts as used: through another asset, or a root described by a note.
        internal struct Reason
        {
            public string ViaAsset;
            public string Note;
        }

        public static Result Scan(Options options)
        {
            options = options ?? new Options();
            var result = new Result();

            // OpenScene throws in Play Mode: every scene would fail and everything would look unused.
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                result.BlockingError = L.T("Scenes cannot be opened in Play Mode. Exit Play Mode and scan again.");
                return result;
            }

            var excludeArr = (options.ExcludeFolders ?? Array.Empty<string>())
                .Select(NormalizeFolder)
                .Where(f => !string.IsNullOrEmpty(f))
                .ToArray();

            // Asset paths on Windows/macOS are case-insensitive, and folders are often typed by hand.
            bool IsExcluded(string path)
            {
                if (string.IsNullOrEmpty(path)) return false;
                path = path.Replace('\\', '/');
                return excludeArr.Any(f =>
                    string.Equals(path, f, StringComparison.OrdinalIgnoreCase) ||
                    path.StartsWith(f + "/", StringComparison.OrdinalIgnoreCase));
            }

            var candidates = GatherCandidatePaths(options.Kinds, IsExcluded);
            result.TotalCandidates = candidates.Count;

            var scenePaths = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            var walker = new Walker(result.UsedPaths, result.Reasons);
            var cancelled = false;

            bool Report(string label, float progress)
            {
                if (options.OnProgress != null && options.OnProgress(label, progress)) cancelled = true;
                return cancelled;
            }

            // Roots that do not depend on any scene. These go through the import database
            // (paths only), so nothing gets loaded. Prefabs are added after the scenes.
            if (!Report(L.T("Collecting references from Resources folders, AssetBundles and prefabs…"), 0f))
            {
                try
                {
                    // Resources assets themselves stay listed (flagged as risky): only code can
                    // tell whether a particular one is ever loaded.
                    walker.AddDependencyClosure(FindResourcesAssetPaths(),
                        L.T("it is in a Resources folder, which is always included in builds"), markRoots: false);

                    foreach (var bundle in AssetDatabase.GetAllAssetBundleNames())
                    {
                        walker.AddDependencyClosure(AssetDatabase.GetAssetPathsFromAssetBundle(bundle),
                            L.F("it is assigned to the AssetBundle '{0}'", bundle), markRoots: true);
                    }
                }
                catch (Exception e)
                {
                    result.Warnings.Add(L.F("Failed to collect references from Resources folders, AssetBundles or prefabs: {0}", e.Message));
                }
            }

            var previousSetup = EditorSceneManager.GetSceneManagerSetup();

            try
            {
                if (!cancelled)
                {
                    try
                    {
                        walker.EnqueueProjectSettings();
                        walker.EnqueueSettingsFolders(options.SettingsFolders);
                        walker.Drain();
                    }
                    catch (Exception e)
                    {
                        walker.ClearPending();
                        result.Warnings.Add(L.F(
                            "Failed to read project settings; icons, splash logos and render pipeline assets may be listed as unused: {0}",
                            e.Message));
                    }
                }

                for (int i = 0; i < scenePaths.Count && !cancelled; i++)
                {
                    var path = scenePaths[i];
                    if (Report(L.F("Scanning scene {0}/{1}: {2}", i + 1, scenePaths.Count, path), (float)i / scenePaths.Count)) break;

                    try
                    {
                        // A damaged scene file does not make OpenScene throw. Unity loads whatever
                        // it could parse (possibly nothing) and reports a perfectly valid scene, so
                        // the damage has to be detected separately: by Unity's own error message
                        // and by comparing the loaded object count with the file.
                        var loadProblem = false;
                        Application.LogCallback onLog = (condition, stackTrace, type) =>
                        {
                            if (type == LogType.Error && condition != null &&
                                condition.StartsWith("Problem detected while opening the Scene file", StringComparison.Ordinal))
                            {
                                loadProblem = true;
                            }
                        };

                        Scene scene;
                        Application.logMessageReceived += onLog;
                        try
                        {
                            scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                        }
                        finally
                        {
                            Application.logMessageReceived -= onLog;
                        }

                        if (!scene.IsValid() || !scene.isLoaded)
                        {
                            throw new InvalidOperationException(L.T("Unity could not load the scene."));
                        }
                        if (loadProblem)
                        {
                            throw new InvalidOperationException(
                                L.T("Unity reported a problem while opening the scene file; it is probably truncated or corrupted."));
                        }

                        var roots = scene.GetRootGameObjects();
                        var loadedObjects = roots.Sum(r => r.GetComponentsInChildren<Transform>(true).Length);
                        var objectsInFile = CountGameObjectsInSceneFile(path);
                        if (loadedObjects < objectsInFile)
                        {
                            throw new InvalidOperationException(L.F(
                                "only {0} of the {1} objects in the file were loaded; the file is probably corrupted (an unresolved merge conflict, for example).",
                                loadedObjects, objectsInFile));
                        }

                        walker.BeginScene(path);

                        // Scene-level references that don't live on any GameObject.
                        walker.EnqueueSceneLighting();

                        foreach (var root in roots)
                        {
                            walker.Enqueue(root);
                        }

                        // Must finish before the next OpenScene destroys this scene's objects.
                        walker.Drain();
                        result.ScannedScenePaths.Add(path);
                    }
                    catch (Exception e)
                    {
                        walker.ClearPending();
                        result.FailedScenePaths.Add(path);
                        result.Warnings.Add(L.F("Failed to scan scene '{0}': {1}", path, e.Message));
                    }
                }

                // Every prefab, placed or not. Done last, and from the import database, so that
                // what is kept by nothing but unplaced prefabs can be reported separately.
                if (options.TreatPrefabsAsUsed && !cancelled)
                {
                    Report(L.T("Collecting references from Resources folders, AssetBundles and prefabs…"), 1f);
                    result.UsedWithoutUnplacedPrefabs = new HashSet<string>(result.UsedPaths);
                    try
                    {
                        walker.AddDependencyClosure(
                            AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" })
                                .Select(AssetDatabase.GUIDToAssetPath)
                                .Where(p => p.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)),
                            L.T("it is a prefab, and the option to treat every prefab as used is on"), markRoots: true);
                    }
                    catch (Exception e)
                    {
                        result.Warnings.Add(L.F("Failed to collect references from Resources folders, AssetBundles or prefabs: {0}", e.Message));
                    }
                }
            }
            finally
            {
                RestoreSceneSetup(previousSetup, result);
            }

            if (cancelled)
            {
                result.BlockingError = L.T("The scan was cancelled before every scene was checked. Deletion is disabled.");
            }
            else if (scenePaths.Count == 0)
            {
                result.BlockingError =
                    L.T("No scenes were found in Assets, so nearly every asset looks unused. Deletion is disabled.");
            }
            else if (result.FailedScenePaths.Count > 0)
            {
                result.BlockingError = L.F(
                    "{0} scene(s) could not be scanned. Assets used only by them are listed as unused, so deletion is disabled. Fix or remove those scenes and rescan.",
                    result.FailedScenePaths.Count);
            }

            result.MissingScriptCount = walker.MissingScriptCount;
            if (walker.MissingScriptCount > 0)
            {
                result.Warnings.Add(L.F(
                    "{0} component(s) have a missing script (for example on '{1}'). Their data cannot be read, so assets referenced only by them are listed as unused. This usually means a package such as VRChat SDK, VRCFury or Modular Avatar is not installed. Install it and rescan before deleting anything.",
                    walker.MissingScriptCount, walker.MissingScriptExample));
            }

            foreach (var candidate in candidates)
            {
                if (!result.UsedPaths.Contains(candidate.Path))
                {
                    result.Unused.Add(candidate);
                    continue;
                }

                result.UsedCandidatePaths.Add(candidate.Path);
                if (result.UsedWithoutUnplacedPrefabs != null && !result.UsedWithoutUnplacedPrefabs.Contains(candidate.Path))
                {
                    result.UsedOnlyByUnplacedPrefabs.Add(candidate);
                }
            }

            return result;
        }

        public static string NormalizeFolder(string folder)
        {
            return (folder ?? string.Empty).Trim().Replace('\\', '/').TrimEnd('/');
        }

        private static List<UnusedItem> GatherCandidatePaths(AssetKinds kinds, Func<string, bool> isExcluded)
        {
            var results = new List<UnusedItem>();
            var seenPaths = new HashSet<string>();

            // FindAssets matches sub-assets too: "t:Material" also returns FBX files with
            // embedded materials. Only standalone files can be deleted, so a candidate's *main*
            // asset type decides — read via GetMainAssetTypeAtPath, which uses import metadata
            // without loading the asset itself. `classify` returns the display type, or null
            // when the file is not of the kind being collected.
            void AddPaths(string filter, Func<string, Type, string> classify)
            {
                foreach (var guid in AssetDatabase.FindAssets(filter, new[] { "Assets" }))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (seenPaths.Contains(path)) continue;
                    if (isExcluded(path) || AssetDatabase.IsValidFolder(path)) continue;

                    var mainType = AssetDatabase.GetMainAssetTypeAtPath(path);
                    var typeName = mainType == null ? null : classify(path, mainType);
                    if (typeName == null) continue;

                    seenPaths.Add(path);
                    results.Add(new UnusedItem { Path = path, TypeName = typeName });
                }
            }

            Func<string, Type, string> OfType(Type baseType)
            {
                return (path, mainType) => baseType.IsAssignableFrom(mainType) ? mainType.Name : null;
            }

            bool IsPrefabFile(string path) => path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase);

            if ((kinds & AssetKinds.Materials) != 0) AddPaths("t:Material", OfType(typeof(Material)));
            // Covers Texture2D/3D, Cubemap, RenderTexture, texture arrays.
            if ((kinds & AssetKinds.Textures) != 0) AddPaths("t:Texture", OfType(typeof(Texture)));
            if ((kinds & AssetKinds.Meshes) != 0) AddPaths("t:Mesh", OfType(typeof(Mesh)));
            if ((kinds & AssetKinds.Audio) != 0) AddPaths("t:AudioClip", OfType(typeof(AudioClip)));

            if ((kinds & AssetKinds.Animations) != 0)
            {
                AddPaths("t:AnimationClip", OfType(typeof(AnimationClip)));
                // Also matches AnimatorController and AnimatorOverrideController.
                AddPaths("t:RuntimeAnimatorController", OfType(typeof(RuntimeAnimatorController)));
                AddPaths("t:AvatarMask", OfType(typeof(AvatarMask)));
            }

            // Model files (FBX, OBJ, ...) and prefabs both have a GameObject as their main asset.
            if ((kinds & AssetKinds.Models) != 0)
            {
                AddPaths("t:Model", (path, mainType) =>
                    mainType == typeof(GameObject) && !IsPrefabFile(path) ? "Model" : null);
            }
            if ((kinds & AssetKinds.Prefabs) != 0)
            {
                AddPaths("t:Prefab", (path, mainType) =>
                    mainType == typeof(GameObject) && IsPrefabFile(path) ? "Prefab" : null);
            }

            return results;
        }

        // Assets in Resources folders are always built and can be loaded by name, so whatever
        // they reference is in use even when no scene points at it (TMP Settings, for example).
        private static IEnumerable<string> FindResourcesAssetPaths()
        {
            foreach (var path in AssetDatabase.GetAllAssetPaths())
            {
                if (!path.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase)) continue;
                if (path.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (AssetDatabase.IsValidFolder(path)) continue;
                yield return path;
            }
        }

        // Number of GameObjects a text-serialized scene file declares, or 0 when it cannot be
        // told (binary serialization, unreadable file). Prefab instance contents are not in the
        // file, so a healthy scene always loads at least this many objects.
        private static int CountGameObjectsInSceneFile(string path)
        {
            try
            {
                using (var reader = new System.IO.StreamReader(path))
                {
                    var line = reader.ReadLine();
                    if (line == null || !line.StartsWith("%YAML", StringComparison.Ordinal)) return 0;

                    var count = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.StartsWith("--- !u!1 &", StringComparison.Ordinal) &&
                            !line.EndsWith("stripped", StringComparison.Ordinal))
                        {
                            count++;
                        }
                    }
                    return count;
                }
            }
            catch
            {
                return 0;
            }
        }

        private static void RestoreSceneSetup(SceneSetup[] previousSetup, Result result)
        {
            if (previousSetup == null || previousSetup.Length == 0)
            {
                // Only an untitled scene was open, and it cannot be reopened. Do not leave the
                // user inside whichever project scene happened to be scanned last.
                try
                {
                    EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                }
                catch (Exception e)
                {
                    result.Warnings.Add(L.F("Failed to open a new empty scene after the scan: {0}", e.Message));
                }
                return;
            }

            bool allValid = previousSetup.All(s => !string.IsNullOrEmpty(s.path) && System.IO.File.Exists(s.path));
            if (!allValid)
            {
                result.Warnings.Add(L.T(
                    "One or more of the originally open scenes were new/unsaved — the original scene setup could not be restored automatically. Please reopen your scenes manually."));
                return;
            }

            try
            {
                EditorSceneManager.RestoreSceneManagerSetup(previousSetup);
            }
            catch (Exception e)
            {
                result.Warnings.Add(L.F("Failed to restore the originally open scenes: {0}", e.Message));
            }
        }

        // Walks the reference graph with an explicit stack: recursion depth would follow the
        // longest reference chain, and a stack overflow on a huge scene kills the whole editor.
        //
        // Keeps instance IDs and asset paths rather than object references, so nothing loaded
        // for one scene is pinned in memory for the rest of the scan. Textures, audio and video
        // are never loaded at all: such a file refers to nothing else, so a reference to it is
        // resolved to its path and marked (a project's textures can exceed the machine's memory).
        //
        // Every asset file reached counts as used, whatever its type, and the first referrer
        // found for each file is remembered so the result can explain why.
        private sealed class Walker
        {
            private readonly HashSet<int> _visited = new HashSet<int>();
            private readonly Stack<Object> _pending = new Stack<Object>();
            private readonly HashSet<string> _expandedPaths = new HashSet<string>();
            private readonly HashSet<string> _checkedStrings = new HashSet<string>();
            private readonly Dictionary<string, bool> _filesWithoutReferences = new Dictionary<string, bool>();
            private readonly List<string> _settingsFolders = new List<string>();
            private readonly HashSet<string> _usedPaths;
            private readonly Dictionary<string, Reason> _reasons;

            // Context of the references being followed right now, for the "why is it used" chain.
            private Object _current;      // object whose references are being read; null for roots
            private string _currentPath;  // its asset path; null for scene objects and roots
            private string _rootNote;     // what the current roots are
            private string _scenePath;

            public int MissingScriptCount;
            public string MissingScriptExample;

            public Walker(HashSet<string> usedPaths, Dictionary<string, Reason> reasons)
            {
                _usedPaths = usedPaths;
                _reasons = reasons;
            }

            public void BeginScene(string scenePath)
            {
                _scenePath = scenePath;
                _current = null;
                _currentPath = null;
                _rootNote = L.F("scene '{0}' uses it", scenePath);
            }

            public void Enqueue(Object obj)
            {
                if (obj == null) return;
                if (!_visited.Add(obj.GetInstanceID())) return;

                // A file counts as used if any object living at its path is used — this covers
                // sub-assets (a sprite's or an FBX mesh's asset path is the file's path).
                // Scene objects (the vast majority on big scenes) have no asset path to look up.
                if (EditorUtility.IsPersistent(obj))
                {
                    var path = AssetDatabase.GetAssetPath(obj);
                    if (!string.IsNullOrEmpty(path) && path != _currentPath) MarkUsedByCurrent(path);
                }

                _pending.Push(obj);
            }

            // Follows an object reference. When it points into a texture, audio or video file,
            // the file is marked as used without loading the object.
            private void EnqueueReference(SerializedProperty reference)
            {
                var id = reference.objectReferenceInstanceIDValue;
                if (id == 0 || _visited.Contains(id)) return;

                // Empty for scene objects and for references to deleted assets.
                var path = AssetDatabase.GetAssetPath(id);
                if (!string.IsNullOrEmpty(path) && HoldsNoReferences(path))
                {
                    _visited.Add(id);
                    if (path != _currentPath) MarkUsedByCurrent(path);
                    return;
                }

                Enqueue(reference.objectReferenceValue);
            }

            // True for files whose objects cannot refer to other assets, judged by the importer
            // (asked from the import database, which loads nothing).
            private bool HoldsNoReferences(string path)
            {
                if (_filesWithoutReferences.TryGetValue(path, out var known)) return known;

                var importer = AssetDatabase.GetImporterType(path);
                var result = importer != null &&
                             (typeof(TextureImporter).IsAssignableFrom(importer) ||
                              typeof(IHVImageFormatImporter).IsAssignableFrom(importer) ||
                              typeof(AudioImporter).IsAssignableFrom(importer) ||
                              typeof(VideoClipImporter).IsAssignableFrom(importer));
                _filesWithoutReferences[path] = result;
                return result;
            }

            private void MarkUsedByCurrent(string path)
            {
                if (!_usedPaths.Add(path) || _reasons.ContainsKey(path)) return;

                // Built lazily: only the first use of each asset file needs a description, so
                // scene-object-to-scene-object references cost no string work at all.
                _reasons[path] = _currentPath != null
                    ? new Reason { ViaAsset = _currentPath }
                    : new Reason { Note = DescribeCurrent() };
            }

            private string DescribeCurrent()
            {
                switch (_current)
                {
                    case null:
                        return _rootNote;
                    case GameObject go:
                        return L.F("scene '{0}' references it from {1}", _scenePath, HierarchyPath(go.transform));
                    case Component component:
                        return L.F("scene '{0}' references it from {1}", _scenePath, $"{HierarchyPath(component.transform)} ({component.GetType().Name})");
                    default:
                        return L.F("scene '{0}' references it from {1}", _scenePath, $"{_current.name} ({_current.GetType().Name})");
                }
            }

            private static string HierarchyPath(Transform transform)
            {
                var names = new List<string>();
                for (var t = transform; t != null; t = t.parent) names.Add(t.name);
                names.Reverse();
                return string.Join("/", names);
            }

            public void Drain()
            {
                while (_pending.Count > 0)
                {
                    var obj = _pending.Pop();
                    if (obj == null) continue;

                    _current = obj;
                    var path = EditorUtility.IsPersistent(obj) ? AssetDatabase.GetAssetPath(obj) : null;
                    _currentPath = string.IsNullOrEmpty(path) ? null : path;
                    Process(obj);
                }
                _current = null;
                _currentPath = null;
            }

            public void ClearPending()
            {
                _pending.Clear();
                _current = null;
                _currentPath = null;
            }

            // Marks everything the given assets depend on (transitively) as used, through the
            // import database only. The roots themselves are marked only when asked.
            public void AddDependencyClosure(IEnumerable<string> roots, string rootNote, bool markRoots)
            {
                var stack = new Stack<string>();
                foreach (var root in roots)
                {
                    if (string.IsNullOrEmpty(root)) continue;
                    if (rootNote != null && !_reasons.ContainsKey(root)) _reasons[root] = new Reason { Note = rootNote };
                    if (markRoots) _usedPaths.Add(root);
                    if (_expandedPaths.Add(root)) stack.Push(root);
                }

                while (stack.Count > 0)
                {
                    var path = stack.Pop();
                    foreach (var dependency in AssetDatabase.GetDependencies(path, false))
                    {
                        if (dependency == path) continue;
                        if (_usedPaths.Add(dependency) && !_reasons.ContainsKey(dependency))
                        {
                            _reasons[dependency] = new Reason { ViaAsset = path };
                        }
                        if (_expandedPaths.Add(dependency)) stack.Push(dependency);
                    }
                }
            }

            // References that live in ProjectSettings rather than in any scene: player icons,
            // splash logos, cursor, render pipeline assets, preloaded assets.
            public void EnqueueProjectSettings()
            {
                _current = null;
                _currentPath = null;
                _rootNote = L.T("it is part of the project settings");

                if (System.IO.Directory.Exists("ProjectSettings"))
                {
                    foreach (var file in System.IO.Directory.GetFiles("ProjectSettings", "*.asset"))
                    {
                        try
                        {
                            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(file.Replace('\\', '/')))
                            {
                                Enqueue(obj);
                            }
                        }
                        catch
                        {
                            // Not every settings file can be loaded this way; the explicit API below
                            // covers the ones that matter most.
                        }
                    }
                }

                Enqueue(GraphicsSettings.defaultRenderPipeline);
                for (int i = 0; i < QualitySettings.names.Length; i++)
                {
                    Enqueue(QualitySettings.GetRenderPipelineAssetAt(i));
                }
                foreach (var preloaded in PlayerSettings.GetPreloadedAssets())
                {
                    Enqueue(preloaded);
                }
            }

            // Configuration assets that ship with the project without being referenced by a
            // scene (Addressables groups and settings). They are read like scene content, so
            // the GUIDs stored in them as text are followed too.
            public void EnqueueSettingsFolders(IEnumerable<string> folders)
            {
                if (folders == null) return;

                foreach (var folder in folders.Select(NormalizeFolder))
                {
                    if (!AssetDatabase.IsValidFolder(folder)) continue;
                    _settingsFolders.Add(folder + "/");

                    _current = null;
                    _currentPath = null;
                    _rootNote = L.T("it is part of the Addressables settings");
                    foreach (var guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { folder }))
                    {
                        foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid)))
                        {
                            Enqueue(obj);
                        }
                    }
                }
            }

            public void EnqueueSceneLighting()
            {
                _rootNote = L.F("the lighting settings of scene '{0}' reference it", _scenePath);

                Enqueue(RenderSettings.skybox);
                Enqueue(RenderSettings.customReflectionTexture);

                var lightmaps = LightmapSettings.lightmaps;
                if (lightmaps != null)
                {
                    foreach (var lm in lightmaps)
                    {
                        Enqueue(lm.lightmapColor);
                        Enqueue(lm.lightmapDir);
                        Enqueue(lm.shadowMask);
                    }
                }

                // The baked ambient reflection cubemap (ReflectionProbe-0.exr next to the scene)
                // is referenced only from the LightingDataAsset, not from RenderSettings.
                var lightingData = Lightmapping.lightingDataAsset;
                if (lightingData != null)
                {
                    Enqueue(lightingData);
                    var lightingDataPath = AssetDatabase.GetAssetPath(lightingData);
                    if (!string.IsNullOrEmpty(lightingDataPath))
                    {
                        AddDependencyClosure(new[] { lightingDataPath }, null, markRoots: false);
                    }
                }

                _rootNote = L.F("scene '{0}' uses it", _scenePath);
            }

            private void Process(Object obj)
            {
                switch (obj)
                {
                    case GameObject go:
                        // A prefab instance does not reference its source prefab through any
                        // serialized field, yet deleting that prefab (or the prefab a variant
                        // is based on, or a nested one) breaks the instance.
                        if (PrefabUtility.IsAnyPrefabInstanceRoot(go))
                        {
                            var sourcePath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(go);
                            if (!string.IsNullOrEmpty(sourcePath) && sourcePath != _currentPath)
                            {
                                MarkUsedByCurrent(sourcePath);
                                AddDependencyClosure(new[] { sourcePath }, null, markRoots: false);
                            }
                        }

                        foreach (var comp in go.GetComponents<Component>())
                        {
                            if (comp == null)
                            {
                                // Missing script: the component's serialized references are unreadable.
                                if (MissingScriptCount++ == 0) MissingScriptExample = go.name;
                                continue;
                            }
                            Enqueue(comp);
                        }
                        var tr = go.transform;
                        for (int i = 0; i < tr.childCount; i++)
                        {
                            Enqueue(tr.GetChild(i).gameObject);
                        }
                        break;

                    case Transform _:
                    case Mesh _:
                    case TextAsset _: // includes MonoScript
                    case AudioClip _:
                    case Avatar _:
                    case AvatarMask _:
#if UNITY_6000_0_OR_NEWER
                    case PhysicsMaterial _:
#else
                    case PhysicMaterial _:
#endif
                        // These hold no references to other assets — skipping the SerializedObject
                        // walk for them saves a lot of time on big scenes.
                        break;

                    case Material mat:
                        // The serialized data (m_SavedProperties) holds every texture the material
                        // was given: those of the current shader and those kept from a previously
                        // used one (Poiyomi lock/unlock swaps shaders), plus the material-variant
                        // parent and the shader itself. Reading it, unlike Material.GetTexture,
                        // loads no texture.
                        EnqueueSerializedReferences(mat);
                        break;

                    case CustomRenderTexture customRenderTexture:
                        // Unlike other textures, it references a material and an initialization texture.
                        EnqueueSerializedReferences(customRenderTexture);
                        break;

                    case Texture _:
                        break;

                    case Sprite sprite:
                        Enqueue(sprite.texture);
                        break;

                    case Shader shader:
                        EnqueueShaderTextures(shader);
                        break;

                    case AnimationClip clip:
                        foreach (var binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
                        {
                            var keyframes = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                            if (keyframes == null) continue;
                            foreach (var kf in keyframes)
                            {
                                Enqueue(kf.value);
                            }
                        }
                        break;

                    case BlendTree blendTree:
                        foreach (var child in blendTree.children)
                        {
                            Enqueue(child.motion);
                        }
                        break;

                    case AnimatorOverrideController overrideController:
                        Enqueue(overrideController.runtimeAnimatorController);
                        var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
                        overrideController.GetOverrides(overrides);
                        foreach (var kv in overrides)
                        {
                            Enqueue(kv.Value);
                        }
                        break;

                    case AnimatorController controller:
                        EnqueueAnimatorController(controller);
                        break;

                    case AnimatorStateMachine sm:
                        foreach (var behaviour in sm.behaviours)
                        {
                            Enqueue(behaviour);
                        }
                        foreach (var childState in sm.states)
                        {
                            Enqueue(childState.state);
                        }
                        foreach (var childSm in sm.stateMachines)
                        {
                            Enqueue(childSm.stateMachine);
                        }
                        break;

                    case AnimatorState state:
                        Enqueue(state.motion);
                        foreach (var behaviour in state.behaviours)
                        {
                            Enqueue(behaviour);
                        }
                        break;

                    default:
                        EnqueueSerializedReferences(obj);
                        break;
                }
            }

            private void EnqueueAnimatorController(AnimatorController controller)
            {
                var layers = controller.layers;
                foreach (var layer in layers)
                {
                    Enqueue(layer.stateMachine);
                    Enqueue(layer.avatarMask);

                    // A synced layer reuses another layer's states but keeps its own motions and
                    // behaviours per state; those live on the layer, not in any state machine.
                    var sourceIndex = layer.syncedLayerIndex;
                    if (sourceIndex < 0 || sourceIndex >= layers.Length) continue;

                    foreach (var state in CollectStates(layers[sourceIndex].stateMachine))
                    {
                        Enqueue(layer.GetOverrideMotion(state));
                        var behaviours = layer.GetOverrideBehaviours(state);
                        if (behaviours == null) continue;
                        foreach (var behaviour in behaviours)
                        {
                            Enqueue(behaviour);
                        }
                    }
                }
            }

            private static List<AnimatorState> CollectStates(AnimatorStateMachine root)
            {
                var states = new List<AnimatorState>();
                var seen = new HashSet<AnimatorStateMachine>();
                var stack = new Stack<AnimatorStateMachine>();
                if (root != null) stack.Push(root);

                while (stack.Count > 0)
                {
                    var sm = stack.Pop();
                    if (sm == null || !seen.Add(sm)) continue;
                    foreach (var childState in sm.states)
                    {
                        if (childState.state != null) states.Add(childState.state);
                    }
                    foreach (var childSm in sm.stateMachines)
                    {
                        stack.Push(childSm.stateMachine);
                    }
                }

                return states;
            }

            private void EnqueueSerializedReferences(Object obj)
            {
                SerializedObject so;
                try
                {
                    so = new SerializedObject(obj);
                }
                catch
                {
                    return;
                }

                // Dispose explicitly: hundreds of thousands of SerializedObjects are created during
                // a scan and native memory would pile up until GC otherwise.
                using (so)
                {
                    // Next, not NextVisible: [HideInInspector] fields hold real references too
                    // (TMP font atlases, VRCFury internals, material m_SavedProperties, ...).
                    var prop = so.GetIterator();
                    var enterChildren = true;
                    while (prop.Next(enterChildren))
                    {
                        switch (prop.propertyType)
                        {
                            case SerializedPropertyType.ObjectReference:
                                EnqueueReference(prop);
                                enterChildren = false;
                                break;
                            case SerializedPropertyType.String:
                                EnqueueStringReferences(prop.stringValue);
                                enterChildren = false;
                                break;
                            default:
                                // Arrays of plain values (light probe coefficients, navmesh data,
                                // baked curves) can hold millions of elements and no references.
                                enterChildren = !(prop.isArray && IsArrayOfPlainValues(prop));
                                break;
                        }
                    }
                }
            }

            // Some systems store a reference as text rather than as an object reference:
            // Addressables keep the asset's GUID, others keep its path. Text that is an
            // asset path, or that contains the GUID of an existing asset, counts as a use.
            // A 32-digit number that is not the GUID of any asset is simply ignored.
            private void EnqueueStringReferences(string value)
            {
                // "Assets/x" is the shortest text that can name anything.
                if (string.IsNullOrEmpty(value) || value.Length < 8 || value.Length > MaxTextLength) return;

                if (value.Length <= 260 &&
                    (value.StartsWith("Assets/", StringComparison.Ordinal) || value.StartsWith("Packages/", StringComparison.Ordinal)))
                {
                    if (_checkedStrings.Add(value)) UseAssetNamedByText(value, false);
                    return;
                }

                // Runs of exactly 32 hex digits, wherever they are in the text (JSON, lists, ...).
                var run = 0;
                for (int i = 0; i <= value.Length; i++)
                {
                    if (i < value.Length && Uri.IsHexDigit(value[i]))
                    {
                        run++;
                        continue;
                    }

                    if (run == 32)
                    {
                        var guid = value.Substring(i - 32, 32).ToLowerInvariant();
                        if (_checkedStrings.Add(guid))
                        {
                            var path = AssetDatabase.GUIDToAssetPath(guid);
                            if (!string.IsNullOrEmpty(path)) UseAssetNamedByText(path, true);
                        }
                    }
                    run = 0;
                }
            }

            private const int MaxTextLength = 4 * 1024 * 1024;

            private void UseAssetNamedByText(string path, bool byGuid)
            {
                if (path == _currentPath) return;

                if (AssetDatabase.IsValidFolder(path))
                {
                    // A folder entered in an Addressables group stands for everything inside it.
                    // Anywhere else a folder path is far more likely to be an output location
                    // than a reference, and "Assets" alone would mark the whole project as used.
                    if (!byGuid || _currentPath == null || !_settingsFolders.Any(f => _currentPath.StartsWith(f, StringComparison.OrdinalIgnoreCase))) return;

                    foreach (var guid in AssetDatabase.FindAssets("", new[] { path }))
                    {
                        var inside = AssetDatabase.GUIDToAssetPath(guid);
                        if (!AssetDatabase.IsValidFolder(inside)) UseAssetNamedByText(inside, true);
                    }
                    return;
                }

                var mainType = AssetDatabase.GetMainAssetTypeAtPath(path);
                if (mainType == null) return; // no such asset

                MarkUsedByCurrent(path);
                AddDependencyClosure(new[] { path }, null, markRoots: false);

                // Configuration assets may name further assets as text; other types are not
                // loaded just for this (a texture would cost memory and tell nothing).
                if (typeof(ScriptableObject).IsAssignableFrom(mainType))
                {
                    foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path)) Enqueue(obj);
                }
            }

            private static bool IsArrayOfPlainValues(SerializedProperty array)
            {
                if (array.arraySize == 0) return true;
                switch (array.GetArrayElementAtIndex(0).propertyType)
                {
                    case SerializedPropertyType.Generic:
                    case SerializedPropertyType.String: // may hold asset GUIDs or paths
                    case SerializedPropertyType.ObjectReference:
                    case SerializedPropertyType.ExposedReference:
                    case SerializedPropertyType.ManagedReference:
                        return false;
                    default:
                        return true;
                }
            }

            private void EnqueueShaderTextures(Shader shader)
            {
                // A material using this shader relies on the shader's default textures for
                // properties it doesn't override — deleting those would break rendering.
                var path = AssetDatabase.GetAssetPath(shader);
                if (string.IsNullOrEmpty(path)) return;

                // Covers importers other than ShaderImporter too (Shader Graph, Amplify, ...),
                // which record their default textures as import dependencies.
                if (path.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase) ||
                    path.StartsWith("Packages/", StringComparison.OrdinalIgnoreCase))
                {
                    AddDependencyClosure(new[] { path }, null, markRoots: false);
                }

                if (!(AssetImporter.GetAtPath(path) is ShaderImporter importer)) return;

                try
                {
                    int count = shader.GetPropertyCount();
                    for (int i = 0; i < count; i++)
                    {
                        if (shader.GetPropertyType(i) != ShaderPropertyType.Texture) continue;
                        var name = shader.GetPropertyName(i);
                        Enqueue(importer.GetDefaultTexture(name));
                        Enqueue(importer.GetNonModifiableTexture(name));
                    }
                }
                catch
                {
                    // Shaders with compile errors can throw from property reflection; skip them.
                }
            }
        }
    }
}
