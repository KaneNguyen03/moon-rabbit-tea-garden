using System.Collections.Generic;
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
        static readonly KeyValuePair<string, bool>[] CompareLooks =
        {
            new KeyValuePair<string, bool>("vi", false),
            new KeyValuePair<string, bool>("en", true),
        };

        static void RenderCompare222(GameRunner runner, GardenScreen screen)
        {
            System.Func<long> clock = runner.DayClock;
            long day = GiftCodes.Day(2026, 11, 28), fair = FairSaturday();
            screen.Raining = () => false;
            bool reduced = Motion.Reduced, paid = Features.Monetization;
            try
            {
                AtFrameSize(new Vector2Int(1080, 2400), () =>
                {
                    foreach (KeyValuePair<string, bool> look in CompareLooks)
                    {
                        L10n.SetLocale(look.Key);
                        UiKit.SetLargeText(look.Value);
                        runner.DayClock = () => day;
                        CompareScreens(runner, screen, day, fair, "222c-" + look.Key + (look.Value ? "-large-" : "-"));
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

        static void CompareScreens(GameRunner runner, GardenScreen screen, long day, long fair, string name)
        {
            FeelLaneGarden(runner, screen, day);
            GameState s = runner.State;
            s.Coins = new BigNum(123456789);
            s.Clovers = 7;
            s.GoldenCarrots = 12;
            Rabbits.Assign(s, Rabbits.Arrive(s, 3, "Thỏ Tím Rất Dài Tên", 0.5).Id, 0);
            s.PassMonth = MonthPass.MonthOf(day);
            s.PassPoints = 12 * MonthPass.PointsPerTier;
            Mailbox.Compensate(s, day);
            Mailbox.Send(s, new Letter { Id = "season-MidAutumn-2026", Kind = LetterKind.Season, Season = Season.MidAutumn, Day = day - 29 });
            Mailbox.Send(s, new Letter { Id = "makeup-old", Kind = LetterKind.MakeUp, Day = day - 2 });
            Motion.Reduced = true;
            screen.Refresh();
            Step(screen, 0.6f);
            IReadOnlyList<StationDef> defs = runner.Defs;
            long rabbit = s.Rabbits[s.Rabbits.Count - 1].Id;
            Pages(screen, name + "vuon");
            screen.FocusStation(0);
            Step(screen, 0.6f);
            Pages(screen, name + "tram");
            screen.SelectStation(-1);
            for (int tab = 0; tab < 4; tab++)
            {
                screen.OpenSheet(tab);
                Step(screen, 0.6f);
                Pages(screen, name + "tab" + tab);
            }
            screen.ShowRabbitAlbum(true);
            Step(screen, 0.4f);
            Pages(screen, name + "so-tho");
            screen.ShowRabbitAlbum(false);
            screen.CloseSheet();
            Step(screen, 0.6f);
            screen.OpenShop();
            Step(screen, 0.6f);
            Pages(screen, name + "tiem");
            screen.Shop.Close();
            screen.OpenFishing();
            Step(screen, 0.6f);
            Pages(screen, name + "cau-ca");
            screen.FishingCard.Close();
            screen.ShowAway(new BigNum(4567), 3600d * 5d);
            Step(screen, 0.6f);
            Pages(screen, name + "vang-nha");
            screen.AwayCard.Close();
            Step(screen, 0.6f);
            screen.FirstWeek.Open();
            Step(screen, 0.6f);
            Pages(screen, name + "tuan-dau");
            screen.FirstWeek.Close();
            screen.Income.Open(defs, s, runner.Mods);
            Step(screen, 0.6f);
            Pages(screen, name + "thu-nhap");
            screen.Income.Close();
            Step(screen, 0.4f);
            screen.Shell.OpenPause();
            Step(screen, 0.6f);
            Pages(screen, name + "tam-nghi");
            screen.transform.Find("Canvas/Pause/Card/Mail").GetComponent<Button>().onClick.Invoke();
            Step(screen, 0.6f);
            Pages(screen, name + "thu");
            screen.Mail.Close();
            screen.Shell.Resume();
            Step(screen, 0.4f);
            CompareCard(screen, name + "nang-het", () => screen.UpgradeAll.Open(defs, s), () => screen.UpgradeAll.Close());
            CompareCard(screen, name + "chon-tho", () => screen.Workers.Open(defs, s, 0), () => screen.Workers.Close());
            CompareCard(screen, name + "the-tho", () => screen.Detail.Open(defs, s, rabbit), () => screen.Detail.Close());
            CompareCard(screen, name + "chon-mu", () => screen.Picker.Open(s, rabbit, ItemSlot.Hat), () => screen.Picker.Close());
            CompareCard(screen, name + "doi-ten", () => screen.Rename.Open(s, rabbit), () => screen.Rename.Close());
            CompareCard(screen, name + "trang-moi", () => screen.NewMoonCard.Open(defs, s), () => screen.NewMoonCard.Close());
            CompareCard(screen, name + "trang-tri", () => screen.OpenDecorSpot(0), () => screen.DecorCard.Close());
            CompareCard(screen, name + "gioi-thieu", () => screen.IntroList.Open(s), () => screen.IntroList.Close());
            CompareCard(screen, name + "danh-gia", () => screen.ReviewCard.Open("VT-121PREV"), () => screen.ReviewCard.Close());
            CompareCard(screen, name + "so-mon", () => screen.Book.Open(defs, s), () => screen.Book.Close());
            CompareCard(screen, name + "mon-moi", () => screen.NewDishCard.Open(runner.Catalog.Stations[0], 0, 2), () => screen.NewDishCard.Close());
            CompareCard(screen, name + "ruong", () => screen.OpenTrunk(), () => screen.TrunkCard.Close());
            CompareCard(screen, name + "be-ca", () => screen.OpenTank(), () => screen.TankSheet.Close());
            CompareCard(screen, name + "bo-be", () => screen.TankCard.Open(s), () => screen.TankCard.Close());
            Features.Monetization = true;
            CompareCard(screen, name + "uu-dai", () => screen.OpenOffer(Offers.All[0]), () => screen.OfferCard.Close());
            CompareCard(screen, name + "goi-vang", () => screen.GoldenPacks.Open(runner.Store), () => screen.GoldenPacks.Close());
            Features.Monetization = false;
            CompareCard(screen, name + "loai-thang", () => screen.KindChooser.Open(MonthPass.MonthOf(day), null), () => screen.KindChooser.Close());
            s.Order = new Order { Id = 1, Guest = RabbitKinds.All[0].Id, Left = 40, RewardSeconds = Orders.RewardSeconds };
            s.Order.Lines.Add(new OrderLine { Station = 0, Count = 3 });
            s.Order.Lines.Add(new OrderLine { Station = 1, Count = 12 });
            screen.Refresh();
            Step(screen, 0.2f);
            CompareCard(screen, name + "don-hang", () => screen.OpenOrder(), () => screen.OrderCard.Close());
            runner.DayClock = () => fair;
            Fairs.Roll(defs, s, Modifiers.None, fair);
            s.Fair.Coins = 1265;
            screen.Refresh();
            Step(screen, 0.2f);
            CompareClose(screen);
            CompareCard(screen, name + "hoi-cho", () => screen.OpenFair(), () => screen.FairCard.Close());
            s.Newcomer.Closed = true;
            s.WelcomeBack.StartDay = fair;
            s.WelcomeBack.AwayDays = 15;
            s.WelcomeBack.CardSeen = true;
            screen.Refresh();
            Step(screen, 0.2f);
            CompareClose(screen);
            CompareCard(screen, name + "quay-lai", () => screen.WelcomeCard.Open(), () => screen.WelcomeCard.Close());
        }

        static void CompareClose(GardenScreen screen)
        {
            if (screen.FairCard.IsOpen) screen.FairCard.Close();
            if (screen.WelcomeCard.IsOpen) screen.WelcomeCard.Close();
            if (screen.NewDishCard.IsOpen) screen.NewDishCard.Close();
            if (screen.OfferCard.IsOpen) screen.OfferCard.Close();
            Step(screen, 0.2f);
        }

        static void CompareCard(GardenScreen screen, string name, System.Action open, System.Action close)
        {
            open();
            Step(screen, 0.6f);
            Pages(screen, name);
            close();
            Step(screen, 0.4f);
        }

        static void Pages(GardenScreen screen, string name)
        {
            Canvas.ForceUpdateCanvases();
            Capture(screen, name);
            var scrolls = new List<ScrollRect>();
            foreach (ScrollRect scroll in screen.GetComponentsInChildren<ScrollRect>(false))
                if (scroll.vertical && scroll.content != null && scroll.transform.lossyScale.y > 0.0001f) scrolls.Add(scroll);
            int which = 0;
            foreach (ScrollRect scroll in scrolls)
            {
                RectTransform view = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
                float spare = scroll.content.rect.height - view.rect.height;
                if (spare <= 1f) continue;
                which++;
                int pages = Mathf.Min(12, Mathf.CeilToInt(spare / Mathf.Max(1f, view.rect.height * 0.8f)));
                for (int page = 1; page <= pages; page++)
                {
                    scroll.verticalNormalizedPosition = 1f - (float)page / pages;
                    scroll.velocity = Vector2.zero;
                    Step(screen, 0.1f);
                    Canvas.ForceUpdateCanvases();
                    Capture(screen, name + "-c" + which + "-p" + page);
                }
                scroll.verticalNormalizedPosition = 1f;
                scroll.velocity = Vector2.zero;
                Step(screen, 0.1f);
            }
        }
    }
}
