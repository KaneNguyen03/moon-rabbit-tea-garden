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
    public partial class TextAndTouchSizeTests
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
        float pixelsPerUnit = 1f;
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
            ForgetFills();
            L10n.SetLocale(locale);
            UiKit.SetLargeText(large);
            var catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>("Assets/VuonTra/Content/GameCatalog.asset");
            root = new GameObject("Game");
            var cam = new GameObject("Cam", typeof(Camera));
            cam.transform.SetParent(root.transform);
            runner = root.AddComponent<GameRunner>();
            runner.Catalog = catalog;
            runner.Init(GameState.NewGame(catalog.BuildDefs()));
            runner.State.TutorialStep = Tutorial.Steps;
            runner.State.FirstDaySeen = runner.TodayNumber - 6;
            runner.State.Newcomer.Closed = false;
            runner.State.GiftDay = runner.TodayNumber;
            runner.State.GiftStreak = 1;
            runner.State.Coins = new BigNum(123456789);
            runner.State.Clovers = 7;
            runner.State.GoldenCarrots = 12;
            Rabbits.Assign(runner.State, Rabbits.Arrive(runner.State, 3, "Thỏ Tím Rất Dài Tên", 0.5).Id, 0);
            LongValues();
            long today = runner.TodayNumber;
            runner.State.PassMonth = MonthPass.MonthOf(today);
            runner.State.PassPoints = 12 * MonthPass.PointsPerTier;
            Mailbox.Compensate(runner.State, today);
            Mailbox.Send(runner.State, new Letter { Id = "season-MidAutumn-2026", Kind = LetterKind.Season, Season = Season.MidAutumn, Day = today - 29 });
            Mailbox.Send(runner.State, new Letter { Id = "makeup-old", Kind = LetterKind.MakeUp, Day = today - 2 });
            Mailbox.AddMonth(runner.State, new Letter { Id = "month-full-premium", Kind = LetterKind.MonthPass, Day = today - 1, Month = runner.State.PassMonth, Premium = true, Tiers = (1 << MonthPass.Tiers) - 1 });
            screen = root.AddComponent<GardenScreen>();
            screen.Runner = runner;
            screen.Cam = cam.GetComponent<Camera>();
            screen.Raining = () => false;
            screen.Build();
            var scaler = Frame.GetComponent<CanvasScaler>();
            float scale = Mathf.Pow(pixelsW / scaler.referenceResolution.x, 1f - scaler.matchWidthOrHeight) * Mathf.Pow(pixelsH / scaler.referenceResolution.y, scaler.matchWidthOrHeight);
            canvasSize = new Vector2(pixelsW / scale, pixelsH / scale);
            pixelsPerUnit = scale;
            Device();
            screen.Shell.StartGame();
            screen.Refresh();
            Step(1.5f);
        }

        void Device()
        {
            var canvas = Frame.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            Frame.GetComponent<CanvasScaler>().enabled = false;
            canvas.scaleFactor = pixelsPerUnit;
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
            return (gen.fontSizeUsedForBestFit + 0.99f) / ppu;
        }

        void States(System.Action<string> measure)
        {
            measure("garden");
            BigNum purse = runner.State.Coins;
            runner.State.Coins = new BigNum(12);
            screen.Refresh();
            Step(0.4f);
            measure("garden, purse short");
            screen.OpenSheet(0);
            Step(0.6f);
            measure("tab 0, purse short");
            screen.CloseSheet();
            Step(0.6f);
            runner.State.Coins = purse;
            screen.Refresh();
            Step(0.4f);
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
            screen.AwayCard.Close();
            Step(0.6f);
            screen.FirstWeek.Open();
            Step(0.6f);
            Assert.IsTrue(screen.FirstWeek.IsOpen);
            measure("first week");
            screen.FirstWeek.Close();
            screen.Income.Open(runner.Defs, runner.State, runner.Mods);
            Step(0.6f);
            measure("income");
            screen.Income.Close();
            Step(0.4f);
            screen.Shell.OpenPause();
            Step(0.6f);
            measure("pause");
            root.transform.Find("Canvas/Pause/Card/Mail").GetComponent<Button>().onClick.Invoke();
            Step(0.6f);
            measure("mail");
            MoreStates(measure);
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

        static bool Visible(Text text)
        {
            float alpha = text.color.a;
            foreach (CanvasGroup group in text.GetComponentsInParent<CanvasGroup>()) alpha *= group.alpha;
            return alpha > 0.01f;
        }

        void Cut(string where, SortedSet<string> cut)
        {
            foreach (Text text in root.GetComponentsInChildren<Text>(false))
            {
                if (string.IsNullOrEmpty(text.text) || string.IsNullOrEmpty(text.text.Trim())) continue;
                if (!Visible(text) || CanvasScale(text.transform) < 0.05f) continue;
                Rect r = text.rectTransform.rect;
                if (r.width <= 0f || r.height <= 0f) continue;
                string path = Path(text.transform);
                if (Allowed(CutAllowed, path)) continue;
                Room(where, path, text, r);
                if (text.horizontalOverflow == HorizontalWrapMode.Overflow && !text.resizeTextForBestFit)
                {
                    if (text.preferredWidth > r.width + 1f && reported.Add(path)) cut.Add(where + ": " + path + " wide " + Mathf.RoundToInt(text.preferredWidth) + ">" + Mathf.RoundToInt(r.width) + " \"" + text.text.Replace("\n", "⏎") + "\"");
                }
                if (LosesLines(text))
                {
                    if (reported.Add(path)) cut.Add(where + ": " + path + " truncates lines in " + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + " \"" + text.text.Replace("\n", "⏎") + "\"");
                }
                else if (NothingShows(text))
                {
                    if (reported.Add(path)) cut.Add(where + ": " + path + " cut to nothing in " + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + " \"" + text.text.Replace("\n", "⏎") + "\"");
                }
                else if (TextFit.Height(text) > r.height + 1f)
                    if (reported.Add(path)) cut.Add(where + ": " + path + " tall " + Mathf.RoundToInt(TextFit.Height(text)) + ">" + Mathf.RoundToInt(r.height) + " \"" + text.text.Replace("\n", "⏎") + "\"");
                if (DropsNumber(text, out string number) && reported.Add(path + " number"))
                    cut.Add(where + ": " + path + " drops \"" + number + "\" from \"" + text.text.Replace("\n", "⏎") + "\" in " + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height));
                if (BreaksWord(text, out string piece) && reported.Add(path + " word"))
                    cut.Add(where + ": " + path + " breaks the word \"" + piece + "\" in " + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + " \"" + text.text.Replace("\n", "⏎") + "\"");
            }
        }

        static bool BreaksWord(Text text, out string piece)
        {
            piece = null;
            string words = text.text;
            if (text.horizontalOverflow != HorizontalWrapMode.Wrap || (text.supportRichText && words.IndexOf('<') >= 0)) return false;
            var gen = new TextGenerator();
            gen.Populate(words, InPixels(text, gen));
            IList<UILineInfo> lines = gen.lines;
            for (int i = 1; i < lines.Count; i++)
            {
                int at = lines[i].startCharIdx;
                if (at <= 0 || at >= words.Length) continue;
                char before = words[at - 1], here = words[at];
                if (char.IsWhiteSpace(before) || char.IsWhiteSpace(here) || before == '-' || before == '/' || before == '·' || !char.IsLetterOrDigit(before) || !char.IsLetterOrDigit(here)) continue;
                int from = at - 1, to = at;
                while (from > 0 && char.IsLetterOrDigit(words[from - 1])) from--;
                while (to < words.Length && char.IsLetterOrDigit(words[to])) to++;
                piece = words.Substring(from, to - from);
                return true;
            }
            return false;
        }

        static TextGenerationSettings InPixels(Text text, TextGenerator gen)
        {
            var settings = text.GetGenerationSettings(text.rectTransform.rect.size);
            if (!settings.resizeTextForBestFit) return settings;
            gen.Populate(text.text, settings);
            float ppu = settings.scaleFactor;
            settings.fontSize = gen.fontSizeUsedForBestFit;
            settings.resizeTextForBestFit = false;
            settings.generationExtents *= ppu;
            settings.scaleFactor = 1f;
            return settings;
        }

        static bool LosesLines(Text text)
        {
            if (text.verticalOverflow != VerticalWrapMode.Truncate) return false;
            var shown = new TextGenerator();
            shown.Populate(text.text, text.GetGenerationSettings(text.rectTransform.rect.size));
            var gen = new TextGenerator();
            var settings = InPixels(text, gen);
            settings.verticalOverflow = VerticalWrapMode.Overflow;
            gen.Populate(text.text, settings);
            if (shown.lineCount < gen.lineCount) return true;
            float height = 0f;
            foreach (UILineInfo line in gen.lines) height += line.height;
            return height > text.rectTransform.rect.height * text.pixelsPerUnit + 1f;
        }

        static bool NothingShows(Text text)
        {
            var gen = new TextGenerator();
            gen.Populate(text.text, text.GetGenerationSettings(text.rectTransform.rect.size));
            return gen.characterCountVisible <= 0 || gen.lineCount == 0;
        }

        static readonly Regex NumberedRow = new Regex(@"^(Letter|Task) \d+$");

        Rect CanvasRect(RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector3 a = Frame.InverseTransformPoint(corners[0]), b = Frame.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        bool Ink(Text text, out Rect ink)
        {
            var gen = new TextGenerator();
            gen.Populate(text.text, text.GetGenerationSettings(text.rectTransform.rect.size));
            float unit = 1f / Mathf.Max(0.0001f, text.pixelsPerUnit);
            bool any = false;
            float x0 = 0f, y0 = 0f, x1 = 0f, y1 = 0f;
            IList<UIVertex> verts = gen.verts;
            for (int i = 0; i < verts.Count; i++)
            {
                Vector3 local = Frame.InverseTransformPoint(text.transform.TransformPoint(verts[i].position * unit));
                if (!any) { x0 = x1 = local.x; y0 = y1 = local.y; any = true; }
                x0 = Mathf.Min(x0, local.x); x1 = Mathf.Max(x1, local.x);
                y0 = Mathf.Min(y0, local.y); y1 = Mathf.Max(y1, local.y);
            }
            ink = any ? Rect.MinMaxRect(x0, y0, x1, y1) : Rect.zero;
            return any;
        }

        static float Overlap(Rect a, Rect b) => Mathf.Min(Mathf.Max(0f, Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin)), Mathf.Max(0f, Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin)));

        void Overlaps(string where, SortedSet<string> found)
        {
            foreach (RectTransform parent in root.GetComponentsInChildren<RectTransform>(false))
            {
                var rows = new List<RectTransform>();
                foreach (Transform child in parent)
                    if (child.gameObject.activeInHierarchy && NumberedRow.IsMatch(child.name)) rows.Add((RectTransform)child);
                for (int i = 0; i < rows.Count; i++)
                    for (int k = i + 1; k < rows.Count; k++)
                    {
                        if (NumberedRow.Match(rows[i].name).Groups[1].Value != NumberedRow.Match(rows[k].name).Groups[1].Value) continue;
                        float o = Overlap(CanvasRect(rows[i]), CanvasRect(rows[k]));
                        string path = Path(rows[i]) + " & " + rows[k].name;
                        if (o > 2f && reported.Add(path)) found.Add(where + ": " + path + " overlap by " + Mathf.RoundToInt(o));
                    }
            }
            var closes = new List<RectTransform>();
            foreach (Button button in root.GetComponentsInChildren<Button>(false))
                if (button.name == "Close" && CanvasScale(button.transform) >= 0.05f) closes.Add((RectTransform)button.transform);
            foreach (Text text in root.GetComponentsInChildren<Text>(false))
            {
                if (string.IsNullOrEmpty(text.text) || string.IsNullOrEmpty(text.text.Trim())) continue;
                if (!Visible(text) || CanvasScale(text.transform) < 0.05f) continue;
                if (Ink(text, out Rect drawn))
                    foreach (RectTransform close in closes)
                    {
                        if (text.transform.IsChildOf(close) || !text.transform.IsChildOf(close.parent)) continue;
                        float under = Overlap(drawn, CanvasRect(close));
                        string at = Path(text.transform) + " under " + Path(close);
                        if (under > 4f && reported.Add(at)) found.Add(where + ": " + at + " by " + Mathf.RoundToInt(under) + " \"" + text.text.Replace("\n", "⏎") + "\"");
                    }
                RectTransform row = null;
                for (Transform p = text.transform.parent; p != null && p != Frame; p = p.parent)
                {
                    if (p.name.EndsWith("Badge")) { row = null; break; }
                    if (row == null && NumberedRow.IsMatch(p.name)) row = (RectTransform)p;
                }
                if (row == null || !Ink(text, out Rect ink)) continue;
                Rect box = CanvasRect(row);
                float spill = Mathf.Max(Mathf.Max(box.xMin - ink.xMin, ink.xMax - box.xMax), Mathf.Max(box.yMin - ink.yMin, ink.yMax - box.yMax));
                string path = Path(text.transform);
                if (spill > 2f && reported.Add(path)) found.Add(where + ": " + path + " leaves its row by " + Mathf.RoundToInt(spill) + " \"" + text.text.Replace("\n", "⏎") + "\"");
            }
        }

        void Badges(SortedSet<string> found)
        {
            foreach (Text text in root.GetComponentsInChildren<Text>(true))
            {
                Transform badge = text.transform.parent;
                if (badge == null || !badge.name.EndsWith("Badge")) continue;
                string before = text.text;
                if (!string.IsNullOrEmpty(before) && !Regex.IsMatch(before, @"^\d*$")) continue;
                text.text = "99";
                var gen = new TextGenerator();
                var settings = text.GetGenerationSettings(text.rectTransform.rect.size);
                settings.verticalOverflow = VerticalWrapMode.Overflow;
                gen.Populate(text.text, settings);
                bool fits = Ink(text, out Rect ink);
                Rect box = CanvasRect((RectTransform)badge);
                text.text = before;
                if (gen.lineCount > 1) found.Add(Path(text.transform) + " breaks \"99\" onto " + gen.lineCount + " lines");
                else if (!fits || ink.width > box.width + 2f) found.Add(Path(text.transform) + " \"99\" is " + Mathf.RoundToInt(ink.width) + " wide in a " + Mathf.RoundToInt(box.width) + " badge");
            }
        }

        void Folds(string where, SortedSet<string> found)
        {
            foreach (ScrollRect scroll in root.GetComponentsInChildren<ScrollRect>(false))
            {
                if (!scroll.vertical || scroll.content == null) continue;
                if (!Path(scroll.transform).StartsWith("Canvas/Pause/") && !Path(scroll.transform).StartsWith("Canvas/Mail/")) continue;
                if (CanvasScale(scroll.transform) < 0.05f) continue;
                Rect view = CanvasRect(scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform);
                if (view.height <= 1f) { if (reported.Add(Path(scroll.transform))) found.Add(where + ": " + Path(scroll.transform) + " has no room for any row"); continue; }
                bool hidden = false, peeks = false;
                foreach (Transform child in scroll.content)
                {
                    if (!child.gameObject.activeInHierarchy || child.GetComponent<Scrollbar>() != null) continue;
                    Rect r = CanvasRect((RectTransform)child);
                    if (r.height <= 1f) continue;
                    if (r.yMax <= view.yMin + 1f) hidden = true;
                    else if (r.yMin < view.yMin - 1f)
                    {
                        float shown = r.yMax - view.yMin, under = view.yMin - r.yMin;
                        if (shown >= Mathf.Min(24f, 0.15f * r.height) && under >= Mathf.Min(24f, 0.15f * r.height)) peeks = true;
                        else hidden = true;
                    }
                }
                Scrollbar bar = scroll.verticalScrollbar;
                bool cue = peeks || (bar != null && bar.gameObject.activeInHierarchy && bar.handleRect != null && bar.handleRect.gameObject.activeInHierarchy);
                string path = Path(scroll.transform);
                if (hidden && !cue && reported.Add(path)) found.Add(where + ": " + path + " hides rows below its fold with no scrollbar and no row cut by the edge");
            }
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
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", true, 1536f, 2048f)]
        [TestCase("en", true, 1536f, 2048f)]
        [TestCase("en", true, 1200f, 1920f)]
        public void Every_Text_Reads_At_Least_The_Floor_Size(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var small = new SortedSet<string>();
            States(Filled(where => SmallTexts(where, false, small)));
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
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", true, 1536f, 2048f)]
        [TestCase("en", true, 1536f, 2048f)]
        [TestCase("en", true, 1200f, 1920f)]
        [TestCase("vi", false, 1080f, 2340f)]
        [TestCase("en", false, 1080f, 2340f)]
        [TestCase("vi", true, 1080f, 2340f)]
        [TestCase("en", true, 1080f, 2340f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", true, 1080f, 2400f)]
        [TestCase("vi", false, 720f, 1600f)]
        [TestCase("en", false, 720f, 1600f)]
        [TestCase("vi", true, 720f, 1600f)]
        [TestCase("en", true, 720f, 1600f)]
        [Timeout(600000)]
        public void Every_Text_Fits_Its_Box_Without_Being_Cut(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var cut = new SortedSet<string>();
            States(where => Scrolled(where, Filled(w => Cut(w, cut))));
            WriteRoom("fits-" + locale + (large ? "-large-" : "-") + Mathf.RoundToInt(pixelsW) + "x" + Mathf.RoundToInt(pixelsH));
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

        void HudTextCuts(SortedSet<string> found)
        {
            RectTransform hud = (RectTransform)root.transform.Find("Canvas/Hud");
            foreach (Text text in hud.GetComponentsInChildren<Text>(false))
            {
                if (string.IsNullOrEmpty(text.text) || !Visible(text) || text.rectTransform.rect.width <= 0f) continue;
                string path = Path(text.transform);
                if (text.horizontalOverflow == HorizontalWrapMode.Overflow && !text.resizeTextForBestFit && text.preferredWidth > text.rectTransform.rect.width + 1f)
                    found.Add(path + " wide " + Mathf.RoundToInt(text.preferredWidth) + ">" + Mathf.RoundToInt(text.rectTransform.rect.width) + " \"" + text.text + "\"");
                if (LosesLines(text)) found.Add(path + " truncates lines \"" + text.text + "\"");
            }
        }

        void SetCanvasWidth(float width)
        {
            canvasSize = new Vector2(width, canvasSize.y);
            Frame.sizeDelta = canvasSize;
            Canvas.ForceUpdateCanvases();
            screen.Refresh();
            Step(0.1f);
        }

        [TestCase("en", false, 720f, 1600f)]
        [TestCase("vi", false, 720f, 1600f)]
        [TestCase("en", false, 750f, 1334f)]
        [TestCase("vi", false, 750f, 1334f)]
        [TestCase("en", false, 1080f, 2340f)]
        [TestCase("vi", false, 1080f, 2340f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", false, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("vi", true, 1080f, 1920f)]
        public void Hud_Text_Fits_At_Narrow_Widths(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            if (pixelsW < 900f) SetCanvasWidth(pixelsW);
            var found = new SortedSet<string>();
            HudTextCuts(found);
            Assert.IsEmpty(found, found.Count + " HUD texts cut at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", found));
        }

        [TestCase(false, false, 720f, 1600f)]
        [TestCase(false, true, 720f, 1600f)]
        [TestCase(true, false, 720f, 1600f)]
        [TestCase(true, true, 720f, 1600f)]
        [TestCase(false, false, 750f, 1334f)]
        [TestCase(false, true, 750f, 1334f)]
        [TestCase(true, false, 750f, 1334f)]
        [TestCase(true, true, 750f, 1334f)]
        [TestCase(false, false, 1080f, 1920f)]
        [TestCase(false, true, 1080f, 1920f)]
        [TestCase(true, false, 1080f, 1920f)]
        [TestCase(true, true, 1080f, 1920f)]
        [TestCase(false, false, 1080f, 2340f)]
        [TestCase(false, true, 1080f, 2340f)]
        [TestCase(true, false, 1080f, 2340f)]
        [TestCase(true, true, 1080f, 2340f)]
        [TestCase(false, false, 1080f, 2400f)]
        [TestCase(false, true, 1080f, 2400f)]
        [TestCase(true, false, 1080f, 2400f)]
        [TestCase(true, true, 1080f, 2400f)]
        public void Active_Hud_Hit_Areas_Do_Not_Overlap(bool large, bool fair, float pixelsW, float pixelsH)
        {
            Build("vi", large, pixelsW, pixelsH);
            if (pixelsW < 900f) SetCanvasWidth(pixelsW);
            runner.DayClock = () => GiftCodes.Day(2027, 5, Fairs.StartDay + (fair ? 0 : Fairs.Days));
            screen.Refresh();
            screen.FairCard.RefreshChip();
            Step(0.1f);
            Assert.AreEqual(fair, screen.FairCard.ChipShown, "the fair chip matches the requested state");
            RectTransform hud = (RectTransform)root.transform.Find("Canvas/Hud");
            var targets = new List<Component>();
            foreach (Component target in Tappables(hud.gameObject))
            {
                if (!target.gameObject.activeInHierarchy) continue;
                Rect area = TouchArea(target);
                if (area.width > 0f && area.height > 0f) targets.Add(target);
            }
            var overlaps = new SortedSet<string>();
            for (int i = 0; i < targets.Count; i++)
                for (int j = i + 1; j < targets.Count; j++)
                {
                    float overlap = Overlap(TouchArea(targets[i]), TouchArea(targets[j]));
                    if (overlap > 0.01f) overlaps.Add(Path(targets[i].transform) + " & " + Path(targets[j].transform) + " overlap by " + Mathf.RoundToInt(overlap));
                }
            Assert.IsEmpty(overlaps, overlaps.Count + " active HUD hit-target pairs overlap at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + (large ? " large" : "") + (fair ? " fair" : "") + ":\n" + string.Join("\n", overlaps));
        }

        [TestCase("en", true, 720f, 1600f)]
        [TestCase("en", true, 750f, 1334f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 2340f)]
        [TestCase("en", true, 1080f, 2400f)]
        [TestCase("vi", true, 720f, 1600f)]
        [TestCase("vi", true, 750f, 1334f)]
        [TestCase("vi", true, 1080f, 1920f)]
        [TestCase("vi", true, 1080f, 2340f)]
        [TestCase("vi", true, 1080f, 2400f)]
        [TestCase("en", false, 720f, 1600f)]
        [TestCase("en", false, 750f, 1334f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 2340f)]
        [TestCase("en", false, 1080f, 2400f)]
        [TestCase("vi", false, 720f, 1600f)]
        [TestCase("vi", false, 750f, 1334f)]
        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("vi", false, 1080f, 2340f)]
        [TestCase("vi", false, 1080f, 2400f)]
        public void Garden_Pad_Labels_Keep_Clear_Of_Station_Plates(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            if (pixelsW < 900f) SetCanvasWidth(pixelsW);
            runner.State.Rabbits.Clear();
            runner.State.Plots = runner.State.Levels.Length;
            for (int i = 0; i < runner.State.Levels.Length; i++) runner.State.Levels[i] = 1;
            screen.Refresh();
            Step(0.1f);
            var tags = new List<RectTransform>();
            var plates = new List<RectTransform>();
            Transform content = root.transform.Find("Canvas/Garden/Content");
            foreach (Transform child in content)
            {
                if (!child.name.EndsWith(" Front") || !child.gameObject.activeInHierarchy) continue;
                Transform tag = child.Find("Pad/Tag");
                if (tag != null && tag.gameObject.activeInHierarchy) tags.Add((RectTransform)tag);
                Transform plate = child.Find("Level");
                if (plate != null && plate.gameObject.activeInHierarchy) plates.Add((RectTransform)plate);
            }
            Assert.Greater(tags.Count, 1, "the test covers several open station pads");
            Assert.Greater(plates.Count, 1, "the test covers the station plates");
            var found = new SortedSet<string>();
            int bars = 0;
            foreach (RectTransform tag in tags)
            {
                Text label = tag.Find("Text").GetComponent<Text>();
                Transform plus = tag.Find("Plus");
                if (plus == null || !plus.gameObject.activeInHierarchy) { found.Add(Path(tag) + " shows no plus"); continue; }
                foreach (Text words in new[] { label, plus.Find("Text").GetComponent<Text>() })
                {
                    float size = DrawnSize(words) * CanvasScale(words.transform);
                    if (size + Slack < UiKit.TextFloor) found.Add(Path(words.transform) + " reads at " + size.ToString("0.#") + " under the floor " + UiKit.TextFloor);
                }
                var gen = new TextGenerator();
                gen.Populate(label.text, label.GetGenerationSettings(label.rectTransform.rect.size));
                for (int i = 0; i < gen.lineCount; i++)
                {
                    int from = gen.lines[i].startCharIdx, to = i + 1 < gen.lineCount ? gen.lines[i + 1].startCharIdx : label.text.Length;
                    string line = label.text.Substring(from, to - from).Trim();
                    if (line.Length <= 1) found.Add(Path(label.transform) + " leaves \"" + line + "\" alone on line " + (i + 1) + " of \"" + label.text.Replace("\n", "⏎") + "\"");
                }
                if (gen.lineCount > 2) found.Add(Path(label.transform) + " wraps onto " + gen.lineCount + " lines");
                foreach (RectTransform part in new[] { tag, (RectTransform)plus })
                {
                    Rect area = CanvasRect(part);
                    foreach (RectTransform plate in plates)
                    {
                        Transform bar = plate.Find("Bar");
                        if (bar == null || !bar.gameObject.activeInHierarchy) continue;
                        if (part == tag && tag.IsChildOf(plate.parent)) bars++;
                        float across = Overlap(area, CanvasRect((RectTransform)bar));
                        if (across > 0.5f) found.Add(Path(part) + " crosses " + Path(bar) + " by " + Mathf.RoundToInt(across));
                    }
                }
            }
            Assert.Greater(bars, 0, "the test covers a pad whose station shows a progress bar");
            Assert.IsEmpty(found, found.Count + " garden pad labels collide at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", found));
        }

        [TestCase("vi", false, 1080f, 1920f)]
        [TestCase("en", false, 1080f, 1920f)]
        [TestCase("en", true, 1080f, 1920f)]
        [TestCase("vi", false, 1536f, 2048f)]
        [TestCase("en", true, 1536f, 2048f)]
        [TestCase("vi", true, 1200f, 1920f)]
        public void No_Rows_Overlap_Or_Spill_And_No_Fold_Hides_Rows_Without_A_Cue(string locale, bool large, float pixelsW, float pixelsH)
        {
            Build(locale, large, pixelsW, pixelsH);
            var found = new SortedSet<string>();
            States(Filled(where => { Overlaps(where, found); Folds(where, found); }));
            Assert.IsEmpty(found, found.Count + " overlaps or silent folds at " + Mathf.RoundToInt(canvasSize.x) + "x" + Mathf.RoundToInt(canvasSize.y) + " " + locale + (large ? " large" : "") + ":\n" + string.Join("\n", found));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Every_Count_Badge_Holds_Two_Digits_On_One_Line(bool large)
        {
            Build("vi", large, 1080f, 1920f);
            var found = new SortedSet<string>();
            Badges(found);
            Assert.IsEmpty(found, found.Count + " badges wrap or spill" + (large ? " in large text" : "") + ":\n" + string.Join("\n", found));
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
