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
        const float InkDrift = 8f;

        string Box(Rect r) => "(" + Mathf.RoundToInt(r.xMin) + ".." + Mathf.RoundToInt(r.xMax) + ", " + Mathf.RoundToInt(r.yMin) + ".." + Mathf.RoundToInt(r.yMax) + ")";

        static bool Holds(Rect outer, Rect inner, float slack = 0.5f) =>
            inner.xMin >= outer.xMin - slack && inner.xMax <= outer.xMax + slack && inner.yMin >= outer.yMin - slack && inner.yMax <= outer.yMax + slack;

        int SignsCentred(List<string> wrong)
        {
            int signs = 0;
            foreach (RectTransform plate in Frame.GetComponentsInChildren<RectTransform>(false))
            {
                if (plate.name != "Level" || plate.parent == null || !plate.parent.name.EndsWith(" Front")) continue;
                Transform bar = plate.Find("Bar");
                if (bar != null && bar.gameObject.activeSelf) continue;
                Text words = plate.Find("Text")?.GetComponent<Text>();
                if (words == null || string.IsNullOrEmpty(words.text) || !Visible(words)) continue;
                signs++;
                Rect pill = CanvasRect(plate), box = CanvasRect(words.rectTransform);
                if (Mathf.Abs(box.center.y - pill.center.y) > 1f) wrong.Add(plate.parent.name + ": the sign's text box " + Box(box) + " is off the middle of its pill " + Box(pill));
                if (Ink(words, out Rect ink) && Mathf.Abs(ink.center.y - pill.center.y) > InkDrift) wrong.Add(plate.parent.name + ": \"" + words.text + "\" is drawn at " + Box(ink) + ", off the middle of its pill " + Box(pill));
            }
            return signs;
        }

        void FirstWeekClear(List<string> wrong)
        {
            Transform card = Frame.Find("NewcomerSheet/Card");
            Text sub = card.Find("Sub").GetComponent<Text>();
            Assert.IsFalse(string.IsNullOrEmpty(sub.text), "the first week shows its subtitle");
            if (!Ink(sub, out Rect under)) return;
            for (int day = 1; day <= Newcomer.Days; day++)
            {
                Text label = card.Find("Day " + day + "/Label").GetComponent<Text>();
                Rect cell = CanvasRect((RectTransform)card.Find("Day " + day));
                if (under.yMin < cell.yMax + 4f) wrong.Add("the first-week subtitle's ink " + Box(under) + " comes within 4 of day " + day + "'s cell " + Box(cell));
                if (Ink(label, out Rect ink) && under.yMin < ink.yMax + 8f) wrong.Add("the first-week subtitle's ink " + Box(under) + " touches the label \"" + label.text + "\" " + Box(ink));
            }
        }

        void PhotoButtonsEven(List<string> wrong)
        {
            Transform review = Frame.Find("PhotoReview");
            review.gameObject.SetActive(true);
            Step(0.2f);
            Transform card = review.Find("Card");
            Rect cardRect = CanvasRect((RectTransform)card);
            var names = new[] { "Save", "Share", "Close" };
            var faces = new Rect[names.Length];
            var touches = new Rect[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                Button b = card.Find(names[i]).GetComponent<Button>();
                faces[i] = CanvasRect((RectTransform)b.transform);
                touches[i] = TouchArea(b);
                if (!Holds(cardRect, faces[i])) wrong.Add("the photo card's " + names[i] + " " + Box(faces[i]) + " leaves the card " + Box(cardRect));
                if (Mathf.Min(touches[i].width, touches[i].height) + Slack < UiKit.MinTouch) wrong.Add("the photo card's " + names[i] + " touch area is " + Box(touches[i]));
            }
            for (int i = 0; i < names.Length; i++)
                for (int j = i + 1; j < names.Length; j++)
                {
                    if (Mathf.Abs(faces[i].height - faces[j].height) > 1f) wrong.Add("the photo card's " + names[i] + " is " + Mathf.RoundToInt(faces[i].height) + " tall and " + names[j] + " " + Mathf.RoundToInt(faces[j].height));
                    if (Mathf.Abs(faces[i].center.y - faces[j].center.y) > 1f) wrong.Add("the photo card's " + names[i] + " and " + names[j] + " are not on one line");
                    if (Overlap(touches[i], touches[j]) > 0.01f) wrong.Add("the photo card's " + names[i] + " and " + names[j] + " touch areas overlap by " + Mathf.RoundToInt(Overlap(touches[i], touches[j])));
                }
            review.gameObject.SetActive(false);
            Step(0.2f);
        }

        void ProfileRowAndCue(List<string> wrong)
        {
            Transform card = Frame.Find("Profile/View/Card");
            Rect row = CanvasRect((RectTransform)card.Find("CodeRow"));
            Rect copy = CanvasRect((RectTransform)card.Find("Copy"));
            Rect copyTouch = TouchArea(card.Find("Copy").GetComponent<Button>());
            Text label = card.Find("CodeRow/Label").GetComponent<Text>();
            Text code = card.Find("Code").GetComponent<Text>();
            if (!Holds(row, copy)) wrong.Add("Copy " + Box(copy) + " hangs out of its row " + Box(row));
            if (!Holds(row, copyTouch)) wrong.Add("Copy's touch area " + Box(copyTouch) + " hangs out of its row " + Box(row));
            Rect labelBox = CanvasRect(label.rectTransform), codeBox = CanvasRect(code.rectTransform);
            if (Mathf.Abs(labelBox.xMin - codeBox.xMin) > 1f) wrong.Add("the code starts at " + Mathf.RoundToInt(codeBox.xMin) + " and its label at " + Mathf.RoundToInt(labelBox.xMin));
            if (!Holds(row, codeBox)) wrong.Add("the code " + Box(codeBox) + " leaves its row " + Box(row));
            if (codeBox.yMax > labelBox.yMin + 0.5f) wrong.Add("the code " + Box(codeBox) + " is not under its label " + Box(labelBox));
            if (Overlap(codeBox, copy) > 0.01f || Overlap(labelBox, copy) > 0.01f) wrong.Add("the code or its label runs under Copy");
            Rect redeem = CanvasRect((RectTransform)card.Find("Redeem"));
            if (Mathf.Abs(redeem.xMax - copy.xMax) > 1f || Mathf.Abs(redeem.width - copy.width) > 1f) wrong.Add("Redeem " + Box(redeem) + " does not line up under Copy " + Box(copy));
            ScrollRect scroll = Frame.Find("Profile/View").GetComponent<ScrollRect>();
            Rect view = CanvasRect(scroll.viewport), whole = CanvasRect((RectTransform)card);
            Assert.Greater(whole.height, view.height, "the profile card is taller than the screen, so it scrolls");
            Scrollbar cue = scroll.verticalScrollbar;
            Assert.IsNotNull(cue, "the profile card has a scroll cue");
            if (!cue.gameObject.activeInHierarchy || cue.handleRect == null || !cue.handleRect.gameObject.activeInHierarchy) wrong.Add("the profile's scroll cue is hidden");
            else
            {
                Rect bar = CanvasRect((RectTransform)cue.transform);
                if (bar.xMin < whole.xMin || bar.xMax > whole.xMax) wrong.Add("the profile's scroll cue " + Box(bar) + " stands off the card " + Box(whole) + ", on the dark scrim");
                if (cue.handleRect.GetComponent<Image>().color.a < 0.4f) wrong.Add("the profile's scroll cue is fainter than 0.4");
                if (CanvasRect(cue.handleRect).height >= bar.height - 1f) wrong.Add("the profile's scroll cue handle fills its track, so it shows no scroll");
                scroll.verticalNormalizedPosition = 1f;
                Canvas.ForceUpdateCanvases();
                Rect closeFace = CanvasRect((RectTransform)card.Find("Close"));
                bar = CanvasRect((RectTransform)cue.transform);
                if (Overlap(bar, closeFace) > 0.01f) wrong.Add("the profile's scroll cue " + Box(bar) + " runs over the close button " + Box(closeFace));
            }
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", true, 1536f, 2048f)]
        [TestCase("vi", true, 1536f, 2048f)]
        public void The_Faults_The_222_Gate_Found_Stay_Fixed(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var wrong = new List<string>();
            Assert.Greater(SignsCentred(wrong), 0, "the garden shows at least one sign");
            screen.FirstWeek.Open();
            Step(0.6f);
            Assert.IsTrue(screen.FirstWeek.IsOpen, "the first week opens");
            FirstWeekClear(wrong);
            screen.FirstWeek.Close();
            Step(0.4f);
            PhotoButtonsEven(wrong);
            screen.Shell.OpenPause();
            Step(0.4f);
            Frame.Find("Pause/Card/Profile").GetComponent<Button>().onClick.Invoke();
            Step(0.6f);
            Assert.IsTrue(screen.Profile.IsOpen, "the profile opens");
            ProfileRowAndCue(wrong);
            Assert.IsEmpty(wrong, wrong.Count + " faults from the #222 gate at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", wrong));
        }
    }
}
