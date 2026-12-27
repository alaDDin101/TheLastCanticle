# The Last Canticle — Art Pipeline Decision & Unity Import Guide

**Status:** PM decision spec for Farouk (PO + QA) approval. Nothing here changes
scope, names, or the backlog until Farouk approves it.
**Date:** 2026-12-25 · **Engine:** Unity 6000.7.1f1 (per project record)
**Scope:** First Breach art upgrade — how art is sourced, made, cleaned,
delivered, imported, sliced, and animated. This document generates no images.
**Companion docs:** `08-Free-Assets/Free-Asset-Shortlist.md` (20 verified free
assets), FB-D07 §3.3–3.5 (Cracked Pilgrim, enemy/NPC language, animation list).

---

## 1. The decision (one paragraph)

**Ship original, high-resolution, hand-painted/ink-illustrated 2D art as
frame-by-frame transparent PNG sprite sheets on a fixed grid, at one
project-wide Pixels Per Unit (PPU) of 128, cleaned and assembled in Krita
(free), with free asset packs used only as greybox/reference/underlay — never
as final identity art.** Skeletal animation is a *hybrid supplement* only,
via Unity's own free 2D Animation package, for the Keeper's chains/disc and
NPC idle sway. We do **not** buy Spine, do **not** adopt DragonBones, do
**not** switch to pixel art, and do **not** ship raw AI-generated frames
without cleanup, license check, and Farouk's play approval.

Why this, in PM terms:

1. **Identity.** Farouk's direction is original art with Hollow Knight /
   Silksong as quality bar only. A recognizable free-pack hero/boss, or a
   pixel-art look adopted because the free tools are pixel tools, would
   quietly re-decide the game's identity. The approved mood (drowned
   aqueduct arches, grey-green fog, hanging chains, wet stone, pale glyph,
   rust drawbridge) and the Cracked Pilgrim spec (FB-D07 §3.3) are
   illustrated, not pixel art.
2. **Cost.** Every tool in the chosen pipeline is free and maintained:
   Krita, Unity 2D Sprite + 2D Animation + PSD Importer packages,
   Pixelorama/LibreSprite held in reserve. No subscription is on the
   critical path.
3. **Buildability solo, part-time.** Frame sheets are the simplest thing
   Cursor/Farouk can import, slice, review in a PR diff, and replace one
   animation at a time. A skeletal rig for every character would front-load
   rigging/weight-painting skill Farouk has not asked to learn, and a bad
   rig fails everywhere at once; a bad sheet fails in one clip.
4. **Replaceability.** Greybox → placeholder-minimum sheets → final sheets
   all share the same grid, PPU, pivot, and clip names, so upgrading art
   never touches gameplay code, colliders, or room geometry.

### Decision table

| Question | Decision | Rejected alternative & why |
|---|---|---|
| Art style | High-res illustrated (ink + paint), soft edges | Pixel art — wrong identity for approved mood/Pilgrim; would also force Point filtering everywhere |
| Animation method | Frame-by-frame sheets (12 fps feel, held poses, per FB-D07 §3.5) | Full skeletal (Spine/DragonBones) — cost, learning curve, unmaintained runtime (see §3) |
| Skeletal use | Hybrid only: Unity 2D Animation for Keeper chains/disc, NPC sway, cloth-tip sway via code | Rigging the Pilgrim/enemies — deformation of painted cloth/crack seam reads wrong; frames carry the silhouette |
| Free packs | Greybox, reference, texture underlay, props after recolor/redraw | Shipping pack characters/tiles as final — originality + style mismatch |
| AI generation | Concept, mood, pose reference; production frames only after cleanup + grid assembly + approval | Raw AI sheets as production frames — proportion drift, no true alpha, inconsistent baselines (FB-D07 §3.5 already rules this) |
| Editor | Krita (paint, cleanup, frame animation, export) | Aseprite (paid, pixel-first — buy only if pixel pivot is approved); Piskel (browser toy, inactive — sketching only) |
| Delivery format | Transparent PNG (RGBA), fixed grid, one animation per sheet | JPG/WebP in Unity, trimmed/atlased frames with per-frame offsets, PSD as runtime asset |

---

## 2. Platform comparison — free asset sources

License summaries below are from each source's own pages as reported in
research on 2026-12-25. **Terms change; re-read the exact asset page on
download day and archive a copy (see §4).** This is not legal advice.

