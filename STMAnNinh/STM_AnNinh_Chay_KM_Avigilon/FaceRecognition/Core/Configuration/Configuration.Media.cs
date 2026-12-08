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

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region create image folder & save image
        #region save image
        public bool SaveImage(Bitmap bmp, string path)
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
                logger.Error(ex.ToString());
            }
            return false;
        }
        #endregion

        #region tạo thư mục lưu trữ ảnh theo các làn
        public string CreateImageFolder(string tenCam)
        {
            try
            {
                string imageFolder_save = imageFolder;

                // thư mục gốc chưa có thì tự tạo (CreateDirectory tạo cả các cấp cha); nếu không, hàm trả "" và
                // tên file ảnh bị ghép thành "\xxx.jpg" tức là ghi thẳng vào gốc ổ đĩa -> UnauthorizedAccessException
                if (!string.IsNullOrEmpty(imageFolder_save) && (Directory.Exists(imageFolder_save) || CreateDirectory(imageFolder_save)))
                {
                    DateTime now = GetDateTimeFromServer();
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
                logger.Error(ex.ToString());
            }

            return "";
        }
        public string CreateImageFolder_DKXeThang()
        {
            try
            {
                string imageFolder_save = imageFolder;


                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = GetDateTimeFromServer();
                    // create source directory
                    imageFolder_save += @"\AnhDangKy\" + now.ToString("yyyy") + "_Thang_" + now.ToString("MM") + @"\" + now.ToString("dd_MM_yyyy");
                    string imageFolder_save2 = imageFolder + "\\AnhFaceSearch";

                    if (CreateDirectory(imageFolder_save))
                    {
                        CreateDirectory(imageFolder_save2);
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }

            return "";
        }

        public string sendGet(string server_path)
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
                logger.Error("sendGet:" + ex.ToString());
                return "";
            }
        }

       
        #endregion

        #region create directory
        private bool CreateDirectory(string path)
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
                MessageBox.Show("Error while create data directory: " + ex.Message);
                logger.Error(ex.ToString());
            }
            return false;
        }
        #endregion
        #endregion

        // GC.Collect() dừng mọi luồng của phần mềm (6-20ms mỗi lần). Trước đây gọi sau MỖI lần cắt ảnh, hơn 10 lần/giây.
        // Vẫn giữ vì còn chỗ nạp ảnh lớn mà không giải phóng, nhưng chỉ chạy tối đa 2 giây một lần
        private static long lanDonBoNhoCuoi;
        private static void DonBoNho()
        {
            long bayGio = DateTime.UtcNow.Ticks;
            long lanCuoi = Interlocked.Read(ref lanDonBoNhoCuoi);
            if (bayGio - lanCuoi < 2 * TimeSpan.TicksPerSecond
                || Interlocked.CompareExchange(ref lanDonBoNhoCuoi, bayGio, lanCuoi) != lanCuoi)
                return;
            GC.Collect();
        }

        // new Bitmap(Image.FromFile(file)) để lại ảnh đọc từ file chưa giải phóng (tốn bộ nhớ, giữ khóa file)
        public Bitmap NapAnhBanSao(string file)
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

        public Bitmap CropImage(Bitmap img, Rectangle cropArea)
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
                Configuration.logger.Error(ex.ToString());
                return img;
            }
        }


        /// <summary>
        /// Đọc ảnh và thu nhỏ về cỡ thẻ hiển thị (giữ tỷ lệ, 32bppPArgb vẽ nhanh). Gọi trên luồng NỀN trước khi đưa lên giao diện,
        /// để luồng giao diện không phải đọc file / giải mã / co giãn ảnh lớn. null nếu không có file hoặc lỗi.
        /// </summary>
        public static Bitmap DocAnhThuNho(string path, int maxW = 320, int maxH = 240)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                    return null;
                using (var luong = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (Image goc = Image.FromStream(luong, false, false))
                {
                    double tyLe = Math.Min(1.0, Math.Min((double)maxW / goc.Width, (double)maxH / goc.Height));
                    int w = Math.Max(1, (int)(goc.Width * tyLe));
                    int h = Math.Max(1, (int)(goc.Height * tyLe));
                    Bitmap nho = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
                    using (Graphics g = Graphics.FromImage(nho))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                        g.DrawImage(goc, 0, 0, w, h);
                    }
                    return nho;
                }
            }
            catch (Exception ex)
            {
                logger.Warning("DocAnhThuNho " + path + ": " + ex.Message);
                return null;
            }
        }

        /// <summary>Gán ảnh mới cho PictureBox và giải phóng ảnh cũ (chỉ gọi trên luồng giao diện).</summary>
        public static void ThayAnh(PictureBox pic, Image anh)
        {
            Image cu = pic.Image;
            pic.Image = anh;
            if (cu != null && !ReferenceEquals(cu, anh))
                cu.Dispose();
        }

        public void LoadAnh(string imgURL, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (ipMayXuLy == IPMayChu)
                {
                    string path = imgURL;
                    string path2 = path;
                    if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                    {
                        path2 = path.Substring(13);



                        path2 = "http://" + ipMayXuLy + ":85/" + path2;
                        pic.Load(path2);
                    }
                    else
                        pic.Load(path2);
                }
                else
                {
                    bool useLoaddAsync = false;
                    if (!useLoaddAsync)
                    {
                        pic.Load(imgURL);
                    }
                    else
                    {
                        pic.WaitOnLoad = false;
                        pic.LoadAsync(imgURL);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }






        public Bitmap taiAnh(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                Bitmap bmp = null;
                if (path != "")
                {


                    string path2 = path.Substring(13);//mac dinh thu muc la DuLieuAnh


                    path2 = "http://" + ipMayXuLy + ":85/" + path2;
                    bmp = DownloadImage(path2, "", "");

                }
                return bmp;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return null;
            }
        }

        public async Task DownloadFileAsync(string path, string ipMayXuLy)
        {
            Action myaction = () => {
                try
                {
                    if (!File.Exists(path))
                    {
                        string url = path;
                        string path2 = url.Substring(13);


                        path2 = "http://" + ipMayXuLy + ":85/" + path2;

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
                    Configuration.logger.Error(ex.ToString());
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;
        }

        public void layDacDiem(string path, ref byte[] dacDiemKM)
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
                logger.Error(ex.ToString());
            }
        }   

        public Bitmap resizeImage(Bitmap img, int width, int height)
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

        public Bitmap DownloadImage(string url, string dangNhap, string matKhau)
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
                logger.Error(ex.ToString());
            }
            return null;
        }
        public Bitmap DownloadImageRotate(string url, string dangNhap, string matKhau)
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
                logger.Error(ex.ToString());
            }
            return null;
        }

        #region delete snapshot file
        public void DeleteSnapshotTempFiles()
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

        public void cropAnhRestService(Bitmap bmp, List<KetQuaChonAnh> listKQChonAnh, ref List<Bitmap> listBimaps)
        {
            try
            {
                for (int i = 0; i < listKQChonAnh.Count; i++)
                {
                    int recX = listKQChonAnh[i].recKM.X;
                    int recY = listKQChonAnh[i].recKM.Y;
                    int recWidth = listKQChonAnh[i].recKM.Width;
                    int recHeight = listKQChonAnh[i].recKM.Height;

                    #region mở rộng vùng cắt gương mặt
                    int newRecX = recX - recWidth / 2;
                    int newRecY = recY - recHeight / 2;
                    int newRecWidth = 2 * recWidth;
                    int newRecHeight = 2 * recHeight;
                    if (newRecX < 0)
                        newRecX = 0;
                    if (newRecY < 0)
                        newRecY = 0;
                    if (newRecX + newRecWidth > bmp.Width)
                        newRecWidth = bmp.Width - newRecX;
                    if (newRecY + newRecHeight > bmp.Height)
                        newRecHeight = bmp.Height - newRecY;
                    #endregion

                    Bitmap bmpNew = AppState.configs.CropImage(bmp, new Rectangle(newRecX, newRecY, newRecWidth, newRecHeight));
                    if (bmpNew != null)
                        listBimaps.Add(bmpNew);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public string GetSyncID()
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
        public void ghiHinhFileMp4(string input, string output, int seconds = 25)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    logger.Warning("Không ghi video: camera chưa nhập 'Link ghi hình' (" + output + ")");
                    return;
                }
                if (File.Exists(output)) return;
                string ffmpeg = Path.Combine(Application.StartupPath, "ffmpeg.exe");
                if (!File.Exists(ffmpeg))
                {
                    logger.Error("Không ghi video: thiếu " + ffmpeg);
                    return;
                }
                if (seconds <= 0) seconds = 25;
                seconds = Math.Max(5, Math.Min(120, seconds));
                input = input.Trim().Trim('"');
                string dir = Path.GetDirectoryName(output);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                // rtsp: lấy bằng TCP cho đỡ mất gói; -t đặt SAU -i nên là thời lượng ghi; -movflags để file xem được kể cả khi bị ngắt giữa chừng
                string args = (input.StartsWith("rtsp", StringComparison.OrdinalIgnoreCase) ? "-rtsp_transport tcp " : "")
                    + "-y -i \"" + input + "\" -t " + seconds + " -c copy -movflags +faststart \"" + output + "\"";
                var psi = new ProcessStartInfo(ffmpeg, args)
                {
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardError = true,
                    WorkingDirectory = Application.StartupPath
                };
                using (var p = Process.Start(psi))
                {
                    // đọc hết stderr (không đọc thì ffmpeg treo khi đầy bộ đệm); giữ lại phần cuối để ghi log khi lỗi
                    string err = p.StandardError.ReadToEnd();
                    if (!p.WaitForExit((seconds + 40) * 1000)) { try { p.Kill(); } catch { } }
                    if (p.HasExited && p.ExitCode != 0)
                    {
                        if (err.Length > 600) err = err.Substring(err.Length - 600);
                        logger.Error("ffmpeg ghi video lỗi (mã " + p.ExitCode + ") " + output + ": " + err.Trim());
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public Rectangle GetRectangle(Point p1, Point p2)
        {
            int top = Math.Min(p1.Y, p2.Y);
            int bottom = Math.Max(p1.Y, p2.Y);
            int left = Math.Min(p1.X, p2.X);
            int right = Math.Max(p1.X, p2.X);

            Rectangle rect = Rectangle.FromLTRB(left, top, right, bottom);

            return rect;
        }

        public async Task hienAnh(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {
                        // ảnh nằm trên máy xử lý khác: lấy qua web của máy đó (cổng 85) như phần mềm Khai Thác
                        string path2 = STM_AnNinh.Core.Reports.ReportImages.ToLocalFile(path, ipMayXuLy);
                        if (path2 == "") path2 = path;

                        pic.Load(path2);



                    }
                    else
                        SetImagePictureBox(pic, null);
                }
                catch (Exception ex)
                {
                    logger.Error("hienAnh " + ex.ToString());
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

        }
    }
}
