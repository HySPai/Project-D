import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from sg_gen import Graph, write_meta

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Art", "Shaders", "ShaderGraph").replace("\\", "/")
HLSL = ROOT + "/Include/HD_PaperInk.hlsl"
write_meta(HLSL, "8c3e5a17d2b94f6e9a41c07b5d2e8f93")


def srgb(hex_str):
    return tuple(int(hex_str[i:i + 2], 16) / 255.0 for i in (0, 2, 4)) + (1.0,)


g = Graph("ProjectD/HandDrawn", target="fullscreen", allow_override=False, cast_shadows=False)

g.category("Ink")
g.color("_InkColor", "Ink Color", srgb("45342A"))
g.float("_InkOpacity", "Ink Opacity (0 disables ink)", 0.85, (0, 1))
g.float("_SceneInkMix", "Scene Color Mix", 0.35, (0, 1))
g.float("_SceneInkDarken", "Scene Color Darken", 0.30, (0, 1))
g.float("_InkWidth", "Silhouette Width (px @1080p)", 1.5, (0.5, 4))
g.float("_CreaseWidth", "Crease Width (px @1080p)", 1.0, (0.5, 4))

g.category("Ink Sensitivity")
g.float("_DepthThreshold", "Depth Threshold (m)", 0.12, (0.01, 1))
g.float("_SlopeBias", "Slope Bias", 2.0, (0, 6))
g.float("_CreaseAngle", "Crease Angle (deg)", 40.0, (5, 90))
g.float("_CreaseSource", "Crease Source (0 Depth, 1 Normals Tex)", 0.0, (0, 1))

g.category("Ink Boil")
g.float("_BoilAmplitude", "Boil Offset (px @1080p)", 0.6, (0, 2))
g.float("_BoilWidth", "Boil Width Variation", 0.25, (0, 0.5))
g.float("_BoilFps", "Boil FPS", 8.0, (1, 24))
g.float("_BoilFrequency", "Boil Frequency (cycles/m)", 3.0, (0.5, 10))
g.float("_GapAmount", "Dry Gap Amount", 0.10, (0, 0.5))

g.category("Paper")
g.float("_PaperStrength", "Paper Strength (0 disables paper)", 1.0, (0, 1))
g.color("_PaperTint", "Paper Tint", srgb("F3ECDD"))
g.float("_PaperTintWeight", "Paper Tint Weight", 0.35, (0, 1))
g.float("_GrainLight", "Grain Lights", 0.05, (0, 0.2))
g.float("_GrainDark", "Grain Mids and Darks", 0.07, (0, 0.2))
g.float("_GrainSettle", "Grain Settle (0.3-0.7)", 1.3, (1, 2))

g.category("Watercolour Edge")
g.float("_EdgeDarken", "Edge Darkening", 0.10, (0, 0.5))
g.float("_EdgeWidth", "Edge Width (px @1080p)", 3.0, (1, 8))
g.float("_EdgeThreshold", "Edge Gradient Threshold", 0.08, (0.01, 0.5))

g.frag_blocks_default(clip=False)

spos = g.screen_pos(-2400, 0)
blit = g.custom_auto("HD_SceneColor", HLSL, sources={"UV": spos}, x=-2000, y=200)["Out"]
ink = g.custom_auto("HD_Ink", HLSL, sources={"UV": spos, "SceneColor": blit}, x=-1200, y=0)
paper = g.custom_auto("HD_Paper", HLSL, sources={"UV": spos, "SceneColor": blit, "Base": ink["Color"]}, x=-400, y=0)
g.connect(paper["Color"][0], paper["Color"][1], g.b_color, 0)

g.save(ROOT + "/SG_Post_PaperInk.shadergraph")
print("ok")
