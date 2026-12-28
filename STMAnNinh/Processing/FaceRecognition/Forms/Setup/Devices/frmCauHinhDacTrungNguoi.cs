using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;
using STM_AnNinh.Models.AI;

namespace STM_AnNinh.Forms.Setup.Devices
{
    /// <summary>
    /// Cấu hình Người (PAR) theo camera: bật/tắt timer, kích thước min/max và
    /// danh sách vùng PARRegions. Dữ liệu lưu trong HieuUngAI (JSON của camera),
    /// không thêm bảng PostgreSQL. Form tự chứa — không phụ thuộc DarkForm /
    /// frmVungHienThiGiamSat của app khai thác.
    ///
    /// Vùng PAR hiện lưu dưới dạng bounding box (x;y;w;h) của một khung chữ
    /// nhật; phần vẽ polygon trên ảnh sẽ mở rộng sau khi luồng PAR ổn định.
    /// </summary>
    public partial class frmCauHinhDacTrungNguoi : Form
    {
        private HieuUngAI hieuUngAI = new HieuUngAI();
        private NumericUpDown numTimerPar;
        private NumericUpDown numMinPARRong;
        private NumericUpDown numMaxPARRong;
        private NumericUpDown numMinPARCao;
        private NumericUpDown numMaxPARCao;
        private ListView lstVung;
        private TextBox txtTenVung;
        private TextBox txtBoundingBox;
        private Button btnThemVung;
        private Button btnXoaVung;

        public HieuUngAI HieuUngAI
        {
            get { return hieuUngAI; }
            set
            {
                hieuUngAI = value ?? new HieuUngAI();
                if (hieuUngAI.PARRegions == null) hieuUngAI.PARRegions = new List<ObjectPolygon>();
            }
        }

        public frmCauHinhDacTrungNguoi()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Cấu hình đặc trưng người (PAR)";
            Size = new Size(620, 460);
            StartPosition = FormStartPosition.CenterParent;

            Label lblTimer = new Label { Text = "Chu kỳ gọi AI (ms):", Location = new Point(12, 14), AutoSize = true };
            numTimerPar = new NumericUpDown { Location = new Point(150, 11), Width = 110, Minimum = 0, Maximum = 60000, Value = 500 };

            Label lblMinR = new Label { Text = "Rộng min:", Location = new Point(12, 46), AutoSize = true };
            numMinPARRong = new NumericUpDown { Location = new Point(150, 43), Width = 110, Minimum = 0, Maximum = 10000, Value = 10 };
            Label lblMaxR = new Label { Text = "Rộng max:", Location = new Point(280, 46), AutoSize = true };
            numMaxPARRong = new NumericUpDown { Location = new Point(380, 43), Width = 110, Minimum = 0, Maximum = 10000, Value = 10000 };
            Label lblMinC = new Label { Text = "Cao min:", Location = new Point(12, 78), AutoSize = true };
            numMinPARCao = new NumericUpDown { Location = new Point(150, 75), Width = 110, Minimum = 0, Maximum = 10000, Value = 10 };
            Label lblMaxC = new Label { Text = "Cao max:", Location = new Point(280, 78), AutoSize = true };
            numMaxPARCao = new NumericUpDown { Location = new Point(380, 75), Width = 110, Minimum = 0, Maximum = 10000, Value = 10000 };

            Label lblVung = new Label { Text = "Vùng PAR (tên — bounding box x;y;w;h):", Location = new Point(12, 112), AutoSize = true };
            lstVung = new ListView
            {
                Location = new Point(12, 134),
                Size = new Size(460, 170),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            lstVung.Columns.Add("Tên vùng", 140);
            lstVung.Columns.Add("Bounding box (x;y;w;h)", 300);

            txtTenVung = new TextBox { Location = new Point(12, 314), Width = 170 };
            txtBoundingBox = new TextBox { Location = new Point(190, 314), Width = 170 };
            btnThemVung = new Button { Text = "Thêm vùng", Location = new Point(370, 312), Width = 100 };
            btnXoaVung = new Button { Text = "Xóa vùng đã chọn", Location = new Point(480, 312), Width = 110 };
            btnThemVung.Click += (s, e) => ThemVung();
            btnXoaVung.Click += (s, e) => XoaVung();

            Button btnDong = new Button { Text = "Đóng", Location = new Point(480, 372), Width = 110 };
            btnDong.Click += (s, e) => { Luu(); DialogResult = DialogResult.OK; Close(); };

            Controls.AddRange(new Control[] { lblTimer, numTimerPar, lblMinR, numMinPARRong, lblMaxR, numMaxPARRong,
                lblMinC, numMinPARCao, lblMaxC, numMaxPARCao, lblVung, lstVung, txtTenVung, txtBoundingBox,
                btnThemVung, btnXoaVung, btnDong });
        }

