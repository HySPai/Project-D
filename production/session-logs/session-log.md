## Session End: 20261104_162114
### Uncommitted Changes
Project-D.slnx
---

## Session End: 20261104_171114
### Uncommitted Changes
Assets/Scenes/URP scene complete.unity
Assets/Scripts/CoreGame/World/DayNight/DayNightCycle.cs
Project-D.slnx
---

## Session End: 20261104_171457
### Uncommitted Changes
Assets/Scenes/URP scenes volume profiles/Afternoon Volume Profile.asset
Assets/Scenes/URP scenes volume profiles/Morning Volume Profile.asset
production/qa/evidence/tod_afternoon_17h.png
production/qa/evidence/tod_morning_8h.png
---

## Session End: 20261104_172601
### Uncommitted Changes
Assets/Scenes/URP scene complete.unity
Assets/Scenes/URP scenes volume profiles/Night Volume Profile.asset
production/qa/evidence/tod_night_22h.png
---

## Session End: 20261105_173448
### Uncommitted Changes
Assets/Art/Shaders/StylizedPainterly.shader
---

## Session End: 20261106_103608
### Uncommitted Changes
Assets/Animations/Humanoid.controller
---

## Session End: 20261106_105842
### Uncommitted Changes
Assets/Animations/Combat/off/ShieldFix/straight_sword_off_guard_parry_twist.anim
Assets/Animations/Combat/off/ShieldFix/straight_sword_off_guard_parry_twist.anim.meta
---

## Session End: 20261106_111728
### Uncommitted Changes
Assets/Animations/Combat/off/ShieldFix/straight_sword_off_guard_parry_twist.anim
Assets/Animations/Combat/off/ShieldFix/straight_sword_off_guard_parry_twist.anim.meta
Assets/SO/Weapon/SO_WeaponItem.asset
Assets/SO/Weapon/SO_WeaponItem_DualBlades.asset
Assets/SO/Weapon/SO_WeaponItem_Greatsword.asset
Assets/Scripts/CoreGame/Character/Player/PlayerGuard.cs
Assets/Scripts/CoreGame/Combat/GuardResolver.cs
Assets/Scripts/CoreGame/Item/Weapon/WeaponItem.cs
Assets/Tests/EditMode/Editor/GuardResolverTests.cs
---

## Session End: 20261106_113107
### Uncommitted Changes
Assets/Animations/Combat/off/ShieldFix/straight_sword_off_guard_parry_twist.anim
Assets/Animations/Combat/off/ShieldFix/straight_sword_off_guard_parry_twist.anim.meta
Assets/SO/Weapon/SO_WeaponItem.asset
Assets/SO/Weapon/SO_WeaponItem_DualBlades.asset
Assets/SO/Weapon/SO_WeaponItem_Greatsword.asset
Assets/Scripts/CoreGame/Character/Player/PlayerGuard.cs
Assets/Scripts/CoreGame/Combat/GuardResolver.cs
Assets/Scripts/CoreGame/Item/Weapon/WeaponItem.cs
Assets/Tests/EditMode/Editor/GuardResolverTests.cs
design/gdd/weapons.md
---

## Archived Session State: 20261204_170710
# Session checkpoint — Hand-drawn visual pass (2026-12-04)

## Approved scope (user, 2026-12-04)
- Convert every non-Shader-Graph material shader to Shader Graph (StylizedPainterly, StylizedWater, StylizedWaterfall, S_EnemyDissolve; enemies on URP Lit move to hand-drawn lit).
- Hand-drawn post: thin wobbling brown ink outline + paper grain + watercolor edge darkening (Full Screen Pass).
- Moving thin cloud layer over the scene (synced with CloudShadows), fades around the player.
- Brush-stroke VFX (slash, ink hit, dust, ambient pollen/leaves).
- Game feel: squash/stretch, hit flash, dash afterimage, kill camera micro-zoom.
- Work in phases, screenshot evidence per phase into production/qa/evidence/.
- Old .shader files kept until user confirms the new look.

## Agent plan
- Wave A: art-director (visual spec + art bible), game-designer (feel quick-design). Orchestrator validates SG generator.
- Wave B: unity-shader-specialist (water/waterfall/dissolve SG), technical-artist (post/cloud/VFX SG), gameplay-programmer (feel scripts).
- Wave C: orchestrator integrates through Unity MCP. Wave D: performance-analyst, qa-tester.

