using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        public static readonly int[] OpeningGradeLevels = { 1, 2, 4, 7 };
        public const double OpeningGradeDayHour = 10.0;

        static readonly KeyValuePair<string, Vector2Int>[] OpeningGradeSizes =
        {
            new KeyValuePair<string, Vector2Int>("1920", new Vector2Int(1080, 1920)),
            new KeyValuePair<string, Vector2Int>("2400", new Vector2Int(1080, 2400)),
        };

        public static string OpeningGradeFrame(int level, bool tray, string size) => "169g-cap-" + level + (tray ? "-khay-" : "-trong-") + size;

        static void RenderOpeningGrade()
        {
            foreach (KeyValuePair<string, Vector2Int> size in OpeningGradeSizes)
                AtFrameSize(size.Value, () =>
                {
                    foreach (int level in OpeningGradeLevels)
                        foreach (bool tray in new[] { false, true })
                            OpeningGradeShot(OpeningGradeFrame(level, tray, size.Key), level, tray, "vi", false, OpeningGradeDayHour);
                });
            OpeningGradeShot("169g-cap-2-dem", 2, false, "vi", false, EarlyGardenNightHour);
            OpeningGradeShot("169g-cap-4-en", 4, false, "en", false, OpeningGradeDayHour);
            OpeningGradeShot("169g-cap-4-chu-to", 4, false, "vi", true, OpeningGradeDayHour);
            AtFrameSize(FourByThree, () => OpeningGradeShot("169g-cap-4-4x3", 4, false, "vi", false, OpeningGradeDayHour));
        }

        static void OpeningGradeShot(string name, int level, bool tray, string locale, bool large, double hour)
        {
            if (!Wanted(name)) return;
            EditorSceneManager.OpenScene(ContentSeeder.ScenePath, OpenSceneMode.Single);
            L10n.SetLocale(locale);
            UiKit.SetLargeText(large);
            Features.Monetization = true;
            try
            {
                var runner = Object.FindAnyObjectByType<GameRunner>();
                var screen = Object.FindAnyObjectByType<GardenScreen>();
                runner.Init(GameState.NewGame(runner.Catalog.BuildDefs()));
                GameState s = EarlyGarden(runner, level);
                if (tray)
                    for (int k = 0; k < EarlyGardenTrayProducts; k++) Tray.Add(s, k % s.Plots, false);
                runner.Init(s);
                screen.Build();
                screen.ClockHours = () => hour;
                screen.Raining = () => false;
                screen.Refresh();
                Step(screen, 0.2f);
                screen.Shell.StartGame();
                Step(screen, VuonTra.Game.UI.Motion.Glide + 0.4f);
                CloseFirstSessionCard(screen);
                Step(screen, 2.4f);
                Capture(screen, name);
            }
            finally
            {
                UiKit.SetLargeText(false);
                L10n.SetLocale("vi");
            }
        }
    }
}
