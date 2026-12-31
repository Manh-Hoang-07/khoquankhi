using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SilverSea.Untilities;
using System.IO;
using System.Diagnostics;
using STM_CanhBao.Core;
using Win32 = STM_CanhBao.Core.Common.Win32;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Reports;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Services;


namespace STM_CanhBao.Forms.Reports.Security
{
    public partial class frmBaoCaoCanhBao : Form
    {
        // Configuration.logger
        //private static ILog Configuration.logger = LogManager.GetConfiguration.logger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private bool updatingPager;   // đang gán số trang bằng code thì bỏ qua ValueChanged

        // Pagination variables for TuKyThuat
        private List<DataRow> allTuKyThuatData = new List<DataRow>();
        private int currentPageTuKyThuat = 1;
        private int pageSizeTuKyThuat = 50;
        private int totalPagesTuKyThuat = 1;

        // Pagination variables for MayTinh
        private List<DataRow> allMayTinhData = new List<DataRow>();
        private int currentPageMayTinh = 1;
        private int pageSizeMayTinh = 50;
        private int totalPagesMayTinh = 1;

        public frmBaoCaoCanhBao()
        {
            InitializeComponent();
            cbxReportType.SelectedIndex = 0;
            cbxMonth.SelectedIndex = DateTime.Now.Month - 1;
            cbxYear.Items.Add(DateTime.Now.Year);
            cbxYear.Items.Add(DateTime.Now.AddYears(-1).Year);
            cbxYear.Items.Add(DateTime.Now.AddYears(-2).Year);
            cbxYear.Items.Add(DateTime.Now.AddYears(-3).Year);
            cbxYear.SelectedIndex = 0;
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            PrintDGV_Direct_ThongKe.PrintTitle = "THỐNG KÊ SỰ KIỆN CẢNH BÁO";

            PrintDGV_Direct_ThongKe.PrintTitleDetail1 = printTitle1;
            PrintDGV_Direct_ThongKe.PrintTitleDetail2 = printTitle2; 

            PrintDGV_Direct_ThongKe.PrintTongXe = lblResult.Text;
            PrintDGV_Direct_ThongKe.IsLandscape = false;
            PrintDGV_Direct_ThongKe.FitToPageWidth = true;
            PrintDGV_Direct_ThongKe.HeaderHeight = 45;
            PrintDGV_Direct_ThongKe.DisplayPrintOption = false;
            PrintDGV_Direct_ThongKe.PrintDateTime = true;
            // true: mở Print Preview để xem trước; trước đây truyền false
            // nên bấm "Xem trước" lại nhảy thẳng tới hộp thoại in.
            PrintDGV_Direct_ThongKe.Print(dataGridViewTuKyThuat, true);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportDGV.PrintTitle = "THỐNG KÊ SỰ KIỆN CẢNH BÁO";
            ExportDGV.PrintTitleDetail1 = printTitle1;
            ExportDGV.PrintTitleDetail2 = printTitle2;
            ExportDGV.IsLanscape = false;
            PrintDGV_Direct_ThongKe.FitToPageWidth = true;
            //ExportDGV.ZoomSize = 90;
            ExportDGV.HeaderHeight = 45;
            ExportDGV.DisplayPrintOption = false;
            ExportDGV.FastExport = true;

            ExportDGV.Export(dataGridViewTuKyThuat);
            ExportDGV.Export(dataGridViewMayTinh);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                saveDialog.FileName = "BaoCaoCanhBao_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToExcel(saveDialog.FileName);
                    MessageBox.Show("Xuất Excel thành công! Bạn có thể mở file CSV bằng Excel.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnExportExcel_Click", ex);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                // Không còn SaveFileDialog: ExportToPDF bỏ qua fileName và in
                // qua hộp thoại in, nên hộp thoại chọn file chỉ tạo ra ảo
                // giác "đã lưu thành công" trong khi file chưa hề tồn tại.
                ExportToPDF();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất PDF: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnExportPDF_Click", ex);
            }
        }

