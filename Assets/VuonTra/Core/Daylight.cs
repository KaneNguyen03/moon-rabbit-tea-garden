using System;

namespace VuonTra.Core
{
    public enum DayPhase
    {
        Dusk,
        Night,
        Dawn,
        Day
    }

    public static class Daylight
    {
        public const double DuskStart = 17, NightStart = 19, DawnStart = 5, DayStart = 7;
        public const double DayFloor = 0.35;

        static double Wrap(double hour) => ((hour % 24d) + 24d) % 24d;

        public static DayPhase PhaseAt(double hour)
        {
            hour = Wrap(hour);
            if (hour >= DuskStart && hour < NightStart) return DayPhase.Dusk;
            if (hour >= NightStart || hour < DawnStart) return DayPhase.Night;
            if (hour >= DawnStart && hour < DayStart) return DayPhase.Dawn;
            return DayPhase.Day;
        }

        public static double NightAt(double hour)
        {
            hour = Wrap(hour);
            switch (PhaseAt(hour))
            {
                case DayPhase.Night: return 1d;
                case DayPhase.Day: return DayFloor;
                case DayPhase.Dusk: return DayFloor + (1d - DayFloor) * (hour - DuskStart) / (NightStart - DuskStart);
                default: return 1d - (1d - DayFloor) * (hour - DawnStart) / (DayStart - DawnStart);
            }
        }

        public const double LampLow = 0.10;
        public const double LampRiseStart = 16, LampRiseEnd = 17.5, LampFallStart = 5.5, LampFallEnd = 7.5;
        public const double LampStagger = 20d / 60d;
        const double GoldenFraction = 0.6180339887498949;

        public static double LampDelay(int lamp)
        {
            double spread = lamp * GoldenFraction;
            return (spread - Math.Floor(spread)) * LampStagger;
        }

        public static double LampAt(double hour, int lamp)
        {
            hour = Wrap(hour - LampDelay(lamp));
            if (hour >= LampRiseStart && hour < LampRiseEnd)
                return LampLow + (1d - LampLow) * Smooth((hour - LampRiseStart) / (LampRiseEnd - LampRiseStart));
            if (hour >= LampFallStart && hour < LampFallEnd)
                return 1d - (1d - LampLow) * Smooth((hour - LampFallStart) / (LampFallEnd - LampFallStart));
            return hour >= LampFallEnd && hour < LampRiseStart ? LampLow : 1d;
        }

        static double Smooth(double t) => t * t * (3d - 2d * t);

        public static double LampPoolScale(double level) => 0.85 + 0.25 * level;

        public static int FirefliesAt(double hour, int all)
        {
            switch (PhaseAt(hour))
            {
                case DayPhase.Night: return all;
                case DayPhase.Day: return Math.Max(2, all / 6);
                default: return all / 2;
            }
        }
    }
}
