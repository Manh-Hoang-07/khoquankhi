using STM_AnNinh.Core.Maps;
using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Newtonsoft.Json;
using Pg;
using Serilog;
using SilverSea.IODevice;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Connection;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Core.Services
{
    public static class MonitorPointService
    {
        public static DiemGSCollection diemGSs = new DiemGSCollection();

        static Repositories Repo { get { return AppState.configs.Repo; } }
        static AppDatabase Database { get { return AppState.Database; } }

        #region diemGS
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
                diemGSs.Clear();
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

                                diemGSs.Add(diemGiamSat);
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorReporter.Report("Lỗi truy cập CSDL/LoadDiemGiamSats(): " + UserError.Text(ex));
                            AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadDiemGS", ex);
                        }
                    }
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
                string ipMayXuLy = AppState.configs.ipMayTinh;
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
                string ipMayXuLy = AppState.configs.ipMayTinh;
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
