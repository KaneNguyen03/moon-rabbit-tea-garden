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
        static readonly KeyValuePair<string, Vector2Int>[] BlockerFrames =
        {
            new KeyValuePair<string, Vector2Int>("phone", new Vector2Int(1080, 1920)),
            new KeyValuePair<string, Vector2Int>("w720", new Vector2Int(720, 1600)),
            new KeyValuePair<string, Vector2Int>("n2340", new Vector2Int(1080, 2340)),
            new KeyValuePair<string, Vector2Int>("n2400", new Vector2Int(1080, 2400)),
            new KeyValuePair<string, Vector2Int>("split", new Vector2Int(540, 1920)),
            new KeyValuePair<string, Vector2Int>("tab43", new Vector2Int(1536, 2048)),
        };

        static void RenderBlockers222(GameRunner runner, GardenScreen screen)
        {
            System.Func<long> clock = runner.DayClock;
            long day = GiftCodes.Day(2026, 11, 28), fair = FairSaturday();
            screen.Raining = () => false;
            bool reduced = Motion.Reduced;
            try
            {
                foreach (KeyValuePair<string, Vector2Int> size in BlockerFrames)
                    AtFrameSize(size.Value, () =>
                    {
                        foreach (string locale in BothLocales)
                        {
                            L10n.SetLocale(locale);
                            foreach (bool large in new[] { false, true })
                            {
                                UiKit.SetLargeText(large);
                                string name = "222b-" + size.Key + "-" + locale + (large ? "-large-" : "-");
                                runner.DayClock = () => day;
                                FeelLaneGarden(runner, screen, day);
                                Motion.Reduced = true;
                                Capture(screen, name + "vuon");
                                runner.DayClock = () => fair;
                                FeelLaneGarden(runner, screen, fair);
                                GameState s = runner.State;
                                s.GoldenCarrots = 12;
                                s.MoonJars = 2;
                                Fairs.Roll(runner.Defs, s, Modifiers.None, fair);
                                s.Fair.Coins = 265;
                                Motion.Reduced = true;
                                screen.Refresh();
                                Step(screen, 0.6f);
                                if (!screen.FairCard.ChipShown) throw new System.Exception("Preview: the fair chip is not shown on " + name);
                                Capture(screen, name + "hoi-cho");
                                AllHudChips(runner, screen, fair, false);
                                Capture(screen, name + "tat-ca");
                                AllHudChips(runner, screen, fair, true);
                                Capture(screen, name + "quay-lai");
                            }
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

        static void AllHudChips(GameRunner runner, GardenScreen screen, long day, bool returning)
        {
            GameState s = runner.State;
            s.GoldenCarrots = 1234;
            s.GardenXp = Garden.XpForLevel(12);
            s.MoonJars = 12;
            s.RecipeLeaves = 34;
            s.MoonPassFromDay = day - 1;
            s.MoonPassUntilDay = day + 29;
            s.Fair.Coins = 1265;
            s.FirstDaySeen = day - 6;
            s.Season = returning ? 12 : 2;
            s.Newcomer.Closed = returning;
            s.Order = null;
            if (returning)
            {
                s.WelcomeBack.StartDay = day;
                s.WelcomeBack.AwayDays = 15;
                s.WelcomeBack.CardSeen = true;
                s.Order = new Order { Id = 1, Guest = RabbitKinds.All[0].Id, Left = 40, RewardSeconds = Orders.RewardSeconds };
                s.Order.Lines.Add(new OrderLine { Station = 0, Count = 3 });
            }
            Motion.Reduced = true;
            screen.Refresh();
            Step(screen, 0.6f);
            s.Season = returning ? 12 : 2;
            if (screen.FairCard.IsOpen) screen.FairCard.Close();
            if (screen.WelcomeCard.IsOpen) screen.WelcomeCard.Close();
            if (screen.NewDishCard.IsOpen) screen.NewDishCard.Close();
            screen.Refresh();
            Step(screen, 0.4f);
            if (!screen.FairCard.ChipShown || !screen.MoonPassPill.gameObject.activeSelf) throw new System.Exception("Preview: the all-chips garden lacks the fair chip or the moon pass pill");
        }
    }
}
