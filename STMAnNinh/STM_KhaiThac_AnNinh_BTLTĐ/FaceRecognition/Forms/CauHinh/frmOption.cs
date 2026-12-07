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
using STM_KhaiThac_AnNinh.Forms.Main;

namespace STM_KhaiThac_AnNinh.Forms.CauHinh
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
                btnSave.Enabled = MainForm.configs.currentUser.Has("system.manage");

                //// cho phép người sử dụng thu nhỏ chương trình xuống khay hệ thống

                #region company info
                groupBoxCompany.Enabled = StaticPool.isMaster;
                txtCompanyName.ReadOnly = txtCompanyAddress.ReadOnly = StaticPool.isDemo;
                btnOpenLogoFile.Enabled = !StaticPool.isDemo;
                // nhập rỗng thì lưu rỗng và hiển thị rỗng (không tự điền giá trị mặc định)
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
                StaticPool.SetValue(numSoKhuonMatPhanTrang, MainForm.configs.soKhuonMatPhanTrang);

                StaticPool.SetValue(numTGGomNhom, MainForm.configs.tgGomNhom);
                chkLuuKMKhongCoDacTrung.Checked = MainForm.configs.isLuuKMKhongCoDacTrung;
        
                StaticPool.SetValue(numNguongScoreThapNhat, (decimal)MainForm.configs.nguongScoreThapNhat);
                StaticPool.SetValue(numNguongScoreCaoNhat, (decimal)MainForm.configs.nguongScoreCaoNhat);
                StaticPool.SetValue(trackBar1, MainForm.configs.nguongChonTrackbarDoiChieu);
                if(MainForm.configs.nguongChonTrackbarDoiChieu2 > 0)
                    StaticPool.SetValue(trackBar2, MainForm.configs.nguongChonTrackbarDoiChieu2);

                StaticPool.SetValue(numDoRongKMNguong2, MainForm.configs.doRongKMNguong2);

                StaticPool.SetValue(numGHKetQuaTrongElasticSearch, MainForm.configs.ghKetQuaTrongElasticSearch);
                StaticPool.SetValue(numSoThangLuuDuLieuFaceSearch, MainForm.configs.soThangLuuDuLieuFaceSearch);
                chkGomNhomDoiChieuGiong.Checked = MainForm.configs.isGomNhomDoiChieuGiong;
                chkGomNhomDoiChieuKhac.Checked = MainForm.configs.isGomNhomDoiChieuKhac;
                StaticPool.SetValue(numScoreGHGomNhomNguoiLa, (decimal)MainForm.configs.diemGHGomNhomDoiChieuKhac);
                chkTuoiGioiTinh.Checked = MainForm.configs.isTuoiGioiTinh;
                chkHienKemAnhDK.Checked = MainForm.configs.isHienKemAnhDangKy;
                chkDatNguongRiengChoMatRoNet.Checked = MainForm.configs.isDatNguongRiengChoMatRoNet;
                panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
                chkFaceEmotion.Checked = MainForm.configs.isFaceEmotion;
                chkFaceKhauTrang.Checked = MainForm.configs.isFaceKhauTrangKinhRau;
                             
                chkHienMauDoiTuong.Checked = MainForm.configs.isHienMauDoiTuongCanhBao;
                StaticPool.SetValue(numTGHienCanhBao, MainForm.configs.thoiGianHienCanhBaoPopup);

                #endregion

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
                chkIO.Checked = MainForm.configs.isIO;
                chkSMS.Checked = MainForm.configs.isSMS;
                chkEmail.Checked = MainForm.configs.isEmail;
                txtAPIFaceIP.Text = MainForm.configs.apiFaceIP;
                StaticPool.SetValue(numAPIFacePort, MainForm.configs.apiFacePort);
                txtAPIFaceKey.Text = MainForm.configs.apiFaceKey;
                txtDuongDanVLC.Text = MainForm.configs.vlcLink;
                chkMayNoiBoCATP.Checked = MainForm.configs.isMayNoiBoCATP;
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
            MainForm.configs.isLockMaxMinProgram = chkPermitMaxMinProgram.Checked;
            MainForm.configs.isKhoiDongLaiPMLuc0Gio = chkKhoiDongLaiPMLuc0Gio.Checked;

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
                string tenOCung = "D";
                double fullspace = 0;
                if (MainForm.configs.CheckDungLuongFullOCung(tenOCung, ref fullspace))
                {
                    double half_FullSpace = fullspace / 2;
                    if (MainForm.configs.dungLuongXoaTran > half_FullSpace)
                    {
                        MessageBox.Show(StaticPool.language != "en-US" ? "Dung lượng xóa tràn lớn hơn nửa dung lượng ổ cứng !!!" : "The overflow deletion capacity is larger than half of the hard drive capacity!!!");
                        MainForm.configs.dungLuongXoaTran = (int)half_FullSpace;
                    }
                }
            }

            MainForm.configs.apiFaceIP = txtAPIFaceIP.Text;
            MainForm.configs.apiFacePort = (int)numAPIFacePort.Value;
            MainForm.configs.apiFaceKey = txtAPIFaceKey.Text;

            MainForm.configs.vlcLink = txtDuongDanVLC.Text;
            MainForm.configs.isMayNoiBoCATP = chkMayNoiBoCATP.Checked;
            #endregion

            #region các giá trị trong Option

            MainForm.configs.soBanGhiPhanTrang = (int)numSoBanGhiPhanTrang.Value;
            MainForm.configs.soKhuonMatPhanTrang = (int)numSoKhuonMatPhanTrang.Value;

            MainForm.configs.isIO = chkIO.Checked;
            MainForm.configs.isSMS = chkSMS.Checked;
            MainForm.configs.isEmail = chkEmail.Checked;

            MainForm.configs.isLuuKMKhongCoDacTrung = chkLuuKMKhongCoDacTrung.Checked;
      
            MainForm.configs.tgGomNhom = (int)numTGGomNhom.Value;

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
            MainForm.configs.diemGHGomNhomDoiChieuKhac = (double)numScoreGHGomNhomNguoiLa.Value;
            MainForm.configs.isTuoiGioiTinh = chkTuoiGioiTinh.Checked;
            MainForm.configs.isHienKemAnhDangKy = chkHienKemAnhDK.Checked;
            MainForm.configs.isFaceEmotion = chkFaceEmotion.Checked;
            MainForm.configs.isFaceKhauTrangKinhRau = chkFaceKhauTrang.Checked;

            MainForm.configs.isHienMauDoiTuongCanhBao = chkHienMauDoiTuong.Checked;         
            MainForm.configs.thoiGianHienCanhBaoPopup = (int)numTGHienCanhBao.Value;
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
                string retStr = MainForm.configs.sendGet(server_path);

                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    MainForm.configs.apiFaceKey = MainForm.configs.Encrypt(key);
                    txtAPIFaceKey.Text = MainForm.configs.apiFaceKey;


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