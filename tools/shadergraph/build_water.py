import sys, os, uuid
sys.path.insert(0, os.path.dirname(__file__))
from sg_gen import Graph, write_meta

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Art", "Shaders", "ShaderGraph").replace("\\", "/")
HLSL = ROOT + "/Include/HD_Water.hlsl"
write_meta(HLSL, uuid.uuid4().hex)

g = Graph("ProjectD/HandDrawn", surface="transparent", alpha_mode=0, allow_override=False, cast_shadows=False,
          receive_shadows=True, render_face=2, zwrite=2, ztest=4)

g.category("Color")
g.color("_DeepColor", "Deep Color", (0.17, 0.29, 0.35, 1))
g.color("_ShallowColor", "Shallow Color", (0.37, 0.61, 0.54, 1))
g.color("_InnerColor", "Inside Contour Color", (0.31, 0.54, 0.53, 1))
g.color("_ShadowTint", "Cast Shadow Tint", (0.30, 0.34, 0.45, 1))
g.float("_ShallowRange", "Shallow Range (m)", 1.8, (0.05, 6))
g.float("_InnerStrength", "Inside Contour Strength", 0.55, (0, 1))

g.category("Opacity")
g.float("_ShallowAlpha", "Shallow Alpha", 0.72, (0, 1))
g.float("_DeepAlpha", "Deep Alpha", 0.97, (0, 1))

g.category("Swell")
g.color("_SwellColor", "Swell Color", (0.25, 0.43, 0.45, 1))
g.float("_SwellScale", "Swell Scale", 0.28, (0.02, 2))
g.float("_SwellSpeed", "Swell Speed", 0.07, (0, 1))
g.float("_SwellStrength", "Swell Strength", 0.45, (0, 1))

g.category("Contour Lines")
g.color("_LineColor", "Line Color", (1.19, 1.11, 0.96, 1), hdr=True)
g.float("_LineOffset", "Line Offset (m)", 0.26, (0.02, 1.5))
g.float("_LineWidth", "Line Width (m)", 0.05, (0.005, 0.2))
g.float("_Line2Offset", "Second Line Offset (m)", 0.62, (0.05, 3))
g.float("_Line2Strength", "Second Line Strength", 0.32, (0, 1))
g.float("_LinePulseSpeed", "Line Pulse Speed", 0.9, (0, 6))
g.float("_LinePulseAmount", "Line Pulse Amount (m)", 0.05, (0, 0.3))

g.category("Wobble")
g.float("_WobbleScale", "Wobble Scale", 1.1, (0.05, 6))
g.float("_WobbleSpeed", "Wobble Speed", 0.22, (0, 2))
g.float("_WobbleAmount", "Wobble Amount (m)", 0.09, (0, 0.4))

g.category("Contact")
g.color("_ContactColor", "Contact Color", (1.30, 1.20, 1.02, 1), hdr=True)
g.float("_ContactGap", "Contact Ring Gap (m)", 0.05, (0, 0.4))
g.float("_ContactWidth", "Contact Ring Width (m)", 0.045, (0.005, 0.2))
g.float("_ContactBreathSpeed", "Ring Breath Speed", 1.6, (0, 6))
g.float("_ContactBreathAmount", "Ring Breath Amount (m)", 0.025, (0, 0.1))
g.float("_HeightMatch", "Same Surface Height Tolerance (m)", 0.5, (0.05, 2))

g.category("Entry Ring")
g.float("_EntryWidthScale", "Entry Line Width Scale", 1.0, (0.2, 2))
g.float("_EntryErodeStart", "Entry Erode Threshold At Birth", 0.2, (0, 1))
g.float("_EntryInnerErodeBoost", "Inner Ring Extra Erosion", 0.15, (0, 0.5))

g.category("Shore Strokes")
g.float("_ShoreStrokeScale", "Stroke Noise Scale (1/m)", 1.6, (0.2, 8))
g.float("_ShoreLumpScale", "Lump Noise Scale (1/m)", 6, (1, 24))
g.float("_ShoreStrokeDrift", "Stroke Drift Speed", 0.08, (0, 0.5))
g.float("_ShoreInnerErode", "Inner Line Erode Threshold", 0.18, (0, 1))
g.float("_ShoreOuterErode", "Outer Line Erode Threshold", 0.42, (0, 1))
g.float("_ShoreLumpAmount", "Shore Lump Amount", 0.2, (0, 1))
g.float("_ShoreStrokeSoftness", "Shore Stroke Softness (tip length)", 0.2, (0.01, 0.5))

g.category("Moving Crescent")
g.float("_CrescentShift", "Crescent Shift Behind (m)", 0.07, (0, 0.3))
g.float("_CrescentBackWidth", "Crescent Back Width Scale", 2.2, (1, 4))
g.float("_CrescentFrontFade", "Crescent Front Fade", 0.85, (0, 1))
g.float("_FrontArcGap", "Front Arc Gap (m)", 0.08, (0, 0.4))
g.float("_FrontArcSpan", "Front Arc Span (0 wide, 1 none)", 0.55, (0, 1))
g.float("_FrontArcStrength", "Front Arc Strength", 0.85, (0, 1))

g.category("Moving Trail")
g.float("_TrailWidthScale", "Trail Line Width Scale", 1.2, (0.2, 2))
g.float("_TrailFadePower", "Fade Out Power", 1.5, (1, 4))
g.float("_TrailStrokeFrequency", "Stroke Frequency (around ring)", 2.2, (0.5, 8))
g.float("_TrailLumpFrequency", "Lump Frequency", 7, (1, 16))
g.float("_TrailLumpAmount", "Lump Amount", 0.35, (0, 1))
g.float("_TrailErodeStart", "Erode Threshold At Birth", 0.38, (0, 1))
g.float("_TrailErodeEnd", "Erode Threshold At Death", 0.75, (0, 1))
g.float("_TrailStrokeSoftness", "Stroke Softness (tip length)", 0.14, (0.01, 0.5))
g.float("_TrailSideErode", "Eroded Side Strength", 0.25, (0, 1))
g.float("_TrailRadiusWobble", "Radius Wobble (m)", 0.015, (0, 0.1))

g.category("Light")
g.float("_NightDim", "Night Brightness", 0.28, (0, 1))
g.float("_DayLightLevel", "Full Bright Light Level", 0.8, (0.1, 2))

g.category("Baked Distance")
g.texture("_WaterSdfTex", "Distance Field (set by WaterVolume)", default_type=0, tiling=False)
g.vector("_WaterSdfRect", "Distance Rect (min x, min z, size x, size z)", (0, 0, 1, 1))
g.float("_WaterSdfMax", "Distance Range (m)", 8)

g.vertex_blocks_default()
g.frag_blocks_default(clip=True)

pos_ws = g.position(4, -1600, 200)
water = g.custom_auto("HD_Water_float", HLSL, {"PositionWS": pos_ws}, x=-800, y=200)
g.connect(water["Color"][0], water["Color"][1], g.b_color, 0)
g.connect(water["Alpha"][0], water["Alpha"][1], g.b_alpha, 0)

g.save(ROOT + "/SG_Env_Water.shadergraph")
print("ok")
