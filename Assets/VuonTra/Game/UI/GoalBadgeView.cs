using System;
using UnityEngine;
using UnityEngine.UI;

namespace VuonTra.Game.UI
{
    public sealed class GoalBadgeView
    {
        public const float Width = NewcomerView.PillWidth, Height = 108f, Gap = 12f, CornerFoot = 132f;
        public const int LeastText = 24;
        const float TextLeft = 58f, TextRight = 18f, TextTop = 8f, TextBottom = 40f, BarSide = 24f, BarBottom = 16f, BarHeight = 10f;

        readonly RectTransform _root, _fill;
        readonly Text _text;
        readonly Tweens _tweens;
        readonly ShownText _shown = new ShownText();

        public RectTransform Root => _root;
        public Text Label => _text;
        public RectTransform Fill => _fill;
        public bool Shown => _root.gameObject.activeSelf;
        public float Share { get; private set; }

        public GoalBadgeView(RectTransform hud, GameCatalog catalog, Tweens tweens, Action onTap)
        {
            _tweens = tweens;
            _root = UiKit.Rect("Goal", hud).Place(1f, 1f, NewcomerView.PillX, -(CornerFoot + Gap + Height / 2f), Width, Height);
            _root.AddShadow(12f, 8f, 0.3f);
            Image back = _root.AddImage(catalog.Panel, Palette.Card, true);
            back.raycastTarget = true;
            var button = _root.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = back;
            button.onClick.AddListener(() => onTap());
            UiKit.Rect("Icon", _root).Place(0f, 1f, 32, -36, 30, 30).AddImage(catalog.Round, Palette.Lantern).raycastTarget = false;
            _text = UiKit.Rect("Text", _root).Stretch(0, 0, 1, 1, TextLeft, TextBottom, TextRight, TextTop)
                .AddText("", UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            _text.horizontalOverflow = HorizontalWrapMode.Wrap;
            _text.resizeTextForBestFit = true;
            _text.resizeTextMinSize = LeastText;
            _text.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
            _text.raycastTarget = false;
            var track = UiKit.Rect("Track", _root).Band(BarSide, BarSide, BarBottom, BarHeight);
            track.AddImage(catalog.Panel, Palette.Track, true).raycastTarget = false;
            _fill = UiKit.Rect("Fill", track).Stretch(0, 0, 0, 1);
            _fill.AddImage(catalog.Panel, Palette.Moss, true).raycastTarget = false;
            _root.gameObject.SetActive(false);
        }

        public void Hide()
        {
            if (_root.gameObject.activeSelf) _root.gameObject.SetActive(false);
        }

        public bool Show(float top, float share, long first, long second, string key, long third)
        {
            if (!_root.gameObject.activeSelf) _root.gameObject.SetActive(true);
            float y = -(top + Height / 2f);
            if (!Mathf.Approximately(_root.anchoredPosition.y, y)) _root.anchoredPosition = new Vector2(NewcomerView.PillX, y);
            Share = Mathf.Clamp01(share);
            if (!Mathf.Approximately(_fill.anchorMax.x, Share)) _fill.anchorMax = new Vector2(Share, 1f);
            return _shown.Changes(this, first, second, key, third);
        }

        public void SetText(string text) => _text.text = text;

        public void Forget() => _shown.Forget();

        public void Pop()
        {
            if (Motion.Reduced) return;
            RectTransform root = _root;
            _tweens.Add(Motion.Tap * 2f, t => { if (root != null) root.localScale = Vector3.one * (1f + 0.12f * Ease.Pop(t)); }, Ease.Linear, 0f,
                () => { if (root != null) root.localScale = Vector3.one; });
        }
    }
}
