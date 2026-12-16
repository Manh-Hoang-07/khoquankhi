using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Users;

namespace STM_AnNinh.Core.Logging
{
    /// <summary>
    /// Nhật ký hoạt động của người dùng (bảng tbl_logs), khác với AppLog là log kỹ thuật.
    /// Ghi nền: gọi Record() không chờ CSDL; không ghi được thì giữ trong logs\activity_pending.jsonl rồi ghi bù khi có kết nối.
    /// Trước khi thoát gọi <see cref="Flush"/> để dòng cuối (đăng xuất, thoát chương trình) kịp vào CSDL.
    /// </summary>
    public static class ActivityLog
    {
        /// <summary>Phần mềm ghi (cột module): anninh_xuly = CMS-AIS, anninh_khaithac = Khai thác.</summary>
        public const string ModuleName = STM_AnNinh.Core.Security.AccessManager.AppModule;

        public const string Ok = "ok";
        public const string Fail = "fail";
        public const string Denied = "denied";

        /// <summary>Ghi thao tác của người dùng hiện tại, chỉ có mô tả (dùng cho chỗ ghi cũ; chỗ mới dùng <see cref="Record"/>).</summary>
        public static bool Write(string description)
        {
            Record(null, null, description);
            return true;
        }

        /// <summary>
        /// Ghi một thao tác của người dùng đang đăng nhập.
        /// category: nhóm (auth, app, user, employee, report...); action: mã dạng resource.action (auth.login, report.export...);
        /// permission: mã quyền đã kiểm tra (nếu có); target: đối tượng tác động; detail: object bất kỳ, lưu dạng JSON.
        /// asLogin: ghi cho tên đăng nhập này thay vì người đang đăng nhập (đăng nhập sai chưa có người dùng).
        /// </summary>
        public static void Record(string category, string action, string description,
            string target = null, string permission = null, string result = Ok, object detail = null, string asLogin = null)
        {
            try
            {
                Enqueue(Build(category, action, description, target, permission, result, detail, asLogin));
            }
            catch (Exception ex)
            {
                try { AppLog.Add(LogType.Error, LogModule.Db, "ActivityLog.Record lỗi", ex); } catch { }
            }
        }

        // Mở màn hình: bấm liên tiếp cùng một mục trong 2 giây chỉ ghi một dòng
        static string lastScreen = "";
        static DateTime lastScreenAt = DateTime.MinValue;

        /// <summary>Ghi mở một màn hình chức năng (menu); permission = quyền cần có để vào (nếu biết).</summary>
        public static void RecordScreen(string name, string permission = null)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            name = name.Trim();
            lock (startLock)
            {
                if (name == lastScreen && DateTime.Now - lastScreenAt < TimeSpan.FromSeconds(2)) return;
                lastScreen = name;
                lastScreenAt = DateTime.Now;
            }
            Record("screen", "screen.open", "Mở màn hình: " + name, target: name, permission: permission);
        }

        /// <summary>Ghi lần tìm / xem báo cáo trong form báo cáo (khoảng thời gian và bộ lọc đã chọn).</summary>
        public static void RecordReportView(Form form, DateTime from, DateTime to, string permission = null, object filters = null)
        {
            string name = form != null && !string.IsNullOrWhiteSpace(form.Text) ? form.Text.Trim() : (form != null ? form.GetType().Name : "");
            Record("report", "report.view",
                "Xem báo cáo: " + name + " (" + from.ToString("dd/MM/yyyy HH:mm") + " - " + to.ToString("dd/MM/yyyy HH:mm") + ")",
                target: name, permission: permission, detail: new { from = from, to = to, filters = filters });
        }

        /// <summary>Ghi xuất báo cáo ra file (gọi từ bộ xuất báo cáo dùng chung).</summary>
        public static void RecordExport(string title, string format, int rows, string path)
        {
            Record("report", "report.export", "Xuất báo cáo: " + title + " (" + format + ", " + rows + " dòng)",
                target: title, permission: "report.export", detail: new { format = format, rows = rows, file = path });
        }

        /// <summary>So sánh hai đối tượng cùng kiểu, trả các thuộc tính (kiểu đơn giản) khác nhau dạng tên -> { old, new }. Mật khẩu, khóa, token được che.</summary>
        public static Dictionary<string, object> Diff(object before, object after)
        {
            var changes = new Dictionary<string, object>();
            if (before == null || after == null) return changes;
            try
            {
                foreach (var p in after.GetType().GetProperties())
                {
                    if (!p.CanRead || p.GetIndexParameters().Length > 0 || !IsSimple(p.PropertyType)) continue;
                    object a = p.GetValue(before, null), b = p.GetValue(after, null);
                    if (Equals(a, b)) continue;
                    bool secret = IsSecretName(p.Name);
                    changes[p.Name] = new { before = secret ? "***" : Show(a), after = secret ? "***" : Show(b) };
                    if (changes.Count >= 60) break;
                }
            }
            catch { }
            return changes;
        }