## State
- DONE: tools/shadergraph/sg_gen.py (Shader Graph JSON generator), SG_Lit_HandDrawn + Include/HD_Common.hlsl, HD_Lit.hlsl — compiles clean in Unity 6000.4.1f1.
- NEXT: swap 25 painterly materials + enemy materials to SG_Lit_HandDrawn, screenshot.
- DONE (orchestrator): 25 StylizedPainterly materials swapped to SG_Lit_HandDrawn via ShaderGraphUnlitGUI.UpdateMaterial(ChangedAssignedShader); clip/reveal/cull preserved. Screenshot Assets/Screenshots/pass1_lit_swap.png: hatching too regular/dense — tune with art-director presets.
- RUNNING: art-director (design/art/hand-drawn-visual-pass.md), game-designer (design/quick-specs/game-feel-pass.md), unity-shader-specialist (SG_Env_Water, SG_Env_Waterfall, SG_FX_EnemyDissolve).
- TODO enemies: copy vendor Seed/Spider/Spider King mats to Assets/Art/Materials/HandDrawn and assign on prefabs (do not edit vendor mats).
---

## Session End: 20261204_170710
### Uncommitted Changes
Assets/Art/Environment/WaterRoom/M_WR_Flag.mat
Assets/Art/Environment/WaterRoom/M_WR_Grass.mat
Assets/Art/Environment/WaterRoom/M_WR_Shrub.mat
Assets/Art/Environment/WaterRoom/M_WR_Spike.mat
Assets/Art/Environment/WaterRoom/M_WR_Stone.mat
Assets/Art/Environment/WaterRoom/M_WR_Wood.mat
Assets/Art/Materials/Painterly/M_Paint_Cloth.mat
Assets/Art/Materials/Painterly/M_Paint_DogKnight.mat
Assets/Art/Materials/Painterly/M_Paint_Foliage.mat
Assets/Art/Materials/Painterly/M_Paint_Fur.mat
Assets/Art/Materials/Painterly/M_Paint_Ground.mat
Assets/Art/Materials/Painterly/M_Paint_Leather.mat
Assets/Art/Materials/Painterly/M_Paint_Metal.mat
Assets/Art/Materials/Painterly/M_Paint_Moss.mat
Assets/Art/Materials/Painterly/M_Paint_Shield.mat
Assets/Art/Materials/Painterly/M_Paint_Stone.mat
Assets/Art/Materials/Painterly/M_Paint_Sword.mat
Assets/Art/Materials/Painterly/M_Paint_Wood.mat
Assets/Feel/FeelDemos.meta
Assets/Feel/FeelDemosURP.meta
Assets/Materials/URP/Bush material.mat
Assets/Materials/URP/Grass material.mat
Assets/Materials/URP/Ground material.mat
Assets/Materials/URP/Platform material.mat
Assets/Materials/URP/Stairs material.mat
Assets/Prefabs/Fire/M_FireLog.mat
Assets/Prefabs/Fire/M_RestStone.mat
Project-D.slnx
---

## Session End: 20261204_170835
### Uncommitted Changes
.gitignore
Assets/Art/Environment/WaterRoom/M_WR_Flag.mat
Assets/Art/Environment/WaterRoom/M_WR_Grass.mat
Assets/Art/Environment/WaterRoom/M_WR_Shrub.mat
Assets/Art/Environment/WaterRoom/M_WR_Spike.mat
Assets/Art/Environment/WaterRoom/M_WR_Stone.mat
Assets/Art/Environment/WaterRoom/M_WR_Wood.mat
Assets/Art/Materials/Painterly/M_Paint_Cloth.mat
Assets/Art/Materials/Painterly/M_Paint_DogKnight.mat
Assets/Art/Materials/Painterly/M_Paint_Foliage.mat
Assets/Art/Materials/Painterly/M_Paint_Fur.mat
Assets/Art/Materials/Painterly/M_Paint_Ground.mat
Assets/Art/Materials/Painterly/M_Paint_Leather.mat
Assets/Art/Materials/Painterly/M_Paint_Metal.mat
Assets/Art/Materials/Painterly/M_Paint_Moss.mat
Assets/Art/Materials/Painterly/M_Paint_Shield.mat
Assets/Art/Materials/Painterly/M_Paint_Stone.mat
Assets/Art/Materials/Painterly/M_Paint_Sword.mat
Assets/Art/Materials/Painterly/M_Paint_Wood.mat
Assets/Feel/FeelDemos.meta
Assets/Feel/FeelDemosURP.meta
Assets/Materials/URP/Bush material.mat
Assets/Materials/URP/Grass material.mat
Assets/Materials/URP/Ground material.mat
Assets/Materials/URP/Platform material.mat
Assets/Materials/URP/Stairs material.mat
Assets/Prefabs/Fire/M_FireLog.mat
Assets/Prefabs/Fire/M_RestStone.mat
Project-D.slnx
---

