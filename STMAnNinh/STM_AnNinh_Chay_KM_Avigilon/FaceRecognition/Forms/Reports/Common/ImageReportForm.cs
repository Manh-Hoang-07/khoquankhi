using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Controls.Reports;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_Shared.Reports;
using STM_AnNinh.Forms.Vehicles;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Reports.Common
{
    /// <summary>
    /// Báo cáo ảnh: kết quả tìm theo bộ lọc hiển thị dạng lưới ảnh nhỏ, có phân trang; bấm đúp để xem chi tiết
    /// (cùng form với Báo cáo sự kiện); chuột phải để xem ảnh lớn, đăng ký biển số; xuất Excel / PDF có ảnh (giới hạn số ảnh) hoặc CSV.
    /// </summary>
    public partial class ImageReportForm : Form
    {
        const int DefaultPageSize = 48;
        const int MaxPageSize = 200;   // mỗi ảnh là một control riêng: trang quá lớn sẽ treo giao diện và hết handle của Windows

        int pageSize = DefaultPageSize;   // số ảnh mỗi trang của lần tìm đang hiển thị
        EventQuery query;
        int session;
        int currentPage = 1;

        public ImageReportForm() : this(null)
        {
        }

        public ImageReportForm(ReportSource initial)
        {
            InitializeComponent();
            if (ReportText.En) Text = "IMAGE REPORT";
            filter.SetSources(ReportSource.ForEventReports());
            if (initial != null) filter.SelectSource(initial);
            pager.Status = ReportText.T("Chọn điều kiện rồi bấm Tìm kiếm. Bấm đúp vào ảnh để xem chi tiết.", "Choose the conditions and press Search. Double-click an image for details.");
        }

        void filter_SearchClicked(object sender, EventArgs e) { Search(); }
        void filter_ExportClicked(object sender, ExportFormat f) { Export(f); }
        void pager_PageRequested(object sender, int p) { LoadPage(p); }
        void tiles_ItemActivated(object sender, EventItem e) { OpenDetail(e); }
        void menu_Opening(object sender, System.ComponentModel.CancelEventArgs e) { BuildMenu(e); }

        void ImageReportForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.F5) Search();
            else if (e.KeyData == (Keys.Control | Keys.Delete) && tiles.ContainsFocus)
            {
                // phím tắt ẩn: xóa tạm ảnh đang chọn
                e.Handled = e.SuppressKeyPress = true;
                if (query != null && !query.Filter.Deleted) SetDeleted(tiles.Selected, true);
            }
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await filter.LoadCamerasAsync();
        }

        async void Search()
        {
            ReportFilter f = filter.BuildFilter();
            if (f == null) return;
            int my = ++session;
            SetBusy(true, ReportText.T("Đang tìm...", "Searching..."));
            int size = ConfiguredPageSize();
            try
            {
                var result = await Task.Run(() =>
                {
                    var q = EventQuery.Create(f, filter.CameraName);
                    return Tuple.Create(q, q.Open(size));
                });
                if (my != session) return;
                query = result.Item1;
                pageSize = size;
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
            int size = pageSize;
            SetBusy(true, ReportText.T("Đang tải trang ", "Loading page ") + page + "...");
            try
            {
                var items = await Task.Run(() => q.GetPage((long)(page - 1) * size, size));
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
            currentPage = page;
            tiles.SetItems(items);
            pager.PageSize = pageSize;
            pager.Set(query.Total, page);
        }

        /// <summary>"Giới hạn số bản ghi phân trang" trong Tùy chọn (dùng chung với Báo cáo sự kiện), tối đa MaxPageSize ảnh.</summary>
        static int ConfiguredPageSize()
        {
            int size = AppState.configs.soBanGhiPhanTrang;
            return size <= 0 ? DefaultPageSize : Math.Min(size, MaxPageSize);
        }

        void SetBusy(bool busy, string status)
        {
            filter.Busy = busy;
            pager.NavigationEnabled = !busy;
            UseWaitCursor = busy;
            if (busy) pager.Status = status;
            else if (query != null)
                pager.Status = ReportText.T("Tìm thấy ", "Found ") + query.Total.ToString("#,##0", ReportText.Vi)
                             + ReportText.T(" ảnh sự kiện", " event images") + (query.Filter.Deleted ? ReportText.T(" đã xóa tạm", " temporarily deleted") : "") + " — " + query.Filter.Source.Name + ", " + new DateRange(query.Filter.From, query.Filter.To);
        }

        void ShowError(Exception ex)
        {
            AppLog.Add(LogType.Error, LogModule.UI, "Báo cáo ảnh", ex);
            pager.Status = ReportText.T("Lỗi: ", "Error: ") + UserError.Text(ex);
            MessageBox.Show(this, ReportText.T("Không lấy được dữ liệu báo cáo:\n", "Could not load the report data:\n") + UserError.Text(ex),
                StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        void BuildMenu(System.ComponentModel.CancelEventArgs args)
        {
            menu.Items.Clear();
            var e = tiles.Selected;
            if (e == null) { args.Cancel = true; return; }
            menu.Items.Add(ReportText.T("Xem ảnh lớn", "View image"), null, (s, a) => ViewImages(e));
            menu.Items.Add(ReportText.T("Xem chi tiết", "Details"), null, (s, a) => OpenDetail(e));
            if (query != null && query.Filter.Deleted)
                menu.Items.Add(new ToolStripMenuItem(ReportText.T("Khôi phục", "Restore"), null, (s, a) => SetDeleted(e, false)) { Name = "miRestore" });
            EventReportForm.AddReviewItems(menu, this, e, () => pager.Status = ReportText.T("Đã lưu: ", "Saved: ") + e.Status + (e.Note != "" ? " — " + e.Note : ""));
            if (e.Kind == SourceKind.Plate)
            {
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(ReportText.T("Đăng ký biển số cảnh báo...", "Register alert plate..."), null,
                    (s, a) => VehicleRegistration.Register(this, e.Plate, e.VehicleType, e.VehicleColor, true));
                menu.Items.Add(ReportText.T("Sao chép biển số", "Copy plate"), null, (s, a) => { if (e.Plate != "") Clipboard.SetText(e.Plate); });
            }
        }

        void ViewImages(EventItem e)
        {
            if (e == null) return;
            using (var f = new ImageViewerForm(e.TypeName + " - " + e.Time.ToString("dd/MM/yyyy HH:mm:ss") + " - " + e.CameraName, ImageViewerForm.ImagesOf(e)))
                f.ShowDialog(this);
        }

        void OpenDetail(EventItem e)
        {
            try { EventReportForm.ShowDetail(this, e); }
            catch (Exception ex) { ShowError(ex); }
        }

        /// <summary>Xóa tạm (deleted = true) hoặc khôi phục một sự kiện rồi tải lại trang đang xem.</summary>
        async void SetDeleted(EventItem e, bool deleted)
        {
            if (e == null || query == null || UseWaitCursor || !EventReportForm.ConfirmDeleted(this, e, deleted)) return;

            var f = query.Filter;
            int page = currentPage, size = pageSize;
            int my = ++session;
            SetBusy(true, deleted ? ReportText.T("Đang xóa tạm...", "Deleting...") : ReportText.T("Đang khôi phục...", "Restoring..."));
            try
            {
                await Task.Run(() => EventReportForm.SaveDeleted(e, deleted));
                var result = await Task.Run(() => EventQuery.Reload(f, filter.CameraName, page, size));
                if (my != session) return;
                query = result.Item1;
                ShowItems(result.Item2, result.Item3);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Báo cáo ảnh: xóa tạm / khôi phục", ex);
                if (my == session) MessageBox.Show(this, UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (my == session) SetBusy(false, null);
            }
        }

        async void Export(ExportFormat format)
        {
            ReportFilter f = filter.BuildFilter();
            if (f == null) return;
            string path = ReportExport.AskPath(this, format, ReportTemplate.FileName(true, f.Source.Key));
            if (path == null) return;

            int my = ++session;
            SetBusy(true, ReportText.T("Đang đếm dữ liệu...", "Counting..."));
            try
            {
                var q = await Task.Run(() => { var x = EventQuery.Create(f, filter.CameraName); x.Open(1); return x; });
                if (q.Total == 0)
                {
                    MessageBox.Show(this, ReportText.T("Không có dữ liệu để xuất.", "There is no data to export."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                int limit = format == ExportFormat.Pdf ? ReportExport.PdfMaxRows : 1000000;   // như báo cáo sự kiện
                string footer = null;
                if (q.Total > limit)
                {
                    string msg = string.Format(ReportText.T("Có {0:#,##0} sự kiện, file PDF chỉ xuất {1:#,##0} sự kiện đầu.\nTiếp tục?",
                                                            "There are {0:#,##0} events; the PDF file will contain only the first {1:#,##0}.\nContinue?"), q.Total, limit);
                    if (MessageBox.Show(this, msg, StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    footer = string.Format(ReportText.T("Chỉ gồm {0:#,##0} / {1:#,##0} sự kiện đầu tiên.", "Only the first {0:#,##0} of {1:#,##0} events."), limit, q.Total);
                }

                IProgress<string> report = new Progress<string>(s => pager.Status = s);
                await Task.Run(() =>
                {
                    var items = new List<EventItem>();
                    foreach (var batch in q.ReadAll(1000))
                    {
                        items.AddRange(batch.Take(limit - items.Count));
                        report.Report(ReportText.T("Đang đọc dữ liệu: ", "Reading: ") + items.Count.ToString("#,##0"));
                        if (items.Count >= limit) break;
                    }
                    var table = EventColumn.ToTable(f, items, true, footer);
                    ReportExport.Save(new[] { table }, format, path,
                        (i, n) => report.Report(ReportText.T("Đang ghi file (kèm ảnh): ", "Writing (with images): ") + i.ToString("#,##0") + " / " + n.ToString("#,##0")));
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            session++;
            base.OnFormClosed(e);
        }
    }
}
