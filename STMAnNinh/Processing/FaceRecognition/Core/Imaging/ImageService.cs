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
using Newtonsoft.Json;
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong SaveImage", ex);
            }
            return false;
        }
        #endregion

        #region tạo thư mục lưu trữ ảnh theo các làn
        public static string CreateImageFolder(string tenCam, string storageFolder)
        {
            try
            {
                string imageFolder_save = STM_AnNinh.Core.Storage.StorageFolders.Resolve(storageFolder);

                // thư mục gốc chưa có thì tự tạo (CreateDirectory tạo cả các cấp cha); nếu không, hàm trả "" và
                // tên file ảnh bị ghép thành "\xxx.jpg" tức là ghi thẳng vào gốc ổ đĩa -> UnauthorizedAccessException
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateImageFolder", ex);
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateImageFolder_DKXeThang", ex);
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi sendGet", ex);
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
                ErrorReporter.Report("Không tạo được thư mục dữ liệu. " + UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateDirectory", ex);
            }
            return false;
        }
        #endregion
        #endregion

        // new Bitmap(Image.FromFile(file)) để lại ảnh đọc từ file chưa giải phóng (tốn bộ nhớ, giữ khóa file)
        public static Bitmap NapAnhBanSao(string file)
        {
            using (Bitmap anh = new Bitmap(file))
                return SaoChepVung(anh, new Rectangle(0, 0, anh.Width, anh.Height));
        }

        // Trả về ảnh 32bpp chứa vùng cần lấy, phần nằm ngoài ảnh gốc để trong suốt.
        // Chép thẳng bộ nhớ thay vì new Bitmap(anh)/DrawImage: GDI+ khóa chung cả tiến trình trong lúc vẽ,
        // sao chép ảnh 3K/4K kiểu đó ở luồng nền làm luồng giao diện đứng theo khi vẽ video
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
                    // AI trả tọa độ có thể âm hoặc vượt quá biên ảnh gốc: SaoChepVung đã giao vùng với
                    // hình chữ nhật ảnh (phần ngoài để trong suốt), nên không chặn khi X/Y vượt biên.
                    // Chỉ cần chiều rộng/cao dương; nếu không thì không có file ảnh cắt -> thẻ hiện chữ X.
                    if (cropArea.Width > 0 && cropArea.Height > 0)
                        bmpCrop = SaoChepVung(img, cropArea);
                }

                return bmpCrop;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CropImage", ex);
                return img;
            }
        }


        /// <summary>
        /// Đọc ảnh và thu nhỏ về cỡ thẻ hiển thị (giữ tỷ lệ, 32bppPArgb vẽ nhanh). Gọi trên luồng NỀN trước khi đưa lên giao diện,
        /// để luồng giao diện không phải đọc file / giải mã / co giãn ảnh lớn. null nếu không có file hoặc lỗi.
        /// </summary>
        public static Bitmap DocAnhThuNho(string path, int maxW = 320, int maxH = 240)
        {
            return STM_AnNinh.Core.Reports.ReportImages.LoadThumbnail(path, maxW, maxH);
        }

        public static void ThayAnh(PictureBox pic, Image anh)
        {
            if (pic == null || anh == null || IsDisposed(anh))
                return;
            // PictureBox ném ArgumentException ở InstallNewImage / OnPaint -> ImageAnimator.CanAnimate ->
            // Image.get_FrameDimensionsList khi ảnh đã bị dispose hoặc không đọc được frame dimensions,
            // dù Graphics.FromImage vẫn thành công. Kiểm tra đúng chỗ PictureBox sẽ đụng tới.
            if (!CoTheHien(anh))
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "Bo qua anh khong hien duoc vao PictureBox");
                return;
            }
            // Chỉ dispose ảnh cũ sau khi gán mới thành công (xem dưới): dispose trước khi gán khiến
            // pic.Image trỏ tới ảnh đã hủy -> FrameDimensionsList ném ArgumentException ở OnPaint.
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
                AppLog.Add(LogType.Warning, LogModule.Camera, "Không gán được ảnh vào PictureBox", ex);
                try { pic.Image = null; } catch { }
                return;
            }
            // Chỉ dispose ảnh cũ sau khi gán mới thành công, và không dispose ảnh đang được dùng.
            if (cu != null && !ReferenceEquals(cu, anh) && !ReferenceEquals(pic.Image, cu))
                cu.Dispose();
        }

        static bool CoTheHien(Image anh)
        {
            try
            {
                // Đây là gọi giống ImageAnimator.CanAnimate: ảnh đã Dispose hoặc frame dimensions
                // không đọc được thì ném ArgumentException thay vì trả về giá trị.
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

        /// <summary>Hiện ảnh lấy từ "IP máy chủ ảnh" (xem ReportImages.Locate).</summary>
        public static void LoadAnh(string imgURL, PictureBox pic)
        {
            try
            {
                ThayAnh(pic, STM_AnNinh.Core.Reports.ReportImages.Load(imgURL));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnh", ex);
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
                if (path != "" && System.IO.File.Exists(path))
                {
                    dacDiemKM = File.ReadAllBytes(path);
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DownloadImage", ex);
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DownloadImageRotate", ex);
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
        /// Ghi một đoạn video từ luồng camera (link ghi hình, thường rtsp://...) ra file mp4, dài <paramref name="seconds"/> giây (5..120, mặc định 25).
        /// Chạy ffmpeg.exe cạnh phần mềm; không ghi được (chưa có link, thiếu ffmpeg, ffmpeg lỗi) thì ghi log để biết lý do.
        /// </summary>
        /// <param name="fileOffsetSeconds">
        /// Chỉ dùng khi <paramref name="input"/> là file video (camera nguồn là file): số giây đã phát tính từ lúc camera bắt đầu phát
        /// tới thời điểm phát hiện. Quay vòng theo độ dài file (file phát lặp) rồi cắt từ vị trí đó; luồng rtsp/http thì bỏ qua.
        /// </param>
        /// <returns>null nếu ghi xong (hoặc file đã có); ngược lại là lý do lỗi để báo cho người xem.</returns>
        public static string ghiHinhFileMp4(string input, string output, int seconds = 25, double? fileOffsetSeconds = null)
        {
            string tmp = output + ".part.mp4";
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                    return "Camera chưa nhập \"Link ghi hình\".";
                if (File.Exists(output)) return null;
                string ffmpeg = Path.Combine(Application.StartupPath, "ffmpeg.exe");
                if (!File.Exists(ffmpeg))
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Không ghi video: thiếu ffmpeg", data: new { path = ffmpeg });
                    return "Thiếu ffmpeg.exe trong thư mục phần mềm.";
                }
                if (seconds <= 0) seconds = 25;
                seconds = Math.Max(5, Math.Min(120, seconds));
                input = input.Trim().Trim('"');
                string dir = Path.GetDirectoryName(output);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                // Ghi vào file tạm rồi mới đổi tên: +faststart chỉ ghi phần đầu mp4 khi xong, file đang ghi dở không phát được.
                string tail = " -t " + seconds + " -c copy -movflags +faststart \"" + tmp + "\"";
                string loi;
                bool ok;
                if (File.Exists(input))
                {
                    // nguồn là file (camera giả lập): cắt đoạn đang phát lúc phát hiện. -ss đặt SAU -i: file .h264/.h265 thô
                    // không có mốc thời gian, -ss trước -i cho ra video rỗng. File thô không đọc được độ dài nên vị trí có thể
                    // vượt cuối file (file phát lặp) -> video rỗng -> cắt lại từ đầu file.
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
                    // rtsp: TCP cho đỡ mất gói; -stimeout (micro giây, bản ffmpeg 2018) để camera mất kết nối thì thoát sau 10 giây
                    // thay vì treo (KHÔNG dùng -timeout: ở bản này là chế độ chờ kết nối đến).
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Không ghi được video cảnh báo", data: new { output = output, error = loi });
                return "Không ghi được video từ camera. Kiểm tra camera còn hoạt động không.";
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong ghiHinhFileMp4", ex);
                return "Lỗi ghi video: " + AnTaiKhoan(UserError.Text(ex));
            }
            finally
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
            }
        }

        // file mp4 chỉ có phần đầu, không có hình, nhỏ hơn mức này (đo được: 258 byte)
        private const long VideoRongToiDa = 4096;

        /// <summary>Chạy ffmpeg ghi ra <paramref name="tmp"/>; true nếu thoát bình thường và file có hình. Lỗi trả về đã che mật khẩu.</summary>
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
                // đọc stderr song song (không đọc thì ffmpeg treo khi đầy bộ đệm; đọc chặn thì không tới được lệnh Kill)
                var err = new StringBuilder();
                p.ErrorDataReceived += (s, a) =>
                {
                    if (a.Data == null) return;
                    lock (err) { err.AppendLine(a.Data); if (err.Length > 4000) err.Remove(0, err.Length - 2000); }
                };
                p.BeginErrorReadLine();
                bool xong = p.WaitForExit((seconds + 40) * 1000);
                if (!xong) { try { p.Kill(); p.WaitForExit(5000); } catch { } }
                else p.WaitForExit();   // chờ đọc hết stderr

                string stderr;
                lock (err) stderr = AnTaiKhoan(err.ToString().Trim());
                if (xong && p.ExitCode == 0 && File.Exists(tmp) && new FileInfo(tmp).Length > VideoRongToiDa)
                    return true;

                if (!xong)
                    loi = "Quá thời gian ghi, luồng camera không trả hình.";
                else if (p.ExitCode == 0)
                    loi = "Đoạn video ghi được không có hình.";
                else
                {
                    string dong = stderr.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
                    loi = "Không đọc được luồng camera" + (string.IsNullOrEmpty(dong) ? "." : ": " + dong);
                }
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                return false;
            }
        }

        /// <summary>Che tài khoản/mật khẩu trong link (rtsp://user:pass@ip -> rtsp://***@ip) trước khi hiện hay ghi log.</summary>
        public static string AnTaiKhoan(string s)
        {
            return string.IsNullOrEmpty(s) ? s : Regex.Replace(s, @"(\w+://)[^/@\s""]+@", "$1***@");
        }

        /// <summary>Độ dài file video (giây) đọc từ dòng "Duration:" ffmpeg in ra; 0 nếu không đọc được.</summary>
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
                AppLog.Add(LogType.Warning, LogModule.Camera, "Không đọc được độ dài video nguồn", ex);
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
                        // ảnh không có ở máy này: lấy qua web của máy chủ ảnh (cổng 85) như phần mềm Khai Thác
                        string path2 = STM_AnNinh.Core.Reports.ReportImages.ToLocalFile(path);
                        if (path2 == "") path2 = path;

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
    }
}
