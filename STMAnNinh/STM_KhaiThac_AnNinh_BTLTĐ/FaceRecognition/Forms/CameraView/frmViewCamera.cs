using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.VXVideoPlayer;
using STM_KhaiThac_AnNinh.Controls.Devices;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Forms.CameraView
{
    public partial class frmViewCamera : Form
    {
        public ObjectCamera objectCamera = new ObjectCamera();

        public frmViewCamera()
        {
            InitializeComponent();
            Lang.Apply(this);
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
