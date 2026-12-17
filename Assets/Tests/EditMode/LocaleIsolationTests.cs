using System;
using NUnit.Framework;
using NUnit.Framework.Internal;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Settings;
using L10n = VuonTra.Game.L10n;

namespace VuonTra.Core.Tests
{
    public class LocaleIsolationTests
    {
        const string SharedEditorLocale = "com.unity.localization-edit-locale";
        const string PlayersLanguage = "language";
        const string VietnameseTitle = "Vườn Trà Thỏ Trăng";

        sealed class StartOfARun : IDisposable
        {
            readonly bool _had;
            readonly string _before;

            public StartOfARun(string sharedLocale)
            {
                _had = EditorPrefs.HasKey(SharedEditorLocale);
                _before = EditorPrefs.GetString(SharedEditorLocale, "");
                EditorPrefs.SetString(SharedEditorLocale, sharedLocale);
                LocalizationSettings.Instance.ResetState();
            }

            public void Dispose()
            {
                if (_had) EditorPrefs.SetString(SharedEditorLocale, _before);
                else EditorPrefs.DeleteKey(SharedEditorLocale);
            }
        }

        sealed class ForeignPlayersLanguage : IDisposable
        {
            readonly bool _had;
            readonly string _before;

            public ForeignPlayersLanguage(string code)
            {
                _had = PlayerPrefs.HasKey(PlayersLanguage);
                _before = PlayerPrefs.GetString(PlayersLanguage, "");
                PlayerPrefs.SetString(PlayersLanguage, code);
            }

            public void Dispose()
            {
                if (_had) PlayerPrefs.SetString(PlayersLanguage, _before);
                else PlayerPrefs.DeleteKey(PlayersLanguage);
            }
        }

        [TearDown]
        public void TearDown() => L10n.SetLocale("vi");

        [Test]
        public void A_Fixture_That_Picks_Vietnamese_At_The_Start_Of_A_Run_Gets_It_Whatever_Another_Run_Left_In_The_Shared_Editor_Locale()
        {
            using (new StartOfARun("en"))
            {
                bool picked = L10n.SetLocale("vi");
                Assert.AreEqual("vi", L10n.Code, "the editor locale another run wrote is not read");
                Assert.AreEqual(VietnameseTitle, L10n.T("remind.app"));
                Assert.IsTrue(picked);
            }
        }

        [Test]
        public void Every_Test_Starts_On_Vietnamese_Whatever_Another_Run_Left_In_The_Shared_Editor_Locale()
        {
            using (new StartOfARun("en"))
            {
                new TestSaveFolder().TestStarted(new TestMethod(new MethodWrapper(GetType(), nameof(Every_Test_Starts_On_Vietnamese_Whatever_Another_Run_Left_In_The_Shared_Editor_Locale))));
                Assert.AreEqual("vi", L10n.Code, "the editor locale another run wrote is not read");
                Assert.AreEqual(VietnameseTitle, L10n.T("remind.app"));
            }
        }

        [Test]
        public void The_Players_Language_Pref_Is_Neither_Read_Nor_Written_By_Tests()
        {
            using (new ForeignPlayersLanguage("en"))
            {
                using (new StartOfARun("vi")) Assert.AreEqual("vi", L10n.Code, "read");
                L10n.SetLocale("en");
                L10n.SetLocale("vi");
                Assert.AreEqual("en", PlayerPrefs.GetString(PlayersLanguage, ""), "written");
            }
        }

        [Test]
        public void In_The_Game_The_Language_The_Player_Picks_Is_Stored_Under_The_Language_Pref_And_Wins_At_The_Next_Launch()
        {
            var first = LocalizationSettings.StartupLocaleSelectors[0] as PlayerPrefLocaleSelector;
            Assert.IsNotNull(first, "the language picked last is tried before the device language and the default");
            Assert.AreEqual(PlayersLanguage, first.PlayerPreferenceKey);
            Assert.IsTrue(L10n.SetLocale("en"));
            Assert.AreEqual("en", LocalizationSettings.SelectedLocale.Identifier.Code, "the selector stores the package's selected locale while the game plays");
        }
    }
}
