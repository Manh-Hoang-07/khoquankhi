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
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;

namespace STM_AnNinh.Forms.CauHinh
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
                StaticPool.SetValue(numTGDemNguocCanhBao, DungChung.configs.thoiGianHienCanhBaoPopup);
                chkHienThiPopup.Checked = DungChung.configs.hienThiPopup;
                chkPhatAmThanh.Checked = DungChung.configs.phatAmThanh;
                txtIPMayTinh.Text = DungChung.configs.ipMayTinh;
                // permission to save settings
                btnSave.Enabled = DungChung.configs.currentUser.Has("system.manage");

                // khởi động cùng với windows
                chkAutoStartWithWindows.Checked = SystemUntils.IsProgramStartWithWindows(this.ProductName);
                // cho phép người sử dụng thu nhỏ chương trình xuống khay hệ thống
                chkPermitMaxMinProgram.Checked = DungChung.configs.isLockMaxMinProgram;
                chkKhoiDongLaiPMLuc0Gio.Checked = DungChung.configs.isKhoiDongLaiPMLuc0Gio;

                StaticPool.SetValue(numNDTDKhuonMat, DungChung.configs.timerNDKM);

                #region company info
                groupBoxCompany.Enabled = StaticPool.isMaster;
                txtCompanyName.ReadOnly = txtCompanyAddress.ReadOnly = StaticPool.isDemo;
                btnOpenLogoFile.Enabled = !StaticPool.isDemo;
                // hiển thị đúng giá trị đã lưu (kể cả rỗng), không tự điền lại giá trị mặc định
                txtCompanyName.Text = DungChung.configs.companyName;
                txtCompanyAddress.Text = DungChung.configs.companyAddress;
                txtWebsite.Text = DungChung.configs.companyWebsite;
                txtTel.Text = DungChung.configs.companyTel;

                txtCompanyAddressReport.Text = DungChung.configs.companyAddressReport;
                txtCompanyNameReport.Text = DungChung.configs.companyNameReport;

                if (DungChung.configs.logoCompanyImage != null)
                {
                    picCompanyLogo.Image = DungChung.configs.logoCompanyImage;
                }
                else
                {
                    picCompanyLogo.Image = Properties.Resources.oemlogo;
                }

                #endregion

                #region thông tin Option
                // thông tin về thời gian hiện thị ảnh sau khi quẹt thẻ

                StaticPool.SetValue(numSoBanGhiPhanTrang, DungChung.configs.soBanGhiPhanTrang);

                StaticPool.SetValue(numTGGomNhom, DungChung.configs.tgGomNhom);
        
                StaticPool.SetValue(numNguongScoreThapNhat, (decimal)DungChung.configs.nguongScoreThapNhat);
                StaticPool.SetValue(numNguongScoreCaoNhat, (decimal)DungChung.configs.nguongScoreCaoNhat);
                StaticPool.SetValue(trackBar1, DungChung.configs.nguongChonTrackbarDoiChieu);
                if(DungChung.configs.nguongChonTrackbarDoiChieu2 > 0)
                {
                    StaticPool.SetValue(trackBar2, DungChung.configs.nguongChonTrackbarDoiChieu2);
                }

                StaticPool.SetValue(numDoRongKMNguong2, DungChung.configs.doRongKMNguong2);

                StaticPool.SetValue(numGHKetQuaTrongElasticSearch, DungChung.configs.ghKetQuaTrongElasticSearch);
                StaticPool.SetValue(numSoThangLuuDuLieuFaceSearch, DungChung.configs.soThangLuuDuLieuFaceSearch);
                chkGomNhomDoiChieuGiong.Checked = DungChung.configs.isGomNhomDoiChieuGiong;
                chkGomNhomDoiChieuKhac.Checked = DungChung.configs.isGomNhomDoiChieuKhac;
                chkCanhBaoFormat.Checked = DungChung.configs.isCanhBaoFormat;
                StaticPool.SetValue(numScoreGHGomNhomNguoiLa, (decimal)DungChung.configs.diemGHGomNhomDoiChieuKhac);
                chkTuoiGioiTinh.Checked = DungChung.configs.isTuoiGioiTinh;
                chkHienKemAnhDK.Checked = DungChung.configs.isHienKemAnhDangKy;
                chkDatNguongRiengChoMatRoNet.Checked = DungChung.configs.isDatNguongRiengChoMatRoNet;
                panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
                chkFaceEmotion.Checked = DungChung.configs.isFaceEmotion;
                chkFaceKhauTrang.Checked = DungChung.configs.isFaceKhauTrangKinhRau;
           
                chkDaySuKienLenMQTT.Checked = DungChung.configs.thongTinMQTTServer.isSuDungMQTT;
                txtIPServerMQ.Text = DungChung.configs.thongTinMQTTServer.serverIP;
                StaticPool.SetValue(numPortServerMQ, DungChung.configs.thongTinMQTTServer.serverPort);

                StaticPool.SetValue(numGHSoHangDoiGuiDenAi, DungChung.configs.gioiHanSoHangDoiGuiDenAi);
                StaticPool.SetValue(numGioiHanTongThoiGianAi, DungChung.configs.gioiHanTongThoiGianNhanDang);
                #endregion

                #region xoa du lieu cu
                switch (DungChung.configs.CheDoXoaDuLieu)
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

                StaticPool.SetValue(numSoNgayXoaDuLieuTuDong, DungChung.configs.soNgayTuDongXoaDuLieu);
                if (DungChung.configs.dungLuongXoaTran <= 0)
                    DungChung.configs.dungLuongXoaTran = 1;

                StaticPool.SetValue(numDungLuongXoaTran, DungChung.configs.dungLuongXoaTran);
                #endregion

                StaticPool.SetValue(numSoKMCanhBaoHienThi, DungChung.configs.soKMCanhBaoHienThi);
                StaticPool.SetValue(numSoKMXuLyHienThi, DungChung.configs.soKMXuLyHienThi);

                #region ai server
                StaticPool.SetValue(numCongServiceKhauTrang, DungChung.configs.congServiceKhauTrang);

                txtAPIFaceIP.Text = DungChung.configs.apiFaceIP;
                StaticPool.SetValue(numAPIFacePort, DungChung.configs.apiFacePort);
                txtAPIFaceKey.Text = DungChung.configs.apiFaceKey;
                if (!string.IsNullOrEmpty(DungChung.configs.apiFacePath))
                    txtFacePath.Text = DungChung.configs.apiFacePath;

                txtAPIFaceEmotionIP.Text = DungChung.configs.apiFaceEmotionIP;
                StaticPool.SetValue(numAPIFaceEmotionPort, DungChung.configs.apiFaceEmotionPort);
                txtAPIFaceEmotionKey.Text = DungChung.configs.apiFaceEmotionKey;
                if (!string.IsNullOrEmpty(DungChung.configs.apiFaceEmotionPath))
                    txtFaceEmotionPath.Text = DungChung.configs.apiFaceEmotionPath;

                txtAPIHeadIP.Text = DungChung.configs.apiHeadIP;
                StaticPool.SetValue(numAPIHeadPort, DungChung.configs.apiHeadPort);
                txtAPIHeadKey.Text = DungChung.configs.apiHeadKey;
                if (!string.IsNullOrEmpty(DungChung.configs.apiHeadPath))
                    txtHeadPath.Text = DungChung.configs.apiHeadPath;

                txtAPIVuKhiIP.Text = DungChung.configs.apiVuKhiIP;
                StaticPool.SetValue(numAPIVuKhiPort, DungChung.configs.apiVuKhiPort);
                txtAPIVuKhiKey.Text = DungChung.configs.apiVuKhiKey;
                if (!string.IsNullOrEmpty(DungChung.configs.apiVuKhiPath))
                    txtVuKhiPath.Text = DungChung.configs.apiVuKhiPath;

                txtAPIDanhNhauIP.Text = DungChung.configs.apiDanhNhauIP;
                StaticPool.SetValue(numAPIDanhNhauPort, DungChung.configs.apiDanhNhauPort);
                txtAPIDanhNhauKey.Text = DungChung.configs.apiDanhNhauKey;
                if (!string.IsNullOrEmpty(DungChung.configs.apiDanhNhauPath))
                    txtDanhNhauPath.Text = DungChung.configs.apiDanhNhauPath;

                txtAPIPoseIP.Text = DungChung.configs.apiPoseIP;
                StaticPool.SetValue(numAPIPosePort, DungChung.configs.apiPosePort);
                txtAPIPoseKey.Text = DungChung.configs.apiPoseKey;
                if (!string.IsNullOrEmpty(DungChung.configs.apiPosePath))
                    txtPosePath.Text = DungChung.configs.apiPosePath;

                txtAPIBienSoIP.Text = DungChung.configs.apiBienSoIP;
                StaticPool.SetValue(numAPIBienSoPort, DungChung.configs.apiBienSoPort);
                txtAPIBienSoKey.Text = DungChung.configs.apiBienSoKey;
                if (!string.IsNullOrEmpty(DungChung.configs.apiBienSoPath))
                    txtBienSoPath.Text = DungChung.configs.apiBienSoPath;
                #endregion

                StaticPool.SetValue(numValCamera, Convert.ToDecimal(DungChung.configs.rongPanelCamera));
   
                StaticPool.SetValue(numValDoiTuong, Convert.ToDecimal(DungChung.configs.caoPanelDoiTuong));
                StaticPool.SetValue(numValKhuonMat, Convert.ToDecimal(DungChung.configs.rongPanelKhuonMat));
                StaticPool.SetValue(numValBienSo, Convert.ToDecimal(DungChung.configs.rongPanelBienSo));

                StaticPool.SetValue(numValDamDong, 100 - Convert.ToDecimal(DungChung.configs.rongPanelBienSo) - Convert.ToDecimal(DungChung.configs.rongPanelKhuonMat));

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
            DungChung.configs.isLockMaxMinProgram = chkPermitMaxMinProgram.Checked;
            DungChung.configs.isKhoiDongLaiPMLuc0Gio = chkKhoiDongLaiPMLuc0Gio.Checked;

            DungChung.configs.timerNDKM = (int)numNDTDKhuonMat.Value;

            if (radKhongXoa.Checked)
                DungChung.configs.CheDoXoaDuLieu = 0;
            else if (radXoaTheoNgay.Checked)
                DungChung.configs.CheDoXoaDuLieu = 1;
            else if (radXoaTran.Checked)
                DungChung.configs.CheDoXoaDuLieu = 2;

            DungChung.configs.soNgayTuDongXoaDuLieu = (int)numSoNgayXoaDuLieuTuDong.Value;
            DungChung.configs.dungLuongXoaTran = (int)numDungLuongXoaTran.Value;
            if (DungChung.configs.dungLuongXoaTran > 100) //100gb
            {
                string tenOCung = "D";
                double fullspace = 0;
                if (DungChung.configs.CheckDungLuongFullOCung(tenOCung, ref fullspace))
                {
                    double half_FullSpace = fullspace / 2;
                    if (DungChung.configs.dungLuongXoaTran > half_FullSpace)
                    {
                        MessageBox.Show(StaticPool.language != "en-US" ? "Dung lượng xóa tràn lớn hơn nửa dung lượng ổ cứng !!!" : "The overflow deletion capacity is larger than half of the hard drive capacity!!!");
                        DungChung.configs.dungLuongXoaTran = (int)half_FullSpace;
                    }
                }
            }

            DungChung.configs.soKMCanhBaoHienThi = (int)numSoKMCanhBaoHienThi.Value;
            DungChung.configs.soKMXuLyHienThi = (int)numSoKMXuLyHienThi.Value;
            DungChung.configs.congServiceKhauTrang = (int)numCongServiceKhauTrang.Value;

            DungChung.configs.apiFaceIP = txtAPIFaceIP.Text;
            DungChung.configs.apiFacePort = (int)numAPIFacePort.Value;
            DungChung.configs.apiFaceKey = txtAPIFaceKey.Text;
            DungChung.configs.apiFacePath = txtFacePath.Text;

            DungChung.configs.apiFaceEmotionIP = txtAPIFaceEmotionIP.Text;
            DungChung.configs.apiFaceEmotionPort = (int)numAPIFaceEmotionPort.Value;
            DungChung.configs.apiFaceEmotionKey = txtAPIFaceEmotionKey.Text;
            DungChung.configs.apiFaceEmotionPath = txtFaceEmotionPath.Text;

            DungChung.configs.apiHeadIP = txtAPIHeadIP.Text;
            DungChung.configs.apiHeadPort = (int)numAPIHeadPort.Value;
            DungChung.configs.apiHeadKey = txtAPIHeadKey.Text;
            DungChung.configs.apiHeadPath = txtHeadPath.Text;

            DungChung.configs.apiVuKhiIP = txtAPIVuKhiIP.Text;
            DungChung.configs.apiVuKhiPort = (int)numAPIVuKhiPort.Value;
            DungChung.configs.apiVuKhiKey = txtAPIVuKhiKey.Text;
            DungChung.configs.apiVuKhiPath = txtVuKhiPath.Text;

            DungChung.configs.apiDanhNhauIP = txtAPIDanhNhauIP.Text;
            DungChung.configs.apiDanhNhauPort = (int)numAPIDanhNhauPort.Value;
            DungChung.configs.apiDanhNhauKey = txtAPIDanhNhauKey.Text;
            DungChung.configs.apiDanhNhauPath = txtDanhNhauPath.Text;

            DungChung.configs.apiPoseIP = txtAPIPoseIP.Text;
            DungChung.configs.apiPosePort = (int)numAPIPosePort.Value;
            DungChung.configs.apiPoseKey = txtAPIPoseKey.Text;
            DungChung.configs.apiPosePath = txtPosePath.Text;

            DungChung.configs.apiBienSoIP = txtAPIBienSoIP.Text;
            DungChung.configs.apiBienSoPort = (int)numAPIBienSoPort.Value;
            DungChung.configs.apiBienSoKey = txtAPIBienSoKey.Text;
            DungChung.configs.apiBienSoPath = txtBienSoPath.Text;

            DungChung.configs.ipMayTinh = txtIPMayTinh.Text;
            DungChung.configs.rongPanelCamera = (double)numValCamera.Value;
            DungChung.configs.rongPanelBienSo = (double)numValBienSo.Value;            
            DungChung.configs.caoPanelDoiTuong = (double)numValDoiTuong.Value;
            DungChung.configs.rongPanelKhuonMat = (double)numValKhuonMat.Value;
            #endregion

            #region các giá trị trong Option

            DungChung.configs.soBanGhiPhanTrang = (int)numSoBanGhiPhanTrang.Value;
            DungChung.configs.thoiGianHienCanhBaoPopup = (int)numTGDemNguocCanhBao.Value;
            DungChung.configs.hienThiPopup = chkHienThiPopup.Checked;
            DungChung.configs.phatAmThanh = chkPhatAmThanh.Checked;

            DungChung.configs.tgGomNhom = (int)numTGGomNhom.Value;
            DungChung.configs.gioiHanSoHangDoiGuiDenAi = (int)numGHSoHangDoiGuiDenAi.Value;
            DungChung.configs.gioiHanTongThoiGianNhanDang = (int)numGioiHanTongThoiGianAi.Value;

            DungChung.configs.nguongScoreThapNhat = (double)numNguongScoreThapNhat.Value;
            DungChung.configs.nguongScoreCaoNhat = (double)numNguongScoreCaoNhat.Value;
            DungChung.configs.nguongChonTrackbarDoiChieu = (int)trackBar1.Value;
            DungChung.configs.nguongChonTrackbarDoiChieu2 = (int)trackBar2.Value;
            DungChung.configs.isDatNguongRiengChoMatRoNet = chkDatNguongRiengChoMatRoNet.Checked;
            DungChung.configs.doRongKMNguong2 = (int)numDoRongKMNguong2.Value;

            DungChung.configs.ghKetQuaTrongElasticSearch = (int)numGHKetQuaTrongElasticSearch.Value;
            DungChung.configs.soThangLuuDuLieuFaceSearch = (int)numSoThangLuuDuLieuFaceSearch.Value;
            DungChung.configs.isGomNhomDoiChieuGiong = chkGomNhomDoiChieuGiong.Checked;
            DungChung.configs.isGomNhomDoiChieuKhac = chkGomNhomDoiChieuKhac.Checked;
            DungChung.configs.isCanhBaoFormat = chkCanhBaoFormat.Checked;
            DungChung.configs.diemGHGomNhomDoiChieuKhac = (double)numScoreGHGomNhomNguoiLa.Value;
            DungChung.configs.isTuoiGioiTinh = chkTuoiGioiTinh.Checked;
            DungChung.configs.isHienKemAnhDangKy = chkHienKemAnhDK.Checked;
            DungChung.configs.isFaceEmotion = chkFaceEmotion.Checked;
            DungChung.configs.isFaceKhauTrangKinhRau = chkFaceKhauTrang.Checked;
   
            DungChung.configs.thongTinMQTTServer.isSuDungMQTT = chkDaySuKienLenMQTT.Checked;
            DungChung.configs.thongTinMQTTServer.serverIP = txtIPServerMQ.Text;
            DungChung.configs.thongTinMQTTServer.serverPort = (int)numPortServerMQ.Value;
            #endregion

            // update database
            DungChung.configs.SaveAppSettingFile();            
            DungChung.configs.UpdateOption();

            DungChung.configs.logoCompanyImage = DungChung.configs.resizeImage((Bitmap)picCompanyLogo.Image, 320, 240);
            DungChung.configs.UpdateCompanyInfo(txtCompanyName.Text, txtCompanyAddress.Text, txtTel.Text, txtWebsite.Text, picCompanyLogo.Image, txtCompanyNameReport.Text, txtCompanyAddressReport.Text);

            DungChung.configs.UpdateCapNhapThongTin();   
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
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac= (trackBar1.Value * DungChung.configs.ptdt_a + DungChung.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar1, 53);
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar1.Value * DungChung.configs.ptdt_a + DungChung.configs.ptdt_b) * 0.01;
            lblScoreQuydoi.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }

        private void btnDiemMacDinh2_Click(object sender, EventArgs e)
        {
            StaticPool.SetValue(trackBar2, 57);
            lblNguongChinhXac2.Text = trackBar2.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar2.Value * DungChung.configs.ptdt_a + DungChung.configs.ptdt_b) * 0.01;
            lblScoreQuydoi2.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] ";
        }

        private void chkDatNguongRiengChoMatRoNet_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac2.Text = trackBar2.Value.ToString() + "%";
            double tempNguongChinhXac = (trackBar2.Value * DungChung.configs.ptdt_a + DungChung.configs.ptdt_b) * 0.01;
            lblScoreQuydoi2.Text = "[Score: " + tempNguongChinhXac.ToString() + " ] "; 
        }

        private void btnFaceKey_Click(object sender, EventArgs e)
        {
            try
            {
                string server_path = "http://" + txtAPIFaceIP.Text + ":" + numAPIFacePort.Value.ToString() + "/getMacActive";
                // Goi len server va tra ve ket qua                
                string retStr = DungChung.configs.sendGet(server_path).Trim('"');
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    DungChung.configs.apiFaceKey = Configuration.Encrypt(key);
                    txtAPIFaceKey.Text = DungChung.configs.apiFaceKey;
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
                string retStr = DungChung.configs.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    DungChung.configs.apiFaceEmotionKey = Configuration.Encrypt(key);
                    txtAPIFaceEmotionKey.Text = DungChung.configs.apiFaceEmotionKey;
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
                string retStr = DungChung.configs.sendGet(server_path).Trim('"');
                if (retStr != "")
                {
                    string key = "ToiYeuBB_AINX=" + retStr.ToUpper();
                    DungChung.configs.apiHeadKey = Configuration.Encrypt(key);
                    txtAPIHeadKey.Text = DungChung.configs.apiHeadKey;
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
                string retStr = DungChung.configs.sendGet(server_path);
                if (retStr != "")
                {
                    retStr = retStr.Replace("\"", "");
                    string key = "ToiYeuBB_AIKC=" + retStr.ToUpper();
                    DungChung.configs.apiVuKhiKey = Configuration.Encrypt(key);
                    txtAPIVuKhiKey.Text = DungChung.configs.apiVuKhiKey;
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
                string retStr = DungChung.configs.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    DungChung.configs.apiDanhNhauKey = Configuration.Encrypt(key);
                    txtAPIDanhNhauKey.Text = DungChung.configs.apiDanhNhauKey;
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
                string retStr = DungChung.configs.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    DungChung.configs.apiPoseKey = Configuration.Encrypt(key);
                    txtAPIPoseKey.Text = DungChung.configs.apiPoseKey;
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
                string retStr = DungChung.configs.sendGet(server_path);
                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    DungChung.configs.apiBienSoKey = Configuration.Encrypt(key);
                    txtAPIBienSoKey.Text = DungChung.configs.apiBienSoKey;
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
            DungChung.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav");
        }
        private void btnESserviceIsIntalled_Click(object sender, EventArgs e)
        {
            txtES_IsIntalled.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + ((DungChung.configs.IsIntalled_Elasticsearch_service())?"Đã cài đặt" : "Chưa cài đặt");
        }

        private void btnESserviceGetStatus_Click(object sender, EventArgs e)
        {
            txtES_Status.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + DungChung.configs.GetStatus_Elasticsearch_service();
        }

        private void btnESserviceStart_Click(object sender, EventArgs e)
        {
            DungChung.configs.Start_Elasticsearch_service();
            
            txtES_Status.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + DungChung.configs.GetStatus_Elasticsearch_service();
        }

        private void btnESserviceRestart_Click(object sender, EventArgs e)
        {
            DungChung.configs.Restart_Elasticsearch_service();

            txtES_Status.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + DungChung.configs.GetStatus_Elasticsearch_service();
        }

        private void btnESserviceStop_Click(object sender, EventArgs e)
        {
            DungChung.configs.Stop_Elasticsearch_service();
            txtES_Status.Text = DateTime.Now.ToString("dd/mm/yyyy HH:mm:ss") + " --- " + DungChung.configs.GetStatus_Elasticsearch_service();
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