        private void ExportToExcel(string fileName)
        {
            // Xuất CSV đơn giản - Excel có thể mở CSV file
            using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
            {
                // Write BOM for UTF-8 để Excel nhận diện encoding
                sw.Write('\uFEFF');
                
                // Export TuKyThuat data
                if (chkBaoCaoTuKyThuat.Checked && allTuKyThuatData.Count > 0)
                {
                    sw.WriteLine("TỦ KỸ THUẬT");
                    sw.WriteLine("STT\tNGÀY GIỜ\tTỦ KỸ THUẬT\tVỊ TRÍ\tCẢNH BÁO BỘ BÁO ĐỘNG\tCHI TIẾT CB BỘ BÁO ĐỘNG\tCẢNH BÁO IP\tCHI TIẾT CẢNH BÁO IP");
                    
                    for (int i = 0; i < allTuKyThuatData.Count; i++)
                    {
                        DataRow dtr = allTuKyThuatData[i];
                        bool CanhBaoBaoDong = Convert.ToBoolean(dtr["is_alarm_unit_alert"].ToString());
                        string CanhBaoBaoDongString = CanhBaoBaoDong ? "Lỗi nguồn" : "";
                        bool CanhBaoIP = Convert.ToBoolean(dtr["is_ip_alert"].ToString());
                        string CanhBaoIPString = CanhBaoIP ? "Lỗi IP" : "";
                        int matu = Convert.ToInt16(dtr["cabinet_code"].ToString());
                        string tenTuKyThuat = "Tủ kỹ thuật " + matu.ToString();
                        
                        sw.WriteLine(string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}",
                            (i + 1).ToString(),
                            Convert.ToDateTime(dtr["alert_time"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"),
                            tenTuKyThuat,
                            dtr["location"].ToString(),
                            CanhBaoBaoDongString,
                            dtr["alarm_unit_alert_reason"].ToString(),
                            CanhBaoIPString,
                            dtr["ip_alert_reason"].ToString()));
                    }
                    sw.WriteLine();
                }
                
                // Export MayTinh data
                if (chkBaoCaoMayTinhGiamSat.Checked && allMayTinhData.Count > 0)
                {
                    sw.WriteLine("MÁY TÍNH GIÁM SÁT");
                    sw.WriteLine("STT\tNGÀY GIỜ\tMÃ SỐ\tTÊN MÁY TÍNH\tCẢNH BÁO PHẦN CỨNG\tCHI TIẾT CB PHẦN CỨNG\tCẢNH BÁO PHẦN MỀM\tCHI TIẾT CB PHẦN MỀM");
                    
                    for (int i = 0; i < allMayTinhData.Count; i++)
                    {
                        DataRow dtr = allMayTinhData[i];
                        bool CanhBaoPhanCung = Convert.ToBoolean(dtr["is_hardware_alert"].ToString());
                        string CanhBaoPhanCungString = CanhBaoPhanCung ? "Cảnh báo phần cứng" : "";
                        bool CanhBaoPhanMem = Convert.ToBoolean(dtr["is_software_alert"].ToString());
                        string CanhBaoPhanMemString = CanhBaoPhanMem ? "Cảnh báo phần mềm" : "";
                        int maSo = Convert.ToInt16(dtr["computer_code"].ToString());
                        string maSoString = "Máy tính " + maSo.ToString();
                        
                        sw.WriteLine(string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}",
                            (i + 1).ToString(),
                            Convert.ToDateTime(dtr["alert_time"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"),
                            maSoString,
                            dtr["computer_name"].ToString(),
                            CanhBaoPhanCungString,
                            dtr["hardware_alert_reason"].ToString(),
                            CanhBaoPhanMemString,
                            dtr["software_alert_reason"].ToString()));
                    }
                }
            }
        }

