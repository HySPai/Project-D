# Quick Spec: Game Feel Pass (đợt vẽ tay)

> Ngày: 2026-12-04 · Người duyệt hướng: người dùng (đợt nâng "game feel" cùng visual vẽ tay) · Workflow: minimal (bản ghi thiết kế chính là `design/game-brief.md`)
> Nguồn ràng buộc: `design/art/art-bible.md` §4 (trắng chỉ dùng cho hit flash 1–2 frame), §5 (sống thì nảy, quán tính mềm; né là co tròn người), §7 (hit flash có thanh trượt cường độ, không thành phần nào nháy quá 3 lần/giây; tween phản hồi chạy unscaled).
> Phạm vi: chỉ phần cảm giác (timing, số, hook). Hình VFX do technical artist làm, code do programmer viết.

## 0. Hiện trạng đã đọc (không làm lại)

| Thứ đã có | Ở đâu | Giá trị thật (asset) |
|---|---|---|
| Hitstop theo tier | `WeaponFeelProfile.GetHitStop` → `CombatFeelPlayer.PlayHit` → `MMF_FreezeFrame` (timeScale = 0) | Sword `0.05 / 0.08 / 0.10`; Greatsword `0.09 / 0.12 / 0.15` (Light/Heavy/Kill) |
| Rung camera | `MMF_CinemachineImpulse`, vận tốc từ `GetShakeVelocity` | Sword Kill `(0.08,-0.1,0)`; Greatsword Kill `(0.12,-0.15,0)` |
| Kick camera | `CameraOffsetController.HandleHitLanded` (nghe `CharacterCombatBase.OnHitLanded`), unscaled, OutQuad yoyo | `hitKickDistance 0.08`, `hitKickDuration 0.08`, kill ×`1.5` |
| Zoom lock-on | `CameraOffsetController.UpdateLockOnZoom/ResetZoom` ghi thẳng `virtualCamera.Lens` mỗi frame | `defaultOrthographicSize 4.5` |
| Zoom theo vùng | `CameraZoneExtension` cộng dồn vào `CameraState.Lens` ở stage Body | — |
| Flash cũ | `MMF_Flicker` nhãn "Flash" trong `damageFeedback` của Player, Seed, Spider, Spider King | `_BaseColor` ×3 HDR, `0.08s`, **scaled** time |
| Rung tay cầm | `GamepadRumble` | — |
| Tan biến khi chết | `EnemyDeathDissolve.Play` (đổi material sang shader dissolve) | — |

Phát hiện quan trọng: `PlayerHitFeedback.PlayHit` truyền `cameraShake = killedAny`. Đòn chém thường **không rung camera**, chỉ đòn kết liễu mới rung. `shakeVelocityLight/Heavy` hiện chỉ dùng cho `PlayDefense` (chặn/parry).

