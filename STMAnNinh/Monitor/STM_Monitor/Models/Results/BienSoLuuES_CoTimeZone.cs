using System;

namespace STM_Monitor.Models.Results
{
    public class BienSoLuuES_CoTimeZone
    {
        public BienSoLuuES_CoTimeZone()
        {
            CamID = 0;
            EventDateTime = DateTime.Now;
            PlateNumber = "";

            LoaiXeOto = "";
            VehicleTypeByAI = "";
            VehicleType = 0;

            MauBien = 0;
            MauXe = "";
            DauXeDuoiXe = "";

            LogoXe = 0;
            TocDoXe = 0;

            VehicleImagePath = "";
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
        public string LoaiXeOto { get; set; }
        public string VehicleTypeByAI { get; set; }
        public int VehicleType { get; set; }

        public int MauBien { get; set; }
        public string MauXe { get; set; }
        public string DauXeDuoiXe { get; set; }

        public int LogoXe { get; set; }
        public int TocDoXe { get; set; }

        public string VehicleImagePath { get; set; }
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

        //public string ChiTietJsonBienSoAI { get; set; }
        //public string ChiTietJsonLoaiXeAI { get; set; }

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
