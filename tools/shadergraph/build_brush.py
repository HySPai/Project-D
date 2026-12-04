import sys, os, uuid
sys.path.insert(0, os.path.dirname(__file__))
from sg_gen import Graph, write_meta

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Art", "Shaders", "ShaderGraph").replace("\\", "/")
HLSL = ROOT + "/Include/HD_Brush.hlsl"
write_meta(HLSL, uuid.uuid4().hex)

g = Graph("ProjectD/FX", surface="transparent", alpha_mode=0, allow_override=False, cast_shadows=False,
          receive_shadows=False, keep_lighting=False, render_face=0, zwrite=2, ztest=4, alpha_clip=False)

g.category("Shape")
g.float("_Shape", "Shape (0 Slash, 1 Star, 2 Dust, 3 Leaf)", 2, (0, 3))
g.float("_EdgeNoise", "Brush Edge Noise", 0.12, (0, 0.5))
g.float("_EdgeNoiseScale", "Brush Edge Noise Scale", 6, (0.5, 30))

g.category("Tone")
g.color("_ColorA", "Core Color", (1, 1, 1, 1), hdr=True, main=True)
g.color("_ColorB", "Rim (Ink) Color", (0.25, 0.25, 0.25, 1))
g.float("_ShadeTone", "Shade Tone", 0.7, (0, 1))
g.float("_RimWidthPx", "Ink Rim Width (px)", 2, (0, 6))

g.category("Erosion")
g.float("_Dissolve", "Dissolve (added to Custom1.x)", 0, (0, 1))
g.float("_ErodeRim", "Eroded Edge Ink Band", 0.04, (0, 0.2))

g.category("Slash")
g.float("_DryBrush", "Dry Brush Tail Split", 0.75, (0, 1))
g.float("_StreakCount", "Dry Brush Fibre Count", 5, (1, 12))
g.float("_SlashSweep", "Sweep (deg)", 150, (30, 300))
g.float("_SlashRadius", "Radius (uv)", 0.8, (0.2, 0.98))
g.float("_SlashThickness", "Max Thickness (uv)", 0.32, (0.02, 0.8))

g.category("Star")
g.float("_StarInner", "Inner Radius", 0.3, (0.05, 0.8))
g.float("_StarJitter", "Arm Length Jitter", 0.35, (0, 0.7))
g.float("_StarBias", "Arm Bias toward +U", 0.3, (0, 1))

g.category("Dust")
g.float("_DustRagged", "Ragged Rim", 0.12, (0, 0.4))

g.category("Leaf")
g.float("_LeafAlongU", "Leaf Along U (stretched billboards)", 0, (0, 1))

g.category("Soft Particle")
g.float("_SoftFade", "Depth Fade Distance (m, 0 off)", 0.15, (0, 2))

g.vertex_blocks_default()
g.frag_blocks_default(clip=False)

uv0 = g.uv(0, -1300, 0)
uv1 = g.uv(1, -1300, 150)
vcol = g.vertex_color(-1300, 300)
pos_ws = g.position(4, -1300, 450)
spos = g.screen_pos(-1300, 600, mode=0)

brush = g.custom_auto("HD_Brush_float", HLSL, {"UV0": uv0, "UV1": uv1, "VertexColor": vcol, "PositionWS": pos_ws,
                                                "ScreenPos": spos}, x=-600, y=0)
g.connect(brush["Color"][0], brush["Color"][1], g.b_color, 0)
g.connect(brush["Alpha"][0], brush["Alpha"][1], g.b_alpha, 0)

g.save(ROOT + "/SG_FX_Brush.shadergraph")
print("ok")