        private void ExportToPDF()
        {
            // "Xuất PDF" hiện tại không dùng thư viện PDF: in qua hộp thoại
            // in, người dùng tự chọn máy in "Microsoft Print to PDF".
            // Chỉ in grid nào đang được chọn và có dữ liệu (khớp với
            // ExportToExcel); trước đây in cả 2 grid bất kể checkbox và
            // dữ liệu rỗng, nên in ra trang trắng/thừa.
            try
            {
                PrintDGV_Direct_ThongKe.PrintTitle = "THỐNG KÊ SỰ KIỆN CẢNH BÁO";
                PrintDGV_Direct_ThongKe.PrintTitleDetail1 = printTitle1;
                PrintDGV_Direct_ThongKe.PrintTitleDetail2 = printTitle2;
                PrintDGV_Direct_ThongKe.PrintTongXe = lblResult.Text;
                PrintDGV_Direct_ThongKe.IsLandscape = false;
                PrintDGV_Direct_ThongKe.FitToPageWidth = true;
                PrintDGV_Direct_ThongKe.HeaderHeight = 45;
                PrintDGV_Direct_ThongKe.DisplayPrintOption = false;
                PrintDGV_Direct_ThongKe.PrintDateTime = true;

                if (!chkBaoCaoTuKyThuat.Checked && !chkBaoCaoMayTinhGiamSat.Checked)
                {
                    MessageBox.Show("Chưa chọn báo cáo nào để xuất.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (allTuKyThuatData.Count == 0 && allMayTinhData.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show("Vui lòng chọn 'Microsoft Print to PDF' trong hộp thoại in để xuất file PDF.",
                    "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Trang hiện tại của grid chỉ chứa pageSize dòng (50), nên
                // in trực tiếp grid sẽ thiếu dữ liệu. Dùng bản dữ liệu đầy
                // đủ nếu có; nếu không thì in grid đang hiển thị.
                if (chkBaoCaoTuKyThuat.Checked && allTuKyThuatData.Count > 0)
                    PrintDGV_Direct_ThongKe.Print(dataGridViewTuKyThuat, false);
                if (chkBaoCaoMayTinhGiamSat.Checked && allMayTinhData.Count > 0)
                    PrintDGV_Direct_ThongKe.Print(dataGridViewMayTinh, false);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void frmRevenuesReports_Load(object sender, EventArgs e)
        {
            //FullScreen(); // Uncomment this line if you want to start in fullscreen mode
            cbxReportType.SelectedIndex = 0;
            cbxOrderTuKyThuat.SelectedIndex = 0;
            cbxOrderMayTinhGiamSat.SelectedIndex = 0;

            // Chỉ nạp khi danh sách còn trống; nếu nạp lại ở đây thì Clear() sẽ thay
            // các object đang được các control ở màn hình chính giữ tham chiếu (queue MQTT
            // bị đứt -> sau 1 phút không có bản tin, trạng thái trên màn hình chính reset về NA).
            if (CabinetService.tuKyThuats.Count == 0)
                CabinetService.LoadTuKyThuat();
            if (ComputerService.mayTinhs.Count == 0)
                ComputerService.LoadMayTinhGiamSat();

            cbxTuKyThuat.Items.Add("Tất cả");
            for (int i = 0; i < CabinetService.tuKyThuats.Count; i++)
            {
                cbxTuKyThuat.Items.Add(CabinetService.tuKyThuats[i].ViTri);
            }
            cbxTuKyThuat.SelectedIndex = 0;

            cbxMayTinhGiamSat.Items.Add("Tất cả");
            for (int i = 0; i < ComputerService.mayTinhs.Count; i++)
            {
                cbxMayTinhGiamSat.Items.Add(ComputerService.mayTinhs[i].TenMayTinh);
            }
            cbxMayTinhGiamSat.SelectedIndex = 0;

            // Chỉ bật WrapMode và AutoSizeRowsMode khi hiển thị ít dòng để tối ưu hiệu suất
            // Sẽ được điều chỉnh động trong ApplyPagination khi hiển thị nhiều dòng
            dataGridViewTuKyThuat.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewTuKyThuat.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

            dataGridViewMayTinh.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewMayTinh.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

            // Initialize pagination controls
            InitializePaginationControls();
            
            // Setup resize handler to divide screen equally
            this.Resize += FrmBaoCaoCanhBao_Resize;
            AdjustLayoutForSplitScreen();
        }

        private void FrmBaoCaoCanhBao_Resize(object sender, EventArgs e)
        {
            AdjustLayoutForSplitScreen();
        }

        private void AdjustLayoutForSplitScreen()
        {
            if (this.WindowState == FormWindowState.Minimized)
                return;

            try
            {
                // Với SplitContainer, chỉ cần đảm bảo splitter ở giữa để chia đều 2 bảng
                if (splitContainer1 != null && splitContainer1.Height > 0)
                {
                    // Đặt splitter ở giữa để chia đều 2 panel
                    // Trừ đi chiều cao của splitter bar (khoảng 4-5px)
                    int splitterBarHeight = 4;
                    int availableHeight = splitContainer1.Height - splitterBarHeight;
                    splitContainer1.SplitterDistance = availableHeight / 2;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Error adjusting layout", ex);
            }
        }

        private void InitializePaginationControls()
        {
            // TuKyThuat pagination
            cbxPageSizeTuKyThuat.Items.AddRange(new object[] { "20", "50", "100", "200", "10000", "20000" });
            cbxPageSizeTuKyThuat.SelectedIndex = 1; // Default 50
            btnPrevTuKyThuat.Click += btnPrevTuKyThuat_Click;
            btnNextTuKyThuat.Click += btnNextTuKyThuat_Click;
            cbxPageSizeTuKyThuat.SelectedIndexChanged += cbxPageSizeTuKyThuat_SelectedIndexChanged;
            UpdatePaginationControlsTuKyThuat();

            // MayTinh pagination
            cbxPageSizeMayTinh.Items.AddRange(new object[] { "20", "50", "100", "200", "10000", "20000" });
            cbxPageSizeMayTinh.SelectedIndex = 1; // Default 50
            btnPrevMayTinh.Click += btnPrevMayTinh_Click;
            btnNextMayTinh.Click += btnNextMayTinh_Click;
            cbxPageSizeMayTinh.SelectedIndexChanged += cbxPageSizeMayTinh_SelectedIndexChanged;
            UpdatePaginationControlsMayTinh();
        }

        // Full screen
        private void FullScreen()
        {
            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Win32.SetWinFullScreen(this.Handle, 0, 0);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string printTitle1 = "";
        private string printTitle2 = "";
        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
                btnRunReport.Enabled = false;
                btnRunReport.Text = "Đang tải...";
                
                dataGridViewTuKyThuat.Rows.Clear();
                dataGridViewMayTinh.Rows.Clear();
                lblResult.Text = "";
                DateTime dateFrom = DateTime.Now;
                DateTime dateTo = DateTime.Now;

                string textMonth = "";
                //chọn tìm kiếm theo ngày
                if (cbxReportType.SelectedIndex == 0)
                {
                    dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + "00:00:00");
                    dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + "23:59:59");
                    printTitle1 = "Từ ngày: " + dateFrom.ToString("dd/MM/yyyy") + " đến ngày: " + dateTo.ToString("dd/MM/yyyy");
                }
                // tìm kiếm theo tháng
                else if (cbxReportType.SelectedIndex == 1)
                {
                    int month = Convert.ToInt16(cbxMonth.Text);
                    int year = Convert.ToInt32(cbxYear.Text);
                    textMonth = "Tháng " + month.ToString() + " năm " + year.ToString();
                    printTitle1 = textMonth;
                    // find date Begin and End of month (because month 2 have 28 or 29 days, some month have 30 days and others have 31 days)
                    dateFrom = new DateTime(year, month, 1, 0, 0, 0);   // begin
                    dateTo = new DateTime(year, month, 1, 23, 59, 59);
                    dateTo = dateTo.AddMonths(1).AddDays(-1);           // end
                }

                if (dateTo > dateFrom)
                {
                    // Load data asynchronously
                    if(chkBaoCaoTuKyThuat.Checked)
                        await LoadTuKyThuatDataAsync(dateFrom, dateTo);
                    else
                    {
                        allTuKyThuatData.Clear();
                        currentPageTuKyThuat = 1;
                        totalPagesTuKyThuat = 1;
                    }
                    
                    if(chkBaoCaoMayTinhGiamSat.Checked)
                        await LoadMayTinhDataAsync(dateFrom, dateTo);
                    else
                    {
                        allMayTinhData.Clear();
                        currentPageMayTinh = 1;
                        totalPagesMayTinh = 1;
                    }

                    // Apply pagination after loading - always update both
                    ApplyPaginationTuKyThuat();
                    ApplyPaginationMayTinh();
                }
                else
                {
                    // Clear both if date range invalid
                    allTuKyThuatData.Clear();
                    allMayTinhData.Clear();
                    currentPageTuKyThuat = 1;
                    currentPageMayTinh = 1;
                    totalPagesTuKyThuat = 1;
                    totalPagesMayTinh = 1;
                    ApplyPaginationTuKyThuat();
                    ApplyPaginationMayTinh();
                }

                int totalRows = allTuKyThuatData.Count + allMayTinhData.Count;
                lblResult.Text = "Tổng số: " + totalRows.ToString();

                if (totalRows > 0)
                {
                    btnExport.Enabled = btnPrintPreview.Enabled = btnExportExcel.Enabled = btnExportPDF.Enabled = true;
                }
                else 
                {
                    btnExport.Enabled = btnPrintPreview.Enabled = btnExportExcel.Enabled = btnExportPDF.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnRunReport_Click", ex);
            }
            finally
            {
                btnRunReport.Enabled = true;
                btnRunReport.Text = "&Hiển thị báo cáo";
            }
        }
    

        private async Task LoadTuKyThuatDataAsync(DateTime dateFrom, DateTime dateTo)
        {
            // Get values from UI controls before entering Task.Run to avoid cross-thread issues
            int selectedTuKyThuatIndex = 0;
            string selectedTuKyThuatText = "";
            int selectedOrderIndex = 0;
            
            if (this.InvokeRequired)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    selectedTuKyThuatIndex = cbxTuKyThuat.SelectedIndex;
                    selectedTuKyThuatText = cbxTuKyThuat.Text;
                    selectedOrderIndex = cbxOrderTuKyThuat.SelectedIndex;
                });
            }
            else
            {
                selectedTuKyThuatIndex = cbxTuKyThuat.SelectedIndex;
                selectedTuKyThuatText = cbxTuKyThuat.Text;
                selectedOrderIndex = cbxOrderTuKyThuat.SelectedIndex;
            }

            await Task.Run(() =>
            {
                try
                {
                    long? cabinetId = null;
                    if (selectedTuKyThuatIndex > 0)
                    {
                        TuKyThuatObject tuKyThuat = CabinetService.tuKyThuats.GetTuKyThuatByViTri(selectedTuKyThuatText);
                        if (tuKyThuat != null)
                            cabinetId = tuKyThuat.ID;
                    }

                    // selectedOrderIndex == 1: sắp theo tủ kỹ thuật, ngược lại theo thời gian
                    DataTable dtTable = AppState.configs.Repo.CabinetAlerts.Search(dateFrom, dateTo, cabinetId, selectedOrderIndex == 1);
                    
                    this.Invoke((MethodInvoker)delegate
                    {
                        allTuKyThuatData.Clear();
                        if (dtTable != null && dtTable.Rows.Count > 0)
                        {
                            foreach (DataRow row in dtTable.Rows)
                            {
                                allTuKyThuatData.Add(row);
                            }
                        }
                        currentPageTuKyThuat = 1;
                        totalPagesTuKyThuat = (int)Math.Ceiling((double)allTuKyThuatData.Count / pageSizeTuKyThuat);
                        if (totalPagesTuKyThuat == 0) totalPagesTuKyThuat = 1;
                    });
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadTuKyThuatDataAsync", ex);
                    throw;
                }
            });
        }

