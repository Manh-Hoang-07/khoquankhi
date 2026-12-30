using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core;

namespace STM_AnNinh.Integration.Api
{
    /// <summary>Má»™t khuÃ´n máº·t cáº¯t Ä‘Æ°á»£c tá»« áº£nh, Ä‘á»§ dá»¯ liá»‡u Ä‘á»ƒ Ä‘Äƒng kÃ½.</summary>
    public sealed class ExtractedFace
    {
        /// <summary>ÄÆ°á»ng dáº«n gá»‘c; áº£nh cáº¯t khuÃ´n máº·t lÃ  File + "KM.jpg", Ä‘áº·c trÆ°ng lÃ  File + "DacDiemAI".</summary>
        public string File = "";
        public Rectangle FaceRect;
        public string CropFile { get { return File + "KM.jpg"; } }
        public string FeatureFile { get { return File + "DacDiemAI"; } }
    }

    /// <summary>
    /// Cáº¯t khuÃ´n máº·t tá»« má»™t áº£nh báº±ng server AI khuÃ´n máº·t (POST /NhanDangKhuonMatAI0), khÃ´ng lÆ°u sá»± kiá»‡n vÃ o CSDL.
    /// Gá»i trÃªn luá»“ng ná»n: hÃ m chá» server tráº£ lá»i vÃ  táº£i cÃ¡c file káº¿t quáº£ vá».
    /// </summary>
    public static class FaceExtractionClient
    {
        public static List<ExtractedFace> Extract(string imagePath, string filePrefix)
        {
            if (string.IsNullOrEmpty(AppState.configs.apiFaceIP))
                throw new UserMessageException(ReportText.T("ChÆ°a cáº¥u hÃ¬nh Ä‘á»‹a chá»‰ server nháº­n dáº¡ng khuÃ´n máº·t.", "The face recognition server is not configured."));

            string target = ImageService.CreateImageFolder_DKXeThang() + "\\" + filePrefix + DateTime.Now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
            string base64;
            using (var img = ReportImages.LoadPreferLocal(imagePath))
            {
                if (img == null) throw new UserMessageException(ReportText.T("KhÃ´ng Ä‘á»c Ä‘Æ°á»£c áº£nh.", "The image could not be read."));
                using (var bmp = new Bitmap(img))
                {
                    bmp.Save(target, ImageFormat.Jpeg);
                    base64 = Convert.ToBase64String(SilverSea.Untilities.ByteUntils.GetByteArray(bmp));
                }
            }

            var response = AiHttp.PostJson("http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort, "/NhanDangKhuonMatAI0", new ObjectRequestAIFace
            {
                input_img_path = base64,
                output_img_path = target,
                faceAI_mode = 0,
                save_database = 0,
            }, 60000);
            if (response.ErrorException != null)
                throw new UserMessageException(ReportText.T("KhÃ´ng káº¿t ná»‘i Ä‘Æ°á»£c mÃ¡y chá»§ nháº­n dáº¡ng khuÃ´n máº·t. Vui lÃ²ng thá»­ láº¡i hoáº·c bÃ¡o quáº£n trá»‹ viÃªn.", "Cannot reach the face recognition server. Please try again or contact the administrator."), response.ErrorException);
            if (response.StatusCode != HttpStatusCode.OK)
                throw new UserMessageException(ReportText.T("MÃ¡y chá»§ nháº­n dáº¡ng khuÃ´n máº·t bÃ¡o lá»—i. Vui lÃ²ng thá»­ láº¡i hoáº·c bÃ¡o quáº£n trá»‹ viÃªn.", "The face recognition server returned an error. Please try again or contact the administrator."),
                    new Exception("HTTP " + (int)response.StatusCode + " " + response.StatusDescription));

            var result = new List<ExtractedFace>();
            var found = STM_AnNinh.Core.Common.Json.Deserialize<List<ObjectResponseAIFace>>(response.Content);
            if (found == null) return result;

            foreach (ObjectResponseAIFace item in found)
            {
                var face = new ExtractedFace { File = item.face_img_path, FaceRect = new Rectangle(item.x, item.y, item.w, item.h) };
                if (string.IsNullOrEmpty(face.File)) continue;
                Task.WaitAll(
                    ImageService.DownloadFileAsync(face.File, Configuration.IPMayChu),
                    ImageService.DownloadFileAsync(face.CropFile, Configuration.IPMayChu),
                    ImageService.DownloadFileAsync(face.FeatureFile, Configuration.IPMayChu));
                // thiáº¿u áº£nh cáº¯t hoáº·c Ä‘áº·c trÆ°ng thÃ¬ khÃ´ng Ä‘Äƒng kÃ½ Ä‘Æ°á»£c
                if (System.IO.File.Exists(face.CropFile) && System.IO.File.Exists(face.FeatureFile))
                    result.Add(face);
            }
            return result;
        }
    }
}
