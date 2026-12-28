import os
import shutil
import stat
import subprocess
import sys
import tempfile
import unittest

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import play_tests

ROOT = play_tests.ROOT

SOURCE = """using NUnit.Framework;

namespace VuonTra.Core.Tests
{
    [Category("PlayMode")]
    public class ReopenTests
    {
        const string Brace = "{";

        [SetUp]
        public void SetUp() { }

        [UnityTest]
        public IEnumerator The_Sheet_Opens([Values(false, true)] bool late)
        {
            yield return new EnterPlayMode();
        }

        [UnityTest, Category("Slow")]
        public IEnumerator A_Long_Night()
        {
            yield return new EnterPlayMode();
        }

        [Test, Category("Graphics")] public void A_Picture() { }

        public void A_Helper() { }
    }

    public class ShopTests
    {
        [Test]
        public void The_Shop_Opens() { }
    }
}
"""

UNMARKED = """namespace VuonTra.Core.Tests
{
    public class ForgottenTests
    {
        [UnityTest]
        public IEnumerator Plays()
        {
            yield return new EnterPlayMode();
        }
    }
}
"""

FAKE_UNITY = """#!/bin/bash
results=; log=; category=; tests=0; previous=
for arg in "$@"; do
  case "$previous" in
    -testResults) results=$arg ;;
    -logFile) log=$arg ;;
    -testCategory) category=$arg ;;
  esac
  [ "$arg" = -runTests ] && tests=1
  previous=$arg
done
[ -z "$log" ] || : > "$log"
[ $tests -eq 1 ] || exit 0
echo "start $category" >> "$FAKE_STARTS"
printf '%s\\n' "$*" >> "$FAKE_STARTS.args"
case "$category" in PlayMode*) plan=$FAKE_PLAY ;; *) plan=$FAKE_MAIN ;; esac
read -r total passed failed code <<<"$plan"
case "$total" in
  crash) ;;
  cut) printf '<?xml' > "$results" ;;
  *) printf '<test-run total="%s" passed="%s" failed="%s">\\n' "$total" "$passed" "$failed" > "$results" ;;
esac
sleep 0.1
echo "end $category" >> "$FAKE_STARTS"
exit "${code:-0}"
"""

PREFIX = "VuonTra.Core.Tests.ReopenTests."


class Folder(unittest.TestCase):
    def setUp(self):
        self.root = tempfile.mkdtemp(prefix="play-tests-")
        self.addCleanup(shutil.rmtree, self.root, ignore_errors=True)
        self.tests = os.path.join(self.root, "Assets", "Tests", "EditMode")
        os.makedirs(self.tests)
        self.write(os.path.join(self.tests, "ReopenTests.cs"), SOURCE)

    def write(self, path, text, run=False):
        with open(path, "w") as handle:
            handle.write(text)
        if run:
            os.chmod(path, os.stat(path).st_mode | stat.S_IXUSR)


class PlayTestsTest(Folder):
    def test_only_the_tests_of_a_marked_class_are_named(self):
        self.assertEqual([PREFIX + "The_Sheet_Opens", PREFIX + "A_Long_Night", PREFIX + "A_Picture"], play_tests.play_tests(self.tests))

    def test_skipped_categories_are_left_out(self):
        self.assertEqual([PREFIX + "The_Sheet_Opens"], play_tests.play_tests(self.tests, ["Slow", "Graphics"]))

    def test_a_filter_is_answered_yes_no_or_only_unity_can_tell(self):
        names = play_tests.play_tests(self.tests)
        self.assertEqual((play_tests.SURE, names), play_tests.choose(names))
        self.assertEqual((play_tests.SURE, [PREFIX + "A_Picture"]), play_tests.choose(names, "ShopTests|A_Pic"))
        self.assertEqual((play_tests.NONE, []), play_tests.choose(names, "ShopTests"))
        for unclear in ("The_Sheet_Opens\\(True\\)", "!ShopTests", "ShopTests;ReopenTests", "(?<name>Reopen"):
            self.assertEqual((play_tests.MAYBE, []), play_tests.choose(names, unclear), unclear)

    def test_a_class_that_enters_play_mode_without_the_mark_is_reported(self):
        self.assertEqual([], play_tests.unmarked(self.tests))
        self.write(os.path.join(self.tests, "ForgottenTests.cs"), UNMARKED)
        self.assertEqual(["VuonTra.Core.Tests.ForgottenTests"], play_tests.unmarked(self.tests))

    def test_the_project_marks_every_class_that_enters_play_mode(self):
        self.assertEqual([], play_tests.unmarked())
        self.assertTrue(any(".AwayReopenTests." in name for name in play_tests.play_tests()))


