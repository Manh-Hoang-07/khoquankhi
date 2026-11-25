// Danh mục dùng ở web: người dùng đăng nhập, xe cần chú ý, đối tượng khuôn mặt. Chỉ đọc.
// Cột trả về dùng tên cũ (alias) để các route/EJS giữ nguyên cách đọc.
const db = require('./index');

// Tài khoản đăng nhập web: web_login / web_password_hash do phần mềm C# ghi (đã mã hóa AES, giải mã ở models/user.js)
async function listWebUsers() {
    return db.query(
        'select id as "ID", name as "Name", web_login as "LoginWeb", web_password_hash as "PasswordWeb" ' +
        'from tbl_users ' +
        "where coalesce(is_active, true) and coalesce(web_login, '') <> '' and coalesce(web_password_hash, '') <> '' " +
        'order by id');
}

// Xe cần chú ý (tbl_vehicles, status = 0)
async function listVehicles() {
    return db.query(
        'select id as "ID", plate_number as "PlateNumber", owner_name as "OwnerName", wanted_unit as "DonViTruyTim", ' +
        'description as "Description", owner_address as "OwnerAddress" ' +
        'from tbl_vehicles where status = 0 order by plate_number');
}

// Đối tượng khuôn mặt (tbl_employees)
async function listEmployees() {
    return db.query(
        'select id as "ID", full_name as "HoTen", main_face_image_file as "FileAnhKhuonMatChinh", birth_year as "NamSinh", ' +
        'alias as "BietDanh", case_name as "VuViec", alert_unit as "DonViCanCanhBao" ' +
        'from tbl_employees order by full_name');
}

// Camera đã khai báo ở phần mềm Avigilon (tbl_cameras, theo từng máy). Số camera (camera_no) chính là camera_index lưu trong sự kiện.
// Nhiều máy cùng số camera thì lấy máy nhỏ nhất.
async function listCameras() {
    return db.query(
        "select distinct on (camera_no) camera_no as \"MaSoDiemGS\", coalesce(nullif(trim(name), ''), 'Camera') as \"Ten\", enable as \"Enable\" " +
        'from tbl_cameras order by camera_no, machine_id');
}

module.exports = { listWebUsers, listVehicles, listEmployees, listCameras };
