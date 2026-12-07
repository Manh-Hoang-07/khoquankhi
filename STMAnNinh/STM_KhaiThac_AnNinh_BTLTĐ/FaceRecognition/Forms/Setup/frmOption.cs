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
using STM_KhaiThac_AnNinh.Core;

namespace STM_KhaiThac_AnNinh.Forms.Setup
{
    public partial class tblOption : Form
    {
        public bool isCoThayDoi = false;

        #region constructor
        public tblOption()
        {
            InitializeComponent();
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


                // permission to save settings
                btnSave.Enabled = AppState.configs.currentUser.Has("system.manage");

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

                StaticPool.SetValue(numSoNgayXoaDuLieuTuDong, AppState.configs.soNgayTuDongXoaDuLieu);
                if (AppState.configs.dungLuongXoaTran <= 0)
                    AppState.configs.dungLuongXoaTran = 1;

                StaticPool.SetValue(numDungLuongXoaTran, AppState.configs.dungLuongXoaTran);
                chkIO.Checked = AppState.configs.isIO;
                chkSMS.Checked = AppState.configs.isSMS;
                chkEmail.Checked = AppState.configs.isEmail;
                txtAPIFaceIP.Text = AppState.configs.apiFaceIP;
                StaticPool.SetValue(numAPIFacePort, AppState.configs.apiFacePort);
                txtAPIFaceKey.Text = AppState.configs.apiFaceKey;
                txtDuongDanVLC.Text = AppState.configs.vlcLink;
                chkMayNoiBoCATP.Checked = AppState.configs.isMayNoiBoCATP;
                trackBar1_Scroll(null, null);
                trackBar2_Scroll(null, null);

                // Không có khuôn mặt: ẩn tab Nhận dạng, tab Thông tin máy chủ (service nhận dạng khuôn mặt)
                // và các ô nhận dạng khuôn mặt trong tab Thiết lập (giữ lại đường dẫn VLC, xóa dữ liệu, IO/SMS/Email...)
                // (giá trị các điều khiển vẫn được nạp và lưu như cũ)
                if (!StaticPool.isCoKhuonMat)
                {
                    // chuyển các ô không phải khuôn mặt (VLC...) ra khỏi khung "Nhận dạng khuôn mặt" rồi ẩn cả khung
                    foreach (Control c in new Control[] { label6, txtDuongDanVLC, chkMayNoiBoCATP })
                    {
                        Point pt = new Point(c.Left + groupBox3.Left, c.Top + groupBox3.Top);
                        groupBox3.Controls.Remove(c);
                        tabPageSetting1.Controls.Add(c);
                        c.Location = pt;
                        c.BringToFront();
                    }
                    groupBox3.Visible = false;
                    chkHienKichThuocKM.Visible = false;
                    tabControl1.TabPages.Remove(tabPage2);
                    tabControl1.TabPages.Remove(tabPage3);
                }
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
            btnUpdateLane_Click(null, null);
        }
        #endregion

        #region save setting
        private void btnSave_Click(object sender, EventArgs e)
        {            
            #region setting 1
            // khởi động cùng với windows
            SystemUntils.SetProgramStartWithWindows(this.ProductName, chkAutoStartWithWindows.Checked);
            // fullscreen
            AppState.configs.isLockMaxMinProgram = chkPermitMaxMinProgram.Checked;
            AppState.configs.isKhoiDongLaiPMLuc0Gio = chkKhoiDongLaiPMLuc0Gio.Checked;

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
                string tenOCung = "D";
                double fullspace = 0;
                if (AppState.configs.CheckDungLuongFullOCung(tenOCung, ref fullspace))
                {
                    double half_FullSpace = fullspace / 2;
                    if (AppState.configs.dungLuongXoaTran > half_FullSpace)
                    {
                        MessageBox.Show(StaticPool.language != "en-US" ? "Dung lượng xóa tràn lớn hơn nửa dung lượng ổ cứng !!!" : "The overflow deletion capacity is larger than half of the hard drive capacity!!!");
                        AppState.configs.dungLuongXoaTran = (int)half_FullSpace;
                    }
                }
            }

            AppState.configs.apiFaceIP = txtAPIFaceIP.Text;
            AppState.configs.apiFacePort = (int)numAPIFacePort.Value;
            AppState.configs.apiFaceKey = txtAPIFaceKey.Text;

            AppState.configs.vlcLink = txtDuongDanVLC.Text;
            AppState.configs.isMayNoiBoCATP = chkMayNoiBoCATP.Checked;
            #endregion

            #region các giá trị trong Option

            AppState.configs.soBanGhiPhanTrang = (int)numSoBanGhiPhanTrang.Value;
            AppState.configs.soKhuonMatPhanTrang = (int)numSoKhuonMatPhanTrang.Value;

            AppState.configs.isIO = chkIO.Checked;
            AppState.configs.isSMS = chkSMS.Checked;
            AppState.configs.isEmail = chkEmail.Checked;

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

            AppState.configs.logoCompanyImage = AppState.configs.resizeImage((Bitmap)picCompanyLogo.Image, 320, 240);
            AppState.configs.UpdateCompanyInfo(txtCompanyName.Text, txtCompanyAddress.Text, txtTel.Text, txtWebsite.Text, picCompanyLogo.Image, txtCompanyNameReport.Text, txtCompanyAddressReport.Text);

            AppState.configs.UpdateCapNhapThongTin();   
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
                string retStr = AppState.configs.sendGet(server_path);

                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    AppState.configs.apiFaceKey = AppState.configs.Encrypt(key);
                    txtAPIFaceKey.Text = AppState.configs.apiFaceKey;


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void chkIO_CheckedChanged(object sender, EventArgs e)
        {
            btnIO.Visible = chkIO.Checked;
        }

        private void chkSMS_CheckedChanged(object sender, EventArgs e)
        {
            btnSMS.Visible = chkSMS.Checked;
        }

        private void chkEmail_CheckedChanged(object sender, EventArgs e)
        {
            btnEmail.Visible = chkEmail.Checked;
        }

        private void btnIO_Click(object sender, EventArgs e)
        {
            frmIODevice frm = new frmIODevice();
            
            if (frm.ShowDialog() == DialogResult.OK)
            {
            }
        }

        private void btnSMS_Click(object sender, EventArgs e)
        {
            // Cấu hình gửi tin (Email/Zalo/SMS) dùng chung một form; việc gửi do CMS-AIS thực hiện
            new frmCauHinhThongBao().ShowDialog();
        }

        private void btnEmail_Click(object sender, EventArgs e)
        {
            new frmCauHinhThongBao().ShowDialog();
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