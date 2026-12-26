using UnityEngine;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        const float GuideCatchUp = 1f / 30f;

        static void RenderGuide221(GameRunner runner, GardenScreen screen)
        {
            screen.Raining = () => false;
            foreach (int height in new[] { 1920, 2400 })
                AtFrameSize(new Vector2Int(1080, height), () => GuideSteps(runner, screen, "221-" + height + "-"));
            AtFrameSize(new Vector2Int(1536, 2048), () =>
            {
                GuideGarden(runner, screen).Levels[1] = 1;
                GuideFrame(runner, screen, Tutorial.CollectQuest, 2, -1, "221-4x3-4-nhan-thuong");
            });
        }

        static GameState GuideGarden(GameRunner runner, GardenScreen screen)
        {
            GameState s = GameState.NewGame(runner.Catalog.BuildDefs());
            Rabbits.GiftFirst(s, "Bông");
            runner.Init(s);
            screen.RebuildUi();
            if (screen.Shell.State == ShellState.Title) screen.Shell.StartGame();
            else if (screen.Shell.State != ShellState.Playing) screen.Shell.Resume();
            s.Coins = new BigNum(1000);
            return s;
        }

        static void GuideSteps(GameRunner runner, GardenScreen screen, string name)
        {
            GameState s = GuideGarden(runner, screen);
            GuideFrame(runner, screen, Tutorial.TapRabbit, -1, -1, name + "1-cham-tho");
            GuideFrame(runner, screen, Tutorial.RaiseTeapot, -1, 0, name + "2-nang-am");
            GuideFrame(runner, screen, Tutorial.OpenSecond, -1, -1, name + "3-tab-tram");
            GuideFrame(runner, screen, Tutorial.OpenSecond, 0, -1, name + "3-mo-tram");
            s.Levels[1] = 1;
            GuideFrame(runner, screen, Tutorial.CollectQuest, -1, -1, name + "4-tab-nhiem-vu");
            GuideFrame(runner, screen, Tutorial.CollectQuest, 2, -1, name + "4-nhan-thuong");
            GuideFrame(runner, screen, Tutorial.CallRabbit, -1, -1, name + "5-tab-tho");
            GuideFrame(runner, screen, Tutorial.CallRabbit, 3, -1, name + "5-goi-tho");
            GuideFrame(runner, screen, Tutorial.PlaceRabbit, -1, -1, name + "6-tam-dem");
            Rabbits.Arrive(s, 0, "Mây", 0d);
            GuideFrame(runner, screen, Tutorial.PlaceRabbit, 3, -1, name + "6-dong-tam");
            screen.CloseSheet();
            screen.Workers.Open(runner.Defs, s, 1);
            Step(screen, 1.2f);
            Step(screen, GuideCatchUp);
            Capture(screen, name + "6-xep-tho");
            screen.Workers.Close();
            Step(screen, 1.2f);
        }

        static void GuideFrame(GameRunner runner, GardenScreen screen, int step, int sheet, int station, string name)
        {
            screen.CloseSheet();
            screen.SelectStation(-1);
            screen.LookAt(screen.StationSpot(step == Tutorial.PlaceRabbit ? 1 : 0));
            runner.State.TutorialStep = step;
            if (sheet >= 0) screen.OpenSheet(sheet);
            if (station >= 0) screen.SelectStation(station);
            screen.Refresh();
            Step(screen, 1.2f);
            Step(screen, GuideCatchUp);
            Capture(screen, name);
        }
    }
}
