using System;
using System.Collections.Generic;
using UnityEngine;
using VuonTra.Core;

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
            public bool NeedsRabbit;
            public int Level;
            public readonly List<GardenStand> Dressing = new List<GardenStand>();
        }

        readonly List<Station> _stations = new List<Station>();
        readonly List<GardenStand> _lamps = new List<GardenStand>();
        readonly List<SpriteRenderer> _pieces = new List<SpriteRenderer>();
        readonly List<GroundPoint> _pieceSpots = new List<GroundPoint>();
        readonly List<float> _pieceYaws = new List<float>();
        readonly List<float> _pieceLengths = new List<float>();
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
        Camera _eye;
        LabelTier _tier = LabelTier.Default;
        float _upX, _upY, _upZ;
        readonly List<Vector4> _taken = new List<Vector4>();
        static readonly Vector4 Nowhere = new Vector4(float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
        Vector4[] _artRects = new Vector4[0], _rabbitRects = new Vector4[0];
        const float RabbitRoom = 6f;

        public event Action<int> StationTapped;

        public int Count => _stations.Count;
        public GardenStandSettings Settings => _settings;
        public GardenStand Stand(int index) => _stations[index].Stand;
        public RabbitActor Rig(int index) => _stations[index].Rig;
        public IReadOnlyList<RabbitActor> RigsAt(int index) => _stations[index].Rigs;
        public SpriteRenderer StillRabbit(int index) => _stations[index].Still;
        public SpriteRenderer RabbitShadow(int index) => _stations[index].StillShadow;
        public IReadOnlyList<GardenStand> Dressing(int index) => _stations[index].Dressing;
        public StandLoop Loop(int index) => _stations[index].Loop;
        public StandLabel Label(int index) => _stations[index].Label;
        public LabelTier Tier => _tier;
        public IReadOnlyList<GardenStand> Lamps => _lamps;
        public IReadOnlyList<SpriteRenderer> PathPieces => _pieces;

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
                stand.gameObject.SetActive(false);
                var station = new Station { Stand = stand, Look = look, Prop = look.Art != null ? look.Art : data.Prop, Pad = settings.PadFor(i) };
                if (stand.Look != null) station.Loop = stand.Look.Loop;
                station.Label = StandLabel.Attach(stand, spec, catalog.Round);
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
            if (_artRects.Length != _stations.Count)
            {
                _artRects = new Vector4[_stations.Count];
                _rabbitRects = new Vector4[_stations.Count];
            }
            for (int i = 0; i < _stations.Count; i++)
            {
                _artRects[i] = ArtRect(_stations[i]);
                _rabbitRects[i] = RabbitRect(_stations[i]);
            }
            bool near = _tier == LabelTier.Near;
            int texts = 0;
            for (int i = 0; i < _stations.Count; i++)
            {
                Station station = _stations[i];
                bool open = station.Shown && station.State == StandLook.Open && _tier != LabelTier.Far;
                bool pad = open && station.NeedsRabbit && (near || texts < GardenStands.LabelsAtDefault);
                bool level = open && near && station.Level > 0;
                Place(station, near);
                if (level) station.Label.Number(station.Level);
                if (level && !Free(i, pad, true)) level = false;
                if (pad && !Free(i, true, level)) pad = false;
                station.Label.Show(pad, level, station.Level, near);
                if (!pad && !level) continue;
                if (pad) texts++;
                _taken.Add(RectOf(station, pad, level));
            }
        }

        void Place(Station station, bool near)
        {
            SpriteRenderer pad = station.Stand.Pad;
            if (!near || !pad.enabled || pad.sprite == null)
            {
                station.Label.PlaceAbove(station.Stand.Height);
                return;
            }
            Transform t = pad.transform;
            float deep = t.localScale.y * pad.sprite.bounds.size.y;
            station.Label.PlaceCentre(new Vector3(0f, t.localPosition.y, t.localPosition.z - deep / 2f));
        }

        Vector4 RabbitRect(Station station)
        {
            if (_eye == null || !station.Shown || station.Worker == 0) return Nowhere;
            if (station.Rig != null && station.Rig.gameObject.activeInHierarchy) return ScreenRect(station.Rig.Extent());
            if (station.Still != null && station.Still.enabled && station.Still.sprite != null) return ScreenRect(station.Still.bounds);
            return Nowhere;
        }

        Vector4 ScreenRect(Bounds b)
        {
            Vector4 r = Nowhere;
            for (int c = 0; c < 8; c++)
            {
                Vector3 p = _eye.WorldToScreenPoint(new Vector3((c & 1) == 0 ? b.min.x : b.max.x, (c & 2) == 0 ? b.min.y : b.max.y, (c & 4) == 0 ? b.min.z : b.max.z));
                r = new Vector4(Mathf.Min(r.x, p.x), Mathf.Min(r.y, p.y), Mathf.Max(r.z, p.x), Mathf.Max(r.w, p.y));
            }
            return r;
        }

        public void Watch(Camera eye)
        {
            _eye = eye;
            _labelsStale = true;
        }

        public void Reframe()
        {
            if (_eye != null && _stations.Count > 0) Labels();
        }

        Vector4 ArtRect(Station station)
        {
            SpriteRenderer art = station.Stand.Art;
            if (_eye == null || !station.Shown || !art.enabled || art.sprite == null) return Nowhere;
            return ScreenRect(art.bounds);
        }

        Vector4 RectOf(Station station, bool pad, bool level)
        {
            Transform label = station.Label.transform;
            Vector3 at = label.position;
            float half = station.Label.WidthOf(pad, level) / 2f * LabelRoom, tall = station.Label.HeightOf(pad, level) * LabelRoom;
            if (_eye == null)
            {
                float low = at.x * _upX + at.y * _upY + at.z * _upZ;
                return new Vector4(at.x - half, low, at.x + half, low + tall);
            }
            Vector3 left = _eye.WorldToScreenPoint(at - label.right * half), right = _eye.WorldToScreenPoint(at + label.right * half);
            Vector3 top = _eye.WorldToScreenPoint(at + label.up * tall);
            return new Vector4(Mathf.Min(left.x, right.x), Mathf.Min(left.y, right.y), Mathf.Max(left.x, right.x), Mathf.Max(top.y, Mathf.Max(left.y, right.y)));
        }

        static bool Overlap(Vector4 a, Vector4 b) => a.x < b.z && b.x < a.z && a.y < b.w && b.y < a.w;

        bool Free(int index, bool pad, bool level)
        {
            Station station = _stations[index];
            Vector4 mine = RectOf(station, pad, level);
            if (_eye != null && Overlap(mine, _rabbitRects[index]))
            {
                float perPixel = station.Label.WidthOf(pad, level) * LabelRoom / Mathf.Max(1f, mine.z - mine.x);
                station.Label.Shift((_rabbitRects[index].z - mine.x + RabbitRoom) * perPixel);
                mine = RectOf(station, pad, level);
                if (Overlap(mine, _rabbitRects[index])) return false;
            }
            if (_eye != null)
            {
                if (mine.x < 0f || mine.y < 0f || mine.z > _eye.pixelWidth || mine.w > _eye.pixelHeight) return false;
                for (int j = 0; j < _artRects.Length; j++)
                    if (j != index && (Overlap(mine, _artRects[j]) || Overlap(mine, _rabbitRects[j]))) return false;
            }
            foreach (Vector4 other in _taken)
                if (Overlap(mine, other)) return false;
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
                    bool open = i < count && Open(station) && pieces[k].Art != null && ClearOfOthers(at, i, count, _settings.KeepClear);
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
            RabbitActor prefab = rabbit != null && station.Look.Work != RabbitWork.Idle ? _settings.RigFor(Rabbits.KindOf(rabbit)) : null;
            bool rig = prefab != null;
            Sprite still = rabbit != null && !rig ? _catalog.RabbitArt(rabbit) : null;
            if (station.Loop != null) station.Loop.Play(worker != 0 ? station.Look.Work : RabbitWork.Idle);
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
            station.StillShadow.enabled = worker != 0;
            if (worker == 0) return;
            Vector2 spot = ClearSpot(station, wide);
            station.Spot.localPosition = new Vector3(spot.x, 0f, spot.y);
            GardenStand.LayShadow(station.StillShadow, _settings, wide, spot, station.Stand.Pad.enabled);
        }

        Vector2 ClearSpot(Station station, float wide)
        {
            Vector2 spot = station.Look.RabbitSpot;
            float across = Mathf.Max(_settings.ShadowMinWidth, wide * _settings.ShadowShare) / 2f, deep = across * _settings.ShadowDepth;
            float middle = spot.y + deep * 2f * (0.5f - _settings.ShadowInFront);
            for (int pass = 0; pass < 3; pass++)
            {
                spot.x = Clear(spot.x, middle, across, deep, station.Stand.Shadow);
                if (station.Loop != null) spot.x = Clear(spot.x, middle, across, deep, station.Loop.DishShadow);
            }
            return spot;
        }

        static float Clear(float x, float z, float across, float deep, SpriteRenderer other)
        {
            if (other == null || other.sprite == null) return x;
            Transform t = other.transform;
            Vector3 size = other.sprite.bounds.size;
            float a = across + t.localScale.x * size.x / 2f, b = deep + t.localScale.y * size.y / 2f;
            float dz = (z - t.localPosition.z) / b, dx = (x - t.localPosition.x) / a;
            if (dx * dx + dz * dz >= 1f) return x;
            return Mathf.Min(x, t.localPosition.x - a * Mathf.Sqrt(Mathf.Max(0f, 1f - dz * dz)));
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
            float tall = natural.size.y > 0f ? natural.max.y - rabbit.transform.position.y : 1f;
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
            _pieceSpots.Clear();
            _pieceYaws.Clear();
            _pieceLengths.Clear();
            int lamps = 0;
            float pieceLength = _settings.PathPieceLength;
            foreach (StationPair pair in GardenStands.Paths)
            {
                if (pair.From >= count || pair.To >= count) continue;
                Station from = _stations[pair.From], to = _stations[pair.To];
                if (!Open(from) || !Open(to)) continue;
                GroundPoint a = Ground(from), b = Ground(to);
                int laid = GardenStands.PathPieces(a, b, pieceLength, _pieceSpots);
                float length = Mathf.Sqrt((float)((b.X - a.X) * (b.X - a.X) + (b.Z - a.Z) * (b.Z - a.Z)));
                float yaw = Mathf.Atan2(-(float)(b.Z - a.Z), (float)(b.X - a.X)) * Mathf.Rad2Deg;
                for (int n = 0; n < laid; n++)
                {
                    _pieceYaws.Add(yaw);
                    _pieceLengths.Add(length / laid);
                }
                if (_settings.LampPost == null) continue;
                GroundPoint post = GardenStands.Aside(a, b, _settings.LampPostAside);
                if (!ClearOfOthers(post, -1, count, _settings.LampKeepClear)) continue;
                GardenStand lamp = lamps < _lamps.Count ? _lamps[lamps] : Lamp();
                lamps++;
                lamp.gameObject.SetActive(true);
                lamp.PlaceAt(post);
            }
            for (int n = lamps; n < _lamps.Count; n++) _lamps[n].gameObject.SetActive(false);
            for (int n = 0; n < _pieceSpots.Count; n++)
            {
                SpriteRenderer piece = n < _pieces.Count ? _pieces[n] : NewPiece();
                piece.gameObject.SetActive(true);
                var at = new Vector2((float)_pieceSpots[n].X, (float)_pieceSpots[n].Z);
                GardenStand.LayFlat(piece, _settings.PathPiece, Color.white, _pieceLengths[n], _settings.PathSpriteDepth, at, GardenStand.PadLift * 0.5f, _pieceYaws[n]);
            }
            for (int n = _pieceSpots.Count; n < _pieces.Count; n++) _pieces[n].gameObject.SetActive(false);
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
            _lamps.Add(lamp);
            return lamp;
        }

        SpriteRenderer NewPiece()
        {
            SpriteRenderer piece = GardenStand.Renderer("Path", _paths, GardenStand.PathOrder);
            _pieces.Add(piece);
            return piece;
        }
    }
}
