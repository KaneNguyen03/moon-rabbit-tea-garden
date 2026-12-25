using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed class ProfileView
    {
        public static Action<string> Clipboard = text => GUIUtility.systemCopyBuffer = text;

        public const float CardWidth = 860f, CardHeight = 2488f, ViewMargin = 24f, CueInset = 16f, CueWidth = 14f, CueEnds = 40f, CloseInset = 70f, CueGap = 8f, CueTop = CloseInset + UiKit.MinTouch / 2f + CueGap;
        public const float CodeRowHeight = UiKit.MinTouch + 2f * CodeRowPad, CodeRowPad = 8f, CodeRowY = -758f, CodeRowWidth = 740f, CodeInset = 32f, CopyWidth = 190f, CopyX = CodeRowWidth / 2f - CodeRowPad - CopyWidth / 2f;

        readonly GameObject _root;
        readonly RectTransform _card, _view;
        readonly ScrollRect _scroll;
        readonly GameCatalog _catalog;
        readonly Tweens _tweens;
        readonly Image _avatar;
        readonly Text _name, _code, _stats, _backup, _copyLabel, _linkNote, _cloudStatus, _restoreLocalLabel, _deleteLabel;
        int _deletePresses;
        float _deletePressedAt = -99f;
        readonly ChunkyButton _link, _push, _restore;
        readonly GameObject _restoreLocal;
        readonly Action _onNextAvatar, _onRename;
        readonly Func<string, GiftCodes.Result> _onRedeem;
        readonly RectTransform _giftField;
        readonly InputField _giftInput;
        readonly Text _giftNote;
        readonly Text _introsCount;
        Vector2 _giftHome;
        float _copiedAt = -99f;

        public bool IsOpen => _root.activeSelf;
        public RectTransform Root => _card;

        public ProfileView(RectTransform canvas, GameCatalog catalog, Tweens tweens, Action onNextAvatar, Action onRename, Action onLink,
            Action onPushCloud = null, Action onRestoreCloud = null, Action onRestoreLocal = null, Action onDeleteData = null,
            Func<string, GiftCodes.Result> onRedeem = null, Action onRate = null, Action onIntros = null)
        {
            _onRedeem = onRedeem;
            _catalog = catalog;
            _tweens = tweens;
            _onNextAvatar = onNextAvatar;
            _onRename = onRename;

            var overlay = UiKit.Rect("Profile", canvas).Stretch(0, 0, 1, 1);
            _root = overlay.gameObject;
            overlay.AddImage(null, Palette.Scrim).raycastTarget = true;
            var scrim = _root.AddComponent<Button>();
            scrim.transition = Selectable.Transition.None;
            scrim.onClick.AddListener(Close);

            _view = UiKit.Rect("View", overlay).Stretch(0, 0, 1, 1, 0, ViewMargin, 0, ViewMargin);
            _view.gameObject.AddComponent<RectMask2D>();
            _scroll = _view.gameObject.AddComponent<ScrollRect>();
            _scroll.horizontal = false;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            _scroll.scrollSensitivity = 40f;
            _scroll.viewport = _view;
            _card = UiKit.Rect("Card", _view).Place(0.5f, 1f, 0, -CardHeight / 2f, CardWidth, CardHeight);
            _scroll.content = _card;
            Scrollbar cue = UiKit.AddScrollCue(_scroll, _view, catalog.Panel);
            ((RectTransform)cue.transform).Stretch(0.5f, 0f, 0.5f, 1f, CardWidth / 2f - CueInset - CueWidth, CueEnds, -(CardWidth / 2f - CueInset), CueTop);
            _card.AddShadow(26f, 16f, 0.45f);
            UiKit.Rect("Lip", _card).Stretch(0, 0, 1, 1).AddImage(catalog.Panel, Palette.CardLip, true);
            UiKit.Rect("Face", _card).Stretch(0, 0, 1, 1, 0, 12, 0, 0).AddImage(catalog.Panel, Palette.Paper, true).raycastTarget = true;
            UiKit.Rect("Title", _card).Place(0.5f, 1f, 0, -80, 600, 70)
                .AddText(L10n.T("profile.title"), 52, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);

            var avatar = UiKit.Rect("Avatar", _card).Place(0.5f, 1f, 0, -270, 240, 240);
            Image frame = avatar.AddImage(catalog.Round, Palette.Lantern);
            frame.raycastTarget = true;
            var avatarButton = avatar.gameObject.AddComponent<Button>();
            avatarButton.transition = Selectable.Transition.None;
            avatarButton.targetGraphic = frame;
            avatarButton.onClick.AddListener(() => { Sfx.Click(); _onNextAvatar(); });
            UiKit.Rect("Inner", avatar).Stretch(0, 0, 1, 1, 10, 10, 10, 10).AddImage(catalog.Round, Palette.Card);
            _avatar = UiKit.Rect("Art", avatar).Stretch(0, 0, 1, 1, 24, 18, 24, 30).AddImage(catalog.Rabbit, Color.white);
            _avatar.preserveAspect = true;
            var intros = UiKit.Rect("Intros", _card).Place(0f, 1f, 160, -250, 230, UiKit.MinTouch);
            Image introsPlate = intros.AddImage(catalog.Panel, Palette.Track, true);
            introsPlate.raycastTarget = true;
            var introsButton = intros.gameObject.AddComponent<Button>();
            introsButton.transition = Selectable.Transition.None;
            introsButton.targetGraphic = introsPlate;
            introsButton.onClick.AddListener(() => { Sfx.Click(); onIntros?.Invoke(); });
            Text introsLabel = UiKit.Rect("Text", intros).Stretch(0, 0.45f, 1, 1, 12, 0, 12, 8)
                .AddText(L10n.T("profile.intros"), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            introsLabel.resizeTextForBestFit = true;
            introsLabel.resizeTextMinSize = UiKit.TextFloor;
            introsLabel.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
            _introsCount = UiKit.Rect("Count", intros).Stretch(0, 0, 1, 0.5f, 12, 10, 12, 0)
                .AddText("", UiKit.TextSmall, Palette.InkSoft, TextAnchor.MiddleCenter);
            _introsCount.resizeTextForBestFit = true;
            _introsCount.resizeTextMinSize = UiKit.TextFloor;
            _introsCount.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);

            UiKit.Rect("AvatarHint", _card).Place(0.5f, 1f, 0, -420, 700, 48)
                .AddText(L10n.T("profile.avatar.hint"), UiKit.TextSmall, Palette.InkSoft, TextAnchor.MiddleCenter).OneLineBetween(UiKit.TextFloor, UiKit.TextSmall);

            _name = UiKit.Rect("Name", _card).Place(0.5f, 1f, -40, -514, 600, 70)
                .AddText("", 44, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            _name.resizeTextForBestFit = true;
            _name.resizeTextMinSize = UiKit.TextFloor;
            _name.resizeTextMaxSize = 44;
            var rename = UiKit.Rect("Rename", _card).Place(0.5f, 1f, 310, -514, UiKit.MinTouch, UiKit.MinTouch);
            Image renamePlate = rename.AddImage(catalog.Round, Palette.Track);
            renamePlate.raycastTarget = true;
            var renameButton = rename.gameObject.AddComponent<Button>();
            renameButton.transition = Selectable.Transition.None;
            renameButton.targetGraphic = renamePlate;
            renameButton.onClick.AddListener(() => { Sfx.Click(); _onRename(); });
            UiKit.Rect("Text", rename).Stretch(0, 0, 1, 1).AddText("✎", 40, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);

            _stats = UiKit.Rect("Stats", _card).Place(0.5f, 1f, 0, -624, 760, 96)
                .AddText("", UiKit.TextBody, Palette.InkSoft, TextAnchor.MiddleCenter).FitBetween(UiKit.TextFloor, UiKit.TextBody);

            var codeRow = UiKit.Rect("CodeRow", _card).Place(0.5f, 1f, 0, CodeRowY, CodeRowWidth, CodeRowHeight);
            codeRow.AddImage(catalog.Panel, Palette.Track, true);
            float words = CodeRowWidth - CodeInset - CopyWidth - 2f * CodeRowPad;
            UiKit.Rect("Label", codeRow).Stretch(0, 0.5f, 0, 1, CodeInset, 0, -(CodeInset + words), 4)
                .AddText(L10n.T("profile.code"), UiKit.TextSmall, Palette.InkSoft, TextAnchor.LowerLeft).OneLineBetween(UiKit.TextFloor, UiKit.TextSmall);
            _code = UiKit.Rect("Code", _card).Place(0.5f, 1f, -CodeRowWidth / 2f + CodeInset + words / 2f, CodeRowY - CodeRowHeight / 4f, words, CodeRowHeight / 2f - 8f)
                .AddText("", 38, Palette.Ink, TextAnchor.UpperLeft, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, 38);
            var copy = UiKit.Rect("Copy", _card).Place(0.5f, 1f, CopyX, CodeRowY, CopyWidth, UiKit.MinTouch);
            ChunkyButton copyButton = null;
            copyButton = UiKit.Chunky(copy, catalog.Panel, () =>
            {
                copyButton.Press(_tweens);
                Sfx.Blip();
                Clipboard(_code.text);
                _copiedAt = Time.unscaledTime;
                _copyLabel.text = L10n.T("profile.copied");
            });
            _copyLabel = UiKit.Rect("Text", copyButton.FaceRect).Stretch(0, 0, 1, 1, 8, 0, 8, 0)
                .AddText(L10n.T("profile.copy"), UiKit.TextBody, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);

            _giftField = UiKit.Rect("GiftCode", _card).Place(0.5f, 1f, -120, -903, 480, UiKit.MinTouch);
            _giftHome = _giftField.anchoredPosition;
            Image giftPlate = _giftField.AddImage(catalog.Panel, Palette.Card, true);
            giftPlate.raycastTarget = true;
            Text giftText = UiKit.Rect("Text", _giftField).Stretch(0, 0, 1, 1, 28, 0, 28, 0)
                .AddText("", UiKit.TextTitle, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            giftText.supportRichText = false;
            Text giftHint = UiKit.Rect("Hint", _giftField).Stretch(0, 0, 1, 1, 28, 0, 28, 0)
                .AddText(L10n.T("gift.hint"), UiKit.TextBody, Palette.InkSoft, TextAnchor.MiddleLeft);
            giftHint.resizeTextForBestFit = true;
            giftHint.resizeTextMinSize = UiKit.TextFloor;
            giftHint.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
            _giftInput = _giftField.gameObject.AddComponent<InputField>();
            _giftInput.targetGraphic = giftPlate;
            _giftInput.textComponent = giftText;
            _giftInput.placeholder = giftHint;
            _giftInput.lineType = InputField.LineType.SingleLine;
            _giftInput.characterLimit = 24;
            _giftInput.onEndEdit.AddListener(_ => { if (Application.isPlaying && SubmitPressed()) Redeem(); });
            var redeem = UiKit.Rect("Redeem", _card).Place(0.5f, 1f, CopyX, -903, CopyWidth, UiKit.MinTouch);
            ChunkyButton redeemButton = null;
            redeemButton = UiKit.Chunky(redeem, catalog.Panel, () =>
            {
                redeemButton.Press(_tweens);
                Redeem();
            });
            Text redeemLabel = UiKit.Rect("Text", redeemButton.FaceRect).Stretch(0, 0, 1, 1, 8, 0, 8, 0)
                .AddText(L10n.T("gift.redeem"), UiKit.TextBody, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold);
            redeemLabel.resizeTextForBestFit = true;
            redeemLabel.resizeTextMinSize = UiKit.TextFloor;
            redeemLabel.resizeTextMaxSize = UiKit.Scaled(UiKit.TextBody);
            _giftNote = UiKit.Rect("GiftNote", _card).Place(0.5f, 1f, 0, -1024, 740, 96)
                .AddText("", UiKit.TextSmall, Palette.CarrotInk, TextAnchor.MiddleLeft, FontStyle.Bold).FitBetween(UiKit.TextFloor, UiKit.TextSmall);

            UiKit.Rect("BackupTitle", _card).Place(0.5f, 1f, 0, -1106, 740, 52)
                .AddText(L10n.T("backup.title"), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);
            _backup = UiKit.Rect("Backup", _card).Place(0.5f, 1f, 0, -1182, 740, 96)
                .AddText("", UiKit.TextBody, Palette.InkSoft, TextAnchor.MiddleLeft).FitBetween(UiKit.TextFloor, UiKit.TextBody);
            var link = UiKit.Rect("Link", _card).Place(0.5f, 1f, 0, -1308, 620, 110);
            _link = UiKit.Chunky(link, catalog.Panel, () => { Sfx.Blip(); onLink(); });
            UiKit.Rect("Text", _link.FaceRect).Stretch(0, 0, 1, 1, 12, 0, 12, 0)
                .AddText(L10n.T("backup.link"), UiKit.TextTitle, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextTitle);
            _linkNote = UiKit.Rect("LinkNote", _card).Place(0.5f, 1f, 0, -1462, 740, 160)
                .AddText("", UiKit.TextSmall, Palette.InkSoft, TextAnchor.MiddleCenter).FitBetween(UiKit.TextFloor, UiKit.TextSmall);

            _cloudStatus = UiKit.Rect("CloudStatus", _card).Place(0.5f, 1f, 0, -1600, 740, 96)
                .AddText("", UiKit.TextBody, Palette.InkSoft, TextAnchor.MiddleLeft).FitBetween(UiKit.TextFloor, UiKit.TextBody);
            var push = UiKit.Rect("CloudPush", _card).Place(0.5f, 1f, -185, -1732, 350, 100);
            _push = UiKit.Chunky(push, catalog.Panel, () => { Sfx.Blip(); onPushCloud?.Invoke(); });
            UiKit.Rect("Text", _push.FaceRect).Stretch(0, 0, 1, 1, 10, 0, 10, 0).AddText(L10n.T("cloud.push"), UiKit.TextBody, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);
            var restore = UiKit.Rect("CloudRestore", _card).Place(0.5f, 1f, 185, -1732, 350, 100);
            _restore = UiKit.Chunky(restore, catalog.Panel, () => { Sfx.Blip(); onRestoreCloud?.Invoke(); });
            UiKit.Rect("Text", _restore.FaceRect).Stretch(0, 0, 1, 1, 10, 0, 10, 0).AddText(L10n.T("cloud.restore"), UiKit.TextBody, Palette.OnCarrot, TextAnchor.MiddleCenter, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);
            var restoreLocal = UiKit.Rect("RestoreLocal", _card).Place(0.5f, 1f, 0, -1866, 740, UiKit.MinTouch);
            Image restoreHit = restoreLocal.AddImage(null, new Color(0, 0, 0, 0));
            restoreHit.raycastTarget = true;
            var restoreLocalButton = restoreLocal.gameObject.AddComponent<Button>();
            restoreLocalButton.transition = Selectable.Transition.None;
            restoreLocalButton.onClick.AddListener(() => { Sfx.Click(); onRestoreLocal?.Invoke(); });
            _restoreLocalLabel = UiKit.Rect("Text", restoreLocal).Stretch(0, 0, 1, 1).AddText("", UiKit.TextSmall, Palette.InkSoft, TextAnchor.MiddleCenter).FitBetween(UiKit.TextFloor, UiKit.TextSmall);
            _restoreLocal = restoreLocal.gameObject;
            _restoreLocal.SetActive(false);

            UiKit.Rect("PrivacyTitle", _card).Place(0.5f, 1f, -140, -2013, 460, 52)
                .AddText(L10n.T("privacy.title"), UiKit.TextBody, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold).OneLineBetween(UiKit.TextFloor, UiKit.TextBody);
            var rate = UiKit.Rect("Rate", _card).Place(0.5f, 1f, 240, -2013, 260, UiKit.MinTouch);
            Image rateHit = rate.AddImage(null, new Color(0, 0, 0, 0));
            rateHit.raycastTarget = true;
            var rateButton = rate.gameObject.AddComponent<Button>();
            rateButton.transition = Selectable.Transition.None;
            rateButton.onClick.AddListener(() => { Sfx.Click(); onRate?.Invoke(); });
            UiKit.Rect("Text", rate).Stretch(0, 0, 1, 1).AddText(L10n.T("review.rate"), UiKit.TextBody, Palette.CarrotInk, TextAnchor.MiddleRight, FontStyle.Bold)
                .FitOneLine(260, UiKit.TextFloor);
            var privacy = UiKit.Rect("Privacy", _card).Place(0.5f, 1f, 0, -2160, 740, UiKit.MinTouch);
            Image privacyHit = privacy.AddImage(null, new Color(0, 0, 0, 0));
            privacyHit.raycastTarget = true;
            var privacyButton = privacy.gameObject.AddComponent<Button>();
            privacyButton.transition = Selectable.Transition.None;
            privacyButton.onClick.AddListener(() => { Sfx.Click(); OpenUrl(AppInfo.PrivacyUrl); });
            UiKit.Rect("Text", privacy).Stretch(0, 0, 1, 1).AddText(L10n.T("privacy.open"), UiKit.TextBody, Palette.CarrotInk, TextAnchor.MiddleLeft, FontStyle.Bold).FitBetween(UiKit.TextFloor, UiKit.TextBody);
            Text support = UiKit.Rect("Support", _card).Place(0.5f, 1f, 0, -2283, 740, 96)
                .AddText(L10n.T("privacy.support", AppInfo.SupportEmail), UiKit.TextSmall, Palette.InkSoft, TextAnchor.MiddleLeft);
            support.resizeTextForBestFit = true;
            support.resizeTextMinSize = UiKit.TextFloor;
            support.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            support.verticalOverflow = VerticalWrapMode.Truncate;
            var delete = UiKit.Rect("DeleteData", _card).Place(0.5f, 1f, 0, -2415, 740, UiKit.MinTouch);
            Image deleteHit = delete.AddImage(null, new Color(0, 0, 0, 0));
            deleteHit.raycastTarget = true;
            var deleteButton = delete.gameObject.AddComponent<Button>();
            deleteButton.transition = Selectable.Transition.None;
            deleteButton.onClick.AddListener(() =>
            {
                Sfx.Click();
                _deletePresses++;
                _deletePressedAt = Time.unscaledTime;
                if (_deletePresses >= 3)
                {
                    _deletePresses = 0;
                    onDeleteData?.Invoke();
                    return;
                }
                _deleteLabel.text = L10n.T(_deletePresses == 1 ? "privacy.delete.once" : "privacy.delete.twice");
            });
            _deleteLabel = UiKit.Rect("Text", delete).Stretch(0, 0, 1, 1).AddText(L10n.T("privacy.delete"), UiKit.TextSmall, Palette.Tiers[5], TextAnchor.MiddleLeft, FontStyle.Bold);
            _deleteLabel.resizeTextForBestFit = true;
            _deleteLabel.resizeTextMinSize = UiKit.TextFloor;
            _deleteLabel.resizeTextMaxSize = UiKit.Scaled(UiKit.TextSmall);
            _deleteLabel.verticalOverflow = VerticalWrapMode.Truncate;

            var close = UiKit.Rect("Close", _card).Place(1f, 1f, -CloseInset, -CloseInset, UiKit.MinTouch, UiKit.MinTouch);
            Image closeImage = close.AddImage(catalog.Round, Palette.Track);
            closeImage.raycastTarget = true;
            var closeButton = close.gameObject.AddComponent<Button>();
            closeButton.transition = Selectable.Transition.None;
            closeButton.targetGraphic = closeImage;
            closeButton.onClick.AddListener(() => { Sfx.Click(); Close(); });
            UiKit.Rect("Text", close).Stretch(0, 0, 1, 1).AddText("×", 48, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);

            _root.SetActive(false);
        }

        public static string NameOf(GameState s) => string.IsNullOrEmpty(s.Profile.GardenName) ? L10n.T("profile.unnamed") : s.Profile.GardenName;

        public static string Clock(long unixSeconds)
        {
            if (unixSeconds <= 0) return "—";
            return DateTimeOffset.FromUnixTimeSeconds(unixSeconds).ToLocalTime().ToString("HH:mm dd/MM", System.Globalization.CultureInfo.InvariantCulture);
        }

        public static string ProviderName(AccountProvider provider)
        {
            switch (provider)
            {
                case AccountProvider.GameCenter: return L10n.T("provider.gamecenter");
                case AccountProvider.PlayGames: return L10n.T("provider.playgames");
                case AccountProvider.Apple: return L10n.T("provider.apple");
                case AccountProvider.Google: return L10n.T("provider.google");
                default: return "";
            }
        }

        public static string BackupLine(IAccountService account)
        {
            switch (account.State)
            {
                case BackupState.Linked: return L10n.T("backup.linked", account.LinkedName);
                case BackupState.Linking: return L10n.T("backup.linking", ProviderName(account.Provider));
                case BackupState.Failed: return L10n.T("backup.failed", ProviderName(account.Provider));
                default: return L10n.T("backup.local");
            }
        }

        public static string CloudLine(CloudStatus cloud)
        {
            if (!cloud.Available) return L10n.T(cloud.SignedOut ? "cloud.status.signin" : "cloud.status.off");
            SyncOutcome? last = cloud.Last?.Outcome;
            if (last == SyncOutcome.NeedsChoice) return L10n.T("cloud.status.choice");
            if (last == SyncOutcome.Offline) return L10n.T("cloud.status.offline");
            if (last == SyncOutcome.TooLarge) return L10n.T("cloud.status.toolarge");
            if (last == SyncOutcome.NewerVersion) return L10n.T("cloud.status.newer");
            if (cloud.Last != null && cloud.Last.RemoteWasCorrupt && cloud.LastPushedAt < 0) return L10n.T("cloud.status.corrupt");
            return cloud.LastPushedAt > 0 ? L10n.T("cloud.status.at", Clock(cloud.LastPushedAt)) : L10n.T("cloud.status.never");
        }

        public static Action<string> OpenUrl = url => Application.OpenURL(url);

        public void Open(IReadOnlyList<StationDef> defs, GameState s, IAccountService account, CloudStatus cloud = default)
        {
            _giftInput.text = "";
            _giftNote.text = "";
            _giftField.anchoredPosition = _giftHome;
            _deletePresses = 0;
            if (_deleteLabel != null) _deleteLabel.text = L10n.T("privacy.delete");
            _copiedAt = -99f;
            _copyLabel.text = L10n.T("profile.copy");
            _root.SetActive(true);
            Vector2 insets = GardenScreen.SafeInsets();
            _view.offsetMin = new Vector2(0f, insets.x + ViewMargin);
            _view.offsetMax = new Vector2(0f, -(insets.y + ViewMargin));
            float spare = _view.rect.height - CardHeight;
            _scroll.vertical = spare < 0f;
            _card.anchoredPosition = new Vector2(0f, spare < 0f ? -CardHeight / 2f : -_view.rect.height / 2f);
            _scroll.velocity = Vector2.zero;
            _view.localScale = Vector3.one * 0.85f;
            _tweens.Add(Motion.Time(0.25f), t => { if (_view != null) _view.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, t); }, Motion.Curve(Ease.OutBack));
            Refresh(defs, s, account, cloud);
        }

        public void Close()
        {
            _root.SetActive(false);
        }

        public void Refresh(IReadOnlyList<StationDef> defs, GameState s, IAccountService account, CloudStatus cloud = default)
        {
            if (!IsOpen) return;
            if (_deletePresses > 0 && Time.unscaledTime - _deletePressedAt > 6f)
            {
                _deletePresses = 0;
                _deleteLabel.text = L10n.T("privacy.delete");
            }
            _cloudStatus.text = CloudLine(cloud);
            _push.SetEnabled(cloud.Available);
            _restore.SetEnabled(cloud.Available);
            _push.FaceRect.GetComponentInChildren<Text>().color = ChunkyButton.InkFor(cloud.Available);
            _restore.FaceRect.GetComponentInChildren<Text>().color = ChunkyButton.InkFor(cloud.Available);
            if (_restoreLocal.activeSelf != cloud.HasLocalBackup) _restoreLocal.SetActive(cloud.HasLocalBackup);
            if (cloud.HasLocalBackup) _restoreLocalLabel.text = L10n.T("cloud.restore.local", Clock(cloud.LocalBackupAt));
            Rabbit avatar = Profile.Avatar(s);
            _avatar.sprite = avatar != null ? _catalog.RabbitArt(avatar) : _catalog.Rabbit;
            _name.text = NameOf(s);
            _code.text = s.Profile.Code;
            _introsCount.text = L10n.T("profile.intros.count", Intros.Opened(s).Count, Intros.All.Length);
            int open = 0;
            for (int i = 0; i < s.Levels.Length; i++) if (s.Levels[i] > 0) open++;
            _stats.text = s.Season > 0
                ? L10n.T("profile.stats.season", Garden.Level(s), s.Rabbits.Count, open, s.Season, (int)System.Math.Round((NewMoon.Bonus(s) - 1d) * 100d))
                : L10n.T("profile.stats", Garden.Level(s), s.Rabbits.Count, open);
            if (_copiedAt > 0f && Time.unscaledTime - _copiedAt > 1.5f)
            {
                _copiedAt = -99f;
                _copyLabel.text = L10n.T("profile.copy");
            }

            bool linked = account.State == BackupState.Linked;
            _backup.text = BackupLine(account);
            _link.SetEnabled(account.CanLink && !linked);
            _link.FaceRect.GetComponentInChildren<Text>().color = ChunkyButton.InkFor(account.CanLink && !linked);
            string reward = s.Profile.LinkRewarded ? "" : L10n.T("backup.reward", Profile.LinkRewardClovers);
            _linkNote.text = linked ? "" : (account.CanLink ? reward : L10n.T("backup.soon") + (reward.Length > 0 ? "\n" + reward : ""));
        }

        public InputField GiftInput => _giftInput;

        public int Refusals { get; private set; }

        public void Redeem()
        {
            string typed = _giftInput.text;
            GiftCodes.Result result = _onRedeem != null && !string.IsNullOrWhiteSpace(typed) ? _onRedeem(typed) : GiftCodes.Result.Invalid;
            if (result == GiftCodes.Result.Ok)
            {
                _giftInput.text = "";
                _giftNote.text = "";
                return;
            }
            Refusals++;
            _giftNote.text = L10n.T(result == GiftCodes.Result.Expired ? "gift.expired" : result == GiftCodes.Result.Used ? "gift.used" : "gift.invalid");
            Sfx.Deny();
            Haptics.Light();
            Vector2 home = _giftHome;
            _tweens.Add(0.32f, t =>
            {
                if (_giftField == null) return;
                _giftField.anchoredPosition = home + new Vector2(Mathf.Sin(t * Mathf.PI * 6f) * (1f - t) * 16f, 0f);
            }, Ease.Linear, 0f, () => { if (_giftField != null) _giftField.anchoredPosition = home; });
        }

        static bool SubmitPressed()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            return keyboard != null && (keyboard.enterKey.isPressed || keyboard.numpadEnterKey.isPressed);
        }
    }
}
