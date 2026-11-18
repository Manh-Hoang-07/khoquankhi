using System;
using System.Collections.Generic;
using System.Text;

namespace STM_CanhBao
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
            IdNhomUser = -1;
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
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        /// <summary>Id vai trò của người dùng (-1 nếu chưa có).</summary>
        public int IdNhomUser { get; set; }
        /// <summary>Vai trò hệ thống (không cho xóa người dùng thuộc vai trò này).</summary>
        public bool IsSystemRole { get; set; }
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

    }
}
