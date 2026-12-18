// Mô tả API của web (OpenAPI 3) để hiện ở /api-docs. Thêm hoặc sửa route thì cập nhật file này.
// Hầu hết route trả về trang HTML (trình duyệt dùng); các route trả JSON/ảnh được ghi rõ.
const dateTimeFilter = {
    datefrom: { type: 'string', example: '2026-12-01', description: 'Từ ngày (YYYY-MM-DD)' },
    dateto: { type: 'string', example: '2026-12-18', description: 'Đến ngày (YYYY-MM-DD)' },
    timefrom: { type: 'string', example: '00:00:00' },
    timeto: { type: 'string', example: '23:59:59' },
    sldiemgiamsat: { type: 'string', example: '0', description: 'Mã điểm giám sát, 0 = tất cả' },
    page: { type: 'integer', example: 1, description: 'Trang kết quả' }
};

const form = function (properties, required) {
    return { required: true, content: { 'application/x-www-form-urlencoded': { schema: { type: 'object', required: required || [], properties: properties } } } };
};
const json = function (properties, required) {
    return { required: true, content: { 'application/json': { schema: { type: 'object', required: required || [], properties: properties } } } };
};
const html = { 200: { description: 'Trang HTML', content: { 'text/html': {} } }, 302: { description: 'Chưa đăng nhập: chuyển về /login' }, 403: { description: 'Tài khoản không có quyền' } };

