# First Breach — Design FB-D05 / FB-D06 / FB-D07

**Enemies + boss · NPCs, memories, lore · Art, audio, greybox-life standard v2**
For *The Last Canticle*, first region **First Breach** (24 rooms).

Status: DESIGN OUTPUT for Farouk (Product Owner + QA + developer) to approve,
amend, or reject. Marid (project manager + co-designer) wrote and synthesized
this; Gemini (designer) was consulted once for this document and critiqued the
draft numbers, placeholder approach, and greybox criteria (§0.3). Nothing here
edits Linear, the plan, or memory. Coding stays gated behind FB-D08 and
Farouk's approval of the whole plan. Farouk's play verdict outranks every
number and reviewer opinion in this document.

Companion documents: `First-Breach-Plan.md`, `First-Breach-Map.md` (same
folder). Where this document and the plan disagree on a detail inside
FB-D05–D07 scope, this document is the newer, more specific proposal and the
disagreement is flagged; the plan is not silently rewritten.

---

## 0. Settled inputs (not reopened here)

### 0.1 Approved by Farouk

- **Boss: Keeper of the Last Seal, as-is** — a soul fused into the barrier,
  two phases, Phase 2 core seals reached by Beatific Step, victory is it
  letting go / breaking open, exit upward. Beatific Step is earned earlier
  (R11 Verse Guardian), not from this boss.
- **Memory 1 is ambiguous, accept/reject, no stat effect** — no buff, gear,
  or lockout either way. Endings grow from memories accepted / rejected /
  unfound.
- **Player: the Cracked Pilgrim** — crimson mantle, Scourge whip, ash-linen
  wrap with a black crack seam, **no white mask**.
- **Beatific Step and Litany stay** — glyph-slab double jump (one slab at a
  time, drop-stun) and Recollection-fuelled slow-walk chant heal (gradual
  consumption, interrupt loses only the spent portion).
- **Old Sighing Shore rooms are discarded** — no built R01–R03 geometry is
  imported into First Breach. Chains, glyphs, and bells appear below only as
  native First Breach motifs, not as salvaged rooms. The Sighing Shore
  grey-green mood is not this region's palette.
- **24 rooms** (16 critical / 8 optional), hub + two wings in any order,
  ~45-minute first playthrough.

### 0.2 Standing rules this design obeys

- Player saves **his own soul only**; never absolves/saves other souls.
  NPCs talk, give quests/wishes/rewards, may give abilities. No shop or
  currency in this region.
- Amnesia/ambiguity is central: conflicting names, incomplete memory, no
  confirmation of identity, guilt, or real-Hell-vs-self-made-loop.
- Hollow Knight / Silksong are quality bar and genre inspiration only.
  Identity systems (abilities, heal, weapon, art, soul handling) are ours.
- Hazards cost 1 HP + return to last safe ground, never instant death.
  Required puzzles never depend on optional items/quests. Weapons never
  gate traversal. Abilities are earned, not bought.
- No new movement mechanics, no summons, no tracking projectiles, no
  dialogue trees, no inventory/equip UI in this region.
- Solo part-time build (~2 h/day): 3 enemy types + 1 elite variant + 1 boss,
  AI and animation reused wherever the fiction allows.

### 0.3 Gemini consultation and Marid synthesis

Gemini (via `custom.gemini/bin/review.py`; `gemini-3.8-flash` and
`gemini-3.6-flash` returned HTTP 503, fell back to `gemini-3.5-flash`)
critiqued Marid's draft of the numbers and criteria below. Disposition:

| Gemini point | Marid decision | Why |
|---|---|---|
| Phase 2 seals 4 HP each is tight; use 3 HP each (21 HP total fight) | **Accepted** (§1.7) | Seal hits are positioning hits under chain pressure, not free punish hits; 3 hits/seal keeps the successful fight near 2.5–3 min |
| Freeze attacks during floor-crack transition; fixed safe islands, not dynamic hazards | **Accepted**, made explicit (§1.7) | Already intended; now a written fairness rule |
| Aurelian quest must reuse existing interact/door/text only | **Accepted** (§2.2) | Optional quest must not buy new systems |
| Add entry-sightline, landing-headroom, telegraph-contrast criteria | **Accepted** (§3.7) | All three are screenshot-measurable; they target the exact "empty/flat/unreadable" failure |
| ">4 s empty run" and "≥3 room ingredients" are hard to measure | **Accepted as a measurement problem, kept as criteria** with a measurement method each (§3.7) | Timed traversal and per-room ingredient tagging make both checkable; dropping them would drop the anti-empty-room lesson |
| Frontal shield clang should grant +5 Recollection so struggling players are not starved | **Rejected** (§1.2) | It is farmable (hit shield, retreat, repeat = infinite heal fuel, including before the Guardian) and teaches the wrong lesson ("hit the shield"). Anti-starvation is instead structural: slam cycles repeat, the stuck window lowers the shield, nearby Repeated/Wings pay resource, shrines are close, and no fight requires a heal to be winnable |
| Calcified Wing should drop like a stone (no tracking) | **Partly accepted** (§1.5) | No tracking after lock is adopted; the dive stays a locked diagonal, not a vertical drop, because a vertical drop is a different behaviour and would not pressure jump timing over gaps |

Everything else below is Marid co-design built on the approved plan/map and
the design-16 art document, with Gemini's accepted points folded in.

### 0.4 Balance baseline (built kit these numbers assume)

| Player value | Assumed | Source / note |
|---|---|---|
| Health | 5 HP | Built |
| Scourge damage | 1 per landed hit | Built attack; all enemy HP below is in hits |
| Recollection | +20 per landed damaging hit, 0–100 | Built placeholder values; Litany keeps the economy, changes the spend |
| Heal | 1 HP per 50 Recollection, gradual, slow-walk chant | Litany identity; 3 landed hits (60) earn one heal with 10 spare |
| Invincibility | ~1 s after taking damage | Built |
| Death | Respawn at last seal-shrine, Recollection resets to 0 | Built rule; therefore every boss/mini-boss must let the player earn a heal inside the fight |
| Attack directions | Horizontal only (ground + air), facing locked at swing start | Built. Up/down attack is **not** assumed anywhere below; every airborne target is hittable with a horizontal air swing (§3.8, open decision) |
| Beatific Step | One slab, breaks after step-off / short timer, drop-stun | Settled; slab-drop on a regular enemy stuns, on a boss seal counts as 1 hit, on the Keeper's body does nothing (§1.7) |

Units: timings in seconds; distances in **player-heights (PH)** so they stay
true whatever the final sprite scale is. Speeds are relative to player run
speed (1.0×). All numbers are **starting values for build tasks to implement
and Farouk's playtest to tune** — they are proposals until he plays them.

---

# FB-D05 — Enemies + boss

## 1.1 Combat language (shared by every enemy)

Theme split readable in silhouette before any behaviour is learned:
**chained/repeating = tortured forever; shielded wardens = the barrier's
servants; winged/unchained = not forever, and dangerous anyway.**

- **Bodies:** black crust, white crack seams, no red, no faces. The player
  is the only red, solid, human thing in a combat room.
