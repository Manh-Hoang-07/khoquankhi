using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_AnNinh.Models.AI
{
    public class HieuUngAI
    {
        // Constructor
        public HieuUngAI()
        {
            maSoDiemGS = -1;
            maSoHuongGS = -1;
            viTriCamera = "";
            isNDKhuonMat = true;
            isNDBienSo = true;
            timerBienSo = 0;
            maxNguoiRong = 10000;
            timerKhuonMat = 0;
            timerDamDong = 0;
            tgKhoaGiua2CBDamDongLienTiep = 0;
            tenNhom = "";
            nguongChonTrackbarDoiChieu = -1;
            linkGhiHinh = "";
            recordSeconds = 25;
            isGhiVideo = true;
            isQuaWeb = false;
            isHienLogo = false;

            isVungCam = false;
            polyVungCam = new List<Point>();
            polyRoiDi = new List<Point>();
            thuatToanVungCam = 0;
            timerVungCam = 0;
            tgKhoaGiua2CBVungCamLienTiep = 60;//1phút
            tgKhoaGiua2CBRoiDiLienTiep = 60;//1phút

            isDamDong = false;
            soNguoiDamDong = 5;
            thuatToanDamDong = 0;
            minNguoiRong = 0;

            isVuKhi = false;
            timerVuKhi = 0;
            thuatToanVuKhi = 0;
            tgKhoaGiua2CBVuKhiLienTiep = 60;

            isDanhNhau = false;
            timerDanhNhau = 0;
            tgKhoaGiua2CBDanhNhauLienTiep = 60;//giay
            thuatToanDanhNhau = 0;
            isResizeAnhDanhNhau = false;
            isKiemTraPhuongTienTrongKhungCanhDanhNhau = false;
            widthAnhDanhNhauResize = 1280;
            heightAnhDanhNhauResize = 720;
            confidenceDanhNhau = 0.87f;
            ghSoLanCanhBaoDanhNhau = 2;

            isNga = false;
            isRoiDi = false;
            thuatToanNga = 0;//0-chỉ dùng khung xuong, 1-sử dụng Yolo phát hiện người, sau đó đưa vào khung xương
            timerNga = 0;
            timerRoiDi = 0;
            tgKhoaGiua2CBNgaLienTiep = 60;

            isChay = false;
            timerKhoiChay = 0;
            tgKhoaGiua2CBKhoiChayLienTiep = 60;
            chiaNhoKhungHinh = false;
            reCheck = false;
            gioiHan = false;
            polyVungChay = new List<Point>();

            isCameraBiChe = true;
            timerCameraBiChe = 300;
            dtpCamCheTimeFrom = DateTime.Now;
            dtpCamCheTimeTo = DateTime.Now;
            nguongCamCheDongMau = 80;//phantram
            nguongCamCheRed = 90;
            isVungKiemTraCamChe = false;
            recVungKiemTraCamChe = Rectangle.Empty;
            tgKhoaGiua2CBCamCheLienTiep = 60;
            soFrameHinhLienTiepXacNhanBiChe = 3;
            soFrameHinhLienTiepXacNhanKoChe = 3;

            kinhDo = "";
            viDo = "";

            txtIPServerAvi = "";
            portServerAvi = 38880;
            txtUserNameAvi = "";
            txtPassServerAvi = "";
            tenCameraAvi = "";
            uidCameraAvi = "";
            frameRetrievalTypeAvi = 0;
            frameFormatAvi = 0;
            modeLivePlaybackAvi = 0;//0-live, 1-playback
            boundTimeAvi = false;
            startTimeAvi = DateTime.Now;
            endTimeAvi = DateTime.Now;
            currentTimeAvi = DateTime.Now;
            isChayAiBS2 = false;
            isChayAiKM2 = false;
            indexCamToanCanh = -1;

            isDacTrungNguoi = false;
            timerDacTrungNguoi = 500;
            PARRegions = new List<ObjectPolygon>();
            minPARRong = 10;
            maxPARRong = 10000;
            minPARCao = 10;
            maxPARCao = 10000;

            BatDauVungCam = DateTime.Now.Date.TimeOfDay;
            KetThucVungCam = DateTime.Now.Date.TimeOfDay;
        }
        public int indexCamToanCanh { get; set; }
        public bool isNDBienSo { get; set; }
        public int timerBienSo { get; set; }
        public bool isNDKhuonMat { get; set; }
        public int minNguoiRong { get; set; }
        public int maxNguoiRong { get; set; }
        public int timerKhuonMat { get; set; }
        public string tenNhom { get; set; }
        public int nguongChonTrackbarDoiChieu { get; set; }
        public int maSoDiemGS { get; set; }
        public int maSoHuongGS { get; set; }
        public string viTriCamera { get; set; }
        public string linkGhiHinh { get; set; }
        /// <summary>Chỉ khi true thì luồng đi qua RtspQuaHttpRelay (cổng web, vd 82); mặc định false chạy trực tiếp. Cấu hình cũ không có trường này tự thành false.</summary>
        public bool isQuaWeb { get; set; }
        /// <summary>Thư mục lưu ảnh, video của camera; rỗng là theo thư mục mặc định của máy.</summary>
        public string storageFolder { get; set; }
        /// <summary>Độ dài đoạn video ghi khi có cảnh báo (giây). Cấu hình cũ chưa có thì lấy 25.</summary>
        public int recordSeconds { get; set; }
        /// <summary>Chỉ ghi video khi có sự kiện cảnh báo khi true. Mặc định true để cấu hình cũ (không có trường này) vẫn ghi như trước.</summary>
        public bool isGhiVideo { get; set; } = true;
        public bool isHienLogo { get; set; }

        public bool isVungCam { get; set; }
        public List<Point> polyVungCam { get; set; }
        public List<Point> polyRoiDi { get; set; }
        public TimeSpan BatDauVungCam { get; set; }
        public TimeSpan KetThucVungCam { get; set; }
        public int thuatToanVungCam { get; set; }
        public int timerVungCam { get; set; }
        public int tgKhoaGiua2CBVungCamLienTiep { get; set; }
        public int tgKhoaGiua2CBRoiDiLienTiep { get; set; }

        public bool isDamDong { get; set; }
        public int soNguoiDamDong { get; set; }
        public int thuatToanDamDong { get; set; }
        public int timerDamDong { get; set; }
        public int tgKhoaGiua2CBDamDongLienTiep { get; set; }

        public bool isVuKhi { get; set; }
        public int timerVuKhi { get; set; }
        public int thuatToanVuKhi { get; set; }
        public int tgKhoaGiua2CBVuKhiLienTiep { get; set; }

        public bool isDanhNhau { get; set; }
        public int timerDanhNhau { get; set; }
        public int tgKhoaGiua2CBDanhNhauLienTiep { get; set; }
        public int thuatToanDanhNhau { get; set; }
        public bool isResizeAnhDanhNhau { get; set; }
        public bool isKiemTraPhuongTienTrongKhungCanhDanhNhau { get; set; }
        public int widthAnhDanhNhauResize { get; set; }
        public int heightAnhDanhNhauResize { get; set; }
        public float confidenceDanhNhau { get; set; }
        public int ghSoLanCanhBaoDanhNhau { get; set; }

        public bool isNga { get; set; }
        public bool isRoiDi { get; set; }
        public int thuatToanNga { get; set; }
        public int timerNga { get; set; }
        public int timerRoiDi { get; set; }
        public int tgKhoaGiua2CBNgaLienTiep { get; set; }

        public bool isChay { get; set; }
        public int timerKhoiChay { get; set; }
        public int tgKhoaGiua2CBKhoiChayLienTiep { get; set; }
        public bool chiaNhoKhungHinh { get; set; }
        public bool reCheck { get; set; }
        public bool gioiHan { get; set; }
        public List<Point> polyVungChay { get; set; }
        /// <summary>Độ tin cậy tối thiểu (%) để cảnh báo lửa; 0 = không lọc.</summary>
        public int fireMinConfidence { get; set; }
        /// <summary>Độ tin cậy tối thiểu (%) để cảnh báo khói; 0 = không lọc.</summary>
        public int smokeMinConfidence { get; set; }
        /// <summary>Gửi ảnh sang máy chủ SigLIP xác nhận lại khói cháy; không đạt thì lưu sự kiện ở dạng xóa tạm.</summary>
        public bool siglipRecheck { get; set; }
        /// <summary>Ngưỡng (%) điểm SigLIP để coi là khói cháy thật; 0 = dùng ngưỡng mặc định của máy chủ.</summary>
        public int siglipMinScore { get; set; } = 50;

        public bool isCameraBiChe { get; set; }
        public int timerCameraBiChe { get; set; }
        public DateTime dtpCamCheTimeFrom { get; set; }
        public DateTime dtpCamCheTimeTo { get; set; }
        public int nguongCamCheDongMau { get; set; }
        public int nguongCamCheRed { get; set; }
        public bool isVungKiemTraCamChe { get; set; }
        public Rectangle recVungKiemTraCamChe { get; set; }
        public int tgKhoaGiua2CBCamCheLienTiep { get; set; }
        public int soFrameHinhLienTiepXacNhanBiChe { get; set; }
        public int soFrameHinhLienTiepXacNhanKoChe { get; set; }

        public string kinhDo { get; set; }
        public string viDo { get; set; }

        public string txtIPServerAvi { get; set; }
        public int portServerAvi { get; set; }
        public string txtUserNameAvi { get; set; }
        public string txtPassServerAvi { get; set; }
        public string tenCameraAvi { get; set; }
        public string uidCameraAvi { get; set; }
        public int frameRetrievalTypeAvi { get; set; }
        public int frameFormatAvi { get; set; }
        public int modeLivePlaybackAvi { get; set; }
        public bool boundTimeAvi { get; set; }
        public DateTime startTimeAvi { get; set; }
        public DateTime endTimeAvi { get; set; }
        public DateTime currentTimeAvi { get; set; }
        public bool isChayAiBS2 { get; set; }
        public bool isChayAiKM2 { get; set; }

        // Người (PAR) — phát hiện toàn thân + đặc trưng, AI riêng (apiPar*).
        // Riêng với khuôn mặt (isNDKhuonMat) và biển số (isNDBienSo).
        public bool isDacTrungNguoi { get; set; }
        public int timerDacTrungNguoi { get; set; }
        public List<ObjectPolygon> PARRegions { get; set; }
        public int minPARRong { get; set; }
        public int maxPARRong { get; set; }
        public int minPARCao { get; set; }
        public int maxPARCao { get; set; }
    }

    // Polygon vùng giới hạn PAR (đơn vị pixel ảnh). Tương tự ObjectPolygon
    // của app khai thác; để vẽ vùng trên frmCauHinhDacTrungNguoi.
    public class ObjectPolygon
    {
        public string tenPolygon { get; set; } = "";
        public List<Point_xy> regions { get; set; } = new List<Point_xy>();
    }

    public class Point_xy
    {
        public int x { get; set; } = 0;
        public int y { get; set; } = 0;
    }

    public class RangeTime
    {
        public TimeSpan From { get; set; }
        public TimeSpan To { get; set; }
    }

    public class AvigilonCamObject
    {
        // constructor
        public AvigilonCamObject()
        {
            Name = "";
            DisplayName = "";
            CameraID = "";
            ReportingNvrUuid = "";
            ReportingDataStoreUuid = null;
            Width = 0;
            Height = 0;
        }

        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string CameraID { get; set; }
        public string ReportingNvrUuid { get; set; }
        public string ReportingDataStoreUuid { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }
}
