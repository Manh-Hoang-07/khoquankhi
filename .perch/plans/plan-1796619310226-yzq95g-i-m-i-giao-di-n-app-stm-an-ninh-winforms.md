## Đánh giá hiện trạng

App là **WinForms C# (.NET Framework)**, ~60 form, đã có nền tảng tốt để làm lại giao diện mà không phải đập đi xây lại:

- **Đã có**: FontAwesome icon buttons, custom titlebar (ButtonZ/MinMaxButton, panel tối RGB 25,31,...), status bar xanh dương (13,108,182), custom MessageBox riêng (SilverSeaMessageBox), bộ control tùy biến (ButtonZ, panelAnNinh...).
- **Vấn đề khiến app trông "cổ, cứng nhắc"**:
  1. **Font lỗi thời**: chủ yếu *Microsoft Sans Serif* (14 chỗ) và *Arial* — chữ nét thô, spacing cũ.
  2. **Màu sắc rải rác, không nhất quán**: 141 chỗ `Color.FromArgb` cứng trực tiếp trong code, không có theme tập trung; cam, tím, xanh dương trộn lẫn (leftBoderBtn cam, iconCurrentChildForm MediumPurple, statusbar xanh).
  3. **Không có Dark Mode** — app giám sát camera chạy 24/7 trên màn hình tối nhưng nền trắng gay mắt.
  4. **DataGridView mặc định** (9 form dùng grid) — kẻ sọc xám, header cũ, đây là thứ "cổ" thấy rõ nhất khi dùng hằng ngày.
  5. **MessageBox lẫn lộn**: chỗ dùng SilverSeaMessageBox, chỗ vẫn `MessageBox.Show` mặc định của Windows.
  6. Form login nền trắng trơn, không có chiều sâu; các form Setup nhiều tab controls chen chúc.

## Kế hoạch — làm theo đợt, mỗi đợt app vẫn chạy được

### Đợt 1: "Hệ thống thiết kế" + nhận diện nhanh (impact lớn nhất, rủi ro thấp)
- Tạo `ThemeManager.cs` + `AppTheme.cs` (màu, font, spacing tập trung, đổi theme运行时 không cần restart).
- Palette mới: dark theme làm mặc định (nền #1E1E2A / #252B36 chữ #E8EAED, accent xanh #2F81F7), light theme kế thừa tông hiện tại nhưng thống nhất.
- Font toàn app → **Segoe UI** (có sẵn trên Windows, chỉ thay tên font trong designer/resx).
- Class `GridStyler.cs`: style thống nhất cho mọi DataGridView (row hover, header dark, bo góc, selection accent) — 1 hàm áp cho 9 form grid.
- Thống nhất MessageBox: route hết về SilverSeaMessageBox, nâng cấp nó (icon FontAwesome, bo góc, nút accent).

### Đợt 2: Frame chính (MainForm + Login) — bộ mặt của app
- LoginForm: nền gradient/ảnh mờ, bo góc, input có icon, trạng thái lỗi ngay trong form (không MessageBox), nút Đăng nhập accent lớn.
- MainForm: side menu dark liền mạch với titlebar, hover/active state mượt, icon FontAwesome đã có sẵn chỉ đổi màu nền; statusbar đồng bộ palette, thêm đồng hồ + trạng thái camera rõ ràng.
- Titlebar: gộp màu với menu thành 1 khối thống nhất.

### Đợt 3: Các màn làm việc chính
- 9 form danh sách (Employee, Vehicle, Điểm GS, Cảnh báo...): áp GridStyler + toolbar thống nhất (tìm kiếm, import, filter).
- Form Setup/Cấu hình: nhóm control lại theo section card, tăng spacing.
- Panel camera (panelAnNinh, FaceInfoPanel): viền trạng thái màu theo kết quả nhận diện, thông tin hiển thị rõ hơn.

### Đợt 4 (tùy chọn, sau khi nghiệm thu)
- Dark/Light toggle trong menu Hệ thống, nhớ lựa chọn vào config.
- Tooltip + icon hướng dẫn cho các nút khó hiểu.
- Thông báo toast góc màn hình thay弹窗 cảnh báo khi đang chạy.

## Cách làm việc
- Mỗi đợt là 1 commit/PR riêng, build + chạy thử trên máy trước khi chuyển đợt sau.
- Không đụng logic: chỉ lớp presenter/UI (designer, Controls, ThemeManager mới); MQTT, worker, DB không sửa.
- Ưu tiên designer code sinh ra bằng tay có kiểm soát (sửa .Designer.cs + .resx), tránh kéo-thả Designer để không sinh diff rác.

## Câu hỏi cần bạn chốt trước khi làm
1. **Dark hay Light làm mặc định?** (Tôi đề xuất dark — app giám sát chạy 24/7)
2. **Màu thương hiệu**: giữ tông xanh dương hiện tại (13,108,182) làm accent, hay đổi?
3. Làm **tất cả 4 đợt** hay chỉ Đợt 1+2 trước để bạn xem thử?