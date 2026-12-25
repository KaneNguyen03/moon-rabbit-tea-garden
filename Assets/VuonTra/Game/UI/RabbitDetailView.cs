using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed partial class RabbitDetailView
    {
        readonly GameObject _root;
        readonly RectTransform _card, _body;
        readonly GameCatalog _catalog;
        readonly PersonalityBook _likes;
        readonly Tweens _tweens;
        readonly Action<long> _onLevelUp, _onLevelMax, _onRename, _onRest, _onWash;
        readonly Action<long, ItemSlot> _onSlot;
        readonly Action<long, int> _onAssign, _onDye;
        long _rabbitId;
        string _kindId, _signature;

        public bool IsOpen => Sheet.IsOpen;
        public BottomSheet Sheet { get; private set; }
        public long RabbitId => _rabbitId;
        public Action<long> OnFeed;
        public RectTransform FeedButton { get; private set; }
        public RectTransform BondChip { get; private set; }

        public RabbitDetailView(RectTransform canvas, GameCatalog catalog, Tweens tweens, Action<long> onLevelUp, Action<long> onLevelMax, Action<long> onRename,
            Action<long, ItemSlot> onSlot, Action<long, int> onAssign, Action<long> onRest, Action<long, int> onDye, Action<long> onWash)
        {
            _catalog = catalog;
            _likes = catalog.Personalities != null ? catalog.Personalities.ToBook() : PersonalityBook.Empty;
            _tweens = tweens;
            _onLevelUp = onLevelUp;
            _onLevelMax = onLevelMax;
            _onRename = onRename;
            _onSlot = onSlot;
            _onAssign = onAssign;
            _onRest = onRest;
            _onDye = onDye;
            _onWash = onWash;

            Sheet = new BottomSheet(canvas, "RabbitSheet", catalog, tweens, 1520f, OnClosed, 0.6f);
            _root = Sheet.Root;
            _card = Sheet.Card;
            var close = UiKit.Rect("Close", _card).Place(1f, 1f, -CloseInset, -CloseInset, CloseFace, CloseFace);
            UiKit.Touchable(close, CloseFace, CloseFace);
            Image closeImage = close.AddImage(catalog.Round, Palette.Track);
            closeImage.raycastTarget = true;
            var closeButton = close.gameObject.AddComponent<Button>();
            closeButton.transition = Selectable.Transition.None;
            closeButton.targetGraphic = closeImage;
            closeButton.onClick.AddListener(Close);
            UiKit.Rect("Text", close).Stretch(0, 0, 1, 1).AddText("×", 48, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);

            _body = UiKit.Rect("Body", _card).Stretch(0, 0, 1, 1);
            _root.SetActive(false);
        }

        public void Open(IReadOnlyList<StationDef> defs, GameState s, long rabbitId)
        {
            if (Rabbits.Find(s, rabbitId) == null) return;
            _rabbitId = rabbitId;
            _kindId = null;
            Show(defs, s);
        }

        public void OpenKind(IReadOnlyList<StationDef> defs, GameState s, string kindId)
        {
            if (RabbitKinds.Find(kindId) == null) return;
            _rabbitId = 0;
            _kindId = kindId;
            Show(defs, s);
        }

        void Show(IReadOnlyList<StationDef> defs, GameState s)
        {
            _signature = null;
            Sheet.Open();
            _root.transform.SetAsLastSibling();
            Refresh(defs, s);
        }

        public void Close() => Sheet.Close();

        void OnClosed()
        {
            _rabbitId = 0;
            _kindId = null;
            FeedButton = BondChip = null;
            WishRow = null;
        }

        public void Refresh(IReadOnlyList<StationDef> defs, GameState s)
        {
            if (!IsOpen) return;
            Rabbit r = _kindId == null ? Rabbits.Find(s, _rabbitId) : null;
            bool mergedAwayWhileOpen = _kindId == null && r == null;
            if (mergedAwayWhileOpen)
            {
                Close();
                return;
            }

            string signature = _kindId != null ? "kind:" + _kindId + L10n.Code : Signature(defs, s, r);
            if (signature == _signature) return;
            _signature = signature;
            for (int i = _body.childCount - 1; i >= 0; i--)
            {
                GameObject child = _body.GetChild(i).gameObject;
                child.SetActive(false);
                if (Application.isPlaying) UnityEngine.Object.Destroy(child);
                else UnityEngine.Object.DestroyImmediate(child);
            }
            FeedButton = BondChip = null;
            WishRow = null;
            if (_kindId != null) BuildKind(defs, RabbitKinds.Find(_kindId));
            else BuildRabbit(defs, s, r);
        }

        string Signature(IReadOnlyList<StationDef> defs, GameState s, Rabbit r)
        {
            var sb = new StringBuilder();
            sb.Append(r.Id).Append(r.Tier).Append(r.Kind).Append(':').Append(r.Level).Append(':').Append(r.Station).Append(':').Append(r.Name).Append(':').Append(r.Affection).Append(L10n.Code);
            sb.Append(':').Append(Rabbits.LevelsAffordable(r, Simulation.Budget(s), out _));
            sb.Append(s.Coins >= Rabbits.LevelCost(r) ? '+' : '-');
            sb.Append(':').Append(r.Dye).Append(s.GoldenCarrots >= Shop.DyeCost ? '+' : '-');
            int best = Fishing.BestInBasket(s);
            sb.Append(":f").Append(best).Append('x').Append(best >= 0 ? s.Fish[best] : 0);
            foreach (Item item in s.Items) sb.Append(item.Id).Append('>').Append(item.WornBy).Append(';');
            WishSignature(sb, s, r);
            for (int i = 0; i < defs.Count; i++)
            {
                Rabbit there = Rabbits.AtStation(s, i);
                sb.Append(s.Levels[i] > 0 && !Layout.IsStored(defs, s, i) ? '1' : '0').Append(there != null ? there.Id : 0).Append(',');
            }
            return sb.ToString();
        }

        public const float CloseInset = 66f, CloseFace = 100f, RenameFace = 64f, RenameX = 306f, NameLeft = 420f, NameRight = CloseInset + CloseFace / 2f + 12f;

        Text Line(string name, float y, float height, string text, int size, Color color, FontStyle style = FontStyle.Normal, float left = 420f, float right = 110f)
        {
            Text t = UiKit.Rect(name, _body).Stretch(0, 1, 1, 1, left, -(y + height), right, y)
                .AddText(text, size, color, TextAnchor.MiddleLeft, style);
            t.FitBetween(size - 12, size);
            return t;
        }

        void BuildRabbit(IReadOnlyList<StationDef> defs, GameState s, Rabbit r)
        {
            long id = r.Id;
            Color tier = Palette.Tiers[r.Tier];
            bool inTrade = Rabbits.InTrade(defs, r);
            RabbitTrade trade = Rabbits.TradeOf(r);

            var holder = UiKit.Rect("Portrait", _body).Place(0f, 1f, 216, -236, 360, 360);
            RabbitGridView.Portrait(holder, _catalog, s, r, 0, 0, 360);

            Line("Name", 56, 60, r.Name, 46, Palette.Ink, FontStyle.Bold, NameLeft, NameRight);
            float renameX = Mathf.Min(RenameX, (_body.rect.width - BottomSheet.HandleWidth) / 2f - UiKit.TouchGap - UiKit.MinTouch / 2f);
            var pencil = UiKit.Rect("Rename", _body).Place(0f, 1f, renameX, -86, RenameFace, RenameFace);
            UiKit.Touchable(pencil, RenameFace, RenameFace);
            Image pencilImage = pencil.AddImage(_catalog.Round, Palette.Track);
            pencilImage.raycastTarget = true;
            var pencilButton = pencil.gameObject.AddComponent<Button>();
            pencilButton.transition = Selectable.Transition.None;
            pencilButton.targetGraphic = pencilImage;
            pencilButton.onClick.AddListener(() => _onRename(id));
            var shaft = UiKit.Rect("Shaft", pencil).Place(0.5f, 0.5f, 3, 3, 9, 30);
            shaft.localRotation = Quaternion.Euler(0, 0, -45);
            shaft.AddImage(_catalog.Panel, Palette.Ink, true);
            var tip = UiKit.Rect("Tip", pencil).Place(0.5f, 0.5f, -11, -11, 8, 8);
            tip.localRotation = Quaternion.Euler(0, 0, 45);
            tip.AddImage(null, Palette.CarrotLip);

            var plate = UiKit.Rect("Kind", _body).Stretch(0f, 1f, 1f, 1f, 420, -176, 20, 124);
            plate.AddImage(_catalog.Panel, tier, true);
            UiKit.Rect("Text", plate).Stretch(0, 0, 1, 1, 8, 0, 8, 0)
                .AddText(L10n.T("detail.kind", L10n.Kind(r), L10n.Rarity(r.Tier)), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold)
                .FitOneLine(_body.rect.width - 440 - 16, UiKit.TextFloor);

            Line("Worth", 186, 54, L10n.T("detail.worth", UiKit.Times(Rabbits.WorkMultiplier(defs, s, r))), 40, Palette.Ink, FontStyle.Bold, 420, 30);

            var tradeChip = UiKit.Rect("Trade", _body).Stretch(0f, 1f, 1f, 1f, 420, -300, 30, 250);
            tradeChip.AddImage(_catalog.Panel, inTrade ? Palette.Lantern : Palette.Track, true);
            Image tradeIcon = UiKit.Rect("Icon", tradeChip).Place(0f, 0.5f, 28, 0, 30, 30).AddImage(_catalog.TradeIcon(trade), Palette.Ink);
            tradeIcon.preserveAspect = true;
            UiKit.Rect("Text", tradeChip).Stretch(0, 0, 1, 1, 52, 0, 10, 0)
                .AddText(L10n.Trade(trade) + (inTrade ? L10n.T("rabbits.intrade", UiKit.Times(Rabbits.TradeBonus)) : ""), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold)
                .OneLineBetween(UiKit.TextFloor, UiKit.TextBody);

            var bond = UiKit.Rect("Bond", _body).Stretch(0f, 1f, 1f, 1f, 420, -372, 30, 310);
            bond.AddImage(_catalog.Panel, Palette.Alpha(Palette.Paper, 0.92f), true);
            UiKit.Rect("Text", bond).Stretch(0, 0, 1, 1, 6, 12, 6, 0)
                .AddText(Rabbits.Hearts(r.Affection), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            BondChip = bond;
            BondBar(bond, r);

            List<int> suited = Rabbits.SuitedStations(defs, s, r);
            if (suited.Count > 0)
            {
                var names = new StringBuilder();
                for (int k = 0; k < suited.Count && k < 3; k++) names.Append(k > 0 ? ", " : "").Append(L10n.Station(defs[suited[k]].Id));
                Line("Suits", 376, 58, L10n.T("rabbits.suits", names.ToString()), UiKit.TextSmall, RabbitGridView.Quiet, FontStyle.Normal, 420, 30);
            }

            AddSlot(s, r, ItemSlot.Hat, SlotHatX);
            AddSlot(s, r, ItemSlot.Charm, SlotCharmX);
            AddFeed(s, r);

            bool maxed = Rabbits.IsMaxLevel(r);
            int cap = Rabbits.LevelCaps[r.Tier];
            Line("Level", LevelTop, 50, L10n.T("detail.level", r.Level, cap) + L10n.LevelStars(r), UiKit.TextBody, Palette.Ink, FontStyle.Bold, 44, 44);
            var track = UiKit.Rect("LevelBar", _body).Stretch(0, 1, 1, 1, 44, -(LevelTop + 76), 44, LevelTop + 56);
            track.AddImage(_catalog.Panel, Palette.Track, true);
            UiKit.Rect("Fill", track).Stretch(0, 0, Mathf.Clamp01(r.Level / (float)cap), 1).AddImage(_catalog.Panel, tier, true);
            BigNum cost = Rabbits.LevelCost(r);
            bool afford = !maxed && s.Coins >= cost;
            float half = (_body.rect.width - 88f - 16f) / 2f;
            var up = UiKit.Rect("LevelUp", _body).Place(0f, 1f, 44f + half / 2f, -(LevelTop + 90 + UiKit.MinTouch / 2f), half, UiKit.MinTouch);
            ChunkyButton upButton = UiKit.Chunky(up, _catalog.Panel, () => _onLevelUp(id));
            upButton.SetEnabled(afford);
            upButton.SetShort(!maxed && !afford);
            Color ink = ChunkyButton.InkFor(afford);
            UiKit.Rect("Top", upButton.FaceRect).Stretch(0, 0, 0.55f, 1, 18, 0, 4, 0)
                .AddText(maxed ? L10n.T("rabbits.maxlevel") : (afford ? L10n.T("rabbits.levelup") : L10n.T("need.more")), UiKit.TextSmall, ink, TextAnchor.MiddleLeft, FontStyle.Bold)
                .OneLineBetween(UiKit.TextFloor, UiKit.TextSmall);
            UiKit.Rect("Cost", upButton.FaceRect).Stretch(0.55f, 0, 1, 1, 4, 0, 18, 0)
                .AddText(maxed ? "" : (afford ? cost.Short() : (cost - s.Coins).Short()), UiKit.TextBody, ink, TextAnchor.MiddleRight, FontStyle.Bold)
                .OneLineBetween(UiKit.TextFloor, UiKit.TextBody);

            BigNum manyCost = BigNum.Zero;
            int many = maxed ? 0 : Rabbits.LevelsAffordable(r, Simulation.Budget(s), out manyCost);
            var max = UiKit.Rect("LevelMax", _body).Place(1f, 1f, -(44f + half / 2f), -(LevelTop + 90 + UiKit.MinTouch / 2f), half, UiKit.MinTouch);
            ChunkyButton maxButton = UiKit.Chunky(max, _catalog.Panel, () => _onLevelMax(id));
            maxButton.SetEnabled(many > 1);
            Color maxInk = ChunkyButton.InkFor(many > 1);
            UiKit.Rect("Top", maxButton.FaceRect).Stretch(0, 0.5f, 1, 1, 8, 0, 8, 2)
                .AddText(L10n.T("mode.max"), UiKit.TextBody, maxInk, TextAnchor.MiddleCenter, FontStyle.Bold)
                .OneLineBetween(UiKit.TextFloor, UiKit.TextBody);
            UiKit.Rect("Sub", maxButton.FaceRect).Stretch(0, 0, 1, 0.5f, 8, 4, 8, 0)
                .AddText(many > 1 ? L10n.T("rabbits.levelmax", many, manyCost.Short()) : "", UiKit.TextSmall, maxInk, TextAnchor.MiddleCenter, FontStyle.Bold)
                .OneLineBetween(UiKit.TextFloor, UiKit.TextSmall);

            bool working = r.Station >= 0 && r.Station < defs.Count;
            string where = working ? L10n.T("detail.working", L10n.Station(defs[r.Station].Id))
                : RestSpots.IsSeated(s, r) ? L10n.T("detail.resting.share", RabbitGridView.Percent(RestSpots.BonusOf(r)))
                : L10n.T("detail.resting");
            TemperLine(Rabbits.KindOf(r), LevelTop + 226, 58, 44, 330, TextAnchor.MiddleLeft);
            Line("Where", LevelTop + 286, 64, where, UiKit.TextBody, Palette.Ink, FontStyle.Bold, 44, 330);
            if (working)
            {
                var rest = UiKit.Rect("Rest", _body).Place(1f, 1f, -174, -(LevelTop + 280), 260, 68);
                UiKit.Secondary(rest, _catalog.Panel, L10n.T("rabbits.rest"), () => _onRest(id));
            }

            bool canDye = s.GoldenCarrots >= Shop.DyeCost;
            var dyeRow = UiKit.Rect("Dye", _body).Stretch(0, 1, 1, 1, 44, -(LevelTop + 460), 44, LevelTop + 354);
            Text dyeLabel = UiKit.Rect("Label", dyeRow).Stretch(0, 0.62f, 0.72f, 1)
                .AddText(canDye ? L10n.T("detail.dye", Shop.DyeCost) : L10n.T("detail.dye.need", Shop.DyeCost), UiKit.TextSmall, canDye ? Palette.Ink : RabbitGridView.Quiet, TextAnchor.MiddleLeft, FontStyle.Bold);
            dyeLabel.resizeTextForBestFit = true;
            dyeLabel.resizeTextMinSize = UiKit.TextFloor;
            dyeLabel.resizeTextMaxSize = UiKit.TextSmall;
            var dots = UiKit.Rect("Dots", dyeRow).Stretch(0, 0, 0.72f, 0.62f);
            for (int i = 0; i < Shop.Dyes.Length; i++)
            {
                int dye = i;
                bool worn = r.Dye == i;
                var dot = UiKit.Rect("Dot " + i, dots).Place((i + 0.5f) / Shop.Dyes.Length, 0.5f, 0, 0, 56, 56);
                Image hit = dot.AddImage(null, new Color(0, 0, 0, 0));
                hit.raycastTarget = true;
                var dotButton = dot.gameObject.AddComponent<Button>();
                dotButton.transition = Selectable.Transition.None;
                dotButton.targetGraphic = hit;
                dotButton.interactable = canDye && !worn;
                dotButton.onClick.AddListener(() => _onDye(id, dye));
                UiKit.Touchable(dot, 56, 56);
                var ring = UiKit.Rect("Ring", dot).Stretch(0, 0, 1, 1, -7, -7, -7, -7);
                ring.AddImage(_catalog.Round, Palette.Ink);
                ring.gameObject.SetActive(worn);
                Color swatch = Palette.Hex(Shop.Dyes[i].Hex);
                UiKit.Rect("Fill", dot).Stretch(0, 0, 1, 1).AddImage(_catalog.Round, canDye || worn ? swatch : Palette.Alpha(swatch, 0.45f));
            }
            var wash = UiKit.Rect("Wash", dyeRow).Stretch(0.74f, 0, 1, 1);
            Button washButton = UiKit.TextButton(wash, L10n.T("detail.wash"), () => _onWash(id), UiKit.TextBody);
            washButton.interactable = r.Dye >= 0;
            if (r.Dye < 0) foreach (Graphic g in wash.GetComponentsInChildren<Graphic>()) if (g.transform != wash && g.color.a > 0f) g.color = Palette.Alpha(RabbitGridView.Quiet, 0.7f);

            var scrollRt = UiKit.Rect("Stations", _body).Stretch(0, 0, 1, 1, 0, 30, 0, LevelTop + 470);
            scrollRt.AddImage(null, new Color(0, 0, 0, 0)).raycastTarget = true;
            var scroll = scrollRt.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.scrollSensitivity = 40f;
            scrollRt.gameObject.AddComponent<RectMask2D>();
            var content = UiKit.Rect("Content", scrollRt).Stretch(0, 1, 1, 1);
            content.pivot = new Vector2(0.5f, 1f);
            scroll.content = content;
            scroll.viewport = scrollRt;

            var open = new List<int>();
            for (int i = 0; i < defs.Count; i++) if (s.Levels[i] > 0 && !Layout.IsStored(defs, s, i)) open.Add(i);
            open.Sort((a, b) =>
            {
                bool sa = Rabbits.Suits(defs, r, a), sb = Rabbits.Suits(defs, r, b);
                return sa != sb ? (sa ? -1 : 1) : a.CompareTo(b);
            });
            const float rowH = 92f;
            float top = AddWish(content, defs, s, r);
            float bottom = top + open.Count * rowH;
            bottom = AddMemories(content, s, r, bottom);
            content.sizeDelta = new Vector2(0, bottom + 10f);
            for (int n = 0; n < open.Count; n++)
            {
                int station = open[n];
                bool suits = Rabbits.Suits(defs, r, station), here = r.Station == station;
                Rabbit there = Rabbits.AtStation(s, station);
                var row = UiKit.Rect("Station " + defs[station].Id, content).Stretch(0, 1, 1, 1, 30, -(top + n * rowH + rowH - 6f), 30, top + n * rowH);
                Image rowImage = row.AddImage(_catalog.Panel, here ? Palette.Mix(Palette.Moss, Palette.Paper, 0.45f) : (suits ? Palette.Mix(Palette.Lantern, Palette.Paper, 0.55f) : Palette.Card), true);
                rowImage.raycastTarget = true;
                if (!here)
                {
                    var rowButton = row.gameObject.AddComponent<Button>();
                    rowButton.transition = Selectable.Transition.None;
                    rowButton.targetGraphic = rowImage;
                    rowButton.onClick.AddListener(() => _onAssign(id, station));
                }
                if (_catalog.Stations[station].Prop != null)
                    UiKit.Rect("Icon", row).Place(0f, 0.5f, 52, 0, 64, 64).AddImage(_catalog.Stations[station].Prop, Color.white).preserveAspect = true;
                Text rowName = UiKit.Rect("Name", row).Stretch(0, 0, 0.56f, 1, 100, 0, 0, 0)
                    .AddText(L10n.Station(defs[station].Id), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
                rowName.resizeTextForBestFit = true;
                rowName.resizeTextMinSize = UiKit.TextFloor;
                rowName.resizeTextMaxSize = UiKit.TextSmall;
                string note = here ? L10n.T("detail.here")
                    : (suits ? L10n.T("detail.suits", UiKit.Times(Rabbits.TradeBonus)) + (there != null ? " · " + there.Name : "")
                             : (there != null ? L10n.T("detail.taken", there.Name) : L10n.T("detail.free")));
                Text rowNote = UiKit.Rect("Note", row).Stretch(0.56f, 0, 1, 1, 8, 0, 20, 0)
                    .AddText(note, UiKit.TextSmall, suits || here ? Palette.Ink : RabbitGridView.Quiet, TextAnchor.MiddleRight, suits ? FontStyle.Bold : FontStyle.Normal);
                rowNote.resizeTextForBestFit = true;
                rowNote.resizeTextMinSize = UiKit.TextFloor;
                rowNote.resizeTextMaxSize = UiKit.TextSmall;
            }
        }

        void BondBar(RectTransform bond, Rabbit r)
        {
            int hearts = Rabbits.HeartsOf(r);
            float share = 1f;
            if (hearts < Rabbits.HeartMax)
            {
                int from = Rabbits.PointsFor(hearts), to = Rabbits.PointsFor(hearts + 1);
                share = Mathf.Clamp01((Mathf.Max(0, r.Affection) - from) / (float)Mathf.Max(1, to - from));
            }
            var track = UiKit.Rect("Bar", bond).Stretch(0, 0, 1, 0, 14, 4, 14, -11);
            track.AddImage(_catalog.Panel, Palette.Mix(Palette.Track, Palette.Ink, 0.15f), true);
            UiKit.Rect("Fill", track).Stretch(0, 0, share, 1).AddImage(_catalog.Panel, Palette.Blush, true);
        }

        void AddFeed(GameState s, Rabbit r)
        {
            long id = r.Id;
            int best = Fishing.BestInBasket(s);
            bool full = Rabbits.FullHearts(r) || r.Affection >= Rabbits.AffectionMax;
            bool leaf = full && best >= 0 && Fishing.MakesLeaf(best);
            bool can = best >= 0 && Fishing.CanFeed(s, r, best);
            var feed = UiKit.Rect("Feed", _body).Stretch(0f, 1f, 1f, 1f, FeedLeft, -(SlotTop + FeedHeight), 30, SlotTop);
            FeedButton = feed;
            ChunkyButton button = UiKit.Chunky(feed, _catalog.Panel, () => OnFeed?.Invoke(id));
            button.SetEnabled(can);
            Color ink = ChunkyButton.InkFor(can);
            Sprite fish = best >= 0 ? _catalog.FishSprite(best) : null;
            float textLeft = 14f;
            if (fish != null)
            {
                UiKit.Rect("Fish", button.FaceRect).Place(0f, 0.5f, 46, 0, 68, 56).AddImage(fish, Color.white).preserveAspect = true;
                textLeft = 84f;
            }
            Text label = UiKit.Rect("Top", button.FaceRect).Stretch(0, 1, 1, 1, textLeft, -54, can ? FeedPointsWidth + 18f : 12, 6)
                .AddText(L10n.T("feed.button"), UiKit.TextBody, ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = UiKit.TextFloor;
            label.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
            UiKit.Rect("Points", button.FaceRect).Stretch(1, 1, 1, 1, -(FeedPointsWidth + 12f), -54, 12, 6)
                .AddText(can && !leaf ? L10n.T("feed.points", Fishing.Points[best]) : "", UiKit.TextSmall, ink, TextAnchor.MiddleRight, FontStyle.Bold)
                .OneLineBetween(UiKit.TextFloor, UiKit.TextSmall);
            string sub = leaf ? L10n.T("feed.leaf") : full ? L10n.T("feed.full") : best < 0 ? L10n.T("feed.empty") : L10n.T("feed.with", L10n.T("fish." + best), s.Fish[best]);
            Text subText = UiKit.Rect("Sub", button.FaceRect).Stretch(0, 0, 1, 1, textLeft, 6, 12, 56)
                .AddText(sub, UiKit.TextSmall, ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            subText.verticalOverflow = VerticalWrapMode.Truncate;
            subText.resizeTextForBestFit = true;
            subText.resizeTextMinSize = UiKit.TextFloor;
            subText.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
        }

        void AddSlot(GameState s, Rabbit r, ItemSlot slot, float x)
        {
            long id = r.Id;
            Item worn = Items.Worn(s, r.Id, slot);
            var rt = UiKit.Rect(slot.ToString(), _body).Place(0f, 1f, x, -(SlotTop + 46), 92, 92);
            UiKit.Touchable(rt, 92, 92);
            Image img = rt.AddImage(_catalog.Round, worn != null ? Palette.Mix(Palette.Tiers[worn.Tier], Palette.Paper, 0.25f) : Palette.Track);
            img.raycastTarget = true;
            var b = rt.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.targetGraphic = img;
            b.onClick.AddListener(() => _onSlot(id, slot));
            Sprite icon = worn != null ? _catalog.ItemIcon(worn.DefId) : null;
            if (icon != null) UiKit.Rect("Icon", rt).Stretch(0, 0, 1, 1, 13, 13, 13, 13).AddImage(icon, Color.white).preserveAspect = true;
            else UiKit.Rect("Plus", rt).Stretch(0, 0, 1, 1).AddText("+", 46, RabbitGridView.Quiet, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiKit.Rect(slot + " Label", _body).Place(0f, 1f, x, -(SlotTop + 122), 160, 52).AddText(ItemPickerView.SlotName(slot), UiKit.TextSmall, RabbitGridView.Quiet, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        void BuildKind(IReadOnlyList<StationDef> defs, RabbitKind kind)
        {
            var tile = UiKit.Rect("Tile", _body).Place(0.5f, 1f, 0, -330, 440, 440);
            tile.AddImage(_catalog.Panel, Palette.Tiers[kind.Tier], true);
            UiKit.Rect("Back", tile).Stretch(0, 0, 1, 1, 12, 12, 12, 12).AddImage(_catalog.Panel, Palette.Mix(Palette.Paper, Color.white, 0.35f), true);
            UiKit.Rect("Art", tile).Stretch(0, 0, 1, 1, 26, 22, 26, 22).AddImage(_catalog.KindSprite(kind.Id), Color.white).preserveAspect = true;
            UiKit.Stars(tile, kind.Tier, 0.5f, 0f, 0, 30, 24);

            Text name = UiKit.Rect("Name", _body).Stretch(0, 1, 1, 1, 60, -650, 60, 580)
                .AddText(L10n.T("kind." + kind.Id), 48, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            name.resizeTextForBestFit = true;
            name.resizeTextMinSize = UiKit.TextFloor;
            name.resizeTextMaxSize = 48;
            var plate = UiKit.Rect("Tier", _body).Place(0.5f, 1f, 0, -700, TierPillWidth, 54);
            plate.AddImage(_catalog.Panel, Palette.Tiers[kind.Tier], true);
            UiKit.Rect("Text", plate).Stretch(0, 0, 1, 1, 12, 0, 12, 0)
                .AddText(L10n.T("album.kind.tier", L10n.Rarity(kind.Tier), UiKit.Times(Rabbits.Multipliers[kind.Tier])), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold)
                .FitOneLine(TierPillWidth - 24, UiKit.TextFloor);

            var tradeChip = UiKit.Rect("Trade", _body).Place(0.5f, 1f, 0, -776, 360, 50);
            tradeChip.AddImage(_catalog.Panel, Palette.Lantern, true);
            Image tradeIcon = UiKit.Rect("Icon", tradeChip).Place(0f, 0.5f, 34, 0, 32, 32).AddImage(_catalog.TradeIcon(kind.Trade), Palette.Ink);
            tradeIcon.preserveAspect = true;
            UiKit.Rect("Text", tradeChip).Stretch(0, 0, 1, 1, 60, 0, 12, 0).AddText(L10n.Trade(kind.Trade), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);

            var names = new StringBuilder();
            for (int i = 0; i < defs.Count; i++)
                if (defs[i].Trade == kind.Trade) names.Append(names.Length > 0 ? ", " : "").Append(L10n.Station(defs[i].Id));
            TemperLine(kind.Id, 812, 44, 70, 70, TextAnchor.MiddleCenter);
            Text about = UiKit.Rect("About", _body).Stretch(0, 1, 1, 1, 70, -1040, 70, 870)
                .AddText(L10n.T("album.kind.about", UiKit.Times(Rabbits.TradeBonus), names.ToString()), UiKit.TextBody, RabbitGridView.Quiet, TextAnchor.UpperCenter);
            about.horizontalOverflow = HorizontalWrapMode.Wrap;
        }

        public static string TemperText(PersonalityBook likes, string kindId)
        {
            if (likes == null || !likes.TryGet(kindId, out Liking like)) return null;
            return L10n.T("detail.temper", L10n.Temper(like.Personality), L10n.Station(like.Favourite));
        }

        void TemperLine(string kindId, float y, float height, float left, float right, TextAnchor anchor)
        {
            string text = TemperText(_likes, kindId);
            if (text == null) return;
            RectTransform rt = UiKit.Rect("Temper", _body).Stretch(0, 1, 1, 1, left, -(y + height), right, y);
            Text t = rt.AddText(text, TemperSize, Palette.Ink, anchor, FontStyle.Bold);
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = TemperLeast;
            t.resizeTextMaxSize = UiKit.Scaled(TemperSize);
        }

        public const int TemperSize = UiKit.TextSmall, TemperLeast = UiKit.TextFloor;
        const float TierPillWidth = 520f, SlotTop = 440f, SlotHatX = 90f, SlotCharmX = 258f, FeedLeft = 346f, FeedHeight = 160f, FeedPointsWidth = 190f, LevelTop = 610f;
    }
}
