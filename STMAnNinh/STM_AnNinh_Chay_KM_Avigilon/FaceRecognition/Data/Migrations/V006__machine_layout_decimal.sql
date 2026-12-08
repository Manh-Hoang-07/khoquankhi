-- V006: ty le cac vung giao dien la so thuc (gia tri cu kieu 26.43), mac dinh giong phan mem.
-- display_slot danh so theo COT (cot 0: o 0..grid_rows-1, cot 1: o grid_rows..), giu dung thu tu luoi 5 hang x 2 cot cu.

ALTER TABLE tbl_machine_layouts
    ALTER COLUMN panel_camera_pct TYPE numeric(5,2),
    ALTER COLUMN panel_object_pct TYPE numeric(5,2),
    ALTER COLUMN panel_face_pct   TYPE numeric(5,2),
    ALTER COLUMN panel_plate_pct  TYPE numeric(5,2);

ALTER TABLE tbl_machine_layouts
    ALTER COLUMN panel_camera_pct SET DEFAULT 26.43,
    ALTER COLUMN panel_object_pct SET DEFAULT 20.11,
    ALTER COLUMN panel_face_pct   SET DEFAULT 30,
    ALTER COLUMN panel_plate_pct  SET DEFAULT 30;

ALTER TABLE tbl_cameras DROP CONSTRAINT IF EXISTS ck_tbl_cameras_display_slot;
ALTER TABLE tbl_cameras ADD CONSTRAINT ck_tbl_cameras_display_slot CHECK (display_slot IS NULL OR display_slot BETWEEN 0 AND 63);
