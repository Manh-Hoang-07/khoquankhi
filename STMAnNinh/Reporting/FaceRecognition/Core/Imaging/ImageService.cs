
using Newtonsoft.Json;
using Pg;
using System.ServiceProcess;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SilverSea.AccessControl;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Mqtt;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Connection;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Core.Imaging
{
    /// <summary>Ảnh, video, thư mục lưu ảnh, ổ đĩa.</summary>
    public static class ImageService
    {
        #region create image folder & save image
        #region save image
        public static bool SaveImage(Bitmap bmp, string path)
        {
            try
            {
                if (bmp != null)
                {
                    // JPEG chất lượng cao nhất: ảnh này dùng để phóng to xem chi tiết, mức nén mặc định (75) làm ảnh bị vỡ khối khi zoom
                    var jpeg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                    using (var ep = new EncoderParameters(1))
                    {
                        ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 100L);
                        bmp.Save(path, jpeg, ep);
                    }

                    //// thay vì việc lưu ảnh trực tiếp và ổ đĩa mạng
                    //// thì lưu tạm vào ổ local sau đó copy vào ổ đĩa mạng


                    return true;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong SaveImage", ex);
            }
            return false;
        }
        #endregion

        #region tạo thư mục lưu trữ ảnh theo các làn
        public static string CreateImageFolder()
        {
            try
            {
                string imageFolder_save = Configuration.imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = DateTime.Now;
                    // create source directory
                    imageFolder_save += @"\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + @"\" + DateTime.Now.ToString("dd_MM_yyyy");

                    if (CreateDirectory(imageFolder_save))
                    {
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateImageFolder", ex);
            }

            return "";
        }
        public static string GetFolder(string tenFolder)
        {
            try
            {
                string imageFolder_save = Configuration.imageFolder + @"\" + tenFolder;

                return imageFolder_save;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong GetFolder", ex);
            }

            return "";
        }
        public static string CreateImageFolderC(string tenFolder)
        {
            try
            {
                string imageFolder_save = Configuration.imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = DateTime.Now;
                    // create source directory
                    imageFolder_save += @"\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + @"\" + DateTime.Now.ToString("dd_MM_yyyy");

                    if (CreateDirectory(imageFolder_save))
                    {
                        CreateDirectory(imageFolder_save + "\\" + tenFolder);
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateImageFolderC", ex);
            }

            return "";
        }

        public static string CreateImageFolder_DKXeThang()
        {
            try
            {
                string imageFolder_save = Configuration.imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = DateTime.Now;
                    // create source directory
                    imageFolder_save += @"\AnhDangKy\" + now.ToString("yyyy") + "_Thang_" + now.ToString("MM") + @"\" + now.ToString("dd_MM_yyyy");
                    if (CreateDirectory(imageFolder_save))
                    {
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateImageFolder_DKXeThang", ex);
            }

            return "";
        }
        public static string GetImageFolder_DKXeThang()
        {
            try
            {
                DateTime now = DateTime.Now;
                string imageFolder_save = Configuration.imageFolder + @"\AnhDangKy\" + now.ToString("yyyy") + "_Thang_" + now.ToString("MM") + @"\" + now.ToString("dd_MM_yyyy");

                return imageFolder_save;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong GetImageFolder_DKXeThang", ex);
            }

            return "";
        }
        #endregion

        #region create directory
        public static bool CreateDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                return true;
            }
            catch (Exception ex)
            {
                ErrorReporter.Report("Không tạo được thư mục dữ liệu. " + UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateDirectory", ex);
            }
            return false;
        }
        #endregion
        #endregion


        public static Bitmap CropImage(Bitmap img, Rectangle cropArea)
        {
            try
            {
                Bitmap bmpCrop = null;
                if (img != null && cropArea != Rectangle.Empty)
                {
                    using (Bitmap imgNew = new Bitmap(img))
                    {
                        if (cropArea.Width <= img.Width && cropArea.Height <= img.Height)
                        {
                            bmpCrop = new Bitmap(cropArea.Width, cropArea.Height);
                            using (Graphics gph = Graphics.FromImage(bmpCrop))
                            {
                                gph.DrawImage(imgNew, new Rectangle(0, 0, bmpCrop.Width, bmpCrop.Height), cropArea, GraphicsUnit.Pixel);
                                gph.Dispose();
                            }
                        }
                        imgNew.Dispose();
                    }
                }
                return bmpCrop;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CropImage", ex);
                return img;
            }
        }
        static readonly System.Text.RegularExpressions.Regex DatedPath = new System.Text.RegularExpressions.Regex(
            @"[\\/]((?:AnhDangKy[\\/])?\d{4}_Thang_\d{2}[\\/].+)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        /// <summary>
        /// Phần đường dẫn dùng để ghép link máy chủ ảnh. Thư mục lưu do người dùng chọn (D:\DuLieuAnh, E:\Data\Anh...)
        /// nên lấy từ thư mục tháng trở đi; đường dẫn không có thư mục tháng thì cắt như cũ (bỏ "D:\DuLieuAnh\").
        /// </summary>
        public static string RelativeImagePath(string path, int legacyPrefix = 13)
        {
            var m = DatedPath.Match(path);
            return m.Success ? m.Groups[1].Value : path.Substring(legacyPrefix);
        }

        public static string layLinkAnh(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "" && path.Length > 13)
                {
                    string path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path);


                    path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                    return path2;
                }
                else
                    return path;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong layLinkAnh", ex);
                return path;
            }

        }

        public static string ConvertPathImageToNetworkLink(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "" && path.Length > 15)
                {
                    string path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path);

                    path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                    return path2;
                }
                else
                    return path;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong ConvertPathImageToNetworkLink", ex);
                return path;
            }

        }
        public static void LoadAnhTuanTu(string imgURL, PictureBox pic)
        {
            try
            {

                bool useLoaddAsync = false;
                if (imgURL.Length > 10)
                {
                    if (AppState.configs.isMayNoiBoCATP && imgURL.Contains(ipMayThuDuc))
                    {
                        string path = @"D:\DuLieuAnh\" + imgURL.Substring(11 + ipMayThuDuc.Length);
                        string ipMayXuLy = ipMayThuDuc;
                        string path2 = path;
                        if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                        {
                            path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path);



                            path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                        }

                        string diaChi = "http://" + ipMayCATP + ":5500";


                        var client = new RestSharp.RestClient(diaChi);

                        client.Timeout = 6000;
                        var request = new RestSharp.RestRequest
                        {
                            Resource = "/api/taiAnhMayThuDuc",
                            Method = RestSharp.Method.POST
                        };


                        TaiAnhMayThuDucObject ttRequet = new TaiAnhMayThuDucObject();
                        ttRequet.fileAnhLocal = path;
                        ttRequet.tenThuMucAnh = System.IO.Path.GetDirectoryName(path);
                        ttRequet.linkAnhHttp = path2;

                        request.AddJsonBody(ttRequet);

                        var response = client.Execute(request);
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            if (response.Content == "ok")
                            {
                                pic.Load(path2.Replace(ipMayThuDuc, ipMayCATP));
                            }
                        }
                        else
                        {
                            pic.Image = null;
                        }
                    }
                    else
                    {
                        if (!useLoaddAsync)
                        {
                            pic.Load(imgURL);
                        }
                        else
                        {
                            pic.WaitOnLoad = false;
                            pic.ErrorImage = pic.InitialImage = null;
                            pic.LoadAsync(imgURL);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnhTuanTu", ex);
            }
        }

        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<PictureBox, object> picDaGanLog = new System.Runtime.CompilerServices.ConditionalWeakTable<PictureBox, object>();

        /// <summary>Tải ảnh nền (không chặn giao diện) và ghi log nếu tải lỗi.</summary>
        static void LoadAnhNen(PictureBox pic, string url)
        {
            object daGan;
            if (!picDaGanLog.TryGetValue(pic, out daGan))
            {
                picDaGanLog.Add(pic, new object());   // chỉ gắn handler một lần cho mỗi PictureBox
                pic.LoadCompleted += (s, e) =>
                {
                    if (e.Error != null)
                        AppLog.Add(LogType.Error, LogModule.Camera, "Tải ảnh lỗi", e.Error, new { url = (s as PictureBox)?.ImageLocation });
                };
            }
            pic.ErrorImage = pic.InitialImage = null;   // không có ảnh thì để trống, không hiện biểu tượng chữ X
            pic.WaitOnLoad = false;
            pic.LoadAsync(url);
        }

        public static void LoadAnh(string imgURL, PictureBox pic)
        {
            try
            {
                // tải nền, không chặn giao diện
                if (imgURL.Length > 10)
                {
                    pic.WaitOnLoad = false;
                    LoadAnhNen(pic, imgURL);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnh", ex);
            }
        }
        public static void LoadAnh(string imgURL, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (ipMayXuLy == Configuration.IPMayChu)
                {
                    string path = imgURL;
                    string path2 = path;
                    if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                    {
                        path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path);



                        path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                        pic.WaitOnLoad = false;
                        LoadAnhNen(pic, path2);
                    }
                    else
                    {
                        pic.WaitOnLoad = false;
                        LoadAnhNen(pic, path2);
                    }
                }
                else
                {
                    pic.WaitOnLoad = false;
                    LoadAnhNen(pic, imgURL);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnh", ex);
            }
        }
        public static async Task hienAnhMangLan(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {

                        string path1 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path);
                        string path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path, 15);

                        if (char.IsDigit(path1[0]) || path.Contains("BienSoVideo"))
                            path2 = path1;


                        path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;

                        AppLog.Add(LogType.Info, LogModule.Camera, "Lỗi trong hienAnhMangLan", data: new { path2 = path2 });
                        pic.Load(path2);                  
                    }
                    else
                        UiHelper.SetImagePictureBox(pic, null);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi hienAnh", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

        }

        public static void LoadAnhByWebClient(string imgURL, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                using (HttpClient http = new HttpClient())
                using (Stream stream = http.GetStreamAsync(imgURL).GetAwaiter().GetResult())
                using (Image img = Image.FromStream(stream))
                {
                    UiHelper.SetImagePictureBox(pic, img);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnhByWebClient", ex);
            }
        }

        public static Bitmap taiAnh(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                Bitmap bmp = null;
                if (path != "")
                {
                    bmp = ImageHelper.LoadNoLock(path);

                    ////path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                    ////path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";



                    ////string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                    ////pic.LoadAsync(path2);
                    ////MessageBox.Show(path2);
                    ////pic.Load(path2);
                    ////MessageBox.Show(path2);

                    ////UiHelper.SetImagePictureBox(pic, bmp);

                    bmp = DownloadImage(path, "", "");
                }
                return bmp;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong taiAnh", ex);
                return null;
            }
        }
        public static void DownloadVideo(string url, string path, string ipMayXuLy)
        {
            try
            {
                File.Copy(url, path);


                ////string path2 = path.Replace("\\DuLieuAnh\\", ":85/");


            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DownloadVideo", ex);
            }
        }
        public static async Task DownloadFileAsync(string path, string ipMayXuLy)
        {
            Action myaction = () => {
                try
                {
                    if (!File.Exists(path))
                    {
                        //D:\DuLieuAnh\2023_Thang_03\13_03_2023\Cam4\044053_000_Cam4_50_1BBAIBS1.jpg
                        string url = path;
                        string path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(url);


                        path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;

                        WebRequest req = WebRequest.Create(path2);
                        req.Credentials = new System.Net.NetworkCredential("", "");
                        WebResponse response = req.GetResponse();
                        Stream stream = response.GetResponseStream();

                        using (FileStream outputFileStream = new FileStream(path, FileMode.Create))
                        {
                            stream.CopyTo(outputFileStream);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DownloadFileAsync", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;
        }
        public static void layDacDiem(string path, ref byte[] dacDiemKM)
        {
            try
            {
                dacDiemKM = null;
                if (path != "" && File.Exists(path))
                {
                    dacDiemKM = File.ReadAllBytes(path);
                    ////MessageBox.Show(vehicleImagePath);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong layDacDiem", ex);
            }
        }

        public static Bitmap resizeImage(Bitmap img, int width, int height)
        {
            try
            {
                Bitmap b = new Bitmap(width, height);
                using (Graphics g = Graphics.FromImage(b))
                {
                    g.DrawImage(img, 0, 0, width, height);
                    g.Dispose();
                }
                return b;
            }
            catch
            {
                return null;
            }
        }

        public static void LayThongTinKhaiBao()
        {
            try
            {
                AppState.configs.LoadAppSettingFile();
                AppState.configs.LoadOptions();
                AccessManager.LoadUsers();
                EmployeeService.LoadNhanviens();
                AppState.configs.LoadCompanyInfo();
                DoorScheduleService.LoadLichMoCuas();
                MonitorPointService.LoadDiemGS();
                AppState.configs.LoadTuKyThuat();
                AppState.configs.LoadMayTinhGiamSat();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LayThongTinKhaiBao", ex);
            }
        }

        public static Bitmap DownloadImage(string url, string dangNhap, string matKhau)
        {
            try
            {
                WebRequest req = WebRequest.Create(url);
                req.Credentials = new System.Net.NetworkCredential(dangNhap, matKhau);
                WebResponse response = req.GetResponse();
                Stream stream = response.GetResponseStream();
                return new Bitmap(stream);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DownloadImage", ex);
            }
            return null;
        }


        // Ham goi HTTP Get len server
        public static string sendGet(string uri)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi sendGet", ex);
                return "";
            }
        }



        ////public string ipMayCATP = "192.168.0.19";
        public static string ipMayCATP = "127.0.0.1";
        public static string ipMayThuDuc = "127.0.0.1";
        public static async Task hienAnh(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {
                        if (AppState.configs.isMayNoiBoCATP && ipMayXuLy != ipMayThuDuc)
                        {
                            string path2 = path;
                            if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                            {
                                path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path);



                                path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                            }

                            string diaChi = "http://" + ipMayCATP + ":5500";
                            var client = new RestSharp.RestClient(diaChi);
                         
                            client.Timeout = 6000;
                            var request = new RestSharp.RestRequest
                            {
                                Resource = "/api/taiAnhMayThuDuc",
                                Method = RestSharp.Method.POST
                            };

                            TaiAnhMayThuDucObject ttRequet = new TaiAnhMayThuDucObject();
                            ttRequet.fileAnhLocal = path;
                            ttRequet.tenThuMucAnh = System.IO.Path.GetDirectoryName(path);
                            ttRequet.linkAnhHttp = path2;
                            request.AddJsonBody(ttRequet);

                            var response = client.Execute(request);
                            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                            {                           
                                if (response.Content == "ok")
                                {
                                    pic.Load(path2.Replace(ipMayThuDuc, ipMayCATP));
                                }
                            }
                            else
                            {                       
                                pic.Image = null;
                            }
                        }
                        else
                        {                
                            string path2 = path;
                            if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                            {
                                path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path);



                                path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                                AppLog.Add(LogType.Info, LogModule.Camera, "Lỗi trong hienAnh", data: new { path2 = path2 });
                                pic.Load(path2);
                            }
                            else
                                pic.Load(path2);


                        }
                    }
                    else
                        UiHelper.SetImagePictureBox(pic, null);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi hienAnh", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

        }
    }
}
