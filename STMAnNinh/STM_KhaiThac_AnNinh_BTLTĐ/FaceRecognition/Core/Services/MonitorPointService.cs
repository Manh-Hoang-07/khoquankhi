using STM_KhaiThac_AnNinh.Core.Maps;

using Newtonsoft.Json;
using Pg;
using System.ServiceProcess;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SilverSea.AccessControl;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Data.Connection;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Core.Services
{
    /// <summary>Nhân viên/đối tượng, điểm giám sát, lịch mở cửa, xe.</summary>
    public static class MonitorPointService
    {
        public static DiemGSCollection diemGSs = new DiemGSCollection();

        static Repositories Repo { get { return AppState.configs.Repo; } }
        static AppDatabase Database { get { return AppState.Database; } }

        // Điểm giám sát (cũ tblDiemGiamSat, nay gộp vào tbl_monitoring_points). Các thuộc tính chỉ có ở bảng cũ (LoaiGiamSat, LoiGiamSat, ThanhPhoTinh, TenMayBatViPham) để mặc định.
        private static void NapDiemGiamSat(DiemGiamSatCollection diemGiamSats)
        {
            try
            {
                diemGiamSats.Clear();
                foreach (MonitoringPointRecord p in Repo.Points.GetAll().OrderBy(x => x.Id))
                {
                    DiemGiamSat d = new DiemGiamSat();
                    d.ID = (int)p.Id;
                    d.MaSoDiemGS = p.PointCode;
                    d.TenDiemGS = p.Name ?? "";
                    d.MoTaDiemGS = p.Description ?? "";
                    d.MaSoHuongGS = p.DirectionCode;
                    d.MoTaHuongGS = p.DirectionDescription ?? "";
                    d.DonViQuanLy = p.ManagingUnit ?? "";
                    d.KinhDo = p.Longitude ?? "";
                    d.ViDo = p.Latitude ?? "";
                    d.IPMayVMS = p.VmsIp ?? "";
                    d.GhiChu = p.Note ?? "";
                    d.IPDiemGiamSat = p.PointIp ?? "";
                    d.ThuMucLuuAnh = p.ImageFolder ?? "";
                    d.ToaDoGPS = p.GpsCoordinates ?? "";
                    d.CoChuGPS = p.HasGpsText;
                    d.IPMayXuLy = p.ProcessingIp ?? "";
                    int donViKhaiThac;
                    int.TryParse(p.OperatingUnit, out donViKhaiThac);
                    d.DonViKhaiThac = donViKhaiThac;
                    diemGiamSats.Add(d);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay table DiemGiamSat", ex);
            }
        }

        public static void LoadDiemGiamSat_GiaoThong(ref DiemGiamSatCollection diemGiamSats_GiaoThong)
        {
            NapDiemGiamSat(diemGiamSats_GiaoThong);
        }

        public static void LoadDiemGiamSat_AnNinh(ref DiemGiamSatCollection diemGiamSats_GiaoThong)
        {
            NapDiemGiamSat(diemGiamSats_GiaoThong);
        }



        #region diemGS
        public static List<string> LoadCamera()
        {
            List<string> strings = new List<string>();
            try
            {
                diemGSs.Clear();
                strings = Repo.Cameras.GetNames();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading camera names", ex);
            }
            return strings;
        }
        /// <summary>Camera khai báo ở phần mềm Avigilon (tbl_cameras) cho ô lọc camera của báo cáo an ninh / khuôn mặt; lọc theo camera_index.</summary>
        public static List<CameraItem> LoadCameraItems()
        {
            try { return Repo.Cameras.GetItems(); }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading cameras", ex);
                return new List<CameraItem>();
            }
        }
        /// <summary>Tên camera theo vị trí 0..7 lưu trong ListIndexCameraMoCua (vị trí i = camera số i+1 trong tbl_cameras).</summary>
        public static string[] LoadTenCameraMoCua()
        {
            List<CameraItem> items = new List<CameraItem>();
            try { items = Repo.Cameras.GetByPosition(); }
            catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.App, "Error while loading cameras", ex); }
            string[] names = new string[8];
            for (int i = 0; i < names.Length; i++)
            {
                CameraItem cam = items.Find(c => c.No == i + 1);
                names[i] = cam == null || string.IsNullOrWhiteSpace(cam.Name) ? "Camera " + (i + 1) : cam.Name;
            }
            return names;
        }

        // giá trị hỏng trong DB coi như chưa có tọa độ, không làm hỏng cả danh sách
        static double ReadCoordinate(object stored, double limit)
        {
            double value;
            return MapView.TryParseCoordinate(Convert.ToString(stored), limit, out value) ? value : 0;
        }

        public static void LoadDiemGS()
        {
            try
            {
                var loaded = new DiemGSCollection();   // tải vào danh sách mới, xong mới thay: giao diện đang duyệt danh sách cũ không bị lỗi
                DataTable table = Repo.Points.GetAllTable();
                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            for (int i = 0; i < numRows; i++)
                            {
                                DataRow dtr = table.Rows[i];

                                DiemGS diemGiamSat = new DiemGS();
                                diemGiamSat.ID = Convert.ToInt32(dtr["id"].ToString());
                                diemGiamSat.MaSoDiemGS =  Convert.ToInt32(dtr["point_code"].ToString());
                                diemGiamSat.TenDiemGS =  dtr["name"].ToString();
                                diemGiamSat.MoTaDiemGS =  dtr["description"].ToString();
                                diemGiamSat.MaSoHuongGS = Convert.ToInt32(dtr["direction_code"].ToString());
                                diemGiamSat.MoTaHuongGS =  dtr["direction_description"].ToString();
                                diemGiamSat.DonViQuanLy =  dtr["managing_unit"].ToString();
                                diemGiamSat.GhiChu =  dtr["note"].ToString();
                                diemGiamSat.TenTinhThanh =  dtr["province_name"].ToString();
                                diemGiamSat.TenQuanHuyen =  dtr["district_name"].ToString();
                                diemGiamSat.TenPhuongXa =  dtr["ward_name"].ToString();
                                diemGiamSat.TenTuyenDuong =  dtr["street_name"].ToString();

                                diemGiamSat.DiaChiGPSGoogle =  dtr["google_gps_address"].ToString();
                                diemGiamSat.ToaDoGPS =  dtr["gps_coordinates"].ToString();
                                diemGiamSat.KinhDo = ReadCoordinate(dtr["longitude"], 180);
                                diemGiamSat.ViDo = ReadCoordinate(dtr["latitude"], 90);

                                if (dtr["map_image"] != DBNull.Value)
                                {
                                    diemGiamSat.AnhBanDo = AppState.configs.byteArrayToImage((byte[])dtr["map_image"]);
                                }
                                else
                                    diemGiamSat.AnhBanDo = null;

                                diemGiamSat.CoChuGPS = Convert.ToInt32(dtr["has_gps_text"].ToString());

                                diemGiamSat.DonViKhaiThac =  dtr["operating_unit"].ToString();
                                diemGiamSat.IPDiemGiamSat =  dtr["point_ip"].ToString();
                                diemGiamSat.IPMayVMS =  dtr["vms_ip"].ToString();
                                diemGiamSat.IPMayXuLy =  dtr["processing_ip"].ToString();
                                diemGiamSat.ThuMucLuuAnh =  dtr["image_folder"].ToString();
                                diemGiamSat.TrangThaiSuDung = Convert.ToInt32(dtr["status"].ToString());

                                loaded.Add(diemGiamSat);
                            }
                        }
                        catch (Exception ex)
                        {
                            // không MessageBox: hàm này chạy cả ở luồng nền (tải lại cấu hình); lỗi thì giữ danh sách cũ
                            AppLog.Add(LogType.Error, LogModule.App, "Lỗi truy cập CSDL/LoadDiemGiamSats()", ex);
                            return;
                        }
                    }
                    diemGSs = loaded;
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay table tbl_monitoring_points", ex);
            }
        }
        public static bool AddDiemGS(DiemGS diemGiamSat)
        {
            try
            {
                int maSoDiemGS = diemGiamSat.MaSoDiemGS;
                string tenDiemGS = diemGiamSat.TenDiemGS;
                string moTaDiemGS = diemGiamSat.MoTaDiemGS;
                int maSoHuongGS = diemGiamSat.MaSoHuongGS;
                string moTaHuongGS = diemGiamSat.MoTaHuongGS;
                string donViQuanLy = diemGiamSat.DonViQuanLy;
                string ghiChu = diemGiamSat.GhiChu;
                string tenTinhThanh = diemGiamSat.TenTinhThanh;
                string tenQuanHuyen = diemGiamSat.TenQuanHuyen;
                string tenPhuongXa = diemGiamSat.TenPhuongXa;
                string tenTuyenDuong = diemGiamSat.TenTuyenDuong;

                byte[] anhBanDo = SilverSea.Untilities.ByteUntils.GetByteArray(diemGiamSat.AnhBanDo);
                int coChuGPS = diemGiamSat.CoChuGPS;

                string diaChiGPSGoogle = diemGiamSat.DiaChiGPSGoogle;
                string toaDoGPS = diemGiamSat.ToaDoGPS;
                string kinhDo = MapView.FormatCoordinate(diemGiamSat.KinhDo);
                string viDo = MapView.FormatCoordinate(diemGiamSat.ViDo);


                string donViKhaiThac = diemGiamSat.DonViKhaiThac;
                string ipDiemGiamSat = diemGiamSat.IPDiemGiamSat;
                string ipMayVMS = diemGiamSat.IPMayVMS;
                string ipMayXuLy = diemGiamSat.IPMayXuLy;
                string thuMucLuuAnh = diemGiamSat.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSat.TrangThaiSuDung;


                string mota = "Thêm điểm giám sát " + diemGiamSat.MaSoDiemGS.ToString() + "--" + diemGiamSat.TenDiemGS;
                ActivityLog.Record("point", "point.create", mota, target: diemGiamSat.TenDiemGS);



                var pRec = RepoMap.Point(0, maSoDiemGS, tenDiemGS, moTaDiemGS, maSoHuongGS, moTaHuongGS, donViQuanLy, ghiChu, tenTinhThanh, tenQuanHuyen, tenPhuongXa, tenTuyenDuong, anhBanDo, coChuGPS, diaChiGPSGoogle, toaDoGPS, kinhDo, viDo, donViKhaiThac, ipDiemGiamSat, ipMayVMS, ipMayXuLy, thuMucLuuAnh, trangThaiSuDung);
                if (Database.Try(() => Repo.Points.Insert(pRec) > 0))
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                ErrorReporter.Report(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong AddDiemGS", ex);
                return false;
            }
        }

        // edit vehicle
        public static bool EditDiemGS(DiemGS diemGiamSat, DiemGS diemGiamSatNew)
        {
            try {

                int maSoDiemGS = diemGiamSatNew.MaSoDiemGS;
                string tenDiemGS = diemGiamSatNew.TenDiemGS;
                string moTaDiemGS = diemGiamSatNew.MoTaDiemGS;
                int maSoHuongGS = diemGiamSatNew.MaSoHuongGS;
                string moTaHuongGS = diemGiamSatNew.MoTaHuongGS;
                string donViQuanLy = diemGiamSatNew.DonViQuanLy;
                string ghiChu = diemGiamSatNew.GhiChu;
                string tenTinhThanh = diemGiamSatNew.TenTinhThanh;
                string tenQuanHuyen = diemGiamSatNew.TenQuanHuyen;
                string tenPhuongXa = diemGiamSatNew.TenPhuongXa;
                string tenTuyenDuong = diemGiamSatNew.TenTuyenDuong;

                byte[] anhBanDo = SilverSea.Untilities.ByteUntils.GetByteArray(diemGiamSatNew.AnhBanDo);
                int coChuGPS = diemGiamSatNew.CoChuGPS;

                string diaChiGPSGoogle = diemGiamSatNew.DiaChiGPSGoogle;
                string toaDoGPS = diemGiamSatNew.ToaDoGPS;
                string kinhDo = MapView.FormatCoordinate(diemGiamSatNew.KinhDo);
                string viDo = MapView.FormatCoordinate(diemGiamSatNew.ViDo);


                string donViKhaiThac = diemGiamSatNew.DonViKhaiThac;
                string ipDiemGiamSat = diemGiamSatNew.IPDiemGiamSat;
                string ipMayVMS = diemGiamSatNew.IPMayVMS;
                string ipMayXuLy = diemGiamSat.IPMayXuLy;
                string thuMucLuuAnh = diemGiamSatNew.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSatNew.TrangThaiSuDung;

                var pRec = RepoMap.Point(diemGiamSat.ID, maSoDiemGS, tenDiemGS, moTaDiemGS, maSoHuongGS, moTaHuongGS, donViQuanLy, ghiChu, tenTinhThanh, tenQuanHuyen, tenPhuongXa, tenTuyenDuong, anhBanDo, coChuGPS, diaChiGPSGoogle, toaDoGPS, kinhDo, viDo, donViKhaiThac, ipDiemGiamSat, ipMayVMS, ipMayXuLy, thuMucLuuAnh, trangThaiSuDung);
                if (Database.Try(() => Repo.Points.Update(pRec)))
                {
                    diemGiamSat = diemGiamSatNew;
                    string mota = "Sửa điểm giám sát " + diemGiamSat.TenDiemGS;
                    ActivityLog.Record("point", "point.update", mota, target: diemGiamSat.TenDiemGS);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong EditDiemGS", ex);
                return false;
            }

        }

        // delete vehicle
        public static bool DeleteDiemGS(DiemGS diemGiamSat)
        {
            try
            {
                string mota = "xóa điểm giám sát " + diemGiamSat.MaSoDiemGS.ToString() +"--" + diemGiamSat.TenDiemGS;
                ActivityLog.Record("point", "point.delete", mota, target: diemGiamSat.TenDiemGS);

                if (Database.Try(() => Repo.Points.Delete(diemGiamSat.ID)))
                {
                    diemGSs.Remove(diemGiamSat);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay tbl_monitoring_points", ex);
                return false;
            }
        }

        #endregion
    }
}
