using System;
using System.Collections.Generic;
using Pg;
using Pg.Crud;
using STM_AnNinh.Models.Domain;

namespace STM_AnNinh.Data.Repository
{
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

    /// <summary>Danh sách bộ IO (tbl_io_modules). Lỗi DB được ném lên.</summary>
    public class IoModuleRepository : EntityRepository<IoModuleRecord>
    {
        public IoModuleRepository(Db db) : base(db) { }

        /// <summary>Đã có bộ IO khác (id khác exceptId) dùng cùng IP và cổng (qua mạng) chưa.</summary>
        public bool IpExists(string ip, int port, long exceptId)
        {
            return Db.Scalar<long>("select count(*) from tbl_io_modules where connection_type = 'tcp' and ip = @ip and port = @port and id <> @id", new { ip, port, id = exceptId }) > 0;
        }

        /// <summary>Đã có bộ IO khác dùng cùng cổng COM và địa chỉ thiết bị chưa.</summary>
        public bool ComExists(int comPort, int unitId, long exceptId)
        {
            return Db.Scalar<long>("select count(*) from tbl_io_modules where connection_type = 'serial' and com_port = @comPort and unit_id = @unitId and id <> @id", new { comPort, unitId, id = exceptId }) > 0;
        }

        /// <summary>Số loại cảnh báo đang bật loa qua bộ IO này (bảng tbl_speaker_relays của CMS-AIS; 0 nếu chưa có bảng).</summary>
        public int CountSpeakerRelays(long moduleId)
        {
            if (!Db.Scalar<bool>("select to_regclass('tbl_speaker_relays') is not null")) return 0;
            return Db.Scalar<int>("select count(*) from tbl_speaker_relays where io_module_id = @id", new { id = moduleId });
        }

        /// <summary>Danh mục mẫu bộ IO (tbl_io_module_types); rỗng nếu chưa có bảng.</summary>
        public List<IoModuleTypeRecord> GetTypes()
        {
            if (!Db.Scalar<bool>("select to_regclass('tbl_io_module_types') is not null")) return new List<IoModuleTypeRecord>();
            return Db.Query<IoModuleTypeRecord>("select * from tbl_io_module_types order by sort_order, model");
        }

        /// <summary>Số điểm báo động đang dùng bộ IO này.</summary>
        public int CountAlarmPoints(long moduleId)
        {
            return Db.Scalar<int>("select count(*) from tbl_cabinet_alarm_points where io_module_id = @id", new { id = moduleId });
        }

        /// <summary>Số tủ đang dùng bộ IO này.</summary>
        public int CountCabinets(long moduleId)
        {
            return Db.Scalar<int>("select count(distinct cabinet_id) from tbl_cabinet_alarm_points where io_module_id = @id", new { id = moduleId });
        }
    }

    /// <summary>Chuyển đổi giữa IoModuleObject và bản ghi tbl_io_modules.</summary>
    public static class IoModuleMap
    {
        static string S(string s) { return s ?? ""; }

        public static IoModuleObject ToObject(IoModuleRecord r)
        {
            return new IoModuleObject
            {
                ID = (int)r.Id,
                Name = S(r.Name),
                IP = S(r.Ip),
                Port = r.Port,
                ModuleType = S(r.ModuleType),
                ChannelCount = r.ChannelCount,
                ConnectionType = string.IsNullOrEmpty(r.ConnectionType) ? "tcp" : r.ConnectionType,
                ComPort = r.ComPort,
                BaudRate = r.BaudRate > 0 ? r.BaudRate : 9600,
                UnitId = r.UnitId,
                DiAddress = r.DiAddress > 0 ? r.DiAddress : 1,
                DiMode = r.DiMode == 2 ? 2 : 1,
                DoAddress = r.DoAddress > 0 ? r.DoAddress : 17,
                DoCount = r.DoCount
            };
        }

        public static IoModuleRecord ToRecord(IoModuleObject o)
        {
            return new IoModuleRecord
            {
                Id = o.ID,
                Name = S(o.Name),
                Ip = S(o.IP),
                Port = o.Port,
                ModuleType = S(o.ModuleType),
                ChannelCount = o.ChannelCount,
                ConnectionType = string.IsNullOrEmpty(o.ConnectionType) ? "tcp" : o.ConnectionType,
                ComPort = o.ComPort,
                BaudRate = o.BaudRate,
                UnitId = o.UnitId,
                DiAddress = o.DiAddress,
                DiMode = o.DiMode,
                DoAddress = o.DoAddress,
                DoCount = o.DoCount
            };
        }
    }
}
