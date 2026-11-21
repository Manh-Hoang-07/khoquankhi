using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace STM_KhaiThac_AnNinh
{
    #region Loại cảnh báo an ninh
    /// <summary>
    /// Loại cảnh báo an ninh = chỉ số item của combo "Loại báo cáo" (frmBCAnNinh, frmBCAnNinhAnh).
    /// Giá trị trùng hằng BAOCAO_* trong hai form đó; đừng đổi số vì logic dựa theo chỉ số này.
    /// </summary>
    public enum LoaiCanhBaoAnNinh
    {
        DamDong = 0,    // Cảnh báo đám đông
        VungCam = 1,    // Xâm nhập vùng cấm
        KhoiChay = 2,   // Cảnh báo khói/cháy
        Nga = 3,        // Vùng cấm (khuôn mặt) / dừng đỗ (tùy form, theo BAOCAO_NGA)
        DanhNhau = 4
    }
    #endregion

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

    public class KhuonMatTuDong
    {
        // constructor
        public KhuonMatTuDong()
        {
            index = 0;
            ngayGio = DateTime.Now;
            anhDoiTuong = null;
            fileAnhAI = "";
            listAnhKM = new List<Bitmap>();
            listChiDetectFace = new List<bool>();
            listDacDiemKM = new List<byte[]>();
            listRecs = new List<Rectangle>();
            listScoreDetectFace = new List<float>();

            listFileAnhs = new List<string>();
            //listIDEvents = new List<Int64>();
            isDoiChieuThanhCong = false;
            diemDoiChieu = 0;        
            idNhanVienDoiChieu = -1;
            fileAnhTrungKhop = "";
            thoiGianNhanDang = 0;
            cameraidTruyenveView100 = 0;
     
        }

        public int index { get; set; }
        public DateTime ngayGio { get; set; }
        public Bitmap anhDoiTuong { get; set; }
        public string fileAnhAI { get; set; }
        public List<Bitmap> listAnhKM { get; set; }
        public List<bool> listChiDetectFace { get; set; }
        public List<byte[]> listDacDiemKM { get; set; }
        public List<Rectangle> listRecs { get; set; }

        public List<string> listFileAnhs { get; set; }
        public bool isDoiChieuThanhCong { get; set; }
        public double diemDoiChieu { get; set; }

        public Int64 idNhanVienDoiChieu { get; set; }
        public string fileAnhTrungKhop { get; set; }
        public long thoiGianNhanDang { get; set; }
        public int cameraidTruyenveView100 { get; set; }
        //public List<Int64> listIDEvents { get; set; }
        public List<float> listScoreDetectFace { get; set; }

    }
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
    public class ListDateTimeTimKiem
    {
        // constructor
        public ListDateTimeTimKiem()
        {
            tenBang = "";
            isghthoigian = false;
            dateTimeFrom = DateTime.Now;
            dateTimeTo = DateTime.Now;
        }
        public string tenBang { get; set; }
        public bool isghthoigian { get; set; }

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
    public class IDDoiChieuThanhCong
    {
        // constructor
        public IDDoiChieuThanhCong()
        {
            IDNhanVien = -1;
            index = 0;
            soLanLapLai = 0;
            diemDoiChieu = 0;
            fileAnhTrungKhop = "";
        }

        public Int64 IDNhanVien { get; set; }
        public int soLanLapLai { get; set; }
        public int diemDoiChieu { get; set; }
        public string fileAnhTrungKhop { get; set; }
        public int index { get; set; }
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
            chonIO1 = -1;
            chonIO2 = -1;
            chonIO3 = -1;
            chonIO4 = -1;
            chonIO5 = -1;
            chonIO6 = -1;
            chonIO7 = -1;
            chonIO8 = -1;
            ioDauRaDieuKhien1 = -1;
            ioDauRaDieuKhien2 = -1;
            ioDauRaDieuKhien3 = -1;
            ioDauRaDieuKhien4 = -1;
            ioDauRaDieuKhien5 = -1;
            ioDauRaDieuKhien6 = -1;
            ioDauRaDieuKhien7 = -1;
            ioDauRaDieuKhien8 = -1;
        }

        public bool isCam1 { get; set; }
        public bool isCam2 { get; set; }
        public bool isCam3 { get; set; }
        public bool isCam4 { get; set; }
        public bool isCam5 { get; set; }
        public bool isCam6 { get; set; }
        public bool isCam7 { get; set; }
        public bool isCam8 { get; set; }
        public int chonIO1 { get; set; }
        public int chonIO2 { get; set; }
        public int chonIO3 { get; set; }
        public int chonIO4 { get; set; }
        public int chonIO5 { get; set; }
        public int chonIO6 { get; set; }
        public int chonIO7 { get; set; }
        public int chonIO8 { get; set; }

        public int ioDauRaDieuKhien1 { get; set; }
        public int ioDauRaDieuKhien2 { get; set; }
        public int ioDauRaDieuKhien3 { get; set; }
        public int ioDauRaDieuKhien4 { get; set; }
        public int ioDauRaDieuKhien5 { get; set; }
        public int ioDauRaDieuKhien6 { get; set; }
        public int ioDauRaDieuKhien7 { get; set; }
        public int ioDauRaDieuKhien8 { get; set; }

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
        }

        public bool isIO1 { get; set; }
        public bool isIO2 { get; set; }
        public bool isIO3 { get; set; }
        public bool isIO4 { get; set; }
        public bool isIO5 { get; set; }
        public bool isIO6 { get; set; }
        public bool isIO7 { get; set; }
        public bool isIO8 { get; set; }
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
            key = "";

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
        public string key { get; set; }
    }
    public class ThongTinResponse
    {
        // constructor
        public ThongTinResponse()
        {
            fileanh = "";
            tencamera = "";
            ngaygio = "";
            score = 0;
            id_elastic = "";
        }

        public string fileanh { get; set; }
        public string tencamera { get; set; }
        public string ngaygio { get; set; }
        public double score { get; set; }
        public string id_elastic { get; set; }
    }

    public class ThongTinResponse2
    {
        // constructor
        public ThongTinResponse2()
        {
            thongTinResponse = new ObjectResponseFaceSearch();
            listChiTietJsons = new List<ObjectChiTietJson>();
        }

        public ObjectResponseFaceSearch thongTinResponse { get; set; }
        public List<ObjectChiTietJson> listChiTietJsons { get; set; }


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
    public class ThongTinResponseAI
    {
        // constructor
        public ThongTinResponseAI()
        {
            listFileDuLieusTT = new List<FileDuLieu>();
        }

        public List<FileDuLieu> listFileDuLieusTT { get; set; }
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
        }

        public int x { get; set; }
        public int y { get; set; }
        public int w { get; set; }
        public int h { get; set; }
        public double score { get; set; }
        public string fileanh { get; set; }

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
            IsDungDinhDangBS = false;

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
            PathImagePhuongTien = "";

            PathImageAIObj = "";

            PathImageToanCanh = "";
            PathImageToanCanhVeHinh = "";
            PathAIDacTinhKM = "";

            ChiTietJsonBienSoAI = new List<BienSoAI>();

            RecBienSo = new Rectangle();
            RecPhuongTien = new Rectangle();// Them vao de hien thi rec phuong tien
            RecGioiHan = new Rectangle();
            RecCanhBao = Rectangle.Empty;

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
        public bool IsDungDinhDangBS { get; set; }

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

    }

    public class KetQuaObjectAI_old2
    {
        public KetQuaObjectAI_old2()
        {
            IndexCam = 0;
            TenCam = "";

            EventDateTime = DateTime.Now;

            IdEvent = -1;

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

            PathImageAIObj = "";
            PathImageToanCanh = "";
            PathImageToanCanhVeHinh = "";
            PathAIDacTinhKM = "";

            ChiTietJsonBienSoAI = new List<BienSoAI>();

            RecBienSo = new Rectangle();
            RecPhuongTien = new Rectangle();// Them vao de hien thi rec phuong tien
            RecGioiHan = new Rectangle();
            RecCanhBao = Rectangle.Empty;

            LoiViPham = "";
            Tocdoxe = -1;
            MauBien = 0;
            MauXe = "";
            LoaiXe = 0;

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
        }
        public int IndexCam { get; set; }
        public string TenCam { get; set; }
        public string KinhDo { get; set; }
        public string ViDo { get; set; }
        public DateTime EventDateTime { get; set; }
        public Int64 IdEvent { get; set; }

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

        public string PathImageAIObj { get; set; }
        public string PathImageToanCanh { get; set; }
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

    }

    public class KetQuaKhuonMat_old
    {
        // Constructor
        public KetQuaKhuonMat_old()
        {
            TenCam = "";
            FaceDateTime = DateTime.Now;
            FaceImage = null;
            isDoiChieuOK = false;
            IDEvent = -1;
            loaiBaoCao = "";
            TenDoiTuong = "";
            IDDoiTuong = 0;
            indexCam = 0;
            dacdiemKM = null;

        }

        public string TenCam { get; set; }
        public DateTime FaceDateTime { get; set; }
        public Bitmap FaceImage { get; set; }
        public bool isDoiChieuOK { get; set; }
        public Int64 IDEvent { get; set; }
        public string loaiBaoCao { get; set; }
        public string TenDoiTuong { get; set; }
        public Int64 IDDoiTuong { get; set; }
        public int indexCam { get; set; }
        public byte[] dacdiemKM { get; set; }
    }

    public class KetQuaKhuonMat
    {
        // Constructor
        public KetQuaKhuonMat()
        {
            BienSo = "";
            TenCam = "";
            KinhDo = "";
            ViDo = "";
            FaceDateTime = DateTime.Now;
            isDoiChieuOK = false;
            IDEvent = -1;
            loaiBaoCao = "";
            TenDoiTuong = "";
            IDDoiTuong = 0;
            indexCam = 0;
            fileAnh = "";
            chiTietJsonBienSoAI = new List<BienSoAI>();
            recBienSo = new Rectangle();
            recGioiHan = new Rectangle(); // Them vao de hien thi rec phuong tien
            fileAnhTrungKhop = "";
            isMoCua = true;
            recCanhBao = Rectangle.Empty;
            idEvent = -1;
            LoiViPham = "";

            tocdoxe = -1;
            mauBien = 0;
            mauXe = "";
            loaiXe = 0;

            donViTruyTim = "";
            ghiChuBienSoDen = "";
        }
        public string BienSo { get; set; }
        public string TenCam { get; set; }
        public string KinhDo { get; set; }
        public string ViDo { get; set; }

        public DateTime FaceDateTime { get; set; }
        public bool isDoiChieuOK { get; set; }
        public Int64 IDEvent { get; set; }
        public string loaiBaoCao { get; set; }
        public string TenDoiTuong { get; set; }
        public Int64 IDDoiTuong { get; set; }
        public int indexCam { get; set; }
        public string fileAnh { get; set; }
        public List<BienSoAI> chiTietJsonBienSoAI { get; set; }
        public Rectangle recBienSo { get; set; }

        public Rectangle recGioiHan { get; set; } // Them vao de hien thi Rec phuong tien

        public string fileAnhTrungKhop { get; set; }
        public bool isMoCua { get; set; }
        public Rectangle recCanhBao { get; set; }
        public Int64 idEvent { get; set; }
        public string LoiViPham { get; set; }
        public int tocdoxe { get; set; }
        public int mauBien { get; set; }
        public string mauXe { get; set; }
        public int loaiXe { get; set; }
        public string donViTruyTim { get; set; }
        public string ghiChuBienSoDen { get; set; }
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

    public class ObjectKetQuaSSVectorDoiChieu
    {
        // Constructor
        public ObjectKetQuaSSVectorDoiChieu()
        {
            idEvent = -1;
            fileAnh = "";
            cosine_similarity = 0.0f;
            eucli_similarity = 0.0f;
            soKMDoiChieu = 0;
            ngaygio = "";
        }

        public Int64 idEvent { get; set; }
        public string fileAnh { get; set; }
        public float cosine_similarity { get; set; }
        public float eucli_similarity { get; set; }
        public Int64 soKMDoiChieu { get; set; }
        public string ngaygio { get; set; }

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
            identificationResults = new List<IdentificationResult>();
        }

        public int x { get; set; }
        public int y { get; set; }
        public int w { get; set; }
        public int h { get; set; }
        public string face_img_path { get; set; }
        public string sex { get; set; }
        public int age { get; set; }
        public double detection_score { get; set; }
        public List<IdentificationResult> identificationResults { get; set; }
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

    public class ObjectRequestFaceSearch
    {
        // constructor
        public ObjectRequestFaceSearch()
        {
            face_vector = "";
            date_from = "";
            date_to = "";
            table_name = "";

            sex = "";
            age = 0;
            cam_name = "";
            cam_location = "";
            cam_group_name = "";

            max_result = 500;
            min_score = 0;
            key = MainForm.configs.apiFaceKey;
        }
        public string face_vector { get; set; }
        public string date_from { get; set; }
        public string date_to { get; set; }
        public string table_name { get; set; }
        public string sex { get; set; }
        public int age { get; set; }
        public string cam_name { get; set; }
        public string cam_location { get; set; }
        public string cam_group_name { get; set; }
        public int max_result { get; set; }
        public double min_score { get; set; }
        public string key { get; set; }
    }

    public class ObjectResponseFaceSearch
    {
        // constructor
        public ObjectResponseFaceSearch()
        {
            face_img_path = "";
            event_date_time = "";
            sex = "";
            age = 0;
            cam_name = "";
            cam_location = "";
            cam_group_name = "";
            score = 0;
            event_id = "";
            ipMayXuLy = Configuration.ipMayXuLyKhuonMat;
        }

        public string face_img_path { get; set; }
        public string event_date_time { get; set; }
        public string sex { get; set; }
        public int age { get; set; }
        public string cam_name { get; set; }
        public string cam_location { get; set; }
        public string cam_group_name { get; set; }
        public double score { get; set; }
        public string event_id { get; set; }
        public string ipMayXuLy { get; set; }

    }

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

    public class NodeElastic
    {
        // constructor
        public NodeElastic()
        {
            uriES = "";
            userES = "";
            passES = "";
            keyES = "";
        }

        public string uriES { get; set; }
        public string userES { get; set; }
        public string passES { get; set; }
        public string keyES { get; set; }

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
        //public string ChiTietJsonBienSoAI { get; set; }       
        //public string ChiTietJsonLoaiXeAI { get; set; }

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

        //public string ChiTietJsonBienSoAI { get; set; }
        //public string ChiTietJsonLoaiXeAI { get; set; }

    }

    public class BienSoLuuES_update
    {
        public string PlateNumber { get; set; }
        public bool XacNhanXoa { get; set; }
    }

    public class BienSoLuuES_KiemDuyet
    {
        public int TocDoXe { get; set; }// tuong duong TrangThaiKiemDuyet; -1,0- chua kiem duyet, 1-kiem duyet dung, 2-kiem duyet sai
        public string LyDoBoBienSo { get; set; }// tuong duong GhiChuKiemDuyet
        public string ChucVu { get; set; }// tuong duong NguoiKiemDuyet
    }

    public class ListDateTimeTimKiemTheoNgay
    {
        // constructor
        public ListDateTimeTimKiemTheoNgay()
        {
            dateTimeFrom = DateTime.Now;
            dateTimeTo = DateTime.Now;
            //xemay = 0;
            otocon = 0;
            otokhach = 0;
            //ototai = 0;
            tatca = 0;
        }

        public DateTime dateTimeFrom { get; set; }
        public DateTime dateTimeTo { get; set; }
        //public Int64 xemay { get; set; }
        public Int64 otocon { get; set; }
        public Int64 otokhach { get; set; }
        public Int64 ototai { get; set; }
        public Int64 tatca { get; set; }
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

    public class TraLoiFull_AI_DanhNhauNguoiColor
    {
        // constructor
        public TraLoiFull_AI_DanhNhauNguoiColor()
        {
            listDanhNhaus = new List<VuKhiChayAI>();
            listNguois = new List<VuKhiChayAI>();
            colorAI = new ColorRGB_AI();
        }

        public List<VuKhiChayAI> listDanhNhaus { get; set; }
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

    public class ObjectRequestLuuLuongSearch
    {
        // constructor
        public ObjectRequestLuuLuongSearch()
        {
            hesoquydoiSangGio = 1;
            listRequestLuuLuongs = new List<ObjectLuuLuongSearch>();
        }

        public int hesoquydoiSangGio { get; set; }
        public List<ObjectLuuLuongSearch> listRequestLuuLuongs { get; set; }
    }

    public class ObjectLuuLuongSearch
    {
        // constructor
        public ObjectLuuLuongSearch()
        {
            tenBang = "";
            maSoDiemGS = 0;
            vitri = "";
            dateFrom = "";
            dateTo = "";
            indexGio = 0;

        }
        public string tenBang { get; set; }
        public string vitri { get; set; }
        public int maSoDiemGS { get; set; }
        public string dateFrom { get; set; }
        public string dateTo { get; set; }
        public int indexGio { get; set; }


    }

    public class ObjectResponseLuuLuongSearch
    {
        // constructor
        public ObjectResponseLuuLuongSearch()
        {
            oto = 0;
            xehaibanh = 0;
            xetai = 0;
            xebus = 0;
            vitri = "";
            maSoDiemGS = -1;
        }

        public Int64 oto { get; set; }
        public Int64 xehaibanh { get; set; }
        public Int64 xetai { get; set; }
        public Int64 xebus { get; set; }
        public string vitri { get; set; }
        public int maSoDiemGS { get; set; }
    }
    public class ObjectResponseLuuLuongSearchCount
    {
        // constructor
        public ObjectResponseLuuLuongSearchCount()
        {
            count = 0;
            indexGio = 0;
            maSoDiemGS = -1;
        }

        public Int64 count { get; set; }
        public int indexGio { get; set; }
        public int maSoDiemGS { get; set; }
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
            serverPort = 1883;
        }

        public bool isSuDungMQTT { get; set; }
        public string serverIP { get; set; }
        public int serverPort { get; set; }
    }







    #endregion

    public class TaiAnhMayThuDucObject
    {
        // constructor
        public TaiAnhMayThuDucObject()
        {
            tenThuMucAnh = "";
            linkAnhHttp = "";
            fileAnhLocal = "";
        }
        public string tenThuMucAnh { get; set; }
        public string linkAnhHttp { get; set; }
        public string fileAnhLocal { get; set; }

    }
    /// <summary>Trạng thái của một thiết bị (bộ IO, điểm báo động, camera) trong bản tin của Server: 0 chưa biết, 1 có cảnh báo, 2 bình thường.</summary>
    public class MQTT_TrangThaiThietBi
    {
        public string ten { get; set; }
        public string ip { get; set; }
        public int trangThai { get; set; }
    }

    public class MQTT_TuKyThuat_Object
    {
        // Constructor
        public MQTT_TuKyThuat_Object()
        {
            thoiGian = DateTime.Now;
            isCoCanhBao = false;
            boIO = new List<MQTT_TrangThaiThietBi>();
            baoDong = new List<MQTT_TrangThaiThietBi>();
            cam = new List<MQTT_TrangThaiThietBi>();
            trangThaiAdam = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong1 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong2 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong3 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong4 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong5 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiCam1 = 0;
            trangThaiCam2 = 0;
            trangThaiCam3 = 0;
            trangThaiCam4 = 0;
            trangThaiCam5 = 0;
            trangThaiCam6 = 0;
        }
        public DateTime thoiGian { get; set; }
        public bool isCoCanhBao { get; set; }
        public int trangThaiAdam { get; set; }

        // Danh sách đầy đủ do Server gửi (số lượng tùy ý), cùng thứ tự với cấu hình tủ
        public List<MQTT_TrangThaiThietBi> boIO { get; set; }
        public List<MQTT_TrangThaiThietBi> baoDong { get; set; }
        public List<MQTT_TrangThaiThietBi> cam { get; set; }

        // Các trường cũ (5 báo động đầu, 6 camera đầu): dùng khi nhận bản tin của Server đời cũ chưa có danh sách
        public int trangThaiBaoDong1 { get; set; }
        public int trangThaiBaoDong2 { get; set; }
        public int trangThaiBaoDong3 { get; set; }
        public int trangThaiBaoDong4 { get; set; }
        public int trangThaiBaoDong5 { get; set; }
        public int trangThaiCam1 { get; set; }
        public int trangThaiCam2 { get; set; }
        public int trangThaiCam3 { get; set; }
        public int trangThaiCam4 { get; set; }
        public int trangThaiCam5 { get; set; }
        public int trangThaiCam6 { get; set; }
    }

    public class MQTT_MayTinh_Object
    {
        // Constructor
        public MQTT_MayTinh_Object()
        {
            thoiGian = DateTime.Now;
            isCoCanhBao = false;
            trangThaiIP = 0;
            cpu = "";
            ram = "";
            download = "";
            upload = "";
            ssd = "";
            data = "";
            phanMem1 = "";
            phanMem2 = "";
            phanMem3 = "";
        }
        public DateTime thoiGian { get; set; }
        public bool isCoCanhBao { get; set; }
        public int trangThaiIP { get; set; }
        public string cpu { get; set; }
        public string ram { get; set; }
        public string download { get; set; }
        public string upload { get; set; }
        public string ssd { get; set; }
        public string data { get; set; }
        public string phanMem1 { get; set; }
        public string phanMem2 { get; set; }
        public string phanMem3 { get; set; }
    }
}

