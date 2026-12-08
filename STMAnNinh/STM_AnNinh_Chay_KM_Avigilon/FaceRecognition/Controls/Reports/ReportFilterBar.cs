using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Reports.Export;
using STM_AnNinh.Data.Repository;

namespace STM_AnNinh.Controls.Reports
{
    /// <summary>
    /// Thanh lọc chung của báo cáo sự kiện và báo cáo ảnh: thời gian, loại sự kiện, camera,
    /// riêng biển số có thêm biển số / loại xe / màu biển; nút Tìm kiếm và Xuất Excel / PDF / CSV.
    /// </summary>
    public class ReportFilterBar : UserControl
    {
        public event EventHandler SearchClicked;
        public event EventHandler<ExportFormat> ExportClicked;
        public event EventHandler SourceChanged;

        public readonly TimeRangePicker Time = new TimeRangePicker();
        readonly ComboBox cbxSource = ReportUi.Combo(190);
        readonly ComboBox cbxCamera = ReportUi.Combo(200);
        readonly ComboBox cbxSort = ReportUi.Combo(130);
        readonly FlowLayoutPanel platePanel = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        readonly TextBox txtPlate = new TextBox { Width = 120, Margin = new Padding(2, 3, 2, 0), CharacterCasing = CharacterCasing.Upper };
        readonly ComboBox cbxVehicleType = ReportUi.Combo(130);
        readonly ComboBox cbxPlateColor = ReportUi.Combo(90);
        readonly Button btnSearch = ReportUi.PrimaryButton(ReportText.T("Tìm kiếm", "Search"), 100);
        readonly Button btnExcel = ReportUi.Button(ReportText.T("Xuất Excel", "Excel"), 90);
        readonly Button btnPdf = ReportUi.Button(ReportText.T("Xuất PDF", "PDF"), 90);
        readonly Button btnCsv = ReportUi.Button(ReportText.T("Xuất CSV", "CSV"), 90);

        List<ReportCamera> cameras = new List<ReportCamera>();
        readonly Dictionary<int, string> cameraNames = new Dictionary<int, string>();
        readonly List<KeyValuePair<string, string[]>> vehicleTypes = PlateCodes.VehicleTypeChoices();

        public ReportFilterBar(IList<ReportSource> sources)
        {
            Font = ReportUi.NormalFont;
            Dock = DockStyle.Top;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(8, 6, 8, 4);

            var root = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = new System.Drawing.Point(8, 6), FlowDirection = FlowDirection.TopDown, WrapContents = false };
            root.Controls.Add(Time);

