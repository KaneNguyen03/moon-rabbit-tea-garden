using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;
using Motion = VuonTra.Game.UI.Motion;
using L10n = VuonTra.Game.L10n;

namespace VuonTra.Core.Tests
{
    public class Garden25DLabelTests
    {
        GameCatalog _catalog;
        GardenStandSettings _settings;
        List<StationDef> _defs;
        GameState _state;
        GardenCameraSettings _camera;
        Garden25DWorld _world;
        GardenStandRow _row;
        RenderTexture _screen;
        bool _reduced;

        [SetUp]
        public void SetUp()
        {
            _reduced = Motion.Reduced;
            Motion.Reduced = true;
            _catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            _settings = Object.Instantiate(Resources.Load<GardenStandSettings>(Garden25DWorld.StandsPath));
            _defs = _catalog.BuildDefs();
            _state = GameState.NewGame(_defs);
            _state.Plots = _defs.Count;
            for (int i = 0; i < _defs.Count; i++) _state.Levels[i] = 1 + i;
            GardenGrid.Settle(_defs, _state);
            _state.Rabbits.Add(new Rabbit { Id = 100, Station = 0, Name = "R0" });
            _camera = ScriptableObject.CreateInstance<GardenCameraSettings>();
            _world = Garden25DWorld.Create(_state.Grid.Segments, _camera, null, null);
            _screen = new RenderTexture(1080, 1920, 24);
            _world.Rig.View.targetTexture = _screen;
            _row = _world.Raise(_catalog, _settings);
            _row.Refresh(_defs, _state);
            Canvas.ForceUpdateCanvases();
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

        void Zoom(double distance)
        {
            _world.Rig.Frame(_world.Rig.Focus, distance);
            Canvas.ForceUpdateCanvases();
        }

        List<StandLabel> Shown(out int texts)
        {
            var shown = new List<StandLabel>();
            texts = 0;
            for (int i = 0; i < _row.Count; i++)
            {
                StandLabel label = _row.Label(i);
                if (!label.gameObject.activeInHierarchy || (!label.PadShown && !label.LevelShown)) continue;
                shown.Add(label);
                texts += (label.PadShown ? 1 : 0) + (label.LevelShown ? 1 : 0);
            }
            return shown;
        }

        Rect ScreenRect(RectTransform plate)
        {
            var corners = new Vector3[4];
            plate.GetWorldCorners(corners);
            Camera view = _world.Rig.View;
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            foreach (Vector3 corner in corners)
            {
                Vector3 p = view.WorldToScreenPoint(corner);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        IEnumerable<RectTransform> Plates(StandLabel label)
        {
            if (label.PadShown) yield return (RectTransform)label.PadText.transform.parent;
            if (label.LevelShown) yield return (RectTransform)label.LevelText.transform.parent;
        }

        static readonly Color PillFill = Palette.Alpha(Palette.Mix(Palette.Ink, Palette.Night, 0.35f), 0.92f);

        static void AssertPill(RectTransform plate, Text text, Sprite round, string name)
        {
            Assert.AreEqual(56f, plate.rect.height, 1e-3, name + " is 56 canvas units tall");
            Assert.AreEqual(24, text.fontSize, name + " text is 24");
            Assert.AreEqual(FontStyle.Bold, text.fontStyle);
            Assert.AreEqual(Palette.Paper, text.color);
            Assert.AreEqual(text.preferredWidth + 2f * 18f, plate.rect.width, 0.5f, name + " hugs its text with 18 units either side");
            Image[] fills = plate.GetComponentsInChildren<Image>(true);
            Assert.AreEqual(3, fills.Length, name + " is a middle band and two half-circle caps");
            float covered = 0f;
            foreach (Image fill in fills)
            {
                Assert.AreEqual(PillFill, fill.color, name + " fill is Ink mixed with Night at alpha 0.92");
                Assert.IsFalse(fill.raycastTarget);
                if (fill.sprite == null)
                {
                    covered += fill.rectTransform.rect.width;
                    continue;
                }
                Assert.AreSame(round, fill.sprite, name + " caps are the round sprite");
                Assert.AreEqual(Image.Type.Filled, fill.type);
                Assert.AreEqual(Image.FillMethod.Horizontal, fill.fillMethod);
                Assert.AreEqual(0.5f, fill.fillAmount, 1e-6, name + " each cap shows half a circle, so caps and band never overlap and the alpha stays even");
                Assert.AreEqual(56f, fill.rectTransform.rect.height, 1e-3);
                Assert.AreEqual(56f, fill.rectTransform.rect.width, 1e-3);
                covered += 28f;
            }
            Assert.AreEqual(plate.rect.width, covered, 0.5f, name + " is fully rounded: the caps and the band cover its width exactly");
            Assert.IsNull(plate.GetComponentInChildren<Outline>(true), name + " has no outline");
            Assert.IsNull(plate.GetComponentInChildren<Shadow>(true));
        }

        [Test]
        public void Each_Label_Is_A_Fully_Rounded_Dark_Pill_With_Paper_Text()
        {
            Zoom(Spec.NearDistance);
            int pills = 0;
            foreach (StandLabel label in Shown(out _))
            {
                if (label.LevelShown)
                {
                    AssertPill((RectTransform)label.LevelText.transform.parent, label.LevelText, _catalog.Round, "Cấp N");
                    pills++;
                }
                if (label.PadShown)
                {
                    AssertPill((RectTransform)label.PadText.transform.parent, label.PadText, _catalog.Round, "Xếp thỏ +");
                    pills++;
                }
            }
            Assert.Greater(pills, 0);
        }

        Rect ArtRect(int station) => ScreenOf(_row.Stand(station).Art.bounds);

        bool HasRabbit(int station) => _row.Rig(station) != null && _row.Rig(station).gameObject.activeInHierarchy || _row.StillRabbit(station) != null && _row.StillRabbit(station).enabled && _row.StillRabbit(station).gameObject.activeInHierarchy;

        Rect RabbitRect(int station) => ScreenOf(_row.Rig(station) != null && _row.Rig(station).gameObject.activeInHierarchy ? _row.Rig(station).Extent() : _row.StillRabbit(station).bounds);

        Rect ScreenOf(Bounds b)
        {
            Camera view = _world.Rig.View;
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            for (int c = 0; c < 8; c++)
            {
                var corner = new Vector3((c & 1) == 0 ? b.min.x : b.max.x, (c & 2) == 0 ? b.min.y : b.max.y, (c & 4) == 0 ? b.min.z : b.max.z);
                Vector3 p = view.WorldToScreenPoint(corner);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        void AssertLabelsInsideAndClear(string where)
        {
            Camera view = _world.Rig.View;
            var screen = new Rect(0f, 0f, view.pixelWidth, view.pixelHeight);
            for (int i = 0; i < _row.Count; i++)
            {
                StandLabel label = _row.Label(i);
                if (!label.gameObject.activeInHierarchy) continue;
                foreach (RectTransform plate in Plates(label))
                {
                    Rect r = ScreenRect(plate);
                    Assert.IsTrue(screen.Contains(r.min) && screen.Contains(r.max), where + ": " + _defs[i].Id + " label " + r + " is cut by the screen edge " + screen);
                    if (HasRabbit(i)) Assert.IsFalse(r.Overlaps(RabbitRect(i)), where + ": " + _defs[i].Id + " label covers its own rabbit");
                    for (int j = 0; j < _row.Count; j++)
                    {
                        if (j == i || !_row.Stand(j).gameObject.activeInHierarchy) continue;
                        if (_row.Stand(j).Art.enabled) Assert.IsFalse(r.Overlaps(ArtRect(j)), where + ": " + _defs[i].Id + " label covers the picture of " + _defs[j].Id);
                        if (HasRabbit(j)) Assert.IsFalse(r.Overlaps(RabbitRect(j)), where + ": " + _defs[i].Id + " label covers the rabbit of " + _defs[j].Id);
                    }
                }
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void A_Shown_Label_Sits_Wholly_On_Screen_And_Never_Covers_Another_Stations_Picture(bool near)
        {
            Zoom(near ? Spec.NearDistance : Spec.DefaultDistance);
            AssertLabelsInsideAndClear(near ? "near" : "default");
        }

        [Test]
        public void Panning_The_Camera_Hides_A_Label_That_Reaches_The_Screen_Edge_And_Shows_It_Again_When_Panned_Back()
        {
            Zoom(Spec.NearDistance);
            int station = -1;
            for (int i = 0; i < _row.Count && station < 0; i++)
                if (_row.Label(i).LevelShown) station = i;
            Assert.GreaterOrEqual(station, 0, "a level label shows at the near zoom");
            Vector3 foot = _row.Stand(station).Foot;
            GroundPoint home = _world.Rig.Focus;
            _world.Rig.Frame(new GroundPoint(foot.x - 2.6d, home.Z), Spec.NearDistance);
            Canvas.ForceUpdateCanvases();
            AssertLabelsInsideAndClear("panned");
            Rect plate = ScreenRect((RectTransform)_row.Label(station).LevelText.transform.parent);
            Camera view = _world.Rig.View;
            Assert.IsTrue(plate.xMax > view.pixelWidth || !_row.Label(station).LevelShown, "the pan puts the label at the right edge, where it must hide");
            Assert.IsFalse(_row.Label(station).LevelShown, "moving the camera re-places the labels, with no Refresh from the game");
            _world.Rig.Frame(home, Spec.NearDistance);
            Canvas.ForceUpdateCanvases();
            Assert.IsTrue(_row.Label(station).LevelShown, "panned back, it shows again");
        }

        [Test]
        public void The_Three_Label_Tiers_Follow_The_Hashtag_135_Zoom_Thresholds()
        {
            Assert.AreEqual(LabelTier.Default, GardenFraming.TierOf(Spec.DefaultDistance, Spec));
            Assert.AreEqual(LabelTier.Near, GardenFraming.TierOf(Spec.NearDistance, Spec));
            Assert.AreEqual(LabelTier.Far, GardenFraming.TierOf(Spec.FarDistance, Spec));
            Assert.AreEqual(LabelTier.Near, GardenFraming.TierOf(GardenFraming.DistanceOf(CameraSpec.DetailZoom + 0.01d, Spec), Spec), "full labels from DetailZoom up, as in the 2D garden");
            Assert.AreEqual(LabelTier.Default, GardenFraming.TierOf(GardenFraming.DistanceOf(CameraSpec.DetailZoom - 0.01d, Spec), Spec));
            Zoom(Spec.NearDistance);
            Assert.AreEqual(LabelTier.Near, _row.Tier, "the camera tells the stations when it crosses a threshold");
            Zoom(Spec.FarDistance);
            Assert.AreEqual(LabelTier.Far, _row.Tier);
            Zoom(Spec.DefaultDistance);
            Assert.AreEqual(LabelTier.Default, _row.Tier);
        }

        [Test]
        public void At_The_Default_Zoom_At_Most_Four_Words_Show_And_Only_Stations_Waiting_For_A_Rabbit_Ask_For_One()
        {
            Zoom(Spec.DefaultDistance);
            List<StandLabel> shown = Shown(out int texts);
            Assert.Greater(texts, 0, "open stations without a rabbit ask for one");
            Assert.LessOrEqual(texts, GardenStands.LabelsAtDefault, "hud.md §7: at most four words in the world at the default zoom");
            foreach (StandLabel label in shown)
            {
                Assert.IsFalse(label.LevelShown, "Cấp N waits for the near zoom");
                Assert.IsTrue(label.PadShown);
                StringAssert.EndsWith("+", label.PadText.text);
            }
            Assert.IsFalse(_row.Label(0).PadShown, "the staffed station asks for nothing");
        }

        int LevelsInView(GameState state, out int inView)
        {
            Camera view = _world.Rig.View;
            var screen = new Rect(0f, 0f, view.pixelWidth, view.pixelHeight);
            inView = 0;
            int shown = 0;
            for (int i = 0; i < _row.Count; i++)
            {
                if (!_row.Stand(i).gameObject.activeSelf || state.Levels[i] <= 0 || !_row.Stand(i).Art.enabled) continue;
                Rect art = ArtRect(i);
                if (!screen.Contains(art.min) || !screen.Contains(art.max)) continue;
                inView++;
                if (_row.Label(i).LevelShown) shown++;
            }
            return shown;
        }

        [Test]
        public void In_The_Dense_Sixteen_Station_Garden_At_Least_Four_In_Five_Stations_In_View_Show_Their_Level_At_The_Near_Zoom()
        {
            Zoom(Spec.NearDistance);
            int shown = LevelsInView(_state, out int inView);
            Assert.Greater(inView, 2, "the near zoom shows several stations of the full garden");
            Assert.GreaterOrEqual(shown, Mathf.CeilToInt(0.8f * inView), shown + " of " + inView + " stations wholly in view show Cấp N; design asks for at least 80 %");
            foreach (StandLabel label in Shown(out _))
                if (label.LevelShown) StringAssert.Contains(L10n.T("station.level", 1).Split(' ')[0], label.LevelText.text);
        }

        [Test]
        public void In_An_Early_Garden_Every_Open_Station_Wholly_In_View_At_The_Near_Zoom_Shows_Its_Level()
        {
            GameState early = GameState.NewGame(_defs);
            early.Plots = 4;
            for (int i = 0; i < _defs.Count; i++) early.Levels[i] = i < 4 ? 2 + i + (i == 3 ? 2 : 0) : 0;
            GardenGrid.Settle(_defs, early);
            for (int i = 0; i < 4; i++) early.Rabbits.Add(new Rabbit { Id = 200 + i, Station = i, Name = "E" + i });
            _row.Refresh(_defs, early);
            Zoom(Spec.NearDistance);
            int shown = LevelsInView(early, out int inView);
            Assert.Greater(inView, 0, "the near zoom shows at least one open station of the early garden");
            Assert.AreEqual(inView, shown, shown + " of " + inView + " open stations wholly in view show Cấp N; a sparse early garden must not lose any");
            AssertLabelsInsideAndClear("early near");
        }

        [Test]
        public void At_The_Near_Zoom_The_Level_Pill_Sits_On_The_Front_Edge_Of_Its_Own_Base()
        {
            Zoom(Spec.NearDistance);
            int placed = 0;
            for (int i = 0; i < _row.Count; i++)
            {
                StandLabel label = _row.Label(i);
                if (!label.LevelShown) continue;
                SpriteRenderer pad = _row.Stand(i).Pad;
                Assert.IsTrue(pad.enabled, _defs[i].Id);
                var front = new Vector3(_row.Stand(i).Foot.x, pad.bounds.center.y, pad.bounds.min.z);
                Vector3 centre = ((RectTransform)label.LevelText.transform.parent).position;
                Vector3 down = -label.transform.up * (8f * StandLabel.UnitMetres(Spec));
                Assert.Less(Vector3.Distance(front + down, centre), 0.02f + Mathf.Abs(centre.x - front.x), _defs[i].Id + " level pill centre sits 8 units below the front edge of its base");
                Assert.Less(centre.y, (float)_row.Stand(i).Height * 0.5f, _defs[i].Id + " is no longer above the station");
                placed++;
            }
            Assert.Greater(placed, 0);
        }

        [Test]
        public void Zoomed_Far_No_Label_Shows_And_At_The_Default_Zoom_Labels_Still_Sit_Above_Their_Stations()
        {
            Zoom(Spec.DefaultDistance);
            foreach (StandLabel label in Shown(out _))
                Assert.Greater(label.transform.localPosition.y, 0.5f, "the default tier keeps the #135 place above the station");
            Zoom(Spec.FarDistance);
            Assert.AreEqual(0, Shown(out int far).Count);
            Assert.AreEqual(0, far, "zoomed out, the stations carry no labels");
            Zoom(Spec.DefaultDistance);
            foreach (StandLabel label in Shown(out _))
                Assert.Greater(label.transform.localPosition.y, 0.5f, "back at the default zoom the label returns above the station");
        }

        [TestCase(true)]
        [TestCase(false)]
        public void No_Two_Labels_Overlap_On_Screen(bool near)
        {
            Zoom(near ? Spec.NearDistance : Spec.DefaultDistance);
            var rects = new List<Rect>();
            foreach (StandLabel label in Shown(out _))
                foreach (RectTransform plate in Plates(label)) rects.Add(ScreenRect(plate));
            Assert.Greater(rects.Count, 0);
            for (int a = 0; a < rects.Count; a++)
                for (int b = a + 1; b < rects.Count; b++)
                    Assert.IsFalse(rects[a].Overlaps(rects[b]), "label " + a + " " + rects[a] + " overlaps label " + b + " " + rects[b]);
        }

        [Test]
        public void At_The_Default_Zoom_Label_Text_Is_At_Least_22_Canvas_Units_Tall_On_Screen()
        {
            Zoom(Spec.DefaultDistance);
            float units = (float)GardenFraming.CanvasHeight / _world.Rig.View.pixelHeight;
            int checkedLabels = 0;
            foreach (StandLabel label in Shown(out _))
                foreach (RectTransform plate in Plates(label))
                {
                    Rect onScreen = ScreenRect(plate);
                    float text = StandLabel.TextUnits * onScreen.height * units / StandLabel.PlateHeight;
                    Assert.GreaterOrEqual(text, 22f, plate.name + " text reads " + text.ToString("0.0") + " canvas units");
                    checkedLabels++;
                }
            Assert.Greater(checkedLabels, 0);
        }

        [Test]
        public void A_Label_Faces_The_Camera_And_Sits_Above_Its_Station_Taking_No_Taps()
        {
            for (int i = 0; i < _row.Count; i++)
            {
                StandLabel label = _row.Label(i);
                Assert.AreEqual(RenderMode.WorldSpace, label.Canvas.renderMode);
                Assert.Less(Vector3.Angle(label.transform.forward, _world.Rig.View.transform.forward), 0.5f, "the label plane faces the camera, so it is not squashed by the tilt");
                if (!_row.Stand(i).gameObject.activeSelf || _row.Stand(i).Height <= 0d) continue;
                Assert.GreaterOrEqual(label.transform.position.y, (float)_row.Stand(i).Height, "above the art, not over it");
                Assert.IsFalse(label.PadText.raycastTarget);
                Assert.IsNull(label.GetComponent<UnityEngine.UI.GraphicRaycaster>(), "a tap goes through to the station");
            }
        }

        [Test]
        public void A_Refresh_With_Nothing_Changed_Allocates_Nothing_With_Labels_Up()
        {
            Zoom(Spec.NearDistance);
            _row.Refresh(_defs, _state);
            Assert.That(() => _row.Refresh(_defs, _state), UnityEngine.TestTools.Constraints.ConstraintExtensions.AllocatingGCMemory(UnityEngine.TestTools.Constraints.Is.Not));
        }
    }
}
