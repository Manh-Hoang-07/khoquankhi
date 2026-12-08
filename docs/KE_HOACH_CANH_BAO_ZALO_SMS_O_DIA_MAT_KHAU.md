# Kế hoạch: cảnh báo Zalo/SMS, giám sát mọi ổ đĩa, mật khẩu một chiều + tài khoản dùng chung

Ngày lập: 2026-11-30. Đối tượng triển khai: BTLTĐ (xem câu hỏi mở số 1).
Phạm vi code: `STM_AnNinh_Chay_KM_Avigilon` (CMS-AIS), `STM_KhaiThac_AnNinh_BTLTĐ` (CMS-AIS_Client), `STM_CanhBao_Server`, `STM_CanhBao_Client`, `STM_Monitor_MayTinh`, `WebAnNinh`. Bản sao trong `QuetAnNinh/` không đụng tới.

Gồm 3 hạng mục độc lập, làm theo thứ tự C → B → A (xem mục 4).

---

## A. Gửi cảnh báo qua Zalo và SMS

### A1. Hiện trạng (đã kiểm tra trong code)
- **Chưa có code gửi nào chạy.** `AllowSendEmail`, `AllowSendZalo` trong `CMS-AIS/FormGiaoDien/MainForm.cs` (~dòng 1773-1786) bị comment. Không có `SmtpClient`, không có gọi API Zalo.
- `STM_KhaiThac` chỉ có form cấu hình `frmSMS` (số gửi, số nhận, cổng COM, baud) và `frmEmail`, cờ `isSMS`, `isEmail` trong `Configuration.cs`. Không có chỗ nào đọc các cờ đó để gửi.
- Có sẵn thư viện: `SilverSea.GSMX64.dll`, `GSMComm*.dll` (modem GSM qua COM) và `SilverSea.MailX64.dll` trong `References/Release_X64`. Chưa thấy code dùng chúng, cần mở DLL xem API trước khi chọn dùng.
- CSDL chưa có bảng người nhận hay hàng đợi cảnh báo. Sự kiện AI đã ghi vào `tbl_events` (có `event_type`, kinh độ, vĩ độ, camera, ảnh). Cảnh báo thiết bị ghi vào `tbl_computer_alerts`, `tbl_cabinet_alerts`.

### A2. Thiết kế chốt (2026-11-30): luồng gửi nằm TRONG CMS-AIS (Avigilon), không tạo chương trình mới
Quyết định: **không** tạo `STM_Notifier`. Luồng nền gửi tin nằm trong `STM_AnNinh_Chay_KM_Avigilon` (chạy liên tục, là nơi sinh sự kiện cháy/khói/biển số). `STM_KhaiThac_AnNinh_BTLTĐ` chỉ cấu hình (người nhận, quy tắc, kênh, xem log, gửi thử = đưa tin vào hàng đợi). `STM_CanhBao_Server` không gửi; Avigilon đọc thêm `tbl_computer_alerts`, `tbl_cabinet_alerts`. Tất cả sự kiện AI và điểm cảnh báo đã gộp trong `tbl_events` (migration V004), nên một bộ đọc là đủ.

Vì có thể có nhiều máy CMS-AIS: cấu hình có cờ "máy này được gửi tin" (chỉ bật ở máy gắn modem/giữ token Zalo). Hàng đợi lấy bằng `FOR UPDATE SKIP LOCKED`. Điểm yếu: cảnh báo thiết bị/ổ đĩa phụ thuộc máy CMS-AIS đang chạy.

```
Avigilon (sự kiện)  ──────────────┐
Monitor/CanhBao ─> tbl_*_alerts ──┼─> tbl_notification_queue (trạng thái, số lần thử)
BTLTĐ "gửi thử" ──────────────────┘            │
                                   Luồng gửi trong CMS-AIS (máy có cờ "được gửi")
                                     ├─ SMS : modem GSM (SilverSea.GSMX64)
                                     ├─ Zalo: HttpClient, OA API (cần Internet)
                                     └─ Email: SilverSea.MailX64 / SmtpClient
```

