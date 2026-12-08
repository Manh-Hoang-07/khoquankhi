-- V004: danh muc may xu ly. Moi may CMS-AIS la 1 dong; camera gan co dinh cho may qua tbl_cameras.machine_id.
-- id = so may (idMayTinh cu trong configFile\machine.config). Khong tu chuyen camera khi may chet (gan tay).
CREATE TABLE IF NOT EXISTS tbl_processing_machines (
    id              integer      PRIMARY KEY,
    name            varchar(200) NOT NULL,
    host_name       varchar(100),          -- Environment.MachineName cua may dang dung so may nay
    ip              varchar(50),
    app_version     varchar(50),
    max_cameras     integer,               -- NULL = khong gioi han rieng (theo ban quyen)
    note            varchar(500),
    is_active       boolean      NOT NULL DEFAULT true,
    started_at      timestamp,
    last_heartbeat  timestamp,
    created_at      timestamp    NOT NULL DEFAULT now(),
    updated_at      timestamp    NOT NULL DEFAULT now()
);

-- May da co camera tu truoc: tao dong danh muc tuong ung
INSERT INTO tbl_processing_machines (id, name)
SELECT DISTINCT machine_id, 'Máy xử lý ' || machine_id FROM tbl_cameras
ON CONFLICT (id) DO NOTHING;

INSERT INTO tbl_processing_machines (id, name)
SELECT DISTINCT machine_id, 'Máy xử lý ' || machine_id FROM tbl_io_devices
ON CONFLICT (id) DO NOTHING;

DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_tbl_cameras_machine' AND conrelid = 'tbl_cameras'::regclass) THEN
    ALTER TABLE tbl_cameras ADD CONSTRAINT fk_tbl_cameras_machine
      FOREIGN KEY (machine_id) REFERENCES tbl_processing_machines (id) ON UPDATE CASCADE ON DELETE RESTRICT;
  END IF;
  IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_tbl_io_devices_machine' AND conrelid = 'tbl_io_devices'::regclass) THEN
    ALTER TABLE tbl_io_devices ADD CONSTRAINT fk_tbl_io_devices_machine
      FOREIGN KEY (machine_id) REFERENCES tbl_processing_machines (id) ON UPDATE CASCADE ON DELETE CASCADE;
  END IF;
END $$;
