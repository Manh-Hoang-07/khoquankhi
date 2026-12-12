using System;
using System.Collections.Generic;
using STM_KhaiThac_AnNinh.Models.Domain;
using Pg;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>Chuyển đổi giữa đối tượng giao diện (TuKyThuatObject, IoModuleObject, MayTinhObject) và bản ghi của repository (tủ kỹ thuật, máy tính giám sát).</summary>
    public static class CabinetMap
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

        public static TuKyThuatObject ToObject(CabinetDetail d)
        {
            var o = new TuKyThuatObject
            {
                ID = (int)d.Cabinet.Id,
                MaTu = d.Cabinet.CabinetCode,
                ViTri = S(d.Cabinet.Location)
            };
            foreach (AlarmPointRecord a in d.AlarmPoints)
                o.AlarmPoints.Add(new AlarmPointObject { ID = (int)a.Id, IoModuleID = (int)a.IoModuleId, Channel = a.InputChannel, Name = S(a.Name) });
            foreach (CabinetCameraRecord c in d.Cameras)
                o.Cameras.Add(new CabinetCameraObject { Name = S(c.Name), IP = S(c.Ip) });
            return o;
        }

        public static CabinetDetail ToDetail(TuKyThuatObject o)
        {
            var d = new CabinetDetail();
            d.Cabinet = new CabinetRecord { Id = o.ID, CabinetCode = o.MaTu, Location = S(o.ViTri) };
            foreach (AlarmPointObject a in o.AlarmPoints)
                d.AlarmPoints.Add(new AlarmPointRecord { IoModuleId = a.IoModuleID, InputChannel = a.Channel, Name = S(a.Name) });
            foreach (CabinetCameraObject c in o.Cameras)
                d.Cameras.Add(new CabinetCameraRecord { Name = S(c.Name), Ip = S(c.IP) });
            return d;
        }

        public static MayTinhObject ToObject(MonitoredComputerRecord r)
        {
            return new MayTinhObject
            {
                ID = (int)r.Id,
                MaSo = r.ComputerCode,
                TenMayTinh = S(r.ComputerName),
                IPMayTinh = S(r.ComputerIp),
                ThoiGianUpdate = r.UpdatedAt,
                trangThaiCPU = S(r.CpuStatus),
                trangThaiRam = S(r.RamStatus),
                trangThaiDownload = S(r.DownloadStatus),
                trangThaiUpload = S(r.UploadStatus),
                trangThaiOssd = S(r.SsdDiskStatus),
                trangThaiOdata = S(r.DataDiskStatus),
                tenPM1 = S(r.Software1Name), trangThaiPM1 = S(r.Software1Status),
                tenPM2 = S(r.Software2Name), trangThaiPM2 = S(r.Software2Status),
                tenPM3 = S(r.Software3Name), trangThaiPM3 = S(r.Software3Status),
            };
        }
    }
}
