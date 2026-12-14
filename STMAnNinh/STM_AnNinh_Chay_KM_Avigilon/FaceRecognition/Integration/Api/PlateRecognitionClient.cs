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
    /// Nhận dạng biển số từ một file ảnh bất kỳ bằng server ANPR đang dùng cho camera (POST /NhanDangBienSoAI).
    /// Server đọc ảnh theo đường dẫn, nên ảnh được chép (dạng JPEG) vào thư mục ảnh đăng ký của hệ thống trước khi gửi.
    /// </summary>
    public static class PlateRecognitionClient
    {
        public static List<RecognizedPlate> Recognize(string imagePath)
        {
            if (string.IsNullOrEmpty(AppState.configs.apiBienSoIP))
                throw new InvalidOperationException(ReportText.T("Chưa cấu hình địa chỉ server nhận dạng biển số.", "The plate recognition server is not configured."));

            string sent = PrepareImage(imagePath);
            Size size;
            using (var img = ReportImages.LoadPreferLocal(sent))
            {
                if (img == null) throw new InvalidOperationException(ReportText.T("Không đọc được ảnh.", "The image could not be read."));
                size = img.Size;
            }

            var client = new RestSharp.RestClient("http://" + AppState.configs.apiBienSoIP + ":" + AppState.configs.apiBienSoPort);
            client.Timeout = 60000;
            var request = new RestSharp.RestRequest { Resource = "/NhanDangBienSoAI0", Method = RestSharp.Method.POST };
            var body = new ThongTinRequestBS
            {
                fileanh = sent,
                // cả ảnh là vùng nhận dạng; biển số từ rất nhỏ đến cỡ ảnh
                rec_gh_x = 0,
                rec_gh_y = 0,
                rec_gh_w = size.Width,
                rec_gh_h = size.Height,
                plate_w_min = 10,
                plate_w_max = size.Width,
                plate_h_min = 5,
                plate_h_max = size.Height,
                modexuly = 0,
                key = AppState.configs.apiBienSoKey,
            };
            request.AddJsonBody(body);
            var response = client.Execute(request);
            if (response.ErrorException != null)
                throw new InvalidOperationException(ReportText.T("Không kết nối được server nhận dạng biển số: ", "Could not reach the plate recognition server: ") + response.ErrorException.Message, response.ErrorException);
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
                throw new InvalidOperationException(ReportText.T("Server nhận dạng biển số trả lỗi: ", "The plate recognition server returned: ") + (int)response.StatusCode + " " + response.StatusDescription);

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
                if (img == null) throw new InvalidOperationException(ReportText.T("Không đọc được ảnh: ", "The image could not be read: ") + imagePath);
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
