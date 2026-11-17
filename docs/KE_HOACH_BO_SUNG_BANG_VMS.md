# Đối chiếu DB `vms` (PostgreSQL) với DB `DBSTMANNINH_KhoQuanKhi` (SQL Server) và kế hoạch bổ sung

- **Ngày:** 17/11/2026. **Trạng thái:** kế hoạch. Đã đọc cả hai DB (chỉ đọc); **chưa sửa gì** trong `vms`, trong DB SQL Server hay trong code.
- **Bản trước của tài liệu này chưa đủ:** chỉ so sánh các bảng ứng dụng Avigilon đang dùng và dựa nhiều vào hiểu biết về code. **Bản này đối chiếu toàn bộ DB** bằng script, từng cột một.
- **Bảng ánh xạ chi tiết từng cột:** [`docs\db\vms\mapping_sqlserver_to_vms.csv`](db/vms/mapping_sqlserver_to_vms.csv) (753 dòng: bảng nguồn, cột nguồn, kiểu, đích trong `vms`, trạng thái).

---

## 1. Cách đối chiếu và phạm vi

- **Nguồn:** SQL Server cục bộ `DBSTMANNINH_KhoQuanKhi`: **29 bảng** (không tính các bảng event theo tháng trùng cấu trúc, lấy bảng tháng 11/2026 làm đại diện cho 6 loại event) = **753 cột**. Collation `SQL_Latin1_General_CP1_CI_AS`, 3 trigger (chỉ dọn dữ liệu cũ ở 3 bảng của dự án khác).
- **Đích:** PostgreSQL `vms`: 36 bảng + 6 partition vector, 456 cột, 73 hàng cấu hình `tbl_system_configs`.
- **Cách làm:** với mỗi cột nguồn, tôi chọn đích trong `vms` (cột sẵn có / khóa JSON / hàng cấu hình / bảng mới / bỏ / suy ra), rồi **script kiểm tra đích có thật sự tồn tại trong `vms`**. Cột nguồn chưa ánh xạ: **0**.
- **Chưa làm:** đối chiếu **giá trị dữ liệu** (nguồn gần như trống: `tblDiemGS` 17, `tblCanhBaoTu` 490, `tblCommandString` 2.646, `tblUser` 3, `tblLichMoCua` 2; mọi bảng event 0 dòng; `vms` cũng trống phần camera/event/người).
- **Các lựa chọn ánh xạ là đề xuất của tôi**, không phải sự thật có sẵn; các điểm chưa chắc ghi **[CẦN XÁC NHẬN]** ở mục 9.
- **Quy tắc tên cột (đã chốt): mọi cột trong PostgreSQL dùng `snake_case` chữ thường**, kể cả cột mới thêm, giống `vms` (`created_at`, `monitoring_point_id`, `is_locked`…). Tên cột nguồn kiểu `PascalCase`/tiếng Việt (`NgayPhatLenhTruyTim`, `IsKhoaNhanVien`) được đổi sang tên tiếng Anh `snake_case` (`wanted_issued_at`, `is_locked`). Đã kiểm tra bằng script: **120/120 tên cột đích trong bảng ánh xạ đúng `snake_case`**. Khóa bên trong cột `jsonb` (`ai_data`…) vẫn theo `camelCase` như `vms` hiện có (`faceName`, `plateNumber`), vì đó là khóa JSON chứ không phải cột; nếu muốn đổi sang `snake_case` thì phải đồng bộ với server VMS **[CẦN XÁC NHẬN]**.
- **Hệ quả:** schema trước đó của DB `dbstmanninh` (giữ nguyên hoa/thường kiểu SQL Server, `docs\db\pg\01..04` và `IdentifierQuoter`) **không còn là đích**; xem mục 10.

---

## 2. Kết quả tổng hợp

| Trạng thái | Số cột nguồn | Ý nghĩa |
|---|---|---|
| Đã có sẵn trong `vms` (cột trực tiếp) | 88 | không cần làm gì (có thể phải đổi kiểu giá trị, mục 5) |
| Vào cột JSON sẵn có (`ai_data`, `config_json`) | 125 | không cần thêm cột |
| **Thiếu cột trong bảng `vms` đã có** | **71** (43 cột khác nhau) | mục 4 |
| **Thiếu hàng cấu hình** `tbl_system_configs` | **52** (51 khóa khác nhau) | mục 6 |
| **Cần bảng mới** | **199** cột nguồn → **tối đa 8 bảng đích** | mục 3 |
| Suy ra / ETL / bỏ | 13 / 14 / 191 | mục 7 |

**Kết luận ngắn:** `vms` đã bao phủ phần lõi (người dùng, vai trò, log, người/khuôn mặt, biển số, sự kiện, cấu hình). Việc còn thiếu gồm: **3 bảng mới cho ứng dụng nhận dạng** (`tbl_monitoring_points`, `tbl_door_schedules`, `tbl_lookup_items`), **42 cột bổ sung** ở 5 bảng, **51 khóa cấu hình**, và (nếu chuyển cả các dự án khác) **tối đa 3 bảng nữa** cho tủ kỹ thuật/giám sát máy tính/phân tích video.

---

## 3. Bảng còn thiếu trong `vms`

