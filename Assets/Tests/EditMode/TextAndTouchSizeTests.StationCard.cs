using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        static readonly string[] CardRows = { "Level", "Scene", "Modes/Track", "Dish", "Worker", "Buy" };

        static readonly int[] CardLevels = { 1, 9, 99, 499, 500 };

        void MeasureCard(string where, SortedSet<string> found)
        {
            var card = (RectTransform)Frame.Find("Card");
            Assert.IsTrue(card.gameObject.activeInHierarchy, where + ": the station card is up");
            var info = card.Find("Info").GetComponent<Text>();
            Assert.IsNotEmpty(info.text, where);
            Assert.IsTrue(Ink(info, out Rect ink), where);
            Rect face = CanvasRect(card);
            if (ink.yMin < face.yMin || ink.yMax > face.yMax || ink.xMin < face.xMin || ink.xMax > face.xMax) found.Add(where + ": \"" + info.text + "\" leaves the card");
            if (face.yMax > Frame.rect.yMax - DockSafeTop) found.Add(where + ": the card reaches the top safe area");
            Assert.IsTrue(Ink(card.Find("Name").GetComponent<Text>(), out Rect name), where);
            if (Overlap(ink, name) > 0.5f) found.Add(where + ": the name covers \"" + info.text + "\"");
            var rows = new List<RectTransform>();
            foreach (string path in CardRows)
            {
                var row = (RectTransform)card.Find(path);
                Assert.IsNotNull(row, path);
                if (row.gameObject.activeInHierarchy) rows.Add(row);
            }
            for (int i = 0; i < rows.Count; i++)
            {
                Rect row = CanvasRect(rows[i]);
                float over = Overlap(ink, row);
                if (over > 0.5f) found.Add(where + ": " + rows[i].name + " covers \"" + info.text + "\" by " + Mathf.RoundToInt(over));
                for (int k = i + 1; k < rows.Count; k++)
                {
                    if (rows[i].name == "Worker" && rows[k].name == "Buy") continue;
                    float both = Overlap(row, CanvasRect(rows[k]));
                    if (both > 0.5f) found.Add(where + ": " + rows[i].name + " and " + rows[k].name + " overlap by " + Mathf.RoundToInt(both));
                }
            }
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", true, 1080f, 2400f)]
        public void Every_Stations_Description_Is_Clear_Of_The_Rows_Below_It(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            GameState s = runner.State;
            int stations = runner.Defs.Count, measured = 0;
            var found = new SortedSet<string>();
            s.GardenXp = Garden.XpForLevel(60);
            s.Plots = stations;
            foreach (int level in CardLevels)
            {
                for (int i = 0; i < stations; i++) s.Levels[i] = level;
                screen.Refresh();
                for (int i = 0; i < stations; i++)
                {
                    screen.FocusStation(i);
                    Step(0.4f);
                    MeasureCard(runner.Defs[i].Id + " at level " + level, found);
                    measured++;
                }
            }
            for (int i = 1; i < stations; i++)
            {
                for (int k = 0; k < stations; k++) s.Levels[k] = k < i ? 1 : 0;
                screen.Refresh();
                screen.FocusStation(i);
                Step(0.4f);
                MeasureCard(runner.Defs[i].Id + " not open yet", found);
                measured++;
            }
            Assert.AreEqual(stations * CardLevels.Length + stations - 1, measured);
            Assert.IsEmpty(found, found.Count + " station cards hide words:\n" + string.Join("\n", found));
        }
    }
}
