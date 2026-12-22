using System;
using System.Collections.Generic;

namespace VuonTra.Core
{
    public enum GoalKind { Tutorial, Newcomer, Station, Segment, AlbumSet, StationRank, Daily, Wish, GardenLevel, Rest }

    public enum GoalTap { None, FirstWeek, Station, Land, Album, Quests, Stations, Rabbit }

    public readonly struct Goal
    {
        public readonly GoalKind Kind;
        public readonly int Index;
        public readonly ExpandNeed Need;
        public readonly int Mark;
        public readonly bool Fallback;
        public readonly double Have, Target;

        public Goal(GoalKind kind, int index, int mark, double have, double target, ExpandNeed need = ExpandNeed.Nothing, bool fallback = false)
        {
            Kind = kind;
            Index = index;
            Mark = mark;
            Have = have;
            Target = target;
            Need = need;
            Fallback = fallback;
        }

        public double Share
        {
            get
            {
                if (!(Target > 0d)) return 1d;
                double share = Have / Target;
                if (double.IsNaN(share)) return 0d;
                return Math.Max(0d, Math.Min(1d, share));
            }
        }

        public bool SameAs(Goal other) => Kind == other.Kind && Index == other.Index && Need == other.Need && Mark == other.Mark && Fallback == other.Fallback;

        public string Key => NextGoal.KeyOf(this);

        public string KindName => NextGoal.KindNames[(int)Kind];

        public string Id => Kind == GoalKind.Segment ? KindName + "-" + Index + "-" + Need.ToString().ToLowerInvariant() : KindName + "-" + Index;

        public GoalTap Tap => NextGoal.TapOf(Kind);
    }

    public enum GoalChange { None, Shown, Done, Waiting }

    public sealed class GoalWatch
    {
        public const double HoldSeconds = 1.5;

        double _holdUntil = -1d;

        public Goal Current { get; private set; }
        public bool Any { get; private set; }
        public bool Holding => _holdUntil >= 0d;

        public GoalChange Note(Goal picked, bool currentReached, double now)
        {
            if (!Any)
            {
                Any = true;
                Current = picked;
                return GoalChange.Shown;
            }
            if (Holding)
            {
                if (now < _holdUntil) return GoalChange.Waiting;
                _holdUntil = -1d;
                Current = picked;
                return GoalChange.Shown;
            }
            if (picked.SameAs(Current))
            {
                Current = picked;
                return GoalChange.None;
            }
            if (currentReached)
            {
                Current = new Goal(Current.Kind, Current.Index, Current.Mark, Current.Target, Current.Target, Current.Need, Current.Fallback);
                _holdUntil = now + HoldSeconds;
                return GoalChange.Done;
            }
            Current = picked;
            return GoalChange.Shown;
        }

        public void Forget()
        {
            Any = false;
            _holdUntil = -1d;
        }
    }

    public static class NextGoal
    {
        public const double NearSeconds = 120d;

        internal static readonly string[] KindNames = { "tutorial", "newcomer", "station", "segment", "album", "rank", "daily", "wish", "level", "rest" };

        static readonly string[] NewcomerKeys = BuildNewcomerKeys();
        const string NewcomerFallbackKey = "newcomer.task.levels-30";

        static string[] BuildNewcomerKeys()
        {
            IReadOnlyList<NewcomerTask> all = Newcomer.All;
            var keys = new string[all.Count];
            for (int i = 0; i < keys.Length; i++) keys[i] = "newcomer.task." + all[i].Id;
            return keys;
        }

        public static Goal Pick(IReadOnlyList<StationDef> defs, IReadOnlyList<QuestDef> quests, GameState s, Modifiers m)
        {
            if (!Tutorial.IsDone(s)) return new Goal(GoalKind.Tutorial, s.TutorialStep, s.TutorialStep + 1, Math.Max(0, s.TutorialStep), Tutorial.Steps);
            if (TryNewcomer(defs, s, out Goal goal)) return goal;
            if (TryStation(defs, s, m, out goal)) return goal;
            if (TrySegment(defs, s, out goal)) return goal;
            if (TryAlbum(s, out goal)) return goal;
            if (TryRank(defs, s, out goal)) return goal;
            if (TryDaily(defs, quests, s, out goal)) return goal;
            if (TryWish(s, out goal)) return goal;
            return LevelOrRest(s);
        }

