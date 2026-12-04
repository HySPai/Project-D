# Spec: Lượt hình ảnh "vẽ tay" (Hand-drawn Visual Pass)

> **Status**: Approved direction, numbers chưa đo trên máy thật
> **Owned By**: art-director
> **Date**: 2026-12-04
> **Quyết định của người dùng (2026-12-04)**: nhìn "hơi giống vẽ tay"; nét mực MỎNG quanh vật thể; lớp mây mỏng bán trong suốt trôi giữa camera và mặt đất, tan quanh người chơi; VFX nét cọ; game feel mạnh hơn. **Không gạch bút chì (hatching) ở bất cứ đâu** (người dùng bỏ sau khi xem thử trên tường/cỏ).
> **Áp dụng cho**: URP 17.4, camera iso ortho size ~4.5, 1080p (~120 px/m), mốc GTX 1060.
> **Ưu tiên**: art bible (`design/art/art-bible.md`) mục 1–8 thắng spec này nếu mâu thuẫn, trừ các điểm spec này ghi rõ là thay thế.

Cảm giác vẽ tay đến từ năm lớp, theo thứ tự quan trọng:

1. Nét mực nâu mỏng, hơi rung (mục A).
2. Ramp sáng 3 tông phẳng, mảng lớn, ranh giới sáng-tối bị "cọ" làm vỡ nhẹ (mục C).
3. Biến thiên màu nét cọ mềm trong albedo (mục C).
4. Giấy: hạt giấy + sẫm mép kiểu màu nước (mục B).
5. Mây mỏng và VFX nét cọ 2 tông (mục E, F).

Không có lớp nào dùng gạch bút chì. Không có lớp nào được tạo họa tiết 4–8 px trên sàn giao tranh (art bible §6).

**Chẩn đoán ảnh hiện tại** (`Assets/Screenshots/before_visual_pass.png`):
- Tường tím: `_ShadowColor` mặc định tím (0.70, 0.64, 0.84), Split Toning shadows tím (0.5, 0.45, 0.66), White Balance tint −28, Saturation +32 cộng dồn.
- Nước xanh dương gắt: màu nước cũ cộng Saturation +32, và đường viền nước dùng HDR nên bị bloom.
- Sàn xanh phẳng: không có biến thiên màu. Giá trị sàn gần bằng mặt trên tường nên ở grayscale hai thứ dính vào nhau.

---

## Thứ tự render (bắt buộc)

| # | Bước | Ghi chú |
|---|---|---|
| 1 | Opaque (SG_Lit_HandDrawn, grass...) | ghi depth (+ normals nếu dùng DepthNormals) |
| 2 | **Ink pass** (fullscreen) | injection `BeforeRenderingTransparents`; chỉ đọc depth/normal của opaque |
| 3 | Transparent môi trường: nước, thác, decal | đè lên mực → đường mực của phần chìm dưới nước bị nước phủ |
| 4 | **Cloud layer** (fullscreen hoặc quad, không depth test) | |
| 5 | VFX chiến đấu (telegraph, hit, máu, slash) + **viền xuyên tường** | vẽ SAU mây để không bị mây làm mờ |
| 6 | **Paper pass** (hạt giấy + sẫm mép màu nước) | `BeforeRenderingPostProcessing`, có mặt nạ HDR (mục B) |
| 7 | Post: bloom, grading, tonemap | |
| 8 | UI (overlay) và dấu "!" | không bị giấy, mây, mực tác động |

Gộp ink + paper thành một shader fullscreen là được nếu technical-artist muốn tiết kiệm. Khi đó vẫn phải giữ: mây và VFX chiến đấu vẽ trước phần giấy, sau phần mực. Nếu không giữ được thứ tự này thì tách làm hai pass.

**Ngân sách GPU thêm** (GTX 1060, 1080p): mực ≤ 0,6 ms; mây ≤ 0,3 ms; giấy ≤ 0,2 ms; tổng ≤ 1,2 ms. Overdraw toàn màn hình thêm tối đa 2 lớp (mây và giấy). Mực đọc buffer, không tính là overdraw trong suốt.

---

## A. Nét mực (fullscreen depth + normal edge)

### Màu
- **Màu mực**: `#45342A` (nâu umber ấm, L* ≈ 23). Không dùng đen.
- **Màu cuối của nét** = `lerp(InkColor, SceneColor × 0.30, 0.35)`. Mực "ăn" nhẹ màu nền: trên côn trùng lạnh nét ngả lạnh-sẫm, trên gỗ ngả nâu. Lý do: nét nâu thuần trên quái sẽ cấp hơi ấm sai phe (art bible §1).
- **Độ đục**: môi trường 0.85; nhân vật và quái 1.0.
- Khăn hiệp sĩ phải tối hơn mực (art bible §5: khăn là điểm tối nhất). Nếu đo L* khăn > 20 thì nâng mực lên `#4B3A2F`. Không làm khăn sáng lên.

