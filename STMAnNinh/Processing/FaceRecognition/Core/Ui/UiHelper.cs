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
using Pg;
using Serilog;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Ui
{
    public static class UiHelper
    {
        #region play sound file
        /// <summary>File tá»± chá»n trong cáº¥u hÃ¬nh (náº¿u cÃ²n tá»“n táº¡i) Ã¡p dá»¥ng cho má»i loáº¡i cáº£nh bÃ¡o; khÃ´ng thÃ¬ dÃ¹ng file máº·c Ä‘á»‹nh trong thÆ° má»¥c sound.</summary>
        public static string DuongDanAmThanh(string tenFileMacDinh)
        {
            string tuChon = AppState.configs.amThanhCanhBao;
            if (!string.IsNullOrWhiteSpace(tuChon) && System.IO.File.Exists(tuChon))
                return tuChon;
            return System.IO.Path.Combine(Application.StartupPath, "sound", tenFileMacDinh);
        }

        static readonly object soundLock = new object();
        static System.Media.SoundPlayer dangPhat;

        public static void PlaySoundFile(string alarmFileName)
        {
            try
            {
                if (!string.IsNullOrEmpty(alarmFileName))
                {
                    System.IO.FileInfo fileInfo = new System.IO.FileInfo(alarmFileName);
                    if (fileInfo.Exists && string.Equals(fileInfo.Extension, ".wav", StringComparison.OrdinalIgnoreCase))
                    {
                        // System.Media.SoundPlayer tá»± phÃ¡t á»Ÿ luá»“ng riÃªng nÃªn gá»i tá»« luá»“ng ná»n (Task.Run) váº«n nghe Ä‘Æ°á»£c; giá»¯ tham chiáº¿u Ä‘á»ƒ khÃ´ng bá»‹ thu dá»n khi Ä‘ang phÃ¡t
                        var player = new System.Media.SoundPlayer(alarmFileName);
                        lock (soundLock) { dangPhat?.Stop(); dangPhat = player; }
                        player.Play();
                    }
                    else
                        AppLog.Add(LogType.Warning, LogModule.App, "KhÃ´ng phÃ¡t Ä‘Æ°á»£c Ã¢m thanh cáº£nh bÃ¡o: thiáº¿u file hoáº·c khÃ´ng pháº£i .wav", null, new { file = alarmFileName });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while play sound file", ex);
            }
        }
        #endregion

        #region Set Control Value (Using in Thread Safe)
        delegate void SetControlValueCallback(Control control, string propertyName, object propertyValue);
        public static void SetControlPropertyValue(Control control, string propertyName, object propertyValue)
        {
            try
            {
                if (control.InvokeRequired)
                {
                    SetControlValueCallback d = new SetControlValueCallback(SetControlPropertyValue);
                    control.Invoke(d, new object[] { control, propertyName, propertyValue });
                }
                else
                {
                    // trÆ°á»›c Ä‘Ã¢y duyá»‡t toÃ n bá»™ thuá»™c tÃ­nh cá»§a control má»—i láº§n gÃ¡n (hÃ ng trÄƒm thuá»™c tÃ­nh) -> nhá»› sáºµn theo (kiá»ƒu, tÃªn)
                    PropertyInfo p = thuocTinhControl.GetOrAdd(control.GetType().FullName + "|" + propertyName.ToUpperInvariant(),
                        k => control.GetType().GetProperties().FirstOrDefault(x => string.Equals(x.Name, propertyName, StringComparison.OrdinalIgnoreCase)));
                    if (p != null)
                        p.SetValue(control, propertyValue, null);
                }
            }
            catch { };
        }

        static readonly System.Collections.Concurrent.ConcurrentDictionary<string, PropertyInfo> thuocTinhControl =
            new System.Collections.Concurrent.ConcurrentDictionary<string, PropertyInfo>();

        delegate void SetImagePictureBoxCallback(PictureBox picBox, Image img);
        public static void SetImagePictureBox(PictureBox picBox, Image img)
        {
            try
            {
                if (picBox.InvokeRequired)
                {
                    SetImagePictureBoxCallback d = new SetImagePictureBoxCallback(SetImagePictureBox);
                    picBox.Invoke(d, new object[] { picBox, img });
                }
                else
                {
                    picBox.Image = img;
                }
            }
            catch { };
        }

        #endregion
    }
}
