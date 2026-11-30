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
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;

namespace STM_AnNinh
{
    public partial class tblOption : Form
    {
        #region constructor
        public tblOption()
        {
            InitializeComponent();

            if (StaticPool.isCoKhuonMat)
            {
                groupBoxKM.Visible = true;
                groupBoxRauKinh.Visible = true;
            }
            else
            {
                // không có khuôn mặt -> ẩn tab "Nhận dạng" (chỉ chứa cài đặt khuôn mặt)
                tabElasticSearch.TabPages.Remove(tabPage2);
            }
            if (StaticPool.isCoBienSo)
            {
                groupBoxBienSo.Visible = true;
            }

            // "Kích cỡ các vùng hiển thị": ẩn ô Khuôn mặt / Biển số nếu không dùng
            label61.Visible = numValKhuonMat.Visible = StaticPool.isCoKhuonMat;
            label62.Visible = numValBienSo.Visible = StaticPool.isCoBienSo;
            panel8.Visible = StaticPool.isCoKhuonMat || StaticPool.isCoBienSo;
            if (!StaticPool.isCoKhuonMat && StaticPool.isCoBienSo)
            {
                // dồn ô Biển số sang vị trí của ô Khuôn mặt (bên trái)
                label62.Location = label61.Location;
                numValBienSo.Location = numValKhuonMat.Location;
            }
            if (StaticPool.isCoVungCam || StaticPool.isCoDamDong || StaticPool.isCoDanhNhau || StaticPool.isCoNguoiRoiViTri || StaticPool.isCoNga)
            {
                groupBoxNguoi.Visible = true;
                //groupBoxKhungXuong.Visible = true;
                if (StaticPool.isCoDanhNhau)
                {
                    groupBoxDanhNhau.Visible = true;
                }
            }
            if (StaticPool.isCoVuKhi || StaticPool.isCoKhoiChay || StaticPool.isCoCamChe)
            {
                groupBoxKhoiChayVuKhi.Visible = true;
            }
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
                tabElasticSearch.TabPages.Remove(tabPageElasticSearch);
                StaticPool.SetValue(numTGDemNguocCanhBao, MainForm.configs.thoiGianHienCanhBaoPopup);
                chkHienThiPopup.Checked = MainForm.configs.hienThiPopup;
                chkPhatAmThanh.Checked = MainForm.configs.phatAmThanh;
                txtIPMayTinh.Text = MainForm.configs.ipMayTinh;
                // permission to save settings
                btnSave.Enabled = MainForm.configs.currentUser.Has("system.manage");

                // khởi động cùng với windows
                chkAutoStartWithWindows.Checked = SystemUntils.IsProgramStartWithWindows(this.ProductName);
                // cho phép người sử dụng thu nhỏ chương trình xuống khay hệ thống
                chkPermitMaxMinProgram.Checked = MainForm.configs.isLockMaxMinProgram;
                chkKhoiDongLaiPMLuc0Gio.Checked = MainForm.configs.isKhoiDongLaiPMLuc0Gio;

                StaticPool.SetValue(numNDTDKhuonMat, MainForm.configs.timerNDKM);

                #region company info
                groupBoxCompany.Enabled = StaticPool.isMaster;
                txtCompanyName.ReadOnly = txtCompanyAddress.ReadOnly = StaticPool.isDemo;
                btnOpenLogoFile.Enabled = !StaticPool.isDemo;
                // hiển thị đúng giá trị đã lưu (kể cả rỗng), không tự điền lại giá trị mặc định
                txtCompanyName.Text = MainForm.configs.companyName;
                txtCompanyAddress.Text = MainForm.configs.companyAddress;
                txtWebsite.Text = MainForm.configs.companyWebsite;
                txtTel.Text = MainForm.configs.companyTel;

                txtCompanyAddressReport.Text = MainForm.configs.companyAddressReport;
                txtCompanyNameReport.Text = MainForm.configs.companyNameReport;

                if (MainForm.configs.logoCompanyImage != null)
                {
                    picCompanyLogo.Image = MainForm.configs.logoCompanyImage;
                }
                else
                {
                    picCompanyLogo.Image = Properties.Resources.oemlogo;
                }

                #endregion

                #region thông tin Option
                // thông tin về thời gian hiện thị ảnh sau khi quẹt thẻ

                StaticPool.SetValue(numSoBanGhiPhanTrang, MainForm.configs.soBanGhiPhanTrang);

                StaticPool.SetValue(numTGGomNhom, MainForm.configs.tgGomNhom);
        
                StaticPool.SetValue(numNguongScoreThapNhat, (decimal)MainForm.configs.nguongScoreThapNhat);
                StaticPool.SetValue(numNguongScoreCaoNhat, (decimal)MainForm.configs.nguongScoreCaoNhat);
                StaticPool.SetValue(trackBar1, MainForm.configs.nguongChonTrackbarDoiChieu);
                if(MainForm.configs.nguongChonTrackbarDoiChieu2 > 0)
                {
                    StaticPool.SetValue(trackBar2, MainForm.configs.nguongChonTrackbarDoiChieu2);
                }

                StaticPool.SetValue(numDoRongKMNguong2, MainForm.configs.doRongKMNguong2);

                StaticPool.SetValue(numGHKetQuaTrongElasticSearch, MainForm.configs.ghKetQuaTrongElasticSearch);
                StaticPool.SetValue(numSoThangLuuDuLieuFaceSearch, MainForm.configs.soThangLuuDuLieuFaceSearch);
                chkGomNhomDoiChieuGiong.Checked = MainForm.configs.isGomNhomDoiChieuGiong;
                chkGomNhomDoiChieuKhac.Checked = MainForm.configs.isGomNhomDoiChieuKhac;
                chkCanhBaoFormat.Checked = MainForm.configs.isCanhBaoFormat;
                StaticPool.SetValue(numScoreGHGomNhomNguoiLa, (decimal)MainForm.configs.diemGHGomNhomDoiChieuKhac);
                chkTuoiGioiTinh.Checked = MainForm.configs.isTuoiGioiTinh;
                chkHienKemAnhDK.Checked = MainForm.configs.isHienKemAnhDangKy;
                chkDatNguongRiengChoMatRoNet.Checked = MainForm.configs.isDatNguongRiengChoMatRoNet;
                panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
                chkFaceEmotion.Checked = MainForm.configs.isFaceEmotion;
                chkFaceKhauTrang.Checked = MainForm.configs.isFaceKhauTrangKinhRau;
           
                chkDaySuKienLenMQTT.Checked = MainForm.configs.thongTinMQTTServer.isSuDungMQTT;
                txtIPServerMQ.Text = MainForm.configs.thongTinMQTTServer.serverIP;
                StaticPool.SetValue(numPortServerMQ, MainForm.configs.thongTinMQTTServer.serverPort);

                StaticPool.SetValue(numGHSoHangDoiGuiDenAi, MainForm.configs.gioiHanSoHangDoiGuiDenAi);
                StaticPool.SetValue(numGioiHanTongThoiGianAi, MainForm.configs.gioiHanTongThoiGianNhanDang);
                #endregion

                #region xoa du lieu cu
                switch (MainForm.configs.CheDoXoaDuLieu)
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

                StaticPool.SetValue(numSoNgayXoaDuLieuTuDong, MainForm.configs.soNgayTuDongXoaDuLieu);
                if (MainForm.configs.dungLuongXoaTran <= 0)
                    MainForm.configs.dungLuongXoaTran = 1;

                StaticPool.SetValue(numDungLuongXoaTran, MainForm.configs.dungLuongXoaTran);
                #endregion

                StaticPool.SetValue(numSoKMCanhBaoHienThi, MainForm.configs.soKMCanhBaoHienThi);
                StaticPool.SetValue(numSoKMXuLyHienThi, MainForm.configs.soKMXuLyHienThi);

                #region ai server
                StaticPool.SetValue(numCongServiceKhauTrang, MainForm.configs.congServiceKhauTrang);

                txtAPIFaceIP.Text = MainForm.configs.apiFaceIP;
                StaticPool.SetValue(numAPIFacePort, MainForm.configs.apiFacePort);
                txtAPIFaceKey.Text = MainForm.configs.apiFaceKey;
                if (!string.IsNullOrEmpty(MainForm.configs.apiFacePath))
                    txtFacePath.Text = MainForm.configs.apiFacePath;

                txtAPIFaceEmotionIP.Text = MainForm.configs.apiFaceEmotionIP;
                StaticPool.SetValue(numAPIFaceEmotionPort, MainForm.configs.apiFaceEmotionPort);
                txtAPIFaceEmotionKey.Text = MainForm.configs.apiFaceEmotionKey;
                if (!string.IsNullOrEmpty(MainForm.configs.apiFaceEmotionPath))
                    txtFaceEmotionPath.Text = MainForm.configs.apiFaceEmotionPath;

                txtAPIHeadIP.Text = MainForm.configs.apiHeadIP;
                StaticPool.SetValue(numAPIHeadPort, MainForm.configs.apiHeadPort);
                txtAPIHeadKey.Text = MainForm.configs.apiHeadKey;
                if (!string.IsNullOrEmpty(MainForm.configs.apiHeadPath))
                    txtHeadPath.Text = MainForm.configs.apiHeadPath;

                txtAPIVuKhiIP.Text = MainForm.configs.apiVuKhiIP;
                StaticPool.SetValue(numAPIVuKhiPort, MainForm.configs.apiVuKhiPort);
                txtAPIVuKhiKey.Text = MainForm.configs.apiVuKhiKey;
                if (!string.IsNullOrEmpty(MainForm.configs.apiVuKhiPath))
                    txtVuKhiPath.Text = MainForm.configs.apiVuKhiPath;

                txtAPIDanhNhauIP.Text = MainForm.configs.apiDanhNhauIP;
                StaticPool.SetValue(numAPIDanhNhauPort, MainForm.configs.apiDanhNhauPort);
                txtAPIDanhNhauKey.Text = MainForm.configs.apiDanhNhauKey;
                if (!string.IsNullOrEmpty(MainForm.configs.apiDanhNhauPath))
                    txtDanhNhauPath.Text = MainForm.configs.apiDanhNhauPath;

                txtAPIPoseIP.Text = MainForm.configs.apiPoseIP;
                StaticPool.SetValue(numAPIPosePort, MainForm.configs.apiPosePort);
                txtAPIPoseKey.Text = MainForm.configs.apiPoseKey;
                if (!string.IsNullOrEmpty(MainForm.configs.apiPosePath))
                    txtPosePath.Text = MainForm.configs.apiPosePath;

                txtAPIBienSoIP.Text = MainForm.configs.apiBienSoIP;
                StaticPool.SetValue(numAPIBienSoPort, MainForm.configs.apiBienSoPort);
                txtAPIBienSoKey.Text = MainForm.configs.apiBienSoKey;
                if (!string.IsNullOrEmpty(MainForm.configs.apiBienSoPath))
                    txtBienSoPath.Text = MainForm.configs.apiBienSoPath;
                #endregion

                StaticPool.SetValue(numValCamera, Convert.ToDecimal(MainForm.configs.rongPanelCamera));
   
                StaticPool.SetValue(numValDoiTuong, Convert.ToDecimal(MainForm.configs.caoPanelDoiTuong));
                StaticPool.SetValue(numValKhuonMat, Convert.ToDecimal(MainForm.configs.rongPanelKhuonMat));
                StaticPool.SetValue(numValBienSo, Convert.ToDecimal(MainForm.configs.rongPanelBienSo));

                StaticPool.SetValue(numValDamDong, 100 - Convert.ToDecimal(MainForm.configs.rongPanelBienSo) - Convert.ToDecimal(MainForm.configs.rongPanelKhuonMat));

                labelImageFolder.Text = Configuration.imageFolder;

                DriveInfo dri = new DriveInfo(Configuration.imageFolder);
                double freeSpaceInGB = (double)dri.AvailableFreeSpace / 1024.0 / 1024.0 / 1024.0;
                labelFreeSpace.Text = "Trống: " + freeSpaceInGB.ToString("F2") + " (GB)";

                trackBar1_Scroll(null, null);
                trackBar2_Scroll(null, null);
                panel1.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        #region form closing
        private void frmOption_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }
        #endregion

