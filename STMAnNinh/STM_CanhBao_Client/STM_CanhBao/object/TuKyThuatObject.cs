using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;

namespace STM_CanhBao
{
    public class TuKyThuatObject
    {
        // Constructor
        public TuKyThuatObject()
        {
            ID = -1;
            MaTu = 0;
            ViTri = "";

            IPIOAdam = "";
            TenBoBaoDong1 = "";
            InputIOBaoDong1 = 0;
            TenBoBaoDong2 = "";
            InputIOBaoDong2 = 0;
            TenBoBaoDong3 = "";
            InputIOBaoDong3 = 0;

            TenBoBaoDong4 = "";
            InputIOBaoDong4 = 0;
            TenBoBaoDong5 = "";
            InputIOBaoDong5 = 0;

            IPCam1 = "";
            TenCam1 = "";
            IPCam2 = "";
            TenCam2 = "";
            IPCam3 = "";
            TenCam3 = "";
            IPCam4 = "";
            TenCam4 = "";
            IPCam5 = "";
            TenCam5 = "";
            IPCam6 = "";
            TenCam6 = "";
            listDataMQTT = new ConcurrentQueue<string>();
        }

        public int ID { get; set; }

        public int MaTu { get; set; }
        public string ViTri { get; set; }

        public string IPIOAdam { get; set; }
        public string TenBoBaoDong1 { get; set; }
        public int InputIOBaoDong1 { get; set; }
        public string TenBoBaoDong2 { get; set; }
        public int InputIOBaoDong2 { get; set; }
        public string TenBoBaoDong3 { get; set; }
        public int InputIOBaoDong3 { get; set; }

        public string TenBoBaoDong4 { get; set; }
        public int InputIOBaoDong4 { get; set; }

        public string TenBoBaoDong5 { get; set; }
        public int InputIOBaoDong5 { get; set; }

        public string IPCam1 { get; set; }
        public string TenCam1 { get; set; }
        public string IPCam2 { get; set; }
        public string TenCam2 { get; set; }
        public string IPCam3 { get; set; }
        public string TenCam3 { get; set; }
        public string IPCam4 { get; set; }
        public string TenCam4 { get; set; }
        public string IPCam5 { get; set; }
        public string TenCam5 { get; set; }
        public string IPCam6 { get; set; }
        public string TenCam6 { get; set; }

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