        static bool TryNewcomer(IReadOnlyList<StationDef> defs, GameState s, out Goal goal)
        {
            goal = default;
            if (!Newcomer.ShowPill(s)) return false;
            IReadOnlyList<NewcomerTask> all = Newcomer.All;
            int today = Newcomer.DayNow(s);
            int best = -1;
            bool bestClaimable = false;
            double bestShare = -1d;
            for (int i = 0; i < all.Count; i++)
            {
                NewcomerTask task = all[i];
                if (!Newcomer.DayOpen(s, task.Day) || Newcomer.IsClaimed(task, s)) continue;
                double target = Newcomer.TargetOf(task, s);
                double share = target > 0d ? Math.Min(1d, Newcomer.Progress(task, defs, s) / target) : 1d;
                bool claimable = share >= 1d;
                if (!claimable && task.Day != today) continue;
                if (best >= 0 && (bestClaimable && !claimable || bestClaimable == claimable && share <= bestShare)) continue;
                best = i;
                bestClaimable = claimable;
                bestShare = share;
            }
            if (best < 0) return false;
            NewcomerTask chosen = all[best];
            double need = Newcomer.TargetOf(chosen, s);
            goal = new Goal(GoalKind.Newcomer, best, (int)need, Math.Min(need, Newcomer.Progress(chosen, defs, s)), need, fallback: Newcomer.IsFallback(chosen, s));
            return true;
        }

        static bool TryStation(IReadOnlyList<StationDef> defs, GameState s, Modifiers m, out Goal goal)
        {
            goal = default;
            for (int i = 0; i < defs.Count && i < s.Levels.Length; i++)
            {
                if (s.Levels[i] > 0) continue;
                if (!Economy.CanUnlock(defs, s, i)) return false;
                BigNum cost = Economy.CostOfNext(defs[i], 0, 1);
                if (s.Coins < cost)
                {
                    BigNum soon = Economy.IncomePerSecond(defs, s) * (m.IncomeMultiplier * m.SpeedMultiplier * NearSeconds);
                    if (cost - s.Coins > soon) return false;
                }
                double target = cost.ToDouble();
                goal = new Goal(GoalKind.Station, i, i + 1, Math.Min(target, s.Coins.ToDouble()), target);
                return true;
            }
            return false;
        }

        static bool TrySegment(IReadOnlyList<StationDef> defs, GameState s, out Goal goal)
        {
            goal = default;
            MistSegment segment = Expansion.Next(defs, s);
            if (segment == null) return false;
            int number = segment.SegmentsAfter;
            ExpandNeed need = ExpandNeed.Nothing;
            double least = double.MaxValue, have = 0d, target = 0d;
            int mark = 0;
            Consider(ExpandNeed.Level, s.GardenXp, Garden.XpForLevel(segment.NeedLevel), segment.NeedLevel, Garden.Level(s) >= segment.NeedLevel,
                ref need, ref least, ref have, ref target, ref mark);
            Consider(ExpandNeed.Rabbits, s.Rabbits.Count, segment.NeedRabbits, segment.NeedRabbits, s.Rabbits.Count >= segment.NeedRabbits,
                ref need, ref least, ref have, ref target, ref mark);
            Consider(ExpandNeed.Kinds, s.SeenKinds.Count, segment.NeedKinds, segment.NeedKinds, s.SeenKinds.Count >= segment.NeedKinds,
                ref need, ref least, ref have, ref target, ref mark);
            long days = Seasons.DaysPlayed(s);
            Consider(ExpandNeed.Days, days, segment.NeedDays, segment.NeedDays, days >= segment.NeedDays,
                ref need, ref least, ref have, ref target, ref mark);
            if (need == ExpandNeed.Nothing)
            {
                BigNum cost = Expansion.CostOfNext(defs, s);
                target = cost.ToDouble();
                have = Math.Min(target, s.Coins.ToDouble());
                if (s.Coins < cost) need = ExpandNeed.Carrots;
            }
            goal = new Goal(GoalKind.Segment, number, mark, have, target, need);
            return true;
        }