Bảng mới (script `Database/09_thong_bao.sql`):
| Bảng | Nội dung |
|---|---|
| `tbl_notify_recipients` | tên, số điện thoại, Zalo user id, email, đơn vị, `is_active` |
| `tbl_notify_rules` | loại sự kiện (`fire_smoke`, biển số/khuôn mặt blacklist, `computer_alert`, `cabinet_alert`, `disk_low`...), điểm giám sát, kênh, khung giờ, thời gian chặn gửi lặp (ví dụ 1 tin/camera/5 phút), mức ưu tiên |
| `tbl_notify_rule_recipients` | người nhận của từng quy tắc |
| `tbl_notification_queue` | sự kiện nguồn, kênh, người nhận, nội dung, `status` (pending/sent/failed), `attempts`, `error`, `sent_at` |
| `tbl_notify_channel_config` | tham số kênh (cổng COM, baud, OA id, token Zalo, mã hoá), giữ ở DB để chỉnh từ form |

Quy tắc xử lý: gửi tối đa 3 lần cách nhau tăng dần; lỗi cuối cùng thì ghi `failed` và hiện trong báo cáo; chống lặp theo (loại sự kiện, camera, khoảng thời gian); phân biệt cháy/khói (gửi ngay, ưu tiên cao) với cảnh báo thiết bị (có thể gộp tin).

Nội dung mẫu:
- SMS (không dấu hoặc UCS-2 nếu modem hỗ trợ, giữ dưới 160 ký tự không dấu hoặc 70 ký tự có dấu): `CMS-AIS: CANH BAO KHOI/CHAY. Diem: <ten>. Cam: <ten>. 14:32:10 30/11/2026. GPS: <lat>,<lng>`
- Zalo: nội dung tương tự kèm ảnh khoanh vùng (`image_file`) và đường dẫn tới trang web xem chi tiết.

Form cấu hình: thay `frmSMS`/`frmEmail` cũ bằng màn hình quản lý người nhận, quy tắc, kênh và nút "Gửi thử" trong `CMS-AIS_Client` (nơi vận hành). Phân quyền theo module RBAC hiện có (thêm quyền `notify.manage`, `notify.view`).

### A3. Zalo: điều cần chốt trước khi làm
Theo hiểu biết của tôi (cần đối chiếu tài liệu Zalo hiện hành trước khi code, vì chính sách và giá thay đổi):
- Gửi qua Zalo phải đi qua **Zalo Official Account (OA)** của đơn vị. Gửi tin có ảnh cho cá nhân yêu cầu người đó đã quan tâm OA hoặc vừa tương tác; gửi theo số điện thoại thì dùng ZNS với mẫu tin được duyệt trước và tính phí theo tin.
- Cần Internet từ máy chạy `STM_Notifier`, và quản lý access token (hết hạn ngắn, refresh token dùng một lần) trong `tbl_notify_channel_config`.
- Không có đường chính thống gửi vào nhóm Zalo cá nhân.

### A4. SMS: điều cần chốt
- Mạng nội bộ không ra Internet thì **SMS qua modem GSM (SIM) là phương án khả thi**, dùng thư viện GSM sẵn có. Cần: modem/USB GSM, SIM có gói nhắn tin, một máy giữ cổng COM.
- Nếu có Internet, có thể dùng cổng SMS của nhà mạng (brandname), thay phần gửi bằng REST, giữ nguyên hàng đợi.

### A5. Các bước làm
1. Mở `SilverSea.GSMX64.dll` kiểm tra API, thử gửi SMS thật bằng một console nhỏ (gồm tiếng Việt có dấu).
2. Viết `09_thong_bao.sql` + trigger đẩy sự kiện vào hàng đợi theo quy tắc.
3. Viết luồng gửi trong CMS-AIS (Avigilon): bộ đọc `tbl_events`/`tbl_*_alerts` theo quy tắc, bộ gửi (SMS, rồi Email, rồi Zalo), cờ "máy này được gửi", log. Không tạo chương trình/Service mới.
4. Form quản lý người nhận/quy tắc/kênh trong `STM_KhaiThac_AnNinh_BTLTĐ` (chỉ cấu hình), nút "Gửi thử" (đưa vào hàng đợi), xem log gửi.
5. Gắn nguồn: cháy/khói, biển số blacklist (`IsDoiChieuOK`), khuôn mặt, cảnh báo thiết bị, ổ đĩa (hạng mục B).
6. Đồng thời sửa `ghiHinhFileMp4` từ 12 giây lên 20~30 giây (cấu hình được), đính link video vào tin Zalo. (Gợi ý, thuộc yêu cầu hồ sơ hạng mục 3.)
7. Thêm bài test: giả lập sự kiện vào `tbl_events`, kiểm tra hàng đợi, chống lặp, thử lại khi modem lỗi.

