using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace STM_AnNinh
{
    #region Lane Direction Type
    public enum LaneDirectionType
    {
        IN = 0,
        OUT = 1
    }

    // Get Lane Direction Type
    public class LaneDirectionTypes
    {
        public static LaneDirectionType GetType(string laneDirectionType)
        {
            return (LaneDirectionType)Enum.Parse(typeof(LaneDirectionType), laneDirectionType, true);
        }

        public static LaneDirectionType GetType(int index)
        {
            return (LaneDirectionType)index;
        }

        public static string GetVNString(LaneDirectionType laneDirectionType)
        {
            if (laneDirectionType == LaneDirectionType.IN)
                return "VÀO";
            else
                return "RA";
        }

        public static string GetVNString(string laneDirectionTypeString)
        {
            if (laneDirectionTypeString == "IN")
                return "VÀO";
            else
                return "RA";
        }
    }
    #endregion

    #region Other

    public class ListDateTimeTimKiem
    {
        // constructor
        public ListDateTimeTimKiem()
        {
            dateTimeFrom = DateTime.Now;
            dateTimeTo = DateTime.Now;
        }

        public DateTime dateTimeFrom { get; set; }
        public DateTime dateTimeTo { get; set; }
    }


    public class JsonAnhKhuonMat
    {
        // constructor
        public JsonAnhKhuonMat()
        {
            fileAnh = "";
            anhChinh = false;
        }
        public string fileAnh { get; set; }
        public bool anhChinh { get; set; }
    }

    public class JsonLuaChonCamera
    {
        // constructor
        public JsonLuaChonCamera()
        {
            isCam1 = false;
            isCam2 = false;
            isCam3 = false;
            isCam4 = false;
            isCam5 = false;
            isCam6 = false;
            isCam7 = false;
            isCam8 = false;
            isCam9 = false;
            isCam10 = false;

            chonIO1 = -1;
            chonIO2 = -1;
            chonIO3 = -1;
            chonIO4 = -1;
            chonIO5 = -1;
            chonIO6 = -1;
            chonIO7 = -1;
            chonIO8 = -1;
            chonIO9 = -1;
            chonIO10 = -1;

            ioDauRaDieuKhien1 = -1;
            ioDauRaDieuKhien2 = -1;
            ioDauRaDieuKhien3 = -1;
            ioDauRaDieuKhien4 = -1;
            ioDauRaDieuKhien5 = -1;
            ioDauRaDieuKhien6 = -1;
            ioDauRaDieuKhien7 = -1;
            ioDauRaDieuKhien8 = -1;
            ioDauRaDieuKhien9 = -1;
            ioDauRaDieuKhien10 = -1;

        }

        public bool isCam1 { get; set; }
        public bool isCam2 { get; set; }
        public bool isCam3 { get; set; }
        public bool isCam4 { get; set; }
        public bool isCam5 { get; set; }
        public bool isCam6 { get; set; }
        public bool isCam7 { get; set; }
        public bool isCam8 { get; set; }
        public bool isCam9 { get; set; }
        public bool isCam10 { get; set; }

        public int chonIO1 { get; set; }
        public int chonIO2 { get; set; }
        public int chonIO3 { get; set; }
        public int chonIO4 { get; set; }
        public int chonIO5 { get; set; }
        public int chonIO6 { get; set; }
        public int chonIO7 { get; set; }
        public int chonIO8 { get; set; }
        public int chonIO9 { get; set; }
        public int chonIO10 { get; set; }

        public int ioDauRaDieuKhien1 { get; set; }
        public int ioDauRaDieuKhien2 { get; set; }
        public int ioDauRaDieuKhien3 { get; set; }
        public int ioDauRaDieuKhien4 { get; set; }
        public int ioDauRaDieuKhien5 { get; set; }
        public int ioDauRaDieuKhien6 { get; set; }
        public int ioDauRaDieuKhien7 { get; set; }
        public int ioDauRaDieuKhien8 { get; set; }
        public int ioDauRaDieuKhien9 { get; set; }
        public int ioDauRaDieuKhien10 { get; set; }


    }

    public class JsonLuaChonIODevice
    {
        // constructor
        public JsonLuaChonIODevice()
        {
            isIO1 = false;
            isIO2 = false;
            isIO3 = false;
            isIO4 = false;
            isIO5 = false;
            isIO6 = false;
            isIO7 = false;
            isIO8 = false;
            isIO9 = false;
            isIO10 = false;

        }

        public bool isIO1 { get; set; }
        public bool isIO2 { get; set; }
        public bool isIO3 { get; set; }
        public bool isIO4 { get; set; }
        public bool isIO5 { get; set; }
        public bool isIO6 { get; set; }
        public bool isIO7 { get; set; }
        public bool isIO8 { get; set; }
        public bool isIO9 { get; set; }
        public bool isIO10 { get; set; }

    }

    public class JsonLichMoCua
    {
        // constructor
        public JsonLichMoCua()
        {
            dateTimeFrom = "";
            dateTimeTo = "";
        }
        public string dateTimeFrom { get; set; }
        public string dateTimeTo { get; set; }
    }

    public class SuaTenThongTin
    {
        // constructor
        public SuaTenThongTin()
        {
            tenCu = "";
            tenMoi = "";
        }
        public string tenCu { get; set; }
        public string tenMoi { get; set; }
    }

    public class NhanVienDoiChieuOK
    {
        // constructor
        public NhanVienDoiChieuOK()
        {
            index = -1;
            idNhanVienDoiChieu = -1;
            ngayGio = DateTime.Now;
        }
        public int index { get; set; }
        public Int64 idNhanVienDoiChieu { get; set; }
        public DateTime ngayGio { get; set; }
    }

    public class ToaDo
    {
        // Constructor
        public ToaDo()
        {
            x = -1;
            y = -1;
            w = -1;
            h = -1;
            score = 0;
            fileanh = "";
            sex = "";
            age = 0;
            isMatTrucDien = false;
        }

        public int x { get; set; }
        public int y { get; set; }
        public int w { get; set; }
        public int h { get; set; }
        public double score { get; set; }
        public string fileanh { get; set; }
        public string sex { get; set; }
        public int age { get; set; }
        public bool isMatTrucDien { get; set; }
    }

    public class FaceObject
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

    public class KetQuaSoSanh
    {
        // Constructor
        public KetQuaSoSanh()
        {

        }

        public int stt = 0;
        public Int64 idEvent = -1;
        public DateTime eventDateTime = DateTime.Now;
        public int score = -1;
        public string scoreString = "";
        public string imageFile = "";
        public Bitmap faceImage = null;
        public int indexCamera = 0;
        public string tenCamera = "";
        public string ipCam = "";
    }

    public class ThongTinRequest
    {
        // constructor
        public ThongTinRequest()
        {
            filevector = "";
            countlimit = 500;
            tenbang = "";
            isghthoigian = false;
            datefrom = "";
            dateto = "";
            scorelimit = 0;
            fileanh = "";
            iddoituong = "";
            tendoituong = "";
            thongtinxoa = 0;//0-xoa file, 1-xoa theo iddoituong, 2-xoa toan bo bang tbldoituong trong elastic

        }
        public string filevector { get; set; }
        public int countlimit { get; set; }
        public string tenbang { get; set; }
        public bool isghthoigian { get; set; }
        public string datefrom { get; set; }
        public string dateto { get; set; }
        public double scorelimit { get; set; }
        public string fileanh { get; set; }
        public string iddoituong { get; set; }
        public string tendoituong { get; set; }
        public int thongtinxoa { get; set; }
    }

    public class ThongTinResponse
    {
        // constructor
        public ThongTinResponse()
        {
            soKhuonMat = 0;
            thongBaoLoi = Encoding.UTF8.GetBytes("");
            listKetQuaChonAnhs = new List<KetQuaChonAnh>();
            listKetQuaDoiChieus = new List<KetQuaDoiChieu>();
            tongSoKhuonMatDaDoiChieu = 0;
        }

        public int soKhuonMat { get; set; }
        public byte[] thongBaoLoi { get; set; }
        public List<KetQuaDoiChieu> listKetQuaDoiChieus { get; set; }
        public int tongSoKhuonMatDaDoiChieu { get; set; }
        public List<KetQuaChonAnh> listKetQuaChonAnhs { get; set; }
    }

    public class KetQuaDoiChieu
    {
        // constructor
        public KetQuaDoiChieu()
        {
            idEvent = -1;
            ngaygio = "";
            diemDoiChieu = 0;
            fileAnh = "";
        }

        public Int64 idEvent { get; set; }
        public int diemDoiChieu { get; set; }
        public string fileAnh { get; set; }
        public string ngaygio { get; set; }
    }

    public class KetQuaChonAnh
    {
        // constructor
        public KetQuaChonAnh()
        {
            restID = "";
            recKM = Rectangle.Empty;
            dacDiemKMstring = "";
        }

        public string restID { get; set; }
        public Rectangle recKM { get; set; }
        public string dacDiemKMstring { get; set; }
    }

    public class ThongTinRequestAI
    {
        // constructor
        public ThongTinRequestAI()
        {
            command = "";
            loaiPhuongTien = 0;
        }
        public string command { get; set; }
        public int loaiPhuongTien { get; set; }

    }

    public class ThongTinResponseAI
    {
        // constructor
        public ThongTinResponseAI()
        {
            listFileDuLieusTT = new List<FileDuLieu>();
        }

        public List<FileDuLieu> listFileDuLieusTT { get; set; }
    }

    public class FileDuLieu
    {
        public string fileanh { get; set; }
        public int x { get; set; }
        public int y { get; set; }
        public int w { get; set; }
        public int h { get; set; }
        public string ten { get; set; }
        public int id { get; set; }
        public string mau { get; set; }
        public DateTime ngaygio { get; set; }

        // Constructor
        public FileDuLieu()
        {
            fileanh = "";
            x = 0;
            y = 0;
            w = 0;
            h = 0;
            ten = "";
            id = 0;
            mau = "";
            ngaygio = DateTime.Now;
        }

    }
    #endregion
    /// <summary>
    /// Extension method để đảm bảo invoke an toàn
    /// </summary>
    public static class ControlExtensions
    {
        public static void InvokeIfRequired(this Control control, Action action)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(action);
            }
            else
            {
                action();
            }
        }
    }
    public class ErrorFile
    {
        public DateTime EventDateTime { get; set; } = DateTime.Now;
        public string file { get; set; } = "";
        public int camid { get; set; } = 0;
    }
    public class ErrorFileEx
    {
        public DateTime EventDateTime { get; set; } = DateTime.Now;
        public string file { get; set; } = "";
        public int camid { get; set; } = 0;
        public string id { get; set; }
    }
    class FileUploadItem
    {
        public List<string> Files { get; set; }
        public DateTime AddedTime { get; set; }

        public FileUploadItem(List<string> files)
        {
            Files = files;
            AddedTime = DateTime.Now; // Lưu thời điểm thêm vào hàng đợi
        }
    }

    public class HieuUngAI
    {
        // Constructor
        public HieuUngAI()
        {
            maSoDiemGS = -1;
            maSoHuongGS = -1;
            viTriCamera = "";
            isNDKhuonMat = false;
            isNDBienSo = false;
            timerBienSo = 0;
            maxNguoiRong = 10000;
            timerKhuonMat = 0;
            timerDamDong = 0;
            tgKhoaGiua2CBDamDongLienTiep = 0;
            tenNhom = "";
            nguongChonTrackbarDoiChieu = -1;
            linkGhiHinh = "";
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
            //tgNghiSauKhiCoDanhNhau = 6;//giay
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

            isCameraBiChe = false;
            timerCameraBiChe = 0;
            dtpCamCheTimeFrom = DateTime.Now;
            dtpCamCheTimeTo = DateTime.Now;
            nguongCamCheDongMau = 80;//phantram
            nguongCamCheRed = 90;
            isVungKiemTraCamChe = false;
            recVungKiemTraCamChe = Rectangle.Empty;
            tgKhoaGiua2CBCamCheLienTiep = 60;
            soFrameHinhLienTiepXacNhanBiChe = 3;
            soFrameHinhLienTiepXacNhanKoChe = 3;

            kinhDo = "0";
            viDo = "0";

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
            idCamToanCanh = -1;
            isHienThiVungND = false;
            topicMQTT = "";
        }
        public string topicMQTT { get; set; }
        public int idCamToanCanh { get; set; }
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
        public bool isHienLogo { get; set; }

        public bool isVungCam { get; set; }
        public List<Point> polyVungCam { get; set; }
        public List<Point> polyRoiDi { get; set; }
        public int thuatToanVungCam { get; set; }
        public int timerVungCam { get; set; }
        public int tgKhoaGiua2CBVungCamLienTiep { get; set; }
        
        public int tgKhoaGiua2CBRoiDiLienTiep { get; set; }


        public bool isDamDong { get; set; }
        public int soNguoiDamDong { get; set; }
        public int thuatToanDamDong { get; set; }
        public int timerDamDong { get; set; }
        public int tgKhoaGiua2CBDamDongLienTiep { get; set; }

        public bool isHienThiVungND { get; set; }
        public bool isVuKhi { get; set; }
        public int timerVuKhi { get; set; }
        public int thuatToanVuKhi { get; set; }
        public int tgKhoaGiua2CBVuKhiLienTiep { get; set; }

        public bool isDanhNhau { get; set; }
        public int timerDanhNhau { get; set; }
        public int tgKhoaGiua2CBDanhNhauLienTiep { get; set; }
        //public int tgNghiSauKhiCoDanhNhau { get; set; }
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

    }
    public class NguoiXeRequest
    {
        public string fileanh { get; set; } = "";
        public int rec_gh_x { get; set; } = 0;
        public int rec_gh_y { get; set; } = 0;
        public int rec_gh_w { get; set; } = 0;
        public int rec_gh_h { get; set; } = 0;
        public int object_w_min_nguoi { get; set; } = 0;
        public int object_w_max_nguoi { get; set; } = 0;
        public int object_h_min_nguoi { get; set; } = 0;
        public int object_h_max_nguoi { get; set; } = 0;
        public int object_w_min_xe { get; set; } = 0;
        public int object_w_max_xe { get; set; } = 0;
        public int object_h_min_xe { get; set; } = 0;
        public int object_h_max_xe { get; set; } = 0;
        public int mode_nhan_dang { get; set; } = 0;//0-Nguoi + 1, 1-Nguoi, 2-xe
        public string key { get; set; } = "";
    }
    public class NguoiXeAnswer
    {
        public string message { get; set; } = "";
        public List<VuKhiChayAI> ketquaNDNguoiXe { get; set; } = new List<VuKhiChayAI>();
    }
    public class RecAI
    {
        // constructor
        public RecAI()
        {
            rec_x = 0;
            rec_y = 0;
            rec_w = 0;
            rec_h = 0;
        }
        public int rec_x { get; set; }
        public int rec_y { get; set; }
        public int rec_w { get; set; }
        public int rec_h { get; set; }
    }

    public class KetQuaObjectAI
    {
        public KetQuaObjectAI()
        {
            IndexCam = 0;
            TenCam = "";
            MaSoDiemGS = -1;
            EventDateTime = DateTime.Now;

            IdEvent = -1;
            idElasticBienSo = "";
            LoaiBaoCao = "";

            IsDoiChieuOK = false;

            BienSo = "";
            TenDoiTuong = "";
            IdDoiTuong = -1;

            PhongBan = "";
            ChucVu = "";

            NamSinh = "";
            VuViec = "";
            BietDanh = "";
            DoViCanCanhBao = "";
            DiaChi = "";
            Nhom = "";
            GhiChu = "";

            FileAnh = "";
            FileAnhTrungKhop = "";
            MaUID = "";

            PathImageAIObjBuffer = null;

            PathImageAIObj = "";
            PathImagePhuongTien = "";
            PathImageToanCanh = "";
            PathImageToanCanh2 = "";
            PathImageToanCanhVeHinh = "";

            PathAIDacTinhKM = "";

            ChiTietJsonBienSoAI = new List<BienSoAI>();

            RecBienSo = new Rectangle();
            RecPhuongTien = new Rectangle();
            RecGioiHan = new Rectangle();
            RecCanhBao = new Rectangle();

            LoiViPham = "";
            Tocdoxe = -1;
            MauBien = 0;
            MauXe = "";
            LoaiXe = 0;
            LoaiXeByAI = "";

            DonViTruyTim = "";
            GhiChuBienSoDen = "";
            KinhDo = "0.0";
            ViDo = "0.0";

            GioiTinh = "";
            Tuoi = 0;
            CamXuc = "";
            KhauTrang = "";
            DeoKinh = "";
            RauRia = "";

            FaceRecX = 0;
            FaceRecY = 0;
            FaceRecWidth = 0;
            FaceRecHeight = 0;
            ListFaceRecs = "";

            IsGiaMao = false;
            DiemDoiChieuHienThi = 0.0;
            NguongChonTrackbarDoiChieu = 0;

            IsMoCua = true;
            MaKhongMoCua = "";

            IpMayXuLy = "";
            TenBang = "";

            IsThemMoiXuLy = false;
            CaptureMode = -1;
            TrackID = -1;
            BestFace_score = 0;
            IsCanhBao = false;
        }
        public int IndexCam { get; set; }
        public string TenCam { get; set; }

        public int MaSoDiemGS { get; set; }

        public string KinhDo { get; set; }
        public string ViDo { get; set; }
        public DateTime EventDateTime { get; set; }
        public Int64 IdEvent { get; set; }
        public string idElasticBienSo { get; set; }
        public string LoaiBaoCao { get; set; }
        public bool IsDoiChieuOK { get; set; }

        public string BienSo { get; set; }
        public Int64 IdDoiTuong { get; set; }
        public string TenDoiTuong { get; set; }

        public string PhongBan { get; set; }
        public string ChucVu { get; set; }

        public string NamSinh { get; set; }
        public string VuViec { get; set; }
        public string BietDanh { get; set; }
        public string DoViCanCanhBao { get; set; }
        public string DiaChi { get; set; }
        public string Nhom { get; set; }
        public string GhiChu { get; set; }

        public string FileAnh { get; set; }
        public string FileAnhTrungKhop { get; set; }
        public string MaUID { get; set; }

        public byte[] PathImageAIObjBuffer { get; set; }
        public string PathImagePhuongTien { get; set; }

        public string PathImageAIObj { get; set; }
        public string PathImageToanCanh { get; set; }
        public string PathImageToanCanh2 { get; set; }
        public string PathImageToanCanhVeHinh { get; set; }
        public string PathAIDacTinhKM { get; set; }
        public List<BienSoAI> ChiTietJsonBienSoAI { get; set; }

        public Rectangle RecBienSo { get; set; }
        public Rectangle RecPhuongTien { get; set; }
        public Rectangle RecGioiHan { get; set; } // Them vao de hien thi Rec phuong tien
        public Rectangle RecCanhBao { get; set; }

        public string LoiViPham { get; set; }
        public int Tocdoxe { get; set; }
        public int MauBien { get; set; }
        public string MauXe { get; set; }
        public int LoaiXe { get; set; }
        public string LoaiXeByAI { get; set; }


        public string DonViTruyTim { get; set; }
        public string GhiChuBienSoDen { get; set; }

        public string GioiTinh { get; set; }
        public int Tuoi { get; set; }
        public string CamXuc { get; set; }
        public string KhauTrang { get; set; }
        public string DeoKinh { get; set; }
        public string RauRia { get; set; }

        public int FaceRecX { get; set; }
        public int FaceRecY { get; set; }
        public int FaceRecWidth { get; set; }
        public int FaceRecHeight { get; set; }
        public string ListFaceRecs { get; set; }

        public bool IsGiaMao { get; set; }
        public double DiemDoiChieuHienThi { get; set; }
        public int NguongChonTrackbarDoiChieu { get; set; }

        public bool IsMoCua { get; set; }
        public string MaKhongMoCua { get; set; }


        public string IpMayXuLy { get; set; }

        public string TenBang { get; set; }

        public bool IsThemMoiXuLy { get; set; }
        public int CaptureMode { get; set; }
        public long TrackID { get; set; }
        public double BestFace_score { get; set; }
        public bool IsCanhBao { get; set; }
    }

    public class AnhChupNhanDang
    {
        // constructor
        public AnhChupNhanDang()
        {
            pathAnhChup = "";
            pathAnhChupTC = "";
            ngayGio = DateTime.Now;
            CamID = 0;
            CameraidTruyenveView100 = 0;

            BmpAnhChup = null;
        }

        public string pathAnhChup { get; set; }
        public string pathAnhChupTC { get; set; }
        public Bitmap BmpAnhChup{ get; set; }

        public DateTime ngayGio { get; set; }
        public int CamID { get; set; }
        public int CameraidTruyenveView100 { get; set; }
    }
    public class ThongTinDiemGSTheoCam
    {
        public int ID { get; set; } = 0;
        public int IDGate { get; set; } = 0;
        public string TenCam { get; set; } = "";
        public string KinhDo { get; set; } = "0";
        public string ViDo { get; set; } = "0";
        public string IPMayVMS { get; set; } = "";
        public bool IsCoKM { get; set; } = false;
        public bool IsCoBS { get; set; } = false;
        public bool IsCoDD { get; set; } = false;
        public int CountViPhams { get; set; } = 0;
        public int Chanel { get; set; } = 0;
        public int GioiHanLuuLuong { get; set; } = 1000;
    }
    public class FileChoXoa
    {
        public FileChoXoa()
        {
            fileanh = "";
            fileanhTC = "";
            isCoNDKM = false;
            isCoNDBS = false;
            isCoNDDamDong = false;
            isCoNDChay = false;
            isCoNDVungCam = false;
            isCoNDVuKhi = false;
            isCoNDCamChe = false;
            isCoNDDanhNhau = false;
            isCoNDRoiDi =false;
            ngaygio = DateTime.Now;
        }

        public string fileanh { get; set; }
        public string fileanhTC { get; set; }
        public bool isCoNDKM { get; set; }
        public bool isCoNDBS { get; set; }
        public bool isCoNDDamDong { get; set; }
        public bool isCoNDChay { get; set; }
        public bool isCoNDVungCam { get; set; }
        public bool isCoNDVuKhi { get; set; }
        public bool isCoNDCamChe { get; set; }
        public bool isCoNDDanhNhau { get; set; }
        public bool isCoNDNga { get; set; }
        public bool isCoNDRoiDi { get; set; }
        public DateTime ngaygio { get; set; }
    }

    public class FileAnhDaLuuDuLieu
    {
        public FileAnhDaLuuDuLieu()
        {
            fileanh = "";
            ngaygio = DateTime.Now;
        }
        public string fileanh { get; set; }
        public DateTime ngaygio { get; set; }
    }


    #region Đăng ký & đối chiếu km
    public class ObjectRequestRegAIFace
    {
        // constructor
        public ObjectRequestRegAIFace()
        {
            reg_img_path = "";
            face_id = "";
            face_name = "";
            reg_mode = 0;
            key = MainForm.configs.apiFaceKey;
        }
        public string reg_img_path { get; set; }
        public string face_id { get; set; }
        public string face_name { get; set; }
        public int reg_mode { get; set; }
        public string key { get; set; }
    }

    public class ObjectRequestFaceVerify
    {
        // constructor
        public ObjectRequestFaceVerify()
        {
            face_vector1 = "";
            face_vector2 = "";
            key = MainForm.configs.apiFaceKey;
        }
        public string face_vector1 { get; set; }
        public string face_vector2 { get; set; }
        public string key { get; set; }


    }

    public class ObjectKetQuaSSVector
    {
        // Constructor
        public ObjectKetQuaSSVector()
        {
            idNhanVien = -1;
            fileAnh = "";
            cosine_similarity = 0.0f;
            eucli_similarity = 0.0f;
        }

        public Int64 idNhanVien { get; set; }
        public string fileAnh { get; set; }
        public float cosine_similarity { get; set; }
        public float eucli_similarity { get; set; }

    }
    #endregion

    #region Nhận dạng khuôn mặt & emotion   
    public class NguongConfidenceEmotion
    {
        // constructor
        public NguongConfidenceEmotion()
        {
            Neutral = 50;
            Anger = 60;
            Contempt = 70;
            Disgust = 50;
            Fear = 60;
            Happiness = 70;
            Sadness = 50;
            Surprise = 70;

            //  {
            //    "Neutral": "50",
            //    "Anger": "60",
            //    "Contempt": "70",
            //    "Disgust": "50",
            //    "Fear": "60",
            //    "Happiness": "70",
            //    "Sadness": "50",
            //    "Surprise": "70"
            //  }

        }

        public int Neutral { get; set; }
        public int Anger { get; set; }
        public int Contempt { get; set; }
        public int Disgust { get; set; }
        public int Fear { get; set; }
        public int Happiness { get; set; }
        public int Sadness { get; set; }
        public int Surprise { get; set; }
    }

    public class ObjectRequestAIFace
    {
        // constructor
        public ObjectRequestAIFace()
        {
            input_img_path = "";
            output_img_path = "";
            cam_name = "";
            cam_location = "";
            cam_group_name = "";
            max_result = 1;
            min_score = 0;
            rec_gh_x = 0;
            rec_gh_y = 0;
            rec_gh_w = 0;
            rec_gh_h = 0;
            face_w_min = 0;
            face_w_max = 0;
            face_h_min = 0;
            face_h_max = 0;
            faceAI_mode = 1;
            save_database = 1;
            key = MainForm.configs.apiFaceKey;
        }
        public string input_img_path { get; set; }
        public string output_img_path { get; set; }
        public string cam_name { get; set; }
        public string cam_location { get; set; }
        public string cam_group_name { get; set; }
        public int max_result { get; set; }
        public double min_score { get; set; }
        public int rec_gh_x { get; set; }
        public int rec_gh_y { get; set; }
        public int rec_gh_w { get; set; }
        public int rec_gh_h { get; set; }
        public int face_w_min { get; set; }
        public int face_w_max { get; set; }
        public int face_h_min { get; set; }
        public int face_h_max { get; set; }
        public int faceAI_mode { get; set; }
        public int save_database { get; set; }
        public string key { get; set; }
    }
    // Class để lưu trạng thái tạm
    public class FaceTempData
    {
        public int NoRegCount { get; set; } = 0;
        public DateTime LastUpdate { get; set; } = DateTime.Now;
        public KetQuaObjectAI LastFaceData { get; set; } // Lưu để hiển thị sau
    }
    public class ObjectResponseAIFace
    {
        public ObjectResponseAIFace()
        {
            x = 0;
            y = 0;
            w = 0;
            h = 0;
            face_img_path = "";
            sex = "";
            age = 0;
            detection_score = 0;
            bestFace_score = 0;
            identificationResults = new List<IdentificationResult>();
            track_id = -1;
        }

        public int x { get; set; }
        public int y { get; set; }
        public int w { get; set; }
        public int h { get; set; }
        public string face_img_path { get; set; }
        public string sex { get; set; }
        public int age { get; set; }
        public double detection_score { get; set; }
        public double bestFace_score { get; set; }
        public int track_id { get; set; }

        public List<IdentificationResult> identificationResults { get; set; }
    }


    public class ObjectChiTietJson
    {
        // Constructor
        public ObjectChiTietJson()
        {
            idNhanVien = -1;
            tenNhanvien = "";
            facex = 0;
            facey = 0;
            facew = 0;
            faceh = 0;
            scoreDetect = 0;
            scoreDoiChieu = 0;
            gioitinh = "";
            tuoi = 0;
            bieuhieu = "";
            chungtoc = "";
            khautrang = "";
            deokinh = "";
            giamao = false;
        }

        public Int64 idNhanVien { get; set; }
        public string tenNhanvien { get; set; }
        public int facex { get; set; }
        public int facey { get; set; }
        public int facew { get; set; }
        public int faceh { get; set; }
        public string gioitinh { get; set; }
        public int tuoi { get; set; }
        public string bieuhieu { get; set; }
        public string chungtoc { get; set; }
        public string khautrang { get; set; }
        public string deokinh { get; set; }
        public bool giamao { get; set; }
        public double scoreDetect { get; set; }
        public double scoreDoiChieu { get; set; }
    }

    public class IdentificationResult
    {
        public IdentificationResult()
        {
            reg_img_path = "";
            face_id = "";
            face_name = "";
            recognition_score = 0;
        }

        public string reg_img_path { get; set; }
        public string face_id { get; set; }
        public string face_name { get; set; }
        public double recognition_score { get; set; }
    }

    public class ThongTinRequestFaceEmotion
    {
        // constructor
        public ThongTinRequestFaceEmotion()
        {
            fileanh = "";
            rec_gh_x = 0;
            rec_gh_y = 0;
            rec_gh_w = 0;
            rec_gh_h = 0;
            plate_w_min = 0;
            plate_w_max = 0;
            plate_h_min = 0;
            plate_h_max = 0;
            modexuly = 0; //0 - emotion + kinh, 1 - emotion only, 2 - kinh only
            key = MainForm.configs.apiFaceEmotionKey;
        }
        public string fileanh { get; set; }
        public int rec_gh_x { get; set; }
        public int rec_gh_y { get; set; }
        public int rec_gh_w { get; set; }
        public int rec_gh_h { get; set; }
        public int plate_w_min { get; set; }
        public int plate_w_max { get; set; }
        public int plate_h_min { get; set; }
        public int plate_h_max { get; set; }
        public int modexuly { get; set; }
        public string key { get; set; }

    }

    public class TraLoiFull_AI_FaceEmotion
    {
        // constructor
        public TraLoiFull_AI_FaceEmotion()
        {
            listEmotions = new List<FaceEmotionAI>();
            listKinhs = new List<FaceEmotionAI>();
        }

        public List<FaceEmotionAI> listEmotions { get; set; }
        public List<FaceEmotionAI> listKinhs { get; set; }
    }

    public class FaceEmotionAI
    {
        // constructor
        public FaceEmotionAI()
        {
            rec_x = 0;
            rec_y = 0;
            rec_w = 0;
            rec_h = 0;
            tennhan = "";
            confident = 0;
        }
        public string tennhan { get; set; }
        public float confident { get; set; }
        public int rec_x { get; set; }
        public int rec_y { get; set; }
        public int rec_w { get; set; }
        public int rec_h { get; set; }
    }

    public class KhauTrangJson
    {
        // Constructor
        public KhauTrangJson()
        {
            khautrang = false;
            deokinh = false;
            rauria = false;
            camxuc = "";
        }

        public bool khautrang { get; set; }
        public bool deokinh { get; set; }
        public bool rauria { get; set; }
        public string camxuc { get; set; }
    }

    #endregion

    #region Hiệu ứng AI Ngã
    public class ThongTinRequestPose
    {
        // constructor
        public ThongTinRequestPose()
        {
            fileanh = "";
            fileanhluu = "";
            //rec_gh_x = 0;
            //rec_gh_y = 0;
            //rec_gh_w = 0;
            //rec_gh_h = 0;
            //plate_w_min = 0;
            //plate_w_max = 0;
            //plate_h_min = 0;
            //plate_h_max = 0;
            modexuly = 0; //0 - pose dung cho vung cam, 1 - phat hien nguoi nga/nam
            key = MainForm.configs.apiPoseKey;
            //sizeanhdetect = 1; //0-320, 1-640 cỡ ảnh detect biển số
        }
        public string fileanh { get; set; }
        public string fileanhluu { get; set; }
        //public int rec_gh_x { get; set; }
        //public int rec_gh_y { get; set; }
        //public int rec_gh_w { get; set; }
        //public int rec_gh_h { get; set; }
        //public int plate_w_min { get; set; }
        //public int plate_w_max { get; set; }
        //public int plate_h_min { get; set; }
        //public int plate_h_max { get; set; }
        public int modexuly { get; set; }
        public string key { get; set; }
        //public int sizeanhdetect { get; set; }

    }

    public class TraLoiFull_AI_Pose
    {
        // constructor
        public TraLoiFull_AI_Pose()
        {
            listPoses = new List<PoseAI>();
        }

        public List<PoseAI> listPoses { get; set; }
    }

    public class TraLoiFull_AI_Pose_Nga
    {
        // constructor
        public TraLoiFull_AI_Pose_Nga()
        {
            listPoses = new List<PoseAI_Nga>();
        }

        public List<PoseAI_Nga> listPoses { get; set; }
    }

    public class PoseAI
    {
        // constructor
        public PoseAI()
        {
            left_ankle_x = 0;
            left_ankle_y = 0;
            right_ankle_x = 0;
            right_ankle_y = 0;
        }
        public int left_ankle_x { get; set; }
        public int left_ankle_y { get; set; }
        public int right_ankle_x { get; set; }
        public int right_ankle_y { get; set; }
    }

    public class PoseAI_Nga
    {
        // constructor
        public PoseAI_Nga()
        {
            recx = 0;
            recy = 0;
            recw = 0;
            rech = 0;
            goctrai = 0;
            gocphai = 0;
            gocgioihan = 0;
            countdoituong = 0;
            min_toado_x = 0;
            max_toado_x = 0;
            min_toado_y = 0;
            max_toado_y = 0;
        }
        public int recx { get; set; }
        public int recy { get; set; }
        public int recw { get; set; }
        public int rech { get; set; }
        public float goctrai { get; set; }
        public float gocphai { get; set; }
        public float gocgioihan { get; set; }
        public int countdoituong { get; set; }
        public int min_toado_x { get; set; }
        public int max_toado_x { get; set; }
        public int min_toado_y { get; set; }
        public int max_toado_y { get; set; }



    }

    public class KetQuaKhuonMat
    {
        // Constructor
        public KetQuaKhuonMat()
        {
            TenCam = "";
            FaceDateTime = DateTime.Now;
            isDoiChieuOK = false;
            IDEvent = -1;
            loaiBaoCao = "";
            TenDoiTuong = "";
            IDDoiTuong = 0;
            indexCam = 0;
            fileAnh = "";
            fileAnhTrungKhop = "";
            isMoCua = true;
            recCanhBao = Rectangle.Empty;
            idEvent = -1;
            LoiViPham = "";
        }

        public string TenCam { get; set; }
        public DateTime FaceDateTime { get; set; }
        public bool isDoiChieuOK { get; set; }
        public Int64 IDEvent { get; set; }
        public string loaiBaoCao { get; set; }
        public string TenDoiTuong { get; set; }
        public Int64 IDDoiTuong { get; set; }
        public int indexCam { get; set; }
        public string fileAnh { get; set; }
        public string fileAnhTrungKhop { get; set; }
        public bool isMoCua { get; set; }
        public Rectangle recCanhBao { get; set; }
        public Int64 idEvent { get; set; }
        public string LoiViPham { get; set; }
    }
    #endregion

    #region Hiệu ứng Vũ Khí + Khói cháy
    public class ThongTinRequestVuKhiChay
    {
        // constructor
        public ThongTinRequestVuKhiChay()
        {
            fileanh = "";
            rec_gh_x = 0;
            rec_gh_y = 0;
            rec_gh_w = 0;
            rec_gh_h = 0;
            plate_w_min = 0;
            plate_w_max = 0;
            plate_h_min = 0;
            plate_h_max = 0;
            modexuly = 0; //0 - vu khi + chay khoi, 1 - vu khi only, 2 - chay khoi only        
            key = MainForm.configs.apiVuKhiKey;
            sizeanhdetect = 1; //0-320, 1-640 cỡ ảnh detect biển số
        }
        public string fileanh { get; set; }
        public int rec_gh_x { get; set; }
        public int rec_gh_y { get; set; }
        public int rec_gh_w { get; set; }
        public int rec_gh_h { get; set; }
        public int plate_w_min { get; set; }
        public int plate_w_max { get; set; }
        public int plate_h_min { get; set; }
        public int plate_h_max { get; set; }
        public int modexuly { get; set; }
        public string key { get; set; }
        public int sizeanhdetect { get; set; }

    }

    public class TraLoiFull_AI_VuKhiChay
    {
        // constructor
        public TraLoiFull_AI_VuKhiChay()
        {
            listVuKhis = new List<VuKhiChayAI>();
            listChays = new List<VuKhiChayAI>();
            listNguois = new List<VuKhiChayAI>();
        }

        public List<VuKhiChayAI> listVuKhis { get; set; }
        public List<VuKhiChayAI> listChays { get; set; }
        public List<VuKhiChayAI> listNguois { get; set; }


    }

    public class VuKhiChayAI
    {
        // constructor
        public VuKhiChayAI()
        {
            tennhan = "";//sung, dao, fire, smoke
            rec_x = 0;
            rec_y = 0;
            rec_w = 0;
            rec_h = 0;
            confident = 0;
        }
        public string tennhan { get; set; }
        public int rec_x { get; set; }
        public int rec_y { get; set; }
        public int rec_w { get; set; }
        public int rec_h { get; set; }
        public float confident { get; set; }
    }
    #endregion

    #region Hiệu ứng đánh nhau
    public class ThongTinRequestDanhNhau
    {
        // constructor
        public ThongTinRequestDanhNhau()
        {
            listfileanhs = new List<string>();
            //rec_gh_x = 0;
            //rec_gh_y = 0;
            //rec_gh_w = 0;
            //rec_gh_h = 0;
            //plate_w_min = 0;
            //plate_w_max = 0;
            //plate_h_min = 0;
            //plate_h_max = 0;
            //modexuly = 0; //0 - vu khi + chay khoi, 1 - vu khi only, 2 - chay khoi only        
            key = MainForm.configs.apiDanhNhauKey;
            //sizeanhdetect = 1; //0-320, 1-640 cỡ ảnh detect biển số
        }
        public List<string> listfileanhs { get; set; }
        //public int rec_gh_x { get; set; }
        //public int rec_gh_y { get; set; }
        //public int rec_gh_w { get; set; }
        //public int rec_gh_h { get; set; }
        //public int plate_w_min { get; set; }
        //public int plate_w_max { get; set; }
        //public int plate_h_min { get; set; }
        //public int plate_h_max { get; set; }
        //public int modexuly { get; set; }
        public string key { get; set; }
        //public int sizeanhdetect { get; set; }

    }
    #endregion

    #region Hiệu ứng Vũ Khí + Khói cháy
    public class ThongTinRequestKhoiChay
    {
        // constructor
        public ThongTinRequestKhoiChay()
        {
            fileanh = "";
            rec_gh_x = 0;
            rec_gh_y = 0;
            rec_gh_w = 0;
            rec_gh_h = 0;
            object_w_min = 0;
            object_w_max = 0;
            object_h_min = 0;
            object_h_max = 0;
            key = MainForm.configs.apiVuKhiKey;

        }
        public string fileanh { get; set; }
        public int rec_gh_x { get; set; }
        public int rec_gh_y { get; set; }
        public int rec_gh_w { get; set; }
        public int rec_gh_h { get; set; }
        public int object_w_min { get; set; }
        public int object_w_max { get; set; }
        public int object_h_min { get; set; }
        public int object_h_max { get; set; }
        public string key { get; set; }

    }

    public class TraLoiFull_AI_KhoiChay
    {
        // constructor
        public TraLoiFull_AI_KhoiChay()
        {
            message = "";
            ketquaNDKhoiChay = new List<VuKhiChayAI>();
        }

        public string message { get; set; }
        public List<VuKhiChayAI> ketquaNDKhoiChay { get; set; }
    }
    #endregion

    #region Hiệu ứng đám đông
    public class TraLoiFull_AI_HeadNguoiColor
    {
        // constructor
        public TraLoiFull_AI_HeadNguoiColor()
        {
            listHeads = new List<VuKhiChayAI>();
            listNguois = new List<VuKhiChayAI>();
            colorAI = new ColorRGB_AI();
        }

        public List<VuKhiChayAI> listHeads { get; set; }
        public List<VuKhiChayAI> listNguois { get; set; }
        public ColorRGB_AI colorAI { get; set; }
    }

    public class ColorRGB_AI
    {
        // constructor
        public ColorRGB_AI()
        {
            r = 0;
            g = 0;
            b = 0;
            phantram = 0;
        }
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public float phantram { get; set; }

    }

    #endregion

    #region Hiệu ứng Biển số
    public class ThongTinRequestBS
    {
        // constructor
        public ThongTinRequestBS()
        {
            fileanh = "";
            rec_gh_x = 0;
            rec_gh_y = 0;
            rec_gh_w = 0;
            rec_gh_h = 0;
            plate_w_min = 0;
            plate_w_max = 0;
            plate_h_min = 0;
            plate_h_max = 0;
            modexuly = 0; //0 - bienso + phanloai, 1 - Bien so only, 2 - OCR only, 3 - bienso + phanloai + mauxe, 4 - mauxe only (mau xe co dau xe, duoi xe)
            //# modexuly giao thong : 0-head + MuBaoHiem, 1-Head only, 2-MyBaoHiem only, 3-tainan only (phien ban AI head khong chinh xac)
            key = MainForm.configs.apiBienSoKey;
            sizeanhdetect = 1; //0-320, 1-640 cỡ ảnh detect biển số
            crop_plate = 0; // Từ bản AI 30.5.20223 có thêm tham số này : 0 la như cũ; 1 la có cropt ảnh BS dạng BaseString64
            crop_vehicle = 0;
        }
        public string fileanh { get; set; }
        public int rec_gh_x { get; set; }
        public int rec_gh_y { get; set; }
        public int rec_gh_w { get; set; }
        public int rec_gh_h { get; set; }
        public int plate_w_min { get; set; }
        public int plate_w_max { get; set; }
        public int plate_h_min { get; set; }
        public int plate_h_max { get; set; }
        public int modexuly { get; set; }
        public string key { get; set; }
        public int sizeanhdetect { get; set; }
        public int crop_plate { get; set; }
        public int crop_vehicle { get; set; }
        public List<object> plate_region_polygon { get; set; } = new List<object>();
    }

    public class TraLoiFull_AI_BS
    {
        // constructor
        public TraLoiFull_AI_BS()
        {
            listBienSos = new List<BienSoAI>();
            listBienSoNgoaiVungs = new List<BienSoAI>();
            listLoaiXes = new List<LoaiXeAI>();
            listLoaiXeNgoaiVungs = new List<LoaiXeAI>();
        }

        public List<BienSoAI> listBienSos { get; set; }
        public List<BienSoAI> listBienSoNgoaiVungs { get; set; }
        public List<LoaiXeAI> listLoaiXes { get; set; }
        public List<LoaiXeAI> listLoaiXeNgoaiVungs { get; set; }

    }
    public class TraLoiFull_AI
    {
        // constructor
        public TraLoiFull_AI()
        {
            listBienSos = new List<BienSoAI>();
            listBienSoNgoaiVungs = new List<BienSoAI>();
            listLoaiXes = new List<LoaiXeAI>();
            listLoaiXeNgoaiVungs = new List<LoaiXeAI>();
        }

        public List<BienSoAI> listBienSos { get; set; }
        public List<BienSoAI> listBienSoNgoaiVungs { get; set; }
        public List<LoaiXeAI> listLoaiXes { get; set; }
        public List<LoaiXeAI> listLoaiXeNgoaiVungs { get; set; }
        public List<string> listMauXes { get; set; }

    }
    public class BienSoAI
    {
        // constructor
        public BienSoAI()
        {
            bienso = "";
            loaixe = 1;     //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto
            maubien = 0;    //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
            gocnghieng = 0;
            rec_x = 0;
            rec_y = 0;
            rec_w = 0;
            rec_h = 0;
            confident = 0;
            idNhanVien = -1;
            tenNhanvien = "";

            confident_bs_format = 0;
            plate_image = "";
            vehicle_type = new LoaiXeAI();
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
        // Từ bản AI 30.5.20223 có thêm
        public float confident_bs_format { get; set; }
        public string plate_image { get; set; }
        public LoaiXeAI vehicle_type { get; set; }
        //
        public int idNhanVien { get; set; }
        public string tenNhanvien { get; set; }
        public float confidentWithFormat { get; set; }
    }

    public class LoaiXeAI
    {
        // constructor
        public LoaiXeAI()
        {
            loaixe = "";    //car,truck, motor, bus
            rec_x = 0;
            rec_y = 0;
            rec_w = 0;
            rec_h = 0;
            confident = 0;
            mauxe = ""; 
            confident_mx = 0;
            dauduoi = "";
            confident_dauduoi = 0;
            vehicle_image = "";
        }
        public string loaixe { get; set; }
        public int rec_x { get; set; }
        public int rec_y { get; set; }
        public int rec_w { get; set; }
        public int rec_h { get; set; }
        public float confident { get; set; }
        public string mauxe { get; set; }
        public float confident_mx { get; set; }
        public string dauduoi { get; set; }
        public float confident_dauduoi { get; set; }
        public string vehicle_image { get; set; }
        public Rectangle plateIntersect { get; set; } // phần giao nhau với biển số
    }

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
        public string ghiChu { get; set; }
        public string tenDoiTuong { get; set; }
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
    public class ObjectCamera
    {
        // constructor
        public ObjectCamera()
        {
            linkRTSP = "";
            tenCam = "";
        }

        public string linkRTSP { get; set; }
        public string tenCam { get; set; }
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
    #endregion

    #region Báo cáo
    public class ListDateTimeTimKiemTheoNgay
    {
        // constructor
        public ListDateTimeTimKiemTheoNgay()
        {
            dateTimeFrom = DateTime.Now;
            dateTimeTo = DateTime.Now;
            xemay = 0;
            otocon = 0;
            oto = 0;
            otokhach = 0;
            ototai = 0;
            tatca = 0;
        }

        public DateTime dateTimeFrom { get; set; }
        public DateTime dateTimeTo { get; set; }
        public Int64 xemay { get; set; }
        public Int64 damdong { get; set; }
        public Int64 khuonmat { get; set; }
        public Int64 oto { get; set; }
        public Int64 otocon { get; set; }
        public Int64 otokhach { get; set; }
        public Int64 ototai { get; set; }
        public Int64 tatca { get; set; }
    }

    public class EventVuViecTracking
    {
        // constructor
        public EventVuViecTracking()
        {
            ID = -1;
            IDVuViec = -1;
            ThongTinDuLieu = 0;//0-co trong he thong, 1-thu cong
            EventDateTime = DateTime.Now;
            PlateNumber = "";
            ViTri = "";
            KinhDo = "";
            ViDo = "";
            VehicleImagePath = "";
            IPMayXuLy = "";
            MaSoDiemGS = -1;
            GhiChu = "";
            NguoiKhaiBao = "";
        }

        public Int64 ID { get; set; }
        public Int64 IDVuViec { get; set; }
        public int ThongTinDuLieu { get; set; }
        public DateTime EventDateTime { get; set; }
        public string PlateNumber { get; set; }
        public string ViTri { get; set; }
        public string KinhDo { get; set; }
        public string ViDo { get; set; }
        public string VehicleImagePath { get; set; }
        public string IPMayXuLy { get; set; }
        public int MaSoDiemGS { get; set; }
        public string GhiChu { get; set; }
        public string NguoiKhaiBao { get; set; }
    }
    public class HienThiDTGrid_BS
    {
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

    public class BienSoLuuES_update
    {
        public string PlateNumber { get; set; }
        public bool XacNhanXoa { get; set; }
    }
    public class IPAddressByChanel
    {
        public int ID { get; set; }
        public int Chanel { get; set; }
        public string IPAddress { get; set; }
    }
    public class BienSoLuuES_KiemDuyet
    {
        public int TocDoXe { get; set; }// tuong duong TrangThaiKiemDuyet; -1,0- chua kiem duyet, 1-kiem duyet dung, 2-kiem duyet sai
        public string LyDoBoBienSo { get; set; }// tuong duong GhiChuKiemDuyet
        public string ChucVu { get; set; }// tuong duong NguoiKiemDuyet
    }
    public class DoiTuongChonTracking
    {
        // constructor
        public DoiTuongChonTracking()
        {
            stt = "0";
            ngaygio = DateTime.Now;
            loaiBaoCao = 0;//khuon mat, 1-bien so, 2,3,4....
            idEvent = -1;
            idElasticBienSo = "";
            bienSo = "";
            //tenbang = "DBBienSoLienTuc.dbo.";
            tenbang = "DBBienSoLienTuc.dbo.tblEventBS_1_1_2022_03";
            vitri = "";
            kinhdo = 0;
            vido = 0;
            vehicleimagepath = "";
            recBienSo = "";

            fileAnhTrungKhop = "";
            fileAnhGoc = "";
            fileAnhKM = "";
        }
        public string stt { get; set; }
        public DateTime ngaygio { get; set; }
        public int loaiBaoCao { get; set; }
        public Int64 idEvent { get; set; }
        public string idElasticBienSo { get; set; }
        public string bienSo { get; set; }
        public string tenbang { get; set; }
        public string vitri { get; set; }
        public double vido { get; set; }//10.204278
        public double kinhdo { get; set; }//106.374217
        public string vehicleimagepath { get; set; }
        public string recBienSo { get; set; }

        public string fileAnhTrungKhop { get; set; }
        public string fileAnhGoc { get; set; }
        public string fileAnhKM { get; set; }


    }

    #endregion

    #region Vùng Cam
    public class DSRecAnNinh
    {
        // constructor
        public DSRecAnNinh()
        {
            TenCanhBao = "";
            EventDateTime = DateTime.Now;
            RecAnNinh = Rectangle.Empty;
            RecAnNinh_morong = Rectangle.Empty;

        }
        public string TenCanhBao { get; set; }
        public DateTime EventDateTime { get; set; }
        public Rectangle RecAnNinh { get; set; }
        public Rectangle RecAnNinh_morong { get; set; }
    }

    public class ViPhamAnNinh
    {
        // constructor
        public ViPhamAnNinh()
        {
            EventDateTime = DateTime.Now;
            indexCamera = 0;
            FileAnhGoc = "";
            FileAnh = "";  
            RecognizeTime = 0;
            XacNhanXoa = false;
            ThumbnailTime = "";     
            LyDoXoaTam = "";
            ToaDoCanhBao = "";
            NoiDungCanhBao = "";
            MaSoDiemGS = 1;
            MaSoHuongGS = 1;
            Confidence = 0;     
            TraLoiFullAI = "";
            VungGioiHanGiamSat = "";
            ListRecCanhBao = "";
            ToaDoNguoiTrungKhop = "";
            SoNguoi = "";
            GocTrai = 0;
            GocPhai = 0;
            GocGioiHan = 0;
        }

        public DateTime EventDateTime { get; set; }
        public int indexCamera { get; set; }
        public string FileAnhGoc { get; set; }
        public string FileAnh { get; set; }
        public int RecognizeTime { get; set; }
        public bool XacNhanXoa { get; set; }
        public string ThumbnailTime { get; set; }
        public string LyDoXoaTam { get; set; }
        public string ToaDoCanhBao { get; set; }
        public string NoiDungCanhBao { get; set; }
        public int MaSoDiemGS { get; set; }
        public int MaSoHuongGS { get; set; }
        public float Confidence { get; set; }
        public string TraLoiFullAI { get; set; }
        public string VungGioiHanGiamSat { get; set; }
        public string ListRecCanhBao { get; set; }
        public string ToaDoNguoiTrungKhop { get; set; }
        public string SoNguoi { get; set; }
        public float GocTrai { get; set; }
        public float GocPhai { get; set; }
        public float GocGioiHan { get; set; }
    }
    #endregion

    #region MQTT
    public class View100CauHinh
    {
        // Constructor
        public View100CauHinh()
        {
            ipMayView100 = "127.0.0.1";
            port = 0;
            ipMayXuLy = "127.0.0.1";
        }

        public string ipMayView100 { get; set; }
        public int port { get; set; }
        public string ipMayXuLy { get; set; }
    }

    public class MQTTCauHinh
    {
        // Constructor
        public MQTTCauHinh()
        {
            isSuDungMQTT = false;
            serverIP = "127.0.0.1";
            mqttUserName = "BienBac";
            mqttPassword = "";
            serverPort = 1883;
        }

        public bool isSuDungMQTT { get; set; }
        public string serverIP { get; set; }
        public int serverPort { get; set; }
        public string mqttUserName { get; set; }
        public string mqttPassword { get; set; }
    }

    public class BS_MQTT
    {
        // Constructor
        public BS_MQTT()
        {
            cameraID = -1;
            dateTime = "";
            plateNumber = "";
            plateImageBuffer = null;
        }

        public int cameraID { get; set; }
        public string dateTime { get; set; }
        public string plateNumber { get; set; }
        public byte[] plateImageBuffer { get; set; }
    }

    public class FACE_MQTT
    {
        // Constructor
        public FACE_MQTT()
        {
            cameraID = -1;
            dateTime = "";
            plateNumber = "";
            plateImageBuffer = null;
        }

        public int cameraID { get; set; }
        public string dateTime { get; set; }
        public string plateNumber { get; set; }
        public byte[] plateImageBuffer { get; set; }
    }

    public class MQTT_WebBaoCao_KM
    {
        // Constructor
        public MQTT_WebBaoCao_KM()
        {
            toastIndex = -1;
            loiViPham = "";
            gioiTinh = "";
            tuoi = "";
            camXuc = "";
            khauTrang = "";
            deoKinh = "";
            rauRia = "";
            tenNhanVien = "";
            namSinh = "";
            bietDanh = "";
            vuViec = "";
            donViCanCanhBao = "";
            fileAnhTrungKhop = "";
            diemDoiChieuHienThi = "";
            fileRec = "";
            deltaTime = 0;
            fileAnh = "";
            fileAnhKM = "";
            thoiGian = "";//dd/MM/yyyy HH:mm:ss
            viTri = "";
            IDEvent = -1;
            isDoiChieuOK = false;
            faceControl_MaDuyNhat = "";
            isThemMoi = false;
        }
        public int toastIndex { get; set; } //biến lưu index cho notification trên web
        public string loiViPham { get; set; }
        public string gioiTinh { get; set; }
        public string tuoi { get; set; }
        public string camXuc { get; set; }
        public string khauTrang { get; set; }
        public string deoKinh { get; set; }
        public string rauRia { get; set; }
        public string tenNhanVien { get; set; }
        public string namSinh { get; set; }
        public string bietDanh { get; set; }
        public string vuViec { get; set; }
        public string donViCanCanhBao { get; set; }
        public string fileAnhTrungKhop { get; set; }
        public string diemDoiChieuHienThi { get; set; }
        public string fileRec { get; set; }
        public int deltaTime { get; set; }
        public string fileAnh { get; set; }
        public string fileAnhKM { get; set; }
        public string thoiGian { get; set; }
        public string viTri { get; set; }
        public Int64 IDEvent { get; set; }
        public bool isDoiChieuOK { get; set; }
        public string faceControl_MaDuyNhat { get; set; }
        public bool isThemMoi { get; set; }
    }
    public class LPRObject
    {
        public string cmd = "";

        public DateTime eventDateTime = DateTime.Now;

        public string clientIP = "";

        public object tag2;

        public string id = "";

        public string fileName = "";

        public Bitmap vehicleImage;

        public Bitmap vehicleImageResult;

        public string plateNumber = "";

        public Bitmap plateImage;

        public Bitmap plateImage2;

        public Rectangle plateLocation = Rectangle.Empty;

        public Rectangle plateLocation2 = Rectangle.Empty;

        public int recognizeTime;

        public float confidence;

        public bool isBlackOnWhite = true;

        public string vehicleType = "";

        public string vehicleColor = "";

        public string plateColor = "";

        public string dauduoi = "";

        public object tag;

        public bool enableRawFormat;

        public bool enableMultiplePlateNumber;

        public bool enableTwoPassRecognition = true;

        public bool tangCuongBienQuanDoi;

        public int cropPlateMode;

        public bool overlayResult;

        public int aiModelSize;

        public int aiRecognitionMode;

        public int aiAPIIndex;

        public int minPlateWidth;

        public int minPlateHeight;

        public int maxPlateWidth;

        public int maxPlateHeight;

        public List<string> plateNumberSub = new List<string>();

        public List<Bitmap> plateImageSub = new List<Bitmap>();

        public List<Bitmap> plateImageSub2 = new List<Bitmap>();

        public List<Rectangle> plateLocationSub = new List<Rectangle>();

        public List<Rectangle> plateLocationSub2 = new List<Rectangle>();

        public List<float> confidenceSub = new List<float>();

        public List<bool> isBlackOnWhiteSub = new List<bool>();

        public List<string> vehicleTypeSub = new List<string>();

        public List<string> vehicleColorSub = new List<string>();

        public List<string> plateColorSub = new List<string>();

        public List<string> dauduoiSub = new List<string>();

        public Bitmap preProcessingImage;

        public LPRObject()
        {
        }

        public LPRObject(Bitmap vehicleImage)
        {
            this.vehicleImage = vehicleImage;
        }

        public LPRObject(string fileName)
        {
            this.fileName = fileName;
        }

        public LPRObject(Bitmap vehicleImage, bool isMultiplePlateNumber)
        {
            this.vehicleImage = vehicleImage;
            enableMultiplePlateNumber = isMultiplePlateNumber;
        }

        public LPRObject(string fileName, bool isMultiplePlateNumber)
        {
            this.fileName = fileName;
            enableMultiplePlateNumber = isMultiplePlateNumber;
        }

        public LPRObject(Bitmap vehicleImage, bool isMultiplePlateNumber, bool enableRawFormat)
        {
            this.vehicleImage = vehicleImage;
            enableMultiplePlateNumber = isMultiplePlateNumber;
            this.enableRawFormat = enableRawFormat;
        }

        public LPRObject(string fileName, bool isMultiplePlateNumber, bool enableRawFormat)
        {
            this.fileName = fileName;
            enableMultiplePlateNumber = isMultiplePlateNumber;
            this.enableRawFormat = enableRawFormat;
        }

        public LPRObject(string fileName, bool isMultiplePlateNumber, bool enableRawFormat, bool tangCuongBienQuanDoi)
        {
            this.fileName = fileName;
            enableMultiplePlateNumber = isMultiplePlateNumber;
            this.enableRawFormat = enableRawFormat;
            this.tangCuongBienQuanDoi = tangCuongBienQuanDoi;
        }
    }
    public class ObjectTestBS
    {
        public int thoiGianXuLy { get; set; }
        public string sizeImage { get; set; }
        public double confidence { get; set; }
        public List<ListBienSo> ListBienSos { get; set; }
    }
    public class ListBienSo
    {
        public string BienSo { get; set; }
        public string MauBien { get; set; }
        public string DauDuoi { get; set; }
    }
    public class MQTT_WebBaoCao_BS
    {
        // Constructor
        public MQTT_WebBaoCao_BS()
        {
            toastIndex = -1;
            loiViPham = "";
            bienSo = "";
            mauBien = "";
            mauXe = "";
            loaiXe = "";
            hoTenDoiTuong = "";
            diaChiDoiTuong = "";
            ghiChuDoiTuong = "";
            donVi = "";
            fileRec = "";
            deltaTime = 0;
            fileAnh = "";
            fileAnhBS = "";
            fileAnhAN = "";
            thoiGian = "";//dd/MM/yyyy HH:mm:ss
            viTri = "";
            idElasticBienSo = "";
            IDEvent = -1;
            isDoiChieuOK = false;
        }
        public int toastIndex { get; set; }
        public string loiViPham { get; set; }
        public string bienSo { get; set; }

        public string mauBien { get; set; }
        public string mauXe { get; set; }
        public string loaiXe { get; set; }
        public string hoTenDoiTuong { get; set; }
        public string diaChiDoiTuong { get; set; }
        public string ghiChuDoiTuong { get; set; }
        public string donVi { get; set; }
        public string fileRec { get; set; }
        public int deltaTime { get; set; }
        public string fileAnh { get; set; }
        public string fileAnhBS { get; set; }
        public string fileAnhAN { get; set; }

        public string thoiGian { get; set; }
        public string viTri { get; set; }
        public Int64 IDEvent { get; set; }
        public string idElasticBienSo { get; set; }
        public bool isDoiChieuOK { get; set; }

    }


    #endregion

    public class ThongTinObjectKhongHienThi
    {
        // Constructor
        public ThongTinObjectKhongHienThi()
        {
            canhbaoKMBSAN = 0;//1-khuon mat, 2-bien so, 3-anninh
            loaiCanhBaoChiTiet = "";
            idEvent = -1;
            idElasticBienSo = "";
            bangEvent = "";
        }

        public int canhbaoKMBSAN { get; set; }
        public string loaiCanhBaoChiTiet { get; set; }
        public Int64 idEvent { get; set; }
        public string idElasticBienSo { get; set; }
        public string bangEvent { get; set; }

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

    public class PanelKhuonMat1AnhObject
    {
        // Constructor
        public PanelKhuonMat1AnhObject()
        {
            IdEvent = -1;
            EventDateTime = DateTime.Now;
            PathAIDacTinhKM = "";
            countLapLai = 0;
            MaUID = "";
            PathAnhKhuonMat = "";
            isDaLuuUIDLanDau = false;
        }
        public Int64 IdEvent { get; set; }
        public DateTime EventDateTime { get; set; }
        public string PathAIDacTinhKM { get; set; }
        public int countLapLai { get; set; }
        public string MaUID { get; set; }
        public string PathAnhKhuonMat { get; set; }
        public bool isDaLuuUIDLanDau { get; set; }

    }

}