            // hàng 1: loại sự kiện, camera, sắp xếp; hàng 2 (chỉ biển số): biển số, loại xe, màu biển
            var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 2, 0, 0) };
            row.Controls.Add(FirstLabel(ReportText.T("Loại sự kiện:", "Event type:")));
            foreach (var s in sources) cbxSource.Items.Add(s);
            row.Controls.Add(cbxSource);

            row.Controls.Add(ReportUi.FieldLabel(ReportText.T("Camera:", "Camera:")));
            row.Controls.Add(cbxCamera);

            row.Controls.Add(ReportUi.FieldLabel(ReportText.T("Sắp xếp:", "Sort:")));
            cbxSort.Items.Add(ReportText.T("Mới nhất trước", "Newest first"));
            cbxSort.Items.Add(ReportText.T("Cũ nhất trước", "Oldest first"));
            cbxSort.SelectedIndex = 0;
            row.Controls.Add(cbxSort);
            root.Controls.Add(row);

            platePanel.Margin = new Padding(0, 4, 0, 0);
            platePanel.Controls.Add(FirstLabel(ReportText.T("Biển số:", "Plate:")));
            platePanel.Controls.Add(txtPlate);
            platePanel.Controls.Add(ReportUi.FieldLabel(ReportText.T("Loại xe:", "Vehicle:")));
            foreach (var v in vehicleTypes) cbxVehicleType.Items.Add(v.Key);
            cbxVehicleType.SelectedIndex = 0;
            platePanel.Controls.Add(cbxVehicleType);
            platePanel.Controls.Add(ReportUi.FieldLabel(ReportText.T("Màu biển:", "Plate color:")));
            cbxPlateColor.Items.Add(ReportText.T("Tất cả", "All"));
            for (int c = 0; c <= 3; c++) cbxPlateColor.Items.Add(PlateCodes.PlateColorName(c));
            cbxPlateColor.SelectedIndex = 0;
            platePanel.Controls.Add(cbxPlateColor);
            root.Controls.Add(platePanel);

            var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 6, 0, 0) };
            buttons.Controls.Add(btnSearch);
            buttons.Controls.Add(btnExcel);
            buttons.Controls.Add(btnPdf);
            buttons.Controls.Add(btnCsv);
            root.Controls.Add(buttons);
            Controls.Add(root);

            cbxCamera.Items.Add(ReportText.T("Tất cả camera", "All cameras"));
            cbxCamera.SelectedIndex = 0;

            cbxSource.SelectedIndexChanged += (s, e) =>
            {
                platePanel.Visible = Source != null && Source.Kind == SourceKind.Plate;
                SourceChanged?.Invoke(this, EventArgs.Empty);
            };
            if (cbxSource.Items.Count > 0) cbxSource.SelectedIndex = 0;
            platePanel.Visible = Source != null && Source.Kind == SourceKind.Plate;

            btnSearch.Click += (s, e) => SearchClicked?.Invoke(this, EventArgs.Empty);
            txtPlate.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SearchClicked?.Invoke(this, EventArgs.Empty); } };
            btnExcel.Click += (s, e) => ExportClicked?.Invoke(this, ExportFormat.Excel);
            btnPdf.Click += (s, e) => ExportClicked?.Invoke(this, ExportFormat.Pdf);
            btnCsv.Click += (s, e) => ExportClicked?.Invoke(this, ExportFormat.Csv);
        }

        /// <summary>Nhãn đầu hàng, cùng độ rộng với nhãn của TimeRangePicker để các ô thẳng cột.</summary>
        static Label FirstLabel(string text)
        {
            var l = ReportUi.FieldLabel(text, 80);
            l.Margin = new Padding(0, 2, 2, 0);
            return l;
        }

        public ReportSource Source { get { return cbxSource.SelectedItem as ReportSource; } }

        public void SelectSource(ReportSource s)
        {
            int i = cbxSource.Items.IndexOf(s);
            if (i >= 0) cbxSource.SelectedIndex = i;
        }

        /// <summary>Khóa / mở các nút khi đang tải.</summary>
        public bool Busy
        {
            set { btnSearch.Enabled = btnExcel.Enabled = btnPdf.Enabled = btnCsv.Enabled = !value; }
        }

        /// <summary>Nạp danh sách camera (mọi máy xử lý) từ CSDL ở luồng nền.</summary>
        public async Task LoadCamerasAsync()
        {
            try
            {
                var list = await Task.Run(() => AppState.configs.Repo.Reports.Cameras());
                cameras = list;
                cameraNames.Clear();
                foreach (var c in list) cameraNames[c.Id] = c.Name;
                cbxCamera.BeginUpdate();
                while (cbxCamera.Items.Count > 1) cbxCamera.Items.RemoveAt(1);
                foreach (var c in list) cbxCamera.Items.Add(c);
                cbxCamera.EndUpdate();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Báo cáo: không đọc được danh sách camera: " + ex);
            }
        }

        public string CameraName(int id)
        {
            string n;
            return cameraNames.TryGetValue(id, out n) ? n : (id > 0 ? "Camera " + id : "");
        }

        /// <summary>Bộ lọc theo lựa chọn hiện tại; null (kèm thông báo) nếu chưa hợp lệ.</summary>
        public ReportFilter BuildFilter()
        {
            if (!Time.IsValid)
            {
                MessageBox.Show(FindForm(), ReportText.T("Thời gian bắt đầu phải trước thời gian kết thúc.", "Start time must be before end time."),
                    StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (Source == null) return null;
            var cam = cbxCamera.SelectedItem as ReportCamera;
            var f = new ReportFilter
            {
                From = Time.From,
                To = Time.To,
                Source = Source,
                CameraId = cam == null ? (int?)null : cam.Id,
                CameraName = cam == null ? null : cam.Name,
                NewestFirst = cbxSort.SelectedIndex != 1,
            };
            if (Source.Kind == SourceKind.Plate)
            {
                f.PlateText = txtPlate.Text;
                var vt = vehicleTypes[Math.Max(0, cbxVehicleType.SelectedIndex)];
                f.VehicleTypes = vt.Value;
                f.VehicleTypeName = vt.Key;
                f.PlateColor = cbxPlateColor.SelectedIndex > 0 ? cbxPlateColor.SelectedIndex - 1 : (int?)null;
            }
            return f;
        }
    }
}
