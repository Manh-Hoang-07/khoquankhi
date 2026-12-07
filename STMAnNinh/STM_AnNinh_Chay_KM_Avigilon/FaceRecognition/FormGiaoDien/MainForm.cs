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
using CefSharp.DevTools.SystemInfo;
using OfficeOpenXml.FormulaParsing.ExpressionGraph.FunctionCompilers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.ObjectControl;

#endregion

namespace STM_AnNinh
{
    public partial class MainForm : Form
    {
        #region variable
        public static Grapevine.Server.RestServer restServer = new Grapevine.Server.RestServer();
        public static Configuration configs = new Configuration();
        // worker to reconnect sql server
        private int databaseReconnectIndex = 0;

        public static RecycleController recycleController = new RecycleController();

        //public static AIServer aiFaceServer = new AIServer("Welcome BienBac Face API!");
        //public static AIServer aiBienSoServer = new AIServer("Welcome BienBac BienSo API!");
        //public static AIServer aiHeadServer = new AIServer("Welcome BienBac HeadNguoiColor API!");
        //public static AIServer aiFaceEmotionServer = new AIServer("Welcome BienBac FaceEmotion API!");
        //public static AIServer aiPoseServer = new AIServer("Welcome BienBac HeadNguoiColor API!");
        //public static AIServer aiDanhNhauServer = new AIServer("Welcome BienBac BienSo API!");
        //public static AIServer aiVuKhiServer = new AIServer("Welcome BienBac VuKhi_KhoiChay API!");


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
            BatChongNhay();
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

            if (configs.oemInfo == "PMH")
            {

                /*Thiết lập ẩn các menu không cần thiết*/
                this.msReport.Visible = false;

            }
            if (configs.oemInfo == "MOBIFONE")
            {
                /*Thiết lập ẩn các menu không cần thiết*/
                this.msReport.Visible = false;

                //labelWelcome.Text = "mFace";
            }

            this.labelWelcome.Text = StaticPool.SystemName;
            this.Text = StaticPool.SystemName;
        }
        #endregion

        #region For customize form
        private int borderSize = 3;
        private System.Drawing.Size formSize;

        #region Menu form

        private IconButton currentBtn;
        private Panel leftBoderBtn;
        private Form currentChildForm;
        private const int MenuRong = 230;
        private const int MenuHep = 60;
        private const int WM_SETREDRAW = 0x000B;

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        // tạo sẵn một lần, không tạo Font mới mỗi lần ẩn/hiện menu
        private readonly Font fontMenuHep = new Font("Arial", 9, FontStyle.Bold);
        private readonly Font fontTieuDeRong = new Font("Arial", 24, FontStyle.Bold);
        private readonly Font fontNguoiDungRong = new Font("Arial", 12, FontStyle.Bold);

        private void CollapseMenu()
        {
            // không vẽ trong lúc đang đổi để các khối chuyển cùng một lúc
            // (chỉ khi cửa sổ đã hiện: bật lại WM_SETREDRAW trên cửa sổ chưa hiện sẽ làm nó hiện sớm)
            bool khoaVe = this.IsHandleCreated && IsWindowVisible(this.Handle);
            if (khoaVe) SendMessage(this.Handle, WM_SETREDRAW, 0, 0);

            Control[] cacKhung = { this, panelMenu, panelSubMenuHeThong, panelSubMenuDuLieu, panelSubMenuTroGiup };
            foreach (Control khung in cacKhung) khung.SuspendLayout();
            try
            {
                bool thuGon = panelMenu.Width == MenuRong;
                int doLech = (thuGon ? MenuHep : MenuRong) - panelMenu.Width;

                panelMenu.Width += doLech;
                // statusStrip1 neo theo form nên phải tự dời; tableLayoutPanelTong dock Fill nên tự co giãn
                statusStrip1.SetBounds(statusStrip1.Left + doLech, statusStrip1.Top, statusStrip1.Width - doLech, statusStrip1.Height);

                labelWelcome.Font = thuGon ? fontMenuHep : fontTieuDeRong;
                lblUserName.Font = thuGon ? fontMenuHep : fontNguoiDungRong;

                DatNutMenu(panelMenu, thuGon, 10);
                DatNutMenu(panelSubMenuHeThong, thuGon, 15);
                DatNutMenu(panelSubMenuDuLieu, thuGon, 15);
                DatNutMenu(panelSubMenuTroGiup, thuGon, 15);
            }
            finally
            {
                for (int i = cacKhung.Length - 1; i >= 0; i--) cacKhung[i].ResumeLayout(true);
                if (khoaVe)
                {
                    SendMessage(this.Handle, WM_SETREDRAW, 1, 0);
                    this.Refresh();
                }
            }
        }

        private static void DatNutMenu(Panel khung, bool thuGon, int leTrai)
        {
            foreach (Button nut in khung.Controls.OfType<Button>())
            {
                nut.Text = thuGon ? "" : "   " + nut.Tag.ToString();
                nut.ImageAlign = thuGon ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                nut.Padding = thuGon ? new Padding(0) : new Padding(leTrai, 0, 0, 0);
            }
        }