### A6. Phần tái sử dụng tìm thấy trong `dl_khaithac_anninh_v4_github`
Nguồn: `D:\BienBac\Sources\dl_khaithac_anninh_v4\dl_khaithac_anninh_v4_github` (.NET 10, SQL Server + Dapper).

| Thành phần | Dùng được không | Ghi chú |
|---|---|---|
| `SilverSea.MailX64.dll` | Có, **dùng thẳng cho Email** | `MailServer` là hàng đợi gửi nền: `AddMailToSend(MailObject)`, nhiều `MailSender` (SMTP host, port, SSL, tài khoản), có đính kèm (`Attachment`), `RequeueSendErrorMail` để thử lại, sự kiện `SendMailError`/`SendMailComplete`. Bản DLL trùng hệt bản trong `kho_qk` (cùng MD5). |
| `SilverSea.GSMX64.dll` | Có, **dùng thẳng cho SMS** | `SMSServer.AddSMSToSend(...)` (hàng đợi), `SMSDevice` (cổng COM, baud), `GSMModem.SendMessage(msg, phone, unicode)`, `SendConcatSMS` (tin dài), `GetSignalStrength`, `GetCurrentOperator`. Hỗ trợ Unicode nên gửi được tiếng Việt có dấu. Cũng trùng MD5 với bản trong `kho_qk`. |
| Quản lý người nhận cảnh báo Zalo (`frmDanhSachCanhBaoZalo`, `frmThongTinNhanZalo`, `ZaloAlarmRepository`, `UserAlarmInViewpro`, `ThongTinCanhBao`) | Dùng làm **mẫu thiết kế**, phải chuyển sang PostgreSQL | Mỗi người nhận có tên, đơn vị, chức vụ, SĐT, Zalo ID, Zalo OA gửi (`ZaloSenderID`) và cấu hình nhận theo từng loại cảnh báo + từng camera (JSON `AlarmReceiverSetting`, có cả `canhBaoKhoiChay`). Đây chính là mô hình `tbl_notify_recipients` + `tbl_notify_rules` ở mục A2, nên làm theo. |
| Gửi Zalo thật | **Không có** | Repo chỉ quản lý danh sách người nhận. Không có chỗ nào gọi API Zalo. Bảng `tblZaloSender` chỉ có `ID`, `Name`. Phần gửi chắc nằm ở một dịch vụ khác ("ZaloServer", tên lớp `UserAlarmInViewpro`) không có trong thư mục này. |

Hệ quả cho kế hoạch: bước 1 và 3 của A5 rút gọn (khỏi thử và viết kênh Email/SMS, chỉ bọc `MailServer` và `SMSServer`). Kênh Zalo vẫn phải viết mới, hoặc nếu bạn có mã nguồn/bản chạy của dịch vụ Zalo cũ thì gọi lại nó.

---

## B. Giám sát tất cả ổ đĩa và tình trạng ổ cứng

### B1. Hiện trạng
- `STM_Monitor/Forms/Main/MainForm.cs` (~dòng 1441-1500) chỉ đọc `DriveInfo("C")` và `DriveInfo("D")`, bật bằng `isGiamSatDiskSSD`, `isGiamSatDiskData`.
- DB: `tbl_monitored_computers` có đúng hai cột `ssd_disk_status`, `data_disk_status`. Gói MQTT `MQTT_MayTinh_Object` có `ssd`, `data`. Giao diện `MayTinhControl` có hai nhãn cố định "SSD (C)", "DATA (D)".
- Không có kiểm tra sức khoẻ ổ cứng.

### B2. Thiết kế
**Thu thập (Monitor):**
- Dung lượng: `DriveInfo.GetDrives()` lấy mọi ổ `DriveType.Fixed` (có tuỳ chọn thêm ổ di động, ổ mạng), bỏ ổ chưa sẵn sàng.
- Sức khoẻ vật lý: WMI. Nên đọc `MSFT_PhysicalDisk.HealthStatus`/`OperationalStatus` (namespace `root\Microsoft\Windows\Storage`) và `MSStorageDriver_FailurePredictStatus` (`root\wmi`) để lấy cờ SMART báo sắp hỏng; dự phòng `Win32_DiskDrive.Status`. Cần chạy quyền quản trị.
- Giới hạn cần nói rõ: ổ nằm sau RAID cứng hoặc NAS thường không lộ SMART qua WMI, khi đó chỉ báo dung lượng và trạng thái do bộ điều khiển cung cấp (nếu có).
- Ngưỡng cấu hình: cảnh báo khi dung lượng trống dưới X% hoặc dưới Y GB; cảnh báo khi ổ báo `Warning/Unhealthy` hoặc SMART dự báo hỏng. Thay hai cờ SSD/Data bằng một danh sách ổ chọn giám sát (mặc định: tất cả).

