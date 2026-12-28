import argparse
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TESTS = os.path.join(ROOT, "Assets", "Tests", "EditMode")
CATEGORY = "PlayMode"
SURE, BROKEN, MAYBE, NONE = 0, 2, 3, 4
CATEGORIES = re.compile(r'\bCategory\(\s*"([^"]+)"\s*\)')
ENTERS = re.compile(r"\bnew\s+EnterPlayMode\b|\bEnterPlaymode\s*\(|\bisPlaying\s*=\s*true\b")
NAMESPACE = re.compile(r"^\s*namespace\s+([\w.]+)")
CLASS = re.compile(r"\bclass\s+(\w+)")
TEST = re.compile(r"[\[,]\s*(?:Test|TestCase|TestCaseSource|UnityTest)\b")
METHOD = re.compile(r"\bpublic\s+(?:async\s+)?(?:void|IEnumerator|Task)\s+(\w+)\s*\(")
LITERALS = re.compile(r'@"(?:[^"]|"")*"|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'|//.*')


def scan(folder=TESTS):
    methods, marks, entering = [], {}, set()
    for name in sorted(os.listdir(folder)):
        if not name.endswith(".cs"):
            continue
        with open(os.path.join(folder, name), encoding="utf-8-sig") as source:
            lines = source.read().splitlines()
        namespace, classes, depth, found_marks, is_test = "", [], 0, set(), False
        for line in lines:
            code = LITERALS.sub('""', line)
            space = NAMESPACE.match(code)
            if space:
                namespace = space.group(1) + "."
            if code.lstrip().startswith("["):
                found_marks.update(CATEGORIES.findall(line))
                is_test = is_test or bool(TEST.search(code))
            owner = namespace + "+".join(entry[0] for entry in classes)
            declared, method = CLASS.search(code), METHOD.search(code)
            if declared:
                classes.append([declared.group(1), depth, False])
                owner = namespace + "+".join(entry[0] for entry in classes)
                marks.setdefault(owner, set()).update(found_marks)
                found_marks, is_test = set(), False
            elif method and classes:
                if is_test:
                    methods.append((owner, method.group(1), found_marks))
                found_marks, is_test = set(), False
            if ENTERS.search(code):
                entering.add(owner)
            depth += code.count("{") - code.count("}")
            for entry in classes:
                entry[2] = entry[2] or depth > entry[1]
            while classes and classes[-1][2] and depth <= classes[-1][1]:
                classes.pop()
    return methods, marks, entering


def play_tests(folder=TESTS, skip=()):
    methods, marks, _ = scan(folder)
    names = []
    for owner, method, own in methods:
        categories = own | marks.get(owner, set())
        if CATEGORY in categories and not categories & set(skip):
            names.append(owner + "." + method)
    return names


def unmarked(folder=TESTS):
    _, marks, entering = scan(folder)
    return sorted(owner for owner in entering if CATEGORY not in marks.get(owner, set()))


def covers(pattern, name):
    try:
        return bool(re.search(pattern, name))
    except re.error:
        return True


def choose(names, test_filter=None):
    if not names:
        return NONE, []
    if not test_filter:
        return SURE, names
    if ";" in test_filter or test_filter.startswith("!"):
        return MAYBE, []
    try:
        re.compile(test_filter)
    except re.error:
        return MAYBE, []
    sure = [name for name in names if covers(test_filter, name)]
    if sure:
        return SURE, sure
    starts = [part.split("\\(")[0] for part in test_filter.split("|") if "\\(" in part]
    return (MAYBE if any(start and covers(start, name) for start in starts for name in names) else NONE), []


def main(argv):
    parser = argparse.ArgumentParser(description="Names the tests marked [Category(\"PlayMode\")], which run in a Unity process of their own. "
                                     "Exit 0: these run; 4: none; 3: the filter may match some, only Unity can tell.")
    parser.add_argument("--skip", action="append", default=[], metavar="CATEGORY", help="leave out tests that also carry this category")
    parser.add_argument("--check", action="store_true", help="fail when a test class enters play mode without the mark")
    parser.add_argument("filter", nargs="?", help="a regular expression, as for tools/test.sh")
    options = parser.parse_args(argv)
    if options.check:
        missing = unmarked()
        for owner in missing:
            print("play_tests: %s enters play mode, so its class needs [Category(\"%s\")]" % (owner, CATEGORY), file=sys.stderr)
        return BROKEN if missing else 0
    answer, names = choose(play_tests(skip=options.skip), options.filter)
    for name in names:
        print(name)
    return answer


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
