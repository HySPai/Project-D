import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from sg_gen import Graph, guid_of

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Art", "Shaders", "ShaderGraph").replace("\\", "/")
LIT = guid_of(ROOT + "/Include/HD_Lit.hlsl")

g = Graph("ProjectD/HandDrawn", allow_override=True)

g.category("Surface")
g.texture("_BaseMap", "Base Map", main=True)
g.color("_BaseColor", "Base Color", (1, 1, 1, 1), main=True)
g.float("_Saturation", "Saturation", 1.08, (0, 2))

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

g.category("Watercolour Stains")
g.color("_StainColor", "Stain Color (multiply, alpha = amount)", (0.72, 0.70, 0.60, 1))
g.float("_StainCoverage", "Stain Coverage (0 off)", 0, (0, 1))
g.float("_StainScale", "Stain Size (m)", 2.5, (0.2, 12))
g.float("_StainEdge", "Stain Edge Band", 0.02, (0.001, 0.2))
g.float("_StainRim", "Stain Rim Darkening", 0.25, (0, 1))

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

g.category("Emission and Hit Flash")
g.texture("_EmissionMap", "Emission Map", default_type=0)
g.color("_EmissionColor", "Emission Color", (0, 0, 0, 1), hdr=True)
g.color("_HitFlashColor", "Hit Flash Color", (1, 1, 1, 1), hdr=True)
g.float("_HitFlash", "Hit Flash", 0, (0, 1))

g.category("Wind")
g.float("_WindStrength", "Wind Strength", 0, (0, 0.5))
g.float("_WindSpeed", "Wind Speed", 1.6, (0, 8))
g.float("_WindScale", "Wind Scale", 0.5, (0, 3))

g.category("Reveal")
g.bool_keyword("_REVEAL_ON", "Reveal Cut")
g.float("_RevealProgress", "Reveal Progress", 1, (0, 1))
g.vector("_RevealAxis", "Reveal Axis (Object)", (0, 1, 0, 0))
g.vector("_RevealRange", "Reveal Range (Min, Max)", (0, 1, 0, 0))
g.float("_RevealEdgeWidth", "Reveal Edge Width", 0.08, (0.01, 0.4))
g.color("_RevealEdgeColor", "Reveal Edge Color", (2.4, 1.6, 0.6, 1), hdr=True)
g.float("_RevealNoiseScale", "Reveal Noise Scale", 22, (1, 60))
g.float("_RevealNoiseStrength", "Reveal Noise Strength", 0.06, (0, 0.3))

g.vertex_blocks_default()
g.frag_blocks_default(clip=True)

pos_os = g.position(0, -2200, -400)
wind = g.custom("HD_Wind", LIT, [
    ("PositionOS", "float3", pos_os), ("WindStrength", "float", "_WindStrength"),
    ("WindSpeed", "float", "_WindSpeed"), ("WindScale", "float", "_WindScale")],
    [("Out", "float3")], x=-500, y=-400)
g.connect(wind["Out"][0], wind["Out"][1], g.b_pos, 0)

pos_ws = g.position(4, -2600, 200)
nrm_ws = g.normal(2, -2600, 350)
uv0 = g.uv(0, -2600, 500)
albedo = g.custom("HD_Albedo", LIT, [
    ("BaseMap", "tex", "_BaseMap"), ("UV", "float2", uv0), ("BaseColor", "float4", "_BaseColor"),
    ("Saturation", "float", "_Saturation"), ("PaintScale", "float", "_PaintScale"),
    ("PaintColorVariation", "float", "_PaintColorVariation"), ("PaintWorld", "float", "_PaintWorld"),
    ("PositionWS", "float3", pos_ws), ("NormalWS", "float3", nrm_ws)],
    [("Albedo", "float3"), ("Alpha", "float"), ("Paint", "float")], x=-1900, y=200)

