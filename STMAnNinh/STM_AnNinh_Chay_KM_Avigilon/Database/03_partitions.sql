-- Tao partition thang cho 6 bang su kien. Chay sau 02_tables.sql.
-- 3. Ham tao partition thang cho MOT bang (thay TaoBangSQL + taobangsql_*.txt) ---------------
CREATE OR REPLACE FUNCTION fn_create_month_partitions(parent regclass, months_ahead int DEFAULT 12) RETURNS void AS $$
DECLARE m date; part text;
BEGIN
  FOR i IN 0..months_ahead LOOP
    m := (date_trunc('month', now()) + make_interval(months => i))::date;
    part := parent::text || '_' || to_char(m, 'YYYY_MM');
    IF to_regclass(part) IS NULL THEN
      EXECUTE format('CREATE TABLE %I PARTITION OF %s FOR VALUES FROM (%L) TO (%L)',
                     part, parent, m, (m + interval '1 month')::date);
    END IF;
  END LOOP;
END $$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION fn_create_all_event_partitions(months_ahead int DEFAULT 12) RETURNS void AS $$
DECLARE t text;
BEGIN
  FOREACH t IN ARRAY ARRAY['tbl_face_events','tbl_crowd_events','tbl_restricted_area_events',
                           'tbl_fight_events','tbl_fire_smoke_events','tbl_fall_events'] LOOP
    PERFORM fn_create_month_partitions(t::regclass, months_ahead);
    EXECUTE format('CREATE TABLE IF NOT EXISTS %I PARTITION OF %I DEFAULT', t || '_default', t);
  END LOOP;
END $$ LANGUAGE plpgsql;
-- Goi luc khoi dong app hoac pg_cron moi ngay:  SELECT fn_create_all_event_partitions(12);
-- Xoa du lieu cu: DROP TABLE tbl_face_events_2025_01;  (hoac DETACH PARTITION de luu tru)

SELECT fn_create_all_event_partitions(12);
