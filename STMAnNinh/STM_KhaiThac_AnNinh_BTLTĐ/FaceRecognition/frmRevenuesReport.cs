using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.Untilities;

namespace SPM
{
    public partial class frmRevenuesReports : Form
    {
        public frmRevenuesReports()
        {
            InitializeComponent();
            cbxReportType.SelectedIndex = 0;
            cbxMonth.SelectedIndex = DateTime.Now.Month - 1;
            cbxYear.Items.Add(DateTime.Now.Year);
            cbxYear.Items.Add(DateTime.Now.AddYears(-1).Year);
            cbxYear.Items.Add(DateTime.Now.AddYears(-2).Year);
            cbxYear.Items.Add(DateTime.Now.AddYears(-3).Year);
            cbxYear.SelectedIndex = 0;
            MainForm.configs.DisplayUsers(cbxUserName);
            cbxUserName.SelectedIndex = 0;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportDGV.PrintTitle = "BÁO CÁO DOANH THU TỪ VÉ THÁNG";
            ExportDGV.PrintTitleDetail1 = printTitle1;
            ExportDGV.PrintTitleDetail2 = printTitle2;
            ExportDGV.IsLanscape = true;
            //ExportDGV.ZoomSize = 90;
            ExportDGV.HeaderHeight = 50;
            ExportDGV.PrintDateTime = true;
            //ExportDGV.PrintNotice = true;
            //List<string> Notices = new List<string>();
            //Notices.Add("TG LT 1.5:      Thời gian làm thêm Ngày thường");
            //Notices.Add("TG LT 2.0:      Thời gian làm thêm Ngày nghỉ");
            //Notices.Add("TG LT 3.0:      Thời gian làm thêm Ngày lễ");
            //ExportDGV.Notices = Notices;
            ExportDGV.Export(dataGridView);
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            PrintDGV.PrintTitle = "BÁO CÁO DOANH THU TỪ VÉ LƯỢT";
            PrintDGV.PrintTitleDetail1 = printTitle1;
            PrintDGV.PrintTitleDetail2 = printTitle2;
            PrintDGV.IsLandscape = true;
            PrintDGV.FitToPageWidth = true;
            PrintDGV.HeaderHeight = 50;
            PrintDGV.PrintDateTime = true;
            PrintDGV.PrintNotice = true;
            //List<string> Notices = new List<string>();
            //Notices.Add("TG LT 1.5:      Thời gian làm thêm Ngày thường");
            //Notices.Add("TG LT 2.0:      Thời gian làm thêm Ngày nghỉ");
            //Notices.Add("TG LT 3.0:      Thời gian làm thêm Ngày lễ");
            //PrintDGV.Notices = Notices;
            PrintDGV.Print(dataGridView);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        private void frmRevenuesReports_Load(object sender, EventArgs e)
        {
            cbxReportType.SelectedIndex = 1;
        }

        private string printTitle1 = "";
        private string printTitle2 = "";

        DateTime dateFrom = DateTime.Now;
        DateTime dateTo = DateTime.Now;

        private void btnRunReport_Click(object sender, EventArgs e)
        {
            string conditionString = "";
            string conditionStringUser = "";

            // check information from cbxUserName
            if (cbxUserName.SelectedIndex > 0)
            {
                User user = MainForm.configs.users.GetUserByName(cbxUserName.Text);
                conditionStringUser = " and UserID_Out = " + user.ID + "";
            }
            //else conditionString = " and TicketType = Monthly";

            // chose Find folow date
            if (cbxReportType.SelectedIndex == 0)
            {
                DateTime dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + "00:00:00");
                DateTime dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + "23:59:59");

                conditionString = "where EventDateTime_Out >= '" + dateFrom + "' and EventDateTime_Out <= '" + dateTo + "'" + conditionStringUser;

                Splash.Show();
                MainForm.configs.RevenueDailyReport(dataGridView, conditionString, dateFrom);
                Splash.Hide();
            }