        private void ApplyPaginationTuKyThuat()
        {
            // Tối ưu hiệu suất khi hiển thị nhiều dòng (>1000 rows)
            bool isLargeDataset = pageSizeTuKyThuat > 1000;
            
            if (isLargeDataset)
            {
                // Tắt các tính năng tốn tài nguyên khi hiển thị nhiều dòng
                dataGridViewTuKyThuat.SuspendLayout();
                dataGridViewTuKyThuat.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dataGridViewTuKyThuat.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                // Tắt DoubleBuffered để giảm memory usage
                typeof(DataGridView).InvokeMember("DoubleBuffered", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                    null, dataGridViewTuKyThuat, new object[] { false });
            }
            else
            {
                // Khôi phục lại các tính năng khi hiển thị ít dòng
                dataGridViewTuKyThuat.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
                dataGridViewTuKyThuat.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            
            try
            {
                dataGridViewTuKyThuat.Rows.Clear();
                
                if (allTuKyThuatData.Count == 0)
                {
                    UpdatePaginationControlsTuKyThuat();
                    return;
                }

                int startIndex = (currentPageTuKyThuat - 1) * pageSizeTuKyThuat;
                int endIndex = Math.Min(startIndex + pageSizeTuKyThuat, allTuKyThuatData.Count);
                
                // Tạo danh sách rows trước để tối ưu
                List<object[]> rowsToAdd = new List<object[]>();
                List<Color> rowColors = new List<Color>();
                
                Color backColor = Color.White;
                for (int i = startIndex; i < endIndex; i++)
                {
                    DataRow dtr = allTuKyThuatData[i];

                    bool CanhBaoBaoDong = Convert.ToBoolean(dtr["is_alarm_unit_alert"].ToString());
                    string CanhBaoBaoDongString = "";
                    if (CanhBaoBaoDong)
                        CanhBaoBaoDongString = "Lỗi nguồn";

                    bool CanhBaoIP = Convert.ToBoolean(dtr["is_ip_alert"].ToString());
                    string CanhBaoIPString = "";
                    if (CanhBaoIP)
                        CanhBaoIPString = "Lỗi IP";

                    int matu = Convert.ToInt16(dtr["cabinet_code"].ToString());
                    string tenTuKyThuat = "Tủ kỹ thuật " + matu.ToString();
                    int num = i + 1; // Số thứ tự từ đầu danh sách
                    
                    rowsToAdd.Add(new object[] {
                        num.ToString(), 
                        Convert.ToDateTime(dtr["alert_time"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"), 
                        tenTuKyThuat, 
                        dtr["location"].ToString(), 
                        CanhBaoBaoDongString, 
                        dtr["alarm_unit_alert_reason"].ToString(), 
                        CanhBaoIPString, 
                        dtr["ip_alert_reason"].ToString()
                    });

                    if ((i - startIndex) % 2 == 0)
                        backColor = Color.FromArgb(236, 242, 250);   // xanh nhạt, cùng màu dòng xen kẽ của các lưới khác
                    else
                        backColor = Color.White;
                    
                    rowColors.Add(backColor);
                }
                
                // Thêm tất cả rows cùng lúc để tối ưu
                for (int i = 0; i < rowsToAdd.Count; i++)
                {
                    int rowIndex = dataGridViewTuKyThuat.Rows.Add(rowsToAdd[i]);
                    dataGridViewTuKyThuat.Rows[rowIndex].DefaultCellStyle.BackColor = rowColors[i];
                }
            }
            finally
            {
                if (isLargeDataset)
                {
                    dataGridViewTuKyThuat.ResumeLayout();
                }
            }
            
            UpdatePaginationControlsTuKyThuat();
        }

        private void UpdatePaginationControlsTuKyThuat()
        {
            lblPageInfoTuKyThuat.Text = "Tổng số: " + allTuKyThuatData.Count.ToString("#,##0") + " bản ghi";

            updatingPager = true;
            numPageTuKyThuat.Maximum = Math.Max(1, totalPagesTuKyThuat);
            numPageTuKyThuat.Value = Math.Max(1, Math.Min(currentPageTuKyThuat, totalPagesTuKyThuat));
            updatingPager = false;
            lblPagesTuKyThuat.Text = "/ " + totalPagesTuKyThuat.ToString("#,##0");
            btnFirstTuKyThuat.Enabled = btnPrevTuKyThuat.Enabled = currentPageTuKyThuat > 1;
            btnNextTuKyThuat.Enabled = btnLastTuKyThuat.Enabled = currentPageTuKyThuat < totalPagesTuKyThuat;
            
            // Show/hide pagination panel based on data
            panelPaginationTuKyThuat.Visible = chkBaoCaoTuKyThuat.Checked;
            cbxPageSizeTuKyThuat.Enabled = allTuKyThuatData.Count > 0;
        }

        private async Task LoadMayTinhDataAsync(DateTime dateFrom, DateTime dateTo)
        {
            // Get values from UI controls before entering Task.Run to avoid cross-thread issues
            int selectedMayTinhIndex = 0;
            string selectedMayTinhText = "";
            int selectedOrderIndex = 0;
            
            if (this.InvokeRequired)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    selectedMayTinhIndex = cbxMayTinhGiamSat.SelectedIndex;
                    selectedMayTinhText = cbxMayTinhGiamSat.Text;
                    selectedOrderIndex = cbxOrderMayTinhGiamSat.SelectedIndex;
                });
            }
            else
            {
                selectedMayTinhIndex = cbxMayTinhGiamSat.SelectedIndex;
                selectedMayTinhText = cbxMayTinhGiamSat.Text;
                selectedOrderIndex = cbxOrderMayTinhGiamSat.SelectedIndex;
            }

            await Task.Run(() =>
            {
                try
                {
                    int? computerCode = null;
                    if (selectedMayTinhIndex > 0)
                    {
                        MayTinhObject mayTinhGiamSat = ComputerService.mayTinhs.GetMayTinhByTenMayTinh(selectedMayTinhText);
                        if (mayTinhGiamSat != null)
                            computerCode = mayTinhGiamSat.MaSo;
                    }

                    // selectedOrderIndex == 1: sắp theo máy tính, ngược lại theo thời gian
                    DataTable dtTable = AppState.configs.Repo.ComputerAlerts.Search(dateFrom, dateTo, computerCode, selectedOrderIndex == 1);
                    
                    this.Invoke((MethodInvoker)delegate
                    {
                        allMayTinhData.Clear();
                        if (dtTable != null && dtTable.Rows.Count > 0)
                        {
                            foreach (DataRow row in dtTable.Rows)
                            {
                                allMayTinhData.Add(row);
                            }
                        }
                        currentPageMayTinh = 1;
                        totalPagesMayTinh = (int)Math.Ceiling((double)allMayTinhData.Count / pageSizeMayTinh);
                        if (totalPagesMayTinh == 0) totalPagesMayTinh = 1;
                    });
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadMayTinhDataAsync", ex);
                    throw;
                }
            });
        }