### 3.1 Cho ứng dụng nhận dạng (Avigilon): **bắt buộc**
| Bảng mới | Thay cho | Cột nguồn | Ghi chú |
|---|---|---|---|
| `tbl_monitoring_points` | `tblDiemGS` (17 dòng), `tblDiemGiamSat` (10 dòng, bản cũ của dự án khác) | 47 | điểm giám sát: mã điểm/hướng, địa chỉ hành chính, GPS, IP, thư mục ảnh |
| `tbl_door_schedules` | `tblLichMoCua` (2 dòng) | 12 | lịch mở cửa; 7 cột JSON `Thu2…ChuNhat` gộp thành một cột `schedule jsonb` |
| `tbl_lookup_items` | 5 danh sách JSON trong `tblOption` (`ListPhongBan`, `ListChucVu`, `ListNhom`, `ListDiaDiem`, `ListGhiChuXuLyCanhBao`) | 5 | danh mục chọn. Phương án rẻ hơn: để dạng JSON trong `tbl_system_configs` (nhóm `LOOKUP`), khỏi thêm bảng |

### 3.2 Cho các dự án khác trong cùng DB (giai đoạn sau, không thuộc Avigilon)
| Bảng nguồn | Dùng bởi | Đề xuất |
|---|---|---|
| `tblTuKyThuat` (3 dòng: tủ kỹ thuật, 6 đầu vào báo động, 6 camera, IP bộ IO) | giám sát tủ/kho | **`tbl_cabinets`**: `cabinet_code`, `name`, `io_device_id` (→ `tbl_io_devices` sẵn có), `alarm_inputs jsonb`, `camera_ids jsonb` (6+6 nhóm cột lặp chuyển thành JSON, đúng kiểu `tbl_io_devices.channels`) |
| `tblCanhBaoTu` (490 dòng), `tblCanhBaoMayTinh` (0) | cảnh báo tủ / máy tính | **Không cần bảng riêng**: là sự kiện hệ thống/IO; `vms` ghi sự kiện thiết bị IO vào `tbl_events` (`alarm_type=2`, `ai_category='system'`, chi tiết ở `custom_data`). Nếu muốn giữ bảng riêng: `tbl_cabinet_alarms`, `tbl_computer_alarms`. |
| `tblMayTinhGiamSat` (1 dòng: CPU, RAM, mạng, ổ đĩa, 3 phần mềm) | giám sát máy tính | **`tbl_monitored_computers`** (`vms` chỉ có `tbl_sites.last_heart_beat`, không có chỉ số CPU/RAM/đĩa/mạng). Nên đổi cột chuỗi `"34%"`, `"0.1 Mbps"` thành số. |
| `tblEventLogVideoKM/BS` + `…Temp` (4 bảng cùng cấu trúc, 0 dòng) | phân tích video offline (không có trong code Avigilon) | **`tbl_video_analysis_logs`** một bảng, thêm cột `analysis_type` (`face|plate`) và `status` thay cho bốn bảng. Hoãn đến khi xác nhận còn dùng. |

---

## 4. Cột còn thiếu trong các bảng `vms` đã có (43 cột)

### 4.1 `tbl_face_people` — thay `tblNhanVien` (22 cột)
Đã có tương đương: `person_id`, `id_number`, `name`, `gender`, `phone`, `department`, `note`, `status`, `category`, `known_threshold` (+ `tbl_face_samples.image_path/crop_path` cho ảnh).

| Cột cần thêm (đề xuất) | Kiểu | Lấy từ `tblNhanVien` |
|---|---|---|
| `birth_year` | varchar(10) | `NamSinh` (chỉ có năm, không phải ngày đầy đủ) |
| `address` | varchar(400) | `DiaChi` |
| `employee_code` | varchar(100) | `MaSoNhanVien` |
| `position` | varchar(400) | `ChucVu` |
| `unit` | varchar(400) | `DonVi` |
| `person_group` | varchar(400) | `Nhom` |
| `alias` | varchar(400) | `BietDanh` |
| `case_note` | varchar(400) | `VuViec` |
| `wanted_issued_at` | timestamp | `NgayPhatLenhTruyTim` |
| `wanted_unit` | varchar(400) | `DonViTruyTim` |
| `wanted_reason` | varchar(400) | `LyDoTruyTim` |
| `alert_unit` | text | `DonViCanCanhBao` |
| `list_group_name` | varchar(400) | `BlackListGroupName` + `WhiteListGroupName` |
| `description` | text | `Description` (nguồn có cả `GhiChu` → `note` và `Description`) |
| `is_locked` | boolean NOT NULL DEFAULT false | `IsKhoaNhanVien` |
| `is_door_restricted` | boolean NOT NULL DEFAULT false | `IsGioiHanMoCua` |
| `door_camera_ids` | jsonb | `ListIndexCameraMoCua` (số thứ tự camera → mảng `camera_id` uuid) |
| `door_schedule_id` | uuid | `IDLichMoCua` (→ `tbl_door_schedules`) |
| `ad_account` | varchar(100) | `ADAcount` |
| `plate_number` | varchar(100) | `BienSo` |
| `repeat_count_limit` | integer | `SoLanNhanDangLapLai` |
| `skip_variance_compare` | boolean | `KhongSoSanhSaiLech` |

Không cần cột: `NguongChonTrackbarDoiChieu` (suy ra từ `known_threshold`; **[CẦN XÁC NHẬN]**), `BlackList/WhiteList` (→ `category`), `FileAnhKhuonMatChinh/ThongTinKhuonMat` (→ `tbl_face_samples`).

