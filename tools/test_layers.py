import json
import os
import shutil
import subprocess
import sys
import tempfile
import unittest

HERE = os.path.dirname(os.path.abspath(__file__))
SCRIPT = os.path.join(HERE, "layers.py")
sys.path.insert(0, HERE)
import layers


def asmdef(name, references=(), **extra):
    data = {"name": name, "references": list(references), "includePlatforms": [], "noEngineReferences": False}
    data.update(extra)
    return data


EDITOR = {"includePlatforms": ["Editor"]}


class Project:
    def __init__(self):
        self.root = tempfile.mkdtemp()

    def write(self, path, content):
        full = os.path.join(self.root, path)
        os.makedirs(os.path.dirname(full), exist_ok=True)
        with open(full, "w", encoding="utf-8") as f:
            f.write(content if isinstance(content, str) else json.dumps(content))

    def problems(self):
        return layers.check(self.root)[1]


def healthy():
    project = Project()
    project.write("Assets/VuonTra/Core/VuonTra.Core.asmdef", asmdef("VuonTra.Core", noEngineReferences=True))
    project.write("Assets/VuonTra/Game/VuonTra.Game.asmdef", asmdef("VuonTra.Game", ["VuonTra.Core", "DOTween.Modules", "UnityEngine.UI"]))
    project.write("Assets/VuonTra/Editor/VuonTra.Editor.asmdef",
                  asmdef("VuonTra.Editor", ["VuonTra.Core", "VuonTra.Game", "Unity.Localization.Editor"], **EDITOR))
    project.write("Assets/Tests/EditMode/VuonTra.Core.Tests.asmdef",
                  asmdef("VuonTra.Core.Tests", ["VuonTra.Core", "VuonTra.Game", "VuonTra.Editor", "UnityEngine.TestRunner", "UnityEditor.TestRunner"],
                         precompiledReferences=["nunit.framework.dll"], defineConstraints=["UNITY_INCLUDE_TESTS"], **EDITOR))
    project.write("Assets/Plugins/Demigiant/DOTween.Modules.asmdef", asmdef("DOTween.Modules", ["UnityEngine.UI"]))
    return project