        private void ApplyPaginationMayTinh()
        {
            // Tối ưu hiệu suất khi hiển thị nhiều dòng (>1000 rows)
            bool isLargeDataset = pageSizeMayTinh > 1000;
            
            if (isLargeDataset)
            {
                // Tắt các tính năng tốn tài nguyên khi hiển thị nhiều dòng
                dataGridViewMayTinh.SuspendLayout();
                dataGridViewMayTinh.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dataGridViewMayTinh.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                // Tắt DoubleBuffered để giảm memory usage
                typeof(DataGridView).InvokeMember("DoubleBuffered", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                    null, dataGridViewMayTinh, new object[] { false });
            }
            else
            {
                // Khôi phục lại các tính năng khi hiển thị ít dòng
                dataGridViewMayTinh.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
                dataGridViewMayTinh.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            
            try
            {
                dataGridViewMayTinh.Rows.Clear();
                
                if (allMayTinhData.Count == 0)
                {
                    UpdatePaginationControlsMayTinh();
                    return;
                }

                int startIndex = (currentPageMayTinh - 1) * pageSizeMayTinh;
                int endIndex = Math.Min(startIndex + pageSizeMayTinh, allMayTinhData.Count);
                
                // Tạo danh sách rows trước để tối ưu
                List<object[]> rowsToAdd = new List<object[]>();
                List<Color> rowColors = new List<Color>();
                
                Color backColor = Color.White;
                for (int i = startIndex; i < endIndex; i++)
                {
                    DataRow dtr = allMayTinhData[i];

                    bool CanhBaoPhanCung = Convert.ToBoolean(dtr["is_hardware_alert"].ToString());
                    string CanhBaoPhanCungString = "";
                    if (CanhBaoPhanCung)
                        CanhBaoPhanCungString = "Cảnh báo phần cứng";

                    bool CanhBaoPhanMem = Convert.ToBoolean(dtr["is_software_alert"].ToString());
                    string CanhBaoPhanMemString = "";
                    if (CanhBaoPhanMem)
                        CanhBaoPhanMemString = "Cảnh báo phần mềm";

                    int maSo = Convert.ToInt16(dtr["computer_code"].ToString());
                    string maSoString = "Máy tính " + maSo.ToString();
                    int num = i + 1; // Số thứ tự từ đầu danh sách
                    
                    rowsToAdd.Add(new object[] {
                        num.ToString(), 
                        Convert.ToDateTime(dtr["alert_time"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"), 
                        maSoString, 
                        dtr["computer_name"].ToString(), 
                        CanhBaoPhanCungString, 
                        dtr["hardware_alert_reason"].ToString(), 
                        CanhBaoPhanMemString, 
                        dtr["software_alert_reason"].ToString()
                    });

                    if ((i - startIndex) % 2 == 0)
                        backColor = Color.FromArgb(236, 242, 250);   // xanh nhạt, cùng màu dòng xen kẽ của các lưới khác
                    else
                        backColor = Color.White;
                    
                    rowColors.Add(backColor);
                }
                
                // Thêm tất cả rows cùng lúc để tối ưu
                for (int i = 0; i < rowsToAdd.Count; i++)
                {
                    int rowIndex = dataGridViewMayTinh.Rows.Add(rowsToAdd[i]);
                    dataGridViewMayTinh.Rows[rowIndex].DefaultCellStyle.BackColor = rowColors[i];
                }
            }
            finally
            {
                if (isLargeDataset)
                {
                    dataGridViewMayTinh.ResumeLayout();
                }
            }
            
            UpdatePaginationControlsMayTinh();
        }

        private void UpdatePaginationControlsMayTinh()
        {
            lblPageInfoMayTinh.Text = "Tổng số: " + allMayTinhData.Count.ToString("#,##0") + " bản ghi";

            updatingPager = true;
            numPageMayTinh.Maximum = Math.Max(1, totalPagesMayTinh);
            numPageMayTinh.Value = Math.Max(1, Math.Min(currentPageMayTinh, totalPagesMayTinh));
            updatingPager = false;
            lblPagesMayTinh.Text = "/ " + totalPagesMayTinh.ToString("#,##0");
            btnFirstMayTinh.Enabled = btnPrevMayTinh.Enabled = currentPageMayTinh > 1;
            btnNextMayTinh.Enabled = btnLastMayTinh.Enabled = currentPageMayTinh < totalPagesMayTinh;
            
            // Show/hide pagination panel based on data
            panelPaginationMayTinh.Visible = chkBaoCaoMayTinhGiamSat.Checked;
            cbxPageSizeMayTinh.Enabled = allMayTinhData.Count > 0;
        }

        private void cbxReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxReportType.SelectedIndex == 0)  // folow Date
            {
                labelDateFrom.Enabled = true;
                dtpDateFrom.Enabled = true;
                labelDateTo.Enabled = true;
                dtpDateTo.Enabled = true;
                labelMonth.Enabled = false;
                cbxMonth.Enabled = false;
                labelYear.Enabled = false;
                cbxYear.Enabled = false;
                //panelLoiViPham.Enabled = true;
                dataGridViewTuKyThuat.Rows.Clear();
            }
            else if (cbxReportType.SelectedIndex == 1)  // folow Month
            {
                labelDateFrom.Enabled = false;
                dtpDateFrom.Enabled = false;
                labelDateTo.Enabled = false;
                dtpDateTo.Enabled = false;
                labelMonth.Enabled = true;
                cbxMonth.Enabled = true;
                labelYear.Enabled = true;
                cbxYear.Enabled = true;
                //panelLoiViPham.Enabled = true;
                dataGridViewTuKyThuat.Rows.Clear();
            }
            else if (cbxReportType.SelectedIndex == 2)  // folow Year
            {
                labelDateFrom.Enabled = false;
                dtpDateFrom.Enabled = false;
                labelDateTo.Enabled = false;
                dtpDateTo.Enabled = false;
                labelMonth.Enabled = false;
                cbxMonth.Enabled = false;
                labelYear.Enabled = true;
                cbxYear.Enabled = true;
                //panelLoiViPham.Enabled = false;
                cbxTuKyThuat.SelectedIndex = 0;
                cbxOrderTuKyThuat.SelectedIndex = 0;
                dataGridViewTuKyThuat.Rows.Clear();
            }
        }

        private void frmSummaryReports_FormClosing(object sender, FormClosingEventArgs e)
        {
            //this.Close();
        }

        // Nút chọn nhanh thời gian (giống báo cáo Avigilon): chuyển về báo cáo theo ngày và đặt khoảng từ - đến
        private void btnQuick_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            DateTime from = today, to = today;
            switch (Convert.ToString(((Button)sender).Tag))
            {
                case "yesterday": from = to = today.AddDays(-1); break;
                case "last7": from = today.AddDays(-6); break;
                case "month": from = new DateTime(today.Year, today.Month, 1); break;
            }
            if (cbxReportType.SelectedIndex != 0) cbxReportType.SelectedIndex = 0;
            dtpDateFrom.Value = from;
            dtpDateTo.Value = to;
        }

