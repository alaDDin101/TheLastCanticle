# First Breach — Complete First Region Plan

Status: PLANNING PHASE — no coding until Farouk approves this plan.
Approved pivot by Farouk 2026-12-25 (major pivot). Name: **First Breach** (أول خرق).
This document integrates: design assignment 15 (region structure, Gemini + Marid
synthesis), design assignment 16 (player/art/audio, Gemini + Marid), and the
First Breach Linear restructure proposal (2026-12-25). Where sources conflict,
this plan resolves it and flags the resolution in §13 Decisions for Farouk.
Companion map: `First-Breach-Map.md` in this folder.

Roles (settled 2026-12-24): Farouk = Product Owner + QA + developer (scope,
acceptance, final quality call; his play verdict outranks reviewer approval).
Marid = project manager/organizer + co-designer. Gemini = designer/reviewer.
Proposals are not decisions until Farouk approves them.

---

## 1. Lore pivot (Farouk, 2026-12-25)

- Player wakes at the **deepest, darkest point of Hell** — not the entrance.
  The old descent-from-the-shore opening is gone.
- Some souls are tortured **forever**; some are **not tortured forever**.
  That difference is the central mystery of the region (and the game).
- **First Breach is the barrier at the edge of eternity**: the seal/wall that
  prevents escape from eternal torment. The whole region *is* that wall —
  you climb it, learn why some souls are chained to it forever and some are
  not, and break through it upward. The first light in the game is the crack
  you make.
- Escaping First Breach **begins the salvation journey: ascent** through the
  9 circles (replacing the old descent structure). Each circle above is one
  step warmer/lighter; First Breach is the darkest the game ever gets.
- Player saves **his own soul only** (Farouk's premise, 2026-12-23 — never
  absolving/saving other souls). Historical persons in Hell are NPCs to talk
  with: quests/wishes, rewards, goods, possibly abilities.
- **Ambiguity/amnesia central:** player remembers nothing, wakes lost,
  NPCs give conflicting names/pasts, memories can be accepted or rejected,
  ending need not confirm real Hell vs self-made loop. 3 endings from
  memories accepted/rejected/unfound (settled 2026-12-24).
- Dante's *Inferno* is the base; names/lore are original. Hollow Knight /
  Silksong are quality bar and genre inspiration only (Farouk, 2026-12-22) —
  different lore, story, abilities, and feel.
- **The Sighing Shore is superseded as first region.** Built R01–R03 rooms
  may be discarded or reused as geometry only (decision §13.5); its
  grey-green aqueduct mood/palette may return as a higher circle later.
- Region target: **~45 minutes first playthrough**, a complete region with
  boss at the end, non-linear, puzzles, locked rooms, platforming/parkour,
  mystery. This is the Phase One slice, replacing the 14-room Sighing Shore
  slice; the full-game staged ambition (~500 rooms, 9 circles × 3–4
  sub-areas, 4–7 years part-time, gates + cut rule) is unchanged in shape,
  but the journey through it is now ascent, not descent.

### Region identity in one line
You wake at the bottom of everything, inside the wall that was built so
nothing ever leaves — and the first light in the game is the crack you make.

### Questions opened / answered
Opened: Who broke your chain? Why are some souls unchained? Which name is
yours? Is the barrier keeping souls in — or keeping something out?
Answered by region's end: only that escape is possible. That is the hook
into the ascent.

## 2. What already exists (verified 2026-12-25)

- Repo `alaDDin101/TheLastCanticle` (public), `main` = `90dc78e`.
- Done foundations [01]–[14]: movement/jump feel, attack, health/damage/
  death, heal+resource placeholder, greybox HUD, camera, hazards
  (spikes/pit = 1 damage + return to last safe ground), room transitions
  (single scene with room areas, instant cut + camera snap).
- **PR #10** (`task/15-greybox-life`, head `cc8fc49`) is open and **must not
  be merged as-is** — the pivot supersedes it. Farouk's QA verdict on the
  life pass was still "empty" (walking, look, nothing to do). Keep PR #10 /
  branch as reference and geometry/code salvage only; close unmerged or
  cherry-pick salvage only after Farouk's disposition decision (FB-D00,
  §11). Its ambient-volume blocker is moot unless salvage is chosen.
- Designed, not built: **Beatific Step** (double jump spawning a glyph slab
  mid-air; droppable on an enemy to stun), **Litany** heal (resource =
  Recollection; hold to chant while slow-walking, gradual consumption,
  interrupt loses only spent portion), weapons (4, starter **Scourge**,
  checkpoint-only swap, never gate traversal) and downside talismans
  (20–24, slots 2→4). Placeholder heal remains built until Litany's
  follow-up is scheduled; the region must work with either.
- Linear today: 44 numbered tasks [01]–[44] (+ THE-1 onboarding); [01]–[14]
  Done, [15] THE-13 In Progress (QA never passed), rest Backlog. Restructure
  proposal in §11 — no Linear edits until Farouk approves.