### Độ dày (px ở output 1080p)

| Loại cạnh | Môi trường | Nhân vật / quái |
|---|---|---|
| Silhouette (cạnh depth) | 1.5 px | 2.0 px |
| Nếp gấp bên trong (cạnh normal) | 1.0 px | 1.0 px |

- Tỉ lệ theo `ScreenHeight / 1080`, tối thiểu 1 px. 4K: 3 / 2 / 4 px.
- Độ dày tính theo **pixel output**. Khi render scale 0.8–0.85 (iGPU), pass tự nhân với render scale, tối thiểu 1 px nội bộ.
- Nét nằm trên pixel của **bề mặt gần hơn**, chỉ lấy mẫu ra ngoài. Không để nét lem sang nền thành quầng.
- Tách "nhân vật/quái" khỏi "môi trường" bằng mặt nạ (rendering layer hoặc stencil). Technical-artist chọn cơ chế; **cần xác minh trên URP 17.4** xem `_CameraRenderingLayersTexture` có sẵn khi không bật Decal. Nếu mặt nạ quá đắt, **phương án dự phòng**: mọi silhouette 1.5 px, crease 1 px.

### Độ nhạy
- **Depth** (linear eye depth, mét): ngưỡng 0.12 m. Nhân thêm bù dốc `× (1 + 2 × (1 − saturate(N·V)))` để sàn nghiêng và mặt xiên không sinh vạch giả.
- **Normal**: vẽ nét khi góc giữa hai normal kề nhau > 40° (dot < 0.77). Bắt được cạnh hộp 90°, bỏ qua bề mặt tròn mượt của nhân vật.
- **Normal suy từ depth** (ortho nên sạch) được dùng thay DepthNormals prepass nếu prepass vượt ngân sách batch (art bible §8: mọi pass đều tính). Đây là lựa chọn ưu tiên. Chỉ bật DepthNormals khi nét gấp bên trong trông bẩn.
- Các module tường đồng phẳng **không được** sinh nét ở chỗ nối. Kiểm tra bằng một bức tường 3 module.

### Rung nét ("boil")
- **Biên độ**: lệch UV lấy mẫu ±0.6 px; độ dày dao động ±25%.
- **Tốc độ vẽ lại**: 8 fps, theo bậc: `seed = floor(time × 8)`. Dùng thời gian game (scaled): nét đứng yên khi pause, đóng băng trong hitstop. Hitstop đóng băng cả nét đọc như "khung tranh dừng", hợp game feel.
- Noise **neo theo thế giới** (vị trí tái dựng từ depth, ~3 chu kỳ/m), không neo theo màn hình. Nếu neo theo màn hình, nét bị "trượt" khi camera đi theo người chơi.
- **Đứt nét khô** (khoảng hở dọc nét): 10% chiều dài, chỉ trên môi trường. Nhân vật và quái 0% để silhouette liền.
- Tùy chọn trợ năng "Ink wobble" bật/tắt (mặc định bật). Tắt thì biên độ = 0, đứt nét giữ nguyên.

### Mờ theo khoảng cách
- Ortho nên không mờ theo khoảng cách camera.
- Mờ theo **độ chênh sâu so với người chơi**: bề mặt sâu hơn mặt sàn người chơi > 8 m (vực, tầng dưới) thì độ đục mực giảm tuyến tính, còn 40% ở 16 m. Tầng dưới lùi về sau như nền tranh.

### Không có nét mực
- UI, dấu "!", mọi particle/VFX, lớp mây.
- Mặt nước, thác, decal (đều transparent nên tự nhiên không ghi depth).
- **Lá cỏ (grass blades)**: hàng nghìn nét < 4 px là nhiễu, vi phạm §6. Loại bằng mặt nạ.
- Bụi cây/tán lá: **chỉ silhouette** (cạnh depth), không nét normal. Normal lá nhiễu sinh nét vụn.
- Bóng đổ: không viền.

