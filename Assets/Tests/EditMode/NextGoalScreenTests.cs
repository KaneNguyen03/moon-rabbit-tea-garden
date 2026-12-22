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

        Vector2 OnScreen(int station)
        {
            RectTransform street = root.GetComponentInChildren<ScrollRect>(true).content;
            return screen.StationSpot(station) * screen.ZoomScale + street.anchoredPosition;
        }

        [Test]
        public void The_Chip_Shows_The_Guidance_Step_In_Zone_B_With_Text_Of_24_Or_More()
        {
            Button chip = Chip();
            Assert.IsTrue(chip.gameObject.activeSelf, "a new garden already has a goal");
            Assert.AreEqual(GoalKind.Tutorial, screen.GoalShown.Kind);
            Assert.AreEqual("Hướng dẫn · bước 1/6", screen.GoalText.text);
            Assert.GreaterOrEqual(screen.GoalText.fontSize, 24);
            Assert.GreaterOrEqual(screen.GoalCount.fontSize, 24);
            var rt = (RectTransform)chip.transform;
            Assert.AreEqual(new Vector2(1f, 1f), rt.anchorMin, "zone B hangs from the top right");
            Rect box = InHud(rt);
            Assert.LessOrEqual(box.yMax, -146f + 0.01f, "under zone A");
            Assert.LessOrEqual(box.xMax, 0f, "inside the screen on the right");
            Assert.GreaterOrEqual(box.height, UiKit.MinTouch, "one touch high");
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalShown));
            Assert.AreEqual(0f, screen.GoalFill.anchorMax.x, 0.001f, "step 1 of 6 not yet done");
        }

        [Test]
        public void The_Chip_Stands_Under_The_Two_Event_Chips_And_Covers_No_HUD_Text()
        {
            TutorialDone();
            Assert.IsNotNull(runner.PlaceOrder());
            screen.Refresh();
            var order = (RectTransform)root.transform.Find("Canvas/Hud/Order");
            var newcomer = (RectTransform)root.transform.Find("Canvas/Hud/Newcomer");
            Assert.IsTrue(order.gameObject.activeSelf);
            Assert.IsTrue(newcomer.gameObject.activeSelf);
            var chip = (RectTransform)Chip().transform;
            Rect goal = InHud(chip);
            Assert.Less(goal.yMax, InHud(order).yMin, "under the guest pill");
            Assert.Less(goal.yMax, InHud(newcomer).yMin, "under the first-week pill");
            AssertClearOfHudText(chip);

            UiKit.SetLargeText(true);
            L10n.SetLocale("en");
            screen.Refresh();
            Assert.GreaterOrEqual(screen.GoalText.fontSize, 24);
            Assert.LessOrEqual(chip.sizeDelta.x, GardenScreen.GoalChipMaxWidth);
            AssertClearOfHudText(chip);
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
            screen.LookAt(screen.StationSpot(0) + new Vector2(0f, 2400f));
            screen.Advance(1f / 30f);
            Chip().onClick.Invoke();
            screen.Advance(1f / 30f);
            Vector2 at = OnScreen(1);
            Assert.That(at.x, Is.InRange(0f, ScreenW), "the station is in view");
            Assert.That(at.y, Is.InRange(200f, ScreenH - 160f));
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalTapped));

            s.Coins = BigNum.Zero;
            for (int i = 0; i < s.Plots; i++) s.Levels[i] = 5;
            screen.Refresh();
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
            Assert.AreEqual(0, screen.GoalShown.Index);
            runner.State.TutorialStep = 1;
            screen.Refresh();
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalDone));
            StringAssert.StartsWith("Xong: ", screen.GoalText.text);
            Assert.AreEqual(1f, screen.GoalFill.anchorMax.x, 0.001f);
            Assert.AreEqual(0, screen.GoalShown.Index, "still the step just done");

            for (int i = 0; i < 12; i++) screen.Advance(0.1f);
            Assert.AreEqual(0, screen.GoalShown.Index, "1.2 s in, still celebrating");
            for (int i = 0; i < 5; i++) screen.Advance(0.1f);
            Assert.AreEqual(1, screen.GoalShown.Index);
            Assert.AreEqual("Hướng dẫn · bước 2/6", screen.GoalText.text);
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
            Assert.AreEqual("Bông đang có một điều ước", screen.GoalText.text);
            Assert.AreEqual("1/3", screen.GoalCount.text);
            Chip().onClick.Invoke();
            Assert.IsTrue(screen.Detail.IsOpen);
        }
    }
}
