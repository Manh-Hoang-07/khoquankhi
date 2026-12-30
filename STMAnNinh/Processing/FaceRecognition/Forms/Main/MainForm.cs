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
using System.Threading.Tasks;
using System.Linq;
using System.Drawing.Imaging;
using System.Threading;
using SilverSea.Video.Tools;
using VexTile.ClipperLib;
using System.Timers;
using Serilog.Core;
using System.ServiceProcess;
using System.Runtime.InteropServices;
using CefSharp.DevTools.SystemInfo;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.Core;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Integration.Vms;
using STM_AnNinh.Integration.Notify;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Employees;
using STM_AnNinh.Forms.Records.Sites;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Maintenance;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Integration.Elastic;

#endregion

namespace STM_AnNinh.Forms.Main
{
    public partial class MainForm : Form
    {
        #region variable
        // worker to reconnect sql server
        private int databaseReconnectIndex = 0;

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
            InitializeHeaderActions();
            BatChongNhay();
            KhoiTaoEventForm();

            leftBoderBtn = new Panel();
            leftBoderBtn.Size = new System.Drawing.Size(3, icbHeThong.Height);
            panelMenu.Controls.Add(leftBoderBtn);
            // UpdateReportMenuText() chạy trong MainForm_Load sau khối gán Tag theo ngôn ngữ,
            // vì chạy ở constructor thì ngôn ngữ chưa được đọc xong.
            hideSubMenu();

            AppLog.Add(LogType.Info, LogModule.UI, "########################################################################################");
            AppLog.Add(LogType.Info, LogModule.UI, "Start Application");

            #region load config
            AppState.configs.LayThongTinKhaiBao();
            // lấy địa chỉ IP máy này
            AppState.configs.GetIPAddress();

            // lay thoi gian may chu
            AppState.configs.ServerTimeNow = DateTime.Now;
            #endregion

            if (AppState.configs.oemInfo == "PMH")
            {
                /*Thiết lập ẩn các menu không cần thiết*/
                this.msReport.Visible = false;
            }
            if (AppState.configs.oemInfo == "MOBIFONE")
            {
                /*Thiết lập ẩn các menu không cần thiết*/
                this.msReport.Visible = false;
            }

            // Thanh menu + tiêu đề cửa sổ chính luôn là tên viết tắt; tên đầy đủ theo bản chỉ ở About (StaticPool.SystemDescription).
            this.labelWelcome.Text = "CMS-AIS";
            this.Text = "CMS-AIS";
        }

        private void InitializeHeaderActions()
        {
            chkHienThiAnh.Text = StaticPool.language == "en-US" ? "Show image" : "Hiển thị ảnh";
            chkHienThiAnh.TextAlign = ContentAlignment.MiddleLeft;
            panelTilebar.Resize += PanelTilebar_Resize;
            PositionHeaderActions();
            UpdateHeaderAccount(AccessManager.currentUser);
        }

