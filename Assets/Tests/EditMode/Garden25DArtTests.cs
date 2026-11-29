using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VuonTra.EditorTools;
using VuonTra.Game;

namespace VuonTra.Core.Tests
{
    public class Garden25DArtTests
    {
        static string[] Files(string folder) => Directory.GetFiles(folder, "*.png");

        [Test]
        public void Every_Two_And_A_Half_D_Picture_Imports_With_Mipmaps_Trilinear_And_Its_ASTC_Size_As_ADR_0008_Says()
        {
            int count = 0;
            foreach (var (folder, kind) in new[] { (BillboardArt.StandFolder, ArtKind.Stand), (BillboardArt.FlatFolder, ArtKind.Flat), (BillboardArt.TileFolder, ArtKind.Tile) })
                foreach (string file in Files(folder))
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(file.Replace('\\', '/'));
                    Assert.AreEqual(TextureImporterShape.Texture2D, importer.textureShape, file + " is a flat picture, never a cubemap");
                    Assert.IsTrue(importer.mipmapEnabled, file + ": ADR-0008 item 5, mipmaps after an 8 px edge bleed");
                    Assert.AreEqual(FilterMode.Trilinear, importer.filterMode, file);
                    Assert.AreEqual(TextureImporterMipFilter.KaiserFilter, importer.mipmapFilter, file);
                    Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression, file + ": the Editor and its shots stay uncompressed");
                    foreach (string platform in new[] { "Android", "iPhone", "WebGL" })
                    {
                        TextureImporterPlatformSettings own = importer.GetPlatformTextureSettings(platform);
                        Assert.IsTrue(own.overridden, file + " " + platform);
                        Assert.AreEqual(TextureImporterFormat.ASTC_6x6, own.format, file + " " + platform + ": stills and ground ASTC 6x6 (quy-trinh.md §5)");
                    }
                    if (kind == ArtKind.Tile)
                    {
                        Assert.AreEqual(TextureImporterType.Default, importer.textureType, file);
                        Assert.AreEqual(TextureWrapMode.Repeat, importer.wrapMode, file + " repeats");
                        count++;
                        continue;
                    }
                    Assert.AreEqual(TextureImporterType.Sprite, importer.textureType, file);
                    Assert.AreEqual(SpriteImportMode.Single, importer.spriteImportMode, file);
                    Assert.AreEqual(BillboardArt.PixelsPerUnitOf(kind), importer.spritePixelsPerUnit, 1e-3, file);
                    Assert.IsTrue(importer.alphaIsTransparency, file);
                    var settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    Assert.AreEqual(SpriteMeshType.Tight, settings.spriteMeshType, file);
                    count++;
                }
            Assert.Greater(count, 10);
            Assert.AreEqual(390f, BillboardArt.PixelsPerUnitOf(ArtKind.Stand), "448 px = 1.15 m = one rabbit");
            Assert.AreEqual(223f, BillboardArt.PixelsPerUnitOf(ArtKind.Frame), "256 px = one rabbit in a video frame");
            Assert.AreEqual(300f, BillboardArt.PixelsPerUnitOf(ArtKind.Flat));
        }

        [Test]
        public void Rabbit_Frames_Import_As_ASTC_4x4_Sprites_Sharing_One_Foot_Pivot_Per_Clip()
        {
            var pivots = BillboardArt.FramePivots();
            Assert.IsTrue(pivots.ContainsKey("THO-10") && pivots.ContainsKey("THO-11") && pivots.ContainsKey("THO-12"), "idle, tea station and pour");
            foreach (string clip in Directory.GetDirectories(BillboardArt.FrameFolder))
            {
                string key = Path.GetFileName(clip);
                string[] files = Files(clip);
                Assert.Greater(files.Length, 7, key + " has a loop of frames");
                foreach (string file in files)
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(file.Replace('\\', '/'));
                    Assert.AreEqual(BillboardArt.PixelsPerUnitOf(ArtKind.Frame), importer.spritePixelsPerUnit, 1e-3, file);
                    Assert.IsTrue(importer.mipmapEnabled, file);
                    Assert.AreEqual(FilterMode.Trilinear, importer.filterMode, file);
                    Assert.AreEqual(TextureImporterFormat.ASTC_4x4, importer.GetPlatformTextureSettings("Android").format, file + ": rabbits ASTC 4x4");
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(file.Replace('\\', '/'));
                    Assert.AreEqual(pivots[key].x, sprite.pivot.x / sprite.rect.width, 1e-3, file + " shares its clip's pivot, so the rabbit does not slide");
                    Assert.AreEqual(pivots[key].y, sprite.pivot.y / sprite.rect.height, 1e-3, file);
                }
            }
        }

        [Test]
        public void A_Fur_Mask_Imports_Linear_Beside_Its_Frame_And_A_Light_Layer_Takes_Its_Base_Pivot()
        {
            Assert.AreEqual("Assets/X/THO-10_00.png", BillboardArt.FurMaskFrame("Assets/X/THO-10_00_long.png"), "a breed's fur mask sits beside its frame (ADR-0008 item 4)");
            Assert.IsNull(BillboardArt.FurMaskFrame("Assets/X/THO-10_00.png"));
            Assert.IsFalse(BillboardArt.SrgbOf(ArtKind.FurMask), "a mask is data, not colour");
            Assert.AreEqual(TextureImporterFormat.ASTC_4x4, BillboardArt.MobileFormatOf(ArtKind.FurMask));
            Assert.AreEqual(BillboardArt.PixelsPerUnitOf(ArtKind.Frame), BillboardArt.PixelsPerUnitOf(ArtKind.FurMask));
            Assert.AreEqual(BillboardArt.StandFolder + "/prop_am-tra.png", BillboardArt.LightLayerBase(BillboardArt.StandFolder + "/prop_am-tra_than.png"));
            Assert.AreEqual(BillboardArt.StandFolder + "/decor_lantern.png", BillboardArt.LightLayerBase(BillboardArt.StandFolder + "/decor_lantern_sang.png"));
            foreach (string layer in new[] { "prop_am-tra_than", "decor_lantern_sang" })
            {
                var lit = AssetDatabase.LoadAssetAtPath<Sprite>(BillboardArt.StandFolder + "/" + layer + ".png");
                var lamp = AssetDatabase.LoadAssetAtPath<Sprite>(BillboardArt.LightLayerBase(BillboardArt.StandFolder + "/" + layer + ".png"));
                Assert.AreEqual(lamp.pivot, lit.pivot, layer + " lies exactly over its picture");
                Assert.AreEqual(lamp.rect.size, lit.rect.size, layer);
            }
        }

        [Test]
        public void A_Standing_Billboard_Pivots_On_Its_Lowest_Row_That_Is_At_Least_Half_Opaque_And_A_Flat_One_On_Its_Centre()
        {
            foreach (string file in Files(BillboardArt.StandFolder))
            {
                if (BillboardArt.LightLayerBase(file) != null) continue;
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(file.Replace('\\', '/'));
                Assert.IsNotNull(sprite, file + " imports as a sprite");
                Vector2 foot = BillboardArt.FootPivot(file);
                Assert.AreEqual(foot.x, sprite.pivot.x / sprite.rect.width, 1e-3, file + " pivots across on the middle of its feet");
                Assert.AreEqual(foot.y, sprite.pivot.y / sprite.rect.height, 1e-3, file);
                Assert.AreEqual(0f, GardenStand.FootOf(sprite), file + " is placed by its pivot");
            }
            foreach (string file in Files(BillboardArt.FlatFolder))
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(file.Replace('\\', '/'));
                Assert.AreEqual(0.5f, sprite.pivot.y / sprite.rect.height, 1e-3, file);
            }
        }

        [Test]
        public void The_Two_D_Garden_Keeps_Its_Own_Import_Without_Mipmaps()
        {
            foreach (string name in new[] { "prop_tra-sua", "prop_am-tra", "pad_san-go", "decor_bon-hoa" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(FinalArt.Folder + "/" + name + ".png");
                Assert.IsFalse(importer.mipmapEnabled, name);
                Assert.AreNotEqual(FilterMode.Trilinear, importer.filterMode, name);
            }
        }

        [Test]
        public void A_Lamp_Post_Standing_On_One_Side_Of_Its_Picture_Pivots_Under_The_Post_Not_The_Middle()
        {
            string file = Path.Combine(Application.temporaryCachePath, "post.png");
            var image = new Texture2D(10, 20, TextureFormat.RGBA32, false);
            var px = new Color32[200];
            for (int y = 0; y < 20; y++) px[y * 10 + 2] = new Color32(0, 0, 0, 255);
            for (int y = 12; y < 18; y++)
                for (int x = 2; x < 10; x++) px[y * 10 + x] = new Color32(0, 0, 0, 255);
            image.SetPixels32(px);
            File.WriteAllBytes(file, image.EncodeToPNG());
            Object.DestroyImmediate(image);
            try
            {
                Assert.AreEqual(0.25f, BillboardArt.FootPivot(file).x, 1e-6, "the post's foot, at x = 2.5 of 10, not the lantern that hangs to the right");
                Assert.AreEqual(0f, BillboardArt.FootPivot(file).y, 1e-6);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Test]
        public void Two_Feet_Of_Different_Widths_Pivot_Midway_Between_Their_Outer_Columns_Not_On_Their_Weighted_Mean()
        {
            string file = Path.Combine(Application.temporaryCachePath, "two-feet.png");
            var image = new Texture2D(10, 20, TextureFormat.RGBA32, false);
            var px = new Color32[200];
            for (int y = 0; y < 20; y++)
            {
                px[y * 10 + 1] = new Color32(0, 0, 0, 255);
                for (int x = 6; x < 9; x++) px[y * 10 + x] = new Color32(0, 0, 0, 255);
            }
            image.SetPixels32(px);
            File.WriteAllBytes(file, image.EncodeToPNG());
            Object.DestroyImmediate(image);
            try
            {
                Assert.AreEqual(0.5f, BillboardArt.FootPivot(file).x, 1e-6, "art bible §10: the middle of the opaque columns in the bottom band, columns 1 to 8 of 10, not the mean 0.575 that a thick leg drags right");
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Test]
        public void The_Foot_Row_Is_The_Lowest_Row_With_Alpha_Of_At_Least_Half()
        {
            string file = Path.Combine(Application.temporaryCachePath, "foot-row.png");
            var image = new Texture2D(4, 10, TextureFormat.RGBA32, false);
            var px = new Color32[40];
            for (int x = 0; x < 4; x++)
            {
                px[1 * 4 + x] = new Color32(0, 0, 0, 100);
                px[3 * 4 + x] = new Color32(0, 0, 0, 200);
            }
            image.SetPixels32(px);
            File.WriteAllBytes(file, image.EncodeToPNG());
            Object.DestroyImmediate(image);
            try
            {
                Assert.AreEqual(0.3f, BillboardArt.FootShare(file), 1e-6, "a faint row under the feet does not count");
                Assert.AreEqual(0.5f, BillboardArt.FootPivot(file).x, 1e-6, "a full-width foot row is centred");
            }
            finally
            {
                File.Delete(file);
            }
        }
    }
}
