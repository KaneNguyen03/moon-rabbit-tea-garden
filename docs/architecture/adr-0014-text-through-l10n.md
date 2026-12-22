# ADR-0014: All player text goes through `L10n` over Unity Localization

## Status

Proposed, inferred from the code (30 Nov 2026). Listed as missing in [architecture.md §Required ADRs](architecture.md) row 6.

## Date

2026-11-30

## Context

`Assets/VuonTra/Game/Text/L10n.cs` is a static wrapper over Unity Localization's string table `Game` (`L10n.Table`), with a `Changed` event and an async load on WebGL (`LoadsAsync`). Screens call `L10n.T(key, args)`. The fonts bundled for Vietnamese are checked in CI by `tools/fonts/check-fonts.py` against every character of the string tables (#142).

## Decision

Player-facing text is a key in the `Game` string table read through `L10n`; code does not hold display strings. Language changes reach views through `L10n.Changed`.

## Consequences

- Translations and the font coverage check work from one table.
- A hard-coded display string in `Game/UI` is a review finding.
- WebGL screens must tolerate text that arrives a frame late.
