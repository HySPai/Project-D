# Spec: Lượt hình ảnh "painterly" (Painterly Pass)

> **Status**: Approved direction, numbers chưa đo trên máy thật
> **Owned By**: art-director
> **Date**: 2026-12-05 (viết lại toàn bộ; thay bản "hand-drawn" 2026-12-04). Cập nhật cùng ngày: bảng màu "ấm-sống" ở §1/§3, bóng tán ở §4, post ở §5; bỏ vết ố.
> **Quyết định của người dùng (2026-12-05)**: bỏ hướng "vẽ tay" (nét mực, hạt giấy, nhiễu nét cọ). Hướng mới là **3D painterly ấm và sống**: hình khối và ánh sáng theo Death's Door (low-poly vát, gradient mềm, nắng thấp, bóng dài mềm, tilt-shift, vignette); màu theo luật art bible "Ấm là thứ còn sống; lạnh là thứ đã chết hoặc đang săn". **Chỉ lấy nguyên tắc phong cách.** Không sao chép asset, nhân vật, bố cục màn chơi hay prop đặc trưng của game đó.
> **Áp dụng cho**: URP 17.4, camera iso ortho size 4.5, pitch 30°, yaw 45°, khoảng cách mắt tới người chơi ~12 m, 1080p (~120 px/m), mốc GTX 1060.
> **Ưu tiên**: art bible (`design/art/art-bible.md`) thắng spec này nếu mâu thuẫn, **trừ** các điểm spec này ghi rõ là thay thế. Art bible đã cập nhật 2026-12-05 (ghi chú quyết định ở đầu, §4 "Màu vật liệu môi trường", §9) và khớp spec này. Màu ngữ nghĩa §4 giữ nguyên: cam báo, đỏ máu, amber, tàn ý, kem UI.

**Đã bỏ hẳn** (tắt renderer feature, không giữ "mức nhẹ"):
- Nét mực fullscreen (§A cũ) và mọi outline.
- Pass giấy: hạt giấy, nhuộm giấy, sẫm mép màu nước kiểu Sobel (§B cũ).
- Lớp mây bay giữa camera và mặt đất (§E cũ, `CloudLayer` / `SG_Env_CloudLayer`). Bóng tán/mây trên mặt đất **giữ lại** (mục 4).
- Gạch bút chì. Nhiễu nét cọ lấm tấm (`_PaintStrength`, `_PaintColorVariation` = 0).
- **Vết ố màu nước** (người dùng bỏ 2026-12-05: mảng tối đọc thành bẩn/đốm đen trên map). `_StainCoverage` = 0 trên mọi họ vật liệu; tính năng `HD_Stain` trong shader còn nhưng không dùng.
- Hạt trên mặt sàn: SSAO tắt, không noise.

Cảm giác painterly đến từ bốn lớp, theo thứ tự quan trọng:
1. Nắng thấp ấm, bóng đổ dài mềm, mặt tối được tô màu ambient teal-lục (mục 2).
2. Khối low-poly vát cạnh, chuyển sáng-tối mềm dạng gradient; màu vật liệu ấm-sống (mục 3).
3. Đốm nắng qua tán lá trôi chậm trên mặt đất (mục 4).
4. Post: tilt-shift, vignette, grade highlight kem ấm + bóng teal-lục, sương ở vùng sâu, bloom chỉ trên nguồn sáng (mục 5).

---

## 1. Art bible ba dòng

1. **Phong cách**: tàn tích của người (bê tông, đường ray, toa tàu, máy gỉ, cáp Mạch Ngầm) bị cây cỏ chiếm lại; khối đơn giản, vát cạnh, tô bằng gradient mềm; không viền, không vân, không vết ố. Chi tiết nằm ở hình khối lớn và ánh sáng.
2. **Bảng màu**: ấm là sống, lạnh là chết hoặc đang săn. Bê tông và máy lạnh, bão hòa thấp; rêu, gỗ, vải, đất ấm và bão hòa hơn; nhân vật sống ấm nhất; côn trùng lạnh với đúng một điểm cam.
3. **Ánh sáng và mood**: nắng thấp ấm lốm đốm qua tán, bóng dài mềm teal-lục. Thế giới đã già nhưng đang hồi sinh (Mẫu Địa); tông kể chuyện luôn ấm.

### Bảng màu có tên (2026-12-05, ấm-sống)

Hex là màu nhập color picker (sRGB). L* là độ sáng CIELAB của chính màu đó (ước tính từ hex, chưa qua ánh sáng và grade).

| # | Tên | Hex | L* | Vai trò |
|---|---|---|---|---|
| P1 | Bê tông lạnh | `#8A9395` | ~60 | Tường, bệ, đá nghỉ |
| P2 | Bê tông sẫm | `#7C8587` | ~55 | Bậc |
| P3 | Rêu lá | `#7C9450` | ~58 | Mặt cỏ, rêu |
| P4 | Rêu lá tán | `#6B8A48` | ~54 | Tán lá, bụi |
| P5 | Đất | `#7E6B50` | ~46 | Lối đất |
| P6 | Gỉ sét | `#8A5F45` | ~44 | Kim loại, máy cũ, gai |
| P7 | Gỗ sống | `#8E6A44` | ~48 | Gỗ người sống dùng: khúc gỗ, làng |
| P8 | Vải vá | `#A8875E` | ~58 | Vải |
| A1 | Bóng teal-lục | `#4F6E68` | | Split toning shadow (màu đích của dải tối) |
| A2 | Teal sâu | `#25332F` | 20 | Hố, vực, vignette, đáy cảnh |
| A3 | Sương ô liu-teal | `#6A7A72` | 49 | Fog, haze vùng sâu và xa |

