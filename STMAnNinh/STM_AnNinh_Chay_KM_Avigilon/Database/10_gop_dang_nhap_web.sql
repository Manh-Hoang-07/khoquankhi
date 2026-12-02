-- Avigilon Database: gop tai khoan web va app, don gian hoa tbl_users.
--  * bo 2 cot rieng cua web (web_login, web_password_hash): web dung chung login / password voi app;
--  * doi ten cot password_hash thanh password (gia tri van la chuoi bam PBKDF2).
-- Du lieu cu (login ma hoa 3DES, mat khau ma hoa 2 chieu) duoc app C# tu chuyen sang login chu thuong + mat khau bam khi khoi dong
-- (UpgradeLegacyCredentials). Chay buoc nay TRUOC khi mo cac app/web ban moi; app/web ban cu se loi vi doi ten cot.
ALTER TABLE tbl_users DROP COLUMN IF EXISTS web_login;
ALTER TABLE tbl_users DROP COLUMN IF EXISTS web_password_hash;
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.columns
               WHERE table_schema = current_schema() AND table_name = 'tbl_users' AND column_name = 'password_hash')
       AND NOT EXISTS (SELECT 1 FROM information_schema.columns
               WHERE table_schema = current_schema() AND table_name = 'tbl_users' AND column_name = 'password') THEN
        ALTER TABLE tbl_users RENAME COLUMN password_hash TO password;
    END IF;
END $$;