**Lưu trữ:** bảng mới `tbl_monitored_computer_disks` (`computer_code`, `drive_letter`, `label`, `media_type`, `total_gb`, `free_gb`, `health`, `smart_failure_predicted`, `updated_at`, khoá chính `computer_code + drive_letter`). Giữ tạm hai cột cũ cho tương thích rồi bỏ sau khi cả server và client đã chuyển.
**Hiển thị:** `MayTinhControl` (Server và Client) chuyển nhãn cố định thành danh sách ổ động (mỗi ổ một dòng: tên, đã dùng/tổng, màu theo mức, biểu tượng sức khoẻ). Cần tính lại bố cục khi máy có nhiều ổ.
**Cảnh báo:** khi vượt ngưỡng, `InsertAlert` ghi lý do (ví dụ "Ổ E: còn 4% (18 GB)"). Dòng cảnh báo này sau đó đi qua hạng mục A để gửi SMS/Zalo.
**Lịch sử:** ghi định kỳ (ví dụ mỗi 15 phút) một dòng/ổ vào `tbl_monitored_computer_disk_history` để báo cáo xu hướng, khớp yêu cầu hồ sơ "ghi lại toàn bộ trạng thái để phân tích sự cố". Có thể gộp luôn CPU, RAM, mạng vào cùng cơ chế lịch sử này.

### B3. Các bước làm
1. Viết lớp `DiskInspector` (dung lượng + WMI) và test độc lập trên máy có SSD, HDD, ổ USB.
2. Thêm bảng `10_o_dia.sql`, sửa `MonitorRepository.UpdateStatus` ghi danh sách ổ trong một transaction.
3. Sửa `MQTT_MayTinh_Object` nếu Server còn nhận qua MQTT, và `MayTinhControl` hiển thị động.
4. Form cấu hình trong `frmOption` của Monitor: chọn ổ, ngưỡng.
5. Báo cáo: thêm cột/tab ổ đĩa vào `frmBaoCaoCanhBao`.

---

## C. Mật khẩu một chiều và tài khoản dùng chung (web + mọi app)

### C1. Hiện trạng
- Mật khẩu lưu **mã hoá hai chiều**: `CryptorEngine.Encrypt/Decrypt` (SilverSea). Mỗi app giải mã ra rồi so sánh chuỗi (`UserCollection.GetUser`, `frmChangePassword`, `frmDoiMatKhau`). Đối tượng `User` giữ mật khẩu thô trong bộ nhớ.
- Tài khoản bị tách đôi: `tbl_users` có `login`/`password_hash` (AES bằng CryptorEngine) và `web_login`/`web_password_hash` (AES khác khoá, hàm `NodeJSWebEncrypt`). `WebAnNinh/models/user.js` giải mã lại để so sánh.
- `login` cũng được mã hoá (và `UNIQUE` trên chuỗi mã hoá).
- Các điểm rò khác khi đọc code:
  - `frmUser.cs` hiện mật khẩu thô lên ô nhập (`txtPassword.Text = user.Password`).
  - `frmLogin` lưu mật khẩu vào file cấu hình (`configs.password`, mặc định "12345") khi tích "nhớ đăng nhập".
  - `WebAnNinh/routes/index.js` `/checkuser` đưa **mật khẩu thô vào payload JWT**.
  - `STM_Monitor` có mật khẩu cục bộ riêng trong file cấu hình, cũng mã hoá hai chiều.
  - Seed `05_rbac_seed.sql` chứa mật khẩu mặc định 123456 dưới dạng AES.
- `RbacRepository.cs` bị sao chép ở 4 app (CMS-AIS, KhaiThac, CanhBao Server, CanhBao Client), cùng bảng `tbl_users`.

