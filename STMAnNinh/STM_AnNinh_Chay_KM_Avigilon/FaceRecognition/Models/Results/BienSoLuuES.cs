using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using STM_AnNinh.Models.AI;

namespace STM_AnNinh.Models.Results
{
    public class ObjectBS_ElasticSearch
    {
        public ObjectBS_ElasticSearch()
        {
            fileAnhGoc = "";
            ngayGio = DateTime.Now;
            CamID = 0;

            plateNumber = "";
            VehicleTypeByAI = "";   //car,truck, motor, bus
            VehicleType = 0;        //(-1)- xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto

            mauBien = 0;            //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
            mauXe = "";
            dauduoi = "";

            isBlackOnWhite = true;
            recognizeTime = 0;
            lyDoBoBienSo = "";

            recBienSo = Rectangle.Empty;
            recPhuongTien = Rectangle.Empty;
            recGioiHan = Rectangle.Empty;
            pathImageToanCanh2 = "";
            pathImageBienSo = "";
            pathImagePhuongTien = "";
            pathImageToanCanh = "";
            pathImageToanCanhVeHinh = "";

            confidence = 0f;
            confidence_bs_format = 0f;
            confidence_vehicletype = 0f;
            confidence_mx = 0f;
            confidence_dauduoi = 0f;

            base64StringImgBienSo = "";
            base64StringImgPhuongTien = "";

            chiTietJsonBienSoAI = new List<BienSoAI>();
            chiTietJsonLoaiXeAI = new List<LoaiXeAI>();
            traLoiFull_AI = "";

            isCoBienSoDen = false;
            countViPham = 1;
        }
        public string fileAnhGoc { get; set; }
        public DateTime ngayGio { get; set; }
        public int CamID { get; set; }

        public string plateNumber { get; set; }
        public string VehicleTypeByAI { get; set; }
        public int VehicleType { get; set; } 

        public int mauBien { get; set; }
        public string mauXe { get; set; }
        public string dauduoi { get; set; }

        public bool isBlackOnWhite { get; set; }
        public int recognizeTime { get; set; }
        public string lyDoBoBienSo { get; set; }

        public Rectangle recBienSo { get; set; }
        public Rectangle recPhuongTien { get; set; }
        public Rectangle recGioiHan{ get; set; }

        public string pathImageBienSo { get; set; }
        public string pathImagePhuongTien { get; set; }
        public string pathImageToanCanh { get; set; }
        public string pathImageToanCanh2 { get; set; }
        public string pathImageToanCanhVeHinh { get; set; }

        public float confidence { get; set; }
        public float confidence_bs_format { get; set; }
        public float confidence_vehicletype { get; set; }
        public float confidence_mx { get; set; }
        public float confidence_dauduoi { get; set; }

        public string base64StringImgBienSo { get; set; }
        public string base64StringImgPhuongTien { get; set; }

        public List<BienSoAI> chiTietJsonBienSoAI { get; set; }
        public List<LoaiXeAI> chiTietJsonLoaiXeAI { get; set; }
        public string traLoiFull_AI { get; set; }
        public bool isCoBienSoDen { get; set; }
        public int countViPham { get; set; }
    }

    public class BienSoLuuES
    {
        public BienSoLuuES()
        {
            CamID = 0;
            EventDateTime = "";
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
            PathImageToanCanh2 = "";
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

            RegVehicleID = 0;
            RegVehicleType = "";
            RegVehicleColor = "";
            RegVehicleBrand = "";
            RegVehicleModel = "";
            RegVehicleGroup = "";
            RegVehicleDetailInfo = "";
            RegOwnerCode = "";
            RegOwnerName = "";
            RegOwnerBirthday = "";
            RegOwnerSex = 0;
            RegOwnerPhone = "";
            RegOwnerAddress = "";
            RegOwnerGroup = "";
            RegOwnerCompany = "";
            RegOwnerDepartment = "";
            RegOwnerDetailInfo = "";
            RegNhom = "";
            RegNgayPhatLenhTim = "";
            RegDonViTruyTim = "";
            RegLyDoTruyTim = "";
            RegDonViCanCanhBao = "";
            RegBlackList = 0;
            RegBlackListGroupName = "";
            RegWhiteList = 0;
            RegWhiteListGroupName = "";
            RegStatus = 0;
            RegDescription = "";
        }

        public int CamID { get; set; }
        public string EventDateTime { get; set; }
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
        public string PathImageToanCanh2 { get; set; }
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

