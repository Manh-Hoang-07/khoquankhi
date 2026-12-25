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

        // Một dòng hiển thị (biểu tượng + tên + chấm hoạt động) và trạng thái gửi MQTT tương ứng
        class ItemRow
        {
            public PictureBox Pic;
            public Label Lbl;
            public Label Dot;      // chấm "hoạt động": xám = chưa biết, vàng = thiếu bằng chứng, xanh = đang hoạt động, đỏ = có lỗi
            public MQTT_TrangThaiThietBi Mq;
        }
        class ModuleRow : ItemRow { public IoModuleObject Module; }
        class AlarmRow : ItemRow { public AlarmPointObject Point; public IoModuleObject Module; }
        class CamRow : ItemRow { public CabinetCameraObject Cam; }

        // dòng dữ liệu đọc từ tbl_camera_status (CMS-AIS ghi), khóa theo camera_id của tbl_cameras
        class CamStatusRow
        {
            public int camera_id { get; set; }
            public DateTime? last_frame_at { get; set; }
            public string last_error { get; set; }
        }

        // tra camera_id của tbl_cameras theo video_source (IP hoặc URL RTSP)
        class CameraIdRow
        {
            public int id { get; set; }
            public string video_source { get; set; }
        }

        private readonly ToolTip tipDevices = new ToolTip();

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
                row.Mq.ketNoi = 0;
                row.Mq.hoatDong = 0;
                mqtt_TuKyThuat_Object.boIO.Add(row.Mq);
                moduleRows.Add(row);
            }

            // các điểm báo động
            foreach (AlarmPointObject a in tuKyThuatObject.AlarmPoints)
            {
                var row = new AlarmRow { Point = a, Module = IoModuleService.GetIoModule(a.IoModuleID) };
                AddRow(row, a.Name, ref y);
                row.Mq = new MQTT_TrangThaiThietBi { ten = a.Name, ip = row.Module != null ? row.Module.IP : "", trangThai = 0 };
                row.Mq.ketNoi = 0;
                row.Mq.hoatDong = 0;
                mqtt_TuKyThuat_Object.baoDong.Add(row.Mq);
                alarmRows.Add(row);
            }

            // camera (bỏ qua camera chưa có IP thật)
            foreach (CabinetCameraObject c in tuKyThuatObject.Cameras)
            {
                if (string.IsNullOrWhiteSpace(c.IP) || TachHost(c.IP) == "127.0.0.1") continue;
                var row = new CamRow { Cam = c };
                AddRow(row, c.Name, ref y);
                row.Mq = new MQTT_TrangThaiThietBi { ten = c.Name, ip = c.IP, trangThai = 0 };
                row.Mq.ketNoi = 0;
                row.Mq.hoatDong = 0;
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
            row.Lbl.Size = new Size(178, 21);
            row.Lbl.Text = text;

            // chấm hoạt động bên phải dòng: icon chính (Pic) chỉ nói KẾT NỐI, chấm này nói HOẠT ĐỘNG
            row.Dot = new Label();
            row.Dot.Location = new Point(221, y + 7);
            row.Dot.Size = new Size(12, 12);
            row.Dot.Font = new Font("Microsoft Sans Serif", 9F);
            row.Dot.Text = "●";
            row.Dot.ForeColor = Color.Silver;
            row.Dot.TextAlign = ContentAlignment.MiddleCenter;

            pnlItems.Controls.Add(row.Pic);
            pnlItems.Controls.Add(row.Lbl);
            pnlItems.Controls.Add(row.Dot);
            y += RowHeight;
        }

        /// <summary>Vẽ chấm hoạt động của một dòng theo trường hoatDong trong payload MQTT (0 xám, 1 đỏ, 2 xanh).</summary>
        private void SetDot(ItemRow row, int hoatDong, string bangChung)
        {
            if (row == null || row.Dot == null) return;
            Color mau = hoatDong == 2 ? Color.LimeGreen : (hoatDong == 1 ? Color.Red : Color.Silver);
            string tip = hoatDong == 2 ? "Đang hoạt động" : (hoatDong == 1 ? "Có tín hiệu lỗi" : "Chưa đủ dữ liệu kết luận");
            if (!string.IsNullOrEmpty(bangChung)) tip += ": " + bangChung;
            // gọi từ luồng nền (BackgroundWorker): mọi thao tác control phải về luồng giao diện
            this.SafeInvoke(ct =>
            {
                ct.SetDot(row, mau, tip);
            });
        }

        /// <summary>Gắn tooltip cho dòng (chấm hoạt động + cả label); an toàn khi gọi từ luồng nền.</summary>
        private void SetRowTooltip(ItemRow row, string tip)
        {
            if (row == null) return;
            this.SafeInvoke(ct =>
            {
                if (row.Dot != null) tipDevices.SetToolTip(row.Dot, tip);
                if (row.Lbl != null) tipDevices.SetToolTip(row.Lbl, tip);
            });
        }

        // phần vẽ thật, chỉ chạy trên luồng giao diện
        private void SetDot(ItemRow row, Color mau, string tip)
        {
            row.Dot.ForeColor = mau;
            tipDevices.SetToolTip(row.Dot, tip);
        }

        /// <summary>
        /// Đọc tbl_camera_status do CMS-AIS ghi (bằng chứng khung hình thật) theo từng camera trong tủ.
        /// Bảng chưa migrate hoặc CSDL chập chờn: trả null, không ảnh hưởng luồng ping kết nối.
        /// </summary>
        Dictionary<int, CamStatusRow> DocCameraStatus()
        {
            try
            {
                var list = AppState.Database.Try(() => AppState.Database.Connection.Query<CamStatusRow>(
                    "select camera_id, last_frame_at, last_error from tbl_camera_status"), null);
                if (list == null) return null;
                var map = new Dictionary<int, CamStatusRow>();
                foreach (var r in list) map[r.camera_id] = r;
                return map;
            }
            catch { return null; }
        }

        /// <summary>
        /// Map host của video_source (tbl_cameras) sang camera_id: tbl_camera_status khóa theo id,
        /// còn ô địa chỉ tủ kỹ thuật ghi IP hoặc URL RTSP nên phải tra id qua tbl_cameras.
        /// </summary>
        Dictionary<string, int> DocCameraIds()
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var list = AppState.Database.Try(() => AppState.Database.Connection.Query<CameraIdRow>(
                    "select id, video_source from tbl_cameras where video_source is not null"), null);
                if (list != null)
                    foreach (var r in list)
                    {
                        string h = TachHost(r.video_source);
                        if (!string.IsNullOrEmpty(h) && !map.ContainsKey(h)) map[h] = r.id;
                    }
            }
            catch { }
            return map;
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
                    r.Mq.hoatDong = 1;
                    SetRowTooltip(r, "Chưa gán bộ IO cho điểm báo động này");
                    continue;
                }

                IoModuleState st = IoModuleService.ioHub.GetState(r.Module);
                if (!st.Checked) continue;   // chưa biết (mới khởi động): không coi là lỗi

                if (!st.Connected || st.Inputs == null || r.Point.Channel < 0 || r.Point.Channel >= st.Inputs.Length)
                {
                    SetRow(r, STM_CanhBao.Properties.Resources.NA, r.Point.Name + " ???", Color.Red, 0);
                    r.Mq.ketNoi = 1;
                    r.Mq.hoatDong = 1;
                    SetRowTooltip(r, "Bộ IO " + r.Module.Name + " mất kết nối, không đọc được trạng thái điểm báo động");
                }
                else if (st.Inputs[r.Point.Channel])
                {
                    SetRow(r, STM_CanhBao.Properties.Resources.NG, r.Point.Name + " - Bất thường", Color.Red, 1);
                    r.Mq.ketNoi = 2;
                    r.Mq.hoatDong = 1;
                    SetRowTooltip(r, "Điểm báo động đang báo động (mất nguồn)");
                    anyAlarm = true;
                    if (desc.ToString().IndexOf(r.Point.Name, StringComparison.Ordinal) < 0)
                        desc.Append("Lỗi bộ báo động " + r.Point.Name + " - Mất nguồn, ");
                }
                else
                {
                    SetRow(r, STM_CanhBao.Properties.Resources.OK, r.Point.Name, Color.Black, 2);
                    r.Mq.ketNoi = 2;
                    r.Mq.hoatDong = 2;
                    SetRowTooltip(r, "Bộ IO poll tốt, điểm báo động bình thường");
                }
            }

            // bộ IO: kết nối = poll được, hoạt động = đọc được input thật
            foreach (ModuleRow r in moduleRows)
            {
                IoModuleState st = IoModuleService.ioHub.GetState(r.Module);
                if (!st.Checked) { r.Mq.ketNoi = 0; r.Mq.hoatDong = 0; continue; }
                if (st.Connected)
                {
                    r.Mq.ketNoi = 2;
                    r.Mq.hoatDong = 2;
                    SetRowTooltip(r, "Bộ IO đang poll tốt, đọc được trạng thái input");
                }
                else
                {
                    r.Mq.ketNoi = 1;
                    r.Mq.hoatDong = 1;
                    SetRowTooltip(r, "Bộ IO " + r.Module.Name + " (" + r.Module.IP + ") mất kết nối");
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

        // ICMP ping (1 giây): nhiều camera/server chặn ICMP nên đây chỉ là một bằng chứng kết nối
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

        // Kết nối TCP tới cổng RTSP (mặc định 554): bằng chứng cứng hơn ICMP, không bị chặn bởi firewall ICMP
        static async Task<bool> PortOpen(string ip, int port)
        {
            try
            {
                using (var client = new System.Net.Sockets.TcpClient())
                {
                    var task = client.ConnectAsync(ip, port);
                    var done = await System.Threading.Tasks.Task.WhenAny(task, System.Threading.Tasks.Task.Delay(1500));
                    return done == task && client.Connected;
                }
            }
            catch
            {
                return false;
            }
        }

        // Kết nối được coi là OK khi ICMP thông HOẶC cổng RTSP mở được (nhiều camera chặn ICMP)
        // Tách host và port từ ô địa chỉ: chấp nhận 'ip', 'ip:port' (ví dụ 14.248.94.114:554); mặc định 554
        static string TachHost(string diaChi)
        {
            if (string.IsNullOrEmpty(diaChi)) return diaChi;
            int vt = diaChi.LastIndexOf(':');
            return vt > 0 ? diaChi.Substring(0, vt) : diaChi;
        }

        static int TachPort(string diaChi, int macDinh = 554)
        {
            if (string.IsNullOrEmpty(diaChi)) return macDinh;
            int vt = diaChi.LastIndexOf(':');
            if (vt <= 0) return macDinh;
            int port;
            return int.TryParse(diaChi.Substring(vt + 1), out port) && port > 0 && port <= 65535 ? port : macDinh;
        }

        static int CamIdFromTbl(Dictionary<string, int> map, string diaChi)
        {
            if (map == null || string.IsNullOrEmpty(diaChi)) return 0;
            int id;
            return map.TryGetValue(TachHost(diaChi), out id) ? id : 0;
        }

        // Kết nối OK khi ICMP thông HOẶC cổng TCP (port lấy từ 'ip:port', mặc định 554) mở được
        static async Task<bool> KetNoiCamOk(CabinetCameraObject cam)
        {
            if (await PingOk(TachHost(cam.IP))) return true;
            return await PortOpen(TachHost(cam.IP), TachPort(cam.IP));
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

                // camera: ping ICMP hoặc TCP port khai báo song song (chỉ chứng minh KẾT NỐI); hoạt động suy ra từ tbl_camera_status do CMS-AIS ghi
                Task<bool>[] pings = camRows.Select(c => KetNoiCamOk(c.Cam)).ToArray();
                if (pings.Length > 0) Task.WaitAll(pings);
                var camStatus = DocCameraStatus();
                var camIdByIp = DocCameraIds();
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

                        // hoạt động: chỉ xanh khi có bằng chứng khung hình thật còn mới (tbl_camera_status)
                        DateTime lastFrame;
                        bool co = false;
                        string err = null;
                        int camId = CamIdFromTbl(camIdByIp, c.Cam.IP);
                        if (camStatus != null && camId > 0 && camStatus.TryGetValue(camId, out var rowCam))
                        {
                            DateTime? vFrame = rowCam.last_frame_at;
                            lastFrame = vFrame ?? default(DateTime);
                            err = rowCam.last_error;
                            co = lastFrame != default(DateTime) && (DateTime.Now - lastFrame).TotalSeconds <= 90;
                        }
                        if (co)
                        {
                            c.Mq.hoatDong = 2;
                            SetRowTooltip(c, "Ping OK + còn khung hình trong 90 giây: đang hoạt động");
                        }
                        else if (!string.IsNullOrEmpty(err))
                        {
                            c.Mq.hoatDong = 1;
                            SetRowTooltip(c, "Ping OK nhưng có lỗi stream: " + err);
                        }
                        else
                        {
                            c.Mq.hoatDong = 0;
                            SetRowTooltip(c, "Ping OK nhưng chưa có bằng chứng khung hình (chờ CMS-AIS báo tbl_camera_status)");
                        }
                        SetDot(c, c.Mq.hoatDong, null);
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
                        SetRowTooltip(c, "Mất kết nối: không ping được và không mở được cổng TCP " + TachPort(c.Cam.IP) + " của " + TachHost(c.Cam.IP));
                        SetDot(c, 1, null);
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
