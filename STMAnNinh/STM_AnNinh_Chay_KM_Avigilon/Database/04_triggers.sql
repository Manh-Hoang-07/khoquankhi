-- Giữ số dòng cuối của các bảng log (thay 3 trigger SQL Server).

CREATE OR REPLACE FUNCTION fn_keep_last_recordings() RETURNS trigger AS $$
BEGIN
  DELETE FROM tbl_recordings WHERE id < NEW.id - 1000;   -- EventInsertRecGhiHinh: giữ 1000 dòng cuối
  RETURN NULL;
END $$ LANGUAGE plpgsql;

CREATE TRIGGER trg_recordings_keep_last AFTER INSERT ON tbl_recordings
  FOR EACH ROW EXECUTE FUNCTION fn_keep_last_recordings();

CREATE OR REPLACE FUNCTION fn_keep_last_cabinet_alerts() RETURNS trigger AS $$
BEGIN
  DELETE FROM tbl_cabinet_alerts WHERE id = NEW.id - 50000;   -- EventInsertCBTu
  RETURN NULL;
END $$ LANGUAGE plpgsql;

CREATE TRIGGER trg_cabinet_alerts_keep_last AFTER INSERT ON tbl_cabinet_alerts
  FOR EACH ROW EXECUTE FUNCTION fn_keep_last_cabinet_alerts();

CREATE OR REPLACE FUNCTION fn_keep_last_computer_alerts() RETURNS trigger AS $$
BEGIN
  DELETE FROM tbl_computer_alerts WHERE id = NEW.id - 50000;   -- EventInsertCBMayTinh
  RETURN NULL;
END $$ LANGUAGE plpgsql;

CREATE TRIGGER trg_computer_alerts_keep_last AFTER INSERT ON tbl_computer_alerts
  FOR EACH ROW EXECUTE FUNCTION fn_keep_last_computer_alerts();