class Layers(unittest.TestCase):
    def setUp(self):
        self.project = healthy()

    def tearDown(self):
        shutil.rmtree(self.project.root)

    def replace(self, path, data):
        self.project.write(path, data)
        return self.project.problems()

    def test_the_layers_as_they_are_today_pass(self):
        self.assertEqual([], self.project.problems())

    def test_core_referencing_anything_fails(self):
        for reference in ("VuonTra.Game", "UnityEngine.UI", "UnityEditor.UI"):
            problems = self.replace("Assets/VuonTra/Core/VuonTra.Core.asmdef", asmdef("VuonTra.Core", [reference], noEngineReferences=True))
            self.assertTrue(any("may not reference" in p for p in problems), reference)

    def test_core_must_stay_free_of_the_engine(self):
        problems = self.replace("Assets/VuonTra/Core/VuonTra.Core.asmdef", asmdef("VuonTra.Core"))
        self.assertTrue(any("noEngineReferences" in p for p in problems))

    def test_runtime_referencing_editor_or_tests_fails(self):
        for reference in ("VuonTra.Editor", "Unity.2D.Animation.Editor", "UnityEditor.UI", "UnityEngine.TestRunner", "VuonTra.Core.Tests"):
            problems = self.replace("Assets/VuonTra/Game/VuonTra.Game.asmdef", asmdef("VuonTra.Game", ["VuonTra.Core", reference]))
            self.assertTrue(any("may not reference" in p for p in problems), reference)

    def test_runtime_referencing_performance_or_coverage_tools_fails(self):
        for reference in ("Unity.PerformanceTesting", "Unity.TestTools.CodeCoverage"):
            problems = self.replace("Assets/VuonTra/Game/VuonTra.Game.asmdef", asmdef("VuonTra.Game", ["VuonTra.Core", reference]))
            self.assertTrue(any("test assembly" in p for p in problems), reference)

    def test_runtime_excluding_player_platforms_fails(self):
        problems = self.replace("Assets/VuonTra/Game/VuonTra.Game.asmdef",
                                asmdef("VuonTra.Game", ["VuonTra.Core"], excludePlatforms=["Android", "iOS", "WebGL"]))
        self.assertTrue(any("exclude player platforms" in p for p in problems))

    def test_runtime_with_nunit_fails(self):
        problems = self.replace("Assets/VuonTra/Game/VuonTra.Game.asmdef",
                                asmdef("VuonTra.Game", ["VuonTra.Core"], precompiledReferences=["nunit.framework.dll"]))
        self.assertTrue(any("nunit" in p for p in problems))

    def test_editor_assembly_must_be_editor_only(self):
        problems = self.replace("Assets/VuonTra/Editor/VuonTra.Editor.asmdef", asmdef("VuonTra.Editor", ["VuonTra.Game"]))
        self.assertTrue(any("includePlatforms" in p for p in problems))

    def test_editor_referencing_tests_fails(self):
        problems = self.replace("Assets/VuonTra/Editor/VuonTra.Editor.asmdef", asmdef("VuonTra.Editor", ["VuonTra.Core.Tests"], **EDITOR))
        self.assertTrue(any("VuonTra.Core.Tests" in p for p in problems))

    def test_tests_keep_their_define_constraint(self):
        problems = self.replace("Assets/Tests/EditMode/VuonTra.Core.Tests.asmdef", asmdef("VuonTra.Core.Tests", ["VuonTra.Core"], **EDITOR))
        self.assertTrue(any("UNITY_INCLUDE_TESTS" in p for p in problems))

    def test_vendor_referencing_first_party_fails(self):
        problems = self.replace("Assets/Plugins/Demigiant/DOTween.Modules.asmdef", asmdef("DOTween.Modules", ["VuonTra.Game"]))
        self.assertTrue(any("DOTween.Modules" in p and "VuonTra.Game" in p for p in problems))

    def test_a_cycle_is_named(self):
        self.project.write("Assets/VuonTra/Editor/Tools/VuonTra.Editor.Tools.asmdef", asmdef("VuonTra.Editor.Tools", ["VuonTra.Editor"], **EDITOR))
        problems = self.replace("Assets/VuonTra/Editor/VuonTra.Editor.asmdef", asmdef("VuonTra.Editor", ["VuonTra.Editor.Tools"], **EDITOR))
        self.assertTrue(any(p.startswith("assembly cycle:") for p in problems))

    def test_an_assembly_outside_every_layer_fails(self):
        problems = self.replace("Assets/Stray/Stray.asmdef", asmdef("Stray"))
        self.assertTrue(any("outside every layer" in p for p in problems))

    def test_an_asmref_fails(self):
        problems = self.replace("Assets/VuonTra/Game/Extra/Extra.asmref", {"reference": "VuonTra.Core"})
        self.assertTrue(any(".asmref" in p for p in problems))

    def test_guid_references_fail(self):
        problems = self.replace("Assets/VuonTra/Game/VuonTra.Game.asmdef", asmdef("VuonTra.Game", ["GUID:0123456789abcdef"]))
        self.assertTrue(any("by GUID" in p for p in problems))

    def test_duplicate_names_fail(self):
        problems = self.replace("Assets/VuonTra/Game/Other/Other.asmdef", asmdef("VuonTra.Game", ["VuonTra.Core"]))
        self.assertTrue(any("also used by" in p for p in problems))


