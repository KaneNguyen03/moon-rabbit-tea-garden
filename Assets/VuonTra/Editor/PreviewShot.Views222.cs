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
        static readonly Vector2Int[] ViewFrames = { new Vector2Int(1080, 1920), new Vector2Int(1080, 2400) };

        static void RenderViews222(GameRunner runner, GardenScreen screen)
        {
            System.Func<long> clock = runner.DayClock;
            long day = FairSaturday();
            screen.Raining = () => false;
            bool reduced = Motion.Reduced;
            int hint = Prefs.GetInt(GardenScreen.LayoutHintKey, 0);
            try
            {
                foreach (Vector2Int frame in ViewFrames)
                    AtFrameSize(frame, () =>
                    {
                        foreach (KeyValuePair<string, bool> look in CompareLooks)
                        {
                            L10n.SetLocale(look.Key);
                            UiKit.SetLargeText(look.Value);
                            runner.DayClock = () => day;
                            ViewScreens(runner, screen, day, "222v-" + frame.y + "-" + look.Key + (look.Value ? "-large-" : "-"));
                        }
                    });
            }
            finally
            {
                Prefs.SetInt(GardenScreen.LayoutHintKey, hint);
                runner.DayClock = clock;
                Motion.Reduced = reduced;
                UiKit.SetLargeText(false);
                L10n.SetLocale("vi");
            }
        }

        static void ViewScreens(GameRunner runner, GardenScreen screen, long day, string name)
        {
            FeelLaneGarden(runner, screen, day);
            Motion.Reduced = true;
            GameState s = runner.State;
            s.GardenXp = Garden.XpForLevel(12);
            s.Season = 3;
            s.Profile.GardenName = "Vườn Trà Thỏ Mây";
            s.Profile.Code = "THO-WMWMWM";
            Rabbit bun = Rabbits.Arrive(s, 2, "Bánh Trôi Bé", 0.3);
            bun.Level = 50;
            Rabbits.Assign(s, bun.Id, 0);
            s.Tray.Clear();
            for (int i = 0; i < 40 && Tray.Add(s, i % 2, i % 3 == 0); i++) { }
            screen.Refresh();
            Step(screen, 0.6f);
            if (screen.NewDishCard.IsOpen) screen.NewDishCard.Close();
            screen.LookAt(screen.StationSpot(0));
            Step(screen, 0.6f);
            Capture(screen, name + "vuon");

            screen.Shell.OpenPause();
            Step(screen, 0.4f);
            screen.transform.Find("Canvas/Pause/Card/Profile").GetComponent<Button>().onClick.Invoke();
            Step(screen, 0.6f);
            Capture(screen, name + "ho-so");
            foreach (ScrollRect scroll in screen.transform.Find("Canvas/Profile").GetComponentsInChildren<ScrollRect>())
            {
                scroll.verticalNormalizedPosition = 0f;
                scroll.velocity = Vector2.zero;
            }
            Step(screen, 0.3f);
            Capture(screen, name + "ho-so-cuoi");
            screen.Profile.Close();
            screen.Shell.Resume();
            Step(screen, 0.4f);

            screen.Income.Open(runner.Defs, s, runner.Mods);
            foreach (Text amount in screen.transform.Find("Canvas/Income").GetComponentsInChildren<Text>())
                if (amount.name == "Amount") amount.text = L10n.T("income.row", "2,08K");
            Step(screen, 0.6f);
            Capture(screen, name + "thu-nhap");
            screen.Income.Close();
            Step(screen, 0.4f);

            var report = new SyncReport { Local = SaveSummary.Of(s), Remote = SaveSummary.Of(s), SuggestRemote = true };
            report.Remote.GardenLevel += 12;
            report.Remote.PlaySeconds += 3600L * 123L;
            screen.CloudChoice.Open(report);
            Step(screen, 0.6f);
            Capture(screen, name + "chon-may");
            screen.CloudChoice.Close();
            Step(screen, 0.4f);

            screen.EnterPhotoMode();
            Step(screen, 0.6f);
            Capture(screen, name + "chup-anh");
            screen.ExitPhotoMode();
            Step(screen, 0.4f);

            Prefs.SetInt(GardenScreen.LayoutHintKey, 0);
            screen.EnterLayoutMode();
            Step(screen, 0.6f);
            Capture(screen, name + "sap-xep");
            screen.ExitLayoutMode();
            Step(screen, 0.6f);

            screen.OpenPounding();
            Step(screen, 0.4f);
            Capture(screen, name + "gia");
            for (float t = 0f; t < Pounding.Beats * 1.5f; t += 0.1f) screen.Advance(0.1f);
            Step(screen, 1.5f);
            Capture(screen, name + "gia-ket-qua");
            screen.Pound.Close();
            Step(screen, 0.4f);

            screen.OpenLeaves();
            Step(screen, 0.4f);
            Capture(screen, name + "hung-la");
            for (float t = 0f; t < (float)Leaves.Seconds + 2f; t += 0.1f) screen.Advance(0.1f);
            Step(screen, 1.5f);
            Capture(screen, name + "hung-la-ket-qua");
            screen.Basket.Close();
            Step(screen, 0.4f);

            screen.OpenFireflies();
            Step(screen, 0.4f);
            Capture(screen, name + "dom-dom");
            for (float t = 0f; t < (float)Fireflies.Seconds + 2f; t += 0.1f) screen.Advance(0.1f);
            Step(screen, 1.5f);
            Capture(screen, name + "dom-dom-ket-qua");
            screen.Jar.Close();
            Step(screen, 0.4f);

            screen.Arrival.Show(runner.Catalog.RabbitArt(bun), bun.Name, L10n.T("detail.kind", L10n.Kind(bun), L10n.Rarity(bun.Tier)), Palette.Tiers[bun.Tier], true, L10n.T("summon.new"), L10n.T("summon.hint"));
            screen.Arrival.Tap();
            Step(screen, 0.6f);
            Capture(screen, name + "tho-moi");
            screen.Arrival.Close();
            Step(screen, 0.4f);

            screen.NewMoonMoment.Open(3, null);
            Step(screen, 0.3f);
            Capture(screen, name + "trang-moi");
            screen.NewMoonMoment.Tap();
            Step(screen, 0.4f);

            s.TutorialStep = 0;
            screen.Refresh();
            Step(screen, 0.6f);
            Capture(screen, name + "huong-dan");
            s.TutorialStep = Tutorial.Steps;
            screen.Refresh();
            Step(screen, 0.6f);
        }
    }
}
