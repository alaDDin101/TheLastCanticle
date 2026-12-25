# Phase One Production Plan — Original Metroidvania

## Goal of Phase One
Build **one complete, playable level / vertical slice** with full core gameplay — not the full game, and not the full lore yet.

Target experience: **15–25 minutes** for a first-time player.
Setting direction for later expansion: a hell-inspired world in the spirit of Dante's *Inferno*, with completely original lore, characters, and story. Lore is intentionally parked until the gameplay slice works.

## Non-negotiable scope limits (solo + part-time)
Phase One includes only:
- 1 region / level, roughly 12–18 connected rooms
- 1 protagonist with run, jump, attack, heal, and **one** unlockable traversal ability
- 3 regular enemy types
- 1 boss (2 phases)
- 1 checkpoint/save point type, death + respawn
- 1 shortcut that opens back to an earlier area
- 1–2 secrets
- Simple map screen, pause menu, title screen
- Keyboard + gamepad support

Explicitly **not** in Phase One: inventory/crafting, shops, skill trees, multiple weapons (starter **Scourge** identity only; see Weapons + talismans), equip UI, dialogue trees, all nine circles of hell, multiplayer, procedural generation, voice acting, localization. One exception approved 2026-12-24: a single auto-equipped talisman taste in an optional secret (no UI).

Rule: if a new idea does not make this one level better, it goes on the Later list — it does not enter Phase One.

**Originality principle (Farouq, 2026-12-22):** The Last Canticle must be original — different lore, story, abilities, and feel in play. Hollow Knight / Silksong are inspiration for quality bar and genre only, not mechanics, names, or identity to copy. Abilities are not decided yet; they are designed together (Muse proposes, Farouq chooses) in task 2.0 Ability design, before level map design. Double jump is expected at some point in an original form.

