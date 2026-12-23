using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VuonTra.Game.UI
{
    public sealed class FeelLayer
    {
        const int MaxParticles = 90;
        public const float GainHeight = 64f, GainWidth = 360f, GainRise = 150f, GainSink = 60f, BannerGap = 24f, BannerWidth = 960f, BannerHeight = 230f, BannerTitleHeight = 80f, BannerCompactHeight = 180f, BannerCompactTitle = 58f, BannerTop = 16f, BannerFoot = 20f, BannerCompactEdge = 10f, BannerLeastFit = (float)UiKit.TextFloor / UiKit.TextBody, GainWideWidth = 900f, GainEdge = 16f, GainRim = 2f, GainRimAlpha = 0.85f, GainLife = 0.75f;

        struct Particle
        {
            public RectTransform Rect;
            public Graphic Graphic;
            public Vector2 Velocity;
            public float Age, Life, Spin, Gravity, StartScale;
        }

        readonly RectTransform _root;
        readonly GameCatalog _catalog;
        readonly Tweens _tweens;
        readonly List<Particle> _particles = new List<Particle>();
        readonly Image _flash;
        readonly RectTransform _banner;
        readonly Text _bannerTitle, _bannerSub;
        int _bannerToken;
        float _bannerGrow, _bannerFit = 1f;
        bool _bannerCompact;
        public bool BannerCompact => _bannerCompact;

        public int ParticleCount => _particles.Count;
        public int Flying { get; private set; }
        public const float FlyTime = 0.55f;
        public bool BannerVisible => _banner.gameObject.activeSelf;
        public System.Func<Vector2> BannerBand { get; set; }
        public float BannerFit => _bannerFit;

        public FeelLayer(RectTransform canvas, GameCatalog catalog, Tweens tweens)
        {
            _catalog = catalog;
            _tweens = tweens;
            _root = UiKit.Rect("Feel", canvas).Stretch(0, 0, 1, 1);

            _flash = UiKit.Rect("Flash", _root).Stretch(0, 0, 1, 1).AddImage(null, Palette.Alpha(Palette.Carrot, 0f));
            _flash.gameObject.SetActive(false);

            _banner = UiKit.Rect("Banner", _root).Place(0.5f, 0f, 0, BannerGap, BannerWidth, BannerHeight);
            _banner.pivot = new Vector2(0.5f, 0f);
            _banner.AddShadow();
            UiKit.Rect("Lip", _banner).Stretch(0, 0, 1, 1).AddImage(catalog.Panel, Palette.CardLip, true);
            UiKit.Rect("Card", _banner).Stretch(0, 0, 1, 1, 0, 10, 0, 0).AddImage(catalog.Panel, Palette.Paper, true);
            _bannerTitle = UiKit.Rect("Title", _banner).AddText("", UiKit.TextMoment, Palette.CarrotInk, TextAnchor.MiddleCenter, FontStyle.Bold);
            _bannerSub = UiKit.Rect("Sub", _banner).AddText("", UiKit.TextBody, Palette.Ink, TextAnchor.MiddleCenter);
            LayBanner(false);
            _banner.gameObject.SetActive(false);
        }

        public void BringToFront() => _root.SetAsLastSibling();

        public Vector2 PointOf(RectTransform target, Vector2 offset = default)
        {
            Vector3 local = _root.InverseTransformPoint(target.TransformPoint(offset));
            return new Vector2(local.x, local.y);
        }

        public void Flash(Color color, float seconds = 0.1f)
        {
            _flash.gameObject.SetActive(true);
            _tweens.Add(Motion.Time(seconds), t => _flash.color = Palette.Alpha(color, 0.85f * (1f - t)), Ease.OutCubic,
                done: () => _flash.gameObject.SetActive(false));
        }

        public void FloatText(Vector2 at, string text, Color color, int size = 40) => Gain(at, text, color, size, GainRise, -90f);

        public void FloatBelow(Vector2 at, string text, Color color, int size = 40) => Gain(at, text, color, size, -GainSink, 0f);

        void Gain(Vector2 at, string text, Color color, int size, float rise, float gravity)
        {
            if (_particles.Count >= MaxParticles) return;
            var rt = Spawn("Gain").Place(0.5f, 0.5f, at.x, at.y, GainWidth, GainHeight);
            Text label = rt.AddText(text, size, color, TextAnchor.MiddleCenter, FontStyle.Bold);
            if (label.preferredWidth > GainWidth)
            {
                float room = _root.rect.width > 0f ? _root.rect.width - 2f * GainEdge : GainWideWidth;
                float wide = Mathf.Min(GainWideWidth, room, label.preferredWidth + 8f);
                rt.sizeDelta = new Vector2(wide, GainHeight);
                rt.sizeDelta = new Vector2(wide, Mathf.Max(GainHeight, label.preferredHeight + 4f));
                if (_root.rect.width > 0f)
                {
                    float half = (_root.rect.width - wide) / 2f - GainEdge;
                    rt.anchoredPosition = new Vector2(Mathf.Clamp(at.x, -half, half), at.y);
                }
            }
            label.AddShadow(0.7f);
            Outline rim = label.gameObject.AddComponent<Outline>();
            rim.effectColor = Palette.Alpha(Palette.Ink, GainRimAlpha);
            rim.effectDistance = new Vector2(GainRim, -GainRim);
            _particles.Add(new Particle
            {
                Rect = rt, Graphic = label, Velocity = new Vector2(0, rise),
                Life = GainLife, Gravity = gravity, StartScale = 1f
            });
        }

        RectTransform Spawn(string name)
        {
            RectTransform rt = UiKit.Rect(name, _root);
            _banner.SetAsLastSibling();
            return rt;
        }

        void RestBanner()
        {
            Vector2 band = BannerBand != null ? BannerBand() : new Vector2(BannerGap, BannerGap + BannerHeight);
            float tall = band.y - band.x;
            bool compact = tall < BannerHeight * BannerLeastFit;
            if (compact != _bannerCompact) LayBanner(compact);
            _bannerFit = compact ? Mathf.Clamp01(tall / BannerCompactHeight) : Mathf.Clamp(tall / BannerHeight, BannerLeastFit, 1f);
            _banner.anchoredPosition = new Vector2(0f, Mathf.Max(0f, band.x));
            _banner.localScale = Vector3.one * (_bannerGrow * _bannerFit);
        }

        void LayBanner(bool compact)
        {
            _bannerCompact = compact;
            float height = compact ? BannerCompactHeight : BannerHeight, title = compact ? BannerCompactTitle : BannerTitleHeight;
            _banner.sizeDelta = new Vector2(BannerWidth, height);
            float top = compact ? BannerCompactEdge : BannerTop, foot = compact ? BannerCompactEdge + 4f : BannerFoot;
            _bannerTitle.rectTransform.Stretch(0, 1, 1, 1, 30, -(top + title), 30, top);
            _bannerTitle.fontSize = UiKit.Scaled(compact ? UiKit.TextTitle : UiKit.TextMoment);
            _bannerTitle.FitOneLine(new Vector2(BannerWidth - 60f, title), UiKit.TextTitle);
            _bannerSub.rectTransform.Stretch(0, 0, 1, 1, 30, foot, 30, top + title);
            _bannerSub.fontSize = UiKit.Scaled(compact ? UiKit.TextFloor : UiKit.TextBody);
        }

        void GrowBanner(float grow)
        {
            _bannerGrow = grow;
            _banner.localScale = Vector3.one * (_bannerGrow * _bannerFit);
        }

        public void Fly(Vector2 from, Vector2 to, Sprite sprite, Color color, int count, float size, System.Action onArrive = null)
        {
            if (Motion.Reduced)
            {
                onArrive?.Invoke();
                return;
            }
            count = Mathf.Clamp(count, 1, 12);
            for (int i = 0; i < count; i++)
            {
                RectTransform rt = Spawn("Fly").Place(0.5f, 0.5f, from.x, from.y, size, size);
                Image img = rt.AddImage(sprite, color);
                img.preserveAspect = true;
                Vector2 start = from + new Vector2(Random.Range(-30f, 30f), Random.Range(-14f, 14f));
                Vector2 mid = (start + to) * 0.5f + new Vector2(Random.Range(-60f, 60f), 150f + Random.Range(0f, 90f));
                bool last = i == count - 1;
                Flying++;
                _tweens.Add(Motion.Time(FlyTime), t =>
                {
                    if (rt == null) return;
                    float u = 1f - t;
                    rt.anchoredPosition = u * u * start + 2f * u * t * mid + t * t * to;
                    rt.localScale = Vector3.one * (1f + 0.35f * Mathf.Sin(t * Mathf.PI));
                }, Ease.InOutCubic, Motion.Time(i * 0.05f), () =>
                {
                    if (rt != null) Destroy(rt.gameObject);
                    Flying--;
                    if (last) onArrive?.Invoke();
                });
            }
        }

        public void Burst(Vector2 at, Sprite sprite, Color[] colors, int count, float speed = 520f, float size = 34f)
        {
            if (Motion.Reduced) return;
            for (int i = 0; i < count && _particles.Count < MaxParticles; i++)
            {
                float angle = Mathf.Lerp(25f, 155f, (i + Random.value * 0.8f) / count) * Mathf.Deg2Rad;
                float push = speed * Random.Range(0.55f, 1f);
                var rt = Spawn("Bit").Place(0.5f, 0.5f, at.x, at.y, size, size);
                Image img = rt.AddImage(sprite, colors[i % colors.Length]);
                img.preserveAspect = true;
                _particles.Add(new Particle
                {
                    Rect = rt, Graphic = img,
                    Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * push,
                    Life = Random.Range(0.55f, 0.95f), Spin = Random.Range(-320f, 320f),
                    Gravity = 1500f, StartScale = Random.Range(0.7f, 1.15f)
                });
            }
        }

        public void Moment(string title, string sub)
        {
            int token = ++_bannerToken;

            _flash.gameObject.SetActive(true);
            _tweens.Add(0.1f, t => _flash.color = Palette.Alpha(Palette.Carrot, 0.6f * (1f - t)), Ease.OutCubic,
                done: () => _flash.gameObject.SetActive(false));

            _bannerTitle.text = title;
            _bannerSub.text = UiKit.KeepPhrases(sub);
            LayBanner(_bannerCompact);
            _bannerGrow = 0f;
            RestBanner();
            _banner.SetAsLastSibling();
            _banner.gameObject.SetActive(true);
            _tweens.Add(0.35f, t => GrowBanner(t), Ease.OutBack, delay: 0.05f);
            _tweens.Add(0.2f, t =>
            {
                if (token == _bannerToken) GrowBanner(1f - t);
            }, Ease.OutCubic, delay: 1.5f, done: () =>
            {
                if (token == _bannerToken) _banner.gameObject.SetActive(false);
            });

            Vector2 centre = PointOf(_banner);
            Burst(centre + new Vector2(0, -40), _catalog.Round,
                new[] { Palette.Carrot, Palette.Blush, Palette.Moss, Palette.Lantern }, 40, 900f, 22f);
        }

        public void Update(float dt)
        {
            if (_banner.gameObject.activeSelf) RestBanner();
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                Particle p = _particles[i];
                p.Age += dt;
                if (p.Age >= p.Life || p.Rect == null)
                {
                    if (p.Rect != null) Destroy(p.Rect.gameObject);
                    _particles.RemoveAt(i);
                    continue;
                }

                p.Velocity.y -= p.Gravity * dt;
                p.Rect.anchoredPosition += p.Velocity * dt;
                p.Rect.localRotation = Quaternion.Euler(0, 0, p.Spin * p.Age);
                float life = p.Age / p.Life;
                float pop = p.Age < 0.12f ? Ease.OutBack(p.Age / 0.12f) : 1f;
                p.Rect.localScale = Vector3.one * (p.StartScale * pop);
                Color c = p.Graphic.color;
                c.a = 1f - life * life;
                p.Graphic.color = c;
                _particles[i] = p;
            }
        }

        static void Destroy(GameObject go)
        {
            if (Application.isPlaying) Object.Destroy(go);
            else Object.DestroyImmediate(go);
        }
    }
}
