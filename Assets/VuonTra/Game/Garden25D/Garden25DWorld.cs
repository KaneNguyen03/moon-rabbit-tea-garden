using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using VuonTra.Core;
using VuonTra.Game.UI;

namespace VuonTra.Game
{
    public sealed class Garden25DWorld : MonoBehaviour
    {
        public const int RendererIndex = 1;
        public const string SettingsPath = "Garden25D/GardenCameraSettings";
        public const string LawnPath = "Garden25D/IslandLawn";
        public const string EarthPath = "Garden25D/IslandEarth";
        public const string StandsPath = "Garden25D/GardenStands";
        public static readonly Vector3 DepthAxis = new Vector3(0f, 0f, 1f);

        readonly Tweens _tweens = new Tweens();
        GardenCameraSettings _settings;
        Material[] _paints;
        Material _lockedPaint, _bandPaint;

        public GardenCameraRig Rig { get; private set; }
        public GardenGround Ground { get; private set; }
        public GardenApron LockedLand { get; private set; }
        public Material LockedPaint => _lockedPaint;
        public Material BandPaint => _bandPaint;
        public GardenPanZoom PanZoom { get; private set; }
        public GardenMapCamera Map { get; private set; }
        public GardenStandRow Stands { get; private set; }
        public GardenFixtures Fixtures { get; private set; }
        public int Segments { get; private set; }
        public GroundRect Island => GardenFraming.Island(Segments, Rig.Spec);
        public GroundRect Shore => IslandShape.Shore(Island, _settings.Slab().Radius);
        public int PendingMotion => _tweens.Count;

        public static Garden25DWorld Load(int segments) =>
            Create(segments, Resources.Load<GardenCameraSettings>(SettingsPath), Resources.Load<Material>(LawnPath), Resources.Load<Material>(EarthPath));

        public static Garden25DWorld Create(int segments, GardenCameraSettings settings, Material lawn, Material earth)
        {
            var world = new GameObject("Garden 2.5D").AddComponent<Garden25DWorld>();
            world._settings = settings;
            world._paints = Paints(settings, lawn, earth);
            world.Segments = segments;
            CameraSpec spec = settings.Spec();

            var eye = new GameObject("Garden Camera", typeof(Camera), typeof(PhysicsRaycaster));
            eye.transform.SetParent(world.transform, false);
            Camera view = eye.GetComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Palette.Night;
            view.nearClipPlane = 1f;
            view.farClipPlane = 200f;
            view.transparencySortMode = TransparencySortMode.CustomAxis;
            view.transparencySortAxis = DepthAxis;
            view.GetUniversalAdditionalCameraData().SetRenderer(RendererIndex);
            world.Rig = eye.AddComponent<GardenCameraRig>();
            world.Rig.Attach(view, spec);

            var land = new GameObject("Island", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            land.transform.SetParent(world.transform, false);
            world.Ground = land.AddComponent<GardenGround>();
            world.PanZoom = land.AddComponent<GardenPanZoom>();
            world.PanZoom.Attach(world.Rig, world._tweens, world.Island);
            world.PanZoom.SetIsland(world.Island, world.Shore.MinZ);
            world.PanZoom.Tapped += world.Touch;
            var locked = new GameObject("Locked Land", typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));
            locked.transform.SetParent(world.transform, false);
            locked.AddComponent<GardenTouch>().Attach(world.PanZoom);
            world.LockedLand = locked.AddComponent<GardenApron>();
            if (earth != null)
            {
                world._lockedPaint = new Material(earth) { name = "Locked Land", color = settings.LockedGrass };
                world._bandPaint = new Material(earth) { name = "Locked Land Band", color = settings.LockedBand };
            }
            world.BuildGround();

            var mapEye = new GameObject("Map Camera", typeof(Camera));
            mapEye.transform.SetParent(world.transform, false);
            world.Map = mapEye.AddComponent<GardenMapCamera>();
            world.Map.Attach(mapEye.GetComponent<Camera>());
            mapEye.GetComponent<Camera>().GetUniversalAdditionalCameraData().SetRenderer(RendererIndex);

            world.Rig.Frame(GardenFraming.Settle(new GroundPoint(0d, 0d), world.PanZoom.Area(spec.DefaultDistance)), spec.DefaultDistance);
            return world;
        }

        public void Grow(int segments)
        {
            if (segments == Segments) return;
            Segments = segments;
            BuildGround();
            PanZoom.SetIsland(Island, Shore.MinZ);
        }

        public void Tick(float seconds) => _tweens.Update(seconds);

        public GardenStandRow Raise(GameCatalog catalog) => Raise(catalog, Resources.Load<GardenStandSettings>(StandsPath));