| Source | What it's good for here | License model | Commercial? | Credit? | PM verdict |
|---|---|---|---|---|---|
| **Kenney** (kenney.nl / itch.io) | Greybox tiles, UI, props, placeholder enemies; consistent style | All game assets on asset pages are CC0; logo reserved, do not use it | Yes | Not required (give it anyway) | **Approved for greybox/underlay.** Bright/cute default look must be darkened/desaturated or it fights the mood |
| **itch.io game assets** | Largest pool: side-view platformer packs, Gothicvania-style sets, enemies, bosses | **No store-wide license** — each creator sets terms per pack; two packs by one artist can differ. CC0/CC-BY filters exist but read a creator-filled field, so a filtered pack can still add conditions in its description | Per pack | Per pack | **Approved case-by-case** under §4 rules. Best source for side-view reference; highest license-check burden |
| **OpenGameArt** | Specific sprites, LPC art, textures, audio | Per asset: CC0, CC-BY, CC-BY-SA, OGA-BY, or GPL. Site rejects NC/ND licenses, so everything *can* be commercial if its terms are followed; multi-license assets = follow one | Yes, per terms | CC0 no; CC-BY/OGA-BY/CC-BY-SA yes; assume GPL yes | **Approved case-by-case.** Avoid CC-BY-SA/GPL art for anything we will heavily modify (share-alike/copyleft on derivatives); prefer CC0 → OGA-BY → CC-BY in that order |
| **GameArt2D freebies** | HD side-scroller characters/tilesets/GUI — closest format to our sheets | Freebies section is CC0; paid assets are a *different* license — do not copy CC0 onto paid SKUs | Yes (freebies) | Not required | **Approved for reference/greybox.** Cartoon style ≠ final look |
| **CraftPix freebies** | Polished sprites, tilesets, backgrounds, GUI kits | Custom freebie license (not CC): unlimited personal/commercial projects, modify OK, no attribution; **no reselling/redistributing source files, no app that lets players export the art, no AI training use** | Yes | Not required | **Approved with caution.** Redistribution ban conflicts with a public GitHub repo — see §4 rule 6 before committing any CraftPix file |
| Unity Asset Store free / GitHub sample art | Engine-native examples | Per asset; store EULA | Per asset | Per asset | Not researched in this pass; treat like itch.io (per-asset check) if ever used |

Sources: Kenney license — https://kenney.nl/support?utm_source=creativedevjobs.com&utm_medium=referral&utm_campaign=3d-models-for-threejs ·
itch.io license behaviour — https://oryn.dev/blog/itch-io-assets ·
OpenGameArt licenses — https://opengameart.org/node/92139 and
https://spritesheetgen.com/guides/free-sprite-sheet-resources/ ·
CraftPix/GameArt2D — https://spritesheetgen.com/guides/free-sprite-sheet-resources/

### What free packs are *for* in this project (binding)

1. **Greybox-life now:** silhouettes, fog/light layers, chain/stone props,
   background souls — the anti-empty-room standard (FB-D03/FB-D07 §3.7).
2. **Reference:** proportions, animation timing, tileset structure, palette
   tests. Reference use needs no license, but never trace a recognizable
   character into final art.
3. **Underlay/texture:** stone/floor texture darkened under original paint.
4. **Never final identity:** Pilgrim, enemies, Verse Guardian, Keeper, NPCs,
   seal-shrine, HUD identity. Those are original or they don't ship.

---

## 3. Tool comparison — editors & animation

| Tool | Cost / license | Type | Verdict |
|---|---|---|---|
| **Krita** | Free, GPL-3.0, maintained | Painting + frame-by-frame animation timeline, onion skin | **Primary editor.** Matches illustrated style; cleanup, repaint, grid assembly, PNG export. Heavier UI is the only cost |
| **Pixelorama** | Free, MIT, actively developed; desktop + browser | Pixel art, tilemaps, sprite-sheet export | **Reserve.** First choice *only if* Farouk approves a pixel-art pivot |
| **LibreSprite** | Free, GPL-2.0; fork of last GPL Aseprite | Pixel art, Aseprite-style workflow | Reserve (same condition). Fewer newer features than Aseprite |
| **Aseprite** | Paid (~$20 Steam, verify at purchase) | Pixel art reference standard | Do not buy now. Revisit only on pixel pivot — it is the best pixel tool, and irrelevant to illustrated art |
| **Piskel** | Free, browser | Pixel sprites/GIFs | Sketching only; appears inactive; no production use |
| **GIMP** | Free, GPL-3.0 | Image editing; animation via layers-as-frames | Utility only: batch alpha cleanup, color ops. Clumsy for animation |
| **Unity 2D Animation + PSD Importer** (`com.unity.2d.animation`, `com.unity.2d.psdimporter`) | Free Unity packages | In-engine bones, skinning, IK, Sprite Library; layered PSB import (Mosaic + Character Rig) | **Approved hybrid supplement** (Keeper, NPC sway). Rig lives inside Unity — fine, we ship only in Unity. Note: PSD Importer officially supports `.psb`; Krita PSD export must be tested on one NPC before committing |
| **Spine** | Paid: Essential ~$69, Professional ~$369–379 one-time (mesh/IK are Professional); trial cannot save/export; runtime use requires editor license | Skeletal, industry standard, official Unity runtime | **Rejected for Phase One.** Cost + learning curve for a benefit frames already cover. Revisit post-Phase-One only if a future region needs many deforming characters |
| **DragonBones** | Free; runtimes MIT/community-maintained | Skeletal | **Rejected.** Editor long unmaintained; Unity runtime is community forks. Building a 4–7 year project on an unmaintained editor is the risk, not the price |
| Rigby2D / SpriteRig / other new free riggers | Free tiers reported | Skeletal | Watchlist only. Too new/unverified to put on the critical path; do not adopt without a separate research + test task |
| **AI sprite tools** (PixelLab, Scenario, Leonardo, etc.) | Free tiers with conflicting rights (see below) | Generation | **Concept/pose reference only** in this pipeline. PixelLab is pixel-only (wrong style unless pivot). For Scenario/Leonardo, secondary sources *disagree* on whether free-tier output is commercial and who owns it — that disagreement itself is the finding: **treat all free-tier AI output as not shippable until the vendor's current terms are read directly and archived** |

