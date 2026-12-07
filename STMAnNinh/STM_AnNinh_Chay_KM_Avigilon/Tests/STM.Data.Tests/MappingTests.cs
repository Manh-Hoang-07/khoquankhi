using System;
using System.Collections.Generic;
using System.Linq;
using Pg.Crud;
using Xunit;

// JsonAnhKhuonMat nằm trong Models/JsonCauHinh.cs của ứng dụng (kéo theo WinForms); test chỉ cần một bản rút gọn để NhanVien biên dịch
namespace STM_AnNinh.Models
{
    public class JsonAnhKhuonMat { public string fileAnh { get; set; } public string ten { get; set; } }
}

namespace STM.Data.Tests
{
    /// <summary>
    /// Kiểm tra RepoMap (NhanVien/Vehicle → bản ghi): mỗi trường nguồn có giá trị RIÊNG nên nếu ánh xạ nhầm cột
    /// (vd ChucVu ↔ PhongBan) thì test lỗi; sau đó ghi vào DB thật và đọc lại.
    /// </summary>
    [Collection("db")]
    public class MappingTests
    {
        readonly DbFixture fx;
        public MappingTests(DbFixture fx) { this.fx = fx; }

        [SkippableFact]
        public void NhanVien_To_Employee_Every_Field_Lands_In_Right_Column()
        {
            fx.RequireDb();
            var n = new NhanVien
            {
                ID = -1, MaDinhDanh = "MDD'1", HoTen = "Họ tên ' 1", NamSinh = "1991", GioiTinh = 2, DienThoai = "0911", DiaChi = "địa chỉ 1",
                MaSoNhanVien = "MSNV1", ChucVu = "chức vụ 1", PhongBan = "phòng ban 1", DonVi = "đơn vị 1", GhiChu = "ghi chú 1",
                FileAnhKhuonMatChinh = @"D:\a'1.jpg", ThongTinKhuonMat = new List<JsonAnhKhuonMat> { new JsonAnhKhuonMat { fileAnh = "f'1", ten = "t1" } },
                NguongChonTrackbarDoiChieu = 41, GioiHanDiemDoiChieu = 42, SoLanNhanDangLapLai = 43, KhongSoSanhSaiLech = true, IsKhoaNhanVien = true,
                IsGioiHanMoCua = true, ListIndexCameraMoCua = "3,4", IDLichMoCua = 44, ADAcount = "ad1", BienSo = "bs1", BietDanh = "bd1",
                VuViec = "vv1", Nhom = "nhóm 1", NgayPhatLenhTruyTim = new DateTime(2026, 1, 2, 3, 4, 5), DonViTruyTim = "dvtt1", LyDoTruyTim = "ldtt1",
                DonViCanCanhBao = "dvcb1", BlackList = 1, BlackListGroupName = "blg1", WhiteList = 2, WhiteListGroupName = "wlg1", Status = 3, Description = "mô tả 1"
            };

            var repo = new EmployeeRepository(fx.Strict);
            long id = repo.Insert(RepoMap.ToRecord(n));
            var e = repo.Get(id);

            Assert.Equal("MDD'1", e.IdentityCode); Assert.Equal("Họ tên ' 1", e.FullName); Assert.Equal("1991", e.BirthYear);
            Assert.Equal(2, e.Gender); Assert.Equal("0911", e.Phone); Assert.Equal("địa chỉ 1", e.Address); Assert.Equal("MSNV1", e.EmployeeCode);
            Assert.Equal("chức vụ 1", e.Position); Assert.Equal("phòng ban 1", e.Department); Assert.Equal("đơn vị 1", e.Unit); Assert.Equal("ghi chú 1", e.Note);
            Assert.Equal(@"D:\a'1.jpg", e.MainFaceImageFile); Assert.Contains("f'1", e.FaceInfoJson);
            Assert.Equal(41, e.MatchTrackbarThreshold); Assert.Equal(42, e.MatchScoreLimit); Assert.Equal(43, e.RepeatRecognitionCount);
            Assert.True(e.IsSkipDeviationCompare); Assert.True(e.IsLocked); Assert.True(e.IsDoorLimited);
            Assert.Equal("3,4", e.DoorCameraIndexes); Assert.Equal(44, e.DoorScheduleId); Assert.Equal("ad1", e.AdAccount);
            Assert.Equal("bs1", e.PlateNumber); Assert.Equal("bd1", e.Alias); Assert.Equal("vv1", e.CaseName); Assert.Equal("nhóm 1", e.GroupName);
            Assert.Equal(new DateTime(2026, 1, 2, 3, 4, 5), e.WantedOrderDate); Assert.Equal("dvtt1", e.WantedUnit); Assert.Equal("ldtt1", e.WantedReason);
            Assert.Equal("dvcb1", e.AlertUnit); Assert.Equal(1, e.IsBlacklist); Assert.Equal("blg1", e.BlacklistGroupName);
            Assert.Equal(2, e.IsWhitelist); Assert.Equal("wlg1", e.WhitelistGroupName); Assert.Equal(3, e.Status); Assert.Equal("mô tả 1", e.Description);

            // sửa qua ánh xạ: Id lấy từ NhanVien.ID
            n.ID = id; n.HoTen = "Đã sửa"; n.IsKhoaNhanVien = false;
            Assert.True(repo.Update(RepoMap.ToRecord(n)));
            Assert.Equal("Đã sửa", repo.Get(id).FullName);
            Assert.False(repo.Get(id).IsLocked);
        }

