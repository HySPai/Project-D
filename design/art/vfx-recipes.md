# VFX Recipes: brush-stroke particles (SG_FX_Brush)

> **Status**: Draft, numbers not checked in the editor yet
> **Owned By**: technical-artist (implementation), art-director (look)
> **Date**: 2026-12-04
> **Source of truth**: `design/art/hand-drawn-visual-pass.md` section F; art bible section 4 (colour) and section 8 (budgets).
> **Shader**: `ProjectD/FX/SG_FX_Brush` (`Assets/Art/Shaders/ShaderGraph/SG_FX_Brush.shadergraph`,
> body `Include/HD_Brush.hlsl`, rebuilt by `tools/shadergraph/build_brush.py`).

## Deviation from spec F (call-out)

Spec F describes a texture atlas `T_Vfx_Brush_A` with tone levels baked into a greyscale channel. These recipes draw the
same shapes **procedurally** (0 texture reads, 1 depth read). The tone levels map like this:

| Spec F level | Here |
|---|---|
| 1.0 light tone | `_ColorA` (core) x particle colour |
| 0.7 dark tone | `_ColorA * _ShadeTone` on the shape's shade region x particle colour |
| 0.25 ink rim | `_ColorB` x particle colour, a pixel-constant band `_RimWidthPx` wide |

`_ShadeTone` is a linear multiplier. If the spec's 0.7 meant an sRGB grey, the matching value is 0.45. Art-director decides.
The atlas is still needed for blood decals and anything not in this file.

## Shader contract

**Render state**: Unlit, transparent, alpha blend, two-sided, ZWrite off, ZTest LEqual, no shadows, no material
override. Queue 3000. GPU-instanced mesh particles are **not** supported (Shader Graph has no procedural instancing setup),
so leave the renderer's *Enable GPU Instancing* off.

**Custom Vertex Streams (every system using this shader, this order)**:

| # | Stream (`ParticleSystemVertexStream`) | Lands in | Shader use |
|---|---|---|---|
| 1 | `Position` | POSITION | |
| 2 | `Normal` (Mesh mode only, harmless elsewhere) | NORMAL | |
| 3 | `Color` | COLOR | tint x tone, alpha |
| 4 | `UV` | TEXCOORD0.xy | shape coordinates |
| 5 | `Custom1XY` | TEXCOORD0.zw | x = erosion 0..1, y = slash draw-on hide 0..1 |
| 6 | `StableRandomX` | TEXCOORD1.x | per-particle seed (noise offset, star arm count 5-7) |

A missing stream reads 0: shape fully drawn, no erosion, seed 0. **Custom Data module**: Custom1 = Vector, 2 components,
X and Y as given per effect (Y = constant 0 unless stated). Erosion is the only way particles vanish (spec F: no smooth alpha
fades); `_Dissolve` on the material adds to Custom1.x.

