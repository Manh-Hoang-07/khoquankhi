#region Using 
using System;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Linq;
using System.Data;
using System.Diagnostics;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;

using SilverSea.Untilities;
using SilverSea.Registration;
using SilverSea.Video.Tools;
using SilverSea.Sockets;
using Newtonsoft.Json;
using Nest;
using FontAwesome.Sharp;
using System.Threading;
using STM_KhaiThac_AnNinh.Controls;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Reports;
using STM_KhaiThac_AnNinh.Forms.Setup;
using STM_KhaiThac_AnNinh.Forms.Records;
using STM_KhaiThac_AnNinh.Forms.Admin;
using STM_KhaiThac_AnNinh.Forms.Analysis;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Forms.Vehicles;
using STM_KhaiThac_AnNinh.Models;
using STM_KhaiThac_AnNinh.Models.Users;

#endregion

namespace STM_KhaiThac_AnNinh.Forms.Main
{
    public partial class MainForm :Form
    {
        #region variable

        // worker to reconnect sql server
        private int databaseReconnectIndex = 0;
        public static Queue fileToDelete = new Queue();

        #endregion
        //Fields
        private int borderSize = 3;//border size
        private Size formSize; //Keep form size when it is minimized and restored.Since the form is resized because it takes into account the size of the title bar and borders.
        private IconButton currentBtn;
        private Panel leftBoderBtn;
        private Form currentChildForm;
        #region constructor
        public MainForm()
        {
            InitializeComponent();
            InitStatisticsMenu();

            leftBoderBtn = new Panel();
            leftBoderBtn.Size = new Size(3, icbTrangChu.Height);

            panelMenu.Controls.Add(leftBoderBtn);

            hideSubMenu();

            this.Padding = new Padding(borderSize);//Border size
            this.BackColor = StaticPool.SilverSeaColors.Color_MainFormBackground;//Border color
            
            panelTilebar.BackColor =  StaticPool.SilverSeaColors.Color_PanelTop;
            panelMenu.BackColor = StaticPool.SilverSeaColors.Color_PanelLeft;
            Configuration.logger.Information("########################################################################################");
            Configuration.logger.Information("Start Application");
            if (AppState.configs.oemInfo != "")
            {
                Configuration.logger.Information("OemInfo " + AppState.configs.oemInfo);
            }

            if (AppState.configs.localReport)
            {
                Configuration.logger.Information("Runing in Local Report mode ");
                lblRuningMode.Text = "Local Mode";
            }
            else
            {
                Configuration.logger.Information("Runing in Remote Report mode ");
                lblRuningMode.Text = "Remote Mode";
            }

            #region load config
            AppState.configs.LayThongTinKhaiBao();

            // lấy địa chỉ IP máy này
            AppState.configs.GetIPAddress();

            // lay thoi gian may chu
            AppState.configs.ServerTimeNow = AppState.configs.GetDateTimeFromServer();
            #endregion

            GiaoDienOemInfor();

        }
        #endregion
        private void ChuyenHetCacNutVeTrangThaiKhoa()
        {
            this.btnBaoCaoSuKienKhuonMat.Visible = false;
            this.btnBaoCaoAnhKhuonMat.Visible = false;
            this.btnBaoCaoDoiChieu.Visible = false;

            this.btnBaoCaoSuKienBienSo.Visible = false;
            this.btnBaoCaoAnhBienSo.Visible = false;

            this.btnBaoCaoSuKienAnNinh.Visible = false;
            this.btnBaoCaoAnhAnNinh.Visible = false;

            this.btnLiveMonitor.Visible = false;
            this.btnBaoCaoCapNhat.Visible = false;
            this.btnBaoCaoLog.Visible = false;
        }



        private void SetActiveButton(object sender)
        {




        }

        private void GiaoDienOemInfor()
        {
        }

        private void GoiGiaoDienWelcome()
        {



                icbHome_Click(this.icbTrangChu, null);




        }

        #region load main form

        panelKhuonMat1Anh[] faceInfoPanel_XuLy = new panelKhuonMat1Anh[] { 
                                                    new panelKhuonMat1Anh(), 
                                                    new panelKhuonMat1Anh(), 
                                                    new panelKhuonMat1Anh(), 
                                                    new panelKhuonMat1Anh(), 
                                                    new panelKhuonMat1Anh(), 
                                                    new panelKhuonMat1Anh(), 
                                                    new panelKhuonMat1Anh(),
                                                    new panelKhuonMat1Anh() 
                                                };

