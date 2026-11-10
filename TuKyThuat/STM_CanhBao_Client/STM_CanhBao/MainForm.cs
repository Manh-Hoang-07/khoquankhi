using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.Databases;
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
        // logger
        private ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public MainForm()
        {
            InitializeComponent();
        }

        //private TuKyThuat[] ucoutdoorBox;
        private void MainForm_Load(object sender, EventArgs e)
        {        
            
            configs.LoadAppSettingFile();
            configs.LoadDatabaseConfigFile();

            configs.connectionDD.ServerName = MainForm.configs.databaseServerName;
            configs.connectionDD.DatabaseName = MainForm.configs.databaseName;
            configs.connectionDD.Authentication = MainForm.configs.databaseAuthentication;
            configs.connectionDD.UserName = MainForm.configs.databaseUserName;
            configs.connectionDD.Password = MainForm.configs.databasePassword;
            configs.connectionDD.EnableMARS = true;
            configs.connectionDD.Open();
                     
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
                            //Console.WriteLine(data);
                            configs.tuKyThuats[i].listDataMQTT.Enqueue(data);
                        }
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
                logger.Error(ex);
            }
            return false;
        }


        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                logger.Info("Login: " + MainForm.configs.currentUser.Name);
            }

            if (configs.currentUser != null)
            {
                btndangNhap.Enabled = false;
                btndangXuat.Enabled = msReport.Enabled = miKhaiBao.Enabled = true;
            }
            else
            {
                btndangNhap.Enabled = true;
                btndangXuat.Enabled = msReport.Enabled = miKhaiBao.Enabled = false;
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            btndangNhap.Enabled = true;
            btndangXuat.Enabled = msReport.Enabled = miKhaiBao.Enabled = false;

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
            ////khoi dong lai may tinh lúc 0 giờ
            //if (DateTime.Now.Hour == 1 && DateTime.Now.Minute == 1 && DateTime.Now.Second <= 1)
            //{
            //    restartApp();
            //}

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
                logger.Error(ex.ToString());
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
                    if (!configs.IsRLDatabaseConnected())
                    {
                        countKetNoiLaiDatabase++;
                        configs.CloseRLDatabaseConnection();
                        // kết nối lại
                        configs.OpenRLDatabaseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Reconnect Database: " + ex.ToString());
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
                flpTrafficeBox.Controls.Clear();
                configs.LoadTuKyThuat();
                for (int i = 0; i < configs.tuKyThuats.Count; i++)
                {
                    TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                    tukythuat.TuKyThuatObject = configs.tuKyThuats[i];
                    flpTrafficeBox.Controls.Add(tukythuat);
                }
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

                // Ngắt kết nối đến CSDL
                if (configs.connectionDD != null)
                    configs.connectionDD.Close();

                Configuration.logger.Info("Stop Application");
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
    }
}