        static void Consider(ExpandNeed which, double have, double target, int mark, bool met,
            ref ExpandNeed need, ref double least, ref double bestHave, ref double bestTarget, ref int bestMark)
        {
            if (met) return;
            double share = target > 0d ? Math.Max(0d, have) / target : 1d;
            if (share >= least) return;
            least = share;
            need = which;
            bestHave = Math.Max(0d, Math.Min(have, target));
            bestTarget = target;
            bestMark = mark;
        }

        static bool TryAlbum(GameState s, out Goal goal)
        {
            goal = default;
            IReadOnlyList<AlbumSet> sets = AlbumSets.All;
            int best = -1, bestMissing = int.MaxValue, bestMet = 0;
            for (int i = 0; i < sets.Count; i++)
            {
                int met = AlbumSets.Met(s, sets[i]);
                int missing = sets[i].Kinds.Count - met;
                if (missing <= 0 || missing >= bestMissing) continue;
                best = i;
                bestMissing = missing;
                bestMet = met;
            }
            if (best < 0) return false;
            goal = new Goal(GoalKind.AlbumSet, best, bestMissing, bestMet, sets[best].Kinds.Count);
            return true;
        }

        static bool TryRank(IReadOnlyList<StationDef> defs, GameState s, out Goal goal)
        {
            goal = default;
            int top = -1;
            BigNum most = BigNum.Zero;
            for (int i = 0; i < defs.Count && i < s.Levels.Length; i++)
            {
                BigNum income = Economy.StationIncomePerSecond(defs, s, i, out _, out _);
                if (income.IsZero || top >= 0 && income <= most) continue;
                top = i;
                most = income;
            }
            if (top < 0) return false;
            int level = s.Levels[top];
            for (int r = 0; r < Economy.Ranks.Length; r++)
            {
                if (level >= Economy.Ranks[r]) continue;
                goal = new Goal(GoalKind.StationRank, top, Economy.Ranks[r], level, Economy.Ranks[r]);
                return true;
            }
            return false;
        }

        static bool TryDaily(IReadOnlyList<StationDef> defs, IReadOnlyList<QuestDef> quests, GameState s, out Goal goal)
        {
            goal = default;
            if (quests == null) return false;
            int best = -1;
            double bestShare = -1d;
            for (int i = 0; i < quests.Count; i++)
            {
                QuestDef q = quests[i];
                if (!q.Daily || Quests.IsClaimed(q, s) || !Quests.IsAvailable(q, s.MaxDaySeen)) continue;
                double target = Quests.TargetOf(q, s);
                if (!(target > 0d)) continue;
                double share = Math.Min(1d, Math.Max(0d, Quests.Progress(q, defs, s)) / target);
                if (share <= bestShare) continue;
                best = i;
                bestShare = share;
            }
            if (best < 0) return false;
            QuestDef chosen = quests[best];
            double need = Quests.TargetOf(chosen, s);
            goal = new Goal(GoalKind.Daily, best, (int)Math.Min(int.MaxValue, need), Math.Min(need, Math.Max(0d, Quests.Progress(chosen, defs, s))), need);
            return true;
        }

        static bool TryWish(GameState s, out Goal goal)
        {
            goal = default;
            IReadOnlyList<Wish> open = Wishes.Open(s);
            for (int i = 0; i < open.Count; i++)
            {
                Wish w = open[i];
                if (w.Rabbit <= 0 || w.Rabbit > int.MaxValue || Rabbits.Find(s, w.Rabbit) == null) continue;
                bool counted = w.Kind == WishKind.Pets;
                double target = counted ? Wishes.PetsWanted : 1d;
                double have = counted ? Math.Min(target, Math.Max(0, w.Count)) : 0d;
                goal = new Goal(GoalKind.Wish, (int)w.Rabbit, (int)w.Kind, have, target);
                return true;
            }
            return false;
        }

