using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace VuonTra.Core.Tests
{
    public class NextGoalTests
    {
        const long FirstDay = 20_600L;
        const int Seed = 20261122;
        static readonly int[] Seeds = { Seed, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };

        List<StationDef> defs;
        List<QuestDef> quests;
        GameState s;
        readonly Modifiers m = Modifiers.None;

        static List<StationDef> SixteenStations(bool flatIncome = false)
        {
            var list = new List<StationDef>();
            RabbitTrade[] trades = { RabbitTrade.Brewer, RabbitTrade.Gatherer, RabbitTrade.Baker, RabbitTrade.Stargazer };
            for (int i = 0; i < 16; i++)
            {
                bool ingredient = i % 4 == 1;
                list.Add(new StationDef
                {
                    Id = i == 0 ? Newcomer.TeapotId : "station-" + i,
                    Name = "Station " + i,
                    Kind = ingredient ? StationKind.Ingredient : StationKind.Brew,
                    Trade = trades[i % trades.Length],
                    BaseCost = 10d * Math.Pow(7d, i),
                    CostGrowth = 1.09,
                    BaseIncome = ingredient ? 0d : flatIncome ? 1d : Math.Pow(5d, i),
                    CycleSeconds = 1.5 + 0.5 * i,
                    BoostsIds = ingredient && !flatIncome ? new[] { i == 1 ? Newcomer.TeapotId : "station-" + (i - 1) } : Array.Empty<string>(),
                });
            }
            return list;
        }

        static List<QuestDef> DailyQuests() => new List<QuestDef>
        {
            new QuestDef { Id = "ngay-cham", Metric = QuestMetric.Taps, Target = 50, Daily = true, RewardSeconds = 30, RewardClovers = 1 },
            new QuestDef { Id = "ngay-nang", Metric = QuestMetric.LevelsBought, Target = 20, Daily = true, RewardSeconds = 30, RewardClovers = 1 },
            new QuestDef { Id = "ngay-thu", Metric = QuestMetric.CarrotsEarned, Target = 0, Daily = true, RewardSeconds = 30 },
        };

        [SetUp]
        public void SetUp()
        {
            defs = SixteenStations();
            quests = DailyQuests();
            s = GameState.NewGame(defs, 0);
            Rabbits.GiftFirst(s, "Bông");
            Seasons.Clamp(s, FirstDay);
            Quests.RollDaily(quests, defs, s, FirstDay, m);
        }

        Goal Pick() => NextGoal.Pick(defs, quests, s, m);

        void TutorialDone() => s.TutorialStep = Tutorial.Steps;

        void OpenStations(int count, int level)
        {
            s.Plots = Math.Max(s.Plots, count);
            for (int i = 0; i < count; i++) s.Levels[i] = level;
        }

        void AddRabbits(int count)
        {
            IReadOnlyList<RabbitKind> tierZero = RabbitKinds.OfTier(0);
            while (s.Rabbits.Count < count) Rabbits.ArriveKind(s, tierZero[0].Id, "r" + s.Rabbits.Count);
        }

        void OpenAllLand()
        {
            s.Plots = defs.Count;
            s.Grid.Segments = Expansion.LastSegments(defs);
            for (int i = 0; i < defs.Count; i++) if (s.Levels[i] <= 0) s.Levels[i] = 1;
        }

        void SeeEveryKind()
        {
            foreach (RabbitKind k in RabbitKinds.All) Rabbits.See(s, k.Id);
        }

        void ClaimEveryDaily()
        {
            foreach (QuestDef q in quests) s.Claimed.Add(q.Id);
        }

        [Test]
        public void A_New_Save_Points_At_The_First_Step_Of_The_Guidance()
        {
            Goal g = Pick();
            Assert.AreEqual(GoalKind.Tutorial, g.Kind);
            Assert.AreEqual(0, g.Index);
            Assert.AreEqual(1, g.Mark, "step 1 of 6 in the words");
            Assert.AreEqual(0d, g.Have);
            Assert.AreEqual(Tutorial.Steps, g.Target);
            Assert.AreEqual("goal.tutorial", g.Key);
            Assert.AreEqual("tutorial-0", g.Id);

            s.TutorialStep = Tutorial.CollectQuest;
            g = Pick();
            Assert.AreEqual(GoalKind.Tutorial, g.Kind, "the guidance comes first while it is not done, whatever else is open");
            Assert.AreEqual(Tutorial.CollectQuest, g.Index);
            Assert.AreEqual(0.5d, g.Share, 1e-9);
        }

        [Test]
        public void Once_The_Guidance_Is_Done_The_First_Week_Points_At_A_Task_Of_An_Open_Day()
        {
            TutorialDone();
            OpenStations(2, 3);
            Goal g = Pick();
            Assert.AreEqual(GoalKind.Newcomer, g.Kind);
            NewcomerTask task = Newcomer.All[g.Index];
            Assert.AreEqual(1, task.Day, "day one is the only open day");
            Assert.AreEqual(GoalTap.FirstWeek, g.Tap);
            StringAssert.StartsWith("newcomer.task.", g.Key);
            Assert.AreEqual("newcomer.task." + task.Id, g.Key);
            Assert.AreEqual(Newcomer.TargetOf(task, s), g.Target);
        }

        [Test]
        public void A_First_Week_Task_That_Can_Be_Claimed_Comes_Before_One_Nearer_The_Top_Of_The_List()
        {
            TutorialDone();
            OpenStations(4, 3);
            Goal g = Pick();
            Assert.AreEqual(GoalKind.Newcomer, g.Kind);
            Assert.AreEqual("stations-4", Newcomer.All[g.Index].Id, "four stations open: that task waits to be claimed");
            Assert.AreEqual(1d, g.Share);

            s.Newcomer.Claimed |= Newcomer.All[g.Index].Bit;
            s.Levels[0] = 20;
            g = Pick();
            Assert.AreEqual("teapot-25", Newcomer.All[g.Index].Id, "otherwise the task nearest done: the teapot at 20 of 25");
            Assert.AreEqual(20d, g.Have);
            Assert.AreEqual(25d, g.Target);
        }

        [Test]
        public void An_Unfinished_Task_Of_An_Earlier_Day_Gives_Way_To_Today_Unless_It_Can_Be_Claimed()
        {
            TutorialDone();
            OpenStations(2, 3);
            Seasons.Clamp(s, FirstDay + 1);
            Goal g = Pick();
            Assert.AreEqual(GoalKind.Newcomer, g.Kind);
            Assert.AreEqual(2, Newcomer.All[g.Index].Day, "day two: its own tasks, not day one's leftovers");

            OpenStations(4, 3);
            g = Pick();
            Assert.AreEqual("stations-4", Newcomer.All[g.Index].Id, "a day-one task that can be claimed still comes first");

            Seasons.Clamp(s, FirstDay + Newcomer.Days);
            int leftOpen = 0;
            foreach (NewcomerTask task in Newcomer.All)
            {
                if (Newcomer.CanClaim(task, defs, s)) s.Newcomer.Claimed |= task.Bit;
                else if (!Newcomer.IsClaimed(task, s)) leftOpen++;
            }
            Assert.Greater(leftOpen, 0, "tasks are left undone");
            Assert.AreNotEqual(GoalKind.Newcomer, Pick().Kind, "past day seven only a claimable task is a goal");
        }

        [Test]
        public void A_Station_That_Opens_Within_Two_Minutes_Of_Income_Is_The_Goal_When_No_Week_Task_Is_Open()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenStations(2, 1);
            BigNum cost = Economy.CostOfNext(defs[2], 0, 1);
            BigNum perSecond = Economy.IncomePerSecond(defs, s);
            Assert.IsFalse(perSecond.IsZero);

            s.Coins = cost - perSecond * 100d;
            Goal g = Pick();
            Assert.AreEqual(GoalKind.Station, g.Kind, "100 seconds away");
            Assert.AreEqual(2, g.Index);
            Assert.AreEqual(GoalTap.Station, g.Tap);
            Assert.AreEqual(cost.ToDouble(), g.Target, cost.ToDouble() * 1e-9);
            Assert.AreEqual(s.Coins.ToDouble(), g.Have, cost.ToDouble() * 1e-9);

            s.Coins = cost * 3d;
            g = Pick();
            Assert.AreEqual(GoalKind.Station, g.Kind);
            Assert.AreEqual(1d, g.Share, "affordable now: a full bar, not past it");

            s.Coins = cost - perSecond * 130d;
            Assert.AreNotEqual(GoalKind.Station, Pick().Kind, "130 seconds away is not near");
        }

        [Test]
        public void A_Level_Seven_Garden_With_Six_Rabbits_Is_Pointed_At_Garden_Level_Ten_For_The_Third_Land()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenStations(8, 30);
            AddRabbits(6);
            s.GardenXp = Garden.XpForLevel(7) + 12d;
            Assert.AreEqual(7, Garden.Level(s));
            Assert.AreEqual(2, Expansion.Segments(s));

            Goal g = Pick();
            Assert.AreEqual(GoalKind.Segment, g.Kind);
            Assert.AreEqual(3, g.Index, "the third land");
            Assert.AreEqual(ExpandNeed.Level, g.Need, "level is further off than rabbits: 894/1530 against 6/10");
            Assert.AreEqual(10, g.Mark);
            Assert.AreEqual(Garden.XpForLevel(10), g.Target);
            Assert.AreEqual(s.GardenXp, g.Have);
            Assert.AreEqual("goal.segment.level", g.Key);
            Assert.AreEqual(GoalTap.Land, g.Tap);
            Assert.AreEqual("segment-3-level", g.Id);
        }

        [Test]
        public void The_Land_Goal_Names_The_Condition_Furthest_Off_And_Then_The_Carrots_And_Then_The_Opening()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenStations(8, 30);
            AddRabbits(3);
            s.GardenXp = Garden.XpForLevel(9);
            Goal g = Pick();
            Assert.AreEqual(ExpandNeed.Rabbits, g.Need, "3/10 rabbits is further off than level 9 of 10");
            Assert.AreEqual(3d, g.Have);
            Assert.AreEqual(10d, g.Target);
            Assert.AreEqual(10, g.Mark);

            AddRabbits(10);
            s.GardenXp = Garden.XpForLevel(10);
            s.Coins = BigNum.Zero;
            g = Pick();
            Assert.AreEqual(ExpandNeed.Carrots, g.Need);
            Assert.AreEqual(Expansion.CostOfNext(defs, s).ToDouble(), g.Target);

            s.Coins = Expansion.CostOfNext(defs, s);
            g = Pick();
            Assert.AreEqual(ExpandNeed.Nothing, g.Need, "ready: the goal is to open it");
            Assert.AreEqual("goal.segment.open", g.Key);
            Assert.AreEqual(1d, g.Share);
        }

        [Test]
        public void The_Days_Condition_Counts_Days_Played_And_Never_Runs_Back_With_The_Clock()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenStations(12, 30);
            s.Grid.Segments = 4;
            s.Plots = 12;
            AddRabbits(10);
            SeeEveryKind();
            s.GardenXp = Garden.XpForLevel(Expansion.Segment(5).NeedLevel);
            Seasons.Clamp(s, FirstDay + 2);

            Goal g = Pick();
            Assert.AreEqual(GoalKind.Segment, g.Kind);
            Assert.AreEqual(5, g.Index);
            Assert.AreEqual(ExpandNeed.Days, g.Need);
            Assert.AreEqual(2d, g.Have);
            Assert.AreEqual(Expansion.Segment5Days, g.Target);

            Seasons.Clamp(s, FirstDay - 30);
            Assert.AreEqual(2d, Pick().Have, "a clock set back does not take days away");

            s.FirstDaySeen = -1;
            g = Pick();
            Assert.AreEqual(0d, g.Have, "an unknown first day counts as day one");
            Assert.AreEqual(0d, g.Share);

            s.FirstDaySeen = s.MaxDaySeen + 5;
            Assert.AreEqual(0d, Pick().Have, "a first day after the last one counts as none, never as negative");
        }

        [Test]
        public void A_Garden_With_All_Its_Land_Open_Is_Pointed_At_The_Rabbit_Set_Nearest_Complete()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenAllLand();
            AlbumSet brewers = AlbumSets.Find(0, RabbitTrade.Brewer);
            for (int k = 0; k < brewers.Kinds.Count - 1; k++) Rabbits.See(s, brewers.Kinds[k].Id);

            Goal g = Pick();
            Assert.AreEqual(GoalKind.AlbumSet, g.Kind);
            Assert.AreSame(brewers, AlbumSets.All[g.Index], "one kind short");
            Assert.AreEqual(1, g.Mark, "one kind missing");
            Assert.AreEqual(brewers.Kinds.Count - 1, g.Have);
            Assert.AreEqual(brewers.Kinds.Count, g.Target);
            Assert.AreEqual(GoalTap.Album, g.Tap);
        }

        [Test]
        public void With_Every_Set_Complete_The_Goal_Is_The_Next_Rank_Of_The_Station_That_Earns_Most()
        {
            defs = SixteenStations(true);
            s = GameState.NewGame(defs, 0);
            Seasons.Clamp(s, FirstDay);
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenAllLand();
            for (int i = 0; i < defs.Count; i++) s.Levels[i] = 30;
            s.Levels[3] = 120;
            SeeEveryKind();

            Goal g = Pick();
            Assert.AreEqual(GoalKind.StationRank, g.Kind);
            Assert.AreEqual(3, g.Index);
            Assert.AreEqual(300, g.Mark);
            Assert.AreEqual(120d, g.Have);
            Assert.AreEqual(300d, g.Target);
            Assert.AreEqual(GoalTap.Station, g.Tap);
        }

        [Test]
        public void Past_Every_Rank_The_Daily_Quest_Nearest_Done_Leads_And_Then_The_Garden_Level_And_Rest()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenAllLand();
            for (int i = 0; i < defs.Count; i++) s.Levels[i] = 300;
            SeeEveryKind();
            s.TotalTaps = s.DailyTapsBase + 40;
            s.LevelsBought = s.DailyLevelsBase + 5;

            Goal g = Pick();
            Assert.AreEqual(GoalKind.Daily, g.Kind);
            Assert.AreEqual(0, g.Index, "40 of 50 taps is nearer than 5 of 20 upgrades");
            Assert.AreEqual(40d, g.Have);
            Assert.AreEqual(50d, g.Target);
            Assert.AreEqual(GoalTap.Quests, g.Tap);

            ClaimEveryDaily();
            s.GardenXp = Garden.XpForLevel(40) + 1d;
            g = Pick();
            Assert.AreEqual(GoalKind.GardenLevel, g.Kind);
            Assert.AreEqual(41, g.Mark);
            Assert.AreEqual(Garden.XpForLevel(41), g.Target);

            s.GardenXp = Garden.XpForLevel(Garden.MaxLevel);
            g = Pick();
            Assert.AreEqual(GoalKind.Rest, g.Kind);
            Assert.AreEqual(1d, g.Share);
            Assert.AreEqual(GoalTap.None, g.Tap);
        }

        [Test]
        public void When_Many_Goals_Hold_At_Once_They_Come_In_The_Stated_Order()
        {
            OpenStations(4, 30);
            s.Plots = 6;
            s.Coins = Economy.CostOfNext(defs[4], 0, 1) * 2d;
            s.TotalTaps = s.DailyTapsBase + 10;
            var order = new List<GoalKind>();
            order.Add(Pick().Kind);

            TutorialDone();
            order.Add(Pick().Kind);

            s.Newcomer.Closed = true;
            order.Add(Pick().Kind);

            s.Plots = 4;
            order.Add(Pick().Kind);

            OpenAllLand();
            for (int i = 0; i < defs.Count; i++) s.Levels[i] = 30;
            order.Add(Pick().Kind);

            SeeEveryKind();
            order.Add(Pick().Kind);

            for (int i = 0; i < defs.Count; i++) s.Levels[i] = 300;
            order.Add(Pick().Kind);

            Wish wish = OpenWish(WishKind.Hat);
            ClaimEveryDaily();
            order.Add(Pick().Kind);

            Wishes.RecordOf(s).Open.Remove(wish);
            order.Add(Pick().Kind);

            CollectionAssert.AreEqual(new[]
            {
                GoalKind.Tutorial, GoalKind.Newcomer, GoalKind.Station, GoalKind.Segment,
                GoalKind.AlbumSet, GoalKind.StationRank, GoalKind.Daily, GoalKind.Wish, GoalKind.GardenLevel,
            }, order);
        }

        [Test]
        public void Each_Goal_Knows_When_It_Is_Reached()
        {
            Goal tutorial = Pick();
            Assert.IsFalse(NextGoal.Reached(tutorial, defs, quests, s));
            s.TutorialStep = 1;
            Assert.IsTrue(NextGoal.Reached(tutorial, defs, quests, s));

            TutorialDone();
            s.Newcomer.Closed = true;
            OpenStations(2, 5);
            s.Coins = Economy.CostOfNext(defs[2], 0, 1);
            Goal station = Pick();
            Assert.AreEqual(GoalKind.Station, station.Kind);
            Assert.IsFalse(NextGoal.Reached(station, defs, quests, s));
            s.Levels[2] = 1;
            Assert.IsTrue(NextGoal.Reached(station, defs, quests, s));

            s.Coins = BigNum.Zero;
            OpenStations(4, 5);
            Goal land = Pick();
            Assert.AreEqual(GoalKind.Segment, land.Kind);
            Assert.AreEqual(ExpandNeed.Level, land.Need);
            Assert.IsFalse(NextGoal.Reached(land, defs, quests, s));
            s.GardenXp = Garden.XpForLevel(land.Mark);
            Assert.IsTrue(NextGoal.Reached(land, defs, quests, s), "its condition is met even before the land opens");

            var daily = new Goal(GoalKind.Daily, 1, 20, 0d, 20d);
            Assert.IsFalse(NextGoal.Reached(daily, defs, quests, s));
            s.Claimed.Add(quests[1].Id);
            Assert.IsTrue(NextGoal.Reached(daily, defs, quests, s));

            var rank = new Goal(GoalKind.StationRank, 0, 25, 5d, 25d);
            Assert.IsFalse(NextGoal.Reached(rank, defs, quests, s));
            s.Levels[0] = 25;
            Assert.IsTrue(NextGoal.Reached(rank, defs, quests, s));

            AlbumSet brewers = AlbumSets.Find(0, RabbitTrade.Brewer);
            var album = new Goal(GoalKind.AlbumSet, IndexOf(brewers), 1, 2d, 3d);
            Assert.IsFalse(NextGoal.Reached(album, defs, quests, s));
            foreach (RabbitKind k in brewers.Kinds) Rabbits.See(s, k.Id);
            Assert.IsTrue(NextGoal.Reached(album, defs, quests, s));

            var newcomer = new Goal(GoalKind.Newcomer, 0, 25, 0d, 25d);
            Assert.IsFalse(NextGoal.Reached(newcomer, defs, quests, s));
            s.Newcomer.Claimed |= Newcomer.All[0].Bit;
            Assert.IsTrue(NextGoal.Reached(newcomer, defs, quests, s));

            Assert.IsFalse(NextGoal.Reached(new Goal(GoalKind.Rest, 0, 0, 1d, 1d), defs, quests, s), "rest is never done");
        }

        Wish OpenWish(WishKind kind, int count = 0)
        {
            var wish = new Wish { Rabbit = s.Rabbits[0].Id, Kind = kind, Count = count, Day = FirstDay };
            Wishes.RecordOf(s).Open.Add(wish);
            return wish;
        }

        [Test]
        public void An_Open_Wish_Comes_After_The_Daily_Quests_And_Before_The_Garden_Level()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenAllLand();
            for (int i = 0; i < defs.Count; i++) s.Levels[i] = 300;
            SeeEveryKind();
            Wish wish = OpenWish(WishKind.Pets, 2);

            Assert.AreEqual(GoalKind.Daily, Pick().Kind, "a daily quest still leads");
            ClaimEveryDaily();
            Goal g = Pick();
            Assert.AreEqual(GoalKind.Wish, g.Kind);
            Assert.AreEqual(s.Rabbits[0].Id, (long)g.Index, "the wish names its rabbit");
            Assert.AreEqual((int)WishKind.Pets, g.Mark);
            Assert.AreEqual(2d, g.Have);
            Assert.AreEqual((double)Wishes.PetsWanted, g.Target);
            Assert.AreEqual(GoalTap.Rabbit, g.Tap);
            Assert.AreEqual("goal.wish", g.Key);
            Assert.AreEqual("wish-" + s.Rabbits[0].Id, g.Id);
            Assert.IsFalse(NextGoal.Reached(g, defs, quests, s));

            wish.Count = 3;
            Assert.IsTrue(Pick().SameAs(g), "more pets move the bar of the same goal");
            Assert.AreEqual(1d, Pick().Share);

            Wishes.RecordOf(s).Open.Remove(wish);
            Assert.IsTrue(NextGoal.Reached(g, defs, quests, s), "a granted wish leaves the open list");
            Assert.AreEqual(GoalKind.GardenLevel, Pick().Kind);
        }

        [Test]
        public void A_Wish_Without_A_Count_Has_A_Bar_Of_One_And_A_Wish_Of_A_Rabbit_That_Left_Is_Passed_Over()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenAllLand();
            for (int i = 0; i < defs.Count; i++) s.Levels[i] = 300;
            SeeEveryKind();
            ClaimEveryDaily();
            OpenWish(WishKind.Hat);
            Goal g = Pick();
            Assert.AreEqual(GoalKind.Wish, g.Kind);
            Assert.AreEqual(0d, g.Have);
            Assert.AreEqual(1d, g.Target);

            Wishes.RecordOf(s).Open.Insert(0, new Wish { Rabbit = 987654, Kind = WishKind.Fish, Day = FirstDay });
            Assert.IsTrue(Pick().SameAs(g), "no rabbit 987654 lives here");
        }

        static int IndexOf(AlbumSet set)
        {
            for (int i = 0; i < AlbumSets.All.Count; i++) if (AlbumSets.All[i] == set) return i;
            return -1;
        }

        [Test]
        public void The_Watch_Shows_A_Goal_Holds_A_Reached_One_For_One_And_A_Half_Seconds_And_Swaps_A_Passed_Over_One_At_Once()
        {
            var watch = new GoalWatch();
            var first = new Goal(GoalKind.Station, 2, 3, 10d, 100d);
            Assert.AreEqual(GoalChange.Shown, watch.Note(first, false, 0d));
            Assert.AreEqual(GoalChange.None, watch.Note(new Goal(GoalKind.Station, 2, 3, 60d, 100d), false, 1d));
            Assert.AreEqual(60d, watch.Current.Have, "progress follows the same goal");

            var land = new Goal(GoalKind.Segment, 1, 3, 1d, 3d, ExpandNeed.Level);
            Assert.AreEqual(GoalChange.Done, watch.Note(land, true, 2d));
            Assert.IsTrue(watch.Current.SameAs(first), "the reached goal stays on the badge while it is celebrated");
            Assert.AreEqual(1d, watch.Current.Share, "and counts as complete, for the bar and for goal_done");
            Assert.AreEqual(GoalChange.Waiting, watch.Note(land, true, 3.49d));
            Assert.AreEqual(GoalChange.Shown, watch.Note(land, false, 3.5d), "1.5 seconds later");
            Assert.IsTrue(watch.Current.SameAs(land));

            var newcomer = new Goal(GoalKind.Newcomer, 4, 3, 0d, 3d);
            Assert.AreEqual(GoalChange.Shown, watch.Note(newcomer, false, 4d), "a higher goal that turns up replaces one not reached, without a celebration");
            Assert.IsTrue(watch.Current.SameAs(newcomer));

            watch.Forget();
            Assert.AreEqual(GoalChange.Shown, watch.Note(land, false, 5d));
        }

        [Test]
        public void The_Funnel_Logs_Goal_Shown_Tapped_And_Done_With_Its_Id_Kind_And_Share()
        {
            var mem = new MemoryAnalytics();
            var g = new Goal(GoalKind.Segment, 3, 10, 894d, 1530d, ExpandNeed.Level);
            mem.LogGoal(AnalyticsEvents.GoalShown, g);
            mem.LogGoal(AnalyticsEvents.GoalTapped, g);
            mem.LogGoal(AnalyticsEvents.GoalDone, g);
            Assert.AreEqual(1, mem.Count("goal_shown"));
            Assert.AreEqual(1, mem.Count("goal_tapped"));
            Assert.AreEqual(1, mem.Count("goal_done"));
            MemoryAnalytics.Event shown = mem.Last("goal_shown");
            Assert.AreEqual("segment-3-level", shown["id"].Text);
            Assert.AreEqual("segment", shown["kind"].Text);
            Assert.AreEqual(0.58d, shown["share"].Real, 1e-9);
            foreach (string name in new[] { AnalyticsEvents.GoalShown, AnalyticsEvents.GoalTapped, AnalyticsEvents.GoalDone })
            {
                CollectionAssert.Contains(AnalyticsEvents.All, name);
                Assert.IsTrue(AnalyticsEvents.Sends(name), name + " is not a sales event");
            }
        }

        [Test]
        public void Every_Kind_Has_A_Text_Key_A_Name_And_Missing_Quests_Do_Not_Break_The_Pick()
        {
            foreach (GoalKind kind in Enum.GetValues(typeof(GoalKind)))
            {
                var g = new Goal(kind, 0, 1, 0d, 1d);
                Assert.IsFalse(string.IsNullOrEmpty(g.Key), kind.ToString());
                Assert.IsFalse(string.IsNullOrEmpty(g.KindName), kind.ToString());
            }
            Assert.AreEqual("newcomer.task.levels-30", new Goal(GoalKind.Newcomer, 4, 30, 0d, 30d, fallback: true).Key);
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenAllLand();
            for (int i = 0; i < defs.Count; i++) s.Levels[i] = 300;
            SeeEveryKind();
            Assert.AreEqual(GoalKind.GardenLevel, NextGoal.Pick(defs, null, s, m).Kind);
            Assert.AreEqual(GoalKind.GardenLevel, NextGoal.Pick(new List<StationDef>(), null, GameStateDone(), m).Kind, "even a garden with no stations has a goal");
        }

        static GameState GameStateDone()
        {
            GameState done = GameState.NewGame(new List<StationDef>(), 0);
            done.TutorialStep = Tutorial.Steps;
            done.Newcomer.Closed = true;
            foreach (RabbitKind k in RabbitKinds.All) Rabbits.See(done, k.Id);
            return done;
        }

        [Test]
        public void Picking_On_A_Full_Garden_Allocates_Nothing()
        {
            TutorialDone();
            s.Newcomer.Closed = true;
            OpenAllLand();
            for (int i = 0; i < defs.Count; i++) s.Levels[i] = 120;
            SeeEveryKind();
            AddRabbits(16);
            Rabbits.AutoAssign(defs, s);
            Goal g = default;
            for (int k = 0; k < 20; k++) g = Pick();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int k = 0; k < 200; k++) g = Pick();
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.AreEqual(GoalKind.StationRank, g.Kind);
            Assert.AreEqual(0L, bytes, "the badge asks every refresh");
        }

        [Test]
        public void Over_Seventeen_Simulated_Gardens_A_Goal_Is_There_Every_Minute_Of_The_First_Half_Hour_And_Every_Hour_Of_The_Week()
        {
            var seen = new HashSet<GoalKind>();
            int checks = 0;
            foreach (int seed in Seeds)
            {
                var run = new SimGarden(seed);
                for (int minute = 0; minute <= 30; minute++)
                {
                    run.PlayUntil(minute * 60d, 5d);
                    checks += run.Check(seen, "seed " + seed + " minute " + minute);
                }
                for (int hour = 1; hour <= 7 * 24; hour++)
                {
                    run.PlayUntil(hour * 3600d, 60d);
                    checks += run.Check(seen, "seed " + seed + " hour " + hour);
                }
            }
            TestContext.WriteLine("kinds seen: " + string.Join(", ", seen));
            Assert.AreEqual(Seeds.Length * (31 + 7 * 24), checks);
            Assert.IsTrue(seen.Contains(GoalKind.Tutorial), "the first minutes are the guidance");
            Assert.IsTrue(seen.Contains(GoalKind.Newcomer), "the first week shows up");
            Assert.IsTrue(seen.Contains(GoalKind.Segment), "land shows up");
        }

        sealed class SimGarden
        {
            readonly List<StationDef> _defs = SixteenStations();
            readonly List<QuestDef> _quests = DailyQuests();
            readonly GameState _s;
            readonly Random _rng;
            readonly Modifiers _m = Modifiers.None;
            double _clock;

            public SimGarden(int seed)
            {
                _rng = new Random(seed);
                _s = GameState.NewGame(_defs, 0);
                _s.Profile.Code = Fixture.CodeFor(seed);
                Rabbits.GiftFirst(_s, "Bông");
                Seasons.Clamp(_s, FirstDay);
                Quests.RollDaily(_quests, _defs, _s, FirstDay, _m);
            }

            public void PlayUntil(double until, double step)
            {
                while (_clock < until)
                {
                    double dt = Math.Min(step, until - _clock);
                    _clock += dt;
                    Step(dt);
                }
            }

            void Step(double dt)
            {
                long day = FirstDay + (long)(_clock / 86400d);
                Seasons.Clamp(_s, day);
                Quests.RollDaily(_quests, _defs, _s, day, _m);
                if (_rng.NextDouble() < 0.6) Simulation.Tap(_defs, _s, 0, _m);
                Simulation.Tick(_defs, _s, dt, null, _m);
                for (int k = 0; k < 6; k++) if (!BuyCheapest()) break;
                Tutorial.Advance(_s);
                Tutorial.GrantCallClover(_s);
                if (_rng.NextDouble() < 0.01 * dt / 5d) _s.Clovers++;
                if (_rng.NextDouble() < dt / 600d) SideActivity();
                while (_s.Clovers >= Rabbits.SummonCost)
                {
                    Rabbits.Summon(_s, _rng.NextDouble(), "r" + _s.NextRabbitId, _rng.NextDouble());
                    Rabbits.AutoAssign(_defs, _s);
                }
                foreach (QuestDef q in _quests) if (Quests.CanClaim(q, _defs, _s)) Quests.TryClaim(q, _defs, _s, _m, out _);
                foreach (NewcomerTask task in Newcomer.All)
                    if (Newcomer.CanClaim(task, _defs, _s)) Newcomer.Claim(_defs, _s, _m, task.Day, task.Slot, "p", _rng.NextDouble());
                if (Expansion.CanExpand(_defs, _s)) Expansion.Expand(_defs, _s);
                Tutorial.Advance(_s);
            }

            void SideActivity()
            {
                switch (_rng.Next(10))
                {
                    case 0: _s.OrdersDelivered++; break;
                    case 1: _s.FishCaught++; _s.BestFish = Math.Max(_s.BestFish, _rng.Next(5)); break;
                    case 2: _s.FishFed++; break;
                    case 3: _s.PoundingGames++; break;
                    case 4: _s.PhotosTaken++; break;
                    case 5: _s.Pets++; break;
                    case 6: _s.Boosts++; break;
                    case 7: _s.DailyGifts++; break;
                    case 8: _s.Leaves.Games++; _s.Fireflies.Games++; break;
                    default: _s.LayoutMoves++; _s.JarsOpened++; _s.Merges++; break;
                }
            }

            bool BuyCheapest()
            {
                int pick = -1;
                BigNum cheapest = BigNum.Zero;
                for (int i = 0; i < _defs.Count; i++)
                {
                    if (_s.Levels[i] <= 0 && !Economy.CanUnlock(_defs, _s, i)) continue;
                    if (Economy.LevelsLeft(_s.Levels[i]) <= 0) continue;
                    BigNum cost = Economy.CostOfNext(_defs[i], _s.Levels[i], 1);
                    if (cost > _s.Coins || pick >= 0 && cost >= cheapest) continue;
                    pick = i;
                    cheapest = cost;
                }
                return pick >= 0 && Simulation.TryBuy(_defs, _s, pick);
            }

            public int Check(HashSet<GoalKind> seen, string when)
            {
                Goal g = NextGoal.Pick(_defs, _quests, _s, _m);
                Assert.IsTrue(Enum.IsDefined(typeof(GoalKind), g.Kind), when);
                Assert.IsFalse(string.IsNullOrEmpty(g.Key), when);
                Assert.IsFalse(double.IsNaN(g.Have) || double.IsNaN(g.Target) || double.IsInfinity(g.Target), when + ": " + g.Id);
                Assert.That(g.Share, Is.InRange(0d, 1d), when + ": " + g.Id);
                Assert.That(g.Have, Is.LessThanOrEqualTo(g.Target), when + ": " + g.Id);
                seen.Add(g.Kind);
                return 1;
            }
        }
    }
}