## Engine
**Unity** (Farouq's choice, 2026-12-20), C# scripting. He has little Unity experience, Time budget: **max ~2 hours per day**, used for task sizing. Working model (roles changed by Farouk 2026-12-24): Farouk is Product Owner + Quality Assurance + developer (owns scope, priorities, acceptance, final quality, implementation); Marid is project manager (backlog organization/order, audits, reviews, recommendations, tracking) **and co-designer** (Farouk, 2026-12-24). Design team: Gemini designer + Muse co-designer (Marid critiques Gemini, proposes its own options, synthesizes) → Farouk PO/QA decides. Reviewers: DeepSeek + Muse reviewer; Farouk's play report is the final QA gate. Linear authority/status rule unchanged. Tasks are pulled one by one from `Task-Backlog.md`; no daily task messages and no code in tasks unless Farouq asks. The plan below is written in **work sessions** (one day each) so it survives a busy job schedule.

---

## Phase 0 — Lock the slice (2–3 sessions)
Deliverables:
- [ ] Engine + language chosen, project created, Git repo initialized
- [ ] One-page slice spec: player abilities, enemies, boss, room count, win condition
- [ ] Reference board: mood, palette, silhouette style (original art, inspired feel only)
- [ ] Folder structure + naming conventions
- [ ] Export test: empty project builds and runs

Exit test: a build exists that opens to a blank room. Pipeline proven before content.

## Phase 1 — Core movement & combat greybox (6–10 sessions)
Build with placeholder shapes only. No art yet.
- [ ] Run with acceleration/deceleration that feels responsive
- [ ] Variable-height jump, coyote time, jump buffering
- [ ] Attack (directional if feasible: side / up / down), hitboxes, knockback
- [ ] Health, damage, invincibility frames, death
- [ ] Heal ability with a resource earned by hitting enemies
- [ ] Camera: smooth follow, look-ahead, room bounds
- [ ] One test room with platforms, spikes/hazards, and a dummy enemy

Exit test: moving and fighting in the test room feels good for 2 minutes with no art. If it is not fun greyboxed, art will not save it.

## Phase 2 — The complete level, greyboxed (6–10 sessions)
- [ ] Ability design first (2.0): original ability set, Phase One first ability, full-game shortlist/order, resource/heal identity
- [ ] Paper/digital map first: entrance → tutorial beats → locked path → ability unlock → backtrack → shortcut → boss door
- [ ] 12–18 rooms greyboxed with tiles/blocks
- [ ] Ability gate: an obstacle impossible before the unlock, trivial after it
- [ ] Checkpoint placement (before boss, mid-level)
- [ ] 1–2 secrets rewarding exploration
- [ ] Boss arena

Exit test: Farouq can play start-to-boss-door without debug tools, and the loop (explore → unlock → backtrack → shortcut) works.

## Phase 3 — Enemies & boss (6–10 sessions)
- [ ] Enemy 1: ground patroller/charger (teaches timing)
- [ ] Enemy 2: flyer (teaches upward attack / positioning)
- [ ] Enemy 3: ranged or armored type (teaches patience / heal windows)
- [ ] Boss: readable telegraphs, 3–4 attacks, phase 2 change at 50% health
- [ ] Enemy placement pass across the level; difficulty curve review

Exit test: a new player can learn each enemy from its telegraphs without instructions.

## Phase 4 — Game systems & shell (4–6 sessions)
- [ ] Title screen, pause, settings (volume, fullscreen), quit
- [ ] Save/load: checkpoint respawn, ability + shortcut persistence
- [ ] Simple map screen showing visited rooms
- [ ] Death screen + respawn flow
- [ ] Gamepad + keyboard rebinding basics
- [ ] End-of-slice screen after boss (teases the larger hell world)

Exit test: close the game, reopen it, continue where you left off.

## Phase 5 — Art & audio pass (10–16 sessions, the long one)
Replace greybox in layers; keep gameplay untouched.
- [ ] Protagonist sprite + animations: idle, run, jump, fall, attack, heal, hurt, death
- [ ] Enemy + boss sprites/animations
- [ ] Tileset + background/foreground parallax layers for the hell region
- [ ] Lighting, particles, hit effects, screen shake, hit-stop
- [ ] Sound effects (placeholder/licensed first), one music track + boss variant
- [ ] UI art pass: health, resource, menus, map

Exit test: screenshots look like a real game; a stranger understands the mood in 5 seconds.

## Phase 6 — Polish, playtest, ship the slice (5–8 sessions)
- [ ] Juice pass: landing dust, attack trails, damage flash, boss intro
- [ ] Balance: damage numbers, heal economy, checkpoint spacing
- [ ] 3–5 external playtesters; record completion time, deaths, stuck points
- [ ] Fix top 10 issues only; park the rest
- [ ] Windows build (and web build if feasible), itch.io page draft
- [ ] Retrospective: what to keep, cut, or change before expanding the world

Exit test / Definition of Done: a stranger downloads the build, finishes the level in 15–25 minutes without Farouq's help, and wants the next region.

---

## Working rhythm for a part-time solo dev
- Work in daily sessions of **max 2 hours**, each with **one** named task from Muse and a playable result at the end.
- End every session with: commit to Git + one-line progress note. Muse logs it on the goal.
- PO/developer loop: Farouq pulls the current backlog task, reports the result, Muse verifies acceptance criteria, updates status, and assigns the next task.
- No new feature starts while the previous one is not playable.
- If a session is missed, the plan slides — it never doubles up. Consistency beats intensity.

## How Muse supports this
- **Goals tab:** this project lives there as a tracked goal with progress entries.
- **This plan document:** updated as phases complete; task cards broken down per session on request.
- **Task backlog:** `Task-Backlog.md` holds every task in order with acceptance criteria and status.
- **Design/code help:** level maps, boss patterns, ability design, code review, debugging, concept art references, and lore work when Phase One is done.
- **Memory:** decisions, scope cuts, and constraints are remembered so nothing gets re-decided.


## Approved game loop (Farouk, 2026-12-23)
Merged base from Gemini designer assignments, with Marid's cuts, approved by Farouk:
- **Objective:** save the player's OWN soul only. The player does not absolve/save other souls.
- **NPCs:** historical persons in Hell — talk/connect with them; they give quests/wishes/tasks, rewards/prizes, sell things (shop), and may give abilities.
- **Ambiguity/amnesia central:** player is lost, remembers nothing, wakes in Hell being tortured by it. NPCs give conflicting identities/pasts (e.g. tyrant vs victim); recovered memories can be accepted or rejected; ending ambiguity preserved. Story through NPCs/memories, not cutscene dumps.
- **World structure:** 9 concentric circles, each circle split into 2–3+ map parts/areas (not one narrow area per circle), shortcuts/shafts between rings.
- **Core loop:** explore → recover memory → defeat circle Warden → earn a Canticle Verse → gate unseals → descend to next circle/part.
- **Cuts (do not build):** no movement drag from weight/healing, no phasing platforms/shifting walls, Phase One ability is earned via quest/boss — never bought from a shop.
- **Decided in [12] 2.0 Ability design:** double jump in an original form, heal/resource identity, Phase One first ability/verse.
- **Phase One slice version:** The Sighing Shore, first memory beat, Charon as first NPC/shop taste, one ability, one boss/Warden taste. Scope limits above unchanged.

## Ability + heal decisions ([12] 2.0, Farouk approved 2026-12-23)
Gemini designer assignment 04 proposed 7 concepts; Marid critiqued copy-risk/cost; Farouk accepted Marid's recommendation.
- **Phase One first ability: Beatific Step** — the double jump in original form: mid-air, spawn a physical glyph slab and step off it (stepping consumes it); can drop on an enemy to stun. Gates high paths on the Sighing Shore (before = impossible, after = passable).
- **Earned from the Warden** (Farouk's pick) — interpreted as a mid-level mini-boss / verse guardian, so the slice flow works: reach locked high path → defeat Warden → earn Beatific Step (the verse) → backtrack → open path → final boss. ⚠️ Interpretation to confirm with Farouk: Warden ≠ final boss.
- **Full-game shortlist/order:** Beatific Step → Dirge of the Unwept (chant pulse, shatters bone pillars, knockback) → Shrine of the Ego (deployable monument, pressure plates/projectile block) → Stigma's Reach (lash to ceiling rings / yank enemies) → reworked Syllogism of Ash (later, must lose phasing) → Amnesiac's Anchor memory/NPC idea late-game (traversal version cut).
- **Cut:** Syllogism of Ash as proposed (phasing + dash-clone), Pendulum of Atonement (rope-swing physics cost/risk).
- **Heal identity: Litany** — resource is **Recollection**; hold to chant while slow-walking, cancelable, consumed gradually, interrupt loses only the spent portion. Replaces the Hollow-Knight-adjacent stationary channel placeholder from [08]; behavior change is a logged follow-up implementation task, not a silent change.
- **Gate naming for [13] 2.1:** label locked paths by required verse/ability (Phase One: "Beatific Step" high gates); 1–2 future-ability teases allowed (Dirge bone pillars / Stigma rings), not required for the slice.

## Puzzles (Farouk direction, 2026-12-23)
- Some rooms/quests **require solving a puzzle to finish** (progression puzzles); some puzzles are **optional** (secrets/rewards).
- Puzzle types must fit the ability set: Phase One = Beatific Step slab puzzles (place/step/drop-stun, reach switches/ledges); later Shrine (pressure plates), Dirge (bone pillars), Stigma (rings/pull). No puzzle mechanic that needs a new system per puzzle — solo part-time cost rule: reusable puzzle primitives, greybox-readable, solvable without lore knowledge, required puzzles never block on optional items.
- Phase One slice: at least one required Beatific Step puzzle on the backtrack/high path and one optional puzzle guarding a secret/reward (exact count decided in [13] 2.1). NPC quests may be puzzle quests.

## Open decisions
1. ~~Original ability set + Phase One first ability + heal identity~~ — decided in [12] 2.0 (2026-12-23, above). Remaining: confirm Warden = mid-level mini-boss interpretation; Litany follow-up implementation task timing.

## Sighing Shore map (approved 2026-12-23)

Merged layout: compact vertical 14-room topology with lake/aqueduct identity
and drawbridge shortcut. Full map, room list, flow, gates, puzzles,
checkpoints, tutorial beats: `Sighing-Shore-Map.md` in this folder.

## AI implementation prompt standard (approved 2026-12-23)

Every future coding task gets a clearly marked `## 🤖 AI IMPLEMENTATION PROMPT` section in its Linear description, added during the pre-In-Progress audit. Gemini drafts the prompt; Marid finalizes it against the task criteria, approved design, exact values, and known lessons. The prompt tells the implementing AI to inspect and reuse existing systems first, gives the build spec, constraints and out-of-scope list, acceptance tests, and report/PR format. The task definition above the prompt wins on any conflict. No prompt is added or edited after a task goes In Progress without Farouk's explicit exception.

## Full-game scale ambition (Farouk approved 2026-12-24)

Farouk approved the staged 500-room ambition; **Phase One is unchanged** (14-room Sighing Shore slice, one sub-area of Circle 1). No Linear changes from this decision.

- **Open-world / non-linear:** the player need not explore all rooms or areas to finish; much content is optional and not required. Descent between circles, non-linear exploration within each circle.
- **Structure:** 9 circles as the main areas; each circle has 3–4 sub-areas (27–36 total, decided circle by circle later), ~55 rooms per circle, ~14–18 rooms per sub-area, **~500 rooms total** (comparable to Silksong Act 1+2 screen scale, since our rooms are smaller than Hollow Knight macro-rooms).
- **Critical vs optional:** ~35% critical path (~175 rooms), ~65% optional (~325 rooms). Target 20–25h main, 35–45h completion.
- **Multiple endings:** 3 endings driven by the ratio of memories accepted / rejected / never found.
- **Content guardrails (do not scale linearly with rooms):** bosses 12–16, abilities 5–6, NPCs 18–27, enemy types 18–24 reused/tinted.
- **Honest timeline:** ~4–7 years part-time for the full game (rooms alone ~1,250–2,000h all-in). The AI implementer compresses greybox/code; Farouk's judgement, playtesting, and art are the bottleneck.
- **Stages + gates:** 1) Phase One slice unchanged — gate: external playtesters finish and want more. 2) Circle 1 complete (~50–60 rooms, 1.5–2.5h demo) — gate: audience response + ≤~3h/room all-in, else cut target/art. 3) Circles 2–4 (~165 rooms, early-access chunk) — re-decide on audience/capacity. 4) Circles 5–9 + endings, per-circle shippable increments.
- **Cut rule (pre-agreed):** if a stage slips >6 months, cut optional rooms first.

