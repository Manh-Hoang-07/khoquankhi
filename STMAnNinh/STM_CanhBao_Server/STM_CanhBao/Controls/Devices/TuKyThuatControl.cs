using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.NetworkInformation;
using Newtonsoft.Json;
using STM_CanhBao.Core;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Ui;
using STM_CanhBao.Integration.Io;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Services;

namespace STM_CanhBao.Controls.Devices
{
    /// <summary>
    /// Một tủ kỹ thuật trên màn hình chính: danh sách bộ IO, điểm báo động và camera được vẽ động theo số lượng khai báo.
    /// Input của bộ IO lấy từ <see cref="IoModuleHub"/> (mỗi bộ IO một luồng đọc nền, dùng chung giữa các tủ).
    /// </summary>
    public partial class TuKyThuatControl : UserControl
    {
        const int RowHeight = 24;

        // Một dòng hiển thị (biểu tượng + tên) và trạng thái gửi MQTT tương ứng
        class ItemRow
        {
            public PictureBox Pic;
            public Label Lbl;
            public MQTT_TrangThaiThietBi Mq;
        }
        class ModuleRow : ItemRow { public IoModuleObject Module; }
        class AlarmRow : ItemRow { public AlarmPointObject Point; public IoModuleObject Module; }
        class CamRow : ItemRow { public CabinetCameraObject Cam; }

        readonly List<ModuleRow> moduleRows = new List<ModuleRow>();
        readonly List<AlarmRow> alarmRows = new List<AlarmRow>();
        readonly List<CamRow> camRows = new List<CamRow>();

        private TuKyThuatObject tuKyThuatObject = new TuKyThuatObject();
        public TuKyThuatObject TuKyThuatObject
        {
            get { return tuKyThuatObject; }
            set
            {
                tuKyThuatObject = value;
                if (tuKyThuatObject.MaTu == 0)
                    lblTenTu.SafeInvoke(d => d.Text = "TỦ TRUNG TÂM");
                else
                    lblTenTu.SafeInvoke(d => d.Text = "TỦ KỸ THUẬT " + tuKyThuatObject.MaTu);
                lblViTri.SafeInvoke(d => d.Text = tuKyThuatObject.ViTri);

                this.SafeInvoke(c => c.BuildItems());
            }
        }

        public TuKyThuatControl()
        {
            InitializeComponent();
            timer1.Enabled = true;   // cập nhật trạng thái mỗi giây; bộ IO chưa kiểm tra xong thì chưa báo lỗi (IoModuleState.Checked)
        }

        #region Vẽ danh sách thiết bị
        private void BuildItems()
        {
            pnlItems.SuspendLayout();
            foreach (Control c in pnlItems.Controls.Cast<Control>().ToList())
                c.Dispose();
            pnlItems.Controls.Clear();
            moduleRows.Clear();
            alarmRows.Clear();
            camRows.Clear();
            mqtt_TuKyThuat_Object.boIO.Clear();
            mqtt_TuKyThuat_Object.baoDong.Clear();
            mqtt_TuKyThuat_Object.cam.Clear();

            int y = 2;

            // các bộ IO mà tủ đang dùng (mỗi bộ IO một dòng)
            var usedModules = new List<IoModuleObject>();
            foreach (AlarmPointObject a in tuKyThuatObject.AlarmPoints)
            {
                IoModuleObject m = IoModuleService.GetIoModule(a.IoModuleID);
                if (m != null && !usedModules.Contains(m)) usedModules.Add(m);
            }
            foreach (IoModuleObject m in usedModules)
            {
                var row = new ModuleRow { Module = m };
                AddRow(row, "Bộ IO " + m.ToString(), ref y);
                row.Mq = new MQTT_TrangThaiThietBi { ten = m.Name, ip = m.IP, trangThai = 0 };
                mqtt_TuKyThuat_Object.boIO.Add(row.Mq);
                moduleRows.Add(row);
            }

            // các điểm báo động
            foreach (AlarmPointObject a in tuKyThuatObject.AlarmPoints)
            {
                var row = new AlarmRow { Point = a, Module = IoModuleService.GetIoModule(a.IoModuleID) };
                AddRow(row, a.Name, ref y);
                row.Mq = new MQTT_TrangThaiThietBi { ten = a.Name, ip = row.Module != null ? row.Module.IP : "", trangThai = 0 };
                mqtt_TuKyThuat_Object.baoDong.Add(row.Mq);
                alarmRows.Add(row);
            }

            // camera (bỏ qua camera chưa có IP thật)
            foreach (CabinetCameraObject c in tuKyThuatObject.Cameras)
            {
                if (string.IsNullOrWhiteSpace(c.IP) || c.IP == "127.0.0.1") continue;
                var row = new CamRow { Cam = c };
                AddRow(row, c.Name, ref y);
                row.Mq = new MQTT_TrangThaiThietBi { ten = c.Name, ip = c.IP, trangThai = 0 };
                mqtt_TuKyThuat_Object.cam.Add(row.Mq);
                camRows.Add(row);
            }

            pnlItems.Height = y + 2;
            lblUpdateTime.Top = pnlItems.Bottom + 2;
            this.Height = lblUpdateTime.Bottom + 4;
            pnlItems.ResumeLayout(true);
        }

