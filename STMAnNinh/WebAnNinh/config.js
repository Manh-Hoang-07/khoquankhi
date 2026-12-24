// Toàn bộ cấu hình của web lấy từ BIẾN MÔI TRƯỜNG (mẫu: .env.example).
// Có thể đặt trong môi trường của service/tiến trình, hoặc trong file `.env` cạnh app.js (dạng KEY=VALUE, mỗi dòng một biến,
// không ghi đè biến đã có trong môi trường; file `.env` đã nằm trong .gitignore).
//
// Biến bắt buộc:
//   PGHOST, PGPORT, PGDATABASE, PGUSER, PGPASSWORD   kết nối PostgreSQL (nên dùng role chỉ SELECT: db\tao_role_web.sql)
//   SESSION_SECRET                                    khóa ký cookie phiên đăng nhập
//   JWT_SECRET                                        khóa ký token của /checkuser
//   FACE_API_KEY                                      khóa gọi dịch vụ khuôn mặt (faceSearch0, NhanDangKhuonMatAI0)
//   ES_USER, ES_PASSWORD                              tài khoản Elasticsearch (biển số)
// Tùy chọn:
//   PORTWEB (5100)                                    cổng HTTPS
//   PAGE_SIZE (36)                                    số kết quả mỗi trang
//   NAP_LAI_QUYEN_GIAY (60)                           chu kỳ nạp lại tài khoản và quyền
//   TEN_DON_VI (Xưởng SCTH)                           tên đơn vị hiện trên các trang; để rỗng thì không hiện
//   FEATURES_FILE (configFile\features.json)          bật/tắt chức năng AI, cùng file với phần mềm (xem features.js)
//   ES_URL (http://127.0.0.1:9200), FACE_API_URL (http://10.82.160.131:8080)
//   IMAGE_PORT (85)                                  cổng ảnh/video của máy xử lý khác (routes/media.js)
//   MAP_URL                                          máy chủ bản đồ trong mạng LAN (routes/map.js); không có thì chỉ hiện tọa độ
//   IMAGE_URL                                     máy ảnh riêng, http://ip:port; có thì mọi ảnh/video lấy từ đó
//   IP_KHUONMAT_LAN/_INTERNET, IP_ANNINH_..., IP_DENDO_..., IP_BIENSO_...   địa chỉ máy ảnh khi truy cập từ ngoài mạng nội bộ
//   IP_VMS1_LAN/_INTERNET ... IP_VMS7_...                                   tương tự, cho link xem lại video
// đọc .env và giải mã các giá trị bí mật (utils/secrets.js)
const fs = require('fs');
const path = require('path');
const secrets = require('./utils/secrets');
const vmsLog = require('./utils/vmsLog');
try {
    secrets.loadEnv();
    var e = process.env;
    vmsLog.info('startup.config_loaded', {
        baseDir: secrets.baseDir,
        envFileExists: fs.existsSync(path.join(secrets.baseDir, '.env')),
        masterKeyExists: fs.existsSync(path.join(secrets.baseDir, 'key', 'master.key')),
        vmsHost: e.VMS_HOST || '',
        vmsApiPort: e.VMS_API_PORT || '10243',
        vmsRecordPort: e.VMS_RECORD_PORT || '10248',
        vmsUserConfigured: !!e.VMS_USER,
        vmsApiPasswordConfigured: !!e.VMS_PASSWORD,
        vmsDbHost: e.VMS_PGHOST || e.PGHOST || '',
        vmsDbPort: e.VMS_PGPORT || e.PGPORT || '',
        vmsDbName: e.VMS_PGDATABASE || 'vms',
        vmsDbUser: e.VMS_PGUSER || e.PGUSER || '',
        vmsDbHostSource: e.VMS_PGHOST ? 'VMS_PGHOST' : 'PGHOST',
        vmsDbPasswordSource: e.VMS_PGPASSWORD ? 'VMS_PGPASSWORD' : (e.PGPASSWORD ? 'PGPASSWORD' : 'missing'),
        vmsDbPasswordConfigured: !!(e.VMS_PGPASSWORD || e.PGPASSWORD)
    });
} catch (err) {
    vmsLog.error('startup.config_failed', { message: err.message });
    console.error(err.message);
    process.exit(1);
}

const REQUIRED = ['PGHOST', 'PGPORT', 'PGDATABASE', 'PGUSER', 'PGPASSWORD', 'SESSION_SECRET', 'JWT_SECRET', 'FACE_API_KEY', 'ES_USER', 'ES_PASSWORD'];

// Tên các biến bắt buộc còn thiếu (rỗng cũng coi là thiếu)
function missing() {
    return REQUIRED.filter(function (n) { return !process.env[n]; });
}

// Kiểm tra lúc khởi động: thiếu thì ném lỗi liệt kê tên biến (không in giá trị)
function validate() {
    var miss = missing();
    if (miss.length) throw new Error('Thiếu biến môi trường: ' + miss.join(', ') + ' (xem config.js / .env.example)');
    if (!/^\d+$/.test(process.env.PGPORT)) throw new Error('PGPORT phải là số');
}

// Đọc một biến bắt buộc (lỗi rõ nếu thiếu)
function need(name) {
    var v = process.env[name];
    if (!v) throw new Error('Thiếu biến môi trường ' + name);
    return v;
}

// số nguyên dương, thiếu hoặc sai thì dùng mặc định
function positiveInt(name, def) {
    var v = process.env[name];
    return /^[1-9]\d*$/.test(v || '') ? parseInt(v, 10) : def;
}

// cặp địa chỉ nội bộ/internet; chỉ có hiệu lực khi khai đủ cả hai đầu
function addressPair(prefix) {
    var lan = process.env[prefix + '_LAN'], internet = process.env[prefix + '_INTERNET'];
    return (lan && internet) ? { lan: lan, internet: internet } : { lan: '', internet: '' };
}

// thông số vận hành (không bí mật)
const web = {
    port: positiveInt('PORTWEB', 5100),
    pageSize: positiveInt('PAGE_SIZE', 36),
    napLaiQuyenGiay: positiveInt('NAP_LAI_QUYEN_GIAY', 60),
    tenDonVi: process.env.TEN_DON_VI !== undefined ? process.env.TEN_DON_VI : 'Xưởng SCTH',
    ipKhuonMat: addressPair('IP_KHUONMAT'),
    ipAnNinh: addressPair('IP_ANNINH'),
    ipDenDo: addressPair('IP_DENDO'),
    ipBienSo: addressPair('IP_BIENSO')
};
for (var n = 1; n <= 7; n++) {
    var vms = addressPair('IP_VMS' + n);
    if (vms.lan) web['ipVMS' + n] = vms;
}

module.exports = { REQUIRED, missing, validate, need, web };
