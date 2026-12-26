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
    [MonetizationOn]
    public class MoonPassScreenTests
    {
        GameObject root;
        GameRunner runner;
        GardenScreen screen;
        MemoryAnalytics analytics;

        [SetUp]
        public void SetUp()
        {
            L10n.SetLocale("vi");
            Motion.SetReduced(true);
            var catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            root = new GameObject("Game");
            var cam = new GameObject("Cam", typeof(Camera));
            cam.transform.SetParent(root.transform);
            runner = root.AddComponent<GameRunner>();
            runner.Catalog = catalog;
            GameState s = GameState.NewGame(catalog.BuildDefs());
            s.GoldenCarrots = 12;
            runner.Init(s);
            runner.State.IntrosSeen.UnionWith(Intros.All);
            runner.State.IntrosTried.UnionWith(Intros.All);
            analytics = new MemoryAnalytics();
            runner.Analytics = analytics;
            runner.Store = new FakeStorefront();
            screen = root.AddComponent<GardenScreen>();
            screen.Runner = runner;
            screen.Cam = cam.GetComponent<Camera>();
            screen.Raining = () => false;
            screen.Build();
            screen.Shell.StartGame();
            screen.Refresh();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Motion.SetReduced(false);
            L10n.SetLocale("vi");
        }

        Button Find(string path)
        {
            Transform t = root.transform.Find(path);
            Assert.IsNotNull(t, "Missing UI object: " + path);
            return t.GetComponent<Button>();
        }

        RectTransform SizeLikeAScreen(int width, int height)
        {
            var frame = (RectTransform)root.transform.Find("Canvas");
            float scale = Mathf.Sqrt(width / 1080f * (height / 1920f));
            frame.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            frame.GetComponent<CanvasScaler>().enabled = false;
            frame.localScale = Vector3.one;
            frame.sizeDelta = new Vector2(width / scale, height / scale);
            Canvas.ForceUpdateCanvases();
            screen.Advance(0f);
            screen.Refresh();
            Canvas.ForceUpdateCanvases();
            return frame;
        }

        static Rect Own(RectTransform space, RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector2 a = space.InverseTransformPoint(corners[0]), b = space.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        static bool Apart(Rect a, Rect b) => a.yMax <= b.yMin + 0.01f || b.yMax <= a.yMin + 0.01f || a.xMax <= b.xMin + 0.01f || b.xMax <= a.xMin + 0.01f;

        static float Top(RectTransform rt) => rt.anchoredPosition.y + rt.sizeDelta.y / 2f;
        static float Bottom(RectTransform rt) => rt.anchoredPosition.y - rt.sizeDelta.y / 2f;
        static float Left(RectTransform rt) => rt.anchoredPosition.x - rt.sizeDelta.x / 2f;
        static float Right(RectTransform rt) => rt.anchoredPosition.x + rt.sizeDelta.x / 2f;

        [Test]
        public void The_Moon_Pass_Card_Sits_Below_The_Packs_And_Says_What_It_Gives()
        {
            screen.OpenShop();
            Find("Canvas/Shop/Card/Body/Rows/Have/BuyMore").onClick.Invoke();
            Transform card = root.transform.Find("Canvas/GoldenPacks/Card");
            Assert.IsTrue(screen.GoldenPacks.MoonPassShown);
            Assert.AreEqual(L10n.T("moonpass.title"), screen.GoldenPacks.MoonPassLabel);
            StringAssert.Contains("100 ngay + 15 mỗi ngày = 550 cà rốt vàng", screen.GoldenPacks.MoonPassSub);
            Assert.AreEqual("109.000 ₫", card.Find("MoonPass/Face/PriceChip/Price").GetComponent<Text>().text);

            var moon = (RectTransform)card.Find("MoonPass");
            var lastPack = (RectTransform)card.Find("Pack " + (Storefront.Packs.Length - 1));
            var status = (RectTransform)card.Find("Status");
            var restore = (RectTransform)card.Find("Restore");
            Assert.Less(Top(moon), Bottom(lastPack), "below the packs");
            Assert.AreEqual(-420f - (Storefront.Packs.Length - 1) * 150f, lastPack.anchoredPosition.y, "the packs keep their places");
            Assert.Less(Top(status), Bottom(moon), "the status line is below the card");
            float cardHeight = ((RectTransform)card).sizeDelta.y;
            Assert.Greater(Bottom(status), -(cardHeight - (restore.anchoredPosition.y + restore.sizeDelta.y / 2f)), "and above Restore");
            var noAds = (RectTransform)card.Find("NoAds");
            if (noAds.gameObject.activeSelf) Assert.Less(Top(moon), Bottom(noAds), "and below the no-ads pass");
            Assert.GreaterOrEqual(moon.sizeDelta.y, UiKit.MinTouch);
        }

        [Test]
        public void Buying_Pays_A_Hundred_Shows_The_Pill_And_Mails_Day_One()
        {
            screen.OpenShop();
            Find("Canvas/Shop/Card/Body/Rows/Have/BuyMore").onClick.Invoke();
            Find("Canvas/GoldenPacks/Card/MoonPass").onClick.Invoke();
            Assert.AreEqual(12 + MoonPass.GoldenNow, runner.State.GoldenCarrots);
            Assert.AreEqual(MoonPass.Days, runner.MoonPassDaysLeft);
            Assert.AreEqual(L10n.T("moonpass.paid", MoonPass.GoldenNow, MoonPass.Days), screen.GoldenPacks.Status);
            Assert.AreEqual(L10n.T("moonpass.active", MoonPass.Days), screen.GoldenPacks.MoonPassLabel);
            Assert.AreEqual(1, analytics.Count(AnalyticsEvents.PassBought));
            screen.GoldenPacks.Close();
            screen.Shop.Close();
            screen.Refresh();

            Assert.IsTrue(screen.MoonPassPill.gameObject.activeSelf);
            Assert.AreEqual("30 ngày", screen.MoonPassPillText);

            Letter day = runner.Letters[0];
            Assert.AreEqual(LetterKind.MoonPassDay, day.Kind);
            Assert.AreEqual("Vé trăng ngày 1/30", MailView.TitleOf(day));
            runner.ClaimLetter(day.Id);
            Assert.AreEqual(12 + MoonPass.GoldenNow + MoonPass.GoldenPerDay, runner.State.GoldenCarrots);
            Assert.AreEqual(1, analytics.Count(AnalyticsEvents.PassDayClaimed));
        }

        [Test]
        public void The_Pill_Stands_Beside_The_Golden_Chips_And_Clear_Of_The_Bars_Above()
        {
            SizeLikeAScreen(1080, 1920);
            Assert.IsFalse(screen.MoonPassPill.gameObject.activeSelf, "no pass, no pill");
            MoonPass.Grant(runner.State, runner.TodayNumber);
            screen.Refresh();
            RectTransform pill = screen.MoonPassPill;
            var golden = (RectTransform)root.transform.Find("Canvas/Hud/Golden");
            var jars = (RectTransform)root.transform.Find("Canvas/Hud/Jars");
            var energy = (RectTransform)root.transform.Find("Canvas/Hud/Energy");
            RectTransform hud = (RectTransform)root.transform.Find("Canvas/Hud");
            Assert.IsTrue(pill.gameObject.activeSelf);
            Assert.GreaterOrEqual(Left(pill), Right(golden), "right of the golden carrots");
            Assert.IsTrue(Apart(Own(hud, pill), Own(hud, energy)), "the pass pill stays clear of the tea-power bar");
            Assert.AreEqual(240f, golden.anchoredPosition.x, "the golden chip keeps its place");

            runner.State.MoonJars = 2;
            runner.State.GardenXp = Garden.XpForLevel(MoonJars.ShowLevel);
            screen.Refresh();
            Assert.IsTrue(jars.gameObject.activeSelf);
            Assert.GreaterOrEqual(Left(pill), Right(jars), "and right of the moon jars when they show");
            Assert.LessOrEqual(Right(pill), 1080f);
            Assert.LessOrEqual(Right(pill), 1080f + NewcomerView.PillX - NewcomerView.PillWidth / 2f, "clear of the first-week pill on the right");
            Assert.AreEqual(392f, jars.anchoredPosition.x, "the jar chip keeps its place");

            L10n.SetLocale("en");
            screen.Refresh();
            Assert.AreEqual("30 days", screen.MoonPassPillText);
        }

        [Test]
        public void With_Recipe_Leaves_Showing_The_Pill_Drops_A_Row_And_Covers_No_Chip()
        {
            MoonPass.Grant(runner.State, runner.TodayNumber);
            runner.State.RecipeLeaves = 12;
            screen.Refresh();
            RectTransform pill = screen.MoonPassPill;
            var leaves = (RectTransform)root.transform.Find("Canvas/Hud/RecipeLeaves");
            var golden = (RectTransform)root.transform.Find("Canvas/Hud/Golden");
            Assert.IsTrue(pill.gameObject.activeSelf && leaves.gameObject.activeSelf);
            Assert.Less(Top(pill), Bottom(leaves), "the pill sits under the leaf chip, not on it");
            Assert.Less(Top(pill), Bottom(golden), "and under the golden chip");
            Assert.LessOrEqual(Right(pill), 1080f + NewcomerView.PillX - NewcomerView.PillWidth / 2f, "still clear of the first-week pill");
            runner.State.RecipeLeaves = 0;
            screen.Refresh();
            Assert.IsFalse(leaves.gameObject.activeSelf);
            Assert.GreaterOrEqual(Top(pill), Bottom(golden), "back on the chip row once the leaves are gone");
        }

        [TestCase(1080, 1920)]
        [TestCase(824, 1464)]
        [TestCase(1080, 2340)]
        [TestCase(1080, 2400)]
        [TestCase(1170, 2532)]
        [TestCase(1440, 3200)]
        [TestCase(1536, 2048)]
        public void At_Player_Screens_The_Tea_Power_Bar_Keeps_Off_The_Middle_And_Clear_Of_The_Pass_Pill(int width, int height)
        {
            MoonPass.Grant(runner.State, runner.TodayNumber);
            RectTransform frame = SizeLikeAScreen(width, height);
            var energy = (RectTransform)root.transform.Find("Canvas/Hud/Energy");
            Rect bar = Own(frame, energy), pill = Own(frame, screen.MoonPassPill);
            string at = width + "x" + height + (screen.EnergyDocked ? ", docked" : ", in the row") + ", bar " + bar + ", pill " + pill;
            Assert.IsTrue(energy.gameObject.activeInHierarchy && screen.MoonPassPill.gameObject.activeInHierarchy, at);
            Assert.IsFalse(bar.Contains(frame.rect.center), "the tea power bar keeps off the middle at " + at);
            Assert.IsTrue(Apart(pill, bar), "the pass pill stays clear of the tea power bar at " + at);
        }
    }
}
