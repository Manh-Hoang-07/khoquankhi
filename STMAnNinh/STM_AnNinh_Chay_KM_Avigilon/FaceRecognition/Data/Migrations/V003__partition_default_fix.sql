-- V003: tao partition thang an toan khi partition _default da co du lieu, va don partition cu.
--
-- Truoc day: neu co dong roi vao <bang>_default (dong ho lech, may chay lien tuc qua 12 thang...) thi
-- CREATE TABLE ... PARTITION OF cho thang do bi loi "updated partition constraint for default partition would be violated".
-- Gio: thang nao co dong trong default thi tach default ra, tao partition thang, chuyen dong sang, gan default lai.

CREATE OR REPLACE FUNCTION fn_create_month_partitions(parent regclass, months_ahead int DEFAULT 12) RETURNS void AS $$
DECLARE
  m date;
  part text;
  def regclass;
  cols text;
  thang date[];
BEGIN
  def := to_regclass(parent::text || '_default');

  -- cac thang can co partition: thang hien tai .. +months_ahead, cong cac thang dang nam trong default
  SELECT array_agg((date_trunc('month', now()) + make_interval(months => i))::date ORDER BY i)
    INTO thang FROM generate_series(0, months_ahead) i;

  IF def IS NOT NULL THEN
    EXECUTE format('SELECT coalesce(array_agg(DISTINCT x ORDER BY x), ''{}'') FROM (SELECT unnest($1) AS x UNION SELECT date_trunc(''month'', event_time)::date FROM %s) s', def)
      INTO thang USING thang;
  END IF;

  SELECT string_agg(quote_ident(attname), ', ' ORDER BY attnum) INTO cols
    FROM pg_attribute WHERE attrelid = parent AND attnum > 0 AND NOT attisdropped;

  FOREACH m IN ARRAY thang LOOP
    part := parent::text || '_' || to_char(m, 'YYYY_MM');
    CONTINUE WHEN to_regclass(part) IS NOT NULL;

    IF def IS NOT NULL THEN
      DECLARE co boolean;
      BEGIN
        EXECUTE format('SELECT EXISTS (SELECT 1 FROM %s WHERE event_time >= %L AND event_time < %L)', def, m, (m + interval '1 month')::date) INTO co;
        IF co THEN
          EXECUTE format('ALTER TABLE %s DETACH PARTITION %s', parent, def);
          EXECUTE format('CREATE TABLE %I PARTITION OF %s FOR VALUES FROM (%L) TO (%L)', part, parent, m, (m + interval '1 month')::date);
          EXECUTE format('INSERT INTO %I (%s) SELECT %s FROM %s WHERE event_time >= %L AND event_time < %L',
                         part, cols, cols, def, m, (m + interval '1 month')::date);
          EXECUTE format('DELETE FROM %s WHERE event_time >= %L AND event_time < %L', def, m, (m + interval '1 month')::date);
          EXECUTE format('ALTER TABLE %s ATTACH PARTITION %s DEFAULT', parent, def);
          RAISE NOTICE '%: chuyen du lieu thang % tu partition default sang %', parent, to_char(m, 'YYYY-MM'), part;
          CONTINUE;
        END IF;
      END;
    END IF;

    EXECUTE format('CREATE TABLE %I PARTITION OF %s FOR VALUES FROM (%L) TO (%L)', part, parent, m, (m + interval '1 month')::date);
  END LOOP;
END $$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION fn_create_all_event_partitions(months_ahead int DEFAULT 12) RETURNS void AS $$
DECLARE t text;
BEGIN
  FOREACH t IN ARRAY ARRAY['tbl_face_events','tbl_events'] LOOP
    EXECUTE format('CREATE TABLE IF NOT EXISTS %I PARTITION OF %I DEFAULT', t || '_default', t);
    PERFORM fn_create_month_partitions(t::regclass, months_ahead);
  END LOOP;
END $$ LANGUAGE plpgsql;

-- So thang giu su kien (NULL hoac <= 0: giu mai mai). Dat trong Tuy chon cua phan mem.
ALTER TABLE tbl_options ADD COLUMN IF NOT EXISTS event_retention_months integer;

-- Xoa (DROP) partition thang da het han cua 2 bang su kien. Tra ve so partition da xoa.
-- Partition thang M bi xoa khi M + 1 thang <= dau thang hien tai - keep_months.
CREATE OR REPLACE FUNCTION fn_drop_old_event_partitions(keep_months int) RETURNS integer AS $$
DECLARE r record; n integer := 0; m date;
BEGIN
  IF keep_months IS NULL OR keep_months <= 0 THEN
    RETURN 0;
  END IF;
  FOR r IN
    SELECT c.relname, p.relname AS parent
      FROM pg_inherits i
      JOIN pg_class c ON c.oid = i.inhrelid
      JOIN pg_class p ON p.oid = i.inhparent
     WHERE p.relname IN ('tbl_face_events', 'tbl_events')
       AND c.relname ~ ('^' || p.relname || '_[0-9]{4}_[0-9]{2}$')
  LOOP
    m := to_date(right(r.relname, 7), 'YYYY_MM');
    IF (m + interval '1 month') <= (date_trunc('month', now()) - make_interval(months => keep_months)) THEN
      EXECUTE format('DROP TABLE %I', r.relname);
      n := n + 1;
    END IF;
  END LOOP;
  RETURN n;
END $$ LANGUAGE plpgsql;
