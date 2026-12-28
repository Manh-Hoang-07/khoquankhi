using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RestSharp;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Integration.Api;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region Nhận diện người (PAR) — toàn thân + đặc trưng, riêng với khuôn mặt

        // Khác hẳn ucCamera.AINguoi.cs: luồng đó gọi /NhanDangNguoiXeAI (apiHead)
        // chỉ để đếm người cho đám đông / vùng cấm / rời đi, không lưu sự kiện.
        // Luồng PAR gọi AI riêng (apiPar*) qua /NhanDangPARAI000000, lấy đặc
        // trưng + embedding, rồi ghi sự kiện vào ES tblpar_yyyy_MM.
        private ConcurrentQueue<ObjectPar_ElasticSearch> hangDoiLuuParES = new ConcurrentQueue<ObjectPar_ElasticSearch>();
        private int numOfParTask = 0;
        // Ảnh đang chờ AI PAR: worker DonFileChoXoa(10) không xóa ảnh còn nằm ở đây,
        // đúng mẫu platePendingFrames của biển số.
        private readonly ConcurrentDictionary<string, string> parPendingFrames = new ConcurrentDictionary<string, string>();

        // Dedupe: cùng camera + khung gần như trùng trong cửa sổ cooldown thì
        // chỉ ghi 1 lần. AI PAR hiện chưa trả track_id nên khóa theo IoU.
        private readonly ConcurrentDictionary<string, DateTime> parDaGhiGanNhat = new ConcurrentDictionary<string, DateTime>();
        private const int tgCooldownParGhiMs = 30000;      // 30 giây
        private const double nguongIoUTrung = 0.7;

        private async System.Threading.Tasks.Task NhanDangPar(string pathAnhGoc, DateTime ngayGio, Rectangle recGioiHan, bool parOnly)
        {
            // Đánh dấu ngay từ đầu: AI có thể trả chậm hơn 10s (timeout 120s),
            // worker dọn file không được xóa ảnh gốc trong lúc chờ.
            parPendingFrames.TryAdd(pathAnhGoc, pathAnhGoc);
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                AppLog.Add(LogType.Debug, LogModule.AI, "start NDPar", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });

                System.Threading.Interlocked.Increment(ref numOfParTask);

                if (!File.Exists(pathAnhGoc))
                {
                    AppLog.Add(LogType.Debug, LogModule.AI, "NDPar bỏ qua, ảnh đã bị xóa", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, pathAnhGoc = pathAnhGoc });
                    return;
                }

                #region Gửi request tới AI Người
                string diaChiAPI = "http://" + AppState.configs.apiParIP + ":" + AppState.configs.apiParPort.ToString();
                var client = new RestClient(diaChiAPI);
                client.Timeout = 120000;

                var request = new RestRequest
                {
                    Resource = "/NhanDangPARAI000000",
                    Method = RestSharp.Method.POST
                };

                ParRequest ttRequet = new ParRequest();
                ttRequet.input_img_path = AiImage.ForServer(AppState.configs.apiParIP, pathAnhGoc);
                ttRequet.rec_gh_x = recGioiHan.X;
                ttRequet.rec_gh_y = recGioiHan.Y;
                ttRequet.rec_gh_w = recGioiHan.Width;
                ttRequet.rec_gh_h = recGioiHan.Height;
                ttRequet.person_w_min = hieuUngAIs.minPARRong;
                ttRequet.person_w_max = hieuUngAIs.maxPARRong;
                ttRequet.person_h_min = hieuUngAIs.minPARCao;
                ttRequet.person_h_max = hieuUngAIs.maxPARCao;
                ttRequet.cam_name = currentCamera.Name ?? "";
                ttRequet.cam_location = tenCameras ?? "";
                ttRequet.key = AppState.configs.apiParKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                #endregion

                stopwatch.Stop();

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    AppLog.Add(LogType.Debug, LogModule.AI, "NDPar AI trả lỗi", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, status = (int)response.StatusCode, elapsedMs = stopwatch.ElapsedMilliseconds });
                    return;
                }

                if (string.IsNullOrWhiteSpace(response.Content) || response.Content.Length < 3)
                    return;

                #region Xử lý kết quả — enqueue từng người để worker ghi ES
                var settings = new JsonSerializerSettings();
                settings.Converters.Add(new LenientBoolConverter());
                var listPar = JsonConvert.DeserializeObject<System.Collections.Generic.List<ParPersonResult>>(response.Content, settings);
                if (listPar == null || listPar.Count == 0)
                    return;

                // Chỉ xử lý người nằm trong vùng giới hạn (nếu có) và đạt min/max kích thước.
                // Vùng giới hạn là khung quét (rec_gh) nên xét phần giao của khung người với vùng:
                // IoU > 0 sẽ loại gần như mọi người nằm sát mép vùng; dùng "giao > 0" thay cho IoU.
                var listHieuLuc = listPar.Where(p => p != null && p.w >= hieuUngAIs.minPARRong && p.h >= hieuUngAIs.minPARCao
                    && p.w <= hieuUngAIs.maxPARRong && p.h <= hieuUngAIs.maxPARCao
                    && (recGioiHan.Width == 0 || GiaoNhuKhung(recGioiHan, new Rectangle(p.x, p.y, p.w, p.h)) > 0))
                    .ToList();
                if (listHieuLuc.Count == 0)
                    return;

                // Lưu ảnh crop toàn thân cho MỖI người (độc lập với khuôn mặt, có thể không có mặt).
                // Chỉ lưu khi PAR là luồng duy nhất chạy trên ảnh này (parOnly) hoặc đang ở chế độ
                // test không xóa ảnh gốc; nếu không, fileAnhCrop để trống và tra cứu vẫn dùng fileAnhGoc.
                foreach (var p in listHieuLuc)
                {
                    if (!ParDaGhiTrung(p))
                    {
                        ObjectPar_ElasticSearch item = new ObjectPar_ElasticSearch();
                        item.fileAnhGoc = pathAnhGoc;
                        item.fileAnhCrop = (parOnly || !AppState.configs.isTestKhongXoaAnh)
                            ? LuuAnhCropPar(pathAnhGoc, p) : "";
                        item.ngayGio = ngayGio;
                        item.CamID = currentCamera.ID;
                        item.recPerson = new Rectangle(p.x, p.y, p.w, p.h);
                        item.recGioiHan = recGioiHan;
                        item.track_id = -1; // AI PAR hiện chưa trả track_id
                        item.detection_score = p.detection_score;
                        if (p.par != null)
                        {
                            item.gender = p.par.gender ?? "";
                            item.gender_score = p.par.gender_score;
                            item.top = p.par.top ?? "";
                            item.top_score = p.par.top_score;
                            item.bottom = p.par.bottom ?? "";
                            item.bottom_score = p.par.bottom_score;
                            item.hat = p.par.hat;
                            item.hat_score = p.par.hat_score;
                            item.bag = p.par.bag;
                            item.bag_score = p.par.bag_score;
                        }
                        item.embedding = p.embedding ?? new System.Collections.Generic.List<float>();
                        item.recognizeTime = (int)stopwatch.ElapsedMilliseconds;
                        item.traLoiFull_AI = response.Content;

                        hangDoiLuuParES.Enqueue(item);
                        KichHoatLuuPar();
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi NhanDangPar", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
            finally
            {
                string _;
                parPendingFrames.TryRemove(pathAnhGoc, out _);
                System.Threading.Interlocked.Decrement(ref numOfParTask);
            }
        }

        /// <summary>Crop khung toàn thân của một người từ ảnh gốc và lưu file .ParCrop_x_y.jpg. Trả "" khi lỗi.</summary>
        private string LuuAnhCropPar(string pathAnhGoc, ParPersonResult p)
        {
            try
            {
                using (Bitmap bmpGoc = ImageService.NapAnhBanSao(pathAnhGoc))
                {
                    Rectangle rec = new Rectangle(
                        Math.Max(0, p.x), Math.Max(0, p.y),
                        Math.Min(p.w, bmpGoc.Width - Math.Max(0, p.x)),
                        Math.Min(p.h, bmpGoc.Height - Math.Max(0, p.y)));
                    if (rec.Width > 0 && rec.Height > 0)
                    {
                        using (Bitmap bmpCrop = bmpGoc.Clone(rec, PixelFormat.Format24bppRgb))
                        {
                            string path = pathAnhGoc + ".ParCrop_" + p.x + "_" + p.y + ".jpg";
                            bmpCrop.Save(path, ImageFormat.Jpeg);
                            return path;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Debug, LogModule.AI, "NDPar crop ảnh lỗi", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
            return "";
        }

        /// <summary>Đúng nếu khung người này đã ghi gần đây (cùng camera + IoU cao) — bỏ qua để không ghi trùng.</summary>
        private bool ParDaGhiTrung(ParPersonResult p)
        {
            try
            {
                Rectangle recMoi = new Rectangle(p.x, p.y, p.w, p.h);
                foreach (var kv in parDaGhiGanNhat)
                {
                    if ((DateTime.UtcNow - kv.Value).TotalMilliseconds > tgCooldownParGhiMs)
                    {
                        parDaGhiGanNhat.TryRemove(kv.Key, out DateTime _);
                        continue;
                    }
                    // Khóa: "CamID:x:y:w:h" — so IoU với khung đã ghi trong cửa sổ cooldown.
                    string[] parts = kv.Key.Split(':');
                    if (parts.Length != 5 || parts[0] != currentCamera.ID.ToString()) continue;
                    Rectangle recCu = new Rectangle(int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[4]));
                    if (IoU(recCu, recMoi) >= nguongIoUTrung) return true;
                }
                string khoaMoi = currentCamera.ID + ":" + p.x + ":" + p.y + ":" + p.w + ":" + p.h;
                parDaGhiGanNhat[khoaMoi] = DateTime.UtcNow;
                return false;
            }
            catch { return false; }
        }

        private static double IoU(Rectangle a, Rectangle b)
        {
            if (a.Width <= 0 || a.Height <= 0 || b.Width <= 0 || b.Height <= 0) return 0;
            int x1 = Math.Max(a.X, b.X), y1 = Math.Max(a.Y, b.Y);
            int x2 = Math.Min(a.Right, b.Right), y2 = Math.Min(a.Bottom, b.Bottom);
            if (x2 <= x1 || y2 <= y1) return 0;
            double giao = (double)(x2 - x1) * (y2 - y1);
            double hop = (double)a.Width * a.Height + (double)b.Width * b.Height - giao;
            return hop <= 0 ? 0 : giao / hop;
        }

        /// <summary>Diện tích giao (pixel²) của hai khung; 0 = không chạm nhau.</summary>
        private static double GiaoNhuKhung(Rectangle a, Rectangle b)
        {
            if (a.Width <= 0 || a.Height <= 0 || b.Width <= 0 || b.Height <= 0) return 0;
            int x1 = Math.Max(a.X, b.X), y1 = Math.Max(a.Y, b.Y);
            int x2 = Math.Min(a.Right, b.Right), y2 = Math.Min(a.Bottom, b.Bottom);
            if (x2 <= x1 || y2 <= y1) return 0;
            return (double)(x2 - x1) * (y2 - y1);
        }

        #endregion
    }
}
