using System;
using System.Threading;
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
using SilverSea.IODevice;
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
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(server_path);
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                request.Timeout = 3000;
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
                ErrorReporter.Report("Error while create data directory: " + ex.Message);
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateDirectory", ex);
            }
            return false;
        }
        #endregion
        #endregion

        // GC.Collect() dừng mọi luồng của phần mềm (6-20ms mỗi lần). Trước đây gọi sau MỖI lần cắt ảnh, hơn 10 lần/giây.
        // Vẫn giữ vì còn chỗ nạp ảnh lớn mà không giải phóng, nhưng chỉ chạy tối đa 2 giây một lần
        private static long lanDonBoNhoCuoi;
        internal static void DonBoNho()
        {
            long bayGio = DateTime.UtcNow.Ticks;
            long lanCuoi = Interlocked.Read(ref lanDonBoNhoCuoi);
            if (bayGio - lanCuoi < 2 * TimeSpan.TicksPerSecond
                || Interlocked.CompareExchange(ref lanDonBoNhoCuoi, bayGio, lanCuoi) != lanCuoi)
                return;
            GC.Collect();
        }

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
                    if (cropArea.Width <= img.Width && cropArea.Height <= img.Height)
                        bmpCrop = SaoChepVung(img, cropArea);
                }

                DonBoNho();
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
            Image cu = pic.Image;
            pic.Image = anh;
            if (cu != null && !ReferenceEquals(cu, anh))
                cu.Dispose();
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
        public static Bitmap DownloadImageRotate(string url, string dangNhap, string matKhau)
        {
            try
            {
                WebRequest req = WebRequest.Create(url);
                req.Credentials = new System.Net.NetworkCredential(dangNhap, matKhau);
                WebResponse response = req.GetResponse();
                Bitmap bmp = new Bitmap(response.GetResponseStream());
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
                // cùng một file đang được ghi (hai cảnh báo trùng tên) thì không chạy thêm ffmpeg ghi đè lên nhau
                lock (dangGhiVideo)
                {
                    if (!dangGhiVideo.Add(output)) return;
                }
                // không chạy ffmpeg ngay mà xếp hàng: tối đa SoLuongGhiVideo luồng ghi cùng lúc, cảnh báo đến sau chờ tới lượt
                // (mỗi lần ghi mở thêm một kết nối tới camera, chạy dồn dập thì nặng máy và có camera giới hạn số kết nối)
                if (!HangDoiGhiVideo.Dua(() =>
                {
                    try { GhiHinhFileMp4Core(ffmpeg, input, output, seconds, fileOffsetSeconds); }
                    finally { lock (dangGhiVideo) dangGhiVideo.Remove(output); }
                }))
                {
                    lock (dangGhiVideo) dangGhiVideo.Remove(output);
                    AppLog.Add(LogType.Warning, LogModule.Camera, "Không ghi video: hàng đợi ghi hình đã đầy", data: new { output = output });
                }
            }
            catch (Exception ex)
            {
                lock (dangGhiVideo) dangGhiVideo.Remove(output);
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong ghiHinhFileMp4", ex);
            }
        }

        private static readonly HashSet<string> dangGhiVideo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Hàng đợi việc ghi video cảnh báo: <see cref="SoLuongGhiVideo"/> luồng nền lấy việc lần lượt, hàng tối đa <see cref="DoDaiHangToiDa"/> việc.
        /// Video xếp hàng bị trễ theo thời gian chờ: camera RTSP bắt đầu ghi từ lúc tới lượt chứ không phải lúc phát hiện.
        /// </summary>
        private static class HangDoiGhiVideo
        {
            const int SoLuongGhiVideo = 3;
            const int DoDaiHangToiDa = 50;
            static readonly System.Collections.Concurrent.BlockingCollection<Action> hang =
                new System.Collections.Concurrent.BlockingCollection<Action>(DoDaiHangToiDa);
            static bool daChay;

            /// <summary>Xếp việc vào hàng; false nếu hàng đã đầy.</summary>
            public static bool Dua(Action viec)
            {
                lock (hang)
                {
                    if (!daChay)
                    {
                        daChay = true;
                        for (int i = 0; i < SoLuongGhiVideo; i++)
                        {
                            var t = new Thread(() =>
                            {
                                foreach (Action a in hang.GetConsumingEnumerable())
                                {
                                    try { a(); }
                                    catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong hàng đợi ghi video", ex); }
                                }
                            });
                            t.IsBackground = true;
                            t.Name = "GhiVideo" + i;
                            t.Start();
                        }
                    }
                }
                return hang.TryAdd(viec);
            }
        }

        private static void GhiHinhFileMp4Core(string ffmpeg, string input, string output, int seconds, double? fileOffsetSeconds)
        {
            string tmp = output + ".tmp";
            try
            {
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
                return loi;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong ghiHinhFileMp4", ex);
                return "Lỗi ghi video: " + AnTaiKhoan(ex.Message);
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
            double duration; string codec;
            ThongTinVideo(ffmpeg, file, out duration, out codec);
            return duration;
        }

        /// <summary>Độ dài (giây) và tên codec hình (vd "h264", "msmpeg4v2") của file video, đọc từ phần ffmpeg in ra; không đọc được thì 0 và null.</summary>
        private static void ThongTinVideo(string ffmpeg, string file, out double duration, out string codec)
        {
            duration = 0;
            codec = null;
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
                    var c = Regex.Match(err, @"Stream #\d+:\d+[^\r\n]*?: Video: (\w+)");
                    if (c.Success) codec = c.Groups[1].Value;
                    var m = Regex.Match(err, @"Duration:\s*(\d+):(\d+):(\d+(?:\.\d+)?)");
                    if (!m.Success) return;
                    var inv = System.Globalization.CultureInfo.InvariantCulture;
                    duration = int.Parse(m.Groups[1].Value) * 3600 + int.Parse(m.Groups[2].Value) * 60 + double.Parse(m.Groups[3].Value, inv);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "Không đọc được thông tin video nguồn", ex);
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
