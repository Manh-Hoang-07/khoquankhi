using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Nest;
using STM_KhaiThac_AnNinh.Controls.Reports;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_Shared.Reports;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Person
{
    /// <summary>
    /// B�o c�o ?nh ngu?i (PAR) tr�n Elasticsearch (index tblpar_yyyy_MM).
    /// C�ng c�c l?c v?i frmBCNguoi nhung hi?n th? th�nh ?nh (tile) thay cho lu?i; b?m tile xem ?nh l?n.
    /// M?i control v� style tinh (b? l?c flowRoot/tblRow/flowTools, nh�n/� l?c) d?ng trong
    /// frmBCNguoiAnh.designer.cs; constructor ch? c�n ph?n designer kh�ng bi?u di?n du?c:
    /// BindSortButton (d?i nh�n/icon n�t S?p x?p theo combo ?n), LayoutFilter (gi�n tblRow theo chi?u ngang).
    /// </summary>
    public partial class frmBCNguoiAnh : Form
    {
        // kho?ng th?i gian v� di?u ki?n c?a l?n t�m g?n nh?t (d�ng l?i khi l?t trang / xu?t file)
        DateTime rangeFrom = DateTime.Now;
        DateTime rangeTo = DateTime.Now;
        string cameraFilter = "";   // t�n camera c?a l?n t�m, in ? d?u file xu?t

        // tr?ng th�i ph�n trang
        ParEventSearch timKiem;
        int pageRows = 1000;
        int currentPage = 1;
        int phienTimKiem = 0;   // tang m?i l?n t�m: b? k?t qu? c?a l?n t�m cu

        public frmBCNguoiAnh()
        {
            InitializeComponent();
            KeyPreview = true;
            ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);
            LayoutFilter();
            FillFilterLists();
            lblTotal.SizeChanged += (s, e) => lblTongSo.Left = lblTotal.Right + 12;
        }

        // y ReportFilterBar.LayoutRow c?a Processing: ch? set Size cho tblRow; chi?u cao panelFilter do
        // AutoSize c?a ch�nh n� t�nh theo flowRoot (designer), kh�ng t? set Height trong code.
        void LayoutFilter()
        {
            void LayoutRow()
            {
                int w = panelFilter.ClientSize.Width - panelFilter.Padding.Horizontal;
                if (w < 400) w = 400;
                int fieldsMax = Math.Max(200, w - flowTools.Width - flowTools.Margin.Horizontal);
                flowFilter.MaximumSize = new Size(fieldsMax, 0);
                int h = Math.Max(flowFilter.GetPreferredSize(new Size(fieldsMax, 0)).Height, flowTools.Height + flowTools.Margin.Vertical);
                var size = new Size(w, h);
                if (tblRow.Size == size) return;
                tblRow.Size = size;
                if (panelFilter.IsHandleCreated) panelFilter.BeginInvoke(new Action(() =>
                {
                    flowRoot.PerformLayout();
                    panelFilter.PerformLayout();
                }));
            }
            panelFilter.SizeChanged += (s, e) => LayoutRow();
            LayoutRow();
        }

        void btnExport_Click(object sender, EventArgs e) { menuExport.Show(btnExport, 0, btnExport.Height); }

        void miExportExcel_Click(object sender, EventArgs e) { ExportImages(ExportFormat.Excel); }

        void miExportPdf_Click(object sender, EventArgs e) { ExportImages(ExportFormat.Pdf); }

        void miExportCsv_Click(object sender, EventArgs e) { ExportImages(ExportFormat.Csv); }
        void FillFilterLists()
        {
            cbxCamera.Items.Add(ReportText.T("Tất cả", "All"));
            // mục đầu rỗng = tất cả; các mục sau giữ nhãn tiếng Việt/Anh, giá trị query là mã enum (xem GenderValue...)
            cbxGender.Items.AddRange(new object[] { "", ReportText.T("Nam", "Male"), ReportText.T("Nữ", "Female"), ReportText.T("Không rõ", "Unknown") });
            cbxTop.Items.AddRange(new object[] { "", ReportText.T("Áo tay ngắn", "Short sleeve"), ReportText.T("Áo tay dài", "Long sleeve"), ReportText.T("Áo khoác", "Jacket"), ReportText.T("Không rõ", "Unknown") });
            cbxBottom.Items.AddRange(new object[] { "", ReportText.T("Quần ngắn", "Shorts"), ReportText.T("Quần dài", "Pants"), ReportText.T("Váy", "Skirt"), ReportText.T("Không rõ", "Unknown") });
            cbxHat.Items.AddRange(new object[] { "", ReportText.T("Có", "Yes"), ReportText.T("Không", "No") });
            cbxBag.Items.AddRange(new object[] { "", ReportText.T("Có", "Yes"), ReportText.T("Không", "No") });
            cbxSapXep.Items.AddRange(new object[] { ReportText.T("Mới nhất", "Newest first"), ReportText.T("Cũ nhất", "Oldest first") });
            cbxGender.SelectedIndex = 0;
            cbxTop.SelectedIndex = 0;
            cbxBottom.SelectedIndex = 0;
            cbxHat.SelectedIndex = 0;
            cbxBag.SelectedIndex = 0;
            cbxSapXep.SelectedIndex = 0;
        }

        void frmBCNguoiAnh_Load(object sender, EventArgs e)
        {
            try
            {
                // số dòng mỗi trang theo cấu hình; >= 10.000.000 thì ẩn pager, lấy tối đa 10.000
                pageRows = AppState.configs.soBanGhiPhanTrang;
                if (pageRows >= 10000000)
                {
                    pager.Visible = false;
                    pageRows = 10000;
                }
                pager.PageSize = pageRows;
                lblTotal.Text = ReportText.T("Tổng số: 0 bản ghi", "Total: 0 records");
                lblTongSo.Text = "";
                PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu nếu không có quyền

                // camera theo id (No = id trong tbl_cameras)
                cbxCamera.Items.Clear();
                cbxCamera.Items.Add(ReportText.T("Tất cả", "All"));
                foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                    cbxCamera.Items.Add(cam);
                cbxCamera.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmBCNguoiAnh_Load", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        // Tên camera theo cấu hình tbl_cameras (giống frmBCBienSo.TenCameraTheoCauHinh).
        internal static string TenCameraTheoCauHinh(int camId, string tenGoc)
        {
            try
            {
                foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                    if (cam.No == camId && !string.IsNullOrWhiteSpace(cam.Name)) return cam.Name;
            }
            catch { }
            return camId > 0 ? "Camera " + camId : (string.IsNullOrWhiteSpace(tenGoc) ? "" : tenGoc);
        }

        static string GenderValue(int index)
        {
            switch (index) { case 1: return "male"; case 2: return "female"; case 3: return "unknown"; default: return ""; }
        }

        static string TopValue(int index)
        {
            switch (index) { case 1: return "short_sleeve"; case 2: return "long_sleeve"; case 3: return "jacket"; case 4: return "unknown"; default: return ""; }
        }

        static string BottomValue(int index)
        {
            switch (index) { case 1: return "shorts"; case 2: return "pants"; case 3: return "skirt"; case 4: return "unknown"; default: return ""; }
        }

        static bool? BoolValue(int index) { return index == 1 ? (bool?)true : index == 2 ? (bool?)false : null; }

        internal static string NhapGender(string code)
        {
            switch (code)
            {
                case "male": return ReportText.T("Nam", "Male");
                case "female": return ReportText.T("Nữ", "Female");
                case "unknown": return ReportText.T("Không rõ", "Unknown");
                default: return code ?? "";
            }
        }

        internal static string NhapTop(string code)
        {
            switch (code)
            {
                case "short_sleeve": return ReportText.T("Áo tay ngắn", "Short sleeve");
                case "long_sleeve": return ReportText.T("Áo tay dài", "Long sleeve");
                case "jacket": return ReportText.T("Áo khoác", "Jacket");
                case "unknown": return ReportText.T("Không rõ", "Unknown");
                default: return code ?? "";
            }
        }

        internal static string NhapBottom(string code)
        {
            switch (code)
            {
                case "shorts": return ReportText.T("Quần ngắn", "Shorts");
                case "pants": return ReportText.T("Quần dài", "Pants");
                case "skirt": return ReportText.T("Váy", "Skirt");
                case "unknown": return ReportText.T("Không rõ", "Unknown");
                default: return code ?? "";
            }
        }

        static string NhapCoKhong(bool v) { return v ? ReportText.T("Có", "Yes") : ReportText.T("Không", "No"); }

        /// <summary>Camera đã chọn (index > 0); trả -1 nếu chọn "Tất cả".</summary>
        int CameraIdChon()
        {
            if (cbxCamera.SelectedIndex <= 0) return -1;
            var cam = cbxCamera.SelectedItem as CameraItem;
            return cam != null ? cam.No : -1;
        }

        /// <summary>Câu truy vấn theo điều kiện đang chọn (chụp giá trị lúc gọi, dùng lại cho mọi trang và xuất file).</summary>
        Func<QueryContainerDescriptor<ParLuuES>, QueryContainer> TaoTruyVan()
        {
            DateTime tu = rangeFrom, den = rangeTo;
            int cameraId = CameraIdChon();
            string gender = GenderValue(cbxGender.SelectedIndex);
            string top = TopValue(cbxTop.SelectedIndex);
            string bottom = BottomValue(cbxBottom.SelectedIndex);
            bool? hat = BoolValue(cbxHat.SelectedIndex);
            bool? bag = BoolValue(cbxBag.SelectedIndex);

            return q => q.Bool(b => b.Must(
                mu => mu.DateRange(r => r.Field(f => f.ngaygio).GreaterThanOrEquals(tu).LessThanOrEquals(den).TimeZone("+07:00")),
                mu => cameraId < 0 ? null : mu.Term(t => t.Field(f => f.CameraID).Value(cameraId)),
                mu => string.IsNullOrEmpty(gender) ? null : mu.Term(t => t.Field(f => f.gender).Value(gender)),
                mu => string.IsNullOrEmpty(top) ? null : mu.Term(t => t.Field(f => f.top).Value(top)),
                mu => string.IsNullOrEmpty(bottom) ? null : mu.Term(t => t.Field(f => f.bottom).Value(bottom)),
                mu => !hat.HasValue ? null : mu.Term(t => t.Field(f => f.hat).Value(hat.Value)),
                mu => !bag.HasValue ? null : mu.Term(t => t.Field(f => f.bag).Value(bag.Value))
            ));
        }

        async void btnFind_Click(object sender, EventArgs e)
        {
            if (!time.IsValid)
            {
                MessageBox.Show(this, ReportText.T("Thời gian bắt đầu phải trước thời gian kết thúc.", "Start time must be before end time."), ReportText.T("Báo cáo", "Report"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                rangeFrom = time.From;
                rangeTo = time.To;
                ActivityLog.RecordReportView(this, rangeFrom, rangeTo);

                cameraFilter = cbxCamera.SelectedIndex > 0 ? cbxCamera.Text : "";
                bool descending = cbxSapXep.SelectedIndex <= 0;
                var truyVan = TaoTruyVan();
                int phien = ++phienTimKiem;
                flpDoiChieu.Controls.Clear();
                picLoadingAnh.Visible = progressBar1.Visible = true;
                try
                {
                    var ketQua = await Task.Run(() =>
                    {
                        var search = new ParEventSearch(AppState.configs.clientES, rangeFrom, rangeTo, truyVan, descending);
                        var hits = search.Open(pageRows);
                        return new KeyValuePair<ParEventSearch, List<IHit<ParLuuES>>>(search, hits);
                    });
                    if (phien != phienTimKiem || IsDisposed) return;
                    timKiem = ketQua.Key;
                    currentPage = 1;
                    DoiTrang(ketQua.Value);
                    refreshPagination();
                }
                finally
                {
                    if (phien == phienTimKiem && !IsDisposed)
                        picLoadingAnh.Visible = progressBar1.Visible = false;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnFind_Click", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        async void pager_PageRequested(object sender, int page)
        {
            try
            {
                if (timKiem == null) return;
                int phien = phienTimKiem;
                var search = timKiem;
                long offset = (long)(page - 1) * pageRows;
                picLoadingAnh.Visible = progressBar1.Visible = true;
                var hits = await Task.Run(() => search.GetPage(offset, pageRows));
                if (phien != phienTimKiem || IsDisposed) return;
                currentPage = page;
                DoiTrang(hits);
                refreshPagination();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong pager_PageRequested", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
            finally
            {
                if (!IsDisposed) picLoadingAnh.Visible = progressBar1.Visible = false;
            }
        }

        void DoiTrang(List<IHit<ParLuuES>> hits)
        {
            flpDoiChieu.SuspendLayout();
            flpDoiChieu.Controls.Clear();
            foreach (IHit<ParLuuES> hit in hits)
            {
                var tile = new PersonTile();
                tile.SetData(hit.Source);
                flpDoiChieu.Controls.Add(tile);
            }
            flpDoiChieu.ResumeLayout();
        }

        void refreshPagination()
        {
            pager.PageSize = pageRows;
            long total = timKiem != null ? timKiem.Total : 0;
            pager.Set(total, currentPage);
            lblTotal.Text = ReportText.T("Tổng số: ", "Total: ") + total.ToString("#,##0", ReportText.Vi) + ReportText.T(" bản ghi", " records");
            lblTongSo.Text = total > 0
                ? ReportText.T("Tìm thấy ", "Found ") + total.ToString("#,##0", ReportText.Vi) + ReportText.T(" ảnh người", " person photos")
                : "";
        }

        async void ExportImages(ExportFormat format)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            try
            {
                btnExport.Enabled = false;
                ParEventSearch source = null;
                long total = 0;
                if (phienTimKiem > 0 && rangeFrom <= rangeTo)
                {
                    var truyVan = TaoTruyVan();
                    bool descending = cbxSapXep.SelectedIndex <= 0;
                    DateTime from = rangeFrom, to = rangeTo;
                    await Task.Run(() =>
                    {
                        source = new ParEventSearch(AppState.configs.clientES, from, to, truyVan, descending);
                        source.GetPage(0, 1);   // để lấy tổng số khớp
                        total = source.Total;
                    });
                }
                await ReportExport.SaveEventList(this, format, ReportTemplate.FileName(true, "Nguoi"), total,
                    limit => BuildExportTable(source, limit));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ExportImages", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
            finally
            {
                btnExport.Enabled = true;
            }
        }

        ReportTable BuildExportTable(ParEventSearch search, int? limit)
        {
            // Xuất theo chunk 1000: ParEventSearch không có ReadAll, lặp GetPage tới hết Total (hoặc giới hạn).
            var rows = new List<ReportRow>();
            if (search == null) return ReportTemplate.Build(ReportTemplate.Title(true, ReportText.T("Người", "Person")), ReportText.T("Người", "Person"),
                ReportTemplate.Conditions(rangeFrom, rangeTo, ReportText.T("Người", "Person"), cameraFilter),
                new[] { ReportField.Time, ReportField.Camera, ReportField.Confidence, ReportField.Image }, rows);
            int max = limit ?? int.MaxValue;
            int chunk = 1000;
            for (long offset = 0; rows.Count < max && offset < search.Total; offset += chunk)
            {
                int size = (int)Math.Min(chunk, Math.Min((long)(max - rows.Count), search.Total - offset));
                foreach (IHit<ParLuuES> hit in search.GetPage(offset, size))
                {
                    ParLuuES s = hit.Source;
                    bool local = AppState.configs.localReport;
                    string image = string.IsNullOrWhiteSpace(s.fileAnhCrop)
                        ? (local ? s.fileAnhGoc : ImageService.ConvertPathImageToNetworkLink(s.fileAnhGoc, s.IPMayXuLy))
                        : (local ? s.fileAnhCrop : ImageService.ConvertPathImageToNetworkLink(s.fileAnhCrop, s.IPMayXuLy));
                    rows.Add(new ReportRow
                    {
                        [ReportField.Time] = s.ngaygio,
                        [ReportField.Camera] = TenCameraTheoCauHinh(s.CameraID, s.camera_name),
                        [ReportField.Confidence] = s.detection_score,
                        [ReportField.Image] = image,
                    });
                    if (rows.Count >= max) break;
                }
            }
            string type = ReportText.T("Người", "Person");
            return ReportTemplate.Build(ReportTemplate.Title(true, type), type,
                ReportTemplate.Conditions(rangeFrom, rangeTo, type, cameraFilter),
                new[] { ReportField.Time, ReportField.Camera, ReportField.Confidence, ReportField.Image }, rows);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((msg.Msg == 0x100 || msg.Msg == 0x104) && keyData == Keys.Enter)
            {
                btnFind_Click(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            frmBCNguoiAnh_Load(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Một ô ảnh người trong flpDoiChieu, theo mẫu panelBienSo: ảnh trên nền xám (125x97),
    /// dưới là dòng tiêu đề (giới tính + trang phục) và dòng thông tin (camera + giờ).
    /// Nhấp đúp mở XemAnhNguoi để xem ảnh lớn.
    /// </summary>
    public class PersonTile : UserControl
    {
        readonly Panel panel2;
        readonly PictureBox pic;
        readonly Label labelTitle;
        readonly Label labelThongTin;
        ParLuuES source;

        public PersonTile()
        {
            Size = new Size(125, 150);
            MinimumSize = new Size(80, 100);
            Margin = new Padding(6);
            BackColor = Color.Gray;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;

            panel2 = new Panel { Dock = DockStyle.Fill, BackColor = Color.Gray };
            pic = new PictureBox { Dock = DockStyle.Fill, BackColor = Color.Gray, SizeMode = PictureBoxSizeMode.StretchImage, TabStop = false };
            panel2.Controls.Add(pic);
            labelTitle = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Bottom,
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                ForeColor = Color.Yellow,
                MaximumSize = new Size(125, 0),
                MinimumSize = new Size(125, 0),
                Padding = new Padding(0, 4, 0, 1),
                Text = "...",
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false,
            };
            labelThongTin = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Bottom,
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = Color.Yellow,
                MaximumSize = new Size(125, 0),
                MinimumSize = new Size(125, 0),
                Padding = new Padding(0, 0, 0, 4),
                Text = "...",
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false,
            };
            Controls.Add(panel2);
            Controls.Add(labelTitle);
            Controls.Add(labelThongTin);
            DoubleClick += (s, e) => OpenLarge();
            pic.DoubleClick += (s, e) => OpenLarge();
            labelTitle.DoubleClick += (s, e) => OpenLarge();
            labelThongTin.DoubleClick += (s, e) => OpenLarge();
        }

        /// <summary>Gán dữ liệu sự kiện: nạp ảnh qua ImageService.LoadAnh (localReport dùng đường dẫn trực tiếp,
        /// ngược lại chuyển sang link mạng). Ảnh crop rỗng thì dùng ảnh gốc.</summary>
        public void SetData(ParLuuES s)
        {
            source = s;
            if (s == null) return;
            string path = !string.IsNullOrWhiteSpace(s.fileAnhCrop) ? s.fileAnhCrop : s.fileAnhGoc;
            string url = string.IsNullOrWhiteSpace(path) ? "" :
                AppState.configs.localReport ? path : ImageService.ConvertPathImageToNetworkLink(path, s.IPMayXuLy);
            if (!string.IsNullOrWhiteSpace(url)) ImageService.LoadAnh(url, pic);
            labelTitle.Text = frmBCNguoiAnh.NhapGender(s.gender) + " / " + frmBCNguoiAnh.NhapTop(s.top) + " / " + frmBCNguoiAnh.NhapBottom(s.bottom);
            labelThongTin.Text = frmBCNguoiAnh.TenCameraTheoCauHinh(s.CameraID, s.camera_name) + "\n" + s.ngaygio.ToString("HH:mm:ss");
        }

        void OpenLarge()
        {
            if (source == null) return;
            string path = !string.IsNullOrWhiteSpace(source.fileAnhCrop) ? source.fileAnhCrop : source.fileAnhGoc;
            if (string.IsNullOrWhiteSpace(path)) return;
            string url = AppState.configs.localReport ? path : ImageService.ConvertPathImageToNetworkLink(path, source.IPMayXuLy);
            using (var dlg = new XemAnhNguoi(url)) dlg.ShowDialog();
        }
    }

    /// <summary>Form xem ảnh lớn của một sự kiện người: ZoomPictureBox (lăn chuột phóng to / kéo di chuyển,
    /// như frmBCBienSo), nạp ảnh qua ImageService.LoadAnh. Nhận sẵn link ảnh đã tính.</summary>
    public class XemAnhNguoi : Form
    {
        readonly string url;

        public XemAnhNguoi(string url)
        {
            this.url = url;
            Text = ReportText.T("Xem ảnh người", "View person photo");
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            Size = new Size(900, 700);
            MinimumSize = new Size(480, 360);
            var pic = new ZoomPictureBox { Dock = DockStyle.Fill, TabStop = false };
            Controls.Add(pic);
            Load += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(url)) ImageService.LoadAnh(url, pic);
            };
        }
    }
}