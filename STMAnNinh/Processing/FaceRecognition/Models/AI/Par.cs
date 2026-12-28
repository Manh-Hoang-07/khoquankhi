using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace STM_AnNinh.Models.AI
{
    // ------------------------------------------------------------------
    // DTO "Người" (PAR) — phát hiện TOÀN THÂN + đặc trưng, KHÔNG nhận dạng
    // danh tính. Khác hẳn khuôn mặt (face_id / employee_id / mở cửa) và
    // khác hẳn biển số. Copy đúng kiểu từ app khai thác
    // (dl_khaithac_anninh_v4 / FaceRecognition/Enums.cs), chỉ đổi namespace.
    //
    // AI PAR riêng: POST /NhanDangPARAI000000 nhận ParRequest, trả
    // List<ParPersonResult>; POST /TimKiemPARAI000000 nhận ParSearchRequest,
    // trả List<ParSearchResult>. AI chỉ trả kết quả JSON về app; app tự ghi
    // Elasticsearch tblpar_yyyy_MM (xem Models/Results/ParLuuES.cs).
    // ------------------------------------------------------------------

    /// <summary>Đặc điểm của một người (PAR).</summary>
    public class ParAttributes
    {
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
    }

    /// <summary>Một người được phát hiện (khung toàn thân).</summary>
    public class ParPersonResult
    {
        public int x { get; set; }
        public int y { get; set; }
        public int w { get; set; }
        public int h { get; set; }
        public double detection_score { get; set; }
        public ParAttributes par { get; set; }
        public List<float> embedding { get; set; }   // 512 số, đã chuẩn hoá L2
    }

    /// <summary>Yêu cầu nhận diện người trên 1 ảnh (POST /NhanDangPARAI000000).</summary>
    public class ParRequest
    {
        public ParRequest()
        {
            input_img_path = "";
            output_img_path = "";
            cam_name = "";
            cam_location = "";
            cam_group_name = "";
            max_result = 100;
            min_score = 0;
            rec_gh_x = 0;
            rec_gh_y = 0;
            rec_gh_w = 0;
            rec_gh_h = 0;
            person_w_min = 0;
            person_w_max = 0;
            person_h_min = 0;
            person_h_max = 0;
            // Giữ các trường cũ của ObjectRequestAIFace (mặc định 0) để server
            // dùng chung mã xử lý với khuôn mặt không bị thiếu trường.
            face_w_min = 0;
            face_w_max = 0;
            face_h_min = 0;
            face_h_max = 0;
            faceAI_mode = 0;
            save_database = 0; // app STMAnNinh tự ghi ES, AI không ghi
            key = "";
        }

        public string input_img_path { get; set; }   // base64 của ảnh gốc
        public string output_img_path { get; set; }
        public string cam_name { get; set; }
        public string cam_location { get; set; }
        public string cam_group_name { get; set; }
        public int max_result { get; set; }
        public double min_score { get; set; }        // % 0-100; 0 = không lọc
        public int rec_gh_x { get; set; }
        public int rec_gh_y { get; set; }
        public int rec_gh_w { get; set; }
        public int rec_gh_h { get; set; }
        public int person_w_min { get; set; }
        public int person_w_max { get; set; }
        public int person_h_min { get; set; }
        public int person_h_max { get; set; }
        public int face_w_min { get; set; }
        public int face_w_max { get; set; }
        public int face_h_min { get; set; }
        public int face_h_max { get; set; }
        public int faceAI_mode { get; set; }
        public int save_database { get; set; }
        public string key { get; set; }
    }

    /// <summary>Yêu cầu tìm kiếm người (POST /TimKiemPARAI000000).</summary>
    public class ParSearchRequest
    {
        public string par_vector { get; set; } = "";
        public string table_name { get; set; } = "";   // để "" -> server tự suy ra tblpar_YYYY_MM
        public string date_from { get; set; } = "";
        public string date_to { get; set; } = "";
        public List<int> camera_id { get; set; } = new List<int>();
        public string camera_name { get; set; } = "";
        public int track_id { get; set; } = -1;          // -1 = bỏ qua
        public List<string> gender { get; set; } = new List<string>();
        public List<string> top { get; set; } = new List<string>();
        public List<string> bottom { get; set; } = new List<string>();
        public List<bool> hat { get; set; } = new List<bool>();
        public List<bool> bag { get; set; } = new List<bool>();
        public int max_result { get; set; } = 100;
        public double min_score { get; set; } = 0;       // phần trăm 0-100; 0 = không lọc
        public string key { get; set; } = "";
    }

    public class RectPerson
    {
        public int x { get; set; } = 0;
        public int y { get; set; } = 0;
        public int w { get; set; } = 0;
        public int h { get; set; } = 0;
    }

    /// <summary>Kết quả tìm kiếm người — cũng là hình dạng document ghi vào ES.</summary>
    public class ParSearchResult
    {
        public int? camera_id { get; set; } = 0;
        public string camera_name { get; set; } = "";
        public int? track_id { get; set; } = 0;
        public string event_date_time { get; set; } = "";
        public string fileAnhCrop { get; set; } = "";
        public string fileAnhGoc { get; set; } = "";
        public RectPerson rectPerson { get; set; } = new RectPerson();
        public string gender { get; set; } = "";
        public string top { get; set; } = "";
        public string bottom { get; set; } = "";
        public bool hat { get; set; } = false;
        public bool bag { get; set; } = false;
        public double? score { get; set; } = 70;   // % giống (null khi không gửi par_vector)
        public string event_id { get; set; } = "";
        public string ipmayxuly { get; set; } = "";

        // Trường bổ sung (server PAR chưa trả — để sẵn sàng khi service bổ sung).
        public string cam_xuc { get; set; } = "";
        public string khau_trang { get; set; } = "";
        public string deo_kinh { get; set; } = "";
    }

    // Converter khoan dung cho bool: chấp nhận true/false, "true"/"false", "1"/"0",
    // "có"/"không", số, null hoặc chuỗi lạ (coi như false) -> tránh lỗi deserialize
    // khi service PAR trả hat/bag dưới dạng chuỗi.
    public class LenientBoolConverter : JsonConverter<bool>
    {
        public override bool ReadJson(JsonReader reader, Type objectType,
            bool existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.Boolean:
                    return Convert.ToBoolean(reader.Value);
                case JsonToken.Integer:
                    return Convert.ToInt64(reader.Value) != 0;
                case JsonToken.Float:
                    return Convert.ToDouble(reader.Value) != 0;
                case JsonToken.String:
                    string s = (reader.Value as string)?.Trim().ToLowerInvariant();
                    return s == "true" || s == "1" || s == "có" || s == "yes" || s == "y";
                default:
                    return false; // Null hoặc token khác
            }
        }

        public override void WriteJson(JsonWriter writer, bool value,
            JsonSerializer serializer) => writer.WriteValue(value);
    }
}
