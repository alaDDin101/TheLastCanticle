# First Breach — Room Interiors, All 24 Rooms

**The Last Canticle · First region · Interior design specification**
Status: **PROPOSAL for Farouk (Product Owner + QA) approval — 2026-12-25.**
No coding, no Linear changes from this document. Marid (project manager +
co-designer) finalized this; Gemini (designer) was consulted once for
interior critique/ideas (§2) and its material was accepted, corrected, or
rejected against settled canon. Gemini and Marid propose; Farouk decides.
Farouk's play verdict outranks every number and reviewer opinion here.

Canon inputs read for this document:
`First-Breach-Map.md`, `First-Breach-Plan.md`,
`First-Breach-Design-D02-D04.md`, `First-Breach-Design-D05-D07.md`,
`First-Breach/Story-Lore-Bible.md` (all in the goal `files/` tree).
Where those sources already settled a room's purpose, gate, enemy, NPC,
puzzle, or reward, this document **does not reopen it** — it designs the
interior that delivers it: dimensions, layout, platforms, props, light,
sound, secrets, and the measurable greybox-life pass each room must pass.

Companion: `First-Breach-Key-Rooms-Mockup-Briefs.md` (same folder) — image
mockup briefs for R04, R08, R11, R14, R16 (also summarised in §7).

---

## 1. Settled canon this design obeys (not reopened)

- Player wakes at the deepest, darkest point of Hell, inside the **First
  Breach** barrier wall that prevents escape from eternal torment. The
  region *is* the wall; you climb it and break through **upward**. First
  light in the game is the crack you make. Escaping begins ascent through
  the 9 circles.
- Player saves **his own soul only**; never absolves/frees other souls.
  NPCs talk, give quests/wishes/rewards, may give abilities. No shop, no
  currency in this region.
- Amnesia/ambiguity central: conflicting names, Memory 1 accept/reject
  with **no stat/gear/access effect**, mystery rules of the Lore Bible §3
  never confirmed by any room dressing, inscription, or prop.
- **24 rooms, 16 critical / 8 optional**, hub + two wings in any order,
  ~45 min first playthrough, 19-room cut floor (R24 → R20 → R19 → Widow
  NPC → merge R09+R10). Neither wing requires the other's reward; both
  converge at R13. Required puzzles never depend on optional items/quests.
- **Beatific Step** earned R11 (Verse Guardian): one glyph slab at a time,
  breaks on step-off/short timer, drop-stun on enemies. **First Verse**
  earned R08: key item; Verse + Step together open R13. **Litany** heal
  identity (Recollection, slow-walk chant); region works with placeholder
  heal until Litany is scheduled — interiors must not assume either.
- Enemies (D05 placements are the contract): The Repeated 3 HP lane-lunge,
  Seal-Bearer 6 HP tablet-shield slam/punish, Calcified Wing 2 HP dive,
  Verse Guardian 9 HP elite, Keeper of the Last Seal boss 12 + 3×3 HP.
  All damage 1 HP. Hazards (spikes/pit) = 1 HP + return to last safe
  ground, never instant death. No summons, no projectiles.
- No new mechanics: no wall-jump, crouch, edge-grab, crumbling tiles,
  pistons, moving platforms, pushable blocks, illusory walls, timed gates,
  or directional-attack dependency. Puzzle primitives only: melee-struck
  bells, slab-as-weight, door-loop. Every target hittable with horizontal
  ground/air swing.
- Player = **Cracked Pilgrim**: crimson mantle, Scourge whip, ash wrap with
  black crack seam, no white mask. Old Sighing Shore rooms discarded —
  nothing below reuses their geometry; chains/glyphs/bells are native
  First Breach motifs.
- Checkpoints (seal-shrines): **R04, R06, R10, R13, R15**. Shortcuts:
  R08→R04 drop, R12→R04 high ledge, R13→R04 chain-lift. Never >3 rooms
  from hub without a shortcut. Boss retry R15→R16 ≤30 s, enemy-free.

### 1.1 Measurement basis — read before building any room

- **Screen** = camera viewport at gameplay zoom. For sketch dimensions
  below, 1 screen ≈ **28u wide × 16u tall** (u = Unity unit), player
  height **PH ≈ 1.6u** (10% of screen height, inside the G9 8–12% band).
  If the built camera differs, scale rooms to the *screen* figures, not
  the u figures.
- **J** = max jump height, **D** = max horizontal jump distance at run
  speed, **S** = Step-assisted max reach height. J/D/S are **measured in
  the Test Room and recorded before R09+ geometry locks** (D03). Until
  then every dimension below is a target band, not final geometry.
- Reachability bands (D03, binding): normal required ledge ≤0.85J, gap
  ≤0.80D; Step-required ledge 1.15J–0.90S, Step gap 1.10D–0.90×Step-gap
  reach; optional hard jump ≤0.95D, failure = hazard rule only. G7
  tightens this for greybox acceptance: every required jump/Step ≤80% of
  max reach, ≥0.5PH clear headroom above every required landing. Where
  D03 and G7 differ, **build to the tighter (G7) figure**.
- Slab: exactly one at a time, no stacking. Slab/plate/puzzle state resets
  on room exit/re-entry. No room may be softlockable by slab placement,
  bell order, or door choice.

### 1.2 ASCII legend (all room sketches)

```
P player start/entry    ★ seal-shrine checkpoint    > < ^ v exits (direction)
=== solid floor/top edge  --- one-way seal slab     ### wall/block
^^^ spikes (hazard)     ~~~ pit/void (hazard)       [ ] door/gate
E enemy post            N NPC                       ! interactable/reward
o bell/seal target      * gold glint / crack light  : chain (bg or platform)
. background dressing   ( ) landmark silhouette     ? secret hint
```
Sketches are **layout intent, not to scale**: they fix relative position,
entry sightline, decision order, and which lock is visible from where.
Camera is side-on; "background" means parallax layers behind the gameplay
plane, never walkable unless drawn `===`/`---`.

### 1.3 Palette and light law (D07 §3.2, applied per room below)

Void `#05070C` · bg architecture `#141A24` · midground slate `#2A3342` ·
platform `#3D4A5C` with pale top edge `#9FB2C4` · crack/memory/mercy gold
`#F2DFA7` core `#FFF6DC` · player crimson `#8E1F2F/#C33B4A/#4A0F1B` ·
wrap/hands `#CFC8B8` · rope/wood `#6B4A2F` · hazard blue-white `#BFE3FF`
(reserved, animated glint) · enemy crust `#0B0E14` + white seams.
Red = player only. Gold = interactable/memory/checkpoint/way up, never an
enemy attack. Hazard blue-white = hazard only, never decoration. Enemy
telegraphs flare white. Value ladder bg darkest → platforms lit top edge
→ player/enemies brightest; never pure black on the gameplay plane.
Crack light widens/brightens toward progress; optional/secret branches
darker with exactly one gold glint (G11). Fog/ash never crosses the
gameplay plane at player height in combat rooms; foreground frames edges
only. Greyscale test: player, exits, hazards, enemies findable in 2 s.

### 1.4 Greybox-life standard v2 (D07 §3.7) — how to read each room

Every room entry below ends with its **room-specific** G1–G12 pass marks.
The universal thresholds, repeated nowhere else, are:

| # | Criterion | Threshold |
|---|---|---|
| G1 | No empty walking | No >4 s run without decision/landmark/vista change |
| G2 | Ingredients | ≥3 of: platform decision, enemy/NPC, interactable, landmark/vista, secret hint, lore cluster |
| G3 | Depth | ≥3 layers: background, gameplay plane, foreground edge framing |
| G4 | Ambient motion | ≥2 non-gameplay motions (ash up, chain sway, bg souls, crack pulse, fog) |
| G5 | Audio bed | 1 ambience bed + ≥1 positional cue per room |
| G6 | Entry sightline | First frame shows ≥1 of exit/landmark/hazard/enemy/NPC/shrine |
| G7 | Reachability | Required jumps ≤80% max reach; ≥0.5PH landing headroom |
| G8 | Readability | Greyscale 2 s test; telegraph ≥3:1 contrast vs background |
| G9 | Compactness | Player 8–12% screen height; no decision starts off-screen; prompts before obstacles |
| G10 | Combat spacing | Safe entry tile, 1.5 s no-damage window, aggro caps, no enemy on landing/camera edge |
| G11 | Light guidance | Crack light toward progress; secret branch darker + one gold glint |
| G12 | Something changed | Hub visibly changed after each wing return |

R24 is the single named exception (emptiness is its beat). A room that
fails its listed marks is not done, whatever reviewers say — Farouk's play
verdict (walking / look / nothing-to-do) is the final gate. This is the
open [15] "empty rooms" repair encoded as numbers.

### 1.5 Shared asset kits (P0 greybox → P1 final)

Per-room "Assets" lines cite these kits plus room-unique items. P0 is the
greybox-feel scope; P1 is the Phase 5 slice-art scope. Generated sheets
are pose/mood reference only until cleaned + Farouk-approved.

| Kit | Contents | Reused in |
|---|---|---|
| **K-WALL** | Barrier-wall bg silhouette, seal-ring arcs, inverted arch, crack-light decals (3 widths), chain runs (up into dark), frozen-soul wall reliefs | Every room (bg layer) |
| **K-PLAT** | Slate platform block + pale top-edge material, one-way broken seal slab w/ glyph underside, spike crystal cluster w/ glint, ash-drift safe-ground decal | Every room |
| **K-PROP** | Tally-scratch wall, bone-white handprints, frozen urns/offerings, broken chain links, ledger desk, cell bars | West + hub + optionals |
| **K-SOUL** | Bg soul silhouettes: falling loop, counting sway, unchained walk, chained cell figures (2-frame loops) | R02, R03, R05, R07, R16 |
| **K-ENEMY** | Repeated / Seal-Bearer / Calcified Wing greybox silhouettes + telegraph seam-flare, ash-crumble death, gold mote | Per D05 placements |
| **K-NPC** | Warm candle-light rig, human silhouette, face-in-shadow, ledger/beads, shrine flame | R06, R15, R21 |
| **K-SHRINE** | Seal-shrine ring/altar leaking light, kneel rest pose, chain-lift + counterweight | R04, R06, R10, R13, R15 |
| **K-FX** | Upward ash particles, crack-light pulse, fog layer, seal-gate crack, slab spawn/crack, memory dim + fragment UI | Every room (subset) |
| **K-AUDIO** | Sub drone bed, stone-stress creaks, distant chain, positional cues per room, telegraph sounds, single wordless voice near cracks/shrines | Every room |