**Rủi ro giá trị (cần đo trên ảnh render):** bê tông `#8A9395` (~60) và mặt cỏ `#7C9450` (~58) gần như cùng độ sáng, chỉ tách nhau bằng hue. Phép kiểm grayscale 1 ở mục 8 (mặt trên tường vs sàn kề ≥ 12 L*) có thể trượt khi mặt trên tường giáp mặt cỏ cùng được nắng. Nếu trượt, người dùng chọn cách sửa (hạ sáng mặt cỏ, nâng sáng mặt trên bê tông, hoặc chấp nhận tách bằng bóng đổ của tường).

**Điểm nhấn** (tổng ≤ 3% pixel khung hình khi khám phá):

| Tên | Hex | Luật |
|---|---|---|
| Đỏ hoa / nấm | `#B23A2E` | Không HDR. Cụm nhỏ, hình tròn, đứng yên. Không trải thành mảng lớn trên sàn giao tranh (tránh lẫn telegraph với người mù màu) |
| Đỏ máu sẫm | `#8C1C22` | Art bible §4. Không bao giờ phát sáng, max channel ≤ 0.55 |
| Amber đèn / lửa | `#E9A23B` (HDR +0.5 đến +1.0) | Đèn lồng, lửa trại, Ngưỡng. Bloom mềm |
| Tàn ý (hồn) | kem-vàng `#F2E4C4` (HDR, bloom ~1.5) | Đốm bay lên |
| Cam báo | `#FF5A1F` (HDR +1.0 đến +1.5) | Mắt quái, đòn sắp tới. Điểm cảnh báo HDR duy nhất |

---

## 2. Ánh sáng

### Mặt trời (Directional Light, giờ "ngày" chuẩn)

| Thông số | Giá trị | Ghi chú |
|---|---|---|
| Màu | `#FFE6C4` | ấm, không cam |
| Intensity | **1.0** | Xem lưu ý shader bên dưới |
| Độ cao (rotation X) | **30°** (khoảng cho phép 25–35°) | Bóng dài ~1.7 lần chiều cao vật |
| Hướng (rotation Y) | **yaw camera + 105°** (camera 45° thì Y = 150°) | Nắng đến từ trái, hơi trên, của màn hình; bóng đổ sang phải, hơi xuống. Mặt trái nhìn thấy được chiếu sáng, mặt phải trong bóng, nên hai mặt tường kề nhau luôn tách giá trị |
| Shadow type | Soft, Strength 1.0 | |
| URP shadow | Distance 30 m, 2 cascade, resolution 2048, Depth Bias 1, Normal Bias 0.6, Soft Shadows Medium | Mép bóng đổ trên sàn rộng 2–4 px ở 1080p: rõ, không nhòe |

**Lưu ý shader (bắt buộc đọc)**: `HD_Lighting` dùng `saturate(lightColor)`, nên intensity > 1 chỉ làm kênh bị cắt và **mất màu ấm**. Giữ `color × intensity` có max channel ≤ 1.0. Muốn nắng "mạnh" hơn thì tăng tương phản bằng `_ShadowColor` tối hơn, không tăng intensity. `_LightInfluence` = 1.0 trên mọi preset.

**Yêu cầu shader R1 (technical-artist)**: hiện `lightTint` nhân lên cả phần bóng của ramp, nên bóng bị nhuộm nắng và ngả lục-nâu. Màu nắng chỉ được áp cho phần sáng (theo hệ số `t1` của ramp). Phần bóng chỉ nhận `_ShadowColor` + ambient. Thiếu R1 thì bóng không bao giờ ra teal.

### Ambient (Environment Lighting = Gradient)

| Kênh | Hex | Vai trò |
|---|---|---|
| Sky | `#8FA5A6` | teal-xám nhạt, tô mặt trên và mặt tối hướng trời |
| Equator | `#6F7B66` | rêu ô liu, tô mặt đứng |
| Ground | `#3B4740` | rêu tối, tô mặt úp |
| Intensity Multiplier | 1.0 | Độ mạnh từng vật liệu chỉnh qua `_AmbientStrength` |

Luật: mặt tối không bao giờ là xám chết. Mọi mẫu bóng đổ trên sàn/đá phải có hue 140–190° và HSV S ≥ 0.10 (mục 7).

### Fog

| Thông số | Giá trị |
|---|---|
| Mode | Linear |
| Màu | `#6A7A72` (P8) |
| Start / End | **14 m / 44 m** (khoảng cách tính từ camera) |

Hình học camera dùng cho mọi số theo khoảng cách (fog và DOF): điểm trên sàn ở phân số chiều cao màn hình `f` (0 = đáy, 1 = đỉnh) có độ sâu `d = 12 + 1.732 × 9 × (f − 0.5)` m. Đáy khung ≈ 4.2 m, người chơi 12 m, f = 0.75 ≈ 15.9 m, đỉnh khung ≈ 19.8 m. Vật thấp hơn sàn 1 m thì sâu thêm 0.5 m.

