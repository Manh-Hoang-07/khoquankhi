using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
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
            string camera = string.IsNullOrEmpty(e.LocationName) ? e.CameraName : e.LocationName;
            int cameraId = e.CameraId;
            DateTime at = e.Time;
            try
            {
                // lấy token song song với tra file (hai việc không phụ thuộc nhau)
                Task<string> tokenTask = Task.Run(() => GetToken(cfg.RecorderHost, cfg.ApiPort, cfg.VmsUser, cfg.VmsPassword));
                RecordingFileRepository repo = GetRepo(cfg);
                RecordingFile file = await Task.Run(() => repo.GetLatestBefore(point, camera, at, cameraId));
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
                    .Replace("\"", "%22");   // dữ liệu bản ghi: không cho dấu " thoát khỏi tham số của VLC
                string url = urlOf(file);
                double second = (at - file.CreationTime).TotalSeconds;
                int start = (int)Math.Max(0, Math.Floor(second - Math.Max(0, cfg.SecondsBefore)));
                int stop = (int)Math.Ceiling(Math.Max(second, 0) + Math.Max(1, cfg.SecondsAfter));
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Phát video sự kiện", data: new { eventSecond = second, url = url, start = start, stop = stop });

                // phát thẳng file trên máy VMS (không cắt). Sự kiện sát ranh giới file thì khoảng xem trải qua nhiều file: xếp lần lượt vào VLC
                DateTime windowFrom = at.AddSeconds(-Math.Max(0, cfg.SecondsBefore));
                DateTime windowTo = at.AddSeconds(Math.Max(1, cfg.SecondsAfter));
                // cửa sổ nằm trọn trong file chứa sự kiện (trường hợp thường gặp) thì khỏi tra thêm CSDL
                bool insideOneFile = windowFrom >= file.CreationTime && windowTo <= file.LastWriteTime.Value;
                List<VideoSegment> segments = insideOneFile
                    ? new List<VideoSegment>()
                    : await Task.Run(() => PlanSegments(repo, point, camera, cameraId, windowFrom, windowTo));

                // tùy chọn dạng ":tên=giá trị" đứng sau địa chỉ nào thì chỉ áp dụng cho file đó
                Func<string, int, int, string> item = (source, from, to) => "\"" + source + "?token=" + Uri.EscapeDataString(token) + "\""
                    + " :start-time=" + from.ToString(CultureInfo.InvariantCulture) + " :stop-time=" + to.ToString(CultureInfo.InvariantCulture);
                string play = segments.Count >= 2
                    ? string.Join(" ", segments.Select(g => item(urlOf(g.File), g.Start, g.Start + g.Seconds)))
                    : item(url, start, stop);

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
                MessageBox.Show(owner, UserError.Text(ex), Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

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

        /// <summary>Các đoạn cần phát để phủ [from, to]; lỗi tra CSDL thì trả danh sách rỗng (người gọi phát trong một file).</summary>
        static List<VideoSegment> PlanSegments(RecordingFileRepository repo, int point, string camera, int cameraId, DateTime from, DateTime to)
        {
            try
            {
                return VideoSegmentPlanner.Plan(repo.GetRange(point, camera, from, to, cameraId), from, to);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Không tra được các file ghi hình quanh sự kiện", ex);
                return new List<VideoSegment>();
            }
        }

        static void Info(IWin32Window owner, string msg)
        {
            MessageBox.Show(owner, msg, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Một kết nối CSDL VMS dùng lại cho các lần bấm; đổi cấu hình thì tạo lại.</summary>
        /// <summary>CSDL của VMS theo cấu hình (tab "VMS (xem video)"); null nếu chưa cấu hình.</summary>
        internal static Db GetVmsDb()
        {
            VideoPlaybackConfig cfg = Config;
            return cfg == null || !cfg.HasVmsDatabase ? null : VmsDb(cfg);
        }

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
