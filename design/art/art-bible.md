# Art Bible: Project-D (tên tạm)

> **Status**: Draft
> **Owned By**: art-director
> **Last Updated**: 2026-12-05
> **Art Director Sign-Off (AD-ART-BIBLE)**: SKIPPED 2026-10-18 — solo mode

> **Quyết định 2026-12-05 (người dùng chọn): 3D painterly, ấm và sống.** Hình khối và ánh sáng theo Death's Door: khối low-poly vát, gradient mềm, nắng thấp, bóng đổ dài mềm, tilt-shift, vignette. Màu theo luật riêng của bible: **"Ấm là thứ còn sống; lạnh là thứ đã chết hoặc đang săn"** (mục 1). **Không** nét mực hay outline, **không** hạt giấy, **không** lấm tấm nét cọ, không gạch bút chì, không lớp mây giữa camera và mặt đất; mặt sàn không có hạt (SSAO tắt, không noise); **không vết ố** (cùng ngày, người dùng bỏ vì mảng tối đọc thành bẩn/đốm đen: `_StainCoverage` 0 trên mọi họ vật liệu). Lý do: tông truyện luôn ấm; chủ đề tái sinh (Mẫu Địa); cây cỏ chiếm lại tàn tích của **người** (bê tông, đường ray, toa tàu, máy gỉ, cáp Mạch Ngầm), không phải đá gothic; động vật ấm dễ thương đối lập côn trùng lạnh mang một điểm cam. Thay quyết định "vẽ tay" 2026-12-04. Tường vẫn không bao giờ trong suốt; bóng tán không được làm lộ hay che lối ẩn. Thông số triển khai: `design/art/hand-drawn-visual-pass.md`.

`/art-bible` writes these nine sections in this order and replaces each
section's `[To be designed]` line as that section is approved. A section still
holding its placeholder is incomplete; a later run fills only those.

## 1. Visual Identity Statement

> **Ấm là thứ còn sống; lạnh là thứ đã chết hoặc đang săn.**

Mọi quyết định màu, sáng, độ bão hòa, hình khối: thứ này mang hơi ấm sống động, hay sự lạnh lẽo của tàn tích và mối đe dọa? Chọn cho đúng phía. Phục vụ: tương phản "động vật nhân hóa dễ thương vs côn trùng đáng sợ", tông kể chuyện luôn ấm, căng thẳng khi đấu.

**Ngoại lệ có chủ đích — điểm nhấn nóng của côn trùng:** côn trùng và máy quân sự nghiêng về lạnh, nhưng giữ **một điểm nhấn nóng** (mắt, máu, đòn sắp tới) làm tín hiệu nguy hiểm và để hit feedback nổi bật. Ấm trên kẻ thù nghĩa là "đây là chỗ nguy hiểm hoặc chỗ trúng đòn".

**Nguyên tắc hỗ trợ**

1. **Đọc được trong một cái liếc (silhouette trước, chi tiết sau).**
   - Kiểm tra: khi chi tiết trang trí đối đầu với độ rõ của hình bóng nhân vật, quái, đòn đánh ở camera isometric cố định, chọn độ rõ của hình bóng.
   - Phục vụ: căng thẳng khi đấu Souls (đọc kịp đòn), nhân vật đầu to, quái hiện viền xuyên tường, hit feedback mạnh.
   - Hệ quả: tường luôn đặc, không bao giờ trong suốt; chỉ quái và nhân vật được "xuyên".
2. **Tàn tích kể chuyện, cây cỏ chiếm lại (người đã đi, sự sống ở lại).**
   - Kiểm tra: khi không rõ nên thêm gì vào một góc môi trường, chọn một dấu vết con người cụ thể (đồ vật, đồ vá, gỉ sét) đang được cây cỏ hoặc cư dân nhỏ dùng lại, thay vì cảnh hoang tàn trống hoặc u ám.
   - Phục vụ: tò mò lần ra dấu vết loài người, buồn nhưng dịu dàng, Làng Mái Vá chắp vá ấm áp.
   - Dấu vết là gợi ý bằng hình ảnh, không sách hướng dẫn hay ngôn ngữ giả (tránh sao chép Tunic).
3. **Lối đi thưởng cho người nhìn kỹ (dẫn mắt bằng ánh sáng và hình khối, không bằng giao diện).**
   - Kiểm tra: khi không rõ có nên đánh dấu một lối tắt hay cơ chế mở đường, chọn gợi ý môi trường tinh tế (ánh sáng, cây cỏ lệch, máy móc người xưa) đủ để người tinh ý nhận ra, không dùng biểu tượng hay viền sáng lộ liễu.
   - Phục vụ: thỏa mãn khi mở lối tắt và giải đố; tường đặc để lối ẩn không lộ.

> Ghi chú: vùng 2 chưa xác định nên quy tắc dùng chung; bảng màu theo vùng ở mục 4. `art-director` nháp trong Solo mode, người dùng duyệt 2026-10-18.

## 2. Mood & Atmosphere

Mỗi trạng thái phải khác hẳn nhau khi nhìn lướt. Ánh sáng chung: key từ trên-trái, khớp camera iso 45°.

**Khám phá (rừng, tàn tích)**
- Cảm xúc: tò mò thận trọng, muốn nhìn xa thêm một góc nữa.
- Ánh sáng: nắng xiên ấm, bóng xanh lạnh nhạt, tương phản vừa, tia sáng xuyên tán lá.
- Tính từ: tĩnh, ẩm, hoang, mời gọi. Năng lượng: thấp-vừa.
- Chi tiết mang mood: một vệt sáng ấm hẹp rơi đúng lên lối ẩn hoặc dấu vết người (ghế gãy, cốc còn nguyên).

**Chiến đấu thường**
- Cảm xúc: căng, tập trung, đọc đòn và né.
- Ánh sáng: giữ key ấm trên hiệp sĩ; nền hạ sáng, nghiêng lạnh; tương phản cao quanh vùng giao tranh; vignette rất nhẹ.
- Tính từ: sắc, gọn, nhanh, rõ. Năng lượng: cao.
- Chi tiết mang mood: mắt và đòn sắp tới của quái là điểm cam HDR duy nhất trên nền lạnh; máu sẫm bắn thành chấm rồi rơi; dissolve viền cam khép lại mỗi pha.

**Đấu boss**
- Cảm xúc: uy hiếp, rồi phẫn nộ; sợ nhưng không tuyệt vọng.
- Ánh sáng: đấu trường tối, lạnh sâu; một nguồn sáng "giả ấm" riêng của boss (không phải amber thật); rim light ấm trên hiệp sĩ; tương phản cực đại.
- Tính từ: lệch, kịch, nhại, ngột. Năng lượng: đỉnh.
- Chi tiết mang mood: đấu trường dựng từ đồ của người xưa bị dùng sai mục đích; phase sau đẩy nguồn "giả ấm" sang cam báo. Hình và màu cụ thể theo từng boss, quyết ở `/asset-spec`.