## Archived Session State: 20261204_171238
# Session checkpoint — Hand-drawn visual pass (2026-12-04)

## Approved scope (user, 2026-12-04)
- Convert every non-Shader-Graph material shader to Shader Graph (StylizedPainterly, StylizedWater, StylizedWaterfall, S_EnemyDissolve; enemies on URP Lit move to hand-drawn lit).
- Hand-drawn post: thin wobbling brown ink outline + paper grain + watercolor edge darkening (Full Screen Pass).
- Moving thin cloud layer over the scene (synced with CloudShadows), fades around the player.
- Brush-stroke VFX (slash, ink hit, dust, ambient pollen/leaves).
- Game feel: squash/stretch, hit flash, dash afterimage, kill camera micro-zoom.
- Work in phases, screenshot evidence per phase into production/qa/evidence/.
- Old .shader files kept until user confirms the new look.

## Agent plan
- Wave A: art-director (visual spec + art bible), game-designer (feel quick-design). Orchestrator validates SG generator.
- Wave B: unity-shader-specialist (water/waterfall/dissolve SG), technical-artist (post/cloud/VFX SG), gameplay-programmer (feel scripts).
- Wave C: orchestrator integrates through Unity MCP. Wave D: performance-analyst, qa-tester.

## State
- DONE: tools/shadergraph/sg_gen.py (Shader Graph JSON generator), SG_Lit_HandDrawn + Include/HD_Common.hlsl, HD_Lit.hlsl — compiles clean in Unity 6000.4.1f1.
- NEXT: swap 25 painterly materials + enemy materials to SG_Lit_HandDrawn, screenshot.
- DONE (orchestrator): 25 StylizedPainterly materials swapped to SG_Lit_HandDrawn via ShaderGraphUnlitGUI.UpdateMaterial(ChangedAssignedShader); clip/reveal/cull preserved. Screenshot Assets/Screenshots/pass1_lit_swap.png: hatching too regular/dense — tune with art-director presets.
- RUNNING: art-director (design/art/hand-drawn-visual-pass.md), game-designer (design/quick-specs/game-feel-pass.md), unity-shader-specialist (SG_Env_Water, SG_Env_Waterfall, SG_FX_EnemyDissolve).
- TODO enemies: copy vendor Seed/Spider/Spider King mats to Assets/Art/Materials/HandDrawn and assign on prefabs (do not edit vendor mats).
- USER DECISION 2026-12-04: remove pencil hatching entirely (user disliked the hatch-line shading). Removed from HD_Lit/HD_Common/build_lit/build_dissolve; art-director told.
- DONE: unity-shader-specialist delivered SG_Env_Water, SG_Env_Waterfall, SG_FX_EnemyDissolve (+ sg_gen.custom_auto). Fixed custom_auto "_float_float" bug. All 4 graphs compile, console clean.
- DONE: M_Water/M_Water_Ocean -> SG_Env_Water (queue 2990), M_Waterfall -> SG_Env_Waterfall; Seed/Spider/Spider King EnemyDeathDissolve.dissolveShader -> SG_FX_EnemyDissolve.
- WAITING: art-director spec (water colours still old saturated blue on M_Water), game-designer spec.
- .gitignore: production/session-logs and session-state now tracked (user asked).
- DONE: enemy mats copied (vendor untouched) -> Assets/Art/Materials/HandDrawn/Enemies/M_HD_Seed|Spider|SpiderKing.mat on SG_Lit_HandDrawn, assigned in prefabs; M_Dummy swapped in place. Added _EmissionMap to SG_Lit_HandDrawn (orange eye accent kept).
- RUNNING: gameplay-programmer (feel scripts per design/quick-specs/game-feel-pass.md; "dash" = roll/lướt; + CopyMatchingPropertiesFromMaterial in EnemyDeathDissolve).
---

