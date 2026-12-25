using System;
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
using System.Runtime.InteropServices;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Windows.Controls.Primitives;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Setup.Notifications;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Storage;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Maps;

namespace STM_KhaiThac_AnNinh.Forms.Setup.General
{
    public partial class tblOption : Form
    {
        public bool isCoThayDoi = false;

        #region constructor
        public tblOption()
        {
            InitializeComponent();
            Lang.Apply(this);

            // bảng service trên tab "Thông tin máy chủ" (giống app Avigilon): chữ tiếng Anh khi chạy giao diện tiếng Anh
            if (StaticPool.language == "en-US")
            {
                lblServiceSection.Text = "Recognition by feature";
                lblColIP.Text = "Server IP";
                lblColPort.Text = "Port";
                lblColKey.Text = "Activation key";
                lblSvcFace.Text = "Face recognition";
                tabFace.Text = "AI face";
                toolTip1.SetToolTip(btnFaceKey, "Get key from the service");
                chkZalo.Text = "Send alerts via Zalo";
                hdr_grpMap.Text = "Map";
                radMapOffline.Text = "Custom";
                lblGoogleApiKey.Text = "Google Maps API key, needs internet";
                btnTestMapServer.Text = "Test";
                lblMapTestResult.Text = "Map server on the LAN, e.g. http://192.168.1.115:15020";
            }
        }
        #endregion