        private void cbxDisplay_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void labelDateFrom_Click(object sender, EventArgs e)
        {

        }

        private void labelYear_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        // Chỉ hiện bảng của báo cáo được tích; bỏ tích thì ẩn cả khối, bảng còn lại chiếm hết chỗ
        private void UpdateReportPanels()
        {
            bool showCabinet = chkBaoCaoTuKyThuat.Checked;
            bool showMachine = chkBaoCaoMayTinhGiamSat.Checked;
            splitContainer1.Visible = showCabinet || showMachine;
            if (!splitContainer1.Visible) return;
            splitContainer1.Panel1Collapsed = !showCabinet;
            splitContainer1.Panel2Collapsed = !showMachine;
            if (showCabinet && showMachine) AdjustLayoutForSplitScreen();
        }

        private void chkBaoCaoTuKyThuat_CheckedChanged(object sender, EventArgs e)
        {
            UpdateReportPanels();
            dataGridViewTuKyThuat.Enabled = chkBaoCaoTuKyThuat.Checked;
            panelPaginationTuKyThuat.Visible = chkBaoCaoTuKyThuat.Checked;
            if (!chkBaoCaoTuKyThuat.Checked)
            {
                dataGridViewTuKyThuat.Rows.Clear();
                allTuKyThuatData.Clear();
                currentPageTuKyThuat = 1;
                totalPagesTuKyThuat = 1;
                UpdatePaginationControlsTuKyThuat();
            }
        }

