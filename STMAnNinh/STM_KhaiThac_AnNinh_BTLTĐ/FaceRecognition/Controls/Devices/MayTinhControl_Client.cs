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
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Controls.Devices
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

        // Thẻ rộng đúng bằng cột chứa nó (FlowLayoutPanel không tự kéo giãn control con)
        Control fittedParent;

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (fittedParent != null) fittedParent.ClientSizeChanged -= FitWidth;
            fittedParent = Parent;
            if (fittedParent == null) return;
            fittedParent.ClientSizeChanged += FitWidth;
            FitWidth(fittedParent, e);
        }

        void FitWidth(object sender, EventArgs e)
        {
            int width = fittedParent.ClientSize.Width - Margin.Horizontal;
            if (width > 0 && width != Width) Width = width;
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timer1_Tick", ex);
            }
        }

        DateTime lastEventXuLy = DateTime.Now.AddMinutes(-2);

        // Chuỗi gốc dạng "CPU - 91%", "<tên> đang chạy"; thẻ tách thành cột nhãn và cột giá trị.
        private void ShowMetrics(string cpu, string ram, string download, string upload)
        {
            AppState.configs.SetControlPropertyValue(lblCPU, "Text", CardText.Value(cpu));
            AppState.configs.SetControlPropertyValue(lblRam, "Text", CardText.Value(ram));
            AppState.configs.SetControlPropertyValue(lblNetworkDownload, "Text", CardText.Value(download));
            AppState.configs.SetControlPropertyValue(lblNetworkUpload, "Text", CardText.Value(upload));
        }

        private void ShowSoftware(string software1, string software2, string software3)
        {
            ShowSoftwareRow(lblPhanMem1, lblSoftware1Status, software1);
            ShowSoftwareRow(lblPhanMem2, lblSoftware2Status, software2);
            ShowSoftwareRow(lblPhanMem3, lblSoftware3Status, software3);
        }

        private void ShowSoftwareRow(Label nameLabel, Label statusLabel, string line)
        {
            CardText.Software(line, out string name, out string status);
            AppState.configs.SetControlPropertyValue(nameLabel, "Text", name);
            AppState.configs.SetControlPropertyValue(statusLabel, "Text", status);
        }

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

                        ShowMetrics(mayTinh_Object.cpu, mayTinh_Object.ram, mayTinh_Object.download, mayTinh_Object.upload);
                        DiskListView.Show(pnlDisks, DiskListView.Lines(mayTinh_Object.disks, mayTinh_Object.ssd, mayTinh_Object.data));

                        ShowSoftware(mayTinh_Object.phanMem1, mayTinh_Object.phanMem2, mayTinh_Object.phanMem3);
                    }

                    if (lastEventXuLy.AddMinutes(1) <= DateTime.Now)
                    {
                        //đưa giá trị info về N/A
                        AppState.configs.SetControlPropertyValue(picIO, "Image", Properties.Resources.NA);

                        ShowMetrics("CPU ...", "RAM ...", "Download ...", "Upload ...");
                        DiskListView.Show(pnlDisks, DiskListView.Lines(null, "SSD (C) ...", "DATA (D) ..."));

                        ShowSoftware(mayTinhGSObject.tenPM1, mayTinhGSObject.tenPM2, mayTinhGSObject.tenPM3);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LayThongTinTuMQTTWorker_DoWork", ex);
                }
            }
        }
    }
}
