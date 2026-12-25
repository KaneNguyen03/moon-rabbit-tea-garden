using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.EditorTools;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        const int WidestMoon = 88;
        const string FilledMark = " filled with its longest messages";
        const string LongAccount = "Nguyễn Thị Thanh Hương";

        sealed class Said
        {
            public readonly Regex At;
            public readonly string[] Keys;
            public string HiddenIn;

            public Said(string at, params string[] keys)
            {
                At = at == null ? null : new Regex(at);
                Keys = keys;
            }
        }

        static readonly Said[] Sayings =
        {
            new Said(@"^Canvas/Profile/(.*/)?GiftNote$", "gift.invalid", "gift.expired", "gift.used"),
            new Said(null, "profile.copy", "profile.copied"),
            new Said(null, "privacy.delete", "privacy.delete.once", "privacy.delete.twice"),
            new Said(@"^Canvas/Profile/(.*/)?CloudStatus$", "cloud.status.off", "cloud.status.never", "cloud.status.at", "cloud.status.offline", "cloud.status.corrupt", "cloud.status.newer", "cloud.status.choice", "cloud.status.signin", "cloud.status.toolarge"),
            new Said(@"^Canvas/Profile/(.*/)?Card/Backup$", "backup.local", "backup.linked", "backup.linking", "backup.failed"),
            new Said(@"^Canvas/Profile/(.*/)?LinkNote$", "backup.soon\nbackup.reward", "backup.reward"),
            new Said(null, "pause.reset", "pause.reset.confirm"),
            new Said(@"^Canvas/Pause/.*NewMoonLocked$", "pause.newmoon.cap", "pause.newmoon.locked"),
            new Said(@"^Canvas/GoldenPacks/(.*/)?Status$", "packs.notready", "packs.buying", "packs.paid", "packs.cancelled", "packs.duplicate", "packs.failed", "packs.restoring", "packs.restored", "packs.restore.failed", "noads.paid", "moonpass.paid"),
            new Said(@"^Canvas/Offer/(.*/)?Status$", "packs.notready", "packs.buying", "packs.cancelled", "offer.pending", "packs.duplicate", "offer.ended", "packs.failed", "offer.paid"),
            new Said(@"^Canvas/Offer/(.*/)?Left$", "offer.left", "offer.bought.short", "offer.ended.short"),
            new Said(@"^Canvas/Shop/(.*/)?Price/Text$", "shop.hats.confirm", "shop.decor.full", "shop.jar.full", "shop.jar.soldout"),
            new Said(@"^Canvas/FairCard/(.*/)?Price/Text$", "fair.hang", "fair.wear", "fair.soldout", "shop.hats.confirm"),
            new Said(@"^Canvas/TrunkCard/(.*/)?Item \d+/Buy/Face/Text$", "trunk.bought", "trunk.owned", "shop.hats.confirm"),
            new Said(null, "shop.visitor.bought", "shop.visitor.buy", "shop.visitor.need"),
            new Said(null, "shop.golden.button", "shop.golden.need"),
            new Said(@"^Canvas/Shop/(.*/)?Gift/Face/Text$", "shop.gift.amount", "shop.gift.big", "shop.gift.done"),
            new Said(@"^Canvas/Order/(.*/)?Guest/Name$", "order.gone"),
            new Said(null, "order.deliver", "order.missing"),
            new Said(null, "order.reward", "order.reward.clover"),
            new Said(null, "away.double.free", "away.double.cost", "away.double.short", "away.double.done"),
            new Said(null, "row.open", "row.maxlevel", "row.upgrade", "need.more"),
            new Said(null, "row.tonext", "row.topmilestone"),
            new Said(null, "dish.locked", "dish.closed", "dish.max", "dish.raise"),
            new Said(null, "upgrade.maxed", "upgrade.learn"),
            new Said(null, "rabbits.summon.button", "need.clover"),
            new Said(null, "rabbits.lucky", "rabbits.lucky.ready", "rabbits.lucky.near"),
            new Said(null, "quests.box.locked", "quests.box.ready", "quests.box.opened", "quests.box.hint"),
            new Said(@"/Quest [^/]+/Count$", "quest.done", "#count"),
            new Said(null, "decor.here", "decor.empty"),
            new Said(null, "decor.left", "decor.none"),
            new Said(null, "decor.place", "decor.swap"),
            new Said(null, "pond.cast", "pond.casting", "pond.nobait"),
            new Said(@"^Canvas/Pond/(.*/)?Status$", "pond.hint", "pond.wait", "pond.sink", "pond.early", "pond.lost", "pond.lost|fish.nobait", "fish.nobait", "#caught", "tank.milestone"),
            new Said(@"^Canvas/Pond/(.*/)?Next$", "fish.next"),
            new Said(null, "income.jar", "income.jar.none"),
            new Said(null, "recipes.book.selling", "recipes.book.hidden", "recipes.book.opens"),
            new Said(@"^Canvas/RecipeBook/(.*/)?Raise/Face/Text$", "recipes.book.raise", "recipes.book.max"),
            new Said(null, "welcome.claim", "welcome.tomorrow"),
            new Said(null, "welcome.line", "welcome.line.none"),
            new Said(null, "fair.left", "fair.owned"),
            new Said(null, "newmoon.armed", "newmoon.hold"),
            new Said(null, "hud.season", "newmoon.moment.title"),
            new Said(@"^Canvas/PhotoFrame/.*Date$", "#date"),
            new Said(@"^Canvas/NewDish/(.*/)?More$", "dish.new.more"),
            new Said(@"^Canvas/PhotoReview/(.*/)?Note$", "#saved", "photo.copied"),
            new Said(null, "newcomer.opens"),
            new Said(null, "cloud.restore.local"),
            new Said(@"^Canvas/Pound/(.*/)?Judge$", "pound.perfect", "pound.good", "pound.miss") { HiddenIn = " result" },
            new Said(@"^Canvas/Leaves/(.*/)?Judge$", "leaves.leaf", "leaves.golden", "leaves.cone") { HiddenIn = " result" },
            new Said(@"^Canvas/Fireflies/(.*/)?Judge$", "fireflies.golden", "fireflies.plain") { HiddenIn = " result" },
            new Said(@"^Canvas/Pound/(.*/)?Extra$", "pound.helper.bonus\npound.clover\npound.golden"),
            new Said(@"^Canvas/Leaves/(.*/)?Extra$", "leaves.clover"),
            new Said(@"^Canvas/Fireflies/(.*/)?Extra$", "fireflies.clovers\nfireflies.goldenCarrot\nfireflies.jar", "fireflies.jar\nfireflies.capped"),
            new Said(null, "pound.reward", "leaves.reward", "fireflies.reward"),
        };

        static Dictionary<string, string[]> _strings;

        static Dictionary<string, string[]> Strings()
        {
            if (_strings != null) return _strings;
            _strings = new Dictionary<string, string[]>();
            for (int i = 0; i < L10nStrings.All.GetLength(0); i++)
                _strings[L10nStrings.All[i, 0]] = new[] { L10nStrings.All[i, 1], L10nStrings.All[i, 2] };
            return _strings;
        }

        static int Holes(string template)
        {
            int most = 0;
            foreach (Match hole in Regex.Matches(template, @"\{(\d+)"))
                most = Mathf.Max(most, int.Parse(hole.Groups[1].Value) + 1);
            return most;
        }

        string _widest;

        string Widest => _widest ?? (_widest = LongestNumber());

        object[] ArgsFor(string key, int holes)
        {
            switch (key)
            {
                case "cloud.status.at":
                case "cloud.restore.local": return new object[] { "23:59 28/12" };
                case "backup.linked": return new object[] { LongAccount };
                case "backup.linking":
                case "backup.failed": return new object[] { L10n.T("provider.playgames") };
                case "fish.next": return new object[] { "59:59" };
                case "offer.left": return new object[] { OfferView.Countdown(3600L * 23L + 59L * 60L + 59L) };
                case "packs.paid": return new object[] { Storefront.Packs.Max(pack => pack.Golden) };
                case "moonpass.paid": return new object[] { MoonPass.GoldenNow, MoonPass.Days };
                case "noads.paid": return new object[] { Ads.PassDays };
                case "fireflies.clovers": return new object[] { Fireflies.CloversMost };
                case "income.jar": return new object[] { MoonJars.Cap };
                case "newmoon.armed": return new object[] { NewMoon.MaxSeasons };
                case "hud.season":
                case "newmoon.moment.title": return new object[] { WidestMoon };
                case "decor.here": return new object[] { LongGarden };
                case "newcomer.opens": return new object[] { Newcomer.Days - 1 };
                case "tank.milestone": return new object[] { AquariumView.Percent(Aquarium.MaxBonus) };
                case "pound.reward":
                case "leaves.reward":
                case "fireflies.reward":
                case "order.reward":
                case "order.reward.clover": return Enumerable.Repeat<object>(Widest, holes).ToArray();
            }
            return Enumerable.Repeat<object>(88, holes).ToArray();
        }

        string Say(string key)
        {
            if (key.Contains("\n")) return string.Join("\n", key.Split('\n').Select(Say));
            if (key.Contains("|")) return string.Join(" · ", key.Split('|').Select(Say));
            string[] both = Strings()[key];
            int holes = Mathf.Max(Holes(both[0]), Holes(both[1]));
            return holes == 0 ? L10n.T(key) : L10n.T(key, ArgsFor(key, holes));
        }

        IEnumerable<string> Members(Said said)
        {
            foreach (string key in said.Keys)
            {
                if (key == "#count") yield return Widest + " / " + Widest;
                else if (key == "#date")
                {
                    yield return runner.WallClock().ToString("dd/MM/yyyy") + " · " + L10n.T("hud.season", 1);
                    yield return "28/08/2028 · " + L10n.T("hud.season", WidestMoon);
                }
                else if (key == "#saved")
                {
                    foreach (string path in new[] { ApplePhoto, AndroidPhoto })
                    {
                        screen.ShowSavedAs(path);
                        yield return screen.PhotoNote;
                    }
                }
                else if (key == "#caught")
                {
                    for (int fish = 0; fish < Fishing.Kinds; fish++)
                        yield return L10n.T("pond.caught", L10n.T("fish." + fish)) + " · " + L10n.T("fish.points", Fishing.Points[fish]);
                }
                else yield return Say(key);
            }
        }

        void ForgetFills()
        {
            _widest = null;
            _shownAs = null;
            _saidFor.Clear();
            _filledOnce.Clear();
            _room.Clear();
        }

        static Regex Template(string template) =>
            new Regex("^" + Regex.Replace(Regex.Escape(template), @"\\\{\d+}", "(?s:.+?)") + "$");

        readonly HashSet<Said> _filledOnce = new HashSet<Said>();

        List<KeyValuePair<Regex, Said>> _shownAs;
        readonly Dictionary<string, Said> _saidFor = new Dictionary<string, Said>();

        Said SaidBy(string path, string shown)
        {
            foreach (Said said in Sayings)
                if (said.At != null && said.At.IsMatch(path)) return said;
            if (string.IsNullOrEmpty(shown)) return null;
            if (_saidFor.TryGetValue(shown, out Said known)) return known;
            if (_shownAs == null)
            {
                int column = L10n.Code.StartsWith("en", System.StringComparison.Ordinal) ? 1 : 0;
                _shownAs = new List<KeyValuePair<Regex, Said>>();
                foreach (Said said in Sayings)
                    if (said.At == null)
                        foreach (string key in said.Keys)
                            _shownAs.Add(new KeyValuePair<Regex, Said>(Template(Strings()[key][column]), said));
            }
            Said found = null;
            foreach (KeyValuePair<Regex, Said> shownAs in _shownAs)
                if (shownAs.Key.IsMatch(shown)) { found = shownAs.Value; break; }
            _saidFor[shown] = found;
            return found;
        }

        static bool GroupsShow(Text text)
        {
            float alpha = 1f;
            foreach (CanvasGroup group in text.GetComponentsInParent<CanvasGroup>()) alpha *= group.alpha;
            return alpha > 0.01f;
        }

        Transform ViewOf(Text text)
        {
            Transform view = text.transform;
            while (view.parent != null && view.parent != Frame) view = view.parent;
            return view;
        }

        string Longest(Text text, Said said)
        {
            string was = text.text, best = was;
            float most = text.preferredHeight, widest = text.preferredWidth;
            foreach (string member in Members(said))
            {
                text.text = member;
                float tall = text.preferredHeight, wide = text.preferredWidth;
                if (tall > most + 0.5f || (tall > most - 0.5f && wide > widest))
                {
                    best = member;
                    most = Mathf.Max(most, tall);
                    widest = wide;
                }
            }
            text.text = was;
            return best;
        }

        System.Action<string> Filled(System.Action<string> measure)
        {
            return where =>
            {
                measure(where);
                var views = new List<Transform>();
                var fills = new Dictionary<Transform, List<KeyValuePair<Text, string>>>();
                foreach (Text text in root.GetComponentsInChildren<Text>(false))
                {
                    if (!GroupsShow(text) || CanvasScale(text.transform) < 0.05f) continue;
                    Said said = SaidBy(Path(text.transform), text.text);
                    if (said == null || (said.HiddenIn != null && where.Contains(said.HiddenIn))) continue;
                    _filledOnce.Add(said);
                    string longest = Longest(text, said);
                    if (longest == text.text) continue;
                    Transform view = ViewOf(text);
                    if (!fills.TryGetValue(view, out List<KeyValuePair<Text, string>> list))
                    {
                        fills[view] = list = new List<KeyValuePair<Text, string>>();
                        views.Add(view);
                    }
                    list.Add(new KeyValuePair<Text, string>(text, longest));
                }
                foreach (Transform view in views)
                {
                    List<KeyValuePair<Text, string>> list = fills[view];
                    var was = new string[list.Count];
                    var colours = new Color[list.Count];
                    try
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            Text text = list[i].Key;
                            was[i] = text.text;
                            colours[i] = text.color;
                            if (colours[i].a < 0.5f) text.color = new Color(colours[i].r, colours[i].g, colours[i].b, 1f);
                            text.text = list[i].Value;
                        }
                        LayoutRebuilder.ForceRebuildLayoutImmediate(Frame);
                        Canvas.ForceUpdateCanvases();
                        measure(where + " with " + view.name + FilledMark);
                    }
                    finally
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (was[i] == null) continue;
                            list[i].Key.text = was[i];
                            list[i].Key.color = colours[i];
                        }
                    }
                }
                if (views.Count == 0) return;
                LayoutRebuilder.ForceRebuildLayoutImmediate(Frame);
                Canvas.ForceUpdateCanvases();
            };
        }

        void LaterStates(System.Action<string> measure)
        {
            CloseCards();
            GameState s = runner.State;
            int season = s.Season;
            try
            {
                s.Season = 12;
                screen.Refresh();
                Step(4f);
                measure("garden at moon 12");
                Shown("photo mode at moon 12", measure, () => screen.EnterPhotoMode(), () => screen.ExitPhotoMode(), () => screen.PhotoMode);
                Card("recipe book at moon 12", measure, () => screen.Book.Open(runner.Defs, s), () => screen.Book.Close(), () => screen.Book.IsOpen);
                Shown("new moon moment 12", measure, () => screen.NewMoonMoment.Open(12, null), () => screen.NewMoonMoment.Tap(), () => screen.NewMoonMoment.IsOpen, 0.3f);
            }
            finally
            {
                s.Season = season;
                screen.Refresh();
                Step(0.4f);
            }
            System.Func<long> clock = runner.LocalClock;
            try
            {
                runner.LocalClock = () => runner.TodayNumber * 86400L + Trunk.OpenHours[1] * 3600L + 600L;
                Card("trunk open", measure, () => screen.OpenTrunk(), () => screen.TrunkCard.Close(), () => screen.TrunkCard.IsOpen && screen.TrunkCard.ShowsGoods);
            }
            finally
            {
                runner.LocalClock = clock;
            }
            s.GardenXp = System.Math.Max(s.GardenXp, Garden.XpForLevel(Rabbits.FavourFromLevel));
            screen.Refresh();
            Step(0.2f);
            screen.OpenSheet(3);
            Step(0.6f);
            Assert.IsTrue(Rabbits.LuckyCanPromise(s), "the lucky lanterns show");
            measure("rabbits with lucky lanterns");
            screen.CloseSheet();
            Step(0.6f);
            foreach (AlbumSet set in AlbumSets.All)
            {
                screen.Feel.Moment(AlbumBanner.SetTitle(set), L10n.T("album.set.banner.sub", L10n.Trade(set.Trade), RabbitGridView.Percent(AlbumSets.BonusPerSet)));
                Step(0.5f);
                measure("album set " + set.Trade + " " + set.Tier);
            }
            foreach (int milestone in AlbumSets.Milestones)
                foreach (string sub in new[] { L10n.T("album.milestone.frame"), L10n.T("album.milestone.hat.golden", 88), L10n.T("album.milestone.hat") })
                {
                    screen.Feel.Moment(L10n.T("album.milestone.title", milestone), sub);
                    Step(0.5f);
                    measure("album milestone " + milestone + " \"" + sub + "\"");
                }
            Step(4f);
            NoteStates(measure);
            LockedFirstWeek(measure);
        }

        void LockedFirstWeek(System.Action<string> measure)
        {
            GameState s = runner.State;
            long first = s.FirstDaySeen;
            bool closed = s.Newcomer.Closed;
            try
            {
                s.FirstDaySeen = runner.TodayNumber;
                s.Newcomer.Closed = false;
                screen.Refresh();
                Step(0.2f);
                screen.FirstWeek.Open();
                Step(0.4f);
                screen.FirstWeek.Select(Newcomer.Days);
                Step(0.1f);
                measure("first week on day 1 looking at day " + Newcomer.Days);
                screen.FirstWeek.Close();
                Step(0.2f);
            }
            finally
            {
                s.FirstDaySeen = first;
                s.Newcomer.Closed = closed;
                screen.Refresh();
                Step(0.2f);
            }
        }

        [Test]
        public void Every_Filled_Message_Names_A_String_That_Exists()
        {
            var missing = new List<string>();
            foreach (Said said in Sayings)
                foreach (string key in said.Keys)
                    foreach (string part in key.Split('\n', '|'))
                        if (!part.StartsWith("#") && !Strings().ContainsKey(part)) missing.Add(part);
            Assert.IsEmpty(missing, "filled keys with no string:\n" + string.Join("\n", missing));
        }

        List<string> NeverFilled() =>
            Sayings.Where(said => !_filledOnce.Contains(said)).Select(said => (said.At != null ? said.At + " " : "") + string.Join(", ", said.Keys)).ToList();

        static readonly System.Reflection.MethodInfo ScrollLate = typeof(ScrollRect).GetMethod("LateUpdate", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        void Frames(float seconds, float dt)
        {
            for (float t = 0f; t < seconds; t += dt)
            {
                screen.Advance(dt);
                Canvas.ForceUpdateCanvases();
                foreach (ScrollRect scroll in root.GetComponentsInChildren<ScrollRect>(false)) ScrollLate.Invoke(scroll, null);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(Frame);
            Canvas.ForceUpdateCanvases();
        }

        static T Nearest<T>(Transform from, System.Func<T, bool> pick) where T : Component
        {
            var queue = new Queue<Transform>();
            queue.Enqueue(from);
            while (queue.Count > 0)
            {
                Transform t = queue.Dequeue();
                if (!t.gameObject.activeInHierarchy) continue;
                T found = t.GetComponent<T>();
                if (found != null && pick(found)) return found;
                foreach (Transform child in t) queue.Enqueue(child);
            }
            return null;
        }

        void FullyShown(string what, Graphic graphic, List<string> wrong)
        {
            Rect whole = CanvasRect(graphic.rectTransform);
            Rect seen = Clip(graphic, whole);
            float hidden = Mathf.Max(Outside(whole, CanvasRect(Frame)), Mathf.Max(whole.height - seen.height, whole.width - seen.width));
            if (hidden > 2f) wrong.Add(what + " is cut or off the screen by " + Mathf.RoundToInt(hidden));
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("en", true, 1080f, 2400f)]
        public void Every_Scrolling_Card_Opens_At_Its_Top_With_Motion_On(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            GameState s = runner.State;
            IReadOnlyList<StationDef> defs = runner.Defs;
            long rabbit = s.Rabbits[0].Id;
            var cards = new List<(string name, string at, string title, System.Action open, System.Action close)>
            {
                ("profile", "Canvas/Profile", "Title", () => { screen.Shell.OpenPause(); Frames(0.6f, 1f / 60f); root.transform.Find("Canvas/Pause/Card/Profile").GetComponent<Button>().onClick.Invoke(); }, () => { screen.Profile.Close(); screen.Shell.Resume(); }),
                ("pause", "Canvas/Pause", "Heading", () => screen.Shell.OpenPause(), () => screen.Shell.Resume()),
                ("mail", "Canvas/Mail", "Title", () => { screen.Shell.OpenPause(); Frames(0.6f, 1f / 60f); root.transform.Find("Canvas/Pause/Card/Mail").GetComponent<Button>().onClick.Invoke(); }, () => { screen.Mail.Close(); screen.Shell.Resume(); }),
                ("income", "Canvas/Income", "Title", () => screen.Income.Open(defs, s, runner.Mods), () => screen.Income.Close()),
                ("intro list", "Canvas/Intros", "Title", () => screen.IntroList.Open(s), () => screen.IntroList.Close()),
                ("hat picker", "Canvas/Picker", "Title", () => screen.Picker.Open(s, rabbit, ItemSlot.Hat), () => screen.Picker.Close()),
                ("rabbit detail", "Canvas/RabbitSheet", "Name", () => screen.Detail.Open(defs, s, rabbit), () => screen.Detail.Close()),
                ("recipe book", "Canvas/RecipeBook", "Title", () => screen.Book.Open(defs, s), () => screen.Book.Close()),
                ("upgrade all", "Canvas/UpgradeAll", "Title", () => screen.UpgradeAll.Open(defs, s), () => screen.UpgradeAll.Close()),
                ("rabbit picker", "Canvas/WorkerPicker", "Title", () => screen.Workers.Open(defs, s, 0), () => screen.Workers.Close()),
                ("shop", "Canvas/Shop", "Title", () => screen.OpenShop(), () => screen.Shop.Close()),
            };
            var wrong = new List<string>();
            Motion.SetReduced(false);
            try
            {
                foreach (float dt in new[] { 1f / 30f, 1f / 60f, 1f / 155f })
                    foreach ((string name, string at, string titleName, System.Action open, System.Action close) in cards)
                    {
                        string where = name + " at 1/" + Mathf.RoundToInt(1f / dt) + " s";
                        open();
                        Frames(0.8f, dt);
                        Transform card = root.transform.Find(at);
                        Assert.IsNotNull(card, at);
                        Assert.IsTrue(card.gameObject.activeInHierarchy, where + " opens");
                        Text title = Nearest<Text>(card, t => t.name == titleName && !string.IsNullOrEmpty(t.text));
                        if (title == null) wrong.Add(where + ": no " + titleName + " text shows");
                        else FullyShown(where + ": " + Path(title.transform) + " \"" + title.text + "\"", title, wrong);
                        Button shut = Nearest<Button>(card, b => b.name == "Close" || b.name == "Resume");
                        if (shut != null && shut.targetGraphic != null) FullyShown(where + ": " + Path(shut.transform), shut.targetGraphic, wrong);
                        else if (name != "shop") wrong.Add(where + ": no close button shows");
                        close();
                        Frames(0.6f, dt);
                    }
            }
            finally
            {
                Motion.SetReduced(true);
            }
            Assert.IsEmpty(wrong, "cards whose top is not on screen once they open with motion on:\n" + string.Join("\n", wrong));
        }
    }
}
