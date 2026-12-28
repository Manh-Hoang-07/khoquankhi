using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using STM_AnNinh.Core.Logging;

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
        public static bool isCoCamChe = true;
        public static bool isCoDanhNhau = false;
        public static bool isCoNguoiRoiViTri = false;
        public static bool isCoNguoiPar = false; // Người (PAR) — phát hiện toàn thân, AI riêng apiPar*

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
        public static string Information = "Thông báo";
        // key bản quyền không nắm trong code nữa: cấp qua about.txt (LicenseKey=...), thiếu file thì để trống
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
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong KillProcess", ex);
            }
        }

        #endregion

        #region About / License

        // Version hiển thị trên form About; dòng chỉ hiện khi about.txt có key version (giá trị có thể rỗng)
        public static string Version = "";

        // Các key about.txt còn lại của bộ key chuẩn dùng chung cho mọi project; bản AI không có dòng
        // hiển thị tương ứng trong form About nên chỉ nạp để sau này bổ sung, không ảnh hưởng chạy.
        public static string BuildDate = "";
        public static string Support = "";
        public static string LicenseInfo = "";
        public static string LicensePeriod = "";
        public static string Company = "";
        public static string MainFormTitle = "";
        public static string MadeIn = "";
        public static string Rights = "";

        // Có dòng tương ứng trong about.txt không: form About hiện dòng có key, thiếu key thì ẩn dòng đó
        public static bool coSystemName = false;
        public static bool coSystemDescription = false;
        public static bool coCopyright = false;
        public static bool coLicense = false;
        public static bool coVersion = false;
        public static bool coBuildDate = false;
        public static bool coSupport = false;
        public static bool coLicenseInfo = false;
        public static bool coLicensePeriod = false;
        public static bool coCompany = false;
        public static bool coMainFormTitle = false;
        public static bool coMadeIn = false;
        public static bool coRights = false;

        /// <summary>
        /// Nạp thông tin hiển thị (form About, màn đăng nhập, tiêu đề MainForm) và key bản quyền từ file about.txt cạnh exe.
        /// Mỗi dòng một trường "key=gia_tri" viết snake_case;
        /// Trường nào không có trong file thì cờ co* giữ false để form About ẩn dòng tương ứng.
        /// </summary>
        public static void LoadAbout()
        {
            try
            {
                string path = Application.StartupPath + "\\about.txt";
                if (!File.Exists(path)) return;

                foreach (string dong in File.ReadAllLines(path))
                {
                    string line = dong.Trim();
                    if (line.Length == 0) continue;
                    // dòng bắt đầu bằng # là ghi chú: coi như key đó không có trong file
                    if (line.StartsWith("#")) continue;

                    int vt = line.IndexOf('=');
                    if (vt < 0) continue;

                    string key = line.Substring(0, vt).Trim().ToLowerInvariant();
                    string value = line.Substring(vt + 1).Trim();

                    switch (key)
                    {
                        // key chuẩn trong about.txt viết snake_case; bản tách Plate / FireSmoke
                        // vẫn đè được cả system_name vì about.txt là file đặt riêng cho từng bản cài.
                        case "system_name":
                            SystemName = value;
                            coSystemName = true;
                            break;
                        case "system_description":
                            SystemDescription = value;
                            coSystemDescription = true;
                            break;
                        case "copyright":
                            copyright = value;
                            coCopyright = true;
                            break;
                        case "license_key":
                            License = value;
                            coLicense = true;
                            break;
                        case "version":
                            Version = value;
                            coVersion = true;
                            break;
                        case "build_date":
                            BuildDate = value;
                            coBuildDate = true;
                            break;
                        case "support":
                            Support = value;
                            coSupport = true;
                            break;
                        case "license_info":
                            LicenseInfo = value;
                            coLicenseInfo = true;
                            break;
                        case "license_period":
                            LicensePeriod = value;
                            coLicensePeriod = true;
                            break;
                        case "company":
                            Company = value;
                            coCompany = true;
                            break;
                        case "main_form_title":
                            MainFormTitle = value;
                            coMainFormTitle = true;
                            break;
                        case "made_in":
                            MadeIn = value;
                            coMadeIn = true;
                            break;
                        case "rights":
                            Rights = value;
                            coRights = true;
                            break;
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
