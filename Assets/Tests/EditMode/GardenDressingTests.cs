using System;
using NUnit.Framework;

namespace VuonTra.Core.Tests
{
    public class GardenDressingTests
    {
        static readonly int[] EarlyLevels = { 2, 3, 4, 5, 6, 7 };

        static int SegmentsAt(int level)
        {
            int open = 0;
            while (Expansion.Segment(open + 1) != null && Expansion.Segment(open + 1).NeedLevel <= level) open++;
            return open;
        }

        static double Apart(DressingSpot a, DressingSpot b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

        [Test]
        public void The_Early_Garden_Opens_Its_Land_At_Levels_Three_And_Six()
        {
            CollectionAssert.AreEqual(new[] { 0, 1, 1, 1, 2, 2 }, Array.ConvertAll(EarlyLevels, SegmentsAt));
        }

        [Test]
        public void Every_Stone_Lantern_Stands_In_A_Cluster_Of_Two_Or_Three_Pieces_No_More_Than_180_Apart()
        {
            foreach (LanternCluster cluster in GardenDressing.Clusters)
            {
                Assert.That(cluster.Pieces.Length, Is.InRange(2, 3));
                Assert.AreEqual(1, Array.FindAll(cluster.Pieces, p => p.Piece == DressingKind.StoneLantern).Length, "one stone lantern a cluster");
                foreach (DressingSpot a in cluster.Pieces)
                    foreach (DressingSpot b in cluster.Pieces)
                        Assert.LessOrEqual(Apart(a, b), GardenDressing.MostApart, a.Piece + " and " + b.Piece);
            }
        }

        [Test]
        public void At_Every_Early_Level_The_Clusters_Shown_Stand_On_The_Open_Lawns_Lower_Edge_Clear_Of_Its_Sides()
        {
            foreach (int level in EarlyLevels)
            {
                int segments = SegmentsAt(level);
                double left = GardenDressing.LawnEdgeX(segments, GardenSide.Left) + GardenDressing.SideInset;
                double right = GardenDressing.LawnEdgeX(segments, GardenSide.Right) - GardenDressing.SideInset;
                double edge = GardenDressing.LawnEdgeY(segments, GardenSide.Down);
                int shown = 0, deepInLockedLand = 0;
                foreach (LanternCluster cluster in GardenDressing.Shown(segments))
                {
                    shown++;
                    bool deep = false;
                    foreach (DressingSpot piece in cluster.Pieces)
                    {
                        Assert.That(piece.X, Is.InRange(left, right), "level " + level + ": " + piece.Piece + " keeps 120 inside the lawn's sides");
                        Assert.LessOrEqual(Math.Abs(piece.Y - edge), GardenDressing.EdgeReach, "level " + level + ": " + piece.Piece + " stands at the lawn's lower edge");
                        if (piece.Y < edge - GardenDressing.EdgeReach) deep = true;
                    }
                    if (deep) deepInLockedLand++;
                }
                Assert.GreaterOrEqual(shown, 2, "level " + level + ": the lower edge has lanterns to look at");
                Assert.LessOrEqual(deepInLockedLand, 1, "level " + level + ": at most one cluster in the land still to open");
            }
        }

        [Test]
        public void No_Cluster_Reaches_More_Than_100_Past_The_Lawns_Lower_Edge_At_Any_Level()
        {
            for (int segments = 0; segments <= GardenGrid.MaxSegments; segments++)
            {
                double edge = GardenDressing.LawnEdgeY(segments, GardenSide.Down);
                foreach (LanternCluster cluster in GardenDressing.Shown(segments))
                    foreach (DressingSpot piece in cluster.Pieces)
                        Assert.LessOrEqual(edge - piece.Y, GardenDressing.MostPastEdge, segments + " segments open: " + piece.Piece + " reaches into the land still to open");
            }
            Assert.AreEqual(100d, GardenDressing.MostPastEdge, 1e-9);
        }

        [Test]
        public void No_Cluster_Piece_Stands_On_A_Decoration_Spot_The_Player_Fills()
        {
            foreach (LanternCluster cluster in GardenDressing.Clusters)
                foreach (DressingSpot piece in cluster.Pieces)
                    for (int i = 0; i < Decor.Spots; i++)
                    {
                        Hex spot = GardenGrid.DefaultDecorTile(i);
                        double dx = piece.X - GardenGrid.LocalX(spot.Q, spot.R), dy = piece.Y - GardenGrid.LocalY(spot.Q, spot.R);
                        Assert.GreaterOrEqual(Math.Sqrt(dx * dx + dy * dy), GardenDressing.DecorSpotClearance, piece.Piece + " beside decoration spot " + i);
                    }
        }

        [Test]
        public void The_Opening_Frame_Is_Pinned_To_Design_Values()
        {
            Assert.AreEqual(0.45, GardenDressing.OpeningShare, 1e-9, "the bought stations' middle at 45% of the screen's height");
            Assert.AreEqual(360d, GardenDressing.LockedBandMost, 1e-9, "at most 360 canvas units of land still to open");
            Assert.AreEqual(0.25, GardenDressing.LockedBandShare, 1e-9, "at most a quarter of the play area");
            Assert.AreEqual(180d, GardenDressing.MostApart, 1e-9);
            Assert.AreEqual(120d, GardenDressing.SideInset, 1e-9);
        }

        static DressingBox[] Homes()
        {
            var homes = new DressingBox[GardenDressing.Clusters.Length];
            for (int n = 0; n < homes.Length; n++)
            {
                double xMin = double.MaxValue, xMax = double.MinValue, yMin = double.MaxValue, yMax = double.MinValue;
                foreach (DressingSpot p in GardenDressing.Clusters[n].Pieces)
                {
                    xMin = Math.Min(xMin, p.X - 60d); xMax = Math.Max(xMax, p.X + 60d);
                    yMin = Math.Min(yMin, p.Y); yMax = Math.Max(yMax, p.Y + 150d);
                }
                homes[n] = new DressingBox(xMin, yMin, xMax, yMax);
            }
            return homes;
        }

        const double Margin = 29d;

        static DressingBox StationOn(int q, int r) => DressingBox.Around(GardenGrid.LocalX(q, r), GardenGrid.LocalY(q, r), 145d, 170d, 105d);

        [Test]
        public void With_Nothing_In_The_Way_Every_Open_Cluster_Stands_At_Home_And_Clusters_Of_Unopened_Land_Wait()
        {
            for (int segments = 0; segments <= 3; segments++)
            {
                double?[] placed = GardenDressing.Place(segments, Homes(), new DressingBox[0], Margin);
                for (int n = 0; n < placed.Length; n++)
                {
                    if (GardenDressing.Clusters[n].Segment <= segments) Assert.AreEqual(0d, placed[n], segments + " segments: cluster " + n + " at home");
                    else Assert.IsNull(placed[n], segments + " segments: cluster " + n + " waits for its land");
                }
            }
        }

        [Test]
        public void A_Cluster_Gives_Way_To_Whatever_Stands_On_Any_Lawn_Tile_And_Never_Meets_It_Or_Another_Cluster()
        {
            DressingBox[] homes = Homes();
            for (int segments = 0; segments <= 2; segments++)
                foreach (Hex h in GardenGrid.Strip(segments))
                {
                    var blockers = new[] { StationOn(h.Q, h.R) };
                    double?[] placed = GardenDressing.Place(segments, homes, blockers, Margin);
                    var taken = new System.Collections.Generic.List<DressingBox>();
                    for (int n = 0; n < placed.Length; n++)
                    {
                        if (placed[n] == null) continue;
                        DressingBox at = homes[n].Shifted(placed[n].Value);
                        Assert.GreaterOrEqual(at.Apart(blockers[0]), Margin, segments + " segments, tile " + h + ": cluster " + n);
                        foreach (DressingBox other in taken) Assert.GreaterOrEqual(at.Apart(other), Margin, segments + " segments, tile " + h + ": cluster " + n + " and another cluster");
                        Assert.IsTrue(GardenDressing.FitsLawn(GardenDressing.Clusters[n], segments, placed[n].Value), segments + " segments, tile " + h + ": cluster " + n + " keeps inside the lawn");
                        taken.Add(at);
                    }
                }
        }

        [Test]
        public void A_Cluster_In_The_Way_Moves_To_The_Nearest_Free_Place_And_Comes_Home_When_The_Way_Clears()
        {
            DressingBox[] homes = Homes();
            var onIt = new[] { StationOn(-4, 3) };
            double?[] moved = GardenDressing.Place(1, homes, onIt, Margin);
            Assert.IsNotNull(moved[0]);
            Assert.AreNotEqual(0d, moved[0].Value, "the cluster under the station gives way");
            for (double step = GardenDressing.ShiftStep; step < Math.Abs(moved[0].Value); step += GardenDressing.ShiftStep)
                foreach (double sign in new[] { -1d, 1d })
                {
                    double shift = sign * step;
                    bool free = GardenDressing.FitsLawn(GardenDressing.Clusters[0], 1, shift) && homes[0].Shifted(shift).Apart(onIt[0]) >= Margin;
                    Assert.IsFalse(free, "no nearer free place at " + shift);
                }
            CollectionAssert.AreEqual(moved, GardenDressing.Place(1, homes, onIt, Margin), "the same garden gives the same places");
            Assert.AreEqual(0d, GardenDressing.Place(1, homes, new[] { StationOn(-4, -3) }, Margin)[0], "back home once the station moves away");
        }

        [Test]
        public void A_Cluster_With_No_Free_Place_On_The_Lower_Edge_Hides()
        {
            var row = new System.Collections.Generic.List<DressingBox>();
            for (int q = -12; q <= 12; q++) row.Add(StationOn(q, 3));
            double?[] placed = GardenDressing.Place(0, Homes(), row, Margin);
            Assert.IsNull(placed[0]);
            Assert.IsNull(placed[1]);
        }

        static DressingBox[] HomesAtDrawnHeights()
        {
            var homes = new DressingBox[GardenDressing.Clusters.Length];
            for (int n = 0; n < homes.Length; n++)
            {
                double xMin = double.MaxValue, xMax = double.MinValue, yMin = double.MaxValue, yMax = double.MinValue;
                foreach (DressingSpot p in GardenDressing.Clusters[n].Pieces)
                {
                    double height = p.Piece == DressingKind.StoneLantern ? 150d : p.Piece == DressingKind.Planter ? 92d : 84d * 0.7d;
                    xMin = Math.Min(xMin, p.X - 60d); xMax = Math.Max(xMax, p.X + 60d);
                    yMin = Math.Min(yMin, p.Y); yMax = Math.Max(yMax, p.Y + height);
                }
                homes[n] = new DressingBox(xMin, yMin, xMax, yMax);
            }
            return homes;
        }

        static DressingBox SpotOn(int q, int r) => new DressingBox(GardenGrid.LocalX(q, r) - 70d, GardenGrid.LocalY(q, r), GardenGrid.LocalX(q, r) + 70d, GardenGrid.LocalY(q, r) + 140d);

        [Test]
        public void A_Cluster_Stands_In_Front_Of_Decoration_Spots_On_The_Row_Above_But_Never_Rises_Into_One()
        {
            DressingBox[] homes = HomesAtDrawnHeights();
            foreach (DressingBox home in homes) Assert.AreEqual(GardenDressing.LanternFoot + 150d, home.YMax, 1e-9, "the stone lantern's roof is a cluster's top");
            var row = new System.Collections.Generic.List<DressingBox>();
            for (int n = 0; n < Decor.Spots; n++)
            {
                Hex h = GardenGrid.DefaultDecorTile(n);
                row.Add(SpotOn(h.Q, h.R));
            }
            for (int segments = 0; segments <= 2; segments++)
            {
                double?[] placed = GardenDressing.Place(segments, homes, new DressingBox[0], row, Margin);
                for (int n = 0; n < placed.Length; n++)
                    if (GardenDressing.Clusters[n].Segment <= segments) Assert.AreEqual(0d, placed[n], segments + " segments: cluster " + n + " stays at home under the decoration spots");
            }
            var sunk = new[] { new DressingBox(-400d, -700d, -300d, -560d) };
            Assert.IsTrue(GardenDressing.RisesInto(homes[0], sunk, Margin), "a spot reaching down into the cluster's height blocks it");
            Assert.AreNotEqual(0d, GardenDressing.Place(1, homes, new DressingBox[0], sunk, Margin)[0]);
            Assert.IsFalse(GardenDressing.RisesInto(homes[0], new[] { new DressingBox(-400d, homes[0].YMax, -300d, homes[0].YMax + 140d) }, Margin), "touching the feet line does not");
        }
    }
}