        private void AddRow(ItemRow row, string text, ref int y)
        {
            row.Pic = new PictureBox();
            row.Pic.Location = new Point(9, y);
            row.Pic.Size = new Size(25, 25);
            row.Pic.SizeMode = PictureBoxSizeMode.StretchImage;
            row.Pic.TabStop = false;

            row.Lbl = new Label();
            row.Lbl.AutoSize = false;
            row.Lbl.AutoEllipsis = true;
            row.Lbl.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            row.Lbl.ForeColor = Color.Black;
            row.Lbl.Location = new Point(37, y + 3);
            row.Lbl.Size = new Size(200, 21);
            row.Lbl.Text = text;

            pnlItems.Controls.Add(row.Pic);
            pnlItems.Controls.Add(row.Lbl);
            y += RowHeight;
        }
        #endregion

        #region Cập nhật trạng thái (timer 1 giây, luồng giao diện)
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                lblUpdateTime.SafeInvoke(d => d.Text = DateTime.Now.ToString("HH:mm:ss"));

                RefreshInputs();

                if (isLoiKetNoiIP || isLoiBaoDong)
                {
                    mqtt_TuKyThuat_Object.isCoCanhBao = true;
                    UiHelper.SetControlPropertyValue(lblTenTu, "BackColor", Color.Red);
                    UiHelper.SetControlPropertyValue(lblTenTu, "ForeColor", Color.Yellow);
                }
                else
                {
                    mqtt_TuKyThuat_Object.isCoCanhBao = false;
                    UiHelper.SetControlPropertyValue(lblTenTu, "BackColor", Color.LightGreen);
                    UiHelper.SetControlPropertyValue(lblTenTu, "ForeColor", Color.Black);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timer1_Tick", ex);
            }
        }

        // Đọc ảnh chụp trạng thái của các bộ IO và cập nhật từng điểm báo động
        private void RefreshInputs()
        {
            bool anyAlarm = false;
            var desc = new StringBuilder();

            foreach (AlarmRow r in alarmRows)
            {
                if (r.Module == null)
                {
                    SetRow(r, STM_CanhBao.Properties.Resources.NA, r.Point.Name + " ???", Color.Red, 0);
                    continue;
                }

                IoModuleState st = IoModuleService.ioHub.GetState(r.Module);
                if (!st.Checked) continue;   // chưa biết (mới khởi động): không coi là lỗi

                if (!st.Connected || st.Inputs == null || r.Point.Channel < 0 || r.Point.Channel >= st.Inputs.Length)
                {
                    SetRow(r, STM_CanhBao.Properties.Resources.NA, r.Point.Name + " ???", Color.Red, 0);
                }
                else if (st.Inputs[r.Point.Channel])
                {
                    SetRow(r, STM_CanhBao.Properties.Resources.NG, r.Point.Name + " - Bất thường", Color.Red, 1);
                    anyAlarm = true;
                    if (desc.ToString().IndexOf(r.Point.Name, StringComparison.Ordinal) < 0)
                        desc.Append("Lỗi bộ báo động " + r.Point.Name + " - Mất nguồn, ");
                }
                else
                {
                    SetRow(r, STM_CanhBao.Properties.Resources.OK, r.Point.Name, Color.Black, 2);
                }
            }

            isLoiBaoDong = anyAlarm;
            MoTaLoiBaoDong = desc.ToString();
        }

        private void SetRow(ItemRow r, Image image, string text, Color color, int mqttState)
        {
            r.Pic.Image = image;
            r.Lbl.Text = text;
            r.Lbl.ForeColor = color;
            if (r.Mq != null) r.Mq.trangThai = mqttState;
        }
        #endregion

        #region Kiểm tra kết nối bộ IO và camera (timer 2 giây)
        bool isLoiKetNoiIP = false;
        string MoTaLoiKetNoi = "";
        string Last_MoTaLoiKetNoi = "";

        bool isLoiBaoDong = false;
        string MoTaLoiBaoDong = "";
        string Last_MoTaLoiBaoDong = "";