## 3. Gameplay loop

**Explore a wing → hit a lock you can read → learn the rule of this place
from a soul → earn a verse/ability → reopen the hub differently → climb
higher on the barrier.**

- Minute loop: parkour/combat room → small mystery beat (chained vs
  unchained soul) → reward (shortcut, lore, shard, progress) → return to
  hub changed.
- Region loop repeats twice (two wings, any order), then a remix ascent
  and the boss. You always end a wing higher than you started it — ascent
  is felt before the boss.
- Settled rules kept: required puzzles never depend on optional items;
  weapons never gate traversal; memory accept/reject never locks gear or
  stats; hazards cost 1 HP, never instant death; abilities earned by
  quest/boss, not bought.

## 4. Structure — 24 rooms, 16 critical / 8 optional

Deliberately more critical-heavy than the full-game ~35% critical / ~65%
optional target: region 1 must teach movement, combat, heal, ability,
puzzle, memory, and boss. Optional rooms carry ~1/3 of first-play time;
later regions flip toward 65% optional.
Shape: a vertical spine (the barrier) with a hub at its foot and two wings
left/right that both loop back to the hub from above. Full graph, ASCII
map, gates, and shortcuts: `First-Breach-Map.md`.

### Act I — Waking (critical, linear teaching, ~6 min)
| # | Room | Teaches / beat |
|---|---|---|
| R01 | The Pit of First Waking | Wake chained, chain already broken (who broke it?). Run/jump prompts before obstacles. |
| R02 | Gallery of Repeated Falls | Jump + spikes/pit. Background: souls fall, reset, fall — forever. |
| R03 | The Unchained Stair | First enemy (The Repeated), attack. An unchained soul walks past, ignores you, exits up — first mystery, no explanation. |
| R04 | Threshold of Listening | HUB. Checkpoint seal-shrine, heal tutorial, two wing doors + unreachable high ledge + locked vault door below. All three locks visible on first visit. The great crack/light shaft visible in background. |

### Act II — Two wings, ANY ORDER (non-linear core, ~18 min)
West wing — the Verse (puzzle/NPC/memory):
| # | Room | Content |
|---|---|---|
| R05 | Cells of the Counted | Seal-Bearer intro. Cells of chained souls counting aloud, forever. |
| R06 | The Ledger Without Names | NPC 1 Aurelian the Counter; conflicting-name beat #1; optional quest given. |
| R07 | Vault of Sealed Mouths | REQUIRED puzzle 1: Three Seals (§6). |
| R08 | Chamber of the First Verse | MEMORY 1 + accept/reject. Reward: **First Verse** (key to boss gate). Shortcut drop back to R04. |

East wing — the Step (parkour/combat/ability):
| # | Room | Content |
|---|---|---|
| R09 | Span of Broken Teeth | Parkour escalation: chained platforms over spike trench; Calcified Wing intro. |
| R10 | The Hanging Road | Vertical climb on hanging chain-platforms; air-attack clears wings; heal-under-pressure moment. |
| R11 | Trial of the Empty Step | Verse Guardian mini-encounter (elite Seal-Bearer variant, reuses AI) → earn **Beatific Step**. Safe practice pit in same room. |
| R12 | Ledge of Returning | Step tutorial gauntlet back toward hub; land on R04's unreachable high ledge — hub reopened. Shortcut opened. |

Order freedom is real: Verse-first players solve the puzzle without Step;
Step-first players reach 2 optional rooms early and can stun in R07 but
cannot skip it. Neither wing needs the other. No softlock: every wing exit
is a one-way drop or shortcut to hub; death respawns at R04 shrine or the
wing-mid checkpoint (§10).

### Act III — Ascent + boss (critical, ~12 min)
| # | Room | Content |
|---|---|---|
| R13 | Gate of Two Witnesses | Locked boss gate: needs First Verse (chant) AND Step to reach its seal. Checkpoint; chain-lift shortcut to R04 after first opening. |
| R14 | Ascent of the Barrier | Remix: Step parkour + REQUIRED puzzle 2 (Slab-Weight) + all 3 enemy types, sparse. |
| R15 | Antechamber of Eternity | Last checkpoint. NPC 2 Mira of the Unchained; conflicting-name beat #2; boss warning in lore, not UI. |
| R16 | The Breach Itself | BOSS arena inside the barrier. Victory = crack of light, exit UP into the Circle 1 ascent. Region stays revisitable. |

