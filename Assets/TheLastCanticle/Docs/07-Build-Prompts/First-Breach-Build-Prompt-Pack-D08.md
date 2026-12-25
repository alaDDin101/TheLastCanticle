# First Breach — FB-D08 Build Slicing + AI Prompt Pack (FINAL GATE)

Status: **FINAL GATE — awaiting Farouk's approval. No coding, no Linear edits
until Farouk approves this pack.** Prepared 2026-12-25 by Marid (PM/co-designer),
critiqued by Gemini (`custom.gemini/bin/review.py`, gemini-3.6-flash fallback).
Sources: `First-Breach-Plan.md`, `First-Breach-Map.md`,
`hidden_files/first-breach-linear-proposal.md` in this goal folder.

Roles: Farouk = Product Owner + QA + developer (scope, acceptance, final
quality call; his play verdict outranks reviewer approval). Marid = PM/
organizer + co-designer. Gemini = designer/reviewer. Farouk's AI implementer
builds each slice from the AI IMPLEMENTATION PROMPT in its section; Farouk
play-tests and merges.

## 0. Approvals locked into this pack (Farouk, 2026-12-25)

- **Boss as-is:** Keeper of the Last Seal, soul fused into the barrier, R16,
  two phases, phase-2 core seals reachable only by Beatific Step, victory =
  it lets go, crack of light, exit up. No summons, no tracking projectiles.
- **Memory no-stat:** Memory 1 (R08) accept/reject changes no stats/gear;
  only one Mira line + breach crack colour.
- **Cracked Pilgrim** player (crimson mantle, ash wrap, vertical crack seam).
- **Beatific Step + Litany** both in this region (Step earned R11; Litany
  replaces placeholder heal before rooms are built around it).
- **Old rooms discard all:** Sighing Shore R01–R03 geometry is NOT reused;
  PR #10 is not merged. Foundations [01]–[14] (movement, attack, health,
  HUD, camera, hazards, room transitions) carry over.
- **24 rooms / 19-room cut floor**, cut order in §5. ~45 min first playthrough.
- **No Farouk coding until he approves this D08 gate.**

## 1. Slicing decision: 17 session-sized slices, critical path first

Existing Linear build tasks THE-54…THE-61 (FB-B01…B08) are **provisional
Backlog** and undersized: 24 rooms + 2 abilities + 3 enemies + boss + NPC/
quest/memory wiring cannot fit 8 × ~2h sessions without repeating the
empty-room failure. This pack re-slices into **17 slices (FB-B01…FB-B17)**,
each sized for one Farouk session (≤~2h: send prompt, play-test, report;
fix cycles are extra and counted honestly). **Linear is not edited now** —
re-slicing THE-54…61 into B01…B17 happens only after Farouk approves §4.

Order logic: de-risk abilities before locking geometry (B02 Step, B03
Litany), build the critical path end-to-end first (playable region after
B13), optionals after the boss (B14–B15) so cuts there never block the
region, then life/readability sweep and full playthrough.

| Slice | Branch | Builds | Depends on |
|---|---|---|---|
| FB-B01 | `task/fb-b01-scaffold` | Fresh scene, discard old rooms, greybox-life template, state flags, Cracked Pilgrim placeholder | D08 approval |
| FB-B02 | `task/fb-b02-beatific-step` | Beatific Step in Test Room + measured reach numbers | B01 |
| FB-B03 | `task/fb-b03-litany` | Litany heal replacing placeholder | B01 |
| FB-B04 | `task/fb-b04-act1-waking` | R01–R03 + The Repeated | B01, B03 |
| FB-B05 | `task/fb-b05-hub` | R04 hub, shrine/checkpoint, three locks, heal tutorial | B04 |
| FB-B06 | `task/fb-b06-west-ledger` | R05–R06, Seal-Bearer, Aurelian dialogue/quest | B05 |
| FB-B07 | `task/fb-b07-west-verse` | R07 Three Seals, R08 Memory 1 + First Verse, shortcut | B06 |
| FB-B08 | `task/fb-b08-east-span` | R09–R10, Calcified Wing, wing-mid shrine | B05 |
| FB-B09 | `task/fb-b09-verse-guardian` | R11 Verse Guardian, earn Beatific Step, practice pit | B02, B08 |
| FB-B10 | `task/fb-b10-ledge-returning` | R12 Step gauntlet, hub high ledge, R22 High Gallery | B09 |
| FB-B11 | `task/fb-b11-ascent` | R13 two-key gate, R14 Slab-Weight, R15 Mira, chain-lift | B07, B10 |
| FB-B12 | `task/fb-b12-keeper-phase1` | R16 arena + Keeper phase 1 | B11 |
| FB-B13 | `task/fb-b13-keeper-phase2` | Keeper phase 2 core seals, breach victory, exit up | B12 |
| FB-B14 | `task/fb-b14-optional-west` | R17 talisman, R20 repeat puzzle, R21 Widow | B10 |
| FB-B15 | `task/fb-b15-optional-vault` | R18, R19, R23, Aurelian quest completion, shards | B10, B14 |
| FB-B16 | `task/fb-b16-life-sweep` | Readability/audio/feel sweep, all 24 rooms | B13–B15 |
| FB-B17 | `task/fb-b17-playthrough` | Both wing orders, balance, softlock audit, 45-min check | B16 |

West (B06–B07) and East (B08–B10) can swap order if Farouk prefers; B11
needs both. Everything else is sequential. One slice In Progress at a time.

### Gemini critique — adopted / rejected

Adopted: split Act I (B04/B05) and East-2 (B09/B10); greybox-life density is
a Done rule in **every** room slice, B16 is only a sweep; state flags land in
B01 before content calls them; concrete telegraph timings as starting values.
Rejected: Gemini's optional-room geography (R17/R18 are not west-wing rooms;
R20/R21 are) — optionals stay B14/B15; its invented jump metrics (3.2u etc.)
— B02 measures the real built jump/Step reach and all ledges are sized from
measured numbers; its 72u room cap — too big, this pack caps rooms tighter
(§2), per the PR #9 oversized-room lesson.

## 2. Global rules (apply to every slice)

### Workflow per slice (unchanged)
Pre-In-Progress audit (description vs current state, open decisions answered
by Farouk and written in, AI prompt included) → Todo → In Progress only when
Farouk actually starts (description frozen from then; comments only) →
branch + PR → Muse + Gemini review → **Farouk play verdict (final QA)** →
Farouk merges → post-merge verification → Done. Tasks are pulled when
Farouk is ready, never pushed daily. Reviewer APPROVE never closes a room
slice; Farouk's play report does.

### Greybox-life template — measurable, every room, from day one
The "empty rooms" lesson as numbers. A room slice fails Done if any room
misses these, however well the code works:

- **Size caps:** normal room ≤30u wide × ≤18u high; hub R04 ≤32×20; vertical
  shaft ≤24 wide × ≤36 high with a safe landing or shrine every ≤12u of
  climb; boss arena R16 ≤36×20. No exceptions without Farouk approval.
- **Beat density:** one beat (jump, hazard, enemy, elevation change ≥1.5u,
  interactable, lore/secret glint) at least every 6u of horizontal travel.
  No flat corridor longer than 6u. Every room: ≥3 platform height levels
  (or 2 + a hazard/enemy), ≥2 background silhouette layers, 1 foreground
  frame element, 1 reactive prop (bell, chain, tally wall, falling soul…),
  1 lore or secret glint.
- **Teaching:** every prompt/sign appears **before** the obstacle it explains,
  readable on the same screen as that obstacle.
- **Reachability arithmetic:** required ledges ≤85% of measured max reach
  (base jump, or jump+Step where Step is intended); Step-gated ledges
  >110% of base-jump reach and ≤85% of jump+Step reach. Measured numbers
  come from B02 and are written into every later prompt. No ledge is
  "probably reachable".
- **Readability:** platform top edges pale-lit; hazard colour (cold
  white-blue) reserved for hazards only; gold/pale = interactable/memory/
  checkpoint/way up; red = player only; enemies black crust + white seams.
  Screenshot → greyscale → player, exits, hazards, enemies findable in
  2 seconds, per room. Fog/ash never crosses the gameplay plane at player
  height in combat rooms.
