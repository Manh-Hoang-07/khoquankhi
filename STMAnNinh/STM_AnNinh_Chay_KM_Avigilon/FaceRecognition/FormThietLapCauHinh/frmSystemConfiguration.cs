using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AForge.Video.DirectShow;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace STM_AnNinh
{
    public partial class frmSystemConfiguration : Form
    {
        // video capture device collection
        private FilterInfoCollection videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

        #region constructor
        public frmSystemConfiguration()
        {
            InitializeComponent();

            if (MainForm.maxCamera >= 1)
            {
                panel1.Visible = true;
                if (MainForm.maxCamera >= 2)
                {
                    panel2.Visible = true;
                    if (MainForm.maxCamera >= 3)
                    {
                        panel3.Visible = true;
                        if (MainForm.maxCamera >= 4)
                        {
                            panel4.Visible = true;
                            if (MainForm.maxCamera >= 5)
                            {
                                panel5.Visible = true;
                                if (MainForm.maxCamera >= 6)
                                {
                                    panel6.Visible = true;
                                    if (MainForm.maxCamera >= 7)
                                    {
                                        panel7.Visible = true;
                                        if (MainForm.maxCamera >= 8)
                                        {
                                            panel8.Visible = true;
                                            if (MainForm.maxCamera >= 9)
                                            {
                                                panelCam9.Visible = true;
                                                if (MainForm.maxCamera >= 10)
                                                {
                                                    panelCam10.Visible = true;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }    
                    }    
                }    
            }
        }
        #endregion

        #region form load
        private void frmSystemConfiguration_Load(object sender, EventArgs e)
        {
            try
            {
                tabControl1.TabPages.RemoveAt(1);
                // enable/disable [Save] button
                btnSaveLane.Enabled = MainForm.configs.currentUser.CauHinhHeThong;
                numIDMayTinh.Value = MainForm.configs.idMayTinh;

                txtCamera1.Text = GetCameraInfo(MainForm.configs.cameras[0]);
                txtCamera2.Text = GetCameraInfo(MainForm.configs.cameras[1]);
                txtCamera3.Text = GetCameraInfo(MainForm.configs.cameras[2]);
                txtCamera4.Text = GetCameraInfo(MainForm.configs.cameras[3]);
                txtCamera5.Text = GetCameraInfo(MainForm.configs.cameras[4]);
                txtCamera6.Text = GetCameraInfo(MainForm.configs.cameras[5]);
                txtCamera7.Text = GetCameraInfo(MainForm.configs.cameras[6]);
                txtCamera8.Text = GetCameraInfo(MainForm.configs.cameras[7]);
                txtCamera9.Text = GetCameraInfo(MainForm.configs.cameras[8]);
                txtCamera10.Text = GetCameraInfo(MainForm.configs.cameras[9]);


                chkCamera1.Checked = MainForm.configs.cameras[0].Enable;
                if (MainForm.maxCamera >= 2)
                    chkCamera2.Checked = MainForm.configs.cameras[1].Enable;
                if (MainForm.maxCamera >= 3)
                    chkCamera3.Checked = MainForm.configs.cameras[2].Enable;
                if (MainForm.maxCamera >= 4)
                    chkCamera4.Checked = MainForm.configs.cameras[3].Enable;
                if (MainForm.maxCamera >= 5)
                    chkCamera5.Checked = MainForm.configs.cameras[4].Enable;
                if (MainForm.maxCamera >= 6)
                    chkCamera6.Checked = MainForm.configs.cameras[5].Enable;
                if (MainForm.maxCamera >= 7)
                    chkCamera7.Checked = MainForm.configs.cameras[6].Enable;
                if (MainForm.maxCamera >= 8)
                    chkCamera8.Checked = MainForm.configs.cameras[7].Enable;
                if (MainForm.maxCamera >= 9)
                    chkCamera9.Checked = MainForm.configs.cameras[8].Enable;
                if (MainForm.maxCamera >= 10)
                    chkCamera10.Checked = MainForm.configs.cameras[9].Enable;

                //chkIODevice1.Checked = MainForm.configs.ioDevices[0].Enable;
                //chkIODevice2.Checked = MainForm.configs.ioDevices[1].Enable;
                //chkIODevice3.Checked = MainForm.configs.ioDevices[2].Enable;
                //chkIODevice4.Checked = MainForm.configs.ioDevices[3].Enable;
                //chkIODevice5.Checked = MainForm.configs.ioDevices[4].Enable;
                //chkIODevice6.Checked = MainForm.configs.ioDevices[5].Enable;
                //chkIODevice7.Checked = MainForm.configs.ioDevices[6].Enable;
                //chkIODevice8.Checked = MainForm.configs.ioDevices[7].Enable;
                //chkIODevice9.Checked = MainForm.configs.ioDevices[8].Enable;
                //chkIODevice10.Checked = MainForm.configs.ioDevices[9].Enable;

                txtIODevice1.Text = GetIODeviceInfo(MainForm.configs.ioDevices[0]);
                txtIODevice2.Text = GetIODeviceInfo(MainForm.configs.ioDevices[1]);
                txtIODevice3.Text = GetIODeviceInfo(MainForm.configs.ioDevices[2]);
                txtIODevice4.Text = GetIODeviceInfo(MainForm.configs.ioDevices[3]);
                txtIODevice5.Text = GetIODeviceInfo(MainForm.configs.ioDevices[4]);
                txtIODevice6.Text = GetIODeviceInfo(MainForm.configs.ioDevices[5]);
                txtIODevice7.Text = GetIODeviceInfo(MainForm.configs.ioDevices[6]);
                txtIODevice8.Text = GetIODeviceInfo(MainForm.configs.ioDevices[7]);
                txtIODevice9.Text = GetIODeviceInfo(MainForm.configs.ioDevices[8]);
                txtIODevice10.Text = GetIODeviceInfo(MainForm.configs.ioDevices[9]);

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        #region get camera info
        private string GetCameraInfo(Camera camera)
        {
            string videoSource = "";

            if (camera != null)
            {
                if (camera.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (camera.VideoSource == videoDevices[i].MonikerString)
                        {
                            videoSource = videoDevices[i].Name;
                            if (camera.Chanel > 0)
                                videoSource += " # " + camera.Chanel;
                            break;
                        }
                    }
                }
                else
                {
                    videoSource = camera.VideoSource;
                }

                videoSource += " - [ " + camera.CameraType.ToString() + " ]";
            }

            return videoSource;
        }
        #endregion

        #region get IODevice info
        private string GetIODeviceInfo(IODeviceSource ioDevice)
        {
            string videoSource = "";

            if (ioDevice != null)
            {
                videoSource = ioDevice.DeviceModel + "-" + ioDevice.ComPort + ":" + ioDevice.BaudRate;
            }

            return videoSource;
        }
        #endregion

        #region close
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region save camera setting
        private void btnSaveLane_Click(object sender, EventArgs e)
        {
            MainForm.configs.ioDevices[0].Enable = chkIODevice1.Checked;
            MainForm.configs.ioDevices[1].Enable = chkIODevice2.Checked;
            MainForm.configs.ioDevices[2].Enable = chkIODevice3.Checked;
            MainForm.configs.ioDevices[3].Enable = chkIODevice4.Checked;
            MainForm.configs.ioDevices[4].Enable = chkIODevice5.Checked;
            MainForm.configs.ioDevices[5].Enable = chkIODevice6.Checked;
            MainForm.configs.ioDevices[6].Enable = chkIODevice7.Checked;
            MainForm.configs.ioDevices[7].Enable = chkIODevice8.Checked;
            MainForm.configs.ioDevices[8].Enable = chkIODevice9.Checked;
            MainForm.configs.ioDevices[9].Enable = chkIODevice10.Checked;

            MainForm.configs.cameras[0].Enable = chkCamera1.Checked;
            MainForm.configs.cameras[1].Enable = chkCamera2.Checked;
            MainForm.configs.cameras[2].Enable = chkCamera3.Checked;
            MainForm.configs.cameras[3].Enable = chkCamera4.Checked;
            MainForm.configs.cameras[4].Enable = chkCamera5.Checked;
            MainForm.configs.cameras[5].Enable = chkCamera6.Checked;
            MainForm.configs.cameras[6].Enable = chkCamera7.Checked;
            MainForm.configs.cameras[7].Enable = chkCamera8.Checked;
            MainForm.configs.cameras[8].Enable = chkCamera9.Checked;
            MainForm.configs.cameras[9].Enable = chkCamera10.Checked;

            // save
            MainForm.configs.SaveCameraConfigFile();          
            MainForm.configs.SaveAppSettingFile();

            MainForm.configs.UpdateCapNhapThongTin();

            //frmMessage frm = new frmMessage();
            //frm.Message = "Bạn cần khởi động lại máy tính";
            //frm.ShowDialog();
        }
        #endregion

        #region cam1
        private void chkCamera1_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void btnCamera1_ThietLap_Click(object sender, EventArgs e)
        {
            try
            {
                CameraForm form = new CameraForm();
                form.Camera = MainForm.configs.cameras[0];
                form.EnableEditCameraName = false;
                // set callback for camera name checking
                form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

                // show dialogs
                if (form.ShowDialog() == DialogResult.OK)
                {
                    MainForm.configs.SaveCameraConfigFile();
                    txtCamera1.Text = GetCameraInfo(MainForm.configs.cameras[0]);
                }
                MainForm.configs.LoadCameraConfigFile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }
        private void btnCamera1_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = MainForm.configs.cameras[0].Name;
            frm.CurrentCamera = MainForm.configs.cameras[0];
            frm.indexCam = 0;
            frm.EnablePlateLocationSetting = true;            
            frm.ShowDialog(this);
        }
        #endregion

        #region cam2
        private void chkCamera2_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void btnCamera2_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[1];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera2.Text = GetCameraInfo(MainForm.configs.cameras[1]);
            }
            MainForm.configs.LoadCameraConfigFile();
        }
        private void btnCamera2_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 2";
            frm.CurrentCamera = MainForm.configs.cameras[1];
            frm.indexCam = 1;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }
        #endregion

        #region cam3
        private void chkCamera3_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void btnCamera3_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[2];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera3.Text = GetCameraInfo(MainForm.configs.cameras[2]);
            }
            MainForm.configs.LoadCameraConfigFile();
        }
        private void btnCamera3_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 3";
            frm.CurrentCamera = MainForm.configs.cameras[2];
            frm.indexCam = 2;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }
        #endregion

        #region cam4
        private void chkCamera4_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void btnCamera4_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[3];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera4.Text = GetCameraInfo(MainForm.configs.cameras[3]);
            }
            MainForm.configs.LoadCameraConfigFile();
        }
        private void btnCamera4_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 4";
            frm.CurrentCamera = MainForm.configs.cameras[3];
            frm.indexCam = 3;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }
        #endregion

        #region cam5
        private void chkCamera5_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void btnCamera5_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[4];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera5.Text = GetCameraInfo(MainForm.configs.cameras[4]);
            }
            MainForm.configs.LoadCameraConfigFile();
        }
        private void btnCamera5_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 5";
            frm.CurrentCamera = MainForm.configs.cameras[4];
            frm.indexCam = 4;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }
        #endregion

        #region cam6
        private void chkCamera6_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void btnCamera6_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[5];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera6.Text = GetCameraInfo(MainForm.configs.cameras[5]);
            }
            MainForm.configs.LoadCameraConfigFile();
        }
        private void btnCamera6_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 6";
            frm.CurrentCamera = MainForm.configs.cameras[5];
            frm.indexCam = 5;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }
        #endregion

        #region cam7
        private void chkCamera7_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void btnCamera7_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[6];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera7.Text = GetCameraInfo(MainForm.configs.cameras[6]);
            }
            MainForm.configs.LoadCameraConfigFile();
        }
        private void btnCamera7_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 7";
            frm.CurrentCamera = MainForm.configs.cameras[6];
            frm.indexCam = 6;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }
        #endregion

        #region cam8
        private void chkCamera8_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void btnCamera8_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[7];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera8.Text = GetCameraInfo(MainForm.configs.cameras[7]);

            }
            MainForm.configs.LoadCameraConfigFile();
        }
        private void btnCamera8_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 8";
            frm.CurrentCamera = MainForm.configs.cameras[7];
            frm.indexCam = 7;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }
        #endregion

        #region check camera name
        private bool CheckCamera(Camera camera)
        {
            return true;
        }
        #endregion

        #region On "Apply" button in camera properties window
        private void editCamera_Apply(object sender, System.EventArgs e)
        {
            if (((PagedWizard)sender).SelectedPageIndex == 0)
            {

            }
        }
        #endregion
       
        private void btnIODevice1_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(0);
        }

        private void thietLapIODevice(int index)
        {
            try
            {
                frmIODevice frm = new frmIODevice();
                frm.IODeviceName = MainForm.configs.ioDevices[index].Name;
                frm.DeviceID = MainForm.configs.ioDevices[index].DeviceID;
                frm.IODeviceType = MainForm.configs.ioDevices[index].DeviceType;
                frm.IODeviceModel = MainForm.configs.ioDevices[index].DeviceModel;
                frm.CommType = (SilverSea.AccessControl.CommunicationType)MainForm.configs.ioDevices[index].CommType;
                frm.ComPort = MainForm.configs.ioDevices[index].ComPort;
                frm.BaudRate = MainForm.configs.ioDevices[index].BaudRate;
                frm.IONormalState = MainForm.configs.ioDevices[index].NormalState;
                frm.Description = MainForm.configs.ioDevices[index].Description;

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    MainForm.configs.ioDevices[index].Name = frm.IODeviceName;
                    MainForm.configs.ioDevices[index].DeviceID = frm.DeviceID;
                    MainForm.configs.ioDevices[index].DeviceType = frm.IODeviceType;
                    MainForm.configs.ioDevices[index].DeviceModel = frm.IODeviceModel;
                    MainForm.configs.ioDevices[index].CommType = (int)frm.CommType;
                    MainForm.configs.ioDevices[index].ComPort = frm.ComPort;
                    MainForm.configs.ioDevices[index].BaudRate = frm.BaudRate;
                    MainForm.configs.ioDevices[index].NormalState = frm.IONormalState;
                    MainForm.configs.ioDevices[index].Description = frm.Description;

                    MainForm.configs.SaveCameraConfigFile();

                    switch (index)
                    {
                        case 0:
                            txtIODevice1.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 1:
                            txtIODevice2.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 2:
                            txtIODevice3.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 3:
                            txtIODevice4.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 4:
                            txtIODevice5.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 5:
                            txtIODevice6.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 6:
                            txtIODevice7.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 7:
                            txtIODevice8.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 8:
                            txtIODevice9.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 9:
                            txtIODevice10.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnIODevice2_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(1);
        }

        private void btnIODevice3_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(2);
        }

        private void btnIODevice4_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(3);
        }

        private void btnIODevice5_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(4);
        }

        private void btnIODevice6_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(5);
        }

        private void btnIODevice7_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(6);
        }

        private void btnIODevice8_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(7);
        }

        private void btnIODevice1_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(0);
        }

        private void ioDevice_Setting(int index)
        {
            try
            {
                if (MainForm.configs.ioDevices[index].DeviceType == 2)
                {
                    int comPortID = 1;
                    if (int.TryParse(MainForm.configs.ioDevices[index].ComPort.Substring(3), out comPortID))
                    {
                        frmTestAdam40XX frm = new frmTestAdam40XX();
                        frm.DeviceModel = MainForm.configs.ioDevices[index].DeviceModel;
                        frm.DeviceID = MainForm.configs.ioDevices[index].DeviceID;
                        frm.ComPort = comPortID;
                        frm.ShowDialog();
                    }
                    else
                        MessageBox.Show(StaticPool.language != "en-US" ? "Vui lòng chọn cổng COM!" : "Please select COM PORT!", StaticPool.Information);
                }
                else if (MainForm.configs.ioDevices[index].DeviceType == 0)
                {
                    if (MainForm.configs.ioDevices[index].DeviceModel == "Adam6024")
                    {
                        frmTestAdam6024 frm = new frmTestAdam6024();
                        frm.IPAddress = MainForm.configs.ioDevices[index].ComPort;
                        frm.Port = MainForm.configs.ioDevices[index].BaudRate;
                        frm.DeviceModel = MainForm.configs.ioDevices[index].DeviceModel;
                        frm.ShowDialog();
                    }
                    else
                    {
                        frmTestAdam60xx frm = new frmTestAdam60xx();
                        frm.IPAddress = MainForm.configs.ioDevices[index].ComPort;
                        frm.Port = MainForm.configs.ioDevices[index].BaudRate;
                        frm.DeviceModel = MainForm.configs.ioDevices[index].DeviceModel;
                        frm.ShowDialog();
                    }
                }
                //else if (MainForm.configs.ioDevices[index].DeviceType == 3)
                //{
                //    OpenIngressusSDKDemo();
                //}
                //else if (MainForm.configs.ioDevices[index].DeviceType == 4)
                //{
                //    frmTestTSAIO frm = new frmTestTSAIO();
                //    frm.ComPort = MainForm.configs.ioDevices[index].ComPort;
                //    frm.ShowDialog();
                //}
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnIODevice2_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(1);

        }

        private void btnIODevice3_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(2);

        }

        private void btnIODevice4_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(3);

        }

        private void btnIODevice5_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(4);

        }

        private void btnIODevice6_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(5);

        }

        private void btnIODevice7_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(6);

        }

        private void btnIODevice8_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(7);
        }

        private void btnIODevice9_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(8);
        }

        private void btnIODevice10_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(9);
        }

        private void btnIODevice9_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(8);
        }

        private void btnIODevice10_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(9);

        }

        private void btnCamera9_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[8];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera9.Text = GetCameraInfo(MainForm.configs.cameras[8]);

            }
            MainForm.configs.LoadCameraConfigFile();
        }

        private void btnCamera10_ThietLap_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.cameras[9];
            form.EnableEditCameraName = false;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveCameraConfigFile();
                txtCamera10.Text = GetCameraInfo(MainForm.configs.cameras[9]);

            }
            MainForm.configs.LoadCameraConfigFile();
        }

        private void btnCamera9_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 9";
            frm.CurrentCamera = MainForm.configs.cameras[8];
            frm.indexCam = 8;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }

        private void btnCamera10_Setting_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 10";
            frm.CurrentCamera = MainForm.configs.cameras[9];
            frm.indexCam = 9;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog();
        }

    }
}