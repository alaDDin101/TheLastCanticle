# First Breach — Design FB-D02 + FB-D03 + FB-D04

Status: DESIGN OUTPUT for Farouk (PO/QA) approval — 2026-12-25. No coding,
no Linear changes from this doc. Canon inputs: `First-Breach-Plan.md`,
`First-Breach-Map.md`. Gemini consulted (see §0); Marid critique/synthesis
below. Gemini proposes, Marid synthesizes, Farouk decides.

## Settled by Farouk (not reopened here)

1. Boss **Keeper of the Last Seal** as-is: soul fused into the barrier,
   2 phases, Phase-2 core seals reached by Beatific Step, victory = breach.
2. **Memory 1 ambiguous, no-stat**: accept/reject changes no stats, gear,
   or access; felt effects only (one Mira line, breach crack colour).
3. Player = **Cracked Pilgrim** (red mantle, ash wrap, vertical crack seam).
4. **Beatific Step** (one slab at a time, drop-stun) + **Litany** heal
   (Recollection; hold to chant while slow-walking, gradual consumption,
   interrupt loses only spent portion) stay.
5. **Old Sighing Shore rooms: discard all.** No geometry reuse/retheme of
   built R01–R03. This supersedes the salvage options in Plan §2/§9/§13.5
   and Map "geometry salvage only" — First Breach rooms are built fresh.
   (Palette/mood as a *higher circle later* is a separate, future question;
   nothing of the Shore is built into this region.)
6. **24 rooms** (16 critical / 8 optional), **19-room cut floor** (§5).

Standing rules kept: player saves his own soul only; required puzzles never
depend on optional items/quests; weapons never gate traversal; hazards =
1 HP + return to last safe ground, never instant death; abilities earned
by quest/boss, not bought; no new movement mechanics in this region.

## 0. Gemini input + Marid critique

Calls via `custom.gemini/bin/review.py` (brief + assignment prompt file):
- Call 1: `gemini-3.8-flash` 503 → `gemini-3.6-flash` 503 → fell back to
  **`gemini-3.5-flash`**, reply truncated mid-table. Usable part: independent
  validation that neither wing requires the other's reward (Step not needed
  for Three Seals; Verse not needed for East drops; both converge at R13).
- Call 2 (narrower): all models failed (timeout / 429 / 503 / 503).
- Call 3: **`gemini-3.5-flash-lite`** (explicit model) replied in full but
  with material errors against canon.

**Accepted from Gemini:** wing-independence validation; checkpoint-spacing
and wing-parity as explicit measurable targets; room size-band + density
minimums as a format; prompts rendered in world-space at the obstacle;
Slab-Weight auto-reset; R13 gate checks Verse/Step flags independently.

**Rejected (canon errors / scope inventions):** 17 min per wing (blows the
45-min budget — Plan pacing stands); Step taught R09 / Litany exam R11
(Step is earned R11, taught there, tested R12); Mira as a combat encounter
with scaling attacks (Mira is NPC/mystery, no fight); "Sighing Shore discard
loop / ghost-echo retrieval" mechanic (discard-all means the rooms are not
built, not an in-game system); cut list R17/R18/R20/R22/R23 (settled cut
order in §5 stands); its 3 Farouk questions (all already settled: Litany
slow-walk chant, discard-all, memory no-stat).

---

## FB-D02 — Region structure + loop

### Loop (unchanged from Plan §3, made testable)

**Explore a wing → hit a lock you can read → learn the rule of this place
from a soul → earn a verse/ability → reopen the hub differently → climb
higher on the barrier.**

- Minute loop: parkour/combat room → mystery beat (chained vs unchained)
  → reward (shortcut / lore / shard / progress) → hub changed.
- Region loop runs twice (two wings, any order), then remix ascent + boss.
  Player ends each wing physically higher than they entered it.

### Structure invariants (acceptance-testable)

| # | Invariant | Test |
|---|---|---|
| S1 | Neither wing requires the other's reward | Fresh save: complete West with no Step; complete East with no Verse |
| S2 | Both wings mandatory, order free | R13 opens only with Verse flag AND Step; each flag checked independently |
| S3 | All 3 hub locks visible on first R04 visit | Screenshot from R04 entry: 2 wing doors + high ledge + locked vault door readable without moving >1 screen |
| S4 | Hub reopened differently after each wing | West return = R08 drop shortcut; East return = land on R04 high ledge; both permanent |
| S5 | Never >3 rooms from hub without a shortcut | Graph check: R08→R04, R12→R04, R13→R04 chain-lift |
| S6 | No softlock | Every wing exit is one-way drop/shortcut home; death → hub or wing-mid shrine; slab/puzzle states reset on room re-entry |
| S7 | Ascent is felt pre-boss | R12 ledge, R13, R14 each end higher than entry; crack light widens toward progress |
| S8 | Optional never gates critical | Critical path completable skipping R17–R24 entirely |

