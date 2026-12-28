import importlib.util
import os
import shutil
import stat
import signal
import subprocess
import tempfile
import time
import unittest

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
GATE = os.path.join(ROOT, "tools", "unity-gate.sh")
SEES_PROCESSES = subprocess.run("ps -p 1", shell=True, capture_output=True).returncode == 0


@unittest.skipUnless(SEES_PROCESSES, "the gate needs to see other processes; run outside the Claude Code sandbox")
class GateTest(unittest.TestCase):
    def setUp(self):
        self.state = tempfile.mkdtemp(prefix="gate-test-")
        self.log = os.path.join(self.state, "events.log")
        self.save = os.path.join(self.state, "save.json")
        self.busy = os.path.join(self.state, "pc-busy")
        self.children = []
        self.limit(1)

    def tearDown(self):
        for child in self.children:
            if child.poll() is None:
                try:
                    os.killpg(child.pid, signal.SIGKILL)
                except ProcessLookupError:
                    pass
                child.wait()
            for pipe in (child.stdout, child.stderr):
                if pipe:
                    pipe.close()
        shutil.rmtree(self.state, ignore_errors=True)

    def limit(self, slots):
        with open(os.path.join(self.state, "unity-gate-rules.sh"), "w") as rules:
            rules.write("lim(){ echo %d; }\nunity_count(){ echo 0; }\n" % slots)

    def env(self, **extra):
        env = dict(os.environ, UNITY_GATE_STATE=self.state, UNITY_GATE_POLL="0.1", UNITY_GATE_SAVE=self.save,
                   UNITY_GATE_BUSY=self.busy, UNITY=os.path.join(self.state, "Unity"), UNITY_GATE_CPUS="20")
        for name in ("UNITY_GATE_CPU_CLASSES", "UNITY_GENTLE_SHARE", "UNITY_GENTLE_PRIORITY"):
            env.pop(name, None)
        env.update(extra)
        for name in [key for key, value in env.items() if value is None]:
            del env[name]
        return env

    def gate(self, *args, **extra):
        child = subprocess.Popen([GATE, *args], env=self.env(**extra), stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                                 text=True, start_new_session=True, cwd=ROOT)
        self.children.append(child)
        return child

    def job(self, name, seconds):
        return ["sh", "-c", f'echo "start {name}" >> "{self.log}"; sleep {seconds}; echo "end {name}" >> "{self.log}"']

    def events(self):
        if not os.path.exists(self.log):
            return []
        with open(self.log) as log:
            return [line.split() for line in log.read().splitlines()]

    def until(self, condition, seconds=20):
        deadline = time.time() + seconds
        while time.time() < deadline:
            if condition():
                return
            time.sleep(0.05)
        self.fail("timed out; events so far: %r, status:\n%s" % (self.events(), self.status()))

    def kill(self, child):
        os.killpg(child.pid, signal.SIGKILL)
        child.wait()

    def kill_outside_the_lock(self, child):
        lock = os.path.join(self.state, "unity-gate.lock")
        for _ in range(200):
            os.killpg(child.pid, signal.SIGSTOP)
            time.sleep(0.05)
            if not os.path.exists(lock):
                self.kill(child)
                return
            os.killpg(child.pid, signal.SIGCONT)
            time.sleep(0.03)
        self.fail("the waiter never left the lock")

    def read(self, *parts):
        with open(os.path.join(self.state, *parts)) as handle:
            return handle.read()

    def started(self, name):
        return ["start", name] in self.events()

    def names(self, folder):
        return sorted(os.listdir(os.path.join(self.state, folder)))

    def status(self):
        return subprocess.run([GATE, "status"], env=self.env(), capture_output=True, text=True, cwd=ROOT).stdout

    def most_at_once(self):
        running = most = 0
        for kind, _ in self.events():
            running += 1 if kind == "start" else -1
            most = max(most, running)
        return most

    def test_one_slot_runs_contending_commands_one_at_a_time(self):
        jobs = [self.gate("50", *self.job(f"job{i}", 0.3)) for i in range(5)]
        for child in jobs:
            self.assertEqual(child.wait(timeout=60), 0)
        self.assertEqual(len(self.events()), 10)
        self.assertEqual(self.most_at_once(), 1)

    def test_two_slots_run_two_at_once_and_never_three(self):
        self.limit(2)
        jobs = [self.gate("50", *self.job(f"job{i}", 0.6)) for i in range(5)]
        for child in jobs:
            self.assertEqual(child.wait(timeout=60), 0)
        self.assertEqual(self.most_at_once(), 2)

    def test_zero_slots_runs_nothing(self):
        self.limit(0)
        self.gate("50", *self.job("never", 0))
        time.sleep(1.5)
        self.assertEqual(self.events(), [])
        self.assertEqual(len(self.names("unity-wait")), 1)

    def test_lower_priority_number_goes_first_and_equal_priority_keeps_arrival_order(self):
        holder = self.gate("50", *self.job("holder", 300))
        self.until(lambda: self.started("holder"))
        order = [("50", "second-fifty"), ("50", "third-fifty"), ("5", "urgent")]
        waiting = []
        for priority, name in order:
            waiting.append(self.gate(priority, *self.job(name, 0.1)))
            time.sleep(1.1)
        self.assertEqual(len(self.names("unity-wait")), 3)
        self.kill(holder)
        for child in waiting:
            self.assertEqual(child.wait(timeout=60), 0)
        starts = [name for kind, name in self.events() if kind == "start"]
        self.assertEqual(starts, ["holder", "urgent", "second-fifty", "third-fifty"])

    def test_killed_holder_frees_its_slot(self):
        holder = self.gate("50", *self.job("holder", 300))
        self.until(lambda: self.started("holder"))
        waiter = self.gate("50", *self.job("waiter", 0))
        time.sleep(0.5)
        self.assertFalse(self.started("waiter"))
        self.kill(holder)
        self.assertEqual(waiter.wait(timeout=30), 0)
        self.assertTrue(self.started("waiter"))
        self.assertEqual(self.names("unity-running"), [])

    def test_killed_waiter_does_not_block_those_behind_it(self):
        holder = self.gate("50", *self.job("holder", 300))
        self.until(lambda: self.started("holder"))
        dead = self.gate("1", *self.job("dead", 0))
        self.until(lambda: len(self.names("unity-wait")) == 1)
        self.kill_outside_the_lock(dead)
        self.assertEqual(len(self.names("unity-wait")), 1)
        waiter = self.gate("50", *self.job("waiter", 0))
        self.until(lambda: len(self.names("unity-wait")) == 1 and self.names("unity-wait")[0].startswith("50."))
        self.kill(holder)
        self.assertEqual(waiter.wait(timeout=30), 0)
        self.assertFalse(self.started("dead"))
        self.assertEqual(self.names("unity-wait"), [])

    def test_interrupted_waiter_leaves_the_queue(self):
        holder = self.gate("50", *self.job("holder", 300))
        self.until(lambda: self.started("holder"))
        waiter = self.gate("50", *self.job("waiter", 0))
        self.until(lambda: len(self.names("unity-wait")) == 1)
        waiter.terminate()
        self.assertEqual(waiter.wait(timeout=10), 143)
        self.assertEqual(self.names("unity-wait"), [])
        self.assertEqual(self.names("unity-gate-info"), [str(holder.pid)])

    def test_lock_left_by_a_killed_process_is_broken_after_two_minutes(self):
        lock = os.path.join(self.state, "unity-gate.lock")
        os.mkdir(lock)
        old = time.time() - 180
        os.utime(lock, (old, old))
        self.assertEqual(self.gate("50", *self.job("job", 0)).wait(timeout=30), 0)
        self.assertFalse(os.path.exists(lock))

    def test_fresh_lock_is_respected(self):
        lock = os.path.join(self.state, "unity-gate.lock")
        os.mkdir(lock)
        child = self.gate("50", *self.job("job", 0))
        time.sleep(1.0)
        self.assertFalse(self.started("job"))
        os.rmdir(lock)
        self.assertEqual(child.wait(timeout=30), 0)

    def test_run_through_the_old_tmp_gate_holds_a_slot(self):
        old_holder = subprocess.Popen(["sleep", "300"], start_new_session=True)
        self.children.append(old_holder)
        os.makedirs(os.path.join(self.state, "unity-running"))
        marker = os.path.join(self.state, "unity-running", str(old_holder.pid))
        open(marker, "w").close()
        child = self.gate("50", *self.job("job", 0))
        time.sleep(1.0)
        self.assertFalse(self.started("job"))
        old_holder.kill()
        old_holder.wait()
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertFalse(os.path.exists(marker))

    def test_waiter_of_the_old_tmp_gate_keeps_its_turn_while_it_lives(self):
        os.makedirs(os.path.join(self.state, "unity-wait"))
        entry = os.path.join(self.state, "unity-wait", "7")
        open(entry, "w").close()
        old = time.time() - 600
        os.utime(entry, (old, old))
        old_gate = os.path.join(self.state, "old", "unity-gate.sh")
        os.makedirs(os.path.dirname(old_gate))
        with open(old_gate, "w") as script:
            script.write("sleep 300\n")
        old_waiter = subprocess.Popen(["bash", old_gate, "7", "tools/verify.sh"], start_new_session=True)
        self.children.append(old_waiter)
        child = self.gate("50", *self.job("job", 0))
        time.sleep(1.5)
        self.assertFalse(self.started("job"))
        self.assertIn("priority 7  pid %d" % old_waiter.pid, self.status())
        self.kill(old_waiter)
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertFalse(os.path.exists(entry))

    def test_command_under_a_held_slot_runs_without_queueing_again(self):
        outer = self.gate("50", GATE, "50", *self.job("inner", 0))
        self.assertEqual(outer.wait(timeout=30), 0)
        self.assertTrue(self.started("inner"))

    def test_held_tells_whether_a_parent_holds_a_slot(self):
        self.assertNotEqual(subprocess.run([GATE, "held"], env=self.env(), cwd=ROOT).returncode, 0)
        self.assertEqual(self.gate("50", GATE, "held").wait(timeout=30), 0)

    def test_exit_code_of_the_command_is_passed_on(self):
        self.assertEqual(self.gate("50", "sh", "-c", "exit 7").wait(timeout=30), 7)
        self.assertEqual(self.names("unity-running"), [])
        self.assertEqual(self.names("unity-gate-info"), [])

    def test_gives_up_after_the_longest_wait_asked_for(self):
        holder = self.gate("50", *self.job("holder", 300))
        self.until(lambda: self.started("holder"))
        waiter = self.gate("50", *self.job("waiter", 0), UNITY_GATE_MAX_WAIT="1")
        self.assertEqual(waiter.wait(timeout=30), 75)
        self.assertIn("the command did not run", waiter.stderr.read())
        self.assertFalse(self.started("waiter"))
        self.assertEqual(self.names("unity-wait"), [])

    def test_status_names_who_holds_and_who_waits(self):
        self.assertIn("0 of 1 slots in use, 0 waiting", self.status())
        holder = self.gate("5", *self.job("holder", 300))
        self.until(lambda: self.started("holder"))
        waiter = self.gate("60", *self.job("waiter", 0))
        self.until(lambda: len(self.names("unity-wait")) == 1)
        time.sleep(1.1)
        status = self.status()
        self.assertIn("1 of 1 slots in use, 1 waiting", status)
        self.assertRegex(status, r"held \d+s  priority 5  pid %d  %s  \$ sh -c echo \"start holder\"" % (holder.pid, ROOT))
        self.assertRegex(status, r"waited \d+s  priority 60  pid %d  %s  \$ sh -c echo \"start waiter\"" % (waiter.pid, ROOT))
        self.assertLess(status.index("priority 5 "), status.index("priority 60 "))

    def test_player_save_changed_by_a_run_is_reported_and_both_copies_kept(self):
        with open(self.save, "w") as save:
            save.write("before")
        child = self.gate("50", "sh", "-c", f'printf after > "{self.save}"')
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertIn("player save changed", child.stderr.read())
        copies = {name: self.read("save-guard", name) for name in self.names("save-guard")}
        self.assertEqual(sorted(copies.values()), sorted(["before", "after", copies["changed.log"]]))
        self.assertIn("save NOT touched", copies["changed.log"])
        self.assertEqual(self.read("save.json"), "after")

    def test_untouched_player_save_is_not_reported(self):
        with open(self.save, "w") as save:
            save.write("before")
        child = self.gate("50", "true")
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertEqual([self.read("save-guard", name) for name in self.names("save-guard")], ["before"])

    def run_gate(self, *args):
        return subprocess.run([GATE, *args], env=self.env(), capture_output=True, text=True, cwd=ROOT)

    def test_busy_pc_holds_new_runs_until_it_is_free(self):
        self.assertIn("the PC is busy (playing)", self.run_gate("busy", "playing").stdout)
        self.assertEqual(self.read("pc-busy"), "playing\n")
        waiter = self.gate("5", *self.job("waiter", 0))
        self.until(lambda: os.path.isdir(os.path.join(self.state, "unity-wait")) and len(self.names("unity-wait")) == 1)
        time.sleep(1.5)
        self.assertFalse(self.started("waiter"))
        self.assertIn("free again", self.run_gate("free").stdout)
        self.assertFalse(os.path.exists(self.busy))
        self.assertEqual(waiter.wait(timeout=30), 0)
        self.assertTrue(self.started("waiter"))
        self.assertIn("the PC is busy (playing)", waiter.stderr.read())

    def test_busy_pc_lets_the_run_holding_a_slot_finish(self):
        holder = self.gate("50", *self.job("holder", 1))
        self.until(lambda: self.started("holder"))
        self.run_gate("busy")
        self.assertEqual(holder.wait(timeout=30), 0)
        self.assertIn(["end", "holder"], self.events())

    def test_busy_pc_still_gives_up_after_the_longest_wait_asked_for(self):
        with open(self.busy, "w") as flag:
            flag.write("game\r\n")
        waiter = self.gate("50", *self.job("waiter", 0), UNITY_GATE_MAX_WAIT="1")
        self.assertEqual(waiter.wait(timeout=30), 75)
        self.assertFalse(self.started("waiter"))
        self.assertEqual(self.names("unity-wait"), [])

    def test_status_shows_the_hold_and_its_reason(self):
        self.assertIn("hold: none", self.status())
        with open(self.busy, "w") as flag:
            flag.write("game\r\n")
        status = self.status()
        self.assertRegex(status, r"HOLD: the PC is busy \(game\) for \d+s: %s" % self.busy)
        self.assertIn("tools/unity-gate.sh free", status)

    def test_free_when_not_busy_says_so(self):
        result = self.run_gate("free")
        self.assertEqual(result.returncode, 0)
        self.assertIn("was not marked busy", result.stdout)

    def test_history_records_wait_hold_exit_and_command(self):
        self.assertIn("no finished runs", self.run_gate("history").stdout)
        holder = self.gate("50", *self.job("holder", 1))
        self.until(lambda: self.started("holder"))
        waiter = self.gate("60", "sh", "-c", "exit 7")
        self.assertEqual(holder.wait(timeout=30), 0)
        self.assertEqual(waiter.wait(timeout=30), 7)
        history = self.run_gate("history", "1").stdout
        self.assertIn("last 1 finished runs", history)
        self.assertRegex(history, r"waited [1-9]\d*s  held \d+s  exit 7  ran  priority 60  pid %d" % waiter.pid)
        self.assertIn("$ sh -c exit 7", history)
        self.assertIn("total waited", history)

    def test_history_refuses_bad_count(self):
        self.assertEqual(self.run_gate("history", "zero").returncode, 64)

    def test_history_records_a_give_up(self):
        holder = self.gate("50", *self.job("holder", 300))
        self.until(lambda: self.started("holder"))
        waiter = self.gate("40", *self.job("waiter", 0), UNITY_GATE_MAX_WAIT="1")
        self.assertEqual(waiter.wait(timeout=30), 75)
        history = self.run_gate("history", "1").stdout
        self.assertRegex(history, r"waited [1-9]\d*s  held 0s  exit 75  gave up  priority 40  pid %d" % waiter.pid)

    def test_history_records_runs_interrupted_while_waiting_and_running(self):
        holder = self.gate("50", *self.job("holder", 300))
        self.until(lambda: self.started("holder"))
        waiter = self.gate("60", *self.job("waiter", 0))
        self.until(lambda: len(self.names("unity-wait")) == 1)
        waiter.send_signal(signal.SIGINT)
        self.assertEqual(waiter.wait(timeout=10), 130)
        os.killpg(holder.pid, signal.SIGINT)
        self.assertEqual(holder.wait(timeout=10), 130)
        history = self.run_gate("history", "2").stdout
        self.assertRegex(history, r"exit 130  interrupted while waiting  priority 60  pid %d" % waiter.pid)
        self.assertRegex(history, r"exit 130  interrupted while running  priority 50  pid %d" % holder.pid)

    def test_history_that_cannot_be_written_stays_quiet(self):
        os.mkdir(os.path.join(self.state, "unity-gate-history.tsv"))
        child = self.gate("50", "true")
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertNotIn("Is a directory", child.stderr.read())

    def test_unreadable_flag_folder_holds_new_runs(self):
        if os.geteuid() == 0:
            self.skipTest("root reads every folder")
        locked = os.path.join(self.state, "locked")
        os.mkdir(locked)
        self.busy = os.path.join(locked, "pc-busy")
        os.chmod(locked, 0)
        self.addCleanup(os.chmod, locked, 0o700)
        waiter = self.gate("50", *self.job("waiter", 0), UNITY_GATE_MAX_WAIT="1")
        self.assertEqual(waiter.wait(timeout=30), 75)
        self.assertFalse(self.started("waiter"))
        self.assertIn("cannot be checked", waiter.stderr.read())
        self.assertIn("HOLD: the busy flag", self.status())
        self.assertEqual(self.run_gate("free").returncode, 1)

    def test_missing_pc_folder_on_wsl_holds_new_runs(self):
        env = self.env(UNITY_GATE_WSL="1", UNITY_GATE_PC_DIR=os.path.join(self.state, "no-d-drive"), UNITY_GATE_MAX_WAIT="1")
        del env["UNITY_GATE_BUSY"]
        child = subprocess.Popen([GATE, "50", *self.job("waiter", 0)], env=env, stdout=subprocess.PIPE,
                                 stderr=subprocess.PIPE, text=True, start_new_session=True, cwd=ROOT)
        self.children.append(child)
        self.assertEqual(child.wait(timeout=30), 75)
        self.assertFalse(self.started("waiter"))
        self.assertIn("no-d-drive/.pc-busy cannot be checked", child.stderr.read())

    def test_mac_default_flag_lives_in_the_state_folder(self):
        env = self.env(UNITY_GATE_WSL="0")
        del env["UNITY_GATE_BUSY"]
        status = subprocess.run([GATE, "status"], env=env, capture_output=True, text=True, cwd=ROOT).stdout
        self.assertIn("hold: none", status)
        self.assertEqual(subprocess.run([GATE, "busy", "mac"], env=env, cwd=ROOT, capture_output=True).returncode, 0)
        self.assertTrue(os.path.exists(os.path.join(self.state, "unity-gate-busy")))

    def fake_tool(self, name):
        folder = os.path.join(self.state, "tools")
        os.makedirs(folder, exist_ok=True)
        path = os.path.join(folder, name)
        with open(path, "w") as script:
            script.write('#!/bin/sh\necho "start %s gentle=${UNITY_GENTLE:-0} mask=${UNITY_GENTLE_MASK:-none}" >> "%s"\n'
                         % (name, self.log))
        os.chmod(path, 0o755)
        return path

    def gentle(self, reason="playing", **extra):
        return subprocess.run([GATE, "busy", "--gentle", reason], env=self.env(**extra), capture_output=True, text=True,
                              cwd=ROOT)

    def started_line(self, name):
        return [line for line in self.events() if line[:2] == ["start", name]]

    def test_gentle_flag_keeps_the_reason_and_names_its_level(self):
        result = self.gentle("game night")
        self.assertEqual(result.returncode, 0)
        self.assertEqual(self.read("pc-busy"), "game night\nlevel=gentle\n")
        self.assertIn("the PC is busy, gentle (game night)", result.stdout)
        self.assertIn("CPUs 14-19 (mask 0xFC000, 6 of 20 logical processors, highest-numbered, core types unknown)", result.stdout)

    def test_status_shows_the_gentle_level_and_the_cpu_mask(self):
        self.gentle()
        status = subprocess.run([GATE, "status"], env=self.env(UNITY_GATE_CPUS="20"), capture_output=True, text=True,
                                cwd=ROOT).stdout
        self.assertRegex(status, r"GENTLE: the PC is busy, gentle \(playing\) for \d+s")
        self.assertIn("-nographics, BelowNormal priority, CPUs 14-19 (mask 0xFC000, 6 of 20 logical processors, "
                      "highest-numbered, core types unknown)", status)
        self.assertNotIn("HOLD:", status)

    def test_gentle_share_and_machines_without_a_cpu_count(self):
        self.gentle()
        env = self.env(UNITY_GATE_CPUS="8", UNITY_GENTLE_SHARE="50", UNITY_GENTLE_PRIORITY="Idle")
        status = subprocess.run([GATE, "status"], env=env, capture_output=True, text=True, cwd=ROOT).stdout
        self.assertIn("Idle priority, CPUs 4-7 (mask 0xF0, 4 of 8 logical processors", status)
        env = self.env(UNITY_GATE_WSL="0", UNITY_GATE_CPUS=None)
        status = subprocess.run([GATE, "status"], env=env, capture_output=True, text=True, cwd=ROOT).stdout
        self.assertIn("-nographics, no CPU limit on this machine", status)

    def test_gentle_pc_starts_edit_mode_tests_gently(self):
        self.gentle()
        test = self.fake_tool("test.sh")
        child = self.gate("50", test, "--fast", "SaveStoreTests", UNITY_GATE_CPUS="20")
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertEqual(self.started_line("test.sh"), [["start", "test.sh", "gentle=1", "mask=1032192"]])
        self.assertIn("gentle run", child.stderr.read())

    def test_gentle_pc_starts_fast_verify_but_holds_every_other_verify(self):
        self.gentle()
        verify = self.fake_tool("verify.sh")
        self.assertEqual(self.gate("50", verify, "--fast").wait(timeout=30), 0)
        self.assertEqual(len(self.started_line("verify.sh")), 1)
        for args in ([], ["--fast", "--preview"], ["--fast", "--build"], ["--build"]):
            child = self.gate("50", verify, *args, UNITY_GATE_MAX_WAIT="1")
            self.assertEqual(child.wait(timeout=30), 75, args)
            self.assertIn("gentle mode starts only runs that need no GPU", child.stderr.read())
        self.assertEqual(len(self.started_line("verify.sh")), 1)

    def test_gentle_pc_holds_shots_and_builds_and_says_why(self):
        self.gentle()
        for name, args in (("shot.sh", ["113-ruong-mo"]), ("build.sh", ["mac"])):
            child = self.gate("50", self.fake_tool(name), *args, UNITY_GATE_MAX_WAIT="1")
            self.assertEqual(child.wait(timeout=30), 75)
            error = child.stderr.read()
            self.assertIn("the PC is busy, gentle (playing)", error)
            self.assertIn("not \"%s %s\"" % (os.path.join(self.state, "tools", name), args[0]), error)
            self.assertEqual(self.started_line(name), [])

    def test_held_shot_starts_when_the_pc_is_free(self):
        self.gentle()
        child = self.gate("50", self.fake_tool("shot.sh"))
        self.until(lambda: os.path.isdir(os.path.join(self.state, "unity-wait")) and len(self.names("unity-wait")) == 1)
        time.sleep(1.0)
        self.assertEqual(self.started_line("shot.sh"), [])
        self.run_gate("free")
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertEqual(self.started_line("shot.sh"), [["start", "shot.sh", "gentle=0", "mask=none"]])

    def test_plain_busy_still_holds_edit_mode_tests(self):
        self.run_gate("busy", "playing")
        child = self.gate("50", self.fake_tool("test.sh"), "SaveStoreTests", UNITY_GATE_MAX_WAIT="1")
        self.assertEqual(child.wait(timeout=30), 75)
        self.assertEqual(self.started_line("test.sh"), [])
        self.assertNotIn("gentle", child.stderr.read())

    def test_free_pc_runs_tests_without_gentle(self):
        child = self.gate("50", self.fake_tool("test.sh"), "x")
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertNotIn("No such file", child.stderr.read())
        status = subprocess.run([GATE, "status"], env=self.env(), capture_output=True, text=True, cwd=ROOT)
        self.assertEqual(status.stderr, "")
        self.assertEqual(self.started_line("test.sh"), [["start", "test.sh", "gentle=0", "mask=none"]])

    def test_status_marks_a_run_that_started_gently(self):
        self.gentle()
        test = os.path.join(self.state, "tools", "test.sh")
        os.makedirs(os.path.dirname(test))
        with open(test, "w") as script:
            script.write('#!/bin/sh\necho "start test.sh" >> "%s"\nsleep 300\n' % self.log)
        os.chmod(test, 0o755)
        self.gate("50", test, "x", UNITY_GATE_CPUS="20")
        self.until(lambda: self.started("test.sh"))
        status = subprocess.run([GATE, "status"], env=self.env(UNITY_GATE_CPUS="20"), capture_output=True, text=True,
                                cwd=ROOT).stdout
        self.assertRegex(status, r"held \d+s  priority 50 .*\[gentle: -nographics, BelowNormal priority, CPUs 14-19")

    def test_mac_gentle_flag_lives_in_the_state_folder(self):
        env = self.env(UNITY_GATE_WSL="0", UNITY_GATE_CPUS=None)
        del env["UNITY_GATE_BUSY"]
        result = subprocess.run([GATE, "busy", "--gentle", "mac"], env=env, cwd=ROOT, capture_output=True, text=True)
        self.assertEqual(result.returncode, 0)
        self.assertIn("no CPU limit on this machine", result.stdout)
        with open(os.path.join(self.state, "unity-gate-busy")) as flag:
            self.assertEqual(flag.read(), "mac\nlevel=gentle\n")

    def gentle_status(self, **extra):
        return subprocess.run([GATE, "status"], env=self.env(**extra), capture_output=True, text=True, cwd=ROOT).stdout

    def test_gentle_mask_takes_efficiency_cores_from_the_cpu_sets(self):
        self.gentle()
        status = self.gentle_status(UNITY_GATE_CPUS=None, UNITY_GATE_CPU_CLASSES=CORE_ULTRA_265K)
        self.assertIn("CPUs 12-17 (mask 0x3F000, 6 of 20 logical processors, efficiency cores only)", status)
        status = self.gentle_status(UNITY_GATE_CPUS=None, UNITY_GATE_CPU_CLASSES=CORE_ULTRA_265K, UNITY_GENTLE_SHARE="80")
        self.assertIn("CPUs 2-5,8-19 (mask 0xFFF3C, 16 of 20 logical processors, every efficiency core, then the lowest class)",
                      status)
        status = self.gentle_status(UNITY_GATE_CPUS=None, UNITY_GATE_CPU_CLASSES="0:0 1:0 2:0 3:0 4:0 5:0 6:0 7:0",
                                    UNITY_GENTLE_SHARE="50")
        self.assertIn("CPUs 4-7 (mask 0xF0, 4 of 8 logical processors, one core type, highest-numbered)", status)

    def test_cpu_sets_read_once_are_kept_in_the_state_folder(self):
        self.gentle()
        with open(os.path.join(self.state, "unity-gate-cpu-classes"), "w") as cache:
            cache.write("".join(pair.replace(":", " ") + "\n" for pair in CORE_ULTRA_265K.split()))
        status = self.gentle_status(UNITY_GATE_CPUS=None, UNITY_GATE_WSL="1")
        self.assertIn("CPUs 12-17 (mask 0x3F000, 6 of 20 logical processors, efficiency cores only)", status)

    def test_gentle_run_starts_with_the_efficiency_core_mask(self):
        self.gentle()
        child = self.gate("50", self.fake_tool("test.sh"), "SaveStoreTests", UNITY_GATE_CPUS=None,
                          UNITY_GATE_CPU_CLASSES=CORE_ULTRA_265K)
        self.assertEqual(child.wait(timeout=30), 0)
        self.assertEqual(self.started_line("test.sh"), [["start", "test.sh", "gentle=1", "mask=258048"]])

    def test_gentle_on_windows_without_a_cpu_count_holds_tests_and_says_why(self):
        self.gentle()
        windows = dict(UNITY=os.path.join(self.state, "Unity.exe"), UNITY_GATE_CPUS=None, UNITY_GATE_WSL="0")
        child = self.gate("50", self.fake_tool("test.sh"), "SaveStoreTests", UNITY_GATE_MAX_WAIT="1", **windows)
        self.assertEqual(child.wait(timeout=30), 75)
        self.assertIn("gentle mode cannot start", child.stderr.read())
        self.assertEqual(self.started_line("test.sh"), [])
        self.assertIn("Windows gave no processor count, so Unity.exe cannot be held to a CPU mask and gentle runs wait",
                      self.gentle_status(**windows))

    def test_gentle_on_windows_with_unknown_core_types_holds_rather_than_risk_performance_cores(self):
        self.gentle()
        windows = dict(UNITY=os.path.join(self.state, "Unity.exe"), UNITY_GATE_CPUS="20", UNITY_GATE_WSL="0")
        child = self.gate("50", self.fake_tool("test.sh"), "SaveStoreTests", UNITY_GATE_MAX_WAIT="1", **windows)
        self.assertEqual(child.wait(timeout=30), 75)
        self.assertIn("the core types could not be read", child.stderr.read())
        self.assertEqual(self.started_line("test.sh"), [])
        self.assertIn("gentle runs wait rather than risk performance cores (the fallback would be CPUs 14-19, mask 0xFC000)",
                      self.gentle_status(**windows))

    def test_gentle_admits_only_the_real_test_and_verify_tools(self):
        self.gentle()
        folder = os.path.join(self.state, "elsewhere")
        os.makedirs(folder)
        other = os.path.join(folder, "test.sh")
        shutil.copy2(self.fake_tool("test.sh"), other)
        child = self.gate("50", other, "x", UNITY_GATE_MAX_WAIT="1")
        self.assertEqual(child.wait(timeout=30), 75)
        self.assertEqual(self.started_line("test.sh"), [])

    def test_bad_arguments_are_refused(self):
        for args in ([], ["fast", "true"], ["50"]):
            self.assertEqual(self.gate(*args).wait(timeout=10), 64)
        self.assertEqual(self.events(), [])


