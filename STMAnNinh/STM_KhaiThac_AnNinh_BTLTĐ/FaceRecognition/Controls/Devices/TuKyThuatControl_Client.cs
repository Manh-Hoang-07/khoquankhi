using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using SilverSea.Video.Tools;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Mqtt;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Services;

namespace STM_KhaiThac_AnNinh.Controls.Devices
{
    /// <summary>
    /// Một tủ kỹ thuật trên màn hình Client: bộ IO, điểm báo động và camera vẽ động theo số lượng khai báo trong CSDL.
    /// Trạng thái nhận qua MQTT từ Server (topic "TuKyThuat" + mã tủ), ghép theo thứ tự với danh sách Server gửi
    /// (boIO, baoDong, cam). Bản tin đời cũ (chưa có danh sách) dùng các trường trangThaiBaoDong1..5 / trangThaiCam1..6.
    /// </summary>
    public partial class TuKyThuatControl_Client : UserControl
    {
        const int RowHeight = 24;

        // Một dòng hiển thị (biểu tượng + tên)
        class ItemRow
        {
            public PictureBox Pic;
            public Label Lbl;
            public string Name;      // tên gốc (chưa kèm hậu tố trạng thái)
            public string Ip;        // IP bộ IO / camera, để đối chiếu với bản tin
        }

        readonly List<ItemRow> moduleRows = new List<ItemRow>();
        readonly List<ItemRow> alarmRows = new List<ItemRow>();
        readonly List<ItemRow> camRows = new List<ItemRow>();

        bool daBaoLechCauHinh = false;   // chỉ ghi log lệch cấu hình Server/Client một lần cho mỗi lần dựng

        private TuKyThuatObject tuKyThuatObject = new TuKyThuatObject();
        public TuKyThuatObject TuKyThuatObject
        {
            get { return tuKyThuatObject; }
            set
            {
                tuKyThuatObject = value;
                if (tuKyThuatObject.MaTu == 0)
                    lblTenTu.SafeInvoke(d => d.Text = Lang.T("TỦ TRUNG TÂM"));
                else
                    lblTenTu.SafeInvoke(d => d.Text = Lang.T("TỦ KỸ THUẬT ") + tuKyThuatObject.MaTu);
                lblViTri.SafeInvoke(d => d.Text = tuKyThuatObject.ViTri);

                this.SafeInvoke(c => c.BuildItems());
            }
        }