- **Safety:** hazards = 1 HP + return to last safe ground, never instant
  death; checkpoint or safe ground before every hard jump; death loses only
  position; never >3 rooms from hub without a shortcut.
- **Proof:** AI implementer reports per-room dimensions, beat count, and
  entry + widest-view screenshots. Farouk's report-back includes the
  three-emptiness check: walking / look / nothing-to-do, each yes/no.

### Enemy telegraph starting values (tunable, Farouk QA decides)
The Repeated: 0.6s windup (seams flare, body stills) → lunge → 1.2s
recovery. Seal-Bearer: 0.8s overhead-slam telegraph → 1.5s punish window;
slab stun 2.0s. Calcified Wing: 0.7s telegraph → dive → 1.0s recovery.
Verse Guardian: Seal-Bearer values + one extra slam in combo. Keeper:
every attack telegraph ≥0.8s, punish window ≥1.5s, retry run R15→R16 <30s.

### AI implementer guardrails (repeated in every prompt)
Inspect and reuse existing foundations; stop and report on conflict instead
of inventing. No new mechanics (no wall-jump, crouch, edge-grab, crumbling
tiles, pistons, currency/shop, inventory/equip UI). No final art/animation —
placeholder shapes in the §9 palette only. Do not merge, do not edit Linear/
plan/memory, do not touch unrelated scenes. Task definition wins over the
prompt on conflict. Report: files changed, measurements, screenshots,
tests run in Unity, unknowns/blockers.

### State/flags (land B01, in-session only)
One flag store: `hasStep`, `hasVerse`, `memory1Choice` (none/accept/reject),
`aurelianQuestStage`, `hasVaultKey`, `talismanEquipped`, shard counts,
shortcut/gate/boss flags. Flags survive death/respawn and room transitions
within a session. **Save/load to disk is out of scope for First Breach**
(gate item §4) unless Farouk decides otherwise.

---

## 3. Build slices

### FB-B01 — Scene scaffold, discard old rooms, greybox-life template
Branch: `task/fb-b01-scaffold` · Session: ~2h · Depends: D08 approval

**Goal:** A fresh First Breach scene Farouk can open and walk in, with the
template every later room copies, and the Sighing Shore rooms gone.

Steps (behavior-level):
1. Create scene `01_FirstBreach` (single scene, room areas, existing room
   transition + camera-bounds foundations reused). Add to Build Settings.
2. Discard old rooms: remove the Sighing Shore scene from Build Settings and
   delete its room objects; keep all foundation systems and the Test Room.
   PR #10 stays unmerged (closing it is Farouk's GitHub action, gate §4).
3. Build one template room proving the greybox-life standard (§2): platform
   top-edge material, 2 background silhouette layers (seal-ring, inverted
   arch), foreground frame, crack-light decal + upward ash particles,
   seal-shrine blockout, seal-gate blockout, reactive prop, lore glint.
4. Cracked Pilgrim placeholder: red mantle triangle silhouette, ash wrap
   head with vertical black crack line, Scourge tail curve — simple shapes,
   readable at 32px, no mask. Placeholder only, not final art.
5. Flag store (§2) with all First Breach flags defaulting false/none,
   surviving death/respawn in-session.
6. Palette materials from plan §9 (void `#05070C`, architecture `#141A24`,
   stone `#2A3342`, top edge `#9FB2C4`, crack gold `#F2DFA7`, mantle
   `#8E1F2F`, hazard `#BFE3FF`, enemy `#0B0E14`).

Out of scope: any real region room, enemies, abilities, final art, save/load.

Done-when:
- [ ] Game starts in `01_FirstBreach`; Sighing Shore scene absent from build.
- [ ] Template room ≤30×18u, beat every ≤6u, meets every §2 template line.
- [ ] Greyscale screenshot: player/exits/hazard findable in 2 seconds.
- [ ] Pilgrim placeholder passes 32px read (red triangle + wrap + crack).
- [ ] Flags reset on new session, persist through a death/respawn test.
- [ ] Existing foundations unbroken: run/jump/attack/HUD/camera still work.

Report back: PR link; template room dimensions + screenshots (colour +
greyscale); three-emptiness check; anything the discard removed that a
foundation still referenced.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b01-scaffold.
Inspect the repo first: reuse movement/attack/health/HUD/camera/hazard/room-transition
foundations as-is; stop and report any conflict instead of inventing systems.
Build: (1) new scene 01_FirstBreach in Build Settings, single-scene room areas;
(2) discard Sighing Shore rooms — remove that scene from Build Settings and delete its
room objects, keep foundations and Test Room; (3) one template room ≤30x18 units proving:
pale platform top edges, 2 background silhouette layers (seal-ring, inverted arch),
1 foreground frame, crack-light decal, upward ash particles, seal-shrine and seal-gate
blockouts, 1 reactive prop, 1 lore glint, a beat at least every 6 units, no flat stretch
over 6 units; (4) Cracked Pilgrim placeholder from simple shapes: crimson mantle, ash-grey
wrap head, vertical black crack seam, whip tail — no white oval mask, readable shrunk;
(5) in-session flag store: hasStep, hasVerse, memory1Choice, aurelianQuestStage,
hasVaultKey, talismanEquipped, shard counts, shortcut/gate/boss flags — persists through
death/respawn, resets on new session; (6) palette materials: void #05070C, architecture
#141A24, stone #2A3342, top edge #9FB2C4, crack gold #F2DFA7, mantle #8E1F2F,
hazard #BFE3FF, enemy #0B0E14.
Guardrails: no new mechanics, no final art, no save/load, do not merge, do not edit
Linear/plan files, task definition wins on conflict.
Verify in Unity: game starts in new scene, foundations still work, template room walkable.
Report: files changed, room dimensions, colour + greyscale screenshots, tests run, unknowns.
```

### FB-B02 — Beatific Step in Test Room + measured reach
Branch: `task/fb-b02-beatific-step` · Session: ~2h · Depends: B01

**Goal:** The first ability feels right and its reach is measured, before any
room geometry depends on it.

Steps:
1. In the Test Room: airborne second jump spawns a glyph slab at the
   player's feet; player steps off it. One slab at a time.
2. Slab rules (starting values, gate §4): lifetime 1.2s if unused, breaks
   0.25s after step-off, no stacking, resets on landing. Grounded press does
   nothing (no ground slab).
3. Slab dropped on an enemy stuns it 2.0s (test dummy/enemy placeholder):
   spawning the slab directly above an enemy drops it onto them.
4. Step is locked behind `hasStep` flag (off by default; Test Room toggle
   for testing only).
5. Measure and record: base jump apex height + max horizontal reach;
   jump+Step apex + reach; slab spawn timing feel. These numbers go into
   every later room prompt.

Out of scope: granting Step in-region (B09), R12/R14/boss geometry, final
slab art/animation, talisman effect (B14).

Done-when:
- [ ] 10/10 airborne Step attempts spawn exactly one slab; 0 ground spawns.
- [ ] No infinite climb: repeated Step without landing gains no net height
      beyond one slab.
- [ ] Slab-on-enemy stun works 5/5, lasts ~2.0s.
- [ ] Measured reach table reported (base vs Step, height + distance).
- [ ] Farouk feel verdict: slab timing responsive, not floaty/sticky.

Report back: PR link; reach table; feel verdict in his words; any timing
value he wants changed before B09 locks it.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b02-beatific-step.
Inspect existing jump/movement first; reuse it, stop and report conflicts.
Build Beatific Step in the Test Room only: airborne second jump spawns one glyph slab at
the player's feet to step off; one slab at a time; slab lifetime 1.2s unused, breaks 0.25s
after step-off; no stacking/infinite climb; resets on landing; grounded press does nothing;
slab spawned directly above an enemy drops onto it and stuns 2.0s. Gate behind hasStep flag
(default off, Test Room test toggle only). Placeholder glyph-slab visual, pale gold.
Guardrails: no new mechanics beyond this, no region rooms, no final art, do not merge,
task definition wins on conflict.
Verify in Unity and MEASURE: base jump apex + max horizontal reach, jump+Step apex + reach,
10 Step attempts, 5 slab-stun attempts, infinite-climb attempt. Report measurements table,
files changed, tests run, unknowns. These measurements size all later ledges — be exact.
```

