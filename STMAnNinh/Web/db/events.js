// Báo cáo sự kiện (chỉ đọc).
//  - Cảnh báo AI: mọi loại nằm chung trong tbl_events (partition tháng theo event_time), phân biệt bằng event_type.
//  - Khuôn mặt: tbl_face_events.
// Trình duyệt chỉ gửi MÃ LOẠI (vungcam, damdong...) và id; tên bảng/cột do mã này chọn từ danh sách cố định (không nhận tên bảng từ client).
// Mọi giá trị đi qua tham số $n. Khoảng thời gian truy vấn trực tiếp trên bảng cha (PostgreSQL tự chọn partition), không còn "mỗi tháng một bảng".
const db = require('./index');
const features = require('../features');

// mã loại (cột event_type, khớp tbl_event_types); feature: khóa bật/tắt trong features.json
const AI_TYPES = {
    khoichay: { code: 1, name: 'Khói cháy',         feature: 'fireSmoke' },
    damdong:  { code: 2, name: 'Đám đông',          feature: 'crowd' },
    vungcam:  { code: 3, name: 'Xâm nhập vùng cấm', feature: 'restrictedArea' },
    danhnhau: { code: 4, name: 'Đánh nhau',         feature: 'fight' },
    nga:      { code: 5, name: 'Ngã',               feature: 'fall' },
    vukhi:    { code: 6, name: 'Vũ khí',            feature: 'weapon' },
    camche:   { code: 7, name: 'Camera bị che',     feature: 'cameraTamper' }
};

// ô chọn "loại báo cáo" trên giao diện an ninh (slloaibaocao) -> mã loại
const REPORT_INDEX = { '0': 'vungcam', '1': 'danhnhau', '2': 'damdong', '3': 'vukhi', '4': 'nga', '5': 'khoichay', '6': 'camche' };

// Các loại cảnh báo AI đang bật trong features.json, theo thứ tự mã: [{ key, code, name, reportIndex }]
const ENABLED_AI_TYPES = Object.freeze(Object.keys(AI_TYPES)
    .filter(function (k) { return features.enabled(AI_TYPES[k].feature); })
    .map(function (k) {
        var t = AI_TYPES[k];
        var index = Object.keys(REPORT_INDEX).filter(function (i) { return REPORT_INDEX[i] === k; })[0];
        return Object.freeze({ key: k, code: t.code, name: t.name, reportIndex: index });
    })
    .sort(function (a, b) { return a.code - b.code; }));

function aiTypeEnabled(key) {
    return ENABLED_AI_TYPES.some(function (t) { return t.key === key; });
}

function aiType(key) {
    // chỉ khóa riêng của AI_TYPES (không nhận '__proto__', 'constructor'... từ trình duyệt)
    if (typeof key !== 'string' || !Object.prototype.hasOwnProperty.call(AI_TYPES, key)) throw new Error('Loại sự kiện không hợp lệ');
    return AI_TYPES[key];
}

// chỉ số ô chọn loại báo cáo -> mã loại; không hợp lệ thì undefined
function typeKeyOfReportIndex(i) {
    i = String(i);
    return Object.prototype.hasOwnProperty.call(REPORT_INDEX, i) ? REPORT_INDEX[i] : undefined;
}

const AI_SELECT =
    'id as "ID", event_time as "EventDateTime", camera_index as "indexCamera", point_code as "PointCode", original_image_file as "FileAnhGoc", ' +
    'image_file as "FileAnh", alert_content as "NoiDungCanhBao", processing_ip as "IPMayXuLy", camera_name as "ViTri", ' +
    'alert_coordinates as "ToaDoCanhBao", review_status as "TrangThaiKiemDuyet", latitude as "ViDo", longitude as "KinhDo"';

// Số nguyên nghiêm ngặt: chỉ nhận số nguyên hoặc chuỗi toàn chữ số (không nhận '1; drop...' như parseInt)
function toInt(v, def) {
    if (typeof v === 'number' && Number.isSafeInteger(v)) return v;
    if (typeof v === 'string' && /^\s*-?\d{1,15}\s*$/.test(v)) return parseInt(v, 10);
    return def;
}

// ---------------- cảnh báo AI ----------------
// opts: { cameraIndex }, page bắt đầu từ 1. Trả { total, rows } (mới nhất trước).
async function searchAi(typeKey, from, to, opts, page, pageSize) {
    var t = aiType(typeKey);
    var p = [t.code, from, to];
    var where = 'event_type = $1 and coalesce(is_confirmed_delete, false) = false and event_time >= $2::timestamp and event_time <= $3::timestamp';
    if (opts && opts.cameraIndex !== undefined && opts.cameraIndex !== null && opts.cameraIndex !== '' && toInt(opts.cameraIndex, null) !== -1) {
        var cam = toInt(opts.cameraIndex, null);
        if (cam !== null) { p.push(cam); where += ' and camera_index = $' + p.length; }
    }
    var total = (await db.query('select count(*) as n from tbl_events where ' + where, p))[0].n;
    pageSize = Math.max(1, toInt(pageSize, 36));
    page = Math.max(1, toInt(page, 1));
    var rows = await db.query(
        'select ' + AI_SELECT + ' from tbl_events where ' + where + ' order by id desc limit ' + pageSize + ' offset ' + ((page - 1) * pageSize), p);
    return { total: total, rows: rows };
}

// ---------------- khuôn mặt ----------------
const FACE_SELECT =
    'id as "ID", event_time as "EventDateTime", processing_ip as "IPMayXuLy", camera_name as "TenCam", employee_name as "TenNhanVien", ' +
    'is_match_success as "IsDoiChieuThanhCong", original_image_file as "FileAnhGoc", image_file as "FileAnh", lane_location as "LaneLocation"';

