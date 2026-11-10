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

namespace STM_KhaiThac_AnNinh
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
                btnSave.Enabled = MainForm.configs.currentUser.CauHinhHeThong;

                // khởi động cùng với windows
                //chkAutoStartWithWindows.Checked = SystemUntils.IsProgramStartWithWindows(this.ProductName);
                //// cho phép người sử dụng thu nhỏ chương trình xuống khay hệ thống
                //chkPermitMaxMinProgram.Checked = MainForm.configs.isLockMaxMinProgram;
                //chkKhoiDongLaiPMLuc0Gio.Checked = MainForm.configs.isKhoiDongLaiPMLuc0Gio;

                #region company info
                groupBoxCompany.Enabled = StaticPool.isMaster;
                txtCompanyName.ReadOnly = txtCompanyAddress.ReadOnly = StaticPool.isDemo;
                btnOpenLogoFile.Enabled = !StaticPool.isDemo;
                if (MainForm.configs.companyName != "")
                    txtCompanyName.Text = MainForm.configs.companyName;
                else
                    txtCompanyName.Text = StaticPool.language != "en-US" ? "CÔNG TY CỔ PHẦN BIỂN BẠC" : "SILVER SEA JSC";
                if (MainForm.configs.companyAddress != "")
                    txtCompanyAddress.Text = MainForm.configs.companyAddress;
                else
                    txtCompanyAddress.Text = StaticPool.language != "en-US" ? "15 B19 NGHĨA TÂN, CẦU GIẤY, HÀ NỘI" : "18th Floor, 789 Tower Building 147 Hoang Quoc Viet, Cau Giay, Hanoi";
                if (MainForm.configs.companyWebsite != "")
                    txtWebsite.Text = MainForm.configs.companyWebsite;
                else
                    txtWebsite.Text = @"https://silversea.vn/";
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

                numSoBanGhiPhanTrang.Value = MainForm.configs.soBanGhiPhanTrang;
                numSoKhuonMatPhanTrang.Value = MainForm.configs.soKhuonMatPhanTrang;

                numTGGomNhom.Value = MainForm.configs.tgGomNhom;
                chkLuuKMKhongCoDacTrung.Checked = MainForm.configs.isLuuKMKhongCoDacTrung;
        
                numNguongScoreThapNhat.Value = (decimal)MainForm.configs.nguongScoreThapNhat;
                numNguongScoreCaoNhat.Value = (decimal)MainForm.configs.nguongScoreCaoNhat;
                trackBar1.Value = MainForm.configs.nguongChonTrackbarDoiChieu;
                if(MainForm.configs.nguongChonTrackbarDoiChieu2 > 0)
                    trackBar2.Value = MainForm.configs.nguongChonTrackbarDoiChieu2;

                numDoRongKMNguong2.Value = MainForm.configs.doRongKMNguong2;

                numGHKetQuaTrongElasticSearch.Value = MainForm.configs.ghKetQuaTrongElasticSearch;
                numSoThangLuuDuLieuFaceSearch.Value = MainForm.configs.soThangLuuDuLieuFaceSearch;
                chkGomNhomDoiChieuGiong.Checked = MainForm.configs.isGomNhomDoiChieuGiong;
                chkGomNhomDoiChieuKhac.Checked = MainForm.configs.isGomNhomDoiChieuKhac;
                numScoreGHGomNhomNguoiLa.Value = (decimal)MainForm.configs.diemGHGomNhomDoiChieuKhac;
                chkTuoiGioiTinh.Checked = MainForm.configs.isTuoiGioiTinh;
                chkHienKemAnhDK.Checked = MainForm.configs.isHienKemAnhDangKy;
                chkDatNguongRiengChoMatRoNet.Checked = MainForm.configs.isDatNguongRiengChoMatRoNet;
                panel2.Enabled = chkDatNguongRiengChoMatRoNet.Checked;
                chkFaceEmotion.Checked = MainForm.configs.isFaceEmotion;
                chkFaceKhauTrang.Checked = MainForm.configs.isFaceKhauTrangKinhRau;
                             
                chkHienMauDoiTuong.Checked = MainForm.configs.isHienMauDoiTuongCanhBao;
                numTGHienCanhBao.Value = MainForm.configs.thoiGianHienCanhBaoPopup;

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

                numSoNgayXoaDuLieuTuDong.Value = MainForm.configs.soNgayTuDongXoaDuLieu;
                if (MainForm.configs.dungLuongXoaTran <= 0)
                    MainForm.configs.dungLuongXoaTran = 1;

                numDungLuongXoaTran.Value = MainForm.configs.dungLuongXoaTran;
                chkIO.Checked = MainForm.configs.isIO;
                chkSMS.Checked = MainForm.configs.isSMS;
                chkEmail.Checked = MainForm.configs.isEmail;
                txtAPIFaceIP.Text = MainForm.configs.apiFaceIP;
                numAPIFacePort.Value = MainForm.configs.apiFacePort;
                txtAPIFaceKey.Text = MainForm.configs.apiFaceKey;
                txtDuongDanVLC.Text = MainForm.configs.vlcLink;
                chkMayNoiBoCATP.Checked = MainForm.configs.isMayNoiBoCATP;
                trackBar1_Scroll(null, null);
                trackBar2_Scroll(null, null);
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
            //MainForm.configs.RequestUpdateMoneyMode();
            //MainForm.configs.RequestUpdateOption();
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
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            trackBar1.Value = 8;
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
        }

        private void btnDiemMacDinh2_Click(object sender, EventArgs e)
        {
            trackBar2.Value = 9;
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
                //MessageBox.Show(retStr);

                if (retStr != "")
                {
                    string key = "ToiYeuBienBac=" + retStr.ToUpper();
                    MainForm.configs.apiFaceKey = MainForm.configs.Encrypt(key);
                    txtAPIFaceKey.Text = MainForm.configs.apiFaceKey;
                    //MessageBox.Show(MainForm.configs.apiFaceKey);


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
            frmSMS frm = new frmSMS();
            if (frm.ShowDialog() == DialogResult.OK)
            {
            }
        }

        private void btnEmail_Click(object sender, EventArgs e)
        {
            frmEmail frm = new frmEmail();
            if (frm.ShowDialog() == DialogResult.OK)
            {
            }
        }


        //#region Sửa form
        //private int borderSize = 3;
        //private Size formSize;

        //private void CustomizeForm()
        //{
        //    _MinButton.BZBackColor = lblTieuDe.BackColor;
        //    _MaxButton.BZBackColor = lblTieuDe.BackColor;
        //    _CloseButton.BZBackColor = lblTieuDe.BackColor;
        //    this.FormBorderStyle = FormBorderStyle.FixedDialog;

        //    this.BackColor = StaticPool.SilverSeaColors.Color_MainFormBackground;//Border color
        //    this.Padding = new Padding(borderSize); //Border size
        //    this.Resize += new System.EventHandler(this.ResizeForm);

        //    this._MinButton.Click += new System.EventHandler(this._MinButton_Click);
        //    this._MaxButton.Click += new System.EventHandler(this._MaxButton_Click);
        //    this._CloseButton.Click += new System.EventHandler(this._CloseButton_Click);

        //    this._MinButton.Visible = false;
        //    this._MaxButton.Visible = false;
        //    // this._CloseButton.Visible = false;

        //    lblTieuDe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);

        //}

        //private void _CloseButton_Click(object sender, EventArgs e)
        //{
        //    this.Close();
        //}

        //private void _MaxButton_Click(object sender, EventArgs e)
        //{
        //    if (this.WindowState == FormWindowState.Normal)
        //    {
        //        formSize = this.ClientSize;
        //        this.WindowState = FormWindowState.Maximized;
        //        _MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
        //    }
        //    else
        //    {
        //        this.WindowState = FormWindowState.Normal;
        //        this.Size = formSize;
        //        _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
        //    }
        //}

        //private void _MinButton_Click(object sender, EventArgs e)
        //{
        //    this.WindowState = FormWindowState.Minimized;
        //}

        //private void ResizeForm(object sender, EventArgs e)
        //{
        //    switch (this.WindowState)
        //    {
        //        case FormWindowState.Maximized: //Maximized form (After)
        //            this.Padding = new Padding(8, 8, 8, 8);
        //            break;
        //        case FormWindowState.Normal: //Restored form (After)
        //            if (this.Padding.Top != borderSize)
        //                this.Padding = new Padding(borderSize);
        //            break;
        //    }
        //}

        //private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        //{
        //    ReleaseCapture();
        //    SendMessage(this.Handle, 0x112, 0xf012, 0);
        //}

        ////Drag Form
        //[DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        //private extern static void ReleaseCapture();
        //[DllImport("user32.DLL", EntryPoint = "SendMessage")]
        //private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        ////Overridden methods
        //protected override void WndProc(ref Message m)
        //{
        //    const int WM_NCCALCSIZE = 0x0083;//Standar Title Bar - Snap Window
        //    const int WM_SYSCOMMAND = 0x0112;
        //    const int SC_MINIMIZE = 0xF020; //Minimize form (Before)
        //    const int SC_RESTORE = 0xF120; //Restore form (Before)
        //    const int WM_NCHITTEST = 0x0084;//Win32, Mouse Input Notification: Determine what part of the window corresponds to a point, allows to resize the form.
        //    const int resizeAreaSize = 10;

        //    #region Form Resize
        //    // Resize/WM_NCHITTEST values
        //    const int HTCLIENT = 1; //Represents the client area of the window
        //    const int HTLEFT = 10;  //Left border of a window, allows resize horizontally to the left
        //    const int HTRIGHT = 11; //Right border of a window, allows resize horizontally to the right
        //    const int HTTOP = 12;   //Upper-horizontal border of a window, allows resize vertically up
        //    const int HTTOPLEFT = 13;//Upper-left corner of a window border, allows resize diagonally to the left
        //    const int HTTOPRIGHT = 14;//Upper-right corner of a window border, allows resize diagonally to the right
        //    const int HTBOTTOM = 15; //Lower-horizontal border of a window, allows resize vertically down
        //    const int HTBOTTOMLEFT = 16;//Lower-left corner of a window border, allows resize diagonally to the left
        //    const int HTBOTTOMRIGHT = 17;//Lower-right corner of a window border, allows resize diagonally to the right

        //    ///<Doc> More Information: https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest </Doc>

        //    if (m.Msg == WM_NCHITTEST)
        //    { //If the windows m is WM_NCHITTEST
        //        base.WndProc(ref m);
        //        if (this.WindowState == FormWindowState.Normal)//Resize the form if it is in normal state
        //        {
        //            if ((int)m.Result == HTCLIENT)//If the result of the m (mouse pointer) is in the client area of the window
        //            {
        //                Point screenPoint = new Point(m.LParam.ToInt32()); //Gets screen point coordinates(X and Y coordinate of the pointer)                           
        //                Point clientPoint = this.PointToClient(screenPoint); //Computes the location of the screen point into client coordinates                          

        //                if (clientPoint.Y <= resizeAreaSize)//If the pointer is at the top of the form (within the resize area- X coordinate)
        //                {
        //                    if (clientPoint.X <= resizeAreaSize) //If the pointer is at the coordinate X=0 or less than the resizing area(X=10) in 
        //                        m.Result = (IntPtr)HTTOPLEFT; //Resize diagonally to the left
        //                    else if (clientPoint.X < (this.Size.Width - resizeAreaSize))//If the pointer is at the coordinate X=11 or less than the width of the form(X=Form.Width-resizeArea)
        //                        m.Result = (IntPtr)HTTOP; //Resize vertically up
        //                    else //Resize diagonally to the right
        //                        m.Result = (IntPtr)HTTOPRIGHT;
        //                }
        //                else if (clientPoint.Y <= (this.Size.Height - resizeAreaSize)) //If the pointer is inside the form at the Y coordinate(discounting the resize area size)
        //                {
        //                    if (clientPoint.X <= resizeAreaSize)//Resize horizontally to the left
        //                        m.Result = (IntPtr)HTLEFT;
        //                    else if (clientPoint.X > (this.Width - resizeAreaSize))//Resize horizontally to the right
        //                        m.Result = (IntPtr)HTRIGHT;
        //                }
        //                else
        //                {
        //                    if (clientPoint.X <= resizeAreaSize)//Resize diagonally to the left
        //                        m.Result = (IntPtr)HTBOTTOMLEFT;
        //                    else if (clientPoint.X < (this.Size.Width - resizeAreaSize)) //Resize vertically down
        //                        m.Result = (IntPtr)HTBOTTOM;
        //                    else //Resize diagonally to the right
        //                        m.Result = (IntPtr)HTBOTTOMRIGHT;
        //                }
        //            }
        //        }
        //        return;
        //    }
        //    #endregion

        //    //Remove border and keep snap window
        //    if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
        //    {
        //        return;
        //    }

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

        //        if (wParam == SC_MINIMIZE)  //Before
        //            formSize = this.ClientSize;
        //        if (wParam == SC_RESTORE)// Restored form(Before)
        //            this.Size = formSize;
        //    }
        //    base.WndProc(ref m);
        //}

        //#endregion

    }


}