### Viền xuyên tường và lối ẩn (luật gameplay)
- Pass mực chỉ thấy bề mặt **nhìn thấy được**. Hình học sau tường không bao giờ sinh nét. **Cấm** mọi cách vẽ outline theo object với ZTest Always/Greater: cách đó làm lộ lối ẩn và tường giả.
- Viền xuyên tường (hiệp sĩ kem, quái cam đục không HDR, art bible §5) giữ nguyên dạng **mảng phẳng, không nét mực**. Mực có nghĩa là "nhìn thấy trực tiếp"; viền xuyên tường thì không. Vẽ sau mây (thứ tự bước 5).
- **Tường giả / lối ẩn**: mesh phải đồng phẳng với tường thật, chia module giống hệt hàng xóm, để không sinh nét depth hay normal khác biệt. Khối nhô nửa bước (gợi ý hợp lệ, §3) sẽ có nét nhẹ; chấp nhận. Mức đó vẫn là "gợi ý cho người nhìn kỹ".

---

## B. Giấy và màu nước

| Thông số | Giá trị |
|---|---|
| Texture giấy | `T_Fx_Paper_K`, 512², grayscale tileable (giấy cold-press), BC4, mip tắt |
| Tỉ lệ | 1 texel = 1 px output ở 1080p (nhân `ScreenHeight/1080`) |
| Neo | UV dịch theo vị trí camera chiếu ra màn hình, nên hạt giấy trôi cùng thế giới. Không dính màn hình như vết bẩn ống kính |
| Độ mạnh hạt | ±5% độ sáng ở vùng sáng, ±7% ở vùng tối và trung: `c *= 1 + (grain − 0.5) × 2 × s` |
| Màu giấy | `#F3ECDD`, áp toàn khung: `c *= lerp(1, PaperTint, 0.35)` (ấm lên ~2–5%, chủ yếu giảm xanh dương) |
| Sẫm mép màu nước | 0.10 (tối 10%), dải 3 px phía trong mép; mép lấy từ Sobel độ sáng scene color, ngưỡng gradient 0.08 |
| Hạt "lắng màu" | Hạt giấy mạnh thêm ×1.3 ở dải độ sáng 0.3–0.7 (màu đọng trong vân giấy) |
| Loang màu (colour bleed) | **TẮT** trong MVP. Nếu thêm sau: ≤ 1 px, chỉ môi trường |

**Bảo vệ độ đọc** (bắt buộc):
- **Mặt nạ HDR**: pixel có `max(r,g,b) > 1.0` (trước tonemap) nhận 0 hạt giấy, 0 sẫm mép, 0 nhuộm giấy. Nhờ vậy cam báo `#FF5A1F`, tàn ý, amber Ngưỡng và lửa giữ nguyên độ sạch và bloom.
- Cam báo vẫn là **điểm nhấn HDR cảnh báo duy nhất**. Không bề mặt, nước, mây, giấy hay slash nào được vượt 1.0 (xem G và H).
- UI overlay không qua pass này. Dấu "!" (sprite thế giới) vẽ sau pass giấy.

---

## C. Preset SG_Lit_HandDrawn theo họ vật liệu

**Luật chung**
- `_MidColor` = (1, 1, 1); `_HighlightThreshold` 0.82; `_HighlightStrength` 0.55; `_HitFlashColor` trắng. Giữ mặc định trừ khi bảng ghi khác.
- Màu (non-HDR) ghi bằng hex nhập vào color picker (sRGB). `_HighlightColor` là HDR nên ghi bằng số float.
- **Không có thuộc tính `_Hatch*`**: đã bỏ khỏi shader theo quyết định người dùng 2026-12-04.
- `_ShadowColor` đổi từ tím sang **xanh lạnh nhạt** theo art bible §2 ("bóng xanh lạnh nhạt"). Phe sống (nhân vật, vải, gỗ của cư dân) dùng bóng ấm hơn ("ấm là thứ còn sống").
- `_PaintScale` ở chế độ world (`_PaintWorld` = 1): mảng noise ≈ `1 / (PaintScale × 0.35)` m. Ví dụ 6 → ~0,48 m ≈ 57 px, octave phụ ~21 px. Mọi giá trị dưới đây giữ mảng ≥ ~8 px.
- **Nhân vật và quái skinned bắt buộc `_PaintWorld` = 0** (UV). Ở chế độ world, noise trượt trên thân khi di chuyển ("shower door").
- **Trần sáng**: dưới nắng gắt nhất, màu cuối của mọi vật liệu không phát sáng phải có `max(r,g,b) ≤ 1.0`. Mõm kem hiệp sĩ là chỗ dễ vượt nhất (albedo × highlight + ambient). Nếu vượt thì hạ `_HighlightColor` trước, rồi `_AmbientStrength`.

### Bảng preset chính

