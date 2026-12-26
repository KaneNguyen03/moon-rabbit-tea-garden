using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed class StationRowView
    {
        readonly int _index;
        Text _level, _main, _sub, _milestoneText, _buyTop, _buyCost;
        Image _levelChip, _face;
        Text _name;
        LayoutElement _layout;
        float _laidWidth = -1f, _laidScale;
        bool? _subLow;
        RectTransform _milestoneFill;
        GameObject _milestone, _feeds;
        float _shownMilestone;

        const float IncomeCarrot = 40f, RowHeight = 214f, NameLeft = 212f, NameRight = 338f, NameTop = 6f, NameDrop = 68f, NameLineStep = 1.25f;
        const float IconX = 106f, IconY = 4f, IconSize = 164f, LevelLift = 20f, LevelHeight = 52f;
        const float SubFrom = 0.275f, SubTo = 0.495f, MilestoneBottom = 17f, MilestoneHeight = 44f;

        public RectTransform Root { get; private set; }
        public ChunkyButton Buy { get; private set; }

        public StationRowView(int index)
        {
            _index = index;
        }

        public void Build(Transform parent, GameCatalog catalog, StationData data, Action<int> onBuy, Action<int> onOpen = null)
        {
            Root = UiKit.Rect("Row " + data.Id, parent);
            Image lip = Root.AddImage(catalog.Panel, Palette.CardLip, true);
            if (onOpen != null)
            {
                lip.raycastTarget = true;
                var open = Root.gameObject.AddComponent<Button>();
                open.transition = Selectable.Transition.None;
                open.targetGraphic = lip;
                open.onClick.AddListener(() => onOpen(_index));
            }
            _layout = Root.gameObject.AddComponent<LayoutElement>();
            _layout.preferredHeight = RowHeight;
            _layout.minHeight = RowHeight;
            var face = UiKit.Rect("Card", Root).Stretch(0, 0, 1, 1, 0, 8, 0, 0);
            _face = face.AddImage(catalog.Panel, Palette.Card, true);

            var icon = UiKit.Rect("Icon", Root).Place(0f, 0.5f, IconX, IconY, IconSize, IconSize);
            icon.AddImage(catalog.Panel, Palette.Mix(data.Accent, Palette.Paper, 0.62f), true);
            UiKit.Rect("Prop", icon).Stretch(0, 0, 1, 1, 12, 12, 12, 12).AddImage(data.Prop, Color.white).preserveAspect = true;

            const float left = NameLeft, right = 330f, FeedsAfterWords = 224f;
            _name = UiKit.Rect("Name", Root).Stretch(0, 1, 1, 1, left, -NameDrop, NameRight, NameTop)
                .AddText(L10n.Station(data.Id), UiKit.TextBody, Palette.Ink, TextAnchor.LowerLeft, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);

            bool earns = data.Kind == StationKind.Brew;
            if (earns)
                Low(UiKit.Rect("Carrot", Root).Stretch(0, 0, 0, 0, left, 0, -left - IncomeCarrot, 0), 0.46f, 0.68f, 0f)
                    .AddImage(catalog.Currency, Color.white).preserveAspect = true;
            _main = Low(UiKit.Rect("PerSec", Root).Stretch(0, 0, 1, 0, earns ? left + IncomeCarrot + 8f : left, 0, right, 0), 0.44f, 0.78f, 2f)
                .AddText("", UiKit.TextTitle, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            _main.OneLineBetween(UiKit.TextFloor, UiKit.TextTitle);

            _sub = Low(UiKit.Rect("Sub", Root).Stretch(0, 0, 1, 0, left, 0, right, 0), SubFrom, SubTo, 0f)
                .AddText("", UiKit.TextSmall, Palette.InkSoft, TextAnchor.MiddleLeft).OneLineBetween(UiKit.TextFloor, UiKit.TextSmall);
            if (data.Kind == StationKind.Ingredient)
            {
                var feeds = Low(UiKit.Rect("Feeds", Root).Stretch(0, 0, 1, 0, left + FeedsAfterWords, 0, right, 0), 0.26f, 0.46f, 0f);
                _feeds = feeds.gameObject;
                int n = 0;
                foreach (StationData fed in data.Boosts)
                {
                    if (fed == null || fed.Prop == null) continue;
                    var tile = UiKit.Rect("Fed " + fed.Id, feeds).Place(0f, 0.5f, 22 + n * 50f, 0, 44, 44);
                    tile.AddImage(catalog.Round, Palette.Mix(fed.Accent, Palette.Paper, 0.62f));
                    UiKit.Rect("Prop", tile).Stretch(0, 0, 1, 1, 5, 5, 5, 5).AddImage(fed.Prop, Color.white).preserveAspect = true;
                    n++;
                }
            }

            var chip = UiKit.Rect("Level", Root).Place(0f, 0.5f, IconX, IconY - IconSize / 2f + LevelLift, IconSize, LevelHeight);
            _levelChip = chip.AddImage(catalog.Panel, Palette.Moss, true);
            _level = UiKit.Rect("Text", chip).Stretch(0, 0, 1, 1, 8, 0, 8, 0).AddText("", UiKit.TextBody, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            _level.resizeTextForBestFit = true;
            _level.resizeTextMinSize = UiKit.TextFloor;
            _level.resizeTextMaxSize = _level.fontSize;
            _level.verticalOverflow = VerticalWrapMode.Truncate;

            var track = UiKit.Rect("Milestone", Root).Band(left, right, MilestoneBottom, MilestoneHeight);
            track.AddImage(catalog.Panel, Palette.Track, true);
            _milestone = track.gameObject;
            _milestoneFill = UiKit.Rect("Fill", track).Stretch(0, 0, 0, 1);
            _milestoneFill.AddImage(catalog.Panel, Palette.Mix(Palette.Moss, Palette.Paper, 0.35f), true);
            _milestoneText = UiKit.Rect("Text", track).Stretch(0, 0, 1, 1, 14, 0, 14, 0)
                .AddText("", UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextSmall);

            var buy = UiKit.Rect("Buy", Root).Place(1f, 0.5f, -166, 4, 284, 132);
            Buy = UiKit.Chunky(buy, catalog.Panel, () => onBuy(_index));
            _buyTop = UiKit.Rect("Top", Buy.FaceRect).Stretch(0, 0.58f, 1, 1, 16, 0, 16, 3)
                .AddText("", UiKit.TextSmall, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);
            _buyCost = UiKit.Rect("Cost", Buy.FaceRect).Stretch(0, 0, 1, 0.64f, 8, 12, 8, 0)
                .AddText("", UiKit.TextTitle, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        public void Refresh(IReadOnlyList<StationDef> defs, GameState s, Modifiers m, float deltaTime)
        {
            StationDef d = defs[_index];
            int level = s.Levels[_index];
            bool locked = level <= 0;
            FitName();
            bool canAfford, lacksCarrots, next = false;
            float milestone;

            _main.text = MainNumber(defs, s, _index, Math.Max(1, level), m);
            _sub.text = d.Kind == StationKind.Brew
                ? L10n.T("row.income", (PerCycle(defs, s, _index, Math.Max(1, level)) * m.IncomeMultiplier).Short(), UiKit.Seconds(d.CycleSeconds / m.SpeedMultiplier))
                : L10n.T("row.feeds");

            if (locked)
            {
                next = Economy.CanUnlock(defs, s, _index);
                BigNum cost = Economy.CostOfNext(d, 0, 1);
                _level.text = L10n.T("row.locked");
                _levelChip.color = Palette.OffLip;
                if (!next) _sub.text = LockedReason(defs, s, _index);
                canAfford = next && s.Coins >= cost;
                bool shortOnly = next && !canAfford;
                lacksCarrots = shortOnly;
                _buyTop.text = shortOnly ? L10n.T("need.more") : L10n.T("row.open");
                _buyCost.text = shortOnly ? (cost - s.Coins).Short() : cost.Short();
                milestone = 0f;
            }
            else
            {
                int count = Simulation.BuyCount(defs, s, _index);
                BigNum cost = Economy.CostOfNext(d, level, count);
                int toNext = Economy.NextMilestone(level);
                int prev = Economy.PreviousMilestone(level);
                _level.text = L10n.StationLevel(level);
                _levelChip.color = Palette.Moss;
                bool capped = count <= 0;
                canAfford = !capped && s.Coins >= cost;
                lacksCarrots = !capped && !canAfford;
                _buyTop.text = capped ? L10n.T("row.maxlevel") : (canAfford ? L10n.T("row.upgrade", count) : L10n.T("need.more"));
                _buyCost.text = capped ? "" : (canAfford ? cost.Short() : (cost - s.Coins).Short());
                milestone = toNext > 0 ? (level - prev) / (float)(toNext - prev) : 1f;
                _milestoneText.text = toNext > 0 ? L10n.T("row.tonext", toNext - level) : L10n.T("row.topmilestone");
            }
            if (_milestone.activeSelf == locked) _milestone.SetActive(!locked);
            if (_subLow != locked)
            {
                _subLow = locked;
                _sub.rectTransform.offsetMin = new Vector2(_sub.rectTransform.offsetMin.x, locked ? MilestoneBottom : SubFrom * RowHeight);
            }
            bool feeds = _feeds != null && (!locked || next);
            if (_feeds != null && _feeds.activeSelf != feeds) _feeds.SetActive(feeds);

            Buy.SetEnabled(canAfford);
            Buy.SetShort(lacksCarrots);
            Color ink = ChunkyButton.InkFor(canAfford);
            _buyTop.color = ink;
            _buyCost.color = ink;
            _main.color = locked ? Palette.InkSoft : Palette.Ink;
            _face.color = !locked ? Palette.Card : (next ? Palette.Mix(Palette.Lantern, Palette.Paper, 0.62f) : Palette.Mix(Palette.Card, Palette.CardLip, 0.45f));

            _shownMilestone = deltaTime < 0f ? milestone : Mathf.Lerp(_shownMilestone, milestone, Mathf.Clamp01(deltaTime * 8f));
            _milestoneFill.anchorMax = new Vector2(Mathf.Clamp01(_shownMilestone), 1f);
        }

        static RectTransform Low(RectTransform rt, float from, float to, float top)
        {
            rt.offsetMin = new Vector2(rt.offsetMin.x, from * RowHeight);
            rt.offsetMax = new Vector2(rt.offsetMax.x, to * RowHeight - top);
            return rt;
        }

        void FitName()
        {
            float width = Root.rect.width;
            if (width < 1f || (width == _laidWidth && _laidScale == UiKit.TextScale)) return;
            _laidWidth = width;
            _laidScale = UiKit.TextScale;
            TextGenerationSettings settings = _name.GetGenerationSettings(Vector2.zero);
            settings.resizeTextForBestFit = false;
            settings.fontSize = UiKit.TextFloor;
            settings.horizontalOverflow = HorizontalWrapMode.Overflow;
            float line = _name.cachedTextGeneratorForLayout.GetPreferredWidth(_name.text, settings) / Mathf.Max(0.0001f, _name.pixelsPerUnit);
            float extra = line > width - NameLeft - NameRight ? Mathf.Ceil(UiKit.Scaled(UiKit.TextBody) * NameLineStep) : 0f;
            _name.rectTransform.offsetMin = new Vector2(NameLeft, -(NameDrop + extra));
            _layout.preferredHeight = RowHeight + extra;
            _layout.minHeight = RowHeight + extra;
        }

        public static string LockedReason(IReadOnlyList<StationDef> defs, GameState s, int index)
        {
            if (!Economy.HasGardenLevel(defs, s, index)) return L10n.T("row.needlevel", defs[index].NeedGardenLevel);
            if (index >= s.Plots) return L10n.T("row.needplot");
            return Economy.CanUnlock(defs, s, index) ? "" : L10n.T("row.needprev");
        }

        static BigNum PerCycle(IReadOnlyList<StationDef> defs, GameState s, int index, int level)
        {
            return s.Levels[index] > 0 ? Economy.IncomePerCycle(defs, s, index) : new BigNum(defs[index].BaseIncome * level);
        }

        public static string MainNumber(IReadOnlyList<StationDef> defs, GameState s, int index, int level, Modifiers m)
        {
            StationDef d = defs[index];
            if (d.Kind != StationKind.Brew) return "×" + UiKit.Times(Economy.IngredientBoost(d, level));
            BigNum perSecond = PerCycle(defs, s, index, level) / d.CycleSeconds * (m.IncomeMultiplier * m.SpeedMultiplier);
            return L10n.T("persec", perSecond < new BigNum(10) ? UiKit.Seconds(perSecond.ToDouble()) : perSecond.Short());
        }

        public static void DescribeKey(IReadOnlyList<StationDef> defs, GameState s, int index, int level, Modifiers m, out long first, out long second)
        {
            StationDef d = defs[index];
            if (d.Kind == StationKind.Brew)
            {
                first = (PerCycle(defs, s, index, level) * m.IncomeMultiplier).ShortKey();
                second = BitConverter.DoubleToInt64Bits(d.CycleSeconds / m.SpeedMultiplier);
                return;
            }
            first = BitConverter.DoubleToInt64Bits(Economy.IngredientBoost(d, level));
            second = -1L;
        }

        public static string Describe(IReadOnlyList<StationDef> defs, GameState s, int index, int level, Modifiers m)
        {
            StationDef d = defs[index];
            if (d.Kind == StationKind.Brew)
                return L10n.T("row.income", (PerCycle(defs, s, index, level) * m.IncomeMultiplier).Short(), UiKit.Seconds(d.CycleSeconds / m.SpeedMultiplier));

            var names = new StringBuilder();
            for (int i = 0; i < defs.Count; i++)
            {
                if (!d.Boosts(defs[i].Id)) continue;
                if (names.Length > 0) names.Append(", ");
                names.Append(L10n.Station(defs[i].Id));
            }
            return L10n.T("row.boost", UiKit.Times(Economy.IngredientBoost(d, level)), names);
        }
    }
}