### 4.2 `tbl_plate_list` — thay `tblVehicle` (16 cột)
| Cột cần thêm | Kiểu | Lấy từ `tblVehicle` |
|---|---|---|
| `vehicle_model` | varchar(200) | `VehicleModel` |
| `vehicle_group` | varchar(200) | `VehicleGroup` |
| `vehicle_detail` | text | `VehicleDetailInfo` |
| `owner_code` | varchar(100) | `OwnerCode` |
| `owner_birthday` | date | `OwnerBirthday` |
| `owner_sex` | varchar(10) | `OwnerSex` |
| `owner_address` | text | `OwnerAddress` |
| `owner_group` | varchar(200) | `OwnerGroup` |
| `owner_company` | varchar(200) | `OwnerCompany` |
| `owner_detail` | varchar(255) | `OwnerDetailInfo` |
| `person_group` | varchar(400) | `Nhom` |
| `wanted_issued_at` / `wanted_unit` / `wanted_reason` / `alert_unit` | timestamp / varchar(400) / varchar(400) / text | `NgayPhatLenhTruyTim` / `DonViTruyTim` / `LyDoTruyTim` / `DonViCanCanhBao` |
| `list_group_name` | varchar(400) | `BlackListGroupName` + `WhiteListGroupName` |

### 4.3 Các bảng khác
| Bảng `vms` | Cột thêm | Lý do |
|---|---|---|
| `tbl_events` | `monitoring_point_id uuid NULL` (+ index `(monitoring_point_id, event_time DESC) WHERE monitoring_point_id IS NOT NULL`) | thay cặp `MaSoDiemGS/MaSoHuongGS` của 6 loại event |
| `tbl_cameras` | `monitoring_point_id uuid NULL` | gắn camera vào điểm giám sát |
| `tbl_logs` | `user_full_name varchar(100)`, `note varchar(255)` | `tblLog.TenDayDu`, `tblLog.GhiChu` (`vms` chỉ có `user_name`, `description`). Có thể bỏ nếu chấp nhận gộp vào `description`. |
| `tbl_recording_files` | `duration_seconds integer` | `tblRecGhiHinh.DoDai` (chỉ cần nếu chuyển module ghi hình của dự án khác) |
| `tbl_roles` | `app_permissions jsonb NULL` | quyền chi tiết của ứng dụng (xem/thêm/sửa/xóa theo từng phân hệ), **không nhét được vào `feature_permissions`** (mục 6, 8b) |

**Không cần thêm cột** ở: `tbl_users`, `tbl_user_roles`, `tbl_licenses`, `tbl_camera_ai_mappings`, `tbl_face_samples`.

---

## 5. Cột có sẵn nhưng khác kiểu/độ dài (phải đổi giá trị khi nhập, hoặc nới độ dài)

| Cột nguồn → cột `vms` | Vấn đề | Cách xử lý |
|---|---|---|
| `tblNhanVien.GioiTinh` (int) → `tbl_face_people.gender` (varchar(10)) | số ↔ chữ | quy ước giá trị (`M/F/…`) **[CẦN XÁC NHẬN]** mã số cũ |
| `tblNhanVien.Status` (int) → `status` varchar(20); `tblVehicle.Status` → `tbl_plate_list.status` | số ↔ chữ (`active`…) | bảng quy đổi |
| `BlackList` + `WhiteList` (hai cột int) → `category` varchar(20) | gộp hai cờ thành một giá trị `blacklist|whitelist|staff` | quy tắc: blacklist > whitelist > staff |
| `tblNhanVien.GioiHanDiemDoiChieu` (int) → `known_threshold` (double) | thang điểm (nguyên vs 0–1) | **[CẦN XÁC NHẬN]** |
| `tblNhanVien.ID` (bigint) → `person_id` varchar(100) | giữ nguyên số cũ dạng chuỗi (ứng dụng đang gửi `face_id = ID` cho dịch vụ AI) | không đổi |
| Mọi `ID` int/bigint của bảng khác → `uuid` | khóa mới | bảng ánh xạ cũ → mới khi nhập |
| `indexCamera` / `CamID` (số thứ tự camera) → `camera_id` (uuid) | cần đối chiếu camera | bảng ánh xạ camera **[CẦN XÁC NHẬN]** nguồn danh sách camera |
| `IPMayXuLy` (IP máy xử lý) → `tbl_events.ai_server_id` (uuid) | cần `tbl_ai_servers` | tra theo `ip_address`, nếu không có thì để trong `ai_data.processingHost` |
| **Độ dài:** `tblVehicle.VehicleType/VehicleColor` (200) → `tbl_plate_list.vehicle_type/vehicle_color` (**50**); `VehicleBrand` (200) → `vehicle_brand` (**100**); `OwnerPhone` (200) → `phone` (**50**) | `vms` hẹp hơn nguồn, có thể bị cắt/lỗi khi nhập | nới độ dài các cột này (hoặc xác nhận dữ liệu thực ngắn hơn) |
| `tbl_face_people.name` (200), `id_number` (50), `phone` (50), `department` (200), `note` (2000) | ≥ nguồn | đủ |

---

## 6. Cấu hình còn thiếu trong `tbl_system_configs` (51 khóa)

Thay cho `tblOption` (46 khóa) và `tblCompanyInfo` (6 khóa). Khóa dùng `PascalCase` như hàng sẵn có; mỗi hàng kèm `description` tiếng Việt và `value_type` (`int|bool|string|json`). **Đã có sẵn:** `SYSTEM/CompanyName`, `NOTIFICATION/MqttBroker` (+ `MqttPort/MqttUsername/MqttPassword`: thay cho JSON `ThongTinMQTTServer`).

