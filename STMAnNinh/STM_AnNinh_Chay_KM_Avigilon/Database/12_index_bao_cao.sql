-- Index cho bao cao cua STM_KhaiThac_AnNinh_BTLTD (phan trang phia server: loc + sap theo event_time, lay tung trang).
-- Chay bang psql (can lenh \gexec). Chay lai nhieu lan van an toan (IF NOT EXISTS).
--
-- Tao index KHONG khoa ghi tren DB dang chay: index cha tao "ON ONLY" (chua co hieu luc), roi tung partition
-- tao index CONCURRENTLY (khong chan phan mem dang ghi su kien) va gan vao index cha. Khi da gan du moi partition,
-- index cha tu thanh hop le; partition thang moi tao sau nay tu co index.
-- Vi dung CONCURRENTLY nen KHONG chay trong giao dich (khong dung psql --single-transaction / -1).
--
-- Kiem tra sau khi chay (thay khoang thoi gian cho dung du lieu):
--   EXPLAIN (ANALYZE, BUFFERS) SELECT id FROM tbl_face_events
--     WHERE event_time >= now() - interval '30 days' AND event_time <= now() AND is_temp_deleted = false
--     ORDER BY event_time DESC, id DESC LIMIT 20 OFFSET 200;
--   -> mong doi: Index Scan (Backward) / Merge Append tren ix_tbl_face_events_time..., khong co Sort tren ca khoang.
--   SELECT indexrelid::regclass, indisvalid FROM pg_index WHERE indrelid = 'tbl_face_events'::regclass;  -- indisvalid = true

-- ---- tbl_face_events (event_time, id): trang bao cao khuon mat, sap theo thoi gian ----
CREATE INDEX IF NOT EXISTS ix_tbl_face_events_time ON ONLY tbl_face_events (event_time DESC, id DESC);
SELECT format('CREATE INDEX CONCURRENTLY IF NOT EXISTS %I ON %s (event_time DESC, id DESC)', c.relname || '_time_idx', c.oid::regclass)
  FROM pg_inherits i JOIN pg_class c ON c.oid = i.inhrelid WHERE i.inhparent = 'tbl_face_events'::regclass \gexec
SELECT format('ALTER INDEX ix_tbl_face_events_time ATTACH PARTITION %I', c.relname || '_time_idx')
  FROM pg_inherits i JOIN pg_class c ON c.oid = i.inhrelid
 WHERE i.inhparent = 'tbl_face_events'::regclass
   AND NOT EXISTS (SELECT 1 FROM pg_inherits x WHERE x.inhrelid = to_regclass(c.relname || '_time_idx')) \gexec

-- ---- tbl_face_events (employee_id, event_time): loc theo doi tuong ----
CREATE INDEX IF NOT EXISTS ix_tbl_face_events_employee_time ON ONLY tbl_face_events (employee_id, event_time DESC);
SELECT format('CREATE INDEX CONCURRENTLY IF NOT EXISTS %I ON %s (employee_id, event_time DESC)', c.relname || '_emp_idx', c.oid::regclass)
  FROM pg_inherits i JOIN pg_class c ON c.oid = i.inhrelid WHERE i.inhparent = 'tbl_face_events'::regclass \gexec
SELECT format('ALTER INDEX ix_tbl_face_events_employee_time ATTACH PARTITION %I', c.relname || '_emp_idx')
  FROM pg_inherits i JOIN pg_class c ON c.oid = i.inhrelid
 WHERE i.inhparent = 'tbl_face_events'::regclass
   AND NOT EXISTS (SELECT 1 FROM pg_inherits x WHERE x.inhrelid = to_regclass(c.relname || '_emp_idx')) \gexec

-- ---- tbl_face_events (image_file): tim su kien theo ten file anh (xem chi tiet, chi tiet JSON) ----
CREATE INDEX IF NOT EXISTS ix_tbl_face_events_image ON ONLY tbl_face_events (image_file);
SELECT format('CREATE INDEX CONCURRENTLY IF NOT EXISTS %I ON %s (image_file)', c.relname || '_img_idx', c.oid::regclass)
  FROM pg_inherits i JOIN pg_class c ON c.oid = i.inhrelid WHERE i.inhparent = 'tbl_face_events'::regclass \gexec
SELECT format('ALTER INDEX ix_tbl_face_events_image ATTACH PARTITION %I', c.relname || '_img_idx')
  FROM pg_inherits i JOIN pg_class c ON c.oid = i.inhrelid
 WHERE i.inhparent = 'tbl_face_events'::regclass
   AND NOT EXISTS (SELECT 1 FROM pg_inherits x WHERE x.inhrelid = to_regclass(c.relname || '_img_idx')) \gexec

-- ---- tbl_face_events (original_image_file): cac khuon mat cat tu cung mot anh toan canh ----
CREATE INDEX IF NOT EXISTS ix_tbl_face_events_original_image ON ONLY tbl_face_events (original_image_file);
SELECT format('CREATE INDEX CONCURRENTLY IF NOT EXISTS %I ON %s (original_image_file)', c.relname || '_orgimg_idx', c.oid::regclass)
  FROM pg_inherits i JOIN pg_class c ON c.oid = i.inhrelid WHERE i.inhparent = 'tbl_face_events'::regclass \gexec
SELECT format('ALTER INDEX ix_tbl_face_events_original_image ATTACH PARTITION %I', c.relname || '_orgimg_idx')
  FROM pg_inherits i JOIN pg_class c ON c.oid = i.inhrelid
 WHERE i.inhparent = 'tbl_face_events'::regclass
   AND NOT EXISTS (SELECT 1 FROM pg_inherits x WHERE x.inhrelid = to_regclass(c.relname || '_orgimg_idx')) \gexec

-- tbl_events (canh bao AI): da co ix_tbl_events_type_time (event_type, event_time DESC) trong 02_tables.sql, du cho bao cao an ninh.
