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

            // kiểm tra kết nối PostgreSQL và version CSDL. Phần mềm KHÔNG tự nâng cấp CSDL:
            // chạy "STM_CanhBao.exe --migrate" hoặc các script trong thư mục Migrations để nâng cấp.
            if (configs.OpenDatabase())
            {
                string loiVersion = configs.CheckSchemaVersion();
                if (loiVersion != null)
                    MessageBox.Show(loiVersion + Environment.NewLine + Environment.NewLine + "CSDL cần được nâng cấp trước khi dùng đủ chức năng. Chạy \"" + System.IO.Path.GetFileName(Application.ExecutablePath) + " --migrate\" (bằng tài khoản PostgreSQL có quyền tạo bảng) hoặc nhờ quản trị viên chạy các script trong thư mục Migrations.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
                     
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
            
            // Áp dụng phân quyền ban đầu (nếu chưa đăng nhập thì disable các menu)
            ApplyUserPermissions();
            //if (configs.tuKyThuats.Count > 0)
            //{
            //    if (configs.isPhanMemServer)
            //    {
            //        //for (int i = 0; i < configs.tuKyThuats.Count; i++)

            for (int i = 0; i < configs.tuKyThuats.Count; i++)
            {
                TuKyThuatControl tukythuat = new TuKyThuatControl();
                tukythuat.TuKyThuatObject = configs.tuKyThuats[i];
                flpTrafficeBox.Controls.Add(tukythuat);
              
            }
            for (int i = 0; i < configs.mayTinhs.Count; i++)
            {
                MayTinhControl maytinhGS = new MayTinhControl();
                maytinhGS.MayTinhGSObject = configs.mayTinhs[i];
                flpMayTinhBox.Controls.Add(maytinhGS);

            }

            //configs.thongTinMQTTServer_WebBaoCao.isSuDungMQTT = ;
            //configs.thongTinMQTTServer_WebBaoCao.serverIP = configs.ipMQTTServer;
            //configs.thongTinMQTTServer_WebBaoCao.serverPort = configs.portMQTTServer;
            if (configs.isDaySuKienLenMQTT)
            {
                // mqtt pulisher
                configs.mqtt_publisher_WebBaoCao.ServerIP = configs.ipMQTTServer;
                configs.mqtt_publisher_WebBaoCao.serverPort = configs.portMQTTServer;
                configs.mqtt_publisher_WebBaoCao.Topic = "TuKyThuat01";
                configs.mqtt_publisher_WebBaoCao.Start();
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

        // Phân quyền menu dựa trên quyền của user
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
            if (configs.isKhoiDongLai && DateTime.Now.Minute == 0 && DateTime.Now.Second <= 1)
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
                        // kết nối lại (kết nối lấy từ pool theo từng lệnh nên chỉ cần kiểm tra lại)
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
            // Kiểm tra quyền trước khi mở form
            if (configs.currentUser == null || !configs.currentUser.BaoCaoLog)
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
            configs.LoadTuKyThuat();
            for (int i = 0; i < configs.tuKyThuats.Count; i++)
            {
                TuKyThuatControl tukythuat = new TuKyThuatControl();
                tukythuat.TuKyThuatObject = configs.tuKyThuats[i];
                flpTrafficeBox.Controls.Add(tukythuat);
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
                    MayTinhControl tukythuat = new MayTinhControl();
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
                    configs.mqtt_publisher_WebBaoCao.Stop();

                configs.ioHub.Stop();   // dừng các luồng đọc bộ IO

                Configuration.logger.Information("Stop Application");
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
            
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
            // Kiểm tra quyền trước khi mở form
            if (configs.currentUser == null || !configs.currentUser.QuanLyNguoiDung)
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            frmUsers frm = new frmUsers();
            frm.ShowDialog();
            
            // Reload user list sau khi đóng form (có thể có thay đổi)
            if (configs.currentUser != null)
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
