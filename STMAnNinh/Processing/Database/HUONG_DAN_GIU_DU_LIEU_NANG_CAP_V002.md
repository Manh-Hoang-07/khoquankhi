# Hướng dẫn thủ công: giữ dữ liệu, nâng CSDL cũ (version 3, 4, 5...) lên bản chỉ còn V001/V002

Áp dụng cho: CSDL `dbstmanninh` trên `192.168.1.115:5432`, user `postgres`, đã ghi
version cao hơn 2 (3, 4, 5, ...) trong `tbl_schema_versions`, còn bản build mới chỉ
nhúng `V001` và `V002` (`LatestVersion = 2`). Mở app sẽ lỗi `SchemaTooNewException`.

Mục tiêu: **không xóa dữ liệu**, để app tự chạy lại `V001` và `V002` (giữ nguyên
mọi bảng và dữ liệu, thêm 2 bảng sức khoẻ máy/camera, ghi checksum mới).
Cách làm: xóa **toàn bộ** lịch sử migrate của module `anninh_xuly` trong
`tbl_schema_versions`, rồi mở app. `EnsureDatabase` thấy `cur = 0 < 2`, chạy lại
V001 và V002 trong một giao dịch, ghi lại lịch sử và checksum.

Vì mọi thay đổi của các version cũ đã gộp hết vào `V001`/`V002`, CSDL ở version
3, 4 hay 5 làm giống nhau.

> Cách này chỉ an toàn vì `V001` và `V002` chạy lại được trên CSDL đã có dữ liệu:
> `V001` dùng `CREATE TABLE IF NOT EXISTS`, `CREATE OR REPLACE FUNCTION` và
> `DROP TRIGGER IF EXISTS`; `V002` dùng `ON CONFLICT ... DO NOTHING` cho mọi
> `INSERT`. Không câu nào xóa dữ liệu, mật khẩu đã đổi cũng không bị ghi đè.
> Cập nhật mỗi checksum thủ công **không** làm được việc này: version đã có và
> checksum khớp thì `Migrator` bỏ qua, không chạy SQL.

## 1. Điều kiện trước

- Đã build bản mới (chỉ còn V001/V002).
- Đã cài **PostgreSQL 19** trên máy làm việc (dùng `C:\Program Files\PostgreSQL\19\bin\psql.exe`
  và `pg_dump.exe`). Không dùng bản 18: `pg_dump` bản 18 không đọc được server 19.
- Đóng CMS-AIS và mọi phần mềm đang dùng CSDL này.
- Không chạy `tao_db.ps1` trước khi xóa lịch sử: script sẽ ném lỗi
  `CSDL đang ở version X ... mới hơn các script ở đây (tối đa 2)`.

## 2. Sao lưu

Chạy trong PowerShell. File bản sao lưu được lưu **cùng thư mục đang mở PowerShell**
(nhập `pwd` để xem đường dẫn hiện tại), tên `dbstmanninh_before_v002.dump`, định
dạng **custom** (`-Fc`), chỉ mở lại được bằng `pg_restore` (bản 19 trở lên).

```powershell
$env:PGPASSWORD = '<mật khẩu postgres>'
& 'C:\Program Files\PostgreSQL\19\bin\psql.exe' -h 192.168.1.115 -p 5432 -U postgres -d postgres -c "select pg_terminate_backend(pid) from pg_stat_activity where datname = 'dbstmanninh' and pid <> pg_backend_pid();"
& 'C:\Program Files\PostgreSQL\19\bin\pg_dump.exe' -h 192.168.1.115 -p 5432 -U postgres -Fc dbstmanninh -f dbstmanninh_before_v002.dump
```

Kiểm tra sau khi chạy: file `dbstmanninh_before_v002.dump` phải tồn tại và có dung
lượng > 0. Chưa kiểm tra được thì **dừng, đừng làm tiếp** các bước sau.

## 3. Kiểm tra trạng thái hiện tại

```sql
select version, name, checksum, applied_at
from tbl_schema_versions
where module = 'anninh_xuly'
order by version;

select to_regclass('tbl_machine_health') as machine_health,
       to_regclass('tbl_camera_status') as camera_status,
       to_regclass('ix_tbl_camera_status_machine') as index_machine;
```

Kỳ vọng: thấy version 1, 2 và một hoặc nhiều version > 2 (3, 4, 5...), ba đối
tượng cuối đều `NULL` (chưa có). Ghi lại tên các version đó trước khi xóa, để đối
chiếu với phần đã gộp vào V001/V002.

## 4. Xóa toàn bộ lịch sử migrate của module

Chỉ xóa bảng `tbl_schema_versions`, không sửa bảng dữ liệu nào. Chạy với user
`postgres` trên DB `dbstmanninh`. Chỉ xóa `module = 'anninh_xuly'`, để các module
khác dùng chung CSDL không bị ảnh hưởng:

```sql
begin;

delete from tbl_schema_versions
where module = 'anninh_xuly';

commit;
```

Xóa xong mở CMS-AIS ngay. `EnsureDatabase` thấy `cur = 0 < 2`, chạy lại V001 và
V002 trong một giao dịch và ghi lại lịch sử với checksum mới. Nếu lỗi ở giữa,
giao dịch bị hủy, lịch sử vẫn trống và dữ liệu vẫn nguyên: làm lại từ bước 4,
không cần khôi phục.

## 5. Kiểm tra lại

```sql
select version, name, checksum
from tbl_schema_versions
where module = 'anninh_xuly'
order by version;

select to_regclass('tbl_machine_health') as machine_health,
       to_regclass('tbl_camera_status') as camera_status,
       to_regclass('ix_tbl_camera_status_machine') as index_machine;
```

Phải thấy đúng version 1 và 2 với checksum mới (app tự ghi), ba đối tượng cuối
không `NULL`, và các bảng dữ liệu cũ vẫn còn nguyên số dòng.

## 6. Nếu vẫn lỗi

- Lỗi thiếu bảng/cột khác: CSDL cũ còn thay đổi chưa gộp vào `V001`/`V002`
  (`CREATE TABLE IF NOT EXISTS` bỏ qua bảng đã có, nên cột mới không tự xuất
  hiện). Dừng lại, khôi phục từ bản dump ở bước 2 và gộp nốt phần thiếu vào
  `V001` trước khi làm lại.
- Lỗi ở bước 4 (chạy lại migrate): giao dịch đã tự hủy, lịch sử vẫn trống và
  dữ liệu nguyên vẹn. Đọc thông báo lỗi rồi làm lại từ bước 4.
