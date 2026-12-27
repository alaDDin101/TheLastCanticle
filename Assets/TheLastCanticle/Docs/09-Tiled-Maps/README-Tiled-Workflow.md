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

## v3 vertical-ascent no-overlap fix (Farouk 2026-12-27)
Import overlap cause: v2 rooms had no world placement and horizontal
spawn-left/exit-right, so single-scene import stacked them at origin.
v3: every room entry bottom-centre -> exit TOP-centre (UP), guaranteed
staggered climbing route (rise <=3, gap <=4), explicit world placement in
each .tmx (world_x_units/world_y_units, bottom-left origin, 1 tile=1 unit)
plus world-layout-v3.json/csv. Bounding boxes verified ZERO overlap.
Spine R01->R04->R13->R16 stacks upward; west/east wings stack upward from
hub level; optionals in far columns. Unity: place each room root at
(world_x_units, world_y_units); NEVER all at (0,0). World map:
First-Breach-World-Layout-V3-NoOverlap.png. Generator/fix script:
~/workspace/tools/tiled/fix_first_breach_vertical_v3.py.
