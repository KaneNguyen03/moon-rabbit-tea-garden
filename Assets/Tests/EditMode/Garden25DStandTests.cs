using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using VuonTra.Game;
using VuonTra.Game.UI;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.Core.Tests
{
    public class Garden25DStandTests
    {
        const int Teapot = 0, Leaves = 1, MilkTea = 6;
        const string RiggedBreed = "tho-me", OtherBreed = "tho-ca-phe";

        GameCatalog _catalog;
        GardenStandSettings _settings;
        GardenCameraSettings _camera;
        List<StationDef> _defs;
        GameState _state;
        Garden25DWorld _world;
        GardenStandRow _row;
        RenderTexture _screen;
        bool _reduced;

        [SetUp]
        public void SetUp()
        {
            _reduced = Motion.Reduced;
            Motion.Reduced = false;
            _catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            _settings = Object.Instantiate(Resources.Load<GardenStandSettings>(Garden25DWorld.StandsPath));
            var serialized = new SerializedObject(_settings);
            serialized.FindProperty("rigs").GetArrayElementAtIndex(0).FindPropertyRelative("Kind").stringValue = RiggedBreed;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            _defs = _catalog.BuildDefs();
            _state = GameState.NewGame(_defs);
            _state.Plots = _defs.Count;
            for (int i = 0; i < _defs.Count; i++) _state.Levels[i] = 1;
            GardenGrid.Settle(_defs, _state);
            for (int i = 0; i < _defs.Count; i++) _state.Rabbits.Add(new Rabbit { Id = 100 + i, Station = i, Name = "R" + i, Kind = RiggedBreed });
            _camera = ScriptableObject.CreateInstance<GardenCameraSettings>();
            _world = Garden25DWorld.Create(_state.Grid.Segments, _camera, null, null);
            _screen = new RenderTexture(1080, 1920, 24);
            _world.Rig.View.targetTexture = _screen;
            double clock = 0d;
            _world.PanZoom.Clock = () => clock += 1d;
            _row = _world.Raise(_catalog, _settings);
            _row.Refresh(_defs, _state);
            Physics.SyncTransforms();
        }

        [TearDown]
        public void TearDown()
        {
            Motion.Reduced = _reduced;
            _world.Rig.View.targetTexture = null;
            _world.Map.Release();
            Object.DestroyImmediate(_world.gameObject);
            Object.DestroyImmediate(_screen);
            Object.DestroyImmediate(_camera);
            Object.DestroyImmediate(_settings);
        }

        CameraSpec Spec => _world.Rig.Spec;

        [Test]
        public void The_Stand_Settings_Load_With_Rabbit_B_From_Frames_A_Shadow_And_The_Three_Sample_Stations()
        {
            Assert.IsNotNull(_settings);
            Assert.AreEqual(1, _settings.Rigs.Length, "one frame rabbit so far: B");
            Assert.IsNotNull(_settings.Rigs[0].Rig);
            Assert.AreEqual("RabbitB", _settings.Rigs[0].Rig.name, "ADR-0008 item 1: rabbit B cut from video, not the Cream PSB rig");
            Assert.AreEqual(_settings.FramePixelsPerRabbit / VuonTra.EditorTools.BillboardArt.PixelsPerUnitOf(VuonTra.EditorTools.ArtKind.Frame), _settings.Rigs[0].Rig.NaturalMetres, 1e-4);
            Assert.AreEqual("THO-10", _settings.RabbitIdleClip, "idle is THO-10");
            foreach (AnimationClip clip in _settings.Rigs[0].Rig.Animator.runtimeAnimatorController.animationClips)
            {
                Assert.IsTrue(clip.isLooping, clip.name);
                if (clip.name.EndsWith("THO-10")) Assert.AreEqual(1f, clip.length, 1e-3, "THO-10: 12 frames at 12 fps, as approved");
                if (clip.name.EndsWith("THO-12")) Assert.AreEqual(16f / 12f, clip.length, 1e-3, "the pour: 16 frames at 12 fps");
            }
            Assert.AreEqual(RabbitWork.MilkTea, System.Array.Find(_settings.RabbitClips, c => c.Clip == "THO-12").Work, "the pour with its cup plays at the milk tea counter");
            Assert.AreEqual("THO-11", _settings.Station("am-tra").Clip, "the tea station plays THO-11");
            Assert.AreEqual(16, _settings.Station("am-tra").ClipFrames.Length);
            Assert.IsTrue(_settings.Station("am-tra").RabbitInClip, "THO-11 holds the rabbit, the station and the cup");
            Assert.IsNotNull(_settings.ShadowSprite);
            Assert.AreEqual(RabbitWork.TeaBrewing, _settings.Station("am-tra").Work);
            Assert.AreEqual(RabbitWork.TeaPicking, _settings.Station("gio-la").Work);
            Assert.AreEqual(RabbitWork.MilkTea, _settings.Station("tra-sua").Work);
            Assert.AreEqual(StandRole.Counter, _settings.Station("tra-sua").Role);
            Assert.AreEqual(RabbitWork.Idle, _settings.Station("ho-sen").Work);
        }

        [Test]
        public void Every_Station_Stands_On_Its_Grid_Tile_With_Its_Feet_On_The_Ground()
        {
            Assert.AreEqual(_defs.Count, _row.Count);
            for (int i = 0; i < _defs.Count; i++)
            {
                GardenStand stand = _row.Stand(i);
                Assert.IsTrue(stand.gameObject.activeSelf, _defs[i].Id);
                Sprite own = _settings.Station(_defs[i].Id).Art;
                Assert.AreSame(own != null ? own : _catalog.Stations[i].Prop, stand.Art.sprite, _defs[i].Id);
                Assert.IsTrue(_state.Grid.TryTileOf(_defs[i].GridId, out Hex tile));
                GroundPoint foot = GardenFraming.Ground(tile, Spec);
                Assert.AreEqual(foot.X, stand.Foot.x, 1e-4, _defs[i].Id);
                Assert.AreEqual(0f, stand.Foot.y, 1e-4, _defs[i].Id);
                Assert.AreEqual(foot.Z, stand.Foot.z, 1e-4, _defs[i].Id);
                if (GardenStand.FootOf(stand.Art.sprite) == 0f) Assert.AreEqual(0f, stand.Art.transform.position.y, 1e-4, _defs[i].Id + " stands on its pivot, the lowest half-opaque row of its picture");
                else Assert.That(stand.Art.bounds.min.y, Is.InRange(-0.03f, 0.01f), _defs[i].Id + " feet touch the ground");
                if (GardenStand.FootOf(stand.Art.sprite) == 0f) Assert.AreEqual(foot.X, stand.Art.transform.position.x, 1e-4, _defs[i].Id + " stands with the middle of its feet on its tile");
                else Assert.AreEqual(foot.X, stand.Art.bounds.center.x, 0.01f, _defs[i].Id + " stands centred over its tile");
                Assert.AreEqual(GardenStand.FlatLift, stand.Shadow.transform.position.y, 1e-4);
                Assert.Less(Vector3.Angle(Vector3.down, stand.Shadow.transform.forward), 0.01f, _defs[i].Id + " shadow lies flat, its face up to the camera");
            }
        }

        [Test]
        public void Every_Station_And_Rabbit_Is_As_Tall_As_The_Scale_Table_Says_Within_Fifteen_Percent()
        {
            double rabbit = _settings.RabbitMetres;
            for (int i = 0; i < _defs.Count; i++)
            {
                StationStand look = _settings.Station(_defs[i].Id);
                double ratio = (_row.Stand(i).Art.bounds.max.y - _row.Stand(i).Foot.y) / rabbit;
                Assert.IsTrue(GardenStands.Range(look.Role).Holds(ratio), _defs[i].Id + " is " + ratio.ToString("0.00") + " rabbits tall as a " + look.Role);
                if (_row.RabbitInClip(i))
                {
                    SpriteRenderer film = _row.Loop(i).Clip;
                    double filmRabbits = (film.bounds.max.y - _row.Stand(i).Foot.y) / rabbit;
                    Assert.AreEqual((film.sprite.rect.height - film.sprite.pivot.y) / _settings.FramePixelsPerRabbit, filmRabbits, 0.01, _defs[i].Id + " film is laid at 256 px a rabbit, so its rabbit is one rabbit tall");
                    continue;
                }
                Bounds worker = _row.Rig(i) != null ? _row.Rig(i).Extent() : _row.StillRabbit(i).bounds;
                double rabbitRatio = (worker.max.y - _row.Stand(i).Foot.y) / rabbit;
                Assert.IsTrue(GardenStands.Range(StandRole.Rabbit).Holds(rabbitRatio), _defs[i].Id + " rabbit is " + rabbitRatio.ToString("0.00"));
            }
            Assert.IsTrue(GardenStands.Range(StandRole.Counter).Holds(_row.Stand(MilkTea).Art.bounds.size.y / rabbit), "the milk tea counter is a counter, twice a rabbit");
        }

        [Test]
        public void The_Three_Sample_Stations_Use_The_Two_And_A_Half_D_Copies_Whose_Pivot_Is_The_Real_Foot()
        {
            foreach (int station in new[] { Teapot, Leaves, MilkTea })
            {
                Sprite art = _row.Stand(station).Art.sprite;
                StringAssert.StartsWith(VuonTra.EditorTools.BillboardArt.StandFolder, AssetDatabase.GetAssetPath(art), _defs[station].Id);
                Assert.AreEqual(0f, GardenStand.FootOf(art), _defs[station].Id + " stands on its pivot");
                Assert.AreEqual(0f, _row.Stand(station).Art.transform.localPosition.y, 1e-5, _defs[station].Id);
            }
        }

        [Test]
        public void Every_Contact_Shadow_Is_One_And_A_Third_Its_Base_And_Every_Station_Sits_On_A_Flat_Pad_Under_It()
        {
            for (int i = 0; i < _defs.Count; i++)
            {
                GardenStand stand = _row.Stand(i);
                float art = stand.Art.bounds.size.x;
                Assert.AreEqual(Mathf.Max(_settings.ShadowMinWidth, art * _settings.ShadowShare), stand.Shadow.bounds.size.x, 0.02f, _defs[i].Id);
                Assert.AreSame(_settings.ShadowSprite, stand.Shadow.sprite);
                Assert.IsTrue(stand.Pad.enabled, _defs[i].Id + " has its base");
                Assert.AreSame(_settings.PadFor(i), stand.Pad.sprite, _defs[i].Id);
                Assert.Less(stand.Pad.sortingOrder, stand.Shadow.sortingOrder);
                Assert.Less(stand.Shadow.sortingOrder, stand.Art.sortingOrder);
                Assert.Less(Vector3.Angle(Vector3.down, stand.Pad.transform.forward), 0.01f, _defs[i].Id + " base lies flat");
                Assert.AreEqual(GardenStand.PadLift, stand.Pad.transform.position.y, 1e-4);
                Assert.GreaterOrEqual(stand.Pad.bounds.size.x, art, _defs[i].Id + " base is wider than what stands on it");
                Assert.AreEqual(_settings.PadTint, stand.Pad.color, "the 2D floor tint, one step toward Night");
            }
            GameState fresh = GameState.NewGame(_defs);
            fresh.Plots = 2;
            _row.Refresh(_defs, fresh);
            Assert.IsFalse(_row.Stand(2).Pad.enabled, "land waiting for its plot shows the sign and no base");
        }

        [Test]
        public void Open_Stations_Are_Dressed_With_Small_Pieces_That_Stand_On_The_Ground_And_Take_No_Taps()
        {
            int standing = 0;
            for (int i = 0; i < _defs.Count; i++)
            {
                IReadOnlyList<GardenStand> dressing = _row.Dressing(i);
                Assert.AreEqual(_settings.Dressing.Length, dressing.Count);
                for (int k = 0; k < dressing.Count; k++)
                {
                    GardenStand piece = dressing[k];
                    float side = i % 2 == 0 ? 1f : -1f;
                    float across = GardenStandRow.Aside(_row.Stand(i), piece, _settings.Dressing[k].Offset.x * side, _settings.Dressing[k].Offset.y);
                    var wanted = new Vector3(_row.Stand(i).Foot.x + across, 0f, _row.Stand(i).Foot.z + _settings.Dressing[k].Offset.y);
                    bool crowded = false;
                    for (int j = 0; j < _defs.Count; j++)
                        if (j != i && Vector3.Distance(wanted, _row.Stand(j).Foot) < _settings.KeepClear) crowded = true;
                    crowded |= NearFixture(new GroundPoint(wanted.x, wanted.z), _settings.KeepClear);
                    Vector2 spot = _settings.Station(_defs[i].Id).RabbitSpot;
                    crowded |= Vector3.Distance(wanted, _row.Stand(i).Foot + new Vector3(spot.x, 0f, spot.y)) < GardenStandRow.RabbitRoom;
                    Assert.AreEqual(!crowded, piece.gameObject.activeSelf, _defs[i].Id + " piece " + k + " stands unless it would land on another station's base, its own rabbit, the mortar, the shop or the tank");
                    if (!piece.gameObject.activeSelf) continue;
                    standing++;
                    Assert.IsFalse(piece.Touchable);
                    Assert.IsNull(piece.GetComponent<Collider>());
                    Assert.AreEqual(0f, piece.Foot.y, 1e-5);
                    Assert.AreEqual(wanted.x, piece.Foot.x, 1e-4);
                    Assert.GreaterOrEqual(Mathf.Abs(across), Mathf.Abs(_settings.Dressing[k].Offset.x) - 1e-4, "a piece only ever moves outward");
                    if (_settings.Dressing[k].Offset.y > 0f)
                    {
                        float left = piece.Foot.x + piece.ArtLeft, right = piece.Foot.x + piece.ArtRight;
                        float stationLeft = _row.Stand(i).Foot.x + _row.Stand(i).ArtLeft, stationRight = _row.Stand(i).Foot.x + _row.Stand(i).ArtRight;
                        Assert.IsTrue(right <= stationLeft + 1e-3 || left >= stationRight - 1e-3, _defs[i].Id + " piece " + k + " stands behind the station, so it sits clear of the station's picture instead of being cut by it");
                    }
                    Assert.AreEqual(_row.Stand(i).Foot.z + _settings.Dressing[k].Offset.y, piece.Foot.z, 1e-4);
                    double ratio = piece.Art.bounds.size.y / _settings.RabbitMetres;
                    Assert.IsTrue(GardenStands.Range(_settings.Dressing[k].Role).Holds(ratio), _defs[i].Id + " piece " + k + " is " + ratio.ToString("0.00"));
                    Assert.IsTrue(piece.Shadow.enabled);
                }
            }
            Assert.Greater(standing, _defs.Count, "the garden is dressed, more than one piece a station on average");
            GameState fresh = GameState.NewGame(_defs);
            fresh.Plots = 2;
            _row.Refresh(_defs, fresh);
            bool teapotDressed = false;
            foreach (GardenStand piece in _row.Dressing(0)) teapotDressed |= piece.gameObject.activeSelf;
            Assert.IsTrue(teapotDressed, "the open teapot keeps its dressing");
            foreach (GardenStand piece in _row.Dressing(1)) Assert.IsFalse(piece.gameObject.activeSelf, "a station not built yet has none");
            foreach (GardenStand piece in _row.Dressing(5)) Assert.IsFalse(piece.gameObject.activeSelf, "nor one that is not shown");
        }

        [Test]
        public void Every_Station_Has_A_Prefab_That_Stands_On_Its_Foot_At_Its_Height_On_The_Scale_Table()
        {
            Assert.AreEqual(_catalog.Stations.Length, _settings.StationPrefabs.Length);
            for (int i = 0; i < _catalog.Stations.Length; i++)
            {
                string id = _catalog.Stations[i].Id;
                StationBillboard prefab = _settings.PrefabFor(id);
                Assert.IsNotNull(prefab, id + " has its station prefab");
                Assert.AreEqual(id, prefab.Id);
                Assert.IsTrue(EditorUtility.IsPersistent(prefab), id + " is a prefab asset, not a scene object");
                SpriteRenderer art = prefab.Art;
                Assert.IsNotNull(art.sprite, id);
                float scale = art.transform.localScale.y, foot = GardenStand.FootOf(art.sprite);
                Assert.AreEqual(0f, art.transform.localPosition.y + foot * scale, 1e-4, id + " stands with its foot at the prefab's origin");
                double ratio = (art.sprite.bounds.max.y - foot) * scale / _settings.RabbitMetres;
                StandRole role = _settings.Station(id).Role;
                Assert.IsTrue(GardenStands.Range(role).Holds(ratio), id + " is " + ratio.ToString("0.00") + " rabbits tall, outside the " + role + " range");
                Assert.AreEqual(_settings.Station(id).Loop != null, prefab.Loop != null, id + " carries its loop only when it has one");
                if (i < _row.Count)
                {
                    Assert.IsNotNull(_row.Stand(i).Look, id + " on the island is raised from its prefab");
                    Assert.AreEqual(id, _row.Stand(i).Look.Id);
                    Assert.AreSame(_row.Stand(i).Look.Art, _row.Stand(i).Art);
                }
            }
        }

        [Test]
        public void The_Old_Pink_Pot_Is_Scaled_By_Its_Height_To_About_One_Rabbit_Tall()
        {
            int pot = _defs.FindIndex(d => d.Id == "noi-mut");
            Assert.GreaterOrEqual(pot, 0);
            Assert.AreEqual(1f, _settings.Station("noi-mut").Height, 1e-6, "art bible §12: about 1.0 rabbit tall, the width follows the picture");
            GardenStand stand = _row.Stand(pot);
            Assert.AreEqual(_settings.RabbitMetres, stand.Art.bounds.max.y - stand.Foot.y, 0.02f);
        }

        [Test]
        public void No_Dressing_Piece_Or_Lamp_Post_Stands_On_The_Mortar_The_Shop_Or_The_Tank()
        {
            int fixtures = 0;
            foreach (GardenFixture fixture in new[] { GardenFixture.Mortar, GardenFixture.Shop, GardenFixture.Aquarium })
            {
                if (!GardenStands.FixtureShown(_state, fixture)) continue;
                fixtures++;
                GroundPoint spot = GardenFraming.Ground(GardenStands.FixtureTile(_state, fixture), Spec);
                for (int i = 0; i < _defs.Count; i++)
                    foreach (GardenStand piece in _row.Dressing(i))
                        if (piece.gameObject.activeSelf) Assert.GreaterOrEqual(Distance(piece.Foot, spot), _settings.KeepClear - 1e-4, _defs[i].Id + " dressing stands on the " + fixture);
                foreach (GardenStand lamp in _row.Lamps)
                    if (lamp.gameObject.activeSelf) Assert.GreaterOrEqual(Distance(lamp.Foot, spot), _settings.LampKeepClear - 1e-4, "a lamp post stands on the " + fixture);
            }
            Assert.Greater(fixtures, 0, "the shop is always there to keep clear of");
        }

        static double Distance(Vector3 foot, GroundPoint spot) => System.Math.Sqrt((foot.x - spot.X) * (foot.x - spot.X) + (foot.z - spot.Z) * (foot.z - spot.Z));

        [Test]
        public void A_Curved_Path_And_A_Lamp_Post_Mark_Every_Path_Between_Two_Open_Stations()
        {
            var expected = new List<GroundPoint>();
            var bends = new List<GroundPoint>();
            var trodden = new List<GroundPoint>();
            int paths = 0;
            for (int p = 0; p < GardenStands.Paths.Length; p++)
            {
                StationPair pair = GardenStands.Paths[p];
                if (pair.From >= _defs.Count || pair.To >= _defs.Count) continue;
                paths++;
                Vector3 a = _row.Stand(pair.From).Foot, b = _row.Stand(pair.To).Foot;
                GroundPoint from = new GroundPoint(a.x, a.z), to = new GroundPoint(b.x, b.z);
                GroundPoint bend = GardenStands.Bend(from, to, _settings.PathBend, p);
                expected.Add(GardenStands.OnCurve(from, bend, to, 0.5d));
                bends.Add(new GroundPoint((a.x + b.x) / 2d, (a.z + b.z) / 2d));
                var line = new List<GroundPoint>();
                GardenStands.CurvePoints(from, bend, to, _settings.PathStep, line);
                trodden.AddRange(line);
            }
            int shown = 0;
            foreach (MeshRenderer ribbon in _row.Paths)
            {
                if (!ribbon.gameObject.activeSelf) continue;
                Mesh mesh = ribbon.GetComponent<MeshFilter>().sharedMesh;
                Vector3[] corners = mesh.vertices;
                Assert.Greater(corners.Length, 8, "a path is laid along a curve in many short steps");
                Vector3 middle = (corners[corners.Length / 2 - 1] + corners[corners.Length / 2]) / 2f;
                middle = ribbon.transform.TransformPoint(middle);
                Assert.AreEqual(expected[shown].X, middle.x, 0.15, "the path bends through its curve's middle");
                Assert.AreEqual(expected[shown].Z, middle.z, 0.15);
                Assert.Greater(Vector2.Distance(new Vector2(middle.x, middle.z), new Vector2((float)bends[shown].X, (float)bends[shown].Z)), 0.2f, "a curve, not the stiff straight strip");
                Assert.AreEqual(_settings.PathSpriteDepth, Vector3.Distance(corners[0], corners[1]), 1e-3, "the trodden band is " + _settings.PathWidth + " m wide");
                foreach (Vector3 corner in corners) Assert.AreEqual(GardenStand.PadLift * 0.5f, ribbon.transform.TransformPoint(corner).y, 1e-4, "the path lies flat on the lawn");
                Assert.AreSame(_settings.PathPiece.texture, ribbon.sharedMaterial.mainTexture, "design's DAT-05 path, repeated along the curve");
                Assert.Less(ribbon.sortingOrder, GardenStand.PadOrder, "under the bases, so a path runs out from under each station");
                shown++;
            }
            Assert.AreEqual(paths, shown);
            Assert.Greater(shown, 0);
            int lamps = 0;
            foreach (GardenStand lamp in _row.Lamps)
            {
                if (!lamp.gameObject.activeSelf) continue;
                lamps++;
                Assert.IsTrue(GardenStands.Range(StandRole.LampPost).Holds((lamp.Art.bounds.max.y - lamp.Foot.y) / _settings.RabbitMetres), "a lamp post is 1.4 rabbits");
                Assert.IsFalse(lamp.Touchable);
                Assert.AreEqual(lamp.Foot.x, lamp.Shadow.transform.position.x, 1e-4, "its shadow sits under the post");
                Assert.AreEqual(_settings.LampPostShadow, lamp.Shadow.bounds.size.x, 0.01f);
                Assert.Less(lamp.Shadow.bounds.min.z, lamp.Foot.z, "part of it shows in front of the foot");
                Assert.Greater(lamp.Shadow.bounds.max.z, lamp.Foot.z, "and the rest lies under the post");
                Assert.Less(lamp.Shadow.sortingOrder, GardenStand.PadOrder, "a lamp's shadow passes under a station base instead of darkening it");
                SpriteRenderer lit = lamp.transform.Find(GardenStandRow.LitName).GetComponent<SpriteRenderer>();
                Assert.AreSame(_settings.LampLit, lit.sprite, "the lit paper layer of DEN-01");
                Assert.AreEqual(lamp.Art.transform.localPosition, lit.transform.localPosition);
                Assert.AreEqual(lamp.Art.transform.localScale, lit.transform.localScale, "lies exactly over the lantern");
                SpriteRenderer pool = lamp.Flat.Find(GardenStandRow.PoolName).GetComponent<SpriteRenderer>();
                Assert.AreEqual(SceneOverlays.LanternPoolAlpha * _row.Night, pool.color.a, 1e-4, "the shared #185 pool strength");
                Assert.AreEqual(ColorUtility.ToHtmlStringRGB(_settings.LampPoolTint), "FFC866");
            }
            Assert.Greater(lamps, 0, "the full garden has lanterns along its paths");
            Assert.LessOrEqual(lamps, paths, "at most one lamp a path");
            foreach (GardenStand lamp in _row.Lamps)
            {
                if (!lamp.gameObject.activeSelf) continue;
                var at = new GroundPoint(lamp.Foot.x, lamp.Foot.z);
                Assert.IsTrue(Clear(at, _settings.LampKeepClear), "no lamp within the keep-clear of a station, the mortar, the shop or the tank");
                foreach (GroundPoint point in trodden)
                    Assert.GreaterOrEqual(Vector2.Distance(new Vector2(lamp.Foot.x, lamp.Foot.z), new Vector2((float)point.X, (float)point.Z)), _settings.PathWidth / 2f + GardenStandRow.PathRoom - 0.05f, "no lamp stands on a path");
                foreach (GardenStand other in _row.Lamps)
                    if (other != lamp && other.gameObject.activeSelf) Assert.GreaterOrEqual(Vector3.Distance(other.Foot, lamp.Foot), _settings.LampKeepClear - 1e-3f, "lamps keep apart");
                for (int i = 0; i < _defs.Count; i++)
                    foreach (GardenStand piece in _row.Dressing(i))
                        if (piece.gameObject.activeSelf) Assert.IsFalse(GardenStandRow.Hides(lamp.Foot, piece.Foot), "no lantern hangs in front of a mushroom or a flower box");
            }
            GameState fresh = GameState.NewGame(_defs);
            fresh.Plots = 2;
            _row.Refresh(_defs, fresh);
            foreach (MeshRenderer ribbon in _row.Paths) Assert.IsFalse(ribbon.gameObject.activeSelf, "no path runs to a station not built");
            foreach (GardenStand lamp in _row.Lamps) Assert.IsFalse(lamp.gameObject.activeSelf);
        }

        [Test]
        public void No_Dressing_Piece_Stands_Where_A_Station_Rabbit_Works()
        {
            for (int i = 0; i < _defs.Count; i++)
            {
                Vector2 spot = _settings.Station(_defs[i].Id).RabbitSpot;
                Vector3 rabbit = _row.Stand(i).Foot + new Vector3(spot.x, 0f, spot.y);
                foreach (GardenStand piece in _row.Dressing(i))
                    if (piece.gameObject.activeSelf)
                        Assert.GreaterOrEqual(Vector3.Distance(piece.Foot, rabbit), GardenStandRow.RabbitRoom - 1e-4f, _defs[i].Id + " keeps its rabbit clear of mushrooms and stones");
            }
        }

        [Test]
        public void The_Early_Garden_Of_Seven_Stations_Already_Has_A_Lit_Lamp_Clear_Of_Every_Station()
        {
            GameState early = GameState.NewGame(_defs);
            int[] levels = { 27, 12, 9, 4, 2, 0, 3 };
            early.Plots = levels.Length;
            for (int i = 0; i < levels.Length; i++) early.Levels[i] = levels[i];
            GardenGrid.Settle(_defs, early);
            _row.Refresh(_defs, early);
            _row.Light(1f);
            int lit = 0;
            foreach (GardenStand lamp in _row.Lamps)
            {
                if (!lamp.gameObject.activeSelf) continue;
                lit++;
                Assert.AreEqual(1f, lamp.transform.Find(GardenStandRow.LitName).GetComponent<SpriteRenderer>().color.a, 1e-4, "its paper is lit at night");
                for (int i = 0; i < _defs.Count; i++)
                    if (_row.Stand(i).gameObject.activeSelf)
                        Assert.GreaterOrEqual(Vector3.Distance(lamp.Foot, _row.Stand(i).Foot), _settings.LampKeepClear - 1e-3f, "no closer to " + _defs[i].Id + " than the keep-clear, so it never hides a working rabbit");
            }
            Assert.GreaterOrEqual(lit, 1, "the garden the preview seeds (five open stations, the milk tea counter, one plot waiting) has a lantern from the start");
        }

        [Test]
        public void Lamps_Light_At_Night_And_Fade_By_Day_And_The_Washes_Reach_Only_The_Ground()
        {
            _row.Light(1f);
            GardenStand lamp = null;
            foreach (GardenStand each in _row.Lamps) if (each.gameObject.activeSelf) lamp = each;
            Assert.IsNotNull(lamp);
            SpriteRenderer lit = lamp.transform.Find(GardenStandRow.LitName).GetComponent<SpriteRenderer>();
            Assert.AreEqual(1f, lit.color.a, 1e-4);
            _row.Light(0f);
            Assert.AreEqual(0f, lit.color.a, 1e-4, "no lit paper by day");
            Assert.AreEqual(0f, lamp.Flat.Find(GardenStandRow.PoolName).GetComponent<SpriteRenderer>().color.a, 1e-4);
            Color day = new Color(1f, 0.9f, 0.7f, 0.2f);
            _row.Wash(day, Color.clear);
            Color pad = SceneOverlays.Washed(_settings.PadTint, day);
            Assert.AreEqual(pad, _row.Stand(Leaves).Pad.color, "the base takes the day wash like the grass");
            Assert.AreEqual(Color.white, _row.Stand(Leaves).Art.color, "the standing station does not");
            _row.Refresh(_defs, _state);
            Assert.AreEqual(pad, _row.Stand(Leaves).Pad.color, "and keeps it through a refresh");
        }

        [Test]
        public void The_Mortar_Shop_And_Fish_Tank_Stand_On_Their_Tiles_At_Their_Table_Heights_Once_Unlocked()
        {
            GardenFixtures fixtures = _world.Fixtures;
            _state.GardenXp = Garden.XpForLevel(20);
            fixtures.Refresh(_state);
            foreach (GardenFixture fixture in new[] { GardenFixture.Mortar, GardenFixture.Shop, GardenFixture.Aquarium })
            {
                GardenStand stand = fixtures.Fixture(fixture);
                Assert.IsTrue(stand.gameObject.activeSelf, fixture.ToString());
                GroundPoint at = GardenFraming.Ground(GardenStands.FixtureTile(_state, fixture), Spec);
                Assert.AreEqual(at.X, stand.Foot.x, 1e-4, fixture.ToString());
                Assert.AreEqual(at.Z, stand.Foot.z, 1e-4, fixture.ToString());
                FixtureStand look = _settings.FixtureFor(fixture);
                double ratio = (stand.Art.bounds.max.y - stand.Foot.y) / _settings.RabbitMetres;
                Assert.IsTrue(GardenStands.Range(look.Role).Holds(ratio), fixture + " is " + ratio.ToString("0.00") + " rabbits as a " + look.Role);
                Assert.IsTrue(stand.Touchable, fixture + " can be tapped");
                Assert.IsTrue(stand.Shadow.enabled, fixture + " has its contact shadow");
            }
            Assert.AreEqual(StandRole.Mortar, _settings.FixtureFor(GardenFixture.Mortar).Role);
            Assert.AreEqual(StandRole.Aquarium, _settings.FixtureFor(GardenFixture.Aquarium).Role);
            Color dimmed = new Color(0.8f, 0.8f, 0.8f, 1f);
            Assert.AreEqual(dimmed, fixtures.Fixture(GardenFixture.Shop).Art.color, "art bible §12: the shop's light grey back panels do not shine like a rabbit until #131 redraws them");
            Assert.AreEqual(dimmed, fixtures.Fixture(GardenFixture.Mortar).Art.color, "nor the mortar's white lumps");
            Assert.AreEqual(Color.white, fixtures.Fixture(GardenFixture.Aquarium).Art.color);
            GameState fresh = GameState.NewGame(_defs);
            fixtures.Refresh(fresh);
            Assert.AreEqual(Pounding.Unlocked(fresh), fixtures.Fixture(GardenFixture.Mortar).gameObject.activeSelf);
            Assert.IsTrue(fixtures.Fixture(GardenFixture.Shop).gameObject.activeSelf, "the shop is there from the first day");
        }

        [Test]
        public void Tapping_The_Shop_Through_The_Physics_Raycaster_Names_The_Shop()
        {
            var heard = new List<GardenFixture>();
            _world.Fixtures.Tapped += heard.Add;
            _world.Fixtures.Refresh(_state);
            GardenStand shop = _world.Fixtures.Fixture(GardenFixture.Shop);
            _world.Rig.Frame(new GroundPoint(shop.Foot.x, shop.Foot.z), Spec.DefaultDistance);
            Physics.SyncTransforms();
            Vector2 at = _world.Rig.View.WorldToScreenPoint(shop.Art.bounds.center);
            GameObject hit = Press(at, out PointerEventData press);
            Assert.AreSame(shop.gameObject, hit);
            ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerUpHandler);
            press.pointerPress = hit;
            ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerClickHandler);
            CollectionAssert.AreEqual(new[] { GardenFixture.Shop }, heard);
        }

        [Test]
        public void Trees_Stand_On_The_Locked_Ground_Behind_The_Island_At_Tree_Height()
        {
            Assert.Greater(_world.Fixtures.Trees.Count, 2);
            foreach (GardenStand tree in _world.Fixtures.Trees)
            {
                if (!tree.gameObject.activeSelf) continue;
                Assert.AreEqual(_world.LockedLand.Top, tree.Foot.y, 1e-5, "on the dark ground below the island's edge");
                Assert.Greater(tree.Foot.z, _world.Shore.MaxZ, "behind the island, never on the open land");
                double ratio = (tree.Art.bounds.max.y - tree.Foot.y) / _settings.RabbitMetres;
                Assert.IsTrue(GardenStands.Range(StandRole.Tree).Holds(ratio), "a tree is " + ratio.ToString("0.00") + " rabbits");
                Assert.IsFalse(tree.Touchable);
            }
            _world.Grow(_state.Grid.Segments + 1);
            foreach (GardenStand tree in _world.Fixtures.Trees)
                if (tree.gameObject.activeSelf) Assert.Greater(tree.Foot.z, _world.Shore.MaxZ, "the row moves back when the island grows");
        }

        [Test]
        public void At_The_Default_Zoom_A_Working_Rabbit_Stands_As_Tall_As_The_Camera_Distance_Gives()
        {
            _world.Rig.Frame(new GroundPoint(_row.Stand(MilkTea).Foot.x, _row.Stand(MilkTea).Foot.z), Spec.DefaultDistance);
            Vector3 foot = _row.Rig(MilkTea).transform.position;
            float top = _world.Rig.View.WorldToScreenPoint(foot + Vector3.up * (float)_settings.RabbitMetres).y;
            float bottom = _world.Rig.View.WorldToScreenPoint(foot).y;
            double wanted = GardenFraming.ScreenPixels(_settings.RabbitMetres, Spec.DefaultDistance, 1920d, Spec);
            Assert.AreEqual(wanted, top - bottom, wanted * 0.1, "ADR-0008 validation: the measured rabbit within 10 % of the one number Q2 sets");
            Assert.GreaterOrEqual(wanted, 100d, "ADR-0007 item 8: never under 100 px at the default zoom");
            Bounds body = _row.Rig(MilkTea).Extent();
            Assert.AreEqual(_settings.RabbitMetres, body.size.y, _settings.RabbitMetres * 0.06, "the frame rabbit is one rabbit tall from its feet to its ears");
        }

        [Test]
        public void Billboards_Turn_Only_About_The_Vertical_Axis_To_Face_The_Camera()
        {
            float yaw = _world.Rig.View.transform.eulerAngles.y;
            for (int i = 0; i < _defs.Count; i++)
            {
                Transform stand = _row.Stand(i).transform;
                Assert.AreEqual(Vector3.up, stand.up, _defs[i].Id + " stands upright, not leaning back with the camera");
                Assert.AreEqual(yaw, stand.eulerAngles.y, 1e-3, _defs[i].Id);
                Vector3 facing = _world.Rig.View.transform.forward;
                facing.y = 0f;
                Assert.AreEqual(0f, stand.forward.y, 1e-5);
                Assert.AreEqual(1f, Vector3.Dot(stand.forward, facing.normalized), 1e-5, _defs[i].Id + " faces the way the camera looks");
            }
            Assert.AreEqual(TransparencySortMode.CustomAxis, _world.Rig.View.transparencySortMode);
            Assert.AreEqual(Garden25DWorld.DepthAxis, _world.Rig.View.transparencySortAxis);
        }

        [Test]
        public void The_Three_Sample_Stations_Set_Their_Work_On_Rabbit_B_And_The_Rest_Show_Their_Rabbit()
        {
            Assert.IsNull(_row.Rig(Teapot), "THO-11 already holds the rabbit at the tea station");
            Assert.IsTrue(_row.RabbitInClip(Teapot));
            Assert.IsFalse(_row.StillRabbit(Teapot).enabled);
            Assert.IsTrue(_row.Loop(Teapot).Playing, "the tea station plays its film");
            Assert.AreEqual(RabbitWork.TeaPicking, _row.Rig(Leaves).Work);
            Assert.AreEqual(RabbitWork.MilkTea, _row.Rig(MilkTea).Work);
            Assert.IsFalse(_row.Rig(MilkTea).Shadow.GetComponent<SpriteRenderer>().enabled, "the rig's own shadow gives way to the stand's contact shadow");
            for (int i = 0; i < _defs.Count; i++)
            {
                SpriteRenderer shadow = _row.RabbitShadow(i);
                Assert.IsTrue(shadow.gameObject.activeInHierarchy, _defs[i].Id);
                Assert.Less(Vector3.Angle(Vector3.down, shadow.transform.forward), 0.01f, _defs[i].Id + " rabbit shadow lies on the ground");
                Assert.AreEqual(GardenStand.FlatLift, shadow.transform.position.y, 1e-4, "just above the lawn, so it does not flicker in it");
                Assert.AreSame(_settings.ShadowSprite, shadow.sprite, "the soft Ink ellipse of #147, never black");
            }
            Assert.AreEqual(RabbitActor.WorkParameter, _settings.Rigs[0].Rig.Animator.runtimeAnimatorController is UnityEditor.Animations.AnimatorController controller ? controller.parameters[0].name : null);
            for (int i = 0; i < _defs.Count; i++)
            {
                if (i == Teapot || i == Leaves || i == MilkTea) continue;
                Assert.IsNull(_row.Rig(i), _defs[i].Id);
                Assert.AreSame(_catalog.RabbitArt(_state.Rabbits[i]), _row.StillRabbit(i).sprite, _defs[i].Id);
            }
        }

        [Test]
        public void A_Sample_Station_Worked_By_A_Breed_Without_A_Rig_Shows_That_Breed_And_Never_The_Rigged_One()
        {
            var coffee = new Rabbit { Id = 900, Station = MilkTea, Name = "Coffee", Kind = OtherBreed };
            Assert.AreEqual(OtherBreed, Rabbits.KindOf(coffee));
            _state.Rabbits[MilkTea].Station = -1;
            _state.Rabbits.Add(coffee);
            _row.Refresh(_defs, _state);
            Assert.IsNull(_row.Rig(MilkTea), "the rig is drawn for its own breed only");
            Assert.IsFalse(_row.RigsAt(MilkTea)[0].gameObject.activeSelf);
            Assert.IsTrue(_row.StillRabbit(MilkTea).enabled);
            Assert.AreSame(_catalog.RabbitArt(coffee), _row.StillRabbit(MilkTea).sprite, "the player's own rabbit, standing still: no work loop until its breed has a rig");
            var guest = new Rabbit { Id = 901, Station = Teapot, Name = "Guest", Kind = OtherBreed };
            _state.Rabbits[Teapot].Station = -1;
            _state.Rabbits.Add(guest);
            _row.Refresh(_defs, _state);
            Assert.IsFalse(_row.RabbitInClip(Teapot), "rabbit B's film never stands in for another breed");
            Assert.IsFalse(_row.Loop(Teapot).Playing);
            Assert.AreSame(_catalog.RabbitArt(guest), _row.StillRabbit(Teapot).sprite);
            guest.Station = -1;
            _state.Rabbits[Teapot].Station = Teapot;
            coffee.Station = -1;
            _state.Rabbits[MilkTea].Station = MilkTea;
            _row.Refresh(_defs, _state);
            Assert.IsTrue(_row.Rig(MilkTea).gameObject.activeSelf);
            Assert.AreEqual(1, _row.RigsAt(MilkTea).Count, "the same rig comes back, not a second copy");
            Assert.IsFalse(_row.StillRabbit(MilkTea).enabled);
        }

        [Test]
        public void The_Shipped_Breed_To_Rig_Table_Gives_Rabbit_B_To_Tho_Bong_Only_And_Never_A_Lop_Or_The_Moon_Rabbit()
        {
            var shipped = Resources.Load<GardenStandSettings>(Garden25DWorld.StandsPath);
            foreach (BreedRig rig in shipped.Rigs)
            {
                Assert.IsNotNull(rig.Rig);
                if (string.IsNullOrEmpty(rig.Kind)) continue;
                Assert.IsNotNull(RabbitKinds.Find(rig.Kind), "a mapped breed is a real breed");
                Assert.AreNotEqual("tho-trang", rig.Kind);
                Assert.AreNotEqual("tho-cup-kem", rig.Kind, "rabbit B has upright ears");
            }
            foreach (RabbitKind kind in RabbitKinds.All)
                if (shipped.RigFor(kind.Id) != null) Assert.AreEqual(1, System.Array.FindAll(shipped.Rigs, r => r.Kind == kind.Id).Length, kind.Id);
            Assert.IsNull(shipped.RigFor(null));
            Assert.IsNull(shipped.RigFor(""), "an empty kind maps to no rig");
            Assert.IsNotNull(shipped.RigFor("tho-bong"), "Thỏ Bông: PO's default, design's visual OK, owner not yet answered");
            Assert.IsNull(shipped.RigFor("tho-me"), "every other breed keeps its own sprite");
        }

        [Test]
        public void A_Station_Without_A_Rabbit_Shows_None_And_A_New_Rabbit_Appears_When_One_Is_Assigned()
        {
            _state.Rabbits[MilkTea].Station = -1;
            _state.Rabbits[2].Station = -1;
            _row.Refresh(_defs, _state);
            Assert.IsNull(_row.Rig(MilkTea));
            Assert.IsFalse(_row.RigsAt(MilkTea)[0].gameObject.activeSelf);
            Assert.IsFalse(_row.StillRabbit(2).gameObject.activeInHierarchy);
            _state.Rabbits[2].Station = MilkTea;
            _row.Refresh(_defs, _state);
            Assert.IsTrue(_row.Rig(MilkTea).gameObject.activeInHierarchy);
            _state.Rabbits[Teapot].Station = -1;
            _row.Refresh(_defs, _state);
            Assert.IsFalse(_row.RabbitInClip(Teapot));
            Assert.IsFalse(_row.Loop(Teapot).Clip.enabled, "with nobody at the stove the still TRAM-01 stands there");
            Assert.IsTrue(_row.Stand(Teapot).Art.enabled);
            _state.Rabbits[Teapot].Station = Teapot;
            _row.Refresh(_defs, _state);
            Assert.IsTrue(_row.RabbitInClip(Teapot));
            Assert.IsTrue(_row.Loop(Teapot).Clip.enabled, "rabbit B arrives inside THO-11");
        }

        [Test]
        public void Stations_Not_Shown_Or_Stored_Stand_Down_And_Land_Waiting_For_A_Plot_Shows_The_Sign()
        {
            GameState fresh = GameState.NewGame(_defs);
            fresh.Plots = 2;
            _row.Refresh(_defs, fresh);
            Assert.IsTrue(_row.Stand(0).gameObject.activeSelf);
            Assert.IsTrue(_row.Stand(1).gameObject.activeSelf);
            Assert.IsTrue(_row.Stand(2).gameObject.activeSelf);
            Assert.IsFalse(_row.Stand(3).gameObject.activeSelf);
            Assert.AreSame(_settings.Station(_defs[1].Id).Art, _row.Stand(1).Art.sprite, "the tea bush shows its 2.5D copy");
            Assert.AreEqual(_settings.UnbuiltTint, _row.Stand(1).Art.color);
            Assert.AreSame(_catalog.PlotSign, _row.Stand(2).Art.sprite);
            Assert.IsTrue(_state.Grid.Store(_defs[5].GridId));
            _row.Refresh(_defs, _state);
            Assert.IsFalse(_row.Stand(5).gameObject.activeSelf);
            Assert.AreEqual(Color.white, _row.Stand(1).Art.color);
        }

        [Test]
        public void A_Station_Hidden_And_Shown_Again_Sets_Its_Rabbit_To_Work_Again()
        {
            Assert.IsTrue(_state.Grid.Store(_defs[MilkTea].GridId));
            _row.Refresh(_defs, _state);
            Assert.IsFalse(_row.Stand(MilkTea).gameObject.activeSelf);
            _row.Rig(MilkTea).SetWork(RabbitWork.Idle);
            Assert.IsTrue(_state.Grid.TakeOut(_defs[MilkTea].GridId));
            _row.Refresh(_defs, _state);
            Assert.IsTrue(_row.Stand(MilkTea).gameObject.activeSelf);
            Assert.AreEqual(RabbitWork.MilkTea, _row.Rig(MilkTea).Work, "an Animator that was switched off forgets its parameters");
        }

        [Test]
        public void Every_Contact_Shadow_Sits_Mostly_Under_The_Feet_With_About_A_Third_Showing_In_Front_So_Nothing_Hovers()
        {
            Assert.AreEqual(0.35f, _settings.ShadowInFront, 1e-6, "art bible §10: about 35 % of the ellipse shows in front of the bottom pixel");
            for (int i = 0; i < _defs.Count; i++)
            {
                Vector3 foot = _row.Stand(i).Foot;
                Bounds shadow = _row.Stand(i).Shadow.bounds;
                Assert.AreEqual(foot.x, shadow.center.x, 1e-3, _defs[i].Id + " station shadow is centred across its feet");
                Assert.AreEqual(foot.z - shadow.size.z * _settings.ShadowInFront, shadow.min.z, 1e-3, _defs[i].Id + " station shadow reaches 35 % of its depth in front of the feet");
                Assert.Greater(shadow.max.z, foot.z, _defs[i].Id + " and the rest of it lies under the station, behind the bottom pixel");
                Vector3 rabbitFoot = _row.StillRabbit(i).transform.parent.position;
                Bounds rabbit = _row.RabbitShadow(i).bounds;
                Assert.AreEqual(rabbitFoot.z - rabbit.size.z * _settings.ShadowInFront, rabbit.min.z, 1e-3, _defs[i].Id + " rabbit shadow sits the same way under the middle of its feet");
            }
            foreach (GardenStand lamp in _row.Lamps)
            {
                if (!lamp.gameObject.activeSelf) continue;
                Bounds post = lamp.Shadow.bounds;
                Assert.AreEqual(lamp.Foot.z - post.size.z * _settings.ShadowInFront, post.min.z, 1e-3, "a lamp post's shadow too");
            }
        }

        [Test]
        public void On_A_Station_Base_The_Shadows_Together_Never_Cover_The_Base_More_Than_Half_Ink()
        {
            Texture2D ink = Readable(_settings.ShadowSprite);
            Assert.AreEqual(0.6f, ink.GetPixelBilinear(0.5f, 0.5f).a, 0.02f, "shadow_elip is ink at 60 % in its middle");
            var shadows = new List<SpriteRenderer>();
            foreach (SpriteRenderer each in _world.GetComponentsInChildren<SpriteRenderer>())
                if (each.enabled && each.sprite == _settings.ShadowSprite && each.sortingOrder > GardenStand.PadOrder) shadows.Add(each);
            foreach (GardenStand fixture in new[] { _world.Fixtures.Fixture(GardenFixture.Mortar), _world.Fixtures.Fixture(GardenFixture.Shop), _world.Fixtures.Fixture(GardenFixture.Aquarium) })
                Assert.Less(fixture.Shadow.sortingOrder, GardenStand.PadOrder, fixture.name + " casts its shadow on the grass under the bases, not over a station's base");
            int pads = 0;
            for (int i = 0; i < _defs.Count; i++)
            {
                SpriteRenderer pad = _row.Stand(i).Pad;
                if (!pad.enabled) continue;
                pads++;
                Bounds area = pad.bounds;
                for (int gx = 1; gx < 8; gx++)
                    for (int gz = 1; gz < 8; gz++)
                    {
                        var at = new Vector3(area.min.x + area.size.x * gx / 8f, 0f, area.min.z + area.size.z * gz / 8f);
                        float clear = 1f;
                        var over = new List<string>();
                        foreach (SpriteRenderer shadow in shadows)
                        {
                            Bounds b = shadow.bounds;
                            if (at.x < b.min.x || at.x > b.max.x || at.z < b.min.z || at.z > b.max.z) continue;
                            float alpha = ink.GetPixelBilinear((at.x - b.min.x) / b.size.x, (at.z - b.min.z) / b.size.z).a;
                            clear *= 1f - alpha * shadow.color.a;
                            over.Add(shadow.transform.parent.name + "/" + shadow.name + " a=" + shadow.color.a.ToString("0.00"));
                        }
                        Assert.GreaterOrEqual(clear, 0.5f, _defs[i].Id + " base at " + at + " is covered " + (1f - clear).ToString("0.00") + " by " + string.Join(", ", over) + "; art bible §10 allows the base mixed 50 % with ink at most");
                    }
            }
            Object.DestroyImmediate(ink);
            Assert.Greater(pads, 2);
        }

        static Texture2D Readable(Sprite sprite)
        {
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            image.LoadImage(System.IO.File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite)));
            return image;
        }

        [Test]
        public void A_Refresh_With_Nothing_Changed_Allocates_Nothing()
        {
            _row.Refresh(_defs, _state);
            Assert.That(() => new byte[64], UnityEngine.TestTools.Constraints.Is.AllocatingGCMemory(), "the check can see an allocation");
            Assert.That(() => _row.Refresh(_defs, _state), UnityEngine.TestTools.Constraints.ConstraintExtensions.AllocatingGCMemory(UnityEngine.TestTools.Constraints.Is.Not));
        }

        [Test]
        public void Tapping_A_Station_Through_The_Physics_Raycaster_Names_That_Station_And_Not_The_Ground_Under_It()
        {
            var heard = new List<int>();
            int tiles = 0;
            _row.StationTapped += heard.Add;
            _world.Ground.TileTapped += h => tiles++;
            foreach (int station in new[] { Teapot, Leaves, MilkTea, 2 })
            {
                _world.Rig.Frame(new GroundPoint(_row.Stand(station).Foot.x, _row.Stand(station).Foot.z), Spec.DefaultDistance);
                Physics.SyncTransforms();
                Vector2 at = _world.Rig.View.WorldToScreenPoint(_row.Stand(station).Art.bounds.center);
                GameObject hit = Press(at, out PointerEventData press);
                Assert.AreSame(_row.Stand(station).gameObject, hit, _defs[station].Id);
                ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerUpHandler);
                press.pointerPress = hit;
                ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerClickHandler);
            }
            CollectionAssert.AreEqual(new[] { Teapot, Leaves, MilkTea, 2 }, heard);
            Assert.AreEqual(0, tiles);
        }

        [Test]
        public void A_Drag_That_Starts_On_A_Station_Moves_The_Garden_And_Taps_Nothing()
        {
            int heard = 0;
            _row.StationTapped += i => heard++;
            Physics.SyncTransforms();
            Vector2 at = _world.Rig.View.WorldToScreenPoint(_row.Stand(Teapot).Art.bounds.center);
            GameObject hit = Press(at, out PointerEventData drag);
            Assert.AreSame(_row.Stand(Teapot).gameObject, hit);
            GroundPoint before = _world.Rig.Focus;
            ExecuteEvents.Execute(hit, drag, ExecuteEvents.pointerDownHandler);
            drag.position = at + new Vector2(-200f, 0f);
            ExecuteEvents.Execute(hit, drag, ExecuteEvents.dragHandler);
            ExecuteEvents.Execute(hit, drag, ExecuteEvents.pointerUpHandler);
            drag.pointerPress = hit;
            ExecuteEvents.Execute(hit, drag, ExecuteEvents.pointerClickHandler);
            Assert.Greater(_world.Rig.Focus.X, before.X, "dragging left moves the view right");
            Assert.AreEqual(0, heard);
        }

        [Test]
        public void A_Tap_On_Open_Ground_Beside_A_Station_Still_Names_The_Tile()
        {
            Hex? tapped = null;
            _world.Ground.TileTapped += h => tapped = h;
            Hex empty = new Hex(0, 3);
            Assert.IsNull(_state.Grid.OccupantAt(empty.Q, empty.R));
            GroundPoint g = GardenFraming.Ground(empty, Spec);
            _world.Rig.Frame(g, Spec.DefaultDistance);
            Physics.SyncTransforms();
            Vector2 at = _world.Rig.View.WorldToScreenPoint(new Vector3((float)g.X, 0f, (float)g.Z));
            GameObject hit = Press(at, out PointerEventData press);
            Assert.AreSame(_world.Ground.gameObject, hit);
            ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute(hit, press, ExecuteEvents.pointerClickHandler);
            Assert.AreEqual(empty, tapped);
        }

        bool Clear(GroundPoint at) => Clear(at, _settings.KeepClear);

        bool Clear(GroundPoint at, float clear)
        {
            for (int j = 0; j < _defs.Count; j++)
            {
                Vector3 foot = _row.Stand(j).Foot;
                double dx = at.X - foot.x, dz = at.Z - foot.z;
                if (dx * dx + dz * dz < clear * clear) return false;
            }
            return !NearFixture(at, clear);
        }

        bool NearFixture(GroundPoint at, float clear)
        {
            foreach (GardenFixture fixture in new[] { GardenFixture.Mortar, GardenFixture.Shop, GardenFixture.Aquarium })
            {
                if (!GardenStands.FixtureShown(_state, fixture)) continue;
                GroundPoint spot = GardenFraming.Ground(GardenStands.FixtureTile(_state, fixture), Spec);
                double dx = at.X - spot.X, dz = at.Z - spot.Z;
                if (dx * dx + dz * dz < clear * clear) return true;
            }
            return false;
        }

        GameObject Press(Vector2 at, out PointerEventData press)
        {
            press = new PointerEventData(null) { position = at, pressPosition = at };
            var hits = new List<RaycastResult>();
            _world.Rig.View.GetComponent<PhysicsRaycaster>().Raycast(press, hits);
            Assert.IsNotEmpty(hits);
            hits.Sort((a, b) => a.distance.CompareTo(b.distance));
            press.pointerCurrentRaycast = hits[0];
            return ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
        }
    }
}