        [SkippableFact]
        public void NhanVien_With_Null_Strings_Is_Stored_As_Empty_Like_Before()
        {
            fx.RequireDb();
            var n = new NhanVien { HoTen = null, MaDinhDanh = null, ThongTinKhuonMat = null };
            var repo = new EmployeeRepository(fx.Strict);
            long id = repo.Insert(RepoMap.ToRecord(n));
            Assert.True(id > 0);
            Assert.Equal("", repo.Get(id).FullName);
        }

        [SkippableFact]
        public void Vehicle_Mapping_Every_Field_Lands_In_Right_Column()
        {
            fx.RequireDb();
            var v = new Vehicle
            {
                PlateNumber = "30A-1'", VehicleType = "loại 1", VehicleColor = "màu 1", VehicleBrand = "hãng 1", VehicleModel = "mẫu 1", VehicleGroup = "nhóm xe 1",
                VehicleDetailInfo = "chi tiết xe 1", OwnerCode = "oc1", OwnerName = "chủ ' 1", OwnerBirthday = new DateTime(1990, 5, 6), OwnerSex = 2,
                OwnerPhone = "0912", OwnerAddress = "đc chủ 1", OwnerGroup = "nhóm chủ 1", OwnerCompany = "cty chủ 1", OwnerDepartment = "pb chủ 1",
                OwnerDetailInfo = "chi tiết chủ 1", Nhom = "nhom 1", DatePhatLenhTruyTim = new DateTime(2026, 2, 3), DonViTruyTim = "dv 1", LyDoTruyTim = "ld 1",
                DonViCanCanhBao = "cb 1", BlackList = 1, BlackListGroupName = "bl 1", WhiteList = 2, WhiteListGroupName = "wl 1", Status = 1, Description = "mô tả xe 1"
            };
            var repo = new VehicleRepository(fx.Strict);
            long id = repo.Insert(RepoMap.ToRecord(v));
            var r = repo.Get(id);

            Assert.Equal("30A-1'", r.PlateNumber); Assert.Equal("loại 1", r.VehicleType); Assert.Equal("màu 1", r.VehicleColor); Assert.Equal("hãng 1", r.VehicleBrand);
            Assert.Equal("mẫu 1", r.VehicleModel); Assert.Equal("nhóm xe 1", r.VehicleGroup); Assert.Equal("chi tiết xe 1", r.VehicleDetailInfo);
            Assert.Equal("oc1", r.OwnerCode); Assert.Equal("chủ ' 1", r.OwnerName); Assert.Equal(new DateTime(1990, 5, 6), r.OwnerBirthday); Assert.Equal(2, r.OwnerGender);
            Assert.Equal("0912", r.OwnerPhone); Assert.Equal("đc chủ 1", r.OwnerAddress); Assert.Equal("nhóm chủ 1", r.OwnerGroup); Assert.Equal("cty chủ 1", r.OwnerCompany);
            Assert.Equal("pb chủ 1", r.OwnerDepartment); Assert.Equal("chi tiết chủ 1", r.OwnerDetailInfo); Assert.Equal("nhom 1", r.GroupName);
            Assert.Equal(new DateTime(2026, 2, 3), r.WantedOrderDate); Assert.Equal("dv 1", r.WantedUnit); Assert.Equal("ld 1", r.WantedReason); Assert.Equal("cb 1", r.AlertUnit);
            Assert.Equal(1, r.IsBlacklist); Assert.Equal("bl 1", r.BlacklistGroupName); Assert.Equal(2, r.IsWhitelist); Assert.Equal("wl 1", r.WhitelistGroupName);
            Assert.Equal(1, r.Status); Assert.Equal("mô tả xe 1", r.Description);
        }

        [SkippableFact]
        public void Point_Mapping_Every_Field_Lands_In_Right_Column()
        {
            fx.RequireDb();
            var img = new byte[] { 1, 2, 3, 250 };
            var rec = RepoMap.Point(0, 11, "tên 1", "mô tả 1", 12, "hướng 1", "đv ql 1", "ghi chú 1", "tỉnh 1", "huyện 1", "xã 1", "đường 1", img, 13,
                "gg 1", "gps 1", "105,8", "21,03", "đv kt 1", "10.0.0.1", "10.0.0.2", "10.0.0.3", @"D:\a'1", 14);
            var repo = new MonitoringPointRepository(fx.Strict);
            var p = repo.Get(repo.Insert(rec));

            Assert.Equal(11, p.PointCode); Assert.Equal("tên 1", p.Name); Assert.Equal("mô tả 1", p.Description); Assert.Equal(12, p.DirectionCode);
            Assert.Equal("hướng 1", p.DirectionDescription); Assert.Equal("đv ql 1", p.ManagingUnit); Assert.Equal("ghi chú 1", p.Note);
            Assert.Equal("tỉnh 1", p.ProvinceName); Assert.Equal("huyện 1", p.DistrictName); Assert.Equal("xã 1", p.WardName); Assert.Equal("đường 1", p.StreetName);
            Assert.Equal(img, p.MapImage); Assert.Equal(13, p.HasGpsText); Assert.Equal("gg 1", p.GoogleGpsAddress); Assert.Equal("gps 1", p.GpsCoordinates);
            Assert.Equal("105,8", p.Longitude); Assert.Equal("21,03", p.Latitude); // chuỗi giữ nguyên như app ghi (theo văn hóa máy)
            Assert.Equal("đv kt 1", p.OperatingUnit); Assert.Equal("10.0.0.1", p.PointIp); Assert.Equal("10.0.0.2", p.VmsIp);
            Assert.Equal("10.0.0.3", p.ProcessingIp); Assert.Equal(@"D:\a'1", p.ImageFolder); Assert.Equal(14, p.Status);
        }
    }
}
