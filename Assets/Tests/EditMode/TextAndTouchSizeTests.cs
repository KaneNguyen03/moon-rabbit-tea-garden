using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.Core.Tests
{
    public class TextAndTouchSizeTests
    {
        const float Slack = 0.01f;

        static readonly KeyValuePair<Regex, string>[] SmallTextAllowed =
        {
        };

        static readonly KeyValuePair<Regex, string>[] SmallTouchAllowed =
        {
        };

        static readonly KeyValuePair<Regex, string>[] CutAllowed =
        {
        };

        GameObject root;
        GameRunner runner;
        GardenScreen screen;
        System.Func<Vector2> insetsBefore;
        Vector2 canvasSize = new Vector2(1080f, 1920f);
        readonly HashSet<string> reported = new HashSet<string>();

        [SetUp]
        public void SetUp()
        {
            insetsBefore = GardenScreen.SafeInsets;
            GardenScreen.SafeInsets = () => Vector2.zero;
            Motion.SetReduced(true);
            UiKit.SetLargeText(false);
            reported.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            if (root != null) Object.DestroyImmediate(root);
            GardenScreen.SafeInsets = insetsBefore;
            UiKit.SetLargeText(false);
            Prefs.DeleteKey("text.large");
            Motion.SetReduced(false);
            L10n.SetLocale("vi");
        }

        void Build(string locale, bool large, float pixelsW, float pixelsH)
        {
            L10n.SetLocale(locale);
            UiKit.SetLargeText(large);
            var catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            root = new GameObject("Game");
            var cam = new GameObject("Cam", typeof(Camera));
            cam.transform.SetParent(root.transform);
            runner = root.AddComponent<GameRunner>();
            runner.Catalog = catalog;
            runner.Init(GameState.NewGame(catalog.BuildDefs()));
            runner.State.Coins = new BigNum(123456789);
            runner.State.Clovers = 7;
            runner.State.GoldenCarrots = 12;
            Rabbits.Assign(runner.State, Rabbits.Arrive(runner.State, 3, "Thỏ Tím Rất Dài Tên", 0.5).Id, 0);
            screen = root.AddComponent<GardenScreen>();
            screen.Runner = runner;
            screen.Cam = cam.GetComponent<Camera>();
            screen.Raining = () => false;
            screen.Build();
            var scaler = Frame.GetComponent<CanvasScaler>();
            float scale = Mathf.Pow(pixelsW / scaler.referenceResolution.x, 1f - scaler.matchWidthOrHeight) * Mathf.Pow(pixelsH / scaler.referenceResolution.y, scaler.matchWidthOrHeight);
            canvasSize = new Vector2(pixelsW / scale, pixelsH / scale);
            Device();
            screen.Shell.StartGame();
            screen.Refresh();
            Step(1.5f);
        }

        void Device()
        {
            var canvas = Frame.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            Frame.localScale = Vector3.one;
            Frame.sizeDelta = canvasSize;
            Canvas.ForceUpdateCanvases();
        }

        RectTransform Frame => (RectTransform)root.transform.Find("Canvas");

        void Step(float seconds)
        {
            for (float t = 0f; t < seconds; t += 1f / 30f) screen.Advance(1f / 30f);
            LayoutRebuilder.ForceRebuildLayoutImmediate(Frame);
            Canvas.ForceUpdateCanvases();
        }

        static string Path(Transform t)
        {
            var sb = new StringBuilder(t.name);
            for (Transform p = t.parent; p != null && p.parent != null; p = p.parent) sb.Insert(0, p.name + "/");
            return sb.ToString();
        }

        static bool Allowed(KeyValuePair<Regex, string>[] list, string path)
        {
            foreach (KeyValuePair<Regex, string> allowed in list)
                if (allowed.Key.IsMatch(path)) return true;
            return false;
        }

        float CanvasScale(Transform t) => Mathf.Abs(t.lossyScale.y / Frame.lossyScale.y);

        static float DrawnSize(Text text)
        {
            float ppu = Mathf.Max(0.0001f, text.pixelsPerUnit);
            if (!text.resizeTextForBestFit) return text.fontSize;
            var gen = new TextGenerator();
            gen.Populate(text.text, text.GetGenerationSettings(text.rectTransform.rect.size));
            return gen.fontSizeUsedForBestFit / ppu;
        }

        void States(System.Action<string> measure)
        {
            measure("garden");
            screen.FocusStation(0);
            Step(0.6f);
            measure("station card");
            screen.SelectStation(-1);
            for (int tab = 0; tab < 4; tab++)
            {
                screen.OpenSheet(tab);
                Step(0.6f);
                measure("tab " + tab);
            }
            screen.ShowRabbitAlbum(true);
            Step(0.4f);
            measure("album");
            screen.ShowRabbitAlbum(false);
            screen.CloseSheet();
            Step(0.6f);
            screen.Feel.Moment(GiftTitle, GiftLine);
            Step(0.5f);
            measure("gift card");
            Step(2f);
            screen.OpenSheet(2);
            Step(0.6f);
            screen.DragSheet(screen.SheetFull);
            screen.ReleaseSheet();
            Step(0.6f);
            screen.Feel.Moment(GiftTitle, GiftLine);
            Step(0.5f);
            measure("gift card over a full sheet");
            Step(2f);
            screen.CloseSheet();
            Step(0.6f);
            screen.OpenShop();
            Step(0.6f);
            measure("shop");
            screen.Shop.Close();
            screen.OpenFishing();
            Step(0.6f);
            measure("pond");
            screen.FishingCard.Close();
            screen.ShowAway(new BigNum(4567), 3600d * 5d);
            Step(0.6f);
            measure("away");
            screen.Shell.OpenPause();
            Step(0.6f);
            measure("pause");
        }

        static string GiftTitle => L10n.T("moment.gift.title", L10n.T("item.chuong"));

        static string GiftLine => L10n.T("moment.gift.sub", L10n.Rarity(2), L10n.T("item.effect.station", 10));

        void SmallTexts(string where, bool includeHidden, SortedSet<string> small)
        {
            foreach (Text text in root.GetComponentsInChildren<Text>(true))
            {
                if (string.IsNullOrEmpty(text.text) || string.IsNullOrEmpty(text.text.Trim())) continue;
                if (!includeHidden && !text.gameObject.activeInHierarchy) continue;
                float scale = CanvasScale(text.transform);
                if (scale < 0.05f) continue;
                float size = DrawnSize(text) * scale;
                if (size + Slack >= UiKit.TextFloor) continue;
                string path = Path(text.transform);
                if (Allowed(SmallTextAllowed, path)) continue;
                if (reported.Add(path)) small.Add(path + " " + size.ToString("0.#") + " \"" + text.text.Replace("\n", "⏎") + "\"" + (text.gameObject.activeInHierarchy ? " (" + where + ")" : " (hidden)"));
            }
        }

        void Cut(string where, SortedSet<string> cut)
        {
            foreach (Text text in root.GetComponentsInChildren<Text>(false))
            {
                if (string.IsNullOrEmpty(text.text) || string.IsNullOrEmpty(text.text.Trim())) continue;
                if (CanvasScale(text.transform) < 0.05f) continue;
                Rect r = text.rectTransform.rect;
                if (r.width <= 0f || r.height <= 0f) continue;
                string path = Path(text.transform);
                if (Allowed(CutAllowed, path)) continue;
                if (text.horizontalOverflow == HorizontalWrapMode.Overflow && !text.resizeTextForBestFit)
                {
                    if (text.preferredWidth > r.width + 1f && reported.Add(path)) cut.Add(where + ": " + path + " wide " + Mathf.RoundToInt(text.preferredWidth) + ">" + Mathf.RoundToInt(r.width) + " \"" + text.text.Replace("\n", "⏎") + "\"");
                }
                else if (NothingShows(text))
                {
                    if (reported.Add(path)) cut.Add(where + ": " + path + " cut to nothing in " + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + " \"" + text.text.Replace("\n", "⏎") + "\"");
                }
                else if (TextFit.Height(text) > r.height + 1f)
                    if (reported.Add(path)) cut.Add(where + ": " + path + " tall " + Mathf.RoundToInt(TextFit.Height(text)) + ">" + Mathf.RoundToInt(r.height) + " \"" + text.text.Replace("\n", "⏎") + "\"");
            }
        }

        static bool NothingShows(Text text)
        {
            var gen = new TextGenerator();
            gen.Populate(text.text, text.GetGenerationSettings(text.rectTransform.rect.size));
            return gen.characterCountVisible == 0;
        }

        static IEnumerable<Component> Tappables(GameObject root)
        {
            foreach (Selectable s in root.GetComponentsInChildren<Selectable>(true))
                if (!(s is Scrollbar)) yield return s;
            foreach (EventTrigger trigger in root.GetComponentsInChildren<EventTrigger>(true))
                if (trigger.GetComponent<Selectable>() == null) yield return trigger;
        }

        Rect TouchArea(Component tappable)
        {
            var rt = (RectTransform)tappable.transform;
            var corners = new Vector3[4];
            bool any = false;
            float x0 = 0f, y0 = 0f, x1 = 0f, y1 = 0f;
            foreach (Graphic g in tappable.GetComponentsInChildren<Graphic>(true))
            {
                if (!g.raycastTarget) continue;
                if (g.transform != rt && g.GetComponentInParent<Selectable>(true) is Selectable inner && inner.transform != rt && inner.transform.IsChildOf(rt)) continue;
                g.rectTransform.GetWorldCorners(corners);
                for (int i = 0; i < 4; i++)
                {
                    Vector3 local = Frame.InverseTransformPoint(corners[i]);
                    if (!any) { x0 = x1 = local.x; y0 = y1 = local.y; any = true; }
                    x0 = Mathf.Min(x0, local.x); x1 = Mathf.Max(x1, local.x);
                    y0 = Mathf.Min(y0, local.y); y1 = Mathf.Max(y1, local.y);
                }
            }
            return any ? Rect.MinMaxRect(x0, y0, x1, y1) : Rect.zero;
        }

        void SmallTouches(string where, bool includeHidden, SortedSet<string> small)
        {
            foreach (Component tappable in Tappables(root))
            {
                if (!includeHidden && !tappable.gameObject.activeInHierarchy) continue;
                if (CanvasScale(tappable.transform) < 0.05f) continue;
                Rect r = TouchArea(tappable);
                if (r.width <= 0f || r.height <= 0f) continue;
                if (Mathf.Min(r.width, r.height) + Slack >= UiKit.MinTouch) continue;
                string path = Path(tappable.transform);
                if (Allowed(SmallTouchAllowed, path)) continue;
                if (reported.Add(path)) small.Add(path + " " + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + (tappable.gameObject.activeInHierarchy ? " (" + where + ")" : " (hidden)"));
            }
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("vi", false, 1536f, 2048f)]
        [TestCase("en", false, 1536f, 2048f)]
        [TestCase("vi", false, 1200f, 1920f)]
        [TestCase("en", false, 1200f, 1920f)]
        public void Every_Text_Reads_At_Least_The_Floor_Size(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var small = new SortedSet<string>();
            States(where => SmallTexts(where, false, small));
            SmallTexts("built", true, small);
            Assert.IsEmpty(small, small.Count + " texts under " + UiKit.TextFloor + " at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", small));
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("vi", false, 1536f, 2048f)]
        [TestCase("en", false, 1536f, 2048f)]
        [TestCase("vi", false, 1200f, 1920f)]
        [TestCase("en", false, 1200f, 1920f)]
        public void Every_Text_Fits_Its_Box_Without_Being_Cut(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var cut = new SortedSet<string>();
            States(where => Cut(where, cut));
            Assert.IsEmpty(cut, cut.Count + " texts cut or spilling at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", cut));
        }

        [TestCase(1080f, 1920f)]
        [TestCase(1536f, 2048f)]
        [TestCase(1200f, 1920f)]
        public void Every_Tappable_Control_Has_At_Least_The_Touch_Size(float pixelsW, float pixelsH)
        {
            Build("vi", false, pixelsW, pixelsH);
            var small = new SortedSet<string>();
            States(where => SmallTouches(where, false, small));
            SmallTouches("built", true, small);
            Assert.IsEmpty(small, small.Count + " controls under " + UiKit.MinTouch + " at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + ":\n" + string.Join("\n", small));
        }

        [TestCase("vi", 1080f, 1920f)]
        [TestCase("en", 1080f, 1920f)]
        [TestCase("vi", 1536f, 2048f)]
        [TestCase("vi", 1200f, 1920f)]
        public void The_Gift_Line_Breaks_Only_Between_Its_Phrases(string locale, float pixelsW, float pixelsH)
        {
            Build(locale, false, pixelsW, pixelsH);
            screen.Feel.Moment(GiftTitle, GiftLine);
            Step(0.5f);
            Text sub = root.transform.Find("Canvas/Feel/Banner/Sub").GetComponent<Text>();
            var gen = new TextGenerator();
            gen.Populate(sub.text, sub.GetGenerationSettings(sub.rectTransform.rect.size));
            Assert.Greater(gen.lineCount, 0);
            string[] phrases = GiftLine.Split(new[] { UiKit.PhraseBreak }, System.StringSplitOptions.None);
            var starts = new HashSet<int>();
            int at = 0;
            foreach (string phrase in phrases)
            {
                starts.Add(at);
                at += phrase.Length + UiKit.PhraseBreak.Length;
            }
            var lines = new List<string>();
            for (int i = 0; i < gen.lineCount; i++)
            {
                int start = gen.lines[i].startCharIdx, end = i + 1 < gen.lineCount ? gen.lines[i + 1].startCharIdx : sub.text.Length;
                lines.Add(sub.text.Substring(start, end - start));
                Assert.IsTrue(starts.Contains(start), "line " + (i + 1) + " starts mid-phrase: \"" + lines[i] + "\" in " + string.Join(" ⏎ ", lines));
            }
            Assert.LessOrEqual(TextFit.Height(sub), sub.rectTransform.rect.height + 1f, "the whole line shows: " + string.Join(" ⏎ ", lines));
            Assert.GreaterOrEqual(sub.fontSize * CanvasScale(sub.transform), UiKit.TextFloor - Slack);
        }

        [Test]
        public void The_Size_Roles_Are_The_Owner_s_Q6_Numbers()
        {
            Assert.AreEqual(32, UiKit.TextFloor);
            Assert.AreEqual(32, UiKit.TextSmall);
            Assert.AreEqual(36, UiKit.TextBody);
            Assert.AreEqual(48, UiKit.TextHud);
            Assert.AreEqual(48, UiKit.TextTitle);
            Assert.AreEqual(56, UiKit.TextMoment);
            Assert.AreEqual(40, UiKit.TextPrimary);
            Assert.AreEqual(126f, UiKit.MinTouch);
            Assert.AreEqual(21f, UiKit.TouchGap);
        }
    }
}
