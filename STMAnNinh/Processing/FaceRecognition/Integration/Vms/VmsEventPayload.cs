using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Integration.Vms
{
    /// <summary>
    /// Chuyển sự kiện nhận dạng thành dữ liệu gửi VMS, cùng cấu trúc với _build_vms_payload của SS-AITracking (event_publisher.py).
    /// Tạo đối tượng này là chép giá trị ngay: sự kiện gốc còn bị sửa tiếp sau khi phát (vd. NhanDangEmotionKT_Kinh đổi LoaiBaoCao).
    /// </summary>
    public class VmsEventPayload
    {
        class Kind
        {
            public int AiType;
            public string EventType, Trigger, RuleName;
            /// <summary>objectType khi sự kiện không có nhãn riêng của AI.</summary>
            public string ObjectType = "person";
        }

        // aiType / eventType theo bảng mã của VMS; khóa = KetQuaObjectAI.LoaiBaoCao
        static readonly Dictionary<string, Kind> kinds = new Dictionary<string, Kind>
        {
            { "khuon_mat", new Kind { AiType = 1, EventType = "FaceRecognition", Trigger = "face_recognition", RuleName = "Nhận dạng khuôn mặt" } },
            { "bien_so", new Kind { AiType = 20, EventType = "ANPR", Trigger = "anpr_snapshot", RuleName = "Nhận dạng biển số" } },
            { "khoi_chay", new Kind { AiType = 43, EventType = "FireSmoke", Trigger = "fire_smoke", RuleName = "Khói lửa", ObjectType = "fire" } },
            { "vu_khi", new Kind { AiType = 42, EventType = "WeaponDetection", Trigger = "weapon_detection", RuleName = "Vũ khí", ObjectType = "weapon" } },
            { "dam_dong", new Kind { AiType = 62, EventType = "CrowdDetection", Trigger = "crowd_roi", RuleName = "Đám đông" } },
            { "vung_cam", new Kind { AiType = 60, EventType = "Intrusion", Trigger = "region_enter", RuleName = "Xâm nhập vùng cấm" } },
            { "nga", new Kind { AiType = 5, EventType = "FallDetection", Trigger = "fall_detection", RuleName = "Ngã" } },
            { "roi_di", new Kind { AiType = 6, EventType = "StaffAbsence", Trigger = "staff_absence", RuleName = "Rời vị trí" } },
            { "khautrang_kinhram", new Kind { AiType = 95, EventType = "Other", Trigger = "mask_sunglasses", RuleName = "Đeo khẩu trang, kính râm" } },
        };

        // cùng mã màu với SS-AITracking: 0 trắng, 1 xanh, 2 đỏ, 3 vàng
        static readonly string[] plateColors = { "white", "blue", "red", "yellow" };

        public readonly string Type;
        public readonly int CameraId;
        readonly DateTime time;
        readonly JObject payload;
        readonly Rectangle cropBox;
        readonly string framePath, cropPath, platePath;

        VmsEventPayload(KetQuaObjectAI e, Kind kind)
        {
            Type = e.LoaiBaoCao;
            CameraId = e.IndexCam;
            time = e.EventDateTime;
            bool plate = Type == "bien_so", face = Type == "khuon_mat" || Type == "khautrang_kinhram";

            framePath = e.PathImageToanCanh;
            cropPath = plate ? e.PathImagePhuongTien : e.PathImageAIObj;
            platePath = plate ? e.PathImageAIObj : null;
            Rectangle box = plate ? e.RecPhuongTien
                : face ? new Rectangle(e.FaceRecX, e.FaceRecY, e.FaceRecWidth, e.FaceRecHeight)
                : e.RecSuKien.IsEmpty ? e.RecCanhBao : e.RecSuKien;
            cropBox = box;

            string source = string.IsNullOrWhiteSpace(e.IpMayXuLy) ? Environment.MachineName : e.IpMayXuLy.Trim();
            string record = !string.IsNullOrEmpty(e.idElasticBienSo) ? e.idElasticBienSo : e.IdEvent > 0 ? e.IdEvent.ToString(CultureInfo.InvariantCulture) : "0";
            string objectType = !plate && !face && !string.IsNullOrWhiteSpace(e.NhanAI) ? e.NhanAI.Trim() : kind.ObjectType;

            var data = new JObject
            {
                ["ruleId"] = Type,
                ["ruleName"] = kind.RuleName,
                ["triggerType"] = kind.Trigger,
                ["trackId"] = 0,
                [plate ? "vehicleType" : "objectType"] = plate ? VehicleType(e) : objectType,
                [plate ? "vehicleBbox" : "objectBbox"] = Box(box),
                ["direction"] = "",
                ["speed"] = 0,
                ["stopDurationSec"] = 0,
                ["locationName"] = e.TenCam ?? "",
                ["longitude"] = e.KinhDo ?? "",
                ["latitude"] = e.ViDo ?? "",
            };
            int confidence = Percent(e.DoTinCay);
            string description = kind.RuleName + (string.IsNullOrWhiteSpace(e.TenCam) ? "" : " - " + e.TenCam);

            if (plate)
            {
                BienSoAI ai = e.ChiTietJsonBienSoAI == null ? null : e.ChiTietJsonBienSoAI.FirstOrDefault(b => b != null && b.bienso == e.BienSo);
                int plateConfidence = ai == null ? confidence : Percent(ai.confident);
                if (confidence == 0) confidence = plateConfidence;
                data["plateNumber"] = e.BienSo ?? "";
                data["plateColor"] = e.MauBien >= 0 && e.MauBien < plateColors.Length ? plateColors[e.MauBien] : "";
                data["plateRegion"] = "VN";
                data["plateBbox"] = Box(e.RecBienSo);
                data["plateConfidence"] = plateConfidence;
                data["vehicleColor"] = e.MauXe ?? "";
                if (e.IsDoiChieuOK)
                {
                    data["watchlistMatched"] = true;
                    data["watchlistName"] = e.TenDoiTuong ?? "";
                }
                description += " - " + e.BienSo;
            }
            else if (face)
            {
                double similarity = e.IsDoiChieuOK ? Math.Round(Math.Max(0, Math.Min(100, e.DiemDoiChieuHienThi)) / 100, 4) : 0;
                data["faceStatus"] = e.IsDoiChieuOK ? "recognized" : "unknown";
                data["personId"] = e.IsDoiChieuOK && e.IdDoiTuong > 0 ? e.IdDoiTuong.ToString(CultureInfo.InvariantCulture) : "";
                data["personName"] = e.IsDoiChieuOK ? e.TenDoiTuong ?? "" : "";
                data["similarity"] = similarity;
                data["faceBbox"] = Box(box);
                if (e.Tuoi > 0) data["faceAge"] = e.Tuoi;
                if (!string.IsNullOrWhiteSpace(e.GioiTinh)) data["faceGender"] = e.GioiTinh;
                if (Type == "khautrang_kinhram")
                {
                    data["faceMask"] = "mask";
                    data["faceGlasses"] = "sunglasses";
                }
                if (e.IsDoiChieuOK) description += " - " + e.TenDoiTuong;
            }
            else
            {
                data["confidence"] = confidence == 0 ? 90 : confidence;
                if (Type == "khoi_chay") data["fireSmokeClass"] = objectType;
                if (Type == "vu_khi") data["weaponClass"] = objectType;
                if (Type == "nga")
                {
                    data["poseBehavior"] = "fall";
                    data["personBbox"] = Box(box);
                }
                if (Type == "dam_dong" && e.SoNguoiAI > 0) data["personCount"] = e.SoNguoiAI;
            }

            payload = new JObject
            {
                ["schemaVersion"] = 1,
                ["eventId"] = source + ":" + CameraId + ":" + Type + ":" + kind.Trigger + ":" + record + ":" + VmsWebhookClient.UnixMs(time),
                ["sourceId"] = source,
                ["cameraId"] = CameraId.ToString(CultureInfo.InvariantCulture),
                ["aiType"] = kind.AiType,
                ["eventType"] = kind.EventType,
                ["eventDescription"] = description,
                ["eventTime"] = VmsWebhookClient.Iso(time),
                ["confidence"] = confidence == 0 ? 90 : confidence,   // không có độ tin cậy: 90, như SS-AITracking
                ["data"] = data,
            };
        }

        /// <summary>null nếu loại sự kiện này không chia sẻ được.</summary>
        public static VmsEventPayload From(KetQuaObjectAI e)
        {
            Kind kind;
            return e != null && e.LoaiBaoCao != null && kinds.TryGetValue(e.LoaiBaoCao, out kind) ? new VmsEventPayload(e, kind) : null;
        }

        /// <summary>JSON gửi đi, với mã camera trên VMS (rỗng: giữ id camera của hệ thống này).</summary>
        public JObject ToJson(string vmsCameraId)
        {
            payload["cameraId"] = string.IsNullOrWhiteSpace(vmsCameraId) ? CameraId.ToString(CultureInfo.InvariantCulture) : vmsCameraId.Trim();
            return payload;
        }

        /// <summary>Đọc các ảnh được chọn gửi kèm; ảnh không đọc được thì bỏ qua. Gọi ở luồng gửi, không gọi ở luồng camera.</summary>
        public List<VmsImage> LoadImages(VmsShareSettings settings)
        {
            var images = new List<VmsImage>();
            byte[] frame = settings.IncludeFrame || settings.IncludeCrop ? Read(framePath) : null;
            if (settings.IncludeFrame) Add(images, "frame", frame);
            if (settings.IncludePlate) Add(images, "plate", Read(platePath));
            if (settings.IncludeCrop) Add(images, "crop", Read(cropPath) ?? Crop(frame, cropBox));
            return images;
        }

        static void Add(List<VmsImage> images, string key, byte[] jpeg)
        {
            if (jpeg != null && jpeg.Length > 0) images.Add(new VmsImage { Key = key, Jpeg = jpeg });
        }

        static byte[] Read(string path)
        {
            try
            {
                return string.IsNullOrEmpty(path) || !File.Exists(path) ? null : File.ReadAllBytes(path);
            }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        // sự kiện ngã không lưu ảnh cắt riêng: cắt từ ảnh toàn cảnh
        static byte[] Crop(byte[] frame, Rectangle box)
        {
            if (frame == null || box.Width <= 0 || box.Height <= 0) return null;
            try
            {
                using (var ms = new MemoryStream(frame))
                using (var bmp = new Bitmap(ms))
                {
                    Rectangle r = Rectangle.Intersect(box, new Rectangle(Point.Empty, bmp.Size));
                    if (r.Width <= 0 || r.Height <= 0) return null;
                    using (Bitmap part = bmp.Clone(r, PixelFormat.Format24bppRgb))
                    using (var output = new MemoryStream())
                    {
                        part.Save(output, ImageFormat.Jpeg);
                        return output.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Api, "Chia sẻ VMS: không cắt được ảnh đối tượng", ex);
                return null;
            }
        }

        // khung [x1, y1, x2, y2] như SS-AITracking; không có khung thì null
        static JToken Box(Rectangle r)
        {
            return r.Width <= 0 || r.Height <= 0 ? JValue.CreateNull() : (JToken)new JArray(r.Left, r.Top, r.Right, r.Bottom);
        }

        // AI có thể trả thang 0-1 hoặc 0-100
        static int Percent(double value)
        {
            if (double.IsNaN(value) || value <= 0) return 0;
            return (int)Math.Round(Math.Min(100, value <= 1 ? value * 100 : value));
        }

        static string VehicleType(KetQuaObjectAI e)
        {
            if (!string.IsNullOrWhiteSpace(e.LoaiXeByAI)) return e.LoaiXeByAI.Trim();
            return e.LoaiXe == 2 ? "car" : "motor";   // -1 xe máy điện, 0 xe gắn máy, 1 mô tô, 2 ô tô
        }
    }
}