**Properties** (defaults in brackets): `_Shape` 0 slash / 1 star / 2 dust / 3 leaf [2]; `_ColorA` HDR [white];
`_ColorB` [#404040]; `_ShadeTone` [0.7]; `_RimWidthPx` [2]; `_EdgeNoise` [0.12]; `_EdgeNoiseScale` [6];
`_Dissolve` [0]; `_ErodeRim` (ink band on eroded edges) [0.04]; `_DryBrush` [0.75]; `_StreakCount` [5];
`_SlashSweep` deg [150]; `_SlashRadius` [0.8]; `_SlashThickness` [0.32]; `_StarInner` [0.3]; `_StarJitter` [0.35];
`_StarBias` [0.3]; `_DustRagged` [0.12]; `_LeafAlongU` [0]; `_SoftFade` metres, 0 = off [0.15].
Radius and thickness are in quad units: the quad spans -1..1, so metres = value x StartSize / 2.

**HDR colours through the API**: `Material.SetColor` takes gamma values. For "hex at intensity +i":
`c = (hexColor.linear * Mathf.Pow(2f, i)).gamma`. Only `vfx_hit_ink_star` uses HDR.

**API units**: `startRotation*`, `rotationOverLifetime` and `startRotation3D` values are **radians** in script
(the inspector shows degrees). Degrees below are inspector values.

**Sort**: material `renderQueue` 3000 for ambient, 3001 for dust, 3010 for combat (slash, star). Renderer
Sorting Fudge 0. Spec render order wants combat VFX after the cloud layer: if the cloud pass is injected after
transparents, these particles draw under it. That needs a check once the cloud pass exists.

**Delta time**: main module `Scaled` (the default) everywhere, so particles freeze during hitstop like `SpawnFx`'s
`DOVirtual.DelayedCall` timer (also scaled).

## Materials (in `Assets/Art/Materials/HandDrawn/VFX/`)

| Material | `_Shape` | `_ColorA` | `_ColorB` | `_ShadeTone` | `_RimWidthPx` | Other | Queue |
|---|---|---|---|---|---|---|---|
| `M_FX_Brush_Slash` | 0 | #FFFFFF | #404040 | 1.0 | 2 | `_EdgeNoise` 0.08, `_EdgeNoiseScale` 8, `_DryBrush` 0.75, `_StreakCount` 5, `_SlashSweep` 150, `_SlashRadius` 0.8, `_SlashThickness` 0.32, `_SoftFade` 0.1 | 3010 |
| `M_FX_Brush_SlashHeavy` | 0 | #FFFFFF | #404040 | 1.0 | 2 | as Slash but `_SlashThickness` 0.39, `_StreakCount` 6 | 3010 |
| `M_FX_Brush_StarEnemy` | 1 | #FF5A1F, HDR +1.25 (linear about 2.38, 0.24, 0.033) | #401608 (0.25 x #FF5A1F) | 1.0 | 2 | `_EdgeNoise` 0.06, `_EdgeNoiseScale` 5, `_StarInner` 0.3, `_StarJitter` 0.35, `_StarBias` 0.3, `_SoftFade` 0 | 3010 |
| `M_FX_Brush_StarPlayer` | 1 | #EDE6D6 (not HDR, no orange) | #45342A | 1.0 | 2 | same as StarEnemy | 3010 |
| `M_FX_Brush_InkFlick` | 3 | #45342A | #45342A | 1.0 | 0 | `_LeafAlongU` 0 (set 1 if streaks render sideways, see Stretched note), `_EdgeNoise` 0.05, `_SoftFade` 0 | 3010 |
| `M_FX_Brush_Dust` | 2 | #FFFFFF | #404040 | 0.7 | 0 | `_EdgeNoise` 0.1, `_EdgeNoiseScale` 7, `_DustRagged` 0.12, `_ErodeRim` 0.04, `_SoftFade` 0.2 | 3001 |
| `M_FX_Brush_Pollen` | 2 | #FFFFFF | #404040 | 1.0 | 0 | `_EdgeNoise` 0, `_DustRagged` 0, `_ErodeRim` 0, `_SoftFade` 0 | 3000 |
| `M_FX_Brush_Leaf` | 3 | #FFFFFF | #404040 | 0.65 | 0 | `_EdgeNoise` 0.04, `_ErodeRim` 0.03, `_SoftFade` 0.1 | 3000 |
| `M_FX_Brush_BloodDot` | 2 | #8C1C22 (never HDR, max channel 0.55) | #8C1C22 | 1.0 | 0 | `_EdgeNoise` 0.05, `_DustRagged` 0.05 | 3010 |

Particle colour (vertex colour) carries the per-effect hue where the table says #FFFFFF. Dust colour comes from the floor
(spec F table: moss #8A8F6E, earth #A08A6E, concrete #A3ABAE). Prefabs default to moss; setting `main.startColor` per area or
floor from config is a gameplay-programmer hook, not in these prefabs. Leaf `_ShadeTone` 0.65 turns #86A65E into
roughly #5F8F4E; the green comes out a little stronger than the hex, so art-director should check it.

## vfx_slash_brush_light (task alias: vfx_brush_slash)

One flat quad lying on the swing plane, oriented by the spawner. Particle count: 1.

- **Spawn**: `SpawnFx(vfx_slash_brush_light, swordPivot (about 0.5 m above the feet), Quaternion.LookRotation(attackDir), 0.2f)`.
  The quad's +U (head) is the spawner's +X and the arc bulges toward +Z. That gives a left-to-right swing. For a
  right-to-left swing pass `rot * Quaternion.Euler(0, 0, 180)`: the two-sided quad is seen from below, which mirrors the arc
  without a second prefab.
- **Main**: duration 0.2, loop off, play on awake on, start lifetime 0.12, start speed 0, start size 1.6 (radius 0.64 m,
  max thickness 0.26 m, about 30 px), 3D start rotation on: X 90, Y 0, Z 0. Gravity 0, simulation space Local, scaling
  mode Hierarchy, max particles 1, start colour #EDE6D6 alpha 0.85.
- **Emission**: rate 0; burst t=0 count 1.
- **Shape**: off.
- **Size over lifetime**: (0, 0.92) to (0.3, 1.0), then flat.
- **Custom Data Custom1**: X (erosion, tail to head; the spec's threshold 0.2 to 0.9 plus a clean finish) (0, 0.15), (0.35, 0.25),
  (1, 1.0). Y (draw-on hide) (0, 0.5), (0.2, 0), flat 0 after.
- **Renderer**: Render Mode **Mesh**, mesh = built-in Quad, Render Alignment **Local**, material `M_FX_Brush_Slash`,
  GPU instancing off, cast shadows off, receive shadows off, light probes off.
- **Streams**: Position, Normal, Color, UV, Custom1XY, StableRandomX.

## vfx_slash_brush_heavy

As light, with these changes: lifetime 0.18, start size 1.8 (thickness 0.35 m), material `M_FX_Brush_SlashHeavy`,
pass lifetime 0.26 to `SpawnFx`. Add **child `speed_lines`** (2-3 dry-brush speed streaks, total system at most 4 particles,
spec cap 12):
- Main: lifetime 0.15, start speed 0, start size 0.05, simulation Local, max particles 3, start colour #EDE6D6 alpha 0.7.
- Emission: burst t=0 count 2-3.
- Shape: Box, scale (1.2, 0.05, 0.3), position (0, 0, 0.5).
- Velocity over lifetime: Local, X 5 constant (sweeps along the swing).
- Custom1: X (0, 0), (0.4, 0.1), (1, 1). Y 0.
- Renderer: **Stretched Billboard**, Speed Scale 0.06, Length Scale 2, material `M_FX_Brush_InkFlick` with a copy
  `M_FX_Brush_SpeedLine` (`_ColorA` #FFFFFF, `_ShadeTone` 0.7). Streams as above minus Normal.

## vfx_hit_ink_star (task alias: vfx_ink_hit)

Only on cold enemies (art bible section 4: orange only on cold backgrounds). Total at most 6 particles (spec cap 10).

- **Spawn**: `SpawnFx(vfx_hit_ink_star, hitPoint, Quaternion.LookRotation(attackDir), 0.2f)`. Heavy or crit: same prefab
  with transform scale 1.5 (0.9 m) or a `_heavy` variant with start size 0.9.
- **Main (star)**: duration 0.2, loop off, lifetime 0.14, speed 0, start size 0.6, start rotation -25 to 25 (random
  between two constants), gravity 0, simulation World, max particles 1, start colour #FFFFFF.
- **Emission**: burst t=0 count 1.
- **Shape**: off.
- **Size over lifetime**: (0, 1.0), (0.3, 1.0), (1, 0.6) (holds the first frame, then shrinks).
- **Custom1**: X (0, 0), (0.3, 0), (1, 1.0). Y 0. Hitstop holds the first frame because delta time is Scaled. If hitstop
  is not done through `Time.timeScale`, the hold shrinks to 0.3 x 0.14 s and the game-feel owner has to know.
- **Renderer**: **Billboard**, material `M_FX_Brush_StarEnemy`, sort queue 3010.
- **Child `ink_flicks`** (3-5 brown streaks, 2 px, 0.08 s): main lifetime 0.08, speed 5-7, size 0.035, simulation World,
  max particles 5, colour #FFFFFF; burst t=0 count 3-5; Shape Circle radius 0.05, arc 360, Arc Mode Burst Spread;
  Limit Velocity drag 0.5; Custom1 X (0, 0), (0.5, 0.1), (1, 1); Renderer **Stretched Billboard**, Speed Scale 0.05,
  Length Scale 1, material `M_FX_Brush_InkFlick`.
- **Streams**: Position, Color, UV, Custom1XY, StableRandomX (both systems).

**vfx_hit_ink_star_player**: same layout, lifetime 0.15, size 0.5, no hold (Size (0,1) to (1,0.7); Custom1 X (0,0),
(0.2,0.05), (1,1)), material `M_FX_Brush_StarPlayer`. The child is blood dots instead of ink flicks: 3-5 particles,
lifetime 0.25-0.4, speed 2-3, size 0.05-0.1, gravity modifier 1, Billboard, material `M_FX_Brush_BloodDot`, Custom1 X
(0,0), (0.6,0), (1,1). Total at most 6.

## vfx_dust_footstep (not in spec F; small step puff)

At most 2 particles per step. Spawn at the foot, rotation `LookRotation(-moveDir)`, lifetime to pass 0.3.
- Main: duration 0.3, loop off, lifetime 0.22-0.28, speed 0.2-0.4, size 0.12-0.18, rotation 0-360, gravity 0,
  simulation World, max particles 2, start colour #8A8F6E (floor dust colour).
- Emission: burst t=0 count 1-2. Shape: Cone angle 30, radius 0.05, rotation (0, 0, 0) (emits along +Z, behind the step).
- Limit Velocity: speed 0, dampen 0.4. Size over lifetime: (0, 0.8), (0.3, 1.0), (1, 1.2).
- Custom1: X (0, 0), (0.4, 0.05), (1, 1). Y 0.
- Renderer: Billboard, material `M_FX_Brush_Dust`. Streams: Position, Color, UV, Custom1XY, StableRandomX.

## vfx_dust_roll

4-6 round puffs, 0.35 s, 0.25-0.4 m, swell 1.0 to 1.4 then erode. At most 8.
- Spawn at the feet, `LookRotation(-rollDir)`, lifetime to pass 0.45.
- Main: duration 0.4, loop off, lifetime 0.3-0.35, speed 0.6-1.2, size 0.25-0.4, rotation 0-360, gravity 0,
  simulation World, max particles 8, start colour #8A8F6E.
- Emission: burst t=0 count 4-6 (min 4, max 6).
- Shape: Cone, angle 25, radius 0.15, position (0, 0.05, 0).
- Limit Velocity: speed 0, dampen 0.5 (puffs stop quickly).
- Size over lifetime: (0, 1.0), (0.5, 1.3), (1, 1.4).
- Custom1: X (0, 0), (0.45, 0.05), (1, 1). Y 0.
- Renderer: Billboard, material `M_FX_Brush_Dust`. Streams: Position, Color, UV, Custom1XY, StableRandomX.

## vfx_dust_land

Ring of 6-8 puffs spreading at 1.5 m/s, squashed against the floor. At most 8.
- Spawn at the feet, `Quaternion.identity`, lifetime to pass 0.5.
- Main: duration 0.45, loop off, lifetime 0.35-0.4, speed 1.5, **3D start size on**: X 0.3-0.45, Y 0.6 x X (about 0.18-0.27), Z 1;
  rotation 0, gravity 0, simulation World, max particles 8, start colour #8A8F6E.
- Emission: burst t=0 count 6-8.
- Shape: Circle, radius 0.2, arc 360, Arc Mode **Burst Spread**, rotation (90, 0, 0) (ring on the ground plane).
- Limit Velocity: speed 0, dampen 0.35.
- Size over lifetime (separate axes off): (0, 0.9), (0.4, 1.15), (1, 1.25).
- Custom1: X (0, 0), (0.4, 0.05), (1, 1). Y 0.
- Renderer: Billboard (no rotation, so the X/Y squash stays flat), material `M_FX_Brush_Dust`.
  Streams as dust_roll.

**Water variants** (spec F "in water"): copy the dust prefabs and set start colour #E3EAE2, with `_ColorB`/shade from
#6FA39A. That needs a material copy `M_FX_Brush_Splash` (`_ColorA` #FFFFFF, `_ShadeTone` set so #E3EAE2 x tone is about #6FA39A
in the dark half, about 0.45 in linear). Art-director to confirm.

## vfx_ambient_pollen

15-25 on screen, at most 40; 4-6 px (0.035-0.05 m); drifts sideways or down with the cloud direction at 0.25 m/s
with a ±0.1 m wobble; **never rises**; no bloom. Looping emitter placed per forest zone (not through `SpawnFx`).
- Main: duration 10, loop on, prewarm on, lifetime 6-10, start speed 0, size 0.035-0.05, rotation 0, gravity 0,
  simulation World, max particles 40, start colour random between #CFCB8E alpha 0.5 and #CFCB8E alpha 0.7.
- Emission: rate over time 2.5 (about 20 alive). Combat halving (spec: x0.5) is a runtime hook on `emission.rateOverTimeMultiplier`.
- Shape: Box, scale (18, 2.5, 18), position (0, 1.5, 0) (covers the ortho-4.5 iso view footprint).
- Velocity over lifetime: World, X 0.18, Y -0.05, Z 0.18 (0.25 m/s along the cloud wind; swap signs to match
  the cloud direction).
- Noise: separate axes on, strength X 0.1, Y 0, Z 0.1, frequency 0.4, scroll speed 0.2, damping on, octaves 1,
  quality Low.
- Custom1 (1 s in and out by erosion, which reads as a shrink at this size): X (0, 1), (0.12, 0), (0.88, 0), (1, 1). Y 0.
- Renderer: Billboard, material `M_FX_Brush_Pollen`, queue 3000. Streams: Position, Color, UV, Custom1XY, StableRandomX.

## vfx_ambient_leaf (leaves variant)

3-6 on screen, at most 12; 0.15 m; falls 0.35 m/s, sways and spins; only under canopies.
- Main: duration 10, loop on, prewarm on, lifetime 9-11, start speed 0, size 0.13-0.17, rotation 0-360, gravity 0,
  simulation World, max particles 12, start colour #86A65E.
- Emission: rate 0.5.
- Shape: Box, scale (6, 0.5, 6), position (0, 3.5, 0) (one box per canopy; resize per tree group).
- Velocity over lifetime: World, Y -0.35.
- Noise: separate axes, strength X 0.3, Y 0, Z 0.3, frequency 0.5, scroll 0.3, octaves 1, quality Low.
- Rotation over lifetime: random between -90 and 90 deg/s.
- Custom1: X (0, 1), (0.1, 0), (0.92, 0), (1, 1). Y 0.
- Renderer: Billboard, material `M_FX_Brush_Leaf`, queue 3000, `_SoftFade` 0.1 hides the ground contact.
  Streams: Position, Color, UV, Custom1XY, StableRandomX.

## Budget check (art bible section 8)

| Effect | Max particles | Cap |
|---|---|---|
| slash light / heavy | 1 / 4 | spec 6 / 12; slash 50 |
| hit star enemy / player | 6 / 6 | spec 10 / 8 |
| dust footstep / roll / land | 2 / 8 / 8 | spec 8 |
| pollen + leaves | 40 + 12 = 52 | spec ambient 60 (live count about 25) |

Overdraw: slash quad is the largest (1.8 m, short-lived, mostly transparent corners). Pollen and leaves are tiny. Shader
cost is ALU plus 1 depth read, under the particle limit of 2 texture reads.

## Unverified (check in the editor)

- **Stretched Billboard UV axis**: which quad axis Unity stretches along velocity is not covered by
  `docs/engine-reference/unity/`. If ink flicks or speed lines render sideways, set `_LeafAlongU` 1 on that material.
- **Mesh mode + `Render Alignment Local` + 3D start rotation X 90** is expected to lay the Quad flat with +V toward the
  spawner's +Z. Confirm with a screenshot and flip the sign of X if the arc faces backward.
- `ParticleSystemRenderer.SetActiveVertexStreams` and the stream enum names above are from Unity 2022.3 knowledge.
  Reflect them against 6000.4 before scripting.
