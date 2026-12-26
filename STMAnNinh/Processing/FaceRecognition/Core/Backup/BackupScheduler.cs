using System;
using System.Linq;
using System.Threading;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Backup
{
    /// <summary>
    /// Lịch sao lưu tự động trên luồng nền. Mỗi phút xem đã có bản tự động cho mốc giờ gần nhất chưa, chưa có thì chạy,
    /// nên máy tắt đúng giờ hẹn sẽ chạy bù khi mở lại. Trạng thái suy từ các file đã có, không lưu riêng.
    /// </summary>
    public static class BackupScheduler
    {
        static readonly TimeSpan RetryAfterFailure = TimeSpan.FromMinutes(30);
        static readonly TimeSpan StaleAfter = TimeSpan.FromDays(2);
        static Timer timer;
        static int running;
        static DateTime retryAt = DateTime.MinValue;
        static string lastError;

        /// <summary>Câu cảnh báo để hiện cho người dùng; rỗng là không có gì cần báo.</summary>
        public static string Warning { get; private set; } = "";

        public static void Start()
        {
            if (timer != null) return;
            timer = new Timer(_ => Tick(), null, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1));
        }

        /// <summary>Gọi sau khi đổi thiết lập: bỏ thời gian chờ thử lại.</summary>
        public static void Reset()
        {
            retryAt = DateTime.MinValue;
            lastError = null;
            Warning = "";
        }

        /// <summary>Mốc hẹn gần nhất đã đến (hôm nay hoặc hôm qua).</summary>
        public static DateTime LastSlot(DateTime now, BackupSettings s)
        {
            DateTime slot = now.Date.AddHours(s.Hour).AddMinutes(s.Minute);
            return slot <= now ? slot : slot.AddDays(-1);
        }

        public static void Tick()
        {
            if (Interlocked.Exchange(ref running, 1) == 1) return;
            try
            {
                ConnectionConfig cfg = DatabaseBootstrap.Current;
                if (cfg == null) return;
                BackupSettings s = BackupSettings.Load();
                if (!s.Enabled) { Warning = ""; return; }

                DateTime now = DateTime.Now;
                BackupFile last = BackupService.List(s.Folder, cfg.Database).FirstOrDefault(x => x.Kind == BackupKind.Auto);
                if ((last == null || last.At < LastSlot(now, s)) && now >= retryAt)
                {
                    try
                    {
                        string warning;
                        last = BackupService.Create(cfg, s, BackupKind.Auto, out warning);
                        lastError = warning;
                        ActivityLog.Record("system", "system.backup", "Sao lưu CSDL tự động", target: last.Path,
                            detail: new { size = last.Size, warning }, asLogin: "");
                    }
                    catch (BackupBusyException)
                    {
                        return;
                    }
                    catch (Exception ex)
                    {
                        lastError = UserError.Text(ex);
                        retryAt = now + RetryAfterFailure;
                        AppLog.Add(LogType.Error, LogModule.Db, "Sao lưu CSDL tự động lỗi", ex);
                        ActivityLog.Record("system", "system.backup", "Sao lưu CSDL tự động lỗi", result: ActivityLog.Fail,
                            detail: new { error = ex.Message }, asLogin: "");
                    }
                }

                if (!string.IsNullOrEmpty(lastError))
                    Warning = "Sao lưu CSDL: " + lastError;
                else if (last != null && now - last.At > StaleAfter)
                    Warning = "Sao lưu CSDL: chưa có bản mới từ " + last.At.ToString("dd/MM/yyyy HH:mm");
                else
                    Warning = "";
            }
            catch (Exception ex)
            {
                Warning = "Sao lưu CSDL: " + UserError.Text(ex);
                AppLog.Add(LogType.Error, LogModule.Db, "BackupScheduler lỗi", ex);
            }
            finally
            {
                Interlocked.Exchange(ref running, 0);
            }
        }
    }
}
