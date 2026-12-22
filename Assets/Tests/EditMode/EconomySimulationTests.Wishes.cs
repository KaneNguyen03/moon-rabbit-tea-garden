using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using VuonTra.Game;

namespace VuonTra.Core.Tests
{
    public partial class EconomySimulationTests
    {
        const double MostWishHeartShift = 0.30, MostWishIncomeShift = 0.05;
        const int MostSeedsPastWishHeartShift = 2;

        bool grantWishes, grantWishesForRuns;
        int wishesGranted, wishesMade;
        double played;
        System.Random wishRng;

        void ResetWishes(int seed)
        {
            grantWishes = grantWishesForRuns;
            wishesGranted = wishesMade = 0;
            played = 0d;
            wishRng = new System.Random(unchecked(seed * 31 + 177));
        }

        void DoWishes()
        {
            if (!grantWishes) return;
            wishesMade += Wishes.Roll(defs, likes, s, Today, played, wishRng.NextDouble).Count;
            foreach (Wish w in new List<Wish>(Wishes.Open(s))) DoWish(w);
            mods = Modifiers.From(ups, s);
        }

        void DoWish(Wish w)
        {
            Rabbit r = Rabbits.Find(s, w.Rabbit);
            if (r == null) return;
            var stations = s.Rabbits.ToDictionary(x => x.Id, x => x.Station);
            var worn = s.Items.ToDictionary(x => x.Id, x => x.WornBy);
            var grants = new List<WishGrant>();
            switch (w.Kind)
            {
                case WishKind.Station:
                    Rabbits.Assign(s, r.Id, defs.FindIndex(d => d.Id == w.Station));
                    grants.AddRange(Wishes.Check(defs, s));
                    break;
                case WishKind.Hat:
                    Item hat = s.Items.FirstOrDefault(i => i.Slot == ItemSlot.Hat);
                    if (hat != null) Items.Equip(s, hat.Id, r.Id);
                    grants.AddRange(Wishes.Check(defs, s));
                    break;
                case WishKind.Fish:
                    for (int k = Fishing.Kinds - 1; k >= Wishes.FishFrom && grants.Count == 0; k--)
                    {
                        if (s.Fish[k] <= 0) continue;
                        FeedResult fed = Fishing.Feed(s, r, k);
                        fishPoints += fed.Points;
                        grants.AddRange(Wishes.NoteFed(defs, s, r.Id, k, fed.Fed));
                    }
                    break;
                case WishKind.Pets:
                    for (int i = 0; i < Wishes.PetsWanted; i++)
                    {
                        Stroke(r);
                        grants.AddRange(Wishes.NotePet(defs, s, r.Id, Today));
                    }
                    break;
                case WishKind.RestBeside:
                    Rabbits.Assign(s, r.Id, -1);
                    Rabbits.Assign(s, w.Friend, -1);
                    grants.AddRange(Wishes.Check(defs, s));
                    break;
                default:
                    grants.AddRange(Wishes.NoteMiniGame(defs, s));
                    break;
            }
            foreach (Rabbit x in s.Rabbits)
                if (stations.TryGetValue(x.Id, out int was)) x.Station = was;
            foreach (Item item in s.Items)
                if (worn.TryGetValue(item.Id, out long by)) item.WornBy = by;
            wishesGranted += grants.Count;
        }

        sealed class WishWeek
        {
            public int Seed, MostAffection, Granted, Made;
            public double Income7;
            public Week Week;
            public double DaysToTenHearts => MostAffection <= 0 ? double.PositiveInfinity : 7d * Rabbits.PointsFor(Rabbits.HeartMax) / MostAffection;
        }

        WishWeek WishRun(int seed, bool wishes)
        {
            grantWishesForRuns = wishes;
            try
            {
                Week w = CasualWeek(false, false, true, seed);
                return new WishWeek
                {
                    Seed = seed, Week = w, Income7 = w.Income7, Granted = wishesGranted, Made = wishesMade,
                    MostAffection = s.Rabbits.Count == 0 ? 0 : s.Rabbits.Max(r => r.Affection),
                };
            }
            finally
            {
                grantWishesForRuns = false;
            }
        }

