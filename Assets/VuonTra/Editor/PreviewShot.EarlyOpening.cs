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
        static readonly string[] EarlyGardenNames = { "Bông", "Mây", "Sương", "Cốm", "Mè", "Sao", "Lam", "Trăng" };

        public static readonly int[] EarlyGardenNightLevels = { 2, 4, 7 };
        public const double EarlyGardenNightHour = 22.0;

        public static string EarlyGardenOpeningFrame(int level, bool tray) => "169-mo-cap-" + level + "-vi" + (tray ? "-khay" : "");
        const int EarlyGardenTrayProducts = 3;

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

        static void RenderEarlyOpening()
        {
            foreach (int level in EarlyGardenNightLevels)
                foreach (bool tray in new[] { false, true })
                {
                    if (!Wanted(EarlyGardenOpeningFrame(level, tray))) continue;
                    EditorSceneManager.OpenScene(ContentSeeder.ScenePath, OpenSceneMode.Single);
                    L10n.SetLocale("vi");
                    Features.Monetization = true;
                    var runner = Object.FindAnyObjectByType<GameRunner>();
                    var screen = Object.FindAnyObjectByType<GardenScreen>();
                    runner.Init(GameState.NewGame(runner.Catalog.BuildDefs()));
                    GameState s = EarlyGarden(runner, level);
                    if (tray)
                        for (int k = 0; k < EarlyGardenTrayProducts; k++) Tray.Add(s, k % s.Plots, false);
                    runner.Init(s);
                    screen.Build();
                    screen.ClockHours = () => EarlyGardenNightHour;
                    screen.Raining = () => false;
                    screen.Refresh();
                    Step(screen, 0.2f);
                    screen.Shell.StartGame();
                    Step(screen, VuonTra.Game.UI.Motion.Glide + 0.4f);
                    CloseFirstSessionCard(screen);
                    Step(screen, 2.4f);
                    Capture(screen, EarlyGardenOpeningFrame(level, tray));
                }
        }
    }
}
