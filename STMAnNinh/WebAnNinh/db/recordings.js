// Tra file ghi hình của máy ghi hình (VMS), giống nút "Xem video" của phần mềm khai thác (chỉ đọc).
// CSDL ghi hình là một CSDL riêng (mặc định "vms"), dùng chung máy chủ PostgreSQL nếu không khai VMS_PG*.
const { Pool } = require('pg');
const db = require('./index');

let pool;
function vms() {
    if (!pool) {
        const e = process.env;
        pool = new Pool({
            host: e.VMS_PGHOST || e.PGHOST, port: +(e.VMS_PGPORT || e.PGPORT), database: e.VMS_PGDATABASE || 'vms',
            user: e.VMS_PGUSER || e.PGUSER, password: e.VMS_PGPASSWORD || e.PGPASSWORD, max: 4, connectionTimeoutMillis: 5000
        });
        pool.on('error', function (err) { console.log('CSDL ghi hình: ' + err.message); });
    }
    return pool;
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
        var byIp = await vms().query("select id from tbl_cameras where split_part(trim(ip_address), ':', 1) = $1 limit 1", [ip]);
        if (byIp.rows.length) return byIp.rows[0].id;
    }
    if (name) {
        var byName = await vms().query('select id from tbl_cameras where lower(name) = lower($1) limit 1', [name]);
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
        if (!camera || !camera.Host) return null;
        var location = String(camera.Location || '').trim();
        var same = function (text) { return String(text || '').trim().toLowerCase() === location.toLowerCase(); };
        // camera đã gán sang địa điểm khác sau sự kiện: IP hiện tại của nó không còn ứng với sự kiện
        if (location && !same(pointName) && !same(eventName)) return null;
        var matches = (await vms().query("select id, name from tbl_cameras where split_part(trim(ip_address), ':', 1) = $1", [camera.Host])).rows;
        if (matches.length === 1) return matches[0].id;
        var named = matches.filter(function (m) { return location && same(m.name); });
        return named.length === 1 ? named[0].id : null;
    } catch (err) {
        console.log('Không tra được camera của sự kiện, tìm theo điểm giám sát: ' + err.message);
        return null;
    }
}

// File bắt đầu gần nhất trước sự kiện. at = 'YYYY-MM-DD HH:mm:ss' (giờ địa phương).
// Trả { location, offset (giây trong file) }; null nếu đoạn chứa sự kiện chưa được lưu.
async function findRecording(cameraId, at) {
    var r = await vms().query(
        'select location, extract(epoch from ($2::timestamp - creation_time)) as offset_seconds, ' +
        "last_write_time is null or $2::timestamp <= last_write_time + interval '3 seconds' as covered " +
        'from tbl_recording_files where camera_id = $1 and creation_time <= $2::timestamp order by creation_time desc limit 1',
        [cameraId, at]);
    var row = r.rows[0];
    return row && row.covered ? { location: row.location, offset: Number(row.offset_seconds) } : null;
}

module.exports = { monitoringPoint, vmsCameraOfEvent, vmsCameraId, findRecording };
