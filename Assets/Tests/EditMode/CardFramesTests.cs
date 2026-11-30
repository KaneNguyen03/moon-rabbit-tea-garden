using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.Core.Tests
{
    public class CardFramesTests
    {
        const string CatalogPath = "Assets/VuonTra/Content/GameCatalog.asset";

        GameObject root;
        GameRunner runner;
        GardenScreen screen;
        GameCatalog catalog;

        [SetUp]
        public void SetUp()
        {
            L10n.SetLocale("vi");
            UiKit.SetLargeText(false);
            var seeded = AssetDatabase.LoadAssetAtPath<GameCatalog>(CatalogPath);
            Assert.IsNotNull(seeded, "Run VuonTra > Seed Content first.");
            catalog = Object.Instantiate(seeded);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(catalog);
            UiFrames.Use(null);
            Motion.SetReduced(false);
            UiKit.SetLargeText(false);
            PlayerPrefs.DeleteKey("text.large");
            L10n.SetLocale("vi");
        }

        void Build(bool worker = true)
        {
            root = new GameObject("Game");
            var cam = new GameObject("Cam", typeof(Camera));
            cam.transform.SetParent(root.transform);
            runner = root.AddComponent<GameRunner>();
            runner.Catalog = catalog;
            GameState s = GameState.NewGame(catalog.BuildDefs());
            s.Levels[0] = 12; s.Levels[1] = 4;
            s.Plots = 4;
            s.GardenXp = Garden.XpForLevel(5);
            s.HintSeen = true;
            s.TutorialStep = Tutorial.Steps;
            s.Newcomer.Closed = true;
            if (worker) Rabbits.Assign(s, Rabbits.ArriveKind(s, "tho-bong", "Bông").Id, 0);
            s.FreshKinds.Clear();
            runner.Init(s);
            runner.State.IntrosSeen.UnionWith(Intros.All);
            runner.State.IntrosTried.UnionWith(Intros.All);
            screen = root.AddComponent<GardenScreen>();
            screen.Runner = runner;
            screen.Cam = cam.GetComponent<Camera>();
            screen.Raining = () => false;
            screen.Build();
            Motion.SetReduced(true);
            screen.Shell.StartGame();
            screen.Refresh();
            Step(1.2f);
        }

        void Step(float seconds)
        {
            for (float t = 0f; t < seconds; t += 1f / 30f) screen.Advance(1f / 30f);
        }

        Transform At(string path)
        {
            Transform t = root.transform.Find(path);
            Assert.IsNotNull(t, "Missing UI object: " + path);
            return t;
        }

        static Sprite Painted()
        {
            var tex = new Texture2D(96, 96) { hideFlags = HideFlags.HideAndDontSave };
            return Sprite.Create(tex, new Rect(0, 0, 96, 96), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(32, 32, 32, 32));
        }

        static Rect World(Transform t)
        {
            var corners = new Vector3[4];
            ((RectTransform)t).GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        [Test]
        public void EveryFrameKindHasASlotInTheCatalog()
        {
            Sprite painted = Painted();
            catalog.CardFrame = painted;
            catalog.TabFrame = painted;
            Assert.AreSame(painted, catalog.FrameArt(FrameKind.Card));
            Assert.AreSame(painted, catalog.FrameArt(FrameKind.Tab));
            Assert.IsNull(catalog.FrameArt(FrameKind.Button));
            foreach (FrameKind kind in System.Enum.GetValues(typeof(FrameKind)))
                Assert.DoesNotThrow(() => catalog.FrameArt(kind), kind.ToString());
        }

        [Test]
        public void WithoutPaintedFramesTheCardKeepsItsFlatFaceAndLip()
        {
            Build();
            screen.FocusStation(0);
            Step(0.5f);
            Image lip = At("Canvas/Card/Lip").GetComponent<Image>();
            Image face = At("Canvas/Card/Face").GetComponent<Image>();
            Assert.AreSame(catalog.Panel, face.sprite);
            Assert.AreEqual(Palette.Paper, face.color);
            Assert.AreEqual(Palette.CardLip, lip.color);
            Assert.AreEqual(10f, ((RectTransform)face.transform).offsetMin.y, 0.01f, "the face sits above the lip");
        }

        [Test]
        public void APaintedCardFrameReplacesFaceAndLipWithoutTint()
        {
            Sprite painted = Painted();
            catalog.CardFrame = painted;
            Build();
            screen.FocusStation(0);
            Step(0.5f);
            Assert.IsNull(root.transform.Find("Canvas/Card/Lip"), "the painted frame carries its own lip");
            Image face = At("Canvas/Card/Face").GetComponent<Image>();
            Assert.AreSame(painted, face.sprite);
            Assert.AreEqual(Color.white, face.color);
            Assert.AreEqual(Image.Type.Sliced, face.type);
            Assert.IsTrue(face.raycastTarget, "a tap on the card still does not reach the garden");
        }

        [Test]
        public void PaintedHudAndTabFramesReachThePurseAndTheTabBar()
        {
            Sprite hud = Painted(), tab = Painted();
            catalog.HudFrame = hud;
            catalog.TabFrame = tab;
            Build();
            Assert.AreSame(hud, At("Canvas/Hud/Purse/Face").GetComponent<Image>().sprite);
            Assert.AreSame(tab, At("Canvas/TabBar/Plate").GetComponent<Image>().sprite);
            Assert.AreSame(catalog.Panel, At("Canvas/Card/Face").GetComponent<Image>().sprite, "a kind without art stays flat");
        }

        [Test]
        public void APaintedButtonFrameShowsUntintedAndGreysWhenOff()
        {
            catalog.ButtonFrame = Painted();
            UiFrames.Use(catalog);
            root = new GameObject("Game", typeof(RectTransform));
            ChunkyButton button = UiKit.Chunky(UiKit.Rect("Buy", root.transform), catalog.Panel, () => { });
            Assert.AreSame(catalog.ButtonFrame, button.Face.sprite);
            Assert.AreEqual(Color.white, button.Face.color);
            button.SetEnabled(false);
            Assert.AreEqual(Palette.Track, button.Face.color);
            button.SetEnabled(true);
            Assert.AreEqual(Color.white, button.Face.color);
            Assert.AreEqual(0f, button.Lip.color.a, "the painted button carries its own lip");
        }

        [Test]
        public void TheStationCardShowsTheWorkerThePropAndTheDish()
        {
            Build();
            screen.FocusStation(0);
            Step(0.5f);
            StationData data = catalog.Stations[0];
            StationSceneView scene = screen.CardScene;
            Assert.IsTrue(scene.Prop.enabled);
            Assert.AreSame(data.Prop, scene.Prop.sprite);
            Assert.AreEqual(data.Product != null, scene.Dish.enabled);
            if (data.Product != null) Assert.AreSame(data.Product, scene.Dish.sprite);
            Assert.IsTrue(scene.Worker.enabled, "the rabbit working here is in the picture");
            Assert.AreSame(catalog.RabbitArt(Rabbits.AtStation(runner.State, 0)), scene.Worker.sprite);
            Assert.Less(scene.Worker.rectTransform.anchoredPosition.x, scene.Prop.rectTransform.anchoredPosition.x);
        }

        [Test]
        public void AStationWithNobodyWorkingShowsNoRabbit()
        {
            Build(worker: false);
            screen.FocusStation(0);
            Step(0.5f);
            Assert.IsFalse(screen.CardScene.Worker.enabled);
            Assert.IsTrue(screen.CardScene.Prop.enabled);
        }

        [Test]
        public void AClosedStationShowsOnlyItsProp()
        {
            Build();
            screen.FocusStation(2);
            Step(0.5f);
            Assert.AreSame(catalog.Stations[2].Prop, screen.CardScene.Prop.sprite);
            Assert.IsFalse(screen.CardScene.Dish.enabled);
            Assert.IsFalse(screen.CardScene.Worker.enabled);
        }

        [TestCase(false, "vi")]
        [TestCase(true, "vi")]
        [TestCase(false, "en")]
        [TestCase(true, "en")]
        public void TheScenePictureStaysClearOfTheBuyModesAndInsideTheCard(bool large, string locale)
        {
            L10n.SetLocale(locale);
            UiKit.SetLargeText(large);
            Build();
            screen.FocusStation(0);
            Step(0.5f);
            Rect scene = World(At("Canvas/Card/Scene")), modes = World(At("Canvas/Card/Modes/Track")), card = World(At("Canvas/Card"));
            Rect dish = World(At("Canvas/Card/Dish"));
            Assert.Less(scene.xMax, modes.xMin, "left of the buy modes");
            Assert.Greater(scene.xMin, card.xMin);
            Assert.GreaterOrEqual(scene.yMin, dish.yMax - 0.01f, "above the dish row");
            foreach (Image picture in new[] { screen.CardScene.Worker, screen.CardScene.Prop, screen.CardScene.Dish })
            {
                if (!picture.enabled) continue;
                Rect box = World(picture.transform);
                Assert.GreaterOrEqual(box.xMin, scene.xMin, picture.name);
                Assert.LessOrEqual(box.xMax, scene.xMax, picture.name);
            }
        }

        Image HungLantern() => At("Canvas/Garden/Content/Lantern").GetComponent<Image>();

        Image SwatchUnder(Transform holder)
        {
            foreach (Image image in holder.GetComponentsInChildren<Image>(true))
                if (image.name == "Fill") return image;
            Assert.Fail("no lantern swatch under " + holder.name);
            return null;
        }

        void AssertLooksAsHung(Image swatch, int lanternColor)
        {
            runner.State.LanternColor = lanternColor;
            screen.Refresh();
            Image hung = HungLantern();
            Assert.AreSame(GardenScreen.LanternArt(catalog, lanternColor), hung.sprite, "the garden hangs the art for this colour");
            Assert.AreSame(LanternSwatch.HeadOf(hung.sprite), swatch.sprite, "the head of the lantern the garden hangs");
            Assert.AreSame(hung.sprite.texture, swatch.sprite.texture, "cut from the garden's own picture");
            Assert.IsTrue(hung.sprite.rect.Contains(swatch.sprite.rect.min) && hung.sprite.rect.Contains(swatch.sprite.rect.max), "inside the lantern picture");
            Assert.Less(swatch.sprite.rect.height, hung.sprite.rect.height / 2f, "only the head, not the post");
            Assert.AreNotSame(catalog.StoneLantern, hung.sprite, "the stone lantern never takes the colour");
            Assert.AreEqual(GardenScreen.LanternTint(lanternColor), swatch.color, "the garden's own tint");
            Assert.AreEqual(hung.color, swatch.color, "what the garden shows once this colour hangs");
            Assert.IsTrue(swatch.preserveAspect);
        }

        [Test]
        public void EachShopLanternColourLooksAsTheGardenHangsIt()
        {
            Assert.IsNotNull(catalog.HangingLantern, "the hanging lantern is drawn");
            Build();
            for (int color = 0; color < Decor.LanternColors.Length; color++)
                AssertLooksAsHung(SwatchUnder(At("Canvas/Shop/Card/Body/Rows/Decor/Lanterns/Dot " + color)), color);
        }

        [Test]
        public void TheTrunksLanternOfferLooksAsTheGardenHangsIt()
        {
            Build();
            const int cal = 4;
            var offer = new TrunkOffer { Slot = 0, Code = "lantern", Kind = TrunkKind.Lantern, Id = "lantern:" + cal, Amount = 1, FullPrice = 10, Price = 10 };
            screen.TrunkCard.Open(new TrunkShelf { Open = true, Offers = new[] { offer } });
            AssertLooksAsHung(SwatchUnder(screen.TrunkCard.TileOf(0)), MonthPass.LanternIndex(cal));
        }

        [Test]
        public void TheMonthPassLanternLooksAsTheGardenHangsIt()
        {
            Build();
            screen.OpenSheet(2);
            screen.Refresh();
            int cal = MonthPass.CalendarMonth(MonthPass.MonthOf(runner.TodayNumber));
            Image swatch = null;
            for (int page = 0; page < MonthPassView.Pages && swatch == null; page++)
            {
                screen.MonthPassRows.ShowPage(page);
                screen.Refresh();
                foreach (Image image in At("Canvas/Sheet/Panel/Quests/Content/MonthPassRow").GetComponentsInChildren<Image>(false))
                    if (image.name == "Icon" && image.sprite == LanternSwatch.SpriteFor(catalog, MonthPass.LanternIndex(cal))) swatch = image;
            }
            Assert.IsNotNull(swatch, "the lantern tier shows the hanging lantern");
            AssertLooksAsHung(swatch, MonthPass.LanternIndex(cal));
        }

        [Test]
        public void WithoutLanternArtTheSwatchFallsBackToADotOfTheFullColour()
        {
            catalog.Decor = new Sprite[0];
            catalog.LanternPaper = null;
            Assert.IsNull(catalog.HangingLantern);
            Assert.AreSame(catalog.Round, LanternSwatch.SpriteFor(catalog, 2));
            Assert.AreEqual(Palette.Hex(Decor.LanternColors[2]), LanternSwatch.TintFor(catalog, 2));
        }

        [Test]
        public void TheUncolouredLanternKeepsItsWarmPaperAndNoTint()
        {
            Assert.AreSame(catalog.HangingLantern, GardenScreen.LanternArt(catalog, 0));
            Assert.AreEqual(Color.white, GardenScreen.LanternTint(0));
            Assert.IsNotNull(catalog.LanternPaper, "the pale paper a colour is hung on is seeded");
            Assert.AreSame(catalog.LanternPaper, GardenScreen.LanternArt(catalog, 1));
            Assert.AreEqual(catalog.HangingLantern.rect.size, catalog.LanternPaper.rect.size, "drawn the same size as the warm one");
        }

        static readonly List<int> NamedLanternColours = AllNamedLanternColours();

        static List<int> AllNamedLanternColours()
        {
            var colours = new List<int>();
            for (int c = 1; c < Fairs.LanternIndex(Fairs.All.Count); c++) colours.Add(c);
            return colours;
        }

        static Color PaperOf(Sprite lantern)
        {
            var picture = new Texture2D(2, 2);
            Assert.IsTrue(picture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(lantern.texture))));
            Rect r = lantern.rect;
            int x0 = Mathf.RoundToInt(r.x + r.width * LanternSwatch.Head.x), y0 = Mathf.RoundToInt(r.y + r.height * LanternSwatch.Head.y);
            int w = Mathf.RoundToInt(r.width * LanternSwatch.Head.width), h = Mathf.RoundToInt(r.height * LanternSwatch.Head.height);
            Color sum = Color.clear;
            int n = 0;
            foreach (Color px in picture.GetPixels(x0, y0, w, h))
            {
                Color.RGBToHSV(px, out _, out _, out float v);
                if (px.a < 0.95f || v < 0.6f) continue;
                sum += px;
                n++;
            }
            Object.DestroyImmediate(picture);
            Assert.Greater(n, 500, "the paper of " + lantern.name);
            return sum / n;
        }

        static float HueOf(Color c)
        {
            Color.RGBToHSV(c, out float hue, out _, out _);
            return hue * 360f;
        }

        static float HueApart(float a, float b)
        {
            float d = Mathf.Abs(a - b) % 360f;
            return d > 180f ? 360f - d : d;
        }

        static float HungHue(GameCatalog catalog, int color) => HueOf(PaperOf(GardenScreen.LanternArt(catalog, color)) * GardenScreen.LanternTint(color));

        [Test]
        public void EveryLanternColourKeepsItsHueOnThePaperItIsHungOn()
        {
            foreach (int color in NamedLanternColours)
            {
                float named = HueOf(Palette.Hex(MonthPass.LanternHex(color)));
                float hung = HungHue(catalog, color);
                Assert.LessOrEqual(HueApart(named, hung), 15f, "colour " + color + " (" + MonthPass.LanternHex(color) + ") is named at hue " + named + " but hangs at " + hung);
            }
        }

        [Test]
        public void TheShopsFourLanternColoursAreToldApartByHue()
        {
            for (int a = 0; a < Decor.LanternColors.Length; a++)
            for (int b = a + 1; b < Decor.LanternColors.Length; b++)
                Assert.GreaterOrEqual(HueApart(HungHue(catalog, a), HungHue(catalog, b)), 45f, "shop colours " + a + " and " + b);
        }
    }
}