stain = g.custom("HD_Stain", LIT, [
    ("Albedo", "float3", albedo["Albedo"]), ("PositionWS", "float3", pos_ws), ("NormalWS", "float3", nrm_ws),
    ("StainColor", "float4", "_StainColor"), ("StainCoverage", "float", "_StainCoverage"),
    ("StainScale", "float", "_StainScale"), ("StainEdge", "float", "_StainEdge"), ("StainRim", "float", "_StainRim")],
    [("Out", "float3")], x=-1450, y=200)

view_ws = g.view_dir(2, -1900, 900)
spos = g.screen_pos(-1900, 1050)
lit_inputs = [
    ("Albedo", "float3", stain["Out"]), ("Paint", "float", albedo["Paint"]),
    ("PositionWS", "float3", pos_ws), ("NormalWS", "float3", nrm_ws), ("ViewWS", "float3", view_ws),
    ("ScreenPos", "float4", spos)]
for name, ref, kind in [
        ("ShadowColor", "_ShadowColor", "float4"), ("MidColor", "_MidColor", "float4"),
        ("HighlightColor", "_HighlightColor", "float4"), ("ShadowThreshold", "_ShadowThreshold", "float"),
        ("HighlightThreshold", "_HighlightThreshold", "float"), ("Softness", "_Softness", "float"),
        ("HighlightStrength", "_HighlightStrength", "float"), ("LightInfluence", "_LightInfluence", "float"),
        ("AmbientStrength", "_AmbientStrength", "float"), ("ShadowReceive", "_ShadowReceive", "float"),
        ("AdditionalLightStrength", "_AdditionalLightStrength", "float"), ("PaintStrength", "_PaintStrength", "float"),
        ("RimColor", "_RimColor", "float4"), ("RimPower", "_RimPower", "float"), ("RimStrength", "_RimStrength", "float"),
        ("RimSoftness", "_RimSoftness", "float"), ("RimLightMask", "_RimLightMask", "float"),
        ("SpecColor", "_SpecColor", "float4"), ("SpecSize", "_SpecSize", "float"),
        ("SpecSoftness", "_SpecSoftness", "float"), ("SpecStrength", "_SpecStrength", "float"),]:
    lit_inputs.append((name, kind, ref))
lighting = g.custom("HD_Lighting", LIT, lit_inputs, [("Color", "float3")], x=-1000, y=200)

reveal = g.custom("HD_Reveal", LIT, [
    ("PositionOS", "float3", pos_os), ("Alpha", "float", albedo["Alpha"]),
    ("RevealProgress", "float", "_RevealProgress"), ("RevealAxis", "float4", "_RevealAxis"),
    ("RevealRange", "float4", "_RevealRange"), ("RevealEdgeWidth", "float", "_RevealEdgeWidth"),
    ("RevealEdgeColor", "float4", "_RevealEdgeColor"), ("RevealNoiseScale", "float", "_RevealNoiseScale"),
    ("RevealNoiseStrength", "float", "_RevealNoiseStrength")],
    [("AlphaOut", "float"), ("Glow", "float3")], x=-1000, y=1400)

emission = g.custom("HD_LitEmission", LIT, [
    ("EmissionMap", "tex", "_EmissionMap"), ("UV", "float2", uv0), ("EmissionColor", "float4", "_EmissionColor")],
    [("Out", "float4")], x=-1000, y=1900)

compose = g.custom("HD_Compose", LIT, [
    ("Lit", "float3", lighting["Color"]), ("Emission", "float4", emission["Out"]), ("Glow", "float3", reveal["Glow"]),
    ("HitFlashColor", "float4", "_HitFlashColor"), ("HitFlash", "float", "_HitFlash")],
    [("Out", "float3")], x=-400, y=200)
g.connect(compose["Out"][0], compose["Out"][1], g.b_color, 0)
g.connect(reveal["AlphaOut"][0], reveal["AlphaOut"][1], g.b_alpha, 0)
cut = g.prop_node("_Cutoff", -400, 900) if "_Cutoff" in g.prop_nodes else None

g.save(ROOT + "/SG_Lit_HandDrawn.shadergraph")
print("ok")
