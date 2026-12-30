using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Integration.Api
{
    /// <summary>Má»™t biá»ƒn sá»‘ nháº­n dáº¡ng Ä‘Æ°á»£c trong áº£nh.</summary>
    public sealed class RecognizedPlate
    {
        public string Plate = "";
        /// <summary>0 tráº¯ng, 1 xanh, 2 Ä‘á», 3 vÃ ng.</summary>
        public int PlateColor;
        /// <summary>Loáº¡i xe theo AI: motor / car / bus / truck (cÃ³ thá»ƒ rá»—ng).</summary>
        public string VehicleTypeByAi = "";
        public string VehicleColorByAi = "";
        public float Confidence;
        public Rectangle PlateRect;

        public string VehicleTypeName { get { return PlateCodes.VehicleTypeName(VehicleTypeByAi); } }
        public string VehicleColorName { get { return PlateCodes.VehicleColorName(VehicleColorByAi); } }
        public string PlateColorName { get { return PlateCodes.PlateColorName(PlateColor); } }
    }

    /// <summary>
    /// ThÃ´ng sá»‘ gá»­i server ANPR giá»‘ng lÃºc camera tá»± nháº­n dáº¡ng (vÃ¹ng, cá»¡ biá»ƒn, cá»•ng / luá»“ng AI cá»§a camera Ä‘Ã³).
    /// áº¢nh khÃ´ng Ä‘áº¿n tá»« camera thÃ¬ khÃ´ng truyá»n: nháº­n dáº¡ng trÃªn cáº£ áº£nh.
    /// </summary>
    public sealed class PlateRequestOptions
    {
        public int PortOffset;
        public int ApiIndex;
        public Rectangle Region;
        public int MinPlateWidth, MaxPlateWidth, MinPlateHeight, MaxPlateHeight;
    }

    /// <summary>
    /// Nháº­n dáº¡ng biá»ƒn sá»‘ tá»« má»™t file áº£nh báº¥t ká»³ báº±ng server ANPR Ä‘ang dÃ¹ng cho camera (POST /NhanDangBienSoAI).
    /// áº¢nh Ä‘Æ°á»£c chÃ©p (dáº¡ng JPEG) vÃ o thÆ° má»¥c áº£nh Ä‘Äƒng kÃ½ rá»“i gá»­i Ä‘Æ°á»ng dáº«n; khÃ´ng ra biá»ƒn thÃ¬ gá»­i láº¡i ná»™i dung áº£nh (server á»Ÿ mÃ¡y khÃ¡c).
    /// </summary>
    public static class PlateRecognitionClient
    {
        public static List<RecognizedPlate> Recognize(string imagePath, PlateRequestOptions options = null)
        {
            if (string.IsNullOrEmpty(AppState.configs.apiBienSoIP))
                throw new UserMessageException(ReportText.T("ChÆ°a cáº¥u hÃ¬nh Ä‘á»‹a chá»‰ server nháº­n dáº¡ng biá»ƒn sá»‘.", "The plate recognition server is not configured."));

            string sent = PrepareImage(imagePath);
            Size size;
            using (var img = ReportImages.LoadPreferLocal(sent))
            {
                if (img == null) throw new UserMessageException(ReportText.T("KhÃ´ng Ä‘á»c Ä‘Æ°á»£c áº£nh.", "The image could not be read."));
                size = img.Size;
            }

            var body = new ThongTinRequestBS
            {
                fileanh = sent,
                // khÃ´ng cÃ³ thÃ´ng sá»‘ camera: cáº£ áº£nh lÃ  vÃ¹ng nháº­n dáº¡ng, biá»ƒn sá»‘ tá»« ráº¥t nhá» Ä‘áº¿n cá»¡ áº£nh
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

            // server nháº­n dáº¡ng á»Ÿ mÃ¡y khÃ¡c thÃ¬ khÃ´ng Ä‘á»c Ä‘Æ°á»£c Ä‘Æ°á»ng dáº«n: gá»­i láº¡i báº±ng ná»™i dung áº£nh
            body.fileanh = Convert.ToBase64String(File.ReadAllBytes(sent));
            return Send(options, body, sent, size);
        }

        /// <summary>Má»™t lÆ°á»£t gá»i server; body.fileanh lÃ  Ä‘Æ°á»ng dáº«n áº£nh hoáº·c ná»™i dung áº£nh (base64).</summary>
        static List<RecognizedPlate> Send(PlateRequestOptions options, ThongTinRequestBS body, string file, Size size)
        {
            string url = "http://" + AppState.configs.apiBienSoIP + ":" + (AppState.configs.apiBienSoPort + (options == null ? 0 : options.PortOffset));
            string resource = "/NhanDangBienSoAI" + (options == null ? 0 : options.ApiIndex);
            var response = AiHttp.PostJson(url, resource, body, 60000);
            string content = response.Content ?? "";
            AppLog.Add(LogType.Info, LogModule.AI, "Nháº­n dáº¡ng biá»ƒn sá»‘ tá»« áº£nh: server tráº£ lá»i", data: new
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
                throw new UserMessageException(ReportText.T("KhÃ´ng káº¿t ná»‘i Ä‘Æ°á»£c mÃ¡y chá»§ nháº­n dáº¡ng biá»ƒn sá»‘. Vui lÃ²ng thá»­ láº¡i hoáº·c bÃ¡o quáº£n trá»‹ viÃªn.", "Cannot reach the plate recognition server. Please try again or contact the administrator."), response.ErrorException);
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
                throw new UserMessageException(ReportText.T("MÃ¡y chá»§ nháº­n dáº¡ng biá»ƒn sá»‘ bÃ¡o lá»—i. Vui lÃ²ng thá»­ láº¡i hoáº·c bÃ¡o quáº£n trá»‹ viÃªn.", "The plate recognition server returned an error. Please try again or contact the administrator."),
                    new Exception("HTTP " + (int)response.StatusCode + " " + response.StatusDescription));

            return Parse(response.Content);
        }

        /// <summary>Äá»c káº¿t quáº£ JSON cá»§a server ANPR; biá»ƒn sá»‘ trong vÃ¹ng trÆ°á»›c, ngoÃ i vÃ¹ng sau, bá» trÃ¹ng.</summary>
        public static List<RecognizedPlate> Parse(string json)
        {
            var result = new List<RecognizedPlate>();
            if (string.IsNullOrWhiteSpace(json) || json.Length <= 3) return result;
            var full = STM_AnNinh.Core.Common.Json.Deserialize<TraLoiFull_AI_BS>(json);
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

        /// <summary>Xe chá»©a tÃ¢m biá»ƒn sá»‘ (xe nhá» nháº¥t náº¿u nhiá»u xe chá»“ng nhau).</summary>
        static LoaiXeAI VehicleOf(Rectangle plate, List<LoaiXeAI> vehicles)
        {
            var c = new Point(plate.X + plate.Width / 2, plate.Y + plate.Height / 2);
            return vehicles.Where(v => v != null && new Rectangle(v.rec_x, v.rec_y, v.rec_w, v.rec_h).Contains(c))
                           .OrderBy(v => (long)v.rec_w * v.rec_h).FirstOrDefault();
        }

        /// <summary>ChÃ©p áº£nh (Ä‘á»•i sang JPEG) vÃ o thÆ° má»¥c áº£nh Ä‘Äƒng kÃ½ cá»§a há»‡ thá»‘ng Ä‘á»ƒ server ANPR Ä‘á»c Ä‘Æ°á»£c.</summary>
        static string PrepareImage(string imagePath)
        {
            string folder = ImageService.CreateImageFolder_DKXeThang();
            if (string.IsNullOrEmpty(folder)) folder = Path.Combine(Path.GetTempPath(), "CMS-AIS");
            Directory.CreateDirectory(folder);
            string target = Path.Combine(folder, DateTime.Now.ToString("HHmmss_fff") + "_DangKyBienSo.jpg");
            using (var img = ReportImages.LoadPreferLocal(imagePath))
            {
                if (img == null) throw new UserMessageException(ReportText.T("KhÃ´ng Ä‘á»c Ä‘Æ°á»£c áº£nh: ", "The image could not be read: ") + System.IO.Path.GetFileName(imagePath));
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
