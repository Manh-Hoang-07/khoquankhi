using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.Untilities;
using SilverSea.Databases;
using log4net;
using log4net.Config;
using log4net.Core;


namespace STM_CanhBao
{
    public partial class frmBaoCaoCanhBao : Form
    {
        // Configuration.logger
        //private static ILog Configuration.logger = LogManager.GetConfiguration.logger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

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
            PrintDGV_Direct_ThongKe.Print(dataGridViewTuKyThuat, false);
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

        private void frmRevenuesReports_Load(object sender, EventArgs e)
        {
            //FullScreen();
            cbxReportType.SelectedIndex = 0;
            cbxOrderTuKyThuat.SelectedIndex = 0;
            cbxOrderMayTinhGiamSat.SelectedIndex = 0;

            MainForm.configs.LoadTuKyThuat();
            MainForm.configs.LoadMayTinhGiamSat();

            cbxTuKyThuat.Items.Add("Tất cả");
            for (int i = 0; i < MainForm.configs.tuKyThuats.Count; i++)
            {
                cbxTuKyThuat.Items.Add(MainForm.configs.tuKyThuats[i].ViTri);
            }
            cbxTuKyThuat.SelectedIndex = 0;

            cbxMayTinhGiamSat.Items.Add("Tất cả");
            for (int i = 0; i < MainForm.configs.mayTinhs.Count; i++)
            {
                cbxMayTinhGiamSat.Items.Add(MainForm.configs.mayTinhs[i].TenMayTinh);
            }
            cbxMayTinhGiamSat.SelectedIndex = 0;

            dataGridViewTuKyThuat.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewTuKyThuat.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

            dataGridViewMayTinh.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewMayTinh.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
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
                    textMonth = "Tháng " + month.ToString() + " năm " + year.ToString();
                    // find date Begin and End of month (because month 2 have 28 or 29 days, some month have 30 days and others have 31 days)
                    dateFrom = new DateTime(year, month, 1, 0, 0, 0);   // begin
                    dateTo = new DateTime(year, month, 1, 23, 59, 59);
                    dateTo = dateTo.AddMonths(1).AddDays(-1);           // end
                }

                if (dateTo > dateFrom)
                {
                    if(chkBaoCaoTuKyThuat.Checked)
                        BaoCaoCanhBaoTuKyThuat(dateFrom, dateTo);
                    if(chkBaoCaoMayTinhGiamSat.Checked)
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
                //MessageBox.Show("Error while loading and diplay tblEvent: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Configuration.logger.Error(ex.ToString());
            }
        }
    

