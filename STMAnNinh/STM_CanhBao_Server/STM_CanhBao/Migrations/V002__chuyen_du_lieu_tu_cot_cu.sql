-- Chuyển dữ liệu từ các cột cố định của tbl_technical_cabinets sang bảng mới.
-- Bỏ qua (không chuyển): điểm báo động có tên nhưng tủ không có IP bộ IO hợp lệ, camera có IP rỗng hoặc 127.0.0.1, điểm báo động trùng kênh trong cùng tủ.

-- 1) Mỗi IP bộ IO (Adam) khác rỗng và khác 127.0.0.1 thành 1 dòng tbl_io_modules (mặc định Adam-6060, 6 kênh như code cũ)
INSERT INTO tbl_io_modules (name, ip, port, module_type, channel_count)
SELECT DISTINCT 'Adam ' || trim(io_adam_ip), trim(io_adam_ip), 502, 'Adam-6060', 6
FROM tbl_technical_cabinets
WHERE coalesce(trim(io_adam_ip), '') <> '' AND trim(io_adam_ip) <> '127.0.0.1'
ON CONFLICT (ip, port) DO NOTHING;

-- 2.1) Điểm báo động 1
INSERT INTO tbl_cabinet_alarm_points (cabinet_id, io_module_id, input_channel, name, sort_order)
SELECT c.id, m.id, coalesce(c.alarm_unit1_input_io, 0), trim(c.alarm_unit1_name), 1
FROM tbl_technical_cabinets c
JOIN tbl_io_modules m ON m.ip = trim(c.io_adam_ip) AND m.port = 502
WHERE coalesce(trim(c.alarm_unit1_name), '') <> ''
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_alarm_points p
                  WHERE p.cabinet_id = c.id AND p.io_module_id = m.id AND p.input_channel = coalesce(c.alarm_unit1_input_io, 0));

-- 2.2) Điểm báo động 2
INSERT INTO tbl_cabinet_alarm_points (cabinet_id, io_module_id, input_channel, name, sort_order)
SELECT c.id, m.id, coalesce(c.alarm_unit2_input_io, 0), trim(c.alarm_unit2_name), 2
FROM tbl_technical_cabinets c
JOIN tbl_io_modules m ON m.ip = trim(c.io_adam_ip) AND m.port = 502
WHERE coalesce(trim(c.alarm_unit2_name), '') <> ''
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_alarm_points p
                  WHERE p.cabinet_id = c.id AND p.io_module_id = m.id AND p.input_channel = coalesce(c.alarm_unit2_input_io, 0));

-- 2.3) Điểm báo động 3
INSERT INTO tbl_cabinet_alarm_points (cabinet_id, io_module_id, input_channel, name, sort_order)
SELECT c.id, m.id, coalesce(c.alarm_unit3_input_io, 0), trim(c.alarm_unit3_name), 3
FROM tbl_technical_cabinets c
JOIN tbl_io_modules m ON m.ip = trim(c.io_adam_ip) AND m.port = 502
WHERE coalesce(trim(c.alarm_unit3_name), '') <> ''
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_alarm_points p
                  WHERE p.cabinet_id = c.id AND p.io_module_id = m.id AND p.input_channel = coalesce(c.alarm_unit3_input_io, 0));

-- 2.4) Điểm báo động 4
INSERT INTO tbl_cabinet_alarm_points (cabinet_id, io_module_id, input_channel, name, sort_order)
SELECT c.id, m.id, coalesce(c.alarm_unit4_input_io, 0), trim(c.alarm_unit4_name), 4
FROM tbl_technical_cabinets c
JOIN tbl_io_modules m ON m.ip = trim(c.io_adam_ip) AND m.port = 502
WHERE coalesce(trim(c.alarm_unit4_name), '') <> ''
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_alarm_points p
                  WHERE p.cabinet_id = c.id AND p.io_module_id = m.id AND p.input_channel = coalesce(c.alarm_unit4_input_io, 0));

