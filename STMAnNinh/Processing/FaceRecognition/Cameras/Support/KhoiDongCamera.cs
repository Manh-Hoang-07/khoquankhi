using System;
using System.Runtime.InteropServices;
using SilverSea.Video.Tools;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Cameras.Support
{
    /// <summary>Chạy camera. Chỉ khi quaWeb được tích (checkbox trong form cài đặt ảnh) và địa chỉ là host:cổng
    /// khác 554 thì mới đi qua RtspQuaHttpRelay; mọi trường hợp khác gọi thẳng camera.Start() như cũ.</summary>
    public static class KhoiDongCamera
    {
        private const int CongRtspMacDinh = 554;
        private const int GiaiMaMacDinh = 0;
        private const int GiaiMaSDL = 1;
        private const int GiaiMaFFmpeg = 2;

        /// <summary>Nhóm hãng và cổng mà cơ chế qua web đã được kiểm chứng: Panasonic/PanasonicPro/IPRO với địa chỉ host:cổng khác 554.</summary>
        public static bool CoTheQuaWeb(Camera camera)
        {
            if (camera == null) return false;
            CameraType kieu = camera.CameraType;
            if (kieu != CameraType.Panasonic && kieu != CameraType.PanasonicPro && kieu != CameraType.IPRO)
                return false;
            string host;
            int port;
            return TachDiaChi(camera.VideoSource, out host, out port) && port != CongRtspMacDinh;
        }

        public static void Chay(Camera camera, bool quaWeb)
        {
            // log cả trường hợp không qua web: trước đây không có dấu vết nào để biết luồng đi thẳng hay qua relay
            AppLog.Add(LogType.Info, LogModule.Camera, "KhoiDongCamera.Chay", data: new { cameraId = camera != null ? camera.ID : 0, quaWeb = quaWeb, videoSource = camera != null ? camera.VideoSource : null });
            if (camera == null || !quaWeb)
            {
                camera.Start();
                return;
            }

            // Địa chỉ và bộ giải mã chỉ đổi trong lúc Start() (thư viện chép vào trình phát),
            // trả lại ngay để cấu hình lưu xuống DB không bị đổi
            string diaChi = camera.VideoSource;
            int giaiMa = camera.UsingPlugins;
            try
            {
                string host;
                int port;
                if (TachDiaChi(diaChi, out host, out port) && port != CongRtspMacDinh)
                {
                    // cổng khác 554 có thể là cổng web của camera
                    camera.VideoSource = RtspQuaHttpRelay.DiaChiThayThe(camera.ID, host, port);
                    if (giaiMa == GiaiMaMacDinh || giaiMa == GiaiMaSDL)
                        camera.UsingPlugins = GiaiMaFFmpeg;
                }
                else
                {
                    // đã tích qua web nhưng địa chỉ không phải host:cổng khác 554: không mở relay, chạy trực tiếp
                    AppLog.Add(LogType.Warning, LogModule.Camera, "đã tích lấy luồng qua web nhưng địa chỉ không đủ điều kiện, chạy trực tiếp", data: new { cameraId = camera.ID, cameraName = camera.Name, videoSource = diaChi });
                }
                try
                {
                    camera.Start();
                }
                catch (COMException ex)
                {
                    // H264 với bộ giải mã mặc định dùng ActiveX; máy chưa cài thì chuyển sang FFmpeg
                    if (ex.ErrorCode != unchecked((int)0x80040154) || camera.UsingPlugins == GiaiMaFFmpeg)
                        throw;
                    AppLog.Add(LogType.Info, LogModule.Camera, "máy chưa cài trình phát ActiveX, dùng FFmpeg", data: new { cameraId = camera.ID });
                    camera.UsingPlugins = GiaiMaFFmpeg;
                    camera.Start();
                }
            }
            finally
            {
                camera.VideoSource = diaChi;
                camera.UsingPlugins = giaiMa;
            }
        }

        /// <summary>Gọi trước các lệnh ngắt của thư viện video. Không ném lỗi.</summary>
        public static void ChuanBiNgat(Camera camera)
        {
            try
            {
                RtspQuaHttpRelay.NgatKetNoi(camera.ID);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "đóng kết nối chuyển tiếp lỗi", ex, new { cameraId = camera.ID });
            }
        }

        // chỉ nhận dạng "host:cổng"
        private static bool TachDiaChi(string diaChi, out string host, out int port)
        {
            host = null;
            port = 0;
            string[] phan = (diaChi ?? "").Trim().Split(':');
            if (phan.Length != 2 || phan[0].Length == 0 || phan[0].Contains("/")) return false;
            host = phan[0];
            return int.TryParse(phan[1], out port) && port > 0 && port <= 65535;
        }
    }
}
