using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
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
        #region Nháº­n diá»‡n ngÆ°á»i (PAR) â€” toÃ n thÃ¢n + Ä‘áº·c trÆ°ng, riÃªng vá»›i khuÃ´n máº·t

        // KhÃ¡c háº³n ucCamera.AINguoi.cs: luá»“ng Ä‘Ã³ gá»i /NhanDangNguoiXeAI (apiHead)
        // chá»‰ Ä‘á»ƒ Ä‘áº¿m ngÆ°á»i cho Ä‘Ã¡m Ä‘Ã´ng / vÃ¹ng cáº¥m / rá»i Ä‘i, khÃ´ng lÆ°u sá»± kiá»‡n.
        // Luá»“ng PAR gá»i AI riÃªng (apiPar*) qua /NhanDangPARAI000000, láº¥y Ä‘áº·c
        // trÆ°ng + embedding, rá»“i ghi sá»± kiá»‡n vÃ o ES tblpar_yyyy_MM.
        private ConcurrentQueue<ObjectPar_ElasticSearch> hangDoiLuuParES = new ConcurrentQueue<ObjectPar_ElasticSearch>();
        private int numOfParTask = 0;
        // áº¢nh Ä‘ang chá» AI PAR: worker DonFileChoXoa(10) khÃ´ng xÃ³a áº£nh cÃ²n náº±m á»Ÿ Ä‘Ã¢y,
        // Ä‘Ãºng máº«u platePendingFrames cá»§a biá»ƒn sá»‘.
        private readonly ConcurrentDictionary<string, string> parPendingFrames = new ConcurrentDictionary<string, string>();

        // Dedupe: cÃ¹ng camera + khung gáº§n nhÆ° trÃ¹ng trong cá»­a sá»• cooldown thÃ¬
        // chá»‰ ghi 1 láº§n. AI PAR hiá»‡n chÆ°a tráº£ track_id nÃªn khÃ³a theo IoU.
        private readonly ConcurrentDictionary<string, DateTime> parDaGhiGanNhat = new ConcurrentDictionary<string, DateTime>();
        private const int tgCooldownParGhiMs = 30000;      // 30 giÃ¢y
        private const double nguongIoUTrung = 0.7;

        private async System.Threading.Tasks.Task NhanDangPar(string pathAnhGoc, DateTime ngayGio, Rectangle recGioiHan, bool parOnly)
        {
            // ÄÃ¡nh dáº¥u ngay tá»« Ä‘áº§u: AI cÃ³ thá»ƒ tráº£ cháº­m hÆ¡n 10s (timeout 120s),
            // worker dá»n file khÃ´ng Ä‘Æ°á»£c xÃ³a áº£nh gá»‘c trong lÃºc chá».
            parPendingFrames.TryAdd(pathAnhGoc, pathAnhGoc);
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                AppLog.Add(LogType.Debug, LogModule.AI, "start NDPar", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });

                System.Threading.Interlocked.Increment(ref numOfParTask);

                if (!File.Exists(pathAnhGoc))
                {
                    AppLog.Add(LogType.Debug, LogModule.AI, "NDPar bá» qua, áº£nh Ä‘Ã£ bá»‹ xÃ³a", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, pathAnhGoc = pathAnhGoc });
                    return;
                }

                #region Gá»­i request tá»›i AI NgÆ°á»i
                string diaChiAPI = "http://" + AppState.configs.apiParIP + ":" + AppState.configs.apiParPort.ToString();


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


                var response = await STM_AnNinh.Integration.Api.AiHttp.PostJsonAsync(diaChiAPI, "/NhanDangPARAI000000", ttRequet, 120000).ConfigureAwait(false);
                #endregion

                stopwatch.Stop();

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    AppLog.Add(LogType.Debug, LogModule.AI, "NDPar AI tráº£ lá»—i", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, status = (int)response.StatusCode, elapsedMs = stopwatch.ElapsedMilliseconds });
                    return;
                }

                if (string.IsNullOrWhiteSpace(response.Content) || response.Content.Length < 3)
                    return;

                #region Xá»­ lÃ½ káº¿t quáº£ â€” enqueue tá»«ng ngÆ°á»i Ä‘á»ƒ worker ghi ES
                var settings = new JsonSerializerSettings();
                settings.Converters.Add(new LenientBoolConverter());
                var listPar = JsonConvert.DeserializeObject<System.Collections.Generic.List<ParPersonResult>>(response.Content, settings);
                if (listPar == null || listPar.Count == 0)
                    return;

                // Chá»‰ xá»­ lÃ½ ngÆ°á»i náº±m trong vÃ¹ng giá»›i háº¡n (náº¿u cÃ³) vÃ  Ä‘áº¡t min/max kÃ­ch thÆ°á»›c.
                // VÃ¹ng giá»›i háº¡n lÃ  khung quÃ©t (rec_gh) nÃªn xÃ©t pháº§n giao cá»§a khung ngÆ°á»i vá»›i vÃ¹ng:
                // IoU > 0 sáº½ loáº¡i gáº§n nhÆ° má»i ngÆ°á»i náº±m sÃ¡t mÃ©p vÃ¹ng; dÃ¹ng "giao > 0" thay cho IoU.
                var listHieuLuc = listPar.Where(p => p != null && p.w >= hieuUngAIs.minPARRong && p.h >= hieuUngAIs.minPARCao
                    && p.w <= hieuUngAIs.maxPARRong && p.h <= hieuUngAIs.maxPARCao
                    && (recGioiHan.Width == 0 || GiaoNhuKhung(recGioiHan, new Rectangle(p.x, p.y, p.w, p.h)) > 0))
                    .ToList();
                if (listHieuLuc.Count == 0)
                    return;

                // LÆ°u áº£nh crop toÃ n thÃ¢n cho Má»–I ngÆ°á»i (Ä‘á»™c láº­p vá»›i khuÃ´n máº·t, cÃ³ thá»ƒ khÃ´ng cÃ³ máº·t).
                // Chá»‰ lÆ°u khi PAR lÃ  luá»“ng duy nháº¥t cháº¡y trÃªn áº£nh nÃ y (parOnly) hoáº·c Ä‘ang á»Ÿ cháº¿ Ä‘á»™
                // test khÃ´ng xÃ³a áº£nh gá»‘c; náº¿u khÃ´ng, fileAnhCrop Ä‘á»ƒ trá»‘ng vÃ  tra cá»©u váº«n dÃ¹ng fileAnhGoc.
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
                        item.track_id = -1; // AI PAR hiá»‡n chÆ°a tráº£ track_id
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
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i NhanDangPar", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
            finally
            {
                string _;
                parPendingFrames.TryRemove(pathAnhGoc, out _);
                System.Threading.Interlocked.Decrement(ref numOfParTask);
            }
        }

        /// <summary>Crop khung toÃ n thÃ¢n cá»§a má»™t ngÆ°á»i tá»« áº£nh gá»‘c vÃ  lÆ°u file .ParCrop_x_y.jpg. Tráº£ "" khi lá»—i.</summary>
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
                AppLog.Add(LogType.Debug, LogModule.AI, "NDPar crop áº£nh lá»—i", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
            return "";
        }

        /// <summary>ÄÃºng náº¿u khung ngÆ°á»i nÃ y Ä‘Ã£ ghi gáº§n Ä‘Ã¢y (cÃ¹ng camera + IoU cao) â€” bá» qua Ä‘á»ƒ khÃ´ng ghi trÃ¹ng.</summary>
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
                    // KhÃ³a: "CamID:x:y:w:h" â€” so IoU vá»›i khung Ä‘Ã£ ghi trong cá»­a sá»• cooldown.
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

        /// <summary>Diá»‡n tÃ­ch giao (pixelÂ²) cá»§a hai khung; 0 = khÃ´ng cháº¡m nhau.</summary>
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
