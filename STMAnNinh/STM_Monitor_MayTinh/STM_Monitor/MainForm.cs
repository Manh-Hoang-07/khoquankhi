using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Net.NetworkInformation; //Include this
using Rebex.Net;
using Rebex.Net.Servers;
using Rebex.Security.Certificates;
using System.Threading.Tasks;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Xml;
using Newtonsoft.Json;
using Serilog.Core;
using System.Net;
using System.Security.Policy;
using System.Threading;
using RestSharp.Authenticators.Digest;
using RestSharp;
using Nest;
using SilverSea.Registration;

//using PowershellShowcase;

namespace STM_Monitor
{
    public partial class MainForm : Form
    {
        public static Configuration configs = new Configuration();

        // logger
        public bool IsStarted;
        public FileServer Server = new FileServer();
        public ElasticClient clientES = null;

        // constructor
        public MainForm()
        {
            InitializeComponent();
        }

        // load
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                lblXoaFileVideo.Text = "...";
                Environment.CurrentDirectory = Application.StartupPath;

                configs.LoadDatabaseConfigFile();
                configs.LoadSetting();

                configs.connectionDD.ServerName = MainForm.configs.databaseServerName;
                configs.connectionDD.DatabaseName = MainForm.configs.databaseName;
                configs.connectionDD.Authentication = MainForm.configs.databaseAuthentication;
                configs.connectionDD.UserName = MainForm.configs.databaseUserName;
                configs.connectionDD.Password = MainForm.configs.databasePassword;
                configs.connectionDD.EnableMARS = true;
                // cập nhật trạng thái CSDL
                tsMainDatabaseStatus.Text = "CSDL: " + configs.databaseServerName + "\\" + MainForm.configs.databaseName;
                Task.Run(() => KetNoiSQL());

                if (configs.isSetDoPhanGiai && File.Exists("\\SetDoPhanGiai\\SetDoPhanGiai.bat"))
                {
                    int h = Screen.PrimaryScreen.Bounds.Height;
                    int w = Screen.PrimaryScreen.Bounds.Width;
                    if (h != configs.chieuCao || w != configs.chieuRong)
                    {
                        //MyTactics.blogspot.com.NewResolution n = new MyTactics.blogspot.com.NewResolution(configs.chieuRong, configs.chieuCao);
                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.FileName = "\\SetDoPhanGiai\\SetDoPhanGiai.bat";
                        proc.Start();
                    }
                }

