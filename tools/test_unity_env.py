import os
import shutil
import subprocess
import tempfile
import unittest

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MAC = "/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity"


def editor_version():
    with open(os.path.join(ROOT, "ProjectSettings", "ProjectVersion.txt")) as handle:
        for line in handle:
            if line.startswith("m_EditorVersion:"):
                return line.split(":", 1)[1].strip()


class UnityEnvTest(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.mkdtemp(prefix="unity-env-test-")
        self.addCleanup(shutil.rmtree, self.temp, ignore_errors=True)
        self.editors = os.path.join(self.temp, "Editors")
        self.exe = os.path.join(self.editors, editor_version(), "Editor", "Unity.exe")

    def env(self, **extra):
        env = {key: value for key, value in os.environ.items() if key not in ("UNITY", "UNITY_EXE", "DOTNET")}
        env.update(UNITY_WINDOWS_EDITORS=self.editors)
        env.update(extra)
        return env

    def which(self, **extra):
        result = subprocess.run([os.path.join(ROOT, "tools", "unity.sh"), "--which"], env=self.env(**extra),
                                capture_output=True, text=True, cwd=ROOT)
        self.assertEqual(result.returncode, 0, result.stderr)
        return result.stdout.strip()

    def install(self, path):
        os.makedirs(os.path.dirname(path), exist_ok=True)
        with open(path, "w") as handle:
            handle.write("")

    def test_mac_keeps_the_mac_editor(self):
        self.install(self.exe)
        self.assertEqual(self.which(UNITY_WSL="0"), MAC)

    def test_wsl_picks_the_windows_editor_of_the_project_version(self):
        self.install(self.exe)
        self.assertEqual(self.which(UNITY_WSL="1"), self.exe)

    def test_wsl_without_that_editor_falls_back_to_the_mac_path(self):
        self.assertEqual(self.which(UNITY_WSL="1"), MAC)

    def test_unity_set_by_hand_wins(self):
        self.install(self.exe)
        self.assertEqual(self.which(UNITY_WSL="1", UNITY="/opt/Unity"), "/opt/Unity")

    def test_core_tests_use_the_dotnet_inside_the_windows_editor_when_none_is_installed(self):
        dotnet = os.path.join(os.path.dirname(self.exe), "Data", "DotNetSdk", "dotnet.exe")
        self.install(self.exe)
        self.install(dotnet)
        bin_dir = os.path.join(self.temp, "bin")
        os.mkdir(bin_dir)
        for tool in ("bash", "dirname", "sed", "tr", "grep", "cat"):
            found = shutil.which(tool)
            if found:
                os.symlink(found, os.path.join(bin_dir, tool))
        with open(os.path.join(bin_dir, "wslpath"), "w") as handle:
            handle.write("#!/bin/sh\necho \"$2\"\n")
        os.chmod(os.path.join(bin_dir, "wslpath"), 0o755)
        result = subprocess.run([os.path.join(ROOT, "tools", "ci", "core-tests.sh"), "--which"],
                                env=self.env(UNITY_WSL="1", PATH=bin_dir), capture_output=True, text=True)
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertEqual(result.stdout.strip(), dotnet)


if __name__ == "__main__":
    unittest.main()
