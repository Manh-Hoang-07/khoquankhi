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
using Nest;
using System.Diagnostics;
using static SilverSea.Video.Tools.CHCNetSDK;
using System.Threading;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Records;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Models;

namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    public partial class frmBCAnNinh : Form
    {

        private LoaiCanhBaoAnNinh loaiBaoCaoAnNinh = LoaiCanhBaoAnNinh.DamDong;


        private DateTime dateFrom = DateTime.Now;
        private DateTime dateTo = DateTime.Now;
        private bool xacNhanXoa = false;
        private int indexSapXep = 0;
        private double doTinCayTimKiem = 0;

        private string printTitle1 = "";
        private string printTitle2 = "";
        private List<EventCond> commandDK = new List<EventCond>();

        private string currentMaUID = "";
        private Int64 currentIDEvent = 0;
        private DateTime currentDateTime = DateTime.Now;

        private string fileAnhDoiTuong = "";
        private string fileAnhToanCanh = "";
        private string fileAnhToanCanhVeHinh = "";

        private string ipMayXuLy = "";
        private string recodingPath = "";

        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 10;
        private int tongsoBanGhi = 0;

        public frmBCAnNinh()
        {
            InitializeComponent();

        }

        /// <summary>Tên cảnh báo hiển thị trên lưới / tiêu đề ảnh.</summary>
        private static string TenCanhBao(LoaiCanhBaoAnNinh loai)
        {
            bool vi = StaticPool.language != "en-US";
            switch (loai)
            {
                case LoaiCanhBaoAnNinh.DamDong: return vi ? "Đám đông" : "CROWD";
                case LoaiCanhBaoAnNinh.VungCam: return vi ? "VÙNG CẤM" : "PROHIBITED ZONE";
                case LoaiCanhBaoAnNinh.KhoiChay: return vi ? "KHÓI CHÁY" : "FIRE SMOKE";
                case LoaiCanhBaoAnNinh.VungCamKM: return vi ? "VÙNG CẤM (KHUÔN MẶT)" : "PROHIBITED ZONE";
                case LoaiCanhBaoAnNinh.DanhNhau: return vi ? "ĐÁNH NHAU" : "FIGHT WARNING";
                default: return "";
            }
        }

        /// <summary>Tên hiển thị của từng loại trong combo "Loại báo cáo" (theo bản OEM).</summary>
        private static string TenLoaiTrongCombo(LoaiCanhBaoAnNinh loai)
        {
            bool btltd = StaticPool.oemInfo == "BTLTD";
            switch (loai)
            {
                case LoaiCanhBaoAnNinh.DamDong: return "Cảnh báo đám đông";
                case LoaiCanhBaoAnNinh.VungCam: return "Người xâm nhập vùng cấm";
                case LoaiCanhBaoAnNinh.KhoiChay: return "Cảnh báo khói/cháy";
                case LoaiCanhBaoAnNinh.VungCamKM: return btltd ? "Xâm nhập vùng cấm (Khuôn mặt)" : "Người nằm xuống";
                case LoaiCanhBaoAnNinh.DanhNhau: return "Cảnh báo đánh nhau";
                default: return loai.ToString();
            }
        }

        private void frmBaoCaoAN_Load(object sender, EventArgs e)
        {
            try
            {
                StaticPool.NapComboLoaiAnNinh(cbxLoaiBaoCao, TenLoaiTrongCombo);
                lblTieuDe.BackColor =
                lblDieuKienTimKiem.BackColor =
                btnCopyAnhGoc.BackColor =
                btnCopyAnh.BackColor =
                lblNgayGio.BackColor =
                StaticPool.SilverSeaColors.Color_PanelTop;

                cbxKiemDuyet.SelectedIndex = 0;
                cbxLoaiBaoCao.SelectedIndex = 0;

                pageRows = AppState.configs.soBanGhiPhanTrang;

                if (AppState.configs.soBanGhiPhanTrang >= 10000000)
                {
                    toolStripPaging.Visible = false;
                    dataGridView.Height += 31;
                }


                cbxCamera.Items.Clear();
                cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
                foreach (CameraItem cam in AppState.configs.LoadCameraItems())
                    cbxCamera.Items.Add(cam);

                cbxCamera.SelectedIndex = 0;

                cbxSapXep.SelectedIndex = 0;
                doTinCayTimKiem = (double)numDoTinCay.Value;

                dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
                dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }            
        }

        private void numDoTinCay_ValueChanged(object sender, EventArgs e)
        {
            doTinCayTimKiem = (double)numDoTinCay.Value;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                loaiBaoCaoAnNinh = (LoaiCanhBaoAnNinh)cbxLoaiBaoCao.SelectedIndex;
                xacNhanXoa = chkDuLieuLuuTam.Checked;

                resetThongTin();

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();

                dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

                if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                {
                    commandDK.Add(new EventCond("indexCamera", "=", ((CameraItem)cbxCamera.SelectedItem).No));
                }


                //Cảnh báo đánh nhau
                //Người xâm nhập vùng cấm
                //Cảnh báo đám đông


                if (doTinCayTimKiem > 0)
                    commandDK.Add(new EventCond("Confidence", ">=", (double)doTinCayTimKiem));

                if (cbxKiemDuyet.SelectedIndex > 0)
                    commandDK.Add(new EventCond("TrangThaiKiemDuyet", "=", cbxKiemDuyet.SelectedIndex - 1));

                indexSapXep = cbxSapXep.SelectedIndex;

                picLoading.Visible = true;

                if (!timkiemWorker.IsBusy)
                    timkiemWorker.RunWorkerAsync();


                printTitle1 = StaticPool.language != "en-US" ? "Từ " : "From: " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");

            }
            catch (Exception ex)
            {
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
                confidence = 0;
                confidence_yoloDanhNhau = 0;
                namSinh = "";
                bietDanh = "";
                vuViec = "";
                donViCanCanhBao = "";
                trangThaiKiemDuyet = 0;
                ghiChuKiemDuyet = "";
                nguoiKiemDuyet = "";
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
            public double confidence { get; set; }
            public double confidence_yoloDanhNhau { get; set; }

            public string namSinh { get; set; }
            public string bietDanh { get; set; }
            public string vuViec { get; set; }
            public string donViCanCanhBao { get; set; }
            public int trangThaiKiemDuyet { get; set; }
            public string ghiChuKiemDuyet { get; set; }
            public string nguoiKiemDuyet { get; set; }
        }

        List<HienThiDTGrid> hienThiDTGrids = new List<HienThiDTGrid>();

        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();

                    int soThangTimKiem = 0;
                    bool isContinue = false;
                    #region Tính số tháng tìm kiếm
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
                                soThangTimKiem++;
                        }
                    }
                    #endregion

                    #region Danh sách các ngày tìm kiếm
                    if (soThangTimKiem == 0)
                    {
                        //tim trong cung 1 thang
                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.dateTimeFrom = dateFrom;
                        timkiem.dateTimeTo = dateTo;
                        listDateTimeTimKiems.Add(timkiem);
                    }
                    else if (soThangTimKiem == 1)
                    {
                        //tim trong 2 thang
                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.dateTimeFrom = dateFrom;
                        //ngay dau cua thang sau
                        DateTime ngayDauThangSau = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 23, 59, 59);
                        timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1);
                        listDateTimeTimKiems.Add(timkiem);

                        ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                        timkiem1.dateTimeTo = dateTo;
                        //ngay dau thang
                        timkiem1.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, 1, 0, 0, 0);
                        listDateTimeTimKiems.Add(timkiem1);
                    }
                    else if (soThangTimKiem > 1)
                    {
                        //tim trong thang đầu
                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.dateTimeFrom = dateFrom;
                        //ngay dau cua thang sau
                        DateTime ngayDauThangSau = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 23, 59, 59);
                        timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1);
                        listDateTimeTimKiems.Add(timkiem);

                        //các tháng tiếp theo
                        for (int i = 1; i < soThangTimKiem; i++)
                        {
                            ListDateTimeTimKiem timkiemNew = new ListDateTimeTimKiem();
                            timkiemNew.dateTimeFrom = new DateTime(dateFrom.AddMonths(i).Year, dateFrom.AddMonths(i).Month, 1, 0, 0, 0);
                            //ngay dau cua thang sau
                            DateTime ngayDauThangSauNew = new DateTime(timkiemNew.dateTimeFrom.AddMonths(1).Year, timkiemNew.dateTimeFrom.AddMonths(1).Month, 1, 23, 59, 59);
                            timkiemNew.dateTimeTo = ngayDauThangSauNew.AddDays(-1);
                            listDateTimeTimKiems.Add(timkiemNew);
                        }
                        //add them thang cuoi cung
                        ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                        timkiem1.dateTimeTo = dateTo;
                        timkiem1.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, 1, 0, 0, 0);
                        listDateTimeTimKiems.Add(timkiem1);
                    }
                    #endregion

                    if (isContinue)
                    {
                        hienThiDTGrids = new List<HienThiDTGrid>();


                        for (int i = 0; i < listDateTimeTimKiems.Count; i++)
                        {
                            string loiCanhBao = TenCanhBao(loaiBaoCaoAnNinh);
                            string bangEvent = StaticPool.BangSuKienCuaLoai(loaiBaoCaoAnNinh);
                            var dieuKien = new List<EventCond>(commandDK);
                            dieuKien.Add(new EventCond("XacNhanXoa", "=", xacNhanXoa));
                            DataTable dt = AppState.configs.Repo.Reports.Events(bangEvent, listDateTimeTimKiems[i].dateTimeFrom, listDateTimeTimKiems[i].dateTimeTo, dieuKien);

                            if (dt != null && dt.Rows.Count > 0)
                            {
                                for (int j = 0; j < dt.Rows.Count; j++)
                                {
                                    DataRow dtr = dt.Rows[j];
                                    HienThiDTGrid hienThiDTGrid = new HienThiDTGrid();

                                    hienThiDTGrid.eventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                                    hienThiDTGrid.tenNhanVien = loiCanhBao;
                                    hienThiDTGrid.idEvent = Convert.ToInt64(dtr["ID"].ToString());
                                    hienThiDTGrid.bangEvent = bangEvent;

                                    hienThiDTGrid.tenCam = dtr["ViTri"].ToString();
                                    hienThiDTGrid.trangThaiKiemDuyet = Convert.ToInt32(dtr["TrangThaiKiemDuyet"].ToString());
                                    hienThiDTGrid.nguoiKiemDuyet = dtr["NguoiKiemDuyet"].ToString();
                                    hienThiDTGrid.ghiChuKiemDuyet = dtr["GhiChuKiemDuyet"].ToString();




                                    hienThiDTGrids.Add(hienThiDTGrid);
                                }
                            }

                        }
              

                        if (hienThiDTGrids.Count > 0)
                        {
                            if (indexSapXep == 0)
                                hienThiDTGrids = hienThiDTGrids.OrderByDescending(o => (o.eventDateTime)).ToList();
                            else
                                hienThiDTGrids = hienThiDTGrids.OrderBy(o => (o.eventDateTime)).ToList();

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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
            lblTotal.Text = (StaticPool.language != "en-US" ? "Tổng số :" : "Total: ") + tongsoBanGhi.ToString("n0") + (StaticPool.language != "en-US" ? " bản ghi" : " records");
            dataGridView1_CellClick(null, null);
        }


        private void rebindGridForPageChange()
        {
            // đổ dữ liệu một lượt: tạm tắt tự co dòng/cột trong lúc thêm dòng
            dataGridView.BulkUpdate(rebindGridForPageChangeCore);
        }

        private void rebindGridForPageChangeCore()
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

                    string stt = (i + 1).ToString("n0");                      
                    DateTime evDateTime = dtr.eventDateTime;
                    string ngay = evDateTime.ToString("dd/MM/yyyy");
                    string gio = evDateTime.ToString("HH:mm:ss");  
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
                    string doTinCay = dtr.confidence.ToString();
                    dataGridView.Rows.Add(stt, ngay, gio, dtr.tenCam, doTinCay, dtr.tenNhanVien, dtr.idEvent, dtr.bangEvent, dtr.bietDanh, dtr.vuViec, dtr.donViCanCanhBao, dtr.maKhongMoCua, kiemduyet, ghiChuKiemDuyet, dtr.nguoiKiemDuyet);

                    
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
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

        DateTime EventDateTime_current = DateTime.Now;
        int MaSoDiemGS_current = 0;
        public void hienThongTin(DataGridViewRow row)
        {
            try
            {
                panelXemAnh.Visible = false;
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Bật Zoom" : "Zoom";
                fileAnhDoiTuong = "";
                fileAnhToanCanh = "";
                fileAnhToanCanhVeHinh = "";
                ////Font font = new Font("Arial", 30, FontStyle.Bold, GraphicsUnit.Pixel);



                Int64 idEvent = Convert.ToInt64(dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString());
                currentIDEvent = idEvent;
                string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();

                //D:\DuLieuAnh\2023_Thang_05\30_05_2023\Cam3\095732_338_Cam3_View100ID_63_63_1BBAI.jpg                      SQL[FileAnhGoc]
                //D:\DuLieuAnh\2023_Thang_05\30_05_2023\Cam3\095732_338_Cam3_View100ID_63_63_1BBAI.jpgVHVC1.jpg             SQL[FileAnh]
                //D:\DuLieuAnh\2023_Thang_05\30_05_2023\Cam3\095732_338_Cam3_View100ID_63_63_1BBAI.jpgVHVC1.jpg.jpg         Ko lưu đường dẫn

                //D:\DuLieuAnh\2023_Thang_05\30_05_2023\Cam3\095732_338_Cam3_View100ID_63_63_1BBAI.jpg                      SQL[FileAnhGoc]
                //D:\DuLieuAnh\2023_Thang_05\30_05_2023\Cam3\095732_338_Cam3_View100ID_63_63_1BBAI.jpgVHDD.jpg              SQL[FileAnh]
                //D:\DuLieuAnh\2023_Thang_05\30_05_2023\Cam3\095732_338_Cam3_View100ID_63_63_1BBAI.jpgVHDD.jpg.jpg          Ko lưu đường dẫn

                DataTable dt = AppState.configs.Repo.Reports.Event(bangEvent, idEvent, new[] { "FileAnhGoc", "FileAnh", "EventDateTime", "ViTri", "IPMayXuLy", "MaSoDiemGS" });
                if (dt != null && dt.Rows.Count > 0)
                {


                    DataRow dtr = dt.Rows[0];
                    EventDateTime_current = DateTime.Parse(dtr["EventDateTime"].ToString());
                    MaSoDiemGS_current = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());

                    string loiCanhBao = TenCanhBao(loaiBaoCaoAnNinh);

                    lblNgayGio.Text = loiCanhBao + " -- " + dtr["ViTri"].ToString() + " -- " + DateTime.Parse(dtr["EventDateTime"].ToString()).ToString("dd/MM/yyyy HH:mm:ss");

                    ipMayXuLy = dtr["IPMayXuLy"].ToString();
                    if (AppState.configs.localReport)
                    {
                        if (loaiBaoCaoAnNinh == LoaiCanhBaoAnNinh.VungCam) fileAnhDoiTuong = dtr["FileAnh"].ToString() + "KM.jpg";
                        else fileAnhDoiTuong = dtr["FileAnh"].ToString() + ".jpg";
                        fileAnhToanCanh = dtr["FileAnhGoc"].ToString(); ;
                        fileAnhToanCanhVeHinh = dtr["FileAnh"].ToString();
                        AppState.configs.LoadAnh(fileAnhDoiTuong, picObject);
                        AppState.configs.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                    }
                    else
                    {
                        if (loaiBaoCaoAnNinh == LoaiCanhBaoAnNinh.VungCam) fileAnhDoiTuong = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + "KM.jpg", dtr["IPMayXuLy"].ToString());
                        else fileAnhDoiTuong = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".jpg", dtr["IPMayXuLy"].ToString());
                        fileAnhToanCanh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                        fileAnhToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                            AppState.configs.LoadAnh(fileAnhDoiTuong, picObject);
                            AppState.configs.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                    }
                }
                if (fileAnhToanCanhVeHinh!="")
                {
                    recodingPath = fileAnhToanCanhVeHinh + ".mp4";
                }

                if (picAnh.Image != null)
                {
                    AppState.configs.SaveImage((Bitmap)picAnh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {      
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void resetThongTin()
        {
            try
            {   
                dateFrom = DateTime.Now;
                dateTo = DateTime.Now;

                printTitle1 = "";
                printTitle2 = "";
                commandDK = new List<EventCond>();

                lblTotal.Text = "Total: 0";
                dataGridView.Rows.Clear();
                picLoading.Visible = false;
                toolStripPaging.Enabled = false;
                pagesCount = 1;

                AppState.configs.SetImagePictureBox(picObject, null);
                AppState.configs.SetImagePictureBox(picAnh, null);
                fileAnhDoiTuong = "";
                fileAnhToanCanh = "";
                fileAnhToanCanhVeHinh = "";
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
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

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            dataGridView1_CellClick(null, null);
        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            dataGridView1_CellClick(null, null);
        }

        private void dataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
        }


        
        private void cmiXoaDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                if (AppState.configs.currentUser.Has("event_report.delete"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xóa thông tin này ?" : "Are you sure you want to delete this information?";
                    if (frm.ShowDialog() == DialogResult.OK && dataGridView.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                            var sets = new Dictionary<string, object> { { "XacNhanXoa", true } };

                            if (AppState.configs.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                            {
                                dataGridView.Rows.RemoveAt(row.Index);
                            }
                        }

                        hienThongTin(dataGridView.CurrentRow);
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog();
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
                if (AppState.configs.currentUser.Has("event_report.update"))
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                            if (frm.LyDo == "Bỏ qua")
                            {
                                var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 2 }, { "NguoiKiemDuyet", AppState.configs.currentUser.Name } };
                                if (AppState.configs.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {
                                    row.Cells["NguoiXuLyColumn"].Value = AppState.configs.currentUser.Name;
                                    row.Cells["TrangThaiColumn"].Value = "Bỏ qua";
                                    row.Cells["GhiChuXuLyColumn"].Value = "";
                                }
                            }
                            else
                            {
                                var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 1 }, { "NguoiKiemDuyet", AppState.configs.currentUser.Name }, { "GhiChuKiemDuyet", frm.LyDo } };
                                if (AppState.configs.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {
                                    row.Cells["NguoiXuLyColumn"].Value = AppState.configs.currentUser.Name;
                                    row.Cells["TrangThaiColumn"].Value = "Đã xử lý";
                                    row.Cells["GhiChuXuLyColumn"].Value = frm.LyDo;
                                }
                            }
                        }
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog();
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
                if (AppState.configs.currentUser.Has("event_report.update"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xác nhận BỎ QUA thông tin này ?" : "Are you sure you want to confirm SKIP this information?";
                    if (frm.ShowDialog() == DialogResult.OK && dataGridView.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                            var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 2 }, { "NguoiKiemDuyet", AppState.configs.currentUser.Name } };
                            if (AppState.configs.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                            {
                                row.Cells["NguoiXuLyColumn"].Value = AppState.configs.currentUser.Name;
                                row.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Bỏ qua" : "Ignored";
                                row.Cells["GhiChuXuLyColumn"].Value = "";
                            }
                        }
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void tssKiemDuyetKM_Click(object sender, EventArgs e)
        {
            try
            {
                if (AppState.configs.currentUser.Has("employee.create"))
                {
                    if (dataGridView.SelectedRows.Count == 1)
                    {
                        Int64 idEvent = Convert.ToInt64(dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString());
                        string tenBang = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                        DataTable dt = AppState.configs.Repo.Reports.Event(tenBang, idEvent, new[] { "KiemDuyetKM", "GhiChuKiemDuyet" });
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
                                var sets = new Dictionary<string, object> { { "KiemDuyetKM", frm.KiemDuyetKM }, { "GhiChuKiemDuyet", frm.LyDoKiemDuyet } };
                                if (!AppState.configs.Try(() => AppState.configs.Repo.Reports.UpdateEvent(tenBang, idEvent, sets)))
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
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                foreach (DataGridViewRow row in dataGridView.SelectedRows)
                                {
                                    Int64 idEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                                    string tenBang = row.Cells["BangEventColumn"].Value.ToString();

                                    var sets = new Dictionary<string, object> { { "KiemDuyetKM", frm.KiemDuyetKM }, { "GhiChuKiemDuyet", frm.LyDoKiemDuyet } };
                                    if (!AppState.configs.Try(() => AppState.configs.Repo.Reports.UpdateEvent(tenBang, idEvent, sets)))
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

        private void btnXuatExcell_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                ExportDGV.PrintTitle = StaticPool.language != "en-US" ? "Báo cáo sự kiện cảnh báo" : "Alarm event reporting";
                ExportDGV.PrintTitleDetail1 = printTitle1;
                ExportDGV.PrintTitleDetail2 = printTitle2;
                ExportDGV.CompanyName = AppState.configs.companyName;
                ExportDGV.CompanyAddress = AppState.configs.companyAddress;
                ExportDGV.IsLanscape = true;
                ExportDGV.FastExport = false;
                ExportDGV.HeaderHeight = 30;
                ExportDGV.DisplayPrintOption = true;
                ExportDGV.PrintDateTime = false;
                ExportDGV.PrintNotice = false;
                ExportDGV.FitToPageWidth = false;
                ExportDGV.Export(dataGridView);
            }
        }

        private void picObject_Click(object sender, EventArgs e)
        {
            try
            {
                Bitmap img = AppState.configs.DownloadImage(fileAnhToanCanh, "", "");
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = img;
                frm.ShowDialog();

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }




        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                if (picAnh.Image != null && fileAnhToanCanhVeHinh != "")
                {
                    saveFileDialog1.FileName = fileAnhToanCanhVeHinh.Substring(fileAnhToanCanhVeHinh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = new Bitmap(picAnh.Image);
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            AppState.configs.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                if (picAnh.Image != null && fileAnhToanCanh != "")
                {
                    saveFileDialog1.FileName = fileAnhToanCanh.Substring(fileAnhToanCanh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = AppState.configs.DownloadImage(fileAnhToanCanh, "", "");
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            AppState.configs.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }








        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            if (panelXemAnh.Visible) // bấm lần nữa: tắt zoom
            {
                panelXemAnh.Visible = false;
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Bật Zoom" : "Zoom";
                return;
            }
            if (picAnh.Image != null)
            {
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Tắt Zoom" : "Close zoom";
                btnBatZoom.BringToFront();
                // ảnh được tải nền (LoadAsync) nên phải lưu ảnh HIỆN TẠI ngay lúc bấm Zoom, không lưu lúc chọn dòng
                AppState.configs.SaveImage((Bitmap)picAnh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                panelXemAnh.Visible = true;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html?t=" + DateTime.Now.Ticks);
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
                frm.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnVideo_Click(object sender, EventArgs e)
        {
            string fileDownload = Application.StartupPath + "\\video\\" + recodingPath.Substring(recodingPath.LastIndexOf('\\') + 1);
            if (!System.IO.File.Exists(fileDownload))
            {
                AppState.configs.DownloadVideo(recodingPath, fileDownload, ipMayXuLy);
            }

            if (System.IO.File.Exists(fileDownload))
            {
                System.Diagnostics.Process process = new System.Diagnostics.Process();
                process.StartInfo.FileName = fileDownload;
                process.Start();
            }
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
                    case Keys.Delete:
                        cmiXoaDuLieu_Click(null, null);
                        break;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmBCAnNinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            timkiemWorker.CancelAsync();
        }

        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView.Rows.Clear();
            AppState.configs.SetImagePictureBox(picObject, null);
            AppState.configs.SetImagePictureBox(picAnh, null);
        }

        int numberCut = 0;
        private async void btnXemVideo_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = AppState.configs.Repo.RecordingFiles.GetLatestBefore(MaSoDiemGS_current, EventDateTime_current);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    string fileGhiHinh = dtr["Location"].ToString();
                    DateTime CreationTime = Convert.ToDateTime(dtr["CreationTime"].ToString());
                    double deltatime = (EventDateTime_current - CreationTime).TotalSeconds;
                    DateTime LastWriteTime = Convert.ToDateTime(dtr["LastWriteTime"].ToString());
                    if (LastWriteTime < EventDateTime_current && numberCut == 0)
                    {
                        //Check file exist or not
                        if (MaSoDiemGS_current >= 0)
                        {
                            if (AppState.configs.SendCutFileRequest(MaSoDiemGS_current, Configuration.View100Server_Cam))
                            {
                                await Task.Delay(500);   // chờ máy chủ cắt file, không chặn giao diện
                                numberCut = 1;
                                btnVideo_Click(null, null);
                                numberCut = 0;
                                return;
                            }
                        }
                    }

                    AppState.configs.MoVideoTuView100(deltatime, fileGhiHinh, MaSoDiemGS_current);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
