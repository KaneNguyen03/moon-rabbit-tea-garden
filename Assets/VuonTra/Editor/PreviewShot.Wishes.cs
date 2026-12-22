using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        static void RenderWishes(GameRunner runner, GardenScreen screen)
        {
            GameState s = GameState.NewGame(runner.Catalog.BuildDefs());
            int[] levels = { 40, 18, 12, 6, 3 };
            for (int i = 0; i < levels.Length; i++) s.Levels[i] = levels[i];
            s.Plots = 7;
            s.RestSpots = 4;
            s.GardenXp = Garden.XpForLevel(8);
            s.HintSeen = true;
            s.TutorialStep = Tutorial.Steps;
            s.Coins = new BigNum(3.1e5);
            Rabbit may = Rabbits.Arrive(s, 1, "Mây", 0.1);
            Rabbit me = Rabbits.Arrive(s, 0, "Mè", 0.3);
            Rabbit bong = Rabbits.Arrive(s, 0, "Bông", 0.4);
            Rabbits.Assign(s, may.Id, 0);
            Rabbits.Assign(s, me.Id, 2);
            may.Affection = Rabbits.PointsFor(4);
            me.Affection = Rabbits.PointsFor(3);
            bong.Affection = Rabbits.PointsFor(2);
            runner.Init(s);
            long today = runner.TodayNumber;
            WishRecord rec = Wishes.RecordOf(s);
            rec.Day = today;
            rec.Today = Wishes.PerDay;
            rec.Open.Add(new Wish { Rabbit = may.Id, Kind = WishKind.Hat, Day = today });
            rec.Open.Add(new Wish { Rabbit = me.Id, Kind = WishKind.RestBeside, Friend = bong.Id, Day = today });
            rec.Memories.Add(new WishMemory { Rabbit = may.Id, Granted = 6, Stories = 2 });

            foreach (string locale in BothLocales)
            {
                string tail = locale == "vi" ? "" : "-" + locale;
                L10n.SetLocale(locale);
                screen.RebuildUi();
                if (screen.Shell.State != ShellState.Playing) screen.Shell.Resume();
                screen.SelectStation(-1);
                screen.Refresh();
                screen.LookAt((screen.StationSpot(0) + screen.StationSpot(2)) / 2f + new Vector2(0f, 150f));
                Step(screen, 0.6f);
                Capture(screen, "177-sao-uoc" + tail);
                Press(screen, "Canvas/Garden/Content/Wish 0");
                Step(screen, 0.6f);
                Capture(screen, "177-the-tho-uoc" + tail);
                screen.Detail.Rows.verticalNormalizedPosition = 0f;
                Step(screen, 0.3f);
                Capture(screen, "177-ky-niem" + tail);
                screen.Detail.Close();
                Step(screen, 0.3f);
                screen.OpenSheet(2);
                Step(screen, 0.6f);
                ScrollTo(screen.WishNote.rectTransform);
                Step(screen, 0.3f);
                Capture(screen, "177-nhiem-vu-uoc" + tail);
                screen.CloseSheet();
                Step(screen, 0.3f);
            }
            L10n.SetLocale("vi");
            screen.RebuildUi();
            Step(screen, 0.3f);
        }

        static void ScrollTo(RectTransform row)
        {
            ScrollRect scroll = row.GetComponentInParent<ScrollRect>();
            if (scroll == null) return;
            Canvas.ForceUpdateCanvases();
            RectTransform content = scroll.content;
            float overflow = content.rect.height - scroll.viewport.rect.height;
            if (overflow <= 0f) return;
            float fromTop = content.rect.yMax - content.InverseTransformPoint(row.position).y - scroll.viewport.rect.height / 2f;
            scroll.verticalNormalizedPosition = 1f - Mathf.Clamp01(fromTop / overflow);
        }
    }
}
