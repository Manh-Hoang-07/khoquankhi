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
using ClipperLib;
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

        // Mỗi camera chỉ có một lượt khói cháy đang chờ AI. AI trả lời chậm hơn tốc độ chụp thì lệnh dồn lại,
        // phần lớn hết 5s chờ mà không có kết quả, lại giữ luồng của thread pool mà việc khác đang cần.
        // Một lượt gồm 1 vùng (cả khung hình) hoặc 4 vùng chia nhỏ gửi cùng lúc trên cùng một ảnh.
        // Khói cháy và vũ khí dùng chung một service: một lượt phục vụ cả hai, timChay / timVuKhi cho biết lượt này lấy nhãn nào.
        private void GuiNhanDangKhoiChay(string anh, DateTime ngayGio, Rectangle[] cacVung, bool reCheck, bool gioiHan, bool duocXoaAnh, bool timChay, bool timVuKhi)
        {
            if (Interlocked.CompareExchange(ref khoiChayDangCho, 1, 0) != 0)
                return;
            Task.Run(async () =>
            {
                try
                {
                    bool[] duocXoa = await Task.WhenAll(cacVung.Select(vung => Task.Run(() => NhanDangAIKhoiChay(anh, ngayGio, vung, reCheck, gioiHan, timChay, timVuKhi))));
                    // các vùng dùng chung một ảnh: chỉ xóa khi tất cả đã xong và không vùng nào phát hiện gì
                    if (duocXoaAnh && duocXoa.All(x => x))
                        XoaFileAnToan(anh);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Lỗi GuiNhanDangKhoiChay", ex, new { cameraId = currentCamera.ID });
                }
                finally
                {
                    Interlocked.Exchange(ref khoiChayDangCho, 0);
                }
            });
        }

        private bool NhanDangAIKhoiChay(string anhChupYeuCauNDKhoiChay, DateTime ngayGio, Rectangle recGioiHan, bool reCheck, bool gioiHan, bool timChay, bool timVuKhi)
        {
            bool khongCoGi = false;     // AI không trả về gì cần giữ ảnh
            bool coPhatHien = false;
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                Interlocked.Increment(ref numOfFireSmokeTask);

                AppLog.Add(LogType.Debug, LogModule.AI, "start NDKhoiChay", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });

                #region send request to AI SERVER
                string diaChiAPI = "http://" + AppState.configs.apiVuKhiIP + ":" + AppState.configs.apiVuKhiPort.ToString();
                var client = new RestSharp.RestClient(diaChiAPI);
                client.Timeout = 5000;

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
                            khongCoGi = true;
                        }
                        else
                        {
                            List<VuKhiChayAI> listKhoiChays = traLoiFull_AI_AnNinh.ketquaNDKhoiChay;
                            if (listKhoiChays != null && listKhoiChays.Count > 0)
                            {
                                // lọc ngưỡng trước khi ghi lastTimeCoChay: kết quả bị loại không được khóa cảnh báo tiếp theo
                                List<VuKhiChayAI> chays = listKhoiChays.Where(o => timChay && (o.tennhan == "fire" || o.tennhan == "smoke") && PassesMinConfidence(o)).ToList();
                                List<VuKhiChayAI> vuKhis = listKhoiChays.Where(o => timVuKhi && (o.tennhan == "sung" || o.tennhan == "dao")).ToList();
                                coPhatHien = chays.Count > 0 || vuKhis.Count > 0;
                                khongCoGi = !coPhatHien;
                                if (chays.Count > 0)
                                    lastTimeCoChay = DateTime.UtcNow;
                                if (vuKhis.Count > 0)
                                    lastTimeCoVuKhi = DateTime.UtcNow;

                                // vùng giới hạn chỉ cài cho khói cháy; vũ khí xét cả khung hình
                                XuLyPhatHien(EventTypes.FireSmoke, chays, gioiHan, ngayGio, recGioiHan, traLoiFull_AI_AnNinh, anhChupYeuCauNDKhoiChay);
                                XuLyPhatHien(EventTypes.Weapon, vuKhis, false, ngayGio, recGioiHan, traLoiFull_AI_AnNinh, anhChupYeuCauNDKhoiChay);
                            }
                            else
                            {
                                khongCoGi = true;
                            }
                        }
                    }
                    else
                    {
                        khongCoGi = true;
                    }
                }
                else
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Gọi AI khói cháy thất bại", data: new { cameraId = currentCamera.ID, api = diaChiAPI + "/NhanDangKhoiChayAI", status = response.StatusCode.ToString(), error = response.ErrorMessage });
                    khongCoGi = true;
                }

                AppLog.Add(LogType.Debug, LogModule.AI, "end NDNGUOI", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi nhanDangAINguoi", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
            finally
            {
                Interlocked.Decrement(ref numOfFireSmokeTask);
            }
            // lỗi giữa chừng hoặc có phát hiện: không xóa, để worker dọn file xử lý sau
            return khongCoGi && !coPhatHien;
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

        /// <summary>Mỗi đối tượng AI trả về thành một sự kiện loại loaiSuKien.</summary>
        private void XuLyPhatHien(int loaiSuKien, List<VuKhiChayAI> doiTuongs, bool gioiHan, DateTime ngayGio, Rectangle recGioiHan, TraLoiFull_AI_KhoiChay traLoi, string anhGoc)
        {
            List<Rectangle> recs = doiTuongs.Select(o => new Rectangle(o.rec_x, o.rec_y, o.rec_w, o.rec_h)).ToList();
            for (int i = 0; i < doiTuongs.Count; i++)
            {
                if (!gioiHan || check2Polygon(hieuUngAIs.polyVungChay, recs[i]))
                    XuLyKhoiChay(loaiSuKien, i + 1, ngayGio, recs[i], recGioiHan, recs, traLoi, anhGoc, doiTuongs[i]);
            }
        }

        private void XuLyKhoiChay(int loaiSuKien, int countViPham,DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, List<Rectangle> listRecTaiNans, TraLoiFull_AI_KhoiChay traLoiFull_AI_AnNinh, string fileAnhGoc, VuKhiChayAI vuKhiChayAI)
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

                bool isXoaTam = false;
                string lyDoBoBienSo = "";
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
                    Task.Run(() => ImageService.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, viPham.FileAnh + ".mp4", hieuUngAIs.recordSeconds));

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

                        if (NhanDangKhoiChayCompleteEvent != null)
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
