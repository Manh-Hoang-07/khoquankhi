using System;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh
{
    public class NhanVien
    {
        // constructor
        public NhanVien()
        {
            ID = -1;
            HoTen = "";
            DienThoai = "";
            DiaChi = "";
            MaSoNhanVien = "";
            PhongBan = "";
            ChucVu = "";
            Nhom = "";
            GhiChu = "";
            ThongTinKhuonMat = new List<JsonAnhKhuonMat>();
            IsKhoaNhanVien = false;
            FileAnhKhuonMatChinh = "";
            GioiTinh = 0;//0 là chưa xác định, 1 là nam, 2 là nữ
            ADAcount = "";
            IsGioiHanMoCua = false;
            ListIndexCameraMoCua = "";
            IDLichMoCua = -1;
            NguongChonTrackbarDoiChieu = -1;//-1 là lấy theo giới hạn chung
            SoLanNhanDangLapLai = 1;
            NamSinh = "";
            BietDanh = "";
            VuViec = "";
            DonViCanCanhBao = "";
            BienSo = "";
        }

        public Int64 ID { get; set; }
        public string HoTen { get; set; }
        public string DienThoai { get; set; }
        public string DiaChi { get; set; }
        public string MaSoNhanVien { get; set; }
        public string PhongBan { get; set; }
        public string ChucVu { get; set; }
        public string Nhom { get; set; }
        public string GhiChu { get; set; }
        public List<JsonAnhKhuonMat> ThongTinKhuonMat { get; set; }
        public bool IsKhoaNhanVien { get; set; }
        public string FileAnhKhuonMatChinh { get; set; }
        public int GioiTinh { get; set; }
        public string ADAcount { get; set; }
        public bool IsGioiHanMoCua { get; set; }
        public string ListIndexCameraMoCua { get; set; }
        public int IDLichMoCua { get; set; }
        public int NguongChonTrackbarDoiChieu { get; set; }
        public int SoLanNhanDangLapLai { get; set; }
        public string NamSinh { get; set; }
        public string BietDanh { get; set; }
        public string VuViec { get; set; }
        public string DonViCanCanhBao { get; set; }
        public string BienSo { get; set; }


    }
}
