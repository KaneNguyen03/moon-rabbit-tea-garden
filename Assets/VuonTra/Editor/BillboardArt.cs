using System.IO;
using UnityEditor;
using UnityEngine;

namespace VuonTra.EditorTools
{
    public static class BillboardArt
    {
        public const string Folder = "Assets/VuonTra/Art/Garden25D";
        public const string StandFolder = Folder + "/Stand", FlatFolder = Folder + "/Flat";
        public const byte FootAlpha = 128;

        public static void Import()
        {
            ImportFolder(StandFolder, true);
            ImportFolder(FlatFolder, false);
        }

        public const float FootBandShare = 0.03f;

        public static float FootShare(string file) => FootPivot(file).y;

        public static Vector2 FootPivot(string file)
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(file));
            int w = source.width, h = source.height;
            Color32[] px = source.GetPixels32();
            Object.DestroyImmediate(source);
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

        public const int BleedReach = 8;

        public static void Bleed(Color32[] px, int w, int h, int reach)
        {
            var queue = new System.Collections.Generic.Queue<int>();
            var steps = new int[px.Length];
            for (int i = 0; i < px.Length; i++)
            {
                steps[i] = px[i].a >= FootAlpha ? 0 : -1;
                if (steps[i] == 0) queue.Enqueue(i);
            }
            while (queue.Count > 0)
            {
                int at = queue.Dequeue();
                if (steps[at] >= reach) continue;
                int ax = at % w, ay = at / w;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int x = ax + dx, y = ay + dy;
                        if ((dx == 0 && dy == 0) || x < 0 || y < 0 || x >= w || y >= h) continue;
                        int next = y * w + x;
                        if (steps[next] >= 0 || px[next].a != 0) continue;
                        steps[next] = steps[at] + 1;
                        Color32 source = px[at];
                        px[next] = new Color32(source.r, source.g, source.b, 0);
                        queue.Enqueue(next);
                    }
            }
        }

        static void BleedFile(string file)
        {
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            image.LoadImage(File.ReadAllBytes(file));
            Color32[] px = image.GetPixels32();
            Color32[] bled = (Color32[])px.Clone();
            Bleed(bled, image.width, image.height, BleedReach);
            bool changed = false;
            for (int i = 0; i < px.Length && !changed; i++) changed = !px[i].Equals(bled[i]);
            if (changed)
            {
                image.SetPixels32(bled);
                image.Apply();
                File.WriteAllBytes(file, image.EncodeToPNG());
                AssetDatabase.ImportAsset(file, ImportAssetOptions.ForceUpdate);
            }
            Object.DestroyImmediate(image);
        }

        static void ImportFolder(string folder, bool standing)
        {
            if (!Directory.Exists(folder)) return;
            foreach (string path in Directory.GetFiles(folder, "*.png"))
            {
                string file = path.Replace('\\', '/');
                var importer = AssetImporter.GetAtPath(file) as TextureImporter;
                if (importer == null) continue;
                BleedFile(file);
                Vector2 pivot = standing ? FootPivot(file) : new Vector2(0.5f, 0.5f);
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                bool ok = importer.textureType == TextureImporterType.Sprite
                    && importer.spriteImportMode == SpriteImportMode.Single
                    && importer.alphaIsTransparency
                    && importer.mipmapEnabled
                    && importer.filterMode == FilterMode.Trilinear
                    && importer.textureCompression == TextureImporterCompression.Uncompressed
                    && settings.spriteMeshType == SpriteMeshType.Tight
                    && settings.spriteAlignment == (int)SpriteAlignment.Custom
                    && Vector2.Distance(settings.spritePivot, pivot) < 1e-4f;
                if (ok) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = true;
                importer.filterMode = FilterMode.Trilinear;
                importer.spritePixelsPerUnit = 100;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.Tight;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
        }
    }
}