**Nghỉ ở Ngưỡng**
- Cảm xúc: nhẹ nhõm, thở ra.
- Ánh sáng: một nguồn amber ở giữa, tỏa tròn, ổn định, không nhấp nháy; rìa tối-lạnh nên vòng ấm đọc như một "phòng"; tương phản mềm.
- Tính từ: lặng, ấm, riêng tư, thiêng. Năng lượng: rất thấp.
- Chi tiết mang mood: tàn ý trôi lên như đốm tro sáng.

**Làng Mái Vá**
- Cảm xúc: thuộc về, vui chắp vá, an toàn.
- Ánh sáng: 2700–3200K, nhiều nguồn nhỏ (đèn dầu, cửa toa, lửa bàn thờ), bóng mềm, tương phản thấp-vừa.
- Tính từ: ríu rít, chắp vá, ấm, đông. Năng lượng: thấp-vừa, sống hơn Ngưỡng.
- Chi tiết mang mood: mái vá nhiều màu vải, dây phơi giữa các toa, bàn thờ chung ở sân ga có nến của nhiều loài.

**Chết / hồi sinh**
- Cảm xúc: mất mát không quá phạt, rồi muốn thử lại.
- Ánh sáng: khi chết desaturate dần và lạnh hóa; khi hồi sinh bloom amber mở từ Ngưỡng.
- Tính từ: lặng, trôi, tiếc, được nhặt lại. Năng lượng: giảm rồi hồi.
- Chi tiết mang mood: tàn ý rơi thành đốm kem tại chỗ gục; hơi ấm lan từ giữa ra viền.

**Menu**
- Cảm xúc: chờ đợi ấm, mời vào thế giới.
- Ánh sáng: nền tĩnh tối-lạnh, một điểm amber lệch (đèn của hiệp sĩ), tương phản vừa, ít chuyển động.
- Tính từ: gọn, tĩnh, thân mật. Năng lượng: thấp.
- Chi tiết mang mood: hiệp sĩ nhỏ trong cảnh rộng; khăn quàng khẽ bay.

> Ghi chú: quái và boss hiện có trong project là bản demo, không phải chuẩn hình ảnh. Art bible chỉ đặt luật chung; từng quái thiết kế sau bằng `/asset-spec`.

## 3. Shape Language

**Triết lý: tròn là sống/ấm, góc cạnh là chết/săn.** Mọi silhouette đọc được ở ortho 4.5 khi chỉ cao vài chục pixel.

**Silhouette nhân vật**
- Hiệp sĩ: đầu to tròn + hai tai nhọn dựng; tai là "tam giác cảnh giác" duy nhất của phe sống và là nét nhận diện. Nét phụ: khăn quàng, kiếm chéo sau lưng.
- NPC: thân bầu tròn/oval, không góc nhọn; mỗi loài một phụ kiện vải vá dễ nhận.
- Côn trùng (luật chung): chân/càng nhọn tỏa ra, phân đốt, khối nặng phía trên; đúng một điểm cam. Con trông vô hại phải có ít nhất một chỗ lộ góc cạnh hoặc lõi cam.
- Máy (luật chung): khối chữ nhật/trụ đối xứng cứng, một "mắt" tròn đơn; xám khi ngủ, cam khi thức.
- Mỗi loại quái có một nét silhouette riêng đọc được bằng bóng đen. Thiết kế cụ thể ở `/asset-spec`; quái hiện có là demo.

**Môi trường**
- Khung góc cạnh (bê tông, toa tàu, đường ray) bị đường cong hữu cơ (rễ, dây leo, rêu) phủ lên; ranh giới này là cách đọc không gian.
- Tường: khối đặc, cạnh sạch.
- Lối ẩn: lệch hình tinh tế (khối nhô nửa bước, gờ đá mòn, rêu bị dẫm thành vệt); không biểu tượng.
- Làng Mái Vá nghiêng sang cong và lệch: mái võng, cửa tròn cắt từ toa, mảng vá không thẳng hàng.

**UI**
- Khối bo góc mềm kiểu vải vá/giấy khâu, viền hơi lệch tay.
- Icon thông tin hình tròn/bầu; cảnh báo dùng góc nhọn/tam giác. Hình nói nghĩa, màu bổ sung.
- Phẳng 2D, tách khỏi cảnh.

**Chủ đạo và phụ**
- ~70%: khối lớn đơn giản, tròn cho sống, vuông cho chết.
- ~30%: tam giác nhọn, chỉ để chỉ hướng hoặc nguy hiểm (tai, càng, mũi telegraph).
- Phép thử: che màu đi, vẫn phân được bạn/thù/máy/vật tương tác chỉ bằng hình.

## 4. Color System

**Bảng màu chính**

| Màu | Hex | Vai trò |
|---|---|---|
| Amber sống | #E9A23B | Lửa, đèn, hơi ấm còn lại; Ngưỡng, làng |
| Nâu mật | #A56F34 | Lông hiệp sĩ, gỗ, đất có người; màu "nhà" |
| Rêu lá | #5F8F4E | Cây chiếm lại; ngả ấm, không lục lạnh |
| Bê tông lạnh | #66747D | Tàn tích, máy cũ, nền |
| Xanh đêm | #22313F | Bóng, vùng nguy hiểm, nền đấu trường |
| Đỏ máu sẫm | #8C1C22 | Máu, thương tổn; luôn tối, đục |
| Cam báo HDR | #FF5A1F | Mắt quái, đòn sắp tới, viền dissolve; chỉ trên nền lạnh, > ngưỡng bloom 1.1 |

Phụ: kem #F2E4C4 (mõm, chữ UI, lõi Ngưỡng); xanh áo chẽn = xanh đêm sáng hơn, tách khỏi bóng.

Bảng trên là màu **ngữ nghĩa** (nhận diện, UI, VFX). Màu nhập vào shader cho môi trường và nhân vật ở hai bảng dưới; chúng là giá trị đầu vào, sẽ còn qua ánh sáng, bóng và grade.

**Màu vật liệu môi trường (painterly)** (2026-12-05, đang áp trong Unity)

Hex sRGB, nhập vào `SG_Lit_HandDrawn`. Vết ố tắt trên mọi họ (`_StainCoverage` 0; tính năng shader còn nhưng không dùng).