## Session End: 20261204_171238
### Uncommitted Changes
.gitignore
Assets/Art/Environment/WaterRoom/M_WR_Flag.mat
Assets/Art/Environment/WaterRoom/M_WR_Grass.mat
Assets/Art/Environment/WaterRoom/M_WR_Shrub.mat
Assets/Art/Environment/WaterRoom/M_WR_Spike.mat
Assets/Art/Environment/WaterRoom/M_WR_Stone.mat
Assets/Art/Environment/WaterRoom/M_WR_Wood.mat
Assets/Art/Environment/WaterRoom/M_Water.mat
Assets/Art/Environment/WaterRoom/M_Water_Ocean.mat
Assets/Art/Environment/WaterRoom/M_Waterfall.mat
Assets/Art/Materials/Painterly/M_Paint_Cloth.mat
Assets/Art/Materials/Painterly/M_Paint_DogKnight.mat
Assets/Art/Materials/Painterly/M_Paint_Foliage.mat
Assets/Art/Materials/Painterly/M_Paint_Fur.mat
Assets/Art/Materials/Painterly/M_Paint_Ground.mat
Assets/Art/Materials/Painterly/M_Paint_Leather.mat
Assets/Art/Materials/Painterly/M_Paint_Metal.mat
Assets/Art/Materials/Painterly/M_Paint_Moss.mat
Assets/Art/Materials/Painterly/M_Paint_Shield.mat
Assets/Art/Materials/Painterly/M_Paint_Stone.mat
Assets/Art/Materials/Painterly/M_Paint_Sword.mat
Assets/Art/Materials/Painterly/M_Paint_Wood.mat
Assets/Feel/FeelDemos.meta
Assets/Feel/FeelDemosURP.meta
Assets/Materials/URP/Bush material.mat
Assets/Materials/URP/Grass material.mat
Assets/Materials/URP/Ground material.mat
Assets/Materials/URP/Platform material.mat
Assets/Materials/URP/Stairs material.mat
Assets/Prefabs/CoreGame/M_Dummy.mat
Assets/Prefabs/CoreGame/Seed.prefab
Assets/Prefabs/CoreGame/Spider King.prefab
Assets/Prefabs/CoreGame/Spider.prefab
Assets/Prefabs/Fire/M_FireLog.mat
Assets/Prefabs/Fire/M_RestStone.mat
Project-D.slnx
---

## Archived Session State: 20261204_171653
# Session checkpoint — Hand-drawn visual pass (2026-12-04)

## Approved scope (user, 2026-12-04)
- Convert every non-Shader-Graph material shader to Shader Graph (StylizedPainterly, StylizedWater, StylizedWaterfall, S_EnemyDissolve; enemies on URP Lit move to hand-drawn lit).
- Hand-drawn post: thin wobbling brown ink outline + paper grain + watercolor edge darkening (Full Screen Pass).
- Moving thin cloud layer over the scene (synced with CloudShadows), fades around the player.
- Brush-stroke VFX (slash, ink hit, dust, ambient pollen/leaves).
- Game feel: squash/stretch, hit flash, dash afterimage, kill camera micro-zoom.
- Work in phases, screenshot evidence per phase into production/qa/evidence/.
- Old .shader files kept until user confirms the new look.

## Agent plan
- Wave A: art-director (visual spec + art bible), game-designer (feel quick-design). Orchestrator validates SG generator.
- Wave B: unity-shader-specialist (water/waterfall/dissolve SG), technical-artist (post/cloud/VFX SG), gameplay-programmer (feel scripts).
- Wave C: orchestrator integrates through Unity MCP. Wave D: performance-analyst, qa-tester.