        #region save setting
        private void btnSave_Click(object sender, EventArgs e)
        {            
            #region setting 1
            // khởi động cùng với windows
            SystemUntils.SetProgramStartWithWindows(this.ProductName, chkAutoStartWithWindows.Checked);
            // fullscreen
            MainForm.configs.isLockMaxMinProgram = chkPermitMaxMinProgram.Checked;
            MainForm.configs.isKhoiDongLaiPMLuc0Gio = chkKhoiDongLaiPMLuc0Gio.Checked;

            MainForm.configs.timerNDKM = (int)numNDTDKhuonMat.Value;

            if (radKhongXoa.Checked)
                MainForm.configs.CheDoXoaDuLieu = 0;
            else if (radXoaTheoNgay.Checked)
                MainForm.configs.CheDoXoaDuLieu = 1;
            else if (radXoaTran.Checked)
                MainForm.configs.CheDoXoaDuLieu = 2;

            MainForm.configs.soNgayTuDongXoaDuLieu = (int)numSoNgayXoaDuLieuTuDong.Value;
            MainForm.configs.dungLuongXoaTran = (int)numDungLuongXoaTran.Value;
            if (MainForm.configs.dungLuongXoaTran > 100) //100gb
            {
                //string tenOCung = MainForm.configs.imageFolderOriginal.Substring(0, 1).ToUpper();
                string tenOCung = "D";
                double fullspace = 0;
                if (MainForm.configs.CheckDungLuongFullOCung(tenOCung, ref fullspace))
                {
                    //MessageBox.Show(fullspace.ToString());
                    double half_FullSpace = fullspace / 2;
                    if (MainForm.configs.dungLuongXoaTran > half_FullSpace)
                    {
                        MessageBox.Show(StaticPool.language != "en-US" ? "Dung lượng xóa tràn lớn hơn nửa dung lượng ổ cứng !!!" : "The overflow deletion capacity is larger than half of the hard drive capacity!!!");
                        MainForm.configs.dungLuongXoaTran = (int)half_FullSpace;
                    }
                }
            }

            MainForm.configs.soKMCanhBaoHienThi = (int)numSoKMCanhBaoHienThi.Value;
            MainForm.configs.soKMXuLyHienThi = (int)numSoKMXuLyHienThi.Value;
            MainForm.configs.congServiceKhauTrang = (int)numCongServiceKhauTrang.Value;

            MainForm.configs.apiFaceIP = txtAPIFaceIP.Text;
            MainForm.configs.apiFacePort = (int)numAPIFacePort.Value;
            MainForm.configs.apiFaceKey = txtAPIFaceKey.Text;
            MainForm.configs.apiFacePath = txtFacePath.Text;

            MainForm.configs.apiFaceEmotionIP = txtAPIFaceEmotionIP.Text;
            MainForm.configs.apiFaceEmotionPort = (int)numAPIFaceEmotionPort.Value;
            MainForm.configs.apiFaceEmotionKey = txtAPIFaceEmotionKey.Text;
            MainForm.configs.apiFaceEmotionPath = txtFaceEmotionPath.Text;

            MainForm.configs.apiHeadIP = txtAPIHeadIP.Text;
            MainForm.configs.apiHeadPort = (int)numAPIHeadPort.Value;
            MainForm.configs.apiHeadKey = txtAPIHeadKey.Text;
            MainForm.configs.apiHeadPath = txtHeadPath.Text;

            MainForm.configs.apiVuKhiIP = txtAPIVuKhiIP.Text;
            MainForm.configs.apiVuKhiPort = (int)numAPIVuKhiPort.Value;
            MainForm.configs.apiVuKhiKey = txtAPIVuKhiKey.Text;
            MainForm.configs.apiVuKhiPath = txtVuKhiPath.Text;

            MainForm.configs.apiDanhNhauIP = txtAPIDanhNhauIP.Text;
            MainForm.configs.apiDanhNhauPort = (int)numAPIDanhNhauPort.Value;
            MainForm.configs.apiDanhNhauKey = txtAPIDanhNhauKey.Text;
            MainForm.configs.apiDanhNhauPath = txtDanhNhauPath.Text;

            MainForm.configs.apiPoseIP = txtAPIPoseIP.Text;
            MainForm.configs.apiPosePort = (int)numAPIPosePort.Value;
            MainForm.configs.apiPoseKey = txtAPIPoseKey.Text;
            MainForm.configs.apiPosePath = txtPosePath.Text;

            MainForm.configs.apiBienSoIP = txtAPIBienSoIP.Text;
            MainForm.configs.apiBienSoPort = (int)numAPIBienSoPort.Value;
            MainForm.configs.apiBienSoKey = txtAPIBienSoKey.Text;
            MainForm.configs.apiBienSoPath = txtBienSoPath.Text;

            MainForm.configs.ipMayTinh = txtIPMayTinh.Text;
            MainForm.configs.rongPanelCamera = (double)numValCamera.Value;
            MainForm.configs.rongPanelBienSo = (double)numValBienSo.Value;            
            MainForm.configs.caoPanelDoiTuong = (double)numValDoiTuong.Value;
            MainForm.configs.rongPanelKhuonMat = (double)numValKhuonMat.Value;
            #endregion

            #region các giá trị trong Option

            MainForm.configs.soBanGhiPhanTrang = (int)numSoBanGhiPhanTrang.Value;
            MainForm.configs.thoiGianHienCanhBaoPopup = (int)numTGDemNguocCanhBao.Value;
            MainForm.configs.hienThiPopup = chkHienThiPopup.Checked;
            MainForm.configs.phatAmThanh = chkPhatAmThanh.Checked;

            MainForm.configs.tgGomNhom = (int)numTGGomNhom.Value;
            MainForm.configs.gioiHanSoHangDoiGuiDenAi = (int)numGHSoHangDoiGuiDenAi.Value;
            MainForm.configs.gioiHanTongThoiGianNhanDang = (int)numGioiHanTongThoiGianAi.Value;

            MainForm.configs.nguongScoreThapNhat = (double)numNguongScoreThapNhat.Value;
            MainForm.configs.nguongScoreCaoNhat = (double)numNguongScoreCaoNhat.Value;
            MainForm.configs.nguongChonTrackbarDoiChieu = (int)trackBar1.Value;
            MainForm.configs.nguongChonTrackbarDoiChieu2 = (int)trackBar2.Value;
            MainForm.configs.isDatNguongRiengChoMatRoNet = chkDatNguongRiengChoMatRoNet.Checked;
            MainForm.configs.doRongKMNguong2 = (int)numDoRongKMNguong2.Value;

            MainForm.configs.ghKetQuaTrongElasticSearch = (int)numGHKetQuaTrongElasticSearch.Value;
            MainForm.configs.soThangLuuDuLieuFaceSearch = (int)numSoThangLuuDuLieuFaceSearch.Value;
            MainForm.configs.isGomNhomDoiChieuGiong = chkGomNhomDoiChieuGiong.Checked;
            MainForm.configs.isGomNhomDoiChieuKhac = chkGomNhomDoiChieuKhac.Checked;
            MainForm.configs.isCanhBaoFormat = chkCanhBaoFormat.Checked;
            MainForm.configs.diemGHGomNhomDoiChieuKhac = (double)numScoreGHGomNhomNguoiLa.Value;
            MainForm.configs.isTuoiGioiTinh = chkTuoiGioiTinh.Checked;
            MainForm.configs.isHienKemAnhDangKy = chkHienKemAnhDK.Checked;
            MainForm.configs.isFaceEmotion = chkFaceEmotion.Checked;
            MainForm.configs.isFaceKhauTrangKinhRau = chkFaceKhauTrang.Checked;
   
            MainForm.configs.thongTinMQTTServer.isSuDungMQTT = chkDaySuKienLenMQTT.Checked;
            MainForm.configs.thongTinMQTTServer.serverIP = txtIPServerMQ.Text;
            MainForm.configs.thongTinMQTTServer.serverPort = (int)numPortServerMQ.Value;
            #endregion

            // update database
            MainForm.configs.SaveAppSettingFile();            
            MainForm.configs.UpdateOption();

            MainForm.configs.logoCompanyImage = MainForm.configs.resizeImage((Bitmap)picCompanyLogo.Image, 320, 240);
            MainForm.configs.UpdateCompanyInfo(txtCompanyName.Text, txtCompanyAddress.Text, txtTel.Text, txtWebsite.Text, picCompanyLogo.Image, txtCompanyNameReport.Text, txtCompanyAddressReport.Text);

            MainForm.configs.UpdateCapNhapThongTin();   
            
            
        }        
        #endregion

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
            
        }

