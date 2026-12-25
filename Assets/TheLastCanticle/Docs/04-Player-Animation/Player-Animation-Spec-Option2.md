# Player Animation Spec — Option 2 (Farouk chosen 2026-12-25)

## Canon design
Small round hooded pilgrim, tattered burgundy robe, pale linen wrap face with glowing crack seam, tiny lantern, Scourge whip. Cute-melancholic silhouette, readable at gameplay size, original to The Last Canticle (not a Hollow Knight copy: round body, burgundy robe, linen wrap + glowing crack, lantern).

Reference: `Cracked-Pilgrim-Option2-Chosen.webp` (smooth hand-painted sheet).

## Hard art rule
Smooth hand-painted graphics at Ori / Hollow Knight / Silksong quality bar. **NO pixel art, no visible pixels, no point-filter crunch.** Bilinear filtering, high-resolution source frames, soft painted edges. Pixelated player sheets are superseded and removed from the package.

## Animation set (full)
| Animation | Frames | Notes |
|---|---|---|
| Idle | 6–8 loop | breathing, lantern sway, crack glow pulse |
| Run | 8 loop | robe flutter, lantern swing opposite phase |
| Jump rise | 3 | stretch, robe trailing down |
| Fall | 3 loop | robe billowing up |
| Land | 3 | squash recover ~0.12s |
| Attack (Scourge) | 5 | windup, arc swing, recover; facing locked at swing start |
| Hurt | 3 | flinch, crack flare |
| Death | 8 | collapse, lantern dims |
| Heal / Litany | 6 loop | kneel/chant slow-walk variant, gradual |
| Beatific Step | 4 | glyph slab spawn under feet mid-air |
| Interact / talk | 4 | lantern raised |
| Memory accept/reject | 6 | crack brightens / dims |

Total ~60–70 key frames for First Breach; in-betweens added in cleanup.

## Production pipeline
1. Generate/clean frames at ≥512px character height, transparent PNG, consistent baseline/pivot (feet center), grid sheet per animation.
2. Krita cleanup: silhouette consistency, crack/lantern position, alpha edges, no pixel stair-stepping.
3. Unity import: Sprite (2D and UI), PPU 128, Bilinear, Compression None/High Quality, slice by grid, pivot bottom-center.
4. Animator states match table; gameplay timing unchanged (attack window, heal channel, Step).
5. Acceptance: no visible pixels at 100% zoom, silhouette readable against dark rooms, lantern/crack glow visible, no foot jitter.

## Status
Chosen direction + spec recorded 2026-12-25. Production sheets to be generated/cleaned per animation before FB build art wiring; reference sheet is direction, not final sliced asset.
