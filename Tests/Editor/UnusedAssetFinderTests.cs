using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Pacmard.UnusedAssetFinder;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Pacmard.UnusedAssetFinder.Tests
{
    // Builds a small project fixture under Assets/__UnusedAssetFinderTests, scans it and
    // checks what is and is not reported. The fixture, the player icon/cursor it sets and
    // the open scenes are put back when the run ends.
    //
    // The scanner always looks at the whole project, so every check is limited to fixture paths.
    public class UnusedAssetFinderTests
    {
        private const string Root = "Assets/__UnusedAssetFinderTests";
        private const string SceneA = Root + "/Scenes/A.unity";
        private const string SceneExcluded = Root + "/Excluded/Ex.unity";
        private const string BundleName = "uaftestbundle";
        private const string FakeGuid = "deadbeefdeadbeefdeadbeefdeadbeef";

        private const AssetKinds AllKinds =
            AssetKinds.Materials | AssetKinds.Textures | AssetKinds.Models | AssetKinds.Meshes |
            AssetKinds.Animations | AssetKinds.Audio | AssetKinds.Prefabs;

        // 1x1 PNG, so the fixture needs no image encoding module.
        private static readonly byte[] Png = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

        private const string ShaderBody =
            " { Properties { _MainTex(\"m\",2D)=\"white\"{} _Extra(\"e\",2D)=\"white\"{} }\n" +
            "SubShader { Pass { CGPROGRAM\n#pragma vertex vert\n#pragma fragment frag\n#include \"UnityCG.cginc\"\n" +
            "sampler2D _MainTex; sampler2D _Extra;\n" +
            "float4 vert(float4 v:POSITION):SV_POSITION{return UnityObjectToClipPos(v);}\n" +
            "fixed4 frag():SV_Target{return 1;}\nENDCG } } }\n";

        private AssetUsageScanner.Result _on;        // every prefab counts as used, Excluded folder excluded
        private AssetUsageScanner.Result _off;       // prefabs count only when placed in a scene
        private AssetUsageScanner.Result _noExclude; // nothing excluded
        private AssetUsageScanner.Result _texOnly;   // only textures are checked

        private SceneSetup[] _previousScenes;
        private Texture2D[] _previousIcons;
        private Texture2D _previousCursor;
        private bool _textScenes;

        // ------------------------------------------------------------------ fixture

        [OneTimeSetUp]
        public void BuildFixtureAndScan()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).isDirty)
                {
                    Assert.Ignore("These tests open other scenes. Save or discard the open scene's changes first.");
                }
            }

            LogAssert.ignoreFailingMessages = true;
            L.Use(0); // the checks below look for English wording
            _previousScenes = EditorSceneManager.GetSceneManagerSetup();
            _previousIcons = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
            _previousCursor = PlayerSettings.defaultCursor;

            try
            {
                AssetDatabase.DeleteAsset(Root);
                BuildFixture();

                // The excluded folder is written the way a user might type it.
                var excluded = new[] { (Root + "/Excluded").ToUpperInvariant().Replace('/', '\\') + "\\" };
                _on = Scan(excluded, true, AllKinds);
                _off = Scan(excluded, false, AllKinds);
                _noExclude = Scan(null, true, AllKinds);
                _texOnly = Scan(excluded, true, AssetKinds.Textures);
            }
            catch
            {
                Cleanup();
                throw;
            }
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            L.Use(L.Setting);
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            if (_previousIcons != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, _previousIcons, IconKind.Any);
            PlayerSettings.defaultCursor = _previousCursor;

            AssetDatabase.DeleteAsset(Root);
            AssetDatabase.RemoveAssetBundleName(BundleName, true);
            AssetDatabase.SaveAssets();

            if (_previousScenes != null && _previousScenes.Length > 0 &&
                _previousScenes.All(s => !string.IsNullOrEmpty(s.path) && File.Exists(s.path)))
            {
                EditorSceneManager.RestoreSceneManagerSetup(_previousScenes);
            }
        }


        private static AssetUsageScanner.Result Scan(string[] exclude, bool prefabsUsed, AssetKinds kinds)
        {
            return AssetUsageScanner.Scan(new AssetUsageScanner.Options
            {
                ExcludeFolders = exclude,
                TreatPrefabsAsUsed = prefabsUsed,
                Kinds = kinds,
                SettingsFolders = new[] { P("AddrData") },
            });
        }

        private static string P(string relative) => Root + "/" + relative;

        private static bool Listed(AssetUsageScanner.Result result, string relative)
        {
            return result.Unused.Any(u => u.Path == P(relative));
        }

        private static Texture2D Tex(string relative)
        {
            var path = P(relative + ".png");
            File.WriteAllBytes(path, Png);
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static string Guid(Object asset) => AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));

        private static TestStringList StringList(string relative, params string[] values)
        {
            var list = ScriptableObject.CreateInstance<TestStringList>();
            list.values = values;
            AssetDatabase.CreateAsset(list, P(relative + ".asset"));
            return list;
        }

        private static Material Mat(string relative, Texture tex, Shader shader = null)
        {
            var material = new Material(shader != null ? shader : Shader.Find("Standard"));
            if (tex != null) material.mainTexture = tex;
            AssetDatabase.CreateAsset(material, P(relative + ".mat"));
            return material;
        }

        private static GameObject Renderer(string name, Material material)
        {
            var go = new GameObject(name);
            go.AddComponent<MeshFilter>();
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        private static AnimationClip SwapClip(string relative, Material material)
        {
            var clip = new AnimationClip();
            AnimationUtility.SetObjectReferenceCurve(clip,
                EditorCurveBinding.PPtrCurve("", typeof(MeshRenderer), "m_Materials.Array.data[0]"),
                new[] { new ObjectReferenceKeyframe { time = 0, value = material } });
            AssetDatabase.CreateAsset(clip, P(relative + ".anim"));
            return clip;
        }

        private static Mesh MeshAsset(string relative)
        {
            var mesh = new Mesh
            {
                vertices = new[] { Vector3.zero, Vector3.right, Vector3.up },
                triangles = new[] { 0, 1, 2 },
            };
            AssetDatabase.CreateAsset(mesh, P(relative + ".asset"));
            return mesh;
        }

        private static void Obj(string relative)
        {
            File.WriteAllText(P(relative + ".obj"), "v 0 0 0\nv 1 0 0\nv 0 1 0\nf 1 2 3\n");
            AssetDatabase.ImportAsset(P(relative + ".obj"));
        }

        private static AudioClip Wav(string relative)
        {
            const int dataSize = 1600; // 0.1 s of 16-bit mono silence at 8 kHz
            using (var writer = new BinaryWriter(File.Create(P(relative + ".wav"))))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + dataSize);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(8000);
                writer.Write(16000);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data"));
                writer.Write(dataSize);
                writer.Write(new byte[dataSize]);
            }
            AssetDatabase.ImportAsset(P(relative + ".wav"));
            return AssetDatabase.LoadAssetAtPath<AudioClip>(P(relative + ".wav"));
        }

        private static GameObject SavePrefab(string relative, GameObject instance)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(instance, P(relative + ".prefab"));
            Object.DestroyImmediate(instance);
            return prefab;
        }

        private void BuildFixture()
        {
            foreach (var dir in new[] { "T", "Scenes", "Prefabs", "Resources", "Excluded", "Sh", "AddrData", "AddrFolder", "LooseFolder" })
            {
                Directory.CreateDirectory(P(dir));
            }
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Plain scene usage, scene lighting, nothing at all.
            var mScene = Mat("T/mScene", Tex("T/tScene"));
            Renderer("scene", mScene);
            RenderSettings.skybox = Mat("T/mSky", Tex("T/tSky"));
            Mat("T/mUnused", Tex("T/tUnusedByMat"));
            Tex("T/tUnused");

            // Prefabs: never placed / placed / base of a placed variant / nested in a placed one.
            SavePrefab("Prefabs/P", Renderer("p", Mat("T/mPrefab", Tex("T/tPrefab"))));
            PrefabUtility.InstantiatePrefab(SavePrefab("Prefabs/PInst", Renderer("pInst", Mat("T/mPInst", Tex("T/tPInst")))));
            var pBase = SavePrefab("Prefabs/PBase", Renderer("pBase", mScene));
            var pVariant = SavePrefab("Prefabs/PVariant", (GameObject)PrefabUtility.InstantiatePrefab(pBase));
            PrefabUtility.InstantiatePrefab(pVariant);
            var pNested = SavePrefab("Prefabs/PNested", Renderer("pNested", mScene));
            var outer = new GameObject("pOuter");
            ((GameObject)PrefabUtility.InstantiatePrefab(pNested)).transform.SetParent(outer.transform);
            PrefabUtility.InstantiatePrefab(SavePrefab("Prefabs/POuter", outer));

            // Roots outside any scene.
            Mat("Resources/mRes", Tex("T/tResDep"));
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { Tex("T/tIcon") }, IconKind.Any);
            PlayerSettings.defaultCursor = Tex("T/tCursor");
            AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(Tex("T/tBundle"))).assetBundleName = BundleName;
            AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(Mat("T/mBundle", Tex("T/tBundleDep")))).assetBundleName = BundleName;

            // Animation: controller, synced layer, avatar mask, override controller.
            var mask = new AvatarMask();
            AssetDatabase.CreateAsset(mask, P("T/maskUsed.mask"));
            AssetDatabase.CreateAsset(new AvatarMask(), P("T/maskUnused.mask"));

            var controller = AnimatorController.CreateAnimatorControllerAtPath(P("T/ctrl.controller"));
            var layers = controller.layers;
            layers[0].avatarMask = mask;
            controller.layers = layers;
            var state = controller.layers[0].stateMachine.AddState("S");
            var baseClip = SwapClip("T/clipBase", Mat("T/mAnim", Tex("T/tAnim")));
            state.motion = baseClip;
            var synced = new AnimatorControllerLayer { name = "Synced", syncedLayerIndex = 0, defaultWeight = 1 };
            synced.SetOverrideMotion(state, SwapClip("T/clipSync", Mat("T/mSync", Tex("T/tSync"))));
            controller.AddLayer(synced);
            Renderer("anim", mScene).AddComponent<Animator>().runtimeAnimatorController = controller;

            var overrideController = new AnimatorOverrideController(controller);
            overrideController[baseClip] = SwapClip("T/clipOver", Mat("T/mOver", Tex("T/tOver")));
            AssetDatabase.CreateAsset(overrideController, P("T/over.overrideController"));
            Renderer("animOver", mScene).AddComponent<Animator>().runtimeAnimatorController = overrideController;

            SwapClip("T/clipUnused", mScene);
            AnimatorController.CreateAnimatorControllerAtPath(P("T/ctrlUnused.controller"));

            // A texture that itself references a material and another texture.
            var crt = new CustomRenderTexture(16, 16)
            {
                material = Mat("T/mCrt", Tex("T/tCrt")),
                initializationSource = CustomRenderTextureInitializationSource.TextureAndColor,
                initializationTexture = Tex("T/tCrtInit"),
            };
            AssetDatabase.CreateAsset(crt, P("T/crt.asset"));
            Renderer("crtUser", Mat("T/mUsesCrt", crt));

            // Shader default textures: a regular shader, and one made by another importer
            // (the way Shader Graph and Amplify shaders are).
            File.WriteAllText(P("Sh/Test.shader"), "Shader \"Hidden/UafTest/Extra\"" + ShaderBody);
            AssetDatabase.ImportAsset(P("Sh/Test.shader"));
            var shaderImporter = (ShaderImporter)AssetImporter.GetAtPath(P("Sh/Test.shader"));
            shaderImporter.SetDefaultTextures(new[] { "_Extra" }, new Texture[] { Tex("T/tShDef") });
            shaderImporter.SaveAndReimport();
            Renderer("sh", Mat("T/mSh", null, AssetDatabase.LoadAssetAtPath<Shader>(P("Sh/Test.shader"))));

            var graphDefault = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(Tex("T/tGraphDef")));
            File.WriteAllText(P("Sh/Graph.uafshader"), graphDefault + "\nShader \"Hidden/UafTest/Graph\"" + ShaderBody);
            AssetDatabase.ImportAsset(P("Sh/Graph.uafshader"));
            Renderer("graph", Mat("T/mGraph", null, AssetDatabase.LoadAssetAtPath<Shader>(P("Sh/Graph.uafshader"))));

            // A texture assigned under one shader, kept in the material after switching to a
            // shader that has no such property (what Poiyomi lock/unlock does).
            var mOld = Mat("T/mOld", Tex("T/tOld"));
            mOld.shader = Shader.Find("Skybox/Procedural");
            EditorUtility.SetDirty(mOld);
            Renderer("old", mOld);

            // Component fields: hidden, array, nested, next to a big array of plain values.
            var holder = new GameObject("holder").AddComponent<TestHolder>();
            holder.hidden = Tex("T/tHidden");
            holder.texArray = new Texture[] { Tex("T/tArr") };
            holder.big = new float[300000];
            holder.nested = new[] { new TestHolder.Inner { tex = Tex("T/tNested") } };

            // References kept as text: a GUID, a path, a GUID inside a longer text, a list of
            // GUIDs, and a configuration asset that in turn names another asset.
            holder.guidRef = Guid(Tex("T/tGuidRef"));
            holder.pathRef = AssetDatabase.GetAssetPath(Tex("T/tPathRef"));
            holder.jsonRef = "{\"icon\":\"" + Guid(Tex("T/tJsonRef")) + "\",\"hash\":\"0123456789abcdef0123456789abcdef\"}";
            holder.folderRef = P("T"); // a folder path is not a reference to what is inside
            Tex("LooseFolder/tInLooseFolder");
            var chained = StringList("T/chained", Guid(Tex("T/tChained")), AssetDatabase.AssetPathToGUID(P("LooseFolder")));
            holder.strings = new[] { "not a reference", Guid(Tex("T/tInArray")), Guid(chained) };

            // Settings that ship without any scene referencing them (Addressables groups):
            // an entry for one asset and an entry for a whole folder.
            Tex("AddrFolder/tAddrInFolder");
            StringList("AddrData/group", Guid(Tex("T/tAddr")), AssetDatabase.AssetPathToGUID(P("AddrFolder")));

            // Models, meshes, audio.
            Obj("T/modelUsed");
            Obj("T/modelMeshOnly");
            Obj("T/modelUnused");
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(P("T/modelUsed.obj")));
            new GameObject("meshFromModel").AddComponent<MeshFilter>().sharedMesh =
                AssetDatabase.LoadAssetAtPath<Mesh>(P("T/modelMeshOnly.obj"));
            new GameObject("mesh").AddComponent<MeshFilter>().sharedMesh = MeshAsset("T/meshUsed");
            MeshAsset("T/meshUnused");
            new GameObject("audio").AddComponent<AudioSource>().clip = Wav("T/audioUsed");
            Wav("T/audioUnused");

            // A component whose script reference gets broken below.
            var gone = new GameObject("gone").AddComponent<TestGone>();
            gone.tex = Tex("T/tGone");
            var goneScriptGuid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(gone)));

            EditorSceneManager.SaveScene(scene, SceneA);

            var excludedScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Renderer("ex", Mat("T/mEx", Tex("T/tEx")));
            Tex("Excluded/tInside");
            EditorSceneManager.SaveScene(excludedScene, SceneExcluded);

            AssetDatabase.SaveAssets();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // "Missing script": point the component at a script that does not exist.
            var yaml = File.ReadAllText(SceneA);
            _textScenes = yaml.StartsWith("%YAML", StringComparison.Ordinal);
            if (_textScenes)
            {
                Assert.That(yaml, Does.Contain("guid: " + goneScriptGuid), "test script reference not found in the scene file");
                File.WriteAllText(SceneA, yaml.Replace("guid: " + goneScriptGuid, "guid: " + FakeGuid));
                AssetDatabase.ImportAsset(SceneA);
            }
        }

        private void RequireTextScenes()
        {
            if (!_textScenes) Assert.Ignore("Needs text asset serialization (Project Settings → Editor → Asset Serialization).");
        }

        // ------------------------------------------------------------------ what is reported

        [Test]
        public void FixtureScenes_AreScanned()
        {
            CollectionAssert.Contains(_on.ScannedScenePaths, SceneA);
            CollectionAssert.DoesNotContain(_on.FailedScenePaths, SceneA);
            CollectionAssert.DoesNotContain(_on.FailedScenePaths, SceneExcluded);
        }

        [TestCase("T/tUnused.png", "Texture2D")]
        [TestCase("T/tUnusedByMat.png", "Texture2D")]
        [TestCase("T/mUnused.mat", "Material")]
        [TestCase("T/clipUnused.anim", "AnimationClip")]
        [TestCase("T/ctrlUnused.controller", "AnimatorController")]
        [TestCase("T/maskUnused.mask", "AvatarMask")]
        [TestCase("T/modelUnused.obj", "Model")]
        [TestCase("T/meshUnused.asset", "Mesh")]
        [TestCase("T/audioUnused.wav", "AudioClip")]
        public void UnusedAsset_IsListedWithItsType(string relative, string typeName)
        {
            var item = _on.Unused.FirstOrDefault(u => u.Path == P(relative));
            Assert.AreEqual(P(relative), item.Path, "not listed as unused");
            Assert.AreEqual(typeName, item.TypeName);
        }

        // Used directly by scene objects and scene lighting.
        [TestCase("T/tScene.png")]
        [TestCase("T/mScene.mat")]
        [TestCase("T/mSky.mat")]
        [TestCase("T/tSky.png")]
        // Used by a prefab that is in no scene (the option counts every prefab as used).
        [TestCase("T/tPrefab.png")]
        [TestCase("T/mPrefab.mat")]
        [TestCase("Prefabs/P.prefab")]
        // Used by an asset in a Resources folder, by project settings, by an AssetBundle.
        [TestCase("T/tResDep.png")]
        [TestCase("T/tIcon.png")]
        [TestCase("T/tCursor.png")]
        [TestCase("T/tBundle.png")]
        [TestCase("T/mBundle.mat")]
        [TestCase("T/tBundleDep.png")]
        // Animation: clips, synced layer overrides, override controllers, avatar masks.
        [TestCase("T/ctrl.controller")]
        [TestCase("T/clipBase.anim")]
        [TestCase("T/mAnim.mat")]
        [TestCase("T/tAnim.png")]
        [TestCase("T/clipSync.anim")]
        [TestCase("T/mSync.mat")]
        [TestCase("T/tSync.png")]
        [TestCase("T/maskUsed.mask")]
        [TestCase("T/over.overrideController")]
        [TestCase("T/clipOver.anim")]
        [TestCase("T/mOver.mat")]
        [TestCase("T/tOver.png")]
        // Custom render texture and what it references.
        [TestCase("T/crt.asset")]
        [TestCase("T/mUsesCrt.mat")]
        [TestCase("T/mCrt.mat")]
        [TestCase("T/tCrt.png")]
        [TestCase("T/tCrtInit.png")]
        // Shader default textures; a texture kept from a previously used shader.
        [TestCase("T/mSh.mat")]
        [TestCase("T/tShDef.png")]
        [TestCase("T/mGraph.mat")]
        [TestCase("T/tGraphDef.png")]
        [TestCase("T/mOld.mat")]
        [TestCase("T/tOld.png")]
        // Component fields: hidden, array element, nested class.
        [TestCase("T/tHidden.png")]
        [TestCase("T/tArr.png")]
        [TestCase("T/tNested.png")]
        // References kept as text; entries of a settings folder (Addressables).
        [TestCase("T/tGuidRef.png")]
        [TestCase("T/tPathRef.png")]
        [TestCase("T/tJsonRef.png")]
        [TestCase("T/tInArray.png")]
        [TestCase("T/tChained.png")]
        [TestCase("T/tAddr.png")]
        [TestCase("AddrFolder/tAddrInFolder.png")]
        // Models, meshes, audio.
        [TestCase("T/modelUsed.obj")]
        [TestCase("T/modelMeshOnly.obj")]
        [TestCase("T/meshUsed.asset")]
        [TestCase("T/audioUsed.wav")]
        // Prefabs placed in a scene, the base of a placed variant, a nested prefab.
        [TestCase("Prefabs/PInst.prefab")]
        [TestCase("T/mPInst.mat")]
        [TestCase("T/tPInst.png")]
        [TestCase("Prefabs/PVariant.prefab")]
        [TestCase("Prefabs/PBase.prefab")]
        [TestCase("Prefabs/POuter.prefab")]
        [TestCase("Prefabs/PNested.prefab")]
        // Used by the scene inside the excluded folder; inside the excluded folder.
        [TestCase("T/mEx.mat")]
        [TestCase("T/tEx.png")]
        [TestCase("Excluded/tInside.png")]
        public void UsedAsset_IsNotListed(string relative)
        {
            Assert.IsFalse(Listed(_on, relative));
        }

        [Test]
        public void FolderNamedByText_DoesNotKeepItsContents()
        {
            // Only an entry of a settings folder stands for a whole folder. Elsewhere a folder
            // path or GUID is most likely an output location.
            Assert.IsTrue(Listed(_on, "LooseFolder/tInLooseFolder.png"));
            Assert.IsTrue(Listed(_on, "T/tUnused.png"), "the path of folder T must not keep what is in it");
        }

        [Test]
        public void Explain_TextReferences()
        {
            var why = _on.Explain(P("T/tGuidRef.png"));
            Assert.IsEmpty(why.Chain);
            StringAssert.Contains("holder (TestHolder)", why.Root);

            why = _on.Explain(P("T/tChained.png"));
            CollectionAssert.AreEqual(new[] { P("T/chained.asset") }, why.Chain);
            StringAssert.Contains("holder (TestHolder)", why.Root);

            why = _on.Explain(P("T/tAddr.png"));
            CollectionAssert.AreEqual(new[] { P("AddrData/group.asset") }, why.Chain);
            StringAssert.Contains("Addressables", why.Root);
        }

        [Test]
        public void ResourcesAsset_IsListed_ButWhatItReferencesIsNot()
        {
            // Only code can tell whether a Resources asset is loaded, so it stays in the list
            // (the window flags it); what it references ships with it either way.
            Assert.IsTrue(Listed(_on, "Resources/mRes.mat"));
            Assert.IsFalse(Listed(_on, "T/tResDep.png"));
        }

        [Test]
        public void MissingScript_IsCountedAndItsReferencesAreListed()
        {
            RequireTextScenes();
            Assert.GreaterOrEqual(_on.MissingScriptCount, 1);
            Assert.IsTrue(_on.Warnings.Any(w => w.Contains("missing script")));
            Assert.IsTrue(Listed(_on, "T/tGone.png"));
        }

        [Test]
        public void Totals_AddUp()
        {
            Assert.AreEqual(_on.TotalCandidates, _on.Unused.Count + _on.UsedCandidatePaths.Count);
            CollectionAssert.Contains(_on.UsedCandidatePaths, P("T/tScene.png"));
            CollectionAssert.DoesNotContain(_on.UsedCandidatePaths, P("T/tUnused.png"));
        }

        // ------------------------------------------------------------------ options

        [TestCase("Prefabs/P.prefab")]
        [TestCase("T/mPrefab.mat")]
        [TestCase("T/tPrefab.png")]
        public void PrefabOptionOff_ListsPrefabThatIsInNoScene(string relative)
        {
            Assert.IsTrue(Listed(_off, relative));
        }

        [TestCase("Prefabs/PInst.prefab")]
        [TestCase("T/mPInst.mat")]
        [TestCase("T/tPInst.png")]
        [TestCase("Prefabs/PVariant.prefab")]
        [TestCase("Prefabs/PBase.prefab")]
        [TestCase("Prefabs/POuter.prefab")]
        [TestCase("Prefabs/PNested.prefab")]
        [TestCase("T/modelUsed.obj")]
        public void PrefabOptionOff_KeepsPrefabsPlacedInScenes(string relative)
        {
            Assert.IsFalse(Listed(_off, relative));
        }

        [Test]
        public void ExcludedFolder_HidesItsAssets_ButItsSceneIsStillScanned()
        {
            Assert.IsFalse(Listed(_on, "Excluded/tInside.png"));
            Assert.IsTrue(Listed(_noExclude, "Excluded/tInside.png"));
            CollectionAssert.Contains(_on.ScannedScenePaths, SceneExcluded);
            Assert.IsFalse(Listed(_on, "T/tEx.png"));
        }

        [Test]
        public void Kinds_LimitWhatIsListed()
        {
            Assert.IsTrue(Listed(_texOnly, "T/tUnused.png"));
            Assert.IsFalse(Listed(_texOnly, "T/mUnused.mat"));
            Assert.IsFalse(Listed(_texOnly, "T/modelUnused.obj"));
            Assert.Less(_texOnly.TotalCandidates, _on.TotalCandidates);
            // A texture used only by an unused material is unused whether or not materials are listed.
            Assert.IsTrue(Listed(_texOnly, "T/tUnusedByMat.png"));
        }

        // ------------------------------------------------------------------ prefabs in no scene

        [Test]
        public void AssetsKeptOnlyByUnplacedPrefabs_AreReportedSeparately()
        {
            var keptByPrefabs = _on.UsedOnlyByUnplacedPrefabs.Select(i => i.Path).ToList();

            CollectionAssert.Contains(keptByPrefabs, P("T/tPrefab.png"));
            CollectionAssert.Contains(keptByPrefabs, P("T/mPrefab.mat"));
            CollectionAssert.DoesNotContain(keptByPrefabs, P("T/tHidden.png"), "a scene uses it");
            CollectionAssert.DoesNotContain(keptByPrefabs, P("T/tUnused.png"), "nothing uses it");

            // Exactly what turning the option off adds to the list.
            var added = _off.Unused.Select(i => i.Path).Except(_on.Unused.Select(i => i.Path));
            CollectionAssert.AreEquivalent(added, keptByPrefabs);

            Assert.IsEmpty(_off.UsedOnlyByUnplacedPrefabs);
        }

        [Test]
        public void StopCountingUnplacedPrefabs_GivesTheResultOfAScanWithTheOptionOff()
        {
            // Scanned here rather than taken from the fixture: other tests add and move files.
            var excluded = new[] { Root + "/Excluded" };
            var off = Scan(excluded, false, AllKinds);
            var result = Scan(excluded, true, AllKinds);
            Assert.IsNotEmpty(result.UsedOnlyByUnplacedPrefabs);

            result.StopCountingUnplacedPrefabs();

            CollectionAssert.AreEquivalent(off.Unused.Select(i => i.Path), result.Unused.Select(i => i.Path));
            CollectionAssert.AreEquivalent(off.UsedCandidatePaths, result.UsedCandidatePaths);
            Assert.IsEmpty(result.UsedOnlyByUnplacedPrefabs);
            Assert.IsFalse(result.IsUsed(P("T/tPrefab.png")));
            Assert.IsNull(result.Explain(P("T/tPrefab.png")));
            Assert.IsTrue(result.IsUsed(P("T/tHidden.png")));
        }

        // ------------------------------------------------------------------ memory

        [Test]
        public void Scan_DoesNotLoadTheTexturesOfTheMaterialsItReads()
        {
            // A texture that a component references directly is loaded by Unity together with
            // the scene, whatever the scan does. The textures of materials are not, and those
            // are the bulk of a project: reading a material must not pull them into memory.
            var scenePath = P("Scenes/NoLoad.unity");
            try
            {
                CreateSceneWithMaterial(scenePath);

                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GC.Collect();
                EditorUtility.UnloadUnusedAssetsImmediate();
                Assume.That(IsLoaded("tNoLoad"), Is.False, "the texture could not be unloaded before the scan");

                // The last progress report comes after every scene has been read and before
                // the scenes that were open are put back.
                string loadedSince = null;
                var result = AssetUsageScanner.Scan(new AssetUsageScanner.Options
                {
                    Kinds = AssetKinds.Textures | AssetKinds.Materials,
                    OnProgress = (label, progress) =>
                    {
                        if (loadedSince == null && IsLoaded("tNoLoad")) loadedSince = label;
                        return false;
                    },
                });

                Assert.IsFalse(Listed(result, "T/tNoLoad.png"), "used by a material that a scene uses");
                Assert.IsFalse(Listed(result, "T/mNoLoad.mat"));
                Assert.IsNull(loadedSince, "the texture was in memory by the time of: " + loadedSince);
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                AssetDatabase.DeleteAsset(scenePath);
                AssetDatabase.DeleteAsset(P("T/mNoLoad.mat"));
                AssetDatabase.DeleteAsset(P("T/tNoLoad.png"));
            }
        }

        // In a method of its own so that no local variable keeps the assets loaded.
        private static void CreateSceneWithMaterial(string scenePath)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var holder = new GameObject("noLoadHolder").AddComponent<TestHolder>();
            holder.material = Mat("T/mNoLoad", Tex("T/tNoLoad"));
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static bool IsLoaded(string textureName)
        {
            return Resources.FindObjectsOfTypeAll<Texture2D>().Any(t => t.name == textureName);
        }

        // ------------------------------------------------------------------ why is it used

        [Test]
        public void Explain_UnusedAsset_ReturnsNull()
        {
            Assert.IsNull(_on.Explain(P("T/tUnused.png")));
            Assert.IsNull(_on.Explain("Assets/NoSuchAsset.png"));
        }

        [Test]
        public void Explain_SceneUsage_NamesMaterialSceneAndObject()
        {
            var why = _on.Explain(P("T/tHidden.png"));
            Assert.IsEmpty(why.Chain);
            StringAssert.Contains(SceneA, why.Root);
            StringAssert.Contains("holder (TestHolder)", why.Root);

            why = _on.Explain(P("T/tCrt.png"));
            CollectionAssert.AreEqual(new[] { P("T/mCrt.mat"), P("T/crt.asset"), P("T/mUsesCrt.mat") }, why.Chain);
            StringAssert.Contains("crtUser (MeshRenderer)", why.Root);
        }

        [Test]
        public void Explain_PrefabOption_LeadsToThePrefab()
        {
            var why = _on.Explain(P("T/tPrefab.png"));
            CollectionAssert.AreEqual(new[] { P("T/mPrefab.mat"), P("Prefabs/P.prefab") }, why.Chain);
            StringAssert.Contains("prefab", why.Root);
        }

        [Test]
        public void Explain_OtherRoots()
        {
            var why = _on.Explain(P("T/tResDep.png"));
            CollectionAssert.AreEqual(new[] { P("Resources/mRes.mat") }, why.Chain);
            StringAssert.Contains("Resources", why.Root);

            why = _on.Explain(P("T/tBundle.png"));
            Assert.IsEmpty(why.Chain);
            StringAssert.Contains(BundleName, why.Root);

            why = _on.Explain(P("T/tSky.png"));
            CollectionAssert.AreEqual(new[] { P("T/mSky.mat") }, why.Chain);
            StringAssert.Contains("lighting settings", why.Root);

            why = _on.Explain(P("T/tIcon.png"));
            StringAssert.StartsWith("ProjectSettings/", why.Chain.Single());
            StringAssert.Contains("project settings", why.Root);
        }

        // ------------------------------------------------------------------ scenes

        [Test]
        public void Scan_ReopensTheSceneThatWasOpen()
        {
            EditorSceneManager.OpenScene(SceneExcluded, OpenSceneMode.Single);
            Scan(null, true, AssetKinds.Textures);
            Assert.AreEqual(SceneExcluded, SceneManager.GetActiveScene().path);
        }

        [Test]
        public void Scan_FromAnUntitledScene_DoesNotLeaveAProjectSceneOpen()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Scan(null, true, AssetKinds.Textures);
            Assert.AreEqual("", SceneManager.GetActiveScene().path);
        }

        [TestCase("conflict")]
        [TestCase("truncated")]
        public void DamagedScene_BlocksDeletion(string damage)
        {
            RequireTextScenes();
            LogAssert.ignoreFailingMessages = true; // Unity logs errors of its own about the damaged file
            var broken = P("Scenes/Broken.unity");
            var lines = File.ReadAllLines(SceneA).ToList();
            var middle = lines.Count / 2;
            if (damage == "conflict")
            {
                lines.Insert(middle, "<<<<<<< HEAD");
                lines.Insert(middle + 5, "=======");
                lines.Insert(middle + 9, ">>>>>>> other");
            }
            else
            {
                lines = lines.Take(middle).ToList();
            }

            try
            {
                File.WriteAllLines(broken, lines);
                AssetDatabase.Refresh();

                var result = Scan(null, true, AssetKinds.Textures);

                CollectionAssert.Contains(result.FailedScenePaths, broken);
                Assert.IsNotNull(result.BlockingError);
                CollectionAssert.Contains(result.ScannedScenePaths, SceneA);
                Assert.IsFalse(Listed(result, "T/tScene.png"));
            }
            finally
            {
                AssetDatabase.DeleteAsset(broken);
            }
        }

        [Test]
        public void BakedLighting_KeepsLightmapsAndReflectionProbes()
        {
            LogAssert.ignoreFailingMessages = true; // a headless editor may log errors while baking
            var scenePath = P("Scenes/Baked.unity");
            var bakeFolder = P("Scenes/Baked");
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
                GameObjectUtility.SetStaticEditorFlags(floor, StaticEditorFlags.ContributeGI);
                var light = new GameObject("light").AddComponent<Light>();
                light.type = LightType.Directional;
                light.lightmapBakeType = LightmapBakeType.Baked;
                EditorSceneManager.SaveScene(scene, scenePath);

                var settings = new LightingSettings
                {
                    lightmapper = LightingSettings.Lightmapper.ProgressiveCPU,
                    lightmapResolution = 2,
                    lightmapMaxSize = 32,
                    directSampleCount = 1,
                    indirectSampleCount = 1,
                    environmentSampleCount = 1,
                };
                AssetDatabase.CreateAsset(settings, P("Scenes/Baked.lighting"));
                Lightmapping.lightingSettings = settings;

                var baked = Lightmapping.Bake();
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.Refresh();

                var bakedTextures = AssetDatabase.IsValidFolder(bakeFolder)
                    ? AssetDatabase.FindAssets("t:Texture", new[] { bakeFolder }).Select(AssetDatabase.GUIDToAssetPath).ToList()
                    : new List<string>();
                if (!baked || bakedTextures.Count == 0)
                {
                    Assert.Ignore("Lightmap baking is not available here (headless editor or no lightmapper).");
                }

                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var result = Scan(null, true, AssetKinds.Textures);

                CollectionAssert.Contains(result.ScannedScenePaths, scenePath);
                foreach (var texture in bakedTextures)
                {
                    Assert.IsFalse(result.Unused.Any(u => u.Path == texture), texture + " is listed as unused");
                    Assert.IsNotNull(result.Explain(texture));
                }
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                AssetDatabase.DeleteAsset(scenePath);
                AssetDatabase.DeleteAsset(P("Scenes/Baked.lighting"));
                AssetDatabase.DeleteAsset(bakeFolder);
            }
        }

        // ------------------------------------------------------------------ backup folder

        [Test]
        public void Backup_RoundTrip_KeepsGuidAndRemovesEmptyFolders()
        {
            Directory.CreateDirectory(P("Backup/Deep"));
            AssetDatabase.Refresh();
            var path = AssetDatabase.GetAssetPath(Tex("Backup/Deep/tBackup"));
            var guid = AssetDatabase.AssetPathToGUID(path);

            var failed = new List<string>();
            var session = AssetBackup.MoveToBackup(new[] { path }, failed);
            try
            {
                Assert.IsNotNull(session);
                Assert.IsEmpty(failed);
                Assert.IsFalse(File.Exists(path));
                Assert.IsFalse(File.Exists(path + ".meta"));
                Assert.IsTrue(File.Exists(Path.Combine(session, path)));
                Assert.IsTrue(File.Exists(Path.Combine(session, path + ".meta")));

                var removed = AssetBackup.RemoveEmptyParentFolders(new[] { path });
                CollectionAssert.AreEqual(new[] { P("Backup/Deep"), P("Backup") }, removed);
                Assert.IsFalse(Directory.Exists(P("Backup")));
                Assert.IsFalse(File.Exists(P("Backup") + ".meta"));
                Assert.IsTrue(Directory.Exists(Root));
                AssetDatabase.Refresh();

                var listed = AssetBackup.ListSessions().Single(s => s.FullPath == session);
                Assert.AreEqual(1, listed.FileCount);
                Assert.AreEqual(Png.Length, listed.SizeBytes);

                var result = AssetBackup.Restore(session);
                AssetDatabase.Refresh();

                Assert.AreEqual(1, result.Restored);
                Assert.IsEmpty(result.Conflicts);
                Assert.IsEmpty(result.Errors);
                Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(path));
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Texture2D>(path));
                Assert.IsFalse(Directory.Exists(session));
            }
            finally
            {
                if (session != null && Directory.Exists(session)) Directory.Delete(session, true);
            }
        }

        [Test]
        public void Backup_Restore_DoesNotOverwriteAnExistingFile()
        {
            var path = AssetDatabase.GetAssetPath(Tex("T/tConflict"));
            var session = AssetBackup.MoveToBackup(new[] { path }, new List<string>());
            try
            {
                AssetDatabase.Refresh();
                File.WriteAllText(path, "something else took this path");

                var result = AssetBackup.Restore(session);

                Assert.AreEqual(0, result.Restored);
                CollectionAssert.AreEqual(new[] { path }, result.Conflicts);
                Assert.AreEqual("something else took this path", File.ReadAllText(path));
                Assert.IsTrue(File.Exists(Path.Combine(session, path)), "the backed-up file must stay in the backup");
            }
            finally
            {
                if (session != null && Directory.Exists(session)) Directory.Delete(session, true);
                if (Directory.Exists(AssetBackup.BackupRoot) && !Directory.EnumerateFileSystemEntries(AssetBackup.BackupRoot).Any())
                {
                    Directory.Delete(AssetBackup.BackupRoot);
                }
                File.Delete(path);
                File.Delete(path + ".meta");
                AssetDatabase.Refresh();
            }
        }

        [Test]
        public void Backup_DeleteSession_RemovesItAndRefusesOtherFolders()
        {
            var path = AssetDatabase.GetAssetPath(Tex("T/tDeleteMe"));
            var session = AssetBackup.MoveToBackup(new[] { path }, new List<string>());
            AssetDatabase.Refresh();
            Assert.IsTrue(Directory.Exists(session));

            Assert.Throws<ArgumentException>(() => AssetBackup.DeleteSession(Root));
            Assert.Throws<ArgumentException>(() => AssetBackup.DeleteSession(Path.Combine(session, "Assets")));
            Assert.IsTrue(Directory.Exists(Root));

            AssetBackup.DeleteSession(session);

            Assert.IsFalse(Directory.Exists(session));
            Assert.IsFalse(AssetBackup.ListSessions().Any(s => s.FullPath == session));
        }

        [Test]
        public void Backup_MissingFile_IsReportedAsFailed()
        {
            var failed = new List<string>();
            var session = AssetBackup.MoveToBackup(new[] { P("T/doesNotExist.png") }, failed);

            Assert.IsNull(session);
            CollectionAssert.AreEqual(new[] { P("T/doesNotExist.png") }, failed);
        }
    }
}
