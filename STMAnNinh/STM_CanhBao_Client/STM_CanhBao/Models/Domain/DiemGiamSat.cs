using System;
using System.Collections.Generic;
using System.Text;
using STM_CanhBao.Core.Common;

namespace STM_CanhBao.Models.Domain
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
        private TenLoaiGiamSat loaiGiamSat = TenLoaiGiamSat.TocDo;//quy dinh, 1 la Toc Do, 2 la Den Do, 3 dung do, 4 tram thu phi (Bien so den)
        public TenLoaiGiamSat LoaiGiamSat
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
    }
}
