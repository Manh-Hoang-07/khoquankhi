using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace STM_AnNinh.Core.Common
{
    public static class StaticPool
    {
        #region Fields

        // ngôn ngữ giao diện
        public static string language = "en-US";

        // thông tin đăng ký / bản quyền
        public static string userCode = "";
        public static string activationKey = "";
        public static string productKey = "";
        public static string demoCode = "";
        public static bool isDemo = false;
        public static bool isMaster = false;
        public static bool isUSBKey = false;

        // trạng thái chạy của chương trình
        public static bool enableDebug = false;
        public static bool isRestartAppByError = false;
        public static bool prepareToRestartOrShutdown = false;

        // các chức năng AI được bật
        public static bool isCoKhuonMat = false;
        public static bool isCoBienSo = Edition.HasPlate;
        public static bool isCoDamDong = false;
        public static bool isCoVungCam = false;
        public static bool isCoVuKhi = false;
        public static bool isCoNga = false;
        public static bool isCoKhoiChay = Edition.HasFireSmoke;
        public static bool isCoCamChe = false;
        public static bool isCoDanhNhau = false;
        public static bool isCoNguoiRoiViTri = false;

        /// <summary>Có ít nhất một chức năng an ninh (đám đông, vùng cấm, vũ khí, khói cháy, ngã, che camera, đánh nhau, người rời vị trí). Tắt hết thì ẩn cột/ô "An ninh".</summary>
        public static bool isCoAnNinh
        {
            get { return isCoDamDong || isCoVungCam || isCoVuKhi || isCoKhoiChay || isCoNga || isCoCamChe || isCoDanhNhau || isCoNguoiRoiViTri; }
        }

        public static bool allowCamToanCanh = true;
        public static bool showAbout = true;

        // thông tin hệ thống hiển thị
        public static string SystemName = Edition.SystemName;
        public static string SystemDescription = "CMS-AIS Software";
        public static string copyright = "Copyright © Silver Sea Software 2010 - 2026";
        public static string buildDate = "Buid Date: 26/11/2026";
        public static string Information = "Thông báo";
        public static string License = "";

        #endregion

        #region Control helpers

        // Gán giá trị cho ô số / thanh trượt, tự kẹp vào khoảng Minimum..Maximum. Dữ liệu cấu hình trống hoặc cũ có thể
        // nằm ngoài khoảng, gán thẳng sẽ ném ArgumentOutOfRangeException làm form không mở được.
        public static void SetValue(NumericUpDown control, decimal value)
        {
            control.Value = Math.Max(control.Minimum, Math.Min(control.Maximum, value));
        }

        public static void SetValue(TrackBar control, int value)
        {
            control.Value = Math.Max(control.Minimum, Math.Min(control.Maximum, value));
        }

        #endregion

        #region Xem ảnh (zoom)

        /// <summary>
        /// Mở trang zoom ảnh (XemAnh.html) cho đúng ảnh của form gọi. Trước đây mọi form ghi chung 1 file XemAnh.jpg lúc mở form,
        /// nên khi có nhiều popup cảnh báo thì ảnh popup sau đè ảnh popup trước (bấm Zoom ra ảnh khác), và trình duyệt còn cache lại ảnh cũ.
        /// Mỗi lần bấm Zoom giờ tạo cặp file tên duy nhất XemAnh_xxx.jpg / XemAnh_xxx.html (không trùng, không dính cache).
        /// </summary>
        public static void MoXemAnh(CefSharp.WinForms.ChromiumWebBrowser browser, Image anh)
        {
            try
            {
                if (browser == null || anh == null) return;

                string dir = Path.Combine(Application.StartupPath, "XemAnh");
                string mau = Path.Combine(dir, "XemAnh.html");
                if (!File.Exists(mau)) return;

                // dọn file tạm cũ (quá 1 giờ)
                try
                {
                    foreach (string f in Directory.GetFiles(dir, "XemAnh_*.*"))
                        if (File.GetLastWriteTime(f) < DateTime.Now.AddHours(-1))
                            File.Delete(f);
                }
                catch { }

                string id = Guid.NewGuid().ToString("N");
                string fileAnh = "XemAnh_" + id + ".jpg";
                string fileHtml = Path.Combine(dir, "XemAnh_" + id + ".html");

                using (Bitmap copy = new Bitmap(anh))
                {
                    copy.Save(Path.Combine(dir, fileAnh), System.Drawing.Imaging.ImageFormat.Jpeg);
                }

                string html = File.ReadAllText(mau, Encoding.UTF8).Replace("./XemAnh.jpg", "./" + fileAnh);
                File.WriteAllText(fileHtml, html, new UTF8Encoding(false));

                browser.LoadUrl("file:///" + Application.StartupPath.Replace('\\', '/') + "/XemAnh/XemAnh_" + id + ".html");
            }
            catch (Exception ex)
            {
                try { Configuration.logger.Error("MoXemAnh error: " + ex.ToString()); } catch { }
            }
        }

        #endregion

        #region Kill process

        public static void KillProcess(string processName)
        {
            try
            {
                Process[] ps = Process.GetProcesses();
                foreach (Process p in ps)
                {
                    if (p.ProcessName.ToLower().Contains(processName.ToLower()))
                    {
                        p.Kill();
                    }
                }
            }
            catch (Exception ex)
            {
                SaveToLogFile(ex.ToString());
            }
        }

        #endregion

        #region Log file

        // Ghi log ra file logs\<tiền tố>_yyyyMMdd.txt cạnh file chạy; lỗi khi ghi log bị bỏ qua
        private static void GhiLog(string tienToFile, string logEvent)
        {
            try
            {
                string pathFile = Path.GetDirectoryName(Application.ExecutablePath);
                pathFile += @"\logs\" + tienToFile + "_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                // append (true): không ghi đè nội dung cũ trong file
                using (StreamWriter writer = new StreamWriter(pathFile, true))
                {
                    writer.WriteLine();
                    writer.Write("Date: " + DateTime.Now.ToString("dd/MM/yyyy") + " - " + "Time: " + DateTime.Now.ToString("HH:mm:ss") + " - " + "Message: " + logEvent);
                    writer.WriteLine();
                }
            }
            catch
            {
            }
        }

        public static void SaveToLogFile(string logEvent)
        {
            GhiLog("LogFile", logEvent);
        }

        public static void SaveToLogFile_AppUnhandle(string logEvent)
        {
            GhiLog("AppUnhandle", logEvent);
        }

        #endregion

        #region License

        public static void LoadLicense()
        {
            try
            {
                if (File.Exists(Application.StartupPath + "\\licenses.txt"))
                {
                    string info = File.ReadAllText(Application.StartupPath + "\\licenses.txt").Trim();
                    string[] strings = info.Split(';');
                    if (strings.Length == 2)
                    {
                        // bản tách: không lấy tên trong licenses.txt (file dùng chung, dễ lẫn tên bản kia), chỉ lấy key
                        if (!Edition.IsSplit) SystemDescription = strings[0];
                        License = strings[1];
                    }
                }
            }
            catch
            {
            }
        }

        #endregion

        #region Màu giao diện

        public struct SilverSeaColors
        {
            public static Color Color_MainFormBackground = Color.FromArgb(51, 53, 71);
            public static Color Color_MainFormBackground2 = Color.FromArgb(70, 70, 70);
            public static Color Color_PanelTop = Color.FromArgb(0, 80, 160);
            public static Color Color_PanelLeft = Color.FromArgb(51, 51, 51);

            public static Color Color_LeftMenuButton = Color.FromArgb(50, 79, 159);
            public static Color Color_LeftSubMenuButton = Color.FromArgb(253, 138, 114);

            public static Color Color_MenuActive = Color.FromArgb(24, 161, 251);
            public static Color Color_SubMenuActive = Color.FromArgb(24, 161, 251);

            public static Color Color_FontMenuActive = Color.FromArgb(249, 88, 155);
        }

        #endregion
    }
}
