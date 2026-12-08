using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SilverSea.Untilities;
using STM_KhaiThac_AnNinh.Core;
using Win32 = STM_KhaiThac_AnNinh.Core.Win32;

namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    public partial class frmBCLogHeThong : Form
    {
        public frmBCLogHeThong()
        {
            InitializeComponent();
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền


        }
        private void FullScreen()
        {
            dataGridView.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Win32.SetWinFullScreen(this.Handle, 0, 0);
        }
        private void frmBaoCaoLog_Load(object sender, EventArgs e)
        {

            dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang

            cbxBaoCao.SelectedIndex = 0;
            panelThangNam.Location = new Point(26, 61);
            panelThangNam.Visible = false;

            DateTime dateTime = AppState.configs.GetDateTimeFromServer();
            cbxYear.Items.Add(dateTime.Year);
            cbxYear.Items.Add(dateTime.Year - 1);
            cbxYear.Items.Add(dateTime.Year - 2);

            cbxMonth.SelectedIndex = dateTime.Month - 1;
            cbxYear.SelectedIndex = 0;
            if (dateTime.Month <= 3)
                cbxQuy.SelectedIndex = 0;
            else if (dateTime.Month <= 6)
                cbxQuy.SelectedIndex = 1;
            else if (dateTime.Month <= 9)
                cbxQuy.SelectedIndex = 2;
            else
                cbxQuy.SelectedIndex = 3;
        }
        private string printTitle1 = "";
        private string printTitle2 = "";

        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                DateTime dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

                if (cbxBaoCao.SelectedIndex == 1)//bao cao theo thang
                {
                    int month = Convert.ToInt16(cbxMonth.Text);
                    int year = Convert.ToInt32(cbxYear.Text);

                    // find date Begin and End of month (because month 2 have 28 or 29 days, some month have 30 days and others have 31 days)
                    dateFrom = new DateTime(year, month, 1, 0, 0, 0);   // begin
                    dateTo = new DateTime(year, month, 1, 23, 59, 59);
                    dateTo = dateTo.AddMonths(1).AddDays(-1);           // end

                    printTitle1 = StaticPool.language != "en-US" ? "Tháng " : "Month " + cbxMonth.Text + StaticPool.language != "en-US" ? " năm " : " year " + cbxYear.Text;
                }
                else if (cbxBaoCao.SelectedIndex == 2)//bao cao theo quý
                {
                    int quy = Convert.ToInt16(cbxQuy.Text);
                    int monthFrom = 1; int monthTo = 1;
                    int year = Convert.ToInt32(cbxYear.Text);
                    switch (quy)
                    {
                        case 1:
                            monthFrom = 1;
                            monthTo = 3;
                            break;
                        case 2:
                            monthFrom = 4;
                            monthTo = 6;
                            break;
                        case 3:
                            monthFrom = 7;
                            monthTo = 9;
                            break;
                        case 4:
                            monthFrom = 10;
                            monthTo = 12;
                            break;
                    }
                    // find date Begin and End of month (because month 2 have 28 or 29 days, some month have 30 days and others have 31 days)
                    dateFrom = new DateTime(year, monthFrom, 1, 0, 0, 0);   // begin
                    dateTo = new DateTime(year, monthTo, 1, 23, 59, 59);
                    dateTo = dateTo.AddMonths(1).AddDays(-1);           // end

                    printTitle1 = StaticPool.language != "en-US" ? "Quý " : "Quarter " + cbxQuy.Text + StaticPool.language != "en-US" ? " năm " : " year " + cbxYear.Text;
                }

                DataTable dtLog = AppState.configs.Repo.Reports.Logs(dateFrom, dateTo, "", "", true);
                baoCaoLog(dataGridView, dtLog);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void baoCaoLog(DataGridView dataGridView, DataTable dt)
        {
            // đổ dữ liệu một lượt: tạm tắt tự co dòng/cột trong lúc thêm dòng
            dataGridView.BulkUpdate(() => baoCaoLogCore(dataGridView, dt));
        }

        private void baoCaoLogCore(DataGridView dataGridView, DataTable dt)
        {
            try
            {
                dataGridView.Rows.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dtr = dt.Rows[i];
                        dataGridView.Rows.Add((i + 1).ToString(), Convert.ToDateTime(dtr["ngayGio"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"), dtr["tenDangNhap"].ToString(), dtr["tenDayDu"].ToString(), dtr["moTa"].ToString());
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXuatExcell_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            ExportDGV.PrintTitle = "LOG";
            ExportDGV.PrintTitleDetail1 = printTitle1;
            ExportDGV.PrintTitleDetail2 = printTitle2;
            ExportDGV.IsLanscape = true;
            ExportDGV.HeaderHeight = 30;
            ExportDGV.DisplayPrintOption = true;
            ExportDGV.PrintDateTime = true;
            ExportDGV.PrintNotice = false;
            ExportDGV.FitToPageWidth = false;
            ExportDGV.CompanyName = AppState.configs.companyName;
            ExportDGV.CompanyAddress = AppState.configs.companyAddress;
            ExportDGV.Export(dataGridView);
        }

        private void cbxBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxBaoCao.SelectedIndex == 0)//bao cao theo ngay
            {
                panelNgay.Visible = true;
                panelThangNam.Visible = false;
            }
            else if (cbxBaoCao.SelectedIndex == 1)//bao cao theo thang
            {
                panelNgay.Visible = false;
                panelThangNam.Visible = true;
                cbxMonth.Visible = true;
                cbxQuy.Visible = false;
                labelMonth.Visible = true;
                labelQuy.Visible = false;
            }
            else if (cbxBaoCao.SelectedIndex == 2)//bao cao theo quý
            {
                panelNgay.Visible = false;
                panelThangNam.Visible = true;
                panelThangNam.Enabled = true;
                cbxMonth.Visible = false;
                cbxQuy.Visible = true;
                labelMonth.Visible = false;
                labelQuy.Visible = true;
            }
        }
    }
}
