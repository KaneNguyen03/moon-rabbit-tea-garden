import argparse
import fnmatch
import json
import os
import shutil
import subprocess
import sys
import time

USAGE = """\
python3 -I tools/worktree.py new <name> [--branch B] [--from REF] [--warm]
    makes <root>/<name> with git from WSL (LF line endings), detached at REF (default origin/main),
    or on branch B (made from REF when it does not exist). --warm copies Library from the newest
    idle worktree on the same Unity version; Unity validates the cache on its next import.
python3 -I tools/worktree.py clean [--yes] [--all] [--min-age-hours H]
    lists worktrees under <root> and says which are finished: HEAD already in origin/main, no
    changes, no Unity lockfile, not used for H hours (default 12). Removes them only with --yes.
    Never the main checkout, the checkout it runs in, an Orca workspace, a checkout a process works in,
    or the head of an open pull request. --all also lists worktrees outside <root>.
<root> is MRTG_WT_ROOT, else /mnt/d/Projects/mrtg-wt on the PC, else mrtg-wt next to the main checkout."""


REGENERATED = ("Library", "Temp", "Obj", "obj", "Logs", "UserSettings", "MemoryCaptures", "Recordings",
               ".vs", ".vscode", ".idea", "__pycache__", "*.csproj", "*.sln", "*.slnx", "*.suo", "*.user",
               "*.pidb", "*.booproj", "*.unityproj", "TestResults*.xml", "PerformanceTestResults.json",
               "*.pyc", ".DS_Store")


class Refused(Exception):
    pass


def git(cwd, *args, check=True):
    result = subprocess.run(["git", "-C", cwd, *args], capture_output=True, text=True)
    if check and result.returncode != 0:
        raise Refused("git " + " ".join(args) + ": " + result.stderr.strip())
    return result


def here():
    return os.path.realpath(git(os.getcwd(), "rev-parse", "--show-toplevel").stdout.strip())


def worktrees(cwd):
    found, entry = [], {}
    for line in git(cwd, "worktree", "list", "--porcelain").stdout.splitlines() + [""]:
        if not line:
            if entry:
                found.append(entry)
            entry = {}
            continue
        key, _, value = line.partition(" ")
        entry[key] = value if value else True
    for item in found:
        item["worktree"] = os.path.realpath(item["worktree"])
    return found


def main_checkout(cwd):
    return worktrees(cwd)[0]["worktree"]


def root_dir(main):
    if os.environ.get("MRTG_WT_ROOT"):
        return os.path.realpath(os.environ["MRTG_WT_ROOT"])
    if os.path.isdir("/mnt/d/Projects"):
        return "/mnt/d/Projects/mrtg-wt"
    return os.path.join(os.path.dirname(main), "mrtg-wt")


def has_origin(main):
    return "origin" in git(main, "remote").stdout.split()


def target(main):
    for ref in ("origin/main", "main"):
        if git(main, "rev-parse", "--verify", "-q", ref + "^{commit}", check=False).returncode == 0:
            return ref
    raise Refused("neither origin/main nor main exists")


def unity_version(path):
    try:
        with open(os.path.join(path, "ProjectSettings", "ProjectVersion.txt")) as handle:
            for line in handle:
                if line.startswith("m_EditorVersion:"):
                    return line.split(":", 1)[1].strip()
    except OSError:
        pass
    return None


def unity_holds(path):
    return os.path.exists(os.path.join(path, "Temp", "UnityLockfile"))


def library_time(path):
    for name in ("Library/ArtifactDB", "Library/SourceAssetDB", "Library"):
        full = os.path.join(path, name)
        if os.path.exists(full):
            return os.path.getmtime(full)
    return None


def donor(cwd, dest):
    version = unity_version(dest)
    if not version:
        return None
    best = None
    for item in worktrees(cwd):
        path = item["worktree"]
        if path == dest or not os.path.isdir(os.path.join(path, "Library")):
            continue
        if unity_version(path) != version or unity_holds(path):
            continue
        stamp = library_time(path)
        if best is None or stamp > best[0]:
            best = (stamp, path)
    return best[1] if best else None


def copy_library(source, dest):
    partial = os.path.join(dest, "Library.partial")
    try:
        shutil.copytree(os.path.join(source, "Library"), partial, symlinks=True)
    except BaseException:
        shutil.rmtree(partial, ignore_errors=True)
        raise
    os.rename(partial, os.path.join(dest, "Library"))


def crlf_files(path):
    bad = []
    for name in ("tools/unity-gate.sh", "tools/unity-env.sh", "tools/test.sh"):
        full = os.path.join(path, name)
        if os.path.exists(full):
            with open(full, "rb") as handle:
                if b"\r\n" in handle.read():
                    bad.append(name)
    return bad


