-- XÓA các bảng sự kiện cảnh báo AI cũ sau khi đã chuyển sang tbl_events (migrate canhbao V004).
-- KHÔNG TỰ ĐỘNG: chạy tay sau khi đã kiểm tra, và nên sao lưu trước:
--   pg_dump -Fc -t tbl_crowd_events -t tbl_restricted_area_events -t tbl_fight_events -t tbl_fire_smoke_events -t tbl_fall_events ^
--           -t "tbl_temp_*_events" dbstmanninh_test > su_kien_cu.dump
-- Script tự kiểm tra: số dòng mỗi loại ở tbl_events (có legacy_id) phải bằng số dòng bảng cũ; lệch thì dừng, không xóa gì.

DO $$
DECLARE
    t       record;
    old_cnt bigint;
    new_cnt bigint;
    bad     text := '';
BEGIN
    IF to_regclass('tbl_events') IS NULL THEN
        RAISE EXCEPTION 'Chưa có tbl_events: chạy "--migrate" của STM_CanhBao_Server (V004) trước.';
    END IF;

    FOR t IN SELECT * FROM (VALUES
        ('tbl_fire_smoke_events',      1),
        ('tbl_crowd_events',           2),
        ('tbl_restricted_area_events', 3),
        ('tbl_fight_events',           4),
        ('tbl_fall_events',            5)) v(old_table, event_type)
    LOOP
        IF to_regclass(t.old_table) IS NULL THEN CONTINUE; END IF;
        EXECUTE format('select count(*) from %I', t.old_table) INTO old_cnt;
        SELECT count(*) INTO new_cnt FROM tbl_events WHERE event_type = t.event_type AND legacy_id IS NOT NULL;
        RAISE NOTICE '% : cũ % dòng, tbl_events (loại %) % dòng chuyển sang', t.old_table, old_cnt, t.event_type, new_cnt;
        IF old_cnt <> new_cnt THEN
            bad := bad || format(' %s (cũ %s / mới %s)', t.old_table, old_cnt, new_cnt);
        END IF;
    END LOOP;

    IF bad <> '' THEN
        RAISE EXCEPTION 'Số dòng không khớp, KHÔNG xóa:%', bad;
    END IF;

    DROP TABLE IF EXISTS tbl_crowd_events, tbl_restricted_area_events, tbl_fight_events, tbl_fire_smoke_events, tbl_fall_events;
    DROP TABLE IF EXISTS tbl_temp_crowd_events, tbl_temp_restricted_area_events, tbl_temp_fight_events,
                         tbl_temp_fire_smoke_events, tbl_temp_fall_events, tbl_temp_weapon_events;
    RAISE NOTICE 'Đã xóa các bảng sự kiện cảnh báo AI cũ.';
END $$;

-- Sau khi mọi phần mềm đã chạy ổn, có thể bỏ cột đối chiếu tạm (không bắt buộc):
-- ALTER TABLE tbl_events DROP COLUMN legacy_id;
