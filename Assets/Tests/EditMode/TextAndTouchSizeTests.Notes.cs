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
        sealed class Note
        {
            public readonly string Name;
            public readonly Regex At;
            public readonly System.Func<IEnumerable<string>> Strings;
            public System.Action<List<Text>, string> Show;
            public System.Action Before, After;
            public Regex Also;

            public Note(string name, string at, System.Func<IEnumerable<string>> strings)
            {
                Name = name;
                At = new Regex(at);
                Strings = strings;
            }
        }

        static void SetAll(List<Text> texts, string value)
        {
            foreach (Text text in texts) text.text = value;
        }

        static IEnumerable<string> Keyed(params string[] keys) => keys.Select(key => L10n.T(key));

        IEnumerable<string> TrunkNotes()
        {
            foreach (ItemDef def in runner.ItemDefs)
                if (def.Slot == ItemSlot.Hat && def.Price > 0)
                    yield return GardenScreen.TrunkNote(new TrunkBuy { Ok = true, Offer = new TrunkOffer { Kind = TrunkKind.Hat, Id = def.Id }, Hat = new Item { DefId = def.Id, Slot = ItemSlot.Hat } });
            for (int jars = 0; jars <= Trunk.JarsAmount; jars++)
                yield return GardenScreen.TrunkNote(new TrunkBuy { Ok = true, Offer = new TrunkOffer { Kind = TrunkKind.Jars, Amount = Trunk.JarsAmount }, Jars = jars, JarClovers = Trunk.JarsAmount - jars });
            foreach (TrunkKind kind in new[] { TrunkKind.Clovers, TrunkKind.Lantern, TrunkKind.GoldenCall, TrunkKind.SeasonRabbit })
            {
                TrunkStock stock = Trunk.Stock.First(st => st.Kind == kind);
                yield return GardenScreen.TrunkNote(new TrunkBuy { Ok = true, Offer = new TrunkOffer { Kind = kind, Amount = stock.Amount } });
            }
        }

        IEnumerable<string> FirstWeekNotes()
        {
            for (int day = 1; day <= Newcomer.Days; day++)
            {
                int clovers = Newcomer.TaskClovers[day - 1], golden = Newcomer.TaskGolden[day - 1];
                string paid = L10n.T("newcomer.carrots", Widest) + (clovers > 0 ? " · " + L10n.T("mail.clovers", clovers) : "") + (golden > 0 ? " · " + L10n.T("mail.golden", golden) : "");
                yield return L10n.T("mail.claimed", paid);
                yield return L10n.T("mail.claimed", paid + " + " + NewcomerView.DayGiftOf(day));
            }
        }

        IEnumerable<string> PhotoThanks()
        {
            foreach (string name in runner.Catalog.RabbitNames.Concat(new[] { new string('W', Rabbits.MaxNameLength) }))
                yield return L10n.T("photo.ask.paid", name, Widest);
        }

        IEnumerable<string> MailNotes()
        {
            long today = runner.TodayNumber;
            var coins = new BigNum(888888888888888d);
            yield return L10n.T("mail.claimed", MailView.GiftOf(new Letter { Kind = LetterKind.MonthPass, Day = today, Month = MonthPass.MonthOf(today), Premium = true, Tiers = (1 << MonthPass.Tiers) - 1, Coins = coins }));
            yield return L10n.T("mail.claimed", MailView.GiftOf(new Letter { Kind = LetterKind.MonthPass, Day = today, Month = MonthPass.MonthOf(today), Tiers = (1 << MonthPass.Tiers) - 1, Coins = coins }));
            foreach (FairDef fair in Fairs.All)
                yield return L10n.T("mail.claimed", MailView.GiftOf(new Letter { Kind = LetterKind.FairEnd, Day = today, Fair = Fairs.StartOf(fair, Seasons.DateOf(today).Year), Coins = coins, FairCoins = 9999 }));
            yield return L10n.T("mail.claimed", MailView.GiftOf(new Letter { Kind = LetterKind.MakeUp, Day = today, Coins = coins }));
            yield return L10n.T("mail.moonpass.read");
        }

        IEnumerable<Note> Notes()
        {
            GameState s = runner.State;
            int golden = s.GoldenCarrots;
            int[] fish = (int[])s.Fish.Clone();
            yield return new Note("after a trunk purchase", @"^Canvas/TrunkCard/Card/Have/Note$", TrunkNotes)
            {
                Also = new Regex(@"^Canvas/TrunkCard/Card/Have/Text$"),
                Before = () => s.GoldenCarrots = 99999,
                Show = (texts, value) => screen.TrunkCard.ShowNote(value),
                After = () => { screen.TrunkCard.ShowNote(""); s.GoldenCarrots = golden; },
            };
            yield return new Note("feeding a rabbit", @"^Canvas/RabbitSheet/.*/Feed/.*Points$", () => Fishing.Points.Select(points => L10n.T("feed.points", points)))
            {
                Before = () =>
                {
                    for (int i = 0; i < s.Fish.Length; i++) s.Fish[i] = 9;
                    screen.Detail.Open(runner.Defs, s, s.Rabbits[0].Id);
                    Step(0.2f);
                },
                After = () =>
                {
                    screen.Detail.Close();
                    System.Array.Copy(fish, s.Fish, fish.Length);
                    Step(0.2f);
                },
            };
            yield return new Note("a photo a rabbit asked for", @"^Canvas/PhotoReview/Card/Ask$", PhotoThanks);
            yield return new Note("collecting a first-week task", @"^Canvas/NewcomerSheet/Card/Note$", FirstWeekNotes) { Show = (texts, value) => screen.FirstWeek.ShowClaimed(value) };
            yield return new Note("collecting a welcome-back day", @"^Canvas/WelcomeBackCard/Card/Note$", () => Enumerable.Range(1, WelcomeBack.Days).Select(day => L10n.T("mail.claimed", WelcomeBackView.DayGiftOf(day))))
            {
                Show = (texts, value) => screen.WelcomeCard.ShowClaimed(value),
            };
            yield return new Note("claiming a letter", @"^Canvas/Mail/Card/Note$", MailNotes) { Show = (texts, value) => screen.Mail.ShowClaimed(value) };
            yield return new Note("redeeming a gift code", @"^Canvas/Profile/(.*/)?GiftNote$", () => Keyed("gift.invalid", "gift.expired", "gift.used"));
            yield return new Note("the shop's ad button", @"^Canvas/Shop/(.*/)?Ad/Text$", () => Keyed("ad.shop", "ad.shop.now", "ad.busy"));
            yield return new Note("the away card's ad button", @"^Canvas/(?!Shop/).*/Ad/Text$", () => Keyed("ad.away", "ad.away.now", "ad.busy"));
            yield return new Note("a mini game's extra round button", @"/ExtraRound/Text$", () => Keyed("ad.round", "ad.round.now", "ad.busy"));
            yield return new Note("the overnight stories heading", @"/Stories/Head$", () => Keyed("overnight.title"));
            yield return new Note("an empty mailbox", @"^Canvas/Mail/Card/Empty$", () => Keyed("mail.empty"));
            yield return new Note("the month pass tier numbers", @"/Numbers/N\d+$", () => Enumerable.Range(1, MonthPass.Tiers).Select(tier => tier.ToString()));
            yield return new Note("the review card's code note", @"^Canvas/Review/(.*/)?Feedback/Note$", () => new[] { L10n.T("review.feedback.note", Profile.CodePrefix + new string('W', Profile.CodeLength)) });
            yield return new Note("the title tagline", @"^Canvas/Title/Tagline$", () => Keyed("title.tagline"));
        }

        List<Text> TextsAt(Regex at) => root.GetComponentsInChildren<Text>(true).Where(text => at.IsMatch(Path(text.transform))).ToList();

        List<GameObject> Reveal(IEnumerable<Text> texts)
        {
            var turned = new List<GameObject>();
            foreach (Text text in texts)
                for (Transform t = text.transform; t != null && t != Frame; t = t.parent)
                    if (!t.gameObject.activeSelf)
                    {
                        t.gameObject.SetActive(true);
                        turned.Add(t.gameObject);
                    }
            return turned;
        }

        static string Fault(Text text)
        {
            Rect r = text.rectTransform.rect;
            string box = Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height);
            if (r.width <= 0f || r.height <= 0f) return "has no box";
            if (text.horizontalOverflow == HorizontalWrapMode.Overflow && !text.resizeTextForBestFit && text.preferredWidth > r.width + 1f)
                return "wide " + Mathf.RoundToInt(text.preferredWidth) + ">" + Mathf.RoundToInt(r.width);
            if (LosesLines(text)) return "truncates lines in " + box;
            if (NothingShows(text)) return "cut to nothing in " + box;
            if (TextFit.Height(text) > r.height + 1f) return "tall " + Mathf.RoundToInt(TextFit.Height(text)) + ">" + Mathf.RoundToInt(r.height);
            if (BreaksWord(text, out string piece)) return "breaks the word \"" + piece + "\" in " + box;
            return null;
        }

        void MeasureNote(Note note, SortedSet<string> found, List<string> missing)
        {
            note.Before?.Invoke();
            List<Text> texts = TextsAt(note.At);
            List<Text> also = note.Also != null ? TextsAt(note.Also) : new List<Text>();
            if (texts.Count == 0)
            {
                missing.Add(note.Name + " (" + note.At + ")");
                note.After?.Invoke();
                return;
            }
            string[] was = texts.Select(text => text.text).ToArray();
            List<GameObject> turned = Reveal(texts.Concat(also));
            try
            {
                foreach (string value in note.Strings())
                {
                    (note.Show ?? SetAll)(texts, value);
                    Canvas.ForceUpdateCanvases();
                    foreach (Text text in texts.Concat(also))
                    {
                        if (string.IsNullOrEmpty(text.text)) continue;
                        string path = Path(text.transform);
                        Room(note.Name, path, text, text.rectTransform.rect);
                        string fault = Fault(text);
                        if (fault != null) found.Add(note.Name + ": " + path + " " + fault + " \"" + text.text.Replace("\n", "⏎") + "\"");
                    }
                }
            }
            finally
            {
                for (int i = 0; i < texts.Count; i++) texts[i].text = was[i];
                for (int i = turned.Count - 1; i >= 0; i--) turned[i].SetActive(false);
                note.After?.Invoke();
            }
        }

        void TrunkArtClearOfNames(SortedSet<string> found)
        {
            string hat = runner.ItemDefs.First(def => def.Slot == ItemSlot.Hat && def.Price > 0).Id;
            string kind = RabbitKinds.Seasonal().First().Id;
            var offers = new[]
            {
                new TrunkOffer { Kind = TrunkKind.Jars, Code = "jars", Id = "jars", Amount = Trunk.JarsAmount, Price = Trunk.JarsPrice, FullPrice = Trunk.JarsPrice },
                new TrunkOffer { Kind = TrunkKind.Clovers, Code = "clovers", Id = "clovers", Amount = Trunk.CloversAmount, Price = Trunk.CloversPrice, FullPrice = Trunk.CloversPrice },
                new TrunkOffer { Kind = TrunkKind.Lantern, Code = "lantern:0", Id = "lantern:0", Price = Trunk.LanternPrice, FullPrice = Trunk.LanternPrice },
                new TrunkOffer { Kind = TrunkKind.GoldenCall, Code = "golden", Id = "golden", Amount = Trunk.GoldenCallAmount, Price = Trunk.GoldenCallPrice, FullPrice = Trunk.GoldenCallPrice },
                new TrunkOffer { Kind = TrunkKind.Hat, Code = "hat:" + hat, Id = hat, Price = 60, FullPrice = 60 },
                new TrunkOffer { Kind = TrunkKind.SeasonRabbit, Code = "kind:" + kind, Id = kind, Price = Trunk.RabbitPrice, FullPrice = Trunk.RabbitPrice },
            };
            for (int from = 0; from < offers.Length; from += Trunk.Shown)
            {
                TrunkOffer[] shown = offers.Skip(from).Take(Trunk.Shown).ToArray();
                for (int i = 0; i < shown.Length; i++) shown[i].Slot = i;
                screen.TrunkCard.Open(new TrunkShelf { Open = true, CloseHour = 13, NextHour = 19, Offers = shown });
                Step(0.3f);
                for (int i = 0; i < shown.Length; i++)
                {
                    RectTransform tile = screen.TrunkCard.TileOf(i);
                    Rect name = CanvasRect((RectTransform)tile.Find("Name"));
                    foreach (Image art in tile.Find("IconHolder").GetComponentsInChildren<Image>())
                    {
                        if (art.name == "Glow" || art.name == "Halo" || art.color.a < 0.05f) continue;
                        float overlap = name.yMax - CanvasRect(art.rectTransform).yMin;
                        if (overlap > 1f) found.Add("trunk " + shown[i].Kind + ": " + Path(art.transform) + " sits " + Mathf.RoundToInt(overlap) + " into its name");
                    }
                }
                screen.TrunkCard.Close();
                Step(0.2f);
            }
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", true, 1080f, 2400f)]
        [Timeout(600000)]
        public void Every_Note_After_An_Action_And_Every_Rare_Text_Fits_Its_Longest_String(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var found = new SortedSet<string>();
            var missing = new List<string>();
            foreach (Note note in Notes()) MeasureNote(note, found, missing);
            TrunkArtClearOfNames(found);
            WriteRoom("notes-" + locale + (large ? "-large-" : "-") + Mathf.RoundToInt(pixelsW) + "x" + Mathf.RoundToInt(pixelsH));
            Assert.IsEmpty(missing, "these texts were not found to measure");
            Assert.IsEmpty(found, found.Count + " texts cut or art over a name at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", found));
        }
    }
}
