using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using STM_KhaiThac_AnNinh.Core.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace STM_KhaiThac_AnNinh.Models.Settings
{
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

    public class ListDateTimeTimKiemTheoNgay
    {
        // constructor
        public ListDateTimeTimKiemTheoNgay()
        {
            dateTimeFrom = DateTime.Now;
            dateTimeTo = DateTime.Now;
            otocon = 0;
            otokhach = 0;
            tatca = 0;
        }

        public DateTime dateTimeFrom { get; set; }
        public DateTime dateTimeTo { get; set; }
        public Int64 otocon { get; set; }
        public Int64 otokhach { get; set; }
        public Int64 ototai { get; set; }
        public Int64 tatca { get; set; }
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

    public class ObjectCamera
    {
        // constructor
        public ObjectCamera()
        {
            settings = new System.Collections.Generic.Dictionary<string, string>();
            tenCam = "";
        }

        /// <summary>Cấu hình camera như phần mềm nhận dạng đã khai (RecordingFiles.CreateLiveCameraLookup).</summary>
        public System.Collections.Generic.Dictionary<string, string> settings { get; set; }
        public string tenCam { get; set; }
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
}
