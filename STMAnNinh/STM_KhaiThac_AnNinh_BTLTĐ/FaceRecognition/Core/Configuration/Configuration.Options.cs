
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
using STM_KhaiThac_AnNinh.Models;
using STM_KhaiThac_AnNinh.Models.Settings;
using RestSharp;

namespace STM_KhaiThac_AnNinh.Core
{
    /// <summary>Tùy chọn (tbl_options), thông tin đơn vị, file cấu hình CSDL.</summary>
    public partial class Configuration
    {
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
                    thongTinMQTTServer = JsonConvert.DeserializeObject<MQTTCauHinh>(dtr["mqtt_server_json"].ToString());

                    list_SQL = dtr["alert_handling_notes_json"].ToString();
                    dsGhiChuXuLyCanhBao = JsonConvert.DeserializeObject<List<string>>(list_SQL) ?? new List<string>();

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
                    isHienKemAnhDangKy = Convert.ToBoolean(dtr["is_show_registered_image"].ToString());
                    isDatNguongRiengChoMatRoNet = Convert.ToBoolean(dtr["is_separate_threshold_for_clear_face"].ToString());
                    doRongKMNguong2 = Convert.ToInt32(dtr["face_width_threshold2"].ToString());
                    isFaceEmotion = Convert.ToBoolean(dtr["is_emotion"].ToString());
                    isFaceKhauTrangKinhRau = Convert.ToBoolean(dtr["is_mask_glasses_beard"].ToString());