### Optional (8 rooms, ~9 min if explored)
| # | Room | Gate | Reward |
|---|---|---|---|
| R17 | Cistern of Ash (below hub) | Step | Auto-equip talisman taste (settled plan: visible Step effect, no equip UI) |
| R18 | Cell of the King Who Wasn't | Aurelian quest | Lore + health shard |
| R19 | Roost of Calcified Wings | From R10, Step or hard jump | Combat challenge, resource shard |
| R20 | The Room That Repeats | From R05 | OPTIONAL puzzle 3; minor memory fragment (flavor, no accept/reject) |
| R21 | Shrine of the Uncounted | From R06 | NPC 3 (Toll-Keeper's Widow), lore/quest turn-in; shop parked (no currency system yet) |
| R22 | High Gallery of Names | Step, from R12 | Names wall incl. both names NPCs called you; Aurelian quest item |
| R23 | Vault Beneath the Gate | Key from Aurelian quest | Locked room: talisman/health upgrade |
| R24 | The Outer Dark | Secret crack in R14 | Vista: circles stacked above in darkness; pure mystery, no exit |

## 5. Locks, keys, ability placement

- **Beatific Step** at R11 (mid-region, ~55% through critical path):
  earned from the Verse Guardian, taught in-room, tested on the walk back
  (R12), then required at R13/R14/boss phase 2. Reopens: hub high ledge,
  R17/R19/R22 optional, boss core seals. Cap: **one slab at a time**; slab
  breaks after stepping off / short timer — no infinite vertical stacking
  (stacking would delete all parkour design). Slab dropped on an enemy
  stuns it (settled). Build/test Step in the Test Room before locking
  R14/boss geometry.
- **First Verse** at R08 = key item, not an ability. Opens R13 together
  with Step. The two-key gate makes both wings mandatory but order-free —
  non-linear without sequence-break risk.
- **Vault key** (R23) from the optional Aurelian quest only; the locked
  room never gates progress. R04's locked vault door is this same lock
  seen early (lock shown before its key exists — §10 rule).
- Future-ability teases: at most 1–2 (e.g. Dirge bone pillars / Stigma
  rings, settled shortlist), never required in this region.

## 6. Puzzles (existing systems only — no new mechanics)

1. **Three Seals (R07, required):** three seal-bells on the vault door;
   chained souls in R05/R06 repeat gestures/sounds in an order
   (environmental clue, also carved on the R07 wall for fairness). Strike
   bells with melee in order; wrong order resets with a toll sound, no
   damage. Teaches: observe souls = learn the rules of Hell. ~2 min.
2. **Slab-Weight (R14, required, after Step is earned):** pressure plate
   across a spike gap; jump, spawn slab above plate, let it drop onto it,
   gate opens while plate is held; cross before slab crumbles. Teaches
   the slab as a physical object; sets up boss phase 2.
3. **The Room That Repeats (R20, optional):** three identical doors; wrong
   door loops you to the room entry (forever-torture made playable); mural
   in R05 hints the true door changes after each toll. Reward: fragment +
   shortcut. Cheap: one room, three doors.

No new mechanics invented for this region: no wall-jump, crouch, edge-grab,
crumbling tiles, or moving pistons (all parked as later possibilities).
Puzzle primitives stay reusable: melee-struck bells, slab-as-weight,
door-loop. NPC quests may be puzzle quests (settled), but no required
puzzle depends on an optional item or quest.

## 7. Parkour beats (escalation, existing moves only)

R02 single jumps over pits → R09 chained platforms + aerial enemy over
spikes → R10 vertical climb, air-attack clears the path → R12 first Step
chains over a safe floor → R14 Step over spike trench + Slab-Weight +
enemy pressure (the exam) → boss phase 2 Step to reach core seals.
Every hard jump has a checkpoint or safe-ground return before it; hazards
cost 1 HP, never instant death (settled hazard rule). Compact rooms with
prompts before obstacles (lesson from PR #9: oversized/flat/empty rooms
and an unreachable ledge failed Farouk's QA — proportions, density, and
reachability are acceptance criteria, not polish).

## 8. Enemies, NPCs, memory, boss

### Enemies (3 types + 1 elite variant — buildable)
Theme split readable in silhouette: chained/repeating = forever;
shielded wardens = the barrier's servants; winged/unchained = not
forever, and dangerous anyway. Visual language (§9): black crust bodies,
white crack seams, no red, no faces; telegraph = seams flare + body
stills ~0.3s before strike; death = crumble to ash + one gold Recollection
mote to the player.
- **The Repeated** (forever souls; low/wide horizontal silhouette): walks
  one fixed path, turns at walls, only lunges if you stand in its loop.
  Teaches attack; theme: torture = repetition. R03, R05, R14.
- **Seal-Bearer** (wardens of the barrier; top-heavy block silhouette):
  stone tablet shield blocks frontal melee; slow overhead slam → punish
  window; slab-drop stuns it. R05 intro, R13/R14. Elite variant = **Verse
  Guardian** at R11 (same AI, more HP, one extra slam combo) — earns
  Beatific Step.
- **Calcified Wing** (unchained things; vertical teardrop silhouette):
  hovers, telegraphed dive; air-attack or slab stun; placed over gaps to
  force jump timing, never alone over safe ground. R09+.

### NPCs (conflicting names, quests, no shop yet)
- **Aurelian the Counter (R06):** historical-flavor auditor who still
  counts the damned; his ledger has every name except yours. Calls you by
  a judge's name, claims you condemned thousands. Optional quest: find his
  own name on the High Gallery wall (R22, needs Step) → he gives the vault
  key (R23). No drop-grinding.
- **Mira of the Unchained (R15):** not chained, not tortured, will not say
  why. Calls you a different name — a healer/child, contradicting
  Aurelian. Comments on Litany (heal = remembering, not soul-fuel).
  Warns: "The Keeper does not guard the gate. The Keeper IS the gate."
  No quest; pure mystery + boss prep. One of her lines changes with the
  Memory 1 choice.
- **The Toll-Keeper's Widow (R21, optional):** lore + quest turn-in; shop
  parked until a currency system exists — do not invent an economy for
  region 1. NPC visual: warm candle light, human silhouette, clearly not
  an enemy (no crack seams, face in shadow).

### Memory 1 (R08)
Fragment, deliberately incomplete: hands signing something, a bell, a name
half-heard. It must **not** confirm guilt or identity in minute 15 —
ambiguity is the design. Accept/reject prompt with **no stat buff either
way** (endings come from memories; gear/stats never locked by the choice).
The choice changes one line from Mira and the crack's colour at the
breach — felt, not statted. Minor fragment in R20 is flavour only, no
accept/reject.

### Boss — The Keeper of the Last Seal (R16)
Concept: not a monster guarding the barrier — a soul fused **into** it,
the first who tried to leave, made into the lock. Beating it proves "not
forever" exists, and asks whether the Keeper chose this or was chosen.
Visual: huge seal-keeper fused into the great crack — torso of broken
rings, chain arms anchored to arena walls, no head, a seal disc where the
face should be.
- **Phase 1 (grounded):** chain sweeps along the floor (jump), overhead
  chain slam (telegraphed, sticks in floor = punish window), tablet-shield
  front (Seal-Bearer rules scaled up — the player already knows this
  language). No summons, no tracking projectiles (scope + fairness).
- **Phase 2 (barrier cracks at 50%):** Keeper tears partly free, seal disc
  cracks, light floods in; three core seals exposed at heights reachable
  only by Beatific Step (Slab-Weight lesson pays off); chain sweeps
  alternate low/high; arena floor cracks into spike gaps with safe
  islands. Destroying seals = destroying the lock, not just draining HP.
- **Victory:** the Keeper doesn't die — it lets go / breaks open. Barrier
  splits upward, first light, chained souls keep repeating, unchained
  souls walk toward the crack — and stop, watching you. You ascend alone.
  Exit up through the ceiling of Hell into the next circle; region stays
  revisitable. Checkpoint at R15; retry run <30s.
- Note: Beatific Step is earned at R11 (Verse Guardian), **not** from this
  boss — the boss reward is the breach itself (ascent). This resolves a
  conflict with an early art-doc line; flagged in §13.

## 9. Player, art, audio direction

### Art thesis (one sentence)
**A small solid-red pilgrim climbing out of a black sealed floor that is
cracking with pale light.** Player = warm, solid, human, remembered.
Hell = cold, black, cracked, sealed. If it is red and solid it is you; if
it is black and cracked it is the barrier trying to keep you; if it glows
pale-gold it is a way up / a memory / mercy.

### Player — the Cracked Pilgrim (recommended; Farouk picks, §13)
Placeholder verdict: **keep the robe, change the face.** Keep: torn crimson
hooded mantle, rope belt, dark boots, pale hands, spiked Scourge trailing
behind the run, small stature vs architecture, hunched-forward escape lean.
Change: the smooth pale oval mask + single eye slit is the most Hollow
Knight/Hornet-adjacent element we own and reads "insect/porcelain doll",
not "pilgrim who forgot himself".
- **A. The Cracked Pilgrim (recommended):** ash-grey linen shroud wrap
  under the red hood; one vertical black crack seam down the wrap where
  the face should be, slightly off-centre, one dark eye-hole beside it.
  Faint pale light leaks from the seam only during Litany/memory beats
  (shader/particle, not frames). The barrier's crack is also in him — is
  he escaping Hell, or is he the breach? Cheap: simple shapes, no face
  animation ever.
- **B. Iron Visor:** dark iron helm, jagged vertical slit, faint gold
  glow. Fastest to animate but stiff; reads knight/soldier, loses pilgrim
  softness.
- **C. Bound Ash, cape-less:** crimson ritual bandages, wire-bound
  forearms. Cheapest cloth, but loses the red-mantle silhouette and the
  Dante red-robe echo.
- Silhouette spec (A): ~3.5 heads tall; hood peak flops backward
  (direction cue); mantle hem asymmetric, torn-page points, faint glyph
  marks; one full sleeve, other forearm bare pale with rope wraps; rope
  belt with 3 knots + one broken chain link (escaped prisoner, not
  equipped hero); no armour/sword/backpack/horns/wings; pale ash hands,
  slightly too-long fingers. 32px test: red triangle + pale wrapped head
  + black crack line + whip tail curve must survive shrinking.
- Memory-state tell (later, parked until memory system exists): accepted
  memories add a stitched red thread across the seam per circle; rejected
  widens/glows the seam. Ending readable on the body, zero UI. Not Phase
  One.

### The Scourge (starter weapon visual)
Short wooden handle, braided dark leather thong, 3 knotted tails with iron
barbs. Idle/run: trails on ground behind. Attack: thin dark whip arc +
pale motion smear only at the tip (sweet-spot readability), crack flash
1 frame — no glowing energy blade, no nail-like slash crescent (copy
tell). Hit feedback: enemy seams flare white, stone-chip burst, brief
hitstop, fading scratch-line 0.15s. Future weapons share the swing
skeleton (settled); weapons never gate traversal.

### Animation set (Phase One complete, ~110–130 final frames)
Design for key poses + code (squash/stretch, rotation, cloth-tip sway),
12 fps feel, held poses; placeholder may ship at half counts. Wake-up 10,
idle 6 loop, idle-look/interact 4, run 8 loop, turn/skid 3, jump
rise/apex/fall 3+2+3, land 3, attack ground 6, attack air 6, hurt 4
(white-silhouette blink, not transparency), death 10 (kneel, ash dissolve
upward), checkpoint rest 8, Litany slow-walk chant 8 loop (must read
while moving), Beatific Step 4 + slab, memory accept/reject 6+6.
Conditional (decide before art, §13): attack up/down 5+5 only if
directional attack is approved; push/pull and ledge-climb only if those
mechanics are approved — do not animate speculatively. Placeholder sheets
in `files/art-placeholder/` are pose reference only (inconsistent
proportions, no alpha — not production frames).

### Environment direction
- The floor of Hell is a **seal**: black crust/lake of fused stone and
  frozen ash, ringed by broken concentric seal-rings (Dante's circles seen
  from underneath). Architecture is **inverted** — arches, stairs,
  doorways hang from above / buried upside-down; this place was built to
  keep things down, not to be lived in. One huge vertical barrier wall
  always visible in background layers; chains run **up** into darkness.
- **Crack motif everywhere:** floor, walls, enemy bodies, player's face
  wrap, UI frames, map. Cracks widen toward the exit (guidance without
  arrows); ash drifts **upward** near cracks (wrong gravity = escape
  pull). The great crack in the hub background, light shaft upward, is
  the game's compass: up is salvation. Cold, still, silent — no
  fire/lava cliché at the bottom; torture here is repetition, not flames.
- Materials: black glassy crust, matte ash drifts (safe-ground read),
  rusted chain, bone-white tally scratches/handprints (others tried; no
  gore), frozen silhouettes embedded in seal walls (background only —
  statues? souls?).
- Checkpoint = **seal-shrine** (cracked stone ring/altar leaking light;
  kneel to rest — not a bench). Shortcut = chain lift / counterweight
  going up. Gate to next circle = broken seal door overhead; the old
  drawbridge leaf rethemes as a seal slab that cracks open.
- Rooms teach by light: tutorial path follows crack light;
  optional/secret branches darker with one gold glint; boss arena = seal
  ring fully lit.

### Palette + readability (non-negotiable in the darkest region)
| Role | Colour | Hex (start point) |
|---|---|---|
| Barrier void / deepest bg | blue-black | `#05070C` |
| Background architecture | charcoal blue-grey | `#141A24` |
| Midground stone | desaturated slate | `#2A3342` |
| Platform stone / top edge | slate + ash pale | `#3D4A5C` / `#9FB2C4` |
| Crack light / memory / mercy | pale gold-white | `#F2DFA7`, core `#FFF6DC` |
| Player mantle | deep crimson | `#8E1F2F` / `#C33B4A` / `#4A0F1B` |
| Player wrap / hands | ash linen | `#CFC8B8` |
| Rope / leather / wood | umber | `#6B4A2F` |
| Hazard crystal | cold white-blue | `#BFE3FF` |
| Enemy body | black crust + white seams | `#0B0E14` |
| UI parchment / iron | bone / dark iron | `#D8CDB4` / `#1C2129` |

Rules: value ladder background darkest → architecture → platforms (lit
top edge) → player/enemies brightest; never pure black on the gameplay
layer. Red mantle is the only saturated warm mass. Platform tops get a
consistent pale edge; one-way platforms = thinner broken seal slabs with
glyph underside. Hazard colour (cold white-blue + glint) is reserved —
nothing decorative uses it, nothing hazardous is red or gold. Gold/pale
= interactable/memory/checkpoint/way up, never enemy attacks (telegraphs
flare white). Fog/ash never crosses the gameplay plane at player height
in combat rooms; foreground silhouettes frame edges only. Test:
screenshot → greyscale → player, exits, hazards, enemies findable in
2 seconds; fail = fix values before adding detail. Ascent rule: each
circle above warms/lightens one step; the Sighing Shore grey-green
palette may return higher up.

### Salvage vs discard from Sighing Shore work
Salvage/retheme: hanging chains (anchored above, pulling up), glyph motif
(Step slab + seal script), wet-stone platforms (darkened to slate),
drawbridge leaf (seal slab), bell/urn props (frozen offerings),
grey-green fog palette (higher circle). Discard for First Breach: open
sky/water/lake brightness, moss/green, upright aqueduct (inverted/buried
only). The approved Sighing Shore mood image stays a higher-circle
reference, not this region.

### UI / HUD
Diegetic, minimal, crack motif: thin iron/bone frames with one crack
line; no mask icons, no ornate gothic flourishes. Health (5): five small
candle/verse flames top-left (final identity; greybox hearts stay until
Phase 5). Recollection: horizontal script line filling with glyphs;
Litany cost segment pulses gold when affordable. Ability icons: single
glyph in cracked ring, on gain + pause only, no permanent ability bar.
Memory prompt: full-screen dim, one line, Accept (stitch-thread icon) /
Reject (widen-crack icon) — the only UI that stops the game. Map:
concentric rings with crack path; unexplored black, explored slate,
current red dot. Chiselled serif titles, clean readable body font; never
faux-medieval blackletter for body text.

### Audio
**Silence is the base:** deep sub drone, stone-stress creaks, distant
chain; airless. Music = single distant wordless human voice, only near
cracks/memories/checkpoints. Ascent motif: each circle adds one
instrument/voice harmony and the pitch centre rises; First Breach = one
voice, lowest — salvation you can hear coming. SFX: dry Scourge crack,
stone chips, ash vs crust footsteps, Step slab = stone stamp + faint
choir note, Litany = player hums 3 notes (pitch wavers when hurt),
memory = reversed whisper + single piano/bell note, boss = chains + seal
groan, no roars. No voice acting (settled); NPC = text + breath/chain
foley. Placeholder: free/library SFX + generated ambience, mixed low.

### Asset priorities + ownership
- **P0 (greybox feel):** crack-light decals, seal-ring bg silhouette,
  inverted-arch silhouettes, platform top-edge material, upward ash
  particles, shrine + seal-gate blockouts, red-robe placeholder sprite,
  3 enemy greybox silhouettes, boss blockout, HUD flame placeholder.
- **P1 (Phase 5 slice art):** full player/enemy/boss animation, tileset,
  3 parallax layers, props, VFX, UI set, title/pause/map, ambience+SFX.
- **P2 (later):** per-circle palettes/tilesets, 4 weapon trails, 20–24
  talisman icons, 18–27 NPC silhouettes, memory-state player variants,
  key art.
- Ownership: AI implementer wires Unity (slicing/rigging placeholders,
  Animator, materials, lights, parallax, particles, HUD, audio mixer) and
  cannot judge feel — Farouk's play report is the QA gate. Marid generates
  concept/mood/sheets as reference or placeholder only (generated sheets
  drift; usable in-game only after cleanup + Farouk approval). Artist
  later (Phase 5+, Farouk's budget call) for final animation/tileset/key
  art; the game must be fun in placeholder before that spend.

### Copy-risk check
Mask→wrap+crack removes the Hollow Knight/Hornet thumbnail read; red robe
alone is Dante/pilgrim. Whip + glyph slab + chant heal + ascent from a
sealed floor are ours. Avoid: white oval mask, nail slash crescent, soul
vessel, bench, stag, black-and-white insect enemies, ornate gothic UI,
soul-currency drops from enemies in this region.

## 10. Pacing — 45 minutes first playthrough

| Time | Beat |
|---|---|
| 0–6 min | Wake, move, fight, hub; three locks seen |
| 6–15 | Wing 1 (either): NPC or parkour; first optional detour likely |
| 15–24 | Wing 2; Step or Verse earned second; hub visibly changed |
| 24–30 | Optional sweep with Step (talisman, gallery, vault) or push on |
| 30–36 | Gate of Two Witnesses, ascent remix, Slab-Weight puzzle |
| 36–45 | Mira, boss (expect 2–4 attempts), breach, ascent begins |

Anti-frustration: hub-centric loops (never >3 rooms from hub without a
shortcut); checkpoints at hub + each wing mid + R13 + R15; death loses
only position (resource resets per current rules); every lock shown
before its key exists; navigation by the barrier wall — "wall on my right
= going up"; crack light widens toward progress. Greybox-life standard
applies from day one: measurable density/motion/audio/camera-scale
criteria in every room task (the "empty rooms" lesson as acceptance
numbers, not vibes) — silhouettes, fog/light layers, denser platforms,
something to do in every room.

## 11. Build sequence — Marid (design) first, then Farouk (build)

Strict gate (per pivot): **no coding until Farouk approves this plan.**
Design and build are visibly separate in Linear; nothing build-side moves
to Todo/In Progress until the design gate is Done and Farouk approves.

### Phase D — Design (Marid + Gemini; sequential, one at a time)
| # | Task | Output / gate |
|---|---|---|
| FB-D00 | PR #10 + THE-13 disposition | Farouk decision: close PR #10 unmerged (salvage list noted) vs cherry-pick salvage. Can run parallel to D01. Unblocks closing THE-13. |
| FB-D01 | Pivot charter / canon lock | Premise, mystery, what survives (Step, Litany, weapons/talismans, memories), originality guardrails. Needs Farouk decision. |
| FB-D02 | Region structure + loop | This plan §3–§5 approved or amended by Farouk. |
| FB-D03 | Room-by-room map | `First-Breach-Map.md` approved; per-room purpose/puzzles/parkour/secrets. Replaces [13] for First Breach. |
| FB-D04 | Player kit + tutorial design | Movement/combat/heal/ability timing in-region; revisits [12], does not redo it blindly. |
| FB-D05 | Enemies + boss design | Types, telegraphs, placement/difficulty curve, Keeper of the Last Seal. |
| FB-D06 | NPCs, memories, lore beats | Aurelian/Mira/Widow, Memory 1, placeholder-text rules. |
| FB-D07 | Art/audio direction + greybox-life standard v2 | §9 approved; measurable density/feel criteria. Replaces [33]. |
| FB-D08 | Build slicing + AI prompt pack | Session-sized (≤~2h) coding tasks in order, each: goal, numbered behavior-level steps (no code unless asked), out of scope, Done-when checklist, report-back, + AI implementation prompt (Gemini drafts, Marid finalizes). **Final gate: Farouk approves whole plan → only then build issues are created/moved.** |

Workflow per design issue: Backlog → Todo (only the next one) → In
Progress (Marid/Gemini executing) → output ready + `Needs Farouk decision`
while awaiting him → Done on his approval. One design issue In Progress
at a time.

### Phase B — Build (Farouk; provisional shape — FB-D08 defines real tasks)
Created only after FB-D08, e.g.: FB-B01 scene scaffold + blockout →
FB-B02 Act I waking/tutorial rooms (R01–R04) → FB-B03 Beatific Step in
Test Room → FB-B04 West wing (R05–R08, Three Seals, Memory 1) → FB-B05
East wing (R09–R12, Verse Guardian) → FB-B06 optional rooms R17–R24 →
FB-B07 enemies final pass → FB-B08 ascent + boss (R13–R16) → FB-B09
NPC/memory/quest wiring → FB-B10 Litany heal follow-up → FB-B11 full
playthrough + balance (45-min target check). Later tranches (systems,
art/audio Phase 5, polish/ship) re-scoped from the old backlog after D08.
Build workflow unchanged: pre-In-Progress audit (description vs current
state, open decisions answered by Farouk and written in, AI prompt
included) → Todo → In Progress only when Farouk actually starts
(description frozen from then; comments only) → branch + PR → Muse +
Gemini review → Farouk play verdict (final QA) → Farouk merges →
post-merge verification → Done. Tasks pulled when Farouk is ready, never
pushed daily; sized to ~2h/day part-time sessions.

### Linear restructure (proposal — execute only on Farouk approval)
History is not rewritten: Done stays Done; superseded work is Canceled
with a pointer, never deleted, never edited into First Breach tasks in
place.
- Two new projects: **First Breach — Design (Marid + Gemini)** and
  **First Breach — Build (Farouk)**. Old Phase projects frozen
  (rename `[Superseded plan]` or archive — verify archive semantics
  first; do not archive blind).
- Distinction: title prefixes `[FB-D..]` / `[FB-B..]` (never reuse
  [01]–[44]); labels `Design — Marid/Gemini`, `Code — Farouk`,
  `Needs Farouk decision`, `Superseded — Sighing Shore`; estimates
  101–108 design, 201+ build (old 1–44 stay as history, sort preserved).
- [01]–[14] Done: untouched (foundations + ability design + room
  transitions carry over; [13] Sighing Shore map gets a superseded
  comment + label, description not edited).
- [15] THE-13 In Progress: description frozen (status rule); pivot
  comment now; after FB-D00, Canceled with closing comment — QA never
  passed, so never Done. PR #10 closed unmerged or salvage cherry-picked
  per FB-D00; branch kept until salvage audit done. **Do not merge PR #10.**
- [16]–[20] Sighing Shore rooms/boss/playthrough, [21]–[27] enemies/boss
  as written, [33] art direction: Cancel + superseded label + comment
  linking this plan (THE-14's audited life-template stays readable as
  reference). Concepts carry into FB-D05/D07, re-issued as FB-B tasks.
- [28]–[32], [34]–[39], [40]–[44] (systems/art/polish): keep Backlog,
  frozen; re-audit + renumber into FB-B tranches only after FB-D08; do
  not start during design phase.
- Execution order on approval: comment THE-13 → create labels + projects
  → create FB-D00…FB-D08 (Backlog; D01 + D00 ask to Todo) → cancel/label
  superseded issues → read-back verification → report to Farouk.

## 12. Risks & cuts

- **Biggest risk: 24 rooms ≈ 1.7× the old 14-room slice**, solo part-time.
  Mitigation: room templates (cell, span, shaft, arena) reused with
  different dressing; build in wing-sized tasks; greybox-life template
  from day one; honest staging with gates (full-game cut rule unchanged:
  >6-month slip triggers cuts).
- **Beatific Step is unbuilt** and gates R12–R16 design. Build/test it in
  the Test Room before locking R14/boss geometry (FB-B03 early).
- **Litany heal unbuilt**; region works with placeholder heal, Mira's
  lines adapt when Litany lands. Do not block region build on Litany.
- **Empty-room relapse** (the open [15] repair): reviewer approval ≠ fun.
  Density/feel/readability criteria in every prompt and review; Farouk's
  play verdict closes rooms, not reviewer APPROVE.
- **Copy-risk:** pale head + dark world is genre-common (acceptable);
  mask, nail crescent, bench, soul vessel are not — see §9 avoid list.
- **Cut order if slipping:** R24 vista → R20 repeat room → R19 roost →
  Widow NPC (R21 becomes lore room) → merge R09+R10. Floor: **19 rooms**,
  still complete. Never cut: hub locks visibility, either wing, memory
  choice, boss phase 2 seals, Step reopening the hub.
- **Scope guards:** no new movement mechanics, no currency/shop, no
  summons/projectile boss phases, no directional-attack art before the
  decision, no final-art spend before placeholder fun is proven.

## 13. Decisions for Farouk (PO/QA — nothing proceeds without these)

1. **Structure:** approve 24-room / two-wings-any-order (§4), or shrink
   to the ~19-room floor (§12)?
2. **Boss:** Keeper of the Last Seal — soul fused into the barrier, two
   phases, Step-reached core seals (§8) — yes / rename / change?
   (Art doc called it "Warden of the Breach"; this plan uses Keeper,
   since "Warden/Verse Guardian" already names the R11 mini-boss.)
3. **Memory 1:** ambiguous fragment, accept/reject, no stat effect (§8)
   — confirm?
4. **NPCs:** Aurelian the Counter + Mira of the Unchained as the two
   conflicting-name NPCs, Widow optional (§8) — names/flavour OK?
5. **Sighing Shore material:** retheme built R01–R03 geometry into Act I
   (PM recommendation — geometry lessons + greybox-life work carry over;
   names/lore change), park it and build First Breach fresh, or move the
   Shore up as a higher circle (palette/mood salvage)? Includes PR #10
   disposition (FB-D00): close unmerged vs cherry-pick salvage. **Until
   decided: PR #10 is not merged.**
6. **Player costume:** A Cracked Pilgrim (recommended) / B Iron Visor /
   C Bound Ash (§9)?
7. **Directional attack** (up/down, incl. pogo) in Phase One? Decides
   10 animation frames + combat feel (§9).
8. **Linear restructure** (§11): approve two-project FB-D/FB-B structure,
   labels/estimates, and cancel-with-pointer handling of superseded
   issues? Strict gate (no coding until FB-D08) vs greybox blockout
   spike after FB-D03? (Proposal assumes strict.)

Once Farouk answers, Marid records the decisions here, executes the
Linear restructure if approved, and starts FB-D01. Coding stays gated
behind FB-D08 + Farouk's approval of the full plan.

---

## 14. Farouk decisions recorded 2026-12-25 (FB-D02 gate answers)

Farouk approved, in Arabic chat 2026-12-25:
1. **Boss as-is:** Keeper of the Last Seal, soul fused into the barrier, 2 phases.
2. **Memory 1 ambiguous, no stat effect:** accept/reject records stance only; no stats, gear, or lockout.
3. **Player design Cracked Pilgrim approved:** crimson mantle + Scourge; ash linen wrap with black crack seam instead of a pale oval mask (originality).
4. **Beatific Step + Litany stay** after the pivot (Step slab double jump; Litany chant heal, Recollection resource).
5. **Old Sighing Shore rooms discarded entirely** — not rethemed, not salvaged as rooms. PR #10 not to merge; foundations [01]–[14] systems remain.
6. **Room count unanswered:** plan proceeds at **24 rooms** with the **19-room cut floor** preserved if build cost forces cuts.

Execution authorized: Marid + Gemini design tasks FB-D02 → FB-D07 sequentially,
FB-D08 build slicing + AI prompt pack prepared as the FINAL GATE for Farouk's
approval. No Farouk coding tasks start before that gate approval.
