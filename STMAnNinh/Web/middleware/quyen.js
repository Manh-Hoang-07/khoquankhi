// Phân quyền của web, dùng đúng bộ quyền của phần mềm C# (tbl_permissions.code, gán qua vai trò).
// Mỗi chức năng cần MỘT trong các quyền liệt kê, và chức năng đó phải đang bật trong features.json (xem features.js).
const features = require('../features');
const { ENABLED_AI_TYPES } = require('../db/events');

const CHUC_NANG = {
    bienSo:    ['event_report.view'],                      // báo cáo biển số
    khuonMat:  ['event_report.view'],                      // báo cáo khuôn mặt
    anNinh:    ['event_report.view'],                      // báo cáo an ninh
    nguoi:     ['event_report.view'],                      // báo cáo người (PAR) — ES tblpar_yyyy_MM
    doiChieu:  ['match_report.view'],                      // thông tin đối tượng trùng khớp, danh sách đối tượng, tìm theo ảnh
    suaBienSo: ['event_report.update'],                    // sửa biển số
    statistics: ['statistics_report.view', 'event_report.view']  // trang thống kê (CSDL cũ chưa có quyền statistics_report.view)
};

// Chức năng có đang bật trên hệ thống không (không phụ thuộc tài khoản). Không liệt kê = luôn bật.
const BAT = {
    bienSo:    features.enabled('LicensePlate'),
    suaBienSo: features.enabled('LicensePlate'),
    khuonMat:  features.enabled('FaceRecognition'),
    anNinh:    ENABLED_AI_TYPES.length > 0,
    nguoi:     features.enabled('PersonDetection'),
    // không có loại nào bật thì thống kê không có gì để xem (như phần mềm: ReportSource.AnyEnabled)
    statistics: features.enabled('LicensePlate') || features.enabled('FaceRecognition') || ENABLED_AI_TYPES.length > 0
};

const THONG_BAO = 'Tài khoản của bạn không có quyền dùng chức năng này.';
const CHUA_BAT = 'Chức năng này chưa được bật trên hệ thống.';

function dangBat(chucNang) {
    return !Object.prototype.hasOwnProperty.call(BAT, chucNang) || BAT[chucNang];
}

function coQuyen(user, chucNang) {
    var can = CHUC_NANG[chucNang];
    if (!can) throw new Error('Chức năng không khai báo: ' + chucNang);
    return !!user && can.some(function (q) { return user.Quyen.indexOf(q) !== -1; });
}

// có quyền VÀ chức năng đang bật
function duocDung(user, chucNang) {
    return coQuyen(user, chucNang) && dangBat(chucNang);
}

// { bienSo: true/false, ... } cho views
function bangQuyen(user) {
    var kq = {};
    Object.keys(CHUC_NANG).forEach(function (k) { kq[k] = duocDung(user, k); });
    return kq;
}

// đặt SAU isLoggedIn / isLoggedInApi
function yeuCau(chucNang) {
    if (!CHUC_NANG[chucNang]) throw new Error('Chức năng không khai báo: ' + chucNang);
    return function (req, res, next) {
        if (duocDung(req.user, chucNang)) return next();
        var thongBao = dangBat(chucNang) ? THONG_BAO : CHUA_BAT;
        if (req.xhr) return res.status(403).send(thongBao);
        res.status(403).render('khongcoquyen', { thongBao: thongBao });
    };
}

module.exports = { CHUC_NANG, dangBat, duocDung, bangQuyen, yeuCau };
