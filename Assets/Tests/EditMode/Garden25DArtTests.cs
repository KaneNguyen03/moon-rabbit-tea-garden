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
        public void The_Two_And_A_Half_D_Billboards_Import_With_Mipmaps_And_Trilinear_Uncompressed()
        {
            int count = 0;
            foreach (string folder in new[] { BillboardArt.StandFolder, BillboardArt.FlatFolder })
                foreach (string file in Files(folder))
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(file.Replace('\\', '/'));
                    Assert.AreEqual(TextureImporterType.Sprite, importer.textureType, file);
                    Assert.AreEqual(SpriteImportMode.Single, importer.spriteImportMode, file);
                    Assert.IsTrue(importer.mipmapEnabled, file + ": art bible §11 and ADR-0008 item 5, a picture shrunk about four times needs mipmaps");
                    Assert.AreEqual(FilterMode.Trilinear, importer.filterMode, file);
                    Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression, file);
                    Assert.IsTrue(importer.alphaIsTransparency, file);
                    var settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    Assert.AreEqual(SpriteMeshType.Tight, settings.spriteMeshType, file + " draws only its painted pixels, so its bounds start at its feet");
                    count++;
                }
            Assert.Greater(count, 10);
        }

        [Test]
        public void Every_Billboard_Has_Its_Edge_Colour_Bled_Eight_Pixels_Into_The_Clear_Area()
        {
            int count = 0;
            foreach (string folder in new[] { BillboardArt.StandFolder, BillboardArt.FlatFolder })
                foreach (string file in Files(folder))
                {
                    var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    image.LoadImage(File.ReadAllBytes(file));
                    Color32[] px = image.GetPixels32();
                    Color32[] again = (Color32[])px.Clone();
                    BillboardArt.Bleed(again, image.width, image.height, BillboardArt.BleedReach);
                    Object.DestroyImmediate(image);
                    for (int i = 0; i < px.Length; i++)
                        if (!px[i].Equals(again[i])) Assert.Fail(file + " pixel " + i + " is not bled yet: the import must bleed the edge colour before mipmaps average it in");
                    count++;
                }
            Assert.Greater(count, 10);
            Assert.GreaterOrEqual(BillboardArt.BleedReach, 8);
        }

        [Test]
        public void Bleeding_Fills_Clear_Pixels_Within_Reach_With_The_Nearest_Solid_Colour_And_Changes_No_Alpha()
        {
            const int w = 25, h = 25;
            var px = new Color32[w * h];
            px[12 * w + 12] = new Color32(200, 40, 60, 255);
            px[12 * w + 13] = new Color32(10, 10, 10, 60);
            BillboardArt.Bleed(px, w, h, 8);
            Assert.AreEqual(new Color32(200, 40, 60, 255), px[12 * w + 12], "solid pixels are kept");
            Assert.AreEqual(new Color32(10, 10, 10, 60), px[12 * w + 13], "half-clear edge pixels keep their painted colour");
            Assert.AreEqual(new Color32(200, 40, 60, 0), px[12 * w + 20], "8 pixels away takes the solid colour, still fully clear");
            Assert.AreEqual(new Color32(200, 40, 60, 0), px[4 * w + 4], "diagonal steps count as one");
            Assert.AreEqual(new Color32(0, 0, 0, 0), px[12 * w + 21], "beyond reach stays as it was");
            Color32[] again = (Color32[])px.Clone();
            BillboardArt.Bleed(again, w, h, 8);
            CollectionAssert.AreEqual(px, again, "bleeding twice changes nothing, so the import writes a file once");
        }

        [Test]
        public void A_Standing_Billboard_Pivots_On_Its_Lowest_Row_That_Is_At_Least_Half_Opaque_And_A_Flat_One_On_Its_Centre()
        {
            foreach (string file in Files(BillboardArt.StandFolder))
            {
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
            foreach (string name in new[] { "product_tra-sua", "prop_am-tra", "pad_san-go", "decor_bon-hoa" })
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