Mục tiêu đo (thắng con số Start/End nếu lệch): sương tại người chơi 0%; sàn ở đỉnh khung 12–22%; đáy hố sâu 8 m ở nửa trên khung 30–40%. **Cần xác minh trên URP 17.4**: fog tuyến tính với camera ortho có thể tính theo z clip thay vì khoảng cách mắt. Nếu lệch, chỉnh Start/End theo mục tiêu đo, hoặc technical-artist làm fog trong `HD_Lit` theo linear eye depth.

### SSAO (Renderer Feature)

> **Trạng thái 2026-12-05: TẮT** (người dùng yêu cầu bỏ hạt trên mặt sàn; SSAO là nguồn hạt chính). Bảng dưới chỉ là cấu hình để thử lại khi tìm được cách không hạt.

| Thông số | Giá trị |
|---|---|
| Method | Interleaved Gradient Noise |
| Intensity | 0.7 |
| Radius | 0.30 m |
| Falloff Distance | 40 m |
| Direct Lighting Strength | 0.20 |
| Quality | Medium sample, Downsample bật, Blur Bilateral (mềm, hợp painterly) |
| After Opaque | Tắt khi đã làm R2; bật làm phương án tạm, khi đó Intensity hạ còn **0.45** |

**Yêu cầu shader R2**: `SG_Lit_HandDrawn` là custom lighting nên không tự nhận SSAO. `HD_Lighting` phải đọc AO và kéo màu về `albedo × _ShadowColor` (AO có màu teal), không nhân về đen. Áp lên ambient và phần sáng với hệ số Direct Lighting Strength. Ngân sách SSAO ≤ 0.7 ms.

---

## 3. Preset `SG_Lit_HandDrawn` theo họ vật liệu

**Luật chung**
- Hex là giá trị nhập color picker (sRGB). Hệ số nhân sRGB xấp xỉ hệ số nhân cảm nhận: `_ShadowColor` `#567C8A` nghĩa là bóng ≈ 34–54% độ sáng mặt sáng theo từng kênh, trước khi cộng ambient.
- `_MidColor` (1, 1, 1). `_HighlightThreshold` 0.82. `_HighlightColor` (HDR) = (1.06, 1.02, 0.92) cho môi trường, (1.04, 1.02, 0.96) cho nhân vật. `_LightInfluence` 1.0. `_ShadowReceive` 1.0.
- **Gradient mềm**: `_Softness` 0.30–0.45. Với `_ShadowThreshold` 0.45 và `_Softness` 0.32, mặt trái tường (wrapped ≈ 0.72) đạt ~98% sáng, mặt phải (≈ 0.13) ở bóng hoàn toàn, mặt vát ở giữa ra gradient. Không dùng `_Softness` < 0.25 (ra dải toon cứng).
- **Hết lấm tấm**: `_PaintStrength` = 0 và `_PaintColorVariation` = 0 trên mọi material. Nhân vật và quái skinned bắt buộc `_PaintWorld` = 0.
- **Không vết ố**: `_StainCoverage` = 0 trên mọi họ (tính năng shader còn, không dùng).
- **Trần sáng**: dưới nắng chuẩn, màu cuối mọi vật liệu không phát sáng có max(r,g,b) ≤ 1.0. Mõm kem hiệp sĩ là chỗ dễ vượt nhất. Nếu vượt thì hạ `_HighlightStrength` trước, rồi `_AmbientStrength`.
- Không có thuộc tính `_Hatch*`, không có bất kỳ thuộc tính viền nào.

### Bảng ánh sáng (2026-12-05, ấm-sống)

`_BaseColor`, `_ShadowColor`, `_Saturation`, `_HighlightStrength` và `_RimStrength` của nhân vật/quái là giá trị đang áp trong Unity. Các cột còn lại giữ từ bản trước. `_PaintStrength` = 0 và `_StainCoverage` = 0 trên mọi dòng nên không còn cột riêng.

