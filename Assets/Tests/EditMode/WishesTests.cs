using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace VuonTra.Core.Tests
{
    public class WishesTests
    {
        const long Day = 600;
        List<StationDef> defs;
        GameState s;
        PersonalityBook book;

        [SetUp]
        public void SetUp()
        {
            defs = Fixture.TradeDefs();
            s = GameState.NewGame(defs);
            s.Levels = new[] { 5, 3, 2 };
            s.GardenXp = Garden.XpForLevel(12);
            book = new PersonalityBook(new[]
            {
                new Liking { Kind = "tho-bong", Personality = Personality.SweetTooth, Favourite = "jam" },
                new Liking { Kind = "tho-me", Personality = Personality.Hungry, Favourite = "tea" },
            });
        }

        Rabbit Friend(string name, int hearts, string kind = "tho-bong")
        {
            Rabbit r = Rabbits.ArriveKind(s, kind, name);
            r.Affection = Rabbits.PointsFor(hearts);
            return r;
        }

        static System.Func<double> Rolls(params double[] values)
        {
            int i = 0;
            return () => values[i++ % values.Length];
        }

        List<Wish> Roll(GameState st, long day, Func<double> rolls) => Wishes.Roll(defs, book, st, day, PlayedBy(day), rolls);

        static double PlayedBy(long day) => Math.Max(0L, day - Day + 1) * Wishes.DayPlaySeconds;

        Wish Give(Rabbit r, WishKind kind, string station = null, long friend = 0)
        {
            var w = new Wish { Rabbit = r.Id, Kind = kind, Station = station, Friend = friend, Day = Day };
            Wishes.RecordOf(s).Open.Add(w);
            return w;
        }

        [Test]
        public void One_Wish_A_Day_Only_From_Rabbits_With_Two_Hearts_And_A_Clock_Turned_Back_Gives_None()
        {
            Assert.AreEqual(1, Wishes.PerDay);
            Assert.AreEqual(2, Wishes.FromHearts);
            Rabbit cold = Friend("Lạnh", 1);
            Rabbit warmA = Friend("Ấm A", 2);
            Rabbit warmB = Friend("Ấm B", 4, "tho-me");
            Rabbit warmC = Friend("Ấm C", 7);
            for (int i = 0; i < 20; i++)
            {
                double r = i / 20d;
                Roll(s, Day, Rolls(r, 0.9, r));
            }
            IReadOnlyList<Wish> open = Wishes.Open(s);
            Assert.AreEqual(Wishes.PerDay, open.Count, "one a day, however often it is asked");
            Assert.IsFalse(open.Any(w => w.Rabbit == cold.Id), "one heart is not enough");
            Assert.AreEqual(Wishes.PerDay, s.Wishes.Today);

            Wishes.RecordOf(s).Open.Clear();
            Assert.IsEmpty(Roll(s, Day, Rolls(0.3)), "granting them does not bring more today");
            Assert.IsEmpty(Roll(s, Day - 1, Rolls(0.3)), "nor does a clock turned back");
            Assert.IsEmpty(Roll(s, Day - 30, Rolls(0.3)));
            Assert.AreEqual(Day, s.Wishes.Day);

            Assert.AreEqual(Wishes.PerDay, Roll(s, Day + 1, Rolls(0.5, 0.9, 0.5)).Count, "the next day brings one more");
            Assert.AreEqual(Wishes.PerDay, Roll(s, Day + 2, Rolls(0.5, 0.9, 0.5)).Count);
            Assert.AreEqual(Wishes.MaxOpen, Wishes.Open(s).Select(w => w.Rabbit).Distinct().Count(), "one wish per rabbit");
            Assert.IsTrue(Wishes.Open(s).All(w => w.Rabbit != cold.Id));
        }

        [Test]
        public void A_Wish_Left_Overnight_Stays_And_Only_Keeps_New_Ones_Away()
        {
            Friend("A", 3);
            Friend("B", 3);
            Friend("C", 3);
            Assert.AreEqual(Wishes.PerDay, Roll(s, Day, Rolls(0.1, 0.9, 0.1)).Count);
            Assert.AreEqual(Wishes.PerDay, Roll(s, Day + 1, Rolls(0.1, 0.9, 0.1)).Count);
            Assert.AreEqual(Wishes.MaxOpen, Wishes.Open(s).Count);
            List<long> first = Wishes.Open(s).Select(w => w.Rabbit).ToList();
            Assert.IsEmpty(Roll(s, Day + 3, Rolls(0.5)), "both left over: nothing new, nothing lost");
            CollectionAssert.AreEqual(first, Wishes.Open(s).Select(w => w.Rabbit).ToList());

            Wishes.RecordOf(s).Open.RemoveAt(0);
            Assert.AreEqual(1, Roll(s, Day + 3, Rolls(0.5, 0.9, 0.5)).Count, "one slot free: one new");
            Assert.AreEqual(Wishes.MaxOpen, Wishes.Open(s).Count);
        }

        [Test]
        public void Nobody_With_Two_Hearts_Means_No_Wish_And_The_Day_Is_Not_Used_Up()
        {
            Friend("Mới", 1);
            Assert.IsEmpty(Roll(s, Day, Rolls(0.5)));
            Assert.AreEqual(0, s.Wishes.Today);
            Rabbit warm = Friend("Ấm", 2);
            Assert.AreEqual(1, Roll(s, Day, Rolls(0.5, 0.9, 0.5)).Count, "later the same day, once someone is warm");
            Assert.AreEqual(warm.Id, Wishes.Open(s)[0].Rabbit);
        }

        [Test]
        public void The_Personality_Picks_Its_Own_Kind_Most_Of_The_Time_And_Never_An_Impossible_One()
        {
            Rabbit sweet = Friend("Ngọt", 3);
            Wish own = Wishes.Make(defs, book, s, sweet, Day, Rolls(0.1, 0.1));
            Assert.AreEqual(WishKind.Station, own.Kind, "a sweet tooth wants its favourite station");
            Assert.AreEqual("jam", own.Station);

            Rabbit hungry = Friend("Đói", 3, "tho-me");
            Assert.AreEqual(WishKind.Fish, Wishes.Make(defs, book, s, hungry, Day, Rolls(0.1, 0.1)).Kind);

            Rabbits.Assign(s, sweet.Id, 2);
            s.GardenXp = 0;
            s.RestSpots = 0;
            Assert.IsFalse(Wishes.Possible(defs, book, s, sweet, WishKind.Station), "already at its favourite");
            Assert.IsFalse(Wishes.Possible(defs, book, s, sweet, WishKind.Hat), "no hat to wear");
            Assert.IsTrue(Wishes.Possible(defs, book, s, sweet, WishKind.Fish), "the pond is open from the first level");
            Assert.IsFalse(Wishes.Possible(defs, book, s, sweet, WishKind.MiniGame), "no small game is open");
            Assert.IsFalse(Wishes.Possible(defs, book, s, sweet, WishKind.RestBeside), "no bench for two");
            Assert.IsTrue(Wishes.Possible(defs, book, s, sweet, WishKind.Pets));
            for (int i = 0; i < 10; i++)
            {
                WishKind kind = Wishes.Make(defs, book, s, sweet, Day, Rolls(i / 10d, i / 10d)).Kind;
                Assert.IsTrue(kind == WishKind.Pets || kind == WishKind.Fish, kind + " cannot be done here");
            }

            Rabbit stranger = Friend("Lạ", 3, "tho-cup");
            Assert.AreEqual(WishKind.Station, Wishes.OwnKind(book, stranger), "with no personality it goes by trade");
            Assert.AreEqual(1, Wishes.StationFor(defs, book, s, stranger), "the station of its trade");
        }

        [Test]
        public void Each_Kind_Is_Done_By_Its_Own_Act_And_Gives_Its_Bond_Points()
        {
            Assert.AreEqual(5, Wishes.BondPoints);
            Rabbit r = Friend("Bé", 3);
            Rabbit pal = Friend("Bạn", 3);
            int Bond() => r.Affection;

            Give(r, WishKind.Station, "jam");
            Assert.IsEmpty(Wishes.Check(defs, s), "nothing done yet");
            Rabbits.Assign(s, r.Id, 0);
            Assert.IsEmpty(Wishes.Check(defs, s), "the wrong station");
            int before = Bond();
            Rabbits.Assign(s, r.Id, 2);
            List<WishGrant> done = Wishes.Check(defs, s);
            Assert.AreEqual(1, done.Count, "placed at the station it wished for");
            Assert.AreEqual(WishKind.Station, done[0].Wish.Kind);
            Assert.AreEqual(before + Wishes.BondPoints, Bond());
            Assert.IsNull(Wishes.Of(s, r.Id));

            ItemDef hat = new ItemDef { Id = "non", Name = "Nón", Slot = ItemSlot.Hat, Effect = ItemEffect.None };
            ItemDef charm = new ItemDef { Id = "bua", Name = "Bùa", Slot = ItemSlot.Charm, Effect = ItemEffect.None };
            Give(r, WishKind.Hat);
            Items.Equip(s, Items.Grant(s, charm, 0).Id, r.Id);
            Assert.IsEmpty(Wishes.Check(defs, s), "a charm is not a hat");
            before = Bond();
            Items.Equip(s, Items.Grant(s, hat, 0).Id, r.Id);
            Assert.AreEqual(WishKind.Hat, Wishes.Check(defs, s).Single().Wish.Kind, "any hat at all");
            Assert.AreEqual(before + Wishes.BondPoints, Bond());

            Give(r, WishKind.Fish);
            Assert.IsEmpty(Wishes.NoteFed(defs, s, r.Id, 0, true), "the smallest fish is not enough");
            Assert.IsEmpty(Wishes.NoteFed(defs, s, pal.Id, 3, true), "a fish for someone else");
            Assert.IsEmpty(Wishes.NoteFed(defs, s, r.Id, 3, false), "a fish it did not eat");
            before = Bond();
            Assert.AreEqual(WishKind.Fish, Wishes.NoteFed(defs, s, r.Id, Wishes.FishFrom, true).Single().Wish.Kind, "a fish of the second kind or better");
            Assert.AreEqual(before + Wishes.BondPoints, Bond());

            Give(r, WishKind.Pets);
            Assert.IsEmpty(Wishes.NotePet(defs, s, r.Id, Day));
            Assert.IsEmpty(Wishes.NotePet(defs, s, r.Id, Day));
            Assert.IsEmpty(Wishes.NotePet(defs, s, pal.Id, Day), "petting someone else does not count");
            Assert.IsEmpty(Wishes.NotePet(defs, s, r.Id, Day + 1), "three in one day: yesterday's two start over");
            Assert.IsEmpty(Wishes.NotePet(defs, s, r.Id, Day + 1));
            before = Bond();
            Assert.AreEqual(WishKind.Pets, Wishes.NotePet(defs, s, r.Id, Day + 1).Single().Wish.Kind, "the third stroke of the day");
            Assert.AreEqual(before + Wishes.BondPoints, Bond());

            s.RestSpots = 2;
            Rabbits.Assign(s, r.Id, -1);
            Rabbits.Assign(s, pal.Id, 0);
            Give(r, WishKind.RestBeside, null, pal.Id);
            Assert.IsEmpty(Wishes.Check(defs, s), "its friend is still at work");
            before = Bond();
            Rabbits.Assign(s, pal.Id, -1);
            Assert.AreEqual(WishKind.RestBeside, Wishes.Check(defs, s).Single().Wish.Kind, "both on the bench");
            Assert.AreEqual(before + Wishes.BondPoints, Bond());

            Give(r, WishKind.MiniGame);
            before = Bond();
            Assert.AreEqual(WishKind.MiniGame, Wishes.NoteMiniGame(defs, s).Single().Wish.Kind, "one round of a small game");
            Assert.AreEqual(before + Wishes.BondPoints, Bond());

            Assert.AreEqual(6, Wishes.GrantedWith(s, r.Id));
            Assert.AreEqual(6L, s.Wishes.Granted);
            Assert.AreEqual(6, Wishes.Kinds);
        }

        [Test]
        public void A_Wish_Already_Met_Is_Never_Made()
        {
            Rabbit r = Friend("Bé", 3);
            Rabbits.Assign(s, r.Id, 2);
            ItemDef hat = new ItemDef { Id = "non", Name = "Nón", Slot = ItemSlot.Hat, Effect = ItemEffect.None };
            Items.Equip(s, Items.Grant(s, hat, 0).Id, r.Id);
            for (int i = 0; i < 40; i++)
            {
                Wish w = Wishes.Make(defs, book, s, r, Day, Rolls(i / 40d, (i * 7 % 40) / 40d, (i * 3 % 40) / 40d));
                Assert.IsNotNull(w);
                Wishes.RecordOf(s).Open.Add(w);
                Assert.IsEmpty(Wishes.Check(defs, s), w.Kind + " was done the moment it was made");
                Wishes.RecordOf(s).Open.Clear();
            }
        }

        [Test]
        public void A_Rabbit_Merged_Away_Takes_Its_Wish_With_It_But_Its_Memories_Go_On()
        {
            Rabbit a = Friend("A", 3), b = Friend("B", 2), c = Friend("C", 2);
            Give(a, WishKind.Pets);
            Give(b, WishKind.RestBeside, null, c.Id);
            WishMemory memory = new WishMemory { Rabbit = a.Id, Granted = 4, Stories = 1 };
            Wishes.RecordOf(s).Memories.Add(memory);
            var before = new HashSet<long>(s.Rabbits.Select(r => r.Id));
            Rabbit merged = Rabbits.Merge(s, 0);
            Assert.IsNotNull(merged);
            List<long> gone = before.Where(id => Rabbits.Find(s, id) == null).ToList();
            Wishes.Carry(s, gone, merged.Id);
            Assert.IsEmpty(Wishes.Check(defs, s));
            Assert.IsEmpty(Wishes.Open(s), "the merged rabbits' wishes went with them");
            Assert.AreEqual(4, Wishes.GrantedWith(s, merged.Id), "and its memories came along");
            Assert.AreEqual(1, Wishes.StoriesWith(s, merged.Id));
            Assert.IsNull(Wishes.MemoryOf(s, a.Id));
        }

        [Test]
        public void A_Friend_That_Is_Gone_Takes_The_Bench_Wish_With_It()
        {
            Rabbit a = Friend("A", 3), b = Friend("B", 2);
            Give(a, WishKind.RestBeside, null, b.Id);
            s.Rabbits.Remove(b);
            Assert.IsEmpty(Wishes.Check(defs, s));
            Assert.IsNull(Wishes.Of(s, a.Id));
        }

        [Test]
        public void The_Third_Sixth_And_Tenth_Wish_With_The_Same_Rabbit_Open_A_Story_Exactly_Once()
        {
            CollectionAssert.AreEqual(new[] { 3, 6, 10 }, Wishes.StoryAt);
            Rabbit r = Friend("Bé", 3);
            Rabbit other = Friend("Khác", 3);
            var opened = new List<int>();
            for (int n = 1; n <= 14; n++)
            {
                Give(r, WishKind.MiniGame);
                WishGrant g = Wishes.NoteMiniGame(defs, s).Single();
                Assert.AreEqual(n, g.Granted);
                if (g.StoryUnlocked) opened.Add(n * 10 + g.Story);
                if (n == 2)
                {
                    Give(other, WishKind.MiniGame);
                    Assert.IsFalse(Wishes.NoteMiniGame(defs, s).Single().StoryUnlocked, "another rabbit's wishes do not count");
                }
            }
            CollectionAssert.AreEqual(new[] { 30, 61, 102 }, opened, "story 0 on the 3rd, 1 on the 6th, 2 on the 10th, nothing after");
            Assert.AreEqual(3, Wishes.StoriesWith(s, r.Id));
            Assert.AreEqual(0, Wishes.StoriesWith(s, other.Id));
        }

        [Test]
        public void The_Save_Keeps_The_Wishes_The_Counts_And_The_Stories()
        {
            Rabbit a = Friend("A", 3), b = Friend("B", 3);
            Give(a, WishKind.Station, "jam");
            Wish pets = Give(b, WishKind.Pets);
            pets.Count = 2;
            pets.CountDay = Day;
            Wishes.RecordOf(s).Memories.Add(new WishMemory { Rabbit = a.Id, Granted = 7, Stories = 2 });
            Wishes.RecordOf(s).Day = Day;
            Wishes.RecordOf(s).Today = Wishes.PerDay;
            Wishes.RecordOf(s).Granted = 9;

            string json = SaveCodec.Encode(defs, s);
            GameState back = SaveCodec.Decode(defs, json).State;
            Assert.AreEqual(2, back.Wishes.Open.Count);
            Assert.AreEqual(WishKind.Station, Wishes.Of(back, a.Id).Kind);
            Assert.AreEqual("jam", Wishes.Of(back, a.Id).Station);
            Assert.AreEqual(2, Wishes.Of(back, b.Id).Count);
            Assert.AreEqual(Day, Wishes.Of(back, b.Id).CountDay);
            Assert.AreEqual(Day, Wishes.Of(back, b.Id).Day);
            Assert.AreEqual(7, Wishes.GrantedWith(back, a.Id));
            Assert.AreEqual(2, Wishes.StoriesWith(back, a.Id));
            Assert.AreEqual(Day, back.Wishes.Day);
            Assert.AreEqual(Wishes.PerDay, back.Wishes.Today);
            Assert.AreEqual(9L, back.Wishes.Granted);
            Assert.IsEmpty(Roll(back, Day, Rolls(0.5)), "loading does not bring the day's wishes back");

            GameState old = SaveCodec.Decode(defs, json.Replace("\"wishes\"", "\"somethingElse\"")).State;
            Assert.IsEmpty(old.Wishes.Open, "an old save has no wishes");
            Assert.AreEqual(-1L, old.Wishes.Day);

            string wild = json.Replace("\"granted\":7,\"stories\":2", "\"granted\":7,\"stories\":99").Replace("\"today\":" + Wishes.PerDay, "\"today\":50");
            GameState clamped = SaveCodec.Decode(defs, wild).State;
            Assert.AreEqual(2, Wishes.StoriesWith(clamped, a.Id), "no more stories than wishes granted allow");
            Assert.AreEqual(Wishes.PerDay, clamped.Wishes.Today);

            s.Rabbits.Remove(a);
            GameState lost = SaveCodec.Decode(defs, SaveCodec.Encode(defs, s)).State;
            Assert.IsNull(Wishes.Of(lost, a.Id), "a wish from a rabbit not in the save is dropped");
            Assert.IsNotNull(Wishes.Of(lost, b.Id));
        }

        [Test]
        public void Shown_And_Done_Are_Logged_With_The_Kind_The_Temper_And_The_Story()
        {
            Rabbit r = Friend("Bé", 3);
            var mem = new MemoryAnalytics();
            Wish wish = Give(r, WishKind.RestBeside);
            mem.LogWishShown(wish, Personality.Sleepy, 3);
            MemoryAnalytics.Event shown = mem.Last(AnalyticsEvents.WishShown);
            Assert.AreEqual("wish_shown", shown.Name);
            Assert.AreEqual("rest_beside", shown[AnalyticsEvents.Kind].Text);
            Assert.AreEqual("sleepy", shown[AnalyticsEvents.Temper].Text);
            Assert.AreEqual(3L, shown[AnalyticsEvents.Hearts].Number);

            Wishes.RecordOf(s).Memories.Add(new WishMemory { Rabbit = r.Id, Granted = 2 });
            Wishes.RecordOf(s).Open.Clear();
            Give(r, WishKind.MiniGame);
            WishGrant grant = Wishes.NoteMiniGame(defs, s).Single();
            mem.LogWishDone(grant, Personality.Curious, Day + 2);
            MemoryAnalytics.Event done = mem.Last(AnalyticsEvents.WishDone);
            Assert.AreEqual("wish_done", done.Name);
            Assert.AreEqual("minigame", done[AnalyticsEvents.Kind].Text);
            Assert.AreEqual("curious", done[AnalyticsEvents.Temper].Text);
            Assert.AreEqual(3L, done[AnalyticsEvents.Count].Number);
            Assert.AreEqual(0L, done[AnalyticsEvents.Story].Number, "the third wish opened the first story");
            Assert.AreEqual(2L, done[AnalyticsEvents.Days].Number, "two days after it was made");
            CollectionAssert.Contains(AnalyticsEvents.All, AnalyticsEvents.WishShown);
            CollectionAssert.Contains(AnalyticsEvents.All, AnalyticsEvents.WishDone);
            foreach (WishKind k in System.Enum.GetValues(typeof(WishKind))) StringAssert.IsMatch("^[a-z_]+$", AnalyticsEvents.WishKindName(k));
            Assert.AreEqual(Wishes.Kinds, System.Enum.GetValues(typeof(WishKind)).Cast<WishKind>().Select(AnalyticsEvents.WishKindName).Distinct().Count());
        }

        [Test]
        public void Every_Line_Key_Is_Named_For_Each_Kind_And_Personality()
        {
            List<string> keys = Wishes.AllKeys.ToList();
            Assert.AreEqual(Wishes.Kinds + 8 * (1 + Wishes.Stories), keys.Count);
            Assert.AreEqual(keys.Count, keys.Distinct().Count());
            Assert.Contains("wish.ask.Station", keys);
            Assert.Contains("wish.thanks.Shy", keys);
            Assert.Contains("wish.story.Hungry.2", keys);
        }

        [Test]
        public void Moving_The_Clock_Forward_Again_And_Again_Brings_One_Day_Of_Wishes_For_Each_Ten_Minutes_Played()
        {
            Friend("A", 3);
            Friend("B", 3);
            Friend("C", 3);
            Friend("D", 3);
            double played = Wishes.DayPlaySeconds;
            int made = 0;
            for (int jump = 0; jump < 30; jump++)
            {
                made += Wishes.Roll(defs, book, s, Day + jump, played + jump, Rolls(0.5, 0.9, 0.5)).Count;
                Wishes.RecordOf(s).Open.Clear();
            }
            Assert.AreEqual(Wishes.PerDay, made, "thirty days moved forward in half a minute of play give one day of wishes, not thirty");
            Assert.AreEqual(Day, s.Wishes.Day, "the jumped days are not taken as wish days");

            Assert.IsEmpty(Wishes.Roll(defs, book, s, Day - 5, played + 30, Rolls(0.5)), "a clock turned back gives none");
            Assert.IsEmpty(Wishes.Roll(defs, book, s, Day + 60, played + 40, Rolls(0.5)), "nor does a clock turned forward again");

            s.PlaySeconds = played + 50;
            GameState back = SaveCodec.Decode(defs, SaveCodec.Encode(defs, s)).State;
            Assert.AreEqual(played, back.Wishes.PlayMark, "the play mark is saved, so closing the game does not open the next wish day");
            Assert.IsEmpty(Wishes.Roll(defs, book, back, Day + 61, played + 50, Rolls(0.5)));

            Assert.AreEqual(Wishes.PerDay, Wishes.Roll(defs, book, back, Day + 61, played + Wishes.DayPlaySeconds, Rolls(0.5, 0.9, 0.5)).Count,
                "ten minutes of real play later the next wish day comes");
        }

        [Test]
        public void Ten_Minutes_Of_Play_A_Day_Brings_Every_Days_Wishes()
        {
            Friend("A", 3);
            Friend("B", 3);
            Friend("C", 3);
            int made = 0;
            for (int day = 0; day < 7; day++)
            {
                made += Wishes.Roll(defs, book, s, Day + day, (day + 1) * Wishes.DayPlaySeconds, Rolls(0.5, 0.9, 0.5)).Count;
                Wishes.RecordOf(s).Open.Clear();
            }
            Assert.AreEqual(7 * Wishes.PerDay, made);
            Assert.IsFalse(Wishes.CanRoll(s, Day + 7, 7 * Wishes.DayPlaySeconds + 1), "a new day with too little play since the last wish day waits");
            Assert.IsTrue(Wishes.CanRoll(s, Day + 7, 8 * Wishes.DayPlaySeconds));
        }

        [Test]
        public void The_Own_Kind_Comes_Six_Times_In_Ten_When_Another_Kind_Is_Possible()
        {
            Rabbit sweet = Friend("Ngọt", 3);
            const int Tries = 1000;
            int own = 0;
            var others = new HashSet<WishKind>();
            for (int i = 0; i < Tries; i++)
            {
                double u = (i + 0.5d) / Tries;
                Wish w = Wishes.Make(defs, book, s, sweet, Day, Rolls(u, u));
                if (w.Kind == WishKind.Station) own++;
                else others.Add(w.Kind);
                if (u >= Wishes.OwnKindChance) Assert.AreNotEqual(WishKind.Station, w.Kind, "a roll above the chance never falls back to the own kind");
            }
            Assert.AreEqual(Wishes.OwnKindChance, own / (double)Tries, 1e-9);
            Assert.Greater(others.Count, 1, "the other kinds share the rest");
        }
    }
}
