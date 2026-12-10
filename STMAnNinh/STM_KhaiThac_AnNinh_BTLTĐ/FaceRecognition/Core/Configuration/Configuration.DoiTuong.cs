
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
using STM_KhaiThac_AnNinh.Models;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using RestSharp;

namespace STM_KhaiThac_AnNinh.Core
{
    /// <summary>Nhân viên/đối tượng, điểm giám sát, lịch mở cửa, xe.</summary>
    public partial class Configuration
    {

        // Điểm giám sát (cũ tblDiemGiamSat, nay gộp vào tbl_monitoring_points). Các thuộc tính chỉ có ở bảng cũ (LoaiGiamSat, LoiGiamSat, ThanhPhoTinh, TenMayBatViPham) để mặc định.
        private void NapDiemGiamSat(DiemGiamSatCollection diemGiamSats)
        {
            try
            {
                diemGiamSats.Clear();
                foreach (MonitoringPointRecord p in Repo.Points.GetAll().OrderBy(x => x.Id))
                {
                    DiemGiamSat d = new DiemGiamSat();
                    d.ID = (int)p.Id;
                    d.MaSoDiemGS = p.PointCode;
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
                logger.Error("Error while loading and diplay table DiemGiamSat: " + ex.Message);
            }
        }

        public void LoadDiemGiamSat_GiaoThong(ref DiemGiamSatCollection diemGiamSats_GiaoThong)
        {
            NapDiemGiamSat(diemGiamSats_GiaoThong);
        }

        public void LoadDiemGiamSat_AnNinh(ref DiemGiamSatCollection diemGiamSats_GiaoThong)
        {
            NapDiemGiamSat(diemGiamSats_GiaoThong);
        }



        #region Nhan vien
        public void LoadNhanviens()
        {
            var loaded = new NhanVienCollection();   // tải vào danh sách mới, xong mới thay: giao diện đang duyệt danh sách cũ không bị lỗi
            try
            {
                DataTable dt = Repo.Employees.GetAllTable();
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
                logger.Error(ex.ToString());   // không MessageBox: hàm này chạy cả ở luồng nền
            }
        }

        public bool AddNhanVien(NhanVien nhanVien)
        {
            try
            {

                Int64 idTable = Repo.Employees.Insert(RepoMap.ToRecord(nhanVien));
                if (idTable > 0)
                {
                    nhanVien.ID = (Int32)idTable;
                    nhanViens.Add(nhanVien);      

                    string mota = "Thêm mới thông tin nhân viên, họ tên " + nhanVien.HoTen + ", điện thoại: " + nhanVien.DienThoai + ", phòng ban: " + nhanVien.PhongBan;
                    AppState.configs.GhiLog(mota);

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
                MessageBox.Show(ex.ToString());
            }
            return false;
        }

        public bool ThemDuLieuDoiTuongVaoElastic(string fileanh, string iddoituong, string tendoituong)
        {
            try
            {
                string diaChi = "http://" + apiFaceIP + ":" + apiFacePort.ToString();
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
                    MessageBox.Show(Lang.T("có lỗi kết nối service AI"));
                    return false;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                return false;
            }
        }

        public bool XoaFaceDangKyElastic(string iddoituong)
        {
            try
            {
                string diaChi = "http://" + apiFaceIP + ":" + apiFacePort.ToString();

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
                    MessageBox.Show(Lang.T("có lỗi kết nối service AI"));
                    return false;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());

                return false;
            }
        }

        public bool XoaAllFaceDangKyElastic()
        {
            try
            {
                string diaChi = "http://" + apiFaceIP + ":" + apiFacePort.ToString();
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
                    MessageBox.Show(Lang.T("có lỗi kết nối service AI"));
                    return false;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());

                return false;
            }
        }

