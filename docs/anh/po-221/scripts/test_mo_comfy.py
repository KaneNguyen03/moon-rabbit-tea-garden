import socket
import subprocess
import sys
import tempfile
import time
import unittest
from pathlib import Path

LAUNCHER = Path(__file__).resolve().parent / "mo_comfy.py"
SERVER = """
import socket, sys, time
at = sys.argv.index
s = socket.socket()
s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
s.bind((sys.argv[at("--listen") + 1], int(sys.argv[at("--port") + 1])))
s.listen()
while True:
    s.accept()[0].close()
"""


def free_port():
    with socket.socket() as s:
        s.bind(("127.0.0.1", 0))
        return s.getsockname()[1]


def answers(port):
    with socket.socket() as s:
        return s.connect_ex(("127.0.0.1", port)) == 0


class Launcher(unittest.TestCase):
    def setUp(self):
        held = tempfile.TemporaryDirectory()
        self.addCleanup(held.cleanup)
        self.dir = Path(held.name)
        self.stop, self.busy, self.port = self.dir / "stop", self.dir / "busy", free_port()
        (self.dir / "main.py").write_text(SERVER)

    def start(self, minutes="1"):
        run = subprocess.Popen([sys.executable, "-I", str(LAUNCHER), "--stop", str(self.stop), "--work", str(self.dir / "work"), "--busy", str(self.busy),
                                "--main", str(self.dir / "main.py"), "--port", str(self.port), "--minutes", minutes], stdout=subprocess.DEVNULL)
        self.addCleanup(run.wait)
        self.addCleanup(run.kill)
        return run

    def up(self, run):
        until = time.monotonic() + 10
        while not answers(self.port):
            self.assertIsNone(run.poll())
            self.assertLess(time.monotonic(), until)
            time.sleep(0.05)

    def ended(self, run, code):
        self.assertEqual(run.wait(5), code)
        self.assertFalse(answers(self.port))

    def test_the_stop_file_ends_it(self):
        run = self.start()
        self.up(run)
        self.stop.touch()
        self.ended(run, 0)

    def test_the_busy_flag_ends_it(self):
        run = self.start()
        self.up(run)
        self.busy.touch()
        self.ended(run, 4)

    def test_the_time_limit_ends_it(self):
        run = self.start("0.03")
        self.up(run)
        self.ended(run, 5)

    def test_it_does_not_start_on_a_port_that_answers(self):
        first = self.start()
        self.up(first)
        self.assertEqual(self.start().wait(5), 2)
        self.assertTrue(answers(self.port))

    def test_it_does_not_start_while_busy_or_with_an_old_stop_file(self):
        self.busy.touch()
        self.assertEqual(self.start().wait(5), 4)
        self.stop.touch()
        self.assertEqual(self.start().wait(5), 3)


if __name__ == "__main__":
    unittest.main()
