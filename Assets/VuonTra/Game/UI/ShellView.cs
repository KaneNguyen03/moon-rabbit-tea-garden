using System;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;
using VuonTra.Game.Platform;

namespace VuonTra.Game.UI
{
    public enum ShellState
    {
        Title,
        Playing,
        Paused
    }

    public sealed class ShellView
    {
        const float FadeSeconds = 0.3f;

        public ShellState State { get; private set; } = ShellState.Title;
        public bool TitleGone => !_title.activeSelf;
        public event Action<ShellState> Changed;

        readonly Tweens _tweens;
        readonly GameObject _title, _pause;
        readonly CanvasGroup _titleGroup, _pauseGroup;
        readonly RectTransform _pauseCard;
        RectTransform _pauseRows, _pauseRowsView;
        public const float PauseHeight = 1720f, PauseMargin = 40f, PauseRowsTop = 326f, PausePitch = 148f, PauseRowsFoot = PauseHeight - PauseRowsTop - 6f * PausePitch;
        public const int PauseRowCount = 9;
        public const float PauseLeastRows = 1.5f;

        static float PauseRow(int index) => -(PausePitch / 2f + index * PausePitch);
        readonly Text _prompt, _resetLabel, _profileName, _profileCode, _newMoonLocked;
        readonly Image _profileArt;
        readonly Action _onReset;
        readonly GameObject _newMoon;
        readonly Func<bool> _newMoonReady, _newMoonCapped;
        readonly Func<int> _newMoonLevel;
        readonly Func<int> _mailCount;
        readonly GameObject _mailBadge;
        readonly Text _mailBadgeText;
        float _resetArmedAt = -99f;

