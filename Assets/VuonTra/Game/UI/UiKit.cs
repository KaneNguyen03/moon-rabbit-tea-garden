using VuonTra.Core;
using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VuonTra.Game.UI
{
    public static class UiKit
    {
        const int UiLayer = 5;
        public const float LipHeight = 10f;

        static Font _body, _title, _fallback;

        public const string BundledFontPath = "Fonts/DejaVuSans";

        public static void UseFonts(Font body, Font title)
        {
            _body = body;
            _title = title;
        }

        public static Font Font => _body != null ? _body : Fallback;

        public static Font TitleFont => _title != null ? _title : Font;

        public static Font FontFor(int size) => size >= TextPrimary ? TitleFont : Font;

        static Font Fallback
        {
            get
            {
                if (_fallback == null) _fallback = Resources.Load<Font>(BundledFontPath);
                if (_fallback == null) _fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _fallback;
            }
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = UiLayer };
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static RectTransform Stretch(this RectTransform rt, float x0, float y0, float x1, float y1,
            float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static RectTransform Place(this RectTransform rt, float anchorX, float anchorY, float x, float y, float width, float height)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(anchorX, anchorY);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(width, height);
            return rt;
        }

        public static RectTransform Band(this RectTransform rt, float left, float right, float bottom, float height)
        {
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, bottom + height);
            return rt;
        }

        public static Image AddTapCatcher(this RectTransform rt)
        {
            Image catcher = rt.AddImage(null, new Color(0, 0, 0, 0));
            catcher.raycastTarget = true;
            return catcher;
        }

        public static Image AddImage(this RectTransform rt, Sprite sprite, Color color, bool sliced = false)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            img.raycastTarget = false;
            return img;
        }

        const string LargeTextKey = "text.large";
        public const float LargeScale = 1.2f;
        public static bool LargeText { get; private set; }
        public static float TextScale => LargeText ? LargeScale : 1f;
        public static event Action TextChanged;

        public static void LoadTextSize() => LargeText = Prefs.GetInt(LargeTextKey, 0) == 1;

        public static void SetLargeText(bool on)
        {
            if (LargeText == on) return;
            LargeText = on;
            Prefs.SetInt(LargeTextKey, on ? 1 : 0);
            TextChanged?.Invoke();
        }

        public static int Scaled(int size) => Mathf.RoundToInt(size * TextScale);

        public const float MinTouch = 126f, TouchGap = 21f;

        public static void Touchable(RectTransform rt) => Touchable(rt, rt.rect.width, rt.rect.height);

        public static void Touchable(RectTransform rt, float width, float height, float least = MinTouch)
        {
            float dx = Mathf.Max(0f, (least - width) / 2f), dy = Mathf.Max(0f, (least - height) / 2f);
            if (rt.Find("Hit") is RectTransform made)
            {
                made.Stretch(0, 0, 1, 1, Mathf.Min(-dx, made.offsetMin.x), Mathf.Min(-dy, made.offsetMin.y), Mathf.Min(-dx, -made.offsetMax.x), Mathf.Min(-dy, -made.offsetMax.y));
                return;
            }
            if (dx <= 0f && dy <= 0f) return;
            Image hit = Rect("Hit", rt).Stretch(0, 0, 1, 1, -dx, -dy, -dx, -dy).AddImage(null, new Color(0, 0, 0, 0));
            hit.raycastTarget = true;
        }

        public static Text AddText(this RectTransform rt, string text, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            var t = rt.gameObject.AddComponent<Text>();
            t.font = FontFor(size);
            t.text = text;
            t.fontSize = Scaled(Mathf.Max(size, TextFloor));
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Text FitOneLine(this Text text, float width, int least)
        {
            text.resizeTextForBestFit = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            least = Mathf.Max(least, TextFloor);
            while (text.fontSize > least && text.preferredWidth > width) text.fontSize--;
            return text;
        }

        public static Text FitOneLine(this Text text, Vector2 box, int least)
        {
            least = Mathf.Max(least, TextFloor);
            text.FitOneLine(box.x, least);
            while (text.fontSize > least && text.preferredHeight > box.y) text.fontSize--;
            return text;
        }

        public static Text OneLineBetween(this Text text, int least, int most)
        {
            text.FitBetween(least, most);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        public static string Shorten(Text text, string value, float width)
        {
            text.text = value;
            if (string.IsNullOrEmpty(value) || text.preferredWidth <= width) return value;
            for (int keep = value.Length - 1; keep > 0; keep--)
            {
                text.text = value.Substring(0, keep).TrimEnd() + "…";
                if (text.preferredWidth <= width) return text.text;
            }
            return text.text;
        }

        public static string ShortenMiddle(Text text, string value, Func<string, string> wrap, float width)
        {
            text.text = wrap(value);
            if (string.IsNullOrEmpty(value) || text.preferredWidth <= width) return text.text;
            for (int keep = value.Length - 1; keep > 1; keep--)
            {
                int head = (keep + 1) / 2;
                text.text = wrap(value.Substring(0, head) + "…" + value.Substring(value.Length - (keep - head)));
                if (text.preferredWidth <= width) return text.text;
            }
            return text.text;
        }

        public static string ShortenKeeping(Text text, string head, string tail, string shortTail, float width)
        {
            text.text = head + tail;
            if (text.preferredWidth <= width) return text.text;
            text.text = head + shortTail;
            if (text.preferredWidth <= width || string.IsNullOrEmpty(head)) return text.text;
            for (int keep = head.Length - 1; keep > 0; keep--)
            {
                text.text = head.Substring(0, keep).TrimEnd() + "…" + shortTail;
                if (text.preferredWidth <= width) return text.text;
            }
            text.text = shortTail.TrimStart();
            return text.text;
        }

        public const float ScrollCueWidth = 10f;

        public static Scrollbar AddScrollCue(ScrollRect scroll, RectTransform view, Sprite panel)
        {
            var bar = Rect("Scrollbar", view).Stretch(1, 0, 1, 1, -(ScrollCueWidth + 4f), 8, 4, 8);
            bar.AddImage(panel, Palette.Alpha(Palette.Ink, 0.12f), true);
            var handle = Rect("Handle", Rect("Sliding Area", bar).Stretch(0, 0, 1, 1)).Stretch(0, 0, 1, 1);
            Image grip = handle.AddImage(panel, Palette.Alpha(Palette.Ink, 0.45f), true);
            var cue = bar.gameObject.AddComponent<Scrollbar>();
            cue.handleRect = handle;
            cue.targetGraphic = grip;
            cue.direction = Scrollbar.Direction.BottomToTop;
            cue.interactable = false;
            scroll.verticalScrollbar = cue;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            return cue;
        }

        public const string PhraseBreak = " · ";
        const char KeepTogether = '\u00A0';

        public static string KeepPhrases(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf(PhraseBreak, StringComparison.Ordinal) < 0) return text;
            string[] phrases = text.Split(new[] { PhraseBreak }, StringSplitOptions.None);
            for (int i = 0; i < phrases.Length; i++) phrases[i] = phrases[i].Replace(' ', KeepTogether);
            return string.Join(KeepTogether + "· ", phrases);
        }

        public static Text FitBetween(this Text text, int least, int most)
        {
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.Max(least, TextFloor);
            text.resizeTextMaxSize = Mathf.Max(Scaled(most), text.resizeTextMinSize);
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        public static void Strokable(RectTransform rt, ScrollRect scroll, Action onStroke, Action onTap)
        {
            Image hit = rt.GetComponent<Image>();
            if (hit == null) hit = rt.AddImage(null, new Color(0, 0, 0, 0));
            hit.raycastTarget = true;
            var trigger = rt.gameObject.AddComponent<EventTrigger>();
            bool stroked = false;
            Entry(trigger, EventTriggerType.InitializePotentialDrag, e => { if (scroll != null && e is PointerEventData p) scroll.OnInitializePotentialDrag(p); });
            Entry(trigger, EventTriggerType.BeginDrag, e =>
            {
                stroked = false;
                if (scroll != null && e is PointerEventData p) scroll.OnBeginDrag(p);
            });
            Entry(trigger, EventTriggerType.Drag, e =>
            {
                if (scroll != null && e is PointerEventData p) scroll.OnDrag(p);
                if (stroked) return;
                stroked = true;
                onStroke?.Invoke();
            });
            Entry(trigger, EventTriggerType.EndDrag, e =>
            {
                stroked = false;
                if (scroll != null && e is PointerEventData p) scroll.OnEndDrag(p);
            });
            Entry(trigger, EventTriggerType.PointerClick, _ =>
            {
                if (stroked) { stroked = false; return; }
                onTap?.Invoke();
            });
        }

        static void Entry(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction<BaseEventData> call)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(call);
            trigger.triggers.Add(entry);
        }

        public static Text Stars(RectTransform parent, int tier, float anchorX, float anchorY, float x, float y, int size = 18)
        {
            int stars = Rarity.Stars(tier);
            size = Mathf.Max(size, TextFloor);
            var pill = Rect("Stars", parent).Place(anchorX, anchorY, x, y, stars * size * 0.95f + 16f, size + 10f);
            pill.AddImage(null, Palette.Alpha(Palette.Paper, 0.92f));
            return Rect("Text", pill).Stretch(0, 0, 1, 1).AddText(Rarity.Marks(tier), size, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        public static void AddShadow(this Text text, float alpha = 0.55f, float distance = 3f)
        {
            var shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = Palette.Alpha(Palette.Ink, alpha);
            shadow.effectDistance = new Vector2(0, -distance);
        }

        static Sprite _fadeUp;

        public static Sprite FadeUp
        {
            get
            {
                if (_fadeUp != null) return _fadeUp;
                var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                for (int y = 0; y < 64; y++)
                {
                    float a = 1f - y / 63f;
                    tex.SetPixel(0, y, new Color(1, 1, 1, a * a));
                }
                tex.Apply();
                _fadeUp = Sprite.Create(tex, new Rect(0, 0, 1, 64), new Vector2(0.5f, 0.5f), 100f);
                _fadeUp.hideFlags = HideFlags.HideAndDontSave;
                return _fadeUp;
            }
        }

        public static Sprite ShadowSprite;

        public static void AddShadow(this RectTransform rt, float spread = 18f, float drop = 12f, float alpha = 0.34f)
        {
            if (ShadowSprite == null) return;
            var shadow = Rect("Shadow", rt).Stretch(0, 0, 1, 1, -spread, -spread - drop, -spread, -spread + drop);
            shadow.AddImage(ShadowSprite, Palette.Alpha(Palette.Mix(Palette.Night, Palette.Ink, 0.5f), alpha), true);
            shadow.SetAsFirstSibling();
        }

        public const int TextFloor = 32;
        public const int TextSmall = TextFloor;
        public const int TextBody = 36;
        public const int TextPrimary = 40;
        public const int TextHud = 48;
        public const int TextTitle = 48;
        public const int TextMoment = 56;
        public const float CardGap = 18f, CardPad = 28f;

        public static Button Secondary(RectTransform root, Sprite panel, string label, Action onClick, int size = TextBody)
        {
            bool painted = UiFrames.Painted(FrameKind.Slot);
            Image edge = root.AddImage(panel, painted ? new Color(0, 0, 0, 0) : Palette.Mix(Palette.Ink, Palette.Paper, 0.25f), true);
            edge.raycastTarget = true;
            var button = root.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = edge;
            button.onClick.AddListener(() => onClick());
            Touchable(root);
            Rect("Face", root).Stretch(0, 0, 1, 1, 3, 3, 3, 3).AddFrame(FrameKind.Slot, panel, Palette.Card);
            Rect("Text", root).Stretch(0, 0, 1, 1, 8, 0, 8, 0).AddText(label, size, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            return button;
        }

        public static Button TextButton(RectTransform root, string label, Action onClick, int size = TextSmall)
        {
            Image hit = root.AddImage(null, new Color(0, 0, 0, 0));
            hit.raycastTarget = true;
            var button = root.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = hit;
            button.onClick.AddListener(() => onClick());
            Touchable(root);
            Rect("Text", root).Stretch(0, 0, 1, 1).AddText(label, size, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            Rect("Rule", root).Band(10, 10, 4, 2).AddImage(null, Palette.Alpha(Palette.Ink, 0.55f));
            return button;
        }

        public const float LockSize = 44f;

        public static RectTransform LockBadge(RectTransform parent, Sprite panel)
        {
            var badge = Rect("Lock", parent).Place(0f, 1f, -12, 14, LockSize, LockSize);
            badge.AddImage(panel, Palette.Ink, true);
            Rect("Plate", badge).Stretch(0, 0, 1, 1, 3, 3, 3, 3).AddImage(panel, Palette.Paper, true);
            Rect("Shackle", badge).Place(0.5f, 0.5f, 0, 6, 18, 22).AddImage(panel, Palette.Ink, true);
            Rect("Gap", badge).Place(0.5f, 0.5f, 0, 5, 8, 14).AddImage(panel, Palette.Paper, true);
            Rect("Body", badge).Place(0.5f, 0.5f, 0, -6, 26, 17).AddImage(null, Palette.Ink);
            Rect("Keyhole", badge).Place(0.5f, 0.5f, 0, -6, 4, 8).AddImage(null, Palette.Paper);
            return badge;
        }

        public static ChunkyButton Chunky(RectTransform root, Sprite panel, Action onClick)
        {
            var view = new ChunkyButton { Root = root, Painted = UiFrames.Painted(FrameKind.Button) };
            view.Lip = root.AddImage(panel, view.Painted ? new Color(0, 0, 0, 0) : Palette.CarrotLip, true);
            view.Lip.raycastTarget = true;
            view.Button = root.gameObject.AddComponent<Button>();
            view.Button.transition = Selectable.Transition.None;
            view.Button.targetGraphic = view.Lip;
            Touchable(root);
            view.FaceRect = Rect("Face", root).Stretch(0, 0, 1, 1, 0, LipHeight, 0, 0);
            view.Face = view.FaceRect.AddFrame(FrameKind.Button, panel, Palette.Carrot);
            view.Shine = Rect("Shine", view.FaceRect).Stretch(0, 0.5f, 1, 1, 5, 0, 5, 5)
                .AddImage(panel, new Color(1f, 1f, 1f, view.Painted ? 0f : 0.2f), true).gameObject;
            view.Dip = root.gameObject.AddComponent<PressDip>();
            view.Dip.Face = view.FaceRect;
            view.Dip.Button = view.Button;
            view.Dip.Pressed = onClick;
            view.Button.onClick.AddListener(view.Dip.Fire);
            return view;
        }

        public static Slider AddSlider(RectTransform root, Sprite panel, Sprite round, float value, Action<float> onChange)
        {
            var slider = root.gameObject.AddComponent<Slider>();
            Touchable(root);
            var track = Rect("Track", root).Stretch(0, 0.5f, 1, 0.5f, 0, -9, 0, -9);
            track.AddFrame(FrameKind.Bar, panel, Palette.Track).raycastTarget = true;

            var fillArea = Rect("Fill Area", root).Stretch(0, 0.5f, 1, 0.5f, 0, -9, 0, -9);
            var fill = Rect("Fill", fillArea).Stretch(0, 0, 0, 1);
            fill.AddImage(panel, Palette.Carrot, true);

            var handleArea = Rect("Handle Area", root).Stretch(0, 0.5f, 1, 0.5f, 26, -26, 26, -26);
            var handle = Rect("Handle", handleArea);
            handle.anchorMin = new Vector2(0, 0.5f);
            handle.anchorMax = new Vector2(0, 0.5f);
            handle.sizeDelta = new Vector2(52, 52);
            Image knob = handle.AddImage(round, Palette.Card);
            knob.raycastTarget = true;
            knob.preserveAspect = true;
            Rect("Dot", handle).Place(0.5f, 0.5f, 0, 0, 24, 24).AddImage(round, Palette.Carrot);

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = knob;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;
            slider.onValueChanged.AddListener(v => onChange(v));
            return slider;
        }

        public static string Seconds(double value)
        {
            return L10n.Number(value.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ','));
        }

        public static string Times(double value)
        {
            return L10n.Number(value.ToString(value >= 100 ? "0" : "0.0", CultureInfo.InvariantCulture).Replace('.', ','));
        }
    }

    public sealed class ChunkyButton
    {
        public RectTransform Root, FaceRect;
        public Image Lip, Face;
        public Button Button;
        public GameObject Shine;
        public PressDip Dip;
        public bool Painted;

        GameObject _lock;

        public static Color InkFor(bool on) => on ? Palette.OnCarrot : Palette.Ink;

        public void SetShort(bool on)
        {
            if (on && _lock == null) _lock = UiKit.LockBadge(Root, Lip.sprite).gameObject;
            if (_lock != null && _lock.activeSelf != on) _lock.SetActive(on);
        }

        public void SetEnabled(bool on)
        {
            Button.interactable = on;
            Lip.color = on && !Painted ? Palette.CarrotLip : new Color(0, 0, 0, 0);
            Face.color = Painted ? (on ? Color.white : Palette.Track) : (on ? Palette.Carrot : Palette.Track);
            if (Shine != null && Shine.activeSelf != on) Shine.SetActive(on);
        }

        public void Shake(Tweens tweens)
        {
            if (Motion.Reduced) return;
            RectTransform face = FaceRect;
            tweens.Add(0.28f, t =>
            {
                if (face == null) return;
                float x = Mathf.Sin(t * Mathf.PI * 5f) * (1f - t) * 12f;
                face.offsetMin = new Vector2(x, face.offsetMin.y);
                face.offsetMax = new Vector2(x, face.offsetMax.y);
            }, Ease.Linear, 0f, () =>
            {
                if (face == null) return;
                face.offsetMin = new Vector2(0f, face.offsetMin.y);
                face.offsetMax = new Vector2(0f, face.offsetMax.y);
            });
        }

        public void Press(Tweens tweens)
        {
            if (Dip != null && Dip.Busy) return;
            RectTransform face = FaceRect;
            tweens.Add(Motion.Tap, t =>
            {
                if (face == null) return;
                float dip = Ease.Pop(t) * UiKit.LipHeight * 0.8f;
                face.offsetMin = new Vector2(0, UiKit.LipHeight - dip);
                face.offsetMax = new Vector2(0, -dip);
            }, Ease.Linear);
        }
    }
}
