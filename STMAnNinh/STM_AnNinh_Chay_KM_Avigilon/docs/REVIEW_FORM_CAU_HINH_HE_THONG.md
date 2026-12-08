# Review — form Cấu hình hệ thống (frmSystemConfiguration)

Ngày: 2026-12-08 · Nhánh: `postgresql-migration` · Phạm vi: phần chưa commit của
`FaceRecognition/Forms/Setup/frmSystemConfiguration.cs` (+ `.designer.cs`), cùng các hàm nó gọi:
`Configuration.CameraConfig.cs` (`LuuOHienThiCamera`, `DoiMayXuLy`), `CameraRepository.SaveDisplaySlots`,
`MainForm.Menu.cs` (`MoThietLapHeThong`), `MainForm.LuoiCamera.cs` (`XepOCamera`).

Các thay đổi được review:
1. Bỏ hộp thông báo sau khi bấm **Thêm camera**.
2. Ô chọn **vị trí hiển thị** (`row.O`) trên từng dòng camera, lưu vào `tbl_cameras.display_slot`.
3. Đổi **máy xử lý** bằng combobox `cboMayXuLy` (thay `numIDMayTinh`), ghi `connection.json` rồi hỏi khởi động lại.

Chưa build, chưa chạy thử: các nhận xét dưới đây là đọc code.

---

## Mức cao — nên sửa

### 1. Thêm / xóa camera làm mất các lựa chọn chưa lưu trên các dòng khác
`btnAddCamera_Click` và `XoaCamera` gọi `HienThiDanhSachCamera()`, hàm này hủy và dựng lại **toàn bộ** dòng từ
`AppState.configs`. Những gì người dùng đã đổi nhưng chưa bấm **Lưu** bị mất mà không có thông báo:
- ô hiển thị (`row.O`) — **mới phát sinh** với tính năng ô hiển thị;
- dấu tick bật/tắt camera (`row.Check`) — lỗi có từ trước.

Ví dụ: chọn Camera 01 → "Ô 3", bấm **Thêm camera** → Camera 01 quay lại "Ô: tự động". Trước đây còn có hộp
thông báo làm người dùng dừng lại; giờ đã bỏ hộp đó nên việc mất lựa chọn càng khó nhận ra.

**ĐÃ SỬA (2026-12-08):** `CameraRow` giữ đối tượng `Camera` của dòng (`row.Cam`). `HienThiDanhSachCamera`
ghi tạm `Check.Checked` / `O.SelectedIndex` của các dòng cũ theo đối tượng camera (không theo số thứ tự, vì xóa
làm các dòng sau dồn lên) rồi áp lại sau khi dựng. Build Release x64 không lỗi; chưa chạy thử giao diện.

### 2. Mất lời nhắc "cần khởi động lại" khi thêm camera
**KHÔNG LÀM** — người dùng chọn không hiển thị lời nhắc khi thêm camera.

Hộp thông báo vừa bỏ là chỗ duy nhất nói với người dùng rằng (a) phải bấm **Thiết lập** để chọn nguồn video và
(b) cần khởi động lại phần mềm. Camera mới tạo ở trạng thái `Enable = false`, nguồn rỗng.
- Nếu thực tế không cần khởi động lại nữa (MainForm tự `StartCamera` khi đóng form) thì không sao, nhưng nên
  sửa luôn câu "Cần khởi động lại phần mềm để áp dụng" trong hộp xác nhận xóa cho khớp.
- Nếu vẫn cần: nên có gợi ý không chặn thao tác, ví dụ ô thông tin của dòng mới hiển thị
  "Chưa cấu hình — bấm Thiết lập" và cuộn tới / làm nổi dòng mới (`pnlCameraRows.ScrollControlIntoView`).

---

## Mức trung bình

### 3. `DoiMayXuLy` có thể không làm gì nhưng form vẫn báo đã đổi
`DoiMayXuLy` thoát im lặng khi `DatabaseBootstrap.Current == null` hoặc `connection.json` đã mang đúng mã máy
đó. `btnSaveLane_Click` vẫn đặt `MayXuLyMoi` và đóng form → MainForm hỏi "Đã đổi máy xử lý… Khởi động lại?"
dù không có gì được ghi. Nên để `DoiMayXuLy` trả về `bool` (hoặc ném lỗi) và chỉ đặt `MayXuLyMoi` khi đã ghi.

