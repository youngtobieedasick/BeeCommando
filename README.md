# BEE Commando

Game bắn súng chạy ngang 2D (run-and-gun, kiểu Contra) làm bằng **Unity 6** và C#.
Bạn vào vai một chiến binh loài người đầu thắt khăn đỏ, bảo vệ ngôi làng của loài ong trước bầy ong đen hung hãn.

![Ảnh ghép minh họa giao diện](docs/preview.png)

*Ảnh trên là ảnh ghép từ các sprite để minh họa giao diện, không phải ảnh chụp trực tiếp từ game.*

## Giới thiệu

Một ngôi làng của loài ong sống hòa bình suốt nhiều thế kỷ. Một ngày nọ, bầy ong đen từ vùng tối xuất hiện, phá tổ, cướp mật, gieo rắc cái chết. Lần này, một chiến binh đứng lên chiến đấu: vượt qua từng đợt ong địch, nhặt vật phẩm nâng cấp súng và hạ gục Ong Chúa Đen.

## Tính năng

- 5 đợt quái, số lượng tăng dần, quái nhanh và trâu hơn; đợt cuối là boss
- 4 loại quái: ong lính, ong xạ thủ, ong ném bom, Ong Chúa Đen
- 3 loại súng (thường, liên thanh, tản) nâng được 3 cấp; nhặt thêm vật phẩm hồi máu, thêm mạng
- Người lính có hoạt ảnh chạy, nhảy, ngồi (vẫn đi được), ngắm lên và ngắm chéo
- Nền nhiều lớp trượt theo camera: trời đêm, trăng, núi, rừng có tổ ong, hoa, đom đóm
- Toàn bộ hình ảnh được sinh bằng chương trình, không cần tải asset ngoài

## Điều khiển

| Phím | Hành động |
|---|---|
| A / D hoặc ← / → | Đi trái / phải |
| Space | Nhảy |
| J hoặc Z (giữ) | Bắn |
| W / ↑ | Ngắm lên (vừa đi vừa giữ thì bắn chéo) |
| S / ↓ | Ngồi, vẫn đi được để nhặt vật phẩm |
| R | Chơi lại khi thắng hoặc thua |

## Cách chạy

Repo này chỉ chứa thư mục `Assets` và công cụ, không chứa `ProjectSettings` hay `Packages`, nên cần tạo project Unity rồi chép vào.

1. Cài **Unity Hub** và Unity 6 (hoặc 2022.3 LTS).
2. Tạo project mới bằng mẫu **Universal 2D** hoặc **2D (Built-In Render Pipeline)**. Không chọn "2D Platformer Microgame" vì mẫu đó có sẵn script `PlayerController` trùng tên.
3. Chép các thư mục `Art`, `Editor`, `Scripts` trong `Assets` của repo vào `Assets` của project (chỉ chép một lần, tránh bị trùng thành `Scripts 1`, `Art 1`).
4. Chờ Unity biên dịch xong, chọn menu **BEE Commando → Build Demo Scene**.
5. Bấm **Play**.

## Cấu trúc repo

```
Assets/
  Art/Sprites/   33 ảnh PNG: người lính, quái, đạn, bom, vật phẩm, nền, đất, bục
  Scripts/       GameManager, PlayerController, PlayerVisual, EnemyBee, WaveSpawner, ...
  Editor/        BeeCommandoBuilder.cs  (menu dựng scene)
Tools/
  gen_sprites.py   vẽ lại toàn bộ ảnh (không bắt buộc)
docs/
  GAME_DESIGN.md   phân tích và thiết kế game
```

## Tài liệu

Mô tả game, quy luật chơi (di chuyển, tấn công, vật phẩm, các đợt quái, điểm số), thiết kế kỹ thuật và danh sách kiểm thử nằm trong [docs/GAME_DESIGN.md](docs/GAME_DESIGN.md).

## Thay hình bằng ảnh của bạn

Thay file PNG trong `Assets/Art/Sprites` bằng ảnh khác, giữ nguyên tên file, rồi bấm lại **BEE Commando → Build Demo Scene**. Kích thước gợi ý: người lính và quái 256×256 px, quay mặt sang phải, chân sát đáy ảnh.

Muốn vẽ lại bộ ảnh mặc định: cài Python 3, chạy `pip install pillow numpy`, rồi `python Tools/gen_sprites.py` ở thư mục gốc.

## Lỗi thường gặp

- **Không thấy menu BEE Commando**: còn lỗi biên dịch, mở tab Console để xem. Lỗi `already defines a member` thường do chép trùng thư mục.
- **Cảnh báo `velocity is obsolete` (Unity 6)**: chỉ là cảnh báo, game vẫn chạy.
- **Màn hình Game xanh trơn**: chưa chạy Build Demo Scene hoặc chưa mở scene `Assets/Scenes/Level1`.
