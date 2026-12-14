using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using Serilog.Events;

namespace STM_KhaiThac_AnNinh.Core.Logging
{
    public enum LogType { Debug, Info, Warning, Error, Fatal }

    public enum LogModule { App, Camera, AI, Db, Mqtt, Api, Io, UI, Storage, Notify }

    /// <summary>
    /// Ghi log ra file, mỗi sự kiện một object JSON trên một dòng:
    /// logs\app\app_yyyyMMdd.jsonl (mọi mức) và logs\error\error_yyyyMMdd.jsonl (Error, Fatal).
    /// Việc ghi chạy ở luồng riêng nên nơi gọi không phải chờ đĩa; riêng Fatal ghi ngay trên luồng gọi.
    /// Nhật ký thao tác trong CSDL (tbl_logs) là phần khác, không đi qua đây.
    /// </summary>
    public static class AppLog
    {
        private const int QueueCapacity = 10000;

        private class Entry
        {
            public DateTimeOffset Time;
            public LogType Level;
            public LogModule Module;
            public int Thread;
            public string Message;
            public Exception Exception;
            public object Data;
        }

        private static readonly object writeLock = new object();
        private static ConcurrentQueue<Entry> queue;
        private static readonly AutoResetEvent hasEntry = new AutoResetEvent(false);
        private static volatile bool closing;
        private static Thread worker;
        private static Serilog.Core.Logger writer;
        private static LogType minimumLevel = LogType.Info;
        private static int dropped;

        /// <summary>Mức thấp nhất được ghi; app này đặt theo khóa logLevel trong appsettings.json.</summary>
        public static LogType MinimumLevel
        {
            get { return minimumLevel; }
            set { minimumLevel = value; }
        }

        /// <summary>
        /// Gọi một lần ở đầu Program.Main. Chưa gọi thì Add không làm gì (trình thiết kế của Visual Studio).
        /// configFile\logging.json (chưa có thì tự tạo với giá trị mặc định): { "appDays": 30, "errorDays": 90, "maxFileMB": 50 }
        /// </summary>
        public static void Init()
        {
            if (writer != null) return;
            try
            {
                int appDays = 30, errorDays = 90, maxFileMb = 50;
                string configError = null;
                try
                {
                    string config = Path.Combine(Application.StartupPath, "configFile", "logging.json");
                    if (!File.Exists(config))
                    {
                        // tạo sẵn để người cài đặt thấy các mục chỉnh được (mức log chỉnh ở appsettings.json, khóa logLevel)
                        Directory.CreateDirectory(Path.GetDirectoryName(config));
                        File.WriteAllText(config, "{\r\n  \"appDays\": " + appDays + ",\r\n  \"errorDays\": " + errorDays + ",\r\n  \"maxFileMB\": " + maxFileMb + "\r\n}\r\n", new UTF8Encoding(false));
                    }
                    if (File.Exists(config))
                    {
                        JObject root = JObject.Parse(File.ReadAllText(config, Encoding.UTF8));
                        LogType level;
                        if (Enum.TryParse((string)root["minLevel"], true, out level)) minimumLevel = level;
                        appDays = Math.Max(1, (int?)root["appDays"] ?? appDays);
                        errorDays = Math.Max(1, (int?)root["errorDays"] ?? errorDays);
                        maxFileMb = Math.Max(1, (int?)root["maxFileMB"] ?? maxFileMb);
                    }
                }
                catch (Exception ex) { configError = ex.Message; }

                string folder = Path.Combine(Application.StartupPath, "logs");
                long maxBytes = maxFileMb * 1024L * 1024L;
                writer = new LoggerConfiguration()
                    .MinimumLevel.Verbose()
                    .WriteTo.File(Path.Combine(folder, "app", "app_.jsonl"), outputTemplate: "{Line:l}{NewLine}",
                        rollingInterval: RollingInterval.Day, fileSizeLimitBytes: maxBytes, rollOnFileSizeLimit: true,
                        retainedFileCountLimit: null, retainedFileTimeLimit: TimeSpan.FromDays(appDays))
                    .WriteTo.File(Path.Combine(folder, "error", "error_.jsonl"), restrictedToMinimumLevel: LogEventLevel.Error,
                        outputTemplate: "{Line:l}{NewLine}",
                        rollingInterval: RollingInterval.Day, fileSizeLimitBytes: maxBytes, rollOnFileSizeLimit: true,
                        retainedFileCountLimit: null, retainedFileTimeLimit: TimeSpan.FromDays(errorDays))
                    .CreateLogger();

                queue = new ConcurrentQueue<Entry>();
                worker = new Thread(WriteQueued) { IsBackground = true, Name = "AppLog" };
                worker.Start();
                AppDomain.CurrentDomain.ProcessExit += (s, e) => Shutdown();

                if (configError != null)
                    Add(LogType.Warning, LogModule.App, "Không đọc được logging.json, dùng mặc định", data: new { error = configError });
            }
            catch
            {
                // lỗi của việc ghi log không được làm phần mềm dừng
                writer = null;
                queue = null;
            }
        }