        private void chkBaoCaoMayTinhGiamSat_CheckedChanged(object sender, EventArgs e)
        {
            UpdateReportPanels();
            dataGridViewMayTinh.Enabled = chkBaoCaoMayTinhGiamSat.Checked;
            panelPaginationMayTinh.Visible = chkBaoCaoMayTinhGiamSat.Checked;
            if (!chkBaoCaoMayTinhGiamSat.Checked)
            {
                dataGridViewMayTinh.Rows.Clear();
                allMayTinhData.Clear();
                currentPageMayTinh = 1;
                totalPagesMayTinh = 1;
                UpdatePaginationControlsMayTinh();
            }
        }

        // Pagination event handlers for TuKyThuat
        private void GoToPageTuKyThuat(int page)
        {
            page = Math.Max(1, Math.Min(page, totalPagesTuKyThuat));
            if (page == currentPageTuKyThuat) return;
            currentPageTuKyThuat = page;
            ApplyPaginationTuKyThuat();
        }

        private void btnFirstTuKyThuat_Click(object sender, EventArgs e) { GoToPageTuKyThuat(1); }
        private void btnLastTuKyThuat_Click(object sender, EventArgs e) { GoToPageTuKyThuat(totalPagesTuKyThuat); }
        private void numPageTuKyThuat_ValueChanged(object sender, EventArgs e) { if (!updatingPager) GoToPageTuKyThuat((int)numPageTuKyThuat.Value); }

