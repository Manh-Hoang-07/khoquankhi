using System;
using STM_KhaiThac_AnNinh.Core.Reports;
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
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using STM_KhaiThac_AnNinh.Forms.Reports.Common;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Video;

using STM_Shared.Reports;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Security
{
    public partial class frmBCAnNinh : Form
    {
        string cameraFilter = "";   // tên camera của lần tìm, in ở đầu file xuất
        // khoảng thời gian đang tìm kiếm
        DateTime rangeFrom = DateTime.Now, rangeTo = DateTime.Now;

        // Tên camera theo cấu hình tbl_cameras (y Processing): ưu tiên tên đã khai báo, không có thì "Camera {id}", cuối cùng mới dùng tên gốc.
        static string TenCameraTheoCauHinh(int camId, string tenGoc)
        {
            try
            {
                foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                    if (cam.No == camId && !string.IsNullOrWhiteSpace(cam.Name)) return cam.Name;
            }
            catch { }
            return camId > 0 ? "Camera " + camId : (string.IsNullOrWhiteSpace(tenGoc) ? "" : tenGoc);
        }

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
        private string alertImagePath = "";   // đường dẫn ảnh gốc trong CSDL; video cảnh báo nằm cạnh nó

        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 10;
        private int tongsoBanGhi = 0;

        public frmBCAnNinh()
        {
            InitializeComponent();
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BuildFilterRow(panelFilter, time, flowFilter, btnSort, btnExport);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label2);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label7);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label3);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label1);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxLoaiBaoCao);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxCamera);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxKiemDuyet);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(numDoTinCay);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleInfoTable(tblInfo,
                new KeyValuePair<Label, Label>(lblKeyCamera, lblCameraAN),
                new KeyValuePair<Label, Label>(lblKeyGps, lblGpsAN),
                new KeyValuePair<Label, Label>(lblKeyDoTin, lblDoTinAN),
                new KeyValuePair<Label, Label>(lblKeyTrangThai, lblTrangThaiAN),
                new KeyValuePair<Label, Label>(lblKeyNguoiXuLy, lblNguoiXuLyAN),
                new KeyValuePair<Label, Label>(lblKeyGhiChu, lblGhiChuAN),
                new KeyValuePair<Label, Label>(lblKeyNoiDung, lblNoiDungAN));
            Lang.Apply(this);
            if (ReportText.En) cmiGhiChu.Text = "Note...";
            // Chỉ hiển thị: STT, Thời gian, Camera, Loại cảnh báo, Nội dung, Ghi chú, Trạng thái
            // (các cột khác vẫn giữ trong designer để các handler lấy IDEvent/BangEvent/độ tin cậy theo tên cột).
            dataGridView.Columns["TimeColumn"].HeaderText = ReportText.T("Thời gian", "Time");
            dataGridView.Columns["DateColumn"].Visible = false;   // ngày tách riêng chỉ phục vụ tracking
            dataGridView.Columns["TimeColumn"].Visible = true;    // một cột Thời gian dd/MM/yyyy HH:mm:ss (y Processing)
            dataGridView.Columns["ConfidenceColumn"].HeaderText = ReportText.T("Loại cảnh báo", "Alert type");
            dataGridView.Columns["GhiChuXuLyColumn"].HeaderText = ReportText.T("Ghi chú", "Note");
            dataGridView.Columns["TrangThaiColumn"].HeaderText = ReportText.T("Trạng thái", "Status");
            // VuViecColumn cũng ẩn: designer đặt Visible = true và không có trong StyleEventGrid
            // nên cột "Tọa độ (vĩ độ, kinh độ)" hiện ra ở mép phải lưới (thừa so với các cột yêu cầu).
            foreach (string c in new[] { "TenNhanVienColumn", "IDEventColumn", "BangEventColumn", "VuViecColumn", "DonViCanCanhBaoColumn", "MaKhongMoCuaColumn", "NguoiXuLyColumn" })
                dataGridView.Columns[c].Visible = false;

            // Lưới y Processing: STT, Thời gian, Camera, Loại cảnh báo, Nội dung, Ghi chú, Trạng thái
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleEventGrid(dataGridView,
                new[] { "IDColumn", "TimeColumn", "TenCameraColumn", "ConfidenceColumn", "BietDanhColumn", "GhiChuXuLyColumn", "TrangThaiColumn", "DateColumn" },
                new float[] { 0.4f, 1.5f, 1.6f, 1.3f, 1f, 2f, 1.3f, 0.55f });   // DateColumn ẩn ở cuối, giữ ngày tách riêng cho tracking

            Text = ReportText.T("Báo cáo sự kiện an ninh", "Security event report");
            lblTieuDe.Text = ReportText.T("Hình ảnh sự kiện", "Event image");
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền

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
                case LoaiCanhBaoAnNinh.DamDong: return Lang.T("Cảnh báo đám đông");
                case LoaiCanhBaoAnNinh.VungCam: return Lang.T("Người xâm nhập vùng cấm");
                case LoaiCanhBaoAnNinh.KhoiChay: return Lang.T("Cảnh báo khói/cháy");
                case LoaiCanhBaoAnNinh.VungCamKM: return btltd ? Lang.T("Xâm nhập vùng cấm (Khuôn mặt)") : Lang.T("Người nằm xuống");
                case LoaiCanhBaoAnNinh.DanhNhau: return Lang.T("Cảnh báo đánh nhau");
                default: return loai.ToString();
            }
        }

        private void frmBaoCaoAN_Load(object sender, EventArgs e)
        {
            try
            {
                StaticPool.NapComboLoaiAnNinh(cbxLoaiBaoCao, TenLoaiTrongCombo);
                UpdateVideoButtons();

                cbxKiemDuyet.SelectedIndex = 0;
                cbxLoaiBaoCao.SelectedIndex = 0;

                pageRows = AppState.configs.soBanGhiPhanTrang;

                if (AppState.configs.soBanGhiPhanTrang >= 10000000)
                {
                    pager.Visible = false;
                }


                cbxCamera.Items.Clear();
                cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
                foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                    cbxCamera.Items.Add(cam);

                cbxCamera.SelectedIndex = 0;

                cbxSapXep.SelectedIndex = 0;
                doTinCayTimKiem = (double)numDoTinCay.Value;

                dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
                dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang
                panelXemAnh.Visible = false;   // panel trống đè lên picAnh: mặc định phải tắt, nếu không vùng ảnh bị che và màn hình báo cáo đen khi vừa mở
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }            
        }

        private void numDoTinCay_ValueChanged(object sender, EventArgs e)
        {
            doTinCayTimKiem = (double)numDoTinCay.Value;
        }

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
            STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.RecordReportView(this, rangeFrom, rangeTo);
            try
            {
                loaiBaoCaoAnNinh = (LoaiCanhBaoAnNinh)cbxLoaiBaoCao.SelectedIndex;
                phienTimKiem++;   // trang đang tải dở của lần tìm trước (nếu có) sẽ bị bỏ
                xacNhanXoa = chkDuLieuLuuTam.Checked;

                resetThongTin();

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();

                dateFrom = rangeFrom;
                dateTo = rangeTo;

                cameraFilter = cbxCamera.SelectedIndex > 0 ? cbxCamera.Text : "";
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
                {
                    chkDuLieuLuuTam.Enabled = false;   // tải xong danh sách mới cho đổi tiếp
                    timkiemWorker.RunWorkerAsync();
                }


                printTitle1 = StaticPool.language != "en-US" ? "Từ " : "From: " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnFind_Click", ex);
            }
        }



        private class HienThiDTGrid
        {
            // constructor
            public HienThiDTGrid()
            {
                eventDateTime = DateTime.Now;
                tenNhanVien = "";
                ipMayXuLy = fileAnh = "";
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
            public string ipMayXuLy, fileAnh;
            public Int64 idEvent { get; set; }
            public string bangEvent { get; set; }
            public string phongBan { get; set; }
            public string masoNhanVien { get; set; }
            public string chucVu { get; set; }
            public string maKhongMoCua { get; set; }
            public string tenCam { get; set; }
            public int cameraId { get; set; }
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

        // Phân trang phía server: lúc tìm chỉ đếm tổng số và tải trang đầu; lật trang thì tải đúng trang đó.
        static readonly string[] cotBaoCaoAnNinh = { "ID", "EventDateTime", "ViTri", "indexCamera", "TrangThaiKiemDuyet", "NguoiKiemDuyet", "GhiChuKiemDuyet", "Confidence", "NoiDungCanhBao", "KinhDo", "ViDo", "FileAnh", "IPMayXuLy" };
        List<EventCond> dieuKienTimKiem = null;   // null = chưa tìm hoặc khoảng thời gian không hợp lệ
        string bangTimKiem = "";
        string tenCanhBaoTimKiem = "";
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
                if (dateFrom > dateTo) return;

                // Cảnh báo AI nằm chung bảng tbl_events (partition theo tháng): tìm một lượt cả khoảng thời gian
                var dieuKien = new List<EventCond>(commandDK);
                dieuKien.Add(new EventCond("XacNhanXoa", "=", xacNhanXoa));
                tenCanhBaoTimKiem = TenCanhBao(loaiBaoCaoAnNinh);
                bangTimKiem = StaticPool.BangSuKienCuaLoai(loaiBaoCaoAnNinh);
                tuNgayTimKiem = dateFrom;
                denNgayTimKiem = dateTo;
                sapXepGiamDan = indexSapXep == 0;
                dieuKienTimKiem = dieuKien;

                tongSoTimThay = AppState.configs.Repo.Reports.CountEventsMatching(bangTimKiem, tuNgayTimKiem, denNgayTimKiem, dieuKien);
                if (tongSoTimThay > 0)
                    hienThiDTGrids = TaiDuLieu(0, pageRows);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timkiemWorker_DoWork", ex);
            }
        }

        /// <summary>Tải các dòng [offset, offset + limit) theo điều kiện lần tìm gần nhất. Chạy ở luồng nền.</summary>
        private List<HienThiDTGrid> TaiDuLieu(int offset, int? limit)
        {
            var ketQua = new List<HienThiDTGrid>();
            if (dieuKienTimKiem == null) return ketQua;

            DataTable dt = AppState.configs.Repo.Reports.Events(bangTimKiem, tuNgayTimKiem, denNgayTimKiem, dieuKienTimKiem, cotBaoCaoAnNinh, sapXepGiamDan, limit, offset);
            if (dt == null) return ketQua;

            foreach (DataRow dtr in dt.Rows)
            {
                HienThiDTGrid hienThiDTGrid = new HienThiDTGrid();

                hienThiDTGrid.eventDateTime = Convert.ToDateTime(dtr["EventDateTime"]);
                hienThiDTGrid.tenNhanVien = tenCanhBaoTimKiem;
                hienThiDTGrid.ipMayXuLy = dtr["IPMayXuLy"].ToString();
                string anh = dtr["FileAnh"].ToString();
                if (loaiBaoCaoAnNinh == LoaiCanhBaoAnNinh.VungCam) anh += "KM.jpg";
                else if (!AppState.configs.localReport || loaiBaoCaoAnNinh != LoaiCanhBaoAnNinh.DanhNhau) anh += ".jpg";
                hienThiDTGrid.fileAnh = AppState.configs.localReport ? anh : ImageService.ConvertPathImageToNetworkLink(anh, hienThiDTGrid.ipMayXuLy);
                hienThiDTGrid.idEvent = Convert.ToInt64(dtr["ID"]);
                hienThiDTGrid.bangEvent = bangTimKiem;

                int camId = 0;
                if (dtr.Table.Columns.Contains("indexCamera")) int.TryParse(dtr["indexCamera"].ToString(), out camId);
                hienThiDTGrid.cameraId = camId;
                hienThiDTGrid.tenCam = TenCameraTheoCauHinh(camId, dtr["ViTri"].ToString());
                hienThiDTGrid.trangThaiKiemDuyet = dtr["TrangThaiKiemDuyet"] == DBNull.Value ? 0 : Convert.ToInt32(dtr["TrangThaiKiemDuyet"]);
                hienThiDTGrid.nguoiKiemDuyet = dtr["NguoiKiemDuyet"].ToString();
                hienThiDTGrid.ghiChuKiemDuyet = dtr["GhiChuKiemDuyet"].ToString();
                double cf; if (double.TryParse(dtr["Confidence"].ToString(), out cf)) hienThiDTGrid.confidence = cf;
                hienThiDTGrid.bietDanh = dtr["NoiDungCanhBao"].ToString();
                string vd = dtr["ViDo"].ToString(), kd = dtr["KinhDo"].ToString();
                hienThiDTGrid.vuViec = (vd == "" && kd == "") ? "" : vd + ", " + kd;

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
            chkDuLieuLuuTam.Enabled = true;
            tongsoBanGhi = (int)Math.Min(tongSoTimThay, int.MaxValue);
            if (tongsoBanGhi > 0)
            {
                pager.NavigationEnabled = true;
                pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
            }

            if (dataGridView.RowCount == 0)
            {
                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            lblTotal.Text = (StaticPool.language != "en-US" ? "Tổng số: " : "Total: ") + tongsoBanGhi.ToString("n0") + (StaticPool.language != "en-US" ? " bản ghi" : " records");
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
                // hienThiDTGrids chỉ chứa trang đang xem (phân trang phía server)
                for (int i = 0; i < hienThiDTGrids.Count; i++)
                {
                    HienThiDTGrid dtr = hienThiDTGrids[i];

                    string stt = (viTriDauTrang + i + 1).ToString("n0");                      
                    DateTime evDateTime = dtr.eventDateTime;
                    string ngay = evDateTime.ToString("dd/MM/yyyy");   // ngày tách riêng, chỉ cho cột ẩn DateColumn
                    string thoiGian = evDateTime.ToString("dd/MM/yyyy HH:mm:ss");   // một cột Thời gian, y Processing
                    string kiemduyet = StaticPool.language != "en-US" ? "Chưa xử lý" : "Not confirmed yet";
                    string ghiChuKiemDuyet = dtr.ghiChuKiemDuyet;

                    if (dtr.trangThaiKiemDuyet == 1)
                    {
                        kiemduyet = StaticPool.language != "en-US" ? "Đã xử lý" : "Processed";
                    }
                    else if (dtr.trangThaiKiemDuyet == 2)
                    {
                        kiemduyet = StaticPool.language != "en-US" ? "Bỏ qua" : "Ignored";
                    }
                    string doTinCay = dtr.confidence.ToString("0.##");
                    dataGridView.Rows.Add(stt, ngay, thoiGian, dtr.tenCam, doTinCay, dtr.tenNhanVien, dtr.idEvent, dtr.bangEvent, dtr.bietDanh, dtr.vuViec, dtr.donViCanCanhBao, dtr.maKhongMoCua, kiemduyet, ghiChuKiemDuyet, dtr.nguoiKiemDuyet);

                    
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong rebindGridForPageChangeCore", ex);
            }
        }

        private void refreshPagination()
        {
            pager.PageSize = pageRows;
            pager.Set(tongsoBanGhi, currentPage);
        }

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

        // Thông tin chi tiết của sự kiện đang chọn: loại, camera, thời gian, tọa độ GPS, độ tin cậy, trạng thái xử lý
        static string Cell(DataGridViewRow row, string col)
        {
            if (row == null || !row.DataGridView.Columns.Contains(col) || row.Cells[col].Value == null) return "";
            return row.Cells[col].Value.ToString().Trim();
        }

        /// <summary>Đổ thông tin sự kiện vào khung xem trước: loại, thời gian và bảng nhãn/giá trị.</summary>
        void HienThongTinSuKien(string loai, DataRow dtr, DataGridViewRow row)
        {
            lblLoaiAN.Text = loai;
            lblNgayGio.Text = DateTime.Parse(dtr["EventDateTime"].ToString()).ToString("dd/MM/yyyy  HH:mm:ss");

            string kd = dtr.Table.Columns.Contains("KinhDo") ? dtr["KinhDo"].ToString().Trim() : "";
            string vd = dtr.Table.Columns.Contains("ViDo") ? dtr["ViDo"].ToString().Trim() : "";
            int camId = 0;
            if (dtr.Table.Columns.Contains("indexCamera")) int.TryParse(dtr["indexCamera"].ToString(), out camId);
            Label[] values = { lblCameraAN, lblGpsAN, lblDoTinAN, lblTrangThaiAN, lblNguoiXuLyAN, lblGhiChuAN, lblNoiDungAN };
            Label[] keys = { lblKeyCamera, lblKeyGps, lblKeyDoTin, lblKeyTrangThai, lblKeyNguoiXuLy, lblKeyGhiChu, lblKeyNoiDung };
            string[] texts = { TenCameraTheoCauHinh(camId, dtr["ViTri"].ToString()), kd == "" || vd == "" ? "" : vd + ", " + kd, Cell(row, "TenNhanVienColumn"),
                               Cell(row, "TrangThaiColumn"), Cell(row, "NguoiXuLyColumn"), Cell(row, "GhiChuXuLyColumn"), Cell(row, "BietDanhColumn") };
            int shown = 0;
            for (int i = 0; i < values.Length; i++)
            {
                bool show = i < 4 || i == 6 || texts[i] != "";   // người xử lý, ghi chú chỉ hiện khi đã xử lý; nội dung luôn hiện
                values[i].Text = texts[i] == "" ? "—" : texts[i];
                values[i].Visible = keys[i].Visible = show;
                tblInfo.RowStyles[i].Height = show ? 24 : 0;
                if (show) shown++;
            }
            tblInfo.Height = tblInfo.Padding.Vertical + 24 * shown;
            // panelPlate là TableLayoutPanel: hàng tblInfo tự co theo RowStyles đã đặt ở trên,
            // không còn gán tablePreview.RowStyles[2] như khi tblInfo còn nằm trực tiếp trong panelPlate.
        }

        DateTime EventDateTime_current = DateTime.Now;
        int MaSoDiemGS_current = 0;
        string TenCam_current = "";
        int cameraId_current = 0;
        public void hienThongTin(DataGridViewRow row)
        {
            try
            {
                panelXemAnh.Visible = false;
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Xem ảnh lớn" : "Large view";
                fileAnhDoiTuong = "";
                fileAnhToanCanh = "";
                fileAnhToanCanhVeHinh = "";
                alertImagePath = "";
                UpdateVideoButtons();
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

                DataTable dt = AppState.configs.Repo.Reports.Event(bangEvent, idEvent, new[] { "FileAnhGoc", "FileAnh", "EventDateTime", "ViTri", "IPMayXuLy", "MaSoDiemGS", "KinhDo", "ViDo", "indexCamera" });
                if (dt != null && dt.Rows.Count > 0)
                {


                    DataRow dtr = dt.Rows[0];
                    EventDateTime_current = DateTime.Parse(dtr["EventDateTime"].ToString());
                    MaSoDiemGS_current = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                    int.TryParse(dtr["indexCamera"].ToString(), out cameraId_current);
                    TenCam_current = TenCameraTheoCauHinh(cameraId_current, dtr["ViTri"].ToString());

                    string loiCanhBao = TenCanhBao(loaiBaoCaoAnNinh);

                    HienThongTinSuKien(loiCanhBao, dtr, dataGridView.CurrentRow);

                    ipMayXuLy = dtr["IPMayXuLy"].ToString();
                    alertImagePath = dtr["FileAnh"].ToString();
                    if (AppState.configs.localReport)
                    {
                        if (loaiBaoCaoAnNinh == LoaiCanhBaoAnNinh.VungCam) fileAnhDoiTuong = dtr["FileAnh"].ToString() + "KM.jpg";
                        else fileAnhDoiTuong = dtr["FileAnh"].ToString() + ".jpg";
                        fileAnhToanCanh = dtr["FileAnhGoc"].ToString(); ;
                        fileAnhToanCanhVeHinh = dtr["FileAnh"].ToString();
                        ImageService.LoadAnh(fileAnhDoiTuong, picObject);
                        ImageService.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                    }
                    else
                    {
                        if (loaiBaoCaoAnNinh == LoaiCanhBaoAnNinh.VungCam) fileAnhDoiTuong = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + "KM.jpg", dtr["IPMayXuLy"].ToString());
                        else fileAnhDoiTuong = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".jpg", dtr["IPMayXuLy"].ToString());
                        fileAnhToanCanh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                        fileAnhToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                            ImageService.LoadAnh(fileAnhDoiTuong, picObject);
                            ImageService.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                    }
                }
                UpdateVideoButtons();

            }
            catch (Exception ex)
            {      
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong hienThongTin", ex);
            }
        }

        /// <summary>Hai nút video luôn hiện đủ khi có quyền xem video; không có quyền thì Video VMS chiếm cả hàng.</summary>
        void UpdateVideoButtons()
        {
            // luôn hiện đủ hai nút (chưa chọn sự kiện thì nút Video cảnh báo mờ) để bố cục không đổi khi tìm kiếm
            bool show = PermissionGuard.Has(PermissionGuard.VideoView);
            btnAlertVideo.Visible = show;
            btnAlertVideo.Enabled = alertImagePath != "";
            tblActions.SetColumnSpan(btnVmsVideo, show ? 1 : 2);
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

                lblTotal.Text = ReportText.T("Tổng số: 0 bản ghi", "Total: 0 records");
                dataGridView.Rows.Clear();
                picLoading.Visible = false;
                pager.NavigationEnabled = false;
                pagesCount = 1;

                UiHelper.SetImagePictureBox(picObject, null);
                UiHelper.SetImagePictureBox(picAnh, null);
                panelXemAnh.Visible = false;
                fileAnhDoiTuong = "";
                fileAnhToanCanh = "";
                fileAnhToanCanhVeHinh = "";
                alertImagePath = "";
                UpdateVideoButtons();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong resetThongTin", ex);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong dataGridView1_CellClick", ex);
            }
        }

        // y Processing (grid_SelectionChanged -> ShowPreview): lưới tự chọn dòng đầu khi đổ dữ liệu,
        // CellClick không nổ nên preview vẫn kẹt ở trạng thái "Chưa chọn sự kiện" cho tới khi click tay.
        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView.RowCount > 0 && dataGridView.CurrentRow != null)
                    hienThongTin(dataGridView.CurrentRow);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong dataGridView_SelectionChanged", ex);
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
            if (!xacNhanXoa) DoiTrangThaiXoaTam(true);
        }

        private void cmiKhoiPhuc_Click(object sender, EventArgs e)
        {
            if (xacNhanXoa) DoiTrangThaiXoaTam(false);
        }

        // Không hiện nút "Xóa thông tin": xóa tạm chỉ bằng phím tắt ẩn Ctrl+Delete (xem frmBaoCaoAN_KeyDown).
        // Đang xem danh sách xóa tạm thì chỉ có Khôi phục.
        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            cmiXoaDuLieu.Visible = false;
            cmiKhoiPhuc.Visible = xacNhanXoa;
        }

        private void chkDuLieuLuuTam_CheckedChanged(object sender, EventArgs e)
        {
            btnFind_Click(null, null);
        }

        /// <summary>Xóa tạm (xoa = true) hoặc khôi phục các dòng đang chọn.</summary>
        private void DoiTrangThaiXoaTam(bool xoa)
        {
            try
            {
                if (!AccessManager.currentUser.Has("event_report.delete"))
                {
                    frmMessage msg = new frmMessage();
                    msg.Message = ReportText.T("Tài khoản của bạn không được quyền thao tác này", "Your account is not authorized to do this");
                    msg.ShowDialog();
                    return;
                }

                var rows = dataGridView.SelectedRows.Cast<DataGridViewRow>().ToList();
                if (rows.Count == 0) return;

                frmQuestion frm = new frmQuestion();
                frm.Message = xoa
                    ? string.Format(ReportText.T("Xóa tạm {0} bản ghi đã chọn? Có thể khôi phục lại ở mục \"Xóa tạm\".", "Temporarily delete {0} selected record(s)? They can be restored from \"Temporarily deleted\"."), rows.Count)
                    : string.Format(ReportText.T("Khôi phục {0} bản ghi đã chọn?", "Restore {0} selected record(s)?"), rows.Count);
                if (frm.ShowDialog() != DialogResult.OK) return;

                int done = 0;
                foreach (DataGridViewRow row in rows)
                {
                    Int64 idEvent = Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString());
                    string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                    var sets = new Dictionary<string, object> { { "XacNhanXoa", xoa } };
                    if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idEvent, sets)))
                    {
                        dataGridView.Rows.Remove(row);
                        done++;
                    }
                }

                if (done > 0)
                    ActivityLog.Record("report", xoa ? "event.delete" : "event.restore",
                        (xoa ? "Xóa tạm " : "Khôi phục ") + done + " sự kiện an ninh", permission: "event_report.delete");
                if (done < rows.Count)
                    MessageBox.Show(string.Format(ReportText.T("Không lưu được {0}/{1} bản ghi.", "Could not save {0}/{1} record(s)."), rows.Count - done, rows.Count),
                        StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                if (dataGridView.CurrentRow != null) hienThongTin(dataGridView.CurrentRow);
                else
                {
                    UiHelper.SetImagePictureBox(picObject, null);
                    UiHelper.SetImagePictureBox(picAnh, null);
                    alertImagePath = "";
                    UpdateVideoButtons();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi xóa tạm / khôi phục sự kiện an ninh", ex);
                MessageBox.Show(UserError.Text(ex));
            }
        }

        // chuột phải thì chọn luôn dòng đó, để menu làm đúng sự kiện đang chỉ vào
        private void dataGridView_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0 || dataGridView.Rows[e.RowIndex].Selected) return;
            dataGridView.CurrentCell = dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex];
            hienThongTin(dataGridView.CurrentRow);
        }
        private void cmiGhiChu_Click(object sender, EventArgs e)
        {
            var rows = dataGridView.SelectedRows.Cast<DataGridViewRow>().ToList();
            var targets = rows.Select(RowTarget).ToList();
            if (EventReviewActions.EditNote(this, targets, (t, note) => rows[targets.IndexOf(t)].Cells["GhiChuXuLyColumn"].Value = note))
                hienThongTin(dataGridView.CurrentRow);
        }

        static ReviewTarget RowTarget(DataGridViewRow row)
        {
            return ReviewTarget.Row(row.Cells["BangEventColumn"].Value.ToString(), Convert.ToInt64(row.Cells["IDEventColumn"].Value.ToString()));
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
                                    row.Cells["TrangThaiColumn"].Value = "Bỏ qua";
                                }
                            }
                            else
                            {
                                var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", 1 }, { "NguoiKiemDuyet", AccessManager.currentUser.Name }, { "GhiChuKiemDuyet", frm.LyDo } };
                                if (AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(bangEvent, idFaceEvent, sets)))
                                {
                                    row.Cells["NguoiXuLyColumn"].Value = AccessManager.currentUser.Name;
                                    row.Cells["TrangThaiColumn"].Value = Lang.T("Đã xử lý");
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong cmiXacNhanBoQua_Click", ex);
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

        private void btnXuatExcell_Click(object sender, EventArgs e) { ExportList(ExportFormat.Excel); }
        private void miExportPdf_Click(object sender, EventArgs e) { ExportList(ExportFormat.Pdf); }
        private void miExportCsv_Click(object sender, EventArgs e) { ExportList(ExportFormat.Csv); }

        /// <summary>Xuất toàn bộ kết quả tìm kiếm ra Excel / PDF / CSV.</summary>
        async void ExportList(ExportFormat format)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            try
            {
                btnExport.Enabled = false;
                picLoading.Visible = true;
                await ReportExport.SaveEventList(this, format, ReportTemplate.FileName(false, "AnNinh"), tongsoBanGhi,
                    limit => BuildExportTable(TaiDuLieu(0, limit)));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ExportList", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
            finally
            {
                picLoading.Visible = false;
                btnExport.Enabled = true;
            }
        }

        internal static string ReviewStatusName(int status)
        {
            return status == 1 ? ReportText.T("Đã xử lý", "Processed") : status == 2 ? ReportText.T("Bỏ qua", "Ignored") : ReportText.T("Chưa xử lý", "Not confirmed yet");
        }

        ReportTable BuildExportTable(List<HienThiDTGrid> rows)
        {
            return ReportTemplate.Build(ReportTemplate.Title(false, tenCanhBaoTimKiem), ReportText.T("An ninh", "Security"),
                ReportTemplate.Conditions(tuNgayTimKiem, denNgayTimKiem, tenCanhBaoTimKiem, cameraFilter),
                new[] { ReportField.Time, ReportField.Camera, ReportField.AlertType, ReportField.Content, ReportField.Note, ReportField.Status },
                rows.Select(r => new ReportRow
                {
                    [ReportField.Time] = r.eventDateTime, [ReportField.Camera] = r.tenCam,
                    [ReportField.AlertType] = r.tenNhanVien, [ReportField.Content] = r.bietDanh,
                    [ReportField.Note] = r.ghiChuKiemDuyet, [ReportField.Status] = ReviewStatusName(r.trangThaiKiemDuyet),
                }));
        }

        private void picObject_Click(object sender, EventArgs e)
        {
            try
            {
                Bitmap img = ImageService.DownloadImage(fileAnhToanCanh, "", "");
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = img;
                frm.ShowDialog();

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong picObject_Click", ex);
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
                            ImageService.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnCopyAnh_Click", ex);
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

                        Bitmap currentPicAnh = ImageService.DownloadImage(fileAnhToanCanh, "", "");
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
                ShowDetail(this, loaiBaoCaoAnNinh,
                    Convert.ToInt64(row.Cells["IDEventColumn"].Value),
                    Convert.ToString(row.Cells["BangEventColumn"].Value));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong OpenDetail", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        /// <summary>Form chi tiết cảnh báo an ninh, dùng chung cho Báo cáo an ninh và Báo cáo ảnh an ninh.</summary>
        internal static void ShowDetail(IWin32Window owner, LoaiCanhBaoAnNinh type, long eventId, string table)
        {
            // mã loại cảnh báo mà form chi tiết dùng cho tiêu đề
            int detailType = type == LoaiCanhBaoAnNinh.DamDong ? 4
                           : type == LoaiCanhBaoAnNinh.KhoiChay ? 7
                           : type == LoaiCanhBaoAnNinh.DanhNhau ? 2 : 3;
            using (var frm = new Records.Details.ThongTinChiTietCanhBao())
            {
                frm.IDEvent = eventId;
                frm.tblTenBang = table;
                frm.loaiBaoCao = detailType;
                frm.ShowDialog(owner);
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
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnDoiAnhGomNhom_Click", ex);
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
                    case Keys.F5:
                        btnFind_Click(null, null);   // y Processing: F5 chạy lại tìm kiếm
                        return true;
                    case Keys.Enter:
                        break;   // Processing không tự tìm kiếm khi bấm Enter; chỉ F5 mới chạy lại
                    case Keys.F12:
                        tssKiemDuyetKM_Click(null, null);
                        break;
                    case Keys.Control | Keys.Delete:
                        // phím tắt ẩn: xóa tạm dòng đang chọn (chỉ khi đang đứng trên danh sách)
                        if (!dataGridView.ContainsFocus) break;
                        cmiXoaDuLieu_Click(null, null);
                        return true;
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
            UiHelper.SetImagePictureBox(picObject, null);
            UiHelper.SetImagePictureBox(picAnh, null);
            alertImagePath = "";
            UpdateVideoButtons();
        }

        int numberCut = 0;
        private async void btnAlertVideo_Click(object sender, EventArgs e)
        {
            btnAlertVideo.Enabled = false;
            try { await AlertVideoPlayer.PlayAsync(this, alertImagePath, ipMayXuLy); }
            finally { btnAlertVideo.Enabled = alertImagePath != ""; }
        }

        private async void btnVmsVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            await VideoPlayback.XemVideoSuKien(MaSoDiemGS_current, TenCam_current, EventDateTime_current, cameraId_current);
        }
    }
}