        public GardenStandRow Raise(GameCatalog catalog, GardenStandSettings settings)
        {
            if (Stands != null)
            {
                Rig.TierChanged -= Stands.ShowTier;
                Destroy(Stands.gameObject);
            }
            var row = new GameObject("Stands");
            row.transform.SetParent(transform, false);
            Stands = row.AddComponent<GardenStandRow>();
            Stands.Build(catalog, settings, PanZoom, Rig.Spec, Rig.View.transform.eulerAngles.y);
            var fixtures = new GameObject("Fixtures");
            fixtures.transform.SetParent(row.transform, false);
            Fixtures = fixtures.AddComponent<GardenFixtures>();
            Fixtures.Build(catalog, settings, PanZoom, Rig.Spec, Rig.View.transform.eulerAngles.y);
            Fixtures.Ring(Shore, LockedLand.Top);
            Stands.Watch(Rig.View);
            Rig.TierChanged += Stands.ShowTier;
            Stands.ShowTier(Rig.Tier);
            _washNight = -1f;
            return Stands;
        }

        public void Touch(PointerEventData eventData)
        {
            GardenStand stand = eventData.pointerPress != null ? eventData.pointerPress.GetComponent<GardenStand>() : null;
            if (stand != null && Fixtures != null && GardenFixtures.IsFixture(stand.Index)) Fixtures.Tap(stand.Index);
            else if (stand != null && Stands != null) Stands.Tap(stand.Index);
            else Ground.Tap(eventData);
        }

        public Material Paint(SlabPart part) => _paints[(int)part];

        void BuildGround()
        {
            Ground.Build(Segments, Rig.Spec, _settings.Slab(), _paints);
            LockedLand.Build(Island, _settings.Slab(), new ApronBand(_settings.LockedBandMetres, _settings.LockedBackMetres), _settings.LockedReach, _bandPaint, _lockedPaint, Paint(SlabPart.Underside));
            if (Fixtures != null) Fixtures.Ring(Shore, LockedLand.Top);
        }

        public static readonly int GroundId = Shader.PropertyToID("_Ground"), StrengthId = Shader.PropertyToID("_TileStrength"), WashId = Shader.PropertyToID("_Wash");

        public static bool Painted(SlabPart part) => part != SlabPart.Underside;

        static Material[] Paints(GardenCameraSettings settings, Material lawn, Material earth)
        {
            var paints = new Material[SlabMesh.PartCount];
            bool ground = lawn != null && lawn.HasProperty(StrengthId);
            for (int part = 0; part < paints.Length; part++)
            {
                var slab = (SlabPart)part;
                if (slab == SlabPart.Lawn)
                {
                    paints[part] = lawn == null ? null : new Material(lawn) { name = "Island Lawn" };
                    if (ground)
                    {
                        paints[part].SetColor(GroundId, settings.LawnGround);
                        paints[part].SetFloat(StrengthId, SceneOverlays.GrassTileStrength);
                        if (settings.Grass != null) paints[part].mainTexture = settings.Grass;
                    }
                }
                else if (ground && settings.Cliff != null && Painted(slab))
                {
                    var cliff = new Material(lawn) { name = "Island " + slab, mainTexture = settings.Cliff };
                    cliff.SetFloat(StrengthId, 1f);
                    cliff.color = slab == SlabPart.EarthShade ? settings.CliffShade : Color.white;
                    float wide = settings.CliffMetres * settings.Cliff.width / settings.Cliff.height;
                    cliff.mainTextureScale = new Vector2(settings.GrassTileMetres / wide, settings.GrassTileMetres / settings.CliffMetres);
                    cliff.mainTextureOffset = new Vector2(0f, 1f);
                    paints[part] = cliff;
                }
                else if (earth != null) paints[part] = new Material(earth) { name = "Island " + slab, color = settings.Tint(slab) };
            }
            return paints;
        }

        Color _washDay = Color.clear, _washRain = Color.clear;
        float _washNight = -1f;

        public void Wash(Color day, Color rain, float night)
        {
            if (day == _washDay && rain == _washRain && Mathf.Approximately(night, _washNight)) return;
            _washDay = day;
            _washRain = rain;
            _washNight = night;
            Color both = SceneOverlays.Combined(day, rain);
            for (int part = 0; part < _paints.Length; part++)
            {
                Material paint = _paints[part];
                if (paint == null) continue;
                if (paint.HasProperty(WashId)) paint.SetColor(WashId, both);
                else paint.color = SceneOverlays.Washed(SceneOverlays.Washed(_settings.Tint((SlabPart)part), day), rain);
            }
            if (_lockedPaint != null) _lockedPaint.color = SceneOverlays.Washed(SceneOverlays.Washed(_settings.LockedGrass, day), rain);
            if (_bandPaint != null) _bandPaint.color = SceneOverlays.Washed(SceneOverlays.Washed(_settings.LockedBand, day), rain);
            if (Stands == null) return;
            Stands.Wash(day, rain);
            Stands.Light(night);
        }

        void OnDestroy()
        {
            for (int part = 0; part < _paints.Length; part++)
                if (_paints[part] != null) Destroy(_paints[part]);
            if (_lockedPaint != null) Destroy(_lockedPaint);
            if (_bandPaint != null) Destroy(_bandPaint);
        }
    }
}