        public TuKyThuatControl_Client()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        #region Vẽ danh sách thiết bị (giống Server: bộ IO đang dùng, điểm báo động, camera có IP thật)
        private void BuildItems()
        {
            pnlItems.SuspendLayout();
            foreach (Control c in pnlItems.Controls.Cast<Control>().ToList())
                c.Dispose();
            pnlItems.Controls.Clear();
            moduleRows.Clear();
            alarmRows.Clear();
            camRows.Clear();
            daBaoLechCauHinh = false;

            int y = 2;

            // các bộ IO mà tủ đang dùng (mỗi bộ IO một dòng), theo thứ tự xuất hiện ở điểm báo động
            var usedModules = new List<IoModuleObject>();
            foreach (AlarmPointObject a in tuKyThuatObject.AlarmPoints)
            {
                IoModuleObject m = IoModuleService.GetIoModule(a.IoModuleID);
                if (m != null && !usedModules.Contains(m)) usedModules.Add(m);
            }
            foreach (IoModuleObject m in usedModules)
            {
                var row = new ItemRow { Name = Lang.T("Bộ IO ") + m.ToString(), Ip = m.IP };
                AddRow(row, row.Name, ref y);
                SetRow(row, Properties.Resources.NA, row.Name, Color.Black);
                moduleRows.Add(row);
            }

            // các điểm báo động
            foreach (AlarmPointObject a in tuKyThuatObject.AlarmPoints)
            {
                IoModuleObject m = IoModuleService.GetIoModule(a.IoModuleID);
                var row = new ItemRow { Name = a.Name, Ip = m != null ? m.IP : "" };
                AddRow(row, row.Name, ref y);
                SetRow(row, Properties.Resources.NA, row.Name, Color.Black);
                alarmRows.Add(row);
            }

            // camera (bỏ qua camera chưa có IP thật)
            foreach (CabinetCameraObject c in tuKyThuatObject.Cameras)
            {
                if (string.IsNullOrWhiteSpace(c.IP) || c.IP == "127.0.0.1") continue;
                var row = new ItemRow { Name = c.Name, Ip = c.IP };
                AddRow(row, row.Name, ref y);
                SetRow(row, Properties.Resources.NA, row.Name, Color.Black);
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

        // an toàn đa luồng (BackgroundWorker): đi qua SetControlPropertyValue như các điều khiển khác
        private void SetRow(ItemRow r, Image image, string text, Color color)
        {
            UiHelper.SetControlPropertyValue(r.Pic, "Image", image);
            UiHelper.SetControlPropertyValue(r.Lbl, "Text", text);
            UiHelper.SetControlPropertyValue(r.Lbl, "ForeColor", color);
        }
        #endregion

        #region Hiển thị trạng thái nhận từ MQTT
        // trangThai: 0 chưa biết, 1 có cảnh báo, 2 bình thường
        private void HienThiTrangThai(ItemRow r, int trangThai, string hauToLoi)
        {
            if (trangThai == 2)
                SetRow(r, Properties.Resources.OK, r.Name, Color.Black);
            else if (trangThai == 1)
                SetRow(r, Properties.Resources.NG, r.Name + hauToLoi, Color.Red);
            else
                SetRow(r, Properties.Resources.NA, r.Name, Color.Black);
        }

        private void HienThiDanhSach(List<ItemRow> rows, List<MQTT_TrangThaiThietBi> list, string hauToLoi, string loai)
        {
            // ghép theo thứ tự với danh sách Server gửi; kiểm tra IP để phát hiện lệch cấu hình giữa Server và Client
            if (list.Count != rows.Count)
                BaoLech(loai + ": Server gửi " + list.Count + " mục, Client có " + rows.Count + " mục");
            for (int i = 0; i < rows.Count && i < list.Count; i++)
            {
                if (!string.IsNullOrEmpty(list[i].ip) && !string.IsNullOrEmpty(rows[i].Ip) && list[i].ip != rows[i].Ip)
                    BaoLech(loai + " #" + (i + 1) + ": Server '" + list[i].ten + "' (" + list[i].ip + ") khác Client '" + rows[i].Name + "' (" + rows[i].Ip + ")");
                HienThiTrangThai(rows[i], list[i].trangThai, hauToLoi);
            }
        }

        private void HienThiTrangThai(ItemRow r, int trangThai) { HienThiTrangThai(r, trangThai, ""); }

        private void BaoLech(string noiDung)
        {
            if (daBaoLechCauHinh) return;
            daBaoLechCauHinh = true;
            AppLog.Add(LogType.Warning, LogModule.UI, "Tủ: cấu hình ở Server và Client lệch nhau, mở lại Client sau khi Server cập nhật cấu hình", data: new { maTu = tuKyThuatObject.MaTu, noiDung = noiDung });
        }

        // bản tin đời cũ: chỉ có trangThaiAdam, trangThaiBaoDong1..5, trangThaiCam1..6
        private void HienThiTruongCu(MQTT_TuKyThuat_Object m)
        {
            foreach (ItemRow r in moduleRows)
                HienThiTrangThai(r, m.trangThaiAdam);

            int[] bd = { m.trangThaiBaoDong1, m.trangThaiBaoDong2, m.trangThaiBaoDong3, m.trangThaiBaoDong4, m.trangThaiBaoDong5 };
            for (int i = 0; i < alarmRows.Count; i++)
                HienThiTrangThai(alarmRows[i], i < bd.Length ? bd[i] : 0, Lang.T(" - Bất thường"));

            int[] cam = { m.trangThaiCam1, m.trangThaiCam2, m.trangThaiCam3, m.trangThaiCam4, m.trangThaiCam5, m.trangThaiCam6 };
            for (int i = 0; i < camRows.Count; i++)
                HienThiTrangThai(camRows[i], i < cam.Length ? cam[i] : 0, Lang.T(" - Lỗi"));
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblUpdateTime.SafeInvoke(d => d.Text = DateTime.Now.ToString("HH:mm:ss"));
            try
            {
                if (!LayThongTinTuMQTTWorker.IsBusy)
                {
                    LayThongTinTuMQTTWorker.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timer1_Tick", ex);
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
                    string datastring = tuKyThuatObject.listDataMQTT.DequeueLatest();   // mỗi bản tin là trạng thái đầy đủ: chỉ cần bản mới nhất
                    if (datastring != null)
                    {
                        lastEventXuLy = DateTime.Now;
                        MQTT_TuKyThuat_Object m = JsonConvert.DeserializeObject<MQTT_TuKyThuat_Object>(datastring);

                        if (m.boIO.Count == 0 && m.baoDong.Count == 0 && m.cam.Count == 0)
                        {
                            HienThiTruongCu(m);
                        }
                        else
                        {
                            // bộ IO: Server gửi theo từng bộ IO của tủ; nếu thiếu danh sách thì dùng trạng thái tổng hợp trangThaiAdam
                            if (m.boIO.Count > 0)
                                HienThiDanhSach(moduleRows, m.boIO, "", Lang.T("Bộ IO"));
                            else
                                foreach (ItemRow r in moduleRows) HienThiTrangThai(r, m.trangThaiAdam);

                            HienThiDanhSach(alarmRows, m.baoDong, Lang.T(" - Bất thường"), Lang.T("Báo động"));
                            HienThiDanhSach(camRows, m.cam, Lang.T(" - Lỗi"), "Camera");
                        }

                        if (m.isCoCanhBao)
                        {
                            UiHelper.SetControlPropertyValue(lblTenTu, "BackColor", Color.Red);
                            UiHelper.SetControlPropertyValue(lblTenTu, "ForeColor", Color.Yellow);
                        }
                        else
                        {
                            UiHelper.SetControlPropertyValue(lblTenTu, "BackColor", Color.LightGreen);
                            UiHelper.SetControlPropertyValue(lblTenTu, "ForeColor", Color.Black);
                        }
                    }

                    // quá 1 phút không có bản tin: chuyển về "chưa biết"
                    if (lastEventXuLy.AddMinutes(1) <= DateTime.Now)
                    {
                        foreach (ItemRow r in moduleRows.Concat(alarmRows).Concat(camRows).ToList())
                            SetRow(r, Properties.Resources.NA, r.Name, Color.Black);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LayThongTinTuMQTTWorker_DoWork", ex);
                }
            }
        }
        #endregion
    }
}
