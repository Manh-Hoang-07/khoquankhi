-- V005: bo cuc hien thi va cau hinh rieng cua tung may xu ly (truoc day o configFile\setting.config).

-- O hien thi cua camera trong luoi video (0-based, theo hang). NULL = tu xep vao o trong.
ALTER TABLE tbl_cameras ADD COLUMN IF NOT EXISTS display_slot integer;

-- Bo cuc man hinh chinh cua may: luoi camera hang x cot va ty le cac vung (%), giong node LayoutHienThi cu.
CREATE TABLE IF NOT EXISTS tbl_machine_layouts (
    machine_id        integer   PRIMARY KEY REFERENCES tbl_processing_machines (id) ON UPDATE CASCADE ON DELETE CASCADE,
    grid_rows         integer   NOT NULL DEFAULT 5 CHECK (grid_rows BETWEEN 1 AND 8),
    grid_cols         integer   NOT NULL DEFAULT 2 CHECK (grid_cols BETWEEN 1 AND 8),
    panel_camera_pct  integer   NOT NULL DEFAULT 50,   -- rongPanelCamera
    panel_object_pct  integer   NOT NULL DEFAULT 50,   -- caoPanelDoiTuong
    panel_face_pct    integer   NOT NULL DEFAULT 50,   -- rongPanelKhuonMat
    panel_plate_pct   integer   NOT NULL DEFAULT 50,   -- rongPanelBienSo
    updated_at        timestamp NOT NULL DEFAULT now()
);

-- Cau hinh dang khoa/gia tri cua tung may (IP/port AI, ipMayTinh, timerNDKM, popup, am thanh, xoa du lieu...).
-- Gia tri luu dang chuoi; ung dung tu chuyen kieu. Khoa giong ten thuoc tinh XML cu trong node ViewSetting.
CREATE TABLE IF NOT EXISTS tbl_machine_settings (
    machine_id  integer      NOT NULL REFERENCES tbl_processing_machines (id) ON UPDATE CASCADE ON DELETE CASCADE,
    key         varchar(100) NOT NULL,
    value       text,
    updated_at  timestamp    NOT NULL DEFAULT now(),
    PRIMARY KEY (machine_id, key)
);
