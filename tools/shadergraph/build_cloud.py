import sys, os, uuid
sys.path.insert(0, os.path.dirname(__file__))
from sg_gen import Graph, write_meta

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Art", "Shaders", "ShaderGraph").replace("\\", "/")
HLSL = ROOT + "/Include/HD_Cloud.hlsl"
if not os.path.exists(HLSL + ".meta"):
    write_meta(HLSL, uuid.uuid4().hex)

g = Graph("ProjectD/HandDrawn", surface="transparent", alpha_mode=0, allow_override=False, cast_shadows=False,
          receive_shadows=False, keep_lighting=False, render_face=2, zwrite=2, ztest=8)

g.category("Color")
g.color("_LightColor", "Light Color", (241 / 255, 238 / 255, 230 / 255, 1))
g.color("_DarkColor", "Underside Color", (200 / 255, 205 / 255, 210 / 255, 1))
g.color("_NightColor", "Night Color", (127 / 255, 141 / 255, 163 / 255, 1))

g.category("Coverage")
g.float("_MassRange", "Mass Range (shadow noise)", 0.3, (0.01, 1))
g.float("_CoverageThreshold", "Coverage Threshold", 0.45, (0, 1))
g.float("_EdgeBand", "Soft Edge Band", 0.12, (0.01, 0.5))
g.float("_DetailScale", "Detail Size (m)", 8, (1, 40))
g.float("_DetailStrength", "Detail Strength", 0.5, (0, 1))
g.float("_DetailDrift", "Detail Drift Multiplier", 1.15, (0, 3))

g.category("Brush")
g.float("_BrushFrequency", "Brush Cycles per Metre", 0.5, (0.05, 4))
g.float("_BrushStretch", "Brush Stretch Along Drift", 3, (1, 8))
g.float("_BrushAmplitude", "Brush Amplitude (x threshold)", 0.3, (0, 1))
g.float("_ClearJitter", "Clear Zone Edge Jitter (m)", 0.5, (0, 2))

g.category("Underside")
g.float("_DarkOffset", "Underside Offset from Sun (m)", 0.6, (0, 10))
g.float("_DarkThreshold", "Underside Threshold", 0.6, (0, 1))
g.float("_DarkBand", "Underside Soft Band", 0.08, (0.005, 0.5))

g.vertex_blocks_default()
g.frag_blocks_default(clip=False)

pos_ws = g.position(4, -1200, 200)
cloud = g.custom_auto("HD_CloudLayer_float", HLSL, {"PositionWS": pos_ws}, x=-600, y=200)
g.connect(cloud["Color"][0], cloud["Color"][1], g.b_color, 0)
g.connect(cloud["Alpha"][0], cloud["Alpha"][1], g.b_alpha, 0)

g.save(ROOT + "/SG_Env_CloudLayer.shadergraph")
print("ok")