        // bật DoubleBuffered (thuộc tính protected) cho các bảng/khung để bớt chớp nền khi co giãn
        private void BatChongNhay()
        {
            System.Reflection.PropertyInfo thuocTinh = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Control[] cacKhung = { panelMenu, tableLayoutPanelTong, tableLayoutPanelDanhSach, tableLayoutPanel1, panel6, panel7, tableLLayoutPanelCam };
            foreach (Control khung in cacKhung)
                thuocTinh.SetValue(khung, true, null);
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

        #region
        //bool isTopPanelDragged = false;
        //bool isWindowMaximized = false;
        //Point offset;
        //System.Drawing.Size _normalWindowSize;
        //Point _normalWindowLocation = Point.Empty;


        //private void CustomFormEventCLick()
        //{
        //   this.FormBorderStyle = FormBorderStyle.None;

        //    //panelTilebar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseDown);
        //    //panelTilebar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseMove);
        //    //panelTilebar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseUp);
        //    //_CloseButton.Click += new System.EventHandler(_CloseButton_Click);
        //    //_MaxButton.Click += new System.EventHandler(_MaxButton_Click);

        //}
        //private void TopPanel_MouseDown(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == MouseButtons.Left)
        //    {
        //        isTopPanelDragged = true;
        //        Point pointStartPosition = this.PointToScreen(new Point(e.X, e.Y));
        //        offset = new Point();
        //        offset.X = this.Location.X - pointStartPosition.X;
        //        offset.Y = this.Location.Y - pointStartPosition.Y;
        //    }
        //    else
        //    {
        //        isTopPanelDragged = false;
        //    }
        //    if (e.Clicks == 2)
        //    {
        //        isTopPanelDragged = false;
        //        _MaxButton_Click(sender, e);
        //    }
        //}

        //private void TopPanel_MouseMove(object sender, MouseEventArgs e)
        //{
        //    if (isTopPanelDragged)
        //    {
        //        Point newPoint = panelTilebar.PointToScreen(new Point(e.X, e.Y));
        //        newPoint.Offset(offset);
        //        this.Location = newPoint;

        //        if (this.Location.X > 2 || this.Location.Y > 2)
        //        {
        //            if (isWindowMaximized)
        //            {
        //                this.Location = _normalWindowLocation;
        //                this.Size = _normalWindowSize;
        //                _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
        //                isWindowMaximized = false;
        //            }
        //        }

        //    }
        //}

        //private void TopPanel_MouseUp(object sender, MouseEventArgs e)
        //{
        //    isTopPanelDragged = false;
        //    if (this.Location.Y <= 5)
        //    {
        //        if (!isWindowMaximized)
        //        {
        //            _normalWindowSize = this.Size;
        //            _normalWindowLocation = this.Location;

        //            Rectangle rect = Screen.FromControl(this).WorkingArea;
        //            this.Location = Screen.FromControl(this).WorkingArea.Location;
        //            this.Size = new System.Drawing.Size(rect.Width, rect.Height);
        //            _MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
        //            isWindowMaximized = true;
        //        }
        //    }
        //}

        //private void _CloseButton_Click(object sender, EventArgs e)
        //{
        //    this.Close();
        //}

        //private void _MaxButton_Click(object sender, EventArgs e)
        //{

        //    if (isWindowMaximized)
        //    {
        //        this.Location = _normalWindowLocation;
        //        this.Size = _normalWindowSize;
        //        _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
        //        isWindowMaximized = false;
        //    }
        //    else
        //    {
        //        _normalWindowSize = this.Size;
        //        _normalWindowLocation = this.Location;

        //        Rectangle rect = Screen.FromControl(this).WorkingArea;
        //        this.Location = Screen.FromControl(this).WorkingArea.Location;
        //        this.Size = new System.Drawing.Size(rect.Width, rect.Height);
        //        _MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
        //        isWindowMaximized = true;
        //    }
        //}

        //private void _MinButton_Click(object sender, EventArgs e)
        //{
        //    this.WindowState = FormWindowState.Minimized;
        //}
        #endregion

        #region load main form        
        private Notify.NotifyService notifyService;

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Luồng gửi cảnh báo Email/Zalo/SMS; chỉ máy được chọn trong tbl_notify_settings.sender_machine mới gửi
            try
            {
                notifyService = new Notify.NotifyService(configs.db);
                notifyService.Start();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Không khởi động được NotifyService: " + ex.Message);
            }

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

            if (!StaticPool.showAbout)
            {
                icbTG_GioiThieu.Visible = false;
            }

            if (StaticPool.isCoKhuonMat)
            {
                icbDL_DSKhuonMatCB.Visible = true;
            }
            else icbDL_DSKhuonMatCB.Visible = false;
            if (StaticPool.isCoBienSo)
            {
                icbDL_DSBienSoCB.Visible = true;
            }
            else icbDL_DSBienSoCB.Visible = false;

            // panel menu "Dữ liệu" có chiều cao cố định trong designer, co lại theo số nút đang hiển thị
            // (không đọc Control.Visible vì panel cha đang ẩn thì mọi nút con đều trả về false)
            // "Dữ liệu hệ thống" (chỉ còn danh sách Địa điểm, không nơi nào dùng) bị ẩn khỏi menu
            icbDL_DuLieuHeThong.Visible = false;
            miDuLieuHeThong.Visible = false;
            int chieuCaoMenuDuLieu = icbDL_DSDiemGS.Height;
            if (StaticPool.isCoKhuonMat) chieuCaoMenuDuLieu += icbDL_DSKhuonMatCB.Height;
            if (StaticPool.isCoBienSo) chieuCaoMenuDuLieu += icbDL_DSBienSoCB.Height;
            panelSubMenuDuLieu.Height = chieuCaoMenuDuLieu;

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
            //notifyIcon1.Text = StaticPool.SystemName;
            //notifyIcon1.BalloonTipText = StaticPool.SystemName;
            //notifyIcon1.BalloonTipTitle = StaticPool.SystemName;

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


            #region start AI server
            //aiFaceServer.ServerIP = configs.apiFaceIP;
            //aiFaceServer.ServerPort = configs.apiFacePort;
            //aiFaceServer.APIKey = configs.apiFaceKey;

            //if (!string.IsNullOrEmpty(configs.apiFacePath) && (configs.apiFaceIP == "127.0.0.1" || configs.apiFaceIP.ToLower() == "localhost"))
            //    aiFaceServer.Start(configs.apiFacePath);

            //aiBienSoServer.ServerIP = configs.apiBienSoIP;
            //aiBienSoServer.ServerPort = configs.apiBienSoPort;
            //aiBienSoServer.APIKey = configs.apiBienSoKey;

            //if (!string.IsNullOrEmpty(configs.apiBienSoPath) && (configs.apiBienSoIP == "127.0.0.1" || configs.apiBienSoIP.ToLower() == "localhost"))
            //    aiBienSoServer.Start(configs.apiBienSoPath);

            //aiHeadServer.ServerIP = configs.apiHeadIP;
            //aiHeadServer.ServerPort = configs.apiHeadPort;
            //aiHeadServer.APIKey = configs.apiHeadKey;

            //if (!string.IsNullOrEmpty(configs.apiHeadPath) && (configs.apiHeadIP == "127.0.0.1" || configs.apiHeadIP.ToLower() == "localhost"))
            //    aiHeadServer.Start(configs.apiHeadPath);


            //callVBScipt(Application.StartupPath + @"\STM_AnNinh_NodeJS", "launchquie.vbs");
            //callVBScipt(Application.StartupPath + @"\STM_ANNINH_AI", "launchquietAIBS.vbs");
            //callVBScipt(Application.StartupPath + @"\STM_ANNINH_AI", "launchquietAIKM.vbs");
            //callVBScipt(Application.StartupPath + @"\STM_ANNINH_AI", "launchquietAIAN.vbs");

            //System.Diagnostics.Process.Start(Application.StartupPath + @"\STM_ANNINH_AI\" + "launchquietAIAN.bat");
            //System.Diagnostics.Process.Start(Application.StartupPath + @"\STM_ANNINH_AI\" + "launchquietAIKM.bat");
            //System.Diagnostics.Process.Start(Application.StartupPath + @"\STM_ANNINH_AI\" + "launchquietAIAN.bat");


            //aiFaceEmotionServer.ServerIP = configs.apiFaceEmotionIP;
            //aiFaceEmotionServer.ServerPort = configs.apiFaceEmotionPort;
            //aiFaceEmotionServer.APIKey = configs.apiFaceEmotionKey;
            //if (!string.IsNullOrEmpty(configs.apiFaceEmotionPath) && (configs.apiFaceEmotionIP == "127.0.0.1" || configs.apiFaceEmotionIP.ToLower() == "localhost"))
            //    aiFaceEmotionServer.Start(configs.apiFaceEmotionPath);

            //aiPoseServer.ServerIP = configs.apiPoseIP;
            //aiPoseServer.ServerPort = configs.apiPosePort;
            //aiPoseServer.APIKey = configs.apiPoseKey;
            //if (!string.IsNullOrEmpty(configs.apiPosePath) && (configs.apiPoseIP == "127.0.0.1" || configs.apiPoseIP.ToLower() == "localhost"))
            //    aiPoseServer.Start(configs.apiPosePath);

            //aiVuKhiServer.ServerIP = configs.apiVuKhiIP;
            //aiVuKhiServer.ServerPort = configs.apiVuKhiPort;
            //aiVuKhiServer.APIKey = configs.apiVuKhiKey;
            //if (!string.IsNullOrEmpty(configs.apiVuKhiPath) && (configs.apiVuKhiIP == "127.0.0.1" || configs.apiVuKhiIP.ToLower() == "localhost"))
            //    aiVuKhiServer.Start(configs.apiVuKhiPath);

            //aiDanhNhauServer.ServerIP = configs.apiDanhNhauIP;
            //aiDanhNhauServer.ServerPort = configs.apiDanhNhauPort;
            //aiDanhNhauServer.APIKey = configs.apiDanhNhauKey;
            //if (!string.IsNullOrEmpty(configs.apiDanhNhauPath) && (configs.apiDanhNhauIP == "127.0.0.1" || configs.apiDanhNhauIP.ToLower() == "localhost"))
            //    aiDanhNhauServer.Start(configs.apiDanhNhauPath);
            #endregion


            #region login
            Login(null);
            #endregion

            if (!configs.isLockMaxMinProgram)
            {
                //this.WindowState = FormWindowState.Minimized;
                //notifyIcon1.Visible = true;
                //notifyIcon1.ShowBalloonTip(100);
                //this.ShowInTaskbar = false;
                //this.Hide();
            }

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

            trangthaiES_Server = MainForm.configs.GetStatus_Elasticsearch_service();
            tsTrangThaiES.Text = "ES " + trangthaiES_Server;
            //_MaxButton_Click(null, null);
            //this.SetDesktopLocation(960, 0);
            this.WindowState = FormWindowState.Maximized;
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
                // tắt nhận dạng khuôn mặt -> ẩn cột "Chưa xác định", phần trống tự chia theo tỉ lệ cho các cột còn lại
                bool anCotKhuonMat = !StaticPool.isCoKhuonMat || configs.rongPanelKhuonMat == 0;
                if (anCotKhuonMat)
                {
                    //lable khuôn mặt
                    ColumnStyle style30 = styles3[0];
                    style30.Width = 0;
                }
                //panel khuon mat
                ColumnStyle style31 = styles3[1];
                style31.Width = anCotKhuonMat ? 0 : (float)configs.rongPanelKhuonMat;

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


                if (maxCamera <= 5)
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
                //TableLayoutRowStyleCollection styleRowtCam = tableLLayoutPanelCam.RowStyles;
                //RowStyle stylesRowCam1 = styleRowtCam[0];
                //RowStyle stylesRowCam2 = styleRowtCam[1];
                //RowStyle stylesRowCam3 = styleRowtCam[2];
                //RowStyle stylesRowCam4 = styleRowtCam[3];
                //RowStyle stylesRowCam5 = styleRowtCam[4];

                //if (maxCamera == 1)
                //{
                //    // Nếu số camera <=5 thì ẩn cột 2
                //    stylesRowCam1.Height = 50;
                //    stylesRowCam2.Height = 50;
                //    stylesRowCam3.Height = 0;
                //    stylesRowCam4.Height = 0;
                //    stylesRowCam5.Height = 0;
                //}
                //else if (maxCamera == 2)
                //{
                //    // Nếu số camera <=5 thì ẩn cột 2
                //    stylesRowCam1.Height = 50;
                //    stylesRowCam2.Height = 50;
                //    stylesRowCam3.Height = 0;
                //    stylesRowCam4.Height = 0;
                //    stylesRowCam5.Height = 0;
                //}
                //else if (maxCamera <= 3)
                //{
                //    // Nếu số camera <=5 thì ẩn cột 2
                //    stylesRowCam1.Height = 33;
                //    stylesRowCam2.Height = 33;
                //    stylesRowCam3.Height = 34;
                //    stylesRowCam4.Height = 0;
                //    stylesRowCam5.Height = 0;
                //}
                //else if (maxCamera == 4)
                //{
                //    // Nếu số camera <=5 thì ẩn cột 2
                //    stylesRowCam1.Height = 25;
                //    stylesRowCam2.Height = 25;
                //    stylesRowCam3.Height = 25;
                //    stylesRowCam4.Height = 25;
                //    stylesRowCam5.Height = 0;
                //}
                //else if (maxCamera == 4)
                //{
                //    // Nếu số camera <=5 thì ẩn cột 2
                //    stylesRowCam1.Height = 25;
                //    stylesRowCam2.Height = 25;
                //    stylesRowCam3.Height = 25;
                //    stylesRowCam4.Height = 25;
                //    stylesRowCam5.Height = 0;
                //}
                //else if (maxCamera >= 5)
                //{
                //    // Nếu số camera <=5 thì ẩn cột 2
                //    stylesRowCam1.Height = 20;
                //    stylesRowCam2.Height = 20;
                //    stylesRowCam3.Height = 20;
                //    stylesRowCam4.Height = 20;
                //    stylesRowCam5.Height = 20;
                //}
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }
        #endregion