        [Test, Category("Slow"), Timeout(3600000)]
        public void Granting_Every_Wish_Brings_Ten_Hearts_No_More_Than_Thirty_Percent_Sooner_On_The_Median_And_Fifteen_Of_Seventeen_Seeds_And_Moves_No_Seeds_Income_By_More_Than_Five_Percent()
        {
            var plain = new WishWeek[Seeds.Length];
            var wished = new WishWeek[Seeds.Length];
            for (int i = 0; i < Seeds.Length; i++)
            {
                plain[i] = WishRun(Seeds[i], false);
                wished[i] = WishRun(Seeds[i], true);
            }
            double[] incomeShift = Seeds.Select((_, i) => Shift(plain[i].Income7, wished[i].Income7)).ToArray();
            double[] heartShift = Seeds.Select((_, i) => Shift(wished[i].DaysToTenHearts, plain[i].DaysToTenHearts)).ToArray();

            var report = new StringBuilder();
            report.AppendLine("# Điều ước của thỏ (#177)");
            report.AppendLine();
            report.AppendLine("Tuần chơi thong thả có câu cá của EconomySimulationTests trên " + Seeds.Length + " hạt, món thích theo asset (#176). "
                + "Có điều ước: mỗi lần mở game người chơi làm hết điều ước đang có (tối đa " + Wishes.PerDay + "/ngày, từ thỏ ≥ " + Wishes.FromHearts + " tim), mỗi điều ước +" + Wishes.BondPoints
                + " điểm; xếp trạm, đội mũ, ngồi nghỉ xong thì trả thỏ và mũ về chỗ cũ. 10 tim = " + Rabbits.PointsFor(Rabbits.HeartMax)
                + " điểm; số ngày tới 10 tim = 7 × " + Rabbits.PointsFor(Rabbits.HeartMax) + " / điểm cao nhất sau 7 ngày. Dương = sớm hơn / nhiều hơn.");
            report.AppendLine();
            report.AppendLine("| Hạt | Thu/giây ngày 7: không → có | Đổi | Điểm thân cao nhất: không → có | Ngày tới 10 tim: không → có | Sớm hơn | Điều ước ra / xong |");
            report.AppendLine("|---|---|---|---|---|---|---|");
            for (int i = 0; i < Seeds.Length; i++)
                report.AppendLine("| " + Seeds[i] + " | " + new BigNum(plain[i].Income7).ToShortString() + " → " + new BigNum(wished[i].Income7).ToShortString() + " | " + Percent(incomeShift[i])
                    + " | " + plain[i].MostAffection + " → " + wished[i].MostAffection
                    + " | " + Math.Round(plain[i].DaysToTenHearts) + " → " + Math.Round(wished[i].DaysToTenHearts) + " | " + Percent(heartShift[i])
                    + " | " + wished[i].Made + " / " + wished[i].Granted + " |");
            report.AppendLine("| **trung vị** | " + new BigNum(Median(plain, w => w.Income7)).ToShortString() + " → " + new BigNum(Median(wished, w => w.Income7)).ToShortString() + " | " + Percent(Median(incomeShift))
                + " | " + Median(plain, w => w.MostAffection) + " → " + Median(wished, w => w.MostAffection)
                + " | " + Math.Round(Median(plain, w => w.DaysToTenHearts)) + " → " + Math.Round(Median(wished, w => w.DaysToTenHearts)) + " | " + Percent(Median(heartShift))
                + " | " + Median(wished, w => w.Made) + " / " + Median(wished, w => w.Granted) + " |");
            report.AppendLine();
            int pastHearts = heartShift.Count(h => h > MostWishHeartShift);
            report.AppendLine("Lớn nhất trên một hạt: thu nhập ngày 7 " + Percent(incomeShift.Max(Math.Abs)) + ", 10 tim sớm hơn " + Percent(heartShift.Max()) + ".");
            report.AppendLine("Số hạt có 10 tim sớm hơn quá " + Percent(MostWishHeartShift) + ": " + pastHearts + "/" + Seeds.Length + " (tối đa " + MostSeedsPastWishHeartShift + ").");
            string text = report.ToString();
            System.IO.Directory.CreateDirectory("Logs");
            System.IO.File.WriteAllText("Logs/economy-wishes.txt", text);
            TestContext.WriteLine(text);

            HardRules(wished.Select(w => w.Week).ToArray(), text);
            Assert.Greater(Median(wished, w => w.Granted), 0d, "wishes were made and granted in the run\n" + text);
            Assert.LessOrEqual(Math.Abs(Median(incomeShift)), MostWishIncomeShift, "the week's income moves no more than 5 % on the median\n" + text);
            Assert.LessOrEqual(Median(heartShift), MostWishHeartShift, "ten hearts come no more than 30 % sooner on the median\n" + text);
            Assert.LessOrEqual(pastHearts, MostSeedsPastWishHeartShift, "ten hearts come no more than 30 % sooner on at least " + (Seeds.Length - MostSeedsPastWishHeartShift) + " of the seeds\n" + text);
            for (int i = 0; i < Seeds.Length; i++)
                Assert.LessOrEqual(Math.Abs(incomeShift[i]), MostWishIncomeShift, "the week's income moves no more than 5 % on seed " + Seeds[i] + "\n" + text);
        }
    }
}
