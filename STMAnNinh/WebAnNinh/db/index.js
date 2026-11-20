// Kết nối PostgreSQL dùng chung cho cả ứng dụng (một pool). Thay cho mssql: mỗi truy vấn trước đây tạo một ConnectionPool.
//
// Cấu hình: 100% biến môi trường PGHOST/PGPORT/PGDATABASE/PGUSER/PGPASSWORD (config.js; không có mật khẩu trong file).
const moment = require('moment');
const { Pool, types } = require('pg');

// bigint (id) trả về số thay vì chuỗi
types.setTypeParser(20, function (v) { return v === null ? null : parseInt(v, 10); });
// timestamp không múi giờ: giữ nguyên chuỗi 'YYYY-MM-DD HH:mm:ss[.ffffff]' (giờ trong DB là giờ địa phương, không đổi múi giờ)
types.setTypeParser(1114, function (v) { return v; });

var pool = null;

function readConfig() {
    // toàn bộ lấy từ biến môi trường (xem config.js); thiếu biến thì ném lỗi rõ
    var e = process.env;
    var miss = ['PGHOST', 'PGPORT', 'PGDATABASE', 'PGUSER', 'PGPASSWORD'].filter(function (n) { return !e[n]; });
    if (miss.length) throw new Error('Thiếu biến môi trường: ' + miss.join(', '));
    return { host: e.PGHOST, port: parseInt(e.PGPORT, 10), database: e.PGDATABASE, user: e.PGUSER, password: e.PGPASSWORD };
}

function getPool() {
    if (pool) return pool;
    var c = readConfig();
    pool = new Pool({
        host: c.host,
        port: c.port,
        database: c.database,
        user: c.user,
        password: c.password,
        max: 5,
        idleTimeoutMillis: 30000,
        connectionTimeoutMillis: 5000,
        statement_timeout: 30000,
        application_name: 'webanninh'
    });
    // lỗi của kết nối rảnh (vd PG khởi động lại) không được làm sập tiến trình; lần truy vấn sau pool tự nối lại
    pool.on('error', function (err) { console.log('[db] lỗi kết nối rảnh: ' + err.message); });
    return pool;
}

// Trả về mảng dòng. sql dùng $1, $2... ; mọi giá trị đi qua params (không ghép chuỗi).
async function query(text, params) {
    var r = await getPool().query(text, params || []);
    return r.rows;
}

// Kiểm tra kết nối lúc khởi động; ném lỗi với thông báo rõ nếu không nối được.
async function ping() {
    var c = readConfig();
    try {
        await query('select 1');
        console.log('[db] PostgreSQL ok: ' + c.host + ':' + c.port + '/' + c.database + ' (' + c.user + ')');
    } catch (err) {
        throw new Error('Không kết nối được PostgreSQL ' + c.host + ':' + c.port + '/' + c.database + ' (user ' + c.user + '): ' + err.message);
    }
}

async function close() {
    if (pool) { var p = pool; pool = null; await p.end(); }
}

// 'YYYY-MM-DD HH:mm:ss' (chuỗi timestamp từ PG) -> chuỗi hiển thị. Không đổi múi giờ.
function formatTime(value, format) {
    if (value === null || value === undefined || value === '') return '';
    return moment(String(value), 'YYYY-MM-DD HH:mm:ss').format(format || 'DD/MM/YYYY HH:mm:ss');
}

module.exports = { query, ping, close, formatTime, readConfig };