Audio law (D07 §3.6): silence is the base; music = one distant wordless
voice only near cracks/memories/checkpoints; every telegraph has a sound
and a visual, neither load-bearing alone; mix priority telegraphs >
hurt/heal > hits > ambience > music. Placeholder audio already in
`files/First-Breach/audio/` covers the core cue set.

### 1.6 Templates — redress, never copy (solo-budget rule)

Four collision/camera templates; identity from silhouette, light, and
placement, never from a unique mechanic (D03):

- **Cell** (R05, R18, R21; R06/R15/R23 variants): low ceiling, partitioned
  floor, one focal prop wall. Dressing rotates: bars+tally / throne /
  candle shrine / ledger / blank wall / vault shelving.
- **Span** (R02, R09, R12, R14 sections): horizontal crossing over hazard,
  chained/one-way platforms. Dressing rotates: falling-soul gallery /
  broken-teeth pillars / return ledge over hub / barrier-face trench.
- **Shaft** (R01, R03, R10, R14 climb, R22): vertical zig-zag, chains up.
  Dressing rotates: pit / inverted stair / hanging road / wall road /
  names library.
- **Arena** (R04, R07, R08, R11, R13, R16): one readable chamber, focal
  landmark opposite entry. Dressing rotates: hub locks / sealed mouths /
  verse light / guardian post / two witnesses / Keeper crack.

Anti-repetition rule: no two adjacent rooms share template **and**
landmark silhouette **and** dominant light direction. If a redress still
reads as the previous room in greyscale, change the silhouette first,
props second, palette never (palette is law, §1.3).

---

## 2. Gemini consultation — disposition (Marid critique)

One call via `custom.gemini/bin/review.py`: `gemini-3.8-flash` and
`gemini-3.6-flash` timed out, `gemini-3.5-flash` returned 429, fell back
to **`gemini-3.5-flash-lite`** (2,669 words). Asked for, per room: landmark,
parkour beat, prop cluster, light/audio, risk+fix; key-room mockups;
template redressing. Disposition:

**Accepted (adapted into rooms below):** hub inverted arches + central
dais composition (R04); giant stone ledger as R06 landmark; sealed-mouth
door dominating R07 with bells tiered opposite; broken-teeth molar pillars
as R09 span dressing; names-library tiers (R22); tilted empty throne (R18);
inverted-hood shrine silhouette (R21, toned down); template redress table
shape (§1.6); entry-sightline and safe-entry emphasis throughout.

**Corrected against canon:** R05 enemy is Seal-Bearer then Repeated
staggered (Gemini: Repeated only); R10 is a vertical chain-platform climb
with 2 Wings, no Seal-Bearer; R12 carries 1 Repeated, no Wing; R17 is
reached by Step below the hub, no illusory wall; R19 reward is a resource
shard, no "Wings movement upgrade"; R20 doors never auto-open (mural hint
is the fairness device); R22 has no checkpoint (shrines are R04/R06/R10/
R13/R15 only); R23 has 1 Seal-Bearer guard, no timed hazard gates, no
skeleton-key props; R24 vista looks **up** at circles stacked above, not
down; boss carries no red (red = player only); hazard blue-white is never
ambient/decorative light (R10/R17/R23 suggestions rejected on palette law);
no bench in R15 (bench is on the copy-risk avoid list); no spyglass,
hourglasses, placards, or other modern/whimsical props.

**Rejected as scope inventions:** movable slab-weights/counterweight
machinery in R14 (Slab-Weight = the player's own glyph slab on a plate,
nothing pushable); "inventory check prompt" at R13 (locks are read from
the room, not UI); dialogue that "explicitly rejects salvation" (NPCs
never discuss absolution — Lore Bible rule: quests are errands of memory,
and no line explains the world); auto-resolving puzzle loops.

Net: Gemini contributed landmark silhouettes; all layout, gates, enemies,
and numbers below are Marid's synthesis against D02–D07. Nothing from
Gemini enters the build without Farouk's approval of this document.

---

## 3. Region flow at a glance

```
R01→R02→R03→R04 HUB ⇄ West R05→R06→R07→R08 ⇢drop R04
                  ⇄ East R09→R10→R11→R12 ⇢high ledge R04
             R04 high ledge → R13 → R14 → R15 → R16 → ASCENT (up)
Optional: R17 (Step, below R04) · R18 (quest, off R06) · R19 (off R10)
          R20 (off R05) · R21 (off R06) · R22 (Step, off R12)
          R23 (vault key, door in R04) · R24 (secret crack, off R14)
```

Pacing targets (D02): Act I 5–7 min · each wing 8–10 min (parity ±2) ·
optional sweep 0–9 · gate+ascent 5–7 · boss 6–10. Per-room first-visit
targets are listed in each entry and sum inside those bands.

---

## 4. Act I — Waking (R01–R04, linear teaching, ~6 min)

### R01 · The Pit of First Waking — critical, template: Shaft (inverted)

- **Purpose / teaches:** Wake chained, chain already broken — *who broke
  it?* Run, then jump. 0 enemies. First-visit target 45–75 s.
- **Dimensions:** 1.3 screens wide × 1.0 tall (~36×16u). Three floor
  levels rising left→right; ceiling is darkness, no visible top.
- **Layout:**
  ```
        :  :   (inverted arch, chains up into dark)   * crack
        :  :                                          *  >
   P __/‾‾\____        ---          ===‾‾‾‾‾‾‾‾‾‾‾‾‾
  ===========  \______/    ______/   prompt: JUMP
   ash body-print  broken chain    prompt: RUN →
  ```
- **Platforms / parkour:** Wake on ash drift (safe-ground read). Run
  prompt on flat floor before any obstacle; a 0.5J step-up teaches jump
  onto a seal slab; one 0.6D gap over ash (fall = land in ash, climb out,
  no damage — hazard rule is taught in R02, not punished here). Exit
  ledge right at 0.8J from slab. No backtracking needed; entry wall seals
  behind (visual only, no door mechanic).
- **Puzzles / locks:** None. The broken chain is the lock shown without a
  key: links cut clean, one link missing (it is on his belt).
- **Enemies / NPC / props:** None. Props: body-shaped ash depression,
  broken chain run from wall anchor to beside the ash, tally scratches
  and bone-white handprints at standing height on the right wall (others
  tried), frozen urn tipped on its side.
- **Lighting / mood / colour:** Darkest room in the game. Single hairline
  gold crack in floor under the ash, widening toward exit (G11). Red
  mantle is the only saturated mass; bg seal-ring arc barely visible.
- **Audio:** Near-silence: sub drone, one distant chain settle on wake,
  ash-vs-crust footsteps. No voice yet — voice is earned near cracks.
- **Secrets:** None (tutorial purity). Handprints reward looking, not loot.
- **Entry / exit:** Start room (spawn lying in crack light). Exit right →
  R02. No return needed; if re-entered, chain/ash unchanged.
- **Greybox-life pass:** G1 longest flat run ≤3 s; G2 ingredients = jump
  decision + landmark crack + lore cluster; G4 ash-up + crack pulse;
  G6 first frame shows gold crack + exit direction; G9 prompts before
  obstacles, run/jump spaced ≥1 screen apart (D04 sole exception).
- **Assets:** K-WALL, K-PLAT, K-FX (ash-up, crack pulse), wake-up anim
  (placeholder 4f), broken-chain prop (unique), ash body-print decal.

### R02 · Gallery of Repeated Falls — critical, template: Span

- **Purpose / teaches:** Jump + hazard rule (spikes/pit = 1 HP + return to
  last safe ground). Background souls fall, reset, fall — forever.
  Target 60–90 s.
- **Dimensions:** 1.6 × 1.0 screens (~45×16u), gallery floor with two
  hazard interruptions; open drop behind a broken balustrade (bg).
- **Layout:**
  ```
   . ↓soul  . ↓soul   . ↓soul    (bg falls, reset, fall)
  P ===‾‾‾\        ---‾‾‾        ===‾‾‾‾‾‾ >
            \______/     \______/
             ^^^ pit      ^^^ spikes   safe ash before each
  ```
- **Platforms / parkour:** Beat 1: 0.7D gap over shallow pit, ash safe
  ground both sides, hazard prompt before the edge. Beat 2: one-way slab
  mid-gap, then spike strip ≤0.75D jump. Landing zones ≥2PH wide, pale
  top edge. Failure returns to last ash patch — visible, forgiving.
- **Puzzles / locks:** None. Repetition is the content: bg falls never vary.
- **Enemies / NPC / props:** No enemies (D05). Bg: 3 falling-soul
  silhouettes on offset loops behind broken seal-ring balustrade; chains
  hanging into the drop; tally wall where counts restart mid-number.
- **Lighting / mood / colour:** Cold slate gallery, crack light thin and
  horizontal (progress = right). Hazard crystals blue-white + glint —
  first appearance of the reserved hazard colour, taught by prompt.
- **Audio:** Drone + positional cue: faint rushing air as each bg soul
  passes, cut off at reset (no impact sound — they never land). Spike
  glint has no sound; hazard rule prompt carries the lesson.
- **Secrets:** One gold glint on a high bg ledge, unreachable — a G11
  promise of "up" the player cannot cash yet. No collectible.
