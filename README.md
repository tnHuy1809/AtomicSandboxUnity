
# Atomic Sandbox

Sandbox 3D viết bằng Unity (C#) để thả hạt, nguyên tử, ion, phân tử và xem chúng tương tác. Thang đo chính là Å và femto giây.

> Đây là mô phỏng minh họa. Nhiều mô hình chỉ gần đúng, không dùng cho nghiên cứu định lượng.

## Tính năng

- Lực Coulomb và chuyển động của hạt trong buồng 3D
- Liên kết phân tử, ion hóa, photon
- Hiển thị điện trường
- Xem đám mây electron và hạt nhân (scene `AtomReal`)

## Mở dự án

1. Trong Unity Hub, chọn **Add** và trỏ tới thư mục `My project`.
2. Mở scene `Assets/Scenes/SampleScene.unity`.
3. Bấm **Play**.

Thử nhanh: thả một proton và một electron, xem chúng hút nhau.

## Điều khiển (sandbox)

| Phím / chuột                        | Tác dụng                              |
| ------------------------------------- | --------------------------------------- |
| `W` `A` `S` `D`, `E`, `X` | Di chuyển camera                       |
| Giữ chuột phải + rê               | Xoay camera                             |
| Con lăn                              | Zoom                                    |
| Click, `Ctrl` + click               | Chọn một hoặc nhiều hạt            |
| Giữ chuột trái + kéo              | Di chuyển hạt                         |
| `Delete`                            | Xóa hạt đã chọn                    |
| `Space`                             | Tạm dừng / tiếp tục                 |
| `Q`                                 | Bật / tắt Launch Mode                 |
| `1` / `2`                         | Xem phân tử / nguyên tử đang chọn |
| `Esc` (trong AtomReal)              | Quay lại sandbox                       |

## Cấu trúc chính

| Thành phần                | Vai trò                                        |
| --------------------------- | ----------------------------------------------- |
| `Particle`                | Dữ liệu một hạt, có `Drift` và `Kick` |
| `DragDrop`                | Tạo, xóa hạt, giữ danh sách hạt           |
| `ParticleSimulation`      | Tính lực và cập nhật theo Leapfrog         |
| `ParticleView`            | Vẽ hạt lên màn hình                        |
| `Assets/Resources/*.json` | Dữ liệu hạt, nguyên tử, phân tử          |

## Giới hạn

- Phản ứng hóa học tổng quát chưa được mô phỏng đầy đủ.
- Chưa có lực từ, cơ chế dung môi và mạng tinh thể.