        /// <summary>
        /// Layout Home theo mọi DPI/kích thước cửa sổ. Chỉ sửa cột của TableLayoutPanel (không đụng
        /// LayoutSettings trong .resx vì Designer không làm được việc này tại runtime):
        /// - Cột header dọc (KHUÔN MẶT/BIỂN SỐ/AN NINH/DANH SÁCH ĐĂNG KÝ) từ Absolute 70 → 96:
        ///   70px quá hẹp cho chữ 9.5–10pt Bold nên bị xuống dòng từng chữ, panel chỉ còn ~55px
        ///   trong ảnh 125%. 96px vừa "KHUÔN MẶT" và để tiêu đề không bị wrap.
        /// - Cột camera của tableLayoutPanelTong từ Percent 22,4% → Absolute 372 (đúng ClientSize
        ///   thiết kế của panel6): ở 125%/150% cột này trước đây bị ép còn ~300px, phần phải
        ///   Percent 100% vẫn giữ toàn bộ chiều rộng còn lại thay vì bị header Absolute ăn hết.
        /// - MinimumSize cho tableLayoutPanelTong: màn hẹp (125% đã ăn 1/4 diện tích) không co
        ///   dưới mức đọc được; cửa sổ nhỏ hơn thì hiện thanh cuộn thay vì nén layout.
        /// </summary>
        private void CauHinhLayoutHome()
        {
            if (tableLayoutPanelTong != null && tableLayoutPanelTong.ColumnStyles.Count > 0)
            {
                tableLayoutPanelTong.ColumnStyles[0] = new ColumnStyle(SizeType.Absolute, 372F);
                if (tableLayoutPanelTong.ColumnStyles.Count > 1)
                    tableLayoutPanelTong.ColumnStyles[1] = new ColumnStyle(SizeType.Percent, 100F);
                tableLayoutPanelTong.MinimumSize = new System.Drawing.Size(760, 480);
            }
            if (tableLayoutPanelDanhSach != null && tableLayoutPanelDanhSach.ColumnStyles.Count >= 6)
            {
                tableLayoutPanelDanhSach.ColumnStyles[0] = new ColumnStyle(SizeType.Absolute, 96F);
                tableLayoutPanelDanhSach.ColumnStyles[2] = new ColumnStyle(SizeType.Absolute, 96F);
                tableLayoutPanelDanhSach.ColumnStyles[4] = new ColumnStyle(SizeType.Absolute, 96F);
                // 3 cột danh sách chia đều phần còn lại; cột giữa trước đây Percent 33.34 bị tràn
                tableLayoutPanelDanhSach.ColumnStyles[1] = new ColumnStyle(SizeType.Percent, 33.33F);
                tableLayoutPanelDanhSach.ColumnStyles[3] = new ColumnStyle(SizeType.Percent, 33.33F);
                tableLayoutPanelDanhSach.ColumnStyles[5] = new ColumnStyle(SizeType.Percent, 33.34F);
            }
            if (tableLayoutPanel1 != null && tableLayoutPanel1.ColumnStyles.Count >= 2)
            {
                tableLayoutPanel1.ColumnStyles[0] = new ColumnStyle(SizeType.Absolute, 96F);
                tableLayoutPanel1.ColumnStyles[1] = new ColumnStyle(SizeType.Percent, 100F);
            }
        }

        private void PanelTilebar_Resize(object sender, EventArgs e) => PositionHeaderActions();

        private void PositionHeaderActions()
        {
            int width = panelTilebar.ClientSize.Width;
            chkHienThiAnh.Location = new Point(Math.Max(0, width - 250), 10);
            headerLanguageButton.Location = new Point(Math.Max(0, width - 166), 0);
        }

        private void HeaderAccountButton_Click(object sender, EventArgs e)
        {
            // chưa đăng nhập: vào thẳng màn đăng nhập; đã đăng nhập: nút chỉ hiển thị tên tài khoản
            if (AccessManager.currentUser == null) miLogin_Click(sender, e);
        }

        private void HeaderLanguageButton_Click(object sender, EventArgs e)
        {
            headerLanguageMenu.Show(headerLanguageButton,
                new Point(headerLanguageButton.Width, headerLanguageButton.Height), ToolStripDropDownDirection.BelowLeft);
        }

        private void headerVietnameseItem_Click(object sender, EventArgs e) => ChangeHeaderLanguage("vi");
        private void headerEnglishItem_Click(object sender, EventArgs e) => ChangeHeaderLanguage("en-US");

        private void ChangeHeaderLanguage(string language)
        {
            ApplyLanguageChange(language);
        }

        private void UpdateHeaderAccount(User user)
        {
            bool loggedIn = user != null;
            headerAccountButton.Text = "   " + (loggedIn ? (user.Name ?? "").ToUpper()
                : (StaticPool.language == "en-US" ? "LOG IN" : "ĐĂNG NHẬP"));
            icbDangXuat.Text = "   " + (StaticPool.language == "en-US" ? "LOG OUT" : "ĐĂNG XUẤT");
            icbDangXuat.Visible = loggedIn;
        }
        #endregion

        #region For customize form
        private int borderSize = 3;
        private System.Drawing.Size formSize;

        #region Menu form

