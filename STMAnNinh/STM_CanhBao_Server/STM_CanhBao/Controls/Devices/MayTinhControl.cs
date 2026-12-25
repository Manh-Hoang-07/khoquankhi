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
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Ui;

namespace STM_CanhBao.Controls.Devices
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timer1_Tick", ex);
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
                            UiHelper.SetControlPropertyValue(picIO, "Image", STM_CanhBao.Properties.Resources.OK);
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

                            //    UiHelper.SetControlPropertyValue(lblCPU, "Text", "CPU - " + cpu);
                            //    UiHelper.SetControlPropertyValue(lblRam, "Text", "RAM - " + ram);
                            //    UiHelper.SetControlPropertyValue(lblNetworkDownload, "Text", "Download - " + download);
                            //    UiHelper.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload - " + upload);

                            //    UiHelper.SetControlPropertyValue(lblPhanMem1, "Text", trangThaiPM1);
                            //    UiHelper.SetControlPropertyValue(lblPhanMem2, "Text", trangThaiPM2);
                            //    UiHelper.SetControlPropertyValue(lblPhanMem3, "Text", trangThaiPM3);
                            //}
                            //else
                            //{
                            //    //phần mềm giám sát đang không bật, nên không lưu được thông tin vào SQL
                            //    UiHelper.SetControlPropertyValue(lblCPU, "Text", "CPU ...");
                            //    UiHelper.SetControlPropertyValue(lblRam, "Text", "RAM ...");
                            //    UiHelper.SetControlPropertyValue(lblNetworkDownload, "Text", "Download ...");
                            //    UiHelper.SetControlPropertyValue(lblNetworkUpload, "Text", "Upload ...");

                            //    UiHelper.SetControlPropertyValue(lblPhanMem1, "Text", mayTinhGSObject.tenPM1);
                            //    UiHelper.SetControlPropertyValue(lblPhanMem2, "Text", mayTinhGSObject.tenPM2);
                            //    UiHelper.SetControlPropertyValue(lblPhanMem3, "Text", mayTinhGSObject.tenPM3);

                            //}
                        }
                        else
                        {
                            isCoLoiIP = true;
                            UiHelper.SetControlPropertyValue(picIO, "Image", STM_CanhBao.Properties.Resources.NG);
                            isKetNoiMayTinh = false;
                            if (!MoTaLoiKetNoi.Contains("IPMayTinh"))
                                MoTaLoiKetNoi += "Lỗi IPMayTinh, ";
                            //đưa giá trị info về N/A
                            ShowMetrics("CPU ...", "RAM ...", "Download ...", "Upload ...");
                            ShowDisks(null, "SSD (C) ...", "DATA (D) ...");

                            ShowSoftware(mayTinhGSObject.tenPM1, mayTinhGSObject.tenPM2, mayTinhGSObject.tenPM3);
                        }
                    }                    

                    isLoiKetNoiIP = isCoLoiIP;
                    if (!isCoLoiIP)
                        MoTaLoiKetNoi = "";
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong checkIPWorker_DoWork", ex);
                }
            }
        }

        MQTT_MayTinh_Object mqtt_MayTinh_Object = new MQTT_MayTinh_Object();

        /// <summary>
        /// Đọc sức khoẻ máy từ tbl_machine_health do CMS-AIS ghi (nhịp tim 30 giây).
        /// Kết luận "đang hoạt động": heartbeat còn mới (&lt;= 90 giây) và còn camera có khung hình gần đây.
        /// Không có bảng (CSDL chưa migrate) hoặc lỗi: trả hoatDong = 0, không ảnh hưởng kết nối.
        /// </summary>
        void DocSucKhoeMay()
        {
            mqtt_MayTinh_Object.hoatDong = 0;
            mqtt_MayTinh_Object.bangChung = null;
            try
            {
                var h = AppState.Database.Try(() => AppState.Database.Connection.QueryFirstOrDefault<HealthRow>(
                    "select m.last_heartbeat, x.last_frame_at, x.cam_active, x.cam_total" +
                    " from tbl_processing_machines m left join tbl_machine_health x on x.machine_id = m.id" +
                    " where m.host_name = @host order by m.id limit 1",
                    new { host = mayTinhGSObject.TenMayTinh }), null);
                if (h == null) return;
                DateTime? hb = h.last_heartbeat;
                if (hb == null || (DateTime.Now - hb.Value).TotalSeconds > 90)
                {
                    mqtt_MayTinh_Object.hoatDong = 1;
                    mqtt_MayTinh_Object.bangChung = hb == null ? "Chưa có nhịp tim" : "Mất nhịp tim từ " + hb.Value.ToString("HH:mm:ss");
                    return;
                }
                mqtt_MayTinh_Object.hoatDong = 2;
                mqtt_MayTinh_Object.bangChung = "Heartbeat " + hb.Value.ToString("HH:mm:ss")
                    + (h.cam_active > 0 ? ", " + h.cam_active + "/" + (h.cam_total ?? 0) + " camera có hình" : ", không camera nào có hình");
            }
            catch { /* bảng chưa có (chưa migrate) hoặc CSDL chập chờn: giữ hoatDong = 0 */ }
        }

        class HealthRow
        {
            public DateTime? last_heartbeat { get; set; }
            public DateTime? last_frame_at { get; set; }
            public int? cam_active { get; set; }
            public int? cam_total { get; set; }
        }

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
                        AppState.Database.Try(() => AppState.configs.Repo.ComputerAlerts.Insert(new ComputerAlertRecord { AlertTime = DateTime.Now, ComputerIp = mayTinhGSObject.IPMayTinh, ComputerCode = mayTinhGSObject.MaSo, ComputerName = mayTinhGSObject.TenMayTinh, DirectionDescription = "", IsIpAlert = isLoiKetNoiIP, IpAlertReason = MoTaLoiKetNoi }) > 0);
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
                            UiHelper.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.Red);
                            UiHelper.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Yellow);
                        }
                            
                        //if (picIO.Image == STM_CanhBao.Properties.Resources.NA)
                        //    mqtt_MayTinh_Object.trangThaiIP = 0;
                      

                        mqtt_MayTinh_Object.cpu = cpuText;
                        mqtt_MayTinh_Object.ram = ramText;
                        mqtt_MayTinh_Object.download = downloadText;
                        mqtt_MayTinh_Object.upload = uploadText;
                        mqtt_MayTinh_Object.ssd = ssdText;
                        mqtt_MayTinh_Object.data = dataText;
                        mqtt_MayTinh_Object.disks = diskLines;
                        mqtt_MayTinh_Object.phanMem1 = software1Text;
                        mqtt_MayTinh_Object.phanMem2 = software2Text;
                        mqtt_MayTinh_Object.phanMem3 = software3Text;
                        DocSucKhoeMay();   // hoạt động thật của máy (nhịp tim + khung hình từ CMS-AIS), không phải ping

                        AppState.mqtt_publisher_WebBaoCao.Publish(JsonConvert.SerializeObject(mqtt_MayTinh_Object, Formatting.Indented), "MayTinh" + mayTinhGSObject.MaSo);
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi SendMQTT_fileGhiHinh", ex);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerCheckIP_Tick", ex);
            }
        }
        DateTime lastEventLuuSQL = DateTime.Now.AddMinutes(-2);

        // trạng thái ổ đĩa đang hiển thị, dùng lại khi đẩy MQTT
        List<DiskLine> diskLines;
        string ssdText = "", dataText = "";

        private void ShowDisks(List<DiskLine> disks, string ssd, string data)
        {
            ssdText = ssd;
            dataText = data;
            diskLines = disks != null && disks.Count > 0 ? disks : null;
            DiskListView.Show(pnlDisks, DiskListView.Lines(disks, ssd, data));
        }

        // chuỗi gốc đang hiển thị, đẩy MQTT cho các máy khác
        string cpuText = "CPU ...", ramText = "RAM ...", downloadText = "Download ...", uploadText = "Upload ...";
        string software1Text = "", software2Text = "", software3Text = "";

        // Chuỗi gốc dạng "CPU - 91%", "<tên> đang chạy"; thẻ tách thành cột nhãn và cột giá trị.
        private void ShowMetrics(string cpu, string ram, string download, string upload)
        {
            cpuText = cpu;
            ramText = ram;
            downloadText = download;
            uploadText = upload;
            UiHelper.SetControlPropertyValue(lblCPU, "Text", CardText.Value(cpu));
            UiHelper.SetControlPropertyValue(lblRam, "Text", CardText.Value(ram));
            UiHelper.SetControlPropertyValue(lblNetworkDownload, "Text", CardText.Value(download));
            UiHelper.SetControlPropertyValue(lblNetworkUpload, "Text", CardText.Value(upload));
        }

        private void ShowSoftware(string software1, string software2, string software3)
        {
            software1Text = software1;
            software2Text = software2;
            software3Text = software3;
            ShowSoftwareRow(lblPhanMem1, lblSoftware1Status, software1);
            ShowSoftwareRow(lblPhanMem2, lblSoftware2Status, software2);
            ShowSoftwareRow(lblPhanMem3, lblSoftware3Status, software3);
        }

        private void ShowSoftwareRow(Label nameLabel, Label statusLabel, string line)
        {
            CardText.Software(line, out string name, out string status);
            UiHelper.SetControlPropertyValue(nameLabel, "Text", name);
            UiHelper.SetControlPropertyValue(statusLabel, "Text", status);
        }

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
                        MonitoredComputerRecord trangThai = AppState.Database.Try(() => AppState.configs.Repo.Computers.GetRecentStatus(mayTinhGSObject.ID, 10), (MonitoredComputerRecord)null);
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
                            ShowMetrics("CPU - " + cpu, "RAM - " + ram, "Download - " + download, "Upload - " + upload);
                            var disks = AppState.Database.Try(() => AppState.configs.Repo.Computers.GetDisks(mayTinhGSObject.MaSo), new List<ComputerDiskRecord>())
                                .Select(d => new DiskLine { text = d.StatusText, warning = d.IsWarning }).ToList();
                            ShowDisks(disks, "SSD (C) - " + ssd, "DATA (D) - " + data);

                            ShowSoftware(trangThaiPM1, trangThaiPM2, trangThaiPM3);

                            UiHelper.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.LightGreen);
                            UiHelper.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Black);
                        }
                        else
                        {
                            mqtt_MayTinh_Object.isCoCanhBao = true;
                            //phần mềm giám sát đang không bật, nên không lưu được thông tin vào SQL
                            ShowMetrics("CPU ...", "RAM ...", "Download ...", "Upload ...");
                            ShowDisks(null, "SSD (C) ...", "DATA (D) ...");

                            ShowSoftware(mayTinhGSObject.tenPM1, mayTinhGSObject.tenPM2, mayTinhGSObject.tenPM3);

                            UiHelper.SetControlPropertyValue(lblMaSoMay, "BackColor", Color.Red);
                            UiHelper.SetControlPropertyValue(lblMaSoMay, "ForeColor", Color.Yellow);
                        }
                    }
                    else
                    {
                        //đưa giá trị info về N/A
                        ShowMetrics("CPU ...", "RAM ...", "Download ...", "Upload ...");
                        ShowDisks(null, "SSD (C) ...", "DATA (D) ...");

                        ShowSoftware(mayTinhGSObject.tenPM1, mayTinhGSObject.tenPM2, mayTinhGSObject.tenPM3);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LayThongTinTuSQLWorker_DoWork", ex);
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
