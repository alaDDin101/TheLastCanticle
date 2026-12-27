# First Breach — Room Map (First Region)

Status: PROPOSAL integrated 2026-12-25 from design assignments 15/16.
Farouk (PO/QA) approves before any coding. Full design rationale, lore,
enemies/NPCs/boss, art/audio, pacing, build sequence:
`First-Breach-Plan.md` in this folder. This map supersedes
`Sighing-Shore-Map.md` as the first-region map (Sighing Shore material may
return as a higher circle; built rooms are geometry salvage only).

Shape: vertical spine (the barrier wall) + hub at its foot + two wings
(west = Verse, east = Step) in any order, both looping back to the hub
from above, then ascent + boss. 24 rooms: 16 critical / 8 optional.
~45 min first playthrough. Up = salvation; crack light widens toward
progress; navigate by "barrier wall on my right = going up".

## ASCII map

```
                              ▲ ASCENT (Circle 1, next region)
                              │
                        ┌───────────┐
                        │ R16 BOSS  │  The Breach Itself
                        │  Keeper   │  (inside the barrier)
                        └─────▲─────┘
                        ┌─────┴─────┐
                        │ R15 Mira  │  Antechamber of Eternity ★checkpoint
                        └─────▲─────┘
                   R24 ◄┌─────┴─────┐   R24 The Outer Dark (secret vista)
              (secret)  │ R14 Ascent│  Step parkour + Slab-Weight puzzle
                        └─────▲─────┘
                        ┌─────┴─────┐
                        │ R13 Gate  │  Gate of Two Witnesses ★checkpoint
                        │ Verse+Step│  chain-lift shortcut ⇢ R04
                        └─────▲─────┘
                              │  (reached via R04 high ledge, Step)
        WEST WING (Verse)     │            EAST WING (Step)
   ┌──────────┐  drop    ┌────┴────┐    ┌──────────┐
   │ R08 Verse│ ───────► │  R04    │ ◄─ │ R12 Ledge│  Step gauntlet home
   │ Memory 1 │ shortcut │  HUB ★  │    │ of Return│
   └────▲─────┘          │Threshold│    └────▲─────┘
   ┌────┴─────┐          │of Listen│    ┌────┴─────┐   R22 High Gallery
   │ R07 Vault│          └──▲──▲───┘    │ R11 Trial│ ─► of Names (Step)
   │ 3 Seals  │             │  │        │ Guardian │    [optional]
   └────▲─────┘             │  │        │ → STEP   │
   ┌────┴─────┐   R21       │  │        └────▲─────┘
   │ R06 Ledger│─► Shrine   │  │        ┌────┴─────┐   R19 Roost of
   │ Aurelian │   Uncounted │  │        │ R10 Hang-│─► Calcified Wings
   └────▲─────┘   [opt]     │  │        │ ing Road │   [optional]
   ┌────┴─────┐   R20       │  │        └────▲─────┘
   │ R05 Cells│─► Room That │  │        ┌────┴─────┐
   │ Counted  │   Repeats   │  │        │ R09 Span │  parkour + Wing intro
   └────▲─────┘   [opt]     │  │        │ Broken   │
        │         R18 Cell  │  │        │ Teeth    │
        │         of King   │  │        └────▲─────┘
        │         [opt,quest]  │             │
        └────────────┬──────┘  └─────────────┘
                     │   wing doors (either order)
                ┌────┴────┐        R17 Cistern of Ash [optional, Step,
                │ R03     │        below hub → talisman]
                │ Unchained│       R23 Vault Beneath the Gate
                │ Stair   │        [locked, Aurelian quest key]
                └────▲────┘
                ┌────┴────┐
                │ R02     │  Gallery of Repeated Falls (jump/hazards)
                └────▲────┘
                ┌────┴────┐
                │ R01     │  Pit of First Waking (wake, broken chain)
                └─────────┘  ▲ = critical path up   ★ = checkpoint shrine
```

Graph (spine): R01→R02→R03→R04 (hub) ⇄ {R05→R06→R07→R08⇢R04} and
{R09→R10→R11→R12⇢R04} → R13→R14→R15→R16→ascent.
Optional branches hang off R04 (R17, R23), R05 (R20), R06 (R21, R18 via
quest), R10 (R19), R12 (R22), R14 (R24).

## Room list

### Critical (16)
| # | Room | Purpose / teaches | Enemies / beats |
|---|---|---|---|
| R01 | The Pit of First Waking | Wake chained, chain already broken; run/jump prompts before obstacles | Mystery: who broke the chain? |
| R02 | Gallery of Repeated Falls | Jump, spikes/pit (1 dmg, return to safe ground) | Background souls fall/reset forever |
| R03 | The Unchained Stair | First combat; attack tutorial | The Repeated intro; unchained soul walks past, exits up |
| R04 | Threshold of Listening | HUB ★ checkpoint seal-shrine, heal tutorial; wing doors + high ledge (Step) + locked vault (quest key) all visible; great crack in bg | Three locks shown before keys exist |
| R05 | Cells of the Counted | West wing entry; shield-combat intro; counting cells; mural hint for R20 | Seal-Bearer intro, The Repeated |
| R06 | The Ledger Without Names | NPC Aurelian the Counter; conflicting name #1; optional quest (find his name in R22 → vault key) | Ledger has every name except yours |
| R07 | Vault of Sealed Mouths | REQUIRED puzzle 1: Three Seals (strike bells in soul-taught order) | Wrong order = toll reset, no damage |
| R08 | Chamber of the First Verse | MEMORY 1 accept/reject (no stat effect); gain First Verse; drop shortcut to R04 | Hands signing, a bell, name half-heard |
| R09 | Span of Broken Teeth | East wing entry; chained platforms over spike trench | Calcified Wing intro |
| R10 | The Hanging Road | Vertical chain-platform climb; air-attack; heal under pressure; ★ wing-mid checkpoint | Calcified Wings over gaps |
| R11 | Trial of the Empty Step | Verse Guardian (elite Seal-Bearer) → earn **Beatific Step**; safe practice pit | Guardian = same AI, more HP, extra slam |
| R12 | Ledge of Returning | Step tutorial gauntlet; land on R04 high ledge; shortcut opened | Hub reopened differently |
| R13 | Gate of Two Witnesses | Boss gate: First Verse chant + Step to seal; ★ checkpoint; chain-lift to R04 after opening | Seal-Bearer guard (sparse) |
| R14 | Ascent of the Barrier | Remix exam: Step parkour + REQUIRED puzzle 2 Slab-Weight; secret crack to R24 | All 3 enemy types, sparse |
| R15 | Antechamber of Eternity | ★ last checkpoint; NPC Mira of the Unchained; conflicting name #2; boss warning in lore | "The Keeper IS the gate" |
| R16 | The Breach Itself | BOSS: Keeper of the Last Seal, 2 phases; P2 core seals need Step; victory = crack of light, exit UP | Retry <30s from R15 |

