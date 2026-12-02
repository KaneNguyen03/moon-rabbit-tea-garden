using NUnit.Framework;

namespace VuonTra.Core.Tests
{
    public class DaylightTests
    {
        [TestCase(0.0, DayPhase.Night)]
        [TestCase(4.99, DayPhase.Night)]
        [TestCase(5.0, DayPhase.Dawn)]
        [TestCase(6.5, DayPhase.Dawn)]
        [TestCase(7.0, DayPhase.Day)]
        [TestCase(13.0, DayPhase.Day)]
        [TestCase(17.0, DayPhase.Dusk)]
        [TestCase(18.9, DayPhase.Dusk)]
        [TestCase(19.0, DayPhase.Night)]
        [TestCase(23.5, DayPhase.Night)]
        [TestCase(25.0, DayPhase.Night)]
        [TestCase(-1.0, DayPhase.Night)]
        public void The_Hour_Names_The_Phase(double hour, DayPhase phase)
        {
            Assert.AreEqual(phase, Daylight.PhaseAt(hour));
        }

        [Test]
        public void Night_Is_Full_At_Night_Never_Below_The_Floor_And_Ramps_Through_Dusk_And_Dawn()
        {
            Assert.AreEqual(1d, Daylight.NightAt(22), 1e-9);
            Assert.AreEqual(Daylight.DayFloor, Daylight.NightAt(12), 1e-9, "a moon garden still, even at noon");
            Assert.AreEqual(Daylight.DayFloor, Daylight.NightAt(17), 1e-9);
            Assert.AreEqual((Daylight.DayFloor + 1d) / 2d, Daylight.NightAt(18), 1e-9, "halfway through dusk");
            Assert.AreEqual(1d, Daylight.NightAt(5), 1e-9);
            Assert.AreEqual((Daylight.DayFloor + 1d) / 2d, Daylight.NightAt(6), 1e-9, "halfway through dawn");
            for (double h = 0; h < 24; h += 0.25)
            {
                Assert.GreaterOrEqual(Daylight.NightAt(h), Daylight.DayFloor - 1e-9, "hour " + h);
                Assert.LessOrEqual(Daylight.NightAt(h), 1d + 1e-9, "hour " + h);
            }
        }

        [Test]
        public void Fireflies_Are_All_Out_At_Night_Half_In_The_Half_Light_And_A_Few_By_Day()
        {
            Assert.AreEqual(22, Daylight.FirefliesAt(23, 22));
            Assert.AreEqual(11, Daylight.FirefliesAt(18, 22));
            Assert.AreEqual(11, Daylight.FirefliesAt(6, 22));
            Assert.AreEqual(3, Daylight.FirefliesAt(12, 22));
            Assert.AreEqual(2, Daylight.FirefliesAt(12, 4), "never fewer than two");
        }

        const int Lamps = 64;

        [TestCase(7.9)]
        [TestCase(9.0)]
        [TestCase(12.0)]
        [TestCase(15.0)]
        [TestCase(16.0)]
        public void By_Day_Every_Lamp_Burns_Low_At_A_Tenth(double hour)
        {
            for (int lamp = 0; lamp < Lamps; lamp++)
                Assert.AreEqual(0.10, Daylight.LampAt(hour, lamp), 1e-9, "lamp " + lamp + " at " + hour);
        }

        [TestCase(17.84)]
        [TestCase(19.0)]
        [TestCase(22.0)]
        [TestCase(0.0)]
        [TestCase(3.0)]
        [TestCase(5.5)]
        public void At_Night_Every_Lamp_Burns_Full(double hour)
        {
            for (int lamp = 0; lamp < Lamps; lamp++)
                Assert.AreEqual(1.0, Daylight.LampAt(hour, lamp), 1e-9, "lamp " + lamp + " at " + hour);
        }

        [Test]
        public void The_First_Lamp_Rises_From_Four_To_Half_Past_Five_And_Falls_From_Half_Past_Five_To_Half_Past_Seven()
        {
            Assert.AreEqual(0.0, Daylight.LampDelay(0), 1e-12);
            Assert.AreEqual(0.10, Daylight.LampAt(16.0, 0), 1e-9);
            Assert.AreEqual(0.55, Daylight.LampAt(16.75, 0), 1e-9, "halfway up at a quarter to five");
            Assert.AreEqual(1.0, Daylight.LampAt(17.5, 0), 1e-9);
            Assert.AreEqual(1.0, Daylight.LampAt(5.5, 0), 1e-9);
            Assert.AreEqual(0.55, Daylight.LampAt(6.5, 0), 1e-9, "halfway down at half past six");
            Assert.AreEqual(0.10, Daylight.LampAt(7.5, 0), 1e-9);
            Assert.AreEqual(Daylight.LampAt(17.0, 0), Daylight.LampAt(41.0, 0), 1e-12, "the same hour the next day");
        }