### Pacing budget (first playthrough, median)

| Segment | Rooms | Target | Notes |
|---|---|---|---|
| Act I Waking | R01–R04 | 5–7 min | 3 locks seen by ~min 6 |
| Wing 1 (either) | R05–R08 or R09–R12 | 8–10 min | incl. 0–2 deaths |
| Wing 2 (other) | the other wing | 8–10 min | wing parity: \|West−East\| ≤ 2 min |
| Optional sweep (skippable) | subset of R17–R24 | 0–9 min | ~1/3 of time if fully explored |
| Gate + ascent | R13–R15 | 5–7 min | incl. Slab-Weight |
| Boss + breach | R16 | 6–10 min | 2–4 attempts expected |
| **Total with optionals** | | **42–48 min (target 45)** | critical-only: 32–38 min |

Checkpoint spacing: shrines at **R04, R06-area (West-mid), R10 (East-mid),
R13, R15**. Max gap ≤4 critical rooms or ≤4 min of first-time play,
whichever is hit first; boss retry run R15→R16 ≤30 s. Death loses position
only (resource resets per current rules).

### FB-D02 acceptance criteria

- [ ] S1–S8 all pass in greybox playthrough, both wing orders.
- [ ] Median first playthrough 42–48 min with optionals; neither wing
      exceeds the other by >2 min for the same player profile.
- [ ] Player can state, unprompted at R13, what both locks needed and
      where each key came from (locks were read, not stumbled through).
- [ ] Farouk play verdict: hub returns feel like progress, not backtracking
      (his verdict outranks reviewer approval).

---

## FB-D03 — Room map