### FB-B03 — Litany heal replacing placeholder
Branch: `task/fb-b03-litany` · Session: ~2h · Depends: B01

**Goal:** Heal identity is Litany from the first room onward, not the
placeholder the region would otherwise be balanced around.

Steps:
1. Replace placeholder heal with Litany (starting values, gate §4):
   hold to chant while slow-walking at 40% speed, grounded only; drains
   Recollection gradually at 20/sec; restores 1 HP per 25 Recollection
   spent; release, jump, attack, or damage interrupts and loses only the
   portion already spent.
2. Resource rules unchanged otherwise: 0–100, +20 per landed hit, respawn
   resets to 0. HUD Recollection line shows the Litany cost segment pulsing
   gold when ≥25 is available.
3. Chant read: player hum/placeholder tone + faint crack-seam light while
   chanting; pitch wavers when hurt (placeholder audio acceptable).
4. Remove/disable the old placeholder heal path (no two heals).

Out of scope: Mira's Litany lines (B11), final chant animation/audio,
resource shard (B15), heal tutorial placement (B05).

Done-when:
- [ ] Full channel: 100 Recollection → up to 4 HP over ~5s, slow-walk only.
- [ ] Interrupt at half channel keeps HP already restored, loses only spent
      Recollection; unspent resource untouched.
- [ ] Cannot chant airborne, while attacking, or at full HP (no waste).
- [ ] Damage during chant interrupts; no resource refund beyond unspent.
- [ ] Farouk feel verdict: chant-while-walking reads clearly, not a
      stand-still heal in disguise.

Report back: PR link; channel timings as built; feel verdict; tuning values
he wants changed.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b03-litany.
Inspect existing placeholder heal/resource/HUD first; reuse resource rules (0-100,
+20 per landed hit, respawn resets to 0), stop and report conflicts.
Replace placeholder heal with Litany: hold to chant while slow-walking at 40% speed,
grounded only; drains Recollection 20/sec; restores 1 HP per 25 spent; release/jump/
attack/damage interrupts losing only the spent portion; cannot start airborne, attacking,
or at full HP. HUD Recollection segment pulses gold when >=25 available. Placeholder chant
tone + faint crack-seam light while chanting. Remove the old heal path entirely.
Guardrails: no other mechanics, no final art/audio, do not merge, task wins on conflict.
Verify in Unity: full channel HP/time, half-channel interrupt accounting, airborne/full-HP
refusal, damage interrupt. Report exact timings/values built, files changed, tests, unknowns.
```

### FB-B04 — Act I waking R01–R03 + The Repeated
Branch: `task/fb-b04-act1-waking` · Session: ~2h · Depends: B01, B03

**Goal:** Wake at the bottom of Hell and learn move/jump/fight in three
compact rooms that already meet the life template.

Steps:
1. R01 Pit of First Waking: wake chained, chain already broken (mystery
   beat, no explanation); run/jump prompts before first obstacles.
2. R02 Gallery of Repeated Falls: jump + spikes/pit teaching (1 HP, return
   to safe ground); background souls fall, reset, fall forever (reactive
   background beat).
3. R03 The Unchained Stair: first combat vs The Repeated (patrols one path,
   lunges only if player stands in its loop; telegraphs §2); attack prompt
   before the fight; unchained soul walks past, ignores player, exits up.
4. All three rooms on B01 template: size caps, beat density, crack light
   widening toward progress, barrier wall in background.

Out of scope: hub R04 (B05), shrine/checkpoint system (B05), dialogue
system (B06), final enemy art/animation.

Done-when:
- [ ] R01→R03 completable first try by a new player using prompts only.
- [ ] Each room ≤30×18u, beat every ≤6u, §2 template met, screenshots filed.
- [ ] The Repeated: telegraph readable, lunge avoidable, killable in
      ≤4 hits, death = ash + one gold Recollection mote.
- [ ] Spike/pit = 1 HP + safe-ground return, never instant death (test 3×).
- [ ] Unchained-soul beat plays once, does not block movement/combat.

Report back: PR link; per-room dimensions/screenshots; three-emptiness
check per room; combat feel verdict.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b04-act1-waking.
Inspect foundations + B01 template room; copy the template standard, stop/report conflicts.
Build in 01_FirstBreach: R01 Pit of First Waking (wake chained, chain already broken,
run/jump prompts BEFORE obstacles), R02 Gallery of Repeated Falls (jump + spikes/pit
teaching, background souls fall/reset forever), R03 The Unchained Stair (attack prompt,
first enemy The Repeated: fixed patrol, lunges only if player in its loop, 0.6s seam-flare
windup, 1.2s recovery, death = ash + gold mote; unchained soul walks past ignoring player,
exits up, plays once). Every room: <=30x18 units, beat every <=6 units, no flat >6 units,
>=3 platform levels or 2+hazard/enemy, 2 background layers, foreground frame, reactive
prop, lore glint, pale top edges, hazard colour only on hazards, gold = way up.
Hazards 1 HP + return to safe ground. Placeholder shapes/palette only, no final art.
Guardrails: no new mechanics, no hub/dialogue/shrine yet, do not merge, task wins.
Verify in Unity: full R01-R03 run, hazard test x3, enemy telegraph/kill, screenshots
(colour+greyscale) + dimensions per room. Report files, measurements, tests, unknowns.
```

### FB-B05 — Hub R04 Threshold of Listening
Branch: `task/fb-b05-hub` · Session: ~2h · Depends: B04

**Goal:** The hub every loop returns to: shrine, heal tutorial, and all
three locks visible on first visit.

Steps:
1. R04 hub (≤32×20u): seal-shrine checkpoint (kneel/rest placeholder,
   respawn point, restores HP; resource resets per current rules), great
   crack + light shaft in background as compass.
2. Three locks visible first visit: west + east wing doors (open), high
   ledge unreachable without Step (sized >110% base reach per B02 numbers),
   locked vault door below (quest key, R23 — shown before its key exists).
3. Litany heal tutorial at the shrine (prompt before a safe practice
   moment; dummy gives Recollection, dummy itself grants no farmable loop —
   resource only from real enemies after tutorial, per earlier design).
4. Wing doors lead to placeholder stubs that clearly read "wing starts
   here" until B06/B08 (no dead-end confusion, no softlock).

Out of scope: wing rooms, vault interior (B15), NPCs, map UI.

Done-when:
- [ ] Death in R01–R04 respawns at R04 shrine after first rest; before
      first rest, respawn is R01 start (no softlock either way).
- [ ] All three locks visible in one entry screenshot; high ledge provably
      unreachable with base jump (measured vs B02 table), vault door locked.
- [ ] Heal tutorial completable: gain Recollection, chant-walk, restore HP.
- [ ] Hub meets §2 template; greyscale 2-second test passes.

