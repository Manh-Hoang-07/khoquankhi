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
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Mqtt;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        public void LoadOEMinfo()
        {
            oemInfo = "";
            // check file existance
            if (File.Exists(oemInfoFilePath))
            {
                oemInfo = File.ReadAllText(oemInfoFilePath);
            }

            if (oemInfo == "PMH")
            {
                StaticPool.SystemName = "STM AI AN NINH BIỂN BẠC";
                StaticPool.SystemDescription = "PHẦN MỀM NHẬN DẠNG AI AN NINH";
                StaticPool.copyright = "Copyright © Silver Sea Software 2010 - 2023";
                StaticPool.buildDate = "Buid Date: 19/04/2023";
            }

            else if (oemInfo == "MOBIFONE")
            {
                StaticPool.SystemName = "mFACE RECOGNITION";
                StaticPool.SystemDescription = "PHẦN MỀM NHẬN DẠNG AI AN NINH";
                StaticPool.copyright = "Copyright © Mobifone Global - 2023";
                StaticPool.buildDate = "Buid Date: 19/04/2023";
            }
        }

        #region Load Option
        public void LoadOptions()
        {
            try
            {
                DataTable dt = Repo.Options.GetTable();
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];            
                    soBanGhiPhanTrang = Convert.ToInt32(dtr["page_record_count"].ToString());
                    soKhuonMatPhanTrang = Convert.ToInt32(dtr["page_face_count"].ToString());
                    string list_SQL = dtr["departments_json"].ToString();
                    dsPhongBan = JsonConvert.DeserializeObject<List<string>>(list_SQL) ?? new List<string>();
                    list_SQL = dtr["positions_json"].ToString();
                    dsChucVu = JsonConvert.DeserializeObject<List<string>>(list_SQL) ?? new List<string>();
                    list_SQL = dtr["groups_json"].ToString();
                    dsNhom = JsonConvert.DeserializeObject<List<string>>(list_SQL) ?? new List<string>();
                    list_SQL = dtr["locations_json"].ToString();
                    dsDiaDiem = JsonConvert.DeserializeObject<List<string>>(list_SQL) ?? new List<string>();

                    list_SQL = dtr["alert_handling_notes_json"].ToString();
                    dsGhiChuXuLyCanhBao = JsonConvert.DeserializeObject<List<string>>(list_SQL) ?? new List<string>();

                    thongTinMQTTServer = JsonConvert.DeserializeObject<MQTTCauHinh>(dtr["mqtt_server_json"].ToString());

                    gioiHanLicenseCam = Convert.ToInt32(dtr["camera_license_limit"].ToString());
             
                    minChieuRongKMPhatHien = Convert.ToInt32(dtr["min_face_detect_width"].ToString());
                    maxChieuRongKMPhatHien = Convert.ToInt32(dtr["max_face_detect_width"].ToString());
          
                    isKhoaAdamKhiKhongCoSuKien = Convert.ToBoolean(dtr["is_lock_adam_when_no_event"].ToString());
                    isLuuFileAnhTruocKhiNhanDang = Convert.ToBoolean(dtr["is_save_image_before_recognition"].ToString());

                    string gioiHanEmotion = dtr["emotion_confidence_threshold_json"].ToString();
                    if (gioiHanEmotion != "")
                        nguongConfidenceEmotion = JsonConvert.DeserializeObject<NguongConfidenceEmotion>(gioiHanEmotion);
                                             
                    tgGomNhom = Convert.ToInt32(dtr["group_merge_seconds"].ToString());
                    isLuuKMKhongCoDacTrung = Convert.ToBoolean(dtr["is_save_face_without_feature"].ToString());

                    nguongScoreThapNhat = Convert.ToDouble(dtr["min_score_threshold"].ToString());
                    nguongScoreCaoNhat = Convert.ToDouble(dtr["max_score_threshold"].ToString());
                    nguongChonTrackbarDoiChieu = Convert.ToInt32(dtr["match_trackbar_threshold"].ToString());
                    nguongChonTrackbarDoiChieu2 = Convert.ToInt32(dtr["match_trackbar_threshold2"].ToString());

                    ghKetQuaTrongElasticSearch = Convert.ToInt32(dtr["elasticsearch_result_limit"].ToString());
                    soThangLuuDuLieuFaceSearch = Convert.ToInt32(dtr["face_search_retention_months"].ToString());
                    isGomNhomDoiChieuGiong = Convert.ToBoolean(dtr["is_group_similar_match"].ToString());
                    isGomNhomDoiChieuKhac = Convert.ToBoolean(dtr["is_group_different_match"].ToString());
                    diemGHGomNhomDoiChieuKhac = Convert.ToDouble(dtr["different_match_group_score_limit"].ToString());
                    isTuoiGioiTinh = Convert.ToBoolean(dtr["is_age_gender"].ToString());
                    isFaceEmotion = Convert.ToBoolean(dtr["is_emotion"].ToString());
                    isFaceKhauTrangKinhRau = Convert.ToBoolean(dtr["is_mask_glasses_beard"].ToString());
         
                    isHienKemAnhDangKy = Convert.ToBoolean(dtr["is_show_registered_image"].ToString());
                    isDatNguongRiengChoMatRoNet = Convert.ToBoolean(dtr["is_separate_threshold_for_clear_face"].ToString());
                    doRongKMNguong2 = Convert.ToInt32(dtr["face_width_threshold2"].ToString());
                    thoiGianHienCanhBaoPopup = Convert.ToInt32(dtr["alert_countdown_seconds"].ToString());

                    postRestService = Convert.ToInt32(dtr["post_rest_service"].ToString());
                    gioiHanSoHangDoiGuiDenAi = Convert.ToInt32(dtr["extra_recognition_face_count"].ToString());
                    gioiHanTongThoiGianNhanDang = Convert.ToInt32(dtr["lock_recognition_after_open_seconds"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tbl_options: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadOptions", ex);
            }
        }
        public void DeleteImage(string path)
        {
            try
            {
                if (path != "" && System.IO.File.Exists(path))
                {

                    System.IO.File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DeleteImage", ex);
            }
        }

        // cập nhật các tùy chọn
        public void UpdateOption()
        {
            try
            {
                string luuDSPhongBan = JsonConvert.SerializeObject(dsPhongBan, Newtonsoft.Json.Formatting.Indented);
                string luuDSChucVu = JsonConvert.SerializeObject(dsChucVu, Newtonsoft.Json.Formatting.Indented);
                string luuDSNhom = JsonConvert.SerializeObject(dsNhom, Newtonsoft.Json.Formatting.Indented);
                string luuDSDiaDiem = JsonConvert.SerializeObject(dsDiaDiem, Newtonsoft.Json.Formatting.Indented);
                string luuDSGhiChuXuLyCanhBao = JsonConvert.SerializeObject(dsGhiChuXuLyCanhBao, Newtonsoft.Json.Formatting.Indented);
                string ttMQTTServer = JsonConvert.SerializeObject(thongTinMQTTServer, Newtonsoft.Json.Formatting.Indented);

                var cols = new Dictionary<string, object>
                {
                    { "page_record_count", soBanGhiPhanTrang },
                    { "page_face_count", soKhuonMatPhanTrang },
                    { "departments_json", luuDSPhongBan },
                    { "positions_json", luuDSChucVu },
                    { "groups_json", luuDSNhom },
                    { "locations_json", luuDSDiaDiem },
                    { "alert_handling_notes_json", luuDSGhiChuXuLyCanhBao },
                    { "min_face_detect_width", minChieuRongKMPhatHien },
                    { "max_face_detect_width", maxChieuRongKMPhatHien },
                    { "group_merge_seconds", tgGomNhom },
                    { "is_save_face_without_feature", isLuuKMKhongCoDacTrung },
                    { "min_score_threshold", nguongScoreThapNhat },
                    { "max_score_threshold", nguongScoreCaoNhat },
                    { "elasticsearch_result_limit", ghKetQuaTrongElasticSearch },
                    { "face_search_retention_months", soThangLuuDuLieuFaceSearch },
                    { "match_trackbar_threshold", nguongChonTrackbarDoiChieu },
                    { "match_trackbar_threshold2", nguongChonTrackbarDoiChieu2 },
                    { "is_group_similar_match", isGomNhomDoiChieuGiong },
                    { "is_group_different_match", isGomNhomDoiChieuKhac },
                    { "different_match_group_score_limit", diemGHGomNhomDoiChieuKhac },
                    { "is_age_gender", isTuoiGioiTinh },
                    { "is_show_registered_image", isHienKemAnhDangKy },
                    { "is_separate_threshold_for_clear_face", isDatNguongRiengChoMatRoNet },
                    { "face_width_threshold2", doRongKMNguong2 },
                    { "mqtt_server_json", ttMQTTServer },
                    { "alert_countdown_seconds", thoiGianHienCanhBaoPopup },
                    { "is_emotion", isFaceEmotion },
                    { "extra_recognition_face_count", gioiHanSoHangDoiGuiDenAi },
                    { "lock_recognition_after_open_seconds", gioiHanTongThoiGianNhanDang },
                    { "is_mask_glasses_beard", isFaceKhauTrangKinhRau },
                };
                if (!Database.Try(() => { Repo.Options.Update(cols); return true; }))
                {
                    MessageBox.Show("Có lỗi lưu dữ liệu");
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong UpdateOption", ex);
            }
        }

        public void UpdateCapNhapThongTin()
        {
            try
            {
                if (!Database.Try(() => { Repo.Options.Touch(DateTime.Now, true); return true; }))
                {
                    MessageBox.Show("Có lỗi lưu dữ liệu");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong UpdateCapNhapThongTin", ex);
            }
        }

        public void UpdateCapNhapThongTinCamera()
        {
            try
            {
                if (!Database.Try(() => { Repo.Options.Touch(DateTime.Now, false); return true; }))
                {
                    MessageBox.Show("Có lỗi lưu dữ liệu");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong UpdateCapNhapThongTinCamera", ex);
            }
        }
        #endregion

        #region Load Company Info
        public void LoadCompanyInfo()
        {
            try
            {
                DataTable dt = Repo.Company.GetTable();
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];

                    // read setting
                    companyName = SilverSea.Registration.CryptorEngine.Decrypt(dtr["company_name"].ToString(), true);
                    companyAddress = SilverSea.Registration.CryptorEngine.Decrypt(dtr["company_address"].ToString(), true);
                    companyTel = dtr["company_tel"].ToString();
                    companyWebsite = SilverSea.Registration.CryptorEngine.Decrypt(dtr["website"].ToString(), true);
                    if (dtr["logo_company_image"] != DBNull.Value)
                    {
                        logoCompanyImage = byteArrayToImage((byte[])dtr["logo_company_image"]);
                    }
                    else
                        logoCompanyImage = null;

                    companyNameReport = SilverSea.Registration.CryptorEngine.Decrypt(dtr["company_name_report"].ToString(), true);
                    companyAddressReport = SilverSea.Registration.CryptorEngine.Decrypt(dtr["company_address_report"].ToString(), true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tbl_company_infos: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadCompanyInfo", ex);
            }
        }
        public byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }
        public Image byteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }

        // cập nhật thông tin về đơn vị sử dụng
        public void UpdateCompanyInfo(string companyName, string companyAddress, string tel, string website, Image logoImage, string companyNameReport, string companyAddressReport)
        {
            #region company info
            string companyName1 = SilverSea.Registration.CryptorEngine.Encrypt(companyName, true);
            string companyAddress1 = SilverSea.Registration.CryptorEngine.Encrypt(companyAddress, true);
            string website1 = SilverSea.Registration.CryptorEngine.Encrypt(website, true);

            string companyNameReport1 = SilverSea.Registration.CryptorEngine.Encrypt(companyNameReport, true);
            string companyAddressReport1 = SilverSea.Registration.CryptorEngine.Encrypt(companyAddressReport, true);

            byte[] logoCompanyByte = SilverSea.Untilities.ByteUntils.GetByteArray(logoImage);
            #endregion

            if (Database.Try(() => { Repo.Company.Update(companyName1, companyAddress1, tel, website1, logoCompanyByte, companyNameReport1, companyAddressReport1); return true; }))
            {
                this.companyName = companyName;
                this.companyAddress = companyAddress;
                this.companyTel = tel;
                this.companyWebsite = website;
                this.companyNameReport = companyNameReport;
                this.companyAddressReport = companyAddressReport;
            }
            else
            {
                MessageBox.Show("Đã xảy ra lỗi khi cập nhật thông tin về Đơn vị sử dụng");
            }
        }

        #endregion

        public void LayThongTinKhaiBao()
        {
            try
            {
                CameraSetupService.LoadCameraConfigFile();
                MonitorPointService.LoadDiemGS();

                LoadAppSettingFile();
                LoadOptions();

                AccessManager.LoadUsers();
                EmployeeService.LoadNhanviens();
                VehicleService.LoadVehicle();
                LoadCompanyInfo();
                DoorScheduleService.LoadLichMoCuas();


            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LayThongTinKhaiBao", ex);
            }
        }
    }
}
