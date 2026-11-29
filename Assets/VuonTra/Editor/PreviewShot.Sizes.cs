using System.Collections.Generic;
using UnityEngine;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        static readonly KeyValuePair<string, Vector2Int>[] SizeFrames =
        {
            new KeyValuePair<string, Vector2Int>("phone", new Vector2Int(1080, 1920)),
            new KeyValuePair<string, Vector2Int>("4x3", new Vector2Int(1536, 2048)),
            new KeyValuePair<string, Vector2Int>("16x10", new Vector2Int(1200, 1920)),
        };

        static void RenderSizes(GameRunner runner, GardenScreen screen)
        {
            System.Func<long> clock = runner.DayClock;
            long day = GiftCodes.Day(2026, 11, 28);
            runner.DayClock = () => day;
            screen.Raining = () => false;
            bool reduced = Motion.Reduced;
            try
            {
                foreach (KeyValuePair<string, Vector2Int> size in SizeFrames)
                    AtFrameSize(size.Value, () =>
                    {
                        foreach (string locale in BothLocales)
                        {
                            if (locale == "en" && size.Key != "phone") continue;
                            L10n.SetLocale(locale);
                            SizeScreens(runner, screen, day, "222-" + size.Key + "-" + locale + "-");
                        }
                    });
            }
            finally
            {
                runner.DayClock = clock;
                Motion.Reduced = reduced;
                L10n.SetLocale("vi");
            }
        }

        static void SizeScreens(GameRunner runner, GardenScreen screen, long day, string name)
        {
            FeelLaneGarden(runner, screen, day);
            Motion.Reduced = true;
            Capture(screen, name + "vuon");
            screen.FocusStation(0);
            Step(screen, 0.8f);
            Capture(screen, name + "the-tram");
            screen.SelectStation(-1);
            Step(screen, 0.5f);
            for (int tab = 0; tab < 4; tab++)
            {
                screen.OpenSheet(tab);
                Step(screen, 0.8f);
                Capture(screen, name + "tab-" + tab);
            }
            screen.CloseSheet();
            Step(screen, 0.8f);
            screen.Feel.Moment(L10n.T("moment.gift.title", L10n.T("item.chuong")), L10n.T("moment.gift.sub", L10n.Rarity(2), L10n.T("item.effect.station", 10)));
            Step(screen, 0.6f);
            Capture(screen, name + "the-qua");
            Step(screen, 2.5f);
            screen.OpenShop();
            Step(screen, 0.8f);
            Capture(screen, name + "tiem");
            screen.Shop.Close();
            Step(screen, 0.8f);
            screen.Shell.OpenPause();
            Step(screen, 0.8f);
            Capture(screen, name + "tam-dung");
            screen.Shell.Resume();
            Step(screen, 0.5f);
            Motion.Reduced = false;
        }
    }
}