        static Goal LevelOrRest(GameState s)
        {
            int level = Garden.Level(s);
            if (level >= Garden.MaxLevel) return new Goal(GoalKind.Rest, 0, 0, 1d, 1d);
            return new Goal(GoalKind.GardenLevel, level + 1, level + 1, s.GardenXp, Garden.XpForLevel(level + 1));
        }

        public static bool Reached(Goal g, IReadOnlyList<StationDef> defs, IReadOnlyList<QuestDef> quests, GameState s)
        {
            switch (g.Kind)
            {
                case GoalKind.Tutorial: return s.TutorialStep > g.Index;
                case GoalKind.Newcomer: return g.Index >= 0 && g.Index < Newcomer.All.Count && Newcomer.IsClaimed(Newcomer.All[g.Index], s);
                case GoalKind.Station: return g.Index >= 0 && g.Index < s.Levels.Length && s.Levels[g.Index] > 0;
                case GoalKind.Segment: return Expansion.Segments(s) >= g.Index || SegmentNeedMet(g, defs, s);
                case GoalKind.AlbumSet: return g.Index >= 0 && g.Index < AlbumSets.All.Count && AlbumSets.IsComplete(s, AlbumSets.All[g.Index]);
                case GoalKind.StationRank: return g.Index >= 0 && g.Index < s.Levels.Length && s.Levels[g.Index] >= g.Mark;
                case GoalKind.Daily: return quests != null && g.Index >= 0 && g.Index < quests.Count && Quests.IsClaimed(quests[g.Index], s);
                case GoalKind.Wish: return Rabbits.Find(s, g.Index) != null && Wishes.Of(s, g.Index) == null;
                case GoalKind.GardenLevel: return Garden.Level(s) >= g.Mark;
                default: return false;
            }
        }

        static bool SegmentNeedMet(Goal g, IReadOnlyList<StationDef> defs, GameState s)
        {
            switch (g.Need)
            {
                case ExpandNeed.Level: return Garden.Level(s) >= g.Mark;
                case ExpandNeed.Rabbits: return s.Rabbits.Count >= g.Mark;
                case ExpandNeed.Kinds: return s.SeenKinds.Count >= g.Mark;
                case ExpandNeed.Days: return Seasons.DaysPlayed(s) >= g.Mark;
                case ExpandNeed.Carrots: return Expansion.HasCarrots(defs, s);
                default: return false;
            }
        }

        internal static string KeyOf(Goal g)
        {
            switch (g.Kind)
            {
                case GoalKind.Tutorial: return "goal.tutorial";
                case GoalKind.Newcomer: return g.Fallback || g.Index < 0 || g.Index >= NewcomerKeys.Length ? NewcomerFallbackKey : NewcomerKeys[g.Index];
                case GoalKind.Station: return "goal.station";
                case GoalKind.Segment:
                    switch (g.Need)
                    {
                        case ExpandNeed.Level: return "goal.segment.level";
                        case ExpandNeed.Rabbits: return "goal.segment.rabbits";
                        case ExpandNeed.Kinds: return "goal.segment.kinds";
                        case ExpandNeed.Days: return "goal.segment.days";
                        case ExpandNeed.Carrots: return "goal.segment.carrots";
                        default: return "goal.segment.open";
                    }
                case GoalKind.AlbumSet: return "goal.album";
                case GoalKind.StationRank: return "goal.rank";
                case GoalKind.Daily: return "goal.daily";
                case GoalKind.Wish: return "goal.wish";
                case GoalKind.GardenLevel: return "goal.level";
                default: return "goal.rest";
            }
        }

        internal static GoalTap TapOf(GoalKind kind)
        {
            switch (kind)
            {
                case GoalKind.Newcomer: return GoalTap.FirstWeek;
                case GoalKind.Station:
                case GoalKind.StationRank: return GoalTap.Station;
                case GoalKind.Segment: return GoalTap.Land;
                case GoalKind.AlbumSet: return GoalTap.Album;
                case GoalKind.Daily: return GoalTap.Quests;
                case GoalKind.Wish: return GoalTap.Rabbit;
                case GoalKind.GardenLevel: return GoalTap.Stations;
                default: return GoalTap.None;
            }
        }
    }
}
