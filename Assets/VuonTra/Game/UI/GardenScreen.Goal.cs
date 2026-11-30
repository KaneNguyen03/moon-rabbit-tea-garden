using System.Collections.Generic;
using UnityEngine;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed partial class GardenScreen
    {
        public const int RabbitTab = 3;
        static readonly Color[] GoalBits = { Palette.Lantern, Palette.Moss, Palette.Paper };

        readonly GoalWatch _goalWatch = new GoalWatch();

        public GoalBadgeView GoalBadge { get; private set; }
        public Goal ShownGoal => _goalWatch.Current;

        void BuildGoal()
        {
            GoalBadge = new GoalBadgeView(_hud, Runner.Catalog, Tweens, OnGoalTap);
            _goalWatch.Forget();
        }

        bool GoalWanted(GameState s) =>
            Shell.State == ShellState.Playing && !SheetOpen && !PhotoMode && Tutorial.IsDone(s) && Zoom != ZoomLevel.Far;

        void RefreshGoal(GameState s)
        {
            if (GoalBadge == null) return;
            if (!GoalWanted(s))
            {
                GoalBadge.Hide();
                return;
            }
            IReadOnlyList<StationDef> defs = Runner.Defs;
            Goal picked = NextGoal.Pick(defs, Runner.QuestDefs, s, Runner.Mods);
            bool reached = _goalWatch.Any && NextGoal.Reached(_goalWatch.Current, defs, Runner.QuestDefs, s);
            switch (_goalWatch.Note(picked, reached, _clock))
            {
                case GoalChange.Shown:
                    Runner.Analytics.LogGoal(AnalyticsEvents.GoalShown, _goalWatch.Current);
                    break;
                case GoalChange.Done:
                    Runner.Analytics.LogGoal(AnalyticsEvents.GoalDone, _goalWatch.Current);
                    CelebrateGoal();
                    break;
            }
            Goal g = _goalWatch.Current;
            float share = _goalWatch.Holding ? 1f : (float)g.Share;
            if (GoalBadge.Show(GoalTop(), share, (long)g.Kind * 1000L + g.Index, g.Mark, g.Key, (long)g.Need))
                GoalBadge.SetText(GoalText(g, defs));
        }

        float GoalTop()
        {
            float foot = GoalBadgeView.CornerFoot;
            foot = Mathf.Max(foot, FootOf(_orderBadge != null ? (RectTransform)_orderBadge.transform : null));
            foot = Mathf.Max(foot, FootOf(FirstWeek != null ? FirstWeek.Pill : null));
            foot = Mathf.Max(foot, FootOf(WelcomeCard != null ? WelcomeCard.Pill : null));
            return foot + GoalBadgeView.Gap;
        }

        static float FootOf(RectTransform chip) =>
            chip != null && chip.gameObject.activeSelf ? -chip.anchoredPosition.y + chip.sizeDelta.y / 2f : 0f;

        public string GoalText(Goal g, IReadOnlyList<StationDef> defs)
        {
            switch (g.Kind)
            {
                case GoalKind.Tutorial: return L10n.T(g.Key, g.Mark, Tutorial.Steps);
                case GoalKind.Newcomer: return L10n.T(g.Key, g.Mark);
                case GoalKind.Station: return L10n.T(g.Key, StationName(defs, g.Index));
                case GoalKind.Segment:
                    return g.Need == ExpandNeed.Carrots || g.Need == ExpandNeed.Nothing ? L10n.T(g.Key) : L10n.T(g.Key, g.Mark);
                case GoalKind.AlbumSet:
                {
                    AlbumSet set = AlbumSets.All[g.Index];
                    return L10n.T(g.Key, g.Mark, L10n.Trade(set.Trade), L10n.Tier(set.Tier));
                }
                case GoalKind.StationRank: return L10n.T(g.Key, StationName(defs, g.Index), g.Mark);
                case GoalKind.Daily: return L10n.T(g.Key, L10n.T("quest." + Runner.QuestDefs[g.Index].Id));
                case GoalKind.GardenLevel: return L10n.T(g.Key, g.Mark);
                default: return L10n.T(g.Key);
            }
        }

        static string StationName(IReadOnlyList<StationDef> defs, int index) => index >= 0 && index < defs.Count ? L10n.Station(defs[index].Id) : "";

        void CelebrateGoal()
        {
            Sfx.Reward();
            Haptics.Light();
            GoalBadge.Pop();
            Feel.Burst(Feel.PointOf(GoalBadge.Root), Runner.Catalog.Round, GoalBits, 10, 380f, 18f);
        }

        void OnGoalTap()
        {
            Sfx.Click();
            Goal g = _goalWatch.Current;
            Runner.Analytics.LogGoal(AnalyticsEvents.GoalTapped, g);
            switch (g.Tap)
            {
                case GoalTap.FirstWeek: FirstWeek.Open(); break;
                case GoalTap.Station: ShowStationGoal(g.Index); break;
                case GoalTap.Land: ShowLandGoal(); break;
                case GoalTap.Album:
                    OpenSheet(RabbitTab);
                    ShowRabbitAlbum(true);
                    break;
                case GoalTap.Quests: OpenSheet(QuestTab); break;
                case GoalTap.Stations: OpenSheet(0); break;
            }
        }

        void ShowStationGoal(int index)
        {
            if (index < 0 || index >= _actors.Count) return;
            ShowGoalSpot(StationSpot(index), _actors[index].Root);
        }

        void ShowLandGoal()
        {
            if (_forestSign != null && _forestSign.gameObject.activeSelf)
            {
                ShowGoalSpot(ForestSignSpot, _forestSign);
                return;
            }
            int land = Mathf.Min(Runner.State.Plots, _actors.Count - 1);
            if (land >= 0) ShowGoalSpot(StationSpot(land), _actors[land].Root);
        }

        public Vector2 LandGoalSpot
        {
            get
            {
                if (_forestSign != null && _forestSign.gameObject.activeSelf) return ForestSignSpot;
                int land = Mathf.Min(Runner.State.Plots, _actors.Count - 1);
                return land >= 0 ? StationSpot(land) : HomeSpot;
            }
        }

        void ShowGoalSpot(Vector2 world, RectTransform target)
        {
            if (SheetOpen) CloseSheet();
            SelectStation(-1);
            if (Zoom == ZoomLevel.Far) SetZoom(ZoomLevel.Default, false);
            GlideTo(world);
            if (target != null && target.gameObject.activeInHierarchy) HighlightIntro(target, null);
        }
    }
}
