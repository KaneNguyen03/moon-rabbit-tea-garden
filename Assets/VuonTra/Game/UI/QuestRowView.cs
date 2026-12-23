using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed class QuestRowView
    {
        readonly int _index;
        GameObject _root, _track, _done, _edge;
        Text _title, _count, _carrots, _clovers, _golden, _jars, _claimLabel;
        string _id;
        Image _face;
        RectTransform _fill, _faceRect;
        float _shown;

        public RectTransform Root { get; private set; }
        public ChunkyButton Claim { get; private set; }
        public RectTransform CarrotChip { get; private set; }
        public RectTransform CloverChip { get; private set; }
        public RectTransform GoldenChip { get; private set; }
        public RectTransform JarChip { get; private set; }
        public bool Visible => _root.activeSelf;
        public bool CanClaim { get; private set; }
        public bool Daily { get; private set; }
        public bool Chained { get; private set; }

        const float EdgeWidth = 6f, RowHeight = 176f, TitleTop = 8f, TitleOneLine = 66f, TitleTwoLines = 92f, TitleRight = 290f;
        LayoutElement _layout;
        string _titleFitFor;
        float _titleFitWidth;

        public QuestRowView(int index)
        {
            _index = index;
        }

        public void Build(Transform parent, GameCatalog catalog, QuestData data, Action<int> onClaim)
        {
            Daily = data.Daily;
            Chained = data.Tiers != null && data.Tiers.Length > 0;
            _id = data.Id;
            Root = UiKit.Rect("Quest " + data.Id, parent);
            _root = Root.gameObject;
            Root.AddImage(catalog.Panel, Palette.CardLip, true);
            _layout = _root.AddComponent<LayoutElement>();
            _layout.preferredHeight = RowHeight;
            _layout.minHeight = RowHeight;
            var edge = UiKit.Rect("GoldEdge", Root).Stretch(0, 0, 1, 1);
            edge.AddImage(catalog.Panel, Palette.Lantern, true);
            _edge = edge.gameObject;
            _edge.SetActive(false);
            _faceRect = UiKit.Rect("Card", Root).Stretch(0, 0, 1, 1, 0, 8, 0, 0);
            _face = _faceRect.AddImage(catalog.Panel, Palette.Card, true);

            _title = UiKit.Rect("Title", Root).Stretch(0, 1, 1, 1, 36, -(TitleTop + TitleOneLine), TitleRight, TitleTop)
                .AddText(L10n.T("quest." + data.Id), UiKit.TextTitle, Palette.Ink, TextAnchor.LowerLeft, FontStyle.Bold);
            _title.OneLineBetween(UiKit.TextFloor, UiKit.TextTitle);

            var track = UiKit.Rect("Track", Root).Band(36, 300, 76, 16);
            track.AddImage(catalog.Panel, Palette.Track, true);
            _track = track.gameObject;
            _fill = UiKit.Rect("Fill", track).Stretch(0, 0, 0, 1);
            _fill.AddImage(catalog.Panel, Palette.Moss, true);
            _count = UiKit.Rect("Count", Root).Place(1f, 0f, -166, 84, 292, 48)
                .AddText("", UiKit.TextBody, Palette.InkSoft, TextAnchor.MiddleRight, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);

            CarrotChip = Chip(Root, catalog, "Carrots", 36, 224, catalog.Currency, Color.white, out _carrots);
            CloverChip = Chip(Root, catalog, "Clovers", 272, 136, catalog.Clover != null ? catalog.Clover : catalog.Round, catalog.Clover != null ? Color.white : Palette.Moss, out _clovers);
            GoldenChip = Chip(Root, catalog, "Golden", 420, 136, catalog.GoldenCarrot != null ? catalog.GoldenCarrot : catalog.Currency, catalog.GoldenCarrot != null ? Color.white : Palette.Lantern, out _golden);
            JarChip = Chip(Root, catalog, "Jars", 272, 136, null, new Color(0, 0, 0, 0), out _jars);
            IncomeView.JarIcon(JarChip, catalog, "Jar", 42f, 0f, 0.5f, 28, 0);

            var claim = UiKit.Rect("Claim", Root).Place(1f, 0.5f, -146, 4, 236, 116);
            Claim = UiKit.Chunky(claim, catalog.Panel, () => onClaim(_index));
            _claimLabel = UiKit.Rect("Text", Claim.FaceRect).Stretch(0, 0, 1, 1)
                .AddText(L10n.T("quest.claim"), UiKit.TextTitle, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);

            var done = UiKit.Rect("Done", Root).Place(1f, 1f, -146, -48, 236, 56);
            done.AddImage(catalog.Panel, Chained ? Palette.Lantern : Palette.Track, true);
            UiKit.Rect("Text", done).Stretch(0, 0, 1, 1).AddText(L10n.T(Chained ? "quest.tier.done" : "quest.claimed"), UiKit.TextBody, Chained ? Palette.Ink : Palette.InkSoft, TextAnchor.MiddleCenter, FontStyle.Bold);
            _done = done.gameObject;
            _done.SetActive(false);
        }

        static RectTransform Chip(RectTransform root, GameCatalog catalog, string name, float x, float width, Sprite icon, Color tint, out Text text)
        {
            var chip = UiKit.Rect(name, root).Place(0f, 0f, x + width / 2f, 44, width, 48);
            chip.AddImage(catalog.Panel, Palette.Track, true);
            UiKit.Rect("Icon", chip).Place(0f, 0.5f, 28, 0, 36, 36).AddImage(icon, tint).preserveAspect = true;
            text = UiKit.Rect("Text", chip).Stretch(0, 0, 1, 1, 52, 0, 12, 0)
                .AddText("", UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);
            return chip;
        }

        void FitTitle()
        {
            float width = _title.rectTransform.rect.width;
            if (width <= 0f || (_titleFitFor == _title.text && Mathf.Abs(_titleFitWidth - width) < 0.5f)) return;
            _titleFitFor = _title.text;
            _titleFitWidth = width;
            TextGenerationSettings settings = _title.GetGenerationSettings(Vector2.zero);
            settings.resizeTextForBestFit = false;
            settings.fontSize = UiKit.TextFloor;
            settings.horizontalOverflow = HorizontalWrapMode.Overflow;
            float unit = Mathf.Max(0.0001f, _title.pixelsPerUnit);
            bool two = _title.cachedTextGeneratorForLayout.GetPreferredWidth(_title.text, settings) / unit > width;
            float box = two ? TitleTwoLines : TitleOneLine;
            _title.rectTransform.Stretch(0, 1, 1, 1, 36, -(TitleTop + box), TitleRight, TitleTop);
            float height = RowHeight + box - TitleOneLine;
            if (!Mathf.Approximately(_layout.preferredHeight, height))
            {
                _layout.preferredHeight = height;
                _layout.minHeight = height;
                LayoutRebuilder.MarkLayoutForRebuild(Root);
            }
        }

        public void Refresh(IReadOnlyList<QuestDef> quests, IReadOnlyList<StationDef> defs, GameState s, Modifiers m, float dt)
        {
            QuestDef q = quests[_index];
            bool claimed = Quests.IsClaimed(q, s);
            bool show = (q.Daily || q.Chained || !claimed) && Quests.IsAvailable(q, s.MaxDaySeen);
            if (_root.activeSelf != show) _root.SetActive(show);
            CanClaim = false;
            if (!show) return;

            double target = Quests.TargetOf(q, s);
            double progress = Math.Min(Quests.Progress(q, defs, s), target);
            bool complete = Quests.IsComplete(q, defs, s);
            float fraction = target > 0d ? (float)(progress / target) : 0f;
            if (claimed) fraction = 1f;
            CanClaim = complete && !claimed;

            _shown = dt < 0f ? fraction : Mathf.Lerp(_shown, fraction, Mathf.Clamp01(dt * 8f));
            _fill.anchorMax = new Vector2(Mathf.Clamp01(_shown), 1f);
            if (q.Chained)
            {
                int tiers = Quests.TiersOf(q), reached = Math.Min(tiers, Quests.TiersClaimed(q, s) + (claimed ? 0 : 1));
                _title.text = L10n.T("quest.tier", L10n.T("quest." + _id), reached, tiers);
                _count.text = L10n.T("quest." + _id + ".count", new BigNum(progress).Short(), new BigNum(target).Short(), target);
            }
            else _count.text = claimed ? L10n.T("quest.done") : new BigNum(progress).Short() + " / " + new BigNum(target).Short();
            FitTitle();

            bool finished = q.Chained && claimed;
            if (_edge.activeSelf != finished)
            {
                _edge.SetActive(finished);
                _faceRect.Stretch(0, 0, 1, 1, finished ? EdgeWidth : 0, 8, finished ? EdgeWidth : 0, finished ? EdgeWidth : 0);
            }
            _carrots.text = "+" + Quests.RewardOf(q, defs, s, m).Short();
            if (CarrotChip.gameObject.activeSelf == finished) CarrotChip.gameObject.SetActive(!finished);
            int clovers = finished ? 0 : Quests.CloversNow(q, s), jars = finished ? 0 : Quests.JarsNow(q, s), golden = finished ? 0 : Quests.GoldenNow(q, s);
            _clovers.text = "+" + clovers;
            if (CloverChip.gameObject.activeSelf != (clovers > 0)) CloverChip.gameObject.SetActive(clovers > 0);
            _jars.text = "+" + jars;
            if (JarChip.gameObject.activeSelf != (jars > 0)) JarChip.gameObject.SetActive(jars > 0);
            _golden.text = "+" + golden;
            if (clovers == 0 && jars == 0) GoldenChip.anchoredPosition = new Vector2(272 + 68, 44); else GoldenChip.anchoredPosition = new Vector2(420 + 68, 44);
            if (GoldenChip.gameObject.activeSelf != (golden > 0)) GoldenChip.gameObject.SetActive(golden > 0);

            if (Claim.Root.gameObject.activeSelf != CanClaim) Claim.Root.gameObject.SetActive(CanClaim);
            Claim.SetEnabled(CanClaim);
            _claimLabel.color = ChunkyButton.InkFor(CanClaim);
            if (_track.activeSelf == CanClaim) _track.SetActive(!CanClaim);
            if (_count.gameObject.activeSelf == CanClaim) _count.gameObject.SetActive(!CanClaim);
            if (_done.activeSelf != claimed) _done.SetActive(claimed);
            _face.color = CanClaim ? Palette.Mix(Palette.Lantern, Palette.Paper, 0.55f) : finished ? Palette.Mix(Palette.Lantern, Palette.Paper, 0.82f) : (claimed ? Palette.Mix(Palette.Card, Palette.CardLip, 0.45f) : Palette.Card);
        }
    }
}