- **Telegraph grammar (never broken in this region):** seams flare white +
  body stills + one distinct sound, *then* the strike. Minimum telegraph
  0.45 s for the fastest attack in the region; boss telegraphs are longer.
  Gold is never an enemy colour; hazard blue-white is never an enemy colour.
- **Damage:** every enemy attack and contact hit in First Breach deals
  **1 HP**. Difficulty comes from pattern, placement, and combinations —
  never from a 2-damage spike in region 1. (Later regions may revisit this;
  First Breach teaches, it does not tax.)
- **Contact rules:** a patrolling/hovering enemy body deals contact damage;
  a stunned enemy deals none; the Seal-Bearer's shield face deals none
  (standing against the shield is safe, standing in the slam is not); idle
  boss chains deal none, only active sweeps/slams do; NPCs and background
  souls never deal damage. If it cannot hurt you, it must not look like it
  can; if it can, its seams say so.
- **Hurt feedback:** seams flare white, stone chips burst, brief hitstop,
  enemy staggers per its stagger rule (§1.3–1.5). Blocked hits clang with a
  spark and **no** Recollection and **no** stagger.
- **Death:** crumble to ash + one pale-gold Recollection mote drifts to the
  player (the +20 is credited on the landed hits, the mote is the visual
  receipt — no soul-currency drops, nothing to pick up or lose).
- **Player knockback:** small, away from the source, and it can never cause
  a second damage event by itself: during the ~1 s invincibility, hazard
  contact returns the player to last safe ground **without** extra damage.
  One mistake costs 1 HP, always.
- **Aggro fairness:** no enemy can damage the player within the first 1.5 s
  after room entry; no enemy spawns on a camera edge or on a landing tile;
  every combat room has a visible safe entry tile. Enemies activate on
  sight/range triggers placed inside the room, not on room load.
- **Respawn/farming:** regular enemies respawn when the player rests at a
  seal-shrine, not on room re-entry (no doorway farming loop). Verse
  Guardian and Keeper never respawn. Optional challenge rooms (R19) reset
  on shrine rest like regular enemies.
- **Simultaneous-aggro caps:** Act I max 1; each wing max 2; R14 and R19
  max 3, staggered by triggers so the third joins after the first is
  engaged or dead — never three fresh telegraphs at once.

## 1.2 Economy check (why these HP values)

3 landed hits = 60 Recollection = one Litany heal. So: a 3 HP enemy pays
exactly one heal across its life; a 6 HP enemy pays two, split across two
punish windows; the boss's punish windows each allow 3 hits, so a player
who enters at 0 Recollection (the normal case after a death) can earn a
heal in the first window and spend it in the calm after it. No fight in the
region requires entering with stored resource. Shield clangs pay nothing
(§0.3), so resource always means "I landed a real hit."

## 1.3 The Repeated — forever souls (intro R03)

Low, wide, horizontal silhouette; drags a broken chain that is still
attached to nothing. It is not hunting you. It is doing what it does
forever, and you are standing in the loop.

| Property | Value |
|---|---|
| HP | **3** (3 Scourge hits) |
| Damage | 1 (contact or lunge) |
| Patrol | One fixed path between two points, 0.35× run speed, turns at ends with a 0.6 s pause; ignores the player outside its lane |
| Lunge trigger | Player on its floor level, in front, within ~2.5 PH |
| Telegraph | **0.45 s** — stops, crouches, seams flare, chain drags (dry scrape sound) |
| Lunge | 0.35 s at ~1.6× run speed, straight, no tracking after telegraph start |
| Recovery | **0.8 s** still, seams dim — punish window (2–3 hits) |
| Cooldown | ≥1.2 s of patrol before it can lunge again |
| Stagger | Flinches on every landed hit (interrupts patrol, not a started lunge); slab-drop stun 2.0 s |
| Recollection | +20 per landed hit (60 total) |

Teaching job: *attack exists, telegraphs exist, recovery is when you hit.*
First one (R03) is alone on flat safe ground with the attack prompt before
it, and the unchained soul walks past during/after this fight (§2.6) so the
region's question lands inside its first combat. Later placements pair it
with terrain (R05 cells, R14 ascent), never with a second Repeated lunging
from the opposite side at the same time.

## 1.4 Seal-Bearer — wardens of the barrier (intro R05)

Top-heavy block silhouette; carries a stone tablet shield with a seal glyph.
Slow, patient, procedural — a lock that walks.

| Property | Value |
|---|---|
| HP | **6** (6 landed damaging hits) |
| Damage | 1 (slam only; shield face and body contact deal none — see §1.1) |
| Movement | Advances toward player at 0.25× run speed when in range; otherwise stands at post. Turns slowly (0.5 s) — circling behind it is a real option |
| Shield | Blocks all frontal melee: clang, spark, 0 damage, **0 Recollection**, no stagger. Side/back hits count normally |
| Slam trigger | Player in front within ~2 PH |
| Telegraph | **0.6 s** — tablet raised overhead, seams flare, low stone groan; slam target is the floor tile in front of it, fixed at telegraph start |
| Slam | Fast overhead strike; small dust burst; no shockwave, no floor hazard left behind |
| Recovery | Tablet **sticks in the floor 1.2 s**, shield lowered — frontal hits now count. Punish window (2–3 hits) |
| Cooldown | ≥1.5 s before next slam; re-raises shield as recovery ends |
| Stagger | No flinch from single hits (it is stone); slab-drop stun **2.5 s**, shield down — the Step-first player's reward in R07/R13/R14 |
| Recollection | +20 per landed damaging hit (120 total); clangs pay 0 |

Teaching job: *some things cannot be hit from the front; bait, dodge,
punish; later, the slab is also a weapon.* Two clean bait cycles kill it
(3 + 3 hits) and pay two heals across the fight, which is generous on
purpose for the first shield enemy. Intro (R05) is alone with room to
circle; the counting cells behind it (§2.6) make the room a lore beat as
well as a combat lesson.

## 1.5 Calcified Wing — the unchained things (intro R09)

Vertical teardrop silhouette: a hanging seal fragment with calcified wings,
no face, seams like a cracked bell. It is not chained to anything, which is
exactly why it is frightening.

| Property | Value |
|---|---|
| HP | **2** (2 hits; one air hit + one punish hit is the intended kill) |
| Damage | 1 (contact or dive) |
| Hover | Holds a home point, slow bob; drifts toward player horizontally at 0.3× run speed only while player is below/near its lane, never leaves its room zone |
| Dive trigger | Player within ~4 PH horizontally and below hover height |
| Telegraph | **0.5 s** — rises slightly, wings fold, seams flare, thin ceramic chime; dive direction locks at telegraph end |
| Dive | Straight locked diagonal at ~1.8× run speed toward the locked point; **no tracking** after lock; passes through the player's old position if they move |
| Recovery | **1.0 s** low hover at dive end (within horizontal swing reach from the floor/platform) — punish window; then climbs back to home point |
| Cooldown | ≥1.5 s at home point before next dive |
| Stagger | Flinches on hit; slab-drop knocks it to the ground, stunned **2.0 s** |
| Recollection | +20 per landed hit (40 total) |

