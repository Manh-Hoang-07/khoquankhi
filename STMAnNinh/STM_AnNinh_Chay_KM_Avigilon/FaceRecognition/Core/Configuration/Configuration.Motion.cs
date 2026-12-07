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

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region motion detection
        public bool ProcessMotionDetection(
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
                    Bitmap currentFrame = null;
                    float alarmLevel = 0f;
                    currentFrame = camera.GetCurrentVideoFrame();
                    alarmLevel = (float)camera.MotionAlarmLevel / 1000f;

                    if (currentFrame != null)
                    {
                        if (currentFrame.Width > 400) // nếu cỡ ảnh > 320x240 mới cần resize
                        {
                            // resize lại motion zone theo cỡ ảnh mới
                            if (!isSettingMotionZone)
                            {
                                isSettingMotionZone = true;
                                if (camera.MotionRectangles != null && camera.MotionRectangles.Length >= 1)
                                {
                                    detector.MotionZones = new Rectangle[1] { GetResizeMotionRectangle(camera.MotionRectangles[0], currentFrame.Width, currentFrame.Height) };
                                }
                            }

                            // resize image
                            currentFrame = SilverSea.Untilities.ByteUntils.ResizeBitmap(currentFrame, 320, 240);
                        }

                        if (currentFrame != null)
                        {
                            using (Bitmap bmp = new Bitmap(currentFrame))
                            {
                                AForge.Imaging.UnmanagedImage currentVideoFrame = AForge.Imaging.UnmanagedImage.FromManagedImage(bmp);
                                if (detector != null && currentVideoFrame != null)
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

                                // release image
                                if (currentVideoFrame != null)
                                {
                                    currentVideoFrame.Dispose();
                                }
                            }

                            currentFrame.Dispose();
                            currentFrame = null;
                        }
                    }

                    st.Stop();
                    detectionTime = st.ElapsedMilliseconds;

                    ret = true;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
            finally
            {
                DonBoNho();
            }

            return ret;
        }

        public Rectangle GetResizeMotionRectangle(Rectangle motionRectangle, int originWidth, int originHeight)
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