class EditorCode(unittest.TestCase):
    def test_unguarded_editor_use_is_found(self):
        self.assertEqual([1], layers.unguarded_editor_lines("using UnityEditor;\nclass A {}\n"))

    def test_guarded_editor_use_passes(self):
        text = "#if UNITY_EDITOR\nusing UnityEditor;\n#endif\nclass A { void B() {\n#if UNITY_EDITOR && DEV\nUnityEditor.EditorApplication.isPaused = true;\n#endif\n} }\n"
        self.assertEqual([], layers.unguarded_editor_lines(text))

    def test_the_else_branch_and_a_negated_guard_are_not_guarded(self):
        text = "#if UNITY_EDITOR\nint a;\n#else\nusing UnityEditor;\n#endif\n#if !UNITY_EDITOR\nusing UnityEditor;\n#endif\n"
        self.assertEqual([4, 7], layers.unguarded_editor_lines(text))

    def guarded(self, condition):
        return layers.unguarded_editor_lines(f"#if {condition}\nusing UnityEditor;\n#endif\n") == []

    def test_plain_editor_guard_passes(self):
        self.assertTrue(self.guarded("UNITY_EDITOR"))

    def test_editor_and_another_symbol_passes(self):
        self.assertTrue(self.guarded("UNITY_EDITOR && DEBUG"))
        self.assertTrue(self.guarded("(UNITY_EDITOR) && !UNITY_WEBGL"))

    def test_editor_or_a_player_symbol_fails(self):
        for condition in ("UNITY_EDITOR || UNITY_ANDROID", "UNITY_EDITOR || DEVELOPMENT_BUILD", "UNITY_ANDROID || UNITY_EDITOR",
                          "!UNITY_EDITOR", "UNITY_EDITOR == false", "true", "UNITY_ANDROID"):
            self.assertFalse(self.guarded(condition), condition)

    def test_else_of_an_editor_guard_fails_and_else_of_a_negated_guard_passes(self):
        self.assertEqual([4], layers.unguarded_editor_lines("#if UNITY_EDITOR\nint a;\n#else\nusing UnityEditor;\n#endif\n"))
        self.assertEqual([], layers.unguarded_editor_lines("#if !UNITY_EDITOR\nint a;\n#else\nusing UnityEditor;\n#endif\n"))

    def test_elif_after_an_editor_branch_is_not_guarded(self):
        text = "#if UNITY_EDITOR\nint a;\n#elif UNITY_ANDROID\nusing UnityEditor;\n#endif\n"
        self.assertEqual([4], layers.unguarded_editor_lines(text))

    def test_nested_branches_combine(self):
        text = "#if UNITY_EDITOR || UNITY_ANDROID\n#if !UNITY_ANDROID\nusing UnityEditor;\n#endif\n#endif\n"
        self.assertEqual([], layers.unguarded_editor_lines(text))
        text = "#if UNITY_ANDROID\n#if UNITY_EDITOR || DEBUG\nusing UnityEditor;\n#endif\n#endif\n"
        self.assertEqual([3], layers.unguarded_editor_lines(text))

    def test_an_unreadable_condition_counts_as_unguarded(self):
        self.assertFalse(self.guarded("UNITY_EDITOR &&"))

    def test_strings_and_comments_do_not_count(self):
        self.assertEqual([], layers.unguarded_editor_lines('string s = "UnityEditor";\nint x;\n'))

    def test_runtime_file_with_editor_use_fails_the_project(self):
        project = healthy()
        try:
            project.write("Assets/VuonTra/Game/Probe.cs", "using UnityEditor;\n")
            self.assertTrue(any("Probe.cs:1" in p for p in project.problems()))
        finally:
            shutil.rmtree(project.root)


class AdrIndex(unittest.TestCase):
    def setUp(self):
        self.project = healthy()
        self.project.write("docs/architecture/adr-0001-core.md", "# ADR-0001\n")
        self.project.write("docs/adr/0000-template.md", "# template\n")
        self.project.write("docs/adr/README.md", "| [0001](../architecture/adr-0001-core.md) |\n")

    def tearDown(self):
        shutil.rmtree(self.project.root)

    def test_every_adr_linked_passes(self):
        self.assertEqual([], self.project.problems())

    def test_an_adr_missing_from_the_index_fails(self):
        self.project.write("docs/architecture/adr-0002-data.md", "# ADR-0002\n")
        self.assertTrue(any("adr-0002-data.md: missing from the ADR index" in p for p in self.project.problems()))

    def test_uppercase_adr_names_fail_in_both_folders(self):
        self.project.write("docs/architecture/ADR-0002-data.md", "# ADR-0002\n")
        self.project.write("docs/adr/ADR-0003-more.md", "# ADR-0003\n")
        problems = self.project.problems()
        self.assertTrue(any("ADR-0002-data.md: name ADR files in lowercase" in p for p in problems))
        self.assertTrue(any("ADR-0002-data.md: missing from the ADR index" in p for p in problems))
        self.assertTrue(any("docs/adr/ADR-0003-more.md" in p for p in problems))

    def test_a_numbered_adr_in_docs_adr_fails(self):
        self.project.write("docs/adr/0002-data.md", "# ADR-0002\n")
        self.assertTrue(any("docs/adr/0002-data.md" in p for p in self.project.problems()))


class Command(unittest.TestCase):
    def run_script(self, root):
        return subprocess.run([sys.executable, "-I", SCRIPT, "--root", root], capture_output=True, text=True)

    def test_exit_codes(self):
        project = healthy()
        try:
            self.assertEqual(0, self.run_script(project.root).returncode)
            project.write("Assets/VuonTra/Core/VuonTra.Core.asmdef", asmdef("VuonTra.Core", ["VuonTra.Game"], noEngineReferences=True))
            result = self.run_script(project.root)
            self.assertEqual(1, result.returncode)
            self.assertIn("may not reference VuonTra.Game", result.stdout)
        finally:
            shutil.rmtree(project.root)

    def test_the_repository_passes(self):
        result = subprocess.run([sys.executable, "-I", SCRIPT], capture_output=True, text=True)
        self.assertEqual(0, result.returncode, result.stdout)


if __name__ == "__main__":
    unittest.main()
