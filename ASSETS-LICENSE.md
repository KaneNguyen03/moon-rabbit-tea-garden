# Art, audio and third-party material

[LICENSE](LICENSE) grants MIT for the source code of this repository only: C# scripts, shaders, tools, tests, build scripts, configuration and the text of the documents. It does not cover the game's art or audio files, and it does not relicense third-party material. This file lists both.

## Game art and audio: all rights reserved

Copyright (c) 2026 Kane Nguyen. All rights reserved. No licence is granted to copy, modify or redistribute these files outside this repository, except as allowed by law:

| What | Where |
|---|---|
| Sprites, textures, illustrations, station and prop art, rabbit frames | `Assets/VuonTra/Art/Final`, `Assets/VuonTra/Art/Garden25D`, `Assets/VuonTra/Art/Generated`, `Assets/VuonTra/Art/Ground`, `Assets/VuonTra/Art/Rabbit25D` |
| Placeholder images drawn by the project's `PlaceholderArt.cs` | `Assets/VuonTra/Art/Placeholder` |
| Screenshots, art sheets, concept and QA images | image files under `docs/anh` |
| Music recordings of the game's tunes (made by `TuneRecorder.cs`) | `docs/am-thanh/*.wav` |

The exceptions are the six `sfx_*.ogg` files in `Assets/VuonTra/Art/Final`, which are third-party (below). Code that draws or synthesises art and sound at run time, such as `PlaceholderArt.cs` and `Sfx.cs`, is source code under MIT; the reservation covers the image and audio files themselves.

Most of the art was generated with AI tools and then edited by hand and checked: SpriteCook (for example the rabbit frames), Antigravity with Gemini image generation (for example the 2.5D stations and props), and a local pipeline of SDXL with a watercolour LoRA and IP-Adapter, Qwen-Image-Edit and Wan 2.2 for clips. The local models and their licences are listed in [docs/anh/asset-spec/quy-trinh.md](docs/anh/asset-spec/quy-trinh.md) §6 and [design/assets/asset-manifest.md](design/assets/asset-manifest.md). Those licences claim no rights in the output, and whether such output can be protected depends on the law of each country; the reservation above applies to the extent it can.

## Third-party material: its own licence

These files are not relicensed. Each keeps the licence of its author.

| What | Where | Licence | Licence text |
|---|---|---|---|
| Nunito (Regular, Bold), static cuts | `Assets/VuonTra/Fonts/Nunito-*.ttf` | SIL Open Font License 1.1 | [`Nunito-OFL.txt`](Assets/VuonTra/Fonts/Nunito-OFL.txt) |
| Baloo 2 (Regular, Bold), static cuts | `Assets/VuonTra/Fonts/Baloo2-*.ttf` | SIL Open Font License 1.1 | [`Baloo2-OFL.txt`](Assets/VuonTra/Fonts/Baloo2-OFL.txt) |
| Noto Sans Symbols and Noto Sans Symbols 2, subsets | `Assets/VuonTra/Fonts/NotoSansSymbols*-Subset.ttf` | SIL Open Font License 1.1 | [`NotoSansSymbols-OFL.txt`](Assets/VuonTra/Fonts/NotoSansSymbols-OFL.txt) |
| DejaVu Sans | `Assets/Resources/Fonts/DejaVuSans.ttf` | DejaVu Fonts licence: Bitstream Vera licence, DejaVu changes in the public domain, Arev glyphs under their own permissive licence | Embedded in the font's `name` table (licence entry 13); also upstream at [dejavu-fonts/dejavu-fonts](https://github.com/dejavu-fonts/dejavu-fonts/blob/master/LICENSE) |
| DOTween by Daniele Giardini (Demigiant) | `Assets/Plugins/Demigiant/DOTween` | DOTween licence | [`readme.txt`](Assets/Plugins/Demigiant/DOTween/readme.txt) points to [dotween.demigiant.com/license.php](http://dotween.demigiant.com/license.php) |
| Six sound effects from Kenney's Music Jingles and RPG Audio packs | `Assets/VuonTra/Art/Final/sfx_*.ogg` | CC0 1.0 | Source, pack and licence per file in [docs/am-thanh/NGUON.md](docs/am-thanh/NGUON.md) |
| Claude Code Game Studios by Donchitos: the studio skills, agents, helper scripts, engine and genre notes and docs imported in commit `9663644` | `.claude/agents`, `.claude/docs`, `.claude/engines`, `.claude/genres`, `.claude/scripts`, and part of `.claude/skills` | MIT | [`.claude/docs/LICENSE-CCGS`](.claude/docs/LICENSE-CCGS), from [Donchitos/Claude-Code-Game-Studios](https://github.com/Donchitos/Claude-Code-Game-Studios) |
| SpriteCook agent skills | `.claude/skills/spritecook-*` (seven skills) | MIT | [`.claude/docs/LICENSE-SPRITECOOK-SKILLS`](.claude/docs/LICENSE-SPRITECOOK-SKILLS), from [SpriteCook/skills](https://github.com/SpriteCook/skills) |
| img2game2d skill | `.claude/skills/img2game2d` | Apache License 2.0 | [`.claude/skills/img2game2d/LICENSE`](.claude/skills/img2game2d/LICENSE) |

How the bundled fonts were cut and what changed from the originals: [docs/giay-phep-phong-chu.md](docs/giay-phep-phong-chu.md).

Unity packages and the Google packages in [Packages/manifest.json](Packages/manifest.json) (Unity IAP, Localization, URP, Input System, Play Games plugin and others) are fetched by the package manager, not stored in this repository, and are used under their own licences. The Unity engine is used under the Unity Terms of Service.
