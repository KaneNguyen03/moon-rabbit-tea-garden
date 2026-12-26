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

        public static string EarlyGardenFrame(int level, string locale) => "169-cap-" + level + "-" + locale;

        public static string EarlyGardenNightFrame(int level) => "169-dem-cap-" + level + "-vi";

        static readonly KeyValuePair<string, Vector2Int>[] EarlyGardenTallFrames =
        {
            new KeyValuePair<string, Vector2Int>("n2340", new Vector2Int(1080, 2340)),
            new KeyValuePair<string, Vector2Int>("n2400", new Vector2Int(1080, 2400)),
        };

        public static string EarlyGardenTallFrame(int level, string size) => "169-cap-" + level + "-vi-" + size;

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