class CallersTest(unittest.TestCase):
    def test_every_tool_that_starts_unity_goes_through_the_gate(self):
        tools = os.path.join(ROOT, "tools")
        for name in sorted(os.listdir(tools)):
            path = os.path.join(tools, name)
            if not name.endswith(".sh") or name == "unity-gate.sh":
                continue
            with open(path) as script:
                lines = script.read().splitlines()
            launches = [i for i, line in enumerate(lines) if '"$UNITY" -' in line]
            if not launches:
                continue
            gated = [i for i, line in enumerate(lines)
                     if line.startswith("tools/unity-gate.sh held || exec tools/unity-gate.sh ") and f"tools/{name}" in line]
            self.assertTrue(gated and gated[0] < launches[0], f"tools/{name} starts Unity without tools/unity-gate.sh")


FAKE_UNITY = """#!/bin/bash
printf '%s\\n' "$@" > "$FAKE_UNITY_ARGS"
previous=
for arg in "$@"; do
  case "$previous" in
    -testResults) printf '<test-run total="3" passed="3" failed="0">\\n' > "$arg" ;;
    -logFile) : > "$arg" ;;
  esac
  previous=$arg
done
sleep "${FAKE_UNITY_SECONDS:-0}"
"""

FAKE_POWERSHELL = """#!/bin/bash
printf '%s\\n' "$@" > "$FAKE_PS_ARGS"
previous=
for arg in "$@"; do
  [ "$previous" = -Arguments ] && printf '%s' "$arg" | base64 -d > "$FAKE_PS_UNITY_ARGS"
  previous=$arg
done
[ -z "${FAKE_PS_SAY:-}" ] || echo "$FAKE_PS_SAY"
exit "${FAKE_PS_EXIT:-0}"
"""

