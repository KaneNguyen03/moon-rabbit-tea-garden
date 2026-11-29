using System;
using System.Collections.Generic;

namespace VuonTra.Core
{
    public enum StandRole
    {
        Rabbit,
        Station,
        Counter,
        LampPost,
        Aquarium,
        Mortar,
        Tree,
        Dressing,
    }

    public enum StandLook
    {
        Land,
        Unbuilt,
        Open,
    }

    public readonly struct StandRange
    {
        public readonly double Low, High;
        public StandRange(double low, double high) { Low = low; High = high; }
        public double Middle => (Low + High) / 2d;
        public double Clamp(double ratio) => ratio < Low ? Low : ratio > High ? High : ratio;
        public bool Holds(double ratio) => ratio >= Low * (1d - GardenStands.Give) && ratio <= High * (1d + GardenStands.Give);
    }

    public enum GardenFixture
    {
        Mortar,
        Shop,
        Aquarium,
    }

    public readonly struct StationPair
    {
        public readonly int From, To;
        public StationPair(int from, int to) { From = from; To = to; }
    }

    public static class GardenStands
    {
        public const int LabelsAtDefault = 4;

        public const double Give = 0.15d;

        public static readonly StationPair[] Paths =
        {
            new StationPair(0, 4), new StationPair(0, 6), new StationPair(0, 2), new StationPair(0, 7),
            new StationPair(4, 9), new StationPair(2, 11),
        };

        public static StandRange Range(StandRole role) => role switch
        {
            StandRole.Station => new StandRange(0.8d, 1.3d),
            StandRole.Counter => new StandRange(1.8d, 2.2d),
            StandRole.LampPost => new StandRange(1.4d, 1.4d),
            StandRole.Aquarium => new StandRange(0.9d, 0.9d),
            StandRole.Mortar => new StandRange(0.7d, 0.7d),
            StandRole.Tree => new StandRange(2.5d, 3.5d),
            StandRole.Dressing => new StandRange(0.3d, 0.7d),
            _ => new StandRange(1d, 1d),
        };

        public static double Metres(StandRole role, double ratio, double rabbitMetres) => Range(role).Clamp(ratio) * rabbitMetres;

        public static int Shown(IReadOnlyList<StationDef> defs, GameState s)
        {
            int open = 0;
            for (int i = 0; i < defs.Count; i++) if (s.Levels[i] > 0) open = i + 1;
            return Math.Min(defs.Count, Math.Min(s.Plots + 1, open + 2));
        }

        public static bool Standing(IReadOnlyList<StationDef> defs, GameState s, int shown, int index) =>
            index >= 0 && index < shown && !Layout.IsStored(defs, s, index);

        public static StandLook Look(GameState s, int index) =>
            index >= s.Plots ? StandLook.Land : s.Levels[index] <= 0 ? StandLook.Unbuilt : StandLook.Open;

        public static Hex StationTile(IReadOnlyList<StationDef> defs, GameState s, int index) =>
            s.Grid != null && s.Grid.TryTileOf(defs[index].GridId, out Hex tile) ? tile : GardenGrid.DefaultStationTile(index);

        public static Hex PropTile(GameState s, string id) =>
            s.Grid != null && s.Grid.TryTileOf(id, out Hex tile) ? tile : GardenGrid.DefaultTile(id, null);

        public static void Workers(GameState s, long[] into)
        {
            Array.Clear(into, 0, into.Length);
            foreach (Rabbit rabbit in s.Rabbits)
                if (rabbit.Station >= 0 && rabbit.Station < into.Length && into[rabbit.Station] == 0) into[rabbit.Station] = rabbit.Id;
        }

        public static GroundPoint Aside(GroundPoint from, GroundPoint to, double aside)
        {
            double dx = to.X - from.X, dz = to.Z - from.Z, length = Math.Sqrt(dx * dx + dz * dz);
            var mid = new GroundPoint((from.X + to.X) / 2d, (from.Z + to.Z) / 2d);
            if (length <= 0d) return mid;
            double px = -dz / length, pz = dx / length;
            if (px * mid.X + pz * mid.Z < 0d) { px = -px; pz = -pz; }
            return new GroundPoint(mid.X + px * aside, mid.Z + pz * aside);
        }

        public static Hex FixtureTile(GameState s, GardenFixture fixture) => fixture switch
        {
            GardenFixture.Mortar => PropTile(s, GardenGrid.MortarId),
            GardenFixture.Shop => PropTile(s, GardenGrid.ShopId),
            _ => GardenGrid.TankTile,
        };

        public static bool FixtureShown(GameState s, GardenFixture fixture) => fixture switch
        {
            GardenFixture.Mortar => Pounding.Unlocked(s),
            GardenFixture.Aquarium => Fishing.Unlocked(s),
            _ => true,
        };

