# Architecture decision records

ADR files live in [docs/architecture/](../architecture/), where the studio skills (`/architecture-decision`, `/architecture-review`, `/story-readiness`) read and number them; this folder holds the short template and this index so both stay in one series. Never put a numbered ADR in this folder: `tools/layers.py` fails CI when one appears here or when an ADR in `docs/architecture/` is missing from the table below. Start a new ADR from [0000-template.md](0000-template.md), or with `/architecture-decision`, which uses the longer studio template.

| ADR | Decision | Status |
|---|---|---|
| [0001](../architecture/adr-0001-core-thuan-csharp.md) | Game rules in the pure C# assembly `VuonTra.Core` | Accepted |
| [0002](../architecture/adr-0002-scriptableobject-data.md) | Content as ScriptableObjects; Core sees plain `*Def` | Accepted |
| [0003](../architecture/adr-0003-seam-storefront-ads-analytics.md) | Store, ads, analytics, cloud save behind Core interfaces with safe defaults | Accepted |
| [0004](../architecture/adr-0004-co-monetization.md) | One `Features.Monetization` flag, off by default | Accepted |
| [0005](../architecture/adr-0005-huong-2-5d.md) | 2.5D garden: 3D ground, 2D billboards | Accepted |
| [0006](../architecture/adr-0006-camera-va-renderer-vuon-2-5d.md) | 2.5D camera framing in Core, second renderer | Accepted |
| [0007](../architecture/adr-0007-billboard-dung-dung-vuon-2-5d.md) | Standing billboards for the 2.5D garden | Proposed |
| [0008](../architecture/adr-0008-hinh-2-5d-theo-tho-b.md) | 2.5D art after rabbit B: sprite frames, breed colours from data | Accepted |
| [0009](../architecture/adr-0009-dinh-dang-save.md) | Save format: versioned hand-written JSON, temp-file write | Proposed |
| [0010](../architecture/adr-0010-nguon-thoi-gian.md) | Time source: Core takes time as a parameter | Proposed |
| [0011](../architecture/adr-0011-assembly-layers-enforced.md) | Assembly layers checked in CI by `tools/layers.py` | Proposed |
| [0012](../architecture/adr-0012-one-gamerunner-shell.md) | One `GameRunner` MonoBehaviour shell; UI listens to its events | Proposed, inferred from the code |
| [0013](../architecture/adr-0013-code-built-ugui-screens.md) | Screens built in code with uGUI | Proposed, inferred from the code |
| [0014](../architecture/adr-0014-text-through-l10n.md) | All player text through `L10n` over Unity Localization | Proposed, inferred from the code |
| [0015](../architecture/adr-0015-conventions-ratchet.md) | Machine-checked conventions with a baseline that only goes down | Proposed, inferred from the code |
