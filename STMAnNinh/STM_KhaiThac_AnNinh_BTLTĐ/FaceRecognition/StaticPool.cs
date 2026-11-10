using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace STM_KhaiThac_AnNinh
{
    public static class StaticPool
    {
        public static string language = "vi";
        public static string userCode = "";
        public static string activationKey = "";
        public static string productKey = "";
        public static bool isDemo = false;
        public static bool isMaster = false;
        public static string demoCode = "";
        public static bool isUSBKey = false;


        public static bool isRestartAppByError = false;

        public static string SystemName = "CMS-AIS_Client";
        public static string SystemDescription = "Phần mềm tích hợp, khai thác dữ liệu AI";
        public static string copyright = "Copyright © Silver Sea Software 2010 - 2025";
        public static string buildDate = "Buid Date: 12/11/2025";
        public static string Information = "Thông báo";
        public static string License = "";

        public static bool isCoKhuonMat = false;
        public static bool isCoBienSo = true;
        public static bool isCoAnNinh = true;
        //Save event
        public static void SaveToLogFile(string logEvent)
        {
            try
            {
                string pathFile = Path.GetDirectoryName(Application.ExecutablePath);
                pathFile += @"\logs\LogFile_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                using (StreamWriter writer = new StreamWriter(pathFile, true))
                { //false means: textfile is overwritten
                    writer.WriteLine();
                    writer.Write("Date: " + DateTime.Now.ToString("dd/MM/yyyy") + " - " + "Time: " + DateTime.Now.ToString("HH:mm:ss") + " - " + "Message: " + logEvent);
                    writer.WriteLine();
                }
            }
            catch
            {

            }
        }

        //Save event
        public static void SaveToLogFile_AppUnhandle(string logEvent)
        {
            try
            {
                string pathFile = Path.GetDirectoryName(Application.ExecutablePath);
                pathFile += @"\logs\AppUnhandle_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                using (StreamWriter writer = new StreamWriter(pathFile, true))
                { //false means: textfile is overwritten
                    writer.WriteLine();
                    writer.Write("Date: " + DateTime.Now.ToString("dd/MM/yyyy") + " - " + "Time: " + DateTime.Now.ToString("HH:mm:ss") + " - " + "Message: " + logEvent);
                    writer.WriteLine();
                }
            }
            catch
            {

            }
        }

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
                        SystemDescription = strings[0];
                        License = strings[1];
                    }
                }

            }
            catch
            {
            }
        }
        public static string oemInfo = "";
        public static void LoadOEMInfo()
        {
            try
            {
                if (File.Exists(Application.StartupPath + "\\oeminfo.txt"))
                {
                    oemInfo = File.ReadAllText(Application.StartupPath + "\\oeminfo.txt").Trim();
                }

            }
            catch
            {
            }
        }
        public struct SilverSeaColors
        {
            public static Color Color_MainFormBackground = Color.FromArgb(51,53,71);
            public static Color Color_MainFormBackground2 = Color.FromArgb(70, 70, 70);
            //0, 79, 159 //31,31,31
            //public static Color Color_PanelTop = Color.FromArgb(0, 79, 159
            public static Color Color_PanelTop = Color.FromArgb(0, 80, 160);
            public static Color Color_PanelLeft = Color.FromArgb(51, 51, 51);

            public static Color Color_LeftMenuButton = Color.FromArgb(50, 79, 159);
            public static Color Color_LeftSubMenuButton = Color.FromArgb(253, 138, 114);


            public static Color Color_MenuActive = Color.FromArgb(24, 161, 251);
            public static Color Color_SubMenuActive = Color.FromArgb(24, 161, 251);

            public static Color Color_FontMenuActive = Color.FromArgb(249, 88, 155);

        }
    }
}
