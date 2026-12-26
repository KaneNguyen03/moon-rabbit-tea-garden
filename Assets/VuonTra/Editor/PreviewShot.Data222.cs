using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        const string LongAndroidPhoto = "/storage/emulated/0/Android/data/com.example.vuontra.moonrabbit/files/Pictures/VuonTraTho/vuon-20281231-235959-12.png";

        static void RenderData222(GameRunner runner, GardenScreen screen)
        {
            System.Func<long> clock = runner.DayClock;
            screen.Raining = () => false;
            bool reduced = Motion.Reduced, paid = Features.Monetization;
            try
            {
                foreach (Vector2Int frame in ViewFrames)
                    AtFrameSize(frame, () =>
                    {
                        foreach (KeyValuePair<string, bool> look in DataLooks)
                        {
                            L10n.SetLocale(look.Key);
                            UiKit.SetLargeText(look.Value);
                            DataScreens(runner, screen, "222d-" + frame.y + "-" + look.Key + (look.Value ? "-large-" : "-"));
                        }
                    });
            }
            finally
            {
                runner.DayClock = clock;
                Motion.Reduced = reduced;
                Features.Monetization = paid;
                UiKit.SetLargeText(false);
                L10n.SetLocale("vi");
            }
        }

        static readonly KeyValuePair<string, bool>[] DataLooks =
        {
            new KeyValuePair<string, bool>("vi", true),
            new KeyValuePair<string, bool>("en", true),
        };

        static long DataFirstDayOf(long from, Season season)
        {
            for (long day = from; day < from + 800; day++)
                if (Seasons.SeasonOf(day) == season) return day;
            return from;
        }

        static void DataFullSheet(GardenScreen screen, int tab)
        {
            screen.OpenSheet(tab);
            Step(screen, 0.6f);
            screen.DragSheet(screen.SheetFull);
            screen.ReleaseSheet();
            Step(screen, 0.6f);
        }

        static void DataScrollTo(GardenScreen screen, string questId)
        {
            RectTransform row = screen.GetComponentsInChildren<RectTransform>().FirstOrDefault(r => r.name == "Quest " + questId);
            ScrollRect scroll = row != null ? row.GetComponentInParent<ScrollRect>() : null;
            if (scroll == null) return;
            float y = -scroll.content.InverseTransformPoint(row.position).y;
            scroll.content.anchoredPosition = new Vector2(scroll.content.anchoredPosition.x, Mathf.Max(0f, y - 260f));
            scroll.velocity = Vector2.zero;
            Step(screen, 0.3f);
        }

        static void DataScreens(GameRunner runner, GardenScreen screen, string name)
        {
            long day = FairSaturday();
            runner.DayClock = () => day;
            FeelLaneGarden(runner, screen, day);
            Motion.Reduced = true;
            GameState s = runner.State;
            s.GardenXp = Garden.XpForLevel(12);
            s.HintSeen = false;
            screen.Refresh();
            Step(screen, 0.6f);
            if (screen.NewDishCard.IsOpen) screen.NewDishCard.Close();
            Step(screen, 0.4f);
            Capture(screen, name + "vuon-goi-y");

            var picture = new Texture2D(16, 9);
            screen.EnterPhotoMode();
            Step(screen, 0.4f);
            MethodInfo review = typeof(GardenScreen).GetMethod("ReviewPhoto", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(string), typeof(Texture2D) }, null)
                ?? typeof(GardenScreen).GetMethod("ShowPhoto", BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(string), typeof(Texture2D) }, null);
            review.Invoke(screen, new object[] { LongAndroidPhoto, picture });
            Step(screen, 0.3f);
            Capture(screen, name + "anh-da-luu");
            screen.ExitPhotoMode();
            Step(screen, 0.4f);
            Object.DestroyImmediate(picture);

            long first = s.FirstDaySeen;
            double xp = s.GardenXp;
            s.FirstDaySeen = runner.TodayNumber - (Newcomer.Days - 1);
            s.GardenXp = 0d;
            s.Newcomer.Closed = false;
            screen.Refresh();
            Step(screen, 0.2f);
            screen.FirstWeek.Open();
            Step(screen, 0.4f);
            int replaced = 0;
            for (int d = 1; d <= Newcomer.Days && replaced == 0; d++)
                for (int slot = 0; slot < Newcomer.TasksPerDay; slot++)
                    if (Newcomer.At(d, slot).NeedLevel > 1) { replaced = d; break; }
            foreach (int d in new[] { replaced, 6 }.Where(d => d > 0).Distinct())
            {
                screen.FirstWeek.Select(d);
                Step(screen, 0.2f);
                Capture(screen, name + "tuan-dau-ngay-" + d);
            }
            screen.FirstWeek.Close();
            Step(screen, 0.3f);
            s.FirstDaySeen = first;
            s.GardenXp = xp;

            var kept = new List<Letter>(s.Letters);
            s.Letters.Clear();
            int year = Seasons.DateOf(day).Year;
            foreach (FairDef fair in Fairs.All)
                s.Letters.Add(new Letter { Id = "shot-fair-" + fair.Id, Kind = LetterKind.FairEnd, Day = day - 1, Fair = Fairs.StartOf(fair, year), Coins = new BigNum(888888888888888d), FairCoins = 9999 });
            var month = new Letter { Id = "shot-month", Kind = LetterKind.MonthPass, Day = day - 1, Month = MonthPass.MonthOf(day), Premium = true, Tiers = (1 << MonthPass.Tiers) - 1, Coins = new BigNum(888888888888888d) };
            s.Letters.Add(month);
            screen.Shell.OpenPause();
            Step(screen, 0.4f);
            screen.transform.Find("Canvas/Pause/Card/Mail").GetComponent<Button>().onClick.Invoke();
            Step(screen, 0.6f);
            Capture(screen, name + "thu-hoi-cho");
            screen.Mail.ShowClaimed(L10n.T("mail.claimed", MailView.GiftOf(month)));
            Step(screen, 0.2f);
            Capture(screen, name + "thu-nhan-qua-thang");
            screen.Mail.Close();
            screen.Shell.Resume();
            Step(screen, 0.4f);
            s.Letters.Clear();
            s.Letters.AddRange(kept);

            long seen = s.MaxDaySeen;
            foreach (KeyValuePair<Season, string> season in new Dictionary<Season, string> { { Season.MidAutumn, "trung-thu" }, { Season.Tet, "tet" } })
            {
                long on = DataFirstDayOf(day, season.Key);
                s.MaxDaySeen = on;
                runner.DayClock = () => on;
                screen.Refresh();
                Step(screen, 0.2f);
                DataFullSheet(screen, 2);
                DataScrollTo(screen, runner.QuestDefs.First(q => q.Season == season.Key).Id);
                Capture(screen, name + "nhiem-vu-" + season.Value);
                screen.CloseSheet();
                Step(screen, 0.6f);
            }
            s.MaxDaySeen = seen;
            runner.DayClock = () => day;

            Features.Monetization = true;
            long today = runner.TodayNumber;
            s.Fair.Done = -1;
            s.OfferRecords.Clear();
            s.OfferRecords.Add(new OfferRecord { Id = Offers.All[0].Id, Start = runner.OfferNow, Shown = true });
            s.GiftDay = today - 1;
            s.GiftStreak = Shop.WeekDays - 1;
            s.GiftBigDay = -1;
            screen.Refresh();
            Step(screen, 0.2f);
            screen.OpenShop();
            Step(screen, 0.6f);
            Capture(screen, name + "cua-hang-hoi-cho");
            screen.Shop.Scroll.content.anchoredPosition = new Vector2(0f, 260f);
            screen.Shop.Scroll.velocity = Vector2.zero;
            Step(screen, 0.2f);
            Capture(screen, name + "cua-hang-hoi-cho-cuon");
            screen.Shop.Close();
            Step(screen, 0.4f);
            s.GiftDay = today;
            s.GiftStreak = Shop.WeekDays;
            s.GiftBigDay = today;
            s.GiftBigGolden = true;
            s.OfferRecords.Clear();
            screen.Refresh();
            Step(screen, 0.2f);
            screen.OpenShop();
            Step(screen, 0.6f);
            Capture(screen, name + "cua-hang-qua-ngay-7");
            screen.Shop.Close();
            Step(screen, 0.4f);
            Features.Monetization = false;

            for (int i = 0; i < s.UpgradeLevels.Length; i++) s.UpgradeLevels[i] = 0;
            screen.Refresh();
            DataFullSheet(screen, 1);
            Capture(screen, name + "bua");
            screen.CloseSheet();
            Step(screen, 0.6f);
            screen.Refresh();
            Step(screen, 0.4f);
        }
    }
}
