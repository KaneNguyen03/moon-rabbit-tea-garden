import json
import os
import shutil
import subprocess
import sys
import tempfile
import unittest

HERE = os.path.dirname(os.path.abspath(__file__))
SCRIPT = os.path.join(HERE, "conventions.py")
sys.path.insert(0, HERE)
import conventions


class Counting(unittest.TestCase):
    def counts(self, text, path="Assets/VuonTra/Game/Probe.cs"):
        return conventions.count(path, text)

    def test_line_block_and_trailing_comments_count(self):
        self.assertEqual(self.counts("// a\nint x = 1; /* b */\nint y; // c\n").get("comment"), 3)

    def test_comment_markers_inside_strings_do_not_count(self):
        text = 'var u = "https://x/*y*/"; var v = @"a//b""c"; var w = $"{n}//"; char s = \'/\';\n'
        self.assertEqual(self.counts(text), {})

    def test_multiline_empty_catch_is_a_workaround(self):
        text = "void Save() { try { Read(); } catch (System.Exception)\n{\n}\n}\n"
        self.assertEqual(self.counts(text).get("workaround"), 1)

    def test_catch_holding_only_a_comment_is_a_workaround(self):
        text = "try { Read(); }\ncatch\n{\n    // nothing to do\n}\n"
        self.assertEqual(self.counts(text).get("workaround"), 1)

    def test_catch_that_logs_is_fine(self):
        self.assertNotIn("workaround", self.counts("try { Read(); } catch (Exception e) { Log(e); }\n"))

    def test_unity_update_counts_but_a_parameterized_update_does_not(self):
        self.assertEqual(self.counts("void Update() { }\npublic void Update(float dt) { }\n").get("per-frame-update"), 1)

    def test_event_invoke_is_not_invoke_by_name(self):
        self.assertEqual(self.counts("Changed?.Invoke(1); handler.Invoke(); Invoke(\"Go\", 0f);\n").get("workaround"), 1)

    def test_game_only_rules_skip_core(self):
        self.assertEqual(self.counts("var a = Mathf.Sin(1);\n", "Assets/VuonTra/Core/Probe.cs"), {})

    def test_reading_the_device_clock_in_game_or_core_counts(self):
        text = "var a = DateTime.Now; var b = System.DateTimeOffset.UtcNow; var c = DateTime . Today; var d = DateTimeOffset.Now;\n"
        self.assertEqual(self.counts(text).get("wall-clock"), 4)
        self.assertEqual(self.counts(text, "Assets/VuonTra/Core/Probe.cs").get("wall-clock"), 4)

    def test_the_wall_clock_seam_and_other_dates_do_not_count(self):
        text = 'var a = runner.WallClock(); var b = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero); var s = "DateTime.Now"; var n = DateTime.NowAndThen;\n'
        self.assertEqual(self.counts(text), {})

    def test_a_clock_read_inside_an_interpolated_string_counts(self):
        self.assertEqual(self.counts('var a = $"{DateTimeOffset.UtcNow:O}"; var b = $@"at {DateTime.Now.Hour}h";\n').get("wall-clock"), 2)
        self.assertEqual(self.counts('var a = $"{{DateTime.Now}} {name}"; var b = "{DateTime.Now}";\n'), {})
        self.assertEqual(self.counts("var a = $\"{amount:'DateTime.Now' 0.00}\";\n"), {})
        self.assertEqual(self.counts('var a = $"{/* source: wall */ DateTimeOffset.UtcNow:O}";\n').get("wall-clock"), 1)
        self.assertEqual(self.counts('var a = $"{amount:\'/*\'} {DateTimeOffset.UtcNow:O}";\n').get("wall-clock"), 1)
        self.assertEqual(self.counts('var a = $"{amount:\'//\'} {DateTimeOffset.UtcNow:O}";\n').get("wall-clock"), 1)
        self.assertEqual(self.counts('var s = $"{new Dictionary<int,int>{{1,2}}.ContainsKey(DateTime.Now.Day)}";\n').get("wall-clock"), 1)
        self.assertEqual(self.counts('var s = $"{(int)\'\\\'\':0} {DateTimeOffset.UtcNow:O}";\n').get("wall-clock"), 1)

    def test_only_the_device_clock_file_may_read_the_device_clock(self):
        text = "public static DateTimeOffset Now() => DateTimeOffset.Now;\n"
        self.assertEqual(self.counts(text, "Assets/VuonTra/Game/DeviceClock.cs"), {})
        self.assertEqual(self.counts(text, "Assets/VuonTra/Game/UI/DeviceClock.cs").get("wall-clock"), 1)

    def test_the_wall_clock_rule_leaves_tests_and_editor_tools_alone(self):
        text = "long now = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();\n"
        self.assertEqual(self.counts(text, "Assets/VuonTra/Editor/Probe.cs"), {})
        self.assertEqual(self.counts(text, "Assets/Tests/EditMode/Probe.cs"), {})


