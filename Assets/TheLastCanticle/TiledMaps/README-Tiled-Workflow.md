# Tiled workflow — The Last Canticle (Farouk decision 2026-12-26)

- **Tiled** designs platforming/layout/collision only: room geometry, platforms, hazards, doors, spawn/trigger object layers.
- **Art is hand-drawn** (Silksong/Hollow Knight quality bar, smooth, NO pixel art) and overlaid in Unity as sprites/layers. Tiled tiles are greybox placeholders, never final art.
- Unity import via **SuperTiled2Unity**; .tmx/.tsx map files live in this Drive folder and in the repo.
- Convention: one .tmx per room (R01.tmx … R24.tmx), tile size matches Unity grid/PPU decision in the task, collision on its own layer, object layer for spawns/doors/triggers named consistently.
- Each Linear build task names its rooms; design those rooms in Tiled first, export, then Cursor prompt imports/wires in Unity and overlays hand-drawn art.

## Room scale 2x (Farouk decision 2026-12-26)
All 24 rooms regenerated at **2x** the interiors-spec dimensions (e.g. R01 36x16 -> 72x32u, R04 hub 56x24 -> 112x48u, R10 shaft 34x42 -> 68x84u, R16 boss 28x16 -> 56x32u). Platform widths doubled with extra intermediate/upper tiers so jump reachability is preserved: vertical rises <=3 tiles, platform edge gaps <=4, floor hazard gaps capped at 6. Tune exact jump geometry in Unity playtest.


## v2 archetype maps (2026-12-26, Option 1)
Rooms 1.4x spec, unique archetype layout each, camera ortho 7.5 target. Generator: ~/workspace/tools/tiled/generate_first_breach_tmx_v2.py. Previews in previews/, contact sheet All24-contact-sheet.png.
