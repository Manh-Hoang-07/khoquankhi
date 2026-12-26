namespace STM_Monitor.Models.Settings
{
    public class ObjectDongBoThoiGianCam
    {
        public int loaiCam { get; set; }//0-Dahua, 1-hik diget
        public int idCam { get; set; }
        public string linkHTTP { get; set; }
        public string username { get; set; }
        public string password { get; set; }
    }
}
