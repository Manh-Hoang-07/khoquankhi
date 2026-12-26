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
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.CameraView
{
    public partial class frmViewCamera4 : Form
    {
        public List<ObjectCamera> listObjectCameras = new List<ObjectCamera>();

        public frmViewCamera4()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        private void frmBlackList_Load(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < listObjectCameras.Count; i++)
                {
                    if (i == 0)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.ob = listObjectCameras[i];
                        panel1.Controls.Add(cameraControl);
                    }
                    else if (i == 1)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.ob = listObjectCameras[i];
                        panel2.Controls.Add(cameraControl);
                    }
                    else if (i == 2)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.ob = listObjectCameras[i];
                        panel3.Controls.Add(cameraControl);
                    }
                    else if (i == 3)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.ob = listObjectCameras[i];
                        panel4.Controls.Add(cameraControl);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        
        }

        private void frmViewCamera_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (Control controlCam in panel1.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel2.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel3.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel4.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
        }

    }
}
