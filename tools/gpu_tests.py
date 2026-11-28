import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TESTS = os.path.join(ROOT, "Assets", "Tests", "EditMode")
CATEGORY = "Graphics"
MARK = re.compile(r'\bCategory\(\s*"%s"\s*\)' % CATEGORY)
NAMESPACE = re.compile(r"^\s*namespace\s+([\w.]+)")
CLASS = re.compile(r"\bclass\s+(\w+)")
LITERALS = re.compile(r'@"(?:[^"]|"")*"|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'|//.*')
METHOD = re.compile(r"^\s*public\s+(?:async\s+)?(?:void|IEnumerator|Task)\s+(\w+)\s*\(")


def marked(folder=TESTS):
    names = []
    for name in sorted(os.listdir(folder)):
        if not name.endswith(".cs"):
            continue
        with open(os.path.join(folder, name), encoding="utf-8-sig") as source:
            lines = source.read().splitlines()
        namespace = None
        classes = []
        depth = 0
        pending = False
        for line in lines:
            code = LITERALS.sub("", line)
            found = NAMESPACE.match(code)
            if found:
                namespace = found.group(1)
            if MARK.search(line):
                pending = True
            found = CLASS.search(code)
            if found and not code.lstrip().startswith("["):
                classes.append([found.group(1), depth, False])
                if pending:
                    names.append(".".join(filter(None, [namespace, "+".join(c[0] for c in classes)])))
                    pending = False
            else:
                found = METHOD.match(code)
                if found and pending:
                    owner = "+".join(c[0] for c in classes)
                    names.append(".".join(filter(None, [namespace, owner, found.group(1)])))
                    pending = False
            depth += code.count("{") - code.count("}")
            for entry in classes:
                entry[2] = entry[2] or depth > entry[1]
            while classes and classes[-1][2] and depth <= classes[-1][1]:
                classes.pop()
    return names


def main(argv):
    try:
        pattern = re.compile(argv[0]) if argv else None
    except re.error as problem:
        print("gpu_tests: %r is not a regular expression (%s)" % (argv[0], problem), file=sys.stderr)
        return 2
    for name in marked():
        if pattern is None or pattern.search(name):
            print(name)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
