using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region Cáº£nh bÃ¡o camera bá»‹ che â€” kiá»ƒm tra cá»¥c bá»™, khÃ´ng qua AI

        // NgÆ°á»¡ng (nguon: HieuUngAI + form cáº¥u hÃ¬nh panelCoveredConfig):
        //  nguongCamCheDongMau (%): tá»· lá»‡ pixel cÃ³ RGB gáº§n Ä‘á»“ng Ä‘á»u (táº¥m cháº¯n má»™t mÃ u)
        //  nguongCamCheRed: má»©c Red tá»‘i thiá»ƒu Ä‘á»ƒ coi lÃ  "Ä‘á»“ng mÃ u" (trÃ¡nh nháº§m tá»‘i/Ä‘en)
        // XÃ¡c nháº­n báº±ng soFrameHinhLienTiepXacNhanBiChe khung liÃªn tiáº¿p; thoÃ¡t che khi
        // cÃ³ soFrameHinhLienTiepXacNhanKoChe khung liÃªn tiáº¿p khÃ´ng bá»‹ che.
        public event EventHandler<KetQuaObjectAI> NhanDangCamCheCompleteEvent;

        // Äáº¿m liÃªn tiáº¿p: bá»‹ che / khÃ´ng bá»‹ che (reset vá» 0 khi Ä‘á»•i tráº¡ng thÃ¡i). Chá»‰ cháº¡m tá»« má»™t lÆ°á»£t chá»¥p.
        private int camCheLienTiep;
        private int camCheKhongLienTiep;
        private bool dangBiChe;
        private DateTime camCheLanCanhBaoCuoi = DateTime.MinValue;

        /// <summary>
        /// Kiá»ƒm tra 1 khung áº£nh Ä‘Ã£ lÆ°u: láº¥y vÃ¹ng kiá»ƒm tra (náº¿u giá»›i háº¡n vÃ¹ng), Ä‘áº¿m pixel Ä‘á»“ng mÃ u.
        /// Tráº£ vá» true náº¿u tá»· lá»‡ Ä‘á»“ng mÃ u Ä‘áº¡t ngÆ°á»¡ng. Lá»—i Ä‘á»c áº£nh thÃ¬ coi nhÆ° khÃ´ng bá»‹ che (khÃ´ng bÃ¡o nháº§m).
        /// </summary>
        private bool KiemTraAnhBiChe(string anhChup, out Rectangle vungKiemTra)
        {
            vungKiemTra = Rectangle.Empty;
            try
            {
                if (string.IsNullOrEmpty(anhChup) || !File.Exists(anhChup))
                    return false;

                Rectangle vung = Rectangle.Empty;
                if (hieuUngAIs != null && hieuUngAIs.isVungKiemTraCamChe && !hieuUngAIs.recVungKiemTraCamChe.IsEmpty)
                    vung = hieuUngAIs.recVungKiemTraCamChe;
                vungKiemTra = vung;

                using (Bitmap anh = ImageService.NapAnhBanSao(anhChup))
                {
                    if (anh == null || anh.Width <= 0 || anh.Height <= 0)
                        return false;

                    Rectangle ro = vung.IsEmpty ? new Rectangle(0, 0, anh.Width, anh.Height)
                                                 : Rectangle.Intersect(vung, new Rectangle(0, 0, anh.Width, anh.Height));
                    if (ro.Width <= 0 || ro.Height <= 0)
                        return false;

                    int nguongDongMau = hieuUngAIs.nguongCamCheDongMau;
                    int nguongRed = hieuUngAIs.nguongCamCheRed;
                    if (nguongDongMau < 0) nguongDongMau = 0;
                    if (nguongDongMau > 100) nguongDongMau = 100;
                    if (nguongRed < 0) nguongRed = 0;
                    if (nguongRed > 255) nguongRed = 255;

                    BitmapData duLieu = anh.LockBits(ro, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                    try
                    {
                        long tong = 0;
                        long dongMau = 0;
                        unsafe
                        {
                            byte* ptr = (byte*)duLieu.Scan0;
                            int stride = duLieu.Stride;
                            for (int y = 0; y < ro.Height; y++)
                            {
                                byte* hang = ptr + y * stride;
                                for (int x = 0; x < ro.Width; x++)
                                {
                                    // Format32bppArgb: B, G, R, A
                                    int b = hang[x * 4];
                                    int g = hang[x * 4 + 1];
                                    int r = hang[x * 4 + 2];
                                    int max = r > g ? (r > b ? r : b) : (g > b ? g : b);
                                    int min = r < g ? (r < b ? r : b) : (g < b ? g : b);
                                    tong++;
                                    if (r >= nguongRed && max - min <= 15)
                                        dongMau++;
                                }
                            }
                        }
                        double tyLe = tong > 0 ? 100.0 * dongMau / tong : 0;
                        return tyLe >= nguongDongMau;
                    }
                    finally
                    {
                        anh.UnlockBits(duLieu);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.AI, "Lá»—i kiá»ƒm tra camera bá»‹ che", ex);
                return false;
            }
        }

        /// <summary>
        /// Má»™t lÆ°á»£t chá»¥p: kiá»ƒm tra che, tÃ­ch lÅ©y sá»‘ khung liÃªn tiáº¿p, qua khÃ³a tgKhoaGiua2CBCamCheLienTiep
        /// thÃ¬ ghi sá»± kiá»‡n CameraTamper vÃ o tbl_events (chung vá»›i cÃ¡c cáº£nh bÃ¡o AI khÃ¡c) vÃ  báº¯n event.
        /// </summary>
        private Task KiemTraCamChe(string anhChup, DateTime ngayGio)
        {
            try
            {
                if (hieuUngAIs == null || !hieuUngAIs.isCameraBiChe || !StaticPool.isCoCamChe || currentCamera == null)
                    return Task.CompletedTask;

                bool biChe = KiemTraAnhBiChe(anhChup, out Rectangle vungKiemTra);

                if (biChe)
                {
                    camCheLienTiep++;
                    camCheKhongLienTiep = 0;
                }
                else
                {
                    camCheKhongLienTiep++;
                    camCheLienTiep = 0;
                    if (camCheKhongLienTiep >= Math.Max(1, hieuUngAIs.soFrameHinhLienTiepXacNhanKoChe))
                        dangBiChe = false;
                }

                if (!biChe || camCheLienTiep < Math.Max(1, hieuUngAIs.soFrameHinhLienTiepXacNhanBiChe))
                    return Task.CompletedTask;
                if (dangBiChe)
                    return Task.CompletedTask;

                // KhÃ³a giá»¯a 2 láº§n cáº£nh bÃ¡o liÃªn tiáº¿p (giÃ¢y)
                int khoa = hieuUngAIs.tgKhoaGiua2CBCamCheLienTiep;
                if (khoa > 0 && ngayGio < camCheLanCanhBaoCuoi.AddSeconds(khoa))
                    return Task.CompletedTask;

                camCheLanCanhBaoCuoi = ngayGio;
                dangBiChe = true;

                string fileAnhViPham = anhChup + "CamChe" + DateTime.Now.Ticks.ToString() + ".jpg";
                listFileCoDuLieu_CamChe.TryAdd(anhChup, anhChup);
                try
                {
                    using (Bitmap bmp = ImageService.NapAnhBanSao(anhChup))
                    {
                        if (bmp != null)
                        {
                            using (var canvas = Graphics.FromImage(bmp))
                            {
                                if (!vungKiemTra.IsEmpty)
                                    canvas.DrawRectangle(new Pen(Color.Red, 5), vungKiemTra);
                                canvas.Flush();
                            }
                            ImageService.SaveImage(bmp, fileAnhViPham);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Warning, LogModule.AI, "KhÃ´ng váº½ Ä‘Æ°á»£c áº£nh camera bá»‹ che", ex);
                }

                Rectangle vungGioiHan = vungKiemTra.IsEmpty ? Rectangle.Empty : vungKiemTra;

                var cols = new Dictionary<string, object>
                {
                    { "event_time", ngayGio },
                    { "camera_index", currentCamera.ID },
                    { "original_image_file", anhChup },
                    { "image_file", fileAnhViPham },
                    { "recognize_time", 0 },
                    { "is_confirmed_delete", false },
                    { "thumbnail_time", "" },
                    { "temp_delete_reason", "" },
                    { "alert_coordinates", vungGioiHan.X + ";" + vungGioiHan.Y + ";" + vungGioiHan.Width + ";" + vungGioiHan.Height },
                    { "alert_content", "CamChe" },
                    { "point_code", hieuUngAIs.maSoDiemGS },
                    { "direction_code", hieuUngAIs.maSoHuongGS },
                    { "detect_confidence", 0 },
                    { "ai_response_json", Json.Serialize(new { check = "local", sameColorThreshold = hieuUngAIs.nguongCamCheDongMau, redThreshold = hieuUngAIs.nguongCamCheRed, region = vungGioiHan.IsEmpty ? "full" : vungGioiHan.ToString(), consecutiveFrames = camCheLienTiep }) },
                    { "monitoring_limit_area", vungGioiHan.X + ";" + vungGioiHan.Y + ";" + vungGioiHan.Width + ";" + vungGioiHan.Height },
                    { "rec_list_json", "" },
                    { "camera_name", tenCameras },
                    { "longitude", hieuUngAIs.kinhDo },
                    { "latitude", hieuUngAIs.viDo },
                };

                object ob = AppState.Database.Try(() => (object)AppState.configs.Repo.Events.InsertEvent(EventTypes.CameraTamper, cols), (object)null);
                long idEvent = 0;
                if (ob != null && long.TryParse(ob.ToString(), out idEvent) && idEvent > 0)
                {
                    var colsTemp = new Dictionary<string, object>(cols);
                    colsTemp["id"] = idEvent;
                    AppState.Database.Try(() => { AppState.configs.Repo.Events.InsertTemp(EventTypes.CameraTamper, colsTemp); return true; });

                    Task.Run(() => GhiVideoCanhBao(fileAnhViPham + ".mp4", ngayGio));

                    KetQuaObjectAI kq = new KetQuaObjectAI
                    {
                        IndexCam = currentCamera.ID,
                        TenCam = tenCameras,
                        MaSoDiemGS = currentDiemGS != null ? currentDiemGS.MaSoDiemGS : -1,
                        KinhDo = currentDiemGS != null ? currentDiemGS.KinhDo.ToString() : "",
                        ViDo = currentDiemGS != null ? currentDiemGS.ViDo.ToString() : "",
                        IpMayXuLy = AppState.configs.ipMayTinh,
                        EventDateTime = ngayGio,
                        IsDoiChieuOK = false,
                        LoaiBaoCao = "camche",
                        TenDoiTuong = "",
                        FileAnhTrungKhop = "",
                        FileAnh = fileAnhViPham,
                        PathImageAIObj = fileAnhViPham + ".jpg",
                        PathImageToanCanh = anhChup,
                        PathImageToanCanhVeHinh = fileAnhViPham,
                        LoiViPham = "CamChe",
                        IdEvent = idEvent,
                        RecSuKien = vungGioiHan,
                    };
                    // Không đọc buffer ở đây: PathImageAIObjBuffer không có chỗ nào đọc,
                    // giao diện đọc lại theo PathImageAIObj. Giữ đường dẫn UNC để đọc khi cần.

                    NhanDangCamCheCompleteEvent?.Invoke(this, kq);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i trong KiemTraCamChe", ex);
            }
            return Task.CompletedTask;
        }

        #endregion
    }
}