        private void MainForm_Load(object sender, EventArgs e)
        {
            //lblRuningMode
            formSize = this.ClientSize;
            if (this.WindowState == FormWindowState.Normal)
            {
                btnMaximize.Text = "1";
            }
            else
            {
                btnMaximize.Text = "2";
            }

            this.Text = StaticPool.SystemName + " - Version " + Application.ProductVersion + StaticPool.demoCode;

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

            #region login
            Login(null);
            tsLogin.Text = StaticPool.language != "en-US" ? "Đăng nhập hệ thống" : "Please login ";
            Stopwatch st2 = new Stopwatch();
            st2.Start();
            btnMaximize_Click(this.btnMaximize, null);


            icbDangNhap_Click(this.icbDangNhap, null);
            st2.Stop();
            Configuration.logger.Information("aa " + st2.ElapsedMilliseconds.ToString());

            #endregion

            Stopwatch st = new Stopwatch();
            st.Start();
            #region ket noi Elasticsearch Bien So
            string text = File.ReadAllText(Configuration.dbelasticsearch);
            List<NodeElastic> listNodeElastics = JsonConvert.DeserializeObject<List<NodeElastic>>(text);
            if (listNodeElastics.Count > 0)
            {
                listNodeElastics[0].keyES = AppState.configs.Decrypt(listNodeElastics[0].keyES);
                listNodeElastics[0].userES = AppState.configs.Decrypt(listNodeElastics[0].userES);
                listNodeElastics[0].passES = AppState.configs.Decrypt(listNodeElastics[0].passES);

                if (listNodeElastics[0].uriES.Contains("https"))
                {
                    var settings = new ConnectionSettings(new Uri(listNodeElastics[0].uriES))
                        .CertificateFingerprint(listNodeElastics[0].keyES)
                        .BasicAuthentication(listNodeElastics[0].userES, listNodeElastics[0].passES);

                    AppState.configs.clientES = new ElasticClient(settings);
                }
                else
                {
                    var settings = new ConnectionSettings(new Uri(listNodeElastics[0].uriES))
                        .BasicAuthentication(listNodeElastics[0].userES, listNodeElastics[0].passES);

                    AppState.configs.clientES = new ElasticClient(settings);
                }
            }
            #endregion
            st.Stop();
            Configuration.logger.Information("ES " + st.ElapsedMilliseconds.ToString());
            AppState.configs.StartMQTT_Subcriber();

            if (StaticPool.isCoKhuonMat)
            {
                icbKMSuKien.Visible = true;
                icbKMDoiChieu.Visible = true;
                icbKMAnh.Visible = true;
                icbDL_DSKhuonMatCB.Visible = true;
            }
            else
            {
                icbKMSuKien.Visible = false;
                icbKMDoiChieu.Visible = false;
                icbKMAnh.Visible = false;
                icbDL_DSKhuonMatCB.Visible = false;
            }

            if (StaticPool.isCoBienSo)
            {
                icbBSSuKien.Visible = true;
                icbBSAnh.Visible = true;
                icbDL_DSBienSoCB.Visible = true;
            }
            else
            {
                icbBSSuKien.Visible = false;
                icbBSAnh.Visible = false;
                icbDL_DSBienSoCB.Visible = false;
            }

            if (StaticPool.isCoAnNinh)
            {
                icbANSuKien.Visible = true;
                icbANAnh.Visible = true;
            }
            else
            {
                icbANSuKien.Visible = false;
                icbANAnh.Visible = false;
            }
        }
        #endregion

        #region main form closing
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!StaticPool.isRestartAppByError)
            {
                if (SilverSeaMessageBox.Show(
                    StaticPool.language != "en-US" ? "Bạn có thực sự muốn đóng chương trình ?" : "Do you want to exit ?", 
                    StaticPool.language != "en-US" ? "Thông báo" : "Confirm", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // stop update status
                    timerStatus.Stop();
                    backgroundWorkerReloadDatabase.CancelAsync();

                    AppState.configs.StopMQTT_Subcriber();
                    // Ngắt kết nối đến CSDL
                    AppState.configs.CloseDatabaseConnection();

                    // set current system setting 
                    SilverSea.Untilities.SystemUntils.SetCurrentSystemSetting();
                    Configuration.logger.Information("Stop Application");
                }
                else e.Cancel = true;

            }
            else
            {
                // stop update status
                timerStatus.Stop();
                backgroundWorkerReloadDatabase.CancelAsync();
                AppState.configs.StopMQTT_Subcriber();
                // Ngắt kết nối đến CSDL
                AppState.configs.CloseDatabaseConnection();

                // set current system setting 
                SilverSea.Untilities.SystemUntils.SetCurrentSystemSetting();
                Configuration.logger.Information("Stop Application");
            }
        }
        #endregion

        #region main form resize
        private void MainForm_Resize(object sender, EventArgs e)
        {

            AdjustForm();

            if (AppState.configs.isLockMaxMinProgram)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {

            }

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

        #region option
        private void miOption_Click(object sender, EventArgs e)
        {
            tblOption frm = new tblOption();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                //load lại lịch mở cửa
                AppState.configs.LoadLichMoCuas();

                AppState.configs.UpdateCapNhapThongTin();
            }
            ////load lại lịch mở cửa
        }
        #endregion

