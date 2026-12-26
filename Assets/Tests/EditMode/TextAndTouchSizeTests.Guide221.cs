using System.Collections.Generic;
using System.IO;
using DG.Tweening;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        const float OneFrame = 1f / 30f;

        const string LightPicture = "Assets/VuonTra/Art/Ui/huong-dan_den-roi.png";

        static readonly Rect PhoneScreen = Rect.MinMaxRect(-540f, -960f, 540f, 960f);

        Transform Guide => root.transform.Find("Canvas/Tutorial");

        static float LightAlpha(Texture2D picture, Rect uv, Rect canvas, Vector2 at)
        {
            float u = uv.x + (at.x - canvas.xMin) / canvas.width * uv.width, v = uv.y + (at.y - canvas.yMin) / canvas.height * uv.height;
            return picture.GetPixelBilinear(Mathf.Clamp01(u), Mathf.Clamp01(v)).a;
        }

        Rect Bounds(RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector2 low = Frame.InverseTransformPoint(corners[0]), high = low;
            foreach (Vector3 corner in corners)
            {
                Vector2 at = Frame.InverseTransformPoint(corner);
                low = Vector2.Min(low, at);
                high = Vector2.Max(high, at);
            }
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        void CheckGuide(string where, Texture2D picture, ICollection<string> found)
        {
            RectTransform target = screen.Guide.Target;
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                found.Add(where + ": the guidance points at nothing");
                return;
            }
            Rect canvas = CanvasRect(Frame), aimed = CanvasRect(target);
            if (!canvas.Contains(aimed.center)) found.Add(where + ": " + target.name + " is off the screen at " + aimed.center);

            Rect uv = Guide.Find("Light").GetComponent<RawImage>().uvRect;
            Vector2 hole = TutorialView.HoleFor(aimed.size);
            if (LightAlpha(picture, uv, canvas, aimed.center) > 0.01f) found.Add(where + ": the middle of " + target.name + " is dimmed");
            foreach (Vector2 way in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down })
            {
                Vector2 rim = aimed.center + Vector2.Scale(way, hole / 2f), past = aimed.center + Vector2.Scale(way, hole * 0.61f);
                if (canvas.Contains(rim) && Mathf.Abs(LightAlpha(picture, uv, canvas, rim) - 0.5f) > 0.05f) found.Add(where + ": the light's rim is not at the hole's edge, " + way);
                if (canvas.Contains(past) && LightAlpha(picture, uv, canvas, past) < 0.99f) found.Add(where + ": the light spills past its rim, " + way);
            }

            Rect ring = CanvasRect((RectTransform)Guide.Find("Ring"));
            if (Vector2.Distance(ring.center, aimed.center) > 1f || Vector2.Distance(ring.size * TutorialView.RingShare, hole) > 1f) found.Add(where + ": the ring is not on the light's rim");
            Rect hand = Bounds((RectTransform)Guide.Find("Hand/Art"));
            if (hand.xMin < canvas.xMin - 1f || hand.xMax > canvas.xMax + 1f || hand.yMin < canvas.yMin - 1f || hand.yMax > canvas.yMax + 1f) found.Add(where + ": the hand leaves the screen, " + hand);

            string[] order = { "Light", "Ring", "Hand", "Plate" };
            for (int i = 1; i < order.Length; i++)
                if (Guide.Find(order[i - 1]).GetSiblingIndex() > Guide.Find(order[i]).GetSiblingIndex()) found.Add(where + ": " + order[i - 1] + " is drawn over " + order[i]);

            var skip = Guide.Find("Plate/Skip").GetComponent<Selectable>();
            Rect tap = TouchArea(skip);
            if (tap.width < UiKit.MinTouch - 0.5f || tap.height < UiKit.MinTouch - 0.5f) found.Add(where + ": Skip takes taps on only " + tap.size);
            foreach (Graphic graphic in Guide.GetComponentsInChildren<Graphic>(true))
                if (graphic.raycastTarget && !graphic.transform.IsChildOf(skip.transform)) found.Add(where + ": " + Path(graphic.transform) + " takes taps meant for the garden");
        }

        GameState Learner(int step)
        {
            GameState s = GameState.NewGame(runner.Catalog.BuildDefs());
            Rabbits.GiftFirst(s, "Bông");
            s.Coins = new BigNum(1000);
            if (step > Tutorial.TapRabbit) s.TotalTaps = 1;
            if (step > Tutorial.RaiseTeapot) s.Levels[0] = 2;
            if (step > Tutorial.OpenSecond) s.Levels[1] = 1;
            if (step > Tutorial.CollectQuest) s.Claimed.Add("mo-2");
            if (step > Tutorial.CallRabbit) Rabbits.Arrive(s, 0, "Mây", 0d);
            s.FreshKinds.Clear();
            s.FirstDaySeen = runner.TodayNumber;
            s.GiftDay = runner.TodayNumber;
            s.GiftStreak = 1;
            s.IntrosSeen.UnionWith(Intros.All);
            s.IntrosTried.UnionWith(Intros.All);
            Tutorial.Advance(s);
            Assert.AreEqual(step, s.TutorialStep, "a player who has done " + step + " steps is on the next one");
            return s;
        }

        void GuideStep(int step, int sheet, int station, string control, string size, Texture2D picture, ICollection<string> found)
        {
            screen.CloseSheet();
            screen.SelectStation(-1);
            runner.Init(Learner(step));
            screen.Refresh();
            screen.LookAt(screen.StationSpot(step == Tutorial.PlaceRabbit ? 1 : 0));
            if (sheet >= 0) screen.OpenSheet(sheet);
            if (station >= 0) screen.SelectStation(station);
            screen.Refresh();
            Step(1.2f);
            Step(OneFrame);
            string where = "step " + step + " " + control + size;
            if (runner.State.TutorialStep != step) found.Add(where + ": the tutorial moved on to step " + runner.State.TutorialStep);
            if (Guide.Find("Plate/Text").GetComponent<Text>().text != L10n.T("tut." + step)) found.Add(where + ": the plate tells another step");
            RectTransform target = screen.Guide.Target;
            string aimed = target == null ? "nothing" : Path(target);
            if (aimed != "Canvas/" + control) found.Add(where + ": the light points at " + aimed);
            CheckGuide(where, picture, found);
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 2400f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("vi", false, 1536f, 2048f)]
        public void The_Guide_Lights_The_Right_Control_At_Every_Step_And_Blocks_No_Tap(string locale, bool large, float pixelsW, float pixelsH)
        {
            var picture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            try
            {
                Assert.IsTrue(picture.LoadImage(File.ReadAllBytes(LightPicture)), LightPicture);
                Build(locale, large, pixelsW, pixelsH);
                var found = new SortedSet<string>();
                string size = " " + locale + " " + pixelsW + "x" + pixelsH;
                GuideStep(Tutorial.TapRabbit, -1, -1, "Garden/Content/Station am-tra", size, picture, found);
                GuideStep(Tutorial.RaiseTeapot, -1, -1, "Garden/Content/Station am-tra", size, picture, found);
                GuideStep(Tutorial.RaiseTeapot, -1, 0, "Card/Buy", size, picture, found);
                GuideStep(Tutorial.OpenSecond, -1, -1, "TabBar/Open Trạm/Icon", size, picture, found);
                GuideStep(Tutorial.OpenSecond, 0, -1, "Sheet/Panel/Scroll/Content/Row gio-la/Buy", size, picture, found);
                GuideStep(Tutorial.CollectQuest, -1, -1, "TabBar/Open Nhiệm vụ/Icon", size, picture, found);
                GuideStep(Tutorial.CollectQuest, 2, -1, "Sheet/Panel/Quests/Content/Quest mo-2/Claim", size, picture, found);
                GuideStep(Tutorial.CallRabbit, -1, -1, "TabBar/Open Thỏ/Icon", size, picture, found);
                GuideStep(Tutorial.CallRabbit, 3, -1, "Sheet/Panel/Rabbits/Content/Summon/Button", size, picture, found);
                GuideStep(Tutorial.PlaceRabbit, -1, -1, "Garden/Content/Station gio-la Front/Pad", size, picture, found);
                Assert.IsEmpty(found, found.Count + " guidance faults:\n" + string.Join("\n", found));
            }
            finally
            {
                Object.DestroyImmediate(picture);
            }
        }

        [Test]
        public void The_Guide_Hole_Is_The_Target_Plus_Forty_And_Never_Flatter_Than_Its_Limit()
        {
            Assert.AreEqual(new Vector2(340f, 300f), TutorialView.HoleFor(new Vector2(300f, 260f)));
            Assert.AreEqual(new Vector2(124f, 124f), TutorialView.HoleFor(new Vector2(84f, 84f)));
            foreach (Vector2 target in new[] { new Vector2(480f, 96f), new Vector2(90f, 700f) })
            {
                Vector2 hole = TutorialView.HoleFor(target);
                Assert.AreEqual(TutorialView.MostOval, Mathf.Max(hole.x, hole.y) / Mathf.Min(hole.x, hole.y), 1e-3f, target.ToString());
                Assert.AreEqual(Mathf.Max(target.x, target.y) + TutorialView.HoleMargin, Mathf.Max(hole.x, hole.y), 1e-3f, target.ToString());
            }
        }

        [Test]
        public void The_Guide_Hand_Turns_To_Stay_On_The_Screen()
        {
            var hole = new Vector2(124f, 124f);
            Assert.AreEqual(new Vector2(1f, 1f), TutorialView.HandFor(PhoneScreen, Vector2.zero, hole).Facing, "room everywhere: below and to the right");
            Assert.AreEqual(new Vector2(1f, -1f), TutorialView.HandFor(PhoneScreen, new Vector2(0f, -860f), hole).Facing, "over the tab bar: from above");
            Assert.AreEqual(new Vector2(-1f, 1f), TutorialView.HandFor(PhoneScreen, new Vector2(480f, 0f), hole).Facing, "at the right edge: from the left");
            Assert.AreEqual(new Vector2(-1f, -1f), TutorialView.HandFor(PhoneScreen, new Vector2(480f, -900f), hole).Facing, "in the corner: both");
            Vector2 tip = TutorialView.HandFor(PhoneScreen, new Vector2(-600f, 0f), hole).Tip;
            Assert.GreaterOrEqual(tip.x, PhoneScreen.xMin + 60f, "a target past the left edge keeps the whole hand in view");
        }

        [Test]
        public void The_Guide_Ring_Breathes_And_Rests_Under_Reduced_Motion()
        {
            Build("vi", false, 1080f, 1920f);
            runner.State.TutorialStep = Tutorial.TapRabbit;
            screen.Refresh();
            Step(0.2f);
            var ring = (RectTransform)Guide.Find("Ring");
            var hand = (RectTransform)Guide.Find("Hand/Art");
            Assert.IsFalse(DOTween.IsTweening(ring), "reduced motion: the ring rests");
            Assert.IsFalse(DOTween.IsTweening(hand), "reduced motion: the hand rests");

            Motion.SetReduced(false);
            Step(0.2f);
            Assert.IsTrue(DOTween.IsTweening(ring), "the ring breathes");
            Assert.IsTrue(DOTween.IsTweening(hand), "the hand nudges");
            DOTween.TweensByTarget(ring)[0].Goto(TutorialView.HalfBreath);
            Assert.AreEqual(TutorialView.RingSwell, ring.localScale.x, 1e-3f, "at the top of a breath");

            Motion.SetReduced(true);
            Step(0.2f);
            Assert.IsFalse(DOTween.IsTweening(ring), "turned off while the guidance shows");
            Assert.AreEqual(Vector3.one, ring.localScale);
            Assert.AreEqual(Vector2.zero, hand.anchoredPosition);
        }
    }
}
