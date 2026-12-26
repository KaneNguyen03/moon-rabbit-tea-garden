using System;
using System.Collections.Generic;

namespace VuonTra.Core
{
    public enum DressingKind { StoneLantern, Planter, Mushrooms }

    public struct DressingSpot
    {
        public DressingKind Piece;
        public double X, Y;
        public DressingSpot(DressingKind piece, double x, double y) { Piece = piece; X = x; Y = y; }
    }

    public struct DressingBox
    {
        public double XMin, YMin, XMax, YMax;
        public DressingBox(double xMin, double yMin, double xMax, double yMax) { XMin = xMin; YMin = yMin; XMax = xMax; YMax = yMax; }
        public DressingBox Shifted(double x) => new DressingBox(XMin + x, YMin, XMax + x, YMax);
        public double Apart(DressingBox o) => Math.Max(Math.Max(XMin - o.XMax, o.XMin - XMax), Math.Max(YMin - o.YMax, o.YMin - YMax));
        public double ApartAcross(DressingBox o) => Math.Max(XMin - o.XMax, o.XMin - XMax);
        public bool OverlapsUpDown(DressingBox o) => YMax > o.YMin && YMin < o.YMax;
        public static DressingBox Around(double x, double y, double halfWidth, double below, double above) => new DressingBox(x - halfWidth, y - below, x + halfWidth, y + above);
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
            new DressingSpot(DressingKind.Planter, planter, LanternFoot + 15d),
            new DressingSpot(DressingKind.StoneLantern, lantern, LanternFoot),
            new DressingSpot(DressingKind.Mushrooms, mushrooms, LanternFoot - 28d));

        public const double ShiftStep = GardenGrid.PitchX / 2d;
        public const int MostShiftSteps = 12;

        public static IEnumerable<double> Shifts(LanternCluster cluster)
        {
            double outward = cluster.Pieces.Length > 0 && cluster.Pieces[0].X < 0d ? -1d : 1d;
            yield return 0d;
            for (int k = 1; k <= MostShiftSteps; k++)
            {
                yield return outward * k * ShiftStep;
                yield return -outward * k * ShiftStep;
            }
        }

        public static bool FitsLawn(LanternCluster cluster, int segments, double shift)
        {
            double left = LawnEdgeX(segments, GardenSide.Left) + SideInset, right = LawnEdgeX(segments, GardenSide.Right) - SideInset;
            foreach (DressingSpot piece in cluster.Pieces)
                if (piece.X + shift < left || piece.X + shift > right) return false;
            return true;
        }

        public static double?[] Place(int segments, IReadOnlyList<DressingBox> homes, IReadOnlyList<DressingBox> blockers, double margin) =>
            Place(segments, homes, blockers, new DressingBox[0], margin);

        public static double?[] Place(int segments, IReadOnlyList<DressingBox> homes, IReadOnlyList<DressingBox> blockers, IReadOnlyList<DressingBox> standing, double margin)
        {
            var placed = new double?[Clusters.Length];
            var taken = new List<DressingBox>();
            for (int n = 0; n < Clusters.Length && n < homes.Count; n++)
            {
                LanternCluster cluster = Clusters[n];
                if (cluster.Segment > segments) continue;
                foreach (double shift in Shifts(cluster))
                {
                    if (!FitsLawn(cluster, segments, shift)) continue;
                    DressingBox at = homes[n].Shifted(shift);
                    if (Meets(at, blockers, margin) || Meets(at, taken, margin) || RisesInto(at, standing, margin)) continue;
                    placed[n] = shift;
                    taken.Add(at);
                    break;
                }
            }
            return placed;
        }

        static bool Meets(DressingBox at, IReadOnlyList<DressingBox> others, double margin)
        {
            foreach (DressingBox o in others) if (at.Apart(o) < margin) return true;
            return false;
        }

        public static bool RisesInto(DressingBox at, IReadOnlyList<DressingBox> standing, double margin)
        {
            foreach (DressingBox o in standing) if (at.OverlapsUpDown(o) && at.ApartAcross(o) < margin) return true;
            return false;
        }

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
