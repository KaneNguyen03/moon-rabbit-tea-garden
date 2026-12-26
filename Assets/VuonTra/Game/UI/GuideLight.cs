using UnityEngine;
using UnityEngine.UI;

namespace VuonTra.Game.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class GuideLight : Graphic
    {
        public const float Share = 400f / 512f;

        Texture2D _picture;
        Rect _hole;
        Vector2 _corner;

        public override Texture mainTexture => _picture != null ? _picture : s_WhiteTexture;

        public Texture2D Picture
        {
            set
            {
                _picture = value;
                SetMaterialDirty();
            }
        }

        public Rect Hole => _hole;

        public void Shine(Rect hole, float corner)
        {
            Vector2 round = corner > 0f ? new Vector2(corner, corner) : hole.size / 2f;
            if (hole == _hole && round == _corner) return;
            _hole = hole;
            _corner = round;
            SetVerticesDirty();
        }

        public Vector2 Uv(Vector2 at) => new Vector2(
            Along(at.x, _hole.xMin + _corner.x, _hole.xMax - _corner.x, _corner.x),
            Along(at.y, _hole.yMin + _corner.y, _hole.yMax - _corner.y, _corner.y));

        static float Along(float at, float low, float high, float corner)
        {
            float past = at < low ? at - low : at > high ? at - high : 0f;
            return 0.5f + past * Share / (2f * corner);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (_corner.x <= 0f || _corner.y <= 0f) return;
            Rect screen = rectTransform.rect;
            float left = _hole.xMin + _corner.x, right = _hole.xMax - _corner.x, bottom = _hole.yMin + _corner.y, top = _hole.yMax - _corner.y;
            var across = new Vector4(Mathf.Min(screen.xMin, left), left, right, Mathf.Max(screen.xMax, right));
            var up = new Vector4(Mathf.Min(screen.yMin, bottom), bottom, top, Mathf.Max(screen.yMax, top));
            Color32 tint = color;
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 4; x++)
                {
                    var at = new Vector2(across[x], up[y]);
                    mesh.AddVert(at, tint, Uv(at));
                }
            for (int y = 0; y < 3; y++)
                for (int x = 0; x < 3; x++)
                {
                    int corner = y * 4 + x;
                    mesh.AddTriangle(corner, corner + 4, corner + 5);
                    mesh.AddTriangle(corner + 5, corner + 1, corner);
                }
        }
    }
}