Teaching job: *air-attack and jump timing; the unchained are not safe.*
Placement law: the first Wing (R09) dives across a **safe platform**, so
the lesson costs at most 1 HP and never a pit fall. Only after that may
Wings guard gaps (R10, R14, R19), and even then the dive lane must cross a
landing the player can reach, the recovery hover must be hittable, and
being hit mid-jump must not chain into hazard damage (§1.1 knockback rule).
Never two Wings diving simultaneously; a second Wing waits at its home
point until the first recovers.

## 1.6 Verse Guardian — elite Seal-Bearer (R11, earns Beatific Step)

Same AI, same silhouette family, visibly more seal-rings and a taller
tablet. Reuse is the point: the player already knows this language, so the
test is execution, and the reward (Beatific Step) is taught in the same
room's safe practice pit immediately after.

| Property | Value |
|---|---|
| HP | **9** (three clean punish windows) |
| Damage | 1 |
| Differences from Seal-Bearer | Telegraph **0.5 s** (was 0.6); recovery **1.0 s** (was 1.2); **second slam**: after the first stuck recovery, if the player is still in front, it rips the tablet free and slams again with a 0.45 s telegraph — the combo is the new lesson, telegraphed like everything else |
| Slab stun | N/A — the player does not have Step yet; this fight is why they get it |
| Arena | Flat floor, no hazards, checkpoint before the room, practice pit in-room after victory |
| Recollection | +20/hit (180 total across the fight) |

Anti-frustration: death returns the player to the wing-mid shrine with the
Guardian reset; no enemy gauntlet between shrine and arena on retry.

## 1.7 Boss — Keeper of the Last Seal (R16, approved as-is)

A soul fused **into** the barrier: torso of broken seal-rings, chain arms
anchored to the arena walls, no head, a seal disc where the face should be.
It does not guard the gate. It **is** the gate. Beating it proves "not
forever" exists and asks whether the Keeper chose this or was chosen.

**Arena:** fixed camera, one screen wide, flat floor in Phase 1, Keeper
fused into the great crack in the back wall, chains anchored left and
right. Checkpoint at R15; retry run under 30 s with no enemies between
shrine and arena. No summons, no projectiles, no adds — ever, in either
phase.

### Phase 1 — the lock holds (12 HP pool)

The tablet-shield front covers the torso: frontal hits clang for 0 damage
and 0 Recollection (Seal-Bearer rules, scaled up). Damage is dealt to the
**exposed core / lowered seal disc** during recovery windows.

| Attack | Telegraph | Strike | Recovery / punish |
|---|---|---|---|
| **Low chain sweep** — chain drags along the floor across the arena; jump it | **0.7 s**: chain rattles, sparks drag on stone, seams flare; sweep height is visibly floor-level | Chain crosses at floor height, one direction, fixed speed; contact 1 HP | 0.8 s chain retract; no punish (positioning attack) |
| **Overhead chain slam** — chain arm rises and slams a floor tile | **0.8 s**: arm raises, target tile shown by a crack-line of pale dust, groan rises; target locks 0.3 s before impact, no tracking after lock | Slam, dust burst, chain **sticks in floor** | **1.4 s stuck**: seal disc lowers, core exposed at swing height — 3 hits = 60 Recollection = one heal earned |
| **Shield front** (passive) | — | Clang, 0 damage, 0 Recollection | Teaches: wait for the window, exactly as R05 taught |

Pattern rules: attacks alternate with ≥1.2 s calm between them; never the
same attack 3 times in a row; a slam is guaranteed at least every third
attack so punish/heal windows cannot starve; the first attack of the fight
is always a low sweep (the jump lesson, cheapest to read). Four clean
windows (4 × 3 hits) end Phase 1 in roughly 60–80 s.

### Transition (Phase 1 pool empty)

The Keeper tears partly free of the wall. Seal disc cracks, pale light
floods the arena, floor cracks open into **fixed** spike gaps with safe
islands. **All attacks freeze during the transition** (~3 s): no sweep, no
slam, player cannot be damaged, player may heal. The floor layout after
the transition never changes again — islands are terrain to learn, not a
random hazard. This is the first full light in the game; let it breathe.

### Phase 2 — the lock breaks (3 core seals × 3 HP = 9 HP)

Three core seals are exposed at three heights: **low** (jump + air swing),
**mid** (Beatific Step from floor/island), **high** (Beatific Step from the
raised island). Every seal centre is within verified Step reach minus a
safety margin (§3.7 reachability rule) and hittable with a horizontal
swing. Destroying seals is destroying the lock, not draining a health bar:
each seal break visibly widens the crack and brightens the arena.

| Attack | Telegraph | Strike | Recovery / punish |
|---|---|---|---|
| **Low sweep** (as Phase 1) | 0.7 s drag-spark | Floor height; jump — but mind the spike gaps; islands are the safe jump/land spots | 0.8 s retract |
| **High sweep** — chain crosses at head height; **stay grounded**, do not jump | **0.7 s**: chain rises to head height first, higher-pitched rattle; height difference is visible before it moves | Head height across arena; contact 1 HP | 0.8 s retract |
| **Overhead slam** (as Phase 1) | 0.8 s, target locks 0.3 s before impact | Sticks in floor/island | **1.1 s stuck**, core exposed; core hits in Phase 2 pay Recollection but deal no seal damage — seals are the only progress |
| **Seal break** (player-caused) | — | Seal shatters, light burst, Keeper recoils | **3 s calm**: no attacks; guaranteed Litany heal window after every seal |

Pattern rules: low/high sweeps alternate in a readable rhythm (never two
high sweeps in a row without a low or slam between, so "jump / don't jump"
stays a decision, not a coin flip); slam guaranteed at least every third
attack; slab-drop on a seal counts as 1 seal hit + 20 Recollection (the
Slab-Weight lesson paying off), slab-drop on the Keeper's body breaks
harmlessly — no stun, no cheese, no punishment for trying.

**Totals:** 12 + 9 = **21 landed hits**, successful fight **2.5–3.5 min**,
expected 2–4 attempts on first playthrough, every attempt starts at full
HP from R15 with a heal earnable in the first punish window.

### Victory

The Keeper does not die. On the third seal it **lets go**: chains slacken,
the disc opens like an eye closing in reverse, the barrier splits upward
and the first true light falls in. Chained souls in the background keep
repeating. Unchained souls walk toward the crack — and stop, watching you.
You ascend alone through the ceiling of Hell. The crack's colour reflects
Memory 1 (§2.5): warm gold if accepted, pale ash-white if rejected. The
region stays revisitable; the Keeper does not respawn, and the arena
afterwards is a quiet, lit room with slack chains (a place changed by what
you did, readable without a cutscene).

## 1.8 Placement and difficulty curve (all 24 rooms)

Counts are starting placements for build tasks; caps from §1.1 apply.

