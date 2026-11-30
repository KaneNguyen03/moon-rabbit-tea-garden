import argparse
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

TEST_PACKAGES = {"UnityEngine.TestRunner", "UnityEditor.TestRunner"}
TEST_PRECOMPILED = {"nunit.framework.dll"}
TEST_CONSTRAINT = "UNITY_INCLUDE_TESTS"
EDITOR_SYMBOL = re.compile(r"\bUnityEditor\b")
EDITOR_GUARD = re.compile(r"(?<![!\w])UNITY_EDITOR\b")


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
    return name in TEST_PACKAGES or "Tests" in name.split(".")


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


def unguarded_editor_lines(text):
    code, _ = split_code(text)
    guards = []
    hits = []
    for number, line in enumerate(code.splitlines(), 1):
        directive = line.strip()
        if directive.startswith("#if"):
            guards.append(bool(EDITOR_GUARD.search(directive)))
        elif directive.startswith("#elif") and guards:
            guards[-1] = bool(EDITOR_GUARD.search(directive))
        elif directive.startswith("#else") and guards:
            guards[-1] = False
        elif directive.startswith("#endif") and guards:
            guards.pop()
        elif EDITOR_SYMBOL.search(line) and not any(guards):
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
            problems.append(f"{path}:{number}: runtime code uses UnityEditor outside #if UNITY_EDITOR; the player build has no UnityEditor")


ADR_FOLDER = "docs/architecture"
ADR_INDEX = "docs/adr/README.md"
ADR_FILE = re.compile(r"^adr-\d{4}-.+\.md$")
NUMBERED = re.compile(r"^(adr-)?\d{4}")


def check_adr_index(root, problems):
    index_path = os.path.join(root, ADR_INDEX)
    folder = os.path.join(root, ADR_FOLDER)
    if not os.path.isfile(index_path) or not os.path.isdir(folder):
        return
    with open(index_path, encoding="utf-8") as f:
        index = f.read()
    for name in sorted(os.listdir(folder)):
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
