# ADR-0015: House conventions are machine-checked against a baseline that only goes down

## Status

Proposed, inferred from the code and `CLAUDE.md` (30 Nov 2026); the ratchet has run since 24 Nov 2026.

## Date

2026-11-30

## Context

The owner's rules (no comments, no procedural animation math, no scene searches, no new `Update()`, no quick-fix workarounds) were being broken faster than review caught them. The code already held many violations (`tools/conventions.baseline`).

## Decision

`tools/conventions.py` counts each rule per file with a small C# lexer and fails when a count rises above `tools/conventions.baseline`. The baseline only goes down (`--lower`). A Claude hook, `.githooks/pre-commit`, `tools/verify.sh` and the `conventions` CI job all run it.

## Consequences

- Old debt is tolerated and visible; new debt fails at commit and in CI.
- Raising the baseline is an owner decision, not a fix.
- The lexer counts patterns, not intent: `Mathf.Sin` used for audio synthesis in `Game/Audio/Sfx.cs` counts as animation math.
