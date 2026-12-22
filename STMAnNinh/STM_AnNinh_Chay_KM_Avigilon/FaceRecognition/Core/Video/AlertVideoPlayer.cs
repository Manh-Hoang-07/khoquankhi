using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Core.Video
{
    /// <summary>
    /// Mở đoạn video do phần mềm tự ghi khi có cảnh báo (file .mp4 nằm cạnh ảnh cảnh báo) bằng trình phát mặc định;
    /// file trên máy xử lý khác thì mở qua web của máy chủ ảnh.
    /// </summary>
    public static class AlertVideoPlayer
    {
        /// <summary>Loại cảnh báo AI (cột event_type) có tự ghi video.</summary>
        public static bool IsRecorded(int eventType)
        {
            return eventType == 1 || eventType == 2 || eventType == 5 || eventType == 6;   // khói cháy, đám đông, ngã, vũ khí
        }

        public static async Task PlayAsync(IWin32Window owner, string imagePath)
        {
            string title = ReportText.T("Video cảnh báo", "Alert video");
            if (AppState.configs != null && !AccessManager.Can("video.view"))
            {
                Info(owner, title, ReportText.T("Bạn không có quyền xem video.", "You are not allowed to view video."));
                return;
            }
            try
            {
                string target = string.IsNullOrWhiteSpace(imagePath) ? "" : ReportImages.Locate(imagePath + ".mp4");
                // file chỉ mang tên .mp4 khi đã ghi xong (ghi vào .part.mp4 rồi đổi tên); đang ghi thì báo rõ thay vì mở file hỏng
                // (trạng thái chỉ biết được trên máy xử lý đã ghi; máy khác chỉ thấy có hay chưa có file)
                string local = string.IsNullOrWhiteSpace(imagePath) ? "" : imagePath + ".mp4";
                if (local != "" && !File.Exists(local))
                {
                    int left;
                    if (AlertVideoStatus.TryGetRecording(local, out left))
                    {
                        Info(owner, title, ReportText.T(
                            "Video cảnh báo đang được ghi, còn khoảng " + left + " giây nữa mới xem được.",
                            "The alert video is still being recorded. It will be ready in about " + left + " seconds."));
                        return;
                    }
                    string error = AlertVideoStatus.GetError(local);
                    if (error != null)
                    {
                        Info(owner, title, ReportText.T("Không ghi được video cho cảnh báo này.", "No video was recorded for this alert.")
                            + Environment.NewLine + Environment.NewLine + error);
                        return;
                    }
                }
                bool ok = false;
                if (target.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    ok = await Task.Run(() => UrlExists(target));
                else if (target != "")
                    ok = File.Exists(target);
                if (!ok)
                {
                    Info(owner, title, ReportText.T(
                        "Chưa có video cho cảnh báo này. Có thể video đang ghi dở (thử lại sau ít phút) hoặc không lấy được link ghi hình của camera.",
                        "There is no video for this alert. It may still be recording (try again in a few minutes), or no recording link could be taken from the camera.")
                        + (target == "" ? "" : Environment.NewLine + Environment.NewLine + target));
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

        static void Info(IWin32Window owner, string title, string msg)
        {
            MessageBox.Show(owner, msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