| Họ | Dùng cho | `_BaseColor` | `_ShadowColor` | `_Saturation` | `_ShadowThreshold` | `_Softness` | `_HighlightStrength` | `_AmbientStrength` | `_RimStrength` |
|---|---|---|---|---|---|---|---|---|---|
| **Bê tông lạnh** | tường, bệ, đá nghỉ, bậc | `#B4BAB8`; bậc `#A2A9A8` | `#6A868A` | 0.80 | 0.45 | 0.32 | 0.25 | 0.45 | 0.00 |
| **Rêu lá (mặt)** | mặt cỏ trên khối Ground, rêu | `#7C9450` | `#5E8476` | 1.0 | 0.45 | 0.40 | 0.15 | 0.45 | 0.00 |
| **Rêu lá (tán)** | tán lá, bụi, cỏ instanced | `#6B8A48` | `#5E8476` | 1.0 | 0.42 | 0.45 | 0.25 | 0.45 | 0.10 |
| **Đất** | lối đất | `#7E6B50` | `#567C8A` | 0.9 | 0.45 | 0.40 | 0.15 | 0.35 | 0.00 |
| **Gỉ sét** | kim loại, máy cũ, gai | `#8A5F45` | `#55606A` | 0.85 | 0.48 | 0.30 | 0.35 | 0.30 | 0.15 |
| **Gỗ** | gỗ người sống dùng: khúc gỗ, làng | `#8E6A44` | `#7A6A66` | 0.95 | 0.45 | 0.35 | 0.20 | 0.35 | 0.05 |
| **Vải vá** | vải | `#A8875E` (mảng vá theo texture) | `#7E7A74` | 1.0 | 0.45 | 0.40 | 0.20 | 0.35 | 0.10 |
| **Fur / DogKnight** | hiệp sĩ chó | `#FFFFFF` (màu trong texture) | `#9A8076` (ấm) | 1.05 | 0.45 | 0.40 | 0.30 | 0.30 | 0.40 |
| **Enemy insects** | côn trùng | `#FFFFFF` nếu có texture; vỏ màu phẳng `#3D474F` | `#4E5F72` | 0.80 | 0.48 | 0.32 | 0.20 | 0.30 | 0.15 |
| **Spider King** | Vua Nhện | `#FFFFFF` có texture; màu phẳng `#333D45` | `#4A5A6E` | 0.80 | 0.48 | 0.32 | 0.20 | 0.25 | 0.15 |

Thuộc tính phụ:
- Gỉ sét: `_SpecStrength` 0.15, `_SpecSize` 0.08, `_RimColor` `#B9C4C6`.
- DogKnight: `_PaintWorld` 0; `_RimColor` `#FFD9A0` (ấm); `_RimLightMask` 0.4 (rim còn ở phía tối để tách khỏi nền).
- Enemy / Spider King: `_PaintWorld` 0; `_RimColor` `#A8C0D0` (lạnh). Mắt/điểm cam là material slot riêng, `_EmissionColor` `#FF5A1F` HDR +1.0; đây là điểm ấm duy nhất trên côn trùng. Quái thường ≤ 2 slot, boss ≤ 3 slot. Copy material vendor vào `Assets/Art/Materials/HandDrawn/`, không sửa bản gốc.
- Rêu lá (tán): `_WindStrength` 0.04–0.08 cho bụi.
- Hoa/nấm đỏ: dùng preset Rêu lá (tán), `_BaseColor` `#B23A2E`, `_Saturation` 1.0.

### Vết ố: TẮT (2026-12-05)

Người dùng bỏ vết ố vì mảng tối đọc thành bẩn/đốm đen trên map. `_StainCoverage` = 0 trên **mọi** họ vật liệu. Hàm `HD_Stain` và các thuộc tính `_Stain*` còn trong shader nhưng không dùng; không đặt lại giá trị nào khác 0 khi chưa có quyết định mới của người dùng. Không dùng decal vết ố thay thế.

**Kiểm giá trị (grayscale)**
- Mặt trên bê tông `#8A9395` (~60 L*) và mặt cỏ `#7C9450` (~58 L*): chênh ~2 L*, **dưới ngưỡng 12**. Đo trên ảnh render; xem "Rủi ro giá trị" ở mục 1.
- Bê tông (~60) và lối đất `#7E6B50` (~46): chênh ~14 L*. Đạt.
- Quái `#3D474F` (L* ~30): tối hơn sàn rõ, đọc bằng silhouette.
- Hai cực sáng-tối vẫn thuộc về nhân vật: mõm kem sáng nhất, khăn tối nhất (art bible §5–6).

---

## 4. Bóng mây / tán lá trên mặt đất (`CloudShadows`)

**Rừng và hub dùng đốm nắng qua tán lá thay cho bóng mây** (2026-12-05). Mục tiêu là nắng lốm đốm, mảng nhỏ, trôi rất chậm như tán lá khẽ đưa: tạo nhịp sáng-tối và cảm giác "rừng sống", **không** cạnh tranh với bóng đổ.

| Mục tiêu đo | Giá trị |
|---|---|
| Độ tối trong mảng | 8–14 L* (bóng đổ ≥ 18 L*) |
| Mép | mềm nhưng đọc được là đốm (edge band 0.06) |
| Cỡ mảng | mảng chính ~5 m, đốm phụ ~2 m |
| Tốc độ trôi | 0.15 m/s |

| Trường `CloudShadows` | Giá trị (2026-12-05) |
|---|---|
| `primaryCellSize` | **5** m |
| `secondaryCellSize` | **2** m |
| `coverage` (ngưỡng) | **0.55** |
| `shadowStrength` | **0.45** (trừ vào `shadowTerm`; 1.0 sẽ bằng bóng đổ) |
| `edgeBand` | **0.06** |
| `driftSpeed` | **0.15** m/s |
| `evolveSpeed` | **0.05** |
| `breakupAmplitude` | 0 |
| `secondaryWeight`, `breathAmplitude` | giữ 0.5 / 0.10 |