        #region operator
        private void miOperator_Click(object sender, EventArgs e)
        {
            frmAccountManagement frm = new frmAccountManagement();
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
            AppState.configs.LoadUsers();
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Login(AppState.configs.currentUser);

                Configuration.logger.Information("Login: " + AppState.configs.currentUser.Name);
                lblUserName.Text = "Welcome: " + AppState.configs.currentUser.Name;
                lblUserName.ForeColor = Color.LightGreen;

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
        // Đổi người dùng: đóng các màn đã mở của người trước (nút xuất dữ liệu / xem video ẩn hiện theo quyền lúc mở form),
        // dừng nhận cảnh báo trực tiếp cho tới khi người mới mở lại màn cảnh báo.
        void CloseReportForms()
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;
            foreach (Form frm in panelBaoCao.Controls.OfType<Form>().ToList())
            {
                if (frm is frmHome) continue;
                try { frm.Close(); }
                catch (Exception ex) { Configuration.logger.Error(ex.ToString()); }
            }
        }

        private void Login(User user)
        {
            CloseReportForms();
            if (user != null)
            {
                // Chức năng không có quyền thì ẩn hẳn (không chỉ làm mờ). Menu theo tính năng
                // (khuôn mặt / biển số / an ninh) vẫn ẩn nếu tính năng đó đang tắt trong cấu hình.
                bool ev = user.Has("event_report.view"), th = user.Has("thumbnail_report.view"), ma = user.Has("match_report.view");
                bool lg = user.Has("log_report.view"), emp = user.Has("employee.view");
                bool um = user.Has("user.manage"), sm = user.Has("system.manage");
                bool al = user.Has(PermissionGuard.AlertView);   // nhận cảnh báo trực tiếp
                bool km = StaticPool.isCoKhuonMat, bs = StaticPool.isCoBienSo, an = StaticPool.isCoAnNinh;

                // Bao cao (nhóm Báo cáo hiện khi có ít nhất 1 quyền xem báo cáo hoặc nhận cảnh báo)
                ShowIf(icbBaoCao, ev || th || ma || al);
                ShowIf(icbBCCapNhat, al);            // Báo cáo cập nhật = màn cảnh báo trực tiếp
                // App khai thác không dùng 2 màn trạng thái thiết bị (chỉ app chạy tại điểm mới có): luôn ẩn
                icbTrangThaiThietBi.Visible = false;
                icbBaoCaoTrangThaiTB.Visible = false;
                btnLiveMonitor.Visible = false;   // nút "XEM TRỰC TIẾP" đang ẩn theo yêu cầu (trước đây: ShowIf(btnLiveMonitor, th))
                ShowIf(icbKMSuKien, ev && km);
                ShowIf(icbBSSuKien, ev && bs);
                ShowIf(icbANSuKien, ev && an);
                ShowIf(icbKMAnh, th && km);
                ShowIf(icbBSAnh, th && bs);
                ShowIf(icbANAnh, th && an);
                ShowIf(icbKMDoiChieu, ma && km);

                // He thong
                icbHeThong.Enabled = true;
                ShowIf(icbBCLog, lg);
                ShowIf(icbHT_QuantriNguoiDung, um);
                icbHT_DoiMatKhau.Enabled = true;
                ShowIf(icbHT_TuyChon, sm);

                // Du lieu
                ShowIf(icbDuLieu, emp);
                ShowIf(icbDL_DuLieuHeThong, emp);
                ShowIf(icbDL_DSDiemGS, emp);
                ShowIf(icbDL_DSKhuonMatCB, emp && km);
                ShowIf(icbDL_DSBienSoCB, emp && bs);

                ApplyStatisticsPermission(user);
                FitSubMenu(panelSubMenuBaoCao);
                FitSubMenu(panelSubMenuHeThong);
                FitSubMenu(panelSubMenuDuLieu);

                // Dang nhap & Dang xuat
                icbDangNhap.Enabled = false; icbDangNhap.Visible = false;
                icbDangXuat.Enabled = true; icbDangXuat.Visible = true;


                // He thong
                ShowIf(miOperator, um);
                ShowIf(miOption, sm);
                miChangePassword.Enabled = true;
                miLogin.Enabled = false; miLogin.Visible = false;
                miLogout.Enabled = true; miLogout.Visible = true;
                // Du lieu
                ShowIf(miDuLieu, emp);

                btnBaoCaoSuKienKhuonMat.Enabled =
                btnBaoCaoSuKienBienSo.Enabled =
                btnBaoCaoSuKienAnNinh.Enabled = user.Has("event_report.view");

                btnLiveMonitor.Enabled =
                btnBaoCaoCapNhat.Enabled = al;

                btnBaoCaoAnhKhuonMat.Enabled =
                btnBaoCaoAnhBienSo.Enabled =
                btnBaoCaoAnhAnNinh.Enabled = user.Has("thumbnail_report.view");

                btnBaoCaoDoiChieu.Enabled = user.Has("match_report.view");
                btnBaoCaoLog.Enabled = user.Has("log_report.view");

                tsLogin.Text = (StaticPool.language != "en-US" ? "Đăng nhập: " : "Login as: ") + AppState.configs.currentUser.Name;

                GoiGiaoDienWelcome();

                // vai trò chỉ nhận cảnh báo: mở thẳng màn cảnh báo trực tiếp
                if (al && !(ev || th || ma || lg || emp || um || sm))
                    icbBCCapNhat_Click(icbBCCapNhat, EventArgs.Empty);

            }
            else
            {
                // Bao cao
                icbBaoCao.Enabled = false;
                icbBCCapNhat.Enabled = false;
                icbTrangThaiThietBi.Enabled = false;
                icbBaoCaoTrangThaiTB.Enabled = false;
                icbKMSuKien.Enabled = false;
                icbKMDoiChieu.Enabled = false;
                icbKMAnh.Enabled = false;
                icbBSSuKien.Enabled = false;
                icbBSAnh.Enabled = false;
                icbANSuKien.Enabled = false;
                icbANAnh.Enabled = false;
                icbBCThongKe.Enabled = false;

                // He thong
                icbHeThong.Enabled = false;
                icbBCLog.Enabled = false;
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
                icbDangNhap.Enabled = true; icbDangNhap.Visible = true;
                icbDangXuat.Enabled = false; icbDangXuat.Visible = false;


                // He thong
                miOperator.Enabled = false;
                miChangePassword.Enabled = false;
                miLogin.Enabled = true; miLogin.Visible = true;
                miLogout.Enabled = false; miLogout.Visible = false;
                miOption.Enabled = false;
                // Du lieu
                miDuLieu.Enabled = false;


                btnBaoCaoSuKienKhuonMat.Enabled =
                btnBaoCaoSuKienBienSo.Enabled =
                btnBaoCaoSuKienAnNinh.Enabled = false;

                btnLiveMonitor.Enabled =
                btnBaoCaoCapNhat.Enabled =
                btnBaoCaoAnhKhuonMat.Enabled =
                btnBaoCaoAnhBienSo.Enabled =
                btnBaoCaoAnhAnNinh.Enabled = false;

                btnBaoCaoDoiChieu.Enabled = false;
                btnBaoCaoLog.Enabled = false;

                tsLogin.Text = "";

            }

        }
        #endregion