| Nhóm | Khóa cần thêm |
|---|---|
| `COMPANY` (6) | `CompanyTel`, `CompanyAddress`, `CompanyWebsite`, `CompanyLogoPath` (lưu đường dẫn file thay vì ảnh nhị phân), `CompanyNameReport`, `CompanyAddressReport` |
| `FACE` (27) | `LockBetweenMatchesSeconds`, `MaxFacesPerPerson`, `MaxFacesPerPerson2`, `MinFaceWidth`, `MaxFaceWidth`, `SaveImageBeforeRecognition`, `EnableFaceAttributes`, `EnableEmotion`, `EmotionThresholds`(json), `EnableSpoofDetection`, `ExtraRecognitionCount`, `GroupingSeconds`, `SaveFaceWithoutFeatures`, `ScoreLowest`, `ScoreHighest`, `SearchResultLimit`, `SearchRetentionMonths`, `MatchTrackbar`, `MatchTrackbar2`, `FaceWidthThreshold2`, `GroupSameMatched`, `GroupOtherMatched`, `GroupOtherScoreLimit`, `EnableAgeGender`, `EnableMaskGlassesBeard`, `SeparateThresholdForClearFaces`, `SplitFaceImages` |
| `UI` (9) | `EventInfoDisplaySeconds`, `PageSizeRecords`, `PageSizeFaces`, `ThumbnailReportShowCrop`, `ShowFaceBox`, `ShowRegisteredImage`, `ColorAlertObject`, `ShowFaceSize`, `AlarmPopupSeconds` |
| `ACCESS` (5) | `MinSecondsBetweenCardScans`, `MaxSecondsToRescanCard`, `DoorControlBySeparateSoftware`, `LockAdamWhenNoEvent`, `LockRecognitionAfterOpenSeconds` |
| `SYSTEM` (3) | `ConfigUpdatedAt`, `CameraConfigUpdatedAt`, `PostRestServiceMode` |
| `NOTIFICATION` (1) | `MqttWebReportBroker` |

Cũng cần (không thuộc `tbl_system_configs`):
- **Quyền người dùng (đã sửa so với bản trước):** `tbl_roles.feature_permissions` trong `vms` là **mảng chuỗi mã quyền** (`["manage_lists","control_matrix"]`), server chỉ chấp nhận các mã nó biết và **ghi đè nguyên giá trị** khi lưu vai trò; **không phải** đối tượng khóa–giá trị như bản trước đề xuất. Vì vậy 9 cờ cũ (`QuanLyNguoiDung`, `CauHinhHeThong`, `BaoCaoLog`, `BaoCaoThongKe`, `BaoCaoWeb`, `QuanLyNhanVien`, `BCSuKien`, `BCAnhThumbnail`, `BCDoiChieu`, kèm quyền con xem/thêm/sửa/xóa) cần chỗ riêng: **thêm cột `tbl_roles.app_permissions jsonb`** (đề xuất, mục 8b) hoặc thêm mã quyền mới vào server VMS. **[CẦN QUYẾT ĐỊNH]**
- **`tbl_licenses.num_of_channel`** ← `tblOption.GioiHanLicenseCam`.
- **`tbl_camera_ai_mappings.config_json`** (khóa `fullRegion`) ← `tblOption.FullToaDoCamJson`.

---

## 7. Cột nguồn không chuyển / suy ra / ETL

- **Bỏ (191 cột):** 6 bảng event tạm theo ngày + `tblEventTempVuKhi` (hơn 150 cột; thay bằng truy vấn `tbl_events` theo ngày); `tblEventChupAnhTemp0`; `tblDoiTuong` (0 dòng, không có trong code); `tblXoaFile` (hàng đợi xóa file nội bộ); `tblCommandString` (2.646 dòng base64, hàng đợi lệnh đồng bộ về trung tâm: `vms` thay bằng REST/SignalR); `tblUser.LoginWeb/PasswordWeb` (dùng chung `login/password`); `tblCompanyInfo.ID`, `tblOption.ID`; `CoChuGPS`.
- **Suy ra (13):** `KinhDo/ViDo` của event (lấy từ `tbl_cameras.longitude/latitude`); `NguongChonTrackbarDoiChieu`.
- **ETL (14):** các `ID` cũ → `id uuid` (cần bảng ánh xạ).
- **Chi tiết event (143 cột) vào `tbl_events.ai_data`** (khóa `camelCase`): với 6 loại event, `vms` chỉ có **một** bảng `tbl_events`. Chỉ có 7–8 cột trực tiếp (`event_time`, `camera_id`, `event_image_path`, `event_description`, `event_status`, `handled_by_name`, `handling_notes`, `ai_server_id`); phần còn lại (điểm đối chiếu, thông tin nhân viên đối chiếu, cảm xúc/khẩu trang/kính/râu, `MaUID`→`groupUid`, `CountLapLai`→`repeatCount`, góc ngã, số người…) vào `ai_data`. Cần mã `ai_type` cho 6 loại cảnh báo (mục 9).

---

## 8. `vms` có mà SQL Server không có (không cần bổ sung vào `vms`, chỉ cần biết)

| Nhóm | Bảng `vms` |
|---|---|
| Camera và ghi hình | `tbl_cameras` (74 cột), `tbl_storages`, `tbl_recording_files`, `tbl_bookmarks`, `tbl_licenses` |
| Đa site / dự phòng | `tbl_sites`, `tbl_failover_groups`, `tbl_failover_logs` |
| Tích hợp AI, luật cảnh báo | `tbl_ai_servers`, `tbl_camera_ai_mappings`, `tbl_event_rules` |
| Bản đồ, giao diện | `tbl_maps`, `tbl_camera_map_positions`, `tbl_views`, `tbl_groups` |
| Màn hình ghép (video wall) | 7 bảng `tbl_matrix_*` |
| Thiết bị IO, điều phối, truy cập | `tbl_io_devices`, `tbl_dieu_phoi_cameras`, `tbl_client_access_rules` |
| Vector khuôn mặt | `tbl_face_event_embeddings` (+ 6 partition), `tbl_face_gallery_changes`, `tbl_face_samples` |

