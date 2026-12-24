using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed class ShopView
    {
        public BottomSheet Sheet { get; private set; }
        public bool IsOpen => Sheet.IsOpen;

        readonly GameCatalog _catalog;
        readonly Tweens _tweens;
        readonly Text _have, _giftTitle, _giftSub, _giftLabel, _goldenLabel, _odds, _visitorName, _visitorSub, _visitorLabel, _visitorNew;
        readonly ChunkyButton _gift, _golden, _buy;
        readonly RectTransform _visitorPortrait;
        readonly Func<long> _today;
        readonly Func<double> _hoursLeft;
        GameObject _portrait;

        sealed class DayTile { public Image Plate, Ring, Golden, Hat, Clover; public Text Day, Amount; public GameObject Tick; }
        readonly DayTile[] _days = new DayTile[Shop.WeekDays];
        public const float DayTileWidth = 114f, DayTileHeight = 172f, DayTileGap = 8f;

        sealed class HatTile { public ItemDef Def; public Button Button; public Image Plate, PriceChip; public Text Price; public GameObject Owned; }
        readonly List<HatTile> _hats = new List<HatTile>();
        readonly Action<string> _onBuyItem;
        string _armed;
        float _armedAt;
        public const float ConfirmSeconds = 2f;
        GameState _last;

        sealed class DecorTile { public DecorKind Kind; public Button Button; public Image Plate, PriceChip; public Text Price, OwnedText; public GameObject Owned; }
        readonly List<DecorTile> _decor = new List<DecorTile>();
        readonly Action<string> _onBuyDecor;
        readonly Action<int> _onLanternColor;
        readonly List<Button> _lanternDots = new List<Button>();
        readonly List<GameObject> _lanternRings = new List<GameObject>();
        sealed class JarTile { public Button Button; public Image Plate, PriceChip; public Text Price, LeftText; public GameObject Left; }
        JarTile _jar;
        readonly Action _onBuyJar;
        public const string JarKey = "jar";
        public const float OddsHeight = 180f, ShopButtonWidth = 300f;
        const float DecorGrow = 60f, LanternPitch = 80f, LanternsWidth = LanternPitch * 4f, TodayGrow = 50f, VisitorGrow = 120f, VisitorTop = 16f, VisitorHeadingDrop = 72f, VisitorNameDrop = 172f, VisitorBottom = 16f, VisitorRight = 360f;
        public const float Height = 1770f, BodyTop = 40f, RowsHeight = 2490f + VisitorGrow + TodayGrow + DecorGrow, TopClear = 150f;
        ScrollRect _scroll;
        public ScrollRect Scroll => _scroll;

        public ShopView(RectTransform canvas, GameCatalog catalog, Tweens tweens, Func<long> today, Func<double> hoursLeft, Action onGift, Action onGoldenSummon, Action onBuyVisitor,
            IReadOnlyList<ItemDef> items = null, Action<string> onBuyItem = null, Action<string> onBuyDecor = null, Action<int> onLanternColor = null, Action onBuyMore = null,
            Action onBuyJar = null)
        {
            _onBuyJar = onBuyJar;
            _catalog = catalog;
            _tweens = tweens;
            _today = today;
            _hoursLeft = hoursLeft;
            _onBuyItem = onBuyItem;
            _onBuyDecor = onBuyDecor;
            _onLanternColor = onLanternColor;
            Sheet = new BottomSheet(canvas, "Shop", catalog, tweens, Height, null);
            RectTransform card = Sheet.Card;
            var body = UiKit.Rect("Body", card).Stretch(0, 0, 1, 1, 0, 12, 0, BodyTop);
            body.AddImage(null, new Color(0, 0, 0, 0)).raycastTarget = true;
            body.gameObject.AddComponent<RectMask2D>();
            var rows = UiKit.Rect("Rows", body).Stretch(0, 1, 1, 1);
            _rows = rows;
            rows.pivot = new Vector2(0.5f, 1f);
            rows.sizeDelta = new Vector2(0f, RowsHeight);
            _scroll = body.gameObject.AddComponent<ScrollRect>();
            _scroll.content = rows;
            _scroll.viewport = body;
            _scroll.horizontal = false;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            _title = UiKit.Rect("Title", rows).Stretch(0, 1, 1, 1, 40, -80, 40, 0);
            _title.AddText(L10n.T("shop.title"), UiKit.TextTitle, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            var purse = UiKit.Rect("Have", rows).Stretch(0, 1, 1, 1, 40, -236, 40, 110);
            _purseRow = purse;
            if (catalog.GoldenCarrot != null) UiKit.Rect("Icon", purse).Place(0f, 0.5f, 22, 0, 40, 40).AddImage(catalog.GoldenCarrot, Color.white).preserveAspect = true;
            _have = UiKit.Rect("Text", purse).Stretch(0, 0, 1, 1, 56, 0, 300, 0).AddText("", UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            var buyMore = UiKit.Rect("BuyMore", purse).Place(1f, 0.5f, -130, 0, 260, UiKit.MinTouch);
            _buyMore = buyMore.gameObject;
            ChunkyButton buyMoreButton = null;
            buyMoreButton = UiKit.Chunky(buyMore, catalog.Panel, () => { buyMoreButton.Press(tweens); Sfx.Click(); onBuyMore?.Invoke(); });
            buyMoreButton.Face.color = Palette.Lantern;
            buyMoreButton.Lip.color = Palette.Mix(Palette.Lantern, Palette.Ink, 0.3f);
            Text buyMoreText = UiKit.Rect("Text", buyMoreButton.FaceRect).Stretch(0, 0, 1, 1, 8, 0, 8, 0).AddText(L10n.T("shop.buymore"), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            buyMoreText.resizeTextForBestFit = true;
            buyMoreText.resizeTextMinSize = UiKit.TextFloor;
            buyMoreText.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);

            var today_ = UiKit.Rect("Today", rows).Stretch(0, 1, 1, 1, 40, -606 - TodayGrow, 40, 256);
            today_.AddImage(catalog.Panel, Palette.Card, true);
            if (catalog.GiftBox != null) UiKit.Rect("Icon", today_).Place(0f, 1f, 74, -64, 96, 96).AddImage(catalog.GiftBox, Color.white).preserveAspect = true;
            _giftTitle = UiKit.Rect("Heading", today_).Stretch(0, 1, 1, 1, 136, -64, 380, 12).AddText(L10n.T("shop.today"), UiKit.TextBody, Palette.Ink, TextAnchor.LowerLeft, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);
            _giftSub = UiKit.Rect("Sub", today_).Stretch(0, 1, 1, 1, 136, -156 - TodayGrow, 380, 66).AddText("", UiKit.TextSmall, Palette.InkSoft, TextAnchor.UpperLeft);
            _giftSub.resizeTextForBestFit = true;
            _giftSub.resizeTextMinSize = UiKit.TextFloor;
            _giftSub.resizeTextMaxSize = UiKit.TextSmall;
            var giftButton = UiKit.Rect("Gift", today_).Place(1f, 1f, -190, -76, ShopButtonWidth + 40f, 130);
            _gift = UiKit.Chunky(giftButton, catalog.Panel, () => { Sfx.Blip(); onGift(); });
            _giftLabel = UiKit.Rect("Text", _gift.FaceRect).Stretch(0, 0, 1, 1, 8, 0, 8, 0).AddText("", UiKit.TextBody, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);
            _giftLabel.FitBetween(UiKit.TextFloor, UiKit.TextBody);
            _giftLabel.resizeTextMinSize = UiKit.TextFloor;
            _giftLabel.resizeTextMaxSize = UiKit.TextBody;
            BuildDays(UiKit.Rect("Days", today_).Band(0, 0, 10, DayTileHeight + 8f), catalog);

            var visitor = UiKit.Rect("Visitor", rows).Stretch(0, 1, 1, 1, 40, -906 - VisitorGrow - TodayGrow, 40, 626 + TodayGrow);
            visitor.AddImage(catalog.Panel, Palette.Card, true);
            _visitorPortrait = UiKit.Rect("PortraitHolder", visitor).Place(0f, 0.5f, 110, 0, 200, 200);
            UiKit.Rect("Heading", visitor).Stretch(0, 1, 1, 1, 230, -VisitorHeadingDrop, 40, VisitorTop).AddText(L10n.T("shop.visitor.title"), UiKit.TextSmall, Palette.InkSoft, TextAnchor.LowerLeft, FontStyle.Bold);
            _visitorName = UiKit.Rect("Name", visitor).Stretch(0, 1, 1, 1, 230, -VisitorNameDrop, VisitorRight, VisitorHeadingDrop).AddText("", UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            _visitorName.resizeTextForBestFit = true;
            _visitorName.resizeTextMinSize = UiKit.TextFloor;
            _visitorName.resizeTextMaxSize = UiKit.TextBody;
            _visitorName.verticalOverflow = VerticalWrapMode.Truncate;
            _visitorSub = UiKit.Rect("Sub", visitor).Stretch(0, 0, 1, 1, 230, VisitorBottom, VisitorRight, VisitorNameDrop).AddText("", UiKit.TextSmall, Palette.InkSoft, TextAnchor.UpperLeft);
            _visitorSub.resizeTextForBestFit = true;
            _visitorSub.resizeTextMinSize = UiKit.TextFloor;
            _visitorSub.resizeTextMaxSize = UiKit.TextSmall;
            var newBadge = UiKit.Rect("New", visitor).Place(1f, 1f, -160, -VisitorHeadingDrop - 4f - 26 * UiKit.TextScale, 280, 52 * UiKit.TextScale);
            newBadge.AddImage(catalog.Panel, Palette.Tiers[5], true);
            _visitorNew = UiKit.Rect("Text", newBadge).Stretch(0, 0, 1, 1, 8, 0, 8, 0).AddText(L10n.T("shop.visitor.new"), UiKit.TextSmall, Palette.Card, TextAnchor.MiddleCenter, FontStyle.Bold)
                .OneLineBetween(UiKit.TextFloor, UiKit.TextSmall);
            var buyButton = UiKit.Rect("Buy", visitor).Place(1f, 0f, -170, VisitorBottom + UiKit.MinTouch / 2f, ShopButtonWidth, UiKit.MinTouch);
            _buy = UiKit.Chunky(buyButton, catalog.Panel, () => { Sfx.Blip(); onBuyVisitor(); });
            _visitorLabel = UiKit.Rect("Text", _buy.FaceRect).Stretch(0, 0, 1, 1, 8, 0, 8, 0).AddText("", UiKit.TextBody, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);
            _visitorLabel.resizeTextForBestFit = true;
            _visitorLabel.resizeTextMinSize = UiKit.TextFloor;
            _visitorLabel.resizeTextMaxSize = UiKit.TextBody;

            var golden = UiKit.Rect("Golden", rows).Stretch(0, 1, 1, 1, 40, -1346 - VisitorGrow - TodayGrow, 40, 926 + VisitorGrow + TodayGrow);
            golden.AddImage(catalog.Panel, Palette.Mix(Palette.Lantern, Palette.Paper, 0.6f), true);
            if (catalog.GoldenCarrot != null) UiKit.Rect("Icon", golden).Place(0f, 1f, 90, -116, 110, 110).AddImage(catalog.GoldenCarrot, Color.white).preserveAspect = true;
            UiKit.Rect("Heading", golden).Stretch(0, 1, 1, 1, 170, -76, 340, 20).AddText(L10n.T("shop.golden.title"), UiKit.TextBody, Palette.Ink, TextAnchor.LowerLeft, FontStyle.Bold);
            Text sub = UiKit.Rect("Sub", golden).Stretch(0, 1, 1, 1, 170, -216, 340, 80).AddText(L10n.T("shop.golden.sub"), UiKit.TextSmall, Palette.InkSoft, TextAnchor.UpperLeft);
            sub.resizeTextForBestFit = true;
            sub.resizeTextMinSize = UiKit.TextFloor;
            sub.resizeTextMaxSize = UiKit.TextSmall;
            var goldenButton = UiKit.Rect("Call", golden).Place(1f, 1f, -170, -116, ShopButtonWidth, 110);
            _golden = UiKit.Chunky(goldenButton, catalog.Panel, () => { Sfx.Blip(); onGoldenSummon(); });
            _goldenLabel = UiKit.Rect("Text", _golden.FaceRect).Stretch(0, 0, 1, 1, 8, 0, 8, 0).AddText("", UiKit.TextBody, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);
            _goldenLabel.resizeTextForBestFit = true;
            _goldenLabel.resizeTextMinSize = UiKit.TextFloor;
            _goldenLabel.resizeTextMaxSize = UiKit.TextBody;
            _odds = UiKit.Rect("Odds", golden).Stretch(0, 0, 1, 0, 24, 14, 24, -(14 + OddsHeight)).AddText(OddsText(), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleLeft);
            _odds.resizeTextForBestFit = true;
            _odds.resizeTextMinSize = UiKit.TextFloor;
            _odds.resizeTextMaxSize = UiKit.TextSmall;

            var hats = UiKit.Rect("Hats", rows).Stretch(0, 1, 1, 1, 40, -1842 - VisitorGrow - TodayGrow, 40, 1366 + VisitorGrow + TodayGrow);
            hats.AddImage(catalog.Panel, Palette.Card, true);
            UiKit.Rect("Heading", hats).Stretch(0, 1, 1, 1, 24, -58, 24, 4).AddText(L10n.T("shop.hats.title"), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);
            Text hatsSub = UiKit.Rect("Sub", hats).Stretch(0, 1, 1, 1, 24, -148, 24, 56).AddText(L10n.T("shop.hats.sub"), UiKit.TextSmall, Palette.InkSoft, TextAnchor.UpperLeft);
            hatsSub.verticalOverflow = VerticalWrapMode.Truncate;
            hatsSub.resizeTextForBestFit = true;
            hatsSub.resizeTextMinSize = UiKit.TextFloor;
            hatsSub.resizeTextMaxSize = UiKit.TextSmall;
            const float tileW = 160f, tileH = 310f, gap = 8f, edge = 15f;
            var hatRow = UiKit.Rect("Row", hats).Stretch(0, 0, 1, 1, edge - gap / 2f, 8, edge - gap / 2f, 150);
            int n = 0, count = items != null ? items.Count(d => d.Price > 0) : 0;
            if (items != null)
                foreach (ItemDef def in items)
                {
                    if (def.Price <= 0) continue;
                    var tile = new HatTile { Def = def };
                    var rt = UiKit.Rect("Hat " + def.Id, hatRow).Stretch((float)n / count, 0.5f, (float)(n + 1) / count, 0.5f, gap / 2f, -tileH / 2f, gap / 2f, -tileH / 2f);
                    tile.Plate = rt.AddImage(catalog.Panel, Palette.Mix(Palette.Paper, Color.white, 0.35f), true);
                    tile.Plate.raycastTarget = true;
                    tile.Button = rt.gameObject.AddComponent<Button>();
                    tile.Button.transition = Selectable.Transition.None;
                    tile.Button.targetGraphic = tile.Plate;
                    string defId = def.Id;
                    tile.Button.onClick.AddListener(() => OnHatTap(defId));
                    Image icon = UiKit.Rect("Icon", rt).Place(0.5f, 1f, 0, -64, 108, 108).AddImage(catalog.ItemIcon(def.Id), Color.white);
                    icon.preserveAspect = true;
                    Text name = UiKit.Rect("Name", rt).Stretch(0, 1, 1, 1, 4, -253, 4, 121).AddText(L10n.T("item." + def.Id), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
                    name.resizeTextForBestFit = true;
                    name.resizeTextMinSize = UiKit.TextFloor;
                    name.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
                    name.horizontalOverflow = HorizontalWrapMode.Wrap;
                    name.verticalOverflow = VerticalWrapMode.Truncate;
                    var price = UiKit.Rect("Price", rt).Stretch(0, 0, 1, 0, 4, 10, 4, -50);
                    tile.PriceChip = price.AddImage(catalog.Panel, Palette.Lantern, true);
                    float priceInset = 8f;
                    if (catalog.GoldenCarrot != null)
                    {
                        UiKit.Rect("Carrot", price).Place(0f, 0.5f, 20, 0, 26, 26).AddImage(catalog.GoldenCarrot, Color.white).preserveAspect = true;
                        priceInset = 34f;
                    }
                    tile.Price = UiKit.Rect("Text", price).Stretch(0, 0, 1, 1, priceInset, 0, 6, 0).AddText(def.Price.ToString(), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
                    tile.Price.resizeTextForBestFit = true;
                    tile.Price.resizeTextMinSize = UiKit.TextFloor;
                    tile.Price.resizeTextMaxSize = UiKit.TextSmall;
                    var owned = UiKit.Rect("Owned", rt).Stretch(0, 0, 1, 0, 4, 10, 4, -50);
                    owned.AddImage(catalog.Panel, Palette.Moss, true);
                    Text ownedText = UiKit.Rect("Text", owned).Stretch(0, 0, 1, 1, 6, 0, 6, 0).AddText(L10n.T("shop.hats.owned"), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
                    ownedText.resizeTextForBestFit = true;
                    ownedText.resizeTextMinSize = UiKit.TextFloor;
                    ownedText.resizeTextMaxSize = UiKit.TextSmall;
                    tile.Owned = owned.gameObject;
                    tile.Owned.SetActive(false);
                    _hats.Add(tile);
                    n++;
                }

            var decorPanel = UiKit.Rect("Decor", rows).Stretch(0, 1, 1, 1, 40, -2262 - VisitorGrow - TodayGrow - DecorGrow, 40, 1862 + VisitorGrow + TodayGrow);
            decorPanel.AddImage(catalog.Panel, Palette.Card, true);
            Text decorHeading = UiKit.Rect("Heading", decorPanel).Stretch(0, 1, 1, 1, 24, -72, 24, 8).AddText(L10n.T("shop.decor.title"), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            decorHeading.resizeTextForBestFit = true;
            decorHeading.resizeTextMinSize = UiKit.TextFloor;
            decorHeading.resizeTextMaxSize = UiKit.TextBody;
            Text lanternLabel = UiKit.Rect("LanternLabel", decorPanel).Place(1f, 1f, -24 - LanternsWidth - 8 - 115, -40 - DecorGrow, 230, 60).AddText(L10n.T("shop.lantern.title"), UiKit.TextSmall, Palette.InkSoft, TextAnchor.MiddleRight, FontStyle.Bold);
            lanternLabel.resizeTextForBestFit = true;
            lanternLabel.resizeTextMinSize = UiKit.TextFloor;
            lanternLabel.resizeTextMaxSize = UiKit.TextSmall;
            lanternLabel.verticalOverflow = VerticalWrapMode.Truncate;
            var lanterns = UiKit.Rect("Lanterns", decorPanel).Place(1f, 1f, -24 - LanternsWidth / 2f, -40 - DecorGrow, LanternsWidth, 64);
            for (int i = 0; i < Decor.LanternColors.Length; i++)
            {
                int color = i;
                var dot = UiKit.Rect("Dot " + i, lanterns).Place(0f, 0.5f, LanternPitch / 2f + i * LanternPitch, 0, 64, 64);
                Image hit = dot.AddImage(null, new Color(0, 0, 0, 0));
                hit.raycastTarget = true;
                var dotButton = dot.gameObject.AddComponent<Button>();
                dotButton.transition = Selectable.Transition.None;
                dotButton.targetGraphic = hit;
                dotButton.onClick.AddListener(() => { Sfx.Click(); if (_onLanternColor != null) _onLanternColor(color); });
                UiKit.Touchable(dot, 64, 64);
                var ring = UiKit.Rect("Ring", dot).Stretch(0, 0, 1, 1, -7, -7, -7, -7);
                ring.AddImage(catalog.Round, Palette.Ink);
                UiKit.Rect("Rim", dot).Stretch(0, 0, 1, 1, -2, -2, -2, -2).AddImage(catalog.Round, Palette.Mix(Palette.Paper, Palette.Ink, 0.35f));
                var window = UiKit.Rect("Window", dot).Stretch(0, 0, 1, 1);
                window.AddImage(catalog.Round, Color.white);
                window.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                LanternSwatch.Add(UiKit.Rect("Fill", window).Stretch(0, 0, 1, 1, 0, -6, 0, -6), catalog, i);
                _lanternDots.Add(dotButton);
                _lanternRings.Add(ring.gameObject);
            }
            var decorRow = UiKit.Rect("Row", decorPanel).Stretch(0, 0, 1, 1, 0, 10, 0, 80 + DecorGrow);
            for (int i = 0; i < Decor.Kinds.Length; i++)
            {
                DecorKind kind = Decor.Kinds[i];
                var tile = new DecorTile { Kind = kind };
                var rt = UiKit.Rect("Decor " + kind.Id, decorRow).Place(0f, 0.5f, 15f + i * (tileW + gap) + tileW / 2f, 0, tileW, tileH);
                tile.Plate = rt.AddImage(catalog.Panel, Palette.Mix(Palette.Paper, Color.white, 0.35f), true);
                tile.Plate.raycastTarget = true;
                tile.Button = rt.gameObject.AddComponent<Button>();
                tile.Button.transition = Selectable.Transition.None;
                tile.Button.targetGraphic = tile.Plate;
                string kindId = kind.Id;
                tile.Button.onClick.AddListener(() => OnDecorTap(kindId));
                Image icon = UiKit.Rect("Icon", rt).Place(0.5f, 1f, 0, -64, 112, 108).AddImage(catalog.DecorArt(kind.Id), Color.white);
                icon.preserveAspect = true;
                Text name = UiKit.Rect("Name", rt).Place(0.5f, 1f, 0, -187, tileW - 2f, 132).AddText(L10n.T("decor." + kind.Id), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter);
                name.resizeTextForBestFit = true;
                name.resizeTextMinSize = UiKit.TextFloor;
                name.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
                name.horizontalOverflow = HorizontalWrapMode.Wrap;
                name.verticalOverflow = VerticalWrapMode.Truncate;
                var price = UiKit.Rect("Price", rt).Place(0.5f, 0f, 0, 30, tileW - 24f, 40);
                tile.PriceChip = price.AddImage(catalog.Panel, Palette.Lantern, true);
                float priceInset = 8f;
                if (catalog.GoldenCarrot != null)
                {
                    UiKit.Rect("Carrot", price).Place(0f, 0.5f, 20, 0, 26, 26).AddImage(catalog.GoldenCarrot, Color.white).preserveAspect = true;
                    priceInset = 34f;
                }
                tile.Price = UiKit.Rect("Text", price).Stretch(0, 0, 1, 1, priceInset, 0, 6, 0).AddText(kind.Price.ToString(), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
                tile.Price.resizeTextForBestFit = true;
                tile.Price.resizeTextMinSize = UiKit.TextFloor;
                tile.Price.resizeTextMaxSize = UiKit.TextSmall;
                var owned = UiKit.Rect("Owned", rt).Place(0.5f, 1f, 0, -26, tileW - 8f, 46);
                owned.AddImage(catalog.Panel, Palette.Moss, true);
                tile.OwnedText = UiKit.Rect("Text", owned).Stretch(0, 0, 1, 1, 4, 0, 4, 0).AddText("", UiKit.TextSmall, Palette.Card, TextAnchor.MiddleCenter, FontStyle.Bold);
                tile.OwnedText.resizeTextForBestFit = true;
                tile.OwnedText.resizeTextMinSize = UiKit.TextFloor;
                tile.OwnedText.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
                tile.Owned = owned.gameObject;
                tile.Owned.SetActive(false);
                _decor.Add(tile);
            }

            _jar = BuildJar(decorRow, catalog, tileW, tileH);

            UiKit.Rect("Earn", rows).Stretch(0, 1, 1, 1, 40, -2470 - VisitorGrow - TodayGrow - DecorGrow, 40, 2282 + VisitorGrow + TodayGrow + DecorGrow).AddText(L10n.T("shop.earn"), UiKit.TextSmall, Palette.InkSoft, TextAnchor.UpperLeft);
        }

        JarTile BuildJar(RectTransform row, GameCatalog catalog, float tileW, float tileH)
        {
            var tile = new JarTile();
            var rt = UiKit.Rect("Jar", row).Place(1f, 0.5f, -15f - tileW / 2f, 0, tileW, tileH);
            tile.Plate = rt.AddImage(catalog.Panel, Palette.Mix(Palette.Paper, Palette.Lantern, 0.25f), true);
            tile.Plate.raycastTarget = true;
            tile.Button = rt.gameObject.AddComponent<Button>();
            tile.Button.transition = Selectable.Transition.None;
            tile.Button.targetGraphic = tile.Plate;
            tile.Button.onClick.AddListener(OnJarTap);
            IncomeView.JarIcon(rt, catalog, "Icon", 100f, 0.5f, 1f, 0, -66);
            Text name = UiKit.Rect("Name", rt).Place(0.5f, 1f, 0, -187, tileW - 2f, 132).AddText(L10n.T("shop.jar.name"), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter);
            name.resizeTextForBestFit = true;
            name.resizeTextMinSize = UiKit.TextFloor;
            name.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            name.horizontalOverflow = HorizontalWrapMode.Wrap;
            name.verticalOverflow = VerticalWrapMode.Truncate;
            var price = UiKit.Rect("Price", rt).Place(0.5f, 0f, 0, 30, tileW - 24f, 40);
            tile.PriceChip = price.AddImage(catalog.Panel, Palette.Lantern, true);
            float priceInset = 8f;
            if (catalog.GoldenCarrot != null)
            {
                UiKit.Rect("Carrot", price).Place(0f, 0.5f, 20, 0, 26, 26).AddImage(catalog.GoldenCarrot, Color.white).preserveAspect = true;
                priceInset = 34f;
            }
            tile.Price = UiKit.Rect("Text", price).Stretch(0, 0, 1, 1, priceInset, 0, 6, 0).AddText(MoonJars.Price.ToString(), UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            tile.Price.resizeTextForBestFit = true;
            tile.Price.resizeTextMinSize = UiKit.TextFloor;
            tile.Price.resizeTextMaxSize = UiKit.TextSmall;
            var left = UiKit.Rect("Left", rt).Place(0.5f, 1f, 0, -26, tileW - 8f, 46);
            left.AddImage(catalog.Panel, Palette.Moss, true);
            tile.LeftText = UiKit.Rect("Text", left).Stretch(0, 0, 1, 1, 4, 0, 4, 0).AddText("", UiKit.TextSmall, Palette.Card, TextAnchor.MiddleCenter, FontStyle.Bold);
            tile.LeftText.resizeTextForBestFit = true;
            tile.LeftText.resizeTextMinSize = UiKit.TextFloor;
            tile.LeftText.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            tile.Left = left.gameObject;
            return tile;
        }

        void OnJarTap()
        {
            bool confirmed = _armed == JarKey && Time.realtimeSinceStartup - _armedAt < ConfirmSeconds;
            _armed = confirmed ? null : JarKey;
            _armedAt = Time.realtimeSinceStartup;
            Sfx.Click();
            if (confirmed) { if (_onBuyJar != null) _onBuyJar(); }
            else if (_last != null) RefreshJar(_last, _today());
        }

        void RefreshJar(GameState s, long day)
        {
            _last = s;
            bool shown = MoonJars.Shown(s);
            if (_jar.Button.gameObject.activeSelf != shown) _jar.Button.gameObject.SetActive(shown);
            if (!shown) return;
            MoonJars.BuyCheck check = MoonJars.CanBuy(s, day);
            bool can = check == MoonJars.BuyCheck.Ok;
            bool armed = can && _armed == JarKey && Time.realtimeSinceStartup - _armedAt < ConfirmSeconds;
            _jar.Button.interactable = can;
            _jar.LeftText.text = L10n.T("shop.jar.left", MoonJars.BuyLeft(s, day), MoonJars.BuyPerDay);
            _jar.Price.text = check == MoonJars.BuyCheck.Full ? L10n.T("shop.jar.full")
                : check == MoonJars.BuyCheck.SoldOut ? L10n.T("shop.jar.soldout")
                : armed ? L10n.T("shop.hats.confirm") : MoonJars.Price.ToString();
            _jar.PriceChip.color = armed ? Palette.Carrot : (can ? Palette.Lantern : Palette.Track);
            _jar.Plate.color = armed ? Palette.Mix(Palette.Paper, Palette.Lantern, 0.5f) : Palette.Mix(Palette.Paper, Palette.Lantern, 0.25f);
        }

        void BuildDays(RectTransform row, GameCatalog catalog)
        {
            float span = Shop.WeekDays * DayTileWidth + (Shop.WeekDays - 1) * DayTileGap;
            for (int i = 0; i < Shop.WeekDays; i++)
            {
                var tile = new DayTile();
                var rt = UiKit.Rect("Day " + (i + 1), row).Place(0.5f, 0.5f, -span / 2f + DayTileWidth / 2f + i * (DayTileWidth + DayTileGap), 0, DayTileWidth, DayTileHeight);
                tile.Ring = UiKit.Rect("Ring", rt).Stretch(0, 0, 1, 1, -5, -5, -5, -5).AddImage(catalog.Panel, Palette.Carrot, true);
                tile.Plate = UiKit.Rect("Plate", rt).Stretch(0, 0, 1, 1).AddImage(catalog.Panel, Palette.Card, true);
                tile.Day = UiKit.Rect("Day", rt).Place(0.5f, 1f, 0, -22, DayTileWidth - 8f, 40).AddText("", UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
                tile.Day.resizeTextForBestFit = true;
                tile.Day.resizeTextMinSize = UiKit.TextFloor;
                tile.Day.resizeTextMaxSize = UiKit.Scaled(20);
                tile.Golden = UiKit.Rect("Golden", rt).Place(0.5f, 0.5f, 0, 2, 64, 64).AddImage(catalog.GoldenCarrot, Color.white);
                tile.Golden.preserveAspect = true;
                tile.Hat = UiKit.Rect("Hat", rt).Place(0.5f, 0.5f, 0, 10, 56, 56).AddImage(catalog.ItemIcon(Shop.BigGiftHat), Color.white);
                tile.Hat.preserveAspect = true;
                tile.Clover = UiKit.Rect("Clover", rt).Place(0.5f, 0.5f, 32, -20, 40, 40).AddImage(catalog.Clover, Color.white);
                tile.Clover.preserveAspect = true;
                tile.Amount = UiKit.Rect("Amount", rt).Place(0.5f, 0f, 0, 24, DayTileWidth - 8f, 40).AddText("", UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
                tile.Amount.resizeTextForBestFit = true;
                tile.Amount.resizeTextMinSize = UiKit.TextFloor;
                tile.Amount.resizeTextMaxSize = UiKit.TextSmall;
                var tick = UiKit.Rect("Tick", rt).Place(0.5f, 0.5f, 38, 18, 36, 36);
                tick.AddImage(catalog.Round, Palette.Moss);
                UiKit.Rect("Text", tick).Stretch(0, 0, 1, 1).AddText("✓", UiKit.TextSmall, Palette.Card, TextAnchor.MiddleCenter, FontStyle.Bold);
                tile.Tick = tick.gameObject;
                _days[i] = tile;
            }
        }

        void RefreshDays(GameState s, long day)
        {
            Shop.GiftTile[] week = Shop.Week(s, day);
            for (int i = 0; i < _days.Length; i++)
            {
                DayTile tile = _days[i];
                Shop.GiftTile t = week[i];
                bool later = !t.Claimed && !t.Today;
                tile.Day.text = L10n.T("shop.gift.day", t.Day);
                tile.Amount.text = "+" + t.Golden;
                if (tile.Ring.gameObject.activeSelf != t.Today) tile.Ring.gameObject.SetActive(t.Today);
                if (tile.Tick.activeSelf != t.Claimed) tile.Tick.SetActive(t.Claimed);
                tile.Plate.color = t.Claimed ? Palette.Mix(Palette.Paper, Palette.Moss, 0.35f)
                    : t.Today ? Palette.Mix(Palette.Paper, Palette.Lantern, 0.55f) : Palette.Mix(Palette.Paper, Color.white, 0.5f);
                Color ink = later ? Palette.InkSoft : Palette.Ink;
                tile.Day.color = ink;
                tile.Amount.color = ink;
                Color picture = later ? new Color(1f, 1f, 1f, 0.55f) : Color.white;
                tile.Golden.color = tile.Hat.color = tile.Clover.color = picture;
                RectTransform golden = tile.Golden.rectTransform;
                golden.anchoredPosition = t.Big ? new Vector2(-32, -20) : new Vector2(0, 2);
                golden.sizeDelta = t.Big ? new Vector2(40, 40) : new Vector2(64, 64);
                if (tile.Hat.gameObject.activeSelf != t.Big) tile.Hat.gameObject.SetActive(t.Big);
                if (tile.Clover.gameObject.activeSelf != t.Big) tile.Clover.gameObject.SetActive(t.Big);
            }
        }

        void OnHatTap(string defId)
        {
            bool confirmed = _armed == defId && Time.realtimeSinceStartup - _armedAt < ConfirmSeconds;
            _armed = confirmed ? null : defId;
            _armedAt = Time.realtimeSinceStartup;
            Sfx.Click();
            if (confirmed) { if (_onBuyItem != null) _onBuyItem(defId); }
            else if (_last != null) RefreshHats(_last);
        }

        void OnDecorTap(string kindId)
        {
            string key = "decor:" + kindId;
            bool confirmed = _armed == key && Time.realtimeSinceStartup - _armedAt < ConfirmSeconds;
            _armed = confirmed ? null : key;
            _armedAt = Time.realtimeSinceStartup;
            Sfx.Click();
            if (confirmed) { if (_onBuyDecor != null) _onBuyDecor(kindId); }
            else if (_last != null) RefreshDecor(_last);
        }

        void RefreshDecor(GameState s)
        {
            _last = s;
            bool full = Decor.TotalOwned(s) >= Decor.Spots;
            foreach (DecorTile tile in _decor)
            {
                int owned = Decor.Owned(s, tile.Kind.Id);
                bool affordable = !full && s.GoldenCarrots >= tile.Kind.Price;
                bool armed = affordable && _armed == "decor:" + tile.Kind.Id && Time.realtimeSinceStartup - _armedAt < ConfirmSeconds;
                tile.Button.interactable = affordable;
                if (tile.Owned.activeSelf != (owned > 0)) tile.Owned.SetActive(owned > 0);
                tile.OwnedText.text = L10n.T("shop.decor.owned", owned);
                tile.Price.text = full ? L10n.T("shop.decor.full") : (armed ? L10n.T("shop.hats.confirm") : tile.Kind.Price.ToString());
                tile.PriceChip.color = armed ? Palette.Carrot : (affordable ? Palette.Lantern : Palette.Track);
                tile.Plate.color = armed ? Palette.Mix(Palette.Paper, Palette.Lantern, 0.5f) : (owned > 0 ? Palette.Mix(Palette.Paper, Palette.Moss, 0.12f) : Palette.Mix(Palette.Paper, Color.white, 0.35f));
            }
            bool canHang = s.GoldenCarrots >= Decor.LanternColorCost;
            for (int i = 0; i < _lanternDots.Count; i++)
            {
                bool hung = s.LanternColor == i;
                _lanternDots[i].interactable = canHang && !hung;
                if (_lanternRings[i].activeSelf != hung) _lanternRings[i].SetActive(hung);
            }
        }

        void RefreshHats(GameState s)
        {
            _last = s;
            foreach (HatTile tile in _hats)
            {
                bool owned = Items.Owns(s, tile.Def.Id);
                bool affordable = s.GoldenCarrots >= tile.Def.Price;
                bool armed = !owned && _armed == tile.Def.Id && Time.realtimeSinceStartup - _armedAt < ConfirmSeconds;
                tile.Button.interactable = !owned && affordable;
                if (tile.Owned.activeSelf != owned) tile.Owned.SetActive(owned);
                if (tile.PriceChip.gameObject.activeSelf == owned) tile.PriceChip.gameObject.SetActive(!owned);
                tile.Price.text = armed ? L10n.T("shop.hats.confirm") : tile.Def.Price.ToString();
                tile.PriceChip.color = armed ? Palette.Carrot : (affordable ? Palette.Lantern : Palette.Track);
                tile.Plate.color = owned ? Palette.Mix(Palette.Paper, Palette.Moss, 0.2f) : (armed ? Palette.Mix(Palette.Paper, Palette.Lantern, 0.5f) : Palette.Mix(Palette.Paper, Color.white, 0.35f));
            }
        }

        public static string Odds(double[] odds)
        {
            var sb = new System.Text.StringBuilder();
            for (int tier = 0; tier < odds.Length; tier++)
            {
                if (tier > 0) sb.Append(" · ");
                string percent = (odds[tier] * 100d).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
                sb.Append(L10n.Tier(tier)).Append(' ').Append(L10n.Number(percent)).Append('%');
            }
            return sb.ToString();
        }

        static string OddsText() => UiKit.KeepPhrases(L10n.T("shop.odds.clover", Odds(Rabbits.Odds)) + "\n" + L10n.T("shop.odds.golden", Odds(Shop.GoldenOdds)));

        public void Open(GameState s)
        {
            Sheet.Resize(Mathf.Min(Height, ((RectTransform)Sheet.Root.transform).rect.height - TopClear));
            _scroll.verticalNormalizedPosition = 1f;
            Sheet.Open();
            Refresh(s);
        }

        public void Close() => Sheet.Close();

        public void Refresh(GameState s)
        {
            if (!IsOpen) return;
            long day = _today();
            _haveCount = s.GoldenCarrots;
            ShowHave();
            bool waiting = Shop.GiftWaiting(s, day);
            int streak = Shop.StreakFor(s, day);
            string hatName = L10n.T("item." + Shop.BigGiftHat);
            if (waiting)
            {
                bool big = Shop.IsBigDay(s, streak);
                _giftTitle.text = L10n.T("shop.gift.claim", streak);
                _giftSub.text = big ? L10n.T("shop.gift.big.sub", hatName, Shop.BigGiftClovers) : L10n.T("shop.gift.streak", streak);
                _giftLabel.text = big ? L10n.T("shop.gift.big", Shop.GiftAt(streak)) : L10n.T("shop.gift.amount", Shop.GiftAt(streak));
            }
            else
            {
                _giftTitle.text = L10n.T("shop.today");
                bool bigToday = s.GiftBigClaimed && s.GiftBigDay == s.GiftDay;
                _giftSub.text = !bigToday ? L10n.T("shop.gift.streak", s.GiftStreak)
                    : s.GiftBigGolden ? L10n.T("shop.gift.big.golden", hatName, Shop.BigGiftHatGolden, Shop.BigGiftClovers)
                    : L10n.T("shop.gift.big.hat", hatName, Shop.BigGiftClovers);
                _giftLabel.text = L10n.T("shop.gift.done", Shop.GiftAt(s.GiftStreak + 1));
            }
            RefreshDays(s, day);
            _gift.SetEnabled(waiting);
            _giftLabel.color = ChunkyButton.InkFor(waiting);
            Shop.Visitor v = Shop.VisitorFor(s, day);
            var shown = new Rabbit { Tier = v.Tier, Kind = v.Kind, Name = "" };
            if (_portrait != null) { if (Application.isPlaying) UnityEngine.Object.Destroy(_portrait); else UnityEngine.Object.DestroyImmediate(_portrait); }
            _portrait = RabbitGridView.Portrait(_visitorPortrait, _catalog, s, shown, 0, 0, 200).gameObject;
            _visitorName.text = L10n.Kind(shown);
            double hours = _hoursLeft();
            string left = hours >= 1d ? L10n.T("shop.visitor.hours", (int)hours) : L10n.T("shop.visitor.minutes", Math.Max(1, (int)(hours * 60d)));
            _visitorSub.text = L10n.T("shop.visitor.sub", L10n.Rarity(v.Tier), L10n.Trade(RabbitKinds.Find(v.Kind).Trade), left);
            bool unmet = !s.SeenKinds.Contains(v.Kind);
            GameObject newBadgeObject = _visitorNew.transform.parent.gameObject;
            if (newBadgeObject.activeSelf != unmet) newBadgeObject.SetActive(unmet);
            bool affordable = s.GoldenCarrots >= v.Price;
            _visitorLabel.text = v.Bought ? L10n.T("shop.visitor.bought") : (affordable ? L10n.T("shop.visitor.buy", v.Price) : L10n.T("shop.visitor.need", v.Price - s.GoldenCarrots));
            _visitorLabel.color = ChunkyButton.InkFor(!v.Bought && affordable);
            _buy.SetEnabled(!v.Bought && affordable);
            _buy.SetShort(!v.Bought && !affordable);

            bool can = s.GoldenCarrots >= Shop.GoldenSummonCost;
            _goldenLabel.text = can ? L10n.T("shop.golden.button", Shop.GoldenSummonCost) : L10n.T("shop.golden.need", Shop.GoldenSummonCost - s.GoldenCarrots);
            _goldenLabel.color = ChunkyButton.InkFor(can);
            _golden.SetEnabled(can);
            _golden.SetShort(!can);
            _odds.text = OddsText();
            RefreshHats(s);
            RefreshDecor(s);
            RefreshJar(s, day);
            RefreshAd();
        }

        public const float FairWidth = 400f, FairGap = 14f;
        RectTransform _fairRow;
        Text _fairText;

        public bool FairShown => _fairRow != null && _fairRow.gameObject.activeSelf;
        public RectTransform FairButton => _fairRow;

        public void AttachFair(Action onTap)
        {
            _fairRow = UiKit.Rect("Fair", _rows).Place(1f, 1f, -40f - OfferWidth - FairGap - FairWidth / 2f, -OfferTop - OfferHeight / 2f, FairWidth, OfferHeight);
            ChunkyButton button = null;
            button = UiKit.Chunky(_fairRow, _catalog.Panel, () => { button.Press(_tweens); Sfx.Click(); onTap?.Invoke(); });
            button.Face.color = Palette.Mix(Palette.Blush, Palette.Paper, 0.35f);
            button.Lip.color = Palette.Mix(Palette.Blush, Palette.Ink, 0.3f);
            Text stall = UiKit.Rect("Stall", button.FaceRect).Stretch(0, 0.5f, 1, 1, 16, 0, 12, 2).AddText(L10n.T("fair.stall"), UiKit.TextSmall, Palette.Ink, TextAnchor.LowerLeft, FontStyle.Bold);
            stall.resizeTextForBestFit = true;
            stall.verticalOverflow = VerticalWrapMode.Truncate;
            stall.resizeTextMinSize = UiKit.TextFloor;
            stall.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            _fairText = UiKit.Rect("Name", button.FaceRect).Stretch(0, 0, 1, 0.5f, 16, 2, 12, 0).AddText("", UiKit.TextSmall, Palette.Ink, TextAnchor.UpperLeft);
            _fairText.resizeTextForBestFit = true;
            _fairText.verticalOverflow = VerticalWrapMode.Truncate;
            _fairText.resizeTextMinSize = UiKit.TextFloor;
            _fairText.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            _fairRow.gameObject.SetActive(false);
        }

        public void RefreshFair(string nameKey)
        {
            if (_fairRow == null) return;
            bool on = nameKey != null;
            if (_fairRow.gameObject.activeSelf != on) _fairRow.gameObject.SetActive(on);
            if (on && _fairShown.Changes(_fairText, 0L, 0L, nameKey)) _fairText.text = L10n.T(nameKey);
            MakeRoomForPins();
        }

        public bool PinsShown => _pinsShown;

        void MakeRoomForPins()
        {
            LayOutPins();
            bool shown = FairShown || OfferShown;
            if (shown == _pinsShown) return;
            _pinsShown = shown;
            var by = new Vector2(0f, shown ? -PinRowHeight : PinRowHeight);
            foreach (RectTransform row in _rows)
                if (row != _title && row != _fairRow && row != _offerRow) row.anchoredPosition += by;
            _rows.sizeDelta = new Vector2(0f, RowsHeight + (shown ? PinRowHeight : 0f));
        }

        public const float FairShare = 0.4f;

        int _pinsLaidOut = -1;

        void LayOutPins()
        {
            int state = (FairShown ? 1 : 0) | (OfferShown ? 2 : 0);
            if (state == _pinsLaidOut) return;
            _pinsLaidOut = state;
            bool both = state == 3;
            if (_fairRow != null) Pin(_fairRow, both ? 0f : 1f, both ? FairShare : 1f, both ? 40f : -40f - FairWidth, both ? FairGap / 2f : 40f);
            if (_offerRow != null) Pin(_offerRow, both ? FairShare : 1f, 1f, both ? FairGap / 2f : -40f - OfferWidth, 40f);
        }

        static void Pin(RectTransform pin, float from, float to, float left, float right)
        {
            pin.anchorMin = new Vector2(from, 1f);
            pin.anchorMax = new Vector2(to, 1f);
            pin.offsetMin = new Vector2(left, -OfferTop - OfferHeight);
            pin.offsetMax = new Vector2(-right, -OfferTop);
        }

        public const float OfferWidth = 520f, OfferHeight = UiKit.MinTouch, OfferTop = 96f, OfferTagWidth = 214f, PinRowHeight = OfferTop + OfferHeight - 80f;
        RectTransform _rows, _title;
        bool _pinsShown;
        RectTransform _offerRow;
        Text _offerTitle, _offerLeft;
        readonly ShownText _offerTitleShown = new ShownText(), _offerLeftShown = new ShownText(), _fairShown = new ShownText();

        public bool OfferShown => _offerRow != null && _offerRow.gameObject.activeSelf;
        public string OfferText => _offerTitle != null ? _offerTitle.text : null;
        public string OfferLeft => _offerLeft != null ? _offerLeft.text : null;

        public void AttachOffer(Action onTap)
        {
            _offerRow = UiKit.Rect("Offer", _rows).Place(1f, 1f, -40f - OfferWidth / 2f, -OfferTop - OfferHeight / 2f, OfferWidth, OfferHeight);
            ChunkyButton button = null;
            button = UiKit.Chunky(_offerRow, _catalog.Panel, () => { button.Press(_tweens); Sfx.Click(); onTap?.Invoke(); });
            button.Face.color = Palette.Mix(Palette.Lantern, Palette.Paper, 0.35f);
            button.Lip.color = Palette.Mix(Palette.Lantern, Palette.Ink, 0.3f);
            if (_catalog.GiftBox != null) UiKit.Rect("Icon", button.FaceRect).Place(0f, 0.5f, 34, 0, 48, 48).AddImage(_catalog.GiftBox, Color.white).preserveAspect = true;
            _offerTitle = UiKit.Rect("Title", button.FaceRect).Stretch(0, 0.5f, 1, 1, 64, 0, 10, 2).AddText("", UiKit.TextSmall, Palette.Ink, TextAnchor.LowerLeft, FontStyle.Bold);
            _offerTitle.resizeTextForBestFit = true;
            _offerTitle.verticalOverflow = VerticalWrapMode.Truncate;
            _offerTitle.resizeTextMinSize = UiKit.TextFloor;
            _offerTitle.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            _offerLeft = UiKit.Rect("Left", button.FaceRect).Stretch(0, 0, 1, 0.5f, 64, 2, OfferTagWidth + 16f, 0).AddText("", UiKit.TextSmall, Palette.Ink, TextAnchor.MiddleLeft);
            _offerLeft.resizeTextForBestFit = true;
            _offerLeft.verticalOverflow = VerticalWrapMode.Truncate;
            _offerLeft.resizeTextMinSize = UiKit.TextFloor;
            _offerLeft.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            var tag = UiKit.Rect("Once", button.FaceRect).Stretch(1, 0, 1, 0.5f, -(OfferTagWidth + 8f), 4, 8, 2);
            tag.AddImage(_catalog.Panel, Palette.Carrot, true);
            Text tagText = UiKit.Rect("Text", tag).Stretch(0, 0, 1, 1, 6, 0, 6, 0).AddText(L10n.T("offer.once"), UiKit.TextSmall, Palette.Card, TextAnchor.MiddleCenter, FontStyle.Bold);
            tagText.resizeTextForBestFit = true;
            tagText.verticalOverflow = VerticalWrapMode.Truncate;
            tagText.resizeTextMinSize = UiKit.TextFloor;
            tagText.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            _offerRow.gameObject.SetActive(false);
        }

        public void RefreshOffer(OfferDef offer, long secondsLeft)
        {
            if (_offerRow == null) return;
            bool on = offer != null && secondsLeft > 0L;
            if (_offerRow.gameObject.activeSelf != on) _offerRow.gameObject.SetActive(on);
            MakeRoomForPins();
            if (!on) return;
            if (_offerTitleShown.Changes(_offerTitle, offer.Level, 0L, offer.Id)) _offerTitle.text = OfferView.TitleOf(offer);
            if (_offerLeftShown.Changes(_offerLeft, secondsLeft, 0L, "offer.left")) _offerLeft.text = L10n.T("offer.left", OfferView.Countdown(secondsLeft));
        }

        RectTransform _purseRow;
        GameObject _buyMore;
        public bool BuyMoreShown => _buyMore.activeSelf;
        public AdButton Ad { get; private set; }
        public const float AdWidth = 300f, AdGap = 14f;
        const float BuyMoreWidth = 260f, HaveRight = 300f;

        public AdButton AttachAd(Func<AdOffer> offer, Func<bool> busy, Action onWatch)
        {
            var rt = UiKit.Rect("Ad", _purseRow).Place(1f, 0.5f, -BuyMoreWidth - AdGap - AdWidth / 2f, 0, AdWidth, UiKit.MinTouch);
            Ad = new AdButton(rt, _catalog, "ad.shop", "ad.shop.now", offer, busy, onWatch);
            _have.FitBetween(UiKit.TextFloor, UiKit.TextBody);
            RefreshAd();
            return Ad;
        }

        public void RefreshAd()
        {
            if (_buyMore.activeSelf != Features.Monetization) _buyMore.SetActive(Features.Monetization);
            if (Ad == null) return;
            Ad.Refresh();
            float buyMore = Features.Monetization ? BuyMoreWidth + AdGap : 0f;
            Ad.Root.anchoredPosition = new Vector2(-buyMore - AdWidth / 2f, Ad.Root.anchoredPosition.y);
            float right = Ad.Shown ? buyMore + AdWidth + AdGap : HaveRight;
            _have.rectTransform.offsetMax = new Vector2(-right, _have.rectTransform.offsetMax.y);
            ShowHave();
        }

        int _haveCount;

        bool HaveIsShort => Ad != null && Ad.Shown;

        readonly ShownText _haveShown = new ShownText();

        void ShowHave()
        {
            if (_haveShown.Changes(_have, _haveCount, HaveIsShort ? 1L : 0L, "shop.have")) _have.text = HaveIsShort ? _haveCount.ToString(System.Globalization.CultureInfo.InvariantCulture) : L10n.T("shop.have", _haveCount);
        }
    }
}