        /// <param name="message">Câu mô tả cố định; số liệu thay đổi đưa vào data.</param>
        /// <param name="data">Đối tượng ẩn danh chỉ gồm số, chuỗi: new { cameraId = 5, api = url }.</param>
        public static void Add(LogType level, LogModule module, string message, Exception ex = null, object data = null)
        {
            ConcurrentQueue<Entry> q = queue;
            if (q == null || level < minimumLevel) return;
            try
            {
                var entry = new Entry
                {
                    Time = DateTimeOffset.Now,
                    Level = level,
                    Module = module,
                    Thread = Environment.CurrentManagedThreadId,
                    Message = message,
                    Exception = ex,
                    Data = data
                };

                if (level == LogType.Fatal)
                {
                    // phần mềm có thể sập ngay sau đó: ghi hết hàng đợi rồi ghi dòng này
                    lock (writeLock)
                    {
                        WriteWaiting();
                        Write(entry);
                    }
                }
                else if (closing || q.Count >= QueueCapacity)
                {
                    Interlocked.Increment(ref dropped);
                }
                else
                {
                    q.Enqueue(entry);
                    hasEntry.Set();
                }
            }
            catch
            {
            }
        }

        /// <summary>Ghi nốt hàng đợi và đóng file.</summary>
        public static void Shutdown()
        {
            try
            {
                if (queue == null || closing) return;
                closing = true;
                hasEntry.Set();
                if (worker.Join(1500))
                {
                    lock (writeLock) writer.Dispose();
                }
            }
            catch
            {
            }
        }

        private static void WriteQueued()
        {
            while (true)
            {
                hasEntry.WaitOne();
                lock (writeLock) WriteWaiting();
                if (closing) return;
            }
        }

        // chỉ gọi khi đang giữ writeLock: lấy ra và ghi trong cùng một khóa thì thứ tự không bị đảo
        private static void WriteWaiting()
        {
            Entry entry;
            while (queue.TryDequeue(out entry)) Write(entry);

            int lost = Interlocked.Exchange(ref dropped, 0);
            if (lost > 0)
                Write(new Entry
                {
                    Time = DateTimeOffset.Now,
                    Level = LogType.Warning,
                    Module = LogModule.App,
                    Thread = Environment.CurrentManagedThreadId,
                    Message = "Hàng đợi ghi log đầy, đã bỏ bớt",
                    Data = new { count = lost }
                });
        }

        private static void Write(Entry entry)
        {
            try
            {
                writer.Write(ToSerilog(entry.Level), "{Line:l}", Mask(ToJson(entry)));
            }
            catch
            {
            }
        }

        private static string ToJson(Entry entry)
        {
            var line = new JObject
            {
                { "time", entry.Time.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz", CultureInfo.InvariantCulture) },
                { "level", ShortName(entry.Level) },
                { "module", entry.Module.ToString() },
                { "thread", entry.Thread },
                { "message", entry.Message ?? "" }
            };

            if (entry.Data != null)
            {
                try { line.Add("data", JToken.FromObject(entry.Data)); }
                catch (Exception) { line.Add("data", entry.Data.ToString()); }
            }

            if (entry.Exception != null) line.Add("exception", ToJson(entry.Exception, 0));

            return line.ToString(Formatting.None);
        }

        private static JObject ToJson(Exception ex, int depth)
        {
            return new JObject
            {
                { "type", ex.GetType().FullName },
                { "message", ex.Message },
                { "stack", ex.StackTrace },
                { "inner", ex.InnerException != null && depth < 5 ? ToJson(ex.InnerException, depth + 1) : null }
            };
        }

        // mật khẩu trong URL (rtsp://user:pass@host) và trong chuỗi kết nối
        private static readonly Regex urlPassword = new Regex(@"(\b(?:rtsp|rtmp|http|https)://[^/\s:@""]+:)[^/\s""]*@", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex keyPassword = new Regex(@"\b(password|pwd|passwd)=[^;&\s""\\]+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static string Mask(string text)
        {
            return keyPassword.Replace(urlPassword.Replace(text, "$1***@"), "$1=***");
        }

        private static string ShortName(LogType level)
        {
            switch (level)
            {
                case LogType.Debug: return "DBG";
                case LogType.Info: return "INF";
                case LogType.Warning: return "WRN";
                case LogType.Error: return "ERR";
                default: return "FTL";
            }
        }

        private static LogEventLevel ToSerilog(LogType level)
        {
            switch (level)
            {
                case LogType.Debug: return LogEventLevel.Debug;
                case LogType.Info: return LogEventLevel.Information;
                case LogType.Warning: return LogEventLevel.Warning;
                case LogType.Error: return LogEventLevel.Error;
                default: return LogEventLevel.Fatal;
            }
        }
    }
}