## Weapons + talismans (Farouk approved 2026-12-24)

Farouk approved all four recommendations (Gemini assignment 10, Marid-scaled):

- **Weapons: 4 total** (penitential/liturgical identity, shared swing skeleton differing in timing/arc/range, one simple special each — animation is the real cost). Starting weapon: **Scourge** (whip). Swap **only at shrines/checkpoints** (no hot-swap). Simple shared upgrade tiers. Only the starter is mandatory; others earned optionally.
- **Weapons never gate traversal** — abilities gate traversal. No whip-pull/staff-vault bypassing ability gates.
- **Talismans: 20–24 total**, each with a built-in downside (our identity, not Hollow Knight charm notches). Slots **2 → 4** over the game, swap at shrines/checkpoints. Effects modify Litany, Beatific Step, combat, exploration, memory stance, NPC reactions. Mostly optional acquisition: NPC quests/shops, secrets, bosses.
- **Endings come from memories** (accepted/rejected/unfound), never from equipment. No permanent memory lockout of weapons/talismans.
- **Phase One taste:** 1 weapon (Scourge identity on the existing attack; no mechanics change now) + **1 talisman in an optional secret after Beatific Step, auto-equipped, visible Beatific Step effect, no equip UI**. Folded into [18] 2.5 Shortcut + secrets (THE-16) — replaces the placeholder secret reward; exact effect decided in the [18] pre-In-Progress audit with Farouk. No new task, no renumbering.

