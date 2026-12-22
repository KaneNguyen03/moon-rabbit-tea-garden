using System;
using System.Collections.Generic;
using UnityEngine;
using VuonTra.Core;
using VuonTra.Game.UI;

namespace VuonTra.Game
{
    public sealed class GardenStandRow : MonoBehaviour
    {
        sealed class Station
        {
            public GardenStand Stand;
            public StationStand Look;
            public Sprite Prop, Pad;
            public Hex Tile;
            public bool Placed, Shown;
            public StandLook State = (StandLook)(-1);
            public long Worker = -1;
            public Transform Spot;
            public RabbitActor Rig;
            public readonly List<RabbitActor> Rigs = new List<RabbitActor>();
            public readonly List<RabbitActor> RigPrefabs = new List<RabbitActor>();
            public SpriteRenderer Still, StillShadow;
            public StandLoop Loop;
            public StandLabel Label;
            public bool NeedsRabbit, InClip;
            public int Level;
            public readonly List<GardenStand> Dressing = new List<GardenStand>();
        }

        readonly List<Station> _stations = new List<Station>();
        readonly List<GardenStand> _lamps = new List<GardenStand>();
        readonly List<MeshRenderer> _ribbons = new List<MeshRenderer>();
        readonly List<GroundPoint> _curve = new List<GroundPoint>();
        readonly List<GroundPoint> _trodden = new List<GroundPoint>();
        readonly List<GroundPoint> _posts = new List<GroundPoint>();
        Material _pathPaint;
        float _night = 1f;
        public const string LitName = "Lit", PoolName = "Pool";
        static readonly int WashId = Shader.PropertyToID("_Wash");
        GardenStandSettings _settings;
        GameCatalog _catalog;
        CameraSpec _spec;
        Transform _paths;
        float _yaw;
        long[] _workers = new long[0];
        int _fixturesShown = -1;
        readonly Hex[] _fixtureTiles = new Hex[3];
        int _shown = -1;
        bool _pathsStale = true;
        bool _labelsStale = true;
        const float LabelRoom = 1.1f;
        public const float ClipRabbitWidth = 0.62f;
        Camera _eye;
        LabelTier _tier = LabelTier.Default;
        float _upX, _upY, _upZ;
        readonly List<Vector4> _taken = new List<Vector4>();

        public event Action<int> StationTapped;

        public int Count => _stations.Count;
        public GardenStandSettings Settings => _settings;
        public GardenStand Stand(int index) => _stations[index].Stand;
        public RabbitActor Rig(int index) => _stations[index].Rig;
        public bool RabbitInClip(int index) => _stations[index].InClip;
        public IReadOnlyList<RabbitActor> RigsAt(int index) => _stations[index].Rigs;
        public SpriteRenderer StillRabbit(int index) => _stations[index].Still;
        public SpriteRenderer RabbitShadow(int index) => _stations[index].StillShadow;
        public IReadOnlyList<GardenStand> Dressing(int index) => _stations[index].Dressing;
        public StandLoop Loop(int index) => _stations[index].Loop;
        public StandLabel Label(int index) => _stations[index].Label;
        public LabelTier Tier => _tier;
        public IReadOnlyList<GardenStand> Lamps => _lamps;
        public IReadOnlyList<MeshRenderer> Paths => _ribbons;
        public float Night => _night;

