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
        public const string TeapotSpeaksFrame = "169-tho-am-tra-noi-vi";
        public static bool TeapotSpoke { get; private set; }

        static void RenderTeapotSpeaks()
        {
            if (!Wanted(TeapotSpeaksFrame)) return;
            EditorSceneManager.OpenScene(ContentSeeder.ScenePath, OpenSceneMode.Single);
            L10n.SetLocale("vi");
            UiKit.SetLargeText(false);
            var runner = Object.FindAnyObjectByType<GameRunner>();
            var screen = Object.FindAnyObjectByType<GardenScreen>();
            runner.Init(GameState.NewGame(runner.Catalog.BuildDefs()));
            screen.Build();
            screen.ClockHours = () => 12.0;
            screen.Raining = () => false;
            screen.Refresh();
            GameState s = runner.State;
            int plots = Expansion.PlotsForSegments(runner.Defs, 0);
            for (int i = 0; i < runner.Defs.Count; i++) s.Levels[i] = i < plots - 2 || i < Plots.Starting ? 1 : 0;
            s.Plots = plots;
            s.Grid.Segments = 0;
            Rabbits.GiftFirst(s, "Bông");
            s.Rabbits[0].Station = 0;
            MistSegment next = Expansion.Next(runner.Defs, s);
            if (next != null)
            {
                s.GardenXp = System.Math.Max(s.GardenXp, Garden.XpForLevel(next.NeedLevel));
                while (s.Rabbits.Count < next.NeedRabbits) s.Rabbits.Add(new Rabbit { Id = ++s.NextRabbitId, Tier = 0, Name = "R" + s.NextRabbitId });
                foreach (RabbitKind kind in RabbitKinds.All) if (s.SeenKinds.Count < next.NeedKinds) s.SeenKinds.Add(kind.Id);
                if (!Expansion.HasDays(next, s)) { s.MaxDaySeen = System.Math.Max(s.MaxDaySeen, 20000); s.FirstDaySeen = s.MaxDaySeen - next.NeedDays; }
                for (int i = 0; i < s.Plots; i++) if (s.Levels[i] <= 0) s.Levels[i] = 1;
            }
            s.Coins = new BigNum(1e300);
            PhotoAsks.Decline(s);
            int highest = Mathf.FloorToInt((5400f - GardenScreen.CellToWorld(new Hex(0, 0)).y - 100f) / (float)GardenGrid.PitchY);
            StandOnOutermostRow(runner, 1, -Mathf.Min(GardenGrid.Reach(0, GardenSide.Up), highest));
            StandOnOutermostRow(runner, 2, GardenGrid.Reach(0, GardenSide.Down));
            screen.RebuildUi();
            screen.Shell.StartGame();
            screen.Refresh();
            screen.SetZoom(GardenScreen.ZoomLevel.Default, false);
            Step(screen, VuonTra.Game.UI.Motion.Glide + 0.4f);
            CloseFirstSessionCard(screen);
            screen.LookAt(screen.StationSpot(0) + new Vector2(0f, 500f));
            Step(screen, 0.2f);
            TeapotSpoke = screen.ChatterBy(s.Rabbits[0].Id);
            Debug.Log("[PreviewShot] " + TeapotSpeaksFrame + ": Bông spoke " + TeapotSpoke);
            Step(screen, 0.6f);
            Capture(screen, TeapotSpeaksFrame);
        }

        static void StandOnOutermostRow(GameRunner runner, int station, int r)
        {
            GardenGrid grid = runner.State.Grid;
            string id = GardenGrid.StationId(runner.Defs[station]);
            for (int col = 0; col < 12; col++)
                foreach (int c in new[] { -col, col })
                {
                    if ((c - r) % 2 != 0) continue;
                    int q = (c - r) / 2;
                    if (!grid.InLawn(q, r) || grid.OccupantAt(q, r) != null || GardenGrid.IsReserved(new Hex(q, r))) continue;
                    Hex? home = grid.TileOf(id);
                    grid.Remove(id);
                    if (grid.Place(id, q, r)) return;
                    if (home.HasValue) grid.Place(id, home.Value.Q, home.Value.R);
                }
        }
    }
}
