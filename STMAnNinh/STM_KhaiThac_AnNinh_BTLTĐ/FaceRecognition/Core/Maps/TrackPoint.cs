namespace STM_KhaiThac_AnNinh.Core.Maps
{
    /// <summary>Một điểm của hành trình vẽ trên bản đồ (tên trường viết thường vì chuyển thẳng sang script của trang).</summary>
    public class TrackPoint
    {
        /// <summary>Vị trí của sự kiện trong danh sách của form, trả về khi bấm đúp.</summary>
        public int index;
        /// <summary>Số hiện trên điểm (thứ tự thời gian).</summary>
        public int number;
        public double lat, lng;
        public string title, detail;
    }
}
