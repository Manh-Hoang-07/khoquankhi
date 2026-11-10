using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM_AnNinh
{
    public class ViewPro_FaceObject
    {
        public DateTime EventDateTime = DateTime.Now;
        public int CameraID = -1;
        public string ImagePath = "";
        public string FaceImagePath = "";
        public string GroupName = "";
        public string HoVaTen = "";
        public string DiaChi = "";
        public string CMND = "";
        public string GhiChu = "";
        public string AnhMau = "";
        public int MatchingScore = 0;
        public int DetectionTime = 0;
        public int RecognitionTime = 0;
        public string FaceAttributes = "";
        public string FaceLocation = "";
        public int FaceAge = 254;
        public string FaceGender = "";
        public int FaceGenderConfidence = 0;
        public string FaceExpression = "";
        public int FaceExpressionConfidence = 0;
        public string FaceBlink = "";
        public int FaceBlinkConfidence = 0;
        public string FaceMouthOpen = "";
        public int FaceMouthOpenConfidence = 0;
        public string FaceGlasses = "";
        public int FaceGlassesConfidence = 0;
        public string FaceDarkGlasses = "";
        public int FaceDarkGlassesConfidence = 0;
        public string ServerIP = "";
    }

    public class ViewPro_ANPRObject
    {
        public int gateID = 0;
        public int laneID = 0;
        public int laneDirection = 0;
        public string laneLocation = "";
        public string laneDescription = "";
        public string laneGPS = "";
        public int cameraID = -1;
        public string cameraName = "";
        public DateTime dateTime = DateTime.Now;
        public string plateNumber = "";
        public string vehicleImagePath = "";
        public string ownerImagePath = "";
        public string ownerImagePath2 = "";
        public string description = "";
        public int userID = -1;
        public string userName = "";
        public int eventType = 0;
        public string cardNumber = "";
        public double confidence = 0.0;
        public string plateLocation = "";
        public string plateLocations = "";
        public string vehicleLocation = "";
        public string vehicleLocations = "";
        public int recognizeTime = 0;
        public bool isBlackOnWhite = true;
        public int vehicleID = -1;
        public string vehicle_Name = "";
        public string vehicle_PlateNumber = "";
        public string vehicle_Tel = "";
        public string vehicle_Address = "";
        public string vehicle_CMND = "";
        public int vehicle_TrongTai = 0;
        public int vehicle_TrongLuongXe = 0;
        public double vehicle_TrongLuongHang = 0.0;
        public string vehicle_DonViTinh = "";
        public int vehicleTypeID = -1;
        public string vehicleTypeName = "";
        public int companyID = -1;
        public string company_Name = "";
        public string company_Tel = "";
        public string company_Address = "";
        public string syncID = "";
        public string loaiHang = "";
        public double donGia = 0.0;
        public double thanhTien = 0.0;
        public bool IsDoiChieuThanhCong = false;
        public long IDDoiTuong = -1;
        public string HoTenDoiTuong = "";
        public string DiaChiDoiTuong = "";
        public string GhiChuDoiTuong = "";
        public string CanBoLienHe = "";
        public string ChucVu = "";
        public string DonVi = "";
        public string DienThoai = "";
        public string serverIP = "";
    }

    public class ViewPro_AnNinhObject
    {
        public int cameraID = -1;
        public DateTime dateTime = DateTime.Now;
        public int aiType = -1; // 1 : là đám đông & 2 : là vùng cấm
        public string aiRegion = "";
        public string objectImagePath = "";
        public string imagePath = "";
        public string detectionInfo = "";
        public string description = "";
        public string serverIP = "";
    }
}