        public void Build(GameCatalog catalog, GardenStandSettings settings, GardenPanZoom touch, CameraSpec spec, float yawDegrees)
        {
            _catalog = catalog;
            _settings = settings;
            _spec = spec;
            _yaw = yawDegrees;
            Vector3 up = Quaternion.Euler((float)spec.TiltDegrees, 0f, 0f) * Vector3.up;
            _upX = up.x;
            _upY = up.y;
            _upZ = up.z;
            _paths = new GameObject("Paths").transform;
            _paths.SetParent(transform, false);
            for (int i = 0; i < catalog.Stations.Length; i++)
            {
                StationData data = catalog.Stations[i];
                StationStand look = settings.Station(data.Id);
                GardenStand stand = GardenStand.Create("Station " + data.Id, transform, i, touch, yawDegrees, settings, settings.PrefabFor(data.Id));
                stand.ShapePad(look.PadSpot, look.PadScale);
                stand.gameObject.SetActive(false);
                var station = new Station { Stand = stand, Look = look, Prop = look.Art != null ? look.Art : data.Prop, Pad = settings.PadFor(i) };
                if (stand.Look != null) station.Loop = stand.Look.Loop;
                station.Label = StandLabel.Attach(stand, spec);
                foreach (DressingPiece piece in settings.Dressing)
                {
                    GardenStand dress = GardenStand.Create("Dressing " + data.Id, transform, -1, null, yawDegrees, settings);
                    dress.Show(piece.Art, GardenStands.Metres(piece.Role, piece.Height, settings.RabbitMetres), Color.white, null);
                    dress.gameObject.SetActive(false);
                    station.Dressing.Add(dress);
                }
                _stations.Add(station);
            }
            _workers = new long[_stations.Count];
        }

        public void Tap(int index) => StationTapped?.Invoke(index);

        public void Refresh(IReadOnlyList<StationDef> defs, GameState s)
        {
            int count = Math.Min(defs.Count, _stations.Count);
            _shown = GardenStands.Shown(defs, s);
            int fixtures = 0;
            for (int f = 0; f < 3; f++)
            {
                if (!GardenStands.FixtureShown(s, (GardenFixture)f)) continue;
                fixtures |= 1 << f;
                Hex tile = GardenStands.FixtureTile(s, (GardenFixture)f);
                if (tile != _fixtureTiles[f]) _pathsStale = true;
                _fixtureTiles[f] = tile;
            }
            if (fixtures != _fixturesShown) _pathsStale = true;
            _fixturesShown = fixtures;
            GardenStands.Workers(s, _workers);
            for (int i = 0; i < count; i++)
            {
                Station station = _stations[i];
                bool shown = GardenStands.Standing(defs, s, _shown, i);
                if (shown != station.Shown)
                {
                    station.Shown = shown;
                    station.Stand.gameObject.SetActive(shown);
                    station.State = (StandLook)(-1);
                    _pathsStale = true;
                    _labelsStale = true;
                }
                if (!shown) continue;
                Hex tile = GardenStands.StationTile(defs, s, i);
                if (!station.Placed || tile != station.Tile)
                {
                    station.Placed = true;
                    station.Tile = tile;
                    station.Stand.PlaceAt(GardenFraming.Ground(tile, _spec));
                    station.State = (StandLook)(-1);
                    _pathsStale = true;
                    _labelsStale = true;
                }
                int level = i < s.Levels.Length ? s.Levels[i] : 0;
                if (level != station.Level)
                {
                    station.Level = level;
                    _labelsStale = true;
                }
                StandLook look = GardenStands.Look(s, i);
                long worker = look == StandLook.Open ? _workers[i] : 0;
                if (look == station.State && worker == station.Worker) continue;
                if (look != station.State) _pathsStale = true;
                station.State = look;
                station.Worker = worker;
                ShowStation(station, look);
                Staff(station, s, worker);
                station.Stand.Fit();
                station.NeedsRabbit = look == StandLook.Open && worker == 0;
                station.Label.PlaceAbove(station.Stand.Height);
                _labelsStale = true;
            }
            if (_pathsStale) LayGround(count);
            if (_labelsStale) Labels();
        }

        public void ShowTier(LabelTier tier)
        {
            _tier = tier;
            Labels();
        }

        void Labels()
        {
            _labelsStale = false;
            _taken.Clear();
            int texts = 0;
            for (int i = 0; i < _stations.Count; i++)
            {
                Station station = _stations[i];
                bool open = station.Shown && station.State == StandLook.Open && _tier != LabelTier.Far;
                bool pad = open && station.NeedsRabbit && (_tier == LabelTier.Near || texts < GardenStands.LabelsAtDefault);
                bool level = open && _tier == LabelTier.Near && station.Level > 0;
                if (level && !Free(station, pad, true)) level = false;
                if (pad && !Free(station, true, level)) pad = false;
                station.Label.Show(pad, level, station.Level);
                if (!pad && !level) continue;
                if (pad) texts++;
                _taken.Add(RectOf(station, pad, level));
            }
        }