CORE_ULTRA_265K = " ".join("%d:%d" % (cpu, 1 if cpu in (0, 1, 6, 7, 8, 9, 18, 19) else 0) for cpu in range(20))

GRAPHICS_TESTS = """using NUnit.Framework;

namespace VuonTra.Core.Tests
{
    public class MapTests
    {
        [Test, Category("Graphics")]
        public void The_Map_Renders() { }

        [Test]
        public void The_Map_Counts() { }
    }

    [Category("Graphics")]
    public class PhotoTests
    {
        [Test]
        public void A_Photo_Is_Taken() { }
    }

    public class SaveStoreTests
    {
        [Test, Category("Slow")]
        public void Saves_Survive() { }
    }
}
"""


NESTED_TESTS = """namespace VuonTra.Core.Tests
{
    public class ScreenTests
    {
        sealed class FakeNotifier
        {
            public string Text = "{ not a brace";
            public char Open = '{';
        }

        [Test, Category("Graphics")]
        public void A_Snap_Is_Saved()
        {
        }

        public class Inner
        {
            [Test, Category("Graphics")]
            public void Inner_Renders() { }
        }
    }
}
"""


@unittest.skipUnless(SEES_PROCESSES, "the gate needs to see other processes; run outside the Claude Code sandbox")
class GentleUnityTest(unittest.TestCase):
    def setUp(self):
        self.root = tempfile.mkdtemp(prefix="gentle-test-")
        tools = os.path.join(self.root, "tools")
        os.makedirs(os.path.join(tools, "windows"))
        for name in ("unity-gate.sh", "unity-env.sh", "test.sh", "gpu_tests.py", "play_tests.py", "test_areas.py",
                     os.path.join("windows", "gentle-unity.ps1")):
            shutil.copy2(os.path.join(ROOT, "tools", name), os.path.join(tools, name))
        tests = os.path.join(self.root, "Assets", "Tests", "EditMode")
        os.makedirs(tests)
        with open(os.path.join(tests, "MapTests.cs"), "w") as source:
            source.write(GRAPHICS_TESTS)
        self.state = os.path.join(self.root, "state")
        os.makedirs(self.state)
        with open(os.path.join(self.state, "unity-gate-rules.sh"), "w") as rules:
            rules.write("lim(){ echo 1; }\nunity_count(){ echo 0; }\n")
        self.busy = os.path.join(self.state, "pc-busy")
        self.args = os.path.join(self.state, "unity-args")
        self.ps_args = os.path.join(self.state, "powershell-args")
        self.ps_unity_args = os.path.join(self.state, "powershell-unity-args")
        self.unity = self.script("Unity", FAKE_UNITY)
        self.powershell = self.script("powershell.exe", FAKE_POWERSHELL)

    def tearDown(self):
        shutil.rmtree(self.root, ignore_errors=True)

    def script(self, name, text):
        path = os.path.join(self.state, name)
        with open(path, "w") as handle:
            handle.write(text)
        os.chmod(path, os.stat(path).st_mode | stat.S_IXUSR)
        return path

    def env(self, **extra):
        env = dict(os.environ, UNITY_GATE_STATE=self.state, UNITY_GATE_POLL="0.1", UNITY_GATE_SAVE=os.path.join(self.state, "save.json"),
                   UNITY_GATE_BUSY=self.busy, UNITY_GATE_MAX_WAIT="20", UNITY=self.unity, HOME=self.state,
                   FAKE_UNITY_ARGS=self.args, FAKE_PS_ARGS=self.ps_args, FAKE_PS_UNITY_ARGS=self.ps_unity_args,
                   UNITY_GENTLE_POWERSHELL=self.powershell, UNITY_GATE_CPU_CLASSES=CORE_ULTRA_265K)
        for name in ("UNITY_GENTLE", "UNITY_GENTLE_MASK", "UNITY_PLAIN", "UNITY_EXE", "UNITY_GATE_CPUS",
                     "UNITY_GENTLE_PRIORITY", "UNITY_GENTLE_SHARE", "UNITY_WSL_LAUNCH"):
            env.pop(name, None)
        env.update(extra)
        return env

    def run_tool(self, *args, **extra):
        return subprocess.run([os.path.join(self.root, "tools", args[0]), *args[1:]], env=self.env(**extra),
                              capture_output=True, text=True, cwd=self.root, timeout=60)

    def unity_args(self):
        with open(self.args) as handle:
            return handle.read().splitlines()

    def test_gentle_test_run_skips_graphics_tests_and_names_them(self):
        self.run_tool("unity-gate.sh", "busy", "--gentle", "playing")
        result = self.run_tool("test.sh", "--fast", "Map|Photo")
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        args = self.unity_args()
        self.assertIn("-nographics", args)
        self.assertEqual(args[args.index("-testCategory") + 1], "!PlayMode;!Slow;!Graphics")
        self.assertIn("skips 2 tests marked [Category(\"Graphics\")]", result.stdout)
        self.assertIn("  skipped: VuonTra.Core.Tests.MapTests.The_Map_Renders", result.stdout)
        self.assertIn("  skipped: VuonTra.Core.Tests.PhotoTests", result.stdout)
        self.assertIn("test: ok (3/3", result.stdout)
        self.assertIn(", gentle)", result.stdout)

    def test_gentle_run_names_only_the_graphics_tests_its_filter_covers(self):
        self.run_tool("unity-gate.sh", "busy", "--gentle")
        result = self.run_tool("test.sh", "SaveStoreTests")
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertEqual(self.unity_args()[self.unity_args().index("-testCategory") + 1], "!PlayMode;!Graphics")
        self.assertIn("no test in this run needs the GPU", result.stdout)

    def test_free_pc_runs_unity_as_before(self):
        result = self.run_tool("test.sh", "--fast", "SaveStoreTests")
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        args = self.unity_args()
        self.assertNotIn("-nographics", args)
        self.assertEqual(args[args.index("-testCategory") + 1], "!PlayMode;!Slow")
        self.assertNotIn("gentle", result.stdout)
        self.assertFalse(os.path.exists(self.ps_args))

    def lines(self, path):
        with open(path) as handle:
            return handle.read().splitlines()

    def windows_path(self, path):
        if shutil.which("wslpath"):
            return subprocess.run(["wslpath", "-w", path], capture_output=True, text=True).stdout.strip()
        return path

    def launch(self, project, *args, **extra):
        launch = '. tools/unity-env.sh; "$UNITY" -batchmode -projectPath "$@"'
        return subprocess.run(["bash", "-c", launch, "gentle", project, *args], env=self.env(**extra),
                              capture_output=True, text=True, cwd=self.root, timeout=60)

    def test_gentle_run_on_windows_starts_unity_from_the_lowered_launcher(self):
        windows = self.script("Unity.exe", FAKE_UNITY)
        project = os.path.join(self.root, "project")
        result = self.launch(project, "-runTests", "-testCategory", "!Slow;!Graphics", "-testFilter", "A|B c",
                             UNITY=windows, UNITY_GENTLE="1", UNITY_GENTLE_MASK="258048")
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertFalse(os.path.exists(self.args), "Unity.exe must not start outside the launcher")
        ps = self.lines(self.ps_args)
        self.assertEqual(ps[ps.index("-Exe") + 1], self.windows_path(windows))
        self.assertEqual(ps[ps.index("-Mask") + 1], "258048")
        self.assertEqual(ps[ps.index("-Priority") + 1], "BelowNormal")
        self.assertTrue(ps[ps.index("-File") + 1].endswith("gentle-unity.ps1"))
        self.assertEqual(self.lines(self.ps_unity_args), ["-nographics", "-batchmode", "-projectPath",
                                                          self.windows_path(project), "-runTests", "-testCategory",
                                                          "!Slow;!Graphics", "-testFilter", "A|B c"])
        self.assertTrue(os.path.exists(os.path.join(project, "Logs", "gentle-unity.log")))

    def test_launcher_exit_code_and_idle_priority_pass_through(self):
        windows = self.script("Unity.exe", FAKE_UNITY)
        result = self.launch(self.root, UNITY=windows, UNITY_GENTLE="1", UNITY_GENTLE_MASK="258048",
                             UNITY_GENTLE_PRIORITY="Idle", FAKE_PS_EXIT="3")
        self.assertEqual(result.returncode, 3)
        ps = self.lines(self.ps_args)
        self.assertEqual(ps[ps.index("-Priority") + 1], "Idle")

    def test_gentle_run_on_windows_without_a_mask_does_not_start_unity(self):
        windows = self.script("Unity.exe", FAKE_UNITY)
        result = self.launch(self.root, UNITY=windows, UNITY_GENTLE="1")
        self.assertEqual(result.returncode, 75)
        self.assertIn("gentle: refused: no CPU mask for Unity.exe, so Unity did not start", result.stderr)
        self.assertFalse(os.path.exists(self.args))
        self.assertFalse(os.path.exists(self.ps_args))
        self.assertIn("gentle: refused", self.lines(os.path.join(self.root, "Logs", "gentle-unity.log"))[0])

    def test_gentle_run_on_windows_without_the_launcher_does_not_start_unity(self):
        os.remove(os.path.join(self.root, "tools", "windows", "gentle-unity.ps1"))
        windows = self.script("Unity.exe", FAKE_UNITY)
        result = self.launch(self.root, UNITY=windows, UNITY_GENTLE="1", UNITY_GENTLE_MASK="258048")
        self.assertEqual(result.returncode, 75)
        self.assertIn("gentle-unity.ps1 is missing, so Unity did not start", result.stderr)
        self.assertFalse(os.path.exists(self.args))
        self.assertFalse(os.path.exists(self.ps_args))

    def test_a_refused_launch_fails_the_test_run_and_says_why(self):
        windows = self.script("Unity.exe", FAKE_UNITY)
        self.run_tool("unity-gate.sh", "busy", "--gentle", "playing")
        result = self.run_tool("test.sh", "SaveStoreTests", UNITY=windows, FAKE_PS_EXIT="75",
                               FAKE_PS_SAY="gentle: refused: Unity.exe pid 9 could not be held, so it was stopped")
        self.assertEqual(result.returncode, 75, result.stdout + result.stderr)
        self.assertIn("test: FAIL (gentle: refused: Unity.exe pid 9 could not be held, so it was stopped; "
                      "see Logs/gentle-unity.log)", result.stdout)
        self.assertFalse(os.path.exists(self.args))

    def test_gentle_run_without_a_windows_editor_only_adds_nographics(self):
        result = self.launch(self.root, UNITY_GENTLE="1")
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertEqual(self.lines(self.args), ["-nographics", "-batchmode", "-projectPath", self.root])
        self.assertFalse(os.path.exists(self.ps_args))

    def test_a_filter_that_is_not_a_regular_expression_still_runs_and_says_so(self):
        self.run_tool("unity-gate.sh", "busy", "--gentle")
        result = self.run_tool("test.sh", "Map(")
        self.assertIn("cannot name them: gpu_tests: 'Map(' is not a regular expression", result.stdout)
        self.assertIn("!PlayMode;!Graphics", self.lines(self.args))