        private void BaoCaoCanhBaoTuKyThuat(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                //string bangDatabase = "tblEventSP_" + dateFrom.Year.ToString() + "_" + dateFrom.Month.ToString();
                string getTableFromSQL = "select * from tblCanhBaoTu where NgayGio >= '" + dateFrom + "' and NgayGio <= '" + dateTo + "'";
                if (cbxTuKyThuat.SelectedIndex > 0)
                {
                    //lay du lieu tu ky thuat
                    TuKyThuatObject tuKyThuat = MainForm.configs.tuKyThuats.GetTuKyThuatByViTri(cbxTuKyThuat.Text);
                    if (tuKyThuat != null)
                        getTableFromSQL += " and IDTuKyThuat = " + tuKyThuat.ID;
                }
                //if (cbxLoaiBaoCao.SelectedIndex > 0)
                //{
                //    int matu = 1;
                //    //if (cbxLoiViPham.Text == "Chỉ Tốc Độ")
                //    //    matu = 1;
                //    if (cbxLoaiBaoCao.Text == "Chỉ Dừng Đỗ")
                //        matu = 3;
                //    else if (cbxLoaiBaoCao.Text == "Chỉ Trạm Thu Phí")
                //        matu = 4;

                //    getTableFromSQL += " and MaTu = " + matu.ToString();
                //}

                DataTable dtTable = MainForm.configs.connectionDD.GetTable(getTableFromSQL);
                if (dtTable != null)
                {
                    int numRows = dtTable.Rows.Count;
                    if (numRows > 0)
                    {
                            Color backColor = Color.White;
                        for (int i = 0; i < numRows; i++)
                        {
                            DataRow dtr = dtTable.Rows[i];

                            bool CanhBaoBaoDong = Convert.ToBoolean(dtr["CanhBaoBoBaoDong"].ToString());
                            string CanhBaoBaoDongString = "";
                            if (CanhBaoBaoDong)
                                CanhBaoBaoDongString = "Lỗi nguồn";

                            bool CanhBaoIP = Convert.ToBoolean(dtr["CanhBaoIP"].ToString());
                            string CanhBaoIPString = "";
                            if (CanhBaoIP)
                                CanhBaoIPString = "Lỗi IP";

                            int matu = Convert.ToInt16(dtr["MaTu"].ToString());
                            string tenTuKyThuat = "Tủ kỹ thuật " + matu.ToString();
                            int num = i + 1;
                            dataGridViewTuKyThuat.Rows.Add(num.ToString(), Convert.ToDateTime(dtr["NgayGio"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"), tenTuKyThuat, dtr["ViTri"].ToString(), CanhBaoBaoDongString, dtr["GiaiThichCBBaoDong"].ToString(), CanhBaoIPString, dtr["GiaiThichCBIP"].ToString());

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
                //MessageBox.Show("Error while loading and diplay tblEvent: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Configuration.logger.Error(ex.ToString());
            }      
        }

        private void BaoCaoCanhBaoMayTinhGiamSat(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                
                string getTableFromSQL = "select * from tblCanhBaoMayTinh where NgayGio >= '" + dateFrom + "' and NgayGio <= '" + dateTo + "'";
                if (cbxMayTinhGiamSat.SelectedIndex > 0)
                {
                    //lay du lieu tu ky thuat
                    MayTinhObject mayTinhGiamSat = MainForm.configs.mayTinhs.GetMayTinhByTenMayTinh(cbxMayTinhGiamSat.Text);
                    if (mayTinhGiamSat != null)
                        getTableFromSQL += " and MaSo = " + mayTinhGiamSat.MaSo;
                }

                DataTable dtTable = MainForm.configs.connectionDD.GetTable(getTableFromSQL);
                if (dtTable != null)
                {
                    int numRows = dtTable.Rows.Count;
                    if (numRows > 0)
                    {
                        Color backColor = Color.White;
                        for (int i = 0; i < numRows; i++)
                        {
                            DataRow dtr = dtTable.Rows[i];

                            bool CanhBaoPhanCung = Convert.ToBoolean(dtr["CanhBaoPhanCung"].ToString());
                            string CanhBaoPhanCungString = "";
                            if (CanhBaoPhanCung)
                                CanhBaoPhanCungString = "Cảnh báo phần cứng";

                            bool CanhBaoPhanMem = Convert.ToBoolean(dtr["CanhBaoPhanMem"].ToString());
                            string CanhBaoPhanMemString = "";
                            if (CanhBaoPhanMem)
                                CanhBaoPhanMemString = "Cảnh báo phần mềm";

                            int maSo = Convert.ToInt16(dtr["MaSo"].ToString());
                            string maSoString = "Máy tính " + maSo.ToString();
                            int num = i + 1;
                            dataGridViewMayTinh.Rows.Add(num.ToString(), Convert.ToDateTime(dtr["NgayGio"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"), maSoString, dtr["TenMayTinh"].ToString(), CanhBaoPhanCungString, dtr["GiaiThichCBPhanCung"].ToString(), CanhBaoPhanMemString, dtr["GiaiThichCBPhanMem"].ToString());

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
                //MessageBox.Show("Error while loading and diplay tblEvent: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
