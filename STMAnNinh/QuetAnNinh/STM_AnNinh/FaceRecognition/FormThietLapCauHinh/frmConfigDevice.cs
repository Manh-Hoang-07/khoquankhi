using SilverSea.Video.Tools;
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

namespace STM_AnNinh.FormThietLapCauHinh
{
    public partial class frmConfigDevice : Form
    {
        private List<tblCamera> camerasOld = new List<tblCamera>();
        public frmConfigDevice()
        {
            InitializeComponent();
        }

        private void frmConfigDevice_Resize(object sender, EventArgs e)
        {
            int width = flowLayoutPanelCam.Width - 10;
            foreach (Control item in flowLayoutPanelCam.Controls)
            {
                item.SafeInvoke(d => d.Width = width);
            }
        }

        private void btnAddCam_Click(object sender, EventArgs e)
        {
            if (flowLayoutPanelCam.Controls.Count >= MainForm.maxCamera)
            {
                MessageBox.Show("Vượt quá số lượng license đăng ký", "Thông báo");
                return;
            }
            int width = flowLayoutPanelCam.Width - 10;
            tblCamera camera = new tblCamera();
            Camera camera1 = new Camera();
            camera.VideoSource = "127.0.0.1";
            camera.CameraType = "View100Server";
            camera.Name = "Camera";
            camera.Login = "admin";
            camera.Password = "12345";
            camera.LaneDirection = 0;
            camera.LaneID = 1;
            camera.GateID = MainForm.configs.idMayTinh;
            camera.StreamType = "h264";
            camera.StreamType2 = "h264";
            camera.ProtocolType = "rtsp";
            camera.UsingPlugins = 3;

            camera1.CameraType = CameraTypes.GetType("View100Server"); 
            camera1.Name = "Camera";
            camera1.Login = "admin";
            camera1.Password = "12345";
            camera1.VideoSource = "192.168.1.20";
            camera1.GateID = MainForm.configs.idMayTinh;
            camera1.StreamType = StreamTypes.GetType("h264");
            camera1.StreamType2 = StreamTypes.GetType("h264");
            camera1.ProtocolType = ProtocolTypes.GetType("rtsp");
            camera1.UsingPlugins = 3;
            ucCameraConfig cameraConfig = new ucCameraConfig(camera, camera1);
            cameraConfig.Width = width;
            cameraConfig.DeleteBtn_Click += CameraConfig_DeleteBtn_Click;
            flowLayoutPanelCam.Controls.Add(cameraConfig);

            if (flowLayoutPanelCam.Controls.Count >= MainForm.maxCamera)
                btnAddCam.Enabled = false;
        }

        private void CameraConfig_DeleteBtn_Click(object sender, EventArgs e)
        {
            if (sender is ucCameraConfig)
            {
                ucCameraConfig camConfig = (ucCameraConfig)sender;
                flowLayoutPanelCam.Controls.Remove(camConfig);

                if (flowLayoutPanelCam.Controls.Count < MainForm.maxCamera)
                    btnAddCam.Enabled = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<tblCamera> camerasNew = new List<tblCamera>();
            foreach (Control item in flowLayoutPanelCam.Controls)
            {
                ucCameraConfig camConfig = (ucCameraConfig)item;
                if (camConfig.CurrentTblCamera != null)
                {
                    camerasNew.Add(camConfig.CurrentTblCamera);
                }
            }
            //Lấy danh sách cam cũ so với danh sách cam mới
            //1. Danh sách cam mới có ID không nằm trong list cũ =>>> Add vào
            var newCamerasOnly = camerasNew.Where(newCam => !camerasOld.Any(oldCam => oldCam.ID == newCam.ID)).ToList();
            //2. Danh sách cam cũ có ID không nằm trong list mới =>>> Xóa đi
            var oldCamerasOnly = camerasOld.Where(oldCam => !camerasNew.Any(newCam => newCam.ID == oldCam.ID)).ToList();
            //3. Danh sách cam nằm trong cả list cũ và list mới =>>> Update
            var commonCameras = camerasNew.Where(newCam => camerasOld.Any(oldCam => oldCam.ID == newCam.ID)).ToList();

            TblCameraBusiness cameraBusiness = new TblCameraBusiness();
            if (newCamerasOnly != null && newCamerasOnly.Count > 0)
            {
                for (int i = 0; i < newCamerasOnly.Count; i++)
                {
                    newCamerasOnly[i].SyncID = StaticPool.GetSyncID();
                    cameraBusiness.Add(newCamerasOnly[i]);
                }
            }
            if (oldCamerasOnly != null && oldCamerasOnly.Count > 0)
            {
                for (int i = 0; i < oldCamerasOnly.Count; i++)
                {
                    cameraBusiness.DeleteByID(oldCamerasOnly[i].ID);
                }
            }
            if (commonCameras != null && commonCameras.Count > 0)
            {
                for (int i = 0; i < commonCameras.Count; i++)
                {
                    cameraBusiness.Update(commonCameras[i]);
                }
            }

            MainForm.configs.LoadCameras();
            camerasOld = new List<tblCamera>(MainForm.configs.tblCameras);

            MainForm.configs.UpdateCapNhapThongTinCamera();
            if (StaticPool.language != "en-US")
            {
                MessageBox.Show("Lưu thông tin camera thành công", "Thông báo");
            }
            else
            {
                MessageBox.Show("Successully!", "Information");
            }
        }

        private void frmConfigDevice_Load(object sender, EventArgs e)
        {
            camerasOld = new List<tblCamera>(MainForm.configs.tblCameras);
            //Hiển thị danh sách camera
            for (int i = 0; i < MainForm.configs.Cameras.Count; i++)
            {
                int width = flowLayoutPanelCam.Width - 10;
                Camera camera = MainForm.configs.Cameras[i];
                tblCamera tblCamera = MainForm.configs.tblCameras[i];
                ucCameraConfig cameraConfig = new ucCameraConfig(tblCamera, camera);
                cameraConfig.Width = width;
                cameraConfig.DeleteBtn_Click += CameraConfig_DeleteBtn_Click;
                flowLayoutPanelCam.Controls.Add(cameraConfig);
            }
            if (flowLayoutPanelCam.Controls.Count >= MainForm.maxCamera)
                btnAddCam.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