Report back: PR link; hub dimensions/screenshots incl. three-locks view;
three-emptiness check; shrine feel verdict.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b05-hub.
Inspect B01 template, B02 measured reach table, B03 Litany, existing respawn; reuse, stop/
report conflicts. Build R04 Threshold of Listening hub (<=32x20 units) in 01_FirstBreach:
seal-shrine checkpoint (rest restores HP, sets respawn; resource resets per current rules),
great crack + upward light shaft in background, Litany heal tutorial (prompt before a safe
practice moment; tutorial dummy grants Recollection once, not farmable), and THREE LOCKS
visible on first visit: west+east wing doors open (to clearly-marked stubs for now), high
ledge sized >110% of measured base-jump reach and <=85% of jump+Step reach, locked vault
door below. Room meets template: beat every <=6 units, no flat >6, 2 background layers,
foreground frame, reactive prop, lore glint, pale top edges, gold = way up.
Guardrails: no wing rooms/NPCs/map UI/final art, no new mechanics, do not merge, task wins.
Verify in Unity: death/respawn before+after first rest, ledge unreachable without Step
(report the arithmetic), tutorial completable, entry screenshot showing all three locks
(colour+greyscale). Report files, dimensions, tests, unknowns.
```

---

### FB-B06 — West wing 1: R05–R06, Seal-Bearer, Aurelian
Branch: `task/fb-b06-west-ledger` · Session: ~2h · Depends: B05

**Goal:** West wing opens: shield-combat teaching, first NPC, conflicting
name #1, quest given.

Steps:
1. R05 Cells of the Counted: chained souls counting aloud forever
   (background beat + Three Seals clue gestures begin here), The Repeated,
   Seal-Bearer intro (tablet shield blocks frontal melee; 0.8s overhead
   slam telegraph → 1.5s punish window; slab stun later, B09+).
2. Simple dialogue system (reused B11/B14): interact → input locks → text
   lines advance → sets flag → input unlocks. Placeholder text styling,
   no voice acting, warm candle light on NPC, no crack seams (not an enemy).
3. R06 The Ledger Without Names: Aurelian the Counter; ledger has every
   name except yours; calls you by a judge's name (conflicting name #1);
   optional quest given — find his own name in R22 → vault key. Wing-mid
   shrine checkpoint in/near R06. Mural hint for R20 placed in R05.

Out of scope: Three Seals puzzle (B07), quest completion/vault (B15),
shop/currency (parked, never in this region), final NPC art.

Done-when:
- [ ] Seal-Bearer frontal hits blocked with clear feedback; slam punish
      window usable; killable without Step and without taking damage.
- [ ] Aurelian dialogue plays, sets quest flag, repeat talk gives short
      reminder line; player cannot move/attack mid-dialogue, can exit clean.
- [ ] Death in R05/R06 respawns at R06 shrine once rested, else R04.
- [ ] Both rooms meet §2 template; counting cells readable as background,
      never confused with enemies.

Report back: PR link; room dimensions/screenshots; three-emptiness check;
Seal-Bearer fairness verdict; dialogue readability verdict.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b06-west-ledger.
Inspect template/flags/combat; reuse, stop/report conflicts. Build west wing start in
01_FirstBreach: R05 Cells of the Counted (chained souls counting forever as background,
gesture clue for a later puzzle, mural hint, The Repeated, Seal-Bearer intro: tablet shield
blocks frontal melee with clear feedback, 0.8s overhead slam telegraph, 1.5s punish window)
and R06 The Ledger Without Names (NPC Aurelian the Counter, warm candle light, human
silhouette, no crack seams; wing-mid seal-shrine checkpoint). Build ONE simple dialogue
system for reuse: interact locks input, advances text lines, sets a flag, unlocks input.
Aurelian lines (placeholder text): ledger has every name except yours; he calls you by a
judge's name and claims you condemned thousands; optional quest: find his own name in the
High Gallery (R22) for a vault key; repeat talk = short reminder. Set aurelianQuestStage.
Every room <=30x18, beat every <=6 units, template standard (2 bg layers, fg frame,
reactive prop, lore glint, pale top edges). Placeholder shapes only.
Guardrails: no puzzle/quest completion/shop/currency/final art, no new mechanics,
do not merge, task wins. Verify: shield block + punish kill without Step, dialogue
flag + repeat line, respawn at R06 shrine, screenshots colour+greyscale + dimensions.
Report files, measurements, tests, unknowns.
```

### FB-B07 — West wing 2: R07 Three Seals, R08 Memory 1 + First Verse
Branch: `task/fb-b07-west-verse` · Session: ~2h · Depends: B06

**Goal:** First required puzzle and the memory choice; west wing completable
without Step, ending higher than it started, shortcut home.

Steps:
1. R07 Vault of Sealed Mouths: Three Seals puzzle — three seal-bells struck
   with melee in the order the counting souls taught (clue also carved on
   R07 wall for fairness); wrong order = toll reset, no damage; ~2 min solve.
   Step-first players may stun in R07 but cannot skip the puzzle.
2. R08 Chamber of the First Verse: Memory 1 fragment (hands signing, a
   bell, name half-heard — confirms neither guilt nor identity);
   accept/reject prompt (full-screen dim, stitch-thread vs widen-crack
   icons); **no stat/gear effect either way**; sets `memory1Choice`.
3. Gain First Verse key item (minimal HUD glyph on gain); one-way drop
   shortcut back to R04 hub.

Out of scope: R13 gate use of Verse (B11), Mira's changed line (B11),
memory-state player visuals (parked), R20 fragment (B14).

Done-when:
- [ ] Puzzle solvable from in-game clues alone (no guide); wrong order
      resets safely 3/3; bells strikeable with normal melee reach.
- [ ] Accept and reject both tested: flag set correctly, stats/gear/HUD
      numbers identical either way (screenshot proof).
- [ ] First Verse flag set; drop shortcut lands in R04, cannot be climbed
      back up without Step; no softlock in R07/R08 (death → shrine).
- [ ] Both rooms meet §2 template.

Report back: PR link; puzzle solve time + clue fairness verdict; memory
beat verdict (ambiguous enough?); screenshots/dimensions; emptiness check.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b07-west-verse.
Inspect template/flags/dialogue; reuse, stop/report conflicts. Build R07 Vault of Sealed
Mouths: required Three Seals puzzle — three seal-bells struck by melee in an order taught
by counting souls in R05/R06 and carved on the R07 wall; wrong order tolls and resets with
NO damage; solvable in ~2 min from clues alone; cannot be skipped with Beatific Step.
Build R08 Chamber of the First Verse: Memory 1 fragment (hands signing, a bell, a name
half-heard; confirms neither guilt nor identity), accept/reject prompt (full-screen dim,
stitch vs widen-crack choice), NO stat/gear effect either way, sets memory1Choice flag;
then First Verse key item (hasVerse flag, minimal HUD glyph on gain) and a one-way drop
shortcut to R04 hub. West wing must be completable WITHOUT Step. Rooms <=30x18, beat
every <=6 units, full template standard, placeholder shapes only.
Guardrails: no new mechanics, no gate/boss use of Verse yet, do not merge, task wins.
Verify: puzzle solve + 3 wrong-order resets, accept AND reject runs with identical stats,
shortcut drop + no climb-back, death respawn, screenshots colour+greyscale + dimensions.
Report files, measurements, tests, unknowns.
```

### FB-B08 — East wing 1: R09–R10, Calcified Wing
Branch: `task/fb-b08-east-span` · Session: ~2h · Depends: B05

**Goal:** Parkour wing opens: chained platforms, aerial enemy over gaps,
vertical climb, heal under pressure.

Steps:
1. R09 Span of Broken Teeth: chained platforms over spike trench;
   Calcified Wing intro (hover, 0.7s telegraph → dive → 1.0s recovery;
   placed over gaps to force jump timing, never alone over safe ground).
2. R10 The Hanging Road: vertical climb on hanging chain-platforms
   (shaft caps §2, safe landing/shrine every ≤12u); air-attack clears
   wings; one heal-under-pressure moment (safe-ish alcove, enemy pressure
   nearby, Litany slow-walk matters); wing-mid shrine checkpoint.
3. East wing entry from R04 stub; death → R10 shrine once rested, else R04;
   no softlock if player falls to trench (1 HP + safe ground).

Out of scope: Verse Guardian/Step grant (B09), R19 roost (B15), moving
platforms/pistons (parked mechanics — chains are static platforms).

Done-when:
- [ ] R09/R10 completable without Step, first-try deaths ≤2 for Farouk.
- [ ] Calcified Wing dive telegraph readable; air-attack kill and
      dodge-past both viable; never unavoidable over a gap.
- [ ] Every hard jump has safe ground/shrine before it; fall = 1 HP max.
- [ ] Both rooms meet §2 template (shaft exception for R10 height only).

Report back: PR link; dimensions/screenshots; parkour fairness verdict;
three-emptiness check.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b08-east-span.
Inspect template/flags/B02 reach table; reuse, size all jumps <=85% of measured base-jump
reach, stop/report conflicts. Build east wing start in 01_FirstBreach: R09 Span of Broken
Teeth (static chained platforms over spike trench, Calcified Wing intro: hover, 0.7s
telegraph, dive, 1.0s recovery, placed over gaps only, air-attack or dodge both viable)
and R10 The Hanging Road (vertical climb on hanging chain-platforms, safe landing or
shrine every <=12 units of climb, wing-mid seal-shrine, one heal-under-pressure alcove
where Litany slow-walk matters). East wing completable WITHOUT Step. Falls cost 1 HP +
return to safe ground, never instant death, no softlock. Rooms meet template: beat every
<=6 units, 2 bg layers, fg frame, reactive prop, lore glint, pale top edges; R10 may use
shaft cap <=24 wide x <=36 high, R09 <=30x18. Placeholder shapes only.
Guardrails: NO moving platforms/pistons/new mechanics, no Guardian/Step grant yet,
do not merge, task wins. Verify: no-Step completion run, wing telegraph/dodge/air-kill,
fall recovery, respawn, screenshots colour+greyscale + dimensions + jump arithmetic.
Report files, measurements, tests, unknowns.
```

