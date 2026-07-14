// Wrapped in UNITY_EDITOR so the file can live anywhere in Assets, not only under an Editor folder.
#if UNITY_EDITOR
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

namespace BoothSlop.UnusedAssetFinder
{
    /// <summary>
    /// Scans every scene under Assets and walks the full object-reference graph reachable
    /// from scene content (components, materials, animator controllers/clips, ScriptableObjects,
    /// nested prefab references, scene lighting settings, etc.) to determine which
    /// material/texture files in the project are never actually used.
    ///
    /// Candidates are tracked as paths, not loaded objects: on large projects loading every
    /// texture just to list it would cost gigabytes of memory. Only assets actually referenced
    /// by scanned scenes get loaded (Unity loads those while opening the scenes anyway).
    ///
    /// Deliberately has zero compile-time dependency on VRCFury / Modular Avatar / VRChat SDK:
    /// walking generic SerializedObject/SerializedProperty data covers any component type,
    /// including third-party ones, without needing their assemblies referenced.
    /// </summary>
    public static class AssetUsageScanner
    {
        public struct UnusedItem
        {
            public string Path;
            public string TypeName;
        }

        public class Result
        {
            public readonly List<UnusedItem> Unused = new List<UnusedItem>();
            public int TotalCandidates;
            public readonly List<string> ScannedScenePaths = new List<string>();
            public readonly List<string> Warnings = new List<string>();
        }

        public static Result Scan(IEnumerable<string> excludeFolders, Action<string, float> onProgress = null)
        {
            var result = new Result();
            var visited = new HashSet<Object>();
            var used = new HashSet<Object>();

            var excludeArr = (excludeFolders ?? Array.Empty<string>())
                .Select(f => (f ?? string.Empty).Replace('\\', '/').TrimEnd('/'))
                .Where(f => !string.IsNullOrEmpty(f))
                .ToArray();

            bool IsExcluded(string path)
            {
                if (string.IsNullOrEmpty(path)) return false;
                path = path.Replace('\\', '/');
                return excludeArr.Any(f => path == f || path.StartsWith(f + "/"));
            }

            var candidates = GatherCandidatePaths(IsExcluded);
            result.TotalCandidates = candidates.Count;

            var scenePaths = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => !IsExcluded(p))
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            var previousSetup = EditorSceneManager.GetSceneManagerSetup();

            try
            {
                for (int i = 0; i < scenePaths.Count; i++)
                {
                    var path = scenePaths[i];
                    onProgress?.Invoke(path, scenePaths.Count == 0 ? 1f : (float)i / scenePaths.Count);

                    Scene scene;
                    try
                    {
                        scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                    }
                    catch (Exception e)
                    {
                        result.Warnings.Add($"Failed to open scene '{path}': {e.Message}");
                        continue;
                    }

                    result.ScannedScenePaths.Add(path);

                    // Scene-level references that don't live on any GameObject.
                    VisitSceneLightingReferences(visited, used);

                    foreach (var root in scene.GetRootGameObjects())
                    {
                        VisitObject(root, visited, used);
                    }
                }
            }
            finally
            {
                RestoreSceneSetup(previousSetup, result);
            }

            // A file counts as used if any object living at its path is used — this covers
            // sprites automatically (a sprite's asset path is its texture's path).
            var usedPaths = new HashSet<string>();
            foreach (var obj in used)
            {
                var p = AssetDatabase.GetAssetPath(obj);
                if (!string.IsNullOrEmpty(p)) usedPaths.Add(p);
            }

            foreach (var candidate in candidates)
            {
                if (!usedPaths.Contains(candidate.Path)) result.Unused.Add(candidate);
            }

            return result;
        }

