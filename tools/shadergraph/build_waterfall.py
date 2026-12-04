import sys, os, uuid
sys.path.insert(0, os.path.dirname(__file__))
from sg_gen import Graph, write_meta

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Art", "Shaders", "ShaderGraph").replace("\\", "/")
HLSL = ROOT + "/Include/HD_Waterfall.hlsl"
write_meta(HLSL, uuid.uuid4().hex)

g = Graph("ProjectD/HandDrawn", surface="opaque", allow_override=False, cast_shadows=False, receive_shadows=True,
          render_face=0, zwrite=0, ztest=4)

g.category("Color")
g.color("_TopColor", "Top Color", (0.30, 0.55, 0.52, 1))
g.color("_BottomColor", "Bottom Color", (0.17, 0.29, 0.35, 1))
g.color("_FoamColor", "Foam Color", (1.19, 1.11, 0.96, 1), hdr=True)

g.category("Streaks")
g.float("_StreakScaleX", "Streak Width Scale", 7, (0.5, 30))
g.float("_StreakScaleY", "Streak Length Scale", 0.35, (0.02, 4))
g.float("_FlowSpeed", "Flow Speed", 2.6, (0, 10))
g.float("_StreakThreshold", "Streak Threshold", 0.8, (0, 1))
g.float("_StreakSoftness", "Streak Softness", 0.02, (0.001, 0.2))
g.float("_StreakStrength", "Streak Strength", 0.75, (0, 1))

g.category("Foam")
g.float("_LipHeight", "Lip Foam Height (uv)", 0.1, (0, 0.5))
g.float("_BaseHeight", "Base Foam Height (uv)", 0.1, (0, 0.5))
g.float("_FoamNoiseScale", "Foam Noise Scale", 5, (0.5, 20))
g.float("_NightDim", "Night Brightness", 0.28, (0, 1))
g.float("_DayLightLevel", "Full Bright Light Level", 0.8, (0.1, 2))

g.vertex_blocks_default()
g.frag_blocks_default(clip=False)

pos_ws = g.position(4, -1200, 200)
uv0 = g.uv(0, -1200, 400)
fall = g.custom_auto("HD_Waterfall_float", HLSL, {"PositionWS": pos_ws, "UV": uv0}, x=-600, y=200)
g.connect(fall["Color"][0], fall["Color"][1], g.b_color, 0)

g.save(ROOT + "/SG_Env_Waterfall.shadergraph")
print("ok")
