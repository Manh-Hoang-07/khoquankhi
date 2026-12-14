using System;
using System.Runtime.InteropServices;
using SilverSea.Video.Tools;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Cameras.Support
{
    /// <summary>Chạy camera, xử lý thêm hai trường hợp của camera i-PRO / Panasonic với luồng H264, H265.</summary>
    public static class KhoiDongCamera
    {
        private const int CongRtspMacDinh = 554;
        private const int GiaiMaMacDinh = 0;
        private const int GiaiMaSDL = 1;
        private const int GiaiMaFFmpeg = 2;

        public static void Chay(Camera camera)
        {
            bool rtsp = camera.CameraType == CameraType.PanasonicPro &&
                        (camera.StreamType == StreamType.h264 || camera.StreamType == StreamType.h265);
            if (!rtsp)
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
