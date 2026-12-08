# Tiến độ: cấu hình CSDL trên phần mềm, máy xử lý, layout lưu DB, chống treo UI

Cập nhật: 2026-12-08. Nhánh: `postgresql-migration`. **Chưa commit.**
Plan gốc: `C:\Users\ADMIN\.claude\plans\l-n-plan-tham-kh-o-elegant-nygaard-of-f6b900e2-6242-4494-9ce3-ed1bcd69c61b.md`
Tham khảo: `D:\MyProjects\ai_an_ninh_postgres\STM_AnNinh\FaceRecognition` + `D:\MyProjects\ai_an_ninh_postgres\Shared\STM.Data`, `Shared\STM.UI`.

## Quyết định đã chốt
- Máy xử lý: **danh mục máy + gán camera tay** (không lease/failover như bản tham khảo).
- **Giữ tên bảng `tbl_*`** schema public (web, KhaiThac, CanhBao dùng chung DB).
- **Layout lưới video lưu DB theo máy** (hàng×cột, ô từng camera, tỷ lệ panel), bỏ 10 ô cứng.
- Quy tắc form: layout viết trong `.Designer.cs`, không for/logic trong Designer (preview được), chú trọng UX/UI.

## ĐÃ XONG (build Release x64 OK, đã test migration)

