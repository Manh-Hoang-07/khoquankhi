-- V003: giá trị kiểm tra key mã hóa. Phần mềm mã hóa mật khẩu camera, SMTP, token Zalo, API key trước khi ghi CSDL
-- (AES-256-GCM, key nằm trên từng máy). key_check = một chuỗi cố định mã hóa bằng key của hệ thống: máy nào giải được mới được ghi.
CREATE TABLE IF NOT EXISTS tbl_encryption_info (
    id         integer   PRIMARY KEY DEFAULT 0 CHECK (id = 0),
    key_check  text      NOT NULL,
    created_at timestamp NOT NULL DEFAULT now()
);
