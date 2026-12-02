# Kế hoạch chuyển WebAnNinh sang PostgreSQL (chỉ project này) — bản 2, bỏ giao thông

Soạn lại 2026-11-19. DB **dùng chung với STM_CanhBao_Server** (`dbstmanninh_test`, sau là DB thật); không tạo schema riêng. Phạm vi: **chỉ `STMAnNinh\WebAnNinh`** (Node.js, khác các project .NET). **Giao thông không thuộc hệ thống này: bỏ khỏi web, không thêm bảng PG cho giao thông.** Danh sách bảng/cột PG cần thêm cho phần an ninh: `docs\BANG_CAN_THEM_POSTGRESQL.md`.

> **Cập nhật:** `config.json`, `config.sample.json` và `web.config` đã bỏ. Mọi cấu hình khai trong `.env` hoặc biến môi trường (xem `config.js`, `.env.example`). Các chỗ nhắc tới ba file này bên dưới là ghi chép cũ.

## 0. Trạng thái (2026-11-20): ĐÃ CHUYỂN, đã kiểm thử trên PostgreSQL thật

**Khác bản kế hoạch bên dưới (đọc mục này trước):**
- Cảnh báo AI nay nằm chung trong **`tbl_events`** (cột `event_type`: 1 khói cháy, 2 đám đông, 3 vùng cấm, 4 đánh nhau, 5 ngã, 6 vũ khí, 7 camera bị che; xem `docs\KE_HOACH_GOP_BANG_SU_KIEN.md`) thay cho các bảng `tbl_*_events` riêng; vũ khí và camera bị che dùng được ngay (không còn `tbl_weapon_events`/`tbl_camera_tamper_events`). Khuôn mặt vẫn `tbl_face_events`.
- **Đã làm:**
  - `db\index.js`: một pool `pg`, ping lúc khởi động (không nối được thì in lỗi rõ và thoát mã 1), `application_name = webanninh`.
  - `db\catalog.js`: tài khoản web, xe, đối tượng.
  - `db\events.js`: báo cáo sự kiện với danh sách loại cố định, tham số `$n`, phân trang SQL `limit/offset`; cột trả về dùng tên cũ nên EJS gần như không đổi.
  - `models\user.js`: nạp lại tài khoản từ DB khi đăng nhập không khớp (tối đa 1 lần/5 giây). `models\diemgs.js`, `routes\{index,anninh,khuonmat,bienso}.js` chuyển sang `db\`.
  - `app.js`: kiểm tra PG trước khi mở cổng; biến `PORTWEB` ghi đè cổng khi test.
  - Cấu hình bí mật **chỉ từ biến môi trường** (`config.js`, mẫu `.env.example`; có thể đặt trong môi trường service hoặc file `.env` không đưa vào git): `PGHOST, PGPORT, PGDATABASE, PGUSER, PGPASSWORD, SESSION_SECRET, JWT_SECRET, WEB_AES_KEY` (32 ký tự) `, WEB_AES_IV` (16 ký tự, phải giống phần mềm C#) `, FACE_API_KEY`. Thiếu biến thì web thoát mã 1 và nêu tên biến (không in giá trị). `config.json` chỉ còn cổng, đường dẫn, số dòng/trang, địa chỉ MQTT; không còn mật khẩu hay khóa nào trong mã (đã bỏ chuỗi khóa cứng ở app.js, user.js, index.js, khuonmat.js).
  - `db\tao_role_web.sql`: role chỉ `SELECT` (đã thử: INSERT và bảng khác bị từ chối).
- **npm:** thêm `pg`, bỏ `mssql`, `tedious`. Không còn `configDBAN`/`configDBCAM` (đăng nhập đọc `tbl_users`, không còn `View100DB`).
- **Đã xóa** (khôi phục được từ git): 7 route giao thông (`giaothong, dendo, devach, dungdo, mubaohiem, quasonguoi, retrai`) cùng view/partial/script giao thông và tốc độ, `thongke`, `headerPhatNong*`, các file `*_bak`/`bienso_123`; route `/biensocapnhat` (đọc bảng đèn đỏ); lựa chọn "Tai nạn"; ba endpoint thống kê giao thông (`thongkedendonamnay`, `thongketocdonamnay`, `thongkehomnay`: nhận câu SQL từ trình duyệt). Trang di động chỉ còn Khuôn mặt, Biển số, Cảnh báo an ninh.
- **Sửa kèm:**
  - `/checkuser` thiếu `require('jsonwebtoken')`; `deserializeUser` treo request khi tài khoản đã bị xóa; `req.logout` theo passport 0.4.
  - Tên bảng không còn đi qua trình duyệt: `data-tenbangsql` giờ là mã loại, `/veTrenAnhKhuonMat` luôn đọc `tbl_face_events` theo id hoặc tên ảnh.
  - Số nguyên đọc nghiêm ngặt (`'1; drop...'` không còn thành 1); danh sách loại chỉ nhận khóa riêng (`__proto__`, `constructor` bị từ chối).
- **Giữ nguyên có chủ đích:** Elasticsearch (biển số, tìm khuôn mặt theo ảnh, tên index `tblevent_yyyy_MM`/`tbleventbs_...`), dịch vụ khuôn mặt ngoài (`:8080`) và VMS playback không đổi.
- Điều kiện `LaneLocation` ở báo cáo an ninh bỏ (bảng sự kiện AI không có cột này); ô "điểm giám sát" lọc theo `camera_index`, `-1`/rỗng = tất cả.

**Kiểm thử:** `node tests/smoke.js` (cần `PGHOST/PGPORT/PGUSER/PGPASSWORD`, tài khoản có quyền CREATE DATABASE) tạo database tạm từ Avigilon `Database\01..04`, nạp dữ liệu mẫu rồi chạy web thật qua HTTPS: **44/44 đạt** (thêm: thiếu biến môi trường, khóa AES sai độ dài).
- Khởi động, sai mật khẩu PG, đăng nhập (mã hóa AES khớp thuật toán C#, đã so cùng khóa/IV với .NET), tài khoản tạo sau khi web chạy, đăng xuất.
- 7 loại an ninh (đúng loại, bỏ dòng đã xóa, giờ hiển thị không lệch, id bigint lớn hơn 2^31, qua hai tháng, lọc camera).
- 17 bộ lọc khuôn mặt (giới tính, tuổi, cảm xúc, khẩu trang, kính, râu, đối tượng, cảnh báo, khoảng tháng), giao diện di động.
- Chuỗi tấn công vào mọi tham số (bảng còn nguyên, web vẫn sống), chi tiết khuôn mặt, ngắt kết nối PG giữa chừng (tự nối lại).

**Việc còn lại (khi triển khai):**
1. Tạo role bằng `db\tao_role_web.sql`, rồi điền `config.json` hoặc `PGPASSWORD`.
2. `npm ci`.
3. Thử bằng trình duyệt trên dữ liệu thật.
4. Dịch vụ khuôn mặt ngoài (`faceSearch0`, `veTrenAnhKhuonMat0`) không đọc SQL từ web nên không đổi; nếu nó tự đọc SQL Server thì phải chuyển riêng.

---

## 1. Hiện trạng (đã đo)
- Web báo cáo **Node.js + Express + EJS** (`stmweb`), HTTPS (`app.js`, cổng `config.json: portweb`), đăng nhập `passport`/`express-session`, nhận MQTT, tìm biển số bằng **Elasticsearch**. Truy cập SQL Server bằng **`mssql` + `tedious`**: mỗi truy vấn tạo `new sql.ConnectionPool(...)` rồi `sql.close()`; câu lệnh **ghép chuỗi**.
- `config.json` có 3 khối DB: `configDB`, `configDBAN` (cùng `DBSTMANNINH_KhoQuanKhi`) và `configDBCAM` (`View100DB` của ViewPro, chỉ để đọc `tblUser` đăng nhập web); tài khoản/mật khẩu để **rõ** trong file.
- Tên bảng sự kiện ghép theo tháng bằng `moment` rồi lặp từng tháng; có chỗ **trình duyệt gửi tên bảng** (`req.body.tenbangsql`) rồi nối vào SQL (rủi ro tiêm SQL).
- Mã đọc cột theo tên cũ (`.ID`, `.EventDateTime`, `.TenNhanVien`...), EJS hiển thị lại các tên đó.

### Phần sẽ **giữ và chuyển**
| Chức năng (route) | Bảng cũ | Bảng PG |
|---|---|---|
| Đăng nhập web (`models/user.js`) | `tblUser` (View100DB) | `tbl_users` (`web_login`, `web_password_hash`) |
| Danh sách xe (`models/diemgs.js`) | `tblVehicle` | `tbl_vehicles` |
| Danh sách đối tượng (`khuonmat.js`) | `tblNhanVien` | `tbl_employees` |
| Báo cáo khuôn mặt (`khuonmat.js`) | `tblEvent_yyyy_MM` | `tbl_face_events` |
| Báo cáo an ninh (`anninh.js`) | `tblEventVungCam_`, `DamDong_`, `KhoiChay_`, `DanhNhau_`, `Nga_` | `tbl_restricted_area_events`, `tbl_crowd_events`, `tbl_fire_smoke_events`, `tbl_fight_events`, `tbl_fall_events` |
| Báo cáo an ninh: **vũ khí**, **camera bị che** | `tblEventVuKhi_`, `tblEventCamChe_` | `tbl_weapon_events`, `tbl_camera_tamper_events` (**bảng mới**, `docs\BANG_CAN_THEM_POSTGRESQL.md` mục B) |
| Biển số (`bienso.js`) | Elasticsearch | không đổi |

### Phần **bỏ** (không liên quan giao thông)
Các route/trang giao thông: `giaothong.js`, `dendo.js`, `devach.js`, `dungdo.js`, `mubaohiem.js`, `quasonguoi.js`, `retrai.js` (+ EJS tương ứng: `giaothong*`, `dendo*`, `devach*`, `dungdo*`, `mubaohiem*`, `quasonguoi*`), phần giao thông (`tblEventRL_/SP_...`) ở `index.js` và `bienso.js`, lựa chọn "Tai nạn" ở báo cáo an ninh (`tblEventTN_`), và ghi `tblTaoFileBangChung*`/cập nhật xử phạt. Không xóa file; chỉ gỡ mount trong `app.js` và menu `views/partials`. Các file `_bak`/`_123` không được mount: xóa nếu muốn gọn.

## 2. Cấu trúc đích
```
WebAnNinh\
  db\
    index.js          Pool pg dùng chung (đọc config.json), query(sql, params), ping lúc khởi động, log lỗi
    events.js         Báo cáo sự kiện: whitelist loại → bảng PG, điều kiện là tham số $1..$n, alias cột về tên cũ
    users.js, vehicles.js, employees.js
  config.json         một khối "configDB": { host, port, database, user, password }  (bỏ configDBAN/configDBCAM)
  config.sample.json  mẫu không chứa mật khẩu
