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
        static readonly KeyValuePair<System.Text.RegularExpressions.Regex, string>[] CoverAllowed =
        {
            new KeyValuePair<System.Text.RegularExpressions.Regex, string>(new System.Text.RegularExpressions.Regex(@"^Canvas/TrunkCard/Card/Goods/Item \d+/Buy/Face/Was/Line$"), "the strike-through on the trunk's old price is drawn across the number on purpose"),
            new KeyValuePair<System.Text.RegularExpressions.Regex, string>(new System.Text.RegularExpressions.Regex(@"^Canvas/GoldFirefly$"), "the golden firefly flies in from beyond the screen edge and out again on purpose; it is a moving target, not a placed control"),
        };

        void Card(string where, System.Action<string> measure, System.Action open, System.Action close, System.Func<bool> isOpen)
        {
            open();
            Step(0.6f);
            Assert.IsTrue(isOpen(), where + " opens");
            measure(where);
            close();
            Step(0.4f);
        }

        void MoreStates(System.Action<string> measure)
        {
            screen.Mail.Close();
            screen.Shell.Resume();
            Step(0.4f);
            GameState s = runner.State;
            IReadOnlyList<StationDef> defs = runner.Defs;
            long rabbit = s.Rabbits[0].Id;
            Card("upgrade all", measure, () => screen.UpgradeAll.Open(defs, s), () => screen.UpgradeAll.Close(), () => screen.UpgradeAll.IsOpen);
            Card("rabbit picker", measure, () => screen.Workers.Open(defs, s, 0), () => screen.Workers.Close(), () => screen.Workers.IsOpen);
            Card("rabbit detail", measure, () => screen.Detail.Open(defs, s, rabbit), () => screen.Detail.Close(), () => screen.Detail.IsOpen);
            Card("hat picker", measure, () => screen.Picker.Open(s, rabbit, ItemSlot.Hat), () => screen.Picker.Close(), () => screen.Picker.IsOpen);
            Card("rename", measure, () => screen.Rename.Open(s, rabbit), () => screen.Rename.Close(), () => screen.Rename.IsOpen);
            Card("new moon", measure, () => screen.NewMoonCard.Open(defs, s), () => screen.NewMoonCard.Close(), () => screen.NewMoonCard.IsOpen);
            Card("decor", measure, () => screen.OpenDecorSpot(0), () => screen.DecorCard.Close(), () => screen.DecorCard.IsOpen);
            Card("intro list", measure, () => screen.IntroList.Open(s), () => screen.IntroList.Close(), () => root.transform.Find("Canvas/Intros").gameObject.activeInHierarchy);
            Card("review", measure, () => screen.ReviewCard.Open("VT-121PREV"), () => screen.ReviewCard.Close(), () => screen.ReviewCard.IsOpen);
            Card("recipe book", measure, () => screen.Book.Open(defs, s), () => screen.Book.Close(), () => screen.Book.IsOpen);
            Card("new dish", measure, () => screen.NewDishCard.Open(runner.Catalog.Stations[0], 0, 2), () => screen.NewDishCard.Close(), () => screen.NewDishCard.IsOpen);
            Card("trunk", measure, () => screen.OpenTrunk(), () => screen.TrunkCard.Close(), () => screen.TrunkCard.IsOpen);
            Card("tank", measure, () => screen.OpenTank(), () => screen.TankSheet.Close(), () => screen.TankSheet.IsOpen);
            Card("tank set", measure, () => screen.TankCard.Open(s), () => screen.TankCard.Close(), () => screen.TankCard.IsOpen);
            bool paid = Features.Monetization;
            Features.Monetization = true;
            try
            {
                Card("offer", measure, () => screen.OpenOffer(Offers.All[0]), () => screen.OfferCard.Close(), () => screen.OfferCard.IsOpen);
                Card("golden packs", measure, () => screen.GoldenPacks.Open(runner.Store), () => screen.GoldenPacks.Close(), () => screen.GoldenPacks.IsOpen);
            }
            finally
            {
                Features.Monetization = paid;
            }
            Card("month kinds", measure, () => screen.KindChooser.Open(MonthPass.MonthOf(runner.TodayNumber), null), () => screen.KindChooser.Close(), () => root.transform.Find("Canvas/MonthKinds").gameObject.activeInHierarchy);
            s.Order = new Order { Id = 1, Guest = RabbitKinds.All[0].Id, Left = 40, RewardSeconds = Orders.RewardSeconds };
            s.Order.Lines.Add(new OrderLine { Station = 0, Count = 3 });
            s.Order.Lines.Add(new OrderLine { Station = 1, Count = 12 });
            screen.Refresh();
            Step(0.2f);
            Card("order", measure, () => screen.OpenOrder(), () => screen.OrderCard.Close(), () => screen.OrderCard.IsOpen);
            long fair = FairWeekendDay();
            runner.DayClock = () => fair;
            Fairs.Roll(defs, s, Modifiers.None, fair);
            s.Fair.Coins = 1265;
            screen.Refresh();
            Step(0.2f);
            CloseCards();
            Card("fair", measure, () => screen.OpenFair(), () => screen.FairCard.Close(), () => screen.FairCard.IsOpen);
            s.Newcomer.Closed = true;
            s.WelcomeBack.StartDay = runner.TodayNumber;
            s.WelcomeBack.AwayDays = 15;
            s.WelcomeBack.CardSeen = true;
            screen.Refresh();
            Step(0.2f);
            CloseCards();
            Card("welcome back", measure, () => screen.WelcomeCard.Open(), () => screen.WelcomeCard.Close(), () => screen.WelcomeCard.IsOpen);
            ViewStates(measure);
        }

        void CloseCards()
        {
            if (screen.FairCard.IsOpen) screen.FairCard.Close();
            if (screen.WelcomeCard.IsOpen) screen.WelcomeCard.Close();
            if (screen.NewDishCard.IsOpen) screen.NewDishCard.Close();
            if (screen.OfferCard.IsOpen) screen.OfferCard.Close();
            Step(0.2f);
        }

        void Scrolled(string where, System.Action<string> measure)
        {
            measure(where);
            var scrolls = new List<ScrollRect>();
            foreach (ScrollRect scroll in root.GetComponentsInChildren<ScrollRect>(false))
                if (scroll.vertical && scroll.content != null && CanvasScale(scroll.transform) >= 0.05f) scrolls.Add(scroll);
            foreach (ScrollRect scroll in scrolls)
            {
                RectTransform view = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
                float spare = scroll.content.rect.height - view.rect.height;
                if (spare <= 1f) continue;
                int pages = Mathf.CeilToInt(spare / Mathf.Max(1f, view.rect.height * 0.8f));
                for (int page = 1; page <= pages; page++)
                {
                    scroll.verticalNormalizedPosition = 1f - (float)page / pages;
                    scroll.velocity = Vector2.zero;
                    Step(0.1f);
                    measure(where + " scrolled " + page + "/" + pages + " in " + scroll.name);
                }
                scroll.verticalNormalizedPosition = 1f;
                scroll.velocity = Vector2.zero;
                Step(0.1f);
            }
        }

        static float Alpha(Graphic g)
        {
            float alpha = g.color.a;
            foreach (CanvasGroup group in g.GetComponentsInParent<CanvasGroup>())
            {
                alpha *= group.alpha;
                if (group.ignoreParentGroups) break;
            }
            return alpha;
        }

        static bool Drawn(Graphic g)
        {
            if (!g.isActiveAndEnabled || Alpha(g) < 0.05f || g.name == "Shadow") return false;
            Mask mask = g.GetComponent<Mask>();
            return mask == null || mask.showMaskGraphic;
        }

        static Image PlateOf(Text text)
        {
            for (Transform t = text.transform.parent; t != null; t = t.parent)
                if (t.GetComponent<Image>() is Image image && Drawn(image)) return image;
            return null;
        }

        Rect Clip(Graphic g, Rect rect)
        {
            for (Transform t = g.transform.parent; t != null; t = t.parent)
            {
                bool clips = t.GetComponent<RectMask2D>() is RectMask2D soft && soft.isActiveAndEnabled;
                if (!clips && t.GetComponent<Mask>() is Mask hard && hard.isActiveAndEnabled) clips = true;
                if (!clips) continue;
                Rect by = CanvasRect((RectTransform)t);
                rect = Rect.MinMaxRect(Mathf.Max(rect.xMin, by.xMin), Mathf.Max(rect.yMin, by.yMin), Mathf.Min(rect.xMax, by.xMax), Mathf.Min(rect.yMax, by.yMax));
                if (rect.width <= 0f || rect.height <= 0f) return Rect.zero;
            }
            return rect;
        }

        static bool InGarden(string path) => path.StartsWith("Canvas/Garden/");

        static float Outside(Rect inner, Rect outer) => Mathf.Max(Mathf.Max(outer.xMin - inner.xMin, inner.xMax - outer.xMax), Mathf.Max(outer.yMin - inner.yMin, inner.yMax - outer.yMax));

        void CoveredOrSpilling(string where, SortedSet<string> found)
        {
            Graphic[] drawn = Frame.GetComponentsInChildren<Graphic>(false);
            var order = new Dictionary<Graphic, int>();
            for (int i = 0; i < drawn.Length; i++) order[drawn[i]] = i;
            Rect screen = CanvasRect(Frame);
            foreach (Button button in Frame.GetComponentsInChildren<Button>(false))
            {
                if (!button.isActiveAndEnabled || button.targetGraphic == null || !Drawn(button.targetGraphic) || CanvasScale(button.transform) < 0.05f) continue;
                string at = Path(button.transform);
                if (InGarden(at) || Allowed(CoverAllowed, at)) continue;
                Rect face = Clip(button.targetGraphic, CanvasRect(button.targetGraphic.rectTransform));
                if (face.width <= 2f || face.height <= 2f) continue;
                float outside = Outside(face, screen);
                if (outside > 2f && reported.Add(at + " off screen"))
                    found.Add(where + ": button " + at + " leaves the screen by " + Mathf.RoundToInt(outside));
            }
            foreach (Graphic graphic in drawn)
            {
                if (!(graphic is Text text) || string.IsNullOrEmpty(text.text) || string.IsNullOrEmpty(text.text.Trim())) continue;
                if (!Drawn(text) || CanvasScale(text.transform) < 0.05f || !Ink(text, out Rect whole)) continue;
                Rect ink = Clip(text, whole);
                if (ink.width <= 2f || ink.height <= 2f) continue;
                string textAt = Path(text.transform);
                float offScreen = Outside(ink, screen);
                if (!InGarden(textAt) && !Allowed(CoverAllowed, textAt) && offScreen > 2f && reported.Add(textAt + " off screen"))
                    found.Add(where + ": " + textAt + " \"" + text.text.Replace("\n", "⏎") + "\" leaves the screen by " + Mathf.RoundToInt(offScreen));
                Image plate = PlateOf(text);
                Transform scope = plate != null ? plate.transform : text.transform.parent;
                if (scope == null) continue;
                string path = Path(text.transform);
                if (Allowed(CoverAllowed, path)) continue;
                string words = " \"" + text.text.Replace("\n", "⏎") + "\"";
                if (plate != null)
                {
                    Rect box = CanvasRect(plate.rectTransform);
                    float spill = Mathf.Max(Mathf.Max(box.xMin - ink.xMin, ink.xMax - box.xMax), Mathf.Max(box.yMin - ink.yMin, ink.yMax - box.yMax));
                    if (spill > 2f && reported.Add(path + " leaves"))
                        found.Add(where + ": " + path + words + " leaves its plate " + Path(plate.transform) + " by " + Mathf.RoundToInt(spill));
                }
                int at = order[text];
                foreach (Graphic other in scope.GetComponentsInChildren<Graphic>(false))
                {
                    if (other == text || other == plate || text.transform.IsChildOf(other.transform) || Allowed(CoverAllowed, Path(other.transform))) continue;
                    if (!order.TryGetValue(other, out int otherAt) || otherAt < at || !Drawn(other) || CanvasScale(other.transform) < 0.05f) continue;
                    Rect over;
                    if (other is Text otherText)
                    {
                        if (string.IsNullOrEmpty(otherText.text) || string.IsNullOrEmpty(otherText.text.Trim()) || !Ink(otherText, out over)) continue;
                    }
                    else over = CanvasRect(other.rectTransform);
                    over = Clip(other, over);
                    float o = Overlap(ink, over);
                    string key = path + " under " + Path(other.transform);
                    if (o > 2f && reported.Add(key))
                        found.Add(where + ": " + path + words + " is covered by " + Path(other.transform) + (other is Text t2 ? " \"" + t2.text.Replace("\n", "⏎") + "\"" : "") + " by " + Mathf.RoundToInt(o));
                }
            }
        }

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
        [TestCase("vi", false, 720f, 1600f)]
        [TestCase("en", false, 720f, 1600f)]
        [TestCase("vi", true, 720f, 1600f)]
        [TestCase("en", true, 720f, 1600f)]
        [TestCase("vi", false, 1536f, 2048f)]
        [TestCase("en", false, 1536f, 2048f)]
        [TestCase("vi", true, 1536f, 2048f)]
        [TestCase("en", true, 1536f, 2048f)]
        [TestCase("vi", false, 1200f, 1920f)]
        [TestCase("en", false, 1200f, 1920f)]
        [TestCase("vi", true, 1200f, 1920f)]
        [TestCase("en", true, 1200f, 1920f)]
        [Timeout(600000)]
        public void No_Text_Is_Covered_By_A_Chip_Button_Or_Badge_Or_Leaves_Its_Plate(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var found = new SortedSet<string>();
            States(where => Scrolled(where, Filled(w =>
            {
                CoveredOrSpilling(w, found);
                PinnedOver(w, found);
            })));
            Assert.IsEmpty(found, found.Count + " texts covered or leaving their plate at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", found));
        }
    }
}
