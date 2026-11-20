using System;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh
{
    public class Role
    {
        // Constructor
        public Role()
        {

            ID = 0;
            RoleName = "";
            GhiChu = "";
            QuanLyNguoiDung = false;
            CauHinhHeThong = false;
            BaoCaoLog = false;
            BaoCaoThongKe = false;
            BaoCaoWeb = false;
            QuanLyNhanVien = "";
            BCSuKien = "";
            BCAnhThumbnail = "";
            BCDoiChieu = "";

        }

        public int ID { get; set; }
        public string RoleName { get; set; }
        public string GhiChu { get; set; }
        public bool QuanLyNguoiDung { get; set; }
        public bool CauHinhHeThong { get; set; }
        public bool BaoCaoLog { get; set; }
        public bool BaoCaoThongKe { get; set; }
        public bool BaoCaoWeb { get; set; }
        public string QuanLyNhanVien { get; set; }
        public string BCSuKien { get; set; }
        public string BCAnhThumbnail { get; set; }
        public string BCDoiChieu { get; set; }

    }
}
