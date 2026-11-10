using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.VXVideoPlayer;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmViewCamera : Form
    {
        public ObjectCamera objectCamera = new ObjectCamera();

        public frmViewCamera()
        {
            InitializeComponent();
        }


        private void frmBlackList_Load(object sender, EventArgs e)
        {
            try
            {
                CameraControl cameraControl = new CameraControl();
                cameraControl.isChoPhepKichDup = false;
                cameraControl.Dock = DockStyle.Fill;
                cameraControl.ob = objectCamera;
                this.Controls.Add(cameraControl);
                
                //bool enableDebug = false;
                //lblTieuDe.Text = objectCamera.tenCam;
                //vxVideoPayer1 = new VXVideoPlayer(enableDebug);
                //vxVideoPayer1.Dock = DockStyle.Fill;
                //panel1.Controls.Add(vxVideoPayer1);
                //vxVideoPayer1.MediaURL = objectCamera.linkRTSP;
                //vxVideoPayer1.EnableAudio = true;
                //vxVideoPayer1.EnableHWDecoding = true;
                //vxVideoPayer1.EnableNoBuffer = false;
                //vxVideoPayer1.MouseWheel += VxVideoPayer_MouseWheel;
                //vxVideoPayer1.MouseDown += VxVideoPayer_MouseDown;
                //vxVideoPayer1.MouseMove += VxVideoPayer_MouseMove;
                //vxVideoPayer1.MouseUp += VxVideoPayer_MouseUp;

                //vxVideoPayer1.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        
        }


        private void frmViewCamera_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (Control controlCam in this.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
        }

    }
}
