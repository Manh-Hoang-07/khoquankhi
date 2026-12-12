using STM_AnNinh.Core.Storage;

namespace STM_AnNinh.Core.Common
{
    /// <summary>
    /// Trạng thái dùng chung của cả ứng dụng (một bản duy nhất): kho cấu hình và bộ dọn thư mục.
    /// Đặt ở Core để các tầng dưới (Cameras, Controls, Integration...) không phải phụ thuộc lên MainForm.
    /// </summary>
    public static class AppState
    {
        public static Configuration configs = new Configuration();

        public static RecycleController recycleController = new RecycleController();
    }
}
