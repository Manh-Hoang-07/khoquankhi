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
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Ui
{
    public static class UiHelper
    {
        #region play sound file
        /// <summary>File tự chọn trong cấu hình (nếu còn tồn tại) áp dụng cho mọi loại cảnh báo; không thì dùng file mặc định trong thư mục sound.</summary>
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
                        // System.Media.SoundPlayer tự phát ở luồng riêng nên gọi từ luồng nền (Task.Run) vẫn nghe được; giữ tham chiếu để không bị thu dọn khi đang phát
                        var player = new System.Media.SoundPlayer(alarmFileName);
                        lock (soundLock) { dangPhat?.Stop(); dangPhat = player; }
                        player.Play();
                    }
                    else
                        AppLog.Add(LogType.Warning, LogModule.App, "Không phát được âm thanh cảnh báo: thiếu file hoặc không phải .wav", null, new { file = alarmFileName });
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
                    // trước đây duyệt toàn bộ thuộc tính của control mỗi lần gán (hàng trăm thuộc tính) -> nhớ sẵn theo (kiểu, tên)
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
