# Session checkpoint — Painterly pass (2026-12-05)

## DIRECTION CHANGE (user, 2026-12-05)
"Vẽ tay" means the muted painterly-3D look of the Death's Door style family (user reference frames), NOT ink/paper.
Style principles only, no copying of that game's assets/levels. Spec rewritten by art-director:
design/art/hand-drawn-visual-pass.md ("Painterly Pass") + implementation notes at its end.

## Painterly pass DONE (uncommitted)
- Removed: HD_InkOutline + HD_PaperGrain renderer features; SG_Post_PaperInk, M_Post_Ink, M_Post_Paper, HD_PaperInk.hlsl,
  build_post_paperink.py; sky cloud layer (CloudLayer.cs, SO_CloudLayerConfig .cs/.asset, SG_Env_CloudLayer, M_Env_CloudLayer,
  HD_Cloud.hlsl, build_cloud.py); old StylizedPainterly/Water/Waterfall .shader; tools/shadergraph/__pycache__ untracked.
  (Flickering brown flecks = ink crease false positives -> gone with the ink pass.)
- HD_Lit: HD_Stain (world triplanar watercolour stains, _Stain* props via build_lit.py), sun tint on lit side only (R1),
  SSAO folded to albedo*_ShadowColor (R2). SG_Lit_HandDrawn regenerated.
- 29 SG_Lit materials re-preset (spec §3); GridBox prototype texture removed from Ground/Platform/Stairs materials.
- Water/waterfall recoloured. DayNightCycle: Trilight ambient + orbitAxisY 102; TimeOfDayGrade: Linear fog 14-44 m.
- SSAO feature enabled. Global volume: Neutral, contrast 14, sat -12, exp +0.15, split tone, vignette 0.32, bloom 0.3, DOF Gaussian 14-19 m.
  Morning/Afternoon/Night profiles rebuilt with absolute values.
- CloudShadows softened (strength 0.5, edge 0.05, cell 10 m, drift 0.35).
- Verified: compile clean, console 0 errors, EditMode 115/115; evidence production/qa/evidence/painterly-pass/01-03 (morning/afternoon/night).

## De-grain 2026-12-05
- Removed stain mottle, all _Paint* noise (0), cloud breakup 0; SSAO feature OFF (grain source). DOF override was never persisted (profile.Add without AddObjectToAsset) -> fixed, tilt-shift now live. Evidence painterly-pass/04-no-grain.png.
- Gotcha: VolumeProfile.Add<T>() in editor code must be followed by AssetDatabase.AddObjectToAsset for non-persistent components.

## Warm-life palette 2026-12-05 (user approved my proposal)
- Direction = Death's Door form/light + art bible warm-life colour rule (lore: tone always warm, rebirth, human ruins).
- Materials: concrete #B4BAB8 (lightened per user; shadow #6A868A, ambient 0.45), steps #A2A9A8, moss/grass #7C9450, foliage #6B8A48 (shadow #5E8476), dirt #7E6B50, rust metal #8A5F45, wood #8E6A44, cloth #A8875E. Hero sat 1.05 warm shadow #9A8076, rim #FFD9A0 0.4. Insects sat 0.8, shadow #4E5F72, cool rim #A8C0D0.
- USER: remove dark blotches -> ALL stains OFF (_StainCoverage 0 everywhere; HD_Stain kept, unused).
- Global saturation -6 (time-of-day profiles +6), split highlights #EBD6A8.
- CloudShadows -> canopy dapples: cell 5/2 m, coverage 0.55, strength 0.45, edge 0.06, drift 0.15, evolve 0.05, warp 1.2.
- Evidence painterly-pass/05-warm-life-morning.png, 06-warm-life-night.png, 07-concrete-lightened.png (concrete tops +12..16 L* over lit grass). art-director updating art-bible.md + spec (background).

## Follow-ups
- Per-region CloudShadows presets (forest canopy vs open ruins clouds) as SO data.
- design/art/vfx-recipes.md + SG_FX_Brush: redo VFX as clean white/soft.
- Measure cloud coverage %, acceptance checks §8 of the spec (L*, saturation, GPU budget <= 1.25 ms).
- Bottom-of-frame tilt-shift blur (screen-space pass) is phase 2.
- Knight scarf colour undecided.

## (History) Approved scope (user, 2026-12-04)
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

