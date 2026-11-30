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
    public class GoalBadgeScreenTests
    {
        const float LeastText = 24f;

        GameObject root;
        GameRunner runner;
        GardenScreen screen;
        MemoryAnalytics log;
        readonly long today = GiftCodes.Day(2026, 11, 24);

        GameState S => runner.State;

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
            runner.State.HintSeen = true;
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
            PlayerPrefs.DeleteKey("text.large");
            Motion.SetReduced(false);
            L10n.SetLocale("vi");
        }

        void Step(float seconds)
        {
            for (float t = 0f; t < seconds; t += 1f / 30f) screen.Advance(1f / 30f);
        }

        RectTransform Frame => (RectTransform)root.transform.Find("Canvas");

        Rect InCanvas(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            Vector3 a = Frame.InverseTransformPoint(c[0]), b = Frame.InverseTransformPoint(c[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        void StationGoal(int index)
        {
            S.TutorialStep = Tutorial.Steps;
            S.Newcomer.Closed = true;
            for (int i = 0; i < index; i++) S.Levels[i] = Mathf.Max(S.Levels[i], 5);
            S.Coins = Economy.CostOfNext(runner.Defs[index], 0, 1) * 2d;
            screen.Refresh();
            Assert.AreEqual(GoalKind.Station, screen.ShownGoal.Kind);
            Assert.AreEqual(index, screen.ShownGoal.Index);
        }

        void LandGoal()
        {
            S.TutorialStep = Tutorial.Steps;
            S.Newcomer.Closed = true;
            for (int i = 0; i < S.Plots; i++) S.Levels[i] = Mathf.Max(S.Levels[i], 5);
            S.Coins = BigNum.Zero;
            screen.Refresh();
            Assert.AreEqual(GoalKind.Segment, screen.ShownGoal.Kind);
        }

        float ViewDistanceTo(Vector2 spot) => Vector2.Distance(new Vector2((float)S.ViewX, (float)S.ViewY), spot);

        [Test]
        public void The_Badge_Waits_For_The_Guidance_Then_Shows_A_First_Week_Task_Under_The_Week_Pill()
        {
            Assert.IsFalse(screen.GoalBadge.Shown, "the guidance plate is the goal while it runs");
            Assert.AreEqual(0, log.Count(AnalyticsEvents.GoalShown));

            S.TutorialStep = Tutorial.Steps;
            screen.Refresh();
            Assert.IsTrue(screen.GoalBadge.Shown);
            Goal g = screen.ShownGoal;
            Assert.AreEqual(GoalKind.Newcomer, g.Kind);
            Assert.AreEqual(L10n.T(g.Key, g.Mark), screen.GoalBadge.Label.text);
            Assert.AreEqual((float)g.Share, screen.GoalBadge.Fill.anchorMax.x, 1e-4f, "the bar shows the progress");
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalShown));
            Assert.AreEqual(g.Id, log.Last(AnalyticsEvents.GoalShown)["id"].Text);

            Assert.IsTrue(screen.FirstWeek.PillShown);
            Canvas.ForceUpdateCanvases();
            Assert.LessOrEqual(InCanvas(screen.GoalBadge.Root).yMax, InCanvas(screen.FirstWeek.Pill).yMin, "it hangs under the first week's pill");
            Assert.AreEqual(screen.FirstWeek.Pill.anchoredPosition.x, screen.GoalBadge.Root.anchoredPosition.x, 0.01f, "in the same column");
        }

        [TestCase("vi", false)]
        [TestCase("en", false)]
        [TestCase("vi", true)]
        [TestCase("en", true)]
        public void The_Badge_Covers_No_Hud_Words_Or_Event_Chips_And_Every_Goal_Reads_At_24_Or_More(string code, bool large)
        {
            L10n.SetLocale(code);
            UiKit.SetLargeText(large);
            S.TutorialStep = Tutorial.Steps;
            S.Order = new Order { Id = 1, Guest = RabbitKinds.All[0].Id, Left = 40, RewardSeconds = Orders.RewardSeconds };
            S.Order.Lines.Add(new OrderLine { Station = 0, Count = 1 });
            S.GoldenCarrots = 5;
            S.MoonJars = 2;
            screen.RebuildUi();
            if (screen.Shell.State != ShellState.Playing) screen.Shell.Resume();
            screen.Refresh();
            Assert.IsTrue(screen.GoalBadge.Shown);
            Assert.IsTrue(screen.FirstWeek.PillShown, "first event chip");
            Assert.IsTrue(root.transform.Find("Canvas/Hud/Order").gameObject.activeSelf, "second event chip");
            Canvas.ForceUpdateCanvases();

            Rect badge = InCanvas(screen.GoalBadge.Root);
            var covered = new List<string>();
            foreach (Transform child in root.transform.Find("Canvas/Hud"))
            {
                if (!child.gameObject.activeInHierarchy || child == screen.GoalBadge.Root) continue;
                if (child.GetComponentInChildren<Graphic>() == null) continue;
                Rect other = InCanvas((RectTransform)child);
                if (other.width <= 1f || other.height <= 1f) continue;
                if (badge.Overlaps(other)) covered.Add(child.name + " " + other);
            }
            Assert.IsEmpty(covered, "the badge " + badge + " covers " + string.Join(", ", covered));

            var unread = new List<string>();
            foreach (Goal g in EveryGoal())
            {
                string text = screen.GoalText(g, runner.Defs);
                Assert.IsFalse(text.StartsWith("goal.") || text.StartsWith("newcomer.task."), g.Id + " has no words: " + text);
                screen.GoalBadge.SetText(text);
                string why = Unread(screen.GoalBadge.Label);
                if (why != null) unread.Add(g.Id + ": " + why);
            }
            Assert.IsEmpty(unread, string.Join("\n", unread));
        }

        IEnumerable<Goal> EveryGoal()
        {
            for (int i = 0; i < Newcomer.All.Count; i++)
                yield return new Goal(GoalKind.Newcomer, i, (int)Newcomer.All[i].Target, 0d, Newcomer.All[i].Target);
            yield return new Goal(GoalKind.Newcomer, 0, (int)Newcomer.FallbackLevels, 0d, Newcomer.FallbackLevels, fallback: true);
            for (int i = 0; i < runner.Defs.Count; i++)
            {
                yield return new Goal(GoalKind.Station, i, i + 1, 0d, 1d);
                yield return new Goal(GoalKind.StationRank, i, 300, 120d, 300d);
            }
            foreach (ExpandNeed need in new[] { ExpandNeed.Level, ExpandNeed.Rabbits, ExpandNeed.Kinds, ExpandNeed.Days, ExpandNeed.Carrots, ExpandNeed.Nothing })
                yield return new Goal(GoalKind.Segment, 3, 20, 0d, 1d, need);
            for (int i = 0; i < AlbumSets.All.Count; i++)
            {
                yield return new Goal(GoalKind.AlbumSet, i, 1, 1d, 2d);
                yield return new Goal(GoalKind.AlbumSet, i, 2, 1d, 3d);
            }
            for (int i = 0; i < runner.QuestDefs.Count; i++)
                if (runner.QuestDefs[i].Daily) yield return new Goal(GoalKind.Daily, i, 1, 0d, 1d);
            yield return new Goal(GoalKind.GardenLevel, 0, 99, 0d, 1d);
            yield return new Goal(GoalKind.Rest, 0, 0, 1d, 1d);
        }

        static string Unread(Text text)
        {
            Vector2 size = text.rectTransform.rect.size;
            var gen = new TextGenerator();
            TextGenerationSettings settings = text.GetGenerationSettings(size);
            gen.Populate(text.text, settings);
            float ppu = text.pixelsPerUnit;
            settings.fontSize = gen.fontSizeUsedForBestFit;
            settings.resizeTextForBestFit = false;
            settings.verticalOverflow = VerticalWrapMode.Overflow;
            float h = gen.GetPreferredHeight(text.text, settings) / ppu, shown = settings.fontSize / ppu;
            if (shown + 0.01f < LeastText) return "\"" + text.text + "\" at " + shown;
            if (h > size.y + 1f) return "\"" + text.text + "\" is " + Mathf.RoundToInt(h) + " tall in " + Mathf.RoundToInt(size.y);
            return null;
        }

        [Test]
        public void Tapping_A_Next_Station_Goal_Glides_To_That_Station_And_Lights_It()
        {
            StationGoal(2);
            screen.LookAt(GardenScreen.PondSpot);
            Step(0.4f);
            float before = ViewDistanceTo(screen.StationSpot(2));
            root.transform.Find("Canvas/Hud/Goal").GetComponent<Button>().onClick.Invoke();
            Step(1.5f);
            Assert.Less(ViewDistanceTo(screen.StationSpot(2)), before, "the view went to the station");
            Assert.IsNotNull(screen.IntroGlow, "the station is lit the way a Try now card lights its place");
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalTapped));
            Assert.AreEqual("station-2", log.Last(AnalyticsEvents.GoalTapped)["id"].Text);
        }

        [Test]
        public void Tapping_A_Land_Goal_Glides_To_The_Expansion_Sign()
        {
            LandGoal();
            Vector2 sign = screen.LandGoalSpot;
            Assert.AreEqual(screen.StationSpot(S.Plots), sign, "the first plot past the land: the sign that says what is missing");
            screen.LookAt(GardenScreen.PondSpot);
            Step(0.4f);
            float before = ViewDistanceTo(sign);
            root.transform.Find("Canvas/Hud/Goal").GetComponent<Button>().onClick.Invoke();
            Step(1.5f);
            Assert.Less(ViewDistanceTo(sign), before, "the view went to the sign");
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalTapped));
            StringAssert.StartsWith("segment-", log.Last(AnalyticsEvents.GoalTapped)["id"].Text);
        }

        [Test]
        public void A_Reached_Goal_Fills_Its_Bar_Holds_For_One_And_A_Half_Seconds_Then_Gives_Way()
        {
            StationGoal(2);
            Goal first = screen.ShownGoal;
            string words = screen.GoalBadge.Label.text;
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalShown));

            S.Levels[2] = 1;
            screen.Refresh();
            Assert.IsTrue(screen.ShownGoal.SameAs(first), "the reached goal stays while it is celebrated");
            Assert.AreEqual(words, screen.GoalBadge.Label.text);
            Assert.AreEqual(1f, screen.GoalBadge.Fill.anchorMax.x, 1e-4f, "a full bar");
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalDone));
            Assert.AreEqual("station-2", log.Last(AnalyticsEvents.GoalDone)["id"].Text);
            Assert.AreEqual(1d, log.Last(AnalyticsEvents.GoalDone)["share"].Real, 1e-9, "done reports a full share");

            Step(1.2f);
            Assert.IsTrue(screen.ShownGoal.SameAs(first), "still there at 1.2 seconds");
            Step(0.5f);
            Assert.IsFalse(screen.ShownGoal.SameAs(first), "a new goal after 1.5 seconds");
            Assert.AreNotEqual(words, screen.GoalBadge.Label.text);
            Assert.AreEqual(2, log.Count(AnalyticsEvents.GoalShown));
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalDone), "celebrated once");
        }

        [Test]
        public void A_Sheet_Or_The_Far_Zoom_Hides_The_Badge()
        {
            StationGoal(2);
            Assert.IsTrue(screen.GoalBadge.Shown);
            screen.OpenSheet(0);
            screen.Refresh();
            Assert.IsFalse(screen.GoalBadge.Shown, "zone B hides under a sheet");
            screen.CloseSheet();
            screen.Refresh();
            Assert.IsTrue(screen.GoalBadge.Shown);
            screen.SetZoom(GardenScreen.ZoomLevel.Far, false);
            screen.Refresh();
            Assert.IsFalse(screen.GoalBadge.Shown, "zone B hides from far away");
            Assert.AreEqual(1, log.Count(AnalyticsEvents.GoalShown), "the same goal coming back is not shown again");
        }
    }
}