class SlowTests(unittest.TestCase):
    def slow(self, text, path="Assets/Tests/EditMode/ProbeTests.cs"):
        return conventions.count(path, text).get("slow-test-without-timeout", 0)

    def test_a_slow_test_with_no_timeout_counts(self):
        text = 'class T\n{\n    [Category("Slow")]\n    [Test]\n    public void Long() { }\n}\n'
        self.assertEqual(self.slow(text), 1)

    def test_a_timeout_in_the_same_section_or_a_separate_one_covers_it(self):
        text = ('class T\n{\n    [Test, Category("Slow"), Timeout(3600000)]\n    public void A() { }\n\n'
                '    [Category("Slow")]\n    [Timeout(600_000)]\n    [Test]\n    public void B() { }\n}\n')
        self.assertEqual(self.slow(text), 0)

    def test_a_timeout_under_ten_minutes_does_not_cover_it(self):
        text = 'class T\n{\n    [Test, Category("Slow"), Timeout(300000)]\n    public void Long() { }\n}\n'
        self.assertEqual(self.slow(text), 1)

    def test_a_class_timeout_covers_its_methods_past_a_nested_class(self):
        text = ('[Category("Slow")]\n[Timeout(600000)]\npublic partial class T\n{\n'
                '    sealed class Run { int[] a = new int[2]; }\n\n'
                '    [Test, Category("Slow")]\n    public void Long() { var s = "}"; }\n}\n')
        self.assertEqual(self.slow(text), 0)

    def test_a_class_timeout_does_not_reach_a_slow_test_after_the_class_ends(self):
        text = ('[Timeout(600000)]\nclass Covered { }\n\n'
                'class Other\n{\n    [Test, Category("Slow")]\n    public void Long() { }\n}\n')
        self.assertEqual(self.slow(text), 1)

    def test_a_slow_class_without_a_timeout_counts_once(self):
        text = '[Category("Slow")]\npublic class T\n{\n    [Test]\n    public void Long() { }\n}\n'
        self.assertEqual(self.slow(text), 1)

    def test_other_categories_comments_and_strings_do_not_count(self):
        text = ('class T\n{\n    [Test, Category("Graphics")]\n    public void A() { }\n\n'
                '    // [Category("Slow")]\n    [Test]\n    public void B() { var s = "[Category(\\"Slow\\")]"; }\n}\n')
        self.assertEqual(self.slow(text), 0)

    def test_the_rule_reads_only_tests(self):
        text = 'class T\n{\n    [Category("Slow")]\n    public void Long() { }\n}\n'
        self.assertEqual(self.slow(text, "Assets/VuonTra/Core/Probe.cs"), 0)