                lblIPMay.Text = "IP " + configs.IPMayTinh;
                lblTenMayTinh.Text = configs.TenMayTinh;
                #region tính lịch khởi động
                if (configs.isTuDongKhoiDongLaiMayTinh)
                {
                    DateTime ngayGioKDL = DateTime.Now;
                    int giaTriBatDau = 0;
                    if (DateTime.Now > configs.gioKhoiDongLai)
                        giaTriBatDau = 1;

                    for (int i = giaTriBatDau; i < 8; i++)
                    {
                        //kiem tra ngày
                        if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Sunday" && configs.ngayKhoiDongLai[6])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Monday" && configs.ngayKhoiDongLai[0])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Tuesday" && configs.ngayKhoiDongLai[1])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Wednesday" && configs.ngayKhoiDongLai[2])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Thursday" && configs.ngayKhoiDongLai[3])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Friday" && configs.ngayKhoiDongLai[4])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Saturday" && configs.ngayKhoiDongLai[5])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                    }
                    ngayGioKDL = new DateTime(ngayGioKDL.Year, ngayGioKDL.Month, ngayGioKDL.Day, configs.gioKhoiDongLai.Hour, configs.gioKhoiDongLai.Minute, configs.gioKhoiDongLai.Second);
                    lblLichKhoiDong.Text = "Lịch khởi động lại máy tính tiếp theo: " + ngayGioKDL.ToString("dd/MM/yyyy HH:mm:ss");
                }
                else
                    lblLichKhoiDong.Text = "Lịch khởi động lại máy tính tiếp theo: Không có";
                #endregion

                #region tính lịch auto backup ElasticSearch
                if (configs.isTuDongBackUpES)
                {
                    DateTime ngayGioKDL = DateTime.Now;
                    int giaTriBatDau = 0;
                    if (DateTime.Now > configs.gioBackUpES)
                        giaTriBatDau = 1;

                    for (int i = giaTriBatDau; i < 8; i++)
                    {
                        //kiem tra ngày
                        if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Sunday" && configs.ngayBackUpES[6])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Monday" && configs.ngayBackUpES[0])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Tuesday" && configs.ngayBackUpES[1])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Wednesday" && configs.ngayBackUpES[2])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Thursday" && configs.ngayBackUpES[3])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Friday" && configs.ngayBackUpES[4])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Saturday" && configs.ngayBackUpES[5])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                    }
                    ngayGioKDL = new DateTime(ngayGioKDL.Year, ngayGioKDL.Month, ngayGioKDL.Day, configs.gioBackUpES.Hour, configs.gioBackUpES.Minute, configs.gioBackUpES.Second);
                    lblLichAutoBackupES.Text = "Lịch auto backup Elasticsearch tiếp theo: " + ngayGioKDL.ToString("dd/MM/yyyy HH:mm:ss");
                }
                else
                    lblLichAutoBackupES.Text = "Lịch auto backup Elasticsearch tiếp theo: Không có";
                #endregion


                if (configs.isDongBoThoiGianCamera && File.Exists(configs.dongboThoiGianFile))
                {
                    btnDBTime.Visible = true;
                }
                string linkCGIAxis = Application.StartupPath + @"\configFile\LinkCGIAxis.json";
                if (File.Exists(linkCGIAxis))
                {
                    configs.linkCGIAxis = JsonConvert.DeserializeObject<LinkCGIAxis>(File.ReadAllText(linkCGIAxis));
                }
                Configuration.logger.Information("start chuong trinh: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                bytesSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", configs.tenCardMang);
                bytesReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", configs.tenCardMang);

                btnXoaTranIndexES_Click(null, null);

                //if (configs.runMinimineTabar)
                {
                    this.WindowState = FormWindowState.Minimized;
                    notifyIcon1.Visible = true;
                    notifyIcon1.ShowBalloonTip(2000);
                    this.ShowInTaskbar = false;
                    this.Hide();
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        private void KetNoiSQL()
        {
            try
            {
                if(configs.connectionDD.Open())
                {
                    isKetNoiSQL_OK = true;
                    SetStatusStripMainDatabase(Color.Green);
                }
                else
                {
                    isKetNoiSQL_OK = false;
                    SetStatusStripMainDatabase(Color.Red);
                }    
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                
            }
        }
        // closing
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!configs.isLogin)
            {
                frmLogin frm = new frmLogin();
            Loop:
                if (frm.ShowDialog() != DialogResult.OK)
                {
                    //e.Cancel = true;
                }
                else
                {
                    if (configs.isLogin)
                    {
                        Application.Exit();
                    }
                    else
                    {
                        goto Loop;
                    }
                }
            }
            else
            {
                Application.Exit();
            }
        }

        private const int CP_NOCLOSE_BUTTON = 0x200;
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams myCp = base.CreateParams;                
                myCp.ClassStyle = myCp.ClassStyle | CP_NOCLOSE_BUTTON;
                return myCp;
            }
        }

        #region notify icon
        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ShowMainWindow();
        }

        private void ShowMainWindow()
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Show();

                this.WindowState = FormWindowState.Normal;
                this.Activate();
                notifyIcon1.Visible = false;
                this.ShowInTaskbar = true;
            }
        }

        private void ciShowANPRServer_Click(object sender, EventArgs e)
        {
            ShowMainWindow();
        }

        private void ciExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mởToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMainWindow();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainForm_FormClosing(null, null);
        }
        #endregion

        delegate void SetControlValueCallback(Control control, string propertyName, object propertyValue);
        public void SetControlPropertyValue(Control control, string propertyName, object propertyValue)
        {
            try
            {
                if (control.InvokeRequired)
                {
                    SetControlValueCallback d = new SetControlValueCallback(SetControlPropertyValue);
                    control.Invoke(d, new object[] { control, propertyName, propertyValue });
                }
                else
                {
                    Type t = control.GetType();
                    PropertyInfo[] props = t.GetProperties();
                    foreach (PropertyInfo p in props)
                    {
                        if (p.Name.ToUpper() == propertyName.ToUpper())
                        {
                            p.SetValue(control, propertyValue, null);
                        }
                    }
                }
            }
            catch { };
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg == Win32.WM_SHOWFIRSTINSTANCE)
            {
                ShowWindow();
            }
            base.WndProc(ref message);
        }

        public void ShowWindow()
        {
        //    // Insert code here to make your form show itself.
            Win32.ShowToFront(this.Handle);
        }

        private void miAbout_Click(object sender, EventArgs e)
        {
            //frmAbout frm = new frmAbout();
            //frm.ShowDialog();
        }


        private void miLogin_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            frm.ShowDialog();
            if (configs.isLogin)
            {
                miLogin.Enabled = false;
                miChangePassword.Enabled = miLogOut.Enabled = true;
                miCaiDat.Enabled = true;
            }
            else
            {
                miLogin.Enabled = true;
                miChangePassword.Enabled = miLogOut.Enabled = false;
                miCaiDat.Enabled = false;
            }
        }

        private void miLogOut_Click(object sender, EventArgs e)
        {
            configs.isLogin = false;

            miLogin.Enabled = true;
            miChangePassword.Enabled = miLogOut.Enabled = false;
            miCaiDat.Enabled = false;
        }

        private void miChangePassword_Click(object sender, EventArgs e)
        {
            if (configs.isLogin)
            {
                frmChangePassword frm = new frmChangePassword();
                frm.ShowDialog();
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            //if (configs.runMinimineTabar)
            {
                if (this.WindowState == FormWindowState.Minimized)
                {
                    notifyIcon1.Visible = true;
                    notifyIcon1.ShowBalloonTip(2000);
                    this.ShowInTaskbar = false;
                    this.Hide();
                }
                else
                    notifyIcon1.Visible = false;
            }
        }

        private void miTuyChon_Click(object sender, EventArgs e)
        {
            frmOption frm = new frmOption();
            frm.ShowDialog();
        }

        DateTime[] lastOpenPM = new DateTime[] { DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1), DateTime.Now.AddHours(-1) };
        bool isDaChayXoaFileVideoTuDong = false;
        bool isRuningDelData = false;
        bool isXoaTheoDungLuong = false;
        bool isDaCopyAnhOC = false;
        int count_DatabaseReconnect = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {

            try
            {
                if (configs.isTuDongKhoiDongLaiMayTinh)
                {
                    //kiem tra giờ khởi động lại
                    if (DateTime.Now.Hour == configs.gioKhoiDongLai.Hour && DateTime.Now.Minute == configs.gioKhoiDongLai.Minute && DateTime.Now.Second < 5)
                    {
                        //kiem tra ngày
                        if (DateTime.Now.DayOfWeek.ToString() == "Sunday" && configs.ngayKhoiDongLai[6])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Monday" && configs.ngayKhoiDongLai[0])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Tuesday" && configs.ngayKhoiDongLai[1])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Wednesday" && configs.ngayKhoiDongLai[2])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Thursday" && configs.ngayKhoiDongLai[3])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Friday" && configs.ngayKhoiDongLai[4])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Saturday" && configs.ngayKhoiDongLai[5])
                            restartComputer("Khoi dong lai theo lich trinh");
                    }
                }
                else
                    lblLichKhoiDong.Text = "Lịch khởi động lại máy tính tiếp theo: Không có";

                if (configs.isTuDongBackUpES)
                {
                    #region xoa du lieu backup tu dong
                    if (DateTime.Now.Hour == 2 && DateTime.Now.Minute < 30 && configs.soNgayLuuTruBackup > 0)
                    {
                        //đưa danh sách thư mục xóa vào hàng đợi
                        if (!isRuningDelData)
                        {
                            DateTime datetimeDel = DateTime.Now.AddDays(-configs.soNgayLuuTruBackup);
                            string imageFolder = configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            Configuration.recycleController.AddFolder(imageFolder);
                            Configuration.logger.Information("Xoa du lieu tu dong theo thoi gian: " + imageFolder);
                            datetimeDel = datetimeDel.AddDays(-1);
                            imageFolder = configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            Configuration.recycleController.AddFolder(imageFolder);
                            Configuration.logger.Information("Xoa du lieu tu dong theo thoi gian: " + imageFolder);
                            datetimeDel = datetimeDel.AddDays(-1);
                            imageFolder = configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            Configuration.recycleController.AddFolder(imageFolder);
                            Configuration.logger.Information("Xoa du lieu tu dong theo thoi gian: " + imageFolder);
                            datetimeDel = datetimeDel.AddDays(-1);
                            imageFolder = configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            Configuration.recycleController.AddFolder(imageFolder);
                            Configuration.logger.Information("Xoa du lieu tu dong theo thoi gian: " + imageFolder);
                            datetimeDel = datetimeDel.AddDays(-1);
                            imageFolder = configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            Configuration.recycleController.AddFolder(imageFolder);
                            Configuration.logger.Information("Xoa du lieu tu dong theo thoi gian: " + imageFolder);


                            isRuningDelData = true;
                        }

                    }
                    else
                        isRuningDelData = false;


                    #endregion

                    if (DateTime.Now.Hour == configs.gioBackUpES.Hour && DateTime.Now.Minute == configs.gioBackUpES.Minute && DateTime.Now.Second < 5)
                    {
                        if (!isDangChayBackupCSDLES)
                        {
                            //kiem tra ngày
                            if (DateTime.Now.DayOfWeek.ToString() == "Sunday" && configs.ngayBackUpES[6])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Monday" && configs.ngayBackUpES[0])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Tuesday" && configs.ngayBackUpES[1])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Wednesday" && configs.ngayBackUpES[2])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Thursday" && configs.ngayBackUpES[3])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Friday" && configs.ngayBackUpES[4])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Saturday" && configs.ngayBackUpES[5])
                                Task.Run(() => BackupCSDLES());

                            XoaTranES();
                        }
                    }
                    else
                        isDangChayBackupCSDLES = false;
                }
                else
                    lblLichAutoBackupES.Text = "Lịch auto backup Elasticsearch tiếp theo: Không có";

                if(configs.isTestBackupES)
                {
                    configs.isTestBackupES = false;
                    Task.Run(() => BackupCSDLES());
                }

                #region giám sát phần mềm
                if (configs.isBatPMKhiKhongChay1)
                {
                    tssCountBatTat1.Text = "1_: " + countBienDemPMTat[0].ToString();
                    if (countBienDemPMTat[0] > configs.soLanDemKhoiDongPhanMem)
                    {
                        //bat phan mem
                        lastOpenPM[0] = DateTime.Now;
                        countBienDemPMTat[0] = 0;

                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.WorkingDirectory = Path.GetDirectoryName(configs.duongDanPM1);
                        proc.StartInfo.FileName = configs.duongDanPM1; ;
                        proc.Start();
                                          
                    }
                }

                if (configs.isBatPMKhiKhongChay2)
                {
                    tssCountBatTat2.Text = "2_: " + countBienDemPMTat[1].ToString();
                    if (countBienDemPMTat[1] > configs.soLanDemKhoiDongPhanMem)
                    {
                        //bat phan mem
                        lastOpenPM[1] = DateTime.Now;
                        countBienDemPMTat[1] = 0;
                       
                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.WorkingDirectory = Path.GetDirectoryName(configs.duongDanPM2);
                        proc.StartInfo.FileName = configs.duongDanPM2; ;
                        proc.Start();
                      
                    }
                }

                if (configs.isBatPMKhiKhongChay3)
                {
                    tssCountBatTat3.Text = "3_: " + countBienDemPMTat[2].ToString();
                    if (countBienDemPMTat[2] > configs.soLanDemKhoiDongPhanMem)
                    {
                        //bat phan mem
                        lastOpenPM[2] = DateTime.Now;
                        countBienDemPMTat[2] = 0;

                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.WorkingDirectory = Path.GetDirectoryName(configs.duongDanPM3);
                        proc.StartInfo.FileName = configs.duongDanPM3; ;
                        proc.Start();
                    
                    }
                }

                #endregion

                if (DateTime.Now.Hour == 3 && DateTime.Now.Minute < 30 && isDaChayXoaFileVideoTuDong == false)
                {
                    isDaChayXoaFileVideoTuDong = true;
                    Task.Run(() => XoaFileVideo(configs.isTuDongXoaFolderVideo, configs.tenFolderVideo));
                    Task.Run(() => XoaFileVideo(configs.isTuDongXoaFolderVideo2, configs.tenFolderVideo2));

                    btnXoaTranIndexES_Click(null, null);
                }
                else
                {
                    isDaChayXoaFileVideoTuDong = false;
                }

                #region xoa du lieu tu dong tu 22 den 23 gio
                //MessageBox.Show(configs.CheDoXoaDuLieu.ToString());
                DateTime dtTime = DateTime.Now;
                //if (dtTime.Hour == 23)       
                //if ((dtTime.Hour == 1) || (dtTime.Hour == 4))
                if (((dtTime.Hour == 1 && dtTime.Minute < 3) || isTestXoaFile) && !isXoaTheoDungLuong)
                {
                    Configuration.logger.Information("Kiem tra xoa file: " + dtTime.Hour.ToString() + " / isTestXoaFile = " + isTestXoaFile.ToString());
                    isTestXoaFile = false;
                    isXoaTheoDungLuong = true;
                    //if (dtTime.Minute <= 1)
                    {
                        if (configs.isTuDongXoaFolderAnh)
                        {
                            try
                            {
                                string tenOCung = configs.tenFolderAnh.Substring(0, 1).ToUpper();
                                double freespace = 0;

                                if (configs.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                                {
                                    if (freespace <= configs.dungLuongXoaTran)
                                    {
                                        xoaFileTheoDungLuong(false, configs.tenFolderAnh);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Configuration.logger.Error(ex.ToString());
                            }
                        }
                        if (configs.isTuDongXoaFolderAnh2)
                        {
                            try
                            {
                                string tenOCung = configs.tenFolderAnh2.Substring(0, 1).ToUpper();
                                double freespace = 0;

                                if (configs.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                                {
                                    if (freespace <= configs.dungLuongXoaTran2)
                                    {
                                        xoaFileTheoDungLuong(false, configs.tenFolderAnh2);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Configuration.logger.Error(ex.ToString());
                            }
                        }
                        if (configs.isTuDongXoaFolderAnh3)
                        {
                            try
                            {
                                string tenOCung = configs.tenFolderAnh3.Substring(0, 1).ToUpper();
                                double freespace = 0;

                                if (configs.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                                {
                                    if (freespace <= configs.dungLuongXoaTran3)
                                    {
                                        xoaFileTheoDungLuong(false, configs.tenFolderAnh3);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Configuration.logger.Error(ex.ToString());
                            }
                        }
                    }

                    if (listFolderCanXoas.Count > 0)
                    {
                        XoaFileTheoDanhSachFolder();
                    }
                }
                else if ((dtTime.Hour == 3 || dtTime.Hour == 5 || dtTime.Hour == 12 || dtTime.Hour == 17 || dtTime.Hour == 20) && dtTime.Minute < 3)
                {
                    btnKiemTraXoaTranFile_Click(null, null);
                }    

                #endregion

                count_DatabaseReconnect++;
                if (count_DatabaseReconnect >= 10)
                {
                    count_DatabaseReconnect = 0;
                    if (!databaseWorker.IsBusy)
                        databaseWorker.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("timer1:" + ex.ToString());
            }    
        }
        public async Task XoaFileTheoDanhSachFolder()
        {

            Action myaction = () => {
                try
                {
                    for (int i = 0; i < listFolderCanXoas.Count; i++)
                    {
                        //string command = "xcopy " + configs.inputES + " " + output + " /c /s";
                        string command = "Remove-Item " + listFolderCanXoas[i] + " -Force -Recurse";

                        var startInfo = new ProcessStartInfo()
                        {
                            FileName = "powershell.exe",
                            //Arguments = $"-NoProfile -ExecutionPolicy ByPass -File \"{ps1File}\"",
                            Arguments = $"-NoProfile -ExecutionPolicy ByPass -command " + command,
                            CreateNoWindow = true,
                            UseShellExecute = false
                        };
                        Process.Start(startInfo);
                    }
                    listFolderCanXoas.Clear();

                    isXoaTheoDungLuong = false;
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

            // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
        }
 

        List<string> listFolderCanXoas = new List<string>();
        private void xoaFileTheoDungLuong(bool isHienMessageBox, string imageFolderOriginal)
        {
            try
            {
                //lay tat ca thu muc yyyy_Thang_MM
                string[] folders = System.IO.Directory.GetDirectories(imageFolderOriginal, "*", System.IO.SearchOption.TopDirectoryOnly);
                //lay thu muc dau tien
                if (folders.Length > 0)
                {
                    //chỉ lọc lấy thu muc yyyy_Thang_MM
                    List<string> foldersList = new List<string>();
                    for (int i = 0; i < folders.Length; i++) //2016_Thang_10
                    {
                        if (folders[i] != null && folders[i].Contains("\\") && folders[i].Contains("_Thang_") && folders[i].Substring(folders[i].LastIndexOf("\\") + 1).Length > 11)
                            foldersList.Add(folders[i]);
                    }
                    if (foldersList != null && foldersList.Count > 0)
                    {
                        string folderCuNhat = foldersList[0];
                        string folderCuNhatTen = folderCuNhat.Substring(folderCuNhat.LastIndexOf("\\") + 1);
                        int nam = Int16.MaxValue;
                        int thang = Int16.MaxValue;
                        int.TryParse(folderCuNhatTen.Substring(0, folderCuNhatTen.IndexOf('_')), out nam);
                        int.TryParse(folderCuNhatTen.Substring(folderCuNhatTen.LastIndexOf('_') + 1), out thang);
                        if (foldersList.Count > 1)
                        {
                            for (int i = 1; i < foldersList.Count; i++)
                            {
                                string folderSoSanh = foldersList[i];
                                string folderSoSanhTen = folderSoSanh.Substring(folderSoSanh.LastIndexOf("\\") + 1);

                                int namSoSanh = Int16.MaxValue;
                                int thangSoSanh = Int16.MaxValue;
                                int.TryParse(folderSoSanhTen.Substring(0, folderSoSanhTen.IndexOf('_')), out namSoSanh);
                                int.TryParse(folderSoSanhTen.Substring(folderSoSanhTen.LastIndexOf('_') + 1), out thangSoSanh);
                                if (namSoSanh < nam)
                                {
                                    folderCuNhat = folderSoSanh;
                                    nam = namSoSanh;
                                    thang = thangSoSanh;
                                }
                                else if (namSoSanh == nam)
                                {
                                    if (thangSoSanh < thang)
                                    {
                                        nam = namSoSanh;
                                        thang = thangSoSanh;
                                        folderCuNhat = folderSoSanh;
                                    }
                                    else if (thangSoSanh == thang)
                                    {
                                        //xu ly truong hop 2 thang 2016_Thang_8 va 2016_Thang_08 (se phai chon xoa thang_8 để xóa)
                                        if (folderCuNhat.Length > folderSoSanh.Length)
                                        {
                                            nam = namSoSanh;
                                            thang = thangSoSanh;
                                            folderCuNhat = folderSoSanh;
                                        }
                                    }
                                }
                            }
                        }

                        if (isHienMessageBox)
                        {
                            //MessageBox.Show(folderCuNhat);
                            string[] folderXoas = System.IO.Directory.GetDirectories(folderCuNhat, "*", System.IO.SearchOption.TopDirectoryOnly);

                            if (folderXoas.Length > 0)
                            {
                                int count = folderXoas.Length;
                                if (folderXoas.Length > 1)
                                {
                                    count = 1;
                                    for (int i = 0; i < count; i++)
                                    {
                                        //if (!listFolderCanXoas.Contains(folderXoas[i]))
                                        //    listFolderCanXoas.Add(folderXoas[i]);
                                        //Configuration.recycleController.AddFolder(folderXoas[i]);
                                        //Configuration.logger.Warning("Xoa du lieu tu dong theo dung luong1: " + folderXoas[i]);
                                        MessageBox.Show("Xoa du lieu tu dong theo dung luong1: " + folderXoas[i]);
                                    }
                                }
                                else //xoa ca thu muc thang
                                {
                                    ////Configuration.recycleController.AddFolder(folderCuNhat);
                                    //if (!listFolderCanXoas.Contains(folderCuNhat))
                                    //    listFolderCanXoas.Add(folderCuNhat);
                                    //Configuration.logger.Warning("Xoa du lieu tu dong theo dung luong2: " + folderCuNhat);
                                    MessageBox.Show("Xoa du lieu tu dong theo dung luong2: " + folderCuNhat);
                                }
                            }
                            else //xoa thu muc thang
                            {
                                ////Configuration.recycleController.AddFolder(folderCuNhat);
                                //if (!listFolderCanXoas.Contains(folderCuNhat))
                                //    listFolderCanXoas.Add(folderCuNhat);
                                //Configuration.logger.Warning("1_Xoa du lieu tu dong theo dung luong3: " + folderCuNhat);
                                MessageBox.Show("1_Xoa du lieu tu dong theo dung luong3: " + folderCuNhat);
                            }
                        }
                        else
                        {

                            string[] folderXoas = System.IO.Directory.GetDirectories(folderCuNhat, "*", System.IO.SearchOption.TopDirectoryOnly);

                            if (folderXoas.Length > 0)
                            {
                                int count = folderXoas.Length;
                                if (folderXoas.Length > 1)
                                {
                                    count = 1;
                                    for (int i = 0; i < count; i++)
                                    {
                                        if (!listFolderCanXoas.Contains(folderXoas[i]))
                                            listFolderCanXoas.Add(folderXoas[i]);
                                        //Configuration.recycleController.AddFolder(folderXoas[i]);
                                        Configuration.logger.Warning("Xoa du lieu tu dong theo dung luong1: " + folderXoas[i]);
                                    }
                                }
                                else //xoa ca thu muc thang
                                {
                                    //Configuration.recycleController.AddFolder(folderCuNhat);
                                    if (!listFolderCanXoas.Contains(folderCuNhat))
                                        listFolderCanXoas.Add(folderCuNhat);
                                    Configuration.logger.Warning("Xoa du lieu tu dong theo dung luong2: " + folderCuNhat);
                                }
                            }
                            else //xoa thu muc thang
                            {
                                //Configuration.recycleController.AddFolder(folderCuNhat);
                                if (!listFolderCanXoas.Contains(folderCuNhat))
                                    listFolderCanXoas.Add(folderCuNhat);
                                Configuration.logger.Warning("1_Xoa du lieu tu dong theo dung luong3: " + folderCuNhat);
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
        private void XoaFileVideo(bool isTuDongXoaFolderVideo, string tenFolderVideo)
        {
            try
            {
                if (isTuDongXoaFolderVideo)
                {
                    MainForm.configs.SetControlPropertyValue(lblXoaFileVideo, "Text", "Xóa file video đang chạy lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                    Queue imagePathDel = new Queue();

                    //string imageFolderOriginal = configs.tenFolderVideo;
                    string imageFolderOriginal = tenFolderVideo;

                    //xoa du lieu theo ngay

                    DateTime datetimeDel = DateTime.Now.AddDays(-10);
                    string imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");

                    datetimeDel = DateTime.Now.AddDays(-9);
                    imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");

                    datetimeDel = DateTime.Now.AddDays(-8);
                    imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");

                    datetimeDel = DateTime.Now.AddDays(-7);
                    imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");

                    datetimeDel = DateTime.Now.AddDays(-6);
                    imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");

                    datetimeDel = DateTime.Now.AddDays(-5);
                    imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");

                    datetimeDel = DateTime.Now.AddDays(-4);
                    imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");

                    datetimeDel = DateTime.Now.AddDays(-3);
                    imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");

                    datetimeDel = DateTime.Now.AddDays(-2);
                    imageFolder = imageFolderOriginal + @"\" + datetimeDel.ToString("yyyy") + "_Thang_" + datetimeDel.ToString("MM") + @"\" + datetimeDel.ToString("dd_MM_yyyy");
                    imagePathDel.Enqueue(imageFolder + "\\Cam1\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam2\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam3\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam4\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam5\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam6\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam7\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam8\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam9\\Video");
                    imagePathDel.Enqueue(imageFolder + "\\Cam10\\Video");


                    while (imagePathDel.Count > 0)
                    {
                        string imagePathDelString = (string)imagePathDel.Dequeue();
                        // Delete the folder and all of its content
                        if (Directory.Exists(imagePathDelString))
                            //DeleteDirectory(imagePathDelString, true);
                            Configuration.recycleController.AddFolder(imagePathDelString);

                        System.Threading.Thread.Sleep(1000);
                    }
                    MainForm.configs.SetControlPropertyValue(lblXoaFileVideo, "Text", "Xóa file video đã xong lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Xoa file Video:" + ex.ToString());
            }
        }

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
                Configuration.logger.Error("RestartAPP:" + ex.ToString());
            }
        }

        private void restartComputer(string lidoKhoiDongLai)
        {
            Configuration.logger.Information(lidoKhoiDongLai);
            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            proc.StartInfo.FileName = "Restart.lnk";
            proc.Start();
        }

        bool isDangChayBackupCSDLES = false;
        
        private void BackupCSDLES()
        {
            try
            {
                isDangChayBackupCSDLES = true;
                string tenFolderBackup = configs.inputES.Substring(configs.inputES.LastIndexOf("\\") + 1);
                string output = configs.outputES + "\\" + DateTime.Now.ToString("yyyy_MM_dd");
                //tao folder
                configs.CreateDirectory(output);
                output = output + "\\" + tenFolderBackup;
                configs.CreateDirectory(output);

                string command = "xcopy " + configs.inputES + " " + output + " /c /s";
       
                var startInfo = new ProcessStartInfo()
                {
                    FileName = "powershell.exe",
                    //Arguments = $"-NoProfile -ExecutionPolicy ByPass -File \"{ps1File}\"",
                    Arguments = $"-NoProfile -ExecutionPolicy ByPass -command " + command,
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                Process.Start(startInfo);

                Configuration.logger.Information("Tao backup tai " + output);


            }
            catch (Exception ex)
            {        
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void miCaiDat_Click(object sender, EventArgs e)
        {
            frmOption frm = new frmOption();
            frm.ShowDialog();

            lblIPMay.Text = "IP " + configs.IPMayTinh;
            lblTenMayTinh.Text = configs.TenMayTinh;

            try
            {
                bytesSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", configs.tenCardMang);
                bytesReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", configs.tenCardMang);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
            
        }


        int[] countBienDemPMTat = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] countBienDemPMTreo = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

        
        string Last_GiaiThichCBPhanMem = "";

        string TrangThaiPM1 = "";
        string TrangThaiPM2 = "";
        string TrangThaiPM3 = "";

        private void timerGiamSat_Tick(object sender, EventArgs e)
        {
            try
            {
                string GiaiThichCBPhanMem = "";
                if (configs.isGiamSatPMKhiBiTreo1 || configs.isBatPMKhiKhongChay1)
                {
                    try
                    {
                        bool isPMDangChay = configs.checkRunning(configs.tenPhanMem1);

                        if (isPMDangChay)
                        {
                            countBienDemPMTat[0] = 0;
                            configs.SetControlPropertyValue(lblBatPhanMem1, "Text", "Phần mềm: " + configs.tenPhanMem1 + " đang chạy");
                            TrangThaiPM1 = configs.tenPhanMemLuuSQL1 + " đang chạy";
                            if (configs.isGiamSatPMKhiBiTreo1)
                            {
                                //kiem tra su ton tai cua file 
                                if (File.Exists(configs.duongDanPM1 + ".txt"))
                                {
                                    configs.SetControlPropertyValue(lblGiamSat1, "Text", "Giám sát PM: " + configs.tenPhanMem1 + " _ ...");
                                    countBienDemPMTreo[0] = 0;
                                    File.Delete(configs.duongDanPM1 + ".txt");
                                }
                                else
                                {
                                    countBienDemPMTreo[0]++;
                                    configs.SetControlPropertyValue(lblGiamSat1, "Text", "Giám sát PM: " + configs.tenPhanMem1 + " _ ???");
                                }
                            }
                        }
                        else
                        {
                            countBienDemPMTreo[0] = 0;

                            if (configs.isBatPMKhiKhongChay1 && lastOpenPM[0].AddSeconds(10) < DateTime.Now)
                                countBienDemPMTat[0]++;
                            TrangThaiPM1 = configs.tenPhanMemLuuSQL1 + " đang dừng";
                            configs.SetControlPropertyValue(lblBatPhanMem1, "Text", "Phần mềm: " + configs.tenPhanMem1 + " đang tắt");
                            if (GiaiThichCBPhanMem == "")
                                GiaiThichCBPhanMem = TrangThaiPM1;
                            else
                                GiaiThichCBPhanMem += "; " + TrangThaiPM1;

                        }
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error(ex.ToString());
                    }
                }
                else
                {
                    configs.SetControlPropertyValue(lblBatPhanMem1, "Text", "GS Bật tắt:");
                    configs.SetControlPropertyValue(lblGiamSat1, "Text", "GS hoạt động:");
                    TrangThaiPM1 = "";
                }

                if (configs.isGiamSatPMKhiBiTreo2 || configs.isBatPMKhiKhongChay2)
                {
                    try
                    {
                        bool isPMDangChay = configs.checkRunning(configs.tenPhanMem2);

                        if (isPMDangChay)
                        {
                            countBienDemPMTat[1] = 0;
                            configs.SetControlPropertyValue(lblBatPhanMem2, "Text", "Phần mềm: " + configs.tenPhanMem2 + " đang chạy");
                            TrangThaiPM2 = configs.tenPhanMemLuuSQL2 + " đang chạy";
                            if (configs.isGiamSatPMKhiBiTreo2)
                            {
                                //kiem tra su ton tai cua file 
                                if (File.Exists(configs.duongDanPM2 + ".txt"))
                                {
                                    configs.SetControlPropertyValue(lblGiamSat2, "Text", "Giám sát PM: " + configs.tenPhanMem2 + " _ ...");
                                    countBienDemPMTreo[1] = 0;
                                    File.Delete(configs.duongDanPM2 + ".txt");
                                }
                                else
                                {

                                    countBienDemPMTreo[1]++;
                                    configs.SetControlPropertyValue(lblGiamSat2, "Text", "Giám sát PM: " + configs.tenPhanMem2 + " _ ???");
                                }
                            }
                        }
                        else
                        {
                            countBienDemPMTreo[1] = 0;

                            if (configs.isBatPMKhiKhongChay2 && lastOpenPM[1].AddSeconds(10) < DateTime.Now)
                                countBienDemPMTat[1]++;
                            TrangThaiPM2 = configs.tenPhanMemLuuSQL2 + " đang dừng";
                            configs.SetControlPropertyValue(lblBatPhanMem2, "Text", "Phần mềm: " + configs.tenPhanMem2 + " đang tắt");
                            if (GiaiThichCBPhanMem == "")
                                GiaiThichCBPhanMem = TrangThaiPM2;
                            else
                                GiaiThichCBPhanMem += "; " + TrangThaiPM2;
                        }
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error(ex.ToString());
                    }
                }
                else
                {
                    configs.SetControlPropertyValue(lblBatPhanMem2, "Text", "GS Bật tắt:");
                    configs.SetControlPropertyValue(lblGiamSat2, "Text", "GS hoạt động:");
                    TrangThaiPM2 = "";
                }

                if (configs.isGiamSatPMKhiBiTreo3 || configs.isBatPMKhiKhongChay3)
                {
                    try
                    {
                        bool isPMDangChay = configs.checkRunning(configs.tenPhanMem3);

                        if (isPMDangChay)
                        {
                            countBienDemPMTat[2] = 0;
                            configs.SetControlPropertyValue(lblBatPhanMem3, "Text", "Phần mềm: " + configs.tenPhanMem3 + " đang chạy");
                            TrangThaiPM3 = configs.tenPhanMemLuuSQL3 + " đang chạy";
                            if (configs.isGiamSatPMKhiBiTreo3)
                            {
                                //kiem tra su ton tai cua file 
                                if (File.Exists(configs.duongDanPM3 + ".txt"))
                                {
                                    configs.SetControlPropertyValue(lblGiamSat3, "Text", "Giám sát PM: " + configs.tenPhanMem3 + " _ ...");
                                    countBienDemPMTreo[2] = 0;
                                    File.Delete(configs.duongDanPM3 + ".txt");
                                }
                                else
                                {

                                    countBienDemPMTreo[2]++;
                                    configs.SetControlPropertyValue(lblGiamSat3, "Text", "Giám sát PM: " + configs.tenPhanMem3 + " _ ???");
                                }
                            }
                        }
                        else
                        {
                            countBienDemPMTreo[2] = 0;

                            if (configs.isBatPMKhiKhongChay3 && lastOpenPM[2].AddSeconds(10) < DateTime.Now)
                                countBienDemPMTat[2]++;
                            TrangThaiPM3 = configs.tenPhanMemLuuSQL3 + " đang dừng";
                            configs.SetControlPropertyValue(lblBatPhanMem3, "Text", "Phần mềm: " + configs.tenPhanMem3 + " đang tắt");
                            if (GiaiThichCBPhanMem == "")
                                GiaiThichCBPhanMem = TrangThaiPM3;
                            else
                                GiaiThichCBPhanMem += "; " + TrangThaiPM3;
                        }
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error(ex.ToString());
                    }
                }
                else
                {
                    configs.SetControlPropertyValue(lblBatPhanMem3, "Text", "GS Bật tắt:");
                    configs.SetControlPropertyValue(lblGiamSat3, "Text", "GS hoạt động:");
                    TrangThaiPM3 = "";
                }

                if (configs.isSetDoPhanGiai && File.Exists("\\SetDoPhanGiai\\SetDoPhanGiai.bat"))
                {
                    int h = Screen.PrimaryScreen.Bounds.Height;
                    int w = Screen.PrimaryScreen.Bounds.Width;
                    if (h != configs.chieuCao || w != configs.chieuRong)
                    {
                        //MyTactics.blogspot.com.NewResolution n = new MyTactics.blogspot.com.NewResolution(configs.chieuRong, configs.chieuCao);
                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.FileName = "\\SetDoPhanGiai\\SetDoPhanGiai.bat";
                        proc.Start();
                    }
                }
                DocDungLuongOCungCPURAM(GiaiThichCBPhanMem);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
            

        }
        string Last_GiaiThichCBPhanCung = "";
        DateTime lastEventLuuSQL = DateTime.Now.AddMinutes(-1);
        public async Task DocDungLuongOCungCPURAM(string GiaiThichCBPhanMem)
        {

            Action myaction = () => {
                try
                {
                    bool isCanhBaoCpu = false;
                    bool isCanhBaoRam = false;
                    bool isCanhBaoSSD = false;
                    bool isCanhBaoDATA = false;
                    string GiaiThichCBPhanCung = "";

                    string cpu_sql = "";
                    string ram_sql = "";
                    string download_sql = "";
                    string upload_sql = "";
                    string ssd_sql = "";
                    string data_sql = "";
                                        
                    if (configs.isGiamSatCPURam)
                    {
                        int cpuUsage = (int)(Math.Ceiling(cpuCounter.NextValue() + 0.5));
                        int ramUsage = (int)(Math.Ceiling(ramCounter.NextValue() + 0.5));
                        MainForm.configs.SetControlPropertyValue(lblCPU, "Text", "CPU " + cpuUsage + "%");
                        MainForm.configs.SetControlPropertyValue(lblRam, "Text", "RAM " + ramUsage + "%");
                        cpu_sql = cpuUsage + "%";
                        ram_sql = ramUsage + "%";
                        if (cpuUsage > 90)
                        {
                            isCanhBaoCpu = true;
                            if(GiaiThichCBPhanCung == "")
                                GiaiThichCBPhanCung = "Cảnh báo CPU " + cpu_sql;
                            else
                                GiaiThichCBPhanCung += "; Cảnh báo CPU " + cpu_sql;
                        }
                        if (ramUsage > 90)
                        {
                            isCanhBaoRam = true;
                            if (GiaiThichCBPhanCung == "")
                                GiaiThichCBPhanCung = "Cảnh báo RAM " + ram_sql;
                            else
                                GiaiThichCBPhanCung += "; Cảnh báo RAM " + ram_sql;
                        }
                    }

                    float bytesSent = bytesSentCounter.NextValue();
                    float bytesReceived = bytesReceivedCounter.NextValue();
                    //hiện thị theo Kbps
                    float bytesReceived_Kbps = (bytesReceived / 1024) * 8;
                    float bytesSent_Kbps = (bytesSent / 1024) * 8;
                    float bytesReceived_Mbps = (bytesReceived / 1024 / 1024) * 8;
                    float bytesSent_Mbps = (bytesSent / 1024 / 1024) * 8;
                    if (bytesReceived_Mbps >= 0.1)
                    {
                        configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download Speed: " + bytesReceived_Mbps.ToString("N1") + " Mbps");
                        download_sql = bytesReceived_Mbps.ToString("N1") + " Mbps";
                        
                    }
                    else
                    {
                        configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download Speed: " + bytesReceived_Kbps.ToString("N1") + " Kbps");
                        download_sql = bytesReceived_Kbps.ToString("N1") + " Kbps";
                    }

                    if (bytesSent_Mbps >= 0.1)
                    {
                        configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload Speed: " + bytesSent_Mbps.ToString("N1") + " Mbps");
                        upload_sql = bytesSent_Mbps.ToString("N1") + " Mbps";
                    }
                    else
                    {
                        configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload Speed: " + bytesSent_Kbps.ToString("N1") + " Kbps");
                        upload_sql = bytesSent_Kbps.ToString("N1") + " Kbps";
                    }

                    if (configs.isGiamSatDiskSSD)
                    {
                        //DriveInfo di = new DriveInfo("D");
                        DriveInfo di = new DriveInfo("C");

                        if (di.IsReady)
                        {
                            double freespace = di.TotalFreeSpace / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                            double totalSize = di.TotalSize / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                            configs.SetControlPropertyValue(lblDiskSSD, "Text", "Ổ CỨNG SSD (C) " + (totalSize - freespace).ToString("N2") + "/" + totalSize.ToString("N2") + "(GB)");
                            ssd_sql = (totalSize - freespace).ToString("N2") + "/" + totalSize.ToString("N2") + "(GB)";
                            if (freespace < 0.099 * totalSize)
                            {
                                isCanhBaoSSD = true;
                                if (GiaiThichCBPhanCung == "")
                                    GiaiThichCBPhanCung = "Cảnh báo SSD " + ssd_sql;
                                else
                                    GiaiThichCBPhanCung += "; Cảnh báo SSD " + ssd_sql;
                            }
                        }
                        else
                        {
                            isCanhBaoSSD = true;
                            if (GiaiThichCBPhanCung == "")
                                GiaiThichCBPhanCung = "Cảnh báo ổ SSD";
                            else
                                GiaiThichCBPhanCung += "; Cảnh báo ổ SSD";
                            //lblDiskSSD.Text = "C " + (totalSize - freespace) + "/" + totalSize.ToString() + "(Gb)";
                        }
                    }
                    if (configs.isGiamSatDiskData)
                    {
                        DriveInfo di = new DriveInfo("D");

                        if (di.IsReady)
                        {
                            double freespace = di.TotalFreeSpace / 1024.00 / 1024.00 / 1024.00 / 1024.00; //don vi Tb
                            double totalSize = di.TotalSize / 1024.00 / 1024.00 / 1024.00 / 1024.00; //don vi Tb
                                                                                                     //lblDiskData.Text = "D " + (totalSize - freespace) + "/" + totalSize.ToString() + "(Tb)";
                            configs.SetControlPropertyValue(lblDiskData, "Text", "Ổ CỨNG DATA (D) " + (totalSize - freespace).ToString("N2") + "/" + totalSize.ToString("N2") + "(TB)");
                            data_sql = (totalSize - freespace).ToString("N2") + "/" + totalSize.ToString("N2") + "(TB)";
                            if (freespace < 0.099 * totalSize)
                            {
                                isCanhBaoDATA = true;
                                if (GiaiThichCBPhanCung == "")
                                    GiaiThichCBPhanCung = "Cảnh báo DATA " + data_sql;
                                else
                                    GiaiThichCBPhanCung += "; Cảnh báo DATA " + data_sql;
                            }
                        }
                        else
                        {
                            isCanhBaoDATA = true;
                            if (GiaiThichCBPhanCung == "")
                                GiaiThichCBPhanCung = "Cảnh báo ổ DATA";
                            else
                                GiaiThichCBPhanCung += "; Cảnh báo ổ DATA";
                            //lblDiskSSD.Text = "C " + (totalSize - freespace) + "/" + totalSize.ToString() + "(Gb)";
                        }
                    }

                    if(GiaiThichCBPhanCung != "" || GiaiThichCBPhanMem != "")
                    {
                        //có cảnh báo
                        bool isLuuCanhBaoPhanCung = false;
                        if (GiaiThichCBPhanCung != "")
                        {
                            if (GiaiThichCBPhanCung == Last_GiaiThichCBPhanCung)
                            {
                                if (lastEventLuuSQL.AddSeconds(60) <= DateTime.Now)  //1 phut kiem tra luu lại lỗi nếu có
                                {
                                    isLuuCanhBaoPhanCung = true;
                                    Last_GiaiThichCBPhanCung = GiaiThichCBPhanCung;
                                }
                            }
                            else
                            {
                                isLuuCanhBaoPhanCung = true;
                                Last_GiaiThichCBPhanCung = GiaiThichCBPhanCung;
                            }
                        }
                        bool isLuuCanhBaoPhanMem = false;
                        if (GiaiThichCBPhanMem != "")
                        {
                            //kiem tra với cảnh báo phần mềm
                            if (GiaiThichCBPhanMem == Last_GiaiThichCBPhanMem)
                            {
                                if (lastEventLuuSQL.AddSeconds(60) <= DateTime.Now)  //1 phut kiem tra luu lại lỗi nếu có
                                {
                                    isLuuCanhBaoPhanMem = true;
                                    Last_GiaiThichCBPhanMem = GiaiThichCBPhanMem;

                                }
                            }
                            else
                            {
                                isLuuCanhBaoPhanMem = true;
                                Last_GiaiThichCBPhanMem = GiaiThichCBPhanMem;

                            }
                        }    

                        if (isLuuCanhBaoPhanCung || isLuuCanhBaoPhanMem)
                        {
                            lastEventLuuSQL = DateTime.Now;                           

                            string commandString = "insert into tblCanhBaoMayTinh (NgayGio, IPMayTinh, MaSo, TenMayTinh, HuongGS, CanhBaoPhanCung, GiaiThichCBPhanCung, CanhBaoPhanMem, GiaiThichCBPhanMem) values ('" + DateTime.Now + "', '" + configs.IPMayTinh + "', " + configs.masoMayTinh + ", N'" + configs.TenMayTinh + "', N'', '" + isLuuCanhBaoPhanCung + "', N'" + GiaiThichCBPhanCung + "', '" + isLuuCanhBaoPhanMem + "', N'" + GiaiThichCBPhanMem + "')";
                            //MessageBox.Show(commandString);
                            //Clipboard.SetText(commandString);
                            Configuration.logger.Information(commandString);
                            if(isKetNoiSQL_OK)
                                MainForm.configs.connectionDD.ExecuteCommand(commandString);
                        }
                    }
                    //cập nhật info vào SQL
                    string commandString_update = "update top(1) tblMayTinhGiamSat set ThoiGianUpdate = '" + DateTime.Now + "', TrangThaiCPU = '" + cpu_sql + "', TrangThaiRam = '" + ram_sql + "', TrangThaiDownload = '" + download_sql + "', TrangThaiUpload = '" + upload_sql + "', TrangThaiOssd = '" + ssd_sql + "', TrangThaiOdata = '" + data_sql + "', TenPM1 = N'" + configs.tenPhanMemLuuSQL1 + "', TrangThaiPM1 = N'" + TrangThaiPM1 + "', TenPM2 = N'" + configs.tenPhanMemLuuSQL2 + "', TrangThaiPM2 = N'" + TrangThaiPM2 + "', TenPM3 = N'" + configs.tenPhanMemLuuSQL3 + "', TrangThaiPM3 = N'" + TrangThaiPM3 + "' where MaSo = " + configs.masoMayTinh;
                    Configuration.logger.Information(commandString_update);
                    if (isKetNoiSQL_OK)
                        MainForm.configs.connectionDD.ExecuteCommand(commandString_update);
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;


        }

        private void lblLichKhoiDong_DoubleClick(object sender, EventArgs e)
        {
            List<ObjectDongBoThoiGianCam> listOb = new List<ObjectDongBoThoiGianCam>();
            ObjectDongBoThoiGianCam obDongBoThoiGianCam = new ObjectDongBoThoiGianCam();
            obDongBoThoiGianCam.loaiCam = 0;
            obDongBoThoiGianCam.linkHTTP = "http://192.168.26.21:80/cgi-bin/global.cgi?action=setCurrentTime&time=";
            obDongBoThoiGianCam.username = "username";
            obDongBoThoiGianCam.password = "password";
            listOb.Add(obDongBoThoiGianCam);

            obDongBoThoiGianCam.loaiCam = 0;
            obDongBoThoiGianCam.linkHTTP = "http://192.168.26.221:80/cgi-bin/global.cgi?action=setCurrentTime&time=";
            obDongBoThoiGianCam.username = "username";
            obDongBoThoiGianCam.password = "password";
            listOb.Add(obDongBoThoiGianCam);

            obDongBoThoiGianCam.loaiCam = 0;
            obDongBoThoiGianCam.linkHTTP = "http://192.168.26.223:80/cgi-bin/global.cgi?action=setCurrentTime&time=";
            obDongBoThoiGianCam.username = "username";
            obDongBoThoiGianCam.password = "password";
            listOb.Add(obDongBoThoiGianCam);

            string result_XaBon = JsonConvert.SerializeObject(listOb, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(configs.dongboThoiGianFile, result_XaBon);
        }

        private void timerDongBoThoiGianCam_Tick(object sender, EventArgs e)
        {
            Task.Run(() => DongBoThoiGianCamera());
        }

        private void DongBoThoiGianCamera()
        {
            try
            {
                if (configs.isDongBoThoiGianCamera && File.Exists(configs.dongboThoiGianFile))
                {
                    string thongTin = File.ReadAllText(configs.dongboThoiGianFile);
                    if (thongTin != "" && thongTin.Contains("[") && thongTin.Contains("]"))
                    {
                        List<ObjectDongBoThoiGianCam> listDongBoThoiGianCams = JsonConvert.DeserializeObject<List<ObjectDongBoThoiGianCam>>(thongTin);
                        if (listDongBoThoiGianCams.Count > 0)
                        {
                            for (int i = 0; i < listDongBoThoiGianCams.Count; i++)
                            {
                                ObjectDongBoThoiGianCam ob = listDongBoThoiGianCams[i];
                                if (ob.loaiCam == 0)
                                {
                                    string linkCommand = ob.linkHTTP + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    Task.Run(() => SendHTTPCommand(linkCommand, ob.username, ob.password));
                                }
                                else
                                {
                                    Task.Run(() => SendHIKCommand(ob.linkHTTP, ob.username, ob.password));
                                }    
                                //SendHTTPCommand(ob.linkHTTP, ob.username, ob.password);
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

        public void SendHTTPCommand(string url, string dangNhap, string matKhau)
        {
            try
            {
                Configuration.logger.Information(url);
                WebRequest req = WebRequest.Create(url);
                req.Credentials = new System.Net.NetworkCredential(dangNhap, matKhau);
                HttpWebResponse response = (HttpWebResponse)req.GetResponse();
                //MessageBox.Show(response.ToString());
                Configuration.logger.Information(response.StatusCode.ToString());
                //Stream stream = response.GetResponseStream();
                //return new Bitmap(stream);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
            //return null;
        }

        public void SendHIKCommand(string url, string dangNhap, string matKhau)
        {
            try
            {
                //string sData = "<? xml version: \"1.0\" encoding=\"UTF-8\"?><Time><timeMode>manual</timeMode><localTime>" + dateTime.ToString("yyyy-MM-dd") + "T" + dateTime.ToString("HH:mm:ss") + "</localTime><timeZone>CST-7:00:00</timeZone></Time>";
                DateTime dateTime = DateTime.Now;
                string sData = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n<Time version=\"2.0\" xmlns=\"http://www.isapi.org/ver20/XMLSchema\">\r\n    <timeMode>manual</timeMode>\r\n    <localTime>" + dateTime.ToString("yyyy-MM-dd") + "T" + dateTime.ToString("HH:mm:ss") + "</localTime>\r\n    <timeZone>CST-7:00:00</timeZone></Time>";
                //string sData = "<? xml version: \"1.0\" encoding=\"UTF-8\"?><Time><timeMode>manual</timeMode><localTime>" + dateTime.ToString("yyyy-MM-dd") + "T" + dateTime.ToString("HH:mm:ss") + "</localTime><timeZone>CST-7:00:00</timeZone></Time>";
                //Configuration.logger.Error(sData);
                var restOptions = new RestClientOptions(url)
                {
                    Authenticator = new DigestAuthenticator(dangNhap, matKhau)
                };

                var client = new RestClient(restOptions);
                var request = new RestRequest("/ISAPI/System/time", Method.Put);
                //request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/xml");
                request.AddParameter("application/xml", sData, ParameterType.RequestBody);
                var response = client.Execute(request);
                Configuration.logger.Information(response.Content.ToString());
                //MessageBox.Show(response.Content);
                //if (response.StatusCode == System.Net.HttpStatusCode.OK)
                //{
                    
                //}
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
            //return null;
        }

        private void btnDBTime_Click(object sender, EventArgs e)
        {
            try
            {
                timerDongBoThoiGianCam_Tick(null, null);
                //ObjectDongBoThoiGianCam ob = new ObjectDongBoThoiGianCam();
                //ob.linkHTTP = "http://14.241.58.51:80/cgi-bin/global.cgi?action=setCurrentTime&time=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                //ob.username = "admin";
                //ob.password = "abcd1234";
                //SendHTTPCommand(ob.linkHTTP, ob.username, ob.password);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
         

        }

        bool isTestXoaFile = false;
        private void btnKiemTraXoaTranFile_Click(object sender, EventArgs e)
        {
            isXoaTheoDungLuong = false;
            isTestXoaFile = true;

        }

        private void timerIRControl_Tick(object sender, EventArgs e)
        {
            try
            {
                DateTime dtTime = DateTime.Now;
                //if (configs.enableIRControl && (dtTime.Hour >= 15 || dtTime.Hour <= 7))
                if (configs.enableIRControl)
                {
                    int totalMinuteNow = dtTime.Hour * 60 + dtTime.Minute;

                    int totalMinuteStart = configs.timeStartIR.Hour * 60 + configs.timeStartIR.Minute;
                    int totalMinuteStop = configs.timeStopIR.Hour * 60 + configs.timeStopIR.Minute;

                    if (totalMinuteNow >= totalMinuteStart || totalMinuteNow <= totalMinuteStop)
                    {           
                        //isONIR = true;
                        configs.batHongNgoai();       
                    }
                    else
                    {               
                        configs.tatHongNgoai();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private async void btnXoaTranIndexES_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (configs.isXoaTranIndexES)
                {   
                    #region ket noi Elasticsearch Bien So
                    string dbelasticsearch = Application.StartupPath + @"\configFile\dbelasticsearch.json";
                    if (File.Exists(dbelasticsearch))
                    {
                        //string text = File.ReadAllText(Application.StartupPath + "/configFile/dbelasticsearch.json");
                        string text = File.ReadAllText(dbelasticsearch);
                        List<NodeElastic> listNodeElastics = JsonConvert.DeserializeObject<List<NodeElastic>>(text);
                        if (listNodeElastics.Count > 0)
                        {
                            if (listNodeElastics[0].keyES != "")
                                listNodeElastics[0].keyES = CryptorEngine.Decrypt(listNodeElastics[0].keyES, true);
                            if(listNodeElastics[0].userES != "")
                                listNodeElastics[0].userES = CryptorEngine.Decrypt(listNodeElastics[0].userES, true);
                            if(listNodeElastics[0].passES != "")
                                listNodeElastics[0].passES = CryptorEngine.Decrypt(listNodeElastics[0].passES, true);

                            //MessageBox.Show(listNodeElastics[0].userES + "  " + listNodeElastics[0].passES);
                            if (listNodeElastics[0].uriES.Contains("https"))
                            {
                                var settings = new ConnectionSettings(new Uri(listNodeElastics[0].uriES))
                                    .CertificateFingerprint(listNodeElastics[0].keyES)
                                    .BasicAuthentication(listNodeElastics[0].userES, listNodeElastics[0].passES);

                                clientES = new ElasticClient(settings);
                                
                            }
                            else
                            {
                                //var node = new Uri("http://127.0.0.1:9200");
                                //var node = new Uri("http://192.168.100.23:9200");
                                //var node = new Uri(uriES);
                                //var settings = new ConnectionSettings(node);
                                var settings = new ConnectionSettings(new Uri(listNodeElastics[0].uriES))
                                    .BasicAuthentication(listNodeElastics[0].userES, listNodeElastics[0].passES);

                                clientES = new ElasticClient(settings);
                            }
                            XoaTranES();
                        }
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Information(ex.ToString());
            }
        }

        private async void XoaTranES()
        {
            try
            {
                if (configs.isXoaTranIndexES)
                {
                    for (int i = 0; i < 100; i++)
                    {
                        //xóa dữ liệu bảng biển số theo ngày cách đây 1 năm
                        string tenBangHangNgay_Xoa = "tbleventbs_" + DateTime.Now.AddYears(-1).AddDays(-i).ToString("yyyy_MM_dd");
                        if (clientES.Indices.Exists(tenBangHangNgay_Xoa).Exists)
                        {
                            Configuration.logger.Information("delete index ngày BS " + tenBangHangNgay_Xoa);
                            await clientES.Indices.DeleteAsync(tenBangHangNgay_Xoa);
                        }
                    }
                    for (int i = 0; i < 12; i++)
                    {
                        //xóa dữ liệu bảng khuôn mặt theo tháng cách đây 3 năm
                        string tenBangHangThang_Xoa = "tblevent_" + DateTime.Now.AddYears(-1).AddMonths(-i).ToString("yyyy_MM");
                        if (clientES.Indices.Exists(tenBangHangThang_Xoa).Exists)
                        {
                            Configuration.logger.Information("delete index tháng KM " + tenBangHangThang_Xoa);
                            await clientES.Indices.DeleteAsync(tenBangHangThang_Xoa);
                        }
                        //xóa dữ liệu bảng biển số theo tháng cách đây 3 năm
                        string tenBangHangThang_Xoa_BS = "tbleventbs_" + DateTime.Now.AddYears(-1).AddMonths(-i).ToString("yyyy_MM");

                        if (clientES.Indices.Exists(tenBangHangThang_Xoa_BS).Exists)
                        {
                            Configuration.logger.Information("delete index tháng BS " + tenBangHangThang_Xoa_BS);
                            await clientES.Indices.DeleteAsync(tenBangHangThang_Xoa_BS);
                        }
                    }

                    //tạo thêm bảng dữ liệu mới
                    DateTime now = DateTime.Now;
                    for (int i = 0; i < 60; i++)
                    {
                        string tenBangHangNgay = "tbleventbs_" + now.AddDays(i).ToString("yyyy_MM_dd");
                        if (!clientES.Indices.Exists(tenBangHangNgay).Exists)
                        {

                            Configuration.logger.Information("tạo bảng index BS theo ngày " + tenBangHangNgay);
                            //clientES.Indices.Create(tenBangHangNgay, c => c.Settings(s => s.Setting(UpdatableIndexSettings.MaxResultWindow, 200000)));
                            await clientES.Indices.CreateAsync(tenBangHangNgay, c => c.Map<BienSoLuuES_CoTimeZone>(m => m.AutoMap()));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Lỗi ES: " + ex.ToString());
            }
        }

        PerformanceCounter cpuCounter = new PerformanceCounter("Processor Information", "% Processor Utility", "_Total", true);
        PerformanceCounter ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");
        PerformanceCounter bytesSentCounter;
        PerformanceCounter bytesReceivedCounter;
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                //string networkInterface = "Intel[R] Ethernet Connection [17] I219-LM"; // Thay thế bằng tên giao diện mạng của bạn (ví dụ: "Wi-Fi" hoặc "Ethernet").



                while (true)
                {
                    float bytesSent = bytesSentCounter.NextValue();
                    float bytesReceived = bytesReceivedCounter.NextValue();
                    configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download Speed: " + bytesReceived / 1024 + " KM/s");
                    configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload Speed: " + bytesSent / 1024 + " KM/s");

                    Thread.Sleep(1000); // Chờ 1 giây trước khi lấy dữ liệu tiếp theo
                }

                //PerformanceCounterCategory category = new PerformanceCounterCategory("Network Interface");
                //String[] instancename = category.GetInstanceNames();

                //foreach (string name in instancename)
                //{
                //    MessageBox.Show(name);
                //    Console.WriteLine(name);
                //}
            }
            catch (Exception ex)
            {

            }
        }

        #region theardSafe for StatusStrip
        // forecolor
        delegate void SetStatusColorCallback(Color color);
        private void SetStatusStripMainDatabase(Color color)
        {
            try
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
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
            
        }
        #endregion

        int countSoLanLoiKetNoi = 0; //neu bien nay >=5 thi restart may tinh
        bool isKetNoiSQL_OK = false;
        private void databaseWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    if (!configs.IsRLDatabaseConnected())
                    {
                        //countSoLanLoiKetNoi++;
                        //if (countSoLanLoiKetNoi >= 5)
                        //    Application.Restart();

                        SetStatusStripMainDatabase(Color.Red);
                        isKetNoiSQL_OK = false;
                        configs.CloseRLDatabaseConnection();
                        // kết nối lại
                        configs.OpenRLDatabaseConnection();
                    }
                    else
                    {
                        isKetNoiSQL_OK = true;
                        countSoLanLoiKetNoi = 0;
                        SetStatusStripMainDatabase(Color.Green);
                    }    
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Reconnect Database: " + ex.ToString());
            }
        }

        private void tssGioiThieu_Click(object sender, EventArgs e)
        {
            frmAbout frm = new frmAbout();
            frm.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            PerformanceCounterCategory category = new PerformanceCounterCategory("Network Interface");
            String[] instancename = category.GetInstanceNames();

            foreach (string name in instancename)
            {
                //Console.WriteLine(name);
                MessageBox.Show(name);
            }
        }
    }

    public class ObjectDongBoThoiGianCam
    {
        public int loaiCam { get; set; }//0-Dahua, 1-hik diget
        public int idCam { get; set; }
        public string linkHTTP { get; set; }
        public string username { get; set; }
        public string password { get; set; }
    }

    public class NodeElastic
    {
        // constructor
        public NodeElastic()
        {
            uriES = "";
            userES = "";
            passES = "";
            keyES = "";
        }

        public string uriES { get; set; }
        public string userES { get; set; }
        public string passES { get; set; }
        public string keyES { get; set; }

    }

    public class BienSoLuuES_CoTimeZone
    {
        public BienSoLuuES_CoTimeZone()
        {
            CamID = 0;
            EventDateTime = DateTime.Now;
            PlateNumber = "";

            LoaiXeOto = "";
            VehicleTypeByAI = "";
            VehicleType = 0;

            MauBien = 0;
            MauXe = "";
            DauXeDuoiXe = "";

            LogoXe = 0;
            TocDoXe = 0;

            VehicleImagePath = "";
            PathImageBienSo = "";
            PathImagePhuongTien = "";
            PathImageToanCanh = "";
            PathImageToanCanhVeHinh = "";

            RecBienSo = "";
            RecPhuongTien = "";
            RecGioiHan = "";

            IsDungDinhDangBS = false;
            XacNhanXoa = false;
            LyDoBoBienSo = "";
            IsDoiChieuThanhCong = false;

            IDDoiTuong = 0;
            HoTenDoiTuong = "";
            DiaChiDoiTuong = "";
            GhiChuDoiTuong = "";
            CanBoLienHe = "";
            ChucVu = "";
            DonVi = "";
            DienThoai = "";
            NamSinhDoiTuong = "";
            BietDanhDoiTuong = "";
            VuViec = "";

            MaSoDiemGS = 0;
            MaSoHuongGS = 0;

            ViTri = "";
            KinhDo = 0.0;
            ViDo = 0.0;

            IPMay = "";

            Confidence = 0;
            Confidence_bs_format = 0;
            Confidence_mau_xe = 0;
            Confidence_loai_xe = 0;
            Confidence_dau_duoi = 0;

            RecognizeTime = 0;
            ReCheckAIBB = 0;

            Base64StringImgBienSo = "";
            Base64StringImgPhuongTien = "";


            RegVehicleID = 0;
            RegVehicleType = "";
            RegVehicleColor = "";
            RegVehicleBrand = "";
            RegVehicleModel = "";
            RegVehicleGroup = "";
            RegVehicleDetailInfo = "";
            RegOwnerCode = "";
            RegOwnerName = "";
            RegOwnerBirthday = "";
            RegOwnerSex = 0;
            RegOwnerPhone = "";
            RegOwnerAddress = "";
            RegOwnerGroup = "";
            RegOwnerCompany = "";
            RegOwnerDepartment = "";
            RegOwnerDetailInfo = "";
            RegNhom = "";
            RegNgayPhatLenhTim = "";
            RegDonViTruyTim = "";
            RegLyDoTruyTim = "";
            RegDonViCanCanhBao = "";
            RegBlackList = 0;
            RegBlackListGroupName = "";
            RegWhiteList = 0;
            RegWhiteListGroupName = "";
            RegStatus = 0;
            RegDescription = "";


        }


        public int CamID { get; set; }
        public DateTime EventDateTime { get; set; }
        public string PlateNumber { get; set; }
        public string LoaiXeOto { get; set; }
        public string VehicleTypeByAI { get; set; }
        public int VehicleType { get; set; }

        public int MauBien { get; set; }
        public string MauXe { get; set; }
        public string DauXeDuoiXe { get; set; }

        public int LogoXe { get; set; }
        public int TocDoXe { get; set; }

        public string VehicleImagePath { get; set; }
        public string PathImageBienSo { get; set; }
        public string PathImagePhuongTien { get; set; }
        public string PathImageToanCanh { get; set; }
        public string PathImageToanCanhVeHinh { get; set; }

        public string RecBienSo { get; set; }
        public string RecPhuongTien { get; set; }
        public string RecGioiHan { get; set; }

        public bool IsDungDinhDangBS { get; set; }

        public bool XacNhanXoa { get; set; }
        public string LyDoBoBienSo { get; set; }
        public bool IsDoiChieuThanhCong { get; set; }

        public int IDDoiTuong { get; set; }
        public string HoTenDoiTuong { get; set; }
        public string DiaChiDoiTuong { get; set; }
        public string GhiChuDoiTuong { get; set; }
        public string CanBoLienHe { get; set; }
        public string ChucVu { get; set; }
        public string DonVi { get; set; }
        public string DienThoai { get; set; }
        public string NamSinhDoiTuong { get; set; }
        public string BietDanhDoiTuong { get; set; }
        public string VuViec { get; set; }

        public int MaSoDiemGS { get; set; }
        public int MaSoHuongGS { get; set; }

        public string ViTri { get; set; }
        public double KinhDo { get; set; }
        public double ViDo { get; set; }

        public string IPMay { get; set; }

        public float Confidence { get; set; }
        public float Confidence_bs_format { get; set; }
        public float Confidence_mau_xe { get; set; }
        public float Confidence_loai_xe { get; set; }
        public float Confidence_dau_duoi { get; set; }

        public int RecognizeTime { get; set; }
        public int ReCheckAIBB { get; set; }

        public string Base64StringImgBienSo { get; set; }
        public string Base64StringImgPhuongTien { get; set; }

        //public string ChiTietJsonBienSoAI { get; set; }
        //public string ChiTietJsonLoaiXeAI { get; set; }

        public int RegVehicleID { get; set; }
        public string RegVehicleType { get; set; }
        public string RegVehicleColor { get; set; }
        public string RegVehicleBrand { get; set; }
        public string RegVehicleModel { get; set; }
        public string RegVehicleGroup { get; set; }
        public string RegVehicleDetailInfo { get; set; }
        public string RegOwnerCode { get; set; }
        public string RegOwnerName { get; set; }
        public string RegOwnerBirthday { get; set; }
        public int RegOwnerSex { get; set; }

        public string RegOwnerPhone { get; set; }
        public string RegOwnerAddress { get; set; }
        public string RegOwnerGroup { get; set; }
        public string RegOwnerCompany { get; set; }
        public string RegOwnerDepartment { get; set; }
        public string RegOwnerDetailInfo { get; set; }
        public string RegNhom { get; set; }
        public string RegNgayPhatLenhTim { get; set; }
        public string RegDonViTruyTim { get; set; }
        public string RegLyDoTruyTim { get; set; }
        public string RegDonViCanCanhBao { get; set; }
        public int RegBlackList { get; set; }
        public string RegBlackListGroupName { get; set; }
        public int RegWhiteList { get; set; }
        public string RegWhiteListGroupName { get; set; }
        public int RegStatus { get; set; }
        public string RegDescription { get; set; }

    }
}
