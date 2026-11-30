using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        public static readonly int[] EarlyGardenLevels = { 2, 3, 4, 5, 6, 7 };
        static readonly string[] EarlyGardenNames = { "Bông", "Mây", "Sương", "Cốm", "Mè", "Sao", "Lam", "Trăng" };

        public static string EarlyGardenFrame(int level, string locale) => "169-cap-" + level + "-" + locale;

        public static int EarlyGardenSegments(int level) => level >= 6 ? 2 : level >= 3 ? 1 : 0;

        public static GameState EarlyGarden(GameRunner runner, int level)
        {
            GameState s = GameState.NewGame(runner.Catalog.BuildDefs());
            int segments = EarlyGardenSegments(level);
            s.Plots = Expansion.PlotsForSegments(runner.Defs, segments);
            s.Grid = new GardenGrid(segments);
            s.RestSpots = Mathf.Min(RestSpots.Max, RestSpots.Starting + segments);
            for (int i = 0; i < s.Plots; i++) s.Levels[i] = Mathf.Max(1, 30 - 4 * i);
            s.HintSeen = true;
            s.IntrosKnown = true;
            s.IntrosSeen.UnionWith(Intros.All);
            s.IntrosTried.UnionWith(Intros.All);
            s.TutorialStep = Tutorial.Steps;
            s.Coins = new BigNum(2.4e5 * level);
            for (int k = 0; k < Mathf.Min(EarlyGardenNames.Length, s.Plots); k++)
            {
                Rabbit rabbit = Rabbits.Arrive(s, k % 3, EarlyGardenNames[k], 0.13 * k);
                Rabbits.Assign(s, rabbit.Id, k);
            }
            s.GardenXp = Garden.XpForLevel(level);
            GardenGrid.Settle(runner.Defs, s);
            return s;
        }

        static readonly string[] FlatOrLight = { "Path", "Stone", "Flagstone", "Dash", "Wash", "Veil", "Edge", "Shade", "LanternPool", "LanternGlow", "PondGlow", "Ripple", "Glow", "Petal", "Grass", "Hit" };

        static bool Forest(string name) => name.StartsWith("Rim ") || name.StartsWith("Wood ") || name == "Tree";

        static Rect OnCanvas(RectTransform canvas, RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector2 a = canvas.InverseTransformPoint(corners[0]), b = canvas.InverseTransformPoint(corners[2]);
            Vector2 origin = canvas.rect.min;
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x) - origin.x, Mathf.Min(a.y, b.y) - origin.y, Mathf.Max(a.x, b.x) - origin.x, Mathf.Max(a.y, b.y) - origin.y);
        }

        static void MeasureEarlyGarden(GardenScreen screen, GameRunner runner, string frame)
        {
            var canvas = (RectTransform)screen.transform.Find("Canvas");
            Transform street = canvas.Find("Garden/Content"), canopy = canvas.Find("Garden/Canopy");
            float width = canvas.rect.width, height = canvas.rect.height;
            RectTransform tray = screen.ProductTray.Root;
            float bottom = tray.anchoredPosition.y + (tray.gameObject.activeInHierarchy ? TrayView.Height : 0f), top = OnCanvas(canvas, (RectTransform)canvas.Find("Hud")).yMin;
            var objects = new List<KeyValuePair<string, Rect>>();
            foreach (Transform layer in new[] { street, canopy })
                foreach (Image image in layer.GetComponentsInChildren<Image>(false))
                {
                    if (image.sprite == null || image.sprite == runner.Catalog.Glow || image.color.a < 0.3f) continue;
                    if (System.Array.IndexOf(FlatOrLight, image.name) >= 0) continue;
                    Transform up = image.transform.parent;
                    bool flat = false;
                    for (; up != null && up != layer; up = up.parent) if (up.name.StartsWith("Segment Mist") || up.name.StartsWith("Ring ") || up.name.StartsWith("Bloom")) flat = true;
                    if (flat) continue;
                    Rect at = OnCanvas(canvas, image.rectTransform);
                    if (at.width > width * 0.9f) continue;
                    objects.Add(new KeyValuePair<string, Rect>(layer == canopy ? "Canopy " + image.name : image.name, at));
                }
            var spans = new List<Vector2>();
            foreach (KeyValuePair<string, Rect> o in objects)
            {
                if (Forest(o.Key) || o.Key.StartsWith("Canopy ")) continue;
                Rect r = o.Value;
                if (r.xMax <= 0f || r.xMin >= width || r.yMax <= bottom || r.yMin >= top) continue;
                spans.Add(new Vector2(Mathf.Max(bottom, r.yMin), Mathf.Min(top, r.yMax)));
            }
            spans.Sort((a, b) => a.x.CompareTo(b.x));
            float reach = bottom, gap = 0f, gapFrom = bottom;
            foreach (Vector2 span in spans)
            {
                if (span.x - reach > gap) { gap = span.x - reach; gapFrom = reach; }
                reach = Mathf.Max(reach, span.y);
            }
            if (top - reach > gap) { gap = top - reach; gapFrom = reach; }
            var cut = new SortedDictionary<string, int>();
            foreach (KeyValuePair<string, Rect> o in objects)
            {
                Rect r = o.Value;
                bool onScreen = r.xMax > 0f && r.xMin < width && r.yMax > 0f && r.yMin < height;
                bool whole = r.xMin >= 0f && r.xMax <= width && r.yMin >= 0f && r.yMax <= height;
                if (!onScreen || whole) continue;
                string kind = (Forest(o.Key) || o.Key.StartsWith("Canopy ") ? "forest: " : "object: ") + o.Key;
                cut[kind] = cut.TryGetValue(kind, out int n) ? n + 1 : 1;
            }
            float padMin = float.MaxValue, padMax = 0f;
            for (int i = 0; i < runner.State.Plots && i < runner.Defs.Count; i++)
            {
                Transform floor = street.Find("Station " + runner.Defs[i].Id + "/Floor");
                if (floor == null || !floor.gameObject.activeInHierarchy) continue;
                float w = OnCanvas(canvas, (RectTransform)floor).width;
                padMin = Mathf.Min(padMin, w);
                padMax = Mathf.Max(padMax, w);
            }
            var line = new System.Text.StringBuilder();
            line.Append(frame).Append("\tplay ").Append(Mathf.RoundToInt(top - bottom)).Append(" (").Append(Mathf.RoundToInt(bottom)).Append("..").Append(Mathf.RoundToInt(top)).Append(")");
            line.Append("\tlargest empty band ").Append(Mathf.RoundToInt(gap)).Append(" from ").Append(Mathf.RoundToInt(height - gapFrom - gap)).Append(" to ").Append(Mathf.RoundToInt(height - gapFrom)).Append(" (from top)");
            line.Append("\tquarter ").Append(Mathf.RoundToInt((top - bottom) / 4f));
            line.Append("\tpads ").Append(Mathf.RoundToInt(padMin)).Append("..").Append(Mathf.RoundToInt(padMax)).Append(" ratio ").Append((padMax / Mathf.Max(1f, padMin)).ToString("0.000"));
            line.Append("\tcut");
            foreach (KeyValuePair<string, int> c in cut) line.Append(" [").Append(c.Key).Append(" x").Append(c.Value).Append("]");
            File.AppendAllText(Path.Combine(OutFolder(Folder), "169-metrics.txt"), line.ToString() + "\n");
        }

        static void RenderEarlyGarden(GameRunner runner, GardenScreen screen)
        {
            foreach (string locale in BothLocales)
                foreach (int level in EarlyGardenLevels)
                {
                    runner.Init(EarlyGarden(runner, level));
                    L10n.SetLocale(locale);
                    screen.Raining = () => false;
                    screen.RebuildUi();
                    if (screen.Shell.State == ShellState.Title) screen.Shell.StartGame();
                    if (screen.Shell.State != ShellState.Playing) screen.Shell.Resume();
                    screen.SelectStation(-1);
                    screen.SetZoom(GardenScreen.ZoomLevel.Default, false);
                    screen.LookAt(screen.OpeningSpot);
                    screen.Refresh();
                    Step(screen, 0.4f);
                    CloseFirstSessionCard(screen);
                    Step(screen, 0.2f);
                    Capture(screen, EarlyGardenFrame(level, locale));
                    MeasureEarlyGarden(screen, runner, EarlyGardenFrame(level, locale));
                }
            screen.Raining = null;
            L10n.SetLocale("vi");
            screen.RebuildUi();
            Step(screen, 0.3f);
        }
    }
}
