using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;

namespace STM_AnNinh
{
    public static class StaticPool
    {
        //public static string language = "vi";
        public static string language = "en-US";
        public static int UTCTime = 7;
        public static string userCode = "";
        public static string activationKey = "";
        public static string productKey = "";
        public static bool isDemo = false;
        public static DateTime DateExp = new DateTime(2026, 12, 20);

        public static bool isMaster = false;
        public static string demoCode = "";
        public static bool isUSBKey = false;

        public static bool enableDebug = false;
        public static bool isRestartAppByError = false;
        public static bool prepareToRestartOrShutdown = false;

        public static bool isCoKhuonMat = false;
        public static bool isCoBienSo = true;
        public static bool isCoDamDong = false;
        public static bool isCoVungCam = false;
        public static bool isCoVuKhi = false;
        public static bool isCoNga = false;
        public static bool isCoKhoiChay = false;
        public static bool isCoCamChe = false;
        public static bool isCoDanhNhau = false;
        public static bool isCoNguoiRoiViTri = false;
        public static bool isShowAbout = true;

        public static bool allowCamToanCanh = false;

        public static string SystemName = "CMS-AIS";
        public static string SystemDescription = "CMS-AIS Software";
        public static string copyright = "Copyright © 2010 - 2025";
        public static string buildDate = "Buid Date: 01/12/2025";
        public static string Information = "Thông báo";
        public static string License = "";
        public static string NumberLicense = "";

        #region kill process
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
        public static void SaveToLogFile_Debug(string logEvent)
        {
            try
            {
                string pathFile = Path.GetDirectoryName(Application.ExecutablePath);
                pathFile += @"\logs\DebugFile_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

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
                    if (strings.Length >= 2)
                    {
                        SystemDescription = strings[0];
                        License = strings[1];
                        if (strings.Length == 3)
                        {
                            NumberLicense = strings[2];
                        }
                    }
                }

            }
            catch
            {
            }
        }
        public static string GetSyncID()
        {
            string syncID = System.Guid.NewGuid().ToString();
            if (string.IsNullOrEmpty(syncID))
                syncID = DateTime.Now.Ticks.ToString();

            return syncID;
        }
        public struct SilverSeaColors
        {
            public static Color Color_MainFormBackground = Color.FromArgb(51, 53, 71);
            public static Color Color_MainFormBackground2 = Color.FromArgb(70, 70, 70);
            //25, 31, 65 //31,31,31
            //public static Color Color_PanelTop = Color.FromArgb(25, 31, 65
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
