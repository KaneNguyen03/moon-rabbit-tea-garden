using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed partial class GardenScreen
    {
        public const float GoalChipWidth = NewcomerView.PillWidth, GoalChipHeight = 144f, GoalSlotStep = UiKit.MinTouch + UiKit.TouchGap;
        public const float GoalPadX = 20f, GoalTextTop = 6f, GoalRowHeight = 40f, GoalRowFoot = 6f, GoalBarHeight = 10f, GoalCountGap = 14f;
        public const int GoalTextSize = UiKit.TextBody, GoalSlots = 4;
        static readonly Color[] GoalBits = { Palette.Lantern, Palette.Moss, Palette.Paper };

        readonly GoalWatch _goalWatch = new GoalWatch();
        readonly List<Rect> _goalBlocks = new List<Rect>();
        RectTransform _goalChip, _goalFill, _goalTrack;
        Text _goalText, _goalCount;
        Image _goalFillImage;
        Goal _goalDrawnAs;
        int _goalPercentShown;
        long _goalHaveShown, _goalTargetShown;
        bool _goalDoneShown, _goalClaimShown, _goalDrawn, _goalLogPending;
        string _goalCodeShown;
        float _goalScaleShown;

        public RectTransform GoalChip => _goalChip;
        public Text GoalText => _goalText;
        public Text GoalCount => _goalCount;
        public RectTransform GoalFill => _goalFill;
        public bool GoalClaimable { get; private set; }
        const char GoalKeep = '\u00A0';
        public Goal GoalShown => _goalWatch.Current;
        public int GoalSlot { get; private set; } = -1;

        void BuildGoalChip(GameCatalog catalog)
        {
            _goalChip = UiKit.Rect("NextGoal", _hud).Place(1f, 1f, NewcomerView.PillX, NewcomerView.PillY, GoalChipWidth, GoalChipHeight);
            _goalChip.AddShadow(10f, 6f, 0.25f);
            Image face = _goalChip.AddImage(catalog.Panel, Palette.Card, true);
            face.raycastTarget = true;
            var button = _goalChip.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = face;
            button.onClick.AddListener(OnGoalTap);
            UiKit.Touchable(_goalChip, GoalChipWidth, GoalChipHeight);
            _goalText = UiKit.Rect("Text", _goalChip).Stretch(0, 0, 1, 1, GoalPadX, GoalRowFoot + GoalRowHeight, GoalPadX, GoalTextTop)
                .AddText("", GoalTextSize, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold).FitBetween(UiKit.TextFloor, GoalTextSize);
            _goalText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _goalCount = UiKit.Rect("Count", _goalChip).Stretch(0, 0, 1, 0, GoalPadX, GoalRowFoot, GoalPadX, -(GoalRowFoot + GoalRowHeight))
                .AddText("", UiKit.TextFloor, Palette.InkSoft, TextAnchor.MiddleRight, FontStyle.Bold);
            _goalCount.horizontalOverflow = HorizontalWrapMode.Overflow;
            float barFoot = GoalRowFoot + (GoalRowHeight - GoalBarHeight) / 2f;
            _goalTrack = UiKit.Rect("Track", _goalChip).Stretch(0, 0, 1, 0, GoalPadX, barFoot, GoalPadX, -(barFoot + GoalBarHeight));
            _goalTrack.AddImage(catalog.Round, Palette.Track, true);
            _goalFill = UiKit.Rect("Fill", _goalTrack).Stretch(0, 0, 0, 1);
            _goalFillImage = _goalFill.AddImage(catalog.Round, Palette.Moss, true);
            _goalChip.gameObject.SetActive(false);
            _goalWatch.Forget();
            _goalDrawn = _goalLogPending = false;
            GoalSlot = -1;
        }

        void RefreshGoal(GameState s)
        {
            if (_goalChip == null) return;
            bool show = Shell != null && Shell.State == ShellState.Playing && !PhotoMode && !LayoutMode && Tutorial.IsDone(s);
            if (!show)
            {
                if (_goalChip.gameObject.activeSelf) _goalChip.gameObject.SetActive(false);
                GoalSlot = -1;
                return;
            }
            IReadOnlyList<StationDef> defs = Runner.Defs;
            IReadOnlyList<QuestDef> quests = Runner.QuestDefs;
            Goal picked = NextGoal.Pick(defs, quests, s, Runner.Mods);
            bool reached = _goalWatch.Any && NextGoal.Reached(_goalWatch.Current, defs, quests, s);
            switch (_goalWatch.Note(picked, reached, _clock))
            {
                case GoalChange.Shown:
                    _goalLogPending = true;
                    break;
                case GoalChange.Done:
                    Runner.Analytics.LogGoal(AnalyticsEvents.GoalDone, _goalWatch.Current);
                    CelebrateGoal();
                    break;
            }
            ShowGoal(_goalWatch.Current, _goalWatch.Holding);
            PlaceGoalChip();
            if (_goalLogPending && GoalSlot >= 0)
            {
                _goalLogPending = false;
                Runner.Analytics.LogGoal(AnalyticsEvents.GoalShown, _goalWatch.Current);
            }
        }

        void ShowGoal(Goal g, bool done)
        {
            float share = (float)g.Share;
            Vector2 fill = _goalFill.anchorMax;
            if (!Mathf.Approximately(fill.x, share)) _goalFill.anchorMax = new Vector2(share, 1f);
            bool claim = !done && GoalCanClaim(g);
            GoalClaimable = claim;
            Color tint = done || claim ? Palette.Lantern : Palette.Moss;
            if (_goalFillImage.color != tint) _goalFillImage.color = tint;
            int percent = Mathf.FloorToInt(share * 100f);
            long have = (long)g.Have, target = (long)g.Target;
            string code = L10n.Code;
            if (_goalDrawn && g.SameAs(_goalDrawnAs) && percent == _goalPercentShown && have == _goalHaveShown && target == _goalTargetShown && done == _goalDoneShown && claim == _goalClaimShown
                && ReferenceEquals(code, _goalCodeShown) && _goalScaleShown == UiKit.TextScale) return;
            _goalDrawn = true;
            _goalDrawnAs = g;
            _goalPercentShown = percent;
            _goalHaveShown = have;
            _goalTargetShown = target;
            _goalDoneShown = done;
            _goalClaimShown = claim;
            _goalCodeShown = code;
            _goalScaleShown = UiKit.TextScale;
            string count = done ? L10n.T("goal.done") : claim ? L10n.T("goal.claim.tap") : GoalCountText(g);
            _goalText.FitBetween(UiKit.TextFloor, GoalTextSize);
            _goalText.text = claim ? L10n.T("goal.claim") : KeepTail(GoalLine(g));
            _goalCount.fontSize = UiKit.Scaled(UiKit.TextFloor);
            _goalCount.text = count;
            if (count.Length > 0) _goalCount.FitOneLine(_goalCount.rectTransform.rect.size, UiKit.TextFloor);
            float countWidth = count.Length > 0 ? _goalCount.preferredWidth + GoalCountGap : 0f;
            _goalTrack.offsetMax = new Vector2(-GoalPadX - countWidth, _goalTrack.offsetMax.y);
        }

        void PlaceGoalChip()
        {
            float width = _hud.rect.width;
            if (width < HudLeastWidth) width = ReferenceWidth;
            int first = 0;
            first = Mathf.Max(first, SlotUnder(_orderBadge != null ? (RectTransform)_orderBadge.transform : null));
            first = Mathf.Max(first, SlotUnder(FirstWeek?.Pill));
            first = Mathf.Max(first, SlotUnder(WelcomeCard?.Pill));
            _goalBlocks.Clear();
            if (_camera != null && _camera.gameObject.activeInHierarchy && _camera.anchorMin.x == 0.5f) _goalBlocks.Add(HudBox(_camera));
            if (_energyButton != null && EnergyDocked && _energyButton.Root.gameObject.activeInHierarchy) _goalBlocks.Add(HudBox(_energyButton.Root));
            if (ProductTray != null && ProductTray.Root.gameObject.activeInHierarchy) _goalBlocks.Add(HudBox(ProductTray.Root));
            if (GuestShown && GuestAtCounter)
            {
                _goalBlocks.Add(HudBox(_guest));
                if (_bubble != null && _bubble.gameObject.activeInHierarchy) _goalBlocks.Add(HudBox(_bubble));
            }
            int slot = -1;
            for (int k = first; k < first + GoalSlots && slot < 0; k++)
                if (!Hits(GoalHit(width, k), _goalBlocks)) slot = k;
            GoalSlot = slot;
            bool show = slot >= 0;
            if (_goalChip.gameObject.activeSelf != show) _goalChip.gameObject.SetActive(show);
            if (!show) return;
            var at = new Vector2(NewcomerView.PillX, NewcomerView.PillY - slot * GoalSlotStep);
            if (_goalChip.anchoredPosition != at) _goalChip.anchoredPosition = at;
        }

        public static Rect GoalHit(float hudWidth, int slot)
        {
            float x = hudWidth + NewcomerView.PillX, y = NewcomerView.PillY - slot * GoalSlotStep;
            float h = Mathf.Max(GoalChipHeight, UiKit.MinTouch);
            return new Rect(x - GoalChipWidth / 2f, y - h / 2f, GoalChipWidth, h);
        }

        static int SlotUnder(RectTransform pill)
        {
            if (pill == null || !pill.gameObject.activeSelf) return 0;
            return Mathf.Max(0, Mathf.RoundToInt((NewcomerView.PillY - pill.anchoredPosition.y) / GoalSlotStep) + 1);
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
                {
                    if (g.Index < 0 || g.Index >= defs.Count) return L10n.T(g.Key, "", g.Mark);
                    string station = L10n.Station(defs[g.Index].Id);
                    return L10n.T(g.Key, g.Kind == GoalKind.Station ? Keep(station) : station, g.Mark);
                }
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

        bool GoalCanClaim(Goal g)
        {
            if (g.Kind != GoalKind.Newcomer || g.Index < 0 || g.Index >= Newcomer.All.Count) return false;
            return Newcomer.CanClaim(Newcomer.All[g.Index], Runner.Defs, Runner.State);
        }

        static string Keep(string words) => string.IsNullOrEmpty(words) ? words : words.Replace(' ', GoalKeep);

        static string KeepTail(string line)
        {
            if (string.IsNullOrEmpty(line)) return line;
            int space = line.LastIndexOf(' ');
            if (space <= 0 || space == line.Length - 1 || !char.IsDigit(line[space + 1])) return line;
            for (int i = space + 1; i < line.Length; i++)
                if (!char.IsDigit(line[i]) && line[i] != '.' && line[i] != ',' && line[i] != '%') return line;
            return line.Substring(0, space) + GoalKeep + line.Substring(space + 1);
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
                case GoalTap.FirstWeek:
                    if (FirstWeek == null) break;
                    FirstWeek.Open();
                    if (g.Index >= 0 && g.Index < Newcomer.All.Count) FirstWeek.Select(Newcomer.All[g.Index].Day);
                    break;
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
