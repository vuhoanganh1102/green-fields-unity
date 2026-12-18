# Đồng Xanh

Game nông trại 3D cho máy tính và trình duyệt. Dự án dùng Unity 6000.7.1f1, URP, Input System, Cinemachine và UI Toolkit. Mở thư mục chứa `Assets`, `Packages` và `ProjectSettings`.

## Chạy game

Nhấn Play từ cảnh Untitled để tự chạy Boot và giữ nguyên cảnh đang chỉnh sửa. Nếu đang ở một cảnh đã lưu, có thể mở `Assets/_Project/Scenes/Boot.unity` rồi nhấn Play để vào menu. Chọn Game mới, chọn nhân vật, đặt tên nông trại và nhấn Bắt đầu.

| Thao tác | Điều khiển |
| --- | --- |
| Di chuyển, chạy | WASD, giữ Shift |
| Xoay, thu phóng | Kéo chuột phải, lăn chuột |
| Gieo bằng chuột | Đến gần ô đất trống trong phạm vi 2 m, nhấn hoặc giữ chuột trái trên ô rồi chọn Gieo dưới loại hạt muốn dùng. Esc hoặc Đóng để hủy |
| Dọn đất, tưới, thu hoạch, nhặt trứng, mở trạm | Nhấp chuột trái khi mục tiêu sáng hoặc nhấn E |
| Làm nhiều ô liên tiếp | Chọn hạt ở thanh dưới rồi giữ E khi đi qua các ô |
| Xem số lượng | Mở kho để xem hình và số lượng từng món theo tab Nông sản hoặc Sản phẩm |
| Mở kho, cài đặt | I hoặc Tab, Esc |

Khi mới chơi, đi thẳng tới hai bụi cỏ ở hàng đầu. Dọn cả hai trước khi gieo, sau đó tưới từng ô. Mũi tên trong hướng dẫn chỉ hướng tương đối theo camera. Cửa hàng ở bên trái điểm xuất phát, thùng bán ở bên phải. Đi về phía chuồng đỏ để tìm gà.

## Unity và Codex

Dự án dùng Unity MCP Server trong gói Assistant `com.unity.ai.assistant` phiên bản `2.23.0-pre.2` từ Unity Registry. Mở bằng Unity Hub hoặc `./Tools/unity.sh open`. Trong **Edit → Project Settings → AI → Unity MCP Server**, kiểm tra Unity Bridge ở trạng thái **Running**.

Trên Linux, Unity cài chương trình relay tại `~/.unity/relay/relay_linux`. Nếu dùng Codex trên máy khác, cấu hình sau khi Unity nạp xong gói.

```bash
codex mcp add unity_mcp -- "$HOME/.unity/relay/relay_linux" --mcp
codex mcp get unity_mcp
```

Mở phiên Codex mới. Khi kết nối lần đầu, kiểm tra tên và đường dẫn ứng dụng trong **Pending Connections** rồi chọn **Allow** cho Codex mà bạn vừa chạy. MCP có thể sửa dự án và thực thi mã trong Editor. Chỉ cấp quyền cho ứng dụng tin cậy. Thử yêu cầu Codex đọc tên scene đang mở để kiểm tra kết nối.

Unity đã đánh dấu MCP Server là tính năng cũ trong tài liệu của gói này. Kiểm tra khả năng hỗ trợ trước khi nâng phiên bản Assistant.

## Kiểm thử và xuất Web

Cài Web Build Support đúng phiên bản. Khi dùng các lệnh dưới đây, đóng Editor đang mở cùng thư mục. Đặt biến môi trường `UNITY_EDITOR` nếu Unity nằm ngoài thư mục chuẩn của Hub trên Linux.

```bash
./Tools/unity.sh prepare
./Tools/unity.sh EditMode
./Tools/unity.sh PlayMode
./Tools/unity.sh web
python3 -m http.server 8080 --bind 127.0.0.1 --directory Builds/Web
```

Xem [bản chạy cục bộ](http://127.0.0.1:8080/). Đưa toàn bộ nội dung `Builds/Web` lên dịch vụ lưu trữ tĩnh có hỗ trợ MIME `application/wasm`. Giữ nguyên đường dẫn và tên miền khi cập nhật để giữ dữ liệu lưu trên trình duyệt. Có thể dùng **Green Fields → Build Web** trong Editor. Nhật ký và kết quả test dòng lệnh nằm ở `Logs`.

## Dữ liệu

- Sửa `Assets/_Project/Data/Balance.json`, chạy **Green Fields → Prepare project** để nhập lại cấu hình vào ScriptableObject. Lệnh này cũng tạo lại hai prefab người chơi, cập nhật pipeline và danh sách scene.
- Bản lưu `save_slot0.json` trong `Application.persistentDataPath` dùng mốc UTC cho cây, gà, máy và đơn. Web lưu trong IndexedDB của trình duyệt. Xoá dữ liệu trang sẽ xoá tiến trình.
- Để hoàn thành hướng dẫn trước lần mua đầu tiên, người chơi nhận thêm hai hạt lúa mì. Từ cấp 5 có thể mua dụng cụ bổ sung với giá 10 xu mỗi món. Hạt và dụng cụ không chiếm chỗ trong hai kho.
- Mô hình được dựng bằng hình khối và mã C#. Âm báo được tổng hợp lúc chạy. Giấy phép phông DejaVu Sans nằm trong `Assets/_Project/Art/DejaVu-LICENSE.txt`.

## Đồ họa low-poly

[Toàn cảnh](Farm.png) · [Góc nhìn từ ruộng](Field.png)

Mô hình được dựng trực tiếp khi chạy bằng C# trong `Assets/_Project/Scripts/Player`. `Art.cs` tạo các mesh dùng chung với từng mặt phẳng có pháp tuyến riêng. `FarmDecor.cs` dựng nhà kho, silo, máy kéo, cối gió, cây táo, kiện rơm, bù nhìn và các giai đoạn của cây trồng. `FarmView.cs` bố trí cảnh và các điểm tương tác. Mở Boot và nhấn Play để xem.

Phong cách tham khảo [Low Poly Farm Pack của reodesuxz](https://reodesuxz.itch.io/low-poly-farm-pack). Các mô hình trong dự án được dựng riêng. Nhà kho, silo, bù nhìn, máy kéo và cối gió ngoài sân là vật trang trí.
