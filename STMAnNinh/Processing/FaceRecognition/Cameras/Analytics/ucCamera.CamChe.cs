using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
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
        #region Cảnh báo camera bị che — kiểm tra cục bộ, không qua AI

        // Ngưỡng (nguon: HieuUngAI + form cấu hình panelCoveredConfig):
        //  nguongCamCheDongMau (%): tỷ lệ pixel có RGB gần đồng đều (tấm chắn một màu)
        //  nguongCamCheRed: mức Red tối thiểu để coi là "đồng màu" (tránh nhầm tối/đen)
        // Xác nhận bằng soFrameHinhLienTiepXacNhanBiChe khung liên tiếp; thoát che khi
        // có soFrameHinhLienTiepXacNhanKoChe khung liên tiếp không bị che.
        public event EventHandler<KetQuaObjectAI> NhanDangCamCheCompleteEvent;

        // Đếm liên tiếp: bị che / không bị che (reset về 0 khi đổi trạng thái). Chỉ chạm từ một lượt chụp.
        private int camCheLienTiep;
        private int camCheKhongLienTiep;
        private bool dangBiChe;
        private DateTime camCheLanCanhBaoCuoi = DateTime.MinValue;

        /// <summary>
        /// Kiểm tra 1 khung ảnh đã lưu: lấy vùng kiểm tra (nếu giới hạn vùng), đếm pixel đồng màu.
        /// Trả về true nếu tỷ lệ đồng màu đạt ngưỡng. Lỗi đọc ảnh thì coi như không bị che (không báo nhầm).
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
                AppLog.Add(LogType.Warning, LogModule.AI, "Lỗi kiểm tra camera bị che", ex);
                return false;
            }
        }

        /// <summary>
        /// Một lượt chụp: kiểm tra che, tích lũy số khung liên tiếp, qua khóa tgKhoaGiua2CBCamCheLienTiep
        /// thì ghi sự kiện CameraTamper vào tbl_events (chung với các cảnh báo AI khác) và bắn event.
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

                // Khóa giữa 2 lần cảnh báo liên tiếp (giây)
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
                    AppLog.Add(LogType.Warning, LogModule.AI, "Không vẽ được ảnh camera bị che", ex);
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
                    { "ai_response_json", JsonConvert.SerializeObject(new { check = "local", sameColorThreshold = hieuUngAIs.nguongCamCheDongMau, redThreshold = hieuUngAIs.nguongCamCheRed, region = vungGioiHan.IsEmpty ? "full" : vungGioiHan.ToString(), consecutiveFrames = camCheLienTiep }) },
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
                    if (File.Exists(fileAnhViPham + ".jpg"))
                        kq.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");

                    NhanDangCamCheCompleteEvent?.Invoke(this, kq);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong KiemTraCamChe", ex);
            }
            return Task.CompletedTask;
        }

        #endregion
    }
}
