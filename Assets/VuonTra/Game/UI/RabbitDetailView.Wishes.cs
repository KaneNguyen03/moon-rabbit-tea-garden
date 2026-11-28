using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed partial class RabbitDetailView
    {
        public const string Star = "★";
        public const float WishRowHeight = 104f, MemoryTitleHeight = 56f, StoryHeight = 150f;

        public RectTransform WishRow { get; private set; }
        public ScrollRect Rows { get; private set; }

        public static string WishText(IReadOnlyList<StationDef> defs, GameState s, Wish w)
        {
            if (w == null) return "";
            switch (w.Kind)
            {
                case WishKind.Station:
                    return L10n.T(Wishes.AskKey(w.Kind), L10n.Station(w.Station));
                case WishKind.RestBeside:
                {
                    Rabbit friend = Rabbits.Find(s, w.Friend);
                    return L10n.T(Wishes.AskKey(w.Kind), friend != null ? friend.Name : "");
                }
                case WishKind.Pets:
                    return L10n.T(Wishes.AskKey(w.Kind), Mathf.Min(Wishes.PetsWanted, w.CountDay == s.MaxDaySeen ? w.Count : 0), Wishes.PetsWanted);
                default:
                    return L10n.T(Wishes.AskKey(w.Kind));
            }
        }

        void WishSignature(StringBuilder sb, GameState s, Rabbit r)
        {
            Wish w = Wishes.Of(s, r.Id);
            sb.Append(":w").Append(w != null ? (int)w.Kind : -1).Append('x').Append(w != null ? w.Count : 0);
            sb.Append(":m").Append(Wishes.GrantedWith(s, r.Id)).Append('x').Append(Wishes.StoriesWith(s, r.Id));
        }

        float AddWish(RectTransform content, IReadOnlyList<StationDef> defs, GameState s, Rabbit r)
        {
            Wish w = Wishes.Of(s, r.Id);
            if (w == null) return 0f;
            var row = UiKit.Rect("Wish", content).Stretch(0, 1, 1, 1, 30, -(WishRowHeight - 8f), 30, 0);
            row.AddImage(_catalog.Panel, Palette.Mix(Palette.Lantern, Palette.Paper, 0.35f), true);
            UiKit.Rect("Star", row).Place(0f, 0.5f, 52, 0, 64, 64).AddText(Star, 44, Palette.Ink, TextAnchor.MiddleCenter);
            Text text = UiKit.Rect("Text", row).Stretch(0, 0, 1, 1, 100, 6, 20, 6)
                .AddText(L10n.T("detail.wish", WishText(defs, s, w)), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 16;
            text.resizeTextMaxSize = UiKit.TextBody;
            WishRow = row;
            return WishRowHeight;
        }

        float AddMemories(RectTransform content, GameState s, Rabbit r, float y)
        {
            int stories = Wishes.StoriesWith(s, r.Id);
            int granted = Wishes.GrantedWith(s, r.Id);
            if (granted <= 0) return y;
            Personality temper = Wishes.TemperOf(_likes, r);
            Text title = UiKit.Rect("Memories", content).Stretch(0, 1, 1, 1, 44, -(y + MemoryTitleHeight), 44, y + 8f)
                .AddText(L10n.T("detail.memories", granted), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            title.resizeTextForBestFit = true;
            title.resizeTextMinSize = 16;
            title.resizeTextMaxSize = UiKit.TextBody;
            y += MemoryTitleHeight;
            for (int i = 0; i < Wishes.Stories; i++)
            {
                bool open = i < stories;
                var card = UiKit.Rect("Story " + i, content).Stretch(0, 1, 1, 1, 30, -(y + StoryHeight - 8f), 30, y);
                card.AddImage(_catalog.Panel, open ? Palette.Card : Palette.Alpha(Palette.Track, 0.6f), true);
                string words = open ? L10n.T(Wishes.StoryKey(temper, i)) : L10n.T("detail.memory.locked", Wishes.StoryAt[i]);
                Text t = UiKit.Rect("Text", card).Stretch(0, 0, 1, 1, 24, 10, 24, 10)
                    .AddText(words, UiKit.TextSmall, open ? Palette.Ink : RabbitGridView.Quiet, TextAnchor.MiddleLeft, open ? FontStyle.Normal : FontStyle.Italic);
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = 14;
                t.resizeTextMaxSize = UiKit.TextSmall;
                y += StoryHeight;
            }
            return y;
        }

        public void OpenAtWish(IReadOnlyList<StationDef> defs, GameState s, long rabbitId)
        {
            Open(defs, s, rabbitId);
            ScrollRect rows = IsOpen ? _body.GetComponentInChildren<ScrollRect>() : null;
            Rows = rows;
            if (rows != null) rows.verticalNormalizedPosition = 1f;
        }
    }
}
