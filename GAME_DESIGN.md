# BEE COMMANDO – Phân tích và thiết kế game

Thể loại: run-and-gun 2D (kiểu Contra) · Công cụ: Unity 2D, C# · Nền tảng: PC

## 1. Giới thiệu game

Một ngôi làng của loài ong sống hòa bình suốt nhiều thế kỷ. Một ngày nọ, bầy ong đen từ vùng tối xuất hiện, tàn ác và hiếu chiến. Chúng phá tổ, cướp mật, gieo rắc cái chết. Lần này, một chiến binh loài người đầu thắt khăn đỏ, tay cầm súng đứng lên bảo vệ ngôi làng. Bạn điều khiển anh ta, vượt qua từng đợt ong địch, nhặt vật phẩm nâng cấp súng và hạ gục Ong Chúa Đen để cứu ngôi làng.

## 2. Điều khiển

| Phím | Hành động |
|---|---|
| A / D hoặc ← / → | Di chuyển trái / phải |
| Space | Nhảy |
| J hoặc Z (giữ) | Bắn |
| W / ↑ | Ngắm lên (kết hợp di chuyển: bắn chéo lên) |
| S / ↓ | Cúi xuống (đứng yên, hạ thấp tầm bắn) |
| R | Chơi lại khi thắng / thua |

## 3. Các quy luật chơi chính

### 3.1 Di chuyển

- Người chơi chạy ngang, nhảy lên các bục, camera bám theo trong màn chơi dài 50 đơn vị, có tường chặn hai đầu.
- Mỗi con quái có một vùng di chuyển riêng, từ điểm bắt đầu (x − phạm vi) đến điểm kết thúc (x + phạm vi). Đến mép vùng thì quay đầu.
- Mỗi loại quái di chuyển khác nhau:

| Loại quái | Cách di chuyển | Tốc độ cơ bản | Phạm vi tuần tra |
|---|---|---|---|
| Ong lính (Walker) | Đi bộ trên mặt đất | 1.6 | ±4 |
| Ong xạ thủ (Shooter) | Đi chậm, dừng lại ngắm bắn khi người chơi vào tầm 9 | 1.0 | ±2.5 |
| Ong ném bom (Bomber) | Bay trên cao, lượn lên xuống | 2.4 | ±7 |
| Ong Chúa Đen (Boss) | Bay rộng, lượn lên xuống | 2.5 (×1.4 khi dưới 50% máu) | ±10 |

- Rơi khỏi màn chơi (y < −12) thì mất một mạng.

### 3.2 Tấn công

- Quái bắn đạn, thả bom nổ, hoặc gây sát thương khi chạm vào người chơi.
- Người chơi có 3 máu mỗi mạng và 3 mạng. Bị trúng đòn thì được bất tử 1 giây; hồi sinh được bất tử 2 giây.
- Chết một mạng thì mất vũ khí nâng cấp, quay về súng thường (như Contra).
- Bom rơi xuống, nổ khi chạm đất hoặc người chơi, sát thương trong bán kính 2.

### 3.3 Vũ khí và nâng cấp

Nhặt cùng loại súng đang cầm thì tăng cấp (tối đa Lv3). Nhặt loại khác thì đổi súng và về Lv1, nên người chơi phải cân nhắc có nên đổi hay không.

| Súng | Tốc độ bắn | Hiệu ứng theo cấp |
|---|---|---|
| Thường | 0.25 s | Sát thương = cấp súng (1 / 2 / 3) |
| Liên thanh (xanh dương) | 0.10 s | Sát thương 1, lên 2 ở Lv3 |
| Tản (đỏ) | 0.35 s | 3 / 5 / 7 viên đạn xòe góc 40° |

Mọi súng đều bắn nhanh thêm 15% mỗi cấp.

### 3.4 Vật phẩm

Quái chết có xác suất rơi vật phẩm (ong lính 25%, xạ thủ 35%, ném bom 40%). Vật phẩm lơ lửng 12 giây rồi biến mất.

| Màu | Vật phẩm | Tác dụng |
|---|---|---|
| Xanh dương | Súng liên thanh | Đổi súng / tăng cấp |
| Đỏ | Súng tản | Đổi súng / tăng cấp |
| Xanh lá | Mật hồi máu | +1 máu |
| Vàng | Mạng thêm | +1 mạng |

### 3.5 Các đợt quái

Sau mỗi đợt, quái xuất hiện đợt tiếp theo với số lượng tăng dần, nhanh hơn (+15% tốc độ mỗi đợt) và trâu hơn (+1 máu cứ mỗi 2 đợt), kèm loại quái mới.

