namespace STM_KhaiThac_AnNinh.Core.Common
{
    /// <summary>
    /// Trạng thái dùng chung của cả ứng dụng (một bản duy nhất): kho cấu hình.
    /// Đặt ở Core để các tầng dưới (Data, Models, Integration, Controls...) không phải phụ thuộc lên MainForm.
    /// </summary>
    public static class AppState
    {
        public static Configuration configs = new Configuration();
    }
}