| Vật liệu | Họ dùng | `_BaseColor` | `_ShadowColor` | `_Saturation` | Ghi chú |
|---|---|---|---|---|---|
| Bê tông lạnh | tường, bệ, đá nghỉ | #B4BAB8; bậc sẫm hơn #A2A9A8 | #6A868A | 0.80 | Thứ đã chết: lạnh, bão hòa thấp nhất |
| Rêu lá | mặt cỏ, rêu | #7C9450 | #5E8476 | 1.0 | Cây chiếm lại: sống, ấm |
| Rêu lá (tán) | tán lá, bụi | #6B8A48 | #5E8476 | 1.0 | Tối hơn mặt cỏ một bậc |
| Đất | lối đất | #7E6B50 | #567C8A | 0.9 | |
| Gỉ sét | kim loại, máy cũ, gai | #8A5F45 | #55606A | 0.85 | `_SpecStrength` 0.15 |
| Gỗ | gỗ người sống dùng: khúc gỗ, làng | #8E6A44 | #7A6A66 | 0.95 | |
| Vải vá | vải | #A8875E | #7E7A74 | 1.0 | Chữ ký phe sống |

**Màu vật liệu nhân vật**

| Nhóm | `_Saturation` | `_ShadowColor` | Rim | `_HighlightStrength` | Ghi chú |
|---|---|---|---|---|---|
| Hiệp sĩ chó | 1.05 | #9A8076 (ấm) | #FFD9A0, 0.40 | 0.30 | Sống: bão hòa cao hơn môi trường |
| Côn trùng | 0.80 | #4E5F72 | #A8C0D0 (lạnh), 0.15 | | Giữ đúng một điểm cam HDR #FF5A1F |
| Vua Nhện | 0.80 | #4A5A6E | #A8C0D0, 0.15 | | Theo nhóm côn trùng |

**Grade toàn cảnh** (Global Volume): saturation −6; split toning highlight #EBD6A8, shadow #4F6E68; exposure +0.15; tilt-shift DOF Gaussian 14–19 m; vignette 0.32; SSAO tắt (gây hạt). Chi tiết ở `design/art/hand-drawn-visual-pass.md`.

**Màu ngữ nghĩa**
- Đỏ sẫm: máu, sát thương; không bao giờ phát sáng.
- Cam: nguy hiểm, hit feedback; nhỏ, sắc, nháy nhanh.
- Amber: sống, an toàn; lớn, mềm, đứng yên.
- Tàn ý: đốm kem-vàng nhỏ bay lên, bloom ~1.5.
- Vật tương tác: viền amber nhạt chỉ hiện khi lại gần, kèm cue hình khối (mục 3).
- Xanh: chỉ bối cảnh, không báo hiệu.
- Trắng: chỉ hit flash 1–2 frame.

**Nhiệt độ theo vùng**
- Rừng vùng 1: ~4500K, nền chuẩn của game; lục ấm, nắng lốm đốm qua tán (bóng tán trên mặt đất thay cho bóng mây).
- Làng Mái Vá: amber 2700–3200K, vải nhiều màu, bóng ngả nâu đỏ.
- Tàn tích bê tông trên mặt đất: 5500–6500K, giữ vài điểm ấm làm mỏ neo.
- Tàn tích sâu, hầm tối: sương teal; nguồn sáng duy nhất là ánh Mạch Ngầm.
- Đêm: teal trầm; lửa tạo thành một "phòng" ấm.
- Đấu trường boss: nền xanh đêm lạnh sâu, key ấm chỉ trên hiệp sĩ, cộng một nguồn "giả ấm" riêng của boss (màu cụ thể ở `/asset-spec`).
- Vùng 2: để trống.

**Bảng màu UI**
- Panel xanh đêm #1A2530 alpha ~85%; viền và chữ kem.
- Nhấn: amber cho chọn/tốt, đỏ sẫm cho HP, kem-vàng cho tàn ý.
- UI không tint theo vùng, không bloom. Thế giới không dùng kem phẳng diện rộng, nên kem luôn đọc là UI.
- HP và tàn ý luôn có icon + số; màu là lớp phụ.

**An toàn mù màu**
- Cam báo vs amber (rủi ro nhất): tách bằng hình (nón nhọn vs vòng tròn), nhịp (nháy vs đứng yên), nền (cam chỉ trên lạnh), âm thanh.
- Đỏ máu vs rêu: tách bằng độ sáng và hình (chấm rơi vs mảng phủ). UI không dùng cặp đỏ/xanh báo trạng thái.
- Cam vs rêu: giữ cam sáng hơn rêu rõ rệt.
- Tùy chọn viền trắng cho telegraph: không trong MVP, làm cùng hệ Trợ năng (Alpha).
- Kiểm bằng mô phỏng protan/deutan/tritan và grayscale trước khi chốt.

## 5. Character Design Direction

**Thước đo camera** (ortho 4.5, 1080p)
- ~120 px/m; trục đứng nén ~0,7 do góc 45°.
- Hiệp sĩ (~0,8 m) ≈ 65–70 px; đầu 25–30 px; mắt 4–6 px.
- Chi tiết < ~4 px (≈ 4–5 cm thế giới) chỉ còn là màu, không còn là hình.

**Hiệp sĩ: "kẻ lạc nhỏ tò mò"**
- Nhỏ hơn mọi thứ của người xưa; kiếm là đồ mang theo, không phải bản chất.
- Thứ tự nhận diện: (1) hai tai nhọn, (2) khăn quàng sẫm, (3) áo chẽn xanh, (4) kiếm chéo lưng.
- Mõm kem là điểm sáng nhất, khăn là điểm tối nhất; môi trường không dùng hai cực này (mục 6).
- Tai là kênh cảm xúc chính: dựng = cảnh giác/đánh hơi ("!"); cụp = sợ, chỗ tối, trúng đòn; nghiêng = tò mò. Đổi hình đủ lớn để đọc ở 30 px; không thay bằng biểu cảm mặt.
- Kiếm luôn hiện trên lưng, kể cả ở làng.

**Phân biệt phe** (ba lớp, mỗi lớp tự đủ)
- Hình: sống tròn, bầu, có vải; côn trùng nhọn, tỏa ra; máy vuông, đối xứng.
- Nhiệt: sống ấm toàn thân; kẻ thù lạnh, đúng một điểm cam.
- Chuyển động: sống nảy, quán tính mềm; côn trùng giật, đổi hướng gấp; máy trượt đều rồi khóa cứng.
- Vải vá là chữ ký phe sống; kẻ thù không bao giờ mặc vải.
- Đồng minh chiến đấu: chưa có trong game. Dự phòng: theo luật NPC + một chi tiết chung với hiệp sĩ (cùng màu khăn).
- Viền xuyên tường: hiệp sĩ kem, quái cam đục (không HDR, để không lẫn telegraph); NPC không xuyên.