**Lướt (dash) chưa có code** (`systems-index.md` #12: Not Started; không có `Dash` trong `Assets/Scripts`). Mọi hook dash dưới đây là đề xuất, **cần xác nhận** khi GDD Lướt được viết.

## 1. Squash & stretch của người chơi

**Cảm giác (MDA: Sensation):** hiệp sĩ nhỏ, mềm, "nảy" như art bible §5. Squash phải làm rõ đòn có trọng lượng, nhưng không được che telegraph hay đổi hitbox.

### 1.1 Gốc biến đổi
- Thêm một transform rỗng `SquashRoot` nằm giữa root của Player (giữ `CharacterController`) và model/Animator. **Pivot đặt ở chân**, để squash không làm nhân vật lún xuống đất.
- **Không bao giờ** scale root có `CharacterController`, hurtbox hay `PlayerCamera`. Không clip animation nào được key scale lên `SquashRoot`.
- Mọi tham chiếu gán qua `[SerializeField]` trên `PlayerController` (luật dự án: controller trung tâm, không dùng GetComponent).

### 1.2 Luật giữ thể tích
Mỗi xung chỉ khai báo **một hệ số `s` trên một trục chính**; hai trục còn lại tự suy ra:
- Trục `Y` (dọc): `scale = (1/√s, s, 1/√s)`
- Trục `Z` (hướng mặt, dùng cho dash): `scale = (1/√s, 1/√s, s)`
- Kẹp `s ∈ [minStretch 0.75, maxStretch 1.25]`. Ví dụ `s = 0.85` (Y) cho ra `(1.085, 0.85, 1.085)`, thể tích bằng `1.0`.

### 1.3 Bảng xung (giá trị mặc định)
Mỗi xung: tween từ scale hiện tại tới đỉnh trong `in` (ease vào), rồi về `Vector3.one` trong `out` (ease ra). Ease ra mặc định `Ease.OutBack` với overshoot `1.5`: chính cú nảy nhẹ này tạo cảm giác "sống".

| Sự kiện | Trục | `s` đỉnh | `in` (s) | Ease vào | `out` (s) | Ease ra | Ưu tiên |
|---|---|---|---|---|---|---|---|
| Anticipation đòn nhẹ | Y | `0.92` | `0.06` | `OutQuad` | — (chuyển tiếp sang Swing) | — | 1 |
| Anticipation đòn nặng (`AttackWeight.Heavy`) | Y | `0.88` | `0.08` | `OutQuad` | — | — | 1 |
| Swing nhẹ | Y | `1.08` | `0.04` | `OutQuad` | `0.12` | `OutBack` | 1 |
| Swing nặng | Y | `1.12` | `0.04` | `OutQuad` | `0.15` | `OutBack` | 1 |
| Bắt đầu lăn / backstep (co tròn) | Y | `0.85` | `0.05` | `OutQuad` | `0.18` | `OutQuad` | 2 |
| Kết thúc lăn (bung ra) | Y | `1.06` | `0.05` | `OutQuad` | `0.12` | `OutBack` | 2 |
| Bắt đầu dash | Z | `1.20` | `0.04` | `OutQuad` | giữ `1.10` suốt dash | `Linear` | 2 |
| Kết thúc dash (phanh) | Z | `0.90` | `0.05` | `OutQuad` | `0.15` | `OutBack` | 2 |
| Tiếp đất | Y | `1 − landSquashMax·t` (xem 1.4) | `0.04` | `OutQuad` | `0.20` | `OutBack` | 3 |
| Trúng đòn | Y | `0.88` | `0.04` | `OutQuad` | `0.18` | `OutBack` | 4 |

Anticipation không có pha ra: tween giữ ở đỉnh cho tới khi Swing tới. Nếu đòn bị ngắt trước Swing (trúng đòn, chết, `ResetCombat`), trả về `one` trong `0.10s` `OutQuad`.

### 1.4 Tiếp đất theo tốc độ rơi
- `t = InverseLerp(landMinSpeed 6, landMaxSpeed 14, |vy|)`, trong đó `vy` là `YVelocity.y` của frame **cuối cùng còn trên không**.
- Bỏ qua nếu `InAirTimer < landMinAirTime 0.15s`, để bước xuống bậc không bị squash.
- Với `gravityForce -5.55` và `fallStartYVelocity -5`: rơi `0.5s` cho `|vy| ≈ 7.8` → `t ≈ 0.22` → `s ≈ 0.945`. Rơi `1.6s` trở lên cho `t = 1` → `s = 0.75`.

### 1.5 Trộn và ngắt
- Mỗi lúc chỉ có **một** Sequence. Xung mới gọi `Kill(false)` lên xung cũ (không complete) và bắt đầu từ scale hiện tại, nên không bị giật về `one`.
- Ưu tiên: Trúng đòn 4 > Tiếp đất 3 > Lăn/Dash 2 > Tấn công 1. Xung ưu tiên thấp tới khi xung cao hơn còn ở pha `in` thì **bị bỏ qua**. Nếu xung cao hơn đã sang pha `out`, xung thấp được thay vào.
- Squash chạy **scaled time**: trong hitstop dáng bị đóng băng, và đó chính là hiệu ứng muốn có.
- Chết (`CharacterStateBase.OnDied`) và reset (`PlayerController.OnReset`): kill tween, đặt `Vector3.one` ngay.

### 1.6 Hook
| Sự kiện | Hook hiện có | Cần thêm (cần xác nhận) |
|---|---|---|
| Anticipation | — | `PlayerCombat.DoAttack` phát `event Action<AttackData> OnAttackStarted` sau `PerformAttack` |
| Swing | `PlayerHitWindow.Begin` → `PlayerHitFeedback.PlaySwing` | `PlayerCombat` phát `event Action<AttackData> OnSwingStarted` trong `OpenDamageCollider` |
| Lăn bắt đầu/kết thúc | `CharacterStateBase.SetRolling` là `virtual`; được gọi từ `PlayerMovement.Roll`, `PlayerMovement.TryCancelRoll` và `ResetActionFlag.OnStateEnter` | `PlayerState` override `SetRolling`, phát `event Action<bool> OnRollingChanged` khi giá trị thật sự đổi (một điểm phát duy nhất cho cả 3 đường) |
| Backstep | `PlayerMovement.Backstep` (private) | `PlayerMovement` phát `event Action OnBackstep` |
| Dash bắt đầu/kết thúc | **chưa có** | `PlayerMovement.Dash()` (tương lai) phát `OnDashStarted(Vector3 dir)` / `OnDashEnded(bool interrupted)` |
| Tiếp đất | `CharacterGroundProbe.Integrate` (chuyển từ `!grounded` sang `grounded`) | Probe lưu `LastLandingSpeed` và `LastAirTime` trước khi reset `yVelocity`; `CharacterStateBase.HandleGroundCheckAndGravity` phát `event Action<float, float> OnLanded(speed, airTime)` |
| Trúng đòn | `PlayerState.ApplyDamage`, `PlayerState.ApplyChipDamage` (không có event; `OnHeartsChanged` chỉ phát khi số tim đổi, và cũng phát khi hồi máu) | `PlayerState` phát `event Action<float> OnDamaged(points)` ở cả hai hàm |

## 2. Hit flash của quái

**Cảm giác (Sensation + Challenge):** "đòn này đã trúng", đọc được ngay trong `0.5s` (micro-feedback), kể cả khi màn hình đang đóng băng vì hitstop.

- **Màu:** `_HitFlashColor = #FFFFFF` (art bible §4: trắng chỉ dành cho hit flash). Shader `SG_Lit_HandDrawn` đã có `_HitFlash` (0..1, lerp về màu phẳng) và `_HitFlashColor`.
- **Đường cong:** `_HitFlash` lên `peak · a11y` ngay lập tức, **giữ `0.0167s` (1 frame @60)**, rồi về `0` trong **`0.05s` (3 frame)** với `Ease.OutQuad`. Tổng `0.067s` = 4 frame. `OutQuad` làm giá trị rơi dưới `0.5` ngay ở frame thứ 2, nên "trắng đặc" chỉ kéo dài 1–2 frame đúng art bible.
- **Thời gian:** tween **unscaled** (`SetUpdate(true)`) để flash hiện ngay trong hitstop (`timeScale = 0`). Hitstop Sword nhẹ `0.05s` dài hơn cả flash, nên người chơi thấy flash trọn vẹn trên khung hình đứng.
- **Ghi giá trị:** dùng `MaterialPropertyBlock` trên danh sách renderer được serialize. Không tạo instance material.
- **Trợ năng:** `a11y = hitFlashIntensity ∈ [0, 1]`, mặc định `1`, đặt `0` là tắt. Giá trị lấy từ cài đặt người chơi; hệ Settings **chưa có**, nên tạm đọc từ một SO cài đặt toàn cục (**cần xác nhận** chỗ lưu).
- **Giới hạn 3 lần/giây:** mỗi renderer có `minRetriggerInterval = 0.34s`. Trúng lại trong khoảng này thì **không nháy**; hitstop, máu và tiếng vẫn chạy bình thường.
- **Không nháy khi:** sát thương `DamageSource.Status` (đốt cháy), bị chặn hoặc parry, `appliedPoints <= 0`.
- **Bỏ flash cũ:** tắt `MMF_Flicker` "Flash" trong `damageFeedback` của Seed, Spider, Spider King. Nếu không, quái sẽ nháy hai lớp, và lớp cũ chạy scaled time nên bị kẹt trắng suốt hitstop. Việc sửa prefab do programmer/TA làm. Flicker của Player giữ nguyên, nhưng cũng phải nghe thanh trượt trợ năng (**cần xác nhận**).
- **Hook:** `CharacterStateBase.ApplyDamage` chưa có event mang `DamageInfo`. Đề xuất thêm `event Action<DamageInfo, DamageResult> OnDamaged` trong `CharacterStateBase.ApplyDamage`, chỉ phát khi `source != Status || isDead`, cùng điều kiện với `PlayDamageFeedback`. Không dùng `OnHpChanged`, vì event đó cũng phát khi bị đốt và khi reset.
- **Khi chết:** gọi `Stop()` trên flash (kill tween, xóa block) trước `EnemyDeathDissolve.BeginDissolve`, và trong `EnemyDeathDissolve.ResetVisual`. Material dissolve không có `_HitFlash`.

## 3. Afterimage khi dash

**Cảm giác (Sensation):** vệt mực cọ của một cú lướt. Chỉ có ở dash, lăn không có.

- **Spawn:** một bóng ngay ở `OnDashStarted`, sau đó cứ `0.035s` (~2 frame) thêm một bóng cho tới `OnDashEnded`. Tối đa `6` bóng cùng lúc (pool 6 = `ceil(lifetime / interval)`).
- **Lifetime:** `0.18s`. Alpha từ `0.45` về `0` theo `Ease.Linear`. Scale đứng yên (chụp đúng dáng lúc spawn, tính cả squash).
- **Màu:** tint phẳng nâu mật `#A56F34` (màu lông hiệp sĩ, màu "nhà"), unlit, không bloom, không gradient. Không dùng kem (dành cho UI) và không dùng trắng (dành cho flash, và cho vệt gió của Lướt Gió theo `elemental-magic.md`).
- **Thời gian:** scaled. Trong hitstop, bóng đứng yên cùng thế giới.
- **Hook:** `PlayerMovement.OnDashStarted/OnDashEnded`, **chưa có** (xem 1.6). Cách bake mesh và shader do TA quyết.

## 4. Micro-zoom khi kết liễu

**Cảm giác:** một nhịp "khép lại", đánh dấu phần thưởng của vòng 30 giây.

- **Trigger:** `CharacterCombatBase.OnHitLanded` trên combat của người chơi, khi `result.targetDied == true`. Đây là cùng subscription mà `CameraOffsetController.HandleHitLanded` đang dùng. Trong cùng một frame chỉ kích một lần (một cú quét giết nhiều quái vẫn chỉ zoom một lần).
- **Đường cong:** `killZoomSizeDelta = -0.18` (khoảng 4% của size `4.5`):
  - vào `0.06s` với `Ease.OutCubic`;
  - giữ `hold = max(killZoomHoldMin 0.04, hitStopKill − 0.06)`, lấy `hitStopKill` từ `PlayerCombat.CurrentWeapon.feelProfile`: Sword `0.04`, Greatsword `0.09`;
  - ra `0.30s` với `Ease.InOutSine`.
  - Tất cả chạy **unscaled**.
- **Áp dụng:** **cộng dồn** vào `CameraState.Lens.OrthographicSize` trong một `CinemachineExtension`. Có thể thêm term vào `CameraZoneExtension` hoặc tạo extension mới. **Không** ghi vào `virtualCamera.Lens`, vì `CameraOffsetController` lerp giá trị đó mỗi frame khi lock-on và `ResetZoom` sẽ kéo ngược lại. Lưu ý: kết liễu mục tiêu đang khóa sẽ làm `PlayerCombat.CheckAutoUnlock` bỏ khóa, `ResetZoom` bắt đầu kéo về size mặc định, và micro-zoom phủ lên trên. Như vậy là chấp nhận được.
- **Cộng với kill impulse và kick:** **có cộng**, giữ nguyên impulse và kick. Zoom là trục scale, còn impulse và kick là trục dịch, nên ba lớp không triệt nhau. Kích lại khi đang zoom: bắt đầu lại từ giá trị hiện tại, không cộng dồn quá `killZoomSizeDelta`.

## 5. Hitstop / shake: không đổi

Đề xuất **giữ nguyên** `SO_WeaponFeel_Sword` và `SO_WeaponFeel_Greatsword`. Lý do:
- Hitstop đã phân tầng rõ: Sword `3 / 5 / 6` frame @60, Greatsword `5 / 7 / 9` frame. Thanh kiếm nặng hơn thì dừng lâu hơn, đúng với transitive balance của cảm giác.
- Đợt này đã thêm ba lớp tác động mới (flash, squash, zoom). Nếu tăng thêm hitstop hoặc rung, các lớp sẽ chồng nhau, dễ gây mỏi mắt và phá nhịp flow của combo.
- Kill shake thấp hơn Heavy shake ở cả hai asset. Việc này chấp nhận được, vì kill đã có thêm kick ×`1.5` và micro-zoom. Hơn nữa đòn thường không rung camera (`cameraShake = killedAny`), nên chỉ kill mới có rung.
- Đánh giá lại sau playtest đầu tiên (xem AC-E2). Nếu cần chỉnh, chỉnh ở asset, không chỉnh default trong code.

## 6. Bụi chân / lăn / tiếp đất (chỉ timing)

| Sự kiện | Hook | Điều kiện | Cooldown |
|---|---|---|---|
| Bước chân | Animation event `PlayerAnimation.OnFootstep()` trên clip walk/run (**chưa có**, cần thêm event vào clip; cần xác nhận clip) | `IsGrounded && CurrentMoveSpeed > MoveSpeed` (chỉ khi chạy) | `0.22s` |
| Bắt đầu lăn | `PlayerState.OnRollingChanged(true)` (đề xuất ở 1.6) | `IsGrounded` | `0.30s` |
| Backstep | `PlayerMovement.OnBackstep` (đề xuất) | `IsGrounded` | `0.30s` |
| Tiếp đất | `CharacterStateBase.OnLanded(speed, airTime)` (đề xuất) | `airTime ≥ 0.15s`; cỡ bụi = `Lerp(0.6, 1.4, t)` với `t` như 1.4 | `0.20s` |
| Bắt đầu dash | `PlayerMovement.OnDashStarted` (chưa có) | `IsGrounded` | `0.30s` |

Khi `PlayerState.IsInWater` thì không phát bụi. TA thay bằng tia nước (cùng timing). Bụi spawn theo scaled time.

## 7. Tuning knobs

Tất cả giá trị nằm trong ScriptableObject, không hardcode. "Feel" = chỉnh bằng cảm giác khi playtest.

**`SO_SquashStretchConfig`** (đề xuất mỗi xung là một struct `SquashPulse { axis, stretch, inDuration, outDuration, inEase, outEase }`, giống mẫu `RumblePulse`)

| Field | Mặc định | Khoảng an toàn | Loại |
|---|---|---|---|
| `minStretch` / `maxStretch` | `0.75` / `1.25` | `0.7–0.9` / `1.1–1.3` | Feel (trần an toàn) |
| `outBackOvershoot` | `1.5` | `1.0–2.0` | Feel |
| `attackAnticipationLight` | Y `0.92`, in `0.06` | stretch `0.88–0.97`, in `0.03–0.10` | Feel |
| `attackAnticipationHeavy` | Y `0.88`, in `0.08` | `0.82–0.95`, `0.05–0.12` | Feel |
| `swingLight` | Y `1.08`, `0.04` / `0.12` | `1.03–1.12`, out `0.08–0.2` | Feel |
| `swingHeavy` | Y `1.12`, `0.04` / `0.15` | `1.06–1.18`, out `0.1–0.25` | Feel |
| `rollStart` | Y `0.85`, `0.05` / `0.18` | `0.78–0.95` | Feel |
| `rollEnd` | Y `1.06`, `0.05` / `0.12` | `1.0–1.12` | Feel |
| `dashStart` / `dashHold` / `dashEnd` | Z `1.20` / `1.10` / `0.90` | `1.1–1.3` / `1.0–1.15` / `0.85–0.97` | Feel |
| `landSquashMax` | `0.25` | `0.1–0.3` | Curve |
| `landMinSpeed` / `landMaxSpeed` | `6` / `14` | `5–8` / `10–20` | Curve |
| `landMinAirTime` | `0.15s` | `0.1–0.3` | Gate |
| `land` in/out | `0.04` / `0.20` | `0.03–0.06` / `0.12–0.3` | Feel |
| `hitTaken` | Y `0.88`, `0.04` / `0.18` | `0.82–0.95` | Feel |
| `interruptReturnDuration` | `0.10s` | `0.06–0.15` | Feel |

**`SO_HitFlashConfig`**

| Field | Mặc định | Khoảng an toàn | Loại |
|---|---|---|---|
| `flashColor` | `#FFFFFF` | khóa theo art bible | — |
| `peak` | `1.0` | `0.6–1.0` | Feel |
| `holdDuration` | `0.0167s` (1 frame) | `0–0.033` (≤2 frame) | Feel |
| `fadeDuration` | `0.05s` | `0.03–0.08` | Feel |
| `fadeEase` | `OutQuad` | `OutQuad`/`OutCubic` | Feel |
| `minRetriggerInterval` | `0.34s` | `0.34–0.6` (**sàn 0.34 do trợ năng**) | Gate |
| `unscaledTime` | `true` | khóa | — |
| Cường độ trợ năng (Settings) | `1.0` | `0–1` | Người chơi |

**`SO_AfterimageConfig`**

| Field | Mặc định | Khoảng an toàn | Loại |
|---|---|---|---|
| `spawnInterval` | `0.035s` | `0.025–0.06` | Feel |
| `lifetime` | `0.18s` | `0.1–0.3` | Feel |
| `startAlpha` | `0.45` | `0.25–0.6` | Feel |
| `fadeEase` | `Linear` | `Linear`/`InQuad` | Feel |
| `tint` | `#A56F34` | bảng màu §4 | — |
| `maxGhosts` | `6` | `3–8` | Gate (hiệu năng) |

**`CameraFeelProfile`** (thêm field vào SO đã có)

| Field | Mặc định | Khoảng an toàn | Loại |
|---|---|---|---|
| `killZoomSizeDelta` | `-0.18` | `-0.4–0` | Feel |
| `killZoomInDuration` | `0.06s` | `0.03–0.12` | Feel |
| `killZoomHoldMin` | `0.04s` | `0–0.15` | Feel |
| `killZoomOutDuration` | `0.30s` | `0.15–0.5` | Feel |
| `killZoomInEase` / `killZoomOutEase` | `OutCubic` / `InOutSine` | — | Feel |

**`SO_DustTriggerConfig`** (timing bụi, mục 6): `footstepCooldown 0.22` (`0.15–0.35`), `rollDustCooldown 0.30` (`0.2–0.5`), `landDustCooldown 0.20` (`0.1–0.4`), `landDustScaleRange (0.6, 1.4)`.

## 8. Edge cases và tiêu chí nghiệm thu

### Edge cases
- **Hitstop giữa lúc squash:** squash và afterimage (scaled) đứng yên; flash, zoom, kick (unscaled) vẫn chạy. Đây là chủ ý: dáng đứng, ánh sáng chạy.
- **Chết giữa dash:** ngừng spawn bóng ngay. Bóng đã có vẫn mờ hết (tối đa `0.18s`). Squash về `one` ngay lập tức. `OnDashEnded(interrupted: true)` không phát squash phanh.
- **Nhiều cú trúng cùng một frame** (`PlayerHitWindow.Sweep` trúng nhiều quái): mỗi quái nháy riêng (giới hạn 3/s tính theo từng renderer), zoom chỉ một lần, squash swing chỉ một lần mỗi đòn (không phải mỗi lần trúng).
- **Trúng lại trong 0.34s:** không nháy, các feedback khác vẫn chạy.
- **Pause với `timeScale = 0`:** squash và afterimage đứng yên rồi chạy tiếp khi resume. Flash và zoom (unscaled) chạy nốt, tối đa `≈0.44s`, không gây hại. Nếu sau này có menu pause, cân nhắc kill hai tween này khi mở menu (**cần xác nhận**).
- **Hủy lăn sớm** (`TryCancelRoll`): `OnRollingChanged(false)` vẫn phát, nên xung bung ra vẫn chạy. Lăn bị ngắt vì trúng đòn: xung trúng đòn (ưu tiên 4) thắng.
- **Tiếp đất khi đang chém:** squash tiếp đất (ưu tiên 3) thay xung tấn công. Hitbox không đổi, vì collider không bao giờ bị scale.
- **Root motion:** scale `SquashRoot` không được làm đổi quãng đường lăn hay quãng đường đòn có root motion (xem AC-F3).
- **Kết liễu bằng đốt cháy** (`DamageSource.Status`): không nháy. Nếu `info.attacker` có combat thì `OnHitLanded` vẫn zoom; chấp nhận được.
- **Quái hồi sinh** (`ResetToSpawn`): property block flash về `0`, scale `SquashRoot` của người chơi về `one`.
- **Trợ năng = 0:** `_HitFlash` luôn bằng `0`, không có chút nhấp nháy nào.

### Tiêu chí chức năng (kiểm được)
- **AC-F1:** Với mọi xung, `scale.x · scale.y · scale.z = 1 ± 0.001` tại mọi thời điểm. Unit test pure C# cho hàm `StretchToScale(axis, s)`.
- **AC-F2:** Collider và `CharacterController.height/radius` không đổi trong mọi xung. Kiểm bằng test PlayMode.
- **AC-F3:** Quãng đường lăn khi bật squash lệch `≤ 1%` so với khi tắt.
- **AC-F4:** Trong một hitstop Sword nhẹ (`0.05s` freeze), `_HitFlash` của quái đạt `peak` trong frame trúng và về `0` trong `≤ 0.07s` thời gian thực. Ảnh chụp evidence lưu ở `production/qa/evidence/`.
- **AC-F5:** Đánh trúng một quái 10 lần trong 2 giây thì tạo ra `≤ 6` lần nháy (≤ 3/s).
- **AC-F6:** Đặt trợ năng bằng `0` thì không có lần nháy nào. Đặt `0.5` thì đỉnh `_HitFlash = 0.5`.
- **AC-F7:** Đốt cháy (`DamageSource.Status`) không gây nháy.
- **AC-F8:** Một kill làm ortho size giảm đúng `0.18 ± 0.01` so với giá trị nền tại đỉnh, rồi về nền trong khoảng `0.06 + hold + 0.30s` (±1 frame). Giết 3 quái trong một cú quét cũng chỉ zoom một lần.
- **AC-F9:** Rơi với `airTime < 0.15s` thì không squash và không bụi. Rơi `≥ 1.6s` thì `s = 0.75`.
- **AC-F10:** Dash `0.2s` tạo `6–7` bóng, không bao giờ vượt `maxGhosts` cùng lúc. Lăn không tạo bóng nào.
- **AC-F11:** Quái chết rồi dissolve, sau đó hồi sinh, không còn lại flash, và `EnemyDeathDissolve` hoạt động như trước.
- **AC-F12:** Chỉ còn một lớp flash trên quái: `MMF_Flicker` "Flash" đã tắt trong Seed, Spider, Spider King.

### Tiêu chí trải nghiệm (playtest)
- **AC-E1:** 4/5 người chơi thử nói được "đòn nặng nặng hơn đòn nhẹ" mà không cần nhìn số.
- **AC-E2:** Không người chơi thử nào thấy chóng mặt hay "màn hình giật quá nhiều" sau 10 phút combat liên tục. Nếu có, giảm theo thứ tự: zoom → squash swing → (sau cùng mới đến) hitstop.
- **AC-E3:** Ở ảnh thu `25%` cùng grayscale, telegraph cam của quái vẫn đọc được trong lúc người chơi đang squash hoặc dash (art bible §5).
- **AC-E4:** Lăn đọc ra là "co tròn" chứ không phải "dáng ngầu" (art bible §5). TA ký duyệt bằng ảnh chụp.

## Câu hỏi mở
1. Chỗ lưu cài đặt trợ năng (cường độ flash): chưa có hệ Settings.
2. Flicker của Player khi bị đánh: giữ `MMF_Flicker` hay chuyển sang `_HitFlash` cùng hệ (vật liệu `M_Paint_DogKnight` đã có `_HitFlash`).
3. Toàn bộ mục dash chờ GDD Lướt (#12) chốt thời lượng dash và hai loại lướt (thường / Gió).
4. Có cần tùy chọn "giảm chuyển động camera" (tắt zoom và kick) hay không. Art bible chưa yêu cầu.
