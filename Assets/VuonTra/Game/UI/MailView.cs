using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed class MailView
    {
        sealed class Row
        {
            public GameObject Go;
            public Text Title, Sub;
            public RectTransform Plate;
            public string Id;
        }

        readonly GameObject _root;
        readonly RectTransform _card;
        readonly Tweens _tweens;
        readonly Text _empty, _note;
        readonly List<Row> _rows = new List<Row>();
        readonly RectTransform _list;
        const float ListTop = 200f, ListFoot = 110f, LetterTitle = 50f, LetterHeight = 210f, LetterPitch = 226f, LetterGap = LetterPitch - LetterHeight, SubTop = LetterTitle + 14f, SubFoot = 12f;

        static float SubHeight(Text sub) => TextHeight(sub, sub.resizeTextMaxSize);

        static float TextHeight(Text text, int size)
        {
            float unit = Mathf.Max(0.0001f, text.pixelsPerUnit);
            TextGenerationSettings settings = text.GetGenerationSettings(new Vector2(text.rectTransform.rect.width, 0f));
            settings.resizeTextForBestFit = false;
            settings.fontSize = size;
            settings.verticalOverflow = VerticalWrapMode.Overflow;
            TextGenerator gen = text.cachedTextGeneratorForLayout;
            gen.Populate(text.text, settings);
            float height = 0f;
            for (int i = 0; i < gen.lineCount; i++) height += gen.lines[i].height;
            return height / unit + 2f;
        }
        readonly Action<string> _onClaim;

        public bool IsOpen => _root.activeSelf;
        public RectTransform Root => _card;

        public MailView(RectTransform canvas, GameCatalog catalog, Tweens tweens, Action<string> onClaim)
        {
            _tweens = tweens;
            _onClaim = onClaim;

            var overlay = UiKit.Rect("Mail", canvas).Stretch(0, 0, 1, 1);
            _root = overlay.gameObject;
            overlay.AddImage(null, Palette.Scrim).raycastTarget = true;
            var scrim = _root.AddComponent<Button>();
            scrim.transition = Selectable.Transition.None;
            scrim.onClick.AddListener(Close);

            _card = UiKit.Rect("Card", overlay).Place(0.5f, 0.5f, 0, 0, 860, 1560);
            _card.AddShadow(26f, 16f, 0.45f);
            UiKit.Rect("Lip", _card).Stretch(0, 0, 1, 1).AddImage(catalog.Panel, Palette.CardLip, true);
            UiKit.Rect("Face", _card).Stretch(0, 0, 1, 1, 0, 12, 0, 0).AddImage(catalog.Panel, Palette.Paper, true).raycastTarget = true;
            UiKit.Rect("Title", _card).Place(0.5f, 1f, 0, -80, 600, 76)
                .AddText(L10n.T("mail.title"), 52, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            _note = UiKit.Rect("Note", _card).Place(0.5f, 1f, 0, -160, 740, 50)
                .AddText("", UiKit.TextBody, Palette.CarrotInk, TextAnchor.MiddleCenter, FontStyle.Bold);
            _note.resizeTextForBestFit = true;
            _note.resizeTextMinSize = UiKit.TextFloor;
            _note.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);

            var listView = UiKit.Rect("List", _card).Stretch(0, 0, 1, 1, 50, ListFoot, 50, ListTop);
            listView.AddImage(null, new Color(0, 0, 0, 0)).raycastTarget = true;
            listView.gameObject.AddComponent<RectMask2D>();
            _list = UiKit.Rect("Content", listView).Stretch(0, 1, 1, 1);
            _list.pivot = new Vector2(0.5f, 1f);
            var listScroll = listView.gameObject.AddComponent<ScrollRect>();
            listScroll.content = _list;
            listScroll.viewport = listView;
            listScroll.horizontal = false;
            listScroll.movementType = ScrollRect.MovementType.Clamped;
            UiKit.AddScrollCue(listScroll, listView, catalog.Panel);

            for (int i = 0; i < Mailbox.MaxLetters; i++)
            {
                var plate = UiKit.Rect("Letter " + i, _list).Stretch(0, 1, 1, 1, 0, -(i * LetterPitch + LetterHeight), UiKit.ScrollCueWidth + 12f, i * LetterPitch);
                plate.AddImage(catalog.Panel, Palette.Track, true);
                var row = new Row { Go = plate.gameObject, Plate = plate };
                row.Title = UiKit.Rect("Title", plate).Stretch(0, 1, 1, 1, 28, -(LetterTitle + 10f), 24, 10)
                    .AddText("", UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold).FitBetween(UiKit.TextFloor, UiKit.TextBody);
                row.Sub = UiKit.Rect("Sub", plate).Stretch(0, 0, 1, 1, 28, SubFoot, 236, SubTop)
                    .AddText("", UiKit.TextSmall, Palette.InkSoft, TextAnchor.UpperLeft).FitBetween(UiKit.TextFloor, UiKit.TextSmall);
                row.Sub.lineSpacing = 0.9f;
                var claim = UiKit.Rect("Claim", plate).Place(1f, 0f, -116, 12f + UiKit.MinTouch / 2f, 200, UiKit.MinTouch);
                ChunkyButton claimButton = null;
                claimButton = UiKit.Chunky(claim, catalog.Panel, () =>
                {
                    claimButton.Press(_tweens);
                    if (row.Id != null) _onClaim?.Invoke(row.Id);
                });
                Text claimLabel = UiKit.Rect("Text", claimButton.FaceRect).Stretch(0, 0, 1, 1, 8, 0, 8, 0)
                    .AddText(L10n.T("mail.claim"), UiKit.TextBody, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);
                claimLabel.resizeTextForBestFit = true;
                claimLabel.resizeTextMinSize = UiKit.TextFloor;
                claimLabel.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
                plate.gameObject.SetActive(false);
                _rows.Add(row);
            }

            _empty = UiKit.Rect("Empty", _card).Place(0.5f, 1f, 0, -420, 700, 220)
                .AddText(L10n.T("mail.empty"), UiKit.TextBody, Palette.InkSoft, TextAnchor.MiddleCenter);
            _empty.resizeTextForBestFit = true;
            _empty.resizeTextMinSize = UiKit.TextFloor;
            _empty.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
            Text rules = UiKit.Rect("Rules", _card).Place(0.5f, 0f, 0, 70, 740, 50)
                .AddText(L10n.T("mail.rules", Mailbox.MaxLetters, Mailbox.KeepDays), UiKit.TextSmall, Palette.InkSoft, TextAnchor.MiddleCenter);
            rules.resizeTextForBestFit = true;
            rules.resizeTextMinSize = UiKit.TextFloor;
            rules.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);

            var close = UiKit.Rect("Close", _card).Place(1f, 1f, -70, -70, UiKit.MinTouch, UiKit.MinTouch);
            Image closeImage = close.AddImage(catalog.Round, Palette.Track);
            closeImage.raycastTarget = true;
            var closeButton = close.gameObject.AddComponent<Button>();
            closeButton.transition = Selectable.Transition.None;
            closeButton.targetGraphic = closeImage;
            closeButton.onClick.AddListener(() => { Sfx.Click(); Close(); });
            UiKit.Rect("Text", close).Stretch(0, 0, 1, 1).AddText("×", 48, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);

            _root.SetActive(false);
        }

        public static string TitleOf(Letter letter)
        {
            switch (letter.Kind)
            {
                case LetterKind.MakeUp: return L10n.T("mail.makeup");
                case LetterKind.WeekChest: return L10n.T("mail.chest", QuestChests.Chests[letter.Chest].Points);
                case LetterKind.MonthPass: return L10n.T(letter.Premium ? "mail.monthpass.premium" : "mail.monthpass", MonthPassView.MonthName(letter.Month));
                case LetterKind.Newcomer: return L10n.T("mail.newcomer");
                case LetterKind.FairEnd: return Fairs.RunOn(letter.Fair) is FairRun run ? L10n.T("mail.fair", L10n.T(run.Def.NameKey), L10n.T(run.Def.CoinKey)) : L10n.T("mail.coins", letter.Coins.ToShortString());
                case LetterKind.MoonPassDay: return L10n.T("mail.moonpass.day", letter.PassDay, letter.PassDays);
                case LetterKind.MoonPassRenew: return L10n.T("mail.moonpass.renew", letter.PassDay);
                default: return L10n.T("mail.season", L10n.Season(letter.Season));
            }
        }

        public static string GiftOf(int golden, int clovers, int jars = 0, int rabbitTier = QuestChests.NoRabbit, int purple = 0)
        {
            var parts = new List<string>(5);
            if (purple > 0) parts.Add(L10n.T("mail.purple", purple));
            if (golden > 0) parts.Add(L10n.T("mail.golden", golden));
            if (clovers > 0) parts.Add(L10n.T("mail.clovers", clovers));
            if (jars > 0) parts.Add(L10n.T("mail.jars", jars));
            if (rabbitTier != QuestChests.NoRabbit) parts.Add(L10n.T("mail.rabbit", L10n.Tier(rabbitTier)));
            return string.Join(" · ", parts);
        }

        public static string GiftOf(Letter letter) => letter.Kind == LetterKind.MonthPass ? GiftOfMonth(letter)
            : letter.Kind == LetterKind.FairEnd ? L10n.T("mail.coins", letter.Coins.ToShortString())
            : GiftOf(letter.Golden, letter.Clovers, letter.Jars, letter.RabbitTier, letter.Purple);

        static string GiftOfMonth(Letter letter)
        {
            MonthBundle b = MonthPass.BundleOf(letter);
            var parts = new List<string>(6);
            if (!letter.Coins.IsZero) parts.Add(L10n.T("mail.coins", letter.Coins.ToShortString()));
            string rest = GiftOf(b.Golden, b.Clovers, b.Jars, b.Rabbit ? MonthPass.RabbitRarity : QuestChests.NoRabbit);
            if (rest.Length > 0) parts.Add(rest);
            if (b.Lantern) parts.Add(L10n.T("mail.lantern"));
            if (b.Frame) parts.Add(L10n.T("mail.frame"));
            return string.Join(" · ", parts);
        }

        public static string GiftOf(WeekChest chest) => GiftOf(chest.Golden, chest.Clovers, chest.Jars, chest.RabbitTier);

        public static string SubOf(Letter letter, long today)
        {
            if (letter.Kind == LetterKind.MoonPassRenew) return L10n.T("mail.moonpass.renew.sub", MoonPass.Days);
            int left = Mailbox.DaysLeft(letter, today);
            return GiftOf(letter) + " · " + (left > 0 ? L10n.T("mail.days", left) : L10n.T("mail.lastday"));
        }

        public void Open(IReadOnlyList<Letter> letters, long today)
        {
            _note.text = "";
            _root.SetActive(true);
            _card.localScale = Vector3.one * 0.85f;
            _tweens.Add(Motion.Time(0.25f), t => { if (_card != null) _card.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, t); }, Motion.Curve(Ease.OutBack));
            Refresh(letters, today);
        }

        public void Refresh(IReadOnlyList<Letter> letters, long today)
        {
            int n = letters == null ? 0 : Math.Min(letters.Count, _rows.Count);
            float top = 0f;
            for (int i = 0; i < _rows.Count; i++)
            {
                Row row = _rows[i];
                bool show = i < n;
                if (row.Go.activeSelf != show) row.Go.SetActive(show);
                row.Id = show ? letters[i].Id : null;
                if (!show) continue;
                row.Title.text = TitleOf(letters[i]);
                row.Sub.text = SubOf(letters[i], today);
                float title = Mathf.Max(LetterTitle, TextHeight(row.Title, row.Title.resizeTextMaxSize));
                row.Title.rectTransform.Stretch(0, 1, 1, 1, 28, -(title + 10f), 24, 10);
                row.Sub.rectTransform.Stretch(0, 0, 1, 1, 28, SubFoot, 236, title + 14f);
                float height = Mathf.Max(LetterHeight, title + 14f + SubHeight(row.Sub) + SubFoot, title + 14f + 12f + UiKit.MinTouch);
                row.Plate.Stretch(0, 1, 1, 1, 0, -(top + height), UiKit.ScrollCueWidth + 12f, top);
                top += height + LetterGap;
            }
            _empty.gameObject.SetActive(n == 0);
            _list.sizeDelta = new Vector2(0f, top);
        }

        public void ShowClaimed(string text) => _note.text = text;

        public void Close()
        {
            _root.SetActive(false);
        }
    }
}
