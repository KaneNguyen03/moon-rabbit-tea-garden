using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public static class SceneOverlays
    {
        public const int Budget = 2;
        public const float VignetteStrength = 0.22f;
        public const float MoonlightStrength = 0.10f;
        public const float GrassTileStrength = 0.40f;
        public const float LanternPoolAlpha = 0.45f;

        public static Color OnScreen(Color c) => (Color32)c;

        public static Color Washed(Color under, Color wash)
        {
            if (wash.a <= 0f) return under;
            Color tone = Palette.Mix(under.linear, wash.linear, wash.a).gamma;
            return Palette.Alpha(tone, under.a);
        }

        public static readonly Color DayLight = Palette.Alpha(Palette.Lantern, 0.03f);
        public static readonly Color DuskLight = Palette.Alpha(Palette.Carrot, 0.06f);
        public static readonly Color DawnLight = Palette.Alpha(Palette.Mix(Palette.Blush, new Color(0.62f, 0.77f, 1f), 0.5f), 0.08f);

        public static Color LightAt(double hour)
        {
            float lift = (float)((1d - Daylight.NightAt(hour)) / (1d - Daylight.DayFloor));
            switch (Daylight.PhaseAt(hour))
            {
                case DayPhase.Dusk: return Palette.Alpha(DuskLight, DuskLight.a * lift);
                case DayPhase.Dawn: return Palette.Alpha(DawnLight, DawnLight.a * lift);
                case DayPhase.Day: return DayLight;
                default: return Color.clear;
            }
        }

        public static readonly Color DayRain = Palette.Alpha(Palette.Mix(Palette.Night, Palette.Grass, 0.5f), 0.10f);
        public static readonly Color NightRain = new Color(0.16f, 0.23f, 0.38f, 0.22f);

        public static Color RainAt(double hour)
        {
            double dark = (Daylight.NightAt(hour) - Daylight.DayFloor) / (1d - Daylight.DayFloor);
            return Palette.Mix(DayRain, NightRain, (float)dark);
        }

        public static Color Combined(Color first, Color second)
        {
            float a = 1f - (1f - first.a) * (1f - second.a);
            if (a <= 0f) return Color.clear;
            Color low = first.linear, high = second.linear;
            float keep = first.a * (1f - second.a);
            var tone = new Color((low.r * keep + high.r * second.a) / a, (low.g * keep + high.g * second.a) / a, (low.b * keep + high.b * second.a) / a, 1f);
            return Palette.Alpha(tone.gamma, a);
        }

        public static List<Graphic> Over(RectTransform canvas, Transform world, Transform hud)
        {
            var found = new List<Graphic>();
            var canvasCorners = new Vector3[4];
            canvas.GetWorldCorners(canvasCorners);
            var corners = new Vector3[4];
            for (int i = world.GetSiblingIndex() + 1; i < hud.GetSiblingIndex(); i++)
                foreach (Graphic g in canvas.GetChild(i).GetComponentsInChildren<Graphic>(true))
                {
                    if (!g.enabled || !g.gameObject.activeInHierarchy || g.color.a <= 0f || g.canvasRenderer.GetAlpha() <= 0f || Hidden(g.transform)) continue;
                    g.rectTransform.GetWorldCorners(corners);
                    if (Covers(corners, canvasCorners)) found.Add(g);
                }
            return found;
        }

        static bool Hidden(Transform t)
        {
            for (; t != null; t = t.parent)
            {
                var group = t.GetComponent<CanvasGroup>();
                if (group != null && group.alpha <= 0f) return true;
            }
            return false;
        }

        static bool Covers(Vector3[] rect, Vector3[] screen)
        {
            const float Slack = 1f;
            return rect[0].x <= screen[0].x + Slack && rect[0].y <= screen[0].y + Slack
                && rect[2].x >= screen[2].x - Slack && rect[2].y >= screen[2].y - Slack;
        }
    }
}
