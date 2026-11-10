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
    public partial class frmViewCamera : Form
    {
        public ObjectCamera objectCamera = new ObjectCamera();

        public frmViewCamera(string rtsp, string ten)
        {
            InitializeComponent();
            objectCamera.linkRTSP = rtsp;
            objectCamera.tenCam = ten;
        }


        private void frmBlackList_Load(object sender, EventArgs e)
        {
            try
            {
                if (objectCamera != null)
                {

                    ucCameraView camera = new ucCameraView(objectCamera.linkRTSP, objectCamera.tenCam);

                    camera.Start();
                    camera.Dock = DockStyle.Fill;
                    this.Controls.Add(camera);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                StaticPool.SaveToLogFile(ex.ToString());
            }

        }


        private void frmViewCamera_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (Control controlCam in this.Controls)
            {
                //cap nhat vao control da co
                ucCameraView obCam = (ucCameraView)controlCam;
                obCam.Stop();
            }
        }

    }
}
