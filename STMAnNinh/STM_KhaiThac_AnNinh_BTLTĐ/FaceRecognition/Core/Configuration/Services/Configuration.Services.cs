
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
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Integration.Mqtt;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Live;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core
{
    /// <summary>Mã hóa khóa API/Elasticsearch, video View100, MQTT.</summary>
    public partial class Configuration
    {
        #region kết nối Elasticsearch (biển số, đối chiếu khuôn mặt)
        /// <summary>
        /// Tạo clientES từ mục elasticsearch trong %ProgramData%\STM\STM_AnNinh_KhaiThac\connections.json. Không ném lỗi: chưa cấu hình, file sai, thiếu địa chỉ
        /// thì clientES = null, trả false và lý do trong error (đã ghi log). Tạo client không mở kết nối mạng nên không làm chậm khởi động.
        /// </summary>
        public bool ConnectElasticsearch(out string error)
        {
            clientES = null;
            try
            {
                var es = LoadElasticsearchConnection(out error);
                Uri uri;
                if (es == null) { }
                else if (string.IsNullOrWhiteSpace(es.Uri) || !Uri.TryCreate(es.Uri.Trim(), UriKind.Absolute, out uri))
                    error = Lang.T("Địa chỉ Elasticsearch (elasticsearch.uri) trống hoặc không hợp lệ: '") + es.Uri + "'";
                else
                {
                    clientES = CreateElasticClient(es, uri);
                }
            }
            catch (Exception ex)
            {
                error = Lang.T("Không tạo được kết nối Elasticsearch: ") + ex.Message;
            }

            if (error != null) AppLog.Add(LogType.Error, LogModule.App, "Lỗi kết nối Elasticsearch", data: new { error = error });
            return clientES != null;
        }
        #endregion

        public static ElasticClient CreateElasticClient(ElasticsearchConnection es, Uri uri)
        {
            var settings = new ConnectionSettings(uri).BasicAuthentication(es.Username ?? "", ConnectionSecret.Unprotect(es.Password));
            if (uri.Scheme == Uri.UriSchemeHttps)
                settings = settings.CertificateFingerprint(es.CertificateFingerprint ?? "");
            return new ElasticClient(settings);
        }

        #region mã hóa khóa API / Elasticsearch (AES-CBC, cùng khóa với phía Node)
        public string Encrypt(string toEncrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);



                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;


                    var encryptor = rijndaelManaged.CreateEncryptor(key, iv);
                    var msEncrypt = new MemoryStream();
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(toEncrypt);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
            catch (Exception)
            {
                return "";
            }
        }

        public string Decrypt(string toDecrypt)
        {
            return DecryptShared(toDecrypt);
        }

        public static string DecryptShared(string toDecrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);

                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;
                    using (var memoryStream = new MemoryStream(Convert.FromBase64String(toDecrypt)))
                    {
                        using (var cryptoStream = new CryptoStream(
                            memoryStream,
                            rijndaelManaged.CreateDecryptor(key, iv),
                            CryptoStreamMode.Read))
                        {
                            return new StreamReader(cryptoStream).ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion

        public string GetSyncID()
        {
            string syncID = System.Guid.NewGuid().ToString();
            if (string.IsNullOrEmpty(syncID))
                syncID = DateTime.Now.Ticks.ToString();

            return syncID;
        }

        public List<string> LoadTenCamAnNinh()
        {
            List<string> listTen = new List<string>();
            try
            {
                foreach (MonitoringPointRecord p in Repo.Points.GetAll().OrderBy(x => x.Id))
                    listTen.Add(p.Description ?? "");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Info, LogModule.App, "Lỗi trong LoadTenCamAnNinh", ex);
            }
            return listTen;
        }

        /// <summary>Giữ cho chỗ gọi cũ: chuyển sang bản có URL + token (bản cũ mở VLC với đường dẫn file trần nên VLC không phát được gì).</summary>
        public void MoVideoTuView100(double deltatime, string fileVideo, string tenCamera)
        {
            MoVideoTuView100(deltatime, fileVideo, -1, tenCamera);
        }
        /// <summary>
        /// Xem video quanh thời điểm sự kiện. Tìm file ghi hình bắt đầu gần nhất trước sự kiện; file ghi 15 phút, nếu sự kiện nằm sau thời điểm file được ghi xong
        /// (file chứa sự kiện đang ghi dở nên chưa có trong CSDL) thì báo chưa có video, KHÔNG ép VMS cắt file (mỗi file cố định 15 phút). Không phát
        /// nhầm cuối file cũ (trước đây vẫn phát file cũ ở giây vượt quá độ dài file nên xem không thấy gì).
        /// </summary>
        public async Task XemVideoSuKien(int maSoDiemGS, string tenCamera, DateTime thoiDiemSuKien)
        {
            try
            {
                DataTable dt = await Task.Run(() => Repo.RecordingFiles.GetLatestBefore(maSoDiemGS, thoiDiemSuKien, tenCamera));
                DataRow dtr = (dt != null && dt.Rows.Count > 0) ? dt.Rows[0] : null;
                if (dtr == null)
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Không có file ghi hình cho điểm giám sát", data: new { siteCode = maSoDiemGS, camera = tenCamera, at = thoiDiemSuKien });
                    MessageBox.Show(Lang.T("Không có file ghi hình của camera này tại thời điểm ") + thoiDiemSuKien.ToString("dd/MM/yyyy HH:mm:ss") + ".", "Xem video", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                DateTime batDauFile = Convert.ToDateTime(dtr["CreationTime"].ToString());
                DateTime ketThucFile = Convert.ToDateTime(dtr["LastWriteTime"].ToString());
                double delta = (thoiDiemSuKien - batDauFile).TotalSeconds;
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Tìm thấy file ghi hình", data: new { file = dtr["Location"].ToString(), start = batDauFile, end = ketThucFile, eventAt = thoiDiemSuKien, second = delta });
                if (thoiDiemSuKien > ketThucFile.AddSeconds(3))
                {
                    MessageBox.Show(Lang.T("Đoạn ghi hình chứa sự kiện lúc ") + thoiDiemSuKien.ToString("HH:mm:ss") + Lang.T(" chưa được lưu (file gần nhất chỉ ghi tới ") + ketThucFile.ToString("HH:mm:ss") + Lang.T("). File ghi hình 15 phút một file, hãy thử lại sau khi file đó ghi xong."), "Xem video", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                MoVideoTuView100(delta, dtr["Location"].ToString(), maSoDiemGS, tenCamera);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "[XemVideo] Lỗi khi xem video", ex);
                MessageBox.Show(ex.Message, "Xem video", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static string View100Server_Cam = "192.168.1.115";
        /// <summary>Số giây video phát trước / sau thời điểm xảy ra sự kiện khi bấm "Xem video".</summary>
        public const int VideoTruocSuKienGiay = 7;
        public const int VideoSauSuKienGiay = 10;
        public async void MoVideoTuView100(double deltatime, string fileVideo, int idGiamSat = -1, string tenCamera = null)
        {
            if (!PermissionGuard.Has(PermissionGuard.VideoView)) return;
            try
            {
                string ipView100 = View100Server_Cam;
                // máy VMS của điểm giám sát: theo mã điểm; sự kiện không lưu mã (0/-1) thì theo tên camera của sự kiện
                STM_KhaiThac_AnNinh.Models.Domain.DiemGS diemGs = idGiamSat > 0 ? diemGSs.GetDiemGiamSatByMaSoDiemGS(idGiamSat) : null;
                if (diemGs == null && !string.IsNullOrWhiteSpace(tenCamera)) diemGs = diemGSs.GetDiemGiamSatByTenDiemGS(tenCamera);
                if (diemGs != null && !string.IsNullOrWhiteSpace(diemGs.IPMayVMS)) ipView100 = diemGs.IPMayVMS.Trim();
                else AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Không xác định được máy VMS của điểm giám sát, dùng mặc định", data: new { siteId = idGiamSat, camera = tenCamera, ip = ipView100 });

                fileVideo = "http://" + ipView100 + ":" + vmsRecordPort + "/record/" + fileVideo;

                fileVideo = fileVideo.Replace(@"\", "/");

                // VMS mới yêu cầu token cho /record/ (không có token trả 401). Lấy ở luồng nền để không treo giao diện.
                string host = ipView100;
                string token = await Task.Run(() => LayTokenVms(host));
                string urlLog = fileVideo;   // bản ghi log: không chứa token
                if (!string.IsNullOrEmpty(token))
                    fileVideo += "?token=" + Uri.EscapeDataString(token);
                else
                {
                    MessageBox.Show(Lang.T("Không lấy được token đăng nhập máy ghi hình ") + ipView100 + Lang.T(" nên không phát được video (xem chi tiết trong thư mục logs)."), "Xem video", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!File.Exists(vlcLink))
                {
                    MessageBox.Show(Lang.T("Không tìm thấy trình phát VLC tại: ") + vlcLink, "Xem video", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // File VMS dài ~15 phút: chỉ phát đoạn quanh sự kiện (VideoTruocSuKienGiay trước, VideoSauSuKienGiay sau) rồi VLC tự đóng.
                double suKien = deltatime;
                int batDau = (int)Math.Max(0, Math.Floor(suKien - VideoTruocSuKienGiay));
                int ketThuc = (int)Math.Ceiling(Math.Max(suKien, 0) + VideoSauSuKienGiay);
                string tuyChonThoiGian = "--start-time=" + batDau.ToString(CultureInfo.InvariantCulture) +
                                         " --stop-time=" + ketThuc.ToString(CultureInfo.InvariantCulture) + " --play-and-exit";

                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Phát video sự kiện", data: new { eventSecond = suKien, start = batDau, stop = ketThuc, url = urlLog });

                // cắt riêng đoạn quanh sự kiện để VLC chỉ hiện đúng đoạn đó (không phải cả file 15 phút); cắt không được thì phát thẳng từ máy VMS
                string nguon = fileVideo;
                string doanCat = await Task.Run(() => CatDoanVideo(nguon, batDau, ketThuc - batDau));
                string thamSo = doanCat != null
                    ? "--play-and-exit \"" + doanCat + "\""
                    : tuyChonThoiGian + " \"" + fileVideo + "\"";
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Mở trình phát VLC", data: new { vlc = vlcLink, exists = File.Exists(vlcLink), ip = ipView100, hasToken = !string.IsNullOrEmpty(token) });
                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                startInfo.WorkingDirectory = Path.GetDirectoryName(vlcLink);
                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = "/c vlc.exe " + thamSo;

                process.StartInfo = startInfo;
                process.Start();
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Đã chạy cmd", data: new { pid = process.Id });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "[XemVideo] MoVideoTuView100 lỗi", ex);
            }
        }
        /// <summary>
        /// Dùng ffmpeg.exe cạnh phần mềm cắt đoạn [batDau, batDau + soGiay] của file ghi hình về thư mục tạm. Nén lại hình để đoạn cắt dài
        /// đúng số giây yêu cầu. null nếu không cắt được. Không ghi token vào log.
        /// </summary>
        static string CatDoanVideo(string nguon, int batDau, int soGiay)
        {
            try
            {
                string ffmpeg = Path.Combine(System.Windows.Forms.Application.StartupPath, "ffmpeg.exe");
                if (!File.Exists(ffmpeg)) return null;
                string thuMuc = Path.Combine(Path.GetTempPath(), "STM_Video");
                Directory.CreateDirectory(thuMuc);
                foreach (string cu in Directory.GetFiles(thuMuc, "*.mp4"))
                {
                    // dọn đoạn cắt của hôm trước; file đang mở thì để lại
                    try { if (File.GetLastWriteTime(cu) < DateTime.Now.AddDays(-1)) File.Delete(cu); } catch { }
                }
                string ketQua = Path.Combine(thuMuc, "sukien_" + DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + ".mp4");

                // -ss đặt TRƯỚC -i: nhảy thẳng tới đoạn cần, không tải cả file
                var psi = new ProcessStartInfo(ffmpeg, "-nostdin -loglevel error -y -ss " + batDau.ToString(CultureInfo.InvariantCulture) + " -i \"" + nguon + "\""
                    + " -t " + soGiay.ToString(CultureInfo.InvariantCulture) + " -c:v libx264 -preset ultrafast -crf 23 -pix_fmt yuv420p -c:a aac -movflags +faststart \"" + ketQua + "\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                };
                using (var p = Process.Start(psi))
                {
                    Task<string> loi = p.StandardError.ReadToEndAsync();
                    if (!p.WaitForExit(30000))
                    {
                        p.Kill();
                        AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] ffmpeg cắt đoạn quá 30 giây, phát thẳng từ máy VMS");
                        return null;
                    }
                    if (p.ExitCode == 0 && File.Exists(ketQua) && new FileInfo(ketQua).Length > 0) return ketQua;
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] ffmpeg không cắt được", data: new { exitCode = p.ExitCode, error = loi.Result.Replace(nguon, nguon.Split('?')[0]).Trim() });
                    return null;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Lỗi cắt đoạn video", ex);
                return null;
            }
        }

        /// <summary>Đăng nhập API VMS (POST http://host:10243/vms/get_token) bằng tài khoản trong file cấu hình, trả về token hoặc null nếu không lấy được. Không ghi token/mật khẩu vào log.</summary>
        string LayTokenVms(string host)
        {
            try
            {
                if (string.IsNullOrEmpty(vmsPassword))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Chưa cấu hình mật khẩu VMS (Hệ thống > Cấu hình CSDL, tab VMS), không lấy được token.");
                    return null;
                }

                var client = new RestClient("http://" + host + ":" + vmsApiPort) { Timeout = 5000 };
                var request = new RestRequest("/vms/get_token", Method.POST);
                request.AddParameter("application/json", JsonConvert.SerializeObject(new { username = vmsUser, password = vmsPassword }), ParameterType.RequestBody);
                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK || string.IsNullOrEmpty(response.Content))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] get_token thất bại", data: new { status = (int)response.StatusCode, error = response.ErrorMessage });
                    return null;
                }

                var json = Newtonsoft.Json.Linq.JObject.Parse(response.Content);
                var data = json["data"];
                string token = data == null ? null : (string)data["token"];
                if (string.IsNullOrEmpty(token))
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] get_token không trả token", data: new { code = (string)json["code"], msg = (string)json["msg"] });
                return token;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "[XemVideo] Lỗi lấy token VMS", ex);
                return null;
            }
        }

        public async Task<bool> CheckFileExistsAsync(string url)
        {
            var client = new RestClient(url);
            var request = new RestRequest(Method.HEAD);

            try
            {
                var response = await client.ExecuteAsync(request);
                return response.IsSuccessful && response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception)
            {
                // Handle exception (e.g., network error)
                return false;
            }
        }
        public bool SendCutFileRequest(int IDCamera, string view100Server)
        {
            bool ret = false;
            try
            {
                var client = new RestSharp.RestClient("http://" + view100Server + ":" + 10243 + "/view100/") { Timeout = 3000 };   // chạy trên luồng giao diện: không để treo khi máy chủ không phản hồi
                var request = new RestSharp.RestRequest
                {
                    Resource = "/cutfile",
                    Method = RestSharp.Method.POST
                };
                string sData = IDCamera.ToString();

                request.AddParameter("text/xml", sData, ParameterType.RequestBody); ;
                var response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    ret = true;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Send cut file request error", ex);
            }

            return ret;
        }

        #region MQTT_Subcriber
        public void StartMQTT_Subcriber()
        {
            try
            {
                StopMQTT_Subcriber();
                AppLog.Add(LogType.Info, LogModule.App, "start MQTT", data: new { serverIP = AppState.configs.thongTinMQTTServer.serverIP.ToString() });
                AppState.configs.mqtt_Subscriber.ServerIP = AppState.configs.thongTinMQTTServer.serverIP;

                AppState.configs.mqtt_Subscriber.serverPort = AppState.configs.thongTinMQTTServer.serverPort;//1883;
                AppState.configs.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewAIEvent;
                AppState.configs.mqtt_Subscriber.Start();

                AppState.configs.mqtt_Subscriber.Subscribe(LiveEventHub.TopicPlate);
                AppState.configs.mqtt_Subscriber.Subscribe(LiveEventHub.TopicSecurity);
                AppState.configs.mqtt_Subscriber.Subscribe(LiveEventHub.TopicFace);
                AppState.configs.mqtt_Subscriber.Subscribe(LiveEventHub.TopicCamera);

                // kênh trạng thái thiết bị: màn Trạng thái thiết bị tự Start khi mở; đang chạy thì chạy lại theo máy chủ mới
                MqttClient_Subscriber device = AppState.configs.mqtt_Subscriber_Device;
                bool deviceDangChay = device.IsStarted;
                if (deviceDangChay) device.Stop();
                device.ServerIP = AppState.configs.thongTinMQTTServer.serverIP;
                device.serverPort = AppState.configs.thongTinMQTTServer.serverPort;//1883;
                if (deviceDangChay) device.Start();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong StartMQTT_Subcriber", ex);
            }

        }
        public void StopMQTT_Subcriber()
        {
            AppState.configs.mqtt_Subscriber.NewAIEvent -= Mqtt_Subscriber_NewAIEvent;
            AppState.configs.mqtt_Subscriber.Stop();
        }

        public Int64 CountBienSoTucThoi = 0;
        public List<ObjectResponseLuuLuongSearch> listLuuLuongTucThois = new List<ObjectResponseLuuLuongSearch>();
        private void Mqtt_Subscriber_NewAIEvent(object sender, string topic, string data)
        {
            try
            {
                // mỗi màn cảnh báo trực tiếp có hàng đợi và bộ lọc riêng (LiveEventHub)
                LiveEventHub.Publish(topic, data);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong Mqtt_Subscriber_NewAIEvent", ex);
            }
        }
        #endregion
    }
}
