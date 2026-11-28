import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TESTS = os.path.join(ROOT, "Assets", "Tests", "EditMode")
CATEGORY = "Graphics"
MARK = re.compile(r'\bCategory\(\s*"%s"\s*\)' % CATEGORY)
NAMESPACE = re.compile(r"^\s*namespace\s+([\w.]+)")
CLASS = re.compile(r"\bclass\s+(\w+)")
METHOD = re.compile(r"^\s*public\s+(?:async\s+)?(?:void|IEnumerator|Task)\s+(\w+)\s*\(")


def marked(folder=TESTS):
    names = []
    for name in sorted(os.listdir(folder)):
        if not name.endswith(".cs"):
            continue
        with open(os.path.join(folder, name), encoding="utf-8-sig") as source:
            lines = source.read().splitlines()
        namespace = owner = None
        pending = False
        for line in lines:
            found = NAMESPACE.match(line)
            if found:
                namespace = found.group(1)
            if MARK.search(line):
                pending = True
            found = CLASS.search(line)
            if found and not line.lstrip().startswith("["):
                owner = found.group(1)
                if pending:
                    names.append(".".join(filter(None, [namespace, owner])))
                    pending = False
                continue
            found = METHOD.match(line)
            if found and pending:
                names.append(".".join(filter(None, [namespace, owner, found.group(1)])))
                pending = False
    return names


def main(argv):
    pattern = re.compile(argv[0]) if argv else None
    for name in marked():
        if pattern is None or pattern.search(name):
            print(name)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