Luật: bóng tán không dùng để che lối ẩn và không phủ cố định theo phòng. Mọi điểm quang lại trong ≤ 40 s (mảng 5 m trôi 0.15 m/s ≈ 33 s, cộng `evolveSpeed`). Đêm: `shadowStrength` × 0.4 (mặt trăng yếu nên mảng mờ đi). Nước nhận cùng bóng tán (đã có trong `HD_Water`). Vùng không có tán (tàn tích trống, đấu trường) có thể dùng lại bộ số bóng mây cũ: cell 10/4 m, drift 0.35 m/s; chưa áp.

---

## 5. Post: `Global Volume Profile daynight.asset`

Profile này là nền. `TimeOfDayGrade` (morning/afternoon) và `NightAmbience` chỉ chứa delta trong giới hạn của bảng cuối mục.

| Override | Hiện tại | Mục tiêu | Lý do |
|---|---|---|---|
| Tonemapping · Mode | Neutral | **Neutral** | Giữ hue, roll-off êm. ACES đẩy bão hòa và cam hóa vùng sáng |
| Color Adjustments · Post Exposure | 0 | **+0.15** | Ở 0 khung hình tối và bẩn hơn tham chiếu |
| Color Adjustments · Contrast | 10 | **+14** | Nắng thấp, bóng rõ |
| Color Adjustments · Saturation | +6 | **−6** (trước đó −12) | Ấm-sống: material đã phân tầng 0.80 (chết/lạnh) đến 1.05 (sống), post chỉ hạ nhẹ |
| Color Adjustments · Color Filter | trắng | trắng | |
| White Balance · Temperature | +6 | **+4** | Nắng đã mang màu ấm; tránh cam hóa đá be |
| White Balance · Tint | 0 | **+4** (về phía lục) | Bản trước ghi nhận Tint âm ra tím. Phép thử: đá xám trung tính phải ngả ô liu, không oải hương. Sai chiều thì đổi dấu |
| Split Toning · Shadows | `#6F7F96` | **`#4F6E68`** teal-lục | Bóng teal-lục |
| Split Toning · Highlights | `#F4E6CC` | **`#EBD6A8`** kem ấm | Nắng ấm trên phần sáng |
| Split Toning · Balance | −10 | **−15** | Kéo nhiều dải tối vào teal |
| Vignette · Color | `#1B2530` | **`#121A17`** teal rất tối (không đen thuần) | |
| Vignette · Intensity | 0.12 | **0.32** khám phá / **0.26** chiến đấu | Vignette tối mạnh. **Thay** art bible §2 "vignette rất nhẹ" khi giao tranh, có giới hạn đo ở mục 7 |
| Vignette · Smoothness | 0.2 (không override) | **0.45** (bật override) | Mép tối mềm, rộng |
| Vignette · Rounded | tắt | tắt | Khung 16:9 tối ở góc nhiều hơn cạnh |
| Bloom · Threshold | 1.1 | **1.1** | Chỉ đèn, lửa, tàn ý, cam báo |
| Bloom · Intensity | 0.35 | **0.30** | |
| Bloom · Scatter | 0.6 | **0.65** | Quầng mềm hơn |
| Depth of Field · Mode | (chưa có) | **Gaussian** | |
| DOF · Start | — | **14 m** | Khoảng cách mắt tới người chơi đo được ~10.5 m; d + 3.5 |
| DOF · End | — | **19 m** | d + 8.5 |
| DOF · Max Radius | — | **1.0** | |
| DOF · High Quality Sampling | — | bật | Ngân sách ≤ 0.4 ms |
| Film Grain, Chromatic Aberration, Lens Distortion, Motion Blur | — | **tắt** | Thay cho hạt giấy cũ: không có nhiễu nào |
| SSAO (renderer feature) | bật | **tắt** | Nguồn hạt chính trên mặt sàn |

**Lưu ý volume theo giờ:** Sáng/Chiều/Đêm lưu giá trị tuyệt đối (xem Ghi chú triển khai). Saturation của chúng (−16 / −8 / −26) tính từ nền −12 cũ; với nền −6 cần tính lại thành −10 / −2 / −20 nếu muốn giữ cùng delta.

**Tilt-shift**
- Gaussian chỉ làm mờ phần xa, tức **phần trên khung**. Người chơi (~10.5 m) và mọi thứ trong ~3.5 m về phía bắc (≤ 14 m) sắc nét.
- Công thức để chỉnh khi khoảng cách camera khác 12 m: Start = d_player + 3.5 m, End = d_player + 8.5 m.
- **Phần dưới khung** (gần camera) Gaussian không làm mờ. Phương án giai đoạn 2, không chặn: pass tilt-shift theo screen-Y do technical-artist làm. Mờ = 0 tại f ≥ 0.18, tăng tới 0.6 × bán kính tối đa tại f = 0. Blur tách 2 pass, ≤ 0.3 ms. Phần dưới mờ ít hơn phần trên vì quái tiếp cận từ phía nam phải đọc được.
- **Cần xác minh trên URP 17.4**: Gaussian DOF có phản hồi đúng với camera ortho không. Nếu không, dùng pass tilt-shift theo screen-Y cho cả trên và dưới. Mép trên: mờ bắt đầu ở f = 0.72, đạt 86% tại f = 1.0.
- Chiến đấu: Start +1.5 m (15.5 m) để quái cách 5 m về phía bắc vẫn sắc.

### Giới hạn delta cho các volume theo giờ