**Biểu cảm và dáng**
- Hiệp sĩ: biểu cảm cao; idle nghiêng đầu, đánh hơi; chém có anticipation rõ, follow-through của khăn và tai; né là co tròn người, không dáng ngầu.
- NPC: cường điệu nhẹ, hài; mỗi loài một tư thế chữ ký đọc được bằng bóng đen; ít khung, nhiều giữ dáng.
- Côn trùng thường: cứng, không mặt biểu cảm, chỉ điểm cam; đứng yên thật rồi bật gấp.
- Côn trùng lớn/boss: kịch, nhại hành vi hoặc đồ của người (đứng thẳng, "ngồi ngai", "đội" vật người xưa) nhưng sai tỉ lệ; được nhiều điểm cam, mỗi lúc chỉ một điểm sáng nhất.
- Máy: cứng tuyệt đối; "biểu cảm" duy nhất là mắt.

**Telegraph đòn của quái** (luật hình; timing thuộc game-designer)
- Ba pha: báo trước, giữ, ra đòn. Pha giữ là khung đứng yên rõ nhất.
- Báo trước luôn hai lớp: dáng (co, nâng càng, hạ thân) + điểm cam sáng/to lên.
- Côn trùng: bộ phận sắp đánh nhô khỏi silhouette, hướng nhọn chỉ đúng hướng đòn.
- Máy: thân khóa, mắt xám → cam, một bộ phận trượt ra; đòn càng mạnh khóa càng lâu.
- Boss: telegraph cả thân, có thể đổi sáng nền.
- Cấm telegraph chỉ bằng màu.

**LOD**
- Sống sót: silhouette, khối nhô (tai, đuôi, càng), 2–3 mảng màu lớn, cặp mắt đen tròn, điểm cam.
- Không sống sót: lông, khâu vá nhỏ, khóa dây da, hoa văn kiếm; chỉ làm cho shot cận (menu, cutscene).
- Tối đa ~4 mảng màu chính mỗi nhân vật; mảng vá ≥ 6–8 px mới tính.
- Mắt không có tròng hay ánh phản chiếu ở gameplay.
- Phép thử: thu ảnh xuống 25% + grayscale, vẫn phân được hiệp sĩ, NPC, côn trùng, máy.

## 6. Environment Design Language

**Kiến trúc** (ba lớp, đọc từ dưới lên)
- Người xưa (gốc): hạ tầng lớn, thẳng, mô-đun, lặp lại (sân ga, cầu cạn, toa tàu, đường ray, cột điện, bê tông đúc). Tỉ lệ người thật, to gấp 2–3 lần cư dân (bậc thang cao ngang đầu hiệp sĩ, tay nắm cửa ngoài tầm với). Sự quá khổ kể "người đã đi".
- Thời gian: rễ nâng, dây leo phủ, rêu đọng ở mặt ngang, gỉ chảy dọc. Cong phủ lên vuông (mục 3).
- Cư dân nhỏ: không xây mới, chỉ dùng lại khung người xưa; vật liệu nhặt nhạnh (vải, dây, gỗ vụn, nắp lon, mảnh kính); mọi thứ thêm vào đều cong, lệch, ấm; cửa tròn cắt vào khung vuông.
- Dấu kẻ thù: côn trùng chiếm khe tối bằng tơ, vỏ lột, tổ phồng; máy còn đúng vị trí cũ, quanh máy đang thức cỏ cháy xém thành vòng sạch bất thường.

**Texture: vẽ tay toàn bộ** (người dùng chọn 2026-10-18)
- Albedo vẽ tay, nét cọ lớn; mảng màu đọc được ở ~120 px/m, không nhiễu nhỏ hơn ~4 px.
- Màu lấy từ bảng mục 4; mỗi vật liệu một swatch gốc để giữ nhất quán.
- Không PBR, không normal map chi tiết, không texture ảnh chụp. Hình khối vẫn gánh chi tiết lớn.
- Bóng và AO vẽ nhẹ vào texture, không vẽ hướng sáng cố định quá mạnh để còn chịu ánh sáng ấm/lạnh theo vùng.
- Shader, bóng tán, post: theo `design/art/hand-drawn-visual-pass.md` (2026-12-05). Không nét mực, không outline, không hạt giấy, không lấm tấm nét cọ, không vết ố, không gạch bút chì.
- Đánh đổi: tốn công gấp nhiều lần atlas phẳng với một dev. Giảm chi phí bằng bộ texture tileable vẽ tay dùng lại (bê tông, gỗ, đất, rêu, vải) và trim sheet; vẽ riêng chỉ cho vật anh hùng (bàn thờ, mái vá, Ngưỡng, toa nhận diện). Ngân sách cụ thể ở mục 8.

**Độ đọc nhân vật trên nền**
- Môi trường nén về dải giá trị trung; hai cực sáng-tối dành cho nhân vật và tín hiệu.
- Bão hòa: môi trường thấp-vừa, nhân vật cao hơn một bậc.
- Nền dùng mảng lớn, ít nhiễu. Sàn giao tranh không có họa tiết 4–8 px (lẫn với chân quái và máu).
- Cỏ, rêu trên sàn giao tranh thấp, không che chân.

**Mật độ prop**
- Rừng: vừa. Prop tụm ở rìa và quanh lối ẩn; ~70% sàn giao tranh trống; tán lá cao là khung, không che lối.
- Tàn tích: thấp-vừa. Ít prop lớn, rất ít prop nhỏ; khoảng trống lạnh là chủ ý; 1–2 điểm ấm làm mỏ neo.
- Làng Mái Vá: cao nhất game (không giao tranh); lối đi chính vẫn rõ nhờ sàn sạch và ánh sáng.
- Đấu trường boss: sàn gần như trống; prop dồn ra viền, dựng đứng (đồ người xưa dùng sai mục đích).
- Ngưỡng: rất thấp. Một tâm amber, vòng trống quanh nó, 2–3 vật nhỏ của cư dân từng nghỉ (vải, chén); rìa tối.

**Kể chuyện bằng môi trường** (không chữ)
- Mỗi góc một chuyện, đủ ba lớp: vật của người, dấu thời gian, dấu hiện tại.
- Vật cụ thể, cỡ người: ghế, cốc, giày, ô, xe đẩy. Không đống đổ nát chung chung.
- Biển hiệu, giấy tờ chỉ còn khung, mảng màu, hình mờ; không ký tự đọc được, không chữ giả.
- Từ vựng lặp lại để người chơi học:
  - vải vá buộc trên cọc: cư dân từng qua, gần chỗ an toàn
  - tơ và vỏ lột: côn trùng ở gần
  - vệt xém thẳng, vòng cỏ chết: máy
  - vệt rêu bị dẫm: có lối
- Lối ẩn dẫn bằng vệt sáng ấm hoặc cây cỏ lệch hướng (nguyên tắc 3).
- Cảnh mất mát luôn kèm một dấu sống (hoa mọc trong cốc, tổ chim trong mũ).

