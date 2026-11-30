import argparse
import itertools
import json
import os
import re
import sys
from dataclasses import dataclass, field

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from conventions import split_code

ROOT = os.path.realpath(os.path.join(HERE, ".."))


@dataclass(frozen=True)
class Layer:
    name: str
    folder: str
    may_reference: frozenset
    editor_only: bool = False
    packages_allowed: bool = True
    editor_packages_allowed: bool = False
    test_packages_allowed: bool = False
    needs_no_engine: bool = False
    needs_test_constraint: bool = False
    editor_code_guarded: bool = False


LAYERS = (
    Layer("core", "Assets/VuonTra/Core/", frozenset(), packages_allowed=False, needs_no_engine=True),
    Layer("runtime", "Assets/VuonTra/Game/", frozenset({"core", "vendor"}), editor_code_guarded=True),
    Layer("editor", "Assets/VuonTra/Editor/", frozenset({"core", "runtime", "editor", "vendor"}),
          editor_only=True, editor_packages_allowed=True),
    Layer("tests", "Assets/Tests/", frozenset({"core", "runtime", "editor", "vendor"}),
          editor_only=True, editor_packages_allowed=True, test_packages_allowed=True, needs_test_constraint=True),
    Layer("vendor", "Assets/Plugins/", frozenset({"vendor"})),
)

TEST_PACKAGES = {"UnityEngine.TestRunner", "UnityEditor.TestRunner", "Unity.PerformanceTesting"}
TEST_PACKAGE_PREFIXES = ("Unity.PerformanceTesting.", "Unity.TestTools.")
TEST_PRECOMPILED = {"nunit.framework.dll"}
TEST_CONSTRAINT = "UNITY_INCLUDE_TESTS"
EDITOR_SYMBOL = re.compile(r"\bUnityEditor\b")
EDITOR_DEFINE = "UNITY_EDITOR"
DIRECTIVE = re.compile(r"^\s*#\s*(if|elif|else|endif)\b(.*)$")
CONDITION_TOKEN = re.compile(r"\s*(&&|\|\||==|!=|!|\(|\)|[A-Za-z_]\w*)")
MAX_FREE_SYMBOLS = 12


@dataclass
class Assembly:
    name: str
    path: str
    layer: Layer
    references: list
    data: dict = field(repr=False)


def is_editor_package(name):
    return name.startswith("UnityEditor") or "Editor" in name.split(".")


def is_test_package(name):
    return name in TEST_PACKAGES or name.startswith(TEST_PACKAGE_PREFIXES) or "Tests" in name.split(".")


def layer_for(path):
    for layer in LAYERS:
        if path.startswith(layer.folder):
            return layer
    return None


def find_files(root, suffixes):
    found = []
    for base, dirs, files in os.walk(os.path.join(root, "Assets")):
        dirs[:] = sorted(d for d in dirs if not d.startswith("."))
        for name in sorted(files):
            if name.endswith(suffixes):
                found.append(os.path.relpath(os.path.join(base, name), root).replace(os.sep, "/"))
    return found


def load_assemblies(root, problems):
    assemblies = {}
    for path in find_files(root, (".asmdef", ".asmref")):
        layer = layer_for(path)
        if path.endswith(".asmref"):
            problems.append(f"{path}: assembly references are not mapped to a layer; give the folder its own .asmdef")
            continue
        if layer is None:
            problems.append(f"{path}: outside every layer folder in docs/architecture.md; add a layer to tools/layers.py and the doc first")
            continue
        with open(os.path.join(root, path), encoding="utf-8-sig") as f:
            data = json.load(f)
        name = data.get("name", "")
        if name in assemblies:
            problems.append(f"{path}: assembly name {name} is also used by {assemblies[name].path}")
            continue
        assemblies[name] = Assembly(name, path, layer, list(data.get("references", [])), data)
    return assemblies


