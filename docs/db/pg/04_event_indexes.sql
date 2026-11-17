-- 04_event_indexes.sql: (ten bang/cot dat trong ngoac kep de giu dung chu hoa/thuong) index khoi diem cho 6 bang event cha (tu dong ap dung cho moi partition)
-- Chot lai bang EXPLAIN (ANALYZE, BUFFERS) tren du lieu that; khong tao thua vi app ghi event lien tuc.
-- Khoa chinh (ID, EventDateTime) da co trong 02_event_tables.sql.

-- ---- tblEvent (khuon mat) ----
CREATE INDEX IF NOT EXISTS ix_tblEvent_time        ON "tblEvent" ("EventDateTime");
CREATE INDEX IF NOT EXISTS ix_tblEvent_cam_time    ON "tblEvent" ("indexCamera", "EventDateTime" DESC);
CREATE INDEX IF NOT EXISTS ix_tblEvent_listrec     ON "tblEvent" ("ListRec", "ID");
CREATE INDEX IF NOT EXISTS ix_tblEvent_nv_time     ON "tblEvent" ("IDNhanVien", "EventDateTime");
CREATE INDEX IF NOT EXISTS ix_tblEvent_chuakd      ON "tblEvent" ("TrangThaiKiemDuyet", "EventDateTime") WHERE "TrangThaiKiemDuyet" = 0;
CREATE INDEX IF NOT EXISTS ix_tblEvent_cam_json    ON "tblEvent" ("indexCamera", "ID" DESC) WHERE "ChiTietJson" IS NOT NULL;

-- ---- 5 loai event con lai ----
CREATE INDEX IF NOT EXISTS ix_tblEventDamDong_time     ON "tblEventDamDong" ("EventDateTime");
CREATE INDEX IF NOT EXISTS ix_tblEventDamDong_cam_time ON "tblEventDamDong" ("indexCamera", "EventDateTime" DESC);
CREATE INDEX IF NOT EXISTS ix_tblEventDamDong_chuakd   ON "tblEventDamDong" ("TrangThaiKiemDuyet", "EventDateTime") WHERE "TrangThaiKiemDuyet" = 0;
CREATE INDEX IF NOT EXISTS ix_tblEventDamDong_diem     ON "tblEventDamDong" ("MaSoDiemGS", "EventDateTime");

CREATE INDEX IF NOT EXISTS ix_tblEventVungCam_time     ON "tblEventVungCam" ("EventDateTime");
CREATE INDEX IF NOT EXISTS ix_tblEventVungCam_cam_time ON "tblEventVungCam" ("indexCamera", "EventDateTime" DESC);
CREATE INDEX IF NOT EXISTS ix_tblEventVungCam_chuakd   ON "tblEventVungCam" ("TrangThaiKiemDuyet", "EventDateTime") WHERE "TrangThaiKiemDuyet" = 0;
CREATE INDEX IF NOT EXISTS ix_tblEventVungCam_diem     ON "tblEventVungCam" ("MaSoDiemGS", "EventDateTime");

CREATE INDEX IF NOT EXISTS ix_tblEventDanhNhau_time     ON "tblEventDanhNhau" ("EventDateTime");
CREATE INDEX IF NOT EXISTS ix_tblEventDanhNhau_cam_time ON "tblEventDanhNhau" ("indexCamera", "EventDateTime" DESC);
CREATE INDEX IF NOT EXISTS ix_tblEventDanhNhau_chuakd   ON "tblEventDanhNhau" ("TrangThaiKiemDuyet", "EventDateTime") WHERE "TrangThaiKiemDuyet" = 0;
CREATE INDEX IF NOT EXISTS ix_tblEventDanhNhau_diem     ON "tblEventDanhNhau" ("MaSoDiemGS", "EventDateTime");

CREATE INDEX IF NOT EXISTS ix_tblEventKhoiChay_time     ON "tblEventKhoiChay" ("EventDateTime");
CREATE INDEX IF NOT EXISTS ix_tblEventKhoiChay_cam_time ON "tblEventKhoiChay" ("indexCamera", "EventDateTime" DESC);
CREATE INDEX IF NOT EXISTS ix_tblEventKhoiChay_chuakd   ON "tblEventKhoiChay" ("TrangThaiKiemDuyet", "EventDateTime") WHERE "TrangThaiKiemDuyet" = 0;
CREATE INDEX IF NOT EXISTS ix_tblEventKhoiChay_diem     ON "tblEventKhoiChay" ("MaSoDiemGS", "EventDateTime");

CREATE INDEX IF NOT EXISTS ix_tblEventNga_time     ON "tblEventNga" ("EventDateTime");
CREATE INDEX IF NOT EXISTS ix_tblEventNga_cam_time ON "tblEventNga" ("indexCamera", "EventDateTime" DESC);
CREATE INDEX IF NOT EXISTS ix_tblEventNga_chuakd   ON "tblEventNga" ("TrangThaiKiemDuyet", "EventDateTime") WHERE "TrangThaiKiemDuyet" = 0;
CREATE INDEX IF NOT EXISTS ix_tblEventNga_diem     ON "tblEventNga" ("MaSoDiemGS", "EventDateTime");
