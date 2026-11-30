# ADR-0012: One `GameRunner` MonoBehaviour is the Unity shell; UI listens to its events

## Status

Proposed, inferred from the code (30 Nov 2026). Nobody wrote this decision down; the code has followed it since the start.

## Date

2026-11-30

## Context

The game needs one place that loads the save, ticks the rules, saves, and talks to the platform. `Assets/VuonTra/Game/GameRunner.cs` and seven `GameRunner.*.cs` partial files (1785 lines together) do this. `GameRunner.cs` declares 11 public events (`StateChanged`, `Payout`, `AwayClaimed` and others). `tools/conventions.py` counts three `Update()` methods in Game: `GameRunner`, `GardenScreen` and `PressDip`.

## Decision

`GameRunner` is the single MonoBehaviour that owns the loaded `GameState`, calls `Simulation.Tick` each frame, saves, and raises C# events. UI and other views call its public methods and redraw on its events; they keep no game state of their own. New systems add a `GameRunner.<System>.cs` partial rather than a second runner.

## Consequences

- Rules stay testable in Core; screen tests drive `GameRunner` directly (`tools/test-areas.tsv` row `runner`).
- `GameRunner` grows with every system; the partial files keep each system's slice findable, not small.
- A new per-frame `Update()` fails `tools/conventions.py`; views animate with DOTween, Animator and Shuriken.