## State
- DONE: tools/shadergraph/sg_gen.py (Shader Graph JSON generator), SG_Lit_HandDrawn + Include/HD_Common.hlsl, HD_Lit.hlsl — compiles clean in Unity 6000.4.1f1.
- NEXT: swap 25 painterly materials + enemy materials to SG_Lit_HandDrawn, screenshot.
- DONE (orchestrator): 25 StylizedPainterly materials swapped to SG_Lit_HandDrawn via ShaderGraphUnlitGUI.UpdateMaterial(ChangedAssignedShader); clip/reveal/cull preserved. Screenshot Assets/Screenshots/pass1_lit_swap.png: hatching too regular/dense — tune with art-director presets.
- RUNNING: art-director (design/art/hand-drawn-visual-pass.md), game-designer (design/quick-specs/game-feel-pass.md), unity-shader-specialist (SG_Env_Water, SG_Env_Waterfall, SG_FX_EnemyDissolve).
- TODO enemies: copy vendor Seed/Spider/Spider King mats to Assets/Art/Materials/HandDrawn and assign on prefabs (do not edit vendor mats).
- USER DECISION 2026-12-04: remove pencil hatching entirely (user disliked the hatch-line shading). Removed from HD_Lit/HD_Common/build_lit/build_dissolve; art-director told.
- DONE: unity-shader-specialist delivered SG_Env_Water, SG_Env_Waterfall, SG_FX_EnemyDissolve (+ sg_gen.custom_auto). Fixed custom_auto "_float_float" bug. All 4 graphs compile, console clean.
- DONE: M_Water/M_Water_Ocean -> SG_Env_Water (queue 2990), M_Waterfall -> SG_Env_Waterfall; Seed/Spider/Spider King EnemyDeathDissolve.dissolveShader -> SG_FX_EnemyDissolve.
- WAITING: art-director spec (water colours still old saturated blue on M_Water), game-designer spec.
- .gitignore: production/session-logs and session-state now tracked (user asked).
- DONE (art-director): design/art/hand-drawn-visual-pass.md written (ink, paper, presets §C without _Hatch*, water §D, clouds §E, VFX §F, grading §G, acceptance §H). art-bible.md: decision note 2026-12-04 at top + pointers in §6, §9.1, §9.4.
- DONE: enemy mats copied (vendor untouched) -> Assets/Art/Materials/HandDrawn/Enemies/M_HD_Seed|Spider|SpiderKing.mat on SG_Lit_HandDrawn, assigned in prefabs; M_Dummy swapped in place. Added _EmissionMap to SG_Lit_HandDrawn (orange eye accent kept).
- RUNNING: gameplay-programmer (feel scripts per design/quick-specs/game-feel-pass.md; "dash" = roll/lướt; + CopyMatchingPropertiesFromMaterial in EnemyDeathDissolve).
- DONE: art-director spec design/art/hand-drawn-visual-pass.md (+ art-bible decision note). Applied §C presets to 29 mats, §D water/waterfall/foam colours, §G grading on Global Volume Profile daynight. Evidence production/qa/evidence/hand-drawn-pass/00-before.png, 01-sg-lit-water-presets-grading.png.
- RUNNING: 3x technical-artist (SG_Post_PaperInk / SG_Env_CloudLayer+CloudLayer.cs / SG_FX_Brush + design/art/vfx-recipes.md), gameplay-programmer (feel, resumed).
- TODO: check TimeOfDay/Night volumes still only hold small deltas (spec §G note).
---

## Session End: 20261204_171653
### Uncommitted Changes
.gitignore
Assets/Art/Environment/WaterRoom/M_WR_Flag.mat
Assets/Art/Environment/WaterRoom/M_WR_Grass.mat
Assets/Art/Environment/WaterRoom/M_WR_Shrub.mat
Assets/Art/Environment/WaterRoom/M_WR_Spike.mat
Assets/Art/Environment/WaterRoom/M_WR_Stone.mat
Assets/Art/Environment/WaterRoom/M_WR_Wood.mat
Assets/Art/Environment/WaterRoom/M_Water.mat
Assets/Art/Environment/WaterRoom/M_WaterDroplet.mat
Assets/Art/Environment/WaterRoom/M_WaterFoam.mat
Assets/Art/Environment/WaterRoom/M_Water_Ocean.mat
Assets/Art/Environment/WaterRoom/M_Waterfall.mat
Assets/Art/Materials/Painterly/M_Paint_Cloth.mat
Assets/Art/Materials/Painterly/M_Paint_DogKnight.mat
Assets/Art/Materials/Painterly/M_Paint_Foliage.mat
Assets/Art/Materials/Painterly/M_Paint_Fur.mat
Assets/Art/Materials/Painterly/M_Paint_Ground.mat
Assets/Art/Materials/Painterly/M_Paint_Leather.mat
Assets/Art/Materials/Painterly/M_Paint_Metal.mat
Assets/Art/Materials/Painterly/M_Paint_Moss.mat
Assets/Art/Materials/Painterly/M_Paint_Shield.mat
Assets/Art/Materials/Painterly/M_Paint_Stone.mat
Assets/Art/Materials/Painterly/M_Paint_Sword.mat
Assets/Art/Materials/Painterly/M_Paint_Wood.mat
Assets/Feel/FeelDemos.meta
Assets/Feel/FeelDemosURP.meta
Assets/Materials/URP/Bush material.mat
Assets/Materials/URP/Grass material.mat
Assets/Materials/URP/Ground material.mat
Assets/Materials/URP/Platform material.mat
Assets/Materials/URP/Stairs material.mat
Assets/Prefabs/CoreGame/M_Dummy.mat
Assets/Prefabs/CoreGame/Seed.prefab
Assets/Prefabs/CoreGame/Spider King.prefab
Assets/Prefabs/CoreGame/Spider.prefab
Assets/Prefabs/Fire/M_FireLog.mat
Assets/Prefabs/Fire/M_RestStone.mat
Assets/Scenes/URP scenes volume profiles/Global Volume Profile daynight.asset
Assets/Scripts/CoreGame/Character/CharacterGroundProbe.cs
Assets/Scripts/CoreGame/Character/CharacterStateBase.cs
Assets/Scripts/CoreGame/Character/Player/PlayerAnimation.cs
Assets/Scripts/CoreGame/Character/Player/PlayerCombat.cs
Assets/Scripts/CoreGame/Character/Player/PlayerController.cs
Assets/Scripts/CoreGame/Character/Player/PlayerMovement.cs
Assets/Scripts/CoreGame/Character/Player/PlayerState.cs
Project-D.slnx
design/art/art-bible.md
---

