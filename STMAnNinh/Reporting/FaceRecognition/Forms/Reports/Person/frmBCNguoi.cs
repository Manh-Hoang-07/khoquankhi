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
    /// Báo cáo sự kiện người (PAR) trên Elasticsearch (index tblpar_yyyy_MM), UI dựng bằng code.
    /// Lọc theo thời gian, camera (CameraID), giới tính, áo trên, quần/dưới, mũ, balo; phân trang phía server.
    /// </summary>
    public partial class frmBCNguoi : Form
    {
        // controls của vùng lọc và nội dung (chuẩn frmBCBienSo: panelFilter / panelBody / panelFooter)
        TimeRangePicker time;
        Panel panelFilter;
        FlowLayoutPanel flowFilter;
        Panel panelBody;
        Panel panelFooter;
        PictureBox picLoading;
        ProgressBar progressBar1;
        Label lblTotal;
        Label lblTongSo;
        DataGridView dataGridView;
        Panel panelPreview;
        TableLayoutPanel tablePreview;
        ZoomPictureBox picAnh;
        PictureBox picCrop;
        TableLayoutPanel tblHeader;
        FlowLayoutPanel flowTitle;
        Label lblTieuDe;
        Label lblNgayGio;
        TableLayoutPanel tblInfo;
        TableLayoutPanel tblActions;
        IconButton btnBatZoom;
        Label lblCameraKey, lblCameraVal, lblGenderKey, lblGenderVal, lblTopKey, lblTopVal;
        Label lblBottomKey, lblBottomVal, lblHatKey, lblHatVal, lblBagKey, lblBagVal, lblScoreKey, lblScoreVal;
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

        // các cell lọc trong flowFilter (FlowLayoutPanel TopDown: nhãn trên + ComboBox dưới, như frmBCBienSo)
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
        List<IHit<ParLuuES>> trangHienTai = new List<IHit<ParLuuES>>();   // trang đang hiển thị, dùng cho panel xem trước
        ParLuuES chonHienTai;   // sự kiện đang chọn trong panel xem trước

        public frmBCNguoi()
        {
            BuildUI();
            FillFilterLists();
            pager.PageRequested += pager_PageRequested;
            lblTotal.SizeChanged += (s, e) => lblTongSo.Left = lblTotal.Right + 12;
        }

        void BuildUI()
        {
            ReportUi.StyleForm(this, ReportText.T("Báo cáo sự kiện người", "Person event report"));
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.FromArgb(33, 43, 60);
            BackColor = Color.White;
            ClientSize = new Size(1280, 760);
            KeyPreview = true;

            // vùng lọc (chuẩn frmBCBienSo): time ở trên, các ô lọc xếp hàng dưới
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

            // y designer frmBCBienSo (btnFind): ImageAlign MiddleLeft, Padding (6,0,4,0), ImageBeforeText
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

            // y designer frmBCBienSo: White, Flat, BorderColor (200,206,214), Icon 15 (95,104,116), font 9, (45,52,62), Padding (8,0,22,0)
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
            menuExport.Items.Add(new ToolStripMenuItem(ReportText.T("Excel (.xlsx)", "Excel (.xlsx)"), null, (s, e) => ExportList(ExportFormat.Excel)));
            menuExport.Items.Add(new ToolStripMenuItem(ReportText.T("PDF (.pdf)", "PDF (.pdf)"), null, (s, e) => ExportList(ExportFormat.Pdf)));
            menuExport.Items.Add(new ToolStripMenuItem(ReportText.T("CSV (.csv)", "CSV (.csv)"), null, (s, e) => ExportList(ExportFormat.Csv)));

            ReportUi.BuildFilterRow(panelFilter, time, flowFilter, btnSort, btnExport);
            ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);

            // vùng nội dung: lưới bên trái + panel xem trước bên phải (như frmBCBienSo)
            panelBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16, 0, 16, 8) };
            picLoading = new PictureBox
            {
                Anchor = AnchorStyles.None,
                BackColor = Color.Transparent,
                Size = new Size(120, 112),
                SizeMode = PictureBoxSizeMode.Zoom,
                TabStop = false,
                Visible = false,
            };
            try { picLoading.Image = STM_KhaiThac_AnNinh.Properties.Resources.loading; } catch { }

            dataGridView = new DataGridView { Dock = DockStyle.Fill };
            AddGridColumn("STTColumn", ReportText.T("STT", "No."), 0.4f);
            AddGridColumn("TimeColumn", ReportText.T("Thời gian", "Time"), 1.5f);
            AddGridColumn("CameraColumn", ReportText.T("Camera", "Camera"), 1.6f);
            AddGridColumn("GenderColumn", ReportText.T("Giới tính", "Gender"), 1f);
            AddGridColumn("TopColumn", ReportText.T("Áo trên", "Top"), 1.3f);
            AddGridColumn("BottomColumn", ReportText.T("Quần/dưới", "Bottom"), 1.3f);
            AddGridColumn("HatColumn", ReportText.T("Mũ", "Hat"), 0.7f);
            AddGridColumn("BagColumn", ReportText.T("Balo", "Bag"), 0.7f);
            AddGridColumn("ConfidenceColumn", ReportText.T("Độ tin cậy", "Confidence"), 0.9f);
            AddGridColumn("KhungColumn", ReportText.T("Khung", "Box"), 1.2f);
            ReportUi.StyleGrid(dataGridView);
            // chuẩn lưới form biển số: không viền, chỉ đường kẻ ngang, header 36, chữ 9.5
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.GridColor = Color.FromArgb(232, 236, 242);
            dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView.ColumnHeadersHeight = 36;
            dataGridView.RowTemplate.Height = 32;
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridView.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dataGridView.DefaultCellStyle.ForeColor = Color.FromArgb(33, 43, 60);
            dataGridView.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            ReportUi.StyleEventGrid(dataGridView,
                new[] { "STTColumn", "TimeColumn", "CameraColumn", "GenderColumn", "TopColumn", "BottomColumn", "HatColumn", "BagColumn", "ConfidenceColumn", "KhungColumn" },
                new float[] { 0.4f, 1.5f, 1.6f, 1f, 1.3f, 1.3f, 0.7f, 0.7f, 0.9f, 1.2f });
            dataGridView.SelectionChanged += (s, e) => HienChiTiet();

            // panel xem trước bên phải: ảnh lớn + tiêu đề + bảng thông tin + nút Xem ảnh lớn
            panelPreview = new Panel { Dock = DockStyle.Right, BackColor = Color.White, Width = 456 };
            tablePreview = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                Padding = new Padding(10, 8, 10, 10),
                BackColor = Color.White,
            };
            tablePreview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablePreview.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablePreview.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tablePreview.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tablePreview.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            // y frmBCBienSo: picAnh nền (40,40,40) là mặc định của ZoomPictureBox, đừng đặt trắng
            picAnh = new ZoomPictureBox { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10), TabStop = false };

            // y designer frmBCBienSo (tblHeader/picBienSo): Dock=Fill, cột 0 AutoSize (không Style),
            // cột 1 %100; picBienSo Anchor=Left, Margin (0,0,10,0)
            tblHeader = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8),
                RowCount = 1,
            };
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.RowStyles.Add(new RowStyle());
            picCrop = new PictureBox
            {
                Anchor = AnchorStyles.Left,
                BackColor = Color.FromArgb(245, 247, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0),
                Size = new Size(120, 48),
                SizeMode = PictureBoxSizeMode.Zoom,
                TabStop = false,
            };
            picCrop.Click += (s, e) => btnBatZoom_Click(s, e);
            flowTitle = new FlowLayoutPanel
            {
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(0),
            };
            lblTieuDe = new Label { AutoSize = true, BackColor = Color.Transparent, Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 36, 44), Margin = new Padding(0), Text = "—", TextAlign = ContentAlignment.MiddleLeft };
            lblNgayGio = new Label { AutoSize = true, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(95, 104, 116), Margin = new Padding(1, 1, 0, 0), Text = "—", TextAlign = ContentAlignment.MiddleLeft };
            flowTitle.Controls.Add(lblTieuDe);
            flowTitle.Controls.Add(lblNgayGio);
            tblHeader.Controls.Add(picCrop, 0, 0);
            tblHeader.Controls.Add(flowTitle, 1, 0);

            // y designer frmBCBienSo (tblInfo): Dock=Fill, cột 0 AutoSize, cột 1 %100, 7 hàng RowStyle mặc định
            tblInfo = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.FromArgb(248, 249, 251),
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 8, 10, 8),
                Margin = new Padding(0, 0, 0, 10),
                RowCount = 7,
            };
            tblInfo.ColumnStyles.Add(new ColumnStyle());
            tblInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 7; i++) tblInfo.RowStyles.Add(new RowStyle());
            lblCameraKey = InfoKey(ReportText.T("Camera", "Camera")); lblCameraVal = InfoVal("—");
            lblGenderKey = InfoKey(ReportText.T("Giới tính", "Gender")); lblGenderVal = InfoVal("—");
            lblTopKey = InfoKey(ReportText.T("Áo trên", "Top")); lblTopVal = InfoVal("—");
            lblBottomKey = InfoKey(ReportText.T("Quần/dưới", "Bottom")); lblBottomVal = InfoVal("—");
            lblHatKey = InfoKey(ReportText.T("Mũ", "Hat")); lblHatVal = InfoVal("—");
            lblBagKey = InfoKey(ReportText.T("Balo", "Bag")); lblBagVal = InfoVal("—");
            lblScoreKey = InfoKey(ReportText.T("Độ tin cậy", "Confidence")); lblScoreVal = InfoVal("—");
            tblInfo.Controls.Add(lblCameraKey, 0, 0); tblInfo.Controls.Add(lblCameraVal, 1, 0);
            tblInfo.Controls.Add(lblGenderKey, 0, 1); tblInfo.Controls.Add(lblGenderVal, 1, 1);
            tblInfo.Controls.Add(lblTopKey, 0, 2); tblInfo.Controls.Add(lblTopVal, 1, 2);
            tblInfo.Controls.Add(lblBottomKey, 0, 3); tblInfo.Controls.Add(lblBottomVal, 1, 3);
            tblInfo.Controls.Add(lblHatKey, 0, 4); tblInfo.Controls.Add(lblHatVal, 1, 4);
            tblInfo.Controls.Add(lblBagKey, 0, 5); tblInfo.Controls.Add(lblBagVal, 1, 5);
            tblInfo.Controls.Add(lblScoreKey, 0, 6); tblInfo.Controls.Add(lblScoreVal, 1, 6);
            ReportUi.StyleInfoTable(tblInfo,
                new KeyValuePair<Label, Label>(lblCameraKey, lblCameraVal),
                new KeyValuePair<Label, Label>(lblGenderKey, lblGenderVal),
                new KeyValuePair<Label, Label>(lblTopKey, lblTopVal),
                new KeyValuePair<Label, Label>(lblBottomKey, lblBottomVal),
                new KeyValuePair<Label, Label>(lblHatKey, lblHatVal),
                new KeyValuePair<Label, Label>(lblBagKey, lblBagVal),
                new KeyValuePair<Label, Label>(lblScoreKey, lblScoreVal));

            // y designer frmBCBienSo (tblActions): Dock=Fill, 2 cột 50%, hàng RowStyle mặc định
            tblActions = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                RowCount = 1,
            };
            tblActions.RowStyles.Add(new RowStyle());
            tblActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnBatZoom = new IconButton
            {
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(45, 52, 62),
                IconChar = IconChar.Expand,
                IconColor = Color.FromArgb(95, 104, 116),
                IconFont = IconFont.Auto,
                IconSize = 16,
                // y frmBCBienSo/KM (btnBatZoom): Margin (4,0,0,6), Size 200x32, Dock=Fill.
                Margin = new Padding(4, 0, 0, 6),
                MinimumSize = new Size(200, 32),
                Text = ReportText.T("Xem ảnh lớn", "Large view"),
                TextImageRelation = TextImageRelation.ImageBeforeText,
                UseVisualStyleBackColor = false,
            };
            btnBatZoom.FlatAppearance.BorderColor = Color.FromArgb(200, 206, 214);
            btnBatZoom.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 245, 251);
            btnBatZoom.Click += (s, e) => btnBatZoom_Click(s, e);
            tblActions.Controls.Add(btnBatZoom, 0, 0);
            tblActions.SetColumnSpan(btnBatZoom, 2);

            tablePreview.Controls.Add(picAnh, 0, 0);
            tablePreview.Controls.Add(tblHeader, 0, 1);
            tablePreview.Controls.Add(tblInfo, 0, 2);
            tablePreview.Controls.Add(tblActions, 0, 3);
            panelPreview.Controls.Add(tablePreview);

            panelBody.Controls.Add(picLoading);
            panelBody.Controls.Add(dataGridView);
            panelBody.Controls.Add(panelPreview);

            // chân trang (chuẩn frmBCBienSo): nhãn tổng số bên trái, pager bên phải
            panelFooter = new Panel { Dock = DockStyle.Bottom, BackColor = Color.White, Height = 44 };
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

        // y designer frmBCBienSo (lblCameraKey/lblCameraBS): key Margin (0,3,0,3), không thêm 16px phải
        static Label InfoKey(string text)
        {
            return new Label { Text = text, AutoSize = true, AutoEllipsis = true, Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(95, 104, 116), Margin = new Padding(0, 3, 0, 3), TextAlign = ContentAlignment.MiddleLeft };
        }

        static Label InfoVal(string text)
        {
            return new Label { Text = text, AutoSize = true, AutoEllipsis = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 36, 44), Margin = new Padding(0, 3, 0, 3), MaximumSize = new Size(290, 0), TextAlign = ContentAlignment.MiddleLeft };
        }

        void AddGridColumn(string name, string header, float weight)
        {
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                FillWeight = weight * 100,
            });
        }

        /// <summary>Một ô lọc chuẩn frmBCBienSo: FlowLayoutPanel TopDown (nhãn trên, ComboBox dưới), đã StyleFieldLabel/StyleFieldInput.</summary>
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

        /// <summary>Danh sách lựa chọn của các ô lọc; camera thật nạp ở frmBCNguoi_Load.</summary>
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