- **Entry / exit:** Left from R01 → right to R03. Fully backtrackable.
- **Greybox-life pass:** G1 decision every ≤4 s (gap, slab, spikes);
  G4 falling souls + chain sway; G6 entry frame shows first gap + a
  falling soul; G7 gaps ≤0.80D; G8 spikes findable in greyscale by glint
  + shape, not colour alone.
- **Assets:** K-WALL, K-PLAT, K-SOUL (fall loop), balustrade silhouette,
  hazard prompt plaque (world-space).

### R03 · The Unchained Stair — critical, template: Shaft

- **Purpose / teaches:** First combat (attack vs 1× The Repeated, flat
  safe ground). An unchained soul walks past, ignores you, exits up —
  first mystery, no explanation, no prompt. Target 60–90 s.
- **Dimensions:** 1.4 × 1.2 screens (~39×19u): flat arena floor left,
  stair of seal slabs rising right, high exit.
- **Layout:**
  ```
                                   >  (unchained soul exits here)
                              ===‾‾
                         ---‾‾
                    ===‾‾        (inverted stair hangs above)
   P  prompt: ATTACK   E→← patrol lane
  ================‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
        worn steps, feet going up
  ```
- **Platforms / parkour:** Arena floor ≥14u flat (room to learn lunge
  telegraph + recovery punish). After the fight, 3 slabs ≤0.8J apart climb
  to exit; the unchained soul uses a bg stair the player cannot reach —
  freedom shown as a route that is not yours (yet).
- **Puzzles / locks:** None. Attack prompt before the patrol lane, never
  mid-fight (D04).
- **Enemies / NPC / props:** 1× Repeated (3 HP), patrol lane marked by
  chain-drag groove in the floor. Unchained soul: warm-less human
  silhouette, no chains, no crack seams, irregular idle, crosses during
  or just after the fight, never repeats its exact route on re-entry
  (Lore Bible: chained repeat, unchained vary). Props: worn step edges,
  dropped tally beads.
- **Lighting / mood / colour:** First white seam-flare telegraph against
  slate; gold crack light pools at the high exit the soul used.
- **Audio:** Chain-drag scrape = Repeated telegraph cue; unchained soul
  has *no* chain sound — the absence is the tell. Distant single voice
  note, very low, as it exits (first voice in the game).
- **Secrets:** None. Watching the soul is the reward.
- **Entry / exit:** Left from R02 → high right to R04. Backtrackable;
  Repeated respawns only on shrine rest (D05), soul re-crosses varied.
- **Greybox-life pass:** G2 fight + mystery beat + climb; G6 entry frame
  shows Repeated + high exit; G10 safe entry tile, 1.5 s no-damage,
  aggro on lane entry only; G4 chain sway + ash-up.
- **Assets:** K-WALL, K-PLAT, K-ENEMY (Repeated), K-SOUL (unchained walk),
  inverted-stair silhouette, attack prompt.

### R04 · Threshold of Listening — HUB ★, template: Arena

- **Purpose / teaches:** Hub. Seal-shrine checkpoint, heal tutorial, and
  **all three locks visible on first visit**: two wing doors, unreachable
  high ledge (Step), locked vault door below (quest key → R23). Great
  crack + light shaft in background = the game's compass. 0 enemies,
  always safe. Target: first visit 90–120 s incl. heal lesson.
- **Dimensions:** 2.0 × 1.5 screens (~56×24u), the largest Act I room.
  Central dais floor, high ledge upper-right at 1.3J (impossible pre-Step,
  comfortable post-Step from R12), vault door lower-centre, cistern drop
  lower-left sealed by height until Step (→R17).
- **Layout:**
  ```
              * great crack / light shaft *
        (inverted arches)        === high ledge → R13
   [W door]        ★ shrine           ^ 1.3J, glyph slab mark
  < R05      P on dais        [E door] R09 >
  =======‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
        ↓R17 (Step)     [vault door, key] →R23
  ```
- **Platforms / parkour:** Dais floor flat and generous; two low slabs
  invite a jump toward the high ledge that visibly falls short (lock read
  by body, not text). Post-R12 the player lands *on* the ledge from
  above; from ledge, drop to dais is safe (ash landing). Chain-lift
  (R13 shortcut) arrives at ledge level once opened.
- **Puzzles / locks:** Three locks, three languages: wing doors open
  (choice), high ledge = height lock (Step), vault door = key lock
  (Aurelian quest). Each distinguished by light/shape: doors dark with
  gold seam, ledge lit from crack above, vault door cold with keyhole
  glyph. Heal taught at shrine with resource granted for the lesson;
  whichever heal is built is taught once, here, in safety (D04).
- **Enemies / NPC / props:** None. Props: seal-shrine ring leaking light,
  acoustic resonator chains hanging from arches (listening motif — they
  sway when the player rests), handprints + tally wall by vault door,
  frozen offerings at shrine base.
- **Lighting / mood / colour:** Warmest Act I room: gold pool at shrine,
  light shaft up the crack, wing doors darker (choice, not guidance).
  West door dressing = cell bars/tally; East door = chain/teeth — exits
  readable by silhouette from the dais (Gemini point, accepted).
- **Audio:** Voice enters at shrine rest; drone warms one step. Positional
  cues: resonator chain chime at dais, cold silence at vault door.
- **Secrets:** R17 drop and R23 vault are the visible secrets; both
  glint once (G11) and stay locked until their keys exist.
- **Entry / exit:** Entry left-high from R03, drop to dais. Exits: West
  R05, East R09, high ledge →R13 (Step), down R17 (Step), vault R23
  (key). Returns: R08 drop lands on dais-side ash; R12 lands on ledge;
  R13 chain-lift to ledge.
- **Greybox-life pass:** S3 screenshot test — 2 wing doors + ledge +
  vault readable within 1 screen of entry; G12 hub change after each wing
  (shortcut/ledge/light); G4 resonator sway + ash-up + crack pulse;
  G6 entry frame shows shrine + crack shaft. Mockup brief §9.1.
- **Assets:** K-WALL (hero crack), K-PLAT, K-SHRINE, K-PROP, wing-door
  pair (unique silhouettes), vault door (unique), resonator chains.

---

## 5. Act II West — the Verse (R05–R08, puzzle / NPC / memory)

West dressing: cells, ledger desks, sealed-mouth carvings, counting tally
walls. Dominant light: low, lateral, candle-warm only at NPC/shrine.
Solvable with **no Step** (S1); Step-first players may slab-stun here but
cannot skip the bell order.

### R05 · Cells of the Counted — critical, template: Cell

- **Purpose / teaches:** West entry. Seal-Bearer shield lesson (bait slam,
  punish stuck tablet; frontal hits clang, 0 Recollection). Counting
  cells clue the Three Seals order; mural hints R20's true door.
  Target 2–3 min first visit.
- **Dimensions:** 1.8 × 1.1 screens (~50×18u): cell row along back wall,
  open floor front, raised walkway right.
- **Layout:**
  ```
   [cell][cell][cell][cell]  counting souls, gesture loop
   bars  bars  bars  bars        mural: 3 doors, 1 marked
  < R04   E Seal-Bearer      E Repeated (staggered)  === >
  ==========‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
              ? low cell door → R20 (darker, one glint)
  ```
- **Platforms / parkour:** Flat arena ≥16u for circling the Seal-Bearer
  (slow 0.5 s turn = circling is a real option). Two low partitions
  (0.6J) break the floor so the later Repeated lane is read as terrain,
  not a second simultaneous threat. Walkway exit right at 0.8J.
- **Puzzles / locks:** No lock; this room *is* the clue. Four counting
  cells: souls count aloud in unison, each cell skipping the same number;
  three cells repeat a distinct gesture/sound (tap, hum, chain-shake) in
  the Three Seals order. Clue must be perceivable without audio (gesture)
  and without watching (sound) — neither channel load-bearing alone.
- **Enemies / NPC / props:** 1× Seal-Bearer intro alone, then 1× Repeated
  staggered trigger after Bearer engaged/dead (aggro cap 2, never two
  fresh telegraphs). Bg Counted souls behind bars, non-interactable,
  never rescue targets. Props: tally walls, frozen urns, R20 mural
  (three doors, toll mark moves — carved, deniable).
- **Lighting / mood / colour:** Cold cell interiors `#05070C`, slate
  floor, white seam telegraphs. One gold glint at R20 low door only.
- **Audio:** Counting voices positional per cell (dry, unison, restart
  audible); shield clang = stone crack, no ring; Bearer groan telegraph.
- **Secrets:** R20 branch (optional puzzle 3). Mural is its fairness hint.
- **Entry / exit:** Left from R04 → right walkway to R06; low door → R20.
  Backtrackable both ways.
- **Greybox-life pass:** G2 shield fight + clue + mural + branch; G6 entry
  frame shows cells + Seal-Bearer post; G10 Bearer activates on range
  trigger inside room, safe entry tile; G4 counting sway + chain sway.
- **Assets:** K-WALL, K-PLAT, K-PROP (bars, tally), K-SOUL (counting),
  K-ENEMY (Seal-Bearer, Repeated), mural decal (unique).

### R06 · The Ledger Without Names — critical ★, template: Cell (scriptorium)

- **Purpose / teaches:** NPC Aurelian the Counter; conflicting name #1
  ([JUDGE-NAME], placeholder); optional quest "The Second Missing Name"
  (find his name in R22 → vault key R23; accepting unseals R18). Talk/
  quest verb taught; quest clearly optional. West-mid shrine here.
  Target 2–3 min incl. dialogue.
- **Dimensions:** 1.4 × 1.0 screens (~39×16u): flat chamber, giant ledger
  landmark back wall, shrine alcove left, exits right + two branches.
- **Layout:**
  ```
        (giant stone ledger, pages frozen, names dense)
        [AURELIAN-NAME] line blank · your line blank
   ★ shrine    N Aurelian at desk        [door] → R07
  =========‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
     ? stair ↓ R21        [sealed cell] → R18 (quest)
  ```
