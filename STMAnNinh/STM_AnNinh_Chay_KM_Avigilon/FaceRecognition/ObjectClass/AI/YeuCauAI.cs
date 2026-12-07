using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_AnNinh
{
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
            re_check = false;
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
        public bool re_check { get; set; }
        public string key { get; set; }

    }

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
    }
}
