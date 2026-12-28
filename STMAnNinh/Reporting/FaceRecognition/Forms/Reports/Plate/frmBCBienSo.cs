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
using OfficeOpenXml;
using System.Threading;
using Microsoft.Win32;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using SilverSea.VXVideoPlayer;
using Advantech.Common;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Plates;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Forms.Reports.Common;
using STM_KhaiThac_AnNinh.Forms.Reports.Security;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Video;


using STM_Shared.Reports;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Plate
{
    public partial class frmBCBienSo : Form
    {
        string cameraFilter = "";   // tên camera của lần tìm, in ở đầu file xuất
        // khoảng thời gian đang tìm kiếm
        DateTime rangeFrom = DateTime.Now, rangeTo = DateTime.Now;
        readonly PictureBox picTemp = new PictureBox();   // chỉ dùng để nạp ảnh từ đường dẫn
        string fileAnhBienSo = "";
        string fileAnhPhuongTien = "";
        string fileAnhToanCanh = "";
        string fileAnhToanCanhVeHinh = "";

        private string printTitle1 = "";
        private string printTitle2 = "";
        DateTime dateFrom = DateTime.Now;
        DateTime dateTo = DateTime.Now;
        string commandDK = "";

        int chonLoaiXe = 0;
        string biensotimkiem = "";
        List<string> biensotimkiem_Tinh = new List<string>();
        string biensotimkiem_CoKyTuChu = "";//tìm bằng willcard khi gõ đẩy đủ biển số không hiện kết quả, chuyển sang search bằng match_phrase_prefix

        int sapxep = 0;

        string xacNhanXoa = "false";
        string chonLoaiXeTimKiem = "";
        string chonLoaiXeOto = ""; //car/truck/bus
        string[] chonLoaiXeTimKiem_term = new string[] { };

        string isDoiChieuThanhCong = "";
        string isDungDinhDangBS = "";
        string chonMauBienTimKiem = "";
        string chonMauXeTimKiem = "";
        string tencamtimkiem = "";

        List<ListDateTimeTimKiemTheoNgay> listDateTimeTimKiemsTheoNgays = new List<ListDateTimeTimKiemTheoNgay>();

        List<HienThiDTGrid_BS> hienThiDTGrids = new List<HienThiDTGrid_BS>();
        private int tongsoBanGhi = 0;

        public frmBCBienSo()
        {
            InitializeComponent();
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BuildFilterRow(panelFilter, time, flowFilter, btnSort, btnExport);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep_BS);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label7);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label6);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label10);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label1);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label2);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(label11);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldLabel(lblPlateFormat);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxCamera);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(txtBienSo);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxLoaiXe);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxMauBien);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxMauXe);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxHienThi_BS);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleFieldInput(cbxPlateFormat);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleInfoTable(tblInfo,
                new KeyValuePair<Label, Label>(lblCameraKey, lblCameraBS),
                new KeyValuePair<Label, Label>(lblLoaiXeKey, lblChiTietLoaiXe),
                new KeyValuePair<Label, Label>(lblMauXeKey, lblChiTietMauXe),
                new KeyValuePair<Label, Label>(lblMauBienKey, lblChiTietMauBien),
                new KeyValuePair<Label, Label>(lblDoiTuongKey, lblDoiTuongBS),
                new KeyValuePair<Label, Label>(lblGpsKey, lblGpsBS),
                new KeyValuePair<Label, Label>(lblNoteKey, lblNoteBS));
            Lang.Apply(this);
            ApplyLanguage();
            if (ReportText.En) { cmiXacNhanXuLy.Text = "Confirm handling"; cmiGhiChu.Text = "Note..."; }
            FillFilterLists();
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền

            // Chỉ hiển thị: STT, Thời gian, Camera, Biển số, Loại xe, Màu biển, Màu xe, Ghi chú, Trạng thái
            // (các cột khác vẫn giữ trong designer để các handler lấy IDEvent/BangEvent/ảnh/tọa độ theo tên cột).
            dataGridView.Columns["TimeColumn"].HeaderText = T("Thời gian", "Time");
            dataGridView.Columns["DateColumn"].Visible = false;   // ngày tách riêng chỉ phục vụ tracking
            dataGridView.Columns["TimeColumn"].Visible = true;    // một cột Thời gian dd/MM/yyyy HH:mm:ss (y Processing)
            dataGridView.Columns["VehicleTypeByAIColumn"].HeaderText = T("Loại xe", "Vehicle type");
            dataGridView.Columns["GhiChuXuLyColumn"].HeaderText = T("Ghi chú", "Note");
            dataGridView.Columns["TrangThaiColumn"].HeaderText = T("Trạng thái", "Status");
            foreach (string c in new[] { "VehicleTypeColumn", "IDEventColumn", "BangEventColumn", "MaSoDIemGSColumn", "MaSoHuongGSColumn", "CamIDColumn",
                "DauDuoiColumn", "LogoColumn", "TocDoColumn", "PathImageBienSoColumn", "PathImagePhuongTienColumn", "PathImageToanCanhColumn",
                "PathImageToanCanhVeHinhColum", "RecBienSoColumn", "RecPhuongTienColumn", "RecGioiHan", "DungDinhDangBSColumn", "XacNhanXoaColumn",
                "LyDoBoBienSoColumn", "DoiChieuThanhCongColumn", "IdDoiTuongColumn", "HoTenDoiTuongColumn", "DiaChiDoiTuongColumn",
                "GhiChuDoiTuongColumn", "CanBoLienHeColumn", "ChucVuColumn", "DonViColumn", "DienThoaiColumn", "NamSinhDoiTuongColumn",
                "BietDanhDoiTuongColumn", "VuViecColumn", "KinhDoColumn", "ViDoColumn", "IpMayColumn", "ConfidenceColumn",
                "ConfidenceBsFormatColumn", "ConfidenceLoaiXeColumn", "ConfidenceMauXeColumn", "ConfidenceDauDuoiColumn",
                "RecognizeTimeColumn", "ReCheckAIBBColumn", "Base64StringImgBienSoColumn", "NguoiXuLyColumn" })
                dataGridView.Columns[c].Visible = false;

            // Lưới y Processing: STT, Thời gian, Camera, Biển số, Loại xe, Màu biển, Màu xe, Ghi chú, Trạng thái
            // (DateColumn giữ ngày tách riêng cho tracking, đặt ở cuối và ẩn)
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.StyleEventGrid(dataGridView,
                new[] { "IDColumn", "ChonColumn", "TimeColumn", "CameraColumn", "PlateNumberColumn", "VehicleTypeByAIColumn", "MauBienColumn", "MauXeColumn", "GhiChuXuLyColumn", "TrangThaiColumn", "DateColumn" },
                new float[] { 0.4f, 0.35f, 1.5f, 1.6f, 1.1f, 1f, 0.8f, 0.8f, 2f, 1f, 0.55f });

            // thanh phân trang phẳng, luôn nằm sát phải chân trang
            pager.PageRequested += pager_PageRequested;
            lblTotal.SizeChanged += (s, e) => lblTongSo.Left = lblTotal.Right + 12;
        }

        static bool En { get { return ReportText.En; } }
        static string T(string vi, string en) { return En ? en : vi; }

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

        /// <summary>Danh sách lựa chọn của các ô lọc (thứ tự mục = giá trị mà btnFind_Click đọc qua SelectedIndex).</summary>
        void FillFilterLists()
        {
            cbxCamera.Items.Add(T("Tất cả", "All"));   // camera thật thêm ở Load
            foreach (string s in new[] { T("Tất cả", "All"), T("Xe máy", "Motorbike"), T("Ô tô", "Car (all)"), T("Xe con", "Car"), T("Xe khách", "Bus"), T("Xe tải", "Truck") })
                cbxLoaiXe.Items.Add(s);
            foreach (string s in new[] { T("Tất cả", "All"), T("Biển trắng", "White"), T("Biển xanh", "Blue"), T("Biển đỏ", "Red"), T("Biển vàng", "Yellow") })
                cbxMauBien.Items.Add(s);
            foreach (string s in new[] { T("Tất cả", "All"), T("Đen", "Black"), T("Trắng", "White"), T("Xám & Bạc", "Gray & Silver"), T("Xanh dương", "Blue"), T("Đỏ", "Red"),
                                         T("Xanh lá", "Green"), T("Xanh lơ", "Cyan"), T("Nâu", "Brown"), T("Nâu nhạt", "Beige"), T("Đỏ rượu vang", "Bordeaux"),
                                         T("Vàng", "Yellow"), T("Cam", "Orange"), T("Tím", "Purple"), T("Hồng", "Pink") })
                cbxMauXe.Items.Add(s);
            // 0 tất cả, 1 cảnh báo, 2 không cảnh báo (đã xóa tạm chọn ở ô "Xóa tạm", đúng / sai định dạng ở ô "Định dạng biển")
            foreach (string s in new[] { T("Tất cả biển số", "All plates"), T("Cảnh báo", "Alerts"), T("Không cảnh báo", "No alert") })
                cbxHienThi_BS.Items.Add(s);
            FillPlateFormats();
            foreach (string s in new[] { T("Mới nhất trước", "Newest first"), T("Cũ nhất trước", "Oldest first") })
                cbxSapXep_BS.Items.Add(s);
        }

        void ApplyLanguage()
        {
            if (!En) return;
            Text = "License plate event report";
            label7.Text = "Camera"; label6.Text = "Plate"; label10.Text = "Vehicle"; label1.Text = "Plate color"; label2.Text = "Vehicle color";
            label11.Text = "Show"; lblPlateFormat.Text = "Plate format"; label4.Text = "Sort";
            STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtBienSo, "e.g. 29A*123");
            btnFind.Text = "Search";
            btnHienChonTracking.Text = "Select tracking"; btnLayLaiDuLieu.Text = "Restore";
            lblTieuDe.Text = "Event image";
            btnBatZoom.Text = "Large view"; btnVmsVideo.Text = "VMS video";
            btnCopyAnh.Text = cmiCopyAnh.Text = "Save image"; btnCopyAnhGoc.Text = "Save original"; btnSaveImage.Text = "Save image"; btnDetail.Text = "Details"; btnRegPlate.Text = "Register alert plate";
            cmiXoaDuLieu.Text = "Delete"; cmiKhoiPhuc.Text = "Restore"; cmiSuaBienSo.Text = "Edit plate"; chkXoaTam.Text = "Temporarily deleted";
            IDColumn.HeaderText = "No."; ChonColumn.HeaderText = "Select"; DateColumn.HeaderText = "Date"; TimeColumn.HeaderText = "Time";
            PlateNumberColumn.HeaderText = "Plate"; VehicleTypeByAIColumn.HeaderText = "Vehicle (AI)"; MauBienColumn.HeaderText = "Plate color";
            MauXeColumn.HeaderText = "Vehicle color"; DoiChieuThanhCongColumn.HeaderText = "Alert match"; HoTenDoiTuongColumn.HeaderText = "Subject";
            KinhDoColumn.HeaderText = "Longitude"; ViDoColumn.HeaderText = "Latitude"; IpMayColumn.HeaderText = "Processor IP";
            PathImageBienSoColumn.HeaderText = "Plate image file"; PathImageToanCanhVeHinhColum.HeaderText = "Scene image file";
            lblTotal.Text = "Total: 0 records";
        }
  
        private void frmBaoCaoBS_Load(object sender, EventArgs e)
        {
            try
            {
                pageRows = AppState.configs.soBanGhiPhanTrang;

                if (AppState.configs.soBanGhiPhanTrang >= 10000000)
                {
                    pager.Visible = false;
                    dataGridView.Height += 31;
                }


                // y frmBCKhuonMat / frmBCAnNinh: cùng nguồn LoadCameraItems (tbl_cameras, theo id).
                // Trước đây dùng LoadCamera() -> GetNames() (group by name, mất id) nên lọc theo
                // cbxCamera.Text không khớp với TenCameraTheoCauHinh và trùng tên camera.
                cbxCamera.Items.Clear();
                cbxCamera.Items.Add(T("Tất cả", "All"));
                foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                    cbxCamera.Items.Add(cam);


                cbxCamera.SelectedIndex = 0;
                cbxLoaiXe.SelectedIndex = 0;
                cbxMauBien.SelectedIndex = 0;
                cbxMauXe.SelectedIndex = 0;
                cbxSapXep_BS.SelectedIndex = 0;
                cbxHienThi_BS.SelectedIndex = 0;
                dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
                dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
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

        private void dataGridView_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == dataGridView.Columns["ChonColumn"].Index)
            {
                dataGridView.EndEdit();
            }
        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong dataGridView1_KeyUp", ex);
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong dataGridView1_KeyDown", ex);
            }
        }


        private void btnExport_Click(object sender, EventArgs e)
        {
            menuExport.Show(btnExport, 0, btnExport.Height);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!time.IsValid)
            {
                MessageBox.Show(T("Thời gian bắt đầu phải trước thời gian kết thúc.", "Start time must be before end time."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // khoảng thời gian lấy từ bộ chọn thời gian mới
                rangeFrom = time.From;
                rangeTo = time.To;
                STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.RecordReportView(this, rangeFrom, rangeTo);

                btnLayLaiDuLieu.Visible = false;

                resetThongTin();
                phienTimKiem++;
                if (timkiemWorker.IsBusy)
                {
                    timkiemWorker.CancelAsync();
                }

                dateFrom = rangeFrom;
                dateTo = rangeTo;
                
                listDateTimeTimKiemsTheoNgays.Clear();
                #region tinh toan so ngay giua dieu kien tim kiem
                bool isContinue = false;
                if (dateFrom > dateTo)
                {
                    isContinue = false;
                }
                else
                {
                    isContinue = true;
                    int soNgay = 1;

                    #region Tính số ngày cần tìm dữ liệu
                    DateTime trungGian = dateFrom;
                    while (dateTo.Date > trungGian.Date)
                    {
                        soNgay++;
                        trungGian = trungGian.AddDays(1);
                    }
                    #endregion

                    #region Tạo list danh sách các ngày cần tìm
                    if (soNgay == 1)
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
                    #endregion
                }
                #endregion

                printTitle1 = T("Từ ", "From ") + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + T(" đến ", " to ") + dateTo.ToString("dd/MM/yyyy HH:mm:ss");

                #region Chọn theo tên cam / điểm giám sát
                // cbxCamera giờ chứa CameraItem (No = id trong tbl_cameras): lọc theo tên hiển thị
                // "No - Name" như TenCameraTheoCauHinh, không còn dùng GetNames() chỉ theo tên.
                cameraFilter = cbxCamera.SelectedIndex > 0 ? cbxCamera.Text : "";
                if (cbxCamera.SelectedIndex > 0)
                {
                    tencamtimkiem = cbxCamera.Text;
                }
                else
                {
                    tencamtimkiem = "";
                }
                #endregion

                #region Chọn theo biển số
                bool isTimBangWildCard = true;
                if (txtBienSo.Text.Contains("-") || txtBienSo.Text.Contains("."))
                {
                    isTimBangWildCard = false;
                }
                else
                {
                    Int64 biensotimkiem_int = 0;
                    Int64.TryParse(txtBienSo.Text, out biensotimkiem_int);
                    if (biensotimkiem_int > 0)
                        isTimBangWildCard = true;
                    else
                        isTimBangWildCard = false;
                }
                if (isTimBangWildCard)
                {
                    biensotimkiem = txtBienSo.Text;
                    biensotimkiem_CoKyTuChu = "";

                    if (!biensotimkiem.Contains("?") && !biensotimkiem.Contains("*"))
                        biensotimkiem = "*" + biensotimkiem + "*";
                }
                else
                {
                    biensotimkiem = "";
                    biensotimkiem_CoKyTuChu = txtBienSo.Text;
                }

                biensotimkiem_Tinh = new List<string>();



                #endregion

                #region Chọn hiển thị
                // 0-Tất cả biển số; 1-Cảnh báo; 2-Không cảnh báo
                switch (cbxHienThi_BS.SelectedIndex)
                {
                    case 0:
                        isDoiChieuThanhCong = "";
                        break;
                    case 1:
                        isDoiChieuThanhCong = "true";
                        break;
                    case 2:
                        isDoiChieuThanhCong = "false";
                        break;
                }
                xacNhanXoa = chkXoaTam.Checked ? "true" : "false";
                btnLayLaiDuLieu.Visible = chkXoaTam.Checked;
                isDungDinhDangBS = PlateFormatQuery;

                #endregion

                #region Chọn Loại xe
                chonLoaiXeOto = "";
                chonLoaiXeTimKiem = "";
                chonLoaiXeTimKiem_term = new string[] { };

                chonLoaiXe = cbxLoaiXe.SelectedIndex;
                switch (chonLoaiXe)
                {
                    // Tất cả
                    // Xe máy    vehicleTypeByAI = 'motor'
                    // Ô tô      vehicleTypeByAI = 'car bus truck',      vehicletype = 2
                    // Xe con    vehicleTypeByAI = 'car',                vehicletype = 2
                    // Xe khách  vehicleTypeByAI = 'bus',                vehicletype = 2 
                    // Xe tải    vehicleTypeByAI = 'truck',              vehicletype = 2

                    case 0:
                        //Tat ca
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { };
                        break; 
                    case 1:
                        //xe may
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "motor" };
                        break; 
                    case 2:
                        //oto
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "car", "bus", "truck" };
                        break;
                    case 3://oto con
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "car" };
                        break;
                    case 4://oto khach
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "bus" };
                        break;
                    case 5://oto tai
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "truck" };
                        break;
                }
                #endregion

                #region Chọn màu biển số
                //0-Tất cả, 1-Biển trắng, 2-Biển xanh, 3-Biển đỏ, 4-Biển vàng
                chonMauBienTimKiem = "";
                if (cbxMauBien.SelectedIndex == 0)
                {
                    chonMauBienTimKiem = "";
                }
                else
                {
                    chonMauBienTimKiem = (cbxMauBien.SelectedIndex - 1).ToString();
                }
                #endregion

                #region Chọn màu xe
                //0-Tất cả, 1-Đen, 2-Trắng, 3-Xám & Bạc, 4-Xanh dương, 5-Đỏ, 6-Xanh lá, 7-Xanh lơ
                //8-Nâu, 9-Nâu nhạt, 10-Đỏ rượu vang, 11-Vàng, 12-Cam, 13Tím, 14-Hồng

                //mau xe cam HIK
                //Color: 0- other color, 1- white, 2- silver, 3- gray, 4- black, 5- red, 6- deep blue, 7- blue, 8- yellow,
                //9- green, 10- brown, 11- pink, 12- purple, 13- dark gray, 14- cyan, 0xff- unrecognized color 
                //mau xe luu string (white, silver, gray...)
                int chonMauXe = cbxMauXe.SelectedIndex;
                switch (chonMauXe)
                {
                    case 0://Tat ca
                        chonMauXeTimKiem = "";
                        break; 
                    case 1:// Đen
                        chonMauXeTimKiem = "black";
                        break;
                    case 2://trang
                        chonMauXeTimKiem = "white";
                        break;
                    case 3://xam
                        chonMauXeTimKiem = "gray";
                        break;
                    case 4://Xanh nước biển
                        chonMauXeTimKiem = "blue";
                        break;
                    case 5://do
                        chonMauXeTimKiem = "red";
                        break;
                    case 6://Xanh lá cây
                        chonMauXeTimKiem = "green";
                        break;
                    case 7://Xanh lam
                        chonMauXeTimKiem = "cyan";
                        break;
                    case 8://Nau
                        chonMauXeTimKiem = "brown";
                        break;
                    case 9://Be
                        chonMauXeTimKiem = "beige";
                        break;
                    case 10://Đỏ booc-đô
                        chonMauXeTimKiem = "bordeaux";
                        break;
                    case 11://vang
                        chonMauXeTimKiem = "yellow";
                        break;
                    case 12://cam
                        chonMauXeTimKiem = "orange";
                        break;
                    case 13://tim
                        chonMauXeTimKiem = "violet";
                        break;
                    case 14://hong
                        chonMauXeTimKiem = "pink";
                        break;
                    
                }
                #endregion

                #region Chọn sắp xếp hiển thị theo thứ tự thời gian sự kiện
                // 0-Thời gian giảm dần, 1-Thời gian tăng dần
                sapxep = cbxSapXep_BS.SelectedIndex;
                #endregion

                progressBar1.Visible = picLoading.Visible = true;

                if (!timkiemWorker.IsBusy)
                {
                    chkXoaTam.Enabled = false;   // tải xong danh sách mới cho đổi tiếp
                    timkiemWorker.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnFind_Click", ex);
            }
        }


        // Phân trang phía server trên Elasticsearch: lúc tìm chỉ đếm và lấy trang đầu, lật trang thì hỏi ES đúng trang đó
        // theo dữ liệu hiện tại (sự kiện mới ghi vào thì tổng số và số trang tăng theo).
        PlateEventSearch timKiemBienSo;                        // lần tìm đang hiển thị
        PlateEventSearch timKiemMoi;                           // kết quả của worker, gán khi worker xong
        List<IHit<BienSoLuuES>> trangDauMoi = new List<IHit<BienSoLuuES>>();
        List<IHit<BienSoLuuES>> trangHienTai = new List<IHit<BienSoLuuES>>();
        int viTriDauTrang = 0;                                 // số thứ tự (từ 0) của dòng đầu trang đang hiển thị
        int phienTimKiem = 0;                                  // tăng mỗi lần tìm: bỏ kết quả lật trang của lần tìm cũ

        bool DangXemXoaTam { get { return xacNhanXoa == "true"; } }

        /// <summary>Xe lặp lại (tự xóa) không được đánh dấu đúng định dạng, nên xem biển xóa tạm thì mặc định lấy mọi định dạng.</summary>
        private void chkXoaTam_CheckedChanged(object sender, EventArgs e)
        {
            cbxPlateFormat.SelectedIndex = Array.IndexOf(PlateCodes.PlateFormatChoices, chkXoaTam.Checked ? (bool?)null : true);
            btnFind_Click(null, null);
        }

        void FillPlateFormats()
        {
            foreach (var v in PlateCodes.PlateFormatChoices) cbxPlateFormat.Items.Add(PlateCodes.PlateFormatName(v));
            cbxPlateFormat.SelectedIndex = 0;
        }

        /// <summary>Giá trị lọc theo trường isDungDinhDangBS; rỗng = tất cả.</summary>
        string PlateFormatQuery
        {
            get
            {
                bool? valid = PlateCodes.PlateFormatChoices[Math.Max(0, cbxPlateFormat.SelectedIndex)];
                return valid == null ? "" : valid.Value ? "true" : "false";
            }
        }

        /// <summary>Câu truy vấn theo điều kiện đang chọn (chụp giá trị lúc gọi, dùng lại cho mọi trang và xuất Excel).</summary>
        private Func<QueryContainerDescriptor<BienSoLuuES>, QueryContainer> TaoTruyVan()
        {
            string bs = biensotimkiem, bsChu = biensotimkiem_CoKyTuChu, loaiXe = chonLoaiXeTimKiem, loaiOto = chonLoaiXeOto;
            string[] loaiXeTerm = chonLoaiXeTimKiem_term;
            string mauBien = chonMauBienTimKiem, mauXe = chonMauXeTimKiem, xoa = xacNhanXoa;
            string doiChieu = isDoiChieuThanhCong, dungDinhDang = isDungDinhDangBS, cam = tencamtimkiem;
            DateTime tu = dateFrom, den = dateTo;
            string[] maTinh = biensotimkiem_Tinh.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()).ToArray();

            return q => q.Bool(b => b
                .Must(
                    mu => mu.Wildcard(c => c.Field(p => p.PlateNumber).Value(bs)),
                    mu => mu.MatchPhrasePrefix(m => m.Field(f => f.PlateNumber).Query(bsChu)),
                    mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(loaiXe)),
                    mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(loaiOto)),
                    mu => mu.Terms(c => c.Field(p => p.VehicleTypeByAI).Terms(loaiXeTerm)),
                    mu => mu.Match(m => m.Field(f => f.MauBien).Query(mauBien)),
                    mu => mu.Match(m => m.Field(f => f.MauXe).Query(mauXe)),
                    mu => mu.Match(m => m.Field(f => f.XacNhanXoa).Query(xoa)),
                    mu => mu.Match(m => m.Field(f => f.IsDoiChieuThanhCong).Query(doiChieu)),
                    mu => mu.Match(m => m.Field(f => f.IsDungDinhDangBS).Query(dungDinhDang)),
                    mu => mu.Match(m => m.Field(f => f.ViTri).Query(cam).Operator(Operator.And)),
                    mu => mu.DateRange(r => r.Field(f => f.EventDateTime).GreaterThanOrEquals(tu).LessThanOrEquals(den).TimeZone("+07:00")),
                    // lọc theo tỉnh: 2 ký tự đầu biển số là một trong các mã tỉnh (trước đây lọc từng bản ghi ở máy khách)
                    mu => maTinh.Length == 0 ? null : mu.Bool(t => t
                        .Should(maTinh.Select(ma => (Func<QueryContainerDescriptor<BienSoLuuES>, QueryContainer>)
                                    (s => s.Prefix(p => p.Field("plateNumber.keyword").Value(ma)))).ToArray())
                        .MinimumShouldMatch(1))
                ));
        }

        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                timKiemMoi = null;
                trangDauMoi = new List<IHit<BienSoLuuES>>();
                if (worker.CancellationPending || dateFrom > dateTo) return;

                // một truy vấn cho cả khoảng thời gian (mọi tháng), đếm tổng và lấy trang đầu
                var search = new PlateEventSearch(AppState.configs.clientES, dateFrom, dateTo, TaoTruyVan(), sapxep != 1);
                trangDauMoi = search.Open(pageRows, true);
                timKiemMoi = search;
                worker.ReportProgress(100);

                UiHelper.SetControlPropertyValue(lblTongSo, "Text", Lang.T("Tổng ") + search.Total.ToString("n0") + " / " + search.TotalInIndices.ToString("n0") + Lang.T(" sự kiện"));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timkiemWorker_DoWork", ex);
                UiHelper.SetControlPropertyValue(lblTongSo, "Text", Lang.T("Lỗi tìm kiếm Elasticsearch, xem log"));
            }
        }

        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressBar1.Visible = picLoading.Visible = false;
            chkXoaTam.Enabled = true;

            timKiemBienSo = timKiemMoi;
            currentPage = 1;
            CapNhatTongSo();
            HienTrang(0, trangDauMoi);
            refreshPagination();
            dataGridView1_CellClick(null, null);
        }

        /// <summary>Cập nhật tổng số bản ghi, số trang và nhãn tổng theo lần hỏi ES gần nhất.</summary>
        private void CapNhatTongSo()
        {
            long tong = timKiemBienSo == null ? 0 : timKiemBienSo.Total;
            tongsoBanGhi = (int)Math.Min(tong, int.MaxValue);
            pagesCount = Math.Max(1, (int)Math.Ceiling(tong * 1.0 / pageRows));
            pager.Enabled = tong > 0;
            btnHienChonTracking.Enabled = btnTracking.Enabled = tong > 0;
            lblTotal.Text = StaticPool.language != "en-US"
                ? Lang.T("Tổng số: ") + tongsoBanGhi.ToString("n0") + Lang.T(" bản ghi")
                : "Total: " + tongsoBanGhi.ToString("n0") + " events";
        }

        /// <summary>Hiển thị một trang đã lấy từ ES.</summary>
        private void HienTrang(int offset, List<IHit<BienSoLuuES>> hits)
        {
            trangHienTai = hits ?? new List<IHit<BienSoLuuES>>();
            viTriDauTrang = offset;
            rebindGridForPageChange();
        }

        /// <summary>Lấy trang currentPage từ ES ở luồng nền rồi hiển thị.</summary>
        private async Task TaiTrangHienTai()
        {
            var search = timKiemBienSo;
            if (search == null) return;
            int phien = phienTimKiem;
            progressBar1.Visible = picLoading.Visible = true;
            try
            {
                int offset = (currentPage - 1) * pageRows;
                List<IHit<BienSoLuuES>> trang = await Task.Run(() => search.GetPage(offset, pageRows));
                if (phien != phienTimKiem || IsDisposed) return;   // đã có lần tìm mới trong lúc tải

                CapNhatTongSo();
                if (trang.Count == 0 && search.Total > 0 && currentPage > pagesCount)
                {
                    // dữ liệu trên ES đã bớt đi: trang đang xin không còn, lùi về trang cuối hiện có
                    currentPage = pagesCount;
                    offset = (currentPage - 1) * pageRows;
                    trang = await Task.Run(() => search.GetPage(offset, pageRows));
                    if (phien != phienTimKiem || IsDisposed) return;
                    CapNhatTongSo();
                }
                HienTrang(offset, trang);
                refreshPagination();
                dataGridView1_CellClick(null, null);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong TaiTrangHienTai", ex);
                MessageBox.Show(Lang.T("Không tải được trang từ Elasticsearch: ") + UserError.Text(ex));
            }
            finally
            {
                if (phien == phienTimKiem && !IsDisposed)
                    progressBar1.Visible = picLoading.Visible = false;
            }
        }

        /// <summary>Bản ghi của dòng đang chọn trong trang đang hiển thị (không phải hỏi lại ES).</summary>
        private IHit<BienSoLuuES> TimTrongTrang(string bangEvent, string idEvent)
        {
            return trangHienTai.FirstOrDefault(h => h.Id == idEvent && h.Index == bangEvent);
        }

        private int currentPage = 1;
        int pagesCount = 1;
        int pageRows = 10;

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
                // trang đã lấy sẵn từ ES (một request cho cả trang), không hỏi lại từng dòng
                for (int k = 0; k < trangHienTai.Count; k++)
                {
                    IHit<BienSoLuuES> hit = trangHienTai[k];
                    int i = viTriDauTrang + k;

                    string idEvent = hit.Id;
                    string bangEvent = hit.Index;
                    BienSoLuuES source = hit.Source;

                    string stt = (i + 1).ToString("n0");

                    DateTime eventDateTime = source.EventDateTime;
                    string ngay = eventDateTime.ToString("dd/MM/yyyy");
                    string gio = eventDateTime.ToString("HH:mm:ss");
                    string thoiGian = eventDateTime.ToString("dd/MM/yyyy HH:mm:ss");   // một cột Thời gian, y Processing


                    string plateNumber = source.PlateNumber;

                    string viTri = source.ViTri;

                    string maSoDiemGS = source.MaSoDiemGS.ToString();
                    string maSoHuongGS = source.MaSoHuongGS.ToString();
                    string camID = source.CamID.ToString();

                    string vehicleTypeByAI = source.VehicleTypeByAI;
                    if (vehicleTypeByAI == "motor")
                    {
                        vehicleTypeByAI = StaticPool.language != "en-US" ? "Xe máy" : "Motorbike";
                    }
                    else if (vehicleTypeByAI == "car")
                    {
                        vehicleTypeByAI = StaticPool.language != "en-US" ? "Ô tô con" : "Car";
                    }
                    else if (vehicleTypeByAI == "truck")
                    {
                        vehicleTypeByAI = StaticPool.language != "en-US" ? "Ô tô tải" : "Truck";
                    }
                    else if (vehicleTypeByAI == "bus")
                    {
                        vehicleTypeByAI = StaticPool.language != "en-US" ? "Ô tô buýt" : "Bus";
                    }

                    int vehicleType = source.VehicleType;

                    string maubien = StaticPool.language != "en-US" ? "Biển trắng" : "White";
                    if (source.MauBien == 0)
                    {
                        maubien = StaticPool.language != "en-US" ? "Biển trắng" : "White";
                    }
                    else if (source.MauBien == 1)
                    {
                        maubien = StaticPool.language != "en-US" ? "Biển xanh" : "Blue";
                    }
                    else if (source.MauBien == 2)
                    {
                        maubien = StaticPool.language != "en-US" ? "Biển đỏ" : "Red";
                    }
                    else if (source.MauBien == 3)
                    {
                        maubien = StaticPool.language != "en-US" ? "Biển vàng" : "Yellow";
                    }

                    string mauXeTA = source.MauXe;
                    string tenmauxe = mauXeTA;
                    if (mauXeTA == "black" && StaticPool.language != "en-US")//Đen
                    {
                        tenmauxe = Lang.T("Đen");
                    }
                    else if (mauXeTA == "white" && StaticPool.language != "en-US")//trang
                    {
                        tenmauxe = Lang.T("trắng");
                    }
                    else if (mauXeTA == "gray" && StaticPool.language != "en-US")//xam
                    {
                        tenmauxe = Lang.T("xám");
                    }
                    else if (mauXeTA == "grey_silver" && StaticPool.language != "en-US")//xam
                    {
                        tenmauxe = Lang.T("xám bạc");
                    }
                    else if (mauXeTA == "blue" && StaticPool.language != "en-US")//Xanh nước biển
                    {
                        tenmauxe = Lang.T("xanh nước biển");
                    }
                    else if (mauXeTA == "red" && StaticPool.language != "en-US")//do
                    {
                        tenmauxe = Lang.T("đỏ");
                    }
                    else if (mauXeTA == "green" && StaticPool.language != "en-US")//Xanh lá cây
                    {
                        tenmauxe = Lang.T("xanh lá cây");
                    }
                    else if (mauXeTA == "cyan" && StaticPool.language != "en-US")//Xanh lam
                    {
                        tenmauxe = "xanh lam";
                    }
                    else if (mauXeTA == "brown" && StaticPool.language != "en-US")//Nau
                    {
                        tenmauxe = Lang.T("nâu");
                    }
                    else if (mauXeTA == "beige" && StaticPool.language != "en-US")//Be
                    {
                        tenmauxe = "be";
                    }
                    else if (mauXeTA == "bordeaux" && StaticPool.language != "en-US")//Đỏ booc-đô
                    {
                        tenmauxe = Lang.T("đỏ bordeaux");
                    }
                    else if (mauXeTA == "yellow" && StaticPool.language != "en-US")//vang
                    {
                        tenmauxe = Lang.T("vàng");

                    }
                    else if (mauXeTA == "orange" && StaticPool.language != "en-US")//cam
                    {
                        tenmauxe = "cam";

                    }
                    else if ((mauXeTA == "purple" || mauXeTA == "violet") && StaticPool.language != "en-US")//tim
                    {
                        tenmauxe = Lang.T("tím");

                    }
                    else if (mauXeTA=="pink" && StaticPool.language != "en-US")//hong
                    {
                        tenmauxe = Lang.T("hồng");
                    }

                    string dauXeDuoiXe = source.DauXeDuoiXe;

                    string logoXe = source.LogoXe.ToString();
                    string tocDoXe = source.TocDoXe.ToString();

                    string pathImageBienSo = source.PathImageBienSo;
                    string pathImagePhuongTien = source.PathImagePhuongTien;
                    string pathImageToanCanh = source.PathImageToanCanh;
                    string pathImageToanCanhVeHinh = source.PathImageToanCanhVeHinh;
                    

                    if (!AppState.configs.localReport)
                    {
                        pathImageBienSo = ImageService.ConvertPathImageToNetworkLink(source.PathImageBienSo,source.IPMay);
                        pathImagePhuongTien = ImageService.ConvertPathImageToNetworkLink(source.PathImagePhuongTien, source.IPMay);
                        pathImageToanCanh = ImageService.ConvertPathImageToNetworkLink(source.PathImageToanCanh, source.IPMay);
                        pathImageToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(source.PathImageToanCanhVeHinh, source.IPMay);
                    }


                    string recBienSo = source.RecBienSo;
                    string recPhuongTien = source.RecPhuongTien;
                    string recGioiHan = source.RecGioiHan;

                    string isDungDinhDangBS = source.IsDungDinhDangBS.ToString();

                    string xacNhanXoa = source.XacNhanXoa.ToString();
                    string lyDoBoBienSo = source.LyDoBoBienSo;
                    string isDoiChieuThanhCong = source.IsDoiChieuThanhCong.ToString();

                    string idDoiTuong = source.IDDoiTuong.ToString();
                    string hoTenDoiTuong = source.HoTenDoiTuong;
                    string diaChiDoiTuong = source.DiaChiDoiTuong;
                    string ghiChuDoiTuong = source.GhiChuDoiTuong;
                    string canBoLienHe = source.CanBoLienHe;
                    string chucVu = source.ChucVu;
                    string donVi = source.DonVi;
                    string dienThoai = source.DienThoai;
                    string namSinhDoiTuong = source.NamSinhDoiTuong;
                    string bietDanhDoiTuong = source.BietDanhDoiTuong;
                    string vuViec = source.VuViec;

                  
                    string kinhDo = source.KinhDo.ToString();
                    string viDo = source.ViDo.ToString();
                    string ipMay = source.IPMay;

                    string confidence = source.Confidence.ToString();
                    string confidence_bs_format = source.Confidence_bs_format.ToString();
                    string confidence_mau_xe = source.Confidence_mau_xe.ToString();
                    string confidence_loai_xe = source.Confidence_loai_xe.ToString();
                    string confidence_dau_duoi = source.Confidence_dau_duoi.ToString();

                    string recognizeTime = source.RecognizeTime.ToString(); ;
                    string reCheckAIBB = source.ReCheckAIBB.ToString(); ;

                    string base64StringImgBienSo = source.Base64StringImgBienSo;
                    string base64StringImgPhuongTien = source.Base64StringImgPhuongTien;



                    //ID, IDEvent, Table, Chon, Date,Time,PlateNumber, Camera, 
                    //MaSoDIemGS, MaSoHuongGS, CamID, 
                    //VehicleTypeByAI, VehicleType, MauBien, MauXe, DauDuoi, Logo, TocDo,
                    //PathImageBienSo, PathImagePhuongTien, PathImageToanCanh, PathImageToanCanhVeHinhColum;
                    //RecBienSo, RecPhuongTien, RecGioiHan;
                    //DungDinhDangBS, XacNhanXoa, LyDoBoBienSo, DoiChieuThanhCong,
                    //IdDoiTuong, HoTenDoiTuong, DiaChiDoiTuong, GhiChuDoiTuong, CanBoLienHe, ChucVu, DonVi, DienThoai, NamSinhDoiTuong, BietDanhDoiTuong, VuViec,
                    //KinhDo, ViDo, IpMay,
                    //Confidence, ConfidenceBsFormat, ConfidenceLoaiXe, ConfidenceMauXe, ConfidenceDauDuoi, RecognizeTime, ReCheckAIBB, 
                    //Base64StringImgBienSo, Base64StringImgPhuongTien
                dataGridView.Rows.Add(
                    stt, false, ngay, thoiGian, plateNumber, TenCameraTheoCauHinh(source.CamID, viTri),
                    vehicleTypeByAI, vehicleType, maubien, tenmauxe,
                    idEvent, bangEvent,
                    maSoDiemGS, maSoHuongGS, camID,
                    dauXeDuoiXe, logoXe, tocDoXe,
                    pathImageBienSo, pathImagePhuongTien, pathImageToanCanh, pathImageToanCanhVeHinh,
                    recBienSo, recPhuongTien, recGioiHan,
                    isDungDinhDangBS, xacNhanXoa, lyDoBoBienSo, isDoiChieuThanhCong,
                    idDoiTuong, hoTenDoiTuong, diaChiDoiTuong, ghiChuDoiTuong, canBoLienHe, chucVu, donVi, dienThoai, namSinhDoiTuong, bietDanhDoiTuong, vuViec,
                    kinhDo, viDo, ipMay,
                    confidence, confidence_bs_format, confidence_loai_xe,confidence_mau_xe, confidence_dau_duoi, recognizeTime, reCheckAIBB, 
                    base64StringImgBienSo, base64StringImgPhuongTien

                    );
                    FillReview(dataGridView.Rows[dataGridView.RowCount - 1], source.TocDoXe, source.ChucVu, EventReview.PlateNote(source.LyDoBoBienSo));
                    if (xacNhanXoa == "True")
                    {
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.Gray;
                    }
                    if (isDoiChieuThanhCong == "True")
                    {
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong rebindGridForPageChangeCore", ex);
            }
        }

        /// <summary>Người dùng chọn trang từ thanh phân trang: lấy trang đó từ ES ở luồng nền rồi vẽ lại lưới.</summary>
        private async void pager_PageRequested(object sender, int page)
        {
            try
            {
                currentPage = Math.Max(1, Math.Min(page, pagesCount));
                await TaiTrangHienTai();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong pager_PageRequested", ex);
            }
        }

        private void refreshPagination()
        {
            pager.PageSize = pageRows;
            pager.Set(tongsoBanGhi, currentPage);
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
                btnBatZoom.Text = T("Xem ảnh lớn", "Large view");

                string bienso = dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value.ToString();
                string fileAnhBienSoTimKiem = dataGridView.CurrentRow.Cells["PathImageToanCanhVeHinhColum"].Value.ToString();
                string idEvent = dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString();
                string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();

                lblChiTietBS.Text = dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value.ToString();
                string doiTuong = Convert.ToString(dataGridView.CurrentRow.Cells["HoTenDoiTuongColumn"].Value);
                lblDoiTuongBS.Text = string.IsNullOrWhiteSpace(doiTuong) ? "—" : doiTuong;
                lblNgayGio.Text = lblCameraBS.Text = lblChiTietLoaiXe.Text = lblChiTietMauXe.Text = lblChiTietMauBien.Text = "—";
                lblGpsBS.Text = lblNoteBS.Text = "—";
                string kd = Convert.ToString(dataGridView.CurrentRow.Cells["KinhDoColumn"].Value).Trim();
                string vd = Convert.ToString(dataGridView.CurrentRow.Cells["ViDoColumn"].Value).Trim();
                if (kd != "" && vd != "" && double.TryParse(kd, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double kdv) && double.TryParse(vd, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double vdv) && (kdv != 0 || vdv != 0))
                    lblGpsBS.Text = vd + ", " + kd;
                string ghiChuBS = Convert.ToString(dataGridView.CurrentRow.Cells["GhiChuXuLyColumn"].Value).Trim();
                lblNoteBS.Text = ghiChuBS == "" ? "—" : ghiChuBS;

                // bản ghi đã có trong trang đang hiển thị: không phải hỏi lại ES khi bấm dòng
                IHit<BienSoLuuES> hitDangChon = TimTrongTrang(bangEvent, idEvent);
                if (hitDangChon != null)
                {
                    foreach (IHit<BienSoLuuES> item in new[] { hitDangChon })
                    {
                        EventDateTime_current = item.Source.EventDateTime;
                        MaSoDiemGS_current = item.Source.MaSoDiemGS;
                        TenCam_current = TenCameraTheoCauHinh(item.Source.CamID, item.Source.ViTri);
                        cameraId_current = item.Source.CamID;


                        DateTime dtTime = item.Source.EventDateTime;
                        string bienSo = item.Source.PlateNumber;
                        lblNgayGio.Text = dtTime.ToString("dd/MM/yyyy  HH:mm:ss");
                        lblCameraBS.Text = string.IsNullOrWhiteSpace(TenCam_current) ? "—" : TenCam_current;


                        //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
                        string maubien = Lang.T("Biển trắng");
                        if (item.Source.MauBien == 0)
                        {
                            maubien = Lang.T("Biển trắng");
                        }
                        else if (item.Source.MauBien == 1)
                        {
                            maubien = Lang.T("Biển xanh");
                        }
                        else if (item.Source.MauBien == 2)
                        {
                            maubien = Lang.T("Biển đỏ");
                        }
                        else if (item.Source.MauBien == 3)
                        {
                            maubien = Lang.T("Biển vàng");
                        }


                        lblChiTietMauBien.Text = maubien;

                        string loaixe = Lang.T("Xe mô tô");
                        //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto con, 3-oto tai, 4-bus
                        if (item.Source.VehicleType == -1)
                            loaixe = Lang.T("Xe máy điện");
                        else if (item.Source.VehicleType == 0)
                            loaixe = Lang.T("Xe gắn máy");
                        else if (item.Source.VehicleType == 1)
                            loaixe = Lang.T("Xe mô tô");
                        else if (item.Source.VehicleType >= 2)
                            loaixe = Lang.T("Ôtô");
                        if (item.Source.VehicleTypeByAI == "motor")
                        {
                            loaixe = Lang.T("Xe mô tô");
                            lblChiTietMauXe.Text = "—";
                        }
                        else
                        {
                            loaixe = Lang.T("Ôtô");

                        }
                        lblChiTietLoaiXe.Text = loaixe;

                        if (loaixe.Contains(Lang.T("Ôtô")))
                        {
                            if (item.Source.VehicleTypeByAI == "car")
                                loaixe = Lang.T("Ôtô con");
                            else if (item.Source.VehicleTypeByAI == "truck")
                                loaixe = Lang.T("Ôtô tải");
                            else if (item.Source.VehicleTypeByAI == "bus")
                                loaixe = Lang.T("Ôtô khách");

                            lblChiTietLoaiXe.Text = loaixe;

                            lblChiTietMauXe.Text = "—";
                            string mauxe = "";
                            if (item.Source.MauXe == "black")//Đen
                            {
                                mauxe = Lang.T("Đen");
                            }
                            else if (item.Source.MauXe == "white")//trang
                            {
                                mauxe = Lang.T("trắng");
                            }
                            else if (item.Source.MauXe == "gray")//xam
                            {
                                mauxe = Lang.T("xám");
                            }
                            else if (item.Source.MauXe == "grey_silver")//xam
                            {
                                mauxe = Lang.T("xám bạc");
                            }
                            else if (item.Source.MauXe.Contains("blue"))//Xanh nước biển
                            {
                                mauxe = Lang.T("xanh nước biển");
                            }
                            else if (item.Source.MauXe.Contains("red"))//do
                            {
                                mauxe = Lang.T("đỏ");
                            }
                            else if (item.Source.MauXe.Contains("green"))//Xanh lá cây
                            {
                                mauxe = Lang.T("xanh lá cây");
                            }
                            else if (item.Source.MauXe.Contains("cyan"))//Xanh lam
                            {
                                mauxe = "xanh lam";
                            }
                            else if (item.Source.MauXe.Contains("brown"))//Nau
                            {
                                mauxe = Lang.T("nâu");
                            }
                            else if (item.Source.MauXe.Contains("beige"))//Be
                            {
                                mauxe = "be";
                            }
                            else if (item.Source.MauXe.Contains("bordeaux"))//Đỏ booc-đô
                            {
                                mauxe = Lang.T("đỏ bordeaux");
                            }
                            else if (item.Source.MauXe.Contains("yellow"))//vang
                            {
                                mauxe = Lang.T("vàng");

                            }
                            else if (item.Source.MauXe.Contains("orange"))//cam
                            {
                                mauxe = "cam";

                            }
                            else if (item.Source.MauXe.Contains("purple") || item.Source.MauXe.Contains("violet"))//tim
                            {
                                mauxe = Lang.T("tím");

                            }
                            else if (item.Source.MauXe.Contains("pink"))//hong
                            {
                                mauxe = Lang.T("hồng");
                            }

                            lblChiTietMauXe.Visible = true;
                            lblChiTietMauXe.Text = mauxe == "" ? "—" : mauxe;
                        }
                        else
                        {
                        }


                        if (AppState.configs.localReport)
                        {
                            fileAnhBienSo = item.Source.PathImageBienSo;
                            fileAnhToanCanh = item.Source.PathImageToanCanh;
                            fileAnhPhuongTien = item.Source.PathImagePhuongTien;
                            fileAnhToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;

                            ImageService.LoadAnh(fileAnhBienSo, picBienSo);
                            ImageService.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                        }
                        else
                        {
                            fileAnhBienSo = ImageService.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            fileAnhPhuongTien = ImageService.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            fileAnhToanCanh = ImageService.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            fileAnhToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                            textBox1.Text = fileAnhToanCanhVeHinh;

                            ImageService.LoadAnh(fileAnhBienSo, picBienSo);
                            ImageService.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                        }


                        recodingPath = fileAnhToanCanh + ".mp4";

                        if (picAnh.Image != null)
                        {
                            System.Drawing.Image image = picAnh.Image;
                            using (Graphics g = Graphics.FromImage(image))
                            {
                                SolidBrush blueBrush = new SolidBrush(Color.Red);
                                Pen penRed = new Pen(Color.Red, 5);

                                System.Drawing.Rectangle recVePhuongTien = System.Drawing.Rectangle.Empty;
                                string recLoaiXe = item.Source.RecPhuongTien;
                                if (recLoaiXe.Length > 6 && recLoaiXe.Contains(";"))
                                {

                                }
                                else
                                {
                                    recLoaiXe = item.Source.RecBienSo;
                                }

                                // Create font and brush.
                                System.Drawing.Font drawFont = new System.Drawing.Font("Arial", 40);
                                SolidBrush drawBrush = new SolidBrush(Color.Red);

                                if (recLoaiXe.Length > 6 && recLoaiXe.Contains(";"))
                                {
                                    string[] recLoaiXe_split = recLoaiXe.Split(';');
                                    int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                                    int.TryParse(recLoaiXe_split[0], out rec_x);
                                    int.TryParse(recLoaiXe_split[1], out rec_y);
                                    int.TryParse(recLoaiXe_split[2], out rec_w);
                                    int.TryParse(recLoaiXe_split[3], out rec_h);
                                    recVePhuongTien = new System.Drawing.Rectangle(rec_x, rec_y, rec_w, rec_h);
                                    g.DrawRectangle(penRed, recVePhuongTien);

                                }
                            }
                        }
                        break;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong hienThongTin", ex);
            }
        }

        private void resetThongTin()
        {
            try
            {
                btnHienChonTracking.Enabled = false;
                dataGridView.Columns["ChonColumn"].Visible = btnTracking.Visible = false;

                lblChiTietMauBien.Text = "—";
                lblChiTietMauXe.Text = "—";
                lblChiTietLoaiXe.Text = "—";

                lblChiTietBS.Text = "—";
                lblCameraBS.Text = lblDoiTuongBS.Text = "—";
                lblGpsBS.Text = lblNoteBS.Text = "—";
                progressBar1.Value = 0;
                printTitle1 = "";
                printTitle2 = "";
                dateFrom = DateTime.Now;
                dateTo = DateTime.Now;
                commandDK = "";

                lblTotal.Text = T("Tổng số: 0 bản ghi", "Total: 0 records");
                dataGridView.Rows.Clear();
                progressBar1.Visible = picLoading.Visible = false;
                pager.Enabled = false;
                pagesCount = 1;

                UiHelper.SetImagePictureBox(picBienSo, null);
                UiHelper.SetImagePictureBox(picAnh, null);

                fileAnhBienSo = "";
                fileAnhToanCanh = "";
                fileAnhToanCanhVeHinh = "";
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong resetThongTin", ex);
            }
        }

        private void btnXuatExcell_Click(object sender, EventArgs e) { ExportList(ExportFormat.Excel); }


        private async Task ChayLoadTatCaThongTin()
        {
            // đọc toàn bộ kết quả hiện có trên ES theo lô 1000 bản ghi (trước đây: một lệnh Get cho mỗi dòng)
            var search = timKiemBienSo;
            var ketQua = new List<HienThiDTGrid_BS>();
            System.Action myaction = () =>
            {
                try
                {
                    if (search == null) return;
                    int i = -1;
                    foreach (IHit<BienSoLuuES> hit in search.ReadAll(1000).SelectMany(lo => lo))
                    {
                        i++;
                        HienThiDTGrid_BS dtr = new HienThiDTGrid_BS();
                        dtr.IdEvent = hit.Id;
                        dtr.TenTable = hit.Index;
                        ketQua.Add(dtr);
                        BienSoLuuES source = hit.Source;

                        string stt = (i + 1).ToString("n0");

                        DateTime eventDateTime = source.EventDateTime;
                        string ngay = eventDateTime.ToString("dd/MM/yyyy");
                        string gio = eventDateTime.ToString("HH:mm:ss");
                        string thoiGian = eventDateTime.ToString("dd/MM/yyyy HH:mm:ss");   // một cột Thời gian, y Processing


                        string plateNumber = source.PlateNumber;

                        string viTri = source.ViTri;

                        string maSoDiemGS = source.MaSoDiemGS.ToString();
                        string maSoHuongGS = source.MaSoHuongGS.ToString();
                        string camID = source.CamID.ToString();

                        string vehicleTypeByAI = source.VehicleTypeByAI;
                        if(vehicleTypeByAI == "motor")
                        {
                            vehicleTypeByAI = Lang.T("Xe máy");
                        }
                        else if (vehicleTypeByAI == "car")
                        {
                            vehicleTypeByAI = Lang.T("Ô tô con");
                        }
                        else if (vehicleTypeByAI == "truck")
                        {
                            vehicleTypeByAI = Lang.T("Ô tô tải");
                        }
                        else if (vehicleTypeByAI == "bus")
                        {
                            vehicleTypeByAI = Lang.T("Ô tô buýt");
                        }

                        int vehicleType = source.VehicleType;

                        string maubien = Lang.T("Biển trắng");
                        if (source.MauBien == 0)
                        {
                            maubien = Lang.T("Biển trắng");
                        }
                        else if (source.MauBien == 1)
                        {
                            maubien = Lang.T("Biển xanh");
                        }
                        else if (source.MauBien == 2)
                        {
                            maubien = Lang.T("Biển đỏ");
                        }
                        else if (source.MauBien == 3)
                        {
                            maubien = Lang.T("Biển vàng");
                        }

                        string mauXeTA = source.MauXe;
                        string tenmauxe = "";
                        if (mauXeTA == "black")//Đen
                        {
                            tenmauxe = Lang.T("Đen");
                        }
                        else if (mauXeTA == "white")//trang
                        {
                            tenmauxe = Lang.T("trắng");
                        }
                        else if (mauXeTA == "gray")//xam
                        {
                            tenmauxe = Lang.T("xám");
                        }
                        else if (mauXeTA == "blue")//Xanh nước biển
                        {
                            tenmauxe = Lang.T("xanh nước biển");
                        }
                        else if (mauXeTA == "red")//do
                        {
                            tenmauxe = Lang.T("đỏ");
                        }
                        else if (mauXeTA == "green")//Xanh lá cây
                        {
                            tenmauxe = Lang.T("xanh lá cây");
                        }
                        else if (mauXeTA == "cyan")//Xanh lam
                        {
                            tenmauxe = "xanh lam";
                        }
                        else if (mauXeTA == "brown")//Nau
                        {
                            tenmauxe = Lang.T("nâu");
                        }
                        else if (mauXeTA == "beige")//Be
                        {
                            tenmauxe = "be";
                        }
                        else if (mauXeTA == "bordeaux")//Đỏ booc-đô
                        {
                            tenmauxe = Lang.T("đỏ bordeaux");
                        }
                        else if (mauXeTA == "yellow")//vang
                        {
                            tenmauxe = Lang.T("vàng");

                        }
                        else if (mauXeTA == "orange")//cam
                        {
                            tenmauxe = "cam";

                        }
                        else if (mauXeTA == "purple" || mauXeTA == "violet")//tim
                        {
                            tenmauxe = Lang.T("tím");

                        }
                        else if (mauXeTA == "pink")//hong
                        {
                            tenmauxe = Lang.T("hồng");
                        }





                        string pathImageBienSo = source.PathImageBienSo;
                        string pathImagePhuongTien = source.PathImagePhuongTien;
                        string pathImageToanCanh = source.PathImageToanCanh;
                        string pathImageToanCanhVeHinh = source.PathImageToanCanhVeHinh;


                        if (!AppState.configs.localReport)
                        {
                            pathImageBienSo = ImageService.ConvertPathImageToNetworkLink(source.PathImageBienSo, source.IPMay);
                            pathImagePhuongTien = ImageService.ConvertPathImageToNetworkLink(source.PathImagePhuongTien, source.IPMay);
                            pathImageToanCanh = ImageService.ConvertPathImageToNetworkLink(source.PathImageToanCanh, source.IPMay);
                            pathImageToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(source.PathImageToanCanhVeHinh, source.IPMay);
                        }


                        string recBienSo = source.RecBienSo;
                        string recPhuongTien = source.RecPhuongTien;
                        string recGioiHan = source.RecGioiHan;

                        string isDungDinhDangBS = source.IsDungDinhDangBS.ToString();

                        string xacNhanXoa = source.XacNhanXoa.ToString();
                        string lyDoBoBienSo = source.LyDoBoBienSo;
                        string isDoiChieuThanhCong = source.IsDoiChieuThanhCong.ToString();

                        string idDoiTuong = source.IDDoiTuong.ToString();
                        string hoTenDoiTuong = source.HoTenDoiTuong;
                        string diaChiDoiTuong = source.DiaChiDoiTuong;
                        string ghiChuDoiTuong = source.GhiChuDoiTuong;
                        string canBoLienHe = source.CanBoLienHe;
                        string chucVu = source.ChucVu;
                        string donVi = source.DonVi;
                        string dienThoai = source.DienThoai;
                        string namSinhDoiTuong = source.NamSinhDoiTuong;
                        string bietDanhDoiTuong = source.BietDanhDoiTuong;
                        string vuViec = source.VuViec;


                        string ipMay = source.IPMay;
                        dtr.EventDateTime = eventDateTime;
                        dtr.CamID = source.CamID;
                        dtr.CameraName = TenCameraTheoCauHinh(source.CamID, viTri);
                        dtr.PlateNumber = plateNumber;
                        dtr.MauBienString = maubien;
                        dtr.VehicleTypeByAI = vehicleTypeByAI;
                        dtr.MauXe = tenmauxe;
                        dtr.ViTri = viTri;
                        dtr.HoTenDoiTuong = hoTenDoiTuong;
                        dtr.BietDanhDoiTuong = bietDanhDoiTuong;
                        dtr.VuViec = vuViec;
                        dtr.IPMay = ipMay;
                        dtr.PathImageBienSo = pathImageBienSo;
                        dtr.PathImagePhuongTien = pathImagePhuongTien;
                        dtr.MauBienCode = source.MauBien;
                        dtr.VehicleTypeRaw = source.VehicleTypeByAI;
                        dtr.VehicleColorRaw = source.MauXe;
                        dtr.PathImageToanCanhVeHinh = pathImageToanCanhVeHinh;
                        dtr.TrangThaiXuLy = source.TocDoXe;
                        dtr.GhiChuXuLy = EventReview.PlateNote(source.LyDoBoBienSo);
                    }                
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ChayLoadTatCaThongTin", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;
            hienThiDTGrids = ketQua;

            // Làm gì đó sau khi chạy Task ở đây
            Console.WriteLine("Async2: Làm gì đó sau khi task kết thúc");

            // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
        }

    private void timkiemWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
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

        private void cmiXacNhanXuLy_Click(object sender, EventArgs e)
        {
            var rows = dataGridView.SelectedRows.Cast<DataGridViewRow>().ToList();
            var targets = rows.Select(RowTarget).ToList();
            EventReviewActions.Handle(this, targets, (t, state) =>
            {
                var row = rows[targets.IndexOf(t)];
                FillReview(row, state.Status, state.Reviewer, state.Note ?? Convert.ToString(row.Cells["GhiChuXuLyColumn"].Value));
            });
        }

        // lưới biển số giữ tên index của tháng ở cột BangEventColumn
        static ReviewTarget RowTarget(DataGridViewRow row)
        {
            return ReviewTarget.Plate(row.Cells["IDEventColumn"].Value.ToString(), row.Cells["BangEventColumn"].Value.ToString());
        }

        static void FillReview(DataGridViewRow row, int status, string reviewer, string note)
        {
            row.Cells["TrangThaiColumn"].Value = Security.frmBCAnNinh.ReviewStatusName(status);
            row.Cells["GhiChuXuLyColumn"].Value = note;
            row.Cells["NguoiXuLyColumn"].Value = status == 1 || status == 2 ? reviewer : "";
        }

        private void cmiSuaBienSo_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = Lang.T("Biển số mới");
                frm.ThongTin = dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value.ToString();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string idEvent = dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString();
                    string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();

                    string plate = PlateReportRepository.NormalizePlate(frm.ThongTin);
                    bool validFormat = PlateFormat.IsValid(plate);

                    var response = AppState.configs.clientES.Update<BienSoLuuES, BienSoLuuES_PlateUpdate>(idEvent, d => d
                                                                .Index(bangEvent)
                                                                .Doc(new BienSoLuuES_PlateUpdate
                                                                {
                                                                    PlateNumber = plate,
                                                                    XacNhanXoa = false,
                                                                    IsDungDinhDangBS = validFormat
                                                                }));

                    if(response.Result == Result.Updated)
                    {
                        dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value = plate;
                        var hit = TimTrongTrang(bangEvent, idEvent);   // giữ trang đang hiển thị khớp với ES
                        if (hit != null) { hit.Source.PlateNumber = plate; hit.Source.XacNhanXoa = false; hit.Source.IsDungDinhDangBS = validFormat; }
                    }
                    
                    //ISearchResponse <BienSoLuuES> response = AppState.configs.clientES.Search<BienSoLuuES>(s => s
                    //    .Index(bangEvent) //or specify index via settings.DefaultIndex("mytweetindex");
                    //    .Size(1)
                    //    .Query(q => q
                    //        .Bool(b => b
                    //            .Must(mu => mu
                    //                .Match(m => m
                    //                    .Field(f => f.PlateNumber)
                    //                    .Query(bienso)
                    //                ), mu => mu
                    //                .Match(m => m
                    //                    .Field(f => f.VehicleImagePath)
                    //                    .Query(vehicleImagePath)
                    //                )
                    //            )





                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong cmiSuaBienSo_Click", ex);
            }
        }

        private void cmiXoaDuLieu_Click(object sender, EventArgs e)
        {
            if (!DangXemXoaTam) DoiTrangThaiXoaTam(true);
        }

        // Không hiện nút "Xóa thông tin": xóa tạm chỉ bằng phím tắt ẩn Ctrl+Delete (xem frmBCBienSo_FormKeyDown).
        // Đang xem danh sách xóa tạm thì chỉ có Khôi phục.
        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            cmiXoaDuLieu.Visible = false;
            cmiKhoiPhuc.Visible = DangXemXoaTam;
        }

        /// <summary>Xóa tạm (xoa = true) hoặc khôi phục các dòng đang chọn.</summary>
        private void DoiTrangThaiXoaTam(bool xoa)
        {
            try
            {
                if (!PermissionGuard.Demand("event_report.delete")) return;

                var rows = dataGridView.SelectedRows.Cast<DataGridViewRow>().ToList();
                if (rows.Count == 0) return;

                frmQuestion frm = new frmQuestion();
                frm.Message = xoa
                    ? string.Format(T("Xóa tạm {0} bản ghi đã chọn? Có thể khôi phục lại ở mục \"Xóa tạm\".", "Temporarily delete {0} selected record(s)? They can be restored from \"Temporarily deleted\"."), rows.Count)
                    : string.Format(T("Khôi phục {0} bản ghi đã chọn?", "Restore {0} selected record(s)?"), rows.Count);
                if (frm.ShowDialog() != DialogResult.OK) return;

                int done = 0;
                foreach (DataGridViewRow row in rows)
                {
                    string idEvent = row.Cells["IDEventColumn"].Value.ToString();
                    string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                    string bienso = row.Cells["PlateNumberColumn"].Value.ToString();
                    // Refresh: tìm lại ngay sau đó thấy đúng trạng thái mới
                    var response = xoa
                        ? AppState.configs.clientES.Update<BienSoLuuES, BienSoLuuES_update>(idEvent, d => d.Index(bangEvent)
                            .Doc(new BienSoLuuES_update { PlateNumber = bienso, XacNhanXoa = true })
                            .Refresh(Elasticsearch.Net.Refresh.True))
                        : AppState.configs.clientES.Update<BienSoLuuES, BienSoLuuES_PlateUpdate>(idEvent, d => d.Index(bangEvent)
                            .Doc(new BienSoLuuES_PlateUpdate { PlateNumber = bienso, XacNhanXoa = false, IsDungDinhDangBS = PlateFormat.IsValid(bienso) })
                            .Refresh(Elasticsearch.Net.Refresh.True));
                    if (response.IsValid)
                    {
                        dataGridView.Rows.Remove(row);
                        done++;
                    }
                    else
                        AppLog.Add(LogType.Error, LogModule.UI, "Không cập nhật được sự kiện biển số", data: new { idEvent, bangEvent, error = response.DebugInformation });
                }

                if (done > 0)
                    ActivityLog.Record("report", xoa ? "event.delete" : "event.restore",
                        (xoa ? "Xóa tạm " : "Khôi phục ") + done + " sự kiện biển số", permission: "event_report.delete");
                if (done < rows.Count)
                    MessageBox.Show(string.Format(T("Không lưu được {0}/{1} bản ghi.", "Could not save {0}/{1} record(s)."), rows.Count - done, rows.Count),
                        StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridView1_CellClick(null, null);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi xóa tạm / khôi phục sự kiện biển số", ex);
                MessageBox.Show(UserError.Text(ex));
            }
        }


        DateTime lastThayDoiBienSo = DateTime.Now.AddMinutes(-10);
        private void txtBienSo_TextChanged(object sender, EventArgs e)
        {
            lastThayDoiBienSo = DateTime.Now;
        }

        private void lblChiTietBS_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(lblChiTietBS.Text);
        }

        // nút và menu "Khôi phục"
        private void btnLayLaiDuLieu_Click(object sender, EventArgs e)
        {
            if (DangXemXoaTam) DoiTrangThaiXoaTam(false);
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

        private void btnRegPlate_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dataGridView.CurrentRow;
            if (row == null) return;
            Records.Details.ThongTinBienSo.RegisterPlate(Convert.ToString(row.Cells["PlateNumberColumn"].Value), lblChiTietLoaiXe.Text, lblChiTietMauXe.Text);
        }

        void OpenDetail()
        {
            DataGridViewRow row = dataGridView.CurrentRow;
            if (row == null) return;
            try
            {
                var hit = TimTrongTrang(Convert.ToString(row.Cells["BangEventColumn"].Value), Convert.ToString(row.Cells["IDEventColumn"].Value));
                if (hit == null) return;
                using (var frm = new Records.Details.ThongTinBienSo())
                {
                    frm.ObjectBS = ToResult(hit.Source, hit.Id);
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong OpenDetail", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        internal static STM_KhaiThac_AnNinh.Models.AI.KetQuaObjectAI ToResult(BienSoLuuES s, string id)
        {
            Func<string, string> link = path => AppState.configs.localReport ? path : ImageService.ConvertPathImageToNetworkLink(path, s.IPMay);
            var bs = new STM_KhaiThac_AnNinh.Models.AI.KetQuaObjectAI
            {
                IndexCam = s.CamID, TenCam = s.ViTri, KinhDo = s.KinhDo.ToString(), ViDo = s.ViDo.ToString(),
                idElasticBienSo = id, BienSo = s.PlateNumber, EventDateTime = s.EventDateTime, MaSoDiemGS = s.MaSoDiemGS,
                IsDoiChieuOK = s.IsDoiChieuThanhCong, IsDungDinhDangBS = s.IsDungDinhDangBS,
                TenDoiTuong = string.IsNullOrEmpty(s.HoTenDoiTuong) ? s.PlateNumber : s.HoTenDoiTuong,
                FileAnhTrungKhop = "", IdDoiTuong = s.IDDoiTuong, FileAnh = "",
                PathImageAIObj = link(s.PathImageBienSo), PathImagePhuongTien = link(s.PathImagePhuongTien),
                PathImageToanCanh = link(s.PathImageToanCanh), PathImageToanCanhVeHinh = link(s.PathImageToanCanhVeHinh),
                MauBien = s.MauBien, MauXe = s.MauXe, LoaiXe = s.VehicleType, LoaiXeByAI = s.VehicleTypeByAI,
                DonViTruyTim = s.DonVi, GhiChuBienSoDen = s.GhiChuDoiTuong
            };
            string[] rec = (s.RecPhuongTien ?? "").Split(';');
            int x, y, w, h;
            if (rec.Length >= 4 && int.TryParse(rec[0], out x) && int.TryParse(rec[1], out y) && int.TryParse(rec[2], out w) && int.TryParse(rec[3], out h))
                bs.RecPhuongTien = new Rectangle(x, y, w, h);
            return bs;
        }

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            ImageViewerForm.Show(this, btnBatZoom.Text, picAnh.Image);
        }


        #region CopyVideo
        string recodingPath = "";
        int numberCut = 0;
        private async void btnVmsVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            await VideoPlayback.XemVideoSuKien(MaSoDiemGS_current, TenCam_current, EventDateTime_current, cameraId_current);
        }
        #endregion

        #region Tracking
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
                    double kinhDoDouble_last = 0;
                    double viDoDouble_last = 0;
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        bool isChonIn = Convert.ToBoolean(dataGridView.Rows[i].Cells["ChonColumn"].Value.ToString());
                        if (isChonIn)
                        {
                            DoiTuongChonTracking doiTuongChonTracking = new DoiTuongChonTracking();
                            doiTuongChonTracking.loaiBaoCao = 1;

                            string thoiGianString = dataGridView.Rows[i].Cells["TimeColumn"].Value.ToString();
                            doiTuongChonTracking.ngaygio = DateTime.ParseExact(thoiGianString, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                     
                            doiTuongChonTracking.tenbang = dataGridView.Rows[i].Cells["BangEventColumn"].Value.ToString();
                            doiTuongChonTracking.idElasticBienSo = dataGridView.Rows[i].Cells["IDEventColumn"].Value.ToString();
                            doiTuongChonTracking.bienSo = dataGridView.Rows[i].Cells["PlateNumberColumn"].Value.ToString();
                            doiTuongChonTracking.vitri = dataGridView.Rows[i].Cells["CameraColumn"].Value.ToString();
                            doiTuongChonTracking.vehicleimagepath = dataGridView.Rows[i].Cells["PathImageToanCanhColumn"].Value.ToString();
                            double kinhDoDouble = 0;
                            double.TryParse(dataGridView.Rows[i].Cells["KinhDoColumn"].Value.ToString(), out kinhDoDouble);                            
                            doiTuongChonTracking.kinhdo = kinhDoDouble;
                            double viDoDouble = 0;
                            double.TryParse(dataGridView.Rows[i].Cells["ViDoColumn"].Value.ToString(), out viDoDouble);
                            doiTuongChonTracking.vido = viDoDouble;
                            if(kinhDoDouble == kinhDoDouble_last && viDoDouble == viDoDouble_last)
                            {
                                doiTuongChonTracking.kinhdo = kinhDoDouble + 0.000005;
                                doiTuongChonTracking.vido = viDoDouble + 0.0000005;
                            }    
                            else
                            {
                                kinhDoDouble_last = doiTuongChonTracking.kinhdo;
                                viDoDouble_last = doiTuongChonTracking.vido;
                            }    
                            doiTuongChonTrackings.Add(doiTuongChonTracking);

                        }
                    }

                    if (doiTuongChonTrackings.Count > 0)
                    {
                        //xắp xếp lại theo ngày giờ
                        doiTuongChonTrackings = doiTuongChonTrackings.OrderBy(o => (o.ngaygio)).ToList();

                        frmBaoCaoVuViecTracking2 frm = new frmBaoCaoVuViecTracking2();
                        frm.isCoBienSo = true;
                        frm.ListDoiTuongChonTrackings = doiTuongChonTrackings;
                        frm.ShowDialog();
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Chưa chọn đối tượng tracking" : "You need to choose an object to track";
                        frm.ShowDialog();
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa chọn đối tượng tracking" : "You need to choose an object to track";
                    frm.ShowDialog();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }
        #endregion

        #region Copy Ảnh

        private void picBienSo_Click(object sender, EventArgs e)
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong picBienSo_Click", ex);
            }
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                if (picAnh.Image != null && fileAnhToanCanhVeHinh!="")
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

                        Bitmap currentPicAnh = ImageService.DownloadImage(fileAnhToanCanh,"","");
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

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    string vehicleImagePath = dataGridView.Rows[i].Cells["PathImageToanCanhColumn"].Value.ToString();
                    string fileAnhGoc = vehicleImagePath;
                    int indexBBAI = vehicleImagePath.IndexOf("BBAI");
                    if (indexBBAI > -1)
                    {
                        fileAnhGoc = fileAnhGoc.Substring(0, indexBBAI) + "BBAI.jpg";
                    }

                    string fileAnh = fileAnhGoc;
                    string tenFile = Path.GetFileName(fileAnh);
                    string output = "C:\\anhCopy\\BienSo\\" + tenFile;
                    Bitmap bmp = ImageService.taiAnh(fileAnh, Configuration.ipMayXuLyBienSo);
                    if (bmp != null && !File.Exists(output))
                    {
                        ImageService.SaveImage(bmp, output);
                    }
                }
                MessageBox.Show("daxong");
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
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

        private class Tweet
        {
            public int Id { get; set; }
            public string User { get; set; }
            public DateTime PostDate { get; set; }
            public string Message { get; set; }
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;


            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Control | Keys.Delete:
                        // phím tắt ẩn: xóa tạm dòng đang chọn (chỉ khi đang đứng trên danh sách)
                        if (!dataGridView.ContainsFocus) break;
                        cmiXoaDuLieu_Click(null, null);
                        return true;
                    case Keys.F5:
                        btnFind_Click(null, null);   // y Processing: F5 chạy lại tìm kiếm
                        return true;
                    case Keys.Enter:
                        break;   // Processing không tự tìm kiếm khi bấm Enter; chỉ F5 mới chạy lại
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmBCBienSo_FormClosing(object sender, FormClosingEventArgs e)
        {
            timkiemWorker.CancelAsync();
        }




        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPDF_Click(object sender, EventArgs e) { ExportList(ExportFormat.Pdf); }

        private void miExportCsv_Click(object sender, EventArgs e) { ExportList(ExportFormat.Csv); }

        async void ExportList(ExportFormat format)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            try
            {
                btnExport.Enabled = false;
                frmCheckbox columns = new frmCheckbox();   // người dùng chọn cột cần xuất
                if (tongsoBanGhi > 0 && columns.ShowDialog() != DialogResult.OK) return;

                if (tongsoBanGhi > 0)
                {
                    UiHelper.SetControlPropertyValue(picLoading, "Visible", true);
                    await ChayLoadTatCaThongTin();
                    UiHelper.SetControlPropertyValue(picLoading, "Visible", false);
                }
                await ReportExport.SaveEventList(this, format, ReportTemplate.FileName(false, "BienSo"), tongsoBanGhi,
                    limit => BuildExportTable(columns, limit));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ExportList", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
            finally
            {
                UiHelper.SetControlPropertyValue(picLoading, "Visible", false);
                btnExport.Enabled = true;
            }
        }

        ReportTable BuildExportTable(frmCheckbox chon, int? limit)
        {
            // Xuất đúng các cột hiển thị trên lưới: Thời gian, Camera, Biển số, Loại xe, Màu biển, Màu xe, Ghi chú, Trạng thái
            var fields = new List<ReportField>
            {
                ReportField.Time, ReportField.Camera, ReportField.Plate, ReportField.VehicleType,
                ReportField.PlateColor, ReportField.VehicleColor, ReportField.Note, ReportField.Status
            };

            var rows = hienThiDTGrids.Take(limit ?? int.MaxValue).Select(r => new ReportRow
            {
                [ReportField.Time] = r.EventDateTime, [ReportField.Camera] = string.IsNullOrWhiteSpace(r.CameraName) ? r.ViTri : r.CameraName, [ReportField.Plate] = r.PlateNumber,
                [ReportField.VehicleType] = PlateCodes.VehicleTypeName(r.VehicleTypeRaw), [ReportField.PlateColor] = PlateCodes.PlateColorName(r.MauBienCode),
                [ReportField.VehicleColor] = PlateCodes.VehicleColorName(r.VehicleColorRaw),
                [ReportField.Note] = r.GhiChuXuLy, [ReportField.Status] = Security.frmBCAnNinh.ReviewStatusName(r.TrangThaiXuLy),
            });
            string type = ReportText.T("Biển số", "License plate");
            return ReportTemplate.Build(ReportTemplate.Title(false, type), type,
                ReportTemplate.Conditions(dateFrom, dateTo, type, cameraFilter), fields, rows);
        }

        private void cbxCamera_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    
}