| Room | Enemies | Job in the curve |
|---|---|---|
| R01 Pit of First Waking | — | Wake, broken chain, move |
| R02 Gallery of Repeated Falls | — (background souls) | Jump, hazards |
| R03 Unchained Stair | 1 Repeated | First combat, alone, safe floor |
| R04 Threshold of Listening (hub) | — | Shrine, heal tutorial, three locks visible. Hub is always safe |
| R05 Cells of the Counted | 1 Seal-Bearer, then 1 Repeated (staggered) | Shield lesson; counting cells |
| R06 Ledger Without Names | — (Aurelian) | NPC room is safe |
| R07 Vault of Sealed Mouths | — | Three Seals puzzle; no combat during a required puzzle |
| R08 Chamber of the First Verse | — | Memory 1; quiet room |
| R09 Span of Broken Teeth | 1 Calcified Wing over safe platform | Wing lesson |
| R10 Hanging Road | 2 Wings, staggered, over gaps | Air-attack under pressure; wing-mid shrine |
| R11 Trial of the Empty Step | Verse Guardian | Mini-boss → Beatific Step |
| R12 Ledge of Returning | 1 Repeated on the return path | Step tutorial gauntlet; low combat pressure |
| R13 Gate of Two Witnesses | 1 Seal-Bearer | Two-key gate guard; slab-stun now available |
| R14 Ascent of the Barrier | 1 Repeated + 1 Wing + 1 Seal-Bearer, staggered triggers | Remix exam, sparse; Slab-Weight puzzle area itself enemy-free |
| R15 Antechamber of Eternity | — (Mira) | Last shrine, boss warning. Safe |
| R16 The Breach Itself | Keeper of the Last Seal | Boss |
| R17 Cistern of Ash (opt) | 1 Repeated | Talisman taste; light guard |
| R18 Cell of the King Who Wasn't (opt) | — | Lore + health shard; quiet |
| R19 Roost of Calcified Wings (opt) | 3 Wings, staggered | Combat challenge; resource shard |
| R20 Room That Repeats (opt) | — | Door-loop puzzle; memory fragment |
| R21 Shrine of the Uncounted (opt) | — (Widow) | NPC room is safe |
| R22 High Gallery of Names (opt) | 1 Wing | Names wall; Aurelian quest item |
| R23 Vault Beneath the Gate (opt) | 1 Seal-Bearer | Locked-room guard; upgrade |
| R24 The Outer Dark (opt) | — | Vista; pure mystery |

Curve shape: one new idea at a time (attack → shield → air → elite →
combinations → boss remix of shield/sweep/Step), safe rooms alternating
with combat rooms, and every wing order works — Verse-first players meet
the Seal-Bearer before Step (bait-and-punish only), Step-first players can
slab-stun it (reward, not requirement). Neither order softlocks.

## 1.9 FB-D05 acceptance

- [ ] Each enemy is identifiable by silhouette alone in a greyscale
      screenshot, and its telegraph is readable without sound and without
      colour (seam flare + stillness + pose).
