using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;

namespace VuonTra.Core.Tests
{
    public class EarlyGardenLayoutScreenTests
    {
        const float ScreenW = 1080f, ScreenH = 1920f;
        static readonly int[] EarlyLevels = { 2, 3, 4, 5, 6, 7 };
        static readonly string[] StationParts = { "Floor", "Prop", "Rabbit", "Level", "Pad", "Tier", "Ground" };

        GameObject root;
        GameRunner runner;
        GardenScreen screen;
        GameCatalog catalog;

        [TearDown]
        public void TearDown()
        {
            if (root != null) Object.DestroyImmediate(root);
            L10n.SetLocale("vi");
        }

        void BuildAt(int level)
        {
            if (root != null) Object.DestroyImmediate(root);
            L10n.SetLocale("vi");
            catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            root = new GameObject("Game");
            var cam = new GameObject("Cam", typeof(Camera));
            cam.transform.SetParent(root.transform);
            runner = root.AddComponent<GameRunner>();
            runner.Catalog = catalog;
            List<StationDef> defs = catalog.BuildDefs();
            GameState s = GameState.NewGame(defs);
            int segments = SegmentsAt(level);
            s.GardenXp = Garden.XpForLevel(level);
            s.Plots = Expansion.PlotsForSegments(defs, segments);
            s.Grid = new GardenGrid(segments);
            s.RestSpots = Mathf.Min(RestSpots.Max, RestSpots.Starting + segments);
            for (int i = 0; i < s.Plots; i++) s.Levels[i] = Mathf.Max(1, 30 - 4 * i);
            s.IntrosSeen.UnionWith(Intros.All);
            s.IntrosTried.UnionWith(Intros.All);
            s.HintSeen = true;
            s.TutorialStep = Tutorial.Steps;
            GardenGrid.Settle(defs, s);
            runner.Init(s);
            for (int k = 0; k < runner.State.Plots; k++) Rabbits.Assign(runner.State, Rabbits.Arrive(runner.State, k % 3, "Thỏ " + k, 0.1 * k).Id, k);
            screen = root.AddComponent<GardenScreen>();
            screen.Runner = runner;
            screen.Cam = cam.GetComponent<Camera>();
            screen.Raining = () => false;
            screen.Build();
            screen.Refresh();
            screen.SetZoom(GardenScreen.ZoomLevel.Default, false);
            screen.LookAt(screen.OpeningSpot);
            screen.Advance(0f);
        }

        static int SegmentsAt(int level)
        {
            int open = 0;
            while (Expansion.Segment(open + 1) != null && Expansion.Segment(open + 1).NeedLevel <= level) open++;
            return open;
        }

        RectTransform Street => (RectTransform)root.transform.Find("Canvas/Garden/Content");

