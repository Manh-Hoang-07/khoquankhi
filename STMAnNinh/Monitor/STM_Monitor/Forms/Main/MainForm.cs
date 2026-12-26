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
using STM_Monitor.Core;
using STM_Monitor.Data.Repository;
using STM_Monitor.Forms.Admin;
using STM_Monitor.Core.Common;
using STM_Monitor.Core.Machine;
using STM_Monitor.Forms.Setup.General;
using STM_Monitor.Models.Results;
using STM_Monitor.Models.Settings;
using STM_Monitor.Core.Logging;
using STM_Monitor.Core.Ui;
using STM_Monitor.Core.Monitoring;
using STM_Monitor.Core.Storage;
using STM_Monitor.Integration.Camera;

//using PowershellShowcase;

using STM_Monitor.Core.Startup;
using STM_Monitor.Core.Stores;
namespace STM_Monitor.Forms.Main
{
    public partial class MainForm : Form
    {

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
                // thông tin hiển thị đè qua about.txt; key vắng mặt thì giữ text thiết kế sẵn
                if (StaticPool.coMainFormTitle) this.Text = StaticPool.MainFormTitle;
                Environment.CurrentDirectory = Application.StartupPath;

                AppState.configs.LoadSetting();

                // cập nhật trạng thái CSDL
                tsMainDatabaseStatus.Text = "CSDL: " + AppState.configs.DatabaseEndpoint.Host + "\\" + AppState.configs.DatabaseEndpoint.Name;
                Task.Run(() => KetNoiSQL());

                ApplyScreenResolution();