### Optional (8)
| # | Room | Gate | Reward / content |
|---|---|---|---|
| R17 | Cistern of Ash | Step, below R04 | Auto-equip talisman taste (visible Step effect, no equip UI) |
| R18 | Cell of the King Who Wasn't | Aurelian quest | Lore + health shard |
| R19 | Roost of Calcified Wings | From R10, Step or hard jump | Combat challenge, resource shard |
| R20 | The Room That Repeats | From R05 | Optional puzzle 3 (3 doors, wrong = loop); memory fragment (flavour) |
| R21 | Shrine of the Uncounted | From R06 | NPC Toll-Keeper's Widow; lore/quest turn-in; shop parked |
| R22 | High Gallery of Names | Step, from R12 | Names wall (both NPC names for you); Aurelian quest item |
| R23 | Vault Beneath the Gate | Vault key (Aurelian quest) | Locked room: talisman/health upgrade |
| R24 | The Outer Dark | Secret crack in R14 | Vista of circles stacked above; mystery only, no exit |

## Player flow

1. **Wake (R01–R04, ~6 min):** move → hazards → first fight + unchained
   soul mystery → hub. See all three locks: two wing doors, high ledge,
   locked vault. Heal taught at hub shrine.
2. **Wing 1, either order (~9 min):** West = Seal-Bearer, Aurelian,
   Three Seals puzzle, Memory 1 + First Verse, drop home. East =
   parkour, Calcified Wings, Verse Guardian, Beatific Step, Step home
   onto the hub ledge. Optional detours likely (R20/R21 west, R19 east).
3. **Wing 2 (~9 min):** the other wing; Step-first players stun in R07
   and reach R17/R22 early; Verse-first players get Step second. Hub
   visibly changed either way. Neither wing needs the other; no softlock
   (one-way drops/shortcuts home; death → hub or wing-mid shrine).
4. **Optional sweep (~6 min, skippable):** with Step + quest progress:
   R17 talisman, R22 names/Aurelian turn-in → vault key → R23, R18.
5. **Ascent (~6 min):** R13 two-key gate (Verse + Step) → chain-lift
   shortcut home → R14 Slab-Weight + parkour exam (+ R24 secret) →
   R15 Mira, last shrine.
6. **Boss + breach (~9 min, 2–4 attempts):** R16 Keeper P1 chain/shield
   language → P2 Step core seals → barrier splits upward, first light,
   ascend alone. Region remains revisitable for missed optionals.

## Rules / gates

- **Beatific Step** (R11): one slab at a time, breaks after step-off /
  short timer, drop-stun on enemies. Gates: R04 high ledge, R13 seal,
  R14, boss P2, R17/R19/R22. Taught in R11, tested R12, examined R14.
- **First Verse** (R08): key item; with Step opens R13. Two-key gate =
  both wings mandatory, order free.
- **Vault key** (Aurelian quest via R22): opens R23 only; never gates
  progress. Required puzzles never depend on optional items/quests.
- **Checkpoints (seal-shrines):** R04 hub, wing-mids (R06/R10 area),
  R13, R15. Death loses only position; resource resets per current rules.
  Never >3 rooms from hub without a shortcut: R08→R04 drop, R12→R04
  ledge, R13→R04 chain-lift.
- **Hazards:** spikes/pits = 1 HP + return to last safe ground, never
  instant death. Checkpoint or safe ground before every hard jump.
- **Memory 1** (R08): accept/reject, no stats/gear either way; changes
  one Mira line + breach crack colour. R20 fragment is flavour only.
- **Enemies:** The Repeated (R03/R05/R14), Seal-Bearer (R05/R13/R14,
  elite Verse Guardian R11), Calcified Wing (R09+). No summons, no
  soul-currency drops in this region.
- **Cut floor (19 rooms)** if slipping: cut R24 → R20 → R19 → Widow NPC
  (R21 lore-only) → merge R09+R10. Never cut hub lock visibility, either
  wing, Memory 1, boss P2 seals, Step reopening the hub.
- **Greybox standard:** compact rooms, prompts before obstacles,
  reachable ledges (Step reach verified), silhouettes/fog/light layers,
  something to do in every room — density/feel are acceptance criteria
  (PR #9/#10 lesson). PR #10 is not merged; Sighing Shore rooms are
  geometry salvage only, pending Farouk's disposition decision.
