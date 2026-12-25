# Task Backlog — The Last Canticle (Phase One, Unity)

First area: **The Sighing Shore**. Theme: redemption in Dante's Hell.

## How we work
- **Farouk = Product Owner + Quality Assurance + Developer** (role change 2026-12-24). Owns scope, priorities, acceptance, final quality judgment, implementation: Unity setup, code, technical decisions. Asks Marid for technical help only when he wants it.
- **Marid = Project Manager.** Organizes backlog/order, audits tasks, reviews, recommends options, tracks progress. Does not own scope or final acceptance; says what is ready/next and whether criteria appear met — Farouk decides. Linear authority/status rule unchanged.
- Tasks are worked **one by one, in order**. No daily task messages. Farouq pulls the next task when the current one is done and reports the result; Muse updates status here and on the goal.
- **Implementation order (how to know what comes next):** follow the global sequence number in square brackets at the start of each Linear title — `[01]` first, then `[02]`, up to `[44]`. Sort Linear by title to see the order. The sequence is phase order, then task number, with two dependency exceptions: **1.8 Greybox HUD is [09]** (right after 1.5 Heal + resource, before 1.6 Camera) and **2.8 Room transitions is [14]** (right after 2.1 Level map design, before building rooms in 2.2). Each Linear description also starts with "Execution order: #N of 44 — do after …". Current task: **[12] 2.0 Ability design** (THE-45, Backlog, audited 2026-12-23 — design session: Gemini proposes, Marid critiques, Farouk picks; not yet In Progress); [01]–[11] are Done.
- Each task is sized for roughly one work session (max ~2 hours). If a task proves bigger, Muse splits it — it does not silently grow.
- A task is **Done** only when its acceptance criteria pass in a playable build and the work is committed to Git.
- **Branch + PR workflow (adopted 2026-12-21):** one branch per task, named `task/NN-short-name` (e.g. `task/05-jump-feel`). Farouq pushes the branch, opens a pull request to `main`, and sends Muse the PR link + play-test results. Muse reviews the diff, verifies acceptance criteria, and approves or requests changes in chat/Linear. Farouq merges only after approval; then Muse marks the task Done and assigns the next. Pure design/review tasks (2.0, 2.1, 5.1, 6.5) skip the branch/PR step.
- **Linear task descriptions (expanded 2026-12-21 at Farouq's request):** every issue [01]–[44] now tells him exactly what to do — Goal, numbered Do-this steps (behavior-level, no code), Out of scope, Done-when checklist, and Report back. Coding tasks also carry the branch + PR workflow with their exact branch name.
- **Originality principle (2026-12-22):** The Last Canticle must be original — different lore, story, abilities, and feel in play. Hollow Knight / Silksong are inspiration for quality bar and genre only, never mechanics, names, or identity copied as-is. Abilities are undecided and designed together in 2.0 before level design.
- New ideas go to the Later list at the bottom. They do not enter the current phase.

Status key: `[ ]` To do · `[~]` In progress · `[x]` Done

---

## Phase 0 — Project foundation
Goal: a Unity project that opens, plays, and builds.

- [x] **0.1 Project setup** — Create the Unity 2D project, folder structure, first scene, Git repo with Unity .gitignore, first commit.
  Done when: project reopens cleanly, scene saved, first commit exists.
- [x] **0.2 Greybox room + player placeholder** — One test room (floor, platforms, walls), a placeholder player object with physics/collision, camera framing the room.
  Done when: pressing Play shows the room and player; player falls and lands on the floor.
- [x] **0.3 Build smoke test** — Produce a standalone build and run it outside the editor.
  Done when: the build launches and shows the greybox room.

## Phase 1 — Core movement & combat (greybox)
Goal: moving and fighting feels good with placeholder shapes.

- [x] **1.1 Run + jump** — Horizontal movement, jump only when grounded, land on platforms.
  Done when: player runs both directions, jumps, lands; no mid-air jumps.
- [x] **1.2 Jump feel** — Variable jump height, coyote time, jump buffering.
  Done when: short tap = short hop, hold = full jump; late/early jump presses still feel fair.
- [x] **1.3 Attack** — Facing direction, melee attack with a hitbox, a dummy target that reacts.
  Done when: attacking the dummy registers hits only in range and facing; whiffing does nothing.
- [x] **1.4 Health, damage, death** — Player health, taking damage with brief invincibility, death and respawn at room start.
  Done when: repeated hits kill the player; respawn restores full health.
- [x] **1.5 Heal + resource** — Hitting enemies/dummy earns resource; spending it heals over a short channel that can be interrupted.
  Done when: heal only works with enough resource; taking damage mid-heal cancels it.
- [x] **1.8 Greybox HUD** — Functional health + resource display (placeholder shapes/text) so 1.4/1.5 are testable; final UI art stays 5.7. (Numbered 1.8 to avoid renumbering; do here, after 1.5.)
  Done when: taking damage/healing visibly changes HUD; resource gain/spend readable.
- [ ] **1.6 Camera** — Smooth follow with look-ahead, clamped so it does not show outside the room.
  Done when: camera tracks movement without jitter or revealing void.
- [x] **1.7 Hazards** — Spikes/pits that damage or kill and respawn the player.
  Done when: hazards are readable and punishment is consistent.

## Phase 2 — The complete level (greybox)
Goal: the full 15–25 minute level loop works start to finish.

- [ ] **2.0 Ability design — original ability set** — Muse + Farouq design abilities together before level design: Muse proposes 6–9 original Dante/redemption/pilgrim concepts (traversal use, combat use, gate type, obtain/story beat, why not HK clone); Farouq picks Phase One first ability + full-game shortlist/order; double jump expected in original form; resource/heal identity decided. Design task, no branch/PR. (Linear THE-45, [12].)
  Done when: first ability chosen, shortlist/order agreed, gate types named.

- [ ] **2.1 Level map design** — Room-by-room map on paper/digital: entrance, tutorial beats, locked path, ability location, backtrack route, shortcut, secrets, boss arena. Reviewed with Muse before building.
  Done when: the loop is clear on one page and room count is 12–18.
- [ ] **2.2 Entrance + tutorial rooms** — First rooms teach move, jump, attack, heal through layout, not text walls.
  Done when: a new player learns controls by playing.
- [ ] **2.3 Middle rooms + locked path** — Exploration rooms and a path visibly blocked until the ability is earned.
  Done when: player reaches the block, understands it needs something they lack.
- [ ] **2.4 Ability unlock + gate** — One traversal ability (chosen in 2.0 Ability design) placed in the level; the locked path opens with it.
  Done when: before = impossible, after = passable, and the ability feels good everywhere.
- [ ] **2.5 Shortcut + secrets** — A shortcut back to an early area; 1–2 optional secrets.
  Done when: shortcut meaningfully cuts backtracking; secrets reward curiosity.
- [ ] **2.6 Boss arena + level end** — Arena space and an end trigger after the boss placeholder.
  Done when: the level can be played entrance → boss door without debug tools.
- [ ] **2.7 Full playthrough pass** — Play the whole greybox level; note pacing, dead ends, unfair jumps; fix layout issues.
  Done when: a full run takes roughly 15–25 minutes and flows without confusion.

- [ ] **2.8 Room transitions** — Moving between rooms/scenes without breaking player state/camera; door/edge transitions.
  Done when: player crosses every room boundary both ways, state persists, camera correct in each room.

## Phase 3 — Enemies & boss
Goal: combat challenges that teach through telegraphs.

- [ ] **3.1 Enemy foundation** — Shared enemy health, taking hits, knockback, death, damaging the player on contact/attack.
  Done when: a placeholder enemy can be fought and killed cleanly.
- [ ] **3.2 Ground enemy** — Patrols, notices player, charges/attacks with a readable telegraph.
  Done when: a new player can learn its timing without instructions.
- [ ] **3.3 Flying enemy** — Hovers/moves in air, pressures positioning and upward attacks.
  Done when: it forces a different response than the ground enemy.
- [ ] **3.4 Ranged or armored enemy** — Forces patience, heal-window decisions, or approach timing.
  Done when: rushing it is punished; waiting for its opening works.
- [ ] **3.5 Enemy placement + difficulty curve** — Place enemies across the level; early = teaching, late = combinations.
  Done when: difficulty rises gradually; no room feels unfair or empty.
- [ ] **3.6 Boss — phase 1** — Boss with 3–4 telegraphed attacks and clear punish windows.
  Done when: every attack can be read and dodged; the fight is winnable without healing spam.
- [ ] **3.7 Boss — phase 2 + fight shell** — Behavior change at 50% health, boss intro moment, death sequence, level-complete trigger.
  Done when: the fight escalates noticeably and victory ends the slice.

## Phase 4 — Game systems & shell
Goal: it behaves like a real game around the level.

- [ ] **4.1 Checkpoints + save/load** — Checkpoint respawn; ability, shortcut, and boss state persist between sessions.
  Done when: close and reopen the game; progress is intact.
- [ ] **4.2 Title, pause, settings** — Title screen, pause menu, volume/fullscreen settings, quit.
  Done when: a player can start, pause, adjust, and exit without the editor.
- [ ] **4.3 Map screen** — Simple map showing visited rooms and player position.
  Done when: the map helps navigation without revealing unvisited rooms.
- [ ] **4.4 Gamepad + input polish** — Full gamepad support alongside keyboard; sensible default bindings.
  Done when: the whole slice is playable on gamepad alone.
- [ ] **4.5 End-of-slice screen** — Completion screen that teases the larger hell world and returns to title.
  Done when: finishing the boss gives a clean ending beat.

## Phase 5 — Art & audio
Goal: replace greybox; screenshots look like a real game. Gameplay stays untouched.

- [ ] **5.1 Art direction lock** — Palette, silhouette style, mood references for the hell region; one style test room.
  Done when: the test room's look is approved as the target for everything else.
- [ ] **5.2 Player art + animation** — Idle, run, jump, fall, attack, heal, hurt, death.
  Done when: every action reads clearly at gameplay speed.
- [ ] **5.3 Enemy + boss art + animation** — Sprites and animation for all 3 enemies and the boss, telegraphs preserved.
  Done when: attacks are as readable as they were in greybox.
- [ ] **5.4 Environment art** — Tileset, background/foreground parallax layers, props for the whole level.
  Done when: no greybox shapes remain visible in normal play.
- [ ] **5.5 Lighting + effects** — Lighting mood, particles, hit effects, screen shake, hit-stop.
  Done when: hits feel impactful and the hell atmosphere lands.
- [ ] **5.6 Audio** — Sound effects for actions/enemies/UI, one music track + boss variant.
  Done when: no silent actions; music supports exploration vs. boss.
- [ ] **5.7 UI art pass** — Health, resource, menus, and map in final style.
  Done when: UI matches the game's look and stays readable.

## Phase 6 — Polish, playtest, ship the slice
Goal: a stranger can download it, finish it, and want more.

- [ ] **6.1 Juice + balance pass** — Landing/attack feedback, damage and heal-economy tuning, checkpoint spacing.
  Done when: combat feels responsive and deaths feel fair.
- [ ] **6.2 External playtest build** — Clean build shared with 3–5 testers; collect completion time, deaths, stuck points.
  Done when: feedback is recorded and grouped by issue.
- [ ] **6.3 Fix top issues** — Fix only the top ~10 playtest issues; park the rest in Later.
  Done when: no tester-blocking bug or confusion point remains.
- [ ] **6.4 Release the slice** — Public build (itch.io or similar) with a short page and screenshots.
  Done when: a stranger can download and finish it unaided in 15–25 minutes.
- [ ] **6.5 Retrospective + next phase decision** — Review what worked, what to cut/change; decide the next region/lore expansion (Dante-inspired hell) with Muse.
  Done when: lessons are written down and the next backlog is agreed.

---

## Later list (not Phase One)
Inventory/crafting, shops, skill trees, multiple weapons beyond starter Scourge, equip UI, dialogue trees, additional hell circles/regions, full lore and story, multiplayer, procedural generation, voice acting, localization. (Approved exception: 1 auto-equipped talisman taste in [18] optional secret, no UI.)

## Progress log
- 2026-12-20: Backlog created. Working agreement: Muse = Product Owner (scope, order, acceptance, tracking), Farouq = Developer (implementation). No daily task messages, no code in tasks unless Farouq asks. Current task: **0.1 Project setup**.
- 2026-12-20: Working title **The Last Canticle**; first area **The Sighing Shore**. Phase Two level is this area. Current task unchanged: 0.1 Project setup.
- 2026-12-20: Plan and names are fixed. Muse proposes any plan/backlog/name change to Farouq first and edits only after he has read/agreed; no silent changes. Farouq starting Task 0.1 and will report updates/new ideas.
- 2026-12-20: Farouq started Task 0.1 Project setup. Awaiting his progress report (Unity version, project name, first commit).
- 2026-12-20: Farouq reported Task 0.1 mostly done: Unity project created, main scene "Test Room" with ground and main camera (already part of 0.2). Git/GitHub not connected yet — he plans to do it later. PO decision: local Git + Unity .gitignore + first commit still required to close 0.1; GitHub remote can wait. Unity version/project name/folder structure not yet reported.
- 2026-12-20: Task 0.1 DONE. Farouq built a folder structure (ChatGPT-suggested, his choice as developer), finished Git + first commit, works fine. Task 0.2 assigned: complete Test Room greybox (platforms/walls) + player placeholder that falls and lands; camera frames room; save + commit. Unity version still to report.
- 2026-12-20: Task 0.2 reported complete: Test Room enclosed (ground, ceiling, walls), three platforms, rectangle player falls from the air. Commit/camera framing to confirm in next report. Task 0.3 Build smoke test assigned — last Phase 0 task; Phase 1 movement follows.
- 2026-12-20: Task 0.3 reported working: game runs, rectangle falls and lands on the ground. PHASE 0 COMPLETE (3/3). Phase 1 started; Task 1.1 Run + jump assigned. Build/commit confirmation and Unity version still to report.
- 2026-12-20: Task 1.1 DONE. Test Room fully functional; square player moves left/right and jumps, blocked by platforms, ground, ceiling, and walls. Farouq stopping for the day. Next task when he returns: 1.2 Jump feel (variable height, coyote time, buffering). Day one total: Phase 0 complete + Task 1.1.
- 2026-12-21: GitHub repo is `alaDDin101/TheLastCanticle`. Farouq authorized GitHub and said Muse can access the game repo, but verification still returned access denied (403) — app installation/repo selection or connector read permission still to confirm.
- 2026-12-21: Farouq decided to park GitHub access troubleshooting; Muse verifies game tasks from his reports for now. Repo remains alaDDin101/TheLastCanticle; retry GitHub access later.
- 2026-12-21: Task 1.2 Jump feel assigned (Farouq pulled it after parking GitHub). Variable jump height, coyote time, jump buffering. Awaiting his report.
- 2026-12-21: Farouq connected Linear and authorized Muse to manage tasks by itself without asking — add/edit/manage tasks in Linear as needed, ONLY within TheLastCanticle workspace scope. Backlog setup in Linear started (phases as projects, 41 tasks as issues).

- 2026-12-21: Farouq authorized Muse to add/edit/delete/reorder Linear tasks freely if tasks are missing (TheLastCanticle only). PO review found two gaps and added them: 1.8 Greybox HUD (THE-43, Phase 1, Backlog, after 1.5 conceptually) and 2.8 Room transitions (THE-44, Phase 2, Backlog). Backlog total now 43 tasks.

## Linear backlog (set up 2026-12-21)
- Workspace/team: TheLastCanticle (key THE). Muse manages tasks there by itself per Farouq, only within TheLastCanticle scope; plan/scope/name changes still need his agreement.
- 7 phase projects, 43 issues (THE-2…THE-44). Statuses: Done 4 (0.1, 0.2, 0.3, 1.1), In Progress 1 (1.2 Jump feel = THE-6), Backlog 38. Default THE-1 "Get familiar with Linear" left untouched.
- P-THE-1 The Last Canticle — Phase 0: Project foundation (3 issues) — https://linear.app/thelastcanticle/project/the-last-canticle-phase-0-project-foundation-1e5627c49156
- P-THE-2 The Last Canticle — Phase 1: Core movement & combat (greybox) (8 issues) — https://linear.app/thelastcanticle/project/the-last-canticle-phase-1-core-movement-and-combat-greybox-eb6a50b41835
- P-THE-3 The Last Canticle — Phase 2: The complete level (greybox) (8 issues) — https://linear.app/thelastcanticle/project/the-last-canticle-phase-2-the-complete-level-greybox-915be8cdbdd7
- P-THE-4 The Last Canticle — Phase 3: Enemies & boss (7 issues) — https://linear.app/thelastcanticle/project/the-last-canticle-phase-3-enemies-and-boss-b33d844e3f93
- P-THE-5 The Last Canticle — Phase 4: Game systems & shell (5 issues) — https://linear.app/thelastcanticle/project/the-last-canticle-phase-4-game-systems-and-shell-f788ed0083b3
- P-THE-6 The Last Canticle — Phase 5: Art & audio (7 issues) — https://linear.app/thelastcanticle/project/the-last-canticle-phase-5-art-and-audio-256bd2508253
- P-THE-7 The Last Canticle — Phase 6: Polish, playtest, ship the slice (5 issues) — https://linear.app/thelastcanticle/project/the-last-canticle-phase-6-polish-playtest-ship-the-slice-377286f7e180
- Issue map: 0.1=THE-2, 0.2=THE-3, 0.3=THE-4, 1.1=THE-5, 1.2=THE-6, 1.3=THE-7, 1.4=THE-8, 1.5=THE-9, 1.6=THE-10, 1.7=THE-11, 2.1=THE-12, 2.2=THE-13, 2.3=THE-14, 2.4=THE-15, 2.5=THE-16, 2.6=THE-17, 2.7=THE-18, 3.1=THE-19, 3.2=THE-20, 3.3=THE-21, 3.4=THE-22, 3.5=THE-23, 3.6=THE-24, 3.7=THE-25, 4.1=THE-26, 4.2=THE-27, 4.3=THE-28, 4.4=THE-29, 4.5=THE-30, 5.1=THE-31, 5.2=THE-32, 5.3=THE-33, 5.4=THE-34, 5.5=THE-35, 5.6=THE-36, 5.7=THE-37, 6.1=THE-38, 6.2=THE-39, 6.3=THE-40, 6.4=THE-41, 6.5=THE-42, 1.8=THE-43, 2.8=THE-44
- 2026-12-21: Linear backlog set up in TheLastCanticle team: 7 phase projects (P-THE-1…P-THE-7), 41 issues (THE-2…THE-42); 0.1/0.2/0.3/1.1 Done, 1.2 Jump feel In Progress (THE-6), rest Backlog.
- 2026-12-21: All 43 Linear issue descriptions expanded at Farouq's request (Goal / Do this in order / Out of scope / Done when / Report back; no code). Branch + PR workflow adopted and added to coding tasks [05]–[42] (branch `task/NN-short-name`, PR to main, Muse reviews/approves, Farouq merges, then Done + next assigned); skipped for done tasks [01]–[04] and pure design tasks 2.1/5.1/6.5.
- 2026-12-21: OpenAI API connected as second code reviewer (custom.openai, helper ~/workspace/custom-connectors/custom.openai/bin/review.py, default model gpt-5.3-codex chosen from verified list of 95 models). Credential verified via list-models; test prompt "hi chatgpt iam muse" returned HTTP 429 credit_balance_exhausted — Farouq must add OpenAI API credits before reviews run. Hourly PR job updated: Muse reviewer + OpenAI second review pre/post merge, Muse PO final call, fallback to Muse-only on OpenAI failure.
- 2026-12-21: Cursor connected as second code reviewer replacing OpenAI (parked, no API credits). Helper ~/workspace/custom-connectors/custom.cursor/bin/review.py built and hourly review job rewired (Cursor read-only review pre/post merge, Muse PO final call, Muse-only fallback). Blocked: Cursor free plan returns 403 plan_required, cloud agents need Pro. Test "hi cursor iam muse" could not run until upgrade; wiring activates automatically after.
- 2026-12-22: Originality direction from Farouq: abilities undecided, Muse helps design them, game must not repeat HK/Silksong as-is. Added 2.0 Ability design (THE-45, [12]) before 2.1; renumbered old [12]–[43] to [13]–[44] in Linear (total 44, branch names updated). Originality notes on 2.1/5.1.
- 2026-12-21: Gemini free tier connected as second code reviewer replacing Cursor (plan_required) and OpenAI (no credits), both parked. Helper ~/workspace/custom-connectors/custom.gemini/bin/review.py, default gemini-3.8-flash with fallback to 3.5-flash-lite (verified working; Flash models 503 high demand at test). Test "hi gemini iam muse" replied successfully. Hourly review job rewired: Muse + Gemini reviews pre/post merge, Muse PO final call.

- 2026-12-22: [05] 1.2 Jump feel DONE — PR #1 merged (7e6d38b), post-merge Muse+Gemini verification PASS (main identical to approved 953dd6f). THE-6 Done, [06] 1.3 Attack (THE-7, branch task/06-attack) In Progress.
- 2026-12-22: [06] 1.3 Attack DONE — PR #2 merged (24d7294), post-merge Muse+Gemini verification PASS (main identical to approved 484a125). THE-7 Done, [07] 1.4 Health, damage, death (THE-8, branch task/07-health-damage-death) In Progress.

- 2026-12-22: [07] 1.4 Health, damage, death DONE — PR #3 merged (cd64a04), post-merge Muse+Gemini PASS (main identical to approved f68cf41). THE-8 Done. [08] 1.5 Heal + resource (THE-9) audited while Backlog before In Progress (originality placeholder rule + watch-outs added), then In Progress, branch task/08-heal-resource.
- 2026-12-23: [08] 1.5 Heal+resource and [09] 1.8 Greybox HUD DONE — Farouk confirmed HUD tested works fine; THE-9/THE-43 Done in Linear. [10] 1.6 Camera (THE-10) audit verified in Backlog, then In Progress, branch task/10-camera.
- 2026-12-23: **Merged game loop base approved by Farouk** (see Production Plan "Approved game loop"): save own soul only; historical NPCs quests/rewards/shop/abilities; ambiguity/amnesia, conflicting NPC identities, accept/reject memories; 9 concentric circles × 2–3+ map parts; explore → memory → Warden → Verse → descend. Cuts: no movement drag, no phasing/shifting, ability earned quest/boss not bought, double-jump original form + heal identity in [12] 2.0. Order/status unchanged.

- 2026-12-23: [10] 1.6 Camera DONE — PR #6 merged main 01a84bb, tree = approved 3b3ab08, post-merge Muse+Gemini PASS, THE-10 Done. [11] Hazards audited in Backlog; decisions pending.

- 2026-12-23: [11] Hazards decisions approved by Farouk (spikes 1 dmg + last safe ground; pit last safe ground + 1 dmg), written into THE-11 in Backlog, verified, moved In Progress.
- 2026-12-23: PR #7 [11] Hazards merged by Farouk as main df83076 (tree f96c19a = approved 36e3df5). Post-merge Muse PASS + Gemini flash-lite PASS. THE-11 Done; [01]–[11] Done, Phase 1 foundations complete. [12] 2.0 Ability design THE-45 audited while Backlog (approved loop context, Gemini-proposes/Marid-critiques/Farouk-picks session shape, watch-outs); NOT In Progress yet — starts when Farouk pulls the design session.
- 2026-12-23: [12] 2.0 Ability design DONE — Farouk accepted Marid's recommendation (Gemini assignment 04): Phase One first ability **Beatific Step** (glyph-slab double jump, drop-stun), earned from the **Warden** (interpreted as mid-level mini-boss/verse guardian so unlock→backtrack→final boss flow works — confirm with Farouk). Shortlist: Dirge → Shrine → Stigma → reworked Ash → Anchor-memory late. Cut: Syllogism (phasing), Pendulum (physics cost). Heal = **Litany** (Recollection, slow-walk chant, gradual consume; follow-up implementation task to log). THE-45 Done. [13] 2.1 Level design audited in Backlog with loop/ability/gate context; NOT In Progress — open decisions listed in issue.
- 2026-12-23: **Puzzles direction (Farouk):** some rooms/quests require solving puzzles to finish; some puzzles optional for secrets/rewards. Types fit abilities (Beatific Step slab Phase One; Shrine/Dirge/Stigma later), reusable primitives only (solo cost). Recorded in plan + [13] audit; count decided in [13]. No new task — covered by level/quest tasks, gap check in [13].

- 2026-12-23: [13] 2.1 Level design DONE — merged Sighing Shore layout approved by Farouk (14 rooms, files/Sighing-Shore-Map.md). THE-12 Done. Next [14] 2.8 Room transitions audited in Backlog.
- 2026-12-23: [14] 2.8 Room transitions IN PROGRESS — Farouk approved: single scene room areas, instant cut + camera snap, 2-3 throwaway greybox test rooms. THE-44 decisions written while Backlog, verified, moved In Progress. Branch task/14-room-transitions.
- 2026-12-23: [14] 2.8 Room transitions DONE — PR #8 merged main df3d3e3, tree = approved fb7081b, post-merge Muse+Gemini PASS, THE-44 Done. [01]–[14] Done. [15] 2.2 Entrance + tutorial THE-13 audited in Backlog vs map R01–R03; open decisions pending Farouk.
- 2026-12-23: [15] 2.2 Entrance + tutorial rooms IN PROGRESS — Farouk approved: new scene `01_TheSighingShore`, R02 dummy only, tiny key prompts, scope R01–R03. THE-13 decisions written while Backlog, stale lines fixed, verified, moved In Progress. Branch task/15-entrance-tutorial-rooms. [01]–[14] Done.

- 2026-12-23: Standard approved by Farouk — every future coding task gets a `## 🤖 AI IMPLEMENTATION PROMPT` section in its Linear description during the pre-In-Progress audit. Gemini drafts, Marid finalizes. Includes inspect/reuse, build spec, constraints/out of scope, acceptance tests, report/PR format. Task definition wins on conflict.

- 2026-12-24: **Staged 500-room ambition APPROVED by Farouk; Phase One unchanged, no Linear changes.** Full game: open-world/non-linear (need not explore all rooms/areas to finish; much optional content), 9 circles as main areas × 3–4 sub-areas each (27–36, decided later), ~500 rooms total (~55/circle, ~14–18/sub-area; Sighing Shore 14 = one Circle 1 sub-area), ~35% critical (~175) / ~65% optional (~325), 20–25h main / 35–45h completion, 3 endings from memories accepted/rejected/unfound. Guardrails: bosses 12–16, abilities 5–6, NPCs 18–27, enemies 18–24. Honest timeline 4–7 years part-time. Stages+gates: Phase One slice (gate: playtesters finish/want more) → Circle 1 complete ~55 rooms (gate: response + ≤~3h/room) → Circles 2–4 early-access chunk → Circles 5–9 + endings per-circle shippable. Cut rule: stage slips >6 months → cut optional rooms first. Detail: Production Plan "Full-game scale ambition".
- 2026-12-24: **Weapons + talismans APPROVED by Farouk (all 4 recommendations).** 4 weapons, starter **Scourge**, swap only at shrines/checkpoints, weapons never gate traversal; 20–24 downside talismans, slots 2→4, mostly optional acquisition; endings from memories not equipment. Phase One: Scourge identity only + 1 auto-equipped talisman (visible Beatific Step effect, no equip UI) in optional secret after Beatific Step — folded into **[18] 2.5 Shortcut + secrets (THE-16, Backlog)** replacing placeholder reward, exact effect in [18] audit. No new task/renumbering; [15] In Progress untouched. Detail: Production Plan "Weapons + talismans".

## First Breach pivot (Farouk approved 2026-12-25) — backlog superseded in part

Major pivot: first region is now **First Breach** (deepest Hell, barrier
at the edge of eternity; escape begins the salvation **ascent** through
the circles). The Sighing Shore is superseded as first region. Full plan:
`files/First-Breach-Plan.md`; map: `files/First-Breach-Map.md`.
**Planning phase — no coding until Farouk approves the plan.**

- [01]–[14] Done foundations stand and carry over (movement, combat,
  heal placeholder, HUD, camera, hazards, room transitions, ability
  design). [13] Sighing Shore level map is superseded as first-region
  design (history kept, not edited).
- [15] Entrance + tutorial rooms (THE-13, In Progress): QA never passed
  ("still empty"). **PR #10 (`task/15-greybox-life`) must not be merged**
  — reference/geometry salvage only, pending Farouk's disposition
  decision. THE-13 description stays frozen (status rule); it will close
  as Canceled/superseded, never Done.
- [16]–[20] Sighing Shore rooms/boss/playthrough, [21]–[27] enemies/boss
  as written, [33] art direction: superseded — to be Canceled with
  pointer comments/labels in Linear once Farouk approves the restructure
  (concepts carry into First Breach design; THE-14's life-template stays
  as reference). Do not start any of them.
- [28]–[32], [34]–[39], [40]–[44] systems/art/polish: frozen Backlog,
  re-audited/renumbered into First Breach build tranches only after the
  design gate. Do not start during design phase.
- New sequence (proposal, plan §11): **Design first — Marid + Gemini**
  FB-D00 PR #10/THE-13 disposition → FB-D01 canon lock → FB-D02 structure
  → FB-D03 room map → FB-D04 player kit → FB-D05 enemies/boss → FB-D06
  NPCs/memories → FB-D07 art/audio + greybox-life v2 → FB-D08 build
  slicing + AI prompt pack (final gate). **Then Build — Farouk** FB-B..
  session-sized tasks, created only after FB-D08 + Farouk approval.
  Working rules unchanged: audit before In Progress, description frozen
  once In Progress, AI prompt in every coding task, branch + PR,
  Muse+Gemini review, Farouk play verdict is final QA, tasks pulled
  when ready, never pushed.

## First Breach decisions (Farouk, 2026-12-25)
Boss Keeper of the Last Seal as-is; Memory 1 ambiguous/no-stat; Cracked Pilgrim approved; Beatific Step + Litany stay; old Sighing Shore rooms discarded entirely; 24-room plan proceeds (19 cut floor). Design FB-D02–D07 executed by Marid+Gemini; FB-D08 final gate prepared for Farouk approval before any Farouk coding.
