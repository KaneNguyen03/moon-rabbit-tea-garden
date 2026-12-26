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

        public sealed class Look
        {
            public Vector2 Margin, TipAt, TipOff, Facing = Vector2.one;
            public float Corner, Seat;

            public Rect Aimed(Rect target) => Seat > 0f ? new Rect(target.center.x, target.yMin + Seat, 0f, 0f) : target;

            public Rect HoleFor(Rect aimed) => new Rect(aimed.position - Margin / 2f, aimed.size + Margin);
        }

        public struct Aim
        {
            public RectTransform Target, With;
            public Look Look;

            public Aim(RectTransform target, Look look, RectTransform with = null)
            {
                Target = target;
                Look = look;
                With = with;
            }
        }

        public static readonly Look Station = new Look { Margin = new Vector2(22f, 100f), TipAt = new Vector2(0.84f, 0.27f) };
        public static readonly Look Pad = new Look { Margin = new Vector2(100f, 100f), TipAt = new Vector2(0.6f, 0.06f) };
        public static readonly Look Tab = new Look { Margin = new Vector2(224f, 224f), Seat = 99f, TipOff = new Vector2(-34f, 22f), Facing = -Vector2.one };
        public static readonly Look Button = new Look { Margin = new Vector2(40f, 40f), Corner = 50f, TipAt = new Vector2(0.3f, 0f), TipOff = new Vector2(0f, 20f) };
        public static readonly Look CardButton = new Look { Margin = new Vector2(40f, 40f), Corner = 50f, TipAt = new Vector2(0.2f, 0f), TipOff = new Vector2(0f, 20f) };
        public static readonly Look Close = new Look { Margin = new Vector2(30f, 30f), TipAt = new Vector2(0.5f, 0.5f), TipOff = new Vector2(-26f, -34f), Facing = new Vector2(-1f, 1f) };

        public const float Dim = 0.55f, HandSize = 120f, Swell = 6f, HalfBreath = 0.6f;
        public const float RingPicture = 256f, RingRadius = 108f, RingLine = 4f;
        const float HandNudge = 18f, HandTilt = 30f;
        static readonly Vector2 FingertipPivot = new Vector2(0.62f, 0.97f);
        static readonly Rect HandReach = Rect.MinMaxRect(-67f, -157f, 116f, 26f);

        public RectTransform Root { get; private set; }
        public RectTransform Target { get; private set; }

        readonly RectTransform _ring, _hand, _handArt, _plate;
        readonly GuideLight _light;
        readonly Image _ringArt;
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
            _light = UiKit.Rect("Light", Root).Stretch(0, 0, 1, 1).gameObject.AddComponent<GuideLight>();
            _light.Picture = catalog.GuideLight;
            _light.color = Palette.Alpha(Palette.Night, Dim);
            _light.raycastTarget = false;
            _ring = UiKit.Rect("Ring", Root).Place(0.5f, 0.5f, 0, 0, HandSize, HandSize);
            _ringArt = UiKit.Rect("Art", _ring).Stretch(0, 0, 1, 1).AddImage(catalog.GuideRing, Palette.Lantern);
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

        public void Follow(Aim aim)
        {
            Target = aim.Target;
            bool has = Target != null && Target.gameObject.activeInHierarchy;
            foreach (GameObject part in _parts) if (part.activeSelf != has) part.SetActive(has);
            Breathe(has && !Motion.Reduced);
            if (!has) return;

            Rect target = Local(Target);
            if (aim.With != null && aim.With.gameObject.activeInHierarchy) target = Around(target, Local(aim.With));
            Rect aimed = aim.Look.Aimed(target), hole = aim.Look.HoleFor(aimed);
            _light.Shine(hole, aim.Look.Corner);
            PlaceRing(hole, aim.Look.Corner);
            Pointing hand = HandFor(Root.rect, aimed, aim.Look);
            _hand.anchoredPosition = hand.Tip;
            _hand.localScale = new Vector3(hand.Facing.x, hand.Facing.y, 1f);
        }

        void PlaceRing(Rect hole, float corner)
        {
            Rect rim = RimFor(Root.rect, hole, corner);
            Image.Type type = corner > 0f ? Image.Type.Sliced : Image.Type.Simple;
            if (_ringArt.type != type) _ringArt.type = type;
            if (corner > 0f && !Mathf.Approximately(_ringArt.pixelsPerUnitMultiplier, RingRadius / corner)) _ringArt.pixelsPerUnitMultiplier = RingRadius / corner;
            Vector2 radius = corner > 0f ? new Vector2(corner, corner) : rim.size / 2f;
            _ring.anchoredPosition = rim.center;
            _ring.sizeDelta = rim.size + radius * (RingPicture / RingRadius - 2f);
        }

        public static Rect RimFor(Rect screen, Rect hole, float corner)
        {
            Vector2 radius = corner > 0f ? new Vector2(corner, corner) : hole.size / 2f;
            Vector2 room = new Vector2(Swell, Swell) + radius * (RingLine / RingRadius);
            Rect inside = Rect.MinMaxRect(
                Mathf.Max(hole.xMin, screen.xMin + room.x), Mathf.Max(hole.yMin, screen.yMin + room.y),
                Mathf.Min(hole.xMax, screen.xMax - room.x), Mathf.Min(hole.yMax, screen.yMax - room.y));
            return inside.width < hole.width / 2f || inside.height < hole.height / 2f ? hole : inside;
        }

        public static Pointing HandFor(Rect screen, Rect aimed, Look look)
        {
            Vector2 off = Vector2.Scale(look.TipAt - Vector2.one / 2f, aimed.size) + look.TipOff, facing = look.Facing;
            Vector2 tip = aimed.center + off;
            if (tip.x + Reach(facing.x, HandReach.xMin, HandReach.xMax).y > screen.xMax || tip.x + Reach(facing.x, HandReach.xMin, HandReach.xMax).x < screen.xMin)
            {
                facing.x = -facing.x;
                tip.x = aimed.center.x - off.x;
            }
            if (tip.y + Reach(facing.y, HandReach.yMin, HandReach.yMax).y > screen.yMax || tip.y + Reach(facing.y, HandReach.yMin, HandReach.yMax).x < screen.yMin)
            {
                facing.y = -facing.y;
                tip.y = aimed.center.y - off.y;
            }
            Vector2 across = Reach(facing.x, HandReach.xMin, HandReach.xMax), up = Reach(facing.y, HandReach.yMin, HandReach.yMax);
            tip.x = Mathf.Clamp(tip.x, screen.xMin - across.x, screen.xMax - across.y);
            tip.y = Mathf.Clamp(tip.y, screen.yMin - up.x, screen.yMax - up.y);
            return new Pointing { Tip = tip, Facing = facing };
        }

        static Vector2 Reach(float facing, float low, float high) => facing > 0f ? new Vector2(low, high) : new Vector2(-high, -low);

        static Rect Around(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));

        void Breathe(bool on)
        {
            if (on == _breathing) return;
            _breathing = on;
            _ringArt.rectTransform.DOKill();
            _handArt.DOKill();
            _ringArt.rectTransform.sizeDelta = Vector2.zero;
            _handArt.anchoredPosition = Vector2.zero;
            if (!on) return;
            _ringArt.rectTransform.DOSizeDelta(new Vector2(2f * Swell, 2f * Swell), HalfBreath).SetEase(DG.Tweening.Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(Root.gameObject);
            _handArt.DOAnchorPos(new Vector2(HandNudge, -HandNudge), HalfBreath).SetEase(DG.Tweening.Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(Root.gameObject);
        }

        Rect Local(RectTransform target)
        {
            target.GetWorldCorners(_corners);
            Vector2 low = Root.InverseTransformPoint(_corners[0]), high = Root.InverseTransformPoint(_corners[2]);
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }
    }
}