            // chose find folow Month
            else if (cbxReportType.SelectedIndex == 1)
            {
                int month = Convert.ToInt16(cbxMonth.Text);
                int year = Convert.ToInt32(cbxYear.Text);

                // find date Begin and End of month (because month 2 have 28 or 29 days, some month have 30 days and others have 31 days)
                dateFrom = new DateTime(year, month, 1, 0, 0, 0);   // begin
                dateTo = new DateTime(year, month, 1, 23, 59, 59);
                dateTo = dateTo.AddMonths(1).AddDays(-1);           // end

                conditionString = "where EventDateTime_Out >= '" + dateFrom + "' and EventDateTime_Out <= '" + dateTo + "'" + conditionStringUser;

                Splash.Show();
                MainForm.configs.RevenueDailyReport(dataGridView, conditionString, dateFrom);
                Splash.Hide();

            }

            // chose find folow Year
            else if (cbxReportType.SelectedIndex == 2)
            {
                int year = Convert.ToInt16(cbxYear.Text);

                dataGridView.Rows.Clear();
                //các tham số truyền vào phần tính toán 
                int totalMoneyYear = 0; int totalMoneyBicycleYear = 0; int totalMoneyMotoYear = 0; int totalMoneyCarYear = 0;
                int totalBicycleYear = 0; int totalMotoYear = 0; int totalCarYear = 0; int totalVehicleYear = 0;

                //việc tính toán theo năm về cơ bản giống với theo ngày và tháng, tuy nhiên ở đây điểm khác là ta luôn luôn tính cho 12 tháng,
                //và sau khi tổng hợp xong thông tin ở tháng đó ta mới in.

                Splash.Show();
                //vòng lập For cho 12 tháng
                for (int month = 1; month < 13; month++)
                {

                    dateFrom = new DateTime(year, month, 1, 0, 0, 0);
                    dateTo = new DateTime(year, month, 1, 23, 59, 59);
                    dateTo = dateTo.AddMonths(1).AddDays(-1);

                    conditionString = "where EventDateTime_Out >= '" + dateFrom + "' and EventDateTime_Out <= '" + dateTo + "'" + conditionStringUser;

                    MainForm.configs.RevenueDailyReportYear(dataGridView, conditionString, dateFrom, month, ref totalMoneyYear, ref totalMoneyBicycleYear, ref totalMoneyMotoYear, ref totalMoneyCarYear, ref totalBicycleYear, ref totalMotoYear, ref totalCarYear, ref totalVehicleYear);

                }

                //dataGridView.Rows.Add("tong", "Tháng " , "", "", "", "", "", "", "", totalMoneyYear.ToString());
                dataGridView.Rows.Add("Tổng", "Năm " + year.ToString(), totalBicycleYear.ToString(), totalMoneyBicycleYear.ToString(), totalMotoYear.ToString(), totalMoneyMotoYear.ToString(), totalCarYear.ToString(), totalMoneyCarYear.ToString(), totalVehicleYear.ToString(), totalMoneyYear.ToString());
                Splash.Hide();

            }

            // Show 2 title in Print
            if (cbxReportType.SelectedIndex == 0)
                printTitle1 = "Từ ngày " + dateFrom.ToString("dd/MM/yyyy") + " đến ngày " + dateTo.ToString("dd/MM/yyyy");

            if (cbxReportType.SelectedIndex == 1)
                printTitle1 = "Tháng " + cbxMonth.Text + " năm " + cbxYear.Text;
            if (cbxReportType.SelectedIndex == 2)
                printTitle1 = "Năm " + cbxYear.Text;

            if (cbxUserName.SelectedIndex > 0)
                printTitle2 = "Nhân viên: " + cbxUserName.Text;


            btnExport.Enabled = btnPrintPreview.Enabled = dataGridView.RowCount > 0;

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
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            btnRunReport_Click(sender, e);
        }
    }
}
