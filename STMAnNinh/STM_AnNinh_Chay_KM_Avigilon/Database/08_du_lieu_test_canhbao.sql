-- DU LIEU TEST cho STM_CanhBao Server/Client (khong co phan cung that). KHONG nam trong tao_db.ps1.
-- Chay SAU khi CanhBao da migrate (STM_CanhBao.exe --migrate) vi dung bang tbl_io_modules, tbl_cabinet_*.
-- Moi dong test co tien to [TEST] trong ten/vi tri: chay lai se xoa dong [TEST] cu roi tao lai, khong dung du lieu that.
--
-- Cach gia lap (dung cong cu Tools\CanhBaoSim: Modbus slave 502 + MQTT broker 1883):
--   * 127.0.0.x  ping duoc  -> thiet bi "song"
--   * 10.255.255.x khong ping duoc -> thiet bi "mat ket noi" -> sinh canh bao IP
--   * bo IO gia 127.0.0.1 / 127.0.0.2 : bat/tat kenh trong CanhBaoSim de sinh/het canh bao bao dong

BEGIN;

-- 0. Xoa du lieu test cu ------------------------------------------------------------------------
DELETE FROM tbl_cabinet_alerts   WHERE location LIKE '[TEST]%';
DELETE FROM tbl_computer_alerts  WHERE computer_name LIKE '[TEST]%';
DELETE FROM tbl_technical_cabinets WHERE location LIKE '[TEST]%';     -- cascade: diem bao dong, camera cua tu
DELETE FROM tbl_monitored_computers WHERE computer_name LIKE '[TEST]%';
DELETE FROM tbl_io_modules       WHERE name LIKE '[TEST]%';

-- 1. Bo IO gia (Modbus TCP, 6 kenh) -------------------------------------------------------------------
INSERT INTO tbl_io_modules (name, ip, port, module_type, channel_count) VALUES
 ('[TEST] IO gia 01', '127.0.0.1', 502, 'Advantech ADAM-6050 (gia lap)', 6),
 ('[TEST] IO gia 02', '127.0.0.2', 502, 'Advantech ADAM-6050 (gia lap)', 6);

-- 2. May tinh giam sat ------------------------------------------------------------------------------------
INSERT INTO tbl_monitored_computers (computer_code, computer_name, computer_ip, updated_at) VALUES
 (1,    '[TEST] Máy VMS camera (dùng với STM_Monitor thật, mã số 1)', '127.0.0.1', now()),
 (9001, '[TEST] May GS 01 - binh thuong',        '127.0.0.1',     now()),
 (9002, '[TEST] May GS 02 - mat ket noi (IP chet)', '10.255.255.1', now());

-- 3. Tu ky thuat ------------------------------------------------------------------------------------------
INSERT INTO tbl_technical_cabinets (cabinet_code, location) VALUES
 (9001, '[TEST] Tu 01 - binh thuong'),
 (9002, '[TEST] Tu 02 - camera hong'),
 (9003, '[TEST] Tu 03 - bao dong IO');

-- camera cua tu (127.0.0.1 = song, 10.255.255.x = chet)
INSERT INTO tbl_cabinet_cameras (cabinet_id, name, ip, sort_order)
SELECT c.id, v.name, v.ip, v.ord
FROM tbl_technical_cabinets c
JOIN (VALUES
  (9001, 'Cam 1', '127.0.0.1',     1),
  (9001, 'Cam 2', '127.0.0.1',     2),
  (9002, 'Cam 1 (song)', '127.0.0.1',     1),
  (9002, 'Cam 2 (chet)', '10.255.255.2', 2),
  (9003, 'Cam 1', '127.0.0.1',     1)
) AS v(code, name, ip, ord) ON v.code = c.cabinet_code
WHERE c.location LIKE '[TEST]%';

-- diem bao dong cua tu (kenh input cua bo IO gia)
INSERT INTO tbl_cabinet_alarm_points (cabinet_id, io_module_id, input_channel, name, sort_order)
SELECT c.id, m.id, v.ch, v.name, v.ord
FROM tbl_technical_cabinets c
JOIN (VALUES
  (9001, '[TEST] IO gia 01', 0, 'Cua tu', 1),
  (9001, '[TEST] IO gia 01', 1, 'Nhiet do', 2),
  (9003, '[TEST] IO gia 02', 0, 'Cua tu', 1),
  (9003, '[TEST] IO gia 02', 1, 'Khoi', 2),
  (9003, '[TEST] IO gia 02', 2, 'Ngap nuoc', 3)
) AS v(code, io_name, ch, name, ord) ON v.code = c.cabinet_code
JOIN tbl_io_modules m ON m.name = v.io_name
WHERE c.location LIKE '[TEST]%';

-- 4. Mot it canh bao mau de thu man hinh Bao cao canh bao ---------------------------------------------------
INSERT INTO tbl_cabinet_alerts (alert_time, technical_cabinet_id, cabinet_code, location, direction_description,
                                is_alarm_unit_alert, alarm_unit_alert_reason, is_ip_alert, ip_alert_reason)
SELECT now() - v.ago, c.id, c.cabinet_code, c.location, '', v.alarm, v.alarm_reason, v.ip, v.ip_reason
FROM tbl_technical_cabinets c
JOIN (VALUES
  (9003, interval '5 minutes',  true,  'Cua tu mo; Khoi', false, ''),
  (9003, interval '2 hours',    true,  'Ngap nuoc',       false, ''),
  (9002, interval '30 minutes', false, '',                true,  'Cam 2 (chet) 10.255.255.2 khong ket noi')
) AS v(code, ago, alarm, alarm_reason, ip, ip_reason) ON v.code = c.cabinet_code
WHERE c.location LIKE '[TEST]%';

INSERT INTO tbl_computer_alerts (alert_time, computer_ip, computer_code, computer_name, direction_description,
                                 is_hardware_alert, hardware_alert_reason, is_software_alert, software_alert_reason,
                                 is_ip_alert, ip_alert_reason)
VALUES
 (now() - interval '10 minutes', '10.255.255.1', 9002, '[TEST] May GS 02 - mat ket noi (IP chet)', '', false, '', false, '', true,  'Khong ping duoc 10.255.255.1'),
 (now() - interval '1 day',      '127.0.0.1',    9001, '[TEST] May GS 01 - binh thuong',        '', true,  'CPU > 90%', false, '', false, '');

COMMIT;

SELECT 'bo IO' AS loai, count(*) FROM tbl_io_modules WHERE name LIKE '[TEST]%'
UNION ALL SELECT 'may tinh', count(*) FROM tbl_monitored_computers WHERE computer_name LIKE '[TEST]%'
UNION ALL SELECT 'tu', count(*) FROM tbl_technical_cabinets WHERE location LIKE '[TEST]%'
UNION ALL SELECT 'camera', count(*) FROM tbl_cabinet_cameras cc JOIN tbl_technical_cabinets c ON c.id = cc.cabinet_id WHERE c.location LIKE '[TEST]%'
UNION ALL SELECT 'diem bao dong', count(*) FROM tbl_cabinet_alarm_points a JOIN tbl_technical_cabinets c ON c.id = a.cabinet_id WHERE c.location LIKE '[TEST]%'
UNION ALL SELECT 'canh bao tu', count(*) FROM tbl_cabinet_alerts WHERE location LIKE '[TEST]%'
UNION ALL SELECT 'canh bao may', count(*) FROM tbl_computer_alerts WHERE computer_name LIKE '[TEST]%';
