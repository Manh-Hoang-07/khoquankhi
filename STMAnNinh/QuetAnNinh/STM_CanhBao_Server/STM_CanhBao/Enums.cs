using System;
using System.Collections.Generic;
using System.Text;

namespace STM_CanhBao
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
    public class MQTT_TuKyThuat_Object
    {
        // Constructor
        public MQTT_TuKyThuat_Object()
        {
            thoiGian = DateTime.Now;
            isCoCanhBao = false;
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
        public string phanMem1 { get; set; }
        public string phanMem2 { get; set; }
        public string phanMem3 { get; set; }



    }
}

