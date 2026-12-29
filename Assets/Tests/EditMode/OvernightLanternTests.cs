using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace VuonTra.Core.Tests
{
    public class OvernightLanternTests
    {
        const long T = 1_780_012_800L;
        const long Hour = 3600;
        const int Nights = 400;

        List<StationDef> defs;

        [SetUp]
        public void SetUp() => defs = Fixture.Defs();

        GameState Garden(int lamps, int level = Rabbits.FavourFromLevel, long daysPlayed = Rabbits.FavourFromDaysPlayed)
        {
            GameState g = GameState.NewGame(defs);
            g.Profile.Code = Fixture.CodeFor(7);
            Rabbits.GiftFirst(g, "Bông");
            Rabbits.ArriveKind(g, "tho-me", "Mè");
            Rabbits.ArriveKind(g, "tho-cup", "Cụp");
            g.Season = 1;
            g.GardenXp = Core.Garden.XpForLevel(level);
            long today = Overnight.DayOf(T);
            Seasons.Clamp(g, today - daysPlayed);
            Seasons.Clamp(g, today);
            g.DupStreak = lamps;
            return g;
        }

        static bool Has(OvernightRoll roll, StoryKind kind) => roll.Told.Exists(story => story.Kind == kind);

        static int NightsWithALantern(Func<GameState> garden)
        {
            int told = 0;
            for (int night = 0; night < Nights; night++)
            {
                long left = T + night * 7919;
                if (Has(Overnight.Roll(garden(), left, left + 7 * Hour), StoryKind.Lantern)) told++;
            }
            return told;
        }

        static Story Wait(GameState s)
        {
            var story = new Story { Kind = StoryKind.Lantern, Amount = Overnight.LanternLamps, Night = T };
            s.Overnight.Waiting.Add(story);
            return story;
        }

        static double RollFor(int tier)
        {
            double edge = 0d;
            for (int t = 0; t < tier; t++) edge += Rabbits.Odds[t];
            return edge + Rabbits.Odds[tier] / 2d;
        }

        [Test]
        public void The_Fireflies_Come_Only_When_The_Lucky_Lantern_Is_Open_And_Has_A_Dark_Lamp()
        {
            Assert.Greater(NightsWithALantern(() => Garden(0)), 0, "an open, dark lantern");
            Assert.Greater(NightsWithALantern(() => Garden(Rabbits.LuckyAfter - 1)), 0, "one lamp left to light");
            Assert.AreEqual(0, NightsWithALantern(() => Garden(Rabbits.LuckyAfter)), "every lamp lit");
            Assert.AreEqual(0, NightsWithALantern(() => Garden(Rabbits.LuckyAfter + 1)), "a lit lantern that waits on");
            Assert.AreEqual(0, NightsWithALantern(() => Garden(0, level: Rabbits.FavourFromLevel - 1)), "below garden level ten");
            Assert.AreEqual(0, NightsWithALantern(() => Garden(0, daysPlayed: 0)), "on the first play day");
            Assert.AreEqual(0, NightsWithALantern(() =>
            {
                GameState all = Garden(0);
                foreach (RabbitKind kind in RabbitKinds.All) if (kind.Tier <= Rabbits.LuckyTopTier) all.SeenKinds.Add(kind.Id);
                return all;
            }), "no kind left to promise");
        }

        [Test]
        public void A_Lantern_Still_Waiting_Counts_As_A_Lamp()
        {
            Assert.AreEqual(0, NightsWithALantern(() =>
            {
                GameState s = Garden(Rabbits.LuckyAfter - 1);
                Wait(s);
                return s;
            }), "the last lamp is already promised");
            Assert.Greater(NightsWithALantern(() =>
            {
                GameState s = Garden(Rabbits.LuckyAfter - 2);
                Wait(s);
                return s;
            }), 0, "one more lamp is free");
        }

        [Test]
        public void While_The_Lantern_Is_Closed_The_Nights_Are_The_Ones_Told_Before()
        {
            int total = Overnight.LeavesWeight + Overnight.CloverWeight + Overnight.StrangerWeight + Overnight.BondWeight + Overnight.DozeWeight;
            Assert.AreEqual(100, total, "the five first stories keep their weights");
            Assert.AreEqual(10, Overnight.LanternWeight);
            for (int night = 0; night < NightsToldBefore.Length; night++)
            {
                Assert.AreEqual(NightsToldBefore[night], Tell(Garden(Rabbits.LuckyAfter), night), "a full lantern, night " + night);
                Assert.AreEqual(NightsToldBefore[night], Tell(Garden(0, daysPlayed: 0), night), "a closed lantern, night " + night);
            }
        }

        static string Tell(GameState s, int night)
        {
            long left = T + night * 7919;
            return string.Join("|", Overnight.Roll(s, left, left + 7 * Hour).Told.ConvertAll(story => Overnight.IdOf(story.Kind) + ":" + story.Rabbit + ":" + story.Amount));
        }

        static readonly string[] NightsToldBefore =
        {
            "leaves:1:4|clover:0:1",
            "clover:0:1|stranger:0:0",
            "leaves:2:2|doze:3:0",
            "doze:2:0|bond:2:10",
            "leaves:3:3|doze:2:0",
            "bond:2:10|leaves:3:4",
            "leaves:2:2|stranger:0:0",
            "bond:2:10|doze:3:0",
            "clover:0:1|stranger:0:0",
            "leaves:3:3|doze:3:0",
            "leaves:1:2|bond:2:10",
            "bond:2:10|clover:0:1",
            "leaves:2:4|doze:3:0",
            "leaves:2:3|stranger:0:0",
            "doze:1:0|clover:0:1",
            "leaves:2:2|clover:0:1",
        };

        [Test]
        public void Taking_The_Lantern_Lights_Exactly_One_Lamp_Once_And_Gives_Nothing_Else()
        {
            GameState s = Garden(3);
            Story story = Wait(s);
            int clovers = s.Clovers, golden = s.GoldenCarrots, leaves = s.RecipeLeaves, rabbits = s.Rabbits.Count;
            BigNum coins = s.Coins;
            StoryClaim claim = Overnight.Claim(s, story, "x");
            Assert.IsTrue(claim.Ok);
            Assert.AreEqual(StoryKind.Lantern, claim.Kind);
            Assert.AreEqual(1, claim.Lamps);
            Assert.AreEqual(4, s.DupStreak);
            Assert.AreEqual(4, Rabbits.LuckyLamps(s));
            StoryClaim again = Overnight.Claim(s, story, "x");
            Assert.IsFalse(again.Ok, "once");
            Assert.AreEqual(0, again.Lamps);
            Assert.AreEqual(4, s.DupStreak);
            Assert.AreEqual(0, claim.Clovers + claim.Leaves + claim.Bond);
            Assert.IsNull(claim.Arrived);
            Assert.AreEqual(clovers, s.Clovers);
            Assert.AreEqual(golden, s.GoldenCarrots);
            Assert.AreEqual(leaves, s.RecipeLeaves);
            Assert.AreEqual(rabbits, s.Rabbits.Count);
            Assert.IsTrue(coins == s.Coins);
        }

        [Test]
        public void A_Lantern_Taken_After_The_Last_Lamp_Was_Lit_Never_Passes_The_Full_Count()
        {
            GameState s = Garden(Rabbits.LuckyAfter - 1);
            Story first = Wait(s), second = Wait(s);
            Assert.AreEqual(1, Overnight.Claim(s, first, "x").Lamps);
            Assert.IsTrue(Rabbits.LuckyReady(s));
            StoryClaim late = Overnight.Claim(s, second, "x");
            Assert.IsTrue(late.Ok);
            Assert.AreEqual(0, late.Lamps);
            Assert.AreEqual(Rabbits.LuckyAfter, s.DupStreak);

            GameState closed = Garden(2, daysPlayed: 0);
            Assert.AreEqual(0, Overnight.Claim(closed, Wait(closed), "x").Lamps, "a closed lantern takes no lamp");
            Assert.AreEqual(2, closed.DupStreak);
        }

        [Test]
        public void The_Lamp_The_Fireflies_Light_Can_Be_The_One_That_Brings_A_New_Kind()
        {
            GameState s = Garden(Rabbits.LuckyAfter - 1);
            foreach (RabbitKind kind in RabbitKinds.OfTier(0)) s.SeenKinds.Add(kind.Id);
            Overnight.Claim(s, Wait(s), "x");
            s.Clovers = 1;
            Rabbit called = Rabbits.Summon(s, RollFor(0), "N", 0.5);
            Assert.IsTrue(called.FirstOfKind);
            Assert.AreEqual(1, called.Tier, "a full Silver tier sends the promise one tier up");
            Assert.AreEqual(0, s.DupStreak);
        }

        [Test]
        public void A_Waiting_Lantern_And_The_Lamp_It_Lit_Survive_Save_And_Load()
        {
            GameState s = Garden(3);
            Wait(s);
            GameState back = SaveCodec.Decode(defs, SaveCodec.Encode(defs, s)).State;
            Assert.AreEqual(1, back.Overnight.Waiting.Count);
            Story story = back.Overnight.Waiting[0];
            Assert.AreEqual(StoryKind.Lantern, story.Kind);
            Assert.AreEqual(Overnight.LanternLamps, story.Amount);
            Assert.AreEqual(T, story.Night);
            Assert.AreEqual(1, Overnight.Claim(back, story, "x").Lamps);

            GameState taken = SaveCodec.Decode(defs, SaveCodec.Encode(defs, back)).State;
            Assert.AreEqual(4, taken.DupStreak);
            Assert.AreEqual(0, taken.Overnight.Waiting.Count);

            string greedy = SaveCodec.Encode(defs, s).Replace("\"amount\":1", "\"amount\":9");
            GameState edited = SaveCodec.Decode(defs, greedy).State;
            Assert.AreEqual(Overnight.LanternLamps, edited.Overnight.Waiting[0].Amount);
            Assert.AreEqual(1, Overnight.Claim(edited, edited.Overnight.Waiting[0], "x").Lamps);
        }

        [Test]
        public void Moving_The_Clock_Back_And_Forward_Lights_No_Second_Lamp()
        {
            int lanterns = 0;
            for (int night = 0; night < Nights; night++)
            {
                GameState s = Garden(2);
                long left = T + night * 7919;
                if (!Has(Overnight.Roll(s, left, left + 7 * Hour), StoryKind.Lantern)) continue;
                lanterns++;
                foreach (Story story in new List<Story>(s.Overnight.Waiting)) Overnight.Claim(s, story, "x");
                Assert.AreEqual(3, s.DupStreak);
                Assert.AreEqual(0, Overnight.Roll(s, left, left + Hour).Count, "the clock set back");
                Assert.AreEqual(0, Overnight.Roll(s, left, left + 7 * Hour).Count, "and forward again");
                Assert.AreEqual(0, Overnight.Roll(s, left + Hour, left + 7 * Hour).Count, "from another hour");
                Assert.AreEqual(0, s.Overnight.Waiting.Count);
                Assert.AreEqual(3, s.DupStreak);

                GameState same = Garden(2);
                Assert.IsTrue(Has(Overnight.Roll(same, left, left + 7 * Hour), StoryKind.Lantern), "the same night tells the same story");
            }
            Assert.Greater(lanterns, 0);
        }

        [Test]
        public void With_A_Lantern_Before_Every_Call_The_Tier_Odds_Stay_As_Published()
        {
            GameState s = Garden(0);
            var album = new HashSet<string>();
            for (int tier = 0; tier < Rabbits.TierCount; tier++)
            {
                IReadOnlyList<RabbitKind> kinds = RabbitKinds.OfTier(tier);
                for (int i = 1; i < kinds.Count; i++) album.Add(kinds[i].Id);
            }
            var rng = new Random(174);
            const int calls = 100000;
            var counts = new int[Rabbits.TierCount];
            int lit = 0;
            for (int i = 0; i < calls; i++)
            {
                s.SeenKinds = new HashSet<string>(album);
                s.Rabbits.Clear();
                s.Clovers = Rabbits.SummonCost;
                lit += Overnight.Claim(s, Wait(s), "x").Lamps;
                double roll = rng.NextDouble();
                Rabbit called = Rabbits.Summon(s, roll, "R", rng.NextDouble());
                Assert.AreEqual(Rabbits.RollTier(roll), called.Tier, "the lamp never moves the rolled tier while it has an unmet kind");
                counts[called.Tier]++;
            }
            Assert.Greater(lit, calls / 2);
            for (int tier = 0; tier < Rabbits.TierCount; tier++)
            {
                double share = counts[tier] * 100d / calls, odds = Rabbits.Odds[tier] * 100d;
                TestContext.WriteLine("tier " + tier + ": " + share.ToString("0.000") + " % (odds " + odds.ToString("0.0##") + " %)");
                Assert.That(share, Is.InRange(odds - 0.5d, odds + 0.5d), "tier " + tier);
            }
        }

        [Test]
        public void A_Week_Of_Three_Visits_A_Day_With_The_Lantern_Never_Full_Reports_Its_Lamps()
        {
            const int gardens = 500;
            int lamps = 0, most = 0;
            for (int seed = 0; seed < gardens; seed++)
            {
                GameState s = Garden(0);
                s.Profile.Code = Fixture.CodeFor(seed);
                int week = 0;
                long now = T;
                for (int visit = 0; visit < 21; visit++)
                {
                    s.DupStreak = 0;
                    Overnight.Roll(s, now, now + 8 * Hour);
                    now += 8 * Hour;
                    foreach (Story story in new List<Story>(s.Overnight.Waiting)) week += Overnight.Claim(s, story, "x").Lamps;
                }
                lamps += week;
                most = Math.Max(most, week);
            }
            TestContext.WriteLine("lamps a week, mean of " + gardens + " gardens: " + (lamps / (double)gardens).ToString("0.00") + ", most: " + most);
            Assert.Greater(lamps, 0);
            Assert.LessOrEqual(most, 21, "one lantern a night at most");
        }

        [Test]
        public void The_Lantern_Story_Is_Logged_As_Its_Own_Kind()
        {
            var log = new MemoryAnalytics();
            log.LogOvernightStory(new Story { Kind = StoryKind.Lantern }, true);
            Assert.AreEqual("lantern", log.Last(AnalyticsEvents.OvernightStory)[AnalyticsEvents.Kind].Text);
            Assert.AreEqual(1, log.Last(AnalyticsEvents.OvernightStory)[AnalyticsEvents.Claimed].Number);
            Assert.IsTrue(Overnight.TryKind("lantern", out StoryKind kind));
            Assert.AreEqual(StoryKind.Lantern, kind);
        }
    }
}
