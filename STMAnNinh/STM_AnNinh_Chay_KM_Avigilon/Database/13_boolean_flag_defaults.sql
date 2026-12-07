-- Gia tri mac dinh false cho cac co boolean cua su kien (DB da tao truoc khi 02_tables.sql co "default false").
-- Phan mem ghi su kien khong dien cac cot nay nen dong moi bi NULL. Bao cao da coi NULL la false, script nay de
-- dong moi tu co false. Chi doi metadata (khong ghi lai du lieu, khong khoa lau); ap dung xuong moi partition.
-- Chay lai nhieu lan van an toan. Khong cap nhat cac dong NULL cu (bang lon se ghi lai rat nhieu dong, khong can thiet).
ALTER TABLE tbl_face_events ALTER COLUMN is_temp_deleted SET DEFAULT false;
ALTER TABLE tbl_events ALTER COLUMN is_confirmed_delete SET DEFAULT false;
ALTER TABLE tbl_temp_events ALTER COLUMN is_confirmed_delete SET DEFAULT false;
