using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.DoiTuong
{
    public class DiemGS
    {

        // Constructor
        public DiemGS()
        {
            ID = 0;
            MaSoDiemGS = 0 ;
            TenDiemGS = "";
            MoTaDiemGS = "";
            MaSoHuongGS= 0 ;
            MoTaHuongGS = "";
            DonViQuanLy = "";
            GhiChu = "";
            TenTinhThanh = "" ;
            TenQuanHuyen = "";
            TenPhuongXa = "";
            TenTuyenDuong = "";

            DiaChiGPSGoogle = "";
            ToaDoGPS = "" ;
            KinhDo = 0.0;
            ViDo = 0.0;
            AnhBanDo = null;
            CoChuGPS =0;

            DonViKhaiThac = "" ;
            IPDiemGiamSat = "" ;
            IPMayVMS = "";
            IPMayXuLy = "";
            ThuMucLuuAnh = "";
            TrangThaiSuDung =0;
        }
        public int ID { get; set; }

        public int MaSoDiemGS { get; set; }
        public string TenDiemGS { get; set; }
        public string MoTaDiemGS { get; set; }
        public int MaSoHuongGS { get; set; }
        public string MoTaHuongGS { get; set; }
        public string DonViQuanLy { get; set; }
        public string GhiChu { get; set; }
        public string TenTinhThanh { get; set; }
        public string TenQuanHuyen { get; set; }
        public string TenPhuongXa { get; set; }
        public string TenTuyenDuong { get; set; }

        public string DiaChiGPSGoogle { get; set; }
        public string ToaDoGPS { get; set; }
        public double KinhDo { get; set; }
        public double ViDo { get; set; }
        public Image AnhBanDo { get; set; }
        public int CoChuGPS { get; set; }

        public string DonViKhaiThac { get; set; }
        public string IPDiemGiamSat { get; set; }
        public string IPMayVMS { get; set; }
        public string IPMayXuLy { get; set; }
        public string ThuMucLuuAnh { get; set; }
        public int TrangThaiSuDung { get; set; }

    }
}
