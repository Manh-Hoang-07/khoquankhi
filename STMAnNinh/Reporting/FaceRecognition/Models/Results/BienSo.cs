using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace STM_KhaiThac_AnNinh.Models.Results
{
    public class BienSoAI
    {
        // constructor
        public BienSoAI()
        {
            bienso = "";
            loaixe = 1;//-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto
            maubien = 0; //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
            gocnghieng = 0;
            rec_x = 0;
            rec_y = 0;
            rec_w = 0;
            rec_h = 0;
            confident = 0;
            idNhanVien = -1;
            tenNhanvien = "";
        }
        public string bienso { get; set; }
        public int loaixe { get; set; }
        public int maubien { get; set; }
        public double gocnghieng { get; set; }
        public int rec_x { get; set; }
        public int rec_y { get; set; }
        public int rec_w { get; set; }
        public int rec_h { get; set; }
        public float confident { get; set; }
        public int idNhanVien { get; set; }
        public string tenNhanvien { get; set; }
    }

    public class LoaiXeAI
    {
        // constructor
        public LoaiXeAI()
        {
            loaixe = "";//car,truck, motor
            rec_x = 0;
            rec_y = 0;
            rec_w = 0;
            rec_h = 0;
            confident = 0;
        }
        public string loaixe { get; set; }
        public int rec_x { get; set; }
        public int rec_y { get; set; }
        public int rec_w { get; set; }
        public int rec_h { get; set; }
        public float confident { get; set; }

    }

    public class HienThiDTGrid_BS
    {
        // trạng thái xử lý / ghi chú (đồng bộ với FillReview trên lưới)
        public int TrangThaiXuLy { get; set; }
        public string GhiChuXuLy { get; set; }

        // giá trị gốc, để file xuất dịch màu / loại xe giống nhau ở mọi báo cáo (PlateCodes)
        public int MauBienCode { get; set; }
        public string VehicleTypeRaw { get; set; }
        public string VehicleColorRaw { get; set; }

        // constructor
        public HienThiDTGrid_BS()
        {
            IdEvent = "-1";
            TenTable = "";

            CamID = 0;
            EventDateTime = DateTime.Now;
            PlateNumber = "";

            VehicleTypeByAI = ""; //LoaiXeOto = "";
            VehicleType = 0;

            MauBien = 0;
            MauBienString = "";
            MauXe = "";
            DauXeDuoiXe = "";

            LogoXe = 0;
            TocDoXe = 0;

            PathImageBienSo = "";
            PathImagePhuongTien = "";
            PathImageToanCanh = "";
            PathImageToanCanhVeHinh = "";

            RecBienSo = "";
            RecPhuongTien = "";
            RecGioiHan = "";

            IsDungDinhDangBS = false;
            XacNhanXoa = false;
            LyDoBoBienSo = "";
            IsDoiChieuThanhCong = false;

            IDDoiTuong = 0;
            HoTenDoiTuong = "";
            DiaChiDoiTuong = "";
            GhiChuDoiTuong = "";
            CanBoLienHe = "";
            ChucVu = "";
            DonVi = "";
            DienThoai = "";
            NamSinhDoiTuong = "";
            BietDanhDoiTuong = "";
            VuViec = "";

            MaSoDiemGS = 0;
            MaSoHuongGS = 0;

            ViTri = "";
            KinhDo = 0.0;
            ViDo = 0.0;

            IPMay = "";

            Confidence = 0;
            Confidence_bs_format = 0;
            Confidence_mau_xe = 0;
            Confidence_loai_xe = 0;
            Confidence_dau_duoi = 0;

            RecognizeTime = 0;
            ReCheckAIBB = 0;

            Base64StringImgBienSo = "";
            Base64StringImgPhuongTien = "";

        }
        public string IdEvent { get; set; }

        public string TenTable { get; set; }

        public int CamID { get; set; }
        public string CameraName { get; set; }   // tên camera theo cấu hình tbl_cameras (y Processing); rỗng = dùng ViTri
        public DateTime EventDateTime { get; set; }
        public string PlateNumber { get; set; }

        public string VehicleTypeByAI { get; set; }
        public int VehicleType { get; set; }

        public int MauBien { get; set; }
        public string MauBienString { get; set; }

        public string MauXe { get; set; }
        public string DauXeDuoiXe { get; set; }

        public int LogoXe { get; set; }
        public int TocDoXe { get; set; }

        public string PathImageBienSo { get; set; }
        public string PathImagePhuongTien { get; set; }
        public string PathImageToanCanh { get; set; }
        public string PathImageToanCanhVeHinh { get; set; }

        public string RecBienSo { get; set; }
        public string RecPhuongTien { get; set; }
        public string RecGioiHan { get; set; }

        public bool IsDungDinhDangBS { get; set; }

        public bool XacNhanXoa { get; set; }
        public string LyDoBoBienSo { get; set; }
        public bool IsDoiChieuThanhCong { get; set; }

        public int IDDoiTuong { get; set; }
        public string HoTenDoiTuong { get; set; }
        public string DiaChiDoiTuong { get; set; }
        public string GhiChuDoiTuong { get; set; }
        public string CanBoLienHe { get; set; }
        public string ChucVu { get; set; }
        public string DonVi { get; set; }
        public string DienThoai { get; set; }
        public string NamSinhDoiTuong { get; set; }
        public string BietDanhDoiTuong { get; set; }
        public string VuViec { get; set; }

        public int MaSoDiemGS { get; set; }
        public int MaSoHuongGS { get; set; }

        public string ViTri { get; set; }
        public double KinhDo { get; set; }
        public double ViDo { get; set; }

        public string IPMay { get; set; }

        public float Confidence { get; set; }
        public float Confidence_bs_format { get; set; }
        public float Confidence_mau_xe { get; set; }
        public float Confidence_loai_xe { get; set; }
        public float Confidence_dau_duoi { get; set; }

        public int RecognizeTime { get; set; }
        public int ReCheckAIBB { get; set; }

        public string Base64StringImgBienSo { get; set; }
        public string Base64StringImgPhuongTien { get; set; }
    }

    public class BienSoLuuES2
    {
        public int CamID { get; set; }
        public DateTime EventDateTime { get; set; }
        public string PlateNumber { get; set; }
        public string VehicleImagePath { get; set; }
        public int RecognizeTime { get; set; }
        public int VehicleType { get; set; }
        public bool XacNhanXoa { get; set; }
        public int MauBien { get; set; }
        public string MauXe { get; set; }
        public string LoaiXeOto { get; set; }
        public int LogoXe { get; set; }
        public int TocDoXe { get; set; }
        public string RecBienSo { get; set; }
        public string RecGioiHan { get; set; }
        public string LyDoBoBienSo { get; set; }
        public int MaSoDiemGS { get; set; }
        public int MaSoHuongGS { get; set; }
        public string IPMay { get; set; }
        public int IDDoiTuong { get; set; }
        public string HoTenDoiTuong { get; set; }
        public string DiaChiDoiTuong { get; set; }
        public string GhiChuDoiTuong { get; set; }
        public string CanBoLienHe { get; set; }
        public string ChucVu { get; set; }
        public string DonVi { get; set; }
        public string DienThoai { get; set; }
        public string NamSinhDoiTuong { get; set; }
        public string BietDanhDoiTuong { get; set; }
        public string VuViec { get; set; }
        public bool IsDoiChieuThanhCong { get; set; }
        public string ViTri { get; set; }
        public float Confidence { get; set; }

        public double KinhDo = 0;
        public double ViDo = 0;
        public int ReCheckAIBB { get; set; }

    }

    public class BienSoLuuES3
    {
        public BienSoLuuES3()
        {
            CamID = 0;
            EventDateTime = DateTime.Now;
            PlateNumber = "";

            PathImageBienSo = "";
            PathImageToanCanh = "";
            PathImageToanCanhVeHinh = "";

            VehicleType = 0;
            MauBien = 0;
            MauXe = "";
            LoaiXeOto = "";
            LogoXe = 0;
            TocDoXe = 0;
            DauXeDuoiXe = "";

            RecBienSo = "";
            RecPhuongTien = "";
            RecGioiHan = "";

            XacNhanXoa = false;
            LyDoBoBienSo = "";
            IsDoiChieuThanhCong = false;


            IDDoiTuong = 0;
            HoTenDoiTuong = "";
            DiaChiDoiTuong = "";
            GhiChuDoiTuong = "";
            CanBoLienHe = "";
            ChucVu = "";
            DonVi = "";
            DienThoai = "";
            NamSinhDoiTuong = "";
            BietDanhDoiTuong = "";
            VuViec = "";

            MaSoDiemGS = 0;
            MaSoHuongGS = 0;

            ViTri = "";
            KinhDo = 0.0;
            ViDo = 0.0;

            IPMay = "";
            Confidence = 0;
            RecognizeTime = 0;
            ReCheckAIBB = 0;
        }


        public int CamID { get; set; }
        public DateTime EventDateTime { get; set; }
        public string PlateNumber { get; set; }

        public string PathImageBienSo { get; set; }
        public string PathImageToanCanh { get; set; }
        public string PathImageToanCanhVeHinh { get; set; }

        public int VehicleType { get; set; }
        public int MauBien { get; set; }
        public string MauXe { get; set; }
        public string DauXeDuoiXe { get; set; }
        public string LoaiXeOto { get; set; }
        public int LogoXe { get; set; }
        public int TocDoXe { get; set; }

        public string RecBienSo { get; set; }
        public string RecPhuongTien { get; set; }
        public string RecGioiHan { get; set; }

        public bool XacNhanXoa { get; set; }
        public string LyDoBoBienSo { get; set; }
        public bool IsDoiChieuThanhCong { get; set; }

        public int IDDoiTuong { get; set; }
        public string HoTenDoiTuong { get; set; }
        public string DiaChiDoiTuong { get; set; }
        public string GhiChuDoiTuong { get; set; }
        public string CanBoLienHe { get; set; }
        public string ChucVu { get; set; }
        public string DonVi { get; set; }
        public string DienThoai { get; set; }
        public string NamSinhDoiTuong { get; set; }
        public string BietDanhDoiTuong { get; set; }
        public string VuViec { get; set; }
        public int MaSoDiemGS { get; set; }
        public int MaSoHuongGS { get; set; }
        public string ViTri { get; set; }
        public double KinhDo { get; set; }
        public double ViDo { get; set; }

        public string IPMay { get; set; }
        public float Confidence { get; set; }
        public int RecognizeTime { get; set; }
        public int ReCheckAIBB { get; set; }

    }

    public class BienSoLuuES
    {
        public BienSoLuuES()
        {
            CamID = 0;
            EventDateTime = DateTime.Now;
            PlateNumber = "";

            VehicleTypeByAI = ""; //LoaiXeOto = "";
            VehicleType = 0;

            MauBien = 0;
            MauXe = "";
            DauXeDuoiXe = "";

            LogoXe = 0;
            TocDoXe = 0;

            PathImageBienSo = "";
            PathImagePhuongTien = "";
            PathImageToanCanh = "";
            PathImageToanCanhVeHinh = "";

            RecBienSo = "";
            RecPhuongTien = "";
            RecGioiHan = "";

            IsDungDinhDangBS = false;
            XacNhanXoa = false;
            LyDoBoBienSo = "";
            IsDoiChieuThanhCong = false;

            IDDoiTuong = 0;
            HoTenDoiTuong = "";
            DiaChiDoiTuong = "";
            GhiChuDoiTuong = "";
            CanBoLienHe = "";
            ChucVu = "";
            DonVi = "";
            DienThoai = "";
            NamSinhDoiTuong = "";
            BietDanhDoiTuong = "";
            VuViec = "";

            MaSoDiemGS = 0;
            MaSoHuongGS = 0;

            ViTri = "";
            KinhDo = 0.0;
            ViDo = 0.0;

            IPMay = "";

            Confidence = 0;
            Confidence_bs_format = 0;
            Confidence_mau_xe = 0;
            Confidence_loai_xe = 0;
            Confidence_dau_duoi = 0;

            RecognizeTime = 0;
            ReCheckAIBB = 0;

            Base64StringImgBienSo = "";
            Base64StringImgPhuongTien = "";
        }


        public int CamID { get; set; }
        public DateTime EventDateTime { get; set; }
        public string PlateNumber { get; set; }

        public string VehicleTypeByAI { get; set; }
        public int VehicleType { get; set; }

        public int MauBien { get; set; }
        public string MauXe { get; set; }
        public string DauXeDuoiXe { get; set; }

        public int LogoXe { get; set; }
        public int TocDoXe { get; set; }

        public string PathImageBienSo { get; set; }
        public string PathImagePhuongTien { get; set; }
        public string PathImageToanCanh { get; set; }
        public string PathImageToanCanhVeHinh { get; set; }

        public string RecBienSo { get; set; }
        public string RecPhuongTien { get; set; }
        public string RecGioiHan { get; set; }

        public bool IsDungDinhDangBS { get; set; }

        public bool XacNhanXoa { get; set; }
        public string LyDoBoBienSo { get; set; }
        public bool IsDoiChieuThanhCong { get; set; }

        public int IDDoiTuong { get; set; }
        public string HoTenDoiTuong { get; set; }
        public string DiaChiDoiTuong { get; set; }
        public string GhiChuDoiTuong { get; set; }
        public string CanBoLienHe { get; set; }
        public string ChucVu { get; set; }
        public string DonVi { get; set; }
        public string DienThoai { get; set; }
        public string NamSinhDoiTuong { get; set; }
        public string BietDanhDoiTuong { get; set; }
        public string VuViec { get; set; }

        public int MaSoDiemGS { get; set; }
        public int MaSoHuongGS { get; set; }

        public string ViTri { get; set; }
        public double KinhDo { get; set; }
        public double ViDo { get; set; }

        public string IPMay { get; set; }

        public float Confidence { get; set; }
        public float Confidence_bs_format { get; set; }
        public float Confidence_mau_xe { get; set; }
        public float Confidence_loai_xe { get; set; }
        public float Confidence_dau_duoi { get; set; }

        public int RecognizeTime { get; set; }
        public int ReCheckAIBB { get; set; }

        public string Base64StringImgBienSo { get; set; }
        public string Base64StringImgPhuongTien { get; set; }


    }

    public class BienSoLuuES_update
    {
        public string PlateNumber { get; set; }
        public bool XacNhanXoa { get; set; }
    }

    /// <summary>Cập nhật khi sửa biển số hoặc lấy lại dữ liệu: ghi kèm cờ định dạng tính theo biển số.</summary>
    public class BienSoLuuES_PlateUpdate : BienSoLuuES_update
    {
        public bool IsDungDinhDangBS { get; set; }
    }

    public class BienSoLuuES_Skip
    {
        public int TocDoXe { get; set; }
        public string ChucVu { get; set; }
    }

    public class BienSoLuuES_Note
    {
        public string LyDoBoBienSo { get; set; }
    }

    public class BienSoLuuES_KiemDuyet
    {
        public int TocDoXe { get; set; }// tuong duong TrangThaiKiemDuyet; -1,0- chua kiem duyet, 1-kiem duyet dung, 2-kiem duyet sai
        public string LyDoBoBienSo { get; set; }// tuong duong GhiChuKiemDuyet
        public string ChucVu { get; set; }// tuong duong NguoiKiemDuyet
    }
}
