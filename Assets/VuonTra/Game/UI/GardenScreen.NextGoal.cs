using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed partial class GardenScreen
    {
        public const float GoalChipRight = -19f, GoalChipTop = -146f, GoalChipGap = 8f;
        public const float GoalChipMinWidth = 300f, GoalChipMaxWidth = 460f, GoalChipHeight = 88f;
        public const float GoalBarHeight = 8f, GoalPadX = 20f, GoalCountGap = 12f;
        public const int GoalTextSize = UiKit.TextBody, GoalTextLeast = 24;
        static readonly Color[] GoalBits = { Palette.Lantern, Palette.Moss, Palette.Paper };

        readonly GoalWatch _goalWatch = new GoalWatch();
        RectTransform _goalChip, _goalFill;
        Text _goalText, _goalCount;
        Image _goalFillImage;
        string _goalTextShown, _goalCountShown;
        float _goalScaleShown;

        public RectTransform GoalChip => _goalChip;
        public Text GoalText => _goalText;
        public Text GoalCount => _goalCount;
        public RectTransform GoalFill => _goalFill;
        public Goal GoalShown => _goalWatch.Current;

        void BuildGoalChip(GameCatalog catalog)
        {
            _goalChip = UiKit.Rect("NextGoal", _hud).Place(1f, 1f, GoalChipRight - GoalChipMinWidth / 2f, GoalChipTop - GoalChipHeight / 2f, GoalChipMinWidth, GoalChipHeight);
            _goalChip.AddShadow(10f, 6f, 0.25f);
            Image face = _goalChip.AddImage(catalog.Panel, Palette.Card, true);
            face.raycastTarget = true;
            var button = _goalChip.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = face;
            button.onClick.AddListener(OnGoalTap);
            _goalText = UiKit.Rect("Text", _goalChip).Stretch(0, 0, 1, 1, GoalPadX, GoalBarHeight + 14f, GoalPadX, 8f)
                .AddText("", GoalTextSize, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            _goalCount = UiKit.Rect("Count", _goalChip).Stretch(0, 0, 1, 1, GoalPadX, GoalBarHeight + 14f, GoalPadX, 8f)
                .AddText("", GoalTextLeast, Palette.InkSoft, TextAnchor.MiddleRight, FontStyle.Bold);
            _goalCount.horizontalOverflow = HorizontalWrapMode.Overflow;
            RectTransform track = UiKit.Rect("Track", _goalChip).Stretch(0, 0, 1, 0, GoalPadX, 12f, GoalPadX, -(12f + GoalBarHeight));
            track.AddImage(catalog.Round, Palette.Track, true);
            _goalFill = UiKit.Rect("Fill", track).Stretch(0, 0, 0, 1);
            _goalFillImage = _goalFill.AddImage(catalog.Round, Palette.Moss, true);
            _goalChip.gameObject.SetActive(false);
            _goalWatch.Forget();
            _goalTextShown = _goalCountShown = null;
        }

        void RefreshGoal(GameState s)
        {
            if (_goalChip == null) return;
            bool show = Shell != null && Shell.State == ShellState.Playing && !PhotoMode && !LayoutMode;
            if (_goalChip.gameObject.activeSelf != show) _goalChip.gameObject.SetActive(show);
            if (!show) return;
            IReadOnlyList<StationDef> defs = Runner.Defs;
            IReadOnlyList<QuestDef> quests = Runner.QuestDefs;
            Goal picked = NextGoal.Pick(defs, quests, s, Runner.Mods);
            bool reached = _goalWatch.Any && NextGoal.Reached(_goalWatch.Current, defs, quests, s);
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
            ShowGoal(_goalWatch.Current, _goalWatch.Holding);
            PlaceGoalChip();
        }

        void ShowGoal(Goal g, bool done)
        {
            string text = done ? L10n.T("goal.done", GoalLine(g)) : GoalLine(g);
            string count = done ? "" : GoalCountText(g);
            float share = (float)g.Share;
            Vector2 fill = _goalFill.anchorMax;
            if (!Mathf.Approximately(fill.x, share)) _goalFill.anchorMax = new Vector2(share, 1f);
            Color tint = done ? Palette.Lantern : Palette.Moss;
            if (_goalFillImage.color != tint) _goalFillImage.color = tint;
            if (text == _goalTextShown && count == _goalCountShown && _goalScaleShown == UiKit.TextScale) return;
            _goalScaleShown = UiKit.TextScale;
            _goalTextShown = text;
            _goalCountShown = count;
            _goalCount.fontSize = UiKit.Scaled(GoalTextLeast);
            _goalCount.text = count;
            float countWidth = count.Length > 0 ? _goalCount.preferredWidth + GoalCountGap : 0f;
            _goalText.fontSize = UiKit.Scaled(GoalTextSize);
            _goalText.text = text;
            _goalText.horizontalOverflow = HorizontalWrapMode.Overflow;
            float want = _goalText.preferredWidth + countWidth + 2f * GoalPadX;
            float width = Mathf.Clamp(want, GoalChipMinWidth, GoalChipMaxWidth);
            _goalChip.sizeDelta = new Vector2(width, GoalChipHeight);
            RectTransform textRect = _goalText.rectTransform;
            textRect.offsetMax = new Vector2(-GoalPadX - countWidth, textRect.offsetMax.y);
            float room = width - 2f * GoalPadX - countWidth;
            _goalText.FitOneLine(room, GoalTextLeast);
            if (_goalText.preferredWidth > room) _goalText.horizontalOverflow = HorizontalWrapMode.Wrap;
        }

        void PlaceGoalChip()
        {
            float top = GoalChipTop;
            top = Mathf.Min(top, BottomOf(_orderBadge != null ? (RectTransform)_orderBadge.transform : null) - GoalChipGap);
            top = Mathf.Min(top, BottomOf(FirstWeek?.Pill) - GoalChipGap);
            top = Mathf.Min(top, BottomOf(WelcomeCard?.Pill) - GoalChipGap);
            var at = new Vector2(GoalChipRight - _goalChip.sizeDelta.x / 2f, top - GoalChipHeight / 2f);
            if (_goalChip.anchoredPosition != at) _goalChip.anchoredPosition = at;
        }

        static float BottomOf(RectTransform pill)
        {
            if (pill == null || !pill.gameObject.activeSelf) return float.MaxValue;
            return pill.anchoredPosition.y - pill.sizeDelta.y * pill.pivot.y;
        }

        string GoalLine(Goal g)
        {
            IReadOnlyList<StationDef> defs = Runner.Defs;
            switch (g.Kind)
            {
                case GoalKind.Tutorial: return L10n.T(g.Key, g.Mark, Tutorial.Steps);
                case GoalKind.Newcomer: return L10n.T(g.Key, g.Mark);
                case GoalKind.Station:
                case GoalKind.StationRank:
                    return g.Index >= 0 && g.Index < defs.Count ? L10n.T(g.Key, L10n.Station(defs[g.Index].Id), g.Mark) : L10n.T(g.Key, "", g.Mark);
                case GoalKind.Segment:
                    return g.Need == ExpandNeed.Carrots || g.Need == ExpandNeed.Nothing ? L10n.T(g.Key, g.Index) : L10n.T(g.Key, g.Mark);
                case GoalKind.AlbumSet:
                {
                    if (g.Index < 0 || g.Index >= AlbumSets.All.Count) return L10n.T(g.Key, g.Mark, "", "");
                    AlbumSet set = AlbumSets.All[g.Index];
                    return L10n.T(g.Key, g.Mark, L10n.Trade(set.Trade), L10n.Tier(set.Tier));
                }
                case GoalKind.Daily:
                {
                    IReadOnlyList<QuestDef> quests = Runner.QuestDefs;
                    string quest = quests != null && g.Index >= 0 && g.Index < quests.Count ? L10n.T("quest." + quests[g.Index].Id) : "";
                    return L10n.T(g.Key, quest);
                }
                case GoalKind.Wish:
                {
                    Rabbit r = Rabbits.Find(Runner.State, g.Index);
                    return L10n.T(g.Key, r != null ? r.Name : "");
                }
                case GoalKind.GardenLevel: return L10n.T(g.Key, g.Mark);
                default: return L10n.T(g.Key);
            }
        }

        static string GoalCountText(Goal g)
        {
            switch (g.Kind)
            {
                case GoalKind.Tutorial:
                case GoalKind.Rest:
                    return "";
                case GoalKind.Station:
                case GoalKind.GardenLevel:
                    return Mathf.FloorToInt((float)g.Share * 100f) + "%";
                case GoalKind.Segment:
                    if (g.Need == ExpandNeed.Level || g.Need == ExpandNeed.Carrots || g.Need == ExpandNeed.Nothing)
                        return Mathf.FloorToInt((float)g.Share * 100f) + "%";
                    break;
            }
            if (!(g.Target > 1d)) return "";
            return L10n.Number(((long)g.Have).ToString()) + "/" + L10n.Number(((long)g.Target).ToString());
        }

        void CelebrateGoal()
        {
            Sfx.Reward();
            Haptics.Light();
            PopChip(_goalChip, 0.1f);
            Feel.Burst(Feel.PointOf(_goalChip), Runner.Catalog.Round, GoalBits, 10, 360f, 18f);
        }

        void OnGoalTap()
        {
            Goal g = _goalWatch.Current;
            if (!_goalWatch.Any || _goalWatch.Holding) return;
            Runner.Analytics.LogGoal(AnalyticsEvents.GoalTapped, g);
            GoalTap tap = g.Tap;
            if (tap == GoalTap.None) return;
            Sfx.Click();
            bool sheet = tap == GoalTap.Quests || tap == GoalTap.Stations;
            if (SheetOpen && !sheet) CloseSheet();
            SelectStation(-1);
            switch (tap)
            {
                case GoalTap.FirstWeek: FirstWeek?.Open(); break;
                case GoalTap.Station: ZoomToStation(g.Index, !Motion.Reduced); break;
                case GoalTap.Land: ZoomToStation(Runner.State.Plots, !Motion.Reduced); break;
                case GoalTap.Album: OpenAlbum(); break;
                case GoalTap.Quests: OpenSheet(QuestTab); break;
                case GoalTap.Stations: OpenSheet(StationsTab); break;
                case GoalTap.Rabbit: OpenRabbit(g.Index); break;
            }
        }

        public const int StationsTab = 0;
    }
}
