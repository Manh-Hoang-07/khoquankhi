using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using SilverSea.Video.Tools;
using System.Globalization;
using Newtonsoft.Json;
using SilverSea.Untilities;
using CefSharp.WinForms;
using OfficeOpenXml;
using Serilog.Core;
using System.Diagnostics;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBCKhuonMat : Form
    {
        public frmBCKhuonMat()
        {
            InitializeComponent();
        }

        private void frmBaoCaoKM_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.dsNhom.Count > 0)
                {
                    for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                    {
                        if (MainForm.configs.dsNhom[i] != "")
                            cboNhom.Items.Add(MainForm.configs.dsNhom[i]);
                    }
                    cboNhom.Items.Insert(0, StaticPool.language != "en-US" ? "---Tất cả---" : "All");
                }

                lblTieuDe.BackColor =
                lblDieuKienTimKiem.BackColor =
                btnCopyAnhGoc.BackColor =
                btnCopyAnh.BackColor =
                lblThongTinDoiTuong.BackColor =
                StaticPool.SilverSeaColors.Color_PanelTop;

                pageRows = MainForm.configs.soBanGhiPhanTrang;

                if (MainForm.configs.soBanGhiPhanTrang >= 10000000)
                {
                    toolStripPaging.Visible = false;
                    dataGridView.Height += 31;
                }

                MainForm.configs.LoadDiemGS();
                DiemGSCollection collectionDiemGS = MainForm.configs.diemGSs;
                for (int i = 0; i < collectionDiemGS.Count; i++)
                {
                    cbxCamera.Items.Add(collectionDiemGS[i].TenDiemGS);
                }

                //List<string> listTenCamAN = MainForm.configs.LoadTenCamAnNinh();
                //for (int i = 0; i < listTenCamAN.Count; i++)
                //{
                //    cbxCamera.Items.Add(listTenCamAN[i]);

                //}
                cbxCamera.SelectedIndex = 0;

                cbxSapXep.SelectedIndex = 0;
                cbxHienThi.SelectedIndex = 0;
                cboKhauTrang.SelectedIndex = 0;
                cboKinh.SelectedIndex = 0;

                dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }            
        }

        private int loaiBaoCao = 0;
        private DateTime dateFrom = DateTime.Now;
        private DateTime dateTo = DateTime.Now;
        private int indexSapXep = 0;
        private string commandDK = "";
        private string printTitle1 = "";
        private string printTitle2 = "";

        //Khuôn mặt
        //Biển số
        //Cảnh báo đánh nhau
        //Người xâm nhập vùng cấm
        //Cảnh báo đám đông
        //Cảnh báo vũ khí
        //Cảnh báo ngã
        //Cảnh báo khói cháy
        //Cảnh báo camera bị che
        //Tai nan giao thong tren đường cao tốc
        private bool xacNhanXoa = false;


        int chonKhauTrang = 0;//0-tat ca, 1-co,2-khong
        int chonKinh = 0;//0-tat ca, 1-kinh trang,2-kinh ram,3-trang+ram, 4-Khong kinh
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                btnDoiTuong.Enabled = true;
                chonKhauTrang = cboKhauTrang.SelectedIndex;
                chonKinh = cboKinh.SelectedIndex;

                resetThongTin();

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();

                dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));
                indexSapXep = cbxSapXep.SelectedIndex;

                if (loaiBaoCao == 0)
                {
                    #region ĐK lọc về ID khuôn mặt/ đối tượng
                    if (txtTenNhanVienTimKiem.Text != "")
                    {
                        commandDK += " and IDNhanVien = " + idNhanVien;
                    }
                    #endregion

                    #region ĐK lọc về camera
                    if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                    {
                        commandDK += " and LaneLocation = N'" + cbxCamera.Text + "'";
                    }
                    #endregion

                    #region ĐK lọc về các kiểu sự kiện
                    //Tất cả sự kiện
                    //Đối tượng cảnh báo
                    //Đối tượng không cảnh báo
                    //Sự kiện chưa xác nhận
                    //Sự kiện đã xác nhận xử lý
                    //Sự kiện xác nhận bỏ qua

                    if (cbxHienThi.SelectedIndex == 0)//Tất cả khuôn mặt
                    {

                    }
                    else if (cbxHienThi.SelectedIndex == 1)//Đối tượng cảnh báo
                    {
                        commandDK += " and IsDoiChieuThanhCong = '1'";
                    }
                    else if (cbxHienThi.SelectedIndex == 2)//Đối tượng không cảnh báo
                    {
                        commandDK += " and IsDoiChieuThanhCong = '0'";
                    }
                    else if (cbxHienThi.SelectedIndex == 3)
                    {
                        commandDK += " and TrangThaiKiemDuyet = '0'";
                    }
                    else if (cbxHienThi.SelectedIndex == 4)
                    {
                        commandDK += " and TrangThaiKiemDuyet = '1'";
                    }
                    else if (cbxHienThi.SelectedIndex == 5)
                    {
                        commandDK += " and TrangThaiKiemDuyet = '2'";
                    }
                    #endregion

                    #region ĐK về gom nhóm
                    if (chkGomNhom.Checked)
                    {
                        commandDK += " and CountLapLai <= 1";
                    }
                    #endregion

                    #region ĐK về nhóm
                    if (cboNhom.SelectedIndex > 0)//không phải tất cả
                    {
                        commandDK += " and MaKhongMoCua = N'" + cboNhom.Text + "'";
                    }

                    #region ĐK về Khẩu trang, Râu ria, Kính
                    if (chonKhauTrang > 0)
                    {
                        if (chonKhauTrang == 1)
                            commandDK += " and KhauTrang = 'khau_trang'";
                        else if (chonKhauTrang == 2)
                            commandDK += " and KhauTrang = ''";
                    }
                    if (chonKinh > 0)
                    {
                        if (chonKinh == 1)
                            commandDK += " and DeoKinh = 'kinh'";
                        else if (chonKinh == 2)
                            commandDK += " and DeoKinh = 'kinh_ram'";
                        else if (chonKinh == 3)
                            commandDK += " and (DeoKinh = 'kinh' or DeoKinh = 'kinh_ram')";
                        else if (chonKinh == 4)
                            commandDK += " and DeoKinh = ''";
                    }
                    #endregion
                    #endregion
                }

                picLoading.Visible = true;

                if (!timkiemWorker.IsBusy)
                {
                    timkiemWorker.RunWorkerAsync();
                }

                printTitle1 = StaticPool.language != "en-US" ? "Từ " : "From " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                if (txtTenNhanVienTimKiem.Text != "")
                {
                    printTitle2 += StaticPool.language != "en-US" ? "Đối tượng: " : "Face: " + txtTenNhanVienTimKiem.Text + "; ";
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        List<HienThiDTGrid> hienThiDTGrids = new List<HienThiDTGrid>();
        //List<HienThiDTGridExcel> hienThiDTGrid_Excels = new List<HienThiDTGridExcel>();
        private int tongsoBanGhi = 0;
        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 10;

        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
                    bool isContinue = false;
                    int soThangTimKiem = 0;

                    #region Tính số tháng giữa "dateFrom" và "dateTo"
                    if (dateFrom > dateTo)
                    {
                        isContinue = false;
                    }
                    else
                    {
                        isContinue = true;
                        DateTime dateFrom1 = new DateTime(dateFrom.Year, dateFrom.Month, 1, 0, 0, 0);
                        DateTime dateTo1 = new DateTime(dateTo.Year, dateTo.Month, 1, 23, 59, 59);
                        while (dateTo1 > dateFrom1)
                        {
                            dateFrom1 = dateFrom1.AddMonths(1);
                            if (dateTo1 > dateFrom1)
                            {
                                soThangTimKiem++;
                            }
                        }
                    }
                    #endregion
                    
                    #region Tính toán ra các bảng tìm kiếm
                    if (soThangTimKiem == 0)
                    {
                        //Tìm trong cùng 1 tháng
                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.dateTimeFrom = dateFrom;
                        timkiem.dateTimeTo = dateTo;
                        listDateTimeTimKiems.Add(timkiem);
                    }
                    else if (soThangTimKiem == 1)
                    {
                        // Tìm trong 2 tháng. Tách làm 2 đoạn : 
                        // đoạn 1 từ ngày đầu tiên tìm kiếm đến ngày cuối của tháng thứ nhất,
                        // đoạn 2 từ ngày đầu tháng thứ 2 đến ngày cuối tìm kiếm)

                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.dateTimeFrom = dateFrom;
                        //Ngày đầu của tháng sau
                        DateTime ngayDauThangSau = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 23, 59, 59);
                        timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1); //Ngày cuối của tháng thứ nhất
                        listDateTimeTimKiems.Add(timkiem);

                        ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                        timkiem1.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, 1, 0, 0, 0); //Ngày đầu tháng thứ 2
                        timkiem1.dateTimeTo = dateTo;
                      
                        listDateTimeTimKiems.Add(timkiem1);
                    }
                    else if (soThangTimKiem > 1)
                    {
                        // Tìm trong 3, 4 .... tháng. Tách làm 3 đoạn
                        // Đoạn 1 từ ngày đầu tiên tìm kiếm đến ngày cuối của tháng thứ nhất
                        // Đoạn 2 tìm toàn bộ các tháng ở giữa
                        // Đoạn 3 tìm từ ngày đầu tháng cuối đến ngày cuối tìm kiếm

                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.dateTimeFrom = dateFrom;
                        DateTime ngayDauThangSau = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 23, 59, 59); 
                        timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1); //Ngày cuối của tháng thứ nhất
                        listDateTimeTimKiems.Add(timkiem);

                        //Các tháng tiếp theo
                        for (int i = 1; i < soThangTimKiem; i++)
                        {
                            ListDateTimeTimKiem timkiemNew = new ListDateTimeTimKiem();
                            timkiemNew.dateTimeFrom = new DateTime(dateFrom.AddMonths(i).Year, dateFrom.AddMonths(i).Month, 1, 0, 0, 0);
                            //ngay dau cua thang sau
                            DateTime ngayDauThangSauNew = new DateTime(timkiemNew.dateTimeFrom.AddMonths(1).Year, timkiemNew.dateTimeFrom.AddMonths(1).Month, 1, 23, 59, 59);
                            timkiemNew.dateTimeTo = ngayDauThangSauNew.AddDays(-1);
                            listDateTimeTimKiems.Add(timkiemNew);
                        }

                        //Các ngày của tháng cuối cùng
                        ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                        timkiem1.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, 1, 0, 0, 0); //Ngày đầu tháng cuối cùng
                        timkiem1.dateTimeTo = dateTo;
                        listDateTimeTimKiems.Add(timkiem1);
                    }
                    #endregion

                    if (isContinue)
                    {
                        hienThiDTGrids = new List<HienThiDTGrid>();

                        #region Thực hiện thêm dữ liệu vào list [hienThiDTGrids]
                        if (loaiBaoCao == 0) //khuon mat
                        {
                            for (int i = 0; i < listDateTimeTimKiems.Count; i++)
                            {
                                // Dữ liệu Sự kiện phát hiện khuôn mặt lưu trong SQLserver bảng tblEvent_yyyy_MM
                                string bangEvent = "tblEvent_" + listDateTimeTimKiems[i].dateTimeFrom.ToString("yyyy_MM");
                                //string commandString = "select ID, EventDateTime, TenNhanVien, PhongBan, MaSoNhanVien, ChucVu, MaKhongMoCua, TenCam, NamSinh, BietDanh, VuViec, DonViCanCanhBao, IsMoCua, TrangThaiKiemDuyet, GhiChuKiemDuyet, NguoiKiemDuyet from " + bangEvent + " where isXoaTam = '0' and EventDateTime >= '" + listDateTimeTimKiems[i].dateTimeFrom + "' and EventDateTime <= '" + listDateTimeTimKiems[i].dateTimeTo + "'" + commandDK;
                                string commandString = "select ID, EventDateTime, TenNhanVien, PhongBan, MaSoNhanVien, ChucVu, MaKhongMoCua, TenCam, NamSinh, BietDanh, VuViec, DonViCanCanhBao, IsMoCua, TrangThaiKiemDuyet, GhiChuKiemDuyet, NguoiKiemDuyet, FileAnhGoc, FileAnh, IPMayXuLy from " + bangEvent + " where isXoaTam = '0' and EventDateTime >= '" + listDateTimeTimKiems[i].dateTimeFrom.ToString("yyyy-MM-dd HH:mm:ss") + "' and EventDateTime <= '" + listDateTimeTimKiems[i].dateTimeTo.ToString("yyyy-MM-dd HH:mm:ss") + "'" + commandDK;

                                Configuration.logger.Information(commandString);
                                DataTable dt = MainForm.configs.GetTable(commandString);

                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    for (int j = 0; j < dt.Rows.Count; j++)
                                    {
                                        DataRow dtr = dt.Rows[j];
                                        HienThiDTGrid hienThiDTGrid = new HienThiDTGrid();

                                        hienThiDTGrid.eventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                                        hienThiDTGrid.tenNhanVien = dtr["TenNhanVien"].ToString();
                                        hienThiDTGrid.idEvent = Convert.ToInt64(dtr["ID"].ToString());
                                        hienThiDTGrid.bangEvent = bangEvent;
                                        hienThiDTGrid.phongBan = dtr["PhongBan"].ToString();
                                        hienThiDTGrid.masoNhanVien = dtr["MaSoNhanVien"].ToString();
                                        hienThiDTGrid.chucVu = dtr["ChucVu"].ToString();
                                        hienThiDTGrid.maKhongMoCua = dtr["MaKhongMoCua"].ToString();
                                        hienThiDTGrid.tenCam = dtr["TenCam"].ToString();

                                        hienThiDTGrid.namSinh = dtr["NamSinh"].ToString();
                                        hienThiDTGrid.bietDanh = dtr["BietDanh"].ToString();
                                        hienThiDTGrid.vuViec = dtr["VuViec"].ToString();
                                        hienThiDTGrid.donViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                                        hienThiDTGrid.trangThaiKiemDuyet = Convert.ToInt32(dtr["TrangThaiKiemDuyet"].ToString());
                                        hienThiDTGrid.ghiChuKiemDuyet = dtr["GhiChuKiemDuyet"].ToString();
                                        hienThiDTGrid.nguoiKiemDuyet = dtr["NguoiKiemDuyet"].ToString();
                                        hienThiDTGrid.fileAnhKhuonMat = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                                        hienThiDTGrid.fileAnhToanCanh = dtr["FileAnhGoc"].ToString() + ".VeHinhKM.jpg";
                                        hienThiDTGrid.ipMayXuLy = dtr["IPMayXuLy"].ToString();

                                        if (dtr["IsMoCua"].ToString() != "")
                                        {
                                            hienThiDTGrid.isMoCua = Convert.ToBoolean(dtr["IsMoCua"].ToString());
                                        }

                                        //HienThiDTGridExcel hienThiDTGrid_Excel = new HienThiDTGridExcel();

                                        //DateTime eventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                                        //hienThiDTGrid_Excel.eventDateTime = eventDateTime;
                                        //hienThiDTGrid_Excel.stt = (j + 1).ToString();
                                        //hienThiDTGrid_Excel.ngay = eventDateTime.ToString("dd/MM/yyyy");
                                        //hienThiDTGrid_Excel.gio = eventDateTime.ToString("HH:mm:ss");
                                        //hienThiDTGrid_Excel.tenNhanVien = dtr["TenNhanVien"].ToString();                   
                                        //hienThiDTGrid_Excel.tenCam = dtr["TenCam"].ToString();

                                        hienThiDTGrids.Add(hienThiDTGrid);
                                        //hienThiDTGrid_Excels.Add(hienThiDTGrid_Excel);
                                    }
                                }
                            }
                        }
                        #endregion

                        #region Thực hiện sắp xếp theo thời gian
                        if (hienThiDTGrids.Count > 0)
                        {
                            if (indexSapXep == 0)
                            {
                                hienThiDTGrids = hienThiDTGrids.OrderByDescending(o => (o.eventDateTime)).ToList();
                                //hienThiDTGrid_Excels = hienThiDTGrid_Excels.OrderByDescending(o => (o.eventDateTime)).ToList();

                            }
                            else
                            {
                                hienThiDTGrids = hienThiDTGrids.OrderBy(o => (o.eventDateTime)).ToList();
                               // hienThiDTGrid_Excels = hienThiDTGrid_Excels.OrderBy(o => (o.eventDateTime)).ToList();

                            }
                        }
                        #endregion

                        ////hiển thị lên datagridview
                        //Task.Run(() => FillDataExcel());
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }


        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            picLoading.Visible = false;
            tongsoBanGhi = hienThiDTGrids.Count;
            if (tongsoBanGhi > 0)
            {
                toolStripPaging.Enabled = true;
                pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
            }

            if (dataGridView.RowCount == 0)
            {
                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            lblTotal.Text = (StaticPool.language != "en-US" ? "Tổng số : " : "Total: ") + tongsoBanGhi.ToString("n0") + (StaticPool.language != "en-US" ? " bản ghi" : " events");
            if (tongsoBanGhi > 0)
                btnHienChonTracking.Enabled = true;
            dataGridView_CellClick(null, null);

        }

        private void refreshPagination()
        {
            ToolStripButton[] items = new ToolStripButton[] { toolStripButton1, toolStripButton2, toolStripButton3, toolStripButton4, toolStripButton5 };

            //pageStartIndex contains the first button number of pagination.
            int pageStartIndex = 1;

            if (pagesCount > 5 && currentPage > 2)
                pageStartIndex = currentPage - 2;

            if (pagesCount > 5 && currentPage > pagesCount - 2)
                pageStartIndex = pagesCount - 4;

            for (int i = pageStartIndex; i < pageStartIndex + 5; i++)
            {
                if (i > pagesCount)
                {
                    items[i - pageStartIndex].Visible = false;
                }
                else
                {
                    items[i - pageStartIndex].Visible = true;

                    //Changing the page numbers
                    items[i - pageStartIndex].Text = i.ToString(CultureInfo.InvariantCulture);
                }
            }

            //Enabling or Disalbing pagination first, last, previous , next buttons
            if (currentPage == 1)
                btnBackward.Enabled = btnFirst.Enabled = false;
            else
                btnBackward.Enabled = btnFirst.Enabled = true;

            if (currentPage == pagesCount)
                btnForward.Enabled = btnLast.Enabled = false;
            else
                btnForward.Enabled = btnLast.Enabled = true;

            for (int i = 0; i < toolStripPaging.Items.Count; i++)
            {
                if (toolStripPaging.Items[i].Text == currentPage.ToString())
                    toolStripPaging.Items[i].BackColor = Color.Green;
                else
                    toolStripPaging.Items[i].BackColor = Color.White;

            }
        }

        private void rebindGridForPageChange()
        {
            try
            {
                dataGridView.Rows.Clear();
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= hienThiDTGrids.Count)
                        break;

                    HienThiDTGrid dtr = hienThiDTGrids[i];

                    //string stt = (dataGridView.RowCount + 1).ToString("N0");
                    string stt = (i + 1).ToString("n0");
                    DateTime evDateTime = dtr.eventDateTime;
                    string ngay = evDateTime.ToString("dd/MM/yyyy");
                    string gio = evDateTime.ToString("HH:mm:ss");
                    string tenDoiTuong = dtr.tenNhanVien;
                    if (dtr.namSinh != "")
                        tenDoiTuong = tenDoiTuong + " - " + dtr.namSinh;

                    string kiemduyet = StaticPool.language != "en-US" ? "Chưa xử lý" : "Not confirmed yet";
                    string ghiChuKiemDuyet = "";

                    if (dtr.trangThaiKiemDuyet == 1)
                    {
                        kiemduyet = StaticPool.language != "en-US" ? "Đã xử lý" : "Processed";
                        ghiChuKiemDuyet = dtr.ghiChuKiemDuyet;
                    }
                    else if (dtr.trangThaiKiemDuyet == 2)
                    {
                        kiemduyet = StaticPool.language != "en-US" ? "Bỏ qua" : "Ignored";
                    }

                    dataGridView.Rows.Add(stt, false, ngay, gio, dtr.tenCam, dtr.tenNhanVien, dtr.maKhongMoCua, dtr.idEvent, dtr.bangEvent, dtr.bietDanh, dtr.vuViec, dtr.donViCanCanhBao, kiemduyet, ghiChuKiemDuyet, dtr.nguoiKiemDuyet, dtr.fileAnhKhuonMat, dtr.fileAnhToanCanh, dtr.ipMayXuLy);
                    //if (MainForm.configs.isHienMauDoiTuongCanhBao && dtr.tenNhanVien != "")
                    //{
                    //    dataGridView.CurrentCell = dataGridView[0, dataGridView.RowCount - 1];
                    //    if(dtr.isMoCua)
                    //        dataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.Green;
                    //    else
                    //        dataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.Green;
                    //}
                    //else dataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.White;

                }
                //UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void toolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                picLoading.Visible = true;

                ToolStripButton ToolStripButton = ((ToolStripButton)sender);

                //Determining the current page
                if (ToolStripButton == btnBackward)
                    currentPage--;
                else if (ToolStripButton == btnForward)
                    currentPage++;
                else if (ToolStripButton == btnLast)
                    currentPage = pagesCount;
                else if (ToolStripButton == btnFirst)
                    currentPage = 1;
                else
                    currentPage = Convert.ToInt32(ToolStripButton.Text, CultureInfo.InvariantCulture);

                if (currentPage < 1)
                    currentPage = 1;
                else if (currentPage > pagesCount)
                    currentPage = pagesCount;

                //Rebind the Datagridview with the data.
                rebindGridForPageChange();

                //Change the pagiantions buttons according to page number
                refreshPagination();

                picLoading.Visible = false;

            }
            catch (Exception) { }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dataGridView.RowCount > 0 && dataGridView.CurrentRow != null)
                {
                    hienThongTin(dataGridView.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridView_KeyDown(object sender, KeyEventArgs e)
        {
            dataGridView_CellClick(null, null);
        }

        private void dataGridView_KeyUp(object sender, KeyEventArgs e)
        {
            dataGridView_CellClick(null, null);
        }

        private void dataGridView_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            //try
            //{
            //    if (bienSoBaoCaos.Count > e.RowIndex)
            //    {
            //        if (e.ColumnIndex == 0)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].stt.ToString("#,##0");
            //        }
            //        else if (e.ColumnIndex == 1)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].eventDateTime.ToString("dd/MM/yyyy");
            //        }
            //        else if (e.ColumnIndex == 2)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].eventDateTime.ToString("HH:mm:ss");
            //        }
            //        else if (e.ColumnIndex == 3)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].faceID;
            //        }
            //        else if (e.ColumnIndex == 4)
            //        {                        
            //            if (bienSoBaoCaos[e.RowIndex].trangThaiPhanTich == "Ok")
            //                e.Value = "Chất lượng tốt";
            //            else e.Value = "Chất lượng khá";
            //        }
            //        else if (e.ColumnIndex == 5)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].imageFile;
            //        }
            //        else if (e.ColumnIndex == 6)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].faceRectangleX;
            //        }
            //        else if (e.ColumnIndex == 7)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].faceRectangleY;
            //        }
            //        else if (e.ColumnIndex == 8)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].faceRectangleWidth;
            //        }
            //        else if (e.ColumnIndex == 9)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].faceRectangleHeight;
            //        }
            //        else if (e.ColumnIndex == 10)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].idEvent;
            //        }
            //        else if (e.ColumnIndex == 11)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].idFaceTemplate;
            //        }
            //        else if (e.ColumnIndex == 12)
            //        {
            //            e.Value = bienSoBaoCaos[e.RowIndex].eventDateTime.ToString();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Logger.ERROR(ex.ToString());
            //}
        }

        private void dataGridView_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == dataGridView.Columns["ChonColumn"].Index)
            {
                dataGridView.EndEdit();
            }
        }

        private void resetThongTin()
        {
            try
            {
                btnHienChonTracking.Enabled = false;
                dataGridView.Columns["ChonColumn"].Visible = btnTracking.Visible = false;
                printTitle1 = "";
                printTitle2 = "";
                dateFrom = DateTime.Now;
                dateTo = DateTime.Now;
                commandDK = "";

                lblTotal.Text = StaticPool.language != "en-US" ? "Số bản ghi: 0" : "Total: ";
                dataGridView.Rows.Clear();
                picLoading.Visible = false;
                toolStripPaging.Enabled = false;
                pagesCount = 1;

                MainForm.configs.SetControlPropertyValue(txtTenNhanVien, "Text", "");
                MainForm.configs.SetControlPropertyValue(txtVuViec, "Text", "");
                MainForm.configs.SetControlPropertyValue(txtBietDanh, "Text", "");
                MainForm.configs.SetControlPropertyValue(txtDonViCanCanhBao, "Text", "");

                MainForm.configs.SetImagePictureBox(picKhuonMatDK, null);
                MainForm.configs.SetImagePictureBox(picKhuonMat, null);
                MainForm.configs.SetImagePictureBox(picAnh, null);

                panelXemAnh.Visible = false;

                hienThiDTGrids.Clear();
                //hienThiDTGrid_Excels.Clear();

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private Int64 currentIDEvent = 0;
        private string currentMaUID = "";
        private DateTime currentDateTime = DateTime.Now;
        private string currentFileAnhKM = "";
        private string currentFileAnhGoc = "";

        DateTime EventDateTime_current = DateTime.Now;
        int MaSoDiemGS_current = 0;

        public void hienThongTin(DataGridViewRow row)
        {
            try
            {
                picKhuonMatDK.Image = null;

                panelXemAnh.Visible = false;




                Int64 idEvent = Convert.ToInt64(dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString());
                currentIDEvent = idEvent;
                string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                string tenNhanVien = dataGridView.CurrentRow.Cells["TenNhanVienColumn"].Value.ToString();

                MainForm.configs.SetControlPropertyValue(txtTenNhanVien, "Text", tenNhanVien);
                //if
                //{
                //    btnAdd.Enabled = true;
                //}
                //else
                //{
                //    btnAdd.Enabled = false;
                //}
                MainForm.configs.SetControlPropertyValue(txtVuViec, "Text", dataGridView.CurrentRow.Cells["VuViecColumn"].Value.ToString());
                MainForm.configs.SetControlPropertyValue(txtDonViCanCanhBao, "Text", dataGridView.CurrentRow.Cells["DonViCanCanhBaoColumn"].Value.ToString());
                MainForm.configs.SetControlPropertyValue(txtBietDanh, "Text", dataGridView.CurrentRow.Cells["BietDanhColumn"].Value.ToString());

                string command = "select top(1) * from " + bangEvent + " where ID = " + idEvent;
                DataTable dt = MainForm.configs.GetTable(command);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    string ipMayXuLy = dtr["IPMayXuLy"].ToString();

                    // Ví dụ ảnh sự kiện khuôn mặt
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg.VeHinhBS.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgDacDiemAI
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                    string fileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString() + "KM.jpg";
                    string fileAnhKM = dtr["FileAnh"].ToString();

                    string fileAnhGoc = dtr["FileAnhGoc"].ToString();
                    string fileAnhVeHinh = dtr["FileAnhGoc"].ToString() + ".VeHinhKM.jpg";

                    if (! MainForm.configs.localReport)
                    {
            
                        fileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString() + "KM.jpg", dtr["IPMayXuLy"].ToString());
                        fileAnhKM = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                        fileAnhGoc = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                        fileAnhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());

                        //if (!MainForm.configs.DoesImageExistRemotely(fileAnhKM) || !MainForm.configs.DoesImageExistRemotely(fileAnhVeHinh))
                        //{
                        //    MessageBox.Show("Kiểm tra server public ảnh qua mạng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        //}
                        //else
                        //{
                            MainForm.configs.LoadAnh(fileAnhTrungKhop, picKhuonMatDK);
                            MainForm.configs.LoadAnh(fileAnhVeHinh, picAnh);
                            MainForm.configs.LoadAnh(fileAnhKM, picKhuonMat);
                        //}
                    }
                    else
                    {
                        MainForm.configs.LoadAnh(fileAnhTrungKhop, picKhuonMatDK);
                        MainForm.configs.LoadAnh(fileAnhVeHinh, picAnh);
                        MainForm.configs.LoadAnh(fileAnhKM, picKhuonMat);
                    }
                  

                    //currentFileAnhKM = fileAnhKM;
                    currentFileAnhGoc = fileAnhGoc;

                    //if (File.Exists(fileAnh + "DacDiemAI"))
                    //{
                    //    btnDoiAnhGomNhom.Visible = true;
                    //}
                    //else btnDoiAnhGomNhom.Visible = false;

                    string maKhongMoCua = dtr["MaKhongMoCua"].ToString();
                    if (maKhongMoCua.Contains("999"))
                    {
                        lblTieuDe.Text = StaticPool.language != "en-US" ? "KHUÔN MẶT PHÁT HIỆN - NGHI NGỜ GIẢ MẠO" : "FACE - SPOOFING";
                        lblTieuDe.BackColor = Color.FromArgb(255, 128, 0);
                    }
                    else
                    {
                        lblTieuDe.Text = StaticPool.language != "en-US" ? "KHUÔN MẶT PHÁT HIỆN" : "FACE";
                        lblTieuDe.BackColor = Color.FromArgb(2, 68, 141);
                    }

                    if (picAnh.Image != null)
                    {
                        Image image = picAnh.Image;
                        //string imageFile = dtr["FileAnh"].ToString();
                        string chitietJson = dtr["ChiTietJson"].ToString();
                        List<ObjectChiTietJson> list_ChiTietJson = new List<ObjectChiTietJson>();
                        if (chitietJson != "" && chitietJson.Contains("[") && chitietJson.Contains("]"))
                        {
                            list_ChiTietJson = JsonConvert.DeserializeObject<List<ObjectChiTietJson>>(chitietJson);
                        }

                        #region Nếu sử dụng ảnh gốc thì thực hiện vẽ Rectangle lên ảnh
                        Font font = new Font("Arial", 20, FontStyle.Bold, GraphicsUnit.Pixel);
                        Font fontNho = new Font("Arial", 14, FontStyle.Bold, GraphicsUnit.Pixel);
                        SolidBrush brushYellow = new SolidBrush(Color.Yellow);
                        Pen penYellow = new Pen(Color.Yellow, 2);
                        Pen penRed = new Pen(Color.Red, 2);

                        if (true)
                        {
                            using (Graphics g = Graphics.FromImage(image))
                            {
                                int khoangCach = 40;

                                //ve hcn face
                                int FaceRecX = Convert.ToInt32(dtr["FaceRecX"].ToString());
                                int FaceRecY = Convert.ToInt32(dtr["FaceRecY"].ToString());
                                int FaceRecWidth = Convert.ToInt32(dtr["FaceRecWidth"].ToString());
                                int FaceRecHeight = Convert.ToInt32(dtr["FaceRecHeight"].ToString());
                                g.DrawRectangle(penRed, new Rectangle(FaceRecX, FaceRecY, FaceRecWidth, FaceRecHeight));

                                //string listRecString = dtr["ListRec"].ToString();
                                //List<Rectangle> listRecs = JsonConvert.DeserializeObject<List<Rectangle>>(listRecString);
                                //Rectangle[] recs = listRecs.ToArray();
                                //g.DrawRectangles(penRed, recs);

                                //ve ten nhan vien
                                //for (int i = 0; i < list_ChiTietJson.Count; i++)
                                //{
                                //    ObjectChiTietJson obChiTietJson = list_ChiTietJson[i];
                                //    if (obChiTietJson.tenNhanvien != "")
                                //    {
                                //        Rectangle rec = new Rectangle(obChiTietJson.facex, obChiTietJson.facey, obChiTietJson.facew, obChiTietJson.faceh);
                                //        g.DrawRectangle(penYellow2, rec);
                                //        g.DrawString(obChiTietJson.tenNhanvien, font, brushYellow, obChiTietJson.facex, obChiTietJson.facey - khoangCach);
                                //    }
                                //}
                            }
                        }
                        #endregion
                    }

                    currentMaUID = dtr["MaUID"].ToString();
                    currentDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());

                    EventDateTime_current = DateTime.Parse(dtr["EventDateTime"].ToString());
                    MaSoDiemGS_current = Convert.ToInt32(dtr["CameraID"].ToString());
                }

                if (picAnh.Image != null)
                {
                    MainForm.configs.SaveImage((Bitmap)picAnh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private class HienThiDTGrid
        {
            // constructor
            public HienThiDTGrid()
            {
                eventDateTime = DateTime.Now;
                tenNhanVien = "";
                idEvent = -1;
                bangEvent = "";
                phongBan = "";
                masoNhanVien = "";
                chucVu = "";
                maKhongMoCua = "";
                tenCam = "";

                namSinh = "";
                bietDanh = "";
                vuViec = "";
                donViCanCanhBao = "";
                isMoCua = false;
                trangThaiKiemDuyet = 0;
                ghiChuKiemDuyet = "";
                nguoiKiemDuyet = "";

                fileAnhKhuonMat = "";
                fileAnhToanCanh = "";
                ipMayXuLy = "";
            }

            public DateTime eventDateTime { get; set; }
            public string tenNhanVien { get; set; }
            public Int64 idEvent { get; set; }
            public string bangEvent { get; set; }
            public string phongBan { get; set; }
            public string masoNhanVien { get; set; }
            public string chucVu { get; set; }
            public string maKhongMoCua { get; set; }
            public string tenCam { get; set; }
            public string namSinh { get; set; }
            public string bietDanh { get; set; }
            public string vuViec { get; set; }
            public string donViCanCanhBao { get; set; }
            public int trangThaiKiemDuyet { get; set; }
            public string ghiChuKiemDuyet { get; set; }
            public string nguoiKiemDuyet { get; set; }
            public bool isMoCua { get; set; }

            public string fileAnhKhuonMat { get; set; }
            public string fileAnhToanCanh { get; set; }
            public string ipMayXuLy { get; set; }


        }
        private class HienThiDTGridExcel
        {
            // constructor
            public HienThiDTGridExcel()
            {
                stt = "";
                ngay = "";
                gio = "";
                tenCam = "";
                tenNhanVien = "";
                eventDateTime = DateTime.Now;
            }


            public string stt { get; set; }
            public string ngay { get; set; }
            public string gio { get; set; }
            public string tenCam { get; set; }
            public string tenNhanVien { get; set; }
            public DateTime eventDateTime { get; set; }
        }
        private class BaoCaoSuKien
        {
            // constructor
            public BaoCaoSuKien()
            {
                commandDK = "";
                listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
            }

            public string commandDK { get; set; }
            public List<ListDateTimeTimKiem> listDateTimeTimKiems { get; set; }
        }


        #region Các chức năng menu
        private void cmiDangKyKhuonMat_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (dataGridView1.RowCount > 0 && dataGridView1.CurrentRow != null)
            //    {
            //        int idFaceEvent = Convert.ToInt32(dataGridView1.CurrentRow.Cells["IDEvent"].Value.ToString());
            //        DateTime evDateTime = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["NgayGioFull"].Value.ToString());
            //        frmDangKyKhuonMat frm = new frmDangKyKhuonMat();
            //        frm.isDangKy = true;
            //        frm.dtEvent = evDateTime;
            //        frm.idFaceEvent = idFaceEvent;
            //        frm.ShowDialog(this);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Logger.ERROR(ex.ToString());
            //}            
        }

        private void cmiCopyAnh_Click(object sender, EventArgs e)
        {
            btnCopyAnh_Click(null, null);
        }

        private void cmiXoaDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.BCSuKien.Contains("Xoa=True"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xóa thông tin này ?" : "Are you sure you want to delete this information?";
                    if (frm.ShowDialog() == DialogResult.OK && dataGridView.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                            string command = "update " + bangEvent + " set isXoaTam = '1' where ID = " + idFaceEvent + "";
                            if (MainForm.configs.ExecuteCommand(command))
                            {
                                dataGridView.Rows.RemoveAt(row.Index);
                            }
                        }
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog(this);
                }

               
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void cmiXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.BCSuKien.Contains("Sua=True"))
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                            if (frm.LyDo == (StaticPool.language != "en-US" ? "Bỏ qua" : "Ignored"))
                            {
                                string command = "update " + bangEvent + " set TrangThaiKiemDuyet = 2, NguoiKiemDuyet = N'" + MainForm.configs.currentUser.Name + "' where ID = " + idFaceEvent + "";
                                if (MainForm.configs.ExecuteCommand(command))
                                {
                                    row.Cells["NguoiXuLyColumn"].Value = MainForm.configs.currentUser.Name;
                                    row.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Bỏ qua" : "Ignored";
                                    row.Cells["GhiChuXuLyColumn"].Value = "";

                                }
                            }
                            else
                            {
                                string command = "update " + bangEvent + " set TrangThaiKiemDuyet = 1, NguoiKiemDuyet = N'" + MainForm.configs.currentUser.Name + "', GhiChuKiemDuyet = N'" + frm.LyDo + "' where ID = " + idFaceEvent + "";
                                if (MainForm.configs.ExecuteCommand(command))
                                {
                                    row.Cells["NguoiXuLyColumn"].Value = MainForm.configs.currentUser.Name;
                                    row.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Đã xử lý" : "Processed";
                                    row.Cells["GhiChuXuLyColumn"].Value = frm.LyDo;
                                }
                            }
                        }
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void cmiXacNhanBoQua_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.BCSuKien.Contains("Sua=True"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xác nhận BỎ QUA thông tin này ?" : "Are you sure you want to confirm SKIP this information?";
                    if (frm.ShowDialog() == DialogResult.OK && dataGridView.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                            string command = "update " + bangEvent + " set TrangThaiKiemDuyet = 2, NguoiKiemDuyet = N'" + MainForm.configs.currentUser.Name + "' where ID = " + idFaceEvent + "";
                            if (MainForm.configs.ExecuteCommand(command))
                            {
                                row.Cells["NguoiXuLyColumn"].Value = MainForm.configs.currentUser.Name;
                                row.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Bỏ qua" : "Ignored";
                                row.Cells["GhiChuXuLyColumn"].Value = "";

                            }
                        }
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        #endregion

        #region Hiển thị danh sách đối tượng để lựa chọn
        Int64 idNhanVien = -1;
        private void btnCanBo_Click(object sender, EventArgs e)
        {
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.isChonNhanVien = true;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.nhanVien != null)
                {
                    txtTenNhanVienTimKiem.Text = frm.nhanVien.HoTen + StaticPool.language != "en-US" ? "; năm sinh: " : ";Year of birth: " + frm.nhanVien.NamSinh + StaticPool.language != "en-US" ? "; CCCD: " : ";Card ID: " + frm.nhanVien.BietDanh + ";Email: " + frm.nhanVien.VuViec;
                    idNhanVien = frm.nhanVien.ID;
                }
                else
                {
                    txtTenNhanVienTimKiem.Text = "";
                    idNhanVien = -1;
                }
            }
            else
                txtTenNhanVienTimKiem.Text = "";
        }
        #endregion

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True"))
                {
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg.VeHinhBS.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgDacDiemAI
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg

                    string imageFile = currentFileAnhKM;
                    string fileDacDiem = currentFileAnhKM.Replace("KM.jpg", "DacDiemAI");

                    DateTime now = MainForm.configs.GetDateTimeFromServer();
                    string pathFileAnh = "";
                    pathFileAnh = MainForm.configs.CreateImageFolder_DKXeThang() + "\\" + "NV_" + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";

                    if (File.Exists(fileDacDiem))
                    {
                        File.Copy(currentFileAnhGoc, pathFileAnh, true);
                        File.Copy(currentFileAnhKM, pathFileAnh + "KM.jpg", true);
                        File.Copy(currentFileAnhKM.Replace("KM.jpg","DacDiemAI"), pathFileAnh + "DacDiemAI", true);

                        frmChiTietNguoiCB frm = new frmChiTietNguoiCB();
                        frm.hienAnhDangKyNhanh(pathFileAnh);

                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            if (MainForm.configs.AddNhanVien(frm.ThongTinNhanVien))
                            {
                                MainForm.configs.LoadNhanviens();

                                //frmQuestion frmNew = new frmQuestion();
                                //frmNew.Message = "Bạn có muốn đồng bộ dữ liệu không?";
                                //if (frmNew.ShowDialog() == DialogResult.OK)
                                //{
                                    MainForm.configs.UpdateCapNhapThongTin();
                                    //gui lenh cap nhat du lieu sang FaceVerifyBienBac
                                    MainForm.configs.isGuiLenhCapNhatThongTin = true;
                                //}
                            }
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ chất lượng đăng ký mẫu" : "Photos are not of good enough quality for registration";
                        frm.ShowDialog(this);
                    } 
                        
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
                {
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg.VeHinhBS.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgDacDiemAI
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg

                    string imageFile = currentFileAnhKM;
                    string fileDacDiem = currentFileAnhKM.Replace("KM.jpg", "DacDiemAI");

                    DateTime now = MainForm.configs.GetDateTimeFromServer();
                    string pathFileAnh = "";
                    pathFileAnh = MainForm.configs.CreateImageFolder_DKXeThang() + "\\" + "NV_" + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                    
                    if (File.Exists(fileDacDiem))
                    {
                        File.Copy(currentFileAnhGoc, pathFileAnh, true);
                        File.Copy(currentFileAnhKM, pathFileAnh + "KM.jpg", true);
                        File.Copy(currentFileAnhKM.Replace("KM.jpg", "DacDiemAI"), pathFileAnh + "DacDiemAI", true);

                        frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
                        frm.fileAnhBoSungNhanh = pathFileAnh;
                        frm.ShowDialog(this);
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ chất lượng đăng ký mẫu" : "Photos are not of good enough quality for registration";
                        frm.ShowDialog(this);
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnDoiAnhGomNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmHienAnhGomNhom frm = new frmHienAnhGomNhom();
                frm.MaUID = currentMaUID;
                frm.EVDateTime = currentDateTime;
                frm.IDEventMin = currentIDEvent;
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void tssKiemDuyetKM_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True"))
                {
                    //foreach (DataGridViewRow row in dataGridView.SelectedRows)
                    if (dataGridView.SelectedRows.Count == 1)
                    {
                        Int64 idEvent = Convert.ToInt64(dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString());
                        string tenBang = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                        string command = "select KiemDuyetKM, GhiChuKiemDuyet from " + tenBang + " where ID = " + idEvent;
                        DataTable dt = MainForm.configs.GetTable(command);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            DataRow dtr = dt.Rows[0];
                            int kiemDuyetKM = Convert.ToInt32(dtr["KiemDuyetKM"].ToString());
                            string ghiChuKiemDuyet = dtr["GhiChuKiemDuyet"].ToString();
                            frmKiemDuyetKhuonMat frm = new frmKiemDuyetKhuonMat();
                            frm.KiemDuyetKM = kiemDuyetKM;
                            frm.LyDoKiemDuyet = ghiChuKiemDuyet;
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string command_update = "update " + tenBang + " set KiemDuyetKM = " + frm.KiemDuyetKM + ", GhiChuKiemDuyet = N'" + frm.LyDoKiemDuyet + "' where ID = " + idEvent;
                                //Clipboard.SetText(command_update);
                                //MessageBox.Show(command_update);
                                if (!MainForm.configs.ExecuteCommand(command_update))
                                {
                                    frmMessage frmM = new frmMessage();
                                    frmM.Message = StaticPool.language != "en-US" ? "Lỗi lưu dữ liệu SQL" : "Error saving data";
                                    frmM.ShowDialog();
                                }
                            }
                        }
                    }
                    else if (dataGridView.SelectedRows.Count > 1)
                    {
                        frmQuestion frmQ = new frmQuestion();
                        frmQ.Message = StaticPool.language != "en-US" ? "Kiểm duyệt cho " : "Approved for " + dataGridView.SelectedRows.Count + StaticPool.language != "en-US" ? " hồ sơ?" : " events";
                        if (frmQ.ShowDialog() == DialogResult.OK)
                        {
                            frmKiemDuyetKhuonMat frm = new frmKiemDuyetKhuonMat();
                            //frm.KiemDuyetKM = kiemDuyetKM;
                            //frm.LyDoKiemDuyet = ghiChuKiemDuyet;
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                foreach (DataGridViewRow row in dataGridView.SelectedRows)
                                {
                                    Int64 idEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                                    string tenBang = row.Cells["BangEventColumn"].Value.ToString();

                                    string command_update = "update " + tenBang + " set KiemDuyetKM = " + frm.KiemDuyetKM + ", GhiChuKiemDuyet = N'" + frm.LyDoKiemDuyet + "' where ID = " + idEvent;
                                    if (!MainForm.configs.ExecuteCommand(command_update))
                                    {
                                        frmMessage frmM = new frmMessage();
                                        frmM.Message = StaticPool.language != "en-US" ? "Lỗi lưu dữ liệu SQL" : "Error saving data";
                                        frmM.ShowDialog();
                                    }
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }

        #region Chức năng xuất dữ liệu ra file excel
        private void btnXuatExcell_Click(object sender, EventArgs e)
        {
            //if (dataGridView.Rows.Count > 0)
            //{
            //    ExportDGV.PrintTitle = "BÁO CÁO SỰ KIỆN PHÁT HIỆN KHUÔN MẶT";
            //    ExportDGV.PrintTitleDetail1 = printTitle1;
            //    ExportDGV.PrintTitleDetail2 = printTitle2;
            //    ExportDGV.CompanyName = MainForm.configs.companyName;
            //    ExportDGV.CompanyAddress = MainForm.configs.companyAddress;
            //    ExportDGV.IsLanscape = true;
            //    ExportDGV.FastExport = false;
            //    ExportDGV.HeaderHeight = 30;
            //    ExportDGV.DisplayPrintOption = true;
            //    ExportDGV.PrintDateTime = false;
            //    ExportDGV.PrintNotice = false;
            //    ExportDGV.FitToPageWidth = false;
            //    ExportDGV.Export(dataGridView);
            //}
            frmQuestion frm = new frmQuestion();
            frm.Message = StaticPool.language != "en-US" ? "Bạn muốn xuất dữ liệu excel cho " : "Do you want to export excel data for " + hienThiDTGrids.Count.ToString() + StaticPool.language != "en-US" ? " bản ghi?" : " events?";
            if (frm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (hienThiDTGrids.Count > 0)
                    {
                        ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                        using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo("BaoCaoKhuonMat.xlsx")))
                        {
                            //create an instance of the the first sheet in the loaded file
                            ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                            worksheet.Cells[1, 1].Value = StaticPool.language != "en-US" ? "Báo cáo số liệu nhận dạng khuôn mặt từ " : "Report facial recognition metrics from " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + StaticPool.language != "en-US" ? " đến ": " to " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                            for (int i = 0; i < hienThiDTGrids.Count; i++)
                            {
                                worksheet.Cells[3 + i, 1].Value = (i + 1).ToString();
                                worksheet.Cells[3 + i, 2].Value = hienThiDTGrids[i].eventDateTime.ToString("dd/MM/yyyy");
                                worksheet.Cells[3 + i, 3].Value = hienThiDTGrids[i].eventDateTime.ToString("HH:mm:ss");
                                worksheet.Cells[3 + i, 4].Value = hienThiDTGrids[i].tenCam;
                                worksheet.Cells[3 + i, 5].Value = hienThiDTGrids[i].tenNhanVien;
                                worksheet.Cells[3 + i, 6].Value = hienThiDTGrids[i].bietDanh;
                                worksheet.Cells[3 + i, 7].Value = hienThiDTGrids[i].vuViec;
                                worksheet.Cells[3 + i, 8].Value = hienThiDTGrids[i].ipMayXuLy;
                                worksheet.Cells[3 + i, 9].Value = hienThiDTGrids[i].fileAnhKhuonMat;
                                worksheet.Cells[3 + i, 10].Value = hienThiDTGrids[i].fileAnhToanCanh;
                            }

                            //string anhSave = MainForm.configs.CreateImageFolderSaveAnh();

                            //string fileAnh = anhSave + "/TocDo_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";
                            string fileAnh = Application.StartupPath + "/Excel/BaoCaoKM_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + ".xlsx";


                            //save the changes
                            excelPackage.SaveAs(fileAnh);
                            if (fileAnh != "" && File.Exists(fileAnh))
                            {
                                Process process = new Process();
                                ProcessStartInfo startInfo = new ProcessStartInfo();
                                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                                startInfo.FileName = "cmd.exe";

                                //startInfo.Arguments = "/c ffmpeg.exe -i " + input + " -t 12 -c:v libx264 -preset veryfast " + output;
                                startInfo.Arguments = "/c " + fileAnh;
                                //ffmpeg.exe -i 
                                process.StartInfo = startInfo;
                                process.Start();
                            }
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
        #endregion

        #region Chức năng nút Copy ảnh
        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                if (picAnh.Image != null)
                {
                    string filePath = currentFileAnhGoc + ".VeHinhKM.jpg";
                    saveFileDialog1.FileName = filePath.Substring(filePath.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        //// create video source
                        //string copyAdrress = saveFileDialog1.FileName;
                        //System.IO.File.Copy(filePath, copyAdrress);
                        Bitmap currentPicAnh = new Bitmap(picAnh.Image);
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            MainForm.configs.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            { 
                MessageBox.Show(ex.ToString());
                //logger.Error(ex.ToString());
            }
        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    if (picAnh.Image != null && currentFileAnhGoc != "")
                    {
                        saveFileDialog1.FileName = currentFileAnhGoc.Substring(currentFileAnhGoc.LastIndexOf("\\") + 1);
                        if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                        {

                            Bitmap currentPicAnh = MainForm.configs.DownloadImage(currentFileAnhGoc, "", "");
                            if (currentPicAnh != null)
                            {
                                string copyAdrress = saveFileDialog1.FileName;
                                MainForm.configs.SaveImage(currentPicAnh, copyAdrress);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }

                //tai hang loat file
                //for (int i = 0; i < dataGridView.Rows.Count; i++)
                //{
                //    Int64 idEvent = Convert.ToInt64(dataGridView.Rows[i].Cells["IDEventColumn"].Value.ToString());
                //    currentIDEvent = idEvent;
                //    string bangEvent = dataGridView.Rows[i].Cells["BangEventColumn"].Value.ToString();

                //    string command = "select top(1) * from " + bangEvent + " where ID = " + idEvent;
                //    DataTable dt = MainForm.configs.GetTable(command);
                //    if (dt != null && dt.Rows.Count > 0)
                //    {
                //        DataRow dtr = dt.Rows[0];
                //        string ipMayXuLy = dtr["IPMayXuLy"].ToString();             
                //        string fileAnhGoc = dtr["FileAnhGoc"].ToString();
                //        string fileAnh = dtr["FileAnh"].ToString(); //anh crop khuon mat

                //        currentFileAnh = fileAnh;
                //        currentFileAnhGoc = fileAnhGoc;


                //        //string tenFile = Path.GetFileName(fileAnhGoc);
                //        //string output = "C:\\anhCopy\\KhuonMat\\" + tenFile;
                //        ////if (File.Exists(fileAnh) && !File.Exists(output))
                //        ////{
                //        ////    File.Copy(fileAnh, "C:\\anhCopy\\BienSo\\" + tenFile);
                //        ////}
                //        //Bitmap bmp = MainForm.configs.taiAnh(fileAnhGoc, ipMayXuLy);
                //        //if (bmp != null && !File.Exists(output))
                //        //{
                //        //    MainForm.configs.SaveImage(bmp, output);
                //        //}

                //        string tenFile = Path.GetFileName(fileAnhGoc);             
                //        Bitmap bmp = MainForm.configs.taiAnh(fileAnhGoc, ipMayXuLy);
                //        if (bmp != null)
                //        {
                //            string filePath = currentFileAnhGoc;
                //            //CopyFileAnh(filePath);
                //            saveFileDialog1.FileName = filePath.Substring(filePath.LastIndexOf("\\") + 1);
                //            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                //            {
                //                // create video source
                //                string copyAdrress = saveFileDialog1.FileName;
                //                MainForm.configs.SaveImage(bmp, copyAdrress);
                //                //System.IO.File.Copy(filePath, copyAdrress);
                //            }


                //        }
                //    }

                //}
                //MessageBox.Show("daxong");

                //Int64 idEvent = Convert.ToInt64(dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString());
                //currentIDEvent = idEvent;
                //string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();

                //string command = "select top(1) * from " + bangEvent + " where ID = " + idEvent;
                //DataTable dt = MainForm.configs.GetTable(command);
                //if (dt != null && dt.Rows.Count > 0)
                //{
                //    DataRow dtr = dt.Rows[0];
                //    string ipMayXuLy = dtr["IPMayXuLy"].ToString();
                //    string fileAnhGoc = dtr["FileAnhGoc"].ToString();
                //    string fileAnhKM = dtr["FileAnh"].ToString(); //anh crop khuon mat

                //    currentFileAnhKM = fileAnhKM;
                //    currentFileAnhGoc = fileAnhGoc;

                //    string tenFile = Path.GetFileName(fileAnhGoc);
                //    string fileAnhToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(fileAnhGoc, ipMayXuLy);

                //    Bitmap currentPicAnh = MainForm.configs.DownloadImage(fileAnhToanCanh, "", "");
                //    if (currentPicAnh != null)
                //    {
                //        string copyAdrress = saveFileDialog1.FileName;
                //        MainForm.configs.SaveImage(currentPicAnh, copyAdrress);
                //    }

                //    //Bitmap bmp = MainForm.configs.taiAnh(fileAnhGoc, ipMayXuLy);
                //    //if (bmp != null)
                //    //{
                //    //    string filePath = currentFileAnhGoc;
                //    //    //CopyFileAnh(filePath);
                //    //    saveFileDialog1.FileName = filePath.Substring(filePath.LastIndexOf("\\") + 1);
                //    //    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                //    //    {
                //    //        // create video source
                //    //        string copyAdrress = saveFileDialog1.FileName;
                //    //        MainForm.configs.SaveImage(bmp, copyAdrress);
                //    //        //System.IO.File.Copy(filePath, copyAdrress);
                //    //    }


                //    //}
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void CopyFileAnh(string filePath)
        {
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        // create video source
                        string copyAdrress = saveFileDialog1.FileName;
                        System.IO.File.Copy(filePath, copyAdrress);
                    }
                }
            }
            catch (Exception ex)
            {
                //logger.Error(ex.ToString());
            }
        }
        #endregion

        #region Chức năng zoom số ảnh toàn cảnh
        private void btnBatZoom_Click(object sender, EventArgs e)
        {            
            if (picAnh.Image != null)
            {
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");

                panelXemAnh.Visible = true;
            }
        }
        #endregion

        #region Chức năng checking
        private void btnHienChonTracking_Click(object sender, EventArgs e)
        {
            dataGridView.Columns["ChonColumn"].Visible = !dataGridView.Columns["ChonColumn"].Visible;
            btnTracking.Visible = dataGridView.Columns["ChonColumn"].Visible;
        }

        private void btnTracking_Click(object sender, EventArgs e)
        {
            try
            {
                List<DoiTuongChonTracking> doiTuongChonTrackings = new List<DoiTuongChonTracking>();

                //bỏ qua tích chọn tất cả
                if (dataGridView.Columns["ChonColumn"].Visible)
                {
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        bool isChonIn = Convert.ToBoolean(dataGridView.Rows[i].Cells["ChonColumn"].Value.ToString());
                        if (isChonIn)
                        {
                            DoiTuongChonTracking doiTuongChonTracking = new DoiTuongChonTracking();
                            doiTuongChonTracking.loaiBaoCao = 0;

                            string ngayString = dataGridView.Rows[i].Cells["DateColumn"].Value.ToString();
                            string gioString = dataGridView.Rows[i].Cells["TimeColumn"].Value.ToString();
                            doiTuongChonTracking.ngaygio = DateTime.ParseExact(ngayString + " " + gioString, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            Int64 idEvent = Convert.ToInt64(dataGridView.Rows[i].Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = dataGridView.Rows[i].Cells["BangEventColumn"].Value.ToString();

                            doiTuongChonTracking.idEvent = idEvent;
                            doiTuongChonTracking.bienSo = dataGridView.Rows[i].Cells["TenNhanVienColumn"].Value.ToString();

                            try
                            {    
                                string commandString = "select top 1 * from " + bangEvent + " where ID = " + idEvent + "";

                                DataTable table = MainForm.configs.GetTable(commandString);

                                if (table != null)
                                {
                                    int numRows = table.Rows.Count;
                                    if (numRows > 0)
                                    {
                                        try
                                        {
                                            DataRow dtr = table.Rows[0];
                                            string ipMayXuLy = dtr["IPMayXuLy"].ToString();
                                            string fileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString() + "KM.jpg";
                                            if (MainForm.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhTrungKhop = fileAnhTrungKhop;

                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhTrungKhop = MainForm.configs.layLinkAnh(fileAnhTrungKhop, ipMayXuLy);

                                            }

                                            string fileAnhGoc = dtr["FileAnhGoc"].ToString();
                                            if (MainForm.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhGoc = fileAnhGoc;
                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhGoc = MainForm.configs.layLinkAnh(fileAnhGoc, ipMayXuLy);

                                            }
                                            string fileAnh = dtr["FileAnh"].ToString();
                                            if (MainForm.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhKM = fileAnh + "KM.jpg";

                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhKM = MainForm.configs.layLinkAnh(fileAnh + "KM.jpg", ipMayXuLy);

                                            }

                                            string kinhDoString = dtr["KinhDo"].ToString();
                                            if(kinhDoString != "")
                                            {
                                                double kinhDoDouble = 0;
                                                double.TryParse(kinhDoString, out kinhDoDouble);
                                                doiTuongChonTracking.kinhdo = kinhDoDouble;
                                            }    
                                            string viDoString = dtr["ViDo"].ToString();
                                            if (viDoString != "")
                                            {
                                                double viDoDouble = 0;
                                                double.TryParse(viDoString, out viDoDouble);
                                                doiTuongChonTracking.vido = viDoDouble;
                                            }

                                            doiTuongChonTracking.tenbang = bangEvent;
                                            doiTuongChonTracking.vitri = dtr["LaneLocation"].ToString();

                                            doiTuongChonTrackings.Add(doiTuongChonTracking);

                                            //doiTuongChonTracking.vehicleimagepath = imageFile;
                                            //doiTuongChonTracking.recBienSo = dtr["RecBienSo"].ToString();
                                            //string ChiTietJsonBienSos = dtr["ChiTietJsonBienSos"].ToString();

                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.ToString());
                                            //MessageBox.Show(ex.ToString());
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.ToString());
                                Configuration.logger.Error(ex.ToString());
                            }
                        }
                    }

                    if (doiTuongChonTrackings.Count > 0)
                    {
                        //xắp xếp lại theo ngày giờ
                        doiTuongChonTrackings = doiTuongChonTrackings.OrderBy(o => (o.ngaygio)).ToList();

                        frmBaoCaoVuViecTracking2 frm = new frmBaoCaoVuViecTracking2();                        
                        frm.ListDoiTuongChonTrackings = doiTuongChonTrackings;
                        frm.ShowDialog(this);
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Chưa chọn đối tượng tracking" : "You need to choose an object to track";
                        frm.ShowDialog(this);
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa chọn đối tượng tracking" : "You need to choose an object to track";
                    frm.ShowDialog(this);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion


        // if a key press
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;


            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Enter:
                        btnFind_Click(null, null);
                        break;
                    case Keys.F12:
                        tssKiemDuyetKM_Click(null, null);
                        break;

                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void FullScreen()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Win32.SetWinFullScreen(this.Handle, 0, 0);
        }

        private void frmBCKhuonMat_FormClosing(object sender, FormClosingEventArgs e)
        {
           timkiemWorker.CancelAsync();
        }

        private void btnExcelTatCa_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (hienThiDTGrid_Excels.Count > 0)
            //    {
            //        ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            //        using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo("DanhSach.xlsx")))
            //        {
            //            //create an instance of the the first sheet in the loaded file
            //            ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
            //            worksheet.Cells[1, 1].Value = "Báo cáo số liệu nhận dạng khuôn mặt từ " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + " đến " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
            //            for (int i = 0; i < hienThiDTGrid_Excels.Count; i++)
            //            {
            //                worksheet.Cells[3 + i, 1].Value = (i+1).ToString();
            //                worksheet.Cells[3 + i, 2].Value = hienThiDTGrid_Excels[i].ngay;
            //                worksheet.Cells[3 + i, 3].Value = hienThiDTGrid_Excels[i].gio;
            //                worksheet.Cells[3 + i, 4].Value = hienThiDTGrid_Excels[i].tenCam;
            //                worksheet.Cells[3 + i, 5].Value = hienThiDTGrid_Excels[i].tenNhanVien;
            //            }

            //            //string anhSave = MainForm.configs.CreateImageFolderSaveAnh();

            //            //string fileAnh = anhSave + "/TocDo_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";
            //            string fileAnh = Application.StartupPath + "/Excel/BaoCao_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + ".xlsx";


            //            //save the changes
            //            excelPackage.SaveAs(fileAnh);
            //            if (fileAnh != "" && File.Exists(fileAnh))
            //            {
            //                Process process = new Process();
            //                ProcessStartInfo startInfo = new ProcessStartInfo();
            //                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            //                startInfo.FileName = "cmd.exe";

            //                //startInfo.Arguments = "/c ffmpeg.exe -i " + input + " -t 12 -c:v libx264 -preset veryfast " + output;
            //                startInfo.Arguments = "/c " + fileAnh;
            //                //ffmpeg.exe -i 
            //                process.StartInfo = startInfo;
            //                process.Start();
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //MessageBox.Show(ex.ToString());
            //    Configuration.logger.Error(ex.ToString());
            //}
        }

        private void btnVideo_Click(object sender, EventArgs e)
        {
            try
            {
                string commandGetinfor_GhiHinh = "select top(1) * from tblRecordingFile where CameraID = " + MaSoDiemGS_current + " and CreationTime <= '" + EventDateTime_current + "' order by id desc";
                DataTable dt = MainForm.configs.databaseConnection_Cam.GetTable(commandGetinfor_GhiHinh);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    string fileGhiHinh = dtr["Location"].ToString();
                    DateTime CreationTime = Convert.ToDateTime(dtr["CreationTime"].ToString());
                    double deltatime = (EventDateTime_current - CreationTime).TotalSeconds;
                    MainForm.configs.MoVideoTuView100(deltatime, fileGhiHinh);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnLui_Click(object sender, EventArgs e)
        {
            try
            {
                int currentIndex = dataGridView.CurrentRow.Index;
                string datetime_string = dataGridView.CurrentRow.Cells["DateColumn"].Value.ToString() + " " + dataGridView.CurrentRow.Cells["TimeColumn"].Value.ToString();

                for (int i = 0; i < 100; i++)
                {
                    int index = currentIndex - i - 1;
                    if (index >= 0)
                    {
                        string datetime_string_ = dataGridView.Rows[index].Cells["DateColumn"].Value.ToString() + " " + dataGridView.Rows[index].Cells["TimeColumn"].Value.ToString();

                        if (datetime_string != datetime_string_)
                        {
                            dataGridView.CurrentCell = dataGridView[0, index];
                            hienThongTin(dataGridView.Rows[index]);
                            break;
                        }
                    }
                    else
                        break;
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnTien_Click(object sender, EventArgs e)
        {
            try
            {
                int currentIndex = dataGridView.CurrentRow.Index;
                string datetime_string = dataGridView.CurrentRow.Cells["DateColumn"].Value.ToString() + " " + dataGridView.CurrentRow.Cells["TimeColumn"].Value.ToString();

                for (int i = 0; i < 100; i++)
                {
                    int index = currentIndex + i + 1;
                    if (index >= 0)
                    {
                        string datetime_string_ = dataGridView.Rows[index].Cells["DateColumn"].Value.ToString() + " " + dataGridView.Rows[index].Cells["TimeColumn"].Value.ToString();

                        if (datetime_string != datetime_string_)
                        {
                            dataGridView.CurrentCell = dataGridView[0, index];
                            hienThongTin(dataGridView.Rows[index]);
                            break;
                        }
                    }
                    else
                        break;
                }

            }
            catch (Exception ex)
            {

                Configuration.logger.Error(ex.ToString());
            }
        }
    }
}