module.exports = {
    openapi: '3.0.3',
    info: {
        title: 'CMS-AIS Web API',
        version: '1.0.0',
        description: 'Các đường dẫn của WebAnNinh. Trang này công khai. Muốn gọi thử các route cần đăng nhập: gọi POST /login trước (trình duyệt giữ cookie phiên cho các lần gọi sau). Quyền từng chức năng theo vai trò của tài khoản.'
    },
    tags: [
        { name: 'Tài khoản' }, { name: 'Báo cáo an ninh' }, { name: 'Báo cáo biển số' },
        { name: 'Báo cáo khuôn mặt' }, { name: 'Thống kê' }, { name: 'Ảnh và video' }
    ],
    paths: {
        '/login': {
            post: {
                tags: ['Tài khoản'], summary: 'Đăng nhập (tạo phiên)',
                requestBody: form({ username: { type: 'string' }, password: { type: 'string', format: 'password' }, rememberme: { type: 'string', description: 'Có giá trị thì nhớ 30 ngày' } }, ['username', 'password']),
                responses: { 302: { description: 'Thành công: chuyển về trang trước đó hoặc /index. Sai: về /login' } }
            }
        },
        '/logout': { get: { tags: ['Tài khoản'], summary: 'Đăng xuất', responses: { 302: { description: 'Chuyển về /login' } } } },
        '/checkuser': {
            post: {
                tags: ['Tài khoản'], summary: 'Lấy token JWT (hạn 24 giờ)',
                requestBody: json({ login: { type: 'string' }, password: { type: 'string', format: 'password' } }, ['login', 'password']),
                responses: { 200: { description: '{ success, message, token }', content: { 'application/json': { schema: { type: 'object', properties: { success: { type: 'boolean' }, message: { type: 'string' }, token: { type: 'string' } } } } } } }
            }
        },
        '/account/password': {
            post: {
                tags: ['Tài khoản'], summary: 'Đổi mật khẩu của tài khoản đang đăng nhập',
                description: 'Chỉ nhận JSON. Mật khẩu mới 6 đến 128 ký tự, khác mật khẩu cũ.',
                requestBody: json({ currentPassword: { type: 'string', format: 'password' }, newPassword: { type: 'string', format: 'password' } }, ['currentPassword', 'newPassword']),
                responses: { 200: { description: '{ message }' }, 400: { description: '{ message } lý do không đổi được' }, 401: { description: 'Chưa đăng nhập' } }
            }
        },
        '/anninh': {
            get: { tags: ['Báo cáo an ninh'], summary: 'Báo cáo an ninh hôm nay', description: 'Quyền event_report.view.', responses: html },
            post: { tags: ['Báo cáo an ninh'], summary: 'Tìm báo cáo an ninh', description: 'Quyền event_report.view.', requestBody: form(Object.assign({ slloaibaocao: { type: 'string', description: 'Loại cảnh báo (chỉ số loại bật trong features.json)' } }, dateTimeFilter)), responses: html }
        },
        '/bienso': {
            get: { tags: ['Báo cáo biển số'], summary: 'Báo cáo biển số hôm nay', description: 'Quyền event_report.view, cần bật LicensePlate.', responses: html },
            post: {
                tags: ['Báo cáo biển số'], summary: 'Tìm báo cáo biển số', description: 'Quyền event_report.view, cần bật LicensePlate.',
                requestBody: form(Object.assign({
                    slhienthi: { type: 'string', description: 'Kiểu hiển thị' }, slxetinh: { type: 'string', description: 'Xe tỉnh' },
                    slloaixe: { type: 'string' }, slmauxe: { type: 'string' }, slmaubien: { type: 'string' },
                    bienso2: { type: 'string', description: 'Biển số cần tìm' }, biensocanhbao: { type: 'string' }
                }, dateTimeFilter)), responses: html
            }
        },
        '/veTrenAnhBienSo': {
            post: {
                tags: ['Báo cáo biển số'], summary: 'Chi tiết một sự kiện biển số (JSON)', description: 'Quyền event_report.view. Tên bảng phải dạng tbleventbs_YYYY_MM.',
                requestBody: form({ tenbangsql: { type: 'string', example: 'tbleventbs_2026_12' }, idevent: { type: 'string' }, ngaygio: { type: 'string' }, isDoiChieuThanhCong: { type: 'string' } }, ['tenbangsql', 'idevent']),
                responses: { 200: { description: 'JSON thông tin sự kiện' }, 401: { description: 'Chưa đăng nhập' } }
            }
        },
        '/suabienso': {
            post: {
                tags: ['Báo cáo biển số'], summary: 'Sửa biển số của một sự kiện', description: 'Quyền event_report.update.',
                requestBody: form({ tenbangsql: { type: 'string' }, idevent: { type: 'string' }, biensomoi: { type: 'string', description: 'Biển số mới' } }, ['tenbangsql', 'idevent', 'biensomoi']),
                responses: { 200: { description: 'Đã sửa' }, 401: { description: 'Chưa đăng nhập' } }
            }
        },
        '/khuonmat': {
            get: { tags: ['Báo cáo khuôn mặt'], summary: 'Báo cáo khuôn mặt hôm nay', description: 'Quyền event_report.view, cần bật FaceRecognition.', responses: html },
            post: {
                tags: ['Báo cáo khuôn mặt'], summary: 'Tìm báo cáo khuôn mặt (hoặc tìm theo ảnh)', description: 'Có fileAnhKMTimKiem hoặc isFaceSearch=1 thì đối chiếu theo ảnh, cần quyền match_report.view.',
                requestBody: form(Object.assign({ slhienthi: { type: 'string' }, fileAnhKMTimKiem: { type: 'string', description: 'Ảnh tìm kiếm (base64)' }, isFaceSearch: { type: 'string', example: '1' } }, dateTimeFilter)), responses: html
            }
        },
        '/veTrenAnhKhuonMat': {
            post: {
                tags: ['Báo cáo khuôn mặt'], summary: 'Chi tiết một sự kiện khuôn mặt (JSON)',
                requestBody: form({ vehicleImagePath: { type: 'string', description: 'Đường dẫn ảnh' }, ngaygio: { type: 'string' }, isDoiChieuThanhCong: { type: 'string', example: 'true' }, isFaceSearch: { type: 'string' } }, ['vehicleImagePath']),
                responses: { 200: { description: 'JSON thông tin sự kiện' }, 401: { description: 'Chưa đăng nhập' } }
            }
        },
        '/detectfacesearch': {
            post: {
                tags: ['Báo cáo khuôn mặt'], summary: 'Nhận diện khuôn mặt từ ảnh tải lên', description: 'Quyền match_report.view.',
                requestBody: form({ fileanhfacesearch: { type: 'string', description: 'Ảnh (base64)' } }, ['fileanhfacesearch']),
                responses: { 200: { description: 'Kết quả nhận diện' }, 401: { description: 'Chưa đăng nhập' } }
            }
        },
        '/statistics': {
            get: {
                tags: ['Thống kê'], summary: 'Trang thống kê', description: 'Quyền statistics_report.view hoặc event_report.view.',
                parameters: [
                    { name: 'datefrom', in: 'query', schema: { type: 'string', example: '2026-11-19' } },
                    { name: 'dateto', in: 'query', schema: { type: 'string', example: '2026-12-18' } },
                    { name: 'camera', in: 'query', schema: { type: 'integer', example: -1 }, description: '-1 = tất cả' },
                    { name: 'group', in: 'query', schema: { type: 'string' }, description: 'Nhóm theo (ngày, tuần...)' }
                ],
                responses: html
            }
        },
        '/remote-media/{host}/{sign}/{file}': {
            get: {
                tags: ['Ảnh và video'], summary: 'Tải hộ ảnh hoặc mp4 từ máy xử lý',
                description: 'Đường dẫn có chữ ký do web tạo ra trong trang báo cáo, không tự dựng được.',
                parameters: [
                    { name: 'host', in: 'path', required: true, schema: { type: 'string' } },
                    { name: 'sign', in: 'path', required: true, schema: { type: 'string' } },
                    { name: 'file', in: 'path', required: true, schema: { type: 'string' } }
                ],
                responses: { 200: { description: 'Nội dung ảnh hoặc video' }, 404: { description: 'Chữ ký sai hoặc file không hợp lệ' } }
            }
        },
        '/vms-video/{host}/{sign}/{location}': {
            get: {
                tags: ['Ảnh và video'], summary: 'Video VMS của một camera',
                description: 'Đường dẫn có chữ ký do web tạo ra trong trang báo cáo. Đoạn video tối đa 120 giây.',
                parameters: [
                    { name: 'host', in: 'path', required: true, schema: { type: 'string' } },
                    { name: 'sign', in: 'path', required: true, schema: { type: 'string' } },
                    { name: 'location', in: 'path', required: true, schema: { type: 'string' }, description: 'Vị trí camera, mã hóa base64url' },
                    { name: 'from', in: 'query', schema: { type: 'integer' }, description: 'Giây bắt đầu' },
                    { name: 'to', in: 'query', schema: { type: 'integer' }, description: 'Giây kết thúc' }
                ],
                responses: { 200: { description: 'Video' }, 404: { description: 'Chữ ký sai hoặc VMS chưa bật' } }
            }
        }
    }
};
