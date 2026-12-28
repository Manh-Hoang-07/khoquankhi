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
    /// Báo cáo ảnh người (PAR) trên Elasticsearch (index tblpar_yyyy_MM).
    /// Cùng các lọc với frmBCNguoi nhưng hiển thị thành ảnh (tile) thay cho lưới; bấm tile xem ảnh lớn.
    /// Mọi control và style tĩnh (bộ lọc flowRoot/tblRow/flowTools, nhãn/ô lọc) dựng trong
    /// frmBCNguoiAnh.designer.cs; constructor chỉ còn phần designer không biểu diễn được:
    /// BindSortButton (đổi nhãn/icon nút Sắp xếp theo combo ẩn), LayoutFilter (giãn tblRow theo chiều ngang).
    /// </summary>
    public partial class frmBCNguoiAnh : Form
    {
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
            InitializeComponent();
            KeyPreview = true;
            ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);
            LayoutFilter();
            FillFilterLists();
            lblTotal.SizeChanged += (s, e) => lblTongSo.Left = lblTotal.Right + 12;
        }

        // y ReportFilterBar.LayoutRow của Processing: chỉ set Size cho tblRow; chiều cao panelFilter do
        // AutoSize của chính nó tính theo flowRoot (designer), không tự set Height trong code.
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
            cbxCamera.Items.Add(ReportText.T("Táº¥t cáº£", "All"));
            // má»¥c Ä‘áº§u rá»—ng = táº¥t cáº£; cÃ¡c má»¥c sau giá»¯ nhÃ£n tiáº¿ng Viá»‡t/Anh, giÃ¡ trá»‹ query lÃ  mÃ£ enum (xem GenderValue...)
            cbxGender.Items.AddRange(new object[] { "", ReportText.T("Nam", "Male"), ReportText.T("Ná»¯", "Female"), ReportText.T("KhÃ´ng rÃµ", "Unknown") });
            cbxTop.Items.AddRange(new object[] { "", ReportText.T("Ão tay ngáº¯n", "Short sleeve"), ReportText.T("Ão tay dÃ i", "Long sleeve"), ReportText.T("Ão khoÃ¡c", "Jacket"), ReportText.T("KhÃ´ng rÃµ", "Unknown") });
            cbxBottom.Items.AddRange(new object[] { "", ReportText.T("Quáº§n ngáº¯n", "Shorts"), ReportText.T("Quáº§n dÃ i", "Pants"), ReportText.T("VÃ¡y", "Skirt"), ReportText.T("KhÃ´ng rÃµ", "Unknown") });
            cbxHat.Items.AddRange(new object[] { "", ReportText.T("CÃ³", "Yes"), ReportText.T("KhÃ´ng", "No") });
            cbxBag.Items.AddRange(new object[] { "", ReportText.T("CÃ³", "Yes"), ReportText.T("KhÃ´ng", "No") });
            cbxSapXep.Items.AddRange(new object[] { ReportText.T("Má»›i nháº¥t", "Newest first"), ReportText.T("CÅ© nháº¥t", "Oldest first") });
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
                // sá»‘ dÃ²ng má»—i trang theo cáº¥u hÃ¬nh; >= 10.000.000 thÃ¬ áº©n pager, láº¥y tá»‘i Ä‘a 10.000
                pageRows = AppState.configs.soBanGhiPhanTrang;
                if (pageRows >= 10000000)
                {
                    pager.Visible = false;
                    pageRows = 10000;
                }
                pager.PageSize = pageRows;
                lblTotal.Text = ReportText.T("Tá»•ng sá»‘: 0 báº£n ghi", "Total: 0 records");
                lblTongSo.Text = "";
                PermissionGuard.ApplyTo(this);   // áº©n nÃºt xuáº¥t dá»¯ liá»‡u náº¿u khÃ´ng cÃ³ quyá»n

                // camera theo id (No = id trong tbl_cameras)
                cbxCamera.Items.Clear();
                cbxCamera.Items.Add(ReportText.T("Táº¥t cáº£", "All"));
                foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                    cbxCamera.Items.Add(cam);
                cbxCamera.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lá»—i trong frmBCNguoiAnh_Load", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        // TÃªn camera theo cáº¥u hÃ¬nh tbl_cameras (giá»‘ng frmBCBienSo.TenCameraTheoCauHinh).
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
                case "female": return ReportText.T("Ná»¯", "Female");
                case "unknown": return ReportText.T("KhÃ´ng rÃµ", "Unknown");
                default: return code ?? "";
            }
        }

        internal static string NhapTop(string code)
        {
            switch (code)
            {
                case "short_sleeve": return ReportText.T("Ão tay ngáº¯n", "Short sleeve");
                case "long_sleeve": return ReportText.T("Ão tay dÃ i", "Long sleeve");
                case "jacket": return ReportText.T("Ão khoÃ¡c", "Jacket");
                case "unknown": return ReportText.T("KhÃ´ng rÃµ", "Unknown");
                default: return code ?? "";
            }
        }

        internal static string NhapBottom(string code)
        {
            switch (code)
            {
                case "shorts": return ReportText.T("Quáº§n ngáº¯n", "Shorts");
                case "pants": return ReportText.T("Quáº§n dÃ i", "Pants");
                case "skirt": return ReportText.T("VÃ¡y", "Skirt");
                case "unknown": return ReportText.T("KhÃ´ng rÃµ", "Unknown");
                default: return code ?? "";
            }
        }

        static string NhapCoKhong(bool v) { return v ? ReportText.T("CÃ³", "Yes") : ReportText.T("KhÃ´ng", "No"); }

        /// <summary>Camera Ä‘Ã£ chá»n (index > 0); tráº£ -1 náº¿u chá»n "Táº¥t cáº£".</summary>
        int CameraIdChon()
        {
            if (cbxCamera.SelectedIndex <= 0) return -1;
            var cam = cbxCamera.SelectedItem as CameraItem;
            return cam != null ? cam.No : -1;
        }

        /// <summary>CÃ¢u truy váº¥n theo Ä‘iá»u kiá»‡n Ä‘ang chá»n (chá»¥p giÃ¡ trá»‹ lÃºc gá»i, dÃ¹ng láº¡i cho má»i trang vÃ  xuáº¥t file).</summary>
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
                MessageBox.Show(this, ReportText.T("Thá»i gian báº¯t Ä‘áº§u pháº£i trÆ°á»›c thá»i gian káº¿t thÃºc.", "Start time must be before end time."), ReportText.T("BÃ¡o cÃ¡o", "Report"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lá»—i trong btnFind_Click", ex);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lá»—i trong pager_PageRequested", ex);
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
            lblTotal.Text = ReportText.T("Tá»•ng sá»‘: ", "Total: ") + total.ToString("#,##0", ReportText.Vi) + ReportText.T(" báº£n ghi", " records");
            lblTongSo.Text = total > 0
                ? ReportText.T("TÃ¬m tháº¥y ", "Found ") + total.ToString("#,##0", ReportText.Vi) + ReportText.T(" áº£nh ngÆ°á»i", " person photos")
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
                        source.GetPage(0, 1);   // Ä‘á»ƒ láº¥y tá»•ng sá»‘ khá»›p
                        total = source.Total;
                    });
                }
                await ReportExport.SaveEventList(this, format, ReportTemplate.FileName(true, "Nguoi"), total,
                    limit => BuildExportTable(source, limit));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lá»—i trong ExportImages", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
            finally
            {
                btnExport.Enabled = true;
            }
        }

        ReportTable BuildExportTable(ParEventSearch search, int? limit)
        {
            // Xuáº¥t theo chunk 1000: ParEventSearch khÃ´ng cÃ³ ReadAll, láº·p GetPage tá»›i háº¿t Total (hoáº·c giá»›i háº¡n).
            var rows = new List<ReportRow>();
            if (search == null) return ReportTemplate.Build(ReportTemplate.Title(true, ReportText.T("NgÆ°á»i", "Person")), ReportText.T("NgÆ°á»i", "Person"),
                ReportTemplate.Conditions(rangeFrom, rangeTo, ReportText.T("NgÆ°á»i", "Person"), cameraFilter),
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
            string type = ReportText.T("NgÆ°á»i", "Person");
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
    /// Má»™t Ã´ áº£nh ngÆ°á»i trong flpDoiChieu, theo máº«u panelBienSo: áº£nh trÃªn ná»n xÃ¡m (125x97),
    /// dÆ°á»›i lÃ  dÃ²ng tiÃªu Ä‘á» (giá»›i tÃ­nh + trang phá»¥c) vÃ  dÃ²ng thÃ´ng tin (camera + giá»).
    /// Nháº¥p Ä‘Ãºp má»Ÿ XemAnhNguoi Ä‘á»ƒ xem áº£nh lá»›n.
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

        /// <summary>GÃ¡n dá»¯ liá»‡u sá»± kiá»‡n: náº¡p áº£nh qua ImageService.LoadAnh (localReport dÃ¹ng Ä‘Æ°á»ng dáº«n trá»±c tiáº¿p,
        /// ngÆ°á»£c láº¡i chuyá»ƒn sang link máº¡ng). áº¢nh crop rá»—ng thÃ¬ dÃ¹ng áº£nh gá»‘c.</summary>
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

    /// <summary>Form xem áº£nh lá»›n cá»§a má»™t sá»± kiá»‡n ngÆ°á»i: ZoomPictureBox (lÄƒn chuá»™t phÃ³ng to / kÃ©o di chuyá»ƒn,
    /// nhÆ° frmBCBienSo), náº¡p áº£nh qua ImageService.LoadAnh. Nháº­n sáºµn link áº£nh Ä‘Ã£ tÃ­nh.</summary>
    public class XemAnhNguoi : Form
    {
        readonly string url;

        public XemAnhNguoi(string url)
        {
            this.url = url;
            Text = ReportText.T("Xem áº£nh ngÆ°á»i", "View person photo");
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