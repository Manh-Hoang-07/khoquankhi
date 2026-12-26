// Tra file ghi hình của máy ghi hình (VMS), giống nút "Xem video" của phần mềm khai thác (chỉ đọc).
// CSDL ghi hình là một CSDL riêng (mặc định "vms"), dùng chung máy chủ PostgreSQL nếu không khai VMS_PG*.
const { Pool } = require('pg');
const db = require('./index');
const log = require('../utils/vmsLog');

let pool;
let recordingSchema;
function vms() {
    if (!pool) {
        const e = process.env;
        const config = {
            host: e.VMS_PGHOST || e.PGHOST,
            port: +(e.VMS_PGPORT || e.PGPORT),
            database: e.VMS_PGDATABASE || 'vms',
            user: e.VMS_PGUSER || e.PGUSER,
            password: e.VMS_PGPASSWORD || e.PGPASSWORD
        };
        log.info('db.connecting', {
            host: config.host || '',
            port: config.port || '',
            database: config.database,
            user: config.user || '',
            passwordConfigured: !!config.password
        });
        pool = new Pool({
            host: config.host, port: config.port, database: config.database,
            user: config.user, password: config.password, max: 4, connectionTimeoutMillis: 5000
        });
        pool.on('connect', function () {
            log.info('db.connected', { host: config.host || '', port: config.port || '', database: config.database });
        });
        pool.on('error', function (err) {
            log.error('db.pool_error', { code: err.code || '', message: err.message });
        });
    }
    return pool;
}

async function vmsQuery(operation, sql, params) {
    try {
        return await vms().query(sql, params || []);
    } catch (err) {
        log.error('db.query_failed', { operation: operation, code: err.code || '', message: err.message });
        throw err;
    }
}

