using System;
using System.Collections.Generic;

namespace VuonTra.Core
{
    public enum DressingPiece { StoneLantern, Planter, Mushrooms }

    public struct DressingSpot
    {
        public DressingPiece Piece;
        public double X, Y;
        public DressingSpot(DressingPiece piece, double x, double y) { Piece = piece; X = x; Y = y; }
    }

    public sealed class LanternCluster
    {
        public readonly int Segment;
        public readonly DressingSpot[] Pieces;
        public LanternCluster(int segment, params DressingSpot[] pieces) { Segment = segment; Pieces = pieces; }
    }

    public static class GardenDressing
    {
        public const double OpeningShare = 0.45;
        public const double LockedBandShare = 0.25, LockedBandMost = 360d;
        public const double MostApart = 180d, SideInset = 120d, EdgeReach = 80d, MostPastEdge = 100d, DecorSpotClearance = 150d;
        public const double LanternFoot = -750d;

        public static readonly LanternCluster[] Clusters =
        {
            Cluster(0, -330d, -415d, -250d),
            Cluster(0, 330d, 245d, 410d),
            Cluster(1, 820d, 735d, 900d),
            Cluster(2, -820d, -905d, -740d),
        };

        static LanternCluster Cluster(int segment, double lantern, double planter, double mushrooms) => new LanternCluster(segment,
            new DressingSpot(DressingPiece.Planter, planter, LanternFoot + 15d),
            new DressingSpot(DressingPiece.StoneLantern, lantern, LanternFoot),
            new DressingSpot(DressingPiece.Mushrooms, mushrooms, LanternFoot - 28d));

        public static IEnumerable<LanternCluster> Shown(int segments)
        {
            foreach (LanternCluster cluster in Clusters) if (cluster.Segment <= segments) yield return cluster;
        }

        public static double LawnEdgeX(int segments, GardenSide side) =>
            (GardenGrid.Reach(segments, side == GardenSide.Left ? GardenSide.Left : GardenSide.Right) + 1) * GardenGrid.PitchX / 2d * (side == GardenSide.Left ? -1d : 1d);

        public static double LawnEdgeY(int segments, GardenSide side) =>
            (GardenGrid.Reach(segments, side == GardenSide.Down ? GardenSide.Down : GardenSide.Up) + 0.5d) * GardenGrid.PitchY * (side == GardenSide.Down ? -1d : 1d);
    }
}
