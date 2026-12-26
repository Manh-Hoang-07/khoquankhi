using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Newtonsoft.Json;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core;

namespace STM_AnNinh.Integration.Api
{
    /// <summary>Một khuôn mặt cắt được từ ảnh, đủ dữ liệu để đăng ký.</summary>
    public sealed class ExtractedFace
    {
        /// <summary>Đường dẫn gốc; ảnh cắt khuôn mặt là File + "KM.jpg", đặc trưng là File + "DacDiemAI".</summary>
        public string File = "";
        public Rectangle FaceRect;
        public string CropFile { get { return File + "KM.jpg"; } }
        public string FeatureFile { get { return File + "DacDiemAI"; } }
    }

    /// <summary>
    /// Cắt khuôn mặt từ một ảnh bằng server AI khuôn mặt (POST /NhanDangKhuonMatAI0), không lưu sự kiện vào CSDL.
    /// Gọi trên luồng nền: hàm chờ server trả lời và tải các file kết quả về.
    /// </summary>
    public static class FaceExtractionClient
    {
        public static List<ExtractedFace> Extract(string imagePath, string filePrefix)
        {
            if (string.IsNullOrEmpty(AppState.configs.apiFaceIP))
                throw new UserMessageException(ReportText.T("Chưa cấu hình địa chỉ server nhận dạng khuôn mặt.", "The face recognition server is not configured."));

            string target = ImageService.CreateImageFolder_DKXeThang() + "\\" + filePrefix + DateTime.Now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
            string base64;
            using (var img = ReportImages.LoadPreferLocal(imagePath))
            {
                if (img == null) throw new UserMessageException(ReportText.T("Không đọc được ảnh.", "The image could not be read."));
                using (var bmp = new Bitmap(img))
                {
                    bmp.Save(target, ImageFormat.Jpeg);
                    base64 = Convert.ToBase64String(SilverSea.Untilities.ByteUntils.GetByteArray(bmp));
                }
            }

            var client = new RestSharp.RestClient("http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort);
            client.Timeout = 60000;
            var request = new RestSharp.RestRequest { Resource = "/NhanDangKhuonMatAI0", Method = RestSharp.Method.POST };
            request.AddJsonBody(new ObjectRequestAIFace
            {
                input_img_path = base64,
                output_img_path = target,
                faceAI_mode = 0,
                save_database = 0,
            });

            var response = client.Execute(request);
            if (response.ErrorException != null)
                throw new UserMessageException(ReportText.T("Không kết nối được máy chủ nhận dạng khuôn mặt. Vui lòng thử lại hoặc báo quản trị viên.", "Cannot reach the face recognition server. Please try again or contact the administrator."), response.ErrorException);
            if (response.StatusCode != HttpStatusCode.OK)
                throw new UserMessageException(ReportText.T("Máy chủ nhận dạng khuôn mặt báo lỗi. Vui lòng thử lại hoặc báo quản trị viên.", "The face recognition server returned an error. Please try again or contact the administrator."),
                    new Exception("HTTP " + (int)response.StatusCode + " " + response.StatusDescription));

            var result = new List<ExtractedFace>();
            var found = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);
            if (found == null) return result;

            foreach (ObjectResponseAIFace item in found)
            {
                var face = new ExtractedFace { File = item.face_img_path, FaceRect = new Rectangle(item.x, item.y, item.w, item.h) };
                if (string.IsNullOrEmpty(face.File)) continue;
                Task.WaitAll(
                    ImageService.DownloadFileAsync(face.File, Configuration.IPMayChu),
                    ImageService.DownloadFileAsync(face.CropFile, Configuration.IPMayChu),
                    ImageService.DownloadFileAsync(face.FeatureFile, Configuration.IPMayChu));
                // thiếu ảnh cắt hoặc đặc trưng thì không đăng ký được
                if (System.IO.File.Exists(face.CropFile) && System.IO.File.Exists(face.FeatureFile))
                    result.Add(face);
            }
            return result;
        }
    }
}
