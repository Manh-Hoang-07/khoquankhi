// Trang báo cáo nhận điều kiện tìm và số trang trên URL (GET ?datefrom=...&page=2): đổi thành đúng lời gọi POST sẵn có,
// nên mở lại, gửi link, F5, nút Back đều ra cùng kết quả. Tham số vắng mặt lấy giá trị mặc định dưới đây.
const moment = require('moment');

const DEFAULTS = {
    '/anninh':   { sldiemgiamsat: '-1', slloaibaocao: '5' },
    '/bienso':   { sldiemgiamsat: '', slhienthi: '4', slloaixe: '0', slmauxe: '0', slmaubien: '0', bienso2: '', biensocanhbao: '' },
    '/khuonmat': { sldiemgiamsat: '-1', slhienthi: 'Tất cả', txtIDDoiTuongKM: '', txtDacTinhKM: '', fileAnhKMTimKiem: '', rangenguongfacesearch: '5' }
};

module.exports = function reportQuery(req, res, next) {
    var path = req.path.toLowerCase().replace(/(.)\/+$/, '$1');
    if (req.method !== 'GET' || !Object.prototype.hasOwnProperty.call(DEFAULTS, path)) return next();
    var bare = req.query.datefrom === undefined && req.query.page === undefined;
    // Biển số: mở trang lần đầu cũng lọc như nút Tìm kiếm (giống báo cáo trên phần mềm khai thác: hôm nay,
    // đúng định dạng, bỏ xóa tạm). Chưa đăng nhập thì giữ GET để isLoggedIn nhớ đường quay lại.
    if (bare && !(path === '/bienso' && req.isAuthenticated && req.isAuthenticated())) return next();
    var today = moment().format('YYYY-MM-DD');
    var body = Object.assign({ datefrom: today, timefrom: '00:00:00', dateto: today, timeto: '23:59:59', page: '1' }, DEFAULTS[path]);
    // chỉ nhận chuỗi đơn (bỏ tham số lặp hoặc dạng đối tượng)
    Object.keys(req.query).forEach(function (k) { if (typeof req.query[k] === 'string') body[k] = req.query[k]; });
    req.body = body;
    req.method = 'POST';
    next();
};