        public void Watch(Camera eye)
        {
            _eye = eye;
            _labelsStale = true;
        }

        Vector4 RectOf(Station station, bool pad, bool level)
        {
            Transform label = station.Label.transform;
            Vector3 at = label.position;
            float half = station.Label.Width / 2f * LabelRoom, tall = station.Label.HeightOf(pad, level) * LabelRoom;
            if (_eye == null)
            {
                float low = at.x * _upX + at.y * _upY + at.z * _upZ;
                return new Vector4(at.x - half, low, at.x + half, low + tall);
            }
            Vector3 left = _eye.WorldToScreenPoint(at - label.right * half), right = _eye.WorldToScreenPoint(at + label.right * half);
            Vector3 top = _eye.WorldToScreenPoint(at + label.up * tall);
            return new Vector4(Mathf.Min(left.x, right.x), Mathf.Min(left.y, right.y), Mathf.Max(left.x, right.x), Mathf.Max(top.y, Mathf.Max(left.y, right.y)));
        }

        bool Free(Station station, bool pad, bool level)
        {
            Vector4 mine = RectOf(station, pad, level);
            foreach (Vector4 other in _taken)
                if (mine.x < other.z && other.x < mine.z && mine.y < other.w && other.y < mine.w) return false;
            return true;
        }

        void ShowStation(Station station, StandLook look)
        {
            bool land = look == StandLook.Land;
            Sprite art = land ? _catalog.PlotSign : station.Prop;
            double metres = land ? GardenStands.Metres(StandRole.Station, GardenStands.Range(StandRole.Station).Low, _settings.RabbitMetres) : _settings.Metres(station.Look);
            station.Stand.Show(art, metres, look == StandLook.Open ? Color.white : _settings.UnbuiltTint, land ? null : station.Pad);
        }

        void Dress(int count)
        {
            DressingPiece[] pieces = _settings.Dressing;
            for (int i = 0; i < _stations.Count; i++)
            {
                Station station = _stations[i];
                float side = i % 2 == 0 ? 1f : -1f;
                for (int k = 0; k < station.Dressing.Count; k++)
                {
                    GardenStand dress = station.Dressing[k];
                    GroundPoint foot = Ground(station);
                    var at = new GroundPoint(foot.X + Aside(station.Stand, dress, pieces[k].Offset.x * side, pieces[k].Offset.y), foot.Z + pieces[k].Offset.y);
                    bool open = i < count && Open(station) && pieces[k].Art != null && ClearOfOthers(at, i, count, _settings.KeepClear) && ClearOfRabbit(station, foot, at);
                    dress.gameObject.SetActive(open);
                    if (open) dress.PlaceAt(at);
                }
            }
        }

        public static float Aside(GardenStand station, GardenStand piece, float across, float behind)
        {
            if (behind <= 0f) return across;
            return across > 0f ? Mathf.Max(across, station.ArtRight - piece.ArtLeft) : Mathf.Min(across, station.ArtLeft - piece.ArtRight);
        }

        public const float RabbitRoom = 0.7f;

        public const float PathRoom = 0.35f;

        bool ClearOfPaths(GroundPoint post)
        {
            float room = _settings.PathWidth / 2f + PathRoom;
            foreach (GroundPoint point in _trodden)
            {
                double dx = post.X - point.X, dz = post.Z - point.Z;
                if (dx * dx + dz * dz < room * room) return false;
            }
            return true;
        }

        public const float LampHidesAcross = 0.7f, LampHidesBehind = 2f, LampHidesInFront = 0.3f;

        public static bool Hides(Vector3 post, Vector3 piece)
        {
            float across = Mathf.Abs(piece.x - post.x), behind = piece.z - post.z;
            return across < LampHidesAcross && behind > -LampHidesInFront && behind < LampHidesBehind;
        }

        bool HidesDressing(GroundPoint post)
        {
            var at = new Vector3((float)post.X, 0f, (float)post.Z);
            foreach (Station station in _stations)
                foreach (GardenStand piece in station.Dressing)
                    if (piece.gameObject.activeSelf && Hides(at, piece.transform.localPosition)) return true;
            return false;
        }