        public bool EditNhomNhanVien(NhanVien nhanVien_Moi)
        {
            try
            {
                if (Try(() => Repo.Employees.SetGroup(nhanVien_Moi.ID, nhanVien_Moi.Nhom)))
                {
                    //Log
                    string mota = "Sửa thông tin nhóm, họ tên " + nhanVien_Moi.HoTen;
                    AppState.configs.GhiLog(mota);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

                return false;
            }
        }

        public bool EditNhanVien(NhanVien nhanVien_Moi)
        {
            try
            {
                string thongTinKhuonMat = JsonConvert.SerializeObject(nhanVien_Moi.ThongTinKhuonMat, Newtonsoft.Json.Formatting.Indented);
                if (Try(() => Repo.Employees.Update(RepoMap.ToRecord(nhanVien_Moi))))
                {
                    //Log
                    string mota = "Sửa thông tin nhân viên, họ tên " + nhanVien_Moi.HoTen;
                    AppState.configs.GhiLog(mota);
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
                MessageBox.Show(ex.ToString());

                return false;
            }
        }

        public bool DeleteNhanVien(NhanVien nhanVien)
        {
            if (Try(() => Repo.Employees.Delete(nhanVien.ID)))
            {

                nhanViens.Remove(nhanVien);

                string mota = "Xoá thông tin nhân viên, họ tên " + nhanVien.HoTen;
                AppState.configs.GhiLog(mota);

                XoaFaceDangKyElastic(nhanVien.ID.ToString());

                return true;
            }

            return false;
        }

        #endregion

        #region diemGS
        public List<string> LoadCamera()
        {
            List<string> strings = new List<string>();
            try
            {
                diemGSs.Clear();
                strings = Repo.Cameras.GetNames();
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading camera names: " + ex.Message);
            }
            return strings;
        }
        /// <summary>Camera khai báo ở phần mềm Avigilon (tbl_cameras) cho ô lọc camera của báo cáo an ninh / khuôn mặt; lọc theo camera_index.</summary>
        public List<CameraItem> LoadCameraItems()
        {
            try { return Repo.Cameras.GetItems(); }
            catch (Exception ex)
            {
                logger.Error("Error while loading cameras: " + ex.Message);
                return new List<CameraItem>();
            }
        }
        /// <summary>Tên camera theo vị trí 0..7 lưu trong ListIndexCameraMoCua (vị trí i = camera số i+1 trong tbl_cameras).</summary>
        public string[] LoadTenCameraMoCua()
        {
            List<CameraItem> items = new List<CameraItem>();
            try { items = Repo.Cameras.GetByPosition(); }
            catch (Exception ex) { logger.Error("Error while loading cameras: " + ex.Message); }
            string[] names = new string[8];
            for (int i = 0; i < names.Length; i++)
            {
                CameraItem cam = items.Find(c => c.No == i + 1);
                names[i] = cam == null || string.IsNullOrWhiteSpace(cam.Name) ? "Camera " + (i + 1) : cam.Name;
            }
            return names;
        }

        public void LoadDiemGS()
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
                                diemGiamSat.KinhDo = Convert.ToDouble(dtr["longitude"].ToString());
                                diemGiamSat.ViDo = Convert.ToDouble(dtr["latitude"].ToString());

                                if (dtr["map_image"] != DBNull.Value)
                                {
                                    diemGiamSat.AnhBanDo = byteArrayToImage((byte[])dtr["map_image"]);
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
                            logger.Error("Lỗi truy cập CSDL/LoadDiemGiamSats(): " + ex);
                            return;
                        }
                    }
                    diemGSs = loaded;
                }

            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table tbl_monitoring_points: " + ex.Message);
            }
        }
        public bool AddDiemGS(DiemGS diemGiamSat)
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
                string kinhDo = diemGiamSat.KinhDo.ToString();
                string viDo = diemGiamSat.ViDo.ToString();


                string donViKhaiThac = diemGiamSat.DonViKhaiThac;
                string ipDiemGiamSat = diemGiamSat.IPDiemGiamSat;
                string ipMayVMS = diemGiamSat.IPMayVMS;
                string ipMayXuLy = diemGiamSat.IPMayXuLy;
                string thuMucLuuAnh = diemGiamSat.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSat.TrangThaiSuDung;


                string mota = "Thêm điểm giám sát " + diemGiamSat.MaSoDiemGS.ToString() + "--" + diemGiamSat.TenDiemGS;
                AppState.configs.GhiLog(mota);



                var pRec = RepoMap.Point(0, maSoDiemGS, tenDiemGS, moTaDiemGS, maSoHuongGS, moTaHuongGS, donViQuanLy, ghiChu, tenTinhThanh, tenQuanHuyen, tenPhuongXa, tenTuyenDuong, anhBanDo, coChuGPS, diaChiGPSGoogle, toaDoGPS, kinhDo, viDo, donViKhaiThac, ipDiemGiamSat, ipMayVMS, ipMayXuLy, thuMucLuuAnh, trangThaiSuDung);
                if (Try(() => Repo.Points.Insert(pRec) > 0))
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
                return false;
            }
        }

        // edit vehicle
        public bool EditDiemGS(DiemGS diemGiamSat, DiemGS diemGiamSatNew)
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
                string kinhDo = diemGiamSatNew.KinhDo.ToString();
                string viDo = diemGiamSatNew.ViDo.ToString();


                string donViKhaiThac = diemGiamSatNew.DonViKhaiThac;
                string ipDiemGiamSat = diemGiamSatNew.IPDiemGiamSat;
                string ipMayVMS = diemGiamSatNew.IPMayVMS;
                string ipMayXuLy = diemGiamSat.IPMayXuLy;
                string thuMucLuuAnh = diemGiamSatNew.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSatNew.TrangThaiSuDung;

                var pRec = RepoMap.Point(diemGiamSat.ID, maSoDiemGS, tenDiemGS, moTaDiemGS, maSoHuongGS, moTaHuongGS, donViQuanLy, ghiChu, tenTinhThanh, tenQuanHuyen, tenPhuongXa, tenTuyenDuong, anhBanDo, coChuGPS, diaChiGPSGoogle, toaDoGPS, kinhDo, viDo, donViKhaiThac, ipDiemGiamSat, ipMayVMS, ipMayXuLy, thuMucLuuAnh, trangThaiSuDung);
                if (Try(() => Repo.Points.Update(pRec)))
                {
                    diemGiamSat = diemGiamSatNew;
                    string mota = "Sửa điểm giám sát " + diemGiamSat.TenDiemGS;
                    AppState.configs.GhiLog(mota);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return false;
            }

        }

        // delete vehicle
        public bool DeleteDiemGS(DiemGS diemGiamSat)
        {
            try
            {
                string mota = "xóa điểm giám sát " + diemGiamSat.MaSoDiemGS.ToString() +"--" + diemGiamSat.TenDiemGS;
                AppState.configs.GhiLog(mota);

                if (Try(() => Repo.Points.Delete(diemGiamSat.ID)))
                {
                    diemGSs.Remove(diemGiamSat);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay tbl_monitoring_points: " + ex.Message);
                return false;
            }
        }

        #endregion


        #region Lịch mở cửa

        public void LoadLichMoCuas()
        {
            var loaded = new LichMoCuaCollection();   // tải vào danh sách mới, xong mới thay: giao diện đang duyệt danh sách cũ không bị lỗi

            try
            {
                DataTable dt = Repo.Schedules.GetAllTable();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        LichMoCua lichMoCua = new LichMoCua();
                        lichMoCua.ID = Convert.ToInt32(dtr["id"].ToString());
                        lichMoCua.TenLich = dtr["name"].ToString();
                        lichMoCua.NgayGio = Convert.ToDateTime(dtr["created_at"].ToString());
                        lichMoCua.NguoiLapLich = dtr["created_by"].ToString();
                        lichMoCua.IsActive = Convert.ToBoolean(dtr["is_active"].ToString());
                        lichMoCua.GhiChu = dtr["note"].ToString();

                        #region lịch thứ 2
                        string thu2SQL = dtr["monday_schedule"].ToString();
                        if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu2 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu2SQL);
                        }
                        #endregion
                        #region lịch thứ 3
                        string thu3SQL = dtr["tuesday_schedule"].ToString();
                        if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu3 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu3SQL);
                        }
                        #endregion
                        #region lịch thứ 4
                        string thu4SQL = dtr["wednesday_schedule"].ToString();
                        if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu4 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu4SQL);
                        }
                        #endregion
                        #region lịch thứ 5
                        string thu5SQL = dtr["thursday_schedule"].ToString();
                        if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu5 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu5SQL);
                        }
                        #endregion
                        #region lịch thứ 6
                        string thu6SQL = dtr["friday_schedule"].ToString();
                        if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu6 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu6SQL);
                        }
                        #endregion
                        #region lịch thứ 7
                        string thu7SQL = dtr["saturday_schedule"].ToString();
                        if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu7 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu7SQL);
                        }
                        #endregion
                        #region lịch chủ nhật
                        string chuNhatSQL = dtr["sunday_schedule"].ToString();
                        if (chuNhatSQL != "" && chuNhatSQL.Contains("[") && chuNhatSQL.Contains("]"))
                        {
                            lichMoCua.ListLichChuNhat = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(chuNhatSQL);
                        }
                        #endregion

                        loaded.Add(lichMoCua);

                        if (lichMoCua.IsActive)
                        {
                            #region lịch Active
                            #region lịch thứ 2
                            if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                            {
                                listLichThu2 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu2SQL);
                            }
                            #endregion
                            #region lịch thứ 3
                            if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                            {
                                listLichThu3 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu3SQL);
                            }
                            #endregion
                            #region lịch thứ 4
                            if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                            {
                                listLichThu4 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu4SQL);
                            }
                            #endregion
                            #region lịch thứ 5
                            if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                            {
                                listLichThu5 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu5SQL);
                            }
                            #endregion
                            #region lịch thứ 6
                            if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                            {
                                listLichThu6 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu6SQL);
                            }
                            #endregion
                            #region lịch thứ 7
                            if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                            {
                                listLichThu7 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu7SQL);
                            }
                            #endregion
                            #region lịch chủ nhật
                            if (chuNhatSQL != "" && chuNhatSQL.Contains("[") && chuNhatSQL.Contains("]"))
                            {
                                listLichCN = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(chuNhatSQL);
                            }
                            #endregion
                            #endregion
                        }
                    }

                    dt.Dispose();
                }
                lichMoCuas = loaded;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        #endregion
        #region vehicle
        // load vehicle, danh sách đen, đặc biệt
        public void LoadVehicle()
        {
            try
            {
                vehicles.Clear();
                DataTable table = Repo.Vehicles.GetActiveTable();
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
                                Vehicle vehicle = new Vehicle();

                                vehicle.ID = Convert.ToInt32(dtr["id"].ToString());
                                vehicle.PlateNumber = dtr["plate_number"].ToString();

                                vehicle.VehicleType = dtr["vehicle_type"].ToString();
                                vehicle.VehicleColor = dtr["vehicle_color"].ToString();
                                vehicle.VehicleBrand = dtr["vehicle_brand"].ToString();
                                vehicle.VehicleModel = dtr["vehicle_model"].ToString();
                                vehicle.VehicleGroup = dtr["vehicle_group"].ToString();
                                vehicle.VehicleDetailInfo = dtr["vehicle_detail_info"].ToString();

                                vehicle.OwnerCode = dtr["owner_code"].ToString();
                                vehicle.OwnerName = dtr["owner_name"].ToString();


                                vehicle.OwnerBirthday = new DateTime (1970,1,1);
                                if (!string.IsNullOrEmpty(dtr["owner_birthday"].ToString()))
                                {
                                    vehicle.OwnerBirthday = Convert.ToDateTime(dtr["owner_birthday"].ToString());
                                }
                                    
                                    
                                if (dtr["owner_gender"].ToString() != null && dtr["owner_gender"].ToString() != "")
                                {
                                    vehicle.OwnerSex = Convert.ToInt16(dtr["owner_gender"].ToString());
                                }
                                vehicle.OwnerPhone = dtr["owner_phone"].ToString();
                                vehicle.OwnerAddress = dtr["owner_address"].ToString();
                                vehicle.OwnerGroup = dtr["owner_group"].ToString();
                                vehicle.OwnerCompany = dtr["owner_company"].ToString();
                                vehicle.OwnerDepartment = dtr["owner_department"].ToString();
                                vehicle.OwnerDetailInfo = dtr["owner_detail_info"].ToString();
                                vehicle.Nhom = dtr["group_name"].ToString();
                                vehicle.DatePhatLenhTruyTim = Convert.ToDateTime(dtr["wanted_order_date"].ToString());
                                vehicle.DonViTruyTim = dtr["wanted_unit"].ToString();
                                vehicle.LyDoTruyTim = dtr["wanted_reason"].ToString();
                                vehicle.DonViCanCanhBao = dtr["alert_unit"].ToString();

                                if (dtr["is_blacklist"].ToString() != null && dtr["is_blacklist"].ToString() != "")
                                {
                                    vehicle.BlackList = Convert.ToInt16(dtr["is_blacklist"].ToString());
                                }
                                vehicle.BlackListGroupName = dtr["blacklist_group_name"].ToString();

                                if (dtr["is_whitelist"].ToString() != null && dtr["is_whitelist"].ToString() != "")
                                {
                                    vehicle.WhiteList = Convert.ToInt16(dtr["is_whitelist"].ToString());
                                }
                                vehicle.WhiteListGroupName = dtr["whitelist_group_name"].ToString();

                                if (dtr["status"].ToString() != null && dtr["status"].ToString() != "") 
                                { 
                                    vehicle.Status = Convert.ToInt16(dtr["status"].ToString()); 
                                }
                                vehicle.Description = dtr["description"].ToString();

                                vehicles.Add(vehicle);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(Lang.T("Lỗi truy cập CSDL/LoadVehicle(): ") + ex.Message);
                            logger.Error(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table User: " + ex.Message);
            }
        }

        // add vehicle
        public bool AddVehicle(string plateNumber, string vehicleType, string vehicleColor, string vehicleBrand, string vehicleModel, string vehicleGroup, string vehicleDetailInfo, 
            string ownerCode, string ownerName, DateTime ownerBirthday, int ownerSex, string ownerPhone, string ownerAddress, string ownerGroup, string ownerCompany, string ownerDepartment, string ownerDetailInfo,
            string nhom, DateTime ngayPhatLenhTruyTim, string donViTruyTim, string lyDoTruyTim, string donViCanCanhBao, int blackList, string blackListGroupName, int whiteList, string whiteListGroupName, int status, string description)
        {


            try
            {
                if (status == 0)
                {
                    string mota = "thêm biển số đen " + plateNumber;
                    AppState.configs.GhiLog(mota);
                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    AppState.configs.GhiLog(mota);
                }
                var vRec = RepoMap.Vehicle(0, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Try(() => Repo.Vehicles.Insert(vRec) > 0))
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return false;
            }
        }
        public bool AddVehicle(Vehicle vehicle)
        {
            try
            {

                string plateNumber = vehicle.PlateNumber;
                string vehicleType = vehicle.VehicleType;
                string vehicleColor = vehicle.VehicleColor;
                string vehicleBrand = vehicle.VehicleBrand;
                string vehicleModel = vehicle.VehicleModel;
                string vehicleGroup = vehicle.VehicleGroup;
                string vehicleDetailInfo = vehicle.VehicleDetailInfo;
                string ownerCode = vehicle.OwnerCode;
                string ownerName = vehicle.OwnerName;
                DateTime ownerBirthday = vehicle.OwnerBirthday;
                int ownerSex = vehicle.OwnerSex;
                string ownerPhone = vehicle.OwnerPhone;
                string ownerAddress = vehicle.OwnerAddress;
                string ownerGroup = vehicle.OwnerGroup;
                string ownerCompany = vehicle.OwnerCompany;
                string ownerDepartment = vehicle.OwnerDepartment;
                string ownerDetailInfo = vehicle.OwnerDetailInfo;
                string nhom = vehicle.Nhom;
                DateTime ngayPhatLenhTruyTim = vehicle.DatePhatLenhTruyTim;
                string donViTruyTim = vehicle.DonViTruyTim;
                string lyDoTruyTim = vehicle.LyDoTruyTim;
                string donViCanCanhBao = vehicle.DonViCanCanhBao;
                int blackList = vehicle.BlackList;
                string blackListGroupName = vehicle.BlackListGroupName;
                int whiteList = vehicle.WhiteList;
                string whiteListGroupName = vehicle.WhiteListGroupName;
                int status = vehicle.Status;
                string description = vehicle.Description;

                
                if (status == 0)
                {
                    string mota = "thêm biển số đen " + plateNumber;
                    AppState.configs.GhiLog(mota);

                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    AppState.configs.GhiLog(mota);

                }
                var vRec = RepoMap.Vehicle(0, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Try(() => Repo.Vehicles.Insert(vRec) > 0))
                {

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return false;
            }
        }

        // edit vehicle
        public bool EditVehicle(Vehicle currentVehicle,
                                string plateNumber, string vehicleType, string vehicleColor, string vehicleBrand, string vehicleModel, string vehicleGroup, string vehicleDetailInfo,
                                string ownerCode, string ownerName,DateTime ownerBirthday, int ownerSex, string ownerPhone, string ownerAddress, string ownerGroup, string ownerCompany, string ownerDepartment, string ownerDetailInfo,
                                string nhom, DateTime ngayPhatLenhTruyTim, string donViTruyTim, string lyDoTruyTim, string donViCanCanhBao, int blackList, string blackListGroupName, int whiteList, string whiteListGroupName, int status, string description
                                )
        {
            try
            {
                if (status == 0)
                {
                    string mota = "sửa biển số đen " + plateNumber;
                    AppState.configs.GhiLog(mota);

                }
                else
                {
                    string mota = "sửa biển số đặc biệt " + plateNumber;
                    AppState.configs.GhiLog(mota);

                }

                var vRec = RepoMap.Vehicle(currentVehicle.ID, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Try(() => Repo.Vehicles.Update(vRec)))
                {
                    currentVehicle.PlateNumber = plateNumber ;

                    currentVehicle.VehicleType = vehicleType ;
                    currentVehicle.VehicleColor = vehicleColor;
                    currentVehicle.VehicleBrand = vehicleBrand ;
                    currentVehicle.VehicleModel = vehicleModel ;
                    currentVehicle.VehicleGroup = vehicleGroup ;
                    currentVehicle.VehicleDetailInfo =  vehicleDetailInfo ;

                    currentVehicle.OwnerCode =  ownerCode  ;
                    currentVehicle.OwnerName =  ownerName  ;
                    currentVehicle.OwnerBirthday = ownerBirthday;
                    currentVehicle.OwnerSex = ownerSex;
                    currentVehicle.OwnerPhone =  ownerPhone ;
                    currentVehicle.OwnerAddress =  ownerAddress  ;
                    currentVehicle.OwnerGroup =  ownerGroup  ;
                    currentVehicle.OwnerCompany =  ownerCompany  ;
                    currentVehicle.OwnerDepartment =  ownerDepartment  ;
                    currentVehicle.OwnerDetailInfo =  ownerDetailInfo  ;

                    currentVehicle.Nhom = nhom;
                    currentVehicle.DatePhatLenhTruyTim =  ngayPhatLenhTruyTim  ;
                    currentVehicle.DonViTruyTim =  donViTruyTim ;
                    currentVehicle.LyDoTruyTim =  lyDoTruyTim ;
                    currentVehicle.DonViCanCanhBao = donViCanCanhBao;

                    currentVehicle.BlackList =  blackList  ;
                    currentVehicle.BlackListGroupName = blackListGroupName ;
                    currentVehicle.WhiteList =  whiteList ;
                    currentVehicle.WhiteListGroupName =  whiteListGroupName ;

                    currentVehicle.Status =  status ;
                    currentVehicle.Description = description;
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return false;
            }
        }

        // delete vehicle
        public bool DeleteVehicle(Vehicle vehicle)
        {
            try
            {
                if (vehicle.Status == 0)
                {
                    string mota = "xóa biển số đen " + vehicle.PlateNumber;
                    AppState.configs.GhiLog(mota);

                }
                else
                {
                    string mota = "xóa biển số đặc biệt " + vehicle.PlateNumber;
                    AppState.configs.GhiLog(mota);

                }


                if (Try(() => Repo.Vehicles.Delete(vehicle.ID)))
                {
                    vehicles.Remove(vehicle);

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table User: " + ex.Message);
                return false;
            }
        }


        #endregion


        #region delete check in event
        // xóa sự kiện vào
        #endregion
    }
}
