using System.Collections.Generic;
using UnityEngine;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        public static readonly int[] EarlyGardenLevels = { 2, 3, 4, 5, 6, 7 };
        static readonly string[] EarlyGardenNames = { "Bông", "Mây", "Sương", "Cốm", "Mè", "Sao", "Lam", "Trăng" };

        public static string EarlyGardenFrame(int level, string locale) => "169-cap-" + level + "-" + locale;

        public static readonly int[] EarlyGardenNightLevels = { 2, 4, 7 };
        public const double EarlyGardenNightHour = 22.0;

        public static string EarlyGardenNightFrame(int level) => "169-dem-cap-" + level + "-vi";

        static readonly KeyValuePair<string, Vector2Int>[] EarlyGardenTallFrames =
        {
            new KeyValuePair<string, Vector2Int>("n2340", new Vector2Int(1080, 2340)),
            new KeyValuePair<string, Vector2Int>("n2400", new Vector2Int(1080, 2400)),
        };

        public static string EarlyGardenTallFrame(int level, string size) => "169-cap-" + level + "-vi-" + size;

        public static int EarlyGardenSegments(int level) => level >= 6 ? 2 : level >= 3 ? 1 : 0;

        public static GameState EarlyGarden(GameRunner runner, int level)
        {
            GameState s = GameState.NewGame(runner.Catalog.BuildDefs());
            int segments = EarlyGardenSegments(level);
            s.Plots = Expansion.PlotsForSegments(runner.Defs, segments);
            s.Grid = new GardenGrid(segments);
            s.RestSpots = Mathf.Min(RestSpots.Max, RestSpots.Starting + segments);
            for (int i = 0; i < s.Plots; i++) s.Levels[i] = Mathf.Max(1, 30 - 4 * i);
            s.HintSeen = true;
            s.IntrosKnown = true;
            s.IntrosSeen.UnionWith(Intros.All);
            s.IntrosTried.UnionWith(Intros.All);
            s.TutorialStep = Tutorial.Steps;
            s.Coins = new BigNum(2.4e5 * level);
            for (int k = 0; k < Mathf.Min(EarlyGardenNames.Length, s.Plots); k++)
            {
                Rabbit rabbit = Rabbits.Arrive(s, k % 3, EarlyGardenNames[k], 0.13 * k);
                Rabbits.Assign(s, rabbit.Id, k);
            }
            s.GardenXp = Garden.XpForLevel(level);
            GardenGrid.Settle(runner.Defs, s);
            return s;
        }

        static void ShowEarlyGarden(GameRunner runner, GardenScreen screen, int level, string locale)
        {
            runner.Init(EarlyGarden(runner, level));
            L10n.SetLocale(locale);
            screen.Raining = () => false;
            screen.RebuildUi();
            if (screen.Shell.State == ShellState.Title) screen.Shell.StartGame();
            if (screen.Shell.State != ShellState.Playing) screen.Shell.Resume();
            screen.SelectStation(-1);
            screen.SetZoom(GardenScreen.ZoomLevel.Default, false);
            screen.LookAt(screen.OpeningSpot);
            screen.Refresh();
            Step(screen, 0.4f);
            CloseFirstSessionCard(screen);
            Step(screen, 2.4f);
        }

        static void RenderEarlyGarden(GameRunner runner, GardenScreen screen)
        {
            foreach (string locale in BothLocales)
                foreach (int level in EarlyGardenLevels)
                {
                    ShowEarlyGarden(runner, screen, level, locale);
                    Capture(screen, EarlyGardenFrame(level, locale));
                }
            System.Func<double> hoursBefore = screen.ClockHours;
            screen.ClockHours = () => EarlyGardenNightHour;
            foreach (int level in EarlyGardenNightLevels)
            {
                ShowEarlyGarden(runner, screen, level, "vi");
                Capture(screen, EarlyGardenNightFrame(level));
            }
            screen.ClockHours = hoursBefore;
            foreach (KeyValuePair<string, Vector2Int> size in EarlyGardenTallFrames)
                AtFrameSize(size.Value, () =>
                {
                    foreach (int level in EarlyGardenNightLevels)
                    {
                        ShowEarlyGarden(runner, screen, level, "vi");
                        Capture(screen, EarlyGardenTallFrame(level, size.Key));
                    }
                });
            screen.Raining = null;
            L10n.SetLocale("vi");
            screen.RebuildUi();
            Step(screen, 0.3f);
        }
    }
}
