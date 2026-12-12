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
        public static void SaveToLogFile(string logEvent)
        {
            try
            {
                string pathFile = Path.GetDirectoryName(Application.ExecutablePath);
                pathFile += @"\logs\LogError_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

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
    }
}
