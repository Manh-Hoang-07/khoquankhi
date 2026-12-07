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
using STM_CanhBao.Core;
using Configuration = STM_CanhBao.Core.Configuration;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Models.Domain;

namespace STM_CanhBao.Controls
{
    public partial class MayTinhControl : UserControl
    {
        // Configuration.logger
        //private ILog Configuration.logger = LogManager.GetConfiguration.logger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private MayTinhObject mayTinhGSObject = new MayTinhObject();
        public MayTinhObject MayTinhGSObject
        {
            //Trang thai cua: False la Đóng, True là Mở
            //Trang thai quat: False là tắt, True là Mở
            get { return mayTinhGSObject; }
            set
            {
                mayTinhGSObject = value;
                lblMaSoMay.Text = "MÁY TÍNH " + mayTinhGSObject.MaSo;                
                lblTenMayTinh.Text = mayTinhGSObject.TenMayTinh;
                lblIPMayTinh.Text = mayTinhGSObject.IPMayTinh;
            }
        }

        public MayTinhControl()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        int countTimer = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {            
            countTimer++;
            lblUpdateTime.Text = DateTime.Now.ToString("HH:mm:ss");
            try
            {        
               if(countTimer >= 3)
                {
                    countTimer = 0;
                    if (!isLoiKetNoiIP && !LayThongTinTuSQLWorker.IsBusy)
                    {
                        LayThongTinTuSQLWorker.RunWorkerAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        bool isLoiKetNoiIP = false;
        string MoTaLoiKetNoi = "";
        string Last_MoTaLoiKetNoi = "";
        bool isKetNoiMayTinh = true;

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
                    if (mayTinhGSObject.IPMayTinh != "" && mayTinhGSObject.IPMayTinh != "127.0.0.1")
                    {
                        PingReply pingReply = await ping.SendPingAsync(mayTinhGSObject.IPMayTinh);
                        if (pingReply.Status == IPStatus.Success)
                            isCheckPingOK = true;

                        //check IP Adam
                        //if (tuKyThuatObject.IPAdam != "" && CheckInternetConnectivity.CheckConnection(tuKyThuatObject.IPAdam))
                        if (isCheckPingOK)
                        {
                            AppState.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao.Properties.Resources.OK);
                            isKetNoiMayTinh = true;
                            ////đọc thông tin info từ SQL
                            //string command = "select top(1) * from tblMayTinhGiamSat where ID = " + mayTinhGSObject.ID + " and ThoiGianUpdate >= '" + DateTime.Now.AddSeconds(-10) + "' order by id desc";
                            //DataTable dt = AppState.configs.connectionDD.GetTable(command);
                            //if (dt != null && dt.Rows.Count > 0)
                            //{
                            //    DataRow dtr = dt.Rows[0];
                            //    string cpu = dtr["TrangThaiCPU"].ToString();
                            //    string ram = dtr["TrangThaiRam"].ToString();
                            //    string download = dtr["TrangThaiDownload"].ToString();
                            //    string upload = dtr["TrangThaiUpload"].ToString();
                            //    string ssd = dtr["TrangThaiOssd"].ToString();
                            //    string data = dtr["TrangThaiOdata"].ToString();

                            //    string trangThaiPM1 = dtr["TrangThaiPM1"].ToString();
                            //    string trangThaiPM2 = dtr["TrangThaiPM2"].ToString();
                            //    string trangThaiPM3 = dtr["TrangThaiPM3"].ToString();

                            //    AppState.configs.SetControlPropertyValue(lblCPU, "Text", "CPU - " + cpu);
                            //    AppState.configs.SetControlPropertyValue(lblRam, "Text", "RAM - " + ram);
                            //    AppState.configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download - " + download);
                            //    AppState.configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload - " + upload);
                            //    AppState.configs.SetControlPropertyValue(lblDiskSSD, "Text", "SSD (C) - " + ssd);
                            //    AppState.configs.SetControlPropertyValue(lblDiskData, "Text", "DATA (D) - " + data);

                            //    AppState.configs.SetControlPropertyValue(lblPhanMem1, "Text", trangThaiPM1);
                            //    AppState.configs.SetControlPropertyValue(lblPhanMem2, "Text", trangThaiPM2);
                            //    AppState.configs.SetControlPropertyValue(lblPhanMem3, "Text", trangThaiPM3);
                            //}
                            //else
                            //{
                            //    //phần mềm giám sát đang không bật, nên không lưu được thông tin vào SQL
                            //    AppState.configs.SetControlPropertyValue(lblCPU, "Text", "CPU ...");
                            //    AppState.configs.SetControlPropertyValue(lblRam, "Text", "RAM ...");
                            //    AppState.configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download ...");
                            //    AppState.configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload ...");
                            //    AppState.configs.SetControlPropertyValue(lblDiskSSD, "Text", "SSD (C) ...");
                            //    AppState.configs.SetControlPropertyValue(lblDiskData, "Text", "DATA (D) ...");

                            //    AppState.configs.SetControlPropertyValue(lblPhanMem1, "Text", mayTinhGSObject.tenPM1);
                            //    AppState.configs.SetControlPropertyValue(lblPhanMem2, "Text", mayTinhGSObject.tenPM2);
                            //    AppState.configs.SetControlPropertyValue(lblPhanMem3, "Text", mayTinhGSObject.tenPM3);

                            //}
                        }
                        else
                        {
                            isCoLoiIP = true;
                            AppState.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao.Properties.Resources.NG);
                            isKetNoiMayTinh = false;
                            if (!MoTaLoiKetNoi.Contains("IPMayTinh"))
                                MoTaLoiKetNoi += "Lỗi IPMayTinh, ";
                            //đưa giá trị info về N/A
                            AppState.configs.SetControlPropertyValue(lblCPU, "Text", "CPU ...");
                            AppState.configs.SetControlPropertyValue(lblRam, "Text", "RAM ...");
                            AppState.configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download ...");
                            AppState.configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload ...");
                            AppState.configs.SetControlPropertyValue(lblDiskSSD, "Text", "SSD (C) ...");
                            AppState.configs.SetControlPropertyValue(lblDiskData, "Text", "DATA (D) ...");

                            AppState.configs.SetControlPropertyValue(lblPhanMem1, "Text", mayTinhGSObject.tenPM1);
                            AppState.configs.SetControlPropertyValue(lblPhanMem2, "Text", mayTinhGSObject.tenPM2);
                            AppState.configs.SetControlPropertyValue(lblPhanMem3, "Text", mayTinhGSObject.tenPM3);
                        }
                    }                    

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

        MQTT_MayTinh_Object mqtt_MayTinh_Object = new MQTT_MayTinh_Object();

        private void timerCheckIP_Tick(object sender, EventArgs e)
        {
            try
            {    
                if (!checkIPWorker.IsBusy)
                {
                    checkIPWorker.RunWorkerAsync();
                }      
               
                if (isLoiKetNoiIP)
                {
                    //có cảnh báo
                    bool isLuuCanhBao = false;
                    if (MoTaLoiKetNoi == Last_MoTaLoiKetNoi)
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
                        Last_MoTaLoiKetNoi = MoTaLoiKetNoi;

                        // ghi cảnh báo mất kết nối IP của máy tính giám sát
                        AppState.configs.Try(() => AppState.configs.Repo.ComputerAlerts.Insert(new ComputerAlertRecord { AlertTime = DateTime.Now, ComputerIp = mayTinhGSObject.IPMayTinh, ComputerCode = mayTinhGSObject.MaSo, ComputerName = mayTinhGSObject.TenMayTinh, DirectionDescription = "", IsIpAlert = isLoiKetNoiIP, IpAlertReason = MoTaLoiKetNoi }) > 0);
                    }    
                }

                #region gửi thông tin lên MQTT
                if (AppState.configs.isDaySuKienLenMQTT)
                {
                    try
                    {
                        
                        if (isLoiKetNoiIP)
                            mqtt_MayTinh_Object.isCoCanhBao = true;

            
                        if (isKetNoiMayTinh)
                        {
                            mqtt_MayTinh_Object.trangThaiIP = 2;
                            
                        }

                        else
                        {
                            mqtt_MayTinh_Object.trangThaiIP = 1;
                            AppState.configs.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.Red);
                            AppState.configs.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Yellow);
                        }
                            
                        //if (picIO.Image == STM_CanhBao.Properties.Resources.NA)
                        //    mqtt_MayTinh_Object.trangThaiIP = 0;
                      

                        mqtt_MayTinh_Object.cpu = lblCPU.Text;
                        mqtt_MayTinh_Object.ram = lblRam.Text;
                        mqtt_MayTinh_Object.download = lblNetworkDownload.Text;
                        mqtt_MayTinh_Object.upload = lblNetworkUpload.Text;
                        mqtt_MayTinh_Object.ssd = lblDiskSSD.Text;
                        mqtt_MayTinh_Object.data = lblDiskData.Text;
                        mqtt_MayTinh_Object.phanMem1 = lblPhanMem1.Text;
                        mqtt_MayTinh_Object.phanMem2 = lblPhanMem2.Text;
                        mqtt_MayTinh_Object.phanMem3 = lblPhanMem3.Text;

                        AppState.configs.mqtt_publisher_WebBaoCao.Publish(JsonConvert.SerializeObject(mqtt_MayTinh_Object, Formatting.Indented), "MayTinh" + mayTinhGSObject.MaSo);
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

        private void LayThongTinTuSQLWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (!isLoiKetNoiIP)
                    {
                        //đọc thông tin info từ SQL
                        MonitoredComputerRecord trangThai = AppState.configs.Try(() => AppState.configs.Repo.Computers.GetRecentStatus(mayTinhGSObject.ID, 10), (MonitoredComputerRecord)null);
                        if (trangThai != null)
                        {
                            string cpu = (trangThai.CpuStatus ?? "");
                            string ram = (trangThai.RamStatus ?? "");
                            string download = (trangThai.DownloadStatus ?? "");
                            string upload = (trangThai.UploadStatus ?? "");
                            string ssd = (trangThai.SsdDiskStatus ?? "");
                            string data = (trangThai.DataDiskStatus ?? "");

                            string trangThaiPM1 = (trangThai.Software1Status ?? "");
                            string trangThaiPM2 = (trangThai.Software2Status ?? "");
                            string trangThaiPM3 = (trangThai.Software3Status ?? "");

                            mqtt_MayTinh_Object.isCoCanhBao = false;
                            AppState.configs.SetControlPropertyValue(lblCPU, "Text", "CPU - " + cpu);
                            AppState.configs.SetControlPropertyValue(lblRam, "Text", "RAM - " + ram);
                            AppState.configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download - " + download);
                            AppState.configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload - " + upload);
                            AppState.configs.SetControlPropertyValue(lblDiskSSD, "Text", "SSD (C) - " + ssd);
                            AppState.configs.SetControlPropertyValue(lblDiskData, "Text", "DATA (D) - " + data);

                            AppState.configs.SetControlPropertyValue(lblPhanMem1, "Text", trangThaiPM1);
                            AppState.configs.SetControlPropertyValue(lblPhanMem2, "Text", trangThaiPM2);
                            AppState.configs.SetControlPropertyValue(lblPhanMem3, "Text", trangThaiPM3);

                            AppState.configs.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.LightGreen);
                            AppState.configs.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Black);
                        }
                        else
                        {
                            mqtt_MayTinh_Object.isCoCanhBao = true;
                            //phần mềm giám sát đang không bật, nên không lưu được thông tin vào SQL
                            AppState.configs.SetControlPropertyValue(lblCPU, "Text", "CPU ...");
                            AppState.configs.SetControlPropertyValue(lblRam, "Text", "RAM ...");
                            AppState.configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download ...");
                            AppState.configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload ...");
                            AppState.configs.SetControlPropertyValue(lblDiskSSD, "Text", "SSD (C) ...");
                            AppState.configs.SetControlPropertyValue(lblDiskData, "Text", "DATA (D) ...");

                            AppState.configs.SetControlPropertyValue(lblPhanMem1, "Text", mayTinhGSObject.tenPM1);
                            AppState.configs.SetControlPropertyValue(lblPhanMem2, "Text", mayTinhGSObject.tenPM2);
                            AppState.configs.SetControlPropertyValue(lblPhanMem3, "Text", mayTinhGSObject.tenPM3);

                            AppState.configs.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.Red);
                            AppState.configs.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Yellow);
                        }
                    }
                    else
                    {
                        //đưa giá trị info về N/A
                        AppState.configs.SetControlPropertyValue(lblCPU, "Text", "CPU ...");
                        AppState.configs.SetControlPropertyValue(lblRam, "Text", "RAM ...");
                        AppState.configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download ...");
                        AppState.configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload ...");
                        AppState.configs.SetControlPropertyValue(lblDiskSSD, "Text", "SSD (C) ...");
                        AppState.configs.SetControlPropertyValue(lblDiskData, "Text", "DATA (D) ...");

                        AppState.configs.SetControlPropertyValue(lblPhanMem1, "Text", mayTinhGSObject.tenPM1);
                        AppState.configs.SetControlPropertyValue(lblPhanMem2, "Text", mayTinhGSObject.tenPM2);
                        AppState.configs.SetControlPropertyValue(lblPhanMem3, "Text", mayTinhGSObject.tenPM3);
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void timerLayThongTinSQL_Tick(object sender, EventArgs e)
        {
            if (!checkIPWorker.IsBusy)
            {
                checkIPWorker.RunWorkerAsync();
            }
        }
    }
}