### FB-B09 — R11 Verse Guardian, earn Beatific Step
Branch: `task/fb-b09-verse-guardian` · Session: ~2h · Depends: B02, B08

**Goal:** The mid-region mini-boss earns the ability, taught safely in-room.

Steps:
1. R11 Trial of the Empty Step: Verse Guardian (elite Seal-Bearer, same AI,
   more HP, one extra slam combo; arena ≤30×18, shrine or safe respawn
   before the fight, retry run <30s).
2. Victory grants Beatific Step permanently (`hasStep`): gain moment
   (glyph icon, one line), safe practice pit in same room teaching slab
   spawn/step-off and slab-drop stun on a dummy.
3. Guardian cannot be skipped or cheesed from outside arena; death resets
   Guardian HP, keeps flags.

Out of scope: R12 gauntlet (B10), Step use in west wing rebalancing,
final Guardian art/animation.

Done-when:
- [ ] Guardian beatable with base kit (no Step) in 2–4 attempts by Farouk;
      telegraphs §2, punish windows real, no unavoidable damage.
- [ ] Step granted once, persists through death; practice pit teaches both
      slab uses with prompts before each.
- [ ] Retry from respawn to arena <30s (timed).
- [ ] Room meets §2 template outside the arena floor.

Report back: PR link; attempts + fairness verdict; Step gain/teaching
verdict; screenshots/dimensions.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b09-verse-guardian.
Inspect Seal-Bearer AI, B02 Step, flags; reuse, stop/report conflicts. Build R11 Trial of
the Empty Step: Verse Guardian elite (Seal-Bearer AI, more HP, one extra slam combo,
0.8s slam telegraph, 1.5s punish window), arena <=30x18, respawn/shrine before fight with
retry run <30s, arena cannot be skipped/cheesed from outside, death resets Guardian HP.
Victory grants Beatific Step permanently (hasStep flag, glyph gain moment, one line of
text) and opens a safe practice pit in the same room teaching slab spawn/step-off and
slab-drop stun, prompts before each. Guardian must be beatable WITHOUT Step. Room meets
template standard outside arena floor; placeholder shapes only.
Guardrails: no new mechanics/AI patterns beyond the extra slam, no R12 yet, do not merge,
task wins. Verify: no-Step kill, Step grant + persistence through death, practice pit
both uses, retry timing, screenshots colour+greyscale + dimensions.
Report files, measurements, tests, unknowns.
```

### FB-B10 — R12 Ledge of Returning + R22 High Gallery of Names
Branch: `task/fb-b10-ledge-returning` · Session: ~2h · Depends: B09

**Goal:** Step is tested on the walk home and the hub visibly reopens —
the region's signature loop-back moment.

Steps:
1. R12 Step tutorial gauntlet over safe floor first, then real gaps;
   chain of Step jumps sized ≤85% of measured jump+Step reach.
2. Land on R04's previously unreachable high ledge; shortcut opened
   (chain-lift or drop) so hub↔ledge is two-way with Step, one-way down
   without.
3. R22 High Gallery of Names (Step-gated from R12): names wall including
   both names NPCs call you (Aurelian's visible now; Mira's slot present),
   Aurelian quest item pickup sets quest stage (turn-in is B15).

Out of scope: Aurelian turn-in/vault key (B15), R17 cistern (B14),
ascent gate (B11).

Done-when:
- [ ] R12 completable with Step, impossible without (arithmetic vs B02).
- [ ] Landing on hub high ledge works first try from R12; shortcut two-way
      with Step; falling to hub floor is safe (no HP loss loop).
- [ ] R22 reachable only with Step; quest item pickup sets flag once.
- [ ] Both rooms meet §2 template; hub screenshot shows changed state.

Report back: PR link; hub-reopening feel verdict (does it land?);
dimensions/screenshots; emptiness check.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b10-ledge-returning.
Inspect B02 reach table, R04 hub ledge, flags; reuse, stop/report conflicts. Build R12
Ledge of Returning: Beatific Step gauntlet, safe floor first then real gaps, every Step
jump <=85% of measured jump+Step reach, ending landing on R04 hub's high ledge; open a
shortcut (chain-lift or drop) two-way with Step, one-way down without; falling to hub
floor costs no HP. Build R22 High Gallery of Names (Step-gated from R12): names wall
including the judge name Aurelian called the player plus a second name slot, Aurelian
quest item pickup setting aurelianQuestStage once. R12/R22 impossible without Step
(show arithmetic). Rooms <=30x18, beat every <=6 units, full template, placeholder only.
Guardrails: no quest turn-in/vault/ascent yet, no new mechanics, do not merge, task wins.
Verify: Step completion, no-Step impossibility, hub landing + shortcut both ways,
quest flag once, screenshots colour+greyscale + dimensions + jump arithmetic.
Report files, measurements, tests, unknowns.
```

---

### FB-B11 — Ascent R13–R15: Gate of Two Witnesses, Slab-Weight, Mira
Branch: `task/fb-b11-ascent` · Session: ~2h · Depends: B07, B10

**Goal:** Both wings pay off: two-key gate, remix exam room, last NPC,
boss doorstep.

Steps:
1. R13 Gate of Two Witnesses: locked boss gate needs First Verse (chant
   interact) AND Step to reach its seal; shrine checkpoint; sparse
   Seal-Bearer guard; chain-lift shortcut to R04 after first opening.
   Gate refuses clearly with only one key (readable feedback, no softlock).
2. R14 Ascent of the Barrier: Step parkour + required puzzle 2 Slab-Weight
   (spawn slab above pressure plate across spike gap, slab drops and holds
   plate, cross before it crumbles); all 3 enemy types, sparse; secret
   crack to R24 marked but R24 interior is B14 (vista; first cut candidate).