Sources: editors — https://freeinsteadof.com/blog/aseprite-alternatives ·
https://libresprite.dev/best-free-pixel-art-software/ ·
Spine/DragonBones — https://egmatic.com/blog/10-best-sprite-animation-software-tools-2026 ·
https://spriterig.com/guides/sprite-rigging-tools ·
Unity 2D Animation/PSD Importer — https://docs.unity3d.com/Packages/com.unity.2d.animation@16.0//manual/PreparingArtwork.html ·
AI tool rights — https://www.assetforgeindex.com/best/pixel-art-sprites ·
https://www.spritegenai.com/blog/ai-game-assets-compared/

### AI generation rules (binding)

1. Generated images are **reference** by default (mood, pose, silhouette,
   palette). A generated frame becomes production only after: cleanup/
   repaint in Krita, true alpha, grid/baseline normalization (§5), and
   Farouk's approval of the assembled sheet in motion.
2. Never prompt for, or ship, art imitating a living artist or a named
   game's characters. Hollow Knight/Silksong are quality bar, not style
   prompt.
3. Keep a generation log per shipped asset: tool, date, plan/tier, prompt,
   terms snapshot. If the tool's terms don't clearly grant commercial use
   on the tier used, the asset does not ship — repaint it as original art
   or replace it.
4. Check store AI-disclosure requirements (itch.io requires a generative-AI
   disclosure answer from asset creators since Nov 2024; Steam has its own
   disclosure) at release time, and disclose honestly.
5. Do not feed CraftPix (or any license-restricted pack) art into AI tools
   as training/style input — CraftPix's license explicitly forbids it, and
   it poisons provenance for everything downstream.

---

## 4. License rules (the gate every external asset passes)

**Traffic light:**

- 🟢 **Use freely:** CC0 / public domain (Kenney, GameArt2D freebies,
  verified CC0 itch.io/OGA packs). Still log it.
- 🟡 **Use with paperwork:** CC-BY, OGA-BY (credit exactly as specified);
  CraftPix freebies (no redistribution — see rule 6); custom itch.io
  licenses that explicitly allow commercial use + modification.
- 🔴 **Do not use:** anything NC (non-commercial), ND (no derivatives —
  we always modify), "free for personal use", no license stated, ripped
  sprites, fan art of commercial games, free-tier AI output with unclear
  rights, CC-BY-SA/GPL art we intend to heavily modify into identity art.

**Procedure — before an asset enters the repo, every time:**

1. Open the asset's own page (not a list/forum linking to it). Read the
   license there *and* any license file inside the download; if they
   disagree, the stricter one wins until clarified.
2. Confirm four things in writing: commercial use, modification,
   redistribution-in-repo (rule 6), credit wording.
3. Save evidence: screenshot or saved copy of the license text + URL +
   download date, in `Art/Licenses/<source>-<pack>/` (outside `Assets/` is
   fine; it must survive in the repo history).
4. Add a row to `CREDITS.txt` (repo root, shipped with the game) **and** to
   the asset ledger (§4.1) in the same commit as the asset. No ledger row,
   no merge.
5. Credit format: `"Asset name" by Author (URL), License, modified: yes/no`.
   For CC-BY, include title, author, source link, license link, and note
   changes — copy any author-specified wording exactly.
