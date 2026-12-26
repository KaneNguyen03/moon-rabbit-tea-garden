using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.Core.Tests
{
    public class GardenLightScreenTests
    {
        GameObject root;
        GameRunner runner;
        GardenScreen screen;
        GameCatalog catalog;
        bool raining;

        [SetUp]
        public void SetUp()
        {
            L10n.SetLocale("vi");
            catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            root = new GameObject("Game");
            var cam = new GameObject("Cam", typeof(Camera));
            cam.transform.SetParent(root.transform);
            runner = root.AddComponent<GameRunner>();
            runner.Catalog = catalog;
            runner.Init(GameState.NewGame(catalog.BuildDefs()));
            runner.State.IntrosSeen.UnionWith(Intros.All);
            runner.State.IntrosTried.UnionWith(Intros.All);
            screen = root.AddComponent<GardenScreen>();
            screen.Runner = runner;
            screen.Cam = cam.GetComponent<Camera>();
            raining = false;
            screen.Raining = () => raining;
            screen.Build();
            screen.Shell.StartGame();
            Motion.SetReduced(true);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Motion.SetReduced(false);
            Sfx.SetRain(false);
        }

        RectTransform Canvas => (RectTransform)root.transform.Find("Canvas");

        List<string> OverlaysAt(double hour, bool rain)
        {
            screen.ClockHours = () => hour;
            raining = rain;
            screen.Refresh();
            screen.Advance(0.1f);
            return SceneOverlays.Over(Canvas, Canvas.Find("Garden"), Canvas.Find("Hud")).Select(g => g.name).ToList();
        }

        [TestCase(22.0, false)]
        [TestCase(22.0, true)]
        [TestCase(13.0, false)]
        [TestCase(13.0, true)]
        [TestCase(18.0, false)]
        [TestCase(6.0, true)]
        public void No_More_Than_Two_Layers_Lie_Over_The_Whole_Garden(double hour, bool rain)
        {
            List<string> over = OverlaysAt(hour, rain);
            Assert.LessOrEqual(over.Count, SceneOverlays.Budget, string.Join(", ", over));
            CollectionAssert.IsSubsetOf(over, new[] { "Vignette", "PaperGrain" }, "only the vignette and the paper's grain");
        }

        [Test]
        public void The_Night_Garden_Has_Its_Vignette_And_Grain_And_Nothing_Else()
        {
            List<string> over = OverlaysAt(22.0, false);
            CollectionAssert.AreEquivalent(new[] { "Vignette", "PaperGrain" }, over);
            Assert.IsNull(Canvas.Find("MoonGlow"), "the moon's glow is painted into the vignette");
        }

        [Test]
        public void The_Washes_Of_The_Hour_And_The_Rain_Lie_On_The_Grass_Under_Everything_That_Stands()
        {
            OverlaysAt(13.0, true);
            int garden = Canvas.Find("Garden").GetSiblingIndex();
            Image daylight = Canvas.Find("Daylight").GetComponent<Image>();
            Image rain = Canvas.Find("RainTint").GetComponent<Image>();
            Assert.Greater(daylight.color.a, 0f);
            Assert.Greater(screen.RainTintAlpha, 0f);
            Assert.Greater(daylight.transform.GetSiblingIndex(), Canvas.Find("Ground").GetSiblingIndex());
            Assert.Less(daylight.transform.GetSiblingIndex(), garden);
            Assert.Less(rain.transform.GetSiblingIndex(), garden);
            Assert.IsFalse(daylight.raycastTarget);
            Assert.IsFalse(rain.raycastTarget);

            OverlaysAt(22.0, false);
            Assert.IsFalse(rain.gameObject.activeSelf, "dry: no rain colour");
            Assert.IsFalse(daylight.enabled, "night: no wash at all");
        }

        [Test]
        public void The_Grass_Is_The_Art_Bible_Green_With_The_Painted_Tile_Laid_Softly_Over_It()
        {
            Transform ground = Canvas.Find("Ground");
            Assert.AreEqual(Palette.Grass, ground.GetComponent<Image>().color);
            RawImage tile = ground.Find("Tile").GetComponent<RawImage>();
            Assert.AreSame(catalog.BgGrass, tile.texture);
            Assert.AreEqual(SceneOverlays.GrassTileStrength, tile.color.a, 1e-6f);
        }

        [Test]
        public void Every_Lantern_Pours_A_Warm_Pool_Of_Light_On_The_Grass_Below_What_Stands()
        {
            OverlaysAt(22.0, false);
            Transform world = Canvas.Find("Garden/Content");
            var pools = world.GetComponentsInChildren<Image>(false).Where(i => i.name == "LanternPool").ToList();
            var standing = world.GetComponentsInChildren<Image>(false)
                .Where(i => (i.transform.parent == world && (i.name == "Lantern" || i.name == "Rim Lantern")) || i.name == "StoneLantern").ToList();
            int lanterns = standing.Count;
            Assert.Greater(lanterns, 0);
            Assert.AreEqual(lanterns, pools.Count, "one pool for every lantern");
            foreach (Image pool in pools)
            {
                int firstStanding = standing.Where(i => i.transform.parent == pool.transform.parent).Min(i => i.transform.GetSiblingIndex());
                Assert.AreEqual(Palette.Alpha(Palette.Lantern, SceneOverlays.LanternPoolAlpha), pool.color);
                Assert.Less(pool.transform.GetSiblingIndex(), firstStanding, "flat on the grass, under every lantern");
                Assert.IsFalse(pool.raycastTarget);
                Assert.Greater(pool.rectTransform.sizeDelta.x, pool.rectTransform.sizeDelta.y, "lies flat");
            }
        }

        [Test]
        public void Every_Stone_Lantern_Of_The_Forest_Rim_Stands_In_Its_Own_Pool_Of_Light()
        {
            OverlaysAt(22.0, false);
            Transform world = Canvas.Find("Garden/Content");
            var rim = world.GetComponentsInChildren<Image>(true).Where(i => i.transform.parent == world && i.name == "Rim Lantern").ToList();
            var pools = world.GetComponentsInChildren<Image>(true).Where(i => i.name == "LanternPool").ToList();
            Assert.Greater(rim.Count, 0, "the rim has stone lanterns");
            foreach (Image lantern in rim)
            {
                Vector2 foot = lantern.rectTransform.anchoredPosition;
                Image pool = pools.FirstOrDefault(p => Vector2.Distance(p.rectTransform.anchoredPosition, foot) < 1f);
                Assert.IsNotNull(pool, "a pool at the foot of the rim lantern at " + foot);
                Assert.AreEqual(300f, pool.rectTransform.sizeDelta.x, 1e-3f, "the size of the other stone lanterns' pools");
                Assert.AreEqual(SceneOverlays.LanternPoolAlpha * lantern.color.a, pool.color.a, 1e-4f, "it fades with its lantern");
                Assert.AreEqual(lantern.gameObject.activeSelf, pool.gameObject.activeSelf, "the pool shows only with its lantern");
            }
        }

        [Test]
        public void Every_Stone_Lantern_Of_The_Lawns_Edge_Stands_In_A_Cluster_In_Its_Own_Pool_Of_Light()
        {
            OverlaysAt(22.0, false);
            Transform world = Canvas.Find("Garden/Content");
            var lanterns = world.Find("Stone Lanterns").GetComponentsInChildren<Image>(true).Where(i => i.name == "StoneLantern").ToList();
            Assert.Greater(lanterns.Count, 0, "the lawn's edge has stone lanterns");
            foreach (Image lantern in lanterns)
            {
                Vector2 foot = lantern.rectTransform.anchoredPosition;
                Image pool = lantern.transform.parent.GetComponentsInChildren<Image>(true).FirstOrDefault(p => p.name == "LanternPool" && Vector2.Distance(p.rectTransform.anchoredPosition, foot) < 1f);
                Assert.IsNotNull(pool, "a pool at the foot of the stone lantern at " + foot);
                Assert.AreEqual(300f, pool.rectTransform.sizeDelta.x, 1e-3f, "the size the stone lanterns' pools always had");
                Assert.AreEqual(SceneOverlays.LanternPoolAlpha, pool.color.a, 1e-4f);
            }
        }

        List<Image> Named(string name) => Canvas.Find("Garden/Content").GetComponentsInChildren<Image>(true).Where(i => i.name == name).ToList();

        List<KeyValuePair<Image, float>> LitPools()
        {
            Transform world = Canvas.Find("Garden/Content");
            var rim = world.GetComponentsInChildren<Image>(true).Where(i => i.transform.parent == world && i.name == "Rim Lantern").ToList();
            var lit = new List<KeyValuePair<Image, float>>();
            foreach (Image pool in Named("LanternPool"))
            {
                Vector2 at = pool.rectTransform.anchoredPosition;
                Image lantern = rim.FirstOrDefault(l => Vector2.Distance(l.rectTransform.anchoredPosition, at) < 1f);
                float shown = lantern != null ? lantern.color.a : 1f;
                if (shown > 0.01f) lit.Add(new KeyValuePair<Image, float>(pool, pool.color.a / (SceneOverlays.LanternPoolAlpha * shown)));
            }
            return lit;
        }

        List<float> PoolLevels() => LitPools().Select(p => p.Value).ToList();

        [TestCase(12.0)]
        [TestCase(17.0)]
        [TestCase(19.0)]
        [TestCase(6.0)]
        public void Every_Lamp_Glows_And_Pools_As_Brightly_As_The_Hour_Asks(double hour)
        {
            OverlaysAt(hour, false);
            List<float> glows = Named("LanternGlow").Select(g => g.color.a / GardenScreen.LanternGlowAlpha).ToList();
            List<float> pools = PoolLevels();
            Assert.Greater(glows.Count, 0);
            Assert.Greater(pools.Count, glows.Count, "stone lamps pool light too");
            int lamps = Named("LanternPool").Count;
            float low = Enumerable.Range(0, lamps).Min(k => (float)Daylight.LampAt(hour, k));
            float high = Enumerable.Range(0, lamps).Max(k => (float)Daylight.LampAt(hour, k));
            foreach (float level in glows.Concat(pools))
            {
                Assert.GreaterOrEqual(level, low - 1e-3f, "at " + hour);
                Assert.LessOrEqual(level, high + 1e-3f, "at " + hour);
            }
            foreach (float glow in glows)
                Assert.IsTrue(pools.Any(p => Mathf.Abs(p - glow) < 1e-3f), "a lantern's glow and its pool burn alike: " + glow);
            if (hour == 12.0) Assert.AreEqual((float)Daylight.LampLow, high, 1e-6f, "by day every lamp burns low but stays lit");
            if (hour == 19.0) Assert.AreEqual(1f, low, 1e-6f, "by night every lamp burns full");
            if (hour == 17.0 || hour == 6.0) Assert.Greater(glows.Concat(pools).Distinct().Count(), 1, "the lamps light one by one");
        }

        [TestCase(12.0, 0.875f)]
        [TestCase(17.0, 0f)]
        [TestCase(19.0, 1.1f)]
        public void Every_Pool_Spreads_On_The_Grass_As_Its_Lamp_Brightens_Without_Growing_Brighter_Than_The_Bible_Allows(double hour, float everywhere)
        {
            OverlaysAt(hour, false);
            List<KeyValuePair<Image, float>> lit = LitPools();
            Assert.Greater(lit.Count, 0);
            foreach (KeyValuePair<Image, float> pool in lit)
            {
                float spread = (float)Daylight.LampPoolScale(pool.Value);
                Assert.AreEqual(spread, pool.Key.rectTransform.localScale.x, 1e-3f, "the pool spreads with its lamp at " + hour);
                Assert.AreEqual(spread, pool.Key.rectTransform.localScale.y, 1e-3f, "and keeps its shape");
                if (everywhere > 0f) Assert.AreEqual(everywhere, spread, 1e-3f);
                Assert.LessOrEqual(pool.Value, 1f + 1e-4f, "never past the pool's own alpha");
            }
        }

        [Test]
        public void Under_Reduced_Motion_The_Lamps_Keep_The_Hours_Brightness_And_Only_The_Flicker_Goes()
        {
            OverlaysAt(17.0, false);
            Image glow = Named("LanternGlow")[0];
            float steady = glow.color.a;
            List<float> pools = Named("LanternPool").Select(p => p.color.a).ToList();
            Assert.Less(steady, GardenScreen.LanternGlowAlpha, "at five the lamp is not yet full");
            Assert.Greater(steady, (float)Daylight.LampLow * GardenScreen.LanternGlowAlpha, "but brighter than by day");
            screen.Advance(0.3f);
            Assert.AreEqual(steady, glow.color.a, 1e-6f, "still: no flicker");

            Motion.SetReduced(false);
            float least = 1f, most = 0f;
            for (int k = 0; k < 60; k++)
            {
                screen.Advance(0.1f);
                least = Mathf.Min(least, glow.color.a);
                most = Mathf.Max(most, glow.color.a);
            }
            Assert.Greater(most - least, 0.01f, "with motion the lamp flickers");
            Assert.LessOrEqual(most, steady + 1e-4f, "around the hour's brightness");
            Assert.GreaterOrEqual(least, 0.7f * steady);
            CollectionAssert.AreEqual(pools, Named("LanternPool").Select(p => p.color.a).ToList(), "the pools on the grass never flicker");

            Motion.SetReduced(true);
            screen.Advance(0.1f);
            Assert.AreEqual(steady, glow.color.a, 1e-6f);
        }

        List<Image> FlatGround()
        {
            Transform world = Canvas.Find("Garden/Content");
            return world.GetComponentsInChildren<Image>(true).Where(i =>
                (i.transform.parent == world && (i.name == "Path" || i.name == "Stone" || i.name == "Flagstone"))
                || (i.name == "Dash" && i.transform.parent.name.StartsWith("Ring "))
                || i.transform.parent.name.StartsWith("Segment Mist ")).ToList();
        }

        static float Saturation(Color c)
        {
            Color.RGBToHSV(c, out _, out float s, out _);
            return s;
        }

        [TestCase(7.0)]
        [TestCase(10.5)]
        [TestCase(13.0)]
        [TestCase(16.9)]
        public void Daytime_Rain_Is_A_Thin_Wash_Of_Night_And_Grass_That_Leaves_The_Grass_As_Green_As_A_Clear_Day(double hour)
        {
            OverlaysAt(hour, false);
            Image daylight = Canvas.Find("Daylight").GetComponent<Image>();
            Color day = daylight.enabled ? daylight.color : Color.clear;
            Color grass = Canvas.Find("Ground").GetComponent<Image>().color;

            OverlaysAt(hour, true);
            Assert.AreEqual(1f, screen.RainLevel, "full rain");
            Color rain = Canvas.Find("RainTint").GetComponent<Image>().color;
            Color want = Palette.Mix(Palette.Night, Palette.Grass, 0.5f);
            Assert.LessOrEqual(screen.RainTintAlpha, 0.10f + 1e-6f, "a thin wash by day");
            Assert.Greater(screen.RainTintAlpha, 0.05f, "but still a wash");
            Assert.AreEqual(want.r, rain.r, 1e-4f, "half Night, half Grass");
            Assert.AreEqual(want.g, rain.g, 1e-4f, "half Night, half Grass");
            Assert.AreEqual(want.b, rain.b, 1e-4f, "half Night, half Grass");

            Color clear = SceneOverlays.Washed(grass, day);
            Color wet = SceneOverlays.Washed(clear, rain);
            float dry = Saturation(clear);
            Assert.AreEqual(dry, Saturation(wet), 0.15f * dry, "the grass in rain keeps its saturation within 15 % of the clear day's");
            Assert.LessOrEqual(wet.grayscale, clear.grayscale, "and is no brighter than the clear day");
        }

        static readonly Color DawnSky = Palette.Mix(Palette.Blush, new Color(0.62f, 0.77f, 1f), 0.5f);

        Color DaylightWashAt(double hour)
        {
            OverlaysAt(hour, false);
            Image daylight = Canvas.Find("Daylight").GetComponent<Image>();
            return daylight.enabled ? daylight.color : Color.clear;
        }

        static void AssertTint(Color want, Color got, string what)
        {
            Assert.AreEqual(want.r, got.r, 1e-4f, what);
            Assert.AreEqual(want.g, got.g, 1e-4f, what);
            Assert.AreEqual(want.b, got.b, 1e-4f, what);
        }

        [TestCase(7.0)]
        [TestCase(10.5)]
        [TestCase(13.0)]
        [TestCase(16.9)]
        public void By_Day_The_Light_Is_A_Faint_Lantern_Wash_That_Keeps_The_Grass_Green_And_A_Little_Lifted(double hour)
        {
            Color wash = DaylightWashAt(hour);
            AssertTint(Palette.Lantern, wash, "lantern light, no white mixed in");
            Assert.AreEqual(0.03f, wash.a, 1e-4f);

            Color grass = Canvas.Find("Ground").GetComponent<Image>().color;
            Color lit = SceneOverlays.Washed(grass, wash);
            Assert.GreaterOrEqual(Saturation(lit), 0.70f * Saturation(Palette.Grass), "the lit grass keeps 70 % of the art bible green's saturation");
            Color.RGBToHSV(lit, out _, out _, out float v);
            Color.RGBToHSV(Palette.Grass, out _, out _, out float green);
            Assert.GreaterOrEqual(v, 0.98f * green, "no darker than the art bible green");
            Assert.LessOrEqual(v, 1.20f * green, "and at most a fifth brighter");
        }

        static float Hue(Color c)
        {
            Color.RGBToHSV(c, out float h, out _, out _);
            return h * 360f;
        }

        Color LitGrassAt(double hour)
        {
            Color wash = DaylightWashAt(hour);
            return SceneOverlays.Washed(Canvas.Find("Ground").GetComponent<Image>().color, wash);
        }

        const double ClearDay = 10.5, DuskPeak = 17.0, DawnPeak = 7.0 - 1e-6;

        [TestCase(17.0, 1f)]
        [TestCase(18.0, 0.5f)]
        [TestCase(18.75, 0.125f)]
        public void At_Dusk_The_Light_Is_Carrot_At_Most_0_06_And_Fades_Into_The_Night(double hour, float lift)
        {
            Color wash = DaylightWashAt(hour);
            AssertTint(Palette.Carrot, wash, "carrot light");
            Assert.AreEqual(0.06f * lift, wash.a, 1e-3f);
            Assert.GreaterOrEqual(Saturation(LitGrassAt(hour)), 0.50f * Saturation(Palette.Grass), "the grass keeps half the art bible green's saturation");
        }

        [TestCase(7.0 - 1e-6, 1f)]
        [TestCase(6.0, 0.5f)]
        [TestCase(5.25, 0.125f)]
        public void At_Dawn_The_Light_Is_Rose_And_Blue_At_Most_0_08(double hour, float lift)
        {
            Color wash = DaylightWashAt(hour);
            AssertTint(DawnSky, wash, "rose and pale blue");
            Assert.AreEqual(0.08f * lift, wash.a, 1e-3f);
            Assert.GreaterOrEqual(Saturation(LitGrassAt(hour)), 0.50f * Saturation(Palette.Grass), "the grass keeps half the art bible green's saturation");
        }

        [Test]
        public void At_Five_In_The_Evening_The_Grass_Turns_At_Least_Six_Degrees_Toward_Orange()
        {
            float day = Hue(LitGrassAt(ClearDay));
            float dusk = Hue(LitGrassAt(DuskPeak));
            Assert.GreaterOrEqual(day - dusk, 6f, "dusk grass hue " + dusk + " against the clear day's " + day);
        }

        [Test]
        public void Just_Before_Seven_In_The_Morning_The_Grass_Turns_At_Least_Six_Degrees_Toward_Rose_And_Pale_Blue()
        {
            float day = Hue(LitGrassAt(ClearDay));
            float dawn = Hue(LitGrassAt(DawnPeak));
            Assert.GreaterOrEqual(dawn - day, 6f, "dawn grass hue " + dawn + " against the clear day's " + day);
        }

        [Test]
        public void Night_Rain_Keeps_Its_Deep_Blue_Wash()
        {
            OverlaysAt(22.0, true);
            Color rain = Canvas.Find("RainTint").GetComponent<Image>().color;
            Assert.AreEqual(0.22f, screen.RainTintAlpha, 1e-4f);
            Assert.AreEqual(0.16f, rain.r, 1e-4f);
            Assert.AreEqual(0.23f, rain.g, 1e-4f);
            Assert.AreEqual(0.38f, rain.b, 1e-4f);
        }

        [TestCase(13.0, false)]
        [TestCase(13.0, true)]
        [TestCase(18.0, false)]
        [TestCase(6.0, true)]
        [TestCase(22.0, true)]
        public void Paths_And_All_Flat_Ground_Take_The_Same_Washes_As_The_Grass(double hour, bool rain)
        {
            OverlaysAt(22.0, false);
            List<Image> flat = FlatGround();
            foreach (string kind in new[] { "Path", "Stone", "Flagstone", "Dash", "Veil" })
                Assert.Greater(flat.Count(i => i.name == kind), 0, "the garden has " + kind);
            List<Color> night = flat.Select(i => i.color).ToList();

            OverlaysAt(hour, rain);
            Image daylight = Canvas.Find("Daylight").GetComponent<Image>();
            Image tint = Canvas.Find("RainTint").GetComponent<Image>();
            Color day = daylight.enabled ? daylight.color : Color.clear;
            Color wet = tint.gameObject.activeSelf ? tint.color : Color.clear;
            Assert.Greater(day.a + wet.a, 0f, "a wash lies on the grass");
            for (int i = 0; i < flat.Count; i++)
            {
                Color want = SceneOverlays.Washed(SceneOverlays.Washed(night[i], day), wet);
                Color got = flat[i].color;
                string what = flat[i].name + " " + i;
                Assert.AreEqual(want.r, got.r, 1e-4f, what);
                Assert.AreEqual(want.g, got.g, 1e-4f, what);
                Assert.AreEqual(want.b, got.b, 1e-4f, what);
                Assert.AreEqual(night[i].a, got.a, 1e-6f, what);
            }

            OverlaysAt(22.0, false);
            for (int i = 0; i < flat.Count; i++)
                Assert.AreEqual(night[i], flat[i].color, flat[i].name + " " + i + " is its own colour again at night");
        }

        static bool SameOnScreen(Color a, Color b)
        {
            Color32 x = a, y = b;
            return x.r == y.r && x.g == y.g && x.b == y.b && x.a == y.a;
        }

        [TestCase(17.5)]
        [TestCase(6.0)]
        public void While_The_Hour_Moves_The_Paths_Are_Recoloured_Only_When_The_Wash_On_Screen_Changes(double start)
        {
            Image daylight = Canvas.Find("Daylight").GetComponent<Image>();
            List<Image> flat = FlatGround();
            bool still = false;
            for (double hour = start; hour < start + 0.05 && !still; hour += 10.0 / 3600.0)
            {
                OverlaysAt(hour, false);
                Color shown = daylight.color;
                int washes = screen.FlatGroundWashes;
                List<Color> tones = flat.Select(i => i.color).ToList();
                OverlaysAt(hour + 1.0 / 3600.0, false);
                if (shown.a == daylight.color.a || !SameOnScreen(shown, daylight.color)) continue;
                still = true;
                Assert.AreEqual(washes, screen.FlatGroundWashes, "a second later the wash moved, but not by a step the screen shows: nothing is recoloured");
                for (int i = 0; i < flat.Count; i++) Assert.AreEqual(tones[i], flat[i].color, flat[i].name + " " + i);
            }
            Assert.IsTrue(still, "found a second in which the wash moved by less than one step on screen");

            int before = screen.FlatGroundWashes;
            Color path = flat.First(i => i.name == "Path").color;
            OverlaysAt(start + 0.5, false);
            Assert.AreEqual(before + 1, screen.FlatGroundWashes, "half an hour on, the wash on screen has changed: one recolour");
            Assert.AreNotEqual(path, flat.First(i => i.name == "Path").color);
            int washed = screen.FlatGroundWashes;
            screen.Refresh();
            screen.Advance(0.1f);
            Assert.AreEqual(washed, screen.FlatGroundWashes, "the same hour again: nothing to redo");
        }

        [Test]
        public void A_Wash_Over_A_Piece_Of_Ground_Is_The_Wash_Over_The_Grass()
        {
            Color earth = new Color(0.3f, 0.35f, 0.25f, 1f), wash = new Color(0.9f, 0.85f, 0.7f, 0.2f);
            Assert.AreEqual(earth, SceneOverlays.Washed(earth, Color.clear));
            Color washed = SceneOverlays.Washed(earth, wash);
            Assert.Greater(washed.grayscale, earth.grayscale, "a pale wash lifts the earth");
            Assert.AreEqual(1f, washed.a);
            Color half = SceneOverlays.Washed(Palette.Alpha(earth, 0.5f), wash);
            Assert.AreEqual(0.5f, half.a, "the piece keeps its own alpha");
            Assert.AreEqual(washed.r, half.r, 1e-6f);
            Color linear = Palette.Mix(earth.linear, wash.linear, wash.a);
            Assert.AreEqual(linear.g, washed.linear.g, 1e-4f, "blended in linear light, as the screen blends the wash over the grass");
        }

        [Test]
        public void The_Vignette_Is_Soft_Night_Blue_And_Never_Darkens_The_Middle()
        {
            Assert.LessOrEqual(SceneOverlays.VignetteStrength, 0.25f);
            Assert.GreaterOrEqual(SceneOverlays.VignetteStrength, 0.15f);
            Texture2D vignette = catalog.BgVignette;
            Assert.IsNotNull(vignette);
            Assert.Less(vignette.width, vignette.height, "drawn for the portrait screen");
            string path = AssetDatabase.GetAssetPath(vignette);
            var pixels = new Texture2D(2, 2);
            pixels.LoadImage(System.IO.File.ReadAllBytes(path));
            try
            {
                float darkest = 0f, most = 0f;
                for (int y = 0; y < pixels.height; y++)
                    for (int x = 0; x < pixels.width; x++)
                    {
                        Color c = pixels.GetPixel(x, y);
                        most = Mathf.Max(most, c.a);
                        if (c.b < 0.3f) darkest = Mathf.Max(darkest, c.a);
                    }
                Assert.LessOrEqual(darkest, SceneOverlays.VignetteStrength + 0.01f, "the night edge never goes past its strength");
                Assert.LessOrEqual(most, SceneOverlays.VignetteStrength + SceneOverlays.MoonlightStrength + 0.01f);
                Assert.AreEqual(0f, pixels.GetPixel(pixels.width / 2, pixels.height / 2).a, 0.005f, "clear in the middle");
                Color corner = pixels.GetPixel(0, 0);
                Assert.AreEqual(Palette.Night.r, corner.r, 0.02f);
                Assert.AreEqual(Palette.Night.g, corner.g, 0.02f);
                Assert.AreEqual(Palette.Night.b, corner.b, 0.02f);
            }
            finally
            {
                Object.DestroyImmediate(pixels);
            }
        }
    }
}
