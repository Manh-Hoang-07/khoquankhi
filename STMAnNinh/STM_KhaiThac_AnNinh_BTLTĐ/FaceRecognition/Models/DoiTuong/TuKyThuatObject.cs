using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;

namespace STM_KhaiThac_AnNinh.Models.DoiTuong
{
    /// <summary>Bộ IO (vd Adam-6060): khai báo riêng, tủ kỹ thuật chỉ tham chiếu.</summary>
    public class IoModuleObject
    {
        public IoModuleObject()
        {
            ID = -1;
            Name = "";
            IP = "";
            Port = 502;
            ModuleType = "";
            ChannelCount = 6;
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string IP { get; set; }
        public int Port { get; set; }
        public string ModuleType { get; set; }
        public int ChannelCount { get; set; }

        public string DisplayName
        {
            get { return ToString(); }
        }

        public override string ToString()
        {
            return string.IsNullOrEmpty(Name) ? IP : Name;
        }
    }

    /// <summary>Điểm báo động của tủ: tên + kênh input trên 1 bộ IO.</summary>
    public class AlarmPointObject
    {
        public AlarmPointObject()
        {
            ID = -1;
            IoModuleID = -1;
            Channel = 0;
            Name = "";
        }

        public int ID { get; set; }
        public int IoModuleID { get; set; }
        public int Channel { get; set; }
        public string Name { get; set; }
    }

    /// <summary>Camera của tủ.</summary>
    public class CabinetCameraObject
    {
        public CabinetCameraObject()
        {
            Name = "";
            IP = "";
        }

        public string Name { get; set; }
        public string IP { get; set; }
    }

    public class TuKyThuatObject
    {
        // Constructor
        public TuKyThuatObject()
        {
            ID = -1;
            MaTu = 0;
            ViTri = "";
            AlarmPoints = new List<AlarmPointObject>();
            Cameras = new List<CabinetCameraObject>();
            listDataMQTT = new ConcurrentQueue<string>();
        }

        public int ID { get; set; }

        public int MaTu { get; set; }
        public string ViTri { get; set; }

        /// <summary>Các điểm báo động của tủ (số lượng tùy ý).</summary>
        public List<AlarmPointObject> AlarmPoints { get; set; }
        /// <summary>Các camera của tủ (số lượng tùy ý).</summary>
        public List<CabinetCameraObject> Cameras { get; set; }

        /// <summary>Hàng đợi bản tin MQTT nhận từ Server cho tủ này.</summary>
        public ConcurrentQueue<string> listDataMQTT { get; set; }
    }

    public class MayTinhObject
    {
        // Constructor
        public MayTinhObject()
        {
            ID = -1;
            MaSo = 0;
            TenMayTinh = "";
            ThoiGianUpdate = DateTime.Now;
            IPMayTinh = "";
            trangThaiCPU = "";
            trangThaiRam = "";
            trangThaiDownload = "";
            trangThaiUpload = "";
            trangThaiOssd = "";
            trangThaiOdata = "";

            tenPM1 = "";
            trangThaiPM1 = "";
            tenPM2 = "";
            trangThaiPM2 = "";
            tenPM3 = "";
            trangThaiPM3 = "";
            listDataMQTT = new ConcurrentQueue<string>();
        }

        public int ID { get; set; }
        public int MaSo { get; set; }
        public string TenMayTinh { get; set; }
        public DateTime ThoiGianUpdate { get; set; }
        public string IPMayTinh { get; set; }
        public string trangThaiCPU { get; set; }
        public string trangThaiRam { get; set; }
        public string trangThaiDownload { get; set; }
        public string trangThaiUpload { get; set; }
        public string trangThaiOssd { get; set; }
        public string trangThaiOdata { get; set; }

        public string tenPM1 { get; set; }
        public string trangThaiPM1 { get; set; }
        public string tenPM2 { get; set; }
        public string trangThaiPM2 { get; set; }
        public string tenPM3 { get; set; }
        public string trangThaiPM3 { get; set; }

        public ConcurrentQueue<string> listDataMQTT { get; set; }
    }
}
