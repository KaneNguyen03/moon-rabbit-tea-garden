using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        const string LongRabbit = "Bánh Trôi Bé";
        const string LongGarden = "Vườn Trà Thỏ Mây";
        const string LongCode = "THO-WMWMWM";
        const int TopRabbitLevel = 50;

        static readonly Dictionary<string, string[]> SweptViews = new Dictionary<string, string[]>
        {
            { "AquariumSetView", new[] { @"^Canvas/AquariumSetCard/" } },
            { "AquariumView", new[] { @"^Canvas/Aquarium/" } },
            { "AwayView", new[] { @"^Canvas/Away/" } },
            { "StoryRowView", new[] { @"^Canvas/WelcomeBackCard/" } },
            { "CloudChoiceView", new[] { @"^Canvas/CloudChoice/" } },
            { "DecorView", new[] { @"^Canvas/Decor/" } },
            { "FairView", new[] { @"^Canvas/FairCard/" } },
            { "FeelLayer", new[] { @"^Canvas/Feel/" } },
            { "FirefliesView", new[] { @"^Canvas/Fireflies/Score$", @"^Canvas/Fireflies/.*Result" } },
            { "FishingView", new[] { @"^Canvas/Pond/" } },
            { "GardenScreen", new[] { @"^Canvas/Hud/", @"^Canvas/PhotoBar/", @"^Canvas/LayoutHint/", @"^Canvas/LayoutBar/" } },
            { "GoldenPacksView", new[] { @"^Canvas/GoldenPacks/" } },
            { "IncomeView", new[] { @"^Canvas/Income/.*/Amount$" } },
            { "IntroListView", new[] { @"^Canvas/Intros/" } },
            { "IntroView", new[] { @"^Canvas/Intro/" } },
            { "ItemPickerView", new[] { @"^Canvas/Picker/" } },
            { "LeavesView", new[] { @"^Canvas/Leaves/Score$", @"^Canvas/Leaves/.*Result" } },
            { "MailView", new[] { @"^Canvas/Mail/" } },
            { "MonthKindChooser", new[] { @"^Canvas/MonthKinds/" } },
            { "MonthPassView", new[] { @"/MonthPassRow/" } },
            { "NewDishView", new[] { @"^Canvas/NewDish/" } },
            { "NewMoonMomentView", new[] { @"^Canvas/NewMoonMoment/" } },
            { "NewMoonView", new[] { @"^Canvas/NewMoon/" } },
            { "NewcomerView", new[] { @"^Canvas/NewcomerSheet/" } },
            { "OfferView", new[] { @"^Canvas/Offer/" } },
            { "OrderView", new[] { @"^Canvas/Order/" } },
            { "PoundingView", new[] { @"^Canvas/Pound/Score$", @"^Canvas/Pound/.*Result" } },
            { "ProfileView", new[] { @"^Canvas/Profile/View/Card/Support$", @"^Canvas/Profile/View/Card/LinkNote$", @"^Canvas/Profile/View/Card/Code$" } },
            { "QuestChestsView", new[] { @"/QuestBoxRow/", @"/QuestWeekRow/" } },
            { "QuestPrizeView", new[] { @"^Canvas/QuestPrizes/" } },
            { "QuestRowView", new[] { @"/Quest [^/]+/" } },
            { "RabbitDetailView", new[] { @"^Canvas/RabbitSheet/" } },
            { "RabbitGridView", new[] { @"^Canvas/Sheet/Panel/Rabbits/" } },
            { "RecipeBookView", new[] { @"^Canvas/RecipeBook/" } },
            { "RenameView", new[] { @"^Canvas/Rename/" } },
            { "ReviewView", new[] { @"^Canvas/Review/" } },
            { "ShellView", new[] { @"^Canvas/Pause/" } },
            { "ShopView", new[] { @"^Canvas/Shop/" } },
            { "StationActorView", new[] { @"^Canvas/Garden/Content/Station [^/]+/" } },
            { "StationRowView", new[] { @"/Row [^/]+/" } },
            { "SummonMomentView", new[] { @"^Canvas/SummonMoment/" } },
            { "TrayView", new[] { @"^Canvas/Tray/" } },
            { "TrunkView", new[] { @"^Canvas/TrunkCard/" } },
            { "TutorialView", new[] { @"^Canvas/Tutorial/" } },
            { "UpgradeAllView", new[] { @"^Canvas/UpgradeAll/" } },
            { "UpgradeRowView", new[] { @"/Upgrade [^/]+/" } },
            { "WelcomeBackView", new[] { @"^Canvas/WelcomeBackCard/" } },
            { "WorkerPickerView", new[] { @"^Canvas/WorkerPicker/" } },
        };

        static readonly Dictionary<string, string> NotViews = new Dictionary<string, string>
        {
            { "AdButton", "a button part with no text of its own; the offers and the trunk that hold it are swept" },
            { "AlbumBanner", "builds no UI; an album set or milestone shows through the FeelLayer moment card, which the gift card states sweep" },
            { "BottomSheet", "the sheet's frame and drag; the four tabs inside it are swept" },
            { "CardSwipe", "a drag handler with no UI" },
            { "ChunkyButton", "a button part; its label is measured inside every view that uses it" },
            { "DishIcon", "the dish icon with its roman level, measured inside the new dish card and the recipe book" },
            { "Ease", "easing curves with no UI" },
            { "GardenMapView", "built only on the 2.5D island, which the sweep's garden does not raise; Garden25DMapPillTouchTests measures its pill" },
            { "GuideLight", "draws the tutorial's dark layer and its light, with no text" },
            { "Haul", "a value type with no UI" },
            { "LanternSwatch", "sprite rectangles with no UI" },
            { "Motion", "the reduced motion switch with no UI" },
            { "Palette", "colours with no UI" },
            { "PaperGrain", "a full screen paper texture with no text" },
            { "PressDip", "a press handler with no UI" },
            { "SceneOverlays", "colour helpers with no UI" },
            { "SheetPull", "a drag handler with no UI" },
            { "ShownText", "a change check for a text, with no UI" },
            { "StationSceneView", "the station card's picture, sprites only" },
            { "Tweens", "the tween runner with no UI" },
            { "UiFrames", "frame sprites with no UI" },
            { "UiKit", "the layout and text helpers every view uses" },
        };

        void LongValues()
        {
            GameState s = runner.State;
            Rabbit bun = Rabbits.Arrive(s, 2, LongRabbit, 0.3);
            bun.Level = TopRabbitLevel;
            s.Profile.GardenName = LongGarden;
            s.Profile.Code = LongCode;
        }

        static string LongestNumber()
        {
            var probe = new GameObject("Probe", typeof(RectTransform)).AddComponent<Text>();
            probe.font = UiKit.FontFor(UiKit.TextTitle);
            probe.fontSize = UiKit.TextTitle;
            probe.fontStyle = FontStyle.Bold;
            probe.horizontalOverflow = HorizontalWrapMode.Overflow;
            string widest = "";
            float most = 0f;
            BigNum value = new BigNum(8.88);
            for (int group = 0; group < 5 + 26 * 26; group++)
            {
                string shown = value.Short();
                probe.text = shown;
                if (probe.preferredWidth > most)
                {
                    most = probe.preferredWidth;
                    widest = shown;
                }
                value = value * 1000d;
            }
            Object.DestroyImmediate(probe.gameObject);
            return widest;
        }

        void Shown(string where, System.Action<string> measure, System.Action open, System.Action close, System.Func<bool> isOpen, float settle = 0.6f)
        {
            open();
            Step(settle);
            Assert.IsTrue(isOpen(), where + " shows");
            measure(where);
            close();
            Step(0.4f);
        }

        void Played(string where, System.Action<string> measure, System.Action open, System.Func<bool> isOpen, System.Action close, float seconds)
        {
            open();
            Step(0.3f);
            Assert.IsTrue(isOpen(), where + " opens");
            measure(where + " playing");
            bool midway = false;
            for (float t = 0f; t < seconds; t += 0.1f)
            {
                screen.Advance(0.1f);
                if (midway || t < seconds * 0.5f) continue;
                midway = true;
                LayoutRebuilder.ForceRebuildLayoutImmediate(Frame);
                Canvas.ForceUpdateCanvases();
                measure(where + " midway");
            }
            Step(1.5f);
            measure(where + " result");
            close();
            Step(0.4f);
        }

        void ViewStates(System.Action<string> measure)
        {
            CloseCards();
            GameState s = runner.State;
            Rabbit bun = s.Rabbits.Find(r => r.Name == LongRabbit);
            Shown("profile", measure, () => { screen.Shell.OpenPause(); Step(0.4f); root.transform.Find("Canvas/Pause/Card/Profile").GetComponent<Button>().onClick.Invoke(); },
                () => { screen.Profile.Close(); screen.Shell.Resume(); }, () => screen.Profile.IsOpen);
            int season = s.Season;
            s.Season = 3;
            Shown("profile with seasons", measure, () => { screen.Shell.OpenPause(); Step(0.4f); root.transform.Find("Canvas/Pause/Card/Profile").GetComponent<Button>().onClick.Invoke(); },
                () => { screen.Profile.Close(); screen.Shell.Resume(); }, () => screen.Profile.IsOpen);
            s.Season = season;
            var report = new SyncReport { Local = SaveSummary.Of(s), Remote = SaveSummary.Of(s), SuggestRemote = true };
            report.Remote.GardenLevel += 12;
            report.Remote.PlaySeconds += 3600L * 123L;
            Shown("cloud choice", measure, () => screen.CloudChoice.Open(report), () => screen.CloudChoice.Close(), () => screen.CloudChoice.IsOpen);
            Shown("photo mode", measure, () => screen.EnterPhotoMode(), () => screen.ExitPhotoMode(), () => screen.PhotoMode);
            int hint = Prefs.GetInt(GardenScreen.LayoutHintKey, 0);
            Prefs.SetInt(GardenScreen.LayoutHintKey, 0);
            try
            {
                Shown("arrange", measure, () => screen.EnterLayoutMode(), () => screen.ExitLayoutMode(), () => screen.LayoutMode && root.transform.Find("Canvas/LayoutHint").gameObject.activeSelf);
            }
            finally
            {
                Prefs.SetInt(GardenScreen.LayoutHintKey, hint);
            }
            s.GardenXp = System.Math.Max(s.GardenXp, Garden.XpForLevel(Fireflies.UnlockLevel));
            screen.Refresh();
            Step(0.2f);
            Played("pounding", measure, () => screen.OpenPounding(), () => screen.Pound.IsOpen, () => screen.Pound.Close(), (float)Pounding.Beats * 1.5f);
            Played("leaves", measure, () => screen.OpenLeaves(), () => screen.Basket.IsOpen, () => screen.Basket.Close(), (float)Leaves.Seconds + 2f);
            Played("fireflies", measure, () => screen.OpenFireflies(), () => screen.Jar.IsOpen, () => screen.Jar.Close(), (float)Fireflies.Seconds + 2f);
            Shown("new rabbit", measure, () =>
            {
                screen.Arrival.Show(runner.Catalog.RabbitArt(bun), LongRabbit, L10n.T("detail.kind", L10n.Kind(bun), L10n.Rarity(bun.Tier)), Palette.Tiers[bun.Tier], true, L10n.T("summon.new"), L10n.T("summon.hint"));
                screen.Arrival.Tap();
            },
                () => screen.Arrival.Close(), () => screen.Arrival.IsOpen);
            Shown("new moon moment", measure, () => screen.NewMoonMoment.Open(3, null), () => screen.NewMoonMoment.Tap(), () => screen.NewMoonMoment.IsOpen, 0.3f);
            foreach (string id in Intros.All)
                Shown("intro " + id, measure, () => screen.IntroCard.Show(id, runner.Catalog.Round, Palette.Lantern, L10n.T("intro.reward", LongestNumber(), Intros.RewardClovers)), () => screen.IntroCard.Close(), () => screen.IntroCard.IsOpen);
            string most = L10n.T("income.row", LongestNumber());
            var tiles = new[]
            {
                new QuestPrizeView.Tile { Icon = runner.Catalog.Round, Tint = Palette.Lantern, Amount = most, Name = L10n.T("item.chuong") },
                new QuestPrizeView.Tile { Icon = runner.Catalog.Round, Tint = Palette.Lantern, Amount = "+" + LongestNumber(), Name = LongRabbit },
                new QuestPrizeView.Tile { Icon = runner.Catalog.Round, Tint = Palette.Lantern, Jar = true, Amount = "+12", Name = L10n.T("item.chuong") },
            };
            Shown("quest prizes", measure, () => screen.Prizes.Open(L10n.T("quests.box.open.title"), L10n.T("quests.box.open.sub", QuestChests.BoxPoints), tiles, Color.white), () => screen.Prizes.Close(), () => screen.Prizes.IsOpen);
            Shown("income longest", measure, () =>
            {
                screen.Income.Open(runner.Defs, runner.State, runner.Mods);
                foreach (Text amount in root.transform.Find("Canvas/Income").GetComponentsInChildren<Text>(false))
                    if (amount.name == "Amount") amount.text = most;
            }, () => screen.Income.Close(), () => screen.Income.IsOpen);
            for (int i = 0; i < 200 && Tray.Add(s, i % 2, i % 3 == 0); i++) { }
            screen.Refresh();
            Step(0.4f);
            measure("tray");
            int tutorial = s.TutorialStep;
            try
            {
                for (int step = 0; step < Tutorial.Steps; step++)
                {
                    s.TutorialStep = step;
                    screen.Refresh();
                    Step(0.4f);
                    measure("tutorial step " + step);
                }
            }
            finally
            {
                s.TutorialStep = tutorial;
                screen.Refresh();
                Step(0.4f);
            }
            LaterStates(measure);
        }

        [Test]
        public void Every_View_That_Shows_Text_Is_Opened_By_The_Sweep_Or_Named_As_Having_None()
        {
            var unlisted = new List<string>();
            foreach (System.Type type in typeof(GardenScreen).Assembly.GetTypes())
            {
                if (type.Namespace != "VuonTra.Game.UI" || type.IsNested || type.Name.StartsWith("<") || type.IsEnum || typeof(System.Delegate).IsAssignableFrom(type)) continue;
                if (type.IsInterface) continue;
                if (!SweptViews.ContainsKey(type.Name) && !NotViews.ContainsKey(type.Name)) unlisted.Add(type.Name);
            }
            foreach (string name in SweptViews.Keys.Where(NotViews.ContainsKey)) unlisted.Add(name + " is both swept and excused");
            Assert.IsEmpty(unlisted, "classes in VuonTra.Game.UI that are neither opened by the sweep nor named with a reason:\n" + string.Join("\n", unlisted));

            Build("vi", false, 1080f, 2400f);
            var seen = new HashSet<string>();
            States(Filled(where =>
            {
                if (where.Contains(FilledMark)) return;
                foreach (Text text in root.GetComponentsInChildren<Text>(false))
                    if (!string.IsNullOrEmpty(text.text) && !string.IsNullOrEmpty(text.text.Trim()) && Visible(text) && CanvasScale(text.transform) >= 0.05f) seen.Add(Path(text.transform));
            }));
            var missed = new List<string>();
            foreach (KeyValuePair<string, string[]> view in SweptViews)
                foreach (string pattern in view.Value)
                {
                    var match = new Regex(pattern);
                    if (!seen.Any(match.IsMatch)) missed.Add(view.Key + " " + pattern);
                }
            var roots = new SortedSet<string>(seen.Select(p => string.Join("/", p.Split('/').Take(3))));
            Assert.IsEmpty(missed, "views the sweep never showed text in:\n" + string.Join("\n", missed) + "\n\nshown:\n" + string.Join("\n", roots));
            Assert.IsEmpty(NeverFilled(), "messages the sweep never filled, because no state showed their text:\n" + string.Join("\n", NeverFilled()));
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 2400f)]
        [TestCase("vi", true, 720f, 1600f)]
        public void A_Garden_Name_Plate_Never_Shows_Fewer_Stars_Than_The_Rabbit_Has(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            Rabbit bun = runner.State.Rabbits.Find(r => r.Name == LongRabbit);
            var wrong = new List<string>();
            foreach (int level in new[] { 10, 20, 30, 50 })
            {
                Rabbit worker = runner.State.Rabbits[0];
                worker.Level = level;
                foreach (string name in new[] { worker.Name, LongRabbit, "Bông" })
                {
                    worker.Name = name;
                    screen.Refresh();
                    Step(0.2f);
                    Text plate = root.transform.Find("Canvas/Garden/Content/Station am-tra/Tier/Text").GetComponent<Text>();
                    int stars = Rabbits.Stars(worker);
                    string shown = plate.text;
                    int drawn = shown.Count(c => c == '☆');
                    Match count = Regex.Match(shown, @"☆(\d+)$");
                    int read = count.Success ? int.Parse(count.Groups[1].Value) : drawn;
                    if (read != stars) wrong.Add(name + " at level " + level + " shows \"" + shown + "\" for " + stars + " stars");
                    if (plate.preferredWidth > plate.rectTransform.rect.width + 1f) wrong.Add(name + " at level " + level + " spills: \"" + shown + "\"");
                }
            }
            Assert.IsNotNull(bun);
            Assert.IsEmpty(wrong, string.Join("\n", wrong));
        }
    }
}
