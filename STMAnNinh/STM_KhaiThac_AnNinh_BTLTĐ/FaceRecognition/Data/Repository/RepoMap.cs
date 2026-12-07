using System;
using Newtonsoft.Json;
using Pg;
using STM_KhaiThac_AnNinh.Models.DoiTuong;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>
    /// Các repository dùng chung kết nối của Configuration (tạo một lần).
    /// Mọi truy cập CSDL của ứng dụng đi qua đây; form và Configuration không viết SQL.
    /// </summary>
    public class Repositories
    {
        public EmployeeRepository Employees { get; private set; }
        public VehicleRepository Vehicles { get; private set; }
        public MonitoringPointRepository Points { get; private set; }
        public DoorScheduleRepository Schedules { get; private set; }
        public LogRepository Logs { get; private set; }
        public RbacRepository Rbac { get; private set; }
        public OptionRepository Options { get; private set; }
        public CompanyInfoRepository Company { get; private set; }
        public EventRepository Events { get; private set; }
        public RawSqlRepository Raw { get; private set; }
        public CameraNameRepository Cameras { get; private set; }
        public ReportRepository Reports { get; private set; }
        public RecordingFileRepository RecordingFiles { get; private set; }
        public IoModuleRepository IoModules { get; private set; }
        public CabinetRepository Cabinets { get; private set; }
        public ComputerRepository Computers { get; private set; }
        public CabinetAlertRepository CabinetAlerts { get; private set; }
        public ComputerAlertRepository ComputerAlerts { get; private set; }

        public Repositories(Db db, Func<Db> vmsProvider = null)
        {
            Employees = new EmployeeRepository(db);
            Vehicles = new VehicleRepository(db);
            Points = new MonitoringPointRepository(db);
            Schedules = new DoorScheduleRepository(db);
            Logs = new LogRepository(db);
            Rbac = new RbacRepository(db);
            Options = new OptionRepository(db);
            Company = new CompanyInfoRepository(db);
            Events = new EventRepository(db);
            Raw = new RawSqlRepository(db);
            Cameras = new CameraNameRepository(db);
            Reports = new ReportRepository(db);
            RecordingFiles = new RecordingFileRepository(db, vmsProvider);
            IoModules = new IoModuleRepository(db);
            Cabinets = new CabinetRepository(db);
            Computers = new ComputerRepository(db);
            CabinetAlerts = new CabinetAlertRepository(db);
            ComputerAlerts = new ComputerAlertRepository(db);
        }
    }

    /// <summary>Chuyển đổi giữa đối tượng giao diện (NhanVien, Vehicle, DiemGS) và bản ghi của repository.</summary>
    public static class RepoMap
    {
        static string S(string s) { return s ?? ""; }

        public static EmployeeRecord ToRecord(NhanVien n)
        {
            return new EmployeeRecord
            {
                Id = n.ID,
                IdentityCode = S(n.MaDinhDanh), FullName = S(n.HoTen), BirthYear = S(n.NamSinh), Gender = n.GioiTinh,
                Phone = S(n.DienThoai), Address = S(n.DiaChi), EmployeeCode = S(n.MaSoNhanVien), Position = S(n.ChucVu),
                Department = S(n.PhongBan), Unit = S(n.DonVi), Note = S(n.GhiChu), MainFaceImageFile = S(n.FileAnhKhuonMatChinh),
                FaceInfoJson = JsonConvert.SerializeObject(n.ThongTinKhuonMat, Formatting.Indented),
                MatchTrackbarThreshold = n.NguongChonTrackbarDoiChieu, MatchScoreLimit = n.GioiHanDiemDoiChieu,
                RepeatRecognitionCount = n.SoLanNhanDangLapLai, IsSkipDeviationCompare = n.KhongSoSanhSaiLech,
                IsLocked = n.IsKhoaNhanVien, IsDoorLimited = n.IsGioiHanMoCua, DoorCameraIndexes = S(n.ListIndexCameraMoCua),
                DoorScheduleId = n.IDLichMoCua, AdAccount = S(n.ADAcount), PlateNumber = S(n.BienSo), Alias = S(n.BietDanh),
                CaseName = S(n.VuViec), GroupName = S(n.Nhom), WantedOrderDate = n.NgayPhatLenhTruyTim, WantedUnit = S(n.DonViTruyTim),
                WantedReason = S(n.LyDoTruyTim), AlertUnit = S(n.DonViCanCanhBao), IsBlacklist = n.BlackList,
                BlacklistGroupName = S(n.BlackListGroupName), IsWhitelist = n.WhiteList, WhitelistGroupName = S(n.WhiteListGroupName),
                Status = n.Status, Description = S(n.Description)
            };
        }

        public static VehicleRecord Vehicle(long id,
            string plateNumber, string vehicleType, string vehicleColor, string vehicleBrand, string vehicleModel, string vehicleGroup, string vehicleDetailInfo,
            string ownerCode, string ownerName, DateTime ownerBirthday, int ownerSex, string ownerPhone, string ownerAddress, string ownerGroup,
            string ownerCompany, string ownerDepartment, string ownerDetailInfo,
            string nhom, DateTime ngayPhatLenhTruyTim, string donViTruyTim, string lyDoTruyTim, string donViCanCanhBao,
            int blackList, string blackListGroupName, int whiteList, string whiteListGroupName, int status, string description)
        {
            return new VehicleRecord
            {
                Id = id,
                PlateNumber = S(plateNumber), VehicleType = S(vehicleType), VehicleColor = S(vehicleColor), VehicleBrand = S(vehicleBrand),
                VehicleModel = S(vehicleModel), VehicleGroup = S(vehicleGroup), VehicleDetailInfo = S(vehicleDetailInfo),
                OwnerCode = S(ownerCode), OwnerName = S(ownerName), OwnerBirthday = ownerBirthday, OwnerGender = ownerSex,
                OwnerPhone = S(ownerPhone), OwnerAddress = S(ownerAddress), OwnerGroup = S(ownerGroup), OwnerCompany = S(ownerCompany),
                OwnerDepartment = S(ownerDepartment), OwnerDetailInfo = S(ownerDetailInfo),
                GroupName = S(nhom), WantedOrderDate = ngayPhatLenhTruyTim, WantedUnit = S(donViTruyTim), WantedReason = S(lyDoTruyTim),
                AlertUnit = S(donViCanCanhBao), IsBlacklist = blackList, BlacklistGroupName = S(blackListGroupName),
                IsWhitelist = whiteList, WhitelistGroupName = S(whiteListGroupName), Status = status, Description = S(description)
            };
        }

        public static MonitoringPointRecord Point(long id,
            int maSoDiemGS, string tenDiemGS, string moTaDiemGS, int maSoHuongGS, string moTaHuongGS, string donViQuanLy, string ghiChu,
            string tenTinhThanh, string tenQuanHuyen, string tenPhuongXa, string tenTuyenDuong, byte[] anhBanDo, int coChuGPS,
            string diaChiGPSGoogle, string toaDoGPS, string kinhDo, string viDo, string donViKhaiThac, string ipDiemGiamSat,
            string ipMayVMS, string ipMayXuLy, string thuMucLuuAnh, int trangThaiSuDung)
        {
            return new MonitoringPointRecord
            {
                Id = id,
                PointCode = maSoDiemGS, Name = S(tenDiemGS), Description = S(moTaDiemGS), DirectionCode = maSoHuongGS,
                DirectionDescription = S(moTaHuongGS), ManagingUnit = S(donViQuanLy), Note = S(ghiChu), ProvinceName = S(tenTinhThanh),
                DistrictName = S(tenQuanHuyen), WardName = S(tenPhuongXa), StreetName = S(tenTuyenDuong), MapImage = anhBanDo,
                HasGpsText = coChuGPS, GoogleGpsAddress = S(diaChiGPSGoogle), GpsCoordinates = S(toaDoGPS), Longitude = S(kinhDo),
                Latitude = S(viDo), OperatingUnit = S(donViKhaiThac), PointIp = S(ipDiemGiamSat), VmsIp = S(ipMayVMS),
                ProcessingIp = S(ipMayXuLy), ImageFolder = S(thuMucLuuAnh), Status = trangThaiSuDung
            };
        }

        public static VehicleRecord ToRecord(Vehicle v)
        {
            return Vehicle(v.ID, v.PlateNumber, v.VehicleType, v.VehicleColor, v.VehicleBrand, v.VehicleModel, v.VehicleGroup, v.VehicleDetailInfo,
                v.OwnerCode, v.OwnerName, v.OwnerBirthday, v.OwnerSex, v.OwnerPhone, v.OwnerAddress, v.OwnerGroup, v.OwnerCompany,
                v.OwnerDepartment, v.OwnerDetailInfo, v.Nhom, v.DatePhatLenhTruyTim, v.DonViTruyTim, v.LyDoTruyTim, v.DonViCanCanhBao,
                v.BlackList, v.BlackListGroupName, v.WhiteList, v.WhiteListGroupName, v.Status, v.Description);
        }
    }
}
