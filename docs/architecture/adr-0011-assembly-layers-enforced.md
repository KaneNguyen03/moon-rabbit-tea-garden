# ADR-0011: Assembly layers are written down and checked in CI by `tools/layers.py`

## Status

Proposed. Requested by the owner on 30 Nov 2026 with the CodeRabbit setup; awaiting the owner's Accepted.

## Date

2026-11-30

## Context

The only hard boundary in the project is the assembly graph: `VuonTra.Core` references nothing (ADR-0001), `VuonTra.Game` references Core, the editor assemblies reference both, and the EditMode tests reference all of them. Nothing checked it. CI (`.github/workflows/checks.yml`) compiles only Core and the pure tests, so a reference from Game to an editor assembly, or from Core to anything, would surface only in a Unity run or a player build.

## Decision

The layers and their allowed directions are the table in [docs/architecture.md](../architecture.md): core, runtime, editor, tests, vendor, mapped by folder. `tools/layers.py` parses every `.asmdef` and fails on a forbidden reference, a cycle, an assembly outside a layer folder, an `.asmref`, a GUID reference, a wrong `includePlatforms`, a Core without `noEngineReferences`, tests without `UNITY_INCLUDE_TESTS`, or `UnityEditor` in runtime code outside a branch only the editor compiles (`#if UNITY_EDITOR`, alone or with `&&`; `||` with a player symbol and `#else` branches do not count). Runtime assemblies may not exclude player platforms. It needs no Unity and runs in the `conventions` CI job.

## Consequences

- A new assembly or reference that crosses a layer fails CI until the doc, the table in `tools/layers.py` and an ADR change together.
- The check reads declarations, not compiled code: it does not see a type used through reflection, and it does not split `VuonTra.Game` into UI and shell. Those stay review work.
- Package assemblies are classed by name (`*.Editor`, `UnityEditor.*`, the test runners); a package that breaks that naming would need a rule added.