Một số bảng này ứng dụng sẽ **phải tham chiếu** thay cho dữ liệu cũ: `tbl_cameras` (thay cấu hình camera trong file + `indexCamera`), `tbl_sites`, `tbl_ai_servers`, `tbl_io_devices` (thay bộ IO Adam60xx), `tbl_maps` (thay `AnhBanDo`).

---

## 8b. Logic ứng dụng thay đổi gì? (ví dụ `tblNhomUser`, đọc từ code và từ `vms`)

### Ví dụ: `tblNhomUser` → `tbl_roles`
| | Hiện tại (ứng dụng + SQL Server) | Sau khi theo `vms` |
|---|---|---|
| Nhóm làm gì | **Chỉ là mẫu quyền.** Chọn nhóm trong `frmUser` thì các ô tick được điền từ nhóm; **mỗi người dùng lưu bản sao cờ quyền riêng** trong `tblUser` và được sửa riêng. Sửa nhóm sau đó **không** đổi quyền người đã tạo. | **Quyền nằm ở vai trò.** `tbl_users` không có cờ quyền riêng; quyền hiệu lực = quyền của vai trò gán qua `tbl_user_roles`. Sửa vai trò **đổi quyền mọi người thuộc vai trò** (có hiệu lực với phiên đang chạy). |
| Quyền riêng từng người | Có (cờ riêng ở `tblUser`) | **Không có.** Muốn khác nhau phải tạo vai trò riêng cho từng tổ hợp |
| Số nhóm mỗi người | 1 (`IDNhomUser`, một combobox) | nhiều vai trò (`tbl_user_roles`); giao diện giữ 1 ô chọn thì nhập vai trò đầu |
| Kiểm tra quyền trong code | `currentUser.QuanLyNhanVien.Contains("Them=True")` (**32 chỗ**, đọc cờ của người dùng) | phải đổi thành hàm tra quyền theo vai trò, vd `HasPermission("people", "add")` đọc từ `tbl_roles.app_permissions` (32 chỗ) |
| Dạng quyền | cờ bool (5) + chuỗi `Xem=True;Them=True;Sua=True;Xoa=True` (4 phân hệ) | `vms`: `camera_permissions` (theo camera: `live, ptz, playback, export, audio, setting, ai`), `feature_permissions` là **mảng mã** `["manage_lists","control_matrix"]` do server định nghĩa. Quyền chi tiết của ứng dụng **không có chỗ sẵn** → cột mới `app_permissions` (mục 6) |
| Quản trị mặc định | tự tạo | `vms` có sẵn 5 vai trò hệ thống (`Administrator`, `Manager`, `Operator`, `Matrix Display`, `Van Hanh`); `Administrator/Manager` **luôn toàn quyền**, vai trò `is_system = true` không nên sửa/xóa; tài khoản `admin` **không xóa được** |
| Khóa chính | `int` tự đặt (`nextNhomUserID++` trong `AddNhomUser`) | `uuid` do DB sinh; kiểu `NhomUser.ID`/`User.IdNhomUser` đổi từ `int` sang `Guid`; bỏ logic `nextNhomUserID` |
| Xóa nhóm (`frmXoaNhomNguoiDung`) | hỏi: xóa luôn người dùng, hoặc chuyển sang nhóm khác | `tbl_user_roles` khai báo `ON DELETE CASCADE`: xóa vai trò chỉ **xóa liên kết**, người dùng còn lại **không có vai trò nào**. Phải giữ logic "chuyển người dùng sang vai trò khác" ở tầng ứng dụng, làm **trước** khi xóa |

### Ảnh hưởng tới người dùng (`tblUser` → `tbl_users`): đây là thay đổi lớn nhất
- **Mật khẩu:** ứng dụng lưu `Logins`/`Passwords` mã hóa **đảo ngược được** (`CryptorEngine.Encrypt/Decrypt`) và hiển thị lại mật khẩu trong form sửa. `vms` lưu mật khẩu dạng **băm** (chuỗi 48 hoặc 64 ký tự, không giải mã được) và thêm `rtsp_ha1` (dẫn xuất từ mật khẩu, dùng xác thực RTSP; **mọi tài khoản hiện có đều có giá trị này**). Hệ quả: (a) không còn hiển thị/so sánh mật khẩu gốc ở ứng dụng; (b) **ghi thẳng bảng bằng SQL sẽ sinh bản ghi thiếu băm đúng và `rtsp_ha1`**, làm hỏng đăng nhập/RTSP.
- **Vì vậy thêm/sửa/xóa người dùng và vai trò nên gọi API VMS** (`add_user`, `edit_user`, `change_password`, `delete_user`, `add_or_update_role` yêu cầu quyền Manager trở lên; lưu vai trò **ghi đè** `FeaturePermissions`, phải gửi đủ), **không dùng SQL trực tiếp**. Đăng nhập cũng nên đi qua `POST /vms/get_token` thay cho so sánh với bảng.
- `LoginWeb/PasswordWeb` (đăng nhập web riêng) bỏ; dùng chung tài khoản VMS.

