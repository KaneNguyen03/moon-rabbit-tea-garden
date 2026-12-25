using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using VuonTra.Game;
using VuonTra.Game.UI;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        const float TabLiftRoom = 12f;

        static readonly Vector2[] OddCanvases = { new Vector2(640f, 480f), new Vector2(1000f, 1500f), new Vector2(1069f, 1800f), new Vector2(1070f, 1900f), new Vector2(1247f, 2078f) };

        string CardPlace()
        {
            var energy = (RectTransform)Hud.Find("Energy");
            if (!energy.gameObject.activeInHierarchy) return screen.EnergyDocked && (screen.SheetOpen || screen.Selected >= 0) ? null : "hidden";
            Rect card = CanvasRect(energy), purse = CanvasRect((RectTransform)Hud.Find("Purse"));
            bool row = Mathf.Abs(card.center.y - purse.center.y) <= 1f && card.xMin >= purse.xMax - 1f && card.xMax <= Frame.rect.xMax + 0.5f;
            if (row && !screen.EnergyDocked) return null;
            float floor = CanvasRect((RectTransform)Frame.Find("TabBar")).yMax;
            Transform tray = Frame.Find("Tray");
            if (tray.gameObject.activeInHierarchy) floor = Mathf.Max(floor, CanvasRect((RectTransform)tray).yMax);
            bool docked = screen.EnergyDocked && card.yMin >= floor + UiKit.TouchGap - 1f && card.yMin <= floor + UiKit.TouchGap + TabLiftRoom
                && Mathf.Abs(card.center.x - Frame.rect.center.x) <= 1f;
            return docked ? null : "at " + Box(card) + " with the purse at " + Box(purse) + ", the floor at " + Mathf.RoundToInt(floor) + (screen.EnergyDocked ? ", docked" : ", in the row");
        }

        void Watch(string where, float seconds, SortedSet<string> found)
        {
            string place;
            for (float t = 0f; t < seconds; t += 1f / 30f)
            {
                screen.Advance(1f / 30f);
                Canvas.ForceUpdateCanvases();
                place = CardPlace();
                if (place != null) found.Add(where + " after " + t.ToString("0.00") + " s: the tea power card is " + place);
            }
        }

        void SizeCanvas(Vector2 size)
        {
            canvasSize = size;
            Frame.sizeDelta = canvasSize;
            Canvas.ForceUpdateCanvases();
        }

        void SetPurse(bool rich)
        {
            runner.State.Coins = rich ? new BigNum(987654321987654d) : new BigNum(12);
        }

        void SetTray(int items)
        {
            runner.State.Tray.Clear();
            for (int i = 0; i < items && Tray.Add(runner.State, i % 2, false); i++) { }
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1080f, 2340f)]
        [TestCase("en", true, 1080f, 2400f)]
        [TestCase("vi", true, 720f, 1600f)]
        [TestCase("vi", false, 750f, 1334f)]
        [TestCase("en", false, 1200f, 1920f)]
        [TestCase("vi", true, 1536f, 2048f)]
        public void The_Tea_Power_Card_Is_Only_Ever_In_The_Top_Row_Or_Docked(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            Vector2 own = canvasSize;
            string size = Mathf.RoundToInt(own.x) + "x" + Mathf.RoundToInt(own.y) + " " + locale + (large ? " large" : "");
            var found = new SortedSet<string>();
            Watch(size + " just built", 0.2f, found);
            int full = 0;
            while (Tray.Add(runner.State, 0, false) && full < 200) full++;
            foreach (int items in new[] { 0, 2, full })
                foreach (bool rich in new[] { false, true })
                    foreach (bool boost in new[] { false, true })
                    {
                        SetTray(items);
                        SetPurse(rich);
                        runner.State.BoostSecondsLeft = boost ? 0.5d : 0d;
                        string where = size + " tray " + items + (rich ? " rich" : " poor") + (boost ? " boost ending" : "");
                        Watch(where, 1.2f, found);
                        SetTray(items == 0 ? 2 : 0);
                        Watch(where + " then tray " + (items == 0 ? 2 : 0), 0.3f, found);
                    }
            screen.OpenSheet(0);
            Watch(size + " sheet open", 0.6f, found);
            screen.CloseSheet();
            Watch(size + " sheet closed", 0.6f, found);
            foreach (Vector2 odd in OddCanvases)
            {
                SizeCanvas(odd);
                Watch(size + " resized to " + Mathf.RoundToInt(odd.x) + "x" + Mathf.RoundToInt(odd.y), 0.3f, found);
            }
            SizeCanvas(own);
            Watch(size + " back to its own size", 0.3f, found);
            Assert.IsEmpty(found, found.Count + " moments the tea power card was neither in the top row nor docked:\n" + string.Join("\n", found));
        }
    }
}