        bool ClearOfLamps(GroundPoint post, int placed)
        {
            float clear = _settings.LampKeepClear;
            for (int n = 0; n < placed; n++)
            {
                Vector3 other = _lamps[n].transform.localPosition;
                double dx = post.X - other.x, dz = post.Z - other.z;
                if (dx * dx + dz * dz < clear * clear) return false;
            }
            return true;
        }

        static bool ClearOfRabbit(Station station, GroundPoint foot, GroundPoint at)
        {
            double dx = at.X - (foot.X + station.Look.RabbitSpot.x), dz = at.Z - (foot.Z + station.Look.RabbitSpot.y);
            return dx * dx + dz * dz >= RabbitRoom * RabbitRoom;
        }

        bool ClearOfOthers(GroundPoint at, int own, int count, float clear)
        {
            for (int i = 0; i < count; i++)
            {
                if (i == own || !_stations[i].Shown) continue;
                GroundPoint foot = Ground(_stations[i]);
                double dx = at.X - foot.X, dz = at.Z - foot.Z;
                if (dx * dx + dz * dz < clear * clear) return false;
            }
            for (int f = 0; f < 3; f++)
            {
                if ((_fixturesShown & (1 << f)) == 0) continue;
                GroundPoint fixture = GardenFraming.Ground(_fixtureTiles[f], _spec);
                double fx = at.X - fixture.X, fz = at.Z - fixture.Z;
                if (fx * fx + fz * fz < clear * clear) return false;
            }
            return true;
        }

        void Staff(Station station, GameState s, long worker)
        {
            Rabbit rabbit = worker != 0 ? Rabbits.Find(s, worker) : null;
            bool inClip = rabbit != null && station.Look.RabbitInClip && station.Loop != null && station.Loop.Clip != null && _settings.RigFor(Rabbits.KindOf(rabbit)) != null;
            RabbitActor prefab = rabbit != null && station.Look.Work != RabbitWork.Idle && !inClip ? _settings.RigFor(Rabbits.KindOf(rabbit)) : null;
            bool rig = prefab != null;
            Sprite still = rabbit != null && !rig && !inClip ? _catalog.RabbitArt(rabbit) : null;
            station.InClip = inClip;
            bool films = station.Loop != null && station.Loop.Clip != null;
            if (station.Loop != null) station.Loop.Play(worker != 0 && (!films || inClip) ? station.Look.Work : RabbitWork.Idle);
            if (worker != 0 && station.Spot == null) Spot(station);
            if (station.Spot == null) return;
            station.Spot.gameObject.SetActive(worker != 0);
            station.Rig = rig ? RigOf(station, prefab) : null;
            foreach (RabbitActor each in station.Rigs) each.gameObject.SetActive(each == station.Rig);
            if (rig) station.Rig.SetWork(station.Look.Work);
            station.Still.enabled = still != null;
            float wide = 0f;
            if (still != null) wide = GardenStand.Stand(station.Still, still, _settings.RabbitMetres);
            else if (rig) wide = station.Rig.Extent().size.x;
            else if (inClip) wide = (float)_settings.RabbitMetres * ClipRabbitWidth;
            station.StillShadow.enabled = worker != 0;
            if (worker != 0) GardenStand.LayShadow(station.StillShadow, _settings, wide, station.Look.RabbitSpot, station.Stand.Pad.enabled);
        }

        RabbitActor RigOf(Station station, RabbitActor prefab)
        {
            int known = station.RigPrefabs.IndexOf(prefab);
            if (known >= 0) return station.Rigs[known];
            RabbitActor raised = Raise(station, prefab);
            raised.name = "Rig " + prefab.name;
            station.RigPrefabs.Add(prefab);
            station.Rigs.Add(raised);
            return raised;
        }