### C2. Thiết kế
**Thuật toán:** bcrypt (cost 12), thư viện `BCrypt.Net-Next` cho .NET Framework 4.8 và `bcryptjs` (thuần JS, không cần biên dịch native) cho Node. Hai bên đọc cùng định dạng `$2b$...`. (Phương án thay thế không cần thư viện: PBKDF2-SHA256 với `Rfc2898DeriveBytes` và `crypto.pbkdf2`, nhưng phải tự quy ước định dạng chuỗi, dễ lệch giữa hai nền tảng.)
**Tài khoản dùng chung:** bỏ phân biệt web/app. `tbl_users` chỉ còn `login` (chữ thường, dạng rõ vì là định danh) và `password_hash`. Xoá cột `web_login`, `web_password_hash`. Web và mọi app dùng cùng một bảng và cùng hàm xác thực; quyền vào từng app vẫn do vai trò (`tbl_roles.module`, `tbl_user_roles`) quyết định như hiện nay.
**Thông tin thêm:** thêm `must_change_password boolean`, `password_changed_at`, `failed_attempts`, `locked_until` (khoá tạm sau N lần sai, ví dụ 5 lần/15 phút) để đáp ứng "bảo mật bằng mật khẩu".

### C3. Di chuyển dữ liệu (một lần)
Chỉ chạy được bằng C# vì khoá giải mã nằm trong `CryptorEngine`:
1. Sao lưu DB đầy đủ.
2. Công cụ `Tools/PasswordMigrator`: đọc `login`, `password_hash`, `web_login`, `web_password_hash`; giải mã bằng `CryptorEngine`; băm bcrypt; ghi `login` dạng rõ, `password_hash` mới.
3. **Xung đột có thể xảy ra:** nếu tài khoản app và tài khoản web của cùng người có mật khẩu khác nhau, phải chọn dùng mật khẩu nào. Công cụ sẽ xuất danh sách các tài khoản lệch nhau để chốt trước khi chạy thật (đề xuất lấy mật khẩu của app, buộc đổi ở lần đăng nhập đầu).
4. Kiểm tra mọi tài khoản đăng nhập được bằng mật khẩu cũ, sau đó xoá cột cũ ở bước cuối (script riêng, tách khỏi bước chuyển).
5. Sinh lại seed `05_rbac_seed.sql` với hash bcrypt, đặt `must_change_password = true` cho tài khoản mặc định.

### C4. Sửa code
- Thư viện dùng chung `STM.Auth` (hoặc một file chung được link vào các app) gồm `Hash(password)` và `Verify(password, hash)`. Mục tiêu: sửa một chỗ chứ không sửa 4 bản sao.
- Bỏ thuộc tính mật khẩu thô trên `User`. `UserCollection.GetUser(login, password)` đổi thành xác thực qua `Verify`.
- `frmChangePassword`, `frmDoiMatKhau` (CanhBao Server/Client), `frmChangePassword` (Monitor và KhaiThac): kiểm tra mật khẩu cũ bằng `Verify`, ghi hash mới. Bỏ chuỗi `Encrypt` ở `RbacRepository.AddUser/UpdateUser/ChangePassword`.
- `frmUser`: không hiển thị mật khẩu; để trống nghĩa là giữ nguyên; thêm nút "đặt lại mật khẩu".
- `frmLogin`: chỉ nhớ tên đăng nhập, không lưu mật khẩu vào file cấu hình; xoá thuộc tính `password` khỏi file cấu hình.
- Monitor: mật khẩu cục bộ cũng chuyển sang băm một chiều.
- Web: `models/user.js` đọc `login`, `password_hash` và dùng `bcryptjs.compare`; bỏ hàm `Decrypt`; `/checkuser` chỉ đưa `id` và `login` vào JWT, không đưa mật khẩu (cần kiểm tra ai gọi API này, ví dụ app di động, trước khi đổi).
- Giữ nguyên mã hoá hai chiều cho thứ **bắt buộc phải đọc lại được**: mật khẩu kết nối DB, ES, MQTT (`databasePassword`, `passES`, `MqttServer.serverPassword`). Không băm các thứ này. Bạn nên cân nhắc thêm việc bảo vệ các file cấu hình chứa chúng.

### C5. Kiểm thử
- Cập nhật `STM.Data.Tests` và `WebAnNinh/tests/smoke.js` (hiện chèn `web_login`, `web_password_hash` trực tiếp).
- Kiểm tra chéo: tạo người dùng ở CMS-AIS, đăng nhập được ở KhaiThac, CanhBao Server/Client và web; đổi mật khẩu ở app này, đăng nhập đúng ở app kia và web; mật khẩu cũ bị từ chối; khoá sau 5 lần sai.

---

## 4. Thứ tự và phụ thuộc

