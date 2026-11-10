using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBaoCaoTongHop : Form
    {
        public frmBaoCaoTongHop()
        {
            InitializeComponent();

            //dtpDateFrom.Value = DateTime.Now.AddDays(-7);
            dtpDateFrom.Value = DateTime.Now;
            dtpDateTo.Value = DateTime.Now;

            cbxMonth.SelectedIndex = DateTime.Now.Month - 1;
            cbxMonth_Year.Items.Add(DateTime.Now.Year);
            cbxMonth_Year.Items.Add(DateTime.Now.AddYears(-1).Year);
            cbxMonth_Year.Items.Add(DateTime.Now.AddYears(-2).Year);
            cbxMonth_Year.Items.Add(DateTime.Now.AddYears(-3).Year);
            cbxMonth_Year.SelectedIndex = 0;

            cbxThoiGian.SelectedIndex = 1;
            cbxBaoCao.SelectedIndex = 0;
        }
        private void FullScreen()
        {
            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Win32.SetWinFullScreen(this.Handle, 0, 0);
        }
        private void frmBaoCaoTongHop_Load(object sender, EventArgs e)
        {
            if (Screen.PrimaryScreen.Bounds.Width < 1900)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
                FullScreen();

            if (MainForm.configs.dsPhongBan.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsPhongBan.Count; i++)
                {
                    if (MainForm.configs.dsPhongBan[i] != "")
                        cbxPhongBan.Items.Add(MainForm.configs.dsPhongBan[i]);
                }
            }
            cbxPhongBan.SelectedIndex = 0;
            cbxThoiGian_SelectedIndexChanged(null, null);
        }

        private string title = "";
        private string printTitle1 = "";
        private string printTitle2 = "";
        private string printTitle3 = "";
        private void btnRunReport_Click(object sender, EventArgs e)
        {
            DateTime dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
            DateTime dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

            printTitle1 = "";
            if (cbxThoiGian.SelectedIndex == 0) // theo khoảng thời gian
            {
                if (dateFrom > dateTo)
                {
                    MessageBox.Show("Ngày bắt đầu không thể nhỏ hơn ngày kết thúc.", "Thông báo");
                    return;
                }

                if (dateTo.Subtract(dateFrom).TotalDays > 31)
                {
                    MessageBox.Show("Vui lòng chọn khoảng thời gian <= 31 ngày");
                    return;
                }

                printTitle1 = "Từ " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + " đến " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
            }
            if (cbxThoiGian.SelectedIndex == 1) // theo tháng
            {
                int month = Convert.ToInt16(cbxMonth.Text);
                int year = Convert.ToInt32(cbxMonth_Year.Text);

                // find date Begin and End of month (because month 2 have 28 or 29 days, some month have 30 days and others have 31 days)
                dateFrom = new DateTime(year, month, 1, 0, 0, 0);   // begin
                dateTo = new DateTime(year, month, 1, 23, 59, 59);
                dateTo = dateTo.AddMonths(1).AddDays(-1);           // end

                printTitle1 = "Tháng: " + cbxMonth.Text + " Năm: " + cbxMonth_Year.Text;
            }

            title = "BÁO CÁO TỔNG HỢP";
            if (cbxBaoCao.SelectedIndex == 1)
                title = "DANH SÁCH NHÂN VIÊN ĐI MUỘN";
            else if (cbxBaoCao.SelectedIndex == 2)
                title = "DANH SÁCH NHÂN VIÊN VỀ SỚM";
            else if (cbxBaoCao.SelectedIndex == 3)
                title = "DANH SÁCH NHÂN VIÊN ĐI MUỘN + VỀ SỚM";

            printTitle2 = "";
            printTitle3 = "Giờ hành chính: " + dtpCa1From.Text + " - " + dtpCa1To.Text;

            string tenBang = "tblEvent_" + dateFrom.ToString("yyyy_MM");
            string commandString = "SELECT " +
                "TenNhanVien, " +
                "PhongBan, " +
                "CAST(EventDateTime AS Date) AS Ngay, " +
                "MIN(EventDateTime) as GioDen, " +
                "MAX(EventDateTime) as GioVe ";

            commandString += "FROM " + tenBang + " " +
                "WHERE " +
                "TenNhanVien <> '' AND " +
                "TenNhanVien IS NOT NULL AND " +
                "EventDateTime >= '" + dateFrom + "' AND " +
                "EventDateTime <= '" + dateTo + "' AND ";

            if (txtTenNhanVienTimKiem.Text != "")
            {
                commandString += "TenNhanVien like N'%" + txtTenNhanVienTimKiem.Text + "%' AND ";

                printTitle2 += "Tên ~ " + txtTenNhanVienTimKiem.Text + "; ";
            }

            if (cbxPhongBan.SelectedIndex > 0)
            {
                commandString += "PhongBan like N'%" + cbxPhongBan.Text + "%' AND ";

                printTitle2 += "Phòng ban ~ " + cbxPhongBan.Text + "; ";
            }

            commandString += " ID > 0 ";

            commandString += "GROUP BY " +
            "TenNhanVien, " +
            "PhongBan, " +
            "CAST(EventDateTime AS Date) ";

            if (cbxBaoCao.SelectedIndex == 1) // đi muộn
            {
                commandString += "HAVING CAST(MIN(EventDateTime) AS Time) > '" + dtpCa1From.Text + "' ";
            }
            else if (cbxBaoCao.SelectedIndex == 2) // về sớm
            {
                commandString += "HAVING CAST(MAX(EventDateTime) AS Time) < '" + dtpCa1To.Text + "' ";
            }
            else if (cbxBaoCao.SelectedIndex == 3) // đi muộn + về sớm
            {
                commandString += "HAVING CAST(MIN(EventDateTime) AS Time) > '" + dtpCa1From.Text + "' AND CAST(MAX(EventDateTime) AS Time) < '" + dtpCa1To.Text + "' ";
            }

            commandString += "ORDER BY " +
                "Ngay, " +
                "PhongBan, " +
                "TenNhanVien";
         
            MainForm.configs.DisplaySummary(dataGridView1, commandString, dtpCa1From.Text, dtpCa1To.Text);

            btnExport.Enabled = btnPrintPreview.Enabled = dataGridView1.RowCount > 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRunReport_Click(null, null);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SilverSea.Untilities.ExportDGV.PrintTitle = title;
            SilverSea.Untilities.ExportDGV.PrintTitleDetail1 = printTitle1;
            SilverSea.Untilities.ExportDGV.PrintTitleDetail2 = printTitle2;
            SilverSea.Untilities.ExportDGV.PrintTitleDetail3 = printTitle3;
            SilverSea.Untilities.ExportDGV.IsLanscape = true;
            //ExportDGV.ZoomSize = 90;
            SilverSea.Untilities.ExportDGV.HeaderHeight = 30;
            SilverSea.Untilities.ExportDGV.DisplayPrintOption = true;
            SilverSea.Untilities.ExportDGV.PrintDateTime = true;
            SilverSea.Untilities.ExportDGV.PrintNotice = true;
            SilverSea.Untilities.ExportDGV.IsLanscape = false;
            SilverSea.Untilities.ExportDGV.FitToPageWidth = false;
            SilverSea.Untilities.ExportDGV.CompanyName = "";
            SilverSea.Untilities.ExportDGV.CompanyAddress = "";

            //SilverSea.Untilities.ExportDGV.SelectedColumns = MainForm.configs.sumaryReportTheoThangColumns;

            SilverSea.Untilities.ExportDGV.Export(dataGridView1);

            //if (SilverSea.Untilities.ExportDGV.SelectedColumns.Count > 0)
            //{
            //    MainForm.configs.sumaryReportTheoThangColumns = SilverSea.Untilities.ExportDGV.SelectedColumns;
            //    MainForm.configs.UpdateSumaryReportTheoThangColumns();
            //}
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            SilverSea.Untilities.PrintDGV.PrintTitle = title;
            SilverSea.Untilities.PrintDGV.PrintTitleDetail1 = printTitle1;
            SilverSea.Untilities.PrintDGV.PrintTitleDetail2 = printTitle2;
            SilverSea.Untilities.PrintDGV.PrintTitleDetail3 = printTitle3;
            SilverSea.Untilities.PrintDGV.IsLandscape = true;
            SilverSea.Untilities.PrintDGV.FitToPageWidth = true;
            SilverSea.Untilities.PrintDGV.HeaderHeight = 50;
            SilverSea.Untilities.PrintDGV.DisplayPrintOption = true;
            SilverSea.Untilities.PrintDGV.PrintDateTime = true;
            SilverSea.Untilities.PrintDGV.PrintNotice = true;
            SilverSea.Untilities.PrintDGV.CompanyName = "";
            SilverSea.Untilities.PrintDGV.CompanyAddress = "";

            //SilverSea.Untilities.PrintDGV.SelectedColumns = MainForm.configs.sumaryReportTheoThangColumns;

            SilverSea.Untilities.PrintDGV.Print(dataGridView1);

            //if (SilverSea.Untilities.PrintDGV.SelectedColumns.Count > 0)
            //{
            //    MainForm.configs.sumaryReportTheoThangColumns = SilverSea.Untilities.PrintDGV.SelectedColumns;
            //    MainForm.configs.UpdateSumaryReportTheoThangColumns();
            //}
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCanBo_Click(object sender, EventArgs e)
        {
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.isChonNhanVien = true;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.nhanVien != null)
                {
                    //txtTenNhanVienTimKiem.Text = frm.nhanVien.HoTen + "; Mã số: " + frm.nhanVien.MaSoNhanVien + "; Phòng ban: " + frm.nhanVien.PhongBan;
                    //idNhanVien = frm.nhanVien.ID;
                    txtTenNhanVienTimKiem.Text = frm.nhanVien.HoTen;

                }
                else
                {
                    txtTenNhanVienTimKiem.Text = "";
                    //idNhanVien = -1;
                }
            }
            else
                txtTenNhanVienTimKiem.Text = "";
        }

        private void cbxThoiGian_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbxThoiGian.SelectedIndex == 0)
            {
                //theo ngay
                panelKhoangThoiGian.Visible = true;
                panelMonth.Visible = false;
            }
            else
            {
                //theo ngay
                panelKhoangThoiGian.Visible = false;
                panelMonth.Visible = true;
            }
        }
    }
}
