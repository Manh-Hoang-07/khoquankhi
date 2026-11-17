# STM.Databases.PostgreSql

Lớp kết nối PostgreSQL dùng chung (Npgsql + Dapper). **Độc lập**: chỉ phụ thuộc 2 gói NuGet
`Npgsql` và `Dapper`, không tham chiếu project/DLL nào khác. Target `net48` và `net8.0`.

## Dùng ở project khác
1. Copy nguyên thư mục này vào solution (bỏ `bin/`, `obj/`), `Add > Existing Project`, rồi Add Project Reference.
   Hoặc `dotnet pack -c Release` để lấy `.nupkg`.
2. Dùng:

```csharp
using STM.Databases.PostgreSql;

IPgConnection db = new PgConnection("localhost", "mydb", "user", "pass");   // hoặc new PgConnection(connectionString)
db.Open();                                                                  // ném PgException nếu không kết nối được

DataTable t    = db.GetTable("select * from event where id = @id", new { id = 5 });
long newId     = db.InsertAndGetId("insert into foo (name) values (@n)", new { n = "a" });   // tự thêm RETURNING ID
List<Foo> foos = db.Query<Foo>("select * from foo where age > @a", new { a = 18 });
db.ExecuteTransaction(new[] { new PgStatement("update ..."), new PgStatement("delete ...", new { id = 1 }) });
var rows = await db.GetTableAsync("select ...", null, cancellationToken);

try { db.ExecuteCommand("insert ..."); }
catch (PgException ex) { Log(ex.SqlState, ex.ConstraintName, ex.Sql, ex.InnerException); }
```

## Xử lý lỗi (`ThrowOnError`)
| Chế độ | Hành vi khi lỗi |
|---|---|
| `true` (**mặc định**) | Ném `PgException` (có `Operation`, `Sql`, `SqlState`, `TableName`, `ColumnName`, `ConstraintName`, `IsConnectionError`, `InnerException`). |
| `false` (kiểu cũ) | Không ném. `GetTable/GetDataSet/GetValue/Query` trả `null`, `ExecuteCommand` trả `false`, `InsertAndGetId` trả `-1`, `Open()` trả `false`. |

Cả hai chế độ đều ghi `LastError`, `LastException`, `LastSql` và bắn `DatabaseConnectionErrorEvent`.
Hủy bằng `CancellationToken` luôn ném `OperationCanceledException` (không tính là lỗi kết nối).

## Tên bảng/cột hoa/thường (`AutoQuoteIdentifiers`, mặc định **tắt**)
PostgreSQL đổi tên không ngoặc kép thành chữ thường. Với schema mới (tên chữ thường) bạn không cần gì.
Nếu schema giữ tên viết hoa kiểu SQL Server (`"tblEvent"`) mà câu SQL viết lẫn lộn hoa/thường, đặt
`AutoQuoteIdentifiers = true`: thư viện đọc danh sách bảng/cột từ DB và tự đặt ngoặc kép đúng tên
(xem `IdentifierQuoter.cs`). Từ khóa SQL trùng tên cột (`Order`, `Group`, `User`...) không được tự quote:
viết sẵn `"Order"`. Sau khi tạo bảng/cột mới lúc app đang chạy, gọi `RefreshIdentifiers()`.

## Hàm kiểu cũ (`IPgConnectionCompat`)
`GetNumberOfRecords(tableName[, condition])` và `ExecuteCommand(sql, "@p", byte[] ...)` (1-3 tham số nhị phân)
nằm trong `IPgConnectionCompat` / `PgConnection.Compat.cs`, chỉ để code cũ chạy tiếp.
Code mới dùng `IPgConnection` và tham số `@ten`. Xóa file `IPgConnectionCompat.cs` + `PgConnection.Compat.cs`
được nếu project không cần.

## Cấu trúc thư mục
| Thư mục / file | Nội dung |
|---|---|
| `Abstractions/IPgConnection.cs` | Giao diện chính, `PgStatement`, `PgErrorEventHandler` |
| `Abstractions/IPgConnectionCompat.cs` | Giao diện hàm kiểu cũ |
| `Exceptions/PgException.cs` | Ngoại lệ có đủ thông tin debug |
| `Connection/PgConnection.cs` | Trạng thái, Open/Close, chạy lệnh và xử lý lỗi |
| `Connection/PgConnection.ConnectionString.cs` | Thuộc tính cấu hình, dựng chuỗi kết nối |
| `Connection/PgConnection.Queries.cs`, `.Async.cs` | Truy vấn đồng bộ / async, giao dịch |
| `Connection/PgConnection.Schema.cs`, `.BulkCopy.cs` | Kiểm tra bảng/cột, nhập hàng loạt |
| `Connection/PgConnection.Compat.cs` | Hàm kiểu cũ |
| `Identifiers/` | Tự đặt ngoặc kép tên bảng/cột (tùy chọn): `IdentifierQuoter.cs`, `PgConnection.Identifiers.cs` |
| `Internal/` | Hỗ trợ nội bộ: `DateTimeHandler.cs`, `ResultReader.cs` |

Namespace giữ phẳng (`STM.Databases.PostgreSql`), thư mục chỉ để dễ tìm file.

## Lưu ý khác
- Một đối tượng dùng chung nhiều luồng được: mỗi lệnh mượn connection từ pool rồi trả ngay.
- Luôn dùng `@ten` + `param`. Chỉ ghép chuỗi cho tên bảng/cột lấy từ danh sách cố định.
- `DateTime` vào cột `timestamp` (không múi giờ): `Kind` bị bỏ, `Utc` đổi sang giờ local. Đây là cấu hình toàn cục
  của Dapper (`SqlMapper.AddTypeHandler`), áp dụng cho cả process.
- `Close()`/`Dispose()` không đóng pool dùng chung; dùng `ClearPool()` nếu thật sự cần.
- `ApplicationName` mặc định là tên assembly đang chạy.
- `ConnectionString` có thể gán thẳng chuỗi Npgsql đầy đủ (SslMode, Search Path...).
- Test: thư mục `STM.Databases.PostgreSql.Tests` (cạnh thư viện, không cần copy theo): `dotnet test`.
