using System;
using System.Collections.Generic;
using System.Linq;
using Pg;
using STM_AnNinh.Models.Settings;

namespace STM_AnNinh.Integration.Io
{
    /// <summary>
    /// Đọc danh sách bộ IO (tbl_io_modules, khai báo ở phần mềm CMS-AIS_TT_ThietBi → Khai báo → Bộ IO)
    /// và bảng relay cảnh báo qua bộ IO theo loại cảnh báo (tbl_io_alert_relays). Lỗi DB được ném lên.
    /// </summary>
    public static class IoModuleStore
    {
        /// <summary>Đã có bảng bộ IO chưa (do phần mềm CMS-AIS_TT_ThietBi tạo).</summary>
        public static bool HasModuleTable(Db db)
        {
            return db.Scalar<bool>("select to_regclass('tbl_io_modules') is not null");
        }

        const string ModuleColumns = @"id, coalesce(name, '') as name, coalesce(connection_type, 'tcp') as connection_type,
                                       coalesce(ip, '') as ip, port, com_port, baud_rate, unit_id,
                                       di_address, channel_count as di_count, di_mode, do_address, do_count";

        /// <summary>Tất cả bộ IO (rỗng nếu chưa có bảng).</summary>
        public static List<IoModuleSpec> LoadModules(Db db)
        {
            if (!HasModuleTable(db)) return new List<IoModuleSpec>();
            return db.Query<IoModuleSpec>("select " + ModuleColumns + " from tbl_io_modules order by name, id");
        }

        /// <summary>Một bộ IO theo id; null nếu không còn.</summary>
        public static IoModuleSpec GetModule(Db db, int id)
        {
            if (!HasModuleTable(db)) return null;
            return db.Query<IoModuleSpec>("select " + ModuleColumns + " from tbl_io_modules where id = @id", new { id }).FirstOrDefault();
        }

        /// <summary>Relay cảnh báo qua bộ IO theo loại cảnh báo.</summary>
        public static Dictionary<string, IoAlertRelay> LoadRelays(Db db)
        {
            return db.Query<IoAlertRelay>("select alert_type, io_module_id, output_channel, seconds from tbl_io_alert_relays")
                     .Where(r => !string.IsNullOrEmpty(r.AlertType))
                     .ToDictionary(r => r.AlertType, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Kênh ra bộ IO của một loại cảnh báo; null nếu loại đó không gửi qua bộ IO.</summary>
        public static IoAlertRelay GetRelay(Db db, string alertType)
        {
            return db.Query<IoAlertRelay>("select alert_type, io_module_id, output_channel, seconds from tbl_io_alert_relays where alert_type = @t",
                new { t = alertType }).FirstOrDefault();
        }

        /// <summary>Thay toàn bộ bảng relay cảnh báo qua bộ IO bằng danh sách mới (loại không có trong danh sách thì không gửi).</summary>
        public static void SaveRelays(Db db, IEnumerable<IoAlertRelay> relays)
        {
            List<IoAlertRelay> list = relays.ToList();
            db.InTransaction(tx =>
            {
                tx.Execute("delete from tbl_io_alert_relays");
                foreach (IoAlertRelay r in list)
                    tx.Execute(@"insert into tbl_io_alert_relays (alert_type, io_module_id, output_channel, seconds, updated_at)
                                 values (@AlertType, @IoModuleId, @OutputChannel, @s, now())",
                        new { r.AlertType, r.IoModuleId, r.OutputChannel, s = r.SecondsClamped });
            });
        }
    }
}
