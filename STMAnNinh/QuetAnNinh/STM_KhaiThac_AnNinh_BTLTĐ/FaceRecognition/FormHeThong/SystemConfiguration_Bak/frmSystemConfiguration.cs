using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AForge.Video.DirectShow;
using SilverSea.Video.Tools;

namespace SPM
{
    public partial class frmSystemConfiguration : Form
    {
        // video capture device collection
        private FilterInfoCollection videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

        #region Variable Log

        bool isChangeGiaoDien = false;
        // Lane1
        bool isChangeDirection1 = false;
        bool isConfigCameraToanCanh_VAO_Lane1 = false;
        bool isConfigCameraBienSo1_VAO_Lane1 = false;
        bool isConfigCameraBienSo2_VAO_Lane1 = false;
        bool isConfigCameraToanCanh_RA_Lane1 = false;
        bool isConfigCameraBienSo1_RA_Lane1 = false;
        bool isConfigCameraBienSo2_RA_Lane1 = false;
        //bool isConfigReader1 = false;
        // Lane2
        bool isChangeDirection2 = false;
        bool isConfigCameraToanCanh_VAO_Lane2 = false;
        bool isConfigCameraBienSo1_VAO_Lane2 = false;
        bool isConfigCameraBienSo2_VAO_Lane2 = false;
        bool isConfigCameraToanCanh_RA_Lane2 = false;
        bool isConfigCameraBienSo1_RA_Lane2 = false;
        bool isConfigCameraBienSo2_RA_Lane2 = false;
        //bool isConfigReader2 = false;
        #endregion

        // constructor
        public frmSystemConfiguration()
        {
            InitializeComponent();
        }

        // load
        Permission permission = MainForm.configs.permissions.GetPermission(MainForm.configs.currentUser.ID, (int)FunctionType.SystemConfiguration);
        private void frmSystemConfiguration_Load(object sender, EventArgs e)
        {
            btnSaveLane.Enabled = permission.Updates;
            
            if (MainForm.configs.LaneDisplay == "Lane1")
            {
                cbxSelectLane.SelectedIndex = 0;
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = false;
            }
            else if (MainForm.configs.LaneDisplay == "Lane1_1")
            {
                cbxSelectLane.SelectedIndex = 1;
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = false;
            }
            else if (MainForm.configs.LaneDisplay == "Lane2")
            {
                cbxSelectLane.SelectedIndex = 2;
                gbxLane1.Enabled = false;
                gbxLane2.Enabled = true;
            }
            else if (MainForm.configs.LaneDisplay == "Lane2_1")
            {
                cbxSelectLane.SelectedIndex = 3;
                gbxLane1.Enabled = false;
                gbxLane2.Enabled = true;
            }
            else if (MainForm.configs.LaneDisplay == "Both")
            {
                cbxSelectLane.SelectedIndex = 4;
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = true;
            }
            else if (MainForm.configs.LaneDisplay == "Both1")
            {
                cbxSelectLane.SelectedIndex = 5;
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = true;
            }
            else if (MainForm.configs.LaneDisplay == "Both2")
            {
                cbxSelectLane.SelectedIndex = 6;
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = true;
            }
            else if (MainForm.configs.LaneDisplay == "Lane1_2")
            {
                cbxSelectLane.SelectedIndex = 7;
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = false;
                lblLPRCamera1_IN_1.Enabled = lblLPRCamera1_OUT_1.Enabled = true;
                txtLPRCamera1_IN_1.Enabled = txtLPRCamera1_OUT_1.Enabled = true;
                btnLPRCameraSetting1_IN_1.Enabled = btnLPRCameraImageSetting1_IN_1.Enabled = btnLPRCameraSetting1_OUT_1.Enabled = btnLPRCameraImageSetting1_OUT_1.Enabled = true;
            }
            else if (MainForm.configs.LaneDisplay == "Lane2_2")
            {
                cbxSelectLane.SelectedIndex = 8;
                gbxLane1.Enabled = false;
                gbxLane2.Enabled = true;
                lblLPRCamera2_IN_1.Enabled = lblLPRCamera2_OUT_1.Enabled = true;
                txtLPRCamera2_IN_1.Enabled = txtLPRCamera2_OUT_1.Enabled = true;
                btnLPRCameraSetting2_IN_1.Enabled = btnLPRCameraImageSetting2_IN_1.Enabled = btnLPRCameraSetting2_OUT_1.Enabled = btnLPRCameraImageSetting2_OUT_1.Enabled = true;
            }

            else if (MainForm.configs.LaneDisplay == "Manager")
            {
                cbxSelectLane.SelectedIndex = 9;
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = true; 
            }

            else
            {
                cbxSelectLane.Enabled = false;
                gbxLane1.Enabled = false;
                gbxLane2.Enabled = false;
            }

            #region lane 1 info
            // lane 1 direction
            cbxLaneDirection1.SelectedIndex = (int)MainForm.configs.lane1.Direction;
            numLaneID1.Value = MainForm.configs.lane1.ID;
            #region Direction IN
            // lpr camera
            if (MainForm.configs.lprCamera1_IN.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.lprCamera1_IN.VideoSource)
                    {
                        txtLPRCamera1_IN.Text = videoDevices[i].Name;
                        if (MainForm.configs.lprCamera1_IN.Chanel > 0)
                            txtLPRCamera1_IN.Text += " # " + MainForm.configs.lprCamera1_IN.Chanel; 
                        break;
                    }
                }
            }
            else
                txtLPRCamera1_IN.Text = MainForm.configs.lprCamera1_IN.VideoSource;