- **Platforms / parkour:** Deliberately flat and calm (NPC room is safe,
  D05). One low slab to a reading ledge with tally close-up (lore, no
  loot) so the room is not a corridor with a man in it.
- **Puzzles / locks:** Quest flags only: `AurelianMet/QuestGiven/
  NameFound`, `VaultKeyHeld`, `KingCellUnsealed` (D06). Name found before
  quest given (Step-first) resolves in the same beat — no repeat trip.
  Doors check flags only; no item object, no inventory.
- **Enemies / NPC / props:** No enemies. Aurelian: warm candle light,
  human silhouette, face in shadow, no crack seams, ledger + tally-bead
  counting chain. Props: chained ledgers on stone desks, ink frozen
  mid-stroke, candle cluster (only warm light in West wing besides shrine).
- **Lighting / mood / colour:** Candle pool on desk, gold shrine leak
  left, ledger wall cold slate. NPC readability rule: warm + seamless =
  talkable, never broken.
- **Audio:** Pen scratch, tally beads, breath; counting from R05 muffled
  through wall (positional continuity). Voice note at shrine only.
- **Secrets:** R21 stair (darker, one glint) and R18 sealed cell are the
  branches; neither gates R07.
- **Entry / exit:** Left from R05 → right to R07; down R21; cell R18
  (quest-unsealed). Shrine = West-mid checkpoint.
- **Greybox-life pass:** G2 NPC + shrine + lore ledge + 2 branches;
  G6 entry frame shows Aurelian + ledger landmark; G4 candle flicker +
  ash-up; dialogue ≤5 lines/beat, walk-away safe, flags on completion.
- **Assets:** K-WALL, K-PLAT, K-NPC (Aurelian), K-SHRINE, giant ledger
  (unique), desk/candle props.

### R07 · Vault of Sealed Mouths — critical, template: Arena (puzzle)

- **Purpose / teaches:** **Required puzzle 1: Three Seals.** Strike three
  seal-bells with melee in the order the Counted rehearsed (R05/R06) —
  also carved on the wall for fairness. Wrong order = toll reset, 0
  damage. Teaches: observe souls = learn the rules of Hell. Solve ≤2–3
  min, ≤4 wrong resets (D04). No combat during a required puzzle.
- **Dimensions:** 1.5 × 1.2 screens (~42×19u): sealed-mouth door dominates
  right wall; three bells tiered left/centre at swing heights.
- **Layout:**
  ```
     o bell A        (carved order: gestures, worn)  ┌─────────┐
        ---            o bell B                      │ sealed  │
           ===            ---                        │ mouths  │
  < R06      o bell C        ===          ! door →  │  door   │
  ==============‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾└─────────┘
  ```
- **Platforms / parkour:** Bells at three heights reachable by ≤0.8J
  slabs, each bell centre within horizontal swing reach from its slab
  (no directional attack). Floor route visits bells in a *different*
  spatial order than the solution, so walking order ≠ answer. Step-first
  players may reach bells faster; order still required.
- **Puzzles / locks:** Bell strike = melee hit; correct bell stays lit
  (pale gold seam) + soft toll; wrong bell = deep toll, all reset, no
  damage, no enemy spawn. State resets on re-entry only if unsolved;
  solved door stays open permanently. Carved clue shows gestures, not
  numbers — fair without making R05 observation pointless.
- **Enemies / NPC / props:** None. Props: pursed stone-lip carvings
  (mouths sealed at different tensions), hanging bell chains up into
  dark, gesture carvings worn smooth by touching.
- **Lighting / mood / colour:** Door wall darkest slate; bells catch pale
  top-edge light; correct-bell gold is progress language, never a
  telegraph colour. Crack light behind door seams widens per correct bell.
- **Audio:** Three bell pitches distinct + gesture-sound rhyme with R05
  (tap/hum/chain). Wrong-order toll is low and final, not punishing-loud.
- **Secrets:** None — required puzzle rooms carry no optional loot, so
  frustration never compounds with FOMO.
- **Entry / exit:** Left from R06 → door right to R08 once solved.
  Backtrackable; door never re-locks.
- **Greybox-life pass:** G2 puzzle + landmark door + clue wall; G6 entry
  frame shows door + ≥2 bells; G7 bell slabs ≤80% reach, headroom over
  swing; G11 door-seam light = progress meter.
- **Assets:** K-WALL, K-PLAT, sealed-mouth door (unique hero prop),
  3 seal-bells (unique, pitch variants), gesture carving decal.

### R08 · Chamber of the First Verse — critical, template: Arena (quiet)

- **Purpose / teaches:** **Memory 1** accept/reject (no stat/gear/access
  effect, ever) + gain **First Verse** key. Drop shortcut home to R04.
  The quietest critical room; contrast is the design. Target 90–150 s.
- **Dimensions:** 1.2 × 1.1 screens (~34×18u): verse-light at centre on a
  low dais, drop shaft right, entry left.
- **Layout:**
  ```
              * verse-light *
                 ! interact
            === dais ===        ↓ drop shortcut
  < R07                            ↓ to R04 dais ash
  ==========‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
     carved verse, one line, worn    handprints, older
  ```
- **Platforms / parkour:** Flat approach, one 0.6J dais step. Drop shaft
  is one-way, lands on R04 ash beside shrine (safe, no damage); shaft
  walls show crack light rising past the falling player — descent that
  reads as progress because home has changed (G12).