        public ShellView(RectTransform canvas, GameCatalog catalog, Tweens tweens, Action onReset, Action onProfile = null,
            Func<bool> newMoonReady = null, Func<int> newMoonLevel = null, Action onNewMoon = null, Func<bool> newMoonCapped = null,
            Action onMail = null, Func<int> mailCount = null)
        {
            _mailCount = mailCount;
            _tweens = tweens;
            _onReset = onReset;
            _newMoonReady = newMoonReady;
            _newMoonLevel = newMoonLevel;
            _newMoonCapped = newMoonCapped;

            var title = UiKit.Rect("Title", canvas).Stretch(0, 0, 1, 1);
            _title = title.gameObject;
            _titleGroup = _title.AddComponent<CanvasGroup>();
            Image hit = title.AddImage(null, new Color(0, 0, 0, 0));
            hit.raycastTarget = true;
            UiKit.Rect("Dusk", title).Stretch(-0.3f, 0.72f, 1.3f, 1.06f).AddImage(catalog.Glow, Palette.Alpha(Palette.Mix(Palette.Night, Palette.Ink, 0.4f), 0.85f));
            var start = _title.AddComponent<Button>();
            start.transition = Selectable.Transition.None;
            start.onClick.AddListener(StartGame);

            Text name = UiKit.Rect("Name", title).Place(0.5f, 0.895f, 0, 0, 980, 290)
                .AddText(L10n.T("title.name"), 100, Palette.Lantern, TextAnchor.MiddleCenter, FontStyle.Bold);
            name.lineSpacing = 0.9f;
            name.AddShadow(0.85f, 8f);
            UiKit.Rect("Tagline", title).Place(0.5f, 0.895f, 0, -176, 1000, 76)
                .AddText(L10n.T("title.tagline"), UiKit.TextTitle, Palette.Alpha(Palette.Paper, 0.9f)).OneLineBetween(UiKit.TextFloor, UiKit.TextTitle).AddShadow();
            _prompt = UiKit.Rect("Prompt", title).Place(0.5f, 0.17f, 0, 0, 940, 92)
                .AddText(L10n.T("title.prompt"), UiKit.TextTitle, Palette.Paper, TextAnchor.MiddleCenter, FontStyle.Bold);
            _prompt.AddShadow();

            var pause = UiKit.Rect("Pause", canvas).Stretch(0, 0, 1, 1);
            _pause = pause.gameObject;
            _pauseGroup = _pause.AddComponent<CanvasGroup>();
            pause.AddImage(null, Palette.Scrim).raycastTarget = true;

            _pauseCard = UiKit.Rect("Card", pause).Place(0.5f, 0.5f, 0, 0, 820, PauseHeight);
            UiKit.Rect("Lip", _pauseCard).Stretch(0, 0, 1, 1).AddImage(catalog.Panel, Palette.CardLip, true);
            UiKit.Rect("Face", _pauseCard).Stretch(0, 0, 1, 1, 0, 12, 0, 0).AddImage(catalog.Panel, Palette.Paper, true);
            UiKit.Rect("Heading", _pauseCard).Place(0.5f, 1f, 0, -100, 440, 88)
                .AddText(L10n.T("pause.title"), 60, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);

            var mail = UiKit.Rect("Mail", _pauseCard).Place(0f, 1f, 115, -100, 150, UiKit.MinTouch);
            Image mailPlate = mail.AddImage(catalog.Panel, Palette.Track, true);
            mailPlate.raycastTarget = true;
            var mailButton = mail.gameObject.AddComponent<Button>();
            mailButton.transition = Selectable.Transition.None;
            mailButton.targetGraphic = mailPlate;
            mailButton.onClick.AddListener(() => { Sfx.Click(); onMail?.Invoke(); });
            Text mailLabel = UiKit.Rect("Text", mail).Stretch(0, 0, 1, 1, 10, 0, 10, 0)
                .AddText(L10n.T("pause.mail"), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            mailLabel.resizeTextForBestFit = true;
            mailLabel.resizeTextMinSize = UiKit.TextFloor;
            mailLabel.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
            var mailBadge = UiKit.Rect("Badge", mail).Place(1f, 1f, -4, -4, 44, 44);
            mailBadge.AddImage(catalog.Round, Palette.Carrot);
            _mailBadgeText = UiKit.Rect("Text", mailBadge).Stretch(0, 0, 1, 1).AddText("", UiKit.TextSmall, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);
            _mailBadgeText.resizeTextForBestFit = true;
            _mailBadgeText.resizeTextMinSize = UiKit.TextFloor;
            _mailBadgeText.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            _mailBadge = mailBadge.gameObject;
            RefreshMail();

            var profile = UiKit.Rect("Profile", _pauseCard).Place(0.5f, 1f, 0, -248, 700, UiKit.MinTouch);
            Image profilePlate = profile.AddImage(catalog.Panel, Palette.Track, true);
            profilePlate.raycastTarget = true;
            var profileButton = profile.gameObject.AddComponent<Button>();
            profileButton.transition = Selectable.Transition.None;
            profileButton.targetGraphic = profilePlate;
            profileButton.onClick.AddListener(() => { Sfx.Click(); onProfile?.Invoke(); });
            var avatar = UiKit.Rect("Avatar", profile).Place(0f, 0.5f, 62, 0, 88, 88);
            avatar.AddImage(catalog.Round, Palette.Paper);
            _profileArt = UiKit.Rect("Art", avatar).Stretch(0, 0, 1, 1, 8, 8, 8, 8).AddImage(catalog.Rabbit, Color.white);
            _profileArt.preserveAspect = true;
            _profileName = UiKit.Rect("Name", profile).Stretch(0, 0.5f, 1, 1, 124, 0, 70, 10)
                .AddText("", UiKit.TextTitle, Palette.Ink, TextAnchor.LowerLeft, FontStyle.Bold).OneLineBetween(UiKit.TextBody, UiKit.TextTitle);
            _profileCode = UiKit.Rect("Code", profile).Stretch(0, 0, 1, 0.5f, 124, 8, 70, 0)
                .AddText("", UiKit.TextBody, Palette.InkSoft, TextAnchor.UpperLeft);
            UiKit.Rect("Chevron", profile).Place(1f, 0.5f, -40, 0, 40, 60).AddText("›", 44, Palette.InkSoft, TextAnchor.MiddleCenter, FontStyle.Bold);

            var rowsView = UiKit.Rect("Rows", _pauseCard).Stretch(0, 0, 1, 1, 0, PauseRowsFoot, 0, PauseRowsTop);
            rowsView.AddImage(null, new Color(0, 0, 0, 0)).raycastTarget = true;
            rowsView.gameObject.AddComponent<RectMask2D>();
            _pauseRows = UiKit.Rect("Content", rowsView).Stretch(0, 1, 1, 1);
            _pauseRows.pivot = new Vector2(0.5f, 1f);
            _pauseRows.sizeDelta = new Vector2(0f, PauseRowCount * PausePitch);
            var rowsScroll = rowsView.gameObject.AddComponent<ScrollRect>();
            rowsScroll.content = _pauseRows;
            rowsScroll.viewport = rowsView;
            rowsScroll.horizontal = false;
            rowsScroll.movementType = ScrollRect.MovementType.Clamped;
            UiKit.AddScrollCue(rowsScroll, rowsView, catalog.Panel);
            _pauseRowsView = rowsView;
            AddVolumeRow(catalog, "Music", L10n.T("pause.music"), PauseRow(0), Sfx.MusicGain, Sfx.SetMusic);
            AddVolumeRow(catalog, "Effects", L10n.T("pause.sfx"), PauseRow(1), Sfx.SfxGain, v =>
            {
                Sfx.SetSfx(v);
                Sfx.Click();
            });

            RowLabel(UiKit.Rect("Language Label", _pauseRows).Place(0.5f, 1f, -200, PauseRow(2), 300, 60), L10n.T("pause.language"));
            UiKit.Rect("Language Track", _pauseRows).Place(0.5f, 1f, 130, PauseRow(2), 440, 76).AddImage(catalog.Panel, Palette.Track, true);
            AddLanguageButton(catalog, "vi", 22);
            AddLanguageButton(catalog, "en", 238);

            AddToggleRow(catalog, "Motion", L10n.T("pause.motion"), PauseRow(3), () => Motion.Reduced, Motion.SetReduced);
            AddToggleRow(catalog, "Haptics", L10n.T("pause.haptics"), PauseRow(4), () => Haptics.On, Haptics.SetOn);
            AddToggleRow(catalog, "Text", L10n.T("pause.text"), PauseRow(5), () => UiKit.LargeText, UiKit.SetLargeText);
            Action showRemind = AddToggleRow(catalog, "Remind", L10n.T("pause.remind"), PauseRow(6), () => Notifications.On, Notifications.SetOn);
            Notifications.Watch(_pauseCard.gameObject, showRemind);
            AddVolumeRow(catalog, "Station", L10n.T("pause.station"), PauseRow(7), Sfx.StationGain, Sfx.SetStation);
            AddTuneRow(catalog, PauseRow(8));

            var newMoon = UiKit.Rect("NewMoon", _pauseCard).Place(0.5f, 0f, 0, 420, 700, 100);
            _newMoon = newMoon.gameObject;
            ChunkyButton newMoonButton = null;
            newMoonButton = UiKit.Chunky(newMoon, catalog.Panel, () =>
            {
                newMoonButton.Press(_tweens);
                Sfx.Click();
                onNewMoon?.Invoke();
            });
            newMoonButton.Face.color = Palette.Lantern;
            newMoonButton.Lip.color = Palette.Mix(Palette.Lantern, Palette.Ink, 0.3f);
            UiKit.Rect("Text", newMoonButton.FaceRect).Stretch(0, 0, 1, 1, 24, 0, 150, 0)
                .AddText(L10n.T("pause.newmoon"), UiKit.TextTitle, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            var badge = UiKit.Rect("Badge", newMoonButton.FaceRect).Place(1f, 0.5f, -70, 0, 120, 48);
            badge.AddImage(catalog.Panel, Palette.Carrot, true);
            Text badgeText = UiKit.Rect("Text", badge).Stretch(0, 0, 1, 1, 6, 0, 6, 0).AddText(L10n.T("pause.newmoon.ready"), UiKit.TextSmall, Palette.Card, TextAnchor.MiddleCenter, FontStyle.Bold);
            badgeText.resizeTextForBestFit = true;
            badgeText.resizeTextMinSize = UiKit.TextFloor;
            badgeText.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            _newMoonLocked = UiKit.Rect("NewMoonLocked", _pauseCard).Place(0.5f, 0f, 0, 420, 700, 100)
                .AddText("", UiKit.TextBody, Palette.InkSoft, TextAnchor.MiddleCenter);
            _newMoonLocked.resizeTextForBestFit = true;
            _newMoonLocked.resizeTextMinSize = UiKit.TextFloor;
            _newMoonLocked.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
            ShowNewMoon();

            var resume = UiKit.Rect("Resume", _pauseCard).Place(0.5f, 0f, 0, 260, 620, 130);
            ChunkyButton resumeButton = null;
            resumeButton = UiKit.Chunky(resume, catalog.Panel, () =>
            {
                resumeButton.Press(_tweens);
                Resume();
            });
            UiKit.Rect("Text", resumeButton.FaceRect).Stretch(0, 0, 1, 1)
                .AddText(L10n.T("pause.resume"), 42, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);

            var reset = UiKit.Rect("Reset", _pauseCard).Place(0.5f, 0f, 0, 120, 700, UiKit.MinTouch);
            Image resetHit = reset.AddImage(null, new Color(0, 0, 0, 0));
            resetHit.raycastTarget = true;
            var resetButton = reset.gameObject.AddComponent<Button>();
            resetButton.transition = Selectable.Transition.None;
            resetButton.onClick.AddListener(OnResetPressed);
            _resetLabel = UiKit.Rect("Text", reset).Stretch(0, 0, 1, 1).AddText(L10n.T("pause.reset"), UiKit.TextTitle, Palette.InkSoft).FitBetween(UiKit.TextFloor, UiKit.TextTitle);

            _pause.SetActive(false);
        }

        public void RefreshMail()
        {
            int n = _mailCount != null ? _mailCount() : 0;
            if (_mailBadge.activeSelf != n > 0) _mailBadge.SetActive(n > 0);
            _mailBadgeText.text = n.ToString();
        }

        void ShowNewMoon()
        {
            bool ready = _newMoonReady != null && _newMoonReady();
            _newMoon.SetActive(ready);
            _newMoonLocked.gameObject.SetActive(!ready);
            if (ready) return;
            bool capped = _newMoonCapped != null && _newMoonCapped();
            _newMoonLocked.text = capped ? L10n.T("pause.newmoon.cap") : L10n.T("pause.newmoon.locked", _newMoonLevel != null ? _newMoonLevel() : NewMoon.FirstLevel);
        }

        Action AddToggleRow(GameCatalog catalog, string id, string label, float y, Func<bool> get, Action<bool> set)
        {
            RowLabel(UiKit.Rect(id + " Label", _pauseRows).Place(0.5f, 1f, -120, y, 460, 60), label);
            var pill = UiKit.Rect(id, _pauseRows).Place(0.5f, 1f, 262, y, 176, UiKit.MinTouch);
            Image plate = pill.AddImage(catalog.Panel, Palette.Track, true);
            plate.raycastTarget = true;
            Text text = UiKit.Rect("Text", pill).Stretch(0, 0, 1, 1).AddText("", UiKit.TextBody, Palette.InkSoft, TextAnchor.MiddleCenter, FontStyle.Bold);
            Action show = () =>
            {
                bool on = get();
                plate.color = on ? Palette.Carrot : Palette.Track;
                text.color = on ? Palette.OnCarrot : Palette.InkSoft;
                text.text = L10n.T(on ? "toggle.on" : "toggle.off");
            };
            show();
            var button = pill.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = plate;
            button.onClick.AddListener(() =>
            {
                Sfx.Click();
                set(!get());
                show();
            });
            return show;
        }

        void AddTuneRow(GameCatalog catalog, float y)
        {
            RowLabel(UiKit.Rect("Tune Label", _pauseRows).Place(0.5f, 1f, -200, y, 300, 60), L10n.T("pause.tune"));
            var pill = UiKit.Rect("Tune", _pauseRows).Place(0.5f, 1f, 130, y, 420, UiKit.MinTouch);
            Image plate = pill.AddImage(catalog.Panel, Palette.Track, true);
            plate.raycastTarget = true;
            Text text = UiKit.Rect("Text", pill).Stretch(0, 0, 1, 1, 48, 0, 48, 0)
                .AddText(TuneName(Sfx.CurrentTune), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiKit.Rect("Next", pill).Place(1f, 0.5f, -32, 0, 40, 60).AddText("›", 44, Palette.InkSoft, TextAnchor.MiddleCenter, FontStyle.Bold);
            var button = pill.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = plate;
            button.onClick.AddListener(() =>
            {
                Sfx.Click();
                Sfx.SetTune((Sfx.Tune)(((int)Sfx.CurrentTune + 1) % Sfx.TuneChoices));
                text.text = TuneName(Sfx.CurrentTune);
            });
        }

        static string TuneName(Sfx.Tune tune) => L10n.T("tune." + tune.ToString().ToLowerInvariant());

        void AddLanguageButton(GameCatalog catalog, string code, float x)
        {
            bool current = L10n.Code == code;
            var rt = UiKit.Rect("Language " + code, _pauseRows).Place(0.5f, 1f, x, PauseRow(2), 208, 60);
            UiKit.Touchable(rt, 208, 60);
            Image img = rt.AddImage(catalog.Panel, current ? Palette.Carrot : Palette.Alpha(Palette.Carrot, 0f), true);
            img.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = img;
            button.onClick.AddListener(() =>
            {
                if (L10n.Code == code) return;
                Sfx.Click();
                L10n.SetLocale(code);
            });
            UiKit.Rect("Text", rt).Stretch(0, 0, 1, 1)
                .AddText(L10n.T("lang." + code), UiKit.TextBody, current ? Palette.OnCarrot : Palette.InkSoft, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        public void SetProfile(string name, string code, Sprite avatar)
        {
            _profileName.text = name;
            _profileCode.text = code;
            if (avatar != null) _profileArt.sprite = avatar;
        }

        public void SkipTitle()
        {
            if (State != ShellState.Title) return;
            _titleGroup.blocksRaycasts = false;
            _title.SetActive(false);
            SetState(ShellState.Playing);
        }

        void AddVolumeRow(GameCatalog catalog, string id, string label, float y, float value, Action<float> onChange)
        {
            RowLabel(UiKit.Rect(id + " Label", _pauseRows).Place(0.5f, 1f, -200, y, 300, 60), label);
            var slider = UiKit.Rect(id, _pauseRows).Place(0.5f, 1f, 130, y, 420, 60);
            UiKit.AddSlider(slider, catalog.Panel, catalog.Round, value, onChange);
        }

        static Text RowLabel(RectTransform rt, string label)
        {
            Text text = rt.AddText(label, UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold).FitBetween(UiKit.TextFloor, UiKit.TextBody);
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        public void StartGame()
        {
            if (State != ShellState.Title) return;
            Sfx.Blip();
            SetState(ShellState.Playing);
            _titleGroup.blocksRaycasts = false;
            _tweens.Add(FadeSeconds, t => _titleGroup.alpha = 1f - t, Ease.OutCubic, done: () => _title.SetActive(false));
        }

        public void OpenPause()
        {
            if (State != ShellState.Playing) return;
            Sfx.Click();
            SetState(ShellState.Paused);
            _resetArmedAt = -99f;
            _resetLabel.text = L10n.T("pause.reset");
            _resetLabel.color = Palette.InkSoft;
            ShowNewMoon();
            RefreshMail();
            float room = ((RectTransform)_pause.transform).rect.height - 2f * PauseMargin;
            float least = PauseRowsTop + PauseRowsFoot + PauseLeastRows * PausePitch;
            float fits = room > 0f ? Mathf.Clamp(room, least, PauseHeight) : PauseHeight;
            float view = fits - PauseRowsTop - PauseRowsFoot;
            float peek = Mathf.Max((Mathf.Floor(view / PausePitch - 0.5f) + 0.5f) * PausePitch, PauseLeastRows * PausePitch);
            _pauseCard.sizeDelta = new Vector2(_pauseCard.sizeDelta.x, PauseRowsTop + peek + PauseRowsFoot);
            _pauseRowsView.offsetMin = new Vector2(_pauseRowsView.offsetMin.x, PauseRowsFoot);
            _pause.SetActive(true);
            _pauseGroup.alpha = 0f;
            _pauseGroup.blocksRaycasts = true;
            _pauseCard.localScale = Vector3.one * 0.8f;
            _tweens.Add(FadeSeconds, t => _pauseGroup.alpha = t, Ease.OutCubic);
            _tweens.Add(FadeSeconds, t => _pauseCard.localScale = Vector3.one * Mathf.LerpUnclamped(0.8f, 1f, t), Ease.OutBack);
        }

        public void Resume()
        {
            if (State != ShellState.Paused) return;
            Sfx.Click();
            SetState(ShellState.Playing);
            _pauseGroup.blocksRaycasts = false;
            _tweens.Add(FadeSeconds, t => _pauseGroup.alpha = 1f - t, Ease.OutCubic, done: () =>
            {
                if (State != ShellState.Paused) _pause.SetActive(false);
            });
        }

        void OnResetPressed()
        {
            if (Time.unscaledTime - _resetArmedAt <= 3f)
            {
                _resetArmedAt = -99f;
                _onReset();
                Resume();
                return;
            }
            _resetArmedAt = Time.unscaledTime;
            _resetLabel.text = L10n.T("pause.reset.confirm");
            _resetLabel.color = Palette.CarrotInk;
        }

        void SetState(ShellState next)
        {
            State = next;
            Changed?.Invoke(next);
        }

        public void Update(float time)
        {
            if (State == ShellState.Title)
            {
                Color c = _prompt.color;
                c.a = 0.75f + 0.25f * Mathf.Sin(time * (2f * Mathf.PI / 1.6f));
                _prompt.color = c;
            }
            else if (State == ShellState.Paused && _resetArmedAt > 0f && Time.unscaledTime - _resetArmedAt > 3f)
            {
                _resetArmedAt = -99f;
                _resetLabel.text = L10n.T("pause.reset");
                _resetLabel.color = Palette.InkSoft;
            }
        }
    }
}
