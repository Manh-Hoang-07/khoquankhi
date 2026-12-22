using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Data.Connection;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Models.Settings;

namespace STM_AnNinh.Core.Services
{
    public static class IoModuleService
    {
        static IoModuleRepository IoModuleRepo { get { return new IoModuleRepository(AppState.configs.db); } }

        /// <summary>Danh sách bộ IO dùng chung cả hệ thống (tbl_io_modules), giống màn Bộ IO của CMS-AIS_TT_ThietBi.</summary>
        public static List<IoModuleObject> ioModules = new List<IoModuleObject>();

        public static IoModuleObject GetIoModule(int id)
        {
            return ioModules.FirstOrDefault(m => m.ID == id);
        }

        public static void LoadIoModules()
        {
            try
            {
                var list = new List<IoModuleObject>();
                foreach (IoModuleRecord r in IoModuleRepo.GetAll())
                    list.Add(IoModuleMap.ToObject(r));
                ioModules = list;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while loading table IoModules", ex);
            }
        }
        /// <summary>Thêm (ID &lt;= 0) hoặc sửa bộ IO. Trả null nếu thành công, ngược lại là thông báo lỗi cho người dùng.</summary>
        public static string SaveIoModule(IoModuleObject m)
        {
            if (m.IsSerial)
            {
                if (m.ComPort < 1 || m.ComPort > 256) return "Chọn cổng COM của bộ IO.";
                if (m.BaudRate < 110) return "Tốc độ baud không hợp lệ.";
                if (m.IP == null) m.IP = "";
            }
            else
            {
                if (string.IsNullOrWhiteSpace(m.IP)) return "Nhập IP của bộ IO.";
                if (m.Port < 1 || m.Port > 65535) return "Cổng phải từ 1 đến 65535.";
            }
            if (m.UnitId < 0 || m.UnitId > 255) return "Địa chỉ thiết bị phải từ 0 đến 255.";
            if (m.ChannelCount < 1 || m.ChannelCount > 64) return "Số kênh đầu vào phải từ 1 đến 64.";
            if (m.DoCount < 0 || m.DoCount > 64) return "Số kênh đầu ra phải từ 0 đến 64.";
            if (m.DiAddress < 1 || m.DoAddress < 1) return "Địa chỉ đầu vào / đầu ra tính từ 1.";
            try
            {
                if (m.IsSerial ? IoModuleRepo.ComExists(m.ComPort, m.UnitId, m.ID > 0 ? m.ID : 0)
                               : IoModuleRepo.IpExists(m.IP, m.Port, m.ID > 0 ? m.ID : 0))
                    return m.IsSerial ? "Cổng COM và địa chỉ thiết bị này đã có trong danh sách bộ IO." : "IP này đã có trong danh sách bộ IO.";

                IoModuleRecord rec = IoModuleMap.ToRecord(m);
                if (m.ID > 0)
                {
                    if (!IoModuleRepo.Update(rec)) return "Không tìm thấy bộ IO để sửa.";
                }
                else
                {
                    m.ID = (int)IoModuleRepo.Insert(rec);
                }
                return null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while save IoModule", ex);
                return "Không lưu được bộ IO: " + UserError.Text(ex);
            }
        }

        /// <summary>Xóa bộ IO. Trả null nếu thành công; không cho xóa khi còn điểm báo động đang dùng.</summary>
        public static string DeleteIoModule(IoModuleObject m)
        {
            try
            {
                int alarms = IoModuleRepo.CountAlarmPoints(m.ID);
                if (alarms > 0)
                    return "Không xóa được: " + alarms + " điểm báo động của " + IoModuleRepo.CountCabinets(m.ID) + " tủ đang dùng bộ IO này. Chuyển hoặc xóa các điểm báo động đó ở form Tủ kỹ thuật trước.";
                int loa = IoModuleRepo.CountSpeakerRelays(m.ID);
                if (loa > 0)
                    return "Không xóa được: " + loa + " loại cảnh báo đang bật loa qua bộ IO này. Đổi ở CMS-AIS (Tùy chọn → Gửi cảnh báo qua loa → Thiết lập) trước.";
                IoModuleRepo.Delete(m.ID);
                return null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while delete IoModule", ex);
                return "Không xóa được bộ IO: " + UserError.Text(ex);
            }
        }

        /// <summary>Danh mục mẫu bộ IO (tbl_io_module_types) để điền sẵn thông số; rỗng nếu chưa có hoặc lỗi.</summary>
        public static List<IoModuleTypeRecord> GetIoModuleTypes()
        {
            try { return IoModuleRepo.GetTypes(); }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while loading IoModuleTypes", ex);
                return new List<IoModuleTypeRecord>();
            }
        }

    }
}