6. **Public-repo rule:** `alaDDin101/TheLastCanticle` is public. Committing
   a raw pack file redistributes it. CC0/CC-BY allow that; CraftPix and
   most custom itch.io licenses forbid redistributing source files. For
   🟡 custom-license art: either (a) don't commit the raw file — commit only
   our modified, in-game derivative if the license permits, with the ledger
   noting where the original lives locally, or (b) make the repo private,
   or (c) don't use it. Default is (c) unless Farouk decides otherwise.
   This rule also applies to AI-tool output whose terms restrict
   redistribution.
7. If a pack's free tier is a sample of a paid pack, confirm the exact
   states/tiles we need are in the free download *before* designing around
   them.
8. When in doubt, ask the creator (itch.io comments often already contain
   the answer) or drop the asset. One dropped pack costs an afternoon;
   one license dispute can cost the release.

### 4.1 Asset ledger

One CSV, `Art/ASSET-LEDGER.csv`, one row per external or AI-generated asset:

```csv
file,source,author,url,license,credit_required,commercial_ok,modified,download_date,license_evidence_path,used_in,notes
```

Original art made for the project gets a row too (`source=original`,
`license=project`), so the ledger is a complete provenance record, not
just a list of exceptions.

---

## 5. Delivery spec — every sprite sheet (binding)

### 5.1 Global constants

| Constant | Value | Why |
|---|---|---|
| Pixels Per Unit (PPU) | **128, project-wide, no exceptions** | 1 Unity unit = 128 px; a 128 px tile = exactly 1 unit, matching room geometry math |
| Format | PNG, RGBA (32-bit), transparent background | Lossless + true alpha; JPG/WebP never enter `Assets/` |
| Grid | Fixed cell size per character (§6), frames left→right, rows top→bottom, **no padding, no offset, no trimming** | Cursor slices by Grid By Cell Size with zero guesswork; trimming causes pivot drift between frames |
| Baseline | Feet/contact line at a fixed Y inside every cell (§6); character never floats or sinks between frames unless the animation is airborne | Prevents the classic "swimming" character |
| Facing | Character faces **right** in every sheet | Flip in engine (`SpriteRenderer.flipX`); never ship mirrored duplicates |
| Padding inside cell | ≥16 px transparent margin on all sides of the widest pose (attack arcs may use the full cell width but must not touch the cell edge) | Prevents edge bleeding/clipping when filtered or atlased |
| Color | sRGB, no embedded color-profile surprises; export from Krita as sRGB PNG | Matches Unity default color space |
| Alpha quality | Clean cutout: no white/black halo, no semi-transparent fringe >1 px, no background remnants in corners | Halos are the #1 tell of raw AI/keyed art |
| Sheet size cap | ≤4096×4096 per PNG; split long animations across sheets (`_A`, `_B`) rather than exceeding it | Unity Max Size + atlas packing stay sane |
| Frame rate | Authored for **12 fps** playback (held poses); clips may hold a frame 2× for emphasis instead of adding frames | FB-D07 §3.5; matches hand-drawn feel, halves frame count vs 24 fps |

### 5.2 What "high-resolution" means here

The Pilgrim's body is ~256 px tall in a 512 px cell (§6). At PPU 128 that
is a 2.0-unit-tall character; on a 1080p screen with a typical Metroidvania
camera (10–12 units visible height) he occupies roughly 180–216 screen px —
so source art is at or above 1:1 at gameplay zoom, and stays clean if the
camera pushes in for memory/NPC beats. **Do not upscale a small source to
meet the cell size** — a blurry 512 is worse than an honest smaller sheet
flagged for repaint. If a generation tool cannot produce a clean frame at
cell size, generate fewer frames per sheet (e.g. 2×2 instead of 4×2) and
assemble in Krita; never shrink the character inside the cell to fit more
frames.

### 5.3 Naming (exact)

```
Assets/Art/Characters/<Name>/<Name>_<Animation>.png
Assets/Art/Enemies/<Name>/<Name>_<Animation>.png
Assets/Art/Boss/<Name>/<Name>_<Animation>.png
Assets/Art/NPC/<Name>/<Name>_<Animation>.png
Assets/Art/Environment/<Area>/<Area>_<Piece>.png
Assets/Art/VFX/<Effect>.png
Assets/Art/UI/<Element>.png
```

- `<Name>` PascalCase, no spaces: `Pilgrim`, `Repeated`, `SealBearer`,
  `VerseGuardian`, `CalcifiedWing`, `Keeper`, `Aurelian`, `Mira`, `Widow`.
- `<Animation>` PascalCase from the controlled list in §6: `Idle`, `Run`,
  `JumpRise`, `JumpApex`, `Fall`, `Land`, `AttackGround`, `AttackAir`,
  `Hurt`, `Death`, `WakeUp`, `Rest`, `LitanyWalk`, `BeatificStep`,
  `MemoryAccept`, `MemoryReject`, `Patrol`, `Telegraph`, `Lunge`,
  `Advance`, `Slam`, `Stuck`, `Stun`, `Hover`, `Dive`, `Sweep`,
  `Transition`, `SealBreak`, `Victory`, `Talk`.
