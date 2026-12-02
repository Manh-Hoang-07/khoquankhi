// Phân quyền của web, dùng đúng bộ quyền của phần mềm C# (tbl_permissions.code, gán qua vai trò).
// Mỗi chức năng cần MỘT trong các quyền liệt kê.
const CHUC_NANG = {
    bienSo:    ['event_report.view'],                      // báo cáo biển số
    khuonMat:  ['event_report.view'],                      // báo cáo khuôn mặt
    anNinh:    ['event_report.view', 'log_report.view'],   // báo cáo an ninh
    doiChieu:  ['match_report.view'],                      // thông tin đối tượng trùng khớp, danh sách đối tượng, tìm theo ảnh
    suaBienSo: ['event_report.update']                     // sửa biển số
};
const THONG_BAO = 'Tài khoản của bạn không có quyền dùng chức năng này.';

function duocDung(user, chucNang) {
    var can = CHUC_NANG[chucNang];
    if (!can) throw new Error('Chức năng không khai báo: ' + chucNang);
    return !!user && can.some(function (q) { return user.Quyen.indexOf(q) !== -1; });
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
        if (req.xhr) return res.status(403).send(THONG_BAO);
        res.status(403).render('khongcoquyen', { thongBao: THONG_BAO });
    };
}

module.exports = { CHUC_NANG, duocDung, bangQuyen, yeuCau };