        public static void TreeRow(GroundRect shore, double spacing, double behind, List<GroundPoint> into)
        {
            if (spacing <= 0d) return;
            int count = (int)Math.Floor(shore.Width / spacing) + 1;
            double start = shore.Centre.X - (count - 1) * spacing / 2d;
            for (int n = 0; n < count; n++)
                into.Add(new GroundPoint(start + n * spacing, shore.MaxZ + behind + (n % 2 == 0 ? 0d : behind / 2d)));
        }

        public static GroundPoint Bend(GroundPoint from, GroundPoint to, double share, int side)
        {
            double dx = to.X - from.X, dz = to.Z - from.Z, length = Math.Sqrt(dx * dx + dz * dz);
            var mid = new GroundPoint((from.X + to.X) / 2d, (from.Z + to.Z) / 2d);
            if (length <= 0d || share == 0d) return mid;
            double sign = side % 2 == 0 ? 1d : -1d;
            return new GroundPoint(mid.X - dz * share * sign, mid.Z + dx * share * sign);
        }

        public static GroundPoint OutsideBend(GroundPoint from, GroundPoint bend, GroundPoint to, double aside)
        {
            GroundPoint middle = OnCurve(from, bend, to, 0.5d);
            double dx = bend.X - (from.X + to.X) / 2d, dz = bend.Z - (from.Z + to.Z) / 2d, length = Math.Sqrt(dx * dx + dz * dz);
            if (length <= 0d) return Aside(from, to, aside);
            return new GroundPoint(middle.X + dx / length * aside, middle.Z + dz / length * aside);
        }

        public const int LampTries = 6;
        static readonly double[] LampAlong = { 0.5d, 0.65d, 0.35d };

        public static void LampSpots(GroundPoint from, GroundPoint bend, GroundPoint to, double aside, List<GroundPoint> into)
        {
            double ox = bend.X - (from.X + to.X) / 2d, oz = bend.Z - (from.Z + to.Z) / 2d;
            foreach (double t in LampAlong)
            {
                GroundPoint on = OnCurve(from, bend, to, t);
                double tx = (1d - t) * (bend.X - from.X) + t * (to.X - bend.X), tz = (1d - t) * (bend.Z - from.Z) + t * (to.Z - bend.Z);
                double length = Math.Sqrt(tx * tx + tz * tz);
                if (length <= 0d)
                {
                    into.Add(on);
                    into.Add(on);
                    continue;
                }
                double nx = -tz / length, nz = tx / length;
                if (nx * ox + nz * oz < 0d || (ox == 0d && oz == 0d && nx * on.X + nz * on.Z < 0d)) { nx = -nx; nz = -nz; }
                into.Add(new GroundPoint(on.X + nx * aside, on.Z + nz * aside));
                into.Add(new GroundPoint(on.X - nx * aside, on.Z - nz * aside));
            }
        }

        public static GroundPoint OnCurve(GroundPoint from, GroundPoint bend, GroundPoint to, double t)
        {
            double a = (1d - t) * (1d - t), b = 2d * (1d - t) * t, c = t * t;
            return new GroundPoint(a * from.X + b * bend.X + c * to.X, a * from.Z + b * bend.Z + c * to.Z);
        }

        public static int CurvePoints(GroundPoint from, GroundPoint bend, GroundPoint to, double step, List<GroundPoint> into)
        {
            double chord = Math.Sqrt((to.X - from.X) * (to.X - from.X) + (to.Z - from.Z) * (to.Z - from.Z));
            double around = chord + Math.Sqrt((bend.X - (from.X + to.X) / 2d) * (bend.X - (from.X + to.X) / 2d) + (bend.Z - (from.Z + to.Z) / 2d) * (bend.Z - (from.Z + to.Z) / 2d));
            if (step <= 0d || chord <= 0d) return 0;
            int count = Math.Max(2, (int)Math.Ceiling(around / step) + 1);
            for (int n = 0; n < count; n++) into.Add(OnCurve(from, bend, to, (double)n / (count - 1)));
            return count;
        }

        public static int PathPieces(GroundPoint from, GroundPoint to, double pieceLength, List<GroundPoint> into)
        {
            double dx = to.X - from.X, dz = to.Z - from.Z, length = Math.Sqrt(dx * dx + dz * dz);
            if (pieceLength <= 0d || length <= 0d) return 0;
            int count = (int)Math.Ceiling(length / pieceLength);
            for (int n = 0; n < count; n++)
            {
                double t = (n + 0.5d) / count;
                into.Add(new GroundPoint(from.X + dx * t, from.Z + dz * t));
            }
            return count;
        }
    }
}
