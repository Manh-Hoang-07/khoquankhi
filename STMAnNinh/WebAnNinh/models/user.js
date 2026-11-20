// Tài khoản đăng nhập web, lấy từ tbl_users (cột web_login / web_password_hash do phần mềm C# ghi, mã hóa AES).
// Danh sách được nạp lại định kỳ và khi đăng nhập không khớp, để tài khoản mới tạo ở phần mềm C# vào được mà không phải khởi động lại web.
const crypto = require("crypto");
const catalog = require("../db/catalog");

var users = [];
var lastLoad = 0;
const RELOAD_MS = 60 * 1000;

var LoadUsers = async function ()
{
	try {
		var rows = await catalog.listWebUsers();
		var list = [];
		for (var i = 0; i < rows.length; i++) {
			var login, password;
			try {
				login = Decrypt(rows[i].LoginWeb);
				password = Decrypt(rows[i].PasswordWeb);
			} catch (e) {
				console.log("Bỏ qua tài khoản web id " + rows[i].ID + ": không giải mã được (" + e.message + ")");
				continue;
			}
			list.push({ ID: rows[i].ID, UserName: rows[i].Name, LoginWeb: login, PasswordWeb: password });
		}
		users = list;
		lastLoad = Date.now();
		console.log("Tài khoản web: " + users.length);
	}
	catch (err) {
		console.log("Không nạp được tài khoản web: " + err.message);
	}
}

function Find(login, password)
{
	for (var i = 0; i < users.length; i++) {
		if (users[i].LoginWeb == login && users[i].PasswordWeb == password)
			return users[i];
	}
	return null;
}

// Đồng bộ (passport gọi đồng bộ): dùng danh sách đang có; nếu đã quá hạn hoặc không khớp thì nạp lại nền để lần sau đúng.
var CheckUser = function (login, password)
{
	return Find(login, password) != null;
}
var GetUser = function (login, password)
{
	var u = Find(login, password);
	if (u == null || Date.now() - lastLoad > RELOAD_MS) LoadUsers();
	return u;
}
// Đăng nhập: không khớp thì nạp lại danh sách từ DB (tối đa 1 lần / 5 giây, tránh bị đăng nhập sai liên tục làm quá tải DB) rồi thử lại
var lastRetry = 0;
var Authenticate = async function (login, password)
{
	var u = Find(login, password);
	if (u == null && Date.now() - lastRetry > 5000) {
		lastRetry = Date.now();
		await LoadUsers();
		u = Find(login, password);
	}
	return u;
}
let GetUserByID = function (id) {
	for (var i = 0; i < users.length; i++) {
		if (users[i].ID === id)
			return users[i];
	}
	return null;
};

// Mã hóa/giải mã khớp NodeJSWebEncrypt của phần mềm C# (AES-256-CBC, cùng khóa/IV)
function Encrypt(toEncrypt)
{
	var key = process.env.WEB_AES_KEY;   // khóa/IV lấy từ môi trường, phải giống phần mềm C# (config.js)
	var iv = process.env.WEB_AES_IV;
	var cipher = crypto.createCipheriv('aes256', key, iv)
	var crypted = cipher.update(toEncrypt, 'utf8', 'base64')
	crypted += cipher.final('base64');
	return crypted;
}

function Decrypt(toDecrypt)
{
	var key = process.env.WEB_AES_KEY;
	var iv = process.env.WEB_AES_IV;
	var decipher = crypto.createDecipheriv('aes256', key, iv);
	var encrypted = Buffer.from(toDecrypt, 'base64');
	var decoded = decipher.update(encrypted, 'binary', 'utf8');
	decoded += decipher.final('utf8');
	return decoded;
}

module.exports = {
  LoadUsers,
  CheckUser,
  GetUser,
  Authenticate,
  GetUserByID,
  Encrypt,
  Decrypt
};
