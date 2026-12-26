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
        static readonly string[] HudChildren = { "Level", "Season", "Golden", "Purse", "Energy", "Corner", "Camera", "Zoom", "Settings", "Order", "Jars", "RecipeLeaves", "MoonPass", "Fair", "Newcomer", "WelcomeBack", "NextGoal" };
        static readonly HashSet<string> ChipArea = new HashSet<string> { "Season", "Golden", "Jars", "RecipeLeaves", "MoonPass", "Fair", "Order", "Newcomer", "WelcomeBack" };
        static readonly HashSet<string> CornerButtons = new HashSet<string> { "Camera", "Zoom", "Settings" };
        static readonly string[] GainSources = { "Purse", "Energy", "Golden", "Jars", "RecipeLeaves", "Fair" };

        static readonly Dictionary<HudState, string[]> MustShow = new Dictionary<HudState, string[]>
        {
            { HudState.Usual, new[] { "Level", "Golden", "Purse", "Energy", "Corner", "Camera", "Zoom", "Settings", "Newcomer", "NextGoal" } },
            { HudState.Newcomer, new[] { "Season", "Golden", "Jars", "RecipeLeaves", "MoonPass", "Fair", "Order", "Newcomer", "NextGoal" } },
            { HudState.Returning, new[] { "Season", "Golden", "Jars", "RecipeLeaves", "MoonPass", "Fair", "Order", "WelcomeBack", "NextGoal" } },
        };

        enum HudState { Usual, Newcomer, Returning }

        RectTransform Hud => (RectTransform)root.transform.Find("Canvas/Hud");

        static long FairWeekendDay()
        {
            FairRun run = Fairs.RunOn(GiftCodes.Day(2027, 5, Fairs.StartDay)).Value;
            for (long day = run.Start; day <= run.End; day++)
                if (Fairs.Weekend(day)) return day;
            Assert.Fail("the May fair has a weekend day");
            return 0;
        }

        void ApplyHud(HudState state)
        {
            GameState s = runner.State;
            long today = runner.TodayNumber;
            s.FirstDaySeen = today - 6;
            s.Order = null;
            if (state == HudState.Usual)
            {
                s.Newcomer.Closed = false;
                return;
            }
            s.GoldenCarrots = 1234;
            s.GardenXp = Garden.XpForLevel(12);
            s.MoonJars = 12;
            s.RecipeLeaves = 34;
            s.MoonPassFromDay = today - 1;
            s.MoonPassUntilDay = today + 29;
            Fairs.Roll(runner.Defs, s, Modifiers.None, today);
            s.Fair.Coins = 1265;
            s.Order = new Order { Id = 1, Guest = RabbitKinds.All[0].Id, Left = 40, RewardSeconds = Orders.RewardSeconds };
            s.Order.Lines.Add(new OrderLine { Station = 0, Count = 3 });
            if (state == HudState.Newcomer)
            {
                s.Season = 2;
                s.Newcomer.Closed = false;
                return;
            }
            s.Season = 12;
            s.Newcomer.Closed = true;
            s.WelcomeBack.StartDay = today;
            s.WelcomeBack.AwayDays = 15;
            s.WelcomeBack.CardSeen = true;
        }

        void ShowHud(HudState state)
        {
            long day = state == HudState.Usual ? GiftCodes.Day(2027, 5, 1) : FairWeekendDay();
            runner.DayClock = () => day;
            ApplyHud(state);
            screen.Refresh();
            Step(0.2f);
            ApplyHud(state);
            screen.Refresh();
            Step(0.1f);
        }

        List<RectTransform> HudFaces()
        {
            var faces = new List<RectTransform>();
            foreach (Transform child in Hud)
                if (child.gameObject.activeInHierarchy && child.GetComponentInChildren<Graphic>(false) != null && ((RectTransform)child).rect.width < Hud.rect.width * 0.9f) faces.Add((RectTransform)child);
            return faces;
        }

        static bool Shows(Image image) => image.isActiveAndEnabled && image.color.a >= 0.01f && image.name != "Shadow";

        Rect FaceRect(RectTransform top)
        {
            Rect box = CanvasRect(top);
            foreach (Image image in top.GetComponentsInChildren<Image>(false))
            {
                if (!Shows(image) || image.transform == top) continue;
                Rect part = CanvasRect(image.rectTransform);
                box = Rect.MinMaxRect(Mathf.Min(box.xMin, part.xMin), Mathf.Min(box.yMin, part.yMin), Mathf.Max(box.xMax, part.xMax), Mathf.Max(box.yMax, part.yMax));
            }
            return box;
        }

        static RectTransform PlateOf(Text text, RectTransform top)
        {
            for (Transform t = text.transform.parent; t != null; t = t.parent)
            {
                if (t.GetComponent<Image>() is Image image && Shows(image)) return (RectTransform)t;
                if (t == top) break;
            }
            return top;
        }

        static RectTransform TopOf(Transform t, RectTransform hud)
        {
            while (t.parent != null && t.parent != hud) t = t.parent;
            return t.parent == hud ? (RectTransform)t : null;
        }

        bool CornerPair(RectTransform a, RectTransform b)
        {
            RectTransform corner = a.name == "Corner" ? a : b.name == "Corner" ? b : null;
            RectTransform other = corner == a ? b : a;
            return corner != null && CornerButtons.Contains(other.name) && CanvasRect(corner).Contains(CanvasRect(other).center);
        }

        void CheckHud(string where, SortedSet<string> found)
        {
            List<RectTransform> faces = HudFaces();
            Rect screenRect = Frame.rect;
            foreach (RectTransform face in faces)
            {
                Rect r = FaceRect(face);
                if (r.xMin < screenRect.xMin - 0.5f || r.xMax > screenRect.xMax + 0.5f) found.Add(where + ": " + face.name + " leaves the screen " + Mathf.RoundToInt(r.xMin) + ".." + Mathf.RoundToInt(r.xMax));
            }
            for (int i = 0; i < faces.Count; i++)
                for (int j = i + 1; j < faces.Count; j++)
                {
                    if (CornerPair(faces[i], faces[j])) continue;
                    float o = Overlap(FaceRect(faces[i]), FaceRect(faces[j]));
                    if (o > 0.5f) found.Add(where + ": faces " + faces[i].name + " & " + faces[j].name + " overlap by " + Mathf.RoundToInt(o));
                }

            var targets = new List<Component>();
            foreach (Component target in Tappables(Hud.gameObject))
            {
                if (!target.gameObject.activeInHierarchy) continue;
                Rect area = TouchArea(target);
                if (area.width > 0f && area.height > 0f) targets.Add(target);
            }
            for (int i = 0; i < targets.Count; i++)
                for (int j = i + 1; j < targets.Count; j++)
                {
                    float o = Overlap(TouchArea(targets[i]), TouchArea(targets[j]));
                    if (o > 0.01f) found.Add(where + ": taps " + Path(targets[i].transform) + " & " + Path(targets[j].transform) + " overlap by " + Mathf.RoundToInt(o));
                }
            foreach (Component target in targets)
            {
                RectTransform own = TopOf(target.transform, Hud);
                foreach (RectTransform face in faces)
                {
                    if (face == own || !ChipArea.Contains(face.name)) continue;
                    float o = Overlap(TouchArea(target), FaceRect(face));
                    if (o > 0.5f) found.Add(where + ": the tap area of " + Path(target.transform) + " covers the " + face.name + " chip by " + Mathf.RoundToInt(o));
                }
            }

            foreach (Text text in Hud.GetComponentsInChildren<Text>(false))
            {
                if (string.IsNullOrEmpty(text.text) || string.IsNullOrEmpty(text.text.Trim()) || !Visible(text)) continue;
                RectTransform own = TopOf(text.transform, Hud);
                if (own == null) continue;
                string path = Path(text.transform);
                float size = DrawnSize(text) * CanvasScale(text.transform);
                if (size + Slack < UiKit.TextFloor) found.Add(where + ": " + path + " reads at " + size.ToString("0.#") + " under the floor");
                if (LosesLines(text)) found.Add(where + ": " + path + " loses lines \"" + text.text + "\"");
                if (ChipArea.Contains(own.name) && !text.text.Contains("\n"))
                {
                    var gen = new TextGenerator();
                    gen.Populate(text.text, text.GetGenerationSettings(text.rectTransform.rect.size));
                    if (gen.lineCount > 1) found.Add(where + ": " + path + " wraps onto " + gen.lineCount + " lines \"" + text.text + "\"");
                }
                if (!Ink(text, out Rect ink)) continue;
                RectTransform plate = PlateOf(text, own);
                Rect box = CanvasRect(plate);
                if (ink.xMin < box.xMin - 1f || ink.xMax > box.xMax + 1f || ink.yMin < box.yMin - 1f || ink.yMax > box.yMax + 1f)
                    found.Add(where + ": " + path + " \"" + text.text + "\" spills out of " + Path(plate) + " ink " + Mathf.RoundToInt(ink.xMin) + ".." + Mathf.RoundToInt(ink.xMax) + " box " + Mathf.RoundToInt(box.xMin) + ".." + Mathf.RoundToInt(box.xMax));
                foreach (RectTransform face in faces)
                {
                    if (face == own || CornerPair(face, own)) continue;
                    float o = Overlap(ink, FaceRect(face));
                    if (o > 0.5f) found.Add(where + ": " + path + " \"" + text.text + "\" lies on " + face.name + " by " + Mathf.RoundToInt(o));
                }
            }

            Rect hud = CanvasRect(Hud);
            foreach (string source in GainSources)
            {
                var chip = (RectTransform)Hud.Find(source);
                if (chip == null || !chip.gameObject.activeInHierarchy) continue;
                float lane = screen.GainLane(chip);
                float centre = CanvasRect(chip).center.x;
                Rect gain = Rect.MinMaxRect(centre - FeelLayer.GainWidth / 2f, hud.yMax + lane - FeelLayer.GainHeight / 2f - FeelLayer.GainSink * FeelLayer.GainLife, centre + FeelLayer.GainWidth / 2f, hud.yMax + lane + FeelLayer.GainHeight / 2f);
                foreach (RectTransform face in faces)
                {
                    if (face == chip) continue;
                    float o = Overlap(gain, FaceRect(face));
                    if (o > 0.5f) found.Add(where + ": a number floating under " + source + " crosses " + face.name + " by " + Mathf.RoundToInt(o));
                }
            }
        }

        [TestCase("vi", false, 720f, 1600f)]
        [TestCase("en", false, 720f, 1600f)]
        [TestCase("vi", true, 720f, 1600f)]
        [TestCase("en", true, 720f, 1600f)]
        [TestCase("vi", false, 750f, 1334f)]
        [TestCase("en", false, 750f, 1334f)]
        [TestCase("vi", true, 750f, 1334f)]
        [TestCase("en", true, 750f, 1334f)]
        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1080f, 2340f)]
        [TestCase("en", false, 1080f, 2340f)]
        [TestCase("vi", true, 1080f, 2340f)]
        [TestCase("en", true, 1080f, 2340f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", true, 1080f, 2400f)]
        [TestCase("vi", false, 540f, 1920f)]
        [TestCase("en", false, 540f, 1920f)]
        [TestCase("vi", true, 540f, 1920f)]
        [TestCase("en", true, 540f, 1920f)]
        [TestCase("vi", false, 1536f, 2048f)]
        [TestCase("en", false, 1536f, 2048f)]
        [TestCase("vi", true, 1536f, 2048f)]
        [TestCase("en", true, 1536f, 2048f)]
        public void Every_Hud_Chip_Shows_Together_Clear_Of_The_Others(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var names = new List<string>();
            foreach (Transform child in Hud) names.Add(child.name);
            CollectionAssert.AreEquivalent(HudChildren, names, "the test names every chip and button the HUD can show; a new one needs its place in the chip area and in this list");
            var shown = new HashSet<string>();
            var found = new SortedSet<string>();
            foreach (HudState state in new[] { HudState.Usual, HudState.Newcomer, HudState.Returning })
            {
                ShowHud(state);
                string where = state + " " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "");
                foreach (string name in MustShow[state])
                    Assert.IsTrue(Hud.Find(name).gameObject.activeInHierarchy, where + ": " + name + " shows in this state");
                foreach (RectTransform face in HudFaces()) shown.Add(face.name);
                if (state != HudState.Usual)
                {
                    Assert.IsTrue(Hud.Find("Fair/Double").gameObject.activeInHierarchy, where + ": the weekend ×2 shows on the fair chip");
                    StringAssert.Contains(state == HudState.Returning ? "12" : "2", Hud.Find("Season/Text").GetComponent<Text>().text);
                    StringAssert.Contains("265", Hud.Find("Fair/Text").GetComponent<Text>().text, where + ": the fair chip shows four-digit coins");
                }
                CheckHud(where, found);
            }
            Assert.IsEmpty(found, found.Count + " HUD chip faults:\n" + string.Join("\n", found));
            CollectionAssert.IsSubsetOf(HudChildren, shown, "across the states every HUD chip and button has shown");
        }

        [TestCase("vi", false, 720f, 1600f)]
        [TestCase("en", true, 720f, 1600f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("en", true, 540f, 1920f)]
        [TestCase("vi", false, 1536f, 2048f)]
        public void The_Tutorial_Plate_Keeps_Clear_Of_The_Hud_Chips(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            ShowHud(HudState.Usual);
            runner.State.TutorialStep = 0;
            screen.Refresh();
            Step(0.4f);
            Transform guide = root.transform.Find("Canvas/Tutorial");
            Assert.IsTrue(guide.gameObject.activeSelf, "the tutorial shows");
            var plate = (RectTransform)guide.Find("Plate");
            Component skip = guide.Find("Plate/Skip").GetComponent<Selectable>();
            var found = new SortedSet<string>();
            foreach (RectTransform face in HudFaces())
            {
                float o = Overlap(CanvasRect(plate), FaceRect(face));
                if (o > 0.5f) found.Add("the tutorial plate covers " + face.name + " by " + Mathf.RoundToInt(o));
            }
            foreach (Component target in Tappables(Hud.gameObject))
            {
                if (!target.gameObject.activeInHierarchy) continue;
                float o = Overlap(TouchArea(skip), TouchArea(target));
                if (o > 0.5f) found.Add("the tutorial's Skip shares its tap area with " + Path(target.transform) + " by " + Mathf.RoundToInt(o));
            }
            Assert.IsEmpty(found, found.Count + " tutorial faults at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + ":\n" + string.Join("\n", found));
        }

        GameObject GardenTop(Vector2 at, Transform garden)
        {
            Graphic best = null;
            foreach (Graphic g in garden.GetComponentsInChildren<Graphic>())
            {
                if (!g.raycastTarget || !g.isActiveAndEnabled) continue;
                bool blocks = true;
                foreach (CanvasGroup group in g.GetComponentsInParent<CanvasGroup>())
                {
                    if (!group.blocksRaycasts) blocks = false;
                    if (group.ignoreParentGroups) break;
                }
                if (!blocks || !CanvasRect(g.rectTransform).Contains(at)) continue;
                bool masked = false;
                foreach (RectMask2D mask in g.GetComponentsInParent<RectMask2D>())
                    if (!CanvasRect((RectTransform)mask.transform).Contains(at)) masked = true;
                if (!masked) best = g;
            }
            return best == null ? null : ExecuteEvents.GetEventHandler<IPointerClickHandler>(best.gameObject) ?? best.gameObject;
        }

        static IEnumerable<Vector2> Probes(Rect r, float inset)
        {
            yield return r.center;
            yield return new Vector2(r.center.x, r.yMax - inset);
            yield return new Vector2(r.center.x, r.yMin + inset);
            yield return new Vector2(r.xMin + inset, r.center.y);
            yield return new Vector2(r.xMax - inset, r.center.y);
            yield return new Vector2(r.xMin + inset, r.yMax - inset);
            yield return new Vector2(r.xMax - inset, r.yMax - inset);
            yield return new Vector2(r.xMin + inset, r.yMin + inset);
            yield return new Vector2(r.xMax - inset, r.yMin + inset);
        }

        static Rect Grow(Rect r, float by) => Rect.MinMaxRect(r.xMin - by, r.yMin - by, r.xMax + by, r.yMax + by);

        [TestCase("vi", false, 720f, 1600f)]
        [TestCase("en", false, 720f, 1600f)]
        [TestCase("vi", true, 720f, 1600f)]
        [TestCase("en", true, 720f, 1600f)]
        [TestCase("vi", false, 750f, 1334f)]
        [TestCase("en", false, 750f, 1334f)]
        [TestCase("vi", true, 750f, 1334f)]
        [TestCase("en", true, 750f, 1334f)]
        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1080f, 2340f)]
        [TestCase("en", false, 1080f, 2340f)]
        [TestCase("vi", true, 1080f, 2340f)]
        [TestCase("en", true, 1080f, 2340f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", true, 1080f, 2400f)]
        [TestCase("vi", false, 540f, 1920f)]
        [TestCase("en", false, 540f, 1920f)]
        [TestCase("vi", true, 540f, 1920f)]
        [TestCase("en", true, 540f, 1920f)]
        [TestCase("vi", false, 1536f, 2048f)]
        [TestCase("en", false, 1536f, 2048f)]
        [TestCase("vi", true, 1536f, 2048f)]
        [TestCase("en", true, 1536f, 2048f)]
        public void A_Tap_Anywhere_On_A_Pad_Sign_Or_Its_Plus_Opens_The_Rabbit_Picker(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            GameState s = runner.State;
            s.Rabbits.Clear();
            s.GardenXp = Garden.XpForLevel(12);
            s.Plots = s.Levels.Length;
            for (int i = 0; i < s.Levels.Length; i++) s.Levels[i] = 1;
            screen.Refresh();
            Step(0.4f);
            Transform garden = root.transform.Find("Canvas/Garden");
            Transform content = garden.Find("Content");
            Rect view = CanvasRect((RectTransform)garden);
            var pads = new List<RectTransform>();
            var plates = new List<RectTransform>();
            var plays = new List<RectTransform>();
            foreach (Transform child in content)
            {
                if (!child.name.EndsWith(" Front") || !child.gameObject.activeInHierarchy) continue;
                Transform tag = child.Find("Pad/Tag");
                if (tag != null && tag.gameObject.activeInHierarchy) pads.Add((RectTransform)tag.parent);
                Transform plate = child.Find("Level");
                if (plate != null && plate.gameObject.activeInHierarchy) plates.Add((RectTransform)plate);
            }
            foreach (RectTransform rt in content.GetComponentsInChildren<RectTransform>(false))
                if (rt.name == "Chip" && rt.GetComponent<CanvasGroup>() != null) plays.Add(rt);
            Assert.Greater(pads.Count, 1, "several open pads show their sign");
            Assert.Greater(plays.Count, 0, "the mini-game plays badges are in the garden");
            var hudFaces = new List<Rect>();
            foreach (RectTransform face in HudFaces()) hudFaces.Add(FaceRect(face));
            var found = new SortedSet<string>();
            int probed = 0;
            bool clicked = false;
            foreach (RectTransform pad in pads)
            {
                var tag = (RectTransform)pad.Find("Tag");
                var plus = (RectTransform)tag.Find("Plus");
                string station = pad.parent.name;
                Rect tagRect = CanvasRect(tag), plusRect = CanvasRect(plus);
                if (Overlap(tagRect, plusRect) < 8f) found.Add(station + ": the plus floats off its sign, overlapping it by " + Overlap(tagRect, plusRect).ToString("0.#"));
                foreach (RectTransform part in new[] { tag, plus })
                    foreach (Vector2 at in Probes(CanvasRect(part), 4f))
                    {
                        if (!view.Contains(at)) continue;
                        bool underHud = false;
                        foreach (Rect face in hudFaces) if (face.Contains(at)) underHud = true;
                        if (underHud) continue;
                        GameObject top = GardenTop(at, garden);
                        probed++;
                        if (top != pad.gameObject)
                        {
                            found.Add(station + ": a tap on its " + part.name + " at " + Mathf.RoundToInt(at.x) + "," + Mathf.RoundToInt(at.y) + " goes to " + (top == null ? "nothing" : Path(top.transform)));
                            continue;
                        }
                        if (clicked) continue;
                        ExecuteEvents.Execute(top, new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler);
                        Step(0.2f);
                        Assert.IsTrue(screen.Workers.IsOpen, station + ": a tap on the " + part.name + " opens the rabbit picker");
                        screen.Workers.Close();
                        Step(0.8f);
                        clicked = true;
                    }
                foreach (RectTransform part in new[] { tag, plus })
                {
                    Rect area = CanvasRect(part);
                    foreach (RectTransform chip in plays)
                        if (Overlap(Grow(area, 2f), CanvasRect(chip)) > 0f) found.Add(station + ": its " + part.name + " touches the plays badge " + Path(chip));
                    foreach (RectTransform plate in plates)
                        if (!plate.IsChildOf(pad.parent) && Overlap(area, CanvasRect(plate)) > 0.5f) found.Add(station + ": its " + part.name + " covers " + Path(plate));
                    foreach (RectTransform other in pads)
                    {
                        if (other == pad) continue;
                        if (Overlap(area, TouchArea(other.GetComponent<Button>())) > 0.5f) found.Add(station + ": its " + part.name + " reaches into the pad of " + other.parent.name);
                    }
                }
            }
            Assert.Greater(probed, 8, "the probe tapped several points on the signs in view");
            Assert.IsTrue(clicked || found.Count > 0, "one probe tap went through to the picker");
            Assert.IsEmpty(found, found.Count + " pad sign faults at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", found));
        }
    }
}
