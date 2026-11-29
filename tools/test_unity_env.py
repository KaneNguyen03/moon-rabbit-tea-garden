import os
import re
import shutil
import subprocess
import tempfile
import unittest

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
POWERSHELL = "/mnt/c/Windows/System32/WindowsPowerShell/v1.0/powershell.exe"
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


    def fake_powershell(self, code):
        calls = os.path.join(self.temp, "powershell-calls")
        path = os.path.join(self.temp, "powershell.exe")
        with open(path, "w") as handle:
            handle.write("#!/bin/sh\nprintf '%%s\\n' \"$@\" >> '%s'\nexit %d\n" % (calls, code))
        os.chmod(path, 0o755)
        return path, calls

    def editor_open(self, project, powershell, exe="Unity.exe"):
        script = '. "%s/tools/unity-env.sh"; unity_editor_open "$1"' % ROOT
        env = self.env(UNITY_LOCK_POWERSHELL=powershell, UNITY_WSL="0", UNITY="/opt/" + exe)
        return subprocess.run(["bash", "-c", script, "bash", project], env=env, capture_output=True, text=True)

    def project_with_lock(self):
        project = os.path.join(self.temp, "project")
        self.install(os.path.join(project, "Temp", "UnityLockfile"))
        return project

    def test_a_held_lockfile_means_the_editor_is_open(self):
        powershell, calls = self.fake_powershell(0)
        project = self.project_with_lock()
        self.assertEqual(self.editor_open(project, powershell).returncode, 0)
        with open(calls) as handle:
            args = handle.read().split("\n")
        self.assertIn("-File", args)
        self.assertTrue(args[args.index("-File") + 1].endswith("editor-lock.ps1"))
        self.assertTrue(args[args.index("-Path") + 1].endswith("UnityLockfile"))

    def test_a_stale_lockfile_that_opens_exclusively_means_the_editor_is_closed(self):
        powershell, _ = self.fake_powershell(1)
        self.assertEqual(self.editor_open(self.project_with_lock(), powershell).returncode, 1)

    def test_no_lockfile_means_closed_without_starting_powershell(self):
        powershell, calls = self.fake_powershell(0)
        project = os.path.join(self.temp, "project")
        os.makedirs(project)
        self.assertEqual(self.editor_open(project, powershell).returncode, 1)
        self.assertFalse(os.path.exists(calls))

    def test_a_lock_test_that_cannot_answer_says_so_and_counts_as_closed(self):
        powershell, _ = self.fake_powershell(2)
        result = self.editor_open(self.project_with_lock(), powershell)
        self.assertEqual(result.returncode, 1)
        self.assertIn("could not test the lock", result.stderr)

    def mac_editor_open(self, command_line):
        project = self.project_with_lock()
        bin_dir = os.path.join(self.temp, "bin")
        os.makedirs(bin_dir, exist_ok=True)
        with open(os.path.join(bin_dir, "pgrep"), "w") as handle:
            handle.write('#!/bin/bash\ncase "$1" in -if|-fi) flags=-qiE ;; -f) flags=-qE ;; *) exit 2 ;; esac\n'
                         'printf "%s\\n" "$FAKE_PROCESS" | grep $flags -- "$2"\n')
        os.chmod(os.path.join(bin_dir, "pgrep"), 0o755)
        script = '. "%s/tools/unity-env.sh"; unity_editor_open "$1"' % ROOT
        env = self.env(UNITY_WSL="0", UNITY="/opt/Unity", PATH=bin_dir + os.pathsep + os.environ["PATH"],
                       FAKE_PROCESS=command_line % project)
        return subprocess.run(["bash", "-c", script, "bash", project], env=env, capture_output=True, text=True).returncode

    def test_on_the_mac_an_editor_on_this_project_is_open_however_hub_spells_projectpath(self):
        unity = "/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity"
        self.assertEqual(self.mac_editor_open(unity + " -projectPath %s -useHub"), 0)
        self.assertEqual(self.mac_editor_open(unity + " -projectpath %s -useHub -hubIPC"), 0)
        self.assertEqual(self.mac_editor_open(unity + " -projectpath %s"), 0)

    def test_on_the_mac_an_editor_on_another_project_does_not_count(self):
        unity = "/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity"
        self.assertEqual(self.mac_editor_open(unity + " -projectpath %s-other -useHub"), 1)

    def test_no_tool_lists_or_reads_windows_processes(self):
        banned = re.compile(r"Win32_Process|Get-CimInstance|Get-WmiObject|\bgwmi\b|\btasklist\b|\bwmic\b|"
                            r"\btaskkill\b|Stop-Process|\bgps\b|wmisearcher|ManagementObjectSearcher|"
                            r"EnumProcesses|CreateToolhelp32Snapshot|GetProcesses|GetProcessesByName|"
                            r"GetProcessById|OpenProcess|NtQuerySystemInformation", re.I)
        found = []
        folders = ["tools", ".githooks", os.path.join(".claude", "hooks"), os.path.join("Assets", "VuonTra", "Editor")]
        walked = [entry for folder in folders for entry in os.walk(os.path.join(ROOT, folder))]
        for folder, _, names in walked:
            for name in names:
                if name.endswith((".pyc", ".tsv", ".meta")) or name == os.path.basename(__file__):
                    continue
                path = os.path.join(folder, name)
                with open(path, errors="replace") as handle:
                    for number, line in enumerate(handle, 1):
                        relative = os.path.relpath(path, ROOT)
                        if banned.search(line):
                            found.append("%s:%d: %s" % (relative, number, line.strip()))
                        if re.search(r"Get-Process", line, re.I) and not (
                                relative == os.path.join("tools", "windows", "gentle-measure.ps1")
                                and re.search(r"Get-Process -Name Unity ", line)):
                            found.append("%s:%d: %s" % (relative, number, line.strip()))
        self.assertEqual(found, [])

    @unittest.skipUnless(os.path.exists(POWERSHELL) and os.path.isdir("/mnt/c/Windows/Temp"), "needs Windows PowerShell from WSL")
    def test_on_windows_a_lock_another_process_holds_is_held_and_a_released_one_is_not(self):
        project = tempfile.mkdtemp(prefix="unity-env-lock-", dir="/mnt/c/Windows/Temp")
        self.addCleanup(shutil.rmtree, project, ignore_errors=True)
        lock = os.path.join(project, "Temp", "UnityLockfile")
        self.install(lock)
        windows = subprocess.run(["wslpath", "-w", lock], capture_output=True, text=True).stdout.strip()
        holder = subprocess.Popen([POWERSHELL, "-NoProfile", "-NonInteractive", "-Command",
                                   "$f = [IO.File]::Open('%s', 'Open', 'ReadWrite', 'None'); 'ready'; "
                                   "[void][Console]::In.ReadLine(); $f.Close()" % windows],
                                  stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True, cwd="/mnt/c")
        try:
            self.assertEqual(holder.stdout.readline().strip(), "ready")
            self.assertEqual(self.editor_open(project, POWERSHELL, "Unity.exe").returncode, 0)
        finally:
            holder.stdin.close()
            holder.wait(timeout=60)
            holder.stdout.close()
        self.assertEqual(self.editor_open(project, POWERSHELL, "Unity.exe").returncode, 1)

if __name__ == "__main__":
    unittest.main()
