using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_AnNinh.Models.Mqtt
{
    public class View100CauHinh
    {
        // Constructor
        public View100CauHinh()
        {
            ipMayView100 = "127.0.0.1";
            port = 0;
            ipMayXuLy = "127.0.0.1";
        }

        public string ipMayView100 { get; set; }
        public int port { get; set; }
        public string ipMayXuLy { get; set; }
    }

    public class MQTTCauHinh
    {
        // Constructor
        public MQTTCauHinh()
        {
            isSuDungMQTT = false;
            serverIP = "127.0.0.1";
            serverPort = 1883;
        }

        public bool isSuDungMQTT { get; set; }
        public string serverIP { get; set; }
        public int serverPort { get; set; }
    }

    public class BS_MQTT
    {
        // Constructor
        public BS_MQTT()
        {
            cameraID = -1;
            dateTime = "";
            plateNumber = "";
            plateImageBuffer = null;
        }

        public int cameraID { get; set; }
        public string dateTime { get; set; }
        public string plateNumber { get; set; }
        public byte[] plateImageBuffer { get; set; }
    }

    public class FACE_MQTT
    {
        // Constructor
        public FACE_MQTT()
        {
            cameraID = -1;
            dateTime = "";
            plateNumber = "";
            plateImageBuffer = null;
        }

        public int cameraID { get; set; }
        public string dateTime { get; set; }
        public string plateNumber { get; set; }
        public byte[] plateImageBuffer { get; set; }
    }

    public class MQTT_WebBaoCao_KM
    {
        // Constructor
        public MQTT_WebBaoCao_KM()
        {
            toastIndex = -1;
            loiViPham = "";
            gioiTinh = "";
            tuoi = "";
            camXuc = "";
            khauTrang = "";
            deoKinh = "";
            rauRia = "";
            tenNhanVien = "";
            namSinh = "";
            bietDanh = "";
            vuViec = "";
            donViCanCanhBao = "";
            fileAnhTrungKhop = "";
            diemDoiChieuHienThi = "";
            fileRec = "";
            deltaTime = 0;
            fileAnh = "";
            fileAnhKM = "";
            thoiGian = "";//dd/MM/yyyy HH:mm:ss
            viTri = "";
            IDEvent = -1;
            isDoiChieuOK = false;
            faceControl_MaDuyNhat = "";
            isThemMoi = false;
        }
        public int toastIndex { get; set; } //biến lưu index cho notification trên web
        public string loiViPham { get; set; }
        public string gioiTinh { get; set; }
        public string tuoi { get; set; }
        public string camXuc { get; set; }
        public string khauTrang { get; set; }
        public string deoKinh { get; set; }
        public string rauRia { get; set; }
        public string tenNhanVien { get; set; }
        public string namSinh { get; set; }
        public string bietDanh { get; set; }
        public string vuViec { get; set; }
        public string donViCanCanhBao { get; set; }
        public string fileAnhTrungKhop { get; set; }
        public string diemDoiChieuHienThi { get; set; }
        public string fileRec { get; set; }
        public int deltaTime { get; set; }
        public string fileAnh { get; set; }
        public string fileAnhKM { get; set; }
        public string thoiGian { get; set; }
        public string viTri { get; set; }
        public Int64 IDEvent { get; set; }
        public bool isDoiChieuOK { get; set; }
        public string faceControl_MaDuyNhat { get; set; }
        public bool isThemMoi { get; set; }
    }

    public class MQTT_WebBaoCao_BS
    {
        // Constructor
        public MQTT_WebBaoCao_BS()
        {
            toastIndex = -1;
            loiViPham = "";
            bienSo = "";
            mauBien = "";
            mauXe = "";
            loaiXe = "";
            hoTenDoiTuong = "";
            diaChiDoiTuong = "";
            ghiChuDoiTuong = "";
            donVi = "";
            fileRec = "";
            deltaTime = 0;
            fileAnh = "";
            fileAnhBS = "";
            fileAnhAN = "";
            thoiGian = "";//dd/MM/yyyy HH:mm:ss
            viTri = "";
            idElasticBienSo = "";
            IDEvent = -1;
            isDoiChieuOK = false;
        }
        public int toastIndex { get; set; }
        public string loiViPham { get; set; }
        public string bienSo { get; set; }

        public string mauBien { get; set; }
        public string mauXe { get; set; }
        public string loaiXe { get; set; }
        public string hoTenDoiTuong { get; set; }
        public string diaChiDoiTuong { get; set; }
        public string ghiChuDoiTuong { get; set; }
        public string donVi { get; set; }
        public string fileRec { get; set; }
        public int deltaTime { get; set; }
        public string fileAnh { get; set; }
        public string fileAnhBS { get; set; }
        public string fileAnhAN { get; set; }

        public string thoiGian { get; set; }
        public string viTri { get; set; }
        public Int64 IDEvent { get; set; }
        public string idElasticBienSo { get; set; }
        public bool isDoiChieuOK { get; set; }

    }
}
