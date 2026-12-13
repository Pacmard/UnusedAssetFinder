using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>
    /// Measures texture assets as they are imported for the current build target: size,
    /// format and the video memory they take once loaded.
    /// </summary>
    public static class TextureReport
    {
        public class Item
        {
            public string Path;
            public string TypeName;
            public bool Used;

            public int Width, Height;
            public int SourceWidth, SourceHeight; // 0 when unknown (not an imported image)
            public string Format;
            public bool Compressed;
            public int MipCount;

            /// <summary>Estimated video memory in bytes: every mip level of every face or slice.</summary>
            public long VideoMemoryBytes;

            public long FileBytes;
            public int MaxSize; // importer limit, 0 when the asset has no texture importer
        }

        /// <summary>
        /// Measures the given texture assets. Each one is loaded briefly to read its imported
        /// size and format, and unloaded again in batches so memory stays flat on big projects.
        /// Returns null when cancelled.
        /// </summary>
        /// <param name="onProgress">Receives a label and 0..1 progress; return true to cancel.</param>
        public static List<Item> Measure(IReadOnlyList<string> paths, Func<string, bool> isUsed,
            Func<string, float, bool> onProgress = null)
        {
            var items = new List<Item>(paths.Count);
            for (int i = 0; i < paths.Count; i++)
            {
                if (onProgress != null && onProgress(paths[i], (float)i / paths.Count)) return null;

                var item = MeasureOne(paths[i]);
                if (item != null)
                {
                    item.Used = isUsed == null || isUsed(paths[i]);
                    items.Add(item);
                }

                if (i % 32 == 31) EditorUtility.UnloadUnusedAssetsImmediate();
            }

            EditorUtility.UnloadUnusedAssetsImmediate();
            return items;
        }

        private static Item MeasureOne(string path)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture>(path);
            if (texture == null) return null;

            var format = texture.graphicsFormat;
            var item = new Item
            {
                Path = path,
                TypeName = texture.GetType().Name,
                Width = texture.width,
                Height = texture.height,
                MipCount = Mathf.Max(1, texture.mipmapCount),
                Format = texture is Texture2D texture2D ? texture2D.format.ToString() : format.ToString(),
                Compressed = GraphicsFormatUtility.IsCompressedFormat(format),
            };

            int slices;
            switch (texture.dimension)
            {
                case TextureDimension.Cube:
                    slices = 6;
                    break;
                case TextureDimension.Tex3D:
                    slices = texture is Texture3D texture3D ? texture3D.depth : 1;
                    break;
                case TextureDimension.Tex2DArray:
                    slices = texture is Texture2DArray array ? array.depth : 1;
                    break;
                case TextureDimension.CubeArray:
                    slices = texture is CubemapArray cubes ? cubes.cubemapCount * 6 : 6;
                    break;
                default:
                    slices = 1;
                    break;
            }
            item.VideoMemoryBytes = VideoMemory(item.Width, item.Height, item.MipCount, format) * slices;

            try
            {
                item.FileBytes = new FileInfo(path).Length;
            }
            catch
            {
                // The size on disk is informational only.
            }

            if (AssetImporter.GetAtPath(path) is TextureImporter importer)
            {
                item.MaxSize = importer.maxTextureSize;
                importer.GetSourceTextureWidthAndHeight(out item.SourceWidth, out item.SourceHeight);
            }

            return item;
        }

        /// <summary>Bytes taken by a texture of this size and format with the given number of mip levels.</summary>
        public static long VideoMemory(int width, int height, int mipCount, GraphicsFormat format)
        {
            if (format == GraphicsFormat.None) return 0;

            // Compressed formats store fixed-size blocks of pixels (4x4 for DXT/BC, up to 12x12 for ASTC).
            long blockBytes = GraphicsFormatUtility.GetBlockSize(format);
            long blockWidth = Math.Max(1u, GraphicsFormatUtility.GetBlockWidth(format));
            long blockHeight = Math.Max(1u, GraphicsFormatUtility.GetBlockHeight(format));

            long total = 0;
            for (int mip = 0; mip < mipCount; mip++)
            {
                long w = Math.Max(1, width >> mip);
                long h = Math.Max(1, height >> mip);
                total += ((w + blockWidth - 1) / blockWidth) * ((h + blockHeight - 1) / blockHeight) * blockBytes;
            }
            return total;
        }
    }
}