- Sliced sub-sprites: Unity appends `_0, _1, …`; rename in Sprite Editor to
  `<Name>_<Animation>_00`, `_01`, … (two digits, zero-based) so clips sort
  and diffs read clearly.
- Animation clips: `Assets/Art/.../Animations/<Name>_<Animation>.anim`;
  controllers: `<Name>.controller` beside the character's sheets.
- Source files (`.kra`, layered PSD/PSB, generation log) live **outside**
  `Assets/` in repo `Art/Sources/<Name>/` — Unity never imports sources.

---

## 6. Frame specs per character

Cell = one frame's rectangle. Body = approximate painted height inside the
cell (width varies by pose). Baseline = distance from cell bottom to the
feet/contact line. Frame counts: **Min** = placeholder-minimum from FB-D07
§3.5 (ship-able for playtest), **Target** = art-upgrade production count
for this pipeline. Final Phase-5 counts remain FB-D07's column; do not
animate beyond Target without Farouk's approval.

### 6.1 Player — Cracked Pilgrim

Cell **512×512**, body ~256 px tall (≈2.0 units), baseline **64 px** from
cell bottom (feet at y=64; jump/attack poses may rise above it, idle/run
feet stay on it). Pivot: Bottom Center (see §7) — with baseline offset
handled by positioning the Visual child (§7.4), not by moving the pivot
per frame.

| Animation | Min | Target | Loop | Notes |
|---|---|---|---|---|
| WakeUp | 4 | 6 | No | Once, game start |
| Idle | 2 | 6 | Yes | Breath, mantle sway, Scourge pooled |
| IdleLook | 1 | 2 | No | Head tilt to NPC/memory |
| Run | 4 | 8 | Yes | Forward lean, hem + whip lag |
| Turn | 1 | 2 | No | Skid; mantle whips around |
| JumpRise / JumpApex / Fall | 1+1+1 | 2+2+2 | Apex/Fall loop | Robe billows on fall |
| Land | 1 | 3 | No | Crouch absorb (dust = VFX) |
| AttackGround | 3 | 6 | No | Wind-up → crack → recover; whip arc inside cell |
| AttackAir | 3 | 6 | No | Same skeleton, legs trail |
| Hurt | 2 | 3 | No | Recoil + seam flare; blink via material, not frames |
| Death | 4 | 6 | No | Kneel, ash dissolve (particles assist) |
| Rest | 2 | 4 | Hold loop | Kneel at seal-shrine |
| LitanyWalk | 4 | 8 | Yes | Slow-walk chant; must read while moving |
| BeatificStep | 2 | 4 | No | Mid-air stamp; slab is separate VFX/prop sheet |
| MemoryAccept / MemoryReject | 2+2 | 4+4 | No | Clutch light / push away |

Sheet layout example: `Pilgrim_Run.png` = 8 frames × 512 = **4096×512**
(single row). `Pilgrim_Idle.png` = 6 × 512 = **3072×512**. Any sheet wider
than 4096 wraps to a second row (e.g. 8 frames as 4×2 = 2048×1024) —
Cursor must be told columns×rows in the task; default is single row.

### 6.2 Enemies

| Character | Cell | Body | Baseline | Animations (Min → Target) |
|---|---|---|---|---|
| Repeated | 512×384 | ~160 px tall, wide/low | 48 px | Patrol 2→4 loop, Telegraph 1→2, Lunge 1→3, Recovery (in Lunge sheet), Hurt 1→2, Death 2→4 |
| Seal-Bearer | 512×512 | ~288 px, top-heavy, tablet shield | 64 px | Advance 2→4 loop, Telegraph 1→2, Slam 2→4, Stuck 1→2, Stun 1→2, Hurt 1→2, Death 2→4 |
| Verse Guardian | 512×640 | ~352 px, taller tablet, more seal-rings | 64 px | **Reuses Seal-Bearer set** at larger cell + combo timing in Animator; only Telegraph/Slam get unique Target frames if Farouk approves — do not redraw the whole set |
| Calcified Wing | 384×512 | ~256 px vertical teardrop | n/a (airborne; pivot Center, §7) | Hover 2→4 loop, Telegraph 1→2 (wing fold), Dive 1→2, Recovery 1→2, Hurt 1→2, Death 2→4 |

Enemy language (FB-D07 §3.4): black crust, white crack seams, **no red, no
faces**. Hurt = seam flare (material/frame), death = ash crumble + gold
mote (particles assist; frames carry silhouette collapse only).

### 6.3 Boss — Keeper of the Last Seal

