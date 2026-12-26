using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Pg;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Integration.Notify
{
    /// <summary>
    /// Luồng nền gửi thông báo (Email / Zalo / SMS / bộ IO) chạy trong CMS-AIS.
    /// Bộ IO (IoModuleChannel): máy gửi bật relay của bộ IO (Modbus) theo bảng tbl_io_alert_relays.
    /// Mỗi vòng: (1) đọc sự kiện mới từ tbl_events, tbl_face_events, đối chiếu cài đặt chung (tbl_notify_settings) rồi xếp vào
    /// tbl_notify_queue; (2) lấy các dòng chờ gửi và gửi qua kênh. Chỉ một máy gửi (tự nhận, xem IsSenderMachine).
    /// Mỗi người nhận chỉ nhận qua kênh họ chọn và loại cảnh báo họ chọn (xem NotifyQueue); loại đang tắt ở máy gửi thì không gửi.
    /// Biển số do ucCamera.BienSo.Luu xếp trực tiếp khi đối chiếu thành công.
    /// Bản đọc / nhận diện lặp (biển số, khuôn mặt) và sự kiện xóa tạm thì không gửi.
    /// </summary>
    public class NotifyService
    {
        // 1 giây: cảnh báo bộ IO phải phát ngay sau sự kiện (Email / Zalo / SMS không cần nhanh vậy nhưng truy vấn mỗi vòng rất nhẹ)
        const int TickMs = 1000;

        readonly Db db;
        readonly Dictionary<string, INotifyChannel> channels;
        Thread thread;
        volatile bool stop;

        public NotifyService(Db db)
        {
            this.db = db;
            channels = new INotifyChannel[] { new EmailChannel(), new ZaloChannel(db), new SmsChannel(), new IoModuleChannel() }
                .ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
        }

        // Email chậm (vài giây đến vài chục giây mỗi thư) nên gửi vài thư cùng lúc. Zalo một luồng để tin chữ và ảnh
        // của các cảnh báo không xen vào nhau (mỗi tin cũng chỉ khoảng 1 giây).
        const int EmailThreads = 3;

        volatile bool isSender;                         // các luồng gửi chỉ lấy tin khi máy này là máy gửi
        readonly object imageLock = new object();        // nhiều luồng cùng tải một ảnh từ máy khác về một file tạm

        public void Start()
        {
            if (thread != null) return;
            stop = false;
            thread = new Thread(Loop) { IsBackground = true, Name = "NotifyService" };
            thread.Start();
            // mỗi kênh có luồng gửi riêng: kênh chậm không giữ chân kênh khác
            foreach (string channel in NotifyQueue.AllChannels)
            {
                string ch = channel;
                for (int i = 0; i < (ch == "email" ? EmailThreads : 1); i++)
                    new Thread(() => SendLoop(ch)) { IsBackground = true, Name = "Notify-" + ch + "-" + i }.Start();
            }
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
                    // Máy gửi: quét sự kiện vào hàng đợi; các luồng SendLoop gửi Email / Zalo / SMS và bật relay bộ IO (bảng tbl_notify_* do Database\V001__initial_schema.sql tạo).
                    bool sender;
                    try { sender = IsSenderMachine(); }
                    catch { isSender = false; throw; }     // mất CSDL: các luồng gửi nghỉ, khỏi ghi lỗi dồn dập
                    if (sender != wasSender)
                    {
                        if (sender) RequeueInterrupted();
                        LogSenderState(sender);
                    }
                    isSender = sender;
                    if (sender) EnqueueFromSources();
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Notify, "Lỗi NotifyService", ex);
                }
                for (int i = 0; i < TickMs / 250 && !stop; i++) Thread.Sleep(250);
            }
        }

        bool? wasSender;    // null = chưa ghi log lần nào

        /// <summary>Ghi log khi máy này bắt đầu / thôi làm máy gửi (không ghi mỗi vòng).</summary>
        void LogSenderState(bool sender)
        {
            string current = sender ? Environment.MachineName : db.Scalar<string>("select sender_machine from tbl_notify_settings where id = 0");
            AppLog.Add(LogType.Info, LogModule.Notify, sender ? "Máy này là máy gửi thông báo" : "Máy này không gửi thông báo: máy gửi là máy khác",
                data: new { senderMachine = current });
            wasSender = sender;
        }

        /// <summary>Thời gian máy gửi không hoạt động thì máy CMS-AIS khác được nhận thay.</summary>
        const int SenderTimeoutMinutes = 10;

        /// <summary>
        /// Máy này có phải máy gửi không. Không cần khai báo tay: máy CMS-AIS đầu tiên chạy sẽ tự nhận làm máy gửi
        /// (ghi tên vào tbl_notify_settings.sender_machine); nếu máy gửi ngừng hoạt động quá SenderTimeoutMinutes phút thì máy khác nhận thay.
        /// Mỗi vòng máy gửi cập nhật sender_heartbeat. Một câu lệnh update nên hai máy không cùng nhận được.
        /// </summary>
        bool IsSenderMachine()
        {
            int n = db.Execute(@"update tbl_notify_settings set sender_machine = @m, sender_heartbeat = now()
                                 where id = 0
                                   and (coalesce(trim(sender_machine), '') = ''
                                        or lower(trim(sender_machine)) = lower(@m)
                                        or sender_heartbeat is null
                                        or sender_heartbeat < now() - make_interval(mins => @mins))",
                new { m = Environment.MachineName, mins = SenderTimeoutMinutes });
            return n > 0;
        }

        /// <summary>
        /// Loại cảnh báo có đang bật ở máy gửi không (cùng cờ dùng ẩn/hiện ở báo cáo, form người nhận): loại đang tắt thì không gửi,
        /// kể cả với người nhận chọn "Tất cả các loại cảnh báo". Mã sự kiện không có trong danh sách thì vẫn gửi.
        /// </summary>
        static bool IsEventTypeEnabled(int eventType)
        {
            var s = STM_AnNinh.Core.Reports.ReportSource.AiTypes.FirstOrDefault(t => t.AiType == eventType);
            return s == null || s.Enabled;
        }

        #region Đưa sự kiện vào hàng đợi

        class FaceAlertRow
        {
            public long Id { get; set; }
            public DateTime EventTime { get; set; }
            public string CameraName { get; set; }
            public int? CameraIndex { get; set; }
            public string EmployeeName { get; set; }
            public string EmployeeCode { get; set; }
            public string Department { get; set; }
            public string AlertUnit { get; set; }
            public string Note { get; set; }
            public string ImageFile { get; set; }
            public string OriginalImageFile { get; set; }
            public string ProcessingIp { get; set; }
            public bool IsRepeat { get; set; }
        }

        /// <summary>
        /// Ảnh toàn cảnh đã khoanh khuôn mặt (ucCamera.KhuonMat lưu cạnh ảnh gốc, đuôi .VeHinhKM.jpg). Không vẽ được thì gửi ảnh gốc;
        /// ảnh nằm ở máy xử lý khác thì không kiểm tra được ở đây, ImageForQueue đổi sang đường dẫn web.
        /// </summary>
        static string FaceSceneImage(FaceAlertRow f)
        {
            if (string.IsNullOrWhiteSpace(f.OriginalImageFile)) return f.ImageFile;
            string drawn = f.OriginalImageFile + ".VeHinhKM.jpg";
            return !File.Exists(drawn) && File.Exists(f.OriginalImageFile) ? f.OriginalImageFile : drawn;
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
            public string ProcessingIp { get; set; }
            public string AlertContent { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
        }

        void EnqueueFromSources()
        {
            var on = NotifyQueue.EnabledChannels(db);

            long last = GetCursor("event", "select coalesce(max(id), 0) from tbl_events");
            var events = db.Query<EventRow>(@"select e.id, e.event_time, e.event_type, t.display_name as type_name, e.camera_index, e.camera_name,
                                                     e.image_file, e.processing_ip, e.alert_content, e.latitude, e.longitude
                                              from tbl_events e left join tbl_event_types t on t.code = e.event_type
                                              where e.id > @last and e.event_time > now() - interval '1 day' and coalesce(e.is_confirmed_delete, false) = false
                                              order by e.id limit 100", new { last });
            foreach (var e in events)
            {
                if (on.Count > 0 && IsEventTypeEnabled(e.EventType))
                {
                    string cam = !string.IsNullOrWhiteSpace(e.CameraName) ? e.CameraName : "Cam " + e.CameraIndex;
                    string subject = "CANH BAO " + (e.TypeName ?? ("loai " + e.EventType)).ToUpperInvariant() + " - " + cam;
                    string body = "Loai: " + (e.TypeName ?? e.EventType.ToString()) + "\nCamera: " + cam +
                                  "\nThoi gian: " + e.EventTime.ToString("HH:mm:ss dd/MM/yyyy") +
                                  (string.IsNullOrWhiteSpace(e.AlertContent) ? "" : "\nNoi dung: " + e.AlertContent) +
                                  (string.IsNullOrWhiteSpace(e.Latitude) || string.IsNullOrWhiteSpace(e.Longitude) ? "" : "\nVi tri: " + e.Latitude + "," + e.Longitude);
                    NotifyQueue.EnqueueAlert(db, on, "event", e.Id, e.EventType.ToString(), "event:" + e.EventType + ":" + e.CameraIndex, subject, body, NotifyQueue.ImageForQueue(e.ImageFile));
                }
                SetCursor("event", e.Id);
            }

            last = GetCursor("face_alert", "select coalesce(max(id), 0) from tbl_face_events");
            // is_repeat: cùng người, cùng camera đã nhận diện trong "thời gian gom nhóm" ngay trước đó (người còn đứng trước camera).
            // Cửa sổ xét cả hai phía vì các luồng nhận diện có thể ghi không đúng thứ tự thời gian; id nhỏ hơn là bản đã xét.
            var faces = db.Query<FaceAlertRow>(@"select f.id, f.event_time, f.camera_name, f.camera_index, f.employee_name, f.employee_code, f.department, f.alert_unit, f.note, f.image_file, f.original_image_file, f.processing_ip,
                                                        exists (select 1 from tbl_face_events p
                                                                where p.employee_id = f.employee_id and p.camera_index = f.camera_index
                                                                  and p.processing_ip is not distinct from f.processing_ip
                                                                  and p.is_match_success and p.id < f.id
                                                                  and p.event_time between f.event_time - make_interval(secs => @gap)
                                                                                       and f.event_time + make_interval(secs => @gap)) as is_repeat
                                                 from tbl_face_events f
                                                 where f.id > @last and coalesce(f.is_match_success, false) = true and f.event_time > now() - interval '1 day'
                                                 order by f.id limit 100", new { last, gap = (double)AppState.configs.tgGomNhom });
            foreach (var f in faces)
            {
                if (on.Count > 0 && StaticPool.isCoKhuonMat && !f.IsRepeat)
                {
                    string cam = !string.IsNullOrWhiteSpace(f.CameraName) ? f.CameraName : "Cam " + f.CameraIndex;
                    string who = string.IsNullOrWhiteSpace(f.EmployeeName) ? "(khong ro ten)" : f.EmployeeName;
                    string subject = "CANH BAO KHUON MAT - " + who + " - " + cam;
                    string body = "Doi tuong: " + who + (string.IsNullOrWhiteSpace(f.EmployeeCode) ? "" : " (" + f.EmployeeCode + ")") +
                                  "\nCamera: " + cam + "\nThoi gian: " + f.EventTime.ToString("HH:mm:ss dd/MM/yyyy") +
                                  (string.IsNullOrWhiteSpace(f.Department) ? "" : "\nDon vi: " + f.Department) +
                                  (string.IsNullOrWhiteSpace(f.AlertUnit) ? "" : "\nDon vi can canh bao: " + f.AlertUnit) +
                                  (string.IsNullOrWhiteSpace(f.Note) ? "" : "\nGhi chu: " + f.Note);
                    NotifyQueue.EnqueueAlert(db, on, "face_alert", f.Id, NotifyQueue.TypeFace, "face:" + f.EmployeeCode + ":" + f.CameraIndex, subject, body, NotifyQueue.ImageForQueue(FaceSceneImage(f)));
                }
                SetCursor("face_alert", f.Id);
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

        /// <summary>Lỗi kèm mọi lỗi bên trong ("Failure sending mail." của SmtpClient không nói gì, nguyên nhân thật nằm ở InnerException) và mã trạng thái SMTP.</summary>
        static string ErrorText(Exception ex)
        {
            var parts = new List<string>();
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                string m = e.Message;
                var smtp = e as System.Net.Mail.SmtpException;
                if (smtp != null) m = "[SMTP " + smtp.StatusCode + "] " + m;
                if (!parts.Contains(m)) parts.Add(m);
            }
            return string.Join(" → ", parts);
        }

        /// <summary>
        /// Chỉ máy gửi xử lý hàng đợi (mỗi máy chạy được một phần mềm), nên lúc vừa nhận việc gửi, dòng còn "đang gửi" là của
        /// lần chạy trước bị đóng giữa chừng: trả về chờ gửi ngay, không đợi hết 5 phút.
        /// </summary>
        void RequeueInterrupted()
        {
            int n = db.Execute("update tbl_notify_queue set status = 0, next_attempt_at = now() where status = 1");
            if (n > 0) AppLog.Add(LogType.Info, LogModule.Notify, "Gửi lại thông báo đang gửi dở từ lần chạy trước", data: new { count = n });
        }

        /// <summary>Một luồng gửi của một kênh: gửi lần lượt đến khi hết tin chờ rồi nghỉ.</summary>
        void SendLoop(string channel)
        {
            // cảnh báo bộ IO phải phát ngay sau sự kiện
            int idleMs = channel == IoModuleChannel.ChannelName ? 250 : TickMs;
            while (!stop)
            {
                bool sent = false;
                try
                {
                    if (isSender) sent = SendNext(channel);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Notify, "Lỗi NotifyService", ex, new { channel });
                }
                if (!sent) Thread.Sleep(idleMs);
            }
        }

        /// <summary>Lấy và gửi một tin chờ của kênh; false nếu không còn tin.</summary>
        bool SendNext(string channel)
        {
            // Lấy từng dòng một: đóng phần mềm giữa chừng thì chỉ dòng đang gửi bị dở. Dòng "đang gửi" quá 5 phút được lấy lại.
            var item = db.Query<NotifyItem>(@"update tbl_notify_queue set status = 1, locked_at = now(), attempts = attempts + 1
                                              where id = (select id from tbl_notify_queue
                                                          where ((status = 0 and next_attempt_at <= now())
                                                                 or (status = 1 and locked_at < now() - interval '5 minutes'))
                                                            and channel = @channel
                                                          order by id limit 1 for update skip locked)
                                              returning id, source, channel, to_address, subject, body, image_path, attempts, alert_type,
                                                        extract(epoch from now() - created_at)::int as age_seconds",
                new { channel }).FirstOrDefault();
            if (item == null) return false;

            int maxAttempts = Math.Max(1, db.Scalar<int?>("select max_attempts from tbl_notify_settings where id = 0") ?? 3);
            try
            {
                INotifyChannel ch;
                if (!channels.TryGetValue(item.Channel ?? "", out ch)) throw new NotifyPermanentException("Kênh không hỗ trợ: " + item.Channel);
                string cfg = STM_AnNinh.Forms.Setup.Notifications.NotifyConfigStore.GetForSend(db, ch.Name);
                // Ảnh có thể ở máy xử lý khác: lấy về máy này trước; không lấy được thì vẫn gửi chữ
                lock (imageLock) item.ImagePath = NotifyQueue.ImageForSend(item.ImagePath);
                ch.Send(item, cfg);
                db.Execute("update tbl_notify_queue set status = 2, sent_at = now(), last_error = null where id = @id", new { id = item.Id });
                AppLog.Add(LogType.Info, LogModule.Notify, "Đã gửi thông báo", data: new { id = item.Id, channel = item.Channel, source = item.Source, waitedSeconds = item.AgeSeconds });
            }
            catch (Exception ex)
            {
                string full = ErrorText(ex);
                // bảng hàng đợi hiện trên màn hình nhật ký gửi: chỉ lưu câu người dùng đọc được, chi tiết đã vào log ở dưới
                string shown = UserError.Text(ex);
                string err = shown.Length > 480 ? shown.Substring(0, 480) : shown;
                bool final = ex is NotifyPermanentException || item.Attempts >= maxAttempts;
                AppLog.Add(LogType.Warning, LogModule.Notify, "NotifyService: gửi thất bại", data: new { id = item.Id, channel = item.Channel, attempts = item.Attempts, error = full });
                if (final)
                    db.Execute("update tbl_notify_queue set status = 3, last_error = @err where id = @id", new { id = item.Id, err });
                else
                    db.Execute("update tbl_notify_queue set status = 0, last_error = @err, next_attempt_at = now() + make_interval(secs => @wait) where id = @id",
                        new { id = item.Id, err, wait = (double)(60 * item.Attempts) });
            }
            return true;
        }

        #endregion
    }
}
