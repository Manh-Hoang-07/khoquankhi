-- Cau hinh mac dinh cho DB moi: 1 dong tbl_options (id = 0) va 1 dong tbl_company_infos (id = 0).
-- Ung dung doc cac dong nay luc khoi dong (danh sach phong ban, chuc vu, nhom, dia diem, nguong nhan dang, MQTT...);
-- thieu thi cac danh sach la null va form Du lieu he thong bi loi. Gia tri lay tu cau hinh dang chay tot.
-- Chay lai nhieu lan van an toan (khong ghi de cau hinh da co). Chay SAU 02_tables.sql.

BEGIN;
INSERT INTO tbl_options (id, event_info_display_seconds, min_card_scan_interval, max_card_rescan_interval, page_record_count, page_face_count, departments_json, positions_json, updated_at, camera_updated_at, employee_match_lock_seconds, camera_license_limit, max_faces_per_employee, max_faces_per_employee2, is_show_cropped_face_in_thumbnail_report, is_door_control_by_separate_software, min_face_detect_width, max_face_detect_width, is_lock_adam_when_no_event, is_save_image_before_recognition, is_face_attribute_recognition, is_face_emotion_recognition, emotion_confidence_threshold_json, is_spoof_detection, full_camera_coordinates_json, lock_recognition_after_open_seconds, extra_recognition_face_count, is_show_face_box, group_merge_seconds, is_save_face_without_feature, min_score_threshold, max_score_threshold, elasticsearch_result_limit, face_search_retention_months, match_trackbar_threshold, is_group_similar_match, is_group_different_match, different_match_group_score_limit, is_age_gender, is_emotion, is_mask_glasses_beard, is_show_registered_image, groups_json, locations_json, is_show_alert_color, is_separate_threshold_for_clear_face, match_trackbar_threshold2, face_width_threshold2, is_show_face_size, mqtt_server_json, alert_countdown_seconds, mqtt_server_web_report_json, alert_handling_notes_json, post_rest_service, is_separate_face) VALUES (0, 30, 5, 3, 50, 50, '[
  "BAN GIÁM ĐỐC",
  "PHÒNG KINH DOANH SẢN PHẨM",
  "PHÒNG MARKETING",
  "PHÒNG R&D",
  "PHÒNG KẾ TOÁN",
  "TRUNG TÂM CSCK",
  "LỄ TÂN",
  "ĐỘI XE",
  "KHÁCH",
  "KINH DOANH DỰ ÁN"
]', '[
  "CÁN BỘ",
  "TRƯỞNG ĐƠN VỊ",
  "PHÓ ĐƠN VỊ",
  "TÔNG GIÁM ĐỐC",
  "PHÓ TÔNG GIÁM ĐỐC"
]', '2026-11-21 10:36:33.53409', '2026-11-21 10:36:33.53409', 1, 8, 2, 1, true, false, 25, 1000, true, true, false, false, '{
  "Neutral": 50,
  "Anger": 60,
  "Contempt": 70,
  "Disgust": 50,
  "Fear": 60,
  "Happiness": 70,
  "Sadness": 50,
  "Surprise": 70
}', false, '[
  {
    "ipCam": "192.168.20.27",
    "tenCam": "An Giang QL91",
    "loaiCam": 0,
    "vido": "10.310797",
    "kinhdo": "105.491681",
    "url": "rtsp://angiang.baocaoweb.vn:8554/view100/cam1",
    "userName": "",
    "passWord": "",
    "mediaType": "rtsp",
    "mute": true
  },
  {
    "ipCam": "192.168.20.27",
    "tenCam": "An Giang TP",
    "loaiCam": 0,
    "vido": "10.381698",
    "kinhdo": "105.439477",
    "url": "rtsp://angiang.baocaoweb.vn:8554/view100/cam2",
    "userName": "",
    "passWord": "",
    "mediaType": "rtsp",
    "mute": true
  },
  {
    "ipCam": "192.168.20.27",
    "tenCam": "Bạc Liêu QL1",
    "loaiCam": 0,
    "vido": "9.233873",
    "kinhdo": "105.440938",
    "url": "rtsp://angiang.baocaoweb.vn:8554/view100/cam1",
    "userName": "",
    "passWord": "",
    "mediaType": "rtsp",
    "mute": true
  },
  {
    "ipCam": "192.168.20.27",
    "tenCam": "Hoàng Quốc Việt",
    "loaiCam": 0,
    "vido": "21.046331",
    "kinhdo": "105.798587",
    "url": "rtmp://192.168.10.145:1935/view100/cam13",
    "userName": "",
    "passWord": "",
    "mediaType": "rtsp",
    "mute": true
  },
  {
    "ipCam": "192.168.20.27",
    "tenCam": "Kon Tum",
    "loaiCam": 0,
    "vido": "15.213347",
    "kinhdo": "107.736199",
    "url": "rtmp://192.168.10.145:1935/view100/cam13",
    "userName": "",
    "passWord": "",
    "mediaType": "rtsp",
    "mute": true
  },
  {
    "ipCam": "10.89.18.68",
    "tenCam": "99 Nguyễn Tuân",
    "loaiCam": 0,
    "vido": "20.996454",
    "kinhdo": "105.804802",
    "url": "rtmp://192.168.10.145:1935/view100/cam17",
    "userName": "",
    "passWord": "",
    "mediaType": "rtsp",
    "mute": true
  }
]
', 5000, 5, false, 60, true, 0.45, 0.9, 500, 12, 53, true, true, 0.68, false, false, false, true, '[
  "AN NINH",
  "CẢNH BÁO"
]', '[
  "Hà Nội"
]', true, false, 56, 1, false, '{
  "isSuDungMQTT": false,
  "serverIP": "127.0.0.1",
  "serverPort": 1883
}', 3, '{
  "isSuDungMQTT": true,
  "serverIP": "127.0.0.1",
  "serverPort": 1883
}', '[]', 5501, true)
ON CONFLICT (id) DO NOTHING;

-- Thong tin don vi su dung: de trong, nhap sau trong phan Tuy chon cua ung dung
INSERT INTO tbl_company_infos (id, company_name, company_tel, company_address, website, company_name_report, company_address_report)
VALUES (0, '', '', '', '', '', '')
ON CONFLICT (id) DO NOTHING;

COMMIT;