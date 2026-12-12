# STM An Ninh (kho quân khí)

Hệ thống giám sát an ninh bằng camera và AI, kèm quản lý trạng thái thiết bị (tủ kỹ thuật, bộ IO, máy tính). Mọi phần mềm dùng chung một CSDL PostgreSQL.

## Tài liệu từng phần mềm

Mỗi phần mềm có một file riêng: cài đặt, cấu hình, cấu trúc, việc còn tồn. Bấm tên để mở.

| Phần mềm | Việc | File chạy | Nền |
|---|---|---|---|
| [STM_AnNinh_Chay_KM_Avigilon](STMAnNinh/STM_AnNinh_Chay_KM_Avigilon/README.md) | Xử lý camera, AI, gửi thông báo; tạo và nâng cấp CSDL | `CMS-AIS.exe` | .NET FW 4.8, x64 |
| [STM_KhaiThac_AnNinh_BTLTĐ](STMAnNinh/STM_KhaiThac_AnNinh_BTLTĐ/README.md) | Khai thác, báo cáo | `CMS-AIS_Client.exe` | .NET FW 4.8, x64 |
| [STM_CanhBao_Server](STMAnNinh/STM_CanhBao_Server/README.md) | Trạng thái thiết bị, đọc bộ IO | `CMS-AIS_TT_ThietBi.exe` | .NET FW 4.8, x86 |
| [STM_CanhBao_Client](STMAnNinh/STM_CanhBao_Client/README.md) | Xem trạng thái thiết bị | `CMS-AIS_TT_ThietBi_Client.exe` | .NET FW 4.8, x86 |
| [STM_Monitor_MayTinh](STMAnNinh/STM_Monitor_MayTinh/README.md) | Chạy trên từng máy được giám sát | `CMS-AIS_Monitor.exe` | .NET FW 4.8, x86 |
| [WebAnNinh](STMAnNinh/WebAnNinh/README.md) | Xem báo cáo trên web | `node app.js` | Node.js |

Phần dùng chung: [cơ sở dữ liệu](docs/database.md) và [hướng dẫn sử dụng cho người dùng](docs/user-guides).

## Thứ tự triển khai

1. PostgreSQL, rồi tạo CSDL bằng CMS-AIS.
2. CMS-AIS trên máy xử lý.
3. Cảnh báo Server trên máy chủ.
4. Monitor trên từng máy cần theo dõi.
5. Khai thác, Cảnh báo Client, Web.

`Installer/`, `Prerequisites/`, `Tests/` và `Tools/` của một số phần mềm không đưa vào git (xem `.gitignore`), chỉ có trên máy phát triển.

## Quy tắc khi sửa

- Thư mục, file, class, hàm mới đặt tên **tiếng Anh**; tên tiếng Việt cũ giữ nguyên.
- Giao diện làm trong file Designer; chỉ dựng bằng code khi nội dung động.
- Form không viết SQL: mọi truy cập CSDL đi qua `Data/Repository` (web: `db/`).
- Thay đổi CSDL bằng file `Vxxx__*.sql` mới, không sửa file đã phát hành.
