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
using log4net;
using log4net.Config;
using log4net.Core;
using System.Net.NetworkInformation;
using Newtonsoft.Json;

namespace STM_CanhBao
{
    public partial class MayTinhControl_Client : UserControl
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

        public MayTinhControl_Client()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        //int countTimer = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {            
            //countTimer++;
            lblUpdateTime.Text = DateTime.Now.ToString("HH:mm:ss");
            try
            {        
               //if(countTimer >= 3)
                {
                    //countTimer = 0;
                    if (!LayThongTinTuMQTTWorker.IsBusy)
                    {
                        LayThongTinTuMQTTWorker.RunWorkerAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        DateTime lastEventXuLy = DateTime.Now.AddMinutes(-2);

        private void LayThongTinTuMQTTWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (mayTinhGSObject.listDataMQTT.Count > 0 && mayTinhGSObject.listDataMQTT.TryDequeue(out string datastring))
                    {
                        lastEventXuLy = DateTime.Now;
                        //Configuration.Configuration.logger.Information(datastring);
                        MQTT_MayTinh_Object mayTinh_Object = JsonConvert.DeserializeObject<MQTT_MayTinh_Object>(datastring);
                       
                        //if (picIO.Visible)
                        {
                            if (mayTinh_Object.trangThaiIP == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.OK);
                                if (mayTinh_Object.isCoCanhBao)
                                {
                                    MainForm.configs.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.Red);
                                    MainForm.configs.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Yellow);
                                }
                                else
                                {
                                    MainForm.configs.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.LightGreen);
                                    MainForm.configs.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Black);
                                }
                                
                            }
                            else if (mayTinh_Object.trangThaiIP == 1 || mayTinh_Object.isCoCanhBao)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.Red);
                                MainForm.configs.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Yellow);

                            }
                            else if (mayTinh_Object.trangThaiIP == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.NA);

                            }
                        }

                        MainForm.configs.SetControlPropertyValue(lblCPU, "Text", mayTinh_Object.cpu);
                        MainForm.configs.SetControlPropertyValue(lblRam, "Text", mayTinh_Object.ram);
                        MainForm.configs.SetControlPropertyValue(lblNetworkDownload, "Text", mayTinh_Object.download);
                        MainForm.configs.SetControlPropertyValue(lblNetworkUpload, "Text", mayTinh_Object.upload);
                        MainForm.configs.SetControlPropertyValue(lblDiskSSD, "Text", mayTinh_Object.ssd);
                        MainForm.configs.SetControlPropertyValue(lblDiskData, "Text", mayTinh_Object.data);

                        MainForm.configs.SetControlPropertyValue(lblPhanMem1, "Text", mayTinh_Object.phanMem1);
                        MainForm.configs.SetControlPropertyValue(lblPhanMem2, "Text", mayTinh_Object.phanMem2);
                        MainForm.configs.SetControlPropertyValue(lblPhanMem3, "Text", mayTinh_Object.phanMem3);
                    }

                    if(lastEventXuLy.AddMinutes(1) <= DateTime.Now)
                    {
                        //đưa giá trị info về N/A
                        MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.NA);

                        MainForm.configs.SetControlPropertyValue(lblCPU, "Text", "CPU ...");
                        MainForm.configs.SetControlPropertyValue(lblRam, "Text", "RAM ...");
                        MainForm.configs.SetControlPropertyValue(lblNetworkDownload, "Text", "Download ...");
                        MainForm.configs.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload ...");
                        MainForm.configs.SetControlPropertyValue(lblDiskSSD, "Text", "SSD (C) ...");
                        MainForm.configs.SetControlPropertyValue(lblDiskData, "Text", "DATA (D) ...");

                        MainForm.configs.SetControlPropertyValue(lblPhanMem1, "Text", mayTinhGSObject.tenPM1);
                        MainForm.configs.SetControlPropertyValue(lblPhanMem2, "Text", mayTinhGSObject.tenPM2);
                        MainForm.configs.SetControlPropertyValue(lblPhanMem3, "Text", mayTinhGSObject.tenPM3);
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }
    }
}
