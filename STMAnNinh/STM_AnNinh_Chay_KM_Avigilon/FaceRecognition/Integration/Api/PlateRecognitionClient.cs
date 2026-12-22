using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Integration.Api
{
    /// <summary>Một biển số nhận dạng được trong ảnh.</summary>
    public sealed class RecognizedPlate
    {
        public string Plate = "";
        /// <summary>0 trắng, 1 xanh, 2 đỏ, 3 vàng.</summary>
        public int PlateColor;
        /// <summary>Loại xe theo AI: motor / car / bus / truck (có thể rỗng).</summary>
        public string VehicleTypeByAi = "";
        public string VehicleColorByAi = "";
        public float Confidence;
        public Rectangle PlateRect;

        public string VehicleTypeName { get { return PlateCodes.VehicleTypeName(VehicleTypeByAi); } }
        public string VehicleColorName { get { return PlateCodes.VehicleColorName(VehicleColorByAi); } }
        public string PlateColorName { get { return PlateCodes.PlateColorName(PlateColor); } }
    }

    /// <summary>
    /// Thông số gửi server ANPR giống lúc camera tự nhận dạng (vùng, cỡ biển, cổng / luồng AI của camera đó).
    /// Ảnh không đến từ camera thì không truyền: nhận dạng trên cả ảnh.
    /// </summary>
    public sealed class PlateRequestOptions
    {
        public int PortOffset;
        public int ApiIndex;
        public Rectangle Region;
        public int MinPlateWidth, MaxPlateWidth, MinPlateHeight, MaxPlateHeight;
    }

    /// <summary>
    /// Nhận dạng biển số từ một file ảnh bất kỳ bằng server ANPR đang dùng cho camera (POST /NhanDangBienSoAI).
    /// Ảnh được chép (dạng JPEG) vào thư mục ảnh đăng ký rồi gửi đường dẫn; không ra biển thì gửi lại nội dung ảnh (server ở máy khác).
    /// </summary>
    public static class PlateRecognitionClient
    {
        public static List<RecognizedPlate> Recognize(string imagePath, PlateRequestOptions options = null)
        {
            if (string.IsNullOrEmpty(AppState.configs.apiBienSoIP))
                throw new UserMessageException(ReportText.T("Chưa cấu hình địa chỉ server nhận dạng biển số.", "The plate recognition server is not configured."));

            string sent = PrepareImage(imagePath);
            Size size;
            using (var img = ReportImages.LoadPreferLocal(sent))
            {
                if (img == null) throw new UserMessageException(ReportText.T("Không đọc được ảnh.", "The image could not be read."));
                size = img.Size;
            }

            var body = new ThongTinRequestBS
            {
                fileanh = sent,
                // không có thông số camera: cả ảnh là vùng nhận dạng, biển số từ rất nhỏ đến cỡ ảnh
                rec_gh_x = options == null ? 0 : options.Region.X,
                rec_gh_y = options == null ? 0 : options.Region.Y,
                rec_gh_w = options == null ? size.Width : options.Region.Width,
                rec_gh_h = options == null ? size.Height : options.Region.Height,
                plate_w_min = options == null ? 10 : options.MinPlateWidth,
                plate_w_max = options == null ? size.Width : options.MaxPlateWidth,
                plate_h_min = options == null ? 5 : options.MinPlateHeight,
                plate_h_max = options == null ? size.Height : options.MaxPlateHeight,
                modexuly = 0,
                key = AppState.configs.apiBienSoKey,
            };

            List<RecognizedPlate> found = Send(options, body, sent, size);
            if (found.Count > 0) return found;

            // server nhận dạng ở máy khác thì không đọc được đường dẫn: gửi lại bằng nội dung ảnh
            body.fileanh = Convert.ToBase64String(File.ReadAllBytes(sent));
            return Send(options, body, sent, size);
        }

        /// <summary>Một lượt gọi server; body.fileanh là đường dẫn ảnh hoặc nội dung ảnh (base64).</summary>
        static List<RecognizedPlate> Send(PlateRequestOptions options, ThongTinRequestBS body, string file, Size size)
        {
            string url = "http://" + AppState.configs.apiBienSoIP + ":" + (AppState.configs.apiBienSoPort + (options == null ? 0 : options.PortOffset));
            string resource = "/NhanDangBienSoAI" + (options == null ? 0 : options.ApiIndex);
            var client = new RestSharp.RestClient(url);
            client.Timeout = 60000;
            var request = new RestSharp.RestRequest { Resource = resource, Method = RestSharp.Method.POST };
            request.AddJsonBody(body);
            var response = client.Execute(request);
            string content = response.Content ?? "";
            AppLog.Add(LogType.Info, LogModule.AI, "Nhận dạng biển số từ ảnh: server trả lời", data: new
            {
                url = url + resource,
                file = file,
                sentAs = body.fileanh == file ? "path" : "content",
                imageSize = size.Width + "x" + size.Height,
                region = new[] { body.rec_gh_x, body.rec_gh_y, body.rec_gh_w, body.rec_gh_h },
                plateSize = new[] { body.plate_w_min, body.plate_w_max, body.plate_h_min, body.plate_h_max },
                status = (int)response.StatusCode,
                response = content.Length > 800 ? content.Substring(0, 800) : content,
            });
            if (response.ErrorException != null)
                throw new UserMessageException(ReportText.T("Không kết nối được máy chủ nhận dạng biển số. Vui lòng thử lại hoặc báo quản trị viên.", "Cannot reach the plate recognition server. Please try again or contact the administrator."), response.ErrorException);
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
                throw new UserMessageException(ReportText.T("Máy chủ nhận dạng biển số báo lỗi. Vui lòng thử lại hoặc báo quản trị viên.", "The plate recognition server returned an error. Please try again or contact the administrator."),
                    new Exception("HTTP " + (int)response.StatusCode + " " + response.StatusDescription));

            return Parse(response.Content);
        }

        /// <summary>Đọc kết quả JSON của server ANPR; biển số trong vùng trước, ngoài vùng sau, bỏ trùng.</summary>
        public static List<RecognizedPlate> Parse(string json)
        {
            var result = new List<RecognizedPlate>();
            if (string.IsNullOrWhiteSpace(json) || json.Length <= 3) return result;
            var full = JsonConvert.DeserializeObject<TraLoiFull_AI_BS>(json);
            if (full == null) return result;
            var vehicles = (full.listLoaiXes ?? new List<LoaiXeAI>()).Concat(full.listLoaiXeNgoaiVungs ?? new List<LoaiXeAI>()).ToList();
            foreach (var bs in (full.listBienSos ?? new List<BienSoAI>()).Concat(full.listBienSoNgoaiVungs ?? new List<BienSoAI>()))
            {
                if (bs == null || string.IsNullOrWhiteSpace(bs.bienso)) continue;
                string plate = bs.bienso.Trim().ToUpperInvariant();
                if (result.Any(r => r.Plate == plate)) continue;
                var rect = new Rectangle(bs.rec_x, bs.rec_y, bs.rec_w, bs.rec_h);
                LoaiXeAI vehicle = bs.vehicle_type != null && !string.IsNullOrEmpty(bs.vehicle_type.loaixe) ? bs.vehicle_type : VehicleOf(rect, vehicles);
                result.Add(new RecognizedPlate
                {
                    Plate = plate,
                    PlateColor = bs.maubien,
                    VehicleTypeByAi = vehicle == null ? "" : vehicle.loaixe ?? "",
                    VehicleColorByAi = vehicle == null ? "" : vehicle.mauxe ?? "",
                    Confidence = bs.confident,
                    PlateRect = rect,
                });
            }
            return result;
        }

        /// <summary>Xe chứa tâm biển số (xe nhỏ nhất nếu nhiều xe chồng nhau).</summary>
        static LoaiXeAI VehicleOf(Rectangle plate, List<LoaiXeAI> vehicles)
        {
            var c = new Point(plate.X + plate.Width / 2, plate.Y + plate.Height / 2);
            return vehicles.Where(v => v != null && new Rectangle(v.rec_x, v.rec_y, v.rec_w, v.rec_h).Contains(c))
                           .OrderBy(v => (long)v.rec_w * v.rec_h).FirstOrDefault();
        }

        /// <summary>Chép ảnh (đổi sang JPEG) vào thư mục ảnh đăng ký của hệ thống để server ANPR đọc được.</summary>
        static string PrepareImage(string imagePath)
        {
            string folder = ImageService.CreateImageFolder_DKXeThang();
            if (string.IsNullOrEmpty(folder)) folder = Path.Combine(Path.GetTempPath(), "CMS-AIS");
            Directory.CreateDirectory(folder);
            string target = Path.Combine(folder, DateTime.Now.ToString("HHmmss_fff") + "_DangKyBienSo.jpg");
            using (var img = ReportImages.LoadPreferLocal(imagePath))
            {
                if (img == null) throw new UserMessageException(ReportText.T("Không đọc được ảnh: ", "The image could not be read: ") + System.IO.Path.GetFileName(imagePath));
                using (var bmp = new Bitmap(img.Width, img.Height, PixelFormat.Format24bppRgb))
                {
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        g.DrawImage(img, 0, 0, img.Width, img.Height);
                    }
                    var codec = ImageCodecInfo.GetImageEncoders().First(e => e.FormatID == ImageFormat.Jpeg.Guid);
                    using (var p = new EncoderParameters(1))
                    {
                        p.Param[0] = new EncoderParameter(Encoder.Quality, 95L);
                        bmp.Save(target, codec, p);
                    }
                }
            }
            return target;
        }
    }
}
