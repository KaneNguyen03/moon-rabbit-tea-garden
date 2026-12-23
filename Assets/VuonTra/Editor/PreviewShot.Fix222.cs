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
        static void RenderFix222(GameRunner runner, GardenScreen screen)
        {
            System.Func<long> clock = runner.DayClock;
            long day = FairSaturday();
            screen.Raining = () => false;
            bool reduced = Motion.Reduced;
            try
            {
                foreach (UnityEngine.Vector2Int frame in ViewFrames)
                    AtFrameSize(frame, () =>
                    {
                        foreach (System.Collections.Generic.KeyValuePair<string, bool> look in CompareLooks)
                        {
                            L10n.SetLocale(look.Key);
                            UiKit.SetLargeText(look.Value);
                            runner.DayClock = () => day;
                            FixScreens(runner, screen, day, "222f-" + frame.y + "-" + look.Key + (look.Value ? "-large-" : "-"));
                        }
                    });
            }
            finally
            {
                runner.DayClock = clock;
                Motion.Reduced = reduced;
                UiKit.SetLargeText(false);
                L10n.SetLocale("vi");
            }
        }

        static void FixText(GardenScreen screen, string path, string text) => screen.transform.Find(path).GetComponent<Text>().text = text;

        static void FixPress(GardenScreen screen, string path) => screen.transform.Find(path).GetComponent<Button>().onClick.Invoke();

        static void FixScreens(GameRunner runner, GardenScreen screen, long day, string name)
        {
            FeelLaneGarden(runner, screen, day);
            Motion.Reduced = true;
            GameState s = runner.State;
            s.GardenXp = Garden.XpForLevel(12);
            s.Season = 12;
            s.GoldenCarrots = 999;
            s.MoonJars = MoonJars.Cap;
            s.Profile.GardenName = "Vườn Trà Thỏ Mây";
            s.Profile.Code = "THO-WMWMWM";
            screen.Refresh();
            Step(screen, 4f);
            if (screen.NewDishCard.IsOpen) screen.NewDishCard.Close();

            screen.Shell.OpenPause();
            Step(screen, 0.4f);
            FixPress(screen, "Canvas/Pause/Card/Reset");
            Step(screen, 0.2f);
            Capture(screen, name + "tam-nghi-xoa");
            FixPress(screen, "Canvas/Pause/Card/Profile");
            Step(screen, 0.6f);
            screen.Profile.GiftInput.text = "SAI-MA-QUA";
            FixPress(screen, "Canvas/Profile/View/Card/Redeem");
            Step(screen, 0.3f);
            Capture(screen, name + "ho-so-ma-sai");
            screen.Profile.Close();
            screen.Shell.Resume();
            Step(screen, 0.4f);

            screen.EnterPhotoMode();
            Step(screen, 0.6f);
            Capture(screen, name + "chup-anh-trang-12");
            screen.ExitPhotoMode();
            Step(screen, 0.4f);

            screen.OpenShop();
            Step(screen, 0.6f);
            var hats = (UnityEngine.RectTransform)screen.transform.Find("Canvas/Shop/Card/Body/Rows/Hats");
            screen.Shop.Scroll.content.anchoredPosition = new UnityEngine.Vector2(0f, UnityEngine.Mathf.Max(0f, -hats.anchoredPosition.y - 120f));
            screen.Shop.Scroll.velocity = UnityEngine.Vector2.zero;
            Step(screen, 0.2f);
            FixPress(screen, "Canvas/Shop/Card/Body/Rows/Hats/Row/Hat hat-mu-len");
            Step(screen, 0.2f);
            Capture(screen, name + "cua-hang-mua");
            screen.Shop.Close();
            Step(screen, 0.4f);

            screen.Income.Open(runner.Defs, s, runner.Mods);
            Step(screen, 0.6f);
            Capture(screen, name + "thu-nhap-hu");
            screen.Income.Close();
            Step(screen, 0.4f);

            screen.Book.Open(runner.Defs, s);
            Step(screen, 0.6f);
            Capture(screen, name + "so-cong-thuc");
            screen.Book.Close();
            Step(screen, 0.4f);

            screen.OpenSheet(3);
            Step(screen, 0.6f);
            Capture(screen, name + "tho-may-man");
            screen.CloseSheet();
            Step(screen, 0.6f);

            bool paid = Features.Monetization;
            Features.Monetization = true;
            try
            {
                screen.GoldenPacks.Open(runner.Store);
                Step(screen, 0.6f);
                FixText(screen, "Canvas/GoldenPacks/Card/Status", L10n.T("moonpass.paid", MoonPass.GoldenNow, MoonPass.Days));
                Step(screen, 0.1f);
                Capture(screen, name + "goi-vang-xong");
                screen.GoldenPacks.Close();
                Step(screen, 0.4f);
                screen.OpenOffer(Offers.All[0]);
                Step(screen, 0.6f);
                FixText(screen, "Canvas/Offer/Card/Status", L10n.T("offer.pending"));
                Step(screen, 0.1f);
                Capture(screen, name + "uu-dai-cho");
                screen.OfferCard.Close();
                Step(screen, 0.4f);
            }
            finally
            {
                Features.Monetization = paid;
            }

            screen.NewMoonCard.Open(runner.Defs, s);
            Step(screen, 0.6f);
            FixText(screen, "Canvas/NewMoon/Card/Begin/Face/Text", L10n.T("newmoon.armed", NewMoon.MaxSeasons));
            Step(screen, 0.1f);
            Capture(screen, name + "trang-moi-bat-dau");
            screen.NewMoonCard.Close();
            Step(screen, 0.4f);

            screen.OpenPounding();
            Step(screen, 0.4f);
            for (float t = 0f; t < Pounding.Beats * 1.5f; t += 0.1f) screen.Advance(0.1f);
            Step(screen, 1.5f);
            FixText(screen, "Canvas/Pound/Result/Card/Extra", L10n.T("pound.helper.bonus") + "\n" + L10n.T("pound.clover") + "\n" + L10n.T("pound.golden"));
            Step(screen, 0.1f);
            Capture(screen, name + "gia-ket-qua-them");
            screen.Pound.Close();
            Step(screen, 0.4f);

            screen.OpenFireflies();
            Step(screen, 0.4f);
            for (float t = 0f; t < (float)Fireflies.Seconds + 2f; t += 0.1f) screen.Advance(0.1f);
            Step(screen, 1.5f);
            FixText(screen, "Canvas/Fireflies/Result/Card/Extra", L10n.T("fireflies.clovers", Fireflies.CloversMost) + "\n" + L10n.T("fireflies.goldenCarrot") + "\n" + L10n.T("fireflies.jar"));
            Step(screen, 0.1f);
            Capture(screen, name + "dom-dom-ket-qua-them");
            screen.Jar.Close();
            Step(screen, 0.4f);
            s.Season = 0;
            screen.Refresh();
            Step(screen, 0.4f);
        }
    }
}