### Phase 1 – Migrate theo version + tự tạo DB
- `FaceRecognition\Data\Pg\Migrator.cs` (chép từ STM_CanhBao_Server): `tbl_schema_versions(module, version, name, checksum)`, 1 transaction, advisory lock, chặn sửa script cũ. Module = `anninh_xuly`.
- `FaceRecognition\Data\Pg\DbBootstrapper.cs`: `Test()` (server/DB có chưa/quyền CREATEDB), `CreateDatabaseIfMissing()`.
- `FaceRecognition\Data\Migrations\` (EmbeddedResource, LogicalName `Migrations.Vxxx__*.sql`):
  - `V001__baseline.sql`: gộp Database\01,02,03,04,07,09,10,11,13 dạng idempotent (sinh bằng script python, đã chuyển CREATE → IF NOT EXISTS, DROP TRIGGER IF EXISTS). Seed RBAC chỉ chạy khi `tbl_users` trống (khác 05 gốc là xóa sạch user).
  - `V002__index_bao_cao.sql`: index của file 12 (không CONCURRENTLY) + `ix_tbl_events_time`.
  - `V003__partition_default_fix.sql`: `fn_create_month_partitions` chuyển dòng trong `_default` sang partition tháng; `tbl_options.event_retention_months`; `fn_drop_old_event_partitions(months)`.
  - `V004__processing_machines.sql`: `tbl_processing_machines` + seed từ machine_id có sẵn + FK từ `tbl_cameras`, `tbl_io_devices`.
  - `V005__machine_layout_settings.sql`: `tbl_cameras.display_slot`, `tbl_machine_layouts`, `tbl_machine_settings` (**bảng đã có, CHƯA có code dùng**).
- Bỏ tự tạo bảng rải rác: `CameraRepository.EnsureTables` (xóa), schema trong `NotifyService` (xóa), resource `Notify.09_thong_bao.sql` khỏi csproj.
- `Configuration.taoBangLuuDuLieu` gọi thêm `Repo.Events.DropExpiredPartitions()`.
- **Không sửa script đã có nữa** (checksum) – xem Phase 4: hiện tới V006, thay đổi tiếp ở V007+.

### Phase 2 – Cấu hình CSDL trên phần mềm
- `Core\Configuration\ConnectionConfig.cs`: `ConnectionConfig` + `ConnectionConfigStore` → `%ProgramData%\STM\STM_AnNinh_KM\connection.json`, mật khẩu DPAPI LocalMachine, `MachineId` (int?, null = chưa chọn), `ImportLegacy()` từ `configFile\database.config` + `machine.config`, `ApplyToLegacyStatics()`.
- `Core\DatabaseBootstrap.cs`: `Run()` (gọi trong `Program.Main` thay LoadDatabaseConfigFile/CheckDatabaseConnection), `EnsureDatabase()`, `GetHistory()`, `RegisterMachine`, heartbeat 30 s (System.Threading.Timer), `SchemaTooNewException`.
  - DB chưa tồn tại lúc khởi động → mở form (không tự tạo âm thầm); DB có rồi → tự migrate.
- `Configuration.Database.cs`: `LoadDatabaseConfigFile` → `TryLoadDatabaseConfigFile(path, out error)` (bỏ Application.Restart); `CheckDatabaseConnection` → `StartLocalPostgresServiceIfNeeded(host)`.
- `Configuration.cs` constructor dùng `DatabaseBootstrap.Current.ToPgOptions(...)`.
- `Configuration.CameraConfig.cs`: `idMayTinh` lấy từ `DatabaseBootstrap.Current.MachineId`; lưu thì `LuuMayXuLy()` (ghi connection.json + RegisterSelf) thay `SaveMachineId`.
- Form `Forms\Setup\frmKetNoiCSDL.cs/.Designer.cs/.resx`: 2 tab (Kết nối CSDL | Lưu trữ ảnh & ElasticSearch), Kiểm tra kết nối, Tạo/nâng cấp CSDL, lịch sử migrate, chọn/thêm máy xử lý; mọi thao tác DB chạy Task; nút Lưu chỉ bật khi DB mới nhất + đã chọn máy.
- `Data\Repository\MachineRepository.cs` (+ `Repositories.Machines`): GetAll (camera_count, is_online 90 s), Insert/Update/Delete, RegisterSelf, Heartbeat, MoveCamera, GetCameras.

### Phase 5 – Chống treo UI
- `Forms\Main\MainForm.HangDoiGiaoDien.cs` (mới): `QueueRealtimeUi` (BlockingCollection 64, drop-oldest, 1 consumer LongRunning), `ChayTrenGiaoDien(ten, ...)` (Invoke đo thời gian, warn ≥ 50 ms), `HienPopupCanhBao` (hàng đợi popup ≤ 20, hiện lần lượt), `BatDoDungGiaoDien` (log khi UI trễ > 150 ms). Start trong `MainForm_Load` trước `StartCamera`, stop đầu `MainForm_FormClosing`.
- `MainForm.StartStop.cs` / `HienThiCanhBao.cs`: handler sự kiện → snapshot + `QueueRealtimeUi` (thay Task.Run). `HienThiKMLenGiaoDien`, `HienThiCanhBaoLenGiaoDien`, `HienThiBSLenGiaoDien` viết lại: ảnh đọc nền (`Configuration.DocAnhThuNho`), SetUid ra ngoài UI (`GhiUid`), popup qua `HienPopupCanhBao` / `HienPopupAnNinh` / `HienPopupBienSo`, bỏ Thread.Sleep(1).
- Thẻ nhận ảnh nạp sẵn: `ucFaceTCB.GanDuLieu(kq, anh, anhDK)`, `ucFaceTCB_CXD.GanDuLieu`, `panelAnNinh.GanDuLieu`; helper `Configuration.DocAnhThuNho`, `Configuration.ThayAnh` (Configuration.Media.cs).
- `SetControlPropertyValue` cache PropertyInfo (vẫn Invoke đồng bộ – cố ý chưa đổi sang BeginInvoke).
- `ucCamera.ChayLuotChup()`: tối đa 4 lượt chụp đang chạy / camera, vượt thì bỏ lượt + log.
- `MainForm.Workers.cs`: `TamHoanXuLyRoiChayLai()` (bỏ Thread.Sleep(5000) trên UI), `NapLaiCauHinhNen()` (reload cấu hình chạy nền).

### Phase 6 – Truy vấn
- `EventRepository.GetLatestFaceWithDetail`: `order by event_time desc, id desc`. Các truy vấn theo dải id giữ nguyên (dò PK từng partition, rẻ).

### Phase 3 – Menu, danh mục máy (2026-12-08, build OK, chưa chạy UI)
- Menu Hệ thống + side-menu: `miMayXuLy`/`icbHT_MayXuLy` ("Máy xử lý & gán camera"), `miKetNoiCSDL`/`icbHT_KetNoiCSDL` ("Cấu hình CSDL"), quyền `system.manage` (MainForm.Designer.cs, MainForm.Menu.cs `MoCauHinhCSDL`, `MoDanhMucMayXuLy`).
  - Cấu hình CSDL: đổi kết nối/máy → hỏi `Application.Restart()`; chỉ đổi ảnh/ES → `DatabaseBootstrap.UpdateCurrent(cfg)`.
- Form mới `Forms\SetuprmMayXuLy` (.cs/.Designer.cs/.resx): lưới máy (trạng thái nhịp tim, IP, phiên bản, số camera/tối đa), sửa tên/ghi chú/tối đa/đang sử dụng, thêm/xóa (chặn khi còn camera / máy này / đang online), lưới camera của máy (ẩn mật khẩu RTSP), chuyển nhiều camera sang máy khác (kiểm tra max_cameras). DB chạy Task.
- frmSystemConfiguration: `numIDMayTinh` → `cboMayXuLy` + `lblMayXuLyGoiY` (danh mục đọc nền). Đổi máy + Lưu: camera vẫn lưu cho máy đang chạy, `Configuration.DoiMayXuLy(id)` chỉ ghi connection.json (không đổi `DatabaseBootstrap.Current`), form đóng, MainForm hỏi khởi động lại (không StartCamera máy cũ).
  - **Bỏ `LuuMayXuLy()`** (trước đây đổi số máy rồi SaveAll ⇒ xóa camera của máy đích).

### Phase 4 – Layout / lưới video / cấu hình theo máy (2026-12-08, build OK, test DB OK, chưa chạy UI)
- `V006__machine_layout_decimal.sql`: 4 cột `panel_*_pct` → `numeric(5,2)`, mặc định 26.43/20.11/30/30 (giống app); CHECK `display_slot` 0..63. Idempotent. **Không sửa V001–V006 nữa** – thay đổi tiếp ở V007+.
- `Data\Repository\MachineLayoutRepository.cs`: `MachineLayoutRepository` (Get/Save upsert, `MaxGrid` = 8), `MachineSettingRepository` (GetAll → Dictionary, SaveAll upsert từng khóa). `Repositories.Layouts`, `Repositories.MachineSettings`.
- `Core\Configuration\Configuration.MachineSettings.cs`: `soHangLuoiCamera`/`soCotLuoiCamera` (mặc định 5×2), `SoOLuoiCamera`, `oHienThiCamera` (ID camera → ô); bảng khóa `CauHinhMay` (khóa = tên thuộc tính ViewSetting cũ: timerNDKM, popup, âm thanh, xóa dữ liệu, api*IP/Port/Key/Path, ipMayTinh...); `NapCauHinhMay()` (DB trống → chép giá trị đang có lên DB = import 1 lần; có → ghi đè giá trị XML), `LuuCauHinhMay()`.
- `Configuration.Settings.cs`: `LoadAppSettingFile` = `DocFileCauHinh()` + `NapCauHinhMay()`; `SaveAppSettingFile` = `GhiFileCauHinh()` + `LuuCauHinhMay()`. setting.config vẫn ghi (RememberLogin + dự phòng). Bỏ `Application.Restart()` khi XML hỏng (trước lặp khởi động lại), bỏ MessageBox thiếu file. Lúc dựng `Configuration` (chưa có db) chỉ đọc XML; `LayThongTinKhaiBao` đọc lại từ DB.
- `CameraRepository.LoadCameras(..., displaySlots)` đọc `display_slot`; `SaveDisplaySlots`. `Configuration.LuuOHienThiCamera(dict)`.
- **Lưới video động** – `Forms\Main\MainForm.LuoiCamera.cs`: `khungCameras` (List<Panel>), `maxCamera` (static property = số ô, thay const 10), `DungLuoiCamera()` (dựng rows×cols, chỉ khi bố cục đổi, gọi đầu `StartCamera`), `XepOCamera()` (ô cố định hợp lệ trước, còn lại lấp ô trống; **ô đánh số theo cột** để 5×2 giữ đúng thứ tự cũ), `ChuKyCamera()`, `ApDungLuoiCameraNeuDoi()`.
  - Bỏ `panelCam1..10` khỏi MainForm.Designer.cs + MainForm.resx (`tableLLayoutPanelCam` giữ trong Designer, rỗng).
  - `StartCamera`: `ucCameras = new ucCamera[cameras.Count]` (null = tắt/không có ô), `APIIndex` = thứ tự camera đang chạy (như cũ; > 10 camera thì log cảnh báo vì máy chủ AI cần đủ kênh `NhanDang...AI{n}`, biển số dùng n+10). IO device lặp theo `ioDevices.Length`.
  - `StopCamera`: camera đang chạy = `ucCameras[i].Parent != null` (không dựa vào Enable). `SuaMotCamera` lấy lại `cu.APIIndex` (thêm getter trong ucCamera).
  - `panelKhuonMat1AnhObjects` → Dictionary + `HangDoiGomNhom(indexCam)`; vòng dọn file trong Workers lặp theo `ucCameras`.
  - `NapLaiCauHinhNen`: so `ChuKyCamera()` trước/sau nạp lại (và `LuoiCameraDaDoi()`) → đổi thì Stop/StartCamera (camera chuyển sang/khỏi máy này tự chạy). Không làm khi đang tạm hoãn hoặc đang mở form thiết lập camera (`dangMoThietLapCamera`).
  - Tùy chọn (miOption / icbHT_TuyChon): sau `DatLaiLayoutGiaoDien()` gọi `ApDungLuoiCameraNeuDoi()`.
- frmOption: GroupBox `groupBoxLuoiVideo` (Designer) – `numSoHangLuoi`, `numSoCotLuoi` (1..8), `lblSoOLuoi` (đỏ khi số camera đang bật > số ô); `groupBox11` thu còn 300 px.
- frmSystemConfiguration: mỗi dòng camera (sinh động trong .cs) thêm ComboBox `O` ("Ô: tự động", "Ô 1".."Ô N"); Lưu: chặn 2 camera trùng ô, ghi `display_slot` sau `SaveCameraConfigFile` (camera mới đã có ID). Thêm camera giới hạn theo `MainForm.maxCamera` (= số ô).
- `Database\tao_db.ps1`: ghi chú app đã tự tạo/nâng cấp CSDL, thay đổi cấu trúc mới thêm Vxxx.
- Test (harness `scratchpad\harness\MigTest.cs`): DB trống → V1–V6, chạy lại không áp gì; layout số thực/upsert/chặn lưới 9; settings upsert; display_slot ghi/đọc/chặn 64; xóa máy cascade layout/settings. DB dựng V001–V005 bằng psql có dòng layout integer → V006 chuyển 26 → 26.00, chạy V006 lần 2 không lỗi.

### Khởi động khi chưa kết nối được CSDL (2026-12-08, build OK, test phân loại lỗi OK, chưa chạy UI)
- `DatabaseBootstrap.KiemTraKhoiDong(cfg)` (thay `TryStart`, public, chạy nền được) trả `KetQuaKhoiDong { Error, Transient }`.
- `DbTestResult.Transient` + `DbBootstrapper.IsTransient(ex)`: lỗi mạng / timeout / 57P03 / 53300 / 08xxx = tạm thời. Trên Windows sai tài khoản/mật khẩu khi thương lượng SSL chỉ thấy "connection forcibly closed" → `DoLoiMayChu` dò lại 1 lần `SslMode=Disable` để đọc mã lỗi thật (bỏ qua lỗi pg_hba "no encryption").
- Lỗi tạm thời lúc khởi động → form mới `Forms\SetuprmChoKetNoiCSDL` (TopMost, không nút X): hiện máy chủ/CSDL/lý do, đếm ngược 10 giây rồi tự kết nối lại (vô hạn), kết nối được thì tự đóng → vào phần mềm; lỗi chuyển thành loại cần sửa cấu hình thì tự mở form Cấu hình CSDL. Nút: Kết nối lại ngay / Cấu hình CSDL... / Thoát (hỏi xác nhận, tạm dừng đếm ngược khi hỏi). Log chỉ ghi khi lý do lỗi đổi.
- Lỗi cần sửa (sai tài khoản, CSDL chưa có, chưa chọn máy, CSDL mới hơn phần mềm...) → như cũ (form Cấu hình CSDL / thoát).
- Test (`scratchpad\harness\RetryTest.cs`, PG tạm nghe 127.0.0.2 để không đụng dịch vụ PostgreSQL thật): máy chủ tắt → tạm thời; sai role → cần sửa ("role does not exist"); CSDL chưa có → cần sửa; đúng → OK.

## CÒN LÀM
- Test UI form chờ: rút mạng / tắt dịch vụ PG rồi bật phần mềm, bật lại PG → phần mềm tự vào; bấm Cấu hình CSDL / Thoát.
1. **Test giao diện thật** (chưa chạy UI lần nào): form kết nối lần đầu, chuyển đổi config cũ (setting.config → tbl_machine_settings/layouts lần đầu), frmMayXuLy (thêm/sửa/xóa/chuyển camera; máy đích tự chạy camera), combo máy trong Thiết lập camera (đổi máy → khởi động lại), lưới video 5×2 mặc định đúng thứ tự cũ, đổi lưới trong Tùy chọn, chọn ô hiển thị, tải cao xem log lag UI. Mở MainForm/frmMayXuLy/frmOption trong VS Designer xem preview.
2. Giới hạn bản quyền `camera_license_limit` (`gioiHanLicenseCam`) hiện **chưa áp** vào số camera chạy (trước đây cũng không áp) – hỏi người dùng có muốn chặn không.
3. Máy chủ AI: nếu chạy > 10 camera cần kiểm tra số kênh API (`NhanDangKhuonMatAI{n}`, biển số `n` và `n+10`).
4. Commit (chưa commit gì từ Phase 1).

## Cách test lại migration (không cần mật khẩu DB thật)
- Cụm PG tạm: `initdb -D <scratch>\pgdata -U postgres -A trust -E UTF8`, `pg_ctl -D ... -o "-p 55432" start`.
- Harness console `MigTest.cs` (scratchpad, có thể đã bị xóa): tham chiếu `CMS-AIS.exe`, copy `CMS-AIS.exe.config` thành `MigTest.exe.config`, gọi `DatabaseBootstrap.EnsureDatabase(cfg, ...)` 2 lần + `GetHistory` + `MachineRepository.RegisterSelf/GetAll`.
- Build không ghi đè bin: `MSBuild STM_AnNinh.csproj -p:Configuration=Release -p:Platform=x64 -p:OutDir=<scratch>\build\`.
- Harness hiện tại: `scratchpad\harness\MigTest.cs` (compile `csc -platform:x64 -r:CMS-AIS.exe -r:System.Data.dll`, chạy trong thư mục build). `LoadCameras` cần FFmpeg nên harness kiểm tra display_slot bằng SQL. psql chạy file SQL cần `PGCLIENTENCODING=UTF8`.
- Kết quả 2026-12-08: DB trống → V1–V5 OK, chạy lại không áp gì; DB dựng kiểu cũ (tao_db + 11, có dữ liệu default partition) → V1–V5 OK, giữ user, chuyển dòng default đúng tháng.
