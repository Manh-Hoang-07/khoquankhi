using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using AutoUpdaterDotNET;
using System.Security.Cryptography;
using STM_CanhBao.Core;
using STM_CanhBao.Forms.Admin;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Controls.Devices;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Forms.Reports.Security;
using STM_CanhBao.Forms.Setup.Devices;
using STM_CanhBao.Forms.Setup.General;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Security;
using STM_CanhBao.Core.Services;
using STM_CanhBao.Core.Startup;

namespace STM_CanhBao.Forms.Main
{
    public partial class MainForm : Form
    {
        //// main window size and position
        //public Point mainWindowLocation = new Point(0, 0);
        //public Size mainWindowSize = new Size(1920, 1080);
        // Configuration.logger
        //private ILog Configuration.logger = LogManager.GetConfiguration.logger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public MainForm()
        {
            InitializeComponent();
        }

        //private TuKyThuat[] ucoutdoorBox;
        private void MainForm_Load(object sender, EventArgs e)
        {        
            // thông tin hiển thị đè qua about.txt; key vắng mặt thì giữ text thiết kế sẵn
            if (StaticPool.coMainFormTitle) this.Text = StaticPool.MainFormTitle;
            if (StaticPool.coSystemDescription) labelWelcome.Text = StaticPool.SystemDescription;

            AppState.configs.LoadAppSettingFile();
            if (AppState.configs.isPhanMemServer)
            {
                this.WindowState = FormWindowState.Minimized;
                //notifyIcon1.Visible = true;
                //notifyIcon1.ShowBalloonTip(2000);
                //this.ShowInTaskbar = false;
                //this.Hide();
            }

            AccessManager.LoadUser();
            CabinetService.LoadTuKyThuat();
            ComputerService.LoadMayTinhGiamSat();
            //if (CabinetService.tuKyThuats.Count > 0)
            //{
            //    if (AppState.configs.isPhanMemServer)
            //    {
            //        //for (int i = 0; i < CabinetService.tuKyThuats.Count; i++)

            for (int i = 0; i < CabinetService.tuKyThuats.Count; i++)
            {
                TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                tukythuat.TuKyThuatObject = CabinetService.tuKyThuats[i];
                flpTrafficeBox.Controls.Add(tukythuat);
              
            }
            for (int i = 0; i < ComputerService.mayTinhs.Count; i++)
            {
                MayTinhControl_Client maytinhGS = new MayTinhControl_Client();
                maytinhGS.MayTinhGSObject = ComputerService.mayTinhs[i];
                flpMayTinhBox.Controls.Add(maytinhGS);

            }

            //AppState.configs.thongTinMQTTServer_WebBaoCao.isSuDungMQTT = ;
            //AppState.configs.thongTinMQTTServer_WebBaoCao.serverIP = AppState.configs.ipMQTTServer;
            //AppState.configs.thongTinMQTTServer_WebBaoCao.serverPort = AppState.configs.portMQTTServer;
            if (AppState.configs.isDaySuKienLenMQTT)
            {
                // mqtt pulisher
                var mqtt = STM_CanhBao.Core.Stores.ConnectionStore.LoadMqtt();
                if (mqtt == null || string.IsNullOrWhiteSpace(mqtt.Host))
                    AppLog.Add(LogType.Warning, LogModule.UI, "Đã bật sự kiện thời gian thực nhưng chưa nhập máy chủ MQTT trong Cấu hình kết nối");
                else
                {
                    AppState.mqtt_Subscriber.ServerIP = mqtt.Host;
                    AppState.mqtt_Subscriber.serverPort = mqtt.Port;
                    AppState.mqtt_Subscriber.ServerUserName = mqtt.Username;
                    AppState.mqtt_Subscriber.ServerPassword = STM_CanhBao.Core.Stores.ConnectionStore.Unprotect(mqtt.Password);
                    AppState.mqtt_Subscriber.UseTls = mqtt.UseTls;
                }
                AppState.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewAIEvent;            
                if (mqtt != null && !string.IsNullOrWhiteSpace(mqtt.Host)) AppState.mqtt_Subscriber.Start();
                for (int i = 0; i < CabinetService.tuKyThuats.Count; i++)
                {
                    AppState.mqtt_Subscriber.Subscribe("TuKyThuat" + CabinetService.tuKyThuats[i].MaTu);
                }
                for (int i = 0; i < ComputerService.mayTinhs.Count; i++)
                {
                    AppState.mqtt_Subscriber.Subscribe("MayTinh" + ComputerService.mayTinhs[i].MaSo);
                }
            }
            ApplyUserPermissions();
        }
        private void Mqtt_Subscriber_NewAIEvent(object sender, string topic, string data)
        {
            // chỉ đưa bản tin vào hàng đợi của đúng máy/tủ; subscribe đã làm một lần lúc khởi động,
            // subscribe lại ở đây là dư thừa và tốn round-trip mỗi tin nhắn
            try
            {
                if (topic.StartsWith("TuKyThuat"))
                {
                    for (int i = 0; i < CabinetService.tuKyThuats.Count; i++)
                    {
                        if (topic == "TuKyThuat" + CabinetService.tuKyThuats[i].MaTu)
                        {
                            CabinetService.tuKyThuats[i].listDataMQTT.Enqueue(data);
                            break;
                        }
                    }
                }
                else if (topic.StartsWith("MayTinh"))
                {
                    for (int i = 0; i < ComputerService.mayTinhs.Count; i++)
                    {
                        if (topic == "MayTinh" + ComputerService.mayTinhs[i].MaSo)
                        {
                            ComputerService.mayTinhs[i].listDataMQTT.Enqueue(data);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong Mqtt_Subscriber_NewAIEvent", ex);
            }
        }
        // create directory
        private bool CreateDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                return true;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong CreateDirectory", ex);
            }
            return false;
        }


        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                AppLog.Add(LogType.Info, LogModule.UI, "Login", data: new { currentUserName = AccessManager.currentUser.Name });
                ApplyUserPermissions();
            }