def check_assembly(assembly, assemblies, problems):
    layer = assembly.layer
    data = assembly.data
    where = f"{assembly.path} ({assembly.name}, layer {layer.name})"
    for reference in assembly.references:
        if reference.startswith("GUID:"):
            problems.append(f"{where}: references {reference} by GUID; reference assemblies by name so the layer check can read them")
            continue
        target = assemblies.get(reference)
        if target is not None:
            if target.layer.name not in layer.may_reference:
                problems.append(f"{where}: may not reference {reference} (layer {target.layer.name})")
            continue
        if not layer.packages_allowed:
            problems.append(f"{where}: may not reference package {reference}; this layer references nothing")
        elif is_test_package(reference) and not layer.test_packages_allowed:
            problems.append(f"{where}: may not reference test assembly {reference}")
        elif is_editor_package(reference) and not layer.editor_packages_allowed:
            problems.append(f"{where}: may not reference editor assembly {reference}")
    for dll in data.get("precompiledReferences", []):
        if not layer.packages_allowed:
            problems.append(f"{where}: may not reference precompiled {dll}; this layer references nothing")
        elif dll in TEST_PRECOMPILED and not layer.test_packages_allowed:
            problems.append(f"{where}: may not reference test library {dll}")
    platforms = data.get("includePlatforms", [])
    if layer.editor_only and platforms != ["Editor"]:
        problems.append(f"{where}: must set includePlatforms to [\"Editor\"]")
    if not layer.editor_only and "Editor" in platforms:
        problems.append(f"{where}: runtime layer may not be editor-only")
    excluded_players = [p for p in data.get("excludePlatforms", []) if p != "Editor"]
    if not layer.editor_only and excluded_players:
        problems.append(f"{where}: runtime layer may not exclude player platforms {excluded_players}")
    if layer.needs_no_engine and data.get("noEngineReferences") is not True:
        problems.append(f"{where}: must set noEngineReferences to true")
    if layer.needs_test_constraint and TEST_CONSTRAINT not in data.get("defineConstraints", []):
        problems.append(f"{where}: must keep {TEST_CONSTRAINT} in defineConstraints")


def find_cycles(assemblies):
    cycles = []
    state = {}
    stack = []

    def visit(name):
        state[name] = "open"
        stack.append(name)
        for reference in assemblies[name].references:
            if reference not in assemblies:
                continue
            if state.get(reference) == "open":
                cycles.append(stack[stack.index(reference):] + [reference])
            elif reference not in state:
                visit(reference)
        stack.pop()
        state[name] = "done"

    for name in sorted(assemblies):
        if name not in state:
            visit(name)
    return cycles


class ConditionError(ValueError):
    pass


def parse_condition(text):
    tokens = []
    position = 0
    text = text.strip()
    while position < len(text):
        match = CONDITION_TOKEN.match(text, position)
        if not match:
            raise ConditionError(text)
        tokens.append(match.group(1))
        position = match.end()
        while position < len(text) and text[position].isspace():
            position += 1
    node, rest = parse_or(tokens)
    if rest:
        raise ConditionError(text)
    return node


def parse_or(tokens):
    node, tokens = parse_and(tokens)
    while tokens[:1] == ["||"]:
        right, tokens = parse_and(tokens[1:])
        node = ("or", node, right)
    return node, tokens


def parse_and(tokens):
    node, tokens = parse_equality(tokens)
    while tokens[:1] == ["&&"]:
        right, tokens = parse_equality(tokens[1:])
        node = ("and", node, right)
    return node, tokens


def parse_equality(tokens):
    node, tokens = parse_unary(tokens)
    while tokens[:1] in (["=="], ["!="]):
        operator = tokens[0]
        right, tokens = parse_unary(tokens[1:])
        node = ("eq" if operator == "==" else "ne", node, right)
    return node, tokens


def parse_unary(tokens):
    if not tokens:
        raise ConditionError("empty condition")
    head = tokens[0]
    if head == "!":
        node, rest = parse_unary(tokens[1:])
        return ("not", node), rest
    if head == "(":
        node, rest = parse_or(tokens[1:])
        if rest[:1] != [")"]:
            raise ConditionError("unbalanced parentheses")
        return node, rest[1:]
    if head in ("true", "false"):
        return ("const", head == "true"), tokens[1:]
    if head[0].isalpha() or head[0] == "_":
        return ("symbol", head), tokens[1:]
    raise ConditionError(head)


def evaluate(node, defined):
    kind = node[0]
    if kind == "const":
        return node[1]
    if kind == "symbol":
        return node[1] in defined
    if kind == "not":
        return not evaluate(node[1], defined)
    left, right = evaluate(node[1], defined), evaluate(node[2], defined)
    return {"and": left and right, "or": left or right, "eq": left == right, "ne": left != right}[kind]


def symbols_of(node):
    if node[0] == "symbol":
        return {node[1]}
    if node[0] == "const":
        return set()
    return set().union(*(symbols_of(child) for child in node[1:]))


def all_of(nodes):
    combined = ("const", True)
    for node in nodes:
        combined = ("and", combined, node)
    return combined


def none_of(nodes):
    return all_of([("not", node) for node in nodes])


