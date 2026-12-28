using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using AForge.Vision.Motion;
using CefSharp.DevTools.SystemInfo;
using VexTile.ClipperLib;
using Microsoft.VisualBasic.Devices;
using Nest;
using Newtonsoft.Json;
using RestSharp;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Rectangle = System.Drawing.Rectangle;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region Task nhan dang AI khói cháy, vũ khí
        private int numOfFireSmokeTask = 0;

        private const int FireAiTimeoutMs = 10000;

        // Máy chủ AI khói cháy dùng chung cho mọi camera: gửi tối đa 2 lệnh cùng lúc để không dồn quá sức máy chủ.
        // Xếp hàng ở đây, tới lượt mới gửi và tính giờ, nên thời gian chờ lượt không bị tính vào timeout.
        private static readonly SemaphoreSlim FireAiSlots = new SemaphoreSlim(2);

        private volatile string pendingFireFrame;   // ảnh đang chờ AI khói cháy: worker chưa được dọn

        // Mỗi camera chỉ có một lượt khói cháy đang chờ AI. AI trả lời chậm hơn tốc độ chụp thì lệnh dồn lại,
        // phần lớn hết giờ chờ mà không có kết quả, lại giữ luồng của thread pool mà việc khác đang cần.
        // Một lượt gồm 1 vùng (cả khung hình) hoặc 4 vùng chia nhỏ gửi cùng lúc trên cùng một ảnh.
        // Khói cháy và vũ khí dùng chung một service: một lượt phục vụ cả hai, timChay / timVuKhi cho biết lượt này lấy nhãn nào.
        private void GuiNhanDangKhoiChay(string anh, DateTime ngayGio, Rectangle[] cacVung, bool reCheck, bool gioiHan, bool duocXoaAnh, bool timChay, bool timVuKhi)
        {
            if (Interlocked.CompareExchange(ref khoiChayDangCho, 1, 0) != 0)
                return;
            pendingFireFrame = anh;
            Task.Run(async () =>
            {
                try
                {
                    KetQuaVungKhoiChay[] kqs = await Task.WhenAll(cacVung.Select(async vung =>
                    {
                        Stopwatch waiting = Stopwatch.StartNew();
                        await FireAiSlots.WaitAsync();
                        try
                        {
                            long waitedMs = waiting.ElapsedMilliseconds;
                            return await Task.Run(() => NhanDangAIKhoiChay(anh, ngayGio, vung, reCheck, gioiHan, timChay, timVuKhi, waitedMs));
                        }
                        finally
                        {
                            FireAiSlots.Release();
                        }
                    }));
                    // xử lý sau khi đủ các vùng: box của cả lượt gửi SigLIP một lần
                    bool coPhatHien = XuLyKetQuaKhoiChay(anh, ngayGio, gioiHan, kqs);
                    pendingFireFrame = null;    // đã đọc xong ảnh, bỏ cờ trước khi tự xóa
                    // các vùng dùng chung một ảnh: chỉ xóa khi tất cả đã xong, không vùng nào lỗi và không phát hiện gì
                    if (duocXoaAnh && !coPhatHien && kqs.All(k => !k.Loi))
                        XoaFileAnToan(anh);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Lỗi GuiNhanDangKhoiChay", ex, new { cameraId = currentCamera.ID });
                }
                finally
                {
                    pendingFireFrame = null;
                    Interlocked.Exchange(ref khoiChayDangCho, 0);
                }
            });
        }

        /// <summary>Kết quả AI của một vùng trong lượt khói cháy.</summary>
        private class KetQuaVungKhoiChay
        {
            public Rectangle Vung;
            public TraLoiFull_AI_KhoiChay TraLoi;
            public List<VuKhiChayAI> Chays = new List<VuKhiChayAI>();
            public List<VuKhiChayAI> VuKhis = new List<VuKhiChayAI>();
            public bool Loi;            // lỗi giữa chừng: giữ ảnh để worker dọn sau
        }

        /// <summary>
        /// Xử lý kết quả của cả lượt: lọc vùng giới hạn, gửi SigLIP một lần cho mọi box khói cháy trong vùng,
        /// khóa cảnh báo chỉ khi có box được xác nhận. Trả về true nếu có phát hiện (giữ ảnh).
        /// </summary>
        private bool XuLyKetQuaKhoiChay(string anh, DateTime ngayGio, bool gioiHan, KetQuaVungKhoiChay[] kqs)
        {
            // box ngoài vùng giới hạn bị bỏ ở XuLyPhatHien: không gửi SigLIP, không khóa cảnh báo
            List<VuKhiChayAI> chaysTrongVung = kqs.SelectMany(k => k.Chays)
                .Where(o => !gioiHan || check2Polygon(hieuUngAIs.polyVungChay, new Rectangle(o.rec_x, o.rec_y, o.rec_w, o.rec_h))).ToList();
            // SigLIP loại (báo nhầm): vẫn lưu nhưng xóa tạm, không khóa cảnh báo tiếp theo
            Dictionary<VuKhiChayAI, string> loaiBo = hieuUngAIs.siglipRecheck && chaysTrongVung.Count > 0
                ? XacNhanSigLIP(anh, chaysTrongVung) : null;
            if (chaysTrongVung.Any(o => loaiBo == null || !loaiBo.ContainsKey(o)))
                lastTimeCoChay = DateTime.UtcNow;
            if (kqs.Any(k => k.VuKhis.Count > 0))
                lastTimeCoVuKhi = DateTime.UtcNow;

            // đánh số chung cho mọi vùng: các vùng dùng chung một ảnh gốc, đánh số riêng thì ảnh khoanh của vùng sau đè vùng trước
            int soChay = 0, soVuKhi = 0;
            foreach (KetQuaVungKhoiChay k in kqs)
            {
                // vùng giới hạn chỉ cài cho khói cháy; vũ khí xét cả khung hình
                if (k.Chays.Count > 0)
                    XuLyPhatHien(EventTypes.FireSmoke, k.Chays, gioiHan, ngayGio, k.Vung, k.TraLoi, anh, ref soChay, loaiBo);
                if (k.VuKhis.Count > 0)
                    XuLyPhatHien(EventTypes.Weapon, k.VuKhis, false, ngayGio, k.Vung, k.TraLoi, anh, ref soVuKhi);
            }
            return kqs.Any(k => k.Chays.Count > 0 || k.VuKhis.Count > 0);
        }

        private KetQuaVungKhoiChay NhanDangAIKhoiChay(string anhChupYeuCauNDKhoiChay, DateTime ngayGio, Rectangle recGioiHan, bool reCheck, bool gioiHan, bool timChay, bool timVuKhi, long waitedMs)
        {
            var kq = new KetQuaVungKhoiChay { Vung = recGioiHan };
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                Interlocked.Increment(ref numOfFireSmokeTask);

                AppLog.Add(LogType.Debug, LogModule.AI, "start NDKhoiChay", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });

                #region send request to AI SERVER
                string diaChiAPI = "http://" + AppState.configs.apiVuKhiIP + ":" + AppState.configs.apiVuKhiPort.ToString();
                var client = new RestSharp.RestClient(diaChiAPI);
                client.Timeout = FireAiTimeoutMs;

                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangKhoiChayAI",
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestKhoiChay ttRequet = new ThongTinRequestKhoiChay();

                ttRequet.fileanh = STM_AnNinh.Integration.Api.AiImage.ForServer(AppState.configs.apiVuKhiIP, anhChupYeuCauNDKhoiChay);

                ttRequet.rec_gh_x = recGioiHan.X;
                ttRequet.rec_gh_y = recGioiHan.Y;
                ttRequet.rec_gh_w = recGioiHan.Width;
                ttRequet.rec_gh_h = recGioiHan.Height;
                ttRequet.object_w_min = 0;
                ttRequet.object_w_max = 0;
                ttRequet.object_h_min = 0;
                ttRequet.object_h_max = 0;
                ttRequet.re_check = reCheck;
                ttRequet.key = AppState.configs.apiVuKhiKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                #endregion

                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_KhoiChay traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<TraLoiFull_AI_KhoiChay>(retStr);
                        if (traLoiFull_AI_AnNinh == null || traLoiFull_AI_AnNinh.message != "ok")
                        {
                            AppLog.Add(LogType.Error, LogModule.AI, "AI khói cháy trả message không phải ok", data: new { cameraId = currentCamera.ID, api = diaChiAPI, response = retStr });
                        }
                        else
                        {
                            List<VuKhiChayAI> listKhoiChays = traLoiFull_AI_AnNinh.ketquaNDKhoiChay;
                            if (listKhoiChays != null && listKhoiChays.Count > 0)
                            {
                                // lọc ngưỡng trước khi ghi lastTimeCoChay: kết quả bị loại không được khóa cảnh báo tiếp theo
                                kq.TraLoi = traLoiFull_AI_AnNinh;
                                kq.Chays = listKhoiChays.Where(o => timChay && (o.tennhan == "fire" || o.tennhan == "smoke") && PassesMinConfidence(o)).ToList();
                                kq.VuKhis = listKhoiChays.Where(o => timVuKhi && (o.tennhan == "sung" || o.tennhan == "dao")).ToList();
                            }
                        }
                    }
                }
                else
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Gọi AI khói cháy thất bại", data: new { cameraId = currentCamera.ID, api = diaChiAPI + "/NhanDangKhoiChayAI", status = response.StatusCode.ToString(), error = response.ErrorMessage, elapsedMs = stopwatch.ElapsedMilliseconds, waitedMs });
                }

                AppLog.Add(LogType.Debug, LogModule.AI, "end NDNGUOI", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi nhanDangAINguoi", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
                kq.Loi = true;
            }
            finally
            {
                Interlocked.Decrement(ref numOfFireSmokeTask);
            }
            return kq;
        }

        /// <summary>Lửa / khói có đạt độ tin cậy tối thiểu cấu hình cho camera không.</summary>
        private bool PassesMinConfidence(VuKhiChayAI detection)
        {
            int minPercent = detection.tennhan == "fire" ? hieuUngAIs.fireMinConfidence : hieuUngAIs.smokeMinConfidence;
            if (minPercent <= 0)
                return true;
            // AI có thể trả thang 0-1 hoặc 0-100
            double percent = Math.Round(detection.confident <= 1 ? detection.confident * 100.0 : detection.confident, 2);
            if (percent >= minPercent)
                return true;
            AppLog.Add(LogType.Debug, LogModule.AI, "Bỏ qua khói cháy dưới ngưỡng", data: new { cameraId = currentCamera.ID, label = detection.tennhan, confident = detection.confident, minPercent });
            return false;
        }

        /// <summary>
        /// Gửi ảnh + các box khói cháy sang máy chủ SigLIP (AppSigLIP) để xác nhận lại.
        /// Trả về các box bị loại kèm lý do; lỗi/timeout trả null = coi như cháy thật (không bỏ sót cảnh báo).
        /// </summary>
        private Dictionary<VuKhiChayAI, string> XacNhanSigLIP(string anh, List<VuKhiChayAI> chays)
        {
            string api = "http://" + AppState.configs.apiSigLIPIP + ":" + AppState.configs.apiSigLIPPort;
            try
            {
                var client = new RestSharp.RestClient(api) { Timeout = AppState.configs.siglipTimeoutMs > 0 ? AppState.configs.siglipTimeoutMs : 2000 };
                var request = new RestSharp.RestRequest("/verify", RestSharp.Method.POST);
                request.AddFile("image", anh);
                request.AddParameter("boxes", JsonConvert.SerializeObject(chays.Select(o => new { x = o.rec_x, y = o.rec_y, w = o.rec_w, h = o.rec_h, label = o.tennhan })));
                if (hieuUngAIs.siglipMinScore > 0)
                    request.AddParameter("threshold", hieuUngAIs.siglipMinScore.ToString(CultureInfo.InvariantCulture));
                request.AddParameter("key", AppState.configs.apiSigLIPKey ?? "");
                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Gọi SigLIP thất bại, giữ cảnh báo", data: new { cameraId = currentCamera.ID, api, status = response.StatusCode.ToString(), error = response.ErrorMessage });
                    return null;
                }
                var loaiBo = new Dictionary<VuKhiChayAI, string>();
                foreach (var r in Newtonsoft.Json.Linq.JObject.Parse(response.Content)["results"])
                {
                    int i = (int)r["index"];
                    if (i >= 0 && i < chays.Count && !(bool)r["is_fire"])
                        loaiBo[chays[i]] = string.Format(CultureInfo.InvariantCulture, "SigLIP: score={0:0.00} ({1})", (double)r["score"], (string)r["top_prompt"]);
                }
                AppLog.Add(LogType.Debug, LogModule.AI, "SigLIP xác nhận khói cháy", data: new { cameraId = currentCamera.ID, total = chays.Count, rejected = loaiBo.Count, response = response.Content });
                return loaiBo;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi XacNhanSigLIP, giữ cảnh báo", ex, new { cameraId = currentCamera.ID, api });
                return null;
            }
        }

        /// <summary>Mỗi đối tượng AI trả về thành một sự kiện loại loaiSuKien. loaiBo: box SigLIP loại -> lưu ở dạng xóa tạm.</summary>
        private void XuLyPhatHien(int loaiSuKien, List<VuKhiChayAI> doiTuongs, bool gioiHan, DateTime ngayGio, Rectangle recGioiHan, TraLoiFull_AI_KhoiChay traLoi, string anhGoc, ref int soThuTu, Dictionary<VuKhiChayAI, string> loaiBo = null)
        {
            List<Rectangle> recs = doiTuongs.Select(o => new Rectangle(o.rec_x, o.rec_y, o.rec_w, o.rec_h)).ToList();
            for (int i = 0; i < doiTuongs.Count; i++)
            {
                if (!gioiHan || check2Polygon(hieuUngAIs.polyVungChay, recs[i]))
                {
                    string lyDoLoai = null;
                    loaiBo?.TryGetValue(doiTuongs[i], out lyDoLoai);
                    XuLyKhoiChay(loaiSuKien, ++soThuTu, ngayGio, recs[i], recGioiHan, recs, traLoi, anhGoc, doiTuongs[i], lyDoLoai);
                }
            }
        }

        private void XuLyKhoiChay(int loaiSuKien, int countViPham,DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, List<Rectangle> listRecTaiNans, TraLoiFull_AI_KhoiChay traLoiFull_AI_AnNinh, string fileAnhGoc, VuKhiChayAI vuKhiChayAI, string lyDoLoai = null)
        {
            try
            {
                int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                if (recTN_x < 0)
                    recTN_x = 0;
                int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                if (recTN_y < 0)
                    recTN_y = 0;
                int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                bool isXoaTam = lyDoLoai != null;      // SigLIP cho là báo nhầm
                string lyDoBoBienSo = lyDoLoai ?? "";
                //xử lý trùng lập toa do                

                if (!isXoaTam)
                {
                    //them mới vào danh sách
                }

                bool laVuKhi = loaiSuKien == EventTypes.Weapon;
                string fileAnhViPham = fileAnhGoc + (laVuKhi ? "VuKhi" : "KhoiChay") + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = ImageService.NapAnhBanSao(fileAnhGoc);
                Bitmap bmpCropBienSo = ImageService.CropImage(bmpNew, recCanhBao);
                if (bmpCropBienSo != null)
                    ImageService.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                ImageService.SaveImage(bmpNew, fileAnhViPham);

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;
                viPham.FileAnh = fileAnhViPham;
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = isXoaTam;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.MaSoDiemGS = hieuUngAIs.maSoDiemGS;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                viPham.Confidence = vuKhiChayAI.confident;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

                //lưu SQL
                var cols_commandString = new Dictionary<string, object>
                {
                    { "event_time", viPham.EventDateTime },
                    { "camera_index", viPham.indexCamera },
                    { "original_image_file", viPham.FileAnhGoc },
                    { "image_file", viPham.FileAnh },
                    { "recognize_time", viPham.RecognizeTime },
                    { "is_confirmed_delete", viPham.XacNhanXoa },
                    { "thumbnail_time", viPham.ThumbnailTime },
                    { "temp_delete_reason", viPham.LyDoXoaTam },
                    { "alert_coordinates", viPham.ToaDoCanhBao },
                    { "alert_content", viPham.NoiDungCanhBao },
                    { "point_code", viPham.MaSoDiemGS },
                    { "direction_code", viPham.MaSoHuongGS },
                    { "detect_confidence", viPham.Confidence },
                    { "ai_response_json", viPham.TraLoiFullAI },
                    { "monitoring_limit_area", viPham.VungGioiHanGiamSat },
                    { "rec_list_json", viPham.ListRecCanhBao },
                    { "" +
                    "camera_name", tenCameras },
                    { "processing_ip", AppState.configs.ipMayTinh },
                    { "" +
                    "longitude", hieuUngAIs.kinhDo },
                    { "latitude", hieuUngAIs.viDo },
                };
                if (laVuKhi)
                    cols_commandString["weapon_algorithm"] = hieuUngAIs.thuatToanVuKhi;
                object ob = AppState.Database.Try(() => (object)AppState.configs.Repo.Events.InsertEvent(loaiSuKien, cols_commandString), (object)null);

                Int64 idEvent = 0;
                if (ob != null)
                {
                    idEvent = Int64.Parse(ob.ToString());
                    // đánh dấu khi pendingFireFrame còn giữ ảnh, worker dọn file sẽ thấy trước khi xét xóa
                    fireWeaponEventFrames.TryAdd(fileAnhGoc, fileAnhGoc);

                    //luu thong tin vao bang temp
                    var cols_commandTemp = new Dictionary<string, object>
                    {
                        { "id", idEvent },
                        { "event_time", viPham.EventDateTime },
                        { "camera_index", viPham.indexCamera },
                        { "original_image_file", viPham.FileAnhGoc },
                        { "image_file", viPham.FileAnh },
                        { "recognize_time", viPham.RecognizeTime },
                        { "is_confirmed_delete", viPham.XacNhanXoa },
                        { "thumbnail_time", viPham.ThumbnailTime },
                        { "temp_delete_reason", viPham.LyDoXoaTam },
                        { "alert_coordinates", viPham.ToaDoCanhBao },
                        { "alert_content", viPham.NoiDungCanhBao },
                        { "point_code", viPham.MaSoDiemGS },
                        { "direction_code", viPham.MaSoHuongGS },
                        { "detect_confidence", viPham.Confidence },
                        { "ai_response_json", viPham.TraLoiFullAI },
                        { "monitoring_limit_area", viPham.VungGioiHanGiamSat },
                        { "rec_list_json", viPham.ListRecCanhBao },
                        { "camera_name", tenCameras },
                        { "longitude", hieuUngAIs.kinhDo },
                        { "latitude", hieuUngAIs.viDo },
                    };

                    AppState.Database.Try(() => { AppState.configs.Repo.Events.InsertTemp(loaiSuKien, cols_commandTemp); return true; });

                    //ghi hình
                    Task.Run(() => GhiVideoCanhBao(viPham.FileAnh + ".mp4", eventDateTime));

                    if (idEvent > 0)
                    {
                        #region đẩy dữ liệu về máy chủ quản lý tập trung

                        #endregion

                        KetQuaObjectAI kqKhoiChay = new KetQuaObjectAI();
                        kqKhoiChay.IndexCam = currentCamera.ID;
                        kqKhoiChay.TenCam = tenCameras;//currentCamera.TextOverlay;
                        kqKhoiChay.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                        kqKhoiChay.KinhDo = currentDiemGS.KinhDo.ToString();
                        kqKhoiChay.ViDo = currentDiemGS.ViDo.ToString();
                        kqKhoiChay.IpMayXuLy = AppState.configs.ipMayTinh;
                        kqKhoiChay.EventDateTime = eventDateTime;
                        kqKhoiChay.IsDoiChieuOK = false;
                        kqKhoiChay.LoaiBaoCao = laVuKhi ? "vu_khi" : "khoi_chay";
                        kqKhoiChay.TenDoiTuong = "";
                        kqKhoiChay.FileAnhTrungKhop = "";
                        kqKhoiChay.FileAnh = fileAnhViPham;
                        if (File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqKhoiChay.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                        }
                        kqKhoiChay.PathImageAIObj = fileAnhViPham + ".jpg";
                        kqKhoiChay.PathImageToanCanh = fileAnhGoc;
                        kqKhoiChay.PathImageToanCanhVeHinh = fileAnhViPham;
                        kqKhoiChay.LoiViPham = vuKhiChayAI.tennhan;
                        kqKhoiChay.IdEvent = idEvent;
                        kqKhoiChay.DoTinCay = vuKhiChayAI.confident;
                        kqKhoiChay.NhanAI = vuKhiChayAI.tennhan;
                        kqKhoiChay.RecSuKien = recCanhBao;

                        if (NhanDangKhoiChayCompleteEvent != null && !isXoaTam)
                        {
                            NhanDangKhoiChayCompleteEvent(this, kqKhoiChay);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // trước đây nuốt lỗi im lặng -> AI báo có cháy nhưng không hiện lên giao diện mà không biết lý do
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi XuLyKhoiChay", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        #endregion
    }
}
