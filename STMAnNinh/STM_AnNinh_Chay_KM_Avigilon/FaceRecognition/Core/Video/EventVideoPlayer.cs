using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pg;
using RestSharp;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Core.Video
{
    /// <summary>
    /// Xem video quanh thời điểm sự kiện (chuyển từ phần mềm khai thác): tìm file ghi hình bắt đầu gần nhất trước sự kiện trong CSDL VMS,
    /// lấy token của máy VMS rồi mở VLC phát đoạn từ vài giây trước đến vài giây sau sự kiện. Nếu sự kiện nằm sau thời điểm file gần nhất
    /// ghi xong thì báo chưa có video (file chứa sự kiện đang ghi dở) hoặc không có ghi hình (mất file), không phát nhầm cuối file cũ.
    /// Cấu hình ở mục "video" của connections.json (<see cref="VideoPlaybackConfig"/>).
    /// </summary>
    public static class EventVideoPlayer
    {
        static readonly string Title = ReportText.T("Video VMS", "VMS video");
        static Db vmsDb;
        static string vmsDbKey;

        /// <summary>Đã khai báo CSDL ghi hình hay chưa (ẩn / khóa nút "Video VMS" khi chưa có).</summary>
        public static bool IsConfigured
        {
            get
            {
                var v = Config;
                return v != null && v.HasVmsDatabase;
            }
        }

        static VideoPlaybackConfig Config
        {
            get
            {
                ConnectionConfig cc = DatabaseBootstrap.Current;
                return cc == null ? null : cc.Video;
            }
        }

        public static async Task PlayAsync(IWin32Window owner, EventItem e)
        {
            if (e == null) return;
            if (AppState.configs != null && !AccessManager.Can("video.view"))
            {
                Info(owner, ReportText.T("Bạn không có quyền xem video.", "You are not allowed to view video."));
                return;
            }
            VideoPlaybackConfig cfg = Config;
            if (cfg == null || !cfg.HasVmsDatabase)
            {
                Info(owner, ReportText.T("Chưa cấu hình máy VMS (Cấu hình cơ sở dữ liệu, tab \"VMS (xem video)\").", "The VMS is not configured (database settings, \"VMS (xem video)\" tab)."));
                return;
            }
            string vlc = FindVlc(cfg.VlcPath);
            if (vlc == null)
            {
                Info(owner, ReportText.T("Không tìm thấy trình phát VLC. Kiểm tra cài đặt VLC trong Cấu hình cơ sở dữ liệu, tab \"VMS (xem video)\".", "VLC player not found. Check the VLC setting in database settings, \"VMS (xem video)\" tab."));
                return;
            }

            int point = e.PointCode;
            string camera = e.CameraName;
            DateTime at = e.Time;
            try
            {
                // lấy token song song với tra file (hai việc không phụ thuộc nhau); token đã có trong bộ nhớ thì dùng luôn
                string tokenKey = TokenKey(cfg);
                string cachedToken = CachedToken(tokenKey);
                Task<string> tokenTask = cachedToken != null ? Task.FromResult(cachedToken) : Task.Run(() => FreshToken(cfg, tokenKey));
                RecordingFileRepository repo = GetRepo(cfg);
                RecordingFile file = await Task.Run(() => repo.GetLatestBefore(point, camera, at));
                // máy VMS = máy chủ khai báo ở tab "VMS (xem video)" của Cấu hình cơ sở dữ liệu
                string vmsIp = cfg.RecorderHost;
                if (file == null)
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Không có file ghi hình cho điểm giám sát", data: new { point = point, camera = camera, at = at });
                    Info(owner, ReportText.T("Không có file ghi hình của camera này tại thời điểm ", "There is no recording of this camera at ") + at.ToString("dd/MM/yyyy HH:mm:ss") + ".");
                    return;
                }
                if (file.LastWriteTime == null)
                {
                    Info(owner, ReportText.T("Không xác định được thời điểm kết thúc của file ghi hình bắt đầu lúc ", "Cannot tell when the recording starting at ")
                        + file.CreationTime.ToString("HH:mm:ss") + ReportText.T(" (CSDL VMS chưa có), nên chưa xem được video. Hãy thử lại sau.", " ended (not in the VMS database), so the video cannot be played yet. Please try again later."));
                    return;
                }
                DateTime fileEnd = file.LastWriteTime.Value;
                if (at > fileEnd.AddSeconds(3))
                {
                    // file ngay sau file gần nhất dài bằng file đó: sự kiện nằm trong khoảng ấy thì file chứa nó đang ghi dở, xa hơn thì là mất ghi hình
                    double fileSeconds = Math.Max(60, (fileEnd - file.CreationTime).TotalSeconds);
                    string lastFile = file.CreationTime.ToString("HH:mm:ss") + " - " + fileEnd.ToString("HH:mm:ss");
                    if ((at - fileEnd).TotalSeconds <= fileSeconds)
                        Info(owner, ReportText.T("Đoạn ghi hình chứa sự kiện lúc ", "The recording containing the event at ") + at.ToString("HH:mm:ss")
                            + ReportText.T(" chưa được lưu (file gần nhất ghi từ ", " has not been saved yet (the latest file covers ") + lastFile
                            + ReportText.T("). Hãy thử lại sau khi file đó ghi xong.", "). Please try again once that file is finished."));
                    else
                        Info(owner, ReportText.T("Không có ghi hình của camera này tại thời điểm ", "There is no recording of this camera at ") + at.ToString("dd/MM/yyyy HH:mm:ss")
                            + ReportText.T(" (file gần nhất ghi từ ", " (the nearest file covers ") + lastFile + ").");
                    return;
                }
                string token = await tokenTask;
                if (string.IsNullOrEmpty(token))
                {
                    Info(owner, ReportText.T("Không lấy được token đăng nhập máy ghi hình ", "Could not sign in to the recorder ") + vmsIp
                        + ReportText.T(" nên không phát được video (xem chi tiết trong thư mục logs).", ", so the video cannot be played (see the logs folder)."));
                    return;
                }

                string recordBase = "http://" + vmsIp + ":" + cfg.RecordPort + "/record/";
                Func<RecordingFile, string> urlOf = f => (recordBase + f.Location).Replace(@"\", "/")
                    .Replace("\"", "%22");   // dữ liệu bản ghi: không cho dấu " thoát khỏi tham số của ffmpeg và VLC
                string url = urlOf(file);
                double second = (at - file.CreationTime).TotalSeconds;
                int start = (int)Math.Max(0, Math.Floor(second - Math.Max(0, cfg.SecondsBefore)));
                int stop = (int)Math.Ceiling(Math.Max(second, 0) + Math.Max(1, cfg.SecondsAfter));
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Phát video sự kiện", data: new { eventSecond = second, url = url, start = start, stop = stop });

                // cắt riêng đoạn quanh sự kiện để VLC chỉ hiện đúng đoạn đó (không phải cả file ghi hình); cắt không được thì phát thẳng từ máy VMS
                string name = "diem" + point + "_" + at.ToString("yyyyMMdd_HHmmss");

                // sự kiện sát ranh giới file thì khoảng xem trải qua nhiều file: cắt từng file rồi nối lại; không làm được thì cắt trong một file như cũ
                DateTime windowFrom = at.AddSeconds(-Math.Max(0, cfg.SecondsBefore));
                DateTime windowTo = at.AddSeconds(Math.Max(1, cfg.SecondsAfter));
                // cửa sổ nằm trọn trong file chứa sự kiện (trường hợp thường gặp) thì khỏi tra thêm CSDL
                bool insideOneFile = windowFrom >= file.CreationTime && windowTo <= file.LastWriteTime.Value;
                List<VideoSegment> segments = insideOneFile
                    ? new List<VideoSegment>()
                    : await Task.Run(() => PlanSegments(repo, point, camera, windowFrom, windowTo));
                string clip = await MakeClip(segments, urlOf, url, token, start, stop - start, name);
                if (clip == null && cachedToken != null && token == cachedToken && File.Exists(FfmpegPath))
                {
                    // token lưu từ lần xem trước có thể đã hết hạn: bỏ nó, lấy token mới rồi cắt lại một lần
                    ForgetToken();
                    string fresh = await Task.Run(() => FreshToken(cfg, tokenKey));
                    if (!string.IsNullOrEmpty(fresh) && fresh != token)
                    {
                        token = fresh;
                        clip = await MakeClip(segments, urlOf, url, token, start, stop - start, name);
                    }
                }
                string source = url + "?token=" + Uri.EscapeDataString(token);
                string play = clip != null
                    ? "\"" + clip + "\""
                    : "--start-time=" + start.ToString(CultureInfo.InvariantCulture) + " --stop-time=" + stop.ToString(CultureInfo.InvariantCulture) + " \"" + source + "\"";

                Process.Start(new ProcessStartInfo
                {
                    FileName = vlc,
                    WorkingDirectory = Path.GetDirectoryName(vlc),
                    Arguments = "--play-and-exit " + play,
                    UseShellExecute = false,
                });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "[XemVideo] Lỗi khi xem video", ex);
                MessageBox.Show(owner, ex.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        static string FfmpegPath { get { return Path.Combine(Application.StartupPath, "ffmpeg.exe"); } }

        static readonly object cacheLock = new object();
        static RecordingFileRepository repoCache;
        static Db repoCacheMain, repoCacheVms;

        /// <summary>
        /// Một repository dùng lại cho các lần bấm (nó nhớ bảng/cột của CSDL VMS và camera đã tra, đỡ truy vấn lại mỗi lần);
        /// đổi cấu hình CSDL thì tạo lại.
        /// </summary>
        static RecordingFileRepository GetRepo(VideoPlaybackConfig cfg)
        {
            Db vms = VmsDb(cfg);
            Db main = AppState.configs.db;
            lock (cacheLock)
            {
                if (repoCache == null || !ReferenceEquals(repoCacheMain, main) || !ReferenceEquals(repoCacheVms, vms))
                {
                    repoCache = new RecordingFileRepository(main, vms);
                    repoCacheMain = main;
                    repoCacheVms = vms;
                }
                return repoCache;
            }
        }

        // Token VMS lưu trong bộ nhớ ít phút để lần xem sau khỏi đăng nhập lại; hết hạn trước thời gian này thì xử lý ở PlayAsync (lấy token mới, cắt lại)
        const int TokenCacheSeconds = 120;
        static string tokenCache, tokenCacheKey;
        static DateTime tokenCacheTime;

        static string TokenKey(VideoPlaybackConfig cfg)
        {
            return cfg.RecorderHost + "|" + cfg.ApiPort + "|" + cfg.VmsUser + "|" + cfg.VmsPassword;
        }

        /// <summary>Token còn trong thời gian lưu, đúng với cấu hình hiện tại; null nếu không có.</summary>
        static string CachedToken(string key)
        {
            lock (cacheLock)
            {
                if (tokenCache != null && tokenCacheKey == key && (DateTime.UtcNow - tokenCacheTime).TotalSeconds < TokenCacheSeconds)
                    return tokenCache;
                return null;
            }
        }

        /// <summary>Đăng nhập VMS lấy token mới (bỏ qua bộ nhớ) và lưu lại; null nếu không lấy được.</summary>
        static string FreshToken(VideoPlaybackConfig cfg, string key)
        {
            string token = GetToken(cfg.RecorderHost, cfg.ApiPort, cfg.VmsUser, cfg.VmsPassword);
            lock (cacheLock)
            {
                tokenCache = string.IsNullOrEmpty(token) ? null : token;
                tokenCacheKey = key;
                tokenCacheTime = DateTime.UtcNow;
            }
            return token;
        }

        static void ForgetToken()
        {
            lock (cacheLock) tokenCache = null;
        }

        /// <summary>Cắt đoạn cần xem: nhiều file thì cắt từng file rồi nối, không được (hoặc chỉ một file) thì cắt trong file chứa sự kiện.</summary>
        static async Task<string> MakeClip(List<VideoSegment> segments, Func<RecordingFile, string> urlOf, string url, string token, int start, int seconds, string name)
        {
            string clip = null;
            if (segments.Count >= 2)
                clip = await Task.Run(() => CutJoined(segments, urlOf, token, name));
            if (clip == null)
            {
                string source = url + "?token=" + Uri.EscapeDataString(token);
                clip = await Task.Run(() => CutSingle(source, start, seconds, name));
            }
            return clip;
        }

        /// <summary>Cắt nhanh bằng chép luồng; không được (trừ khi quá hạn) thì cắt chậm hơn bằng nén lại hình.</summary>
        static string CutSingle(string source, int start, int seconds, string name)
        {
            bool timedOut = false;
            string clip = CutClip(source, start, seconds, name, true, ref timedOut);
            if (clip == null && !timedOut)
                clip = CutClip(source, start, seconds, name, false, ref timedOut);
            return clip;
        }

        /// <summary>Các đoạn cần cắt để phủ [from, to]; lỗi tra CSDL thì trả danh sách rỗng (người gọi cắt trong một file như cũ).</summary>
        static List<VideoSegment> PlanSegments(RecordingFileRepository repo, int point, string camera, DateTime from, DateTime to)
        {
            try
            {
                return VideoSegmentPlanner.Plan(repo.GetRange(point, camera, from, to), from, to);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Không tra được các file ghi hình quanh sự kiện", ex);
                return new List<VideoSegment>();
            }
        }

        /// <summary>
        /// Cắt từng đoạn (mỗi đoạn một file ghi hình, cùng tham số mã hóa như <see cref="CutClip"/>) rồi nối thành một file. null nếu bất kỳ bước nào
        /// không làm được hoặc quá 60 giây. Các đoạn lẻ được xóa sau khi nối.
        /// </summary>
        static string CutJoined(List<VideoSegment> segments, Func<RecordingFile, string> urlOf, string token, string name)
        {
            var parts = new List<string>();
            try
            {
                var clock = Stopwatch.StartNew();
                for (int i = 0; i < segments.Count; i++)
                {
                    if (clock.Elapsed.TotalSeconds > 60)
                    {
                        AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Cắt các đoạn quá 60 giây, cắt trong một file");
                        return null;
                    }
                    VideoSegment seg = segments[i];
                    if (seg.GapBeforeSeconds > 2)
                        AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Giữa hai file ghi hình có khoảng không ghi hình", data: new { gapSeconds = seg.GapBeforeSeconds });
                    // các đoạn cùng cách cắt (chép luồng) để nối được bằng concat không nén lại
                    bool timedOut = false;
                    string part = CutClip(urlOf(seg.File) + "?token=" + Uri.EscapeDataString(token), seg.Start, seg.Seconds, name + "_p" + i, true, ref timedOut);
                    if (part == null) return null;
                    parts.Add(part);
                }
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Nối các đoạn của nhiều file ghi hình", data: new { segments = segments.Count });
                return ConcatClips(parts, name);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Lỗi cắt và nối các đoạn video", ex);
                return null;
            }
            finally
            {
                foreach (string part in parts)
                {
                    try { File.Delete(part); } catch { }
                }
            }
        }

        /// <summary>Nối các file mp4 cùng thông số (do <see cref="CutClip"/> tạo) bằng ffmpeg concat, không mã hóa lại. null nếu không nối được.</summary>
        static string ConcatClips(List<string> parts, string name)
        {
            string list = null;
            try
            {
                string ffmpeg = Path.Combine(Application.StartupPath, "ffmpeg.exe");
                if (!File.Exists(ffmpeg)) return null;
                string dir = Path.GetDirectoryName(parts[0]);
                string stamp = DateTime.Now.ToString("HHmmssfff");
                string output = Path.Combine(dir, name + "_noi_" + stamp + ".mp4");
                list = Path.Combine(dir, name + "_noi_" + stamp + ".txt");
                var lines = new List<string>();
                foreach (string part in parts)
                    lines.Add("file '" + part.Replace(@"\", "/").Replace("'", "'\\''") + "'");
                File.WriteAllLines(list, lines, new System.Text.UTF8Encoding(false));

                var psi = new ProcessStartInfo(ffmpeg, "-nostdin -loglevel error -y -f concat -safe 0 -i \"" + list + "\" -c copy -movflags +faststart \"" + output + "\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                };
                using (var p = Process.Start(psi))
                {
                    Task<string> error = p.StandardError.ReadToEndAsync();
                    if (!p.WaitForExit(30000))
                    {
                        try { p.Kill(); } catch { }
                        AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] ffmpeg nối đoạn quá 30 giây");
                        try { File.Delete(output); } catch { }
                        return null;
                    }
                    if (p.ExitCode == 0 && File.Exists(output) && new FileInfo(output).Length > 0) return output;
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] ffmpeg không nối được", data: new { exitCode = p.ExitCode, error = error.Result.Trim() });
                    try { File.Delete(output); } catch { }
                    return null;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Lỗi nối đoạn video", ex);
                return null;
            }
            finally
            {
                if (list != null) { try { File.Delete(list); } catch { } }
            }
        }

        /// <summary>
        /// Dùng ffmpeg.exe cạnh phần mềm cắt đoạn [start, start + seconds] của file ghi hình về thư mục tạm.
        /// <paramref name="copy"/> = true: chép luồng hình, gần như tức thì nhưng đoạn bị kéo về khung hình chính nên bắt đầu sớm hơn vài giây;
        /// false: nén lại hình, chậm hơn nhưng dài đúng số giây yêu cầu. Âm thanh luôn đổi sang AAC (mp4 không chứa được mọi loại âm thanh của camera).
        /// <paramref name="timedOut"/> đặt true khi ffmpeg quá hạn. null nếu không cắt được. Không ghi token vào log.
        /// </summary>
        static string CutClip(string source, int start, int seconds, string name, bool copy, ref bool timedOut)
        {
            try
            {
                string ffmpeg = FfmpegPath;
                if (!File.Exists(ffmpeg)) return null;
                string dir = Path.Combine(Path.GetTempPath(), "STM_Video");
                Directory.CreateDirectory(dir);
                foreach (string old in Directory.GetFiles(dir, "*.mp4"))
                {
                    // dọn đoạn cắt của hôm trước; file đang mở thì để lại
                    try { if (File.GetLastWriteTime(old) < DateTime.Now.AddDays(-1)) File.Delete(old); } catch { }
                }
                string output = Path.Combine(dir, name + "_" + DateTime.Now.ToString("HHmmssfff") + ".mp4");

                // -ss đặt TRƯỚC -i: nhảy thẳng tới đoạn cần, không tải cả file
                var psi = new ProcessStartInfo(ffmpeg, "-nostdin -loglevel error -y -ss " + start.ToString(CultureInfo.InvariantCulture) + " -i \"" + source + "\""
                    + " -t " + seconds.ToString(CultureInfo.InvariantCulture)
                    + (copy ? " -c:v copy -c:a aac -avoid_negative_ts make_zero" : " -c:v libx264 -preset ultrafast -crf 23 -pix_fmt yuv420p -c:a aac")
                    + " -movflags +faststart \"" + output + "\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                };
                using (var p = Process.Start(psi))
                {
                    Task<string> error = p.StandardError.ReadToEndAsync();
                    if (!p.WaitForExit(30000))
                    {
                        timedOut = true;
                        try { p.Kill(); } catch { }
                        try { p.WaitForExit(3000); File.Delete(output); } catch { }
                        AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] ffmpeg cắt đoạn quá 30 giây, phát thẳng từ máy VMS");
                        return null;
                    }
                    if (p.ExitCode == 0 && File.Exists(output) && new FileInfo(output).Length > 0) return output;
                    string detail = error.Result.Replace(source, source.Split('?')[0]);
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] ffmpeg không cắt được", data: new { mode = copy ? "copy" : "reencode", exitCode = p.ExitCode, error = detail.Trim() });
                    try { File.Delete(output); } catch { }
                    return null;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Lỗi cắt đoạn video", ex);
                return null;
            }
        }

        static void Info(IWin32Window owner, string msg)
        {
            MessageBox.Show(owner, msg, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Một kết nối CSDL VMS dùng lại cho các lần bấm; đổi cấu hình thì tạo lại.</summary>
        static Db VmsDb(VideoPlaybackConfig cfg)
        {
            string key = cfg.VmsDbHost + "|" + cfg.VmsDbPort + "|" + cfg.VmsDbName + "|" + cfg.VmsDbUsername + "|" + cfg.VmsDbPasswordProtected;
            if (vmsDb == null || key != vmsDbKey)
            {
                vmsDb = new Db(cfg.ToPgOptions());
                vmsDbKey = key;
            }
            return vmsDb;
        }

        static string FindVlc(string configured)
        {
            if (!string.IsNullOrWhiteSpace(configured)) return File.Exists(configured) ? configured : null;
            foreach (var folder in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
            {
                string p = Path.Combine(Environment.GetFolderPath(folder), "VideoLAN", "VLC", "vlc.exe");
                if (File.Exists(p)) return p;
            }
            return null;
        }

        /// <summary>Đăng nhập API VMS (POST http://host:cổng/vms/get_token); null nếu không lấy được. Không ghi token / mật khẩu vào log.</summary>
        static string GetToken(string host, int port, string user, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(password))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Chưa cấu hình mật khẩu VMS (vms.server.password trong connections.json).");
                    return null;
                }
                var client = new RestClient("http://" + host + ":" + port) { Timeout = 5000 };
                var request = new RestRequest("/vms/get_token", Method.POST);
                request.AddParameter("application/json", JsonConvert.SerializeObject(new { username = user, password }), ParameterType.RequestBody);
                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK || string.IsNullOrEmpty(response.Content))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] get_token thất bại", data: new { status = (int)response.StatusCode, error = response.ErrorMessage });
                    return null;
                }
                var json = JObject.Parse(response.Content);
                var data = json["data"];
                string token = data == null ? null : (string)data["token"];
                if (string.IsNullOrEmpty(token))
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] get_token không trả token", data: new { code = (string)json["code"], msg = (string)json["msg"] });
                return token;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "[XemVideo] Lỗi lấy token VMS", ex);
                return null;
            }
        }
    }
}