Graph, names, gates: `First-Breach-Map.md` (unchanged). This section adds
the measurable build spec per room. **All rooms built fresh** (settled #5).

### Measurement basis (lock before building R09+)

Measure in Test Room first, record in the build task: **J** = max jump
height (units), **D** = max horizontal jump distance at run speed,
**S** = Step-assisted max reach height. Until measured, no room geometry
is final. Reachability bands:

- Normal required ledge: ≤ 0.85 J. Normal required gap: ≤ 0.80 D.
- Step-required ledge: 1.15 J – 0.90 S (impossible without Step, comfortable
  with it — never pixel-perfect). Step-required gap: 1.10 D – 0.90 ×
  Step-gap reach.
- Optional hard jump (e.g. R19 pre-Step route): ≤ 0.95 D, failure = hazard
  rule (1 HP + safe ground), never death or softlock.
- Slab: exactly one at a time; breaks on step-off or short timer; cannot
  stack. Slab-Weight plate holds only while slab rests on it; slab/plate
  state resets on room exit/re-entry (no permanent misplacement).

### Size + density bands (anti-empty-room standard)

Screen = camera viewport at gameplay zoom. Compact by default (PR #9/#10
lesson: oversized/flat/empty failed QA).

| Room type | Size band | Density minimums |
|---|---|---|
| Tutorial R01–R03 | 1.0–1.6 screens wide, 1 screen tall | ≥3 platform levels or obstacles; 1 new verb per room; prompt before each obstacle |
| Hub R04 | 1.6–2.2 screens wide, 1.5 tall | shrine + 3 locks + crack-light landmark visible; 0 enemies |
| Wing rooms R05–R12 | 1.2–2.0 screens, ≤2 tall (R10 shaft: ≤3 tall) | ≥5 platforms/decision points; ≥1 enemy or puzzle/NPC beat; ≥1 mystery/lore beat |
| Gate/ascent R13–R15 | 1.2–2.0 screens | R13 gate readable in 1 screen; R14 ≥6 Step decision points |
| Boss R16 | 1 arena screen (no scroll during P1) | 3 P2 core seals at Step heights, each ≤0.90 S from a safe island |
| Optional R17–R24 | 0.8–1.5 screens | 1 reward + 1 beat; R24 vista exempt from enemy/platform minimums |

Universal density rules, every room:
- No empty traversal stretch >5 s of running with no platform change,
  enemy, interactable, lore beat, or light/silhouette change.
- Something to do in every room: fight, jump decision, puzzle, NPC,
  secret, or vista beat. A pure corridor room fails review.
- Greybox-life from day one: background silhouettes + fog/light layer +
  crack-light direction + ≥1 ambient motion (falling souls, upward ash,
  chain sway) per room — as acceptance numbers, not polish.
- Greyscale test: player, exits, hazards, enemies findable in ≤2 s.

### Per-room spec (critical)

| # | Room | Size | Content / density | Gate in → out |
|---|---|---|---|---|
| R01 | Pit of First Waking | T | Wake, broken chain; run + jump prompts before obstacles; 0 enemies | — → R02 |
| R02 | Gallery of Repeated Falls | T | Jump, spikes/pit (1 HP + safe return); falling-souls bg loop | jump → R03 |
| R03 | The Unchained Stair | T | 1× The Repeated (attack teach); unchained soul crosses, exits up | attack → R04 |
| R04 | Threshold of Listening | Hub | ★ shrine, heal teach; 2 wing doors + high ledge (Step) + vault door (quest key) + great crack | hub ⇄ wings; ledge→R13 route |
| R05 | Cells of the Counted | W | Seal-Bearer intro + Repeated; counting cells; R20 mural hint | — → R06; branch R20 |
| R06 | Ledger Without Names | W | Aurelian, name beat #1, quest given; ★ West-mid shrine nearby | — → R07; branches R21/R18 |
| R07 | Vault of Sealed Mouths | W | Puzzle 1 Three Seals: strike 3 bells in soul-taught order (clue in R05/R06 + carved on wall); wrong = toll reset, 0 damage; ≤2 min solve | puzzle → R08 |
| R08 | Chamber of the First Verse | W | Memory 1 accept/reject (no-stat) + First Verse; drop shortcut → R04 | Verse; exit drop home |
| R09 | Span of Broken Teeth | W | Chained platforms over spike trench; Calcified Wing intro over gap | parkour → R10 |
| R10 | The Hanging Road | W shaft | Vertical chain-platform climb; air-attack; heal-under-pressure; ★ East-mid shrine | climb → R11; branch R19 |
| R11 | Trial of the Empty Step | W | Verse Guardian (elite Seal-Bearer) → **Beatific Step**; safe practice pit in-room | Step earned → R12 |
| R12 | Ledge of Returning | W | Step gauntlet over safe floor; land on R04 high ledge; shortcut opened | Step → R04 ledge; branch R22 |
| R13 | Gate of Two Witnesses | G | ★ shrine; Verse chant + Step to seal; sparse Seal-Bearer; chain-lift → R04 after opening | Verse+Step → R14 |
| R14 | Ascent of the Barrier | G | Remix exam: Step parkour + Puzzle 2 Slab-Weight + 3 enemy types sparse; secret crack → R24 | Step+puzzle → R15 |
| R15 | Antechamber of Eternity | G | ★ last shrine; Mira, name beat #2, lore boss warning; retry ≤30 s | — → R16 |
| R16 | The Breach Itself | Arena | Keeper P1 chain/shield language → P2 Step core seals; victory exit UP; region revisitable | boss → ascent |

### Per-room spec (optional)

| # | Room | Gate | Reward |
|---|---|---|---|
| R17 | Cistern of Ash (below hub) | Step | Auto-equip talisman taste: visible Step effect, no equip UI |
| R18 | Cell of the King Who Wasn't | Aurelian quest | Lore + health shard |
| R19 | Roost of Calcified Wings | From R10: Step or hard jump (≤0.95 D) | Combat challenge, resource shard |
| R20 | The Room That Repeats | From R05 | Puzzle 3: 3 doors, wrong loops to entry; mural hint R05; flavour fragment, no accept/reject |
| R21 | Shrine of the Uncounted | From R06 | Toll-Keeper's Widow NPC, lore/quest turn-in; no shop/currency |
| R22 | High Gallery of Names | Step, from R12 | Names wall (both NPC names for you); Aurelian quest item |
| R23 | Vault Beneath the Gate | Vault key (Aurelian quest via R22) | Talisman/health upgrade; never gates progress |
| R24 | The Outer Dark | Secret crack in R14 | Vista of circles above; mystery only, no exit required beyond return |

### Template reuse (buildability, solo part-time)

4 templates, redressed — not copied layouts: **cell** (R05/R18/R21),
**span** (R09/R12/R14 sections), **shaft** (R10/R14 climb), **arena**
(R11/R16). Same collision/camera/transition setup per template; identity
from silhouettes, light, enemy/NPC placement. Target: no room needs a
unique mechanic; puzzle primitives only = melee-struck bells, slab-as-
weight, door-loop.

### Riskiest rooms (Marid assessment)

1. **R14** — Step + Slab-Weight + enemies stacked: highest softlock/
   frustration risk. Mitigation: build Step in Test Room first; plate/slab
   reset on re-entry; checkpoint or safe ground before the exam sequence.
2. **R11** — Guardian fight + ability grant + teaching in one room.
   Mitigation: practice pit separated from arena; Step usable immediately,
   first required Step jump is over safe floor.
3. **R04** — 3 locks + shrine + landmark in one read. Mitigation: S3
   screenshot test before dressing; locks distinguished by light/shape.
4. **R07** — clue fairness (order must be learnable, not guessed).
   Mitigation: clue in R05/R06 behaviour AND carved in R07; wrong order
   costs nothing.
5. **R16** — P2 seal heights vs unbuilt Step reach. Mitigation: seal
   heights locked only after S is measured; ≤0.90 S from safe islands.

### FB-D03 acceptance criteria

- [ ] J/D/S measured and recorded before R09+ geometry locks.
- [ ] Every room meets its size/density band; no >5 s empty stretch;
      greyscale 2 s test passes.
- [ ] All required jumps inside reachability bands (verified by play, not
      by eye); Step gates impossible pre-Step, comfortable post-Step.
- [ ] Graph invariants S5/S6/S8 pass; optional gates match table exactly.
- [ ] Farouk play verdict per wing: rooms feel alive, not empty (walking /
      look / nothing-to-do all checked).

---

## FB-D04 — Player kit + tutorial design

### Kit in this region (nothing else is taught or required)

Run, variable jump (coyote + buffer), melee attack (ground + air), heal,
Beatific Step, interact/talk, memory accept/reject. **Not in region:** no
wall-jump/crouch/edge-grab/crumbling tiles/pistons; no directional-attack
dependency (up/down attack remains Farouk's open decision — no room,
enemy, or puzzle here may require it; Calcified Wing is hittable with
existing ground/air attack + slab stun); no weapon swap, talisman equip UI,
currency, or shop.

### Teach order (practice → test → exam, spaced)

| Verb | Taught (safe) | Tested | Examined |
|---|---|---|---|
| Run/jump | R01 prompts before obstacles | R02 pits/spikes | R09 span, R10 climb |
| Hazard rule (1 HP + safe return) | R02 first pit, forgiving placement | R09 spike trench | R14 trench + enemies |
| Attack | R03 vs 1× The Repeated, flat ground | R05 Seal-Bearer shield rules | R11 Guardian, R13/R14 mixes |
| Air attack | R09/R10 vs Calcified Wing over gap (safe-ground return below first encounter) | R10 climb | R14, boss P1 jump-overs |
| Heal | R04 shrine, no enemies, resource granted for the lesson | R10 heal-under-pressure (cover present) | Boss attempts (R15 shrine retry loop) |
| Talk/quest | R06 Aurelian (optional quest, clearly optional) | R22→R06 turn-in → vault key | — (never required) |
| Puzzle observation | R05/R06 counting/gesture clue | R07 Three Seals | R14 Slab-Weight (new primitive, same observe-first rule) |
| Memory accept/reject | R08, full-screen, no timer, no-stat stated by design (no numbers shown) | R20 fragment (flavour, no choice) | Ending logic later — not this region |
| Beatific Step | R11 practice pit immediately after grant | R12 gauntlet over safe floor → hub ledge payoff | R13 seal, R14 exam, boss P2 seals |
| Slab drop-stun | R11/R12 optional dummy/enemy placement (taught as possibility, not required) | R07/R14 if Step-first / ascent | Boss P2 (slab as tool, per Slab-Weight lesson) |

Order-freedom guard: West-first players meet Three Seals with no Step
(solvable by melee only — verified S1); Step-first players may stun in
R07 but cannot skip the bell order. Heal is taught at R04 **before** either
wing, so both orders have it.

### Heal: placeholder → Litany transition

Region must work with either heal; do not block region build on Litany.
- Teach **whichever heal is built** at R04, once, in safety. Never teach
  both systems in the region.
- Placeholder (built): resource 0–100, +20/landed hit, cost 50 up front,
  ~1 s channel, no move/attack, interrupt keeps resource spent, respawn
  resets to 0. R10 pressure moment must be survivable with these numbers:
  cover within 1 screen, no enemy can reach the cover spot in <1.5 s.
- Litany (when scheduled): hold to chant while slow-walking, Recollection
  consumed gradually, interrupt loses only spent portion. Delta re-teach =
  one shrine prompt + Mira's line (heal = remembering); R10/R16 tuning
  rechecked, geometry unchanged.
- Resource economy check: a player landing ≥3 hits per wing room can afford
  ≥1 heal per 2–3 rooms without farming; R03 dummy-style farming is not
  available (no infinite resource source in tutorial rooms).

### Prompt rules

- Prompt appears **before** the obstacle it teaches, in world-space at the
  obstacle, readable at gameplay zoom; never first shown mid-jump/mid-fight.
- One new verb per room maximum (R01 run+jump is the sole exception, spaced
  by ≥1 screen).
- Prompts fade permanently after 2 successful uses of the verb; reappear
  after death in the teaching room only.
- Keyboard + gamepad glyphs both shown/correct (input device aware).
- No tutorial text explains lore/mystery (unchained soul, names, Keeper);
  mystery is shown, verbs are taught.

### Tutorial acceptance numbers (first-time player, greybox)

| Gate | Target |
|---|---|
| R01–R03 completion | ≤5 min, ≤1 death, no external help |
| First heal at R04 | succeeds ≤2 attempts; player can say what it cost |
| Three Seals R07 | solved ≤3 min, ≤4 wrong-order resets, clue cited unprompted |
| Step practice R11→R12 | first Step jump ≤3 attempts; R12 gauntlet ≤2 falls to safe floor |
| Memory choice R08 | player understands it is a choice with no right answer (ask after: no stat expectation) |
| Boss P1→P2 | player attempts Step to seals without prompting by attempt 2 |

Farouk is QA, not the first-time sample (he knows the design): numbers are
checked on his fresh runs for friction + any available fresh tester;
reviewer approval alone does not pass tutorial gates.

### FB-D04 acceptance criteria

- [ ] Teach/test/exam table holds in build; no verb required before taught.
- [ ] No content requires directional attack or any unbuilt mechanic
      except Step/Litany as specified; region completable with placeholder
      heal.
- [ ] Prompt rules verified by screenshot pass per teaching room.
- [ ] Acceptance numbers met or rooms iterated — not waived by reviewers.

---

## 5. Risks & cuts (D02–D04 scope)

| Risk | Mitigation / trigger |
|---|---|
| 24 rooms ≈1.7× old slice, solo part-time | Templates (§D03), wing-sized build tasks, cut floor below; >6-month slip → cut rule (settled) |
| Step unbuilt but gates R12–R16 | Test Room build + J/D/S measurement before locking R14/R16 geometry |
| Litany unbuilt | Placeholder-heal path specified; Litany is a delta, not a blocker |
| Empty-room relapse | Density bands + >5 s rule + greyscale test as acceptance, Farouk verdict final |
| Wing imbalance (one order much harder/longer) | Parity target ±2 min; S1 test both orders before dressing |
| Copy-risk (mask/nail/bench reads) | Cracked Pilgrim settled; whip arc, glyph slab, chant heal, sealed-floor ascent are ours |

**Cut order if slipping (settled floor):** R24 vista → R20 repeat room →
R19 roost → Widow NPC (R21 becomes lore room) → merge R09+R10.
**Floor: 19 rooms**, still complete. Never cut: hub lock visibility,
either wing, Memory 1 choice, boss P2 seals, Step reopening the hub,
heal teach at R04.

## 6. Open questions for Farouk (max 3)

1. Approve D02–D04 specs as the build basis (pacing, density bands,
   reachability bands, tutorial numbers), or amend which numbers?
2. Directional attack (up/down incl. pogo) in Phase One? D02–D04 are
   designed to need **no** answer — "no" costs nothing here; "yes" adds
   animation/combat scope in FB-D05/D07, not room redesign.
3. Fresh-tester access for tutorial numbers, or Farouk-only QA with the
   numbers as friction checks? (Affects how strictly §D04 gates are read.)
