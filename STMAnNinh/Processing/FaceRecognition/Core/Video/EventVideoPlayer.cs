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
    /// Xem video quanh thá»i Ä‘iá»ƒm sá»± kiá»‡n (chuyá»ƒn tá»« pháº§n má»m khai thÃ¡c): tÃ¬m file ghi hÃ¬nh báº¯t Ä‘áº§u gáº§n nháº¥t trÆ°á»›c sá»± kiá»‡n trong CSDL VMS,
    /// láº¥y token cá»§a mÃ¡y VMS rá»“i má»Ÿ VLC phÃ¡t Ä‘oáº¡n tá»« vÃ i giÃ¢y trÆ°á»›c Ä‘áº¿n vÃ i giÃ¢y sau sá»± kiá»‡n. Náº¿u sá»± kiá»‡n náº±m sau thá»i Ä‘iá»ƒm file gáº§n nháº¥t
    /// ghi xong thÃ¬ bÃ¡o chÆ°a cÃ³ video (file chá»©a sá»± kiá»‡n Ä‘ang ghi dá»Ÿ) hoáº·c khÃ´ng cÃ³ ghi hÃ¬nh (máº¥t file), khÃ´ng phÃ¡t nháº§m cuá»‘i file cÅ©.
    /// Cáº¥u hÃ¬nh á»Ÿ má»¥c "video" cá»§a connections.json (<see cref="VideoPlaybackConfig"/>).
    /// </summary>
    public static class EventVideoPlayer
    {
        static readonly string Title = ReportText.T("Video VMS", "VMS video");
        static Db vmsDb;
        static string vmsDbKey;

        /// <summary>ÄÃ£ khai bÃ¡o CSDL ghi hÃ¬nh hay chÆ°a (áº©n / khÃ³a nÃºt "Video VMS" khi chÆ°a cÃ³).</summary>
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
                Info(owner, ReportText.T("Báº¡n khÃ´ng cÃ³ quyá»n xem video.", "You are not allowed to view video."));
                return;
            }
            VideoPlaybackConfig cfg = Config;
            if (cfg == null || !cfg.HasVmsDatabase)
            {
                Info(owner, ReportText.T("ChÆ°a cáº¥u hÃ¬nh mÃ¡y VMS (Cáº¥u hÃ¬nh cÆ¡ sá»Ÿ dá»¯ liá»‡u, tab \"VMS (xem video)\").", "The VMS is not configured (database settings, \"VMS (xem video)\" tab)."));
                return;
            }
            string vlc = FindVlc(cfg.VlcPath);
            if (vlc == null)
            {
                Info(owner, ReportText.T("KhÃ´ng tÃ¬m tháº¥y trÃ¬nh phÃ¡t VLC. Kiá»ƒm tra Ä‘Æ°á»ng dáº«n VLC trong Há»‡ thá»‘ng â†’ TÃ¹y chá»n â†’ Thiáº¿t láº­p chung.", "VLC player not found. Check the VLC path in System -> Options -> Common."));
                return;
            }

            int point = e.PointCode;
            string camera = string.IsNullOrEmpty(e.LocationName) ? e.CameraName : e.LocationName;
            int cameraId = e.CameraId;
            DateTime at = e.Time;
            try
            {
                // láº¥y token song song vá»›i tra file (hai viá»‡c khÃ´ng phá»¥ thuá»™c nhau)
                Task<string> tokenTask = Task.Run(() => GetToken(cfg.RecorderHost, cfg.ApiPort, cfg.VmsUser, cfg.VmsPassword));
                RecordingFileRepository repo = GetRepo(cfg);
                RecordingFile file = await Task.Run(() => repo.GetLatestBefore(point, camera, at, cameraId));
                // mÃ¡y VMS = mÃ¡y chá»§ khai bÃ¡o á»Ÿ tab "VMS (xem video)" cá»§a Cáº¥u hÃ¬nh cÆ¡ sá»Ÿ dá»¯ liá»‡u
                string vmsIp = cfg.RecorderHost;
                if (file == null)
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] KhÃ´ng cÃ³ file ghi hÃ¬nh cho Ä‘iá»ƒm giÃ¡m sÃ¡t", data: new { point = point, camera = camera, at = at });
                    Info(owner, ReportText.T("KhÃ´ng cÃ³ file ghi hÃ¬nh cá»§a camera nÃ y táº¡i thá»i Ä‘iá»ƒm ", "There is no recording of this camera at ") + at.ToString("dd/MM/yyyy HH:mm:ss") + ".");
                    return;
                }
                if (file.LastWriteTime == null)
                {
                    Info(owner, ReportText.T("KhÃ´ng xÃ¡c Ä‘á»‹nh Ä‘Æ°á»£c thá»i Ä‘iá»ƒm káº¿t thÃºc cá»§a file ghi hÃ¬nh báº¯t Ä‘áº§u lÃºc ", "Cannot tell when the recording starting at ")
                        + file.CreationTime.ToString("HH:mm:ss") + ReportText.T(" (CSDL VMS chÆ°a cÃ³), nÃªn chÆ°a xem Ä‘Æ°á»£c video. HÃ£y thá»­ láº¡i sau.", " ended (not in the VMS database), so the video cannot be played yet. Please try again later."));
                    return;
                }
                DateTime fileEnd = file.LastWriteTime.Value;
                if (at > fileEnd.AddSeconds(3))
                {
                    // file ngay sau file gáº§n nháº¥t dÃ i báº±ng file Ä‘Ã³: sá»± kiá»‡n náº±m trong khoáº£ng áº¥y thÃ¬ file chá»©a nÃ³ Ä‘ang ghi dá»Ÿ, xa hÆ¡n thÃ¬ lÃ  máº¥t ghi hÃ¬nh
                    double fileSeconds = Math.Max(60, (fileEnd - file.CreationTime).TotalSeconds);
                    string lastFile = file.CreationTime.ToString("HH:mm:ss") + " - " + fileEnd.ToString("HH:mm:ss");
                    if ((at - fileEnd).TotalSeconds <= fileSeconds)
                        Info(owner, ReportText.T("Äoáº¡n ghi hÃ¬nh chá»©a sá»± kiá»‡n lÃºc ", "The recording containing the event at ") + at.ToString("HH:mm:ss")
                            + ReportText.T(" chÆ°a Ä‘Æ°á»£c lÆ°u (file gáº§n nháº¥t ghi tá»« ", " has not been saved yet (the latest file covers ") + lastFile
                            + ReportText.T("). HÃ£y thá»­ láº¡i sau khi file Ä‘Ã³ ghi xong.", "). Please try again once that file is finished."));
                    else
                        Info(owner, ReportText.T("KhÃ´ng cÃ³ ghi hÃ¬nh cá»§a camera nÃ y táº¡i thá»i Ä‘iá»ƒm ", "There is no recording of this camera at ") + at.ToString("dd/MM/yyyy HH:mm:ss")
                            + ReportText.T(" (file gáº§n nháº¥t ghi tá»« ", " (the nearest file covers ") + lastFile + ").");
                    return;
                }
                string token = await tokenTask;
                if (string.IsNullOrEmpty(token))
                {
                    Info(owner, ReportText.T("KhÃ´ng láº¥y Ä‘Æ°á»£c token Ä‘Äƒng nháº­p mÃ¡y ghi hÃ¬nh ", "Could not sign in to the recorder ") + vmsIp
                        + ReportText.T(" nÃªn khÃ´ng phÃ¡t Ä‘Æ°á»£c video (xem chi tiáº¿t trong thÆ° má»¥c logs).", ", so the video cannot be played (see the logs folder)."));
                    return;
                }

                string recordBase = "http://" + vmsIp + ":" + cfg.RecordPort + "/record/";
                Func<RecordingFile, string> urlOf = f => (recordBase + f.Location).Replace(@"\", "/")
                    .Replace("\"", "%22");   // dá»¯ liá»‡u báº£n ghi: khÃ´ng cho dáº¥u " thoÃ¡t khá»i tham sá»‘ cá»§a VLC
                string url = urlOf(file);
                double second = (at - file.CreationTime).TotalSeconds;
                int start = (int)Math.Max(0, Math.Floor(second - Math.Max(0, cfg.SecondsBefore)));
                int stop = (int)Math.Ceiling(Math.Max(second, 0) + Math.Max(1, cfg.SecondsAfter));
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] PhÃ¡t video sá»± kiá»‡n", data: new { eventSecond = second, url = url, start = start, stop = stop });

                // phÃ¡t tháº³ng file trÃªn mÃ¡y VMS (khÃ´ng cáº¯t). Sá»± kiá»‡n sÃ¡t ranh giá»›i file thÃ¬ khoáº£ng xem tráº£i qua nhiá»u file: xáº¿p láº§n lÆ°á»£t vÃ o VLC
                DateTime windowFrom = at.AddSeconds(-Math.Max(0, cfg.SecondsBefore));
                DateTime windowTo = at.AddSeconds(Math.Max(1, cfg.SecondsAfter));
                // cá»­a sá»• náº±m trá»n trong file chá»©a sá»± kiá»‡n (trÆ°á»ng há»£p thÆ°á»ng gáº·p) thÃ¬ khá»i tra thÃªm CSDL
                bool insideOneFile = windowFrom >= file.CreationTime && windowTo <= file.LastWriteTime.Value;
                List<VideoSegment> segments = insideOneFile
                    ? new List<VideoSegment>()
                    : await Task.Run(() => PlanSegments(repo, point, camera, cameraId, windowFrom, windowTo));

                // tÃ¹y chá»n dáº¡ng ":tÃªn=giÃ¡ trá»‹" Ä‘á»©ng sau Ä‘á»‹a chá»‰ nÃ o thÃ¬ chá»‰ Ã¡p dá»¥ng cho file Ä‘Ã³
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
                AppLog.Add(LogType.Error, LogModule.App, "[XemVideo] Lá»—i khi xem video", ex);
                MessageBox.Show(owner, UserError.Text(ex), Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        static readonly object cacheLock = new object();
        static RecordingFileRepository repoCache;
        static Db repoCacheMain, repoCacheVms;

        /// <summary>
        /// Má»™t repository dÃ¹ng láº¡i cho cÃ¡c láº§n báº¥m (nÃ³ nhá»› báº£ng/cá»™t cá»§a CSDL VMS vÃ  camera Ä‘Ã£ tra, Ä‘á»¡ truy váº¥n láº¡i má»—i láº§n);
        /// Ä‘á»•i cáº¥u hÃ¬nh CSDL thÃ¬ táº¡o láº¡i.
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

        /// <summary>CÃ¡c Ä‘oáº¡n cáº§n phÃ¡t Ä‘á»ƒ phá»§ [from, to]; lá»—i tra CSDL thÃ¬ tráº£ danh sÃ¡ch rá»—ng (ngÆ°á»i gá»i phÃ¡t trong má»™t file).</summary>
        static List<VideoSegment> PlanSegments(RecordingFileRepository repo, int point, string camera, int cameraId, DateTime from, DateTime to)
        {
            try
            {
                return VideoSegmentPlanner.Plan(repo.GetRange(point, camera, from, to, cameraId), from, to);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] KhÃ´ng tra Ä‘Æ°á»£c cÃ¡c file ghi hÃ¬nh quanh sá»± kiá»‡n", ex);
                return new List<VideoSegment>();
            }
        }

        static void Info(IWin32Window owner, string msg)
        {
            MessageBox.Show(owner, msg, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Má»™t káº¿t ná»‘i CSDL VMS dÃ¹ng láº¡i cho cÃ¡c láº§n báº¥m; Ä‘á»•i cáº¥u hÃ¬nh thÃ¬ táº¡o láº¡i.</summary>
        /// <summary>CSDL cá»§a VMS theo cáº¥u hÃ¬nh (tab "VMS (xem video)"); null náº¿u chÆ°a cáº¥u hÃ¬nh.</summary>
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

        /// <summary>ÄÄƒng nháº­p API VMS (POST http://host:cá»•ng/vms/get_token); null náº¿u khÃ´ng láº¥y Ä‘Æ°á»£c. KhÃ´ng ghi token / máº­t kháº©u vÃ o log.</summary>
        static string GetToken(string host, int port, string user, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(password))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] ChÆ°a cáº¥u hÃ¬nh máº­t kháº©u VMS (vms.server.password trong connections.json).");
                    return null;
                }
                var response = STM_AnNinh.Integration.Api.AiHttp.PostJson("http://" + host + ":" + port, "/vms/get_token", new { username = user, password }, 5000);
                if (response.StatusCode != HttpStatusCode.OK || string.IsNullOrEmpty(response.Content))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] get_token tháº¥t báº¡i", data: new { status = (int)response.StatusCode, error = response.ErrorMessage });
                    return null;
                }
                var json = JObject.Parse(response.Content);
                var data = json["data"];
                string token = data == null ? null : (string)data["token"];
                if (string.IsNullOrEmpty(token))
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] get_token khÃ´ng tráº£ token", data: new { code = (string)json["code"], msg = (string)json["msg"] });
                return token;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "[XemVideo] Lá»—i láº¥y token VMS", ex);
                return null;
            }
        }
    }
}
