using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Pg;
using Serilog;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Data.Connection;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Models.Settings;

namespace STM_AnNinh.Core.Imaging
{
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
                    bmp.Save(path, ImageFormat.Jpeg);



                    return true;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong SaveImage", ex);
            }
            return false;
        }
        #endregion

        #region táº¡o thÆ° má»¥c lÆ°u trá»¯ áº£nh theo cÃ¡c lÃ n
        public static string CreateImageFolder(string tenCam, string storageFolder)
        {
            try
            {
                string imageFolder_save = STM_AnNinh.Core.Storage.StorageFolders.Resolve(storageFolder);

                // thÆ° má»¥c gá»‘c chÆ°a cÃ³ thÃ¬ tá»± táº¡o (CreateDirectory táº¡o cáº£ cÃ¡c cáº¥p cha); náº¿u khÃ´ng, hÃ m tráº£ "" vÃ 
                // tÃªn file áº£nh bá»‹ ghÃ©p thÃ nh "\xxx.jpg" tá»©c lÃ  ghi tháº³ng vÃ o gá»‘c á»• Ä‘Ä©a -> UnauthorizedAccessException
                if (!string.IsNullOrEmpty(imageFolder_save) && (Directory.Exists(imageFolder_save) || CreateDirectory(imageFolder_save)))
                {
                    DateTime now = DateTime.Now;
                    // create source directory
                    imageFolder_save += @"\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + @"\" + DateTime.Now.ToString("dd_MM_yyyy");
                    
                    if (tenCam != "")
                        imageFolder_save += @"\" + tenCam;

                    if (CreateDirectory(imageFolder_save))
                    {
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong CreateImageFolder", ex);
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
                    string imageFolder_save2 = Configuration.imageFolder + "\\AnhFaceSearch";

                    if (CreateDirectory(imageFolder_save))
                    {
                        CreateDirectory(imageFolder_save2);
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong CreateImageFolder_DKXeThang", ex);
            }

            return "";
        }

        public static string sendGet(string server_path)
        {
            try
            {
                return STM_AnNinh.Core.Common.HttpGet.Text(server_path, 3000);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i sendGet", ex);
                return "";
            }
        }

       
        #endregion

        #region create directory
        private static bool CreateDirectory(string path)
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
                ErrorReporter.Report("KhÃ´ng táº¡o Ä‘Æ°á»£c thÆ° má»¥c dá»¯ liá»‡u. " + UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong CreateDirectory", ex);
            }
            return false;
        }
        #endregion
        #endregion

        // new Bitmap(Image.FromFile(file)) Ä‘á»ƒ láº¡i áº£nh Ä‘á»c tá»« file chÆ°a giáº£i phÃ³ng (tá»‘n bá»™ nhá»›, giá»¯ khÃ³a file)
        public static Bitmap NapAnhBanSao(string file)
        {
            using (Bitmap anh = new Bitmap(file))
                return SaoChepVung(anh, new Rectangle(0, 0, anh.Width, anh.Height));
        }

        // Tráº£ vá» áº£nh 32bpp chá»©a vÃ¹ng cáº§n láº¥y, pháº§n náº±m ngoÃ i áº£nh gá»‘c Ä‘á»ƒ trong suá»‘t.
        // ChÃ©p tháº³ng bá»™ nhá»› thay vÃ¬ new Bitmap(anh)/DrawImage: GDI+ khÃ³a chung cáº£ tiáº¿n trÃ¬nh trong lÃºc váº½,
        // sao chÃ©p áº£nh 3K/4K kiá»ƒu Ä‘Ã³ á»Ÿ luá»“ng ná»n lÃ m luá»“ng giao diá»‡n Ä‘á»©ng theo khi váº½ video
        public static Bitmap SaoChepVung(Bitmap nguon, Rectangle vung)
        {
            Bitmap dich = new Bitmap(vung.Width, vung.Height, PixelFormat.Format32bppArgb);
            try
            {
                Rectangle trong = Rectangle.Intersect(vung, new Rectangle(0, 0, nguon.Width, nguon.Height));
                if (trong.Width <= 0 || trong.Height <= 0)
                    return dich;

                BitmapData duLieuNguon = nguon.LockBits(trong, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    BitmapData duLieuDich = dich.LockBits(new Rectangle(trong.X - vung.X, trong.Y - vung.Y, trong.Width, trong.Height),
                        ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                    try
                    {
                        UIntPtr soByte = (UIntPtr)(uint)(trong.Width * 4);
                        for (int y = 0; y < trong.Height; y++)
                            ChepBoNho(duLieuDich.Scan0 + y * duLieuDich.Stride, duLieuNguon.Scan0 + y * duLieuNguon.Stride, soByte);
                    }
                    finally
                    {
                        dich.UnlockBits(duLieuDich);
                    }
                }
                finally
                {
                    nguon.UnlockBits(duLieuNguon);
                }
                return dich;
            }
            catch
            {
                dich.Dispose();
                throw;
            }
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
        private static extern void ChepBoNho(IntPtr dich, IntPtr nguon, UIntPtr soByte);

        public static Bitmap CropImage(Bitmap img, Rectangle cropArea)
        {
            try
            {
                Bitmap bmpCrop = null;
                if (img != null && cropArea != Rectangle.Empty)
                {
                    // AI tráº£ tá»a Ä‘á»™ cÃ³ thá»ƒ Ã¢m hoáº·c vÆ°á»£t quÃ¡ biÃªn áº£nh gá»‘c: SaoChepVung Ä‘Ã£ giao vÃ¹ng vá»›i
                    // hÃ¬nh chá»¯ nháº­t áº£nh (pháº§n ngoÃ i Ä‘á»ƒ trong suá»‘t), nÃªn khÃ´ng cháº·n khi X/Y vÆ°á»£t biÃªn.
                    // Chá»‰ cáº§n chiá»u rá»™ng/cao dÆ°Æ¡ng; náº¿u khÃ´ng thÃ¬ khÃ´ng cÃ³ file áº£nh cáº¯t -> tháº» hiá»‡n chá»¯ X.
                    if (cropArea.Width > 0 && cropArea.Height > 0)
                        bmpCrop = SaoChepVung(img, cropArea);
                }

                return bmpCrop;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong CropImage", ex);
                return img;
            }
        }


        /// <summary>
        /// Äá»c áº£nh vÃ  thu nhá» vá» cá»¡ tháº» hiá»ƒn thá»‹ (giá»¯ tá»· lá»‡, 32bppPArgb váº½ nhanh). Gá»i trÃªn luá»“ng Ná»€N trÆ°á»›c khi Ä‘Æ°a lÃªn giao diá»‡n,
        /// Ä‘á»ƒ luá»“ng giao diá»‡n khÃ´ng pháº£i Ä‘á»c file / giáº£i mÃ£ / co giÃ£n áº£nh lá»›n. null náº¿u khÃ´ng cÃ³ file hoáº·c lá»—i.
        /// </summary>
        public static Bitmap DocAnhThuNho(string path, int maxW = 320, int maxH = 240)
        {
            return STM_AnNinh.Core.Reports.ReportImages.LoadThumbnail(path, maxW, maxH);
        }

        public static void ThayAnh(PictureBox pic, Image anh)
        {
            if (pic == null || anh == null || IsDisposed(anh))
                return;
            // PictureBox nÃ©m ArgumentException á»Ÿ InstallNewImage / OnPaint -> ImageAnimator.CanAnimate ->
            // Image.get_FrameDimensionsList khi áº£nh Ä‘Ã£ bá»‹ dispose hoáº·c khÃ´ng Ä‘á»c Ä‘Æ°á»£c frame dimensions,
            // dÃ¹ Graphics.FromImage váº«n thÃ nh cÃ´ng. Kiá»ƒm tra Ä‘Ãºng chá»— PictureBox sáº½ Ä‘á»¥ng tá»›i.
            if (!CoTheHien(anh))
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "Bo qua anh khong hien duoc vao PictureBox");
                return;
            }
            // Chá»‰ dispose áº£nh cÅ© sau khi gÃ¡n má»›i thÃ nh cÃ´ng (xem dÆ°á»›i): dispose trÆ°á»›c khi gÃ¡n khiáº¿n
            // pic.Image trá» tá»›i áº£nh Ä‘Ã£ há»§y -> FrameDimensionsList nÃ©m ArgumentException á»Ÿ OnPaint.
            Image cu = pic.Image;
            try
            {
                pic.Image = anh;
                // Buoc OnPaint ngay: neu anh loi, loi phat ra tai day thay vi o lan ve sau (WinForms
                // khong bat duoc loi OnPaint -> "Loi khong duoc bat tren luong giao dien", dung UI).
                if (!pic.IsHandleCreated) pic.CreateControl();
                pic.Invalidate();
                pic.Update();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "KhÃ´ng gÃ¡n Ä‘Æ°á»£c áº£nh vÃ o PictureBox", ex);
                try { pic.Image = null; } catch { }
                return;
            }
            // Chá»‰ dispose áº£nh cÅ© sau khi gÃ¡n má»›i thÃ nh cÃ´ng, vÃ  khÃ´ng dispose áº£nh Ä‘ang Ä‘Æ°á»£c dÃ¹ng.
            if (cu != null && !ReferenceEquals(cu, anh) && !ReferenceEquals(pic.Image, cu))
                cu.Dispose();
        }

        static bool CoTheHien(Image anh)
        {
            try
            {
                // ÄÃ¢y lÃ  gá»i giá»‘ng ImageAnimator.CanAnimate: áº£nh Ä‘Ã£ Dispose hoáº·c frame dimensions
                // khÃ´ng Ä‘á»c Ä‘Æ°á»£c thÃ¬ nÃ©m ArgumentException thay vÃ¬ tráº£ vá» giÃ¡ trá»‹.
                Guid[] dims = anh.FrameDimensionsList;
                if (dims == null || dims.Length == 0) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsDisposed(Image img)
        {
            if (img == null) return true;
            try
            {
                using (var g = Graphics.FromImage(img)) { }
                return false;
            }
            catch (ObjectDisposedException) { return true; }
            catch { return false; }
        }

        /// <summary>Hiá»‡n áº£nh láº¥y tá»« "IP mÃ¡y chá»§ áº£nh" (xem ReportImages.Locate).</summary>
        public static void LoadAnh(string imgURL, PictureBox pic)
        {
            try
            {
                ThayAnh(pic, STM_AnNinh.Core.Reports.ReportImages.Load(imgURL));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong LoadAnh", ex);
            }
        }

        public static async Task DownloadFileAsync(string path, string ipMayXuLy)
        {
            Action myaction = () => {
                try
                {
                    if (!File.Exists(path))
                    {
                        string url = path;
                        string path2 = STM_AnNinh.Core.Reports.ReportImages.RelativeToImageRoot(url) ?? url.Substring(13);


                        path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;

                        byte[] data = STM_AnNinh.Core.Common.HttpGet.Bytes(path2, new NetworkCredential("", ""));
                        File.WriteAllBytes(path, data);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong DownloadFileAsync", ex);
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
                if (path != "" && System.IO.File.Exists(path))
                {
                    dacDiemKM = File.ReadAllBytes(path);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong layDacDiem", ex);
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

        public static Bitmap DownloadImage(string url, string dangNhap, string matKhau)
        {
            try
            {
                byte[] data = STM_AnNinh.Core.Common.HttpGet.Bytes(url, new NetworkCredential(dangNhap, matKhau));
                using var stream = new MemoryStream(data);
                using var image = new Bitmap(stream);
                return new Bitmap(image);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong DownloadImage", ex);
            }
            return null;
        }
        public static Bitmap DownloadImageRotate(string url, string dangNhap, string matKhau)
        {
            try
            {
                byte[] data = STM_AnNinh.Core.Common.HttpGet.Bytes(url, new NetworkCredential(dangNhap, matKhau));
                using var stream = new MemoryStream(data);
                using var bmp = new Bitmap(stream);
                bmp.RotateFlip(RotateFlipType.Rotate90FlipXY);
                return new Bitmap(bmp);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong DownloadImageRotate", ex);
            }
            return null;
        }

        #region delete snapshot file
        public static void DeleteSnapshotTempFiles()
        {
            try
            {
                foreach (string s in Directory.GetFiles(Application.StartupPath))
                {
                    FileInfo fi = new FileInfo(s);
                    if (fi.Name.StartsWith("tmp_") && (fi.Extension.ToLower() == ".bmp" || fi.Extension.ToLower() == ".jpg"))
                    {
                        File.Delete(s);
                    }
                }
            }
            catch { }
        }
        #endregion

        public static string GetSyncID()
        {
            string syncID = System.Guid.NewGuid().ToString();
            if (string.IsNullOrEmpty(syncID))
                syncID = DateTime.Now.Ticks.ToString();

            return syncID;
        }

        /// <summary>
        /// Ghi má»™t Ä‘oáº¡n video tá»« luá»“ng camera (link ghi hÃ¬nh, thÆ°á»ng rtsp://...) ra file mp4, dÃ i <paramref name="seconds"/> giÃ¢y (5..120, máº·c Ä‘á»‹nh 25).
        /// Cháº¡y ffmpeg.exe cáº¡nh pháº§n má»m; khÃ´ng ghi Ä‘Æ°á»£c (chÆ°a cÃ³ link, thiáº¿u ffmpeg, ffmpeg lá»—i) thÃ¬ ghi log Ä‘á»ƒ biáº¿t lÃ½ do.
        /// </summary>
        /// <param name="fileOffsetSeconds">
        /// Chá»‰ dÃ¹ng khi <paramref name="input"/> lÃ  file video (camera nguá»“n lÃ  file): sá»‘ giÃ¢y Ä‘Ã£ phÃ¡t tÃ­nh tá»« lÃºc camera báº¯t Ä‘áº§u phÃ¡t
        /// tá»›i thá»i Ä‘iá»ƒm phÃ¡t hiá»‡n. Quay vÃ²ng theo Ä‘á»™ dÃ i file (file phÃ¡t láº·p) rá»“i cáº¯t tá»« vá»‹ trÃ­ Ä‘Ã³; luá»“ng rtsp/http thÃ¬ bá» qua.
        /// </param>
        /// <returns>null náº¿u ghi xong (hoáº·c file Ä‘Ã£ cÃ³); ngÆ°á»£c láº¡i lÃ  lÃ½ do lá»—i Ä‘á»ƒ bÃ¡o cho ngÆ°á»i xem.</returns>
        public static string ghiHinhFileMp4(string input, string output, int seconds = 25, double? fileOffsetSeconds = null)
        {
            string tmp = output + ".part.mp4";
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                    return "Camera chÆ°a nháº­p \"Link ghi hÃ¬nh\".";
                if (File.Exists(output)) return null;
                string ffmpeg = Path.Combine(Application.StartupPath, "ffmpeg.exe");
                if (!File.Exists(ffmpeg))
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "KhÃ´ng ghi video: thiáº¿u ffmpeg", data: new { path = ffmpeg });
                    return "Thiáº¿u ffmpeg.exe trong thÆ° má»¥c pháº§n má»m.";
                }
                if (seconds <= 0) seconds = 25;
                seconds = Math.Max(5, Math.Min(120, seconds));
                input = input.Trim().Trim('"');
                string dir = Path.GetDirectoryName(output);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                // Ghi vÃ o file táº¡m rá»“i má»›i Ä‘á»•i tÃªn: +faststart chá»‰ ghi pháº§n Ä‘áº§u mp4 khi xong, file Ä‘ang ghi dá»Ÿ khÃ´ng phÃ¡t Ä‘Æ°á»£c.
                string tail = " -t " + seconds + " -c copy -movflags +faststart \"" + tmp + "\"";
                string loi;
                bool ok;
                if (File.Exists(input))
                {
                    // nguá»“n lÃ  file (camera giáº£ láº­p): cáº¯t Ä‘oáº¡n Ä‘ang phÃ¡t lÃºc phÃ¡t hiá»‡n. -ss Ä‘áº·t SAU -i: file .h264/.h265 thÃ´
                    // khÃ´ng cÃ³ má»‘c thá»i gian, -ss trÆ°á»›c -i cho ra video rá»—ng. File thÃ´ khÃ´ng Ä‘á»c Ä‘Æ°á»£c Ä‘á»™ dÃ i nÃªn vá»‹ trÃ­ cÃ³ thá»ƒ
                    // vÆ°á»£t cuá»‘i file (file phÃ¡t láº·p) -> video rá»—ng -> cáº¯t láº¡i tá»« Ä‘áº§u file.
                    string seek = "";
                    if (fileOffsetSeconds.HasValue && fileOffsetSeconds.Value > 0)
                    {
                        double start = fileOffsetSeconds.Value, duration = DoDoDaiVideo(ffmpeg, input);
                        if (duration > 0) start %= duration;
                        seek = " -ss " + start.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
                    }
                    string vao = "-y -i \"" + input + "\"";
                    ok = ChayFfmpeg(ffmpeg, vao + seek + tail, tmp, seconds, out loi);
                    if (!ok && seek != "")
                        ok = ChayFfmpeg(ffmpeg, vao + tail, tmp, seconds, out loi);
                }
                else
                {
                    // rtsp: TCP cho Ä‘á»¡ máº¥t gÃ³i; -stimeout (micro giÃ¢y, báº£n ffmpeg 2018) Ä‘á»ƒ camera máº¥t káº¿t ná»‘i thÃ¬ thoÃ¡t sau 10 giÃ¢y
                    // thay vÃ¬ treo (KHÃ”NG dÃ¹ng -timeout: á»Ÿ báº£n nÃ y lÃ  cháº¿ Ä‘á»™ chá» káº¿t ná»‘i Ä‘áº¿n).
                    bool rtsp = input.StartsWith("rtsp", StringComparison.OrdinalIgnoreCase);
                    ok = ChayFfmpeg(ffmpeg, (rtsp ? "-rtsp_transport tcp -stimeout 10000000 " : "") + "-y -i \"" + input + "\"" + tail,
                                    tmp, seconds, out loi);
                }

                if (ok)
                {
                    if (File.Exists(output)) File.Delete(tmp);
                    else File.Move(tmp, output);
                    return null;
                }
                AppLog.Add(LogType.Error, LogModule.Camera, "KhÃ´ng ghi Ä‘Æ°á»£c video cáº£nh bÃ¡o", data: new { output = output, error = loi });
                return "KhÃ´ng ghi Ä‘Æ°á»£c video tá»« camera. Kiá»ƒm tra camera cÃ²n hoáº¡t Ä‘á»™ng khÃ´ng.";
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i trong ghiHinhFileMp4", ex);
                return "Lá»—i ghi video: " + AnTaiKhoan(UserError.Text(ex));
            }
            finally
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
            }
        }

        // file mp4 chá»‰ cÃ³ pháº§n Ä‘áº§u, khÃ´ng cÃ³ hÃ¬nh, nhá» hÆ¡n má»©c nÃ y (Ä‘o Ä‘Æ°á»£c: 258 byte)
        private const long VideoRongToiDa = 4096;

        /// <summary>Cháº¡y ffmpeg ghi ra <paramref name="tmp"/>; true náº¿u thoÃ¡t bÃ¬nh thÆ°á»ng vÃ  file cÃ³ hÃ¬nh. Lá»—i tráº£ vá» Ä‘Ã£ che máº­t kháº©u.</summary>
        private static bool ChayFfmpeg(string ffmpeg, string args, string tmp, int seconds, out string loi)
        {
            loi = null;
            var psi = new ProcessStartInfo(ffmpeg, "-hide_banner -nostdin -loglevel error " + args)
            {
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                WorkingDirectory = Application.StartupPath
            };
            using (var p = Process.Start(psi))
            {
                // Ä‘á»c stderr song song (khÃ´ng Ä‘á»c thÃ¬ ffmpeg treo khi Ä‘áº§y bá»™ Ä‘á»‡m; Ä‘á»c cháº·n thÃ¬ khÃ´ng tá»›i Ä‘Æ°á»£c lá»‡nh Kill)
                var err = new StringBuilder();
                p.ErrorDataReceived += (s, a) =>
                {
                    if (a.Data == null) return;
                    lock (err) { err.AppendLine(a.Data); if (err.Length > 4000) err.Remove(0, err.Length - 2000); }
                };
                p.BeginErrorReadLine();
                bool xong = p.WaitForExit((seconds + 40) * 1000);
                if (!xong) { try { p.Kill(); p.WaitForExit(5000); } catch { } }
                else p.WaitForExit();   // chá» Ä‘á»c háº¿t stderr

                string stderr;
                lock (err) stderr = AnTaiKhoan(err.ToString().Trim());
                if (xong && p.ExitCode == 0 && File.Exists(tmp) && new FileInfo(tmp).Length > VideoRongToiDa)
                    return true;

                if (!xong)
                    loi = "QuÃ¡ thá»i gian ghi, luá»“ng camera khÃ´ng tráº£ hÃ¬nh.";
                else if (p.ExitCode == 0)
                    loi = "Äoáº¡n video ghi Ä‘Æ°á»£c khÃ´ng cÃ³ hÃ¬nh.";
                else
                {
                    string dong = stderr.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
                    loi = "KhÃ´ng Ä‘á»c Ä‘Æ°á»£c luá»“ng camera" + (string.IsNullOrEmpty(dong) ? "." : ": " + dong);
                }
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                return false;
            }
        }

        /// <summary>Che tÃ i khoáº£n/máº­t kháº©u trong link (rtsp://user:pass@ip -> rtsp://***@ip) trÆ°á»›c khi hiá»‡n hay ghi log.</summary>
        public static string AnTaiKhoan(string s)
        {
            return string.IsNullOrEmpty(s) ? s : Regex.Replace(s, @"(\w+://)[^/@\s""]+@", "$1***@");
        }

        /// <summary>Äá»™ dÃ i file video (giÃ¢y) Ä‘á»c tá»« dÃ²ng "Duration:" ffmpeg in ra; 0 náº¿u khÃ´ng Ä‘á»c Ä‘Æ°á»£c.</summary>
        private static double DoDoDaiVideo(string ffmpeg, string file)
        {
            try
            {
                var psi = new ProcessStartInfo(ffmpeg, "-hide_banner -i \"" + file + "\"")
                {
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardError = true,
                    WorkingDirectory = Application.StartupPath
                };
                using (var p = Process.Start(psi))
                {
                    string err = p.StandardError.ReadToEnd();
                    p.WaitForExit(10000);
                    var m = Regex.Match(err, @"Duration:\s*(\d+):(\d+):(\d+(?:\.\d+)?)");
                    if (!m.Success) return 0;
                    var inv = System.Globalization.CultureInfo.InvariantCulture;
                    return int.Parse(m.Groups[1].Value) * 3600 + int.Parse(m.Groups[2].Value) * 60 + double.Parse(m.Groups[3].Value, inv);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "KhÃ´ng Ä‘á»c Ä‘Æ°á»£c Ä‘á»™ dÃ i video nguá»“n", ex);
                return 0;
            }
        }

        public static async Task hienAnh(string path, PictureBox pic)
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {
                        // áº£nh khÃ´ng cÃ³ á»Ÿ mÃ¡y nÃ y: láº¥y qua web cá»§a mÃ¡y chá»§ áº£nh (cá»•ng 85) nhÆ° pháº§n má»m Khai ThÃ¡c
                        string path2 = STM_AnNinh.Core.Reports.ReportImages.ToLocalFile(path);
                        if (path2 == "") path2 = path;

                        pic.Load(path2);



                    }
                    else
                        UiHelper.SetImagePictureBox(pic, null);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lá»—i hienAnh", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

        }
    }
}
