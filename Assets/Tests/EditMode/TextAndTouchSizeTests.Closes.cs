using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        static bool IsClose(Component tappable)
        {
            if (tappable.name == "Close" || tappable.name == "X") return true;
            foreach (Text text in tappable.GetComponentsInChildren<Text>(true))
                if (text.text == "×" && text.GetComponentInParent<Selectable>(true) is Selectable owner && owner.transform == tappable.transform) return true;
            return false;
        }

        Transform LayerOf(Transform t)
        {
            Transform canvas = Frame;
            while (t.parent != null && t.parent != canvas) t = t.parent;
            return t;
        }

        bool Catcher(Rect area) => area.width * area.height >= 0.6f * canvasSize.x * canvasSize.y;

        List<Component> LiveTappables()
        {
            var live = new List<Component>();
            foreach (Component tappable in Tappables(root))
            {
                if (!tappable.gameObject.activeInHierarchy || CanvasScale(tappable.transform) < 0.05f) continue;
                Rect area = TouchArea(tappable);
                if (area.width <= 0f || area.height <= 0f || Catcher(area)) continue;
                live.Add(tappable);
            }
            return live;
        }

        static bool Related(Component a, Component b) => a.transform.IsChildOf(b.transform) || b.transform.IsChildOf(a.transform);

        string TapLine(Vector2 at) => Mathf.RoundToInt(at.x) + "," + Mathf.RoundToInt(at.y);

        void CloseClashes(string where, SortedSet<string> found, ref int closes)
        {
            List<Component> live = LiveTappables();
            var layers = new Dictionary<Component, Transform>();
            foreach (Component tappable in live) layers[tappable] = LayerOf(tappable.transform);
            var headers = new HashSet<Transform>();
            foreach (Component close in live)
            {
                if (!IsClose(close)) continue;
                closes++;
                Transform layer = layers[close];
                Rect area = TouchArea(close);
                var header = new List<Component> { close };
                foreach (Component other in live)
                {
                    if (other == close || layers[other] != layer || Related(close, other)) continue;
                    Rect theirs = TouchArea(other);
                    float shared = Overlap(area, theirs);
                    if (shared > 0.5f) found.Add(where + ": " + Path(close.transform) + " and " + Path(other.transform) + " share " + Mathf.RoundToInt(shared) + " of touch area");
                    if (theirs.yMax >= area.yMin - UiKit.MinTouch && theirs.yMin <= area.yMax) header.Add(other);
                }
                if (headers.Add(close.transform.parent))
                    for (int i = 1; i < header.Count; i++)
                        for (int j = i + 1; j < header.Count; j++)
                        {
                            if (Related(header[i], header[j])) continue;
                            float shared = Overlap(TouchArea(header[i]), TouchArea(header[j]));
                            if (shared > 0.5f) found.Add(where + ": in the header of " + Path(close.transform.parent) + " " + Path(header[i].transform) + " and " + Path(header[j].transform) + " share " + Mathf.RoundToInt(shared));
                        }
                foreach (Vector2 at in Probes(CanvasRect((RectTransform)close.transform), 4f))
                {
                    GameObject top = GardenTop(at, Frame);
                    if (top == close.gameObject || top == null || LayerOf(top.transform) != layer) continue;
                    found.Add(where + ": a tap at " + TapLine(at) + " on " + Path(close.transform) + " goes to " + Path(top.transform));
                }
            }
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", false, 1536f, 2048f)]
        [TestCase("vi", true, 1536f, 2048f)]
        public void A_Tap_Anywhere_On_The_Rabbit_Sheet_s_Close_Button_Closes_It_And_Rename_Still_Opens(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            GameState s = runner.State;
            Assert.Greater(s.Rabbits.Count, 0, "the garden has a rabbit to show");
            screen.Detail.Open(runner.Defs, s, s.Rabbits[0].Id);
            Step(0.6f);
            Assert.IsTrue(screen.Detail.IsOpen, "the rabbit sheet opens");
            Button close = null, rename = null;
            foreach (Button b in screen.Detail.Sheet.Root.GetComponentsInChildren<Button>(false))
            {
                if (b.name == "Close") close = b;
                if (b.name == "Rename") rename = b;
            }
            Assert.IsNotNull(close, "the sheet has a close button");
            Assert.IsNotNull(rename, "the sheet has a rename button");
            Rect closeArea = TouchArea(close), renameArea = TouchArea(rename);
            Assert.GreaterOrEqual(Mathf.Min(closeArea.width, closeArea.height) + Slack, UiKit.MinTouch, "close keeps the touch size");
            Assert.GreaterOrEqual(Mathf.Min(renameArea.width, renameArea.height) + Slack, UiKit.MinTouch, "rename keeps the touch size");
            Assert.AreEqual(0f, Overlap(closeArea, renameArea), 0.01f, "rename's touch area " + renameArea + " stays off close's " + closeArea);
            Assert.GreaterOrEqual(closeArea.xMin - renameArea.xMax + Slack, UiKit.TouchGap, "the two touch areas keep the touch gap apart");
            Rect face = CanvasRect((RectTransform)rename.transform);
            Rect art = CanvasRect((RectTransform)rename.transform.parent.Find("Portrait/Tile/Art"));
            Rect tile = CanvasRect((RectTransform)rename.transform.parent.Find("Portrait/Tile"));
            Assert.IsTrue(tile.Contains(face.min) && tile.Contains(face.max), "the pencil " + face + " sits on the portrait " + tile);
            Assert.LessOrEqual(face.yMax, art.center.y + Slack, "the pencil " + face + " stays in the portrait's lower half, clear of the rabbit's head, ears and hat " + art);
            Assert.LessOrEqual(face.xMax, art.center.x - art.width * 0.25f + Slack, "and left of the rabbit's body " + art);
            var wrong = new List<string>();
            Transform canvas = Frame;
            foreach (Vector2 at in Probes(closeArea, 2f))
            {
                GameObject top = GardenTop(at, canvas);
                if (top != close.gameObject) wrong.Add("a tap at " + TapLine(at) + " in close's touch area goes to " + (top == null ? "nothing" : Path(top.transform)));
            }
            foreach (Vector2 at in Probes(renameArea, 2f))
            {
                GameObject top = GardenTop(at, canvas);
                if (top != rename.gameObject) wrong.Add("a tap at " + TapLine(at) + " in rename's touch area goes to " + (top == null ? "nothing" : Path(top.transform)));
            }
            Assert.IsEmpty(wrong, string.Join("\n", wrong));
            Vector2 edge = new Vector2(closeArea.xMin + 2f, closeArea.center.y);
            GameObject hit = GardenTop(edge, canvas);
            ExecuteEvents.Execute(hit, new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler);
            Step(0.6f);
            Assert.IsFalse(screen.Detail.IsOpen, "a tap on the close button's left edge closes the sheet");
            Assert.IsFalse(screen.Rename.IsOpen, "and does not open rename");
        }

        [Timeout(600000)]
        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1536f, 2048f)]
        public void No_Close_Button_Shares_Its_Touch_Area_And_Header_Taps_Keep_Apart(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var found = new SortedSet<string>();
            int closes = 0;
            States(where => CloseClashes(where, found, ref closes));
            Assert.Greater(closes, 20, "the sweep reaches the close buttons of the sheets and cards");
            Assert.IsEmpty(found, found.Count + " close buttons or header taps overlap at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", found));
        }
    }
}
