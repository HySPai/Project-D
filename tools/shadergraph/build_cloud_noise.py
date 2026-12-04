"""
Builds SG_Env_CloudNoise.shadergraph: Custom Render Texture graph that paints the ground cloud-shadow density field.
Art spec: design/art/hand-drawn-visual-pass.md section E. Built only from Shader Graph's own noise and math nodes.

Texel -> world: world.xz = _CloudWindow.xy + uv * _CloudWindow.z (metres), so the field is anchored in world space and
does not swim when CloudShadows moves the window (it snaps the origin to the texel grid).

Output (no threshold here; HD_CloudShadow.hlsl thresholds so edges stay crisp at any texel size):
  R = primary density 0..1: Quilez domain warp, d = fbm(p + warp * q), q = (noise(p + evolve.x), noise(p + evolve.y)).
  G = fine brush breakup (Simple Noise, moves with the clouds); jitters the threshold inside the edge band only.
  B = secondary density: smaller cells, faster drift, fainter in the lit shader.
  A = slow breathing field; shifts the coverage threshold so clouds form and dissolve.

Property contract (set every frame by CloudShadows.cs on its runtime material instance):
  _CloudWindow (xy world origin m, z world size m), _CloudTravel (metres drifted), _CloudEvolve (warp clock, cells),
  _CloudDirection (xy unit drift dir), _CloudScale (metres per primary noise cell), _CloudWarpStrength (cells),
  _CloudDetailScale (breakup cycles per metre), _CloudSecondary (x metres per secondary cell, y drift multiplier).
"""
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from sg_gen import Graph

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Art", "Shaders", "ShaderGraph").replace("\\", "/")

WARP_FREQUENCY = 0.5
OCTAVE2_FREQUENCY = 2.1
OCTAVE2_WEIGHT = 0.33
OCTAVE3_SIMPLE_SCALE = 6.0
OCTAVE3_WEIGHT = 0.15
BREATH_FREQUENCY = 0.25
SECONDARY_OCTAVE2_FREQUENCY = 2.3
SECONDARY_OCTAVE2_WEIGHT = 0.35
SECONDARY_WARP_SHARE = 0.5
DENSITY_STRETCH_IN = [0.2, 0.8]
SEED_WARP_X = 5.2
SEED_WARP_Y = 1.7
SEED_OCTAVE2 = 3.3
SEED_OCTAVE3 = 7.9
SEED_SECONDARY = 11.1
SEED_BREATH = 9.4

g = Graph("ProjectD/HandDrawn", target="crt")

g.category("Window")
g.vector("_CloudWindow", "Window (origin xz, size m)", (-32, -32, 64, 0))

g.category("Motion")
g.float("_CloudTravel", "Travel (m)", 0)
g.float("_CloudEvolve", "Evolve Clock (cells)", 0)
g.vector("_CloudDirection", "Drift Direction (xy)", (1, 0, 0, 0))

g.category("Shape")
g.float("_CloudScale", "Primary Cell Size (m)", 14, (1, 100))
g.float("_CloudWarpStrength", "Warp Strength (cells)", 0.9, (0, 3))
g.float("_CloudDetailScale", "Breakup Cycles per Metre", 1.2, (0.05, 8))
g.vector("_CloudSecondary", "Secondary (cell m, drift x)", (5, 1.6, 0, 0))

g.frag_blocks_default(clip=False)

X0 = -3200
uv = g.uv(0, X0, 0)
win = g.split("_CloudWindow", X0, 300)
tiling = g.combine(win["B"], win["B"], x=X0 + 250, y=250)["RG"]
origin = g.combine(win["R"], win["G"], x=X0 + 250, y=450)["RG"]
world = g.tiling_offset(uv, tiling, origin, X0 + 500, 100)

dir_s = g.split("_CloudDirection", X0, 700)
dir2 = g.combine(dir_s["R"], dir_s["G"], x=X0 + 250, y=700)["RG"]
drift = g.math("Multiply", dir2, "_CloudTravel", X0 + 500, 700)
moved = g.math("Subtract", world, drift, X0 + 750, 300)
cells = g.math("Divide", moved, "_CloudScale", X0 + 1000, 300)