### Các thay đổi logic tương tự ở phần khác
| Chủ đề | Thay đổi |
|---|---|
| Event | 6 bảng event → 1 bảng `tbl_events`; truy vấn theo loại phải lọc `ai_category`/`ai_type`; các trường riêng đọc từ `ai_data` (`->>`); mã `ai_type` do server VMS cấp |
| Khóa | mọi `ID` (`int`/`bigint`) → `uuid`: đổi kiểu trong các lớp `NhanVien`, `Vehicle`, `NhomUser`, `User`, `LichMoCua`, `DiemGS`, `ViPhamAnNinh`… và nơi gửi `face_id` cho dịch vụ AI (giữ nguyên bằng `person_id`) |
| Camera | `indexCamera` (số thứ tự trong file cấu hình) → `camera_id` (uuid của `tbl_cameras`): phải có bảng ánh xạ và đọc danh sách camera từ DB thay vì file |
| Cấu hình | `LoadOptions/UpdateOption` hiện đọc/ghi **một dòng nhiều cột**; sau đó là **nhiều hàng khóa–giá trị** (đọc tất cả khóa, ép kiểu theo `value_type`, chỉ ghi khóa đổi) |
| Người, xe | `BlackList/WhiteList` (2 cờ) → một `category`; giới tính/trạng thái đổi từ số sang chữ; `ThongTinKhuonMat` (JSON danh sách ảnh) → các dòng `tbl_face_samples`; `ListIndexCameraMoCua` → mảng `camera_id` |
| Đồng bộ AI | `tbl_face_gallery_changes` (số `revision` tăng dần) và `tbl_ai_servers.face_synced_revision` cho thấy **máy chủ AI đồng bộ danh sách khuôn mặt theo nhật ký thay đổi**. Nếu ứng dụng ghi `tbl_face_people` bằng SQL mà không ghi dòng vào `tbl_face_gallery_changes`, máy chủ AI sẽ không biết người mới. Hiện ứng dụng gọi dịch vụ AI trực tiếp (`ThemDuLieuDoiTuongVaoElastic`, `XoaFaceDangKyElastic`) nên phải xác định lại luồng này. **[CẦN XÁC NHẬN]** (tài liệu API VMS không mô tả API khuôn mặt) |
| Lịch mở cửa | 7 cột JSON thứ 2…chủ nhật → 1 cột `schedule jsonb`; mã đọc/ghi `ListLichThu2…ListLichChuNhat` đổi theo |
| Ảnh nhị phân | logo công ty, ảnh bản đồ: từ cột `image` sang lưu file + đường dẫn (đọc/ghi file thay `byte[]`) |
| Nhật ký | `tblLog` → `tbl_logs`: `GhiLog` giữ nguyên chức năng, thêm `log_type`; `TenDayDu`/`GhiChu` cần 2 cột mới hoặc gộp vào `description` |

**Không đổi:** giao diện, luồng nghiệp vụ nhận dạng, gửi cảnh báo, Elasticsearch, MQTT (chỉ đổi nguồn dữ liệu), và thư viện kết nối `PgConnection` (tham số hóa, pool).

---

## 9. Cần bạn quyết định / xác nhận

1. **Ứng dụng dùng chung DB `vms` với server VMS** hay một DB riêng theo chuẩn `vms`? (Chung thì mọi thay đổi ở mục 3–6 phải tương thích server VMS.)
2. Tên bảng mới: tiếng Anh (như `vms`: `tbl_monitoring_points`…) hay tiếng Việt không dấu (`tbl_diem_giam_sats`…)?
3. `tbl_lookup_items` là bảng hay JSON trong `tbl_system_configs`?
4. Cảnh báo tủ/máy tính (`tblCanhBaoTu`, `tblCanhBaoMayTinh`): vào `tbl_events` (đề xuất) hay bảng riêng?
5. Phạm vi: chỉ ứng dụng nhận dạng (mục 3.1, 4, 6) hay cả các dự án giám sát tủ/máy tính/phân tích video (mục 3.2)?
6. Mã `ai_type` cho: nhận dạng khuôn mặt, đám đông, vùng cấm, đánh nhau, khói/cháy, ngã. **Không có bảng trong `vms`**; lấy từ `GET /vms/get_ai_event_types` của server VMS hoặc đăng ký mã mới.
7. Mã số cũ của `GioiTinh`, `Status`, thang `GioiHanDiemDoiChieu`; cách ánh xạ camera cũ (`indexCamera`) sang `tbl_cameras`.
8. Ai quản lý schema `vms` (cần đồng thuận trước khi thêm cột vào bảng của VMS server)?
9. **Quyền chi tiết của ứng dụng** (xem/thêm/sửa/xóa theo phân hệ): cột mới `tbl_roles.app_permissions` (đề xuất), thêm mã quyền vào server VMS, hay bảng riêng của ứng dụng gắn theo `role_id`? Có chấp nhận **mất quyền riêng từng người** (chỉ còn quyền theo vai trò) không?
10. **Người dùng/vai trò:** đồng ý quản lý qua **API VMS** (không ghi SQL trực tiếp) và đăng nhập qua `get_token`? Hay cần cách khác (khi đó phải biết thuật toán băm mật khẩu và cách sinh `rtsp_ha1` của VMS)?
11. **Danh sách khuôn mặt cho máy chủ AI:** ghi `tbl_face_people` + `tbl_face_gallery_changes` (đồng bộ theo `revision`) hay tiếp tục gọi dịch vụ AI trực tiếp như hiện nay?

## 10. Hệ quả với phần đã làm và các bước thực hiện đề xuất

