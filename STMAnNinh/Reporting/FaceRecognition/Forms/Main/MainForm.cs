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
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Forms.Admin;
using STM_KhaiThac_AnNinh.Forms.Analysis;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Forms.Vehicles;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Controls.Dialogs;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Sites;
using STM_KhaiThac_AnNinh.Forms.Reports.Face;
using STM_KhaiThac_AnNinh.Forms.Reports.Operations;
using STM_KhaiThac_AnNinh.Forms.Reports.Plate;
using STM_KhaiThac_AnNinh.Forms.Reports.Person;
using STM_KhaiThac_AnNinh.Forms.Reports.Security;
using STM_KhaiThac_AnNinh.Forms.Setup.General;
using STM_KhaiThac_AnNinh.Forms.Setup.Notifications;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Integration.Elastic;
using STM_KhaiThac_AnNinh.Integration.Mqtt;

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
        private Form currentChildForm;
        #region constructor
        public MainForm()
        {
            InitializeComponent();
            Lang.Apply(this);
            // giống app Avigilon: sidebar hiện tên phần mềm bằng chữ, không dùng ảnh logo
            labelWelcome.Text = StaticPool.SystemName;
            labelWelcome.ForeColor = System.Drawing.Color.Black;
            // màn báo cáo bị ẩn khi chuyển màn: tạm dừng timer của nó cho tới khi hiện lại (trừ màn đánh dấu IKeepRunningWhenHidden)
            panelBaoCao.ControlAdded += (s, e) =>
            {
                Form f = e.Control as Form;
                if (f != null) HiddenFormTimers.PauseWhileHidden(f);
            };
            if (StaticPool.language == "en-US")
            {
                icbDL_NguoiNhanCB.Text = "    Alert recipients";
                icbBCThongKe.Text = "    Statistics report";
            }

            hideSubMenu();

            AppLog.Add(LogType.Info, LogModule.UI, "########################################################################################");
            AppLog.Add(LogType.Info, LogModule.UI, "Start Application");
            if (AppState.configs.oemInfo != "")
            {
                AppLog.Add(LogType.Info, LogModule.UI, "OemInfo", data: new { oemInfo = AppState.configs.oemInfo });
            }

            AppLog.Add(LogType.Info, LogModule.UI, "Chế độ báo cáo", data: new { local = AppState.configs.localReport });

            #region load config
            ImageService.LayThongTinKhaiBao();

            // lấy địa chỉ IP máy này
            AppState.configs.GetIPAddress();
            #endregion


        }
        #endregion
        #region load main form


        private void MainForm_Load(object sender, EventArgs e)
        {
            formSize = this.ClientSize;
            if (this.WindowState == FormWindowState.Normal)
            {
                btnMaximize.Text = "1";
            }
            else
            {
                btnMaximize.Text = "2";
            }

            this.Text = (StaticPool.coMainFormTitle ? StaticPool.MainFormTitle : StaticPool.SystemName) + " - Version " + Application.ProductVersion + StaticPool.demoCode;

            // start timer for update status
            timerStatus.Start();

            AppState.configs.LoadAppSettingFile();
            // Chromium của bản đồ offline khởi động sẵn trong lúc người dùng đăng nhập
            Core.Maps.MapWarmup.Start(this);

            #region login
            Login(null);
            ActivityLog.RecordStart();
            Stopwatch st2 = new Stopwatch();
            st2.Start();
            btnMaximize_Click(this.btnMaximize, null);


            ShowLoginDialog();
            st2.Stop();
            AppLog.Add(LogType.Info, LogModule.UI, "aa", data: new { elapsedMs = st2.ElapsedMilliseconds });

            #endregion

            Stopwatch st = new Stopwatch();
            st.Start();
            #region ket noi Elasticsearch Bien So
            // thiếu/sai file cấu hình: không dừng chương trình, chỉ báo (các màn biển số sẽ báo chưa kết nối khi tìm kiếm)
            string loiES;
            if (!ElasticConnection.ConnectElasticsearch(out loiES) && (StaticPool.isCoBienSo || StaticPool.isCoKhuonMat || StaticPool.isCoNguoi))
            {
                MessageBox.Show(loiES + Lang.T("\n\nCác chức năng biển số / đối chiếu khuôn mặt sẽ không dùng được cho tới khi sửa cấu hình (Hệ thống > Cấu hình CSDL)."),
                    Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            #endregion
            st.Stop();
            AppLog.Add(LogType.Info, LogModule.UI, "ES", data: new { elapsedMs = st.ElapsedMilliseconds });
            EventSubscription.StartMQTT_Subcriber();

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

            if (StaticPool.isCoNguoi)
            {
                icbNguoiSuKien.Visible = true;
                icbNguoiAnh.Visible = true;
            }
            else
            {
                icbNguoiSuKien.Visible = false;
                icbNguoiAnh.Visible = false;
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
                // đổi ngôn ngữ đã hỏi xác nhận trước khi đóng
                if (StaticPool.restartForLanguage || SilverSeaMessageBox.Show(
                    StaticPool.language != "en-US" ? "Bạn có thực sự muốn đóng chương trình ?" : "Do you want to exit ?", 
                    StaticPool.language != "en-US" ? "Thông báo" : "Confirm", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // stop update status
                    timerStatus.Stop();
                    backgroundWorkerReloadDatabase.CancelAsync();

                    EventSubscription.StopMQTT_Subcriber();
                    // set current system setting 
                    SilverSea.Untilities.SystemUntils.SetCurrentSystemSetting();
                    ActivityLog.RecordStop(StaticPool.restartForLanguage);
                    AppLog.Add(LogType.Info, LogModule.UI, "Stop Application");
                }
                else e.Cancel = true;

            }
            else
            {
                // stop update status
                timerStatus.Stop();
                backgroundWorkerReloadDatabase.CancelAsync();
                EventSubscription.StopMQTT_Subcriber();
                // set current system setting 
                SilverSea.Untilities.SystemUntils.SetCurrentSystemSetting();
                ActivityLog.RecordStop(true);
                AppLog.Add(LogType.Info, LogModule.UI, "Stop Application");
            }
        }
        #endregion

        #region main form resize
        private void MainForm_Resize(object sender, EventArgs e)
        {

            AdjustForm();

            // khóa toàn màn hình chỉ chặn đưa về cửa sổ thường, vẫn cho thu nhỏ xuống taskbar
            if (AppState.configs.isLockMaxMinProgram && this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }
        #endregion

        #region menu
        #region Hethong
        #region exit
        #endregion

        #region option
        #endregion

        #region operator
        #endregion

        #region change password
        private void miChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Đã đổi mật khẩu thành công." : "Password changed successfully.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                AppLog.Add(LogType.Info, LogModule.UI, "Change Password");
            }
        }
        #endregion

        #region login click
        #endregion

        #region language button (title bar)
        private void btnLanguage_Click(object sender, EventArgs e)
        {
            miLanguageVietnamese.Checked = StaticPool.language != "en-US";
            miLanguageEnglish.Checked = StaticPool.language == "en-US";
            cmsLanguage.Show(btnLanguage, new Point(btnLanguage.Width, btnLanguage.Height), ToolStripDropDownDirection.BelowLeft);
        }

        private void miLanguageVietnamese_Click(object sender, EventArgs e)
        {
            ChangeLanguage("vi");
        }

        private void miLanguageEnglish_Click(object sender, EventArgs e)
        {
            ChangeLanguage("en-US");
        }

        // Chữ trên các form được nạp lúc tạo form nên đổi ngôn ngữ phải khởi động lại phần mềm
        private void ChangeLanguage(string language)
        {
            if (language == StaticPool.language) return;

            bool english = StaticPool.language == "en-US";
            if (SilverSeaMessageBox.Show(
                    english ? "The application will restart to change the language and you will need to log in again. Continue?"
                            : "Phần mềm sẽ khởi động lại để đổi ngôn ngữ, bạn cần đăng nhập lại. Tiếp tục?",
                    english ? "Confirm" : "Thông báo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            StaticPool.language = language;
            AppState.configs.SaveAppSettingFile();
            AppLog.Add(LogType.Info, LogModule.UI, "Change language", data: new { language = language });
            StaticPool.restartForLanguage = true;
            this.Close();
        }
        #endregion

        #region account button (bottom of the left menu)
        private void ShowAccount(User user)
        {
            bool english = StaticPool.language == "en-US";
            btnAccount.Text = "   " + (user == null
                ? (english ? "LOG IN" : "ĐĂNG NHẬP")
                : (user.Name ?? "").ToUpper());
            icbDangXuat.Text = "   " + (english ? "LOG OUT" : "ĐĂNG XUẤT");
            icbDangXuat.Visible = user != null;
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            // chưa đăng nhập: vào thẳng màn đăng nhập; đã đăng nhập: nút chỉ hiển thị tên tài khoản
            if (AccessManager.currentUser == null) ShowLoginDialog();
        }
        #endregion

        #region login
        // Hiện/ẩn chức năng theo quyền (đã đăng nhập thì cho bấm được, không có quyền thì ẩn hẳn)
        static void ShowIf(Control c, bool visible) { c.Enabled = true; c.Visible = visible; }
        static void ShowIf(ToolStripItem c, bool visible) { c.Enabled = true; c.Visible = visible; }


        // Đổi người dùng: đóng các màn đã mở của người trước (nút xuất dữ liệu / xem video ẩn hiện theo quyền lúc mở form),
        // dừng nhận cảnh báo trực tiếp cho tới khi người mới mở lại màn cảnh báo.
        void CloseReportForms()
        {
            AppState.configs.isDangChayBaoCaoBieuDo = false;
            foreach (Form frm in panelBaoCao.Controls.OfType<Form>().ToList())
            {
                if (frm is frmHome) continue;
                try { frm.Close(); }
                catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong CloseReportForms", ex); }
            }
            // cửa sổ giám sát trực tiếp mở riêng: đóng luôn, người mới có thể không có quyền xem cảnh báo
            foreach (Form frm in Application.OpenForms.OfType<frmLiveMonitor>().ToList())
            {
                try { frm.Close(); }
                catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong CloseReportForms", ex); }
            }
        }

        private void Login(User user)
        {
            CloseReportForms();
            ShowAccount(user);
            if (user != null)
            {
                // Chức năng không có quyền thì ẩn hẳn (không chỉ làm mờ). Menu theo tính năng
                // (khuôn mặt / biển số / an ninh) vẫn ẩn nếu tính năng đó đang tắt trong cấu hình.
                bool ev = user.Has("event_report.view"), th = user.Has("thumbnail_report.view"), ma = user.Has("match_report.view");
                bool lg = user.Has("system_log.view"), emp = user.Has("employee.view");
                bool um = user.Has("user.manage"), so = user.Has("system.option"), nm = user.Has("notify.manage");
                bool sc = user.Has(PermissionGuard.SystemConnection);
                bool sd = user.Has(PermissionGuard.SystemDataManage);
                bool al = user.Has(PermissionGuard.AlertView);   // nhận cảnh báo trực tiếp
                bool map = user.Has(PermissionGuard.DigitalMapView);
                bool km = StaticPool.isCoKhuonMat, bs = StaticPool.isCoBienSo, an = StaticPool.isCoAnNinh, ng = StaticPool.isCoNguoi;

                // Bao cao (nhóm Báo cáo hiện khi có ít nhất 1 quyền xem báo cáo hoặc nhận cảnh báo)
                ShowIf(icbBaoCao, ev || th || ma || al || map || user.Has(PermissionGuard.SummaryReportView) || user.Has(PermissionGuard.VideoAnalysisView) || user.Has(PermissionGuard.ContactSearchView));
                ShowIf(icbBCCapNhat, al);            // Báo cáo cập nhật = màn cảnh báo trực tiếp
                ShowIf(icbBCBanDoSo, map);
                ShowIf(icbKMSuKien, ev && km);
                ShowIf(icbBSSuKien, ev && bs);
                ShowIf(icbNguoiSuKien, ev && ng);
                ShowIf(icbANSuKien, ev && an);
                ShowIf(icbKMAnh, th && km);
                ShowIf(icbBSAnh, th && bs);
                ShowIf(icbNguoiAnh, th && ng);
                ShowIf(icbANAnh, th && an);
                ShowIf(icbKMDoiChieu, ma && km);
                ShowIf(icbBCTongHop, user.Has(PermissionGuard.SummaryReportView));
                ShowIf(icbBCPhanTichVideo, user.Has(PermissionGuard.VideoAnalysisView));
                ShowIf(icbBCTimNguoi, user.Has(PermissionGuard.ContactSearchView));

                // He thong
                ShowIf(icbHeThong, true);   // luôn hiện vì có mục Tài liệu API
                ShowIf(icbBCLog, lg);
                ShowIf(icbHT_QuantriNguoiDung, um);
                ShowIf(icbHT_TuyChon, so);
                ShowIf(icbHT_DoiMatKhau, true);
                ShowIf(icbHT_ApiDocs, true);   // tài liệu công khai, ai đăng nhập Khai thác cũng xem được
                ShowIf(icbHT_BoIO, user.Has("device.manage"));
                ShowIf(icbHT_TrangThaiThietBi, user.Has(PermissionGuard.DeviceStatusView));
                ShowIf(icbHT_ConnectionSettings, sc);
                ShowIf(icbHT_ChiaSeDuLieu, so);

                // Du lieu
                ShowIf(icbDuLieu, emp || sd);
                ShowIf(icbDL_DuLieuHeThong, sd);
                ShowIf(icbDL_NguoiNhanCB, emp && nm);
                ShowIf(icbDL_DSDiemGS, emp);
                ShowIf(icbDL_DSKhuonMatCB, emp && km);
                ShowIf(icbDL_DSBienSoCB, emp && bs);

                ApplyStatisticsPermission(user);


                // He thong
                // Du lieu

                icbHome_Click(this.icbTrangChu, null);

                // vai trò chỉ nhận cảnh báo: mở thẳng màn cảnh báo trực tiếp
                if (al && !(ev || th || ma || map || lg || emp || um || so || sc || sd))
                    icbBCCapNhat_Click(icbBCCapNhat, EventArgs.Empty);

            }
            else
            {
                // Bao cao
                icbBaoCao.Enabled = false;
                icbBCCapNhat.Enabled = false;
                icbBCBanDoSo.Enabled = false;
                icbKMSuKien.Enabled = false;
                icbKMDoiChieu.Enabled = false;
                icbKMAnh.Enabled = false;
                icbBSSuKien.Enabled = false;
                icbBSAnh.Enabled = false;
                icbNguoiSuKien.Enabled = false;
                icbNguoiAnh.Enabled = false;
                icbANSuKien.Enabled = false;
                icbANAnh.Enabled = false;
                icbBCThongKe.Enabled = false;

                // He thong
                icbHeThong.Enabled = false;
                icbBCLog.Enabled = false;
                icbHT_QuantriNguoiDung.Enabled = false;
                icbHT_TuyChon.Enabled = false;
                icbHT_DoiMatKhau.Enabled = false;
                icbHT_ApiDocs.Enabled = false;
                icbHT_BoIO.Enabled = false;
                icbHT_ConnectionSettings.Enabled = false;
                icbHT_ChiaSeDuLieu.Enabled = false;

                // Du lieu
                icbDuLieu.Enabled = false;
                icbDL_DuLieuHeThong.Enabled = false;
                icbDL_NguoiNhanCB.Enabled = false;
                icbDL_DSDiemGS.Enabled = false;
                icbDL_DSKhuonMatCB.Enabled = false;
                icbDL_DSBienSoCB.Enabled = false;

                // He thong
                // Du lieu

            }

        }
        #endregion

        #region logout click
        #endregion

        #endregion

        #region Help
        #region about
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerStatus_Tick", ex);
            }

        }

        #region background worker reload database
        DateTime thoiGianAutoUpdate = DateTime.Now;
        private void backgroundWorkerReloadDatabase_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!backgroundWorkerReloadDatabase.CancellationPending)
            {
                try
                {
                    object ob = AppState.Database.Try(() => (object)AppState.configs.Repo.Options.GetUpdatedAt(), null);
                    if (ob != null)
                    {
                        DateTime thoiGianUpdate = Convert.ToDateTime(ob.ToString());
                        if (thoiGianAutoUpdate != thoiGianUpdate)
                        {
                            if (thoiGianUpdate >= DateTime.Now.AddMinutes(-1))
                            {
                                //update
                                ImageService.LayThongTinKhaiBao();
                                thoiGianAutoUpdate = thoiGianUpdate;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong backgroundWorkerReloadDatabase_DoWork", ex);
                }
            }
        }
        #endregion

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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong databaseWorker_DoWork", ex);
            }
        }
        #endregion

        #region check connection to main database
        int restartRequested;   // 1 = đã yêu cầu khởi động lại (chỉ một lần)

        // Application.Restart phải chạy trên luồng giao diện (gọi từ luồng nền sẽ đóng form sai luồng, có thể treo/lỗi).
        void RestartOnUiThread(string reason)
        {
            if (System.Threading.Interlocked.Exchange(ref restartRequested, 1) == 1) return;
            AppLog.Add(LogType.Warning, LogModule.UI, "Khởi động lại phần mềm", data: new { reason = reason });
            try
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke((MethodInvoker)(() => Application.Restart()));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không khởi động lại được", ex);
            }
        }

        int countSoLanLoiKetNoi = 0;
        private void CheckConnectionToMainDatabase()
        {
            try
            {
                if (!AppState.Database.IsConnected())
                {
                    countSoLanLoiKetNoi++;
                    if (countSoLanLoiKetNoi >= 5)
                    {
                        RestartOnUiThread("mất kết nối CSDL chính " + countSoLanLoiKetNoi + " lần liên tiếp");
                        return;
                    }

                    // kết nối lại
                    AppState.Database.CheckConnection();
                    AppLog.Add(LogType.Info, LogModule.UI, "reconnect to main database");
                }
                else
                {
                    countSoLanLoiKetNoi = 0;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong CheckConnectionToMainDatabase", ex);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DeleteDirectory", ex);
            }
        }

        #region Khong su dung
        #endregion
        private void labelWelcome_DoubleClick(object sender, EventArgs e)
        {
            ////SendCapNhatThongTin();

            ////MessageBox.Show("cam an ninh");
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
            ToggleMenu();
        }


        private void icbHome_Click(object sender, EventArgs e)
        {
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);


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

        private void icbNguoiSuKien_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCNguoi)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCNguoi f = new frmBCNguoi();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }

        private void icbNguoiAnh_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is frmBCNguoiAnh)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                frmBCNguoiAnh f = new frmBCNguoiAnh();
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
        // ẩn/hiện toàn bộ menu trái; panelBaoCao neo 4 cạnh nên phải tự dời theo
        private void ToggleMenu()
        {
            bool show = !panelMenu.Visible;
            int offset = show ? panelMenu.Width : -panelMenu.Width;

            panelMenu.Visible = show;
            panelBaoCao.SetBounds(panelBaoCao.Left + offset, panelBaoCao.Top, panelBaoCao.Width - offset, panelBaoCao.Height);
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
                ActivityLog.RecordScreen(currentBtn.Text);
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
            panelMenu.PerformLayout();   // thanh cuộn vừa mất: xếp lại menu cho đủ bề rộng
            panelLogo.PerformLayout();   // ảnh logo không tự giãn khi form chưa hiện (lúc đang mở form đăng nhập)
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

        private void icbDL_NguoiNhanCB_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls)
            {
                f.Hide();
            }

            using (var frm = new frmNotifyRecipients()) frm.ShowDialog(this);
            icbHome_Click(this.icbTrangChu, null);
        }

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
                DoorScheduleService.LoadLichMoCuas();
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
                MonitorPointService.LoadDiemGS();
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

            using (var help = new STM_KhaiThac_AnNinh.Forms.Help.HelpForm())
            {
                help.ShowDialog(this);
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

        private void ShowLoginDialog()
        {
            AccessManager.LoadUsers();
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Login(AccessManager.currentUser);

                AppLog.Add(LogType.Info, LogModule.UI, "Login", data: new { currentUserName = AccessManager.currentUser.Name });

                iconCurrentChildForm.IconChar = IconChar.UserLarge;
                iconCurrentChildForm.IconColor = Color.White;
                labelTitleChildForm.Text = "Login:" + AccessManager.currentUser.Name;
            }
        }

        private void miAccountLogout_Click(object sender, EventArgs e)
        {
            Reset();
            hideSubMenu();

            icbHome_Click(this.icbTrangChu, null);
            AccessManager.LoadUsers();
            Login(null);

            ActivityLog.Record("auth", "auth.logout", "Đăng xuất");
            AppLog.Add(LogType.Info, LogModule.UI, "Logout", data: new { currentUserName = AccessManager.currentUser.Name });
            AccessManager.currentUser = null;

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
        // Đổi CSDL chính thì phải khởi động lại; VMS, Elasticsearch, máy chủ ảnh áp dụng ngay.
        private void icbHT_ConnectionSettings_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.SystemConnection)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }

            AppConnections saved = null;
            bool databaseChanged = false;
            bool mqttChanged = false;
            using (var frm = new frmCauHinhPostgreSQL(true))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    saved = frm.Saved;
                    databaseChanged = frm.DatabaseChanged;
                    mqttChanged = frm.MqttChanged;
                }
            }

            if (saved != null)
            {
                Configuration.ApplyServiceConnections(saved);
                AppState.configs.ResetVmsDatabase();
                if (mqttChanged) STM_KhaiThac_AnNinh.Integration.Mqtt.EventSubscription.StartMQTT_Subcriber();
                string error;
                if (saved.Elasticsearch == null) AppState.configs.clientES = null;
                else if (!ElasticConnection.ConnectElasticsearch(out error))
                    MessageBox.Show(error, Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Info, LogModule.UI, "Đã lưu cấu hình kết nối", data: new { databaseChanged = (databaseChanged ? " (đổi CSDL chính)" : "") });

                if (databaseChanged && MessageBox.Show(Lang.T("Đã lưu cấu hình. Phần mềm cần khởi động lại để dùng CSDL mới.\n\nKhởi động lại ngay?"),
                        Lang.T("Thông báo"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    StaticPool.restartForLanguage = true;   // dùng chung đường khởi động lại của đổi ngôn ngữ
                    this.Close();
                    return;
                }
            }
            icbHome_Click(this.icbTrangChu, null);
        }

        // Cấu hình gửi sự kiện sang VMS (phần mềm xử lý là nơi gửi), cùng quyền với Tùy chọn
        private void icbHT_ChiaSeDuLieu_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.SystemOption)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }

            using (var frm = new STM_KhaiThac_AnNinh.Forms.Setup.General.frmChiaSeDuLieu() { Icon = Icon })
                frm.ShowDialog(this);

            icbHome_Click(this.icbTrangChu, null);
        }

        // Danh sách bộ IO dùng chung (tbl_io_modules), giống menu Khai báo > Bộ IO của CMS-AIS_TT_ThietBi
        private void icbHT_BoIO_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand("device.manage")) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }

            using (var frm = new STM_KhaiThac_AnNinh.Forms.Setup.Devices.frmBoIO())
                frm.ShowDialog(this);

            icbHome_Click(this.icbTrangChu, null);
        }

        private void icbBCTongHop_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.SummaryReportView)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }
            using (var frm = new frmBaoCaoTongHop()) frm.ShowDialog(this);
            icbHome_Click(this.icbTrangChu, null);
        }

        private void icbBCPhanTichVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoAnalysisView)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }
            using (var frm = new frmPhanTichVideo2()) frm.ShowDialog(this);
            icbHome_Click(this.icbTrangChu, null);
        }

        private void icbBCTimNguoi_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ContactSearchView)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }
            using (var frm = new frmTimNguoiTiepXuc()) frm.ShowDialog(this);
            icbHome_Click(this.icbTrangChu, null);
        }

        private void icbHT_TrangThaiThietBi_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.DeviceStatusView)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }
            using (var frm = new frmTrangThaiThietBi()) frm.ShowDialog(this);
            icbHome_Click(this.icbTrangChu, null);
        }

        // Tài liệu API của web báo cáo (Swagger UI), công khai
        private void icbHT_ApiDocs_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            foreach (Form f in panelBaoCao.Controls) { f.Hide(); }

            using (var frm = new STM_KhaiThac_AnNinh.Forms.Setup.General.frmApiDocs() { Icon = Icon })
                frm.ShowDialog(this);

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
                DoorScheduleService.LoadLichMoCuas();

                AppState.configs.UpdateCapNhapThongTin();
            }
            ////load lại lịch mở cửa
            icbHome_Click(this.icbTrangChu, null);

        }

        private void panelTilebar_Click(object sender, EventArgs e)
        {
            btnMaximize_Click(null, null);
        }

        private void icbBCCapNhat_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoBieuDo = false;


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

        private void icbBCBanDoSo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.DigitalMapView)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            AppState.configs.isDangChayBaoCaoBieuDo = false;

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
                f.isFullScreen = false; // nhúng trong màn chính, không phóng toàn màn hình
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

    }
}
