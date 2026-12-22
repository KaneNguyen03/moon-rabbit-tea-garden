# ADR-0013: Screens are built in code with uGUI

## Status

Proposed, inferred from the code (30 Nov 2026). Listed as missing in [architecture.md §Required ADRs](architecture.md) row 3.

## Date

2026-11-30

## Context

`Assets/VuonTra/Game/UI` holds 71 C# files and no screen prefab or UI Toolkit document: the 18 prefabs in the repo are 2.5D stations and rabbits, and no file uses `UIDocument` or `.uxml`. `GardenScreen` is a `partial class` over 12 files that creates its canvas, sheets and cards at runtime through `UiKit`; views such as `ShopView` and `FishingView` are plain classes built the same way.

## Decision

Screens are uGUI built from C# at runtime: `GardenScreen` creates the canvas and owns the views, each sheet or card is a view class, shared widgets and frames come from `UiKit` and `UiFrames`. No UI Toolkit and no screen prefabs.

## Consequences

- Layout is diffable and testable from EditMode screen tests without scenes.
- Designers cannot edit screens in the Editor; every visual change is a code change and needs a shot (`tools/shot.sh`).
- `GardenScreen.cs` has reached 9018 lines; new screens go in their own view class or partial (debt in [docs/architecture.md](../architecture.md)).
