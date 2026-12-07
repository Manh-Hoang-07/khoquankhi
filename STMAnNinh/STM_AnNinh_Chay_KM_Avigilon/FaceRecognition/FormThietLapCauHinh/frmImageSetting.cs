using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Runtime.InteropServices;
using System.Threading;

namespace STM_AnNinh
{
    public partial class frmImageSetting : Form
    {
        public int indexCam = -1;
        private Camera currentCamera = null;
        public Camera CurrentCamera
        {
            get { return currentCamera; }
            set { currentCamera = value; }
        }

        private bool stopcameraOnClosing = true;
        private bool? fastRenderingCu;  // ô ở danh sách bật vẽ nhanh; form này hình lớn nên vẽ đủ chất lượng, đóng form thì trả lại
        public bool StopCameraOnClosing
        {
            set { stopcameraOnClosing = value; }
        }

        public bool EnablePlateLocationSetting
        {
            set 
            {
                //chkEnablePlateLocation.Visible = value;
                linkLabel1.Visible = value;
            }
        }

        public frmImageSetting()
        {
            InitializeComponent();


            string[] colorNames = System.Enum.GetNames(typeof(KnownColor));
            cbxFontColor.Items.AddRange(colorNames);

           
        }
        DiemGS diemGS_current = new DiemGS();
        HieuUngAI hieuUngAI_current = new HieuUngAI();
        private void frmImageSetting_Load(object sender, EventArgs e)
        {
            string loiCamera = null;
            try
            {
                tabControl1.TabPages.RemoveAt(2);

                if (currentCamera != null)
                {
                    cbxLuongVideo.SelectedIndex = 0;
                    cbxLuongVideo.Enabled = currentCamera.EnableDualStream;

                    //// start camera
                    //if (stopcameraOnClosing)
                    //    currentCamera.Start();
                    //if (currentCamera.videoSourcePlayer != null)
                    //{
                    //    ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                    //    panel1.Controls.Add((Control)currentCamera.videoSourcePlayer);
                    //}

                    if (MainForm.configs.dsNhom.Count > 0)
                    {
                        for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                        {
                            if (MainForm.configs.dsNhom[i] != "")
                                cbxNhom.Items.Add(MainForm.configs.dsNhom[i]);
                        }
                    }
                    cbxNhom.SelectedIndex = 0;

                    cbxDiaDiem.Items.Add(StaticPool.language != "en-US" ? "Chưa xác định" : "Unknown");
                    if (MainForm.configs.diemGSs.Count > 0)
                    {
                        for (int i = 0; i < MainForm.configs.diemGSs.Count; i++)
                        {
                            if (MainForm.configs.diemGSs[i].TenDiemGS != "")
                                cbxDiaDiem.Items.Add(MainForm.configs.diemGSs[i].TenDiemGS);
                        }
                    }
                    cbxDiaDiem.SelectedIndex = 0;

                    if (currentCamera.LaneLocation != "")
                    {
                        cbxDiaDiem.Text = currentCamera.LaneLocation;
                    }

                    txtViTriCamera.Text = cbxDiaDiem.Text;

                    diemGS_current = MainForm.configs.diemGSs.GetDiemGiamSatByTenDiemGS(currentCamera.LaneLocation);

                    if (diemGS_current != null)
                    {
                        txtKinhDo.Text = diemGS_current.KinhDo.ToString();
                        txtViDo.Text = diemGS_current.ViDo.ToString();
                    }    
                    else
                    {
                        txtKinhDo.Text = "0";
                        txtViDo.Text = "0";
                    }

                    grbCameraInfo.Visible = true;
                    grbCameraInfo.Enabled = true;

                    chkFlipX.Checked = currentCamera.FlipX;
                    chkFlipY.Checked = currentCamera.FlipY;
                    chkRotate.Checked = currentCamera.Rotare90;

                    txtTextOverlay.Text = currentCamera.TextOverlay;

                    cbxFontColor.Text = currentCamera.TextOverlayColor.Name;
                    cbxTextOverlayLocation.SelectedIndex = (int)currentCamera.TextOverlayLocation;
                    StaticPool.SetValue(numOverlayFontSize, currentCamera.TextOverlaySize);

                    // ID do DB tự cấp, chỉ để xem
                    numCamID.Maximum = int.MaxValue;
                    numCamID.Enabled = false;
                    StaticPool.SetValue(numCamID, currentCamera.ID);
                    StaticPool.SetValue(numGateID, currentCamera.GateID);
                    //numCamID.Value = currentCamera.Chanel;
                    //numGateID.Value = currentCamera.Chanel;

                    StaticPool.SetValue(numMinBSCao, currentCamera.MinPlateHeight);
                    StaticPool.SetValue(numMaxBSCao, currentCamera.MaxPlateHeight);
                    StaticPool.SetValue(numMinBSRong, currentCamera.MinPlateWidth);
                    StaticPool.SetValue(numMaxBSRong, currentCamera.MaxPlateWidth);

                    StaticPool.SetValue(numMinKMCao, currentCamera.MinFaceHeight);
                    StaticPool.SetValue(numMaxKMCao, currentCamera.MaxFaceHeight);
                    StaticPool.SetValue(numMinKMRong, currentCamera.MinFaceWidth);
                    StaticPool.SetValue(numMaxKMRong, currentCamera.MaxFaceWidth);

                    cbxDisplayRate.SelectedIndex = currentCamera.DisplayRate;

                    chkDisplayMotionRegions.Checked = currentCamera.DisplayMotionRegion;
                    chkDisplayRecognitionRegion.Checked = currentCamera.DisplayLPRRegion;

                    chkSuDung2Luong.Checked = currentCamera.EnableDualStream;
                    cbxLuongHienThi.SelectedIndex = currentCamera.DisplayStream;

                    if (currentCamera.EnableSnapshotDirect)
                    {
                        cbxLayAnh.SelectedIndex = 2;
                    }
                    else if (currentCamera.EnableDualStream)
                    {
                        if (currentCamera.DisplayStream == 0)
                            cbxLayAnh.SelectedIndex = 1;
                        else
                            cbxLayAnh.SelectedIndex = 0;
                    }
                    else
                        cbxLayAnh.SelectedIndex = 0;

                    cbxCaptureMode.SelectedIndex = currentCamera.CaptureMode;
                    //motion seting
                    gbxMotionSetting.Enabled = cbxCaptureMode.SelectedIndex == 1;
                    btnConfigMotion.Enabled = true;
                    StaticPool.SetValue(numMotionAlarmLevel, currentCamera.MotionAlarmLevel);
                    StaticPool.SetValue(numMotionDetectionInterval, currentCamera.MotionDetectionInterval);

                    if (currentCamera.GPS != "")
                    {                        
                        hieuUngAI_current = JsonConvert.DeserializeObject<HieuUngAI>(currentCamera.GPS);
                        cbxNhom.Text = hieuUngAI_current.tenNhom;

                        if (hieuUngAI_current.nguongChonTrackbarDoiChieu == -1)
                        {
                            radDiemDoiChieuMacDinh.Checked = true;
                            radDiemDoiChieuRieng.Checked = false;
                            panelGioiHan.Enabled = false;

                            StaticPool.SetValue(trackBar1, MainForm.configs.nguongChonTrackbarDoiChieu);
                            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
                        }
                        else
                        {
                            radDiemDoiChieuMacDinh.Checked = false;
                            radDiemDoiChieuRieng.Checked = true;
                            panelGioiHan.Enabled = true;
                            StaticPool.SetValue(trackBar1, hieuUngAI_current.nguongChonTrackbarDoiChieu);
                            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
                        }


                        chkNDKhuonMat.Checked = hieuUngAI_current.isNDKhuonMat;
                        chkNDBienSo.Checked = hieuUngAI_current.isNDBienSo;
                        StaticPool.SetValue(numTGBS, hieuUngAI_current.timerBienSo);

                        StaticPool.SetValue(numIndexCamToanCanh, hieuUngAI_current.indexCamToanCanh);

                        StaticPool.SetValue(numMinNguoiRong, hieuUngAI_current.minNguoiRong);
                        StaticPool.SetValue(numMaxNguoiRong, hieuUngAI_current.maxNguoiRong);

                        //numIDDiemXuLy.Value = hieuUngAI_current.maSoDiemGS;
                        //numHuongGiamSat.Value = hieuUngAI_current.maSoHuongGS;
                        //txtViTriCamera.Text = hieuUngAI_current.viTriCamera;
                        StaticPool.SetValue(numIDDiemXuLy, currentCamera.Chanel);
                        StaticPool.SetValue(numHuongGiamSat, 1);

                        chkHienLogo.Checked = hieuUngAI_current.isHienLogo;

                        chkVungCam.Checked = btnCauHinhVungCam.Visible = hieuUngAI_current.isVungCam;
                        chkDamDong.Checked = btnCauHinhDamDong.Visible = hieuUngAI_current.isDamDong;
                        StaticPool.SetValue(numTGKM, hieuUngAI_current.timerKhuonMat);
                        chkVuKhi.Checked = btnCauHinhVuKhi.Visible = hieuUngAI_current.isVuKhi;
                        chkDanhNhau.Checked = btnCauHinhDanhNhau.Visible = hieuUngAI_current.isDanhNhau;
                        chkRoiViTri.Checked = btnCauHinhRoiViTri.Visible = hieuUngAI_current.isRoiDi;
                        chkNga.Checked = btnCauHinhNga.Visible = hieuUngAI_current.isNga;
                        chkChay.Checked = btnCauHinhKhoiChay.Visible = hieuUngAI_current.isChay;
                        chkCameraBiChe.Checked = btnCauHinhCamChe.Visible = hieuUngAI_current.isCameraBiChe;

                        //txtKinhDo.Text = hieuUngAI_current.kinhDo;
                        //txtViDo.Text = hieuUngAI_current.viDo;
                        txtLinkGhiHinh.Text = hieuUngAI_current.linkGhiHinh;
                        chkChayAi2.Checked = hieuUngAI_current.isChayAiKM2;

                        cbxChonIO1.SelectedIndex = currentCamera.IODevice + 1;
                        cbxIODauRaDieuKhien1.SelectedIndex = currentCamera.Output + 1;
                    }
                    else
                    {
                        radDiemDoiChieuMacDinh.Checked = true;
                        radDiemDoiChieuRieng.Checked = false;
                        panelGioiHan.Enabled = false;

                        StaticPool.SetValue(trackBar1, MainForm.configs.nguongChonTrackbarDoiChieu);
                        lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
                        double tempNguongChinhXac = (trackBar1.Value * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
                        lblScoreQuydoi.Text = StaticPool.language != "en-US" ? "[Score quy đổi: " : "[Score: "+ tempNguongChinhXac.ToString() + "] ";

                    }

                    // start camera; camera lỗi thì form vẫn phải nạp đủ để sửa cấu hình
                    try
                    {
                        fastRenderingCu = currentCamera.FastRendering;
                        currentCamera.FastRendering = false;
                        if (stopcameraOnClosing)
                            KhoiDongCamera.Chay(currentCamera);
                        if (currentCamera.videoSourcePlayer != null)
                        {
                            ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                            panel1.Controls.Add((Control)currentCamera.videoSourcePlayer);
                        }
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error("Cài đặt ảnh - mở camera lỗi: " + ex.ToString());
                        loiCamera = ucCamera.MoTaLoiCamera(ex);
                    }
                }

                // khung "Nhận dạng" (nhóm cảnh báo, điểm đối chiếu) chỉ dùng cho nhận dạng khuôn mặt
                groupBox5.Visible = StaticPool.isCoKhuonMat;

                if (StaticPool.isCoKhuonMat)
                {
                    panelFace.Visible = true;
                }
                else
                {
                    chkNDKhuonMat.Checked = false;
                }
                if (StaticPool.isCoBienSo)
                {
                    panelBS.Visible = true;
                }
                else
                {
                    chkNDBienSo.Checked = false;
                }
                if (StaticPool.isCoDamDong)
                {
                    panelDD.Visible = true;
                }
                else
                {
                    chkDamDong.Checked = false;
                }
                if (StaticPool.isCoVungCam)
                {
                    panelVC.Visible = true;
                }
                else
                {
                    chkVungCam.Checked = false;
                }
                if (StaticPool.isCoVuKhi)
                {
                    panelVK.Visible = true;
                }
                else
                {
                    chkVuKhi.Checked = false;
                }
                if (StaticPool.isCoNga)
                {
                    panelNga.Visible = true;
                }
                else
                {
                    chkNga.Checked = false;
                }
                if (StaticPool.isCoKhoiChay)
                {
                    panelKhoiChay.Visible = true;
                }
                else
                {
                    chkChay.Checked = false;
                }
                if (StaticPool.isCoCamChe)
                {
                    panelCamChe.Visible = true;
                }
                else
                {
                    chkCameraBiChe.Checked = false;
                }
                if (StaticPool.isCoDanhNhau)
                {
                    panelDanhNhau.Visible = true;
                }
                else
                {
                    chkDanhNhau.Checked = false;
                }
                if (StaticPool.isCoNguoiRoiViTri)
                {
                    panelNguoiRoiVT.Visible = true;
                }
                else
                {
                    chkRoiViTri.Checked = false;
                }

                if (StaticPool.allowCamToanCanh)
                {
                    panelCAMTC.Visible = true;
                }
                else
                {
                    panelCAMTC.Visible = false;
                    StaticPool.SetValue(numIndexCamToanCanh, -1);
                }

                DonCacPanelChucNangAI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            // báo sau khi form đã hiện lên, để hộp thoại không nằm trước một form chưa vẽ
            if (loiCamera != null)
                BeginInvoke((Action)(() => MessageBox.Show(this, "Không mở được camera:\n" + loiCamera, "Lỗi camera",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)));
        }

        /// <summary>
        /// Dồn các panel chức năng AI đang hiển thị lên sát nhau (bỏ khoảng trống của panel bị ẩn).
        /// </summary>
        private void DonCacPanelChucNangAI()
        {
            // Không dùng p.Visible để kiểm tra vì khi form chưa hiển thị (Load) nó luôn trả về false.
            var panels = new (Panel panel, bool hienThi)[]
            {
                (panelFace, StaticPool.isCoKhuonMat),
                (panelBS, StaticPool.isCoBienSo),
                (panelDD, StaticPool.isCoDamDong),
                (panelVC, StaticPool.isCoVungCam),
                (panelVK, StaticPool.isCoVuKhi),
                (panelNga, StaticPool.isCoNga),
                (panelKhoiChay, StaticPool.isCoKhoiChay),
                (panelCamChe, StaticPool.isCoCamChe),
                (panelDanhNhau, StaticPool.isCoDanhNhau),
                (panelNguoiRoiVT, StaticPool.isCoNguoiRoiViTri),
                (panelCAMTC, StaticPool.allowCamToanCanh),
            };

            // Căn thẳng hàng: tất cả ô nhập số cùng một cột, nhãn "Index Cam Toàn Cảnh" thẳng với text checkbox
            const int cotInput = 280; // toạ độ X (trong panel) của các ô nhập số
            numTGKM.Left = cotInput;
            numTGBS.Left = cotInput;
            numIndexCamToanCanh.Left = cotInput;
            label38.Left = 22;
            numCamID.Left = panelBS.Left + cotInput;
            label5.Left = numCamID.Left - 3 - label5.Width; // nhãn Camera ID canh phải sát ô nhập

            int y = panelFace.Top; // vị trí bắt đầu theo thiết kế
            foreach (var item in panels)
            {
                if (!item.hienThi) continue;
                item.panel.Top = y;
                y += item.panel.Height - 1; // giữ khoảng cách như thiết kế gốc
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
                try
                {
                    panel1.Controls.Clear();
                    if (fastRenderingCu.HasValue)
                        currentCamera.FastRendering = fastRenderingCu.Value;

                    if (stopcameraOnClosing)
                    {
                        KhoiDongCamera.ChuanBiNgat(currentCamera);
                        currentCamera.SignalToStop();
                        currentCamera.Stop();
                    }
                }
                catch (Exception ex)
                {
                    // ngắt camera lỗi không được chặn việc đóng form
                    Configuration.logger.Error("Cài đặt ảnh - ngắt camera lỗi: " + ex.ToString());
                }
            }
        }

        private void btnSaveLane_Click(object sender, EventArgs e)
        {
            try
            {         
                if (currentCamera != null)
                {
                    //if (chkEnablePlateLocation.Checked && currentCamera.MotionRegions.Length < 4)
                    //{
                    //    frmMessage frm = new frmMessage();
                    //    frm.Message = "Chưa vẽ vùng giới hạn hoặc bỏ tích vùng giới hạn";
                    //    frm.ShowDialog(this);
                    //    return;
                    //}

                    currentCamera.FlipX = chkFlipX.Checked;
                    currentCamera.FlipY = chkFlipY.Checked;
                    currentCamera.Rotare90 = chkRotate.Checked;
                    currentCamera.TextOverlay = txtTextOverlay.Text;
                    currentCamera.TextOverlayColor = Color.FromName(cbxFontColor.Text);
                    currentCamera.TextOverlayLocation = (TextOverlayLocation)cbxTextOverlayLocation.SelectedIndex;
                    currentCamera.TextOverlaySize = (int)numOverlayFontSize.Value;
                    currentCamera.GateID = (int)numGateID.Value;
                    currentCamera.LaneLocation = cbxDiaDiem.Text;

                    currentCamera.DisplayRate = cbxDisplayRate.SelectedIndex;
                    currentCamera.DisplayStream = cbxLuongHienThi.SelectedIndex;
                    if (cbxLayAnh.SelectedIndex == 2)
                        currentCamera.EnableSnapshotDirect = true;
                    else
                        currentCamera.EnableSnapshotDirect = false;

                    currentCamera.MinPlateHeight = (int)numMinBSCao.Value;
                    currentCamera.MaxPlateHeight = (int)numMaxBSCao.Value;
                    currentCamera.MinPlateWidth = (int)numMinBSRong.Value;
                    currentCamera.MaxPlateWidth = (int)numMaxBSRong.Value;

                    currentCamera.MinFaceHeight = (int)numMinKMCao.Value;
                    currentCamera.MaxFaceHeight = (int)numMaxKMCao.Value;
                    currentCamera.MinFaceWidth = (int)numMinKMRong.Value;
                    currentCamera.MaxFaceWidth = (int)numMaxKMRong.Value;

                    //HieuUngAI hieuUngAI = new HieuUngAI();
                    HieuUngAI hieuUngAI = hieuUngAI_current;

                    hieuUngAI.tenNhom = cbxNhom.Text;

                    if (radDiemDoiChieuMacDinh.Checked)
                        hieuUngAI.nguongChonTrackbarDoiChieu = -1;
                    else
                    {
                        hieuUngAI.nguongChonTrackbarDoiChieu = (int)trackBar1.Value;
                    }

                    hieuUngAI.isNDKhuonMat = chkNDKhuonMat.Checked;
                    hieuUngAI.isNDBienSo = chkNDBienSo.Checked;
                   
                    hieuUngAI.minNguoiRong = (int)numMinNguoiRong.Value;
                    hieuUngAI.maxNguoiRong = (int)numMaxNguoiRong.Value;
                    hieuUngAI.indexCamToanCanh = (int)numIndexCamToanCanh.Value;
                    hieuUngAI.timerKhuonMat = (int)numTGKM.Value;
                    hieuUngAI.timerBienSo = (int)numTGBS.Value;
                    hieuUngAI.maSoDiemGS = (int)numIDDiemXuLy.Value;
                    hieuUngAI.maSoHuongGS = (int)numHuongGiamSat.Value;
                    hieuUngAI.viTriCamera = txtTextOverlay.Text;
                    //hieuUngAI.viTriCamera = txtViTriCamera.Text;
                    hieuUngAI.isHienLogo = chkHienLogo.Checked;
                    
                    hieuUngAI.isVungCam = chkVungCam.Checked;
                    //hieuUngAI.polyVungCam = polyVungCam;
                    //hieuUngAI.thuatToanVungCam = cbxThuatToanVungCam.SelectedIndex;
                    //hieuUngAI.timerVungCam = (int)numTimerVungCam.Value;
                    hieuUngAI.isDamDong = chkDamDong.Checked;
                    //hieuUngAI.soNguoiDamDong = (int)numGioiHanSoNguoi.Value;
                    //hieuUngAI.thuatToanDamDong = cbxThuatToanDamDong.SelectedIndex;
                    //hieuUngAI.timerDamDong = (int)numTimerDamDong.Value;
                
                    hieuUngAI.isVuKhi = chkVuKhi.Checked;
                    //hieuUngAI.timerVuKhi = (int)numTimerVuKhi.Value;
                    //hieuUngAI.thuatToanVuKhi = cbxThuatToanVuKhi.SelectedIndex;
                    hieuUngAI.isDanhNhau = chkDanhNhau.Checked;
                    hieuUngAI.isRoiDi = chkRoiViTri.Checked;
                    //hieuUngAI.timerDanhNhau = (int)numTimerDanhNhau.Value;
                    hieuUngAI.isNga = chkNga.Checked;
                    //hieuUngAI.timerNga = (int)numTimerNga.Value;
                    hieuUngAI.isChay = chkChay.Checked;
                    //hieuUngAI.timerKhoiChay = (int)numTimerChay.Value;
                    hieuUngAI.isCameraBiChe = chkCameraBiChe.Checked;
                    //hieuUngAI.timerCameraBiChe = (int)numTimerChe.Value;
                    //hieuUngAI.dtpCamCheTimeFrom = Convert.ToDateTime(dtpCamCheTimeFrom.Value);
                    //hieuUngAI.dtpCamCheTimeTo = Convert.ToDateTime(dtpCamCheTimeTo.Value);
                    //hieuUngAI.nguongCamCheDongMau = Convert.ToInt32(numCamCheDongMau.Value);
                    //hieuUngAI.nguongCamCheRed = Convert.ToInt32(numCamCheNguongRed.Value);
                    //hieuUngAI.isVungKiemTraCamChe = chkVungKiemTraCamChe.Checked;
                    //hieuUngAI.recVungKiemTraCamChe = recVungKiemTraCamChe;

                    // chưa chọn địa điểm giám sát (diemGS_current = null) thì giữ nguyên kinh độ/vĩ độ cũ
                    if (diemGS_current != null)
                    {
                        hieuUngAI.kinhDo = diemGS_current.KinhDo.ToString();
                        hieuUngAI.viDo = diemGS_current.ViDo.ToString();
                    }
                    hieuUngAI.linkGhiHinh = txtLinkGhiHinh.Text;

                    hieuUngAI.isChayAiKM2 = chkChayAi2.Checked;

                    currentCamera.GPS = JsonConvert.SerializeObject(hieuUngAI, Formatting.Indented);
               
                    currentCamera.DisplayMotionRegion = chkDisplayMotionRegions.Checked;

                    currentCamera.IODevice = cbxChonIO1.SelectedIndex - 1;
                    currentCamera.Output = cbxIODauRaDieuKhien1.SelectedIndex - 1;

                    currentCamera.CaptureMode = cbxCaptureMode.SelectedIndex;

                    currentCamera.MotionDetectionInterval = (int)numMotionDetectionInterval.Value;
                    currentCamera.MotionAlarmLevel = (int)numMotionAlarmLevel.Value;
                    //currentCamera.


                    currentCamera.DisplayLPRRegion = chkDisplayRecognitionRegion.Checked ;

                    currentCamera.LPRRegionColor = Color.DimGray;
                    currentCamera.RecognitionRegionColor = Color.Orange;
                    currentCamera.MotionPolygonColor = Color.Orange;        // sử dụng cho vùng cấm

                    MainForm.configs.SaveCameraConfigFile();
                    MainForm.configs.LoadCameraConfigFile();

                    btnSaveImageSetting.Enabled = false;

                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void chkFlipX_CheckedChanged(object sender, EventArgs e)
        {
            txtViTriCamera.Text = cbxDiaDiem.Text;

            diemGS_current = MainForm.configs.diemGSs.GetDiemGiamSatByTenDiemGS(cbxDiaDiem.Text);

            if (diemGS_current != null)
            {
                txtKinhDo.Text = diemGS_current.KinhDo.ToString();
                txtViDo.Text = diemGS_current.ViDo.ToString();
            }
            else
            {
                txtKinhDo.Text = "0";
                txtViDo.Text = "0";
            }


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

        private void chkEnablePlateLocation_CheckedChanged(object sender, EventArgs e)
        {
            //if (currentCamera != null)
            //{
            //    //linkLabel1.Enabled = chkEnablePlateLocation.Checked;
            //    //currentCamera.DisplayMotionRegion = chkEnablePlateLocation.Checked;
            //    //MainForm.configs.SaveCameraConfigFile();
            //    //MainForm.configs.LoadLaneConfigFile();
            //}

            //btnSaveImageSetting.Enabled = true;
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
                    //form.MotionRectangles = currentCamera.GetMotionRectangles();
                    form.MotionRectangles = currentCamera.GetLPRRectangles();


                    //currentCamera.RecognitionRegions = currentCamera.GetRecognitionRegions(rects);
                    //currentCamera.LPRRegions = currentCamera.GetLPRRegions(rects);
                    //currentCamera.MotionRegions = currentCamera.GetMotionRegions(rects);

                    // show the dialog
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        Rectangle[] rects = form.MotionRectangles;

                        if (rects.Length == 0)
                            rects = null;

                        //currentCamera.LPRRegions = currentCamera.GetMotionRegions(rects);
                        currentCamera.LPRRegions = currentCamera.GetLPRRegions(rects);

                        MainForm.configs.SaveCameraConfigFile();
                        //MainForm.configs.LoadLaneConfigFile();
                    }
                }
            }
        }

        private void cbxLuongVideo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                //currentCamera.Stop();
                panel1.Controls.Clear();
                if (cbxLuongVideo.SelectedIndex == 0)
                {
                    if (currentCamera.videoSourcePlayer != null)
                    {
                        ((Control)currentCamera.videoSourcePlayer).Dock = DockStyle.Fill;
                        panel1.Controls.Add((Control)currentCamera.videoSourcePlayer);
                    }
                }
                else
                {
                    if (currentCamera.EnableDualStream)
                    {
                        if (currentCamera.videoSourcePlayer2 != null)
                        {
                            ((Control)currentCamera.videoSourcePlayer2).Dock = DockStyle.Fill;
                            panel1.Controls.Add((Control)currentCamera.videoSourcePlayer2);
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Camera chưa thiết lập chế độ sử dụng 2 luồng video" : "This camera has not been set to use 2 video streams";
                        frm.ShowDialog(this);
                    }
                }
            }
        }

        private void btnCamera1_Snap_Click(object sender, EventArgs e)
        {
            try
            {
                Stopwatch sw = new Stopwatch();
                // Description chỉ là URL snapshot khi chứa "http"; nếu chứa chữ khác (vd còn sót mô tả nguồn video
                // "D:\...mp4 - [ VideoFile ]") thì chụp từ luồng video như bình thường
                if (!string.IsNullOrEmpty(currentCamera.Description) && currentCamera.Description.Contains("http"))
                {
                    Bitmap bmp = null;
                    sw.Start();
                    {
                        if (currentCamera.CameraType == CameraType.AvigilonH264)
                        {
                            bmp = MainForm.configs.DownloadImageRotate(currentCamera.Description, currentCamera.Login, currentCamera.Password);
                        }
                        else
                            bmp = MainForm.configs.DownloadImage(currentCamera.Description, currentCamera.Login, currentCamera.Password);
                    }

                    sw.Stop();
                    picDownload.Image = bmp;
                    if (bmp != null)
                        lblThongTin.Text = "Snapshot http; Size: " + bmp.Width.ToString() + "x" + bmp.Height.ToString() + "; Time: " + sw.ElapsedMilliseconds.ToString();
                    else
                        lblThongTin.Text = "Snapshot http; Failed!";
                }
                else
                {                    
                    Bitmap bmp = null;
                    sw.Start();
                    if (cbxLayAnh.SelectedIndex == 2)
                    {
                        
                        bmp = currentCamera.GetSnapshotImage();
                        sw.Stop();
                        picDownload.Image = bmp;
                        if (bmp != null)
                            lblThongTin.Text = "Snapshot dll; Size: " + bmp.Width.ToString() + "x" + bmp.Height.ToString() + "; Time: " + sw.ElapsedMilliseconds.ToString();
                        else
                            lblThongTin.Text = "Snapshot dll; Failed!";
                    }
                    else
                    {
                        if (cbxLayAnh.SelectedIndex == 1 && currentCamera.EnableDualStream && currentCamera.FPS2 > 0)
                        {     
                            bmp = currentCamera.GetCurrentVideoFrameFromStream2();
                            sw.Stop();
                            picDownload.Image = bmp;
                            if (bmp != null)
                                lblThongTin.Text = "Stream 2; Size: " + bmp.Width.ToString() + "x" + bmp.Height.ToString() + "; Time: " + sw.ElapsedMilliseconds.ToString();
                            else
                                lblThongTin.Text = "Stream 2; Failed!";
                        }
                        else if (cbxLayAnh.SelectedIndex == 0)
                        {                   
                            bmp = currentCamera.GetCurrentVideoFrame();
                            sw.Stop();
                            picDownload.Image = bmp;
                            if (bmp != null)
                                lblThongTin.Text = "Stream 1; Size: " + bmp.Width.ToString() + "x" + bmp.Height.ToString() + "; Time: " + sw.ElapsedMilliseconds.ToString();
                            else
                                lblThongTin.Text = "Stream 1; Failed!";
                        }
                        else
                        {
                            sw.Stop();
                            picDownload.Image = null;
                            lblThongTin.Text = "No image; Time: " + sw.ElapsedMilliseconds.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void radDiemDoiChieuMacDinh_CheckedChanged(object sender, EventArgs e)
        {
            panelGioiHan.Enabled = radDiemDoiChieuRieng.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar1.Value * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";

            btnSaveImageSetting.Enabled = true;
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar1, 55);
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar1.Value * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
            btnSaveImageSetting.Enabled = true;
        }

        private void btnCauHinhVungCam_Click(object sender, EventArgs e)
        {
            frmCauHinhVungCam frm = new frmCauHinhVungCam();
            frm.CurrentCamera = currentCamera;
            frm.PolyVungCam = hieuUngAI_current.polyVungCam;
            frm.ThuatToanVungCam = hieuUngAI_current.thuatToanVungCam;
            frm.TimerVungCam = hieuUngAI_current.timerVungCam;
            frm.From = hieuUngAI_current.BatDauVungCam;
            frm.To = hieuUngAI_current.KetThucVungCam;
            frm.TGKhoaGiua2CBVungCamLienTiep = hieuUngAI_current.tgKhoaGiua2CBVungCamLienTiep;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                //frm.CurrentCamera = currentCamera;
                hieuUngAI_current.polyVungCam = frm.PolyVungCam;
                hieuUngAI_current.thuatToanVungCam = frm.ThuatToanVungCam;
                hieuUngAI_current.timerVungCam = frm.TimerVungCam;
                hieuUngAI_current.tgKhoaGiua2CBVungCamLienTiep = frm.TGKhoaGiua2CBVungCamLienTiep;
                hieuUngAI_current.BatDauVungCam = frm.From;
                hieuUngAI_current.KetThucVungCam = frm.To;
            }    
        }

        private void btnCauHinhDamDong_Click(object sender, EventArgs e)
        {
            frmCauHinhDamDong frm = new frmCauHinhDamDong();

            frm.SoNguoiDamDong = hieuUngAI_current.soNguoiDamDong;
            frm.ThuatToanDamDong = hieuUngAI_current.thuatToanDamDong;
            frm.TimerDamDong = hieuUngAI_current.timerDamDong;
            frm.TGKhoaGiua2CBDamDongLienTiep = hieuUngAI_current.tgKhoaGiua2CBDamDongLienTiep;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                hieuUngAI_current.soNguoiDamDong = frm.SoNguoiDamDong;
                hieuUngAI_current.thuatToanDamDong = frm.ThuatToanDamDong;
                hieuUngAI_current.timerDamDong = frm.TimerDamDong;
                hieuUngAI_current.tgKhoaGiua2CBDamDongLienTiep = frm.TGKhoaGiua2CBDamDongLienTiep;
            }
        }

        private void btnCauHinhVuKhi_Click(object sender, EventArgs e)
        {
            frmCauHinhVuKhi frm = new frmCauHinhVuKhi();
                        
            frm.ThuatToanVuKhi = hieuUngAI_current.thuatToanVuKhi;
            frm.TimerVuKhi = hieuUngAI_current.timerVuKhi;
            frm.TGKhoaGiua2CBVuKhiLienTiep = hieuUngAI_current.tgKhoaGiua2CBVuKhiLienTiep;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                hieuUngAI_current.thuatToanVuKhi = frm.ThuatToanVuKhi;
                hieuUngAI_current.timerVuKhi = frm.TimerVuKhi;
                hieuUngAI_current.tgKhoaGiua2CBVuKhiLienTiep = frm.TGKhoaGiua2CBVuKhiLienTiep;
            }
        }

        private void btnCauHinhNga_Click(object sender, EventArgs e)
        {
            frmCauHinhNga frm = new frmCauHinhNga();
                        
            frm.TimerNga = hieuUngAI_current.timerNga;
            frm.ThuatToanNga = hieuUngAI_current.thuatToanNga;
            frm.TGKhoaGiua2CBNgaLienTiep = hieuUngAI_current.tgKhoaGiua2CBNgaLienTiep;
            if (frm.ShowDialog() == DialogResult.OK)
            {                
                hieuUngAI_current.timerNga = frm.TimerNga;
                hieuUngAI_current.thuatToanNga = frm.ThuatToanNga;
                hieuUngAI_current.tgKhoaGiua2CBNgaLienTiep = frm.TGKhoaGiua2CBNgaLienTiep;
            }
        }

        private void btnCauHinhKhoiChay_Click(object sender, EventArgs e)
        {
            frmCauHinhKhoiChay frm = new frmCauHinhKhoiChay();

            frm.TimerKhoiChay = hieuUngAI_current.timerKhoiChay;
            frm.TGKhoaGiua2CBKhoiChayLienTiep = hieuUngAI_current.tgKhoaGiua2CBKhoiChayLienTiep;
            frm.ChiaNhoKhungHinh = hieuUngAI_current.chiaNhoKhungHinh;
            frm.ReCheck = hieuUngAI_current.reCheck;
            frm.GioiHan = hieuUngAI_current.gioiHan;
            frm.CurrentCamera = currentCamera;
            frm.PolyVungChay = hieuUngAI_current.polyVungChay;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                hieuUngAI_current.timerKhoiChay = frm.TimerKhoiChay;
                hieuUngAI_current.tgKhoaGiua2CBKhoiChayLienTiep = frm.TGKhoaGiua2CBKhoiChayLienTiep;
                hieuUngAI_current.chiaNhoKhungHinh = frm.ChiaNhoKhungHinh;
                hieuUngAI_current.reCheck = frm.ReCheck;
                hieuUngAI_current.reCheck = frm.ReCheck;
                hieuUngAI_current.gioiHan = frm.GioiHan;
                hieuUngAI_current.polyVungChay = frm.PolyVungChay;
            }
        }

        private void btnCauHinhCamChe_Click(object sender, EventArgs e)
        {
            frmCauHinhCamChe frm = new frmCauHinhCamChe();
            frm.CurrentCamera = currentCamera;

            frm.TimerCamChe = hieuUngAI_current.timerCameraBiChe;
            frm.dtpTimeFromCamChe = hieuUngAI_current.dtpCamCheTimeFrom;
            frm.dtpTimeToCamChe = hieuUngAI_current.dtpCamCheTimeTo;
            frm.PhanTramDongMauCamChe = hieuUngAI_current.nguongCamCheDongMau;
            frm.NguongRedCamChe = hieuUngAI_current.nguongCamCheRed;
            frm.RecVungKiemTraCamChe = hieuUngAI_current.recVungKiemTraCamChe;            
            frm.IsVungKiemTraCamChe = hieuUngAI_current.isVungKiemTraCamChe;
            frm.TGKhoaGiua2CBCamCheLienTiep = hieuUngAI_current.tgKhoaGiua2CBCamCheLienTiep;
            frm.SoFrameHinhLienTiepXacNhanBiChe = hieuUngAI_current.soFrameHinhLienTiepXacNhanBiChe;
            frm.SoFrameHinhLienTiepXacNhanKoChe = hieuUngAI_current.soFrameHinhLienTiepXacNhanKoChe;

            if (frm.ShowDialog() == DialogResult.OK)
            {
                hieuUngAI_current.timerCameraBiChe = frm.TimerCamChe;
                hieuUngAI_current.dtpCamCheTimeFrom = frm.dtpTimeFromCamChe;
                hieuUngAI_current.dtpCamCheTimeTo = frm.dtpTimeToCamChe;
                hieuUngAI_current.nguongCamCheDongMau = frm.PhanTramDongMauCamChe;
                hieuUngAI_current.nguongCamCheRed = frm.NguongRedCamChe;
                hieuUngAI_current.recVungKiemTraCamChe = frm.RecVungKiemTraCamChe;
                hieuUngAI_current.isVungKiemTraCamChe = frm.IsVungKiemTraCamChe;
                hieuUngAI_current.tgKhoaGiua2CBCamCheLienTiep = frm.TGKhoaGiua2CBCamCheLienTiep;
                hieuUngAI_current.soFrameHinhLienTiepXacNhanBiChe = frm.SoFrameHinhLienTiepXacNhanBiChe;
                hieuUngAI_current.soFrameHinhLienTiepXacNhanKoChe = frm.SoFrameHinhLienTiepXacNhanKoChe;

            }
        }

        private void btnCanhBaoDanhNhau_Click(object sender, EventArgs e)
        {
            try
            {
                frmCauHinhDanhNhau frm = new frmCauHinhDanhNhau();

                frm.TimerDanhNhau = hieuUngAI_current.timerDanhNhau;
                frm.TGKhoaGiua2CBDanhNhauLienTiep = hieuUngAI_current.tgKhoaGiua2CBDanhNhauLienTiep;
                frm.ThuatToanDanhNhau = hieuUngAI_current.thuatToanDanhNhau;
                frm.WidthAnhDanhNhauResize = hieuUngAI_current.widthAnhDanhNhauResize;
                frm.HeightAnhDanhNhauResize = hieuUngAI_current.heightAnhDanhNhauResize;
                frm.IsResizeAnhDanhNhau = hieuUngAI_current.isResizeAnhDanhNhau;
                frm.IsKiemTraPhuongTienTrongKhungCanhDanhNhau = hieuUngAI_current.isKiemTraPhuongTienTrongKhungCanhDanhNhau;
                frm.DoTinCayDanhNhau = hieuUngAI_current.confidenceDanhNhau.ToString();
                frm.GHSoLanCanhBaoDanhNhau = hieuUngAI_current.ghSoLanCanhBaoDanhNhau;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    hieuUngAI_current.timerDanhNhau = frm.TimerDanhNhau;
                    hieuUngAI_current.thuatToanDanhNhau = frm.ThuatToanDanhNhau;
                    hieuUngAI_current.tgKhoaGiua2CBDanhNhauLienTiep = frm.TGKhoaGiua2CBDanhNhauLienTiep;
                    hieuUngAI_current.widthAnhDanhNhauResize = frm.WidthAnhDanhNhauResize;
                    hieuUngAI_current.heightAnhDanhNhauResize = frm.HeightAnhDanhNhauResize;
                    hieuUngAI_current.isResizeAnhDanhNhau = frm.IsResizeAnhDanhNhau;
                    hieuUngAI_current.isKiemTraPhuongTienTrongKhungCanhDanhNhau = frm.IsKiemTraPhuongTienTrongKhungCanhDanhNhau;
                    hieuUngAI_current.ghSoLanCanhBaoDanhNhau = frm.GHSoLanCanhBaoDanhNhau;
                    if(frm.DoTinCayDanhNhau != "")
                    {
                        float doTinCayDN = hieuUngAI_current.confidenceDanhNhau;
                        float.TryParse(frm.DoTinCayDanhNhau, out doTinCayDN);
                        hieuUngAI_current.confidenceDanhNhau = doTinCayDN;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }

        private void chkDanhNhau_CheckedChanged(object sender, EventArgs e)
        {
            btnCauHinhDanhNhau.Visible = chkDanhNhau.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkVungCam_CheckedChanged(object sender, EventArgs e)
        {
            btnCauHinhVungCam.Visible = chkVungCam.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkDamDong_CheckedChanged(object sender, EventArgs e)
        {
            btnCauHinhDamDong.Visible = chkDamDong.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkVuKhi_CheckedChanged(object sender, EventArgs e)
        {
            btnCauHinhVuKhi.Visible = chkVuKhi.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkNga_CheckedChanged(object sender, EventArgs e)
        {
            btnCauHinhNga.Visible = chkNga.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkChay_CheckedChanged(object sender, EventArgs e)
        {
            btnCauHinhKhoiChay.Visible = chkChay.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void chkCameraBiChe_CheckedChanged(object sender, EventArgs e)
        {
            btnCauHinhCamChe.Visible = chkCameraBiChe.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           string cauhinhai = JsonConvert.SerializeObject(hieuUngAI_current, Formatting.Indented);
            Clipboard.SetText(cauhinhai);
            File.WriteAllText("configaianninh.json", cauhinhai);
        }

        private void chkNDKhuonMat_CheckedChanged(object sender, EventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void chkNDBienSo_CheckedChanged(object sender, EventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void btnThongTinDiemGS_Click(object sender, EventArgs e)
        {
            if (diemGS_current == null)
            {
                // tên vị trí của camera không trùng điểm giám sát nào (điểm giám sát là danh mục riêng, tbl_monitoring_points)
                MessageBox.Show(StaticPool.language != "en-US"
                    ? "Vị trí camera này chưa có trong danh sách điểm giám sát nên không có thông tin chi tiết."
                    : "This camera location is not in the monitoring point list, so there is no detail to show.",
                    StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            frmChiTietDiemGS frm = new frmChiTietDiemGS();
            frm.DiemGiamSat = diemGS_current;
            frm.OnlyDisplayInform = true;
            frm.ShowDialog();
        }

        private void btnConfigMotion_Click(object sender, EventArgs e)
        {
            Bitmap currentVideoFrame = currentCamera.GetCurrentVideoFrame();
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
                    MainForm.configs.LoadCameraConfigFile();
                }
            }
        }

        private void numMotionDetectionInterval_ValueChanged(object sender, EventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void numMotionDetectionInterval_MouseDown(object sender, MouseEventArgs e)
        {
            btnSaveImageSetting.Enabled = true;
        }

        private void cbxCaptureMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            gbxMotionSetting.Enabled = cbxCaptureMode.SelectedIndex == 1;
        }

        private void chkDisplayRecognitionRegion_CheckedChanged(object sender, EventArgs e)
        {
            //linkLabel1.Enabled = chkDisplayRecognitionRegion.Checked;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            btnCauHinhRoiViTri.Visible = chkRoiViTri.Checked;
            btnSaveImageSetting.Enabled = true;
        }

        private void btnCauHinhRoiViTri_Click(object sender, EventArgs e)
        {
            frmCauHinhRoiViTri frm = new frmCauHinhRoiViTri();
            frm.CurrentCamera = currentCamera;
            frm.PolyVungCam = hieuUngAI_current.polyRoiDi;
            frm.TimerVungCam = hieuUngAI_current.timerRoiDi;
            frm.TGKhoaGiua2CBLienTiep = hieuUngAI_current.tgKhoaGiua2CBRoiDiLienTiep;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                hieuUngAI_current.polyRoiDi = frm.PolyVungCam;
                hieuUngAI_current.timerRoiDi = frm.TimerVungCam;
                hieuUngAI_current.tgKhoaGiua2CBRoiDiLienTiep = frm.TGKhoaGiua2CBLienTiep;
            }
        }
    }
}
