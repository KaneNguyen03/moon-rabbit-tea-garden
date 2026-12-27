using System.Collections.Generic;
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
    public class NextGoalScreenTests
    {
        const float ScreenW = 1080f, ScreenH = 1920f;

        GameObject root;
        GameRunner runner;
        GardenScreen screen;
        MemoryAnalytics log;
        readonly long today = GiftCodes.Day(2026, 11, 24);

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
            runner.DayClock = () => today;
            log = new MemoryAnalytics();
            runner.Analytics = log;
            GameState s = GameState.NewGame(catalog.BuildDefs());
            Rabbits.GiftFirst(s, "Bông");
            runner.Init(s);
            runner.State.IntrosSeen.UnionWith(Intros.All);
            runner.State.IntrosTried.UnionWith(Intros.All);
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
            UiKit.SetLargeText(false);
            Prefs.DeleteKey("text.large");
            Motion.SetReduced(false);
            L10n.SetLocale("vi");
        }

        Button Chip()
        {
            Transform t = root.transform.Find("Canvas/Hud/NextGoal");
            Assert.IsNotNull(t, "Missing UI object: Canvas/Hud/NextGoal");
            return t.GetComponent<Button>();
        }

        static Rect WorldRect(RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        static Rect InHud(RectTransform rt) =>
            new Rect(new Vector2(rt.anchorMin.x * ScreenW - ScreenW, rt.anchorMin.y * ScreenH - ScreenH) + rt.anchoredPosition - Vector2.Scale(rt.sizeDelta, rt.pivot), rt.sizeDelta);

        void TutorialDone()
        {
            runner.State.TutorialStep = Tutorial.Steps;
            runner.State.HintSeen = true;
        }

        void AssertClearOfHudText(RectTransform chip)
        {
            Rect mine = WorldRect(chip);
            Transform hud = root.transform.Find("Canvas/Hud");
            var texts = new List<Text>(hud.GetComponentsInChildren<Text>(false));
            foreach (Text t in texts)
            {
                if (t.transform.IsChildOf(chip) || string.IsNullOrEmpty(t.text)) continue;
                Assert.IsFalse(mine.Overlaps(WorldRect(t.rectTransform)), "the goal chip covers " + t.name + " under " + t.transform.parent.name);
            }
        }

        void AssertGoalTextWhole()
        {
            Canvas.ForceUpdateCanvases();
            Text text = screen.GoalText;
            TextGenerator gen = text.cachedTextGenerator;
            Assert.GreaterOrEqual(gen.fontSizeUsedForBestFit, Mathf.FloorToInt(UiKit.TextFloor * text.pixelsPerUnit), "goal text at or above the floor: " + text.text);
            Assert.GreaterOrEqual(gen.characterCountVisible, text.text.TrimEnd().Length, "no goal text cut: " + text.text);
            Assert.LessOrEqual(gen.lineCount, 2, "two lines at most: " + text.text);
        }

        RectTransform SizeLikeAPhone() => SizeLikeAPhone(ScreenW, ScreenH);

        RectTransform SizeLikeAPhone(float width, float height)
        {
            var canvas = (RectTransform)root.transform.Find("Canvas");
            canvas.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            canvas.GetComponent<CanvasScaler>().enabled = false;
            canvas.localScale = Vector3.one;
            canvas.sizeDelta = new Vector2(width, height);
            Canvas.ForceUpdateCanvases();
            screen.Advance(0f);
            screen.Refresh();
            Canvas.ForceUpdateCanvases();
            return canvas;
        }

        Vector2 OnScreen(int station)
        {
            RectTransform street = root.GetComponentInChildren<ScrollRect>(true).content;
            return screen.StationSpot(station) * screen.ZoomScale + street.anchoredPosition;
        }

        [Test]
        public void The_Chip_Waits_While_The_Tutorial_Lights_Its_Target_And_Then_Reads_At_32_With_A_126_Touch()
        {
            Button chip = Chip();
            screen.Advance(0.1f);
            Assert.IsTrue(root.transform.Find("Canvas/Tutorial").gameObject.activeSelf, "a new garden starts in the tutorial");
            Assert.IsFalse(chip.gameObject.activeSelf, "the tutorial's own plate shows the step; the chip covers neither it nor the lit target");
            Assert.AreEqual(0, log.Count(AnalyticsEvents.GoalShown));
            for (int step = 0; step < Tutorial.Steps; step++)
            {
                runner.State.TutorialStep = step;
                screen.Refresh();
                screen.Advance(0.2f);
                Assert.IsFalse(chip.gameObject.activeSelf, "hidden at tutorial step " + step);
            }

            TutorialDone();
            screen.Refresh();
            Assert.IsTrue(chip.gameObject.activeSelf);
            Assert.AreEqual(GoalKind.Newcomer, screen.GoalShown.Kind);
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalShown));
            AssertGoalTextWhole();
            Assert.GreaterOrEqual(screen.GoalCount.fontSize, UiKit.TextFloor);
            var rt = (RectTransform)chip.transform;
            Assert.AreEqual(new Vector2(1f, 1f), rt.anchorMin, "zone B hangs from the top right");
            Assert.AreEqual(NewcomerView.PillX, rt.anchoredPosition.x, 0.01f, "in the pill column");
            Rect hit = WorldRect(rt);
            Transform extra = rt.Find("Hit");
            if (extra != null) hit = Rect.MinMaxRect(Mathf.Min(hit.xMin, WorldRect((RectTransform)extra).xMin), Mathf.Min(hit.yMin, WorldRect((RectTransform)extra).yMin), Mathf.Max(hit.xMax, WorldRect((RectTransform)extra).xMax), Mathf.Max(hit.yMax, WorldRect((RectTransform)extra).yMax));
            float perUnit = WorldRect((RectTransform)root.transform.Find("Canvas")).height / ((RectTransform)root.transform.Find("Canvas")).rect.height;
            Assert.GreaterOrEqual(hit.height / perUnit + 0.5f, UiKit.MinTouch, "one touch high");
        }

        [Test]
        public void The_Chip_Stands_Under_The_Two_Event_Chips_And_Covers_No_HUD_Text_Nor_The_Shop()
        {
            TutorialDone();
            Assert.IsNotNull(runner.PlaceOrder());
            screen.Refresh();
            var order = (RectTransform)root.transform.Find("Canvas/Hud/Order");
            var newcomer = (RectTransform)root.transform.Find("Canvas/Hud/Newcomer");
            Assert.IsTrue(order.gameObject.activeSelf);
            Assert.IsTrue(newcomer.gameObject.activeSelf);
            var chip = (RectTransform)Chip().transform;
            Assert.AreEqual(2, screen.GoalSlot, "two event pills above, the chip in the third slot");
            Rect goal = InHud(chip);
            Assert.Less(goal.yMax, InHud(order).yMin, "under the guest pill");
            Assert.Less(goal.yMax, InHud(newcomer).yMin, "under the first-week pill");
            AssertClearOfHudText(chip);

            for (int f = 0; f < 120; f++) screen.Advance(1f / 30f);
            SizeLikeAPhone();
            Assert.AreEqual(2, screen.GoalSlot, "still the third slot on a 1080 by 1920 canvas");
            var shop = (RectTransform)root.transform.Find("Canvas/Garden/Content/Shop");
            Assert.IsNotNull(shop);
            Assert.IsFalse(WorldRect(chip).Overlaps(WorldRect(shop)), "the opening view's shop stall stays in view");

            UiKit.SetLargeText(true);
            L10n.SetLocale("en");
            screen.Refresh();
            AssertGoalTextWhole();
            AssertClearOfHudText(chip);
        }

        [TestCase(1080f, 1920f)]
        [TestCase(966f, 2147f)]
        [TestCase(978f, 2120f)]
        public void The_Chip_Steps_Down_Past_A_Guest_Waiting_At_The_Counter_With_Its_Order(float width, float height)
        {
            TutorialDone();
            Assert.IsNotNull(runner.PlaceOrder());
            SizeLikeAPhone(width, height);
            for (int f = 0; f < 120; f++) screen.Advance(1f / 30f);
            screen.Refresh();
            Canvas.ForceUpdateCanvases();
            Assert.IsTrue(screen.GuestAtCounter, "the guest has walked to the counter");
            var chip = (RectTransform)Chip().transform;
            Assert.IsTrue(chip.gameObject.activeSelf, "the chip finds a free slot under the guest at " + width + "x" + height);
            var guest = (RectTransform)root.transform.Find("Canvas/Garden/Content/Guest");
            Assert.IsNotNull(guest);
            Rect mine = WorldRect(chip);
            Assert.IsFalse(mine.Overlaps(WorldRect(guest)), "the chip covers the waiting guest at " + width + "x" + height);
            Transform bubble = guest.Find("Bubble");
            if (bubble != null && bubble.gameObject.activeInHierarchy)
                Assert.IsFalse(mine.Overlaps(WorldRect((RectTransform)bubble)), "the chip covers the guest's order bubble at " + width + "x" + height);
        }

        [Test]
        public void A_Finished_First_Week_Task_Asks_To_Be_Claimed_And_The_Tap_Opens_Its_Day()
        {
            GameState s = runner.State;
            TutorialDone();
            s.Levels[0] = 25;
            screen.Refresh();
            Assert.AreEqual(GoalKind.Newcomer, screen.GoalShown.Kind);
            Assert.AreEqual(0, screen.GoalShown.Index);
            Assert.IsTrue(screen.GoalClaimable);
            Assert.AreEqual("Việc Tuần đầu đã\u00A0xong", screen.GoalText.text, "the last word stays with the one before");
            Assert.AreEqual("Nhận!", screen.GoalCount.text);
            Assert.AreEqual(Palette.Lantern, screen.GoalFill.GetComponent<Image>().color);
            AssertGoalTextWhole();

            L10n.SetLocale("en");
            screen.Refresh();
            Assert.AreEqual("First-week task\u00A0done", screen.GoalText.text);
            Assert.AreEqual("Claim!", screen.GoalCount.text);
            L10n.SetLocale("vi");
            screen.Refresh();

            Chip().onClick.Invoke();
            Assert.IsTrue(screen.FirstWeek.IsOpen, "the tap opens the first week");
            Assert.AreEqual(Newcomer.All[0].Day, screen.FirstWeek.Day, "at the day of the task to claim");
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalTapped));
            screen.FirstWeek.Close();

            s.Newcomer.Claimed |= Newcomer.All[0].Bit;
            screen.Refresh();
            Assert.IsFalse(screen.GoalClaimable);
            Assert.AreEqual("Xong!", screen.GoalCount.text, "claiming it finishes the goal");
        }

        [Test]
        public void A_Rank_Goal_Keeps_Its_Number_On_The_Line_Of_The_Word_Before()
        {
            GameState s = runner.State;
            TutorialDone();
            s.Newcomer.Closed = true;
            s.Plots = runner.Defs.Count;
            s.Grid.Segments = Expansion.LastSegments(runner.Defs);
            for (int i = 0; i < runner.Defs.Count; i++) s.Levels[i] = 24;
            foreach (RabbitKind k in RabbitKinds.All) Rabbits.See(s, k.Id);
            screen.Refresh();
            Assert.AreEqual(GoalKind.StationRank, screen.GoalShown.Kind);
            StringAssert.EndsWith("\u00A025", screen.GoalText.text, "the rank number stays with its word");
            AssertGoalTextWhole();
        }

        [Test]
        public void Tapping_A_Station_Goal_Flies_To_That_Station_And_A_Land_Goal_To_The_Land_Sign()
        {
            GameState s = runner.State;
            TutorialDone();
            s.Newcomer.Closed = true;
            s.GardenXp = Garden.XpForLevel(3);
            s.Levels[0] = 5;
            s.Coins = Economy.CostOfNext(runner.Defs[1], 0, 1);
            screen.Refresh();
            Assert.AreEqual(GoalKind.Station, screen.GoalShown.Kind);
            Assert.AreEqual(1, screen.GoalShown.Index);
            string name = L10n.Station(runner.Defs[1].Id).Replace(' ', '\u00A0');
            StringAssert.EndsWith(" " + name, screen.GoalText.text, "a station line still breaks before the name, never inside it");
            screen.LookAt(screen.StationSpot(0) + new Vector2(0f, 2400f));
            screen.Advance(1f / 30f);
            Chip().onClick.Invoke();
            screen.Advance(1f / 30f);
            Vector2 at = OnScreen(1);
            Assert.That(at.x, Is.InRange(0f, ScreenW), "the station is in view");
            Assert.That(at.y, Is.InRange(200f, ScreenH - 160f));
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalTapped));

            s.Levels[1] = 5;
            s.Coins = BigNum.Zero;
            for (int i = 0; i < s.Plots; i++) s.Levels[i] = 5;
            screen.Refresh();
            Assert.IsTrue(screen.GoalShown.Kind == GoalKind.Station && screen.GoalShown.Index == 1, "the station just opened holds its done mark first");
            for (int i = 0; i < 17; i++) screen.Advance(0.1f);
            Assert.AreEqual(GoalKind.Segment, screen.GoalShown.Kind);
            screen.LookAt(screen.StationSpot(0) + new Vector2(0f, -2400f));
            screen.Advance(1f / 30f);
            Chip().onClick.Invoke();
            screen.Advance(1f / 30f);
            at = OnScreen(s.Plots);
            Assert.That(at.x, Is.InRange(0f, ScreenW), "the land sign is in view");
            Assert.That(at.y, Is.InRange(200f, ScreenH - 160f));
            Assert.AreEqual(2, log.Count(AnalyticsEvents.GoalTapped));
        }

        [Test]
        public void A_Reached_Goal_Holds_With_A_Full_Bar_For_One_And_A_Half_Seconds_Then_Moves_On()
        {
            GameState s = runner.State;
            TutorialDone();
            s.Newcomer.Closed = true;
            s.GardenXp = Garden.XpForLevel(3);
            s.Levels[0] = 5;
            s.Coins = Economy.CostOfNext(runner.Defs[1], 0, 1);
            screen.Refresh();
            Assert.AreEqual(GoalKind.Station, screen.GoalShown.Kind);
            Assert.AreEqual(1, screen.GoalShown.Index);
            s.Levels[1] = 1;
            s.Coins = BigNum.Zero;
            screen.Refresh();
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalDone));
            Assert.AreEqual("Xong!", screen.GoalCount.text);
            string opened = screen.GoalText.text;
            Assert.IsFalse(opened.StartsWith("Xong"), "the goal line stays whole; the mark sits in the count slot");
            Assert.AreEqual(1f, screen.GoalFill.anchorMax.x, 0.001f);
            Assert.AreEqual(1, screen.GoalShown.Index, "still the station just opened");

            for (int i = 0; i < 12; i++) screen.Advance(0.1f);
            Assert.AreEqual(GoalKind.Station, screen.GoalShown.Kind, "1.2 s in, still celebrating");
            for (int i = 0; i < 5; i++) screen.Advance(0.1f);
            Assert.IsFalse(screen.GoalShown.Kind == GoalKind.Station && screen.GoalShown.Index == 1, "1.7 s in, the next goal");
            Assert.AreNotEqual("Xong!", screen.GoalCount.text);
            Assert.AreNotEqual(opened, screen.GoalText.text);
            Assert.AreEqual(2, log.Count(AnalyticsEvents.GoalShown));
            Assert.AreEqual(0, log.Count(AnalyticsEvents.GoalTapped), "the chip gives no reward and logs no tap by itself");
        }

        [Test]
        public void An_Open_Wish_Goal_Opens_The_Rabbit_At_Its_Wish()
        {
            GameState s = runner.State;
            TutorialDone();
            s.Newcomer.Closed = true;
            s.Plots = runner.Defs.Count;
            s.Grid.Segments = Expansion.LastSegments(runner.Defs);
            for (int i = 0; i < runner.Defs.Count; i++) s.Levels[i] = 300;
            foreach (RabbitKind k in RabbitKinds.All) Rabbits.See(s, k.Id);
            foreach (QuestDef q in runner.QuestDefs) if (q.Daily) s.Claimed.Add(q.Id);
            Wishes.RecordOf(s).Open.Add(new Wish { Rabbit = s.Rabbits[0].Id, Kind = WishKind.Pets, Count = 1, Day = today });
            screen.Refresh();
            Assert.AreEqual(GoalKind.Wish, screen.GoalShown.Kind);
            Assert.AreEqual("Bông đang có một điều\u00A0ước", screen.GoalText.text);
            Assert.AreEqual("1/3", screen.GoalCount.text);
            Chip().onClick.Invoke();
            Assert.IsTrue(screen.Detail.IsOpen);
        }
    }
}