        static bool IsSimple(Type t)
        {
            t = Nullable.GetUnderlyingType(t) ?? t;
            return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) || t == typeof(DateTime);
        }

        static bool IsSecretName(string name)
        {
            string n = name.ToLowerInvariant();
            return n.Contains("pass") || n.Contains("secret") || n.Contains("token") || n.EndsWith("key") || n.Contains("matkhau");
        }

        static string Show(object v)
        {
            string s = v == null ? "" : Convert.ToString(v);
            return s.Length > 200 ? s.Substring(0, 200) : s;
        }

        // File cờ: có mặt = chương trình đang chạy. Lần khởi động sau còn thấy cờ nghĩa là lần trước không thoát bình thường
        // (tắt bằng Task Manager, mất điện, treo máy).
        static string RunningFlag
        {
            get { return Path.Combine(Application.StartupPath, "logs", "activity_running.flag"); }
        }

        /// <summary>Ghi khởi động chương trình (gọi một lần khi giao diện chính đã lên).</summary>
        public static void RecordStart()
        {
            try
            {
                string flag = RunningFlag;
                bool abnormal = File.Exists(flag);
                Directory.CreateDirectory(Path.GetDirectoryName(flag));
                File.WriteAllText(flag, DateTime.Now.ToString("o"));
                if (abnormal)
                    Record("app", "app.abnormal_exit", "Lần chạy trước kết thúc bất thường (không thoát bình thường)", result: Fail);
            }
            catch { }
            Record("app", "app.start", "Khởi động chương trình", detail: new { machine = Environment.MachineName });
        }

        /// <summary>Ghi thoát chương trình và chờ ghi xong; restart = thoát để khởi động lại (đổi ngôn ngữ, tự phục hồi lỗi).</summary>
        public static void RecordStop(bool restart)
        {
            Record("app", "app.stop", restart ? "Đóng chương trình để khởi động lại" : "Thoát chương trình", detail: new { restart });
            Flush(3000);
            try { File.Delete(RunningFlag); } catch { }
        }

        /// <summary>Chờ ghi hết hàng đợi (tối đa timeoutMs), gọi khi thoát chương trình hoặc đăng xuất.</summary>
        public static void Flush(int timeoutMs)
        {
            var sw = Stopwatch.StartNew();
            while (Interlocked.CompareExchange(ref pending, 0, 0) > 0 && sw.ElapsedMilliseconds < timeoutMs)
                Thread.Sleep(20);
        }

        #region dựng dòng log
        static LogEntry Build(string category, string action, string description, string target, string permission, string result, object detail, string asLogin)
        {
            Configuration configs = DatabaseReady ? AppState.configs : null;
            User user = AccessManager.currentUser;
            bool self = asLogin == null && user != null;

            string roleCode = "", roleName = "";
            if (self) RoleOf(user.IdNhomUser, out roleCode, out roleName);

            return new LogEntry
            {
                ComputerIp = Cut(configs != null ? configs.thisComputerIP : "", 50),
                At = DateTime.Now,
                LoginName = Cut(asLogin ?? (user != null ? user.Login : ""), 50),
                FullName = Cut(self ? user.Name : "", 100),
                Description = description ?? "",
                Module = ModuleName,
                RoleCode = Cut(roleCode, 50),
                RoleName = Cut(roleName, 200),
                Category = Cut(category, 50),
                Action = Cut(action, 100),
                Permission = Cut(permission, 100),
                Target = Cut(target, 255),
                Result = Cut(string.IsNullOrEmpty(result) ? Ok : result, 20),
                Detail = BuildDetail(detail)
            };
        }

        static string Cut(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s.Length <= max ? s : s.Substring(0, max);
        }

        static string BuildDetail(object detail)
        {
            JObject o = null;
            try
            {
                if (detail is string) o = new JObject { { "note", (string)detail } };
                else if (detail != null) o = JObject.FromObject(detail);
            }
            catch { }
            if (o == null) o = new JObject();
            o["ver"] = Application.ProductVersion;
            return o.ToString(Formatting.None);
        }

        // vai trò của người đang đăng nhập, nhớ 1 phút (đổi vai trò hiệu lực ở lần đăng nhập sau nên không cần chính xác từng giây)
        class RoleInfo { public string Code = ""; public string Name = ""; public DateTime Expire; }
        static readonly Dictionary<int, RoleInfo> roles = new Dictionary<int, RoleInfo>();

        static void RoleOf(int roleId, out string code, out string name)
        {
            lock (roles)
            {
                RoleInfo r;
                if (!roles.TryGetValue(roleId, out r) || r.Expire < DateTime.Now)
                {
                    r = new RoleInfo { Expire = DateTime.Now.AddMinutes(1) };
                    try
                    {
                        RoleRecord rec = AppState.configs.Repo.Rbac.GetRole(roleId);
                        if (rec != null) { r.Code = rec.Code ?? ""; r.Name = rec.Name ?? ""; }
                    }
                    catch { r.Expire = DateTime.Now.AddSeconds(30); }   // CSDL lỗi: không hỏi lại liên tục
                    roles[roleId] = r;
                }
                code = r.Code;
                name = r.Name;
            }
        }
        #endregion

        #region ghi nền
        static readonly BlockingCollection<LogEntry> queue = new BlockingCollection<LogEntry>(5000);
        static readonly object startLock = new object();
        static readonly object fileLock = new object();
        static Thread worker;
        static int pending;

        static void Enqueue(LogEntry e)
        {
            EnsureWorker();
            Interlocked.Increment(ref pending);
            if (!queue.TryAdd(e))
            {
                Interlocked.Decrement(ref pending);
                SaveToFile(e);   // hàng đợi đầy (CSDL treo lâu)
            }
        }

        static void EnsureWorker()
        {
            if (worker != null) return;
            lock (startLock)
            {
                if (worker != null) return;
                worker = new Thread(Run) { IsBackground = true, Name = "ActivityLog" };
                worker.Start();
            }
        }

        static void Run()
        {
            DateTime lastReplay = DateTime.MinValue;
            while (true)
            {
                LogEntry e;
                if (queue.TryTake(out e, 30000))
                {
                    try { WriteDb(e); }
                    catch (Exception ex)
                    {
                        SaveToFile(e);
                        try { AppLog.Add(LogType.Warning, LogModule.Db, "Chưa ghi được nhật ký hoạt động, giữ lại để ghi bù", ex); } catch { }
                    }
                    finally { Interlocked.Decrement(ref pending); }
                }
                if (DateTime.Now - lastReplay > TimeSpan.FromSeconds(30))
                {
                    lastReplay = DateTime.Now;
                    try { Replay(); } catch { }
                }
            }
        }

        // AppState.configs tự kết nối CSDL ở lần chạm đầu và thoát phần mềm nếu lỗi: chỉ dùng sau khi DatabaseBootstrap xong
        static bool DatabaseReady
        {
            get { return STM_AnNinh.Core.Startup.DatabaseBootstrap.Current != null; }
        }

        static void WriteDb(LogEntry e)
        {
            Configuration configs = DatabaseReady ? AppState.configs : null;
            if (configs == null || configs.Repo == null) throw new InvalidOperationException("Chưa kết nối CSDL");
            configs.Repo.Logs.Write(e);
        }
        #endregion

        #region giữ tạm khi CSDL lỗi
        static string PendingFile
        {
            get { return Path.Combine(Application.StartupPath, "logs", "activity_pending.jsonl"); }
        }

        static void SaveToFile(LogEntry e)
        {
            try
            {
                lock (fileLock)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(PendingFile));
                    File.AppendAllText(PendingFile, JsonConvert.SerializeObject(e) + Environment.NewLine);
                }
            }
            catch { }
        }

        // Ghi bù các dòng đã giữ trong file; dòng nào vẫn lỗi (CSDL chưa lên) thì dừng và giữ lại phần còn lại.
        static void Replay()
        {
            lock (fileLock)
            {
                string path = PendingFile;
                if (!File.Exists(path)) return;
                string[] lines = File.ReadAllLines(path);
                int done = 0;
                for (; done < lines.Length; done++)
                {
                    if (lines[done].Trim().Length == 0) continue;
                    LogEntry e;
                    try { e = JsonConvert.DeserializeObject<LogEntry>(lines[done]); }
                    catch { continue; }   // dòng hỏng: bỏ
                    if (e == null) continue;
                    try { WriteDb(e); }
                    catch { break; }
                }
                if (done >= lines.Length) File.Delete(path);
                else
                {
                    var rest = new List<string>();
                    for (int i = done; i < lines.Length; i++) rest.Add(lines[i]);
                    File.WriteAllLines(path, rest);
                }
            }
        }
        #endregion
    }
}
