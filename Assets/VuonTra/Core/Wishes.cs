using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace VuonTra.Core
{
    public enum WishKind
    {
        Station,
        Hat,
        Fish,
        Pets,
        RestBeside,
        MiniGame
    }

    public sealed class Wish
    {
        public long Rabbit;
        public WishKind Kind;
        public string Station;
        public long Friend;
        public int Count;
        public long CountDay = -1;
        public long Day = -1;
    }

    public sealed class WishMemory
    {
        public long Rabbit;
        public int Granted;
        public int Stories;
    }

    public sealed class WishRecord
    {
        public List<Wish> Open = new List<Wish>();
        public List<WishMemory> Memories = new List<WishMemory>();
        public long Day = -1;
        public int Today;
        public long Granted;
        public double PlayMark;
    }

    public struct WishGrant
    {
        public Wish Wish;
        public BondStep Bond;
        public int Granted;
        public int Story;
        public bool StoryUnlocked => Story >= 0;
    }

    public static class Wishes
    {
        public const int PerDay = 2;
        public const int MaxOpen = 2;
        public const int FromHearts = 2;
        public const int BondPoints = 30;
        public const int PetsWanted = 3;
        public const int FishFrom = 1;
        public const double OwnKindChance = 0.6;
        public const double DayPlaySeconds = 10d * 60d;
        public static readonly int[] StoryAt = { 3, 6, 10 };
        public static int Stories => StoryAt.Length;
        public static int Kinds => Enum.GetValues(typeof(WishKind)).Length;

        public static WishRecord RecordOf(GameState s)
        {
            if (s.Wishes == null) s.Wishes = new WishRecord();
            return s.Wishes;
        }

        public static IReadOnlyList<Wish> Open(GameState s) => RecordOf(s).Open;

        public static Wish Of(GameState s, long rabbitId)
        {
            foreach (Wish w in RecordOf(s).Open)
                if (w.Rabbit == rabbitId) return w;
            return null;
        }

        public static WishMemory MemoryOf(GameState s, long rabbitId)
        {
            foreach (WishMemory m in RecordOf(s).Memories)
                if (m.Rabbit == rabbitId) return m;
            return null;
        }

        public static int GrantedWith(GameState s, long rabbitId) => MemoryOf(s, rabbitId)?.Granted ?? 0;

        public static int StoriesWith(GameState s, long rabbitId) => MemoryOf(s, rabbitId)?.Stories ?? 0;

        public static int StoriesFor(int granted)
        {
            int n = 0;
            while (n < StoryAt.Length && granted >= StoryAt[n]) n++;
            return n;
        }

        public static WishKind OwnKind(Personality p)
        {
            switch (p)
            {
                case Personality.Sleepy: return WishKind.RestBeside;
                case Personality.Curious: return WishKind.MiniGame;
                case Personality.SweetTooth: return WishKind.Station;
                case Personality.Shy: return WishKind.Pets;
                case Personality.Singer: return WishKind.Hat;
                case Personality.Tidy: return WishKind.Station;
                case Personality.Dreamy: return WishKind.RestBeside;
                default: return WishKind.Fish;
            }
        }

        public static WishKind OwnKind(PersonalityBook book, Rabbit r)
            => book != null && r != null && book.TryGet(Rabbits.KindOf(r), out Liking like) ? OwnKind(like.Personality) : WishKind.Station;

        public static Personality TemperOf(PersonalityBook book, Rabbit r)
        {
            if (book != null && r != null && book.TryGet(Rabbits.KindOf(r), out Liking like)) return like.Personality;
            int trade = r == null ? 0 : (int)Rabbits.TradeOf(r);
            Personality[] all = (Personality[])Enum.GetValues(typeof(Personality));
            return all[Math.Abs(trade) % all.Length];
        }

        public static string AskKey(WishKind kind) => "wish.ask." + kind;

        public static string ThanksKey(Personality p) => "wish.thanks." + p;

        public static string StoryKey(Personality p, int story) => "wish.story." + p + "." + story;

        public static IEnumerable<string> AllKeys
        {
            get
            {
                foreach (WishKind k in (WishKind[])Enum.GetValues(typeof(WishKind))) yield return AskKey(k);
                foreach (Personality p in Personalities.All)
                {
                    yield return ThanksKey(p);
                    for (int i = 0; i < Stories; i++) yield return StoryKey(p, i);
                }
            }
        }

        public static bool CanRoll(GameState s, long day, double played)
        {
            WishRecord rec = RecordOf(s);
            int today = NewDay(rec, day, played) ? 0 : rec.Today;
            return today < PerDay && rec.Open.Count < MaxOpen;
        }

        public static bool NewDay(WishRecord rec, long day, double played)
        {
            if (day <= rec.Day) return false;
            if (rec.Day < 0) return true;
            return Sane(played) - rec.PlayMark >= DayPlaySeconds;
        }

        static double Sane(double v) => double.IsNaN(v) || double.IsInfinity(v) ? 0d : Math.Max(0d, v);

        public static List<Rabbit> Candidates(GameState s)
        {
            var list = new List<Rabbit>();
            foreach (Rabbit r in s.Rabbits)
                if (Rabbits.HeartsOf(r) >= FromHearts && Of(s, r.Id) == null) list.Add(r);
            return list;
        }

        public static List<Wish> Roll(IReadOnlyList<StationDef> defs, PersonalityBook book, GameState s, long day, double played, Func<double> roll)
        {
            var made = new List<Wish>();
            WishRecord rec = RecordOf(s);
            if (Sane(played) < rec.PlayMark) rec.PlayMark = Sane(played);
            if (NewDay(rec, day, played))
            {
                rec.Day = day;
                rec.Today = 0;
                rec.PlayMark = Sane(played);
            }
            while (rec.Today < PerDay && rec.Open.Count < MaxOpen)
            {
                List<Rabbit> can = Candidates(s);
                Wish wish = null;
                while (wish == null && can.Count > 0)
                {
                    Rabbit r = can[Pick(can.Count, roll)];
                    can.Remove(r);
                    wish = Make(defs, book, s, r, day, roll);
                }
                if (wish == null) break;
                rec.Open.Add(wish);
                rec.Today++;
                made.Add(wish);
            }
            return made;
        }

        static int Pick(int count, Func<double> roll)
        {
            double r = roll != null ? roll() : 0.5d;
            if (double.IsNaN(r)) r = 0.5d;
            return Math.Max(0, Math.Min(count - 1, (int)(Math.Max(0d, r) * count)));
        }

        public static Wish Make(IReadOnlyList<StationDef> defs, PersonalityBook book, GameState s, Rabbit r, long day, Func<double> roll)
        {
            var kinds = new List<WishKind>();
            foreach (WishKind k in (WishKind[])Enum.GetValues(typeof(WishKind)))
                if (Possible(defs, book, s, r, k)) kinds.Add(k);
            if (kinds.Count == 0) return null;
            WishKind own = OwnKind(book, r);
            WishKind kind;
            if (!kinds.Contains(own)) kind = kinds[Pick(kinds.Count, roll)];
            else if (kinds.Count == 1) kind = own;
            else
            {
                double chance = roll != null ? roll() : 0.5d;
                kinds.Remove(own);
                kind = chance < OwnKindChance ? own : kinds[Pick(kinds.Count, roll)];
            }
            var wish = new Wish { Rabbit = r.Id, Kind = kind, Day = day };
            if (kind == WishKind.Station) wish.Station = defs[StationFor(defs, book, s, r)].Id;
            if (kind == WishKind.RestBeside)
            {
                List<Rabbit> friends = Friends(s, r);
                wish.Friend = friends[Pick(friends.Count, roll)].Id;
            }
            return wish;
        }

        public static bool Possible(IReadOnlyList<StationDef> defs, PersonalityBook book, GameState s, Rabbit r, WishKind kind)
        {
            if (r == null) return false;
            switch (kind)
            {
                case WishKind.Station:
                {
                    int at = StationFor(defs, book, s, r);
                    return at >= 0 && r.Station != at;
                }
                case WishKind.Hat:
                    return OwnsHat(s) && Items.Worn(s, r.Id, ItemSlot.Hat) == null;
                case WishKind.Fish:
                    return Fishing.Unlocked(s);
                case WishKind.Pets:
                    return true;
                case WishKind.RestBeside:
                    return Math.Min(RestSpots.Max, s.RestSpots) >= 2 && Friends(s, r).Count > 0;
                case WishKind.MiniGame:
                    return Pounding.Unlocked(s) || Leaves.Unlocked(s) || Fireflies.Unlocked(s);
                default:
                    return false;
            }
        }

        static List<Rabbit> Friends(GameState s, Rabbit r)
        {
            bool seated = RestSpots.IsSeated(s, r);
            var list = new List<Rabbit>();
            foreach (Rabbit other in s.Rabbits)
                if (other.Id != r.Id && !(seated && RestSpots.IsSeated(s, other))) list.Add(other);
            return list;
        }

        static bool OwnsHat(GameState s)
        {
            foreach (Item item in s.Items)
                if (item.Slot == ItemSlot.Hat) return true;
            return false;
        }

        public static int StationFor(IReadOnlyList<StationDef> defs, PersonalityBook book, GameState s, Rabbit r)
        {
            if (defs == null || r == null) return -1;
            if (book != null && book.TryGet(Rabbits.KindOf(r), out Liking like))
            {
                for (int i = 0; i < defs.Count && i < s.Levels.Length; i++)
                    if (defs[i].Id == like.Favourite) return s.Levels[i] > 0 && !Layout.IsStored(defs, s, i) ? i : -1;
                return -1;
            }
            List<int> suited = Rabbits.SuitedStations(defs, s, r);
            return suited.Count > 0 ? suited[0] : -1;
        }

        static int IndexOf(IReadOnlyList<StationDef> defs, string id)
        {
            if (defs == null || id == null) return -1;
            for (int i = 0; i < defs.Count; i++)
                if (defs[i].Id == id) return i;
            return -1;
        }

        public static bool Satisfied(IReadOnlyList<StationDef> defs, GameState s, Wish w)
        {
            Rabbit r = Rabbits.Find(s, w.Rabbit);
            if (r == null) return false;
            switch (w.Kind)
            {
                case WishKind.Station:
                {
                    int at = IndexOf(defs, w.Station);
                    return at >= 0 && r.Station == at;
                }
                case WishKind.Hat:
                    return Items.Worn(s, r.Id, ItemSlot.Hat) != null;
                case WishKind.RestBeside:
                {
                    Rabbit friend = Rabbits.Find(s, w.Friend);
                    return friend != null && RestSpots.IsSeated(s, r) && RestSpots.IsSeated(s, friend);
                }
                case WishKind.Pets:
                    return w.Count >= PetsWanted;
                default:
                    return false;
            }
        }

        public static int Prune(GameState s)
        {
            WishRecord rec = RecordOf(s);
            int gone = rec.Open.RemoveAll(w => Rabbits.Find(s, w.Rabbit) == null || (w.Kind == WishKind.RestBeside && Rabbits.Find(s, w.Friend) == null));
            rec.Memories.RemoveAll(m => Rabbits.Find(s, m.Rabbit) == null);
            return gone;
        }

        public static List<WishGrant> Check(IReadOnlyList<StationDef> defs, GameState s)
        {
            Prune(s);
            var done = new List<WishGrant>();
            WishRecord rec = RecordOf(s);
            for (int i = rec.Open.Count - 1; i >= 0; i--)
                if (Satisfied(defs, s, rec.Open[i])) done.Add(Grant(s, rec.Open[i]));
            done.Reverse();
            return done;
        }

        public static List<WishGrant> NotePet(IReadOnlyList<StationDef> defs, GameState s, long rabbitId, long day)
        {
            Wish w = Of(s, rabbitId);
            if (w != null && w.Kind == WishKind.Pets)
            {
                if (day != w.CountDay)
                {
                    w.CountDay = day;
                    w.Count = 0;
                }
                w.Count++;
            }
            return Check(defs, s);
        }

        public static List<WishGrant> NoteFed(IReadOnlyList<StationDef> defs, GameState s, long rabbitId, int fish, bool fed)
        {
            var done = new List<WishGrant>();
            Wish w = Of(s, rabbitId);
            if (fed && w != null && w.Kind == WishKind.Fish && fish >= FishFrom) done.Add(Grant(s, w));
            done.AddRange(Check(defs, s));
            return done;
        }

        public static List<WishGrant> NoteMiniGame(IReadOnlyList<StationDef> defs, GameState s)
        {
            var done = new List<WishGrant>();
            foreach (Wish w in new List<Wish>(RecordOf(s).Open))
                if (w.Kind == WishKind.MiniGame && Rabbits.Find(s, w.Rabbit) != null) done.Add(Grant(s, w));
            done.AddRange(Check(defs, s));
            return done;
        }

        static WishGrant Grant(GameState s, Wish w)
        {
            WishRecord rec = RecordOf(s);
            rec.Open.Remove(w);
            rec.Granted++;
            WishMemory memory = MemoryOf(s, w.Rabbit);
            if (memory == null)
            {
                memory = new WishMemory { Rabbit = w.Rabbit };
                rec.Memories.Add(memory);
            }
            memory.Granted++;
            var grant = new WishGrant { Wish = w, Granted = memory.Granted, Story = -1 };
            int stories = StoriesFor(memory.Granted);
            if (stories > memory.Stories)
            {
                grant.Story = stories - 1;
                memory.Stories = stories;
            }
            grant.Bond = Rabbits.AddBond(s, Rabbits.Find(s, w.Rabbit), BondPoints);
            return grant;
        }

        public static void Carry(GameState s, IEnumerable<long> from, long to)
        {
            if (from == null || Rabbits.Find(s, to) == null) return;
            WishRecord rec = RecordOf(s);
            int granted = 0, stories = 0;
            foreach (long id in from)
            {
                WishMemory m = MemoryOf(s, id);
                if (m == null) continue;
                granted = Math.Max(granted, m.Granted);
                stories = Math.Max(stories, m.Stories);
                rec.Memories.Remove(m);
            }
            if (granted <= 0) return;
            WishMemory into = MemoryOf(s, to);
            if (into == null) rec.Memories.Add(new WishMemory { Rabbit = to, Granted = granted, Stories = stories });
            else
            {
                into.Granted = Math.Max(into.Granted, granted);
                into.Stories = Math.Max(into.Stories, stories);
            }
        }

        public static void Write(StringBuilder sb, GameState s)
        {
            WishRecord rec = RecordOf(s);
            sb.Append(",\"wishes\":{\"day\":").Append(rec.Day.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"today\":").Append(rec.Today.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"granted\":").Append(rec.Granted.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"playMark\":").Append(Sane(rec.PlayMark).ToString("R", CultureInfo.InvariantCulture));
            sb.Append(",\"open\":[");
            for (int i = 0; i < rec.Open.Count; i++)
            {
                Wish w = rec.Open[i];
                if (i > 0) sb.Append(',');
                sb.Append("{\"rabbit\":").Append(w.Rabbit.ToString(CultureInfo.InvariantCulture));
                sb.Append(",\"kind\":").Append(SaveCodec.Quote(w.Kind.ToString()));
                if (w.Station != null) sb.Append(",\"station\":").Append(SaveCodec.Quote(w.Station));
                sb.Append(",\"friend\":").Append(w.Friend.ToString(CultureInfo.InvariantCulture));
                sb.Append(",\"count\":").Append(w.Count.ToString(CultureInfo.InvariantCulture));
                sb.Append(",\"countDay\":").Append(w.CountDay.ToString(CultureInfo.InvariantCulture));
                sb.Append(",\"made\":").Append(w.Day.ToString(CultureInfo.InvariantCulture));
                sb.Append('}');
            }
            sb.Append("],\"memories\":[");
            for (int i = 0; i < rec.Memories.Count; i++)
            {
                WishMemory m = rec.Memories[i];
                if (i > 0) sb.Append(',');
                sb.Append("{\"rabbit\":").Append(m.Rabbit.ToString(CultureInfo.InvariantCulture));
                sb.Append(",\"granted\":").Append(m.Granted.ToString(CultureInfo.InvariantCulture));
                sb.Append(",\"stories\":").Append(m.Stories.ToString(CultureInfo.InvariantCulture));
                sb.Append('}');
            }
            sb.Append("]}");
        }

        public static void Read(IReadOnlyList<StationDef> defs, GameState s, Dictionary<string, object> root)
        {
            var rec = new WishRecord();
            s.Wishes = rec;
            if (root == null || !root.TryGetValue("wishes", out object obj) || !(obj is Dictionary<string, object> block)) return;
            rec.Day = SaveCodec.TryNumber(block, "day", out double day) ? Whole(day) : -1;
            rec.Today = (int)Math.Max(0, Math.Min(PerDay, Whole(Number(block, "today"))));
            rec.Granted = Math.Max(0L, Whole(Number(block, "granted")));
            rec.PlayMark = Math.Min(Sane(Number(block, "playMark")), Sane(s.PlaySeconds));
            if (block.TryGetValue("open", out object openObj) && openObj is List<object> open)
                foreach (object item in open)
                {
                    if (!(item is Dictionary<string, object> o) || rec.Open.Count >= MaxOpen) continue;
                    if (!o.TryGetValue("kind", out object kindObj) || !(kindObj is string kindText)
                        || !Enum.TryParse(kindText, out WishKind kind) || !Enum.IsDefined(typeof(WishKind), kind)) continue;
                    var w = new Wish
                    {
                        Rabbit = Whole(Number(o, "rabbit")),
                        Kind = kind,
                        Station = o.TryGetValue("station", out object st) ? st as string : null,
                        Friend = Whole(Number(o, "friend")),
                        Count = (int)Math.Max(0, Math.Min(PetsWanted, Whole(Number(o, "count")))),
                        CountDay = SaveCodec.TryNumber(o, "countDay", out double cd) ? Whole(cd) : -1,
                        Day = SaveCodec.TryNumber(o, "made", out double made) ? Whole(made) : -1,
                    };
                    if (Rabbits.Find(s, w.Rabbit) == null || Of(s, w.Rabbit) != null) continue;
                    if (w.Kind == WishKind.Station && IndexOf(defs, w.Station) < 0) continue;
                    if (w.Kind == WishKind.RestBeside && (w.Friend == w.Rabbit || Rabbits.Find(s, w.Friend) == null)) continue;
                    rec.Open.Add(w);
                }
            if (block.TryGetValue("memories", out object memObj) && memObj is List<object> memories)
                foreach (object item in memories)
                {
                    if (!(item is Dictionary<string, object> o)) continue;
                    long id = Whole(Number(o, "rabbit"));
                    if (Rabbits.Find(s, id) == null || MemoryOf(s, id) != null) continue;
                    int granted = (int)Math.Max(0, Math.Min(int.MaxValue, Whole(Number(o, "granted"))));
                    if (granted <= 0) continue;
                    int stories = (int)Math.Max(0, Math.Min(StoriesFor(granted), Whole(Number(o, "stories"))));
                    rec.Memories.Add(new WishMemory { Rabbit = id, Granted = granted, Stories = stories });
                }
        }

        static double Number(Dictionary<string, object> o, string key) => SaveCodec.TryNumber(o, key, out double v) ? v : 0d;

        static long Whole(double v)
        {
            if (double.IsNaN(v)) return 0L;
            if (v >= 9.2e18) return long.MaxValue;
            if (v <= -9.2e18) return long.MinValue;
            return (long)v;
        }
    }
}
