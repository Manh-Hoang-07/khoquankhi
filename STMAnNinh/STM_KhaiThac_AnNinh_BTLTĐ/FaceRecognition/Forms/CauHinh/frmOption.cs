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
                btnSave.Enabled = DungChung.configs.currentUser.Has("system.manage");

                //// cho phép người sử dụng thu nhỏ chương trình xuống khay hệ thống

                #region company info
                groupBoxCompany.Enabled = StaticPool.isMaster;
                txtCompanyName.ReadOnly = txtCompanyAddress.ReadOnly = StaticPool.isDemo;
                btnOpenLogoFile.Enabled = !StaticPool.isDemo;
                // nhập rỗng thì lưu rỗng và hiển thị rỗng (không tự điền giá trị mặc định)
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
                StaticPool.SetValue(numSoKhuonMatPhanTrang, DungChung.configs.soKhuonMatPhanTrang);

                StaticPool.SetValue(numTGGomNhom, DungChung.configs.tgGomNhom);
                chkLuuKMKhongCoDacTrung.Checked = DungChung.configs.isLuuKMKhongCoDacTrung;
        
                StaticPool.SetValue(numNguongScoreThapNhat, (decimal)DungChung.configs.nguongScoreThapNhat);
                StaticPool.SetValue(numNguongScoreCaoNhat, (decimal)DungChung.configs.nguongScoreCaoNhat);
                StaticPool.SetValue(trackBar1, DungChung.configs.nguongChonTrackbarDoiChieu);
                if(DungChung.configs.nguongChonTrackbarDoiChieu2 > 0)
                    StaticPool.SetValue(trackBar2, DungChung.configs.nguongChonTrackbarDoiChieu2);

                StaticPool.SetValue(numDoRongKMNguong2, DungChung.configs.doRongKMNguong2);

                StaticPool.SetValue(numGHKetQuaTrongElasticSearch, DungChung.configs.ghKetQuaTrongElasticSearch);
                StaticPool.SetValue(numSoThangLuuDuLieuFaceSearch, DungChung.configs.soThangLuuDuLieuFaceSearch);
                chkGomNhomDoiChieuGiong.Checked = DungChung.configs.isGomNhomDoiChieuGiong;
                chkGomNhomDoiChieuKhac.Checked = DungChung.configs.isGomNhomDoiChieuKhac;
                StaticPool.SetValue(numScoreGHGomNhomNguoiLa, (decimal)DungChung.configs.diemGHGomNhomDoiChieuKhac);
                chkTuoiGioiTinh.Checked = DungChung.configs.isTuoiGioiTinh;
                chkHienKemAnhDK.Checked = DungChung.configs.isHienKemAnhDangKy;
                chkDatNguongRiengChoMatRoNet.Checked = DungChung.configs.isDatNguongRiengChoMatRoNet;
                panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
                chkFaceEmotion.Checked = DungChung.configs.isFaceEmotion;
                chkFaceKhauTrang.Checked = DungChung.configs.isFaceKhauTrangKinhRau;
                             
                chkHienMauDoiTuong.Checked = DungChung.configs.isHienMauDoiTuongCanhBao;
                StaticPool.SetValue(numTGHienCanhBao, DungChung.configs.thoiGianHienCanhBaoPopup);

                #endregion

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
                chkIO.Checked = DungChung.configs.isIO;
                chkSMS.Checked = DungChung.configs.isSMS;
                chkEmail.Checked = DungChung.configs.isEmail;
                txtAPIFaceIP.Text = DungChung.configs.apiFaceIP;
                StaticPool.SetValue(numAPIFacePort, DungChung.configs.apiFacePort);
                txtAPIFaceKey.Text = DungChung.configs.apiFaceKey;
                txtDuongDanVLC.Text = DungChung.configs.vlcLink;
                chkMayNoiBoCATP.Checked = DungChung.configs.isMayNoiBoCATP;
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
            DungChung.configs.isLockMaxMinProgram = chkPermitMaxMinProgram.Checked;
            DungChung.configs.isKhoiDongLaiPMLuc0Gio = chkKhoiDongLaiPMLuc0Gio.Checked;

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

            DungChung.configs.apiFaceIP = txtAPIFaceIP.Text;
            DungChung.configs.apiFacePort = (int)numAPIFacePort.Value;
            DungChung.configs.apiFaceKey = txtAPIFaceKey.Text;

            DungChung.configs.vlcLink = txtDuongDanVLC.Text;
            DungChung.configs.isMayNoiBoCATP = chkMayNoiBoCATP.Checked;
            #endregion

            #region các giá trị trong Option

            DungChung.configs.soBanGhiPhanTrang = (int)numSoBanGhiPhanTrang.Value;
            DungChung.configs.soKhuonMatPhanTrang = (int)numSoKhuonMatPhanTrang.Value;

            DungChung.configs.isIO = chkIO.Checked;
            DungChung.configs.isSMS = chkSMS.Checked;
            DungChung.configs.isEmail = chkEmail.Checked;

            DungChung.configs.isLuuKMKhongCoDacTrung = chkLuuKMKhongCoDacTrung.Checked;
      
            DungChung.configs.tgGomNhom = (int)numTGGomNhom.Value;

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
            DungChung.configs.diemGHGomNhomDoiChieuKhac = (double)numScoreGHGomNhomNguoiLa.Value;
            DungChung.configs.isTuoiGioiTinh = chkTuoiGioiTinh.Checked;
            DungChung.configs.isHienKemAnhDangKy = chkHienKemAnhDK.Checked;
            DungChung.configs.isFaceEmotion = chkFaceEmotion.Checked;
            DungChung.configs.isFaceKhauTrangKinhRau = chkFaceKhauTrang.Checked;

            DungChung.configs.isHienMauDoiTuongCanhBao = chkHienMauDoiTuong.Checked;         
            DungChung.configs.thoiGianHienCanhBaoPopup = (int)numTGHienCanhBao.Value;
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
                string retStr = DungChung.configs.sendGet(server_path);

                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    DungChung.configs.apiFaceKey = DungChung.configs.Encrypt(key);
                    txtAPIFaceKey.Text = DungChung.configs.apiFaceKey;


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