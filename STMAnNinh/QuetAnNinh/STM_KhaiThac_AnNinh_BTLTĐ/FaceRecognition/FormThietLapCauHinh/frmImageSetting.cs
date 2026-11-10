using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.Video.Tools;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmImageSetting : Form
    {
        private Camera currentCamera = null;
        public Camera CurrentCamera
        {
            get { return currentCamera; }
            set { currentCamera = value; }
        }

        public bool EnablePlateLocationSetting
        {
            set 
            {
                chkEnablePlateLocation.Visible = value;
                linkLabel1.Visible = value;
            }
        }

        public frmImageSetting()
        {
            InitializeComponent();

            string[] colorNames = System.Enum.GetNames(typeof(KnownColor));
            cbxFontColor.Items.AddRange(colorNames);



        }

        private void frmImageSetting_Load(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                currentCamera.Start();
                if (currentCamera.videoSourcePlayer != null)
                {
                    ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                    panel1.Controls.Add((Control)currentCamera.videoSourcePlayer);
                }

                grbCameraInfo.Visible = true;
                grbCameraInfo.Enabled = true;

                chkFlipX.Checked = currentCamera.FlipX;
                chkFlipY.Checked = currentCamera.FlipY;
                chkRotate.Checked = currentCamera.Rotare90;

                txtTextOverlay.Text = currentCamera.TextOverlay;
                cbxFontColor.Text = currentCamera.TextOverlayColor.Name;
                cbxTextOverlayLocation.SelectedIndex = (int)currentCamera.TextOverlayLocation;
                numOverlayFontSize.Value = currentCamera.TextOverlaySize;

                cbxDisplayRate.SelectedIndex = currentCamera.DisplayRate;

                chkEnablePlateLocation.Checked = currentCamera.DisplayMotionRegion;

                // camera param
                cbxShutterSpeed.SelectedIndex = 0;
                cbxIRMode.SelectedIndex = 0;
                cbxDayNightMode.SelectedIndex = 0;
                cbxDayLevel.SelectedIndex = 0;
                cbxNightLevel.SelectedIndex = 0;

                if (currentCamera.CameraType == CameraType.NetSurveillance)
                {
                    panelDmax.Dock = DockStyle.None;
                    panelDmax.SendToBack();
                    panelDmax.Visible = false;
                    panelNetSurveillance.Visible = true;
                    panelNetSurveillance.BringToFront();
                    panelNetSurveillance.Dock = DockStyle.Fill;

                    btnGetParam.Enabled = true;
                    btnSetParam.Enabled = true;
                }
                else if (currentCamera.CameraType == CameraType.Dmax)
                {
                    panelNetSurveillance.Dock = DockStyle.None;
                    panelNetSurveillance.SendToBack();
                    panelNetSurveillance.Visible = false;
                    panelDmax.Visible = true;
                    panelDmax.BringToFront();
                    panelDmax.Dock = DockStyle.Fill;

                    btnGetParam.Enabled = true;
                    btnSetParam.Enabled = false;
                }
                else
                {
                    panelNetSurveillance.Dock = DockStyle.None;
                    panelNetSurveillance.SendToBack();
                    panelNetSurveillance.Visible = false;
                    panelDmax.Visible = true;
                    panelDmax.BringToFront();
                    panelDmax.Dock = DockStyle.Fill;

                    panelDmax.Enabled = false;
                    btnGetParam.Enabled = btnSetParam.Enabled = false;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmImageSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (currentCamera != null)
            {
                panel1.Controls.Clear();
                currentCamera.SignalToStop();
                currentCamera.Stop();
            }
        }

        private void btnSaveLane_Click(object sender, EventArgs e)
        {
            if(currentCamera != null)
            {
                currentCamera.FlipX = chkFlipX.Checked;
                currentCamera.FlipY = chkFlipY.Checked;
                currentCamera.Rotare90 = chkRotate.Checked;
                currentCamera.TextOverlay = txtTextOverlay.Text;
                currentCamera.TextOverlayColor = Color.FromName(cbxFontColor.Text);
                currentCamera.TextOverlayLocation = (TextOverlayLocation)cbxTextOverlayLocation.SelectedIndex;
                currentCamera.TextOverlaySize = (int)numOverlayFontSize.Value;

                currentCamera.DisplayRate = cbxDisplayRate.SelectedIndex;

                MainForm.configs.SaveCameraConfigFile();
                MainForm.configs.LoadCameraConfigFile();

                btnSaveImageSetting.Enabled = false;
            }
        }

        private void chkFlipX_CheckedChanged(object sender, EventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void numOverlayFontSize_MouseDown(object sender, MouseEventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void cbxFontColor_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                e.DrawBackground();
                e.DrawFocusRectangle();
                return;
            }

            Color currentColor = Color.FromName(cbxFontColor.Items[e.Index].ToString());

            Rectangle colorSize = new Rectangle(2, e.Bounds.Top + 2, 20, e.Bounds.Height - 4);

            e.DrawBackground(); //Draw Item's Background
            e.DrawFocusRectangle(); //Draw Item's Focus Rectangle

            e.Graphics.FillRectangle(new SolidBrush(currentColor), colorSize);
            e.Graphics.DrawString(currentColor.Name, cbxFontColor.Font, Brushes.Black, 24, ((e.Bounds.Height - cbxFontColor.Font.Height) / 2) + e.Bounds.Top);
        }

        private void btnSetParam_Click(object sender, EventArgs e)
        {
            if (currentCamera.CameraType == CameraType.NetSurveillance)
            {
                if (currentCamera.SetCamParam(cbxShutterSpeed.SelectedIndex, cbxDayNightMode.SelectedIndex, cbxIRMode.SelectedIndex, cbxDayLevel.SelectedIndex, cbxNightLevel.SelectedIndex))
                {
                    MessageBox.Show("Set Camera params successfully!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (currentCamera.CameraType == CameraType.Dmax)
            {
                if (tabControl1.SelectedIndex == 0)
                {
                    if (cbxDmaxBrightness.Text != "" && cbxDmaxContrast.Text != "" && cbxDmaxSaturation.Text != "" && cbxDmaxHue.Text != "" && cbxDmaxSharpness.Text != "")
                    {
                        currentCamera.SetImageBasicParam(cbxDmaxBrightness.SelectedIndex + 1, cbxDmaxContrast.SelectedIndex + 1, cbxDmaxSaturation.SelectedIndex + 1, cbxDmaxHue.SelectedIndex + 1, cbxDmaxSharpness.SelectedIndex + 1);
                    }
                }
                else if (tabControl1.SelectedIndex == 1)
                {
                    currentCamera.SetImageAEParam(cbxDmaxExposureMode.Text, "frame", Convert.ToInt32(cbxDmaxShutter.Text.Substring(2)), Convert.ToDouble(cbxDmaxGain.Text), Convert.ToInt32(cbxDmaxMinShutter.Text.Substring(2)), Convert.ToInt32(cbxDmaxMaxShutter.Text.Substring(2)), Convert.ToDouble(cbxDmaxMinGain.Text), Convert.ToDouble(cbxDmaxMaxGain.Text));
                }
                else if (tabControl1.SelectedIndex == 2)
                {
                    currentCamera.SetImageWDR(cbxDmaxWDRMode.Text, cbxDmaxWDRLevel.SelectedIndex + 1);
                }
                else
                {
                    currentCamera.EnableAUXControl = true;
                    currentCamera.AUXControl(cbxDmaxDigitalOutput.Text);
                }
            }
        }

        private void btnGetParam_Click(object sender, EventArgs e)
        {
            if (currentCamera.CameraType == CameraType.Dmax)
            {
                if (tabControl1.SelectedIndex == 0)
                {
                    int brightness = 9;
                    int contrast = 9;
                    int saturation = 9;
                    int hue = 4;
                    int shapness = 5;
                    if (currentCamera.GetImageParam(ref brightness, ref contrast, ref saturation, ref hue, ref shapness))
                    {
                        cbxDmaxBrightness.SelectedIndex = brightness - 1;
                        cbxDmaxContrast.SelectedIndex = contrast - 1;
                        cbxDmaxSaturation.SelectedIndex = saturation - 1;
                        cbxDmaxHue.SelectedIndex = hue - 1;
                        cbxDmaxSharpness.SelectedIndex = shapness - 1;

                        if (cbxDmaxBrightness.Text != "" && cbxDmaxContrast.Text != "" && cbxDmaxSaturation.Text != "" && cbxDmaxHue.Text != "" && cbxDmaxSharpness.Text != "")
                        {
                            btnSetParam.Enabled = true;
                        }
                        else
                        {
                            btnSetParam.Enabled = false;
                        }
                    }
                }
                else if (tabControl1.SelectedIndex == 1)
                {
                    string exposure_mode = "";
                    string exposure_priority = "frame";
                    int exposure_shutter = 500;
                    double exposure_gain = 36.0;
                    int exposure_min_shutter = 10000;
                    int exposure_max_shutter = 25;
                    double exposure_min_gain = 0.6;
                    double exposure_max_gain = 46.2;

                    if(currentCamera.GetImageAEParam(ref exposure_mode, ref exposure_priority, ref exposure_shutter, ref exposure_gain, ref exposure_min_shutter, ref exposure_max_shutter, ref exposure_min_gain, ref exposure_max_gain))
                    {
                        cbxDmaxExposureMode.Text = exposure_mode;
                        cbxDmaxShutter.Text = "1/" + exposure_shutter;
                        cbxDmaxMinShutter.Text = "1/" + exposure_min_shutter;
                        cbxDmaxMaxShutter.Text = "1/" + exposure_max_shutter;
                        cbxDmaxGain.Text = exposure_gain.ToString("F1");
                        cbxDmaxMinGain.Text = exposure_min_gain.ToString("F1");
                        cbxDmaxMaxGain.Text = exposure_max_gain.ToString("F1");

                        cbxDmaxExposureMode_SelectedIndexChanged(null, null);

                        btnSetParam.Enabled = cbxDmaxExposureMode.Text != "" && cbxDmaxShutter.Text != "" && cbxDmaxMinShutter.Text != "" && cbxDmaxMaxShutter.Text != "" && cbxDmaxGain.Text != "" && cbxDmaxMinGain.Text != "" && cbxDmaxMaxGain.Text != "";
                    }
                }
                else if (tabControl1.SelectedIndex == 2)
                {
                    string wdr_mode = "";
                    int wdr_level = 4;
                    if (currentCamera.GetImageWDR(ref wdr_mode, ref wdr_level))
                    {
                        cbxDmaxWDRMode.Text = wdr_mode;
                        cbxDmaxWDRLevel.SelectedIndex = wdr_level - 1;

                        btnSetParam.Enabled = cbxDmaxWDRMode.Text != "" && cbxDmaxWDRLevel.Text != "";
                    }
                }
                else
                {
                    string state = "";
                    if(currentCamera.GetDigitalOutputState(ref state))
                    {
                        cbxDmaxDigitalOutput.Text = state;

                        btnSetParam.Enabled = cbxDmaxDigitalOutput.Text != "";
                    }
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSetParam.Enabled = false;
        }

        private void cbxDmaxExposureMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxDmaxExposureMode.Text == "auto")
            {
                cbxDmaxShutter.Enabled = false;
                cbxDmaxMinShutter.Enabled = true;
                cbxDmaxMaxShutter.Enabled = true;
                cbxDmaxGain.Enabled = false;
                cbxDmaxMinGain.Enabled = true;
                cbxDmaxMaxGain.Enabled = true;
            }
            else
            {
                cbxDmaxShutter.Enabled = true;
                cbxDmaxMinShutter.Enabled = false;
                cbxDmaxMaxShutter.Enabled = false;
                cbxDmaxGain.Enabled = true;
                cbxDmaxMinGain.Enabled = false;
                cbxDmaxMaxGain.Enabled = false;
            }
        }

        private void chkEnablePlateLocation_CheckedChanged(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                linkLabel1.Enabled = chkEnablePlateLocation.Checked;
                currentCamera.DisplayMotionRegion = chkEnablePlateLocation.Checked;
                MainForm.configs.SaveCameraConfigFile();
                //MainForm.configs.LoadLaneConfigFile();
            }
        }

        private void btnPlateLocationDefine_Click(object sender, EventArgs e)
        {
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (currentCamera != null)
            {
                Bitmap currentVideoFrame = currentCamera.GetCurrentVideoFrame();
                if (currentCamera.Description != "" && currentCamera.Description.Contains("http"))
                    currentVideoFrame = MainForm.configs.DownloadImage(currentCamera.Description, currentCamera.Login, currentCamera.Password);
                
                if (currentVideoFrame != null)
                {
                    MotionRegionsForm form = new MotionRegionsForm();
                    form.VideoFrame = currentVideoFrame;
                    form.MotionRectangles = currentCamera.GetMotionRectangles();

                    // show the dialog
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        Rectangle[] rects = form.MotionRectangles;

                        if (rects.Length == 0)
                            rects = null;

                        currentCamera.MotionRegions = currentCamera.GetMotionRegions(rects);

                        MainForm.configs.SaveCameraConfigFile();
                        //MainForm.configs.LoadLaneConfigFile();
                    }
                }
            }
        }
    }
}