        static async Task<bool> PingOk(string ip)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = await ping.SendPingAsync(ip, 1000);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }

        private void checkIPWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (worker.CancellationPending) return;
            try
            {
                bool isCoLoiIP = false;
                var moTa = new StringBuilder();
                int tongHopBoIO = 0;   // 0 chưa biết, 1 có bộ IO lỗi, 2 tất cả tốt

                // bộ IO: lấy từ luồng đọc nền, không ping lại ở đây
                foreach (ModuleRow r in moduleRows)
                {
                    IoModuleState st = IoModuleService.ioHub.GetState(r.Module);
                    if (!st.Checked) { r.Mq.trangThai = 0; continue; }
                    if (st.Connected)
                    {
                        r.Mq.trangThai = 2;
                        UiHelper.SetControlPropertyValue(r.Pic, "Image", STM_CanhBao.Properties.Resources.OK);
                        if (tongHopBoIO == 0) tongHopBoIO = 2;
                    }
                    else
                    {
                        r.Mq.trangThai = 1;
                        isCoLoiIP = true;
                        tongHopBoIO = 1;
                        UiHelper.SetControlPropertyValue(r.Pic, "Image", STM_CanhBao.Properties.Resources.NG);
                        moTa.Append("Lỗi bộ IO " + r.Module.ToString() + ", ");
                    }
                }
                mqtt_TuKyThuat_Object.trangThaiAdam = tongHopBoIO;

                // camera: ping song song (chỉ chứng minh KẾT NỐI; hoạt động do CMS-AIS báo khung hình, xem tbl_camera_status)
                Task<bool>[] pings = camRows.Select(c => PingOk(c.Cam.IP)).ToArray();
                if (pings.Length > 0) Task.WaitAll(pings);
                for (int i = 0; i < camRows.Count; i++)
                {
                    CamRow c = camRows[i];
                    if (pings[i].Result)
                    {
                        c.Mq.trangThai = 2;
                        c.Mq.ketNoi = 2;
                        UiHelper.SetControlPropertyValue(c.Pic, "Image", STM_CanhBao.Properties.Resources.OK);
                        UiHelper.SetControlPropertyValue(c.Lbl, "Text", c.Cam.Name);
                        UiHelper.SetControlPropertyValue(c.Lbl, "ForeColor", Color.Black);
                    }
                    else
                    {
                        c.Mq.trangThai = 1;
                        c.Mq.ketNoi = 1;
                        c.Mq.hoatDong = 1;
                        isCoLoiIP = true;
                        UiHelper.SetControlPropertyValue(c.Pic, "Image", STM_CanhBao.Properties.Resources.NG);
                        UiHelper.SetControlPropertyValue(c.Lbl, "Text", c.Cam.Name + " - Lỗi");
                        UiHelper.SetControlPropertyValue(c.Lbl, "ForeColor", Color.Red);
                        moTa.Append("Lỗi IP Cam " + c.Cam.Name + ", ");
                    }
                }

                isLoiKetNoiIP = isCoLoiIP;
                MoTaLoiKetNoi = isCoLoiIP ? moTa.ToString() : "";
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong checkIPWorker_DoWork", ex);
            }
        }
        #endregion

        #region Lưu cảnh báo, gửi MQTT (timer 2 giây)
        MQTT_TuKyThuat_Object mqtt_TuKyThuat_Object = new MQTT_TuKyThuat_Object();
        DateTime lastEventLuuSQL = DateTime.Now.AddMinutes(-2);

        private void timerCheckIP_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!checkIPWorker.IsBusy)
                {
                    checkIPWorker.RunWorkerAsync();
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
                    if (isLuuCanhBao)
                    {
                        lastEventLuuSQL = DateTime.Now;
                        Last_MoTaLoiBaoDong = MoTaLoiBaoDong;
                        Last_MoTaLoiKetNoi = MoTaLoiKetNoi;

                        // ghi cảnh báo tủ kỹ thuật (lỗi báo động hoặc mất kết nối bộ IO/camera)
                        AppState.Database.Try(() => AppState.configs.Repo.CabinetAlerts.Insert(new CabinetAlertRecord { AlertTime = DateTime.Now, TechnicalCabinetId = tuKyThuatObject.ID, CabinetCode = tuKyThuatObject.MaTu, Location = tuKyThuatObject.ViTri, DirectionDescription = "", IsAlarmUnitAlert = isLoiBaoDong, AlarmUnitAlertReason = MoTaLoiBaoDong, IsIpAlert = isLoiKetNoiIP, IpAlertReason = MoTaLoiKetNoi }) > 0);
                    }
                }

                #region gửi thông tin lên MQTT
                if (AppState.configs.isDaySuKienLenMQTT)
                {
                    try
                    {
                        mqtt_TuKyThuat_Object.DongBoTruongCu();
                        mqtt_TuKyThuat_Object.thoiGian = DateTime.Now;
                        AppState.mqtt_publisher_WebBaoCao.Publish(JsonConvert.SerializeObject(mqtt_TuKyThuat_Object, Formatting.Indented), "TuKyThuat" + tuKyThuatObject.MaTu);
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi SendMQTT_TuKyThuat", ex);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerCheckIP_Tick", ex);
            }
        }
        #endregion
    }
}