        private void btnPrevTuKyThuat_Click(object sender, EventArgs e)
        {
            if (currentPageTuKyThuat > 1)
            {
                currentPageTuKyThuat--;
                ApplyPaginationTuKyThuat();
            }
        }

        private void btnNextTuKyThuat_Click(object sender, EventArgs e)
        {
            if (currentPageTuKyThuat < totalPagesTuKyThuat)
            {
                currentPageTuKyThuat++;
                ApplyPaginationTuKyThuat();
            }
        }

        private void cbxPageSizeTuKyThuat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxPageSizeTuKyThuat.SelectedItem != null)
            {
                pageSizeTuKyThuat = Convert.ToInt32(cbxPageSizeTuKyThuat.SelectedItem);
                currentPageTuKyThuat = 1;
                totalPagesTuKyThuat = (int)Math.Ceiling((double)allTuKyThuatData.Count / pageSizeTuKyThuat);
                if (totalPagesTuKyThuat == 0) totalPagesTuKyThuat = 1;
                ApplyPaginationTuKyThuat();
            }
        }

        // Pagination event handlers for MayTinh
        private void GoToPageMayTinh(int page)
        {
            page = Math.Max(1, Math.Min(page, totalPagesMayTinh));
            if (page == currentPageMayTinh) return;
            currentPageMayTinh = page;
            ApplyPaginationMayTinh();
        }

        private void btnFirstMayTinh_Click(object sender, EventArgs e) { GoToPageMayTinh(1); }
        private void btnLastMayTinh_Click(object sender, EventArgs e) { GoToPageMayTinh(totalPagesMayTinh); }
        private void numPageMayTinh_ValueChanged(object sender, EventArgs e) { if (!updatingPager) GoToPageMayTinh((int)numPageMayTinh.Value); }

        private void btnPrevMayTinh_Click(object sender, EventArgs e)
        {
            if (currentPageMayTinh > 1)
            {
                currentPageMayTinh--;
                ApplyPaginationMayTinh();
            }
        }

        private void btnNextMayTinh_Click(object sender, EventArgs e)
        {
            if (currentPageMayTinh < totalPagesMayTinh)
            {
                currentPageMayTinh++;
                ApplyPaginationMayTinh();
            }
        }

        private void cbxPageSizeMayTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxPageSizeMayTinh.SelectedItem != null)
            {
                pageSizeMayTinh = Convert.ToInt32(cbxPageSizeMayTinh.SelectedItem);
                currentPageMayTinh = 1;
                totalPagesMayTinh = (int)Math.Ceiling((double)allMayTinhData.Count / pageSizeMayTinh);
                if (totalPagesMayTinh == 0) totalPagesMayTinh = 1;
                ApplyPaginationMayTinh();
            }
        }
    }
}
