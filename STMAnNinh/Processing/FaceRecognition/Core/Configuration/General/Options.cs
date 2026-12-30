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
using Pg;
using Serilog;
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
            // Chá»‰ cÃ²n má»¥c Ä‘Ã­ch nháº­n diá»‡n OEM (áº©n menu bÃ¡o cÃ¡o á»Ÿ MainForm, giao diá»‡n bÃ¡o cÃ¡o báº£n BTLTÄ);
            // tÃªn / mÃ´ táº£ / copyright hiá»ƒn thá»‹ giá» do about.txt quyáº¿t Ä‘á»‹nh qua StaticPool.LoadAbout().
            oemInfo = "";
            if (File.Exists(oemInfoFilePath))
            {
                oemInfo = File.ReadAllText(oemInfoFilePath);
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
                    dsPhongBan = Json.Deserialize<List<string>>(list_SQL) ?? new List<string>();
                    list_SQL = dtr["positions_json"].ToString();
                    dsChucVu = Json.Deserialize<List<string>>(list_SQL) ?? new List<string>();
                    list_SQL = dtr["groups_json"].ToString();
                    dsNhom = Json.Deserialize<List<string>>(list_SQL) ?? new List<string>();
                    list_SQL = dtr["locations_json"].ToString();
                    dsDiaDiem = Json.Deserialize<List<string>>(list_SQL) ?? new List<string>();

                    list_SQL = dtr["alert_handling_notes_json"].ToString();
                    dsGhiChuXuLyCanhBao = Json.Deserialize<List<string>>(list_SQL) ?? new List<string>();

                    thongTinMQTTServer = Json.Deserialize<MQTTCauHinh>(dtr["mqtt_server_json"].ToString());

                    gioiHanLicenseCam = Convert.ToInt32(dtr["camera_license_limit"].ToString());
             
                    minChieuRongKMPhatHien = Convert.ToInt32(dtr["min_face_detect_width"].ToString());
                    maxChieuRongKMPhatHien = Convert.ToInt32(dtr["max_face_detect_width"].ToString());
          
                    isKhoaAdamKhiKhongCoSuKien = Convert.ToBoolean(dtr["is_lock_adam_when_no_event"].ToString());
                    isLuuFileAnhTruocKhiNhanDang = Convert.ToBoolean(dtr["is_save_image_before_recognition"].ToString());

                    string gioiHanEmotion = dtr["emotion_confidence_threshold_json"].ToString();
                    if (gioiHanEmotion != "")
                        nguongConfidenceEmotion = Json.Deserialize<NguongConfidenceEmotion>(gioiHanEmotion);
                                             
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
                MessageBox.Show("KhÃ´ng Ä‘á»c Ä‘Æ°á»£c thiáº¿t láº­p há»‡ thá»‘ng. " + UserError.Text(ex), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong LoadOptions", ex);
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
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong DeleteImage", ex);
            }
        }

        // cáº­p nháº­t cÃ¡c tÃ¹y chá»n
        public void UpdateOption()
        {
            try
            {
                string luuDSPhongBan = Json.SerializeIndented(dsPhongBan);
                string luuDSChucVu = Json.SerializeIndented(dsChucVu);
                string luuDSNhom = Json.SerializeIndented(dsNhom);
                string luuDSDiaDiem = Json.SerializeIndented(dsDiaDiem);
                string luuDSGhiChuXuLyCanhBao = Json.SerializeIndented(dsGhiChuXuLyCanhBao);
                string ttMQTTServer = Json.SerializeIndented(thongTinMQTTServer);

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
                    MessageBox.Show("CÃ³ lá»—i lÆ°u dá»¯ liá»‡u");
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong UpdateOption", ex);
            }
        }

        public void UpdateCapNhapThongTin()
        {
            try
            {
                if (!Database.Try(() => { Repo.Options.Touch(DateTime.Now, true); return true; }))
                {
                    MessageBox.Show("CÃ³ lá»—i lÆ°u dá»¯ liá»‡u");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong UpdateCapNhapThongTin", ex);
            }
        }

        public void UpdateCapNhapThongTinCamera()
        {
            try
            {
                if (!Database.Try(() => { Repo.Options.Touch(DateTime.Now, false); return true; }))
                {
                    MessageBox.Show("CÃ³ lá»—i lÆ°u dá»¯ liá»‡u");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong UpdateCapNhapThongTinCamera", ex);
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
                    companyName = dtr["company_name"].ToString();
                    companyAddress = dtr["company_address"].ToString();
                    companyTel = dtr["company_tel"].ToString();
                    companyWebsite = dtr["website"].ToString();
                    if (dtr["logo_company_image"] != DBNull.Value)
                    {
                        logoCompanyImage = byteArrayToImage((byte[])dtr["logo_company_image"]);
                    }
                    else
                        logoCompanyImage = null;

                    companyNameReport = dtr["company_name_report"].ToString();
                    companyAddressReport = dtr["company_address_report"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("KhÃ´ng Ä‘á»c Ä‘Æ°á»£c thÃ´ng tin Ä‘Æ¡n vá»‹. " + UserError.Text(ex), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong LoadCompanyInfo", ex);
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

        // cáº­p nháº­t thÃ´ng tin vá» Ä‘Æ¡n vá»‹ sá»­ dá»¥ng
        public void UpdateCompanyInfo(string companyName, string companyAddress, string tel, string website, Image logoImage, string companyNameReport, string companyAddressReport)
        {
            #region company info


            byte[] logoCompanyByte = SilverSea.Untilities.ByteUntils.GetByteArray(logoImage);
            #endregion

            if (Database.Try(() => { Repo.Company.Update(companyName, companyAddress, tel, website, logoCompanyByte, companyNameReport, companyAddressReport); return true; }))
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
                MessageBox.Show("ÄÃ£ xáº£y ra lá»—i khi cáº­p nháº­t thÃ´ng tin vá» ÄÆ¡n vá»‹ sá»­ dá»¥ng");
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
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong LayThongTinKhaiBao", ex);
            }
        }
    }
}
