using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Data.Connection;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Models.Settings;
using SilverSea.Video.Tools;
using Win32 = STM_KhaiThac_AnNinh.Core.Common.Win32;

namespace STM_KhaiThac_AnNinh.Forms.Analysis
{
    public partial class frmBaoCaoTongHop : Form
    {
        public frmBaoCaoTongHop()
        {
            InitializeComponent();
            dataGridView1.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền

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

            if (AppState.configs.dsPhongBan.Count > 0)
            {
                for (int i = 0; i < AppState.configs.dsPhongBan.Count; i++)
                {
                    if (AppState.configs.dsPhongBan[i] != "")
                        cbxPhongBan.Items.Add(AppState.configs.dsPhongBan[i]);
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
                    MessageBox.Show(Lang.T("Ngày bắt đầu không thể nhỏ hơn ngày kết thúc."), Lang.T("Thông báo"));
                    return;
                }

                if (dateTo.Subtract(dateFrom).TotalDays > 31)
                {
                    MessageBox.Show(Lang.T("Vui lòng chọn khoảng thời gian <= 31 ngày"));
                    return;
                }

                printTitle1 = Lang.T("Từ ") + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + Lang.T(" đến ") + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
            }
            if (cbxThoiGian.SelectedIndex == 1) // theo tháng
            {
                int month = Convert.ToInt16(cbxMonth.Text);
                int year = Convert.ToInt32(cbxMonth_Year.Text);

                // find date Begin and End of month (because month 2 have 28 or 29 days, some month have 30 days and others have 31 days)
                dateFrom = new DateTime(year, month, 1, 0, 0, 0);   // begin
                dateTo = new DateTime(year, month, 1, 23, 59, 59);
                dateTo = dateTo.AddMonths(1).AddDays(-1);           // end

                printTitle1 = Lang.T("Tháng: ") + cbxMonth.Text + Lang.T(" Năm: ") + cbxMonth_Year.Text;
            }

            title = Lang.T("BÁO CÁO TỔNG HỢP");
            if (cbxBaoCao.SelectedIndex == 1)
                title = Lang.T("DANH SÁCH NHÂN VIÊN ĐI MUỘN");
            else if (cbxBaoCao.SelectedIndex == 2)
                title = Lang.T("DANH SÁCH NHÂN VIÊN VỀ SỚM");
            else if (cbxBaoCao.SelectedIndex == 3)
                title = Lang.T("DANH SÁCH NHÂN VIÊN ĐI MUỘN + VỀ SỚM");

            printTitle2 = "";
            printTitle3 = Lang.T("Giờ hành chính: ") + dtpCa1From.Text + " - " + dtpCa1To.Text;

            printTitle2 += "";
            if (txtTenNhanVienTimKiem.Text != "")
                printTitle2 += Lang.T("Tên ~ ") + txtTenNhanVienTimKiem.Text + "; ";
            if (cbxPhongBan.SelectedIndex > 0)
                printTitle2 += Lang.T("Phòng ban ~ ") + cbxPhongBan.Text + "; ";

            DataTable dtTongHop = AppState.configs.Repo.Reports.AttendanceSummary(dateFrom, dateTo, txtTenNhanVienTimKiem.Text,
                cbxPhongBan.SelectedIndex > 0 ? cbxPhongBan.Text : "", cbxBaoCao.SelectedIndex, dtpCa1From.Value.TimeOfDay, dtpCa1To.Value.TimeOfDay);
            DisplaySummary(dataGridView1, dtTongHop, dtpCa1From.Text, dtpCa1To.Text);

            btnExport.Enabled = btnPrintPreview.Enabled = dataGridView1.RowCount > 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRunReport_Click(null, null);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            SilverSea.Untilities.ExportDGV.PrintTitle = title;
            SilverSea.Untilities.ExportDGV.PrintTitleDetail1 = printTitle1;
            SilverSea.Untilities.ExportDGV.PrintTitleDetail2 = printTitle2;
            SilverSea.Untilities.ExportDGV.PrintTitleDetail3 = printTitle3;
            SilverSea.Untilities.ExportDGV.IsLanscape = true;
            SilverSea.Untilities.ExportDGV.HeaderHeight = 30;
            SilverSea.Untilities.ExportDGV.DisplayPrintOption = true;
            SilverSea.Untilities.ExportDGV.PrintDateTime = true;
            SilverSea.Untilities.ExportDGV.PrintNotice = true;
            SilverSea.Untilities.ExportDGV.IsLanscape = false;
            SilverSea.Untilities.ExportDGV.FitToPageWidth = false;
            SilverSea.Untilities.ExportDGV.CompanyName = "";
            SilverSea.Untilities.ExportDGV.CompanyAddress = "";


            SilverSea.Untilities.ExportDGV.Export(dataGridView1);

        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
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


            SilverSea.Untilities.PrintDGV.Print(dataGridView1);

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
                    txtTenNhanVienTimKiem.Text = frm.nhanVien.HoTen;

                }
                else
                {
                    txtTenNhanVienTimKiem.Text = "";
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

        private void DisplaySummary(DataGridView dataGridView, DataTable dt, string gioBatDau, string gioKetThuc)
        {
            try
            {
                dataGridView.SafeInvoke(d => d.DataSource = null);

                if (dt != null)
                {
                    int n = dt.Rows.Count;
                    if (n > 0)
                    {
                        DataColumn column_Stt = new DataColumn();
                        column_Stt.ColumnName = "SrNo";
                        column_Stt.AutoIncrement = true;
                        column_Stt.AutoIncrementSeed = 1;
                        column_Stt.AutoIncrementStep = 1;
                        dt.Columns.Add(column_Stt);

                        DataColumn column_Date = new DataColumn();
                        column_Date.ColumnName = "Ngay1";
                        dt.Columns.Add(column_Date);

                        DataColumn column_GioDen = new DataColumn();
                        column_GioDen.ColumnName = "GioDen1";
                        dt.Columns.Add(column_GioDen);

                        DataColumn column_GioVe = new DataColumn();
                        column_GioVe.ColumnName = "GioVe1";
                        dt.Columns.Add(column_GioVe);

                        DataColumn column_TongThoiGian = new DataColumn();
                        column_TongThoiGian.ColumnName = "TongThoiGian";
                        dt.Columns.Add(column_TongThoiGian);

                        DataColumn column_DiMuon = new DataColumn();
                        column_DiMuon.ColumnName = "DiMuon";
                        dt.Columns.Add(column_DiMuon);

                        DataColumn column_VeSom = new DataColumn();
                        column_VeSom.ColumnName = "VeSom";
                        dt.Columns.Add(column_VeSom);

                        for (int i = 0; i < n; i++)
                        {
                            dt.Rows[i]["SrNo"] = i + 1;

                            DateTime ngay = Convert.ToDateTime(dt.Rows[i]["Ngay"].ToString());
                            dt.Rows[i]["Ngay1"] = ngay.ToString("dd/MM/yyyy");

                            DateTime startTime = Convert.ToDateTime(ngay.ToString("yyyy/MM/dd") + " " + gioBatDau + ":01");
                            DateTime endTime = Convert.ToDateTime(ngay.ToString("yyyy/MM/dd") + " " + gioKetThuc + ":01");

                            DateTime gioDen = Convert.ToDateTime(dt.Rows[i]["GioDen"].ToString());
                            dt.Rows[i]["GioDen1"] = gioDen.ToString("HH:mm:ss");
                            if (gioDen > startTime)
                                dt.Rows[i]["DiMuon"] = gioDen.Subtract(startTime).ToString(@"hh\:mm\:ss");// String.Format("{0}:{1}", t.Hours, t.Minutes);
                            else
                                dt.Rows[i]["DiMuon"] = "";

                            DateTime gioVe = Convert.ToDateTime(dt.Rows[i]["GioVe"].ToString());
                            dt.Rows[i]["GioVe1"] = gioVe.ToString("HH:mm:ss");
                            if (gioVe < endTime)
                                dt.Rows[i]["VeSom"] = endTime.Subtract(gioVe).ToString(@"hh\:mm\:ss"); //String.Format("{0}:{1}", t.Hours, t.Minutes);
                            else
                                dt.Rows[i]["VeSom"] = "";

                            dt.Rows[i]["TongThoiGian"] = gioVe.Subtract(gioDen).ToString(@"hh\:mm\:ss"); //String.Format("{0}:{1}", t.Hours, t.Minutes);
                        }

                        dataGridView.SafeInvoke(d => d.AutoGenerateColumns = false);
                        dataGridView.SafeInvoke(d => d.DataSource = dt);
                        dataGridView.SafeInvoke(d => d.Columns[0].DataPropertyName = "SrNo");
                        dataGridView.SafeInvoke(d => d.Columns[1].DataPropertyName = "TenNhanVien");
                        dataGridView.SafeInvoke(d => d.Columns[2].DataPropertyName = "PhongBan");
                        dataGridView.SafeInvoke(d => d.Columns[3].DataPropertyName = "Ngay1");
                        dataGridView.SafeInvoke(d => d.Columns[4].DataPropertyName = "GioDen1");
                        dataGridView.SafeInvoke(d => d.Columns[5].DataPropertyName = "Giove1");
                        dataGridView.SafeInvoke(d => d.Columns[6].DataPropertyName = "TongThoiGian");
                        dataGridView.SafeInvoke(d => d.Columns[7].DataPropertyName = "DiMuon");
                        dataGridView.SafeInvoke(d => d.Columns[8].DataPropertyName = "VeSom");
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DisplaySummary", ex);
            }
        }
    }
}