Giá trị là chênh lệch so với nền. "Gợi ý" là điểm khởi đầu; không vượt "Max |Δ|".

| Override | Max \|Δ\| | Sáng (gợi ý) | Chiều (gợi ý) | Đêm (gợi ý) |
|---|---|---|---|---|
| Post Exposure | 0.3 (đêm 0.7) | +0.1 | 0 | −0.6 |
| Contrast | 6 | −4 | +4 | −2 |
| Saturation | 8 (đêm 15) | −4 | +4 | −14 |
| WB Temperature | 10 (đêm 15) | +6 | +10 | −14 |
| WB Tint | 4 | 0 | 0 | −2 |
| Split Toning Shadows | thay màu được, giữ hue 160–210° | `#55706A` | `#4F6A60` | `#3A4D5A` |
| Vignette Intensity | 0.08 | 0 | +0.03 | +0.08 (0.40) |
| Bloom Intensity | 0.15 | 0 | 0 | +0.15 (đèn lồng nổi lên) |
| Depth of Field | **không override** | | | |
| Tonemapping, Bloom Threshold | **không override** | | | |

Mặt trời và ambient theo giờ (`DayNight`): sáng `#FFD9AE` 22°; chiều `#FFD2A0` 26°; đêm trăng `#9FB2C4` intensity 0.45, 40°. Ambient đêm: sky `#3A4A55`, equator `#2C3833`, ground `#1A221F`. Fog đêm `#2E3B3A`.

---

## 6. VFX (ghi chú ngắn, làm lại sau)

- Hướng mới: hình **trắng/kem sạch, mép mềm**, ít chi tiết. Bỏ 2 tông + "viền mực" mức 0.25 và xói mòn nét cọ của bản trước. Fade alpha mịn được phép.
- Slash: `#F2F0E8`, không HDR, 0.12–0.18 s. Bụi: màu sàn sáng lên ~15%, giảm bão hòa ~20%, đặt trong config (rêu `#8C9278`, đất `#A0937A`, đá `#B4AF98`).
- Giữ nguyên luật màu gameplay: cam báo HDR chỉ cho telegraph/mắt; máu `#8C1C22` không bao giờ phát sáng; tàn ý bay lên, bloom ~1.5; phấn hoa trôi ngang/rơi, không bloom.
- Ngân sách hạt, khung đầu đứng yên cùng hitstop, hit flash trắng 1–2 frame: giữ như cũ. Spec VFX đầy đủ viết lại ở `design/art/vfx-recipes.md` trong một lượt riêng.

---

## 7. Nước và thác

Áp vào `SG_Env_Water` / `SG_Env_Waterfall` (giữ tên thuộc tính). Hex sRGB. Màu đổi sang teal-lục trầm của bảng mới.

| Thuộc tính | Giá trị | Ghi chú |
|---|---|---|
| `_ShallowColor` | `#6F8F84` | teal-lục trầm, L* ≈ 56 |
| `_DeepColor` | `#2E4846` | gần P6/P7, L* ≈ 28 |
| `_InnerColor` | `#8AA597` | đường viền phía trong |
| `_SwellColor` | `#3E5B57` | mảng sóng lớn |
| `_ShadowTint` | `#26393A` | bóng đổ trên mặt nước |
| `_LineColor` | `#C9D6C8`, **intensity 0** | Không HDR, không bloom |
| `_ContactColor` | `#D2DDD0`, intensity 0 | |
| `_ShallowAlpha` / `_DeepAlpha` | 0.72 / 0.94 | thấy đáy ở chỗ cạn |
| Bọt (giọt, splash) | `#D9DFD3` | không trắng thuần (trắng là hit flash), không kem (kem là UI) |

| Thác | Giá trị |
|---|---|
| `_TopColor` | `#7E9C90` |
| `_BottomColor` | `#3B5753` |
| `_FoamColor` | `#D9DFD3`, intensity 0 |
| `_StreakStrength` | 0.5 |

Luật gameplay (giữ):
- Nước luôn tách khỏi sàn bằng **độ sáng**, không chỉ bằng hue (mù màu).
- Mặt nước, bọt, đường mép ≤ 1.0, không bloom.
- Sau grading: không pixel nước nào có HSV S > 0.40. Hue nằm trong 150–190°. Không pixel xanh dương thuần (hue 200–245°, S > 0.35).

---

## Thứ tự render (đơn giản hóa)

| # | Bước | Ghi chú |
|---|---|---|
| 1 | Opaque (`SG_Lit_HandDrawn`, cỏ...) | ghi depth |
| 2 | SSAO | **tắt** (2026-12-05); R2 còn trong shader |
| 3 | Transparent môi trường: nước, thác, decal | |
| 4 | VFX chiến đấu + viền xuyên tường | Viền xuyên tường giữ dạng mảng phẳng (kem cho hiệp sĩ, cam đục không HDR cho quái); cấm kỹ thuật làm lộ hình học sau tường |
| 5 | Post: DOF → Bloom → Grading → Vignette | |
| 6 | UI overlay và dấu "!" | không bị DOF, vignette, grading tác động |

