using System;
using System.Collections.Generic;
using System.Text;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Models.Domain
{
    public class NhanVien
    {


        public Int64 ID { get; set; }
        public string MaDinhDanh { get; set; }
        public string HoTen { get; set; }
        public string NamSinh { get; set; }
        public int GioiTinh { get; set; }
        public string DienThoai { get; set; }
        public string DiaChi { get; set; }
        public string MaSoNhanVien { get; set; }
        public string ChucVu { get; set; }
        public string PhongBan { get; set; }
        public string DonVi { get; set; }
        public string GhiChu { get; set; }
        public string FileAnhKhuonMatChinh { get; set; }
        public List<JsonAnhKhuonMat> ThongTinKhuonMat { get; set; }
        public int NguongChonTrackbarDoiChieu { get; set; }
        public int GioiHanDiemDoiChieu { get; set; }
        public int SoLanNhanDangLapLai { get; set; }
        public bool KhongSoSanhSaiLech { get; set; }
        public bool IsKhoaNhanVien { get; set; }
        public bool IsGioiHanMoCua { get; set; }
        public string ListIndexCameraMoCua { get; set; }
        public int IDLichMoCua { get; set; }
        public string ADAcount { get; set; }
        public string BienSo { get; set; }
        public string BietDanh { get; set; }
        public string VuViec { get; set; }
        public string Nhom { get; set; }
        public DateTime NgayPhatLenhTruyTim { get; set; }
        public string DonViTruyTim { get; set; }
        public string LyDoTruyTim { get; set; }
        public string DonViCanCanhBao { get; set; }
        public int BlackList { get; set; }
        public string BlackListGroupName { get; set; }
        public int WhiteList { get; set; }
        public string WhiteListGroupName { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }

        // constructor
        public NhanVien()
        {
            ID = -1;
            MaDinhDanh = "";
            HoTen = "";
            GioiTinh = 0;   //0 là chưa xác định, 1 là nam, 2 là nữ
            NamSinh = "";
            DienThoai = "";
            DiaChi = "";
            MaSoNhanVien = "";
            ChucVu = "";
            PhongBan = "";
            DonVi = "";
            GhiChu = "";
            FileAnhKhuonMatChinh = "";
            ThongTinKhuonMat = new List<JsonAnhKhuonMat>();
            NguongChonTrackbarDoiChieu = -1;//-1 là lấy theo giới hạn chung
            GioiHanDiemDoiChieu = -1;
            SoLanNhanDangLapLai = 1;
            KhongSoSanhSaiLech = false;
            IsKhoaNhanVien = false;
            IsGioiHanMoCua = false;
            ListIndexCameraMoCua = "";
            IDLichMoCua = -1;
            ADAcount = "";
            BienSo = "";
            BietDanh = "";
            VuViec = "";
            Nhom = "";
            NgayPhatLenhTruyTim = DateTime.Now.Date;
            DonViTruyTim = "";
            LyDoTruyTim = "";
            DonViCanCanhBao = "";
            BlackList = 0;
            BlackListGroupName = "";
            WhiteList = 0;
            WhiteListGroupName = "";
            Status = 0;
            Description = "";
        }
    }
}
