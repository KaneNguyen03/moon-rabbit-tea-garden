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
    public class WishScreenTests
    {
        GameObject root;
        GameRunner runner;
        GardenScreen screen;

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
            runner.Init(GameState.NewGame(catalog.BuildDefs()));
            runner.State.IntrosSeen.UnionWith(Intros.All);
            runner.State.IntrosTried.UnionWith(Intros.All);
            screen = root.AddComponent<GardenScreen>();
            screen.Runner = runner;
            screen.Cam = cam.GetComponent<Camera>();
            screen.Raining = () => false;
            screen.Build();
            screen.Refresh();
            screen.Shell.SkipTitle();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Motion.SetReduced(false);
            L10n.SetLocale("vi");
        }

        List<Rabbit> FillStations(int open)
        {
            GameState s = runner.State;
            s.GardenXp = Garden.XpForLevel(20);
            s.Plots = Mathf.Max(s.Plots, open);
            var placed = new List<Rabbit>();
            for (int i = 0; i < open && i < s.Levels.Length; i++)
            {
                s.Levels[i] = Mathf.Max(s.Levels[i], 10 + 5 * i);
                Rabbit r = Rabbits.Arrive(s, 0, "Bé " + i, 0d);
                r.Affection = Rabbits.PointsFor(3);
                Assert.IsTrue(Rabbits.Assign(s, r.Id, i));
                placed.Add(r);
            }
            screen.Refresh();
            return placed;
        }

        void Wish(Rabbit r)
        {
            WishRecord rec = Wishes.RecordOf(runner.State);
            rec.Day = runner.TodayNumber;
            rec.Today = Wishes.PerDay;
            rec.Open.Add(new Wish { Rabbit = r.Id, Kind = WishKind.MiniGame, Day = runner.TodayNumber });
        }

        [Test]
        public void A_Star_Bubble_Over_A_Wishing_Rabbit_Never_Covers_A_Station_Level_Plate()
        {
            List<Rabbit> placed = FillStations(6);
            int checkedBubbles = 0;
            var blocked = new List<Rect>();
            for (int i = 0; i < placed.Count; i++)
            {
                Wishes.RecordOf(runner.State).Open.Clear();
                Wish(placed[i]);
                Wish(placed[(i + 1) % placed.Count]);
                screen.Advance(0.1f);
                blocked.Clear();
                screen.BlockedByFronts(blocked);
                Assert.Greater(blocked.Count, 0, "the stations' level plates were found");
                for (int b = 0; b < screen.WishBubbles.Count; b++)
                {
                    RectTransform bubble = screen.WishBubbles[b];
                    if (!bubble.gameObject.activeSelf) continue;
                    Rect at = screen.RectOnStreet(bubble);
                    foreach (Rect plate in blocked)
                        Assert.IsFalse(plate.Overlaps(at), "the star over " + Rabbits.Find(runner.State, screen.WishBubbleRabbit(b)).Name + " covers a station's plate at " + plate);
                    checkedBubbles++;
                }
                Rect first = screen.WishBubbles[0].gameObject.activeSelf ? screen.RectOnStreet(screen.WishBubbles[0]) : default;
                Rect second = screen.WishBubbles[1].gameObject.activeSelf ? screen.RectOnStreet(screen.WishBubbles[1]) : default;
                if (first.width > 0 && second.width > 0) Assert.IsFalse(first.Overlaps(second), "the two stars do not sit on each other");
            }
            Assert.GreaterOrEqual(checkedBubbles, placed.Count, "every station's rabbit had its star shown");
        }

        [Test]
        public void The_Star_Waits_Over_Its_Rabbit_And_A_Touch_Opens_Its_Card_At_The_Wish()
        {
            List<Rabbit> placed = FillStations(2);
            Rabbit r = placed[0];
            Assert.IsFalse(screen.WishBubbles[0].gameObject.activeSelf, "no wish, no star");
            Wish(r);
            screen.Advance(0.1f);
            RectTransform bubble = screen.WishBubbles[0];
            Assert.IsTrue(bubble.gameObject.activeSelf, "a wish puts a star over its rabbit");
            Assert.AreEqual(r.Id, screen.WishBubbleRabbit(0));
            StringAssert.Contains(r.Name, screen.WishNote.text, "the quests tab lists the wish");
            Assert.IsTrue(screen.WishNote.gameObject.activeSelf);

            bubble.GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(screen.Detail.IsOpen, "the touch opens the rabbit's card");
            Assert.AreEqual(r.Id, screen.Detail.RabbitId);
            Assert.IsNotNull(screen.Detail.WishRow, "with the wish on it");
            StringAssert.Contains(L10n.T("wish.ask.MiniGame"), screen.Detail.WishRow.Find("Text").GetComponent<Text>().text);
            Assert.IsNotNull(screen.Detail.Rows);
            Assert.AreEqual(1f, screen.Detail.Rows.verticalNormalizedPosition, 1e-3f, "scrolled to the top, where the wish row is");
            Assert.AreEqual(0, screen.Detail.WishRow.GetSiblingIndex(), "the wish is the first row of the list");

            screen.Detail.Close();
            WishGrant grant = Wishes.NoteMiniGame(runner.Defs, runner.State)[0];
            Assert.AreEqual(r.Id, grant.Wish.Rabbit);
            screen.Advance(0.1f);
            Assert.IsFalse(bubble.gameObject.activeSelf, "granted: the star goes");
            Assert.IsFalse(screen.WishNote.gameObject.activeSelf, "and so does its line in the quests tab");
        }

        [Test]
        public void A_Granted_Wish_Says_Thanks_Gives_Its_Bond_Points_And_Logs_It()
        {
            List<Rabbit> placed = FillStations(1);
            Rabbit r = placed[0];
            var mem = new MemoryAnalytics();
            runner.Analytics = mem;
            Wish(r);
            int before = r.Affection;
            var grants = new List<WishGrant>();
            runner.WishGranted += grants.Add;
            runner.FinishPounding(new PoundingRun());
            Assert.AreEqual(1, grants.Count, "a round of mochi pounding is the small game it wished to see");
            Assert.AreEqual(before + Wishes.BondPoints, r.Affection);
            Assert.AreEqual(1, mem.Count(AnalyticsEvents.WishDone));
            Assert.AreEqual("minigame", mem.Last(AnalyticsEvents.WishDone)[AnalyticsEvents.Kind].Text);
        }

        [Test]
        public void A_Rabbit_With_Two_Hearts_Wishes_After_A_Change_And_It_Is_Logged_As_Shown()
        {
            List<Rabbit> placed = FillStations(2);
            var mem = new MemoryAnalytics();
            runner.Analytics = mem;
            runner.AutoAssignRabbits();
            Assert.AreEqual(Wishes.PerDay, Wishes.Open(runner.State).Count, "a rabbit with three hearts wishes for something, one a day");
            Assert.AreEqual(Wishes.PerDay, mem.Count(AnalyticsEvents.WishShown));
            Assert.IsTrue(placed.Exists(p => Wishes.Of(runner.State, p.Id) != null));
        }
    }
}
