using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Controls.Reports;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Reports.Export;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Forms.Records;
using STM_AnNinh.Forms.Vehicles;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Forms.Reports
{
    /// <summary>
    /// Báo cáo sự kiện: danh sách sự kiện biển số / cảnh báo AI / khuôn mặt theo bộ lọc, có phân trang,
    /// xem ảnh và thông tin ở khung bên phải, đăng ký biển số, xuất Excel / PDF / CSV toàn bộ kết quả.
    /// </summary>
    public class EventReportForm : Form
    {
        const int PageSize = 100;
        const int ExcelMaxRows = 1000000;

        readonly ReportFilterBar filter;
        readonly ReportPager pager = new ReportPager(PageSize);
        readonly DataGridView grid = new DataGridView();
        readonly SplitContainer split = new SplitContainer();
        readonly PictureBox picMain = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(40, 40, 40) };
        readonly PictureBox picPlate = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
        readonly Label lblInfo = new Label { Dock = DockStyle.Fill, Padding = new Padding(4), Font = ReportUi.NormalFont };
        readonly TableLayoutPanel preview = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        readonly Button btnView = ReportUi.Button(ReportText.T("Xem ảnh lớn", "View image"));
        readonly Button btnDetail = ReportUi.Button(ReportText.T("Xem chi tiết", "Details"));
        readonly Button btnRegBlack = ReportUi.Button(ReportText.T("Đăng ký biển số cảnh báo", "Register alert plate"));
        readonly ContextMenuStrip menu = new ContextMenuStrip();

        EventQuery query;
        List<EventItem> current = new List<EventItem>();
        SourceKind? gridKind;
        List<EventColumn> gridColumns;
        int session;
        int previewSession;

        public EventReportForm(ReportSource initial = null)
        {
            ReportUi.StyleForm(this, ReportText.T("BÁO CÁO SỰ KIỆN", "EVENT REPORT"));
            filter = new ReportFilterBar(ReportSource.ForEventReports());
            if (initial != null) filter.SelectSource(initial);

            ReportUi.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.ContextMenuStrip = menu;

            // khung xem trước
            preview.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
            preview.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            preview.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
            preview.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            preview.Controls.Add(picMain, 0, 0);
            preview.Controls.Add(picPlate, 0, 1);
            preview.Controls.Add(lblInfo, 0, 2);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 4, 0, 4) };
            actions.Controls.AddRange(new Control[] { btnView, btnDetail, btnRegBlack });
            preview.Controls.Add(actions, 0, 3);

            split.Dock = DockStyle.Fill;
            split.Panel1.Controls.Add(grid);
            split.Panel2.Controls.Add(preview);
            split.Panel2.Padding = new Padding(4, 0, 0, 0);
            split.FixedPanel = FixedPanel.Panel2;

            Controls.Add(split);
            Controls.Add(pager);
            Controls.Add(filter);
            Controls.Add(ReportUi.TitleBar(Text));

            filter.SearchClicked += (s, e) => Search();
            filter.ExportClicked += (s, f) => Export(f);
            filter.SourceChanged += (s, e) => UpdatePreviewButtons(null);
            pager.PageRequested += (s, p) => LoadPage(p);
            grid.SelectionChanged += (s, e) => ShowPreview(Selected);
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenDetail(Selected); };
            btnView.Click += (s, e) => ViewImages(Selected);
            btnDetail.Click += (s, e) => OpenDetail(Selected);
            btnRegBlack.Click += (s, e) => RegisterPlate(Selected, true);
            menu.Opening += (s, e) => BuildMenu(e);
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.F5) Search(); };

            UpdatePreviewButtons(null);
            pager.Status = ReportText.T("Chọn điều kiện rồi bấm Tìm kiếm.", "Choose the conditions and press Search.");
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            split.SplitterDistance = Math.Max(300, split.Width - 420);
            await filter.LoadCamerasAsync();
        }

        EventItem Selected
        {
            get { return grid.CurrentRow == null ? null : grid.CurrentRow.Tag as EventItem; }
        }

        #region Tìm kiếm, phân trang

        async void Search()
        {
            ReportFilter f = filter.BuildFilter();
            if (f == null) return;
            int my = ++session;
            SetBusy(true, ReportText.T("Đang tìm...", "Searching..."));
            try
            {
                var result = await Task.Run(() =>
                {
                    var q = EventQuery.Create(f, filter.CameraName);
                    return Tuple.Create(q, q.Open(PageSize));
                });
                if (my != session) return;
                query = result.Item1;
                ShowItems(result.Item2, 1);
            }
            catch (Exception ex)
            {
                if (my == session) ShowError(ex);
            }
            finally
            {
                if (my == session) SetBusy(false, null);
            }
        }

        async void LoadPage(int page)
        {
            if (query == null) return;
            int my = ++session;
            var q = query;
            SetBusy(true, ReportText.T("Đang tải trang ", "Loading page ") + page + "...");
            try
            {
                var items = await Task.Run(() => q.GetPage((long)(page - 1) * PageSize, PageSize));
                if (my != session) return;
                ShowItems(items, page);
            }
            catch (Exception ex)
            {
                if (my == session) ShowError(ex);
            }
            finally
            {
                if (my == session) SetBusy(false, null);
            }
        }

        void ShowItems(List<EventItem> items, int page)
        {
            current = items;
            EnsureColumns(query.Filter.Source.Kind);
            grid.SuspendLayout();
            grid.Rows.Clear();
            int stt = (page - 1) * PageSize;
            foreach (var e in items)
            {
                var values = new object[gridColumns.Count + 1];
                values[0] = ++stt;
                for (int c = 0; c < gridColumns.Count; c++)
                {
                    object v = gridColumns[c].Value(e);
                    values[c + 1] = v is DateTime ? ((DateTime)v).ToString("dd/MM/yyyy HH:mm:ss") : v;
                }
                int i = grid.Rows.Add(values);
                grid.Rows[i].Tag = e;
            }
            grid.ResumeLayout();
            pager.Set(query.Total, page);
            if (items.Count == 0) ShowPreview(null);
        }

        void EnsureColumns(SourceKind kind)
        {
            if (gridKind == kind) return;
            gridKind = kind;
            gridColumns = EventColumn.For(kind);
            grid.Columns.Clear();
            var stt = new DataGridViewTextBoxColumn { HeaderText = ReportText.T("STT", "No."), FillWeight = 40, SortMode = DataGridViewColumnSortMode.NotSortable };
            stt.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns.Add(stt);
            foreach (var c in gridColumns)
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = c.Header, FillWeight = c.Width * 100, SortMode = DataGridViewColumnSortMode.NotSortable });
        }

        void SetBusy(bool busy, string status)
        {
            filter.Busy = busy;
            pager.NavigationEnabled = !busy;
            UseWaitCursor = busy;
            if (busy) pager.Status = status;
            else if (query != null)
                pager.Status = ReportText.T("Tìm thấy ", "Found ") + query.Total.ToString("#,##0", ReportText.Vi)
                             + ReportText.T(" sự kiện", " events") + " — " + query.Filter.Source.Name + ", " + new DateRange(query.Filter.From, query.Filter.To);
        }

        void ShowError(Exception ex)
        {
            Configuration.logger.Error("Báo cáo sự kiện: " + ex);
            pager.Status = ReportText.T("Lỗi: ", "Error: ") + ex.Message;
            MessageBox.Show(this, ReportText.T("Không lấy được dữ liệu báo cáo:\n", "Could not load the report data:\n") + ex.Message,
                StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion

        #region Xem trước, chi tiết, đăng ký

        async void ShowPreview(EventItem e)
        {
            int my = ++previewSession;
            UpdatePreviewButtons(e);
            SetImage(picMain, null);
            SetImage(picPlate, null);
            if (e == null)
            {
                lblInfo.Text = "";
                return;
            }
            lblInfo.Text = Describe(e);
            string main = e.BestImage(), plate = e.Kind == SourceKind.Plate ? e.Locate(e.PlateImagePath) : null;
            var images = await Task.Run(() => Tuple.Create(ReportImages.LoadThumbnail(main, 1024, 768), plate == null ? null : ReportImages.LoadThumbnail(plate, 400, 120)));
            if (my != previewSession || IsDisposed)
            {
                images.Item1?.Dispose();
                images.Item2?.Dispose();
                return;
            }
            SetImage(picMain, images.Item1 ?? (string.IsNullOrEmpty(main) ? null : ReportImages.Placeholder(400, 200, ReportText.T("Không tìm thấy file ảnh\n(ảnh nằm trên máy khác?)", "Image file not found\n(stored on another machine?)"))));
            SetImage(picPlate, images.Item2);
        }

        static void SetImage(PictureBox p, Image img)
        {
            var old = p.Image;
            p.Image = img;
            old?.Dispose();
        }

        static string Describe(EventItem e)
        {
            var sb = new StringBuilder();
            sb.AppendLine(ReportText.T("Thời gian: ", "Time: ") + e.Time.ToString("dd/MM/yyyy HH:mm:ss"));
            sb.AppendLine(ReportText.T("Camera: ", "Camera: ") + e.CameraName);
            if (e.Kind == SourceKind.Plate)
            {
                sb.AppendLine(ReportText.T("Biển số: ", "Plate: ") + e.Plate);
                sb.AppendLine(ReportText.T("Loại xe: ", "Vehicle: ") + e.VehicleType + "   " + ReportText.T("Màu xe: ", "Color: ") + e.VehicleColor);
                sb.AppendLine(ReportText.T("Màu biển: ", "Plate color: ") + e.PlateColor);
                if (e.Content != "") sb.AppendLine(ReportText.T("Đối tượng: ", "Owner: ") + e.Content);
            }
            else
            {
                sb.AppendLine(ReportText.T("Loại: ", "Type: ") + e.TypeName + (e.Content != "" ? " - " + e.Content : ""));
            }
            if (e.Status != "") sb.AppendLine(ReportText.T("Trạng thái: ", "Status: ") + e.Status);
            if (e.Note != "") sb.AppendLine(ReportText.T("Ghi chú: ", "Note: ") + e.Note);
            return sb.ToString();
        }

        void UpdatePreviewButtons(EventItem e)
        {
            bool plate = e != null ? e.Kind == SourceKind.Plate : (filter.Source != null && filter.Source.Kind == SourceKind.Plate);
            preview.RowStyles[1].Height = plate ? 80 : 0;
            btnView.Enabled = e != null;
            btnDetail.Visible = true;
            btnDetail.Enabled = e != null;
            btnRegBlack.Visible = plate;
            btnRegBlack.Enabled = e != null;
        }

        void BuildMenu(System.ComponentModel.CancelEventArgs args)
        {
            menu.Items.Clear();
            var e = Selected;
            if (e == null) { args.Cancel = true; return; }
            menu.Items.Add(ReportText.T("Xem ảnh lớn", "View image"), null, (s, a) => ViewImages(e));
            menu.Items.Add(ReportText.T("Xem chi tiết", "Details"), null, (s, a) => OpenDetail(e));
            if (e.Kind == SourceKind.Plate)
            {
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(ReportText.T("Đăng ký biển số cảnh báo...", "Register alert plate..."), null, (s, a) => RegisterPlate(e, true));
                menu.Items.Add(ReportText.T("Sao chép biển số", "Copy plate"), null, (s, a) => { if (e.Plate != "") Clipboard.SetText(e.Plate); });
            }
        }

        void ViewImages(EventItem e)
        {
            if (e == null) return;
            using (var f = new ImageViewerForm(e.TypeName + " - " + e.Time.ToString("dd/MM/yyyy HH:mm:ss") + " - " + e.CameraName, ImageViewerForm.ImagesOf(e)))
                f.ShowDialog(this);
        }

        /// <summary>Cảnh báo AI / khuôn mặt: mở form chi tiết có sẵn (xem, xử lý cảnh báo); biển số: xem ảnh lớn.</summary>
        void OpenDetail(EventItem e)
        {
            if (e == null) return;
            if (e.Kind == SourceKind.Plate)
            {
                try { OpenPlateDetail(this, e); }
                catch (Exception ex) { ShowError(ex); }
                return;
            }
            try
            {
                using (var f = new ThongTinChiTietCanhBao
                {
                    IDEvent = e.Id,
                    tblTenBang = e.Kind == SourceKind.Face ? EventTables.Face : EventTables.Events,
                    loaiBaoCao = DetailFormType(e),
                    dtEvent = e.Time,
                    fileAnhAI = e.ImagePath
                })
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>Mở form chi tiết biển số có sẵn (ThongTinBienSo) cho một sự kiện biển số của báo cáo.</summary>
        internal static void OpenPlateDetail(IWin32Window owner, EventItem e)
        {
            var d = e.PlateDoc;
            if (d == null) return;
            string ip = e.ProcessingIp;
            var kq = new KetQuaObjectAI
            {
                idElasticBienSo = e.EsId ?? "",
                IndexCam = d.CamID,
                TenCam = e.CameraName,
                MaSoDiemGS = d.MaSoDiemGS,
                KinhDo = d.KinhDo.ToString(),
                ViDo = d.ViDo.ToString(),
                IpMayXuLy = ip,
                BienSo = d.PlateNumber ?? "",
                EventDateTime = e.Time,
                IsDoiChieuOK = d.IsDoiChieuThanhCong,
                IsDungDinhDangBS = d.IsDungDinhDangBS,
                LoaiBaoCao = "bien_so",
                TenDoiTuong = string.IsNullOrEmpty(d.HoTenDoiTuong) ? d.PlateNumber : d.HoTenDoiTuong,
                LoaiXeByAI = d.VehicleTypeByAI,
                LoaiXe = d.VehicleType,
                MauXe = d.MauXe,
                MauBien = d.MauBien,
                IdDoiTuong = d.IDDoiTuong,
                DonViTruyTim = d.DonVi,
                GhiChuBienSoDen = d.GhiChuDoiTuong,
                PathImageAIObj = ReportImages.ToLocalFile(d.PathImageBienSo, ip),
                PathImagePhuongTien = ReportImages.ToLocalFile(d.PathImagePhuongTien, ip),
                PathImageToanCanh = ReportImages.ToLocalFile(d.PathImageToanCanh, ip),
                PathImageToanCanh2 = ReportImages.ToLocalFile(d.PathImageToanCanh2, ip),
                PathImageToanCanhVeHinh = ReportImages.ToLocalFile(!string.IsNullOrEmpty(d.PathImageToanCanhVeHinh) ? d.PathImageToanCanhVeHinh : d.PathImageToanCanh, ip),
                RecPhuongTien = ParseRect(d.RecPhuongTien),
                RecBienSo = ParseRect(d.RecBienSo),
            };
            using (var f = new ThongTinBienSo())
            {
                f.ObjectBS = kq;
                f.ShowDialog(owner);
            }
        }

        static System.Drawing.Rectangle ParseRect(string s)
        {
            var r = new System.Drawing.Rectangle();
            if (string.IsNullOrEmpty(s) || !s.Contains(";")) return r;
            string[] p = s.Split(';');
            if (p.Length < 4) return r;
            int x, y, w, h;
            int.TryParse(p[0], out x); int.TryParse(p[1], out y); int.TryParse(p[2], out w); int.TryParse(p[3], out h);
            return new System.Drawing.Rectangle(x, y, w, h);
        }

        /// <summary>Mã loaiBaoCao của ThongTinChiTietCanhBao (0 khuôn mặt, 2 đánh nhau, 3 vùng cấm, 4 đám đông, 5 vũ khí, 6 ngã, 7 khói cháy, 8 che camera).</summary>
        static int DetailFormType(EventItem e)
        {
            if (e.Kind == SourceKind.Face) return 0;
            switch (e.AiType)
            {
                case EventTypes.Fight: return 2;
                case EventTypes.RestrictedArea: return 3;
                case EventTypes.Crowd: return 4;
                case EventTypes.Weapon: return 5;
                case EventTypes.Fall: return 6;
                case EventTypes.FireSmoke: return 7;
                case EventTypes.CameraTamper: return 8;
                default: return 0;
            }
        }

        void RegisterPlate(EventItem e, bool blackList)
        {
            if (e == null || e.Kind != SourceKind.Plate) return;
            VehicleRegistration.Register(this, e.Plate, e.VehicleType, e.VehicleColor, blackList);
        }

        #endregion

        #region Xuất file

        async void Export(ExportFormat format)
        {
            ReportFilter f = filter.BuildFilter();
            if (f == null) return;
            string path = ReportExport.AskPath(this, format, ReportText.T("BaoCaoSuKien_", "EventReport_") + f.Source.Key);
            if (path == null) return;

            int my = ++session;
            SetBusy(true, ReportText.T("Đang đếm dữ liệu...", "Counting..."));
            try
            {
                var q = await Task.Run(() => { var x = EventQuery.Create(f, filter.CameraName); x.Open(1); return x; });
                int limit = format == ExportFormat.Pdf ? ReportExport.PdfMaxRows : ExcelMaxRows;
                if (q.Total == 0)
                {
                    MessageBox.Show(this, ReportText.T("Không có dữ liệu để xuất.", "There is no data to export."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string footer = null;
                if (q.Total > limit)
                {
                    string msg = string.Format(ReportText.T("Có {0:#,##0} sự kiện, file {1} chỉ xuất {2:#,##0} sự kiện đầu.\nTiếp tục?",
                                                            "There are {0:#,##0} events; the {1} file will contain only the first {2:#,##0}.\nContinue?"),
                                               q.Total, format == ExportFormat.Pdf ? "PDF" : "Excel", limit);
                    if (MessageBox.Show(this, msg, StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    footer = string.Format(ReportText.T("Chỉ gồm {0:#,##0} / {1:#,##0} sự kiện đầu tiên.", "Only the first {0:#,##0} of {1:#,##0} events."), limit, q.Total);
                }

                var progress = new Progress<string>(s => pager.Status = s);
                IProgress<string> report = progress;
                await Task.Run(() =>
                {
                    var items = new List<EventItem>();
                    foreach (var batch in q.ReadAll(2000))
                    {
                        items.AddRange(batch.Take(limit - items.Count));
                        report.Report(ReportText.T("Đang đọc dữ liệu: ", "Reading: ") + items.Count.ToString("#,##0") + " / " + Math.Min(q.Total, limit).ToString("#,##0"));
                        if (items.Count >= limit) break;
                    }
                    var table = EventColumn.ToTable(ReportText.T("BÁO CÁO SỰ KIỆN", "EVENT REPORT"), f, items, false, footer);
                    report.Report(ReportText.T("Đang ghi file...", "Writing file..."));
                    ReportExport.Save(new[] { table }, format, path,
                        (i, n) => report.Report(ReportText.T("Đang ghi file: ", "Writing: ") + i.ToString("#,##0") + " / " + n.ToString("#,##0")));
                });
                if (my == session) SetBusy(false, null);
                ReportExport.AskOpen(this, path);
            }
            catch (Exception ex)
            {
                if (my == session) ShowError(ex);
            }
            finally
            {
                if (my == session) SetBusy(false, null);
            }
        }

        #endregion

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            session++;
            previewSession++;
            SetImage(picMain, null);
            SetImage(picPlate, null);
            base.OnFormClosed(e);
        }
    }
}