        [Test]
        public void Each_Lamp_Lights_And_Dims_Smoothly_With_No_Step()
        {
            for (int lamp = 0; lamp < 8; lamp++)
            {
                double before = Daylight.LampAt(15.5, lamp);
                for (double h = 15.5; h <= 19.5; h += 1.0 / 120.0)
                {
                    double now = Daylight.LampAt(h, lamp);
                    Assert.GreaterOrEqual(now, before - 1e-12, "lamp " + lamp + " never dims in the evening, " + h);
                    Assert.LessOrEqual(now - before, 0.02, "and never jumps, " + h);
                    before = now;
                }
                before = Daylight.LampAt(5.0, lamp);
                for (double h = 5.0; h <= 8.5; h += 1.0 / 120.0)
                {
                    double now = Daylight.LampAt(h, lamp);
                    Assert.LessOrEqual(now, before + 1e-12, "lamp " + lamp + " never brightens in the morning, " + h);
                    Assert.LessOrEqual(before - now, 0.02, "and never jumps, " + h);
                    before = now;
                }
            }
            Assert.Less(Daylight.LampAt(16.0 + 1.0 / 60.0, 0) - 0.10, 0.002, "it comes on gently");
            Assert.Less(1.0 - Daylight.LampAt(17.5 - 1.0 / 60.0, 0), 0.002, "and settles gently");
        }

        [Test]
        public void Each_Lamp_Waits_Its_Own_Fixed_Zero_To_Twenty_Minutes_So_They_Light_One_By_One()
        {
            double most = 0, least = 1;
            var seen = new System.Collections.Generic.HashSet<long>();
            for (int lamp = 0; lamp < Lamps; lamp++)
            {
                double delay = Daylight.LampDelay(lamp);
                Assert.GreaterOrEqual(delay, 0.0, "lamp " + lamp);
                Assert.Less(delay, 20.0 / 60.0, "lamp " + lamp + " is late by less than twenty minutes");
                Assert.AreEqual(delay, Daylight.LampDelay(lamp), 0.0, "the same delay every time");
                Assert.IsTrue(seen.Add((long)System.Math.Round(delay * 3600.0)), "lamp " + lamp + " has a delay of its own");
                if (lamp < 6) { most = System.Math.Max(most, delay); least = System.Math.Min(least, delay); }
                for (double h = 15.0; h < 20.0; h += 0.1)
                    Assert.AreEqual(Daylight.LampAt(h, 0), Daylight.LampAt(h + delay, lamp), 1e-9, "lamp " + lamp + " follows the first lamp, late, " + h);
                for (double h = 5.0; h < 8.0; h += 0.1)
                    Assert.AreEqual(Daylight.LampAt(h, 0), Daylight.LampAt(h + delay, lamp), 1e-9, "lamp " + lamp + " follows the first lamp, late, " + h);
            }
            Assert.GreaterOrEqual(most - least, 15.0 / 60.0, "even six lamps spread over at least a quarter of an hour");
        }

        [Test]
        public void At_Five_In_The_Evening_The_Lamps_Burn_At_Least_A_Quarter_Brighter_Than_At_Seven_In_The_Morning()
        {
            for (int lamps = 4; lamps <= 16; lamps += 4)
            {
                double evening = 0, morning = 0;
                for (int lamp = 0; lamp < lamps; lamp++)
                {
                    evening += Daylight.LampAt(17.0, lamp) / lamps;
                    morning += Daylight.LampAt(7.0, lamp) / lamps;
                }
                Assert.GreaterOrEqual(evening - morning, 0.25, lamps + " lamps: " + evening + " at five against " + morning + " at seven");
            }
        }

        [Test]
        public void A_Lamps_Pool_Spreads_From_Seven_Eighths_Of_Its_Width_By_Day_To_A_Tenth_Wider_At_Night()
        {
            Assert.AreEqual(0.875, Daylight.LampPoolScale(Daylight.LampAt(12.0, 3)), 1e-9);
            Assert.AreEqual(1.1, Daylight.LampPoolScale(Daylight.LampAt(22.0, 3)), 1e-9);
            Assert.AreEqual(0.85 + 0.25 * 0.55, Daylight.LampPoolScale(0.55), 1e-9);
            for (double h = 15.0; h < 19.0; h += 0.25)
                Assert.GreaterOrEqual(Daylight.LampPoolScale(Daylight.LampAt(h + 0.25, 0)), Daylight.LampPoolScale(Daylight.LampAt(h, 0)), "it spreads as the lamp brightens, " + h);
        }
    }
}
