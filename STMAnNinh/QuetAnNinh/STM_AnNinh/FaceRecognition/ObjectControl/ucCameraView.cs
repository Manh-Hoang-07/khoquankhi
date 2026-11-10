using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh.ObjectControl
{
    public partial class ucCameraView : UserControl
    {
        public Camera currentCamera { get; set; }
        public ucCameraView(string linkRTSP, string tenCam)
        {
            InitializeComponent();

            currentCamera = new Camera();
            currentCamera.ID = 1;
            currentCamera.Name = tenCam;
            currentCamera.CameraType = CameraTypes.GetType("ONVIF");
            currentCamera.StreamType = StreamTypes.GetType("h264");
            currentCamera.ProtocolType = ProtocolTypes.GetType("rtsp");
            currentCamera.UsingPlugins = 3;
            currentCamera.VideoPath = linkRTSP;
        }
        public void Start()
        {
            if (currentCamera != null)
            {
                try
                {
                    lblName.SafeInvoke(d => d.Text = currentCamera.Name + "");
                    currentCamera.Start();
                    if (currentCamera.videoSourcePlayer != null)
                    {
                        ((Control)currentCamera.videoSourcePlayer).Name = "videoSourcePlayer";
                        ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                        ((Control)currentCamera.videoSourcePlayer).DoubleClick += new EventHandler(videoSourcePlayer_DoubleClick);
                        panel1.Controls.Add((Control)currentCamera.videoSourcePlayer);
                    }
                }
                catch (Exception ex)
                {
                    StaticPool.SaveToLogFile(ex.ToString());
                }
            }
        }

        private void videoSourcePlayer_DoubleClick(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                SilverSea.Video.Tools.frmViewCamera frm = new SilverSea.Video.Tools.frmViewCamera();
                frm.CurrentCamera = currentCamera;
                frm.ShowDialog(this);
            }
        }
        public void Stop()
        {
            try
            {
                if (currentCamera != null)
                {
                    if (currentCamera.videoSourcePlayer != null)
                    {
                        ((Control)currentCamera.videoSourcePlayer).DoubleClick -= new EventHandler(videoSourcePlayer_DoubleClick);
                        this.panel1.Controls.Remove((Control)currentCamera.videoSourcePlayer);
                    }
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }

        }
    }
}
