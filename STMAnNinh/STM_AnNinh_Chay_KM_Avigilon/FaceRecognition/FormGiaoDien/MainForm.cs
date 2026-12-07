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


    }
}