| Họ | `_BaseColor` | `_ShadowColor` | `_HighlightColor` (HDR) | `_ShadowThreshold` | `_Softness` | `_PaintStrength` | `_PaintColorVariation` | `_PaintScale` | `_RimStrength` |
|---|---|---|---|---|---|---|---|---|---|
| **Ground** (đất rêu) | `#5F7046`; lối đất `#7A6448` | `#8E9BB3` | (1.08, 1.03, 0.90) | 0.40 | 0.18 | 0.20 | 0.09 | 6 | 0.0 |
| **Grass / Bush / Foliage** | bụi, tán `#5F8F4E`; cỏ `#6A8F50` | `#8597A8` | (1.10, 1.06, 0.88) | 0.42 | 0.22 | 0.24 | 0.11 | 10 | 0.25 |
| **Stone / Wall / Platform / Stairs** | tường, trụ `#808D93`; bậc, bệ `#76838A` | `#8A97B0` | (1.06, 1.03, 0.94) | 0.45 | 0.10 | 0.14 | 0.07 | 8 | 0.12 |
| **Wood** | rừng, tàn tích `#8A6440`; làng `#A56F34` | `#A497A8` | (1.10, 1.04, 0.88) | 0.44 | 0.12 | 0.14 | 0.08 | 12 | 0.15 |
| **Metal** (máy cũ, gỉ) | `#5E6A70` | `#7F8BA6` | (1.04, 1.04, 1.04) | 0.50 | 0.06 | 0.07 | 0.04 | 8 | 0.30 |
| **Cloth** (vải vá cư dân) | vải bạt `#A88A62` (mảng vá đổi màu theo texture) | `#B39C9E` | (1.10, 1.05, 0.90) | 0.44 | 0.16 | 0.12 | 0.06 | 12 | 0.20 |
| **Fur / DogKnight** | `#FFFFFF` (màu nằm trong texture) | `#C4A7A6` | (1.06, 1.03, 0.94) | 0.45 | 0.08 | 0.05 | 0.03 | 20 (UV) | 0.45 |
| **Enemy insects** (Seed, Spider) | `#FFFFFF` nếu có texture; màu phẳng: vỏ `#3E4A57` | `#6F7C99` | (1.02, 1.04, 1.08) | 0.48 | 0.07 | 0.06 | 0.03 | 16 (UV) | 0.25 |
| **Spider King** (boss demo) | `#FFFFFF` có texture; màu phẳng `#34404D` | `#6A7795` | (1.02, 1.04, 1.08) | 0.48 | 0.07 | 0.06 | 0.03 | 16 (UV) | 0.30 |

### Thuộc tính phụ theo họ (ngoài bảng chính)

| Họ | Thêm |
|---|---|
| Ground | `_Saturation` 0.95. Không rim. Sàn giao tranh: không decal họa tiết 4–8 px (§6) |
| Grass / Foliage | `_Saturation` 0.95; `_WindStrength` 0.04–0.08 cho bụi. Lá cỏ (GrassBlade) không viền mực |
| Stone / Wall | `_Saturation` 0.90. Tường luôn đục, không bao giờ trong suốt (§1). Mặt trên sáng hơn mặt bên nhờ ramp; texture vẽ tay thêm "mép trên sáng" theo tham chiếu Blizzard (§9.5) |
| Wood | `_Saturation` 1.0 |
| Metal | `_Saturation` 0.85; `_SpecStrength` 0.20, `_SpecSize` 0.08; `_RimColor` `#C9D3DA` (lạnh). Gỉ `#8A5A3C` vẽ trong texture |
| Cloth | `_Saturation` 1.05 |
| DogKnight | `_PaintWorld` 0; `_Saturation` 1.05 (nhân vật cao hơn môi trường một bậc, §6); `_RimColor` giữ ấm mặc định; `_RimLightMask` 0.4 để rim còn ở phía tối, tách khỏi nền |
| Enemy insects / Spider King | `_PaintWorld` 0; `_Saturation` 0.90; `_RimColor` `#9FB3C6` (lạnh: rim ấm trên quái sẽ thành điểm ấm thứ hai, vi phạm §1). Mắt / điểm cam: **material slot riêng** (SG không có mask emission) với `_EmissionColor` = `#FF5A1F` intensity +1.0 (linear > 1.1, qua ngưỡng bloom). Quái thường ≤ 2 slot, boss ≤ 3 slot (§8). Copy material vendor vào `Assets/Art/Materials/HandDrawn/`, không sửa material vendor |

**Kiểm giá trị (grayscale)**
- Sàn rêu `#5F7046` có L* ≈ 45. Mặt trên tường `#808D93` có L* ≈ 58. Chênh ≥ 10 L* là đủ tách ở grayscale.
- Quái `#3E4A57` có L* ≈ 30. Tối hơn sàn rõ nên đọc bằng silhouette.
- Hai cực sáng-tối vẫn dành cho nhân vật (mõm kem, khăn sẫm) như §5–6.

