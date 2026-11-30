using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VuonTra.Game;

namespace VuonTra.Core.Tests
{
    public class SaveStoreTests
    {
        string dir;
        Func<string> before;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "vuontra-save-" + Guid.NewGuid().ToString("N"));
            before = SaveStore.DefaultDirectory;
            SaveStore.DefaultDirectory = () => dir;
        }

        [TearDown]
        public void TearDown()
        {
            SaveStore.DefaultDirectory = before;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void A_Folder_That_Is_Not_Set_Means_The_Platforms_Data_Folder(string folder)
        {
            Assert.AreEqual(dir, new SaveStore(folder).Folder);
        }

        [Test]
        public void A_Named_Folder_Is_Used_As_It_Is()
        {
            string other = Path.Combine(dir, "named");
            Assert.AreEqual(other, new SaveStore(other).Folder);
        }

        [Test]
        public void A_Store_With_A_Blank_Folder_Saves_And_Reads_Back()
        {
            var defs = Fixture.Defs();
            GameState s = GameState.NewGame(defs);
            s.Levels[0] = 7;
            Assert.IsTrue(new SaveStore("").Save(defs, s), "an empty folder name no longer makes every save fail");
            Assert.IsTrue(File.Exists(Path.Combine(dir, "save.json")), "the save is in the data folder, not the working directory");
            LoadResult back = new SaveStore("").Load(defs);
            Assert.AreEqual(LoadStatus.Ok, back.Status);
            Assert.AreEqual(7, back.State.Levels[0]);
        }

        static readonly long PinnedDay = GiftCodes.Day(2026, 11, 23);

        string MainPath => Path.Combine(dir, "save.json");
        string BadPath => Path.Combine(dir, "save.bad.json");

        static FileStream HoldExclusively(string path) => new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        string WriteGoodSave(int firstLevel)
        {
            var defs = Fixture.Defs();
            GameState s = GameState.NewGame(defs);
            s.Levels[0] = firstLevel;
            Directory.CreateDirectory(dir);
            string json = SaveCodec.Encode(defs, s);
            File.WriteAllText(MainPath, json);
            return json;
        }

        [Test]
        public void A_Save_With_Broken_Content_Is_Kept_Aside_And_The_Store_Still_Writes()
        {
            var defs = Fixture.Defs();
            Directory.CreateDirectory(dir);
            File.WriteAllText(MainPath, "{ this is not a save");
            var store = new SaveStore(dir);

            LoadResult loaded = store.Load(defs);

            Assert.AreEqual(LoadStatus.Corrupt, loaded.Status);
            CollectionAssert.IsEmpty(loaded.State.Letters);
            Assert.AreEqual("{ this is not a save", File.ReadAllText(BadPath));
            Assert.IsFalse(store.ReadOnly);
            Assert.IsTrue(store.Save(defs, loaded.State));
            Assert.AreEqual(LoadStatus.Ok, new SaveStore(dir).Load(defs).Status);
        }

        [Test]
        public void A_Save_That_Cannot_Be_Read_Gives_A_Fresh_Garden_And_A_Session_That_Never_Writes()
        {
            var defs = Fixture.Defs();
            string json = WriteGoodSave(7);
            var store = new SaveStore(dir);
            LoadResult loaded;
            using (HoldExclusively(MainPath)) loaded = store.Load(defs);

            Assert.AreEqual(LoadStatus.Corrupt, loaded.Status);
            Assert.AreEqual(1, loaded.State.Levels[0], "a fresh garden, not the one on disk");
            CollectionAssert.IsEmpty(loaded.State.Letters);
            Assert.IsTrue(store.ReadOnly);
            Assert.IsFalse(File.Exists(BadPath), "the save on disk was never read, so it is not set aside");
            Assert.IsFalse(store.Save(defs, loaded.State));
            Assert.AreEqual(json, File.ReadAllText(MainPath), "the old save is untouched for the next start");
            Assert.AreEqual(7, new SaveStore(dir).Load(defs).State.Levels[0]);
        }

        [Test]
        public void A_Save_From_A_Newer_Build_Is_Left_Alone()
        {
            var defs = Fixture.Defs();
            Directory.CreateDirectory(dir);
            string json = "{\"version\":" + (SaveCodec.CurrentVersion + 1) + "}";
            File.WriteAllText(MainPath, json);
            var store = new SaveStore(dir);

            Assert.AreEqual(LoadStatus.NewerVersion, store.Load(defs).Status);
            Assert.IsTrue(store.ReadOnly);
            Assert.IsFalse(store.Save(defs, GameState.NewGame(defs)));
            Assert.AreEqual(json, File.ReadAllText(MainPath));
        }

        [Test]
        public void A_Runner_That_Cannot_Read_Its_Save_Starts_A_New_Garden_Without_A_Letter_And_Keeps_The_Old_Save()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            var go = new GameObject("Unreadable");
            try
            {
                var runner = go.AddComponent<GameRunner>();
                runner.Catalog = catalog;
                runner.SaveDirectory = dir;
                runner.DayClock = () => PinnedDay;
                Directory.CreateDirectory(dir);
                File.WriteAllText(MainPath, "{\"version\":1}");
                string onDisk = File.ReadAllText(MainPath);
                using (HoldExclusively(MainPath)) runner.Init();

                Assert.AreEqual(0, runner.Letters.Count, "luu-vuon.md section 5: no make-up letter");
                Assert.AreEqual(1, runner.State.Rabbits.Count, "the new garden still gets its first rabbit");
                Assert.AreEqual(0, runner.State.GoldenCarrots);
                runner.Save();
                Assert.AreEqual(onDisk, File.ReadAllText(MainPath), "the session never writes over the save it could not read");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void A_Runner_From_The_Scene_With_No_Folder_Keeps_The_Garden_Across_A_Restart()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            var go = new GameObject("First");
            try
            {
                var first = go.AddComponent<GameRunner>();
                first.Catalog = catalog;
                first.SaveDirectory = "";
                first.Init();
                Assert.AreEqual(dir, first.SaveFolder);
                first.State.Levels[0] = 9;
                first.Save();
                UnityEngine.Object.DestroyImmediate(go);

                go = new GameObject("Second");
                var second = go.AddComponent<GameRunner>();
                second.Catalog = catalog;
                second.SaveDirectory = "";
                second.Init();
                Assert.AreEqual(9, second.State.Levels[0], "the garden is the one just played");
            }
            finally
            {
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
