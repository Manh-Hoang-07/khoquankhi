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
    /// <summary>Trạng thái của một thiết bị (bộ IO, điểm báo động, camera) trong bản tin của Server: 0 chưa biết, 1 có cảnh báo, 2 bình thường.</summary>
    public class MQTT_TrangThaiThietBi
    {
        public string ten { get; set; }
        public string ip { get; set; }
        public int trangThai { get; set; }
    }

    public class MQTT_TuKyThuat_Object
    {
        // Constructor
        public MQTT_TuKyThuat_Object()
        {
            thoiGian = DateTime.Now;
            isCoCanhBao = false;
            boIO = new List<MQTT_TrangThaiThietBi>();
            baoDong = new List<MQTT_TrangThaiThietBi>();
            cam = new List<MQTT_TrangThaiThietBi>();
            trangThaiAdam = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong1 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong2 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong3 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong4 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiBaoDong5 = 0;//0-khởi tạo, 1-có cảnh báo, 2-không cảnh báo
            trangThaiCam1 = 0;
            trangThaiCam2 = 0;
            trangThaiCam3 = 0;
            trangThaiCam4 = 0;
            trangThaiCam5 = 0;
            trangThaiCam6 = 0;
        }
        public DateTime thoiGian { get; set; }
        public bool isCoCanhBao { get; set; }
        public int trangThaiAdam { get; set; }

        // Danh sách đầy đủ do Server gửi (số lượng tùy ý), cùng thứ tự với cấu hình tủ
        public List<MQTT_TrangThaiThietBi> boIO { get; set; }
        public List<MQTT_TrangThaiThietBi> baoDong { get; set; }
        public List<MQTT_TrangThaiThietBi> cam { get; set; }

        // Các trường cũ (5 báo động đầu, 6 camera đầu): dùng khi nhận bản tin của Server đời cũ chưa có danh sách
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