| Giai đoạn | Việc | Ghi chú |
|---|---|---|
| 1 | **C** mật khẩu + tài khoản dùng chung | Đổi cấu trúc `tbl_users` nên phát hành đồng loạt cho cả 5 app và web. Làm trước vì các hạng mục sau thêm quyền mới vào RBAC. |
| 2 | **B** giám sát mọi ổ đĩa | Độc lập với A, C. Cho ra nguồn cảnh báo "ổ đĩa" cho A. |
| 3 | **A** dịch vụ gửi SMS, rồi Zalo | SMS làm trước (không phụ thuộc Internet). Zalo làm sau khi chốt OA và đường mạng. |

Phát hành: sao lưu DB, chạy migrator ở môi trường thử bằng bản sao dữ liệu BTLTĐ, cập nhật đồng thời mọi app và web, có kịch bản quay lui (giữ bản sao lưu và cột cũ đến khi xác nhận ổn).

## 5. Câu hỏi mở (cần bạn chốt)

1. "Cho BTLTĐ" là: triển khai hệ thống tại BTLTĐ (khớp với tên project `STM_KhaiThac_AnNinh_BTLTĐ`), hay gửi cảnh báo **tới** BTLTĐ như người nhận? Tôi đang giả định là cách thứ nhất.
2. Mạng ở BTLTĐ có ra Internet không? Quyết định Zalo có làm được hay chỉ làm SMS qua modem GSM.
3. Đã có Zalo OA của đơn vị chưa, và người nhận đã quan tâm OA chưa?
4. Có modem GSM + SIM, hay dùng cổng SMS (brandname) của nhà mạng?
5. Danh sách người nhận và loại sự kiện nào gửi cho ai (cháy/khói gửi ngay cho ai, cảnh báo thiết bị gửi cho ai)?
6. Mật khẩu: nếu tài khoản app và web của cùng một người đang khác nhau, giữ mật khẩu của app (đề xuất) hay web?
7. Có app di động hay hệ thống ngoài nào đang gọi `/checkuser` của web (nhận JWT chứa mật khẩu thô) không?
8. Hồ sơ hạng mục 3 yêu cầu gửi cả Email. Có làm luôn kênh Email trong `STM_Notifier` không (chi phí thêm thấp)?

---

## Tiến độ (2026-11-30)

**Mục A (Email + Zalo) đã viết code, build qua, CHƯA chạy thử với DB và Internet thật.** SMS để sau (lớp `SmsChannel` đang trả "chưa cài đặt"). Mục C (mật khẩu) hoãn theo yêu cầu. Mục B (ổ đĩa) chưa làm.

- `Database/09_thong_bao.sql` (và bản trùng `STM_KhaiThac_AnNinh_BTLTĐ/FaceRecognition/Migrations/V002__thong_bao.sql`): 7 bảng `tbl_notify_*`. Cả hai nơi tự chạy script (idempotent) nên không cần chạy tay.
- CMS-AIS: `FaceRecognition/Notify/NotifyService.cs` (luồng nền, đọc `tbl_events`, `tbl_computer_alerts`, `tbl_cabinet_alerts`, đối chiếu quy tắc, hàng đợi, thử lại, chống lặp) và `NotifyChannels.cs` (Email SMTP, Zalo OA, SMS giữ chỗ). Khởi động trong `MainForm_Load`. Chỉ máy trùng `tbl_notify_settings.sender_machine` mới gửi.
- BTLTĐ: `FormThietLapCauHinh/frmCauHinhThongBao.cs` (người nhận, quy tắc, kênh, máy gửi, gửi thử, nhật ký), mở từ nút Email/SMS trong form Tùy chọn.
- Zalo: gọi `oa/message/cs` (tin chữ, rồi ảnh qua `upload/image` + `attachment_id`) và làm mới token qua `oauth.zaloapp.com/v4/oa/access_token`. **Cú pháp lấy từ tài liệu bên thứ ba, chưa đối chiếu tài liệu chính thức Zalo**: cần thử thật với OA. Zalo chỉ gửi được cho người đã quan tâm/tương tác OA.
- Khi bật lần đầu, con trỏ đọc bắt đầu từ cuối bảng (không gửi lại lịch sử); sự kiện cũ hơn 1 ngày bị bỏ qua.
- Mật khẩu SMTP/Zalo hiện lưu dạng chữ thường trong `tbl_notify_channel_config` (chưa mã hóa).
