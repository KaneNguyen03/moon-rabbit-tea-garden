using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace VuonTra.EditorTools
{
    public enum ArtKind
    {
        Stand,
        Flat,
        Tile,
        Frame,
        FurMask,
    }

    public static class BillboardArt
    {
        public const string Folder = "Assets/VuonTra/Art/Garden25D";
        public const string StandFolder = Folder + "/Stand", FlatFolder = Folder + "/Flat", TileFolder = Folder + "/Tile", FrameFolder = Folder + "/Frames";
        public const string FrameIndex = FrameFolder + "/frames.json";
        public const string FurMaskSuffix = "_long";
        public const byte FootAlpha = 128;
        public const float FootBandShare = 0.03f;
        public const int StillPixelsPerRabbit = 448, FramePixelsPerRabbit = 256, FlatPixelsPerMetre = 300;
        public const float RabbitMetres = 1.15f;
        public static readonly string[] LightLayerSuffixes = { "_than", "_sang" };
        static readonly string[] Mobile = { "Android", "iPhone", "WebGL" };

        public static float PixelsPerUnitOf(ArtKind kind) => kind switch
        {
            ArtKind.Stand => Mathf.Round(StillPixelsPerRabbit / RabbitMetres),
            ArtKind.Flat => FlatPixelsPerMetre,
            ArtKind.Frame or ArtKind.FurMask => Mathf.Round(FramePixelsPerRabbit / RabbitMetres),
            _ => 100f,
        };

        public static TextureImporterFormat MobileFormatOf(ArtKind kind) =>
            kind == ArtKind.Frame || kind == ArtKind.FurMask ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;

        public static FilterMode FilterOf(ArtKind kind) => FilterMode.Trilinear;

        public static bool MipmapsOf(ArtKind kind) => true;

        public static bool SrgbOf(ArtKind kind) => kind != ArtKind.FurMask;

        public static TextureWrapMode WrapOf(ArtKind kind, string file) =>
            kind == ArtKind.Tile || (kind == ArtKind.Flat && Path.GetFileName(file).StartsWith("loi_", StringComparison.Ordinal)) ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;

        public static string LightLayerBase(string file)
        {
            string name = Path.GetFileNameWithoutExtension(file);
            foreach (string suffix in LightLayerSuffixes)
                if (name.EndsWith(suffix, StringComparison.Ordinal))
                    return Path.Combine(Path.GetDirectoryName(file), name.Substring(0, name.Length - suffix.Length) + ".png").Replace('\\', '/');
            return null;
        }

        public static string FurMaskFrame(string file)
        {
            string name = Path.GetFileNameWithoutExtension(file);
            if (!name.EndsWith(FurMaskSuffix, StringComparison.Ordinal)) return null;
            return Path.Combine(Path.GetDirectoryName(file), name.Substring(0, name.Length - FurMaskSuffix.Length) + ".png").Replace('\\', '/');
        }

        public static void Import()
        {
            ImportFolder(StandFolder, ArtKind.Stand);
            ImportFolder(FlatFolder, ArtKind.Flat);
            ImportFolder(TileFolder, ArtKind.Tile);
            if (!Directory.Exists(FrameFolder)) return;
            Dictionary<string, Vector2> pivots = FramePivots();
            foreach (string clip in Directory.GetDirectories(FrameFolder))
            {
                string key = Path.GetFileName(clip);
                Vector2 pivot = pivots.TryGetValue(key, out Vector2 known) ? known : new Vector2(0.5f, 0f);
                ImportFolder(clip, ArtKind.Frame, pivot);
            }
        }

        public static Dictionary<string, Vector2> FramePivots()
        {
            var pivots = new Dictionary<string, Vector2>();
            if (!File.Exists(FrameIndex)) return pivots;
            string json = File.ReadAllText(FrameIndex);
            int at = 0;
            while (true)
            {
                int quote = json.IndexOf("\"THO-", at, StringComparison.Ordinal);
                if (quote < 0) break;
                int end = json.IndexOf('"', quote + 1);
                string key = json.Substring(quote + 1, end - quote - 1);
                int pivot = json.IndexOf("\"pivot\"", end, StringComparison.Ordinal);
                int open = json.IndexOf('[', pivot), close = json.IndexOf(']', open);
                string[] parts = json.Substring(open + 1, close - open - 1).Split(',');
                pivots[key] = new Vector2(float.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture), float.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture));
                at = close;
            }
            return pivots;
        }

        public static float FootShare(string file) => FootPivot(file).y;

        public static Vector2 FootPivot(string file)
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(file));
            int w = source.width, h = source.height;
            Color32[] px = source.GetPixels32();
            UnityEngine.Object.DestroyImmediate(source);
            int foot = -1;
            for (int y = 0; y < h && foot < 0; y++)
                for (int x = 0; x < w; x++)
                    if (px[y * w + x].a >= FootAlpha) { foot = y; break; }
            if (foot < 0) return new Vector2(0.5f, 0f);
            int band = Mathf.Max(2, Mathf.RoundToInt(h * FootBandShare));
            int left = w, right = -1;
            for (int y = foot; y < Mathf.Min(h, foot + band); y++)
                for (int x = 0; x < w; x++)
                    if (px[y * w + x].a >= FootAlpha)
                    {
                        left = Mathf.Min(left, x);
                        right = Mathf.Max(right, x);
                    }
            return new Vector2((left + right + 1) / 2f / w, (float)foot / h);
        }

        public static Vector2 PivotOf(string file, ArtKind kind)
        {
            if (kind == ArtKind.Flat) return new Vector2(0.5f, 0.5f);
            string lightBase = LightLayerBase(file);
            return FootPivot(lightBase != null && File.Exists(lightBase) ? lightBase : file);
        }

        static void ImportFolder(string folder, ArtKind kind) => ImportFolder(folder, kind, null);

        static void ImportFolder(string folder, ArtKind kind, Vector2? framePivot)
        {
            if (!Directory.Exists(folder)) return;
            foreach (string path in Directory.GetFiles(folder, "*.png"))
            {
                string file = path.Replace('\\', '/');
                var importer = AssetImporter.GetAtPath(file) as TextureImporter;
                if (importer == null) continue;
                ArtKind own = kind == ArtKind.Frame && FurMaskFrame(file) != null ? ArtKind.FurMask : kind;
                Apply(importer, file, own, framePivot ?? (own == ArtKind.Tile ? Vector2.zero : PivotOf(file, own)));
            }
        }

        static void Apply(TextureImporter importer, string file, ArtKind kind, Vector2 pivot)
        {
            bool sprite = kind != ArtKind.Tile;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool ok = importer.textureShape == TextureImporterShape.Texture2D
                && importer.textureType == (sprite ? TextureImporterType.Sprite : TextureImporterType.Default)
                && importer.mipmapEnabled == MipmapsOf(kind)
                && importer.filterMode == FilterOf(kind)
                && importer.sRGBTexture == SrgbOf(kind)
                && importer.wrapMode == WrapOf(kind, file)
                && importer.textureCompression == TextureImporterCompression.Uncompressed
                && importer.mipmapFilter == TextureImporterMipFilter.KaiserFilter
                && MobileOk(importer, kind)
                && (!sprite || (importer.spriteImportMode == SpriteImportMode.Single
                    && importer.alphaIsTransparency
                    && Mathf.Approximately(importer.spritePixelsPerUnit, PixelsPerUnitOf(kind))
                    && settings.spriteMeshType == SpriteMeshType.Tight
                    && settings.spriteAlignment == (int)SpriteAlignment.Custom
                    && Vector2.Distance(settings.spritePivot, pivot) < 1e-4f));
            if (ok) return;
            importer.textureType = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.mipmapEnabled = MipmapsOf(kind);
            importer.mipmapFilter = TextureImporterMipFilter.KaiserFilter;
            importer.filterMode = FilterOf(kind);
            importer.anisoLevel = kind == ArtKind.Tile ? 4 : 1;
            importer.sRGBTexture = SrgbOf(kind);
            importer.wrapMode = WrapOf(kind, file);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            if (sprite)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.spritePixelsPerUnit = PixelsPerUnitOf(kind);
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.Tight;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot;
                settings.wrapMode = WrapOf(kind, file);
                importer.SetTextureSettings(settings);
            }
            foreach (string platform in Mobile)
            {
                TextureImporterPlatformSettings own = importer.GetPlatformTextureSettings(platform);
                own.overridden = true;
                own.format = MobileFormatOf(kind);
                own.maxTextureSize = 2048;
                importer.SetPlatformTextureSettings(own);
            }
            importer.SaveAndReimport();
        }

        static bool MobileOk(TextureImporter importer, ArtKind kind)
        {
            foreach (string platform in Mobile)
            {
                TextureImporterPlatformSettings own = importer.GetPlatformTextureSettings(platform);
                if (!own.overridden || own.format != MobileFormatOf(kind)) return false;
            }
            return true;
        }
    }
}
