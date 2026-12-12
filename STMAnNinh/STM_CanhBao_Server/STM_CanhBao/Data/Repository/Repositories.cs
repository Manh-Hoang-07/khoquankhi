using System;
using System.Collections.Generic;
using System.Data;
using Pg;
using Pg.Crud;

namespace STM_CanhBao.Data.Repository
{
    /// <summary>Một tủ kèm điểm báo động và camera.</summary>
    public class CabinetDetail
    {
        public CabinetRecord Cabinet = new CabinetRecord();
        public List<AlarmPointRecord> AlarmPoints = new List<AlarmPointRecord>();
        public List<CabinetCameraRecord> Cameras = new List<CabinetCameraRecord>();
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

    /// <summary>Tủ kỹ thuật (tbl_technical_cabinets) cùng điểm báo động (tbl_cabinet_alarm_points) và camera (tbl_cabinet_cameras).</summary>
    public class CabinetRepository : EntityRepository<CabinetRecord>
    {
        public CabinetRepository(Db db) : base(db) { }

        /// <summary>Mọi tủ kèm thiết bị (3 truy vấn, ghép trong bộ nhớ), sắp theo id.</summary>
        public List<CabinetDetail> GetAllWithDevices()
        {
            List<CabinetRecord> cabinets = Db.Query<CabinetRecord>("select id, cabinet_code, location from tbl_technical_cabinets order by id");
            List<AlarmPointRecord> alarms = Db.Query<AlarmPointRecord>("select * from tbl_cabinet_alarm_points order by cabinet_id, sort_order, id");
            List<CabinetCameraRecord> cams = Db.Query<CabinetCameraRecord>("select * from tbl_cabinet_cameras order by cabinet_id, sort_order, id");

            var byId = new Dictionary<long, CabinetDetail>();
            var result = new List<CabinetDetail>();
            foreach (CabinetRecord c in cabinets)
            {
                var d = new CabinetDetail { Cabinet = c };
                byId[c.Id] = d;
                result.Add(d);
            }
            foreach (AlarmPointRecord a in alarms)
            {
                CabinetDetail d;
                if (byId.TryGetValue(a.CabinetId, out d)) d.AlarmPoints.Add(a);
            }
            foreach (CabinetCameraRecord c in cams)
            {
                CabinetDetail d;
                if (byId.TryGetValue(c.CabinetId, out d)) d.Cameras.Add(c);
            }
            return result;
        }

        /// <summary>Thêm (Id &lt;= 0) hoặc sửa tủ và ghi đè toàn bộ điểm báo động, camera trong một giao dịch. Trả id của tủ.</summary>
        public long Save(CabinetDetail d)
        {
            return Db.InTransaction(tx =>
            {
                EntityMap cabMap = EntityMap.For<CabinetRecord>();
                long id = d.Cabinet.Id;
                if (id > 0)
                {
                    tx.Execute(cabMap.UpdateSql, d.Cabinet);
                }
                else
                {
                    id = tx.Scalar<long>(cabMap.InsertSql + " returning id", d.Cabinet);
                }

                tx.Execute("delete from tbl_cabinet_alarm_points where cabinet_id = @id", new { id });
                tx.Execute("delete from tbl_cabinet_cameras where cabinet_id = @id", new { id });

                EntityMap alarmMap = EntityMap.For<AlarmPointRecord>();
                for (int i = 0; i < d.AlarmPoints.Count; i++)
                {
                    AlarmPointRecord a = d.AlarmPoints[i];
                    a.CabinetId = id;
                    a.SortOrder = i + 1;
                    tx.Execute(alarmMap.InsertSql, a);
                }

                EntityMap camMap = EntityMap.For<CabinetCameraRecord>();
                for (int i = 0; i < d.Cameras.Count; i++)
                {
                    CabinetCameraRecord c = d.Cameras[i];
                    c.CabinetId = id;
                    c.SortOrder = i + 1;
                    tx.Execute(camMap.InsertSql, c);
                }
                return id;
            });
        }
    }

    /// <summary>Máy tính giám sát (tbl_monitored_computers).</summary>
    public class ComputerRepository : EntityRepository<MonitoredComputerRecord>
    {
        public ComputerRepository(Db db) : base(db) { }

