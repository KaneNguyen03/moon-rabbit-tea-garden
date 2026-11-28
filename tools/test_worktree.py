import json
import os
import pathlib
import subprocess
import sys
import tempfile
import unittest

TOOL = pathlib.Path(__file__).with_name("worktree.py")


class WorktreeTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="worktree-test-")
        self.addCleanup(self.temp.cleanup)
        self.base = pathlib.Path(self.temp.name)
        self.repo = self.base / "main"
        self.root = self.base / "trees"
        self.repo.mkdir()
        self.pulls = self.base / "pulls.json"
        self.pulls.write_text("[]")
        self.gh = self.base / "gh"
        self.gh.write_text('#!/bin/sh\ncat "%s"\n' % self.pulls)
        self.gh.chmod(0o755)
        self.env = dict(os.environ, MRTG_WT_ROOT=str(self.root), GIT_CONFIG_NOSYSTEM="1",
                        GIT_CONFIG_GLOBAL=os.devnull, UNITY_GATE_BUSY=str(self.base / "busy"), MRTG_GH=str(self.gh), MRTG_ORCA_WORKSPACES="", GIT_AUTHOR_NAME="Test", GIT_AUTHOR_EMAIL="test@example.invalid",
                        GIT_COMMITTER_NAME="Test", GIT_COMMITTER_EMAIL="test@example.invalid")
        self.git("init", "-b", "main")
        (self.repo / "ProjectSettings").mkdir()
        (self.repo / "ProjectSettings/ProjectVersion.txt").write_text("m_EditorVersion: 6000.6.10f1\n")
        (self.repo / ".gitignore").write_text("Library/\nTemp/\nLogs/\n")
        self.git("add", ".")
        self.git("commit", "-m", "initial")

    def git(self, *args, cwd=None):
        return subprocess.run(["git", *args], cwd=cwd or self.repo, env=self.env,
                              capture_output=True, text=True, check=True).stdout.strip()

    def run_tool(self, *args, cwd=None, ok=True):
        result = subprocess.run([sys.executable, "-I", str(TOOL), *args], cwd=cwd or self.repo,
                                env=self.env, capture_output=True, text=True)
        if ok:
            self.assertEqual(result.returncode, 0, result.stderr)
        else:
            self.assertNotEqual(result.returncode, 0)
        return result.stdout + result.stderr

    def make(self, name, *args):
        self.run_tool("new", name, *args)
        return self.root / name

    def test_new_is_detached_and_refuses_existing_or_escaping_path(self):
        dest = self.make("one")
        self.assertEqual(self.git("rev-parse", "--abbrev-ref", "HEAD", cwd=dest), "HEAD")
        self.run_tool("new", "one", ok=False)
        self.run_tool("new", "../escape", ok=False)

    def test_branch_and_lf_even_with_autocrlf_enabled(self):
        (self.repo / "tools").mkdir()
        (self.repo / "tools/test.sh").write_bytes(b"echo test\n")
        self.git("add", ".")
        self.git("commit", "-m", "script")
        self.git("config", "core.autocrlf", "true")
        dest = self.make("branch", "--branch", "feature")
        self.assertEqual(self.git("branch", "--show-current", cwd=dest), "feature")
        self.assertNotIn(b"\r", (dest / "tools/test.sh").read_bytes())

    def test_warm_copies_independently_and_skips_locked_or_other_versions(self):
        source = self.make("source")
        (source / "Library").mkdir()
        (source / "Library/data").write_text("warm")
        dest = self.make("warm", "--warm")
        self.assertEqual((dest / "Library/data").read_text(), "warm")
        (dest / "Library/data").write_text("changed")
        self.assertEqual((source / "Library/data").read_text(), "warm")
        (dest / "Temp").mkdir()
        (dest / "Temp/UnityLockfile").touch()
        (source / "ProjectSettings/ProjectVersion.txt").write_text("m_EditorVersion: other\n")
        cold = self.make("cold", "--warm")
        self.assertFalse((cold / "Library").exists())

    def test_clean_is_dry_run_and_never_removes_main_or_current(self):
        dest = self.make("finished")
        self.assertIn("dry run", self.run_tool("clean", "--min-age-hours", "0"))
        self.assertTrue(dest.exists())
        self.run_tool("clean", "--yes", "--min-age-hours", "0", cwd=dest)
        self.assertTrue(dest.exists())
        self.run_tool("clean", "--yes", "--min-age-hours", "0")
        self.assertFalse(dest.exists())
        self.assertTrue(self.repo.exists())

    def test_busy_refuses_copy_and_deletion_but_allows_dry_run(self):
        dest = self.make("finished")
        (self.base / "busy").touch()
        self.run_tool("new", "warm", "--warm", ok=False)
        self.assertFalse((self.root / "warm").exists())
        self.run_tool("clean", "--yes", "--min-age-hours", "0", ok=False)
        self.run_tool("clean", "--min-age-hours", "0")
        self.assertTrue(dest.exists())

    def test_clean_keeps_recent_dirty_unmerged_and_locked(self):
        recent = self.make("recent")
        self.assertIn("used", self.run_tool("clean"))
        self.assertTrue(recent.exists())
        dirty = self.make("dirty")
        (dirty / "new.txt").write_text("keep")
        unmerged = self.make("unmerged", "--branch", "feature")
        (unmerged / "feature").write_text("keep")
        self.git("add", ".", cwd=unmerged)
        self.git("commit", "-m", "unmerged", cwd=unmerged)
        locked = self.make("locked")
        self.git("worktree", "lock", str(locked))
        running = self.make("running")
        (running / "Temp").mkdir()
        (running / "Temp/UnityLockfile").touch()
        self.run_tool("clean", "--yes", "--min-age-hours", "0")
        for dest in (dirty, unmerged, locked, running):
            self.assertTrue(dest.exists(), str(dest))


    def test_unity_and_ide_files_count_as_cache(self):
        dest = self.make("generated")
        for name in ("Library/a", "Temp/b", "UserSettings/c", "Logs/d", ".vscode/e", "tools/__pycache__/f.pyc",
                     "tools/ci/bin/Debug/CoreTests.dll", "tools/ci/obj/pure-tests.props"):
            (dest / name).parent.mkdir(parents=True, exist_ok=True)
            (dest / name).write_text("x")
        for name in ("Assembly-CSharp.csproj", "generated.slnx", "TestResults.xml"):
            (dest / name).write_text("x")
        (self.repo / ".gitignore").write_text("Library/\nTemp/\nLogs/\nUserSettings/\n.vscode/\n__pycache__/\n"
                                              "*.csproj\n*.slnx\nTestResults*.xml\n*.keystore\ntools/ci/bin/\ntools/ci/obj/\n")
        self.git("add", ".")
        self.git("commit", "-m", "ignore")
        self.git("checkout", "--detach", "main", cwd=dest)
        self.assertRegex(self.run_tool("clean", "--min-age-hours", "0"), r"finished .*generated")
        (dest / "release.keystore").write_text("secret")
        output = self.run_tool("clean", "--yes", "--min-age-hours", "0")
        self.assertIn("release.keystore", output)
        self.assertTrue(dest.exists())

    def test_orca_workspaces_are_never_finished(self):
        orca = self.base / "orca"
        self.env["MRTG_ORCA_WORKSPACES"] = str(orca)
        self.env["MRTG_WT_ROOT"] = str(orca / "game")
        self.root = orca / "game"
        dest = self.make("workspace")
        output = self.run_tool("clean", "--all", "--yes", "--min-age-hours", "0")
        self.assertIn("Orca workspace", output)
        self.assertTrue(dest.exists())

    def test_open_pull_request_heads_are_never_finished(self):
        by_branch = self.make("by-branch", "--branch", "pr-branch")
        by_sha = self.make("by-sha")
        sha = self.git("rev-parse", "HEAD", cwd=by_sha)
        self.pulls.write_text(json.dumps([{"number": 7, "headRefName": "pr-branch", "headRefOid": "0" * 40},
                                          {"number": 8, "headRefName": "x", "headRefOid": sha}]))
        output = self.run_tool("clean", "--yes", "--min-age-hours", "0")
        self.assertIn("open pull request #7", output)
        self.assertIn("open pull request #8", output)
        self.assertTrue(by_branch.exists() and by_sha.exists())

    def test_unknown_pull_requests_keep_everything(self):
        dest = self.make("unknown")
        self.gh.write_text("#!/bin/sh\nexit 1\n")
        output = self.run_tool("clean", "--yes", "--min-age-hours", "0")
        self.assertIn("open pull requests unknown", output)
        self.assertTrue(dest.exists())

    def test_a_process_working_inside_keeps_the_worktree(self):
        dest = self.make("busy-cwd")
        sleeper = subprocess.Popen(["sleep", "30"], cwd=dest)
        self.addCleanup(sleeper.wait)
        self.addCleanup(sleeper.kill)
        output = self.run_tool("clean", "--yes", "--min-age-hours", "0")
        self.assertIn("process %d works in it" % sleeper.pid, output)
        self.assertTrue(dest.exists())

    def test_failed_library_copy_leaves_no_partial_library(self):
        source = self.make("source")
        (source / "Library").mkdir()
        (source / "Library/ok").write_text("x")
        (source / "Library/dangling").symlink_to(self.base / "missing")
        os.chmod(source / "Library", 0o300)
        self.addCleanup(os.chmod, source / "Library", 0o700)
        if os.geteuid() == 0:
            self.skipTest("root reads every folder")
        self.run_tool("new", "warm", "--warm", ok=False)
        self.assertFalse((self.root / "warm" / "Library").exists())
        self.assertFalse((self.root / "warm" / "Library.partial").exists())

    def test_unreadable_busy_folder_refuses_cleanup(self):
        locked = self.base / "locked"
        locked.mkdir()
        self.env["UNITY_GATE_BUSY"] = str(locked / "flag")
        os.chmod(locked, 0)
        self.addCleanup(os.chmod, locked, 0o700)
        if os.geteuid() == 0:
            self.skipTest("root reads every folder")
        self.assertIn("cannot check the busy flag", self.run_tool("clean", "--yes", ok=False))


if __name__ == "__main__":
    unittest.main()
