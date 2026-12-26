using System.Collections.Generic;
using System.Linq;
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
        const string ApplePhoto = "/var/mobile/Containers/Data/Application/6F1D2C3B-8A4E-4B7D-9C2A-1E5F7A9B3D60/Documents/VuonTraTho/vuon-20281231-235959-12.png";
        const string AndroidPhoto = "/storage/emulated/0/Android/data/com.example.vuontra.moonrabbit/files/Pictures/VuonTraTho/vuon-20281231-235959-12.png";
        const int QuestsTab = 2, CharmsTab = 1;

        static readonly KeyValuePair<System.Text.RegularExpressions.Regex, string>[] PinnedAllowed =
        {
            new KeyValuePair<System.Text.RegularExpressions.Regex, string>(new System.Text.RegularExpressions.Regex(@"^Canvas/Garden/Canopy/(Bush|Shade|Tree)$"), "the garden's foreground leaves are scenery drawn in front of the stations on purpose and take no taps; the garden is a scene to pan, not a list of rows"),
            new KeyValuePair<System.Text.RegularExpressions.Regex, string>(new System.Text.RegularExpressions.Regex(@"^Canvas/Sheet/Panel/Rabbits/Content/Kinds season-\d+/Kind [^/]+/Name$"), "the album's three columns are 984 wide, as on main, so below a 1000 wide sheet the third column's seasonal note loses its last 10 to 20; tracked in #290"),
        };

        void PinnedOver(string where, SortedSet<string> found)
        {
            Graphic[] drawn = Frame.GetComponentsInChildren<Graphic>(false);
            var order = new Dictionary<Graphic, int>();
            for (int i = 0; i < drawn.Length; i++) order[drawn[i]] = i;
            foreach (ScrollRect scroll in Frame.GetComponentsInChildren<ScrollRect>(false))
            {
                if (!scroll.isActiveAndEnabled || scroll.content == null || CanvasScale(scroll.transform) < 0.05f) continue;
                RectTransform port = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
                Rect rows = CanvasRect(port);
                if (rows.width <= 2f || rows.height <= 2f) continue;
                int first = int.MaxValue;
                foreach (Graphic g in scroll.content.GetComponentsInChildren<Graphic>(false))
                    if (order.TryGetValue(g, out int at)) first = Mathf.Min(first, at);
                if (first == int.MaxValue) continue;
                if (!scroll.horizontal)
                    foreach (Text text in scroll.content.GetComponentsInChildren<Text>(false))
                    {
                        if (string.IsNullOrWhiteSpace(text.text) || !Visible(text) || CanvasScale(text.transform) < 0.05f || !Ink(text, out Rect ink)) continue;
                        float past = Mathf.Max(rows.xMin - ink.xMin, ink.xMax - rows.xMax);
                        string path = Path(text.transform);
                        if (past > 2f && !Allowed(PinnedAllowed, path) && reported.Add(path + " past the side of " + Path(port)))
                            found.Add(where + ": " + path + " \"" + text.text.Replace("\n", "⏎") + "\" runs past the side of " + Path(port) + " by " + Mathf.RoundToInt(past));
                    }
                Transform view = ViewRoot(port);
                foreach (Graphic g in view.GetComponentsInChildren<Graphic>(false))
                {
                    if (g.transform.IsChildOf(port) || g.transform.IsChildOf(scroll.content) || port.IsChildOf(g.transform) || !order.TryGetValue(g, out int at) || at < first) continue;
                    if (!Drawn(g) || CanvasScale(g.transform) < 0.05f || g is Text t && string.IsNullOrWhiteSpace(t.text)) continue;
                    string path = Path(g.transform);
                    if (Allowed(PinnedAllowed, path)) continue;
                    Rect over = Clip(g, CanvasRect(g.rectTransform));
                    float o = Overlap(over, rows);
                    if (o > 2f && reported.Add(path + " pinned over " + Path(port)))
                        found.Add(where + ": " + path + " stays put over the rows that scroll in " + Path(port) + " by " + Mathf.RoundToInt(o));
                }
            }
        }

        Transform ViewRoot(Transform t)
        {
            while (t.parent != null && t.parent != Frame) t = t.parent;
            return t;
        }

        void DataStates(System.Action<string> measure)
        {
            CloseCards();
            FirstWeekStates(measure);
            MailStates(measure);
            QuestStates(measure);
            ShopStates(measure);
            CharmStates(measure);
        }

        void FirstWeekStates(System.Action<string> measure)
        {
            GameState s = runner.State;
            long first = s.FirstDaySeen;
            double xp = s.GardenXp;
            int spots = s.RestSpots;
            bool closed = s.Newcomer.Closed;
            int needLevel = 1, needSpots = 0;
            for (int day = 1; day <= Newcomer.Days; day++)
                for (int slot = 0; slot < Newcomer.TasksPerDay; slot++)
                {
                    needLevel = Mathf.Max(needLevel, Newcomer.At(day, slot).NeedLevel);
                    needSpots = Mathf.Max(needSpots, Newcomer.At(day, slot).NeedRestSpots);
                }
            var states = new List<(string name, long first, double xp, int spots)>
            {
                ("with the tasks that are not open yet replaced", runner.TodayNumber - (Newcomer.Days - 1), 0d, 0),
                ("with every task open", runner.TodayNumber - (Newcomer.Days - 1), Garden.XpForLevel(needLevel), needSpots),
                ("on its first day", runner.TodayNumber, 0d, 0),
            };
            try
            {
                s.Newcomer.Closed = false;
                foreach ((string name, long firstDay, double gardenXp, int restSpots) in states)
                {
                    s.FirstDaySeen = firstDay;
                    s.GardenXp = gardenXp;
                    s.RestSpots = restSpots;
                    screen.Refresh();
                    Step(0.2f);
                    screen.FirstWeek.Open();
                    Step(0.4f);
                    Assert.IsTrue(screen.FirstWeek.IsOpen, "the first week opens " + name);
                    for (int day = 1; day <= Newcomer.Days; day++)
                    {
                        screen.FirstWeek.Select(day);
                        Step(0.1f);
                        measure("first week day " + day + " " + name);
                    }
                    screen.FirstWeek.Close();
                    Step(0.2f);
                }
            }
            finally
            {
                s.FirstDaySeen = first;
                s.GardenXp = xp;
                s.RestSpots = spots;
                s.Newcomer.Closed = closed;
                screen.Refresh();
                Step(0.2f);
            }
        }

        List<Letter> EveryLetter()
        {
            long today = runner.TodayNumber, day = today - 1;
            var big = new BigNum(888888888888888d);
            var letters = new List<Letter>
            {
                new Letter { Id = "data-makeup", Kind = LetterKind.MakeUp, Day = day },
                new Letter { Id = "data-newcomer", Kind = LetterKind.Newcomer, Day = day, GiftGolden = 888, GiftClovers = 88, GiftJars = MoonJars.Cap, GiftPurple = 8 },
                new Letter { Id = "data-moonpass-day", Kind = LetterKind.MoonPassDay, Day = day, PassDay = MoonPass.Days, PassDays = MoonPass.Days },
                new Letter { Id = "data-moonpass-renew", Kind = LetterKind.MoonPassRenew, Day = day, PassDay = MoonPass.Days },
                new Letter { Id = "data-fair-gone", Kind = LetterKind.FairEnd, Day = day, Fair = -1, Coins = big, FairCoins = 9999 },
            };
            foreach (Season season in System.Enum.GetValues(typeof(Season)))
                if (season != Season.None) letters.Add(new Letter { Id = "data-season-" + season, Kind = LetterKind.Season, Season = season, Day = day });
            for (int chest = 0; chest < QuestChests.Chests.Length; chest++)
                letters.Add(new Letter { Id = "data-chest-" + chest, Kind = LetterKind.WeekChest, Chest = chest, Day = day });
            long month = MonthPass.MonthOf(today);
            for (int m = 0; m < MonthPass.Months; m++)
                foreach (bool premium in new[] { false, true })
                    letters.Add(new Letter { Id = "data-month-" + m + (premium ? "-premium" : ""), Kind = LetterKind.MonthPass, Day = day, Month = month + m, Premium = premium, Tiers = (1 << MonthPass.Tiers) - 1, Coins = big });
            int year = Seasons.DateOf(today).Year;
            foreach (FairDef fair in Fairs.All)
                letters.Add(new Letter { Id = "data-fair-" + fair.Id, Kind = LetterKind.FairEnd, Day = day, Fair = Fairs.StartOf(fair, year), Coins = big, FairCoins = 9999 });
            return letters;
        }

        void MailStates(System.Action<string> measure)
        {
            GameState s = runner.State;
            var kept = new List<Letter>(s.Letters);
            List<Letter> letters = EveryLetter();
            try
            {
                for (int from = 0; from < letters.Count; from += Mailbox.MaxLetters)
                {
                    List<Letter> batch = letters.Skip(from).Take(Mailbox.MaxLetters).ToList();
                    s.Letters.Clear();
                    s.Letters.AddRange(batch);
                    screen.Shell.OpenPause();
                    Step(0.4f);
                    root.transform.Find("Canvas/Pause/Card/Mail").GetComponent<Button>().onClick.Invoke();
                    Step(0.6f);
                    Assert.IsTrue(screen.Mail.IsOpen, "the mailbox opens");
                    measure("mail with " + string.Join(", ", batch.Select(l => l.Id)));
                    foreach (Letter letter in batch)
                    {
                        screen.Mail.ShowClaimed(letter.Kind == LetterKind.MoonPassRenew ? L10n.T("mail.moonpass.read") : L10n.T("mail.claimed", MailView.GiftOf(letter)));
                        LayoutRebuilder.ForceRebuildLayoutImmediate(Frame);
                        Canvas.ForceUpdateCanvases();
                        measure("mail after claiming " + letter.Id);
                    }
                    screen.Mail.Close();
                    screen.Shell.Resume();
                    Step(0.4f);
                }
            }
            finally
            {
                s.Letters.Clear();
                s.Letters.AddRange(kept);
            }
        }

        long FirstDayOf(Season season)
        {
            long today = runner.TodayNumber;
            for (long day = today; day < today + 800; day++)
                if (Seasons.SeasonOf(day) == season) return day;
            Assert.Fail("no " + season + " day in the next 800 days");
            return today;
        }

        void QuestStates(System.Action<string> measure)
        {
            GameState s = runner.State;
            long seen = s.MaxDaySeen;
            System.Func<long> clock = runner.DayClock;
            try
            {
                foreach (Season season in System.Enum.GetValues(typeof(Season)))
                {
                    long day = FirstDayOf(season);
                    s.MaxDaySeen = day;
                    runner.DayClock = () => day;
                    screen.Refresh();
                    Step(0.2f);
                    screen.OpenSheet(QuestsTab);
                    Step(0.6f);
                    screen.DragSheet(screen.SheetFull);
                    screen.ReleaseSheet();
                    Step(0.6f);
                    int shown = runner.QuestDefs.Count(q => q.Season == season && Quests.IsAvailable(q, day));
                    if (season != Season.None) Assert.Greater(shown, 0, season + " has quests of its own");
                    measure("quests in " + (season == Season.None ? "no season" : season.ToString()));
                    screen.CloseSheet();
                    Step(0.6f);
                }
            }
            finally
            {
                s.MaxDaySeen = seen;
                runner.DayClock = clock;
                screen.Refresh();
                Step(0.2f);
            }
        }

        void InShop(string where, System.Action<string> measure)
        {
            screen.Refresh();
            Step(0.2f);
            CloseCards();
            screen.OpenShop();
            Step(0.6f);
            Assert.IsTrue(screen.Shop.IsOpen, where + ": the shop opens");
            measure(where);
            screen.Shop.Close();
            Step(0.4f);
        }

        void ShopStates(System.Action<string> measure)
        {
            GameState s = runner.State;
            long seen = s.MaxDaySeen, giftDay = s.GiftDay, bigDay = s.GiftBigDay, fairDone = s.Fair.Done;
            int streak = s.GiftStreak;
            bool bigGolden = s.GiftBigGolden, paid = Features.Monetization;
            System.Func<long> clock = runner.DayClock;
            var records = new List<OfferRecord>(s.OfferRecords);
            try
            {
                long today = runner.TodayNumber;
                for (int day = 1; day <= Shop.WeekDays; day++)
                {
                    s.GiftDay = today - 1;
                    s.GiftStreak = day - 1;
                    s.GiftBigDay = -1;
                    InShop("shop with day " + day + "'s gift waiting", measure);
                }
                s.GiftDay = today;
                foreach ((string name, bool claimedBig, bool golden) in new[] { ("an ordinary gift", false, false), ("the big gift's hat", true, false), ("the big gift as golden carrots", true, true) })
                {
                    s.GiftStreak = Shop.WeekDays;
                    s.GiftBigDay = claimedBig ? today : -1;
                    s.GiftBigGolden = golden;
                    InShop("shop after collecting " + name, measure);
                }
                int year = Seasons.DateOf(today).Year + 1;
                Features.Monetization = true;
                foreach (FairDef fair in Fairs.All)
                {
                    long day = Fairs.StartOf(fair, year) + 1;
                    s.MaxDaySeen = day;
                    runner.DayClock = () => day;
                    s.Fair.Done = -1;
                    Assert.IsTrue(runner.FairNow.HasValue, fair.Id + " is open on its second day");
                    InShop("shop on the " + fair.Id + " fair", measure);
                }
                foreach (OfferDef offer in Offers.All)
                {
                    s.OfferRecords.Clear();
                    s.OfferRecords.Add(new OfferRecord { Id = offer.Id, Start = runner.OfferNow, Shown = true });
                    Assert.IsNotNull(runner.LeadingOffer, offer.Id + " is on offer");
                    InShop("shop on a fair day offering " + offer.Id, measure);
                }
                s.Fair.Done = long.MaxValue;
                InShop("shop offering " + Offers.All[Offers.All.Length - 1].Id + " on no fair day", measure);
            }
            finally
            {
                s.MaxDaySeen = seen;
                runner.DayClock = clock;
                s.GiftDay = giftDay;
                s.GiftStreak = streak;
                s.GiftBigGolden = bigGolden;
                s.GiftBigDay = bigDay;
                s.Fair.Done = fairDone;
                s.OfferRecords.Clear();
                s.OfferRecords.AddRange(records);
                Features.Monetization = paid;
                screen.Refresh();
                Step(0.2f);
            }
        }

        void CharmStates(System.Action<string> measure)
        {
            GameState s = runner.State;
            int[] levels = (int[])s.UpgradeLevels.Clone();
            IReadOnlyList<UpgradeDef> upgrades = runner.UpgradeDefs;
            try
            {
                foreach ((string name, System.Func<UpgradeDef, int> level) in new (string, System.Func<UpgradeDef, int>)[] { ("unlearnt", u => 0), ("one level short of full", u => Mathf.Max(0, u.MaxLevel - 1)), ("full", u => u.MaxLevel) })
                {
                    for (int i = 0; i < upgrades.Count && i < s.UpgradeLevels.Length; i++) s.UpgradeLevels[i] = level(upgrades[i]);
                    screen.Refresh();
                    screen.OpenSheet(CharmsTab);
                    Step(0.6f);
                    measure("charms " + name);
                    screen.CloseSheet();
                    Step(0.6f);
                }
            }
            finally
            {
                System.Array.Copy(levels, s.UpgradeLevels, levels.Length);
                screen.Refresh();
                Step(0.2f);
            }
        }

        void NoteStates(System.Action<string> measure)
        {
            var picture = new Texture2D(16, 9);
            try
            {
                screen.EnterPhotoMode();
                Step(0.4f);
                foreach (string path in new[] { ApplePhoto, AndroidPhoto })
                {
                    screen.ReviewPhoto(path, picture);
                    Step(0.2f);
                    StringAssert.EndsWith(System.IO.Path.GetExtension(path), screen.PhotoNote, "the saved note keeps the end of the file name");
                    measure("photo saved at " + path);
                }
                screen.ExitPhotoMode();
                Step(0.4f);
            }
            finally
            {
                Object.DestroyImmediate(picture);
            }
            foreach (bool ok in new[] { true, false })
            {
                screen.SayDataDeleted(ok);
                Step(0.1f);
                measure(ok ? "data deleted" : "data deleted on the device only");
                Step(1f);
            }
            screen.Shell.OpenPause();
            Step(0.4f);
            root.transform.Find("Canvas/Pause/Card/Profile").GetComponent<Button>().onClick.Invoke();
            Step(0.6f);
            Assert.IsTrue(screen.Profile.IsOpen, "the profile opens");
            screen.Profile.Refresh(runner.Defs, runner.State, runner.Account, new CloudStatus { Available = true, HasLocalBackup = true, LocalBackupAt = 1861919999L });
            LayoutRebuilder.ForceRebuildLayoutImmediate(Frame);
            Canvas.ForceUpdateCanvases();
            measure("profile with a device backup");
            screen.Profile.Close();
            screen.Shell.Resume();
            Step(0.4f);
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", true, 1080f, 2400f)]
        [Category("Slow"), Timeout(900000)]
        public void Every_State_The_Game_Data_Makes_Fits_And_Covers_Nothing(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var found = new SortedSet<string>();
            DataStates(where => Scrolled(where, Filled(w =>
            {
                Cut(w, found);
                CoveredOrSpilling(w, found);
                PinnedOver(w, found);
            })));
            WriteRoom("data-" + locale + (large ? "-large-" : "-") + Mathf.RoundToInt(pixelsW) + "x" + Mathf.RoundToInt(pixelsH));
            Assert.IsEmpty(found, found.Count + " texts cut, covered or pinned over scrolling rows at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", found));
        }
    }
}