        /// <summary>Sắp theo mã số (dùng cho lưới hiển thị).</summary>
        public List<MonitoredComputerRecord> GetAllByCode()
        {
            return Db.Query<MonitoredComputerRecord>("select * from tbl_monitored_computers order by computer_code, id");
        }

        /// <summary>Thêm máy tính (các cột trạng thái do phần mềm giám sát trên máy đó ghi sau).</summary>
        public long Add(int code, string name, string ip, DateTime updatedAt)
        {
            return Db.Scalar<long>("insert into tbl_monitored_computers (computer_code, computer_name, computer_ip, updated_at) " +
                                   "values (@code, @name, @ip, @at) returning id", new { code, name, ip, at = updatedAt });
        }

        /// <summary>Sửa thông tin cơ bản, không đụng vào các cột trạng thái (đang được máy giám sát ghi).</summary>
        public bool UpdateBasic(long id, int code, string name, string ip, DateTime updatedAt)
        {
            return Db.Execute("update tbl_monitored_computers set computer_code = @code, computer_name = @name, computer_ip = @ip, updated_at = @at where id = @id",
                new { code, name, ip, at = updatedAt, id }) > 0;
        }

        /// <summary>Các ổ đĩa của máy theo mã số; rỗng nếu CSDL chưa có bảng tbl_computer_disks (CSDL cũ).</summary>
        public List<ComputerDiskRecord> GetDisks(int computerCode)
        {
            if (!Db.Scalar<bool>("select to_regclass('tbl_computer_disks') is not null")) return new List<ComputerDiskRecord>();
            return Db.Query<ComputerDiskRecord>("select status_text, is_warning from tbl_computer_disks where computer_code = @code order by sort_order", new { code = computerCode });
        }

        /// <summary>Trạng thái của 1 máy nếu được cập nhật trong vòng <paramref name="seconds"/> giây gần đây, ngược lại null.</summary>
        public MonitoredComputerRecord GetRecentStatus(long id, int seconds)
        {
            return Db.QueryFirstOrDefault<MonitoredComputerRecord>(
                "select * from tbl_monitored_computers where id = @id and updated_at >= localtimestamp - make_interval(secs => @secs) order by id desc limit 1",
                new { id, secs = (double)seconds });
        }
    }

    /// <summary>Cảnh báo tủ kỹ thuật (tbl_cabinet_alerts).</summary>
    public class CabinetAlertRepository : EntityRepository<CabinetAlertRecord>
    {
        public CabinetAlertRepository(Db db) : base(db) { }

        /// <summary>Cảnh báo trong khoảng thời gian, tùy chọn theo 1 tủ; sắp theo mã tủ rồi giờ, hoặc chỉ theo giờ.</summary>
        public DataTable Search(DateTime from, DateTime to, long? cabinetId, bool orderByCabinet)
        {
            string sql = "select * from tbl_cabinet_alerts where alert_time >= @from and alert_time <= @to";
            if (cabinetId != null) sql += " and technical_cabinet_id = @cid";
            sql += orderByCabinet ? " order by cabinet_code, alert_time" : " order by alert_time";
            return Db.GetTable(sql, new { from, to, cid = cabinetId });
        }
    }

    /// <summary>Cảnh báo máy tính giám sát (tbl_computer_alerts).</summary>
    public class ComputerAlertRepository : EntityRepository<ComputerAlertRecord>
    {
        public ComputerAlertRepository(Db db) : base(db) { }

        /// <summary>Cảnh báo trong khoảng thời gian, tùy chọn theo 1 máy (mã số); sắp theo mã máy rồi giờ, hoặc chỉ theo giờ.</summary>
        public DataTable Search(DateTime from, DateTime to, int? computerCode, bool orderByComputer)
        {
            string sql = "select * from tbl_computer_alerts where alert_time >= @from and alert_time <= @to";
            if (computerCode != null) sql += " and computer_code = @code";
            sql += orderByComputer ? " order by computer_code, alert_time" : " order by alert_time";
            return Db.GetTable(sql, new { from, to, code = computerCode });
        }
    }
}
