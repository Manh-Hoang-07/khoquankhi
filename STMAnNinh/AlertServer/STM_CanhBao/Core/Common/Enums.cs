using System;
using System.Collections.Generic;
using System.Text;

namespace STM_CanhBao.Core.Common
{
    // Loai giám sát
    public enum TenLoaiGiamSat
    {
        TocDo = 1,
        //DenDo = 2,
        DungDo = 3,
        TramThuPhi = 4
    }

    // Get loại giám sát
    public class TenLoaiGiamSats
    {
        public static TenLoaiGiamSat GetType(string tenLoaiGiamSat)
        {
            return (TenLoaiGiamSat)Enum.Parse(typeof(TenLoaiGiamSat), tenLoaiGiamSat, true);
        }

        public static TenLoaiGiamSat GetType(int index)
        {
            return (TenLoaiGiamSat)index;
        }
    }

    public class MQTTCauHinh
    {
        // Constructor
        public MQTTCauHinh()
        {
            isSuDungMQTT = true;
            serverIP = "127.0.0.1";
            serverPort = 1883;
        }

        public bool isSuDungMQTT { get; set; }
        public string serverIP { get; set; }
        public int serverPort { get; set; }
    }
    /// <summary>Trạng thái của một thiết bị (bộ IO, điểm báo động, camera): 0 chưa biết/không đọc được, 1 có cảnh báo, 2 bình thường.</summary>
    public class MQTT_TrangThaiThietBi
    {
        public string ten { get; set; }
        public string ip { get; set; }
        public int trangThai { get; set; }
        /// <summary>Kết nối: 0 chưa biết, 1 mất kết nối, 2 kết nối được (ping/poll).</summary>
        public int ketNoi { get; set; }
        /// <summary>Hoạt động: 0 chưa đủ dữ liệu kết luận, 1 có tín hiệu lỗi, 2 đang hoạt động có bằng chứng (frame/poll/state).</summary>
        public int hoatDong { get; set; }
        /// <summary>Bằng chứng gần nhất: "Frame cuối 17:42:10", "Poll cuối ...", "Heartbeat ...". Null nếu chưa có.</summary>
        public string bangChung { get; set; }
    }

    public class MQTT_TuKyThuat_Object
    {
        // Constructor
        public MQTT_TuKyThuat_Object()
        {
            thoiGian = DateTime.Now;
            isCoCanhBao = false;
            trangThaiAdam = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            boIO = new List<MQTT_TrangThaiThietBi>();
            baoDong = new List<MQTT_TrangThaiThietBi>();
            cam = new List<MQTT_TrangThaiThietBi>();
            trangThaiBaoDong1 = 0;
            trangThaiBaoDong2 = 0;
            trangThaiBaoDong3 = 0;
            trangThaiBaoDong4 = 0;
            trangThaiBaoDong5 = 0;
            trangThaiCam1 = 0;
            trangThaiCam2 = 0;
            trangThaiCam3 = 0;
            trangThaiCam4 = 0;
            trangThaiCam5 = 0;
            trangThaiCam6 = 0;
        }
        public DateTime thoiGian { get; set; }
        public bool isCoCanhBao { get; set; }
        /// <summary>Tổng hợp các bộ IO của tủ: 0 chưa biết, 1 có bộ IO mất kết nối, 2 tất cả kết nối tốt.</summary>
        public int trangThaiAdam { get; set; }

        // Danh sách đầy đủ (số lượng tùy ý): bộ IO, điểm báo động, camera
        public List<MQTT_TrangThaiThietBi> boIO { get; set; }
        public List<MQTT_TrangThaiThietBi> baoDong { get; set; }
        public List<MQTT_TrangThaiThietBi> cam { get; set; }

        // Các trường cũ (5 báo động đầu, 6 camera đầu) giữ lại để nơi nhận cũ vẫn đọc được
        public int trangThaiBaoDong1 { get; set; }
        public int trangThaiBaoDong2 { get; set; }
        public int trangThaiBaoDong3 { get; set; }
        public int trangThaiBaoDong4 { get; set; }
        public int trangThaiBaoDong5 { get; set; }
        public int trangThaiCam1 { get; set; }
        public int trangThaiCam2 { get; set; }
        public int trangThaiCam3 { get; set; }
        public int trangThaiCam4 { get; set; }
        public int trangThaiCam5 { get; set; }
        public int trangThaiCam6 { get; set; }

        /// <summary>Điền các trường cũ từ danh sách mới.</summary>
        public void DongBoTruongCu()
        {
            trangThaiBaoDong1 = baoDong.Count > 0 ? baoDong[0].trangThai : 0;
            trangThaiBaoDong2 = baoDong.Count > 1 ? baoDong[1].trangThai : 0;
            trangThaiBaoDong3 = baoDong.Count > 2 ? baoDong[2].trangThai : 0;
            trangThaiBaoDong4 = baoDong.Count > 3 ? baoDong[3].trangThai : 0;
            trangThaiBaoDong5 = baoDong.Count > 4 ? baoDong[4].trangThai : 0;
            trangThaiCam1 = cam.Count > 0 ? cam[0].trangThai : 0;
            trangThaiCam2 = cam.Count > 1 ? cam[1].trangThai : 0;
            trangThaiCam3 = cam.Count > 2 ? cam[2].trangThai : 0;
            trangThaiCam4 = cam.Count > 3 ? cam[3].trangThai : 0;
            trangThaiCam5 = cam.Count > 4 ? cam[4].trangThai : 0;
            trangThaiCam6 = cam.Count > 5 ? cam[5].trangThai : 0;
        }
    }

    /// <summary>Một dòng trạng thái ổ đĩa của máy tính giám sát.</summary>
    public class DiskLine
    {
        public string text { get; set; }
        public bool warning { get; set; }
    }

    public class MQTT_MayTinh_Object
    {
        // Constructor
        public MQTT_MayTinh_Object()
        {
            thoiGian = DateTime.Now;
            isCoCanhBao = false;
            trangThaiIP = 0;
            cpu = "";
            ram = "";
            download = "";
            upload = "";
            ssd = "";
            data = "";
            phanMem1 = "";
            phanMem2 = "";
            phanMem3 = "";
        }
        public DateTime thoiGian { get; set; }
        public bool isCoCanhBao { get; set; }
        public int trangThaiIP { get; set; }
        /// <summary>Hoạt động của máy (do CMS-AIS báo lên tbl_machine_health): 0 chưa biết, 1 mất hình/không làm việc, 2 đang hoạt động.</summary>
        public int hoatDong { get; set; }
        /// <summary>Bằng chứng gần nhất: "Heartbeat 17:44:05", "Frame cuối 17:42:10", "10/12 camera có hình". Null nếu chưa có.</summary>
        public string bangChung { get; set; }
        public string cpu { get; set; }
        public string ram { get; set; }
        public string download { get; set; }
        public string upload { get; set; }
        public string ssd { get; set; }
        public string data { get; set; }
        public List<DiskLine> disks { get; set; }   // mọi ổ đĩa; null nếu máy dùng phần mềm giám sát bản cũ
        public string phanMem1 { get; set; }
        public string phanMem2 { get; set; }
        public string phanMem3 { get; set; }



    }
}

