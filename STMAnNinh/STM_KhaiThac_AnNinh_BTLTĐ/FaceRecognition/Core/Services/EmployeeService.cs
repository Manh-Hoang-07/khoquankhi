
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
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Data.Connection;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Core.Services
{
    /// <summary>Nhân viên/đối tượng, điểm giám sát, lịch mở cửa, xe.</summary>
    public static class EmployeeService
    {
        public static NhanVienCollection nhanViens = new NhanVienCollection();

        static Repositories Repo { get { return AppState.configs.Repo; } }
        static AppDatabase Database { get { return AppState.Database; } }

        #region Nhan vien
        public static void LoadNhanviens()
        {
            var loaded = new NhanVienCollection();   // tải vào danh sách mới, xong mới thay: giao diện đang duyệt danh sách cũ không bị lỗi
            try
            {
                DataTable dt = AppState.configs.Repo.Employees.GetAllTable();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        NhanVien nhanVien = new NhanVien();
                        nhanVien.ID = Convert.ToInt32(dtr["id"].ToString());
                        nhanVien.MaDinhDanh = dtr["identity_code"].ToString();
                        nhanVien.HoTen = dtr["full_name"].ToString();
                        nhanVien.NamSinh = dtr["birth_year"].ToString();
                        nhanVien.GioiTinh = Convert.ToInt16(dtr["gender"].ToString());
                        nhanVien.DienThoai = dtr["phone"].ToString();
                        nhanVien.DiaChi = dtr["address"].ToString();
                        nhanVien.MaSoNhanVien = dtr["employee_code"].ToString();
                        nhanVien.ChucVu = dtr["position"].ToString();
                        nhanVien.PhongBan = dtr["department"].ToString();
                        nhanVien.DonVi = dtr["unit"].ToString();
                        nhanVien.GhiChu = dtr["note"].ToString();

                        string thongTinKhuonMat = dtr["face_info_json"].ToString();
                        if (thongTinKhuonMat != "" && thongTinKhuonMat.Contains('[') && thongTinKhuonMat.Contains(']'))
                        {
                            nhanVien.ThongTinKhuonMat = JsonConvert.DeserializeObject<List<JsonAnhKhuonMat>>(thongTinKhuonMat);

                            for (int i = 0; i < nhanVien.ThongTinKhuonMat.Count; i++)
                            {
                                JsonAnhKhuonMat jsonAnhXeThang = nhanVien.ThongTinKhuonMat[i];
                                if (jsonAnhXeThang.anhChinh)
                                {
                                    nhanVien.FileAnhKhuonMatChinh = jsonAnhXeThang.fileAnh;
                                }
                            }
                        }

                        nhanVien.NguongChonTrackbarDoiChieu = Convert.ToInt32(dtr["match_trackbar_threshold"].ToString());
                        if (nhanVien.NguongChonTrackbarDoiChieu == 0)
                            nhanVien.NguongChonTrackbarDoiChieu = 1;
                        if (nhanVien.NguongChonTrackbarDoiChieu > 99)
                            nhanVien.NguongChonTrackbarDoiChieu = 99;

                        nhanVien.GioiHanDiemDoiChieu = Convert.ToInt32(dtr["match_score_limit"].ToString());

                        if (!string.IsNullOrEmpty(dtr["repeat_recognition_count"].ToString()))
                        {
                            nhanVien.SoLanNhanDangLapLai = Convert.ToInt32(dtr["repeat_recognition_count"].ToString());
                        }
                            
                        nhanVien.KhongSoSanhSaiLech = Convert.ToBoolean(dtr["is_skip_deviation_compare"].ToString()); 
                        nhanVien.IsKhoaNhanVien = Convert.ToBoolean(dtr["is_locked"].ToString());
                        nhanVien.IsGioiHanMoCua = Convert.ToBoolean(dtr["is_door_limited"].ToString());
                        nhanVien.ListIndexCameraMoCua = dtr["door_camera_indexes"].ToString();
                        nhanVien.IDLichMoCua = Convert.ToInt32(dtr["door_schedule_id"].ToString());
                        nhanVien.ADAcount = dtr["ad_account"].ToString();
                        nhanVien.BienSo = dtr["plate_number"].ToString();
                        nhanVien.BietDanh = dtr["alias"].ToString();
                        nhanVien.VuViec = dtr["case_name"].ToString();
                        nhanVien.Nhom = dtr["group_name"].ToString();
                        nhanVien.NgayPhatLenhTruyTim = DateTime.Now;
                        nhanVien.DonViTruyTim = dtr["wanted_unit"].ToString();
                        nhanVien.LyDoTruyTim = dtr["wanted_reason"].ToString();
                        nhanVien.DonViCanCanhBao = dtr["alert_unit"].ToString();

                        if (!string.IsNullOrEmpty(dtr["is_blacklist"].ToString()))
                        {
                            nhanVien.BlackList = Convert.ToInt16(dtr["is_blacklist"].ToString());
                        }
                        nhanVien.BlackListGroupName = dtr["blacklist_group_name"].ToString();
                        if (!string.IsNullOrEmpty(dtr["is_whitelist"].ToString()))
                        {
                            nhanVien.WhiteList = Convert.ToInt16(dtr["is_whitelist"].ToString());
                        }
                        nhanVien.WhiteListGroupName = dtr["whitelist_group_name"].ToString();
                        if (!string.IsNullOrEmpty(dtr["status"].ToString()))
                        {
                            nhanVien.Status = Convert.ToInt16(dtr["status"].ToString());
                        }
                        nhanVien.Description = dtr["description"].ToString();


                        loaded.Add(nhanVien);                  
                    }

                    dt.Dispose();
                }
                nhanViens = loaded;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadNhanviens", ex);   // không MessageBox: hàm này chạy cả ở luồng nền
            }
        }

        public static bool AddNhanVien(NhanVien nhanVien)
        {
            try
            {

                Int64 idTable = AppState.configs.Repo.Employees.Insert(RepoMap.ToRecord(nhanVien));
                if (idTable > 0)
                {
                    nhanVien.ID = (Int32)idTable;
                    nhanViens.Add(nhanVien);      

                    string mota = "Thêm mới thông tin nhân viên, họ tên " + nhanVien.HoTen + ", điện thoại: " + nhanVien.DienThoai + ", phòng ban: " + nhanVien.PhongBan;
                    ActivityLog.Record("employee", "employee.create", mota, target: nhanVien.HoTen);

                    //luu vao ElasticSearch
                    if (nhanVien.ThongTinKhuonMat != null && nhanVien.ThongTinKhuonMat.Count > 0)
                    {
                        //xoa thong tin khuon mat da luu truoc
                        if (XoaFaceDangKyElastic(nhanVien.ID.ToString()))
                        {
                      
                            for (int i = 0; i < nhanVien.ThongTinKhuonMat.Count; i++)
                            {
                                string fileanh = nhanVien.ThongTinKhuonMat[i].fileAnh;
                                if (fileanh != "" && File.Exists(fileanh + "DacDiemAI"))
                                {                                 
                                    ThemDuLieuDoiTuongVaoElastic(fileanh, nhanVien.ID.ToString(), nhanVien.HoTen);
                                }
                            }
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Report(UserError.Text(ex));
            }
            return false;
        }

        public static bool ThemDuLieuDoiTuongVaoElastic(string fileanh, string iddoituong, string tendoituong)
        {
            try
            {
                string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();
                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/DangKyKhuonMatAI0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestRegAIFace ttRequet = new ObjectRequestRegAIFace();
                ttRequet.reg_img_path = fileanh;
                ttRequet.face_id = iddoituong;
                ttRequet.face_name = tendoituong;
                ttRequet.reg_mode = 0;
                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content == "ok")
                {
                    return true;
                }
                else
                {
                    ErrorReporter.Report(Lang.T("có lỗi kết nối service AI"));
                    return false;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong ThemDuLieuDoiTuongVaoElastic", ex);
                return false;
            }
        }

        public static bool XoaFaceDangKyElastic(string iddoituong)
        {
            try
            {
                string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();

                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/DangKyKhuonMatAI0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestRegAIFace ttRequet = new ObjectRequestRegAIFace();
                ttRequet.face_id = iddoituong;
                ttRequet.face_name = "";
                ttRequet.reg_mode = 2;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content == "ok")
                {
                    return true;
                }
                else
                {
                    ErrorReporter.Report(Lang.T("có lỗi kết nối service AI"));
                    return false;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong XoaFaceDangKyElastic", ex);

                return false;
            }
        }

        public static bool XoaAllFaceDangKyElastic()
        {
            try
            {
                string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();
                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/DangKyKhuonMatAI0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestRegAIFace ttRequet = new ObjectRequestRegAIFace();
                ttRequet.reg_mode = 3;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content == "ok")
                {
                    return true;
                }
                else
                {
                    ErrorReporter.Report(Lang.T("có lỗi kết nối service AI"));
                    return false;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong XoaAllFaceDangKyElastic", ex);

                return false;
            }
        }

        public static bool EditNhomNhanVien(NhanVien nhanVien_Moi)
        {
            try
            {
                if (Database.Try(() => Repo.Employees.SetGroup(nhanVien_Moi.ID, nhanVien_Moi.Nhom)))
                {
                    //Log
                    string mota = "Sửa thông tin nhóm, họ tên " + nhanVien_Moi.HoTen;
                    ActivityLog.Record("employee", "employee.update", mota, target: nhanVien_Moi.HoTen, detail: new { change = "group" });
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                ErrorReporter.Report(UserError.Text(ex));

                return false;
            }
        }

        public static bool EditNhanVien(NhanVien nhanVien_Moi)
        {
            try
            {
                string thongTinKhuonMat = JsonConvert.SerializeObject(nhanVien_Moi.ThongTinKhuonMat, Newtonsoft.Json.Formatting.Indented);
                if (Database.Try(() => Repo.Employees.Update(RepoMap.ToRecord(nhanVien_Moi))))
                {
                    //Log
                    string mota = "Sửa thông tin nhân viên, họ tên " + nhanVien_Moi.HoTen;
                    ActivityLog.Record("employee", "employee.update", mota, target: nhanVien_Moi.HoTen);
                    //luu vao ElasticSearch
                    if (nhanVien_Moi.ThongTinKhuonMat != null && nhanVien_Moi.ThongTinKhuonMat.Count > 0)
                    {
                        //xoa thong tin khuon mat da luu truoc
                        if (XoaFaceDangKyElastic(nhanVien_Moi.ID.ToString()))
                        {
                            for (int i = 0; i < nhanVien_Moi.ThongTinKhuonMat.Count; i++)
                            {
                                string fileanh = nhanVien_Moi.ThongTinKhuonMat[i].fileAnh;
                                if (fileanh != "" && File.Exists(fileanh + "DacDiemAI"))
                                    ThemDuLieuDoiTuongVaoElastic(fileanh, nhanVien_Moi.ID.ToString(), nhanVien_Moi.HoTen);
                            }
                        }
                    }

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                ErrorReporter.Report(UserError.Text(ex));

                return false;
            }
        }

        public static bool DeleteNhanVien(NhanVien nhanVien)
        {
            if (Database.Try(() => Repo.Employees.Delete(nhanVien.ID)))
            {

                nhanViens.Remove(nhanVien);

                string mota = "Xoá thông tin nhân viên, họ tên " + nhanVien.HoTen;
                ActivityLog.Record("employee", "employee.delete", mota, target: nhanVien.HoTen);

                XoaFaceDangKyElastic(nhanVien.ID.ToString());

                return true;
            }

            return false;
        }

        #endregion
    }
}
