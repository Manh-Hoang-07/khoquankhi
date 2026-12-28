// Bật/tắt các chức năng AI của web: cùng file và cùng khóa với phần mềm C# (FeatureConfig, configFile\features.json).
// Schema dùng chung với Processing và Reporting, 12 khóa camelCase: face, plate, fireSmoke, crowd,
// restrictedArea, restrictedAreaFace, fight, weapon, fall, cameraTamper, personLeftPosition, personDetection.
//   true = hiện (menu, trang chủ, ô chọn loại, số liệu thống kê), false = ẩn và chặn luôn đường dẫn.
// Đường dẫn file: biến môi trường FEATURES_FILE, không có thì configFile\features.json cạnh app.js.
// Web chạy cùng máy với phần mềm thì trỏ FEATURES_FILE vào file của phần mềm để hai bên luôn giống nhau.
// Đọc một lần lúc khởi động (như phần mềm): sửa file rồi khởi động lại web.
// Thiếu file hoặc file hỏng: dùng mặc định bên dưới; khóa thiếu trong file giữ mặc định của khóa đó.
// Chỉ đọc đúng 12 khóa camelCase ở trên; khóa khác (kể cả PascalCase của bản cũ) bị bỏ qua.
const fs = require('fs');
const path = require('path');

// mặc định giống phần mềm bản thường (StaticPool.isCo*): biển số và khói cháy
const DEFAULTS = {
    face: false,
    plate: true,
    fireSmoke: true,
    crowd: false,
    restrictedArea: false,
    restrictedAreaFace: false,
    fight: false,
    weapon: false,
    fall: false,
    cameraTamper: false,
    personLeftPosition: false,
    personDetection: false
};

const FILE = process.env.FEATURES_FILE || path.join(require('./utils/secrets').baseDir, 'configFile', 'features.json');

function load() {
    var cfg = Object.assign({}, DEFAULTS);
    try {
        if (!fs.existsSync(FILE)) {
            console.log('[features] không có ' + FILE + ', dùng mặc định');
            return Object.freeze(cfg);
        }
        // file do phần mềm C# ghi có thể có BOM
        var json = JSON.parse(fs.readFileSync(FILE, 'utf8').replace(/^﻿/, ''));
        Object.keys(DEFAULTS).forEach(function (k) {
            if (typeof json[k] === 'boolean') cfg[k] = json[k];
        });
        console.log('[features] theo ' + FILE);
    }
    catch (err) {
        console.log('[features] đọc ' + FILE + ' lỗi, dùng mặc định: ' + (err && err.message ? err.message : err));
    }
    return Object.freeze(cfg);
}

const flags = load();

// key: khóa trong features.json (camelCase)
function enabled(key) {
    if (!Object.prototype.hasOwnProperty.call(DEFAULTS, key)) throw new Error('Chức năng không khai báo: ' + key);
    return flags[key] === true;
}

module.exports = { FILE, DEFAULTS, flags, enabled };
