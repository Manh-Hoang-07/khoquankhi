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
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Models.AI;
using Win32 = STM_KhaiThac_AnNinh.Core.Common.Win32;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using STM_KhaiThac_AnNinh.Forms.Reports.Common;
using STM_KhaiThac_AnNinh.Forms.Reports.Security;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Video;

using STM_KhaiThac_AnNinh.Core.Reports.Export;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Face
{
    public partial class frmBCKhuonMat : Form
    {
        // khoảng thời gian đang tìm kiếm
        DateTime rangeFrom = DateTime.Now, rangeTo = DateTime.Now;
        public frmBCKhuonMat()
        {
            InitializeComponent();
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.FitHeight(panelFilter, flowFilter);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);
            Lang.Apply(this);
            ApplyLanguage();
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền
        }

        /// <summary>Chữ tiếng Anh cho các mục đã đổi chữ trong Designer (bản tiếng Việt nằm trong Designer).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "Face event report";
            btnHienChonTracking.Text = "Select tracking";
            lblTieuDe.Text = "Event image";
            lblDetectedFace.Text = "Detected";
            lblRegisteredFace.Text = "Registered";
            lblThongTinDoiTuong.Text = "Subject information";
            label10.Text = "Card ID"; label12.Text = "Email"; label1.Text = "Phone number";
            btnBatZoom.Text = "Large view"; btnVideo.Text = "View video";
            btnCopyAnh.Text = cmiCopyAnh.Text = "Save image"; btnCopyAnhGoc.Text = "Save original"; btnSaveImage.Text = "Save image"; btnExport.Text = "Export file"; btnDetail.Text = "Details";
            lblTotal.Text = "Total: 0 records";
        }

        private void frmBaoCaoKM_Load(object sender, EventArgs e)
        {
            try
            {
                if (AppState.configs.dsNhom.Count > 0)
                {
                    for (int i = 0; i < AppState.configs.dsNhom.Count; i++)
                    {
                        if (AppState.configs.dsNhom[i] != "")
                            cboNhom.Items.Add(AppState.configs.dsNhom[i]);
                    }
                    cboNhom.Items.Insert(0, StaticPool.language != "en-US" ? "---Tất cả---" : "All");
                }

                pageRows = AppState.configs.soBanGhiPhanTrang;

                if (AppState.configs.soBanGhiPhanTrang >= 10000000)
                    pager.Visible = false;

                foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                    cbxCamera.Items.Add(cam);


                cbxCamera.SelectedIndex = 0;

                cbxSapXep.SelectedIndex = 0;
                cbxHienThi.SelectedIndex = 0;
                cboKhauTrang.SelectedIndex = 0;
                cboKinh.SelectedIndex = 0;

                dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
                dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang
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
        private List<EventCond> commandDK = new List<EventCond>();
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
            // khoảng thời gian lấy từ bộ chọn thời gian; phần tìm kiếm bên dưới vẫn đọc các ô ngày/giờ cũ (đang ẩn)
            if (!time.IsValid)
            {
                MessageBox.Show(ReportText.T("Thời gian bắt đầu phải trước thời gian kết thúc.", "Start time must be before end time."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            rangeFrom = time.From;
            rangeTo = time.To;
            try
            {
                phienTimKiem++;   // trang đang tải dở của lần tìm trước (nếu có) sẽ bị bỏ
                btnDoiTuong.Enabled = true;
                chonKhauTrang = cboKhauTrang.SelectedIndex;
                chonKinh = cboKinh.SelectedIndex;

                resetThongTin();

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();

                dateFrom = rangeFrom;
                dateTo = rangeTo;
                indexSapXep = cbxSapXep.SelectedIndex;

                if (loaiBaoCao == 0)
                {
                    #region ĐK lọc về ID khuôn mặt/ đối tượng
                    if (txtTenNhanVienTimKiem.Text != "")
                    {
                        commandDK.Add(new EventCond("IDNhanVien", "=", (long)idNhanVien));
                    }
                    #endregion

                    #region ĐK lọc về camera
                    if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                    {
                        commandDK.Add(new EventCond("indexCamera", "=", ((CameraItem)cbxCamera.SelectedItem).No));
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
                        commandDK.Add(new EventCond("IsDoiChieuThanhCong", "=", true));
                    }
                    else if (cbxHienThi.SelectedIndex == 2)//Đối tượng không cảnh báo
                    {
                        commandDK.Add(new EventCond("IsDoiChieuThanhCong", "=", false));
                    }
                    else if (cbxHienThi.SelectedIndex == 3)
                    {
                        commandDK.Add(new EventCond("TrangThaiKiemDuyet", "=", 0));
                    }
                    else if (cbxHienThi.SelectedIndex == 4)
                    {
                        commandDK.Add(new EventCond("TrangThaiKiemDuyet", "=", 1));
                    }
                    else if (cbxHienThi.SelectedIndex == 5)
                    {
                        commandDK.Add(new EventCond("TrangThaiKiemDuyet", "=", 2));
                    }
                    #endregion

                    #region ĐK về gom nhóm
                    if (chkGomNhom.Checked)
                    {
                        commandDK.Add(new EventCond("CountLapLai", "<=", 1));
                    }
                    #endregion

                    #region ĐK về nhóm
                    if (cboNhom.SelectedIndex > 0)//không phải tất cả
                    {
                        commandDK.Add(new EventCond("MaKhongMoCua", "=", cboNhom.Text));
                    }

                    #region ĐK về Khẩu trang, Râu ria, Kính
                    if (chonKhauTrang > 0)
                    {
                        if (chonKhauTrang == 1)
                            commandDK.Add(new EventCond("KhauTrang", "=", "khau_trang"));
                        else if (chonKhauTrang == 2)
                            commandDK.Add(new EventCond("KhauTrang", "=", ""));
                    }
                    if (chonKinh > 0)
                    {
                        if (chonKinh == 1)
                            commandDK.Add(new EventCond("DeoKinh", "=", "kinh"));
                        else if (chonKinh == 2)
                            commandDK.Add(new EventCond("DeoKinh", "=", "kinh_ram"));
                        else if (chonKinh == 3)
                            commandDK.Add(new EventCond("DeoKinh", "in", new[] { "kinh", "kinh_ram" }));
                        else if (chonKinh == 4)
                            commandDK.Add(new EventCond("DeoKinh", "=", ""));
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnFind_Click", ex);
            }
        }

        List<HienThiDTGrid> hienThiDTGrids = new List<HienThiDTGrid>();
        private int tongsoBanGhi = 0;
        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 10;

        // Phân trang phía server: lúc tìm chỉ đếm tổng số và tải trang đầu; lật trang thì tải đúng trang đó.
        // Điều kiện của lần tìm gần nhất được giữ lại cho lật trang và xuất Excel.
        static readonly string[] cotBaoCaoKhuonMat = { "ID", "EventDateTime", "TenNhanVien", "PhongBan", "MaSoNhanVien", "ChucVu", "MaKhongMoCua", "TenCam", "NamSinh", "BietDanh", "VuViec", "DonViCanCanhBao", "IsMoCua", "TrangThaiKiemDuyet", "GhiChuKiemDuyet", "NguoiKiemDuyet", "FileAnhGoc", "FileAnh", "IPMayXuLy" };
        List<EventCond> dieuKienTimKiem = null;   // null = chưa tìm hoặc khoảng thời gian không hợp lệ
        DateTime tuNgayTimKiem, denNgayTimKiem;
        bool sapXepGiamDan = true;
        int viTriDauTrang = 0;                     // số thứ tự (từ 0) của dòng đầu trang đang hiển thị
        long tongSoTimThay = 0;
        int phienTimKiem = 0;                      // tăng mỗi lần tìm: bỏ kết quả lật trang của lần tìm cũ

        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (worker.CancellationPending) return;

                hienThiDTGrids = new List<HienThiDTGrid>();
                tongSoTimThay = 0;
                viTriDauTrang = 0;
                dieuKienTimKiem = null;
                if (dateFrom > dateTo || loaiBaoCao != 0) return;

                // Dữ liệu sự kiện khuôn mặt: bảng tbl_face_events (partition theo tháng), tìm một lượt cả khoảng thời gian
                var dieuKien = new List<EventCond>(commandDK);
                dieuKien.Add(new EventCond("isXoaTam", "=", false));
                tuNgayTimKiem = dateFrom;
                denNgayTimKiem = dateTo;
                sapXepGiamDan = indexSapXep == 0;
                dieuKienTimKiem = dieuKien;

                tongSoTimThay = AppState.configs.Repo.Reports.CountEventsMatching(EventTables.Face, tuNgayTimKiem, denNgayTimKiem, dieuKien);
                if (tongSoTimThay > 0)
                    hienThiDTGrids = TaiDuLieu(0, pageRows);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timkiemWorker_DoWork", ex);
            }
        }

        /// <summary>Tải các dòng [offset, offset + limit) theo điều kiện lần tìm gần nhất (limit null = tất cả). Chạy ở luồng nền.</summary>
        private List<HienThiDTGrid> TaiDuLieu(int offset, int? limit)
        {
            var ketQua = new List<HienThiDTGrid>();
            if (dieuKienTimKiem == null) return ketQua;

            string bangEvent = EventTables.Face;
            DataTable dt = AppState.configs.Repo.Reports.Events(bangEvent, tuNgayTimKiem, denNgayTimKiem, dieuKienTimKiem, cotBaoCaoKhuonMat, sapXepGiamDan, limit, offset);
            if (dt == null) return ketQua;

            foreach (DataRow dtr in dt.Rows)
            {
                HienThiDTGrid hienThiDTGrid = new HienThiDTGrid();

                hienThiDTGrid.eventDateTime = Convert.ToDateTime(dtr["EventDateTime"]);
                hienThiDTGrid.tenNhanVien = dtr["TenNhanVien"].ToString();
                hienThiDTGrid.idEvent = Convert.ToInt64(dtr["ID"]);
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
                hienThiDTGrid.trangThaiKiemDuyet = dtr["TrangThaiKiemDuyet"] == DBNull.Value ? 0 : Convert.ToInt32(dtr["TrangThaiKiemDuyet"]);
                hienThiDTGrid.ghiChuKiemDuyet = dtr["GhiChuKiemDuyet"].ToString();
                hienThiDTGrid.nguoiKiemDuyet = dtr["NguoiKiemDuyet"].ToString();
                hienThiDTGrid.fileAnhKhuonMat = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                hienThiDTGrid.fileAnhToanCanh = dtr["FileAnhGoc"].ToString() + ".VeHinhKM.jpg";
                hienThiDTGrid.ipMayXuLy = dtr["IPMayXuLy"].ToString();

                if (dtr["IsMoCua"].ToString() != "")
                {
                    hienThiDTGrid.isMoCua = Convert.ToBoolean(dtr["IsMoCua"]);
                }

                ketQua.Add(hienThiDTGrid);
            }
            return ketQua;
        }

        /// <summary>Tải trang currentPage ở luồng nền rồi hiển thị.</summary>
        private async Task TaiTrangHienTai()
        {
            int phien = phienTimKiem;
            int offset = (currentPage - 1) * pageRows;
            List<HienThiDTGrid> trang = await Task.Run(() => TaiDuLieu(offset, pageRows));
            if (phien != phienTimKiem || IsDisposed) return;   // đã có lần tìm mới trong lúc tải
            hienThiDTGrids = trang;
            viTriDauTrang = offset;
            rebindGridForPageChange();
        }


        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            picLoading.Visible = false;
            tongsoBanGhi = (int)Math.Min(tongSoTimThay, int.MaxValue);
            if (tongsoBanGhi > 0)
                pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));

            if (dataGridView.RowCount == 0)
            {
                currentPage = 1;
                rebindGridForPageChange();
            }
            refreshPagination();
            pager.NavigationEnabled = tongsoBanGhi > 0;
            lblTotal.Text = (StaticPool.language != "en-US" ? "Tổng số: " : "Total: ") + tongsoBanGhi.ToString("n0") + (StaticPool.language != "en-US" ? " bản ghi" : " records");
            if (tongsoBanGhi > 0)
                btnHienChonTracking.Enabled = true;
            dataGridView_CellClick(null, null);

        }

        private void refreshPagination()
        {
            pager.PageSize = pageRows;
            pager.Set(tongsoBanGhi, currentPage);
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
                // hienThiDTGrids chỉ chứa trang đang xem (phân trang phía server)
                for (int i = 0; i < hienThiDTGrids.Count; i++)
                {
                    HienThiDTGrid dtr = hienThiDTGrids[i];

                    string stt = (viTriDauTrang + i + 1).ToString("n0");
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

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong rebindGridForPageChangeCore", ex);
            }
        }

        /// <summary>Người dùng chọn trang trên thanh phân trang: tải đúng trang đó rồi vẽ lại lưới.</summary>
        private async void pager_PageRequested(object sender, int page)
        {
            try
            {
                picLoading.Visible = true;
                pager.NavigationEnabled = false;   // chặn bấm tiếp trong lúc đang tải trang
                currentPage = Math.Max(1, Math.Min(page, pagesCount));
                refreshPagination();

                // tải đúng trang này từ CSDL (luồng nền) rồi hiển thị
                await TaiTrangHienTai();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong pager_PageRequested", ex);
            }
            finally
            {
                picLoading.Visible = false;
                pager.NavigationEnabled = tongsoBanGhi > 0;
            }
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong dataGridView_CellClick", ex);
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
                commandDK = new List<EventCond>();

                lblTotal.Text = ReportText.T("Tổng số: 0 bản ghi", "Total: 0 records");
                dataGridView.Rows.Clear();
                picLoading.Visible = false;
                pager.Set(0, 1);
                pager.NavigationEnabled = false;
                pagesCount = 1;

                UiHelper.SetControlPropertyValue(txtTenNhanVien, "Text", "");
                UiHelper.SetControlPropertyValue(txtVuViec, "Text", "");
                UiHelper.SetControlPropertyValue(txtBietDanh, "Text", "");
                UiHelper.SetControlPropertyValue(txtDonViCanCanhBao, "Text", "");

                UiHelper.SetImagePictureBox(picKhuonMatDK, null);
                UiHelper.SetImagePictureBox(picKhuonMat, null);
                UiHelper.SetImagePictureBox(picAnh, null);

                panelXemAnh.Visible = false;
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Xem ảnh lớn" : "Large view";

                hienThiDTGrids.Clear();

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong resetThongTin", ex);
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
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Xem ảnh lớn" : "Large view";




                Int64 idEvent = Convert.ToInt64(dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString());
                currentIDEvent = idEvent;
                string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                string tenNhanVien = dataGridView.CurrentRow.Cells["TenNhanVienColumn"].Value.ToString();

                UiHelper.SetControlPropertyValue(txtTenNhanVien, "Text", tenNhanVien);
                UiHelper.SetControlPropertyValue(txtVuViec, "Text", dataGridView.CurrentRow.Cells["VuViecColumn"].Value.ToString());
                UiHelper.SetControlPropertyValue(txtDonViCanCanhBao, "Text", dataGridView.CurrentRow.Cells["DonViCanCanhBaoColumn"].Value.ToString());
                UiHelper.SetControlPropertyValue(txtBietDanh, "Text", dataGridView.CurrentRow.Cells["BietDanhColumn"].Value.ToString());

                DataTable dt = AppState.configs.Repo.Reports.Event(bangEvent, idEvent);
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

                    if (! AppState.configs.localReport)
                    {
            
                        fileAnhTrungKhop = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString() + "KM.jpg", dtr["IPMayXuLy"].ToString());
                        fileAnhKM = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                        fileAnhGoc = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                        fileAnhVeHinh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());

                            ImageService.LoadAnh(fileAnhTrungKhop, picKhuonMatDK);
                            ImageService.LoadAnh(fileAnhVeHinh, picAnh);
                            ImageService.LoadAnh(fileAnhKM, picKhuonMat);
                    }
                    else
                    {
                        ImageService.LoadAnh(fileAnhTrungKhop, picKhuonMatDK);
                        ImageService.LoadAnh(fileAnhVeHinh, picAnh);
                        ImageService.LoadAnh(fileAnhKM, picKhuonMat);
                    }
                  

                    currentFileAnhGoc = fileAnhGoc;


                    string maKhongMoCua = dtr["MaKhongMoCua"].ToString();
                    if (maKhongMoCua.Contains("999"))
                    {
                        // nghi ngờ giả mạo: tiêu đề màu cam để dễ nhận ra
                        lblTieuDe.Text = ReportText.T("Hình ảnh sự kiện - nghi ngờ giả mạo", "Event image - spoofing suspected");
                        lblTieuDe.ForeColor = Color.FromArgb(230, 110, 0);
                    }
                    else
                    {
                        lblTieuDe.Text = ReportText.T("Hình ảnh sự kiện", "Event image");
                        lblTieuDe.ForeColor = Color.FromArgb(0, 79, 159);
                    }

                    if (picAnh.Image != null)
                    {
                        Image image = picAnh.Image;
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
                    ImageService.SaveImage((Bitmap)picAnh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong hienThongTin", ex);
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
        }

        private void cmiCopyAnh_Click(object sender, EventArgs e)
        {
            btnCopyAnh_Click(null, null);
        }

        private void cmiXoaDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("event_report.delete"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xóa thông tin này ?" : "Are you sure you want to delete this information?";
                    if (frm.ShowDialog() == DialogResult.OK && dataGridView.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                            var sets = new Dictionary<string, object> { { "isXoaTam", true } };
                            if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong cmiXoaDuLieu_Click", ex);
            }
        }

        private void cmiXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("event_report.update"))
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                            if (frm.LyDo == Lang.T("Bỏ qua"))
                            {
                                var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 2 }, { "NguoiKiemDuyet", AccessManager.currentUser.Name } };
                                if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {
                                    row.Cells["NguoiXuLyColumn"].Value = AccessManager.currentUser.Name;
                                    row.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Bỏ qua" : "Ignored";
                                    row.Cells["GhiChuXuLyColumn"].Value = "";

                                }
                            }
                            else
                            {
                                var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 1 }, { "NguoiKiemDuyet", AccessManager.currentUser.Name }, { "GhiChuKiemDuyet", frm.LyDo } };
                                if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {
                                    row.Cells["NguoiXuLyColumn"].Value = AccessManager.currentUser.Name;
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong cmiXacNhanXuLy_Click", ex);
            }
        }

        private void cmiXacNhanBoQua_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("event_report.update"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xác nhận BỎ QUA thông tin này ?" : "Are you sure you want to confirm SKIP this information?";
                    if (frm.ShowDialog() == DialogResult.OK && dataGridView.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            Int64 idFaceEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                            string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                            var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 2 }, { "NguoiKiemDuyet", AccessManager.currentUser.Name } };
                            if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                            {
                                row.Cells["NguoiXuLyColumn"].Value = AccessManager.currentUser.Name;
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong cmiXacNhanBoQua_Click", ex);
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
                if (AccessManager.currentUser.Has("employee.create"))
                {
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg.VeHinhBS.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgDacDiemAI
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg

                    string imageFile = currentFileAnhKM;
                    string fileDacDiem = currentFileAnhKM.Replace("KM.jpg", "DacDiemAI");

                    DateTime now = DateTime.Now;
                    string pathFileAnh = "";
                    pathFileAnh = ImageService.CreateImageFolder_DKXeThang() + "\\" + "NV_" + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";

                    if (File.Exists(fileDacDiem))
                    {
                        File.Copy(currentFileAnhGoc, pathFileAnh, true);
                        File.Copy(currentFileAnhKM, pathFileAnh + "KM.jpg", true);
                        File.Copy(currentFileAnhKM.Replace("KM.jpg","DacDiemAI"), pathFileAnh + "DacDiemAI", true);

                        frmChiTietNguoiCB frm = new frmChiTietNguoiCB();
                        frm.hienAnhDangKyNhanh(pathFileAnh);

                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            if (EmployeeService.AddNhanVien(frm.ThongTinNhanVien))
                            {
                                EmployeeService.LoadNhanviens();

                                    AppState.configs.UpdateCapNhapThongTin();
                                    //gui lenh cap nhat du lieu sang FaceVerifyBienBac
                                    AppState.configs.isGuiLenhCapNhatThongTin = true;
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnAdd_Click", ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("employee.update"))
                {
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg.VeHinhBS.jpg
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgDacDiemAI
                    //110900_376_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg

                    string imageFile = currentFileAnhKM;
                    string fileDacDiem = currentFileAnhKM.Replace("KM.jpg", "DacDiemAI");

                    DateTime now = DateTime.Now;
                    string pathFileAnh = "";
                    pathFileAnh = ImageService.CreateImageFolder_DKXeThang() + "\\" + "NV_" + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                    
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnEdit_Click", ex);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnDoiAnhGomNhom_Click", ex);
            }
        }

        private void tssKiemDuyetKM_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("employee.create"))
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
                                if (!AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(tenBang, idEvent, sets)))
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
                                    if (!AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(tenBang, idEvent, sets)))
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong tssKiemDuyetKM_Click", ex);
            }

        }

        #region Chức năng xuất dữ liệu ra file excel
        private async void btnXuatExcell_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            frmQuestion frm = new frmQuestion();
            frm.Message = (StaticPool.language != "en-US" ? "Bạn muốn xuất dữ liệu excel cho " : "Do you want to export excel data for ") + tongsoBanGhi.ToString("n0") + (StaticPool.language != "en-US" ? " bản ghi?" : " events?");
            if (frm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // lưới chỉ giữ trang đang xem: xuất Excel thì tải toàn bộ kết quả ở luồng nền
                    picLoading.Visible = true;
                    List<HienThiDTGrid> tatCa;
                    try { tatCa = await Task.Run(() => TaiDuLieu(0, null)); }
                    finally { picLoading.Visible = false; }

                    if (tatCa.Count > 0)
                    {
                        ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                        using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "SampleFile", "BaoCaoKhuonMat.xlsx"))))
                        {
                            //create an instance of the the first sheet in the loaded file
                            ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                            worksheet.Cells[1, 1].Value = ReportText.T("Báo cáo số liệu nhận dạng khuôn mặt từ ", "Report facial recognition metrics from ") + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + ReportText.T(" đến ", " to ") + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                            for (int i = 0; i < tatCa.Count; i++)
                            {
                                worksheet.Cells[3 + i, 1].Value = (i + 1).ToString();
                                worksheet.Cells[3 + i, 2].Value = tatCa[i].eventDateTime.ToString("dd/MM/yyyy");
                                worksheet.Cells[3 + i, 3].Value = tatCa[i].eventDateTime.ToString("HH:mm:ss");
                                worksheet.Cells[3 + i, 4].Value = tatCa[i].tenCam;
                                worksheet.Cells[3 + i, 5].Value = tatCa[i].tenNhanVien;
                                worksheet.Cells[3 + i, 6].Value = tatCa[i].bietDanh;
                                worksheet.Cells[3 + i, 7].Value = tatCa[i].vuViec;
                                worksheet.Cells[3 + i, 8].Value = tatCa[i].ipMayXuLy;
                                worksheet.Cells[3 + i, 9].Value = tatCa[i].fileAnhKhuonMat;
                                worksheet.Cells[3 + i, 10].Value = tatCa[i].fileAnhToanCanh;
                            }


                            string fileAnh = Application.StartupPath + "/Excel/BaoCaoKM_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + ".xlsx";


                            //save the changes
                            excelPackage.SaveAs(fileAnh);
                            if (fileAnh != "" && File.Exists(fileAnh))
                            {
                                Process process = new Process();
                                ProcessStartInfo startInfo = new ProcessStartInfo();
                                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                                startInfo.FileName = "cmd.exe";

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
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXuatExcell_Click", ex);
                }
            }
        }

        private void miExportPdf_Click(object sender, EventArgs e) { ExportList(ExportFormat.Pdf); }
        private void miExportCsv_Click(object sender, EventArgs e) { ExportList(ExportFormat.Csv); }

        /// <summary>Xuất toàn bộ kết quả tìm kiếm ra PDF / CSV.</summary>
        async void ExportList(ExportFormat format)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            try
            {
                btnExport.Enabled = false;
                picLoading.Visible = true;
                await ReportExport.SaveEventList(this, format, ReportText.T("BaoCaoKM", "FaceReport"), tongsoBanGhi,
                    limit => BuildExportTable(TaiDuLieu(0, limit), format == ExportFormat.Csv));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ExportList", ex);
                MessageBox.Show(this, ex.Message);
            }
            finally
            {
                picLoading.Visible = false;
                btnExport.Enabled = true;
            }
        }

        /// <summary>Cùng các cột với file Excel; đường dẫn ảnh quá dài nên chỉ đưa vào CSV.</summary>
        ReportTable BuildExportTable(List<HienThiDTGrid> rows, bool withImagePaths)
        {
            var t = new ReportTable { Title = ReportText.T("BÁO CÁO SỰ KIỆN KHUÔN MẶT", "FACE EVENT REPORT") };
            t.Info.Add(ReportText.T("Từ ", "From ") + tuNgayTimKiem.ToString("dd/MM/yyyy HH:mm:ss") + ReportText.T(" đến ", " to ") + denNgayTimKiem.ToString("dd/MM/yyyy HH:mm:ss"));
            t.Info.Add(ReportExport.ExportedBy());
            t.Columns.Add(new ReportColumn(ReportText.T("STT", "No."), 0.6f, true));
            t.Columns.Add(new ReportColumn(ReportText.T("Ngày", "Date"), 1.1f));
            t.Columns.Add(new ReportColumn(ReportText.T("Giờ", "Time"), 0.9f));
            t.Columns.Add(new ReportColumn("Camera", 1.6f));
            t.Columns.Add(new ReportColumn(ReportText.T("Họ tên", "Name"), 1.8f));
            t.Columns.Add(new ReportColumn(ReportText.T("Biệt danh", "Alias"), 1.2f));
            t.Columns.Add(new ReportColumn(ReportText.T("Vụ việc", "Case"), 2));
            t.Columns.Add(new ReportColumn(ReportText.T("Máy xử lý", "Processing PC"), 1.2f));
            if (withImagePaths)
            {
                t.Columns.Add(new ReportColumn(ReportText.T("Ảnh khuôn mặt", "Face image"), 3));
                t.Columns.Add(new ReportColumn(ReportText.T("Ảnh toàn cảnh", "Panorama image"), 3));
            }
            for (int i = 0; i < rows.Count; i++)
            {
                HienThiDTGrid r = rows[i];
                var cells = new List<object> { i + 1, r.eventDateTime.ToString("dd/MM/yyyy"), r.eventDateTime.ToString("HH:mm:ss"), r.tenCam, r.tenNhanVien, r.bietDanh, r.vuViec, r.ipMayXuLy };
                if (withImagePaths) { cells.Add(r.fileAnhKhuonMat); cells.Add(r.fileAnhToanCanh); }
                t.Rows.Add(cells.ToArray());
            }
            return t;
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
                        Bitmap currentPicAnh = new Bitmap(picAnh.Image);
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            ImageService.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            { 
                MessageBox.Show(ex.ToString());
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

                            Bitmap currentPicAnh = ImageService.DownloadImage(currentFileAnhGoc, "", "");
                            if (currentPicAnh != null)
                            {
                                string copyAdrress = saveFileDialog1.FileName;
                                ImageService.SaveImage(currentPicAnh, copyAdrress);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnCopyAnhGoc_Click", ex);
                }

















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
            }
        }
        #endregion

        #region Chức năng zoom số ảnh toàn cảnh
        private void btnSaveImage_Click(object sender, EventArgs e)
        {
            menuSaveImage.Show(btnSaveImage, 0, btnSaveImage.Height);
        }

        private void DropDownButton_Paint(object sender, PaintEventArgs e)
        {
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.DrawDropDownArrow(sender, e);
        }

        private void btnDetail_Click(object sender, EventArgs e) { OpenDetail(); }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) OpenDetail();
        }

        void OpenDetail()
        {
            DataGridViewRow row = dataGridView.CurrentRow;
            if (row == null) return;
            try
            {
                Int64 idEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value);
                DataTable dt = AppState.configs.Repo.Reports.Event(Convert.ToString(row.Cells["BangEventColumn"].Value), idEvent, new[] { "EventDateTime" });
                if (dt == null || dt.Rows.Count == 0) return;
                string hoTen = Convert.ToString(row.Cells["TenNhanVienColumn"].Value);
                var km = new STM_KhaiThac_AnNinh.Models.AI.KetQuaObjectAI
                {
                    LoaiBaoCao = "khuon_mat",
                    IdEvent = idEvent,
                    EventDateTime = Convert.ToDateTime(dt.Rows[0]["EventDateTime"]),
                    TenCam = Convert.ToString(row.Cells["TenCameraColumn"].Value),
                    TenDoiTuong = hoTen,
                    IsDoiChieuOK = hoTen != ""
                };
                // có tên trong danh sách thì mở form so khớp, ngược lại form khuôn mặt lạ
                if (km.IsDoiChieuOK)
                    using (var frm = new Records.Details.ThongTinKhuonMatGiong { ObjectKM = km }) frm.ShowDialog(this);
                else
                    using (var frm = new Records.Details.ThongTinKhuonMatKhac2 { ObjectKM = km }) frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong OpenDetail", ex);
                MessageBox.Show(this, ex.Message);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            menuExport.Show(btnExport, 0, btnExport.Height);
        }

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            ImageViewerForm.Show(this, btnBatZoom.Text, picAnh.Image);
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
                                DataTable table = AppState.configs.Repo.Reports.Event(bangEvent, idEvent);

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
                                            if (AppState.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhTrungKhop = fileAnhTrungKhop;

                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhTrungKhop = ImageService.layLinkAnh(fileAnhTrungKhop, ipMayXuLy);

                                            }

                                            string fileAnhGoc = dtr["FileAnhGoc"].ToString();
                                            if (AppState.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhGoc = fileAnhGoc;
                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhGoc = ImageService.layLinkAnh(fileAnhGoc, ipMayXuLy);

                                            }
                                            string fileAnh = dtr["FileAnh"].ToString();
                                            if (AppState.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhKM = fileAnh + "KM.jpg";

                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhKM = ImageService.layLinkAnh(fileAnh + "KM.jpg", ipMayXuLy);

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


                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.ToString());
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.ToString());
                                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnTracking_Click", ex);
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

        private void btnVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            try
            {
                DataTable dt = AppState.configs.Repo.RecordingFiles.GetLatestBefore(MaSoDiemGS_current, EventDateTime_current);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    string fileGhiHinh = dtr["Location"].ToString();
                    DateTime CreationTime = Convert.ToDateTime(dtr["CreationTime"].ToString());
                    double deltatime = (EventDateTime_current - CreationTime).TotalSeconds;
                    VideoPlayback.MoVideoTuView100(deltatime, fileGhiHinh);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


    }
}