## Archived Session State: 20261204_173300
# Session checkpoint — Hand-drawn visual pass (2026-12-04)

## Approved scope (user, 2026-12-04)
- Every non-Shader-Graph material shader converted to Shader Graph.
- Hand-drawn post: ink outline, paper grain and watercolour edge.
- Brush-stroke VFX.
- Game feel: squash/stretch, hit flash, roll afterimage, kill micro-zoom.
- Phased work with screenshots in production/qa/evidence/hand-drawn-pass/.
- Old .shader files stay until the user confirms the look.
- USER CORRECTIONS:
  - (a) No pencil hatching.
  - (b) "Mây" means the drifting cloud SHADOWS on the ground, not a sky layer. The user wants them sharper, changing shape, and based on online techniques.

## Done
- SG_Lit_HandDrawn, SG_Env_Water, SG_Env_Waterfall, SG_FX_EnemyDissolve, SG_Post_PaperInk, SG_FX_Brush all compile clean.
- Materials: 29 on SG_Lit_HandDrawn with §C presets; water and waterfall swapped; enemies use HandDrawn copies. Grading is on Global Volume Profile daynight.
- Post: renderer "UniversalRenderPipelineAsset_Renderer complete" has 2 FullScreenPass features.
  - HD_InkOutline (M_Post_Ink) at BeforeRenderingTransparents, Depth.
  - HD_PaperGrain (M_Post_Paper) at BeforeRenderingPostProcessing.
  - Fix: the graph now reads _BlitTexture through HD_SceneColor; the URP Sample Buffer node was removed because it declared after the custom-function include.
  - Depth crease made blotches, so _CreaseAngle is 90 on M_Post_Ink, which means silhouette ink only.
- Game feel:
  - SO assets are in Assets/SO/Feel.
  - Player.prefab: PlayerSquashStretch (target DogKnightChibi_Armature, no re-parent), PlayerRollAfterimage (PF_AfterimageGhost, M_FX_Afterimage) and PlayerDustTrigger, all wired into PlayerController.
  - Seed, Spider and Spider King: CharacterHitFlash wired to state, renderers and EnemyDeathDissolve.hitFlash. MMF_Flicker "Flash" is disabled. _HitFlash was verified at 1 in play mode.
  - IsometricCamera: KillZoomExtension (SO_CameraFeel_Default).
- EditMode tests: 115/115 pass.
- Sky CloudLayer GameObject removed from the scene. These assets remain, pending the user's OK to delete:
  - CloudLayer.cs
  - SO_CloudLayerConfig.cs and Assets/SO/World/SO_CloudLayerConfig.asset
  - SG_Env_CloudLayer
  - M_Env_CloudLayer
  - HD_Cloud.hlsl
  - build_cloud.py
- Evidence: 02-cloud-ink-paper.png (old sky-layer test), 03-ink-paper-feel-wired.png (post broken), 04-ink-paper-live.png (post working, crease blotches).

## Running
- technical-artist: painterly ground cloud shadows. This is world-space, projected along the sun, domain-warp morphing, crisp threshold edge, tinted toward _ShadowColor. It goes into HD_Lit/HD_Water through globals with signatures unchanged, plus CloudShadows.cs (useSunCookie=false, new globals).

## Next
- Integrate cloud shadows (compile, set CloudShadows values, screenshot).
- Build VFX particle prefabs from design/art/vfx-recipes.md (SG_FX_Brush) and register them in SO_Vfx.
- Add OnFootstep animation events on the run clips; dust prefabs then need Hierarchy scaling.
- Check that the TimeOfDay and Night volumes still hold only small deltas.
- Wave D: performance-analyst for the post cost, qa-tester checklist.
- Open questions for the user: delete the sky-layer assets? old .shader files? feel-spec questions (flash intensity setting location, Player flicker, roll duration, reduced camera motion).
---