        RabbitActor Raise(Station station, RabbitActor prefab)
        {
            RabbitActor rabbit = Instantiate(prefab, station.Spot, false);
            rabbit.SetView(RabbitView.Front);
            rabbit.Shadow.GetComponent<SpriteRenderer>().enabled = false;
            rabbit.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = GardenStand.WorkerOrder;
            Bounds natural = rabbit.Extent();
            float tall = rabbit.NaturalMetres > 0f ? rabbit.NaturalMetres : natural.size.y > 0f ? natural.max.y - rabbit.transform.position.y : 1f;
            rabbit.transform.localScale = Vector3.one * ((float)_settings.RabbitMetres / tall);
            return rabbit;
        }

        void Spot(Station station)
        {
            var holder = new GameObject("Rabbit");
            holder.transform.SetParent(station.Stand.transform, false);
            holder.transform.localPosition = new Vector3(station.Look.RabbitSpot.x, 0f, station.Look.RabbitSpot.y);
            station.Spot = holder.transform;
            station.Still = GardenStand.Renderer("Art", holder.transform, GardenStand.WorkerOrder);
            station.Still.enabled = false;
            station.StillShadow = GardenStand.Renderer("Rabbit Shadow", station.Stand.Flat, GardenStand.ShadowOrder);
        }

        void LayGround(int count)
        {
            _pathsStale = false;
            Dress(count);
            int lamps = 0, laid = 0;
            _trodden.Clear();
            _posts.Clear();
            for (int p = 0; p < GardenStands.Paths.Length; p++)
            {
                StationPair pair = GardenStands.Paths[p];
                if (pair.From >= count || pair.To >= count) continue;
                Station from = _stations[pair.From], to = _stations[pair.To];
                if (!Open(from) || !Open(to)) continue;
                GroundPoint a = Ground(from), b = Ground(to);
                GroundPoint bend = GardenStands.Bend(a, b, _settings.PathBend, p);
                _curve.Clear();
                if (GardenStands.CurvePoints(a, bend, b, _settings.PathStep, _curve) >= 2 && _settings.PathPiece != null)
                {
                    MeshRenderer ribbon = laid < _ribbons.Count ? _ribbons[laid] : NewRibbon();
                    laid++;
                    ribbon.gameObject.SetActive(true);
                    Ribbon(ribbon.GetComponent<MeshFilter>().sharedMesh, _curve, _settings.PathSpriteDepth, _settings.PathPieceLength, GardenStand.PadLift * 0.5f);
                }
                _trodden.AddRange(_curve);
                if (_settings.LampPost != null) GardenStands.LampSpots(a, bend, b, _settings.LampPostAside, _posts);
            }
            for (int path = 0; path < _posts.Count; path += GardenStands.LampTries)
                for (int k = 0; k < GardenStands.LampTries; k++)
                {
                    GroundPoint post = _posts[path + k];
                    if (!ClearOfOthers(post, -1, count, _settings.LampKeepClear) || !ClearOfLamps(post, lamps) || !ClearOfPaths(post) || HidesDressing(post)) continue;
                    GardenStand lamp = lamps < _lamps.Count ? _lamps[lamps] : Lamp();
                    lamps++;
                    lamp.gameObject.SetActive(true);
                    lamp.PlaceAt(post);
                    break;
                }
            for (int n = lamps; n < _lamps.Count; n++) _lamps[n].gameObject.SetActive(false);
            for (int n = laid; n < _ribbons.Count; n++) _ribbons[n].gameObject.SetActive(false);
        }

