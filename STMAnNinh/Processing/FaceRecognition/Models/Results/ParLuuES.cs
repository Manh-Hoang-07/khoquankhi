using System;
using System.Collections.Generic;
using System.Drawing;

namespace STM_AnNinh.Models.Results
{
    /// <summary>
    /// Document người (PAR) ghi vào Elasticsearch, index tblpar_yyyy_MM.
    /// Khác với ParLuuES 3 trường của app khai thác (chỉ để đếm), document
    /// này đủ trường để app khai thác / Web tìm theo camera, giờ, giới tính,
    /// trang phục, mũ/balo và embedding. App xử lý (STMAnNinh) là bên ghi —
    /// theo đúng mẫu biển số (ucCamera.BienSo.Luu.cs -> tbleventbs_yyyy_MM).
    /// Không lưu PostgreSQL: PAR là sự kiện dạng append-only, truy vấn theo
    /// thuộc tính, không cần join nhân viên / mở cửa như khuôn mặt.
    /// </summary>
    public class ParLuuES
    {
        public ParLuuES()
        {
            CameraID = 0;
            ngaygio = DateTime.Now;
            IPMayXuLy = "";
            track_id = -1;
            detection_score = 0;
            gender = "";
            gender_score = 0;
            top = "";
            top_score = 0;
            bottom = "";
            bottom_score = 0;
            hat = false;
            hat_score = 0;
            bag = false;
            bag_score = 0;
            recPerson = "";
            recGioiHan = "";
            fileAnhCrop = "";
            fileAnhGoc = "";
            embedding = new List<float>();
            recognizeTime = 0;
            traLoiFull_AI = "";
        }

        // Giữ 3 trường cũ của app khai thác để service đếm / tìm kiếm tương thích.
        public int CameraID { get; set; }
        public DateTime ngaygio { get; set; }
        public string IPMayXuLy { get; set; }

        // Bổ sung — theo ParSearchResult của app khai thác.
        public string camera_name { get; set; } = "";
        public int? track_id { get; set; }
        public string event_date_time { get; set; } = "";
        public string fileAnhCrop { get; set; }
        public string fileAnhGoc { get; set; }
        public double detection_score { get; set; }
        public string gender { get; set; }
        public double gender_score { get; set; }
        public string top { get; set; }
        public double top_score { get; set; }
        public string bottom { get; set; }
        public double bottom_score { get; set; }
        public bool hat { get; set; }
        public double hat_score { get; set; }
        public bool bag { get; set; }
        public double bag_score { get; set; }
        public List<float> embedding { get; set; }   // 512 số, đã chuẩn hoá L2
        public string recPerson { get; set; }        // "x;y;w;h"
        public string recGioiHan { get; set; }        // "x;y;w;h"
        public int recognizeTime { get; set; }       // ms gọi AI
        public string traLoiFull_AI { get; set; }    // JSON nguyên bản trả về từ AI
    }

    /// <summary>Mục chờ ghi ES — tương tự ObjectBS_ElasticSearch của biển số.</summary>
    public class ObjectPar_ElasticSearch
    {
        public ObjectPar_ElasticSearch()
        {
            fileAnhGoc = "";
            ngayGio = DateTime.Now;
            CamID = 0;
            recPerson = Rectangle.Empty;
            recGioiHan = Rectangle.Empty;
            fileAnhCrop = "";
            traLoiFull_AI = "";
            embedding = new List<float>();
        }

        public string fileAnhGoc { get; set; }
        public string fileAnhCrop { get; set; }
        public DateTime ngayGio { get; set; }
        public int CamID { get; set; }
        public Rectangle recPerson { get; set; }
        public Rectangle recGioiHan { get; set; }
        public int? track_id { get; set; } = -1;
        public double detection_score { get; set; }
        public string gender { get; set; } = "";
        public double gender_score { get; set; }
        public string top { get; set; } = "";
        public double top_score { get; set; }
        public string bottom { get; set; } = "";
        public double bottom_score { get; set; }
        public bool hat { get; set; }
        public double hat_score { get; set; }
        public bool bag { get; set; }
        public double bag_score { get; set; }
        public List<float> embedding { get; set; }
        public int recognizeTime { get; set; }
        public string traLoiFull_AI { get; set; }
    }
}