## Design + review team (Farouk, 2026-12-24)

- **Designer:** Gemini (proposes options, critiques copy-risk/scope; never decides).
- **Co-designer:** Muse / Marid (also project manager) — critiques Gemini's proposals, proposes its own design options, synthesizes both into a summary + recommendation. Farouk asked for this explicitly: "i want muse also to help with design."
- **Reviewers:** DeepSeek + Muse reviewer for code/PRs (Gemini second-reviews when available).
- **Decider:** Farouk, Product Owner + QA + developer. Nothing from Gemini or Marid enters Linear or the plan until he approves; his play report is the final quality gate.

## Sighing Shore mood direction (Farouk approved 2026-12-25)

Farouk approved the Sighing Shore mood image as our direction: drowned aqueduct arches, grey-green fog, hanging chains, tiered wet-stone platforms, pale glyph on the high ledge, and the raised rust drawbridge with amber light at its base.

- **Phase 5 mood reference:** `workspace/proactivity/media-generation-wide-16-9-concept-mock-for-a-2-0-364915b0-1f5b-413b-b512-919afd90566f.webp` (R03 Chasm Overlook target look).
- **Greybox standard:** the greybox-life pass is judged by whether its flat shapes, silhouettes, fog/light quads, and color layers *hint at* this picture — not by matching it. Final art/animation/lighting arrive in Phase 5 on the same geometry.

