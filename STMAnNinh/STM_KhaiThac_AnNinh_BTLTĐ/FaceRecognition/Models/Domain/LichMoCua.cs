using System;
using System.Collections.Generic;
using System.Text;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Models.Domain
{
    public class LichMoCua
    {
        // constructor
        public LichMoCua()
        {
            ID = -1;
            TenLich = "";
            NgayGio = DateTime.Now;
            NguoiLapLich = "";
            IsActive = false;
            ListLichThu2 = new List<JsonLichMoCua>();
            ListLichThu3 = new List<JsonLichMoCua>();
            ListLichThu4 = new List<JsonLichMoCua>();
            ListLichThu5 = new List<JsonLichMoCua>();
            ListLichThu6 = new List<JsonLichMoCua>();
            ListLichThu7 = new List<JsonLichMoCua>();
            ListLichChuNhat = new List<JsonLichMoCua>();
            GhiChu = "";
        }

        public int ID { get; set; }
        public string TenLich { get; set; }
        public DateTime NgayGio { get; set; }
        public string NguoiLapLich { get; set; }
        public bool IsActive { get; set; }
        public List<JsonLichMoCua> ListLichThu2 { get; set; }
        public List<JsonLichMoCua> ListLichThu3 { get; set; }
        public List<JsonLichMoCua> ListLichThu4 { get; set; }
        public List<JsonLichMoCua> ListLichThu5 { get; set; }
        public List<JsonLichMoCua> ListLichThu6 { get; set; }
        public List<JsonLichMoCua> ListLichThu7 { get; set; }
        public List<JsonLichMoCua> ListLichChuNhat { get; set; }
        public string GhiChu { get; set; }
    }
}