- **Puzzles / locks:** Memory prompt is the only UI that stops the game:
  dim, fragment (hands signing, a bell, name half-heard — anchors
  settled, variant text Farouk's decision), Accept (stitch icon) /
  Reject (widen-crack icon). Verse granted on leaving regardless; prompt
  cannot be skipped by accident; choice cannot be changed in-region;
  fragment re-readable at shrines. No numbers shown.
- **Enemies / NPC / props:** None. Props: carved verse line (placeholder
  text tagged `[LORE-TBD]`), older handprints at dais height, single
  frozen urn — an offering nobody collected.
- **Lighting / mood / colour:** Single gold source; room edges fall to
  void. On choice, seam-light in the Pilgrim's wrap flickers once
  (shader/particle) — felt, not statted. Crack colour consequence is
  deferred to R16 (gold accepted / ash-white rejected).
- **Audio:** Reversed whisper + single piano/bell note; wordless voice
  closest here outside shrines. Silence after choice, then drop-shaft
  chain sounds from hub below.
- **Secrets:** None. The choice is the content.
- **Entry / exit:** Left from R07 (door) → drop right to R04. Re-entry
  via R07; verse-light dimmed after choice, fragment re-readable here too.
- **Greybox-life pass:** G2 memory + landmark + shortcut; G4 ash-up
  (strongest in West) + crack pulse; G6 entry frame = verse-light;
  G1 no empty run — dais is ≤3 s from entry. Mockup brief §9.2.
- **Assets:** K-WALL, K-PLAT, verse-light (unique), memory UI set,
  drop-shaft dressing.

---

## 6. Act II East — the Step (R09–R12, parkour / combat / ability)

East dressing: broken-teeth spans, hanging chain platforms, roost nests of
seal fragments. Dominant light: vertical, from cracks above; more void,
more height. Completable with **no Verse** (S1).

### R09 · Span of Broken Teeth — critical, template: Span

- **Purpose / teaches:** East entry; parkour escalation (chained platforms
  over spike trench) + Calcified Wing intro over a **safe platform** —
  first dive lesson costs at most 1 HP, never a pit fall (D05 placement
  law). Air-attack introduced. Target 2–3 min.
- **Dimensions:** 1.9 × 1.2 screens (~53×19u): entry ledge, safe tooth
  platform centre, spike trench right, exit ledge high right.
- **Layout:**
  ```
                    E Wing (home point, chime telegraph)
  < R04        === tooth ===        --- chained ---   === >
  =====‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
        molar pillars      ^^^ spike trench ^^^
  ```
- **Platforms / parkour:** Beat 1: 0.75D jump to wide tooth platform
  (≥4PH) where Wing dives across safe ground; recovery hover within
  horizontal swing reach. Beat 2: two chained one-way slabs over trench,
  gaps ≤0.80D, landing ≥2PH, ash safe ground before trench. No Step
  assumed; Step-first-order is impossible here (Step is ahead), so this
  room is the pure-jump exam.
- **Puzzles / locks:** None. Teeth are the lock language: gaps read as
  missing teeth in a jaw the player crosses.
- **Enemies / NPC / props:** 1× Calcified Wing (2 HP). Props: petrified
  molar pillars (Gemini landmark, accepted — stone, not gore: no flesh,
  no blood, bleached slate), chain runs from slabs up into dark, stone
  feather litter (roost foreshadow).
- **Lighting / mood / colour:** Void below trench, pale top edges on
  teeth, hazard glint in trench only. Wing seams white on telegraph.
- **Audio:** Ceramic chime telegraph; chain creak per slab landing
  (positional); trench silence below — no wind cliché, airless stillness.
- **Secrets:** One gold glint under the far slab — visible only mid-jump,
  unreachable pre-Step, cashable on a later pass for a Recollection mote
  cluster (+20 once, flag) — optional, never required. *(Proposal: if
  mote pickups are out of scope, cut the glint; do not leave a fake hint.)*
- **Entry / exit:** Left from R04 → right to R10. Backtrackable.
- **Greybox-life pass:** G2 parkour + Wing + landmark teeth; G6 entry
  frame shows tooth platform + Wing home; G10 Wing activates on lane
  trigger, not room load; G7 trench gaps ≤80% D.
- **Assets:** K-WALL, K-PLAT, K-ENEMY (Wing), molar pillars (unique),
  chained-slab variant.

### R10 · The Hanging Road — critical ★, template: Shaft

- **Purpose / teaches:** Vertical chain-platform climb; air-attack clears
  Wings over gaps; heal-under-pressure moment with cover; East-mid shrine.
  Target 2.5–3.5 min.
- **Dimensions:** 1.2 × 2.6 screens (~34×42u) shaft — tallest wing room.
  Shrine alcove at base, climb zig-zags up, exit top.
- **Layout:**
  ```
                         === > R11
                    ---‾‾   E Wing 2 (staggered)
               ===‾‾
          ---‾‾      E Wing 1 over gap
     ===‾‾   cover alcove (heal)
   ★ shrine        ? branch → R19 (hard jump/Step)
  =====‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
  ```
- **Platforms / parkour:** 6–7 chained slabs, rises ≤0.85J, gaps ≤0.80D,
  alternating sides so the climb turns the player (barrier wall stays on
  the right going up — navigation rule). One wide rest platform mid-shaft
  (ash, no enemy) = heal-under-pressure cover: no enemy reaches it in
  <1.5 s (D04 placeholder-heal survivability). Fall = land on lower slab
  or base ash; hazard only at shaft foot edge, never under the whole climb.
- **Puzzles / locks:** None. Height is the puzzle; shrine at base makes
  retry cheap.
- **Enemies / NPC / props:** 2× Calcified Wing, staggered triggers, never
  two diving simultaneously; dive lanes cross reachable landings,
  recovery hovers hittable. Props: hanging road chains thick as pillars,
  roost nests in wall niches, stone feathers.
- **Lighting / mood / colour:** Light from above strengthens with height
  (ascent felt); shrine gold at base is the "down = safety" anchor.
- **Audio:** Chain strain rises in pitch with height (positional);
  Wing chimes; shrine voice at base fading as you climb.
- **Secrets:** R19 branch mid-shaft: hard jump ≤0.95D pre-Step or easy
  Step later; darker niche, one gold glint (G11).
- **Entry / exit:** Base left from R09 → top to R11; branch R19.
  Drop back to base is safe (ash) — climb is re-runnable, not a trap.
- **Greybox-life pass:** G1 decision per slab; G2 climb + Wings + shrine
  + branch; G4 chain sway + ash-up (strong); G9 no jump decision starts
  off-screen — camera look-ahead up verified in greybox.
- **Assets:** K-WALL, K-PLAT (chained slabs), K-SHRINE, K-ENEMY (Wing),
  roost nests.

### R11 · Trial of the Empty Step — critical, template: Arena + practice pit

- **Purpose / teaches:** Verse Guardian (elite Seal-Bearer, 9 HP) →
  earn **Beatific Step**; safe practice pit in-room teaches it immediately.
  First required Step jump is over safe floor. Target 3–4 min incl. fight.
- **Dimensions:** 1.6 × 1.3 screens (~45×21u): flat arena left/centre,
  practice pit right with Step-height ledge, exit high right.
- **Layout:**
  ```
        (seal-rings, taller tablet post)      === exit → R12
              E Guardian                          ^ Step ledge
  < R10                                            --- practice
  =================‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
     arena flat, no hazards     practice pit: ash floor
  ```
- **Platforms / parkour:** Arena ≥18u flat, no hazards, checkpoint before
  room (R10 shrine, no gauntlet on retry). Post-victory: glyph light
  marks practice pit; ledge at 1.2J (Step-required band, comfortable);
  prompt before first Step jump; optional slab-drop dummy target (frozen
  urn stack) teaches drop-stun as possibility, not requirement.
- **Puzzles / locks:** Guardian is the lock; Step is the key it was
  guarding — or imprisoned by (never confirmed). Combo lesson: second
  slam if player stays in front after first recovery (D05).
- **Enemies / NPC / props:** Verse Guardian only; never respawns. Props:
  empty pedestal where a step should be, seal-ring carvings denser than
  R05, glyph script matching slab + seal-walls (origin hint, rule 8).
- **Lighting / mood / colour:** Arena cold; on victory, gold glyph light
  pools in practice pit — ability gain is a mercy-light moment. Slab
  glyph pale gold, cracks white as it breaks.
- **Audio:** Guardian groan/slam language as R05, faster; Step spawn =
  stone stamp + faint choir note; slab break = dry crack.
- **Secrets:** None. Mastery is the reward.
- **Entry / exit:** Left from R10 → high right to R12 (Step). Re-entry
  post-victory: arena empty, practice pit remains usable.
- **Greybox-life pass:** G2 boss-lite + ability + practice; G6 entry frame
  shows Guardian post + practice ledge (lock and key in one read);
  G10 safe entry, first attack telegraphed ≥0.5 s; Step reach S verified
  against practice ledge before R12/R14 geometry locks. Mockup §9.3.
- **Assets:** K-WALL, K-PLAT, K-ENEMY (Guardian variant), glyph slab
  (unique hero prop), pedestal, Step prompt + ability-gain UI glyph.

### R12 · Ledge of Returning — critical, template: Span (return)

- **Purpose / teaches:** Step tutorial gauntlet over safe floor; land on
  R04's unreachable high ledge — hub reopened differently. Shortcut
  opened permanently. Target 90–150 s.
- **Dimensions:** 1.8 × 1.2 screens (~50×19u), descending span above a
  safe ash floor, ending over the hub ledge sightline.
- **Layout:**
  ```
  < R11 ===‾‾   (Step)   ---‾‾   (Step)   ===‾‾  E Repeated
             \________ safe ash floor ________/      ↓
                                                  R04 ledge
  ```
- **Platforms / parkour:** Three Step gaps in the Step-required band
  (1.10D–0.90×Step-gap), each over safe floor — fall = walk back, retry,
  no damage. Final gap lands on R04 high ledge; the hub crack shaft is
  visible below before the jump, so the payoff is seen before it is taken.
  Branch slab up to R22 (Step) mid-span, darker + one glint.
- **Puzzles / locks:** None. The gauntlet is the exam; the ledge is the grade.
- **Enemies / NPC / props:** 1× Repeated on the return path (low pressure;
  slab-drop stun now available — first safe place to try it on a live
  enemy). Props: climbing-scratch wall, old handprints reaching toward
  the hub, chain-lift silhouette far below (R13 foreshadow).
- **Lighting / mood / colour:** Brightest East room — crack light from hub
  side; gold guidance toward ledge, R22 branch darker.
- **Audio:** Step stamp/choir per slab; hub resonator chime faint below;
  Repeated chain scrape.
- **Secrets:** R22 branch (names wall, quest item). No other loot.
- **Entry / exit:** Left-high from R11 → drop/land to R04 ledge; branch
  up R22. Return via R04 ledge + Step gaps reversed (gaps sized both ways).
- **Greybox-life pass:** G1 Step decision every ≤4 s; G2 gauntlet + enemy
  + branch + vista of hub; G12 landing visibly changes hub route;
  tutorial numbers: gauntlet ≤2 falls to safe floor (D04).
- **Assets:** K-WALL, K-PLAT, K-ENEMY (Repeated), glyph slab, hub vista
  backdrop variant.

---

## 7. Act III — Ascent + boss (R13–R16)

Ascent dressing: the barrier wall itself, seal-rings closing overhead,
light widening. Every room ends higher than it starts (S7).

### R13 · Gate of Two Witnesses — critical ★, template: Arena (gate)

- **Purpose / teaches:** Boss gate: **First Verse chant + Step to the
  seal** — two proofs, word and act. Checkpoint; chain-lift shortcut to
  R04 after opening. Gate readable in 1 screen. Target 90–150 s.
- **Dimensions:** 1.4 × 1.3 screens (~39×21u): gate wall right, seal at
  Step height, shrine left, lift shaft left wall.
- **Layout:**
  ```
        (two witness statues, headless, seal discs)  ┌gate┐
                    o seal (Step height)             │    │→R14
   ★ shrine    E Seal-Bearer (sparse guard)          │    │
  =========‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾└────┘
   chain-lift ↓ R04 (after opening)
  ```
- **Platforms / parkour:** Flat approach; seal ledge at Step band from a
  marked ash stance point. Interact at stance = Verse chant (flag check
  independent: Verse flag AND Step owned, D02); Step up, strike seal,
  gate cracks open. Missing either key: gate shows which witness is dark
  (two seal discs, one lit per proof) — lock read from room, never UI
  inventory text.
- **Puzzles / locks:** Two-key gate; both wings mandatory, order free.
  Once open, stays open. Chain-lift unlocks on first opening (shortcut
  home, G12 hub change).
- **Enemies / NPC / props:** 1× Seal-Bearer guard, sparse placement away
  from stance point so chant/Step is never interrupted by aggro; slab-stun
  available. Props: two headless witness statues holding seal discs
  (not books — discs rhyme with Keeper), keyholes on both sides of gate
  (Lore rule 6: keeping in, or out?).
- **Lighting / mood / colour:** Gate seams gold when both proofs present,
  cold when not; shrine pool left; crack light beyond gate brighter than
  any previous room.
- **Audio:** Verse chant = player hum joins wordless voice (two voices,
  briefly — ascent motif preview); seal strike toll; lift chain rattle.
- **Secrets:** None. The gate is the spectacle.
- **Entry / exit:** Entry from R04 high ledge → gate right/up to R14;
  chain-lift down to R04. Shrine = ascent checkpoint.
- **Greybox-life pass:** G2 gate + guard + shrine + lift; G6 entry frame
  shows gate + both witness discs; S2 test: gate refuses with Verse-only
  and Step-only, opens with both; G4 lift chain sway + ash-up.
- **Assets:** K-WALL, K-PLAT, K-SHRINE (incl. chain-lift), K-ENEMY
  (Seal-Bearer), witness statues + gate (unique hero props).

### R14 · Ascent of the Barrier — critical, template: Shaft + Span (exam)

- **Purpose / teaches:** Remix exam: Step parkour + **required puzzle 2
  Slab-Weight** + all 3 enemy types sparse. Secret crack to R24.
  Highest softlock/frustration risk in the region (D03) — mitigations
  below are mandatory. Target 3–4 min.
- **Dimensions:** 1.6 × 2.2 screens (~45×35u): lower span over spike
  trench, mid Slab-Weight chamber (enemy-free), upper climb to R15.
- **Layout:**
  ```
                              === > R15
                         ---‾‾  E Wing
                    ? secret crack → R24 (dark, 1 glint)
               [gate]  plate ___  (slab drops on plate)
          ===‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾  puzzle floor, safe
     ---‾‾        E Seal-Bearer (upper landing)
  < R13 ===   ^^^ spike trench ^^^   E Repeated (lower)
  ```
- **Platforms / parkour:** ≥6 Step decision points (D03). Sequence:
  (1) Step gap over trench, Repeated on far landing (staggered trigger);
  (2) climb slabs past Wing dive lane crossing a reachable landing;
  (3) Slab-Weight chamber; (4) final Step climb, Seal-Bearer guarding
  upper landing with room to bait/stun. Safe ground or ash before every
  hard jump; falls return to last safe ground, never to room start.
- **Puzzles / locks:** **Slab-Weight:** pressure plate across a spike gap;
  jump, spawn slab above plate, let it drop onto it; gate opens while
  plate held; cross before slab crumbles. Slab/plate reset on exit/
  re-entry; failed attempt = re-jump from safe stance, no damage beyond
  hazard rule, no softlock. Puzzle area itself enemy-free (D05).
  Teaches slab as physical object → boss P2 payoff.
- **Enemies / NPC / props:** 1× Repeated + 1× Wing + 1× Seal-Bearer,
  staggered triggers, aggro cap 3 but never three fresh telegraphs.
  Props: barrier-face wall (seal-rings closing overhead), handprints
  thinning with height (fewer made it this far), frozen silhouettes in
  wall — statues? souls? (bg only).
- **Lighting / mood / colour:** Crack light widest yet on critical path;
  plate/gate gold seam when held; R24 crack darker with exactly one glint.
- **Audio:** Plate thunk + gate groan; slab crumble countdown audible
  (crackle accelerates); enemy telegraphs positional per landing.
- **Secrets:** R24 secret crack mid-climb (vista, mystery only). No loot
  on critical path — exam purity.
- **Entry / exit:** Low left from R13 → top to R15; crack to R24.
  Backtrackable; gate re-solvable, never re-locks progress permanently
  (plate state resets, solved crossing stays crossable from above).
- **Greybox-life pass:** G2 parkour + puzzle + 3 enemies + secret;
  G7 every Step ≤80% S, plate stance headroom ≥0.5PH; G10 triggers
  staggered, puzzle chamber aggro-free; S6 softlock test: slab misplaced
  10 ways, always recoverable. Mockup brief §9.4.
- **Assets:** K-WALL (barrier face), K-PLAT, K-ENEMY (all 3), pressure
  plate + slab-weight gate (unique), secret-crack dressing.

### R15 · Antechamber of Eternity — critical ★, template: Cell (quiet)

- **Purpose / teaches:** Last checkpoint; NPC Mira of the Unchained,
  conflicting name #2 ([HEALER-NAME]); boss warning as lore ("The Keeper
  IS the gate"); one line varies with Memory 1 choice. Retry run to R16
  ≤30 s, enemy-free. Target 90–150 s incl. dialogue.
- **Dimensions:** 1.2 × 1.0 screens (~34×16u): shrine left, Mira centre
  on low seal-ring dais, boss door right, blank wall behind her.
- **Layout:**
  ```
              (blank wall — no tally, no names)
   ★ shrine      N Mira (no chain anywhere)   [seal door] → R16
  ==========‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
        ash drifts up, strongest pre-boss   retry path flat
  ```
- **Platforms / parkour:** Flat, short, calm. No jumps between shrine and
  boss door — retry friction is zero by design. One low slab to a crack
  overlook (see light under boss door) for players who look before leaping.
- **Puzzles / locks:** None. Mira has no quest; pure mystery + boss prep.
  Her last line plants the victory condition ("ask it to let go").
- **Enemies / NPC / props:** No enemies. Mira: warm candle light, human
  silhouette, **no chain anywhere on her** — absence is the tell, matching
  R03. Props: unlit candles she has not needed, ash bowl, blank wall
  (the anti-ledger: nothing counted here). No bench, no hourglasses.
- **Lighting / mood / colour:** Warm pool at Mira, gold shrine, cold light
  seam under boss door — two kinds of light, two kinds of soul.
- **Audio:** Voice nearest here; Mira breath/foley, no chain sounds;
  Keeper chain groans muffled through door (positional warning).
- **Secrets:** None. Calm before the breach is the content.
- **Entry / exit:** Left from R14 → right seal door to R16. Shrine =
  final checkpoint; death in R16 returns here at full HP.
- **Greybox-life pass:** G2 NPC + shrine + overlook; G4 ash-up + candle
  flicker; G6 entry frame shows Mira + boss door; retry timed ≤30 s
  shrine→arena in playtest.
- **Assets:** K-WALL, K-PLAT, K-NPC (Mira), K-SHRINE, seal door.

### R16 · The Breach Itself — BOSS, template: Arena (hero)

- **Purpose / teaches:** **Keeper of the Last Seal**, soul fused into the
  barrier, 2 phases (D05 numbers are contract). Victory = it lets go,
  barrier splits upward, first true light, exit UP. Region stays
  revisitable; Keeper never respawns. Fight 2.5–3.5 min, 2–4 attempts.
- **Dimensions:** 1 arena screen, fixed camera P1 (~28×16u playable,
  Keeper fused into back-wall crack centre-right, chain anchors both
  walls). P2 floor cracks into fixed spike gaps with safe islands.
- **Layout:**
  ```
        (great crack, seal disc where face should be)
             ◎ core seals P2: low / mid / high
        : chain anchor              chain anchor :
  < R15  === island ===  ^^^ gap ^^^  === island ===  ^ exit UP
  ============ flat P1 floor → cracked P2 islands ============
  ```
- **Platforms / parkour:** P1 flat floor, jump low sweeps, punish stuck
  slam (disc lowers, core at swing height, 3 hits = heal earned).
  Transition ~3 s: attacks freeze, no damage, player may heal, floor
  layout changes once and never again. P2: 3 core seals ×3 HP at low
  (jump+air swing), mid (Step from floor/island), high (Step from raised
  island); each ≤0.90S from a safe island, horizontal-swing hittable;
  low/high sweeps alternate readably; seal break = 3 s calm heal window.
  Slab-drop on seal = 1 seal hit; on body = harmless break.
- **Puzzles / locks:** Seals are the lock; destroying them widens crack +
  brightens arena per break. No adds, summons, or projectiles, ever.
- **Enemies / NPC / props:** Keeper only: torso of broken seal-rings,
  chain arms anchored to walls, no head, seal disc face. **No red on the
  boss** (red = player). Bg: chained souls keep repeating during victory;
  unchained souls walk toward crack and stop, watching — nobody follows.
- **Lighting / mood / colour:** P1 cold, disc seams white on telegraph;
  transition floods pale gold (first full light); crack colour reflects
  Memory 1 (warm gold accepted / pale ash-white rejected, never hazard
  blue). Post-victory: quiet lit room, slack chains — place changed.
- **Audio:** Chains + seal groan, no roars; low sweep drag-spark, high
  sweep higher rattle, slam-lock silence; seal break = deep crack +
  light swell; voice joins fully at victory, still one voice, lowest.
- **Secrets:** None in arena. Ascent exit is the reward.
- **Entry / exit:** Left from R15 → exit UP through ceiling to Circle 1
  ascent. Post-boss re-entry: lit arena, slack chains, exit still open,
  optionals still completable.
- **Greybox-life pass:** G2 boss + seals + vista crack; G6 entry frame =
  Keeper in crack; G8 telegraphs greyscale-readable; G7 seal reach
  verified vs measured S with margin; fairness: first attack low sweep,
  heal earnable in first window from 0 Recollection. Mockup §9.5.
- **Assets:** K-WALL (hero crack), K-PLAT (islands), Keeper blockout→final
  (unique hero), chain rig (code-driven), core seals ×3, victory light rig.

---

## 8. Optional rooms (R17–R24, ~9 min if explored, never gate progress)

Optional law: darker than critical neighbours, exactly one gold glint
hint (G11), one reward + one beat, 0.8–1.5 screens. Critical path is
completable skipping all eight (S8). Cut order if slipping: R24 → R20 →
R19 → Widow NPC (R21 lore-only) → merge R09+R10; floor 19 rooms.

### R17 · Cistern of Ash — optional, Step below R04, template: Cell (sunk)

- **Purpose:** Auto-equip talisman taste: visible Step effect, no equip
  UI (settled talisman plan). Ash of what, collected by whom? Target 90 s.
- **Dimensions:** 1.1 × 1.0 screens (~31×16u), sunk basin below hub,
  ash surface like still water, talisman plinth centre.
- **Layout:**
  ```
        ↓ Step entry from R04 (drop, ash landing)
     ---‾‾        ! talisman plinth *        ---‾‾
  =====‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
     ash basin      E Repeated (light guard)   ↑ Step out
  ```
- **Platforms / parkour:** Entry drop safe; exit ledge in Step band
  (entry implies Step owned — no softlock). Low slabs over ash basin;
  ash is safe ground, not hazard (no drowning, no slow mechanic invented).
- **Puzzles / locks:** Step gate only (height). Talisman auto-equips on
  interact; effect must be visible on next Step (e.g. slab glyph variant)
  so the reward is felt without UI. Exact effect = talisman design task,
  not invented here.
- **Enemies / NPC / props:** 1× Repeated light guard, lane away from
  plinth. Props: sunken urns overflowing compacted ash, inverted
  stalactite-arch reflections in ash surface (bg), dropped/hidden gold
  thing half-buried beside plinth (deniable).
- **Lighting / mood / colour:** Darkest optional; single gold glint on
  plinth. No hazard blue anywhere — ash is grey, not water.
- **Audio:** Ash hiss positional, muffled hub resonator above; talisman
  pickup = soft bell, not fanfare.
- **Secrets:** The room is the secret; no nested secret.
- **Entry / exit:** Down from R04 (Step) ⇄ Step back up to R04.
- **Greybox-life pass:** G2 talisman + guard + basin landmark; G4 ash-up
  slow + crack pulse faint; G6 entry frame shows plinth glint.
- **Assets:** K-WALL, K-PLAT, K-ENEMY (Repeated), cistern basin + plinth
  (unique), talisman icon/effect placeholder.

### R18 · Cell of the King Who Wasn't — optional, quest, template: Cell

- **Purpose:** Lore + health shard. A throne, tally marks, no king —
  even kings are miscounted here. Quiet room, no enemies. Target 60 s.
- **Dimensions:** 0.9 × 1.0 screens (~25×16u), single cell, throne-shaped
  alcove back wall.
- **Layout:**
  ```
        (throne alcove, crown of tally scratches)
                    ! health shard *
  < R06 (unsealed)     === dais
  ============‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
     cell bars, door counted open    no king
  ```
- **Platforms / parkour:** Flat + one dais step. Restraint is the design:
  after R05/R06 density, an empty throne reads loudly.
- **Puzzles / locks:** Door checks `KingCellUnsealed` only (Aurelian
  quest accepted). Health shard = permanent upgrade pickup, flag-guarded,
  never respawns.
- **Enemies / NPC / props:** None. Props: tilted stone throne (Gemini
  landmark, accepted), tally-scratch crown above it, a ledger page
  weighted by a stone — blank. No skeleton, no melted crown gore.
- **Lighting / mood / colour:** Single pale top-edge shaft on throne;
  shard gold glint. Crushing silence is a lighting choice too.
- **Audio:** Near-silence; distant counting stops at the door (positional
  cutoff — the uncounted are not counted here).
- **Secrets:** Widow turn-in line if visited before R21 (state line only).
- **Entry / exit:** From R06 sealed cell door ⇄ back to R06.
- **Greybox-life pass:** G2 shard + throne landmark + lore cluster
  (R24-style quiet allowed to bend G1, not G3/G4); G4 ash-up + shaft dust.
- **Assets:** K-WALL, K-PLAT, K-PROP, throne (unique), health shard pickup.

### R19 · Roost of Calcified Wings — optional, off R10, template: Span (perches)

- **Purpose:** Combat challenge, resource shard. Wings nesting in seal
  fragments — the barrier sheds pieces. Target 2 min.
- **Dimensions:** 1.3 × 1.2 screens (~36×19u), perch ledges over void,
  nest wall back.
- **Layout:**
  ```
        E Wing 3 (staggered)     nests in seal fragments
     --- perch ---    E Wing 2
  < R10 ===    E Wing 1        ! resource shard *  === perch
  =====‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
                    void / spike floor far below
  ```
- **Platforms / parkour:** Perches ≥2PH, gaps ≤0.80D (Step makes it
  comfortable; hard-jump entry ≤0.95D pre-Step). Every perch is a landing
  a dive lane crosses; recovery hovers hittable from perches. Fall =
  hazard rule to entry ash, not death.
- **Puzzles / locks:** None. Challenge is combat + footing combined.
- **Enemies / NPC / props:** 3× Calcified Wing, staggered triggers, never
  two diving simultaneously (D05). Resets on shrine rest. Props: nests of
  seal fragments + stone feathers, moulted calcified wing shells.
- **Lighting / mood / colour:** Rim light on perches, void below, shard
  glint far perch. White telegraphs against dark nest wall (G8).
- **Audio:** Layered ceramic chimes (one active telegraph at a time —
  mix law), nest rustle positional, no wind track.
- **Secrets:** Shard is the reward; no nested secret. No movement upgrade
  here (Gemini suggestion rejected — Step is the region's only ability).
- **Entry / exit:** From R10 mid-shaft niche ⇄ back to R10.
- **Greybox-life pass:** G2 challenge + shard + roost landmark; G10
  stagger verified, safe entry perch; G7 perch gaps ≤80% reach.
- **Assets:** K-WALL, K-PLAT, K-ENEMY (Wing ×3), nests/feathers,
  resource shard pickup.

### R20 · The Room That Repeats — optional, off R05, template: Arena (loop)

- **Purpose:** **Optional puzzle 3:** three identical doors, wrong door
  loops to entry — forever-torture made playable. Mural in R05 hints true
  door changes after each toll. Reward: flavour memory fragment +
  shortcut. Target 2 min.
- **Dimensions:** 1.0 × 1.0 screens (~28×16u), symmetric chamber, three
  doors back wall, entry left.
- **Layout:**
  ```
        [door]      [door]      [door]   identical, toll mark moves
     . weeping seal statues .      fragment voice stops on entry
  < R05        ! fragment (after true door) *
  ============‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
     wrong door → re-enter left, toll pitches down
  ```
- **Platforms / parkour:** Flat. Doors are interactables; wrong door
  fades to entry with toll sound, no damage, no enemy. True door is
  determined by toll-mark position (mural rule), changing after each
  wrong toll — learnable, never random, never auto-opening.
- **Puzzles / locks:** Door-loop primitive only. Fragment: counting voice
  that stops when you enter; no prompt, no accept/reject, flag
  `FragmentR20Seen` only — optional content carries no ending weight.
- **Enemies / NPC / props:** None. Props: three identical seal doors,
  duplicate weeping statues holding broken tablets, toll scratches that
  differ by one mark per loop (the tell).
- **Lighting / mood / colour:** Identical lighting per door (fairness);
  fragment gold only after true door. Sameness is the horror.
- **Audio:** Toll pitch drops per wrong loop (Gemini idea, accepted);
  counting voice stops on entry — silence as fragment.
- **Secrets:** Fragment + shortcut back to R05 walkway (skip re-crossing).
- **Entry / exit:** Low door from R05 → true door shortcut to R05;
  wrong doors loop inside. Exit always available via entry door.
- **Greybox-life pass:** G2 puzzle + fragment + landmark sameness;
  G4 statue dust + ash-up (motion breaks sameness only subtly);
  fairness test: mural rule alone solves in ≤3 loops.
- **Assets:** K-WALL, K-PLAT, 3 seal doors (shared asset, toll-mark
  decal variants), statues.

### R21 · Shrine of the Uncounted — optional, off R06, template: Cell (shrine)

- **Purpose:** NPC Toll-Keeper's Widow; lore + small turn-in (+50
  Recollection once, `WidowGiftGiven`); **no shop, no currency, no toll
  coin** — toll is a name, never a price. Target 90 s.
- **Dimensions:** 1.0 × 1.0 screens (~28×16u), candle shrine chamber,
  inverted-hood arch silhouette overhead.
- **Layout:**
  ```
        (inverted hood arch, hanging tally threads)
            ★-like candle shrine (not a checkpoint)
  < R06        N Widow tending flame *
  ============‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
     uncounted names, clay tags, no ledger
  ```
- **Platforms / parkour:** Flat, calm, safe. Shrine here is **not** a
  seal-shrine checkpoint (no rest/respawn) — visual language must differ:
  candles + clay tags vs cracked ring + light leak, so players never
  misread it as a checkpoint.
- **Puzzles / locks:** Turn-in checks R18 visited flag for one extra line;
  gift once ever, not a refill station. Cut-floor: if Widow NPC is cut,
  room becomes lore-only shrine, gift removed, no orphan references.
- **Enemies / NPC / props:** No enemies. Widow: warm candle light, human
  silhouette, face in shadow, no crack seams. Props: clay name-tags on
  threads (uncounted names), toll bell with no clapper, candle cluster.
- **Lighting / mood / colour:** Warmest optional room; gold candle pool,
  edges void. Warm + seamless = talkable rule holds.
- **Audio:** Shrine flame, thread sway, breath; no bell (clapper missing
  is audible by absence when she gestures).
- **Secrets:** Gift + lore; no nested secret.
- **Entry / exit:** Stair down from R06 ⇄ back to R06.
- **Greybox-life pass:** G2 NPC + shrine + lore tags; G4 candle flicker +
  thread sway; checkpoint-misread test in greyscale vs K-SHRINE.
- **Assets:** K-WALL, K-PLAT, K-NPC (Widow), candle shrine (unique,
  distinct from K-SHRINE), clay tags.

### R22 · High Gallery of Names — optional, Step off R12, template: Shaft (library)

- **Purpose:** Names wall: both NPC names for you carved by different
  hands at the same size, `[AURELIAN-NAME]` line unfinished — quest item
  (interact sets `AurelianNameFound`, with or without quest). Target 2 min.
- **Dimensions:** 1.1 × 1.8 screens (~31×29u) vertical gallery, name-slabs
  tiered up both walls, reading ledge top.
- **Layout:**
  ```
        ! names wall top: [JUDGE] / [HEALER] / [AURELIAN—]
     ---‾‾        E Wing (guard, staggered)
          ===‾‾   name-slabs, thousands, dust falling
     ---‾‾
  < R12 ===  (Step entry)    carved hands differ
  ```
- **Platforms / parkour:** Step climb, rises in Step band, rest ledge
  mid-gallery (ash, **not a checkpoint** — shrines are fixed five).
  Descent is safe drops to lower ledges.
- **Puzzles / locks:** Step gate + interact. Reading the wall is the verb;
  no item object. Both names same size, neither marked true (rule 3).
- **Enemies / NPC / props:** 1× Calcified Wing guarding upper tiers,
  staggered, dive lane crosses a rest ledge. Props: stone name-slabs,
  chisel marks in two hands, unfinished line with chisel left in stone.
- **Lighting / mood / colour:** Tiered pale top-edge light; interact
  point gold glint only at top. Dust of pulverised names in light shafts.
- **Audio:** Stone-page/chain positional creaks, Wing chime, faint
  scratching that stops when player looks (stops on interact).
- **Secrets:** Quest item is the reward; names themselves are lore.
- **Entry / exit:** Step branch from R12 ⇄ drop back to R12 span.
- **Greybox-life pass:** G2 climb + Wing + names landmark; G4 dust fall +
  ash-up; G7 Step rises ≤80% S; quest completes in both wing orders.
- **Assets:** K-WALL, K-PLAT, K-ENEMY (Wing), name-slab wall (unique
  hero dressing, placeholder names tagged `[LORE-TBD]`).

### R23 · Vault Beneath the Gate — optional, vault key, template: Cell (vault)

- **Purpose:** Locked room behind Aurelian quest key: talisman/health
  upgrade. What was locked under the lock? Never gates progress.
  Target 90 s.
- **Dimensions:** 1.0 × 1.0 screens (~28×16u), sunk vault below hub,
  shelving walls, plinth centre-right.
- **Layout:**
  ```
        [vault door, keyhole glyph]  shelves: unfiled things
  < R04 vault door    E Seal-Bearer guard    ! upgrade *
  ============‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
     counting could not file this    slab-stun available
  ```
- **Platforms / parkour:** Flat vault floor, one low slab to plinth.
  No timed gates, no hazard toggles, no trap lock-in (Gemini suggestions
  rejected — locked rooms reward, they do not punish entry).
- **Puzzles / locks:** Door checks `VaultKeyHeld` only. Upgrade pickup
  flag-guarded, never respawns. Exact upgrade (talisman vs health) =
  systems task; interior supports either plinth read.
- **Enemies / NPC / props:** 1× Seal-Bearer guard with circling room;
  slab-stun reward for Step owners. Props: shelves of unfiled objects
  (blank tags, uncounted urns), ledger with pages glued shut.
- **Lighting / mood / colour:** Cold vault slate, plinth gold glint,
  door seam gold once key held (lock language consistent with R04).
- **Audio:** Vault door groan, Bearer telegraph, muffled hub above.
- **Secrets:** Upgrade is the reward; room itself was R04's visible secret.
- **Entry / exit:** Vault door in R04 ⇄ back to R04. Door stays open.
- **Greybox-life pass:** G2 guard + upgrade + vault landmark; G10 safe
  entry tile inside door; G6 entry frame shows guard + plinth glint.
- **Assets:** K-WALL, K-PLAT, K-PROP, K-ENEMY (Seal-Bearer), vault door
  (shared with R04), upgrade plinth/pickup.

### R24 · The Outer Dark — optional secret, off R14, template: Vista (exception)

- **Purpose:** Vista: nine circles stacked **above** in darkness, ring
  over ring, nothing looks back. Pure mystery, no exit beyond return,
  no reward. The ascent is real, and long. Target 30–60 s, voluntary.
- **Dimensions:** 0.8 × 1.0 screens (~22×16u) ledge + vast bg void.
  **Single named exception to density rules** — emptiness is its beat.
- **Layout:**
  ```
        ○ ○ ○  circles stacked above, ring over ring
       ○       ○   faint, cold, no gold promise
            ? secret crack entry
  < R14 === ledge ‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾
                    void, ash falling up past ledge
  ```
- **Platforms / parkour:** Short ledge, one step to vista point. No
  hazards, no jumps. Return through crack to R14 climb.
- **Puzzles / locks:** Secret crack entry only (darker + one glint in
  R14). No interactable, no collectible, no spyglass prop.
- **Enemies / NPC / props:** None. No props — a prop would explain it.
- **Lighting / mood / colour:** Almost pure `#05070C`; circles faint
  slate rings, each higher ring one step warmer/lighter (ascent rule
  preview), no gold star, no Heaven vision (rule 9).
- **Audio:** Drone drops out; near-total silence, one distant chain,
  ash hiss. Voice does **not** sing here — up is not promised good.
- **Secrets:** The room is the secret. Cut first if slipping (cut floor).
- **Entry / exit:** Secret crack from R14 ⇄ back to R14. No onward exit.
- **Greybox-life pass:** Exempt G1/G2 by design; still passes G3 (ledge /
  void / rings), G8 (ledge edge readable), G11 (one glint in R14).
  Farouk verdict: vista lands as mystery, not as empty-room relapse —
  if it reads as relapse, cut it (it is first on the cut list).
- **Assets:** K-WALL (void variant), K-PLAT (ledge), stacked-rings bg
  (unique), K-FX ash-up.

---

## 9. Key-rooms mockup briefs (summary; full briefs in companion file)

Mockups are **mood/composition reference only** — generated images drift
and are never production frames or geometry authority. Each brief: 16:9,
side-on gameplay camera, player 8–12% of frame height, palette §1.3,
greyscale-readable. Full prompts, composition, do/don't lists, and
acceptance checks: `First-Breach-Key-Rooms-Mockup-Briefs.md`.

| # | Room | Why this room | Composition in one line |
|---|---|---|---|
| 9.1 | R04 Threshold of Listening | Hub lock-readability is the region's contract (S3) | Central shrine dais + gold pool, inverted arches, wing doors L/R with distinct silhouettes, high ledge upper-right in crack light, vault door below, great crack shaft centre-back |
| 9.2 | R08 Chamber of the First Verse | Memory choice tone; quiet-room contrast | Single gold verse-light centre, red pilgrim small before it, edges to void, drop shaft right with rising light |
| 9.3 | R11 Trial of the Empty Step | Ability-gain readability; Guardian scale | Arena left with top-heavy Guardian, practice pit right with glyph slab mid-air, gold pool under slab, exit ledge high right |
| 9.4 | R14 Ascent of the Barrier | Exam density without clutter; Slab-Weight read | Barrier-face wall, trench span low, plate+gate mid with slab dropping, climb slabs + Wing high, secret crack dark with one glint |
| 9.5 | R16 The Breach Itself | Boss identity; first light | Keeper fused in great crack centre-right, seal-disc face, chain anchors both walls, islands over spike gaps, 3 gold core seals at heights, red pilgrim small left |

Rejected Gemini mockup notes: red accents on Keeper (red = player),
hazard-blue mechanical highlights in R14 (blue = hazard only), floating
slab as R11 landmark before Step is earned (slab is player's, not scenery).

## 10. Asset summary — what interiors need, in build order

**P0 greybox-feel (before/with first room builds):** K-WALL silhouettes +
crack decals, K-PLAT top-edge material + one-way slab + spikes, K-FX
ash-up/fog/crack pulse, K-SHRINE + gate blockouts, Cracked Pilgrim
placeholder, 3 enemy silhouettes + Guardian variant, Keeper blockout,
glyph slab, prompt plaques, HUD placeholder. Room-unique P0 blockouts:
broken chain (R01), wing doors + vault door (R04), giant ledger (R06),
sealed-mouth door + bells (R07), verse-light (R08), molar pillars (R09),
witness statues + gate (R13), pressure plate (R14), throne (R18),
candle shrine (R21), name wall (R22), stacked rings (R24).

**P1 Phase 5 slice art:** full player/enemy/boss/NPC animation (D07 §3.5
counts), tileset, 3 parallax layers per template, prop set, VFX, UI set,
ambience + SFX final mix. **P2 later:** per-circle palettes, weapon
trails, talisman icons, memory-state variants, key art.

Ownership unchanged: AI implementer wires Unity from prompts; Marid
generates concept/mockup reference; artist later for final art; Farouk's
play verdict is the QA gate. No final-art spend before placeholder fun.

## 11. Build-order implications (for FB-D08, not a build instruction)

1. Test Room: measure J/D/S, build Beatific Step, lock reachability
   numbers — before R09+ geometry.
2. Act I R01–R04 (hub S3 screenshot test before dressing).
3. One wing complete (either order in build; West exercises puzzle/NPC/
   memory, East exercises Step) → hub-return G12 check.
4. Other wing → R13 gate S2 test both-key refusal/opening.
5. R14–R16 (seal heights locked only after S measured).
6. Optionals R17–R24 in cut-floor reverse order (most valuable first:
   R22/R23 quest chain, R17 talisman, R18/R21 lore, R19/R20/R24 last).
Each room task carries its §4–8 entry + G1–G12 checklist as acceptance.

## 12. Acceptance — this document is done when

- [ ] Farouk approves interiors as build basis, or amends named rooms.
- [ ] Every room meets size/density band; no >4 s empty stretch (R24
      excepted); greyscale 2 s test passes per room screenshot.
- [ ] S1–S8 invariants (D02) hold in greybox, both wing orders.
- [ ] J/D/S measured; all required jumps inside G7; Step gates impossible
      pre-Step, comfortable post-Step; boss seals ≤0.90S from islands.
- [ ] Enemy/NPC/puzzle placements match D05/D06 exactly; no new mechanic
      crept in via dressing (check §2 rejected list).
- [ ] Palette law holds in hub + one wing room + boss screenshots.
- [ ] Farouk play verdict per wing + boss: alive, not empty — walking,
      look, and nothing-to-do all checked. Reviewer approval alone does
      not close any room.

## 13. Open decisions for Farouk (only these)

1. Approve all-24 interiors as build basis, or amend which rooms?
   (Room count 24 + 19 cut floor already settled; this asks about
   interiors, not count.)
2. R09 secret glint: Recollection mote cluster (+20 once) as proposed,
   or cut the glint entirely? (No fake hints — either reward or nothing.)
3. Mockup generation: generate the 5 key-room mockups from the companion
   briefs now as mood reference, or wait until greybox screenshots exist
   to paint over? (Marid recommendation: R04 + R16 now — hub and boss
   carry the region's identity; R08/R11/R14 after greybox.)

Everything else above follows settled canon and D02–D07; approving this
document approves interiors only — coding still waits for FB-D08 and
Farouk's approval of the whole plan.