        private void label37_DoubleClick(object sender, EventArgs e)
        {
            panelGioiHanDiemDoiChieu.Visible = !panelGioiHanDiemDoiChieu.Visible;
        }

        private void trackBar1_MouseUp(object sender, MouseEventArgs e)
        {
            //lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            //nguongChonTrackbarDoiChieu = trackBar1.Value;
            //if(nguongChinhXac < 0.45)
            //    nguongChinhXac = 0.45
            //y = ax+b
            //nguongChinhXac = (trackBar1.Value * a + b) * 0.01;
            //MessageBox.Show(nguongChinhXac.ToString());
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac= (trackBar1.Value * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }



        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar1, 53);
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar1.Value * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }

        private void btnDiemMacDinh2_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar2, 57);
            lblNguongChinhXac2.Text = trackBar2.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar2.Value * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
            lblScoreQuydoi2.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }

        private void chkDatNguongRiengChoMatRoNet_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac2.Text = trackBar2.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar2.Value * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
            lblScoreQuydoi2.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] "; 
        }

        private void btnFaceKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIFaceIP.Text + ":" + numAPIFacePort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = MainForm.configs.sendGet(server_path).Trim('"');
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    MainForm.configs.apiFaceKey = Configuration.Encrypt(key);
                    txtAPIFaceKey.Text = MainForm.configs.apiFaceKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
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
                string retStr = MainForm.configs.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    MainForm.configs.apiFaceEmotionKey = Configuration.Encrypt(key);
                    txtAPIFaceEmotionKey.Text = MainForm.configs.apiFaceEmotionKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnHeadKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIHeadIP.Text + ":" + numAPIHeadPort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = MainForm.configs.sendGet(server_path).Trim('"');
                if (retStr != "")
                {
                    string key = "ToiYeuBB_AINX=" + retStr.ToUpper();
                    MainForm.configs.apiHeadKey = Configuration.Encrypt(key);
                    txtAPIHeadKey.Text = MainForm.configs.apiHeadKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnVuKhiKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIVuKhiIP.Text + ":" + numAPIVuKhiPort.Value.ToString() + "/getMacActive";

                // Goi len server va tra ve ket qua                
                string retStr = MainForm.configs.sendGet(server_path);
                if (retStr != "")
                {
                    retStr = retStr.Replace("\"", "");
                    //MessageBox.Show(retStr);
                    string key = "ToiYeuBB_AIKC=" + retStr.ToUpper();
                    MainForm.configs.apiVuKhiKey = Configuration.Encrypt(key);
                    txtAPIVuKhiKey.Text = MainForm.configs.apiVuKhiKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDanhNhauKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIDanhNhauIP.Text + ":" + numAPIDanhNhauPort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = MainForm.configs.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    MainForm.configs.apiDanhNhauKey = Configuration.Encrypt(key);
                    txtAPIDanhNhauKey.Text = MainForm.configs.apiDanhNhauKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPoseKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIPoseIP.Text + ":" + numAPIPosePort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = MainForm.configs.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    MainForm.configs.apiPoseKey = Configuration.Encrypt(key);
                    txtAPIPoseKey.Text = MainForm.configs.apiPoseKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnBienSoKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIBienSoIP.Text + ":" + numAPIBienSoPort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = MainForm.configs.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    MainForm.configs.apiBienSoKey = Configuration.Encrypt(key);
                    txtAPIBienSoKey.Text = MainForm.configs.apiBienSoKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void numValCamera_ValueChanged(object sender, EventArgs e)
        {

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
            MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav");
        }
        private void btnESserviceIsIntalled_Click(object sender, EventArgs e)
        {
            txtES_IsIntalled.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + ((MainForm.configs.IsIntalled_Elasticsearch_service())?"Đã cài đặt" : "Chưa cài đặt");
        }

        private void btnESserviceGetStatus_Click(object sender, EventArgs e)
        {
            txtES_Status.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + MainForm.configs.GetStatus_Elasticsearch_service();
        }

        private void btnESserviceStart_Click(object sender, EventArgs e)
        {
            MainForm.configs.Start_Elasticsearch_service();
            
            txtES_Status.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + MainForm.configs.GetStatus_Elasticsearch_service();
        }

        private void btnESserviceRestart_Click(object sender, EventArgs e)
        {
            MainForm.configs.Restart_Elasticsearch_service();

            txtES_Status.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + MainForm.configs.GetStatus_Elasticsearch_service();

        }

        private void btnESserviceStop_Click(object sender, EventArgs e)
        {
            MainForm.configs.Stop_Elasticsearch_service();
            txtES_Status.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + MainForm.configs.GetStatus_Elasticsearch_service();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string diaChiAPI = "http://BienBac:BienBac@12345@127.0.0.1:9200";
            var client = new RestSharp.RestClient(diaChiAPI);
            client.Timeout = 1000;
            var request = new RestSharp.RestRequest
            {
                Resource = "",
                Method = RestSharp.Method.GET
            };

            // Gửi Request tới server nhận dạng Biển số
            var response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                if (response.Content != "" && response.Content.Length > 3)
                {
                    textBox1.Text = response.Content;
                }
            }
        }
    }


}