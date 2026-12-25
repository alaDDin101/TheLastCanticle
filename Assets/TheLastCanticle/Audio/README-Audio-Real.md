# First Breach — Real Audio Pack (CC0)

**Date:** 2026-12-25 · **31 audio files, 5.6 MB** · Replaces the synthesized placeholders in `../06-Audio/` (kept for reference; do not ship both).
**Licence:** every file is **CC0 1.0 Universal** (public domain dedication) — commercial use, modification and redistribution allowed, no attribution required. Full per-file manifest: `LICENSES.md`. Credit the authors anyway in game credits; it costs nothing.

> ⚠️ **Audition gate (Farouk, PO/QA):** variants were selected by source description, duration and measured level (ffprobe/ffmpeg volumedetect) — not by ear. Play each once in Unity/your player and reject any that feel wrong; alternates are one download away from the same CC0 packs (see LICENSES.md).

## PM platform decision

| Platform | Verdict | Why |
|---|---|---|
| **OpenGameArt (CC0 filter)** | ✅ **Chosen — all 31 files** | Per-asset `License(s): CC0` field verified on each source page; direct file download, no account; CC0 permits storing the raw files in this project folder/repo. |
| Kenney (CC0) | ✅ Approved backup, not needed | Clean CC0, but generic/UI-leaning; rubberduck/Fantozzi recordings fit stone/chains better. |
| Freesound (CC0 only) | ⏸ Later, with Farouk's account | Excellent real field recordings and per-sound CC0, but original-file download requires a free registered account/OAuth; previews are low-bitrate and not for shipping. Do not create an account in Farouk's name. Future picks already verified CC0 in `../08-Free-Assets/Free-Asset-Shortlist.md`: Chain.ogg by egomassive, door lock slide chain rattle by kyles, Opening the sarcophagus by Breviceps — Farouk downloads the originals, then they join this folder + manifest. |
| Sonniss #GameAudioGDC | ❌ Not for this pack | Royalty-free commercial use, no attribution — but licence forbids distributing the sounds *as sounds* (standalone/library) and AI training; bundles are multi-GB. Storing raw files in a shared project folder/repo is exactly the prohibited shape. Revisit only as in-Unity-only assets kept out of any public repo. |
| Pixabay audio | ❌ Not for this pack | Current content is Pixabay Content License, **not CC0** (CC0 only pre-2019-01-09); standalone redistribution banned; some music is Content-ID registered (claim risk on trailers). |
| Wikimedia Commons | ⏸ Not needed | Viable CC0/PD source, but OGA covered every category with game-ready loops/one-shots. |

Rejected during selection: OGA "Church Bell" by Ulrich Metzner is **CC-BY-SA 3.0** (share-alike — excluded); OGA "wind1" by Luke.RUSTLTD is CC0 but PureData-synthesized wind — skipped because Farouk asked for real audio; wind is covered by the recorded dungeon bed below.

## What's inside & how to use it in Unity

### Music/ — light ambient music loops (set AudioSource **Loop = on**, volume ~0.35–0.5 under ambience)
| File | Duration | Character (source description) | Suggested use |
|---|---|---|---|
| `Music_Light_AbandonedCastle_Loop.ogg` | 32.2 s | Spooky electric-piano ("Blow Glass") loop, StarNinjas | **Primary First Breach music** — light, haunted, not orchestral |
| `Music_Light_SacredSprings_Loop.ogg` | 24.7 s | Relaxing/holy electric-piano loop, StarNinjas | Sighing Shore / memory / shrine moments; A/B against the above |

### Ambience/ — beds (Loop = on; layer, don't stack all three at full volume)
| File | Duration | Level (mean) | Suggested mix |
|---|---|---|---|
| `Amb_Dungeon_WindDrips_Loop.ogg` | 94.3 s | −29.7 dB (quiet) | **Main bed**: low wind + water drips. Volume ~0.8–1.0 |
| `Amb_Cave_DarkCavern_Loop.ogg` | 120.0 s | −14.9 dB (loud, peaks 0 dB) | Deep/boss-room layer. Volume ~0.25–0.4, never 1.0 |
| `Amb_Water_Dripping_Loop.ogg` | 20.1 s | −40.2 dB (very quiet) | Water/drip accent layer near shore/vaults. Volume 1.0, or normalize +12 dB in an editor first |

Recipe: Dungeon bed always on + music at 0.4 + dripping layer near water + Dark Cavern crossfaded in for the Warden/seal room.

### SFX/ — one-shots (Loop = off; randomize pitch 0.95–1.05 on repeats)
| Group | Files | Notes |
|---|---|---|
| Footsteps (stone) | `Footstep_Stone_L1–L3`, `R1–R3` (0.32–0.37 s) | Real recorded steps, Fantozzi. Alternate L/R, volume ~0.5 |
| Chains | `Chain_Rattle_01–03` (0.49–0.93 s) | Seal mechanism, drawbridge, boss intro; layer 03 under slab movement |
| Bell / seal | `Bell_Seal_01–02`, `Gong_Seal_01`, `Bell_Chime_01–02` | Seal bell = Bell_Seal_02 (longer ring) or Gong for the big moment; chimes for UI/shrine |
| Swing | `Swing_01–02.wav` (recorded stick/hanger whoosh, artisticdude), `Swing_Blade_01` (rubberduck blade) | Swing_01/02 are short (0.19 s) and loud — volume ~0.6 |
| Hit | `Hit_01–02`, `Hit_Rock_01` | Combat impact; Hit_Rock for stone/enemy-armour |
| Urn break | `Urn_Break_Pot_01`, `Urn_Break_Ceramic_01`, `Urn_Break_Rock_01` | Layer Pot + Ceramic for a full urn smash; Rock for slab/debris |
| Memory sting | `Memory_Sting_01–02` (JaggedStone magical note sequences), `Memory_Spell_01` | Memory pickup/accept-reject moment; try Sting_01 + Bell_Chime_01 layered |

## Verification evidence
- Each source page opened 2026-12-25 and its `License(s): CC0` field read (two pages render truncated in the reader; their CC0 field was confirmed via OpenGameArt's own generated CREDITS.TXT entries quoting title/author/URL/license — noted in LICENSES.md).
- Downloads: direct `https://opengameart.org/sites/default/files/…` files, HTTP 200, `file` type checked (Ogg Vorbis / WAV PCM / FLAC / ZIP / 7z). Two pack zips 404'd under their display names and succeeded under OGA's `_0` suffix names (`100-CC0-SFX_0.zip`, `80-CC0-RPG-SFX_0.zip`).
- Every shipped file probed with ffprobe (codec, sample rate, channels, duration) and ffmpeg volumedetect (mean/max) — all valid, no silent/clipped-dead files; durations/levels above are measured, not copied.
- Only modification: `Amb_Water_Dripping_Loop.ogg` converted FLAC → Ogg Vorbis q6 for Unity import (Unity does not reliably import FLAC); all other files are bit-identical copies, renamed only.
