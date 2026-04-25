# Huong dan chay ngay (Tieng Viet)

Ban co the choi duoc ngay voi level tu sinh, khong can gan tay tung object.

## 1) Tao project Unity 2D

- Mo Unity Hub
- Tao project moi theo template 2D (Built-In Render Pipeline)
- Khuyen nghi Unity 2021.3 LTS tro len

## 2) Copy du lieu vao project

- Copy toan bo thu muc nay vao project Unity
- Hoac copy it nhat 2 thu muc sau:
  - Assets
  - docs

## 3) Chay game

- Mo mot scene bat ky (co the de scene rong)
- Bam Play
- Script AutoPlatformerRuntimeBootstrap se tu tao:
  - Player
  - Camera follow
  - Ground/platform
  - Coin
  - Hazard
  - Enemy patrol
  - Checkpoint
  - Goal
  - HUD TextMeshPro + panel win/lose
  - Menu chinh + chon man

## Dieu kien thang/thua

- Thang: an het coin va cham cot dich mau xanh
- Thua: mat het mang
- Hoan thanh man se mo khoa man tiep theo
- He thong tu luu best time tung man

## Dieu khien

- A/D hoac mui ten trai/phai: di chuyen
- Space: nhay
- Esc: mo/tat menu chinh

## Neu khong thay game tu sinh

- Kiem tra script co nam dung duong dan:
  - Assets/Scripts/Bootstrap/AutoPlatformerRuntimeBootstrap.cs
- Kiem tra Console co loi compile hay khong
- Neu scene da co san PlayerController2D thi auto-bootstrap se khong tao de tranh ghi de scene ban

## Da nang cap trong ban hien tai

- Co animation runtime cho player, enemy, coin
- HUD da chuyen sang TextMeshPro
- Da co menu chinh va chon 3 man choi
- Co luu tien trinh mo khoa man va best-time bang PlayerPrefs
