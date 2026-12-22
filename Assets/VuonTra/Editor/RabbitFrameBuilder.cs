using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;
using VuonTra.Game;

namespace VuonTra.EditorTools
{
    public static class RabbitFrameBuilder
    {
        public const string Folder = "Assets/VuonTra/Art/Rabbit25D/B";
        public const string PrefabPath = Folder + "/RabbitB.prefab";
        public const string ControllerPath = Folder + "/RabbitB.controller";
        public const string BodyPath = "Front";
        const string Work = RabbitActor.WorkParameter;

        [MenuItem("VuonTra/Build 2.5D Rabbit B From Frames")]
        public static void Build()
        {
            var settings = AssetDatabase.LoadAssetAtPath<GardenStandSettings>(StandLoopBuilder.SettingsPath);
            if (settings == null) return;
            Sprite[] idle = StandLoopBuilder.Frames(settings.RabbitIdleClip);
            if (idle.Length == 0) return;
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/VuonTra/Art/Rabbit25D", "B");
            AnimatorController controller = Controller(settings, idle);
            RabbitActor prefab = Prefab(settings, idle[0], controller);
            var serialized = new SerializedObject(settings);
            SerializedProperty rigs = serialized.FindProperty("rigs");
            foreach (string kind in settings.FrameKinds)
            {
                int at = -1;
                for (int n = 0; n < rigs.arraySize; n++)
                    if (rigs.GetArrayElementAtIndex(n).FindPropertyRelative("Kind").stringValue == kind) at = n;
                if (at < 0)
                {
                    at = rigs.arraySize;
                    rigs.arraySize++;
                }
                SerializedProperty entry = rigs.GetArrayElementAtIndex(at);
                entry.FindPropertyRelative("Kind").stringValue = kind;
                entry.FindPropertyRelative("Rig").objectReferenceValue = prefab;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        static AnimationClip Clip(string key, Sprite[] frames, float fps)
        {
            string path = $"{Folder}/RabbitB_{key}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip { name = "RabbitB_" + key };
                AssetDatabase.CreateAsset(clip, path);
            }
            clip.ClearCurves();
            clip.frameRate = fps;
            StandLoopBuilder.SpriteCurve(clip, BodyPath, frames, fps);
            AnimationClipSettings loop = AnimationUtility.GetAnimationClipSettings(clip);
            loop.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, loop);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        static AnimatorController Controller(GardenStandSettings settings, Sprite[] idle)
        {
            AssetDatabase.DeleteAsset(ControllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter(Work, AnimatorControllerParameterType.Int);
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState rest = machine.AddState("Idle");
            rest.motion = Clip(settings.RabbitIdleClip, idle, settings.RabbitFps);
            machine.defaultState = rest;
            var worked = new List<int>();
            foreach (RabbitClip each in settings.RabbitClips)
            {
                Sprite[] frames = StandLoopBuilder.Frames(each.Clip);
                if (frames.Length == 0 || worked.Contains((int)each.Work)) continue;
                worked.Add((int)each.Work);
                AnimatorState state = machine.AddState(each.Work.ToString());
                state.motion = Clip(each.Clip, frames, settings.RabbitFps);
                Join(machine.AddAnyStateTransition(state), AnimatorConditionMode.Equals, (int)each.Work);
            }
            AnimatorStateTransition back = machine.AddAnyStateTransition(rest);
            foreach (int work in worked) back.AddCondition(AnimatorConditionMode.NotEqual, work, Work);
            if (worked.Count == 0) back.AddCondition(AnimatorConditionMode.Greater, -1, Work);
            back.canTransitionToSelf = false;
            back.hasExitTime = false;
            back.duration = 0f;
            EditorUtility.SetDirty(controller);
            return controller;
        }

        static void Join(AnimatorStateTransition transition, AnimatorConditionMode mode, int value)
        {
            transition.AddCondition(mode, value, Work);
            transition.canTransitionToSelf = false;
            transition.hasExitTime = false;
            transition.duration = 0f;
        }

        static RabbitActor Prefab(GardenStandSettings settings, Sprite first, AnimatorController controller)
        {
            var root = new GameObject("RabbitB", typeof(SortingGroup));
            try
            {
                SpriteRenderer body = GardenStand.Renderer(BodyPath, root.transform, 0);
                body.sprite = first;
                SpriteRenderer shadow = GardenStand.Renderer("Shadow", root.transform, -1);
                shadow.enabled = false;
                Animator animator = root.AddComponent<Animator>();
                animator.runtimeAnimatorController = controller;
                RabbitActor.Bind(root, animator, body.gameObject, shadow.gameObject, settings.FramePixelsPerRabbit / first.pixelsPerUnit);
                return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath).GetComponent<RabbitActor>();
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
