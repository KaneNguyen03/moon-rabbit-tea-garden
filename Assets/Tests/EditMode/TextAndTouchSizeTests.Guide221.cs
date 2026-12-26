using System.Collections.Generic;
using System.IO;
using DG.Tweening;
using NUnit.Framework;
using UnityEditor;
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

        const float Lit = 0.25f, InsideRing = 0.45f, ButtonCorner = 24f;

        static float LightAlpha(Texture2D picture, GuideLight light, Vector2 at)
        {
            Vector2 uv = light.Uv(at);
            return picture.GetPixelBilinear(Mathf.Clamp01(uv.x), Mathf.Clamp01(uv.y)).a;
        }

        static IEnumerable<Vector2> Outline(Rect box, float corner)
        {
            Vector2 half = box.size / 2f, round = corner < 0f ? half : Vector2.Min(half, new Vector2(corner, corner));
            for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                {
                    if (x == 0 && y == 0) continue;
                    Vector2 reach = x == 0 || y == 0 ? half : half - round * (1f - 0.7071f);
                    yield return box.center + new Vector2(x * reach.x, y * reach.y);
                }
        }

        void CheckLit(string where, Texture2D picture, string path, float corner, float most, ICollection<string> found)
        {
            Transform part = Frame.Find(path);
            if (part == null || !part.gameObject.activeInHierarchy)
            {
                found.Add(where + ": " + path + " is not on the screen");
                return;
            }
            Rect box = part.GetComponent<Text>() is Text text && Ink(text, out Rect ink) ? ink : CanvasRect((RectTransform)part);
            var light = Guide.Find("Light").GetComponent<GuideLight>();
            float darkest = 0f;
            foreach (Vector2 at in Outline(box, corner)) darkest = Mathf.Max(darkest, LightAlpha(picture, light, at));
            if (darkest > most) found.Add(where + ": the light leaves the edge of " + path + " at " + darkest.ToString("0.00") + " of the dark");
        }

        void CheckLitParts(string where, Texture2D picture, string control, ICollection<string> found)
        {
            if (control.StartsWith("TabBar/"))
            {
                CheckLit(where, picture, control + "/Icon", -1f, Lit, found);
                CheckLit(where, picture, control + "/Label", 0f, Lit, found);
                string badge = control.EndsWith("Trạm") ? "TabBar/StationsBadge" : control.EndsWith("Thỏ") ? "TabBar/RabbitsBadge" : "TabBar/Badge";
                if (Frame.Find(badge).gameObject.activeInHierarchy) CheckLit(where, picture, badge, -1f, Lit, found);
            }
            else if (control.EndsWith("/Pad"))
            {
                CheckLit(where, picture, control + "/Tag", ButtonCorner, Lit, found);
                CheckLit(where, picture, control + "/Tag/Text", 0f, Lit, found);
                CheckLit(where, picture, control + "/Tag/Plus", -1f, Lit, found);
            }
            else if (control.EndsWith("/Close")) CheckLit(where, picture, control, -1f, Lit, found);
            else if (control.StartsWith("Garden/"))
            {
                CheckLit(where, picture, control + "/Rabbit", -1f, Lit, found);
                CheckLit(where, picture, control + "/Prop", -1f, Lit, found);
                CheckLit(where, picture, control + " Front/Level/Bar", ButtonCorner, InsideRing, found);
            }
            else CheckLit(where, picture, control, ButtonCorner, Lit, found);
        }

        List<Vector2> HandPoints(Texture2D hand)
        {
            const int Steps = 40;
            var art = (RectTransform)Guide.Find("Hand/Art");
            Rect box = art.rect;
            var points = new List<Vector2>();
            for (int x = 0; x < Steps; x++)
                for (int y = 0; y < Steps; y++)
                {
                    float u = (x + 0.5f) / Steps, v = (y + 0.5f) / Steps;
                    if (hand.GetPixelBilinear(u, v).a < 0.2f) continue;
                    points.Add(Frame.InverseTransformPoint(art.TransformPoint(new Vector2(box.xMin + u * box.width, box.yMin + v * box.height))));
                }
            return points;
        }

        void CheckHand(string where, string control, Texture2D hand, ICollection<string> found)
        {
            Transform target = Frame.Find(control);
            Vector2 tip = Frame.InverseTransformPoint(Guide.Find("Hand").position);
            Rect touched = CanvasRect((RectTransform)target);
            if (!touched.Contains(tip)) found.Add(where + ": the fingertip at " + tip + " is off the target " + touched);
            List<Vector2> points = HandPoints(hand);
            if (points.Count < 50) found.Add(where + ": the hand shows only " + points.Count + " points");
            foreach (Transform under in new[] { target, Frame.Find(control + " Front") })
            {
                if (under == null) continue;
                foreach (Text text in under.GetComponentsInChildren<Text>(false))
                    if (Visible(text) && ShownAlpha(text) >= 0.01f && Ink(text, out Rect ink) && points.Exists(ink.Contains)) found.Add(where + ": the hand covers " + Path(text.transform) + " \"" + text.text + "\"");
            }
            foreach (Image image in Frame.GetComponentsInChildren<Image>(false))
            {
                if (!image.name.EndsWith("Badge") && image.name != "Plus" || !image.isActiveAndEnabled || ShownAlpha(image) < 0.01f) continue;
                Rect badge = CanvasRect(image.rectTransform);
                if (points.Exists(at => Vector2.Distance(at, badge.center) < badge.width / 2f)) found.Add(where + ": the hand covers " + Path(image.transform));
            }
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

            var light = Guide.Find("Light").GetComponent<GuideLight>();
            Rect hole = light.Hole;
            if (LightAlpha(picture, light, hole.center) > 0.01f) found.Add(where + ": the middle of the light is dimmed");
            foreach (Vector2 way in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down })
            {
                Vector2 rim = hole.center + Vector2.Scale(way, hole.size / 2f), past = hole.center + Vector2.Scale(way, hole.size * 0.61f);
                if (canvas.Contains(rim) && Mathf.Abs(LightAlpha(picture, light, rim) - 0.5f) > 0.05f) found.Add(where + ": the light's rim is not at the hole's edge, " + way);
                if (canvas.Contains(past) && LightAlpha(picture, light, past) < 0.95f) found.Add(where + ": the light spills past its rim, " + way);
            }

            var ring = Guide.Find("Ring/Art").GetComponent<Image>();
            Rect drawn = CanvasRect(ring.rectTransform);
            Vector2 unit = ring.type == Image.Type.Sliced ? Vector2.one / ring.pixelsPerUnitMultiplier : drawn.size / TutorialView.RingPicture;
            Vector2 line = drawn.size / 2f - unit * (TutorialView.RingPicture / 2f - TutorialView.RingRadius);
            Vector2 reach = line + unit * TutorialView.RingLine + new Vector2(TutorialView.Swell, TutorialView.Swell);
            if (drawn.center.x - reach.x < canvas.xMin - 0.5f || drawn.center.x + reach.x > canvas.xMax + 0.5f || drawn.center.y - reach.y < canvas.yMin - 0.5f || drawn.center.y + reach.y > canvas.yMax + 0.5f)
                found.Add(where + ": the ring leaves the screen at the top of a breath, " + drawn.center + " " + reach);
            Vector2 stray = drawn.center - hole.center, slack = hole.size / 2f - line;
            if (Mathf.Abs(stray.x) > 15f || Mathf.Abs(stray.y) > 15f || slack.x < -1f || slack.y < -1f || slack.x > 15f || slack.y > 15f) found.Add(where + ": the ring is not on the light's rim, " + stray + " " + slack);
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

        void GuideStep(int step, int sheet, int station, string control, string size, Texture2D picture, Texture2D hand, ICollection<string> found)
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
            GuideLooks(step, control, size, picture, hand, found);
        }

        void GuideLooks(int step, string control, string size, Texture2D picture, Texture2D hand, ICollection<string> found)
        {
            string where = "step " + step + " " + control + size;
            if (runner.State.TutorialStep != step) found.Add(where + ": the tutorial moved on to step " + runner.State.TutorialStep);
            if (Guide.Find("Plate/Text").GetComponent<Text>().text != L10n.T("tut." + step)) found.Add(where + ": the plate tells another step");
            RectTransform target = screen.Guide.Target;
            string aimed = target == null ? "nothing" : Path(target);
            if (aimed != "Canvas/" + control) found.Add(where + ": the light points at " + aimed);
            CheckGuide(where, picture, found);
            CheckLitParts(where, picture, control, found);
            CheckHand(where, control, hand, found);
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 2400f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("vi", false, 1536f, 2048f)]
        public void The_Guide_Lights_The_Right_Control_At_Every_Step_And_Blocks_No_Tap(string locale, bool large, float pixelsW, float pixelsH)
        {
            var picture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var hand = new Texture2D(2, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            try
            {
                Assert.IsTrue(picture.LoadImage(File.ReadAllBytes(LightPicture)), LightPicture);
                Build(locale, large, pixelsW, pixelsH);
                Assert.IsTrue(hand.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(runner.Catalog.Hand))), "the hand's picture");
                var found = new SortedSet<string>();
                string size = " " + locale + " " + pixelsW + "x" + pixelsH;
                GuideStep(Tutorial.TapRabbit, -1, -1, "Garden/Content/Station am-tra", size, picture, hand, found);
                GuideStep(Tutorial.RaiseTeapot, -1, -1, "Garden/Content/Station am-tra", size, picture, hand, found);
                GuideStep(Tutorial.RaiseTeapot, -1, 0, "Card/Buy", size, picture, hand, found);
                GuideStep(Tutorial.OpenSecond, -1, -1, "TabBar/Open Trạm", size, picture, hand, found);
                GuideStep(Tutorial.OpenSecond, 0, -1, "Sheet/Panel/Scroll/Content/Row gio-la/Buy", size, picture, hand, found);
                GuideStep(Tutorial.CollectQuest, -1, -1, "TabBar/Open Nhiệm vụ", size, picture, hand, found);
                GuideStep(Tutorial.CollectQuest, 2, -1, "Sheet/Panel/Quests/Content/Quest mo-2/Claim", size, picture, hand, found);
                GuideStep(Tutorial.CallRabbit, -1, -1, "TabBar/Open Thỏ", size, picture, hand, found);
                GuideStep(Tutorial.CallRabbit, 3, -1, "Sheet/Panel/Rabbits/Content/Summon/Button", size, picture, hand, found);
                GuideStep(Tutorial.PlaceRabbit, -1, -1, "Garden/Content/Station gio-la Front/Pad", size, picture, hand, found);
                foreach (int step in new[] { Tutorial.TapRabbit, Tutorial.PlaceRabbit })
                    GuideStep(step, 3, -1, ClearOfTheSheet(pixelsW, pixelsH) ? OpenGround[step] : "Sheet/Panel/Bar/Close", size, picture, hand, found);
                GuideCovers(size, picture, hand, found);
                Assert.IsEmpty(found, found.Count + " guidance faults:\n" + string.Join("\n", found));
            }
            finally
            {
                Object.DestroyImmediate(picture);
                Object.DestroyImmediate(hand);
            }
        }

        [Test]
        public void The_Guide_Light_Is_Round_For_Round_Targets_And_Hugs_A_Wide_Button()
        {
            foreach (TutorialView.Look round in new[] { TutorialView.Station, TutorialView.Pad, TutorialView.Tab }) Assert.AreEqual(0f, round.Corner);
            foreach (TutorialView.Look wide in new[] { TutorialView.Button, TutorialView.CardButton })
            {
                Rect hole = wide.HoleFor(new Rect(-240f, -48f, 480f, 96f));
                Assert.AreEqual(new Rect(-260f, -68f, 520f, 136f), hole);
                Assert.Greater(wide.Corner, 0f, "an oval would light the button's neighbours");
                Assert.GreaterOrEqual(hole.height / 2f, wide.Corner, "the corners fit in the button's light");
            }
            Rect tab = TutorialView.Tab.HoleFor(TutorialView.Tab.Aimed(new Rect(0f, 0f, 200f, 170f)));
            Assert.AreEqual(tab.width, tab.height, 1e-3f);
            Assert.AreEqual(new Vector2(100f, TutorialView.Tab.Seat), tab.center);
        }

        [Test]
        public void The_Guide_Ring_Stays_On_The_Screen()
        {
            Rect rim = TutorialView.RimFor(PhoneScreen, new Rect(200f, -68f, 345f, 136f), 50f);
            Assert.AreEqual(200f, rim.xMin, 1e-3f, "the side with room keeps its place");
            Assert.LessOrEqual(rim.xMax + TutorialView.Swell, PhoneScreen.xMax);
            var away = new Rect(900f, 0f, 200f, 200f);
            Assert.AreEqual(away, TutorialView.RimFor(PhoneScreen, away, 0f), "a target off the screen takes its ring along");
        }

        [Test]
        public void The_Guide_Hand_Turns_To_Stay_On_The_Screen()
        {
            Rect At(float x, float y) => new Rect(x - 189f, y - 155f, 378f, 310f);
            Assert.AreEqual(new Vector2(1f, 1f), TutorialView.HandFor(PhoneScreen, At(0f, 0f), TutorialView.Station).Facing, "room everywhere: below and to the right");
            Assert.AreEqual(new Vector2(1f, -1f), TutorialView.HandFor(PhoneScreen, At(0f, -860f), TutorialView.Station).Facing, "at the bottom: from above");
            Assert.AreEqual(new Vector2(-1f, 1f), TutorialView.HandFor(PhoneScreen, At(480f, 0f), TutorialView.Station).Facing, "at the right edge: from the left");
            Assert.AreEqual(new Vector2(-1f, -1f), TutorialView.HandFor(PhoneScreen, At(480f, -900f), TutorialView.Station).Facing, "in the corner: both");
            Vector2 tip = TutorialView.HandFor(PhoneScreen, At(-900f, 0f), TutorialView.Station).Tip;
            Assert.GreaterOrEqual(tip.x, PhoneScreen.xMin + 60f, "a target past the left edge keeps the whole hand in view");
        }

        [Test]
        public void The_Guide_Ring_Breathes_And_Rests_Under_Reduced_Motion()
        {
            Build("vi", false, 1080f, 1920f);
            runner.State.TutorialStep = Tutorial.TapRabbit;
            screen.Refresh();
            Step(0.2f);
            var ring = (RectTransform)Guide.Find("Ring/Art");
            var hand = (RectTransform)Guide.Find("Hand/Art");
            Assert.IsFalse(DOTween.IsTweening(ring), "reduced motion: the ring rests");
            Assert.IsFalse(DOTween.IsTweening(hand), "reduced motion: the hand rests");

            Motion.SetReduced(false);
            Step(0.2f);
            Assert.IsTrue(DOTween.IsTweening(ring), "the ring breathes");
            Assert.IsTrue(DOTween.IsTweening(hand), "the hand nudges");
            DOTween.TweensByTarget(ring)[0].Goto(TutorialView.HalfBreath);
            Assert.AreEqual(2f * TutorialView.Swell, ring.sizeDelta.x, 1e-3f, "at the top of a breath");

            Motion.SetReduced(true);
            Step(0.2f);
            Assert.IsFalse(DOTween.IsTweening(ring), "turned off while the guidance shows");
            Assert.AreEqual(Vector2.zero, ring.sizeDelta);
            Assert.AreEqual(Vector2.zero, hand.anchoredPosition);
        }
    }
}