        public static void Ribbon(Mesh mesh, List<GroundPoint> line, float width, float repeat, float lift)
        {
            int n = line.Count;
            var corners = new Vector3[n * 2];
            var uvs = new Vector2[n * 2];
            var triangles = new int[(n - 1) * 6];
            float along = 0f;
            for (int i = 0; i < n; i++)
            {
                GroundPoint before = line[Mathf.Max(0, i - 1)], after = line[Mathf.Min(n - 1, i + 1)];
                var tangent = new Vector2((float)(after.X - before.X), (float)(after.Z - before.Z)).normalized;
                var side = new Vector2(-tangent.y, tangent.x) * (width / 2f);
                var at = new Vector2((float)line[i].X, (float)line[i].Z);
                if (i > 0) along += Vector2.Distance(at, new Vector2((float)line[i - 1].X, (float)line[i - 1].Z));
                corners[i * 2] = new Vector3(at.x + side.x, lift, at.y + side.y);
                corners[i * 2 + 1] = new Vector3(at.x - side.x, lift, at.y - side.y);
                float u = repeat > 0f ? along / repeat : 0f;
                uvs[i * 2] = new Vector2(u, 1f);
                uvs[i * 2 + 1] = new Vector2(u, 0f);
            }
            for (int i = 0; i < n - 1; i++)
            {
                int k = i * 6, v = i * 2;
                triangles[k] = v;
                triangles[k + 1] = v + 2;
                triangles[k + 2] = v + 1;
                triangles[k + 3] = v + 1;
                triangles[k + 4] = v + 2;
                triangles[k + 5] = v + 3;
            }
            mesh.Clear();
            mesh.vertices = corners;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
        }

        MeshRenderer NewRibbon()
        {
            var go = new GameObject("Path", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(_paths, false);
            go.GetComponent<MeshFilter>().sharedMesh = new Mesh { name = "Path" };
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = PathPaint();
            renderer.sortingOrder = GardenStand.PathOrder;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            _ribbons.Add(renderer);
            return renderer;
        }

        Material PathPaint()
        {
            if (_pathPaint != null || _settings.PathLook == null) return _pathPaint;
            _pathPaint = new Material(_settings.PathLook) { name = "Path" };
            if (_settings.PathPiece != null) _pathPaint.mainTexture = _settings.PathPiece.texture;
            return _pathPaint;
        }

        public void Light(float night)
        {
            _night = Mathf.Clamp01(night);
            foreach (GardenStand lamp in _lamps) LightLamp(lamp);
        }

        void LightLamp(GardenStand lamp)
        {
            Transform lit = lamp.transform.Find(LitName), pool = lamp.Flat.Find(PoolName);
            if (lit != null) lit.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, _night);
            if (pool != null) pool.GetComponent<SpriteRenderer>().color = Palette.Alpha(_settings.LampPoolTint, SceneOverlays.LanternPoolAlpha * _night);
        }

        public void Wash(Color day, Color rain)
        {
            if (_pathPaint != null) _pathPaint.SetColor(WashId, SceneOverlays.Combined(day, rain));
            Color pad = SceneOverlays.Washed(SceneOverlays.Washed(_settings.PadTint, day), rain);
            foreach (Station station in _stations) station.Stand.TintPad(pad);
        }

        static bool Open(Station station) => station.Shown && station.State == StandLook.Open;

        static GroundPoint Ground(Station station)
        {
            Vector3 foot = station.Stand.transform.localPosition;
            return new GroundPoint(foot.x, foot.z);
        }

        GardenStand Lamp()
        {
            GardenStand lamp = GardenStand.Create("Lamp", transform, -1, null, _yaw, _settings);
            lamp.Show(_settings.LampPost, GardenStands.Metres(StandRole.LampPost, _settings.LampPostHeight, _settings.RabbitMetres), Color.white, null);
            GardenStand.LayShadow(lamp.Shadow, _settings, _settings.LampPostShadow / _settings.ShadowShare, Vector2.zero);
            if (_settings.LampLit != null)
            {
                SpriteRenderer lit = GardenStand.Renderer(LitName, lamp.transform, StandLoop.GlowOrder);
                lit.sprite = _settings.LampLit;
                lit.transform.localScale = lamp.Art.transform.localScale;
                lit.transform.localPosition = lamp.Art.transform.localPosition;
                if (_settings.GlowLook != null) lit.sharedMaterial = _settings.GlowLook;
            }
            if (_settings.LampPool != null)
            {
                SpriteRenderer pool = GardenStand.Renderer(PoolName, lamp.Flat, GardenStand.PoolOrder);
                GardenStand.LayFlat(pool, _settings.LampPool, Color.clear, _settings.LampPoolMetres, _settings.LampPoolMetres, Vector2.zero, GardenStand.PadLift * 0.75f);
            }
            _lamps.Add(lamp);
            LightLamp(lamp);
            return lamp;
        }
    }
}
