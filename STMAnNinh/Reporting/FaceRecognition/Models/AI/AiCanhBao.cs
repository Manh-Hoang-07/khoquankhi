using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using STM_KhaiThac_AnNinh.Models.Results;

namespace STM_KhaiThac_AnNinh.Models.AI
{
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
        /// <summary>Dữ liệu để mở form chi tiết mới (biển số / người đã nhận dạng); null thì mở form cũ theo loaiBaoCao.</summary>
        public KetQuaObjectAI ketQua { get; set; }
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
}
