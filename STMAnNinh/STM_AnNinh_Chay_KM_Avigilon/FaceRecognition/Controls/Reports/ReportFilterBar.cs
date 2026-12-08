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
    public partial class ReportFilterBar : UserControl
    {
        public event EventHandler SearchClicked;
        public event EventHandler<ExportFormat> ExportClicked;
        public event EventHandler SourceChanged;

        /// <summary>Bộ chọn thời gian.</summary>
        public TimeRangePicker Time { get { return time; } }

        List<ReportCamera> cameras = new List<ReportCamera>();
        readonly Dictionary<int, string> cameraNames = new Dictionary<int, string>();
        readonly List<KeyValuePair<string, string[]>> vehicleTypes = PlateCodes.VehicleTypeChoices();

        public ReportFilterBar()
        {
            InitializeComponent();
            ApplyLanguage();

            foreach (var v in vehicleTypes) cbxVehicleType.Items.Add(v.Key);
            cbxVehicleType.SelectedIndex = 0;
            cbxPlateColor.Items.Add(ReportText.T("Tất cả", "All"));
            for (int c = 0; c <= 3; c++) cbxPlateColor.Items.Add(PlateCodes.PlateColorName(c));
            cbxPlateColor.SelectedIndex = 0;
            cbxCamera.Items.Add(ReportText.T("Tất cả camera", "All cameras"));
            cbxCamera.SelectedIndex = 0;
            platePanel.Visible = false;
        }

        public ReportFilterBar(IList<ReportSource> sources) : this()
        {
            SetSources(sources);
        }

        /// <summary>Danh sách loại sự kiện chọn được.</summary>
        public void SetSources(IList<ReportSource> sources)
        {
            cbxSource.Items.Clear();
            foreach (var s in sources) cbxSource.Items.Add(s);
            if (cbxSource.Items.Count > 0) cbxSource.SelectedIndex = 0;
            platePanel.Visible = Source != null && Source.Kind == SourceKind.Plate;
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            lblSource.Text = "Event type:";
            lblSort.Text = "Sort:";
            cbxSort.Items[0] = "Newest first";
            cbxSort.Items[1] = "Oldest first";
            lblPlate.Text = "Plate:";
            lblVehicle.Text = "Vehicle:";
            lblPlateColor.Text = "Plate color:";
            btnSearch.Text = "Search";
            btnExcel.Text = "Excel";
            btnPdf.Text = "PDF";
            btnCsv.Text = "CSV";
        }

        void cbxSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            platePanel.Visible = Source != null && Source.Kind == SourceKind.Plate;
            SourceChanged?.Invoke(this, EventArgs.Empty);
        }

        void btnSearch_Click(object sender, EventArgs e) { SearchClicked?.Invoke(this, EventArgs.Empty); }
        void btnExcel_Click(object sender, EventArgs e) { ExportClicked?.Invoke(this, ExportFormat.Excel); }
        void btnPdf_Click(object sender, EventArgs e) { ExportClicked?.Invoke(this, ExportFormat.Pdf); }
        void btnCsv_Click(object sender, EventArgs e) { ExportClicked?.Invoke(this, ExportFormat.Csv); }

        void txtPlate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            SearchClicked?.Invoke(this, EventArgs.Empty);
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