                lblIPMay.Text = "IP " + AppState.configs.IPMayTinh;
                lblTenMayTinh.Text = AppState.configs.TenMayTinh;
                #region tính lịch khởi động
                if (AppState.configs.isTuDongKhoiDongLaiMayTinh)
                {
                    DateTime ngayGioKDL = DateTime.Now;
                    int giaTriBatDau = 0;
                    if (DateTime.Now > AppState.configs.gioKhoiDongLai)
                        giaTriBatDau = 1;

                    for (int i = giaTriBatDau; i < 8; i++)
                    {
                        //kiem tra ngày
                        if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Sunday" && AppState.configs.ngayKhoiDongLai[6])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Monday" && AppState.configs.ngayKhoiDongLai[0])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Tuesday" && AppState.configs.ngayKhoiDongLai[1])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Wednesday" && AppState.configs.ngayKhoiDongLai[2])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Thursday" && AppState.configs.ngayKhoiDongLai[3])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Friday" && AppState.configs.ngayKhoiDongLai[4])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Saturday" && AppState.configs.ngayKhoiDongLai[5])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                    }
                    ngayGioKDL = new DateTime(ngayGioKDL.Year, ngayGioKDL.Month, ngayGioKDL.Day, AppState.configs.gioKhoiDongLai.Hour, AppState.configs.gioKhoiDongLai.Minute, AppState.configs.gioKhoiDongLai.Second);
                    lblLichKhoiDong.Text = "Lịch khởi động lại máy tính tiếp theo: " + ngayGioKDL.ToString("dd/MM/yyyy HH:mm:ss");
                }
                else
                    lblLichKhoiDong.Text = "Lịch khởi động lại máy tính tiếp theo: Không có";
                #endregion

                #region tính lịch auto backup ElasticSearch
                if (AppState.configs.isTuDongBackUpES)
                {
                    DateTime ngayGioKDL = DateTime.Now;
                    int giaTriBatDau = 0;
                    if (DateTime.Now > AppState.configs.gioBackUpES)
                        giaTriBatDau = 1;

                    for (int i = giaTriBatDau; i < 8; i++)
                    {
                        //kiem tra ngày
                        if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Sunday" && AppState.configs.ngayBackUpES[6])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Monday" && AppState.configs.ngayBackUpES[0])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Tuesday" && AppState.configs.ngayBackUpES[1])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Wednesday" && AppState.configs.ngayBackUpES[2])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Thursday" && AppState.configs.ngayBackUpES[3])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Friday" && AppState.configs.ngayBackUpES[4])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                        else if (DateTime.Now.AddDays(i).DayOfWeek.ToString() == "Saturday" && AppState.configs.ngayBackUpES[5])
                        {
                            ngayGioKDL = DateTime.Now.AddDays(i);
                            break;
                        }
                    }
                    ngayGioKDL = new DateTime(ngayGioKDL.Year, ngayGioKDL.Month, ngayGioKDL.Day, AppState.configs.gioBackUpES.Hour, AppState.configs.gioBackUpES.Minute, AppState.configs.gioBackUpES.Second);
                    lblLichAutoBackupES.Text = "Lịch auto backup Elasticsearch tiếp theo: " + ngayGioKDL.ToString("dd/MM/yyyy HH:mm:ss");
                }
                else
                    lblLichAutoBackupES.Text = "Lịch auto backup Elasticsearch tiếp theo: Không có";
                #endregion


                if (AppState.configs.isDongBoThoiGianCamera && File.Exists(AppState.configs.dongboThoiGianFile))
                {
                    btnDBTime.Visible = true;
                }
                string linkCGIAxis = Application.StartupPath + @"\configFile\LinkCGIAxis.json";
                if (File.Exists(linkCGIAxis))
                {
                    InfraredControl.linkCGIAxis = JsonConvert.DeserializeObject<LinkCGIAxis>(File.ReadAllText(linkCGIAxis));
                }
                AppLog.Add(LogType.Info, LogModule.UI, "start chuong trinh", data: new { now = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });

                UpdateNetworkCounters();

                btnXoaTranIndexES_Click(null, null);

                //if (AppState.configs.runMinimineTabar)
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong MainForm_Load", ex);
            }
        }
        private void KetNoiSQL()
        {
            try
            {
                if (AppState.Database.CheckConnection())
                {
                    isKetNoiSQL_OK = true;
                    SetStatusStripMainDatabase(Color.Green);
                }
                else
                {
                    isKetNoiSQL_OK = false;
                    SetStatusStripMainDatabase(Color.Red);
                }    
                ReportDatabaseConnection(isKetNoiSQL_OK);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong KetNoiSQL", ex);
                
            }
        }
        // closing
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!AppState.configs.isLogin)
            {
                frmLogin frm = new frmLogin();
            Loop:
                if (frm.ShowDialog() != DialogResult.OK)
                {
                    //e.Cancel = true;
                }
                else
                {
                    if (AppState.configs.isLogin)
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
            if (AppState.configs.isLogin)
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
            AppState.configs.isLogin = false;

            miLogin.Enabled = true;
            miChangePassword.Enabled = miLogOut.Enabled = false;
            miCaiDat.Enabled = false;
        }

        private void miChangePassword_Click(object sender, EventArgs e)
        {
            if (AppState.configs.isLogin)
            {
                frmChangePassword frm = new frmChangePassword();
                frm.ShowDialog();
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            //if (AppState.configs.runMinimineTabar)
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
                if (AppState.configs.isTuDongKhoiDongLaiMayTinh)
                {
                    //kiem tra giờ khởi động lại
                    if (DateTime.Now.Hour == AppState.configs.gioKhoiDongLai.Hour && DateTime.Now.Minute == AppState.configs.gioKhoiDongLai.Minute && DateTime.Now.Second < 5)
                    {
                        //kiem tra ngày
                        if (DateTime.Now.DayOfWeek.ToString() == "Sunday" && AppState.configs.ngayKhoiDongLai[6])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Monday" && AppState.configs.ngayKhoiDongLai[0])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Tuesday" && AppState.configs.ngayKhoiDongLai[1])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Wednesday" && AppState.configs.ngayKhoiDongLai[2])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Thursday" && AppState.configs.ngayKhoiDongLai[3])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Friday" && AppState.configs.ngayKhoiDongLai[4])
                            restartComputer("Khoi dong lai theo lich trinh");
                        else if (DateTime.Now.DayOfWeek.ToString() == "Saturday" && AppState.configs.ngayKhoiDongLai[5])
                            restartComputer("Khoi dong lai theo lich trinh");
                    }
                }
                else
                    lblLichKhoiDong.Text = "Lịch khởi động lại máy tính tiếp theo: Không có";

                if (AppState.configs.isTuDongBackUpES)
                {
                    #region xoa du lieu backup tu dong
                    if (DateTime.Now.Hour == 2 && DateTime.Now.Minute < 30 && AppState.configs.soNgayLuuTruBackup > 0)
                    {
                        //đưa danh sách thư mục xóa vào hàng đợi
                        if (!isRuningDelData)
                        {
                            DateTime datetimeDel = DateTime.Now.AddDays(-AppState.configs.soNgayLuuTruBackup);
                            string imageFolder = AppState.configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            AppState.recycleController.AddFolder(imageFolder);
                            AppLog.Add(LogType.Info, LogModule.UI, "Xoa du lieu tu dong theo thoi gian", data: new { imageFolder = imageFolder });
                            datetimeDel = datetimeDel.AddDays(-1);
                            imageFolder = AppState.configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            AppState.recycleController.AddFolder(imageFolder);
                            AppLog.Add(LogType.Info, LogModule.UI, "Xoa du lieu tu dong theo thoi gian", data: new { imageFolder = imageFolder });
                            datetimeDel = datetimeDel.AddDays(-1);
                            imageFolder = AppState.configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            AppState.recycleController.AddFolder(imageFolder);
                            AppLog.Add(LogType.Info, LogModule.UI, "Xoa du lieu tu dong theo thoi gian", data: new { imageFolder = imageFolder });
                            datetimeDel = datetimeDel.AddDays(-1);
                            imageFolder = AppState.configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            AppState.recycleController.AddFolder(imageFolder);
                            AppLog.Add(LogType.Info, LogModule.UI, "Xoa du lieu tu dong theo thoi gian", data: new { imageFolder = imageFolder });
                            datetimeDel = datetimeDel.AddDays(-1);
                            imageFolder = AppState.configs.outputES + @"\" + datetimeDel.ToString("yyyy_MM_dd");
                            AppState.recycleController.AddFolder(imageFolder);
                            AppLog.Add(LogType.Info, LogModule.UI, "Xoa du lieu tu dong theo thoi gian", data: new { imageFolder = imageFolder });


                            isRuningDelData = true;
                        }

                    }
                    else
                        isRuningDelData = false;


                    #endregion

                    if (DateTime.Now.Hour == AppState.configs.gioBackUpES.Hour && DateTime.Now.Minute == AppState.configs.gioBackUpES.Minute && DateTime.Now.Second < 5)
                    {
                        if (!isDangChayBackupCSDLES)
                        {
                            //kiem tra ngày
                            if (DateTime.Now.DayOfWeek.ToString() == "Sunday" && AppState.configs.ngayBackUpES[6])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Monday" && AppState.configs.ngayBackUpES[0])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Tuesday" && AppState.configs.ngayBackUpES[1])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Wednesday" && AppState.configs.ngayBackUpES[2])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Thursday" && AppState.configs.ngayBackUpES[3])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Friday" && AppState.configs.ngayBackUpES[4])
                                Task.Run(() => BackupCSDLES());
                            else if (DateTime.Now.DayOfWeek.ToString() == "Saturday" && AppState.configs.ngayBackUpES[5])
                                Task.Run(() => BackupCSDLES());

                            XoaTranES();
                        }
                    }
                    else
                        isDangChayBackupCSDLES = false;
                }
                else
                    lblLichAutoBackupES.Text = "Lịch auto backup Elasticsearch tiếp theo: Không có";

                if(AppState.configs.isTestBackupES)
                {
                    AppState.configs.isTestBackupES = false;
                    Task.Run(() => BackupCSDLES());
                }

                #region giám sát phần mềm
                if (AppState.configs.isBatPMKhiKhongChay1)
                {
                    tssCountBatTat1.Text = "1_: " + countBienDemPMTat[0].ToString();
                    if (countBienDemPMTat[0] > AppState.configs.soLanDemKhoiDongPhanMem)
                    {
                        //bat phan mem
                        lastOpenPM[0] = DateTime.Now;
                        countBienDemPMTat[0] = 0;

                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.WorkingDirectory = Path.GetDirectoryName(AppState.configs.duongDanPM1);
                        proc.StartInfo.FileName = AppState.configs.duongDanPM1; ;
                        proc.Start();
                                          
                    }
                }

                if (AppState.configs.isBatPMKhiKhongChay2)
                {
                    tssCountBatTat2.Text = "2_: " + countBienDemPMTat[1].ToString();
                    if (countBienDemPMTat[1] > AppState.configs.soLanDemKhoiDongPhanMem)
                    {
                        //bat phan mem
                        lastOpenPM[1] = DateTime.Now;
                        countBienDemPMTat[1] = 0;
                       
                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.WorkingDirectory = Path.GetDirectoryName(AppState.configs.duongDanPM2);
                        proc.StartInfo.FileName = AppState.configs.duongDanPM2; ;
                        proc.Start();
                      
                    }
                }

                if (AppState.configs.isBatPMKhiKhongChay3)
                {
                    tssCountBatTat3.Text = "3_: " + countBienDemPMTat[2].ToString();
                    if (countBienDemPMTat[2] > AppState.configs.soLanDemKhoiDongPhanMem)
                    {
                        //bat phan mem
                        lastOpenPM[2] = DateTime.Now;
                        countBienDemPMTat[2] = 0;

                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.StartInfo.WorkingDirectory = Path.GetDirectoryName(AppState.configs.duongDanPM3);
                        proc.StartInfo.FileName = AppState.configs.duongDanPM3; ;
                        proc.Start();
                    
                    }
                }

                #endregion

                if (DateTime.Now.Hour == 3 && DateTime.Now.Minute < 30 && isDaChayXoaFileVideoTuDong == false)
                {
                    isDaChayXoaFileVideoTuDong = true;
                    Task.Run(() => XoaFileVideo(AppState.configs.isTuDongXoaFolderVideo, AppState.configs.tenFolderVideo));
                    Task.Run(() => XoaFileVideo(AppState.configs.isTuDongXoaFolderVideo2, AppState.configs.tenFolderVideo2));

                    btnXoaTranIndexES_Click(null, null);
                }
                else
                {
                    isDaChayXoaFileVideoTuDong = false;
                }

                #region xoa du lieu tu dong tu 22 den 23 gio
                //MessageBox.Show(AppState.configs.CheDoXoaDuLieu.ToString());
                DateTime dtTime = DateTime.Now;
                //if (dtTime.Hour == 23)       
                //if ((dtTime.Hour == 1) || (dtTime.Hour == 4))
                if (((dtTime.Hour == 1 && dtTime.Minute < 3) || isTestXoaFile) && !isXoaTheoDungLuong)
                {
                    AppLog.Add(LogType.Info, LogModule.UI, "Kiểm tra xóa file", data: new { hour = dtTime.Hour, isTestXoaFile = isTestXoaFile });
                    isTestXoaFile = false;
                    isXoaTheoDungLuong = true;
                    //if (dtTime.Minute <= 1)
                    {
                        if (AppState.configs.isTuDongXoaFolderAnh)
                        {
                            try
                            {
                                string tenOCung = AppState.configs.tenFolderAnh.Substring(0, 1).ToUpper();
                                double freespace = 0;

                                if (DiskHelper.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                                {
                                    if (freespace <= AppState.configs.dungLuongXoaTran)
                                    {
                                        xoaFileTheoDungLuong(false, AppState.configs.tenFolderAnh);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timer1_Tick", ex);
                            }
                        }
                        if (AppState.configs.isTuDongXoaFolderAnh2)
                        {
                            try
                            {
                                string tenOCung = AppState.configs.tenFolderAnh2.Substring(0, 1).ToUpper();
                                double freespace = 0;

                                if (DiskHelper.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                                {
                                    if (freespace <= AppState.configs.dungLuongXoaTran2)
                                    {
                                        xoaFileTheoDungLuong(false, AppState.configs.tenFolderAnh2);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timer1_Tick", ex);
                            }
                        }
                        if (AppState.configs.isTuDongXoaFolderAnh3)
                        {
                            try
                            {
                                string tenOCung = AppState.configs.tenFolderAnh3.Substring(0, 1).ToUpper();
                                double freespace = 0;

                                if (DiskHelper.CheckDungLuongFreeOCung(tenOCung, ref freespace))
                                {
                                    if (freespace <= AppState.configs.dungLuongXoaTran3)
                                    {
                                        xoaFileTheoDungLuong(false, AppState.configs.tenFolderAnh3);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timer1_Tick", ex);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi timer1", ex);
            }    
        }
        public async Task XoaFileTheoDanhSachFolder()
        {

            Action myaction = () => {
                try
                {
                    for (int i = 0; i < listFolderCanXoas.Count; i++)
                    {
                        DeleteImageFolder(listFolderCanXoas[i]);
                    }
                    listFolderCanXoas.Clear();

                    isXoaTheoDungLuong = false;
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong XoaFileTheoDanhSachFolder", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

            // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
        }
 

        // Xóa bằng .NET, không ghép đường dẫn vào câu lệnh: tên thư mục có thể chứa ; & $ và sẽ bị chạy như lệnh (quyền admin).
        private static void DeleteImageFolder(string path)
        {
            try
            {
                var folder = new DirectoryInfo(Path.GetFullPath(path));
                if (!folder.Exists) return;

                string[] roots = { AppState.configs.tenFolderAnh, AppState.configs.tenFolderAnh2, AppState.configs.tenFolderAnh3 };
                bool inside = roots.Any(root => !string.IsNullOrWhiteSpace(root)
                    && folder.FullName.StartsWith(Path.GetFullPath(root).TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase));
                if (!inside)
                {
                    AppLog.Add(LogType.Warning, LogModule.UI, "Không xóa thư mục nằm ngoài thư mục ảnh đã cấu hình", data: new { path = folder.FullName });
                    return;
                }
                DeleteTree(folder);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DeleteImageFolder: " + path, ex);
            }
        }

        // Một file bị khóa không làm dừng cả lượt xóa. Junction / symlink chỉ gỡ liên kết, không đi vào xóa dữ liệu bên kia.
        private static void DeleteTree(DirectoryInfo folder)
        {
            if ((folder.Attributes & FileAttributes.ReparsePoint) == 0)
            {
                foreach (FileInfo file in folder.GetFiles())
                {
                    try
                    {
                        if (file.IsReadOnly) file.IsReadOnly = false;
                        file.Delete();
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Không xóa được file: " + file.FullName, ex);
                    }
                }
                foreach (DirectoryInfo child in folder.GetDirectories())
                    DeleteTree(child);
            }
            try
            {
                folder.Attributes &= ~FileAttributes.ReadOnly;
                folder.Delete();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không xóa được thư mục: " + folder.FullName, ex);
            }
        }

        // Đường dẫn Windows không chứa dấu " nên bọc trong ngoặc kép là đủ; bỏ \ cuối để không thoát mất dấu ngoặc.
        private static string QuotePath(string path)
        {
            string p = path.Replace("\"", "").TrimEnd('\\');
            if (p.EndsWith(":")) p += "\\.";
            return "\"" + p + "\"";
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
                                        //AppState.recycleController.AddFolder(folderXoas[i]);
                                        //Configuration.logger.Warning("Xoa du lieu tu dong theo dung luong1: " + folderXoas[i]);
                                        MessageBox.Show("Xoa du lieu tu dong theo dung luong1: " + folderXoas[i]);
                                    }
                                }
                                else //xoa ca thu muc thang
                                {
                                    ////AppState.recycleController.AddFolder(folderCuNhat);
                                    //if (!listFolderCanXoas.Contains(folderCuNhat))
                                    //    listFolderCanXoas.Add(folderCuNhat);
                                    //Configuration.logger.Warning("Xoa du lieu tu dong theo dung luong2: " + folderCuNhat);
                                    MessageBox.Show("Xoa du lieu tu dong theo dung luong2: " + folderCuNhat);
                                }
                            }
                            else //xoa thu muc thang
                            {
                                ////AppState.recycleController.AddFolder(folderCuNhat);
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
                                        //AppState.recycleController.AddFolder(folderXoas[i]);
                                        AppLog.Add(LogType.Warning, LogModule.UI, "Xoa du lieu tu dong theo dung luong1", data: new { folderXoas = folderXoas[i] });
                                    }
                                }
                                else //xoa ca thu muc thang
                                {
                                    //AppState.recycleController.AddFolder(folderCuNhat);
                                    if (!listFolderCanXoas.Contains(folderCuNhat))
                                        listFolderCanXoas.Add(folderCuNhat);
                                    AppLog.Add(LogType.Warning, LogModule.UI, "Xoa du lieu tu dong theo dung luong2", data: new { folderCuNhat = folderCuNhat });
                                }
                            }
                            else //xoa thu muc thang
                            {
                                //AppState.recycleController.AddFolder(folderCuNhat);
                                if (!listFolderCanXoas.Contains(folderCuNhat))
                                    listFolderCanXoas.Add(folderCuNhat);
                                AppLog.Add(LogType.Warning, LogModule.UI, "1_Xoa du lieu tu dong theo dung luong3", data: new { folderCuNhat = folderCuNhat });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong xoaFileTheoDungLuong", ex);
            }
        }
        private void XoaFileVideo(bool isTuDongXoaFolderVideo, string tenFolderVideo)
        {
            try
            {
                if (isTuDongXoaFolderVideo)
                {
                    UiHelper.SetControlPropertyValue(lblXoaFileVideo, "Text", "Xóa file video đang chạy lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                    Queue imagePathDel = new Queue();

                    //string imageFolderOriginal = AppState.configs.tenFolderVideo;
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
                            AppState.recycleController.AddFolder(imagePathDelString);

                        System.Threading.Thread.Sleep(1000);
                    }
                    UiHelper.SetControlPropertyValue(lblXoaFileVideo, "Text", "Xóa file video đã xong lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Xoa file Video", ex);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DeleteDirectory", ex);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi RestartAPP", ex);
            }
        }

        // Gọi thẳng QRes.exe trong thư mục phần mềm (chỉ quản trị ghi được). Không chạy file bat ở C:\SetDoPhanGiai:
        // user thường tạo được thư mục đó và đặt file của họ vào để chạy bằng quyền admin.
        private static void ApplyScreenResolution()
        {
            if (!AppState.configs.isSetDoPhanGiai) return;
            int width = AppState.configs.chieuRong, height = AppState.configs.chieuCao;
            if (width <= 0 || height <= 0) return;
            Rectangle screen = Screen.PrimaryScreen.Bounds;
            if (screen.Width == width && screen.Height == height) return;

            string folder = Path.Combine(Application.StartupPath, "SetDoPhanGiai");
            string qres = Path.Combine(folder, "QRes.exe");
            if (!File.Exists(qres)) return;
            Process.Start(new ProcessStartInfo(qres, "/x:" + width + " /y:" + height)
            {
                WorkingDirectory = folder,
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }

        // Gọi thẳng shutdown.exe của Windows, không qua Restart.lnk: bộ cài không có file đó nên máy cài mới không khởi động lại được.
        private static ProcessStartInfo CreateRestartStartInfo()
        {
            return new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "shutdown.exe"), "-r -t 01")
            {
                UseShellExecute = false,
                CreateNoWindow = true
            };
        }

        private void restartComputer(string lidoKhoiDongLai)
        {
            AppLog.Add(LogType.Info, LogModule.UI, "Khởi động lại máy tính", data: new { reason = lidoKhoiDongLai });
            Process.Start(CreateRestartStartInfo());
        }

        bool isDangChayBackupCSDLES = false;
        
        private void BackupCSDLES()
        {
            try
            {
                isDangChayBackupCSDLES = true;
                string tenFolderBackup = AppState.configs.inputES.Substring(AppState.configs.inputES.LastIndexOf("\\") + 1);
                string output = AppState.configs.outputES + "\\" + DateTime.Now.ToString("yyyy_MM_dd");
                //tao folder
                DiskHelper.CreateDirectory(output);
                output = output + "\\" + tenFolderBackup;
                DiskHelper.CreateDirectory(output);

                // gọi thẳng xcopy, không qua PowerShell; /i /y để không dừng lại hỏi khi chạy ẩn
                var startInfo = new ProcessStartInfo()
                {
                    FileName = Path.Combine(Environment.SystemDirectory, "xcopy.exe"),
                    Arguments = QuotePath(AppState.configs.inputES) + " " + QuotePath(output) + " /c /s /i /y",
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                Process.Start(startInfo);

                AppLog.Add(LogType.Info, LogModule.UI, "Tao backup tai", data: new { output = output });


            }
            catch (Exception ex)
            {        
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong BackupCSDLES", ex);
            }
        }

        private void miCaiDat_Click(object sender, EventArgs e)
        {
            frmOption frm = new frmOption();
            frm.ShowDialog();

            lblIPMay.Text = "IP " + AppState.configs.IPMayTinh;
            lblTenMayTinh.Text = AppState.configs.TenMayTinh;

            try
            {
                UpdateNetworkCounters();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong miCaiDat_Click", ex);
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
                if (AppState.configs.isGiamSatPMKhiBiTreo1 || AppState.configs.isBatPMKhiKhongChay1)
                {
                    try
                    {
                        bool isPMDangChay = ProcessMonitor.checkRunning(AppState.configs.tenPhanMem1);

                        if (isPMDangChay)
                        {
                            countBienDemPMTat[0] = 0;
                            UiHelper.SetControlPropertyValue(lblBatPhanMem1, "Text", "Phần mềm: " + AppState.configs.tenPhanMem1 + " đang chạy");
                            TrangThaiPM1 = AppState.configs.tenPhanMemLuuSQL1 + " đang chạy";
                            if (AppState.configs.isGiamSatPMKhiBiTreo1)
                            {
                                //kiem tra su ton tai cua file 
                                if (File.Exists(AppState.configs.duongDanPM1 + ".txt"))
                                {
                                    UiHelper.SetControlPropertyValue(lblGiamSat1, "Text", "Giám sát PM: " + AppState.configs.tenPhanMem1 + " _ ...");
                                    countBienDemPMTreo[0] = 0;
                                    File.Delete(AppState.configs.duongDanPM1 + ".txt");
                                }
                                else
                                {
                                    countBienDemPMTreo[0]++;
                                    UiHelper.SetControlPropertyValue(lblGiamSat1, "Text", "Giám sát PM: " + AppState.configs.tenPhanMem1 + " _ ???");
                                }
                            }
                        }
                        else
                        {
                            countBienDemPMTreo[0] = 0;

                            if (AppState.configs.isBatPMKhiKhongChay1 && lastOpenPM[0].AddSeconds(10) < DateTime.Now)
                                countBienDemPMTat[0]++;
                            TrangThaiPM1 = AppState.configs.tenPhanMemLuuSQL1 + " đang dừng";
                            UiHelper.SetControlPropertyValue(lblBatPhanMem1, "Text", "Phần mềm: " + AppState.configs.tenPhanMem1 + " đang tắt");
                            if (GiaiThichCBPhanMem == "")
                                GiaiThichCBPhanMem = TrangThaiPM1;
                            else
                                GiaiThichCBPhanMem += "; " + TrangThaiPM1;

                        }
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerGiamSat_Tick", ex);
                    }
                }
                else
                {
                    UiHelper.SetControlPropertyValue(lblBatPhanMem1, "Text", "GS Bật tắt:");
                    UiHelper.SetControlPropertyValue(lblGiamSat1, "Text", "GS hoạt động:");
                    TrangThaiPM1 = "";
                }

                if (AppState.configs.isGiamSatPMKhiBiTreo2 || AppState.configs.isBatPMKhiKhongChay2)
                {
                    try
                    {
                        bool isPMDangChay = ProcessMonitor.checkRunning(AppState.configs.tenPhanMem2);

                        if (isPMDangChay)
                        {
                            countBienDemPMTat[1] = 0;
                            UiHelper.SetControlPropertyValue(lblBatPhanMem2, "Text", "Phần mềm: " + AppState.configs.tenPhanMem2 + " đang chạy");
                            TrangThaiPM2 = AppState.configs.tenPhanMemLuuSQL2 + " đang chạy";
                            if (AppState.configs.isGiamSatPMKhiBiTreo2)
                            {
                                //kiem tra su ton tai cua file 
                                if (File.Exists(AppState.configs.duongDanPM2 + ".txt"))
                                {
                                    UiHelper.SetControlPropertyValue(lblGiamSat2, "Text", "Giám sát PM: " + AppState.configs.tenPhanMem2 + " _ ...");
                                    countBienDemPMTreo[1] = 0;
                                    File.Delete(AppState.configs.duongDanPM2 + ".txt");
                                }
                                else
                                {

                                    countBienDemPMTreo[1]++;
                                    UiHelper.SetControlPropertyValue(lblGiamSat2, "Text", "Giám sát PM: " + AppState.configs.tenPhanMem2 + " _ ???");
                                }
                            }
                        }
                        else
                        {
                            countBienDemPMTreo[1] = 0;

                            if (AppState.configs.isBatPMKhiKhongChay2 && lastOpenPM[1].AddSeconds(10) < DateTime.Now)
                                countBienDemPMTat[1]++;
                            TrangThaiPM2 = AppState.configs.tenPhanMemLuuSQL2 + " đang dừng";
                            UiHelper.SetControlPropertyValue(lblBatPhanMem2, "Text", "Phần mềm: " + AppState.configs.tenPhanMem2 + " đang tắt");
                            if (GiaiThichCBPhanMem == "")
                                GiaiThichCBPhanMem = TrangThaiPM2;
                            else
                                GiaiThichCBPhanMem += "; " + TrangThaiPM2;
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerGiamSat_Tick", ex);
                    }
                }
                else
                {
                    UiHelper.SetControlPropertyValue(lblBatPhanMem2, "Text", "GS Bật tắt:");
                    UiHelper.SetControlPropertyValue(lblGiamSat2, "Text", "GS hoạt động:");
                    TrangThaiPM2 = "";
                }

                if (AppState.configs.isGiamSatPMKhiBiTreo3 || AppState.configs.isBatPMKhiKhongChay3)
                {
                    try
                    {
                        bool isPMDangChay = ProcessMonitor.checkRunning(AppState.configs.tenPhanMem3);

                        if (isPMDangChay)
                        {
                            countBienDemPMTat[2] = 0;
                            UiHelper.SetControlPropertyValue(lblBatPhanMem3, "Text", "Phần mềm: " + AppState.configs.tenPhanMem3 + " đang chạy");
                            TrangThaiPM3 = AppState.configs.tenPhanMemLuuSQL3 + " đang chạy";
                            if (AppState.configs.isGiamSatPMKhiBiTreo3)
                            {
                                //kiem tra su ton tai cua file 
                                if (File.Exists(AppState.configs.duongDanPM3 + ".txt"))
                                {
                                    UiHelper.SetControlPropertyValue(lblGiamSat3, "Text", "Giám sát PM: " + AppState.configs.tenPhanMem3 + " _ ...");
                                    countBienDemPMTreo[2] = 0;
                                    File.Delete(AppState.configs.duongDanPM3 + ".txt");
                                }
                                else
                                {

                                    countBienDemPMTreo[2]++;
                                    UiHelper.SetControlPropertyValue(lblGiamSat3, "Text", "Giám sát PM: " + AppState.configs.tenPhanMem3 + " _ ???");
                                }
                            }
                        }
                        else
                        {
                            countBienDemPMTreo[2] = 0;

                            if (AppState.configs.isBatPMKhiKhongChay3 && lastOpenPM[2].AddSeconds(10) < DateTime.Now)
                                countBienDemPMTat[2]++;
                            TrangThaiPM3 = AppState.configs.tenPhanMemLuuSQL3 + " đang dừng";
                            UiHelper.SetControlPropertyValue(lblBatPhanMem3, "Text", "Phần mềm: " + AppState.configs.tenPhanMem3 + " đang tắt");
                            if (GiaiThichCBPhanMem == "")
                                GiaiThichCBPhanMem = TrangThaiPM3;
                            else
                                GiaiThichCBPhanMem += "; " + TrangThaiPM3;
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerGiamSat_Tick", ex);
                    }
                }
                else
                {
                    UiHelper.SetControlPropertyValue(lblBatPhanMem3, "Text", "GS Bật tắt:");
                    UiHelper.SetControlPropertyValue(lblGiamSat3, "Text", "GS hoạt động:");
                    TrangThaiPM3 = "";
                }

                ApplyScreenResolution();
                DocDungLuongOCungCPURAM(GiaiThichCBPhanMem);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerGiamSat_Tick", ex);
            }
            

        }
        string Last_GiaiThichCBPhanCung = "";
        DateTime lastEventLuuSQL = DateTime.Now.AddMinutes(-1);
        // "đã dùng/tổng" của một ổ theo định dạng cũ; rỗng nếu máy không có ổ đó
        private static string MoTaOCu(string tenO, double donVi, string kyHieu)
        {
            try
            {
                DriveInfo di = new DriveInfo(tenO);
                if (!di.IsReady) return "";
                return ((di.TotalSize - di.TotalFreeSpace) / donVi).ToString("N2") + "/" + (di.TotalSize / donVi).ToString("N2") + "(" + kyHieu + ")";
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong MoTaOCu", ex);
                return "";
            }
        }

        string noiDungODia = null;   // chỉ vẽ lại danh sách ổ khi nội dung đổi

        private void HienThiODia(List<DiskStatus> disks)
        {
            if (pnlDisks.InvokeRequired)
            {
                pnlDisks.Invoke(new Action<List<DiskStatus>>(HienThiODia), disks);
                return;
            }
            string noiDung = string.Join("\n", disks.Select(d => d.Text + d.Warning));
            if (noiDung == noiDungODia) return;
            noiDungODia = noiDung;

            pnlDisks.SuspendLayout();
            foreach (Control c in pnlDisks.Controls.Cast<Control>().ToList())
                c.Dispose();
            foreach (DiskStatus d in disks)
            {
                pnlDisks.Controls.Add(new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,   // dòng dài: rê chuột để xem đủ
                    Size = new Size(pnlDisks.Width - SystemInformation.VerticalScrollBarWidth - 2, pnlDisks.Font.Height + 1),
                    Margin = new Padding(0, 0, 0, 2),
                    ForeColor = d.Warning ? Color.Red : Color.FromArgb(30, 41, 59),
                    Text = d.Text
                });
            }
            pnlDisks.ResumeLayout(true);
        }

        public async Task DocDungLuongOCungCPURAM(string GiaiThichCBPhanMem)
        {

            Action myaction = () => {
                try
                {
                    bool isCanhBaoCpu = false;
                    bool isCanhBaoRam = false;
                    string GiaiThichCBPhanCung = "";

                    string cpu_sql = "";
                    string ram_sql = "";
                    string download_sql = "";
                    string upload_sql = "";
                    string ssd_sql = "";
                    string data_sql = "";
                                        
                    if (AppState.configs.isGiamSatCPURam)
                    {
                        int cpuUsage = (int)Math.Round(cpuCounter.NextValue());
                        UiHelper.SetControlPropertyValue(lblCPU, "Text", cpuUsage + "%");
                        cpu_sql = cpuUsage + "%";

                        // RAM vật lý đã sử dụng / tổng
                        double ramTrong, ramTong;
                        bool docDuocRam = MachineHardware.TryGetMemory(out ramTrong, out ramTong);
                        ram_sql = docDuocRam ? (ramTong - ramTrong).ToString("N1") + "/" + ramTong.ToString("N1") + " GB" : "Không rõ";
                        UiHelper.SetControlPropertyValue(lblRam, "Text", ram_sql);
                        if (cpuUsage > 90)
                        {
                            isCanhBaoCpu = true;
                            if(GiaiThichCBPhanCung == "")
                                GiaiThichCBPhanCung = "Cảnh báo CPU " + cpu_sql;
                            else
                                GiaiThichCBPhanCung += "; Cảnh báo CPU " + cpu_sql;
                        }
                        if (docDuocRam && ramTrong < 0.1 * ramTong)
                        {
                            isCanhBaoRam = true;
                            if (GiaiThichCBPhanCung == "")
                                GiaiThichCBPhanCung = "Cảnh báo RAM " + ram_sql;
                            else
                                GiaiThichCBPhanCung += "; Cảnh báo RAM " + ram_sql;
                        }
                    }

                    UpdateNetworkCounters();
                    float bytesSent = bytesSentCounter.NextValue();
                    float bytesReceived = bytesReceivedCounter.NextValue();
                    //hiện thị theo Kbps
                    float bytesReceived_Kbps = (bytesReceived / 1024) * 8;
                    float bytesSent_Kbps = (bytesSent / 1024) * 8;
                    float bytesReceived_Mbps = (bytesReceived / 1024 / 1024) * 8;
                    float bytesSent_Mbps = (bytesSent / 1024 / 1024) * 8;
                    if (bytesReceived_Mbps >= 0.1)
                    {
                        UiHelper.SetControlPropertyValue(lblNetworkDownload, "Text", bytesReceived_Mbps.ToString("N1") + " Mbps");
                        download_sql = bytesReceived_Mbps.ToString("N1") + " Mbps";
                        
                    }
                    else
                    {
                        UiHelper.SetControlPropertyValue(lblNetworkDownload, "Text", bytesReceived_Kbps.ToString("N1") + " Kbps");
                        download_sql = bytesReceived_Kbps.ToString("N1") + " Kbps";
                    }

                    if (bytesSent_Mbps >= 0.1)
                    {
                        UiHelper.SetControlPropertyValue(lblNetworkUpload, "Text", bytesSent_Mbps.ToString("N1") + " Mbps");
                        upload_sql = bytesSent_Mbps.ToString("N1") + " Mbps";
                    }
                    else
                    {
                        UiHelper.SetControlPropertyValue(lblNetworkUpload, "Text", bytesSent_Kbps.ToString("N1") + " Kbps");
                        upload_sql = bytesSent_Kbps.ToString("N1") + " Kbps";
                    }

                    // hai cột cũ (ổ C, ổ D) vẫn ghi để phần mềm xem bản cũ còn hiển thị được
                    if (AppState.configs.isGiamSatDiskSSD)
                        ssd_sql = MoTaOCu("C", 1024d * 1024 * 1024, "GB");
                    if (AppState.configs.isGiamSatDiskData)
                        data_sql = MoTaOCu("D", 1024d * 1024 * 1024 * 1024, "TB");

                    // mọi ổ đĩa và sức khỏe ổ cứng
                    List<DiskStatus> disks = MachineHardware.GetVolumes(AppState.configs.isGiamSatDiskSSD, AppState.configs.isGiamSatDiskData);
                    if (AppState.configs.isGiamSatDiskSSD || AppState.configs.isGiamSatDiskData)
                        disks.AddRange(MachineHardware.GetPhysicalDisks());
                    HienThiODia(disks);

                    foreach (DiskStatus disk in disks.Where(d => d.Warning))
                    {
                        // phần trăm làm tròn để nội dung cảnh báo không đổi liên tục (đổi là ghi thêm dòng)
                        string loi = disk.Kind == DiskStatus.Physical ? "Cảnh báo ổ cứng: " + disk.Text
                            : disk.TotalGb > 0 ? "Cảnh báo ổ " + disk.Name + " đã dùng " + Math.Ceiling(100 - disk.FreeGb.Value * 100 / disk.TotalGb.Value) + "%"
                            : "Cảnh báo ổ " + disk.Text;
                        GiaiThichCBPhanCung += (GiaiThichCBPhanCung == "" ? "" : "; ") + loi;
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

                            // ghi cảnh báo (lỗi DB đã được ghi log, vòng giám sát vẫn chạy tiếp)
                            AppState.Database.Try(() => { AppState.configs.Monitor.InsertAlert(AppState.configs.IPMayTinh, AppState.configs.masoMayTinh, AppState.configs.TenMayTinh, isLuuCanhBaoPhanCung, GiaiThichCBPhanCung, isLuuCanhBaoPhanMem, GiaiThichCBPhanMem); return true; }, false);
                        }
                    }
                    //cập nhật trạng thái máy vào CSDL (giờ cập nhật lấy theo đồng hồ máy chủ PostgreSQL)
                    var trangThai = new MonitorStatus
                    {
                        Cpu = cpu_sql, Ram = ram_sql, Download = download_sql, Upload = upload_sql, SsdDisk = ssd_sql, DataDisk = data_sql,
                        Software1Name = AppState.configs.tenPhanMemLuuSQL1, Software1Status = TrangThaiPM1,
                        Software2Name = AppState.configs.tenPhanMemLuuSQL2, Software2Status = TrangThaiPM2,
                        Software3Name = AppState.configs.tenPhanMemLuuSQL3, Software3Status = TrangThaiPM3
                    };
                    AppState.Database.Try(() => { AppState.configs.Monitor.SaveDisks(AppState.configs.masoMayTinh, disks); return true; }, false);
                    int soDong = AppState.Database.Try(() => AppState.configs.Monitor.UpdateStatus(AppState.configs.masoMayTinh, trangThai), -1);
                    if (soDong == 0)
                        AppLog.Add(LogType.Warning, LogModule.UI, "Máy mã số chưa được khai báo trong tbl_monitored_computers (khai báo ở STM_CanhBao_Server/Client).", data: new { masoMayTinh = AppState.configs.masoMayTinh });
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DocDungLuongOCungCPURAM", ex);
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
            File.WriteAllText(AppState.configs.dongboThoiGianFile, result_XaBon);
        }

        private void timerDongBoThoiGianCam_Tick(object sender, EventArgs e)
        {
            Task.Run(() => DongBoThoiGianCamera());
        }

        // Mật khẩu gõ tay vào file ở dạng rõ: mã hóa DPAPI rồi ghi lại. Ghi lỗi thì vẫn đồng bộ giờ, lần sau thử lại.
        private static void ProtectCameraSyncFile(List<ObjectDongBoThoiGianCam> cameras)
        {
            bool changed = false;
            foreach (ObjectDongBoThoiGianCam cam in cameras)
            {
                if (!STM.Shared.Security.MasterKey.IsPlain(cam.password)) continue;
                cam.password = STM_Monitor.Core.Stores.ConnectionStore.Protect(cam.password);
                changed = true;
            }
            if (!changed) return;
            try
            {
                string path = AppState.configs.dongboThoiGianFile, tmp = path + ".tmp";
                File.WriteAllText(tmp, JsonConvert.SerializeObject(cameras, Newtonsoft.Json.Formatting.Indented));
                File.Replace(tmp, path, null);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không ghi lại được file đồng bộ giờ với mật khẩu đã mã hóa", ex);
            }
        }

        private void DongBoThoiGianCamera()
        {
            try
            {
                if (AppState.configs.isDongBoThoiGianCamera && File.Exists(AppState.configs.dongboThoiGianFile))
                {
                    string thongTin = File.ReadAllText(AppState.configs.dongboThoiGianFile);
                    if (thongTin != "" && thongTin.Contains("[") && thongTin.Contains("]"))
                    {
                        List<ObjectDongBoThoiGianCam> listDongBoThoiGianCams = JsonConvert.DeserializeObject<List<ObjectDongBoThoiGianCam>>(thongTin);
                        ProtectCameraSyncFile(listDongBoThoiGianCams);
                        if (listDongBoThoiGianCams.Count > 0)
                        {
                            for (int i = 0; i < listDongBoThoiGianCams.Count; i++)
                            {
                                ObjectDongBoThoiGianCam ob = listDongBoThoiGianCams[i];
                                if (ob.loaiCam == 0)
                                {
                                    string linkCommand = ob.linkHTTP + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    Task.Run(() => SendHTTPCommand(linkCommand, ob.username, STM_Monitor.Core.Stores.ConnectionStore.Unprotect(ob.password)));
                                }
                                else
                                {
                                    Task.Run(() => SendHIKCommand(ob.linkHTTP, ob.username, STM_Monitor.Core.Stores.ConnectionStore.Unprotect(ob.password)));
                                }    
                                //SendHTTPCommand(ob.linkHTTP, ob.username, ob.password);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DongBoThoiGianCamera", ex);
            }
        }

        public void SendHTTPCommand(string url, string dangNhap, string matKhau)
        {
            try
            {
                AppLog.Add(LogType.Info, LogModule.UI, "Gửi lệnh HTTP", data: new { url = url });
                WebRequest req = WebRequest.Create(url);
                req.Credentials = new System.Net.NetworkCredential(dangNhap, matKhau);
                HttpWebResponse response = (HttpWebResponse)req.GetResponse();
                //MessageBox.Show(response.ToString());
                AppLog.Add(LogType.Info, LogModule.UI, "Kết quả lệnh HTTP", data: new { status = response.StatusCode.ToString() });
                //Stream stream = response.GetResponseStream();
                //return new Bitmap(stream);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong SendHTTPCommand", ex);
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
                AppLog.Add(LogType.Info, LogModule.UI, "Kết quả lệnh HIK", data: new { response = response.Content.ToString() });
                //MessageBox.Show(response.Content);
                //if (response.StatusCode == System.Net.HttpStatusCode.OK)
                //{
                    
                //}
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong SendHIKCommand", ex);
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
                //if (AppState.configs.enableIRControl && (dtTime.Hour >= 15 || dtTime.Hour <= 7))
                if (AppState.configs.enableIRControl)
                {
                    int totalMinuteNow = dtTime.Hour * 60 + dtTime.Minute;

                    int totalMinuteStart = AppState.configs.timeStartIR.Hour * 60 + AppState.configs.timeStartIR.Minute;
                    int totalMinuteStop = AppState.configs.timeStopIR.Hour * 60 + AppState.configs.timeStopIR.Minute;

                    if (totalMinuteNow >= totalMinuteStart || totalMinuteNow <= totalMinuteStop)
                    {           
                        //isONIR = true;
                        InfraredControl.batHongNgoai();       
                    }
                    else
                    {               
                        InfraredControl.tatHongNgoai();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerIRControl_Tick", ex);
            }
        }

        private async void btnXoaTranIndexES_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (AppState.configs.isXoaTranIndexES)
                {   
                    #region ket noi Elasticsearch Bien So
                    string loadError;
                    AppConnections connections = ConnectionStore.Load(out loadError);
                    ElasticsearchConnection es = connections != null ? connections.Elasticsearch : null;
                    if (es == null || string.IsNullOrWhiteSpace(es.Uri))
                    {
                        AppLog.Add(LogType.Warning, LogModule.UI, "Bật xóa tràn index nhưng chưa khai địa chỉ ElasticSearch");
                        return;
                    }
                    var settings = new ConnectionSettings(new Uri(es.Uri.Trim()))
                        .BasicAuthentication(es.Username ?? "", ConnectionStore.Unprotect(es.Password));
                    if (es.Uri.Trim().StartsWith("https", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(es.CertificateFingerprint))
                        settings = settings.CertificateFingerprint(es.CertificateFingerprint.Trim());
                    clientES = new ElasticClient(settings);
                    XoaTranES();
                    #endregion
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Info, LogModule.UI, "Lỗi trong btnXoaTranIndexES_Click", ex);
            }
        }

        private async void XoaTranES()
        {
            try
            {
                if (AppState.configs.isXoaTranIndexES)
                {
                    for (int i = 0; i < 100; i++)
                    {
                        //xóa dữ liệu bảng biển số theo ngày cách đây 1 năm
                        string tenBangHangNgay_Xoa = "tbleventbs_" + DateTime.Now.AddYears(-1).AddDays(-i).ToString("yyyy_MM_dd");
                        if (clientES.Indices.Exists(tenBangHangNgay_Xoa).Exists)
                        {
                            AppLog.Add(LogType.Info, LogModule.UI, "delete index ngày BS", data: new { tenBangHangNgay_Xoa = tenBangHangNgay_Xoa });
                            await clientES.Indices.DeleteAsync(tenBangHangNgay_Xoa);
                        }
                    }
                    for (int i = 0; i < 12; i++)
                    {
                        //xóa dữ liệu bảng khuôn mặt theo tháng cách đây 3 năm
                        string tenBangHangThang_Xoa = "tblevent_" + DateTime.Now.AddYears(-1).AddMonths(-i).ToString("yyyy_MM");
                        if (clientES.Indices.Exists(tenBangHangThang_Xoa).Exists)
                        {
                            AppLog.Add(LogType.Info, LogModule.UI, "delete index tháng KM", data: new { tenBangHangThang_Xoa = tenBangHangThang_Xoa });
                            await clientES.Indices.DeleteAsync(tenBangHangThang_Xoa);
                        }
                        //xóa dữ liệu bảng biển số theo tháng cách đây 3 năm
                        string tenBangHangThang_Xoa_BS = "tbleventbs_" + DateTime.Now.AddYears(-1).AddMonths(-i).ToString("yyyy_MM");

                        if (clientES.Indices.Exists(tenBangHangThang_Xoa_BS).Exists)
                        {
                            AppLog.Add(LogType.Info, LogModule.UI, "delete index tháng BS", data: new { tenBangHangThang_Xoa_BS = tenBangHangThang_Xoa_BS });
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

                            AppLog.Add(LogType.Info, LogModule.UI, "tạo bảng index BS theo ngày", data: new { tenBangHangNgay = tenBangHangNgay });
                            //clientES.Indices.Create(tenBangHangNgay, c => c.Settings(s => s.Setting(UpdatableIndexSettings.MaxResultWindow, 200000)));
                            await clientES.Indices.CreateAsync(tenBangHangNgay, c => c.Map<BienSoLuuES_CoTimeZone>(m => m.AutoMap()));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi ES", ex);
            }
        }

        // thời gian CPU bận, 0-100%. Không dùng "% Processor Utility": số đó nhân theo xung turbo nên cao hơn nhiều, có thể quá 100%
        PerformanceCounter cpuCounter = new PerformanceCounter("Processor Information", "% Processor Time", "_Total", true);
        string measuredCard;

        // đo card đã chọn trong Cài đặt; card đó không kết nối thì đo card đang dùng
        void UpdateNetworkCounters()
        {
            string card = NetworkCard.Resolve(AppState.configs.tenCardMang);
            if (card == measuredCard && bytesSentCounter != null) return;
            bytesSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", card);
            bytesReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", card);
            measuredCard = card;
            AppLog.Add(LogType.Info, LogModule.App, "Đo băng thông mạng", data: new { card = card, selected = AppState.configs.tenCardMang });
        }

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
                    UiHelper.SetControlPropertyValue(lblNetworkDownload, "Text", bytesReceived / 1024 + " KM/s");
                    UiHelper.SetControlPropertyValue(lblNetworkUpload, "Text", bytesSent / 1024 + " KM/s");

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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong SetStatusStripMainDatabase", ex);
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
                    if (!AppState.Database.CheckConnection())
                    {
                        //countSoLanLoiKetNoi++;
                        //if (countSoLanLoiKetNoi >= 5)
                        //    Application.Restart();

                        SetStatusStripMainDatabase(Color.Red);
                        isKetNoiSQL_OK = false;
                    }
                    else
                    {
                        isKetNoiSQL_OK = true;
                        countSoLanLoiKetNoi = 0;
                        SetStatusStripMainDatabase(Color.Green);
                    }    
                    ReportDatabaseConnection(isKetNoiSQL_OK);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi Reconnect Database", ex);
            }
        }

        /// <summary>Gọi từ luồng nền; chờ form chính tạo xong rồi mới hiện form trên luồng giao diện.</summary>
        private void ReportDatabaseConnection(bool connected)
        {
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke((Action)(() => DatabaseStartup.ReportConnection(connected)));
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
}