        private IconButton currentBtn;
        private Panel leftBoderBtn;
        private Form currentChildForm;
        private bool menuHidden;
        private const int WM_SETREDRAW = 0x000B;

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        /// <summary>Nút ☰: ẩn hẳn / hiện lại toàn bộ menu trái; vùng nội dung giãn ra theo.</summary>
        private void CollapseMenu()
        {
            // không vẽ trong lúc đang đổi để các khối chuyển cùng một lúc
            // (chỉ khi cửa sổ đã hiện: bật lại WM_SETREDRAW trên cửa sổ chưa hiện sẽ làm nó hiện sớm)
            bool khoaVe = this.IsHandleCreated && IsWindowVisible(this.Handle);
            if (khoaVe) SendMessage(this.Handle, WM_SETREDRAW, 0, 0);

            SuspendLayout();
            try
            {
                menuHidden = !menuHidden;
                panelMenu.Visible = !menuHidden;
                // statusStrip1 neo theo form nên phải tự dời; các khối dock Top / Fill tự co giãn
                int doLech = menuHidden ? -panelMenu.Width : panelMenu.Width;
                statusStrip1.SetBounds(statusStrip1.Left + doLech, statusStrip1.Top, statusStrip1.Width - doLech, statusStrip1.Height);
            }
            finally
            {
                ResumeLayout(true);
                if (khoaVe)
                {
                    SendMessage(this.Handle, WM_SETREDRAW, 1, 0);
                    this.Refresh();
                }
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
                ActivityLog.RecordScreen(currentBtn.Tag.ToString());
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
            if (panelSubMenuBaoCao != null) panelSubMenuBaoCao.Visible = false;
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

        //    //panelTilebar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseDown);
        //    //panelTilebar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseMove);
        //    //panelTilebar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseUp);
        //    //_CloseButton.Click += new System.EventHandler(_CloseButton_Click);
        //    //_MaxButton.Click += new System.EventHandler(_MaxButton_Click);

        #endregion

        #region load main form        
        private NotifyService notifyService;

        // gửi sự kiện sang VMS (cấu hình: Tùy chọn > Chia sẻ dữ liệu VMS, hoặc menu Chia sẻ dữ liệu của phần mềm khai thác)
        private VmsShareService vmsShareService;

        /// <summary>Xếp sự kiện chờ gửi sang VMS; gọi trước hàng đợi giao diện vì hàng đợi đó bỏ bớt khi đầy.</summary>
        private void ChiaSeVms(KetQuaObjectAI suKien)
        {
            if (vmsShareService != null) vmsShareService.Enqueue(suKien);
        }

        private void ChiaSeVms(List<KetQuaObjectAI> suKiens)
        {
            if (vmsShareService != null) vmsShareService.Enqueue(suKiens);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CauHinhLayoutHome();
            try
            {
                vmsShareService = new VmsShareService(AppState.configs.db, STM_AnNinh.Core.Startup.DatabaseBootstrap.Current.MachineId.Value);
                vmsShareService.Start();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không khởi động được VmsShareService", ex);
            }

            // Luồng gửi cảnh báo Email/Zalo/SMS; chỉ máy được chọn trong tbl_notify_settings.sender_machine mới gửi
            try
            {
                notifyService = new NotifyService(AppState.configs.db);
                notifyService.Start();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không khởi động được NotifyService", ex);
            }

            if (StaticPool.language == "en-US")
            {
                icbTrangChu.Tag = "HOME";
                icbBaoCao.Tag = "REPORTS";
                icbHeThong.Tag = "SYSTEM";
                icbHT_QuantriNguoiDung.Tag = "Accounts";
                icbHT_Roles.Tag = "Roles";
                icbHT_DoiMatKhau.Tag = "Change Password";
                icbHT_TuyChon.Tag = "Option";
                icbHT_MayXuLy.Tag = "Processing machines";
                icbHT_KetNoiCSDL.Tag = "Database configuration";
                icbHT_Backup.Tag = "Backup & restore";
                icbCamSetting.Tag = "Configuration camera";
                icbDuLieu.Tag = "DATA";
                icbDL_DuLieuHeThong.Tag = "System data";
                icbDL_DSDiemGS.Tag = "Locations";
                icbDL_DSKhuonMatCB.Tag = "Register face";
                icbDL_DSBienSoCB.Tag = "Register vehicle";
                icbDL_NguoiNhanCB.Tag = "Alert recipients";
                miNguoiNhanCB.Text = "Alert recipients";
                icbTroGiup.Tag = "SUPPORT";
                icbTG_HDSD.Tag = "User manual";
                icbTG_GioiThieu.Tag = "About";
                icbBC_SuKien.Tag = "Event report";
                icbBC_Anh.Tag = "Image report";
                icbBC_ThongKe.Tag = "Statistics report";
            }
            else
            {
                icbTrangChu.Tag = "TRANG CHỦ";
                icbBaoCao.Tag = "BÁO CÁO";
                icbHeThong.Tag = "HỆ THỐNG";
                icbHT_QuantriNguoiDung.Tag = "Tài khoản";
                icbHT_Roles.Tag = "Vai trò";
                icbHT_DoiMatKhau.Tag = "Đổi mật khẩu";
                icbHT_TuyChon.Tag = "Tùy chọn";
                icbHT_MayXuLy.Tag = "Máy xử lý";
                icbHT_KetNoiCSDL.Tag = "Cấu hình kết nối";
                icbHT_Backup.Tag = "Sao lưu & phục hồi";
                icbCamSetting.Tag = "Thiết lập camera";
                icbDuLieu.Tag = "DỮ LIỆU";
                icbDL_DuLieuHeThong.Tag = "Dữ liệu hệ thống";
                icbDL_DSDiemGS.Tag = "Điểm giám sát";
                icbDL_DSKhuonMatCB.Tag = "Khuôn mặt cảnh báo";
                icbDL_DSBienSoCB.Tag = "Biển số cảnh báo";
                icbDL_NguoiNhanCB.Tag = "Người nhận cảnh báo";
                miNguoiNhanCB.Text = "Người nhận cảnh báo";
                icbTroGiup.Tag = "TRỢ GIÚP";
                icbTG_HDSD.Tag = "Hướng dẫn sử dụng";
                icbTG_GioiThieu.Tag = "Giới thiệu";
                icbBC_SuKien.Tag = "Báo cáo sự kiện";
                icbBC_Anh.Tag = "Báo cáo ảnh";
                icbBC_ThongKe.Tag = "Báo cáo thống kê";
            }

            // UpdateReportMenuText() gán lại Tag cho ba nút báo cáo + icbHT_NhatKy theo ngôn ngữ hiện tại,
            // phải chạy trước vòng lặp lấy Text từ Tag, nếu không các nút đó giữ chữ tiếng Việt của Designer.
            UpdateReportMenuText();

            // chữ của các nút menu trái lấy theo Tag (đã đổi theo ngôn ngữ ở trên)
            foreach (Panel khung in new[] { panelMenu, panelSubMenuHeThong, panelSubMenuDuLieu, panelSubMenuBaoCao, panelSubMenuTroGiup })
                foreach (Button nut in khung.Controls.OfType<Button>().Where(b => b.Tag != null))
                    nut.Text = "   " + nut.Tag;

            if (!StaticPool.showAbout)
            {
                SetMenuItemVisible(icbTG_GioiThieu, false);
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
            int chieuCaoMenuDuLieu = icbDL_DSDiemGS.Height;
            if (StaticPool.isCoKhuonMat) chieuCaoMenuDuLieu += icbDL_DSKhuonMatCB.Height;
            if (StaticPool.isCoBienSo) chieuCaoMenuDuLieu += icbDL_DSBienSoCB.Height;
            chieuCaoMenuDuLieu += icbDL_NguoiNhanCB.Height;
            panelSubMenuDuLieu.Height = chieuCaoMenuDuLieu;

            chkGomNhomGiong.Checked = AppState.configs.isGomNhomDoiChieuGiong;
            chkGomNhomKhac.Checked = AppState.configs.isGomNhomDoiChieuKhac;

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


            Environment.CurrentDirectory = Application.StartupPath;
            // notify icon

            // TITLE
            this.Text = "CMS-AIS - Version " + Application.ProductVersion + StaticPool.demoCode;

            // hiển thị tên công ty ở status bar
            if (AppState.configs.companyName != "")
            {
                tsStatus.Text = AppState.configs.companyName;
            }

            // cập nhật trạng thái CSDL
            tsMainDatabaseStatus.Text = "Database: " + Configuration.IPMayChu + "\\" + Configuration.databaseName;

            // start timer for update status
            timerStatus.Start();
            // start timer for synchronize datetime
            ServerTime.Start();

            AppState.configs.LoadAppSettingFile();
            // Chromium của bản đồ offline khởi động sẵn trong lúc người dùng đăng nhập
            Core.Maps.MapWarmup.Start(this);

            #region start AI server

            #endregion

            #region login
            Login(null);
            ActivityLog.RecordStart();
            #endregion

            if (!AppState.configs.isLockMaxMinProgram)
            {
            }

            AppState.configs.ptdt_a = (double)(AppState.configs.nguongScoreCaoNhat * 100 - AppState.configs.nguongScoreThapNhat * 100) / (100 - 50);
            AppState.configs.ptdt_b = AppState.configs.nguongScoreThapNhat * 100 - AppState.configs.ptdt_a * 50;
            AppState.configs.diemDoiChieuGH = (AppState.configs.nguongChonTrackbarDoiChieu * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;

            if (AppState.configs.nguongChonTrackbarDoiChieu2 > 0)
                AppState.configs.diemDoiChieuGH2 = (AppState.configs.nguongChonTrackbarDoiChieu2 * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;

            // gom nhóm
            chkGomNhomGiong.Checked = AppState.configs.isGomNhomDoiChieuGiong;
            chkGomNhomKhac.Checked = AppState.configs.isGomNhomDoiChieuKhac;

            // hàng đợi hiển thị sự kiện + đo độ trễ giao diện (phải chạy trước camera)
            StartRealtimeUiQueue();
            BatDoDungGiaoDien();

            // start lane
            StartCamera();

            // start MQTT
            StartMqttClient();

            Task.Run(() => ImageService.DeleteSnapshotTempFiles());
            DatLaiLayoutGiaoDien();
            Task.Run(() => DataMaintenance.Run());
            STM_AnNinh.Core.Backup.BackupScheduler.Start();

            if (!TuDongXoaDuLieuWorker.IsBusy)
            {
                lastTimeRecycleImageFolder = DateTime.UtcNow;
                TuDongXoaDuLieuWorker.RunWorkerAsync();
            }

            // ES ở máy khác phải chờ mạng: hỏi ở luồng nền để không đứng giao diện
            tsTrangThaiES.Text = "ES " + trangthaiES_Server;
            Task.Run(() => ElasticWindowsService.GetElasticsearchStatus()).ContinueWith(task =>
            {
                if (IsDisposed || task.IsFaulted) return;
                trangthaiES_Server = task.Result;
                tsTrangThaiES.Text = "ES " + trangthaiES_Server;
            }, TaskScheduler.FromCurrentSynchronizationContext());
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
                // CauHinhLayoutHome đã đổi cột này sang Absolute 372; gán Width (giá trị %) lên
                // cột Absolute sẽ thành 26,43 pixel thay vì 26,43% nên phải trả về Percent trước.
                style11.SizeType = SizeType.Percent;
                //label camera
                style11.Width = (float)AppState.configs.rongPanelCamera;
                ColumnStyle style12 = styles1[1];
                style12.SizeType = SizeType.Percent;
                //label camera
                style12.Width = 100 - (float)AppState.configs.rongPanelCamera;

                //chia theo hàng (RowStyles vẫn là Percent từ resx nên gán Height theo % là đúng)
                TableLayoutRowStyleCollection styles2 = tableLayoutPanelTong.RowStyles;
                //hàng cảnh báo                
                RowStyle style21 = styles2[0];
                // hàng "Danh sách đăng ký" chỉ chứa khuôn mặt / biển số đăng ký trùng khớp: không có tính năng nào thì ẩn hàng (vd. bản khói cháy)
                double caoDoiTuong = (StaticPool.isCoKhuonMat || StaticPool.isCoBienSo) ? AppState.configs.caoPanelDoiTuong : 0;
                style21.Height = (float)caoDoiTuong;
                //hàng còn lại
                RowStyle style22 = styles2[1];
                style22.Height = 100 - (float)caoDoiTuong;

                //layout hiển thị ảnh liên tục
                TableLayoutColumnStyleCollection styles3 = tableLayoutPanelDanhSach.ColumnStyles;
                // tắt nhận dạng khuôn mặt -> ẩn cột "Chưa xác định", phần trống tự chia theo tỉ lệ cho các cột còn lại
                bool anCotKhuonMat = !StaticPool.isCoKhuonMat || AppState.configs.rongPanelKhuonMat == 0;
                if (anCotKhuonMat)
                {
                    //lable khuôn mặt
                    ColumnStyle style30 = styles3[0];
                    style30.Width = 0;
                }
                //panel khuon mat
                ColumnStyle style31 = styles3[1];
                style31.Width = anCotKhuonMat ? 0 : (float)AppState.configs.rongPanelKhuonMat;

                // tắt nhận dạng biển số (vd. bản khói cháy) -> ẩn cột "Biển số", phần trống chia cho các cột còn lại
                bool anCotBienSo = !StaticPool.isCoBienSo || AppState.configs.rongPanelBienSo == 0;
                double rongBienSo = anCotBienSo ? 0 : AppState.configs.rongPanelBienSo;
                if (anCotBienSo)
                {
                    //lable bienso
                    ColumnStyle style32 = styles3[2];
                    style32.Width = 0;
                }
                //panel bien so
                ColumnStyle style33 = styles3[3];
                style33.Width = (float)rongBienSo;

                if (rongBienSo + AppState.configs.rongPanelKhuonMat == 100)
                {
                    //lable damdong
                    ColumnStyle style34 = styles3[4];
                    style34.Width = 0;
                }
                //panel damdong
                ColumnStyle style35 = styles3[5];
                style35.Width = 100 - (float)rongBienSo - (float)AppState.configs.rongPanelKhuonMat;

                // tắt hết chức năng an ninh -> ẩn cột "An ninh", chia lại độ rộng cho khuôn mặt / biển số
                if (!StaticPool.isCoAnNinh)
                {
                    float kmW = anCotKhuonMat ? 0f : (float)AppState.configs.rongPanelKhuonMat, bsW = (float)rongBienSo, tong = kmW + bsW;
                    if (tong > 0)
                    {
                        styles3[1].Width = kmW * 100f / tong;
                        styles3[3].Width = bsW * 100f / tong;
                    }
                    styles3[4].Width = 0;
                    styles3[5].Width = 0;
                }

                // lưới video (số hàng x cột) dựng trong StartCamera / ApDungLuoiCameraNeuDoi (MainForm.LuoiCamera.cs)
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DatLaiLayoutGiaoDien", ex);
            }
        }
        #endregion

        #region main form closing
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                StaticPool.prepareToRestartOrShutdown = true;
                TatDoDungGiaoDien();
                StopRealtimeUiQueue();

                // đóng thật (e != null): ẩn cửa sổ ngay, việc ngắt camera chạy tiếp phía sau.
                // timerStatus gọi hàm này với e = null mà không đóng form nên không được ẩn
                if (e != null)
                {
                    Program.BaoDangThoat();
                    this.Hide();
                    ActivityLog.RecordStop(StaticPool.isRestartAppByError);
                }

                if (!StaticPool.isRestartAppByError)
                {
                    {
                        StaticPool.prepareToRestartOrShutdown = true;
                        // stop update status
                        timerStatus.Stop();
                        if (notifyService != null) notifyService.Stop();
                        if (vmsShareService != null) vmsShareService.Stop();
                        // tắt relay cảnh báo đang bật (giữ trạng thái nếu thoát giữa chừng)
                        try { STM_AnNinh.Integration.Notify.IoAlertRelayDriver.AllOff(); } catch { }
                        backgroundWorkerReloadDatabase.CancelAsync();

                        StopMqttClient();

                        // stop all lane
                        StopCamera();

                        TuDongXoaDuLieuWorker.CancelAsync();
                        AppState.recycleController.Stop();

                        // set current system setting 
                        SilverSea.Untilities.SystemUntils.SetCurrentSystemSetting();
                        AppLog.Add(LogType.Info, LogModule.UI, "Stop Application");
                    }
                }
                else
                {
                    StaticPool.prepareToRestartOrShutdown = true;
                    // stop update status
                    timerStatus.Stop();
                    backgroundWorkerReloadDatabase.CancelAsync();
                    // stop all lane
                    StopCamera();

                    // set current system setting 
                    SilverSea.Untilities.SystemUntils.SetCurrentSystemSetting();
                    AppLog.Add(LogType.Info, LogModule.UI, "Stop Application");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi khi đóng ứng dụng", ex);
            }
        }
        #endregion

        #region main form resize
        private void MainForm_Resize_old(object sender, EventArgs e)
        {
            AdjustForm();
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
            AppState.configs.isGomNhomDoiChieuGiong = chkGomNhomGiong.Checked;
        }

        private void chkGomNhomKhac_CheckedChanged(object sender, EventArgs e)
        {
            AppState.configs.isGomNhomDoiChieuKhac = chkGomNhomKhac.Checked;
        }


        private void danhSáchĐiểmGSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDanhSachDiemGS frm = new frmDanhSachDiemGS();

            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                MonitorPointService.LoadDiemGS();
            }
        }

        private void timerLiveView_Tick(object sender, EventArgs e)
        {
        }

        [DllImport("gdi32.dll", EntryPoint = "BitBlt")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool BitBlt(
            [In()] System.IntPtr hdc, int x, int y, int cx, int cy,
            [In()] System.IntPtr hdcSrc, int x1, int y1, uint rop);
        private const int SRC_COPY = 0xCC0020;
    }
}
