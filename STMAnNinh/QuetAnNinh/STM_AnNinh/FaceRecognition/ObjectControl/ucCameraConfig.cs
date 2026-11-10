using AForge.Video.DirectShow;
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
    public partial class ucCameraConfig : UserControl
    {
        public event EventHandler DeleteBtn_Click;
        // video capture device collection
        private FilterInfoCollection videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
        public Camera CurrentCamera { get; set; }
        public tblCamera CurrentTblCamera { get; set; }
        public ucCameraConfig(tblCamera tbl, Camera camera)
        {
            InitializeComponent();
            CurrentTblCamera = tbl;
            CurrentCamera = camera;
        }

        private void ucCameraConfig_Load(object sender, EventArgs e)
        {
            ShowCameraInfo1();
        }
        /// <summary>
        /// Show khi khởi tạo form
        /// </summary>
        private void ShowCameraInfo1()
        {
            if (CurrentCamera != null)
            {
                if (CurrentCamera.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == CurrentCamera.VideoSource)
                        {
                            txtCamera1.Text = videoDevices[i].Name;
                            if (CurrentCamera.Chanel > 0)
                                txtCamera1.Text += " # " + CurrentCamera.Chanel;
                            txtCamera1.SelectionStart = txtCamera1.Text.Length;
                            break;
                        }
                    }
                }
                else
                {
                    txtCamera1.Text = "[" + CurrentCamera.CameraType.ToString() + "]" + CurrentCamera.VideoSource;
                    txtCamera1.SelectionStart = txtCamera1.Text.Length;
                }

                labelCamera1.SafeInvoke(d => d.ForeColor = (CurrentCamera.CaptureMode == 0 ? Color.DarkGreen : Color.Red));
                labelCamera1.SafeInvoke(d => d.Text = CurrentCamera.Name + "");
            }
        }
        private bool CheckCamera(Camera camera)
        {
            return true;
        }

        private void btnImageSetting1_Click(object sender, EventArgs e)
        {
            if (CurrentCamera != null)
            {
                frmImageSetting frm = new frmImageSetting();
                frm.Text = CurrentCamera.Name;
                frm.CurrentCamera = CurrentCamera;
                frm.indexCam = 0;
                frm.EnablePlateLocationSetting = true;

                frm.ShowDialog();
                CurrentTblCamera = MainForm.configs.ConvertCameraToTblCamera(frm.CurrentCamera);
                ShowCameraInfo1();
            }
        }

        private void ucCameraConfig_Resize(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void btnCameraSetting1_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentTblCamera == null)
                {
                    CurrentTblCamera = new tblCamera();
                    CurrentCamera = new Camera();
                }

                CameraForm form = new CameraForm();
                form.Camera = CurrentCamera;
                form.EnableEditCameraName = true;
                // set callback for camera name checking
                form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

                // show dialogs
                if (form.ShowDialog() == DialogResult.OK)
                {
                    //CurrentCamera = form.Camera;
                    CurrentTblCamera = MainForm.configs.ConvertCameraToTblCamera(form.Camera);
                    if (CurrentTblCamera.StreamType == "mjpeg")
                    {
                        CurrentTblCamera.StreamType = "h264";
                    }
                    ShowCameraInfo1();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (StaticPool.language != "en-US")
            {
                if (MessageBox.Show("Bạn có muốn xóa thông tin camera này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (DeleteBtn_Click != null)
                    {
                        DeleteBtn_Click(this, e);
                    }
                }
            }
            else
            {
                if (MessageBox.Show("Do you want to delete this camera?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (DeleteBtn_Click != null)
                    {
                        DeleteBtn_Click(this, e);
                    }
                }
            }
        }

    }
}
