using System;
using Pg.Crud;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    // Mỗi lớp = 1 dòng của 1 bảng. Tên thuộc tính PascalCase tương ứng cột snake_case (xem EntityMap).
    // Giá trị NULL trong DB đọc ra thành giá trị mặc định của kiểu (chuỗi: null, số: 0).

    [Table("tbl_logs")]
    public class LogRecord
    {
        public long Id { get; set; }
        public string ComputerIp { get; set; }
        public DateTime LoggedAt { get; set; }
        public string LoginName { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
        // cột có cấu trúc (V001__initial_schema.sql)
        public string Module { get; set; }
        public string RoleCode { get; set; }
        public string RoleName { get; set; }
        public string Category { get; set; }
        public string Action { get; set; }
        public string Permission { get; set; }
        public string Target { get; set; }
        public string Result { get; set; }
        public string Detail { get; set; }
    }

    [Table("tbl_employees")]
    public class EmployeeRecord
    {
        public long Id { get; set; }
        public string IdentityCode { get; set; }
        public string FullName { get; set; }
        public string BirthYear { get; set; }
        public int Gender { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string EmployeeCode { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string Unit { get; set; }
        public string Note { get; set; }
        public string MainFaceImageFile { get; set; }
        public string FaceInfoJson { get; set; }
        public int MatchTrackbarThreshold { get; set; }
        public int MatchScoreLimit { get; set; }
        public int RepeatRecognitionCount { get; set; }
        public bool IsSkipDeviationCompare { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDoorLimited { get; set; }
        public string DoorCameraIndexes { get; set; }
        public int DoorScheduleId { get; set; }
        public string AdAccount { get; set; }
        public string PlateNumber { get; set; }
        public string Alias { get; set; }
        public string CaseName { get; set; }
        public string GroupName { get; set; }
        public DateTime WantedOrderDate { get; set; }
        public string WantedUnit { get; set; }
        public string WantedReason { get; set; }
        public string AlertUnit { get; set; }
        public int IsBlacklist { get; set; }
        public string BlacklistGroupName { get; set; }
        public int IsWhitelist { get; set; }
        public string WhitelistGroupName { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
    }

    [Table("tbl_vehicles")]
    public class VehicleRecord
    {
        public long Id { get; set; }
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public string VehicleColor { get; set; }
        public string VehicleBrand { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleGroup { get; set; }
        public string VehicleDetailInfo { get; set; }
        public string OwnerCode { get; set; }
        public string OwnerName { get; set; }
        public DateTime OwnerBirthday { get; set; }
        public int OwnerGender { get; set; }
        public string OwnerPhone { get; set; }
        public string OwnerAddress { get; set; }
        public string OwnerGroup { get; set; }
        public string OwnerCompany { get; set; }
        public string OwnerDepartment { get; set; }
        public string OwnerDetailInfo { get; set; }
        public string GroupName { get; set; }
        public DateTime WantedOrderDate { get; set; }
        public string WantedUnit { get; set; }
        public string WantedReason { get; set; }
        public string AlertUnit { get; set; }
        public int IsBlacklist { get; set; }
        public string BlacklistGroupName { get; set; }
        public int IsWhitelist { get; set; }
        public string WhitelistGroupName { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
    }

    [Table("tbl_door_schedules")]
    public class DoorScheduleRecord
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public string MondaySchedule { get; set; }
        public string TuesdaySchedule { get; set; }
        public string WednesdaySchedule { get; set; }
        public string ThursdaySchedule { get; set; }
        public string FridaySchedule { get; set; }
        public string SaturdaySchedule { get; set; }
        public string SundaySchedule { get; set; }
        public string Note { get; set; }
    }

    [Table("tbl_monitoring_points")]
    public class MonitoringPointRecord
    {
        public long Id { get; set; }
        public int PointCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int DirectionCode { get; set; }
        public string DirectionDescription { get; set; }
        public string ManagingUnit { get; set; }
        public string Note { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string WardName { get; set; }
        public string StreetName { get; set; }
        public byte[] MapImage { get; set; }
        public int HasGpsText { get; set; }
        public string GoogleGpsAddress { get; set; }
        public string GpsCoordinates { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string OperatingUnit { get; set; }
        public string PointIp { get; set; }
        public string VmsIp { get; set; }
        public string ProcessingIp { get; set; }
        public string ImageFolder { get; set; }
        public int Status { get; set; }
    }
}
