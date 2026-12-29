using STM_AnNinh.Core.Ui;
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
using STM_Shared.Reports;
using STM_AnNinh.Core.Video;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Forms.Vehicles;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Forms.Records.Alerts;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Maps;
using STM_AnNinh.Forms.Maps;
using GMap.NET;
using GMap.NET.Geometry;

namespace STM_AnNinh.Forms.Reports.Common
{
    /// <summary>
    /// Báo cáo sự kiện: danh sách sự kiện biển số / cảnh báo AI / khuôn mặt theo bộ lọc, có phân trang,
    /// xem ảnh và thông tin ở khung bên phải, đăng ký biển số, xuất Excel / PDF / CSV toàn bộ kết quả.
    /// </summary>
    public partial class EventReportForm : Form
    {
        const int DefaultPageSize = 100;
        const int MaxPageSize = 10000;   // Elasticsearch không lấy quá 10.000 dòng một lần (index.max_result_window)
        const int ExcelMaxRows = 1000000;

        EventQuery query;
        int pageSize = DefaultPageSize;   // số bản ghi mỗi trang của lần tìm đang hiển thị
        List<EventItem> current = new List<EventItem>();
        int currentPage = 1;
        SourceKind? gridKind;
        List<EventColumn> gridColumns;
        int session;
        int previewSession;

        public EventReportForm() : this(null)
        {
        }

        // đo thời gian để tìm nguyên nhân báo cáo hiện chậm (tạm thời)
        readonly System.Diagnostics.Stopwatch openWatch = System.Diagnostics.Stopwatch.StartNew();
        int searchCount;

        static void LogTiming(string step, object data)
        {
            AppLog.Add(LogType.Info, LogModule.UI, "Đo báo cáo: " + step, data: data);
        }

        public EventReportForm(ReportSource initial)
        {
            InitializeComponent();
            grid.EnableDoubleBuffer();   // cuộn bảng cho mượt
            ApplyLanguage();
            filter.SetSources(ReportSource.ForEventReports());
            if (initial != null) filter.SelectSource(initial);
            ReportUi.StyleGrid(grid);

            UpdatePreviewButtons(null);
            pager.Status = ReportText.T("Chọn điều kiện rồi bấm Tìm kiếm.", "Choose the conditions and press Search.");
            LogTiming("dựng màn hình", new { ms = openWatch.ElapsedMilliseconds });
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "EVENT REPORT";
            btnVmsVideo.Text = "VMS video";
            btnAlertVideo.Text = "Alert video";
            lblVehicleKey.Text = "Vehicle";
            lblVehicleColorKey.Text = "Vehicle color";
            lblPlateColorKey.Text = "Plate color";
            lblGpsKey.Text = "GPS";
            lblNoteKey.Text = "Note";
            btnSave.Text = "Save image";
            btnView.Text = "Full image";
            btnDetail.Text = "Details";
            btnRegBlack.Text = "Register alert plate";
            toolTip.SetToolTip(btnVmsVideo, "Open the VMS recording around the event time");
            toolTip.SetToolTip(btnAlertVideo, "Open the video recorded by the app when the alert was raised");
        }

