using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using STM_AnNinh.Models.AI;

namespace STM_AnNinh.Models.Results
{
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

        // Chỉ dùng khi chia sẻ sang VMS, không nằm trong bản tin MQTT
        /// <summary>Độ tin cậy AI trả về (0-1 hoặc 0-100); 0 = không có.</summary>
        [Newtonsoft.Json.JsonIgnore]
        public double DoTinCay { get; set; }
        /// <summary>Nhãn AI (fire, smoke, gun...); null = không có.</summary>
        [Newtonsoft.Json.JsonIgnore]
        public string NhanAI { get; set; }
        /// <summary>Khung đối tượng gây sự kiện trên ảnh toàn cảnh.</summary>
        [Newtonsoft.Json.JsonIgnore]
        public Rectangle RecSuKien { get; set; }
        /// <summary>Số người trong sự kiện đám đông; 0 = không có.</summary>
        [Newtonsoft.Json.JsonIgnore]
        public int SoNguoiAI { get; set; }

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