**Phác thảo Vùng 1: rừng trên tuyến đường sắt cũ**
- Tán rừng lớn, nền đất ấm; đường ray xuyên rừng là đường dẫn mắt chính, bị rễ uốn cong dần.
- Rừng thưa dần thành sân bê tông và cầu cạn lạnh; chuyển 4500K → ~6000K.
- Vật nhận diện: cột điện đổ làm cầu; toa tàu bị rễ nâng nghiêng giữa rừng.
- Điểm ấm: nắng xiên rơi lên lối ẩn; Ngưỡng trong một trạm chờ nhỏ mái võng.

**Phác thảo Làng Mái Vá**
- Sân ga dài, dãy toa đỗ song song; mái ga gãy một phần, vá bằng vải căng.
- Vật nhận diện: mái vá nhiều màu nhìn từ trên xuống, cửa tròn cắt vào thành toa, dây phơi nối các toa.
- Bàn thờ chung giữa sân ga, nến của nhiều loài và nhiều cỡ, kiêm luôn Ngưỡng của làng: tâm bố cục và nguồn ấm lớn nhất.
- Điểm ấm phụ: đèn dầu đầu mỗi toa, lửa hắt ra cửa toa. Rìa làng (đường ray ra ngoài) lạnh dần, đánh dấu ranh giới an toàn.

## 7. UI/HUD Visual Direction

**Diegetic hay màn hình**
- Thông tin cần đọc trong 0,2 giây giữa trận ở màn hình. Cảm xúc và gợi ý ở nhân vật.
- Trên nhân vật (chỉ nhân đôi tín hiệu, không bao giờ là kênh duy nhất):
  - Tai dựng khi đánh hơi; tai cụp + thở dốc khi còn 1 tim.
  - Ống tên sau lưng: đầy / vơi / rỗng (3 mức, không đếm).
  - Khăn chỉ cho cảm giác (bay theo đà, rủ khi mệt); không mã hóa chỉ số.
- Gắn vào thế giới, vẽ phẳng: dấu "!" đánh hơi là thông tin, không phải cảnh báo: bong bóng tròn kem ~28 px trên đầu, kèm âm thanh, hiện cả khi HUD mờ; chỉ báo "có gì đó gần", không chỉ hướng.
- Màn hình: tim, stamina, thanh nguyên tố, tàn ý, mũi tên, Mảnh Sắt Cũ, menu Ngưỡng, bản đồ, menu chính.
- Mọi cảnh báo nguy hiểm có ít nhất một kênh không diegetic (UI, âm thanh hoặc rung tay cầm).

**Bố cục HUD (1920×1080)**
- Safe area: lề 96 px hai bên, 54 px trên/dưới. Vùng giữa ~50% rộng × 60% cao quanh nhân vật không có UI cố định.
- Góc trên trái, cụm sống:
  - Hàng tim (ô 40 px, cách 6 px).
  - Thanh stamina ngay dưới, chia vạch (mỗi vạch một lần né), ruột thẳng, mép sắc.
  - Thanh nguyên tố dưới cùng (200–240 × 14 px, icon bầu 32 px ở đầu).
- Góc dưới phải, cụm tài nguyên: tàn ý (to nhất), trên đó mũi tên và Mảnh Sắt Cũ (icon 32 px + số).
- Đáy giữa dành cho thanh máu boss.

**Ẩn/hiện**
- Khám phá: tim, stamina, nguyên tố ở alpha ~40%; cụm tài nguyên ẩn, hiện ~3 giây khi thay đổi hoặc khi ở gần Ngưỡng.
- Vào trận (bị phát hiện, trúng đòn, rút kiếm, bắn, tiêu stamina): mọi thứ lên 100% trong 0,2 giây.
- Rời trận: giữ 3 giây rồi mờ trong 0,6 giây.
- Ở Ngưỡng và trong menu: HUD ẩn, chỉ còn tàn ý.
- Còn 1 tim: tim không bao giờ mờ.
- Tùy chọn "HUD luôn hiện" có từ MVP (mặc định tắt; đo lại khi playtest).

**Phản hồi trạng thái**
- Mất tim: ô nảy co 0,15 + lắc ±8° trong 0,25 giây rồi thành viền rỗng; nhiều tim thì trễ 0,05 giây mỗi ô; âm riêng mỗi ô; vignette đỏ ở mép, không flash toàn màn.
- Tim cuối: phập nhịp 1,2 giây (1,0 → 1,08), âm tim đập nhỏ; không giảm saturation toàn cảnh (giữ telegraph).
- Hết stamina: thanh nháy và đổi dạng (vạch rỗng), không chỉ đổi màu; âm "hụt hơi"; bấm né khi cạn thì có âm từ chối; độ trễ trước khi hồi thấy được trên thanh.
- Hit flash và vignette có thanh trượt cường độ, tắt được. Không thành phần nào nháy quá 3 lần/giây.

**Ngôn ngữ và chữ**
- Chữ trong game: tiếng Anh (người dùng chọn 2026-10-18). Bản địa hóa sau này phải kiểm lại glyph và giãn dòng.
- Cá tính: chữ tròn đầu, ấm, hơi "khâu tay"; không serif cổ, không fantasy gai góc.
- Hai lớp: chữ đọc là sans tròn; chữ tiêu đề kiểu viết tay, chỉ từ 48 px. Đề xuất Nunito SemiBold/Bold + một font viết tay; chốt khi làm UI.
- Độ đậm: chữ đọc SemiBold; số HUD và tiêu đề Bold; cấm Light/Thin.
- Thang cỡ (1080p): tiêu đề 56–64 · đầu mục 40 · số HUD 32 · chữ đọc 28 · chữ phụ 24 px. **Tối thiểu 24 px.** Có tùy chọn scale UI 80–150%.
- Số dùng chữ số tabular; chữ số không dễ nhầm (1/7, 3/8).
- Tương phản: chữ ≥ 4,5:1, thành phần đồ họa ≥ 3:1 trên nền thực tế (đo ở cảnh tối và sáng nhất). Thành phần không có panel có outline/bóng tối 2 px.
- Texture vải/giấy chỉ ở biên panel hoặc ≤ 10% tương phản; ngay sau chữ số là nền đặc.

**Icon**
- Phẳng, tối đa 2 tông + 1 nhấn; viền kem 3 px ở 32 px, 4 px ở 48 px; không gradient, bóng đổ, bloom.
- Tròn/bầu = thông tin; tam giác/góc nhọn = cảnh báo.
- Đường khâu chấm dọc viền chỉ ở icon ≥ 48 px.
- Mỗi icon là một vật người xưa được cư dân nhặt về:
  - Tim: tim vải vá đỏ sẫm có viền kem (đạt ≥ 3:1 trên panel); đầy = đặc, mất = viền khâu rỗng.
  - Tàn ý: đốm kem-vàng có đuôi bay lên.
  - Mũi tên: đầu tên buộc dây.
  - Mảnh Sắt Cũ: con ốc mòn.
  - Nguyên tố: mỗi loại một hình bầu riêng, đọc được ở grayscale.