## Cloud shadows DONE (2026-12-05, uncommitted)
- Bug fixed: sg_gen.simple_noise wrote type SimpleNoiseNode; the real class is UnityEditor.ShaderGraph.NoiseNode (missing node -> undeclared variable -> CRT rendered 0).
- SG_Env_CloudNoise (CRT target) regenerated by tools/shadergraph/build_cloud_noise.py: R density (Quilez domain-warp fbm from Gradient/Simple Noise nodes), G breakup, B secondary small/fast layer, A breathing field.
- New Include/HD_CloudShadow.hlsl: projects positionWS along the sun to the cloud plane, 1 sample of _CloudShadowTex, narrow-band threshold band = max(_CloudShadowParams.y, fwidth). Secondary layer uses threshold + _CloudShadowParams2.w so only its peaks add puffs.
- HD_Lit: cloud folded into shadowTerm (ramp pulls to _ShadowColor; rim/spec follow). HD_Water: cloud multiplies `shadow`. Signatures unchanged.
- CloudShadows.cs: CRT, material, focus (Player), window 64 m snapped to texels, cloudPlaneHeight 8, evolveSpeed 0.08, cell 14 m, warp 0.9, coverage 0.6, edgeBand 0.004, strength 1 (x sun intensity), breakup 0.08, secondary 0.85 @ +0.2, breath 0.2. useSunCookie false -> Sun cookie null. Legacy _CloudNoise globals kept for Demo shaders.
- Assets: Assets/Art/Environment/Clouds/CRT_CloudShadow.asset (512 RGBA8, OnDemand), M_Env_CloudNoise.mat. Scene saved.
- Verified: compile clean, console 0 errors, EditMode 115/115. Evidence 05a (first pass, too soft), 05b t0, 05c +15 s (shape clearly changed, ~40% coverage).
- Editor-unfocused note: CRT does not update in edit mode; play mode only ticks frames on MCP calls (use EditorApplication.Step).

## Found 2026-12-05: flickering brown flecks (user report)
- Cause: HD_Ink crease detection on M_Post_Ink. _CreaseAngle 90 does NOT mean "silhouette only": depth-reconstructed tangents on flat ground still trip it, and the 8 fps boil re-seed makes the flecks jump. Verified: InkOpacity 0 or CreaseAngle 180 -> flecks gone.
- Resolved 2026-12-05: ink pass removed entirely in the painterly pass.

## Next
- Build VFX particle prefabs from design/art/vfx-recipes.md (SG_FX_Brush) and register them in SO_Vfx.
- Add OnFootstep animation events on the run clips; dust prefabs then need Hierarchy scaling.
- Check that the TimeOfDay and Night volumes still hold only small deltas.
- Wave D: performance-analyst for the post cost, qa-tester checklist.
- Open questions for the user: delete the sky-layer assets? old .shader files? feel-spec questions (flash intensity setting location, Player flicker, roll duration, reduced camera motion).

## Guard / roll pass (2026-12-05, uncommitted)
- Roll afterimage (brown ghost trail) removed: PlayerRollAfterimage component off Player.prefab, field + calls out of PlayerController. Scripts/SO kept, unused.
- Guard move: GuardData.moveSpeedMultiplier 0.5 -> 0.2 (1.0 m/s) in code default + 3 weapon SOs.
- Guard_{Off,Th,Dw}_Loco blend trees rebuilt: idle + 8 walk_guard at radius 0.2 (timeScale = 1.0 m/s / clip speed * humanScale 0.599) + 8 run_guard at radius = real speed / moveSpeed 5. Tied to moveSpeed 5 + humanScale; rebuild if those change.
- Parry = double press of guard (GuardData.parryDoubleTapWindow 0.3, parryDuration = parry clip length). Parry plays even if released, speed 0 while parrying. Single hold = guard only.
- Verified: compile clean, EditMode 115/115, play: guard speed 1.0, Vertical 0.2, parry fires on 2nd press, ends to Guard_Empty. Evidence production/qa/evidence/guard-locomotion/01-03.
- Smooth locomotion pass: SO_PlayerStats.moveAcceleration 20 / moveDeceleration 30 (m/s^2) via PlayerState.StepMoveSpeed (MoveSpeedRampTests x4). Speed glides along last direction on stick release; actions with root motion / CanMove=false zero the speed; roll carries walk speed (MoveSpeed * rollExitSpeedRatio).
- Guard while moving skips the standing Up/Down clips: Begin -> Guard_X_Loco (0.2 s), End -> Guard_Empty (0.25 s); Up/Down already settled when the player starts moving are cut the same way.
- Verified in play: release guard mid-walk = Loco->Empty fade, speed 1->5 ramp; guard mid-run = Empty->Loco; stop 5->0 in ~0.17 s. EditMode 119/119. Evidence guard-locomotion/04.
