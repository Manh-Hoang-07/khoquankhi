// Tài khoản đăng nhập web: dùng CHUNG login/password với phần mềm C# (tbl_users.login, tbl_users.password).
//  - login: tên đăng nhập dạng chữ thường (vd. admin).
//  - password: chuỗi băm PBKDF2-SHA256 "pbkdf2$sha256$<lặp>$<muối b64>$<băm b64>" (cùng định dạng PasswordHasher của phần mềm C#).
//    Phần mềm C# là nơi tạo tài khoản; web chỉ đọc, trừ việc người dùng tự đổi mật khẩu. Dữ liệu cũ (login/mật khẩu mã hóa) do phần mềm C# tự chuyển khi khởi động.
const crypto = require("crypto");
const catalog = require("../db/catalog");

const PREFIX = "pbkdf2$";

function pbkdf2(password, salt, iterations, length) {
	return new Promise(function (resolve, reject) {
		crypto.pbkdf2(password, salt, iterations, length, "sha256", function (err, key) { err ? reject(err) : resolve(key); });
	});
}

// Băm mật khẩu (cùng định dạng phần mềm C#, nên mật khẩu đổi trên web dùng được ở phần mềm)
async function HashPassword(password) {
	var salt = crypto.randomBytes(16), iterations = 210000;
	var key = await pbkdf2(password, salt, iterations, 32);
	return PREFIX + "sha256$" + iterations + "$" + salt.toString("base64") + "$" + key.toString("base64");
}

async function VerifyPassword(password, stored) {
	if (!stored) return false;
	if (stored.indexOf(PREFIX) !== 0) return false;   // chưa được phần mềm C# chuyển sang băm
	var p = stored.split("$");   // pbkdf2, sha256, lặp, muối, băm
	if (p.length !== 5 || p[1] !== "sha256") return false;
	var iterations = parseInt(p[2], 10);
	if (!(iterations > 0)) return false;
	var expected = Buffer.from(p[4], "base64");
	var actual = await pbkdf2(password, Buffer.from(p[3], "base64"), iterations, expected.length);
	return expected.length > 0 && crypto.timingSafeEqual(expected, actual);
}

// Người dùng đang hoạt động theo ID, để passport nạp lại phiên (đồng bộ). Nạp lúc khởi động và bổ sung khi đăng nhập.
var users = new Map();

// Nạp tài khoản đang hoạt động kèm quyền. Gọi lúc khởi động và định kỳ, nên đổi quyền / khóa tài khoản ở phần mềm C# có hiệu lực trên web.
var LoadUsers = async function (imLang)
{
	try {
		var rows = await catalog.listUsers();
		var quyen = await catalog.listUserPermissions(null);
		var m = new Map();
		for (var i = 0; i < rows.length; i++) m.set(rows[i].ID, { ID: rows[i].ID, UserName: rows[i].Name, Quyen: [] });
		for (var j = 0; j < quyen.length; j++) {
			var u = m.get(quyen[j].UserID);
			if (u) u.Quyen.push(quyen[j].Code);
		}
		users = m;
		if (!imLang) console.log("Tài khoản đăng nhập: " + users.size);
	}
	catch (err) {
		console.log("Không nạp được tài khoản đăng nhập: " + err.message);
	}
}

// Đăng nhập: tìm theo login đã mã hóa rồi kiểm tra mật khẩu; trả về người dùng hoặc null.
var Authenticate = async function (login, password)
{
	if (typeof login !== "string" || typeof password !== "string" || login === "" || password === "") return null;
	var row = await catalog.findUserByLogin(login);
	if (!row || !(await VerifyPassword(password, row.PasswordHash))) return null;
	var quyen = await catalog.listUserPermissions(row.ID);
	var u = { ID: row.ID, UserName: row.Name, Quyen: quyen.map(function (q) { return q.Code; }) };
	users.set(u.ID, u);
	return u;
}

var CheckUser = Authenticate;

let GetUserByID = function (id) {
	return users.get(id) || null;
};

module.exports = {
  LoadUsers,
  CheckUser,
  Authenticate,
  GetUserByID,
  HashPassword,
  VerifyPassword
};