            if (AccessManager.currentUser != null)
            {
                btndangNhap.Enabled = false;
                btndangXuat.Enabled = true;
                ApplyUserPermissions();
            }
            else
            {
                btndangNhap.Enabled = true;
                btndangXuat.Enabled = false;
                ApplyUserPermissions();
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            btndangNhap.Enabled = true;
            btndangXuat.Enabled = false;

            //panelBaoCao.Controls.Clear();
            tsUserName.Text = "Chưa đăng nhập";
            AccessManager.currentUser = null;
            ApplyUserPermissions();
            //frmLogin frm = new frmLogin();
            //frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        int databaseReconnectIndex = 0;
        int countAddTuKyThuat = 0;
        int countTG = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            //khoi dong lai may tinh lúc 0 giờ
            if (AppState.configs.isKhoiDongLai && DateTime.Now.Hour == 0 && DateTime.Now.Minute == 0 && DateTime.Now.Second <= 1)
            {
                //restartApp();
                Application.Restart();
            }

            if (AccessManager.currentUser != null)
            {
                tsUserName.Text = "Xin chào: " + AccessManager.currentUser.Name;

            }
            else
            {
                tsUserName.Text = "Chưa đăng nhập";

            }
            //countTG++;
            //if (countTG >= 10)
            //{
            //    countTG = 0;
            //    countAddTuKyThuat++;
            //    if (5 * countAddTuKyThuat <= CabinetService.tuKyThuats.Count)
            //    {
            //        //for (int i = 0; i < CabinetService.tuKyThuats.Count; i++)
            //        for (int i = 5 * countAddTuKyThuat - 5; i < 5 * countAddTuKyThuat; i++)
            //        {
            //            TuKyThuatControl tukythuat = new TuKyThuatControl();
            //            tukythuat.TuKyThuatObject = CabinetService.tuKyThuats[i];
            //            flpTrafficeBox.Controls.Add(tukythuat);
            //        }
            //    }
            //}

            databaseReconnectIndex++;
            if(databaseReconnectIndex >= 10)
            {
                databaseReconnectIndex = 0;
                if (!databaseWorker.IsBusy)
                    databaseWorker.RunWorkerAsync();
            }    
        }


        private void lblClose_Click(object sender, EventArgs e)
        {
            btnClose_Click(null, null);
        }


        private void timerCheckSolution_Tick(object sender, EventArgs e)
        {
           
        }

        private void panelDisplay1_Paint(object sender, PaintEventArgs e)
        {

        }

