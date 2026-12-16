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
                Assert.AreEqual(1, Array.FindAll(cluster.Pieces, p => p.Piece == DressingPiece.StoneLantern).Length, "one stone lantern a cluster");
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
    }
}