**Ngân sách GPU** (GTX 1060, 1080p): bỏ mực + giấy + lớp mây trả lại ~1.2 ms. Phần mới: DOF ≤ 0.4 ms. SSAO tắt và vết ố tắt (coverage 0) nên không tốn; nếu bật lại thì SSAO ≤ 0.7 ms, vết ố ≤ 0.15 ms ALU. Trần tổng ≤ 1.25 ms, tức không đắt hơn bản trước.

---

## 8. Phép kiểm chấp nhận

Chụp ở **đúng vị trí camera** của `before_visual_pass.png`, một cảnh hub có tường + hồ + lửa trại, và một cảnh giao tranh có ≥ 3 quái. Lưu vào `production/qa/evidence/painterly-pass/`.

1. **Grayscale**:
   - Mặt trên tường và sàn kề chênh ≥ 12 L* (rủi ro với bê tông cạnh mặt cỏ, xem mục 1).
   - Bóng đổ trên sàn tối hơn sàn sáng kề ≥ 18 L*.
   - Môi trường trong L* 18–72. Mõm hiệp sĩ sáng nhất ngoài UI và nguồn sáng; khăn tối nhất trên nhân vật.
2. **Màu bóng**: 5 mẫu bóng đổ trên sàn/đá có hue 140–190° và HSV S 0.10–0.35. Không mẫu nào S < 0.08 (xám chết). Thiếu R1 thì phép này sẽ trượt.
3. **Độ bão hòa**: ngưỡng cũ (≥ 90% pixel môi trường có HSV S ≤ 0.35) thuộc bản trầm màu và sẽ trượt với bảng ấm-sống (mặt cỏ `#7C9450` đã có S ≈ 0.46 trước grade). **Cần đặt lại sau khi đo**; giữ phần cứng: bê tông và máy có S thấp hơn rêu, gỗ, vải; pixel S > 0.6 chỉ thuộc hoa/nấm, máu, đèn, lửa, cam báo.
4. **Không viền, không nhiễu**: 0 nét viền. Trên mảng 64 × 64 px tường sáng, RMS chênh giữa ảnh và bản blur 8 px ≤ 1.0 L* (không lấm tấm).
5. **Bóng tán**: tối 8–14 L* (nhạt hơn bóng đổ); mảng chính ~5 m, đốm ~2 m; trôi ~0.15 m/s; mọi điểm quang lại ≤ 40 s.
6. **Tilt-shift**: người chơi và quái trong bán kính 4 m (khám phá) / 5 m (chiến đấu) sắc nét. 15% trên cùng của khung mờ rõ. UI không bị mờ.
7. **Vignette**: góc khung tối 35–50% độ sáng. Trên vòng 4 m quanh người chơi tối ≤ 8%. Telegraph cam ở mép vùng giao tranh vẫn đạt tương phản ≥ 3:1 với sàn.
8. **Fog**: tại người chơi 0%; sàn ở đỉnh khung 12–22%.
9. **HDR**: soi bằng false-color hoặc hạ bloom threshold. Chỉ cam báo, tàn ý, amber đèn/lửa/Ngưỡng vượt 1.1. Nước, bọt, slash, mõm hiệp sĩ, hoa đỏ ≤ 1.0.
10. **Lối ẩn**: A/B một tường giả. Màu, bóng và bóng tán liền mạch qua ranh giới tường giả; không lộ hơn tường thật.
11. **Nhân vật đang chạy**: không có noise trên thân, không gì trượt (`_PaintWorld` 0).
12. **Mù màu**: protan/deutan/tritan trên ảnh giao tranh. Telegraph cam tách khỏi sàn rêu, hoa đỏ và nước. Nước tách sàn bằng độ sáng.
13. **HUD**: chữ ≥ 4.5:1, đồ họa ≥ 3:1, đo ở góc đã chịu vignette mạnh nhất (đêm 0.40).
14. **Nước**: S ≤ 0.40, hue 150–190°, không xanh dương thuần.
15. **Hiệu năng**: tổng pass mới ≤ 1.25 ms GPU (Frame Debugger + profiler). SetPass và batches trong trần art bible §8.
16. **Ánh nhìn tổng thể**: đặt cạnh các khung tham chiếu người dùng cung cấp. Đọc như cùng họ phong cách về hình và sáng: khối vát đơn giản, nắng thấp ấm, bóng dài mềm, tilt-shift, vignette. Màu ấm và sống hơn tham chiếu (art bible §1). **Phép thử không sao chép**: không có prop, nhân vật, bố cục phòng hay biểu tượng nào nhận ra được là của game tham chiếu.
17. **Không vết ố**: không material nào có `_StainCoverage` khác 0; không mảng tối dạng đốm/bẩn trên sàn hay tường.

---

## Câu hỏi mở (không chặn việc làm)

- R1/R2/R3 là thay đổi trong `HD_Lit.hlsl` / `SG_Lit_HandDrawn` (technical-artist). Có thể làm lần lượt. R1 cần trước khi chỉnh số bóng.
- Gaussian DOF và fog tuyến tính với camera ortho trên URP 17.4: cần technical-artist xác minh. Có phương án dự phòng screen-Y ở mục 2 và 5.
- Màu khăn hiệp sĩ (art bible §9.6 đỏ mận sẫm, §5 xanh navy) vẫn chưa chốt. Phép kiểm "khăn tối nhất trên nhân vật" áp cho màu được chốt.
- Tên file vẫn là `hand-drawn-visual-pass.md` để không gãy liên kết. Có thể đổi thành `painterly-visual-pass.md` khi cập nhật các tham chiếu (art bible dòng 8, `HD_Cloud.hlsl`).