        bool isRestartApp = false;
        private void restartApp()
        {
            try
            {
                if (!isRestartApp)
                {
                    isRestartApp = true;
                    Application.Restart();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong restartApp", ex);
            }
        }


        int countKetNoiLaiDatabase = 0; //neu bien nay >=5 thi restart may tinh
        private void databaseWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    bool connected = AppState.Database.IsConnected();
                    if (!connected)
                    {
                        countKetNoiLaiDatabase++;
                        // ghi log lý do; kết nối lấy từ pool theo từng lệnh nên không phải mở lại
                        AppState.Database.CheckConnection();
                    }
                    if (IsHandleCreated && !isDongPhanMem)
                        BeginInvoke((Action)(() => DatabaseStartup.ReportConnection(connected)));
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi Reconnect Database", ex);
            }
        }

        private void miConfig_Click(object sender, EventArgs e)
        {
            frmOption frm = new frmOption();
            frm.ShowDialog();
        }

        private void miTuKyThuat_Click(object sender, EventArgs e)
        {
            
        }

        private void miExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void msReport_Click(object sender, EventArgs e)
        {
            if (AccessManager.currentUser == null || !AccessManager.currentUser.Has("device_alert_report.view"))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmBaoCaoCanhBao frm = new frmBaoCaoCanhBao();
            frm.ShowDialog();
        }

