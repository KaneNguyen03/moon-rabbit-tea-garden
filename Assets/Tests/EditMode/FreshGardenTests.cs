using System.Collections.Generic;
using NUnit.Framework;

namespace VuonTra.Core.Tests
{
    public class FreshGardenTests
    {
        const long Now = 1795272000;
        static readonly long Today = GiftCodes.Day(2026, 11, 29);

        List<StationDef> defs;

        [SetUp]
        public void SetUp()
        {
            defs = Fixture.Defs();
        }

        [TestCase("{")]
        [TestCase("not json")]
        [TestCase("{\"version\":1,\"stations\":[{\"id\":\"tea\",\"level\":")]
        [TestCase("{\"stations\":[]}")]
        public void A_Corrupt_Save_Starts_A_Fresh_Garden_With_No_Make_Up_Letter(string json)
        {
            LoadResult loaded = SaveCodec.Decode(defs, json);
            Assert.AreEqual(LoadStatus.Corrupt, loaded.Status);

            FreshGarden.Begin(loaded.State, "Mochi", Now);

            Assert.AreEqual(1, loaded.State.Rabbits.Count, "a fresh garden still gets its first rabbit");
            Assert.AreEqual("Mochi", loaded.State.Rabbits[0].Name);
            Assert.AreEqual(Now, loaded.State.LastSeenUnixSeconds);
            CollectionAssert.IsEmpty(loaded.State.Letters, "luu-vuon.md section 5: a corrupt save keeps save.bad.json and starts fresh, nothing more");
        }

        [Test]
        public void A_Corrupt_Save_Starts_The_Same_Garden_As_No_Save()
        {
            LoadResult corrupt = SaveCodec.Decode(defs, "{");
            LoadResult empty = SaveCodec.Decode(defs, null);

            FreshGarden.Begin(corrupt.State, "Mochi", Now);
            FreshGarden.Begin(empty.State, "Mochi", Now);
            corrupt.State.Profile.Code = empty.State.Profile.Code;

            Assert.AreEqual(SaveCodec.Encode(defs, empty.State), SaveCodec.Encode(defs, corrupt.State));
        }

        [Test]
        public void A_Good_Save_Keeps_Its_Letters_Including_A_Make_Up_Letter()
        {
            GameState s = GameState.NewGame(defs);
            Assert.IsTrue(Mailbox.Compensate(s, Today));

            LoadResult loaded = SaveCodec.Decode(defs, SaveCodec.Encode(defs, s));

            Assert.AreEqual(LoadStatus.Ok, loaded.Status);
            Assert.AreEqual(1, loaded.State.Letters.Count);
            Assert.AreEqual(LetterKind.MakeUp, loaded.State.Letters[0].Kind);
            Assert.AreEqual(Mailbox.MakeUpGolden, loaded.State.Letters[0].Golden);
            Assert.IsNotNull(Mailbox.Claim(loaded.State, loaded.State.Letters[0].Id, Today));
            Assert.AreEqual(Mailbox.MakeUpGolden, loaded.State.GoldenCarrots);
            Assert.AreEqual(Mailbox.MakeUpClovers, loaded.State.Clovers);
        }
    }
}
