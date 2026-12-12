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
    public partial class frmViewCamera16 : Form
    {
        public List<ObjectCamera> listObjectCameras = new List<ObjectCamera>();

        public frmViewCamera16()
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
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel1.Controls.Add(cameraControl);
                    }
                    else if (i == 1)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel2.Controls.Add(cameraControl);
                    }
                    else if (i == 2)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel3.Controls.Add(cameraControl);
                    }
                    else if (i == 3)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel4.Controls.Add(cameraControl);
                    }
                    else if (i == 4)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel5.Controls.Add(cameraControl);
                    }
                    else if (i == 5)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel6.Controls.Add(cameraControl);
                    }
                    else if (i == 6)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel7.Controls.Add(cameraControl);
                    }
                    else if (i == 7)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel8.Controls.Add(cameraControl);
                    }
                    else if (i == 8)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel9.Controls.Add(cameraControl);
                    }
                    else if (i == 9)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel10.Controls.Add(cameraControl);
                    }
                    else if (i == 10)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel11.Controls.Add(cameraControl);
                    }
                    else if (i == 11)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel12.Controls.Add(cameraControl);
                    }
                    else if (i == 12)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel13.Controls.Add(cameraControl);
                    }
                    else if (i == 13)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel14.Controls.Add(cameraControl);
                    }
                    else if (i == 14)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel15.Controls.Add(cameraControl);
                    }
                    else if (i == 15)
                    {
                        CameraControl cameraControl = new CameraControl();
                        cameraControl.Dock = DockStyle.Fill;
                        listObjectCameras[i].linkRTSP = listObjectCameras[i].linkRTSP + "_sub";
                        cameraControl.ob = listObjectCameras[i];
                        panel16.Controls.Add(cameraControl);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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
            foreach (Control controlCam in panel5.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel6.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel7.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel8.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel9.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel10.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel11.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel12.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel13.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel14.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel15.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }
            foreach (Control controlCam in panel16.Controls)
            {
                //cap nhat vao control da co
                CameraControl obCam = (CameraControl)controlCam;
                obCam.StopCam();
            }

        }

    }
}