                    isHienMauDoiTuongCanhBao = Convert.ToBoolean(dtr["is_show_alert_color"].ToString());
                    thoiGianHienCanhBaoPopup = Convert.ToInt32(dtr["alert_countdown_seconds"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tbl_options: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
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
                    { "is_show_alert_color", isHienMauDoiTuongCanhBao },
                    { "is_emotion", isFaceEmotion },
                    { "is_mask_glasses_beard", isFaceKhauTrangKinhRau },
                    { "alert_countdown_seconds", thoiGianHienCanhBaoPopup },
                };
                if (!Try(() => { Repo.Options.Update(cols); return true; }))
                {
                    MessageBox.Show(Lang.T("Có lỗi lưu dữ liệu"));
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        public void UpdateCapNhapThongTin()
        {
            try
            {
                if (!Try(() => { Repo.Options.Touch(GetDateTimeFromServer(), true); return true; }))
                {
                    MessageBox.Show(Lang.T("Có lỗi lưu dữ liệu"));
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        public void UpdateCapNhapThongTinBS()
        {
            try
            {
                Try(() => { Repo.Options.Touch(GetDateTimeFromServer(), true); return true; });
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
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
                logger.Error(ex.ToString());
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

            if (Try(() => { Repo.Company.Update(companyName1, companyAddress1, tel, website1, logoCompanyByte, companyNameReport1, companyAddressReport1); return true; }))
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
                MessageBox.Show(Lang.T("Đã xảy ra lỗi khi cập nhật thông tin về Đơn vị sử dụng"));
            }
        }

        #endregion

        #region database config

        // Kết nối lưu ở configFile\connections.json (Models/Settings/AppConnections.cs).

        // đọc connections.json, chuyển file cấu hình cũ trước nếu còn. Không có file: null, error = null
        static AppConnections ReadConnections(out string error)
        {
            LegacyConfigMigration.Run(configFolder, connectionsFile, appSettingsFile);
            return JsonConfigFile.Load<AppConnections>(connectionsFile, out error);
        }

        /// <summary>
        /// Nạp kết nối CSDL chính và IP máy chủ vào các biến tĩnh. Chưa cấu hình hoặc file lỗi: ghi log (file lỗi thì báo),
        /// giữ giá trị mặc định và trả false; bước kiểm tra kết nối sau đó sẽ mời nhập lại kết nối.
        /// </summary>
        public static bool LoadConnectionSettings()
        {
            string error;
            AppConnections s = ReadConnections(out error);
            if (error != null)
            {
                StaticPool.SaveToLogFile(error);
                MessageBox.Show(error, Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (s == null || s.Database == null)
            {
                // máy mới cài chưa có kết nối là bình thường, không cần báo thêm
                logger.Warning("Chưa cấu hình kết nối CSDL (mục database trong " + connectionsFile + ").");
                return false;
            }

            IPMayChu = s.MainServerIp ?? "";
            ipMayXuLyKhuonMat = s.FaceServerIp ?? "";
            databaseServerName = s.Database.Server ?? "";
            databaseName = s.Database.Database ?? "";
            try
            {
                databaseUserName = DecryptSecret(s.Database.UserNameEncrypted);
                databasePassword = DecryptSecret(s.Database.PasswordEncrypted);
            }
            catch (Exception ex)
            {
                logger.Error("Không giải mã được tài khoản CSDL trong " + connectionsFile + ": " + ex.Message);
                databaseUserName = databasePassword = "";
            }
            return true;
        }

        /// <summary>
        /// Ghi kết nối CSDL chính (từ các biến tĩnh) vào connections.json, giữ nguyên các mục khác (VMS, Elasticsearch).
        /// Tài khoản và mật khẩu mã hóa bằng CryptorEngine. Dùng ở form cấu hình kết nối PostgreSQL. Lỗi thì ném.
        /// </summary>
        public static void SaveDatabaseConnection()
        {
            string error;
            AppConnections s = ReadConnections(out error);
            if (error != null) throw new InvalidOperationException(error);   // không ghi đè file đang lỗi (mất mục VMS/Elasticsearch)
            if (s == null) s = new AppConnections { MainServerIp = IPMayChu ?? "", FaceServerIp = ipMayXuLyKhuonMat ?? "" };

            s.Database = new DatabaseConnection
            {
                Server = databaseServerName ?? "",
                Database = databaseName ?? "",
                UserNameEncrypted = CryptorEngine.Encrypt(databaseUserName ?? "", true),
                PasswordEncrypted = CryptorEngine.Encrypt(databasePassword ?? "", true),
            };
            JsonConfigFile.Save(connectionsFile, s);
        }

        /// <summary>Nạp kết nối CSDL ghi hình ViewPro/VMS. Chưa cấu hình hoặc lỗi thì trả false (đã ghi log), không báo.</summary>
        static bool LoadVmsDatabase()
        {
            string error;
            AppConnections s = ReadConnections(out error);
            if (s == null || s.VmsDatabase == null) return false;

            try
            {
                databaseUserName_Cam = DecryptSecret(s.VmsDatabase.UserNameEncrypted);
                databasePassword_Cam = DecryptSecret(s.VmsDatabase.PasswordEncrypted);
            }
            catch (Exception ex)
            {
                logger.Error("Không giải mã được tài khoản CSDL VMS trong " + connectionsFile + ": " + ex.Message);
                return false;
            }
            databaseServerName_Cam = s.VmsDatabase.Server ?? "";
            databaseName_Cam = s.VmsDatabase.Database ?? "";
            return true;
        }

        /// <summary>Mục elasticsearch trong connections.json; chưa cấu hình hoặc lỗi thì null, error = lý do.</summary>
        static ElasticsearchConnection LoadElasticsearchConnection(out string error)
        {
            AppConnections s = ReadConnections(out error);
            if (error != null) return null;
            if (s == null || s.Elasticsearch == null)
            {
                error = Lang.T("Chưa cấu hình Elasticsearch (mục elasticsearch trong ") + connectionsFile + Lang.T("; đặt bằng Tools\\DatTaiKhoanElastic.ps1).");
                return null;
            }
            return s.Elasticsearch;
        }

        // giải mã tài khoản/mật khẩu CryptorEngine; rỗng thì rỗng
        static string DecryptSecret(string encrypted)
        {
            return string.IsNullOrEmpty(encrypted) ? "" : CryptorEngine.Decrypt(encrypted, true);
        }

        public static bool CheckDatabaseConnection()
        {
            bool ret = false;

            // Nếu CSDL PostgreSQL nằm trên máy này thì bật dịch vụ postgresql* đang dừng
            string host = databaseServerName.Split(':')[0].Trim().ToLower();
            if (host == "localhost" || host == "127.0.0.1" || host == "." || host == "::1")
            {
                try
                {
                    foreach (ServiceController sc in ServiceController.GetServices())
                    {
                        if (sc.ServiceName.StartsWith("postgresql", StringComparison.OrdinalIgnoreCase) && sc.Status == ServiceControllerStatus.Stopped)
                        {
                            sc.Start();
                            sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex.ToString());
                }
            }

            // database connection
            var checkDb = new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword });
            string checkError;
            ret = checkDb.Ping(out checkError);
            if (!ret)
                StaticPool.SaveToLogFile("CheckDatabaseConnection lỗi: " + checkError); // ghi nguyên nhân thật vào log

            return ret;
        }
        #endregion

    }
}
