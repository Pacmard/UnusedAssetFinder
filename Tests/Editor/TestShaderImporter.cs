using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Pacmard.UnusedAssetFinder.Tests
{
    /// <summary>
    /// Stands in for Shader Graph: a shader produced by a ScriptedImporter (not ShaderImporter)
    /// whose default texture is set the same way Shader Graph's importer sets it.
    /// File format: first line is the GUID of the default texture, the rest is shader source.
    /// </summary>
    [ScriptedImporter(1, "uafshader")]
    public class TestShaderImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            var lines = File.ReadAllLines(ctx.assetPath);
            var texturePath = AssetDatabase.GUIDToAssetPath(lines[0].Trim());
            var source = string.Join("\n", lines, 1, lines.Length - 1);

            var shader = ShaderUtil.CreateShaderAsset(ctx, source, false);
            ctx.DependsOnSourceAsset(texturePath);
            var texture = AssetDatabase.LoadAssetAtPath<Texture>(texturePath);
            EditorMaterialUtility.SetShaderNonModifiableDefaults(shader, new[] { "_Extra" }, new[] { texture });

            ctx.AddObjectToAsset("MainAsset", shader);
            ctx.SetMainObject(shader);
        }
    }
}