3. R15 Antechamber of Eternity: last shrine; Mira of the Unchained
   (dialogue system reuse; conflicting name #2 — healer/child, contradicting
   Aurelian; Litany comment; "The Keeper does not guard the gate. The
   Keeper IS the gate."); one line changes with `memory1Choice`.

Out of scope: boss (B12/B13), R24 interior (B14), ending/ascent beyond R16.

Done-when:
- [ ] Gate opens only with Verse + Step; each single-key refusal tested.
- [ ] Slab-Weight solvable 3/3 attempts, failure = retry from safe ground,
      1 HP max, slab timing fair (plate held long enough to cross at walk).
- [ ] Mira dialogue both memory variants tested (accept line ≠ reject line).
- [ ] Chain-lift R13→R04 works; death in R14/R15 respawns at R13/R15 shrine.
- [ ] All three rooms meet §2 template.

Report back: PR link; gate/puzzle fairness verdict; Mira beat verdict;
dimensions/screenshots; emptiness check.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b11-ascent.
Inspect flags/dialogue/Step/B02 reach; reuse, stop/report conflicts. Build R13 Gate of
Two Witnesses (boss gate opens only with First Verse chant interact AND Beatific Step to
reach its seal; clear refusal feedback with only one key; seal-shrine; sparse Seal-Bearer
guard; chain-lift shortcut to R04 after first opening), R14 Ascent of the Barrier (Step
parkour sized <=85% measured reach, required Slab-Weight puzzle: spawn slab above pressure
plate across spike gap, slab drops/holds plate, cross before crumble, failure = safe-ground
retry 1 HP max; all 3 enemy types sparse; secret crack toward R24 marked, interior NOT
built), R15 Antechamber of Eternity (last shrine; NPC Mira of the Unchained via existing
dialogue: calls player a healer/child name contradicting Aurelian, comments on Litany,
warns the Keeper IS the gate; one line differs by memory1Choice accept vs reject).
Rooms <=30x18 (shaft cap if needed), beat every <=6 units, full template, placeholder only.
Guardrails: no boss/R24 interior/new mechanics, do not merge, task wins.
Verify: gate both-keys + each single-key refusal, Slab-Weight 3 solves + failure retry,
Mira both memory variants, chain-lift, respawns, screenshots colour+greyscale + dimensions.
Report files, measurements, tests, unknowns.
```

### FB-B12 — R16 arena + Keeper of the Last Seal, phase 1
Branch: `task/fb-b12-keeper-phase1` · Session: ~2h · Depends: B11

**Goal:** Boss arena and grounded phase 1 in the language the player
already knows (chain + shield), fair and readable.

Steps:
1. R16 The Breach Itself arena (≤36×20u) inside the barrier: Keeper fused
   into the great crack (broken-ring torso, chain arms anchored to walls,
   seal disc face — placeholder shapes, silhouette first).
2. Phase 1: chain sweep along floor (jump it), overhead chain slam
   (telegraph ≥0.8s, sticks in floor = punish window ≥1.5s), tablet-shield
   front (Seal-Bearer rules scaled). No summons, no tracking projectiles.
3. Fight starts on entry trigger, arena seals; death → R15 shrine, retry
   run <30s; boss HP placeholder bar/glyph. Phase 2 trigger point stubbed
   at 50% (fight pauses/ends cleanly for this slice's test build — B13
   completes it; do not ship phase-1-only as region end).

Out of scope: phase 2 core seals, breach victory/exit (B13), final boss
art/animation/audio.

Done-when:
- [ ] Every phase-1 attack telegraphed ≥0.8s and avoidable with base kit;
      no unavoidable damage in 3 Farouk attempts.
- [ ] Shield front blocks, slam punish window real, HP decreases only on
      valid hits.
- [ ] Retry R15→arena timed <30s; death resets boss cleanly.
- [ ] Arena greyscale test: Keeper, chains, floor, player readable.

Report back: PR link; attempts + fairness verdict; telegraph readability;
arena screenshot/dimensions.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b12-keeper-phase1.
Inspect Seal-Bearer rules, flags, R15 shrine; reuse, stop/report conflicts. Build R16 The
Breach Itself arena (<=36x20 units) inside the barrier and Keeper of the Last Seal PHASE 1
only: huge soul fused into the great crack, broken-ring torso, chain arms anchored to arena
walls, seal-disc face, placeholder silhouette shapes. Attacks: floor chain sweep (jump it),
overhead chain slam (telegraph >=0.8s, sticks in floor, punish window >=1.5s), tablet-shield
front blocking frontal melee. NO summons, NO tracking projectiles, NO phase 2 yet (stub the
50% trigger cleanly). Entry trigger seals arena; death respawns at R15 shrine, retry run
<30s, boss resets. Placeholder HP glyph/bar.
Guardrails: no new attack types, no victory/exit yet, no final art, do not merge, task wins.
Verify: each attack telegraph/avoid/punish, shield block, retry timing, death reset,
screenshots colour+greyscale + arena dimensions. Report files, measurements, tests, unknowns.
```

### FB-B13 — Keeper phase 2, breach victory, exit up
Branch: `task/fb-b13-keeper-phase2` · Session: ~2h · Depends: B12

**Goal:** The region ends: barrier cracks, Step-reached seals, first light,
ascent begins. Critical path playable end-to-end after this slice.

Steps:
1. Phase 2 at 50%: Keeper tears partly free, seal disc cracks, light floods
   in; three core seals exposed at heights reachable only by Beatific Step
   (≤85% jump+Step reach, >110% base); destroying seals = destroying the
   lock (seal HP, not just boss HP); chain sweeps alternate low/high;
   arena floor cracks into spike gaps with safe islands.
2. Victory: Keeper lets go (does not die); barrier splits upward, first
   light; chained souls keep repeating, unchained walk toward crack and
   stop, watching; exit UP through ceiling (region-end trigger, placeholder
   ascent card); crack colour reflects `memory1Choice`.
3. Region stays revisitable: re-entry to R16 post-victory is safe, boss
   does not refight, shortcuts/gates stay open.

Out of scope: Circle 1 region, endings system, final cinematic/art/audio,
optional rooms (B14/B15).

Done-when:
- [ ] Phase 2 seals unreachable without Step, reachable with it (arithmetic
      + play test); all 3 seals destroyable, fight winnable in 2–4 attempts
      at 5 HP with no optional upgrades.
- [ ] Low/high sweeps telegraphed ≥0.8s, distinguishable before committing.
- [ ] Victory sequence plays once; crack colour differs accept vs reject;
      exit up triggers; re-entry safe, no refight, no softlock.
- [ ] Full critical run R01→R16 possible in one session (either wing order
      already proven per-wing; formal timing is B17).

Report back: PR link; attempts + boss verdict (fair? memorable?); victory
beat verdict; screenshots.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b13-keeper-phase2.
Inspect B12 boss, Step, B02 reach, memory1Choice flag; reuse, stop/report conflicts.
Complete Keeper PHASE 2 from 50% HP: Keeper tears partly free, seal disc cracks, light
floods arena, three core seals exposed at heights >110% base-jump reach and <=85%
jump+Step reach (show arithmetic); destroying all seals ends the fight; chain sweeps
alternate low/high with >=0.8s distinguishable telegraphs; arena floor cracks into spike
gaps with safe islands (1 HP + safe-ground rule). Victory: Keeper lets go, does not die;
barrier splits upward, first light, chained souls keep repeating, unchained souls approach
crack and stop; exit UP trigger with placeholder ascent card; crack colour reflects
memory1Choice. Post-victory R16 re-entry safe, no refight, gates/shortcuts stay open.
Winnable at 5 HP with no optional upgrades. Placeholder shapes/light only.
Guardrails: no summons/projectiles/new mechanics/Circle 1, do not merge, task wins.
Verify: seal reach arithmetic + play, both sweep heights, victory once, crack colour both
memory choices, re-entry, screenshots colour+greyscale. Report files, measurements,
tests, unknowns.
```

### FB-B14 — Optional west/hub: R17 talisman, R20 repeat puzzle, R21 Widow, R24 vista
Branch: `task/fb-b14-optional-west` · Session: ~2h · Depends: B10
(R24 part also needs B11's secret crack; cut R24 first if slipping, §5)

**Goal:** Optional third of the region's west side: talisman taste, optional
puzzle, third NPC, secret vista.

Steps:
1. R17 Cistern of Ash (Step, below hub): auto-equip talisman taste — slab
   lifetime +50% (1.2s→1.8s), visible glyph ring on slab, no equip UI,
   `talismanEquipped` flag, one-line gain text.
2. R20 The Room That Repeats (from R05): three identical doors, wrong door
   loops to room entry, mural hint (R05) tells true door changes after each
   toll; reward minor memory fragment (flavour only, no accept/reject) +
   shortcut. Never gates progress.
3. R21 Shrine of the Uncounted (from R06): Toll-Keeper's Widow NPC (lore +
   quest turn-in flavour; **shop parked — no currency**).
4. R24 The Outer Dark (secret crack in R14): vista of circles stacked
   above, mystery only, no exit needed beyond return. **First cut (§5).**

Out of scope: equip UI/inventory, currency/shop, R18/R19/R23 (B15),
talisman slots system (later tranche).

Done-when:
- [ ] Talisman effect measurable (slab lifetime before/after), auto-equips
      once, survives death, visible on slab.
- [ ] R20 loop puzzle solvable from mural hint; wrong doors never damage
      or softlock; fragment has no accept/reject prompt.
- [ ] Widow dialogue plays via existing system; no shop UI anywhere.
- [ ] R24 reachable via R14 crack and returnable (or formally cut, §5).
- [ ] Each built room meets §2 template.

Report back: PR link; talisman feel verdict; puzzle fairness; screenshots/
dimensions; emptiness check; R24 built-or-cut statement.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b14-optional-west.
Inspect flags/dialogue/Step/talisman flag; reuse, stop/report conflicts. Build optional
rooms: R17 Cistern of Ash (Step-gated below R04 hub; auto-equip talisman: slab lifetime
+50% 1.2s->1.8s, visible glyph ring on slab, NO equip UI, talismanEquipped flag, one-line
gain text), R20 The Room That Repeats (from R05; three identical doors, wrong door loops
to entry with no damage/softlock, true door changes after each toll per R05 mural hint;
reward flavour memory fragment with NO accept/reject + shortcut), R21 Shrine of the
Uncounted (from R06; Toll-Keeper's Widow NPC lore dialogue via existing system; NO shop,
NO currency), R24 The Outer Dark (secret crack from R14; vista of circles stacked above,
returnable, mystery only). Nothing here gates critical progress. Rooms <=30x18, beat every
<=6 units, full template, placeholder only.
Guardrails: no inventory/equip UI/currency/new mechanics, do not merge, task wins.
Verify: talisman timing before/after + persistence, R20 solve + wrong-door loops, Widow
dialogue, R24 reach/return, screenshots colour+greyscale + dimensions.
Report files, measurements, tests, unknowns. If R24 must be cut, say so explicitly.
```

### FB-B15 — Optional quest/vault: R18, R19, R23, Aurelian completion, shards
Branch: `task/fb-b15-optional-vault` · Session: ~2h · Depends: B10, B14

**Goal:** The optional quest chain closes: names → key → vault; shard
rewards land with concrete effects.

Steps:
1. Aurelian turn-in: with R22 quest item, dialogue completes quest, gives
   vault key (`hasVaultKey`); R04 vault door now opens.
2. R18 Cell of the King Who Wasn't (quest): lore + health shard
   (**+1 max HP**, gate §4 values).
3. R19 Roost of Calcified Wings (from R10, Step or hard jump): combat
   challenge, resource shard (**+25 max Recollection**).
4. R23 Vault Beneath the Gate (vault key): locked-room reward
   (**+1 max HP** upgrade). Shards/upgrades apply once, persist through
   death, HUD reflects new maxima; boss must remain beatable without them
   (already proven B13 — recheck no accidental requirement).

Out of scope: further talismans/slots, weapon swap, shop, shard fragment
systems (whole-shard only in this region).

Done-when:
- [ ] Full chain playable: R22 item → Aurelian → key → R04 vault door → R23.
- [ ] Each reward applies exactly once (re-entry does not duplicate),
      persists through death, HUD maxima correct (HP 5→7 with both,
      Recollection 100→125).
- [ ] R19 hard-jump route possible without Step, Step route easier;
      neither required for progress.
- [ ] Each room meets §2 template.

Report back: PR link; quest-chain verdict; reward values feel (too
strong/weak?); screenshots/dimensions; emptiness check.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b15-optional-vault.
Inspect flags/dialogue/HUD/R04 vault door; reuse, stop/report conflicts. Complete the
Aurelian quest chain: R22 quest item -> Aurelian turn-in dialogue -> vault key
(hasVaultKey) -> R04 vault door opens. Build R18 Cell of the King Who Wasn't (quest lore
+ health shard +1 max HP), R19 Roost of Calcified Wings (from R10, hard jump possible
without Step and easier with it, combat challenge, resource shard +25 max Recollection),
R23 Vault Beneath the Gate (vault-key locked room, +1 max HP upgrade). Every reward
applies exactly once, persists through death, HUD shows new maxima; re-entry never
duplicates. Nothing here gates critical progress; boss stays beatable with none of it.
Rooms <=30x18, beat every <=6 units, full template, placeholder only.
Guardrails: no equip UI/shop/currency/fragment systems/new mechanics, do not merge,
task wins. Verify: full quest chain end-to-end, reward once-only + persistence + HUD,
R19 both routes, screenshots colour+greyscale + dimensions.
Report files, measurements, tests, unknowns.
```

### FB-B16 — Greybox-life / readability / audio sweep (all 24 rooms)
Branch: `task/fb-b16-life-sweep` · Session: ~2h · Depends: B13–B15

**Goal:** One sweep fixing what per-slice checks missed — density was built
in per slice; this is verification and repair, not first-time dressing.

Steps:
1. Room-by-room audit vs §2 template (dimensions, beat density, layers,
   reactive prop, glint, prompts, greyscale 2-second test); fix failures.
2. Audio placeholder pass: silence base, sub drone, stone creaks, distant
   chain; single distant voice near cracks/shrines; Scourge crack, slab
   stamp, Litany hum, bell tolls, boss chains — mixed low, audible
   (ambient loop clearly audible, the PR #10 volume lesson: verify peak
   levels, not just presence).
3. Crack motif consistency: cracks widen toward exit, ash drifts up near
   cracks, barrier wall readable as compass in every room.

Out of scope: final art/animation/music, new rooms/mechanics, balance
changes (B17) beyond readability fixes.

Done-when:
- [ ] 24/24 rooms pass §2 audit table (or cut rooms formally listed, §5).
- [ ] Greyscale screenshots for all rooms filed; failures fixed or listed
      with owner slice for fix.
- [ ] Ambient/SFX audible at normal volume in every room type (hub, wing,
      boss); no silent rooms, no clipping.
- [ ] Farouk walk-through verdict per act: walking / look / nothing-to-do.

Report back: PR link; audit table; audio verdict; remaining emptiness
spots named by room.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b16-life-sweep.
Audit all 24 First Breach rooms against: size caps (normal <=30x18, hub <=32x20, shaft
<=24x36, arena <=36x20), beat every <=6 units, no flat >6 units, >=3 platform levels or
2+hazard/enemy, 2 background layers, foreground frame, reactive prop, lore/secret glint,
prompts before obstacles, pale top edges, hazard colour only on hazards, gold = way up,
greyscale player/exits/hazards/enemies findable in 2 seconds. Fix failures in place;
do not redesign rooms or add mechanics. Audio placeholder pass: silence base, sub drone,
stone creaks, distant chains, single distant voice near cracks/shrines, Scourge crack,
slab stamp, Litany hum, bell tolls, boss chains — mixed low but CLEARLY AUDIBLE; report
measured peak levels per room type. Crack motif: cracks widen toward exit, ash drifts up
near cracks, barrier wall visible as compass.
Guardrails: no final art/music, no new rooms/mechanics/balance changes, do not merge,
task wins. Verify: per-room audit table 24/24, greyscale screenshots all rooms, audio
levels. Report files, audit table, measurements, unknowns.
```

