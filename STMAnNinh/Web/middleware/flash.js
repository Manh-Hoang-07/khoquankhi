// Thông báo một lần, lưu trong phiên (thay cho gói connect-flash cũ, vốn gây cảnh báo DEP0044 trên Node mới).
//   req.flash(loai, noiDung): thêm thông báo (passport failureFlash cũng gọi kiểu này)
//   req.flash(loai):          lấy ra danh sách thông báo của loại đó rồi xóa
module.exports = function flash() {
    return function (req, res, next) {
        req.flash = function (type, message) {
            if (!req.session) throw new Error('req.flash cần express-session');
            var all = req.session.flash || {};
            if (message !== undefined) {
                (all[type] = all[type] || []).push(message);
                req.session.flash = all;
                return all[type].length;
            }
            var list = all[type] || [];
            if (all[type]) delete all[type];   // chỉ ghi vào phiên khi thật sự có thông báo
            return list;
        };
        next();
    };
};
