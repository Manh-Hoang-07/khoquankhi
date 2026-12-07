using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_AnNinh
{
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

    public class TraLoiFull_AI_NguoiXe
    {
        // constructor
        public TraLoiFull_AI_NguoiXe()
        {
            message = "";
            ketquaNDNguoiXe = new List<VuKhiChayAI>();
        }

        public string message { get; set; }
        public List<VuKhiChayAI> ketquaNDNguoiXe { get; set; }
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
    }
}
