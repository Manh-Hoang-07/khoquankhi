using SilverSea.Untilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.Domain;
using Win32 = STM_KhaiThac_AnNinh.Core.Win32;

namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    public partial class frmBaoCaoCanhBao : Form
    {
        public frmBaoCaoCanhBao()
        {
            InitializeComponent();
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền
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
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            PrintDGV_Direct_ThongKe.PrintTitle = Lang.T("THỐNG KÊ SỰ KIỆN CẢNH BÁO");

            PrintDGV_Direct_ThongKe.PrintTitleDetail1 = printTitle1;
            PrintDGV_Direct_ThongKe.PrintTitleDetail2 = printTitle2;

            PrintDGV_Direct_ThongKe.PrintTongXe = lblResult.Text;
            PrintDGV_Direct_ThongKe.IsLandscape = false;
            PrintDGV_Direct_ThongKe.FitToPageWidth = true;
            PrintDGV_Direct_ThongKe.HeaderHeight = 45;
            PrintDGV_Direct_ThongKe.DisplayPrintOption = false;
            PrintDGV_Direct_ThongKe.PrintDateTime = true;
            PrintDGV_Direct_ThongKe.Print(dataGridViewTuKyThuat, false);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            ExportDGV.PrintTitle = Lang.T("THỐNG KÊ SỰ KIỆN CẢNH BÁO");
            ExportDGV.PrintTitleDetail1 = printTitle1;
            ExportDGV.PrintTitleDetail2 = printTitle2;
            ExportDGV.IsLanscape = false;
            PrintDGV_Direct_ThongKe.FitToPageWidth = true;
            ExportDGV.HeaderHeight = 45;
            ExportDGV.DisplayPrintOption = false;
            ExportDGV.FastExport = true;

            ExportDGV.Export(dataGridViewTuKyThuat);
        }

        private void frmRevenuesReports_Load(object sender, EventArgs e)
        {
            cbxReportType.SelectedIndex = 0;
            cbxOrderTuKyThuat.SelectedIndex = 0;
            cbxOrderMayTinhGiamSat.SelectedIndex = 0;

            AppState.configs.LoadTuKyThuat();
            AppState.configs.LoadMayTinhGiamSat();

            cbxTuKyThuat.Items.Add(Lang.T("Tất cả"));
            for (int i = 0; i < AppState.configs.tuKyThuats.Count; i++)
            {
                cbxTuKyThuat.Items.Add(AppState.configs.tuKyThuats[i].ViTri);
            }
            cbxTuKyThuat.SelectedIndex = 0;

            cbxMayTinhGiamSat.Items.Add(Lang.T("Tất cả"));
            for (int i = 0; i < AppState.configs.mayTinhs.Count; i++)
            {
                cbxMayTinhGiamSat.Items.Add(AppState.configs.mayTinhs[i].TenMayTinh);
            }
            cbxMayTinhGiamSat.SelectedIndex = 0;

            dataGridViewTuKyThuat.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewTuKyThuat.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dataGridViewTuKyThuat.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang

            dataGridViewMayTinh.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewMayTinh.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dataGridViewMayTinh.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang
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
        private void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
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
                }
                // tìm kiếm theo tháng
                else if (cbxReportType.SelectedIndex == 1)
                {
                    int month = Convert.ToInt16(cbxMonth.Text);
                    int year = Convert.ToInt32(cbxYear.Text);
                    textMonth = Lang.T("Tháng ") + month.ToString() + Lang.T(" năm ") + year.ToString();
                    // find date Begin and End of month (because month 2 have 28 or 29 days, some month have 30 days and others have 31 days)
                    dateFrom = new DateTime(year, month, 1, 0, 0, 0);   // begin
                    dateTo = new DateTime(year, month, 1, 23, 59, 59);
                    dateTo = dateTo.AddMonths(1).AddDays(-1);           // end
                }

                if (dateTo > dateFrom)
                {
                    if (chkBaoCaoTuKyThuat.Checked)
                        BaoCaoCanhBaoTuKyThuat(dateFrom, dateTo);
                    if (chkBaoCaoMayTinhGiamSat.Checked)
                        BaoCaoCanhBaoMayTinhGiamSat(dateFrom, dateTo);

                }

                if (dataGridViewTuKyThuat.RowCount + dataGridViewMayTinh.RowCount > 0)
                {
                    btnExport.Enabled = btnPrintPreview.Enabled = true;
                }
                else btnExport.Enabled = btnPrintPreview.Enabled = false;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        private void BaoCaoCanhBaoTuKyThuat(DateTime dateFrom, DateTime dateTo)
        {
            // đổ dữ liệu một lượt: tạm tắt tự co dòng/cột trong lúc thêm dòng
            dataGridViewTuKyThuat.BulkUpdate(() => BaoCaoCanhBaoTuKyThuatCore(dateFrom, dateTo));
        }

        private void BaoCaoCanhBaoTuKyThuatCore(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                long? cabinetId = null;
                if (cbxTuKyThuat.SelectedIndex > 0)
                {
                    //lay du lieu tu ky thuat
                    TuKyThuatObject tuKyThuat = AppState.configs.tuKyThuats.GetTuKyThuatByViTri(cbxTuKyThuat.Text);
                    if (tuKyThuat != null)
                        cabinetId = tuKyThuat.ID;
                }
                DataTable dtTable = AppState.configs.Repo.CabinetAlerts.Search(dateFrom, dateTo, cabinetId, false);
                if (dtTable != null)
                {
                    int numRows = dtTable.Rows.Count;
                    if (numRows > 0)
                    {
                        Color backColor = Color.White;
                        for (int i = 0; i < numRows; i++)
                        {
                            DataRow dtr = dtTable.Rows[i];

                            bool CanhBaoBaoDong = Convert.ToBoolean(dtr["is_alarm_unit_alert"].ToString());
                            string CanhBaoBaoDongString = "";
                            if (CanhBaoBaoDong)
                                CanhBaoBaoDongString = Lang.T("Lỗi nguồn");

                            bool CanhBaoIP = Convert.ToBoolean(dtr["is_ip_alert"].ToString());
                            string CanhBaoIPString = "";
                            if (CanhBaoIP)
                                CanhBaoIPString = Lang.T("Lỗi IP");

                            int matu = Convert.ToInt16(dtr["cabinet_code"].ToString());
                            string tenTuKyThuat = Lang.T("Tủ kỹ thuật ") + matu.ToString();
                            int num = i + 1;
                            dataGridViewTuKyThuat.Rows.Add(num.ToString(), Convert.ToDateTime(dtr["alert_time"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"), tenTuKyThuat, dtr["location"].ToString(), CanhBaoBaoDongString, dtr["alarm_unit_alert_reason"].ToString(), CanhBaoIPString, dtr["ip_alert_reason"].ToString());

                            if (i % 2 == 0)
                                backColor = Color.Beige;
                            else
                                backColor = Color.White;

                            dataGridViewTuKyThuat.Rows[i].DefaultCellStyle.BackColor = backColor;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void BaoCaoCanhBaoMayTinhGiamSat(DateTime dateFrom, DateTime dateTo)
        {
            // đổ dữ liệu một lượt: tạm tắt tự co dòng/cột trong lúc thêm dòng
            dataGridViewMayTinh.BulkUpdate(() => BaoCaoCanhBaoMayTinhGiamSatCore(dateFrom, dateTo));
        }

        private void BaoCaoCanhBaoMayTinhGiamSatCore(DateTime dateFrom, DateTime dateTo)
        {
            try
            {

                int? computerCode = null;
                if (cbxMayTinhGiamSat.SelectedIndex > 0)
                {
                    MayTinhObject mayTinhGiamSat = AppState.configs.mayTinhs.GetMayTinhByTenMayTinh(cbxMayTinhGiamSat.Text);
                    if (mayTinhGiamSat != null)
                        computerCode = mayTinhGiamSat.MaSo;
                }
                DataTable dtTable = AppState.configs.Repo.ComputerAlerts.Search(dateFrom, dateTo, computerCode, false);
                if (dtTable != null)
                {
                    int numRows = dtTable.Rows.Count;
                    if (numRows > 0)
                    {
                        Color backColor = Color.White;
                        for (int i = 0; i < numRows; i++)
                        {
                            DataRow dtr = dtTable.Rows[i];

                            bool CanhBaoPhanCung = Convert.ToBoolean(dtr["is_hardware_alert"].ToString());
                            string CanhBaoPhanCungString = "";
                            if (CanhBaoPhanCung)
                                CanhBaoPhanCungString = Lang.T("Cảnh báo phần cứng");

                            bool CanhBaoPhanMem = Convert.ToBoolean(dtr["is_software_alert"].ToString());
                            string CanhBaoPhanMemString = "";
                            if (CanhBaoPhanMem)
                                CanhBaoPhanMemString = Lang.T("Cảnh báo phần mềm");

                            int maSo = Convert.ToInt16(dtr["computer_code"].ToString());
                            string maSoString = Lang.T("Máy tính ") + maSo.ToString();
                            int num = i + 1;
                            dataGridViewMayTinh.Rows.Add(num.ToString(), Convert.ToDateTime(dtr["alert_time"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"), maSoString, dtr["computer_name"].ToString(), CanhBaoPhanCungString, dtr["hardware_alert_reason"].ToString(), CanhBaoPhanMemString, dtr["software_alert_reason"].ToString());

                            if (i % 2 == 0)
                                backColor = Color.Beige;
                            else
                                backColor = Color.White;

                            dataGridViewMayTinh.Rows[i].DefaultCellStyle.BackColor = backColor;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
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
                cbxTuKyThuat.SelectedIndex = 0;
                cbxOrderTuKyThuat.SelectedIndex = 0;
                dataGridViewTuKyThuat.Rows.Clear();
            }
        }

        private void frmSummaryReports_FormClosing(object sender, FormClosingEventArgs e)
        {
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

        private void chkBaoCaoTuKyThuat_CheckedChanged(object sender, EventArgs e)
        {
            dataGridViewTuKyThuat.Enabled = chkBaoCaoTuKyThuat.Checked;
        }

        private void chkBaoCaoMayTinhGiamSat_CheckedChanged(object sender, EventArgs e)
        {
            dataGridViewMayTinh.Enabled = chkBaoCaoMayTinhGiamSat.Checked;
        }
    }
}
