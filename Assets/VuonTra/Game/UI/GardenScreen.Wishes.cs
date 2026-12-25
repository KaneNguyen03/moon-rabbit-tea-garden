using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed partial class GardenScreen
    {
        public const float WishBubbleSize = 96f, WishBubbleStep = 104f, WishBubbleDip = 12f, WishChipGap = 10f, WishTail = 10f, WishRoom = 6f;
        public const string WishStoryKey = "wish.story.new";
        static readonly Vector2[] WishNudges =
        {
            Vector2.zero, new Vector2(0f, -WishBubbleDip), new Vector2(WishBubbleStep / 2f, 0f), new Vector2(-WishBubbleStep / 2f, 0f),
            new Vector2(WishBubbleStep, 0f), new Vector2(-WishBubbleStep, 0f), new Vector2(0f, WishBubbleStep),
            new Vector2(WishBubbleStep, WishBubbleStep), new Vector2(-WishBubbleStep, WishBubbleStep), new Vector2(0f, 2f * WishBubbleStep),
        };

        readonly List<RectTransform> _wishBubbles = new List<RectTransform>();
        readonly long[] _wishShownIds = new long[Wishes.MaxOpen];
        readonly List<Rect> _wishBlocked = new List<Rect>();

        public IReadOnlyList<RectTransform> WishBubbles => _wishBubbles;

        Text _wishNote;
        LayoutElement _wishNoteLayout;
        int _wishNoteKey;
        static readonly string[] FrontParts = { "Level", "Pad", "CanUp" };

        public Text WishNote => _wishNote;

        void BuildWishNote(RectTransform quests)
        {
            _wishNote = AddNote(quests, "");
            _wishNote.name = "Wishes";
            _wishNote.color = Palette.Ink;
            _wishNote.horizontalOverflow = HorizontalWrapMode.Wrap;
            _wishNote.resizeTextForBestFit = true;
            _wishNote.resizeTextMinSize = 16;
            _wishNote.resizeTextMaxSize = 25;
            _wishNoteLayout = _wishNote.GetComponent<LayoutElement>();
            _wishNote.gameObject.SetActive(false);
            _wishNoteKey = 0;
        }

        void RefreshWishNote()
        {
            if (_wishNote == null) return;
            GameState s = Runner.State;
            IReadOnlyList<Wish> open = Wishes.Open(s);
            int k = 17;
            for (int i = 0; i < open.Count; i++) k = ((k * 31 + open[i].Rabbit.GetHashCode()) * 31 + (int)open[i].Kind) * 31 + open[i].Count;
            if (k == _wishNoteKey) return;
            _wishNoteKey = k;
            var lines = new System.Text.StringBuilder();
            foreach (Wish w in open)
            {
                Rabbit r = Rabbits.Find(s, w.Rabbit);
                if (r == null) continue;
                if (lines.Length > 0) lines.Append('\n');
                lines.Append(L10n.T("quests.wish", r.Name, RabbitDetailView.WishText(Runner.Defs, s, w)));
            }
            bool show = lines.Length > 0;
            _wishNote.text = lines.ToString();
            _wishNoteLayout.preferredHeight = 44f * Mathf.Max(1, open.Count);
            if (_wishNote.gameObject.activeSelf != show) _wishNote.gameObject.SetActive(show);
        }

        public long WishBubbleRabbit(int i) => i >= 0 && i < _wishShownIds.Length ? _wishShownIds[i] : 0;

        void BuildWishBubbles(GameCatalog catalog)
        {
            _wishBubbles.Clear();
            for (int i = 0; i < Wishes.MaxOpen; i++)
            {
                int index = i;
                RectTransform bubble = UiKit.Rect("Wish " + i, _street).Place(0f, 0f, 0, 0, WishBubbleSize, WishBubbleSize);
                bubble.pivot = new Vector2(0.5f, 0f);
                UiKit.Rect("Shadow", bubble).Place(0.5f, 0.5f, 0, -5, 90, 90).AddImage(catalog.Round, Palette.Alpha(Palette.Night, 0.25f));
                var tail = UiKit.Rect("Tail", bubble).Place(0.5f, 0f, 0, 8, 24, 24);
                tail.localRotation = Quaternion.Euler(0, 0, 45f);
                tail.AddImage(catalog.Panel, Palette.Paper, true);
                Image plate = UiKit.Rect("Plate", bubble).Place(0.5f, 0.5f, 0, 5, 90, 90).AddImage(catalog.Round, Palette.Paper);
                plate.raycastTarget = true;
                var button = bubble.gameObject.AddComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.targetGraphic = plate;
                button.onClick.AddListener(() => OnWishTap(index));
                UiKit.Touchable(bubble, WishBubbleSize, WishBubbleSize, WorldTouch);
                UiKit.Rect("Star", plate.rectTransform).Stretch(0, 0, 1, 1).AddText(RabbitDetailView.Star, 50, Palette.Lantern, TextAnchor.MiddleCenter);
                bubble.gameObject.SetActive(false);
                _wishBubbles.Add(bubble);
                _wishShownIds[i] = 0;
            }
        }

        void UpdateWishes()
        {
            if (_wishBubbles.Count == 0 || Runner == null || Runner.State == null) return;
            IReadOnlyList<Wish> open = Wishes.Open(Runner.State);
            RefreshWishNote();
            if (open.Count == 0)
            {
                for (int i = 0; i < _wishBubbles.Count; i++)
                {
                    if (_wishBubbles[i].gameObject.activeSelf) _wishBubbles[i].gameObject.SetActive(false);
                    _wishShownIds[i] = 0;
                }
                return;
            }
            _wishBlocked.Clear();
            BlockedByFronts(_wishBlocked);
            for (int i = 0; i < _tierChips.Count; i++)
                if (_tierChips[i].gameObject.activeInHierarchy) _wishBlocked.Add(StreetRect(_tierChips[i].rectTransform));
            BlockPlate(_mortarPlate);
            BlockPlate(_basketPlate);
            BlockPlate(_jarPlate);
            BlockPlate(_pondPlate);
            if (PhotoAskShown) _wishBlocked.Add(StreetRect(_askBubble));
            for (int i = 0; i < _wishBubbles.Count; i++)
            {
                RectTransform bubble = _wishBubbles[i];
                Wish w = i < open.Count ? open[i] : null;
                Vector2 head = Vector2.zero;
                bool show = w != null && !PhotoMode && WishSpot(w.Rabbit, out head);
                if (bubble.gameObject.activeSelf != show) bubble.gameObject.SetActive(show);
                if (!show)
                {
                    _wishShownIds[i] = 0;
                    continue;
                }
                bool asking = PhotoAskShown && _askShownId == w.Rabbit;
                Vector2 at = ClearSpot(head + (asking ? new Vector2(WishBubbleStep, 0f) : Vector2.zero));
                bubble.anchoredPosition = at;
                _wishBlocked.Add(BubbleRect(at));
                if (_wishShownIds[i] == w.Rabbit) continue;
                _wishShownIds[i] = w.Rabbit;
                SpringAskBubble(bubble);
            }
            int top = _street.childCount - 1 - (PhotoAskShown ? 1 : 0);
            for (int i = _wishBubbles.Count - 1; i >= 0; i--)
            {
                RectTransform bubble = _wishBubbles[i];
                if (!bubble.gameObject.activeSelf) continue;
                if (bubble.GetSiblingIndex() != top) bubble.SetSiblingIndex(top);
                top--;
            }
        }

        Vector2 ClearSpot(Vector2 head)
        {
            Vector2 best = head;
            float bestCover = float.MaxValue;
            foreach (Vector2 nudge in WishNudges)
            {
                float cover = CoverOf(BubbleRect(head + nudge));
                if (cover <= 0f) return head + nudge;
                if (cover < bestCover)
                {
                    bestCover = cover;
                    best = head + nudge;
                }
            }
            return best;
        }

        float CoverOf(Rect r)
        {
            float cover = 0f;
            for (int i = 0; i < _wishBlocked.Count; i++)
            {
                Rect b = _wishBlocked[i];
                float w = Mathf.Min(r.xMax, b.xMax) - Mathf.Max(r.xMin, b.xMin);
                float h = Mathf.Min(r.yMax, b.yMax) - Mathf.Max(r.yMin, b.yMin);
                if (w > 0f && h > 0f) cover += w * h;
            }
            return cover;
        }

        static Rect BubbleRect(Vector2 at) =>
            new Rect(at.x - WishBubbleSize / 2f - WishRoom, at.y - WishTail, WishBubbleSize + 2f * WishRoom, WishBubbleSize + WishTail + WishRoom);

        void BlockPlate(Text line)
        {
            if (line != null && line.gameObject.activeInHierarchy && line.transform.parent is RectTransform plate) _wishBlocked.Add(StreetRect(plate));
        }

        bool WishSpot(long id, out Vector2 head)
        {
            if (!AskSpot(id, out head, out _)) return false;
            GameState s = Runner.State;
            for (int i = 0; i < _actors.Count && i < _tierChips.Count; i++)
            {
                Rabbit worker = Rabbits.AtStation(s, i);
                if (worker == null || worker.Id != id || !_tierChips[i].gameObject.activeInHierarchy) continue;
                Rect chip = StreetRect(_tierChips[i].rectTransform);
                head = new Vector2(chip.center.x, chip.yMax + WishChipGap);
                break;
            }
            return true;
        }

        public Rect RectOnStreet(RectTransform rt) => StreetRect(rt);

        public void BlockedByFronts(List<Rect> into)
        {
            if (_frontPartsOf != _actors.Count || (_frontParts.Count > 0 && _frontParts[0] == null)) CollectFrontParts();
            for (int i = 0; i < _frontParts.Count; i++)
            {
                RectTransform rt = _frontParts[i];
                if (rt != null && rt.gameObject.activeInHierarchy) into.Add(StreetRect(rt));
            }
        }

        readonly List<RectTransform> _frontParts = new List<RectTransform>();
        int _frontPartsOf = -1;

        void CollectFrontParts()
        {
            _frontParts.Clear();
            _frontPartsOf = _actors.Count;
            foreach (StationActorView actor in _actors)
            {
                if (actor.Front == null) continue;
                foreach (string part in FrontParts)
                    if (actor.Front.Find(part) is RectTransform rt) _frontParts.Add(rt);
            }
        }

        void OnWishTap(int index)
        {
            long id = WishBubbleRabbit(index);
            if (id <= 0 || Rabbits.Find(Runner.State, id) == null) return;
            Sfx.Click();
            Detail.OpenAtWish(Runner.Defs, Runner.State, id);
        }

        void OpenRabbit(long id)
        {
            if (Wishes.Of(Runner.State, id) != null) Detail.OpenAtWish(Runner.Defs, Runner.State, id);
            else Detail.Open(Runner.Defs, Runner.State, id);
        }

        void OnWishGranted(WishGrant grant)
        {
            Rabbit r = Rabbits.Find(Runner.State, grant.Wish.Rabbit);
            if (r == null || !AskSpot(r.Id, out Vector2 head, out _)) return;
            Personality temper = Runner.TemperOf(r);
            Vector2 at = Feel.PointOf(_street, head);
            Feel.FloatText(at + new Vector2(-40, 20), RabbitDetailView.Star, Palette.Lantern, 48);
            Feel.FloatText(at + new Vector2(40, 40), "♥", Palette.Blush, 44);
            Feel.FloatText(at + new Vector2(0, 90), "+" + Wishes.BondPoints + " ♥", Palette.Blush, 34);
            Sfx.Reward();
            Haptics.Light();
            SayAt(head + new Vector2(0, WishBubbleSize), L10n.T(Wishes.ThanksKey(temper), r.Name));
            if (grant.StoryUnlocked) Feel.Moment(L10n.T(WishStoryKey, r.Name), L10n.T("wish.story.where"));
        }
    }
}
