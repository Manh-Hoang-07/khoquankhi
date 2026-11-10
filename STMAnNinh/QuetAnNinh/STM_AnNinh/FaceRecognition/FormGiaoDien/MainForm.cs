#region Using 
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Linq;
using System.Drawing.Imaging;
using System.Threading;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using RestSharp;
using ClipperLib;
using System.Timers;
using Serilog.Core;
using System.ServiceProcess;
using System.Runtime.InteropServices;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.ObjectControl;
using STM_AnNinh.FormThietLapCauHinh;
using SPM;
using SilverSea.Registration;
using STM_AnNinh.FormBaoCao;
using CefSharp.DevTools.IO;
using SilverSea.Files;
using Nest;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;

#endregion

namespace STM_AnNinh
{
    public partial class MainForm : Form
    {
        #region variable
        public static Grapevine.Server.RestServer restServer = new Grapevine.Server.RestServer();
        public static Configuration configs = new Configuration();
        FileUploader fileUploader;
        // worker to reconnect sql server
        private int databaseReconnectIndex = 0;

        public static RecycleController recycleController = new RecycleController();
        #endregion

        #region constructor
        public MainForm()
        {
            try
            {
                string savedLanguage = Properties.Settings.Default.AppLanguage;
                if (!string.IsNullOrEmpty(savedLanguage))
                {
                    StaticPool.language = savedLanguage;
                    ChangeLanguage(savedLanguage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            InitializeComponent();
            KhoiTaoEventForm();


            leftBoderBtn = new Panel();
            leftBoderBtn.Size = new System.Drawing.Size(3, icbHeThong.Height);
            panelMenu.Controls.Add(leftBoderBtn);
            hideSubMenu();

            // CustomFormEventCLick();
            Configuration.logger.Information("########################################################################################");
            Configuration.logger.Information("Start Application");

            #region load config
            configs.LayThongTinKhaiBao();
            // lấy địa chỉ IP máy này
            configs.GetIPAddress();

            // lay thoi gian may chu
            configs.ServerTimeNow = configs.GetDateTimeFromServer();
            #endregion

            this.labelWelcome.Text = StaticPool.SystemName;
            this.Text = StaticPool.SystemName + " - " + configs.oemInfo;
        }
        #endregion

        #region For customize form
        private int borderSize = 3;
        private System.Drawing.Size formSize;

        #region Menu form

        private IconButton currentBtn;
        private Panel leftBoderBtn;
        private Form currentChildForm;
        private void CollapseMenu()
        {
            if (panelMenu.Width == 230)
            {
                panelMenu.Width = 60;
                tableLayoutPanelTong.Left = tableLayoutPanelTong.Left - 230 + 60;

                //btnMenu.Left = btnMenu.Left - 230 + 60;
                //lblVach.Left = lblVach.Left - 230 + 60;
                //iconCurrentChildForm.Left = iconCurrentChildForm.Left - 230 + 60;
                //labelTitleChildForm.Left = labelTitleChildForm.Left - 230 + 60;
                statusStrip1.Left = statusStrip1.Left - 230 + 60;
                statusStrip1.Width = statusStrip1.Width + 230 - 60;

                tableLayoutPanelTong.Width = tableLayoutPanelTong.Width + 230 - 60;

                labelWelcome.Font = new Font("Arial", 9, FontStyle.Bold);
                lblUserName.Font = new Font("Arial", 9, FontStyle.Bold);
                foreach (Button menuButton in panelMenu.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);
                }


                foreach (Button menuButton in panelSubMenuHeThong.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);
                }

                foreach (Button menuButton in panelSubMenuDuLieu.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);
                }

                foreach (Button menuButton in panelSubMenuBaoCao.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);

                }
                foreach (Button menuButton in panelSubMenuTroGiup.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);
                }
            }
            else
            {
                panelMenu.Width = 230;
                tableLayoutPanelTong.Left = tableLayoutPanelTong.Left + 230 - 60;

                //btnMenu.Left = btnMenu.Left + 230 - 60;
                //lblVach.Left = lblVach.Left + 230 - 60;
                //iconCurrentChildForm.Left = iconCurrentChildForm.Left + 230 - 60;
                //labelTitleChildForm.Left = labelTitleChildForm.Left + 230 - 60;
                statusStrip1.Left = statusStrip1.Left + 230 - 60;


                tableLayoutPanelTong.Width = tableLayoutPanelTong.Width - 230 + 60;

                statusStrip1.Width = statusStrip1.Width - 230 + 60;

                labelWelcome.Font = new Font("Arial", 24, FontStyle.Bold);
                lblUserName.Font = new Font("Arial", 12, FontStyle.Bold);


                foreach (Button menuButton in panelMenu.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(10, 0, 0, 0);
                }

                foreach (Button menuButton in panelSubMenuHeThong.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(15, 0, 0, 0);
                }

                foreach (Button menuButton in panelSubMenuDuLieu.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(15, 0, 0, 0);

                }

                foreach (Button menuButton in panelSubMenuBaoCao.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(15, 0, 0, 0);

                }

                foreach (Button menuButton in panelSubMenuTroGiup.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(15, 0, 0, 0);

                }
            }
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                //open only form
                currentChildForm.Close();
            }
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            //panelBaoCao.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
            labelTitleChildForm.Text = childForm.Text;
        }
        private void ActivateMenuButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DefaultColorForPrevButton();

                //Button
                currentBtn = (IconButton)senderBtn;

                // left border button
                leftBoderBtn.BackColor = Color.Orange;
                leftBoderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBoderBtn.Visible = true;
                leftBoderBtn.BringToFront();

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = Color.White;

                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }


        }
        private void ActivateMenuButtonBottom(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DefaultColorForPrevButton();
                currentBtn = (IconButton)senderBtn;

            }
        }

        private void ActivateSubMenuButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DefaultColorForPrevButton();
                //Button
                currentBtn = (IconButton)senderBtn;
                //currentBtn.BackColor = Color.FromArgb(37,36,88);
                currentBtn.ForeColor = color;
                currentBtn.IconColor = color;
                // left border button
                leftBoderBtn.BackColor = color;
                leftBoderBtn.Location = new Point(0, currentBtn.Parent.Location.Y + currentBtn.Location.Y);
                leftBoderBtn.Visible = true;
                leftBoderBtn.BringToFront();

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = color;


                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }

        private void DefaultColorForPrevButton()
        {
            if (currentBtn != null)
            {
                currentBtn.ForeColor = Color.White;
                currentBtn.IconColor = Color.White;
            }
        }

        private void Reset()
        {
            DefaultColorForPrevButton();
            leftBoderBtn.Visible = false;
            iconCurrentChildForm.IconChar = IconChar.Home;
            iconCurrentChildForm.IconColor = Color.MediumPurple;
        }

        private void showSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                hideSubMenu();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;

            }
        }

        private void hideSubMenu()
        {
            panelSubMenuHeThong.Visible = false;
            panelSubMenuDuLieu.Visible = false;
            panelSubMenuBaoCao.Visible = false;
            panelSubMenuTroGiup.Visible = false;
        }

        #endregion

        #region Cac ham su kien

        private void KhoiTaoEventForm()
        {
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this._CloseButton.Click += new System.EventHandler(this._CloseButton_Click);
            this._MaxButton.Click += new System.EventHandler(this._MaxButton_Click);
            this._MinButton.Click += new System.EventHandler(this._MinButton_Click);
            this.panelTilebar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);
            this.tsStatus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);

        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            AdjustForm();
        }

        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void _CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _MaxButton_Click(object sender, EventArgs e)
        {

            if (this.WindowState == FormWindowState.Normal)
            {
                formSize = this.ClientSize;
                this.WindowState = FormWindowState.Maximized;
                _MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                this.Size = formSize;
                _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
            }
        }

        private void _MinButton_Click(object sender, EventArgs e)
        {
            formSize = this.ClientSize;
            this.WindowState = FormWindowState.Minimized;
        }
        private void AdjustForm()
        {
            switch (this.WindowState)
            {
                case FormWindowState.Maximized: //Maximized form (After)
                    this.Padding = new Padding(8, 8, 8, 8);
                    break;
                case FormWindowState.Normal: //Restored form (After)
                    if (this.Padding.Top != borderSize)
                        this.Padding = new Padding(borderSize);
                    break;
            }

        }

        #endregion

        #region Các hàm Windows
        //Drag Form
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        //Overridden methods
        protected override void WndProc(ref Message m)
        {
            const int WM_NCCALCSIZE = 0x0083;//Standar Title Bar - Snap Window
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020; //Minimize form (Before)
            const int SC_RESTORE = 0xF120; //Restore form (Before)
            const int WM_NCHITTEST = 0x0084;//Win32, Mouse Input Notification: Determine what part of the window corresponds to a point, allows to resize the form.
            const int resizeAreaSize = 10;

            #region Form Resize
            // Resize/WM_NCHITTEST values
            const int HTCLIENT = 1; //Represents the client area of the window
            const int HTLEFT = 10;  //Left border of a window, allows resize horizontally to the left
            const int HTRIGHT = 11; //Right border of a window, allows resize horizontally to the right
            const int HTTOP = 12;   //Upper-horizontal border of a window, allows resize vertically up
            const int HTTOPLEFT = 13;//Upper-left corner of a window border, allows resize diagonally to the left
            const int HTTOPRIGHT = 14;//Upper-right corner of a window border, allows resize diagonally to the right
            const int HTBOTTOM = 15; //Lower-horizontal border of a window, allows resize vertically down
            const int HTBOTTOMLEFT = 16;//Lower-left corner of a window border, allows resize diagonally to the left
            const int HTBOTTOMRIGHT = 17;//Lower-right corner of a window border, allows resize diagonally to the right

            ///<Doc> More Information: https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest </Doc>

            if (m.Msg == WM_NCHITTEST)
            { //If the windows m is WM_NCHITTEST
                base.WndProc(ref m);
                if (this.WindowState == FormWindowState.Normal)//Resize the form if it is in normal state
                {
                    if ((int)m.Result == HTCLIENT)//If the result of the m (mouse pointer) is in the client area of the window
                    {
                        Point screenPoint = new Point(m.LParam.ToInt32()); //Gets screen point coordinates(X and Y coordinate of the pointer)                           
                        Point clientPoint = this.PointToClient(screenPoint); //Computes the location of the screen point into client coordinates                          

                        if (clientPoint.Y <= resizeAreaSize)//If the pointer is at the top of the form (within the resize area- X coordinate)
                        {
                            if (clientPoint.X <= resizeAreaSize) //If the pointer is at the coordinate X=0 or less than the resizing area(X=10) in 
                                m.Result = (IntPtr)HTTOPLEFT; //Resize diagonally to the left
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize))//If the pointer is at the coordinate X=11 or less than the width of the form(X=Form.Width-resizeArea)
                                m.Result = (IntPtr)HTTOP; //Resize vertically up
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTTOPRIGHT;
                        }
                        else if (clientPoint.Y <= (this.Size.Height - resizeAreaSize)) //If the pointer is inside the form at the Y coordinate(discounting the resize area size)
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize horizontally to the left
                                m.Result = (IntPtr)HTLEFT;
                            else if (clientPoint.X > (this.Width - resizeAreaSize))//Resize horizontally to the right
                                m.Result = (IntPtr)HTRIGHT;
                        }
                        else
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize diagonally to the left
                                m.Result = (IntPtr)HTBOTTOMLEFT;
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize)) //Resize vertically down
                                m.Result = (IntPtr)HTBOTTOM;
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTBOTTOMRIGHT;
                        }
                    }
                }
                return;
            }
            #endregion

            //Remove border and keep snap window
            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
            {
                return;
            }

            //Keep form size when it is minimized and restored. Since the form is resized because it takes into account the size of the title bar and borders.
            if (m.Msg == WM_SYSCOMMAND)
            {
                /// <see cref="https://docs.microsoft.com/en-us/windows/win32/menurc/wm-syscommand"/>
                /// Quote:
                /// In WM_SYSCOMMAND messages, the four low - order bits of the wParam parameter 
                /// are used internally by the system.To obtain the correct result when testing 
                /// the value of wParam, an application must combine the value 0xFFF0 with the 
                /// wParam value by using the bitwise AND operator.
                int wParam = (m.WParam.ToInt32() & 0xFFF0);

                if (wParam == SC_MINIMIZE)  //Before
                    formSize = this.ClientSize;
                if (wParam == SC_RESTORE)// Restored form(Before)
                    this.Size = formSize;
            }
            base.WndProc(ref m);
        }
        #endregion
        #endregion

        #region load main form        
        private void MainForm_Load(object sender, EventArgs e)
        {
            fileUploader = new FileUploader(Configuration.ipSyncImageServer, Configuration.portSyncImage, Configuration.tokenSyncImage);
            tsSync_Server.Text = "Sync: " + Configuration.ipSyncImageServer;
            if (StaticPool.language == "vi")
            {
                icbTG_NgonNgu.Tag = "English";
            }
            else
            {
                icbTG_NgonNgu.Tag = "Tiếng việt";
            }

            if (StaticPool.language == "en-US")
            {
                icbHeThong.Tag = "SYSTEM";
                icbHT_QuantriNguoiDung.Tag = "Users";
                icbHT_DoiMatKhau.Tag = "Change Password";
                icbHT_TuyChon.Tag = "Option";
                icbCamSetting.Tag = "Configuration camera";
                icbDuLieu.Tag = "DATA";
                icbBaoCao.Tag = "REPORTS";
                icbBSSuKien.Tag = "Vehicle events";
                icbBSAnh.Tag = "Vehicle images";
                icbKMSuKien.Tag = "Face events";
                icbANSuKien.Tag = "Security events";
                icbThongKeBS.Tag = "Vehicle statistics";
                //doi chieu khuon mat
                //icbDCKhuonMat.Tag = "Face matching";
                icbBanDoSo.Tag = "Live map";
                icbDL_DuLieuHeThong.Tag = "System data";
                icbDL_DSDiemGS.Tag = "Locations";
                icbDL_DSKhuonMatCB.Tag = "Register face";
                icbDL_DSBienSoCB.Tag = "Register vehicle";
                icbTroGiup.Tag = "SUPPORT";
                icbTG_HDSD.Tag = "User manual";
                icbTG_HoTroOnline.Tag = "Online support";
                //icbTG_NgonNgu.Tag = "English";
                icbTG_GioiThieu.Tag = "About";
                lblUserName.Tag = "Not Logged In";
                icbDangNhap.Tag = "SIGN IN";
                icbDangXuat.Tag = "LOG OUT";
                icbThoat.Tag = "EXIT";
            }
            else
            {
                icbHeThong.Tag = "HỆ THỐNG";
                icbHT_QuantriNguoiDung.Tag = "Quản trị người dùng";
                icbHT_DoiMatKhau.Tag = "Đổi mật khẩu";
                icbHT_TuyChon.Tag = "Tùy chọn";
                icbCamSetting.Tag = "Thiết lập camera";
                icbDuLieu.Tag = "DỮ LIỆU";
                icbBaoCao.Tag = "BÁO CÁO";
                icbDL_DuLieuHeThong.Tag = "Dữ liệu hệ thống";
                icbDL_DSDiemGS.Tag = "DS điểm giám sát";
                icbDL_DSKhuonMatCB.Tag = "DS k/mặt cảnh báo";
                icbDL_DSBienSoCB.Tag = "DS b/số cảnh báo";
                icbTroGiup.Tag = "TRỢ GIÚP";
                icbTG_HDSD.Tag = "Hướng dẫn sử dụng";
                icbTG_HoTroOnline.Tag = "Hỗ trợ online";
                //icbTG_NgonNgu.Tag = "English";
                icbTG_GioiThieu.Tag = "Giới thiệu";
                lblUserName.Tag = "Chưa đăng nhập";
                icbDangNhap.Tag = "Đăng nhập";
                icbDangXuat.Tag = "Đăng xuất";
                icbThoat.Tag = "Thoát";
            }

            if (StaticPool.isCoKhuonMat)
            {
                icbDL_DSKhuonMatCB.Visible = true;
                icbKMSuKien.Visible = true;
                tsFaceServer.Visible = true;

            }
            else
            {
                tsFaceServer.Visible = false;
                icbKMSuKien.Visible = false;
                icbDL_DSKhuonMatCB.Visible = false;
            }
            if (StaticPool.isCoBienSo)
            {
                icbBSSuKien.Visible = true;
                icbBSAnh.Visible = true;
                icbDL_DSBienSoCB.Visible = true;
                tsANPRServer.Visible = true;

            }
            else
            {
                tsANPRServer.Visible = false;
                icbBSSuKien.Visible = false;
                icbBSAnh.Visible = false;
                icbDL_DSBienSoCB.Visible = false;
            }

            if (StaticPool.isCoDamDong || StaticPool.isCoKhoiChay || StaticPool.isCoVungCam)
            {
                icbANSuKien.Visible = true;
            }
            else
            {
                icbANSuKien.Visible = false;
            }

            if (StaticPool.isShowAbout)
            {
                icbTG_GioiThieu.Visible = true;
            }
            else
            {
                icbTG_GioiThieu.Visible = false;
            }

            chkGomNhomGiong.Checked = configs.isGomNhomDoiChieuGiong;
            chkGomNhomKhac.Checked = configs.isGomNhomDoiChieuKhac;

            #region For customize form
            formSize = this.ClientSize;
            if (this.WindowState == FormWindowState.Normal)
            {
                _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
            }
            else
            {
                _MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
            }
            #endregion

            btnMenu_Click(null, null);

            Environment.CurrentDirectory = Application.StartupPath;
            // notify icon
            //titleApp = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>().Title;
            notifyIcon1.Text = StaticPool.SystemName;
            notifyIcon1.BalloonTipText = StaticPool.SystemName;
            notifyIcon1.BalloonTipTitle = StaticPool.SystemName;

            //if (Screen.FromControl(this).Bounds.Width < 1900)
            //{
            //    labelCamera.Font = new Font("Arial", 10, FontStyle.Regular);
            //    labelNhanVien.Font = new Font("Arial", 10, FontStyle.Regular);
            //    labelKhuonMat.Font = new Font("Arial", 10, FontStyle.Regular);
            //}

            // TITLE
            this.Text = StaticPool.SystemName + " - Version " + Application.ProductVersion + StaticPool.demoCode;
            //this.Text += " - Version " + Application.ProductVersion;

            // hiển thị tên công ty ở status bar
            if (configs.companyName != "")
            {
                tsStatus.Text = configs.companyName;
            }

            // cập nhật trạng thái CSDL
            tsMainDatabaseStatus.Text = "Database: " + Configuration.IPMayChu + "\\" + Configuration.databaseName;

            // start timer for update status
            timerStatus.Start();
            // start timer for synchronize datetime
            ServerTime.Start();

            configs.LoadAppSettingFile();

            #region login
            Login(null);
            #endregion

            configs.ptdt_a = (double)(configs.nguongScoreCaoNhat * 100 - configs.nguongScoreThapNhat * 100) / (100 - 50);
            configs.ptdt_b = configs.nguongScoreThapNhat * 100 - configs.ptdt_a * 50;
            configs.diemDoiChieuGH = (configs.nguongChonTrackbarDoiChieu * configs.ptdt_a + configs.ptdt_b) * 0.01;

            if (configs.nguongChonTrackbarDoiChieu2 > 0)
                configs.diemDoiChieuGH2 = (configs.nguongChonTrackbarDoiChieu2 * configs.ptdt_a + configs.ptdt_b) * 0.01;

            // gom nhóm
            chkGomNhomGiong.Checked = configs.isGomNhomDoiChieuGiong;
            chkGomNhomKhac.Checked = configs.isGomNhomDoiChieuKhac;

            // start lane
            StartCamera();

            // start MQTT
            StartMqttClient();

            Task.Run(() => configs.DeleteSnapshotTempFiles());
            DatLaiLayoutGiaoDien();
            Task.Run(() => configs.taoBangLuuDuLieu());

            if (!TuDongXoaDuLieuWorker.IsBusy)
            {
                lastTimeRecycleImageFolder = DateTime.UtcNow;
                TuDongXoaDuLieuWorker.RunWorkerAsync();
            }
            if (Configuration.uriES == "127.0.0.1")
            {
                trangthaiES_Server = MainForm.configs.GetStatus_Elasticsearch_service();
            }
            
            tsTrangThaiES.Text = "ES " + trangthaiES_Server;
            //_MaxButton_Click(null, null);
            //this.SetDesktopLocation(960, 0);
            this.WindowState = FormWindowState.Maximized;

            if (Configuration.allowSaveToFTP)
            {
                tsSync_Server.Visible = true;
            }
            else tsSync_Server.Visible = false;

            if (StaticPool.isCoKhuonMat && !string.IsNullOrEmpty(configs.apiFacePath) && !configs.CheckAIServiceHttp(configs.apiFaceIP, configs.apiFacePort))
            {
                configs.StartService(MainForm.configs.apiFacePath);
            }

            if (StaticPool.isCoBienSo && !string.IsNullOrEmpty(configs.apiBienSoPath) && !configs.CheckAIServiceHttp(configs.apiBienSoIP, configs.apiBienSoPort))
            {
                configs.StartService(MainForm.configs.apiBienSoPath);
            }

            if (StaticPool.isCoVungCam && !string.IsNullOrEmpty(configs.apiHeadPath) && !configs.CheckAIServiceHttp(configs.apiHeadIP, configs.apiHeadPort))
            {
                configs.StartService(MainForm.configs.apiHeadPath);
            }
        }


        private void callVBScipt(string vbsDirPath, string vbsName)
        {
            Process scriptProc = new Process();
            scriptProc.StartInfo.FileName = @"cscript";
            scriptProc.StartInfo.WorkingDirectory = vbsDirPath; //<---very important 
            scriptProc.StartInfo.Arguments = string.Format("//B //Nologo {0}", vbsName);
            scriptProc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden; //prevent console window from popping up
            scriptProc.Start();
            scriptProc.WaitForExit(); // <-- Optional if you want program running until your script exit
            scriptProc.Close();
        }
        private void DatLaiLayoutGiaoDien()
        {
            try
            {
                //chia theo cột, gồm cột camera và phần còn lại
                TableLayoutColumnStyleCollection styles1 = tableLayoutPanelTong.ColumnStyles;
                ColumnStyle style11 = styles1[0];
                //label camera
                style11.Width = (float)configs.rongPanelCamera;
                ColumnStyle style12 = styles1[1];
                //label camera
                style12.Width = 100 - (float)configs.rongPanelCamera;

                //chia theo hàng
                TableLayoutRowStyleCollection styles2 = tableLayoutPanelTong.RowStyles;
                //hàng cảnh báo                
                RowStyle style21 = styles2[0];
                style21.Height = (float)configs.caoPanelDoiTuong;
                //hàng còn lại
                RowStyle style22 = styles2[1];
                style22.Height = 100 - (float)configs.caoPanelDoiTuong;

                //layout hiển thị ảnh liên tục
                TableLayoutColumnStyleCollection styles3 = tableLayoutPanelDanhSach.ColumnStyles;
                if (configs.rongPanelKhuonMat == 0)
                {
                    //lable khuôn mặt
                    ColumnStyle style30 = styles3[0];
                    style30.Width = 0;
                }
                //panel khuon mat
                ColumnStyle style31 = styles3[1];
                style31.Width = (float)configs.rongPanelKhuonMat;

                if (configs.rongPanelBienSo == 0)
                {
                    //lable bienso
                    ColumnStyle style32 = styles3[2];
                    style32.Width = 0;
                }
                //panel bien so
                ColumnStyle style33 = styles3[3];
                style33.Width = (float)configs.rongPanelBienSo;


                if (configs.rongPanelBienSo + configs.rongPanelKhuonMat == 100)
                {
                    //lable damdong
                    ColumnStyle style34 = styles3[4];
                    style34.Width = 0;
                }
                //panel damdong
                ColumnStyle style35 = styles3[5];
                style35.Width = 100 - (float)configs.rongPanelBienSo - (float)configs.rongPanelKhuonMat;

                // Vẽ panel hiển thị camera (2 cột x 5 hàng)
                TableLayoutColumnStyleCollection stylesCotCam = tableLLayoutPanelCam.ColumnStyles;
                ColumnStyle stylesCotCam1 = stylesCotCam[0];
                ColumnStyle stylesCotCam2 = stylesCotCam[1];

                if (ucCameras.Count <= 6)
                {
                    // Nếu số camera <=5 thì ẩn cột 2
                    stylesCotCam1.Width = 100;
                    stylesCotCam2.Width = 0;
                }
                else
                {
                    // Nếu số camera >5 thì hiển thị cột 2
                    stylesCotCam1.Width = 50;
                    stylesCotCam2.Width = 50;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

        #region START STOP
        List<ucCamera> ucCameras = new List<ucCamera>();
        public const int maxCamera = 10;
        // start lane
        private void StartCamera()
        {
            try
            {
                ucCameras = new List<ucCamera>();

                for (int i = 0; i < configs.tblCameras.Count; i++)
                {
                    ucCamera uc = new ucCamera();
                    uc.APIIndex = i;

                    if (i == 0)
                        panelCam1.Controls.Add(uc);
                    else if (i == 1)
                        panelCam2.Controls.Add(uc);
                    else if (i == 2)
                        panelCam3.Controls.Add(uc);
                    else if (i == 3)
                        panelCam4.Controls.Add(uc);
                    else if (i == 4)
                        panelCam5.Controls.Add(uc);
                    else if (i == 5)
                        panelCam6.Controls.Add(uc);
                    else if (i == 6)
                        panelCam7.Controls.Add(uc);
                    else if (i == 7)
                        panelCam8.Controls.Add(uc);
                    else if (i == 8)
                        panelCam9.Controls.Add(uc);
                    else if (i == 9)
                        panelCam10.Controls.Add(uc);
                    else if (i == 10)
                        panelCam11.Controls.Add(uc);
                    else if (i == 11)
                        panelCam12.Controls.Add(uc);

                    uc.Dock = DockStyle.Fill;
                    uc.NhanDangKMCompleteEvent += MainForm_NhanDangKMCompleteEvent;
                    uc.NhanDangBSCompleteEvent += MainForm_NhanDangBSCompleteEvent;
                    uc.NhanDangDamDongCompleteEvent += MainForm_NhanDangDDCompleteEvent;
                    uc.NhanDangDanhNhauCompleteEvent += MainForm_NhanDangDanhNhauCompleteEvent;
                    uc.NhanDangVungCamCompleteEvent += MainForm_NhanDangVCCompleteEvent;
                    uc.NhanDangKhoiChayCompleteEvent += MainForm_NhanDangKhoiChayCompleteEvent;
                    uc.NhanDangKhauTrangKinhCompleteEvent += MainForm_NhanDangKhauTrangKinhCompleteEvent;
                    uc.NhanDangNgaCompleteEvent += MainForm_NhanDangNgaCompleteEvent;
                    uc.NhanDangRoiDiCompleteEvent += MainForm_NhanDangRoiDiCompleteEvent;
                    uc.indexCamera = i;
                    uc.CurrentCamera = configs.Cameras[i];
                    uc.Start();
                    uc.StartAnalyze();

                    ucCameras.Add(uc);
                    if (!panelKhuonMat1AnhObjects.ContainsKey(configs.Cameras[i].ID))
                    {
                        panelKhuonMat1AnhObjects.Add(configs.Cameras[i].ID, new List<PanelKhuonMat1AnhObject>());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void MainForm_NhanDangBSCompleteEvent(object sender, List<KetQuaObjectAI> listKQBienSos)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiBSLenGiaoDien(listKQBienSos));
            }
        }

        private void MainForm_NhanDangRoiDiCompleteEvent(object sender, KetQuaObjectAI kqRoiDi)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqRoiDi));
            }
        }

        private void MainForm_NhanDangNgaCompleteEvent(object sender, KetQuaObjectAI kqNga)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqNga));
            }
        }

        private void MainForm_NhanDangKhauTrangKinhCompleteEvent(object sender, KetQuaObjectAI kqAnNinh)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqAnNinh));
            }
        }

        private void MainForm_NhanDangKhoiChayCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong));
            }
        }

        private void MainForm_NhanDangDDCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong));
            }
        }

        private void MainForm_NhanDangVCCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong));
            }
        }
        // stop lane
        private void StopCamera(bool stopToExit = false)
        {
            try
            {
                int index = 0;

                for (int i = 0; i < ucCameras.Count; i++)
                {
                    ucCameras[i].NhanDangKMCompleteEvent -= MainForm_NhanDangKMCompleteEvent;
                    ucCameras[i].NhanDangBSCompleteEvent -= MainForm_NhanDangBSCompleteEvent;
                    ucCameras[i].NhanDangKhoiChayCompleteEvent -= MainForm_NhanDangKhoiChayCompleteEvent;
                    ucCameras[i].NhanDangDamDongCompleteEvent -= MainForm_NhanDangDDCompleteEvent;
                    ucCameras[i].NhanDangDanhNhauCompleteEvent -= MainForm_NhanDangDanhNhauCompleteEvent;
                    ucCameras[i].NhanDangVungCamCompleteEvent -= MainForm_NhanDangVCCompleteEvent;
                    ucCameras[i].NhanDangKhauTrangKinhCompleteEvent -= MainForm_NhanDangKhauTrangKinhCompleteEvent;
                    ucCameras[i].NhanDangNgaCompleteEvent -= MainForm_NhanDangNgaCompleteEvent;
                    ucCameras[i].NhanDangRoiDiCompleteEvent -= MainForm_NhanDangRoiDiCompleteEvent;

                    ucCameras[i].StopAnalyze();
                }

                for (int i = 0; i < ucCameras.Count; i++)
                {
                    ucCameras[i].SignalToStop();
                }

                for (int i = 0; i < ucCameras.Count; i++)
                {
                    ucCameras[i].Stop();
                    if (stopToExit)
                        ucCameras[i].StopToExit();
                }

                for (int i = 0; i < ucCameras.Count; i++)
                {
                    if (index == 0)
                        panelCam1.Controls.Clear();
                    else if (index == 1)
                        panelCam2.Controls.Clear();
                    else if (index == 2)
                        panelCam3.Controls.Clear();
                    else if (index == 3)
                        panelCam4.Controls.Clear();
                    else if (index == 4)
                        panelCam5.Controls.Clear();
                    else if (index == 5)
                        panelCam6.Controls.Clear();
                    else if (index == 6)
                        panelCam7.Controls.Clear();
                    else if (index == 7)
                        panelCam8.Controls.Clear();
                    else if (index == 8)
                        panelCam9.Controls.Clear();
                    else if (index == 9)
                        panelCam10.Controls.Clear();
                    else if (index == 10)
                        panelCam11.Controls.Clear();
                    else if (index == 11)
                        panelCam12.Controls.Clear();
                    index++;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void MainForm_NhanDangDanhNhauCompleteEvent(object sender, KetQuaObjectAI kqDanhNhau)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoDanhNhauLenGiaoDien(kqDanhNhau));
            }
        }

        private SilverSea_MqttClient mqtt_publisher = new SilverSea_MqttClient("RetainedMessages_Publisher.json");

        private void StartMqttClient()
        {
            try
            {
                //if (File.Exists(configs.fileCauHinh))
                //{
                //    string docFile = File.ReadAllText(configs.fileCauHinh);
                //    if (docFile != "")
                //    {
                //        configs.view100CauHinh = JsonConvert.DeserializeObject<View100CauHinh>(docFile);
                //    }
                //}

                configs.DeleteSnapshotTempFiles();

                if (configs.thongTinMQTTServer.isSuDungMQTT)
                {
                    // mqtt pulisher
                    mqtt_publisher.ServerIP = configs.thongTinMQTTServer.serverIP;
                    mqtt_publisher.serverPort = configs.thongTinMQTTServer.serverPort;
                    mqtt_publisher.QoSMode = 1;
                    mqtt_publisher.ServerUserName = configs.thongTinMQTTServer.mqttUserName + "";
                    string pass = "";
                    if (!string.IsNullOrEmpty(configs.thongTinMQTTServer.mqttPassword))
                    {
                        pass = CryptorEngine.Decrypt(configs.thongTinMQTTServer.mqttPassword, true);
                    }
                    mqtt_publisher.ServerPassword = pass;
                    mqtt_publisher.Start();
                    //timerLiveImage.Start();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void StopMqttClient()
        {
            try
            {
                if (configs.thongTinMQTTServer.isSuDungMQTT)
                {
                    // mqtt pulisher
                    mqtt_publisher.Stop();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void PublishDataMQTT(string data, string topic)
        {
            try
            {
                mqtt_publisher.Publish(data, topic, false);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                StaticPool.SaveToLogFile(ex.ToString());
            }
        }
        #endregion

        #region CompleteEvent
        private void MainForm_NhanDangKMCompleteEvent(object sender, List<KetQuaObjectAI> listKQKhuonMats)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiKMLenGiaoDien(listKQKhuonMats));
            }
        }

        #endregion

        #region HienThiKMLenGiaoDien
        // Sử dụng cho nhân dạng khuôn mặt
        DateTime lastTimeThemMoiNguoiLa = DateTime.UtcNow;
        Dictionary<int, List<PanelKhuonMat1AnhObject>> panelKhuonMat1AnhObjects = new System.Collections.Generic.Dictionary<int, List<PanelKhuonMat1AnhObject>>();

        int countLimitHangDoiGomNhom = 5;

        #region Cũ
        //Dictionary lưu trữ tạm thời các khuôn mặt chưa đăng ký mà không có trong danh sách trên
        private Dictionary<string, FaceTempData> pendingFaces = new Dictionary<string, FaceTempData>();
        //Dictionary chỉ lưu những KM chưa đăng ký
        private Dictionary<string, FaceTempData> pendingFacesNoRegis = new Dictionary<string, FaceTempData>();
        private Dictionary<string, double> bestScores = new Dictionary<string, double>();
        private Dictionary<string, DateTime> dsThemGanDays = new Dictionary<string, DateTime>();
        /// <summary>
        /// Số lần check quá hạn là người lạ
        /// </summary>
        private int soLanQuaHanCheckFace = 15;
        /// <summary>
        /// Thời gian kiểm tra xác nhận là người lạ
        /// </summary>
        private TimeSpan ExpireTime = TimeSpan.FromSeconds(4);

        private void CleanupPendingFaces()
        {
            try
            {
                var now = DateTime.Now;

                // pendingFaces - loại bỏ các khuôn mặt đã quá hạn thời gian gom nhóm
                foreach (var key in pendingFaces.Where(kv => (now - kv.Value.LastUpdate) > TimeSpan.FromSeconds(configs.tgGomNhom)).Select(kv => kv.Key).ToList())
                {
                    pendingFaces.Remove(key);
                }

                var keysToRemove = new List<string>();

                foreach (var kvp in pendingFacesNoRegis.Where(d => now.Subtract(d.Value.LastUpdate) > ExpireTime).ToList())
                {
                    var data = kvp.Value; // lấy dữ liệu thực sự
                    string key = kvp.Key;

                    // Kiểm tra nếu chưa từng show gần đây
                    if (!dsThemGanDays.ContainsKey(key))
                    {
                        if (data.NoRegCount >= 2) // hoặc >=2 tuỳ yêu cầu
                        {
                            dsThemGanDays.Add(key, now);
                            Console.WriteLine("Show khi clear " + key);
                            Task.Run(() => ShowUnRegisterFace(data.LastFaceData));
                        }
                    }

                    // Đánh dấu để xóa sau
                    keysToRemove.Add(key);
                }

                // Xóa ngoài vòng lặp
                foreach (var key in keysToRemove)
                {
                    pendingFacesNoRegis.Remove(key);
                }

                foreach (var key in dsThemGanDays.Where(kv => (now - kv.Value) > TimeSpan.FromSeconds(configs.tgGomNhom)).Select(kv => kv.Key).ToList())
                {
                    dsThemGanDays.Remove(key);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("CleanupPendingFaces: " + ex);
            }

        }
        private void ShowUnRegisterFace(KetQuaObjectAI ketQuaKhuonMat)
        {
            try
            {
                if (ketQuaKhuonMat != null)
                {
                    lastTimeThemMoiNguoiLa = DateTime.UtcNow;
                    int indexCam = ketQuaKhuonMat.IndexCam;
                    this.Invoke((MethodInvoker)delegate
                    {
                        panelKhuonMat1Anh ucKhuonMatLienTuc = new panelKhuonMat1Anh();
                        ucKhuonMatLienTuc.ObjectKM = ketQuaKhuonMat;
                        ketQuaKhuonMat.MaUID = ucKhuonMatLienTuc.MaUID;

                        flpDSKhuonMat.Controls.Add(ucKhuonMatLienTuc);
                        flpDSKhuonMat.SafeInvoke(d => d.Controls.SetChildIndex(ucKhuonMatLienTuc, 0));

                        if (flpDSKhuonMat.Controls.Count >= configs.soKMXuLyHienThi + 1)
                        {
                            flpDSKhuonMat.Controls.RemoveAt(flpDSKhuonMat.Controls.Count - 1);
                        }
                    });

                    PanelKhuonMat1AnhObject panelKhuonMat1AnhObject = new PanelKhuonMat1AnhObject();
                    panelKhuonMat1AnhObject.EventDateTime = ketQuaKhuonMat.EventDateTime;
                    panelKhuonMat1AnhObject.PathAIDacTinhKM = ketQuaKhuonMat.PathAIDacTinhKM;
                    panelKhuonMat1AnhObject.countLapLai = 0;
                    panelKhuonMat1AnhObject.IdEvent = ketQuaKhuonMat.IdEvent;
                    panelKhuonMat1AnhObject.MaUID = Ulid.NewUlid().ToString();

                    panelKhuonMat1AnhObject.PathAnhKhuonMat = ketQuaKhuonMat.PathImageAIObj;

                    if (panelKhuonMat1AnhObjects[indexCam].Count >= countLimitHangDoiGomNhom)
                        panelKhuonMat1AnhObjects[indexCam].RemoveAt(0);
                    panelKhuonMat1AnhObjects[indexCam].Add(panelKhuonMat1AnhObject);

                    if (ketQuaKhuonMat.CaptureMode == 3 && configs.isCanhBaoKMLa)
                    {
                        CanhBaoPopupKMLa(ketQuaKhuonMat);
                    }
                    string key = indexCam + "_" + ketQuaKhuonMat.TrackID;
                    dsThemGanDays[key] = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ShowUnRegisterFace: " + ex);
            }
        }

        private void CanhBaoPopupKMLa(KetQuaObjectAI ketQuaKhuonMat)
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
                {
                    if (configs.thoiGianHienCanhBaoPopup > 0) /*Phát âm thanh cảnh báo*/
                    {
                        Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                    }
                    if (configs.thoiGianHienCanhBaoPopup > 0)
                    {
                        ThongTinKhuonMatKhac frm = new ThongTinKhuonMatKhac();
                        frm.ObjectKM = ketQuaKhuonMat;
                        frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                        frm.ShowDialog(this);
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("CanhBaoPopupKMLa: " + ex);
            }
        }

        #region HienThiKMLenGiaoDien
        private void HienThiKMLenGiaoDien(List<KetQuaObjectAI> ketQuaKhuonMats)
        {
            try
            {
                string tenBang = "tblEvent_" + DateTime.Now.ToString("yyyy_MM");
                if (ketQuaKhuonMats != null && ketQuaKhuonMats.Count > 0)
                {
                    //Xóa những cái hết hạn
                    //CleanupPendingFaces();
                    for (int i = 0; i < ketQuaKhuonMats.Count; i++)
                    {
                        KetQuaObjectAI ketQuaKhuonMat = ketQuaKhuonMats[i];
                        DateTime now = DateTime.Now;

                        int indexCam = ketQuaKhuonMat.IndexCam;
                        bool isThemMoiXuLy = false;
                        bool isHienPopupCanhBao = false;

                        string key = indexCam + "_" + ketQuaKhuonMat.TrackID;
                        if (ketQuaKhuonMat.CaptureMode == 3)
                        {
                            if (ketQuaKhuonMat.TrackID > -1)
                            {
                                //Đưa vào danh sách các KM
                                //Nếu đã tồn tại trong danh sách trước đó
                                FaceTempData existingFace = null;
                                if (pendingFaces.TryGetValue(key, out existingFace))
                                {
                                    //nếu cái trước nằm trong danh sách đăng ký và cái này cũng đã đăng ký thì kiểm tra điểm, nếu điểm cao hơn thì update vào panel
                                    if (existingFace.LastFaceData.IsDoiChieuOK && ketQuaKhuonMat.IsDoiChieuOK)
                                    {
                                        if (ketQuaKhuonMat.BestFace_score > existingFace.LastFaceData.BestFace_score)
                                        {
                                            Control control = null;
                                            foreach (Control controlKM in flpDSTrungKhop.Controls)
                                            {
                                                if (configs.isHienKemAnhDangKy)
                                                {
                                                    panelKhuonMat2Anh ucKhuonMatCanhBao = (panelKhuonMat2Anh)controlKM;
                                                    if (ucKhuonMatCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong)
                                                    {
                                                        //update mauid vao sql
                                                        if (!ucKhuonMatCanhBao.isDaLuuUIDLanDau)
                                                        {
                                                            configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKhuonMatCanhBao.MaUID + "', CountLapLai = " + ucKhuonMatCanhBao.countLapLai + " where ID = " + ucKhuonMatCanhBao.ObjectKM.IdEvent);
                                                            ucKhuonMatCanhBao.isDaLuuUIDLanDau = true;
                                                        }
                                                        ucKhuonMatCanhBao.countLapLai++;

                                                        ucKhuonMatCanhBao.ObjectKM = ketQuaKhuonMat;
                                                        ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;

                                                        configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKhuonMatCanhBao.MaUID + "', CountLapLai = " + ucKhuonMatCanhBao.countLapLai + " where ID = " + ucKhuonMatCanhBao.ObjectKM.IdEvent);

                                                        control = ucKhuonMatCanhBao;
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    panelKhuonMat1Anh ucKmCanhBao = (panelKhuonMat1Anh)controlKM;

                                                    if (ucKmCanhBao.ObjectKM.IndexCam == ketQuaKhuonMat.IndexCam &&
                                                        ucKmCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong &&
                                                        ucKmCanhBao.ObjectKM.EventDateTime.AddSeconds(configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                                    {
                                                        //update mauid vao sql
                                                        if (!ucKmCanhBao.isDaLuuUIDLanDau)
                                                        {
                                                            configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKmCanhBao.MaUID + "', CountLapLai = " + ucKmCanhBao.countLapLai + " where ID = " + ucKmCanhBao.ObjectKM.IdEvent);
                                                            ucKmCanhBao.isDaLuuUIDLanDau = true;
                                                        }
                                                        ucKmCanhBao.countLapLai++;

                                                        ucKmCanhBao.ObjectKM = ketQuaKhuonMat;
                                                        ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                                        configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKmCanhBao.MaUID + "', CountLapLai = " + ucKmCanhBao.countLapLai + " where ID = " + ucKmCanhBao.ObjectKM.IdEvent);
                                                        control = ucKmCanhBao;
                                                        break;
                                                    }
                                                }
                                            }

                                            if (control != null && flpDSTrungKhop.Controls.IndexOf(control) > 5)
                                            {
                                                flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(control, 0));
                                            }

                                            existingFace.LastFaceData = ketQuaKhuonMat;
                                        }
                                        existingFace.LastUpdate = DateTime.Now;
                                    }
                                    //Nếu cái trước nằm trong danh sách đăng ký, cái này chưa đăng ký thì không quan tâm
                                    else if (existingFace.LastFaceData.IsDoiChieuOK && !ketQuaKhuonMat.IsDoiChieuOK)
                                    {
                                        isThemMoiXuLy = false;
                                    }
                                    //Nếu cái trước nằm trong danh sách chưa đăng ký, cái này nằm trong danh sách đã đăng ký
                                    else if (!existingFace.LastFaceData.IsDoiChieuOK && ketQuaKhuonMat.IsDoiChieuOK)
                                    {
                                        existingFace.LastFaceData = ketQuaKhuonMat;
                                        existingFace.LastUpdate = DateTime.Now;
                                        Console.WriteLine("Them moi do cái trước nằm trong danh sách chưa đăng ký, cái này nằm trong danh sách đã đăng ký");
                                        isThemMoiXuLy = true;

                                        //Xóa khỏi cái chưa đăng ký trước đó
                                        pendingFacesNoRegis.Remove(key);
                                    }
                                    else if (existingFace.LastFaceData.IdDoiTuong <= 0 && ketQuaKhuonMat.IdDoiTuong <= 0)
                                    {
                                        if (ketQuaKhuonMat.BestFace_score > existingFace.LastFaceData.BestFace_score)
                                        {
                                            existingFace.LastFaceData = ketQuaKhuonMat;
                                        }

                                        existingFace.NoRegCount++;

                                        //Nếu lớn hơn số lần kiểm tra hoặc quá hạn thời gian thì cho hiển thị
                                        if (existingFace.NoRegCount > soLanQuaHanCheckFace || now.Subtract(existingFace.LastUpdate) > ExpireTime)
                                        {
                                            Control control = null;
                                            foreach (Control controlKM in flpDSKhuonMat.Controls)
                                            {
                                                panelKhuonMat1Anh ucKmCanhBao = (panelKhuonMat1Anh)controlKM;

                                                if (ucKmCanhBao.ObjectKM.IndexCam == ketQuaKhuonMat.IndexCam &&
                                                    ucKmCanhBao.ObjectKM.TrackID == ketQuaKhuonMat.TrackID &&
                                                    ketQuaKhuonMat.EventDateTime.Subtract(ucKmCanhBao.ObjectKM.EventDateTime).TotalSeconds > configs.tgGomNhom)
                                                {
                                                    //update mauid vao sql
                                                    if (!ucKmCanhBao.isDaLuuUIDLanDau)
                                                    {
                                                        configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKmCanhBao.MaUID + "', CountLapLai = " + ucKmCanhBao.countLapLai + " where ID = " + ucKmCanhBao.ObjectKM.IdEvent);
                                                        ucKmCanhBao.isDaLuuUIDLanDau = true;
                                                    }
                                                    ucKmCanhBao.countLapLai++;

                                                    ucKmCanhBao.ObjectKM = ketQuaKhuonMat;
                                                    ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                                    configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKmCanhBao.MaUID + "', CountLapLai = " + ucKmCanhBao.countLapLai + " where ID = " + ucKmCanhBao.ObjectKM.IdEvent);
                                                    control = ucKmCanhBao;
                                                    break;
                                                }
                                            }

                                            if (control != null && flpDSKhuonMat.Controls.IndexOf(control) > 5)
                                            {
                                                flpDSKhuonMat.SafeInvoke(d => d.Controls.SetChildIndex(control, 0));
                                            }

                                            existingFace.LastFaceData = ketQuaKhuonMat;

                                            if (control == null && !dsThemGanDays.ContainsKey(key))
                                            {
                                                Console.WriteLine("Them moi do truoc do va hien tai deu chua dang ky, so lan xac nhan: " + existingFace.NoRegCount);
                                                isThemMoiXuLy = true;
                                            }
                                            existingFace.NoRegCount = 0;
                                            existingFace.LastUpdate = now;
                                        }
                                    }
                                }
                                else //Nếu chưa tồn tại
                                {
                                    FaceTempData faceTempData = new FaceTempData();
                                    faceTempData.LastFaceData = ketQuaKhuonMat;
                                    faceTempData.LastUpdate = DateTime.Now;
                                    faceTempData.NoRegCount = 1;
                                    pendingFaces.Add(key, faceTempData);
                                    //Nếu nằm trong danh sách đăng kí
                                    if (ketQuaKhuonMat.IsDoiChieuOK)
                                    {
                                        isThemMoiXuLy = true;
                                        if (!configs.isCanhBaoKMLa)
                                        {
                                            isHienPopupCanhBao = true;
                                        }
                                    }
                                    else //Nếu nằm trong danh sách chưa đăng ký
                                    {
                                        isHienPopupCanhBao = false;
                                        //Đưa vào danh sách chờ
                                        pendingFacesNoRegis.Add(key, faceTempData);
                                        isThemMoiXuLy = false;
                                    }
                                }
                            }

                            if (isThemMoiXuLy)
                            {
                                if (!configs.isCanhBaoKMLa)
                                    isHienPopupCanhBao = true;
                            }
                        }
                        else
                        {
                            isThemMoiXuLy = true;

                            #region Gom nhom cac khuon mat doi chieu thanh cong  
                            if (ketQuaKhuonMat.IsDoiChieuOK && configs.isGomNhomDoiChieuGiong)
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    if (flpDSTrungKhop.Controls.Count > 0)
                                    {
                                        Control control = null;
                                        foreach (Control controlKM in flpDSTrungKhop.Controls)
                                        {
                                            if (configs.isHienKemAnhDangKy)
                                            {
                                                //LogInfo(controlKM.Width.ToString());
                                                //width 125-hien canh bao Bien so, 183 la canh bao khuon mat
                                                if (controlKM.Width >= 150)
                                                {
                                                    //Console.WriteLine(controlKM.Width.ToString());
                                                    panelKhuonMat2Anh ucKhuonMatCanhBao = (panelKhuonMat2Anh)controlKM;//
                                                    if (ucKhuonMatCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong && ucKhuonMatCanhBao.ObjectKM.EventDateTime.AddSeconds(configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                                    {
                                                        //update mauid vao sql
                                                        if (!ucKhuonMatCanhBao.isDaLuuUIDLanDau)
                                                        {
                                                            configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKhuonMatCanhBao.MaUID + "', CountLapLai = " + ucKhuonMatCanhBao.countLapLai + " where ID = " + ucKhuonMatCanhBao.ObjectKM.IdEvent);
                                                            ucKhuonMatCanhBao.isDaLuuUIDLanDau = true;
                                                        }
                                                        ucKhuonMatCanhBao.countLapLai++;

                                                        ucKhuonMatCanhBao.ObjectKM = ketQuaKhuonMat;
                                                        ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;

                                                        configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKhuonMatCanhBao.MaUID + "', CountLapLai = " + ucKhuonMatCanhBao.countLapLai + " where ID = " + ucKhuonMatCanhBao.ObjectKM.IdEvent);

                                                        isThemMoiXuLy = false;
                                                        control = ucKhuonMatCanhBao;
                                                        //faceControl_MaDuyNhat = ucKhuonMatCanhBao.MaUID;
                                                        break;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                panelKhuonMat1Anh ucKmCanhBao = (panelKhuonMat1Anh)controlKM;

                                                if (ucKmCanhBao.ObjectKM.IndexCam == ketQuaKhuonMat.IndexCam &&
                                                    ucKmCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong &&
                                                    ucKmCanhBao.ObjectKM.EventDateTime.AddSeconds(configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                                {
                                                    //update mauid vao sql
                                                    if (!ucKmCanhBao.isDaLuuUIDLanDau)
                                                    {
                                                        configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKmCanhBao.MaUID + "', CountLapLai = " + ucKmCanhBao.countLapLai + " where ID = " + ucKmCanhBao.ObjectKM.IdEvent);
                                                        ucKmCanhBao.isDaLuuUIDLanDau = true;
                                                    }
                                                    ucKmCanhBao.countLapLai++;

                                                    ucKmCanhBao.ObjectKM = ketQuaKhuonMat;
                                                    ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                                    configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + ucKmCanhBao.MaUID + "', CountLapLai = " + ucKmCanhBao.countLapLai + " where ID = " + ucKmCanhBao.ObjectKM.IdEvent);
                                                    //faceControl_MaDuyNhat = ucKmCanhBao.MaUID;
                                                    isThemMoiXuLy = false;
                                                    control = ucKmCanhBao;
                                                    break;
                                                }
                                            }
                                        }

                                        if (control != null && flpDSTrungKhop.Controls.IndexOf(control) > 5)
                                        {
                                            flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(control, 0));
                                        }
                                    }
                                });
                            }
                            #endregion

                            #region Gom nhom cac khuon mat khac
                            if (!ketQuaKhuonMat.IsDoiChieuOK && configs.isGomNhomDoiChieuKhac)
                            {
                                string fileDacDiemAI1 = ketQuaKhuonMat.PathAIDacTinhKM;

                                if (panelKhuonMat1AnhObjects[indexCam].Count > 0)
                                {
                                    for (int j = panelKhuonMat1AnhObjects[indexCam].Count - 1; j >= 0; j--)
                                    {
                                        if (panelKhuonMat1AnhObjects[indexCam][j].EventDateTime.AddSeconds(configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                        {
                                            PanelKhuonMat1AnhObject faceKMControl = panelKhuonMat1AnhObjects[indexCam][j];
                                            string fileDacDiemAI2 = faceKMControl.PathAIDacTinhKM; ;

                                            if (DoiChieuVector(fileDacDiemAI1, fileDacDiemAI2))
                                            {
                                                //configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + faceKMControl.MaDuyNhat + "', CountLapLai = " + faceKMControl.countLapLai + " where ID = " + faceKMControl.IDEvent);
                                                //update mauid vao sql
                                                if (!faceKMControl.isDaLuuUIDLanDau)
                                                {
                                                    configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + faceKMControl.MaUID + "', CountLapLai = " + faceKMControl.countLapLai + " where ID = " + ketQuaKhuonMat.IdEvent);
                                                    faceKMControl.isDaLuuUIDLanDau = true;
                                                }

                                                //ketQuaKhuonMat.MaUID = faceKMControl.MaUID;

                                                faceKMControl.EventDateTime = ketQuaKhuonMat.EventDateTime;
                                                faceKMControl.PathAIDacTinhKM = ketQuaKhuonMat.PathAIDacTinhKM;
                                                faceKMControl.countLapLai++;
                                                faceKMControl.PathAnhKhuonMat = ketQuaKhuonMat.PathImageAIObj;

                                                configs.ExecuteCommand("update " + tenBang + " set MaUID = N'" + faceKMControl.MaUID + "', CountLapLai = " + faceKMControl.countLapLai + " where ID = " + ketQuaKhuonMat.IdEvent);

                                                isThemMoiXuLy = false;
                                                //faceControl_MaDuyNhat = faceKMControl.MaUID;
                                                break;
                                            }
                                        }
                                        else
                                            break;
                                    }
                                }
                            }
                            #endregion
                        }

                        if (isThemMoiXuLy)
                        {
                            #region Khuôn mặt cảnh báo
                            if (ketQuaKhuonMat.IsDoiChieuOK)
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    if (configs.isHienKemAnhDangKy)
                                    {

                                        panelKhuonMat2Anh ucKhuonMatCanhBao = new panelKhuonMat2Anh();

                                        ucKhuonMatCanhBao.ObjectKM = ketQuaKhuonMat;
                                        ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;

                                        //faceControl_MaDuyNhat = ucKhuonMatCanhBao.MaUID;
                                        flpDSTrungKhop.Controls.Add(ucKhuonMatCanhBao);
                                        flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(ucKhuonMatCanhBao, 0));

                                        if (flpDSTrungKhop.Controls.Count >= configs.soKMCanhBaoHienThi + 1)
                                        {
                                            flpDSTrungKhop.Controls.RemoveAt(flpDSTrungKhop.Controls.Count - 1);
                                        }
                                    }
                                    else
                                    {

                                        panelKhuonMat1Anh ucKmCanhBao = new panelKhuonMat1Anh();
                                        ucKmCanhBao.ObjectKM = ketQuaKhuonMat;
                                        ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                        //faceControl_MaDuyNhat = ucKmCanhBao.MaUID;
                                        flpDSTrungKhop.Controls.Add(ucKmCanhBao);
                                        flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(ucKmCanhBao, 0));

                                        if (flpDSTrungKhop.Controls.Count >= configs.soKMCanhBaoHienThi + 1)
                                        {
                                            flpDSTrungKhop.Controls.RemoveAt(flpDSTrungKhop.Controls.Count - 1);
                                        }
                                    }

                                    if (!configs.isCanhBaoKMLa)
                                        isHienPopupCanhBao = true;
                                });
                            }
                            #endregion

                            #region Khuôn mặt liên tục
                            else
                            {
                                lastTimeThemMoiNguoiLa = DateTime.UtcNow;
                                if (isHienThiAnh)
                                {
                                    this.Invoke((MethodInvoker)delegate
                                    {
                                        panelKhuonMat1Anh ucKhuonMatLienTuc = new panelKhuonMat1Anh();
                                        ucKhuonMatLienTuc.ObjectKM = ketQuaKhuonMat;
                                        ketQuaKhuonMat.MaUID = ucKhuonMatLienTuc.MaUID;

                                        //faceControl_MaDuyNhat = ucKhuonMatLienTuc.MaUID;
                                        flpDSKhuonMat.Controls.Add(ucKhuonMatLienTuc);
                                        flpDSKhuonMat.SafeInvoke(d => d.Controls.SetChildIndex(ucKhuonMatLienTuc, 0));

                                        if (flpDSKhuonMat.Controls.Count >= configs.soKMXuLyHienThi + 1)
                                        {
                                            flpDSKhuonMat.Controls.RemoveAt(flpDSKhuonMat.Controls.Count - 1);
                                        }
                                    });
                                }

                                PanelKhuonMat1AnhObject panelKhuonMat1AnhObject = new PanelKhuonMat1AnhObject();
                                panelKhuonMat1AnhObject.EventDateTime = ketQuaKhuonMat.EventDateTime;
                                panelKhuonMat1AnhObject.PathAIDacTinhKM = ketQuaKhuonMat.PathAIDacTinhKM;
                                panelKhuonMat1AnhObject.countLapLai = 0;
                                panelKhuonMat1AnhObject.IdEvent = ketQuaKhuonMat.IdEvent;
                                panelKhuonMat1AnhObject.MaUID = Ulid.NewUlid().ToString();

                                panelKhuonMat1AnhObject.PathAnhKhuonMat = ketQuaKhuonMat.PathImageAIObj;

                                if (panelKhuonMat1AnhObjects[indexCam].Count >= countLimitHangDoiGomNhom)
                                    panelKhuonMat1AnhObjects[indexCam].RemoveAt(0);
                                panelKhuonMat1AnhObjects[indexCam].Add(panelKhuonMat1AnhObject);

                                if (ketQuaKhuonMat.CaptureMode == 3 && configs.isCanhBaoKMLa)
                                {
                                    isHienPopupCanhBao = true;
                                }
                            }
                            #endregion

                            dsThemGanDays[key] = now;
                        }

                        ketQuaKhuonMat.IsThemMoiXuLy = isThemMoiXuLy;

                        GuiMQTTEventKM(ketQuaKhuonMat, isThemMoiXuLy);
                        ////Thread.Sleep(1);
                        //if (MainForm.configs.isKichHienThongTinBS)
                        //    break;

                        if (isThemMoiXuLy && isHienPopupCanhBao && !configs.khongHienThiVideo)
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                if (configs.thoiGianHienCanhBaoPopup > 0) /*Phát âm thanh cảnh báo*/
                                {
                                    Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                                }
                                if (!configs.isCanhBaoKMLa)
                                {
                                    if (configs.thoiGianHienCanhBaoPopup > 0) /*Hiển thị popup cảnh báo*/
                                    {
                                        ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                                        frm.ObjectKM = ketQuaKhuonMat;
                                        frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                                        frm.ShowDialog(this);
                                    }
                                }
                                else
                                {
                                    if (configs.thoiGianHienCanhBaoPopup > 0)
                                    {
                                        ThongTinKhuonMatKhac frm = new ThongTinKhuonMatKhac();
                                        frm.ObjectKM = ketQuaKhuonMat;
                                        frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                                        frm.ShowDialog(this);
                                    }

                                }
                            });
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Configuration.logger.Error("NhanDangKhuonMatComplete: " + ex.ToString());
            }
        }
        #endregion
        #endregion


        private bool DoiChieuVector(string fileDacDiemAI1, string fileDacDiemAI2)
        {
            try
            {
                //string diaChi = "http://" + Configuration.IPMayChu + ":5500/api/";
                string diaChi = "http://" + configs.apiFaceIP + ":" + configs.apiFacePort.ToString();

                var client = new RestSharp.RestClient(diaChi);

                //client.Timeout = 60000;
                client.Timeout = 300;

                var request = new RestSharp.RestRequest
                {
                    Resource = "/faceVerify0",
                    Method = RestSharp.Method.POST
                };
                //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                //request.RequestFormat = DataFormat.Json;

                ObjectRequestFaceVerify ttRequet = new ObjectRequestFaceVerify();
                ttRequet.face_vector1 = fileDacDiemAI1;
                ttRequet.face_vector2 = fileDacDiemAI2;

                if (File.Exists(fileDacDiemAI1) && File.Exists(fileDacDiemAI2))
                {
                    request.AddJsonBody(ttRequet);

                    var response = client.Execute(request);

                    if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content != "")
                    {
                        //Console.WriteLine(response.Content);
                        double score = 0;
                        double.TryParse(response.Content, out score);
                        if (score < configs.diemGHGomNhomDoiChieuKhac)
                            return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("DoiChieuVector error: " + ex.ToString());

            }
            return false;
        }
        private void SendFaceEventToViewPro(object obj)
        {
            //KetQuaObjectAI kqKhuonMat = (KetQuaObjectAI)obj;

            //#region create anprobject
            //ViewPro_FaceObject faceObject = new ViewPro_FaceObject
            //{
            //    EventDateTime = kqKhuonMat.EventDateTime,
            //    CameraID = kqKhuonMat.MaSoDiemGS,
            //    ImagePath = ConvertPathImageToNetworkLink(kqKhuonMat.PathImageToanCanh, imageServerIP),
            //    FaceImagePath = ConvertPathImageToNetworkLink(kqKhuonMat.PathImageAIObj, imageServerIP),
            //    GroupName = "",
            //    HoVaTen = kqKhuonMat.TenDoiTuong,
            //    DiaChi = kqKhuonMat.DiaChi,
            //    CMND = "",
            //    GhiChu = kqKhuonMat.GhiChu,
            //    AnhMau = ConvertPathImageToNetworkLink(kqKhuonMat.FileAnhTrungKhop, imageServerIP),
            //    MatchingScore = 0,
            //    DetectionTime = 0,
            //    RecognitionTime = 0,
            //    FaceAttributes = "",
            //    FaceLocation = "",
            //    FaceAge = kqKhuonMat.Tuoi,
            //    FaceGender = kqKhuonMat.GioiTinh,
            //    FaceGenderConfidence = 0,
            //    FaceExpression = "",
            //    FaceExpressionConfidence = 0,
            //    FaceBlink = "",
            //    FaceBlinkConfidence = 0,
            //    FaceMouthOpen = "",
            //    FaceMouthOpenConfidence = 0,
            //    FaceGlasses = kqKhuonMat.DeoKinh,
            //    FaceGlassesConfidence = 0,
            //    FaceDarkGlasses = "",
            //    FaceDarkGlassesConfidence = 0,
            //    ServerIP = "127.0.0.1"
            //};
            //#endregion

            //try
            //{
            //    var client = new RestSharp.RestClient("http://" + reportServerIP + ":" + reportServerPort + "/view100");
            //    //client.Encoding = System.Text.Encoding.UTF8;
            //    var request = new RestSharp.RestRequest
            //    {
            //        Resource = "/face",
            //        Method = RestSharp.Method.POST
            //    };
            //    // MessageBox.Show(lprInfo.lprCamera.ReportServerPath);
            //    //request.AddParameter("Content-Type", "application/json; charset=utf-8", RestSharp.ParameterType.HttpHeader);
            //    request.JsonSerializer.ContentType = "application/json; charset=utf-8";
            //    //request.AddParameter("username", username);
            //    //request.AddParameter("password", password);

            //    request.AddJsonBody(faceObject);
            //    var response = client.Execute(request);
            //    if (response.StatusCode != System.Net.HttpStatusCode.OK) // nếu gửi không thành công
            //    {


            //    }

            //    Configuration.logger.Information("SendFaceEventToViewPro....." );
            //    Configuration.logger.Information("faceObject.ImagePath : " + faceObject.ImagePath);
            //    Configuration.logger.Information("faceObject.FaceImagePath : " + faceObject.FaceImagePath);


            //}
            //catch (Exception ex)
            //{
            //    configs.LogError(ex);
            //}

        }

        #endregion

        #region HienThiDD&VC&RoiDiLenGiaoDien
        private void HienThiCanhBaoLenGiaoDien(KetQuaObjectAI ketQuaDamDongVungCam)
        {
            try
            {
                if (isHienThiAnh && !configs.isKichHienThongTinBS)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        //hiển thị panel danh sách khuôn mặt
                        panelAnNinh ucCanhBaoAnNinh = new panelAnNinh();
                        ucCanhBaoAnNinh.ObjectAN = ketQuaDamDongVungCam;
                        ucCanhBaoAnNinh.XoaItem += UcCanhBaoAnNinh_XoaItem;
                        flpDSDamDongVungCam.Controls.Add(ucCanhBaoAnNinh);
                        flpDSDamDongVungCam.SafeInvoke(d => d.Controls.SetChildIndex(ucCanhBaoAnNinh, 0));

                        if (flpDSDamDongVungCam.Controls.Count >= configs.soKMXuLyHienThi)
                        {
                            flpDSDamDongVungCam.Controls.RemoveAt(flpDSDamDongVungCam.Controls.Count - 1);
                        }

                        if ((configs.thoiGianHienCanhBaoPopup > 0))
                        {
                            if (configs.thoiGianHienCanhBaoPopup > 0) /*Phát âm thanh cảnh báo*/
                            {
                                if (this.WindowState != FormWindowState.Minimized)
                                {
                                    this.Show();
                                }
                                Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                            }

                            ThongTinAnNinh frm = new ThongTinAnNinh();
                            frm.ObjectAN = ketQuaDamDongVungCam;
                            frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                            frm.ShowDialog(this);
                        }
                        GuiMQTTEventAN(ketQuaDamDongVungCam);
                        //// gửi về viewpro

                        //Task.Run(() => SendAnNinhEventToViewPro(ketQuaDamDongVungCam));
                    });
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("HienThiCanhBaoLenGiaoDien error: " + ex.ToString());
            }
        }
        #endregion

        #region HienThiBSLenGiaoDien
        private void HienThiBSLenGiaoDien(List<KetQuaObjectAI> ketQuaBienSos)
        {
            try
            {
                //if (isHienThiAnh)
                {
                    if (ketQuaBienSos != null && ketQuaBienSos.Count > 0)
                    {
                        for (int i = 0; i < ketQuaBienSos.Count; i++)
                        {
                            KetQuaObjectAI kqBienSo = ketQuaBienSos[i];

                            if (kqBienSo.IsDoiChieuOK)
                            {
                                //if (configs.AllowSendEmail)
                                //{
                                //    //if (!backgroundWorkerEmail.IsBusy)
                                //    //    backgroundWorkerEmail.RunWorkerAsync(kqBienSo);
                                //    //else
                                //    {
                                //        Task.Run(() => SendReportEmail(kqBienSo));
                                //    }
                                //}
                                //if (configs.AllowSendZalo)
                                //{
                                //    Task.Run(() => SendReportZalo(kqBienSo));
                                //}

                                this.Invoke((MethodInvoker)delegate
                                {
                                    //if (configs.thoiGianHienCanhBaoPopup > 0) /*Phát âm thanh cảnh báo*/
                                    //{
                                    //    if (this.WindowState != FormWindowState.Minimized)
                                    //    {
                                    //        this.Show();
                                    //    }
                                    //    Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                                    //}

                                    //if (configs.thoiGianHienCanhBaoPopup > 0) /*Hiển thị popup cảnh báo*/
                                    //{
                                    //    ThongTinBienSo frm = new ThongTinBienSo();
                                    //    frm.ObjectBS = kqBienSo;
                                    //    frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                                    //    frm.ShowDialog(this);
                                    //}

                                    panelBienSo ucBienSoXeCanhBao = new panelBienSo();
                                    ucBienSoXeCanhBao.ObjectBS = kqBienSo;

                                    flpDSTrungKhop.Controls.Add(ucBienSoXeCanhBao);
                                    flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(ucBienSoXeCanhBao, 0));
                                    //
                                    if (flpDSTrungKhop.Controls.Count >= configs.soKMCanhBaoHienThi)
                                    {
                                        flpDSTrungKhop.Controls.RemoveAt(flpDSTrungKhop.Controls.Count - 1);
                                    }
                                });
                            }
                            else
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    //hiển thị panel danh sách khuôn mặt
                                    panelBienSo ucBienSoLienTuc = new panelBienSo();
                                    ucBienSoLienTuc.ObjectBS = kqBienSo;

                                    flpDSBienSo.Controls.Add(ucBienSoLienTuc);
                                    flpDSBienSo.SafeInvoke(d => d.Controls.SetChildIndex(ucBienSoLienTuc, 0));

                                    if (flpDSBienSo.Controls.Count >= configs.soKMXuLyHienThi)
                                    {
                                        flpDSBienSo.Controls.RemoveAt(flpDSBienSo.Controls.Count - 1);
                                    }
                                });
                            }
                            GuiMQTTEventBS(kqBienSo);

                            // gửi về viewpro

                            //Task.Run(() => SendANPREventToViewPro(kqBienSo));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("HienThiBSLenGiaoDien error: " + ex.ToString());
            }
        }


        // string reportServerIP = "192.168.100.25";
        string reportServerIP = "192.168.40.145";
        string imageServerIP = "192.168.40.9";
        int reportServerPort = 10243;

        private string ConvertPathImageToNetworkLink(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "")
                {
                    // "D:\\DuLieuAnh\\2023_Thang_06\\07_06_2023\\Cam1\\135521_673_Cam1_View100ID_63_63_1BBAI.jpg.VeHinhBS.jpg"
                    // http://192.168.40.9:5000/Image/DuLieuAnh/2023_Thang_06/07_06_2023/Cam1/135521_673_Cam1_View100ID_63_63_1BBAI.jpg.VeHinhBS.jpg
                    string path1 = path.Substring(3);
                    string path2 = "http://" + ipMayXuLy + ":5000/Image/" + path1;
                    return path2;
                }
                else
                    return path;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                return path;
            }

        }
        private void SendANPREventToViewPro(object obj)
        {
            KetQuaObjectAI kqBienSo = (KetQuaObjectAI)obj;

            #region create anprobject
            ViewPro_ANPRObject aNPRObject = new ViewPro_ANPRObject
            {
                gateID = kqBienSo.IndexCam,
                laneID = kqBienSo.IndexCam,
                laneDirection = 0,
                laneLocation = "",
                laneDescription = "",
                laneGPS = "",
                cameraID = kqBienSo.MaSoDiemGS,
                cameraName = "",
                dateTime = kqBienSo.EventDateTime,
                plateNumber = kqBienSo.BienSo,
                vehicleImagePath = ConvertPathImageToNetworkLink(kqBienSo.PathImageToanCanh, imageServerIP),
                ownerImagePath = ConvertPathImageToNetworkLink(kqBienSo.PathImageAIObj, imageServerIP),
                ownerImagePath2 = ConvertPathImageToNetworkLink(kqBienSo.PathImagePhuongTien, imageServerIP),
                description = "",
                plateLocation = kqBienSo.RecBienSo.X + "," + kqBienSo.RecBienSo.Y + "," + kqBienSo.RecBienSo.Width + "," + kqBienSo.RecBienSo.Height, // x,y,w,h
                recognizeTime = 0,
                //vehicleID = lprInfo.vehicle != null ? lprInfo.vehicle.ID : -1,
                //vehicle_Name = lprInfo.vehicle != null ? lprInfo.vehicle.Name : "",
                //vehicle_PlateNumber = lprInfo.vehicle != null ? lprInfo.vehicle.PlateNumber : "",
                //vehicle_Tel = lprInfo.vehicle != null ? lprInfo.vehicle.Tel : "",
                //vehicle_Address = lprInfo.vehicle != null ? lprInfo.vehicle.Address : "",
                //vehicle_CMND = lprInfo.vehicle != null ? lprInfo.vehicle.CMND : "",
                //vehicle_TrongTai = lprInfo.vehicle != null ? lprInfo.vehicle.TrongTai : 0,
                //vehicle_TrongLuongXe = lprInfo.vehicle != null ? lprInfo.vehicle.TrongTai : 0,
                //vehicle_TrongLuongHang = lprInfo.khoiLuongHang,
                //vehicle_DonViTinh = lprInfo.donViTinh,
                //vehicleTypeID = lprInfo.plateType,
                //vehicleTypeName = lprInfo.plateTypeName,
                //companyID = lprInfo.company != null ? lprInfo.company.ID : -1,
                //company_Name = lprInfo.company != null ? lprInfo.company.Name : "",
                //company_Tel = lprInfo.company != null ? lprInfo.company.Tel : "",
                //company_Address = lprInfo.company != null ? lprInfo.company.Address : "",
                //IsDoiChieuThanhCong = lprInfo.IsDoiChieuThanhCong,
                //IDDoiTuong = lprInfo.IDDoiTuong,
                //HoTenDoiTuong = lprInfo.HoTenDoiTuong,
                //DiaChiDoiTuong = lprInfo.DiaChiDoiTuong,
                //GhiChuDoiTuong = lprInfo.GhiChuDoiTuong,
                //CanBoLienHe = lprInfo.CanBoLienHe,
                //ChucVu = lprInfo.ChucVu,
                //DonVi = lprInfo.DonVi,
                //DienThoai = lprInfo.DienThoai,
                //vehicleLocation = lprInfo.vehicleLocationString,
                serverIP = "127.0.0.1"
            };
            #endregion

            try
            {
                var client = new RestSharp.RestClient("http://" + reportServerIP + ":" + reportServerPort + "/view100");
                //client.Encoding = System.Text.Encoding.UTF8;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/anpr",
                    Method = RestSharp.Method.POST
                };
                // MessageBox.Show(lprInfo.lprCamera.ReportServerPath);
                //request.AddParameter("Content-Type", "application/json; charset=utf-8", RestSharp.ParameterType.HttpHeader);
                request.JsonSerializer.ContentType = "application/json; charset=utf-8";
                //request.AddParameter("username", username);
                //request.AddParameter("password", password);

                request.AddJsonBody(aNPRObject);
                var response = client.Execute(request);
                if (response.StatusCode != System.Net.HttpStatusCode.OK) // nếu gửi không thành công
                {


                }

                LogInfo_Debug("SendANPREventToViewPro.....");
                LogInfo_Debug("aNPRObject.ownerImagePath : " + aNPRObject.ownerImagePath);
                LogInfo_Debug("aNPRObject.vehicleImagePath : " + aNPRObject.vehicleImagePath);
            }
            catch (Exception ex)
            {
                configs.LogError(ex);
            }

        }

        #endregion

        #region HienThiDD&VC&RoiDiLenGiaoDien
        private void HienThiCanhBaoDanhNhauLenGiaoDien(KetQuaObjectAI ketQuaDanhNhau)
        {
            try
            {
                if (isHienThiAnh)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        ketQuaDanhNhau.LoaiBaoCao = "danh_nhau";
                        //hiển thị panel danh sách khuôn mặt
                        panelAnNinh ucCanhBaoAnNinh = new panelAnNinh();
                        ucCanhBaoAnNinh.ObjectAN = ketQuaDanhNhau;
                        ucCanhBaoAnNinh.XoaItem += UcCanhBaoAnNinh_XoaItem;

                        flpDSDamDongVungCam.Controls.Add(ucCanhBaoAnNinh);
                        flpDSDamDongVungCam.SafeInvoke(d => d.Controls.SetChildIndex(ucCanhBaoAnNinh, 0));

                        if (flpDSDamDongVungCam.Controls.Count >= configs.soKMXuLyHienThi)
                        {
                            flpDSDamDongVungCam.Controls.RemoveAt(flpDSDamDongVungCam.Controls.Count - 1);
                        }

                        if ((configs.thoiGianHienCanhBaoPopup > 0))
                        {
                            if (configs.thoiGianHienCanhBaoPopup > 0) /*Phát âm thanh cảnh báo*/
                            {
                                if (this.WindowState != FormWindowState.Minimized)
                                {
                                    this.Show();
                                }
                                Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                            }

                            ThongTinAnNinh frm = new ThongTinAnNinh();
                            frm.ObjectAN = ketQuaDanhNhau;
                            frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                            frm.ShowDialog(this);
                        }
                        //GuiMQTTEventAN(ketQuaDamDongVungCam);
                        //// gửi về viewpro

                        //Task.Run(() => SendAnNinhEventToViewPro(ketQuaDamDongVungCam));
                    });
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("HienThiCanhBaoLenGiaoDien error: " + ex.ToString());
            }
        }

        private void UcCanhBaoAnNinh_XoaItem(object sender, EventArgs e)
        {
            try
            {
                panelAnNinh uc = (panelAnNinh)sender;
                flpDSDamDongVungCam.SafeInvoke(d => d.Controls.Remove(uc));
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }
        }
        #endregion

        private void GuiMQTTEventBS(KetQuaObjectAI kqObjectAI)
        {
            #region Đẩy sự kiện về MQTTServer
            if (configs.thongTinMQTTServer.isSuDungMQTT)
            {
                try
                {
                    string topic = "STM_AnNinh/BienSo";
                    // topic = "BienSo/Cam1";
                    var settings = new JsonSerializerSettings
                    {
                        DateFormatString = "yyyy-MM-dd HH:mm:ss"
                    };
                    string data = JsonConvert.SerializeObject(kqObjectAI, settings);
                    PublishDataMQTT(data, topic);

                    if (kqObjectAI.IsDoiChieuOK)
                    {
                        string topic2 = "BienSoCanhBao";
                        PublishDataMQTT(data, topic2);
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
            #endregion
        }

        private void GuiMQTTEventKM(KetQuaObjectAI kqObjectAI, bool isThemMoiXuLy)
        {
            #region Đẩy sự kiện về MQTTServer
            if (configs.thongTinMQTTServer.isSuDungMQTT)
            {
                try
                {
                    string topic = "STM_AnNinh/KhuonMat";
                   //string topic = "KhuonMat/Cam1";
                    var settings = new JsonSerializerSettings
                    {
                        DateFormatString = "yyyy-MM-dd HH:mm:ss"
                    };
                    if (kqObjectAI.IsDoiChieuOK)
                    {
                        kqObjectAI.IsCanhBao = true;
                    }
                    string data = JsonConvert.SerializeObject(kqObjectAI, settings);
                    PublishDataMQTT(data, topic);

                    if (kqObjectAI.IsDoiChieuOK && isThemMoiXuLy)
                    {
                        string topic2 = "KhuonMatCanhBao";
                        PublishDataMQTT(data, topic2);
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
            #endregion
        }

        private void GuiMQTTEventAN(KetQuaObjectAI kqObjectAI)
        {
            #region Đẩy sự kiện về MQTTServer
            if (configs.thongTinMQTTServer.isSuDungMQTT)
            {
                try
                {
                    //string topic = "STM_AnNinh/AnNinh";
                    string topic = "STM_AnNinh/AnNinh";
                    if (kqObjectAI.LoaiBaoCao == "vung_cam")
                    {
                        topic = "VungCam/Cam1";
                    }
                   
                    var settings = new JsonSerializerSettings
                    {
                        DateFormatString = "yyyy-MM-dd HH:mm:ss"
                    };
                    PublishDataMQTT(JsonConvert.SerializeObject(kqObjectAI, settings), topic);
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
            #endregion
        }

        #region main form closing
        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                StaticPool.prepareToRestartOrShutdown = true;

                if (!StaticPool.isRestartAppByError)
                {
                    //if (isKhoiDongLaiMayLuc0Gio || MessageBox.Show(StaticPool.language == "vi-VN" ? "Bạn có thực sự muốn đóng chương trình ?" : "Do you want to exit ?", StaticPool.language == "vi-VN" ? "Thông báo" : "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        StaticPool.prepareToRestartOrShutdown = true;
                        // stop update status
                        timerStatus.Stop();
                        backgroundWorkerReloadDatabase.CancelAsync();

                        StopMqttClient();

                        // stop all lane
                        StopCamera(true);

                        // Ngắt kết nối đến CSDL
                        configs.CloseDatabaseConnection();

                        TuDongXoaDuLieuWorker.CancelAsync();
                        ReSyncWorker1.CancelAsync();

                        recycleController.Stop();
                        // set current system setting 
                        SilverSea.Untilities.SystemUntils.SetCurrentSystemSetting();
                        Configuration.logger.Information("Stop Application");
                    }
                    //else e.Cancel = true;
                }
                else
                {
                    StaticPool.prepareToRestartOrShutdown = true;
                    // stop update status
                    timerStatus.Stop();
                    backgroundWorkerReloadDatabase.CancelAsync();
                    ReSyncWorker1.CancelAsync();

                    // stop all lane
                    StopCamera(true);

                    // Ngắt kết nối đến CSDL
                    configs.CloseDatabaseConnection();
                    // set current system setting 
                    SilverSea.Untilities.SystemUntils.SetCurrentSystemSetting();
                    Configuration.logger.Information("Stop Application");
                }
            }
            catch (Exception ex)
            {
            }

        }
        #endregion

        #region main form resize
        private void MainForm_Resize_old(object sender, EventArgs e)
        {
            //if (!configs.isLockMaxMinProgram)
            //{
            //    if (this.WindowState == FormWindowState.Minimized)
            //    {
            //        notifyIcon1.Visible = true;
            //        notifyIcon1.ShowBalloonTip(300);
            //        this.ShowInTaskbar = false;
            //        this.Hide();
            //    }
            //    else
            //        notifyIcon1.Visible = false;
            //}

            AdjustForm();

            //if (configs.isLockMaxMinProgram)
            //{
            //    this.WindowState = FormWindowState.Maximized;
            //}
            //else
            //{

            //}
        }
        #endregion

        #region menu
        #region Hethong
        #region exit
        private void miExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region system configuration
        private void miConfiguration_Click(object sender, EventArgs e)
        {
            StopMqttClient();
            //StopCamera();

            frmConfigDevice frm = new frmConfigDevice();
            frm.ShowDialog();

            //StartCamera();
            StartMqttClient();

        }
        #endregion

        #region option
        private void miOption_Click(object sender, EventArgs e)
        {
            tblOption frm = new tblOption();
            frm.ShowDialog(this);

            configs.ptdt_a = (double)(configs.nguongScoreCaoNhat * 100 - configs.nguongScoreThapNhat * 100) / (99 - 1);
            configs.ptdt_b = configs.nguongScoreThapNhat * 100 - 1 * configs.ptdt_a;
            configs.diemDoiChieuGH = (configs.nguongChonTrackbarDoiChieu * configs.ptdt_a + configs.ptdt_b) * 0.01;
            if (configs.nguongChonTrackbarDoiChieu2 > 0)
                configs.diemDoiChieuGH2 = (configs.nguongChonTrackbarDoiChieu2 * configs.ptdt_a + configs.ptdt_b) * 0.01;

            DatLaiLayoutGiaoDien();
        }
        #endregion

        #region operator
        private void miOperator_Click(object sender, EventArgs e)
        {
            frmUsers frm = new frmUsers();
            frm.ShowDialog();
        }
        #endregion

        #region change password
        private void miChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Đã đổi mật khẩu thành công." : "Password changed successfully.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Configuration.logger.Information("Change Password");
            }
        }
        #endregion

        #region login click
        private void miLogin_Click(object sender, EventArgs e)
        {
            configs.LoadUsers();
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Login(configs.currentUser);

                Configuration.logger.Information("Login: " + configs.currentUser.Name);
            }
        }
        #endregion

        #region login
        private void Login(User user)
        {
            if (user != null)
            {

                // He thong
                icbHeThong.Enabled = true;
                icbHT_QuantriNguoiDung.Enabled = user.QuanLyNguoiDung;
                icbHT_DoiMatKhau.Enabled = true;
                icbHT_TuyChon.Enabled = user.CauHinhHeThong;

                // Du lieu
                icbBaoCao.Enabled = user.QuanLyNhanVien.Contains("Xem=True");
                icbDuLieu.Enabled = user.QuanLyNhanVien.Contains("Xem=True");
                icbDL_DuLieuHeThong.Enabled = user.QuanLyNhanVien.Contains("Xem=True");
                icbDL_DSDiemGS.Enabled = user.QuanLyNhanVien.Contains("Xem=True");
                icbDL_DSKhuonMatCB.Enabled = user.QuanLyNhanVien.Contains("Xem=True");
                icbDL_DSBienSoCB.Enabled = user.QuanLyNhanVien.Contains("Xem=True");

                icbBanDoSo.Enabled = user.BCSuKien.Contains("Xem=True");
                icbANSuKien.Enabled = user.BCSuKien.Contains("Xem=True");
                icbBSSuKien.Enabled = user.BCSuKien.Contains("Xem=True");
                icbThongKeBS.Enabled = user.BCSuKien.Contains("Xem=True");
                icbKMSuKien.Enabled = user.BCSuKien.Contains("Xem=True");
                icbBSAnh.Enabled = user.BCSuKien.Contains("Xem=True");
                // Dang nhap & Dang xuat
                icbDangNhap.Enabled = false;
                icbDangXuat.Enabled = true;


                // He thong
                miOperator.Enabled = user.QuanLyNguoiDung;
                miConfiguration.Enabled = user.CauHinhHeThong;
                miOption.Enabled = user.CauHinhHeThong;
                miChangePassword.Enabled = true;
                miLogin.Enabled = false;
                miLogout.Enabled = true;

                // Du lieu
                if (user.QuanLyNhanVien.Contains("Xem=False"))
                {
                    msData.Enabled = false;
                }
                else msData.Enabled = true;

                // Bao cao
                if (user.BCSuKien.Contains("Xem=False") && user.BCAnhThumbnail.Contains("Xem=False") && !user.BaoCaoThongKe && !user.BaoCaoLog)
                    msReport.Enabled = false;
                else
                    msReport.Enabled = true;


            }
            else
            {
                // He thong
                icbHeThong.Enabled = false;
                icbHT_QuantriNguoiDung.Enabled = false;
                icbHT_DoiMatKhau.Enabled = false;
                icbHT_TuyChon.Enabled = false;

                // Du lieu
                icbDuLieu.Enabled = false;
                icbDL_DuLieuHeThong.Enabled = false;
                icbDL_DSDiemGS.Enabled = false;
                icbDL_DSKhuonMatCB.Enabled = false;
                icbDL_DSBienSoCB.Enabled = false;

                icbBaoCao.Enabled = false;
                icbANSuKien.Enabled = false;
                icbBanDoSo.Enabled = false;
                icbBSSuKien.Enabled = false;
                icbThongKeBS.Enabled = false;
                icbKMSuKien.Enabled = false;
                icbBSAnh.Enabled = false;

                // Dang nhap & Dang xuat
                icbDangNhap.Enabled = true;
                icbDangXuat.Enabled = false;


                msData.Enabled = false;
                msReport.Enabled = false;

                miOperator.Enabled = false;
                miChangePassword.Enabled = false;
                miLogin.Enabled = true;
                miLogout.Enabled = false;
                miConfiguration.Enabled = false;
                miOption.Enabled = false;

                lblUserName.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
                lblUserName.ForeColor = Color.Red;

            }
        }
        #endregion

        #region logout click
        private void miLogout_Click(object sender, EventArgs e)
        {
            configs.LoadUsers();
            Login(null);

            Configuration.logger.Information("Logout: " + configs.currentUser.Name);

            configs.currentUser = null;
            miLogin_Click(null, null);
        }
        #endregion

        #endregion

        #region DuLieu
        private void miDuLieuHeThong_Click(object sender, EventArgs e)
        {
            frmDuLieuHeThong frm = new frmDuLieuHeThong();
            frm.ShowDialog(this);

            if (frm.isCoThayDoi)
            {
                configs.UpdateCapNhapThongTinData();
            }
        }

        private void miDSKhuonMatCanhBao_Click(object sender, EventArgs e)
        {
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.ShowDialog(this);
        }

        private void miDSBienSoCanhBao_Click(object sender, EventArgs e)
        {
            frmDanhSachXeCB frm = new frmDanhSachXeCB();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                configs.LoadVehicle();
            }
        }
        #endregion

        #region BaoCao
        private void msReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(Application.StartupPath + "\\BaoCao\\STM_AnNinh.exe"))
                {
                    System.Diagnostics.Process.Start(Application.StartupPath + "\\BaoCao\\STM_AnNinh.exe");
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        #region Help


        private void miHelp_Click(object sender, EventArgs e)
        {

        }

        private void miSupportOnline_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists("TeamViewerQS_vi.exe"))
            {
                System.Diagnostics.Process.Start("TeamViewerQS_vi.exe");
            }
        }

        #region about
        private void miAbout_Click(object sender, EventArgs e)
        {
            frmAbout frm = new frmAbout();
            frm.ShowDialog();
        }
        #endregion
        #endregion

        #endregion

        private void labelCamera_Click(object sender, EventArgs e)
        {
            frmChiTietNguoiCB frm = new frmChiTietNguoiCB();
            frm.ShowDialog(this);
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Show();
                this.WindowState = FormWindowState.Maximized;
                this.Activate();
                notifyIcon1.Visible = false;
                this.ShowInTaskbar = true;
            }
        }

        #region timer status
        // timer show app status
        int countUpdate = 0;
        int countDongCanhBao = 0;
        bool isKhoiDongLaiMayLuc0Gio = false;

        bool isHienThiAnh = false;

        private DateTime lastTimeCheckStatus = DateTime.Now;

        private DateTime lastTimeRecycleImageFolder = DateTime.UtcNow;
        private DateTime lastTimeCheckAIServer = DateTime.UtcNow.AddHours(-1);
        int count_HienThongTin = 0;
        int count_HienDanhSachKhuonMat = 0;
        private object lockObject = new object();
        private async void timerStatus_Tick(object sender, EventArgs e)
        {
            try
            {
                if (configs.isKichHienThongTinBS)
                    count_HienThongTin++;
                if (count_HienThongTin >= 5)
                {
                    count_HienThongTin = 0;
                    configs.isKichHienThongTinBS = false;
                }

                if (configs.isTamDungXuLyDoMoDSKhuonMatCanhBao)
                    count_HienDanhSachKhuonMat++;
                if (count_HienDanhSachKhuonMat >= 60)
                {
                    count_HienDanhSachKhuonMat = 0;
                    configs.isTamDungXuLyDoMoDSKhuonMatCanhBao = false;
                }

                if (StaticPool.isRestartAppByError)
                {
                    MainForm_FormClosing(null, null);
                    //Application.Exit();
                }
                else
                {
                    isHienThiAnh = chkHienThiAnh.Checked;

                    #region tao thu muc anh đăng ký để các phần mềm client đăng ký được ảnh khuôn mặt
                    if (lastTimeCheckStatus.Date != DateTime.Now.Date)
                    {
                        //if (configs.ipMayTinh == "10.82.160.131")
                        configs.CreateImageFolder_DKXeThang();
                        lastTimeCheckStatus = DateTime.Now;
                    }
                    #endregion

                    #region check database connection + xóa file
                    databaseReconnectIndex++;
                    if (databaseReconnectIndex >= 6)
                    {
                        //tsCountFileChoXoa.Text = "File: " + listFileChoXoas.Length.ToString() + "; " +
                        //    "DS đối tượng KM: " + configs.nhanViens.Count.ToString() + ", " +
                        //    "BS: " + configs.vehicles.Count.ToString();

                        tsCountFileChoXoa.Text = "Delete: " + recycleController.FileToDeleteCount + "/" + recycleController.FolderToDeleteCount + "; " +
                            "Faces: " + configs.nhanViens.Count.ToString() + ", " +
                            "License plates: " + configs.vehicles.Count.ToString();

                        databaseReconnectIndex = 0;
                        // start CaptureWorker
                        if (databaseWorker != null && !databaseWorker.IsBusy)
                            databaseWorker.RunWorkerAsync();
                    }
                    #endregion

                    #region reload database
                    countUpdate++;
                    if (countUpdate >= 30)
                    {
                        countUpdate = 0;
                        if (!backgroundWorkerReloadDatabase.IsBusy)
                            backgroundWorkerReloadDatabase.RunWorkerAsync();
                    }
                    #endregion

                    #region dong canh bao
                    countDongCanhBao++;
                    if (countDongCanhBao >= 3 && (configs.MaDuyNhat_DongCanhBao != "" || configs.IDEvent_DongCanhBao > -1))
                    {
                        countDongCanhBao = 0;
                        try
                        {
                            if (configs.MaDuyNhat_DongCanhBao != "")
                            {
                                foreach (Control controlKM in flpDSTrungKhop.Controls)
                                {
                                    panelKhuonMat2Anh faceKMControl = (panelKhuonMat2Anh)controlKM;
                                    //MessageBox.Show(faceKMControl.MaDuyNhat + "  " + configs.MaDuyNhat_DongCanhBao);
                                    if (faceKMControl.MaUID == configs.MaDuyNhat_DongCanhBao)
                                    {
                                        flpDSTrungKhop.Controls.Remove(controlKM);
                                        configs.MaDuyNhat_DongCanhBao = "";
                                        configs.IDEvent_DongCanhBao = -1;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                foreach (Control controlKM in flpDSTrungKhop.Controls)
                                {
                                    panelKhuonMat2Anh faceKMControl = (panelKhuonMat2Anh)controlKM;
                                    //MessageBox.Show(faceKMControl.MaDuyNhat + "  " + configs.MaDuyNhat_DongCanhBao);
                                    if (faceKMControl.ObjectKM.IdEvent == configs.IDEvent_DongCanhBao)
                                    {
                                        flpDSTrungKhop.Controls.Remove(controlKM);
                                        configs.MaDuyNhat_DongCanhBao = "";
                                        configs.IDEvent_DongCanhBao = -1;
                                        break;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error(ex.ToString());
                        }
                    }

                    //if (configs.isKhoiDongLaiPMLuc0Gio)
                    {
                        DateTime dt = configs.GetDateTimeFromServer();
                        if (dt.Hour == 0 && dt.Minute == 0 && dt.Second <= 3)
                        {
                            //Configuration.logger.Information("Khoi dong lai may tinh luc 0 gio");
                            //isKhoiDongLaiMayLuc0Gio = true;
                            //Application.Restart();
                        }
                        else if (dt.Hour == 12 && dt.Minute == 0 && dt.Second <= 3)
                        {
                            Task.Run(() => configs.taoBangLuuDuLieu());
                        }
                    }
                    #endregion

                    #region xoa du lieu tu dong tu 22 den 23 gio
                    //if (DateTime.Now.Hour == 22 && DateTime.Now.Minute < 30 && recycleController.FolderToDeleteCount <= 0)
                    if (DateTime.UtcNow.Subtract(lastTimeRecycleImageFolder).TotalMinutes > 30)
                    {
                        if (!TuDongXoaDuLieuWorker.IsBusy)
                        {
                            lastTimeRecycleImageFolder = DateTime.UtcNow;
                            TuDongXoaDuLieuWorker.RunWorkerAsync();
                        }
                    }
                    #endregion

                    //if (configs.thoigianTamHoanXuLy > DateTime.Now)
                    //{
                    //    // stop all lane
                    //    StopCamera();
                    //    configs.thoigianTamHoanXuLy = DateTime.Now.AddMinutes(-1);
                    //    Thread.Sleep(5000);
                    //    StartCamera();

                    //    Console.WriteLine("Tam hoan xu ly");
                    //}

                    #region isResetThongTin || isResetThongTinCamera
                    if (isResetThongTin || isResetThongTinCamera)
                    {
                        #region stop cac timer
                        // stop update status
                        timerStatus.Stop();

                        if (isResetThongTinCamera)
                        {
                            // stop all lane
                            StopCamera();

                            configs.LoadCameras();

                            StartCamera();
                            Console.WriteLine("isResetThongTinCamera");

                            isResetThongTinCamera = false;
                        }
                        #endregion

                        Thread.Sleep(5000);
                        
                        if (isResetThongTin)
                        {
                            #region load lai thong tin va chay lại phan mem tu dau
                            // start timer for synchronize datetime
                            ServerTime.Start();
                            configs.LayThongTinKhaiBao();
                            configs.LoadAppSettingFile();


                            configs.ptdt_a = (double)(configs.nguongScoreCaoNhat * 100 - configs.nguongScoreThapNhat * 100) / (100 - 50);
                            configs.ptdt_b = (double)(configs.nguongScoreThapNhat * 100 - configs.ptdt_a * 50);

                            configs.diemDoiChieuGH = (configs.nguongChonTrackbarDoiChieu * configs.ptdt_a + configs.ptdt_b) * 0.01;

                            if (configs.nguongChonTrackbarDoiChieu2 > 0)
                            {
                                configs.diemDoiChieuGH2 = (configs.nguongChonTrackbarDoiChieu2 * configs.ptdt_a + configs.ptdt_b) * 0.01;
                            }

                            chkGomNhomGiong.Checked = configs.isGomNhomDoiChieuGiong;
                            chkGomNhomKhac.Checked = configs.isGomNhomDoiChieuKhac;

                            Task.Run(() => configs.DeleteSnapshotTempFiles());
                            DatLaiLayoutGiaoDien();
                            #endregion
                            isResetThongTin = false;
                        }

                        // start timer for update status
                        timerStatus.Start();
                    }
                    #endregion

                    #region check ai server status
                    try
                    {
                        if (DateTime.UtcNow.Subtract(lastTimeCheckAIServer).TotalSeconds > 120.0)
                        {
                            lastTimeCheckAIServer = DateTime.UtcNow;

                            if (StaticPool.isCoKhuonMat && !(configs.CheckAIServiceHttp(configs.apiFaceIP, configs.apiFacePort)))
                            {
                                tsFaceServer.ForeColor = Color.Red;
                            }
                            else
                            {
                                tsFaceServer.ForeColor = Color.Green;
                            }

                            if (StaticPool.isCoBienSo && !(configs.CheckAIServiceHttp(configs.apiBienSoIP, configs.apiBienSoPort)))
                            {
                                tsANPRServer.ForeColor = Color.Red;
                            }
                            else
                            {
                                tsANPRServer.ForeColor = Color.Green;
                            }

                            if (Configuration.allowSaveToFTP && fileUploader.CheckAIServiceHttps())
                            {
                                tsSync_Server.ForeColor = Color.Green;
                            }
                            else
                            {
                                tsSync_Server.ForeColor = Color.Red;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                        Configuration.logger.Error(ex.ToString());
                    }

                    #endregion
                }
                if (StaticPool.isDemo && StaticPool.DateExp < DateTime.Now)
                {
                    StaticPool.SaveToLogFile("Het thoi gian su dung demo");
                    isKhoiDongLaiMayLuc0Gio = true;
                    Application.Exit();
                }

                //Xóa những KM hết hạn
                lock (lockObject)
                {
                    CleanupPendingFaces();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void tsFaceServer_Click(object sender, EventArgs e)
        {
            //DialogResult resultButton = MessageBox.Show("Bật AI Khuôn mặt ... ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //if (resultButton == DialogResult.Yes)
            //{
            //    aiFaceServer.ServerIP = configs.apiFaceIP;
            //    aiFaceServer.ServerPort = configs.apiFacePort;
            //    aiFaceServer.APIKey = configs.apiFaceKey;

            //    if (!string.IsNullOrEmpty(configs.apiFacePath) && (configs.apiFaceIP == "127.0.0.1" || configs.apiFaceIP.ToLower() == "localhost"))
            //    {
            //        aiFaceServer.Start(configs.apiFacePath);
            //    }

            //}
        }

        private void tsANPRServer_Click(object sender, EventArgs e)
        {
            //DialogResult resultButton = MessageBox.Show("Bật AI Biển số ... ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //if (resultButton == DialogResult.Yes)
            //{
            //    aiBienSoServer.ServerIP = configs.apiBienSoIP;
            //    aiBienSoServer.ServerPort = configs.apiBienSoPort;
            //    aiBienSoServer.APIKey = configs.apiBienSoKey;

            //    if (!string.IsNullOrEmpty(configs.apiBienSoPath) && (configs.apiBienSoIP == "127.0.0.1" || configs.apiBienSoIP.ToLower() == "localhost"))
            //    {
            //        aiBienSoServer.Start(configs.apiBienSoPath);
            //    }
            //}

        }

        private void tsHeadServer_Click(object sender, EventArgs e)
        {
            //DialogResult resultButton = MessageBox.Show("Bật AI Đám đông & Vùng cấm ... ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //if (resultButton == DialogResult.Yes)
            //{
            //    aiHeadServer.ServerIP = configs.apiHeadIP;
            //    aiHeadServer.ServerPort = configs.apiHeadPort;
            //    aiHeadServer.APIKey = configs.apiHeadKey;

            //    if (!string.IsNullOrEmpty(configs.apiHeadPath) && (configs.apiHeadIP == "127.0.0.1" || configs.apiHeadIP.ToLower() == "localhost"))
            //    {
            //        aiHeadServer.Start(configs.apiHeadPath);
            //    }
            //}
        }

        private void tsNodeServer_Click(object sender, EventArgs e)
        {
            DialogResult resultButton = MessageBox.Show("Bật NodeJS để share ảnh", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultButton == DialogResult.Yes)
            {
                callVBScipt(Application.StartupPath + @"\STM_AnNinh_NodeJS", "launchquie.vbs");
            }
        }

        private static System.Diagnostics.Process proc = null;
        public static void StartWebClient(object obj)
        {
            try
            {
                if (File.Exists(Application.StartupPath + "\\STM_AnNinh_NodeJS\\app.js"))
                {

                    // create the ProcessStartInfo using "cmd" as the program to be run,
                    // and "/c " as the parameters.
                    // Incidentally, /c tells cmd that we want it to execute the command that follows,
                    // and then exit.
                    System.Diagnostics.ProcessStartInfo procStartInfo =
                        new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c node app.js");

                    procStartInfo.WorkingDirectory = Application.StartupPath + "\\STM_AnNinh_NodeJS";
                    // The following commands are needed to redirect the standard output.
                    // This means that it will be redirected to the Process.StandardOutput StreamReader.
                    procStartInfo.RedirectStandardOutput = true;
                    procStartInfo.UseShellExecute = false;
                    // Do not create the black window.
                    procStartInfo.CreateNoWindow = true;
                    // Now we create a process, assign its ProcessStartInfo and start it
                    //System.Diagnostics.Process proc = new System.Diagnostics.Process();
                    proc = new System.Diagnostics.Process();
                    proc.StartInfo = procStartInfo;
                    proc.Start();
                    // Get the output into a string
                    string result = proc.StandardOutput.ReadToEnd();
                    // Display the command output.
                    Console.WriteLine(result);

                }
            }
            catch (Exception objException)
            {
                // Log the exception

                MainForm.configs.LogError("StartWebClient error: " + objException.ToString());
            }
        }

        #region delete old data
        private void TuDongXoaDuLieuWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    //đưa danh sách thư mục xóa vào hàng đợi
                    string imageFolderOriginal = Configuration.imageFolder;
                    //xoa du lieu theo ngay
                    if (configs.CheDoXoaDuLieu == 1)
                    {
                        DateTime deleteTo = DateTime.Now.AddDays(-configs.soNgayTuDongXoaDuLieu);

                        for (int i = 0; i < 5; i++)
                        {
                            DateTime datetimeDel = deleteTo.AddDays(-i);
                            string imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                            //imagePathDel.Enqueue(imageFolder);
                            if (System.IO.Directory.Exists(imageFolder))
                            {
                                recycleController.AddFolder(imageFolder);
                                Configuration.logger.Information("Xoa du lieu tu dong theo thoi gian: " + imageFolder);
                            }
                        }
                    }
                    //xoa tran du lieu theo dung luong
                    else if (configs.CheDoXoaDuLieu == 2)
                    {
                        try
                        {
                            string tenOCung = imageFolderOriginal.Substring(0, 1).ToUpper();

                            double freespace = 0;
                            if (configs.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                            {
                                if (freespace <= configs.dungLuongXoaTran)
                                {
                                    configs.xoaFileTheoDungLuong(false);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("TuDongXoaDuLieu:" + ex.ToString());
            }
        }
        #endregion

        #region background worker reload database
        public static DateTime thoiGianAutoUpdate = configs.GetDateTimeFromServer();
        public static DateTime thoiGianAutoUpdateCamera = configs.GetDateTimeFromServer();
        bool isResetThongTin = false;
        bool isResetThongTinCamera = false;
        string trangthaiES_Server = "...";
        private async void backgroundWorkerReloadDatabase_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!backgroundWorkerReloadDatabase.CancellationPending)
            {
                try
                {
                    //kiểm tra biến update
                    string command = "select ThoiGianCoUpdate, ThoiGianCoUpdateCamera from tblOption where ID = 0";
                    DataTable dt = configs.GetTable(command);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dtr = dt.Rows[0];
                        DateTime thoiGianUpdate = Convert.ToDateTime(dtr["ThoiGianCoUpdate"].ToString());
                        DateTime thoiGianUpdateCamera = Convert.ToDateTime(dtr["ThoiGianCoUpdateCamera"].ToString());

                        if (thoiGianAutoUpdate.Hour != thoiGianUpdate.Hour || thoiGianAutoUpdate.Minute != thoiGianUpdate.Minute || thoiGianAutoUpdate.Second != thoiGianUpdate.Second)
                        {
                            if (thoiGianUpdate >= configs.GetDateTimeFromServer().AddMinutes(-1))
                            {
                                Configuration.logger.Information("Cap nhat thong tin " + Application.ProductName + " " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                thoiGianAutoUpdate = thoiGianUpdate;
                                isResetThongTin = true;
                            }
                        }

                        if (thoiGianAutoUpdateCamera.Hour != thoiGianUpdateCamera.Hour || thoiGianAutoUpdateCamera.Minute != thoiGianUpdateCamera.Minute || thoiGianAutoUpdateCamera.Second != thoiGianUpdateCamera.Second)
                        {
                            if (thoiGianUpdateCamera >= configs.GetDateTimeFromServer().AddMinutes(-2))
                            {
                                Configuration.logger.Information("Cap nhat thong tin CAM " + Application.ProductName + " " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                thoiGianAutoUpdateCamera = thoiGianUpdateCamera;
                                isResetThongTinCamera = true;
                            }
                        }
                    }

                    if (Configuration.uriES == "127.0.0.1")
                    {
                        trangthaiES_Server = MainForm.configs.GetStatus_Elasticsearch_service();
                        if (trangthaiES_Server != "Running")
                        {
                            await MainForm.configs.Start_Elasticsearch_service_asynAsync();
                            trangthaiES_Server = MainForm.configs.GetStatus_Elasticsearch_service();
                        }
                    }
                    
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }
        #endregion

        #endregion

        #region timer synchronyze date time from server
        private void ServerTime_Tick(object sender, EventArgs e)
        {
            configs.ServerTimeNow.AddSeconds(1);
            tsDateTime.Text = configs.ServerTimeNow.ToString("dd/MM/yyyy HH:mm:ss");
            configs.ServerTimeNow = configs.ServerTimeNow.AddSeconds(1);

            // 30 phút đồng bộ 1 lần
            DateTime now = DateTime.Now;
            if (now.ToString("ss") == "00")
            {
                int minute = Convert.ToInt32(now.ToString("mm"));
                if (minute % 30 == 0)
                    configs.ServerTimeNow = configs.GetDateTimeFromServer();
            }

            //Thực hiện đồng bộ lại ảnh lỗi lúc 2h
            if (now.Hour == 2 && now.Minute == 0 && now.Second == 0)
            {
                if (Configuration.allowSaveToFTP && !ReSyncWorker1.IsBusy)
                {
                    ReSyncWorker1.RunWorkerAsync();
                }
            }
            //Khởi động lại service AI lúc 1h
            else if (now.Hour == 1 && now.Minute == 0 && now.Second == 0)
            {
                if (StaticPool.isCoBienSo && !string.IsNullOrEmpty(configs.apiBienSoPath))
                {
                    configs.StartService(MainForm.configs.apiBienSoPath);
                }
                if (StaticPool.isCoKhuonMat && !string.IsNullOrEmpty(configs.apiFacePath))
                {
                    configs.StartService(MainForm.configs.apiFacePath);
                }
                if ((StaticPool.isCoVungCam || StaticPool.isCoDamDong) && !string.IsNullOrEmpty(configs.apiHeadPath))
                {
                    configs.StartService(MainForm.configs.apiHeadPath);
                }
            }

            #region kiểm tra loại bỏ các object Cảnh báo đã xử lý

            if (MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN > 0)
            {
                switch (MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN)
                {
                    case 1://khuon mat
                        if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMatCanhBao")
                        {
                            foreach (Control control in flpDSTrungKhop.Controls)
                            {
                                if (control is panelKhuonMat2Anh)
                                {
                                    if (((panelKhuonMat2Anh)control).ObjectKM.IdEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        flpDSTrungKhop.Controls.Remove(control);
                                        break;
                                    }
                                }
                            }
                        }
                        else if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMat")
                        {
                            foreach (Control control in flpDSKhuonMat.Controls)
                            {
                                if (control is panelKhuonMat1Anh)
                                {
                                    if (((panelKhuonMat1Anh)control).ObjectKM.IdEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        flpDSKhuonMat.Controls.Remove(control);
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                }

                MainForm.configs.thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();
            }
            #endregion
        }
        #endregion

        #region database reconnect worker

        #region databaseWorker_DoWork
        private void databaseWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    //timer 6 giây sẽ chạy worker
                    CheckConnectionToMainDatabase();

                    //xóa file không có dữ liệu nhận dạng
                    for (int i = 0; i < configs.tblCameras.Count; i++)
                    {
                        HashSet<FileChoXoa> hashFileDaXuLys = new HashSet<FileChoXoa>();
                        //Console.WriteLine("ucCameras[i].listFileChoXoas = " + ucCameras[i].listFileChoXoas.Count);

                        if (ucCameras[i].listFileChoXoas.Count() > 10)
                        {
                            foreach (FileChoXoa fileChoXoa in ucCameras[i].listFileChoXoas.Keys)
                            {
                                if (fileChoXoa.ngaygio.AddSeconds(10) <= DateTime.Now)
                                {
                                    string fileAnh = fileChoXoa.fileanh;
                                    string fileAnhTC = fileChoXoa.fileanhTC;
                                    bool isXoaFile = true;
                                    if (ucCameras[i].listFileCoDuLieu_KMs.ContainsKey(fileAnh))
                                    {
                                        string temp = "";
                                        ucCameras[i].listFileCoDuLieu_KMs.TryRemove(fileAnh, out temp);

                                        isXoaFile = false;
                                    }
                                    if (ucCameras[i].listFileCoDuLieu_BSs.ContainsKey(fileAnh))
                                    {
                                        string temp = "";
                                        ucCameras[i].listFileCoDuLieu_BSs.TryRemove(fileAnh, out temp);

                                        isXoaFile = false;
                                    }
                                    if (ucCameras[i].listFileCoDuLieu_DamDongs.ContainsKey(fileAnh))
                                    {
                                        string temp = "";
                                        ucCameras[i].listFileCoDuLieu_DamDongs.TryRemove(fileAnh, out temp);
                                        isXoaFile = false;
                                    }
                                    if (ucCameras[i].listFileCoDuLieu_VungCams.ContainsKey(fileAnh))
                                    {
                                        string temp = "";
                                        ucCameras[i].listFileCoDuLieu_VungCams.TryRemove(fileAnh, out temp);
                                        isXoaFile = false;
                                    }
                                    if (ucCameras[i].listFileCoDuLieu_DanhNhaus.ContainsKey(fileAnh))
                                    {
                                        string temp = "";
                                        ucCameras[i].listFileCoDuLieu_DanhNhaus.TryRemove(fileAnh, out temp);
                                        isXoaFile = false;
                                    }
                                    if (ucCameras[i].listFileCoDuLieu_Ngas.ContainsKey(fileAnh))
                                    {
                                        string temp = "";
                                        ucCameras[i].listFileCoDuLieu_Ngas.TryRemove(fileAnh, out temp);
                                        isXoaFile = false;
                                    }
                                    if (ucCameras[i].listFileCoDuLieu_RoiDis.ContainsKey(fileAnh))
                                    {
                                        string temp = "";
                                        ucCameras[i].listFileCoDuLieu_RoiDis.TryRemove(fileAnh, out temp);
                                        isXoaFile = false;
                                    }
                                    //Console.WriteLine("fileToDelete = " + fileToDelete.Count);
                                    if (isXoaFile)
                                    {
                                        //fileToDelete.Enqueue(fileAnh);
                                        recycleController.AddFile(fileAnh);
                                        if (fileAnhTC.Length > 0)
                                        {
                                            recycleController.AddFile(fileAnhTC);
                                        }
                                    }

                                    hashFileDaXuLys.Add(fileChoXoa);
                                }
                            }
                        }

                        if (hashFileDaXuLys.Count > 0)
                        {

                            foreach (FileChoXoa fileChoXoa in hashFileDaXuLys)
                            {
                                DateTime outDT = DateTime.Now;
                                ucCameras[i].listFileChoXoas.TryRemove(fileChoXoa, out outDT);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

        #region check connection to main database
        int countSoLanLoiKetNoi = 0;
        private void CheckConnectionToMainDatabase()
        {
            try
            {
                if (!configs.IsMainDatabaseConnected())
                {
                    countSoLanLoiKetNoi++;
                    if (countSoLanLoiKetNoi >= 5)
                        Application.Restart();

                    SetStatusStripMainDatabase(Color.Red);
                    // kết nối lại
                    configs.OpenMainDatabaseConnection();
                    Configuration.logger.Information("reconnect to main database");
                }
                else
                {
                    countSoLanLoiKetNoi = 0;
                    SetStatusStripMainDatabase(Color.Green);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

        #region theardSafe for StatusStrip
        // forecolor
        delegate void SetStatusColorCallback(Color color);
        private void SetStatusStripMainDatabase(Color color)
        {
            if (statusStrip1.InvokeRequired)
            {
                SetStatusColorCallback d = new SetStatusColorCallback(SetStatusStripMainDatabase);
                this.Invoke(d, new object[] { color });
            }
            else
            {
                tsMainDatabaseStatus.BackColor = color;
            }
        }
        #endregion

        #endregion

        #region win32 API for recall mainform

        public void ShowWindow()
        {
            // Insert code here to make your form show itself.
            SilverSea.Untilities.Win32.ShowToFront(this.Handle);
        }
        #endregion

        private void chkGomNhomGiong_CheckedChanged(object sender, EventArgs e)
        {
            configs.isGomNhomDoiChieuGiong = chkGomNhomGiong.Checked;
        }

        private void chkGomNhomKhac_CheckedChanged(object sender, EventArgs e)
        {
            configs.isGomNhomDoiChieuKhac = chkGomNhomKhac.Checked;
        }

        private void LogInfo_Debug(string infoString)
        {
            if (StaticPool.enableDebug)
            {
                configs.LogInfo(infoString);
            }
        }

        private void danhSáchĐiểmGSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDanhSachDiemGS frm = new frmDanhSachDiemGS();

            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                configs.LoadDiemGS();
            }
        }

        [DllImport("gdi32.dll", EntryPoint = "BitBlt")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool BitBlt(
            [In()] System.IntPtr hdc, int x, int y, int cx, int cy,
            [In()] System.IntPtr hdcSrc, int x1, int y1, uint rop);
        private const int SRC_COPY = 0xCC0020;

        #region Các menu chính

        private void btnMenu_Click(object sender, EventArgs e)
        {
            Reset();

            CollapseMenu();
        }

        private void icbHeThong_Click(object sender, EventArgs e)
        {
            Reset();
            showSubMenu(panelSubMenuHeThong);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            //Button
            if (sender != null)
            {
                DefaultColorForPrevButton();
                //Button
                currentBtn = (IconButton)sender;

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = currentBtn.IconColor;


                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }

        private void icbDuLieu_Click(object sender, EventArgs e)
        {
            Reset();
            showSubMenu(panelSubMenuDuLieu);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            //Button
            if (sender != null)
            {
                DefaultColorForPrevButton();
                //Button
                currentBtn = (IconButton)sender;

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = currentBtn.IconColor;


                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }

        private void icbTroGiup_Click(object sender, EventArgs e)
        {
            Reset();
            showSubMenu(panelSubMenuTroGiup);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            //Button
            if (sender != null)
            {
                DefaultColorForPrevButton();
                //Button
                currentBtn = (IconButton)sender;

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = currentBtn.IconColor;


                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }
        #endregion

        #region Menu con trong mục Hệ thống
        private void icbHT_QuantriNguoiDung_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmUsers frm = new frmUsers();
            frm.ShowDialog();

        }

        private void icbHT_DoiMatKhau_Click(object sender, EventArgs e)
        {

            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmChangePassword frm = new frmChangePassword();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                SilverSeaMessageBox.Show(StaticPool.language != "en-US" ? "Đã đổi mật khẩu thành công." : "Password changed successfully.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Configuration.logger.Information("Change Password");
            }
        }

        private void icbHT_TuyChon_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            tblOption frm = new tblOption();
            frm.ShowDialog(this);

            configs.ptdt_a = (double)(configs.nguongScoreCaoNhat * 100 - configs.nguongScoreThapNhat * 100) / (100 - 50);
            configs.ptdt_b = configs.nguongScoreThapNhat * 100 - configs.ptdt_a * 50;
            configs.diemDoiChieuGH = (configs.nguongChonTrackbarDoiChieu * configs.ptdt_a + configs.ptdt_b) * 0.01;
            if (configs.nguongChonTrackbarDoiChieu2 > 0)
            {
                configs.diemDoiChieuGH2 = (configs.nguongChonTrackbarDoiChieu2 * configs.ptdt_a + configs.ptdt_b) * 0.01;
            }

            DatLaiLayoutGiaoDien();

            if (Configuration.allowSaveToFTP)
            {
                tsSync_Server.Visible = true;
            }
            else tsSync_Server.Visible = false;
        }

        private void icbCamSetting_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            StopMqttClient();
            StopCamera();

            frmConfigDevice frm = new frmConfigDevice();
            frm.ShowDialog();

            StartCamera();
            StartMqttClient();
        }
        #endregion

        #region Menu con trong mục Dữ liệu
        private void icbDL_DuLieuHeThong_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDuLieuHeThong frm = new frmDuLieuHeThong();
            frm.ShowDialog(this);

            if (frm.isCoThayDoi)
            {
                configs.UpdateCapNhapThongTinData();
            }
        }

        private void icbDL_DSDiemGS_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDanhSachDiemGS frm = new frmDanhSachDiemGS();

            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                configs.LoadDiemGS();
            }
        }

        private void icbDL_DSKhuonMatCB_Click(object sender, EventArgs e)
        {
            MainForm.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao = true;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                configs.UpdateCapNhapThongTinData();
            }

            MainForm.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao = false;
        }

        private void icbDL_DSBienSoCB_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDanhSachXeCB frm = new frmDanhSachXeCB();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                configs.UpdateCapNhapThongTinData();
                configs.LoadVehicle();
            }
        }
        #endregion

        #region Menu con trong mục Trợ giúp
        private void icbTG_HDSD_Click(object sender, EventArgs e)
        {

        }

        private void icbTG_HoTroOnline_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists("TeamViewerQS_vi.exe"))
            {
                System.Diagnostics.Process.Start("TeamViewerQS_vi.exe");
            }
        }

        private void icbTG_GioiThieu_Click(object sender, EventArgs e)
        {
            frmAbout frm = new frmAbout();
            frm.ShowDialog();
        }

        #endregion

        private void icbDangNhap_Click(object sender, EventArgs e)
        {
            ActivateMenuButtonBottom(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            configs.LoadUsers();
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Login(configs.currentUser);

                Configuration.logger.Information("Login: " + MainForm.configs.currentUser.Name);
                lblUserName.Text = "Welcome: " + MainForm.configs.currentUser.Name;
                lblUserName.ForeColor = Color.LightGreen;

                iconCurrentChildForm.IconChar = IconChar.UserLarge;
                iconCurrentChildForm.IconColor = Color.White;
                labelTitleChildForm.Text = "Login :" + MainForm.configs.currentUser.Name;

                btnMenu_Click(null, null);
            }

        }

        private void icbDangXuat_Click(object sender, EventArgs e)
        {
            Reset();
            hideSubMenu();
            //CollapseMenu();
            ActivateMenuButtonBottom(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            configs.LoadUsers();
            Login(null);

            Configuration.logger.Information("Logout: " + configs.currentUser.Name);
            lblUserName.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
            configs.currentUser = null;
            lblUserName.ForeColor = Color.Red;

            iconCurrentChildForm.IconChar = IconChar.UserLarge;
            iconCurrentChildForm.IconColor = Color.Red;
            labelTitleChildForm.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";


            //configs.LoadUsers();
            //Login(null);

            //Configuration.logger.Information("Logout: " + configs.currentUser.Name);

            //configs.currentUser = null;
            //miLogin_Click(null, null);
        }

        private void icbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void labelCanhBao_DoubleClick(object sender, EventArgs e)
        {

        }

        private void backgroundWorkerReloadDatabase_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            tsTrangThaiES.Text = "ES " + trangthaiES_Server;
        }

        private void flpDSKhuonMat_Paint(object sender, PaintEventArgs e)
        {

        }

        private void icbTG_NgonNgu_Click(object sender, EventArgs e)
        {
            string selectedLanguage = "vi"; // Hoặc "en" tùy thuộc vào lựa chọn
            if (icbTG_NgonNgu.Tag.ToString() == "English")
            {
                selectedLanguage = "en-US";
            }
            else if (icbTG_NgonNgu.Tag.ToString() == "Tiếng việt")
            {
                selectedLanguage = "vi";
            }
            frmMessage frm = new frmMessage();
            if (selectedLanguage == "vi")
            {
                if (MessageBox.Show("Do you want to change language to Vietnamese?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                frm.Message = "Phần mềm sẽ được khởi động lại!";
            }
            else
            {
                if (MessageBox.Show("Bạn có muốn chuyển ngôn ngữ sang Tiếng Anh?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                frm.Message = "Software will be restarted!";
            }
            StaticPool.language = selectedLanguage;
            Properties.Settings.Default.AppLanguage = selectedLanguage;
            Properties.Settings.Default.Save();

            ChangeLanguage(selectedLanguage);

            frm.CountTimeToExit = 10;
            frm.ShowDialog(this);

            StaticPool.isRestartAppByError = true;
            //Application.Exit();
            Application.Restart();
            //RestartApplication();
        }
        //private void RestartApplication()
        //{
        //    var fileName = Application.ExecutablePath;
        //    Process.Start(fileName);
        //    Environment.Exit(0);
        //}
        public void ChangeLanguage(string cultureCode)
        {
            //Console.WriteLine(cultureCode);
            
            CultureInfo culture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentUICulture = culture;
            //Thread.CurrentThread.CurrentCulture = culture;
        }

        private void icTestCauHinh_Click(object sender, EventArgs e)
        {
            frmCauHinhCameraHangLoat frm = new frmCauHinhCameraHangLoat();
            frm.ShowDialog();
        }

        private void icbBaoCao_Click(object sender, EventArgs e)
        {
            Reset();
            showSubMenu(panelSubMenuBaoCao);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            //Button
            if (sender != null)
            {
                DefaultColorForPrevButton();
                //Button
                currentBtn = (IconButton)sender;

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = currentBtn.IconColor;


                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }

        private void icbBSSuKien_Click(object sender, EventArgs e)
        {

            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmBCBienSo frm = new frmBCBienSo();
            frm.ShowDialog();
        }

        private void icbBSAnh_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmBCBienSoAnh frm = new frmBCBienSoAnh();
            frm.ShowDialog();
        }

        private void icbThongKeBS_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmBaoCaoThongKe2 frm = new frmBaoCaoThongKe2();
            frm.ShowDialog();
        }

        private void icbKMSuKien_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmBCKhuonMat frm = new frmBCKhuonMat();
            frm.ShowDialog();
        }

        private void icbANSuKien_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmBCAnNinh frm = new frmBCAnNinh();
            frm.ShowDialog();
        }

        
        private async void ReSyncWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                if (!ReSyncWorker1.CancellationPending)
                {
                    //Đồng bộ ảnh dừng đỗ
                    if (Configuration.allowLuuAnhDungDo)
                    {
                        var semaphore = new SemaphoreSlim(20); 
                        var tasks = new List<Task>();

                        var filesDungDo = configs.GetListFileDungDo();
                        if (filesDungDo != null && filesDungDo.Count > 0)
                        {
                            StaticPool.SaveToLogFile($"Dong bo file dung do: {filesDungDo.Count} files");
                            foreach (var file in filesDungDo)
                            {
                                await semaphore.WaitAsync(); // Chờ tới khi có "slot" rảnh
                                tasks.Add(Task.Run(async () =>
                                {
                                    try
                                    {
                                        if (File.Exists(file))
                                        {
                                            if (!fileUploader.UploadFilePro(file, file))
                                            {
                                                AddErrorFileToES(file);
                                            }
                                        }
                                    }
                                    finally
                                    {
                                        semaphore.Release(); // Giải phóng slot sau khi xong
                                    }
                                }));
                            }
                            await Task.WhenAll(tasks);
                            Console.WriteLine("done");
                        }
                    }
                   
                    //Đồng bộ file lỗi
                    var files = configs.GetErrorFiles();

                    if (files != null && files.Count > 0)
                    {
                        var semaphore = new SemaphoreSlim(20);
                        var tasks = new List<Task>();
                        foreach (var file in files)
                        {
                            await semaphore.WaitAsync();

                            tasks.Add(Task.Run(async () =>
                            {
                                try
                                {
                                    bool coXoa = false;

                                    if (File.Exists(file.file))
                                    {
                                        if (fileUploader.UploadFile(file.file))
                                        {
                                            coXoa = true;
                                        }
                                    }
                                    else
                                    {
                                        coXoa = true;
                                    }

                                    if (coXoa)
                                    {
                                        configs.DeleteDocInES(file.id);
                                    }
                                }
                                finally
                                {
                                    semaphore.Release();
                                }
                            }));
                        }

                        await Task.WhenAll(tasks);
                        Console.WriteLine("done");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                StaticPool.SaveToLogFile(ex.ToString());
            }
        }
        private void AddErrorFileToES(string errorFile)
        {
            try
            {
                string tenBang = "tblerrorfile";
                if (!MainForm.configs.clientES.Indices.Exists(tenBang).Exists)
                {
                    MainForm.configs.clientES.Indices.Create(tenBang, c => c
                         .Map<ErrorFile>(m => m.AutoMap())
                     );
                }

                ErrorFile errorFile1 = new ErrorFile();
                errorFile1.EventDateTime = DateTime.Now;
                errorFile1.file = errorFile;
                if (MainForm.configs.tblCameras != null && MainForm.configs.tblCameras.Count > 0)
                {
                    errorFile1.camid = MainForm.configs.tblCameras[0].ID;
                }
                var response = MainForm.configs.clientES.IndexAsync(errorFile1, idx => idx.Index(tenBang));
                Console.WriteLine("Luu file sync loi vao Elastic : " + errorFile + "--- Response:" + response.Result.ToString());
                StaticPool.SaveToLogFile_Debug("Luu file sync loi vao Elastic : " + errorFile + "--- Response:" + response.Result.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private void tsSync_Server_Click(object sender, EventArgs e)
        {
            if (Configuration.allowSaveToFTP && !ReSyncWorker1.IsBusy)
            {
                ReSyncWorker1.RunWorkerAsync();
            }
        }

        private void icbBanDoSo_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmBanDoSo2 frm = new frmBanDoSo2();
            frm.ShowDialog();
        }
    }
}
