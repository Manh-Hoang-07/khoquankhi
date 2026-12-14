using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using log4net;
using log4net.Config;
using log4net.Core;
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
            
            AppState.configs.LoadAppSettingFile();
            AppState.configs.LoadDatabaseConfigFile();

            // kiểm tra kết nối PostgreSQL (không kiểm tra version CSDL)
            if (!AppState.configs.OpenDatabase())
                MessageBox.Show("Không kết nối được CSDL PostgreSQL:" + Environment.NewLine + AppState.configs.lastDbError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                     
            if (AppState.configs.isPhanMemServer)
            {
                this.WindowState = FormWindowState.Minimized;
                //notifyIcon1.Visible = true;
                //notifyIcon1.ShowBalloonTip(2000);
                //this.ShowInTaskbar = false;
                //this.Hide();
            }

            AppState.configs.LoadUser();
            AppState.configs.LoadTuKyThuat();
            AppState.configs.LoadMayTinhGiamSat();
            //if (AppState.configs.tuKyThuats.Count > 0)
            //{
            //    if (AppState.configs.isPhanMemServer)
            //    {
            //        //for (int i = 0; i < AppState.configs.tuKyThuats.Count; i++)

            for (int i = 0; i < AppState.configs.tuKyThuats.Count; i++)
            {
                TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                tukythuat.TuKyThuatObject = AppState.configs.tuKyThuats[i];
                flpTrafficeBox.Controls.Add(tukythuat);
              
            }
            for (int i = 0; i < AppState.configs.mayTinhs.Count; i++)
            {
                MayTinhControl_Client maytinhGS = new MayTinhControl_Client();
                maytinhGS.MayTinhGSObject = AppState.configs.mayTinhs[i];
                flpMayTinhBox.Controls.Add(maytinhGS);

            }

            //AppState.configs.thongTinMQTTServer_WebBaoCao.isSuDungMQTT = ;
            //AppState.configs.thongTinMQTTServer_WebBaoCao.serverIP = AppState.configs.ipMQTTServer;
            //AppState.configs.thongTinMQTTServer_WebBaoCao.serverPort = AppState.configs.portMQTTServer;
            if (AppState.configs.isDaySuKienLenMQTT)
            {
                // mqtt pulisher
                AppState.configs.mqtt_Subscriber.ServerIP = AppState.configs.ipMQTTServer;
                AppState.configs.mqtt_Subscriber.serverPort = AppState.configs.portMQTTServer;
                AppState.configs.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewAIEvent;            
                AppState.configs.mqtt_Subscriber.Start();
                for (int i = 0; i < AppState.configs.tuKyThuats.Count; i++)
                {
                    AppState.configs.mqtt_Subscriber.Subscribe("TuKyThuat" + AppState.configs.tuKyThuats[i].MaTu);
                }
                for (int i = 0; i < AppState.configs.mayTinhs.Count; i++)
                {
                    AppState.configs.mqtt_Subscriber.Subscribe("MayTinh" + AppState.configs.mayTinhs[i].MaSo);
                }
            }
            ApplyUserPermissions();
        }
        private void Mqtt_Subscriber_NewAIEvent(object sender, string topic, string data)
        {
            try
            {
                if (topic.Contains("TuKyThuat"))
                {
                    for (int i = 0; i < AppState.configs.tuKyThuats.Count; i++)
                    {
                        if (topic == "TuKyThuat" + AppState.configs.tuKyThuats[i].MaTu)
                        {
                            AppState.configs.tuKyThuats[i].listDataMQTT.Enqueue(data);
                        }
                        AppState.configs.mqtt_Subscriber.Subscribe("TuKyThuat" + AppState.configs.tuKyThuats[i].MaTu);
                    }
                }
                else if (topic.Contains("MayTinh"))
                {
                    for (int i = 0; i < AppState.configs.mayTinhs.Count; i++)
                    {
                        if (topic == "MayTinh" + AppState.configs.mayTinhs[i].MaSo)
                        {
                            AppState.configs.mayTinhs[i].listDataMQTT.Enqueue(data);
                        }
                        AppState.configs.mqtt_Subscriber.Subscribe("MayTinh" + AppState.configs.mayTinhs[i].MaSo);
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
                AppLog.Add(LogType.Info, LogModule.UI, "Login", data: new { currentUserName = AppState.configs.currentUser.Name });
                ApplyUserPermissions();
            }

            if (AppState.configs.currentUser != null)
            {
                btndangNhap.Enabled = false;
                btndangXuat.Enabled = true;
                ApplyUserPermissions();
            }
            else
            {
                btndangNhap.Enabled = true;
                btndangXuat.Enabled = msReport.Enabled = miKhaiBao.Enabled = false;
                miQuanLyNguoiDung.Enabled = miOption.Enabled = false;
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            btndangNhap.Enabled = true;
            btndangXuat.Enabled = msReport.Enabled = miKhaiBao.Enabled = false;
            miQuanLyNguoiDung.Enabled = miOption.Enabled = miDoiMatKhau.Enabled = false;

            //panelBaoCao.Controls.Clear();
            tsUserName.Text = "Chưa đăng nhập";
            AppState.configs.currentUser = null;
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

            if (AppState.configs.currentUser != null)
            {
                tsUserName.Text = "Xin chào: " + AppState.configs.currentUser.Name;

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
            //    if (5 * countAddTuKyThuat <= AppState.configs.tuKyThuats.Count)
            //    {
            //        //for (int i = 0; i < AppState.configs.tuKyThuats.Count; i++)
            //        for (int i = 5 * countAddTuKyThuat - 5; i < 5 * countAddTuKyThuat; i++)
            //        {
            //            TuKyThuatControl tukythuat = new TuKyThuatControl();
            //            tukythuat.TuKyThuatObject = AppState.configs.tuKyThuats[i];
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
                    if (!AppState.configs.IsDatabaseConnected())
                    {
                        countKetNoiLaiDatabase++;
                        // kết nối lại
                        AppState.configs.OpenDatabase();
                    }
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
            if (AppState.configs.currentUser == null || !AppState.configs.currentUser.Has("device_alert_report.view"))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmBaoCaoCanhBao frm = new frmBaoCaoCanhBao();
            frm.ShowDialog();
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
            AppState.configs.LoadTuKyThuat();
            for (int i = 0; i < AppState.configs.tuKyThuats.Count; i++)
            {
                TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                tukythuat.TuKyThuatObject = AppState.configs.tuKyThuats[i];
                flpTrafficeBox.Controls.Add(tukythuat);
                if (AppState.configs.isDaySuKienLenMQTT)
                    AppState.configs.mqtt_Subscriber.Subscribe("TuKyThuat" + AppState.configs.tuKyThuats[i].MaTu);
            }
        }

        private void miMayTinhCanGiamSat_Click(object sender, EventArgs e)
        {
            frmMayTinhGiamSats frm = new frmMayTinhGiamSats();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                flpMayTinhBox.Controls.Clear();
                AppState.configs.LoadMayTinhGiamSat();
                for (int i = 0; i < AppState.configs.mayTinhs.Count; i++)
                {
                    MayTinhControl_Client tukythuat = new MayTinhControl_Client();
                    tukythuat.MayTinhGSObject = AppState.configs.mayTinhs[i];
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
                    AppState.configs.mqtt_Subscriber.Stop();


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
            if (AppState.configs.currentUser == null || !AppState.configs.currentUser.Has("system.option"))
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
                if (AppState.configs.currentUser == null || !AppState.configs.currentUser.Has("user.manage"))
                {
                    MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra kết nối database trước khi mở form
                if (!AppState.configs.IsDatabaseConnected())
                {
                    try
                    {
                        AppState.configs.OpenDatabase();
                    }
                    catch (Exception dbEx)
                    {
                        MessageBox.Show("Không thể kết nối đến cơ sở dữ liệu!\n\nChi tiết: " + dbEx.Message, 
                            "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        AppLog.Add(LogType.Error, LogModule.UI, "Database connection error in miQuanLyNguoiDung_Click", data: new { dbEx = dbEx.ToString() });
                        return;
                    }
                }

                frmUsers frm = new frmUsers();
                frm.ShowDialog();

                // Reload user list sau khi đóng form (có thể có thay đổi)
                if (AppState.configs.currentUser != null)
                {
                    try
                    {
                        AppState.configs.LoadUser();
                        // Cập nhật lại currentUser sau khi reload
                        User updatedUser = AppState.configs.users.GetUserByID(AppState.configs.currentUser.ID);
                        if (updatedUser != null)
                        {
                            AppState.configs.currentUser = updatedUser;
                            ApplyUserPermissions();
                        }
                    }
                    catch (Exception reloadEx)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Error reloading user after closing frmUsers", data: new { reloadEx = reloadEx.ToString() });
                        MessageBox.Show("Có lỗi xảy ra khi tải lại thông tin người dùng.\n\nChi tiết: " + reloadEx.Message, 
                            "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Error in miQuanLyNguoiDung_Click", ex);
                MessageBox.Show("Đã xảy ra lỗi khi mở form quản lý người dùng!\n\nChi tiết: " + ex.Message, 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ApplyUserPermissions()
        {
            if (AppState.configs.currentUser == null)
            {
                // Không có user đăng nhập - disable tất cả
                btndangNhap.Enabled = true;
                btndangXuat.Enabled = false;
                msReport.Enabled = false;
                miKhaiBao.Enabled = false;
                miQuanLyNguoiDung.Enabled = false;
                miOption.Enabled = false;
                miDoiMatKhau.Enabled = false;
                return;
            }

            User user = AppState.configs.currentUser;

            // Đăng nhập/Đăng xuất luôn enable khi đã đăng nhập
            btndangNhap.Enabled = false;
            btndangXuat.Enabled = true;

            // Đổi mật khẩu - enable cho tất cả user đã đăng nhập
            miDoiMatKhau.Enabled = true;

            // Chức năng không có quyền thì ẩn hẳn
            miQuanLyNguoiDung.Enabled = miOption.Enabled = msReport.Enabled = miKhaiBao.Enabled = true;
            miQuanLyNguoiDung.Visible = user.Has("user.manage");
            miOption.Visible = user.Has("system.option");
            msReport.Visible = user.Has("device_alert_report.view");
            miKhaiBao.Visible = user.Has("device.manage");
        }
        private void miDoiMatKhau_Click(object sender, EventArgs e)
        {
            // Kiểm tra currentUser
            if (AppState.configs.currentUser == null)
            {
                MessageBox.Show("Bạn chưa đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmDoiMatKhau frm = new frmDoiMatKhau();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Reload user để đồng bộ dữ liệu
                AppState.configs.LoadUser();
                User updatedUser = AppState.configs.users.GetUserByID(AppState.configs.currentUser.ID);
                if (updatedUser != null)
                {
                    AppState.configs.currentUser = updatedUser;
                }
            }
        }
    }
}
