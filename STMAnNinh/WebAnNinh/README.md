# WebAnNinh

Web xem báo cáo an ninh (Node.js, Express, EJS), dùng chung CSDL PostgreSQL với các phần mềm Windows. Web chỉ đọc dữ liệu, trừ việc đổi mật khẩu của tài khoản đang đăng nhập.

## Chạy

1. Tạo tài khoản CSDL chỉ đọc bằng [db/tao_role_web.sql](db/tao_role_web.sql) (đổi mật khẩu trong file trước khi chạy).
2. Sao chép `.env.example` thành `.env`, điền kết nối, `SESSION_SECRET`, `JWT_SECRET`, `FACE_API_KEY`. Ý nghĩa từng biến ghi trong file đó và trong [config.js](config.js).
3. Cài gói và chạy:

```powershell
npm install
```

```powershell
node app.js
```

Mặc định chạy HTTPS cổng 5100 (`PORTWEB`). Thiếu biến bắt buộc thì web dừng ngay và báo tên biến.

## Triển khai lên máy chủ (bản .exe)

Máy chủ không cần cài Node và không cần source.

1. Trên máy dev, build:

```powershell
powershell -ExecutionPolicy Bypass -File .\build-exe.ps1
```

2. Chép cả thư mục `dist\CMS-AIS_Web` lên máy chủ.
3. Chép `master.key` của các phần mềm vào `key\` (không có thì web tự sinh key mới).
4. Đổi `.env.example` thành `.env`, điền giá trị, gõ mật khẩu bình thường.
5. Chạy `CMS-AIS_Web.exe` (hoặc `startup\start-web-hidden.vbs` để chạy ẩn). Lần chạy đầu, mật khẩu và khóa trong `.env` cùng file `ssl\private.key` tự được mã hóa (giá trị có tiền tố `enc:`).

Web không chạy thì mở `error.log` cạnh file `.exe` để xem lỗi.

Đổi mật khẩu: gõ giá trị mới đè lên giá trị `enc:...` rồi khởi động lại web. Mất `master.key` thì phải nhập lại mọi giá trị đã mã hóa và chép lại `private.key` gốc, nên cất riêng một bản của key.

## Tài liệu API

Mở `/api-docs` (Swagger UI, công khai, không cần đăng nhập) để xem danh sách đường dẫn. Muốn gọi thử route cần đăng nhập thì gọi `POST /login` trước. Nội dung mô tả nằm ở [docs/openapi.js](docs/openapi.js): thêm hoặc sửa route thì cập nhật file này. Phần mềm Khai thác mở trang này ở menu Hệ thống > Tài liệu API.

## Cấu trúc

| Thư mục | Chứa |
|---|---|
| `routes/`, `views/`, `public/` | Đường dẫn, giao diện, file tĩnh |
| `db/` | Mọi câu SQL |
| `models/`, `middleware/`, `utils/` | Đăng nhập, phân quyền, tiện ích |
| `configFile/` | `features.json` bật/tắt chức năng AI |
| `ssl/` | Chứng chỉ HTTPS |
| `startup/` | `start-web-hidden.vbs`: chạy web ẩn, không hiện cửa sổ |
