using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Video
{
    /// <summary>
    /// Trạng thái video cảnh báo trên máy này: đang ghi (tới lúc nào) hoặc ghi lỗi (lý do).
    /// Nút "Video cảnh báo" dùng để báo đúng cho người xem thay vì mở file chưa xong.
    /// </summary>
    public static class AlertVideoStatus
    {
        private sealed class Entry
        {
            public DateTime? RecordingUntil;   // khác null: đang ghi, dự kiến xong lúc này
            public string Error;              // khác null: ghi lỗi
            public DateTime Time = DateTime.Now;
        }

        private static readonly ConcurrentDictionary<string, Entry> entries =
            new ConcurrentDictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);

        private static string Key(string path)
        {
            try { return Path.GetFullPath(path); } catch { return path; }
        }

        internal static void MarkRecording(string path, DateTime until) { Set(path, new Entry { RecordingUntil = until }); }
        internal static void MarkFailed(string path, string error) { Set(path, new Entry { Error = error }); }
        internal static void Clear(string path) { Entry e; entries.TryRemove(Key(path), out e); }

        private static void Set(string path, Entry e)
        {
            entries[Key(path)] = e;
            // cảnh báo về liên tục: không để từ điển phình mãi (lỗi cũ quá 1 giờ không còn ai cần)
            if (entries.Count > 5000)
                foreach (var kv in entries.Where(kv => (DateTime.Now - kv.Value.Time).TotalHours > 1).ToList())
                    entries.TryRemove(kv.Key, out e);
        }

        /// <summary>Video đang ghi; <paramref name="secondsLeft"/> = số giây ước tính còn lại (ít nhất 1).</summary>
        public static bool TryGetRecording(string path, out int secondsLeft)
        {
            secondsLeft = 0;
            Entry e;
            if (string.IsNullOrEmpty(path) || !entries.TryGetValue(Key(path), out e) || !e.RecordingUntil.HasValue)
                return false;
            double left = (e.RecordingUntil.Value - DateTime.Now).TotalSeconds;
            // ffmpeg được phép chạy quá thời lượng tới ~45 giây (kết nối chậm, đóng file); quá nữa coi như dấu cũ
            if (left < -60) return false;
            secondsLeft = Math.Max(1, (int)Math.Ceiling(left) + 3);
            return true;
        }

        /// <summary>Lý do ghi lỗi; null nếu không có lỗi được ghi nhận.</summary>
        public static string GetError(string path)
        {
            Entry e;
            return !string.IsNullOrEmpty(path) && entries.TryGetValue(Key(path), out e) ? e.Error : null;
        }
    }

    /// <summary>
    /// Ghi video cảnh báo của MỘT camera. Cảnh báo có thể về dồn dập (hàng chục lần/phút) nên:
    /// - Tối đa <see cref="MaxConcurrent"/> ffmpeg cùng lúc cho một camera.
    /// - Cảnh báo đến khi đang ghi và đoạn đó còn đủ thời gian sau sự kiện thì dùng chung đoạn đó (liên kết cứng, không tốn
    ///   thêm ổ đĩa); đoạn sắp hết thì mở đoạn ghi mới để cảnh báo vẫn có đủ hình sau thời điểm phát hiện.
    /// - Ghi lỗi (camera mất kết nối, link sai) thì tạm ngừng thử lại <see cref="RetryAfterFailSeconds"/> giây.
    /// - File chỉ mang tên .mp4 khi đã hoàn chỉnh (ghi / chép vào file tạm rồi đổi tên).
    /// </summary>
    public sealed class AlertVideoRecorder
    {
        private const int MaxConcurrent = 2;
        private const int RetryAfterFailSeconds = 30;

        private sealed class Session
        {
            public DateTime Start;
            public int Seconds;
            public string Output;
            public readonly List<string> Shared = new List<string>();
            public DateTime End { get { return Start.AddSeconds(Seconds); } }
        }

        private readonly object gate = new object();
        private readonly List<Session> active = new List<Session>();
        private readonly string cameraName;
        private DateTime lastFail = DateTime.MinValue;
        private string lastFailReason;
        private DateTime lastNoLinkLog = DateTime.MinValue;

        public AlertVideoRecorder(string cameraName)
        {
            this.cameraName = cameraName;
        }

        /// <summary>Không chặn: trả về ngay, ffmpeg chạy trên luồng riêng.</summary>
        /// <param name="fileOffset">Camera nguồn là file video: vị trí (giây) đang phát lúc phát hiện.</param>
        public void Record(string output, string link, int seconds, double? fileOffset)
        {
            if (string.IsNullOrEmpty(output)) return;
            if (seconds <= 0) seconds = 25;
            seconds = Math.Max(5, Math.Min(120, seconds));

            if (string.IsNullOrWhiteSpace(link))
            {
                AlertVideoStatus.MarkFailed(output, "Không tự lấy được link ghi hình từ nguồn camera. Nhập \"Link ghi hình\" ở Cài đặt ảnh camera > Ghi video.");
                if ((DateTime.Now - lastNoLinkLog).TotalMinutes >= 5)
                {
                    lastNoLinkLog = DateTime.Now;
                    AppLog.Add(LogType.Warning, LogModule.Camera, "Không ghi video cảnh báo: không có link ghi hình", data: new { camera = cameraName });
                }
                return;
            }

            Session session;
            DateTime now = DateTime.Now;
            lock (gate)
            {
                if ((now - lastFail).TotalSeconds < RetryAfterFailSeconds)
                {
                    AlertVideoStatus.MarkFailed(output, lastFailReason);
                    return;
                }

                // dùng chung đoạn mới nhất còn ít nhất minPost giây sau sự kiện
                double minPost = Math.Min(10, seconds / 2.0);
                Session target = active.Where(s => (s.End - now).TotalSeconds >= minPost).OrderByDescending(s => s.Start).FirstOrDefault();
                if (target == null && active.Count >= MaxConcurrent)
                    target = active.OrderByDescending(s => s.Start).First();
                if (target != null)
                {
                    target.Shared.Add(output);
                    AlertVideoStatus.MarkRecording(output, target.End);
                    return;
                }

                session = new Session { Start = now, Seconds = seconds, Output = output };
                active.Add(session);
            }

            AlertVideoStatus.MarkRecording(output, session.End);
            Task.Factory.StartNew(() => Run(session, link, fileOffset), TaskCreationOptions.LongRunning);
        }

        private void Run(Session s, string link, double? fileOffset)
        {
            string error;
            try { error = ImageService.ghiHinhFileMp4(link, s.Output, s.Seconds, fileOffset); }
            catch (Exception ex) { error = UserError.Text(ex); }

            List<string> shared;
            lock (gate)
            {
                // gỡ khỏi danh sách trong cùng khóa với lúc thêm: sau đây không ai thêm vào Shared nữa
                active.Remove(s);
                shared = s.Shared.ToList();
                if (error != null) { lastFail = DateTime.Now; lastFailReason = error; }
                else lastFail = DateTime.MinValue;
            }

            Finish(s.Output, error);
            foreach (string f in shared)
                Finish(f, error ?? Share(s.Output, f));
        }

        private static void Finish(string path, string error)
        {
            if (error == null) AlertVideoStatus.Clear(path);
            else AlertVideoStatus.MarkFailed(path, error);
        }

        /// <summary>Cho cảnh báo dùng chung đoạn đã ghi: liên kết cứng (cùng ổ NTFS), không được thì chép. Trả về lỗi hoặc null.</summary>
        private string Share(string source, string target)
        {
            try
            {
                if (File.Exists(target)) return null;
                string dir = Path.GetDirectoryName(target);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                if (CreateHardLink(target, source, IntPtr.Zero)) return null;

                // ổ mạng / khác ổ: chép qua file tạm rồi đổi tên để không ai mở được file chép dở
                string tmp = target + ".part.mp4";
                File.Copy(source, tmp, true);
                if (File.Exists(target)) File.Delete(tmp);
                else File.Move(tmp, target);
                return null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Camera, "Không tạo được video cảnh báo dùng chung", ex, new { camera = cameraName, source = source, target = target });
                return "Không tạo được file video: " + UserError.Text(ex);
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateHardLink(string lpFileName, string lpExistingFileName, IntPtr lpSecurityAttributes);
    }
}