        public int RegVehicleID { get; set; }
        public string RegVehicleType { get; set; }
        public string RegVehicleColor { get; set; }
        public string RegVehicleBrand { get; set; }
        public string RegVehicleModel { get; set; }
        public string RegVehicleGroup { get; set; }
        public string RegVehicleDetailInfo { get; set; }
        public string RegOwnerCode { get; set; }
        public string RegOwnerName { get; set; }
        public string RegOwnerBirthday { get; set; }
        public int RegOwnerSex { get; set; }

        public string RegOwnerPhone { get; set; }
        public string RegOwnerAddress { get; set; }
        public string RegOwnerGroup { get; set; }
        public string RegOwnerCompany { get; set; }
        public string RegOwnerDepartment { get; set; }
        public string RegOwnerDetailInfo { get; set; }
        public string RegNhom { get; set; }
        public string RegNgayPhatLenhTim { get; set; }
        public string RegDonViTruyTim { get; set; }
        public string RegLyDoTruyTim { get; set; }
        public string RegDonViCanCanhBao { get; set; }
        public int RegBlackList { get; set; }
        public string RegBlackListGroupName { get; set; }
        public int RegWhiteList { get; set; }
        public string RegWhiteListGroupName { get; set; }
        public int RegStatus { get; set; }
        public string RegDescription { get; set; }
    }

    // cập nhật một phần khi xử lý / ghi chú sự kiện biển số (TocDoXe: 1 đã xử lý, 2 bỏ qua; ChucVu: người xử lý; LyDoBoBienSo: ghi chú)
    public class BienSoLuuES_KiemDuyet
    {
        public int TocDoXe { get; set; }
        public string LyDoBoBienSo { get; set; }
        public string ChucVu { get; set; }
    }

    public class BienSoLuuES_Skip
    {
        public int TocDoXe { get; set; }
        public string ChucVu { get; set; }
    }

    /// <summary>Xóa tạm / khôi phục một sự kiện biển số.</summary>
    public class BienSoLuuES_Delete
    {
        public bool XacNhanXoa { get; set; }
    }

    public class BienSoLuuES_Note
    {
        public string LyDoBoBienSo { get; set; }
    }

    public class BienSoLuuES2
    {
        public BienSoLuuES2()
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
            PathImageToanCanh2 = "";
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

            RegVehicleID = 0;
            RegVehicleType = "";
            RegVehicleColor = "";
            RegVehicleBrand = "";
            RegVehicleModel = "";
            RegVehicleGroup = "";
            RegVehicleDetailInfo = "";
            RegOwnerCode = "";
            RegOwnerName = "";
            RegOwnerBirthday = "";
            RegOwnerSex = 0;
            RegOwnerPhone = "";
            RegOwnerAddress = "";
            RegOwnerGroup = "";
            RegOwnerCompany = "";
            RegOwnerDepartment = "";
            RegOwnerDetailInfo = "";
            RegNhom = "";
            RegNgayPhatLenhTim = "";
            RegDonViTruyTim = "";
            RegLyDoTruyTim = "";
            RegDonViCanCanhBao = "";
            RegBlackList = 0;
            RegBlackListGroupName = "";
            RegWhiteList = 0;
            RegWhiteListGroupName = "";
            RegStatus = 0;
            RegDescription = "";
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
        public string PathImageToanCanh2 { get; set; }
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

        public int RegVehicleID { get; set; }
        public string RegVehicleType { get; set; }
        public string RegVehicleColor { get; set; }
        public string RegVehicleBrand { get; set; }
        public string RegVehicleModel { get; set; }
        public string RegVehicleGroup { get; set; }
        public string RegVehicleDetailInfo { get; set; }
        public string RegOwnerCode { get; set; }
        public string RegOwnerName { get; set; }
        public string RegOwnerBirthday { get; set; }
        public int RegOwnerSex { get; set; }

        public string RegOwnerPhone { get; set; }
        public string RegOwnerAddress { get; set; }
        public string RegOwnerGroup { get; set; }
        public string RegOwnerCompany { get; set; }
        public string RegOwnerDepartment { get; set; }
        public string RegOwnerDetailInfo { get; set; }
        public string RegNhom { get; set; }
        public string RegNgayPhatLenhTim { get; set; }
        public string RegDonViTruyTim { get; set; }
        public string RegLyDoTruyTim { get; set; }
        public string RegDonViCanCanhBao { get; set; }
        public int RegBlackList { get; set; }
        public string RegBlackListGroupName { get; set; }
        public int RegWhiteList { get; set; }
        public string RegWhiteListGroupName { get; set; }
        public int RegStatus { get; set; }
        public string RegDescription { get; set; }
    }
}