- Cỡ: tối thiểu 32 px, chuẩn 40–48 px. Phép thử: che màu + thu 50%, vẫn phân được.

**Màu chọn trong UI**
- Mục đang chọn: kem sáng + marker đường khâu/ghim. Amber không dùng cho trạng thái chọn để không lẫn với cam nguy hiểm.
- Cam #FF5A1F không xuất hiện trong UI ngoài cảnh báo nguy hiểm, luôn kèm hình nhọn hoặc chuyển động.

**Animation UI (DOTween)**
- "Mềm như vải": hiện ra hơi nảy, biến đi gọn.
- Phản hồi nhỏ 0,08–0,12 giây; panel hiện 0,2–0,25 giây OutBack (~1,2); panel ẩn 0,15 giây InQuad; HUD mờ 0,3–0,6 giây Linear.
- Hồi tim: 0 → 1 OutBack 0,3 giây, trễ 0,05 giây mỗi ô.
- Nhặt tàn ý: đốm phẳng bay về bộ đếm 0,3 giây; số đếm lên trong 0,4 giây; icon nảy nhẹ.
- Chọn menu: marker trượt tới mục mới 0,12 giây OutCubic, lệch tay ±1°.
- Tween HUD chạy unscaled time (vẫn phản hồi trong hitstop/pause); kích lại thì kill tween cũ.

**Menu Ngưỡng**
- 3 thẻ dọc (Change Weapon / Travel / Leave), icon bầu + chữ thật; lệch sang một bên để vẫn thấy lửa Ngưỡng.
- Điều khiển đủ bằng tay cầm và bàn phím; focus mặc định ở mục an toàn; "Leave" xếp cuối, luôn gán nút Back.

**Bản đồ vẽ tay** (Vertical Slice)
- Tờ giấy khâu nền kem, nét mực nâu mật; vùng chưa đi để trống.
- Ký hiệu: đầu chó tai nhọn (hiệp sĩ), vòng amber (Ngưỡng), tam giác (nguy hiểm đã biết). Không chữ trên giấy; tên vùng hiện trên panel khi trỏ.

**Menu chính**
- Nền là cảnh 3D thật: hiệp sĩ ngủ bên Ngưỡng, camera cận (LOD chi tiết, mục 5).
- Danh sách chọn trên panel bên trái; logo bằng chữ tiêu đề thật.

**Xung đột art ↔ đọc được, cách đã chốt**
- Viền lệch tay: chỉ ở panel ≥ 64 px; icon, ô tim, ruột thanh giữ viền đều.
- Chữ viết tay: chỉ tiêu đề ≥ 48 px.
- HUD tối giản kiểu Tunic vs đọc máu kiểu Souls: mờ 40% khi khám phá, hiện đủ khi giao tranh, tim cuối không ẩn, có tùy chọn luôn hiện.
- Stamina ở góc trên trái (người dùng chọn) thay vì cạnh nhân vật: bù bằng chia vạch, âm hụt hơi và âm từ chối khi bấm né lúc cạn.
- HP đỏ sẫm quá tối trên panel (~1,7:1): thêm viền kem cho tim.
- Amber chọn vs cam nguy hiểm: trạng thái chọn chuyển sang kem + đường khâu.
- Dấu "!" vs luật không biểu tượng: chỉ báo "có gì đó", không chỉ đường.
- Đánh dấu chỗ rơi tàn ý (UX đề xuất cột sáng kem-vàng thấy từ xa + âm khi gần, không icon UI): quyết trong GDD Tàn ý rơi.

## 8. Asset Standards

> Mọi con số ở mục này là đề xuất cho PC 1080p (mốc GTX 1060), chưa đo trên máy thật. `project.yaml` chưa có ngân sách hiệu năng; đưa vào sau khi đo.

**Mục tiêu hiệu năng**
- GTX 1060, 1080p: 60 fps (16,6 ms); GPU ≤ 12 ms, CPU main ≤ 8 ms; 1% low ≥ 50 fps.
- iGPU đời mới: 60 fps ở Medium, render scale 0,8–0,85; sàn Iris Xe 30 fps.
- SetPass ≤ 100 (đỉnh 150); batches ≤ 1000 (đỉnh 1500), đã tính shadow, depth, viền xuyên tường, decal.
- Tam giác ≤ 400k ở view chính, ≤ 1M mọi pass.
- Texture mỗi level: mục tiêu 256 MB, trần 384 MB. Tổng VRAM ≤ 1,5 GB.

**Mật độ texel** (người dùng chọn hướng art, 2026-10-18)
- Môi trường (tileable, trim, prop): 256 px/m.
- Nhân vật gameplay: 512 px/m.
- Hiệp sĩ: ~800 px/m (dùng cho cả shot cận menu).
- Nét cọ nhỏ nhất ≥ 8 texel ở 256 px/m (≈ 4 px màn hình).
- Kiểm bằng texture checker trước khi vẽ; lệch quá ±25% thì sửa UV.
- Trước khi khóa: đo chiều cao hiệp sĩ thật trong scene (ước tính ~0,8 m ≈ 65–70 px chưa kiểm) và thử một texture 1024² ở gameplay và menu.

**Bậc độ phân giải**

| Loại | Kích thước |
|---|---|
| Hiệp sĩ | 1024² albedo, 1 material |
| Quái thường, NPC | 512² |
| Quái lớn, boss | 1024² (tối đa 2048²) |
| Prop nhỏ (< 1 m) | không texture riêng; atlas prop chung 1024² hoặc trim/tileable |
| Prop vừa (1–3 m) | tileable + trim; riêng thì tối đa 512² |
| Prop anh hùng | 1024² riêng trên nền tileable/trim; Ngưỡng 2048² chỉ khi test menu thấy mờ |
| Tileable lớn (bê tông, gỗ, đất) | 1024², lặp mỗi 4 m |
| Tileable nhỏ (rêu, vải) | 512², lặp mỗi 2 m |
| Trim sheet | 1024² mỗi họ vật liệu, dải theo bội 32 px, padding ≥ 8–16 px |
| VFX | 128–256², grayscale + alpha, màu từ particle color; boss tối đa 512² |
| Noise dissolve | 256² |
| UI | vẽ 2× cỡ hiển thị 1080p; Sprite Atlas 2048² |

- Phá lặp sàn bằng decal và đổi vật liệu, không bằng tăng độ phân giải.
- Vẽ nét theo độ phân giải đích; không vẽ 4K rồi để importer cắt (mất nét mảnh).

**Ngân sách tam giác**

| Loại | Tam giác |
|---|---|
| Hiệp sĩ | 6–10k (một asset chung gameplay và menu) |
| NPC | 3–6k |
| Quái thường | 2–5k (mục tiêu ~20 con trên màn hình) |
| Boss | 10–20k |
| Prop nhỏ | 50–300 |
| Prop vừa | 300–1500 |
| Prop anh hùng | 1500–5000 |
| Tường/trụ (đoạn 4 m) | 200–1000 |
| Sàn | 2–100 (chi tiết do texture và decal) |
| Mảnh vỡ, cỏ | ≤ 100, dùng chung material |

