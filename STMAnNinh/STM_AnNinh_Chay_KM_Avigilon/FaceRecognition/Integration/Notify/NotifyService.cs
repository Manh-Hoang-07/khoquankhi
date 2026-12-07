using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Pg;
using STM_AnNinh.Core;

namespace STM_AnNinh.Integration.Notify
{
    /// <summary>
    /// Luồng nền gửi thông báo (Email / Zalo / SMS) chạy trong CMS-AIS.
    /// Mỗi vòng: (1) đọc sự kiện mới từ tbl_events, tbl_computer_alerts, tbl_cabinet_alerts, đối chiếu quy tắc rồi xếp vào
    /// tbl_notify_queue; (2) lấy các dòng chờ gửi và gửi qua kênh. Chỉ máy có tên trùng tbl_notify_settings.sender_machine mới chạy.
    /// Chống gửi lặp theo (nguồn, loại, camera, người nhận, kênh) trong min_interval_seconds của quy tắc.
    /// </summary>
    public class NotifyService
    {
        const int TickMs = 5000;
        const string SchemaResource = "Notify.09_thong_bao.sql";

        readonly Db db;
        readonly Dictionary<string, INotifyChannel> channels;
        Thread thread;
        volatile bool stop;
        bool schemaReady;

        public NotifyService(Db db)
        {
            this.db = db;
            channels = new INotifyChannel[] { new EmailChannel(), new ZaloChannel(db), new SmsChannel() }
                .ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
        }

        public void Start()
        {
            if (thread != null) return;
            stop = false;
            thread = new Thread(Loop) { IsBackground = true, Name = "NotifyService" };
            thread.Start();
        }

        public void Stop()
        {
            stop = true;
        }

        void Loop()
        {
            while (!stop)
            {
                try
                {
                    if (EnsureSchema() && IsSenderMachine())
                    {
                        EnqueueFromSources();
                        ProcessQueue();
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error("NotifyService: " + ex.Message);
                }
                for (int i = 0; i < TickMs / 250 && !stop; i++) Thread.Sleep(250);
            }
        }

        /// <summary>Tạo bảng nếu chưa có (script idempotent, cùng nội dung Database\09_thong_bao.sql).</summary>
        bool EnsureSchema()
        {
            if (schemaReady) return true;
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(SchemaResource))
            {
                if (s == null) { Configuration.logger.Error("NotifyService: thiếu resource " + SchemaResource); return false; }
                using (var r = new StreamReader(s)) db.Execute(r.ReadToEnd());
            }
            schemaReady = true;
            return true;
        }

        bool IsSenderMachine()
        {
            string machine = db.Scalar<string>("select sender_machine from tbl_notify_settings where id = 0");
            if (string.IsNullOrWhiteSpace(machine) || !string.Equals(machine.Trim(), Environment.MachineName, StringComparison.OrdinalIgnoreCase))
                return false;
            db.Execute("update tbl_notify_settings set sender_heartbeat = now() where id = 0");
            return true;
        }

        #region Đưa sự kiện vào hàng đợi

        class RuleRow
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public short? EventType { get; set; }
            public int? CameraIndex { get; set; }
            public string Channels { get; set; }
            public int MinIntervalSeconds { get; set; }
            public TimeSpan? ActiveFrom { get; set; }
            public TimeSpan? ActiveTo { get; set; }
            public bool IncludeImage { get; set; }
        }

        class EventRow
        {
            public long Id { get; set; }
            public DateTime EventTime { get; set; }
            public short EventType { get; set; }
            public string TypeName { get; set; }
            public int? CameraIndex { get; set; }
            public string CameraName { get; set; }
            public string ImageFile { get; set; }
            public string AlertContent { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
        }

