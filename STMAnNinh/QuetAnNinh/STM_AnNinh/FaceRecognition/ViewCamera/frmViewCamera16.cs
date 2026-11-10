using STM_AnNinh.ObjectControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh.ViewCamera
{
    public partial class frmViewCamera16 : Form
    {
        public List<ObjectCamera> listObjectCameras = new List<ObjectCamera>();

        public frmViewCamera16()
        {
            InitializeComponent();
        }

        private void frmBlackList_Load(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < listObjectCameras.Count; i++)
                {
                    if (i == 0)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel1.Controls.Add(cameraControl);
                    }
                    else if (i == 1)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel2.Controls.Add(cameraControl);
                    }
                    else if (i == 2)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel3.Controls.Add(cameraControl);
                    }
                    else if (i == 3)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel4.Controls.Add(cameraControl);
                    }
                    else if (i == 4)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel5.Controls.Add(cameraControl);
                    }
                    else if (i == 5)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel6.Controls.Add(cameraControl);
                    }
                    else if (i == 6)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel7.Controls.Add(cameraControl);
                    }
                    else if (i == 7)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel8.Controls.Add(cameraControl);
                    }
                    else if (i == 8)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel9.Controls.Add(cameraControl);
                    }
                    else if (i == 9)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel10.Controls.Add(cameraControl);
                    }
                    else if (i == 10)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel11.Controls.Add(cameraControl);
                    }
                    else if (i == 11)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel12.Controls.Add(cameraControl);
                    }
                    else if (i == 12)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel13.Controls.Add(cameraControl);
                    }
                    else if (i == 13)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel14.Controls.Add(cameraControl);
                    }
                    else if (i == 14)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
                        panel15.Controls.Add(cameraControl);
                    }
                    else if (i == 15)
                    {
                        ucCameraView cameraControl = new ucCameraView(listObjectCameras[i].linkRTSP + "_sub", listObjectCameras[i].tenCam);
                        cameraControl.Dock = DockStyle.Fill;
                        cameraControl.Start();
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
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel2.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel3.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel4.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel5.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel6.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel7.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel8.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel9.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel10.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel11.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel12.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel13.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel14.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel15.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
            foreach (Control controlCam in panel16.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }

        }

    }
}
