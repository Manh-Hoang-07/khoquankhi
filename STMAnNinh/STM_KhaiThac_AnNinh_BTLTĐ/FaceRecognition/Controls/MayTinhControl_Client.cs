using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Mqtt;

namespace STM_KhaiThac_AnNinh.Controls
{
    public partial class MayTinhControl_Client : UserControl
    {

        private MayTinhObject mayTinhGSObject = new MayTinhObject();
        public MayTinhObject MayTinhGSObject
        {
            //Trang thai cua: False la Đóng, True là Mở
            //Trang thai quat: False là tắt, True là Mở
            get { return mayTinhGSObject; }
            set
            {
                mayTinhGSObject = value;
                lblMaSoMay.Text = Lang.T("MÁY TÍNH ") + mayTinhGSObject.MaSo;
                lblTenMayTinh.Text = mayTinhGSObject.TenMayTinh;
                lblIPMayTinh.Text = mayTinhGSObject.IPMayTinh;
            }
        }

        public MayTinhControl_Client()
        {
            InitializeComponent();
            Lang.Apply(this);
            timer1.Start();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblUpdateTime.Text = DateTime.Now.ToString("HH:mm:ss");
            try
            {
                {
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
                    string datastring = mayTinhGSObject.listDataMQTT.DequeueLatest();   // mỗi bản tin là trạng thái đầy đủ: chỉ cần bản mới nhất
                    if (datastring != null)
                    {
                        lastEventXuLy = DateTime.Now;
                        MQTT_MayTinh_Object mayTinh_Object = JsonConvert.DeserializeObject<MQTT_MayTinh_Object>(datastring);

                        {
                            if (mayTinh_Object.trangThaiIP == 2)//ok
                            {
                                AppState.configs.SetControlPropertyValue(picIO, "Image", Properties.Resources.OK);

                            }
                            else if (mayTinh_Object.trangThaiIP == 1)//loi
                            {
                                AppState.configs.SetControlPropertyValue(picIO, "Image", Properties.Resources.NG);

                            }
                            else if (mayTinh_Object.trangThaiIP == 0)//chua lam gi
                            {
                                AppState.configs.SetControlPropertyValue(picIO, "Image", Properties.Resources.NA);

                            }
                        }

                        AppState.configs.SetControlPropertyValue(lblCPU, "Text", mayTinh_Object.cpu);
                        AppState.configs.SetControlPropertyValue(lblRam, "Text", mayTinh_Object.ram);
                        AppState.configs.SetControlPropertyValue(lblNetworkDownload, "Text", mayTinh_Object.download);
                        AppState.configs.SetControlPropertyValue(lblNetworkUpload, "Text", mayTinh_Object.upload);
                        AppState.configs.SetControlPropertyValue(lblDiskSSD, "Text", mayTinh_Object.ssd);
                        AppState.configs.SetControlPropertyValue(lblDiskData, "Text", mayTinh_Object.data);

                        AppState.configs.SetControlPropertyValue(lblPhanMem1, "Text", mayTinh_Object.phanMem1);
                        AppState.configs.SetControlPropertyValue(lblPhanMem2, "Text", mayTinh_Object.phanMem2);
                        AppState.configs.SetControlPropertyValue(lblPhanMem3, "Text", mayTinh_Object.phanMem3);
                    }

                    if (lastEventXuLy.AddMinutes(1) <= DateTime.Now)
                    {
                        //đưa giá trị info về N/A
                        AppState.configs.SetControlPropertyValue(picIO, "Image", Properties.Resources.NA);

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
    }
}
