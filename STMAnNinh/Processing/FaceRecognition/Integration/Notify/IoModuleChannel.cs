using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using STM_AnNinh.Core;
using STM_AnNinh.Integration.Io;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Integration.Notify
{
    /// <summary>
    /// Kênh bộ IO: bật relay của bộ IO trong vài giây để phát cảnh báo. Máy gửi thông báo xử lý (như Email / Zalo / SMS).
    /// Mỗi dòng hàng đợi ghi loại cảnh báo (alert_type); tra tbl_io_alert_relays lúc gửi để biết bộ IO, kênh, số giây.
    /// Không thử lại: cảnh báo đến muộn quá <see cref="MaxDelaySeconds"/> giây thì bỏ, mọi lỗi đều đánh dấu thất bại ngay.
    /// </summary>
    public class IoModuleChannel : INotifyChannel
    {
        public const string ChannelName = "io_module";

        /// <summary>Dòng hàng đợi cũ hơn số giây này thì không phát cảnh báo nữa.</summary>
        public const int MaxDelaySeconds = 60;

        public string Name { get { return ChannelName; } }

        public void Send(NotifyItem item, string configJson)
        {
            if (item.AgeSeconds > MaxDelaySeconds)
                throw new NotifyPermanentException("Quá hạn: cảnh báo đã " + item.AgeSeconds + " giây, không phát cảnh báo.");
            if (string.IsNullOrEmpty(item.AlertType))
                throw new NotifyPermanentException("Dòng cảnh báo không ghi loại cảnh báo.");

            var db = AppState.configs.db;
            IoAlertRelay r = IoModuleStore.GetRelay(db, item.AlertType);
            if (r == null)
                throw new NotifyPermanentException("Loại cảnh báo " + item.AlertType + " chưa gán relay.");
            IoModuleSpec m = IoModuleStore.GetModule(db, r.IoModuleId);
            if (m == null)
                throw new NotifyPermanentException("Bộ IO id " + r.IoModuleId + " không còn trong danh sách bộ IO.");

            IoAlertRelayDriver.Trigger(m, r.OutputChannel, r.SecondsClamped);
        }
    }

    /// <summary>
    /// Bật / tắt relay qua <see cref="IoModuleClient"/>. Giữ một kết nối cho mỗi bộ IO, đổi thông số thì kết nối lại.
    /// Bật thêm khi relay đang kêu thì chỉ gia hạn giờ tắt (không nháy relay). Bộ đếm 250 ms tắt các relay đã hết giờ.
    /// Không phụ thuộc camera: dùng được cả khi chưa bắt đầu giám sát (nút "Thử bộ IO").
    /// </summary>
    public static class IoAlertRelayDriver
    {
        sealed class Relay
        {
            public IoModuleSpec Module;
            public int Channel;
            public DateTime OffAt;
        }

        static readonly object gate = new object();
        static readonly Dictionary<int, IoModuleClient> clients = new Dictionary<int, IoModuleClient>();
        // khóa: "id bộ IO:kênh"
        static readonly Dictionary<string, Relay> on = new Dictionary<string, Relay>();
        static Timer timer;

        /// <summary>Bật kênh đầu ra <paramref name="channel"/> (0-based) của bộ IO trong <paramref name="seconds"/> giây.</summary>
        public static void Trigger(IoModuleSpec module, int channel, int seconds)
        {
            if (module == null) throw new ArgumentNullException("module");
            if (channel < 0 || channel >= module.DoCount)
                throw new NotifyPermanentException("Bộ IO " + Ten(module) + " không có kênh ra " + channel + " (có " + module.DoCount + " kênh).");

            lock (gate)
            {
                string key = module.Id + ":" + channel;
                DateTime until = DateTime.UtcNow.AddSeconds(Math.Max(1, seconds));
                Relay cur;
                bool dangBat = on.TryGetValue(key, out cur);
                if (!dangBat)
                {
                    string err;
                    if (!Write(module, channel, true, out err))
                        throw new NotifyPermanentException("Không bật được kênh ra " + channel + " của " + Ten(module) + ": " + err);
                    on[key] = new Relay { Module = module, Channel = channel, OffAt = until };
                }
                else if (until > cur.OffAt)
                {
                    cur.OffAt = until;
                }
                if (timer == null) timer = new Timer(Tick, null, 250, 250);
            }
        }

        /// <summary>Tắt mọi relay đang bật và đóng kết nối (gọi khi thoát phần mềm).</summary>
        public static void AllOff()
        {
            lock (gate)
            {
                foreach (Relay r in on.Values.ToList()) TurnOff(r);
                on.Clear();
                foreach (IoModuleClient c in clients.Values) c.Dispose();
                clients.Clear();
            }
        }

        static void Tick(object state)
        {
            lock (gate)
            {
                DateTime now = DateTime.UtcNow;
                foreach (KeyValuePair<string, Relay> kv in on.ToList())
                {
                    if (kv.Value.OffAt > now) continue;
                    TurnOff(kv.Value);
                    on.Remove(kv.Key);
                }
            }
        }

        static void TurnOff(Relay r)
        {
            string err;
            if (!Write(r.Module, r.Channel, false, out err))
                AppLog.Add(LogType.Error, LogModule.Notify, "Không tắt được kênh ra của bộ IO", data: new { channel = r.Channel, module = Ten(r.Module), error = err });
        }

        /// <summary>Ghi một kênh ra; lỗi thì kết nối lại và thử thêm một lần. Gọi trong lock.</summary>
        static bool Write(IoModuleSpec module, int channel, bool value, out string error)
        {
            error = null;
            for (int lan = 0; lan < 2; lan++)
            {
                IoModuleClient c;
                if (clients.TryGetValue(module.Id, out c) && (!c.IsConnected || !c.Spec.SameConnection(module)))
                {
                    c.Dispose();
                    clients.Remove(module.Id);
                    c = null;
                }
                if (c == null)
                {
                    c = new IoModuleClient(module);
                    if (!c.Connect(out error)) { c.Dispose(); continue; }
                    clients[module.Id] = c;
                }
                try
                {
                    if (c.SetOutput(channel, value)) return true;
                    error = "bộ IO không nhận lệnh ghi";
                }
                catch (Exception ex) { error = UserError.Text(ex); }
                c.Dispose();
                clients.Remove(module.Id);
            }
            return false;
        }

        public static string Ten(IoModuleSpec m)
        {
            return (string.IsNullOrWhiteSpace(m.Name) ? "bộ IO" : m.Name) + " (" + m.Endpoint + ")";
        }
    }
}
