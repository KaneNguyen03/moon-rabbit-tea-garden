using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Object = UnityEngine.Object;

namespace VuonTra.Core.Tests
{
    public class WallClockScreenTests
    {
        static readonly DateTimeOffset Morning = new DateTimeOffset(2026, 10, 14, 9, 47, 0, TimeSpan.FromHours(7));
        static readonly DateTimeOffset LateEvening = new DateTimeOffset(2026, 10, 14, 21, 30, 0, TimeSpan.FromHours(-5));

        GameCatalog catalog;
        GameObject root;
        GameRunner runner;
        GardenScreen screen;
        DateTimeOffset now;
        string dir;
        Sfx.Tune tuneBefore;

        [SetUp]
        public void SetUp()
        {
            L10n.SetLocale("vi");
            UiKit.SetLargeText(false);
            tuneBefore = (Sfx.Tune)Prefs.GetInt("music.tune", 0);
            catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            Assert.IsNotNull(catalog, "Run VuonTra > Seed Content first.");
            dir = Path.Combine(Path.GetTempPath(), "vuontra-wallclock-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            now = Morning;
        }

        [TearDown]
        public void TearDown()
        {
            if (root != null) Object.DestroyImmediate(root);
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            Sfx.SetTune(tuneBefore);
            Sfx.UpdateTune(12d, Season.None, 10f);
            GardenScreen.PhotoFrameOn = true;
            UiKit.SetLargeText(false);
            L10n.SetLocale("vi");
        }

        GameRunner NewRunner()
        {
            root = new GameObject("Game");
            runner = root.AddComponent<GameRunner>();
            runner.Catalog = catalog;
            runner.Analytics = new MemoryAnalytics();
            runner.WallClock = () => now;
            return runner;
        }

        void OpenGarden()
        {
            NewRunner();
            var cam = new GameObject("Cam", typeof(Camera));
            cam.transform.SetParent(root.transform);
            runner.Init(GameState.NewGame(catalog.BuildDefs()));
            screen = root.AddComponent<GardenScreen>();
            screen.Runner = runner;
            screen.Cam = cam.GetComponent<Camera>();
            screen.Raining = () => false;
            screen.Build();
            screen.Refresh();
        }

        Button Find(string path)
        {
            Transform t = root.transform.Find(path);
            Assert.IsNotNull(t, "Missing UI object: " + path);
            return t.GetComponent<Button>();
        }

        string[] Texts() => root.GetComponentsInChildren<Text>(true).Select(t => t.text).ToArray();

        [Test]
        public void Every_Clock_Of_The_Runner_Follows_The_Wall_Clock()
        {
            NewRunner();
            now = LateEvening;
            Assert.AreEqual(GiftCodes.Day(2026, 10, 14), runner.DayClock(), "the player's own calendar day, not the one already begun in UTC");
            Assert.AreEqual(LateEvening.ToUnixTimeSeconds(), runner.SessionClock());
            Assert.AreEqual(LateEvening.ToUnixTimeSeconds(), runner.FishingClock());
            Assert.AreEqual(Trunk.LocalClock(LateEvening), runner.LocalClock());
            Assert.AreEqual(Trunk.LocalClock(LateEvening), runner.OfferWallClock());

            now = Morning.AddDays(3);
            Assert.AreEqual(GiftCodes.Day(2026, 10, 17), runner.DayClock(), "a new hour on the wall clock is every clock's at once");
            Assert.AreEqual(now.ToUnixTimeSeconds(), runner.SessionClock());
            Assert.AreEqual(now.ToUnixTimeSeconds(), runner.FishingClock());
            Assert.AreEqual(Trunk.LocalClock(now), runner.LocalClock());
            Assert.AreEqual(Trunk.LocalClock(now), runner.OfferWallClock());
        }

        [Test]
        public void Flying_West_Over_The_Date_Line_Changes_The_Local_Day_But_Not_The_Unix_Seconds()
        {
            NewRunner();
            runner.Init(GameState.NewGame(catalog.BuildDefs()));
            DateTimeOffset hanoi = new DateTimeOffset(2026, 10, 15, 6, 0, 0, TimeSpan.FromHours(7));
            DateTimeOffset newYork = hanoi.ToOffset(TimeSpan.FromHours(-4));

            now = hanoi;
            Assert.AreEqual(GiftCodes.Day(2026, 10, 15), runner.TodayNumber);
            long seconds = runner.SessionClock();

            now = newYork;
            Assert.AreEqual(seconds, runner.SessionClock(), "the same instant in another zone is the same second");
            Assert.AreEqual(seconds, runner.FishingClock());
            Assert.AreEqual(GiftCodes.Day(2026, 10, 14), runner.DayClock(), "the device's calendar now reads the day before");
            Assert.AreEqual(GiftCodes.Day(2026, 10, 15), runner.TodayNumber, "the game day never goes back");
            Assert.AreEqual(Trunk.LocalClock(newYork), runner.LocalClock());
            Assert.AreEqual(Trunk.LocalClock(newYork), runner.OfferWallClock());

            now = newYork.AddDays(1).AddHours(6);
            Assert.AreEqual(GiftCodes.Day(2026, 10, 16), runner.TodayNumber, "the next local midnight opens the next day");
        }

        [Test]
        public void Setting_The_Wall_Clock_Back_Reopens_No_Day()
        {
            NewRunner();
            runner.Init(GameState.NewGame(catalog.BuildDefs()));
            now = Morning.AddDays(2);
            long reached = runner.TodayNumber;

            now = Morning.AddDays(-30);
            Assert.AreEqual(reached, runner.TodayNumber);
            Assert.AreEqual(GiftCodes.Day(2026, 9, 14), runner.DayClock(), "the clock itself still reads what the device says");
        }

        [Test]
        public void A_Second_Garden_Starts_Its_Music_On_Its_Own_Hour_Not_The_Last_One()
        {
            Sfx.SetTune(Sfx.Tune.Auto);
            Sfx.UpdateTune(23d, Season.None, 10f);
            Assert.AreEqual(Sfx.Tune.Moon, Sfx.PlayingTune);

            now = Morning;
            OpenGarden();
            Assert.AreEqual(Sfx.Tune.Dawn, Sfx.PlayingTune, "attaching takes the new hour instead of keeping the hour a previous garden left");
        }

        [Test]
        public void A_New_Garden_And_A_Fresh_Start_Are_Stamped_With_The_Wall_Clock()
        {
            NewRunner();
            runner.SaveDirectory = dir;
            runner.Init();
            Assert.AreEqual(Morning.ToUnixTimeSeconds(), runner.State.LastSeenUnixSeconds);

            now = Morning.AddHours(5);
            runner.ResetGame();
            Assert.AreEqual(now.ToUnixTimeSeconds(), runner.State.LastSeenUnixSeconds);
        }

        [Test]
        public void Coming_Back_Counts_The_Time_Away_On_The_Wall_Clock()
        {
            GameState left = GameState.NewGame(catalog.BuildDefs(), catalog.BuildUpgrades().Count);
            left.LastSeenUnixSeconds = Morning.AddHours(-3).ToUnixTimeSeconds();
            File.WriteAllText(Path.Combine(dir, "save.json"), SaveCodec.Encode(catalog.BuildDefs(), left, catalog.BuildUpgrades()));

            NewRunner();
            runner.SaveDirectory = dir;
            runner.Init();
            Assert.AreEqual(Morning.ToUnixTimeSeconds(), runner.State.LastSeenUnixSeconds, "the away claim ends at the wall clock's now");
        }

        [Test]
        [Category("Graphics")]
        public void The_Photo_Frame_And_The_Photo_File_Carry_The_Wall_Clock_Date()
        {
            GardenScreen.PhotoFrameOn = true;
            OpenGarden();
            screen.Shell.StartGame();
            screen.EnterPhotoMode();
            StringAssert.StartsWith("14/10/2026", root.transform.Find("Canvas/PhotoFrame/Date").GetComponent<Text>().text);

            screen.PhotoFolder = dir;
            Find("Canvas/PhotoBar/Snap").onClick.Invoke();
            Assert.AreEqual("vuon-20261014-094700.png", Path.GetFileName(screen.LastPhotoPath));
        }

        [Test]
        public void The_Daily_Quests_Count_Down_To_The_Wall_Clock_Midnight()
        {
            OpenGarden();
            CollectionAssert.Contains(Texts(), L10n.T("quests.today.refresh", GardenScreen.Span(GardenScreen.SecondsToNextDay(Morning))));

            now = LateEvening;
            screen.Refresh();
            CollectionAssert.Contains(Texts(), L10n.T("quests.today.refresh", GardenScreen.Span(GardenScreen.SecondsToNextDay(LateEvening))));
        }

        [Test]
        public void The_Shop_Visitor_Leaves_At_The_Wall_Clock_Midnight()
        {
            OpenGarden();
            screen.Shop.Open(runner.State);
            Text sub = root.transform.Find("Canvas/Shop/Card/Body/Rows/Visitor/Sub").GetComponent<Text>();
            StringAssert.EndsWith(L10n.T("shop.visitor.hours", 14), sub.text);

            now = LateEvening;
            screen.Shop.Refresh(runner.State);
            StringAssert.EndsWith(L10n.T("shop.visitor.hours", 2), sub.text);
        }

        [Test]
        public void The_Music_Starts_On_The_Tune_Of_The_Wall_Clock_Hour()
        {
            Sfx.SetTune(Sfx.Tune.Auto);
            now = LateEvening;
            OpenGarden();
            Assert.AreEqual(Season.None, runner.SeasonNow);
            Assert.AreEqual(Sfx.Tune.Moon, Sfx.PlayingTune, "half past nine at night");
            Object.DestroyImmediate(root);

            now = Morning;
            OpenGarden();
            Assert.AreEqual(Sfx.Tune.Dawn, Sfx.PlayingTune, "a quarter to ten in the morning");
        }
    }
}
