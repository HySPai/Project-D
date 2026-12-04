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
