using System;
using System.IO;
using System.Linq;
using DG.Tweening;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace VuonTra.Core.Tests
{
    public class DOTweenInstallTests
    {
        const string EditorFolder = "Assets/Plugins/Demigiant/DOTween/Editor";
        const string UpgradeManager = "DOTweenUpgradeManager";

        [Test]
        public void Setup_Has_Removed_The_Upgrade_Manager_Files()
        {
            var left = Directory.GetFiles(EditorFolder, UpgradeManager + ".*").Select(Path.GetFileName).ToArray();
            Assert.IsEmpty(left, "DOTween's Setup deletes these; while they exist every editor load opens the setup window");
        }

        [Test]
        public void The_Upgrade_Manager_Assembly_Is_Not_Loaded()
        {
            Assert.IsNull(Type.GetType("DG.DOTweenUpgradeManager.Autorun, " + UpgradeManager), UpgradeManager + ".dll is loaded");
        }

        [Test]
        public void The_Setup_Window_Is_Not_Open()
        {
            var windows = Resources.FindObjectsOfTypeAll<EditorWindow>()
                .Select(window => window.GetType().FullName)
                .Where(name => name.StartsWith("DG.DOTweenUpgradeManager.", StringComparison.Ordinal))
                .ToArray();
            Assert.IsEmpty(windows, "the setup window is open");
        }

        [Test]
        public void DOTweens_Own_Check_Says_No_Setup_Is_Required()
        {
            var utils = Type.GetType("DG.DOTweenEditor.EditorUtils, DOTweenEditor", true);
            var required = utils.GetMethod("DOTweenSetupRequired", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            Assert.IsNotNull(required, "DOTweenEditor 1.3.045 has EditorUtils.DOTweenSetupRequired");
            Assert.IsFalse((bool)required.Invoke(null, null));
        }

        [Test]
        public void A_Manual_Fade_From_The_UI_Module_Reaches_Half_Then_Its_End()
        {
            var faded = new GameObject("faded").AddComponent<CanvasGroup>();
            try
            {
                Tween fade = faded.DOFade(0f, 1f).SetEase(DG.Tweening.Ease.Linear).SetUpdate(UpdateType.Manual);

                DOTween.ManualUpdate(0.5f, 0.5f);
                Assert.AreEqual(0.5f, faded.alpha, 1e-3f);
                Assert.IsTrue(fade.IsActive(), "still running at the halfway point");

                DOTween.ManualUpdate(0.5f, 0.5f);
                Assert.AreEqual(0f, faded.alpha, 1e-3f);
                Assert.IsFalse(fade.IsActive(), "a finished tween is killed");
            }
            finally
            {
                DOTween.Kill(faded);
                UnityEngine.Object.DestroyImmediate(faded.gameObject);
            }
        }
    }
}
