using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Controls.Reports;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Reports.Export;
using STM_AnNinh.Forms.Vehicles;

namespace STM_AnNinh.Forms.Reports
{
    /// <summary>
    /// Báo cáo ảnh: kết quả tìm theo bộ lọc hiển thị dạng lưới ảnh nhỏ, có phân trang; bấm đúp để xem ảnh lớn;
    /// chuột phải ô biển số để đăng ký biển số; xuất Excel / PDF có ảnh (giới hạn số ảnh) hoặc CSV.
    /// </summary>
    public class ImageReportForm : Form
    {
        const int PageSize = 48;

        readonly ReportFilterBar filter;
        readonly ReportPager pager = new ReportPager(PageSize);
        readonly ImageTileGrid tiles = new ImageTileGrid { Dock = DockStyle.Fill };
        readonly ContextMenuStrip menu = new ContextMenuStrip();

        EventQuery query;
        int session;

        public ImageReportForm(ReportSource initial = null)
        {
            ReportUi.StyleForm(this, ReportText.T("BÁO CÁO ẢNH", "IMAGE REPORT"));
            filter = new ReportFilterBar(ReportSource.ForEventReports());
            if (initial != null) filter.SelectSource(initial);
            tiles.ContextMenuStrip = menu;

            Controls.Add(tiles);
            Controls.Add(pager);
            Controls.Add(filter);
            Controls.Add(ReportUi.TitleBar(Text));

            filter.SearchClicked += (s, e) => Search();
            filter.ExportClicked += (s, f) => Export(f);
            pager.PageRequested += (s, p) => LoadPage(p);
            tiles.ItemActivated += (s, e) => ViewImages(e);
            menu.Opening += (s, e) => BuildMenu(e);
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.F5) Search(); };
            pager.Status = ReportText.T("Chọn điều kiện rồi bấm Tìm kiếm. Bấm đúp vào ảnh để xem ảnh lớn.", "Choose the conditions and press Search. Double-click an image to enlarge it.");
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
            tiles.SetItems(items);
            pager.Set(query.Total, page);
        }

        void SetBusy(bool busy, string status)
        {
            filter.Busy = busy;
            pager.NavigationEnabled = !busy;
            UseWaitCursor = busy;
            if (busy) pager.Status = status;
            else if (query != null)
                pager.Status = ReportText.T("Tìm thấy ", "Found ") + query.Total.ToString("#,##0", ReportText.Vi)
                             + ReportText.T(" ảnh sự kiện", " event images") + " — " + query.Filter.Source.Name + ", " + new DateRange(query.Filter.From, query.Filter.To);
        }

        void ShowError(Exception ex)
        {
            Configuration.logger.Error("Báo cáo ảnh: " + ex);
            pager.Status = ReportText.T("Lỗi: ", "Error: ") + ex.Message;
            MessageBox.Show(this, ReportText.T("Không lấy được dữ liệu báo cáo:\n", "Could not load the report data:\n") + ex.Message,
                StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        void BuildMenu(System.ComponentModel.CancelEventArgs args)
        {
            menu.Items.Clear();
            var e = tiles.Selected;
            if (e == null) { args.Cancel = true; return; }
            menu.Items.Add(ReportText.T("Xem ảnh lớn", "View image"), null, (s, a) => ViewImages(e));
            if (e.Kind == SourceKind.Plate)
            {
                menu.Items.Add(ReportText.T("Xem chi tiết", "Details"), null, (s, a) =>
                {
                    try { EventReportForm.OpenPlateDetail(this, e); }
                    catch (Exception ex) { MessageBox.Show(this, ex.Message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                });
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

        async void Export(ExportFormat format)
        {
            ReportFilter f = filter.BuildFilter();
            if (f == null) return;
            string path = ReportExport.AskPath(this, format, ReportText.T("BaoCaoAnh_", "ImageReport_") + f.Source.Key);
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
                bool withImages = format != ExportFormat.Csv;
                int limit = withImages ? ReportExport.MaxImages : 1000000;
                string footer = null;
                if (q.Total > limit)
                {
                    string msg = string.Format(ReportText.T("Có {0:#,##0} sự kiện, file chỉ xuất {1:#,##0} ảnh đầu.\nTiếp tục?",
                                                            "There are {0:#,##0} events; the file will contain only the first {1:#,##0} images.\nContinue?"), q.Total, limit);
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
                    var table = EventColumn.ToTable(ReportText.T("BÁO CÁO ẢNH", "IMAGE REPORT"), f, items, withImages, footer);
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
