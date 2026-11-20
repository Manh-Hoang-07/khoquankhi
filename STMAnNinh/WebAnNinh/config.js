// Cấu hình bí mật lấy từ BIẾN MÔI TRƯỜNG (không nằm trong config.json, không đưa vào git).
// Có thể đặt trong môi trường của service/tiến trình, hoặc trong file `.env` cạnh app.js (dạng KEY=VALUE, mỗi dòng một biến,
// không ghi đè biến đã có trong môi trường; file `.env` đã nằm trong .gitignore).
//
// Biến bắt buộc:
//   PGHOST, PGPORT, PGDATABASE, PGUSER, PGPASSWORD   kết nối PostgreSQL (nên dùng role chỉ SELECT: db\tao_role_web.sql)
//   SESSION_SECRET                                    khóa ký cookie phiên đăng nhập
//   JWT_SECRET                                        khóa ký token của /checkuser
//   WEB_AES_KEY (32 ký tự), WEB_AES_IV (16 ký tự)     khóa/IV giải mã tài khoản web: phải GIỐNG phần mềm C# đang dùng
//   FACE_API_KEY                                      khóa gọi dịch vụ khuôn mặt (faceSearch0, NhanDangKhuonMatAI0)
const fs = require('fs');
const path = require('path');

(function loadDotEnv() {
    var file = path.join(__dirname, '.env');
    if (!fs.existsSync(file)) return;
    fs.readFileSync(file, 'utf8').split(/\r?\n/).forEach(function (line) {
        var m = line.match(/^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*$/);
        if (!m || line.trim().charAt(0) === '#') return;
        var v = m[2];
        if ((v.charAt(0) === '"' && v.charAt(v.length - 1) === '"') || (v.charAt(0) === "'" && v.charAt(v.length - 1) === "'")) v = v.slice(1, -1);
        if (process.env[m[1]] === undefined) process.env[m[1]] = v;
    });
})();

const REQUIRED = ['PGHOST', 'PGPORT', 'PGDATABASE', 'PGUSER', 'PGPASSWORD', 'SESSION_SECRET', 'JWT_SECRET', 'WEB_AES_KEY', 'WEB_AES_IV', 'FACE_API_KEY'];

// Tên các biến bắt buộc còn thiếu (rỗng cũng coi là thiếu)
function missing() {
    return REQUIRED.filter(function (n) { return !process.env[n]; });
}

// Kiểm tra lúc khởi động: thiếu thì ném lỗi liệt kê tên biến (không in giá trị)
function validate() {
    var miss = missing();
    if (miss.length) throw new Error('Thiếu biến môi trường: ' + miss.join(', ') + ' (xem config.js / .env.example)');
    if (Buffer.byteLength(process.env.WEB_AES_KEY) !== 32) throw new Error('WEB_AES_KEY phải đúng 32 byte');
    if (Buffer.byteLength(process.env.WEB_AES_IV) !== 16) throw new Error('WEB_AES_IV phải đúng 16 byte');
    if (!/^\d+$/.test(process.env.PGPORT)) throw new Error('PGPORT phải là số');
}

// Đọc một biến bắt buộc (lỗi rõ nếu thiếu)
function need(name) {
    var v = process.env[name];
    if (!v) throw new Error('Thiếu biến môi trường ' + name);
    return v;
}

module.exports = { REQUIRED, missing, validate, need };
