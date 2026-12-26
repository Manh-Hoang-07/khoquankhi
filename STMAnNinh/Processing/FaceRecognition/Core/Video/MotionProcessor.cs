using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Newtonsoft.Json;
using Pg;
using Serilog;
using SilverSea.IODevice;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Core.Video
{
    public static class MotionProcessor
    {
        #region motion detection
        public static bool ProcessMotionDetection(
            Camera camera,
            ref MotionDetector detector,
            ref bool isSettingMotionZone,
            ref bool lastMotionState,
            ref long detectionTime,
            ref string motionLevelString,
            ref bool isFirstMotionInSeries)
        {
            bool ret = false;

            try
            {
                if (camera != null && camera.IsRunning && detector != null)
                {
                    Stopwatch st = new Stopwatch();
                    st.Restart();

                    // get current frame
                    float alarmLevel = (float)camera.MotionAlarmLevel / 1000f;

                    // ảnh gốc và ảnh thu nhỏ đều là bộ nhớ GDI+: phải giải phóng cả hai, kể cả khi lỗi giữa chừng
                    using (Bitmap sourceFrame = camera.GetCurrentVideoFrame())
                    {
                        if (sourceFrame != null)
                        {
                            // bằng chứng "camera đang hoạt động": có khung hình thật từ stream (cả chế độ chụp và chuyển động đi qua đây)
                            try { STM_AnNinh.Core.Monitoring.MachineHealthTracker.FrameReceived(camera.ID); } catch { }
                            bool needResize = sourceFrame.Width > 400; // nếu cỡ ảnh > 320x240 mới cần resize

                            // resize lại motion zone theo cỡ ảnh mới
                            if (needResize && !isSettingMotionZone)
                            {
                                isSettingMotionZone = true;
                                if (camera.MotionRectangles != null && camera.MotionRectangles.Length >= 1)
                                {
                                    detector.MotionZones = new Rectangle[1] { GetResizeMotionRectangle(camera.MotionRectangles[0], sourceFrame.Width, sourceFrame.Height) };
                                }
                            }

                            using (Bitmap resizedFrame = needResize ? SilverSea.Untilities.ByteUntils.ResizeBitmap(sourceFrame, 320, 240) : null)
                            {
                                Bitmap frame = needResize ? resizedFrame : sourceFrame;
                                if (frame != null)
                                {
                                    using (AForge.Imaging.UnmanagedImage currentVideoFrame = AForge.Imaging.UnmanagedImage.FromManagedImage(frame))
                                    {
                                        if (detector != null)
                                        {
                                            // process frame
                                            float motionLevel = detector.ProcessFrame(currentVideoFrame);

                                            motionLevelString = "M: " + (motionLevel * 1000f).ToString("F1") + "/" + (alarmLevel * 1000f).ToString("F1");

                                            if (motionLevel > alarmLevel)
                                            {
                                                if (lastMotionState == false)
                                                {
                                                    isFirstMotionInSeries = true;
                                                }

                                                // update current motion state
                                                lastMotionState = true;
                                            }
                                            else
                                            {
                                                // update current motion state
                                                lastMotionState = false;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    st.Stop();
                    detectionTime = st.ElapsedMilliseconds;

                    ret = true;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong ProcessMotionDetection", ex);
            }
            finally
            {
                ImageService.DonBoNho();
            }

            return ret;
        }

        public static Rectangle GetResizeMotionRectangle(Rectangle motionRectangle, int originWidth, int originHeight)
        {
            Rectangle rc = new Rectangle();
            rc.X = motionRectangle.X * 320 / originWidth;
            rc.Y = motionRectangle.Y * 240 / originHeight;
            rc.Width = motionRectangle.Width * 320 / originWidth + 1;
            rc.Height = motionRectangle.Height * 240 / originHeight + 1;
            return rc;
        }
        #endregion
    }
}
