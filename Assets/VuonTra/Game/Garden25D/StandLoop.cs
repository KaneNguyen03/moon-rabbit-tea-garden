using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;
using VuonTra.Core;

namespace VuonTra.Game
{
    public sealed class StandLoop : MonoBehaviour
    {
        public const string ArtCategory = "Prop", IdleLabel = "idle", DishName = "Dish", DishShadowName = "Dish Shadow", ClipName = "Clip";
        public const int LayerOrder = GardenStand.ArtOrder, DishOrder = GardenStand.ArtOrder, DishShadowOrder = GardenStand.ArtOrder - 1, BurstOrder = GardenStand.WorkerOrder + 2, GlowOrder = GardenStand.WorkerOrder + 1;
        static readonly int WorkId = Animator.StringToHash(RabbitActor.WorkParameter);

        [SerializeField] List<SpriteResolver> resolvers = new List<SpriteResolver>();
        [SerializeField] List<ParticleSystem> bursts = new List<ParticleSystem>();
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer dish;
        [SerializeField] SpriteRenderer dishShadow;
        [SerializeField] SpriteRenderer clip;
        [SerializeField] SpriteRenderer art;
        [SerializeField] List<SpriteRenderer> layers = new List<SpriteRenderer>();

        public Animator Animator => animator;
        public IReadOnlyList<SpriteResolver> Resolvers => resolvers;
        public SpriteRenderer Dish => dish;
        public SpriteRenderer DishShadow => dishShadow;
        public SpriteRenderer Clip => clip;
        public IReadOnlyList<ParticleSystem> Bursts => bursts;
        public bool Playing { get; private set; }

        public static string PathOf(PropLayer layer) => layer.Category == ArtCategory ? "Art" : layer.Category;

        public static StandLoop Bake(Transform root, SpriteRenderer art, StationStand look, GardenStandSettings settings)
        {
            StandLoop loop = root.gameObject.AddComponent<StandLoop>();
            loop.art = art;
            if (look.Library != null) root.gameObject.AddComponent<SpriteLibrary>().spriteLibraryAsset = look.Library;
            foreach (PropLayer layer in look.Layers)
            {
                SpriteRenderer target = layer.Category == ArtCategory ? art : Layer(root, art, layer, settings);
                if (target != art) loop.layers.Add(target);
                if (look.Library == null) continue;
                SpriteResolver resolver = target.gameObject.AddComponent<SpriteResolver>();
                resolver.SetCategoryAndLabel(layer.Category, IdleLabel);
                loop.resolvers.Add(resolver);
            }
            if (look.Dish != null)
            {
                loop.dish = GardenStand.Renderer(DishName, root, DishOrder);
                float wide = GardenStand.Stand(loop.dish, look.Dish, look.DishHeight * settings.RabbitMetres);
                loop.dish.transform.localPosition += look.DishSpot;
                loop.dish.enabled = false;
                loop.dishShadow = GardenStand.Renderer(DishShadowName, root, DishShadowOrder);
                GardenStand.LayShadow(loop.dishShadow, settings, wide, new Vector2(look.DishSpot.x, look.DishSpot.z), true);
                loop.dishShadow.transform.localPosition += Vector3.up * look.DishSpot.y;
                loop.dishShadow.enabled = false;
            }
            if (look.ClipFrames.Length > 0 && look.ClipFrames[0] != null)
            {
                loop.clip = GardenStand.Renderer(ClipName, root, LayerOrder);
                GardenStand.Stand(loop.clip, look.ClipFrames[0], settings.FrameMetres(look.ClipFrames[0]));
                loop.clip.enabled = false;
            }
            loop.animator = root.gameObject.AddComponent<Animator>();
            loop.animator.runtimeAnimatorController = look.Loop;
            foreach (ParticleBeat beat in look.Particles) loop.bursts.Add(Burst(root, beat, settings));
            return loop;
        }

        static SpriteRenderer Layer(Transform root, SpriteRenderer art, PropLayer layer, GardenStandSettings settings)
        {
            SpriteRenderer renderer = GardenStand.Renderer(layer.Category, root, LayerOrder);
            Sprite idle = layer.States.Length > 0 ? layer.States[0].Art : null;
            if (layer.Glow)
            {
                renderer.sprite = idle;
                renderer.transform.localScale = art.transform.localScale;
                renderer.transform.localPosition = art.transform.localPosition + layer.Spot;
            }
            else GardenStand.Stand(renderer, idle, layer.Height * settings.RabbitMetres);
            if (!layer.Glow)
            {
                renderer.transform.localPosition += layer.Spot;
                return renderer;
            }
            renderer.sortingOrder = GlowOrder;
            if (settings.GlowLook != null) renderer.sharedMaterial = settings.GlowLook;
            return renderer;
        }

        static ParticleSystem Burst(Transform parent, ParticleBeat beat, GardenStandSettings settings)
        {
            var go = new GameObject("Burst " + (beat.Art != null ? beat.Art.name : "none"), typeof(ParticleSystem));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = beat.From;
            go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            var system = go.GetComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = true;
            main.duration = settings.LoopSeconds;
            main.startLifetime = beat.Life;
            main.startSpeed = beat.Speed;
            main.startSize = beat.Size;
            main.gravityModifier = beat.Gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = Mathf.Max(8, beat.Count * 2);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(beat.At, (short)beat.Count) });
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 25f;
            shape.radius = 0.05f;
            ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
            fade.enabled = true;
            var ramp = new Gradient();
            ramp.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            fade.color = ramp;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = settings.ParticleLookFor(beat.Art);
            renderer.sortingOrder = BurstOrder;
            return system;
        }

        public void Play(RabbitWork work)
        {
            bool working = work != RabbitWork.Idle;
            if (animator.runtimeAnimatorController != null) animator.SetInteger(WorkId, (int)work);
            Playing = working;
            if (clip != null)
            {
                clip.enabled = working;
                art.enabled = !working;
                foreach (SpriteRenderer layer in layers) layer.enabled = !working;
            }
            foreach (ParticleSystem burst in bursts)
            {
                if (working && !burst.isPlaying) burst.Play(true);
                else if (!working) burst.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            if (working || dish == null) return;
            dish.enabled = false;
            dishShadow.enabled = false;
        }
    }
}
