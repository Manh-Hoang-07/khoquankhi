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

namespace STM_CanhBao
{
    public partial class MainForm : Form
    {
        //// main window size and position
        //public Point mainWindowLocation = new Point(0, 0);
        //public Size mainWindowSize = new Size(1920, 1080);
        public static Configuration configs = new Configuration();
        // Configuration.logger
        //private ILog Configuration.logger = LogManager.GetConfiguration.logger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public MainForm()
        {
            InitializeComponent();
        }

        //private TuKyThuat[] ucoutdoorBox;
        private void MainForm_Load(object sender, EventArgs e)
        {        
            
            configs.LoadAppSettingFile();
            configs.LoadDatabaseConfigFile();

            // kiểm tra kết nối PostgreSQL và version CSDL. Client KHÔNG tự nâng cấp CSDL: chạy "STM_CanhBao.exe --migrate" của STM_CanhBao_Server.
            if (configs.OpenDatabase())
            {
                string loiVersion = configs.CheckSchemaVersion();
                if (loiVersion != null)
                    MessageBox.Show(loiVersion + Environment.NewLine + Environment.NewLine + "Hãy nâng cấp CSDL bằng STM_CanhBao_Server (STM_CanhBao.exe --migrate, tài khoản PostgreSQL có quyền tạo bảng) trước khi dùng Client.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
                MessageBox.Show("Không kết nối được CSDL PostgreSQL:" + Environment.NewLine + configs.lastDbError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                     
            if (configs.isPhanMemServer)
            {
                this.WindowState = FormWindowState.Minimized;
                //notifyIcon1.Visible = true;
                //notifyIcon1.ShowBalloonTip(2000);
                //this.ShowInTaskbar = false;
                //this.Hide();
            }

            configs.LoadUser();
            configs.LoadTuKyThuat();
            configs.LoadMayTinhGiamSat();
            //if (configs.tuKyThuats.Count > 0)
            //{
            //    if (configs.isPhanMemServer)
            //    {
            //        //for (int i = 0; i < configs.tuKyThuats.Count; i++)

            for (int i = 0; i < configs.tuKyThuats.Count; i++)
            {
                TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                tukythuat.TuKyThuatObject = configs.tuKyThuats[i];
                flpTrafficeBox.Controls.Add(tukythuat);
              
            }
            for (int i = 0; i < configs.mayTinhs.Count; i++)
            {
                MayTinhControl_Client maytinhGS = new MayTinhControl_Client();
                maytinhGS.MayTinhGSObject = configs.mayTinhs[i];
                flpMayTinhBox.Controls.Add(maytinhGS);

            }

            //configs.thongTinMQTTServer_WebBaoCao.isSuDungMQTT = ;
            //configs.thongTinMQTTServer_WebBaoCao.serverIP = configs.ipMQTTServer;
            //configs.thongTinMQTTServer_WebBaoCao.serverPort = configs.portMQTTServer;
            if (configs.isDaySuKienLenMQTT)
            {
                // mqtt pulisher
                configs.mqtt_Subscriber.ServerIP = configs.ipMQTTServer;
                configs.mqtt_Subscriber.serverPort = configs.portMQTTServer;
                configs.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewAIEvent;            
                configs.mqtt_Subscriber.Start();
                for (int i = 0; i < configs.tuKyThuats.Count; i++)
                {
                    MainForm.configs.mqtt_Subscriber.Subscribe("TuKyThuat" + configs.tuKyThuats[i].MaTu);
                }
                for (int i = 0; i < configs.mayTinhs.Count; i++)
                {
                    MainForm.configs.mqtt_Subscriber.Subscribe("MayTinh" + configs.mayTinhs[i].MaSo);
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
                    for (int i = 0; i < configs.tuKyThuats.Count; i++)
                    {
                        if (topic == "TuKyThuat" + configs.tuKyThuats[i].MaTu)
                        {
                            configs.tuKyThuats[i].listDataMQTT.Enqueue(data);
                        }
                        MainForm.configs.mqtt_Subscriber.Subscribe("TuKyThuat" + configs.tuKyThuats[i].MaTu);
                    }
                }
                else if (topic.Contains("MayTinh"))
                {
                    for (int i = 0; i < configs.mayTinhs.Count; i++)
                    {
                        if (topic == "MayTinh" + configs.mayTinhs[i].MaSo)
                        {
                            configs.mayTinhs[i].listDataMQTT.Enqueue(data);
                        }
                        MainForm.configs.mqtt_Subscriber.Subscribe("MayTinh" + configs.mayTinhs[i].MaSo);
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
            }
            return false;
        }


        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Configuration.logger.Information("Login: " + MainForm.configs.currentUser.Name);
                ApplyUserPermissions();
            }

            if (configs.currentUser != null)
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
            configs.currentUser = null;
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
            if (configs.isKhoiDongLai && DateTime.Now.Hour == 0 && DateTime.Now.Minute == 0 && DateTime.Now.Second <= 1)
            {
                //restartApp();
                Application.Restart();
            }

            if (configs.currentUser != null)
            {
                tsUserName.Text = "Xin chào: " + configs.currentUser.Name;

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
            //    if (5 * countAddTuKyThuat <= configs.tuKyThuats.Count)
            //    {
            //        //for (int i = 0; i < configs.tuKyThuats.Count; i++)
            //        for (int i = 5 * countAddTuKyThuat - 5; i < 5 * countAddTuKyThuat; i++)
            //        {
            //            TuKyThuatControl tukythuat = new TuKyThuatControl();
            //            tukythuat.TuKyThuatObject = configs.tuKyThuats[i];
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
                Configuration.logger.Error(ex.ToString());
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
                    if (!configs.IsDatabaseConnected())
                    {
                        countKetNoiLaiDatabase++;
                        // kết nối lại
                        configs.OpenDatabase();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Reconnect Database: " + ex.ToString());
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
            configs.LoadTuKyThuat();
            for (int i = 0; i < configs.tuKyThuats.Count; i++)
            {
                TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                tukythuat.TuKyThuatObject = configs.tuKyThuats[i];
                flpTrafficeBox.Controls.Add(tukythuat);
                if (configs.isDaySuKienLenMQTT)
                    configs.mqtt_Subscriber.Subscribe("TuKyThuat" + configs.tuKyThuats[i].MaTu);
            }
        }

        private void miMayTinhCanGiamSat_Click(object sender, EventArgs e)
        {
            frmMayTinhGiamSats frm = new frmMayTinhGiamSats();
            frm.ShowDialog();
            if (frm.isCoThayDoi)
            {
                flpMayTinhBox.Controls.Clear();
                configs.LoadMayTinhGiamSat();
                for (int i = 0; i < configs.mayTinhs.Count; i++)
                {
                    MayTinhControl_Client tukythuat = new MayTinhControl_Client();
                    tukythuat.MayTinhGSObject = configs.mayTinhs[i];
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

                if (configs.isDaySuKienLenMQTT)
                    configs.mqtt_Subscriber.Stop();


                Configuration.logger.Information("Stop Application");
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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
            if (configs.currentUser == null || !configs.currentUser.CauHinhHeThong)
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
                if (configs.currentUser == null || !configs.currentUser.QuanLyNguoiDung)
                {
                    MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra kết nối database trước khi mở form
                if (!configs.IsDatabaseConnected())
                {
                    try
                    {
                        configs.OpenDatabase();
                    }
                    catch (Exception dbEx)
                    {
                        MessageBox.Show("Không thể kết nối đến cơ sở dữ liệu!\n\nChi tiết: " + dbEx.Message, 
                            "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Configuration.logger.Error("Database connection error in miQuanLyNguoiDung_Click: " + dbEx.ToString());
                        return;
                    }
                }

                frmUsers frm = new frmUsers();
                frm.ShowDialog();

                // Reload user list sau khi đóng form (có thể có thay đổi)
                if (configs.currentUser != null)
                {
                    try
                    {
                        configs.LoadUser();
                        // Cập nhật lại currentUser sau khi reload
                        User updatedUser = configs.users.GetUserByID(configs.currentUser.ID);
                        if (updatedUser != null)
                        {
                            configs.currentUser = updatedUser;
                            ApplyUserPermissions();
                        }
                    }
                    catch (Exception reloadEx)
                    {
                        Configuration.logger.Error("Error reloading user after closing frmUsers: " + reloadEx.ToString());
                        MessageBox.Show("Có lỗi xảy ra khi tải lại thông tin người dùng.\n\nChi tiết: " + reloadEx.Message, 
                            "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Error in miQuanLyNguoiDung_Click: " + ex.ToString());
                MessageBox.Show("Đã xảy ra lỗi khi mở form quản lý người dùng!\n\nChi tiết: " + ex.Message, 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ApplyUserPermissions()
        {
            if (configs.currentUser == null)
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

            User user = configs.currentUser;

            // Đăng nhập/Đăng xuất luôn enable khi đã đăng nhập
            btndangNhap.Enabled = false;
            btndangXuat.Enabled = true;

            // Đổi mật khẩu - enable cho tất cả user đã đăng nhập
            miDoiMatKhau.Enabled = true;

            // Quản lý người dùng - chỉ enable nếu có quyền QuanLyNguoiDung
            miQuanLyNguoiDung.Enabled = user.QuanLyNguoiDung;

            // Cấu hình hệ thống - chỉ enable nếu có quyền CauHinhHeThong
            miOption.Enabled = user.CauHinhHeThong;

            // Báo cáo - chỉ enable nếu có quyền BaoCaoLog
            msReport.Enabled = user.BaoCaoLog;

            // Khai báo - enable cho tất cả user đã đăng nhập
            miKhaiBao.Enabled = true;
        }
        private void miDoiMatKhau_Click(object sender, EventArgs e)
        {
            // Kiểm tra currentUser
            if (configs.currentUser == null)
            {
                MessageBox.Show("Bạn chưa đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmDoiMatKhau frm = new frmDoiMatKhau();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Reload user để đồng bộ dữ liệu
                configs.LoadUser();
                User updatedUser = configs.users.GetUserByID(configs.currentUser.ID);
                if (updatedUser != null)
                {
                    configs.currentUser = updatedUser;
                }
            }
        }
    }
}
