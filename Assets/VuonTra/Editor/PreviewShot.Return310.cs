using System.Collections.Generic;
using UnityEditor.SceneManagement;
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
        static readonly KeyValuePair<string, Vector2Int>[] PhoneFrames =
        {
            new KeyValuePair<string, Vector2Int>("1920", new Vector2Int(1080, 1920)),
            new KeyValuePair<string, Vector2Int>("2400", new Vector2Int(1080, 2400)),
        };

        static void OnPhones(System.Action<GameRunner, GardenScreen, string> draw)
        {
            long day = GiftCodes.Day(2026, 12, 28);
            bool reduced = Motion.Reduced;
            try
            {
                foreach (KeyValuePair<string, Vector2Int> size in PhoneFrames)
                    AtFrameSize(size.Value, () =>
                    {
                        foreach (string locale in BothLocales)
                            foreach (bool large in new[] { false, true })
                            {
                                L10n.SetLocale(locale);
                                UiKit.SetLargeText(large);
                                EditorSceneManager.OpenScene(ContentSeeder.ScenePath, OpenSceneMode.Single);
                                var runner = Object.FindAnyObjectByType<GameRunner>();
                                var screen = Object.FindAnyObjectByType<GardenScreen>();
                                runner.DayClock = () => day;
                                runner.Init(JuiceGarden(runner, day));
                                screen.Raining = () => false;
                                screen.ClockHours = () => 9.0;
                                screen.Build();
                                Motion.Reduced = false;
                                screen.Refresh();
                                draw(runner, screen, size.Key + "-" + locale + (large ? "-large" : ""));
                            }
                    });
            }
            finally
            {
                Motion.Reduced = reduced;
                UiKit.SetLargeText(false);
                L10n.SetLocale("vi");
            }
        }

        static void RenderReturn310() => OnPhones((runner, screen, name) =>
        {
            GameState s = runner.State;
            long now = runner.WallClock().ToUnixTimeSeconds();
            s.LastSeenUnixSeconds = now - 8 * 3600;
            s.Overnight.Waiting.Clear();
            runner.ShowAwayForTest(Away.Claim(runner.Defs, s, now, runner.Mods, runner.TodayNumber));
            Step(screen, 1f);
            Capture(screen, "310-" + name + "-1-tieu-de");
            screen.Shell.StartGame();
            Step(screen, 2.5f);
            Capture(screen, "310-" + name + "-2-vao-vuon");
        });

        static void RenderCard311() => OnPhones((runner, screen, name) =>
        {
            screen.Shell.StartGame();
            GameState s = runner.State;
            s.GardenXp = Garden.XpForLevel(31);
            s.Plots = runner.Defs.Count;
            for (int i = 0; i < runner.Defs.Count; i++) s.Levels[i] = 9;
            screen.Refresh();
            Step(screen, 1.5f);
            for (int i = 0; i < runner.Defs.Count; i++)
            {
                if (runner.Defs[i].Kind == StationKind.Brew && i > 0) continue;
                screen.FocusStation(i);
                Step(screen, 0.8f);
                Capture(screen, "311-" + name + "-" + runner.Defs[i].Id);
            }
        });
    }
}