class PlayProcessTest(Folder):
    def setUp(self):
        super().setUp()
        tools = os.path.join(self.root, "tools")
        os.makedirs(tools)
        for name in ("unity-env.sh", "test.sh", "verify.sh", "play_tests.py", "gpu_tests.py", "test_areas.py"):
            shutil.copy2(os.path.join(ROOT, "tools", name), os.path.join(tools, name))
        self.write(os.path.join(tools, "unity-gate.sh"), "#!/bin/bash\n[ \"$1\" = held ]\n", run=True)
        for name in ("conventions.py", "test_test_areas.py"):
            self.write(os.path.join(tools, name), "")
        self.write(os.path.join(tools, "test-areas.tsv"), "")
        self.unity = os.path.join(self.root, "Unity")
        self.write(self.unity, FAKE_UNITY, run=True)
        self.log = os.path.join(self.root, "starts")

    def run_tool(self, *args, main="5 5 0 0", play="3 3 0 0", gentle="0"):
        for path in (self.log, self.log + ".args"):
            if os.path.exists(path):
                os.remove(path)
        env = {key: value for key, value in os.environ.items() if key != "UNITY_EXE"}
        env.update(UNITY=self.unity, HOME=self.root, UNITY_WSL="0", UNITY_GENTLE=gentle, UNITY_PLAIN=self.unity,
                   FAKE_STARTS=self.log, FAKE_MAIN=main, FAKE_PLAY=play)
        return subprocess.run([os.path.join(self.root, "tools", args[0]), *args[1:]], env=env, cwd=self.root,
                              capture_output=True, text=True, timeout=60)

    def starts(self):
        if not os.path.exists(self.log):
            return []
        with open(self.log) as handle:
            return handle.read().splitlines()

    def passes(self, result, *texts):
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        for text in texts:
            self.assertIn(text, result.stdout)

    def fails(self, result, *texts):
        self.assertNotEqual(result.returncode, 0, result.stdout + result.stderr)
        for text in texts:
            self.assertIn(text, result.stdout)

    def test_both_tools_run_the_play_tests_after_the_others_and_add_the_counts(self):
        slow = ["start !PlayMode", "end !PlayMode", "start PlayMode", "end PlayMode"]
        fast = [line + ";!Slow" for line in slow]
        for command, expected in ((("test.sh", "."), slow), (("test.sh", "--fast", "."), fast),
                                  (("verify.sh",), slow), (("verify.sh", "--fast"), fast)):
            result = self.run_tool(*command, play="3 3 0 0")
            self.assertIn("ok (8/8, 3 of them in a play-mode process", result.stdout, command)
            self.assertEqual(expected, self.starts(), command)

    def test_verify_fast_is_green_with_both_and_red_when_either_fails(self):
        self.passes(self.run_tool("verify.sh", "--fast"), "RESULT   GREEN")
        self.fails(self.run_tool("verify.sh", "--fast", main="5 4 1 2"), "FAIL (7/8 passed, 1 failed)", "RESULT   RED")
        self.assertEqual(4, len(self.starts()))
        self.fails(self.run_tool("verify.sh", "--fast", main="0 0 0 0"), "RESULT   RED")

    def test_a_play_process_that_fails_crashes_or_finds_too_little_fails_both_tools(self):
        for play, reason in (("3 2 1 2", "play mode: 1 failed"), ("crash 0 0 134", "play mode: no results, Unity exit 134"),
                             ("cut 0 0 0", "play mode: Unity ran 0 tests"), ("0 0 0 0", "play mode: Unity ran 0 tests, at least 2 were expected"),
                             ("1 1 0 0", "play mode: Unity ran 1 tests, at least 2"), ("3 3 0 3", "play mode: Unity exit 3")):
            for command in (("test.sh", "--fast", "."), ("verify.sh", "--fast")):
                self.fails(self.run_tool(*command, play=play), "FAIL (", reason)

    def test_an_old_result_does_not_stand_in_for_a_crash(self):
        self.passes(self.run_tool("test.sh", "ReopenTests"))
        self.fails(self.run_tool("test.sh", "ReopenTests", play="crash 0 0 1"), "no results")

    def test_a_name_that_only_play_tests_carry_is_enough(self):
        self.passes(self.run_tool("test.sh", "ReopenTests", main="0 0 0 0"), "test: ok (3/3, 3 of them in a play-mode process")
        with open(self.log + ".args") as handle:
            self.assertEqual(2, handle.read().count("-testFilter ReopenTests"))
        self.fails(self.run_tool("test.sh", "ReopenTests", main="cut 0 0 0"), "test: FAIL (3/3 passed")

    def test_a_filter_without_play_tests_starts_unity_once(self):
        self.passes(self.run_tool("test.sh", "ShopTests"), "test: ok (5/5, ")
        self.assertEqual(["start !PlayMode", "end !PlayMode"], self.starts())

    def test_a_filter_only_unity_can_read_starts_the_play_process_too(self):
        self.passes(self.run_tool("test.sh", "ShopTests|The_Sheet_Opens\\(True\\)", play="1 1 0 0"), "test: ok (6/6, 1 of them")
        self.passes(self.run_tool("test.sh", "!ReopenTests", play="0 0 0 0"), "test: ok (5/5, ")
        self.assertEqual(4, len(self.starts()))
        self.fails(self.run_tool("test.sh", "!ReopenTests", play="cut 0 0 0"), "play mode: 1 failed")

    def test_a_list_that_cannot_be_made_fails(self):
        for broken in ("raise SystemExit(7)\n", "raise ValueError\n"):
            self.write(os.path.join(self.root, "tools", "play_tests.py"), broken)
            self.fails(self.run_tool("test.sh", "."), "could not list the play-mode tests")
            self.fails(self.run_tool("verify.sh", "--fast"), "could not list the play-mode tests")

    def test_an_unmarked_class_fails_verify(self):
        self.write(os.path.join(self.tests, "ForgottenTests.cs"), UNMARKED)
        self.fails(self.run_tool("verify.sh", "--fast"), "FAIL (see Logs/play-tests.log)", "RESULT   RED")

    def test_an_unknown_option_does_not_run_everything(self):
        result = self.run_tool("test.sh", "--everything")
        self.assertEqual((64, []), (result.returncode, self.starts()))

    def test_a_gentle_run_leaves_graphics_tests_out_of_both(self):
        self.passes(self.run_tool("test.sh", "--fast", ".", play="1 1 0 0", gentle="1"), "test: ok (6/6, 1 of them")
        self.assertEqual(["start !PlayMode;!Slow;!Graphics", "start PlayMode;!Slow;!Graphics"], self.starts()[::2])


if __name__ == "__main__":
    unittest.main()