        class ComputerAlertRow
        {
            public long Id { get; set; }
            public DateTime? AlertTime { get; set; }
            public string ComputerIp { get; set; }
            public int? ComputerCode { get; set; }
            public string ComputerName { get; set; }
            public string DirectionDescription { get; set; }
            public bool? IsHardwareAlert { get; set; }
            public string HardwareAlertReason { get; set; }
            public bool? IsSoftwareAlert { get; set; }
            public string SoftwareAlertReason { get; set; }
            public bool? IsIpAlert { get; set; }
            public string IpAlertReason { get; set; }
        }

        class CabinetAlertRow
        {
            public long Id { get; set; }
            public DateTime? AlertTime { get; set; }
            public int? CabinetCode { get; set; }
            public string Location { get; set; }
            public string DirectionDescription { get; set; }
            public bool? IsAlarmUnitAlert { get; set; }
            public string AlarmUnitAlertReason { get; set; }
            public bool? IsIpAlert { get; set; }
            public string IpAlertReason { get; set; }
        }

        void EnqueueFromSources()
        {
            var rules = db.Query<RuleRow>(@"select id, name, event_type, camera_index, channels, min_interval_seconds, active_from, active_to, include_image
                                            from tbl_notify_rules where is_active and source = @s", new { s = "event" });
            long last = GetCursor("event", "select coalesce(max(id), 0) from tbl_events");
            var events = db.Query<EventRow>(@"select e.id, e.event_time, e.event_type, t.display_name as type_name, e.camera_index, e.camera_name,
                                                     e.image_file, e.alert_content, e.latitude, e.longitude
                                              from tbl_events e left join tbl_event_types t on t.code = e.event_type
                                              where e.id > @last and e.event_time > now() - interval '1 day' and coalesce(e.is_confirmed_delete, false) = false
                                              order by e.id limit 100", new { last });
            foreach (var e in events)
            {
                string cam = !string.IsNullOrWhiteSpace(e.CameraName) ? e.CameraName : "Cam " + e.CameraIndex;
                string subject = "CANH BAO " + (e.TypeName ?? ("loai " + e.EventType)).ToUpperInvariant() + " - " + cam;
                string body = "Loai: " + (e.TypeName ?? e.EventType.ToString()) + "\nCamera: " + cam +
                              "\nThoi gian: " + e.EventTime.ToString("HH:mm:ss dd/MM/yyyy") +
                              (string.IsNullOrWhiteSpace(e.AlertContent) ? "" : "\nNoi dung: " + e.AlertContent) +
                              (string.IsNullOrWhiteSpace(e.Latitude) || string.IsNullOrWhiteSpace(e.Longitude) ? "" : "\nVi tri: " + e.Latitude + "," + e.Longitude);
                foreach (var rule in rules.Where(r => Matches(r, e.EventType, e.CameraIndex, e.EventTime)))
                    Enqueue(rule, "event", e.Id, subject, body, e.ImageFile, "event:" + e.EventType + ":" + e.CameraIndex);
                SetCursor("event", e.Id);
            }

            var ruleComputer = db.Query<RuleRow>(@"select id, name, event_type, camera_index, channels, min_interval_seconds, active_from, active_to, include_image
                                                   from tbl_notify_rules where is_active and source = @s", new { s = "computer_alert" });
            last = GetCursor("computer_alert", "select coalesce(max(id), 0) from tbl_computer_alerts");
            var comps = db.Query<ComputerAlertRow>(@"select id, alert_time, computer_ip, computer_code, computer_name, direction_description, is_hardware_alert,
                                                            hardware_alert_reason, is_software_alert, software_alert_reason, is_ip_alert, ip_alert_reason
                                                     from tbl_computer_alerts where id > @last order by id limit 100", new { last });
            foreach (var a in comps)
            {
                var reasons = new List<string>();
                if (a.IsHardwareAlert == true) reasons.Add("Phan cung: " + a.HardwareAlertReason);
                if (a.IsSoftwareAlert == true) reasons.Add("Phan mem: " + a.SoftwareAlertReason);
                if (a.IsIpAlert == true) reasons.Add("Mang: " + a.IpAlertReason);
                if (reasons.Count > 0)
                {
                    DateTime when = a.AlertTime ?? DateTime.Now;
                    string subject = "CANH BAO MAY TINH - " + a.ComputerName;
                    string body = "May: " + a.ComputerName + " (" + a.ComputerIp + ")\nThoi gian: " + when.ToString("HH:mm:ss dd/MM/yyyy") +
                                  "\n" + string.Join("\n", reasons) + (string.IsNullOrWhiteSpace(a.DirectionDescription) ? "" : "\n" + a.DirectionDescription);
                    foreach (var rule in ruleComputer.Where(r => Matches(r, null, null, when)))
                        Enqueue(rule, "computer_alert", a.Id, subject, body, null, "computer:" + a.ComputerCode);
                }
                SetCursor("computer_alert", a.Id);
            }

            var ruleCabinet = db.Query<RuleRow>(@"select id, name, event_type, camera_index, channels, min_interval_seconds, active_from, active_to, include_image
                                                  from tbl_notify_rules where is_active and source = @s", new { s = "cabinet_alert" });
            last = GetCursor("cabinet_alert", "select coalesce(max(id), 0) from tbl_cabinet_alerts");
            var cabs = db.Query<CabinetAlertRow>(@"select id, alert_time, cabinet_code, location, direction_description, is_alarm_unit_alert,
                                                          alarm_unit_alert_reason, is_ip_alert, ip_alert_reason
                                                   from tbl_cabinet_alerts where id > @last order by id limit 100", new { last });
            foreach (var a in cabs)
            {
                var reasons = new List<string>();
                if (a.IsAlarmUnitAlert == true) reasons.Add("Bao dong: " + a.AlarmUnitAlertReason);
                if (a.IsIpAlert == true) reasons.Add("Mang: " + a.IpAlertReason);
                if (reasons.Count > 0)
                {
                    DateTime when = a.AlertTime ?? DateTime.Now;
                    string subject = "CANH BAO TU KY THUAT " + a.CabinetCode + " - " + a.Location;
                    string body = "Tu: " + a.CabinetCode + " (" + a.Location + ")\nThoi gian: " + when.ToString("HH:mm:ss dd/MM/yyyy") +
                                  "\n" + string.Join("\n", reasons) + (string.IsNullOrWhiteSpace(a.DirectionDescription) ? "" : "\n" + a.DirectionDescription);
                    foreach (var rule in ruleCabinet.Where(r => Matches(r, null, null, when)))
                        Enqueue(rule, "cabinet_alert", a.Id, subject, body, null, "cabinet:" + a.CabinetCode);
                }
                SetCursor("cabinet_alert", a.Id);
            }
        }

        static bool Matches(RuleRow r, short? eventType, int? camera, DateTime when)
        {
            if (r.EventType.HasValue && eventType.HasValue && r.EventType.Value != eventType.Value) return false;
            if (r.CameraIndex.HasValue && camera.HasValue && r.CameraIndex.Value != camera.Value) return false;
            if (r.ActiveFrom.HasValue && r.ActiveTo.HasValue)
            {
                TimeSpan t = when.TimeOfDay, a = r.ActiveFrom.Value, b = r.ActiveTo.Value;
                bool inside = a <= b ? (t >= a && t <= b) : (t >= a || t <= b);   // khung giờ qua nửa đêm
                if (!inside) return false;
            }
            return true;
        }

        /// <summary>Mỗi (người nhận × kênh) một dòng hàng đợi; bỏ qua nếu cùng khóa đã xếp trong min_interval_seconds.</summary>
        void Enqueue(RuleRow rule, string source, long sourceId, string subject, string body, string image, string keyPrefix)
        {
            foreach (string ch in (rule.Channels ?? "").Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim().ToLowerInvariant()).Distinct())
            {
                db.Execute(@"insert into tbl_notify_queue (source, source_id, rule_id, recipient_id, channel, to_address, subject, body, image_path, dedupe_key)
                             select @source, @sid, @rule, r.id, @ch,
                                    case @ch when 'email' then r.email when 'zalo' then r.zalo_user_id else r.phone end,
                                    @subject, @body, @img, @prefix || ':' || r.id || ':' || @ch
                             from tbl_notify_recipients r
                             join tbl_notify_rule_recipients rr on rr.recipient_id = r.id and rr.rule_id = @rule
                             where r.is_active
                               and coalesce(case @ch when 'email' then r.email when 'zalo' then r.zalo_user_id else r.phone end, '') <> ''
                               and not exists (select 1 from tbl_notify_queue q
                                               where q.dedupe_key = @prefix || ':' || r.id || ':' || @ch
                                                 and q.created_at > now() - make_interval(secs => @secs))",
                    new
                    {
                        source,
                        sid = sourceId,
                        rule = rule.Id,
                        ch,
                        subject,
                        body,
                        img = rule.IncludeImage ? image : null,
                        prefix = keyPrefix,
                        secs = (double)Math.Max(0, rule.MinIntervalSeconds)
                    });
            }
        }

        long GetCursor(string source, string initSql)
        {
            object v = db.Scalar<long?>("select last_id from tbl_notify_cursor where source = @source", new { source });
            if (v != null) return (long)v;
            // Lần đầu: bắt đầu từ cuối bảng, không gửi lại lịch sử.
            long max = db.Scalar<long>(initSql);
            db.Execute("insert into tbl_notify_cursor (source, last_id) values (@source, @max) on conflict (source) do nothing", new { source, max });
            return max;
        }

        void SetCursor(string source, long id)
        {
            db.Execute("update tbl_notify_cursor set last_id = @id where source = @source and last_id < @id", new { source, id });
        }

        #endregion

        #region Gửi

        void ProcessQueue()
        {
            int maxAttempts = Math.Max(1, db.Scalar<int?>("select max_attempts from tbl_notify_settings where id = 0") ?? 3);
            // Lấy tối đa 10 dòng; dòng "đang gửi" quá 5 phút (tiến trình chết giữa chừng) được lấy lại.
            var items = db.Query<NotifyItem>(@"update tbl_notify_queue set status = 1, locked_at = now(), attempts = attempts + 1
                                               where id in (select id from tbl_notify_queue
                                                            where (status = 0 and next_attempt_at <= now())
                                                               or (status = 1 and locked_at < now() - interval '5 minutes')
                                                            order by id limit 10 for update skip locked)
                                               returning id, source, channel, to_address, subject, body, image_path, attempts");
            foreach (var item in items)
            {
                try
                {
                    INotifyChannel ch;
                    if (!channels.TryGetValue(item.Channel ?? "", out ch)) throw new NotifyPermanentException("Kênh không hỗ trợ: " + item.Channel);
                    string cfg = db.Scalar<string>("select config_json from tbl_notify_channel_config where channel = @c", new { c = ch.Name });
                    ch.Send(item, cfg);
                    db.Execute("update tbl_notify_queue set status = 2, sent_at = now(), last_error = null where id = @id", new { id = item.Id });
                }
                catch (Exception ex)
                {
                    string err = ex.Message.Length > 480 ? ex.Message.Substring(0, 480) : ex.Message;
                    bool final = ex is NotifyPermanentException || item.Attempts >= maxAttempts;
                    Configuration.logger.Warning("NotifyService: gửi thất bại #" + item.Id + " (" + item.Channel + ", lần " + item.Attempts + "): " + ex.Message);
                    if (final)
                        db.Execute("update tbl_notify_queue set status = 3, last_error = @err where id = @id", new { id = item.Id, err });
                    else
                        db.Execute("update tbl_notify_queue set status = 0, last_error = @err, next_attempt_at = now() + make_interval(secs => @wait) where id = @id",
                            new { id = item.Id, err, wait = (double)(60 * item.Attempts) });
                }
            }
        }

        #endregion
    }
}
