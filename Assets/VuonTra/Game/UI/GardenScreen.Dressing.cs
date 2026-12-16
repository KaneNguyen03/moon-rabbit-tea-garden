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

        RectTransform _stoneLanterns;
        readonly List<KeyValuePair<LanternCluster, GameObject>> _clusters = new List<KeyValuePair<LanternCluster, GameObject>>();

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

        Vector2 OpeningSpotAt(float zoom) =>
            new Vector2(StationSpot(0).x, BoughtStationsBox.center.y + ScreenH * (CentredAt - (1f - (float)GardenDressing.OpeningShare)) / zoom);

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
            foreach (LanternCluster cluster in GardenDressing.Clusters)
                foreach (DressingSpot spot in cluster.Pieces)
                    if (Vector2.Distance(DressingAt(spot), new Vector2(x, y)) < ClusterKeepOff) return true;
            return false;
        }

        void BuildStoneLanterns(GameCatalog catalog)
        {
            _clusters.Clear();
            _stoneLanterns = UiKit.Rect("Stone Lanterns", _street).Stretch(0, 0, 1, 1);
            if (catalog.StoneLantern == null) return;
            Sprite mushrooms = catalog.Decor != null && catalog.Decor.Length > 4 ? catalog.Decor[4] : null;
            Color soft = Palette.Mix(Color.white, Palette.Night, 0.12f);
            for (int n = 0; n < GardenDressing.Clusters.Length; n++)
            {
                LanternCluster cluster = GardenDressing.Clusters[n];
                RectTransform group = UiKit.Rect("Cluster " + n, _stoneLanterns).Stretch(0, 0, 1, 1);
                var pieces = new List<DressingSpot>(cluster.Pieces);
                pieces.Sort((a, b) => b.Y.CompareTo(a.Y));
                foreach (DressingSpot spot in pieces)
                {
                    if (spot.Piece != DressingPiece.StoneLantern) continue;
                    Vector2 at = DressingAt(spot);
                    Image pool = UiKit.Rect("LanternPool", group).Place(0f, 0f, at.x, at.y, ClusterPoolWidth, ClusterPoolWidth * 0.45f)
                        .AddImage(catalog.Glow, Palette.Alpha(_lanternGlowColor, SceneOverlays.LanternPoolAlpha));
                    pool.raycastTarget = false;
                    _lanternPools.Add(pool);
                }
                foreach (DressingSpot spot in pieces)
                {
                    Vector2 at = DressingAt(spot);
                    Sprite sprite = spot.Piece == DressingPiece.StoneLantern ? catalog.StoneLantern : spot.Piece == DressingPiece.Planter ? catalog.Planter : mushrooms;
                    if (sprite == null) continue;
                    float height = spot.Piece == DressingPiece.StoneLantern ? StoneLanternHeight : spot.Piece == DressingPiece.Planter ? ClusterPlanterHeight : ClusterMushroomsHeight;
                    float shade = Mathf.Clamp(height * 0.55f, 50f, 260f);
                    UiKit.Rect("Shade", group).Place(0f, 0f, at.x + 6f, at.y + 4f, shade, shade * 0.34f)
                        .AddImage(catalog.Glow, Palette.Alpha(Palette.Ink, 0.3f)).raycastTarget = false;
                    Image art = AddDecor(group, sprite, at.x, at.y, height, spot.Piece == DressingPiece.Mushrooms ? soft : Color.white);
                    art.raycastTarget = false;
                    art.rectTransform.pivot = new Vector2(0.5f, 0f);
                    art.rectTransform.anchoredPosition = at;
                    art.name = spot.Piece == DressingPiece.StoneLantern ? "StoneLantern" : "StoneLantern " + spot.Piece;
                }
                _clusters.Add(new KeyValuePair<LanternCluster, GameObject>(cluster, group.gameObject));
            }
            ShowStoneLanterns(OpenSegments);
        }

        void ShowStoneLanterns(int segments)
        {
            foreach (KeyValuePair<LanternCluster, GameObject> cluster in _clusters)
            {
                bool shown = cluster.Key.Segment <= segments;
                if (cluster.Value.activeSelf != shown) cluster.Value.SetActive(shown);
            }
        }

        void RaiseStoneLanterns()
        {
            if (_stoneLanterns != null) _stoneLanterns.SetAsLastSibling();
        }
    }
}
