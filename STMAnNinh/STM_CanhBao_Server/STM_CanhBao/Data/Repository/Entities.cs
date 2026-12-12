using System;
using Pg.Crud;

namespace STM_CanhBao.Data.Repository
{
    // Mỗi lớp = 1 dòng của 1 bảng. Tên thuộc tính PascalCase tương ứng cột snake_case (xem Pg\Crud\EntityMap).
    // Giá trị NULL trong DB đọc ra thành giá trị mặc định của kiểu (chuỗi: null, số: 0, bool: false).

    /// <summary>Tủ kỹ thuật. Chỉ ánh xạ các cột còn dùng; các cột cố định cũ (io_adam_ip, alarm_unit*, camera*) đã deprecated từ migrate V003 và không còn đọc/ghi.</summary>
    [Table("tbl_technical_cabinets")]
    public class CabinetRecord
    {
        public long Id { get; set; }
        public int CabinetCode { get; set; }
        public string Location { get; set; }
    }

    /// <summary>Bộ IO (vd Adam-6060) quản lý riêng; tủ chỉ tham chiếu.</summary>
    [Table("tbl_io_modules")]
    public class IoModuleRecord
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Ip { get; set; }
        public int Port { get; set; }
        public string ModuleType { get; set; }
        /// <summary>Số kênh đầu vào.</summary>
        public int ChannelCount { get; set; }
        // Cột thêm ở migrate V006 (bộ IO tổng quát)
        public string ConnectionType { get; set; }
        public int ComPort { get; set; }
        public int BaudRate { get; set; }
        public int UnitId { get; set; }
        public int DiAddress { get; set; }
        public int DiMode { get; set; }
        public int DoAddress { get; set; }
        public int DoCount { get; set; }
    }

    /// <summary>Mẫu bộ IO trong danh mục (tbl_io_module_types): chọn mẫu thì điền sẵn thông số kết nối và địa chỉ.</summary>
    public class IoModuleTypeRecord
    {
        public string Model { get; set; }
        public string ConnectionType { get; set; }
        public int Port { get; set; }
        public int BaudRate { get; set; }
        public int DiAddress { get; set; }
        public int DiMode { get; set; }
        public int DiCount { get; set; }
        public int DoAddress { get; set; }
        public int DoCount { get; set; }
        public string Note { get; set; }

        public override string ToString() { return Model; }
    }

    /// <summary>Điểm báo động của tủ: tên + kênh input trên 1 bộ IO.</summary>
    [Table("tbl_cabinet_alarm_points")]
    public class AlarmPointRecord
    {
        public long Id { get; set; }
        public long CabinetId { get; set; }
        public long IoModuleId { get; set; }
        public int InputChannel { get; set; }
        public string Name { get; set; }
        public int SortOrder { get; set; }
    }

    /// <summary>Camera của tủ.</summary>
    [Table("tbl_cabinet_cameras")]
    public class CabinetCameraRecord
    {
        public long Id { get; set; }
        public long CabinetId { get; set; }
        public string Name { get; set; }
        public string Ip { get; set; }
        public int SortOrder { get; set; }
    }

    /// <summary>Máy tính giám sát và trạng thái (phần mềm giám sát trên từng máy ghi các cột trạng thái).</summary>
    [Table("tbl_monitored_computers")]
    public class MonitoredComputerRecord
    {
        public long Id { get; set; }
        public int ComputerCode { get; set; }
        public string ComputerName { get; set; }
        public string ComputerIp { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CpuStatus { get; set; }
        public string RamStatus { get; set; }
        public string DownloadStatus { get; set; }
        public string UploadStatus { get; set; }
        public string SsdDiskStatus { get; set; }
        public string DataDiskStatus { get; set; }
        public string Software1Name { get; set; }
        public string Software1Status { get; set; }
        public string Software2Name { get; set; }
        public string Software2Status { get; set; }
        public string Software3Name { get; set; }
        public string Software3Status { get; set; }
    }

    /// <summary>Dòng trạng thái ổ đĩa của máy tính giám sát (bảng tbl_computer_disks, phần mềm giám sát ghi).</summary>
    public class ComputerDiskRecord
    {
        public string StatusText { get; set; }
        public bool IsWarning { get; set; }
    }

    /// <summary>Cảnh báo tủ kỹ thuật (trigger trong DB giữ 50 000 dòng cuối).</summary>
    [Table("tbl_cabinet_alerts")]
    public class CabinetAlertRecord
    {
        public long Id { get; set; }
        public DateTime AlertTime { get; set; }
        public int TechnicalCabinetId { get; set; }
        public int CabinetCode { get; set; }
        public string Location { get; set; }
        public string DirectionDescription { get; set; }
        public bool IsAlarmUnitAlert { get; set; }
        public string AlarmUnitAlertReason { get; set; }
        public bool IsIpAlert { get; set; }
        public string IpAlertReason { get; set; }
    }

    /// <summary>Cảnh báo máy tính giám sát (trigger trong DB giữ 50 000 dòng cuối).</summary>
    [Table("tbl_computer_alerts")]
    public class ComputerAlertRecord
    {
        public long Id { get; set; }
        public DateTime AlertTime { get; set; }
        public string ComputerIp { get; set; }
        public int ComputerCode { get; set; }
        public string ComputerName { get; set; }
        public string DirectionDescription { get; set; }
        public bool IsHardwareAlert { get; set; }
        public string HardwareAlertReason { get; set; }
        public bool IsSoftwareAlert { get; set; }
        public string SoftwareAlertReason { get; set; }
        public bool IsIpAlert { get; set; }
        public string IpAlertReason { get; set; }
    }
}