- Mesh skinned trên màn hình ≤ 30. Hiệp sĩ menu dùng asset gameplay; chỉ làm biến thể `_Menu` nếu test cận thấy thiếu.

**Material slot**
- Prop và module môi trường: 1. Nhân vật, quái: ≤ 2. Boss: ≤ 3. Mỗi slot nhân lên ở mọi pass (main, shadow, depth, viền xuyên tường).

**Nén và import texture**
- BC7 cho albedo vẽ tay và UI; BC1 chỉ cho tileable đục ít chuyển màu, sau khi so mắt; BC4 cho mask/noise. Không Crunch.
- sRGB bật cho albedo, tắt cho mask/emission. Kích thước lũy thừa của 2.
- Mipmap bật cho texture thế giới (camera đi theo người chơi, sàn nén theo chiều sâu, iGPU render scale thấp); tắt cho UI. Mip filter Kaiser; cutout bật Preserve Coverage.
- Trilinear, aniso 2–4× cho sàn. Wrap: tileable/trim Repeat, texture riêng Clamp.

**Bone và skin weight**
- Bone deform: hiệp sĩ ≤ 75, NPC/quái ≤ 40, boss ≤ 100. ≤ 4 weight/vertex (quái nhỏ có thể 2).
- Rig: Optimize Game Objects; chỉ expose socket vũ khí và điểm gắn VFX, gán qua `[SerializeField]`.

**Particle và decal**
- Mỗi hiệu ứng: chém/máu ≤ 50 hạt; skill thường ≤ 150; skill boss ≤ 300; dissolve chết ≤ 60/con.
- Tổng hạt sống ≤ 1500 (đỉnh 2000 ở High; Low giảm 50%). Overdraw trong suốt ≤ ~2 lớp toàn màn hình.
- Tắt module Collision và Lights; ≤ 2 lần đọc texture mỗi shader particle; texture VFX gom 1–2 atlas.
- Không LOD theo khoảng cách; dùng hệ số emission theo Quality và trần hiệu ứng đồng thời (pool, cắt cái cũ nhất).
- Decal máu ≤ 30 cùng lúc, pool vào trước ra trước, mờ bằng DOTween; không normal blend; ưu tiên decal unlit hoặc tô sẵn sáng tối để hợp tông vẽ tay.
- Viền xuyên tường: +1 draw mỗi renderer; ≤ 25 renderer có viền cùng lúc.

**Đèn, bóng, AO** (người dùng chọn 2026-10-18)
- Giữ Forward: ≤ 4 đèn phụ mỗi object, ≤ 8 đèn phụ realtime trên màn hình. Forward+ chỉ khi level cần nhiều đuốc.
- Tắt SSAO: AO và bóng đã vẽ trong albedo; tránh tối đôi.
- Giữ 1 directional đổ bóng realtime (2048, 1 cascade) để nhân vật chạm đất; shadow distance giảm từ 100 m xuống ~25–30 m.
- Đèn phụ không đổ bóng (tối đa 1 trong đấu trường boss). Prop nhỏ, mảnh vỡ, cỏ tắt Cast Shadows.
- Phần tĩnh ưu tiên bake (lightmap hoặc probe).

**Batching, shader, LOD**
- SRP Batcher bật; mọi shader custom (kể cả dissolve) phải SRP Batcher compatible. Không MaterialPropertyBlock trên mesh renderer.
- Static batching cho module môi trường tĩnh dùng chung trim sheet. Không tự gộp thành mesh quá lớn (hỏng culling); gộp vật trang trí cùng material theo cụm ~một màn hình, tách riêng vật tương tác, động, phá được, collider.
- GPU instancing chỉ cho cỏ/mảnh vỡ số lượng lớn. GPU Resident Drawer để tắt.
- Đọc texture: nhân vật/môi trường ≤ 4, dissolve ≤ 3, particle ≤ 2. Giữ ít keyword.
- Không LOD Group (ortho cố định). LOD là LOD nội dung (mục 5) + biến thể nhẹ theo Quality cho iGPU nếu cần.

**Định dạng và thư mục nguồn**
- Model: nguồn `.blend`, export `.fbx` (không import `.blend` trực tiếp).
- Texture: nguồn `.kra`/`.psd` có layer, export `.png` 8-bit.
- File nguồn ở `SourceArt/` tại gốc repo, ngoài `Assets/`, lưu bằng Git LFS. Trên Windows `assets/` và `Assets/` là cùng một thư mục, nên không đặt file nguồn ở `assets/`.

**Đặt tên**
- `Tiền tố_Nhóm_Tên_Biến thể_Số`, PascalCase, tiếng Anh, không dấu, không khoảng trắng. Không ghi cỡ texture vào tên.
- `SM_` mesh tĩnh (`SM_Env_Railcar_Tilted_01`) · `SK_` mesh có xương (`SK_Char_Knight`) · `AN_` animation clip · `AC_` Animator Controller · `T_` texture · `M_` material · `P_` prefab · `SO_` ScriptableObject · `UI_` sprite (`UI_Icon_Heart_Full`) · `SH_` Shader Graph.
- VFX prefab: `vfx_` viết thường snake_case, khớp enum `VFXName` (`vfx_blood_slash_small`).
- Hậu tố texture: `_A` albedo (+ alpha cắt) · `_E` mask emission (màu HDR đặt ở material) · `_K` mask đóng gói (kênh do technical-artist định) · `_N` normal chỉ là ngoại lệ cần duyệt.
- File lệch chuẩn hiện có (đổi tên trong Editor để giữ GUID): `vfx_HitSpark` → `vfx_hit_spark`, `vfx_Trail` → `vfx_trail`, `TrailVfx.mat` → `M_Vfx_Trail`, `SM_Trail001` → `SM_Vfx_Trail_01`.

**Export**
- 1 unit = 1 m; vào Unity scale 1, rotation 0 (Bake Axis Conversion); không sửa transform trong Unity.
- Y lên; mặt trước quay +Z.
- Pivot: prop ở tâm đáy; nhân vật giữa hai chân; cửa/nắp ở bản lề; module ở góc, khớp lưới 0,5 m.
- UV0 theo mật độ texel; UV1 chỉ khi chốt bake lightmap.
- Smoothing/hard edge rõ, không mặt lật; không bake AO chồng lên AO đã vẽ.