**Phần đã làm trước đó** (chuyển sang PostgreSQL giữ nguyên tên SQL Server): các script `docs\db\pg\01..04` (tên bảng/cột trong ngoặc kép, giữ hoa/thường) và `IdentifierQuoter` **không còn là đích**, vì cột nay là `snake_case` chữ thường nên không cần ngoặc kép. Còn dùng được: `PgConnection` (Npgsql + Dapper, tham số hóa, pool), `InsertAndGetId`, hàm tạo partition (nếu vẫn partition), và toàn bộ việc tham số hóa SQL trong ứng dụng; chỉ phải **đổi tên bảng/cột trong từng câu SQL** (khoảng 100–150 câu). Phần code này tạm dừng cho đến khi chốt mục 9.

**Các bước:**

| # | Việc |
|---|---|
| 0 | Chốt mục 9; lấy danh sách `AIEventType` |
| 1 | Tạo bản sao `vms_dev` (`CREATE DATABASE vms_dev TEMPLATE vms`); **không sửa trực tiếp `vms`** |
| 2 | Viết migration cộng thêm (chạy lặp lại không lỗi) `docs\db\vms\014_stm_annninh.sql`: 3 bảng mới (3.1), 43 cột (mục 4), nới độ dài (mục 5), `COMMENT ON`, index; ghi `SYSTEM/Migration014_… = done` như `Migration012/013` |
| 3 | Seed hàng cấu hình (mục 6), vai trò/quyền, danh mục |
| 4 | Công cụ nhập dữ liệu cũ (SQL Server → `vms_dev`) có bảng ánh xạ ID, dữ liệu ít |
| 5 | Viết lại SQL ứng dụng theo tên mới, từng nhóm chức năng; kiểm thử trên `vms_dev` (tham số hóa như đã làm; thư viện `PgConnection` giữ nguyên, `IdentifierQuoter` không còn dùng vì cột `vms` đã chữ thường) |
| 6 | Chạy server VMS trên `vms_dev` để chắc cột/bảng mới không làm hỏng; rồi áp migration lên `vms` thật (có `pg_dump` trước) |

---

## Phụ lục B. Định nghĩa cột của các bảng mới (đề xuất, mọi cột `snake_case`)

### B.1 `tbl_monitoring_points` — điểm giám sát
```sql
CREATE TABLE tbl_monitoring_points (
    id                      uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    site_id                 uuid NULL,
    point_code              integer NOT NULL DEFAULT 0,        -- MaSoDiemGS
    name                    varchar(255) NOT NULL,             -- TenDiemGS
    description             varchar(500),                      -- MoTaDiemGS
    direction_code          integer NOT NULL DEFAULT 0,        -- MaSoHuongGS
    direction_description   varchar(500),                      -- MoTaHuongGS
    managing_unit           varchar(255),                      -- DonViQuanLy
    operating_unit          varchar(255),                      -- DonViKhaiThac
    note                    varchar(500),                      -- GhiChu
    province                varchar(255),                      -- TenTinhThanh / ThanhPhoTinh
    district                varchar(255),                      -- TenQuanHuyen
    ward                    varchar(255),                      -- TenPhuongXa
    street                  varchar(255),                      -- TenTuyenDuong
    gps_address             varchar(400),                      -- DiaChiGPSGoogle / ToaDoGPS
    longitude               double precision,                  -- KinhDo (nguồn là chuỗi)
    latitude                double precision,                  -- ViDo   (nguồn là chuỗi)
    map_id                  uuid NULL,                         -- thay AnhBanDo: trỏ tới tbl_maps
    map_image_path          text,                              -- AnhBanDo (ảnh → đường dẫn file)
    point_ip_address        varchar(255),                      -- IPDiemGiamSat
    vms_ip_address          varchar(100),                      -- IPMayVMS
    processing_ip_address   varchar(100),                      -- IPMayXuLy / TenMayBatViPham
    image_folder            varchar(500),                      -- ThuMucLuuAnh
    monitoring_type         integer NOT NULL DEFAULT 0,        -- LoaiGiamSat / LoiGiamSat (bản cũ tblDiemGiamSat)
    traffic_limit           integer NOT NULL DEFAULT 0,        -- GioiHanLuuLuong (bản cũ tblDiemGiamSat)
    is_active               boolean NOT NULL DEFAULT true,     -- TrangThaiSuDung
    created_at              timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at              timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE UNIQUE INDEX uk_monitoring_points_site_code
    ON tbl_monitoring_points (COALESCE(site_id, '00000000-0000-0000-0000-000000000000'::uuid), point_code, direction_code);
COMMENT ON TABLE tbl_monitoring_points IS 'Điểm giám sát (vị trí lắp camera, hướng giám sát, đơn vị quản lý). Thay tblDiemGS/tblDiemGiamSat của STM_AnNinh.';
```

### B.2 `tbl_door_schedules` — lịch mở cửa
```sql
CREATE TABLE tbl_door_schedules (
    id               uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    site_id          uuid NULL,
    name             varchar(100) NOT NULL,                          -- TenLich
    is_active        boolean NOT NULL DEFAULT false,                 -- IsActive
    schedule         jsonb NOT NULL DEFAULT '{}'::jsonb,             -- Thu2..ChuNhat: {"mon":[{"from":"08:00","to":"17:00"}],"tue":[...]}
    note             varchar(500),                                   -- GhiChu
    created_by_name  varchar(255),                                   -- NguoiLapLich
    created_at       timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,   -- NgayGio
    updated_at       timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE UNIQUE INDEX uk_door_schedules_name   ON tbl_door_schedules (lower(name));
CREATE UNIQUE INDEX uk_door_schedules_active ON tbl_door_schedules (is_active) WHERE is_active = true;   -- tối đa một lịch kích hoạt
```