class GpuTestsTest(unittest.TestCase):
    def load(self):
        spec = importlib.util.spec_from_file_location("gpu_tests", os.path.join(ROOT, "tools", "gpu_tests.py"))
        module = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(module)
        return module

    def test_names_marked_methods_and_classes(self):
        folder = tempfile.mkdtemp(prefix="gpu-tests-")
        self.addCleanup(shutil.rmtree, folder, True)
        with open(os.path.join(folder, "MapTests.cs"), "w") as source:
            source.write(GRAPHICS_TESTS)
        self.assertEqual(self.load().marked(folder), ["VuonTra.Core.Tests.MapTests.The_Map_Renders",
                                                      "VuonTra.Core.Tests.PhotoTests"])

    def test_a_nested_helper_class_does_not_take_over_the_tests_after_it(self):
        folder = tempfile.mkdtemp(prefix="gpu-tests-")
        self.addCleanup(shutil.rmtree, folder, True)
        with open(os.path.join(folder, "ScreenTests.cs"), "w") as source:
            source.write(NESTED_TESTS)
        self.assertEqual(self.load().marked(folder), ["VuonTra.Core.Tests.ScreenTests.A_Snap_Is_Saved",
                                                      "VuonTra.Core.Tests.ScreenTests+Inner.Inner_Renders"])

    def test_the_project_marks_the_map_shots_and_the_photo_snaps(self):
        names = self.load().marked()
        prefix = "VuonTra.Core.Tests."
        expected = [
            "Garden25DWorldTests.The_Map_Is_A_Top_Down_Shot_Of_The_Screen_Size_Even_When_Opened_Twice",
            "Garden25DScreenTests.The_Map_Pill_Opens_A_Top_Down_Shot_Under_The_Hud_That_Fits_Its_Frame_Even_Twice",
            "Garden25DScreenTests.Tapping_A_Spot_On_The_Map_Closes_It_And_Travels_The_Garden_There",
            "Garden25DScreenTests.Under_Reduced_Motion_The_Map_Jumps_Straight_To_The_Spot",
            "GardenScreenTests.Photo_Mode_Hides_The_Hud_Snaps_A_Picture_To_A_File_And_Gives_Todays_Gift_Once",
            "GardenScreenTests.Photo_Options_Put_A_Frame_Round_The_Picture_And_Can_Hide_Names_And_Fireflies",
            "GardenScreenTests.The_Album_Keeps_The_Last_Pictures_And_Opens_One",
            "GardenScreenTests.The_Three_Photo_Quests_Are_In_The_List_And_The_First_Finishes_With_A_Snap",
            "GardenScreenTests.Tapping_The_Bubble_Frames_That_Rabbit_Up_Close_And_The_Picture_Pays_Two_Minutes_That_Fly_To_The_Purse",
        ]
        self.assertEqual(sorted(names), sorted(prefix + name for name in expected))


if __name__ == "__main__":
    unittest.main()
