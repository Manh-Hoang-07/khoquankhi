using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Models.AI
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
            key = AppState.configs.apiFaceKey;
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
            key = AppState.configs.apiFaceKey;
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
            key = AppState.configs.apiFaceKey;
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
}
