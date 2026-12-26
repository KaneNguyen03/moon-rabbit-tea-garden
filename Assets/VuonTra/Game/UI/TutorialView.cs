using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed class TutorialView
    {
        public struct Pointing
        {
            public Vector2 Tip, Facing;
        }

        public const float HoleMargin = 40f, MostOval = 1.4f, Dim = 0.55f, HandSize = 120f;
        public const float LightShare = 400f / 512f, RingShare = 216f / 256f;
        public const float RingSwell = 1.06f, HalfBreath = 0.6f;
        const float HandNudge = 18f, HandTilt = 30f, RimDiagonal = 0.3536f;
        static readonly Vector2 FingertipPivot = new Vector2(0.62f, 0.97f);
        static readonly Rect HandReach = Rect.MinMaxRect(-67f, -157f, 116f, 26f);

        public RectTransform Root { get; private set; }
        public RectTransform Target { get; private set; }

        readonly RectTransform _ring, _hand, _handArt, _plate;
        readonly RawImage _light;
        readonly GameObject[] _parts;
        readonly Vector3[] _corners = new Vector3[4];
        readonly Text _text, _progress;
        readonly FeelLayer _feel;
        int _step = -1;
        bool _breathing;
        public const float PlateHeight = 104f, PlateY = GardenScreen.HudChipY - GardenScreen.HudChipHeight / 2f - GardenScreen.ChipGap - UiKit.MinTouch / 2f;

        public TutorialView(RectTransform canvas, GameCatalog catalog, FeelLayer feel, Action onSkip)
        {
            _feel = feel;
            Root = UiKit.Rect("Tutorial", canvas).Stretch(0, 0, 1, 1);
            _light = UiKit.Rect("Light", Root).Stretch(0, 0, 1, 1).gameObject.AddComponent<RawImage>();
            _light.texture = catalog.GuideLight;
            _light.color = Palette.Alpha(Palette.Night, Dim);
            _light.raycastTarget = false;
            _ring = UiKit.Rect("Ring", Root).Place(0.5f, 0.5f, 0, 0, HandSize, HandSize);
            _ring.AddImage(catalog.GuideRing, Palette.Lantern);
            _hand = UiKit.Rect("Hand", Root).Place(0.5f, 0.5f, 0, 0, 0, 0);
            _handArt = UiKit.Rect("Art", _hand).Place(0.5f, 0.5f, 0, 0, HandSize, HandSize);
            _handArt.pivot = FingertipPivot;
            _handArt.anchoredPosition = Vector2.zero;
            _handArt.localRotation = Quaternion.Euler(0f, 0f, HandTilt);
            _handArt.AddImage(catalog.Hand, Color.white).preserveAspect = true;
            _parts = new[] { _light.gameObject, _ring.gameObject, _hand.gameObject };

            _plate = UiKit.Rect("Plate", Root).Place(0.5f, 1f, 0, PlateY, 1000, PlateHeight);
            _plate.AddShadow(14f, 8f, 0.28f);
            UiKit.Rect("Body", _plate).Stretch(0, 0, 1, 1).AddImage(catalog.Panel, Palette.Paper, true);
            _progress = UiKit.Rect("Progress", _plate).Place(0f, 0.5f, 56, 0, 80, 40).AddText("", UiKit.TextSmall, Palette.CarrotInk, TextAnchor.MiddleCenter, FontStyle.Bold);
            _text = UiKit.Rect("Text", _plate).Stretch(0, 0, 1, 1, 100, 0, 170, 0).AddText("", UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            _text.resizeTextForBestFit = true;
            _text.resizeTextMinSize = UiKit.TextFloor;
            _text.resizeTextMaxSize = UiKit.TextBody;
            var skip = UiKit.Rect("Skip", _plate).Place(1f, 0.5f, -80, 0, 130, 56);
            UiKit.Touchable(skip, 130, 56);
            UiKit.TextButton(skip, L10n.T("tut.skip"), () => { Sfx.Click(); onSkip(); });
            Root.gameObject.SetActive(false);
        }

        public void Show(int step)
        {
            if (!Root.gameObject.activeSelf) Root.gameObject.SetActive(true);
            if (step == _step) return;
            _step = step;
            _progress.text = L10n.T("tut.progress", step + 1, Tutorial.Steps);
            _text.text = L10n.T("tut." + step);
        }

        public void Hide()
        {
            if (Root.gameObject.activeSelf) Root.gameObject.SetActive(false);
            Breathe(false);
            _step = -1;
            Target = null;
        }

        public void Follow(RectTransform target)
        {
            Target = target;
            bool has = target != null && target.gameObject.activeInHierarchy;
            foreach (GameObject part in _parts) if (part.activeSelf != has) part.SetActive(has);
            Breathe(has && !Motion.Reduced);
            if (!has) return;

            target.GetWorldCorners(_corners);
            Vector2 min = Local(_corners[0]), max = Local(_corners[2]);
            Vector2 centre = (min + max) / 2f, hole = HoleFor(max - min);
            _light.uvRect = LightOver(Root.rect, centre, hole);
            _ring.anchoredPosition = centre;
            _ring.sizeDelta = hole / RingShare;
            Pointing hand = HandFor(Root.rect, centre, hole);
            _hand.anchoredPosition = hand.Tip;
            _hand.localScale = new Vector3(hand.Facing.x, hand.Facing.y, 1f);
        }

        public static Vector2 HoleFor(Vector2 target)
        {
            Vector2 hole = target + new Vector2(HoleMargin, HoleMargin);
            return Vector2.Max(hole, new Vector2(hole.y, hole.x) / MostOval);
        }

        public static Rect LightOver(Rect screen, Vector2 centre, Vector2 hole)
        {
            Vector2 picture = hole / LightShare;
            return new Rect(0.5f + (screen.xMin - centre.x) / picture.x, 0.5f + (screen.yMin - centre.y) / picture.y, screen.width / picture.x, screen.height / picture.y);
        }

        public static Pointing HandFor(Rect screen, Vector2 centre, Vector2 hole)
        {
            Vector2 rim = hole * RimDiagonal;
            bool left = centre.x + rim.x + HandReach.xMax > screen.xMax, above = centre.y - rim.y + HandReach.yMin < screen.yMin;
            Vector2 tip = centre + new Vector2(left ? -rim.x : rim.x, above ? rim.y : -rim.y);
            tip.x = Mathf.Clamp(tip.x, screen.xMin - (left ? -HandReach.xMax : HandReach.xMin), screen.xMax - (left ? -HandReach.xMin : HandReach.xMax));
            tip.y = Mathf.Clamp(tip.y, screen.yMin - (above ? -HandReach.yMax : HandReach.yMin), screen.yMax - (above ? -HandReach.yMin : HandReach.yMax));
            return new Pointing { Tip = tip, Facing = new Vector2(left ? -1f : 1f, above ? -1f : 1f) };
        }

        void Breathe(bool on)
        {
            if (on == _breathing) return;
            _breathing = on;
            _ring.DOKill();
            _handArt.DOKill();
            _ring.localScale = Vector3.one;
            _handArt.anchoredPosition = Vector2.zero;
            if (!on) return;
            _ring.DOScale(RingSwell, HalfBreath).SetEase(DG.Tweening.Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(Root.gameObject);
            _handArt.DOAnchorPos(new Vector2(HandNudge, -HandNudge), HalfBreath).SetEase(DG.Tweening.Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(Root.gameObject);
        }

        Vector2 Local(Vector3 world)
        {
            Vector3 local = Root.InverseTransformPoint(world);
            return new Vector2(local.x, local.y);
        }
    }
}
