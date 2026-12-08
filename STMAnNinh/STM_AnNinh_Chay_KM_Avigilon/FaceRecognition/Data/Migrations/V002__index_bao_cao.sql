-- V002: index cho bao cao (cung ten voi Database\12_index_bao_cao.sql).
-- Tao tren bang cha nen tu lan xuong moi partition (ke ca partition tao sau nay).
-- DB lon dang chay: nen chay Database\12_index_bao_cao.sql bang psql TRUOC (tao CONCURRENTLY, khong khoa ghi);
-- khi do cac index da ton tai va buoc nay tu bo qua.
CREATE INDEX IF NOT EXISTS ix_tbl_face_events_time           ON tbl_face_events (event_time DESC, id DESC);
CREATE INDEX IF NOT EXISTS ix_tbl_face_events_employee_time  ON tbl_face_events (employee_id, event_time DESC);
CREATE INDEX IF NOT EXISTS ix_tbl_face_events_image          ON tbl_face_events (image_file);
CREATE INDEX IF NOT EXISTS ix_tbl_face_events_original_image ON tbl_face_events (original_image_file);

-- tbl_events: bao cao khong loc loai su kien va doc theo con tro id (NotifyService) can (event_time, id)
CREATE INDEX IF NOT EXISTS ix_tbl_events_time ON tbl_events (event_time DESC, id DESC);