-- 2.5) Điểm báo động 5
INSERT INTO tbl_cabinet_alarm_points (cabinet_id, io_module_id, input_channel, name, sort_order)
SELECT c.id, m.id, coalesce(c.alarm_unit5_input_io, 0), trim(c.alarm_unit5_name), 5
FROM tbl_technical_cabinets c
JOIN tbl_io_modules m ON m.ip = trim(c.io_adam_ip) AND m.port = 502
WHERE coalesce(trim(c.alarm_unit5_name), '') <> ''
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_alarm_points p
                  WHERE p.cabinet_id = c.id AND p.io_module_id = m.id AND p.input_channel = coalesce(c.alarm_unit5_input_io, 0));

-- 2.6) Điểm báo động 6
INSERT INTO tbl_cabinet_alarm_points (cabinet_id, io_module_id, input_channel, name, sort_order)
SELECT c.id, m.id, coalesce(c.alarm_unit6_input_io, 0), trim(c.alarm_unit6_name), 6
FROM tbl_technical_cabinets c
JOIN tbl_io_modules m ON m.ip = trim(c.io_adam_ip) AND m.port = 502
WHERE coalesce(trim(c.alarm_unit6_name), '') <> ''
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_alarm_points p
                  WHERE p.cabinet_id = c.id AND p.io_module_id = m.id AND p.input_channel = coalesce(c.alarm_unit6_input_io, 0));

-- 3.1) Camera 1
INSERT INTO tbl_cabinet_cameras (cabinet_id, name, ip, sort_order)
SELECT c.id, coalesce(trim(c.camera1_name), ''), trim(c.camera1_ip), 1
FROM tbl_technical_cabinets c
WHERE coalesce(trim(c.camera1_ip), '') <> '' AND trim(c.camera1_ip) <> '127.0.0.1'
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_cameras x WHERE x.cabinet_id = c.id AND x.sort_order = 1);

-- 3.2) Camera 2
INSERT INTO tbl_cabinet_cameras (cabinet_id, name, ip, sort_order)
SELECT c.id, coalesce(trim(c.camera2_name), ''), trim(c.camera2_ip), 2
FROM tbl_technical_cabinets c
WHERE coalesce(trim(c.camera2_ip), '') <> '' AND trim(c.camera2_ip) <> '127.0.0.1'
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_cameras x WHERE x.cabinet_id = c.id AND x.sort_order = 2);

-- 3.3) Camera 3
INSERT INTO tbl_cabinet_cameras (cabinet_id, name, ip, sort_order)
SELECT c.id, coalesce(trim(c.camera3_name), ''), trim(c.camera3_ip), 3
FROM tbl_technical_cabinets c
WHERE coalesce(trim(c.camera3_ip), '') <> '' AND trim(c.camera3_ip) <> '127.0.0.1'
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_cameras x WHERE x.cabinet_id = c.id AND x.sort_order = 3);

-- 3.4) Camera 4
INSERT INTO tbl_cabinet_cameras (cabinet_id, name, ip, sort_order)
SELECT c.id, coalesce(trim(c.camera4_name), ''), trim(c.camera4_ip), 4
FROM tbl_technical_cabinets c
WHERE coalesce(trim(c.camera4_ip), '') <> '' AND trim(c.camera4_ip) <> '127.0.0.1'
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_cameras x WHERE x.cabinet_id = c.id AND x.sort_order = 4);

-- 3.5) Camera 5
INSERT INTO tbl_cabinet_cameras (cabinet_id, name, ip, sort_order)
SELECT c.id, coalesce(trim(c.camera5_name), ''), trim(c.camera5_ip), 5
FROM tbl_technical_cabinets c
WHERE coalesce(trim(c.camera5_ip), '') <> '' AND trim(c.camera5_ip) <> '127.0.0.1'
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_cameras x WHERE x.cabinet_id = c.id AND x.sort_order = 5);

-- 3.6) Camera 6
INSERT INTO tbl_cabinet_cameras (cabinet_id, name, ip, sort_order)
SELECT c.id, coalesce(trim(c.camera6_name), ''), trim(c.camera6_ip), 6
FROM tbl_technical_cabinets c
WHERE coalesce(trim(c.camera6_ip), '') <> '' AND trim(c.camera6_ip) <> '127.0.0.1'
  AND NOT EXISTS (SELECT 1 FROM tbl_cabinet_cameras x WHERE x.cabinet_id = c.id AND x.sort_order = 6);

