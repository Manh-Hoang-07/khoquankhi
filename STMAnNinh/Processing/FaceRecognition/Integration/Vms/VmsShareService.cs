using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Pg;
using STM.Shared.Security;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Integration.Vms
{
    /// <summary>
    /// Gửi sự kiện nhận dạng sang VMS theo cấu hình từng camera (tbl_vms_share_settings, tbl_vms_share_cameras).
    /// Luồng camera chỉ xếp vào hàng chờ rồi về ngay; đọc ảnh và gửi HTTP chạy ở luồng nền, không dùng luồng giao diện.
    /// Mỗi REST URL có hàng chờ và luồng gửi riêng: VMS này treo không làm chậm VMS khác.
    /// VMS mất kết nối: sự kiện nằm chờ và được gửi lại khi có kết nối, tối đa <see cref="QueueCapacity"/> sự kiện và <see cref="MaxWait"/>.
    /// Hàng chờ nằm trong bộ nhớ: tắt phần mềm thì các sự kiện đang chờ không được gửi.
    /// </summary>
    public class VmsShareService
    {
        const int QueueCapacity = 500;
        const int SendersPerUrl = 2;
        const int ServerErrorAttempts = 3;
        const int ReloadMs = 9000;
        const int FlushMs = 3000;
        const int MaxRetryDelayMs = 15000;
        static readonly TimeSpan MaxWait = TimeSpan.FromMinutes(10);

        sealed class Pending
        {
            public VmsEventPayload Event;
            public DateTime QueuedAt = DateTime.UtcNow;
        }

        /// <summary>Hàng chờ của một REST URL.</summary>
        sealed class Channel
        {
            public string Url;
            public readonly BlockingCollection<Pending> Queue = new BlockingCollection<Pending>(new ConcurrentQueue<Pending>(), QueueCapacity);
            public volatile bool Closed;       // URL không còn trong cấu hình
            public volatile bool Failing;      // lần gửi gần nhất lỗi: chỉ ghi log lần đầu
        }

        sealed class Config
        {
            public VmsShareSettings Settings;
            public Dictionary<int, VmsShareCamera> Cameras;
            public Dictionary<int, string> Tokens;
        }

        sealed class Result { public DateTime At; public bool Ok; public string Error; public int Sent, Failed; }

        readonly VmsShareRepository repository;
        readonly int machineId;
        readonly Dictionary<string, Channel> channels = new Dictionary<string, Channel>();
        readonly Dictionary<int, Result> results = new Dictionary<int, Result>();
        readonly ManualResetEvent stopping = new ManualResetEvent(false);
        volatile Config config;
        bool started, loadFailed, flushFailed;
        long dropped;

        public VmsShareService(Db db, int machineId)
        {
            repository = new VmsShareRepository(db);
            this.machineId = machineId;
        }

        public void Start()
        {
            if (started) return;
            started = true;
            new Thread(ConfigLoop) { IsBackground = true, Name = "VmsShare-config" }.Start();
        }

        public void Stop()
        {
            stopping.Set();
        }

        #region nhận sự kiện
        public void Enqueue(IEnumerable<KetQuaObjectAI> events)
        {
            if (events == null) return;
            foreach (KetQuaObjectAI e in events) Enqueue(e);
        }

        /// <summary>Gọi từ luồng camera: chỉ chép giá trị và xếp hàng, không ném lỗi.</summary>
        public void Enqueue(KetQuaObjectAI e)
        {
            try
            {
                Config c = config;
                if (e == null || c == null || stopping.WaitOne(0)) return;
                VmsShareCamera camera = Target(c, e.IndexCam, e.LoaiBaoCao);
                VmsEventPayload payload = camera == null ? null : VmsEventPayload.From(e);
                if (payload == null) return;

                Channel channel = GetChannel(camera.RestUrl.Trim());
                var item = new Pending { Event = payload };
                while (!channel.Queue.TryAdd(item))
                {
                    Pending oldest;
                    if (!channel.Queue.TryTake(out oldest)) continue;
                    AddResult(oldest.Event.CameraId, false, "Hàng chờ đầy, đã bỏ sự kiện cũ nhất", 0, 1);
                    long n = Interlocked.Increment(ref dropped);
                    if (n == 1 || n % 100 == 0)
                        AppLog.Add(LogType.Warning, LogModule.Api, "Chia sẻ VMS: hàng chờ đầy, bỏ sự kiện cũ nhất", data: new { dropped = n });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Api, "Chia sẻ VMS: không xếp được sự kiện", ex);
            }
        }

        Channel GetChannel(string url)
        {
            lock (channels)
            {
                Channel channel;
                if (channels.TryGetValue(url, out channel)) return channel;
                channels[url] = channel = new Channel { Url = url };
                for (int i = 0; i < SendersPerUrl; i++)
                {
                    Channel own = channel;
                    new Thread(() => SendLoop(own)) { IsBackground = true, Name = "VmsShare-send" }.Start();
                }
                return channel;
            }
        }

        // camera nhận được sự kiện loại này; null = không gửi
        static VmsShareCamera Target(Config c, int cameraId, string type)
        {
            VmsShareCamera camera;
            return c.Settings.Enabled && c.Settings.HasType(type) && c.Cameras.TryGetValue(cameraId, out camera) ? camera : null;
        }
        #endregion

        #region cấu hình và kết quả
        void ConfigLoop()
        {
            int sinceReload = ReloadMs;
            do
            {
                if (sinceReload >= ReloadMs)
                {
                    sinceReload = 0;
                    Reload();
                }
                FlushResults();
                sinceReload += FlushMs;
            }
            while (!stopping.WaitOne(FlushMs));
            FlushResults();
        }

        void Reload()
        {
            try
            {
                VmsShareSettings settings = repository.GetSettings();
                List<VmsShareCamera> cameras = settings.Enabled
                    ? repository.GetCameras(machineId).Where(x => x.Enabled && VmsWebhookClient.IsValidUrl(x.RestUrl)).ToList()
                    : new List<VmsShareCamera>();
                Config old = config;
                var tokens = new Dictionary<int, string>();
                foreach (VmsShareCamera x in cameras)
                {
                    VmsShareCamera before;
                    // token không đổi thì dùng lại: khỏi giải mã (và ghi log lỗi) mỗi 10 giây
                    if (old != null && old.Cameras.TryGetValue(x.CameraId, out before) && before.AuthToken == x.AuthToken) tokens[x.CameraId] = old.Tokens[x.CameraId];
                    else tokens[x.CameraId] = DbSecrets.RevealOrEmpty(x.AuthToken, "token VMS của camera " + x.CameraId);
                }
                config = new Config { Settings = settings, Cameras = cameras.ToDictionary(x => x.CameraId), Tokens = tokens };
                loadFailed = false;
                CloseUnusedChannels(cameras);
            }
            catch (Exception ex)
            {
                // mất CSDL: tiếp tục gửi theo cấu hình đã đọc
                if (!loadFailed) AppLog.Add(LogType.Error, LogModule.Api, "Chia sẻ VMS: không đọc được cấu hình", ex);
                loadFailed = true;
            }
        }

        // URL đã đổi hoặc đã tắt: dừng luồng gửi và bỏ các sự kiện còn chờ của URL đó
        void CloseUnusedChannels(List<VmsShareCamera> cameras)
        {
            var used = new HashSet<string>(cameras.Select(x => x.RestUrl.Trim()));
            lock (channels)
            {
                foreach (string url in channels.Keys.Where(u => !used.Contains(u)).ToList())
                {
                    channels[url].Closed = true;
                    channels.Remove(url);
                }
            }
        }

        /// <param name="sent">Số sự kiện vừa gửi xong.</param>
        /// <param name="failed">Số sự kiện đã bỏ hẳn; 0 khi lỗi nhưng còn chờ gửi lại.</param>
        void AddResult(int cameraId, bool ok, string error, int sent, int failed)
        {
            lock (results)
            {
                Result r;
                if (!results.TryGetValue(cameraId, out r)) results[cameraId] = r = new Result();
                r.At = DateTime.Now;
                r.Ok = ok;
                r.Error = error;
                r.Sent += sent;
                r.Failed += failed;
            }
        }

        // mất CSDL: giữ lại để ghi ở nhịp sau, cộng vào kết quả mới phát sinh
        void KeepResults(IEnumerable<KeyValuePair<int, Result>> batch)
        {
            lock (results)
            {
                foreach (var kv in batch)
                {
                    Result newer;
                    if (!results.TryGetValue(kv.Key, out newer)) { results[kv.Key] = kv.Value; continue; }
                    newer.Sent += kv.Value.Sent;
                    newer.Failed += kv.Value.Failed;
                }
            }
        }

        void FlushResults()
        {
            List<KeyValuePair<int, Result>> batch;
            lock (results)
            {
                if (results.Count == 0) return;
                batch = results.ToList();
                results.Clear();
            }
            int saved = 0;
            try
            {
                foreach (var kv in batch)
                {
                    repository.AddResult(kv.Key, kv.Value.At, kv.Value.Ok, kv.Value.Error, kv.Value.Sent, kv.Value.Failed);
                    saved++;
                }
                flushFailed = false;
            }
            catch (Exception ex)
            {
                if (!flushFailed) AppLog.Add(LogType.Warning, LogModule.Api, "Chia sẻ VMS: không ghi được kết quả gửi", ex);
                flushFailed = true;
                KeepResults(batch.Skip(saved));
            }
        }
        #endregion

        #region gửi
        void SendLoop(Channel channel)
        {
            while (!channel.Closed && !stopping.WaitOne(0))
            {
                Pending item;
                if (!channel.Queue.TryTake(out item, 500)) continue;
                try
                {
                    Send(channel, item);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Api, "Chia sẻ VMS: lỗi khi gửi sự kiện", ex, new { cameraId = item.Event.CameraId, type = item.Event.Type });
                    AddResult(item.Event.CameraId, false, ex.Message, 0, 1);
                }
            }
        }

        /// <summary>Gửi tới khi được, hoặc tới khi không nên thử nữa. Trong lúc đó các sự kiện sau của URL này nằm chờ.</summary>
        void Send(Channel channel, Pending item)
        {
            VmsEventPayload e = item.Event;
            List<VmsImage> images = null;
            for (int attempt = 1; !channel.Closed; attempt++)
            {
                // đọc lại mỗi lần thử: có thể vừa tắt chia sẻ, đổi URL, token hoặc VMS ID
                Config c = config;
                VmsShareCamera camera = Target(c, e.CameraId, e.Type);
                if (camera == null || camera.RestUrl.Trim() != channel.Url) return;
                if (images == null) images = e.LoadImages(c.Settings);

                VmsSendResult result = VmsWebhookClient.SendAsync(channel.Url, c.Tokens[e.CameraId], e.ToJson(camera.VmsCameraId), images,
                    c.Settings.ImageMode != VmsShareSettings.Base64, c.Settings.AcceptSelfSigned).GetAwaiter().GetResult();
                if (result.Ok)
                {
                    channel.Failing = false;
                    AddResult(e.CameraId, true, null, 1, 0);
                    return;
                }

                if (!channel.Failing)
                    AppLog.Add(LogType.Warning, LogModule.Api, "Chia sẻ VMS: gửi sự kiện không thành công", data: new { cameraId = e.CameraId, type = e.Type, error = result.Error });
                channel.Failing = true;

                // VMS trả lời 5xx: có thể chính sự kiện này làm VMS lỗi, không giữ mãi
                bool giveUp = !result.Retry || (result.Answered && attempt >= ServerErrorAttempts) || DateTime.UtcNow - item.QueuedAt > MaxWait;
                AddResult(e.CameraId, false, giveUp ? result.Error : result.Error + " (đang chờ gửi lại)", 0, giveUp ? 1 : 0);
                if (giveUp || stopping.WaitOne(Math.Min(MaxRetryDelayMs, 1000 << Math.Min(attempt - 1, 4)))) return;
            }
        }
        #endregion
    }
}
