using System;
using System.IO;
using System.Reflection;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D.Animation;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        public const string StandsFolder = "docs/anh/po-146";
        const int MilkTeaStation = 6;
        const string RiggedBreed = "tho-bong";
        static readonly int[] StaffedStations = { 0, 1, 2, 3, 4, MilkTeaStation };

        public const string LoopFrames = "Logs/po146-loop";
        public const string MeasureFile = "146-do.txt";
        static readonly Vector2Int TabletFrame = new Vector2Int(1440, 1920);
        static readonly Vector2Int WideTabletFrame = new Vector2Int(1200, 1920);
        static float _rainShown;

        public const string AfternoonFrame = "146-chieu";
        public const double AfternoonHour = 17.0;

        [MenuItem("VuonTra/Render 2.5D Stations, Rain, Sizes And Work Loops (#146)")]
        public static void RenderStandsShots()
        {
            Directory.CreateDirectory(StandsFolder);
            File.Delete(Path.Combine(OutFolder(StandsFolder), MeasureFile));
            bool reduced = Motion.Reduced;
            try
            {
                Motion.Reduced = false;
                ShootGarden(false, "vi", false, false, "146-truoc", StandsFolder, -1, true);
                ShootGarden(false, "vi", false, false, "146-truoc-gan", StandsFolder, 0, true);
                foreach (var hour in new[] { ("dem", 22.0), ("ngay", 12.0) })
                {
                    _islandHour = hour.Item2;
                    ShootGarden(true, "vi", false, false, "146-" + hour.Item1, StandsFolder, -1, true, (runner, screen, eye, rt) => Measure(runner, eye, rt, "146-" + hour.Item1));
                    AtFrameSize(TabletFrame, () => ShootGarden(true, "vi", false, false, "146-" + hour.Item1 + "-4x3", StandsFolder, -1, true, (runner, screen, eye, rt) => Measure(runner, eye, rt, "146-" + hour.Item1 + "-4x3")));
                    AtFrameSize(WideTabletFrame, () => ShootGarden(true, "vi", false, false, "146-" + hour.Item1 + "-16x10", StandsFolder, -1, true, (runner, screen, eye, rt) => Measure(runner, eye, rt, "146-" + hour.Item1 + "-16x10")));
                    ShootGarden(true, "vi", false, false, "146-" + hour.Item1 + "-gan", StandsFolder, 0, true);
                    ShootGarden(true, "vi", false, false, "146-mua-" + hour.Item1, StandsFolder, -1, true, (runner, screen, eye, rt) =>
                    {
                        screen.Raining = () => true;
                        Step(screen, 2f);
                        _rainShown = screen.RainLevel;
                        Measure(runner, eye, rt, "146-mua-" + hour.Item1);
                        _rainShown = 0f;
                        screen.Raining = null;
                    });
                }
                _islandHour = AfternoonHour;
                ShootGarden(true, "vi", false, false, AfternoonFrame, StandsFolder, -1, true, (runner, screen, eye, rt) => Measure(runner, eye, rt, AfternoonFrame));
                _islandHour = 22.0;
                ShootGarden(true, "vi", false, false, "146-dem-day-du", StandsFolder, -1, true, (runner, screen, eye, rt) =>
                {
                    runner.State.Plots = runner.Defs.Count;
                    for (int i = 0; i < runner.Defs.Count; i++) runner.State.Levels[i] = System.Math.Max(1, runner.State.Levels[i]);
                    GardenGrid.Settle(runner.Defs, runner.State);
                    screen.Refresh();
                    Step(screen, 0.2f);
                    Measure(runner, eye, rt, "146-dem-day-du");
                });
                foreach (int station in new[] { 0, 1, MilkTeaStation })
                    ShootGarden(true, "vi", false, false, "146-vong-" + station, StandsFolder, station, true, (runner, screen, eye, rt) =>
                    {
                        FilmLoop(runner, screen, eye, rt, station);
                        string first = Path.Combine(LoopFrames, runner.Defs[station].Id, "f000.png");
                        if (File.Exists(first)) File.Copy(first, Path.Combine(OutFolder(StandsFolder), "146-vong-" + station + ".png"), true);
                    });
            }
            finally
            {
                _islandHour = 22.0;
                Features.Garden25D = Features.Garden25DByDefault;
                Motion.Reduced = reduced;
                UiKit.SetLargeText(false);
                L10n.SetLocale("vi");
            }
        }

        static void Measure(GameRunner runner, Camera eye, RenderTexture rt, string name)
        {
            Canvas.ForceUpdateCanvases();
            eye.Render();
            long drawn, batched, passes;
            using (ProfilerRecorder draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"))
            using (ProfilerRecorder batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count"))
            using (ProfilerRecorder setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count"))
            {
                eye.Render();
                drawn = draws.CurrentValue;
                batched = batches.CurrentValue;
                passes = setPass.CurrentValue;
            }
            RenderTexture.active = rt;
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(OutFolder(StandsFolder), name + ".png"), tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            GardenStandRow row = runner.Garden25D.Stands;
            float metres = (float)row.Settings.RabbitMetres;
            var lines = new System.Collections.Generic.List<string>();
            lines.Add(name + " " + Width + "x" + Height + " distance " + runner.Garden25D.Rig.Distance.ToString("0.00") + " m");
            int shown = 0;
            foreach (Renderer each in runner.Garden25D.GetComponentsInChildren<Renderer>())
                if (each.enabled && each.gameObject.activeInHierarchy) shown++;
            Plane[] view = GeometryUtility.CalculateFrustumPlanes(eye);
            int seen = 0;
            var textures = new System.Collections.Generic.HashSet<Texture>();
            var looks = new System.Collections.Generic.HashSet<Material>();
            foreach (Renderer each in runner.Garden25D.GetComponentsInChildren<Renderer>())
            {
                if (!each.enabled || !each.gameObject.activeInHierarchy || !GeometryUtility.TestPlanesAABB(view, each.bounds)) continue;
                seen++;
                looks.Add(each.sharedMaterial);
                if (each is SpriteRenderer sprite && sprite.sprite != null) textures.Add(sprite.sprite.texture);
                else if (each.sharedMaterial != null && each.sharedMaterial.mainTexture != null) textures.Add(each.sharedMaterial.mainTexture);
            }
            var order = new System.Collections.Generic.List<(int layer, float depth, int inner, float innerDepth, Material look, Texture picture)>();
            foreach (Renderer each in runner.Garden25D.GetComponentsInChildren<Renderer>())
            {
                if (!each.enabled || !each.gameObject.activeInHierarchy || !GeometryUtility.TestPlanesAABB(view, each.bounds)) continue;
                var group = each.GetComponentInParent<UnityEngine.Rendering.SortingGroup>();
                Texture picture = each is SpriteRenderer drawn2 && drawn2.sprite != null ? drawn2.sprite.texture : each.sharedMaterial != null ? each.sharedMaterial.mainTexture : null;
                bool sorted = each is SpriteRenderer || each is ParticleSystemRenderer || each.sortingOrder != 0;
                if (!sorted) order.Add((int.MinValue, 0f, 0, 0f, each.sharedMaterial, picture));
                else if (group != null) order.Add((group.sortingOrder, -group.transform.position.z, each.sortingOrder, -each.transform.position.z, each.sharedMaterial, picture));
                else order.Add((each.sortingOrder, -each.transform.position.z, 0, 0f, each.sharedMaterial, picture));
            }
            order.Sort((x, y) => x.layer != y.layer ? x.layer.CompareTo(y.layer) : x.depth != y.depth ? x.depth.CompareTo(y.depth) : x.inner != y.inner ? x.inner.CompareTo(y.inner) : x.innerDepth.CompareTo(y.innerDepth));
            int breaks = 0;
            for (int n = 0; n < order.Count; n++)
                if (n == 0 || order[n].look != order[n - 1].look || order[n].picture != order[n - 1].picture) breaks++;
            lines.Add($"render counters (camera pass, Editor batch mode): draw calls {drawn}, batches {batched}, set pass {passes}; world renderers enabled {shown}, in view {seen}, textures {textures.Count}, materials {looks.Count}, estimated batches by texture and material changes along the draw order {breaks}; rain level {_rainShown:0.00}");
            lines.Add("formula rabbit px " + GardenFraming.ScreenPixels(metres, runner.Garden25D.Rig.Distance, Height, runner.Garden25D.Rig.Spec).ToString("0.0"));
            for (int i = 0; i < row.Count; i++)
                if (row.Stand(i).gameObject.activeSelf) lines.Add($"stand {runner.Defs[i].Id} at ({row.Stand(i).Foot.x:0.00},{row.Stand(i).Foot.z:0.00}) open {runner.State.Levels[i] > 0}");
            for (int f = 0; f < 3; f++)
                if (GardenStands.FixtureShown(runner.State, (GardenFixture)f))
                {
                    GroundPoint at = GardenFraming.Ground(GardenStands.FixtureTile(runner.State, (GardenFixture)f), runner.Garden25D.Rig.Spec);
                    lines.Add($"fixture {(GardenFixture)f} at ({at.X:0.00},{at.Z:0.00})");
                }
            foreach (GardenStand lamp in row.Lamps)
                if (lamp.gameObject.activeSelf)
                {
                    Vector3 on = eye.WorldToScreenPoint(lamp.Foot);
                    lines.Add($"lamp at ({lamp.Foot.x:0.00},{lamp.Foot.z:0.00}) screen ({on.x:0},{Height - on.y:0})");
                }
            for (int i = 0; i < row.Count; i++)
            {
                Vector3 foot = row.RabbitInClip(i) ? row.Stand(i).transform.TransformPoint(new Vector3(row.Settings.Station(runner.Defs[i].Id).RabbitSpot.x, 0f, row.Settings.Station(runner.Defs[i].Id).RabbitSpot.y)) : row.Rig(i) != null ? row.Rig(i).transform.position : Vector3.positiveInfinity;
                if (float.IsInfinity(foot.x)) continue;
                Vector3 low = eye.WorldToScreenPoint(foot), high = eye.WorldToScreenPoint(foot + Vector3.up * metres);
                lines.Add($"{runner.Defs[i].Id} rabbit {(high.y - low.y):0.0} px tall at screen ({low.x:0},{Height - low.y:0}){(row.RabbitInClip(i) ? " in THO-11" : "")}");
            }
            File.AppendAllText(Path.Combine(OutFolder(StandsFolder), MeasureFile), string.Join("\n", lines) + "\n");
        }
        const int LoopFps = 12;

        static void FilmLoop(GameRunner runner, GardenScreen screen, Camera eye, RenderTexture rt, int station)
        {
            RabbitActor rig = runner.Garden25D.Stands.Rig(station);
            StandLoop film = runner.Garden25D.Stands.Loop(station);
            if (rig == null && film != null && runner.Garden25D.Stands.RabbitInClip(station))
            {
                FilmStation(runner, eye, rt, station, film);
                return;
            }
            string dir = Path.Combine(LoopFrames, runner.Defs[station].Id);
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            Directory.CreateDirectory(dir);
            if (rig == null)
            {
                File.WriteAllText(Path.Combine(dir, "no-rig.txt"), "no rigged rabbit at this station");
                return;
            }
            GardenStandSettings settings = runner.Garden25D.Stands.Settings;
            RabbitClip worked = Array.Find(settings.RabbitClips, c => c.Work == rig.Work);
            string wanted = worked != null ? worked.Clip : settings.RabbitIdleClip;
            AnimationClip clip = Array.Find(rig.Animator.runtimeAnimatorController.animationClips, c => c.name.EndsWith(wanted) || c.name.EndsWith(rig.Work.ToString()));
            if (clip == null)
            {
                File.WriteAllText(Path.Combine(dir, "no-clip.txt"), "no clip for " + rig.Work);
                return;
            }
            rig.Animator.enabled = false;
            StandLoop loop = runner.Garden25D.Stands.Loop(station);
            AnimationClip props = loop != null && loop.Animator.runtimeAnimatorController != null
                ? Array.Find(loop.Animator.runtimeAnimatorController.animationClips, c => c.name.EndsWith("_Work"))
                : null;
            if (props != null)
            {
                loop.Animator.enabled = false;
                foreach (ParticleSystem burst in loop.Bursts)
                {
                    burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    burst.useAutoRandomSeed = false;
                    burst.randomSeed = 146;
                }
            }
            foreach (SpriteSkin skin in rig.GetComponentsInChildren<SpriteSkin>(true))
            {
                skin.alwaysUpdate = true;
                skin.forceCpuDeformation = true;
            }
            int frames = Mathf.CeilToInt(Mathf.Max(clip.length, props != null ? props.length : 0f) * LoopFps);
            var readback = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            for (int f = 0; f < frames; f++)
            {
                clip.SampleAnimation(rig.gameObject, f / (float)LoopFps % clip.length);
                foreach (SpriteResolver resolver in rig.GetComponentsInChildren<SpriteResolver>(true)) resolver.ResolveSpriteToSpriteRenderer();
                if (props != null)
                {
                    props.SampleAnimation(loop.gameObject, f / (float)LoopFps);
                    foreach (SpriteResolver resolver in loop.Resolvers) resolver.ResolveSpriteToSpriteRenderer();
                    foreach (ParticleSystem burst in loop.Bursts) burst.Simulate(f / (float)LoopFps, true, true);
                }
                Deform();
                Canvas.ForceUpdateCanvases();
                eye.Render();
                eye.Render();
                RenderTexture.active = rt;
                readback.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                readback.Apply();
                File.WriteAllBytes(Path.Combine(dir, $"f{f:000}.png"), readback.EncodeToPNG());
            }
            RenderTexture.active = null;
            UnityEngine.Object.DestroyImmediate(readback);
            File.WriteAllText(Path.Combine(dir, "clip.txt"), clip.name + " " + clip.length.ToString("0.000") + " s, " + frames + " frames at " + LoopFps + " fps");
        }

        static void FilmStation(GameRunner runner, Camera eye, RenderTexture rt, int station, StandLoop loop)
        {
            string dir = Path.Combine(LoopFrames, runner.Defs[station].Id);
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            Directory.CreateDirectory(dir);
            AnimationClip clip = Array.Find(loop.Animator.runtimeAnimatorController.animationClips, c => c.name.EndsWith("_Work"));
            loop.Animator.enabled = false;
            foreach (ParticleSystem burst in loop.Bursts)
            {
                burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                burst.useAutoRandomSeed = false;
                burst.randomSeed = 146;
            }
            int frames = Mathf.CeilToInt(clip.length * LoopFps);
            var readback = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            for (int f = 0; f < frames; f++)
            {
                clip.SampleAnimation(loop.gameObject, f / (float)LoopFps);
                foreach (ParticleSystem burst in loop.Bursts) burst.Simulate(f / (float)LoopFps, true, true);
                Canvas.ForceUpdateCanvases();
                eye.Render();
                eye.Render();
                RenderTexture.active = rt;
                readback.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                readback.Apply();
                File.WriteAllBytes(Path.Combine(dir, $"f{f:000}.png"), readback.EncodeToPNG());
            }
            RenderTexture.active = null;
            UnityEngine.Object.DestroyImmediate(readback);
            File.WriteAllText(Path.Combine(dir, "clip.txt"), clip.name + " " + clip.length.ToString("0.000") + " s, " + frames + " frames at " + LoopFps + " fps");
        }

        static void Deform()
        {
            Type manager = typeof(SpriteSkin).Assembly.GetType("UnityEngine.U2D.Animation.DeformationManager");
            object instance = manager.GetProperty("instance").GetValue(null);
            manager.GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(instance, null);
        }

        static void Staff(GameState state, System.Collections.Generic.IReadOnlyList<StationDef> defs)
        {
            state.Plots = MilkTeaStation + 1;
            state.Levels[MilkTeaStation] = 3;
            GardenGrid.Settle(defs, state);
            for (int n = 0; n < StaffedStations.Length; n++)
            {
                int station = StaffedStations[n];
                bool sample = station == 0 || station == 1 || station == MilkTeaStation;
                state.Rabbits.Add(new Rabbit { Id = 500 + n, Tier = sample ? 0 : n % 3, Kind = sample ? RiggedBreed : null, Name = "Thỏ " + n, Station = station });
            }
        }

        static void LookClose(GardenScreen screen, GameRunner runner, int station, bool island)
        {
            if (!island)
            {
                screen.ZoomToStation(station, false);
                Step(screen, 1f);
                return;
            }
            Garden25DWorld world = runner.Garden25D;
            GroundPoint foot = GardenFraming.Ground(GardenStands.StationTile(runner.Defs, runner.State, station), world.Rig.Spec);
            world.Rig.Frame(foot, world.Rig.Spec.NearDistance);
        }
    }
}