        Rect InStreet(RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector2 a = Street.InverseTransformPoint(corners[0]), b = Street.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        float ScreenY(float worldY) => worldY * screen.ZoomScale + Street.anchoredPosition.y;
        float ScreenX(float worldX) => worldX * screen.ZoomScale + Street.anchoredPosition.x;

        static float Apart(Rect a, Rect b) => Mathf.Max(Mathf.Max(a.xMin - b.xMax, b.xMin - a.xMax), Mathf.Max(a.yMin - b.yMax, b.yMin - a.yMax));

        List<Image> StoneLanternPieces() =>
            Street.Find("Stone Lanterns").GetComponentsInChildren<Image>(false).Where(i => i.name.StartsWith("StoneLantern")).ToList();

        float TrayTop => screen.ProductTray.Root.anchoredPosition.y + TrayView.Height;

        float TabTop()
        {
            var canvas = (RectTransform)root.transform.Find("Canvas");
            var corners = new Vector3[4];
            float top = 0f;
            foreach (RectTransform part in canvas.Find("TabBar").GetComponentsInChildren<RectTransform>(true))
            {
                if (part.name != "TabBar" && part.name != "Lift") continue;
                if (part.name == "Lift" && part.GetComponent<CanvasGroup>().alpha <= 0f) continue;
                part.GetWorldCorners(corners);
                top = Mathf.Max(top, canvas.InverseTransformPoint(corners[1]).y - canvas.rect.yMin);
            }
            return top;
        }

        float Floor => screen.ProductTray.Root.gameObject.activeInHierarchy ? TrayTop : TabTop();

        float LockedBand(int level) => ScreenY(GardenScreen.LawnEdgeY(SegmentsAt(level), GardenSide.Down) + GardenScreen.LockedBandOverreach) - Floor;

        void AssertBandFits(int level, string when)
        {
            float band = Mathf.Max(0f, LockedBand(level)), play = ScreenH - GardenScreen.HudHeight - Floor;
            Assert.LessOrEqual(band, (float)GardenDressing.LockedBandMost + 1f, "level " + level + when + ": locked land in view above the " + (screen.ProductTray.Root.gameObject.activeInHierarchy ? "tray" : "tab bar"));
            Assert.LessOrEqual(band, play * (float)GardenDressing.LockedBandShare + 1f, "level " + level + when + ": a quarter of the play area at most");
        }

        [Test]
        public void The_Opening_Frame_Puts_The_Bought_Stations_Middle_At_45_Percent_Or_Lower_Where_The_Locked_Land_Would_Pass_360()
        {
            for (int level = 1; level <= 7; level++)
            {
                BuildAt(level);
                Assert.IsFalse(screen.ProductTray.Root.gameObject.activeInHierarchy, "level " + level + ": a new game opens with an empty tray");
                Rect box = screen.BoughtStationsBox;
                for (int i = 0; i < runner.State.Plots; i++) Assert.IsTrue(box.Contains(screen.StationSpot(i)), "level " + level + ": station " + i + " is in the box");
                float middleFromTop = ScreenH - ScreenY(box.center.y), share = ScreenH * (float)GardenDressing.OpeningShare;
                Assert.GreaterOrEqual(middleFromTop, share - 2f, "level " + level + ": the stations' middle never above 45% of the height");
                AssertBandFits(level, ", tray empty");
                if (middleFromTop > share + 2f)
                    Assert.AreEqual((float)GardenDressing.LockedBandMost, LockedBand(level), 2f, "level " + level + ": below 45% only as far as the locked land needs");
                Vector2 framed = Street.anchoredPosition;

                Assert.IsTrue(Tray.Add(runner.State, 0, false), "level " + level + ": goods for the tray");
                screen.Shell.StartGame();
                for (int f = 0; f < 120; f++) screen.Advance(1f / 30f);
                Assert.IsTrue(screen.ProductTray.Root.gameObject.activeInHierarchy, "level " + level + ": the tray shows its goods");
                Assert.AreEqual(framed.y, Street.anchoredPosition.y, 1f, "level " + level + ": the tray does not move the opening frame");
                AssertBandFits(level, ", tray with goods");
            }
        }

        RectTransform SizeLikeAPhone()
        {
            var canvas = (RectTransform)root.transform.Find("Canvas");
            canvas.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            canvas.GetComponent<CanvasScaler>().enabled = false;
            canvas.localScale = Vector3.one;
            canvas.sizeDelta = new Vector2(ScreenW, ScreenH);
            Canvas.ForceUpdateCanvases();
            screen.Advance(0f);
            Canvas.ForceUpdateCanvases();
            return canvas;
        }

        static Rect InCanvas(RectTransform canvas, RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector2 a = canvas.InverseTransformPoint(corners[0]), b = canvas.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        [Test]
        public void The_Shop_Stall_And_Its_Badge_Come_Out_From_Under_The_Top_Cards_In_The_Opening_Frame()
        {
            for (int level = 1; level <= 7; level++)
            {
                BuildAt(level);
                screen.Shell.StartGame();
                for (int f = 0; f < 120; f++) screen.Advance(1f / 30f);
                RectTransform canvas = SizeLikeAPhone();
                Transform hud = canvas.Find("Hud");
                Assert.IsTrue(hud.gameObject.activeInHierarchy, "level " + level + ": the game has started and the top cards are up");
                var shop = (RectTransform)Street.Find("Shop");
                Rect stall = InCanvas(canvas, shop), badge = InCanvas(canvas, (RectTransform)shop.Find("Badge"));
                float cover = canvas.rect.yMax;
                string coveredBy = "nothing";
                foreach (Graphic g in canvas.GetComponentsInChildren<Graphic>(false))
                {
                    if (!g.enabled || g.color.a <= 0f || g.name == "Shadow" || g.transform.IsChildOf(Street)) continue;
                    Rect card = InCanvas(canvas, g.rectTransform);
                    if (card.yMin < canvas.rect.yMax - 500f || card.xMax <= stall.xMin || card.xMin >= stall.xMax || card.yMin >= cover) continue;
                    cover = card.yMin;
                    coveredBy = g.transform.IsChildOf(hud) ? "Hud/" + g.name : g.transform.parent.name + "/" + g.name;
                }
                Assert.IsTrue(coveredBy.StartsWith("Hud/"), "level " + level + ": the lowest cover over the stall is a top card, not " + coveredBy);
                Assert.GreaterOrEqual(Mathf.Min(stall.yMax, cover) - stall.yMin, UiKit.MinTouch, "level " + level + ": the shop stall shows a full touch target below the top cards, cover at " + cover + " by " + coveredBy + ", stall " + stall);
                Assert.LessOrEqual(badge.yMax, cover + 0.5f, "level " + level + ": the shop's badge is below the top cards, badge " + badge);
            }
        }

        [Test]
        public void The_Opening_Glide_Of_A_New_Game_Ends_On_The_Opening_Frame()
        {
            foreach (int level in new[] { 2, 4, 7 })
            {
                BuildAt(level);
                Vector2 framed = Street.anchoredPosition;
                screen.LookAt(GardenScreen.PondSpot);
                screen.Shell.StartGame();
                for (int f = 0; f < 120; f++) screen.Advance(1f / 30f);
                Assert.AreEqual(framed.x, Street.anchoredPosition.x, 1f, "level " + level);
                Assert.AreEqual(framed.y, Street.anchoredPosition.y, 1f, "level " + level);
            }
        }

        [Test]
        public void No_Stone_Lantern_Comes_Within_The_Safety_Margin_Of_A_Station_Pad_Label_Or_Rabbit_Spot()
        {
            float margin = GardenScreen.ReadMargin / GardenScreen.ZoomDefault;
            foreach (int level in EarlyLevels)
            {
                BuildAt(level);
                var keep = new List<KeyValuePair<string, Rect>>();
                for (int i = 0; i < runner.Defs.Count; i++)
                {
                    bool bought = i < runner.State.Plots;
                    foreach (Transform station in new[] { Street.Find("Station " + runner.Defs[i].Id), Street.Find("Station " + runner.Defs[i].Id + " Front") })
                    {
                        if (station == null || !station.gameObject.activeInHierarchy) continue;
                        foreach (RectTransform part in station.GetComponentsInChildren<RectTransform>(true))
                        {
                            if (System.Array.IndexOf(StationParts, part.name) < 0) continue;
                            bool spotOfItsRabbit = bought && part.name == "Rabbit";
                            if (!part.gameObject.activeInHierarchy && !spotOfItsRabbit) continue;
                            keep.Add(new KeyValuePair<string, Rect>("station " + i + " " + part.name, InStreet(part)));
                        }
                    }
                }
                for (int k = 0; k < RestSpots.Max; k++)
                {
                    Vector2 seat = screen.RestSpot(k);
                    keep.Add(new KeyValuePair<string, Rect>("rabbit seat " + k, new Rect(seat.x - 80f, seat.y - 20f, 160f, 160f)));
                }
                foreach (RectTransform label in Street.GetComponentsInChildren<RectTransform>(false).Where(r => r.name == "Plate"))
                    keep.Add(new KeyValuePair<string, Rect>("plate", InStreet(label)));
                List<Image> pieces = StoneLanternPieces();
                Assert.IsNotEmpty(pieces, "level " + level);
                foreach (Image piece in pieces)
                {
                    Rect at = InStreet(piece.rectTransform);
                    foreach (KeyValuePair<string, Rect> k in keep)
                        Assert.GreaterOrEqual(Apart(at, k.Value), margin, "level " + level + ": " + piece.name + " at " + at + " and " + k.Key + " at " + k.Value);
                }
            }
        }

        [Test]
        public void Every_Stone_Lantern_In_The_Garden_Stands_In_A_Cluster_At_The_Lawns_Lower_Edge_And_None_Is_Cut_By_The_Screen()
        {
            foreach (int level in EarlyLevels)
            {
                BuildAt(level);
                int segments = SegmentsAt(level);
                var standing = Street.GetComponentsInChildren<Image>(false)
                    .Where(i => i.sprite == catalog.StoneLantern && i.name != "Rim Lantern" && i.transform.parent.name != "RankLanterns" && !i.transform.parent.name.StartsWith("Spot ")).ToList();
                Assert.IsNotEmpty(standing, "level " + level);
                float left = GardenScreen.LawnEdgeX(segments, GardenSide.Left) + (float)GardenDressing.SideInset;
                float right = GardenScreen.LawnEdgeX(segments, GardenSide.Right) - (float)GardenDressing.SideInset;
                float edge = GardenScreen.LawnEdgeY(segments, GardenSide.Down);
                foreach (Image lantern in standing)
                {
                    Transform cluster = lantern.transform.parent;
                    Assert.AreEqual("Stone Lanterns", cluster.parent.name, "level " + level + ": every stone lantern off the forest rim belongs to a cluster, none stands alone in the locked land");
                    var pieces = cluster.GetComponentsInChildren<Image>(false).Where(i => i.name.StartsWith("StoneLantern")).ToList();
                    Assert.That(pieces.Count, Is.InRange(2, 3), "level " + level);
                    foreach (Image a in pieces)
                    {
                        Rect ra = InStreet(a.rectTransform);
                        Assert.That(ra.center.x, Is.InRange(left, right), "level " + level + ": " + a.name + " keeps 120 inside the lawn's sides");
                        Assert.LessOrEqual(Mathf.Abs(ra.yMin - edge), (float)GardenDressing.EdgeReach, "level " + level + ": " + a.name + " at the lawn's lower edge");
                        Assert.LessOrEqual(edge - ra.yMin, (float)GardenDressing.MostPastEdge, "level " + level + ": " + a.name + " reaches no more than 100 into the land still to open");
                        foreach (Image b in pieces)
                            Assert.LessOrEqual(Vector2.Distance(new Vector2(ra.center.x, ra.yMin), new Vector2(InStreet(b.rectTransform).center.x, InStreet(b.rectTransform).yMin)), (float)GardenDressing.MostApart, "level " + level);
                        float xMin = ScreenX(ra.xMin), xMax = ScreenX(ra.xMax);
                        bool off = xMax <= 0f || xMin >= ScreenW;
                        Assert.IsTrue(off || (xMin >= GardenScreen.ReadMargin && xMax <= ScreenW - GardenScreen.ReadMargin), "level " + level + ": " + a.name + " is cut by the screen's side (" + xMin + ".." + xMax + ")");
                    }
                }
            }
        }

        [Test]
        public void Rim_Lanterns_The_Screen_Edge_Cuts_In_The_Opening_Frame_Are_Gone_And_Every_Other_Stays_With_Its_Pool()
        {
            int kept = 0, gone = 0;
            foreach (int level in EarlyLevels)
            {
                BuildAt(level);
                var rim = Street.GetComponentsInChildren<Image>(true).Where(i => i.name == "Rim Lantern" && i.transform.parent == Street).ToList();
                Assert.IsNotEmpty(rim, "level " + level + ": the forest rim has its stone lanterns");
                var pools = Street.GetComponentsInChildren<Image>(true).Where(i => i.name == "LanternPool" && i.transform.parent == Street).ToList();
                foreach (Image lantern in rim)
                {
                    Rect at = InStreet(lantern.rectTransform);
                    float xMin = ScreenX(at.xMin), xMax = ScreenX(at.xMax), yMin = ScreenY(at.yMin), yMax = ScreenY(at.yMax);
                    bool onScreen = xMax > 0f && xMin < ScreenW && yMax > 0f && yMin < ScreenH;
                    float m = GardenScreen.ReadMargin;
                    bool whole = xMin >= m && xMax <= ScreenW - m && yMin >= m && yMax <= ScreenH - m;
                    bool cut = onScreen && !whole;
                    Assert.AreEqual(!cut, lantern.gameObject.activeSelf, "level " + level + ": rim lantern at " + at + " on screen " + xMin + ".." + xMax + ", " + yMin + ".." + yMax + (cut ? " is cut by the edge and goes" : " stays"));
                    Image pool = pools.FirstOrDefault(p => Vector2.Distance(p.rectTransform.anchoredPosition, lantern.rectTransform.anchoredPosition) < 1f);
                    Assert.IsNotNull(pool, "level " + level + ": the rim lantern's pool");
                    Assert.AreEqual(lantern.gameObject.activeSelf, pool.gameObject.activeSelf, "level " + level + ": the pool goes and stays with its lantern");
                    if (cut) gone++; else kept++;
                }
            }
            Assert.Greater(kept, 0, "rim lanterns that are whole stay");
            Assert.Greater(gone, 0, "the lanterns the screen edge cut are gone");
        }

        [Test]
        public void Every_Station_Stands_On_One_Pad_Style_Whatever_Its_Kind_Or_Size()
        {
            foreach (int level in EarlyLevels)
            {
                BuildAt(level);
                var floors = new List<Rect>();
                var shadows = new List<Rect>();
                for (int i = 0; i < runner.State.Plots; i++)
                {
                    Transform station = Street.Find("Station " + runner.Defs[i].Id);
                    var floor = (RectTransform)station.Find("Floor");
                    var shadow = (RectTransform)station.Find("Shadow");
                    Assert.IsTrue(floor.gameObject.activeSelf, "level " + level + ": station " + i + " stands on its pad");
                    Image art = floor.GetComponent<Image>();
                    CollectionAssert.Contains(catalog.StationPads, art.sprite, "one family of pads");
                    Assert.AreEqual(StationActorView.FloorTint, art.color, "one tint");
                    Assert.AreEqual(Palette.Alpha(Palette.Ink, StationActorView.ShadowAlpha), shadow.GetComponent<Image>().color, "one shadow");
                    floors.Add(InStreet(floor));
                    shadows.Add(InStreet(shadow));
                }
                foreach (Rect f in floors)
                {
                    Assert.AreEqual(floors[0].width, f.width, 0.5f, "level " + level + ": every pad the same width");
                    Assert.AreEqual(floors[0].height, f.height, 0.5f, "level " + level + ": every pad the same height");
                }
                foreach (Rect sh in shadows) Assert.AreEqual(shadows[0].size.x, sh.size.x, 0.5f, "level " + level + ": every pad's shadow the same size");
                Assert.AreEqual(StationActorView.FloorSize.x * GardenScreen.PadScale, floors[0].width, 0.5f, "the size three of the four early pads had");
            }
        }

        void Step(float seconds)
        {
            for (float t = 0f; t < seconds; t += 1f / 30f) screen.Advance(1f / 30f);
        }

        string StationId(int i) => GardenGrid.StationId(runner.Defs[i]);

        Rect Shifted(Rect r, Vector2 by) => new Rect(r.position + by, r.size);

        List<KeyValuePair<string, Rect>> PlayerPlaces()
        {
            var keep = new List<KeyValuePair<string, Rect>>();
            for (int i = 0; i < runner.Defs.Count; i++)
            {
                Transform station = Street.Find("Station " + runner.Defs[i].Id), front = Street.Find("Station " + runner.Defs[i].Id + " Front");
                if (station == null || !station.gameObject.activeInHierarchy) continue;
                Vector2 by = screen.StationSpot(i) - ((RectTransform)station).anchoredPosition;
                bool bought = i < runner.State.Plots;
                foreach (Transform t in new[] { station, front })
                    foreach (RectTransform part in t.GetComponentsInChildren<RectTransform>(true))
                    {
                        if (System.Array.IndexOf(StationParts, part.name) < 0) continue;
                        if (!part.gameObject.activeInHierarchy && !(bought && part.name == "Rabbit")) continue;
                        keep.Add(new KeyValuePair<string, Rect>("station " + i + " " + part.name, Shifted(InStreet(part), by)));
                    }
            }
            for (int k = 0; k < runner.State.RestSpots && k < RestSpots.Max; k++)
            {
                Vector2 seat = screen.RestSpot(k);
                keep.Add(new KeyValuePair<string, Rect>("rabbit seat " + k, new Rect(seat.x - 80f, seat.y - 20f, 160f, 160f)));
            }
            return keep;
        }

        List<KeyValuePair<string, Rect>> DecorationsStanding()
        {
            var standing = new List<KeyValuePair<string, Rect>>();
            for (int i = 0; i < Decor.Spots; i++)
            {
                Transform spot = Street.Find("Spot " + i);
                if (spot == null || !spot.gameObject.activeInHierarchy) continue;
                Vector2 by = screen.DecorSpotAt(i) - ((RectTransform)spot).anchoredPosition;
                float feet = screen.DecorSpotAt(i).y;
                foreach (RectTransform part in spot.GetComponentsInChildren<RectTransform>(false))
                {
                    if (part != spot && part.name != "Item" && part.name != "Plate") continue;
                    Rect r = Shifted(InStreet(part), by);
                    standing.Add(new KeyValuePair<string, Rect>("decoration " + i + " " + part.name, Rect.MinMaxRect(r.xMin, Mathf.Max(r.yMin, feet), r.xMax, r.yMax)));
                }
            }
            return standing;
        }

        static bool RisesInto(Rect piece, Rect standing, float margin) =>
            piece.yMax > standing.yMin + 0.01f && piece.yMin < standing.yMax && Mathf.Max(piece.xMin - standing.xMax, standing.xMin - piece.xMax) < margin;

        void AssertClustersClear(string where)
        {
            float margin = GardenScreen.ReadMargin / GardenScreen.ZoomDefault;
            int segments = Expansion.Segments(runner.State);
            float left = GardenScreen.LawnEdgeX(segments, GardenSide.Left) + (float)GardenDressing.SideInset;
            float right = GardenScreen.LawnEdgeX(segments, GardenSide.Right) - (float)GardenDressing.SideInset;
            List<KeyValuePair<string, Rect>> keep = PlayerPlaces();
            var pieces = StoneLanternPieces();
            foreach (Image piece in pieces)
            {
                Rect at = InStreet(piece.rectTransform);
                Assert.That(at.center.x, Is.InRange(left, right), where + ": " + piece.name + " keeps inside the lawn's sides");
                foreach (KeyValuePair<string, Rect> k in keep)
                    Assert.GreaterOrEqual(Apart(at, k.Value), margin, where + ": " + piece.name + " at " + at + " and " + k.Key + " at " + k.Value);
                foreach (KeyValuePair<string, Rect> d in DecorationsStanding())
                    Assert.IsFalse(RisesInto(at, d.Value, margin), where + ": " + piece.name + " at " + at + " rises into " + d.Key + " standing at " + d.Value);
                foreach (Image other in pieces)
                    if (other.transform.parent != piece.transform.parent)
                        Assert.GreaterOrEqual(Apart(at, InStreet(other.rectTransform)), margin, where + ": two clusters meet");
            }
        }

        void SweepEveryTile(string id, int level)
        {
            GardenGrid grid = runner.State.Grid;
            foreach (Hex to in GardenGrid.Strip(grid.Segments))
            {
                Hex from = grid.TileOf(id).Value;
                if (!grid.Move(from, to)) continue;
                screen.Refresh();
                Step(0.4f);
                Assert.AreEqual(to, grid.TileOf(id).Value, "the player's place stays where it was put");
                AssertClustersClear("level " + level + ", " + id + " on " + to);
            }
        }

        [Test]
        public void Every_Cluster_Gives_Way_To_A_Station_On_Any_Tile_The_Player_Can_Use_At_Every_Early_Level()
        {
            foreach (int level in EarlyLevels)
            {
                BuildAt(level);
                for (int i = 0; i < runner.State.Plots; i += 2) SweepEveryTile(StationId(i), level);
            }
        }

        [Test]
        public void Every_Cluster_Gives_Way_To_A_Decoration_And_Its_Empty_Spots_On_Any_Tile_At_Every_Early_Level()
        {
            foreach (int level in EarlyLevels)
            {
                BuildAt(level);
                GameState s = runner.State;
                s.DecorOwned[Decor.IndexOf("tham-picnic")] = 1;
                s.DecorOwned[Decor.IndexOf("den-da")] = 1;
                s.DecorSpots[0] = "tham-picnic";
                GardenGrid.SettleDecor(s);
                screen.Refresh();
                Step(0.4f);
                AssertClustersClear("level " + level + ", a decoration and the empty spots waiting for the other");
                SweepEveryTile(GardenGrid.DecorId(0), level);
            }
        }

        [Test]
        public void A_Station_Dropped_On_A_Cluster_In_Arrange_Mode_While_The_Garden_Runs_Moves_The_Cluster_Once_And_Keeps_The_Drop()
        {
            BuildAt(4);
            screen.Shell.StartGame();
            Step(1.2f);
            float? home = screen.ClusterShift(0);
            Assert.AreEqual(0f, home, "the cluster stands at home in the default garden");
            GardenGrid grid = runner.State.Grid;
            string id = StationId(1);
            Vector2 lantern = Street.Find("Stone Lanterns/Cluster 0/StoneLantern").GetComponent<RectTransform>().anchoredPosition;
            Hex target = default;
            float best = float.MaxValue;
            foreach (Hex h in screen.LayoutEmptyTiles())
            {
                if (!grid.KeepsStationsApart(id, h)) continue;
                float d = Vector2.Distance(GardenScreen.CellToWorld(h), lantern);
                if (d < best) { best = d; target = h; }
            }
            Assert.Less(best, 300f, "a tile by the cluster to drop on");
            screen.EnterLayoutMode();
            Hex from = grid.TileOf(id).Value;
            screen.LookAt(GardenScreen.CellToWorld(from));
            screen.SimulateLayoutPress(screen.LayoutViewPoint(from));
            Step(GardenScreen.LayoutHoldSeconds + 0.05f);
            Vector2 drop = screen.LayoutViewPoint(target);
            screen.SimulateLayoutDrag((screen.LayoutViewPoint(from) + drop) / 2f);
            screen.SimulateLayoutDrag(drop);
            screen.SimulateLayoutRelease(drop);
            Step(0.5f);
            Assert.AreEqual(target, grid.TileOf(id).Value, "the station stands where the player dropped it");
            float? moved = screen.ClusterShift(0);
            Assert.AreNotEqual(home, moved, "the cluster gave way");
            AssertClustersClear("arranging, station 1 on " + target);
            RectTransform group = (RectTransform)Street.Find("Stone Lanterns/Cluster 0");
            Vector2 settled = group.anchoredPosition;
            for (int f = 0; f < 30; f++)
            {
                screen.Advance(1f / 30f);
                Assert.AreEqual(settled, group.anchoredPosition, "the cluster stays put once it has moved");
            }
            screen.ExitLayoutMode();
            Step(0.5f);
            Assert.AreEqual(target, grid.TileOf(id).Value);
            Assert.AreEqual(moved, screen.ClusterShift(0), "the same place after Done as while arranging");
            AssertClustersClear("after Done, station 1 on " + target);
        }

        [Test]
        public void Every_Rabbit_Stands_On_Its_Pad_Clear_Of_Its_Prop()
        {
            foreach (int level in new[] { 2, 7 })
            {
                BuildAt(level);
                for (int i = 0; i < runner.State.Plots; i++)
                {
                    Transform station = Street.Find("Station " + runner.Defs[i].Id);
                    Rect floor = InStreet((RectTransform)station.Find("Floor"));
                    Rect prop = InStreet((RectTransform)station.Find("Prop"));
                    Rect feet = InStreet((RectTransform)station.Find("RabbitShade"));
                    Assert.GreaterOrEqual(feet.xMin, floor.xMin, "level " + level + ": station " + i + "'s rabbit stands inside its pad's left rim");
                    Assert.LessOrEqual(feet.xMax, prop.xMin, "level " + level + ": station " + i + "'s rabbit stands clear of its prop");
                    Assert.That(feet.center.y, Is.InRange(floor.yMin, floor.yMax), "level " + level + ": station " + i + "'s rabbit stands on the pad");
                }
            }
        }

        int[] ShownClustersAt(int level)
        {
            int segments = Expansion.Segments(runner.State);
            var open = new List<int>();
            for (int n = 0; n < GardenDressing.Clusters.Length; n++) if (GardenDressing.Clusters[n].Segment <= segments) open.Add(n);
            return open.ToArray();
        }

        void AssertEveryOpenClusterAtHome(int level, string where)
        {
            int[] open = ShownClustersAt(level);
            Assert.AreEqual(level >= 6 ? 4 : level >= 3 ? 3 : 2, open.Length, "level " + level + ": clusters of the open land");
            foreach (int n in open)
            {
                Assert.AreEqual(0f, screen.ClusterShift(n), "level " + level + ", " + where + ": cluster " + n + " stays at home");
                Transform lantern = Street.Find("Stone Lanterns/Cluster " + n + "/StoneLantern");
                Assert.IsTrue(lantern.gameObject.activeInHierarchy, "level " + level + ", " + where + ": cluster " + n + " is drawn");
                LanternCluster cluster = GardenDressing.Clusters[n];
                DressingSpot spot = System.Array.Find(cluster.Pieces, p => p.Piece == DressingKind.StoneLantern);
                Rect at = InStreet((RectTransform)lantern);
                Assert.AreEqual(GardenScreen.CellToWorld(new Hex(0, 0)).x + (float)spot.X, at.center.x, 0.5f, "level " + level + ", " + where + ": cluster " + n + "'s lantern on its home spot");
            }
            AssertClustersClear("level " + level + ", " + where);
        }

        [Test]
        public void Decoration_Spots_On_The_Row_Above_Leave_Every_Cluster_At_Home_At_Every_Early_Level()
        {
            foreach (int level in EarlyLevels)
            {
                BuildAt(level);
                GameState s = runner.State;
                s.DecorOwned[Decor.IndexOf("den-da")] = 1;
                GardenGrid.SettleDecor(s);
                screen.Refresh();
                Step(0.4f);
                Assert.IsTrue(Decor.ShowEmptySpots(s), "a decoration owned but not placed shows every empty spot");
                AssertEveryOpenClusterAtHome(level, "a decoration owned, every empty spot showing");

                s.DecorSpots[1] = "den-da";
                GardenGrid.SettleDecor(s);
                screen.Refresh();
                Step(0.4f);
                Assert.AreEqual(GardenGrid.DefaultDecorTile(1), s.Grid.TileOf(GardenGrid.DecorId(1)).Value, "the decoration stands on its default spot");
                AssertEveryOpenClusterAtHome(level, "a stone lantern placed on default spot 1");
            }
        }
    }
}
