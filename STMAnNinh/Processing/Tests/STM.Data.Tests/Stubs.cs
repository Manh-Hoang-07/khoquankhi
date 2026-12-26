namespace STM_AnNinh.Data.Repository
{
    /// <summary>
    /// Chỗ giữ cho Repositories (RepoMap.cs) khi biên dịch test. Bản thật kéo theo cả tầng báo cáo
    /// (StaticPool, NEST/Elasticsearch) và chưa có test nào dùng.
    /// </summary>
    public sealed class EventReportRepository
    {
        public EventReportRepository(Pg.Db db) { }
    }
}

namespace STM_AnNinh.Core.Logging
{
    public enum LogType { Debug, Info, Warning, Error, Fatal }

    public enum LogModule { App, Camera, AI, Db, Mqtt, Api, Io, UI, Storage, Notify }

    /// <summary>Chỗ giữ cho AppLog: bản thật kéo theo Serilog và ghi file, test không cần log.</summary>
    public static class AppLog
    {
        public static void Add(LogType level, LogModule module, string message, System.Exception ex = null, object data = null) { }
    }
}

namespace STM_AnNinh.Core.Reports
{
    /// <summary>Chỗ giữ cho ReportText (UserError dùng): bản thật chọn ngôn ngữ theo StaticPool, test luôn lấy tiếng Việt.</summary>
    public static class ReportText
    {
        public static string T(string vi, string en) { return vi; }
    }
}