        private void UserGuideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var help = new STM_CanhBao.Forms.Help.HelpForm())
            {
                help.ShowDialog(this);
            }
        }

        private void giớiThiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAbout frm = new frmAbout();
            frm.ShowDialog();
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //if (this.WindowState == FormWindowState.Minimized)
            //{
            //    this.Show();

            //    this.WindowState = FormWindowState.Normal;
            //    this.Activate();
            //    notifyIcon1.Visible = false;
            //    this.ShowInTaskbar = true;
            //}
        }

        private void MainForm_SizeChanged(object sender, EventArgs e)
        {            
            //if (this.WindowState == FormWindowState.Minimized)
            //{
            //    notifyIcon1.Visible = true;
            //    notifyIcon1.ShowBalloonTip(2000);
            //    this.ShowInTaskbar = false;
            //    this.Hide();
            //}
            //else
            //    notifyIcon1.Visible = false;           
        }

        private void miTuKyThuat_Click_1(object sender, EventArgs e)
        {
            frmTuKyThuats frm = new frmTuKyThuats();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                ReloadTuKyThuatControls();
            }
        }

        private void miBoIO_Click(object sender, EventArgs e)
        {
            frmBoIO frm = new frmBoIO();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                ReloadTuKyThuatControls();
            }
        }

        // Nạp lại bộ IO + tủ kỹ thuật từ CSDL rồi vẽ lại các ô tủ (giải phóng ô cũ để dừng timer của chúng)
        private void ReloadTuKyThuatControls()
        {
            foreach (Control c in flpTrafficeBox.Controls.Cast<Control>().ToList())
                c.Dispose();
            flpTrafficeBox.Controls.Clear();
            CabinetService.LoadTuKyThuat();
            for (int i = 0; i < CabinetService.tuKyThuats.Count; i++)
            {
                TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                tukythuat.TuKyThuatObject = CabinetService.tuKyThuats[i];
                flpTrafficeBox.Controls.Add(tukythuat);
                if (AppState.configs.isDaySuKienLenMQTT)
                    AppState.mqtt_Subscriber.Subscribe("TuKyThuat" + CabinetService.tuKyThuats[i].MaTu);
            }
        }

        private void miMayTinhCanGiamSat_Click(object sender, EventArgs e)
        {
            frmMayTinhGiamSats frm = new frmMayTinhGiamSats();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                flpMayTinhBox.Controls.Clear();
                ComputerService.LoadMayTinhGiamSat();
                for (int i = 0; i < ComputerService.mayTinhs.Count; i++)
                {
                    MayTinhControl_Client tukythuat = new MayTinhControl_Client();
                    tukythuat.MayTinhGSObject = ComputerService.mayTinhs[i];
                    flpMayTinhBox.Controls.Add(tukythuat);
                }
            }
        }

        bool isDongPhanMem = false;
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                isDongPhanMem = true;
                // stop update status
                timer1.Stop();
                databaseWorker.CancelAsync();

                if (AppState.configs.isDaySuKienLenMQTT)
                    AppState.mqtt_Subscriber.Stop();


                AppLog.Add(LogType.Info, LogModule.UI, "Stop Application");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong MainForm_FormClosing", ex);
            }
            
        }

        private void optoinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOption frm = new frmOption();
            frm.ShowDialog();
        }

        private void miOption_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền trước khi mở form
            if (AccessManager.currentUser == null || !AccessManager.currentUser.Has("system.option"))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmOption frm = new frmOption();
            frm.ShowDialog();
        }

        private void miQuanLyNguoiDung_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra quyền trước khi mở form
                if (AccessManager.currentUser == null || !AccessManager.currentUser.Has("user.manage"))
                {
                    MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra kết nối database trước khi mở form
                if (!AppState.Database.IsConnected())
                {
                    try
                    {
                        AppState.Database.CheckConnection();
                    }
                    catch (Exception dbEx)
                    {
                        MessageBox.Show("Không thể kết nối đến cơ sở dữ liệu!\n\nChi tiết: " + UserError.Text(dbEx), 
                            "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        AppLog.Add(LogType.Error, LogModule.UI, "Database connection error in miQuanLyNguoiDung_Click", data: new { dbEx = dbEx.ToString() });
                        return;
                    }
                }

                frmUsers frm = new frmUsers();
                frm.ShowDialog();

                // Reload user list sau khi đóng form (có thể có thay đổi)
                if (AccessManager.currentUser != null)
                {
                    try
                    {
                        AccessManager.LoadUser();
                        // Cập nhật lại currentUser sau khi reload
                        User updatedUser = AccessManager.users.GetUserByID(AccessManager.currentUser.ID);
                        if (updatedUser != null)
                        {
                            AccessManager.currentUser = updatedUser;
                            ApplyUserPermissions();
                        }
                    }
                    catch (Exception reloadEx)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Error reloading user after closing frmUsers", data: new { reloadEx = reloadEx.ToString() });
                        MessageBox.Show("Có lỗi xảy ra khi tải lại thông tin người dùng.\n\nChi tiết: " + UserError.Text(reloadEx), 
                            "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Error in miQuanLyNguoiDung_Click", ex);
                MessageBox.Show("Đã xảy ra lỗi khi mở form quản lý người dùng!\n\nChi tiết: " + UserError.Text(ex), 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ApplyUserPermissions()
        {
            if (AccessManager.currentUser == null)
            {
                // Không có user đăng nhập - disable tất cả
                btndangNhap.Enabled = true;
                btndangXuat.Enabled = false;
                // chưa đăng nhập: ẩn các menu cần quyền
                msReport.Visible = false;
                miKhaiBao.Visible = false;
                miQuanLyNguoiDung.Visible = false;
                miOption.Visible = false;
                miDoiMatKhau.Enabled = false;
                return;
            }

            User user = AccessManager.currentUser;

            // Đăng nhập/Đăng xuất luôn enable khi đã đăng nhập
            btndangNhap.Enabled = false;
            btndangXuat.Enabled = true;

            // Đổi mật khẩu - enable cho tất cả user đã đăng nhập
            miDoiMatKhau.Enabled = true;

            // Chức năng không có quyền thì ẩn hẳn
            miQuanLyNguoiDung.Enabled = miOption.Enabled = msReport.Enabled = true;
            miQuanLyNguoiDung.Visible = user.Has("user.manage");
            miOption.Visible = user.Has("system.option");
            msReport.Visible = user.Has("device_alert_report.view");
            // Khai báo thiết bị chỉ làm ở máy chủ: máy trạm không hiện menu Khai báo
            miKhaiBao.Visible = false;
        }
        private void miDoiMatKhau_Click(object sender, EventArgs e)
        {
            // Kiểm tra currentUser
            if (AccessManager.currentUser == null)
            {
                MessageBox.Show("Bạn chưa đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmDoiMatKhau frm = new frmDoiMatKhau();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Reload user để đồng bộ dữ liệu
                AccessManager.LoadUser();
                User updatedUser = AccessManager.users.GetUserByID(AccessManager.currentUser.ID);
                if (updatedUser != null)
                {
                    AccessManager.currentUser = updatedUser;
                }
            }
        }
    }
}
