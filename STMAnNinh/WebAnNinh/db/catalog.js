// Danh mục dùng ở web: người dùng đăng nhập, xe cần chú ý, đối tượng khuôn mặt. Chỉ đọc.
// Cột trả về dùng tên cũ (alias) để các route/EJS giữ nguyên cách đọc.
const db = require('./index');

// Tài khoản đăng nhập (dùng chung login/password với phần mềm C#): login là chữ thường, password là chuỗi băm PBKDF2 (xem models/user.js)
async function listUsers() {
    return db.query('select id as "ID", name as "Name" from tbl_users where coalesce(is_active, true) order by id');
}

async function findUserByLogin(login) {
    var rows = await db.query(
        'select id as "ID", name as "Name", password as "PasswordHash" from tbl_users ' +
        'where login = $1 and coalesce(is_active, true) limit 1', [login]);
    return rows.length ? rows[0] : null;
}

// Quyền của người dùng theo vai trò (tbl_user_roles -> tbl_role_permissions -> tbl_permissions). userId = null: tất cả.
async function listUserPermissions(userId) {
    return db.query(
        'select distinct ur.user_id as "UserID", p.code as "Code" from tbl_user_roles ur ' +
        'join tbl_role_permissions rp on rp.role_id = ur.role_id join tbl_permissions p on p.id = rp.permission_id ' +
        'where $1::int is null or ur.user_id = $1::int', [userId === undefined ? null : userId]);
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

module.exports = { listUsers, findUserByLogin, listUserPermissions, listVehicles, listEmployees, listCameras };