| Đợt | Ong lính | Xạ thủ | Ném bom | Boss |
|---|---|---|---|---|
| 1 | 5 | 0 | 0 | – |
| 2 | 7 | 1 | 0 | – |
| 3 | 9 | 2 | 2 | – |
| 4 | 11 | 3 | 3 | – |
| 5 (cuối) | 3 | 2 | 2 | 1 |

Công thức: ong lính = 3 + 2·đợt; xạ thủ = đợt − 1 (từ đợt 2); ném bom = đợt − 1 (từ đợt 3). Quái sinh ngoài màn hình, cách người chơi 11–14 đơn vị.

### 3.6 Điểm, thắng và thua

- Điểm: ong lính 100, xạ thủ 200, ném bom 250, Boss 3000, nhặt vật phẩm 50, hoàn thành đợt 500, thắng game 5000.
- Thắng: hạ Ong Chúa Đen ở đợt 5.
- Thua: hết 3 mạng.

## 4. Thiết kế kỹ thuật

### 4.1 Các lớp chính

| Script | Vai trò |
|---|---|
| GameManager | Điểm, mạng, đợt, trạng thái (Playing / GameOver / Won), HUD |
| PlayerController | Di chuyển, nhảy, ngắm, bắn, vũ khí, máu, hồi sinh |
| EnemyBee | Một lớp cho 4 loại quái (enum BeeKind): tuần tra, bắn, thả bom, chết, rơi đồ |
| WaveSpawner | Sinh quái theo đợt, chờ diệt hết rồi sang đợt kế |
| Bullet / Bomb | Đạn và bom, gây sát thương cho phe đối lập |
| Pickup | Vật phẩm |
| CameraFollow | Camera bám người chơi |
| IDamageable, Ground | Giao diện sát thương và đánh dấu mặt đất |
| GameInput | Đọc phím, hỗ trợ cả Input Manager cũ và Input System mới |
| BeeCommandoBuilder (Editor) | Menu tự dựng prefab và scene |

### 4.2 Luồng game

1. Khởi động: GameManager đặt 3 mạng, WaveSpawner chờ 1.5 giây.
2. Mỗi đợt: hiện banner, sinh quái lần lượt (0.6 giây mỗi con), chờ AliveCount = 0, cộng 500 điểm, nghỉ 3 giây.
3. Đợt cuối: sinh Boss cùng quái hộ tống, Boss chết thì GameManager.Win().
4. Người chơi hết mạng thì GameOver; nhấn R để nạp lại scene.

### 4.3 Va chạm

Đạn có cờ phe (người chơi hay quái) và chỉ trúng đối tượng IDamageable thuộc phe còn lại, nên đạn của quái không bắn trúng quái khác. Đạn chạm vật có Ground thì biến mất.

## 5. Kiểm thử gợi ý

- [ ] Nhảy chỉ khi đứng trên đất hoặc bục, không nhảy đôi.
- [ ] Ong lính quay đầu đúng ở hai mép vùng tuần tra.
- [ ] Xạ thủ dừng lại bắn khi vào tầm, đạn quái không trúng quái.
- [ ] Bom nổ khi chạm đất và gây sát thương trong bán kính.
- [ ] Nhặt cùng loại súng tăng cấp, khác loại thì đổi súng về Lv1.
- [ ] Chết một mạng thì súng về thường và có 2 giây bất tử.
- [ ] Số quái và độ khó tăng qua từng đợt.
- [ ] Boss đổi nhịp bắn khi dưới 50% máu; hạ Boss hiện CHIẾN THẮNG.
- [ ] Hết mạng hiện THUA CUỘC; nhấn R chơi lại bình thường.

## 6. Hướng mở rộng

Thêm âm thanh, hoạt hình sprite thật, màn chơi cuộn dài nhiều khu vực, nhiều loại súng (laser, tên lửa), lưu điểm cao, menu chính.

## 7. Hình ảnh trong game

Toàn bộ hình được vẽ sẵn thành ảnh PNG (33 file trong `Assets/Art/Sprites`):

| Nhóm | Nội dung |
|---|---|
| Người lính | Đứng, chạy (4 khung), nhảy, ngồi, ngắm lên, ngắm chéo; quay mặt theo hướng đi |
| Ong lính | 3 khung bước chân |
| Ong xạ thủ | Đội mũ giáp, vác súng, 2 khung |
| Ong ném bom | Ôm quả bom, 2 khung vỗ cánh |
| Ong Chúa Đen | Đội vương miện, gai lưng, mắt đỏ, 2 khung vỗ cánh |
| Khác | Đạn người chơi, đạn quái, bom, vụ nổ, 4 loại vật phẩm |
| Nền | Bầu trời có trăng và sao, núi xa, rừng có tổ ong, bụi hoa phía trước, đom đóm; các lớp trượt với tốc độ khác nhau |
| Địa hình | Mặt đất phủ cỏ, bục cành cây có rêu và mật ong |

