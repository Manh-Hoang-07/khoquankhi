using System;

namespace STM_KhaiThac_AnNinh.Core.Common
{
    /// <summary>Tầng xử lý báo lỗi qua đây thay vì tự hiện hộp thoại.</summary>
    public static class ErrorReporter
    {
        /// <summary>Cách hiện lỗi cho người dùng (gán trong Program.Main); chưa gán thì bỏ qua (lỗi vẫn nằm trong log).</summary>
        public static Action<string> Show;

        public static void Report(string message)
        {
            Show?.Invoke(message);
        }
    }
}
