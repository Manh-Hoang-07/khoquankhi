using System;
using STM_AnNinh.Core.Maps;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SilverSea.Untilities;

using System.Linq;
using Newtonsoft.Json;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Forms.Setup.Notifications;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Storage;
using STM.Shared.Security;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Forms.Setup.General
{
    public partial class tblOption : Form
    {
        #region constructor
        public tblOption()
        {
            InitializeComponent();

            bool en = StaticPool.language == "en-US";
            lblServiceSection.Text = en ? "Recognition by feature" : "Nhận dạng theo chức năng";
            lblSvcKM.Text = en ? "Face recognition (local)" : "Nhận dạng khuôn mặt (máy local)";
            lblSvcEMO.Text = en ? "Beard & glasses" : "Nhận dạng râu, kính";
            lblSvcHEAD.Text = en ? "Person, head" : "Người, đầu người";
            lblSvcWEAPON.Text = en ? "Smoke, fire" : "Khói, cháy";
            lblSvcFIGHT.Text = en ? "Fighting" : "Đánh nhau";
            lblSvcPOSE.Text = en ? "Skeleton (pose)" : "Khung xương";
            lblSvcPLATE.Text = en ? "License plate" : "Biển số";
            lblSvcPAR.Text = en ? "Person (PAR, whole body)" : "Người toàn thân (PAR)";
            tabPar.Text = en ? "AI person (PAR)" : "AI người (PAR)";
            lblSvcSigLIP.Text = en ? "SigLIP re-verify server" : "Máy chủ SigLIP (xác nhận lại)";
            var tip = new ToolTip();
            foreach (var b in new FontAwesome.Sharp.IconButton[] { btnFaceKey, btnFaceEmotionKey, btnHeadKey, btnVuKhiKey, btnDanhNhauKey, btnPoseKey, btnBienSoKey, btnParKey,
                btnPersonKeyRestrictedArea, btnPersonKeyFall, btnPersonKeyLeftPosition, btnWeaponKey })
                tip.SetToolTip(b, en ? "Get key from the service" : "Lấy khóa từ service");
            foreach (var b in new FontAwesome.Sharp.IconButton[] { btnBrowseFacePath, btnBrowseEmotionPath, btnBrowseHeadPath, btnBrowseVuKhiPath, btnBrowsDanhNhauPath, btnBrowsePosePath, btnBrowseBienSoPath, btnBrowseParPath,
                btnPersonBrowseRestrictedArea, btnPersonBrowseFall, btnPersonBrowseLeftPosition, btnWeaponBrowse })
                tip.SetToolTip(b, en ? "Browse..." : "Chọn đường dẫn...");
            foreach (var row in new Control[] { groupBoxKM, groupBoxRauKinh, groupBoxNguoi, groupBoxKhoiChayVuKhi, groupBoxDanhNhau, groupBoxKhungXuong, groupBoxBienSo,
                rowPersonRestrictedArea, rowPersonFall, rowPersonLeftPosition, rowWeapon, groupBoxPar, rowSigLIP })
                row.Paint += (s2, e2) =>
                {
                    var c = (Control)s2;
                    using (var p = new Pen(Color.FromArgb(232, 236, 242)))
                        e2.Graphics.DrawLine(p, 0, c.Height - 1, c.Width, c.Height - 1);
                };

            ArrangeScreenMap();

            // thời gian gom nhóm và số bản ghi phân trang chỉ dùng cho khuôn mặt / biển số
            bool coDoiTuong = StaticPool.isCoKhuonMat || StaticPool.isCoBienSo;   // không đọc lại Control.Visible: form chưa hiện thì luôn là false
            label3.Visible = numTGGomNhom.Visible = label2.Visible = coDoiTuong;
            label52.Visible = numSoBanGhiPhanTrang.Visible = coDoiTuong;

            if (en)
            {
                chkHienThiPopup.Text = "Show popup";
                chkPhatAmThanh.Text = "Play alert sound";
                groupBox11.Text = hdr_groupBox11.Text = "Events shown per area";
                label4.Text = "Recognition area";
                label5.Text = "Alert area";
                groupBoxLuoiVideo.Text = hdr_groupBoxLuoiVideo.Text = "Video grid";
                lblSoHangLuoi.Text = "Rows";
                lblSoCotLuoi.Text = "Columns";
                label60.Text = "ALERTS";
                label61.Text = "Face";
                label75.Text = "Security";
                groupBox13.Text = hdr_groupBox13.Text = "Processing";
                grpNotify.Text = hdr_grpNotify.Text = "Alert delivery";
                hdr_grpMap.Text = "Map";
                radMapOffline.Text = "Custom";
                lblGoogleApiKey.Text = "Google Maps API key, needs internet";
                btnTestMapServer.Text = "Test";
                lblMapTestResult.Text = "Map server on the LAN, e.g. http://192.168.1.115:15020";
                chkEmail.Text = "Send alerts by email";
                chkZalo.Text = "Send alerts by Zalo";
                chkIoModule.Text = "Send alerts by IO module";
                btnEmail.Text = btnZalo.Text = btnIoModule.Text = "Settings";
                tabDisplay.Text = "Display";
                grpAlertDisplay.Text = hdr_grpAlertDisplay.Text = "On-screen alerts";
                grpPlateOptions.Text = hdr_grpPlateOptions.Text = "License plate alerts";
                tabFace.Text = "AI face";
                tabPlate.Text = "AI license plate";
                tabFireSmoke.Text = "AI fire / smoke";
                tabCrowd.Text = "AI crowd";
                tabRestrictedArea.Text = "AI restricted area";
                tabFall.Text = "AI fall";
                tabLeftPosition.Text = "AI left position";
                tabWeapon.Text = "AI weapon";
                tabFight.Text = "AI fight";
                tabCameraTamper.Text = "AI camera tamper";
                lblWeaponService.Text = "Weapon, smoke, fire";
                lblNoteFight.Text = lblNoteCameraTamper.Text =
                    "Detection for this feature is not implemented yet, so its report has no data.";
                lblNoteFireSmoke.Text = lblNoteWeapon.Text = lblNoteCrowd.Text = lblNoteRestrictedArea.Text = lblNoteFall.Text = lblNoteLeftPosition.Text =
                    "Alert settings (zones, intervals...) are set per camera in Camera setup.";
                lblPersonRestrictedArea.Text = lblPersonFall.Text = lblPersonLeftPosition.Text = "Person, head";
            }
            LinkSharedServiceRows();
            ShowEnabledFeatureTabs();
        }

        /// <summary>Sơ đồ màn hình chính: chỉ vẽ các vùng đang dùng, giống DatLaiLayoutGiaoDien của MainForm.</summary>
        void ArrangeScreenMap()
        {
            var columns = new[]
            {
                (panel: panel8, title: label61, value: numValKhuonMat, used: StaticPool.isCoKhuonMat),
                (panel: panelMapPlate, title: label62, value: numValBienSo, used: StaticPool.isCoBienSo),
                (panel: panel1, title: label75, value: numValDamDong, used: StaticPool.isCoAnNinh),
            };
            // không có khuôn mặt / biển số thì màn hình chính không có hàng CẢNH BÁO
            panel7.Visible = StaticPool.isCoKhuonMat || StaticPool.isCoBienSo;
            int top = StaticPool.isCoKhuonMat || StaticPool.isCoBienSo ? panel8.Top : panel7.Top;
            int height = panel8.Bottom - top;
            int count = 0;
            foreach (var c in columns) if (c.used) count++;
            int x = panel7.Left, gap = 4, width = count == 0 ? 0 : (panel7.Width - gap * (count - 1)) / count;
            foreach (var c in columns)
            {
                c.panel.Visible = c.used;
                if (!c.used) continue;
                c.panel.SetBounds(x, top, width, height);
                c.title.Width = width - 2;
                c.value.Left = (width - c.value.Width) / 2;
                x += width + gap;
            }

            EventHandler rest = (s, e) => numValDamDong.Value = Math.Max(numValDamDong.Minimum,
                Math.Min(numValDamDong.Maximum, 100 - numValKhuonMat.Value - numValBienSo.Value));
            numValKhuonMat.ValueChanged += rest;
            numValBienSo.ValueChanged += rest;
        }

        /// <summary>Mỗi chức năng đang bật có một tab con; chức năng tắt thì bỏ tab.</summary>
        void ShowEnabledFeatureTabs()
        {
            var features = new List<(TabPage page, bool enabled)>
            {
                (tabFace, StaticPool.isCoKhuonMat),
                (tabPlate, StaticPool.isCoBienSo),
                (tabFireSmoke, StaticPool.isCoKhoiChay),
                (tabWeapon, StaticPool.isCoVuKhi),
                (tabCrowd, StaticPool.isCoDamDong),
                (tabRestrictedArea, StaticPool.isCoVungCam),
                (tabFall, StaticPool.isCoNga),
                (tabLeftPosition, StaticPool.isCoNguoiRoiViTri),
                (tabFight, StaticPool.isCoDanhNhau),
                (tabCameraTamper, StaticPool.isCoCamChe),
            };
            features.Add((tabPar, FeatureConfig.PersonDetectionSupported && StaticPool.isCoNguoiPar));
            foreach (var f in features)
                if (!f.enabled && f.page != null) tabFeatures.TabPages.Remove(f.page);

            lblServiceSection.Visible = tabFeatures.Visible = tabFeatures.TabPages.Count > 0;
        }

        /// <summary>Service dùng chung (người, vũ khí/khói cháy) có một dòng ở mỗi tab dùng nó: sửa ở dòng nào thì các dòng kia đổi theo.</summary>
        void LinkSharedServiceRows()
        {
            LinkText(txtAPIHeadIP, txtPersonIPRestrictedArea, txtPersonIPFall, txtPersonIPLeftPosition);
            LinkText(txtAPIHeadKey, txtPersonKeyRestrictedArea, txtPersonKeyFall, txtPersonKeyLeftPosition);
            LinkText(txtHeadPath, txtPersonPathRestrictedArea, txtPersonPathFall, txtPersonPathLeftPosition);
            LinkValue(numAPIHeadPort, numPersonPortRestrictedArea, numPersonPortFall, numPersonPortLeftPosition);
            LinkText(txtAPIVuKhiIP, txtWeaponIP);
            LinkText(txtAPIVuKhiKey, txtWeaponKey);
            LinkText(txtVuKhiPath, txtWeaponPath);
            LinkValue(numAPIVuKhiPort, numWeaponPort);
        }

        static void LinkText(params TextBox[] boxes)
        {
            foreach (TextBox source in boxes)
                source.TextChanged += (s, e) =>
                {
                    foreach (TextBox box in boxes)
                        if (box.Text != source.Text) box.Text = source.Text;
                };
        }

        static void LinkValue(params NumericUpDown[] boxes)
        {
            foreach (NumericUpDown source in boxes)
                source.ValueChanged += (s, e) =>
                {
                    foreach (NumericUpDown box in boxes)
                        if (box.Value != source.Value) box.Value = source.Value;
                };
        }
        #endregion

        #region close
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region form load
        private void frmOption_Load(object sender, EventArgs e)
        {
            try
            {
                StaticPool.SetValue(numTGDemNguocCanhBao, AppState.configs.thoiGianHienCanhBaoPopup);
                chkHienThiPopup.Checked = AppState.configs.hienThiPopup;
                chkPhatAmThanh.Checked = AppState.configs.phatAmThanh;
                txtAmThanhCanhBao.Text = AppState.configs.amThanhCanhBao ?? "";
                txtIPMayTinh.Text = AppState.configs.ipMayTinh;
                // permission to save settings
                btnSave.Enabled = AccessManager.Can("system.option");

                // khởi động cùng với windows
                autoStartEnabled = AutoStart.IsEnabled(Edition.InstanceName);
                chkAutoStartWithWindows.Checked = autoStartEnabled;
                LoadNotifyChannelFlags();

                StaticPool.SetValue(numNDTDKhuonMat, AppState.configs.timerNDKM);

                #region company info
                groupBoxCompany.Enabled = StaticPool.isMaster;
                txtCompanyName.ReadOnly = txtCompanyAddress.ReadOnly = StaticPool.isDemo;
                btnOpenLogoFile.Enabled = !StaticPool.isDemo;
                // hiển thị đúng giá trị đã lưu (kể cả rỗng), không tự điền lại giá trị mặc định
                txtCompanyName.Text = AppState.configs.companyName;
                txtCompanyAddress.Text = AppState.configs.companyAddress;
                txtWebsite.Text = AppState.configs.companyWebsite;
                txtTel.Text = AppState.configs.companyTel;

                txtCompanyAddressReport.Text = AppState.configs.companyAddressReport;
                txtCompanyNameReport.Text = AppState.configs.companyNameReport;

                if (AppState.configs.logoCompanyImage != null)
                {
                    picCompanyLogo.Image = AppState.configs.logoCompanyImage;
                }
                else
                {
                    picCompanyLogo.Image = Properties.Resources.oemlogo;
                }

                #endregion

                #region thông tin Option
                // thông tin về thời gian hiện thị ảnh sau khi quẹt thẻ

                txtMapServerUrl.Text = AppState.configs.mapServerUrl;
                txtGoogleApiKey.Text = AppState.configs.googleMapsApiKey;
                radMapOffline.Checked = STM_AnNinh.Core.Maps.MapView.UseOffline;
                radMapGoogle.Checked = !STM_AnNinh.Core.Maps.MapView.UseOffline;
                radMap_CheckedChanged(null, null);
                StaticPool.SetValue(numSoBanGhiPhanTrang, AppState.configs.soBanGhiPhanTrang);

                StaticPool.SetValue(numTGGomNhom, AppState.configs.tgGomNhom);
        
                StaticPool.SetValue(numNguongScoreThapNhat, (decimal)AppState.configs.nguongScoreThapNhat);
                StaticPool.SetValue(numNguongScoreCaoNhat, (decimal)AppState.configs.nguongScoreCaoNhat);
                StaticPool.SetValue(trackBar1, AppState.configs.nguongChonTrackbarDoiChieu);
                if(AppState.configs.nguongChonTrackbarDoiChieu2 > 0)
                {
                    StaticPool.SetValue(trackBar2, AppState.configs.nguongChonTrackbarDoiChieu2);
                }

                StaticPool.SetValue(numDoRongKMNguong2, AppState.configs.doRongKMNguong2);

                StaticPool.SetValue(numGHKetQuaTrongElasticSearch, AppState.configs.ghKetQuaTrongElasticSearch);
                StaticPool.SetValue(numSoThangLuuDuLieuFaceSearch, AppState.configs.soThangLuuDuLieuFaceSearch);
                chkGomNhomDoiChieuGiong.Checked = AppState.configs.isGomNhomDoiChieuGiong;
                chkGomNhomDoiChieuKhac.Checked = AppState.configs.isGomNhomDoiChieuKhac;
                chkCanhBaoFormat.Checked = AppState.configs.isCanhBaoFormat;
                StaticPool.SetValue(numScoreGHGomNhomNguoiLa, (decimal)AppState.configs.diemGHGomNhomDoiChieuKhac);
                chkTuoiGioiTinh.Checked = AppState.configs.isTuoiGioiTinh;
                chkHienKemAnhDK.Checked = AppState.configs.isHienKemAnhDangKy;
                chkDatNguongRiengChoMatRoNet.Checked = AppState.configs.isDatNguongRiengChoMatRoNet;
                panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
                chkFaceEmotion.Checked = AppState.configs.isFaceEmotion;
                chkFaceKhauTrang.Checked = AppState.configs.isFaceKhauTrangKinhRau;
           
                chkDaySuKienLenMQTT.Checked = AppState.configs.thongTinMQTTServer.isSuDungMQTT;

                StaticPool.SetValue(numGHSoHangDoiGuiDenAi, AppState.configs.gioiHanSoHangDoiGuiDenAi);
                StaticPool.SetValue(numGioiHanTongThoiGianAi, AppState.configs.gioiHanTongThoiGianNhanDang);
                #endregion

                #region xoa du lieu cu
                switch (AppState.configs.CheDoXoaDuLieu)
                {
                    case 0:
                        radKhongXoa.Checked = true;
                        break;
                    case 1:
                        radXoaTheoNgay.Checked = true;
                        break;
                    case 2:
                        radXoaTran.Checked = true;
                        break;
                }
                // Có thư mục mạng thì không xóa theo dung lượng (DriveInfo không đọc được UNC)
                radXoaTran.Enabled = !StorageFolders.CoThuMucMang(StorageFolders.All());
                if (!radXoaTran.Enabled && AppState.configs.CheDoXoaDuLieu == 2)
                {
                    AppState.configs.CheDoXoaDuLieu = 1;
                    radXoaTheoNgay.Checked = true;
                }

                StaticPool.SetValue(numSoNgayXoaDuLieuTuDong, AppState.configs.soNgayTuDongXoaDuLieu);
                if (AppState.configs.dungLuongXoaTran <= 0)
                    AppState.configs.dungLuongXoaTran = 1;

                StaticPool.SetValue(numDungLuongXoaTran, AppState.configs.dungLuongXoaTran);
                #endregion

                StaticPool.SetValue(numSoKMCanhBaoHienThi, AppState.configs.soKMCanhBaoHienThi);
                StaticPool.SetValue(numSoKMXuLyHienThi, AppState.configs.soKMXuLyHienThi);

                #region ai server
                StaticPool.SetValue(numCongServiceKhauTrang, AppState.configs.congServiceKhauTrang);

                txtAPIFaceIP.Text = AppState.configs.apiFaceIP;
                StaticPool.SetValue(numAPIFacePort, AppState.configs.apiFacePort);
                txtAPIFaceKey.Text = AppState.configs.apiFaceKey;
                if (!string.IsNullOrEmpty(AppState.configs.apiFacePath))
                    txtFacePath.Text = AppState.configs.apiFacePath;

                txtAPIFaceEmotionIP.Text = AppState.configs.apiFaceEmotionIP;
                StaticPool.SetValue(numAPIFaceEmotionPort, AppState.configs.apiFaceEmotionPort);
                txtAPIFaceEmotionKey.Text = AppState.configs.apiFaceEmotionKey;
                if (!string.IsNullOrEmpty(AppState.configs.apiFaceEmotionPath))
                    txtFaceEmotionPath.Text = AppState.configs.apiFaceEmotionPath;

                txtAPIHeadIP.Text = AppState.configs.apiHeadIP;
                StaticPool.SetValue(numAPIHeadPort, AppState.configs.apiHeadPort);
                txtAPIHeadKey.Text = AppState.configs.apiHeadKey;
                if (!string.IsNullOrEmpty(AppState.configs.apiHeadPath))
                    txtHeadPath.Text = AppState.configs.apiHeadPath;

                txtAPIVuKhiIP.Text = AppState.configs.apiVuKhiIP;
                StaticPool.SetValue(numAPIVuKhiPort, AppState.configs.apiVuKhiPort);
                txtAPIVuKhiKey.Text = AppState.configs.apiVuKhiKey;
                if (!string.IsNullOrEmpty(AppState.configs.apiVuKhiPath))
                    txtVuKhiPath.Text = AppState.configs.apiVuKhiPath;

                txtSigLIPIP.Text = AppState.configs.apiSigLIPIP;
                StaticPool.SetValue(numSigLIPPort, AppState.configs.apiSigLIPPort);
                txtSigLIPKey.Text = AppState.configs.apiSigLIPKey;

                txtAPIDanhNhauIP.Text = AppState.configs.apiDanhNhauIP;
                StaticPool.SetValue(numAPIDanhNhauPort, AppState.configs.apiDanhNhauPort);
                txtAPIDanhNhauKey.Text = AppState.configs.apiDanhNhauKey;
                if (!string.IsNullOrEmpty(AppState.configs.apiDanhNhauPath))
                    txtDanhNhauPath.Text = AppState.configs.apiDanhNhauPath;

                txtAPIPoseIP.Text = AppState.configs.apiPoseIP;
                StaticPool.SetValue(numAPIPosePort, AppState.configs.apiPosePort);
                txtAPIPoseKey.Text = AppState.configs.apiPoseKey;
                if (!string.IsNullOrEmpty(AppState.configs.apiPosePath))
                    txtPosePath.Text = AppState.configs.apiPosePath;

                txtAPIBienSoIP.Text = AppState.configs.apiBienSoIP;
                StaticPool.SetValue(numAPIBienSoPort, AppState.configs.apiBienSoPort);
                txtAPIBienSoKey.Text = AppState.configs.apiBienSoKey;
                if (!string.IsNullOrEmpty(AppState.configs.apiBienSoPath))
                    txtBienSoPath.Text = AppState.configs.apiBienSoPath;

                txtParIP.Text = AppState.configs.apiParIP;
                StaticPool.SetValue(numParPort, AppState.configs.apiParPort);
                txtParKey.Text = AppState.configs.apiParKey;
                if (!string.IsNullOrEmpty(AppState.configs.apiParPath))
                    txtParPath.Text = AppState.configs.apiParPath;
                #endregion

                #region đường dẫn VLC (xem video từ máy ghi hình)
                // đường dẫn lưu trong connections.json (mục machine); để trống thì tự tìm vlc.exe trong Program Files
                var ccVideo = STM_AnNinh.Core.Startup.DatabaseBootstrap.Current != null
                    ? STM_AnNinh.Core.Startup.DatabaseBootstrap.Current.Video
                    : null;
                txtDuongDanVlc.Text = ccVideo != null ? ccVideo.VlcPath : "";
                #endregion

                StaticPool.SetValue(numValCamera, Convert.ToDecimal(AppState.configs.rongPanelCamera));
   
                StaticPool.SetValue(numValDoiTuong, Convert.ToDecimal(AppState.configs.caoPanelDoiTuong));
                StaticPool.SetValue(numValKhuonMat, Convert.ToDecimal(AppState.configs.rongPanelKhuonMat));
                StaticPool.SetValue(numValBienSo, Convert.ToDecimal(AppState.configs.rongPanelBienSo));

                StaticPool.SetValue(numValDamDong, 100 - Convert.ToDecimal(AppState.configs.rongPanelBienSo) - Convert.ToDecimal(AppState.configs.rongPanelKhuonMat));

                // lưới video của máy xử lý này (tbl_machine_layouts)
                StaticPool.SetValue(numSoHangLuoi, AppState.configs.soHangLuoiCamera);
                StaticPool.SetValue(numSoCotLuoi, AppState.configs.soCotLuoiCamera);
                CapNhatGoiYLuoi();

                LoadStorageFolders();

                trackBar1_Scroll(null, null);
                trackBar2_Scroll(null, null);
                panel1.Visible = StaticPool.isCoAnNinh;
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }
        #endregion

        #region thông báo Email / Zalo / SMS
        // Ô tích = bật/tắt kênh (lưu trong CSDL: tbl_notify_channel_config, khóa "enabled"; máy gửi đọc để quyết định gửi).
        // Nút "Thiết lập" bên cạnh mở form cấu hình riêng của kênh đó; người nhận khai báo ở Dữ liệu → Người nhận cảnh báo.
        private void LoadNotifyChannelFlags()
        {
            try
            {
                var db = AppState.configs.db;
                chkSMS.Checked = NotifyConfigStore.IsEnabled(db, NotifyConfigStore.Sms);
                chkEmail.Checked = NotifyConfigStore.IsEnabled(db, NotifyConfigStore.Email);
                chkZalo.Checked = NotifyConfigStore.IsEnabled(db, NotifyConfigStore.Zalo);
                chkIoModule.Checked = NotifyConfigStore.IsEnabled(db, NotifyConfigStore.IoModule);
            }
            catch (Exception)
            {
                // Chưa kết nối được CSDL: không chặn mở form Tùy chọn.
            }
        }

        private void SaveNotifyChannelFlags()
        {
            try
            {
                var db = AppState.configs.db;
                NotifyConfigStore.SetEnabled(db, NotifyConfigStore.Sms, chkSMS.Checked);
                NotifyConfigStore.SetEnabled(db, NotifyConfigStore.Email, chkEmail.Checked);
                NotifyConfigStore.SetEnabled(db, NotifyConfigStore.Zalo, chkZalo.Checked);
                NotifyConfigStore.SetEnabled(db, NotifyConfigStore.IoModule, chkIoModule.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được bật/tắt kênh thông báo: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void chkSMS_CheckedChanged(object sender, EventArgs e) { btnSMS.Visible = chkSMS.Checked; }
        private void chkEmail_CheckedChanged(object sender, EventArgs e) { btnEmail.Visible = chkEmail.Checked; }
        private void chkZalo_CheckedChanged(object sender, EventArgs e) { btnZalo.Visible = chkZalo.Checked; }
        private void chkIoModule_CheckedChanged(object sender, EventArgs e) { btnIoModule.Visible = chkIoModule.Checked; }

        private void btnIoModule_Click(object sender, EventArgs e)
        {
            using (var frm = new frmIoAlertRelays()) frm.ShowDialog(this);
        }

        private void btnSMS_Click(object sender, EventArgs e)
        {
            using (var frm = new frmSmsSettings()) frm.ShowDialog(this);
        }

        private void btnEmail_Click(object sender, EventArgs e)
        {
            using (var frm = new frmEmailSettings()) frm.ShowDialog(this);
        }

        private void btnZalo_Click(object sender, EventArgs e)
        {
            using (var frm = new frmZaloSettings()) frm.ShowDialog(this);
        }
        #endregion

        #region form closing
        private void frmOption_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
        #endregion

        // trạng thái lúc mở form: chỉ đụng tới Task Scheduler khi người dùng đổi ô chọn
        bool autoStartEnabled;

        void SaveAutoStart()
        {
            if (chkAutoStartWithWindows.Checked == autoStartEnabled) return;
            try
            {
                AutoStart.Set(Edition.InstanceName, chkAutoStartWithWindows.Checked);
                // mục Run do bản cũ ghi (Windows không chạy được vì cần quyền quản trị): dọn đi
                SystemUntils.SetProgramStartWithWindows(Edition.InstanceName, false);
                autoStartEnabled = chkAutoStartWithWindows.Checked;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ReportText.T("Không đặt được tự khởi động cùng máy tính. ", "Could not change the start-up setting. ") + UserError.Text(ex),
                    StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkAutoStartWithWindows.Checked = autoStartEnabled;
            }
        }

        #region chia sẻ dữ liệu VMS
        bool vmsShareOpened;   // chỉ đọc CSDL khi người dùng mở tab

        // loại sự kiện của các tính năng đang bật trên máy này (features.json, và tùy chọn khẩu trang / kính)
        static List<string> EnabledVmsTypes()
        {
            var types = new List<string>();
            if (StaticPool.isCoKhuonMat) types.Add("khuon_mat");
            if (StaticPool.isCoKhuonMat && AppState.configs.isFaceKhauTrangKinhRau) types.Add("khautrang_kinhram");
            if (StaticPool.isCoBienSo) types.Add("bien_so");
            if (StaticPool.isCoKhoiChay) types.Add("khoi_chay");
            if (StaticPool.isCoVuKhi) types.Add("vu_khi");
            if (StaticPool.isCoDamDong) types.Add("dam_dong");
            if (StaticPool.isCoVungCam) types.Add("vung_cam");
            if (StaticPool.isCoNga) types.Add("nga");
            if (StaticPool.isCoNguoiRoiViTri) types.Add("roi_di");
            return types;
        }

        /// <summary>false: dữ liệu nhập sai hoặc không ghi được, form phải ở lại.</summary>
        bool SaveVmsShare()
        {
            if (!ucVmsShare.Loaded) return true;
            if (!ucVmsShare.ValidateInput())
            {
                tabElasticSearch.SelectedTab = tabVmsShare;
                return false;
            }
            try
            {
                bool settingsChanged;
                int cameras = ucVmsShare.SaveChanges(out settingsChanged);
                if (settingsChanged || cameras > 0)
                    ActivityLog.Record("config", "vms_share.update", "Cập nhật cấu hình chia sẻ dữ liệu VMS", permission: "system.option", detail: new { settingsChanged, changedCameras = cameras });
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không lưu được cấu hình chia sẻ VMS", ex);
                tabElasticSearch.SelectedTab = tabVmsShare;
                MessageBox.Show(this, ReportText.T("Không lưu được cấu hình chia sẻ dữ liệu VMS: ", "Could not save the VMS data sharing settings: ") + UserError.Text(ex),
                    tabVmsShare.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
        #endregion

        #region save setting
        private void btnSave_Click(object sender, EventArgs e)
        {            
            if (!SaveVmsShare())
            {
                DialogResult = DialogResult.None;   // nút Lưu mặc định đóng form
                return;
            }
            var settingsBefore = AppState.configs.SnapshotSettings();
            #region setting 1
            // khởi động cùng với windows
            SaveAutoStart();
            SaveNotifyChannelFlags();

            AppState.configs.timerNDKM = (int)numNDTDKhuonMat.Value;

            if (radKhongXoa.Checked)
                AppState.configs.CheDoXoaDuLieu = 0;
            else if (radXoaTheoNgay.Checked)
                AppState.configs.CheDoXoaDuLieu = 1;
            else if (radXoaTran.Checked)
                AppState.configs.CheDoXoaDuLieu = 2;

            AppState.configs.soNgayTuDongXoaDuLieu = (int)numSoNgayXoaDuLieuTuDong.Value;
            AppState.configs.dungLuongXoaTran = (int)numDungLuongXoaTran.Value;
            if (AppState.configs.dungLuongXoaTran > 100) //100gb
            {
                string tenOCung = DiskCleanup.DriveRootOf(Configuration.imageFolder);
                double fullspace = 0;
                if (DiskCleanup.CheckDungLuongFullOCung(tenOCung, ref fullspace))
                {
                    double half_FullSpace = fullspace / 2;
                    if (AppState.configs.dungLuongXoaTran > half_FullSpace)
                    {
                        MessageBox.Show(StaticPool.language != "en-US" ? "Dung lượng xóa tràn lớn hơn nửa dung lượng ổ cứng !!!" : "The overflow deletion capacity is larger than half of the hard drive capacity!!!");
                        AppState.configs.dungLuongXoaTran = (int)half_FullSpace;
                    }
                }
            }

            AppState.configs.soKMCanhBaoHienThi = (int)numSoKMCanhBaoHienThi.Value;
            AppState.configs.soKMXuLyHienThi = (int)numSoKMXuLyHienThi.Value;
            AppState.configs.congServiceKhauTrang = (int)numCongServiceKhauTrang.Value;

            AppState.configs.apiFaceIP = txtAPIFaceIP.Text;
            AppState.configs.apiFacePort = (int)numAPIFacePort.Value;
            AppState.configs.apiFaceKey = txtAPIFaceKey.Text;
            AppState.configs.apiFacePath = txtFacePath.Text;

            AppState.configs.apiFaceEmotionIP = txtAPIFaceEmotionIP.Text;
            AppState.configs.apiFaceEmotionPort = (int)numAPIFaceEmotionPort.Value;
            AppState.configs.apiFaceEmotionKey = txtAPIFaceEmotionKey.Text;
            AppState.configs.apiFaceEmotionPath = txtFaceEmotionPath.Text;

            AppState.configs.apiHeadIP = txtAPIHeadIP.Text;
            AppState.configs.apiHeadPort = (int)numAPIHeadPort.Value;
            AppState.configs.apiHeadKey = txtAPIHeadKey.Text;
            AppState.configs.apiHeadPath = txtHeadPath.Text;

            AppState.configs.apiVuKhiIP = txtAPIVuKhiIP.Text;
            AppState.configs.apiVuKhiPort = (int)numAPIVuKhiPort.Value;
            AppState.configs.apiVuKhiKey = txtAPIVuKhiKey.Text;
            AppState.configs.apiVuKhiPath = txtVuKhiPath.Text;

            AppState.configs.apiSigLIPIP = txtSigLIPIP.Text;
            AppState.configs.apiSigLIPPort = (int)numSigLIPPort.Value;
            AppState.configs.apiSigLIPKey = txtSigLIPKey.Text;

            AppState.configs.apiDanhNhauIP = txtAPIDanhNhauIP.Text;
            AppState.configs.apiDanhNhauPort = (int)numAPIDanhNhauPort.Value;
            AppState.configs.apiDanhNhauKey = txtAPIDanhNhauKey.Text;
            AppState.configs.apiDanhNhauPath = txtDanhNhauPath.Text;

            AppState.configs.apiPoseIP = txtAPIPoseIP.Text;
            AppState.configs.apiPosePort = (int)numAPIPosePort.Value;
            AppState.configs.apiPoseKey = txtAPIPoseKey.Text;
            AppState.configs.apiPosePath = txtPosePath.Text;

            AppState.configs.apiBienSoIP = txtAPIBienSoIP.Text;
            AppState.configs.apiBienSoPort = (int)numAPIBienSoPort.Value;
            AppState.configs.apiBienSoKey = txtAPIBienSoKey.Text;
            AppState.configs.apiBienSoPath = txtBienSoPath.Text;

            AppState.configs.apiParIP = txtParIP.Text;
            AppState.configs.apiParPort = (int)numParPort.Value;
            AppState.configs.apiParKey = txtParKey.Text;
            AppState.configs.apiParPath = txtParPath.Text;

            AppState.configs.ipMayTinh = txtIPMayTinh.Text;
            AppState.configs.rongPanelCamera = (double)numValCamera.Value;
            AppState.configs.rongPanelBienSo = (double)numValBienSo.Value;            
            AppState.configs.caoPanelDoiTuong = (double)numValDoiTuong.Value;
            AppState.configs.rongPanelKhuonMat = (double)numValKhuonMat.Value;
            AppState.configs.soHangLuoiCamera = (int)numSoHangLuoi.Value;
            AppState.configs.soCotLuoiCamera = (int)numSoCotLuoi.Value;
            #endregion

            #region các giá trị trong Option

            AppState.configs.mapServerUrl = txtMapServerUrl.Text.Trim();
            AppState.configs.googleMapsApiKey = txtGoogleApiKey.Text.Trim();
            AppState.configs.mapProvider = radMapOffline.Checked ? "offline" : "google";
            AppState.configs.soBanGhiPhanTrang = (int)numSoBanGhiPhanTrang.Value;
            AppState.configs.thoiGianHienCanhBaoPopup = (int)numTGDemNguocCanhBao.Value;
            AppState.configs.hienThiPopup = chkHienThiPopup.Checked;
            AppState.configs.phatAmThanh = chkPhatAmThanh.Checked;
            AppState.configs.amThanhCanhBao = txtAmThanhCanhBao.Text.Trim();

            AppState.configs.tgGomNhom = (int)numTGGomNhom.Value;
            AppState.configs.gioiHanSoHangDoiGuiDenAi = (int)numGHSoHangDoiGuiDenAi.Value;
            AppState.configs.gioiHanTongThoiGianNhanDang = (int)numGioiHanTongThoiGianAi.Value;

            AppState.configs.nguongScoreThapNhat = (double)numNguongScoreThapNhat.Value;
            AppState.configs.nguongScoreCaoNhat = (double)numNguongScoreCaoNhat.Value;
            AppState.configs.nguongChonTrackbarDoiChieu = (int)trackBar1.Value;
            AppState.configs.nguongChonTrackbarDoiChieu2 = (int)trackBar2.Value;
            AppState.configs.isDatNguongRiengChoMatRoNet = chkDatNguongRiengChoMatRoNet.Checked;
            AppState.configs.doRongKMNguong2 = (int)numDoRongKMNguong2.Value;

            AppState.configs.ghKetQuaTrongElasticSearch = (int)numGHKetQuaTrongElasticSearch.Value;
            AppState.configs.soThangLuuDuLieuFaceSearch = (int)numSoThangLuuDuLieuFaceSearch.Value;
            AppState.configs.isGomNhomDoiChieuGiong = chkGomNhomDoiChieuGiong.Checked;
            AppState.configs.isGomNhomDoiChieuKhac = chkGomNhomDoiChieuKhac.Checked;
            AppState.configs.isCanhBaoFormat = chkCanhBaoFormat.Checked;
            AppState.configs.diemGHGomNhomDoiChieuKhac = (double)numScoreGHGomNhomNguoiLa.Value;
            AppState.configs.isTuoiGioiTinh = chkTuoiGioiTinh.Checked;
            AppState.configs.isHienKemAnhDangKy = chkHienKemAnhDK.Checked;
            AppState.configs.isFaceEmotion = chkFaceEmotion.Checked;
            AppState.configs.isFaceKhauTrangKinhRau = chkFaceKhauTrang.Checked;
   
            AppState.configs.thongTinMQTTServer.isSuDungMQTT = chkDaySuKienLenMQTT.Checked;
            #endregion

            #region đường dẫn VLC
            // chỉ đổi khi khác giá trị đang chạy: lưu xong áp dụng luôn cho lần phát video kế tiếp
            var ccVlc = STM_AnNinh.Core.Startup.DatabaseBootstrap.Current;
            if (ccVlc != null)
            {
                string vlcMoi = txtDuongDanVlc.Text.Trim();
                if (ccVlc.Video == null) ccVlc.Video = new STM_AnNinh.Core.Stores.VideoPlaybackConfig();
                if (ccVlc.Video.VlcPath != vlcMoi)
                {
                    ccVlc.Video.VlcPath = vlcMoi;
                    STM_AnNinh.Core.Stores.ConnectionConfigStore.Save(ccVlc);
                    ActivityLog.Record("config", "system.option.vlc", "Cập nhật đường dẫn VLC", permission: "system.option", detail: new { vlcPath = vlcMoi });
                }
            }
            else
            {
                MessageBox.Show(ReportText.T("Chưa có cấu hình kết nối nên chưa lưu được đường dẫn VLC.", "There is no connection configuration yet, so the VLC path could not be saved."),
                    StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            #endregion

            if (!ApplyStorageFolders()) return;

            // Có thư mục mạng thì không xóa theo dung lượng: DriveInfo không đọc được UNC,
            // buộc về xóa theo ngày (luôn làm được trên mạng) để tránh mất/kẹt cấu hình.
            if (AppState.configs.CheDoXoaDuLieu == 2 && StorageFolders.CoThuMucMang(StorageFolders.All()))
            {
                AppState.configs.CheDoXoaDuLieu = 1;
                radXoaTran.Checked = false;
                radXoaTheoNgay.Checked = true;
                MessageBox.Show(StaticPool.language == "en-US" ? "A network storage folder is used, so capacity-based cleanup is disabled and daily cleanup is used instead." : "Đang dùng thư mục lưu qua mạng nên chế độ xóa theo dung lượng đã tắt, chuyển sang xóa theo ngày.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // update database
            AppState.configs.SaveAppSettingFile();            
            AppState.configs.UpdateOption();

            AppState.configs.logoCompanyImage = ImageService.resizeImage((Bitmap)picCompanyLogo.Image, 320, 240);
            AppState.configs.UpdateCompanyInfo(txtCompanyName.Text, txtCompanyAddress.Text, txtTel.Text, txtWebsite.Text, picCompanyLogo.Image, txtCompanyNameReport.Text, txtCompanyAddressReport.Text);

            AppState.configs.UpdateCapNhapThongTin();
            ActivityLog.Record("config", "system.option.update", "Cập nhật tùy chọn hệ thống", permission: "system.option", detail: new { changes = ActivityLog.Diff(settingsBefore, AppState.configs.SnapshotSettings()) });
        }        
        #endregion

        #region thư mục lưu ảnh, video
        // danh sách đang sửa trên form, chỉ áp dụng khi bấm Lưu; phần tử đầu là thư mục mặc định
        List<string> storageFolders = new List<string>();

        void LoadStorageFolders()
        {
            storageFolders = StorageFolders.All();
            ShowStorageFolders();
        }

        void ShowStorageFolders()
        {
            var selections = AppState.configs.cameras.Select(c => StorageFolders.SelectedBy(c.GPS)).ToList();
            lvStorageFolders.Items.Clear();
            for (int i = 0; i < storageFolders.Count; i++)
            {
                string folder = storageFolders[i];
                int cameras = selections.Count(s => s == "" ? i == 0 : StorageFolders.Same(s, folder));
                var item = new ListViewItem(StorageFolders.Normalize(folder));
                string may = StorageFolders.MayCua(folder);
                if (may != "" && !UncCredentials.CoChoMay(may))
                    item.SubItems.Add("(chưa có tài khoản máy lưu)");
                else
                    item.SubItems.Add(FreeSpaceText(folder));
                item.SubItems.Add(cameras.ToString());
                item.SubItems.Add(i == 0 ? "✓" : "");
                lvStorageFolders.Items.Add(item);
            }

            lvStorageFolders_SelectedIndexChanged(null, null);
        }

        static string FreeSpaceText(string folder)
        {
            if (StorageFolders.LaDuongDanMang(folder))
                return StaticPool.language == "en-US" ? "Network folder" : "Thư mục mạng";
            double free = 0;
            if (!DiskCleanup.CheckDungLuongFreeOCung(DiskCleanup.DriveRootOf(folder), ref free))
                return StaticPool.language == "en-US" ? "Drive not available" : "Không thấy ổ đĩa";
            return free.ToString("N1") + " GB";
        }

        private void lvStorageFolders_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = lvStorageFolders.SelectedIndices.Count > 0 ? lvStorageFolders.SelectedIndices[0] : -1;
            btnRemoveStorageFolder.Enabled = btnSetDefaultStorage.Enabled = i > 0;
        }

        private void btnAddStorageFolder_Click(object sender, EventArgs e)
        {
            bool en = StaticPool.language == "en-US";
            string folder;
            // Designer không làm được: đường dẫn UNC nhập tay dạng \\IP\Share\DuLieuAnh thì FolderBrowserDialog
            // không chọn được; chỉ thêm đường chọn tay, đường chọn trong Explorer vẫn giữ nguyên.
            if (MessageBox.Show(en ? "Choose a folder on this computer, or enter a network path (\\\\IP\\\\Share\\\\Folder)?" : "Chọn thư mục trên máy này, hoặc nhập đường dẫn mạng (\\\\IP\\\\Share\\\\Thư mục)?",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.No)
            {
                folder = NhapDuongDanMang(en);
                if (folder == null) return;
            }
            else
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    dialog.Description = en ? "Choose a folder to store images and videos" : "Chọn thư mục để lưu ảnh, video";
                    dialog.ShowNewFolderButton = true;
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    folder = dialog.SelectedPath;
                }
            }

            folder = StorageFolders.Normalize(folder);
            string problem = StorageFolderProblem(folder, en);
            if (problem != null) { MessageBox.Show(problem); return; }

            // Thư mục mạng cần tài khoản của máy lưu: nhập một lần, lưu mã hóa; kết nối lại tự động sau đó.
            if (StorageFolders.LaDuongDanMang(folder))
            {
                TaiKhoanMang tkMang;
                if (!LuuTaiKhoanMayLuu(folder, en, out tkMang)) return;
            }

            storageFolders.Add(folder);
            ShowStorageFolders();
        }

        /// <summary>Nhập tay đường dẫn UNC \\IP\Share\Thư mục (ví dụ \\192.168.1.20\DuLieuAnh\Cam1).</summary>
        string NhapDuongDanMang(bool en)
        {
            using (var form = new Form { Text = en ? "Network folder" : "Thư mục mạng", FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(460, 120) })
            {
                var lbl = new Label { Text = en ? "Path (\\\\IP\\\\Share\\\\Folder):" : "Đường dẫn (\\\\IP\\\\Share\\\\Thư mục):", AutoSize = true, Location = new Point(12, 12) };
                var txt = new TextBox { Location = new Point(12, 34), Size = new Size(430, 24), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top };
                var btnOk = new Button { Text = "OK", Location = new Point(300, 72), Size = new Size(80, 30), DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = en ? "Cancel" : "Hủy", Location = new Point(388, 72), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
                form.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
                form.AcceptButton = btnOk; form.CancelButton = btnCancel;
                if (form.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(txt.Text)) return null;
                string value = StorageFolders.Normalize(txt.Text.Trim());
                if (!StorageFolders.LaDuongDanMang(value)) { MessageBox.Show(en ? "Enter a network path like \\\\192.168.1.20\\\\DuLieuAnh\\\\Cam1." : "Hãy nhập đường dẫn mạng dạng \\\\192.168.1.20\\\\DuLieuAnh\\\\Cam1."); return null; }
                return value;
            }
        }

        /// <summary>
        /// Nhập và lưu tài khoản cho máy của thư mục mạng. Trả về false nếu hủy hoặc kiểm tra kết nối thất bại.
        /// Mật khẩu chỉ lưu mã hóa (DbSecrets qua TaiKhoanMang); form không hiện lại mật khẩu cũ.
        /// </summary>
        bool LuuTaiKhoanMayLuu(string folder, bool en, out TaiKhoanMang tkMang)
        {
            tkMang = null;
            string may, share;
            if (!StorageFolders.ChiaUNC(folder, out may, out share)) return true;
            TaiKhoanMang hienTai = UncCredentials.LayChoMay(folder);
            using (var form = new Form { Text = en ? "Storage machine account" : "Tài khoản máy lưu " + may, FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(460, 170) })
            {
                var lblGhiChu = new Label { Text = en ? "Enter the account on the storage machine for \\\\" + may + "\\" + share + ". It is saved once (encrypted) and used to reconnect automatically." : "Nhập tài khoản trên máy lưu \\\\" + may + "\\" + share + ". Chỉ nhập một lần, lưu mã hóa và tự kết nối lại sau đó.", AutoSize = true, Location = new Point(12, 12), MaximumSize = new Size(430, 0) };
                var lblTk = new Label { Text = en ? "Username:" : "Tài khoản:", AutoSize = true, Location = new Point(12, 54) };
                var txtTk = new TextBox { Location = new Point(150, 52), Size = new Size(280, 24), Text = hienTai != null ? hienTai.TaiKhoan : "" };
                var lblMk = new Label { Text = en ? "Password:" : "Mật khẩu:", AutoSize = true, Location = new Point(12, 88) };
                var txtMk = new TextBox { Location = new Point(150, 86), Size = new Size(280, 24), PasswordChar = '*' };
                var btnOk = new Button { Text = en ? "Save and test" : "Lưu và kiểm tra", Location = new Point(230, 122), Size = new Size(110, 30), DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = en ? "Cancel" : "Hủy", Location = new Point(348, 122), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
                form.Controls.AddRange(new Control[] { lblGhiChu, lblTk, txtTk, lblMk, txtMk, btnOk, btnCancel });
                form.AcceptButton = btnOk; form.CancelButton = btnCancel;
                if (form.ShowDialog(this) != DialogResult.OK) return false;
                if (string.IsNullOrWhiteSpace(txtTk.Text)) { MessageBox.Show(en ? "Enter the storage machine account." : "Hãy nhập tài khoản máy lưu."); return false; }
                string loi = UncCredentials.KetNoi(may, share, txtTk.Text.Trim(), txtMk.Text);
                if (loi != null) { MessageBox.Show((en ? "Could not connect: " : "Không kết nối được: ") + loi, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
                string loiGhi = StorageFolders.KiemTraGhiDuoc(folder);
                if (loiGhi != null) { MessageBox.Show((en ? "Connected but cannot write to the folder: " : "Đã kết nối nhưng không ghi được vào thư mục: ") + loiGhi, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
                tkMang = new TaiKhoanMang { May = may, TaiKhoan = txtTk.Text.Trim(), MatKhauMaHoa = DbSecrets.Protect(txtMk.Text), MatKhauRo = txtMk.Text };
                UncCredentials.DatChoMay(tkMang);
                return true;
            }
        }

        /// <summary>Lý do không thêm được thư mục này; null là thêm được.</summary>
        string StorageFolderProblem(string folder, bool en)
        {
            if (!StorageFolders.LaThuMucTrongShare(folder))
                return StorageFolders.LaDuongDanMang(folder)
                    ? (en ? "Enter a folder inside a share, e.g. \\\\IP\\\\Share\\\\DuLieuAnh." : "Hãy chọn thư mục nằm trong share, ví dụ \\\\IP\\\\Share\\\\DuLieuAnh.")
                    : (en ? "Choose a folder inside the drive, not the drive itself." : "Hãy chọn một thư mục trong ổ, không chọn cả ổ đĩa.");
            foreach (string existing in storageFolders.Select(StorageFolders.Normalize))
            {
                if (StorageFolders.Same(existing, folder))
                    return en ? "This folder is already in the list." : "Thư mục này đã có trong danh sách.";
                string a = existing + "\\", b = folder + "\\";
                if (a.StartsWith(b, StringComparison.OrdinalIgnoreCase) || b.StartsWith(a, StringComparison.OrdinalIgnoreCase))
                    return (en ? "Storage folders cannot be inside one another:\n" : "Các thư mục lưu không được nằm lồng trong nhau:\n") + existing;
            }
            return null;
        }


        private void btnRemoveStorageFolder_Click(object sender, EventArgs e)
        {
            if (lvStorageFolders.SelectedIndices.Count == 0 || lvStorageFolders.SelectedIndices[0] == 0) return;
            string folder = storageFolders[lvStorageFolders.SelectedIndices[0]];
            bool en = StaticPool.language == "en-US";

            var users = AppState.configs.cameras
                .Where(c => { string s = StorageFolders.SelectedBy(c.GPS); return s != "" && StorageFolders.Same(s, folder); })
                .Select(c => "- Camera " + c.ID + (string.IsNullOrEmpty(c.LaneLocation) ? "" : " (" + c.LaneLocation + ")"))
                .ToList();
            if (users.Count > 0)
            {
                MessageBox.Show((en ? "These cameras are saving to this folder. Pick another folder for them first:" : "Các camera sau đang lưu vào thư mục này. Hãy chọn thư mục khác cho chúng trước:")
                    + Environment.NewLine + string.Join(Environment.NewLine, users));
                return;
            }
            string question = en
                ? "Remove " + folder + " from the list?\nFiles on disk are kept, but this folder will no longer be cleaned up automatically."
                : "Bỏ " + folder + " khỏi danh sách?\nFile trên đĩa vẫn giữ nguyên, nhưng thư mục này sẽ không còn được tự động xóa dữ liệu cũ.";
            if (MessageBox.Show(question, "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            storageFolders.Remove(folder);
            ShowStorageFolders();
        }

        private void btnSetDefaultStorage_Click(object sender, EventArgs e)
        {
            if (lvStorageFolders.SelectedIndices.Count == 0 || lvStorageFolders.SelectedIndices[0] == 0) return;
            int i = lvStorageFolders.SelectedIndices[0];
            string folder = storageFolders[i];
            storageFolders.RemoveAt(i);
            storageFolders.Insert(0, folder);
            ShowStorageFolders();
        }

        /// <summary>Đưa danh sách trên form vào cấu hình. false = chưa áp dụng được, không lưu tiếp.</summary>
        bool ApplyStorageFolders()
        {
            if (storageFolders.Count == 0) return true;   // form chưa nạp được danh sách: giữ cấu hình cũ
            try
            {
                foreach (string folder in storageFolders.Skip(1))
                    if (!StorageFolders.All().Any(f => StorageFolders.Same(f, folder)))
                        Directory.CreateDirectory(folder);

                string newDefault = storageFolders[0];
                if (!StorageFolders.Same(newDefault, Configuration.imageFolder))
                {
                    var onDisk = STM_AnNinh.Core.Stores.ConnectionConfigStore.Load();
                    if (onDisk == null) throw new InvalidOperationException("appsettings.json");
                    // Thư mục mặc định UNC cần tài khoản của máy lưu; nhập một lần rồi lưu vào mục machine của appsettings.json
                    if (StorageFolders.LaDuongDanMang(newDefault))
                    {
                        TaiKhoanMang tkMang;
                        if (!LuuTaiKhoanMayLuu(newDefault, StaticPool.language == "en-US", out tkMang))
                            return false;
                        onDisk.ImageFolder = newDefault;
                        onDisk.ShareCredential = tkMang != null ? new STM_AnNinh.Core.Stores.ShareCredentialConfig
                        {
                            May = tkMang.May,
                            TaiKhoan = tkMang.TaiKhoan,
                            PasswordProtected = STM.Shared.Security.MasterKey.Protect(tkMang.MatKhauRo, STM_AnNinh.Core.Stores.ConnectionConfigStore.FilePath),
                        } : null;
                    }
                    else
                    {
                        Directory.CreateDirectory(newDefault);
                        onDisk.ImageFolder = newDefault;
                        onDisk.ShareCredential = null;
                    }
                    STM_AnNinh.Core.Stores.ConnectionConfigStore.Save(onDisk);
                    Configuration.imageFolder = newDefault;
                }
                AppState.configs.storageFolders = StorageFolders.Join(storageFolders.Skip(1));
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Storage, "Không lưu được danh sách thư mục lưu ảnh", ex);
                MessageBox.Show((StaticPool.language == "en-US" ? "Could not save the storage folders: " : "Không lưu được thư mục lưu trữ: ") + UserError.Text(ex));
                return false;
            }
        }
        #endregion

        private void radMap_CheckedChanged(object sender, EventArgs e)
        {
            txtMapServerUrl.Visible = btnTestMapServer.Visible = lblMapTestResult.Visible = radMapOffline.Checked;
            txtGoogleApiKey.Visible = lblGoogleApiKey.Visible = radMapGoogle.Checked;
        }

        private async void btnTestMapServer_Click(object sender, EventArgs e)
        {
            bool en = StaticPool.language == "en-US";
            btnTestMapServer.Enabled = false;
            lblMapTestResult.ForeColor = Color.Black;
            lblMapTestResult.Text = en ? "Checking..." : "Đang kiểm tra...";
            string error = await MapServer.CheckAsync(txtMapServerUrl.Text);
            if (IsDisposed) return;
            lblMapTestResult.ForeColor = error == null ? Color.Green : Color.Firebrick;
            lblMapTestResult.Text = error == null ? (en ? "Map server is reachable." : "Lấy được bản đồ.") : (en ? "Failed: " : "Không được: ") + error;
            btnTestMapServer.Enabled = true;
        }

        #region company info
        private void btnOpenLogoFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                picCompanyLogo.Image = Image.FromFile(openFileDialog.FileName);
            }
        }
        #endregion

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabElasticSearch.SelectedTab == tabVmsShare && !vmsShareOpened)
            {
                vmsShareOpened = true;
                ucVmsShare.LoadData(AppState.configs.db, DatabaseBootstrap.Current.MachineId, STM_AnNinh.Core.Video.EventVideoPlayer.GetVmsDb, EnabledVmsTypes());
            }
        }

        private void label37_DoubleClick(object sender, EventArgs e)
        {
            panelGioiHanDiemDoiChieu.Visible = !panelGioiHanDiemDoiChieu.Visible;
        }

        private void trackBar1_MouseUp(object sender, MouseEventArgs e)
        {
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac= (trackBar1.Value * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar1, 53);
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar1.Value * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }

        private void btnDiemMacDinh2_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar2, 57);
            lblNguongChinhXac2.Text = trackBar2.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar2.Value * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            lblScoreQuydoi2.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }

        private void chkDatNguongRiengChoMatRoNet_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac2.Text = trackBar2.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar2.Value * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            lblScoreQuydoi2.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] "; 
        }

        private void btnFaceKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIFaceIP.Text + ":" + numAPIFacePort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = ImageService.sendGet(server_path).Trim('"');
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    AppState.configs.apiFaceKey = TextCrypto.Encrypt(key);
                    txtAPIFaceKey.Text = AppState.configs.apiFaceKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void numLuoiVideo_ValueChanged(object sender, EventArgs e)
        {
            CapNhatGoiYLuoi();
        }

        // số ô của lưới và cảnh báo khi số camera đang bật nhiều hơn số ô
        private void CapNhatGoiYLuoi()
        {
            int soO = (int)(numSoHangLuoi.Value * numSoCotLuoi.Value);
            int dangBat = 0;
            for (int i = 0; i < AppState.configs.cameras.Count; i++)
                if (AppState.configs.cameras[i].Enable)
                    dangBat++;
            // vượt số ô: camera thừa không chạy
            bool tiengAnh = StaticPool.language == "en-US";
            lblSoOLuoi.Text = (tiengAnh ? "Max" : "Tối đa") + Environment.NewLine + soO + " camera" +
                              (dangBat > soO ? Environment.NewLine + (tiengAnh ? "(" + dangBat + " on)" : "(đang bật " + dangBat + ")") : "");
            lblSoOLuoi.ForeColor = dangBat > soO ? Color.Firebrick : SystemColors.GrayText;
        }

        private void btnMacDinh_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(numValCamera, (decimal)18);
            StaticPool.SetValue(numValDoiTuong, (decimal)20);
            StaticPool.SetValue(numValKhuonMat, 30);
            StaticPool.SetValue(numValBienSo, 30);
            StaticPool.SetValue(numValDamDong, 30);
        }

        private void btnFaceEmotionKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIFaceEmotionIP.Text + ":" + numAPIFaceEmotionPort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = ImageService.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    AppState.configs.apiFaceEmotionKey = TextCrypto.Encrypt(key);
                    txtAPIFaceEmotionKey.Text = AppState.configs.apiFaceEmotionKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnHeadKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIHeadIP.Text + ":" + numAPIHeadPort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = ImageService.sendGet(server_path).Trim('"');
                if (retStr != "")
                {
                    string key = "ToiYeuBB_AINX=" + retStr.ToUpper();
                    AppState.configs.apiHeadKey = TextCrypto.Encrypt(key);
                    txtAPIHeadKey.Text = AppState.configs.apiHeadKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnVuKhiKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIVuKhiIP.Text + ":" + numAPIVuKhiPort.Value.ToString() + "/getMacActive";

                // Goi len server va tra ve ket qua                
                string retStr = ImageService.sendGet(server_path);
                if (retStr != "")
                {
                    retStr = retStr.Replace("\"", "");
                    string key = "ToiYeuBB_AIKC=" + retStr.ToUpper();
                    AppState.configs.apiVuKhiKey = TextCrypto.Encrypt(key);
                    txtAPIVuKhiKey.Text = AppState.configs.apiVuKhiKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnDanhNhauKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIDanhNhauIP.Text + ":" + numAPIDanhNhauPort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = ImageService.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    AppState.configs.apiDanhNhauKey = TextCrypto.Encrypt(key);
                    txtAPIDanhNhauKey.Text = AppState.configs.apiDanhNhauKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnPoseKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIPoseIP.Text + ":" + numAPIPosePort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = ImageService.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    AppState.configs.apiPoseKey = TextCrypto.Encrypt(key);
                    txtAPIPoseKey.Text = AppState.configs.apiPoseKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnSigLIPTest_Click(object sender, EventArgs e)
        {
            // Kết quả hiện ở lblSigLIPTestResult, không gán Text cho btnSigLIPTest:
            // nút là IconButton 34x25 chỉ chứa icon, gán Text dài sẽ tràn khỏi nút.
            bool en = StaticPool.language == "en-US";
            btnSigLIPTest.Enabled = false;
            lblSigLIPTestResult.ForeColor = SystemColors.GrayText;
            lblSigLIPTestResult.Text = en ? "Checking..." : "Đang kiểm tra...";
            bool ok = false;
            string thongTin = "";
            try
            {
                string ret = ImageService.sendGet("http://" + txtSigLIPIP.Text + ":" + numSigLIPPort.Value + "/health");
                var j = string.IsNullOrEmpty(ret) ? null : Newtonsoft.Json.Linq.JObject.Parse(ret);
                ok = j != null && (string)j["message"] == "ok";
                if (j != null)
                    thongTin = ((string)j["gpu"] ?? (string)j["device"] ?? "") + (ok ? "" : " - " + (string)j["message"]);
            }
            catch (Exception ex) { thongTin = UserError.Text(ex); }
            lblSigLIPTestResult.ForeColor = ok ? Color.Green : Color.Firebrick;
            lblSigLIPTestResult.Text = (ok ? (en ? "Connected" : "Kết nối OK") : (en ? "Cannot connect" : "Không kết nối được"))
                + (string.IsNullOrEmpty(thongTin) ? "" : " (" + thongTin.Trim() + ")");
            btnSigLIPTest.Enabled = true;
        }
        private void btnParKey_Click(object sender, EventArgs e)
        {
            // Giống mọi btn*Key_Click khác: gọi /getMacActive, mã hóa "ToiYeuBienBac=" + MAC.
            try
            {
                string server_path = "http://" + txtParIP.Text + ":" + numParPort.Value.ToString() + "/getMacActive";
                string retStr = ImageService.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    AppState.configs.apiParKey = TextCrypto.Encrypt(key);
                    txtParKey.Text = AppState.configs.apiParKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnBrowseParPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "EXE file|*.exe";
            if (ofd.ShowDialog() == DialogResult.OK)
                txtParPath.Text = ofd.FileName;
        }

        private void btnBienSoKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIBienSoIP.Text + ":" + numAPIBienSoPort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = ImageService.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    AppState.configs.apiBienSoKey = TextCrypto.Encrypt(key);
                    txtAPIBienSoKey.Text = AppState.configs.apiBienSoKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void label37_Click(object sender, EventArgs e)
        {
        }

        private void numValCamera_ValueChanged(object sender, EventArgs e)
        {
        }

        private void btnChonVlc_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Filter = "vlc.exe|vlc.exe|Chương trình (*.exe)|*.exe" })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    txtDuongDanVlc.Text = dlg.FileName;
            }
        }

        private void btnBrowseFacePath_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "EXE file|*.exe";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFacePath.Text = ofd.FileName;
            }
        }

        private void btnBrowseEmotionPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "EXE file|*.exe";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFaceEmotionPath.Text = ofd.FileName;
            }
        }

        private void btnBrowsDanhNhauPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "EXE file|*.exe";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtDanhNhauPath.Text = ofd.FileName;
            }
        }

        private void btnBrowsePosePath_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "EXE file|*.exe";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtPosePath.Text = ofd.FileName;
            }
        }

        private void btnBrowseBienSoPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "EXE file|*.exe";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtBienSoPath.Text = ofd.FileName;
            }
        }

        private void btnBrowseHeadPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "EXE file|*.exe";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtHeadPath.Text = ofd.FileName;
            }
        }

        private void btnBrowseVuKhiPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "EXE file|*.exe";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtVuKhiPath.Text = ofd.FileName;
            }
        }

        private void btnTestSound_Click(object sender, EventArgs e)
        {
            // thử đúng file đang chọn trên form (chưa cần bấm Lưu)
            string tuChon = txtAmThanhCanhBao.Text.Trim();
            UiHelper.PlaySoundFile(tuChon.Length > 0 && System.IO.File.Exists(tuChon)
                ? tuChon
                : System.IO.Path.Combine(Application.StartupPath, "sound", "redalert.wav"));
        }

        private void btnChonAmThanh_Click(object sender, EventArgs e)
        {
            // dùng hộp chọn file có sẵn trong Designer (bộ lọc *.wav); xóa trắng ô = quay về âm thanh mặc định
            openFileDialog1.FileName = "";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                txtAmThanhCanhBao.Text = openFileDialog1.FileName;
        }
    }
}