def on_wsl():
    choice = os.environ.get("UNITY_GATE_WSL", "")
    if choice:
        return choice != "0"
    try:
        with open("/proc/version") as handle:
            return "microsoft" in handle.read().lower()
    except OSError:
        return False


def busy_flag():
    if os.environ.get("UNITY_GATE_BUSY"):
        return os.environ["UNITY_GATE_BUSY"]
    if on_wsl():
        return os.path.join(os.environ.get("UNITY_GATE_PC_DIR", "/mnt/d/Projects"), ".pc-busy")
    return os.path.join(os.environ.get("UNITY_GATE_STATE", "/tmp"), "unity-gate-busy")


def require_pc_free():
    flag = busy_flag()
    if os.path.exists(flag):
        raise Refused("PC busy: %s; no Library copy or cleanup while the owner plays" % flag)
    try:
        os.listdir(os.path.dirname(flag))
    except OSError:
        raise Refused("cannot check the busy flag %s; no Library copy or cleanup" % flag)


def new(args):
    if args.warm:
        require_pc_free()
    cwd = os.getcwd()
    main = main_checkout(cwd)
    dest = os.path.join(root_dir(main), args.name)
    if os.path.exists(dest):
        raise Refused("%s already exists" % dest)
    if has_origin(main):
        git(main, "fetch", "-q", "origin")
    start = args.ref or target(main)
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    if args.branch and git(main, "rev-parse", "--verify", "-q", "refs/heads/" + args.branch, check=False).returncode == 0:
        git(main, "-c", "core.autocrlf=false", "worktree", "add", dest, args.branch)
    elif args.branch:
        git(main, "-c", "core.autocrlf=false", "worktree", "add", "-b", args.branch, dest, start)
    else:
        git(main, "-c", "core.autocrlf=false", "worktree", "add", "--detach", dest, start)
    dest = os.path.realpath(dest)
    print("worktree: made %s at %s" % (dest, git(dest, "rev-parse", "--short", "HEAD").stdout.strip()))
    bad = crlf_files(dest)
    if bad:
        raise Refused("%s has CRLF line endings in %s; make worktrees with git from WSL, not Windows git"
                      % (dest, ", ".join(bad)))
    if args.warm:
        source = donor(cwd, dest)
        if source is None:
            print("worktree: no warm Library on Unity %s that Unity does not hold; the first run imports from scratch"
                  % unity_version(dest))
        else:
            began = time.time()
            copy_library(source, dest)
            print("worktree: Library copied from %s in %d s" % (source, time.time() - began))
    return 0


def last_used(path):
    gitdir = git(path, "rev-parse", "--absolute-git-dir").stdout.strip()
    stamps = [os.path.getmtime(p) for p in (os.path.join(gitdir, "HEAD"), os.path.join(gitdir, "index"),
                                             os.path.join(path, "Logs"), os.path.join(path, "Temp"))
              if os.path.exists(p)]
    return max(stamps) if stamps else 0


REGENERATED_PATHS = ("tools/ci/bin", "tools/ci/obj")


def regenerated(name):
    clean = name.strip("/")
    parts = [part for part in clean.split("/") if part]
    if any(clean == path or clean.startswith(path + "/") for path in REGENERATED_PATHS):
        return True
    return any(fnmatch.fnmatch(part, pattern) for part in parts for pattern in REGENERATED)


def orca_roots():
    listed = os.environ.get("MRTG_ORCA_WORKSPACES")
    if listed is not None:
        return [os.path.realpath(p) for p in listed.split(os.pathsep) if p]
    return [os.path.realpath(os.path.expanduser("~/orca/workspaces"))]


def inside(path, root):
    return (path + os.sep).startswith(root.rstrip(os.sep) + os.sep)


def busy_processes():
    found = {}
    if not os.path.isdir("/proc"):
        return found
    for pid in os.listdir("/proc"):
        if not pid.isdigit() or int(pid) == os.getpid():
            continue
        try:
            found[pid] = os.path.realpath(os.readlink("/proc/%s/cwd" % pid))
        except OSError:
            continue
    return found


def open_pulls(main):
    command = os.environ.get("MRTG_GH", "gh")
    try:
        result = subprocess.run([command, "pr", "list", "--state", "open", "--limit", "200", "--json",
                                 "number,headRefName,headRefOid"], cwd=main, capture_output=True, text=True,
                                timeout=60)
    except (OSError, subprocess.TimeoutExpired):
        return None
    if result.returncode != 0:
        return None
    try:
        return json.loads(result.stdout)
    except ValueError:
        return None


def open_pull(item, pulls):
    branch = item.get("branch", "").replace("refs/heads/", "")
    for pull in pulls:
        if pull.get("headRefOid") == item.get("HEAD") or (branch and pull.get("headRefName") == branch):
            return pull.get("number")
    return None


