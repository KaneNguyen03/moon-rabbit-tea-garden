using System.Collections.Generic;
using System.Linq;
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
        static readonly Vector2Int FourByThree = new Vector2Int(1536, 2048);

        static readonly Vector2Int[] GateFrames = { new Vector2Int(1080, 1920), new Vector2Int(1080, 2400), FourByThree };

        static readonly KeyValuePair<string, bool>[] GateLooks =
        {
            new KeyValuePair<string, bool>("vi", false),
            new KeyValuePair<string, bool>("vi", true),
            new KeyValuePair<string, bool>("en", true),
        };

        static void RenderGate222(GameRunner runner, GardenScreen screen)
        {
            System.Func<long> clock = runner.DayClock;
            long day = GiftCodes.Day(2026, 11, 28), fair = FairSaturday();
            screen.Raining = () => false;
            bool reduced = Motion.Reduced, paid = Features.Monetization;
            int hint = Prefs.GetInt(GardenScreen.LayoutHintKey, 0);
            try
            {
                foreach (Vector2Int frame in GateFrames)
                    AtFrameSize(frame, () =>
                    {
                        string size = frame == FourByThree ? "4x3" : frame.y.ToString();
                        foreach (KeyValuePair<string, bool> look in GateLooks)
                        {
                            L10n.SetLocale(look.Key);
                            UiKit.SetLargeText(look.Value);
                            runner.DayClock = () => day;
                            GateScreens(runner, screen, day, "222g-" + size + "-" + look.Key + (look.Value ? "-large-" : "-"));
                        }
                    });
                AtFrameSize(FourByThree, () =>
                {
                    foreach (KeyValuePair<string, bool> look in CompareLooks)
                    {
                        L10n.SetLocale(look.Key);
                        UiKit.SetLargeText(look.Value);
                        runner.DayClock = () => day;
                        CompareScreens(runner, screen, day, fair, "222g-4x3-all-" + look.Key + (look.Value ? "-large-" : "-"));
                    }
                });
            }
            finally
            {
                Prefs.SetInt(GardenScreen.LayoutHintKey, hint);
                runner.DayClock = clock;
                Motion.Reduced = reduced;
                Features.Monetization = paid;
                UiKit.SetLargeText(false);
                L10n.SetLocale("vi");
            }
        }

        static void GateScreens(GameRunner runner, GardenScreen screen, long day, string name)
        {
            FeelLaneGarden(runner, screen, day);
            Motion.Reduced = true;
            GameState s = runner.State;
            IReadOnlyList<StationDef> defs = runner.Defs;
            s.Profile.GardenName = "Vườn Trà Thỏ Mây";
            s.Profile.Code = "THO-WMWMWM";
            Rabbit bun = s.Rabbits.FirstOrDefault() ?? Rabbits.Arrive(s, 3, "Bánh Trôi Bé", 0.5);
            screen.Refresh();
            Step(screen, 0.6f);
            if (screen.NewDishCard.IsOpen) screen.NewDishCard.Close();
            Step(screen, 0.4f);
            Capture(screen, name + "vuon-trong");

            int plot = Enumerable.Range(0, defs.Count).FirstOrDefault(i => s.Levels[i] <= 0);
            screen.LookAt(screen.StationSpot(plot));
            Step(screen, 0.6f);
            Capture(screen, name + "vuon-bien");

            Prefs.SetInt(GardenScreen.LayoutHintKey, 0);
            screen.EnterLayoutMode();
            Step(screen, 0.6f);
            Capture(screen, name + "tab-sap-xep");
            screen.ExitLayoutMode();
            Step(screen, 0.6f);
            for (int tab = 0; tab < 4; tab++)
            {
                screen.OpenSheet(tab);
                Step(screen, 0.6f);
                Capture(screen, name + "tab" + tab);
            }
            screen.CloseSheet();
            Step(screen, 0.6f);

            screen.Feel.Moment(L10n.T("moment.gift.title", L10n.T("item.chuong")), L10n.T("moment.gift.sub", L10n.Rarity(2), L10n.T("item.effect.station", 10)));
            Step(screen, 0.5f);
            Capture(screen, name + "the-qua");
            Step(screen, 2f);

            screen.OpenShop();
            Step(screen, 0.6f);
            Pages(screen, name + "tiem");
            screen.Shop.Close();
            Step(screen, 0.4f);

            screen.Shell.OpenPause();
            Step(screen, 0.6f);
            Pages(screen, name + "tam-nghi");
            screen.transform.Find("Canvas/Pause/Card/Profile").GetComponent<Button>().onClick.Invoke();
            Step(screen, 0.6f);
            Pages(screen, name + "ho-so");
            screen.Profile.Close();
            screen.Shell.Resume();
            Step(screen, 0.4f);

            screen.Detail.Open(defs, s, bun.Id);
            Step(screen, 0.4f);
            Capture(screen, name + "the-tho");
            screen.Detail.Close();
            Step(screen, 0.3f);

            s.Newcomer.Closed = false;
            s.FirstDaySeen = day - 6;
            screen.Refresh();
            screen.FirstWeek.Open();
            Step(screen, 0.6f);
            Capture(screen, name + "tuan-dau");
            screen.FirstWeek.Close();
            Step(screen, 0.4f);

            SpotPhoto(screen, name + "anh-xin");
        }
    }
}