### FB-B17 — Full playthrough, both wing orders, balance, softlock audit
Branch: `task/fb-b17-playthrough` · Session: ~2h · Depends: B16

**Goal:** Prove the region: 45-minute first playthrough, either wing order,
no softlocks, boss fair without optionals.

Steps:
1. Timed runs: critical path (target 25–30 min experienced), full 24-room
   (target 40–45 min), west-first and east-first. Record deaths, retries,
   heal/resource economy, boss attempts.
2. Softlock audit: every gate/shortcut/drop/death respawn/flag combination
   (no Verse, no Step, quest incomplete, talisman absent, memory either
   way); required puzzles never depend on optional items.
3. Balance fixes only: enemy HP/damage, telegraph timings, shard values,
   checkpoint placement — no new content. Cut-floor check: if timing/
   quality misses, apply §5 cuts rather than adding polish time.

Out of scope: Circle 1, final art/audio, save/load, weapons/talisman
systems beyond B14 taste.

Done-when:
- [ ] Both wing orders completable; timings recorded vs targets.
- [ ] Zero softlocks in audit matrix; every death respawns somewhere sane.
- [ ] Boss beaten at 5 HP no-optionals; with optionals not trivial (<2 min
      phase-2 melt = retune).
- [ ] Farouk final region verdict: fun / empty spots / ship-as-Phase-One.

