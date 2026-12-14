using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core
{
    public partial class Configuration
    {
        /// <summary>Thêm (ID &lt;= 0) hoặc sửa bộ IO. Trả null nếu thành công, ngược lại là thông báo lỗi cho người dùng.</summary>
        public string SaveIoModule(IoModuleObject m)
        {
            if (m.IsSerial)
            {
                if (m.ComPort < 1 || m.ComPort > 256) return Lang.T("Chọn cổng COM của bộ IO.");
                if (m.BaudRate < 110) return Lang.T("Tốc độ baud không hợp lệ.");
                if (m.IP == null) m.IP = "";
            }
            else
            {
                if (string.IsNullOrWhiteSpace(m.IP)) return Lang.T("Nhập IP của bộ IO.");
                if (m.Port < 1 || m.Port > 65535) return Lang.T("Cổng phải từ 1 đến 65535.");
            }
            if (m.UnitId < 0 || m.UnitId > 255) return Lang.T("Địa chỉ thiết bị phải từ 0 đến 255.");
            if (m.ChannelCount < 1 || m.ChannelCount > 64) return Lang.T("Số kênh đầu vào phải từ 1 đến 64.");
            if (m.DoCount < 0 || m.DoCount > 64) return Lang.T("Số kênh đầu ra phải từ 0 đến 64.");
            if (m.DiAddress < 1 || m.DoAddress < 1) return Lang.T("Địa chỉ đầu vào / đầu ra tính từ 1.");
            try
            {
                if (m.IsSerial ? Repo.IoModules.ComExists(m.ComPort, m.UnitId, m.ID > 0 ? m.ID : 0)
                               : Repo.IoModules.IpExists(m.IP, m.Port, m.ID > 0 ? m.ID : 0))
                    return m.IsSerial ? Lang.T("Cổng COM và địa chỉ thiết bị này đã có trong danh sách bộ IO.") : Lang.T("IP này đã có trong danh sách bộ IO.");

                IoModuleRecord rec = CabinetMap.ToRecord(m);
                if (m.ID > 0)
                {
                    if (!Repo.IoModules.Update(rec)) return Lang.T("Không tìm thấy bộ IO để sửa.");
                }
                else
                {
                    m.ID = (int)Repo.IoModules.Insert(rec);
                }
                return null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while save IoModule", ex);
                return Lang.T("Không lưu được bộ IO: ") + ex.Message;
            }
        }

        /// <summary>Xóa bộ IO. Trả null nếu thành công; không cho xóa khi còn điểm báo động đang dùng.</summary>
        public string DeleteIoModule(IoModuleObject m)
        {
            try
            {
                int alarms = Repo.IoModules.CountAlarmPoints(m.ID);
                if (alarms > 0)
                    return Lang.T("Không xóa được: ") + alarms + Lang.T(" điểm báo động của ") + Repo.IoModules.CountCabinets(m.ID) + Lang.T(" tủ đang dùng bộ IO này. Chuyển hoặc xóa các điểm báo động đó ở form Tủ kỹ thuật trước.");
                int loa = Repo.IoModules.CountSpeakerRelays(m.ID);
                if (loa > 0)
                    return Lang.T("Không xóa được: ") + loa + Lang.T(" loại cảnh báo đang bật loa qua bộ IO này. Đổi ở CMS-AIS (Tùy chọn → Gửi cảnh báo qua loa → Thiết lập) trước.");
                Repo.IoModules.Delete(m.ID);
                return null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while delete IoModule", ex);
                return Lang.T("Không xóa được bộ IO: ") + ex.Message;
            }
        }

        /// <summary>Danh mục mẫu bộ IO (tbl_io_module_types) để điền sẵn thông số; rỗng nếu chưa có hoặc lỗi.</summary>
        public List<IoModuleTypeRecord> GetIoModuleTypes()
        {
            try { return Repo.IoModules.GetTypes(); }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while loading IoModuleTypes", ex);
                return new List<IoModuleTypeRecord>();
            }
        }

        public void DisplayIoModules(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                Color backColor = Color.White;
                for (int i = 0; i < ioModules.Count; i++)
                {
                    IoModuleObject m = ioModules[i];
                    dataGridView.Rows.Add((i + 1).ToString(), m.ID.ToString(), m.Name, m.Endpoint, m.ModuleType, m.ChannelCount + " / " + m.DoCount);
                    backColor = i % 2 == 0 ? Color.Beige : Color.White;
                    dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while display IoModules", ex);
            }
        }
    }
}