**Đánh đổi đã chọn**
- Texel cao (art) thay vì 128/256 px/m (tech): nét cọ sắc, sẵn cho 4K; texture nặng hơn nhưng vẫn trong 256 MB vì chỉ có albedo.
- Hiệp sĩ dùng chung asset gameplay/menu (art) thay vì bản menu 25k + 2048² (tech): ít công; tăng hiệp sĩ lên 6–10k tam giác để đỡ cận cảnh.
- BC7 thay BC1 cho vẽ tay: gấp đôi dung lượng, giữ gradient.
- Tắt SSAO, giữ bóng mặt trời: tránh tối đôi với AO vẽ tay.

**Chưa xác minh trên Unity 6.4 / URP 17.4**: GPU Resident Drawer, giới hạn đèn Forward+, Mipmap Streaming, chế độ GPU skinning. Đối chiếu docs.unity3d.com/6000.4 trước khi dựa vào.

## 9. Reference Direction

> Tham chiếu để lấy kỹ thuật và quy tắc, không lấy vẻ ngoài. Quái và boss hiện có trong project là demo, không làm tham chiếu. Mục 1–8 ưu tiên hơn tham chiếu.

**Hai ảnh hưởng chính (người dùng chọn 2026-12-05)**
- **Death's Door: chỉ lấy hình khối và ánh sáng.** Khối low-poly vát, gradient mềm, nắng thấp, bóng đổ dài mềm, tilt-shift, vignette. Không lấy bảng màu xám-trầm của game đó.
- **Hơi ấm và sự sống: lấy từ luật riêng của bible** (mục 1, "Ấm là thứ còn sống; lạnh là thứ đã chết hoặc đang săn"). Màu do mục 4 quyết, không do tham chiếu.
- Không sao chép asset, nhân vật, bố cục màn chơi hay prop đặc trưng của bất kỳ tham chiếu nào.
- Đã bỏ: nét mực/outline, hạt giấy, lấm tấm nét cọ, vết ố màu nước, lớp mây trên trời.

**1. Ảnh truyện tranh chó nhỏ tai to, khăn quàng, kiếm sau lưng (người dùng gửi)**
- Lấy: tỉ lệ đầu to, vóc nhỏ giữa thế giới quá khổ; tai là kênh cảm xúc chính; thứ tự nhận diện tai → khăn → kiếm chéo lưng.
- Tránh: chỉ là tham chiếu tinh thần; không vẽ lại dáng tai, hoa văn khăn, vệt màu mặt, giống chó, nét mực. Màu theo mục 4. Không nét viền truyện tranh trong 3D, không outline, không nét mực (quyết định 2026-12-05).
- Phép thử: tô đen silhouette hiệp sĩ và nhân vật trong ảnh; gần trùng thì sửa tai hoặc khăn.

**2. Death's Door: hình khối, ánh sáng, máu và hit feedback**
- Lấy (hình và sáng): khối low-poly vát cạnh, chuyển sáng-tối gradient mềm; nắng thấp, bóng đổ dài mềm; tilt-shift làm mờ phần xa; vignette tối ở góc.
- Lấy (đấu): hitstop vài frame, hit flash trắng 1–2 frame, rung camera nhỏ có hướng; máu là chấm sẫm bắn rồi rơi, decal mờ dần; quái chết tan biến khép gọn mỗi pha; nền giao tranh tương phản thấp để đòn nổi.
- Tránh: không lấy màu (màu theo mục 4); không quạ/chim làm nhân vật chính; không chủ đề thu hồn, văn phòng, cánh cửa; không bảng màu xám đen gần đơn sắc; không u ám trùm cả màn; không kiến trúc đá gothic (tàn tích là của người: bê tông, ray, toa, máy); không sao chép asset, nhân vật, bố cục màn.

**3. Tunic: khám phá isometric**
- Lấy: camera iso cố định kiểu diorama, mỗi khung là một "phòng" đọc trọn; lối tắt vòng về nơi đã qua; lối ẩn lộ bằng hình khối và ánh sáng; HUD tối giản khi khám phá.
- Tránh: không cáo, không anh hùng tí hon áo xanh lá kiếm khiên; không ngôn ngữ giả, không sách hướng dẫn trong game; không low-poly màu phẳng; không giấu lối sau tường/mái camera nhìn xuyên được; tilt-shift chỉ làm mờ phần xa khung (14–19 m), người chơi và vùng giao tranh luôn sắc.

**4. Tranh nền Ghibli (Kazuo Oga) và tàn tích phủ cây trong *Laputa: Castle in the Sky*: hậu nhân loại bị cây cỏ chiếm lại**
- Lấy: cấu trúc người xưa vuông, quá khổ bị rễ, rêu, dây leo phủ từ dưới lên; nắng xiên qua tán thành vệt ấm hẹp dẫn mắt; rêu trên mặt ngang, gỉ chảy dọc; xanh lá ngả ấm; mất mát kèm dấu sống.
- Tránh: không chép robot làm vườn cho máy; không nét nhân vật anime hay cel-shading cứng (dùng gradient mềm theo quyết định 2026-12-05); không lá nhỏ li ti (mảng lớn, không nhiễu < ~4 px); không lâu đài bay, tinh thể, phép màu.

**5. Texture vẽ tay kiểu Blizzard (*World of Warcraft*): kỹ thuật albedo**
- Lấy: albedo nét cọ lớn, không PBR; sáng tối và AO vẽ nhẹ, mép trên sáng lên để tách khối dưới camera cao; tileable và trim dùng chung, vật anh hùng vẽ riêng; mỗi vật liệu một swatch gốc.
- Tránh: không khối phình to, góc vát fantasy (kiến trúc người xưa thẳng, mô-đun); không bão hòa cầu vồng; không vẽ hướng sáng quá mạnh vào albedo; không rune, đá chạm, vàng kim.

**6. Ảnh style hiệp sĩ giữa tàn tích (người dùng gửi, 2026-10-31): `design/art/style/style-ruins-fox-knight.webp`**
- Kèm bảng thiết kế nhân vật `design/art/style/character-sheet-fox-knight.webp` (model 3D hiện tại dựng từ bảng này).
- Lấy: không khí và độ mềm của ảnh (vật liệu tàn tích vẫn theo mục 6: bê tông, ray, toa, máy; không đá gothic) — khối tròn cạnh phủ rêu, sương nhẹ phía sau, nắng ấm xiên, xanh lá ngả ấm, mảng màu lớn mềm; trang phục hiện tại của hiệp sĩ: lông nâu be, mõm kem, áo choàng và khăn đỏ mận sẫm, áo xanh nhạt, đai da nâu.
- Lưu ý: trang phục này khác mục 5 (khăn xanh navy, lông vàng nâu `#A56F34`); cần chốt lại mục 4–5 theo bảng nhân vật mới.

**Chưa có tham chiếu ngoài**
- Làng Mái Vá: dựa vào mục 2, 3, 6. Khi cần, tìm ở `/asset-spec` cho làng; tham chiếu đó chỉ về cách xếp vật liệu nhặt nhạnh và ánh sáng nhiều nguồn nhỏ 2700–3200K.
