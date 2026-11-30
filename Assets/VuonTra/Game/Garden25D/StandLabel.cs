using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;
using VuonTra.Game.UI;

namespace VuonTra.Game
{
    public sealed class StandLabel : MonoBehaviour
    {
        public const int TextUnits = 24;
        public const float PlateHeight = 56f, PlatePadding = 18f, PlateWidth = 220f, Gap = 6f, Above = 0.12f, Drop = 8f;
        static readonly Color Plate = Palette.Alpha(Palette.Mix(Palette.Ink, Palette.Night, 0.35f), 0.92f);

        Canvas _canvas;
        Text _pad, _level;
        GameObject _padPlate, _levelPlate;
        int _shownLevel = -1;
        float _unit;

        public Canvas Canvas => _canvas;
        public Text PadText => _pad;
        public Text LevelText => _level;
        public bool PadShown => _padPlate.activeSelf;
        public bool LevelShown => _levelPlate.activeSelf;
        public float WidthOf(bool pad, bool level) =>
            Mathf.Max(pad ? ((RectTransform)_padPlate.transform).rect.width : 0f, level ? ((RectTransform)_levelPlate.transform).rect.width : 0f) * _unit;

        public static float UnitMetres(CameraSpec spec) =>
            (float)(2d * spec.DefaultDistance * System.Math.Tan(spec.FovDegrees * System.Math.PI / 360d) / GardenFraming.CanvasHeight);

        public float HeightOf(bool pad, bool level) => ((pad ? PlateHeight : 0f) + (pad && level ? Gap : 0f) + (level ? PlateHeight : 0f)) * _unit;

        public static StandLabel Attach(GardenStand stand, CameraSpec spec, Sprite round)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(Canvas));
            go.transform.SetParent(stand.transform, false);
            go.transform.localRotation = Quaternion.Euler((float)spec.TiltDegrees, 0f, 0f);
            StandLabel label = go.AddComponent<StandLabel>();
            label._canvas = go.GetComponent<Canvas>();
            label._canvas.renderMode = RenderMode.WorldSpace;
            label._canvas.overrideSorting = true;
            label._canvas.sortingOrder = GardenStand.WorkerOrder + 3;
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = new Vector2(PlateWidth, PlateHeight * 2f + Gap);
            rect.pivot = new Vector2(0.5f, 0f);
            label._unit = UnitMetres(spec);
            rect.localScale = Vector3.one * label._unit;
            label._padPlate = Pill(rect, "Pad", round, out label._pad);
            label._levelPlate = Pill(rect, "Level", round, out label._level);
            label._pad.text = L10n.T("pad.hint") + " +";
            Hug((RectTransform)label._padPlate.transform, label._pad);
            label._padPlate.SetActive(false);
            label._levelPlate.SetActive(false);
            foreach (Transform part in go.GetComponentsInChildren<Transform>(true)) part.gameObject.layer = stand.gameObject.layer;
            return label;
        }

        static GameObject Pill(RectTransform parent, string name, Sprite round, out Text text)
        {
            RectTransform pill = UiKit.Rect(name, parent).Place(0.5f, 0f, 0f, PlateHeight / 2f, PlateWidth, PlateHeight);
            RectTransform band = UiKit.Rect("Band", pill).Stretch(0, 0, 1, 1, PlateHeight / 2f, 0, PlateHeight / 2f, 0);
            band.AddImage(null, Plate).raycastTarget = false;
            Cap(pill, "Left Cap", 0f, Image.OriginHorizontal.Left, round);
            Cap(pill, "Right Cap", 1f, Image.OriginHorizontal.Right, round);
            text = UiKit.Rect("Text", pill).Stretch(0, 0, 1, 1, PlatePadding, 0, PlatePadding, 0).AddText("", TextUnits, Palette.Paper, TextAnchor.MiddleCenter, FontStyle.Bold);
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            return pill.gameObject;
        }

        static void Cap(RectTransform pill, string name, float side, Image.OriginHorizontal origin, Sprite round)
        {
            float x = side == 0f ? PlateHeight / 2f : -PlateHeight / 2f;
            Image cap = UiKit.Rect(name, pill).Place(side, 0.5f, x, 0f, PlateHeight, PlateHeight).AddImage(round, Plate);
            cap.raycastTarget = false;
            cap.type = Image.Type.Filled;
            cap.fillMethod = Image.FillMethod.Horizontal;
            cap.fillOrigin = (int)origin;
            cap.fillAmount = 0.5f;
        }

        static void Hug(RectTransform pill, Text text)
        {
            pill.sizeDelta = new Vector2(text.preferredWidth + 2f * PlatePadding, PlateHeight);
        }

        public void PlaceAbove(double metres) => transform.localPosition = new Vector3(0f, (float)metres + Above, 0f);

        public void PlaceCentre(Vector3 local) => transform.localPosition = local - transform.localRotation * Vector3.up * ((PlateHeight / 2f + Drop) * _unit);

        public void Shift(float metres) => transform.localPosition += Vector3.right * metres;

        public void Show(bool pad, bool level, int number) => Show(pad, level, number, false);

        public void Show(bool pad, bool level, int number, bool levelFirst)
        {
            if (_padPlate.activeSelf != pad) _padPlate.SetActive(pad);
            if (_levelPlate.activeSelf != level) _levelPlate.SetActive(level);
            float first = PlateHeight / 2f, second = PlateHeight + Gap + PlateHeight / 2f;
            ((RectTransform)_levelPlate.transform).anchoredPosition = new Vector2(0f, levelFirst || !pad ? first : second);
            ((RectTransform)_padPlate.transform).anchoredPosition = new Vector2(0f, !levelFirst || !level ? first : second);
            if (level) Number(number);
        }

        public void Number(int number)
        {
            if (number == _shownLevel) return;
            _shownLevel = number;
            _level.text = L10n.StationLevel(number);
            Hug((RectTransform)_levelPlate.transform, _level);
        }
    }
}
