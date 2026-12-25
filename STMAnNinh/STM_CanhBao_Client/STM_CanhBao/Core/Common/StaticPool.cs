using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace STM_CanhBao.Core.Common
{
    public static class StaticPool
    {
        public static string language = "vi-VN";
        public static string userCode = "";
        public static string activationKey = "";
        public static string productKey = "";
        public static bool isDemo = false;

        // Thông tin hiển thị (form About, tiêu đề MainForm). Giá trị chỉ có nghĩa khi cờ co* tương ứng bật
        // (tức là about.txt có dòng key đó); key vắng mặt thì form ẩn dòng.
        public static string SystemName = "";
        public static string SystemDescription = "";
        public static string Copyright = "";
        public static string Version = "";
        public static string BuildDate = "";
        public static string Support = "";
        public static string LicenseInfo = "";
        public static string LicenseKey = "";
        public static string LicensePeriod = "";
        public static string Company = "";
        public static string MainFormTitle = "";
        public static string MadeIn = "";
        public static string Rights = "";

        public static bool coSystemName = false;
        public static bool coSystemDescription = false;
        public static bool coCopyright = false;
        public static bool coVersion = false;
        public static bool coBuildDate = false;
        public static bool coSupport = false;
        public static bool coLicenseInfo = false;
        public static bool coLicenseKey = false;
        public static bool coLicensePeriod = false;
        public static bool coCompany = false;
        public static bool coMainFormTitle = false;
        public static bool coMadeIn = false;
        public static bool coRights = false;

        /// <summary>
        /// Nạp thông tin hiển thị và key bản quyền từ file about.txt cạnh exe.
        /// Mỗi dòng một trường "key=gia_tri" viết snake_case;
        /// trường nào không có trong file thì cờ co* giữ false để form ẩn dòng tương ứng.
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
                        case "system_name":
                            SystemName = value;
                            coSystemName = true;
                            break;
                        case "system_description":
                            SystemDescription = value;
                            coSystemDescription = true;
                            break;
                        case "copyright":
                            Copyright = value;
                            coCopyright = true;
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
                        case "license_key":
                            LicenseKey = value;
                            coLicenseKey = true;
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
    }
}
