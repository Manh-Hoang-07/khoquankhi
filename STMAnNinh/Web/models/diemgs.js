// Danh mục dùng cho giao diện báo cáo: xe cần chú ý (tbl_vehicles) và đối tượng khuôn mặt (tbl_employees).
// Camera lấy từ tbl_cameras (ô chọn camera).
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

// Ô chọn camera: lấy từ tbl_cameras (khai báo ở phần mềm Avigilon), lọc theo camera_index của sự kiện. Nạp lại mỗi 60 giây.
var dsCamera = [];
var LoadCamera = async function ()
{
	try {
		var rows = await catalog.listCameras();
		dsCamera = rows.map(function (r) {
			return { MaSoDiemGS: r.MaSoDiemGS, MoTaDiemGS: r.MaSoDiemGS + " - " + r.Ten + (r.Enable ? "" : " (tắt)") };
		});
	}
	catch (err) {
		console.log("Không nạp được danh sách camera: " + err.message);
	}
}
setInterval(LoadCamera, 60000).unref();

var GetThongTinDiemGS = function () { return undefined; }
var GetThongTinDiemGS_all = function () { return undefined; }
var GetListDiemGS = function () { return dsCamera; }
var GetListDiemGS_all = function () { return dsCamera; }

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
  LoadCamera,
  GetThongTinDiemGS,
  GetThongTinDiemGS_all,
  GetListDiemGS,
  GetListDiemGS_all,
  GetListDoiTuongs,
  GetListDoiTuongBSs
};
