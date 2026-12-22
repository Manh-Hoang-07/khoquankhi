using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Core.Video
{
    /// <summary>
    /// Mở đoạn video CMS-AIS tự ghi khi có cảnh báo (file .mp4 nằm cạnh ảnh cảnh báo) bằng trình phát mặc định;
    /// file không có trên máy này thì mở qua web của máy xử lý.
    /// </summary>
    public static class AlertVideoPlayer
    {
        public static async Task PlayAsync(IWin32Window owner, string imagePath, string processingIp)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            string title = Lang.T("Video cảnh báo");
            try
            {
                string target = "";
                bool ok = false;
                if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    string file = imagePath + ".mp4";
                    target = file;
                    ok = await Task.Run(() => File.Exists(file));
                    if (!ok && !file.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(processingIp))
                        target = ImageService.ConvertPathImageToNetworkLink(file, processingIp);
                    if (!ok && target.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        string url = target;
                        ok = await Task.Run(() => UrlExists(url));
                    }
                }
                if (!ok)
                {
                    MessageBox.Show(owner, Lang.T("Chưa có video cho cảnh báo này. Có thể video đang ghi dở (thử lại sau ít phút) hoặc camera chưa nhập Link ghi hình.")
                        + (target == "" ? "" : Environment.NewLine + Environment.NewLine + target), title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "[AlertVideo] Lỗi mở video cảnh báo", ex);
                MessageBox.Show(owner, UserError.Text(ex), title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        static bool UrlExists(string url)
        {
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "HEAD";
                req.Timeout = 5000;
                using (var resp = (HttpWebResponse)req.GetResponse())
                    return resp.StatusCode == HttpStatusCode.OK;
            }
            catch (Exception) { return false; }
        }
    }
}