## Session End: 20261204_173300
### Uncommitted Changes
.gitignore
Assets/Art/Environment/WaterRoom/M_WR_Flag.mat
Assets/Art/Environment/WaterRoom/M_WR_Grass.mat
Assets/Art/Environment/WaterRoom/M_WR_Shrub.mat
Assets/Art/Environment/WaterRoom/M_WR_Spike.mat
Assets/Art/Environment/WaterRoom/M_WR_Stone.mat
Assets/Art/Environment/WaterRoom/M_WR_Wood.mat
Assets/Art/Environment/WaterRoom/M_Water.mat
Assets/Art/Environment/WaterRoom/M_WaterDroplet.mat
Assets/Art/Environment/WaterRoom/M_WaterFoam.mat
Assets/Art/Environment/WaterRoom/M_Water_Ocean.mat
Assets/Art/Environment/WaterRoom/M_Waterfall.mat
Assets/Art/Materials/Painterly/M_Paint_Cloth.mat
Assets/Art/Materials/Painterly/M_Paint_DogKnight.mat
Assets/Art/Materials/Painterly/M_Paint_Foliage.mat
Assets/Art/Materials/Painterly/M_Paint_Fur.mat
Assets/Art/Materials/Painterly/M_Paint_Ground.mat
Assets/Art/Materials/Painterly/M_Paint_Leather.mat
Assets/Art/Materials/Painterly/M_Paint_Metal.mat
Assets/Art/Materials/Painterly/M_Paint_Moss.mat
Assets/Art/Materials/Painterly/M_Paint_Shield.mat
Assets/Art/Materials/Painterly/M_Paint_Stone.mat
Assets/Art/Materials/Painterly/M_Paint_Sword.mat
Assets/Art/Materials/Painterly/M_Paint_Wood.mat
Assets/Feel/FeelDemos.meta
Assets/Feel/FeelDemosURP.meta
Assets/Materials/URP/Bush material.mat
Assets/Materials/URP/Grass material.mat
Assets/Materials/URP/Ground material.mat
Assets/Materials/URP/Platform material.mat
Assets/Materials/URP/Stairs material.mat
Assets/Prefabs/CoreGame/M_Dummy.mat
Assets/Prefabs/CoreGame/Player.prefab
Assets/Prefabs/CoreGame/Seed.prefab
Assets/Prefabs/CoreGame/Spider King.prefab
Assets/Prefabs/CoreGame/Spider.prefab
Assets/Prefabs/Fire/M_FireLog.mat
Assets/Prefabs/Fire/M_RestStone.mat
Assets/Renderer/UniversalRenderPipelineAsset_Renderer complete.asset
Assets/Scenes/URP scene complete.unity
Assets/Scenes/URP scenes volume profiles/Global Volume Profile daynight.asset
Assets/Scripts/CoreGame/Character/CharacterGroundProbe.cs
Assets/Scripts/CoreGame/Character/CharacterStateBase.cs
Assets/Scripts/CoreGame/Character/Player/PlayerAnimation.cs
Assets/Scripts/CoreGame/Character/Player/PlayerCombat.cs
Assets/Scripts/CoreGame/Character/Player/PlayerController.cs
Assets/Scripts/CoreGame/Character/Player/PlayerMovement.cs
Assets/Scripts/CoreGame/Character/Player/PlayerState.cs
Assets/Scripts/CoreGame/Combat/Feel/CameraFeelProfile.cs
Assets/Scripts/CoreGame/Combat/Feel/EnemyDeathDissolve.cs
Assets/Scripts/FeedbackController/EffectController.cs
Assets/Scripts/VFX/VFXName.cs
Project-D.slnx
design/art/art-bible.md
---

## Archived Session State: 20261204_173904
# Session checkpoint — Hand-drawn visual pass (2026-12-04)

## Approved scope (user, 2026-12-04)
- Every non-Shader-Graph material shader converted to Shader Graph.
- Hand-drawn post: ink outline, paper grain and watercolour edge.
- Brush-stroke VFX.
- Game feel: squash/stretch, hit flash, roll afterimage, kill micro-zoom.
- Phased work with screenshots in production/qa/evidence/hand-drawn-pass/.
- Old .shader files stay until the user confirms the look.
- USER CORRECTIONS:
  - (a) No pencil hatching.
  - (b) "Mây" means the drifting cloud SHADOWS on the ground, not a sky layer. The user wants them sharper, changing shape, and based on online techniques.

