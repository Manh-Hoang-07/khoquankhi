namespace STM_KhaiThac_AnNinh.Core.Maps
{
    /// <summary>Một camera vẽ trên bản đồ (tên trường viết thường vì chuyển thẳng sang script của trang).</summary>
    public class CameraPoint
    {
        /// <summary>Vị trí của camera trong danh sách của form, trả về khi bấm đúp hoặc khoanh vùng.</summary>
        public int index;
        public double lat, lng;
        public string title;
        /// <summary>Ảnh biểu tượng dạng data URL.</summary>
        public string icon;
        /// <summary>Biểu tượng cho bản đồ Google.</summary>
        [Newtonsoft.Json.JsonIgnore]
        public System.Drawing.Bitmap bitmap;
    }
}