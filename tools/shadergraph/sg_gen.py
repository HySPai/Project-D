import json, uuid, os

def oid():
    return uuid.uuid4().hex

def v(*a):
    keys = "xyzw"
    return {keys[i]: float(x) for i, x in enumerate(a)}

def draw(x, y, w=200, h=150):
    return {"m_Expanded": True, "m_Position": {"serializedVersion": "2", "x": float(x), "y": float(y), "width": float(w), "height": float(h)}}

T = "UnityEditor.ShaderGraph."
TI = "UnityEditor.ShaderGraph.Internal."
TU = "UnityEditor.Rendering.Universal.ShaderGraph."
TC = "UnityEditor.Rendering.CustomRenderTexture.ShaderGraph."

MATRIX_IDENTITY = {"e%d%d" % (r, c): (1.0 if r == c else 0.0) for r in range(4) for c in range(4)}


def matrix_value(vec):
    """DynamicValueMaterialSlot literal: first row carries the vector/scalar value, as in the package samples."""
    vals = list(vec) + [2.0] * (16 - len(vec)) if isinstance(vec, (list, tuple)) else [float(vec)] + [2.0] * 15
    return {"e%d%d" % (i // 4, i % 4): float(vals[i]) for i in range(16)}


class Graph:
    def __init__(self, path, target="unlit", surface="opaque", alpha_mode=0, allow_override=True, cast_shadows=True,
                 receive_shadows=True, keep_lighting=True, render_face=2, zwrite=0, ztest=4, alpha_clip=False, ssao=False):
        self.objects = []
        self.nodes = []
        self.edges = []
        self.props = []
        self.keywords = []
        self.categories = []
        self.vertex_blocks = []
        self.frag_blocks = []
        self.path = path
        self.target_kind = target
        sub = {"m_SGVersion": 0, "m_Type": TU + "UniversalFullscreenSubTarget", "m_ObjectId": oid()} if target == "fullscreen" else \
            {"m_SGVersion": 2, "m_Type": TU + "UniversalUnlitSubTarget", "m_ObjectId": oid(),
             "m_KeepLightingVariants": keep_lighting, "m_DefaultDecalBlending": True, "m_DefaultSSAO": ssao}
        if target == "crt":
            sub = {"m_SGVersion": 0, "m_Type": TC + "CustomTextureSubTarget", "m_ObjectId": oid()}
        self.sub = sub
        if target == "crt":
            self.target = {"m_SGVersion": 0, "m_Type": TC + "CustomRenderTextureTarget", "m_ObjectId": oid(),
                           "m_ActiveSubTarget": {"m_Id": sub["m_ObjectId"]}, "m_CustomEditorGUI": ""}
            self.cur_cat = None
            self.prop_nodes = {}
            return
        self.target = {
            "m_SGVersion": 1, "m_Type": TU + "UniversalTarget", "m_ObjectId": oid(), "m_Datas": [],
            "m_ActiveSubTarget": {"m_Id": sub["m_ObjectId"]},
            "m_AllowMaterialOverride": allow_override, "m_SurfaceType": 1 if surface == "transparent" else 0,
            "m_ZTestMode": ztest, "m_ZWriteControl": zwrite, "m_AlphaMode": alpha_mode, "m_RenderFace": render_face,
            "m_AlphaClip": alpha_clip, "m_CastShadows": cast_shadows, "m_ReceiveShadows": receive_shadows,
            "m_DisableTint": False, "m_AdditionalMotionVectorMode": 0, "m_AlembicMotionVectors": False,
            "m_SupportsLODCrossFade": False, "m_CustomEditorGUI": "", "m_SupportVFX": False}
        self.cur_cat = None
        self.prop_nodes = {}

    # ---------- blackboard ----------
    def category(self, name):
        c = {"m_SGVersion": 0, "m_Type": T + "CategoryData", "m_ObjectId": oid(), "m_Name": name, "m_ChildObjectList": []}
        self.categories.append(c)
        self.cur_cat = c

    def _prop_common(self, typ, ver, ref, name, hidden=False):
        p = {"m_SGVersion": ver, "m_Type": TI + typ, "m_ObjectId": oid(),
             "m_Guid": {"m_GuidSerialized": str(uuid.uuid4())}, "m_Name": name, "m_DefaultRefNameVersion": 1,
             "m_RefNameGeneratedByDisplayName": name, "m_DefaultReferenceName": ref, "m_OverrideReferenceName": ref,
             "m_GeneratePropertyBlock": True, "m_UseCustomSlotLabel": False, "m_CustomSlotLabel": "",
             "m_DismissedVersion": 0, "m_Precision": 0, "overrideHLSLDeclaration": False, "hlslDeclarationOverride": 0,
             "m_Hidden": hidden}
        self.props.append(p)
        if self.cur_cat is None:
            self.category("")
        self.cur_cat["m_ChildObjectList"].append({"m_Id": p["m_ObjectId"]})
        return p

    def float(self, ref, name, value, rng=None):
        p = self._prop_common("Vector1ShaderProperty", 1, ref, name)
        p["m_Value"] = float(value)
        p["m_FloatType"] = 1 if rng else 0
        p["m_RangeValues"] = v(*(rng if rng else (0, 1)))
        self.prop_nodes[ref] = ("float", p)
        return ref

    def color(self, ref, name, rgba, hdr=False, main=False):
        p = self._prop_common("ColorShaderProperty", 3, ref, name)
        p["m_Value"] = {"r": float(rgba[0]), "g": float(rgba[1]), "b": float(rgba[2]), "a": float(rgba[3])}
        p["isMainColor"] = main
        p["m_ColorMode"] = 1 if hdr else 0
        self.prop_nodes[ref] = ("float4", p)
        return ref

    def vector(self, ref, name, xyzw):
        p = self._prop_common("Vector4ShaderProperty", 1, ref, name)
        p["m_Value"] = v(*xyzw)
        self.prop_nodes[ref] = ("float4", p)
        return ref

    def texture(self, ref, name, default_type=0, main=False, tiling=True, guid=None):
        p = self._prop_common("Texture2DShaderProperty", 0, ref, name)
        tex = '{"texture":{"fileID":2800000,"guid":"%s","type":3}}' % guid if guid else '{"texture":{"instanceID":0}}'
        p["m_Value"] = {"m_SerializedTexture": tex, "m_Guid": ""}
        p["isMainTexture"] = main
        p["useTilingAndOffset"] = tiling
        p["m_Modifiable"] = True
        p["m_DefaultType"] = default_type
        self.prop_nodes[ref] = ("tex", p)
        return ref

    def bool_keyword(self, ref, name, definition=0, scope=0):
        k = {"m_SGVersion": 1, "m_Type": T + "ShaderKeyword", "m_ObjectId": oid(),
             "m_Guid": {"m_GuidSerialized": str(uuid.uuid4())}, "m_Name": name, "m_DefaultRefNameVersion": 1,
             "m_RefNameGeneratedByDisplayName": name, "m_DefaultReferenceName": ref, "m_OverrideReferenceName": ref,
             "m_GeneratePropertyBlock": True, "m_UseCustomSlotLabel": False, "m_CustomSlotLabel": "",
             "m_DismissedVersion": 0, "m_KeywordType": 0, "m_KeywordDefinition": definition, "m_KeywordScope": scope,
             "m_KeywordStages": 63, "m_Entries": [], "m_Value": 0, "m_IsEditable": True}
        self.keywords.append(k)
        if self.cur_cat is None:
            self.category("")
        self.cur_cat["m_ChildObjectList"].append({"m_Id": k["m_ObjectId"]})

    # ---------- slots ----------
    def _slot(self, kind, sid, name, out, stage=3, outname=None, value=None):
        s = {"m_SGVersion": 0, "m_ObjectId": oid(), "m_Id": sid, "m_DisplayName": name, "m_SlotType": 1 if out else 0,
             "m_Hidden": False, "m_ShaderOutputName": outname or name, "m_StageCapability": stage}
        if kind == "float":
            s["m_Type"] = T + "Vector1MaterialSlot"; s["m_Value"] = float(value or 0); s["m_DefaultValue"] = 0.0; s["m_Labels"] = []
        elif kind in ("float2", "float3", "float4"):
            n = int(kind[-1])
            s["m_Type"] = T + "Vector%dMaterialSlot" % n
            s["m_Value"] = v(*((value or [0] * n)[:n])); s["m_DefaultValue"] = v(*([0] * n)); s["m_Labels"] = []
        elif kind == "tex":
            if out:
                s["m_Type"] = T + "Texture2DMaterialSlot"; s["m_BareResource"] = False
            else:
                s["m_Type"] = T + "Texture2DInputMaterialSlot"; s["m_BareResource"] = False
                s["m_Texture"] = {"m_SerializedTexture": '{"texture":{"instanceID":0}}', "m_Guid": ""}
                s["m_DefaultType"] = 0
        else:
            raise ValueError(kind)
        self.objects.append(s)
        return s

    def _node(self, typ, name, x, y, slots, ver=0, extra=None, full_type=None):
        n = {"m_SGVersion": ver, "m_Type": full_type or (T + typ), "m_ObjectId": oid(), "m_Group": {"m_Id": ""},
             "m_Name": name, "m_DrawState": draw(x, y), "m_Slots": [{"m_Id": s["m_ObjectId"]} for s in slots],
             "synonyms": [], "m_Precision": 0, "m_PreviewExpanded": False, "m_DismissedVersion": 0, "m_PreviewMode": 0,
             "m_CustomColors": {"m_SerializableColors": []}}
        if extra:
            n.update(extra)
        self.nodes.append(n)
        return n

    def connect(self, out_node, out_slot, in_node, in_slot):
        self.edges.append({"m_OutputSlot": {"m_Node": {"m_Id": out_node["m_ObjectId"]}, "m_SlotId": out_slot},
                           "m_InputSlot": {"m_Node": {"m_Id": in_node["m_ObjectId"]}, "m_SlotId": in_slot}})

    # ---------- built-in nodes (returns (node, slotId)) ----------
    def prop_node(self, ref, x=-900, y=0):
        kind, p = self.prop_nodes[ref]
        s = self._slot(kind, 0, p["m_Name"], True, outname="Out")
        n = self._node("PropertyNode", "Property", x, y, [s], extra={"m_Property": {"m_Id": p["m_ObjectId"]}})
        return (n, 0)

    def position(self, space, x=-900, y=0):
        s = self._slot("float3", 0, "Out", True)
        n = self._node("PositionNode", "Position", x, y, [s], ver=1, extra={"m_Space": space, "m_PositionSource": 0})
        return (n, 0)

    def normal(self, space=2, x=-900, y=0):
        s = self._slot("float3", 0, "Out", True)
        return (self._node("NormalVectorNode", "Normal Vector", x, y, [s], extra={"m_Space": space}), 0)

    def view_dir(self, space=2, x=-900, y=0):
        s = self._slot("float3", 0, "Out", True)
        return (self._node("ViewDirectionNode", "View Direction", x, y, [s], ver=1, extra={"m_Space": space}), 0)

    def uv(self, channel=0, x=-900, y=0):
        s = self._slot("float4", 0, "Out", True)
        return (self._node("UVNode", "UV", x, y, [s], extra={"m_OutputChannel": channel}), 0)

    def screen_pos(self, x=-900, y=0, mode=0):
        s = self._slot("float4", 0, "Out", True)
        return (self._node("ScreenPositionNode", "Screen Position", x, y, [s], extra={"m_ScreenSpaceType": mode}), 0)

    def vertex_color(self, x=-900, y=0):
        s = self._slot("float4", 0, "Out", True)
        return (self._node("VertexColorNode", "Vertex Color", x, y, [s]), 0)

    def blit_source(self, uv_src, x=-900, y=0):
        sin = {"m_SGVersion": 0, "m_Type": T + "ScreenPositionMaterialSlot", "m_ObjectId": oid(), "m_Id": 0,
               "m_DisplayName": "UV", "m_SlotType": 0, "m_Hidden": False, "m_ShaderOutputName": "UV",
               "m_StageCapability": 3, "m_Value": v(0, 0, 0, 0), "m_DefaultValue": v(0, 0, 0, 0), "m_Labels": [],
               "m_ScreenSpaceType": 0}
        sout = {"m_SGVersion": 0, "m_Type": T + "ColorRGBAMaterialSlot", "m_ObjectId": oid(), "m_Id": 2,
                "m_DisplayName": "Output", "m_SlotType": 1, "m_Hidden": False, "m_ShaderOutputName": "Output",
                "m_StageCapability": 2, "m_Value": v(0, 0, 0, 1), "m_DefaultValue": v(0, 0, 0, 1), "m_Labels": []}
        self.objects += [sin, sout]
        n = self._node(None, "URP Sample Buffer", x, y, [sin, sout],
                       full_type="UnityEditor.Rendering.Universal.UniversalSampleBufferNode", extra={"m_BufferType": 2})
        if uv_src:
            self.connect(uv_src[0], uv_src[1], n, 0)
        return (n, 2)

    def custom(self, func, hlsl_guid, inputs, outputs, x=-400, y=0):
        """inputs: list of (name, kind, source) where source is (node, slot) | prop ref str | literal | None"""
        slots = []
        sid = 0
        wiring = []
        for name, kind, src in inputs:
            lit = src if isinstance(src, (int, float, list)) and not isinstance(src, bool) else None
            s = self._slot(kind, sid, name, False, value=lit)
            slots.append(s)
            if isinstance(src, str):
                wiring.append((self.prop_node(src, x - 420, y + sid * 40), sid))
            elif isinstance(src, tuple):
                wiring.append((src, sid))
            sid += 1
        out_ids = {}
        for name, kind in outputs:
            s = self._slot(kind, sid, name, True)
            slots.append(s)
            out_ids[name] = sid
            sid += 1
        n = self._node("CustomFunctionNode", "%s (Custom Function)" % func, x, y, slots, ver=1,
                       extra={"synonyms": ["code", "HLSL"], "m_SourceType": 0, "m_FunctionName": func,
                              "m_FunctionSource": hlsl_guid, "m_FunctionBody": ""})
        for src, s in wiring:
            self.connect(src[0], src[1], n, s)
        return {k: (n, i) for k, i in out_ids.items()}

    def custom_auto(self, func, hlsl_path, sources=None, x=-400, y=0):
        """Builds the Custom Function node by reading the HLSL signature, so slot order always matches.
        Non-out params resolve from `sources` by name, else to the property named '_' + name. Missing -> default 0."""
        import re
        sources = sources or {}
        text = open(hlsl_path, encoding="utf-8").read()
        func = func[:-6] if func.endswith("_float") else func
        m = re.search(r"void\s+" + re.escape(func + "_float") + r"\s*\(([^)]*)\)", text, re.S)
        if not m:
            raise ValueError("signature not found: " + func)
        kinds = {"float": "float", "float2": "float2", "float3": "float3", "float4": "float4", "UnityTexture2D": "tex"}
        inputs, outputs = [], []
        for raw in m.group(1).split(","):
            toks = raw.split()
            if not toks:
                continue
            if toks[0] == "out":
                outputs.append((toks[2], kinds[toks[1]]))
                continue
            kind, name = kinds[toks[0]], toks[1]
            src = sources.get(name)
            if src is None and ("_" + name) in self.prop_nodes:
                src = "_" + name
            inputs.append((name, kind, src))
        return self.custom(func, guid_of(hlsl_path), inputs, outputs, x=x, y=y)

    # ---------- generic built-in math / procedural nodes (JSON copied from com.unity.shadergraph Samples~/NodeReference) ----------
    def _raw_slot(self, typ, sid, name, out, outname=None, stage=3, **fields):
        s = {"m_SGVersion": 0, "m_Type": T + typ, "m_ObjectId": oid(), "m_Id": sid, "m_DisplayName": name,
             "m_SlotType": 1 if out else 0, "m_Hidden": False, "m_ShaderOutputName": outname or name, "m_StageCapability": stage}
        s.update(fields)
        self.objects.append(s)
        return s

    def _dyn_vec(self, sid, name, out, value=0.0):
        vals = list(value) + [0.0] * (4 - len(value)) if isinstance(value, (list, tuple)) else [float(value)] * 4
        return self._raw_slot("DynamicVectorMaterialSlot", sid, name, out, m_Value=v(*vals), m_DefaultValue=v(0, 0, 0, 0))

    def _dyn_val(self, sid, name, out, value=0.0):
        vals = list(value) if isinstance(value, (list, tuple)) else [float(value)] * 4
        return self._raw_slot("DynamicValueMaterialSlot", sid, name, out, m_Value=matrix_value(vals), m_DefaultValue=MATRIX_IDENTITY)

    def _vec_slot(self, n, sid, name, out, value, outname=None, default=None):
        typ = "Vector1MaterialSlot" if n == 1 else "Vector%dMaterialSlot" % n
        val = float(value) if n == 1 else v(*value)
        dflt = float(default if default is not None else 0) if n == 1 else v(*(default or [0] * n))
        return self._raw_slot(typ, sid, name, out, outname=outname, m_Value=val, m_DefaultValue=dflt, m_Labels=[])

    def _uv_slot(self, sid, name="UV"):
        return self._raw_slot("UVMaterialSlot", sid, name, False, m_Value=v(0, 0), m_DefaultValue=v(0, 0), m_Labels=[], m_Channel=0)

    def _wire(self, src, node, sid, x, y):
        """src: (node, slot) edge | property ref str | literal (already written into the slot value) | None."""
        if isinstance(src, tuple):
            self.connect(src[0], src[1], node, sid)
        elif isinstance(src, str):
            self.connect(*self.prop_node(src, x - 260, y), node, sid)

    @staticmethod
    def _lit(src, fallback=0.0):
        return src if isinstance(src, (int, float, list)) and not isinstance(src, bool) else fallback

    def math(self, op, a, b, x=0, y=0):
        """op: Add | Subtract | Multiply | Divide. Multiply uses DynamicValue (matrix-capable) slots like the samples."""
        if op == "Multiply":
            slots = [self._dyn_val(0, "A", False, self._lit(a)), self._dyn_val(1, "B", False, self._lit(b, 2.0)),
                     self._dyn_val(2, "Out", True)]
        else:
            slots = [self._dyn_vec(0, "A", False, self._lit(a)), self._dyn_vec(1, "B", False, self._lit(b, 2.0 if op == "Divide" else 0.0)),
                     self._dyn_vec(2, "Out", True)]
        n = self._node(op + "Node", op, x, y, slots)
        self._wire(a, n, 0, x, y)
        self._wire(b, n, 1, x, y + 40)
        return (n, 2)

    def _noise(self, typ, name, uv_src, scale, x, y):
        slots = [self._uv_slot(0), self._vec_slot(1, 1, "Scale", False, self._lit(scale, 10.0), default=10.0),
                 self._vec_slot(1, 2, "Out", True, 0.0)]
        n = self._node(typ, name, x, y, slots, ver=1, extra={"m_HashType": 0})
        self._wire(uv_src, n, 0, x, y)
        self._wire(scale, n, 1, x, y + 40)
        return (n, 2)

    def gradient_noise(self, uv_src, scale, x=0, y=0):
        return self._noise("GradientNoiseNode", "Gradient Noise", uv_src, scale, x, y)

    def simple_noise(self, uv_src, scale, x=0, y=0):
        return self._noise("SimpleNoiseNode", "Simple Noise", uv_src, scale, x, y)

    def tiling_offset(self, uv_src, tiling=[1, 1], offset=[0, 0], x=0, y=0):
        slots = [self._uv_slot(0),
                 self._vec_slot(2, 1, "Tiling", False, self._lit(tiling, [1, 1]), default=[1, 1]),
                 self._vec_slot(2, 2, "Offset", False, self._lit(offset, [0, 0])),
                 self._vec_slot(2, 3, "Out", True, [0, 0])]
        n = self._node("TilingAndOffsetNode", "Tiling And Offset", x, y, slots)
        self._wire(uv_src, n, 0, x, y)
        self._wire(tiling, n, 1, x, y + 40)
        self._wire(offset, n, 2, x, y + 80)
        return (n, 3)

    def remap(self, src, in_min_max=(0, 1), out_min_max=(0, 1), x=0, y=0):
        slots = [self._dyn_vec(0, "In", False),
                 self._vec_slot(2, 1, "In Min Max", False, list(in_min_max), outname="InMinMax", default=[-1, 1]),
                 self._vec_slot(2, 2, "Out Min Max", False, list(out_min_max), outname="OutMinMax", default=[0, 1]),
                 self._dyn_vec(3, "Out", True)]
        n = self._node("RemapNode", "Remap", x, y, slots)
        self._wire(src, n, 0, x, y)
        return (n, 3)

    def lerp(self, a, b, t, x=0, y=0):
        slots = [self._dyn_vec(0, "A", False, self._lit(a)), self._dyn_vec(1, "B", False, self._lit(b, 1.0)),
                 self._dyn_vec(2, "T", False, self._lit(t)), self._dyn_vec(3, "Out", True)]
        n = self._node("LerpNode", "Lerp", x, y, slots)
        self._wire(a, n, 0, x, y)
        self._wire(b, n, 1, x, y + 40)
        self._wire(t, n, 2, x, y + 80)
        return (n, 3)

    def split(self, src, x=0, y=0):
        slots = [self._dyn_vec(0, "In", False)] + [self._vec_slot(1, i + 1, c, True, 0.0) for i, c in enumerate("RGBA")]
        n = self._node("SplitNode", "Split", x, y, slots)
        self._wire(src, n, 0, x, y)
        return {c: (n, i + 1) for i, c in enumerate("RGBA")}

    def combine(self, r=0.0, g=0.0, b=0.0, a=0.0, x=0, y=0):
        ins = [r, g, b, a]
        slots = [self._vec_slot(1, i, c, False, self._lit(ins[i])) for i, c in enumerate("RGBA")]
        slots += [self._vec_slot(4, 4, "RGBA", True, [0, 0, 0, 0]), self._vec_slot(3, 5, "RGB", True, [0, 0, 0]),
                  self._vec_slot(2, 6, "RG", True, [0, 0])]
        n = self._node("CombineNode", "Combine", x, y, slots)
        for i in range(4):
            self._wire(ins[i], n, i, x, y + i * 40)
        return {"RGBA": (n, 4), "RGB": (n, 5), "RG": (n, 6)}

    # ---------- blocks ----------
    def _block(self, desc, slot, vertex):
        self.objects.append(slot)
        b = {"m_SGVersion": 0, "m_Type": T + "BlockNode", "m_ObjectId": oid(), "m_Group": {"m_Id": ""}, "m_Name": desc,
             "m_DrawState": draw(0, 0, 0, 0), "m_Slots": [{"m_Id": slot["m_ObjectId"]}], "synonyms": [],
             "m_Precision": 0, "m_PreviewExpanded": True, "m_DismissedVersion": 0, "m_PreviewMode": 0,
             "m_CustomColors": {"m_SerializableColors": []}, "m_SerializedDescriptor": desc}
        self.nodes.append(b)
        (self.vertex_blocks if vertex else self.frag_blocks).append(b)
        return b

    def _space_slot(self, typ, name, outname):
        return {"m_SGVersion": 0, "m_Type": T + typ, "m_ObjectId": oid(), "m_Id": 0, "m_DisplayName": name,
                "m_SlotType": 0, "m_Hidden": False, "m_ShaderOutputName": outname, "m_StageCapability": 1,
                "m_Value": v(0, 0, 0), "m_DefaultValue": v(0, 0, 0), "m_Labels": [], "m_Space": 0}

    def vertex_blocks_default(self):
        self.b_pos = self._block("VertexDescription.Position", self._space_slot("PositionMaterialSlot", "Position", "Position"), True)
        self.b_nrm = self._block("VertexDescription.Normal", self._space_slot("NormalMaterialSlot", "Normal", "Normal"), True)
        self.b_tan = self._block("VertexDescription.Tangent", self._space_slot("TangentMaterialSlot", "Tangent", "Tangent"), True)

    def frag_blocks_default(self, clip=True):
        bc = {"m_SGVersion": 0, "m_Type": T + "ColorRGBMaterialSlot", "m_ObjectId": oid(), "m_Id": 0,
              "m_DisplayName": "Base Color", "m_SlotType": 0, "m_Hidden": False, "m_ShaderOutputName": "BaseColor",
              "m_StageCapability": 2, "m_Value": v(0.5, 0.5, 0.5), "m_DefaultValue": v(0, 0, 0), "m_Labels": [],
              "m_ColorMode": 0, "m_DefaultColor": {"r": 0.5, "g": 0.5, "b": 0.5, "a": 1.0}}
        self.b_color = self._block("SurfaceDescription.BaseColor", bc, False)
        al = {"m_SGVersion": 0, "m_Type": T + "Vector1MaterialSlot", "m_ObjectId": oid(), "m_Id": 0,
              "m_DisplayName": "Alpha", "m_SlotType": 0, "m_Hidden": False, "m_ShaderOutputName": "Alpha",
              "m_StageCapability": 2, "m_Value": 1.0, "m_DefaultValue": 1.0, "m_Labels": []}
        self.b_alpha = self._block("SurfaceDescription.Alpha", al, False)
        if clip:
            ac = dict(al); ac["m_ObjectId"] = oid(); ac["m_DisplayName"] = "Alpha Clip Threshold"
            ac["m_ShaderOutputName"] = "AlphaClipThreshold"; ac["m_Value"] = 0.5; ac["m_DefaultValue"] = 0.5
            self.b_clip = self._block("SurfaceDescription.AlphaClipThreshold", ac, False)

    # ---------- save ----------
    def save(self, path):
        graph = {"m_SGVersion": 3, "m_Type": T + "GraphData", "m_ObjectId": oid(),
                 "m_Properties": [{"m_Id": p["m_ObjectId"]} for p in self.props],
                 "m_Keywords": [{"m_Id": k["m_ObjectId"]} for k in self.keywords], "m_Dropdowns": [],
                 "m_CategoryData": [{"m_Id": c["m_ObjectId"]} for c in self.categories],
                 "m_Nodes": [{"m_Id": n["m_ObjectId"]} for n in self.nodes], "m_GroupDatas": [],
                 "m_StickyNoteDatas": [], "m_Edges": self.edges,
                 "m_VertexContext": {"m_Position": v(0, 0), "m_Blocks": [{"m_Id": b["m_ObjectId"]} for b in self.vertex_blocks]},
                 "m_FragmentContext": {"m_Position": v(0, 200), "m_Blocks": [{"m_Id": b["m_ObjectId"]} for b in self.frag_blocks]},
                 "m_PreviewData": {"serializedMesh": {"m_SerializedMesh": '{"mesh":{"instanceID":0}}', "m_Guid": ""}, "preventRotation": False},
                 "m_Path": self.path, "m_GraphPrecision": 0, "m_PreviewMode": 2, "m_OutputNode": {"m_Id": ""},
                 "m_SubDatas": [], "m_ActiveTargets": [{"m_Id": self.target["m_ObjectId"]}]}
        allobj = [graph] + self.props + self.keywords + self.categories + self.nodes + self.objects + [self.target, self.sub]
        txt = "\n\n".join(json.dumps(o, indent=4) for o in allobj) + "\n\n"
        with open(path, "w", encoding="utf-8", newline="\n") as f:
            f.write(txt)


def write_meta(path, guid, importer="ShaderIncludeImporter"):
    meta = path + ".meta"
    if os.path.exists(meta):
        return
    if importer == "ShaderIncludeImporter":
        body = "ShaderIncludeImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    else:
        body = ("ScriptedImporter:\n  internalIDToNameTable: []\n  externalObjects: {}\n  serializedVersion: 2\n  userData: \n"
                "  assetBundleName: \n  assetBundleVariant: \n  script: {fileID: 11500000, guid: 625f186215c104763be7675aa2d941aa, type: 3}\n")
    with open(meta, "w", encoding="utf-8", newline="\n") as f:
        f.write("fileFormatVersion: 2\nguid: %s\n%s" % (guid, body))


def guid_of(path):
    with open(path + ".meta", encoding="utf-8") as f:
        for line in f:
            if line.startswith("guid:"):
                return line.split()[1]