## Done
- SG_Lit_HandDrawn, SG_Env_Water, SG_Env_Waterfall, SG_FX_EnemyDissolve, SG_Post_PaperInk, SG_FX_Brush all compile clean.
- Materials: 29 on SG_Lit_HandDrawn with §C presets; water and waterfall swapped; enemies use HandDrawn copies. Grading is on Global Volume Profile daynight.
- Post: renderer "UniversalRenderPipelineAsset_Renderer complete" has 2 FullScreenPass features.
  - HD_InkOutline (M_Post_Ink) at BeforeRenderingTransparents, Depth.
  - HD_PaperGrain (M_Post_Paper) at BeforeRenderingPostProcessing.
  - Fix: the graph now reads _BlitTexture through HD_SceneColor; the URP Sample Buffer node was removed because it declared after the custom-function include.
  - Depth crease made blotches, so _CreaseAngle is 90 on M_Post_Ink, which means silhouette ink only.
- Game feel:
  - SO assets are in Assets/SO/Feel.
  - Player.prefab: PlayerSquashStretch (target DogKnightChibi_Armature, no re-parent), PlayerRollAfterimage (PF_AfterimageGhost, M_FX_Afterimage) and PlayerDustTrigger, all wired into PlayerController.
  - Seed, Spider and Spider King: CharacterHitFlash wired to state, renderers and EnemyDeathDissolve.hitFlash. MMF_Flicker "Flash" is disabled. _HitFlash was verified at 1 in play mode.
  - IsometricCamera: KillZoomExtension (SO_CameraFeel_Default).
- EditMode tests: 115/115 pass.
- Sky CloudLayer GameObject removed from the scene. These assets remain, pending the user's OK to delete:
  - CloudLayer.cs
  - SO_CloudLayerConfig.cs and Assets/SO/World/SO_CloudLayerConfig.asset
  - SG_Env_CloudLayer
  - M_Env_CloudLayer
  - HD_Cloud.hlsl
  - build_cloud.py
- Evidence: 02-cloud-ink-paper.png (old sky-layer test), 03-ink-paper-feel-wired.png (post broken), 04-ink-paper-live.png (post working, crease blotches).

## Paused 2026-12-04 (user is moving to another machine)
- USER DIRECTION (latest): the cloud noise must be a SHADER GRAPH built from built-in noise nodes, not HLSL noise.
- Design:
  - SG_Env_CloudNoise uses the Custom Render Texture target.
  - Nodes: Gradient/Simple Noise fbm, a time-animated domain warp, and Tiling And Offset anchored to a world window.
  - Output: R = smooth density, G = fine breakup.
  - Material properties: _CloudWindow (xy origin, z size), _CloudTravel, _CloudEvolve, _CloudDirection, _CloudScale, _CloudWarpStrength, _CloudDetailScale.
- Partially written by technical-artist (stopped, UNVERIFIED, never opened in Unity):
  - tools/shadergraph/sg_gen.py (new node and CRT emitters)
  - tools/shadergraph/build_cloud_noise.py
  - Assets/Art/Shaders/ShaderGraph/SG_Env_CloudNoise.shadergraph
- NOT done yet:
  - HD_Lit.hlsl / HD_Water.hlsl: declare TEXTURE2D(_CloudShadowTex), SAMPLER and _CloudShadowWindow, project positionWS along the sun to _CloudWorldY, sample once, then `smoothstep(cov-band, cov+band, density)` with `band = max(_CloudEdgeSharpness, fwidth(density))`, flat interior tinted toward _ShadowColor by _CloudShadowStrength. Keep function signatures unchanged.
  - CloudShadows.cs: serialized CustomRenderTexture, material, focus Transform and tuning fields; useSunCookie default false (sunLight.cookie = null). Each frame: snap the window to texels, set material properties, call crt.Update(), push the globals.
  - Through MCP: create the CRT asset (RG16 or R8G8, 512², update on demand) and material, wire CloudShadows, play-mode tune for crisp, visibly morphing shapes, screenshot into production/qa/evidence/hand-drawn-pass/.
- Research notes (sent to the agent):
  - Quilez domain warp fbm(p + warp*q(t)).
  - Narrow-band threshold for crisp edges.
  - Project along the sun direction rather than sliding a cookie.
- tools/shadergraph/__pycache__/ should be gitignored.

## Next
- Integrate cloud shadows (compile, set CloudShadows values, screenshot).
- Build VFX particle prefabs from design/art/vfx-recipes.md (SG_FX_Brush) and register them in SO_Vfx.
- Add OnFootstep animation events on the run clips; dust prefabs then need Hierarchy scaling.
- Check that the TimeOfDay and Night volumes still hold only small deltas.
- Wave D: performance-analyst for the post cost, qa-tester checklist.
- Open questions for the user: delete the sky-layer assets? old .shader files? feel-spec questions (flash intensity setting location, Player flicker, roll duration, reduced camera motion).
---