        #region logout click
        private void miLogout_Click(object sender, EventArgs e)
        {
            AppState.configs.LoadUsers();
            Login(null);

            Configuration.logger.Information("Logout: " + AppState.configs.currentUser.Name);
            lblUserName.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
            lblUserName.ForeColor = Color.Red;

            AppState.configs.currentUser = null;
        }
        #endregion

        #endregion

        #region Help
        private void msHelp_Click(object sender, EventArgs e)
        {

        }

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

        #region timer status
        // timer show app status
        private DateTime lastTimeCheckUSBKey = DateTime.Now;
        int countUpdate = 0;
        private bool isRuningDelData = false;
        private Queue imagePathDel = new Queue();
        private void timerStatus_Tick(object sender, EventArgs e)
        {
            try
            {
                #region check database connection
                databaseReconnectIndex++;
                if (databaseReconnectIndex >= 6)
                {
                    databaseReconnectIndex = 0;
                    // start CaptureWorker
                    if (databaseWorker != null && !databaseWorker.IsBusy)
                        databaseWorker.RunWorkerAsync();
                }
                #endregion

                countUpdate++;
                if (countUpdate >= 30)
                {
                    countUpdate = 0;
                    // reload database
                    if (!backgroundWorkerReloadDatabase.IsBusy)
                        backgroundWorkerReloadDatabase.RunWorkerAsync();
                }

                if (AppState.configs.isGuiLenhCapNhatThongTin)
                {
                    AppState.configs.isGuiLenhCapNhatThongTin = false;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }

        #region background worker reload database
        DateTime thoiGianAutoUpdate = AppState.configs.GetDateTimeFromServer();
        private void backgroundWorkerReloadDatabase_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!backgroundWorkerReloadDatabase.CancellationPending)
            {
                try
                {
                    object ob = AppState.configs.Try(() => (object)AppState.configs.Repo.Options.GetUpdatedAt(), null);
                    if (ob != null)
                    {
                        DateTime thoiGianUpdate = Convert.ToDateTime(ob.ToString());
                        if (thoiGianAutoUpdate != thoiGianUpdate)
                        {
                            if (thoiGianUpdate >= AppState.configs.GetDateTimeFromServer().AddMinutes(-1))
                            {
                                //update
                                AppState.configs.LayThongTinKhaiBao();
                                thoiGianAutoUpdate = thoiGianUpdate;
                            }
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
            AppState.configs.ServerTimeNow.AddSeconds(1);
            tsDateTime.Text = AppState.configs.ServerTimeNow.ToString("dd/MM/yyyy HH:mm:ss");
            AppState.configs.ServerTimeNow = AppState.configs.ServerTimeNow.AddSeconds(1);

            // 30 phút đồng bộ 1 lần
            DateTime now = DateTime.Now;
            if (now.ToString("ss") == "00")
            {
                int minute = Convert.ToInt32(now.ToString("mm"));
                if (minute % 30 == 0)
                    AppState.configs.ServerTimeNow = AppState.configs.GetDateTimeFromServer();
            }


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
                    CheckConnectionToMainDatabase();

                    ////SFTP Server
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
                if (!AppState.configs.IsMainDatabaseConnected())
                {
                    countSoLanLoiKetNoi++;
                    if (countSoLanLoiKetNoi >= 5)
                        Application.Restart();

                    SetStatusStripMainDatabase(Color.Red);
                    // kết nối lại
                    AppState.configs.OpenMainDatabaseConnection();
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
                tsMainDatabaseStatus.ForeColor = color;
            }
        }
        #endregion

        #endregion





        public static bool isHienDemThoiGian = false;

        private void DeleteDirectory(string path, bool recursive)//xoa cả folder root
        {
            try
            {
                // Delete all files and sub-folders?
                if (recursive)
                {
                    // Yep... Let's do this
                    var subfolders = Directory.GetDirectories(path);
                    foreach (var s in subfolders)
                    {
                        DeleteDirectory(s, recursive);
                    }
                }

                // Get all files of the folder
                var files = Directory.GetFiles(path);
                foreach (var f in files)
                {
                    // Get the attributes of the file
                    var attr = File.GetAttributes(f);

                    // Is this file marked as 'read-only'?
                    if ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                    {
                        // Yes... Remove the 'read-only' attribute, then
                        File.SetAttributes(f, attr ^ FileAttributes.ReadOnly);
                    }

                    // Delete the file
                    File.Delete(f);
                }

                // When we get here, all the files of the folder were
                // already deleted, so we just delete the empty folder
                Directory.Delete(path);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnBaoCaoSuKienKhuonMat_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);



            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCKhuonMat)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCKhuonMat f = new frmBCKhuonMat();

                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void btnBaoCaoAnhKhuonMat_Click_1(object sender, EventArgs e)
        {

        }

        private void btnBaoCaoAnhKhuonMat_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;
            SetActiveButton(sender);

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCKhuonMatAnh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCKhuonMatAnh f = new frmBCKhuonMatAnh();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void btnBaoCaoDoiChieu_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCKhuonMatDoiChieu)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCKhuonMatDoiChieu f = new frmBCKhuonMatDoiChieu();

                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }


        private void btnBaoCaoSuKienBienSo_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCBienSo)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCBienSo f = new frmBCBienSo();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void btnBaoCaoAnhBienSo_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);


            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCBienSoAnh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCBienSoAnh f = new frmBCBienSoAnh();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }


        private void btnBaoCaoSuKienAnNinh_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCAnNinh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCAnNinh f = new frmBCAnNinh();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void btnBaoCaoAnhAnNinh_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;
            SetActiveButton(sender);

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCAnNinhAnh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCAnNinhAnh f = new frmBCAnNinhAnh();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }


        private void btnBaoCaoCapNhat_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = true;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCCapNhat)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCCapNhat f = new frmBCCapNhat();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }


        private void btnBaoCaoLog_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);


            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCLogHeThong)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCLogHeThong f = new frmBCLogHeThong();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void miDSNhanVien_Click(object sender, EventArgs e)
        {
        }

        #region Khong su dung
        private void btnBaoCaoChamCong_Click(object sender, EventArgs e)
        {
            btnBaoCaoSuKienAnNinh.BackColor = Color.Transparent;
            btnBaoCaoAnhKhuonMat.BackColor = Color.Transparent;
            btnBaoCaoDoiChieu.BackColor = Color.Transparent;
            btnBaoCaoLog.BackColor = Color.Transparent;
            if (Screen.PrimaryScreen.Bounds.Width < 1900)
            {
                frmBaoCaoTongHop frm = new frmBaoCaoTongHop();
                frm.ShowDialog();
            }
            else
            {
                bool exist = false;
                foreach (Form frm in panelBaoCao.Controls)
                {
                    if (frm is frmBaoCaoTongHop)
                    {
                        frm.Show();
                        exist = true;
                    }
                    else frm.Hide();
                }
                if (!exist)
                {
                    frmBaoCaoTongHop f = new frmBaoCaoTongHop();
                    f.TopLevel = false;
                    panelBaoCao.Controls.Add(f);
                    f.Show();
                }
            }
        }


        private void btnBanDoSo_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = true;
            AppState.configs.isDangChayBaoCaoBieuDo = false;
            btnBaoCaoSuKienBienSo.BackColor = Color.Transparent;
            btnBaoCaoSuKienKhuonMat.BackColor = Color.Transparent;
            btnBaoCaoSuKienAnNinh.BackColor = Color.Transparent;
            btnBaoCaoAnhKhuonMat.BackColor = Color.Transparent;
            btnBaoCaoDoiChieu.BackColor = Color.Transparent;
            btnBaoCaoLog.BackColor = Color.Transparent;



            btnBaoCaoCapNhat.BackColor = Color.Transparent;


            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBanDoSo)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBanDoSo f = new frmBanDoSo();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void btnPhanTichVideo_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;
            btnBaoCaoSuKienAnNinh.BackColor = Color.Transparent;
            btnBaoCaoSuKienBienSo.BackColor = Color.Transparent;
            btnBaoCaoSuKienKhuonMat.BackColor = Color.Transparent;
            btnBaoCaoAnhKhuonMat.BackColor = Color.Transparent;
            btnBaoCaoDoiChieu.BackColor = Color.Transparent;
            btnBaoCaoLog.BackColor = Color.Transparent;


            btnBaoCaoCapNhat.BackColor = Color.Transparent;



            if (Screen.PrimaryScreen.Bounds.Width < 1900)
            {
                frmPhanTichVideo2 frm = new frmPhanTichVideo2();
                frm.ShowDialog();
            }
            else
            {
                bool exist = false;
                foreach (Form frm in panelBaoCao.Controls)
                {
                    if (frm is frmPhanTichVideo2)
                    {
                        frm.Show();
                        exist = true;
                    }
                    else frm.Hide();
                }
                if (!exist)
                {
                    frmPhanTichVideo2 f = new frmPhanTichVideo2();
                    f.TopLevel = false;
                    panelBaoCao.Controls.Add(f);
                    f.Show();
                }
            }

        }

        private void btnTimNguoiTiepXucGan_Click(object sender, EventArgs e)
        {
            btnBaoCaoSuKienAnNinh.BackColor = Color.Transparent;
            btnBaoCaoAnhKhuonMat.BackColor = Color.Transparent;
            btnBaoCaoDoiChieu.BackColor = Color.Transparent;
            btnBaoCaoLog.BackColor = Color.Transparent;



            if (Screen.PrimaryScreen.Bounds.Width < 1900)
            {
                frmTimNguoiTiepXuc frm = new frmTimNguoiTiepXuc();
                frm.ShowDialog();
            }
            else
            {
                bool exist = false;
                foreach (Form frm in panelBaoCao.Controls)
                {
                    if (frm is frmTimNguoiTiepXuc)
                    {
                        frm.Show();
                        exist = true;
                    }
                    else frm.Hide();
                }
                if (!exist)
                {
                    frmTimNguoiTiepXuc f = new frmTimNguoiTiepXuc();
                    f.TopLevel = false;
                    panelBaoCao.Controls.Add(f);
                    f.Show();
                }
            }
        }
        #endregion
        private void cmiDanhSachDiemGS_Click(object sender, EventArgs e)
        {
            frmDanhSachDiemGS frm = new frmDanhSachDiemGS();

            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                AppState.configs.LoadDiemGS();
            }
        }

        private void cmiKhaiBaoKhuonMat_Click(object sender, EventArgs e)
        {
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                AppState.configs.UpdateCapNhapThongTin();
                //gui lenh cap nhat du lieu sang FaceVerifyBienBac
                AppState.configs.isGuiLenhCapNhatThongTin = true;
            }
        }

        private void cmiKhaiBaoBienSo_Click(object sender, EventArgs e)
        {

            frmDanhSachXeCB frm = new frmDanhSachXeCB();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                AppState.configs.UpdateCapNhapThongTinBS();
                //gui lenh cap nhat du lieu sang FaceVerifyBienBac
                AppState.configs.isGuiLenhCapNhatThongTin = true;
            }
        }

        private void miDuLieuHeThong_Click(object sender, EventArgs e)
        {
            frmDuLieuHeThong frm = new frmDuLieuHeThong();
            frm.ShowDialog(this);

            if (frm.isCoThayDoi)
            {
                //load lại lịch mở cửa
                AppState.configs.LoadLichMoCuas();

                AppState.configs.UpdateCapNhapThongTin();
            }
        }

        private void labelWelcome_DoubleClick(object sender, EventArgs e)
        {
            ////SendCapNhatThongTin();

            ////MessageBox.Show("cam an ninh");
        }

        private void btnLiveMonitor_Click(object sender, EventArgs e)
        {
            AppState.configs.isDangChayBaoCaoCapNhat = true;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);

            frmLiveMonitor f = new frmLiveMonitor();
            f.FormBorderStyle = FormBorderStyle.Sizable;
            f.Show();

        }


        private void btnMinimize_Click(object sender, EventArgs e)
        {
            formSize = this.ClientSize;
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                formSize = this.ClientSize;
                this.WindowState = FormWindowState.Maximized;
                btnMaximize.Text = "2";
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                this.Size = formSize;
                btnMaximize.Text = "1";
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }


        private void btnMenu_Click(object sender, EventArgs e)
        {
            Reset();

            CollapseMenu();
        }


        private void icbHome_Click(object sender, EventArgs e)
        {
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);


            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;




            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {

                if (frm is frmHome)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmHome f = new frmHome();

                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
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
                

                labelTitleChildForm.Text = currentBtn.Text.ToString();
            }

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
                

                labelTitleChildForm.Text = currentBtn.Text.ToString();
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
                

                labelTitleChildForm.Text = currentBtn.Text.ToString();
            }
        }

        private void icbTroGiup_Click(object sender, EventArgs e)
        {
            Reset();
            showSubMenu(panelSubMenuTroGiup);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);


        }

        private void icbKMSuKien_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCKhuonMat)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCKhuonMat f = new frmBCKhuonMat();

                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void icbKMDoiChieu_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;


            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCKhuonMatDoiChieu)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCKhuonMatDoiChieu f = new frmBCKhuonMatDoiChieu();

                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void icbKMAnh_Click(object sender, EventArgs e)
        {

            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCKhuonMatAnh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCKhuonMatAnh f = new frmBCKhuonMatAnh();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }

        }

        private void icbBSSuKien_Click(object sender, EventArgs e)
        {

            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;


            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCBienSo)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCBienSo f = new frmBCBienSo();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void icbBSAnh_Click(object sender, EventArgs e)
        {

            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;



            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCBienSoAnh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCBienSoAnh f = new frmBCBienSoAnh();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void icbANSuKien_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;


            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCAnNinh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCAnNinh f = new frmBCAnNinh();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void icbANAnh_Click(object sender, EventArgs e)
        {

            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCAnNinhAnh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCAnNinhAnh f = new frmBCAnNinhAnh();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }

        }

        private void iconButton10_Click(object sender, EventArgs e)
        {

        }


        #region new form
        private void CollapseMenu()
        {
            if (panelMenu.Width == 230)
            {
                panelMenu.Width = 60;
                panelBaoCao.Left = panelBaoCao.Left - 230 + 60;
                panelBaoCao.Width = panelBaoCao.Width + 230 - 60;
                labelWelcome.Font = new Font("Arial", 12,FontStyle.Bold);
                lblUserName.Font = new Font("Arial", 9, FontStyle.Bold);
                foreach (Button menuButton in panelMenu.Controls.OfType<Button>())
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
                panelBaoCao.Left = panelBaoCao.Left + 230 - 60;
                panelBaoCao.Width = panelBaoCao.Width - 230 + 60;
                labelWelcome.Font = new Font("Arial", 24, FontStyle.Bold);
                lblUserName.Font = new Font("Arial", 12, FontStyle.Bold);


                foreach (Button menuButton in panelMenu.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(10, 0, 0, 0);
                }


                foreach (Button menuButton in panelSubMenuBaoCao.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(15, 0, 0, 0);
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
            panelBaoCao.Controls.Add(childForm);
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

                labelTitleChildForm.Text = currentBtn.Text.ToString();
            }

            
        }

        private void ActivateMenuButtonBottom(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DefaultColorForPrevButton();

                //Button
                currentBtn = (IconButton)senderBtn;

                //// left border button

                //icon current child form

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
                

                labelTitleChildForm.Text = currentBtn.Text.ToString();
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
            panelSubMenuBaoCao.Visible = false;
            panelSubMenuHeThong.Visible = false;
            panelSubMenuDuLieu.Visible = false;
            panelSubMenuTroGiup.Visible = false;
        }

        private void AdjustForm()
        {
            switch (this.WindowState)
            {
                case FormWindowState.Maximized: 
                    //Maximized form (After)
                    this.Padding = new Padding(8, 8, 8, 8);
                    break;
                case FormWindowState.Normal: 
                    //Restored form (After)
                    if (this.Padding.Top != borderSize)
                        this.Padding = new Padding(borderSize);
                    break;
            }


        }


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

        private void icbDL_DuLieuHeThong_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls)
            {
                f.Hide();
            }

            frmDuLieuHeThong frm = new frmDuLieuHeThong();
            frm.ShowDialog(this);

            if (frm.isCoThayDoi)
            {
                //load lại lịch mở cửa
                AppState.configs.LoadLichMoCuas();
                AppState.configs.UpdateCapNhapThongTin();

            }
            icbHome_Click(this.icbTrangChu, null);

        }

        private void icbDL_DSDiemGS_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }


            frmDanhSachDiemGS frm = new frmDanhSachDiemGS();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                AppState.configs.LoadDiemGS();
            }

            icbHome_Click(this.icbTrangChu, null);

        }

        private void icbDL_DSKhuonMatCB_Click(object sender, EventArgs e)
        {

            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                AppState.configs.UpdateCapNhapThongTin();
                //gui lenh cap nhat du lieu sang FaceVerifyBienBac
                AppState.configs.isGuiLenhCapNhatThongTin = true;
            }

        }



        private void icbDL_DSBienSoCB_Click(object sender, EventArgs e)
        {


            frmDanhSachXeCB frm = new frmDanhSachXeCB();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                AppState.configs.UpdateCapNhapThongTinBS();
                //gui lenh cap nhat du lieu sang FaceVerifyBienBac
                AppState.configs.isGuiLenhCapNhatThongTin = true;
            }


        }

        private void icbTG_HDSD_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }

            icbHome_Click(this.icbTrangChu, null);

        }

        private void icbTG_HoTroOnline_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }
            if (System.IO.File.Exists("TeamViewerQS_vi.exe"))
            {
                System.Diagnostics.Process.Start("TeamViewerQS_vi.exe");
            }
            icbHome_Click(this.icbTrangChu, null);

        }

        private void icbTG_GioiThieu_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }

            frmAbout frm = new frmAbout();
            frm.ShowDialog();

            icbHome_Click(this.icbTrangChu, null);

        }

        private void icbDangNhap_Click(object sender, EventArgs e)
        {
            ActivateMenuButtonBottom(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            AppState.configs.LoadUsers();
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Login(AppState.configs.currentUser);

                Configuration.logger.Information("Login: " + AppState.configs.currentUser.Name);
                lblUserName.Text = "Welcome: " + AppState.configs.currentUser.Name;
                lblUserName.ForeColor = Color.LightGreen;

                iconCurrentChildForm.IconChar = IconChar.UserLarge;
                iconCurrentChildForm.IconColor = Color.White;
                labelTitleChildForm.Text = "Login:" + AppState.configs.currentUser.Name;
            }
        }

        private void icbDangXuat_Click(object sender, EventArgs e)
        {
            Reset();
            hideSubMenu();
            ActivateMenuButtonBottom(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            icbHome_Click(this.icbTrangChu, null);
            AppState.configs.LoadUsers();
            Login(null);

            Configuration.logger.Information("Logout: " + AppState.configs.currentUser.Name);
            lblUserName.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
            AppState.configs.currentUser = null;
            lblUserName.ForeColor = Color.Red;

            iconCurrentChildForm.IconChar = IconChar.UserLarge;
            iconCurrentChildForm.IconColor = Color.Red;
            labelTitleChildForm.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
        }

        private void icbHT_QuantriNguoiDung_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }
            
            frmAccountManagement frm = new frmAccountManagement();
            frm.ShowDialog();

            icbHome_Click(this.icbTrangChu, null);


        }
        private void icbHT_TuyChon_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }

            tblOption frm = new tblOption();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                //load lại lịch mở cửa
                AppState.configs.LoadLichMoCuas();

                AppState.configs.UpdateCapNhapThongTin();
            }
            ////load lại lịch mở cửa
            icbHome_Click(this.icbTrangChu, null);

        }

        private void icbHT_DoiMatKhau_Click(object sender, EventArgs e)
        {

            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }

            frmChangePassword frm = new frmChangePassword();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Đã đổi mật khẩu thành công." : "Password changed successfully.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Configuration.logger.Information("Change Password");
            }
            icbHome_Click(this.icbTrangChu, null);
        }

        private void icbThoat_Click(object sender, EventArgs e)
        {
            ActivateMenuButtonBottom(sender, StaticPool.SilverSeaColors.Color_MenuActive);


            this.Close();

        }

        private void panelTilebar_Click(object sender, EventArgs e)
        {
            btnMaximize_Click(null, null);
        }

        private void icbBCCapNhat_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = true;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            SetActiveButton(sender);

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCCapNhat)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCCapNhat f = new frmBCCapNhat();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void icbBCLog_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCLogHeThong)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCLogHeThong f = new frmBCLogHeThong();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }

            
        }

        private void icbTrangThaiThietBi_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmTrangThaiThietBi)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmTrangThaiThietBi f = new frmTrangThaiThietBi();

                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void icbBaoCaoTrangThaiTB_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBaoCaoCanhBao)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBaoCaoCanhBao f = new frmBaoCaoCanhBao();

                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }
    }
}