**Bù cho việc bỏ gạch bút chì**: mặt tối trông "vẽ" nhờ `_PaintStrength` làm vỡ ranh giới sáng-tối thành mép cọ, `_PaintColorVariation` tạo loang trong mảng, và sẫm mép màu nước ở pass giấy. Không thêm texture vân vào vùng tối.

---

## D. Nước và thác

Áp vào `SG_Env_Water` / `SG_Env_Waterfall` (tên thuộc tính giữ như shader cũ). Hex là giá trị nhập color picker (sRGB).

| Thuộc tính | Giá trị | Ghi chú |
|---|---|---|
| `_ShallowColor` | `#6FA39A` | teal-xanh lá dịu, L* ≈ 63, S ≈ 0.32 |
| `_DeepColor` | `#2F5763` | teal-xám xanh sâu, L* ≈ 35, họ hàng xanh đêm `#22313F` |
| `_InnerColor` | `#84B5A9` | đường viền phía trong |
| `_SwellColor` | `#3D6B72` | mảng sóng lớn |
| `_ShadowTint` | `#2A4550` | bóng đổ trên mặt nước |
| `_LineColor` (đường mép bờ, nét cọ) | `#D3E6DE`, **intensity 0 (không HDR)** | đang là HDR (1.19, 1.11, 0.96) nên bị bloom. Phải ≤ 1.0 |
| `_ContactColor` (vòng tiếp xúc) | `#DCEBE4`, intensity 0 | không HDR |
| `_ShallowAlpha` / `_DeepAlpha` | 0.72 / 0.94 | để thấy đáy ở chỗ cạn |
| Bọt (giọt, splash) | `#E3EAE2` | trắng ngả xanh xám, không trắng thuần (trắng chỉ dành cho hit flash, §4), không kem (kem là UI) |

| Thác | Giá trị |
|---|---|
| `_TopColor` | `#7CB0A8` |
| `_BottomColor` | `#3E6F76` |
| `_FoamColor` | `#E3EAE2`, intensity 0 (đang HDR, phải hạ) |
| `_StreakStrength` | 0.6 (từ 0.75; vệt ít gắt hơn) |

- Không pixel nước nào có độ bão hòa HSV > 0.55 sau grading.
- Không pixel nước nào nằm trong họ xanh dương thuần (hue 225–245°, S > 0.6).
- Nước không có viền mực: mép bờ đã có nét mực từ thành hồ (opaque) và `_LineColor`.

---

## E. Lớp mây

| Thông số | Giá trị |
|---|---|
| Màu sáng | `#F1EEE6`: trắng ấm, S ≈ 0.05. Khác kem UI `#F2E4C4` (S ≈ 0.19), nên mây không đọc thành UI |
| Màu tối (bụng mây, 2 tông) | `#C8CDD2`, chiếm ~40% mảng mây; lệch về phía ngược nắng 0.6 m trong lookup noise |
| Độ đục tối đa | **0.35** (khám phá ban ngày); không điểm nào vượt |
| Độ phủ | ~35% diện tích màn hình ngoài vùng trống có độ đục > 0.05 |
| Mềm mép | dải threshold 0.12 quanh ngưỡng noise |
| Vỡ mép nét cọ | noise nét cọ kéo dài 3:1 theo hướng trôi, 0.5 chu kỳ/m, biên độ 0.3 ngưỡng, nên mép tưa như cọ khô |
| Mặt phẳng mây | Y cố định theo khu vực = sàn gốc của khu + **8 m** (cao hơn khối cao nhất ≥ 2 m). Không bám theo độ cao người chơi để mây không trượt dọc khi leo bậc |
| Cách vẽ | Overlay không depth test (fullscreen hoặc quad lớn). Ortho nên mây không có thị sai; độ cao chỉ để neo thế giới |
| Trôi | Dùng lại `CloudShadows`: `driftSpeed` 0.7 m/s, `cloudDirection` (1, 0), globals `_CloudDirection` / `_CloudTravel`. Lớp chi tiết trôi ×1.15 để có cảm giác hai tầng |
| Liên kết bóng mây | Mảng lớn lấy `_CloudNoise` ở `_CloudScale` (60) như bóng mây, nhân với noise chi tiết ~8 m. Mây hiện gần chỗ có bóng mây (khớp lỏng, không cần chính xác) |