async function recordingSchemaInfo() {
    if (recordingSchema) return recordingSchema;
    const r = await vmsQuery('recording_schema',
        "select table_schema, table_name, column_name from information_schema.columns " +
        "where lower(table_name) in ('tblrecordingfile', 'tbl_recording_files') " +
        "order by table_schema, table_name, ordinal_position");
    if (!r.rows.length) {
        log.warn('db.recording_schema_not_found', { expectedTables: ['tblRecordingFile', 'tbl_recording_files'] });
        throw new Error('Không tìm thấy bảng ghi hình tblRecordingFile/tbl_recording_files');
    }

    const schema = r.rows[0].table_schema;
    const table = r.rows[0].table_name;
    const columns = {};
    r.rows.forEach(function (row) {
        if (row.table_schema === schema && row.table_name === table)
            columns[row.column_name.replace(/_/g, '').toLowerCase()] = '"' + row.column_name.replace(/"/g, '""') + '"';
    });
    const quoteTable = '"' + schema.replace(/"/g, '""') + '"."' + table.replace(/"/g, '""') + '"';
    const camera = columns.cameraid;
    const location = columns.location;
    const created = columns.creationtime || columns.createdat;
    const lastWrite = columns.lastwritetime;
    if (!camera || !location || !created) {
        log.error('db.recording_schema_incomplete', {
            schema: schema,
            table: table,
            hasCameraId: !!camera,
            hasLocation: !!location,
            hasCreationTime: !!created,
            hasLastWriteTime: !!lastWrite
        });
        throw new Error('Bảng ghi hình thiếu cột CameraID/camera_id, Location hoặc CreationTime/created_at');
    }

    recordingSchema = { quoteTable, camera, location, created, lastWrite };
    log.info('db.recording_schema_found', {
        schema: schema,
        table: table,
        hasLastWriteTime: !!lastWrite
    });
    return recordingSchema;
}

// Điểm giám sát của sự kiện: theo mã điểm; sự kiện không lưu mã thì theo tên
async function monitoringPoint(code, name) {
    var c = parseInt(code, 10);
    var sql = 'select name as "Name", point_ip as "Ip", vms_ip as "VmsIp" from tbl_monitoring_points where ';
    var rows = c > 0 ? await db.query(sql + 'point_code = $1 order by id limit 1', [c])
        : await db.query(sql + 'lower(name) = lower($1) order by id limit 1', [String(name || '')]);
    return rows.length ? rows[0] : null;
}

// Camera bên VMS dùng uuid: tìm theo IP camera, không có thì theo tên
async function vmsCameraId(ip, name) {
    // IP lưu dạng "ip" hoặc "ip:cổng": chỉ so phần IP
    ip = String(ip || '').split(':')[0].trim();
    if (ip) {
        var byIp = await vmsQuery('camera_by_ip',
            "select id from tbl_cameras where split_part(trim(ip_address), ':', 1) = $1 limit 1", [ip]);
        if (byIp.rows.length) return byIp.rows[0].id;
    }
    if (name) {
        var byName = await vmsQuery('camera_by_name',
            'select id from tbl_cameras where lower(name) = lower($1) limit 1', [name]);
        if (byName.rows.length) return byName.rows[0].id;
    }
    return null;
}

// Camera VMS cùng IP với camera đã sinh sự kiện (hai camera chung địa điểm chỉ theo camera mới ra đúng video), giống phần mềm khai thác.
// null nếu không chắc chắn, khi đó tìm theo điểm giám sát. IP camera đọc qua view v_camera_hosts (db/tao_role_web.sql).
async function vmsCameraOfEvent(cameraId, pointName, eventName) {
    var id = parseInt(cameraId, 10);
    if (!(id > 0)) return null;
    try {
        var camera = (await db.query('select host as "Host", location as "Location" from v_camera_hosts where id = $1', [id]))[0];
        if (!camera || !camera.Host) {
            log.warn('db.event_camera_unmapped', { eventCameraId: id, mappingFound: !!camera });
            return null;
        }
        var location = String(camera.Location || '').trim();
        var same = function (text) { return String(text || '').trim().toLowerCase() === location.toLowerCase(); };
        // camera đã gán sang địa điểm khác sau sự kiện: IP hiện tại của nó không còn ứng với sự kiện
        if (location && !same(pointName) && !same(eventName)) {
            log.info('db.event_camera_mapping_changed', { eventCameraId: id, mappedHost: camera.Host, mappedLocation: location });
            return null;
        }
        var matches = (await vmsQuery('event_camera_by_ip',
            "select id, name from tbl_cameras where split_part(trim(ip_address), ':', 1) = $1", [camera.Host])).rows;
        if (matches.length === 1) return matches[0].id;
        var named = matches.filter(function (m) { return location && same(m.name); });
        return named.length === 1 ? named[0].id : null;
    } catch (err) {
        log.warn('db.event_camera_lookup_failed_fallback_to_point', {
            eventCameraId: id,
            code: err.code || '',
            message: err.message
        });
        return null;
    }
}

// File bắt đầu gần nhất trước sự kiện. at = 'YYYY-MM-DD HH:mm:ss' (giờ địa phương).
// Trả { location, offset (giây trong file) }; null nếu đoạn chứa sự kiện chưa được lưu.
async function findRecording(cameraId, at) {
    const s = await recordingSchemaInfo();
    var r = await vmsQuery('recording_by_camera_and_time',
        'select ' + s.location + ' as location, extract(epoch from ($2::timestamp - ' + s.created + ')) as offset_seconds, ' +
        s.created + ' as recording_start, ' +
        (s.lastWrite ? s.lastWrite + ' as recording_end, ' : 'null as recording_end, ') +
        (s.lastWrite
            ? '(' + s.lastWrite + ' is not null and $2::timestamp <= ' + s.lastWrite + " + interval '3 seconds') as covered "
            : 'false as covered ') +
        'from ' + s.quoteTable + ' where ' + s.camera + ' = $1 and ' + s.created +
        ' <= $2::timestamp order by ' + s.created + ' desc limit 1',
        [cameraId, at]);
    var row = r.rows[0];
    if (!row) {
        log.info('db.recording_not_found', { cameraId: cameraId, eventAt: at });
        return null;
    }
    if (!row.covered) {
        log.info('db.recording_does_not_cover_event', {
            cameraId: cameraId,
            eventAt: at,
            recordingStart: row.recording_start,
            recordingEnd: row.recording_end,
            location: row.location
        });
        return null;
    }
    log.info('db.recording_found', {
        cameraId: cameraId,
        eventAt: at,
        recordingStart: row.recording_start,
        recordingEnd: row.recording_end,
        offsetSeconds: Number(row.offset_seconds),
        location: row.location
    });
    return { location: row.location, offset: Number(row.offset_seconds) };
}

module.exports = { monitoringPoint, vmsCameraOfEvent, vmsCameraId, findRecording };
