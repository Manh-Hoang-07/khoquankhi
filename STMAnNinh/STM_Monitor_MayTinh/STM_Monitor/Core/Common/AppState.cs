using STM_Monitor.Data.Connection;
using STM_Monitor.Core.Storage;
namespace STM_Monitor.Core.Common
{
    /// <summary>
    /// Trạng thái dùng chung của cả ứng dụng (một bản duy nhất): kho cấu hình.
    /// Đặt ở Core để các tầng dưới (Data, Models, Integration, Controls...) không phải phụ thuộc lên MainForm.
    /// </summary>
    public static class AppState
    {
        public static Configuration configs = new Configuration();
        /// <summary>Kết nối CSDL chính.</summary>
        public static AppDatabase Database { get { return configs.Database; } }
        public static RecycleController recycleController = new RecycleController();
    }
}
