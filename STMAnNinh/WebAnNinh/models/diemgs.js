// Danh mục dùng cho giao diện báo cáo: xe cần chú ý (tbl_vehicles) và đối tượng khuôn mặt (tbl_employees).
// Điểm giám sát (tblDiemGiamSatLog) không còn dùng: danh sách luôn rỗng (đã tắt từ bản cũ).
const catalog = require("../db/catalog");

var dsDoiTuongBSs = [];

var LoadBienSoDen = async function ()
{
	try {
		dsDoiTuongBSs = await catalog.listVehicles();
		console.log("Xe cần chú ý: " + dsDoiTuongBSs.length);
	}
	catch (err) {
		console.log("Không nạp được danh sách xe: " + err.message);
	}
}

// Không còn bảng điểm giám sát: giữ hàm để route/EJS cũ gọi được
var GetThongTinDiemGS = function () { return undefined; }
var GetThongTinDiemGS_all = function () { return undefined; }
var GetListDiemGS = function () { return []; }
var GetListDiemGS_all = function () { return []; }

// Danh sách đối tượng khuôn mặt (đọc mỗi lần gọi để thấy đối tượng mới thêm)
var GetListDoiTuongs = async function ()
{
	var ketqua = [];
	try {
		var rows = await catalog.listEmployees();
		for (var i = 0; i < rows.length; i++) {
			ketqua.push({
				stt: i + 1,
				id: rows[i].ID,
				HoTen: rows[i].HoTen,
				FileAnhKhuonMatChinh: rows[i].FileAnhKhuonMatChinh,
				NamSinh: rows[i].NamSinh,
				BietDanh: rows[i].BietDanh,
				VuViec: rows[i].VuViec,
				DonViCanCanhBao: rows[i].DonViCanCanhBao
			});
		}
	}
	catch (err) {
		console.log("Không đọc được danh sách đối tượng: " + err.message);
	}
	return ketqua;
}

var GetListDoiTuongBSs = function ()
{
	var ketqua = [];
	for (var i = 0; i < dsDoiTuongBSs.length; i++) {
		ketqua.push({
			stt: i + 1,
			id: dsDoiTuongBSs[i].ID,
			BienSo: dsDoiTuongBSs[i].PlateNumber,
			HoTen: dsDoiTuongBSs[i].OwnerName,
			DonVi: dsDoiTuongBSs[i].DonViTruyTim,
			GhiChu: dsDoiTuongBSs[i].Description,
			DiaChi: dsDoiTuongBSs[i].OwnerAddress
		});
	}
	return ketqua;
}

module.exports = {
  LoadBienSoDen,
  GetThongTinDiemGS,
  GetThongTinDiemGS_all,
  GetListDiemGS,
  GetListDiemGS_all,
  GetListDoiTuongs,
  GetListDoiTuongBSs
};
