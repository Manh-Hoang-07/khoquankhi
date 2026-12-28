using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using SilverSea.Video.Tools;
using Rectangle = System.Drawing.Rectangle;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Cameras.Support
{
    /// <summary>
    /// Vẽ ô camera ở danh sách. VideoSourcePlayer của thư viện thu nhỏ cả khung hình gốc (có camera tới 4K) bằng GDI+
    /// ngay trên luồng giao diện, mất 30-40 ms mỗi khung: vài camera là hết thời gian của luồng giao diện, hình giật.
    /// Ở đây khung hình được thu nhỏ sẵn trên luồng giải mã (chỉ đọc các điểm ảnh cần dùng), luồng giao diện chỉ dán ảnh nhỏ.
    /// Khung hình gốc trong trình phát giữ nguyên nên ảnh chụp cho AI không đổi.
    /// Khi trình phát được chuyển sang cửa sổ khác (thiết lập, xem lớn) thì dùng lại cách vẽ của thư viện.
    /// Tắt: đặt BatVeNhanh = false rồi build lại.
    /// </summary>
    public sealed class VeNhanhOCamera
    {
        /// <summary>Công tắc vẽ nhanh. Đặt false (rồi build lại) để quay về cách vẽ gốc của thư viện.</summary>
        public static readonly bool BatVeNhanh = true;

        private const BindingFlags RiengTu = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly FieldInfo truongThongBao = typeof(VideoSourcePlayer).GetField("lastMessage", RiengTu);
        private static readonly FieldInfo truongDangDung = typeof(VideoSourcePlayer).GetField("requestedToStop", RiengTu);
        private static readonly FieldInfo truongFps = typeof(VideoSourcePlayer).GetField("fps", RiengTu);
        private static readonly FieldInfo truongDangGhi = typeof(VideoSourcePlayer).GetField("isRecording", RiengTu);
        private static readonly MethodInfo hamVeGoc = typeof(VideoSourcePlayer).GetMethod("VideoSourcePlayer_Paint", RiengTu);

        private readonly VideoSourcePlayer trinhPhat;
        private readonly Control khungDanhSach;
        private readonly PaintEventHandler veGoc;

        // hai ảnh nhỏ: luồng giải mã ghi vào anhSau (khoaGhi) rồi mới đổi chỗ (khoa); luồng giao diện chỉ giữ khoa để dán anhHien
        private readonly object khoa = new object();
        private readonly object khoaGhi = new object();
        private Bitmap anhHien, anhSau;
        private int[] viTriX1, viTriX2;    // vị trí byte trong dòng ảnh gốc của 2 điểm lấy mẫu theo chiều ngang
        private int viTriChoRong, viTriChoGoc, viTriChoByte;
        private int rongGoc, caoGoc;
        private volatile int rongO, caoO;
        private Font phongChu;
        private string chuDaDo;
        private SizeF kichThuocChu;

        private VeNhanhOCamera(VideoSourcePlayer trinhPhat, Control khungDanhSach)
        {
            this.trinhPhat = trinhPhat;
            this.khungDanhSach = khungDanhSach;
            veGoc = (PaintEventHandler)Delegate.CreateDelegate(typeof(PaintEventHandler), trinhPhat, hamVeGoc);
        }

        /// <summary>Gọi trên luồng giao diện, sau khi trình phát đã được đưa vào ô camera. Gọi lặp lại không sao.</summary>
        public static void Gan(object trinhPhatCamera, Control khungDanhSach)
        {
            var player = trinhPhatCamera as VideoSourcePlayer;
            if (player == null) return;     // trình phát SDK của hãng tự vẽ
            try
            {
                if (!BatVeNhanh)
                    return;
                if (truongThongBao == null || truongDangDung == null || truongFps == null || truongDangGhi == null || hamVeGoc == null)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Vẽ nhanh ô camera: thư viện video khác bản dự kiến, dùng cách vẽ gốc");
                    return;
                }
                lock (daGan)
                {
                    if (daGan.ContainsKey(player)) return;
                    var ve = new VeNhanhOCamera(player, khungDanhSach);
                    daGan.Add(player, ve);
                    ve.BatDau();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Vẽ nhanh ô camera", ex);
            }
        }

        private static readonly Dictionary<VideoSourcePlayer, VeNhanhOCamera> daGan = new Dictionary<VideoSourcePlayer, VeNhanhOCamera>();

        private void BatDau()
        {
            CapNhatKichThuoc();
            trinhPhat.SizeChanged += (s, e) => CapNhatKichThuoc();
            trinhPhat.ParentChanged += (s, e) => CapNhatKichThuoc();
            trinhPhat.Disposed += (s, e) => GiaiPhong();
            trinhPhat.NewFrame += CoKhungMoi;
            trinhPhat.Paint -= veGoc;
            trinhPhat.Paint += Ve;
        }

        private void CapNhatKichThuoc()
        {
            bool oDanhSach = trinhPhat.Parent == khungDanhSach;
            rongO = oDanhSach ? Math.Max(0, trinhPhat.ClientSize.Width - 2) : 0;
            caoO = oDanhSach ? Math.Max(0, trinhPhat.ClientSize.Height - 2) : 0;
            if (!oDanhSach)
                BoAnhNho();     // không để lại ảnh cũ khi quay về danh sách
        }

        private void GiaiPhong()
        {
            lock (daGan) daGan.Remove(trinhPhat);
            BoAnhNho();
            if (phongChu != null) phongChu.Dispose();
            phongChu = null;
        }

        private void BoAnhNho()
        {
            lock (khoaGhi)
                lock (khoa)
                {
                    if (anhHien != null) anhHien.Dispose();
                    if (anhSau != null) anhSau.Dispose();
                    anhHien = anhSau = null;
                }
        }

        // chạy trên luồng giải mã, trong khóa của trình phát
        private void CoKhungMoi(object sender, ref Bitmap anh)
        {
            int rong = rongO, cao = caoO;
            if (anh == null || rong <= 0 || cao <= 0) return;
            try
            {
                lock (khoaGhi)
                    ThuNho(anh, rong, cao);
            }
            catch (Exception ex)
            {
                BoAnhNho();     // quay về cách vẽ gốc
                AppLog.Add(LogType.Error, LogModule.Camera, "Vẽ nhanh ô camera, thu nhỏ khung hình lỗi", ex);
                rongO = 0;
            }
        }

        // mỗi điểm ảnh nhỏ lấy trung bình 4 điểm trong ô tương ứng của ảnh gốc; chỉ đọc đúng các điểm đó
        private unsafe void ThuNho(Bitmap nguon, int rong, int cao)
        {
            PixelFormat dinhDang = nguon.PixelFormat;
            int byteMoiDiem;
            if (dinhDang == PixelFormat.Format24bppRgb) byteMoiDiem = 3;
            else if (dinhDang == PixelFormat.Format32bppArgb || dinhDang == PixelFormat.Format32bppRgb || dinhDang == PixelFormat.Format32bppPArgb) byteMoiDiem = 4;
            else
            {
                BoAnhNho();
                return;
            }

            int wg = nguon.Width, hg = nguon.Height;
            if (anhSau == null || anhSau.Width != rong || anhSau.Height != cao)
            {
                if (anhSau != null) anhSau.Dispose();
                anhSau = new Bitmap(rong, cao, PixelFormat.Format32bppPArgb);
            }
            if (viTriX1 == null || viTriChoRong != rong || viTriChoGoc != wg || viTriChoByte != byteMoiDiem)
            {
                viTriX1 = new int[rong];
                viTriX2 = new int[rong];
                for (int x = 0; x < rong; x++)
                {
                    viTriX1[x] = (int)(((long)x * 4 + 1) * wg / (rong * 4L)) * byteMoiDiem;
                    viTriX2[x] = (int)(((long)x * 4 + 3) * wg / (rong * 4L)) * byteMoiDiem;
                }
                viTriChoRong = rong;
                viTriChoGoc = wg;
                viTriChoByte = byteMoiDiem;
            }

            BitmapData du = nguon.LockBits(new Rectangle(0, 0, wg, hg), ImageLockMode.ReadOnly, dinhDang);
            try
            {
                BitmapData dich = anhSau.LockBits(new Rectangle(0, 0, rong, cao), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
                try
                {
                    byte* goc = (byte*)du.Scan0;
                    byte* dau = (byte*)dich.Scan0;
                    int[] x1s = viTriX1, x2s = viTriX2;
                    for (int y = 0; y < cao; y++)
                    {
                        int y1 = (int)(((long)y * 4 + 1) * hg / (cao * 4L));
                        int y2 = (int)(((long)y * 4 + 3) * hg / (cao * 4L));
                        byte* dong1 = goc + (long)y1 * du.Stride;
                        byte* dong2 = goc + (long)y2 * du.Stride;
                        uint* ra = (uint*)(dau + (long)y * dich.Stride);
                        for (int x = 0; x < rong; x++)
                        {
                            byte* a1 = dong1 + x1s[x], b1 = dong1 + x2s[x];
                            byte* a2 = dong2 + x1s[x], b2 = dong2 + x2s[x];
                            uint xanhDuong = (uint)(a1[0] + b1[0] + a2[0] + b2[0]) >> 2;
                            uint xanhLa = (uint)(a1[1] + b1[1] + a2[1] + b2[1]) >> 2;
                            uint doMau = (uint)(a1[2] + b1[2] + a2[2] + b2[2]) >> 2;
                            ra[x] = 0xFF000000u | (doMau << 16) | (xanhLa << 8) | xanhDuong;
                        }
                    }
                }
                finally
                {
                    anhSau.UnlockBits(dich);
                }
            }
            finally
            {
                nguon.UnlockBits(du);
            }
            lock (khoa)
            {
                Bitmap cu = anhHien;
                anhHien = anhSau;
                anhSau = cu;
                rongGoc = wg;
                caoGoc = hg;
            }
        }

        private void Ve(object sender, PaintEventArgs e)
        {
            try
            {
                // chưa có khung, đang dừng, đang báo lỗi hoặc trình phát ở cửa sổ khác: thư viện vẽ
                if (trinhPhat.Parent != khungDanhSach || (bool)truongDangDung.GetValue(trinhPhat) || truongThongBao.GetValue(trinhPhat) != null)
                {
                    veGoc(sender, e);
                    return;
                }

                bool daVe = false;
                lock (khoa)
                {
                    if (anhHien != null)
                    {
                        VeAnhVaChu(e.Graphics, trinhPhat.ClientRectangle);
                        daVe = true;
                    }
                }
                if (!daVe)
                    veGoc(sender, e);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Vẽ nhanh ô camera, vẽ lỗi", ex);
            }
        }

        // các lớp phủ giống cách vẽ của thư viện
        private void VeAnhVaChu(Graphics g, Rectangle khung)
        {
            int rong = khung.Width - 2, cao = khung.Height - 2;
            using (var vien = new Pen(trinhPhat.BorderColor, 1f))
                g.DrawRectangle(vien, khung.X, khung.Y, khung.Width - 1, khung.Height - 1);

            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(anhHien, new Rectangle(khung.X + 1, khung.Y + 1, rong, cao));
            g.PixelOffsetMode = PixelOffsetMode.Default;

            List<Point> daGiac = trinhPhat.MotionPolygonPoints;
            if (trinhPhat.DisplayMotionPolygon && daGiac != null && daGiac.Count > 1)
            {
                var diem = new Point[daGiac.Count];
                for (int i = 0; i < diem.Length; i++)
                    diem[i] = new Point(daGiac[i].X * rong / rongGoc + khung.X + 1, daGiac[i].Y * cao / caoGoc + khung.Y + 1);
                using (var but = new Pen(trinhPhat.MotionPolygonColor, trinhPhat.MotionRectangleLineWidth))
                    g.DrawPolygon(but, diem);
            }
            if (trinhPhat.DisplayMotionRegion)
                VeCacVung(g, khung, trinhPhat.MotionRectangles, trinhPhat.MotionRectangleColor);
            if (trinhPhat.DisplayLPRRegion)
                VeCacVung(g, khung, trinhPhat.LPRRegionRectangles, trinhPhat.LPRRegionColor);
            if (trinhPhat.DisplayRecognitionRegion)
                VeCacVung(g, khung, trinhPhat.RecognitionRegionRectangles, trinhPhat.RecognitionRegionColor);

            string chu = trinhPhat.TextOverlay;
            if (trinhPhat.ShowOverlayFrameRate)
                chu += " " + ((float)truongFps.GetValue(trinhPhat)).ToString("F1", CultureInfo.CurrentCulture) + " FPS";
            if (!string.IsNullOrEmpty(chu))
            {
                float co = Math.Max(1, trinhPhat.TextOverlaySize);
                if (phongChu == null || phongChu.Size != co)
                {
                    if (phongChu != null) phongChu.Dispose();
                    phongChu = new Font("Microsoft Sans Serif", co, FontStyle.Bold);
                    chuDaDo = null;
                }
                TextOverlayLocation viTri = trinhPhat.TextOverlayLocation;
                // chỉ đo khi chữ đổi (mỗi giây một lần theo FPS), không đo lại ở mọi khung hình
                if (chu != chuDaDo)
                {
                    kichThuocChu = g.MeasureString(chu, phongChu);
                    chuDaDo = chu;
                }
                SizeF kichThuoc = kichThuocChu;
                float x = 5f, y = 5f;
                if (viTri == TextOverlayLocation.TopRight || viTri == TextOverlayLocation.BottomRight)
                    x = trinhPhat.Width - kichThuoc.Width - 5f;
                if (viTri == TextOverlayLocation.BottomLeft || viTri == TextOverlayLocation.BottomRight)
                    y = trinhPhat.Height - kichThuoc.Height - 5f;
                using (var mau = new SolidBrush(trinhPhat.TextOverlayColor))
                    g.DrawString(chu, phongChu, mau, x, y);
            }

            if ((bool)truongDangGhi.GetValue(trinhPhat))
                g.FillEllipse(Brushes.Red, trinhPhat.Width - 20, 4, 16, 16);
        }

        private void VeCacVung(Graphics g, Rectangle khung, Rectangle[] vungs, Color mau)
        {
            if (vungs == null || vungs.Length == 0) return;
            int rong = khung.Width - 2, cao = khung.Height - 2;
            using (var but = new Pen(mau, trinhPhat.MotionRectangleLineWidth))
                foreach (Rectangle v in vungs)
                    g.DrawRectangle(but, v.X * rong / rongGoc + khung.X + 1, v.Y * cao / caoGoc + khung.Y + 1,
                        v.Width * rong / rongGoc, v.Height * cao / caoGoc);
        }
    }
}