## First Breach pivot (Farouk approved 2026-12-25) — SUPERSEDES Sighing Shore as first region

Major pivot approved by Farouk 2026-12-25. Everything above describing The
Sighing Shore as the first area / descent structure is historical and
superseded where it conflicts with this section; foundations, ability/heal
decisions, weapons/talismans, puzzle rules, AI-prompt standard, and the
staged full-game ambition still stand unless noted.

- **New premise:** player wakes at the deepest, darkest point of Hell, at
  **First Breach** (أول خرق) — the barrier at the edge of eternity that
  prevents escape from eternal torment. Some souls are tortured forever,
  some are not; that difference is the mystery. Escaping First Breach
  begins the salvation **ascent** through the 9 circles (ascent structure
  replaces descent). Player saves his own soul only; ambiguity/amnesia,
  conflicting NPC names, memories accept/reject, 3 endings — unchanged.
- **First region:** First Breach, 24 rooms (16 critical / 8 optional),
  hub + two wings any order (West = Verse/puzzle/NPC/memory, East =
  Step/parkour/ability), two-key boss gate, Keeper of the Last Seal boss,
  ~45 min first playthrough. Beatific Step earned mid-region (R11 Verse
  Guardian), First Verse key (R08), Memory 1 (R08), Aurelian + Mira
  conflicting-name NPCs. Complete plan: `First-Breach-Plan.md`; room map:
  `First-Breach-Map.md` (both in this folder). `Sighing-Shore-Map.md` is
  superseded as first-region map; Shore mood/palette may return as a
  higher circle, built rooms are geometry salvage only.
- **Planning gate:** no coding until Farouk approves the First Breach
  plan. Design first (Marid + Gemini, FB-D00…FB-D08), then build
  (Farouk, FB-B..) — see plan §11 for sequence and Linear restructure
  proposal (history preserved: Done stays Done, superseded = Canceled
  with pointer, never rewritten in place).
- **PR #10 (`task/15-greybox-life`, cc8fc49): do not merge.** Pivot
  supersedes merging it as-is; Farouk QA was still "empty". Keep as
  reference/geometry salvage only, disposition (close unmerged vs
  cherry-pick) is Farouk's FB-D00 decision. [15] THE-13 stays In Progress
  with frozen description until then; QA never passed, so it closes as
  Canceled/superseded, never Done.
- Phase One slice is now the First Breach region (replacing the 14-room
  Sighing Shore slice). Full-game scale ambition unchanged in size
  (~500 rooms, 9 circles × 3–4 sub-areas, staged gates/cut rule,
  4–7 years part-time), traversed upward.