        void filter_SearchClicked(object sender, EventArgs e) { Search(); }
        void filter_ExportClicked(object sender, ExportFormat f) { Export(f); }
        void filter_SourceChanged(object sender, EventArgs e) { UpdatePreviewButtons(null); }
        void pager_PageRequested(object sender, int p) { LoadPage(p); }
        void grid_SelectionChanged(object sender, EventArgs e) { ShowPreview(Selected); }
        void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) OpenDetail(Selected); }
        void btnView_Click(object sender, EventArgs e) { ViewImages(Selected); }
        async void btnVmsVideo_Click(object sender, EventArgs e)
        {
            btnVmsVideo.Enabled = false;
            try { await EventVideoPlayer.PlayAsync(this, Selected); }
            finally { btnVmsVideo.Enabled = Selected != null; }
        }
        async void btnAlertVideo_Click(object sender, EventArgs e)
        {
            var item = Selected;
            if (item == null) return;
            btnAlertVideo.Enabled = false;
            try { await AlertVideoPlayer.PlayAsync(this, item.ImagePath); }
            finally { btnAlertVideo.Enabled = HasAlertVideo(Selected); }
        }
        static bool HasAlertVideo(EventItem e)
        {
            return e != null && e.Kind == SourceKind.Ai && AlertVideoPlayer.IsRecorded(e.AiType) && !string.IsNullOrEmpty(e.ImagePath);
        }
        void btnSave_Click(object sender, EventArgs e) { ShowSaveMenu(Selected); }
        void DropDownButton_Paint(object sender, PaintEventArgs e) { ReportUi.DrawDropDownArrow(sender, e); }
        void btnDetail_Click(object sender, EventArgs e) { OpenDetail(Selected); }
        void btnRegBlack_Click(object sender, EventArgs e) { RegisterPlate(Selected, true); }
        // chuột phải thì chọn luôn dòng đó, để menu làm đúng sự kiện đang chỉ vào
        void grid_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }
        void menu_Opening(object sender, System.ComponentModel.CancelEventArgs e) { BuildMenu(e); }

        void EventReportForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.F5) Search();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            split.SplitterDistance = Math.Max(300, split.Width - 440);
            LogTiming("màn hình bắt đầu nạp", new { msSinceOpen = openWatch.ElapsedMilliseconds });
            var watch = System.Diagnostics.Stopwatch.StartNew();
            await filter.LoadCamerasAsync();
            LogTiming("nạp danh sách camera", new { ms = watch.ElapsedMilliseconds, msSinceOpen = openWatch.ElapsedMilliseconds });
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
            int size = ConfiguredPageSize();
            int attempt = ++searchCount;
            var total = System.Diagnostics.Stopwatch.StartNew();
            LogTiming("bấm Tìm kiếm", new { attempt, source = f.Source.Key, from = f.From, to = f.To, pageSize = size, pageSizeInOptions = AppState.configs.soBanGhiPhanTrang });
            try
            {
                long createMs = 0, openMs = 0, taskStartMs = 0;
                var result = await Task.Run(() =>
                {
                    taskStartMs = total.ElapsedMilliseconds;
                    var q = EventQuery.Create(f, filter.CameraName);
                    createMs = total.ElapsedMilliseconds - taskStartMs;
                    var items = q.Open(size);
                    openMs = total.ElapsedMilliseconds - taskStartMs - createMs;
                    return Tuple.Create(q, items);
                });
                long dataReadyMs = total.ElapsedMilliseconds;
                if (my != session) return;
                query = result.Item1;
                pageSize = size;
                ShowItems(result.Item2, 1);
                long gridMs = total.ElapsedMilliseconds - dataReadyMs;
                // uiWaitMs: dữ liệu đã lấy xong nhưng luồng giao diện còn bận việc khác nên chưa nhận được
                LogTiming("đã có dữ liệu trên lưới", new { attempt, rows = result.Item2.Count, total = query.Total, taskStartMs, createQueryMs = createMs, openQueryMs = openMs, uiWaitMs = dataReadyMs - taskStartMs - createMs - openMs, gridMs, totalMs = total.ElapsedMilliseconds });
                BeginInvoke(new Action(() => LogTiming("vẽ xong màn hình", new { attempt, totalMs = total.ElapsedMilliseconds })));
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
            current = items;
            currentPage = page;
            EnsureColumns(query.Filter.Source.Kind);
            grid.SuspendLayout();
            grid.Rows.Clear();
            int stt = (page - 1) * pageSize;
            foreach (var e in items)
            {
                int i = grid.Rows.Add();
                grid.Rows[i].Cells[0].Value = ++stt;
                grid.Rows[i].Tag = e;
                FillRow(grid.Rows[i], e);
            }
            grid.ResumeLayout();
            pager.PageSize = pageSize;
            pager.Set(query.Total, page);
            // Không tin vào SelectionChanged tự nổ sau Rows.Clear(): lưới hay giữ lựa chọn cũ
            // hoặc không chọn dòng nào, preview kẹt ở trạng thái lần trước cho tới khi click tay.
            // Gọi thẳng ShowPreview cho dòng đang chọn (thường là dòng đầu) như Reporting đã làm.
            if (items.Count == 0) ShowPreview(null);
            else if (grid.CurrentRow != null) ShowPreview(Selected);
        }

        void FillRow(DataGridViewRow row, EventItem e)
        {
            for (int c = 0; c < gridColumns.Count; c++)
            {
                object v = gridColumns[c].Value(e);
                row.Cells[c + 1].Value = v is DateTime ? ((DateTime)v).ToString("dd/MM/yyyy HH:mm:ss") : v;
            }
        }

        /// <summary>Vừa xử lý / ghi chú: vẽ lại dòng đang chọn và khung thông tin.</summary>
        void RefreshRow(EventItem e)
        {
            var row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Tag == e);
            if (row != null) FillRow(row, e);
            if (Selected == e) ShowInfo(e);
        }

        /// <summary>"Giới hạn số bản ghi phân trang" trong Tùy chọn; giá trị không hợp lệ thì dùng mặc định.</summary>
        static int ConfiguredPageSize()
        {
            int size = AppState.configs.soBanGhiPhanTrang;
            return size <= 0 ? DefaultPageSize : Math.Min(size, MaxPageSize);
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
                             + ReportText.T(" sự kiện", " events") + (query.Filter.Deleted ? ReportText.T(" đã xóa tạm", " temporarily deleted") : "") + " — " + query.Filter.Source.Name + ", " + new DateRange(query.Filter.From, query.Filter.To);
        }

        void ShowError(Exception ex)
        {
            AppLog.Add(LogType.Error, LogModule.UI, "Báo cáo sự kiện", ex);
            pager.Status = ReportText.T("Lỗi: ", "Error: ") + UserError.Text(ex);
            MessageBox.Show(this, ReportText.T("Không lấy được dữ liệu báo cáo:\n", "Could not load the report data:\n") + UserError.Text(ex),
                StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion

        #region Xem trước, chi tiết, đăng ký

        async void ShowPreview(EventItem e)
        {
            int my = ++previewSession;
            UpdatePreviewButtons(e);
            SetMainImage(null);
            SetImage(picPlate, null);
            ShowInfo(e);
            if (e == null) return;
            string main = e.BestImage(), plate = e.Kind == SourceKind.Plate ? e.Locate(e.PlateImagePath) : null;
            // ảnh đầy đủ (không thu nhỏ) để phóng to xem chi tiết
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var images = await Task.Run(() => Tuple.Create(ReportImages.Load(main), plate == null ? null : ReportImages.LoadThumbnail(plate, 400, 120)));
            LogTiming("tải ảnh xem trước", new { ms = watch.ElapsedMilliseconds, mainFound = images.Item1 != null, plateFound = images.Item2 != null, url = ReportImages.Locate(main) });
            if (my != previewSession || IsDisposed)
            {
                images.Item1?.Dispose();
                images.Item2?.Dispose();
                return;
            }
            SetMainImage(images.Item1 ?? (string.IsNullOrEmpty(main) ? null : ReportImages.Placeholder(400, 200, ReportText.T("Không tìm thấy file ảnh\n(ảnh nằm trên máy khác?)", "Image file not found\n(stored on another machine?)"))));
            SetImage(picPlate, images.Item2);
        }

        static void SetImage(PictureBox p, Image img)
        {
            var old = p.Image;
            p.Image = img;
            old?.Dispose();
        }

        void SetMainImage(Image img)
        {
            var old = picMain.Image;
            picMain.Image = img;
            old?.Dispose();
        }

        /// <summary>Tiêu đề (biển số / loại sự kiện), dòng thời gian - camera, nhãn trạng thái và bảng thông tin của sự kiện.</summary>
        void ShowInfo(EventItem e)
        {
            if (e == null)
            {
                lblTitle.Text = ReportText.T("Chưa chọn sự kiện", "No event selected");
                lblSubtitle.Text = ReportText.T("Chọn một dòng trong danh sách để xem ảnh và thông tin.", "Select a row to see its image and details.");
                lblBadge.Visible = false;
                tblInfo.Visible = false;
                return;
            }

            bool plate = e.Kind == SourceKind.Plate;
            lblTitle.Text = plate ? (e.Plate != "" ? e.Plate : ReportText.T("Không đọc được biển", "Plate not read")) : e.TypeName;
            lblSubtitle.Text = e.Time.ToString("dd/MM/yyyy  HH:mm:ss");
            lblBadge.Text = e.Status;
            lblBadge.Visible = e.Status != "";

            tblInfo.SuspendLayout();
            lblContentKey.Text = plate ? ReportText.T("Đối tượng", "Owner") : ReportText.T("Nội dung", "Content");
            // các dòng của phương tiện chỉ có ở sự kiện biển số
            foreach (var c in new[] { lblVehicleKey, lblVehicle, lblVehicleColorKey, lblVehicleColor, lblPlateColorKey, lblPlateColor })
                c.Visible = plate;
            SetInfo(lblCamera, e.CameraName);
            SetInfo(lblVehicle, e.VehicleType);
            SetInfo(lblVehicleColor, e.VehicleColor);
            SetInfo(lblPlateColor, e.PlateColor);
            SetInfo(lblContent, e.Content);
            SetInfo(lblGps, e.Gps);
            SetInfo(lblNote, e.Note);
            tblInfo.Visible = true;
            tblInfo.ResumeLayout();
        }

        /// <summary>
        /// Ghi giá trị vào một dòng của bảng thông tin. Dòng luôn hiện (giá trị rỗng ghi "—" màu nhạt)
        /// để các sự kiện cùng loại có bảng giống nhau và các nút bên dưới không bị xê dịch.
        /// </summary>
        void SetInfo(Label label, string value)
        {
            bool empty = string.IsNullOrWhiteSpace(value);
            label.MaximumSize = new Size(Math.Max(120, tblInfo.Width - 130), 0);
            label.Font = empty ? lblCameraKey.Font : lblCamera.Font;
            label.ForeColor = empty ? Color.FromArgb(160, 166, 174) : Color.FromArgb(30, 36, 44);
            label.Text = empty ? "—" : value;
        }

        EventItem saveEvent;

        /// <summary>Menu "Lưu ảnh": từng ảnh của sự kiện (ảnh phương tiện, toàn cảnh, biển số / ảnh sự kiện, ảnh gốc).</summary>
        void ShowSaveMenu(EventItem e)
        {
            if (e == null) return;
            saveEvent = e;
            var images = ImageViewerForm.ImagesOf(e).Where(i => !string.IsNullOrEmpty(i.Value)).ToList();
            if (images.Count == 0)
            {
                MessageBox.Show(this, ReportText.T("Sự kiện này không có ảnh.", "This event has no image."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var items = new[] { miSave1, miSave2, miSave3 };
            for (int i = 0; i < items.Length; i++)
            {
                items[i].Visible = i < images.Count;
                if (i >= images.Count) continue;
                items[i].Text = images[i].Key + "...";
                items[i].Tag = images[i];
            }
            menuSave.Show(btnSave, 0, btnSave.Height);
        }

        void miSave_Click(object sender, EventArgs e)
        {
            var img = (KeyValuePair<string, string>)((ToolStripMenuItem)sender).Tag;
            SaveImage(saveEvent, img.Key, img.Value);
        }

        /// <summary>Lưu một ảnh của sự kiện ra file: ảnh trên máy này thì chép nguyên file, ảnh ở máy xử lý khác thì tải về.</summary>
        void SaveImage(EventItem e, string name, string path)
        {
            string file = path;
            try { file = System.IO.Path.GetFileName(Uri.UnescapeDataString(path.Split('?')[0])); } catch { }
            if (string.IsNullOrWhiteSpace(file)) file = e.Time.ToString("yyyyMMdd_HHmmss") + ".jpg";
            using (var dlg = new SaveFileDialog { FileName = file, Filter = "JPEG (*.jpg)|*.jpg|" + ReportText.T("Tất cả", "All") + " (*.*)|*.*", Title = name })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var img = ReportImages.Load(path))
                    {
                        if (img == null) throw new UserMessageException(ReportText.T("Không đọc được ảnh: ", "Cannot read the image: ") + System.IO.Path.GetFileName(path));
                        System.IO.File.WriteAllBytes(dlg.FileName, ReportImages.Jpeg(img, 95));
                    }
                }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        void UpdatePreviewButtons(EventItem e)
        {
            bool plate = e != null ? e.Kind == SourceKind.Plate : (filter.Source != null && filter.Source.Kind == SourceKind.Plate);
            picPlate.Visible = plate;
            bool canViewVideo = AppState.configs == null || AccessManager.Can("video.view");
            btnVmsVideo.Enabled = e != null;
            btnVmsVideo.Visible = canViewVideo;
            bool ai = e != null ? e.Kind == SourceKind.Ai : (filter.Source == null || filter.Source.Kind == SourceKind.Ai);
            bool showAlert = canViewVideo && ai;
            btnAlertVideo.Visible = showAlert;
            btnAlertVideo.Enabled = HasAlertVideo(e);
            // cảnh báo AI luôn hiện đủ hai nút (không có video thì nút mờ); biển số, khuôn mặt hoặc không có quyền xem video thì Video VMS chiếm cả hàng
            tblActions.SetColumnSpan(btnVmsVideo, showAlert ? 1 : 2);
            btnSave.Enabled = btnView.Enabled = btnDetail.Enabled = e != null;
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
            if (query != null && query.Filter.Deleted)
                menu.Items.Add(new ToolStripMenuItem(ReportText.T("Khôi phục", "Restore"), null, (s, a) => SetDeleted(e, false)) { Name = "miRestore" });
            AddReviewItems(menu, this, e, () => RefreshRow(e));
            if (btnVmsVideo.Visible)
            {
                menu.Items.Add(new ToolStripMenuItem(ReportText.T("Video VMS", "VMS video"), null, async (s, a) => await EventVideoPlayer.PlayAsync(this, e)) { Name = "miVmsVideo" });
                if (HasAlertVideo(e))
                    menu.Items.Add(new ToolStripMenuItem(ReportText.T("Video cảnh báo", "Alert video"), null, async (s, a) => await AlertVideoPlayer.PlayAsync(this, e.ImagePath)) { Name = "miAlertVideo" });
            }
            if (e.Gps != "")
            {
                menu.Items.Add(ReportText.T("Xem vị trí trên bản đồ", "Show on map"), null, (s, a) => OpenMap(e.Gps));
                menu.Items.Add(ReportText.T("Sao chép tọa độ GPS", "Copy GPS"), null, (s, a) => Clipboard.SetText(e.Gps));
            }
            if (e.Kind == SourceKind.Plate)
            {
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(ReportText.T("Đăng ký biển số cảnh báo...", "Register alert plate..."), null, (s, a) => RegisterPlate(e, true));
                menu.Items.Add(ReportText.T("Sao chép biển số", "Copy plate"), null, (s, a) => { if (e.Plate != "") Clipboard.SetText(e.Plate); });
            }
        }

        static ReviewTarget TargetOf(EventItem e)
        {
            if (e.Kind == SourceKind.Plate) return ReviewTarget.Plate(e.EsId ?? "", e.Time);
            return ReviewTarget.Row(e.Kind == SourceKind.Face ? EventTables.Face : EventTables.Events, e.Id);
        }

        /// <summary>Mục "Xử lý", "Ghi chú" của menu chuột phải (dùng chung với Báo cáo ảnh). changed: vẽ lại sau khi lưu.</summary>
        internal static void AddReviewItems(ContextMenuStrip menu, IWin32Window owner, EventItem e, Action changed)
        {
            var targets = new[] { TargetOf(e) };
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(ReportText.T("Xử lý...", "Process..."), null, (s, a) =>
                EventReviewActions.Handle(owner, targets, (t, state) => { e.ApplyReview(state.Status, state.Reviewer, state.Note); changed(); }));
            menu.Items.Add(ReportText.T("Ghi chú...", "Note..."), null, (s, a) =>
                EventReviewActions.EditNote(owner, targets, (t, note) => { e.ApplyReview(null, null, note); changed(); }));
        }

        /// <summary>Mở tọa độ "vĩ độ, kinh độ" bằng loại bản đồ chọn trong Tùy chọn. Chọn offline thì không bao giờ tự mở Google.</summary>
        void OpenMap(string gps)
        {
            try
            {
                PointLatLng point;
                var parts = gps.Split(',');
                if (parts.Length == 2 && MapView.TryParsePoint(parts[0], parts[1], out point))
                    using (var f = new LocationMapForm(point)) f.ShowDialog(this);
                else
                    MessageBox.Show(this, ReportText.T("Tọa độ không hợp lệ: ", "Invalid coordinates: ") + gps);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        void ViewImages(EventItem e)
        {
            if (e == null) return;
            using (var f = new ImageViewerForm(e.TypeName + " - " + e.Time.ToString("dd/MM/yyyy HH:mm:ss") + " - " + e.CameraName, ImageViewerForm.ImagesOf(e)))
                f.ShowDialog(this);
        }

        void OpenDetail(EventItem e)
        {
            try { ShowDetail(this, e); }
            catch (Exception ex) { ShowError(ex); }
        }

        /// <summary>
        /// Form chi tiết của một sự kiện, dùng chung cho Báo cáo sự kiện và Báo cáo ảnh:
        /// biển số mở ThongTinBienSo, cảnh báo AI / khuôn mặt mở ThongTinChiTietCanhBao (xem, xử lý cảnh báo).
        /// </summary>
        internal static void ShowDetail(IWin32Window owner, EventItem e, bool allowTrace = true)
        {
            if (e == null) return;
            if (e.Kind == SourceKind.Plate)
            {
                OpenPlateDetail(owner, e, allowTrace);
                return;
            }
            using (var f = new ThongTinChiTietCanhBao
            {
                IDEvent = e.Id,
                tblTenBang = e.Kind == SourceKind.Face ? EventTables.Face : EventTables.Events,
                loaiBaoCao = DetailFormType(e),
                dtEvent = e.Time,
                fileAnhAI = e.ImagePath,
                AllowTrace = allowTrace
            })
            {
                f.ShowDialog(owner);
            }
        }

        /// <summary>Mở form chi tiết biển số có sẵn (ThongTinBienSo) cho một sự kiện biển số của báo cáo.</summary>
        static void OpenPlateDetail(IWin32Window owner, EventItem e, bool allowTrace)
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
                TenDoiTuong = !string.IsNullOrEmpty(d.HoTenDoiTuong) ? d.HoTenDoiTuong : !string.IsNullOrEmpty(d.RegOwnerName) ? d.RegOwnerName : d.PlateNumber,
                LoaiXeByAI = d.VehicleTypeByAI,
                LoaiXe = d.VehicleType,
                MauXe = d.MauXe,
                MauBien = d.MauBien,
                IdDoiTuong = d.IDDoiTuong,
                DonViTruyTim = d.DonVi,
                GhiChuBienSoDen = d.GhiChuDoiTuong,
                PathImageAIObj = ReportImages.ToLocalFile(d.PathImageBienSo),
                PathImagePhuongTien = ReportImages.ToLocalFile(d.PathImagePhuongTien),
                PathImageToanCanh = ReportImages.ToLocalFile(d.PathImageToanCanh),
                PathImageToanCanh2 = ReportImages.ToLocalFile(d.PathImageToanCanh2),
                PathImageToanCanhVeHinh = ReportImages.ToLocalFile(!string.IsNullOrEmpty(d.PathImageToanCanhVeHinh) ? d.PathImageToanCanhVeHinh : d.PathImageToanCanh),
                RecPhuongTien = ParseRect(d.RecPhuongTien),
                RecBienSo = ParseRect(d.RecBienSo),
            };
            using (var f = new ThongTinBienSo { AllowTrace = allowTrace, LocationName = e.LocationName })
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

        #region Xóa tạm, khôi phục

        // phím tắt ẩn: Ctrl+Delete xóa tạm sự kiện đang chọn
        void grid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData != (Keys.Control | Keys.Delete)) return;
            e.Handled = e.SuppressKeyPress = true;
            if (query != null && !query.Filter.Deleted) SetDeleted(Selected, true);
        }

        /// <summary>Xóa tạm (deleted = true) hoặc khôi phục một sự kiện rồi tải lại trang đang xem.</summary>
        async void SetDeleted(EventItem e, bool deleted)
        {
            // UseWaitCursor = đang tải: không nhận thêm lệnh
            if (e == null || query == null || UseWaitCursor || !ConfirmDeleted(this, e, deleted)) return;

            var f = query.Filter;
            int page = currentPage, size = pageSize;
            int my = ++session;
            SetBusy(true, deleted ? ReportText.T("Đang xóa tạm...", "Deleting...") : ReportText.T("Đang khôi phục...", "Restoring..."));
            try
            {
                await Task.Run(() => SaveDeleted(e, deleted));
                var result = await Task.Run(() => EventQuery.Reload(f, filter.CameraName, page, size));
                if (my != session) return;
                query = result.Item1;
                ShowItems(result.Item2, result.Item3);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Báo cáo sự kiện: xóa tạm / khôi phục", ex);
                if (my == session) MessageBox.Show(this, UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (my == session) SetBusy(false, null);
            }
        }

        static string DeleteName(EventItem e)
        {
            return (e.Kind == SourceKind.Plate && e.Plate != "" ? e.Plate : e.TypeName) + " - " + e.Time.ToString("dd/MM/yyyy HH:mm:ss");
        }

        /// <summary>Kiểm tra quyền và hỏi lại trước khi xóa tạm / khôi phục (dùng chung với Báo cáo ảnh).</summary>
        internal static bool ConfirmDeleted(IWin32Window owner, EventItem e, bool deleted)
        {
            if (!AccessManager.Can("event_report.delete"))
            {
                MessageBox.Show(owner, ReportText.T("Tài khoản của bạn không được quyền thao tác này", "Your account is not authorized to do this"),
                    StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            string question = deleted
                ? ReportText.T("Xóa tạm bản ghi này?\n{0}\n\nCó thể khôi phục lại ở mục \"Xóa tạm\".", "Temporarily delete this record?\n{0}\n\nIt can be restored from \"Temporarily deleted\".")
                : ReportText.T("Khôi phục bản ghi này?\n{0}", "Restore this record?\n{0}");
            return MessageBox.Show(owner, string.Format(question, DeleteName(e)), StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>Lưu xóa tạm / khôi phục và ghi nhật ký; không lưu được thì ném lỗi. Gọi ở luồng nền.</summary>
        internal static void SaveDeleted(EventItem e, bool deleted)
        {
            if (!EventReview.SetDeleted(TargetOf(e), deleted))
                throw new UserMessageException(ReportText.T("Không lưu được bản ghi. Vui lòng thử lại.", "Could not save the record. Please try again."));
            ActivityLog.Record("report", deleted ? "event.delete" : "event.restore",
                (deleted ? "Xóa tạm sự kiện " : "Khôi phục sự kiện ") + DeleteName(e), permission: "event_report.delete");
        }

        #endregion

        #region Xuất file

        async void Export(ExportFormat format)
        {
            ReportFilter f = filter.BuildFilter();
            if (f == null) return;
            string path = ReportExport.AskPath(this, format, ReportTemplate.FileName(false, f.Source.Key));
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
                    var table = EventColumn.ToTable(f, items, false, footer);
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
            SetMainImage(null);
            SetImage(picPlate, null);
            base.OnFormClosed(e);
        }
    }
}