### 4. Ô đã lưu nằm ngoài lưới hiện tại bị xóa âm thầm khi Lưu
`TaoDongCamera`: nếu `display_slot >= MainForm.maxCamera` (lưới vừa thu nhỏ ở Tùy chọn) thì combobox hiện
"Ô: tự động"; bấm **Lưu** (kể cả chỉ để đổi việc khác) ghi `null` đè lên ô đã đặt. Có thể chấp nhận, nhưng nếu
muốn giữ thì chỉ ghi `display_slot` cho những dòng người dùng thực sự đổi (so với giá trị lúc nạp).

### 5. `NapDanhSachMay` là `async void`, phần sau `await` không có try/catch
Sau `await`, nếu `cboMayXuLy` lỗi (ví dụ form đang đóng: `IsDisposed` chưa true nhưng handle đã hủy) thì ngoại lệ
đi thẳng lên `SynchronizationContext` và có thể làm sập ứng dụng. Nên bọc toàn bộ thân hàm trong try/catch
và kiểm tra thêm `IsDisposed || Disposing || !IsHandleCreated`.

---

## Mức thấp / nhỏ

6. **ToolTip bị rò rỉ**: mỗi lần dựng dòng tạo 2 `new ToolTip()` (nút ✕ và combobox ô) không bao giờ dispose;
   thêm/xóa camera nhiều lần thì tích lũy. Dùng một `ToolTip` chung của form (khai báo trong Designer).
7. **`oHienThiCamera` giữ ID camera đã xóa**: vô hại (không còn camera nào mang ID đó) nhưng có thể xóa khóa
   trong `XoaCamera` cho sạch.
8. **Kiểm tra trùng ô** chỉ báo nhóm trùng đầu tiên; đủ dùng, nhưng có thể gom tất cả nhóm vào một thông báo.
9. **Lưu thành công không có phản hồi** khi không đổi máy (form vẫn mở, không báo gì) — có từ trước, cân nhắc
   đóng form hoặc hiện trạng thái "Đã lưu" trên nhãn.
10. Quy tắc dự án: layout nên nằm trong `.Designer.cs`. Combobox ô và nút ✕ được tạo động vì số dòng động —
    hợp lý, nhưng các hằng số kích thước (`choNutXoa = 32`, `choO = 100`) nên lấy theo control mẫu trong Designer
    thay vì số cứng, để đổi DPI / font không bị lệch.

---

## Phần đã ổn

- Thứ tự lưu: `SaveCameraConfigFile()` trước rồi mới `LuuOHienThiCamera` — camera mới đã có ID nên ô được ghi đúng.
- `SaveDisplaySlots` lọc theo `machine_id`, chạy trong transaction; lỗi được log và báo người dùng.
- Đổi máy chỉ ghi `connection.json`, không đổi `DatabaseBootstrap.Current` giữa phiên → không lẫn camera hai máy.
- Người dùng không bấm Yes ở hộp xác nhận đổi máy thì combobox được trả về máy hiện tại.
- Trong lúc đang đọc danh sách máy, `cboMayXuLy` bị khóa và mục tạm mang ID máy hiện tại → bấm Lưu lúc này
  không vô tình đổi máy.
- `XepOCamera` bỏ qua ô ngoài lưới / ô đã bị chiếm, camera còn lại lấp ô trống — không có trường hợp mất camera.
- Bỏ hộp thông báo khi thêm camera: hàm vẫn đúng (`n` còn dùng cho `TaoCameraTrong`), không ảnh hưởng luồng khác.

## Đề xuất thứ tự xử lý
1. Mục 1 (giữ lựa chọn chưa lưu khi thêm/xóa) — kèm gợi ý không chặn cho mục 2.
2. Mục 3 và 5 (sửa nhỏ, tránh báo sai / crash).
3. Các mục còn lại khi tiện.
