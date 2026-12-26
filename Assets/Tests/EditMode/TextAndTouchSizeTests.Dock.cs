using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        const float DockSafeBottom = 48f, DockSafeTop = 96f;

        static readonly string[] DockNeighbours = { "TabBar", "Tray", "EdgeDown", "EdgeUp", "EdgeLeft", "EdgeRight", "Home", "Feel/Banner", "Tutorial/Plate" };

        static float ShownAlpha(Graphic g)
        {
            float alpha = g.color.a;
            foreach (CanvasGroup group in g.GetComponentsInParent<CanvasGroup>())
            {
                alpha *= group.alpha;
                if (group.ignoreParentGroups) break;
            }
            return alpha;
        }

        static Rect Union(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));

        static Rect Clip(Rect a, Rect to) => Rect.MinMaxRect(Mathf.Max(a.xMin, to.xMin), Mathf.Max(a.yMin, to.yMin), Mathf.Min(a.xMax, to.xMax), Mathf.Min(a.yMax, to.yMax));

        List<KeyValuePair<string, Rect>> Drawn(Transform under)
        {
            var parts = new List<KeyValuePair<string, Rect>>();
            foreach (Image image in under.GetComponentsInChildren<Image>(false))
            {
                if (!image.isActiveAndEnabled || image.name == "Shadow" || ShownAlpha(image) < 0.01f) continue;
                Rect r = CanvasRect(image.rectTransform);
                if (r.width > 0.5f && r.height > 0.5f) parts.Add(new KeyValuePair<string, Rect>(Path(image.transform), r));
            }
            foreach (Text text in under.GetComponentsInChildren<Text>(false))
            {
                if (string.IsNullOrEmpty(text.text) || string.IsNullOrEmpty(text.text.Trim()) || ShownAlpha(text) < 0.01f) continue;
                if (Ink(text, out Rect ink)) parts.Add(new KeyValuePair<string, Rect>(Path(text.transform) + " \"" + text.text + "\"", ink));
            }
            return parts;
        }

        void CheckDock(string where, SortedSet<string> found)
        {
            var energy = (RectTransform)Hud.Find("Energy");
            if (!energy.gameObject.activeInHierarchy)
            {
                found.Add(where + ": the tea power card is hidden in the plain garden");
                return;
            }
            Rect tap = TouchArea(energy.GetComponent<Selectable>());
            Rect both = Union(FaceRect(energy), tap);
            Rect frame = Frame.rect;
            if (tap.height + Slack < UiKit.MinTouch || tap.width + Slack < UiKit.MinTouch) found.Add(where + ": the tea power card is tapped through " + Mathf.RoundToInt(tap.width) + "x" + Mathf.RoundToInt(tap.height));
            if (both.xMin < frame.xMin - 0.5f || both.xMax > frame.xMax + 0.5f) found.Add(where + ": the tea power card leaves the screen " + Mathf.RoundToInt(both.xMin) + ".." + Mathf.RoundToInt(both.xMax));
            if (both.yMin < frame.yMin + DockSafeBottom - 0.5f) found.Add(where + ": the tea power card reaches into the bottom safe area at " + Mathf.RoundToInt(both.yMin - frame.yMin));
            if (both.yMax > frame.yMax - DockSafeTop + 0.5f) found.Add(where + ": the tea power card reaches into the top safe area");
            foreach (string name in DockNeighbours)
            {
                Transform t = Frame.Find(name);
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                foreach (KeyValuePair<string, Rect> part in Drawn(t))
                {
                    float o = Overlap(both, part.Value);
                    if (o > 0.5f) found.Add(where + ": the tea power card covers " + part.Key + " by " + Mathf.RoundToInt(o));
                }
                foreach (Component target in Tappables(t.gameObject))
                {
                    if (!target.gameObject.activeInHierarchy) continue;
                    float o = Overlap(tap, TouchArea(target));
                    if (o > 0.5f) found.Add(where + ": the tea power card's tap area takes " + Path(target.transform) + " by " + Mathf.RoundToInt(o));
                }
            }
            RectTransform guided = screen.Guide != null ? screen.Guide.Target : null;
            if (guided != null && guided.gameObject.activeInHierarchy && !guided.IsChildOf(energy))
            {
                float o = Overlap(both, CanvasRect(guided));
                if (o > 0.5f) found.Add(where + ": the tea power card covers the tutorial's target " + Path(guided) + " by " + Mathf.RoundToInt(o));
            }
            Rect view = CanvasRect((RectTransform)Frame.Find("Garden/Viewport"));
            foreach (Transform child in Frame.Find("Garden/Content"))
            {
                if (!child.name.StartsWith("Station ") || !child.gameObject.activeInHierarchy) continue;
                var parts = new List<KeyValuePair<string, Rect>>();
                if (child.name.EndsWith(" Front")) parts.AddRange(Drawn(child));
                else parts.Add(new KeyValuePair<string, Rect>(Path(child), CanvasRect((RectTransform)child)));
                foreach (KeyValuePair<string, Rect> part in parts)
                {
                    if (Overlap(part.Value, view) <= 0f) continue;
                    float o = Overlap(both, Clip(part.Value, view));
                    if (o > 0.5f) found.Add(where + ": the tea power card covers " + part.Key + " in the garden's first view by " + Mathf.RoundToInt(o));
                }
            }
        }

        void ExpectNoDock(string where, SortedSet<string> found)
        {
            Transform energy = Hud.Find("Energy");
            if (energy.gameObject.activeInHierarchy) found.Add(where + ": the docked tea power card still shows");
        }

        [TestCase("vi", false, 720f, 1600f)]
        [TestCase("en", false, 720f, 1600f)]
        [TestCase("vi", true, 720f, 1600f)]
        [TestCase("en", true, 720f, 1600f)]
        [TestCase("vi", false, 1080f, 2340f)]
        [TestCase("en", false, 1080f, 2340f)]
        [TestCase("vi", true, 1080f, 2340f)]
        [TestCase("en", true, 1080f, 2340f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", true, 1080f, 2400f)]
        public void On_A_Tall_Phone_The_Tea_Power_Card_Stands_Above_The_Tab_Bar_Clear_Of_Everything(string locale, bool large, float pixelsW, float pixelsH)
        {
            GardenScreen.SafeInsets = () => new Vector2(DockSafeBottom, DockSafeTop);
            Build(locale, large, pixelsW, pixelsH);
            string size = Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "");
            Assert.IsTrue(screen.EnergyDocked, size + ": a canvas narrower than the top row docks the card");
            var found = new SortedSet<string>();
            var hudFound = new SortedSet<string>();

            foreach (HudState state in new[] { HudState.Usual, HudState.Newcomer, HudState.Returning })
                foreach (bool tray in new[] { false, true })
                {
                    runner.State.Tray.Clear();
                    if (tray) { Tray.Add(runner.State, 0, false); Tray.Add(runner.State, 0, false); }
                    ShowHud(state);
                    string where = state + (tray ? " tray" : "") + " " + size;
                    if (tray) Assert.IsTrue(screen.ProductTray.Root.gameObject.activeSelf, where + ": the tray shows");
                    CheckDock(where, found);
                    CheckHud(where, hudFound);
                }

            screen.Feel.Moment("Quà mỗi ngày", "+1 cỏ bốn lá");
            Step(0.9f);
            Assert.IsTrue(screen.Feel.BannerVisible, "the gift banner shows");
            CheckDock("banner " + size, found);
            Step(8f);

            ShowHud(HudState.Returning);
            for (int step = 0; step < Tutorial.Steps; step++)
            {
                runner.State.TutorialStep = step;
                screen.Refresh();
                Step(0.4f);
                Assert.IsTrue(root.transform.Find("Canvas/Tutorial").gameObject.activeSelf, "the tutorial shows at step " + step);
                CheckDock("tutorial step " + step + " " + size, found);
                CheckHud("tutorial step " + step + " " + size, hudFound);
            }
            runner.State.TutorialStep = Tutorial.Steps;
            screen.Refresh();
            Step(0.4f);

            for (int tab = 0; tab < 4; tab++)
            {
                screen.OpenSheet(tab);
                Step(0.6f);
                ExpectNoDock("sheet " + tab + " " + size, found);
                screen.CloseSheet();
                Step(0.6f);
            }
            screen.SelectStation(0);
            Step(0.6f);
            ExpectNoDock("station card " + size, found);
            screen.SelectStation(-1);
            Step(0.6f);
            screen.EnterLayoutMode();
            Step(0.6f);
            ExpectNoDock("arrange " + size, found);
            screen.ExitLayoutMode();
            Step(0.6f);
            CheckDock("after arrange " + size, found);

            found.UnionWith(hudFound);
            Assert.IsEmpty(found, found.Count + " docked tea power card faults:\n" + string.Join("\n", found));
        }

        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1200f, 1920f)]
        [TestCase("vi", false, 1536f, 2048f)]
        public void At_16_By_9_And_Wider_The_Tea_Power_Card_Stays_In_The_Top_Row(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            ShowHud(HudState.Usual);
            Assert.IsFalse(screen.EnergyDocked);
            Rect energy = CanvasRect((RectTransform)Hud.Find("Energy")), purse = CanvasRect((RectTransform)Hud.Find("Purse"));
            Assert.AreEqual(purse.center.y, energy.center.y, 1f, "the card shares the purse's row at the top");
            screen.OpenSheet(0);
            Step(0.6f);
            Assert.IsTrue(Hud.Find("Energy").gameObject.activeInHierarchy, "the top-row card stays while a sheet is open");
        }
    }
}