        #region close
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region chọn file VLC
        private void btnChonVlc_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "vlc.exe|vlc.exe|Chương trình (*.exe)|*.exe";
                ofd.Title = "Chọn đường dẫn VLC";
                // đường dẫn hiện tại nếu có thì mở thẳng thư mục chứa
                string hienTai = (txtDuongDanVLC.Text ?? "").Trim();
                if (hienTai.Length > 0 && System.IO.File.Exists(hienTai))
                    ofd.InitialDirectory = System.IO.Path.GetDirectoryName(hienTai);
                if (ofd.ShowDialog(this) == DialogResult.OK)
                    txtDuongDanVLC.Text = ofd.FileName;
            }
        }
        #endregion

        #region form load
        private void frmOption_Load(object sender, EventArgs e)
        {
            try
            {


                // permission to save settings
                btnSave.Enabled = AccessManager.currentUser.Has("system.option");

                //// cho phép người sử dụng thu nhỏ chương trình xuống khay hệ thống

                #region company info
                groupBoxCompany.Enabled = StaticPool.isMaster;
                txtCompanyName.ReadOnly = txtCompanyAddress.ReadOnly = StaticPool.isDemo;
                btnOpenLogoFile.Enabled = !StaticPool.isDemo;
                // nhập rỗng thì lưu rỗng và hiển thị rỗng (không tự điền giá trị mặc định)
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

                StaticPool.SetValue(numSoBanGhiPhanTrang, AppState.configs.soBanGhiPhanTrang);
                StaticPool.SetValue(numSoKhuonMatPhanTrang, AppState.configs.soKhuonMatPhanTrang);

                StaticPool.SetValue(numTGGomNhom, AppState.configs.tgGomNhom);
                chkLuuKMKhongCoDacTrung.Checked = AppState.configs.isLuuKMKhongCoDacTrung;
        
                StaticPool.SetValue(numNguongScoreThapNhat, (decimal)AppState.configs.nguongScoreThapNhat);
                StaticPool.SetValue(numNguongScoreCaoNhat, (decimal)AppState.configs.nguongScoreCaoNhat);
                StaticPool.SetValue(trackBar1, AppState.configs.nguongChonTrackbarDoiChieu);
                if(AppState.configs.nguongChonTrackbarDoiChieu2 > 0)
                    StaticPool.SetValue(trackBar2, AppState.configs.nguongChonTrackbarDoiChieu2);

                StaticPool.SetValue(numDoRongKMNguong2, AppState.configs.doRongKMNguong2);

                StaticPool.SetValue(numGHKetQuaTrongElasticSearch, AppState.configs.ghKetQuaTrongElasticSearch);
                StaticPool.SetValue(numSoThangLuuDuLieuFaceSearch, AppState.configs.soThangLuuDuLieuFaceSearch);
                chkGomNhomDoiChieuGiong.Checked = AppState.configs.isGomNhomDoiChieuGiong;
                chkGomNhomDoiChieuKhac.Checked = AppState.configs.isGomNhomDoiChieuKhac;
                StaticPool.SetValue(numScoreGHGomNhomNguoiLa, (decimal)AppState.configs.diemGHGomNhomDoiChieuKhac);
                chkTuoiGioiTinh.Checked = AppState.configs.isTuoiGioiTinh;
                chkHienKemAnhDK.Checked = AppState.configs.isHienKemAnhDangKy;
                chkDatNguongRiengChoMatRoNet.Checked = AppState.configs.isDatNguongRiengChoMatRoNet;
                panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
                chkFaceEmotion.Checked = AppState.configs.isFaceEmotion;
                chkFaceKhauTrang.Checked = AppState.configs.isFaceKhauTrangKinhRau;
                             
                chkHienMauDoiTuong.Checked = AppState.configs.isHienMauDoiTuongCanhBao;
                StaticPool.SetValue(numTGHienCanhBao, AppState.configs.thoiGianHienCanhBaoPopup);

                #endregion

                switch (AppState.configs.CheDoXoaDuLieu)
                {
                    case 1: radXoaTheoNgay.Checked = true; break;
                    case 2: radXoaTran.Checked = true; break;
                    default: radKhongXoa.Checked = true; break;
                }
                StaticPool.SetValue(numSoNgayXoaDuLieuTuDong, AppState.configs.soNgayTuDongXoaDuLieu);
                StaticPool.SetValue(numDungLuongXoaTran, Math.Max(1, AppState.configs.dungLuongXoaTran));
                chkEmail.Checked = AppState.configs.isEmail;
                LoadNotifyChannelFlags();
                txtAPIFaceIP.Text = AppState.configs.apiFaceIP;
                StaticPool.SetValue(numAPIFacePort, AppState.configs.apiFacePort);
                txtAPIFaceKey.Text = AppState.configs.apiFaceKey;
                txtDuongDanVLC.Text = AppState.configs.vlcLink;
                txtMapServerUrl.Text = AppState.configs.mapServerUrl;
                txtGoogleApiKey.Text = AppState.configs.googleMapsApiKey;
                radMapOffline.Checked = MapView.UseOffline;
                radMapGoogle.Checked = !MapView.UseOffline;
                radMap_CheckedChanged(null, null);
                chkMayNoiBoCATP.Checked = AppState.configs.isMayNoiBoCATP;
                trackBar1_Scroll(null, null);
                trackBar2_Scroll(null, null);

                // Không có khuôn mặt thì không còn chức năng nào cần cài máy chủ (app khai thác chỉ dùng service khuôn mặt).
                // Giá trị vẫn được nạp và lưu như cũ.
                if (!StaticPool.isCoKhuonMat)
                    tabControl1.TabPages.Remove(tabPage3);
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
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

        #region form closing
        private void frmOption_FormClosing(object sender, FormClosingEventArgs e)
        {
            btnUpdateLane_Click(null, null);
        }
        #endregion

        #region save setting
        private void btnSave_Click(object sender, EventArgs e)
        {            
            var settingsBefore = AppState.configs.SnapshotSettings();
            #region setting 1
            // Tự bật cùng Windows, khóa thu nhỏ, khởi động lại lúc 0 giờ: các ô này luôn ẩn ở app khai thác và không được nạp,
            // nên không ghi đè (trước đây mỗi lần Lưu đều ghi false, xóa cả khởi động cùng Windows).
            // IO không dùng ở app khai thác (không điều khiển IO): đã bỏ khỏi form.

            AppState.configs.CheDoXoaDuLieu = radXoaTheoNgay.Checked ? 1 : radXoaTran.Checked ? 2 : 0;
            AppState.configs.soNgayTuDongXoaDuLieu = (int)numSoNgayXoaDuLieuTuDong.Value;
            AppState.configs.dungLuongXoaTran = (int)numDungLuongXoaTran.Value;
            if (AppState.configs.dungLuongXoaTran > 100) //100gb
            {
                double fullspace = 0;
                if (DiskCleanup.CheckDungLuongFullOCung("D", ref fullspace) && AppState.configs.dungLuongXoaTran > fullspace / 2)
                {
                    MessageBox.Show(Lang.T("Dung lượng xóa tràn lớn hơn nửa dung lượng ổ cứng !!!"));
                    AppState.configs.dungLuongXoaTran = (int)(fullspace / 2);
                }
            }

            AppState.configs.apiFaceIP = txtAPIFaceIP.Text;
            AppState.configs.apiFacePort = (int)numAPIFacePort.Value;
            AppState.configs.apiFaceKey = txtAPIFaceKey.Text;

            AppState.configs.vlcLink = txtDuongDanVLC.Text;
            AppState.configs.mapServerUrl = txtMapServerUrl.Text.Trim();
            AppState.configs.googleMapsApiKey = txtGoogleApiKey.Text.Trim();
            AppState.configs.mapProvider = radMapOffline.Checked ? "offline" : "google";
            AppState.configs.isMayNoiBoCATP = chkMayNoiBoCATP.Checked;
            #endregion

            #region các giá trị trong Option

            AppState.configs.soBanGhiPhanTrang = (int)numSoBanGhiPhanTrang.Value;
            AppState.configs.soKhuonMatPhanTrang = (int)numSoKhuonMatPhanTrang.Value;

            AppState.configs.isSMS = chkSMS.Checked;
            AppState.configs.isEmail = chkEmail.Checked;
            SaveNotifyChannelFlags();

            AppState.configs.isLuuKMKhongCoDacTrung = chkLuuKMKhongCoDacTrung.Checked;
      
            AppState.configs.tgGomNhom = (int)numTGGomNhom.Value;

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
            AppState.configs.diemGHGomNhomDoiChieuKhac = (double)numScoreGHGomNhomNguoiLa.Value;
            AppState.configs.isTuoiGioiTinh = chkTuoiGioiTinh.Checked;
            AppState.configs.isHienKemAnhDangKy = chkHienKemAnhDK.Checked;
            AppState.configs.isFaceEmotion = chkFaceEmotion.Checked;
            AppState.configs.isFaceKhauTrangKinhRau = chkFaceKhauTrang.Checked;

            AppState.configs.isHienMauDoiTuongCanhBao = chkHienMauDoiTuong.Checked;         
            AppState.configs.thoiGianHienCanhBaoPopup = (int)numTGHienCanhBao.Value;
            #endregion

            // update database
            AppState.configs.SaveAppSettingFile();            
            AppState.configs.UpdateOption();

            AppState.configs.logoCompanyImage = ImageService.resizeImage((Bitmap)picCompanyLogo.Image, 320, 240);
            AppState.configs.UpdateCompanyInfo(txtCompanyName.Text, txtCompanyAddress.Text, txtTel.Text, txtWebsite.Text, picCompanyLogo.Image, txtCompanyNameReport.Text, txtCompanyAddressReport.Text);

            AppState.configs.UpdateCapNhapThongTin();
            STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.Record("config", "system.option.update", "Cập nhật tùy chọn hệ thống", permission: "system.option", detail: new { changes = STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.Diff(settingsBefore, AppState.configs.SnapshotSettings()) });   
        }        
        #endregion

        #region company info
        private void btnOpenLogoFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                picCompanyLogo.Image = ImageHelper.LoadNoLock(openFileDialog.FileName);   // không Dispose ảnh cũ: có thể là logo dùng chung trong cấu hình
            }
        }
        #endregion

        private void btnUpdateLane_Click(object sender, EventArgs e)
        {
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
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
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar1, 8);
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
        }

        private void btnDiemMacDinh2_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar2, 9);
            lblNguongChinhXac2.Text = trackBar2.Value.ToString() + "%";
        }

        private void chkDatNguongRiengChoMatRoNet_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac2.Text = trackBar2.Value.ToString() + "%";
        }

        private void btnFaceKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIFaceIP.Text + ":" + numAPIFacePort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = ImageService.sendGet(server_path);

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

        // Ô tích bên ngoài = bật/tắt kênh (lưu trong CSDL: tbl_notify_channel_config, khóa "enabled"; CMS-AIS đọc để quyết định gửi).
        // App khai thác chỉ bật/tắt kênh, không cấu hình kênh ở đây.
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
                // Chưa kết nối được CSDL: giữ giá trị trong file cấu hình, không chặn mở form Tùy chọn.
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
                MessageBox.Show(Lang.T("Không lưu được bật/tắt kênh thông báo: ") + UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
















        ////Drag Form
        ////Overridden methods


        //    ///<Doc> More Information: https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest </Doc>




        //    //Keep form size when it is minimized and restored. Since the form is resized because it takes into account the size of the title bar and borders.
        //    if (m.Msg == WM_SYSCOMMAND)
        //    {
        //        /// <see cref="https://docs.microsoft.com/en-us/windows/win32/menurc/wm-syscommand"/>
        //        /// Quote:
        //        /// In WM_SYSCOMMAND messages, the four low - order bits of the wParam parameter 
        //        /// are used internally by the system.To obtain the correct result when testing 
        //        /// the value of wParam, an application must combine the value 0xFFF0 with the 
        //        /// wParam value by using the bitwise AND operator.
        //        int wParam = (m.WParam.ToInt32() & 0xFFF0);



    }


}