        #region START STOP
        ucCamera[] ucCameras = new ucCamera[10] {new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(),
                                                 new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera() };
        public const int maxCamera = 10;
        // start lane
        private void StartCamera()
        {
            try
            {
                ucCameras = new ucCamera[10] {new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(),
                                                 new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera(), new ucCamera() };

                int index = 0;
                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        ChayCameraTaiKhung(i, index, KhungCamera()[index]);
                        index++;
                    }

                    // start io device
                    StartIODevice(i);
                }
                //if (MainForm.configs.oemInfo != "")
                //{
                //    panelCam5.BackColor = Color.White;
                //    panelCam5.BackgroundImage = Image.FromFile(MainForm.configs.oemLogoFilePath);
                //    panelCam5.BackgroundImageLayout = ImageLayout.Zoom;
                //}
                //else
                //{
                //panelCam4.BackgroundImage = Properties.Resources.logo2;
                //panelCam4.BackgroundImageLayout = ImageLayout.Zoom;
                //}

            }
            catch (Exception ex)
            {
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
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqRoiDi, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangNgaCompleteEvent(object sender, KetQuaObjectAI kqNga)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqNga, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangKhauTrangKinhCompleteEvent(object sender, KetQuaObjectAI kqAnNinh)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqAnNinh, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangKhoiChayCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong, "khoichay.wav"));
            }
        }

        private void MainForm_NhanDangDDCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong, "redalert.wav"));
            }
        }

        private void MainForm_NhanDangVCCompleteEvent(object sender, KetQuaObjectAI kqDamDong)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                Task.Run(() => HienThiCanhBaoLenGiaoDien(kqDamDong, "vungcam.wav"));
            }
        }
        private Control[] KhungCamera()
        {
            return new Control[] { panelCam1, panelCam2, panelCam3, panelCam4, panelCam5,
                                   panelCam6, panelCam7, panelCam8, panelCam9, panelCam10 };
        }

        // gắn ucCameras[i] vào khung trên giao diện rồi chạy camera i
        private void ChayCameraTaiKhung(int i, int viTri, Control khung)
        {
            ucCameras[i].APIIndex = viTri;
            khung.Controls.Add(ucCameras[i]);
            ucCameras[i].Dock = DockStyle.Fill;
            ucCameras[i].NhanDangKMCompleteEvent += MainForm_NhanDangKMCompleteEvent;
            ucCameras[i].NhanDangBSCompleteEvent += MainForm_NhanDangBSCompleteEvent;
            ucCameras[i].NhanDangDamDongCompleteEvent += MainForm_NhanDangDDCompleteEvent;
            ucCameras[i].NhanDangVungCamCompleteEvent += MainForm_NhanDangVCCompleteEvent;
            ucCameras[i].NhanDangKhoiChayCompleteEvent += MainForm_NhanDangKhoiChayCompleteEvent;
            ucCameras[i].NhanDangKhauTrangKinhCompleteEvent += MainForm_NhanDangKhauTrangKinhCompleteEvent;
            ucCameras[i].NhanDangNgaCompleteEvent += MainForm_NhanDangNgaCompleteEvent;
            ucCameras[i].NhanDangRoiDiCompleteEvent += MainForm_NhanDangRoiDiCompleteEvent;
            ucCameras[i].indexCamera = i;
            ucCameras[i].CurrentCamera = configs.cameras[i];
            ucCameras[i].Start();
            ucCameras[i].StartAnalyze();
        }

        private void HuySuKienCamera(ucCamera uc)
        {
            uc.NhanDangKMCompleteEvent -= MainForm_NhanDangKMCompleteEvent;
            uc.NhanDangBSCompleteEvent -= MainForm_NhanDangBSCompleteEvent;
            uc.NhanDangKhoiChayCompleteEvent -= MainForm_NhanDangKhoiChayCompleteEvent;
            uc.NhanDangDamDongCompleteEvent -= MainForm_NhanDangDDCompleteEvent;
            uc.NhanDangVungCamCompleteEvent -= MainForm_NhanDangVCCompleteEvent;
            uc.NhanDangKhauTrangKinhCompleteEvent -= MainForm_NhanDangKhauTrangKinhCompleteEvent;
            uc.NhanDangNgaCompleteEvent -= MainForm_NhanDangNgaCompleteEvent;
            uc.NhanDangRoiDiCompleteEvent -= MainForm_NhanDangRoiDiCompleteEvent;
        }

        // Chỉ ngắt camera i, chạy thao tác áp dụng cấu hình rồi chạy lại camera đó; các camera khác không bị gián đoạn.
        // Camera đang không chạy (tắt, hoặc đã ngắt toàn bộ) thì chỉ lưu.
        // Trả về mô tả lỗi nếu camera không chạy lại được, ngược lại null
        private string SuaMotCamera(int i, Action luu)
        {
            ucCamera cu = i >= 0 && i < ucCameras.Length ? ucCameras[i] : null;
            Control khung = cu == null ? null : cu.Parent;
            if (khung == null || cu.CurrentCamera == null)
            {
                luu();
                return null;
            }

            int viTri = Array.IndexOf(KhungCamera(), khung);
            var dongHo = System.Diagnostics.Stopwatch.StartNew();
            HuySuKienCamera(cu);
            cu.StopAnalyze();
            cu.SignalToStop();
            cu.Stop();
            khung.Controls.Remove(cu);
            Configuration.logger.Information("Ngắt camera " + (i + 1) + ": " + dongHo.ElapsedMilliseconds + " ms");

            try
            {
                luu();
            }
            finally
            {
                dongHo.Restart();
                ucCameras[i] = new ucCamera();
                ChayCameraTaiKhung(i, viTri, khung);
                Configuration.logger.Information("Chạy lại camera " + (i + 1) + ": " + dongHo.ElapsedMilliseconds + " ms");
            }
            return ucCameras[i].LoiKhoiDong;
        }

        private void BaoLoiCameraKhoiDong()
        {
            var loi = new List<string>();
            for (int i = 0; i < ucCameras.Length; i++)
                if (ucCameras[i] != null && ucCameras[i].LoiKhoiDong != null)
                    loi.Add("Camera " + (i + 1).ToString("00") + ": " + ucCameras[i].LoiKhoiDong);
            if (loi.Count > 0)
                MessageBox.Show(this, "Không mở được camera:\r\n" + string.Join("\r\n", loi), "Lỗi camera",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // stop lane
        private void StopCamera()
        {
            try
            {
                //StaticPool.isCoVungCam = false;
                //StaticPool.isCoDanhNhau = false;
                //StaticPool.isCoDamDong = false;
                int index = 0;

                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        HuySuKienCamera(ucCameras[i]);
                        ucCameras[i].StopAnalyze();
                    }

                    // stop io device
                    StopIODevice(i);
                }

                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        var dongHo = System.Diagnostics.Stopwatch.StartNew();
                        ucCameras[i].SignalToStop();
                        Configuration.logger.Information("Gửi tín hiệu dừng camera " + (i + 1) + ": " + dongHo.ElapsedMilliseconds + " ms");
                    }
                }

                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
                    {
                        var dongHo = System.Diagnostics.Stopwatch.StartNew();
                        ucCameras[i].Stop();
                        Configuration.logger.Information("Ngắt camera " + (i + 1) + ": " + dongHo.ElapsedMilliseconds + " ms");
                    }
                }

                for (int i = 0; i < 10; i++)
                {
                    if (configs.cameras[i].Enable && index < maxCamera)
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
                        index++;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        public static MqttClient_Publisher mqtt_publisher = new MqttClient_Publisher();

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

        #region gỡ thẻ cảnh báo
        // Gỡ thẻ khỏi danh sách và giải phóng luôn: chỉ Remove thì ảnh và handle Windows của thẻ cũ
        // tích lại, phần mềm chạy càng lâu càng chậm. Chỉ gọi trên luồng giao diện.
        private static void GoTheCanhBao(Control the)
        {
            if (the == null)
                return;
            if (the.Parent != null)
                the.Parent.Controls.Remove(the);
            GiaiPhongAnh(the);
            the.Dispose();
        }

        // Chèn thẻ mới lên đầu danh sách và bỏ thẻ cũ nhất. Danh sách có cả trăm thẻ, mỗi thẻ vài cửa sổ con:
        // để Windows vẽ lại theo từng bước thì mỗi thẻ mới giữ luồng giao diện hàng chục ms. Tắt vẽ, xếp một lần rồi vẽ lại
        private static void ThemTheLenDau(FlowLayoutPanel danhSach, Control the, int soToiDa)
        {
            // WM_SETREDRAW bật lại sẽ làm hiện cả cửa sổ đang ẩn, nên chỉ dùng khi danh sách đang hiển thị
            bool tatVe = danhSach.IsHandleCreated && IsWindowVisible(danhSach.Handle);
            if (tatVe)
                SendMessage(danhSach.Handle, WM_SETREDRAW, 0, 0);
            try
            {
                danhSach.SuspendLayout();
                try
                {
                    danhSach.Controls.Add(the);
                    danhSach.Controls.SetChildIndex(the, 0);
                    if (danhSach.Controls.Count >= soToiDa)
                        GoTheCanhBao(danhSach.Controls[danhSach.Controls.Count - 1]);
                }
                finally
                {
                    danhSach.ResumeLayout(true);
                }
            }
            finally
            {
                if (tatVe)
                {
                    SendMessage(danhSach.Handle, WM_SETREDRAW, 1, 0);
                    RedrawWindow(danhSach.Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_FRAME);
                }
            }
        }

        private const uint RDW_INVALIDATE = 0x0001, RDW_ERASE = 0x0004, RDW_ALLCHILDREN = 0x0080, RDW_FRAME = 0x0400;

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

        // Dispose control không tự giải phóng PictureBox.Image. Ảnh trên thẻ được nạp riêng từ file nên giải phóng được
        private static void GiaiPhongAnh(Control control)
        {
            PictureBox pic = control as PictureBox;
            if (pic != null && pic.Image != null)
            {
                Image anh = pic.Image;
                pic.Image = null;
                anh.Dispose();
            }
            foreach (Control con in control.Controls)
                GiaiPhongAnh(con);
        }
        #endregion

        #region HienThiKMLenGiaoDien
        // Sử dụng cho nhân dạng khuôn mặt
        DateTime lastTimeThemMoiNguoiLa = DateTime.UtcNow;
        List<PanelKhuonMat1AnhObject>[] panelKhuonMat1AnhObjects = { new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>() };
        int countLimitHangDoiGomNhom = 5;
        private void HienThiKMLenGiaoDien(List<KetQuaObjectAI> ketQuaKhuonMats)
        {
            try
            {
                string tenBang = "tbl_face_events";
                if (ketQuaKhuonMats != null && ketQuaKhuonMats.Count > 0)
                {
                    for (int i = 0; i < ketQuaKhuonMats.Count; i++)
                    {
                        KetQuaObjectAI ketQuaKhuonMat = ketQuaKhuonMats[i];
                        int indexCam = ketQuaKhuonMat.IndexCam;
                        bool isThemMoiXuLy = true;

                        # region Gom nhom cac khuon mat doi chieu thanh cong  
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
                                                ucFaceTCB ucKhuonMatCanhBao = controlKM as ucFaceTCB; //ucKhuonMatCanhBao.ObjectKM.IndexCam == ketQuaKhuonMat.IndexCam && // && ucKhuonMatCanhBao.ObjectKM.EventDateTime.AddSeconds(configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime
                                                if (ucKhuonMatCanhBao != null && ucKhuonMatCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong)
                                                {
                                                    //update mauid vao sql
                                                    if (!ucKhuonMatCanhBao.isDaLuuUIDLanDau)
                                                    {
                                                        configs.Try(() => { configs.Repo.Events.SetUid(tenBang, ucKhuonMatCanhBao.ObjectKM.IdEvent, ucKhuonMatCanhBao.MaUID, ucKhuonMatCanhBao.countLapLai); return true; });
                                                        ucKhuonMatCanhBao.isDaLuuUIDLanDau = true;
                                                    }
                                                    ucKhuonMatCanhBao.countLapLai++;

                                                    ucKhuonMatCanhBao.ObjectKM = ketQuaKhuonMat;
                                                    ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;

                                                    configs.Try(() => { configs.Repo.Events.SetUid(tenBang, ucKhuonMatCanhBao.ObjectKM.IdEvent, ucKhuonMatCanhBao.MaUID, ucKhuonMatCanhBao.countLapLai); return true; });

                                                    isThemMoiXuLy = false;
                                                    control = ucKhuonMatCanhBao;
                                                    //faceControl_MaDuyNhat = ucKhuonMatCanhBao.MaUID;
                                                    break;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            ucFaceTCB_CXD ucKmCanhBao = controlKM as ucFaceTCB_CXD;

                                            if (ucKmCanhBao != null && ucKmCanhBao.ObjectKM.IndexCam == ketQuaKhuonMat.IndexCam &&
                                                ucKmCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong &&
                                                ucKmCanhBao.ObjectKM.EventDateTime.AddSeconds(configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                            {
                                                //update mauid vao sql
                                                if (!ucKmCanhBao.isDaLuuUIDLanDau)
                                                {
                                                    configs.Try(() => { configs.Repo.Events.SetUid(tenBang, ucKmCanhBao.ObjectKM.IdEvent, ucKmCanhBao.MaUID, ucKmCanhBao.countLapLai); return true; });
                                                    ucKmCanhBao.isDaLuuUIDLanDau = true;
                                                }
                                                ucKmCanhBao.countLapLai++;

                                                ucKmCanhBao.ObjectKM = ketQuaKhuonMat;
                                                ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                                configs.Try(() => { configs.Repo.Events.SetUid(tenBang, ucKmCanhBao.ObjectKM.IdEvent, ucKmCanhBao.MaUID, ucKmCanhBao.countLapLai); return true; });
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
                                                configs.Try(() => { configs.Repo.Events.SetUid(tenBang, ketQuaKhuonMat.IdEvent, faceKMControl.MaUID, faceKMControl.countLapLai); return true; });
                                                faceKMControl.isDaLuuUIDLanDau = true;
                                            }

                                            //ketQuaKhuonMat.MaUID = faceKMControl.MaUID;

                                            faceKMControl.EventDateTime = ketQuaKhuonMat.EventDateTime;
                                            faceKMControl.PathAIDacTinhKM = ketQuaKhuonMat.PathAIDacTinhKM;
                                            faceKMControl.countLapLai++;
                                            faceKMControl.PathAnhKhuonMat = ketQuaKhuonMat.PathImageAIObj;

                                            configs.Try(() => { configs.Repo.Events.SetUid(tenBang, ketQuaKhuonMat.IdEvent, faceKMControl.MaUID, faceKMControl.countLapLai); return true; });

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

                        bool isHienPopupCanhBao = false;
                        if (isThemMoiXuLy)
                        {
                            #region Khuôn mặt cảnh báo

                            if (ketQuaKhuonMat.IsDoiChieuOK)
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    if (configs.isHienKemAnhDangKy)
                                    {

                                        ucFaceTCB ucKhuonMatCanhBao = new ucFaceTCB();

                                        ucKhuonMatCanhBao.ObjectKM = ketQuaKhuonMat;
                                        ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;

                                        //faceControl_MaDuyNhat = ucKhuonMatCanhBao.MaUID;
                                        flpDSTrungKhop.Controls.Add(ucKhuonMatCanhBao);
                                        flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(ucKhuonMatCanhBao, 0));

                                        if (flpDSTrungKhop.Controls.Count >= configs.soKMCanhBaoHienThi + 1)
                                        {
                                            GoTheCanhBao(flpDSTrungKhop.Controls[flpDSTrungKhop.Controls.Count - 1]);
                                        }
                                    }
                                    else
                                    {

                                        ucFaceTCB_CXD ucKmCanhBao = new ucFaceTCB_CXD();
                                        ucKmCanhBao.ObjectKM = ketQuaKhuonMat;
                                        ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                        //faceControl_MaDuyNhat = ucKmCanhBao.MaUID;
                                        flpDSTrungKhop.Controls.Add(ucKmCanhBao);
                                        flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(ucKmCanhBao, 0));

                                        if (flpDSTrungKhop.Controls.Count >= configs.soKMCanhBaoHienThi + 1)
                                        {
                                            GoTheCanhBao(flpDSTrungKhop.Controls[flpDSTrungKhop.Controls.Count - 1]);
                                        }
                                    }

                                    isHienPopupCanhBao = true;
                                });
                            }
                            #endregion

                            #region Khuôn mặt liên tục
                            else
                            {
                                //double deltaTime = (DateTime.UtcNow - lastTimeThemMoiNguoiLa).TotalMilliseconds;
                                //if (deltaTime > 300)
                                {
                                    lastTimeThemMoiNguoiLa = DateTime.UtcNow;
                                    if (isHienThiAnh)
                                    {
                                        this.Invoke((MethodInvoker)delegate
                                        {
                                            ucFaceTCB_CXD ucKhuonMatLienTuc = new ucFaceTCB_CXD();
                                            ucKhuonMatLienTuc.ObjectKM = ketQuaKhuonMat;
                                            ketQuaKhuonMat.MaUID = ucKhuonMatLienTuc.MaUID;

                                            //faceControl_MaDuyNhat = ucKhuonMatLienTuc.MaUID;
                                            flpDSKhuonMat.Controls.Add(ucKhuonMatLienTuc);
                                            flpDSKhuonMat.SafeInvoke(d => d.Controls.SetChildIndex(ucKhuonMatLienTuc, 0));

                                            if (flpDSKhuonMat.Controls.Count >= configs.soKMXuLyHienThi + 1)
                                            {
                                                GoTheCanhBao(flpDSKhuonMat.Controls[flpDSKhuonMat.Controls.Count - 1]);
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
                                }
                            }
                            #endregion
                        }

                        ketQuaKhuonMat.IsThemMoiXuLy = isThemMoiXuLy;
                        GuiMQTTEventKM(ketQuaKhuonMat);
                        Thread.Sleep(1);
                        if (MainForm.configs.isKichHienThongTinBS)
                            break;
                        //Task.Run(() => SendFaceEventToViewPro(ketQuaKhuonMat));

                        if (isHienPopupCanhBao)
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                if (configs.thoiGianHienCanhBaoPopup > 0 && configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                                {
                                    //if (this.WindowState != FormWindowState.Minimized)
                                    //{
                                    //    this.Show();
                                    //}
                                    Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                                }
                                //MessageBox.Show(configs.thoiGianHienCanhBaoPopup.ToString());
                                //if (configs.thoiGianHienCanhBaoPopup > 0 && configs.isGomNhomDoiChieuGiong) /*Hiển thị popup cảnh báo*/
                                if (configs.thoiGianHienCanhBaoPopup > 0 && configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                                {
                                    ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                                    frm.ObjectKM = ketQuaKhuonMat;
                                    frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                                    frm.ShowDialog(this);
                                }
                            });
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("NhanDangKhuonMatComplete: " + ex.ToString());
                Configuration.logger.Error("NhanDangKhuonMatComplete: " + ex.ToString());
            }
        }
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
        private ThongTinAnNinh frmThongTinAnNinh;
        private void HienThiCanhBaoLenGiaoDien(KetQuaObjectAI ketQuaDamDongVungCam, string sound)
        {
            // Gửi sự kiện sang BTLTĐ (báo cáo cập nhật) trước và KHÔNG phụ thuộc việc có hiện ảnh/popup trên màn hình này:
            // trước đây lệnh này nằm sau popup ShowDialog và trong điều kiện isHienThiAnh nên tắt "Hiển thị ảnh" là BTLTĐ mất sự kiện.
            GuiMQTTEventAN(ketQuaDamDongVungCam);
            try
            {
                if (isHienThiAnh && !configs.isKichHienThongTinBS)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        panelAnNinh ucCanhBaoAnNinh = new panelAnNinh();
                        ucCanhBaoAnNinh.ObjectAN = ketQuaDamDongVungCam;

                        ThemTheLenDau(flpDSDamDongVungCam, ucCanhBaoAnNinh, configs.soKMXuLyHienThi);
                        if (configs.thoiGianHienCanhBaoPopup > 0 && configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                        {
                            if (this.WindowState != FormWindowState.Minimized)
                            {
                                this.Show();
                            }
                            Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\" + sound));
                        }
                        if (configs.thoiGianHienCanhBaoPopup > 0 && configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                        {
                            //ThongTinAnNinh frm = new ThongTinAnNinh();
                            //frm.ObjectAN = ketQuaDamDongVungCam;
                            //frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                            //frm.ShowDialog(this);
                            //Task.Run(() =>
                            //{
                                if (frmThongTinAnNinh == null || frmThongTinAnNinh.IsDisposed)
                                {
                                    // Nếu form chưa được tạo hoặc đã bị dispose, tạo form mới
                                    frmThongTinAnNinh = new ThongTinAnNinh
                                    {
                                        ObjectAN = ketQuaDamDongVungCam,
                                        CountDemNguoc = configs.thoiGianHienCanhBaoPopup
                                    };
                                    frmThongTinAnNinh.ShowDialog(this);
                                }
                                else
                                {
                                    // Nếu form đã tồn tại, chỉ cập nhật thông tin
                                    frmThongTinAnNinh.ObjectAN = ketQuaDamDongVungCam;
                                    frmThongTinAnNinh.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                                    frmThongTinAnNinh.BringToFront(); // Đưa form ra trước nếu đang bị che
                                }
                            //});
                        }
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
        private ThongTinBienSo frmThongTinBienSo;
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

                            if (kqBienSo.IsDoiChieuOK || (!kqBienSo.IsDungDinhDangBS && configs.isCanhBaoFormat))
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

                                Bitmap anhThe = panelBienSo.NapAnhThuNho(kqBienSo);

                                this.Invoke((MethodInvoker)delegate
                                {
                                    if (configs.thoiGianHienCanhBaoPopup > 0 && configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                                    {
                                        if (this.WindowState != FormWindowState.Minimized)
                                        {
                                            this.Show();
                                        }
                                        Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                                    }

                                    if (configs.thoiGianHienCanhBaoPopup > 0 && configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                                    {
                                        //ThongTinBienSo frm = new ThongTinBienSo();
                                        //frm.ObjectBS = kqBienSo;
                                        //frm.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                                        //frm.ShowDialog(this);
                                        // Popup phải tạo/hiển thị trên luồng giao diện (tránh lỗi cross-thread).
                                        // Dùng BeginInvoke để ShowDialog (modal) không chặn luồng xử lý biển số.
                                        this.BeginInvoke((MethodInvoker)delegate
                                        {
                                            try
                                            {
                                                if (frmThongTinBienSo == null || frmThongTinBienSo.IsDisposed)
                                                {
                                                    // Nếu form chưa được tạo hoặc đã bị dispose, tạo form mới
                                                    frmThongTinBienSo = new ThongTinBienSo
                                                    {
                                                        ObjectBS = kqBienSo,
                                                        CountDemNguoc = configs.thoiGianHienCanhBaoPopup
                                                    };
                                                    frmThongTinBienSo.ShowDialog(this);
                                                }
                                                else
                                                {
                                                    // Nếu form đã tồn tại, chỉ cập nhật thông tin
                                                    frmThongTinBienSo.ObjectBS = kqBienSo;
                                                    frmThongTinBienSo.CountDemNguoc = configs.thoiGianHienCanhBaoPopup;
                                                    frmThongTinBienSo.BringToFront(); // Đưa form ra trước nếu đang bị che
                                                }
                                            }
                                            catch (Exception exPopup)
                                            {
                                                Configuration.logger.Error("Popup biển số error: " + exPopup.ToString());
                                            }
                                        });
                                    }

                                    panelBienSo ucBienSoXeCanhBao = new panelBienSo();
                                    ucBienSoXeCanhBao.GanDuLieu(kqBienSo, anhThe);

                                    ThemTheLenDau(flpDSTrungKhop, ucBienSoXeCanhBao, configs.soKMCanhBaoHienThi);
                                });
                                GuiMQTTEventBS(kqBienSo);
                            }
                            else if (kqBienSo.IsDungDinhDangBS)
                            {
                                Bitmap anhThe = panelBienSo.NapAnhThuNho(kqBienSo);
                                this.Invoke((MethodInvoker)delegate
                                {
                                    //hiển thị panel danh sách khuôn mặt
                                    panelBienSo ucBienSoLienTuc = new panelBienSo();
                                    ucBienSoLienTuc.GanDuLieu(kqBienSo, anhThe);

                                    ThemTheLenDau(flpDSBienSo, ucBienSoLienTuc, configs.soKMXuLyHienThi);
                                });
                                GuiMQTTEventBS(kqBienSo);
                            }
                            

                            // gửi về viewpro

                            if (isGuiViewPro)
                                hangGuiViewPro.Them(() => SendANPREventToViewPro(kqBienSo));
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
        // Cờ gửi biển số sang View100 ở địa chỉ trên. Đang tắt, đổi thành true nếu cần gửi
        private readonly bool isGuiViewPro = false;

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
        private readonly HangGuiNen hangGuiViewPro = new HangGuiNen("GuiViewPro", 2, 500);

        // Trả về false khi không liên lạc được máy chủ
        private bool SendANPREventToViewPro(object obj)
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
                client.Timeout = 5000;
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

                if (response.ResponseStatus != RestSharp.ResponseStatus.Completed)
                {
                    Configuration.logger.Warning("Không gửi được biển số sang " + reportServerIP + ":" + reportServerPort + ": " + response.ErrorMessage);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                configs.LogError(ex);
                return false;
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
                    mqtt_publisher.Publish("STM_AnNinh/BienSo", JsonConvert.SerializeObject(kqObjectAI));

                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
            #endregion
        }

        private void GuiMQTTImage(Bitmap bmp)
        {
            #region Đẩy sự kiện về MQTTServer
            if (configs.thongTinMQTTServer.isSuDungMQTT & bmp != null)
            {
                try
                {
                    Image image = bmp;
                    string base64String = "";
                    using (MemoryStream m = new MemoryStream())
                    {
                        image.Save(m, ImageFormat.Jpeg);
                        byte[] imageBytes = m.ToArray();

                        // Convert byte[] to Base64 String
                        base64String = Convert.ToBase64String(imageBytes);
                    }
                    mqtt_publisher.Publish("STM_AnNinh/Cam", base64String);

                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
            #endregion
        }

        private void GuiMQTTEventKM(KetQuaObjectAI kqObjectAI)
        {
            #region Đẩy sự kiện về MQTTServer
            if (configs.thongTinMQTTServer.isSuDungMQTT)
            {
                try
                {
                    mqtt_publisher.Publish("STM_AnNinh/KhuonMat", JsonConvert.SerializeObject(kqObjectAI));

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
                    mqtt_publisher.Publish("STM_AnNinh/AnNinh", JsonConvert.SerializeObject(kqObjectAI));

                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
            #endregion
        }
        #region io device
        // start io device
        private void StartIODevice(int index)
        {
            try
            {
                if (configs.ioDevices[index].Enable)
                {
                    configs.ioDevices[index].NewStateEvent += ioDevice_NewStateEvent;
                    configs.ioDevices[index].Start();

                    configs.ioDevices[index].SetOutputState(0, 0);
                    configs.ioDevices[index].SetOutputState(1, 0);
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        // io device event
        private void ioDevice_NewStateEvent(object sender, SilverSea.IODevice.NewStateEventArgs e)
        {
            try
            {
                if (e.DOState != null && e.DOState.Length > 0)
                {
                    IODeviceSource curentIO = (IODeviceSource)sender;
                    if (curentIO != null)
                    {
                        if (e.DOState[0])
                        {
                            Configuration.logger.Information(curentIO.Description + ": mo cua A");
                        }
                        if (e.DOState[1])
                        {
                            Configuration.logger.Information(curentIO.Description + ": mo cua B");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void timerAdam_Tick(object sender, EventArgs e)
        {
            try
            {
                if (configs.isKhoaAdamKhiKhongCoSuKien)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (configs.ioDevices[i].Enable)
                        {
                            //if (configs.thoiGianPhatHienCoKM[i].AddSeconds(30) < DateTime.Now && configs.ioDevices[configs.IODieuKhienCuas[i]].IsConnected)
                            //{
                            //    //ra lenh khoa Adam (khong tac dong toi cua)
                            //    configs.ioDevices[configs.IODieuKhienCuas[i]].SetOutputState(configs.OutPutDieuKhienCuas[i], 0);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        // stop io device
        private void StopIODevice(int index)
        {
            try
            {
                configs.ioDevices[index].SetOutputState(0, 0);
                configs.ioDevices[index].SetOutputState(1, 0);
                //configs.ioDevices[index].SetOutputState(2, 0);
                //configs.ioDevices[index].SetOutputState(3, 0);
                //configs.ioDevices[index].SetOutputState(4, 0);
                //configs.ioDevices[index].SetOutputState(5, 0);

                configs.ioDevices[index].SignalToStop();
                configs.ioDevices[index].NewStateEvent -= ioDevice_NewStateEvent;
                //configs.ioDevices[index].NewVehicleCountEvent -= ioDevice_NewVehicleCountEvent;
                //configs.ioDevices[index].NewErrorEvent -= ioDevice_NewErrorEvent;
                configs.ioDevices[index].Stop();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion


        #region main form closing
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                StaticPool.prepareToRestartOrShutdown = true;

                // đóng thật (e != null): ẩn cửa sổ ngay, việc ngắt camera chạy tiếp phía sau.
                // timerStatus gọi hàm này với e = null mà không đóng form nên không được ẩn
                if (e != null)
                {
                    Program.BaoDangThoat();
                    this.Hide();
                }

                if (!StaticPool.isRestartAppByError)
                {
                    //if (isKhoiDongLaiMayLuc0Gio || MessageBox.Show(StaticPool.language == "vi-VN" ? "Bạn có thực sự muốn đóng chương trình ?" : "Do you want to exit ?", StaticPool.language == "vi-VN" ? "Thông báo" : "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        StaticPool.prepareToRestartOrShutdown = true;
                        // stop update status
                        timerStatus.Stop();
                        if (notifyService != null) notifyService.Stop();
                        backgroundWorkerReloadDatabase.CancelAsync();


                        StopMqttClient();

                        // stop all lane
                        StopCamera();

                        //aiFaceServer.Stop();
                        //aiBienSoServer.Stop();
                        //aiHeadServer.Stop();
                        //aiVuKhiServer.Stop();
                        //aiPoseServer.Stop();
                        //aiFaceEmotionServer.Stop();
                        //aiDanhNhauServer.Stop();

                        // Ngắt kết nối đến CSDL
                        configs.CloseDatabaseConnection();

                        TuDongXoaDuLieuWorker.CancelAsync();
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
                    // stop all lane
                    StopCamera();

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
            MoThietLapHeThong();
        }

        // Camera vẫn chạy khi mở form cấu hình; form chỉ yêu cầu ngắt khi người dùng bắt đầu chỉnh sửa,
        // và chỉ khi đã ngắt thì mới khởi động lại sau khi đóng form
        private void MoThietLapHeThong()
        {
            bool daDungCamera = false;
            StopMqttClient();

            try
            {
                using (frmSystemConfiguration frm = new frmSystemConfiguration())
                {
                    frm.YeuCauDungCamera = delegate
                    {
                        if (daDungCamera) return;
                        daDungCamera = true;
                        StopCamera();
                    };
                    frm.SuaMotCamera = SuaMotCamera;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                // lỗi khi mở form cấu hình: ghi log và báo để không bị "bấm không thấy gì"
                Configuration.logger.Error("Mở form cấu hình hệ thống lỗi: " + ex.ToString());
                MessageBox.Show("Không mở được form cấu hình hệ thống:\r\n" + ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (daDungCamera)
                    StartCamera();
                StartMqttClient();
                if (daDungCamera)
                    BaoLoiCameraKhoiDong();
            }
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
        // Hiện/ẩn chức năng theo quyền (đã đăng nhập thì cho bấm được, không có quyền thì ẩn hẳn)
        static void ShowIf(Control c, bool visible) { c.Enabled = true; c.Visible = visible; }
        static void ShowIf(ToolStripItem c, bool visible) { c.Enabled = true; c.Visible = visible; }

        static readonly System.Reflection.MethodInfo getControlState = typeof(Control).GetMethod("GetState",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, new[] { typeof(int) }, null);

        // Control.Visible của nút con trả về false khi panel cha đang ẩn, nên đọc cờ hiển thị của riêng nút (STATE_VISIBLE = 2)
        static bool OwnVisible(Control c)
        {
            try { return (bool)getControlState.Invoke(c, new object[] { 2 }); }
            catch { return c.Visible; }
        }

        // Panel menu con có chiều cao cố định: co lại theo số mục đang hiển thị để không chừa khoảng trống
        static void FitSubMenu(Panel panel)
        {
            int h = 0;
            foreach (Control c in panel.Controls)
                if (OwnVisible(c)) h += c.Height;
            panel.Height = h;
        }
        private void Login(User user)
        {
            if (user != null)
            {

                // Chức năng không có quyền thì ẩn hẳn (không chỉ làm mờ). Menu theo tính năng
                // (khuôn mặt / biển số) vẫn ẩn nếu tính năng đó đang tắt trong cấu hình.
                bool um = user.Has("user.manage"), sm = user.Has("system.manage"), cam = user.Has("camera.manage"), emp = user.Has("employee.view");
                bool km = StaticPool.isCoKhuonMat, bs = StaticPool.isCoBienSo;

                // He thong
                icbHeThong.Enabled = true;
                ShowIf(icbHT_QuantriNguoiDung, um);
                icbHT_DoiMatKhau.Enabled = true;
                ShowIf(icbCamSetting, cam);
                ShowIf(icbHT_TuyChon, sm);

                // Du lieu
                ShowIf(icbDuLieu, emp);
                ShowIf(icbDL_DuLieuHeThong, false); // ẩn: chỉ chứa danh sách Địa điểm
                ShowIf(icbDL_DSDiemGS, emp);
                ShowIf(icbDL_DSKhuonMatCB, emp && km);
                ShowIf(icbDL_DSBienSoCB, emp && bs);

                FitSubMenu(panelSubMenuHeThong);
                FitSubMenu(panelSubMenuDuLieu);

                // Dang nhap & Dang xuat
                icbDangNhap.Enabled = false;
                icbDangXuat.Enabled = true;


                // He thong
                ShowIf(miOperator, um);
                ShowIf(miConfiguration, cam);
                ShowIf(miOption, sm);
                miChangePassword.Enabled = true;
                miLogin.Enabled = false;
                miLogout.Enabled = true;

                // Du lieu
                ShowIf(msData, emp);

                // Bao cao
                if (!user.Has("event_report.view") && !user.Has("thumbnail_report.view") && !user.Has("log_report.view"))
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
                //load lại lịch mở cửa
                configs.LoadLichMoCuas();

                configs.UpdateCapNhapThongTin();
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
                string khaiThac = TimPhanMemKhaiThac();
                if (khaiThac == null)
                {
                    MessageBox.Show("Máy này chưa cài phần mềm Khai Thác (CMS-AIS Khai Thac).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // Khai Thác đọc một số file theo thư mục làm việc nên phải đặt WorkingDirectory
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(khaiThac) { WorkingDirectory = Path.GetDirectoryName(khaiThac) });
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                MessageBox.Show(ex.Message);
            }
        }

        private static string TimPhanMemKhaiThac()
        {
            const string tenFile = "CMS-AIS_Client.exe";
            // thư mục cài mà bộ cài Khai Thác ghi vào registry (AppId trong CMS-AIS_Client.iss)
            const string khoaGoCai = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{B3A94D72-8E15-4F6A-A0C9-71D2E5B83F40}_is1";
            List<string> thuMuc = new List<string>();
            using (var hklm = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry64))
            using (var khoa = hklm.OpenSubKey(khoaGoCai))
            {
                string noiCai = khoa == null ? null : khoa.GetValue("InstallLocation") as string;
                if (!string.IsNullOrEmpty(noiCai))
                    thuMuc.Add(noiCai);
            }
            // bản chép tay: đặt trong BaoCao\ hoặc cạnh thư mục của phần mềm này
            thuMuc.Add(Path.Combine(Application.StartupPath, "BaoCao"));
            thuMuc.Add(Path.Combine(Application.StartupPath, @"..\CMS-AIS_KhaiThac"));
            return thuMuc.Select(t => Path.GetFullPath(Path.Combine(t, tenFile))).FirstOrDefault(File.Exists);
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
                //notifyIcon1.Visible = false;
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
        private DateTime lastTimeCheckAIServer = DateTime.UtcNow;
        int count_HienThongTin = 0;
        int count_HienDanhSachKhuonMat = 0;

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
                                    ucFaceTCB faceKMControl = controlKM as ucFaceTCB; // danh sách còn chứa thẻ biển số
                                    //MessageBox.Show(faceKMControl.MaDuyNhat + "  " + configs.MaDuyNhat_DongCanhBao);
                                    if (faceKMControl != null && faceKMControl.MaUID == configs.MaDuyNhat_DongCanhBao)
                                    {
                                        GoTheCanhBao(controlKM);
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
                                    ucFaceTCB faceKMControl = controlKM as ucFaceTCB; // danh sách còn chứa thẻ biển số
                                    //MessageBox.Show(faceKMControl.MaDuyNhat + "  " + configs.MaDuyNhat_DongCanhBao);
                                    if (faceKMControl != null && faceKMControl.ObjectKM.IdEvent == configs.IDEvent_DongCanhBao)
                                    {
                                        GoTheCanhBao(controlKM);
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

                    if (configs.thoigianTamHoanXuLy > DateTime.Now)
                    {
                        // stop all lane
                        StopCamera();
                        configs.thoigianTamHoanXuLy = DateTime.Now.AddMinutes(-1);
                        Thread.Sleep(5000);
                        StartCamera();
                    }

                    #region isResetThongTin || isResetThongTinCamera
                    if (isResetThongTin || isResetThongTinCamera)
                    {
                        #region stop cac timer
                        // stop update status
                        timerStatus.Stop();

                        //if (isResetThongTinCamera)
                        //{
                        //    // stop all lane
                        //    StopCamera();
                        //}
                        #endregion

                        #region load lai thong tin va chay lại phan mem tu dau
                        // start timer for update status
                        timerStatus.Start();
                        // start timer for synchronize datetime
                        ServerTime.Start();
                        configs.LayThongTinKhaiBao();
                        configs.LoadAppSettingFile();
                        configs.LoadCameraConfigFile();

                        //if (isResetThongTinCamera)
                        //{
                        //    StartCamera();
                        //}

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
                        isResetThongTinCamera = false;
                    }
                    #endregion

                    #region check ai server status
                    //if (DateTime.UtcNow.Subtract(lastTimeCheckAIServer).TotalSeconds > 120.0)
                    //{
                    //    lastTimeCheckAIServer = DateTime.UtcNow;

                    //    if (configs.isCoKM && !(await aiFaceServer.IsRunning()))
                    //    {   
                    //        tsFaceServer.ForeColor = Color.Red;
                    //    }
                    //    else
                    //    {
                    //        tsFaceServer.ForeColor = Color.Green;
                    //    }

                    //    if (configs.isCoBS && !(await aiBienSoServer.IsRunning()))
                    //    {
                    //        tsANPRServer.ForeColor = Color.Red;
                    //    }
                    //    else
                    //    {
                    //        tsANPRServer.ForeColor = Color.Green;
                    //    }

                    //    if (configs.isCoDD && !(await aiHeadServer.IsRunning()))
                    //    {
                    //        tsHeadServer.ForeColor = Color.Red;
                    //    }
                    //    else
                    //    {
                    //        tsHeadServer.ForeColor = Color.Green;
                    //    }

                    //    //if (!IsRunningkNodeJS())
                    //    //{
                    //    //    tsNodeServer.ForeColor = Color.Red;
                    //    //    callVBScipt(Application.StartupPath + @"\STM_AnNinh_NodeJS", "launchquie.vbs");
                    //    //}
                    //    //else
                    //    //{
                    //    //    tsNodeServer.ForeColor = Color.Green;
                    //    //}
                    //}
                    #endregion


                    //tsANPRServer.Text = "ANPR server: " + numOfANPRTask;
                    //tsFaceServer.Text = "Face server: " + numOfFaceTask;
                    //tsHeadServer.Text = "Human server: " + numOfHeadTask;
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        //public bool IsRunningkNodeJS()
        //{
        //    bool ret = false;

        //    try
        //    {
        //        string requestUrl = "http://" + imageServerIP + ":" + 5000;
        //        var client = new RestSharp.RestClient(requestUrl);
        //        client.Timeout = 5000;
        //        var request = new RestSharp.RestRequest
        //        {
        //            Resource = "/",
        //            Method = RestSharp.Method.GET
        //        };

        //        var response = client.Execute(request);
        //        if (response.StatusCode == System.Net.HttpStatusCode.OK)
        //        {
        //            if (!string.IsNullOrEmpty(response.Content))
        //                ret = response.Content == "STM_AnNinh !!!!";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MainForm.configs.LogError(ex);
        //    }

        //    return ret;
        //}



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
        DateTime thoiGianAutoUpdate = configs.GetDateTimeFromServer();
        DateTime thoiGianAutoUpdateCamera = configs.GetDateTimeFromServer();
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
                    DataTable dt = configs.Try(() => configs.Repo.Options.GetUpdateTimes(), (DataTable)null);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dtr = dt.Rows[0];
                        DateTime thoiGianUpdate = Convert.ToDateTime(dtr["updated_at"].ToString());
                        DateTime thoiGianUpdateCamera = Convert.ToDateTime(dtr["camera_updated_at"].ToString());

                        if (thoiGianAutoUpdate != thoiGianUpdate)
                        {
                            if (thoiGianUpdate >= configs.GetDateTimeFromServer().AddMinutes(-1))
                            {
                                Configuration.logger.Information("Cap nhat thong tin " + Application.ProductName + " " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                ////update
                                //configs.LayThongTinKhaiBao();
                                thoiGianAutoUpdate = thoiGianUpdate;
                                isResetThongTin = true;
                            }
                        }

                        if (thoiGianAutoUpdateCamera != thoiGianUpdateCamera)
                        {
                            if (thoiGianUpdateCamera >= configs.GetDateTimeFromServer().AddMinutes(-1))
                            {
                                Configuration.logger.Information("Cap nhat thong tin CAM " + Application.ProductName + " " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                ////update
                                //configs.LayThongTinKhaiBao();
                                thoiGianAutoUpdateCamera = thoiGianUpdateCamera;
                                isResetThongTinCamera = true;
                            }
                        }

                    }

                    trangthaiES_Server = MainForm.configs.GetStatus_Elasticsearch_service();
                    if (trangthaiES_Server != "Running")
                    {
                        await MainForm.configs.Start_Elasticsearch_service_asynAsync();
                        trangthaiES_Server = MainForm.configs.GetStatus_Elasticsearch_service();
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
                                if (control is ucFaceTCB)
                                {
                                    if (((ucFaceTCB)control).ObjectKM.IdEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        GoTheCanhBao(control);
                                        break;
                                    }
                                }
                            }
                        }
                        else if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMat")
                        {
                            foreach (Control control in flpDSKhuonMat.Controls)
                            {
                                if (control is ucFaceTCB_CXD)
                                {
                                    if (((ucFaceTCB_CXD)control).ObjectKM.IdEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent)
                                    {
                                        GoTheCanhBao(control);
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
                    for (int i = 0; i < 10; i++)
                    {
                        if (configs.cameras[i].Enable)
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

        private void timerLiveView_Tick(object sender, EventArgs e)
        {
            //Bitmap temp = ucCameras[0].CurrentCamera.GetCurrentVideoFrame();

            //using (Bitmap bitmap = new Bitmap(this.Width-20, this.Height-40))
            //{
            //    using (Graphics gb = Graphics.FromImage(bitmap))
            //    using (Graphics gc = Graphics.FromHwnd(this.Handle))
            //    {

            //        IntPtr hdcDest = IntPtr.Zero;
            //        IntPtr hdcSrc = IntPtr.Zero;

            //        try
            //        {
            //            hdcDest = gb.GetHdc();
            //            hdcSrc = gc.GetHdc();

            //            BitBlt(hdcDest, 0, 0, this.Width, this.Height, hdcSrc, 0, 0, SRC_COPY);
            //        }
            //        finally
            //        {
            //            if (hdcDest != IntPtr.Zero) gb.ReleaseHdc(hdcDest);
            //            if (hdcSrc != IntPtr.Zero) gc.ReleaseHdc(hdcSrc);
            //        }
            //    }

            //    GuiMQTTImage(bitmap);
            //}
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

        }

        private void icbCamSetting_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            MoThietLapHeThong();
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
                //load lại lịch mở cửa
                configs.LoadLichMoCuas();

                configs.UpdateCapNhapThongTin();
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
                configs.UpdateCapNhapThongTin();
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
                configs.UpdateCapNhapThongTin();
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
    }
}