### Vùng trống quanh người chơi
- Tâm là giao điểm của tia camera đi qua ngực hiệp sĩ (Y + 0.5 m) với mặt phẳng mây. **Không chiếu thẳng đứng**: chiếu thẳng đứng làm lỗ lệch 8 m khỏi người chơi trên màn hình.
- **Khám phá**: trống hoàn toàn trong bán kính **3.0 m**, đục đủ ở **6.0 m** (smoothstep). Trên màn hình là elip ~360 × 250 px trống, ~720 × 500 px đến đục đủ.
- **Chiến đấu**: trong 4.0 m, ngoài 7.5 m, độ đục tối đa **0.20**. Chuyển trong 0.6 s Linear (DOTween), theo cùng tín hiệu vào/rời trận của HUD (§7).
- Mép lỗ bị noise nét cọ đẩy ±0.5 m để không thành vòng tròn compa.
- **Luật cứng**: độ đục tại vị trí màn hình của người chơi luôn = 0, kể cả trong cutscene. Mây không bao giờ phủ hiệp sĩ.

### Luật gameplay
- Mây không bao giờ dùng để che lối ẩn. Không đặt mây dày cố định theo phòng. Độ phủ luôn trôi nên mọi điểm đều quang lại trong vài giây.
- Mây ≤ 0.35 chỉ hạ tương phản, không che. Telegraph, máu, hit VFX và viền xuyên tường vẽ **sau** mây.
- Mây không có viền mực, không bloom.

### Theo vùng và giờ

| Tình huống | Màu sáng | Độ đục tối đa |
|---|---|---|
| Ngày (rừng 4500K) | `#F1EEE6` | 0.35 |
| Sáng sớm / chiều (nắng ấm) | `#F2DEC6`. Nhân `lerp(1, mainLightColor, 0.5)` | 0.30 |
| Đêm | `#7F8DA3`, max channel ≤ 0.6, không bao giờ sáng hơn nền | 0.18 |
| Gần Ngưỡng (≤ 6 m) | mờ về 0 | 0 (nghỉ là "phòng" quang) |
| Làng Mái Vá | như ngày | 0.25 |
| Đấu trường boss, trong nhà, hang | tắt | 0–0.10 |

---

## F. Ngôn ngữ VFX nét cọ

**Luật chung**
- Mọi VFX là hình phẳng 2 tông, mép cọ.
- Texture grayscale + alpha, tô bằng particle color (§8). Kênh tông mã hóa 3 mức: **1.0 = tông sáng, 0.7 = tông tối, 0.25 = viền "mực"**. Nhân với màu hạt cho ra viền sẫm cùng họ màu, không cần texture thứ hai.
- Biến mất bằng **xói mòn** (alpha threshold tăng dần theo noise cọ), không fade alpha mịn.
- Ngân sách texture: mỗi ô 128–256², gom vào `T_Vfx_Brush_A` 1024² (16 ô 256²): slash ×2, sao ×2, vệt máu ×2, bụi ×3, lá ×2, phấn ×1, nét tốc độ ×1, dự phòng ×3. BC7 (hoặc BC5 nếu shader đọc R = tông, G = alpha). Particle ≤ 2 lần đọc texture.
- Không VFX nào ngoài **cam báo, tàn ý, Ngưỡng, lửa** được vượt 1.0.
- Tên prefab snake_case theo enum `VFXName` (§8).