def verdict(item, main, current, root, ref, min_age, everywhere, pulls, processes):
    path = item["worktree"]
    if path == main:
        return "keep", "main checkout"
    if path == current:
        return "keep", "this checkout"
    if not everywhere and not (path + os.sep).startswith(root + os.sep):
        return "skip", "outside %s (--all looks there)" % root
    if "locked" in item:
        return "keep", "locked"
    for orca in orca_roots():
        if inside(path, orca):
            return "keep", "Orca workspace; close it in Orca, never here"
    working = sorted(pid for pid, cwd in processes.items() if inside(cwd, path))
    if working:
        return "keep", "process %s works in it" % ", ".join(working[:3])
    if pulls is None:
        return "keep", "open pull requests unknown (gh pr list failed)"
    number = open_pull(item, pulls)
    if number:
        return "keep", "head of open pull request #%s" % number
    if "prunable" in item or not os.path.isdir(path):
        return "keep", "folder missing; git worktree prune (from WSL) drops the record"
    if git(main, "merge-base", "--is-ancestor", item["HEAD"], ref, check=False).returncode != 0:
        return "keep", "not merged into %s" % ref
    changed = git(path, "--no-optional-locks", "status", "--porcelain", "--untracked-files=all").stdout.splitlines()
    if changed:
        return "keep", "%d changed files" % len(changed)
    ignored = git(path, "ls-files", "--others", "--ignored", "--exclude-standard", "--directory", "-z").stdout.split("\0")
    kept = []
    for name in ignored:
        if not name or regenerated(name):
            continue
        if name.endswith("/"):
            inner = git(path, "ls-files", "--others", "--ignored", "--exclude-standard", "-z", "--", name).stdout
            kept += [entry for entry in inner.split("\0") if entry and not regenerated(entry)]
        else:
            kept.append(name)
    if kept:
        return "keep", "ignored files Unity does not regenerate (%s); inspect manually" % ", ".join(kept[:3])
    if unity_holds(path):
        return "keep", "Unity lockfile in Temp"
    hours = (time.time() - last_used(path)) / 3600
    if hours < min_age:
        return "keep", "used %.1f h ago" % hours
    return "finished", "merged, clean, unused for %.0f h" % hours


def remove(main, path):
    git(main, "worktree", "remove", path)


def clean(args):
    if args.yes:
        require_pc_free()
    main = main_checkout(os.getcwd())
    current = here()
    root = root_dir(main)
    if has_origin(main):
        git(main, "fetch", "-q", "origin")
    ref = target(main)
    pulls = open_pulls(main)
    processes = busy_processes()
    finished = []
    for item in worktrees(main):
        kind, why = verdict(item, main, current, root, ref, args.min_age_hours, args.all, pulls, processes)
        if kind == "skip":
            continue
        label = item.get("branch", "").replace("refs/heads/", "") or "detached"
        print("%-9s %s  [%s]  %s" % (kind, item["worktree"], label, why))
        if kind == "finished":
            finished.append(item["worktree"])
    if not finished:
        print("worktree: nothing finished to remove")
        return 0
    if not args.yes:
        print("worktree: %d finished; nothing removed (dry run). python3 -I tools/worktree.py clean --yes removes them" % len(finished))
        return 0
    for path in finished:
        item = next((w for w in worktrees(main) if w["worktree"] == path), None)
        again = verdict(item, main, current, root, ref, args.min_age_hours, args.all, open_pulls(main),
                        busy_processes()) if item else None
        if again is None or again[0] != "finished":
            raise Refused("%s changed since listing; not removed" % path)
        remove(main, path)
        print("removed   %s" % path)
    return 0


def main(argv):
    parser = argparse.ArgumentParser(prog="python3 -I tools/worktree.py", usage=USAGE)
    commands = parser.add_subparsers(dest="command", required=True)
    made = commands.add_parser("new")
    made.add_argument("name")
    made.add_argument("--branch")
    made.add_argument("--from", dest="ref")
    made.add_argument("--warm", action="store_true")
    swept = commands.add_parser("clean")
    swept.add_argument("--yes", action="store_true")
    swept.add_argument("--all", action="store_true")
    swept.add_argument("--min-age-hours", type=float, default=12)
    args = parser.parse_args(argv)
    if args.command == "new" and (not args.name or not all(c.isalnum() or c in "_-" for c in args.name)):
        parser.error("the name is one folder name, e.g. issue-204")
    if args.command == "clean" and args.min_age_hours < 0:
        parser.error("minimum age must be nonnegative")
    try:
        return {"new": new, "clean": clean}[args.command](args)
    except (Refused, OSError) as problem:
        print("worktree: " + str(problem), file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
