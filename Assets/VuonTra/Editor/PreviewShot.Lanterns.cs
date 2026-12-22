using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Object = UnityEngine.Object;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        static readonly (int Color, string Name)[] HungLanternColours =
        {
            (0, "giay"),
            (1, "hong"),
            (2, "bac-ha"),
            (3, "tim-nhat"),
            (MonthPass.LanternIndex(5), "thang-6-xanh-troi"),
        };

        static void RenderLanternColours()
        {
            EditorSceneManager.OpenScene(ContentSeeder.ScenePath, OpenSceneMode.Single);
            L10n.SetLocale("vi");
            var runner = Object.FindAnyObjectByType<GameRunner>();
            var screen = Object.FindAnyObjectByType<GardenScreen>();
            var defs = runner.Catalog.BuildDefs();
            GameState s = GameState.NewGame(defs);
            int[] levels = { 27, 12, 9, 4, 6, 5 };
            for (int i = 0; i < levels.Length; i++) s.Levels[i] = levels[i];
            s.Plots = levels.Length;
            GardenGrid.Settle(defs, s);
            s.GardenXp = Garden.XpForLevel(5);
            s.HintSeen = true;
            s.TutorialStep = Tutorial.Steps;
            s.Coins = new BigNum(4.2e6);
            s.FreshKinds.Clear();
            runner.Init(s);
            screen.Build();
            screen.Raining = () => false;
            screen.Refresh();
            screen.Shell.StartGame();
            screen.SelectStation(-1);
            RectTransform lantern = HungLanternIn();
            foreach ((double hours, string time) in new[] { (15.0, "ngay"), (22.0, "dem") })
            {
                screen.ClockHours = () => hours;
                foreach ((int color, string name) in HungLanternColours)
                {
                    s.LanternColor = color;
                    screen.Refresh();
                    screen.SetZoom(GardenScreen.ZoomLevel.Near, false);
                    screen.LookAt(lantern.anchoredPosition - new Vector2(0f, lantern.sizeDelta.y * 0.6f));
                    Step(screen, 1.2f);
                    Capture(screen, "143-den-treo-" + time + "-" + name);
                }
            }
            screen.SetZoom(GardenScreen.ZoomLevel.Default, false);
            var offers = new TrunkOffer[MonthsOnTrunk.Length];
            for (int i = 0; i < offers.Length; i++)
                offers[i] = new TrunkOffer { Slot = i, Code = "lantern", Kind = TrunkKind.Lantern, Id = "lantern:" + MonthsOnTrunk[i], Amount = 1, FullPrice = 40, Price = 28 };
            screen.TrunkCard.Open(new TrunkShelf { Open = true, Offers = offers, CloseHour = 22 });
            screen.Tweens.Update(1f);
            Capture(screen, "143-ruong-den-thang");
            screen.TrunkCard.Close();
            Step(screen, 0.3f);
            long day = runner.TodayNumber;
            s.PassMonth = MonthPass.MonthOf(day);
            s.PassPoints = 12 * MonthPass.PointsPerTier;
            MonthPass.Buy(s, day);
            ShowMonthPass(screen);
            var rows = (RectTransform)screen.MonthPassRows.Root.parent;
            rows.anchoredPosition += new Vector2(0f, 300f);
            Step(screen, 0.2f);
            Capture(screen, "143-ve-thang-den");
            screen.CloseSheet();
        }

        static readonly int[] MonthsOnTrunk = { 1, 2, 3, 5 };

        static RectTransform HungLanternIn()
        {
            RectTransform best = null;
            foreach (Image image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (image.name != "Lantern" || image.sprite == null) continue;
                var rt = image.rectTransform;
                if (best == null || rt.anchoredPosition.y < best.anchoredPosition.y) best = rt;
            }
            return best;
        }
    }
}
