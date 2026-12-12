using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_AnNinh.Models.Files
{
    public class FileDuLieu
    {
        public string fileanh { get; set; }
        public int x { get; set; }
        public int y { get; set; }
        public int w { get; set; }
        public int h { get; set; }
        public string ten { get; set; }
        public int id { get; set; }
        public string mau { get; set; }
        public DateTime ngaygio { get; set; }

        // Constructor
        public FileDuLieu()
        {
            fileanh = "";
            x = 0;
            y = 0;
            w = 0;
            h = 0;
            ten = "";
            id = 0;
            mau = "";
            ngaygio = DateTime.Now;
        }

    }

    public class FileChoXoa
    {
        public FileChoXoa()
        {
            fileanh = "";
            fileanhTC = "";
            isCoNDKM = false;
            isCoNDBS = false;
            isCoNDDamDong = false;
            isCoNDChay = false;
            isCoNDVungCam = false;
            isCoNDVuKhi = false;
            isCoNDCamChe = false;
            isCoNDDanhNhau = false;
            isCoNDRoiDi =false;
            ngaygio = DateTime.Now;
        }

        public string fileanh { get; set; }
        public string fileanhTC { get; set; }
        public bool isCoNDKM { get; set; }
        public bool isCoNDBS { get; set; }
        public bool isCoNDDamDong { get; set; }
        public bool isCoNDChay { get; set; }
        public bool isCoNDVungCam { get; set; }
        public bool isCoNDVuKhi { get; set; }
        public bool isCoNDCamChe { get; set; }
        public bool isCoNDDanhNhau { get; set; }
        public bool isCoNDNga { get; set; }
        public bool isCoNDRoiDi { get; set; }
        public DateTime ngaygio { get; set; }
    }

    public class FileAnhDaLuuDuLieu
    {
        public FileAnhDaLuuDuLieu()
        {
            fileanh = "";
            ngaygio = DateTime.Now;
        }
        public string fileanh { get; set; }
        public DateTime ngaygio { get; set; }
    }
}