Cell **1024×1024**, body/disc ~640 px (≈5.0 units), baseline 96 px.
Chains are **not** frame-animated: chain arms are separate prop sprites
driven by code/Unity 2D Animation bones anchored to arena walls (FB-D07
§3.5). Frame sheets cover torso/disc only.

| Animation | Min | Target | Loop |
|---|---|---|---|
| Idle (sway) | 2 | 4 | Yes |
| Sweep | 2 | 4 | No |
| Slam | 3 | 5 | No |
| Stuck | 1 | 2 | No |
| Transition (disc cracks) | 3 | 6 | No |
| SealBreak | 2 | 4 | No (×3 core seals reuse with tint/position) |
| Victory (slack, opened disc) | 3 | 5 | Hold |

### 6.4 NPCs — Aurelian, Mira, Widow

Cell **512×512**, body ~256 px (same scale as Pilgrim — they are human,
warm-lit, seamless; FB-D07 §3.4). Baseline 64 px.

| Animation | Min | Target | Loop |
|---|---|---|---|
| Idle | 2 | 4 | Yes (breath; ledger/bead/shrine gesture) |
| Talk | 2 | 4 | Yes while dialogue open |

Optional hybrid: idle sway via Unity 2D Animation bones on a layered
`.psb` instead of frames — only after the Krita→PSB→PSD Importer test in
§3 passes on one NPC. Frames are the default and the fallback.

### 6.5 Environment, props, VFX, UI

| Category | Spec |
|---|---|
| Tiles / platform pieces | 128×128 per tile (=1 unit) or multiples (256×128, 256×256); seamless edges where tiled; pivot Center; name `<Area>_<Piece>` |
| Large set pieces (seal door, shrine, drawbridge, aqueduct arch) | Single sprites, size in multiples of 64 px, ≤2048 px per side; pivot Bottom Center if it stands on ground, else Center — state pivot in the task |
| Background layers (silhouettes, fog, crack-light) | 2048×1024 max per layer piece, soft alpha allowed; pivot Center; **no gameplay-plane detail** (FB-D07 readability law) |
| Props (chains, urns, glyph slab, seal disc) | 256×256 default cell; glyph slab 256×128; pivot Center (slab: Top Center so it hangs from spawn point — confirm in task) |
| VFX (ash burst, stone chips, scratch-line, script motes, shrine flame) | 256×256 cells, 4–8 frames, pivot Center, additive-friendly pale colors on transparency; particles preferred over frames where FB-D07 says shader/particle/code |
| UI/HUD | Icons 128×128, frames/bars as 9-slice sprites (state border px in task; default border 16); pivot Center; candle-flame health + glyph Recollection line per FB-D07 §3.5 |

---

## 7. Unity import & slicing — exact steps for Cursor

Cursor: follow literally. Do not improvise values. If a sheet violates §5
(wrong size, halo, baseline drift), **stop and report** — do not fix art by
scaling, trimming, or re-pivoting per frame.

### 7.1 Import settings (every character/enemy/boss/NPC sheet)

Select the PNG in Project window → Inspector:

| Field | Value |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Sprite Mode | Multiple |
| Pixels Per Unit | **128** |
| Mesh Type | Full Rect |
| Extrude Edges | 1 |
| Pivot (importer default) | Bottom (per-sprite pivot set in Sprite Editor, §7.2) |
| Generate Physics Shape | Off (colliders are hand-authored, never from art) |
| Alpha Source | Input Texture Alpha |
| Alpha Is Transparency | **On** |
| Read/Write | Off |
| Generate Mip Maps | **On** (illustrated art minifies; prevents shimmer) |
| Preserve Alpha Test / Mip Maps Preserve Coverage | Off (no alpha-test cutout shader in use) |
| Wrap Mode | Clamp |
| Filter Mode | **Bilinear** (illustrated art; Point is for pixel art — we are not pixel art) |
| Aniso Level | 1 |
| Max Size | 4096 (or sheet's largest side if smaller, never below it) |
| Resize Algorithm | Mitchell (default) |
| Format / Compression | **None** for Pilgrim, Verse Guardian, Keeper, NPCs; **High Quality** allowed for Repeated/Seal-Bearer/Calcified Wing/environment if build size demands it — never Normal/Low (block artifacts on crack seams and alpha edges) |
| Platform overrides | None initially; add per-platform only with Farouk's approval and record it here |

Environment/background/UI: same table except Sprite Mode = Single for
non-sheet pieces, Pivot = Center (or as stated in §6.5), Compression =
High Quality allowed, Generate Mip Maps On (backgrounds) / Off (UI icons
shown at fixed size).

> Why not the pixel-art recipe (Point + Compression None + PPU = tile
> size)? That recipe is correct *for pixel art*. Our art is illustrated
> with soft edges; Point filtering would make it crawl and alias. The
> shared principles still hold: one PPU everywhere, Full Rect so pivots
> don't drift, Clamp wrap, Max Size ≥ sheet size so Unity never downscales
> on import.

### 7.2 Slicing (Sprite Editor)

1. Select sheet → **Open Sprite Editor** (requires 2D Sprite package;
   install via Package Manager if the button is missing).
2. **Slice** menu → Type: **Grid By Cell Size**.
3. Pixel Size: the §6 cell for that character (e.g. Pilgrim 512×512).
4. Offset: 0, 0. Padding: 0, 0. (Sheets are delivered with no gaps — §5.1.
   Non-zero padding means the sheet is wrong; report it.)
5. Pivot: **Bottom** for ground characters (Pilgrim, Repeated, Seal-Bearer,
   Verse Guardian, Keeper, NPCs); **Center** for Calcified Wing, VFX,
   props, UI.
6. Click **Slice**. Verify: frame count = sheet width ÷ cell width
   (× rows), every red outline contains exactly one pose, no pose touches
   a cell edge.
7. Rename sub-sprites `<Name>_<Animation>_00…` in order (§5.3).
8. **Apply** (top-right). Commit the `.png` + `.png.meta` together — the
   `.meta` *is* the slicing; a PNG without its meta is unreviewable.

### 7.3 Animation clips

1. Create clip in `Animations/` named `<Name>_<Animation>.anim`.
2. Drag sliced frames in order onto the clip (or key `SpriteRenderer.Sprite`
   at 1/12 s intervals). Clip **Sample Rate: 12**. Held emphasis = duplicate
   key, not a rate change.
3. Loop Time: On for Idle/Run/Patrol/Advance/Hover/Talk/LitanyWalk/Fall;
   Off for attacks, Hurt, Death, transitions, WakeUp, Land, Turn.
4. Animation Events only where gameplay already expects them (e.g. attack
   active frames, footstep, slab spawn) — event names must match existing
   code; **do not invent event names or Animator parameters**. If a clip
   needs a new parameter/event, stop and report to PM/Farouk first.
5. Animator Controller: one per character (`<Name>.controller`), states
   named exactly as the `<Animation>` list (§5.3). Transitions driven by
   existing gameplay code; art tasks never edit movement/combat code.

### 7.4 Prefab / scene wiring

1. Structure: `CharacterRoot` (existing gameplay components + collider,
   untouched) → child `Visual` (SpriteRenderer + Animator). Art replaces
   only `Visual`'s sprite/clips.
2. **Never resize the collider to fit art.** Measure the existing collider
   height `H`; set `Visual.localScale` uniformly so painted body height
   (§6: body px ÷ 128 units) ≈ `H × 1.10–1.20` (hood/mantle overhang the
   capsule slightly). Record the scale in the PR. Non-uniform scale is
   forbidden.
3. Baseline alignment: with Bottom pivot, the sprite origin is the cell
   bottom; offset `Visual.localPosition.y` by `-(baseline px ÷ 128) × scale`
   (Pilgrim: -(64÷128) = -0.5 × scale) so feet sit on the collider bottom.
   Verify in Scene view against flat ground: feet contact, no float/sink,
   in Idle *and* Run *and* Land.
4. Facing: flip with `SpriteRenderer.flipX` (preferred; keeps transform
   scale positive for children/VFX) — if existing code flips via
   `localScale.x`, keep that mechanism; do not mix both.
5. Sorting: use existing Sorting Layers/order from greybox (background <
   environment < characters < VFX < UI). New layer = PM decision, not an
   art-task improvisation.
6. Material: default Sprite material unless a task specifies otherwise
   (seam flare / hurt blink / Litany light are shader/particle work,
   separate tasks).

### 7.5 Sprite Atlas (later, not per-task)

When Farouk approves a performance pass: one Sprite Atlas per area/
character group, Padding 8, Allow Rotation Off, Tight Packing Off (grid
sheets), Include in Build On. Do not atlas before then — atlases hide
per-sheet diffs in review.

### 7.6 Acceptance check (Cursor self-check + reviewer + Farouk play)

- [ ] PNG is RGBA, dimensions exactly divisible by cell size, ≤4096/side
- [ ] Alpha: corners fully transparent, no halo at 200% zoom on dark *and*
      light background, no fringe >1 px
- [ ] Baseline: feet on baseline px in every grounded frame (overlay grid)
- [ ] Silhouette: character identifiable greyscale at 64 px tall; Pilgrim
      passes FB-D07 32 px test (red triangle + pale head + black crack +
      whip curve)
- [ ] Import: PPU 128, Bilinear, Full Rect, Clamp, compression per §7.1,
      `.meta` committed with the PNG
- [ ] Slice: correct frame count/names, Bottom/Center pivot per §7.2
- [ ] Clip: 12 fps, loop flag correct, plays in Animator preview without
      swimming, popping, or scale change between frames
- [ ] In scene: feet contact ground, flip works both directions, collider
      unchanged (git diff shows no gameplay-code/collider edits)
- [ ] Ledger: `ASSET-LEDGER.csv` + `CREDITS.txt` rows added if any external
      or AI-generated source was used; license evidence archived
- [ ] Farouk plays it. Reviewer approval ≠ success; his play verdict closes
      the task (standing rule)

---

## 8. Production workflow (who does what)

1. **PM (Marid):** writes the art task — character, animations, Min/Target
   counts, cell/baseline from §6, reference images, license constraints.
   No task starts with unresolved decisions (standing Linear rule).
2. **Generation/reference (parent/Farouk-approved tools):** mood, pose, and
   silhouette reference only, per §3 AI rules. Log tool/plan/prompt.
3. **Cleanup & assembly (Krita):** repaint to identity spec (FB-D07 §3.3–
   3.4), true alpha, grid assembly, baseline normalization, export PNG per
   §5. This step is where quality is made; skipping it is how raw AI
   sheets fail QA.
4. **Import & animation (Cursor, from §7 verbatim):** import, slice, clips,
   prefab Visual swap. No gameplay code, no collider edits.
5. **Review (Muse reviewer + Gemini):** §7.6 checklist against the sheet
   and the diff, including license/ledger rows.
6. **Farouk (PO + QA):** plays it; verdict closes or iterates. Feel,
   readability, and proportions are his call, not the reviewers'.

**Order of work (recommended):** Pilgrim Idle/Run/Jump/Fall/AttackGround
first (proves grid, PPU, baseline, flip, clip naming on the character seen
every second) → Repeated + Seal-Bearer (proves enemy language) → shrine/
slab/tiles (proves environment) → NPCs → Calcified Wing → Verse Guardian
(reuse) → Keeper last (largest, hybrid chains). Each step is one
session-sized task; do not batch all characters into one PR.

---

## 9. Risks & open decisions for Farouk

1. **Repo visibility vs custom licenses (§4 rule 6).** Public repo +
   CraftPix/custom itch.io art = redistribution problem. PM recommendation:
   CC0/CC-BY only in-repo; custom-license art stays out unless Farouk
   chooses private repo or local-only originals. **Needs Farouk's pick.**
2. **AI terms verification.** Before any AI-assisted frame ships, read the
   specific tool's current terms directly (secondary sources conflict).
   PM recommendation: reference-only until that check is done and archived.
3. **Krita → PSB test** for the NPC/Keeper hybrid (§3, §6.4). One small
   test task; frames remain default if it fails.
4. **Compression/build size.** Compression None on hero sheets is
   deliberate; revisit with real build-size numbers, not guesses.
5. **Aseprite/Spine purchases:** not needed under this pipeline. Any future
   purchase is Farouk's decision with eyes open on price/terms at that time.

---

## 10. Sources

- Kenney CC0 license: https://kenney.nl/support?utm_source=creativedevjobs.com&utm_medium=referral&utm_campaign=3d-models-for-threejs
- itch.io per-pack licensing: https://oryn.dev/blog/itch-io-assets
- OpenGameArt licenses: https://opengameart.org/node/92139 ·
  https://spritesheetgen.com/guides/free-sprite-sheet-resources/
- CraftPix / GameArt2D freebies: https://spritesheetgen.com/guides/free-sprite-sheet-resources/
- Free editors (Krita/Pixelorama/LibreSprite/Piskel): https://freeinsteadof.com/blog/aseprite-alternatives ·
  https://libresprite.dev/best-free-pixel-art-software/
- Spine vs DragonBones pricing/maintenance: https://egmatic.com/blog/10-best-sprite-animation-software-tools-2026 ·
  https://spriterig.com/guides/sprite-rigging-tools
- Unity 2D Animation + PSD Importer: https://docs.unity3d.com/Packages/com.unity.2d.animation@16.0//manual/PreparingArtwork.html
- Unity sprite import/slicing practice: https://spriteforge.live/blog/unity-2d-sprite-sheet-animation ·
  https://spriteai.io/blog/import-sprite-sheet-unity
- AI sprite tool rights (conflicting free-tier terms): https://www.assetforgeindex.com/best/pixel-art-sprites ·
  https://www.spritegenai.com/blog/ai-game-assets-compared/

*License and pricing facts were checked via the sources above on
2026-12-25 and must be re-verified on the vendor/asset page before
download, purchase, or shipping. This document is a production spec, not
legal advice.*
