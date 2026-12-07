# MigrationCheck

Kiểm tra migrate và repository của STM_CanhBao trên một **DB thử**, không chạy trên DB thật.

1. Chuẩn bị DB thử: tạo DB mới, nạp schema nền (`Database\01_rbac.sql` ... `04_triggers.sql` của STM_AnNinh), rồi nạp `seed.sql` (5 tủ mẫu có dữ liệu cột cũ).
2. Chạy từ thư mục `STM_CanhBao_Server`:

```
dotnet run --project Tools\MigrationCheck -- STM_CanhBao\Data\Migrations "Host=localhost;Port=5432;Database=<db_thu>;Username=postgres;Password=..."
```

Kết quả mong đợi: dòng cuối `TẤT CẢ ĐẠT`.
