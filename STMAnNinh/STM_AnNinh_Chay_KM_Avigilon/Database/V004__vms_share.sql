-- Chia sẻ sự kiện sang VMS (webhook). CMS-AIS gửi sự kiện; CMS-AIS và phần mềm khai thác cùng xem / sửa cấu hình ở đây.

-- Phần chung (1 dòng, id = 0).
--   event_types: loại sự kiện được gửi (KetQuaObjectAI.LoaiBaoCao), cách nhau dấu phẩy
--   image_mode : 'multipart' = ảnh gửi dạng file, 'base64' = ảnh nằm trong JSON
CREATE TABLE IF NOT EXISTS tbl_vms_share_settings (
    id             integer      PRIMARY KEY DEFAULT 0 CHECK (id = 0),
    enabled        boolean      NOT NULL DEFAULT false,
    event_types    varchar(300) NOT NULL DEFAULT 'khuon_mat,bien_so,khoi_chay,vu_khi,dam_dong,vung_cam,nga,roi_di,khautrang_kinhram',
    image_mode     varchar(20)  NOT NULL DEFAULT 'multipart' CHECK (image_mode IN ('multipart', 'base64')),
    include_frame  boolean      NOT NULL DEFAULT true,
    include_crop   boolean      NOT NULL DEFAULT true,
    include_plate  boolean      NOT NULL DEFAULT true,
    updated_at     timestamp    NOT NULL DEFAULT now()
);
INSERT INTO tbl_vms_share_settings (id) VALUES (0) ON CONFLICT (id) DO NOTHING;

-- Theo camera: địa chỉ nhận và mã camera trên VMS. Các cột last_* / *_count do CMS-AIS ghi sau khi gửi.
CREATE TABLE IF NOT EXISTS tbl_vms_share_cameras (
    camera_id      integer      PRIMARY KEY REFERENCES tbl_cameras (id) ON UPDATE CASCADE ON DELETE CASCADE,
    enabled        boolean      NOT NULL DEFAULT false,
    rest_url       varchar(500),
    auth_token     text,                          -- header X-AI-Token, mã hóa bằng master.key
    vms_camera_id  varchar(100),                  -- NULL / rỗng: gửi id camera của hệ thống này
    last_sent_at   timestamp,
    last_status    varchar(20),                   -- 'ok' / 'error'
    last_error     varchar(500),
    sent_count     bigint       NOT NULL DEFAULT 0,
    failed_count   bigint       NOT NULL DEFAULT 0,
    updated_at     timestamp    NOT NULL DEFAULT now()
);