- [ ] A first-time player can state each enemy's rule after one encounter
      ("it lunges in its lane", "hit it when the tablet sticks", "move
      when it chimes") — checked in Farouk's playtest, not by reviewers.
- [ ] No damage event in the region exceeds 1 HP; no knockback chains into
      hazard damage; no enemy damages the player within 1.5 s of room entry.
- [ ] Boss: first attack is a low sweep; a heal is earnable in the first
      punish window from 0 Recollection; transition deals no damage;
      every seal is reachable with Step + horizontal swing with margin;
      retry from R15 under 30 s.
- [ ] Successful boss fight 2.5–3.5 min in playtest; if it runs long, cut
      seal HP before cutting telegraphs or windows.
- [ ] Farouk's play verdict: fights feel fair and readable. Reviewer
      approval alone does not close FB-D05.

---

# FB-D06 — NPCs, memories, lore beats

## 2.1 Dialogue system scope (what is being designed, and what is not)

Phase One dialogue is **linear beats**: talk prompt → 1–5 short lines →
done. No dialogue tree, no choices in conversation, no voice acting (text +
breath/chain foley, §3.6), no portraits. The only choice UI in the region
is Memory 1 accept/reject. NPC rooms contain no enemies, and talking is
never interrupted by combat.

Beat structure per NPC: **first meet** (3–5 lines, the hook) → **repeat
lines** (2 rotating one-liners, so re-talking is never a dead button) →
**state lines** (quest given / quest item found / after Memory 1 / after
the breach, one line each, checked in that priority order). The player can
walk away mid-beat; the beat restarts from its first line next talk, and
quest flags are only set when the beat completes — no half-set states.

## 2.2 Placeholder-text rules (binding until Farouk approves final text)

All dialogue in this section is **placeholder**. It exists so build tasks
have real line counts, flag names, and beat shapes to implement; it is not
canon and must not be treated as final writing.

1. **Bracketed placeholders** for every undecided name/fact:
   `[JUDGE-NAME]`, `[HEALER-NAME]`, `[AURELIAN-NAME]`, `[TOLL-COUNT]`.
   A bracket in shipped text is a bug; a bracket in a build task is a spec.
2. **No line confirms** who the player is, what he did, whether Hell is
   real, or why some souls are unchained. NPCs state *their* belief;
   beliefs conflict; the game never adjudicates.
3. **No absolving others.** No NPC asks to be saved, freed, or forgiven,
   and the player is never offered the power to do it. Quests are
   errands of memory/information (find a name, listen, carry a word) —
   things a fellow prisoner can do, not a saviour.
4. **One idea per line, ≤ ~90 characters per line, ≤ 5 lines per beat.**
   If a beat needs a sixth line, it is two beats or it is cut. Lore lives
   in rooms (§2.6) at least as much as in mouths.
5. **No shop, currency, or economy teases.** The Widow does not hint at a
   future shop; nobody mentions prices. Systems that do not exist are not
   promised in text.
6. **Historical flavour, not historical claims.** Aurelian and Mira are
   original figures in a Dante-inspired Hell. No real historical person is
   named, quoted, or assigned sins until Farouk explicitly approves one.
7. **Every quest uses existing verbs only:** walk, jump, Step, talk,
   interact with a door/wall/object, carry a flag. No quest item inventory,
   no escort, no fetch-count grinding, no unique puzzle script for an
   optional quest (Gemini point, accepted §0.3).
8. **Flags are named in the design, not invented in code:** quest/memory
   state names in §2.3–2.5 are the contract FB-D08 build tasks implement.

## 2.3 Aurelian the Counter (R06, West wing) — conflicting name #1

An auditor who still counts the damned. His ledger has every name in First
Breach except two: the player's, and — he will eventually admit — his own.
He calls the player by a judge's name and claims he condemned thousands.
Warm candle light, human silhouette, face in shadow, no crack seams:
clearly not an enemy (§3.4).

**First meet (placeholder beat, 5 lines):**

> "Stop. You're not in the count."
> "Every soul here is written. Chained, unchained — written."
> "Except you. And except… no. Never mind the second one."
> "[JUDGE-NAME]. That's who you were. You signed, and thousands fell."
> "If the ledger is wrong about you, pilgrim, it is wrong about everything."

**Quest — "The Second Missing Name" (optional):** find Aurelian's own name
on the High Gallery wall (R22, needs Beatific Step); he gives the vault
key (R23). Accepting the quest also unseals the Cell of the King Who
Wasn't (R18) — he "counts it open" — reusing the standard door flag.

**State lines (one each):**

| State | Placeholder line / effect |
|---|---|
| Quest given, name not found | "The gallery wall, above the hub. Read it. Tell me what I was called." |
| Name found before quest given (Step-first order) | First meet branches: he sees you already know — "You read the wall. Then you know my name better than I do." → key given in the same beat, no repeat trip |
| Name reported | "[AURELIAN-NAME]… Yes. That was a man, once." → **vault key flag set** |
| After key given (repeat) | "I count you now, pilgrim. In pencil." |
| After the breach (revisit) | "The count is short by one. I find I do not mind." |

**Flags:** `AurelianMet`, `AurelianQuestGiven`, `AurelianNameFound`
(set by interacting with the R22 wall, with or without the quest),
`VaultKeyHeld`, `KingCellUnsealed`. R23's door checks `VaultKeyHeld` only;
R18's door checks `KingCellUnsealed` only. No item object, no inventory.

**Design job:** the guilt hypothesis, delivered by a man whose own record
is also missing — so even the accuser is unreliable. His quest makes the
player read a wall of names (R22) where `[JUDGE-NAME]` and `[HEALER-NAME]`
both appear, carved by different hands.

## 2.4 Mira of the Unchained (R15) — conflicting name #2

Not chained, not tortured, will not say why. She calls the player a
healer/child name that flatly contradicts Aurelian, comments on Litany
(heal = remembering, not soul-fuel), and gives the boss warning as lore,
not UI. No quest; pure mystery + boss prep. Same warm-light NPC language
as Aurelian, but **no chain anywhere on her** — the absence is the tell,
matching the R03 unchained soul.

**First meet (placeholder beat, 5 lines):**

> "Oh. You still hum when you're hurt. [HEALER-NAME] always did."
> "A judge? No. Whoever told you that never watched you work."
> "Your chant isn't fuel, little pilgrim. It's you, remembering your hands."
> "Listen: the Keeper does not guard the gate. The Keeper IS the gate."
> "It let go of everything else. Ask it to let go of that, too."

**State lines:**

| State | Placeholder line |
|---|---|
| Memory 1 accepted | "You kept the signing hands. Then carry them gently." |
| Memory 1 rejected | "You put the hands down. Good. They were heavy." |
| Repeat (pre-boss) | "Some of us are not counted, and not chained. Ask me after." |
| After the breach (revisit) | "You see? Not forever. Now — up. Don't look for me above." |

(Mira is met after the Gate of Two Witnesses, so Memory 1 is always
already decided when she speaks; the two variants cover both choices and
neither praises nor punishes — the choice is felt, not statted.)

**Design job:** the mercy hypothesis, from someone whose freedom is itself
unexplained. She reframes Litany and the boss in one beat each, and her
last pre-boss line plants the victory condition ("ask it to let go")
before the fight, so the ending reads as intended rather than as a
cutscene surprise.

## 2.5 The Toll-Keeper's Widow (R21, optional) + Memory 1 (R08)

### Widow

She keeps a shrine for a toll-keeper who collected passage nobody pays.
Lore + one small turn-in; **no shop** (parked until a currency system
exists — do not invent an economy for region 1).

**First meet (placeholder beat, 4 lines):**

> "Sit. Everyone here is going somewhere forever. You may rest anyway."
> "My husband kept the toll. One coin, one crossing. Nobody ever paid."
> "The chained pay in counting. The unchained pay nothing. You—"
> "—you haven't decided what you are yet. That's the expensive kind."

**Turn-in:** if the player has visited R18 (King cell) she adds one line
("You saw the king who wasn't. He owes us a toll too.") and the first full
listen grants **+50 Recollection once, ever** (`WidowGiftGiven` flag) —
one heal's worth, a mercy with a flag on it, not a refill station.
Repeat line: "Rest is also a kind of crossing, pilgrim."

### Memory 1 (R08, Chamber of the First Verse)

Trigger: interact with the verse-light at the chamber's heart. The game
dims; this is the only UI that stops the game. **Sensory fragment only —
no faces, no verdict, no name completed:**

> *Hands, signing something. A bell, somewhere above. A name, half-heard —
> [half of JUDGE-NAME / half of HEALER-NAME, cut off].*

Then the prompt: **Accept** (stitch-thread icon) / **Reject** (widen-crack
icon). Rules, all settled and restated as build contract:

- **No stat, gear, ability, or access difference, ever.** The First Verse
  key is granted on leaving the chamber regardless of choice (and if the
  player somehow leaves without choosing, the prompt waits — the Verse
  cannot be missed and the choice cannot be skipped by accident).
- **Flag:** `Memory1 = Accepted | Rejected` (plus `Unfound` as the
  pre-R08 state) — one of the three-ending inputs, recorded from region 1.
- **Felt consequences only:** one Mira line (§2.4) and the breach crack's
  colour at victory (§1.7). Accepted = warm gold crack; rejected = pale
  ash-white crack (never hazard blue-white, §3.2).
- **Re-viewable:** at any seal-shrine the player may re-read the fragment
  text (placeholder: a simple "remember" interact). The choice itself
  cannot be changed in this region.
- **R20 fragment** (Room That Repeats) is flavour only: a counting voice
  that stops when you enter. No prompt, no flag beyond `FragmentR20Seen`,
  no ending input. Optional content must not secretly carry ending weight.

## 2.6 Lore beats by room (environment tells at least half the story)

Each beat opens a question; region 1 answers only "escape is possible."

| Room | Beat | Question opened |
|---|---|---|
| R01 | Wake chained; the chain is already broken, links cut clean | Who broke your chain? |
| R02 | Background souls fall, reset, fall — forever, no variation | Is that what forever means? |
| R03 | An unchained soul walks past mid-tutorial, ignores you, exits up | Why is that one free to leave? |
| R04 | Hub: great crack in the background, light shaft upward; three locks visible | Up is salvation — but locked how? |
| R05 | Chained souls in cells count aloud, in unison, forever; mural hints R20's true door | Counting = torture, or counting = holding something back? |
| R06 | Aurelian's ledger: every name except yours (and his) | Which name is yours? |
| R07 | Sealed mouths carved in the vault door; souls' gestures teach the bell order | Who sealed speech itself? |
| R08 | Memory 1 + First Verse | Signing what? For whom? |
| R09–R10 | Calcified Wings: unchained, hostile, calcified — freedom that hardened | Is unchained the same as saved? |
| R11 | Verse Guardian yields Beatific Step; glyph slab = a step that was not there | Who left a step in the seal? |
| R12 | Landing on the hub's high ledge: the hub, reopened | The wall can be climbed. |
| R13 | Gate of Two Witnesses: Verse chanted + Step to the seal — two proofs required | Witnessed by whom? |
| R14 | Ascent remix; secret crack to R24 | — |
| R15 | Mira, unchained, unafraid, will not explain | Why is she not tortured? |
| R16 | Keeper lets go; unchained souls stop at the crack, watching you | Did it choose this? Will they follow? |
| R17 | Cistern of ash below the hub; talisman taste | Ash of what, collected by whom? |
| R18 | Cell of the King Who Wasn't: a throne, tally marks, no king | Even kings are miscounted here |
| R19 | Roost: Wings nesting in seal fragments | The barrier sheds pieces |
| R20 | Room That Repeats: wrong doors loop forever; fragment voice stops | Forever, made playable |
| R21 | Widow's shrine; tolls nobody pays | What does passage cost? |
| R22 | Names wall: `[JUDGE-NAME]` and `[HEALER-NAME]` in different hands; `[AURELIAN-NAME]` | Both names are written. By whom? |
| R23 | Vault beneath the gate: upgrade behind Aurelian's key | What was locked under the lock? |
| R24 | Outer Dark: circles stacked above in darkness, no exit | The ascent is real, and long |

Canon guardrails for every beat above: no beat confirms real Hell vs
self-made loop; no beat explains why some are unchained; no beat lets the
player free, absolve, or carry another soul; background souls are
silhouettes/ambience, never interactable rescue targets.

## 2.7 FB-D06 acceptance

- [ ] A player finishing the region can repeat both names they were called
      and cannot say which is true — checked by asking, in playtest.
- [ ] No placeholder bracket, shop tease, real historical person, or
      identity confirmation survives into a build task's text.
- [ ] Aurelian quest completes in both wing orders (name found before or
      after quest given) with no repeat trip and no softlock; R18/R23 doors
      check flags only.
- [ ] Memory 1: choice required to leave R08 with the First Verse, no
      stat/gear difference either way, Mira line + crack colour reflect it,
      fragment re-readable at shrines, choice not changeable in-region.
- [ ] Every NPC beat ≤5 lines, ≤~90 chars/line, skippable by walking away,
      flags set only on beat completion.
- [ ] Farouk approves final names/text before they replace placeholders;
      until then brackets stay.

---

# FB-D07 — Art, audio, greybox-life standard v2

## 3.1 Art thesis

**A small solid-red pilgrim climbing out of a black sealed floor that is
cracking with pale light.** Player = warm, solid, human, remembered.
Hell = cold, black, cracked, sealed. If it is red and solid it is you; if
it is black and cracked it is the barrier trying to keep you; if it glows
pale-gold it is a way up, a memory, or mercy.

The floor of Hell is a **seal**: black crust of fused stone and frozen ash,
ringed by broken concentric seal-rings (Dante's circles seen from
underneath). Architecture is **inverted** — arches, stairs, doorways hang
from above or lie buried upside-down; this place was built to keep things
down, not to be lived in. One huge vertical barrier wall is present in the
background of every room; chains run **up** into darkness. The **crack
motif** is everywhere — floor, walls, enemy bodies, the player's face wrap,
UI frames, map — and cracks widen toward the exit, guiding without arrows.
Ash drifts **upward** near cracks (wrong gravity = escape pull). Cold,
still, silent: no fire/lava cliché at the bottom; torture here is
repetition, not flames. First Breach is the darkest the game ever gets;
each circle above warms/lightens one step (ascent rule).

Wing dressing (same palette, different props): **West** = cells, ledger
desks, sealed-mouth carvings, counting tally walls. **East** = broken-teeth
spans, hanging chain platforms, roost nests of seal fragments. **Ascent** =
the barrier wall itself, seal-rings closing overhead, light widening.
**Optional rooms** are darker with one gold glint; R24 is almost pure black
with the stacked circles above — the one room allowed to break the density
rules below, because emptiness *is* its beat.

## 3.2 Palette and readability law

| Role | Colour | Hex (starting point) |
|---|---|---|
| Barrier void / deepest background | blue-black | `#05070C` |
| Background architecture | charcoal blue-grey | `#141A24` |
| Midground stone | desaturated slate | `#2A3342` |
| Platform stone / top edge | slate + ash pale | `#3D4A5C` / `#9FB2C4` |
| Crack light / memory / mercy | pale gold-white | `#F2DFA7`, core `#FFF6DC` |
| Player mantle | deep crimson | `#8E1F2F` / highlight `#C33B4A` / shadow `#4A0F1B` |
| Player wrap / hands | ash linen | `#CFC8B8` |
| Rope / leather / wood | umber | `#6B4A2F` |
| Hazard crystal | cold white-blue | `#BFE3FF` |
| Enemy body | black crust + white seams | `#0B0E14` + white |
| UI parchment / iron | bone / dark iron | `#D8CDB4` / `#1C2129` |

Rules (non-negotiable in the darkest region):

1. **Value ladder:** background darkest → architecture → platforms (lit top
   edge) → player/enemies brightest. Never pure black on the gameplay
   layer; pure black is reserved for the barrier void beyond cracks.
2. **Red is the player.** The crimson mantle is the only saturated warm
   mass in any room. Nothing else is red — not hazards, not telegraphs,
   not decoration.
3. **Gold/pale = interactable, memory, checkpoint, way up.** Never an enemy
   attack colour. Enemy telegraphs flare **white**.
4. **Hazard blue-white is reserved.** Nothing decorative uses it; nothing
   hazardous is red or gold. Spikes/crystals always carry the animated
   glint.
5. Platform tops get a consistent pale edge; one-way platforms are thinner
   broken seal slabs with a glyph underside — thickness itself is the sign.
6. Fog/ash never crosses the gameplay plane at player height in combat
   rooms; foreground silhouettes frame edges only, never centre.
7. **Greyscale test:** screenshot → greyscale → player, exits, hazards,
   enemies findable in 2 seconds. Fail = fix values before adding detail.

## 3.3 Player — the Cracked Pilgrim (approved)

Ash-grey linen shroud wrap under a torn crimson hood; one **vertical black
crack seam** down the wrap where the face should be, slightly off-centre,
one dark eye-hole beside it. **No white mask, no oval face, no eye slit.**
Faint pale light leaks from the seam only during Litany/memory beats
(shader/particle, not frames). The barrier's crack is also in him — is he
escaping Hell, or is he the breach?

Silhouette spec: ~3.5 heads tall; hood peak flops backward (direction cue);
mantle hem asymmetric torn-page points with faint glyph marks; one full
sleeve, other forearm bare pale with rope wraps (attack arm readable);
rope belt with 3 knots + one broken chain link (escaped prisoner, not
equipped hero); no armour/sword/backpack/horns/wings; pale ash hands,
slightly too-long fingers. **32 px test:** red triangle + pale wrapped head
+ black crack line + whip tail curve must survive shrinking.

**The Scourge:** short wooden handle, braided dark leather thong, 3 knotted
tails with iron barbs. Idle/run it trails on the ground behind. Attack: thin
dark whip arc + pale motion smear only at the tip (sweet-spot readability),
crack flash 1 frame. No glowing energy blade, no nail-like slash crescent.
Hit feedback: enemy seams flare white, stone-chip burst, brief hitstop,
fading scratch-line 0.15 s. Future weapons share the swing skeleton and
never gate traversal (settled).

Parked, not Phase One: memory-state body tell (stitched red thread per
accepted memory / widening seam per rejection) — design note only until a
memory system beyond flags exists.

## 3.4 Enemy, boss, NPC visual language

- **Enemies:** black crust, white crack seams, no red, no faces (§1.1).
  Repeated = low/wide horizontal, dragging chain. Seal-Bearer = top-heavy
  block, tablet shield with seal glyph. Verse Guardian = same family,
  taller tablet, more seal-rings. Calcified Wing = vertical teardrop,
  hanging seal fragment. Hurt = chips fly, seams widen; death = ash
  crumble + gold mote.
- **Keeper:** huge seal-keeper fused into the great crack — torso of broken
  rings, chain arms anchored to arena walls, no head, seal disc where the
  face should be. Phase 2: disc cracks, light floods, three core seals
  glow pale-gold at three heights (gold = target/way up, consistent with
  §3.2 — the seals are the lock, and breaking them is progress). Victory:
  slack chains, opened disc, lit quiet arena.
- **NPCs:** warm candle light, human silhouette, face in shadow, **no
  crack seams** — the negative of the enemy language. Aurelian carries a
  ledger and a counting chain of tally beads; Mira has no chain at all;
  the Widow tends a small shrine flame. If it is warm-lit and seamless, you
  can talk to it; that rule is never broken in this region.
- **Checkpoint = seal-shrine:** cracked stone ring/altar leaking light;
  kneel to rest (not a bench). **Shortcut = chain lift / counterweight**
  going up. **Gate = broken seal door overhead**; the player climbs through
  the ceiling of Hell.

## 3.5 Animation list (placeholder minimum → final)

Design for key poses + code (squash/stretch, rotation, cloth-tip sway),
12 fps feel, held poses. Placeholder may ship at the minimum column;
final counts are the Phase 5 artist pass. Generated sheets are pose
reference only (proportions drift, no alpha) — never production frames
without cleanup + Farouk approval.

**Player (~110–130 final frames):**

| Animation | Placeholder min | Final | Notes |
|---|---|---|---|
| Wake-up (once) | 4 | 10 | Lying in crack light → sit → stand |
| Idle | 2 | 6 loop | Breath, mantle sway, whip pooled |
| Idle-look / interact | 1 | 4 | Head tilt toward NPC/memory |
| Run | 4 | 8 loop | Forward lean, hem + whip lag |
| Turn / skid | 1 | 3 | Mantle whips around |
| Jump rise / apex / fall | 3 | 3+2+3 | Robe billows on fall |
| Land | 1 | 3 | Crouch absorb + dust |
| Attack ground | 3 | 6 | Over-shoulder wind-up → crack → recover |
| Attack air | 3 | 6 | Same skeleton, legs trail |
| Hurt | 2 | 4 | Recoil, seam flare, white-silhouette blink (not transparency) |
| Death | 4 | 10 | Kneel, ash dissolve upward, seam light out |
| Checkpoint rest | 2 | 8 | Kneel at seal-shrine, hold loop |
| Litany slow-walk chant | 4 | 8 loop | Head bowed, hand to seam, script motes rise; must read while moving |
| Beatific Step | 2 + slab | 4 + slab | Mid-air stamp; glyph slab spawns, cracks, consumed on step-off |
| Memory accept / reject | 2+2 | 6+6 | Clutch light to chest / push away and turn |

**Enemies / boss / NPCs / environment:**

| Subject | Placeholder min | Final | Notes |
|---|---|---|---|
| Repeated | patrol 2, telegraph 1, lunge 1, recovery 1, hurt 1, death 2 | ~14 | Chain drag secondary motion |
| Seal-Bearer / Guardian | advance 2, telegraph 1, slam 2, stuck 1, shield clang 1, stun 1, death 2 | ~16 (shared) | Guardian reuses set + combo timing |
| Calcified Wing | hover 2, telegraph 1, dive 1, recovery 1, hurt 1, death 2 | ~12 | Wing fold is the telegraph pose |
| Keeper | idle sway 2, sweep 2, slam 3, stuck 1, transition 3, seal break 2, victory 3 | ~24 | Mostly code-driven chains + disc; do not hand-animate chains frame by frame |
| NPCs (×3) | idle 2, talk 2 each | 6 each | Breath, ledger/bead/shrine gestures |
| Background souls | fall loop 2, counting sway 2, unchained walk 4 | loops | Silhouettes only; cheap, constant motion (§3.7) |
| Environment | ash-up particles, chain sway, crack-light pulse, shrine flame, seal-gate crack | — | Shader/particle/code, not frames |

Conditional, **do not animate speculatively**: attack up/down (5+5) only if
directional attack is approved (§3.8); push/pull and ledge-climb only if
those mechanics are approved. Neither is assumed anywhere in FB-D05–D07.

**UI/HUD:** diegetic, minimal, crack motif — thin iron/bone frames with one
crack line, no mask icons, no ornate gothic flourishes. Health (5): five
small candle/verse flames top-left (final identity; greybox hearts stay
until Phase 5). Recollection: horizontal script line filling with glyphs;
Litany cost segment pulses gold when affordable. Ability icon: single glyph
in a cracked ring, on gain + pause only, no permanent ability bar. Memory
prompt: full-screen dim, one line, Accept (stitch-thread) / Reject
(widen-crack). Map: concentric rings with crack path; unexplored black,
explored slate, current red dot. Chiselled serif titles, clean readable
body font; never faux-medieval blackletter for body text.

## 3.6 Audio direction

**Silence is the base:** deep sub drone, stone-stress creaks, distant chain;
airless. Music is a single distant wordless human voice, only near cracks,
memories, and checkpoints. **Ascent motif:** each circle above adds one
instrument/voice harmony and the pitch centre rises; First Breach = one
voice, lowest — salvation you can hear coming. No voice acting; NPCs are
text + breath/chain foley. Placeholder: free/library SFX + generated
ambience, mixed low; final composer/sound pass is Phase 5.

Cue list (every telegraph has a sound, and every sound has a visual —
neither channel is load-bearing alone):

| Cue | Sound | Visual pair |
|---|---|---|
| Repeated telegraph | Dry chain scrape | Crouch + seam flare |
| Seal-Bearer telegraph | Low stone groan | Tablet raised |
| Shield clang | Stone-on-stone crack, no ring | Spark, no stagger |
| Calcified Wing telegraph | Thin ceramic chime | Wings fold |
| Keeper low sweep | Chain drag + sparks, low rattle | Chain at floor height |
| Keeper high sweep | Higher-pitched rattle | Chain rises to head height first |
| Keeper slam lock | Groan stops (the silence is the lock) | Dust crack-line on target tile |
| Seal break | Deep seal crack + light swell | Light burst, 3 s calm |
| Scourge swing / hit | Dry whip crack / stone chips | Tip smear / seam flare |
| Beatific Step | Stone stamp + faint choir note | Glyph slab spawns |
| Litany | Player hums 3 notes, pitch wavers when hurt | Script motes, seam light |
| Memory | Reversed whisper + single piano/bell note | Dim + fragment text |
| Checkpoint rest | Voice enters, drone warms one step | Shrine light rises |
| NPC talk | Breath, ledger page, tally beads, shrine flame | Talk pose |
| Ambient per room | Sub drone + 1 positional cue (counting, falling souls, chain, water-less ash hiss) | Background motion (§3.7) |

Mixing priority: telegraphs > player hurt/heal > hits > ambience > music.
If a telegraph cannot be heard over the ambience bed, the bed is too loud,
not the telegraph too quiet.

## 3.7 Greybox-life standard v2 (measurable, per room)

The lesson being encoded: rooms that reviewers approved still felt empty
to Farouk — walking, look, and nothing to do. So "alive" is defined here
as numbers a screenshot, a room-task checklist, or a timed playtest can
verify. **Every room task in FB-D08 carries this checklist; a room that
fails it is not done, whatever reviewers say.** R24 (Outer Dark) is the
single named exception (§3.1).

| # | Criterion | Threshold | How measured |
|---|---|---|---|
| G1 | No empty walking | No stretch > **4 s** of running without a decision (jump, turn, fight, interact), a landmark, or a vista change | Timed traversal in playtest video, or distance check: 4 s × run speed marked on the room layout |
| G2 | Room ingredients | Every room has **≥3** of: platforming decision, enemy/NPC, interactable, landmark/vista, secret hint, lore prop cluster | Tagged in the room task checklist before build; reviewer verifies tags against screenshot |
| G3 | Depth | **≥3 layers** visible: background (barrier wall / seal-ring / inverted arches), gameplay plane, foreground edge framing | Screenshot |
| G4 | Ambient motion | **≥2** motions not on the gameplay plane (ash drifting up, chain sway, falling/counting souls, crack-light pulse, fog) | 10 s capture or playtest; motion must not cross player height in combat rooms (§3.2) |
| G5 | Audio bed | **1 ambience bed + ≥1 positional cue** per room | Playtest with sound on; cue list in room task |
| G6 | Entry sightline | On room entry, the first camera frame shows **≥1** of: exit, landmark, hazard, enemy, NPC, shrine | Entry screenshot (Gemini addition, accepted) |
| G7 | Reachability margin | Every required jump/Step **≤80%** of max jump/Step reach; every required landing has **≥0.5 PH clear headroom** above the player's standing height | Layout measurement against tested jump/Step values from the Test Room; verified before room geometry locks (Gemini headroom addition, accepted) |
| G8 | Readability | Greyscale screenshot: player, exits, hazards, enemies findable in **2 s**; telegraph poses hold **≥3:1 luminosity contrast** against their background layer | Greyscale + contrast check on screenshots (Gemini contrast addition, accepted) |
| G9 | Compactness / camera | Player height **8–12%** of screen height; no required platforming decision starts off-screen; prompts appear **before** their obstacle, on the approach side | Screenshot + layout; the PR #9 oversized-room lesson |
| G10 | Combat spacing | Safe entry tile + **1.5 s** no-damage window on entry; aggro caps §1.1; no enemy on a landing tile or camera edge | Playtest + placement checklist |
| G11 | Light guidance | Crack light widens/brightens toward progress; optional/secret branches darker with **exactly one** gold glint hint | Screenshot walkthrough, hub → boss |
| G12 | Something changed | Returning through the hub after each wing, **≥1 visible change** (ledge reached, shortcut open, light wider, NPC line) | Playtest route check |

Asset priorities to make greybox pass G1–G12 (P0): crack-light decals,
seal-ring background silhouette, inverted-arch silhouettes, platform
top-edge material, upward ash particles, shrine + seal-gate blockouts,
Cracked Pilgrim placeholder sprite, 3 enemy greybox silhouettes, Keeper
blockout, HUD flame placeholder. P1 (Phase 5 slice art): full animation
sets §3.5, tileset, 3 parallax layers, props, VFX, UI set, title/pause/map,
ambience + SFX set. P2 (later): per-circle palettes/tilesets, weapon
trails, talisman icons, NPC set, memory-state variants, key art.

Ownership: AI implementer wires Unity (slicing/rigging placeholders,
Animator, materials, lights, parallax, particles, HUD, audio mixer) and
cannot judge feel — Farouk's play report is the QA gate. Marid generates
concept/mood/sheets as reference or placeholder only. Artist later
(Phase 5+, Farouk's budget call) for final animation/tileset/key art; the
game must be fun in placeholder before that spend.

**Copy-risk check:** wrap + black crack seam removes the Hollow
Knight/Hornet thumbnail read (no white oval mask, no eye slit); red robe
alone is Dante/pilgrim. Whip + glyph slab + chant heal + ascent from a
sealed floor are ours. Avoid list: white oval mask, nail slash crescent,
soul vessel, bench checkpoint, stag, black-and-white insect enemies,
ornate gothic UI, soul-currency drops. Enemy divers and shield-bearers are
genre-common; silhouettes (teardrop seal fragment, tablet warden), seam
telegraphs, and the chained/unchained theme split are the identity.

## 3.8 FB-D07 acceptance + open decisions

- [ ] 32 px silhouette test passes for player and all 3 enemies + Keeper.
- [ ] Palette law holds in screenshots of hub, one wing room, boss arena:
      red = player only, gold = progress only, blue-white = hazard only,
      telegraphs white.
- [ ] Every room passes G1–G12 (R24 excepted) in screenshot + timed
      playtest; failures fixed by values/density before detail is added.
- [ ] Placeholder animation minimums (§3.5) cover every state the built kit
      can enter; no speculative directional-attack/push/climb frames.
- [ ] Every telegraph audible over the ambience bed and visible without
      sound; Litany readable while slow-walking.
- [ ] Farouk's play verdict: rooms feel alive and readable, not empty.
      This is the open [15] repair closing, or it is not closed.

**Open decisions for Farouk (only these; everything approved stays
approved):**

1. **Directional attack (up/down, incl. pogo) in Phase One?** This design
   assumes horizontal-only and places every target accordingly. Approving
   it later adds 10 animation frames and re-opens Wing/seal placement
   heights; rejecting it costs nothing here.
2. **Final NPC names and dialogue text** — placeholders
   (`[JUDGE-NAME]`, `[HEALER-NAME]`, `[AURELIAN-NAME]`) stand until Farouk
   approves replacements. Aurelian/Mira/Widow names and roles are as
   proposed in the plan; confirm or rename.
3. **Boss seal HP (3 each, Gemini adjustment)** and the other starting
   numbers in §1 — approve as starting values for build tasks, to be tuned
   by Farouk's playtest, or adjust now.

---

## 4. What FB-D08 inherits from this document

- Enemy/boss build tasks implement §1 tables as starting values, with the
  §1.1 fairness rules and §1.8 placements as acceptance criteria.
- NPC/memory build tasks implement §2 flags and beat shapes with
  placeholder text; final text swaps in without code changes.
- Every room build task carries the §3.7 G1–G12 checklist and the §3.2
  palette law; P0 asset list (§3.7) is the greybox art scope.
- Scope guards carried forward: no shop/currency, no summons/projectiles,
  no dialogue trees, no new movement mechanics, no directional-attack art
  before decision 1, no final-art spend before placeholder fun is proven.
- If the build slips, simplify content before removing rooms (24 approved):
  Widow beat → lore-only room, R19 waves 3→2 Wings, Keeper final animation
  → placeholder minimum. Never cut: hub lock visibility, either wing,
  Memory 1 choice, boss Phase 2 seals, Step reopening the hub, G1–G12.