| Hiệu ứng | Hình | Màu | Thời gian / cỡ | Hạt |
|---|---|---|---|---|
| **Slash nhẹ** `vfx_slash_brush_light` | Lưỡi liềm theo cung kiếm; đầu dày, đuôi nhọn; đuôi tách thành 3–5 sợi cọ khô | Thân `#EDE6D6` alpha 0.85; viền mực ngoài cung 2 px (mức 0.25); không HDR | 0.12 s; dày tối đa 0.25 m (~30 px); xói từ đuôi về đầu, threshold 0.2 → 0.9 | ribbon + ≤ 6 |
| **Slash nặng / combo cuối** `vfx_slash_brush_heavy` | Như trên, dày hơn, thêm 2–3 vệt tốc độ | như trên | 0.18 s; dày 0.35 m | ≤ 12 |
| **Sao trúng đòn** `vfx_hit_ink_star` (chỉ khi trúng quái lạnh) | Sao nhọn không đều 5–7 cánh (tam giác = va chạm, §3), cánh dồn theo hướng chém, xoay ngẫu nhiên ±25°; 3–5 vệt mực tỏa ra (`#45342A`, 2 px, 0.08 s) | Lõi **`#FF5A1F` HDR intensity +1.0 đến +1.5** (qua bloom 1.1); viền mực mức 0.25 | **Giữ nguyên khung đầu suốt hitstop** (scaled time), sau đó 0.10 s co và xói; 0.6 m (~72 px), nặng/chí mạng 0.9 m | ≤ 10 |
| **Máu** `vfx_blood_dots_small` | 6–10 chấm tròn bắn rồi rơi theo trọng lực, thành decal (≤ 30, FIFO, §8) | `#8C1C22`, unlit, **không bao giờ phát sáng** (max channel ≤ 0.55) | bay 0.25–0.4 s; chấm 6–12 px (≥ 0.05 m) | ≤ 12 |
| **Hiệp sĩ trúng đòn** `vfx_hit_ink_star_player` | Sao 5 cánh chỉ có viền mực | Viền `#45342A`, ruột `#EDE6D6`; **không cam** (cam chỉ trên nền lạnh, §4); 3–5 chấm `#8C1C22` | 0.15 s; 0.5 m | ≤ 8 |
| **Bụi lăn** `vfx_dust_roll` | 4–6 cục tròn (tròn = mềm, sống) | Màu từ sàn (bảng dưới), 2 tông bằng mức 1.0 / 0.7 | 0.35 s; 0.25–0.4 m; phồng 1.0 → 1.4 rồi xói | ≤ 8 |
| **Bụi lướt** `vfx_dust_dash` | Chuỗi cục bụi dọc đường lướt, mỗi 0.04 s; thêm 2–3 vệt tốc độ cọ khô sau lưng (màu bụi, mức 0.7) | Màu sàn | cục 0.3 s, 0.2–0.3 m; vệt 0.15 s | ≤ 20 |
| **Bụi tiếp đất** `vfx_dust_land` | Vòng 6–8 cục tỏa ra 1.5 m/s, bẹt theo mặt đất (squash) | Màu sàn | 0.4 s; 0.3–0.45 m | ≤ 8 |
| **Trong nước** (lăn/lướt/đáp khi lội) | Thay bụi bằng bắn nước cùng hình | `#E3EAE2` / `#6FA39A` | như bụi tương ứng | như trên |
| **Phấn hoa rừng** `vfx_ambient_pollen` | Chấm tròn nhỏ, trôi ngang/xuống theo hướng mây 0.25 m/s + lắc sin ±0.1 m; **không bao giờ bay lên** | `#CFCB8E` alpha 0.5–0.7; không bloom | 15–25 hạt trên màn hình; 4–6 px; sống 6–10 s, vào/ra 1 s | ≤ 40 |
| **Lá rơi** `vfx_ambient_leaf` | Lá bầu 2 tông, lắc và xoay khi rơi; chỉ trong vùng dưới tán | `#5F8F4E` / `#86A65E` | 3–6 trên màn hình; 0.15 m (~18 px); rơi 0.35 m/s | ≤ 12 |

**Màu bụi theo sàn**: sàn sáng lên ~15% và giảm bão hòa ~20%. Đặt trong config theo khu vực hoặc vật liệu, không hardcode.

| Sàn | Bụi |
|---|---|
| Rêu `#5F7046` | `#8A8F6E` |
| Đất `#7A6448` | `#A08A6E` |
| Bê tông `#808D93` | `#A3ABAE` |

**Tách khỏi tàn ý**: tàn ý là đốm kem-vàng **bay lên**, bloom ~1.5. Phấn hoa phải xanh-vàng, mờ hơn, nhỏ hơn, **trôi ngang/rơi**, không bloom.

**Khi giao tranh**: phấn và lá giảm emission ×0.5. Tổng hạt môi trường ≤ 60, nằm trong trần 1500 (§8).

**Game feel**:
- Hitstop, rung camera và squash/stretch thuộc `design/quick-specs/game-feel-pass.md` (game-designer).
- Phía hình ảnh chỉ chốt: khung đầu của sao trúng đòn và hit flash trắng 1–2 frame trên quái **đứng yên cùng hitstop**. Bụi tiếp đất bẹt (squash) theo mặt sàn.

---

## G. Grading (`Global Volume Profile daynight.asset`)

Profile này là nền. `TimeOfDayGrade` (morning/afternoon) và `NightAmbience` đè lên theo weight, nên sau khi đổi nền phải kiểm lại ba volume đó (chỉ nên chứa delta nhỏ).