            // lpr camera (1)
            if (MainForm.configs.lprCamera1_IN_1.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.lprCamera1_IN_1.VideoSource)
                    {
                        txtLPRCamera1_IN_1.Text = videoDevices[i].Name;
                        if (MainForm.configs.lprCamera1_IN_1.Chanel > 0)
                            txtLPRCamera1_IN_1.Text += " # " + MainForm.configs.lprCamera1_IN_1.Chanel;
                        break;
                    }
                }
            }
            else
                txtLPRCamera1_IN_1.Text = MainForm.configs.lprCamera1_IN_1.VideoSource;

            // owner camera
            if (MainForm.configs.ownerCamera1_IN.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.ownerCamera1_IN.VideoSource)
                    {
                        txtOwnerCamera1_IN.Text = videoDevices[i].Name;
                        if (MainForm.configs.ownerCamera1_IN.Chanel > 0)
                            txtOwnerCamera1_IN.Text += " # " + MainForm.configs.ownerCamera1_IN.Chanel;
                        break;
                    }
                }
            }
            else
                txtOwnerCamera1_IN.Text = MainForm.configs.ownerCamera1_IN.VideoSource;
            #endregion
            #region Direction OUT
            // lpr camera
            if (MainForm.configs.lprCamera1_OUT.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.lprCamera1_OUT.VideoSource)
                    {
                        txtLPRCamera1_OUT.Text = videoDevices[i].Name;
                        if (MainForm.configs.lprCamera1_OUT.Chanel > 0)
                            txtLPRCamera1_OUT.Text += " # " + MainForm.configs.lprCamera1_OUT.Chanel;
                        break;
                    }
                }
            }
            else
                txtLPRCamera1_OUT.Text = MainForm.configs.lprCamera1_OUT.VideoSource;

            // lpr camera (1)
            if (MainForm.configs.lprCamera1_OUT_1.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.lprCamera1_OUT_1.VideoSource)
                    {
                        txtLPRCamera1_OUT_1.Text = videoDevices[i].Name;
                        if (MainForm.configs.lprCamera1_OUT_1.Chanel > 0)
                            txtLPRCamera1_OUT_1.Text += " # " + MainForm.configs.lprCamera1_OUT_1.Chanel;
                        break;
                    }
                }
            }
            else
                txtLPRCamera1_OUT_1.Text = MainForm.configs.lprCamera1_OUT_1.VideoSource;

            // owner camera
            if (MainForm.configs.ownerCamera1_OUT.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.ownerCamera1_OUT.VideoSource)
                    {
                        txtOwnerCamera1_OUT.Text = videoDevices[i].Name;
                        if (MainForm.configs.ownerCamera1_OUT.Chanel > 0)
                            txtOwnerCamera1_OUT.Text += " # " + MainForm.configs.ownerCamera1_OUT.Chanel;
                        break;
                    }
                }
            }
            else
                txtOwnerCamera1_OUT.Text = MainForm.configs.ownerCamera1_OUT.VideoSource;
            #endregion
            // card reader
            txtReader1.Text = MainForm.configs.reader1.ReaderType.ToString() + "-" + MainForm.configs.reader1.DeviceID;
            #endregion

            #region lane 2 info
            // direction
            cbxLaneDirection2.SelectedIndex = (int)MainForm.configs.lane2.Direction;
            numLaneID2.Value = MainForm.configs.lane2.ID;
            #region Direction IN
            // lpr camera 2
            if (MainForm.configs.lprCamera2_IN.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.lprCamera2_IN.VideoSource)
                    {
                        txtLPRCamera2_IN.Text = videoDevices[i].Name;
                        if (MainForm.configs.lprCamera2_IN.Chanel > 0)
                            txtLPRCamera2_IN.Text += " # " + MainForm.configs.lprCamera2_IN.Chanel; 
                        break;
                    }
                }
            }
            else
                txtLPRCamera2_IN.Text = MainForm.configs.lprCamera2_IN.VideoSource;

            // lpr camera 2 (1)
            if (MainForm.configs.lprCamera2_IN_1.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.lprCamera2_IN_1.VideoSource)
                    {
                        txtLPRCamera2_IN_1.Text = videoDevices[i].Name;
                        if (MainForm.configs.lprCamera2_IN_1.Chanel > 0)
                            txtLPRCamera2_IN_1.Text += " # " + MainForm.configs.lprCamera2_IN_1.Chanel;
                        break;
                    }
                }
            }
            else
                txtLPRCamera2_IN_1.Text = MainForm.configs.lprCamera2_IN_1.VideoSource;

            // Owner camera 2

            if (MainForm.configs.ownerCamera2_IN.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.ownerCamera2_IN.VideoSource)
                    {
                        txtOwnerCamera2_IN.Text = videoDevices[i].Name;
                        if (MainForm.configs.ownerCamera2_IN.Chanel > 0)
                            txtOwnerCamera2_IN.Text += " # " + MainForm.configs.ownerCamera2_IN.Chanel;
                        break;
                    }
                }
            }
            else
                txtOwnerCamera2_IN.Text = MainForm.configs.ownerCamera2_IN.VideoSource;
            #endregion
            #region Direction OUT
            // lpr camera 2
            if (MainForm.configs.lprCamera2_OUT.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.lprCamera2_OUT.VideoSource)
                    {
                        txtLPRCamera2_OUT.Text = videoDevices[i].Name;
                        if (MainForm.configs.lprCamera2_OUT.Chanel > 0)
                            txtLPRCamera2_OUT.Text += " # " + MainForm.configs.lprCamera2_OUT.Chanel;
                        break;
                    }
                }
            }
            else
                txtLPRCamera2_OUT.Text = MainForm.configs.lprCamera2_OUT.VideoSource;

            // lpr camera 2 (1)
            if (MainForm.configs.lprCamera2_OUT_1.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.lprCamera2_OUT_1.VideoSource)
                    {
                        txtLPRCamera2_OUT_1.Text = videoDevices[i].Name;
                        if (MainForm.configs.lprCamera2_OUT_1.Chanel > 0)
                            txtLPRCamera2_OUT_1.Text += " # " + MainForm.configs.lprCamera2_OUT_1.Chanel;
                        break;
                    }
                }
            }
            else
                txtLPRCamera2_OUT_1.Text = MainForm.configs.lprCamera2_OUT_1.VideoSource;

            // Owner Camera 2

            if (MainForm.configs.ownerCamera2_OUT.CameraType == CameraType.VideoCaptureDevice)
            {
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    if (videoDevices[i].MonikerString == MainForm.configs.ownerCamera2_OUT.VideoSource)
                    {
                        txtOwnerCamera2_OUT.Text = videoDevices[i].Name;
                        if (MainForm.configs.ownerCamera2_OUT.Chanel > 0)
                            txtOwnerCamera2_OUT.Text += " # " + MainForm.configs.ownerCamera2_OUT.Chanel;
                        break;
                    }
                }
            }
            else
                txtOwnerCamera2_OUT.Text = MainForm.configs.ownerCamera2_OUT.VideoSource;
            #endregion
            // card reader
            txtReader2.Text = MainForm.configs.reader2.ReaderType.ToString() + "-" + MainForm.configs.reader2.DeviceID;
            #endregion
        }

        private void btnSaveLane_Click(object sender, EventArgs e)
        {
            string oldLaneDisplay = MainForm.configs.LaneDisplay;
            if (cbxSelectLane.SelectedIndex == 0)
            {
                MainForm.configs.LaneDisplay = "Lane1"; // chỉ sử dụng làn 1
            }
            else if (cbxSelectLane.SelectedIndex == 1)
            {
                MainForm.configs.LaneDisplay = "Lane1_1"; // chỉ sử dụng làn 1, không sử dụng camera toàn cảnh
            }
            else if (cbxSelectLane.SelectedIndex == 2)
            {
                MainForm.configs.LaneDisplay = "Lane2"; // chỉ sử dụng làn 2
            }
            else if (cbxSelectLane.SelectedIndex == 3)
            {
                MainForm.configs.LaneDisplay = "Lane2_1"; // chỉ sử dụng làn 2, không sử dụng camera toàn cảnh
            }
            else if (cbxSelectLane.SelectedIndex == 4)
            {
                MainForm.configs.LaneDisplay = "Both"; // sử dụng cả hai làn, hiển thị trên 2 màn hình
            }
            else if (cbxSelectLane.SelectedIndex == 5)
            {
                MainForm.configs.LaneDisplay = "Both1"; // sử dụng 2 làn trên 1 màn hình
            }
            else if (cbxSelectLane.SelectedIndex == 6)
            {
                MainForm.configs.LaneDisplay = "Both2"; // sử dụng 2 làn trên 1 màn hình, không sử dụng camera toàn cảnh
            }
            else if (cbxSelectLane.SelectedIndex == 7)
            {
                MainForm.configs.LaneDisplay = "Lane1_2"; // chỉ sử dụng làn 1, sử dụng 2 camera biển số, 1 camera toàn cảnh
            }
            else if (cbxSelectLane.SelectedIndex == 8)
            {
                MainForm.configs.LaneDisplay = "Lane2_2"; // chỉ sử dụng làn 2, sử dụng 2 camera biển số, 1 camera toàn cảnh
            }
            else
            {
                MainForm.configs.LaneDisplay = "Manager";
            }

            //Log
            if (MainForm.configs.LaneDisplay != oldLaneDisplay) isChangeGiaoDien = true;
            if (MainForm.configs.lane1.Direction != LaneDirectionTypes.GetType(cbxLaneDirection1.SelectedIndex)) isChangeDirection1 = true;
            if (MainForm.configs.lane2.Direction != LaneDirectionTypes.GetType(cbxLaneDirection2.SelectedIndex)) isChangeDirection2 = true;

            MainForm.configs.lane1.Direction = LaneDirectionTypes.GetType(cbxLaneDirection1.SelectedIndex);
            MainForm.configs.lane1.ID = (int)numLaneID1.Value;
            MainForm.configs.lane2.Direction = LaneDirectionTypes.GetType(cbxLaneDirection2.SelectedIndex);
            MainForm.configs.lane2.ID = (int)numLaneID2.Value;
            MainForm.configs.SaveLaneConfigFile();
            
            MainForm.configs.SaveAppSettingFile();
            //btnSaveLane.Enabled = false;

            #region LogEvent

            if (isChangeGiaoDien) MainForm.configs.LogEvent_ConfigLane("Thay doi giao dien");

            if (isChangeDirection1) MainForm.configs.LogEvent_ConfigLane("Đảo chiều làn 1");
            if (isConfigCameraToanCanh_VAO_Lane1) MainForm.configs.LogEvent_ConfigCamera("1", "VAO", "Toan Canh", txtOwnerCamera1_IN.Text);
            if (isConfigCameraBienSo1_VAO_Lane1) MainForm.configs.LogEvent_ConfigCamera("1", "VAO", "Bien so 1", txtLPRCamera1_IN.Text);
            if (isConfigCameraBienSo2_VAO_Lane1) MainForm.configs.LogEvent_ConfigCamera("1", "VAO", "Bien so 2", txtLPRCamera1_IN_1.Text);
            if (isConfigCameraToanCanh_RA_Lane1) MainForm.configs.LogEvent_ConfigCamera("1", "RA", "Toan Canh", txtOwnerCamera1_OUT.Text);
            if (isConfigCameraBienSo1_RA_Lane1) MainForm.configs.LogEvent_ConfigCamera("1", "RA", "Bien so 1", txtLPRCamera1_OUT.Text);
            if (isConfigCameraBienSo2_RA_Lane1) MainForm.configs.LogEvent_ConfigCamera("1", "RA", "Bien so 2", txtLPRCamera1_OUT_1.Text);

            if (isChangeDirection2) MainForm.configs.LogEvent_ConfigLane("Đảo chiều làn 2");
            if (isConfigCameraToanCanh_VAO_Lane2) MainForm.configs.LogEvent_ConfigCamera("2", "VAO", "Toan Canh", txtOwnerCamera2_IN.Text);
            if (isConfigCameraBienSo1_VAO_Lane2) MainForm.configs.LogEvent_ConfigCamera("2", "VAO", "Bien so 1", txtLPRCamera2_IN.Text);
            if (isConfigCameraBienSo2_VAO_Lane2) MainForm.configs.LogEvent_ConfigCamera("2", "VAO", "Bien so 2", txtLPRCamera2_IN_1.Text);
            if (isConfigCameraToanCanh_RA_Lane2) MainForm.configs.LogEvent_ConfigCamera("2", "RA", "Toan Canh", txtOwnerCamera2_OUT.Text);
            if (isConfigCameraBienSo1_RA_Lane2) MainForm.configs.LogEvent_ConfigCamera("2", "RA", "Bien so 1", txtLPRCamera2_OUT.Text);
            if (isConfigCameraBienSo2_RA_Lane2) MainForm.configs.LogEvent_ConfigCamera("2", "RA", "Bien so 2", txtLPRCamera2_OUT_1.Text);

            #endregion
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region Lane1

        #region Direction IN
        // lpr camera 1 IN setting
        private void btnLPRCameraSetting1_IN_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.lprCamera1_IN;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.lprCamera1_IN.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.lprCamera1_IN.VideoSource)
                        {
                            txtLPRCamera1_IN.Text = videoDevices[i].Name;
                            if (MainForm.configs.lprCamera1_IN.Chanel > 0)
                                txtLPRCamera1_IN.Text += " # " + MainForm.configs.lprCamera1_IN.Chanel; 
                            break;
                        }
                    }
                }
                else
                    txtLPRCamera1_IN.Text = MainForm.configs.lprCamera1_IN.VideoSource;

                //Log
                isConfigCameraBienSo1_VAO_Lane1 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }

        // Camera chup anh bien so 2 - Lan 1
        private void btnLPRCameraSetting1_IN_1_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.lprCamera1_IN_1;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.lprCamera1_IN_1.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.lprCamera1_IN_1.VideoSource)
                        {
                            txtLPRCamera1_IN_1.Text = videoDevices[i].Name;
                            if (MainForm.configs.lprCamera1_IN_1.Chanel > 0)
                                txtLPRCamera1_IN_1.Text += " # " + MainForm.configs.lprCamera1_IN_1.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtLPRCamera1_IN_1.Text = MainForm.configs.lprCamera1_IN_1.VideoSource;
                
                //Log
                isConfigCameraBienSo2_VAO_Lane1 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }

        // owner camera 1 IN
        private void btnOwnerCameraSetting1_IN_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.ownerCamera1_IN;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.ownerCamera1_IN.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.ownerCamera1_IN.VideoSource)
                        {
                            txtOwnerCamera1_IN.Text = videoDevices[i].Name;
                            if (MainForm.configs.ownerCamera1_IN.Chanel > 0)
                                txtOwnerCamera1_IN.Text += " # " + MainForm.configs.ownerCamera1_IN.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtOwnerCamera1_IN.Text = MainForm.configs.ownerCamera1_IN.VideoSource;

                //Log
                isConfigCameraToanCanh_VAO_Lane1 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }
        #endregion
        #region Direction OUT
        // lpr camera 1 OUT setting
        private void btnLPRCameraSetting1_OUT_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.lprCamera1_OUT;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.lprCamera1_OUT.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.lprCamera1_OUT.VideoSource)
                        {
                            txtLPRCamera1_OUT.Text = videoDevices[i].Name;
                            if (MainForm.configs.lprCamera1_OUT.Chanel > 0)
                                txtLPRCamera1_OUT.Text += " # " + MainForm.configs.lprCamera1_OUT.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtLPRCamera1_OUT.Text = MainForm.configs.lprCamera1_OUT.VideoSource;

                //Log
                isConfigCameraBienSo1_RA_Lane1 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }

        // Camera chup anh bien so 2 - lan 1
        private void btnLPRCameraSetting1_OUT_1_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.lprCamera1_OUT_1;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.lprCamera1_OUT_1.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.lprCamera1_OUT_1.VideoSource)
                        {
                            txtLPRCamera1_OUT_1.Text = videoDevices[i].Name;
                            if (MainForm.configs.lprCamera1_OUT_1.Chanel > 0)
                                txtLPRCamera1_OUT_1.Text += " # " + MainForm.configs.lprCamera1_OUT_1.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtLPRCamera1_OUT_1.Text = MainForm.configs.lprCamera1_OUT_1.VideoSource;

                //Log
                isConfigCameraBienSo2_RA_Lane1 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }

        // owner camera 1 IN
        private void btnOwnerCameraSetting1_OUT_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.ownerCamera1_OUT;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.ownerCamera1_OUT.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.ownerCamera1_OUT.VideoSource)
                        {
                            txtOwnerCamera1_OUT.Text = videoDevices[i].Name;
                            if (MainForm.configs.ownerCamera1_OUT.Chanel > 0)
                                txtOwnerCamera1_OUT.Text += " # " + MainForm.configs.ownerCamera1_OUT.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtOwnerCamera1_OUT.Text = MainForm.configs.ownerCamera1_OUT.VideoSource;

                // Log
                isConfigCameraToanCanh_RA_Lane1 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }
        #endregion
        // reader 1
        private void btnReaderSetting1_Click(object sender, EventArgs e)
        {
            frmReader frm = new frmReader();
            frm.ReaderName = MainForm.configs.reader1.Name;
            frm.DeviceID = MainForm.configs.reader1.DeviceID;
            frm.ReaderType = MainForm.configs.reader1.ReaderType;
            frm.CommType = MainForm.configs.reader1.CommType;
            frm.ComPort = MainForm.configs.reader1.ComPort;
            frm.BaudRate = MainForm.configs.reader1.BaudRate;
            frm.Description = MainForm.configs.reader1.Description;
            frm.CardFormat = MainForm.configs.reader1.CardFormat;

            if (frm.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.reader1.Name = frm.ReaderName;
                MainForm.configs.reader1.DeviceID = frm.DeviceID;
                MainForm.configs.reader1.ReaderType = frm.ReaderType;
                MainForm.configs.reader1.CommType = frm.CommType;
                MainForm.configs.reader1.ComPort = frm.ComPort;
                MainForm.configs.reader1.BaudRate = frm.BaudRate;
                MainForm.configs.reader1.Description = frm.Description;
                MainForm.configs.reader1.CardFormat = frm.CardFormat;

                MainForm.configs.SaveLaneConfigFile();
                txtReader1.Text = MainForm.configs.reader1.ReaderType.ToString() + "-" + MainForm.configs.reader1.DeviceID;

                //Log
                MainForm.configs.LogEvent_ConfigReader1(txtReader1.Text);
            }
        }
        #endregion

        #region Lane2
        #region Direction IN
        // lpr camera 2 IN setting
        private void btnLPRCameraSetting2_IN_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.lprCamera2_IN;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.lprCamera2_IN.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.lprCamera2_IN.VideoSource)
                        {
                            txtLPRCamera2_IN.Text = videoDevices[i].Name;
                            if (MainForm.configs.lprCamera2_IN.Chanel > 0)
                                txtLPRCamera2_IN.Text += " # " + MainForm.configs.lprCamera2_IN.Chanel; 
                            break;
                        }
                    }
                }
                else
                    txtLPRCamera2_IN.Text = MainForm.configs.lprCamera2_IN.VideoSource;
                
            //Log
                isConfigCameraBienSo1_VAO_Lane2 = true;

            }
            MainForm.configs.LoadLaneConfigFile();
        }

        // camera 2 chup anh bien so - Lan 2
        private void btnLPRCameraSetting2_IN_1_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.lprCamera2_IN_1;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.lprCamera2_IN_1.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.lprCamera2_IN_1.VideoSource)
                        {
                            txtLPRCamera2_IN_1.Text = videoDevices[i].Name;
                            if (MainForm.configs.lprCamera2_IN_1.Chanel > 0)
                                txtLPRCamera2_IN_1.Text += " # " + MainForm.configs.lprCamera2_IN_1.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtLPRCamera2_IN_1.Text = MainForm.configs.lprCamera2_IN_1.VideoSource;

                //Log
                isConfigCameraBienSo2_VAO_Lane2 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }

        // owner camera 2 IN setting
        private void btnOwnerCameraSetting2_IN_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.ownerCamera2_IN;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.ownerCamera2_IN.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.ownerCamera2_IN.VideoSource)
                        {
                            txtOwnerCamera2_IN.Text = videoDevices[i].Name;
                            if (MainForm.configs.ownerCamera2_IN.Chanel > 0)
                                txtOwnerCamera2_IN.Text += " # " + MainForm.configs.ownerCamera2_IN.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtOwnerCamera2_IN.Text = MainForm.configs.ownerCamera2_IN.VideoSource;

                //Log
                isConfigCameraToanCanh_VAO_Lane2 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }
        #endregion
        #region Direction OUT
        // lpr camera 2 OUT setting
        private void btnLPRCameraSetting2_OUT_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.lprCamera2_OUT;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.lprCamera2_OUT.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.lprCamera2_OUT.VideoSource)
                        {
                            txtLPRCamera2_OUT.Text = videoDevices[i].Name;
                            if (MainForm.configs.lprCamera2_OUT.Chanel > 0)
                                txtLPRCamera2_OUT.Text += " # " + MainForm.configs.lprCamera2_OUT.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtLPRCamera2_OUT.Text = MainForm.configs.lprCamera2_OUT.VideoSource;

                //Log
                isConfigCameraBienSo1_RA_Lane2 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }

        // Camera 2 Chup anh bien so
        private void btnLPRCameraSetting2_OUT_1_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.lprCamera2_OUT_1;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.lprCamera2_OUT_1.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.lprCamera2_OUT_1.VideoSource)
                        {
                            txtLPRCamera2_OUT_1.Text = videoDevices[i].Name;
                            if (MainForm.configs.lprCamera2_OUT_1.Chanel > 0)
                                txtLPRCamera2_OUT_1.Text += " # " + MainForm.configs.lprCamera2_OUT_1.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtLPRCamera2_OUT_1.Text = MainForm.configs.lprCamera2_OUT_1.VideoSource;

                //Log
                isConfigCameraBienSo2_RA_Lane2 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }

        // owner camera 2 OUT setting
        private void btnOwnerCameraSetting2_OUT_Click(object sender, EventArgs e)
        {
            CameraForm form = new CameraForm();
            form.Camera = MainForm.configs.ownerCamera2_OUT;
            // set callback for camera name checking
            form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

            // show dialogs
            if (form.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.SaveLaneConfigFile();
                if (MainForm.configs.ownerCamera2_OUT.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].MonikerString == MainForm.configs.ownerCamera2_OUT.VideoSource)
                        {
                            txtOwnerCamera2_OUT.Text = videoDevices[i].Name;
                            if (MainForm.configs.ownerCamera2_OUT.Chanel > 0)
                                txtOwnerCamera2_OUT.Text += " # " + MainForm.configs.ownerCamera2_OUT.Chanel;
                            break;
                        }
                    }
                }
                else
                    txtOwnerCamera2_OUT.Text = MainForm.configs.ownerCamera2_OUT.VideoSource;

                //Log
                isConfigCameraToanCanh_RA_Lane2 = true;
            }
            MainForm.configs.LoadLaneConfigFile();
        }
        #endregion
        // reader 2 setting
        private void btnReaderSetting2_Click(object sender, EventArgs e)
        {
            frmReader frm = new frmReader();
            frm.ReaderName = MainForm.configs.reader2.Name;
            frm.DeviceID = MainForm.configs.reader2.DeviceID;
            frm.ReaderType = MainForm.configs.reader2.ReaderType;
            frm.CommType = MainForm.configs.reader2.CommType;
            frm.ComPort = MainForm.configs.reader2.ComPort;
            frm.BaudRate = MainForm.configs.reader2.BaudRate;
            frm.Description = MainForm.configs.reader2.Description;
            frm.CardFormat = MainForm.configs.reader2.CardFormat;

            if (frm.ShowDialog() == DialogResult.OK)
            {
                MainForm.configs.reader2.Name = frm.ReaderName;
                MainForm.configs.reader2.DeviceID = frm.DeviceID;
                MainForm.configs.reader2.ReaderType = frm.ReaderType;
                MainForm.configs.reader2.CommType = frm.CommType;
                MainForm.configs.reader2.ComPort = frm.ComPort;
                MainForm.configs.reader2.BaudRate = frm.BaudRate;
                MainForm.configs.reader2.Description = frm.Description;
                MainForm.configs.reader2.CardFormat = frm.CardFormat;
                MainForm.configs.SaveLaneConfigFile();
                txtReader2.Text = MainForm.configs.reader2.ReaderType.ToString() + "-" + MainForm.configs.reader2.DeviceID;

                //Log
                MainForm.configs.LogEvent_ConfigReader2(txtReader2.Text);
            }
        }

        #endregion

        // check camera name
        private bool CheckCamera(Camera camera)
        {
            return true;
        }

        // On "Apply" button in camera properties window
        private void editCamera_Apply(object sender, System.EventArgs e)
        {
            if (((PagedWizard)sender).SelectedPageIndex == 0)
            {

            }
        }

        private void cbxSelectLane_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxSelectLane.SelectedIndex == 0 || cbxSelectLane.SelectedIndex == 1)
            {
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = false;
                SetEnableControls(0, false);
                SetEnableControls(1, false);
            }
            else if (cbxSelectLane.SelectedIndex ==  2 || cbxSelectLane.SelectedIndex == 3)
            {
                gbxLane1.Enabled = false;
                gbxLane2.Enabled = true;
                SetEnableControls(0, false);
                SetEnableControls(1, false);
            }
            else if (cbxSelectLane.SelectedIndex >= 4 && cbxSelectLane.SelectedIndex <= 6)
            {
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = true;
                SetEnableControls(0, false);
                SetEnableControls(1, false);
            }
            else if (cbxSelectLane.SelectedIndex == 7)
            {
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = false;
                SetEnableControls(0, true);
                SetEnableControls(1, false);
            }
            else if (cbxSelectLane.SelectedIndex == 8)
            {
                gbxLane1.Enabled = false;
                gbxLane2.Enabled = true;
                SetEnableControls(0, false);
                SetEnableControls(1, true);
            }
            else if (cbxSelectLane.SelectedIndex == 9)
            {
                gbxLane1.Enabled = true;
                gbxLane2.Enabled = true;
                SetEnableControls(0, false);
                SetEnableControls(1, false); 
            }
            else
            {
                gbxLane1.Enabled = false;
                gbxLane2.Enabled = false;
            }

            cbxLaneDirection1_SelectedIndexChanged(null, null);

            cbxLaneDirection2_SelectedIndexChanged(null, null);

        }

        #region Camera Image Setting

        private void btnLPRCameraImageSetting1_IN_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 1 nhận dạng biển số LÀN 1 / hướng VÀO";
            frm.CurrentCamera = MainForm.configs.lprCamera1_IN;
            frm.ShowDialog();
        }

        private void btnLPRCameraImageSetting1_IN_1_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 2 nhận dang biển số LÀN 1 / hướng VÀO";
            frm.CurrentCamera = MainForm.configs.lprCamera1_IN_1;
            frm.ShowDialog();
        }

        private void btnOwnerCameraImageSetting1_IN_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera chụp ảnh toàn cảnh LÀN 1 / hướng VÀO";
            frm.CurrentCamera = MainForm.configs.ownerCamera1_IN;
            frm.ShowDialog();
        }

        private void btnLPRCameraImageSetting1_OUT_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 1 nhận dang biển số LÀN 1 / hướng RA";
            frm.CurrentCamera = MainForm.configs.lprCamera1_OUT;
            frm.ShowDialog();
        }

        private void btnLPRCameraImageSetting1_OUT_1_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 2 nhận dang biển số LÀN 1 / hướng RA";
            frm.CurrentCamera = MainForm.configs.lprCamera1_OUT_1;
            frm.ShowDialog();
        }

        private void btnOwnerCameraImageSetting1_OUT_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera chụp ảnh toàn cảnh LÀN 1 / hướng RA";
            frm.CurrentCamera = MainForm.configs.ownerCamera1_OUT;
            frm.ShowDialog();
        }

        private void btnLPRCameraImageSetting2_IN_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 1 nhận dang biển số LÀN 2 / hướng VÀO";
            frm.CurrentCamera = MainForm.configs.lprCamera2_IN;
            frm.ShowDialog();
        }

        private void btnLPRCameraImageSetting2_IN_1_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 2 nhận dang biển số LÀN 2 / hướng VÀO";
            frm.CurrentCamera = MainForm.configs.lprCamera2_IN_1;
            frm.ShowDialog();
        }

        private void btnOwnerCameraImageSetting2_IN_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera chụp ảnh toàn cảnh LÀN 2 / hướng VÀO";
            frm.CurrentCamera = MainForm.configs.ownerCamera2_IN;
            frm.ShowDialog();
        }

        private void btnLPRCameraImageSetting2_OUT_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 1 nhận dang biển số LÀN 2 / hướng RA";
            frm.CurrentCamera = MainForm.configs.lprCamera2_OUT;
            frm.ShowDialog();
        }

        private void btnLPRCameraImageSetting2_OUT_1_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera 2 nhận dang biển số LÀN 2 / hướng RA";
            frm.CurrentCamera = MainForm.configs.lprCamera2_OUT_1;
            frm.ShowDialog();
        }

        private void btnOwnerCameraImageSetting2_OUT_Click(object sender, EventArgs e)
        {
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera chụp ảnh toàn cảnh LÀN 2 / hướng RA";
            frm.CurrentCamera = MainForm.configs.ownerCamera2_OUT;
            frm.ShowDialog();
        }
        #endregion

        private void cbxLaneDirection1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gbxLane1.Enabled)
            {
                if (cbxLaneDirection1.SelectedIndex == 0)
                {
                    groupBox1.BackColor = Color.Orange;
                    groupBox2.BackColor = SystemColors.Control;
                }
                else
                {
                    groupBox1.BackColor = SystemColors.Control;
                    groupBox2.BackColor = Color.Orange;
                }
            }
            else
            {
                groupBox1.BackColor = SystemColors.Control;
                groupBox2.BackColor = SystemColors.Control;
            }
        }

        private void cbxLaneDirection2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gbxLane2.Enabled)
            {
                if (cbxLaneDirection2.SelectedIndex == 0)
                {
                    groupBox3.BackColor = Color.Orange;
                    groupBox4.BackColor = SystemColors.Control;
                }
                else
                {
                    groupBox3.BackColor = SystemColors.Control;
                    groupBox4.BackColor = Color.Orange;
                }
            }
            else
            {
                groupBox3.BackColor = SystemColors.Control;
                groupBox4.BackColor = SystemColors.Control;
            }
        }

        private void SetEnableControls(int laneIndex, bool value)
        {
            if (laneIndex == 0) // Làn 1
            {
                lblLPRCamera1_IN_1.Enabled = lblLPRCamera1_OUT_1.Enabled = value;
                txtLPRCamera1_IN_1.Enabled = txtLPRCamera1_OUT_1.Enabled = value;
                btnLPRCameraSetting1_IN_1.Enabled = btnLPRCameraImageSetting1_IN_1.Enabled = value;
                btnLPRCameraSetting1_OUT_1.Enabled = btnLPRCameraImageSetting1_OUT_1.Enabled = value;
            }
            else
            {
                lblLPRCamera2_IN_1.Enabled = lblLPRCamera2_OUT_1.Enabled = value;
                txtLPRCamera2_IN_1.Enabled = txtLPRCamera2_OUT_1.Enabled = value;
                btnLPRCameraSetting2_IN_1.Enabled = btnLPRCameraImageSetting2_IN_1.Enabled = value;
                btnLPRCameraSetting2_OUT_1.Enabled = btnLPRCameraImageSetting2_OUT_1.Enabled = value;
            }

        }

    }
}