        public void NapTuHieuUngAI()
        {
            numTimerPar.Value = Clamp(hieuUngAI.timerDacTrungNguoi, 0, 60000);
            numMinPARRong.Value = Clamp(hieuUngAI.minPARRong, 0, 10000);
            numMaxPARRong.Value = Clamp(hieuUngAI.maxPARRong, 0, 10000);
            numMinPARCao.Value = Clamp(hieuUngAI.minPARCao, 0, 10000);
            numMaxPARCao.Value = Clamp(hieuUngAI.maxPARCao, 0, 10000);
            lstVung.Items.Clear();
            foreach (var v in hieuUngAI.PARRegions ?? new List<ObjectPolygon>())
                lstVung.Items.Add(new ListItemVung(v.tenPolygon, BoundingBoxTuPolygon(v.regions)));
        }

        public void Luu()
        {
            hieuUngAI.timerDacTrungNguoi = (int)numTimerPar.Value;
            hieuUngAI.minPARRong = (int)numMinPARRong.Value;
            hieuUngAI.maxPARRong = (int)numMaxPARRong.Value;
            hieuUngAI.minPARCao = (int)numMinPARCao.Value;
            hieuUngAI.maxPARCao = (int)numMaxPARCao.Value;
            // PARRegions lấy lại từ ListView: vùng thêm/xóa ở đây phải được ghi,
            // nếu không thì vùng vừa thêm sẽ mất khi đóng form.
            var regions = new List<ObjectPolygon>();
            foreach (ListViewItem it in lstVung.Items)
            {
                var r = ParseBoundingBox(it.SubItems[1].Text);
                if (r != null) regions.Add(new ObjectPolygon { tenPolygon = it.Text, regions = r });
            }
            hieuUngAI.PARRegions = regions;
        }

        /// <summary>Phân tích "x;y;w;h" thành 4 góc của một khung chữ nhật.</summary>
        private static List<Point_xy> ParseBoundingBox(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            string[] p = s.Split(';');
            if (p.Length != 4) return null;
            int x, y, w, h;
            if (!int.TryParse(p[0].Trim(), out x) || !int.TryParse(p[1].Trim(), out y)
                || !int.TryParse(p[2].Trim(), out w) || !int.TryParse(p[3].Trim(), out h)
                || w < 0 || h < 0) return null;
            return new List<Point_xy>
            {
                new Point_xy { x = x, y = y },
                new Point_xy { x = x + w, y = y },
                new Point_xy { x = x + w, y = y + h },
                new Point_xy { x = x, y = y + h }
            };
        }

        private void ThemVung()
        {
            if (string.IsNullOrWhiteSpace(txtTenVung.Text) || string.IsNullOrWhiteSpace(txtBoundingBox.Text)) return;
            string[] p = txtBoundingBox.Text.Split(';');
            if (p.Length != 4) return;
            lstVung.Items.Add(new ListItemVung(txtTenVung.Text.Trim(), txtBoundingBox.Text.Trim()));
            txtTenVung.Text = "";
            txtBoundingBox.Text = "";
        }

        private void XoaVung()
        {
            if (lstVung.SelectedItems.Count > 0) lstVung.SelectedItems[0].Remove();
        }

        private static string BoundingBoxTuPolygon(List<Point_xy> pts)
        {
            if (pts == null || pts.Count == 0) return "";
            int x = pts.Min(q => q.x), y = pts.Min(q => q.y);
            int w = pts.Max(q => q.x) - x, h = pts.Max(q => q.y) - y;
            return x + ";" + y + ";" + w + ";" + h;
        }

        private static decimal Clamp(int v, int min, int max) { return Math.Max(min, Math.Min(max, v)); }

        private class ListItemVung : ListViewItem
        {
            public ListItemVung(string ten, string boundingBox) : base(new[] { ten ?? "", boundingBox ?? "" }) { }
        }
    }
}