evolve = g.prop_node("_CloudEvolve", X0 + 750, 900)
warp_off_x = g.combine(evolve, SEED_WARP_X, x=X0 + 1000, y=850)["RG"]
warp_off_y = g.combine(SEED_WARP_Y, evolve, x=X0 + 1000, y=1050)["RG"]
qx = g.gradient_noise(g.math("Add", cells, warp_off_x, X0 + 1250, 850), WARP_FREQUENCY, X0 + 1500, 850)
qy = g.gradient_noise(g.math("Add", cells, warp_off_y, X0 + 1250, 1050), WARP_FREQUENCY, X0 + 1500, 1050)
q = g.combine(qx, qy, x=X0 + 1750, y=950)["RG"]
q_signed = g.remap(q, [0, 1], [-1, 1], X0 + 2000, 950)
warp = g.math("Multiply", q_signed, "_CloudWarpStrength", X0 + 2250, 950)
warped = g.math("Add", cells, warp, X0 + 2500, 300)

n1 = g.gradient_noise(warped, 1.0, X0 + 2750, 0)
n2_uv = g.math("Add", warped, g.combine(SEED_OCTAVE2, evolve, x=X0 + 2500, y=500)["RG"], X0 + 2750, 250)
n2 = g.gradient_noise(n2_uv, OCTAVE2_FREQUENCY, X0 + 3000, 250)
n3_uv = g.math("Add", warped, g.combine(evolve, SEED_OCTAVE3, x=X0 + 2500, y=700)["RG"], X0 + 2750, 450)
n3 = g.simple_noise(n3_uv, OCTAVE3_SIMPLE_SCALE, X0 + 3000, 450)
d12 = g.lerp(n1, n2, OCTAVE2_WEIGHT, X0 + 3250, 100)
density = g.lerp(d12, n3, OCTAVE3_WEIGHT, X0 + 3500, 200)
density_r = g.remap(density, DENSITY_STRETCH_IN, [0, 1], X0 + 3750, 200)

breakup = g.simple_noise(moved, "_CloudDetailScale", X0 + 3500, 600)

sec = g.split("_CloudSecondary", X0, 1400)
sec_drift = g.math("Multiply", drift, sec["G"], X0 + 750, 1400)
sec_moved = g.math("Subtract", world, sec_drift, X0 + 1000, 1400)
sec_cells = g.math("Divide", sec_moved, sec["R"], X0 + 1250, 1400)
sec_warp = g.math("Multiply", warp, SECONDARY_WARP_SHARE, X0 + 2500, 1400)
sec_warped = g.math("Add", sec_cells, sec_warp, X0 + 2750, 1400)
s1 = g.gradient_noise(sec_warped, 1.0, X0 + 3000, 1300)
s2_uv = g.math("Add", sec_warped, g.combine(evolve, SEED_SECONDARY, x=X0 + 2750, y=1600)["RG"], X0 + 3000, 1500)
s2 = g.gradient_noise(s2_uv, SECONDARY_OCTAVE2_FREQUENCY, X0 + 3250, 1500)
sec_density = g.remap(g.lerp(s1, s2, SECONDARY_OCTAVE2_WEIGHT, X0 + 3500, 1400), DENSITY_STRETCH_IN, [0, 1], X0 + 3750, 1400)

breath_uv = g.math("Add", cells, g.combine(SEED_BREATH, evolve, x=X0 + 1250, y=1800)["RG"], X0 + 1500, 1800)
breath = g.remap(g.gradient_noise(breath_uv, BREATH_FREQUENCY, X0 + 1750, 1800), DENSITY_STRETCH_IN, [0, 1], X0 + 2000, 1800)

out = g.combine(density_r, breakup, sec_density, x=X0 + 4000, y=400)
g.connect(out["RGB"][0], out["RGB"][1], g.b_color, 0)
g.connect(breath[0], breath[1], g.b_alpha, 0)

g.save(ROOT + "/SG_Env_CloudNoise.shadergraph")
print("ok")
