-- =====================================================================================================
-- V003: Trạng thái máy xử lý và camera (phân biệt "kết nối được" với "đang hoạt động").
-- Máy xử lý (CMS-AIS) ghi: nhịp tim 30 giây vào tbl_processing_machines.last_heartbeat (đã có)
-- và sức khoẻ chi tiết vào tbl_machine_health; trạng thái từng camera vào tbl_camera_status
-- theo chu kỳ cấu hình (tbl_machine_settings, khóa statusIntervalSec, mặc định 60 giây).
-- Không ghi theo khung hình: chỉ ghi theo đồng hồ. Lỗi hạ tầng không lây sang luồng nhận diện.
-- =====================================================================================================

-- Sức khoẻ của một máy xử lý: một dòng mỗi máy, ghi đè tại chỗ (không lưu lịch sử).
CREATE TABLE IF NOT EXISTS tbl_machine_health (
    machine_id     integer      PRIMARY KEY REFERENCES tbl_processing_machines (id) ON UPDATE CASCADE ON DELETE CASCADE,
    cam_total      integer      NOT NULL DEFAULT 0,               -- số camera được giao cho máy
    cam_connected  integer      NOT NULL DEFAULT 0,               -- số camera có kết nối stream lúc ghi
    cam_active     integer      NOT NULL DEFAULT 0,               -- số camera có khung hình mới gần đây (<= 5 phút)
    last_frame_at  timestamp,                                     -- khung hình mới nhất của bất kỳ camera nào thuộc máy
    events_5min    integer      NOT NULL DEFAULT 0,               -- số sự kiện đã xử lý trong 5 phút gần nhất
    disk_free_mb   bigint,                                        -- ổ lưu ảnh còn trống (MB)
    mem_used_mb    integer,                                       -- phần mềm dùng bao nhiêu MB RAM
    last_error     varchar(500),                                  -- lỗi gần nhất (camera mất stream, CSDL...)
    updated_at     timestamp    NOT NULL DEFAULT now()
);

-- Trạng thái từng camera đang được máy xử lý nhận: một dòng mỗi camera, ghi theo lô mỗi chu kỳ.
-- Camera bị xóa hoặc tắt sẽ bị xóa dòng theo lô kế tiếp nên bảng không phình theo thời gian.
CREATE TABLE IF NOT EXISTS tbl_camera_status (
    camera_id      integer      PRIMARY KEY,
    machine_id     integer      NOT NULL REFERENCES tbl_processing_machines (id) ON UPDATE CASCADE ON DELETE CASCADE,
    last_frame_at  timestamp,                                     -- khung hình mới nhất camera nhận được (NULL = chưa từng)
    last_error     varchar(500),                                  -- lỗi stream gần nhất (NULL = không lỗi)
    enable         boolean      NOT NULL DEFAULT true,
    updated_at     timestamp    NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS ix_tbl_camera_status_machine ON tbl_camera_status (machine_id);