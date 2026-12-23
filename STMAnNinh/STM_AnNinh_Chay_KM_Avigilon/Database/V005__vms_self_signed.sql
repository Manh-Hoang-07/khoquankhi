-- Chia sẻ sang VMS qua HTTPS: chấp nhận chứng chỉ tự ký của VMS (VMS cài trong mạng nội bộ thường tự tạo chứng chỉ).
ALTER TABLE tbl_vms_share_settings ADD COLUMN IF NOT EXISTS accept_self_signed boolean NOT NULL DEFAULT true;
