using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VuonTra.Game.UI
{
    public sealed partial class GardenScreen
    {
        public const float ChipGap = 8f, ChipLeft = 13f, ChipRowStep = HudChipHeight + ChipGap, ChipRows = 12f;
        const float SeasonSlotWidth = 132f, GoldenSlotWidth = 170f, JarSlotWidth = 118f, LeafSlotWidth = 150f, ChipIconRoom = 56f, ChipTextRight = 14f, SeasonTextRoom = 20f;

        const float HudLeastWidth = HudCameraRowAt - UiKit.MinTouch;

        public static float ChipRowY(int row) => HudChipY - row * ChipRowStep;

        public static float PillZoneLeft(float hudWidth) => hudWidth - HudCornerRight - NewcomerView.PillWidth - ChipGap;

        readonly List<Rect> _chipFaces = new List<Rect>();
        readonly List<Rect> _chipHits = new List<Rect>();
        readonly List<float> _chipLefts = new List<float>();
        readonly Vector3[] _chipCorners = new Vector3[4];
        readonly List<Image> _faceImages = new List<Image>();

        public static float OneLineWidth(Text text)
        {
            if (string.IsNullOrEmpty(text.text)) return 0f;
            TextGenerationSettings settings = text.GetGenerationSettings(Vector2.zero);
            settings.resizeTextForBestFit = false;
            settings.fontSize = text.resizeTextForBestFit ? text.resizeTextMaxSize : text.fontSize;
            settings.horizontalOverflow = HorizontalWrapMode.Overflow;
            return text.cachedTextGeneratorForLayout.GetPreferredWidth(text.text, settings) / Mathf.Max(0.0001f, text.pixelsPerUnit);
        }

        static float FitWidth(Text text, float least, float sides) => Mathf.Max(least, Mathf.Ceil(OneLineWidth(text) + sides + 4f));

        public static void HangHit(RectTransform chip)
        {
            var hit = chip.Find("Hit") as RectTransform;
            if (hit == null)
            {
                hit = UiKit.Rect("Hit", chip);
                hit.AddImage(null, new Color(0, 0, 0, 0)).raycastTarget = true;
            }
            hit.anchorMin = hit.anchorMax = new Vector2(0.5f, 1f);
            hit.pivot = new Vector2(0.5f, 1f);
            hit.anchoredPosition = Vector2.zero;
            hit.sizeDelta = new Vector2(Mathf.Max(chip.sizeDelta.x, UiKit.MinTouch), UiKit.MinTouch);
        }

        RectTransform _laidSeasonChip;
        float _laidWidth, _laidFair, _laidScale;
        int _laidShown = -1;
        string _laidSeason, _laidGolden, _laidJars, _laidLeaves;

        bool HudChipsUnchanged(float width)
        {
            int shown = (_seasonChip.gameObject.activeSelf ? 1 : 0) | (_goldenChip.gameObject.activeSelf ? 2 : 0) | (_jarChip.gameObject.activeSelf ? 4 : 0)
                | (_leafChip.gameObject.activeSelf ? 8 : 0) | (_moonPill.gameObject.activeSelf ? 16 : 0) | (FairCard != null && FairCard.ChipShown ? 32 : 0);
            float fair = FairCard != null ? FairCard.Chip.sizeDelta.x : 0f;
            bool same = _laidSeasonChip == _seasonChip && _laidWidth == width && _laidShown == shown && _laidFair == fair && _laidScale == UiKit.TextScale
                && ReferenceEquals(_laidSeason, _seasonText.text) && ReferenceEquals(_laidGolden, _goldenText.text)
                && ReferenceEquals(_laidJars, _jarText.text) && ReferenceEquals(_laidLeaves, _leafText.text);
            _laidSeasonChip = _seasonChip;
            _laidWidth = width;
            _laidShown = shown;
            _laidFair = fair;
            _laidScale = UiKit.TextScale;
            _laidSeason = _seasonText.text;
            _laidGolden = _goldenText.text;
            _laidJars = _jarText.text;
            _laidLeaves = _leafText.text;
            return same;
        }

        void LayoutHudChips()
        {
            if (_hud == null) return;
            float width = _hud.rect.width;
            if (width < HudLeastWidth) width = ReferenceWidth;
            if (HudChipsUnchanged(width)) return;
            float limit = PillZoneLeft(width);
            _chipFaces.Clear();
            _chipHits.Clear();
            RectTransform energy = _energyButton != null ? _energyButton.Root : null;
            if (energy != null && !EnergyDocked && energy.anchorMin.x == energy.anchorMax.x) Block(energy, true);
            if (_camera != null && _camera.anchorMin.x == 0.5f) Block(_camera, true);

            float seasonWidth = SeasonSlotWidth;
            if (_seasonChip.gameObject.activeSelf)
            {
                seasonWidth = FitWidth(_seasonText, SeasonSlotWidth, SeasonTextRoom);
                Put(_seasonChip, ChipLeft, 0, seasonWidth, false);
            }
            float goldenLeft = ChipLeft + seasonWidth + ChipGap + 2f;
            float goldenWidth = FitWidth(_goldenText, GoldenSlotWidth, ChipIconRoom + ChipTextRight);
            if (_goldenChip.gameObject.activeSelf) Slot(_goldenChip, goldenLeft, goldenWidth, limit);
            float jarLeft = goldenLeft + Mathf.Max(GoldenSlotWidth, goldenWidth) + ChipGap;
            if (_jarChip.gameObject.activeSelf) Slot(_jarChip, jarLeft, FitWidth(_jarText, JarSlotWidth, ChipIconRoom + ChipTextRight), limit);

            if (_leafChip.gameObject.activeSelf) Pack(_leafChip, FitWidth(_leafText, LeafSlotWidth, ChipIconRoom + ChipTextRight), true, limit);
            if (_moonPill.gameObject.activeSelf) Pack(_moonPill, MoonPillWidth, false, limit);
            if (FairCard != null && FairCard.ChipShown) Pack(FairCard.Chip, FairCard.Chip.sizeDelta.x, true, limit);
        }

        float ReferenceWidth => _canvas != null && _canvas.GetComponent<CanvasScaler>() is CanvasScaler scaler ? scaler.referenceResolution.x : 1080f;

        Rect HudBox(RectTransform rt)
        {
            rt.GetWorldCorners(_chipCorners);
            Vector3 a = _hud.InverseTransformPoint(_chipCorners[0]), b = _hud.InverseTransformPoint(_chipCorners[2]);
            float half = _hud.rect.width / 2f;
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x) + half, Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x) + half, Mathf.Max(a.y, b.y));
        }

        Rect FaceBox(RectTransform rt)
        {
            Rect box = HudBox(rt);
            rt.GetComponentsInChildren(false, _faceImages);
            foreach (Image image in _faceImages)
            {
                if (image.color.a < 0.01f || image.name == "Shadow" || image.transform == rt) continue;
                Rect part = HudBox(image.rectTransform);
                box = Rect.MinMaxRect(Mathf.Min(box.xMin, part.xMin), Mathf.Min(box.yMin, part.yMin), Mathf.Max(box.xMax, part.xMax), Mathf.Max(box.yMax, part.yMax));
            }
            return box;
        }

        public float GainLane(RectTransform under)
        {
            float lane = -HudGainLane;
            if (_hud == null) return lane;
            float x = HudBox(under).center.x, half = FeelLayer.GainWidth / 2f, fall = FeelLayer.GainSink * FeelLayer.GainLife;
            for (int pass = 0; pass <= _hud.childCount; pass++)
            {
                bool moved = false;
                var gain = Rect.MinMaxRect(x - half, lane - FeelLayer.GainHeight / 2f - fall, x + half, lane + FeelLayer.GainHeight / 2f);
                for (int i = 0; i < _hud.childCount; i++)
                {
                    var child = (RectTransform)_hud.GetChild(i);
                    if (!child.gameObject.activeSelf || child == under || child.GetComponentInChildren<Graphic>() == null) continue;
                    Rect box = FaceBox(child);
                    if (box.width >= _hud.rect.width * 0.9f || box.yMax > HudRowY - UiKit.MinTouch / 2f) continue;
                    if (!gain.Overlaps(box)) continue;
                    lane = box.yMin - ChipGap - FeelLayer.GainHeight / 2f;
                    moved = true;
                    break;
                }
                if (!moved) break;
            }
            return lane;
        }

        void Block(RectTransform rt, bool tappable)
        {
            Rect box = HudBox(rt);
            _chipFaces.Add(box);
            if (tappable) _chipHits.Add(Rect.MinMaxRect(box.xMin, Mathf.Min(box.yMin, box.center.y - UiKit.MinTouch / 2f), box.xMax, Mathf.Max(box.yMax, box.center.y + UiKit.MinTouch / 2f)));
        }

        static Rect Face(float left, int row, float width) => new Rect(left, ChipRowY(row) - HudChipHeight / 2f, width, HudChipHeight);

        static Rect HitOf(Rect face)
        {
            float w = Mathf.Max(face.width, UiKit.MinTouch);
            return new Rect(face.center.x - w / 2f, face.yMax - UiKit.MinTouch, w, UiKit.MinTouch);
        }

        void Put(RectTransform chip, float left, int row, float width, bool tappable)
        {
            Rect face = Face(left, row, width);
            chip.anchorMin = chip.anchorMax = new Vector2(0f, 1f);
            chip.pivot = new Vector2(0.5f, 0.5f);
            chip.sizeDelta = new Vector2(width, HudChipHeight);
            chip.anchoredPosition = new Vector2(face.center.x, face.center.y);
            _chipFaces.Add(face);
            if (!tappable) return;
            HangHit(chip);
            _chipHits.Add(HitOf(face));
        }

        void Slot(RectTransform chip, float left, float width, float limit)
        {
            Rect face = Face(left, 0, width);
            if (face.xMax <= limit && !Hits(face, _chipFaces) && !Hits(face, _chipHits)) Put(chip, left, 0, width, false);
            else Pack(chip, width, false, limit);
        }

        void Pack(RectTransform chip, float width, bool tappable, float limit)
        {
            List<float> lefts = _chipLefts;
            for (int row = 0; row < ChipRows; row++)
            {
                Rect band = Face(0f, row, 1f);
                lefts.Clear();
                lefts.Add(ChipLeft);
                foreach (Rect placed in _chipFaces)
                    if (placed.yMax > band.yMin && placed.yMin < band.yMax) lefts.Add(placed.xMax + ChipGap);
                foreach (Rect placed in _chipHits)
                    if (placed.yMax > band.yMin && placed.yMin < band.yMax) lefts.Add(placed.xMax + ChipGap);
                lefts.Sort();
                foreach (float left in lefts)
                {
                    Rect face = Face(left, row, width);
                    if (face.xMax > limit) break;
                    if (Hits(face, _chipFaces) || Hits(face, _chipHits)) continue;
                    if (tappable && (HitOf(face).xMin < 0f || Hits(HitOf(face), _chipHits) || Hits(HitOf(face), _chipFaces))) continue;
                    Put(chip, left, row, width, tappable);
                    return;
                }
            }
            Put(chip, ChipLeft, (int)ChipRows, width, tappable);
        }

        static bool Hits(Rect box, List<Rect> placed)
        {
            foreach (Rect other in placed)
                if (box.xMin < other.xMax && box.xMax > other.xMin && box.yMin < other.yMax && box.yMax > other.yMin) return true;
            return false;
        }
    }
}