// Đặc tính khuôn mặt (ô txtDacTinhKM): chuỗi mô tả -> điều kiện. Giá trị cố định, không lấy từ người dùng.
function faceTraitConditions(txt, p) {
    var c = [];
    function add(sql, val) { p.push(val); c.push(sql.replace('?', '$' + p.length)); }
    txt = txt || '';
    if (txt.includes('Nam')) add('gender = ?', 'M'); else if (txt.includes('Nữ')) add('gender = ?', 'F');

    var ages = [['tuổi: 0-2', null, 2], ['tuổi: 3-9', 3, 9], ['tuổi: 10-19', 10, 19], ['tuổi: 20-29', 20, 29], ['tuổi: 30-39', 30, 39],
                ['tuổi: 40-49', 40, 49], ['tuổi: 50-59', 50, 59], ['tuổi: 60-69', 60, 69], ['tuổi: 70-', 70, null]];
    for (var i = 0; i < ages.length; i++) {
        if (txt.includes(ages[i][0])) {
            if (ages[i][1] !== null) add('age >= ?', ages[i][1]);
            if (ages[i][2] !== null) add('age <= ?', ages[i][2]);
            break;
        }
    }
    if (txt.includes('Vui')) add('emotion_text = ?', 'vui');
    else if (txt.includes('Buồn')) add('emotion_text = ?', 'buon');
    else if (txt.includes('Tức giận')) add('emotion_text = ?', 'tuc_gian');
    else if (txt.includes('Ngạc nhiên')) add('emotion_text = ?', 'ngac_nhien');

    if (txt.includes('Có khẩu trang')) add('mask = ?', 'khau_trang');
    else if (txt.includes('Không khẩu trang')) add('mask = ?', '');

    if (txt.includes('Có râu ria')) add('beard = ?', 'rau');
    else if (txt.includes('Không râu ria')) add('beard = ?', '');

    if (txt.includes('Kính trắng')) add('glasses = ?', 'kinh');
    else if (txt.includes('Kính râm')) add('glasses = ?', 'kinh_ram');
    else if (txt.includes('Có kính')) { p.push('kinh'); p.push('kinh_ram'); c.push('(glasses = $' + (p.length - 1) + ' or glasses = $' + p.length + ')'); }
    else if (txt.includes('Không kính')) add('glasses = ?', '');
    return c;
}

// opts: { cameraId, match: 'Cảnh báo'|'Không cảnh báo'|'', traits: chuỗi, employeeRef: 'ID-123' }
async function searchFace(from, to, opts, page, pageSize) {
    opts = opts || {};
    var p = [from, to];
    var where = ['coalesce(is_temp_deleted, false) = false', 'event_time >= $1::timestamp', 'event_time <= $2::timestamp'];
    var cam = toInt(opts.cameraId, null);
    if (cam !== null && cam !== -1) { p.push(cam); where.push('camera_id = $' + p.length); }
    if (opts.match === 'Cảnh báo') where.push('is_match_success = true');
    else if (opts.match === 'Không cảnh báo') where.push('coalesce(is_match_success, false) = false');
    where = where.concat(faceTraitConditions(opts.traits, p));
    var ref = opts.employeeRef || '';
    var idx = ref.indexOf('ID-');
    if (idx > -1) {
        var emp = toInt(ref.substring(idx + 3), null);
        if (emp !== null) { p.push(emp); where.push('is_match_success = true and employee_id = $' + p.length); }
    }
    var w = where.join(' and ');
    var total = (await db.query('select count(*) as n from tbl_face_events where ' + w, p))[0].n;
    pageSize = Math.max(1, toInt(pageSize, 36));
    page = Math.max(1, toInt(page, 1));
    var rows = await db.query('select ' + FACE_SELECT + ' from tbl_face_events where ' + w + ' order by id desc limit ' + pageSize + ' offset ' + ((page - 1) * pageSize), p);
    return { total: total, rows: rows };
}

// Chi tiết một sự kiện khuôn mặt, theo id hoặc (nhánh tìm theo ảnh) theo tên file ảnh. isMatch: lấy thêm thông tin đối tượng trùng khớp.
async function faceDetail(ref, isMatch) {
    var cols = 'detail_json as "ChiTietJson", gender as "GioiTinh", age as "Tuoi", emotion_text as "CamXuc", mask as "KhauTrang", ' +
               'glasses as "DeoKinh", beard as "RauRia", display_match_score as "DiemDoiChieuHienThi", match_trackbar_threshold as "NguongChonTrackbarDoiChieu", event_time as "EventDateTime", camera_name as "TenCam", camera_index as "indexCamera", original_image_file as "FileAnhGoc", processing_ip as "IPMayXuLy", latitude as "ViDo", longitude as "KinhDo"';
    if (isMatch) {
        cols += ', employee_name as "TenNhanVien", birth_year as "NamSinh", alias as "BietDanh", case_name as "VuViec", ' +
                'alert_unit as "DonViCanCanhBao", matched_image_file as "FileAnhTrungKhop"';
    }
    var rows;
    if (ref.imageFile !== undefined) {
        rows = await db.query('select ' + cols + ' from tbl_face_events where image_file = $1 order by id desc limit 1', [String(ref.imageFile)]);
    } else {
        var id = toInt(ref.id, null);
        if (id === null) return null;
        rows = await db.query('select ' + cols + ' from tbl_face_events where id = $1 limit 1', [id]);
    }
    return rows.length ? rows[0] : null;
}

module.exports = { toInt, AI_TYPES, REPORT_INDEX, ENABLED_AI_TYPES, aiTypeEnabled, typeKeyOfReportIndex, aiType, searchAi, searchFace, faceDetail };