class Repository(unittest.TestCase):
    def setUp(self):
        self.root = os.path.realpath(tempfile.mkdtemp())
        os.makedirs(os.path.join(self.root, "tools"))
        os.makedirs(os.path.join(self.root, "Assets/VuonTra/Game"))
        shutil.copy(SCRIPT, os.path.join(self.root, "tools/conventions.py"))
        self.git("init", "-q")
        self.git("config", "user.email", "t@t")
        self.git("config", "user.name", "t")
        self.write("Assets/VuonTra/Game/Old.cs", "// old\nclass Old {}\n")
        self.write("tools/conventions.baseline", "comment\tAssets/VuonTra/Game/Old.cs\t1\n")
        self.git("add", "-A")
        self.git("commit", "-qm", "base")

    def tearDown(self):
        shutil.rmtree(self.root)

    def git(self, *args):
        subprocess.run(["git", "-C", self.root, *args], check=True, capture_output=True)

    def write(self, path, text):
        full = os.path.join(self.root, path)
        os.makedirs(os.path.dirname(full), exist_ok=True)
        with open(full, "w", encoding="utf-8") as f:
            f.write(text)

    def run_script(self, *args, stdin=None):
        return subprocess.run([sys.executable, "-I", os.path.join(self.root, "tools/conventions.py"), *args],
                              cwd=self.root, input=stdin, capture_output=True, text=True).returncode

    def test_known_violations_pass_and_a_new_one_fails(self):
        self.assertEqual(self.run_script(), 0)
        self.write("Assets/VuonTra/Game/New.cs", "class New { int x; /* new */ }\n")
        self.git("add", "-A")
        self.assertEqual(self.run_script(), 1)

    def test_missing_baseline_fails_closed(self):
        os.remove(os.path.join(self.root, "tools/conventions.baseline"))
        self.assertEqual(self.run_script(), 2)
        self.assertEqual(self.run_script("Assets/VuonTra/Game/Old.cs"), 2)

    def test_vietnamese_file_names_are_scanned(self):
        self.write("Assets/VuonTra/Game/Thỏ.cs", "// new\nclass Tho {}\n")
        self.git("add", "-A")
        self.assertEqual(self.run_script(), 1)

    def test_staged_snapshot_is_checked_not_the_working_tree(self):
        self.write("Assets/VuonTra/Game/Probe.cs", "class Probe {}\n// new\n")
        self.git("add", "-A")
        self.write("Assets/VuonTra/Game/Probe.cs", "class Probe {}\n")
        self.assertEqual(self.run_script("--staged"), 1)

    def test_raised_baseline_in_the_index_fails_even_if_the_working_copy_is_restored(self):
        self.write("tools/conventions.baseline", "comment\tAssets/VuonTra/Game/Old.cs\t9\n")
        self.git("add", "-A")
        self.write("tools/conventions.baseline", "comment\tAssets/VuonTra/Game/Old.cs\t1\n")
        self.assertEqual(self.run_script("--since", "HEAD", "--index"), 1)
        self.assertEqual(self.run_script("--since", "HEAD"), 0)

    def test_lower_only_goes_down(self):
        self.write("Assets/VuonTra/Game/Old.cs", "class Old {}\n")
        self.assertEqual(self.run_script("--lower"), 0)
        with open(os.path.join(self.root, "tools/conventions.baseline")) as f:
            self.assertEqual(f.read(), "")

    def test_hook_blocks_the_baseline_through_any_path_spelling(self):
        for path in ("tools/conventions.baseline", "tools/../tools/conventions.baseline", "./tools/./conventions.baseline"):
            event = json.dumps({"hook_event_name": "PreToolUse",
                                "tool_input": {"file_path": os.path.join(self.root, path)}})
            self.assertEqual(self.run_script("--hook", stdin=event), 2, path)

    def test_hook_checks_an_edited_file_through_a_dotted_path(self):
        self.write("Assets/VuonTra/Game/Probe.cs", "// new\nclass Probe {}\n")
        event = json.dumps({"hook_event_name": "PostToolUse",
                            "tool_input": {"file_path": os.path.join(self.root, "Assets/./VuonTra/Game/Probe.cs")}})
        self.assertEqual(self.run_script("--hook", stdin=event), 2)


if __name__ == "__main__":
    unittest.main()
