import argparse
import os
import runpy
import socket
import sys
import threading
import time
from pathlib import Path

PORTABLE = Path(r"D:\AI\ComfyUI_windows_portable")
BUSY = Path(r"D:\Projects\.pc-busy")
HOST = "127.0.0.1"
LONGEST = 20.0
STOPPED, PORT_TAKEN, STOP_LEFT_OVER, PC_BUSY, TIME_UP, WATCH_BROKE = 0, 2, 3, 4, 5, 6


def answers(port):
    try:
        with socket.create_connection((HOST, port), 2):
            return True
    except OSError:
        return False


def leave(code, why):
    try:
        print("mo_comfy: ending, " + why, flush=True)
    finally:
        os._exit(code)


def watch(stop, busy, until):
    try:
        while True:
            if stop.exists():
                leave(STOPPED, "the stop file is there")
            if busy.exists():
                leave(PC_BUSY, "the PC is busy")
            if time.monotonic() >= until:
                leave(TIME_UP, "the time is up")
            time.sleep(0.5)
    finally:
        os._exit(WATCH_BROKE)


def main():
    ap = argparse.ArgumentParser(description="Runs ComfyUI inside this process on 127.0.0.1 and ends the process on a stop file, on the PC busy flag, or when the time is up.")
    ap.add_argument("--stop", type=Path)
    ap.add_argument("--work", type=Path, help="folder for everything ComfyUI writes")
    ap.add_argument("--minutes", type=float, default=LONGEST)
    ap.add_argument("--port", type=int, default=8188)
    ap.add_argument("--main", type=Path, default=PORTABLE / "ComfyUI" / "main.py")
    ap.add_argument("--busy", type=Path, default=BUSY)
    ap.add_argument("--ask", action="store_true", help="only say whether the port answers: exit 0 when silent, 2 when it answers")
    args = ap.parse_args()
    if args.ask:
        taken = answers(args.port)
        print("answers" if taken else "silent", flush=True)
        return PORT_TAKEN if taken else 0
    if args.stop is None or args.work is None:
        ap.error("--stop and --work are needed")
    if args.stop.exists():
        return STOP_LEFT_OVER
    if args.busy.exists():
        return PC_BUSY
    if answers(args.port):
        return PORT_TAKEN
    until = time.monotonic() + 60 * min(args.minutes, LONGEST)
    threading.Thread(target=watch, args=(args.stop, args.busy, until), daemon=True).start()
    folders = []
    for name in ("input", "output", "temp", "user", "previews"):
        folder = args.work.resolve() / name
        folder.mkdir(parents=True, exist_ok=True)
        folders += [f"--{name}-directory", str(folder)]
    sys.dont_write_bytecode = True
    sys.argv = [str(args.main), "--listen", HOST, "--port", str(args.port), "--disable-auto-launch", "--offline", *folders]
    sys.path.insert(0, str(args.main.parent))
    runpy.run_path(str(args.main), run_name="__main__")
    return 0


if __name__ == "__main__":
    sys.exit(main())
