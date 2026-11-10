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
using System.Threading.Tasks;
using System.Diagnostics;
using LiveCharts;
using LiveCharts.Wpf;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBaoCaoThongKe : Form
    {
        public frmBaoCaoThongKe()
        {
            InitializeComponent();
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            
            PrintDGV.PrintTitle = "BÁO CÁO THỐNG KÊ";

            PrintDGV.PrintTitleDetail1 = printTitle1;
            ExportDGV.PrintTitleDetail2 = printTitle2;

            PrintDGV.IsLandscape = false;
            PrintDGV.FitToPageWidth = true;
            PrintDGV.HeaderHeight = 45;
            PrintDGV.DisplayPrintOption = false;
            PrintDGV.PrintDateTime = true;
            PrintDGV.Print(dataGridView);

            int loaiLog = 103;
            if (cbxLoaiBaoCao.SelectedIndex == 0)//khuon mat
                loaiLog = 103;
            else if (cbxLoaiBaoCao.SelectedIndex == 1)//bs
                loaiLog = 102;
            else if (cbxLoaiBaoCao.SelectedIndex == 2)//đám đông
                loaiLog = 104;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string mota = "Xuất Excell báo cáo thống kê";
                //MainForm.configs.connectionRL.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                ExportDGV.PrintTitle = "BÁO CÁO THỐNG KÊ";
                ExportDGV.PrintTitleDetail1 = printTitle1;
                ExportDGV.PrintTitleDetail2 = printTitle2;

                ExportDGV.IsLanscape = false;
                ExportDGV.HeaderHeight = 45;
                ExportDGV.FitToPageWidth = false;
                ExportDGV.DisplayPrintOption = false;
                ExportDGV.FastExport = true;
                ExportDGV.Export(dataGridView);

                int loaiLog = 103;
                if (cbxLoaiBaoCao.SelectedIndex == 0)//khuon mat
                    loaiLog = 103;
                else if (cbxLoaiBaoCao.SelectedIndex == 1)//bs
                    loaiLog = 102;
                else if (cbxLoaiBaoCao.SelectedIndex == 2)//đám đông
                    loaiLog = 104;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        List<bool> listIsConnect = new List<bool>(4);
        string[] listIPDiemGSSplit = null;
        private void frmRevenuesReports_Load(object sender, EventArgs e)
        {
            try
            {
                FullScreen();
                cbxXeTinh.SelectedIndex = 0;

                cbxCamera.Items.Clear();
                cbxCamera.Items.Add("Tất cả");
                cbxCamera.Items.Add("Cầu Nghìn");
                cbxCamera.Items.Add("Cầu Tân Đệ");
                cbxCamera.Items.Add("Cầu Hiệp");
                cbxCamera.Items.Add("Cầu Thái Hà");
                cbxCamera.Items.Add("Cầu Triều Dương");
                cbxCamera.Items.Add("Ngã tư Phúc Khánh");
                cbxCamera.Items.Add("Nút giao An Tập");
                cbxCamera.Items.Add("Ngã tư Trần Thái Tông - Lý Bôn");
                cbxCamera.Items.Add("Nút giao Thiên Trường Plaza");
                cbxCamera.Items.Add("Nút giao Tân Bình");
                cbxCamera.Items.Add("Ngã tư Gia Lễ");
                cbxCamera.SelectedIndex = 0;

                cbxLoaiBaoCao.SelectedIndex = 0;

                // Set the value of the double-buffering style bits to true.
                this.SetStyle(ControlStyles.DoubleBuffer |
                   ControlStyles.UserPaint |
                   ControlStyles.AllPaintingInWmPaint,
                   true);
                this.UpdateStyles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        // Full screen
        private void FullScreen()
        {
            //flpKhuonMatMoi.Anchor = AnchorStyles.Top;
            //dataGridView1.Anchor = AnchorStyles.Top;
            //PagingPanel.Anchor = AnchorStyles.Top;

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
        List<ListDateTimeTimKiemTheoNgay> listDateTimeTimKiemsTheoNgays = new List<ListDateTimeTimKiemTheoNgay>();


        DateTime dateFrom = DateTime.Now;
        DateTime dateTo = DateTime.Now;
        List<Int64> listCountXM = new List<long>();
        List<Int64> listCountOto = new List<long>();
        List<string> listNgay = new List<string>();
        int chonXeTinh = 0;
        string commandDK = "";
        int loaiThongKe = 0;//0-Số luong, 1-Lưu lượng
        private void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (radThongKeTheoSoLuong.Checked)
                    loaiThongKe = 0;
                else loaiThongKe = 1;

                commandDK = "";
                bienSoTimKiem = "";
                chonXeTinh = cbxXeTinh.SelectedIndex;
                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();
                listDateTimeTimKiemsTheoNgays.Clear();

                listCountXM.Clear();
                listCountOto.Clear();
                listNgay.Clear();

                dataGridView.Rows.Clear();
                picLoading.Visible = true;

                //DateTime dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " 00:00:00");
                //DateTime dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " 23:59:59");
                dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

                printTitle1 = "Từ " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + " đến " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                printTitle2 = "";
                if (cbxXeTinh.SelectedIndex == 1)
                    printTitle2 = "Xe tỉnh Thái Bình";
                if (cbxXeTinh.SelectedIndex == 2)
                    printTitle2 = "Xe tỉnh khác";

                if (txtBienSo.Text != "")
                    printTitle2 += " Biển số " + txtBienSo.Text;

                if(cbxCamera.SelectedIndex > 0)
                    printTitle2 += " Camera " + cbxCamera.Text;

                if (cbxLoaiBaoCao.SelectedIndex == 1)
                {
                    if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                        commandDK += " and ViTri like N'%" + cbxCamera.Text + "%'"; //tính từ 0
                }
                else if (cbxLoaiBaoCao.SelectedIndex == 2)//bien so
                {
                    if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                        commandDK += " and ViTri like N'%" + cbxCamera.Text + "%'";    //tính từ 1
                    if (txtBienSo.Text != "")
                        commandDK += " and PlateNumber like N'%" + txtBienSo.Text + "%'";

                    //if (cbxLoaiXe.SelectedIndex == 1)
                    //{
                    //    commandDK += " and VehicleType = 2";
                    //}
                    //else if (cbxLoaiXe.SelectedIndex == 2)
                    //{
                    //    commandDK += " and VehicleType < 2";
                    //}
                }
                else if (cbxLoaiBaoCao.SelectedIndex == 3)//đám đông
                {
                    commandDK += " and IsVatLa = '0'";
                    if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                        commandDK += " and TenCamera like N'%" + cbxCamera.Text + "%'";
                }

                #region tinh toan so thang giua dieu kien tim kiem
                int soThangTimKiem = 0;
                bool isContinue = false;
                if (dateFrom > dateTo)
                {
                    isContinue = false;
                }
                else
                {
                    isContinue = true;
                    int soNgay = 1;
      
                    DateTime trungGian = dateFrom;
                    while (dateTo.Date > trungGian.Date)
                    {
                        soNgay++;
                        trungGian = trungGian.AddDays(1);
                    }
                    if(soNgay == 1)
                    {
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);
                    }
                    else if (soNgay == 2)
                    {
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = new DateTime(dateFrom.Year, dateFrom.Month, dateFrom.Day, 23, 59, 59);
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);

                        ListDateTimeTimKiemTheoNgay listNgay3 = new ListDateTimeTimKiemTheoNgay();
                        listNgay3.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, dateTo.Day, 0, 0, 0);
                        listNgay3.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay3);
                    }
                    else
                    {
                        //them ngay dau
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = new DateTime(dateFrom.Year, dateFrom.Month, dateFrom.Day, 23, 59, 59);
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);

                        for (int i = 1; i < soNgay - 1; i++)
                        {
                            ListDateTimeTimKiemTheoNgay listNgay = new ListDateTimeTimKiemTheoNgay();
                            listNgay.dateTimeFrom = new DateTime(dateFrom.AddDays(i).Year, dateFrom.AddDays(i).Month, dateFrom.AddDays(i).Day, 0, 0, 0);
                            listNgay.dateTimeTo = listNgay.dateTimeFrom.AddDays(1).AddSeconds(-1);
                            listDateTimeTimKiemsTheoNgays.Add(listNgay);
                        }

                        ListDateTimeTimKiemTheoNgay listNgay3 = new ListDateTimeTimKiemTheoNgay();
                        listNgay3.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, dateTo.Day, 0, 0, 0);
                        listNgay3.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay3);
                    }    
                    ////them ngay cuoi cung

                }
         
                #endregion

                if (isContinue)
                {
                    picLoading.Visible = true;
                    bienSoTimKiem = txtBienSo.Text;
                    if(cbxCamera.SelectedIndex > 0)
                    {
                        viTriTimKiem = cbxCamera.Text;
                    }    
                    if (!timkiemWorker.IsBusy)
                        timkiemWorker.RunWorkerAsync();
                }


            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        private void frmSummaryReports_FormClosing(object sender, FormClosingEventArgs e)
        {
            //this.Close();
        }

        string bienSoTimKiem = "";
        string viTriTimKiem = "";
        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (listDateTimeTimKiemsTheoNgays.Count > 0)
                    {
                        #region đám đông
                        if (bienSoTimKiem == "")
                        {
                            //for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            //{
                            //    string bangDatabase = "tblEventDamDong_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");
                            //    string commandString = "select count(ID) from " + bangDatabase + " where EventDateTime >= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom + "' and EventDateTime <= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeTo + "' and isXoaTam = '0'" + commandDK;

                            //    object ob = MainForm.configs.GetValueDD(commandString);
                            //    if (ob != null)
                            //    {
                            //        listDateTimeTimKiemsTheoNgays[j].damdong = Convert.ToInt64(ob.ToString());
                            //    }
                            //}
                        }
                        #endregion

                        #region khuôn mặt
                        if (bienSoTimKiem == "")
                        {
                            for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            {
                                //string bangDatabase = "tblEvent_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");
                                //string commandString = "select count(ID) from " + bangDatabase + " where isXoaTam = '0' and EventDateTime >= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom + "' and EventDateTime <= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeTo + "'" + commandDK;

                                //object ob = MainForm.configs.GetValue(commandString);
                                //if (ob != null)
                                //{
                                //    listDateTimeTimKiemsTheoNgays[j].khuonmat = Convert.ToInt64(ob.ToString());
                                //}
                            }
                        }
                        #endregion

                        if (loaiThongKe == 0)
                        {
                            #region biển số theo số lượng
                            //for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            //{
                            //    string bangDatabase = "tblEvent_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");

                            //    DateTime datetimeStart = listDateTimeTimKiemsTheoNgays[j].dateTimeFrom;
                            //    DateTime datetimeStop = listDateTimeTimKiemsTheoNgays[j].dateTimeTo;

                            //    //string commandDK = "";
                            //    if (chonXeTinh == 1)//xe tinh ca mau
                            //        commandDK += " and (PlateNumber like '17%')";
                            //    else if (chonXeTinh == 2)//xe tinh khác
                            //        commandDK += " and (PlateNumber not like '17%')";

                            //    string commandStringDD1 = "select VehicleType, count(ID) from STM_BienSo1.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    string commandStringDD2 = "select VehicleType, count(ID) from STM_BienSo2.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    string commandStringDD3 = "select VehicleType, count(ID) from STM_BienSo3.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    string commandStringDD4 = "select VehicleType, count(ID) from STM_BienSo4.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    string commandStringDD5 = "select VehicleType, count(ID) from STM_BienSo5.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";

                            //    Int32 count0 = 0;
                            //    Int32 count1 = 0;
                            //    Int32 count2 = 0;
                            //    string commandString = commandStringDD1 + " UNION ALL " + commandStringDD2 + " UNION ALL " + commandStringDD3 + " UNION ALL " + commandStringDD4 + " UNION ALL " + commandStringDD5;

                            //    DataTable table = MainForm.configs.GetTableBS(commandString);
                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                int loaiXe = Convert.ToInt32(dtr[0].ToString());
                            //                if (loaiXe == 0)
                            //                    count0 += Convert.ToInt32(dtr[1].ToString());
                            //                else if (loaiXe == 1)
                            //                    count1 += Convert.ToInt32(dtr[1].ToString());
                            //                else if (loaiXe == 2)
                            //                    count2 += Convert.ToInt32(dtr[1].ToString());
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }

                            //    listDateTimeTimKiemsTheoNgays[j].xemay = count0 + count1;
                            //    listDateTimeTimKiemsTheoNgays[j].oto = count2;
                            //}
                            #endregion
                        }
                        else
                        {
                            #region biển số theo lưu lượng
                            //for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            //{
                            //    string bangDatabase = "tblEvent_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");

                            //    DateTime datetimeStart = listDateTimeTimKiemsTheoNgays[j].dateTimeFrom;
                            //    DateTime datetimeStop = listDateTimeTimKiemsTheoNgays[j].dateTimeTo;

                            //    //string commandDK = "";
                            //    if (chonXeTinh == 1)//xe tinh ca mau
                            //        commandDK += " and (PlateNumber like '17%')";
                            //    else if (chonXeTinh == 2)//xe tinh khác
                            //        commandDK += " and (PlateNumber not like '17%')";

                            //    List<ObjectBS_NgayGio> listBS_NgayGios = new List<ObjectBS_NgayGio>();
                            //    string commandStringDD1 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo1.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    DataTable table = MainForm.configs.GetTableBS(commandStringDD1);
                            //    Int64 countXeMay = 0;
                            //    Int64 countOto = 0;
                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if(listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if(isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }

                            //    #region STM_BienSo2
                            //    listBS_NgayGios.Clear();
                            //    string commandStringDD2 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo2.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    table = MainForm.configs.GetTableBS(commandStringDD2);
                    
                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if (listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if (isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }
                            //    #endregion

                            //    #region STM_BienSo3
                            //    listBS_NgayGios.Clear();
                            //    string commandStringDD3 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo3.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    table = MainForm.configs.GetTableBS(commandStringDD3);

                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if (listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if (isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }
                            //    #endregion

                            //    #region STM_BienSo4
                            //    listBS_NgayGios.Clear();
                            //    string commandStringDD4 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo4.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    table = MainForm.configs.GetTableBS(commandStringDD4);

                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if (listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if (isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }
                            //    #endregion

                            //    #region STM_BienSo5
                            //    listBS_NgayGios.Clear();
                            //    string commandStringDD5 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo5.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    table = MainForm.configs.GetTableBS(commandStringDD5);

                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if (listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if (isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }
                            //    #endregion

                            //    //string commandStringDD1 = "select VehicleType, count(ID) from STM_BienSo1.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    //string commandStringDD2 = "select VehicleType, count(ID) from STM_BienSo2.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    //string commandStringDD3 = "select VehicleType, count(ID) from STM_BienSo3.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    //string commandStringDD4 = "select VehicleType, count(ID) from STM_BienSo4.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    //string commandStringDD5 = "select VehicleType, count(ID) from STM_BienSo5.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";

                            //    //Int32 count0 = 0;
                            //    //Int32 count1 = 0;
                            //    //Int32 count2 = 0;
                            //    //string commandString = commandStringDD1 + " UNION ALL " + commandStringDD2 + " UNION ALL " + commandStringDD3 + " UNION ALL " + commandStringDD4 + " UNION ALL " + commandStringDD5;

                            //    //DataTable table = MainForm.configs.GetTableBS(commandString);
                            //    //if (table != null)
                            //    //{
                            //    //    int numRows = table.Rows.Count;
                            //    //    if (numRows > 0)
                            //    //    {
                            //    //        for (int index = 0; index < numRows; index++)
                            //    //        {
                            //    //            DataRow dtr = table.Rows[index];
                            //    //            int loaiXe = Convert.ToInt32(dtr[0].ToString());
                            //    //            if (loaiXe == 0)
                            //    //                count0 += Convert.ToInt32(dtr[1].ToString());
                            //    //            else if (loaiXe == 1)
                            //    //                count1 += Convert.ToInt32(dtr[1].ToString());
                            //    //            else if (loaiXe == 2)
                            //    //                count2 += Convert.ToInt32(dtr[1].ToString());
                            //    //        }
                            //    //    }
                            //    //    table.Dispose();
                            //    //}

                            //    listDateTimeTimKiemsTheoNgays[j].xemay = countXeMay;
                            //    listDateTimeTimKiemsTheoNgays[j].oto = countOto;
                            //}
                            #endregion
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                picLoading.Visible = false;
                Int64 tongXemay = 0;
                Int64 tongOto = 0;
                Int64 tongDamDong = 0;
                Int64 tongKhuonMat = 0;

                dataGridView.Rows.Clear();
                for (int i = 0; i < listDateTimeTimKiemsTheoNgays.Count; i++)
                {
                   

                    //string ngay = listDateTimeTimKiemsTheoNgays[i].dateTimeFrom.ToString("dd/MM/yyyy");
                    //Int64 xemay = listDateTimeTimKiemsTheoNgays[i].xemay;
                    //Int64 oto = listDateTimeTimKiemsTheoNgays[i].oto;
                    //Int64 damdong = listDateTimeTimKiemsTheoNgays[i].damdong;
                    //Int64 khuonmat = listDateTimeTimKiemsTheoNgays[i].khuonmat;
                    //tongXemay += xemay;
                    //tongOto += oto;
                    //tongDamDong += damdong;
                    //tongKhuonMat += khuonmat;

                    //listNgay.Add(ngay);
                    //listCountXM.Add(xemay);
                    //listCountOto.Add(oto);

                    //dataGridView.Rows.Add(i + 1, ngay, xemay.ToString("n0"), oto.ToString("n0"), (xemay + oto).ToString("n0"), khuonmat.ToString("n0"), damdong.ToString("n0"));
                }

                //them dong tong
                dataGridView.Rows.Add("", "Tổng", tongXemay.ToString("n0"), tongOto.ToString("n0"), (tongXemay + tongOto).ToString("n0"), tongKhuonMat.ToString("n0"), tongDamDong.ToString("n0"));
                HienBieuDoNgang();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void HienBieuDoNgang()
        {
            try
            {
                //MessageBox.Show("abc");
                cartesianChart1.Series.Clear();
                cartesianChart1.AxisY.Clear();
                cartesianChart1.AxisX.Clear();
                int count = listNgay.Count;
                var valuesBS = new ChartValues<double>();
                var valuesKM = new ChartValues<double>();
                //var labels = new[](string);
                for (var i = 0; i < count; i++)
                {
                    valuesBS.Add(listCountXM[i]);
                    valuesKM.Add(listCountOto[i]);
                }
                cartesianChart1.Series = new SeriesCollection
                {
                    new RowSeries
                    {
                        Title = "Xe máy",
                        //Values = new ChartValues<double>{ listDuLieuBieuDos[0].soluongBS, listDuLieuBieuDos[1].soluongBS, listDuLieuBieuDos[2].soluongBS, listDuLieuBieuDos[3].soluongBS, listDuLieuBieuDos[4].soluongBS, listDuLieuBieuDos[5].soluongBS, listDuLieuBieuDos[6].soluongBS },
                        //Values = new ChartValues<double> { 16658, 15629, 16733, 24768, 27770, 18333, 12298 },
                        Values = valuesBS,
                        DataLabels = true
                        //LabelPoint = point => point.Y + "K"
                    }
                };

                //adding series will update and animate the chart automatically
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Ô tô",
                    //Values = new ChartValues<double> { listDuLieuBieuDos[0].soluongKM, listDuLieuBieuDos[1].soluongKM, listDuLieuBieuDos[2].soluongKM, listDuLieuBieuDos[3].soluongKM, listDuLieuBieuDos[4].soluongKM, listDuLieuBieuDos[5].soluongKM, listDuLieuBieuDos[6].soluongKM },
                    //Values = new ChartValues<double> { 3265, 5691, 6968, 5451, 7441, 7086, 5875 },
                    Values = valuesKM,
                    DataLabels = true
                });

                ////also adding values updates and animates the chart automatically
                //cartesianChart1.Series[1].Values.Add(48d);

                cartesianChart1.AxisY.Add(new Axis
                {
                    //Labels = new[] { "07/02", "08/02", "09/02", "10/02", "11/02", "12/02", "13/02" }
                    //Labels = new[] { listDuLieuBieuDos[0].ngay.ToString("dd/MM"), listDuLieuBieuDos[1].ngay.ToString("dd/MM"), listDuLieuBieuDos[2].ngay.ToString("dd/MM"), listDuLieuBieuDos[3].ngay.ToString("dd/MM"), listDuLieuBieuDos[4].ngay.ToString("dd/MM"), listDuLieuBieuDos[5].ngay.ToString("dd/MM"), listDuLieuBieuDos[6].ngay.ToString("dd/MM") }
                    Labels = listNgay
                });

                cartesianChart1.AxisX.Add(new Axis
                {
                    LabelFormatter = value => value.ToString("n0"),
                    //Separator = new Separator // force the separator step to 1, so it always display all labels
                    //{
                    //    //Step = 1,
                    //    IsEnabled = false //disable it to make it invisible.
                    //},
                    //LabelsRotation = 5
                });

                var tooltip = new DefaultTooltip
                {
                    SelectionMode = TooltipSelectionMode.SharedYValues
                };

                cartesianChart1.DataTooltip = tooltip;
                cartesianChart1.LegendLocation = LegendLocation.Bottom;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbxLoaiBaoCao.SelectedIndex == 0)
            {
                cbxCamera.Items.Clear();
                cbxCamera.Items.Add("Tất cả");

                dataGridView.Columns[2].Visible = true;
                dataGridView.Columns[3].Visible = true;
                dataGridView.Columns[4].Visible = true;
                dataGridView.Columns[5].Visible = true;
                dataGridView.Columns[6].Visible = true;
            }    
            else if (cbxLoaiBaoCao.SelectedIndex == 1)//khuon mat
            {
                cbxCamera.Items.Clear();
                cbxCamera.Items.Add("Tất cả");
                //if (MainForm.configs.dsCamKM.Count > 0)
                //{
                //    for (int i = 0; i < MainForm.configs.dsCamKM.Count; i++)
                //    {
                //        if (MainForm.configs.dsCamKM[i] != "")
                //            cbxCamera.Items.Add(MainForm.configs.dsCamKM[i]);
                //    }
                //}

                dataGridView.Columns[2].Visible = false;
                dataGridView.Columns[3].Visible = false;
                dataGridView.Columns[4].Visible = false;
                dataGridView.Columns[5].Visible = true;
                dataGridView.Columns[6].Visible = false;
            }
            else if (cbxLoaiBaoCao.SelectedIndex == 2)//bien so
            {
                txtBienSo.Enabled = true;

                cbxCamera.Items.Clear();
                cbxCamera.Items.Add("Tất cả");
                cbxCamera.Items.Add("Cầu Nghìn");
                cbxCamera.Items.Add("Cầu Tân Đệ");
                cbxCamera.Items.Add("Cầu Hiệp");
                cbxCamera.Items.Add("Cầu Thái Hà");
                cbxCamera.Items.Add("Cầu Triều Dương");
                cbxCamera.Items.Add("Ngã tư Phúc Khánh");
                cbxCamera.Items.Add("Nút giao An Tập");
                cbxCamera.Items.Add("Ngã tư Trần Thái Tông - Lý Bôn");
                cbxCamera.Items.Add("Nút giao Thiên Trường Plaza");
                cbxCamera.Items.Add("Nút giao Tân Bình");
                cbxCamera.Items.Add("Ngã tư Gia Lễ");
                //if (MainForm.configs.dsCamBS.Count > 0)
                //{
                //    for (int i = 0; i < MainForm.configs.dsCamBS.Count; i++)
                //    {
                //        if (MainForm.configs.dsCamBS[i] != "")
                //            cbxCamera.Items.Add(MainForm.configs.dsCamBS[i]);
                //    }
                //}
                dataGridView.Columns[2].Visible = true;
                dataGridView.Columns[3].Visible = true;
                dataGridView.Columns[4].Visible = true;
                dataGridView.Columns[5].Visible = false;
                dataGridView.Columns[6].Visible = false;
            }
            //else if (cbxLoaiBaoCao.SelectedIndex == 3)//dam dong
            //{
            //    cbxCamera.Items.Clear();
            //    cbxCamera.Items.Add("Tất cả");
            //    if (MainForm.configs.dsCamDD.Count > 0)
            //    {
            //        for (int i = 0; i < MainForm.configs.dsCamDD.Count; i++)
            //        {
            //            if (MainForm.configs.dsCamDD[i] != "")
            //                cbxCamera.Items.Add(MainForm.configs.dsCamDD[i]);
            //        }
            //    }

            //    dataGridView.Columns[2].Visible = false;
            //    dataGridView.Columns[3].Visible = false;
            //    dataGridView.Columns[4].Visible = false;
            //    dataGridView.Columns[5].Visible = false;
            //    dataGridView.Columns[6].Visible = true;
            //}

            cbxCamera.SelectedIndex = 0;
        }
    }

    public class ObjectBS_NgayGio
    {
        // constructor
        public ObjectBS_NgayGio()
        {
            bienSo = "";
            loaiXe = 0;//0_xe gan may, 1-xe moto, 2-oto
            ngayGio = DateTime.Now;
        }
        public string bienSo { get; set; }
        public int loaiXe { get; set; }
        public DateTime ngayGio { get; set; }
    }
}
