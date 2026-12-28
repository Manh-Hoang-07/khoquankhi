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
    /// Báo cáo ảnh người (PAR) trên Elasticsearch (index tblpar_yyyy_MM), UI dựng bằng code.
    /// Cùng các lọc với frmBCNguoi nhưng hiển thị thành ảnh (tile) thay cho lưới; bấm tile xem ảnh lớn.
    /// </summary>
    public partial class frmBCNguoiAnh : Form
    {
        // controls của vùng lọc và nội dung (chuẩn frmBCBienSoAnh: panelFilter / panelBody / panelFooter)
        TimeRangePicker time;
        Panel panelFilter;
        FlowLayoutPanel flowFilter;
        Panel panelBody;
        Panel panelRight;
        Label lblTieuDe;
        FlowLayoutPanel flpDoiChieu;
        PictureBox picLoadingAnh;
        Panel panelFooter;
        Label lblTotal;
        Label lblTongSo;
        ProgressBar progressBar1;
        ReportPager pager;

        // nút và menu (ReportUi.BuildFilterRow/BindSortButton dùng các control này)
        IconButton btnFind;
        IconButton btnSort;
        IconButton btnExport;
        ContextMenuStrip menuSort;
        ContextMenuStrip menuExport;

        // các ô lọc (mục đầu = tất cả / rỗng; giá trị query giữ nguyên mã enum)
        ComboBox cbxCamera;
        ComboBox cbxGender;
        ComboBox cbxTop;
        ComboBox cbxBottom;
        ComboBox cbxHat;
        ComboBox cbxBag;
        ComboBox cbxSapXep;

        // các cell lọc trong flowFilter (FlowLayoutPanel TopDown: nhãn trên + ComboBox dưới, y frmBCBienSo)
        FlowLayoutPanel cellCamera;
        FlowLayoutPanel cellGender;
        FlowLayoutPanel cellTop;
        FlowLayoutPanel cellBottom;
        FlowLayoutPanel cellHat;
        FlowLayoutPanel cellBag;
        FlowLayoutPanel cellSapXep;

        // khoảng thời gian và điều kiện của lần tìm gần nhất (dùng lại khi lật trang / xuất file)
        DateTime rangeFrom = DateTime.Now;
        DateTime rangeTo = DateTime.Now;
        string cameraFilter = "";   // tên camera của lần tìm, in ở đầu file xuất

        // trạng thái phân trang
        ParEventSearch timKiem;
        int pageRows = 1000;
        int currentPage = 1;
        int phienTimKiem = 0;   // tăng mỗi lần tìm: bỏ kết quả của lần tìm cũ

        public frmBCNguoiAnh()
        {
            BuildUI();
            FillFilterLists();
            pager.PageRequested += pager_PageRequested;
            lblTotal.SizeChanged += (s, e) => lblTongSo.Left = lblTotal.Right + 12;
        }

        void BuildUI()
        {
            ReportUi.StyleForm(this, ReportText.T("Báo cáo ảnh người", "Person photo report"));
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.FromArgb(33, 43, 60);
            BackColor = Color.White;
            ClientSize = new Size(1280, 760);
            KeyPreview = true;

            // vùng lọc (chuẩn frmBCBienSoAnh): time ở trên, các ô lọc xếp hàng dưới
            panelFilter = new Panel { Dock = DockStyle.Top, BackColor = Color.White, Padding = new Padding(16, 10, 8, 4) };
            time = new TimeRangePicker();
            flowFilter = new FlowLayoutPanel
            {
                WrapContents = true,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(0),
                Padding = new Padding(0, 6, 0, 0),
                Dock = DockStyle.Top,
            };
            panelFilter.Controls.Add(flowFilter);
            panelFilter.Controls.Add(time);

            cellCamera = MakeFilterCell(ReportText.T("Camera", "Camera"), 200, out cbxCamera);
            cellGender = MakeFilterCell(ReportText.T("Giới tính", "Gender"), 140, out cbxGender);
            cellTop = MakeFilterCell(ReportText.T("Áo trên", "Top"), 140, out cbxTop);
            cellBottom = MakeFilterCell(ReportText.T("Quần/dưới", "Bottom"), 140, out cbxBottom);
            cellHat = MakeFilterCell(ReportText.T("Mũ", "Hat"), 110, out cbxHat);
            cellBag = MakeFilterCell(ReportText.T("Balo", "Bag"), 110, out cbxBag);
            cellSapXep = MakeFilterCell(ReportText.T("Sắp xếp", "Sort"), 160, out cbxSapXep);
            cellSapXep.Visible = false;   // sắp xếp chỉ dùng cho BindSortButton

            flowFilter.Controls.AddRange(new Control[] { cellCamera, cellGender, cellTop, cellBottom, cellHat, cellBag, cellSapXep });

            // y designer frmBCBienSoAnh (btnFind): ImageAlign MiddleLeft, Padding (6,0,4,0), ImageBeforeText
            btnFind = new IconButton
            {
                Name = "btnFind",
                Text = ReportText.T("Tìm kiếm", "Search"),
                IconChar = IconChar.MagnifyingGlass,
                IconColor = Color.White,
                IconSize = 15,
                IconFont = IconFont.Auto,
                BackColor = ReportUi.Blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Padding = new Padding(6, 0, 4, 0),
            };
            btnFind.FlatAppearance.BorderSize = 0;
            btnFind.FlatAppearance.BorderColor = ReportUi.Blue;
            btnFind.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 98, 196);
            btnFind.Click += (s, e) => btnFind_Click(s, e);
            flowFilter.Controls.Add(btnFind);

            // y designer frmBCBienSoAnh (btnSort/btnExport): White, Flat, BorderColor (200,206,214),
            // Icon 15 (95,104,116), font 9 (45,52,62), Padding (8,0,22,0)
            btnSort = new IconButton
            {
                Name = "btnSort", Text = ReportText.T("Mới nhất", "Newest first"), Width = 124,
                BackColor = Color.White, Cursor = Cursors.Hand, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(45, 52, 62),
                IconColor = Color.FromArgb(95, 104, 116), IconFont = IconFont.Auto, IconSize = 15,
                ImageAlign = ContentAlignment.MiddleLeft, TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText, Padding = new Padding(8, 0, 22, 0),
                UseVisualStyleBackColor = false,
            };
            btnSort.FlatAppearance.BorderColor = Color.FromArgb(200, 206, 214);
            btnSort.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 245, 251);
            btnExport = new IconButton
            {
                Name = "btnExport", Text = ReportText.T("Xuất file", "Export file"), Width = 124,
                BackColor = Color.White, Cursor = Cursors.Hand, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(45, 52, 62),
                IconChar = IconChar.FileArrowDown, IconColor = Color.FromArgb(95, 104, 116),
                IconFont = IconFont.Auto, IconSize = 15,
                ImageAlign = ContentAlignment.MiddleLeft, TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText, Padding = new Padding(8, 0, 22, 0),
                UseVisualStyleBackColor = false,
            };
            btnExport.FlatAppearance.BorderColor = Color.FromArgb(200, 206, 214);
            btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 245, 251);
            btnExport.Click += (s, e) => menuExport.Show(btnExport, 0, btnExport.Height);

            menuSort = new ContextMenuStrip();
            menuExport = new ContextMenuStrip();
            menuExport.Items.Add(new ToolStripMenuItem(ReportText.T("Excel (.xlsx)", "Excel (.xlsx)"), null, (s, e) => ExportImages(ExportFormat.Excel)));
            menuExport.Items.Add(new ToolStripMenuItem(ReportText.T("PDF (.pdf)", "PDF (.pdf)"), null, (s, e) => ExportImages(ExportFormat.Pdf)));
            menuExport.Items.Add(new ToolStripMenuItem(ReportText.T("CSV (.csv)", "CSV (.csv)"), null, (s, e) => ExportImages(ExportFormat.Csv)));

            ReportUi.BuildFilterRow(panelFilter, time, flowFilter, btnSort, btnExport);
            ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);

            // vùng ảnh: panelBody chứa panelRight (lblTieuDe ở trên + flpDoiChieu), chuẩn frmBCBienSoAnh
            panelBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16, 0, 16, 8) };
            panelRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            lblTieuDe = new Label
            {
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 79, 159),
                Size = new Size(300, 28),
                Text = ReportText.T("Danh sách ảnh người", "Person photos"),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            // y designer frmBCBienSoAnh (flpDoiChieu): Dock=Fill, AutoScroll/WrapContents qua resx,
            // không Padding riêng; Padding (8) tự thêm làm lưới ảnh lệch so với các báo cáo khác.
            flpDoiChieu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                BackColor = Color.FromArgb(245, 245, 245),
                BorderStyle = BorderStyle.None,
            };
            panelRight.Controls.Add(flpDoiChieu);
            panelRight.Controls.Add(lblTieuDe);
            panelBody.Controls.Add(panelRight);

            // ảnh đang tải (giữa panelBody, như frmBCBienSoAnh)
            picLoadingAnh = new PictureBox
            {
                Anchor = AnchorStyles.None,
                BackColor = Color.Transparent,
                Size = new Size(120, 112),
                SizeMode = PictureBoxSizeMode.Zoom,
                TabStop = false,
                Visible = false,
            };
            try { picLoadingAnh.Image = STM_KhaiThac_AnNinh.Properties.Resources.loading; } catch { }
            Controls.Add(picLoadingAnh);

            // chân trang (chuẩn frmBCBienSoAnh): lblTotal / lblTongSo bên trái, pager bên phải
            panelFooter = new Panel { Dock = DockStyle.Bottom, BackColor = Color.White, Height = 36 };
            pager = new ReportPager(1000) { Dock = DockStyle.Right, BackColor = Color.White, Width = 340 };
            lblTotal = new Label { AutoSize = true, ForeColor = Color.FromArgb(110, 120, 135), Location = new Point(16, 14), Text = ReportText.T("Tổng số: 0 bản ghi", "Total: 0 records") };
            lblTongSo = new Label { AutoSize = true, ForeColor = Color.FromArgb(110, 120, 135), Location = new Point(200, 14) };
            progressBar1 = new ProgressBar { Location = new Point(470, 14), Size = new Size(160, 16), Visible = false };
            panelFooter.Controls.Add(pager);
            panelFooter.Controls.Add(progressBar1);
            panelFooter.Controls.Add(lblTongSo);
            panelFooter.Controls.Add(lblTotal);

            Controls.Add(panelBody);
            Controls.Add(panelFooter);
            Controls.Add(panelFilter);
        }

        /// <summary>Một ô lọc y frmBCBienSo (cell* là FlowLayoutPanel TopDown, nhãn trên + ComboBox dưới),
        /// Margin (0,0,12,4), đã StyleFieldLabel/StyleFieldInput.</summary>
        static FlowLayoutPanel MakeFilterCell(string labelText, int comboWidth, out ComboBox combo)
        {
            var label = new Label { Text = labelText, AutoSize = true };
            ReportUi.StyleFieldLabel(label);
            combo = ReportUi.Combo(comboWidth);
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            ReportUi.StyleFieldInput(combo);
            var cell = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(0, 0, 12, 4),
            };
            cell.Controls.Add(label);
            cell.Controls.Add(combo);
            return cell;
        }

        /// <summary>Danh sách lựa chọn của các ô lọc; camera thật nạp ở frmBCNguoiAnh_Load.</summary>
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