        private static List<UnusedItem> GatherCandidatePaths(Func<string, bool> isExcluded)
        {
            var results = new List<UnusedItem>();
            var seenPaths = new HashSet<string>();

            // FindAssets matches sub-assets too: "t:Material" also returns FBX files with
            // embedded materials. Only standalone files can be deleted, so a candidate's *main*
            // asset type must match — checked via GetMainAssetTypeAtPath, which reads metadata
            // without loading the asset itself.
            void AddPaths(string filter, Type baseType)
            {
                foreach (var guid in AssetDatabase.FindAssets(filter, new[] { "Assets" }))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (!seenPaths.Add(path)) continue;
                    if (isExcluded(path) || AssetDatabase.IsValidFolder(path)) continue;

                    var mainType = AssetDatabase.GetMainAssetTypeAtPath(path);
                    if (mainType != null && baseType.IsAssignableFrom(mainType))
                    {
                        results.Add(new UnusedItem { Path = path, TypeName = mainType.Name });
                    }
                }
            }

            AddPaths("t:Material", typeof(Material));
            AddPaths("t:Texture", typeof(Texture)); // covers Texture2D/3D, Cubemap, RenderTexture, arrays

            return results;
        }

        private static void RestoreSceneSetup(SceneSetup[] previousSetup, Result result)
        {
            if (previousSetup == null || previousSetup.Length == 0) return;

            bool allValid = previousSetup.All(s => !string.IsNullOrEmpty(s.path) && System.IO.File.Exists(s.path));
            if (!allValid)
            {
                result.Warnings.Add(
                    "One or more of the originally open scenes were new/unsaved — " +
                    "the original scene setup could not be restored automatically. Please reopen your scenes manually.");
                return;
            }

            try
            {
                EditorSceneManager.RestoreSceneManagerSetup(previousSetup);
            }
            catch (Exception e)
            {
                result.Warnings.Add("Failed to restore the originally open scenes: " + e.Message);
            }
        }

        private static void VisitSceneLightingReferences(HashSet<Object> visited, HashSet<Object> used)
        {
            VisitObject(RenderSettings.skybox, visited, used);
            VisitObject(RenderSettings.customReflectionTexture, visited, used);

            var lightmaps = LightmapSettings.lightmaps;
            if (lightmaps == null) return;
            foreach (var lm in lightmaps)
            {
                VisitObject(lm.lightmapColor, visited, used);
                VisitObject(lm.lightmapDir, visited, used);
                VisitObject(lm.shadowMask, visited, used);
            }
        }

        private static void VisitObject(Object obj, HashSet<Object> visited, HashSet<Object> used)
        {
            if (obj == null) return;
            if (!visited.Add(obj)) return;

            switch (obj)
            {
                case GameObject go:
                    // Descend one level at a time: child GameObjects are also reached through
                    // other references, and GetComponentsInChildren from each of them would
                    // re-walk whole subtrees repeatedly on deep avatar hierarchies.
                    foreach (var comp in go.GetComponents<Component>())
                    {
                        if (comp != null) VisitObject(comp, visited, used);
                    }
                    var tr = go.transform;
                    for (int i = 0; i < tr.childCount; i++)
                    {
                        VisitObject(tr.GetChild(i).gameObject, visited, used);
                    }
                    break;

                case Transform _:
                case Mesh _:
                case TextAsset _: // includes MonoScript
                case AudioClip _:
                case Avatar _:
                case AvatarMask _:
                case PhysicMaterial _:
                    // No object references relevant to material/texture usage — skipping the
                    // SerializedObject walk for these saves a lot of time on big scenes.
                    break;

                case Material mat:
                    used.Add(mat);
                    foreach (var texName in mat.GetTexturePropertyNames())
                    {
                        VisitObject(mat.GetTexture(texName), visited, used);
                    }
                    // GetTexturePropertyNames only lists the *current* shader's properties.
                    // The serialized data (m_SavedProperties) also keeps textures assigned under a
                    // previously used shader (e.g. Poiyomi lock/unlock swaps shaders), plus the
                    // material-variant parent and the shader reference itself.
                    VisitGenericSerializedObject(mat, visited, used);
                    break;

                case Texture tex:
                    used.Add(tex);
                    break;

                case Sprite sprite:
                    used.Add(sprite);
                    VisitObject(sprite.texture, visited, used);
                    break;

                case Shader shader:
                    VisitShaderDefaultTextures(shader, visited, used);
                    break;

                case AnimationClip clip:
                    VisitAnimationClip(clip, visited, used);
                    break;

                case BlendTree blendTree:
                    VisitBlendTree(blendTree, visited, used);
                    break;

                case AnimatorOverrideController overrideController:
                    VisitAnimatorOverrideController(overrideController, visited, used);
                    break;

                case AnimatorController animatorController:
                    VisitAnimatorController(animatorController, visited, used);
                    break;

                default:
                    VisitGenericSerializedObject(obj, visited, used);
                    break;
            }
        }

        private static void VisitGenericSerializedObject(Object obj, HashSet<Object> visited, HashSet<Object> used)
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
                    enterChildren = prop.propertyType != SerializedPropertyType.String;
                    if (prop.propertyType == SerializedPropertyType.ObjectReference && prop.objectReferenceValue != null)
                    {
                        VisitObject(prop.objectReferenceValue, visited, used);
                    }
                }
            }
        }

        private static void VisitShaderDefaultTextures(Shader shader, HashSet<Object> visited, HashSet<Object> used)
        {
            // A material using this shader relies on the importer's default/non-modifiable
            // textures for properties it doesn't override — deleting those would break rendering.
            var path = AssetDatabase.GetAssetPath(shader);
            if (string.IsNullOrEmpty(path)) return;
            if (!(AssetImporter.GetAtPath(path) is ShaderImporter importer)) return;

            try
            {
                int count = shader.GetPropertyCount();
                for (int i = 0; i < count; i++)
                {
                    if (shader.GetPropertyType(i) != ShaderPropertyType.Texture) continue;
                    var name = shader.GetPropertyName(i);
                    VisitObject(importer.GetDefaultTexture(name), visited, used);
                    VisitObject(importer.GetNonModifiableTexture(name), visited, used);
                }
            }
            catch
            {
                // Shaders with compile errors can throw from property reflection; skip them.
            }
        }

        private static void VisitAnimationClip(AnimationClip clip, HashSet<Object> visited, HashSet<Object> used)
        {
            foreach (var binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
            {
                var keyframes = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                if (keyframes == null) continue;
                foreach (var kf in keyframes)
                {
                    VisitObject(kf.value, visited, used);
                }
            }
        }

        private static void VisitBlendTree(BlendTree tree, HashSet<Object> visited, HashSet<Object> used)
        {
            foreach (var child in tree.children)
            {
                VisitObject(child.motion, visited, used);
            }
        }

        private static void VisitAnimatorController(AnimatorController controller, HashSet<Object> visited, HashSet<Object> used)
        {
            foreach (var layer in controller.layers)
            {
                VisitStateMachine(layer.stateMachine, visited, used);
            }
        }

        private static void VisitAnimatorOverrideController(AnimatorOverrideController overrideController, HashSet<Object> visited, HashSet<Object> used)
        {
            VisitObject(overrideController.runtimeAnimatorController, visited, used);

            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            overrideController.GetOverrides(overrides);
            foreach (var kv in overrides)
            {
                VisitObject(kv.Value, visited, used);
            }
        }

        private static void VisitStateMachine(AnimatorStateMachine sm, HashSet<Object> visited, HashSet<Object> used)
        {
            if (sm == null || !visited.Add(sm)) return;

            foreach (var behaviour in sm.behaviours)
            {
                VisitObject(behaviour, visited, used);
            }

            foreach (var childState in sm.states)
            {
                VisitAnimatorState(childState.state, visited, used);
            }

            foreach (var childSm in sm.stateMachines)
            {
                VisitStateMachine(childSm.stateMachine, visited, used);
            }
        }

        private static void VisitAnimatorState(AnimatorState state, HashSet<Object> visited, HashSet<Object> used)
        {
            if (state == null) return;

            VisitObject(state.motion, visited, used);

            foreach (var behaviour in state.behaviours)
            {
                VisitObject(behaviour, visited, used);
            }
        }
    }
}
#endif
