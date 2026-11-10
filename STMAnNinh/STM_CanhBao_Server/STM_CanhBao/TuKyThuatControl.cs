using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Advantech.Adam;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using Newtonsoft.Json;

namespace STM_CanhBao
{
    public partial class TuKyThuatControl : UserControl
    {
        private bool m_bStart;
        private AdamSocket adamModbus;
        private Adam6000Type m_Adam6000Type;
        private string m_szIP;
        private int m_iPort;
        private int m_iDoTotal, m_iDiTotal, m_iCount;

        // Configuration.logger
        //private ILog Configuration.logger = LogManager.GetConfiguration.logger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private TuKyThuatObject tuKyThuatObject = new TuKyThuatObject();
        public TuKyThuatObject TuKyThuatObject
        {
            //Trang thai cua: False la Đóng, True là Mở
            //Trang thai quat: False là tắt, True là Mở
            get { return tuKyThuatObject; }
            set
            {
                tuKyThuatObject = value;
                if(tuKyThuatObject.MaTu == 0)
                    lblTenTu.SafeInvoke(d =>d.Text = "TỦ TRUNG TÂM");
                else
                    lblTenTu.SafeInvoke(d => d.Text = "TỦ KỸ THUẬT " + tuKyThuatObject.MaTu);
                //lblViTri.Text = tuKyThuatObject.ViTri;
                lblViTri.SafeInvoke(d => d.Text = tuKyThuatObject.ViTri);

                if (tuKyThuatObject.IPIOAdam == "127.0.0.1" || tuKyThuatObject.IPIOAdam == "")
                {
                    lblIODev.SafeInvoke(d => d.Text = "");
                    picIO.SafeInvoke(d => d.Image = null);
                    lblBaoDong1.SafeInvoke(d => d.Text = "");
                    picBaoDong1.SafeInvoke(d => d.Image = null);
                    lblBaoDong2.SafeInvoke(d => d.Text = "");
                    picBaoDong2.SafeInvoke(d => d.Image = null);
                    lblBaoDong3.SafeInvoke(d => d.Text = "");
                    picBaoDong3.SafeInvoke(d => d.Image = null);
                    lblBaoDong4.SafeInvoke(d => d.Text = "");
                    picBaoDong4.SafeInvoke(d => d.Image = null);
                    lblBaoDong5.SafeInvoke(d => d.Text = "");
                    picBaoDong5.SafeInvoke(d => d.Image = null);
                }
                else
                {
                    lblIODev.SafeInvoke(d => d.Text = "Thiết bị IO");
                    //picIO.Image = null;
                    lblBaoDong1.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong1);
                    //picBaoDong1.Image = null;
                    lblBaoDong2.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong2);
                    lblBaoDong3.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong3);
                    lblBaoDong4.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong4);
                    lblBaoDong5.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong5);
                    //picBaoDong2.Image = null;
                }

                //check IP CamTC1
                if (tuKyThuatObject.IPCam1 == "127.0.0.1" || tuKyThuatObject.IPCam1 == "")
                {
                    lblTenCam1.SafeInvoke(d => d.Visible = false);
                    picCam1.SafeInvoke(d => d.Visible = false);
                }
                if (tuKyThuatObject.IPCam2 == "127.0.0.1" || tuKyThuatObject.IPCam2 == "")
                {
                    lblTenCam2.SafeInvoke(d => d.Visible = false);
                    picCam2.SafeInvoke(d => d.Visible = false);
                }
                if (tuKyThuatObject.IPCam3 == "127.0.0.1" || tuKyThuatObject.IPCam3 == "")
                {
                    lblTenCam3.SafeInvoke(d => d.Visible = false);
                    picCam3.SafeInvoke(d => d.Visible = false);
                }
                if (tuKyThuatObject.IPCam4 == "127.0.0.1" || tuKyThuatObject.IPCam4 == "")
                {
                    lblTenCam4.SafeInvoke(d => d.Visible = false);
                    picCam4.SafeInvoke(d => d.Visible = false);
                }
                if (tuKyThuatObject.IPCam5 == "127.0.0.1" || tuKyThuatObject.IPCam5 == "")
                {
                    lblTenCam5.SafeInvoke(d => d.Visible = false);
                    picCam5.SafeInvoke(d => d.Visible = false);
                }
                if (tuKyThuatObject.IPCam6 == "127.0.0.1" || tuKyThuatObject.IPCam6 == "")
                {
                    lblTenCam6.SafeInvoke(d => d.Visible = false);
                    picCam6.SafeInvoke(d => d.Visible = false);
                }

            }
        }

        public TuKyThuatControl()
        {
            InitializeComponent();
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                lblUpdateTime.SafeInvoke(d=> d.Text = DateTime.Now.ToString("HH:mm:ss"));
                 
                //if (picIODev.Image == STM_CanhBao.Properties.Resources.OK)
                if(tuKyThuatObject.IPIOAdam != "" && tuKyThuatObject.IPIOAdam != "127.0.0.1" && isKetNoiAdam)
                {
                    timer1.Enabled = false;
                    m_iCount++; // increment the reading counter
                                //txtReadCount.Text = "Read coil " + m_iCount.ToString() + " times...";   
                    RefreshDI();
                    RefreshDO();
                    timer1.Enabled = true;

                    //decimal CurrentDienAp = 0;
                    //decimal CurrentNhietDo = 0;
                    //bool CurrentTrangThaiQuat = false;
                    //bool CurrentTrangThaiCua = false;
                    //luu lai gia tri
                    if (CurrentTrangThaiBaoDong1 != TrangThaiBaoDong1Truoc || CurrentTrangThaiBaoDong2 != TrangThaiBaoDong2Truoc || CurrentTrangThaiBaoDong3 != TrangThaiBaoDong3Truoc || CurrentTrangThaiBaoDong4 != TrangThaiBaoDong4Truoc || CurrentTrangThaiBaoDong5 != TrangThaiBaoDong5Truoc)
                    {
                        //string command = "update tblTuKyThuat set DienAp = " + CurrentDienAp + ", NhietDo = " + CurrentNhietDo + ", TrangThaiCua = '" + CurrentTrangThaiBaoDong1 + "', TrangThaiQuat = '" + CurrentTrangThaiBaoDong2 + "' where ID = " + tuKyThuatObject.ID;
                        //MainForm.configs.connectionDD.ExecuteCommand(command);

                        TrangThaiBaoDong1Truoc = CurrentTrangThaiBaoDong1;
                        TrangThaiBaoDong2Truoc = CurrentTrangThaiBaoDong2;                        
                        TrangThaiBaoDong3Truoc = CurrentTrangThaiBaoDong3;                        
                        TrangThaiBaoDong4Truoc = CurrentTrangThaiBaoDong4;                        
                        TrangThaiBaoDong5Truoc = CurrentTrangThaiBaoDong5;
                    }
                }
                if (isLoiKetNoiIP || isLoiBaoDong)
                {
                    mqtt_TuKyThuat_Object.isCoCanhBao = true;
                    MainForm.configs.SetControlPropertyValue(lblTenTu, "BackColor", Color.Red);
                    MainForm.configs.SetControlPropertyValue(lblTenTu, "ForeColor", Color.Yellow);
                }
                else
                {
                    mqtt_TuKyThuat_Object.isCoCanhBao = false;
                    MainForm.configs.SetControlPropertyValue(lblTenTu, "BackColor", Color.LightGreen);
                    MainForm.configs.SetControlPropertyValue(lblTenTu, "ForeColor", Color.Black);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR");
                Configuration.logger.Error(ex.ToString());
            }
        }

        DateTime lastRead_Adam = DateTime.Now;
        public async void Start()
        {
            try
            {
                if (tuKyThuatObject.IPIOAdam == "" || tuKyThuatObject.IPIOAdam == "127.0.0.1")
                {
                    timer1.Enabled = true;
                }
                else
                {
                    bool isCheckPingOK = false;
                    Ping ping = new Ping();
                    if (tuKyThuatObject.IPIOAdam != "")
                    {
                        PingReply pingReply = await ping.SendPingAsync(tuKyThuatObject.IPIOAdam);
                        if (pingReply.Status == IPStatus.Success)
                            isCheckPingOK = true;
                    }
                    if (isCheckPingOK)
                    {
                        Configuration.logger.Information("tu adam ket noi ok " + tuKyThuatObject.IPIOAdam);
                        timer1.Enabled = true; // enable timer
                        mqtt_TuKyThuat_Object.trangThaiAdam = 2;
                        lastRead_Adam = DateTime.Now;
                        isKetNoiAdam = true;
                        //MainForm.configs.SetControlPropertyValue(picIODev, "Image", Properties.Resources.OK);
                        m_bStart = false;           // the action stops at the beginning
                        m_szIP = tuKyThuatObject.IPIOAdam;    // modbus slave IP address
                        m_iPort = 502;              // modbus TCP port is 502
                        adamModbus = new AdamSocket();
                        adamModbus.SetTimeout(1000, 1000, 1000); // set timeout for TCP

                        m_Adam6000Type = Adam6000Type.Adam6060; // the sample is for ADAM-6050

                        m_iDoTotal = DigitalOutput.GetChannelTotal(m_Adam6000Type);
                        m_iDiTotal = DigitalInput.GetChannelTotal(m_Adam6000Type);

                        if (adamModbus.Connect(m_szIP, ProtocolType.Tcp, m_iPort))
                        {
                            m_iCount = 0; // reset the reading counter
                            //timer1.Enabled = true; // enable timer
                            m_bStart = true; // starting flag
                        }
                        else
                        {
                            Configuration.logger.Error("Start ID tu " + tuKyThuatObject.ID + "_Connect to " + m_szIP + " failed");
                        }
                        
                        //Console.WriteLine(adamModbus);
                        isStarted = true;
                    }
                    else
                    {
                        Configuration.logger.Information("tu adam loi ket noi " + tuKyThuatObject.IPIOAdam);
                        //isCoLoiIP = true;
                        isLoiKetNoiIP = true;
                        //MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.NG);
                        MainForm.configs.SetControlPropertyValue(lblTenTu, "BackColor", Color.Red);
                        mqtt_TuKyThuat_Object.isCoCanhBao = true;
                        mqtt_TuKyThuat_Object.trangThaiAdam = 1;
                        isKetNoiAdam = false;
                        timer1.Enabled = true; // enable timer
                        isStarted = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Start ID tu " + tuKyThuatObject.ID + "_" + ex.ToString());
            }
                
        }

        private void RefreshDI()
        {
            try
            {
                int iStart = 1;
                bool[] bData;
                
                Console.WriteLine(adamModbus);
                if (adamModbus.Modbus().ReadCoilStatus(iStart, m_iDiTotal, out bData))
                {
                    //Console.WriteLine("Lỗi");
                    CurrentTrangThaiBaoDong1 = bData[tuKyThuatObject.InputIOBaoDong1];
                    CurrentTrangThaiBaoDong2 = bData[tuKyThuatObject.InputIOBaoDong2];
                    CurrentTrangThaiBaoDong3 = bData[tuKyThuatObject.InputIOBaoDong3];
                    CurrentTrangThaiBaoDong4 = bData[tuKyThuatObject.InputIOBaoDong4];
                    CurrentTrangThaiBaoDong5 = bData[tuKyThuatObject.InputIOBaoDong5];

                    isLoiBaoDong = false;
                    MoTaLoiBaoDong = "";
                    if (tuKyThuatObject.TenBoBaoDong1 != "")
                    {
                        //báo động 1
                        if (bData[tuKyThuatObject.InputIOBaoDong1])
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong1 = 1;
                            MainForm.configs.SetControlPropertyValue(picBaoDong1, "Image", STM_CanhBao1.Properties.Resources.NG);
                            lblBaoDong1.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong1 + " - Bất thường");
                            lblBaoDong1.SafeInvoke(d => d.ForeColor = Color.Red);
                            isLoiBaoDong = true;
                            //MoTaLoiBaoDong = "Báo động " + DateTime.Now.ToString();
                            if (!MoTaLoiBaoDong.Contains(tuKyThuatObject.TenBoBaoDong1))
                                MoTaLoiBaoDong += "Lỗi bộ báo động " + tuKyThuatObject.TenBoBaoDong1 + " - Mất nguồn, ";
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong1 = 2;
                            MainForm.configs.SetControlPropertyValue(picBaoDong1, "Image", STM_CanhBao1.Properties.Resources.OK);
                            lblBaoDong1.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong1);
                            lblBaoDong1.SafeInvoke(d => d.ForeColor = Color.Black);
                            //isLoiBaoDong = false;
                            //MoTaLoiBaoDong = "";
                        }
                    }
                    if (tuKyThuatObject.TenBoBaoDong2 != "")
                    {
                        if (bData[tuKyThuatObject.InputIOBaoDong2])
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong2 = 1;
                            MainForm.configs.SetControlPropertyValue(picBaoDong2, "Image", STM_CanhBao1.Properties.Resources.NG);
                            lblBaoDong2.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong2 + " - Bất thường");
                            lblBaoDong2.SafeInvoke(d => d.ForeColor = Color.Red);
                            isLoiBaoDong = true;
                            //MoTaLoiBaoDong = "Báo động " + DateTime.Now.ToString();
                            if (!MoTaLoiBaoDong.Contains(tuKyThuatObject.TenBoBaoDong2))
                                MoTaLoiBaoDong += "Lỗi bộ báo động " + tuKyThuatObject.TenBoBaoDong2 + " - Mất nguồn, ";
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong2 = 2;
                            MainForm.configs.SetControlPropertyValue(picBaoDong2, "Image", STM_CanhBao1.Properties.Resources.OK);
                            lblBaoDong2.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong2);
                            lblBaoDong2.SafeInvoke(d => d.ForeColor = Color.Black);
                            //isLoiBaoDong2 = false;
                            //MoTaLoiBaoDong2 = "";
                            
                        }
                    }
                    if (tuKyThuatObject.TenBoBaoDong3 != "")
                    {
                        if (bData[tuKyThuatObject.InputIOBaoDong3])
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong3 = 1;
                            MainForm.configs.SetControlPropertyValue(picBaoDong3, "Image", STM_CanhBao1.Properties.Resources.NG);
                            lblBaoDong3.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong3 + " - Bất thường");
                            lblBaoDong3.SafeInvoke(d => d.ForeColor = Color.Red);
                            isLoiBaoDong = true;
                            //MoTaLoiBaoDong = "Báo động " + DateTime.Now.ToString();
                            if (!MoTaLoiBaoDong.Contains(tuKyThuatObject.TenBoBaoDong3))
                                MoTaLoiBaoDong += "Lỗi bộ báo động " + tuKyThuatObject.TenBoBaoDong3 + " - Mất nguồn, ";
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong3 = 2;
                            MainForm.configs.SetControlPropertyValue(picBaoDong3, "Image", STM_CanhBao1.Properties.Resources.OK);
                            lblBaoDong3.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong3);
                            lblBaoDong3.SafeInvoke(d => d.ForeColor = Color.Black);
                            //isLoiBaoDong2 = false;
                            //MoTaLoiBaoDong2 = "";
                            
                        }
                    }
                    if (tuKyThuatObject.TenBoBaoDong4 != "")
                    {
                        if (bData[tuKyThuatObject.InputIOBaoDong4])
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong4 = 1;
                            MainForm.configs.SetControlPropertyValue(picBaoDong4, "Image", STM_CanhBao1.Properties.Resources.NG);
                            lblBaoDong4.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong4 + " - Bất thường");
                            lblBaoDong4.SafeInvoke(d => d.ForeColor = Color.Red);
                            isLoiBaoDong = true;
                            if (!MoTaLoiBaoDong.Contains(tuKyThuatObject.TenBoBaoDong4))
                                MoTaLoiBaoDong += "Lỗi bộ báo động " + tuKyThuatObject.TenBoBaoDong4 + " - Mất nguồn, ";
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong4 = 2;
                            MainForm.configs.SetControlPropertyValue(picBaoDong4, "Image", STM_CanhBao1.Properties.Resources.OK);
                            lblBaoDong4.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong4);
                            lblBaoDong4.SafeInvoke(d => d.ForeColor = Color.Black);
                        }
                    }
                    if (tuKyThuatObject.TenBoBaoDong5 != "")
                    {
                        if (bData[tuKyThuatObject.InputIOBaoDong5])
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong5 = 1;
                            MainForm.configs.SetControlPropertyValue(picBaoDong5, "Image", STM_CanhBao1.Properties.Resources.NG);
                            lblBaoDong5.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong5 + " - Bất thường");
                            lblBaoDong5.SafeInvoke(d => d.ForeColor = Color.Red);
                            isLoiBaoDong = true;
                            if (!MoTaLoiBaoDong.Contains(tuKyThuatObject.TenBoBaoDong5))
                                MoTaLoiBaoDong += "Lỗi bộ báo động " + tuKyThuatObject.TenBoBaoDong5 + " - Mất nguồn, ";
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiBaoDong5 = 2;
                            MainForm.configs.SetControlPropertyValue(picBaoDong5, "Image", STM_CanhBao1.Properties.Resources.OK);
                            lblBaoDong5.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong5);
                            lblBaoDong5.SafeInvoke(d => d.ForeColor = Color.Black);
                        }
                    }
                }
                else
                {
                    //lblDoorSensor.Text = "N/A";
                    if (tuKyThuatObject.TenBoBaoDong1 != "")
                    {
                        //báo động 1                    
                        MainForm.configs.SetControlPropertyValue(picBaoDong1, "Image", STM_CanhBao1.Properties.Resources.NA);
                        lblBaoDong1.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong1 + " ???");
                        lblBaoDong1.SafeInvoke(d => d.ForeColor = Color.Red);
                        //mqtt_TuKyThuat_Object.trangThaiBaoDong1 = 0;
                        //isLoiBaoDong = true;
                        //MoTaLoiBaoDong1 = "Báo động " + DateTime.Now.ToString();        

                        mqtt_TuKyThuat_Object.trangThaiBaoDong1 = 0;
                    }
                    if (tuKyThuatObject.TenBoBaoDong2 != "")
                    {                        
                        MainForm.configs.SetControlPropertyValue(picBaoDong2, "Image", STM_CanhBao1.Properties.Resources.NA);
                        lblBaoDong2.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong2 + " ???");
                        lblBaoDong2.SafeInvoke(d => d.ForeColor = Color.Red);
                        //mqtt_TuKyThuat_Object.trangThaiBaoDong2 = 0;
                        //isLoiBaoDong2 = true;
                        //MoTaLoiBaoDong2 = "Báo động " + DateTime.Now.ToString();

                        mqtt_TuKyThuat_Object.trangThaiBaoDong2 = 0;
                    }
                    if (tuKyThuatObject.TenBoBaoDong3 != "")
                    {                        
                        MainForm.configs.SetControlPropertyValue(picBaoDong3, "Image", STM_CanhBao1.Properties.Resources.NA);
                        lblBaoDong3.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong3 + " ???");
                        lblBaoDong3.SafeInvoke(d => d.ForeColor = Color.Red);

                        mqtt_TuKyThuat_Object.trangThaiBaoDong3 = 0;
                    }
                    if (tuKyThuatObject.TenBoBaoDong4 != "")
                    {
                        MainForm.configs.SetControlPropertyValue(picBaoDong4, "Image", STM_CanhBao1.Properties.Resources.NA);
                        lblBaoDong4.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong4 + " ???");
                        lblBaoDong4.SafeInvoke(d => d.ForeColor = Color.Red);

                        mqtt_TuKyThuat_Object.trangThaiBaoDong4 = 0;
                    }
                    if (tuKyThuatObject.TenBoBaoDong5 != "")
                    {
                        MainForm.configs.SetControlPropertyValue(picBaoDong5, "Image", STM_CanhBao1.Properties.Resources.NA);
                        lblBaoDong5.SafeInvoke(d => d.Text = tuKyThuatObject.TenBoBaoDong5 + " ???");
                        lblBaoDong5.SafeInvoke(d => d.ForeColor = Color.Red);

                        mqtt_TuKyThuat_Object.trangThaiBaoDong5 = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("ID tu " + tuKyThuatObject.ID + "_" + ex.ToString());
            }
        }

        private void RefreshDO()
        {
            int iStart = 17;
            bool[] bData;

            if (adamModbus.Modbus().ReadCoilStatus(iStart, m_iDoTotal, out bData))
            {
                //txtDOCh0.Text = bData[0].ToString();
                //txtDOCh1.Text = bData[1].ToString();
            }
            else
            {
                //txtDOCh0.Text = "Fail";
                //txtDOCh1.Text = "Fail";
            }
        }

        bool isLoiKetNoiIP = false;
        string MoTaLoiKetNoi = "";
        string Last_MoTaLoiKetNoi = "";

        bool isLoiBaoDong = false;
        string MoTaLoiBaoDong = "";
        string Last_MoTaLoiBaoDong = "";

        bool isKetNoiAdam = false;
        private async void checkIPWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    bool isCoLoiIP = false;
                    bool isCheckPingOK = false;
                    Ping ping = new Ping();
                    if (tuKyThuatObject.IPIOAdam != "" && tuKyThuatObject.IPIOAdam != "127.0.0.1")
                    {
                        PingReply pingReply = await ping.SendPingAsync(tuKyThuatObject.IPIOAdam);
                        if (pingReply.Status == IPStatus.Success)
                            isCheckPingOK = true;

                        //check IP Adam
                        //if (tuKyThuatObject.IPAdam != "" && CheckInternetConnectivity.CheckConnection(tuKyThuatObject.IPAdam))
                        if (isCheckPingOK)
                        {
                            mqtt_TuKyThuat_Object.trangThaiAdam = 2;
                            MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.OK);
                            isKetNoiAdam = true;
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiAdam = 1;
                            isCoLoiIP = true;
                            MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.NG);
                            isKetNoiAdam = false;
                            if (!MoTaLoiKetNoi.Contains("IPAdam"))
                                MoTaLoiKetNoi += "Lỗi IPAdam, ";

                            //set cac gia tri ve 0;
                            CurrentTrangThaiBaoDong1 = false;
                            CurrentTrangThaiBaoDong2 = false;
                            CurrentTrangThaiBaoDong3 = false;
                            CurrentTrangThaiBaoDong4 = false;
                            CurrentTrangThaiBaoDong5 = false;

                        }
                    }                    

                    #region ping Cam
                    if (picCam1.Visible)
                    {
                        bool isCheckPingOK_ = false;
                        Ping ping_ = new Ping();
                        if (tuKyThuatObject.IPCam1 != "")
                        {
                            PingReply pingReply = await ping_.SendPingAsync(tuKyThuatObject.IPCam1);
                            if (pingReply.Status == IPStatus.Success)
                                isCheckPingOK_ = true;
                        }
                        if (isCheckPingOK_)
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam1 = 2;
                            MainForm.configs.SetControlPropertyValue(picCam1, "Image", STM_CanhBao1.Properties.Resources.OK);
                            MainForm.configs.SetControlPropertyValue(lblTenCam1, "Text", tuKyThuatObject.TenCam1);
                            MainForm.configs.SetControlPropertyValue(lblTenCam1, "ForeColor", Color.Black);
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam1 = 1;
                            isCoLoiIP = true;
                            MainForm.configs.SetControlPropertyValue(picCam1, "Image", STM_CanhBao1.Properties.Resources.NG);
                            MainForm.configs.SetControlPropertyValue(lblTenCam1, "Text", tuKyThuatObject.TenCam1 + " - Lỗi");
                            MainForm.configs.SetControlPropertyValue(lblTenCam1, "ForeColor", Color.Red);
                            if (!MoTaLoiKetNoi.Contains(tuKyThuatObject.TenCam1))
                                MoTaLoiKetNoi += "Lỗi IP Cam " + tuKyThuatObject.TenCam1 + ", ";
                        }
                    }
                    if (picCam2.Visible)
                    {
                        bool isCheckPingOK_ = false;
                        Ping ping_ = new Ping();
                        if (tuKyThuatObject.IPCam2 != "")
                        {
                            PingReply pingReply = await ping_.SendPingAsync(tuKyThuatObject.IPCam2);
                            if (pingReply.Status == IPStatus.Success)
                                isCheckPingOK_ = true;
                        }
                        if (isCheckPingOK_)
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam2 = 2;
                            MainForm.configs.SetControlPropertyValue(picCam2, "Image", STM_CanhBao1.Properties.Resources.OK);
                            MainForm.configs.SetControlPropertyValue(lblTenCam2, "Text", tuKyThuatObject.TenCam2);
                            MainForm.configs.SetControlPropertyValue(lblTenCam2, "ForeColor", Color.Black);
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam2 = 1;
                            isCoLoiIP = true;
                            MainForm.configs.SetControlPropertyValue(picCam2, "Image", STM_CanhBao1.Properties.Resources.NG);
                            MainForm.configs.SetControlPropertyValue(lblTenCam2, "Text", tuKyThuatObject.TenCam2 + " - Lỗi");
                            MainForm.configs.SetControlPropertyValue(lblTenCam2, "ForeColor", Color.Red);
                            if (!MoTaLoiKetNoi.Contains(tuKyThuatObject.TenCam2))
                                MoTaLoiKetNoi += "Lỗi IP Cam " + tuKyThuatObject.TenCam2 + ", ";
                        }
                    }
                    if (picCam3.Visible)
                    {
                        bool isCheckPingOK_ = false;
                        Ping ping_ = new Ping();
                        if (tuKyThuatObject.IPCam3 != "")
                        {
                            PingReply pingReply = await ping_.SendPingAsync(tuKyThuatObject.IPCam3);
                            if (pingReply.Status == IPStatus.Success)
                                isCheckPingOK_ = true;
                        }
                        if (isCheckPingOK_)
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam3 = 2;
                            MainForm.configs.SetControlPropertyValue(picCam3, "Image", STM_CanhBao1.Properties.Resources.OK);
                            MainForm.configs.SetControlPropertyValue(lblTenCam3, "Text", tuKyThuatObject.TenCam3);
                            MainForm.configs.SetControlPropertyValue(lblTenCam3, "ForeColor", Color.Black);
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam3 = 1;
                            isCoLoiIP = true;
                            MainForm.configs.SetControlPropertyValue(picCam3, "Image", STM_CanhBao1.Properties.Resources.NG);
                            MainForm.configs.SetControlPropertyValue(lblTenCam3, "Text", tuKyThuatObject.TenCam3 + " - Lỗi");
                            MainForm.configs.SetControlPropertyValue(lblTenCam3, "ForeColor", Color.Red);
                            if (!MoTaLoiKetNoi.Contains(tuKyThuatObject.TenCam3))
                                MoTaLoiKetNoi += "Lỗi IP Cam " + tuKyThuatObject.TenCam3 + ", ";
                        }
                    }
                    if (picCam4.Visible)
                    {
                        bool isCheckPingOK_ = false;
                        Ping ping_ = new Ping();
                        if (tuKyThuatObject.IPCam4 != "")
                        {
                            PingReply pingReply = await ping_.SendPingAsync(tuKyThuatObject.IPCam4);
                            if (pingReply.Status == IPStatus.Success)
                                isCheckPingOK_ = true;
                        }
                        if (isCheckPingOK_)
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam4 = 2;
                            MainForm.configs.SetControlPropertyValue(picCam4, "Image", STM_CanhBao1.Properties.Resources.OK);
                            MainForm.configs.SetControlPropertyValue(lblTenCam4, "Text", tuKyThuatObject.TenCam4);
                            MainForm.configs.SetControlPropertyValue(lblTenCam4, "ForeColor", Color.Black);
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam4 = 1;
                            isCoLoiIP = true;
                            MainForm.configs.SetControlPropertyValue(picCam4, "Image", STM_CanhBao1.Properties.Resources.NG);
                            MainForm.configs.SetControlPropertyValue(lblTenCam4, "Text", tuKyThuatObject.TenCam4 + " - Lỗi");
                            MainForm.configs.SetControlPropertyValue(lblTenCam4, "ForeColor", Color.Red);
                            if (!MoTaLoiKetNoi.Contains(tuKyThuatObject.TenCam4))
                                MoTaLoiKetNoi += "Lỗi IP Cam " + tuKyThuatObject.TenCam4 + ", ";
                        }
                    }
                    if (picCam5.Visible)
                    {
                        bool isCheckPingOK_ = false;
                        Ping ping_ = new Ping();
                        if (tuKyThuatObject.IPCam5 != "")
                        {
                            PingReply pingReply = await ping_.SendPingAsync(tuKyThuatObject.IPCam5);
                            if (pingReply.Status == IPStatus.Success)
                                isCheckPingOK_ = true;
                        }
                        if (isCheckPingOK_)
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam5 = 2;
                            MainForm.configs.SetControlPropertyValue(picCam5, "Image", STM_CanhBao1.Properties.Resources.OK);
                            MainForm.configs.SetControlPropertyValue(lblTenCam5, "Text", tuKyThuatObject.TenCam5);
                            MainForm.configs.SetControlPropertyValue(lblTenCam5, "ForeColor", Color.Black);
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam5 = 1;
                            isCoLoiIP = true;
                            MainForm.configs.SetControlPropertyValue(picCam5, "Image", STM_CanhBao1.Properties.Resources.NG);
                            MainForm.configs.SetControlPropertyValue(lblTenCam5, "Text", tuKyThuatObject.TenCam5 + " - Lỗi");
                            MainForm.configs.SetControlPropertyValue(lblTenCam5, "ForeColor", Color.Red);
                            if (!MoTaLoiKetNoi.Contains(tuKyThuatObject.TenCam5))
                                MoTaLoiKetNoi += "Lỗi IP Cam " + tuKyThuatObject.TenCam5 + ", ";
                        }
                    }
                    if (picCam6.Visible)
                    {
                        bool isCheckPingOK_ = false;
                        Ping ping_ = new Ping();
                        if (tuKyThuatObject.IPCam6 != "")
                        {
                            PingReply pingReply = await ping_.SendPingAsync(tuKyThuatObject.IPCam6);
                            if (pingReply.Status == IPStatus.Success)
                                isCheckPingOK_ = true;
                        }
                        if (isCheckPingOK_)
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam6 = 2;
                            MainForm.configs.SetControlPropertyValue(picCam6, "Image", STM_CanhBao1.Properties.Resources.OK);
                            MainForm.configs.SetControlPropertyValue(lblTenCam6, "Text", tuKyThuatObject.TenCam6);
                            MainForm.configs.SetControlPropertyValue(lblTenCam6, "ForeColor", Color.Black);
                        }
                        else
                        {
                            mqtt_TuKyThuat_Object.trangThaiCam6 = 1;
                            isCoLoiIP = true;
                            MainForm.configs.SetControlPropertyValue(picCam6, "Image", STM_CanhBao1.Properties.Resources.NG);
                            MainForm.configs.SetControlPropertyValue(lblTenCam6, "Text", tuKyThuatObject.TenCam6 + " - Lỗi");
                            MainForm.configs.SetControlPropertyValue(lblTenCam6, "ForeColor", Color.Red);
                            if (!MoTaLoiKetNoi.Contains(tuKyThuatObject.TenCam6))
                                MoTaLoiKetNoi += "Lỗi IP Cam " + tuKyThuatObject.TenCam6 + ", ";
                        }
                    }
                    #endregion

                    isLoiKetNoiIP = isCoLoiIP;
                    if (!isCoLoiIP)
                        MoTaLoiKetNoi = "";
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        int count = 0;
        int DeLayStart = 0;
        bool isStarted = false;
        int countLuuSQL = 0;
        MQTT_TuKyThuat_Object mqtt_TuKyThuat_Object = new MQTT_TuKyThuat_Object();
        private void timerCheckIP_Tick(object sender, EventArgs e)
        {
            if (tuKyThuatObject.MaTu == 1)
            {
                Console.WriteLine(timer1.Enabled);
            }
            try
            {            
                if (!checkIPWorker.IsBusy)
                {
                    checkIPWorker.RunWorkerAsync();
                }

                if (!isStarted)
                {
                    DeLayStart++;
                    if (DeLayStart >= 5)
                    {
                        //Task.Run(() => Start());
                        Start();
                        //isStarted = true;
                    }
                }

                if (isStarted && isKetNoiAdam && DateTime.Now.AddMinutes(-1) > lastRead_Adam)
                {
                    //if (lblVoltage.Text == "N/A")
                    //{
                    //    //Task.Run(() => Start());
                    //    Start();
                    //}
                    //else
                    //{
                        if (!ReconnectAdamWorker.IsBusy)
                        {
                            ReconnectAdamWorker.RunWorkerAsync();
                        }
                    //}
                }                
               
                if (isLoiBaoDong || isLoiKetNoiIP)
                {
                    //có cảnh báo
                    bool isLuuCanhBao = false;
                    if (MoTaLoiBaoDong == Last_MoTaLoiBaoDong && MoTaLoiKetNoi == Last_MoTaLoiKetNoi)
                    {
                        if (lastEventLuuSQL.AddSeconds(60) <= DateTime.Now)  //1 phut kiem tra luu lại lỗi nếu có
                        {
                            isLuuCanhBao = true;
                        }
                    }
                    else
                    {
                        isLuuCanhBao = true;
                    }    
                    if(isLuuCanhBao)
                    {
                        lastEventLuuSQL = DateTime.Now;
                        Last_MoTaLoiBaoDong = MoTaLoiBaoDong;
                        Last_MoTaLoiKetNoi = MoTaLoiKetNoi;

                        string commandString = "insert into tblCanhBaoTu (NgayGio, IDTuKyThuat, MaTu, ViTri, HuongGS, CanhBaoBoBaoDong, GiaiThichCBBaoDong, CanhBaoIP, GiaiThichCBIP) values ('" + DateTime.Now + "', " + tuKyThuatObject.ID + ", " + tuKyThuatObject.MaTu + ", N'" + tuKyThuatObject.ViTri + "', N'', '" + isLoiBaoDong + "', N'" + MoTaLoiBaoDong + "', '" + isLoiKetNoiIP + "', N'" + MoTaLoiKetNoi + "')";
                        //MessageBox.Show(commandString);
                        //Clipboard.SetText(commandString);
                        MainForm.configs.connectionDD.ExecuteCommand(commandString);
                    }    
                }

                #region gửi thông tin lên MQTT
                if (MainForm.configs.isDaySuKienLenMQTT)
                {
                    try
                    {      
                        MainForm.configs.mqtt_publisher_WebBaoCao.Publish(JsonConvert.SerializeObject(mqtt_TuKyThuat_Object, Formatting.Indented), "TuKyThuat" + tuKyThuatObject.MaTu);
                        //if (tuKyThuatObject.MaTu == 1)
                        //{
                        //    Console.WriteLine(JsonConvert.SerializeObject(mqtt_TuKyThuat_Object, Formatting.Indented));
                        //}
                        //mqtt_TuKyThuat_Object = new MQTT_TuKyThuat_Object();
                        mqtt_TuKyThuat_Object.thoiGian = DateTime.Now;
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error("SendMQTT_fileGhiHinh " + ex.ToString());
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        DateTime lastEventLuuSQL = DateTime.Now.AddMinutes(-2);
        private void ReconnectAdamWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    Start();
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error("Reconnect: " + ex.ToString());
                }
            }
        }

        DateTime lastUpdateSQL = DateTime.Now;

        bool CurrentTrangThaiBaoDong3 = false; bool TrangThaiBaoDong3Truoc = false;
        bool CurrentTrangThaiBaoDong2 = false; bool TrangThaiBaoDong2Truoc = false;
        bool CurrentTrangThaiBaoDong1 = false; bool TrangThaiBaoDong1Truoc = false;
        bool CurrentTrangThaiBaoDong4 = false; bool TrangThaiBaoDong4Truoc = false;
        bool CurrentTrangThaiBaoDong5 = false; bool TrangThaiBaoDong5Truoc = false;

    }
}