def requires_editor(condition):
    free = sorted(symbols_of(condition) - {EDITOR_DEFINE})
    if len(free) > MAX_FREE_SYMBOLS:
        return False
    for values in itertools.product((False, True), repeat=len(free)):
        defined = {name for name, on in zip(free, values) if on}
        if evaluate(condition, defined):
            return False
    return True


def unguarded_editor_lines(text):
    code, _ = split_code(text)
    frames = []
    hits = []
    for number, line in enumerate(code.splitlines(), 1):
        directive = DIRECTIVE.match(line)
        if directive:
            keyword, rest = directive.group(1), directive.group(2)
            try:
                condition = parse_condition(rest) if keyword in ("if", "elif") else None
            except ConditionError:
                condition = ("const", True)
            if keyword == "if":
                frames.append({"taken": [condition], "branch": condition})
            elif keyword == "elif" and frames:
                frame = frames[-1]
                frame["branch"] = ("and", condition, none_of(frame["taken"]))
                frame["taken"].append(condition)
            elif keyword == "else" and frames:
                frames[-1]["branch"] = none_of(frames[-1]["taken"])
            elif keyword == "endif" and frames:
                frames.pop()
        elif EDITOR_SYMBOL.search(line) and not requires_editor(all_of(f["branch"] for f in frames)):
            hits.append(number)
    return hits


def check_editor_code(root, assemblies, problems):
    folders = [a.layer.folder for a in assemblies.values() if a.layer.editor_code_guarded]
    for path in find_files(root, (".cs",)):
        if not any(path.startswith(folder) for folder in folders):
            continue
        with open(os.path.join(root, path), encoding="utf-8-sig") as f:
            text = f.read()
        for number in unguarded_editor_lines(text):
            problems.append(f"{path}:{number}: runtime code uses UnityEditor outside a branch that only the editor compiles (#if UNITY_EDITOR, alone or with &&); the player build has no UnityEditor")


ADR_FOLDER = "docs/architecture"
ADR_INDEX = "docs/adr/README.md"
ADR_FILE = re.compile(r"^adr-\d{4}-.+\.md$", re.IGNORECASE)
NUMBERED = re.compile(r"^(adr-)?\d{4}", re.IGNORECASE)


def check_adr_index(root, problems):
    index_path = os.path.join(root, ADR_INDEX)
    folder = os.path.join(root, ADR_FOLDER)
    if not os.path.isfile(index_path) or not os.path.isdir(folder):
        return
    with open(index_path, encoding="utf-8") as f:
        index = f.read()
    for name in sorted(os.listdir(folder)):
        if ADR_FILE.match(name) and not name.startswith("adr-"):
            problems.append(f"{ADR_FOLDER}/{name}: name ADR files in lowercase, adr-NNNN-<slug>.md")
        if ADR_FILE.match(name) and f"(../architecture/{name})" not in index:
            problems.append(f"{ADR_FOLDER}/{name}: missing from the ADR index {ADR_INDEX}")
    for name in sorted(os.listdir(os.path.dirname(index_path))):
        if NUMBERED.match(name) and name != "0000-template.md":
            problems.append(f"docs/adr/{name}: ADRs live in {ADR_FOLDER}/ in one number series; move it there and link it from {ADR_INDEX}")


def check(root):
    problems = []
    assemblies = load_assemblies(root, problems)
    for assembly in assemblies.values():
        check_assembly(assembly, assemblies, problems)
    for cycle in find_cycles(assemblies):
        problems.append("assembly cycle: " + " -> ".join(cycle))
    check_editor_code(root, assemblies, problems)
    check_adr_index(root, problems)
    return assemblies, problems


def main(argv=None):
    parser = argparse.ArgumentParser(description="Fail when an assembly definition crosses the layers in docs/architecture.md.")
    parser.add_argument("--root", default=ROOT)
    args = parser.parse_args(argv)
    assemblies, problems = check(os.path.realpath(args.root))
    for problem in problems:
        print(problem)
    if problems:
        print(f"layers: {len(problems)} problem(s). The allowed directions are in docs/architecture.md; change the doc and an ADR before the rule.")
        return 1
    by_layer = {}
    for assembly in assemblies.values():
        by_layer.setdefault(assembly.layer.name, []).append(assembly.name)
    summary = "; ".join(f"{name}: {', '.join(sorted(names))}" for name, names in sorted(by_layer.items()))
    print(f"layers: {len(assemblies)} assemblies hold their layers ({summary})")
    return 0


if __name__ == "__main__":
    sys.exit(main())
