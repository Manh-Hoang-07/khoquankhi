using System;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh
{
    public class User
    {
        // Constructor
        public User()
        {
            ID = 0;
            Name = "";
            Login = "";
            Password = "";
            IdNhomUser = 0;
            Description = "";
            QuanLyNguoiDung = false;
            CauHinhHeThong = false;
            BaoCaoLog = false;
            BaoCaoThongKe = false;
            BaoCaoWeb = false;
            QuanLyNhanVien = "";
            BCSuKien = "";
            BCAnhThumbnail = "";
            BCDoiChieu = "";
            WebLogin = "";
            WebPassword = "";
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public int IdNhomUser { get; set; }
        public string Description { get; set; }        
        public bool QuanLyNguoiDung { get; set; }        
        public bool CauHinhHeThong { get; set; }        
        public bool BaoCaoLog { get; set; }        
        public bool BaoCaoThongKe { get; set; }
        public bool BaoCaoWeb { get; set; }
        public string QuanLyNhanVien { get; set; }
        public string BCSuKien { get; set; }
        public string BCAnhThumbnail { get; set; }
        public string BCDoiChieu { get; set; }
        public string WebLogin { get; set; }
        public string WebPassword { get; set; }

    }
}
