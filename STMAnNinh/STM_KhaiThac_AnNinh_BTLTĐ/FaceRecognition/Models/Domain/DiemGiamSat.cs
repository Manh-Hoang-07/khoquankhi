using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.Domain
{
    public class DiemGiamSat
    {
        // Constructor
        public DiemGiamSat()
        {

        }

        // ID property
        private int id = 0;
        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        // Loai giam sat
        private int loaiGiamSat = 0;//quy dinh, 0 la Toc Do, 1 la Den Do
        public int LoaiGiamSat
        {
            get { return loaiGiamSat; }
            set { loaiGiamSat = value; }
        }

        // Loi giam sat
        private string loiGiamSat = "";
        public string LoiGiamSat
        {
            get { return loiGiamSat; }
            set { loiGiamSat = value; }
        }

        // Ma so Diem Giam Sat
        private int masoDiemGS = 0;
        public int MaSoDiemGS
        {
            get { return masoDiemGS; }
            set { masoDiemGS = value; }
        }

        // Ten Diem Giam Sat
        public string TenDiemGS { get; set; }

        // Mo ta Diem Giam Sat
        private string motaDiemGS = "";
        public string MoTaDiemGS
        {
            get { return motaDiemGS; }
            set { motaDiemGS = value; }
        }

        // Ma so Huong Giam Sat
        private int masoHuongGS = 0;
        public int MaSoHuongGS
        {
            get { return masoHuongGS; }
            set { masoHuongGS = value; }
        }

        // Mo ta Huong Giam Sat
        private string motaHuongGS = "";
        public string MoTaHuongGS
        {
            get { return motaHuongGS; }
            set { motaHuongGS = value; }
        }

        // Thanh pho, tinh
        private string thanhPhoTinh = "";
        public string ThanhPhoTinh
        {
            get { return thanhPhoTinh; }
            set { thanhPhoTinh = value; }
        }

        // Don vi quanLy
        private string donViQuanLy = "";
        public string DonViQuanLy
        {
            get { return donViQuanLy; }
            set { donViQuanLy = value; }
        }
        private string tenMayBatViPham = "";
        public string TenMayBatViPham
        {
            get { return tenMayBatViPham; }
            set { tenMayBatViPham = value; }
        }
        private Image anhBanDo = null;
        public Image AnhBanDo
        {
            get { return anhBanDo; }
            set { anhBanDo = value; }
        }
        // Ghi chu
        private string ghiChu = "";
        public string GhiChu
        {
            get { return ghiChu; }
            set { ghiChu = value; }
        }

        // IP diem giam sat
        private string IPDiemgiamsat = "";
        public string IPDiemGiamSat
        {
            get { return IPDiemgiamsat; }
            set { IPDiemgiamsat = value; }
        }

        // Thu muc luu anh may xu ly
        private string Thumucluuanh = "";
        public string ThuMucLuuAnh
        {
            get { return Thumucluuanh; }
            set { Thumucluuanh = value; }
        }
        private string toaDoGPS = "";
        public string ToaDoGPS
        {
            get { return toaDoGPS; }
            set { toaDoGPS = value; }
        }
        private int coChuGPS = 0;
        public int CoChuGPS
        {
            get { return coChuGPS; }
            set { coChuGPS = value; }
        }
        private string diachiGPSGoogle = "";
        public string DiachiGPSGoogle
        {
            get { return diachiGPSGoogle; }
            set { diachiGPSGoogle = value; }
        }

        // IP may xu ly
        private string ipMayXuLy = "";
        public string IPMayXuLy
        {
            get { return ipMayXuLy; }
            set { ipMayXuLy = value; }
        }
        private int donViKhaiThac = 0;//0-PC08, 1-CA Thành phố
        public int DonViKhaiThac
        {
            get { return donViKhaiThac; }
            set { donViKhaiThac = value; }
        }

        private Int64 countViPhams = 0;
        public Int64 CountViPhams
        {
            get { return countViPhams; }
            set { countViPhams = value; }
        }

        private Int64 countCanhBaos = 0;
        public Int64 CountCanhBaos
        {
            get { return countCanhBaos; }
            set { countCanhBaos = value; }
        }
        private string kinhDo = "";
        public string KinhDo
        {
            get { return kinhDo; }
            set { kinhDo = value; }
        }
        private string viDo = "";
        public string ViDo
        {
            get { return viDo; }
            set { viDo = value; }
        }
        private string ipMayVMS = "";
        public string IPMayVMS
        {
            get { return ipMayVMS; }
            set { ipMayVMS = value; }
        }

        private Int64 gioiHanLuuLuong = 0;
        public Int64 GioiHanLuuLuong
        {
            get { return gioiHanLuuLuong; }
            set { gioiHanLuuLuong = value; }
        }
    }
}