| Override | Hiện tại | Mục tiêu | Lý do |
|---|---|---|---|
| Color Adjustments · Saturation | +32 | **+6** | +32 là nguồn chính của nước xanh gắt và sàn xanh "nhựa"; môi trường bão hòa thấp-vừa (§6) |
| Color Adjustments · Contrast | 8 | **10** | tương phản vừa cho Khám phá (§2) |
| Color Adjustments · Post Exposure | 0 | 0 | đo lại: sàn rêu sáng ở L* ~48–52 |
| White Balance · Temperature | −10 | **+6** | rừng ~4500K, nắng xiên ấm |
| White Balance · Tint | −28 | **0** | góp phần ra màu tím. Kiểm bằng ô xám trung tính: bê tông phải đọc xám-xanh, không oải hương |
| Split Toning · Shadows | (0.50, 0.45, 0.66) tím | **`#6F7F96`** xanh lạnh nhạt | §2 "bóng xanh lạnh nhạt" |
| Split Toning · Highlights | (1, 0.95, 0.85) | **`#F4E6CC`** | nắng ấm |
| Split Toning · Balance | −15 | **−10** | |
| Bloom · Threshold | 0.95 | **1.1** | art bible §4: chỉ cam báo, tàn ý, Ngưỡng, lửa được bloom |
| Bloom · Intensity | 0.5 | **0.35** | |
| Bloom · Scatter | 0.75 | **0.6** | quầng gọn, sắc hơn |
| Vignette · Intensity | 0.22 | **0.12** khám phá / **0.18** chiến đấu | mây đã đóng khung mép; giao tranh "vignette rất nhẹ" (§2) |
| Vignette · Color | đen | **`#1B2530`** | tối lạnh thay vì đen |
| Tonemapping | Neutral | giữ Neutral | giữ hue, hợp màu vẽ |

---

## H. Phép kiểm chấp nhận

Chụp ở **đúng vị trí camera** của `before_visual_pass.png` và một cảnh giao tranh có ≥ 3 quái. Lưu vào `production/qa/evidence/`.

1. **Grayscale**:
   - Mặt trên tường và sàn kề chênh ≥ 10 L*.
   - Môi trường nằm trong L* 25–75.
   - Mõm hiệp sĩ là điểm sáng nhất ngoài UI, khăn là điểm tối nhất (tối hơn mực).
2. **Thu 25% + grayscale** (§5): vẫn phân được hiệp sĩ, quái côn trùng, vật tương tác. Nét mực không biến sàn thành nhiễu.
3. **Không gạch bút chì**: không có vân sọc nào trên tường, cỏ, sàn hay nhân vật.
4. **HDR**: bật false-color hoặc hạ bloom threshold để soi. Chỉ cam báo, tàn ý, Ngưỡng, lửa vượt 1.1. Nước, bọt, mây, slash, mõm hiệp sĩ ≤ 1.0.
5. **Nét mực**:
   - Đo trên ảnh 1080p: môi trường 1–2 px, nhân vật 2 px.
   - Không nét ở chỗ nối module tường đồng phẳng.
   - Không nét trên lá cỏ, nước, VFX, mây.
   - Quay video 2 s khi đi bộ: nét rung 8 fps, không "trượt" theo màn hình.
6. **Lối ẩn**: A/B một tường giả trước và sau lượt này. Tường giả không lộ hơn tường thật. Không có nét nào của hình học sau tường.
7. **Mây**:
   - Độ đục tại hiệp sĩ = 0 ở mọi khung.
   - Max ≤ 0.35 khi khám phá, ≤ 0.20 khi giao tranh.
   - Hướng và tốc độ khớp bóng mây trên sàn.
   - Mọi điểm quang lại trong ≤ 30 s.
8. **Nhân vật đang chạy**: không có noise hay texture "trượt" trên thân (`_PaintWorld` = 0).
9. **Mù màu**: chạy protan/deutan/tritan trên ảnh giao tranh. Telegraph cam vẫn tách khỏi sàn rêu và nước teal. Nước tách khỏi sàn bằng độ sáng.
10. **HUD**: chữ ≥ 4.5:1, thành phần đồ họa ≥ 3:1 (§7), đo ở góc có mây phủ và góc sáng nhất. Hạt giấy không chạm UI.
11. **Nước**: không pixel nào S > 0.55, không pixel xanh dương thuần (hue 225–245°, S > 0.6).
12. **Hiệu năng**: GPU thêm ≤ 1.2 ms (Frame Debugger + profiler, GTX 1060 hoặc tương đương). SetPass và batches vẫn trong trần §8. Nếu bật DepthNormals prepass thì tính vào.
13. **Ánh nhìn tổng thể**: đặt ảnh sau cạnh tham chiếu `design/art/style/style-ruins-fox-knight.webp`. Đọc như cùng một họ: mềm, ấm, mảng lớn, tàn tích phủ rêu.

---

## Câu hỏi mở (không chặn việc làm)
- Mặt nạ phân loại nét (nhân vật / môi trường / không nét): rendering layers texture hay stencil qua Render Objects? Technical-artist xác minh trên URP 17.4.
- Màu khăn hiệp sĩ (art bible §9.6 ghi khăn đỏ mận sẫm khác §5 khăn xanh navy) vẫn chưa chốt. Phép kiểm "khăn tối hơn mực" áp cho màu nào được chốt.
