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
        #region Task nhan dang AI khÃ³i chÃ¡y, vÅ© khÃ­
        private int numOfFireSmokeTask = 0;

        private const int FireAiTimeoutMs = 10000;

        // MÃ¡y chá»§ AI khÃ³i chÃ¡y dÃ¹ng chung cho má»i camera: gá»­i tá»‘i Ä‘a 2 lá»‡nh cÃ¹ng lÃºc Ä‘á»ƒ khÃ´ng dá»“n quÃ¡ sá»©c mÃ¡y chá»§.
        // Xáº¿p hÃ ng á»Ÿ Ä‘Ã¢y, tá»›i lÆ°á»£t má»›i gá»­i vÃ  tÃ­nh giá», nÃªn thá»i gian chá» lÆ°á»£t khÃ´ng bá»‹ tÃ­nh vÃ o timeout.
        private static readonly SemaphoreSlim FireAiSlots = new SemaphoreSlim(2);

        private volatile string pendingFireFrame;   // áº£nh Ä‘ang chá» AI khÃ³i chÃ¡y: worker chÆ°a Ä‘Æ°á»£c dá»n

        // Má»—i camera chá»‰ cÃ³ má»™t lÆ°á»£t khÃ³i chÃ¡y Ä‘ang chá» AI. AI tráº£ lá»i cháº­m hÆ¡n tá»‘c Ä‘á»™ chá»¥p thÃ¬ lá»‡nh dá»“n láº¡i,
        // pháº§n lá»›n háº¿t giá» chá» mÃ  khÃ´ng cÃ³ káº¿t quáº£, láº¡i giá»¯ luá»“ng cá»§a thread pool mÃ  viá»‡c khÃ¡c Ä‘ang cáº§n.
        // Má»™t lÆ°á»£t gá»“m 1 vÃ¹ng (cáº£ khung hÃ¬nh) hoáº·c 4 vÃ¹ng chia nhá» gá»­i cÃ¹ng lÃºc trÃªn cÃ¹ng má»™t áº£nh.
        // KhÃ³i chÃ¡y vÃ  vÅ© khÃ­ dÃ¹ng chung má»™t service: má»™t lÆ°á»£t phá»¥c vá»¥ cáº£ hai, timChay / timVuKhi cho biáº¿t lÆ°á»£t nÃ y láº¥y nhÃ£n nÃ o.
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
                    // xá»­ lÃ½ sau khi Ä‘á»§ cÃ¡c vÃ¹ng: box cá»§a cáº£ lÆ°á»£t gá»­i SigLIP má»™t láº§n
                    bool coPhatHien = XuLyKetQuaKhoiChay(anh, ngayGio, gioiHan, kqs);
                    pendingFireFrame = null;    // Ä‘Ã£ Ä‘á»c xong áº£nh, bá» cá» trÆ°á»›c khi tá»± xÃ³a
                    // cÃ¡c vÃ¹ng dÃ¹ng chung má»™t áº£nh: chá»‰ xÃ³a khi táº¥t cáº£ Ä‘Ã£ xong, khÃ´ng vÃ¹ng nÃ o lá»—i vÃ  khÃ´ng phÃ¡t hiá»‡n gÃ¬
                    if (duocXoaAnh && !coPhatHien && kqs.All(k => !k.Loi))
                        XoaFileAnToan(anh);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i GuiNhanDangKhoiChay", ex, new { cameraId = currentCamera.ID });
                }
                finally
                {
                    pendingFireFrame = null;
                    Interlocked.Exchange(ref khoiChayDangCho, 0);
                }
            });
        }

        /// <summary>Káº¿t quáº£ AI cá»§a má»™t vÃ¹ng trong lÆ°á»£t khÃ³i chÃ¡y.</summary>
        private class KetQuaVungKhoiChay
        {
            public Rectangle Vung;
            public TraLoiFull_AI_KhoiChay TraLoi;
            public List<VuKhiChayAI> Chays = new List<VuKhiChayAI>();
            public List<VuKhiChayAI> VuKhis = new List<VuKhiChayAI>();
            public bool Loi;            // lá»—i giá»¯a chá»«ng: giá»¯ áº£nh Ä‘á»ƒ worker dá»n sau
        }

        /// <summary>
        /// Xá»­ lÃ½ káº¿t quáº£ cá»§a cáº£ lÆ°á»£t: lá»c vÃ¹ng giá»›i háº¡n, gá»­i SigLIP má»™t láº§n cho má»i box khÃ³i chÃ¡y trong vÃ¹ng,
        /// khÃ³a cáº£nh bÃ¡o chá»‰ khi cÃ³ box Ä‘Æ°á»£c xÃ¡c nháº­n. Tráº£ vá» true náº¿u cÃ³ phÃ¡t hiá»‡n (giá»¯ áº£nh).
        /// </summary>
        private bool XuLyKetQuaKhoiChay(string anh, DateTime ngayGio, bool gioiHan, KetQuaVungKhoiChay[] kqs)
        {
            // box ngoÃ i vÃ¹ng giá»›i háº¡n bá»‹ bá» á»Ÿ XuLyPhatHien: khÃ´ng gá»­i SigLIP, khÃ´ng khÃ³a cáº£nh bÃ¡o
            List<VuKhiChayAI> chaysTrongVung = kqs.SelectMany(k => k.Chays)
                .Where(o => !gioiHan || check2Polygon(hieuUngAIs.polyVungChay, new Rectangle(o.rec_x, o.rec_y, o.rec_w, o.rec_h))).ToList();
            // SigLIP loáº¡i (bÃ¡o nháº§m): váº«n lÆ°u nhÆ°ng xÃ³a táº¡m, khÃ´ng khÃ³a cáº£nh bÃ¡o tiáº¿p theo
            Dictionary<VuKhiChayAI, string> loaiBo = hieuUngAIs.siglipRecheck && chaysTrongVung.Count > 0
                ? XacNhanSigLIP(anh, chaysTrongVung) : null;
            if (chaysTrongVung.Any(o => loaiBo == null || !loaiBo.ContainsKey(o)))
                lastTimeCoChay = DateTime.UtcNow;
            if (kqs.Any(k => k.VuKhis.Count > 0))
                lastTimeCoVuKhi = DateTime.UtcNow;

            // Ä‘Ã¡nh sá»‘ chung cho má»i vÃ¹ng: cÃ¡c vÃ¹ng dÃ¹ng chung má»™t áº£nh gá»‘c, Ä‘Ã¡nh sá»‘ riÃªng thÃ¬ áº£nh khoanh cá»§a vÃ¹ng sau Ä‘Ã¨ vÃ¹ng trÆ°á»›c
            int soChay = 0, soVuKhi = 0;
            foreach (KetQuaVungKhoiChay k in kqs)
            {
                // vÃ¹ng giá»›i háº¡n chá»‰ cÃ i cho khÃ³i chÃ¡y; vÅ© khÃ­ xÃ©t cáº£ khung hÃ¬nh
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

                var response = STM_AnNinh.Integration.Api.AiHttp.PostJson(diaChiAPI, "/NhanDangKhoiChayAI", ttRequet, FireAiTimeoutMs);
                #endregion

                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_KhoiChay traLoiFull_AI_AnNinh = Json.Deserialize<TraLoiFull_AI_KhoiChay>(retStr);
                        if (traLoiFull_AI_AnNinh == null || traLoiFull_AI_AnNinh.message != "ok")
                        {
                            AppLog.Add(LogType.Error, LogModule.AI, "AI khÃ³i chÃ¡y tráº£ message khÃ´ng pháº£i ok", data: new { cameraId = currentCamera.ID, api = diaChiAPI, response = retStr });
                        }
                        else
                        {
                            List<VuKhiChayAI> listKhoiChays = traLoiFull_AI_AnNinh.ketquaNDKhoiChay;
                            if (listKhoiChays != null && listKhoiChays.Count > 0)
                            {
                                // lá»c ngÆ°á»¡ng trÆ°á»›c khi ghi lastTimeCoChay: káº¿t quáº£ bá»‹ loáº¡i khÃ´ng Ä‘Æ°á»£c khÃ³a cáº£nh bÃ¡o tiáº¿p theo
                                kq.TraLoi = traLoiFull_AI_AnNinh;
                                kq.Chays = listKhoiChays.Where(o => timChay && (o.tennhan == "fire" || o.tennhan == "smoke") && PassesMinConfidence(o)).ToList();
                                kq.VuKhis = listKhoiChays.Where(o => timVuKhi && (o.tennhan == "sung" || o.tennhan == "dao")).ToList();
                            }
                        }
                    }
                }
                else
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Gá»i AI khÃ³i chÃ¡y tháº¥t báº¡i", data: new { cameraId = currentCamera.ID, api = diaChiAPI + "/NhanDangKhoiChayAI", status = response.StatusCode.ToString(), error = response.ErrorMessage, elapsedMs = stopwatch.ElapsedMilliseconds, waitedMs });
                }

                AppLog.Add(LogType.Debug, LogModule.AI, "end NDNGUOI", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i nhanDangAINguoi", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
                kq.Loi = true;
            }
            finally
            {
                Interlocked.Decrement(ref numOfFireSmokeTask);
            }
            return kq;
        }

        /// <summary>Lá»­a / khÃ³i cÃ³ Ä‘áº¡t Ä‘á»™ tin cáº­y tá»‘i thiá»ƒu cáº¥u hÃ¬nh cho camera khÃ´ng.</summary>
        private bool PassesMinConfidence(VuKhiChayAI detection)
        {
            int minPercent = detection.tennhan == "fire" ? hieuUngAIs.fireMinConfidence : hieuUngAIs.smokeMinConfidence;
            if (minPercent <= 0)
                return true;
            // AI cÃ³ thá»ƒ tráº£ thang 0-1 hoáº·c 0-100
            double percent = Math.Round(detection.confident <= 1 ? detection.confident * 100.0 : detection.confident, 2);
            if (percent >= minPercent)
                return true;
            AppLog.Add(LogType.Debug, LogModule.AI, "Bá» qua khÃ³i chÃ¡y dÆ°á»›i ngÆ°á»¡ng", data: new { cameraId = currentCamera.ID, label = detection.tennhan, confident = detection.confident, minPercent });
            return false;
        }

        /// <summary>
        /// Gá»­i áº£nh + cÃ¡c box khÃ³i chÃ¡y sang mÃ¡y chá»§ SigLIP (AppSigLIP) Ä‘á»ƒ xÃ¡c nháº­n láº¡i.
        /// Tráº£ vá» cÃ¡c box bá»‹ loáº¡i kÃ¨m lÃ½ do; lá»—i/timeout tráº£ null = coi nhÆ° chÃ¡y tháº­t (khÃ´ng bá» sÃ³t cáº£nh bÃ¡o).
        /// </summary>
        private Dictionary<VuKhiChayAI, string> XacNhanSigLIP(string anh, List<VuKhiChayAI> chays)
        {
            string api = "http://" + AppState.configs.apiSigLIPIP + ":" + AppState.configs.apiSigLIPPort;
            try
            {
                var fields = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("boxes", JsonConvert.SerializeObject(chays.Select(o => new { x = o.rec_x, y = o.rec_y, w = o.rec_w, h = o.rec_h, label = o.tennhan })))
                };
                if (hieuUngAIs.siglipMinScore > 0)
                    fields.Add(new KeyValuePair<string, string>("threshold", hieuUngAIs.siglipMinScore.ToString(CultureInfo.InvariantCulture)));
                fields.Add(new KeyValuePair<string, string>("key", AppState.configs.apiSigLIPKey ?? ""));

                var response = STM_AnNinh.Integration.Api.AiHttp.PostMultipart(api, "/verify", "image", anh, fields,
                    AppState.configs.siglipTimeoutMs > 0 ? AppState.configs.siglipTimeoutMs : 2000);
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Gá»i SigLIP tháº¥t báº¡i, giá»¯ cáº£nh bÃ¡o", data: new { cameraId = currentCamera.ID, api, status = response.StatusCode.ToString(), error = response.ErrorMessage });
                    return null;
                }
                var loaiBo = new Dictionary<VuKhiChayAI, string>();
                foreach (var r in Newtonsoft.Json.Linq.JObject.Parse(response.Content)["results"])
                {
                    int i = (int)r["index"];
                    if (i >= 0 && i < chays.Count && !(bool)r["is_fire"])
                        loaiBo[chays[i]] = string.Format(CultureInfo.InvariantCulture, "SigLIP: score={0:0.00} ({1})", (double)r["score"], (string)r["top_prompt"]);
                }
                AppLog.Add(LogType.Debug, LogModule.AI, "SigLIP xÃ¡c nháº­n khÃ³i chÃ¡y", data: new { cameraId = currentCamera.ID, total = chays.Count, rejected = loaiBo.Count, response = response.Content });
                return loaiBo;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i XacNhanSigLIP, giá»¯ cáº£nh bÃ¡o", ex, new { cameraId = currentCamera.ID, api });
                return null;
            }
        }

        /// <summary>Má»—i Ä‘á»‘i tÆ°á»£ng AI tráº£ vá» thÃ nh má»™t sá»± kiá»‡n loáº¡i loaiSuKien. loaiBo: box SigLIP loáº¡i -> lÆ°u á»Ÿ dáº¡ng xÃ³a táº¡m.</summary>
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

                bool isXoaTam = lyDoLoai != null;      // SigLIP cho lÃ  bÃ¡o nháº§m
                string lyDoBoBienSo = lyDoLoai ?? "";
                //xá»­ lÃ½ trÃ¹ng láº­p toa do                

                if (!isXoaTam)
                {
                    //them má»›i vÃ o danh sÃ¡ch
                }

                bool laVuKhi = loaiSuKien == EventTypes.Weapon;
                string fileAnhViPham = fileAnhGoc + (laVuKhi ? "VuKhi" : "KhoiChay") + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = ImageService.NapAnhBanSao(fileAnhGoc);
                Bitmap bmpCropBienSo = ImageService.CropImage(bmpNew, recCanhBao);
                if (bmpCropBienSo != null)
                    ImageService.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");

                //luu áº£nh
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
                viPham.TraLoiFullAI = Json.SerializeIndented(traLoiFull_AI_AnNinh);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                viPham.ListRecCanhBao = Json.SerializeIndented(listRecTaiNans);

                //lÆ°u SQL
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
                    // Ä‘Ã¡nh dáº¥u khi pendingFireFrame cÃ²n giá»¯ áº£nh, worker dá»n file sáº½ tháº¥y trÆ°á»›c khi xÃ©t xÃ³a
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

                    //ghi hÃ¬nh
                    Task.Run(() => GhiVideoCanhBao(viPham.FileAnh + ".mp4", eventDateTime));

                    if (idEvent > 0)
                    {
                        #region Ä‘áº©y dá»¯ liá»‡u vá» mÃ¡y chá»§ quáº£n lÃ½ táº­p trung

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
                // trÆ°á»›c Ä‘Ã¢y nuá»‘t lá»—i im láº·ng -> AI bÃ¡o cÃ³ chÃ¡y nhÆ°ng khÃ´ng hiá»‡n lÃªn giao diá»‡n mÃ  khÃ´ng biáº¿t lÃ½ do
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i XuLyKhoiChay", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        #endregion
    }
}
