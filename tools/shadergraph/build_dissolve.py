import sys, os, uuid
sys.path.insert(0, os.path.dirname(__file__))
from sg_gen import Graph, write_meta, guid_of

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Art", "Shaders", "ShaderGraph").replace("\\", "/")
HLSL = ROOT + "/Include/HD_Dissolve.hlsl"
LITH = ROOT + "/Include/HD_Lit.hlsl"
write_meta(HLSL, uuid.uuid4().hex)

g = Graph("ProjectD/HandDrawn", surface="opaque", allow_override=False, alpha_clip=True, cast_shadows=True,
          receive_shadows=True, render_face=2, zwrite=0, ztest=4)

g.category("Surface")
g.texture("_BaseMap", "Base Map", main=True)
g.color("_BaseColor", "Base Color", (1, 1, 1, 1), main=True)
g.texture("_EmissionMap", "Emission Map", default_type=1)
g.color("_EmissionColor", "Emission Color", (0, 0, 0, 0), hdr=True)
g.float("_Saturation", "Saturation", 1.08, (0, 2))

g.category("Dissolve")
g.float("_DissolveAmount", "Dissolve Amount", 0, (0, 1))
g.float("_EdgeWidth", "Edge Width", 0.08, (0, 0.3))
g.color("_EdgeColor", "Edge Color", (3.0, 0.5, 0.12, 1), hdr=True)
g.float("_NoiseScale", "Noise Scale", 4)

g.category("Painted Light")
g.color("_ShadowColor", "Shadow Tint", (0.70, 0.64, 0.84, 1))
g.color("_MidColor", "Mid Tint", (1, 1, 1, 1))
g.color("_HighlightColor", "Highlight Tint", (1.10, 1.05, 0.92, 1), hdr=True)
g.float("_ShadowThreshold", "Shadow Threshold", 0.42, (0, 1))
g.float("_HighlightThreshold", "Highlight Threshold", 0.82, (0, 1))
g.float("_Softness", "Band Softness", 0.2, (0.01, 0.5))
g.float("_HighlightStrength", "Highlight Strength", 0.55, (0, 1))
g.float("_LightInfluence", "Light Color Influence", 0.6, (0, 1))
g.float("_AmbientStrength", "Ambient Strength", 0.45, (0, 1.5))
g.float("_ShadowReceive", "Cast Shadow Strength", 0.85, (0, 1))
g.float("_AdditionalLightStrength", "Additional Light Strength", 0.8, (0, 2))

g.category("Brush")
g.float("_PaintScale", "Brush Scale", 14, (0.5, 60))
g.float("_PaintStrength", "Brush Strength", 0.12, (0, 0.5))
g.float("_PaintColorVariation", "Brush Color Variation", 0.06, (0, 0.4))
g.float("_PaintWorld", "Brush Space (0 UV, 1 World)", 1, (0, 1))

g.category("Rim")
g.color("_RimColor", "Rim Color", (1, 0.88, 0.62, 1))
g.float("_RimPower", "Rim Power", 2.6, (0.5, 8))
g.float("_RimStrength", "Rim Strength", 0.35, (0, 1.5))
g.float("_RimSoftness", "Rim Softness", 0.3, (0.01, 0.6))
g.float("_RimLightMask", "Rim Lit-Side Mask", 0.6, (0, 1))

g.category("Specular")
g.color("_SpecColor", "Specular Color", (1, 0.97, 0.88, 1))
g.float("_SpecSize", "Specular Size", 0.12, (0.01, 1))
g.float("_SpecSoftness", "Specular Softness", 0.18, (0.01, 0.5))
g.float("_SpecStrength", "Specular Strength", 0, (0, 1))

g.vertex_blocks_default()
g.frag_blocks_default(clip=True)

pos_ws = g.position(4, -2600, 200)
pos_os = g.position(0, -2600, 1500)
nrm_ws = g.normal(2, -2600, 350)
uv0 = g.uv(0, -2600, 500)
view_ws = g.view_dir(2, -1900, 900)
spos = g.screen_pos(-1900, 1050)

albedo = g.custom_auto("HD_Albedo_float", LITH, {"UV": uv0, "PositionWS": pos_ws, "NormalWS": nrm_ws}, x=-1900, y=200)
lighting = g.custom_auto("HD_Lighting_float", LITH, {
    "Albedo": albedo["Albedo"], "Paint": albedo["Paint"], "PositionWS": pos_ws, "NormalWS": nrm_ws,
    "ViewWS": view_ws, "ScreenPos": spos}, x=-1000, y=200)
dissolve = g.custom_auto("HD_Dissolve_float", HLSL, {"PositionOS": pos_os}, x=-1000, y=1400)
emission = g.custom_auto("HD_Emission_float", HLSL, {"UV": uv0}, x=-1000, y=1900)
compose = g.custom_auto("HD_Compose_float", LITH, {
    "Lit": lighting["Color"], "Emission": emission["Out"], "Glow": dissolve["Glow"], "HitFlash": 0.0}, x=-400, y=200)

g.connect(compose["Out"][0], compose["Out"][1], g.b_color, 0)
g.connect(dissolve["Alpha"][0], dissolve["Alpha"][1], g.b_alpha, 0)
g.save(ROOT + "/SG_FX_EnemyDissolve.shadergraph")
print("ok")