```
- Chỉ thêm npm **`pg`** (^8); bỏ `mssql`, `tedious`. `pg.types.setTypeParser(20, parseInt)` để `bigint` (id) ra số; `timestamp` không múi giờ giữ giờ cục bộ như `moment`.
- **Một pool cho cả ứng dụng**, thay cho mỗi truy vấn một pool.
- Cột trả về dùng **alias tên cũ** (`event_time as "EventDateTime"`...) sinh từ `Avigilon\Tools\DbMigrator\column_map.tsv` (+ cột mới của vũ khí/camera bị che theo cùng quy ước), nên `routes\*.js` và EJS gần như không đổi.
- **Whitelist**: `events.js` chỉ nhận mã loại (`khuonmat`, `vungcam`, `damdong`, `khoichay`, `danhnhau`, `nga`, `vukhi`, `camche`), tự chọn bảng PG; không nhận tên bảng từ trình duyệt.
- **Truy vấn theo khoảng `event_time`** trên bảng cha partition (bỏ vòng "mỗi tháng một bảng"); tham chiếu một bản ghi là `(loại, id)`.
- Sau khi bỏ giao thông, web **chỉ đọc** → role PostgreSQL chỉ `SELECT`.

## 3. Các bước
### Bước 0 — Chuẩn bị
1. Nhánh git riêng; sao lưu DB; kiểm Node đang chạy (cần ≥ 14).
2. DB đích đã có các bảng ở mục 1; **nếu muốn hiện vũ khí/camera bị che thì phải chạy migrate thêm `tbl_weapon_events`, `tbl_camera_tamper_events`** (script do project quản DB thực hiện, mục B của tài liệu bảng cần thêm); chưa có thì ẩn hai lựa chọn này.
3. `tbl_users` có `web_login/web_password_hash` (tạo bằng phần mềm C# đã chuyển).

### Bước 1 — Hạ tầng DB
1. `npm i pg`, `npm rm mssql tedious`; `db/index.js`; `config.json` mới (một khối `configDB`) + `config.sample.json`; mật khẩu có thể lấy từ biến môi trường (`PGPASSWORD`), file thật không đưa vào git.
2. `app.js`: bỏ `require("mssql")`/`sql.close()`; khi khởi động `db.ping()`, lỗi thì thoát với thông báo rõ.
3. Điểm dừng: `node app.js` khởi động, kết nối PG; sai cấu hình báo lỗi rõ.

### Bước 2 — Người dùng, danh mục
1. `models/user.js`: `select id, name, web_login, web_password_hash from tbl_users where web_login is not null and is_active`; giải mã AES giữ nguyên; nạp lại danh sách khi đăng nhập thất bại hoặc theo chu kỳ, để tài khoản mới tạo ở phần mềm C# vào được mà không khởi động lại web.
2. `models/diemgs.js`: `LoadBienSoDen` → `tbl_vehicles where status = 0 order by plate_number`; bỏ phần comment `tblDiemGiamSatLog`.
3. `routes/khuonmat.js`: `tblNhanVien` → `employees.list()` (alias tên cũ, `order by full_name`).

### Bước 3 — Báo cáo khuôn mặt và an ninh
1. `db/events.js`: `search(loai, from, to, conds)`, `byId(loai, id, cols)`, `byImage(loai, fileAnh)`.
2. `routes/khuonmat.js` và `routes/anninh.js` (`baocaoanninhTimKiem`): thay chuỗi ghép + vòng theo tháng bằng `events.*`; bỏ `req.body.tenbangsql` (client gửi mã loại + id); `XacNhanXoa`, camera, độ tin cậy, trạng thái kiểm duyệt thành điều kiện tham số (`false/true`, không `'0'/'1'`).
3. Loại **vũ khí** (`vukhi`) và **camera bị che** (`camche`): thêm vào `events.js`/`anninh.js` khi bảng PG đã có; hiển thị `alert_content` (`sung`/`dao`, `CamChe`/`LechGoc`) và tọa độ khung.
4. Điểm dừng: so khớp với web cũ trên cùng khoảng ngày (số dòng, bản ghi mẫu), phân trang, chi tiết/ảnh đúng.

### Bước 4 — Gỡ giao thông
Gỡ mount route giao thông trong `app.js`, menu/đường dẫn trong `views/partials`, phần giao thông ở `index.js` (trang chủ chỉ còn thống kê an ninh/khuôn mặt) và `bienso.js`; bỏ lựa chọn "Tai nạn". Kiểm không còn liên kết chết.

### Bước 5 — Dọn dẹp và kiểm tra tĩnh
- Grep không còn: `mssql`, `tedious`, `ConnectionPool`, `top(`, `N'`, `tbl[A-Z]`, `configDBAN`, `configDBCAM`, `tenbangsql` nối vào SQL, `tblEventRL|SP|DV|DD|MBH|NC|SoNguoi|VC|TN`.
- `node --check` toàn bộ `routes\*.js`, `models\*.js`, `db\*.js`; chạy thử bằng PG tạm có schema Avigilon + dữ liệu mẫu, gọi từng route bằng `supertest`/`curl`.
- Đối chiếu tên bảng/cột trong `db\events.js` với `02_tables.sql` (và migrate bảng mới).

### Bước 6 — Kiểm thử (cần PG thật có dữ liệu)
| Chức năng | Cách kiểm |
|---|---|
| Khởi động/kết nối | sai host/mật khẩu → thoát với lỗi rõ; ngắt PG giữa chừng → lỗi gọn, tự nối lại |
| Đăng nhập | tài khoản có `web_login` đăng nhập được; tài khoản mới sau khi web chạy cũng được |
| Khuôn mặt | lọc ngày (cùng tháng/qua tháng/qua năm), camera, đối tượng, phân trang, chi tiết, ảnh |
| An ninh | vùng cấm, đám đông, khói cháy, đánh nhau, ngã (+ vũ khí, camera bị che nếu đã có bảng) |
| Biển số (ES) | không đổi |
| Bảo mật | chuỗi có `'`, `;--` trong ô tìm kiếm: không lỗi/không lộ dữ liệu; sửa tham số loại/id ở client không đọc được bảng khác |
| Giờ/số | giờ đúng (PG `timestamp`), id lớn hiển thị đúng |
| Menu | không còn mục giao thông |

### Bước 7 — Triển khai
1. Avigilon/Server đã chạy PG (và đã migrate bảng vũ khí/camera bị che nếu dùng); tạo role `SELECT` cho web.
2. Dừng web, `npm ci`, cập nhật `config.json` (một khối PG), khởi động lại (service/`web.config` giữ nguyên), theo dõi log.
3. Rollback: giữ bản code và `config.json` cũ + SQL Server vài ngày.

## 4. Quyết định mặc định (đổi nếu bạn muốn)
1. **Bỏ giao thông** khỏi web; không thêm bảng PG giao thông.
2. Vũ khí/camera bị che: hiện **khi** `tbl_weapon_events`/`tbl_camera_tamper_events` đã được thêm; chưa có thì ẩn.
3. Cột tên cũ qua alias (không đổi EJS).
4. Một khối cấu hình DB, một pool; bỏ `configDBCAM` (đăng nhập đọc từ `tbl_users`).
5. Mật khẩu không nằm trong `config.json` được commit; `ssl\*.key` không đưa vào git.
6. Role PostgreSQL chỉ `SELECT` cho web.
7. Elasticsearch, MQTT, HTTPS, passport, EJS: không đổi.

## 5. Rủi ro
- ~35 câu truy vấn còn lại (sau khi bỏ giao thông) vẫn ghép chuỗi: sót cú pháp T-SQL (`top(n)`, `N'..'`, `getdate()`, `isnull`, `[tên]`) chỉ lộ khi chạy → chạy từng route với PG thật.
- Kiểu: `bigint` trả chuỗi (xử lý bằng `setTypeParser`), `boolean` thay `bit` (`XacNhanXoa = '0'` → `false`), `timestamp` không múi giờ.
- Dữ liệu tháng chưa có partition nằm ở `*_default`: đúng nhưng chậm.
- `web_login` chưa được tạo khi migrate người dùng → không ai đăng nhập được: kiểm Bước 0.
- Gỡ giao thông: sót liên kết/menu dẫn tới route đã gỡ.
- Không có dữ liệu thật trên máy này: kiểm thử đầy đủ do bạn chạy.

## 6. Ước lượng
| Bước | Công |
|---|---|
| 0-1 chuẩn bị + `db\` + cấu hình | 0,5 ngày |
| 2 người dùng, xe, nhân viên | 0,5 ngày |
| 3 báo cáo khuôn mặt + an ninh (+ vũ khí/camera bị che) | 1,5-2 ngày |
| 4 gỡ giao thông | 0,25 ngày |
| 5 dọn dẹp + kiểm tra tĩnh + chạy thử PG tạm | 0,5-1 ngày |
| 6-7 kiểm thử + triển khai (do bạn chạy) | 1 ngày |
| **Tổng** | **~4-5 ngày** |
