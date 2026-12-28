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
    /// B�o c�o s? ki?n ngu?i (PAR) tr�n Elasticsearch (index tblpar_yyyy_MM).
    /// L?c theo th?i gian, camera (CameraID), gi?i t�nh, �o tr�n, qu?n/du?i, mu, balo; ph�n trang ph�a server.
    /// M?i control v� style tinh (b? l?c flowRoot/tblRow/flowTools, nh�n/� l?c, lu?i, tblInfo) d?ng trong
    /// frmBCNguoi.designer.cs; constructor ch? c�n ph?n designer kh�ng bi?u di?n du?c:
    /// BindSortButton (d?i nh�n/icon n�t S?p x?p theo combo ?n), LayoutFilter (gi�n tblRow theo chi?u ngang).
    /// </summary>
    public partial class frmBCNguoi : Form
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
        List<IHit<ParLuuES>> trangHienTai = new List<IHit<ParLuuES>>();   // trang dang hi?n th?, d�ng cho panel xem tru?c
        ParLuuES chonHienTai;   // s? ki?n dang ch?n trong panel xem tru?c

        public frmBCNguoi()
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

        void miExportExcel_Click(object sender, EventArgs e) { ExportList(ExportFormat.Excel); }

        void miExportPdf_Click(object sender, EventArgs e) { ExportList(ExportFormat.Pdf); }

        void miExportCsv_Click(object sender, EventArgs e) { ExportList(ExportFormat.Csv); }

        void dataGridView_SelectionChanged(object sender, EventArgs e) { HienChiTiet(); }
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

        void frmBCNguoi_Load(object sender, EventArgs e)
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmBCNguoi_Load", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        // Tên camera theo cấu hình tbl_cameras (giống frmBCBienSo.TenCameraTheoCauHinh): ưu tiên tên đã khai báo,
        // không có thì "Camera {id}", id <= 0 thì dùng camera_name gốc.
        static string TenCameraTheoCauHinh(int camId, string tenGoc)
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

        static string NhapGender(string code)
        {
            switch (code)
            {
                case "male": return ReportText.T("Nam", "Male");
                case "female": return ReportText.T("Nữ", "Female");
                case "unknown": return ReportText.T("Không rõ", "Unknown");
                default: return code ?? "";
            }
        }

        static string NhapTop(string code)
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

        static string NhapBottom(string code)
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
                progressBar1.Visible = picLoading.Visible = true;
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
                        progressBar1.Visible = picLoading.Visible = false;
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
                progressBar1.Visible = picLoading.Visible = true;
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
                if (!IsDisposed) progressBar1.Visible = picLoading.Visible = false;
            }
        }

        void DoiTrang(List<IHit<ParLuuES>> hits)
        {
            trangHienTai = hits ?? new List<IHit<ParLuuES>>();
            dataGridView.Rows.Clear();
            long stt = (long)(currentPage - 1) * pageRows;
            foreach (IHit<ParLuuES> hit in trangHienTai)
            {
                stt++;
                ParLuuES s = hit.Source;
                dataGridView.Rows.Add(
                    stt.ToString(),
                    s.ngaygio.ToString("dd/MM/yyyy HH:mm:ss"),
                    TenCameraTheoCauHinh(s.CameraID, s.camera_name),
                    NhapGender(s.gender),
                    NhapTop(s.top),
                    NhapBottom(s.bottom),
                    NhapCoKhong(s.hat),
                    NhapCoKhong(s.bag),
                    s.detection_score.ToString("0.00"),
                    s.recPerson ?? "");
            }
            if (dataGridView.Rows.Count > 0) dataGridView.CurrentCell = dataGridView.Rows[0].Cells[0];
            HienChiTiet();
        }

        void refreshPagination()
        {
            pager.PageSize = pageRows;
            long total = timKiem != null ? timKiem.Total : 0;
            pager.Set(total, currentPage);
            lblTotal.Text = ReportText.T("Tổng số: ", "Total: ") + total.ToString("#,##0", ReportText.Vi) + ReportText.T(" bản ghi", " records");
            lblTongSo.Text = total > 0
                ? ReportText.T("Tìm thấy ", "Found ") + total.ToString("#,##0", ReportText.Vi) + ReportText.T(" sự kiện người", " person events")
                : "";
        }

        /// <summary>Panel xem trước bên phải (chuẩn frmBCBienSo.hienThongTin): ảnh crop/toàn cảnh + các thuộc tính PAR của dòng đang chọn.</summary>
        void HienChiTiet()
        {
            try
            {
                chonHienTai = null;
                picAnh.Image = null;
                picCrop.Image = null;
                lblTieuDe.Text = lblNgayGio.Text = "—";
                lblCameraVal.Text = lblGenderVal.Text = lblTopVal.Text = lblBottomVal.Text = lblHatVal.Text = lblBagVal.Text = lblScoreVal.Text = "—";
                if (dataGridView.CurrentRow == null) return;
                int idx = dataGridView.CurrentRow.Index;
                if (idx < 0 || idx >= trangHienTai.Count) return;
                ParLuuES s = trangHienTai[idx].Source;
                chonHienTai = s;
                lblTieuDe.Text = TenCameraTheoCauHinh(s.CameraID, s.camera_name);
                lblNgayGio.Text = s.ngaygio.ToString("dd/MM/yyyy  HH:mm:ss");
                lblCameraVal.Text = string.IsNullOrWhiteSpace(lblTieuDe.Text) ? "—" : lblTieuDe.Text;
                lblGenderVal.Text = NhapGender(s.gender);
                lblTopVal.Text = NhapTop(s.top);
                lblBottomVal.Text = NhapBottom(s.bottom);
                lblHatVal.Text = NhapCoKhong(s.hat);
                lblBagVal.Text = NhapCoKhong(s.bag);
                lblScoreVal.Text = s.detection_score.ToString("0.00");
                string anhGoc = string.IsNullOrWhiteSpace(s.fileAnhCrop) ? s.fileAnhGoc : s.fileAnhCrop;
                if (string.IsNullOrWhiteSpace(anhGoc)) return;
                string link = AppState.configs.localReport ? anhGoc : ImageService.ConvertPathImageToNetworkLink(anhGoc, s.IPMayXuLy);
                if (!string.IsNullOrWhiteSpace(link))
                {
                    ImageService.LoadAnh(link, picAnh);
                    ImageService.LoadAnh(link, picCrop);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienChiTiet", ex);
            }
        }

        void btnBatZoom_Click(object sender, EventArgs e)
        {
            if (chonHienTai == null) return;
            string path = string.IsNullOrWhiteSpace(chonHienTai.fileAnhCrop) ? chonHienTai.fileAnhGoc : chonHienTai.fileAnhCrop;
            if (string.IsNullOrWhiteSpace(path)) return;
            string link = AppState.configs.localReport ? path : ImageService.ConvertPathImageToNetworkLink(path, chonHienTai.IPMayXuLy);
            using (var dlg = new XemAnhNguoi(link))
                dlg.ShowDialog(this);
        }

        // Diễn giải nội dung sự kiện cho cột Content khi xuất file (giới tính / áo trên / quần dưới / mũ / balo).
        static string MoTaSuKien(ParLuuES s)
        {
            return string.Join(" / ", new[]
            {
                ReportText.T("Giới tính: ", "Gender: ") + NhapGender(s.gender),
                ReportText.T("Áo trên: ", "Top: ") + NhapTop(s.top),
                ReportText.T("Quần dưới: ", "Bottom: ") + NhapBottom(s.bottom),
                ReportText.T("Mũ: ", "Hat: ") + NhapCoKhong(s.hat),
                ReportText.T("Balo: ", "Bag: ") + NhapCoKhong(s.bag),
            });
        }

        async void ExportList(ExportFormat format)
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
                await ReportExport.SaveEventList(this, format, ReportTemplate.FileName(false, "Nguoi"), total,
                    limit => BuildExportTable(source, limit));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ExportList", ex);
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
            if (search == null) return ReportTemplate.Build(ReportTemplate.Title(false, ReportText.T("Người", "Person")), ReportText.T("Người", "Person"),
                ReportTemplate.Conditions(rangeFrom, rangeTo, ReportText.T("Người", "Person"), cameraFilter),
                new[] { ReportField.Time, ReportField.Camera, ReportField.Confidence, ReportField.Content, ReportField.Image }, rows);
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
                        [ReportField.Content] = MoTaSuKien(s),
                        [ReportField.Image] = image,
                    });
                    if (rows.Count >= max) break;
                }
            }
            string type = ReportText.T("Người", "Person");
            return ReportTemplate.Build(ReportTemplate.Title(false, type), type,
                ReportTemplate.Conditions(rangeFrom, rangeTo, type, cameraFilter),
                new[] { ReportField.Time, ReportField.Camera, ReportField.Confidence, ReportField.Content, ReportField.Image }, rows);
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
            frmBCNguoi_Load(this, EventArgs.Empty);
        }
    }
}