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
        static void RenderDock222(GameRunner runner, GardenScreen screen)
        {
            System.Func<long> clock = runner.DayClock;
            long day = FairSaturday();
            screen.Raining = () => false;
            bool reduced = Motion.Reduced;
            try
            {
                AtFrameSize(new Vector2Int(1080, 2400), () =>
                {
                    foreach (KeyValuePair<string, bool> look in CompareLooks)
                    {
                        L10n.SetLocale(look.Key);
                        UiKit.SetLargeText(look.Value);
                        runner.DayClock = () => day;
                        DockScreens(runner, screen, day, "222d-" + look.Key + (look.Value ? "-large-" : "-"));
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

        static void DockChips(GameRunner runner, long day)
        {
            GameState s = runner.State;
            s.FirstDaySeen = day - 6;
            s.GoldenCarrots = 1234;
            s.GardenXp = Garden.XpForLevel(12);
            s.MoonJars = 12;
            s.RecipeLeaves = 34;
            s.MoonPassFromDay = day - 1;
            s.MoonPassUntilDay = day + 29;
            Fairs.Roll(runner.Defs, s, Modifiers.None, day);
            s.Fair.Coins = 1265;
            s.Order = new Order { Id = 1, Guest = RabbitKinds.All[0].Id, Left = 40, RewardSeconds = Orders.RewardSeconds };
            s.Order.Lines.Add(new OrderLine { Station = 0, Count = 3 });
            s.Season = 12;
            s.Newcomer.Closed = true;
            s.WelcomeBack.StartDay = day;
            s.WelcomeBack.AwayDays = 15;
            s.WelcomeBack.CardSeen = true;
            s.Tray.Clear();
            Tray.Add(s, 0, false);
            Tray.Add(s, 0, false);
        }

        static void DockScreens(GameRunner runner, GardenScreen screen, long day, string name)
        {
            FeelLaneGarden(runner, screen, day);
            Motion.Reduced = true;
            DockChips(runner, day);
            screen.Refresh();
            Step(screen, 0.6f);
            DockChips(runner, day);
            screen.Refresh();
            Step(screen, 0.6f);
            if (screen.NewDishCard.IsOpen) screen.NewDishCard.Close();
            Step(screen, 0.6f);
            Capture(screen, name + "vuon");

            screen.Feel.Moment(L10n.T("moment.gift.title", ""), "+1");
            Step(screen, 0.9f);
            Capture(screen, name + "bang-qua");
            Step(screen, 8f);

            screen.OpenSheet(0);
            Step(screen, 0.6f);
            Capture(screen, name + "tab0");
            screen.CloseSheet();
            Step(screen, 0.6f);

            screen.SelectStation(0);
            Step(screen, 0.6f);
            Capture(screen, name + "the-tram");
            screen.SelectStation(-1);
            Step(screen, 0.6f);

            foreach (int step in new[] { 0, 2, 4 })
            {
                runner.State.TutorialStep = step;
                screen.Refresh();
                Step(screen, 0.6f);
                Capture(screen, name + "huong-dan-" + step);
            }
            runner.State.TutorialStep = Tutorial.Steps;
            screen.Refresh();
            Step(screen, 0.6f);

            screen.EnterLayoutMode();
            Step(screen, 0.6f);
            Capture(screen, name + "sap-xep");
            screen.ExitLayoutMode();
            Step(screen, 0.6f);
        }
    }
}
