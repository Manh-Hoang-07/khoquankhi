using STM_KhaiThac_AnNinh.Data.Connection;
namespace STM_KhaiThac_AnNinh.Core.Common
{
    /// <summary>
    /// Trạng thái dùng chung của cả ứng dụng (một bản duy nhất): kho cấu hình.
    /// Đặt ở Core để các tầng dưới (Data, Models, Integration, Controls...) không phải phụ thuộc lên MainForm.
    /// </summary>
    public static class AppState
    {
        // Giữ hàm tạo tĩnh rỗng: không có nó (beforefieldinit), .NET tạo configs ngay khi JIT một hàm có nhắc tới AppState,
        // kể cả nhánh không chạy. Configuration() kết nối CSDL và thoát phần mềm nếu lỗi.
        static AppState() { }

        public static Configuration configs = new Configuration();

        /// <summary>CSDL chính (kết nối do Configuration tạo lúc khởi động).</summary>
        public static AppDatabase Database { get { return configs.Database; } }
    }
}
