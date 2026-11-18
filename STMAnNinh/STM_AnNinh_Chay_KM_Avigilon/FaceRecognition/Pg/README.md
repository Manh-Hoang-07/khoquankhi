# Pg — lớp truy cập PostgreSQL (v1.0)

Mỗi project độc lập: muốn dùng thì **copy** thư mục `Pg` này vào project đó (Add Existing Item). Phụ thuộc NuGet: `Npgsql` 8.0.8, `Dapper` 2.1.35. Không chứa tên bảng hay câu SQL nào.
Số phiên bản ở đầu `Db.cs` (`Db.Version`) chỉ để biết bản nào đang dùng; mỗi project tự sửa bản của mình.

```csharp
var db = new Db(new PgOptions { Host = "localhost:5432", Database = "dbstmanninh_test", Username = "...", Password = "..." });
db.Error += (sql, ex) => log.Error(ex.Message + " | " + sql);   // ghi log tập trung, lỗi vẫn được ném
string err; if (!db.Ping(out err)) { ... }

List<T> rows = db.Query<T>("select * from tbl_x where id > @id", new { id = 5 });
T one        = db.QueryFirstOrDefault<T>("select * from tbl_x where id = @id", new { id });
DataTable t  = db.GetTable("select ...", new { ... });                  // cho lưới/báo cáo
long newId   = db.Scalar<long>("insert into tbl_x (a) values (@a) returning id", new { a = 1 });
int n        = db.Execute("update tbl_x set a = @a where id = @id", new { a = 2, id = 1 });
db.InTransaction(tx => { tx.Execute("..."); tx.Execute("..."); });      // lỗi thì rollback
var rows2 = await db.QueryAsync<T>("...", new { });                     // async: Query/Scalar/Execute/GetTable
```

- Mỗi lệnh mượn kết nối từ pool rồi trả ngay; một `Db` dùng chung nhiều luồng.
- Lỗi luôn được ném lên (Npgsql exception); app tự `catch` ở nơi cần chạy tiếp.
- Tham số: object ẩn danh, `DynamicParameters` hoặc `IDictionary<string, object>`. Luôn dùng `@ten`, không ghép giá trị vào chuỗi SQL.
- Cột `snake_case` ↔ thuộc tính `PascalCase`. `DateTime` ↔ `timestamp` (bỏ Kind, Utc đổi sang giờ máy).
- `Crud\` (tùy chọn): `EntityRepository<T>` + `[Table("...")]`/`[Column("...")]` cho bảng phẳng (insert/update/get/delete/count).
- Chưa có (viết khi cần): bulk copy, tự quote tên bảng/cột.