Report back: run timings table; deaths/attempts; softlock matrix result;
final verdict; cut-or-keep recommendation per optional room.

AI IMPLEMENTATION PROMPT:
```text
You are the AI implementer for The Last Canticle (Unity). Branch: task/fb-b17-playthrough.
No new content. Support a full-region verification: check every gate/shortcut/drop/death
respawn/flag combination for softlocks (no First Verse, no Beatific Step, Aurelian quest
incomplete, no talisman, memory accept and reject); confirm required puzzles never depend
on optional items; confirm boss beatable at 5 HP with no optional upgrades and not trivial
with them. Apply ONLY balance fixes Farouk specifies (enemy HP/damage, telegraph timings,
shard values, checkpoint placement). Do not redesign rooms or add mechanics/art.
Guardrails: do not merge, task wins on conflict. Verify in Unity each audit case and
report pass/fail per case, files changed, measurements, unknowns. Farouk's timed runs and
play verdict are the acceptance gate, not this report.
```

---

## 4. Gate checklist — Farouk approval (nothing builds before this)

Farouk approves the bundle wholesale or names exceptions. Items marked
**new in D08** were not decided before this pack; the rest restate locked
approvals (§0) so the gate is self-contained.

- [ ] 1. **Re-slice 8 → 17:** provisional THE-54…THE-61 (FB-B01…B08) become
      FB-B01…FB-B17 as in §1/§3, estimates 201–217, Backlog, in the
      First Breach — Build project. Marid edits Linear only after this
      approval, then read-back verifies order. *(new in D08)*
- [ ] 2. **Order:** abilities first (B02 Step, B03 Litany), critical path
      end-to-end by B13, optionals after boss (B14–B15), sweep + playthrough
      last. West/east wing order swappable at B06/B08.
- [ ] 3. **Discard execution (B01):** Sighing Shore scene removed from build
      and its rooms deleted in the B01 PR; PR #10 closed unmerged by Farouk
      on GitHub (Marid cannot merge/close); THE-13 disposition per FB-D00
      (Canceled/superseded, never Done — QA never passed).
- [ ] 4. **Step starting values (B02):** one slab, 1.2s unused lifetime,
      breaks 0.25s after step-off, slab-drop stun 2.0s, grounded press does
      nothing. Tunable at B02 play verdict before geometry locks.
      *(new in D08)*
- [ ] 5. **Litany starting values (B03):** hold + slow-walk 40%, grounded
      only, drain 20 Recollection/sec, 1 HP per 25 spent, interrupt loses
      only spent portion. Tunable at B03 play verdict. *(new in D08)*
- [ ] 6. **Reward values (B14/B15):** talisman = slab lifetime +50%
      auto-equip, no equip UI; R18 +1 max HP; R19 +25 max Recollection;
      R23 +1 max HP. Boss beatable with none of them. *(new in D08)*
- [ ] 7. **Greybox-life numbers (§2)** as Done criteria in every room slice:
      size caps, beat every ≤6u, no flat >6u, reachability arithmetic from
      B02 measurements, greyscale 2-second test, screenshots as proof.
      Reviewer APPROVE never overrides Farouk's emptiness verdict.
- [ ] 8. **Telegraph starting values (§2)** for the 3 enemies, Guardian,
      and Keeper; tunable per slice at Farouk's fairness verdict.
- [ ] 9. **State scope:** in-session flags only; **no save/load** in First
      Breach. Death loses position only. *(new in D08)*
- [ ] 10. **Scope guards:** no new mechanics (wall-jump/crouch/edge-grab/
      crumbling/pistons), no currency/shop/equip UI, no summons/projectile
      boss, no final-art spend before placeholder fun is proven (B17).
- [ ] 11. **Cut rule (§5)** including triggers: a slice needing a third
      session, or B02/B03 feel failing twice, forces a cut review before
      more building — cuts come from optionals, never density/readability.
- [ ] 12. **Session honesty:** 17 slices ≈ 17 Farouk sessions minimum,
      plus fix cycles. No calendar promise; slices are pulled when Farouk
      is ready, one In Progress at a time, description frozen once started.
- [ ] 13. **First pull:** after approval + Linear re-slice read-back,
      FB-B01 moves to Todo; it goes In Progress only when Farouk says he
      is starting. Until then: **no coding.**

## 5. Risks & cut order

| Risk | Where it bites | Mitigation in this pack |
|---|---|---|
| Empty-room relapse (review passes, play feels empty) | Every room slice | §2 measurable template + screenshots + three-emptiness report; Farouk verdict closes rooms, not reviewers |
| Step/Litany feel wrong → all geometry wrong | B02/B03, then R12/R14/boss | Abilities built and measured before rooms; values tunable at B02/B03 verdicts; geometry sized from measured reach |
| 24 rooms ≈ 1.7× old slice, solo part-time | Whole build | 17 honest sessions, critical path first (playable at B13), optionals cuttable without breaking region |
| Boss scope creep | B12/B13 | Phase split across two slices; no summons/projectiles; telegraph/punish numbers; 5 HP no-optional win required |
| Dialogue/quest/flag bugs | B06/B07/B11/B14/B15 | One dialogue system (B06) reused; flag store in B01; B17 softlock matrix |
| AI implementer scope creep / invented mechanics | Every slice | Guardrails repeated per prompt; stop-and-report; task definition wins; PR review vs Done-when |
| Placeholder read as final art (or vice versa) | B01/B16 | Cracked Pilgrim silhouette + palette now; final art Phase 5; proportions/readability fail now, missing animation does not |
| 45-min target missed | B17 | Timed runs both orders; cuts applied instead of polish; critical 25–30 / full 40–45 targets |

**Cut order if slipping** (plan §12, unchanged): R24 vista → R20 repeat
room → R19 roost → Widow NPC (R21 becomes lore-only room) → merge R09+R10.
**Floor: 19 rooms**, still a complete region. Never cut: hub lock
visibility, either wing, Memory 1 choice, boss phase-2 seals, Step
reopening the hub, greybox-life density/readability, the secret/glint per
room. **Cut triggers:** any slice needing a third session; B02 or B03 feel
failing a second play verdict; B17 full run >50 min after balance fixes.
On trigger, Marid brings the cut bundle to Farouk before the next slice
starts — cuts are his PO call, never silent.

## 6. Linear mapping (execute only after §4 approval)

- THE-54…THE-61 (FB-B01…B08 provisional, Backlog) are re-sliced into
  FB-B01…FB-B17 per §3: each issue gets goal, numbered behavior steps,
  out of scope, Done-when checklist, report-back, branch name, and the AI
  IMPLEMENTATION PROMPT from this pack, estimate = 200 + slice number.
- All 17 stay **Backlog** except FB-B01 → Todo after read-back verification.
  Nothing goes In Progress until Farouk starts it; pre-In-Progress audit
  still applies per slice (B02 measurements must be written into later
  room issues before they start).
- This pack does not edit the plan, map, or memory. After Farouk approves,
  Marid records the approval and executes the Linear re-slice, then reports
  the read-back.

## 7. Plain landing

**What this is:** the last design gate. 17 session-sized build slices in
order, each with an AI prompt Farouk can hand his implementer, measurable
Done criteria so rooms cannot pass empty, and a cut plan if time slips.
**What Farouk decides:** the §4 checklist — mainly re-slicing 8 tasks into
17, Step/Litany/reward starting values, no save/load, and the cut triggers.
**What happens next:** Farouk approves (or names exceptions) → Marid
re-slices Linear and verifies by read-back → FB-B01 sits in Todo until
Farouk pulls it. **Nothing is built yet, and nothing builds until he says so.**
