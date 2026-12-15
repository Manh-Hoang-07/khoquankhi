using System;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Data.Maintenance
{
    /// <summary>Bảo trì dữ liệu sự kiện: dọn bảng tạm, tạo trước và xóa partition.</summary>
    public static class DataMaintenance
    {
        public static void Run()
        {
            try
            {
                var events = AppState.configs.Repo.Events;

                // Xóa dữ liệu các bảng tạm của những ngày trước và tạo trước partition 12 tháng cho các bảng sự kiện
                events.CleanTempBefore(DateTime.Today);
                events.CreatePartitions(12);

                int deleted = events.DropExpiredPartitions();
                if (deleted > 0)
                    AppLog.Add(LogType.Info, LogModule.Db, "Đã xóa partition sự kiện quá hạn lưu (tbl_options.event_retention_months)", data: new { daXoa = deleted });

                int purged = AppState.configs.Repo.Logs.PurgeExpired();
                if (purged > 0)
                {
                    AppLog.Add(LogType.Info, LogModule.Db, "Đã xóa nhật ký hoạt động quá hạn lưu (tbl_options.log_retention_months)", data: new { daXoa = purged });
                    ActivityLog.Record("data", "log.purge", "Xóa nhật ký hoạt động quá hạn lưu: " + purged + " dòng", detail: new { rows = purged });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Lỗi trong DataMaintenance.Run", ex);
            }
        }
    }
}
