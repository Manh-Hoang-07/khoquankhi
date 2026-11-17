-- 03_event_partitions.sql: ham tao partition theo thang cho 6 bang event cha
-- Chay sau 02_event_tables.sql. Ung dung goi tao_partition_event_tat_ca() moi ngay (thay TaoBangSQL cu).
-- Ten bang/cot GIU NGUYEN CHU HOA/THUONG nhu SQL Server nen luon dat trong ngoac kep (%I cua format() tu lam viec nay).

-- Tao partition thang chua ngay `thang` cho bang cha `ten_bang` (dung ten chinh xac, vd 'tblEvent', 'tblEventNga').
-- Ten partition: <bang cha>_yyyy_MM, vd "tblEvent_2026_11".
-- Neu partition DEFAULT dang chua dong thuoc thang nay thi chuyen dong sang partition moi
-- (CREATE ... PARTITION OF se bao loi neu de nguyen dong trong DEFAULT).
-- Tra ve true neu vua tao, false neu partition da ton tai.
CREATE OR REPLACE FUNCTION tao_partition_event(ten_bang text, thang date)
RETURNS boolean
LANGUAGE plpgsql
AS $$
DECLARE
    dau         timestamp := date_trunc('month', thang::timestamp);
    cuoi        timestamp := date_trunc('month', thang::timestamp) + interval '1 month';
    ten_con     text := ten_bang || '_' || to_char(date_trunc('month', thang::timestamp), 'YYYY_MM');
    ten_default text := ten_bang || '_default';
    co_dong     boolean;
BEGIN
    IF to_regclass(quote_ident(ten_con)) IS NOT NULL THEN
        RETURN false;  -- da ton tai
    END IF;

    -- Chong hai tien trinh cung tao 1 partition
    PERFORM pg_advisory_xact_lock(hashtext(ten_bang));
    IF to_regclass(quote_ident(ten_con)) IS NOT NULL THEN
        RETURN false;
    END IF;

    EXECUTE format('SELECT EXISTS (SELECT 1 FROM %I WHERE "EventDateTime" >= $1 AND "EventDateTime" < $2)', ten_default)
        INTO co_dong USING dau, cuoi;

    IF NOT co_dong THEN
        EXECUTE format('CREATE TABLE %I PARTITION OF %I FOR VALUES FROM (%L) TO (%L)', ten_con, ten_bang, dau, cuoi);
    ELSE
        -- Tao bang roi, chuyen dong tu DEFAULT sang, roi ATTACH
        EXECUTE format('CREATE TABLE %I (LIKE %I INCLUDING DEFAULTS)', ten_con, ten_bang);
        EXECUTE format('INSERT INTO %I SELECT * FROM %I WHERE "EventDateTime" >= $1 AND "EventDateTime" < $2', ten_con, ten_default)
            USING dau, cuoi;
        EXECUTE format('DELETE FROM %I WHERE "EventDateTime" >= $1 AND "EventDateTime" < $2', ten_default) USING dau, cuoi;
        EXECUTE format('ALTER TABLE %I ATTACH PARTITION %I FOR VALUES FROM (%L) TO (%L)', ten_bang, ten_con, dau, cuoi);
    END IF;
    RETURN true;
END;
$$;

-- Tao `so_thang` thang lien tiep ke tu thang hien tai cho 1 bang cha.
CREATE OR REPLACE FUNCTION tao_partition_event_nhieu_thang(ten_bang text, so_thang int DEFAULT 12)
RETURNS int
LANGUAGE plpgsql
AS $$
DECLARE
    i int;
    so_tao int := 0;
BEGIN
    FOR i IN 0 .. so_thang - 1 LOOP
        IF tao_partition_event(ten_bang, (date_trunc('month', localtimestamp) + make_interval(months => i))::date) THEN
            so_tao := so_tao + 1;
        END IF;
    END LOOP;
    RETURN so_tao;
END;
$$;

-- Tao partition cho ca 6 bang event cha (goi tu ung dung moi ngay; chay lap lai khong loi).
CREATE OR REPLACE FUNCTION tao_partition_event_tat_ca(so_thang int DEFAULT 12)
RETURNS int
LANGUAGE plpgsql
AS $$
DECLARE
    ten text;
    tong int := 0;
BEGIN
    FOREACH ten IN ARRAY ARRAY['tblEvent','tblEventDamDong','tblEventVungCam','tblEventDanhNhau','tblEventKhoiChay','tblEventNga'] LOOP
        tong := tong + tao_partition_event_nhieu_thang(ten, so_thang);
    END LOOP;
    RETURN tong;
END;
$$;

-- Canh bao: dem so dong dang nam trong cac partition DEFAULT (nghia la thieu partition thang do).
CREATE OR REPLACE FUNCTION dem_dong_partition_default()
RETURNS TABLE(bang text, so_dong bigint)
LANGUAGE plpgsql
AS $$
DECLARE
    ten text;
BEGIN
    FOREACH ten IN ARRAY ARRAY['tblEvent','tblEventDamDong','tblEventVungCam','tblEventDanhNhau','tblEventKhoiChay','tblEventNga'] LOOP
        bang := ten;
        EXECUTE format('SELECT count(*) FROM %I', ten || '_default') INTO so_dong;
        RETURN NEXT;
    END LOOP;
END;
$$;
