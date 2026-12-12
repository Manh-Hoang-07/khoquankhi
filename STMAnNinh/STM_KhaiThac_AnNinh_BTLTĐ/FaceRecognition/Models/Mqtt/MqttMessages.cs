using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace STM_KhaiThac_AnNinh.Models.Mqtt
{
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

    public class TaiAnhMayThuDucObject
    {
        // constructor
        public TaiAnhMayThuDucObject()
        {
            tenThuMucAnh = "";
            linkAnhHttp = "";
            fileAnhLocal = "";
        }
        public string tenThuMucAnh { get; set; }
        public string linkAnhHttp { get; set; }
        public string fileAnhLocal { get; set; }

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
