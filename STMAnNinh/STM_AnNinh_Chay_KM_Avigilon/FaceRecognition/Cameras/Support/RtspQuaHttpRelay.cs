using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Cameras.Support
{
    /// <summary>
    /// Cổng chuyển tiếp trên 127.0.0.1 cho camera chỉ mở cổng web: thư viện phát video chỉ biết RTSP trên TCP,
    /// còn cổng web của camera chỉ nhận RTSP bọc trong HTTP (GET để nhận, POST base64 để gửi).
    /// Camera nhận RTSP trực tiếp, và các yêu cầu HTTP (mjpeg, jpeg), được chuyển tiếp nguyên vẹn.
    /// Mọi kết nối tới camera chạy ở luồng nền nên không làm treo giao diện.
    /// </summary>
    public sealed class RtspQuaHttpRelay
    {
        private const int ThoiGianCho = 5000; // ms
        private const string DuongHamMacDinh = "/Src/MediaInput/stream_1";
        private const int DoTreDem = 1000; // ms hình được giữ lại trước khi phát
        private const int TreToiDa = 3000; // ms
        private const double NhipRtp = 90; // đơn vị mốc thời gian hình trong 1 ms (90 kHz)

        private static readonly Dictionary<string, RtspQuaHttpRelay> dsRelay = new Dictionary<string, RtspQuaHttpRelay>();

        private readonly string host;
        private readonly int port;
        private readonly TcpListener listener;
        private int kieu; // 0 chưa biết, 1 RTSP trực tiếp, 2 RTSP qua HTTP
        private volatile bool dangNgat; // đang ngắt camera: không nhận / mở thêm kết nối
        // các kết nối (phía trình phát và phía camera) của từng phiên đang phục vụ
        private readonly List<List<TcpClient>> dsPhien = new List<List<TcpClient>>();

        private RtspQuaHttpRelay(string host, int port)
        {
            this.host = host;
            this.port = port;
            listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            ChayNen(NhanKetNoi);
        }

        /// <summary>Địa chỉ "127.0.0.1:cổng" dùng thay cho địa chỉ camera. Mỗi camera một cổng riêng để ngắt được riêng.</summary>
        public static string DiaChiThayThe(int idCamera, string host, int port)
        {
            lock (dsRelay)
            {
                RtspQuaHttpRelay relay;
                string khoa = idCamera + "|" + host.ToLowerInvariant() + ":" + port;
                if (!dsRelay.TryGetValue(khoa, out relay))
                    dsRelay[khoa] = relay = new RtspQuaHttpRelay(host, port);
                relay.dangNgat = false;
                return "127.0.0.1:" + ((IPEndPoint)relay.listener.LocalEndpoint).Port;
            }
        }

        /// <summary>Gọi trước khi ngắt camera: đóng mọi kết nối đang chuyển tiếp để trình phát nhận được kết thúc luồng,
        /// không ngồi chờ dữ liệu từ camera. Nhận kết nối lại ở lần DiaChiThayThe tiếp theo.</summary>
        public static void NgatKetNoi(int idCamera)
        {
            string dau = idCamera + "|";
            var ds = new List<RtspQuaHttpRelay>();
            lock (dsRelay)
            {
                foreach (var kv in dsRelay)
                    if (kv.Key.StartsWith(dau, StringComparison.Ordinal))
                        ds.Add(kv.Value);
            }
            foreach (RtspQuaHttpRelay relay in ds)
            {
                relay.dangNgat = true;
                List<TcpClient>[] phien;
                lock (relay.dsPhien) phien = relay.dsPhien.ToArray();
                if (phien.Length == 0) continue;
                foreach (List<TcpClient> p in phien) Dong(p);
                AppLog.Add(LogType.Info, LogModule.Camera, "RTSP qua HTTP: đóng phiên để ngắt camera", data: new { host = relay.host, port = relay.port, phienLength = phien.Length });
            }
        }

        private static void Dong(List<TcpClient> dsKetNoi)
        {
            TcpClient[] ds;
            lock (dsKetNoi) ds = dsKetNoi.ToArray();
            foreach (TcpClient c in ds) c.Close();
        }

        private static void ChayNen(ThreadStart viec)
        {
            new Thread(viec) { IsBackground = true, Name = "RtspQuaHttp" }.Start();
        }

        private void NhanKetNoi()
        {
            while (true)
            {
                try
                {
                    TcpClient khach = listener.AcceptTcpClient();
                    ChayNen(delegate { PhucVu(khach); });
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "RTSP qua HTTP ngừng nhận kết nối", ex, new { host = host, port = port });
                    return;
                }
            }
        }

        private void PhucVu(TcpClient khach)
        {
            var dsKetNoi = new List<TcpClient> { khach };
            lock (dsPhien) dsPhien.Add(dsKetNoi);
            try
            {
                if (dangNgat) return;
                NetworkStream tuKhach = khach.GetStream();
                byte[] dau = DocHeader(tuKhach);
                if (dau == null) return;
                string dongDau = Encoding.ASCII.GetString(dau).Split('\r')[0]; // "OPTIONS rtsp://127.0.0.1:x/duong/dan RTSP/1.0"

                if (dongDau.Contains(" RTSP/") && KieuCamera() == 2)
                    QuaHttp(tuKhach, dau, DuongDan(dongDau), dsKetNoi);
                else
                    TrucTiep(tuKhach, dau, dsKetNoi);
            }
            catch (Exception ex)
            {
                // một trong hai đầu đóng kết nối cũng rơi vào đây
                AppLog.Add(LogType.Info, LogModule.Camera, "RTSP qua HTTP đóng kết nối", data: new { host = host, port = port, error = ex.Message });
            }
            finally
            {
                Dong(dsKetNoi);
                lock (dsPhien) dsPhien.Remove(dsKetNoi);
            }
        }

        private TcpClient KetNoiCamera(List<TcpClient> dsKetNoi)
        {
            var c = new TcpClient();
            lock (dsKetNoi)
            {
                if (dangNgat) throw new IOException("đang ngắt camera");
                dsKetNoi.Add(c);
            }
            if (!c.ConnectAsync(host, port).Wait(ThoiGianCho))
                throw new TimeoutException("Không kết nối được camera " + host + ":" + port);
            c.ReceiveTimeout = ThoiGianCho;
            c.SendTimeout = ThoiGianCho;
            return c;
        }

        // Hỏi thử một lệnh RTSP không cần đăng nhập: cổng RTSP trả lời "RTSP/...", cổng web thì không
        private int KieuCamera()
        {
            if (kieu != 0) return kieu;
            var dsKetNoi = new List<TcpClient>();
            try
            {
                NetworkStream s = KetNoiCamera(dsKetNoi).GetStream();
                Gui(s, "OPTIONS rtsp://" + host + ":" + port + " RTSP/1.0\r\nCSeq: 1\r\n\r\n");
                var buf = new byte[5];
                int n = 0;
                try
                {
                    while (n < buf.Length)
                    {
                        int doc = s.Read(buf, n, buf.Length - n);
                        if (doc <= 0) break;
                        n += doc;
                    }
                }
                catch (IOException) { } // không trả lời / ngắt ngang: không phải cổng RTSP
                kieu = Encoding.ASCII.GetString(buf, 0, n) == "RTSP/" ? 1 : 2;
                AppLog.Add(LogType.Info, LogModule.Camera, "Chọn cách nhận RTSP", data: new { host = host, port = port, mode = kieu == 1 ? "trực tiếp" : "qua HTTP" });
                return kieu;
            }
            finally
            {
                foreach (TcpClient c in dsKetNoi) c.Close();
            }
        }

        private void TrucTiep(NetworkStream tuKhach, byte[] dau, List<TcpClient> dsKetNoi)
        {
            TcpClient camera = KetNoiCamera(dsKetNoi);
            camera.ReceiveTimeout = 0;
            NetworkStream s = camera.GetStream();
            s.Write(dau, 0, dau.Length);
            // dòng đầu có " RTSP/"; mjpeg/jpeg qua HTTP thì chuyển nguyên vẹn
            bool laRtsp = Encoding.ASCII.GetString(dau).Split('\n')[0].Contains(" RTSP/");
            ChayNen(delegate { if (laRtsp) SaoChepCoDem(s, tuKhach, dsKetNoi); else SaoChep(s, tuKhach, dsKetNoi); });
            tuKhach.CopyTo(s);
        }

        private void QuaHttp(NetworkStream tuKhach, byte[] dau, string duongDan, List<TcpClient> dsKetNoi)
        {
            string phien = Guid.NewGuid().ToString("N").Substring(0, 22);
            string chung = "x-sessioncookie: " + phien + "\r\nPragma: no-cache\r\nCache-Control: no-cache\r\n";

            // kênh nhận
            string trangThai;
            TcpClient nhan = MoKenhNhan(duongDan, chung, dsKetNoi, out trangThai);
            if (trangThai.Contains(" 401") && duongDan != DuongHamMacDinh)
            {
                // i-PRO đòi đăng nhập HTTP ở một số đường dẫn (vd /MediaInput/h264). Đường của đường hầm không quyết định
                // luồng nào được phát (lệnh RTSP bên trong mới quyết định, và vẫn đăng nhập RTSP) nên mở qua đường mặc định
                duongDan = DuongHamMacDinh;
                nhan = MoKenhNhan(duongDan, chung, dsKetNoi, out trangThai);
            }
            if (!trangThai.Contains(" 200"))
                throw new IOException("Camera không nhận RTSP qua HTTP: " + trangThai);
            NetworkStream sNhan = nhan.GetStream();
            nhan.ReceiveTimeout = 0;

            // kênh gửi
            NetworkStream sGui = KetNoiCamera(dsKetNoi).GetStream();
            Gui(sGui, "POST " + duongDan + " HTTP/1.0\r\n" + chung + "Content-Type: application/x-rtsp-tunnelled\r\n" +
                      "Content-Length: 32767\r\nExpires: Sun, 9 Jan 1972 00:00:00 GMT\r\n\r\n");

            ChayNen(delegate { SaoChepCoDem(sNhan, tuKhach, dsKetNoi); });

            // mã hóa base64 trọn từng gói, không cắt ngang lệnh RTSP
            byte[] goi = DocPhanThan(tuKhach, dau);
            while (goi != null)
            {
                Gui(sGui, Convert.ToBase64String(goi));
                goi = DocGoi(tuKhach);
            }
        }

        private TcpClient MoKenhNhan(string duongDan, string chung, List<TcpClient> dsKetNoi, out string trangThai)
        {
            TcpClient c = KetNoiCamera(dsKetNoi);
            NetworkStream s = c.GetStream();
            Gui(s, "GET " + duongDan + " HTTP/1.0\r\n" + chung + "Accept: application/x-rtsp-tunnelled\r\n\r\n");
            byte[] traLoi = DocHeader(s);
            trangThai = traLoi == null ? "(không trả lời)" : Encoding.ASCII.GetString(traLoi).Split('\r')[0];
            return c;
        }

        private static void SaoChep(Stream nguon, Stream dich, List<TcpClient> dsKetNoi)
        {
            try { nguon.CopyTo(dich); }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            // đầu bên kia đã đóng: đóng hết để luồng đang đọc chiều ngược lại thoát ra
            Dong(dsKetNoi);
        }

        // chiều camera -> trình phát của kết nối RTSP: thư viện nhận gói nào vẽ ngay, nên đường truyền
        // về từng đợt thì hình giật. Giữ lại khoảng DoTreDem ms rồi thả theo mốc thời gian RTP của hình.
        private void SaoChepCoDem(Stream nguon, Stream dich, List<TcpClient> dsKetNoi)
        {
            var hangDoi = new BlockingCollection<byte[]>(20000); // đầy thì ngừng đọc camera
            var huy = new CancellationTokenSource();
            long mocMoiNhat = -1; // mốc RTP của gói hình mới nhận
            ChayNen(delegate
            {
                try
                {
                    var vao = new BufferedStream(nguon, 65536);
                    byte[] g;
                    while ((g = DocGoi(vao)) != null)
                    {
                        uint m;
                        if (LaGoiHinh(g, out m)) Interlocked.Exchange(ref mocMoiNhat, m);
                        hangDoi.Add(g, huy.Token);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Info, LogModule.Camera, "RTSP ngừng nhận từ camera", data: new { host = host, port = port, error = ex.Message });
                }
                finally { hangDoi.CompleteAdding(); }
            });

            try
            {
                var dongHo = Stopwatch.StartNew();
                bool coGoc = false;
                uint mocGoc = 0;
                double gioGoc = 0; // thời điểm (ms) phải phát gói có mốc mocGoc
                foreach (byte[] g in hangDoi.GetConsumingEnumerable())
                {
                    uint moc;
                    if (LaGoiHinh(g, out moc))
                    {
                        double bayGio = dongHo.Elapsed.TotalMilliseconds;
                        double tuGoc = unchecked((int)(moc - mocGoc)) / NhipRtp;
                        double cho = gioGoc + tuGoc - bayGio;
                        if (!coGoc || cho > TreToiDa * 2 || cho < -TreToiDa)
                        {
                            // gói đầu, hoặc mốc thời gian nhảy / mất tín hiệu lâu: đệm lại từ đầu
                            coGoc = true;
                            mocGoc = moc;
                            gioGoc = bayGio + DoTreDem;
                            cho = DoTreDem;
                        }
                        else
                        {
                            if (cho < -5)
                            {
                                // hết đệm: lùi lịch phát để những đợt sau có dư nhiều hơn
                                gioGoc -= cho;
                                cho = 0;
                            }
                            // đang giữ quá nhiều (đồng hồ camera chạy nhanh, máy xử lý chậm): phát nhanh lên để không trễ dần
                            double dangGiu = unchecked((int)((uint)Interlocked.Read(ref mocMoiNhat) - moc)) / NhipRtp;
                            if (dangGiu > TreToiDa)
                            {
                                gioGoc -= dangGiu - TreToiDa;
                                cho -= dangGiu - TreToiDa;
                            }
                        }
                        if (cho >= 1) Thread.Sleep((int)Math.Min(cho, TreToiDa));
                    }
                    dich.Write(g, 0, g.Length);
                }
            }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            finally
            {
                huy.Cancel();
                Dong(dsKetNoi);
            }
        }

        // gói RTP trên kênh 0 (luồng được thiết lập đầu tiên là hình)
        private static bool LaGoiHinh(byte[] g, out uint moc)
        {
            moc = 0;
            if (g.Length < 16 || g[0] != '$' || g[1] != 0 || (g[4] & 0xC0) != 0x80) return false;
            moc = ((uint)g[8] << 24) | ((uint)g[9] << 16) | ((uint)g[10] << 8) | g[11];
            return true;
        }

        private static void Gui(Stream s, string noiDung)
        {
            byte[] b = Encoding.ASCII.GetBytes(noiDung);
            s.Write(b, 0, b.Length);
        }

        // đọc tới hết dòng trống; null nếu đầu bên kia đóng trước đó
        private static byte[] DocHeader(Stream s, int byteDau = -1)
        {
            var ms = new MemoryStream();
            if (byteDau >= 0) ms.WriteByte((byte)byteDau);
            uint cuoi = 0;
            while (ms.Length < 65536)
            {
                int b = s.ReadByte();
                if (b < 0) return null;
                ms.WriteByte((byte)b);
                cuoi = (cuoi << 8) | (uint)b;
                if (cuoi == 0x0D0A0D0A) return ms.ToArray();
            }
            throw new IOException("Header quá dài");
        }

        // gói tiếp theo từ trình phát: dữ liệu xen kẽ ($, kênh, độ dài 2 byte) hoặc một lệnh RTSP
        private static byte[] DocGoi(Stream s)
        {
            int b = s.ReadByte();
            if (b < 0) return null;
            if (b == '$')
            {
                byte[] h = DocDu(s, 3);
                if (h == null) return null;
                byte[] than = DocDu(s, (h[1] << 8) | h[2]);
                if (than == null) return null;
                var goi = new byte[4 + than.Length];
                goi[0] = (byte)'$';
                Buffer.BlockCopy(h, 0, goi, 1, 3);
                Buffer.BlockCopy(than, 0, goi, 4, than.Length);
                return goi;
            }
            byte[] header = DocHeader(s, b);
            return header == null ? null : DocPhanThan(s, header);
        }

        // ghép phần thân (Content-Length) vào sau header
        private static byte[] DocPhanThan(Stream s, byte[] header)
        {
            int doDai = 0;
            foreach (string dong in Encoding.ASCII.GetString(header).Split('\n'))
                if (dong.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                    int.TryParse(dong.Substring(15).Trim(), out doDai);
            if (doDai <= 0 || doDai > 65536) return header;
            byte[] than = DocDu(s, doDai);
            if (than == null) return null;
            var goi = new byte[header.Length + than.Length];
            Buffer.BlockCopy(header, 0, goi, 0, header.Length);
            Buffer.BlockCopy(than, 0, goi, header.Length, than.Length);
            return goi;
        }

        private static byte[] DocDu(Stream s, int soByte)
        {
            var b = new byte[soByte];
            int n = 0;
            while (n < soByte)
            {
                int doc = s.Read(b, n, soByte - n);
                if (doc <= 0) return null;
                n += doc;
            }
            return b;
        }

        private static string DuongDan(string dongDau)
        {
            string[] phan = dongDau.Split(' ');
            Uri uri;
            return phan.Length > 1 && Uri.TryCreate(phan[1], UriKind.Absolute, out uri) ? uri.PathAndQuery : "/";
        }
    }
}