### B.3 `tbl_lookup_items` — danh mục chọn
```sql
CREATE TABLE tbl_lookup_items (
    id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    lookup_group  varchar(50)  NOT NULL,      -- department | position | person_group | location | alarm_note
    value         varchar(255) NOT NULL,
    sort_order    integer NOT NULL DEFAULT 0,
    is_active     boolean NOT NULL DEFAULT true,
    created_at    timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE UNIQUE INDEX uk_lookup_items_group_value ON tbl_lookup_items (lookup_group, lower(value));
```

### B.4 Tùy chọn, nếu chuyển các dự án khác (mục 3.2)
```sql
CREATE TABLE tbl_cabinets (                      -- tblTuKyThuat
    id             uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    site_id        uuid NULL,
    cabinet_code   integer NOT NULL,             -- MaTu
    name           varchar(200) NOT NULL,        -- ViTri
    io_device_id   uuid NULL,                    -- IPIOAdam → tbl_io_devices
    alarm_inputs   jsonb NOT NULL DEFAULT '[]'::jsonb,   -- TenBoBaoDong1..6 + InputIOBaoDong1..6: [{"name":"…","input":0}]
    camera_ids     jsonb NOT NULL DEFAULT '[]'::jsonb,   -- IPCam1..6 / TenCam1..6 → mảng camera_id
    created_at     timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE TABLE tbl_monitored_computers (           -- tblMayTinhGiamSat
    id                uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    site_id           uuid NULL,
    computer_code     integer NOT NULL,          -- MaSo
    name              varchar(200) NOT NULL,     -- TenMayTinh
    ip_address        varchar(50) NOT NULL,      -- IPMayTinh
    cpu_percent       real,                      -- TrangThaiCPU ("34%")
    ram_percent       real,                      -- TrangThaiRam
    download_kbps     double precision,          -- TrangThaiDownload ("0.1 Mbps")
    upload_kbps       double precision,          -- TrangThaiUpload
    os_disk_status    varchar(100),              -- TrangThaiOssd
    data_disk_status  varchar(100),              -- TrangThaiOdata
    software_statuses jsonb NOT NULL DEFAULT '[]'::jsonb, -- TenPM1..3 + TrangThaiPM1..3: [{"name":"…","status":"…"}]
    reported_at       timestamp,                 -- ThoiGianUpdate
    created_at        timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

### B.5 Quy đổi tên cột nguồn → đích (mẫu)
| Cột SQL Server | Cột PostgreSQL | | Cột SQL Server | Cột PostgreSQL |
|---|---|---|---|---|
| `NgayPhatLenhTruyTim` | `wanted_issued_at` | | `IsKhoaNhanVien` | `is_locked` |
| `DonViCanCanhBao` | `alert_unit` | | `IsGioiHanMoCua` | `is_door_restricted` |
| `MaSoNhanVien` | `employee_code` | | `ListIndexCameraMoCua` | `door_camera_ids` |
| `OwnerBirthday` | `owner_birthday` | | `VehicleDetailInfo` | `vehicle_detail` |
| `TenDiemGS` | `name` | | `MaSoDiemGS` | `point_code` |

Danh sách đầy đủ 120 cột: cột `Target` của [`mapping_sqlserver_to_vms.csv`](db/vms/mapping_sqlserver_to_vms.csv).

---

## Phụ lục A. Quy ước đặt tên của `vms`

**Bảng:** `tbl_` + `snake_case` + danh từ số nhiều (`tbl_cameras`, `tbl_users`, `tbl_events`, `tbl_logs`, `tbl_system_configs`…); gom nhóm bằng tiền tố (`tbl_face_*`, `tbl_matrix_*`, `tbl_camera_*`, `tbl_failover_*`); bảng nối hai danh từ số nhiều (`tbl_user_roles`, khóa ghép); partition `<bảng>_YYYYMM`; ngoại lệ không bắt chước: `tbl_plate_list` (số ít).

**Cột:** `snake_case` chữ thường; khóa chính `id uuid DEFAULT gen_random_uuid()`; khóa ngoại `<thực thể>_id` (hầu như không khai báo FOREIGN KEY, cả DB chỉ có 4); `site_id uuid NULL` ở 11 bảng; thời gian `created_at/updated_at` (`timestamp DEFAULT CURRENT_TIMESTAMP`), `event_time`, `start_time`, `expires_at`; boolean `is_xxx`/`enabled`/`enable_xxx`/`allow_xxx`; trạng thái `status/state/event_status`; JSON `jsonb` đặt tên theo nội dung (`ai_data`, `config_json`, `feature_permissions`, `channels`), khóa bên trong `camelCase` (`faceName`, `plateNumber`); chuỗi bảng mới `varchar(n)`, bảng cũ `text`.

**Ràng buộc/index:** PK `tbl_xxx_pkey`; unique `uk_…`; index `idx_<viết tắt>_<cột>`, hay dùng partial index, GIN `jsonb_path_ops`, index biểu thức trên khóa `ai_data`; `COMMENT ON TABLE` tiếng Việt ở bảng mới; migration đánh dấu bằng hàng `SYSTEM/MigrationNNN_… = done`.

**Điểm không nhất quán của `vms` (không bắt chước):** `tbl_plate_list` số ít; `timestamp` lẫn `timestamptz`; `text` lẫn `varchar`; vài tên PK số ít (`tbl_camera_pkey`); `tbl_roles.role_type` là `text` nhưng mặc định `'[]'::jsonb`; `tbl_system_configs` có 3 hàng giá trị nằm nhầm cột (`config_group` = `AutoLogoutMinutes`/`LogRetentionDays`).
