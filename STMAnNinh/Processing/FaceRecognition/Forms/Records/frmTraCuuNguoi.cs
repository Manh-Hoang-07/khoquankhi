using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Nest;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Forms.Records
{
    /// <summary>
    /// Tra cứu sự kiện người (PAR) trên Elasticsearch tblpar_yyyy_MM.
    /// Lọc theo thời gian, camera, giới tính, trang phục, mũ/balo. Riêng với
    /// khuôn mặt (SQL) và biển số. Form tự chứa, không phụ thuộc các form
    /// báo cáo của app khai thác.
    /// </summary>
    public partial class frmTraCuuNguoi : Form
    {
        private DateTimePicker dtpTu;
        private DateTimePicker dtpDen;
        private ComboBox cboCamera;
        private ComboBox cboGender;
        private ComboBox cboTop;
        private ComboBox cboBottom;
        private ComboBox cboHat;
        private ComboBox cboBag;
        private Button btnTim;
        private ListView lstKetQua;
        private Label lblTong;
        private Button btnDemTheoCamera;
        private Button btnDemTheoGio;
        private ListView lstThongKe;

        public frmTraCuuNguoi()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Tra cứu người (PAR)";
            Size = new Size(980, 620);
            StartPosition = FormStartPosition.CenterParent;

            dtpTu = new DateTimePicker { Location = new Point(12, 12), Width = 170, Value = DateTime.Today };
            dtpDen = new DateTimePicker { Location = new Point(196, 12), Width = 170, Value = DateTime.Today };
            cboCamera = new ComboBox { Location = new Point(380, 10), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            cboCamera.Items.Add(new LabeledInt("Tất cả camera", -1));
            cboCamera.SelectedIndex = 0;
            cboGender = new ComboBox { Location = new Point(520, 10), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cboGender.Items.AddRange(new object[] { "", "male", "female", "unknown" }); cboGender.SelectedIndex = 0;
            cboTop = new ComboBox { Location = new Point(640, 10), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTop.Items.AddRange(new object[] { "", "short_sleeve", "long_sleeve", "jacket", "unknown" }); cboTop.SelectedIndex = 0;
            cboBottom = new ComboBox { Location = new Point(760, 10), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cboBottom.Items.AddRange(new object[] { "", "shorts", "pants", "skirt", "unknown" }); cboBottom.SelectedIndex = 0;
            cboHat = new ComboBox { Location = new Point(12, 44), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cboHat.Items.AddRange(new object[] { "", "true", "false" }); cboHat.SelectedIndex = 0;
            cboBag = new ComboBox { Location = new Point(130, 44), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cboBag.Items.AddRange(new object[] { "", "true", "false" }); cboBag.SelectedIndex = 0;

            btnTim = new Button { Text = "Tìm", Location = new Point(260, 42), Width = 100 };
            btnTim.Click += async (s, e) => await TimKiem();
            btnDemTheoCamera = new Button { Text = "Đếm theo camera", Location = new Point(380, 42), Width = 130 };
            btnDemTheoCamera.Click += async (s, e) => await ThongKeCamera();
            btnDemTheoGio = new Button { Text = "Đếm theo giờ", Location = new Point(520, 42), Width = 130 };
            btnDemTheoGio.Click += async (s, e) => await ThongKeGio();
            lblTong = new Label { Location = new Point(660, 47), AutoSize = true, Text = "" };

            lstKetQua = new ListView
            {
                Location = new Point(12, 78),
                Size = new Size(956, 330),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            lstKetQua.Columns.Add("Thời gian", 150);
            lstKetQua.Columns.Add("Camera", 90);
            lstKetQua.Columns.Add("Giới tính", 80);
            lstKetQua.Columns.Add("Áo trên", 110);
            lstKetQua.Columns.Add("Quần/dưới", 110);
            lstKetQua.Columns.Add("Mũ", 50);
            lstKetQua.Columns.Add("Balo", 50);
            lstKetQua.Columns.Add("Score", 70);
            lstKetQua.Columns.Add("Khung x;y;w;h", 120);
            lstKetQua.Columns.Add("Ảnh crop", 200);

            lstThongKe = new ListView
            {
                Location = new Point(12, 418),
                Size = new Size(956, 150),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            lstThongKe.Columns.Add("Khóa thống kê", 300);
            lstThongKe.Columns.Add("Số lượng", 140);

            Controls.AddRange(new Control[] { dtpTu, dtpDen, cboCamera, cboGender, cboTop, cboBottom, cboHat, cboBag,
                btnTim, btnDemTheoCamera, btnDemTheoGio, lblTong, lstKetQua, lstThongKe });
        }

        private async Task TimKiem()
        {
            lstKetQua.Items.Clear();
            lblTong.Text = "Đang tìm...";
            await Task.Run(() =>
            {
                try
                {
                    DateTime from = dtpTu.Value.Date;
                    DateTime to = dtpDen.Value.Date.AddDays(1).AddTicks(-1);
                    var search = new ParEventSearch(AppState.configs.clientES, from, to,
                        BuildQuery(from, to));
                    var hits = search.Open(100);
                    // Form gắn vào MainForm (TopLevel=false) nên BeginInvoke thay cho Invoke.
                    BeginInvoke(new Action(() =>
                    {
                        foreach (var h in hits)
                        {
                            var s = h.Source;
                            lstKetQua.Items.Add(new ListViewItem(new[]
                            {
                                s.ngaygio.ToString("yyyy-MM-dd HH:mm:ss"),
                                s.CameraID.ToString(),
                                s.gender ?? "",
                                s.top ?? "",
                                s.bottom ?? "",
                                s.hat ? "Có" : "Không",
                                s.bag ? "Có" : "Không",
                                s.detection_score.ToString("0.00"),
                                s.recPerson ?? "",
                                s.fileAnhCrop ?? ""
                            }));
                        }
                        lblTong.Text = "Tổng: " + search.Total + " sự kiện";
                    }));
                }
                catch (Exception ex)
                {
                    BeginInvoke(new Action(() => lblTong.Text = "Lỗi: " + ex.Message));
                }
            });
        }

        private System.Func<QueryContainerDescriptor<ParLuuES>, QueryContainer> BuildQuery(DateTime from, DateTime to)
        {
            // Bắt giá trị control ngay ở luồng UI để tránh đọc từ luồng nền.
            int? camId = null;
            var cam = cboCamera.SelectedItem as LabeledInt;
            if (cam != null && cam.Value >= 0) camId = cam.Value;
            string gender = cboGender.SelectedItem?.ToString();
            string top = cboTop.SelectedItem?.ToString();
            string bottom = cboBottom.SelectedItem?.ToString();
            bool? hat = cboHat.SelectedItem?.ToString() == "true" ? (bool?)true
                        : cboHat.SelectedItem?.ToString() == "false" ? (bool?)false : null;
            bool? bag = cboBag.SelectedItem?.ToString() == "true" ? (bool?)true
                        : cboBag.SelectedItem?.ToString() == "false" ? (bool?)false : null;

            return q =>
            {
                var must = new List<QueryContainer>
                {
                    q.DateRange(f => f.Field(f1 => f1.ngaygio).GreaterThanOrEquals(from).LessThanOrEquals(to))
                };
                if (camId.HasValue) must.Add(q.Term(f => f.CameraID, camId.Value));
                if (!string.IsNullOrEmpty(gender)) must.Add(q.Term(f => f.gender, gender));
                if (!string.IsNullOrEmpty(top)) must.Add(q.Term(f => f.top, top));
                if (!string.IsNullOrEmpty(bottom)) must.Add(q.Term(f => f.bottom, bottom));
                if (hat.HasValue) must.Add(q.Term(f => f.hat, hat.Value));
                if (bag.HasValue) must.Add(q.Term(f => f.bag, bag.Value));
                return new BoolQuery { Must = must.ToArray() };
            };
        }

        private async Task ThongKeCamera()
        {
            lstThongKe.Items.Clear();
            await Task.Run(() =>
            {
                try
                {
                    DateTime from = dtpTu.Value.Date;
                    DateTime to = dtpDen.Value.Date.AddDays(1).AddTicks(-1);
                    foreach (var x in ParReportRepository.DemTheoCamera(from, to))
                        BeginInvoke(new Action(() => lstThongKe.Items.Add(new ListViewItem(new[] { "Camera " + x.CameraID, x.SoLuong.ToString() }))));
                }
                catch (Exception ex) { BeginInvoke(new Action(() => lblTong.Text = "Lỗi: " + ex.Message)); }
            });
        }

        private async Task ThongKeGio()
        {
            lstThongKe.Items.Clear();
            await Task.Run(() =>
            {
                try
                {
                    DateTime from = dtpTu.Value.Date;
                    DateTime to = dtpDen.Value.Date.AddDays(1).AddTicks(-1);
                    foreach (var x in ParReportRepository.DemTheoGio(from, to))
                        BeginInvoke(new Action(() => lstThongKe.Items.Add(new ListViewItem(new[] { x.Gio, x.SoLuong.ToString() }))));
                }
                catch (Exception ex) { BeginInvoke(new Action(() => lblTong.Text = "Lỗi: " + ex.Message)); }
            });
        }

        private class LabeledInt
        {
            public LabeledInt(string label, int value) { Label = label; Value = value; }
            public string Label { get; }
            public int Value { get; }
            public override string ToString() { return Label; }
        }
    }
}
