using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed partial class GardenScreen
    {
        const float CentredAt = 0.6f;
        public const float PadScale = StationScale;
        public const float HudHeight = HudCover;
        public const float LockedBandOverreach = MistEdgeOut;
        const float StoneLanternHeight = 150f, ClusterPlanterHeight = 92f, ClusterMushroomsHeight = 84f * DecorScale, ClusterPoolWidth = 300f, ClusterKeepOff = 160f;

        const float TierChipX = -72f, TierChipY = 122f, TierChipLift = 40f;
        const float ClusterFade = 0.15f, SeatHalfWidth = 80f, SeatBelow = 20f, SeatAbove = 140f, DecorSpotHalfWidth = 70f, DecorSpotHeight = 140f;

        RectTransform _stoneLanterns;
        readonly List<ClusterView> _clusters = new List<ClusterView>();
        DressingBox[] _clusterHomes = new DressingBox[0];
        double?[] _dressingPlaced = new double?[0];
        int _clusterLayout;

        sealed class ClusterView
        {
            public LanternCluster Def;
            public RectTransform Group;
            public CanvasGroup Fade;
            public bool Shown;
            public float Shift;
            public int Run;
        }

        public static float ClusterMargin => ReadMargin / ZoomDefault;

        public Rect BoughtStationsBox
        {
            get
            {
                int bought = Runner != null && Runner.State != null ? Mathf.Clamp(Runner.State.Plots, 1, Runner.Defs.Count) : 1;
                Rect box = StationBox(0);
                for (int i = 1; i < bought; i++)
                {
                    Rect next = StationBox(i);
                    box = Rect.MinMaxRect(Mathf.Min(box.xMin, next.xMin), Mathf.Min(box.yMin, next.yMin), Mathf.Max(box.xMax, next.xMax), Mathf.Max(box.yMax, next.yMax));
                }
                return box;
            }
        }

        public Vector2 OpeningSpot => OpeningSpotAt(_zoom);

        Vector2 OpeningSpotAt(float zoom)
        {
            float centred = BoughtStationsBox.center.y + ScreenH * (CentredAt - (1f - (float)GardenDressing.OpeningShare)) / zoom;
            int segments = Runner != null && Runner.State != null ? Expansion.Segments(Runner.State) : 0;
            float strip = ScreenH * CentredAt - (centred - LawnEdgeY(segments, GardenSide.Down) - LockedBandOverreach) * zoom - TabBarTop();
            return new Vector2(StationSpot(0).x, centred + Mathf.Max(0f, strip - (float)GardenDressing.LockedBandMost) / zoom);
        }

        public Vector2 OpeningView => ClampView(new Vector2(ScreenW / 2f, ScreenH * CentredAt) - OpeningSpotAt(ZoomDefault) * ZoomDefault, ZoomDefault);

        public bool CutInOpeningView(Rect world)
        {
            Vector2 view = OpeningView;
            var seen = Rect.MinMaxRect(world.xMin * ZoomDefault + view.x, world.yMin * ZoomDefault + view.y, world.xMax * ZoomDefault + view.x, world.yMax * ZoomDefault + view.y);
            bool onScreen = seen.xMax > 0f && seen.xMin < ScreenW && seen.yMax > 0f && seen.yMin < ScreenH;
            bool whole = seen.xMin >= ReadMargin && seen.xMax <= ScreenW - ReadMargin && seen.yMin >= ReadMargin && seen.yMax <= ScreenH - ReadMargin;
            return onScreen && !whole;
        }

        void ShowRimLanterns()
        {
            foreach (RimPiece piece in _rim)
            {
                if (piece.Pool == null) continue;
                float x = float.IsNaN(piece.Target) ? piece.X : piece.Target;
                bool shown = !CutInOpeningView(new Rect(x - piece.Width / 2f, piece.Y, piece.Width, piece.Height));
                if (piece.Art.gameObject.activeSelf == shown) continue;
                piece.Art.gameObject.SetActive(shown);
                piece.Pool.gameObject.SetActive(shown);
                if (piece.Shade != null) piece.Shade.gameObject.SetActive(shown);
            }
        }

        static Vector2 DressingAt(DressingSpot spot) => Heart + new Vector2((float)spot.X, (float)spot.Y);

        bool NearStoneLantern(float x, float y)
        {
            double?[] placed = _dressingPlaced;
            for (int n = 0; n < GardenDressing.Clusters.Length; n++)
                foreach (DressingSpot spot in GardenDressing.Clusters[n].Pieces)
                {
                    if (Vector2.Distance(DressingAt(spot), new Vector2(x, y)) < ClusterKeepOff) return true;
                    if (n < placed.Length && placed[n] != null && Vector2.Distance(DressingAt(spot) + new Vector2((float)placed[n].Value, 0f), new Vector2(x, y)) < ClusterKeepOff) return true;
                }
            return false;
        }

        static float PieceHeight(DressingKind piece) => piece == DressingKind.StoneLantern ? StoneLanternHeight : piece == DressingKind.Planter ? ClusterPlanterHeight : ClusterMushroomsHeight;

        static Sprite PieceSprite(GameCatalog catalog, DressingKind piece)
        {
            Sprite mushrooms = catalog.Decor != null && catalog.Decor.Length > 4 ? catalog.Decor[4] : null;
            return piece == DressingKind.StoneLantern ? catalog.StoneLantern : piece == DressingKind.Planter ? catalog.Planter : mushrooms;
        }

        void MeasureClusters(GameCatalog catalog)
        {
            _clusterHomes = new DressingBox[GardenDressing.Clusters.Length];
            for (int n = 0; n < _clusterHomes.Length; n++)
            {
                bool any = false;
                var box = new DressingBox();
                foreach (DressingSpot spot in GardenDressing.Clusters[n].Pieces)
                {
                    Sprite sprite = catalog != null ? PieceSprite(catalog, spot.Piece) : null;
                    float height = PieceHeight(spot.Piece), width = sprite != null ? height * sprite.rect.width / sprite.rect.height : height;
                    var piece = new DressingBox(spot.X - width / 2d, spot.Y, spot.X + width / 2d, spot.Y + height);
                    box = any ? new DressingBox(System.Math.Min(box.XMin, piece.XMin), System.Math.Min(box.YMin, piece.YMin), System.Math.Max(box.XMax, piece.XMax), System.Math.Max(box.YMax, piece.YMax)) : piece;
                    any = true;
                }
                _clusterHomes[n] = box;
            }
            _dressingPlaced = PlaceClusters();
        }

        static DressingBox FromHeart(Rect r) => new DressingBox(r.xMin - Heart.x, r.yMin - Heart.y, r.xMax - Heart.x, r.yMax - Heart.y);

        public Rect StationFootprint(int i)
        {
            float size = StationSize(i);
            Rect local = StationActorView.Footprint(PadScale / size);
            Vector2 spot = StationSpot(i);
            Rect body = Rect.MinMaxRect(spot.x + local.xMin * size, spot.y + local.yMin * size, spot.x + local.xMax * size, spot.y + local.yMax * size);
            Rect plate = PlateBox(i);
            Vector2 tier = spot + new Vector2(TierChipX * size, TierChipY * size + TierChipLift);
            float tierHalfW = TierChipWidth * WorldScale / 2f, tierHalfH = TierChipHeight * WorldScale / 2f;
            float xMin = Mathf.Min(body.xMin, plate.xMin, tier.x - tierHalfW), xMax = Mathf.Max(body.xMax, plate.xMax, tier.x + tierHalfW);
            float yMin = Mathf.Min(body.yMin, plate.yMin, tier.y - tierHalfH), yMax = Mathf.Max(body.yMax, plate.yMax, tier.y + tierHalfH);
            if (i < _actors.Count && _actors[i].Plate != null)
            {
                RectTransform drawn = _actors[i].Plate;
                Vector2 at = spot + drawn.anchoredPosition * size, half = Vector2.Scale(drawn.sizeDelta, drawn.localScale) * size / 2f;
                xMin = Mathf.Min(xMin, at.x - half.x); xMax = Mathf.Max(xMax, at.x + half.x);
                yMin = Mathf.Min(yMin, at.y - half.y); yMax = Mathf.Max(yMax, at.y + half.y);
            }
            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        List<DressingBox> ClusterBlockers()
        {
            var blockers = new List<DressingBox>();
            if (Runner == null || Runner.State == null) return blockers;
            GameState s = Runner.State;
            int stations = Mathf.Min(GardenStands.Shown(Runner.Defs, s), _actors.Count > 0 ? _actors.Count : Runner.Defs.Count);
            for (int i = 0; i < stations; i++) blockers.Add(FromHeart(StationFootprint(i)));
            for (int k = 0; k < s.RestSpots && k < RestSpots.Max; k++)
            {
                Vector2 seat = RestSpot(k);
                blockers.Add(FromHeart(Rect.MinMaxRect(seat.x - SeatHalfWidth, seat.y - SeatBelow, seat.x + SeatHalfWidth, seat.y + SeatAbove)));
            }
            return blockers;
        }

        List<DressingBox> DecorationsStanding()
        {
            var standing = new List<DressingBox>();
            if (Runner == null || Runner.State == null) return standing;
            GameState s = Runner.State;
            bool empties = Decor.ShowEmptySpots(s);
            for (int i = 0; i < Decor.Spots && i < s.DecorSpots.Length; i++)
            {
                if (s.DecorSpots[i] == null && !empties) continue;
                Vector2 at = DecorSpotAt(i);
                Vector2 item = DecorItemSize(s.DecorSpots[i]);
                float half = Mathf.Max(DecorSpotHalfWidth, item.x / 2f);
                standing.Add(FromHeart(new Rect(at.x - half, at.y, half * 2f, Mathf.Max(DecorSpotHeight, item.y))));
            }
            return standing;
        }

        Vector2 DecorItemSize(string kind)
        {
            if (kind == null) return Vector2.zero;
            int k = Decor.IndexOf(kind);
            float height = k >= 0 && k < DecorHeights.Length ? DecorHeights[k] : 100f;
            Sprite sprite = Runner != null && Runner.Catalog != null ? Runner.Catalog.DecorArt(kind) : null;
            return new Vector2(sprite != null ? height * sprite.rect.width / sprite.rect.height : height, height);
        }

        double?[] PlaceClusters() => GardenDressing.Place(OpenSegments, _clusterHomes, ClusterBlockers(), DecorationsStanding(), ClusterMargin);

        public float? ClusterShift(int n)
        {
            if (n < 0 || n >= _clusters.Count || !_clusters[n].Shown) return null;
            return _clusters[n].Shift;
        }

        void BuildStoneLanterns(GameCatalog catalog)
        {
            _clusters.Clear();
            _stoneLanterns = UiKit.Rect("Stone Lanterns", _street).Stretch(0, 0, 1, 1);
            if (catalog.StoneLantern == null) return;
            Color soft = Palette.Mix(Color.white, Palette.Night, 0.12f);
            for (int n = 0; n < GardenDressing.Clusters.Length; n++)
            {
                LanternCluster cluster = GardenDressing.Clusters[n];
                RectTransform group = UiKit.Rect("Cluster " + n, _stoneLanterns).Stretch(0, 0, 1, 1);
                var pieces = new List<DressingSpot>(cluster.Pieces);
                pieces.Sort((a, b) => b.Y.CompareTo(a.Y));
                foreach (DressingSpot spot in pieces)
                {
                    if (spot.Piece != DressingKind.StoneLantern) continue;
                    Vector2 at = DressingAt(spot);
                    Image pool = UiKit.Rect("LanternPool", group).Place(0f, 0f, at.x, at.y, ClusterPoolWidth, ClusterPoolWidth * 0.45f)
                        .AddImage(catalog.Glow, Palette.Alpha(_lanternGlowColor, SceneOverlays.LanternPoolAlpha));
                    pool.raycastTarget = false;
                    var lamp = new Lamp { Pool = pool };
                    lamp.PaintPool();
                    _lamps.Add(lamp);
                }
                foreach (DressingSpot spot in pieces)
                {
                    Vector2 at = DressingAt(spot);
                    Sprite sprite = PieceSprite(catalog, spot.Piece);
                    if (sprite == null) continue;
                    float height = PieceHeight(spot.Piece);
                    float shade = Mathf.Clamp(height * 0.55f, 50f, 260f);
                    UiKit.Rect("Shade", group).Place(0f, 0f, at.x + 6f, at.y + 4f, shade, shade * 0.34f)
                        .AddImage(catalog.Glow, Palette.Alpha(Palette.Ink, 0.3f)).raycastTarget = false;
                    Image art = AddDecor(group, sprite, at.x, at.y, height, spot.Piece == DressingKind.Mushrooms ? soft : Color.white);
                    art.raycastTarget = false;
                    art.rectTransform.pivot = new Vector2(0.5f, 0f);
                    art.rectTransform.anchoredPosition = at;
                    art.name = spot.Piece == DressingKind.StoneLantern ? "StoneLantern" : "StoneLantern " + spot.Piece;
                }
                _clusters.Add(new ClusterView { Def = cluster, Group = group, Fade = group.gameObject.AddComponent<CanvasGroup>(), Shown = group.gameObject.activeSelf });
            }
            double?[] placed = PlaceClusters();
            for (int n = 0; n < _clusters.Count; n++) SetCluster(_clusters[n], placed[n] != null, placed[n] != null ? (float)placed[n].Value : 0f);
            _clusterLayout = ClusterLayout(OpenSegments);
        }

        int ClusterLayout(int segments)
        {
            if (Runner == null || Runner.State == null) return 0;
            GameState s = Runner.State;
            unchecked
            {
                int hash = segments * 31 + s.RestSpots;
                int stations = GardenStands.Shown(Runner.Defs, s);
                hash = hash * 31 + stations;
                for (int i = 0; i < stations && i < Runner.Defs.Count; i++) hash = hash * 31 + StationSpot(i).GetHashCode();
                bool empties = Decor.ShowEmptySpots(s);
                for (int i = 0; i < Decor.Spots && i < s.DecorSpots.Length; i++)
                {
                    bool drawn = s.DecorSpots[i] != null || empties;
                    hash = hash * 31 + (drawn ? DecorSpotAt(i).GetHashCode() ^ (s.DecorSpots[i] ?? "").GetHashCode() : 7);
                }
                for (int k = 0; k < s.RestSpots && k < RestSpots.Max; k++) hash = hash * 31 + RestSpot(k).GetHashCode();
                return hash;
            }
        }

        void ShowStoneLanterns(int segments)
        {
            if (_clusters.Count == 0) return;
            int layout = ClusterLayout(segments);
            if (layout == _clusterLayout) return;
            _clusterLayout = layout;
            double?[] placed = PlaceClusters();
            for (int n = 0; n < _clusters.Count; n++)
            {
                ClusterView view = _clusters[n];
                bool shown = placed[n] != null;
                float shift = shown ? (float)placed[n].Value : view.Shift;
                if (shown == view.Shown && Mathf.Approximately(shift, view.Shift)) continue;
                MoveCluster(view, shown, shift);
            }
        }

        void SetCluster(ClusterView view, bool shown, float shift)
        {
            view.Run++;
            view.Shown = shown;
            view.Shift = shift;
            view.Group.anchoredPosition = new Vector2(shift, 0f);
            view.Fade.alpha = 1f;
            if (view.Group.gameObject.activeSelf != shown) view.Group.gameObject.SetActive(shown);
        }

        void MoveCluster(ClusterView view, bool shown, float shift)
        {
            bool visible = view.Group.gameObject.activeSelf;
            if (Motion.Reduced) { SetCluster(view, shown, shift); return; }
            int run = ++view.Run;
            view.Shown = shown;
            view.Shift = shift;
            if (!visible)
            {
                ArriveCluster(view, run);
                return;
            }
            float from = view.Fade.alpha;
            Tweens.Add(ClusterFade, t => { if (view.Run == run) view.Fade.alpha = from * (1f - t); }, Ease.OutCubic, 0f, () =>
            {
                if (view.Run != run) return;
                if (!view.Shown) { view.Group.gameObject.SetActive(false); view.Fade.alpha = 1f; return; }
                ArriveCluster(view, run);
            });
        }

        void ArriveCluster(ClusterView view, int run)
        {
            if (!view.Shown) return;
            view.Group.anchoredPosition = new Vector2(view.Shift, 0f);
            view.Fade.alpha = 0f;
            view.Group.gameObject.SetActive(true);
            Tweens.Add(ClusterFade, t => { if (view.Run == run) view.Fade.alpha = t; }, Ease.OutCubic, 0f, () => { if (view.Run == run) view.Fade.alpha = 1f; });
        }

        void RaiseStoneLanterns()
        {
            if (_stoneLanterns != null) _stoneLanterns.SetAsLastSibling();
        }
    }
}
