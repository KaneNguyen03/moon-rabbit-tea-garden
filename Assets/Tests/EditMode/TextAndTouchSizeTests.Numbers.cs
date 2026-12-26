using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        static readonly Regex Number = new Regex(@"\d[\d.,]*\s?[KMBTkmbt%]?");
        static readonly double[] Shortages = { 7d, 10200d, 184000d, 987654d, 1230000d, 2400000d, 123456789d, 4560000000000d };

        static string DrawnWords(Text text)
        {
            var shown = new TextGenerator();
            shown.Populate(text.text, text.GetGenerationSettings(text.rectTransform.rect.size));
            if (shown.characterCountVisible <= 0 || shown.lineCount == 0) return "";
            var full = new TextGenerator();
            TextGenerationSettings settings = InPixels(text, full);
            settings.verticalOverflow = VerticalWrapMode.Overflow;
            full.Populate(text.text, settings);
            int end = text.text.Length;
            if (shown.lineCount < full.lineCount) end = Mathf.Clamp(full.lines[shown.lineCount].startCharIdx, 0, end);
            return text.text.Substring(0, end);
        }

        static bool DropsNumber(Text text, out string number)
        {
            number = null;
            string words = text.text;
            if (string.IsNullOrEmpty(words) || words.IndexOfAny(Digits) < 0) return false;
            string drawn = DrawnWords(text);
            if (drawn.Length == words.Length) return false;
            foreach (Match m in Number.Matches(words))
            {
                if (m.Index + m.Length <= drawn.Length) continue;
                number = m.Value.Trim();
                return true;
            }
            return false;
        }

        static readonly char[] Digits = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        IEnumerable<Text> SignLabels()
        {
            Transform content = root.transform.Find("Canvas/Garden/Content");
            foreach (Transform child in content)
            {
                if (!child.name.EndsWith(" Front") || !child.gameObject.activeInHierarchy) continue;
                Transform label = child.Find("Level/Text");
                if (label == null || !label.gameObject.activeInHierarchy) continue;
                var text = label.GetComponent<Text>();
                if (text != null && Visible(text) && !string.IsNullOrEmpty(text.text)) yield return text;
            }
        }

        void SignsShowAll(string where, SortedSet<string> found)
        {
            foreach (Text text in SignLabels())
            {
                string drawn = DrawnWords(text), path = Path(text.transform);
                if (Regex.Replace(drawn, @"\s", "") != Regex.Replace(text.text, @"\s", ""))
                    found.Add(where + ": " + path + " draws \"" + drawn.Replace("\n", "⏎") + "\" of \"" + text.text.Replace("\n", "⏎") + "\" in " + Mathf.RoundToInt(text.rectTransform.rect.width) + "x" + Mathf.RoundToInt(text.rectTransform.rect.height));
            }
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1536f, 2048f)]
        [TestCase("en", true, 1536f, 2048f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1536f, 2048f)]
        [TestCase("en", false, 720f, 1600f)]
        public void A_Locked_Plot_Sign_Always_Shows_The_Amount_Still_Needed(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            GameState s = runner.State;
            IReadOnlyList<StationDef> defs = runner.Defs;
            int next = Mathf.Min(s.Levels.Length, defs.Count) - 1;
            for (int i = 0; i < s.Levels.Length; i++) s.Levels[i] = i < next ? Mathf.Max(1, s.Levels[i]) : 0;
            s.Plots = next + 1;
            s.GardenXp = System.Math.Max(s.GardenXp, Garden.XpForLevel(defs[next].NeedGardenLevel));
            Assert.IsTrue(Economy.CanUnlock(defs, s, next), "the last plot is the next to build");
            BigNum cost = Economy.CostOfNext(defs[next], 0, 1);
            string size = Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "");
            var found = new SortedSet<string>();
            int checkedShort = 0;
            var purses = new List<BigNum> { BigNum.Zero };
            foreach (double shortage in Shortages)
                if (new BigNum(shortage) < cost) purses.Add(cost - new BigNum(shortage));
            purses.Add(cost);
            foreach (BigNum purse in purses)
            {
                s.Coins = purse;
                screen.Refresh();
                Step(0.2f);
                string where = size + " with " + purse.Short() + " for a plot costing " + cost.Short();
                SignsShowAll(where, found);
                if (purse >= cost) continue;
                string amount = (cost - purse).Short();
                string expected = L10n.T("plot.short", amount);
                Text sign = null;
                foreach (Text text in SignLabels())
                    if (text.text == expected) sign = text;
                if (sign == null) found.Add(where + ": no sign reads \"" + expected + "\"");
                else if (!DrawnWords(sign).Contains(amount)) found.Add(where + ": the sign draws \"" + DrawnWords(sign).Replace("\n", "⏎") + "\" and drops " + amount);
                checkedShort++;
            }
            Assert.Greater(checkedShort, 1, "the test covers several amounts still needed");
            Assert.IsEmpty(found, found.Count + " signs lose words at " + size + ":\n" + string.Join("\n", found));
        }
    }
}