---

## Ghi chú triển khai (2026-12-05)

> **Lịch sử.** Các ghi chú dưới là bản triển khai đầu. Từ cập nhật cùng ngày, §1 (bảng màu) và §3 (preset vật liệu) giữ giá trị "ấm-sống" 2026-12-05; §4 bóng tán và §5 post cũng đã cập nhật. Vết ố nay tắt trên mọi material, nên các dòng về vết ố bên dưới chỉ còn giá trị lịch sử.

Các chỗ bản triển khai đầu tiên khác số trong spec, kèm lý do:

- **Exposure:** Global `+0.15`; Sáng `+0.25`; Chiều `+0.15`. Spec ghi 0 / +0.1 / 0, nhưng ở 0 khung hình tối và bẩn hơn tham chiếu.
- **White Balance tint:** để 0. Chưa xác minh dấu của tint trong URP 17.4; tông lục hiện lấy từ Split Toning.
- **DOF Gaussian:** start 14 m, end 19 m. Khoảng cách mắt camera tới người chơi đo được khoảng 10.5 m, nên d + 3.5 và d + 8.5 cho ra 14 và 19.
- **Volume theo giờ:** URP không cộng dồn override mà thay giá trị của Volume nền theo trọng số. Vì vậy Morning/Afternoon/Night lưu giá trị tuyệt đối = nền + Δ:
  - Sáng: contrast 10, saturation −16, temp 10
  - Chiều: contrast 18, saturation −8, temp 14
  - Đêm: exposure −0.6, contrast 12, saturation −26, temp −10, vignette 0.40, bloom 0.45
- **Vết ố:**
  - Tường (`M_WR_Stone`, `M_Paint_Stone`, `Platform material`) dùng coverage 0.35 thay vì 0.45.
  - Mặt sàn cỏ (`M_WR_Grass`, `Grass material`) là mặt trên của khối Ground nên nhận preset vết ố Ground.
  - `_StainColor` là hệ số nhân sRGB; shader tự chuyển sang linear qua `HD_STAIN_GAMMA` 2.2.
- **Bóng đổ URP:** giữ 35 m / 1 cascade như quyết định ngày 2026-11-07, vì mép trên khung hình cách camera khoảng 26 m. Chưa đổi sang 30 m / 2 cascade.
- **Ambient:** `DayNightCycle` chạy chế độ Trilight. Sky lấy từ gradient ngày; equator và ground nhân theo `ambientEquatorTint` (0.776, 0.745, 0.614) và `ambientGroundTint` (0.413, 0.430, 0.386).
- **Sương:** chạy chế độ Linear (`TimeOfDayGrade`), start 14 m, end 44 m.
- **Quỹ đạo nắng:** `orbitAxisY` 102 với tilt 40. Lúc 9 giờ nắng ở elevation 33°, yaw 135°; lúc 10 giờ ở 42° và 150°.
- **Bóng mây:** coverage giữ 0.6, chưa đo % sàn bị phủ.
- **R1 / R2 / R3:** đã có trong `HD_Lit.hlsl`, gồm sun tint chỉ ở phía sáng, SSAO kéo về `albedo × _ShadowColor` và `HD_Stain`. SSAO dùng Interleaved Gradient, intensity 0.7, radius 0.3, falloff 40, direct 0.2, downsample.
- **Ảnh bằng chứng:** `production/qa/evidence/painterly-pass/01-03`.

### Bỏ nhám (2026-12-05, user yêu cầu)
- Bỏ nhiễu mottle trong `HD_Stain`: trên tường đứng nó kéo thành sọc dọc. Vết ố giờ là mảng trơn, có rìa đậm.
- `_PaintStrength` và `_PaintColorVariation` = 0 trên mọi material (không còn hạt cọ).
- `CloudShadows.breakupAmplitude` = 0.
- **SSAO tắt:** nó là nguồn hạt chính (độ nhiễu dọc 0.85 so với 0.54 khi tắt). Phần SSAO trong `HD_Lit` vẫn giữ để bật lại sau, nếu tìm được cấu hình không hạt.
- **Sửa lỗi:** override DepthOfField trước đó được thêm bằng `profile.Add` mà không gắn vào file asset, nên mất sau reload và DoF chưa từng chạy. Đã gắn vào asset; tilt-shift giờ hoạt động.

### Làm sáng bê tông (2026-12-05, user duyệt)
- Base bê tông `#8A9395` đổi thành `#B4BAB8`, bậc thang `#A2A9A8`, để sàn tách khỏi mặt cỏ khi nhìn ở thang xám.
- Đo trên ảnh `07-concrete-lightened.png`, so với cỏ được nắng chiếu (56.5 L*):
  - mép bệ: 72.5 L* (+16)
  - mặt trụ: 68.4 L* (+12)
  - gờ hồ: 60.7 L* (gờ nằm một phần trong bóng)
  - mặt tường khuất nắng: 46.9 L*, màu xám-teal chứ không đen
