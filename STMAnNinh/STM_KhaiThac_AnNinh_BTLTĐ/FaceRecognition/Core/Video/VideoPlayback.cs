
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
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Connection;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Users;

namespace STM_KhaiThac_AnNinh.Core.Video
{
    /// <summary>Mã hóa khóa API/Elasticsearch, video View100, MQTT.</summary>
    public static class VideoPlayback
    {
        #region kết nối Elasticsearch (biển số, đối chiếu khuôn mặt)
        #endregion


        public static List<string> LoadTenCamAnNinh()
        {
            List<string> listTen = new List<string>();
            try
            {
                foreach (MonitoringPointRecord p in AppState.configs.Repo.Points.GetAll().OrderBy(x => x.Id))
                    listTen.Add(p.Description ?? "");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Info, LogModule.App, "Lỗi trong LoadTenCamAnNinh", ex);
            }
            return listTen;
        }

        /// <summary>Giữ cho chỗ gọi cũ: chuyển sang bản có URL + token (bản cũ mở VLC với đường dẫn file trần nên VLC không phát được gì).</summary>
        public static void MoVideoTuView100(double deltatime, string fileVideo, string tenCamera)
        {
            MoVideoTuView100(deltatime, fileVideo, -1, tenCamera);
        }
        /// <summary>
        /// Xem video quanh thời điểm sự kiện. Tìm file ghi hình bắt đầu gần nhất trước sự kiện; nếu sự kiện nằm sau thời điểm file được ghi xong
        /// (file chứa sự kiện đang ghi dở nên chưa có trong CSDL, hoặc mất file) thì báo chưa có video, KHÔNG ép VMS cắt file. Không phát
        /// nhầm cuối file cũ (trước đây vẫn phát file cũ ở giây vượt quá độ dài file nên xem không thấy gì).
        /// </summary>
        public static async Task XemVideoSuKien(int maSoDiemGS, string tenCamera, DateTime thoiDiemSuKien)
        {
            try
            {
                DataTable dt = await Task.Run(() => AppState.configs.Repo.RecordingFiles.GetLatestBefore(maSoDiemGS, thoiDiemSuKien, tenCamera));
                DataRow dtr = (dt != null && dt.Rows.Count > 0) ? dt.Rows[0] : null;
                if (dtr == null)
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Không có file ghi hình cho điểm giám sát", data: new { siteCode = maSoDiemGS, camera = tenCamera, at = thoiDiemSuKien });
                    ErrorReporter.Report(Lang.T("Không có file ghi hình của camera này tại thời điểm ") + thoiDiemSuKien.ToString("dd/MM/yyyy HH:mm:ss") + ".");
                    return;
                }
                DateTime batDauFile = Convert.ToDateTime(dtr["CreationTime"].ToString());
                double delta = (thoiDiemSuKien - batDauFile).TotalSeconds;
                if (dtr["LastWriteTime"] == DBNull.Value || string.IsNullOrWhiteSpace(dtr["LastWriteTime"].ToString()))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] File ghi hình chưa có thời điểm kết thúc", data: new { file = dtr["Location"].ToString(), start = batDauFile, eventAt = thoiDiemSuKien });
                    ErrorReporter.Report(Lang.T("Không xác định được thời điểm kết thúc của file ghi hình bắt đầu lúc ") + batDauFile.ToString("HH:mm:ss") + Lang.T(" (CSDL VMS chưa có), nên chưa xem được video. Hãy thử lại sau."));
                    return;
                }
                DateTime ketThucFile = Convert.ToDateTime(dtr["LastWriteTime"].ToString());
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Tìm thấy file ghi hình", data: new { file = dtr["Location"].ToString(), start = batDauFile, end = ketThucFile, eventAt = thoiDiemSuKien, second = delta });
                if (thoiDiemSuKien > ketThucFile.AddSeconds(3))
                {
                    // file ngay sau file gần nhất dài bằng file đó: sự kiện nằm trong khoảng ấy thì file chứa nó đang ghi dở, xa hơn thì là mất ghi hình
                    double doDaiFile = Math.Max(60, (ketThucFile - batDauFile).TotalSeconds);
                    string fileGanNhat = batDauFile.ToString("HH:mm:ss") + " - " + ketThucFile.ToString("HH:mm:ss");
                    if ((thoiDiemSuKien - ketThucFile).TotalSeconds <= doDaiFile)
                        ErrorReporter.Report(Lang.T("Đoạn ghi hình chứa sự kiện lúc ") + thoiDiemSuKien.ToString("HH:mm:ss") + Lang.T(" chưa được lưu (file gần nhất ghi từ ") + fileGanNhat + Lang.T("). Hãy thử lại sau khi file đó ghi xong."));
                    else
                        ErrorReporter.Report(Lang.T("Không có file ghi hình của camera này tại thời điểm ") + thoiDiemSuKien.ToString("dd/MM/yyyy HH:mm:ss") + Lang.T(" (file gần nhất ghi từ ") + fileGanNhat + ").");
                    return;
                }
                MoVideoTuView100(delta, dtr["Location"].ToString(), maSoDiemGS, tenCamera);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "[XemVideo] Lỗi khi xem video", ex);
                ErrorReporter.Report(ex.Message);
            }
        }

        public static string View100Server_Cam = "192.168.1.115";
        /// <summary>Số giây video phát trước / sau thời điểm xảy ra sự kiện khi bấm "Xem video".</summary>
        public const int VideoTruocSuKienGiay = 7;
        public const int VideoSauSuKienGiay = 10;
        public static async void MoVideoTuView100(double deltatime, string fileVideo, int idGiamSat = -1, string tenCamera = null)
        {
            if (!PermissionGuard.Has(PermissionGuard.VideoView)) return;
            try
            {
                string ipView100 = View100Server_Cam;
                // máy VMS của điểm giám sát: theo mã điểm; sự kiện không lưu mã (0/-1) thì theo tên camera của sự kiện
                STM_KhaiThac_AnNinh.Models.Domain.DiemGS diemGs = idGiamSat > 0 ? MonitorPointService.diemGSs.GetDiemGiamSatByMaSoDiemGS(idGiamSat) : null;
                if (diemGs == null && !string.IsNullOrWhiteSpace(tenCamera)) diemGs = MonitorPointService.diemGSs.GetDiemGiamSatByTenDiemGS(tenCamera);
                if (diemGs != null && !string.IsNullOrWhiteSpace(diemGs.IPMayVMS)) ipView100 = diemGs.IPMayVMS.Trim();
                else AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Không xác định được máy VMS của điểm giám sát, dùng mặc định", data: new { siteId = idGiamSat, camera = tenCamera, ip = ipView100 });

                fileVideo = "http://" + ipView100 + ":" + Configuration.vmsRecordPort + "/record/" + fileVideo;

                fileVideo = fileVideo.Replace(@"\", "/");
                // đường dẫn lấy từ dữ liệu bản ghi: mã hóa dấu " để nó không thoát khỏi tham số của ffmpeg và VLC
                fileVideo = fileVideo.Replace("\"", "%22");

                // VMS mới yêu cầu token cho /record/ (không có token trả 401). Lấy ở luồng nền để không treo giao diện.
                string host = ipView100;
                string token = await Task.Run(() => LayTokenVms(host));
                string urlLog = fileVideo;   // bản ghi log: không chứa token
                if (!string.IsNullOrEmpty(token))
                    fileVideo += "?token=" + Uri.EscapeDataString(token);
                else
                {
                    ErrorReporter.Report(Lang.T("Không lấy được token đăng nhập máy ghi hình ") + ipView100 + Lang.T(" nên không phát được video (xem chi tiết trong thư mục logs)."));
                    return;
                }
                if (!File.Exists(AppState.configs.vlcLink))
                {
                    ErrorReporter.Report(Lang.T("Không tìm thấy trình phát VLC tại: ") + AppState.configs.vlcLink);
                    return;
                }

                // File VMS dài vài phút: chỉ phát đoạn quanh sự kiện (VideoTruocSuKienGiay trước, VideoSauSuKienGiay sau) rồi VLC tự đóng.
                double suKien = deltatime;
                int batDau = (int)Math.Max(0, Math.Floor(suKien - VideoTruocSuKienGiay));
                int ketThuc = (int)Math.Ceiling(Math.Max(suKien, 0) + VideoSauSuKienGiay);
                string tuyChonThoiGian = "--start-time=" + batDau.ToString(CultureInfo.InvariantCulture) +
                                         " --stop-time=" + ketThuc.ToString(CultureInfo.InvariantCulture) + " --play-and-exit";

                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Phát video sự kiện", data: new { eventSecond = suKien, start = batDau, stop = ketThuc, url = urlLog });

                // cắt riêng đoạn quanh sự kiện để VLC chỉ hiện đúng đoạn đó (không phải cả file ghi hình); cắt không được thì phát thẳng từ máy VMS
                string nguon = fileVideo;
                string doanCat = await Task.Run(() => CatDoanVideo(nguon, batDau, ketThuc - batDau));
                string thamSo = doanCat != null
                    ? "--play-and-exit \"" + doanCat + "\""
                    : tuyChonThoiGian + " \"" + fileVideo + "\"";
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Mở trình phát VLC", data: new { vlc = AppState.configs.vlcLink, exists = File.Exists(AppState.configs.vlcLink), ip = ipView100, hasToken = !string.IsNullOrEmpty(token) });
                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.WorkingDirectory = Path.GetDirectoryName(AppState.configs.vlcLink);
                // chạy thẳng vlc.exe, không qua cmd: & | trong đường dẫn sẽ bị cmd hiểu là lệnh
                startInfo.FileName = Path.Combine(startInfo.WorkingDirectory, "vlc.exe");
                startInfo.UseShellExecute = false;
                startInfo.Arguments = thamSo;

                process.StartInfo = startInfo;
                process.Start();
                AppLog.Add(LogType.Info, LogModule.App, "[XemVideo] Đã mở VLC", data: new { pid = process.Id });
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
        static string LayTokenVms(string host)
        {
            try
            {
                if (string.IsNullOrEmpty(Configuration.vmsPassword))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Chưa cấu hình mật khẩu VMS (Hệ thống > Cấu hình CSDL, tab VMS), không lấy được token.");
                    return null;
                }

                var client = new RestClient("http://" + host + ":" + Configuration.vmsApiPort) { Timeout = 5000 };
                var request = new RestRequest("/vms/get_token", Method.POST);
                request.AddParameter("application/json", JsonConvert.SerializeObject(new { username = Configuration.vmsUser, password = Configuration.vmsPassword }), ParameterType.RequestBody);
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

        #region MQTT_Subcriber
        #endregion
    }
}
