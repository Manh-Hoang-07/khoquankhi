using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_Shared.Reports;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Controls.Reports
{
    /// <summary>
    /// Thanh lọc chung của báo cáo sự kiện và báo cáo ảnh: thời gian, loại sự kiện, camera,
    /// riêng biển số có thêm biển số / loại xe / màu biển / định dạng biển, khuôn mặt có thêm nhóm; nút Tìm kiếm và Xuất Excel / PDF / CSV.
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
            foreach (var v in PlateCodes.PlateFormatChoices) cbxPlateFormat.Items.Add(PlateCodes.PlateFormatName(v));
            cbxPlateFormat.SelectedIndex = 0;
            cbxGroup.Items.Add(ReportText.T("Tất cả", "All"));
            if (AppState.configs != null)   // null = đang mở trong Designer
                foreach (string g in AppState.configs.dsNhom)
                    if (!string.IsNullOrEmpty(g)) cbxGroup.Items.Add(g);
            cbxGroup.SelectedIndex = 0;
            cbxCamera.Items.Add(ReportText.T("Tất cả camera", "All cameras"));
            cbxCamera.SelectedIndex = 0;
            SetSort(true);
            // nút Tìm kiếm thẳng hàng với các ô (bỏ qua chiều cao nhãn phía trên ô)
            btnSearch.Margin = new Padding(btnSearch.Margin.Left, lblSource.PreferredHeight + lblSource.Margin.Vertical, 0, btnSearch.Margin.Bottom);
            ShowPlateFilters(false);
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
            ShowPlateFilters(Source != null && Source.Kind == SourceKind.Plate);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // không có quyền xuất dữ liệu thì ẩn hẳn (configs null = đang mở trong Designer)
            if (AppState.configs != null && !AccessManager.Can("report.export"))
                btnExport.Visible = false;
        }

        /// <summary>Hàng ô lọc trải hết bề ngang (nút Sắp xếp / Xuất file sát mép phải), hẹp thì tự xuống dòng.</summary>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            LayoutRow();
        }

        /// <summary>Đặt kích thước hàng ô lọc theo bề ngang hiện tại; số dòng đổi thì tính lại chiều cao cả thanh.</summary>
        void LayoutRow()
        {
            if (tblRow == null) return;
            int w = Math.Max(400, ClientSize.Width - Padding.Horizontal);
            int fieldsMax = Math.Max(200, w - flowTools.Width - flowTools.Margin.Horizontal);
            flowFields.MaximumSize = new Size(fieldsMax, 0);
            int h = Math.Max(flowFields.GetPreferredSize(new Size(fieldsMax, 0)).Height, flowTools.Height + flowTools.Margin.Vertical);
            var size = new Size(w, h);
            if (tblRow.Size == size) return;
            tblRow.Size = size;
            if (IsHandleCreated) BeginInvoke(new Action(Relayout));   // sau khi lượt dàn trang hiện tại xong
        }

        void Relayout()
        {
            Invalidate();
            flowRoot.PerformLayout();
            PerformLayout();
            if (Parent != null) Parent.PerformLayout(this, "Bounds");
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            lblSource.Text = "Event type";
            miNewest.Text = "Newest first";
            miOldest.Text = "Oldest first";
            lblPlate.Text = "Plate";
            lblVehicle.Text = "Vehicle";
            lblPlateColor.Text = "Plate color";
            lblPlateFormat.Text = "Plate format";
            lblGroup.Text = "Group";
            chkDeleted.Text = "Temporarily deleted";
            btnSearch.Text = "Search";
            toolTip.SetToolTip(btnExport, "Export data to a file");
            btnExport.Text = "Export";
        }

        /// <summary>Ẩn / hiện các ô lọc riêng theo loại sự kiện (biển số, khuôn mặt).</summary>
        void ShowPlateFilters(bool show)
        {
            fieldPlate.Visible = fieldVehicle.Visible = fieldPlateColor.Visible = fieldPlateFormat.Visible = show;
            fieldGroup.Visible = Source != null && Source.Kind == SourceKind.Face;
            // hiện lại control chưa có handle thì WinForms đẩy nó xuống cuối danh sách: xếp lại đúng thứ tự
            Control[] order = { fieldSource, fieldPlate, fieldCamera, fieldVehicle, fieldPlateColor, fieldPlateFormat, fieldGroup, chkDeleted, btnSearch };
            for (int i = 0; i < order.Length; i++) flowFields.Controls.SetChildIndex(order[i], i);
            LayoutRow();
        }

        /// <summary>Đường kẻ mảnh ở mép dưới, tách thanh lọc khỏi bảng kết quả.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            ReportUi.DrawBottomLine(this, e.Graphics);
        }

        void cbxSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowPlateFilters(Source != null && Source.Kind == SourceKind.Plate);
            SourceChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Hiện ô "Xóa tạm" (xem danh sách bản ghi đã xóa tạm). Báo cáo sự kiện và Báo cáo ảnh bật.</summary>
        [System.ComponentModel.DefaultValue(false)]
        public bool ShowDeletedOption
        {
            get { return showDeletedOption; }
            set { showDeletedOption = chkDeleted.Visible = value; }
        }
        bool showDeletedOption;

        // tích ô là tìm luôn; bản ghi xe lặp lại (tự xóa) không được đánh dấu đúng định dạng nên xem xóa tạm thì lấy mọi định dạng
        void chkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            cbxPlateFormat.SelectedIndex = Array.IndexOf(PlateCodes.PlateFormatChoices, chkDeleted.Checked ? (bool?)null : true);
            SearchClicked?.Invoke(this, EventArgs.Empty);
        }

        void btnSearch_Click(object sender, EventArgs e) { SearchClicked?.Invoke(this, EventArgs.Empty); }
        void miExcel_Click(object sender, EventArgs e) { ExportClicked?.Invoke(this, ExportFormat.Excel); }
        void miPdf_Click(object sender, EventArgs e) { ExportClicked?.Invoke(this, ExportFormat.Pdf); }
        void miCsv_Click(object sender, EventArgs e) { ExportClicked?.Invoke(this, ExportFormat.Csv); }

        void btnSort_Click(object sender, EventArgs e) { menuSort.Show(btnSort, 0, btnSort.Height); }
        void btnExport_Click(object sender, EventArgs e) { menuExport.Show(btnExport, 0, btnExport.Height); }

        /// <summary>Mũi tên xổ xuống (chevron) sát mép phải của nút Sắp xếp / Xuất file.</summary>
        void DropDownButton_Paint(object sender, PaintEventArgs e) { ReportUi.DrawDropDownArrow(sender, e); }
        void miNewest_Click(object sender, EventArgs e) { SetSort(true); }
        void miOldest_Click(object sender, EventArgs e) { SetSort(false); }

        bool newestFirst = true;

        /// <summary>Đổi thứ tự sắp xếp: đánh dấu mục đang chọn, đổi icon, chữ và chú thích của nút.</summary>
        void SetSort(bool newest)
        {
            newestFirst = newest;
            miNewest.Checked = newest;
            miOldest.Checked = !newest;
            btnSort.IconChar = newest ? IconChar.ArrowDownWideShort : IconChar.ArrowUpWideShort;
            btnSort.Text = newest ? ReportText.T("Mới nhất", "Newest") : ReportText.T("Cũ nhất", "Oldest");
            toolTip.SetToolTip(btnSort, ReportText.T("Sắp xếp: ", "Sort: ") + (newest ? miNewest : miOldest).Text);
        }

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
            set { btnSearch.Enabled = btnExport.Enabled = chkDeleted.Enabled = !value; }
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
                AppLog.Add(LogType.Error, LogModule.UI, "Báo cáo: không đọc được danh sách camera", ex);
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
                NewestFirst = newestFirst,
                Deleted = showDeletedOption && chkDeleted.Checked,
            };
            if (Source.Kind == SourceKind.Face && cbxGroup.SelectedIndex > 0)
                f.GroupName = cbxGroup.Text;
            if (Source.Kind == SourceKind.Plate)
            {
                f.PlateText = txtPlate.Text;
                var vt = vehicleTypes[Math.Max(0, cbxVehicleType.SelectedIndex)];
                f.VehicleTypes = vt.Value;
                f.VehicleTypeName = vt.Key;
                f.PlateColor = cbxPlateColor.SelectedIndex > 0 ? cbxPlateColor.SelectedIndex - 1 : (int?)null;
                f.PlateFormatValid = PlateCodes.PlateFormatChoices[Math.Max(0, cbxPlateFormat.SelectedIndex)];
            }
            return f;
        }
    }
}
