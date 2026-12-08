# Kế hoạch làm mới giao diện STM_AnNinh

## Nguyên tắc
- **Giữ nguyên** kiểu sáng/tối hiện tại: khung chính (menu trái, thanh trên) nền tối `51,53,71`; các form con nền sáng, tiêu đề/header lưới xanh `0,79,159`. Màu lấy từ `StaticPool.SilverSeaColors` và `AppTheme` (mới).
- Dùng **FontAwesome.Sharp** (đã có sẵn trong project) cho mọi biểu tượng.
- Tên mới đặt tiếng Anh (`AppButton`, `AppTheme`, `frmAccountManagement`...), tên cũ giữ nguyên.
- Giao diện viết trong file Designer, không dựng bằng code.

## Chuẩn hóa chữ
| Dùng | Không dùng |
|---|---|
| STT | Stt |
| Tên đăng nhập | Tên Đăng Nhập |
| Tên tài khoản, Tên vai trò, Số tài khoản | viết hoa mỗi từ |
| Mô tả, Vai trò, Đóng, Thêm ..., Lưu, Hủy | |
Quy tắc: chỉ viết hoa chữ cái đầu câu + danh từ riêng; viết tắt (STT, ID) viết hoa toàn bộ. Có đủ bản `en-US` qua hàm `T(vi, en)`.

## Thành phần dùng chung (đã làm)
- `Controls/AppButton.cs`: nút phẳng, bo góc 6px, hover/nhấn đổi màu, có icon. 5 kiểu: Primary (xanh), Secondary (trắng viền), Danger (đỏ), Success (xanh lá), Ghost (trong suốt).
- `Controls/AppTheme.cs`: bảng màu, `StyleDialog` (font Segoe UI 9.5, nền xám nhạt), `StyleGrid` (chỉ kẻ ngang, dòng cao 36, chọn dòng xanh nhạt), `ActionColumn` (cột icon sửa/xóa, con trỏ tay + tooltip).

## Các bước
1. **Quản trị người dùng** (đã làm, chờ duyệt): tách thành *Vai trò* và *Tài khoản*, nút Thêm phía trên danh sách, Sửa/Xóa là icon trên dòng, thêm ô tìm kiếm và lọc vai trò.
2. Hộp thoại phụ của mục 1: `frmUser` (thêm/sửa tài khoản), `frmNhomUser` (thêm/sửa vai trò), `frmXoaNhomNguoiDung`, `frmChangePassword`, `frmMessage` → dùng `AppButton`, bỏ viền tiêu đề tự vẽ cũ.
3. Nhóm Hệ thống: `frmOption`, `frmMayXuLy`, `frmKetNoiCSDL`, `frmSystemConfiguration`.
4. Nhóm Dữ liệu: `frmDanhSachNguoiCB`, danh sách biển số cảnh báo, `frmChiTietXeCB`.
5. Form báo cáo: thay `ReportUi.Button/PrimaryButton` bằng `AppButton`, dùng `AppTheme.StyleGrid`.
6. Quét lại toàn bộ chữ Stt/Title Case còn sót; xóa `frmUsers` cũ khi không còn dùng.

## Việc cần bạn xác nhận ở bước 1
- Menu "Quản trị người dùng" đổi thành **Vai trò** + **Tài khoản** (cùng quyền `user.manage`).
- `frmUsers` cũ vẫn còn trong project nhưng không còn được gọi; xóa ở bước 6.
