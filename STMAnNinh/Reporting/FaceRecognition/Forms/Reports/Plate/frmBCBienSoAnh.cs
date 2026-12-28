using Microsoft.Win32;
using Nest;
using System;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using System.IO;
using STM_KhaiThac_AnNinh.Core.Reports;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;

using STM_Shared.Reports;

using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Plate
{
    public partial class frmBCBienSoAnh : Form
    {
        string cameraFilter = "";   // tên camera của lần tìm, in ở đầu file xuất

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
        // khoảng thời gian đang tìm kiếm
        DateTime rangeFrom = DateTime.Now, rangeTo = DateTime.Now;
        EventTileMenu tileMenu;   // chuột phải trên ảnh: Xử lý, Ghi chú
        public frmBCBienSoAnh()
        {
            InitializeComponent();
            // 0 tất cả, 1 cảnh báo, 2 không cảnh báo (đã xóa tạm chọn ở ô "Xóa tạm")
            cbxHienThi_BS.Items.AddRange(new object[] {
                ReportText.T("Tất cả biển số", "All plates"), ReportText.T("Cảnh báo", "Alerts"),
                ReportText.T("Không cảnh báo", "No alert") });
            FillPlateFormats();
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.FitHeight(panelFilter, flowFilter);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);
            Lang.Apply(this);
            tileMenu = new EventTileMenu(this, menuReview, cmiXacNhanXuLy, cmiGhiChu, message => pager.Status = message);
            tileMenu.EnableTempDelete(flpDoiChieu, cmiKhoiPhuc, "sự kiện biển số", () => xacNhanXoa == "true",
                (tile, target, delete) => EventReview.SetDeleted(target, delete, ((panelBienSo)tile).ObjectBS.BienSo), TaiLaiSauKhiXoa);
            if (ReportText.En) chkXoaTam.Text = "Temporarily deleted";
            if (ReportText.En) btnExport.Text = "Export file";
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu nếu không có quyền
            lblPlateFormat.Text = ReportText.T("Định dạng biển", "Plate format");
            Text = ReportText.T("Báo cáo ảnh biển số", "License plate photo report");
            lblTieuDe.Text = ReportText.T("Danh sách ảnh biển số", "License plate photos");


        }

        public bool isTimDuLieuXuLyVideo = false;
        public bool isDayManHinh = false;


        private void frmEventList_Load(object sender, EventArgs e)
        {






            cbxCamera.Items.Clear();
            cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
            foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                cbxCamera.Items.Add(cam);
            if (isTimDuLieuXuLyVideo)
            {
                btnRunReport_Click(null, null);
            }


            cbxCamera.SelectedIndex = 0;
            cbxLoaiXe.SelectedIndex = 0;
            cbxMauBien.SelectedIndex = 0;
            cbxMauXe.SelectedIndex = 0;
            cbxHienThi_BS.SelectedIndex = 0;


            cbxSapXep.SelectedIndex = 0;

        }

        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {

            lblTieuDe.Text = StaticPool.language != "en-US" ? "Danh sách biển số" : "List License plate";
            cbxCamera.Items.Clear();
            cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
            foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                cbxCamera.Items.Add(cam);
            cbxCamera.SelectedIndex = 0;
        }


        DateTime dateFrom_timkiem = DateTime.Now;
        DateTime dateTo_timkiem = DateTime.Now;
        DateTime dateFrom_BS = DateTime.Now;
        DateTime dateTo_BS = DateTime.Now;
        int chonLoaiXe = 0;
        string biensotimkiem = "";
        string biensotimkiem_CoKyTuChu = "";//tìm bằng willcard khi gõ đẩy đủ biển số không hiện kết quả, chuyển sang search bằng match_phrase_prefix
        string xacNhanXoa = "false";
        string chonIsDoiChieuThanhCong_BS = "";
        string chonIsDungDinhDang_BS = "";
        string chonLoaiXeTimKiem = "";
        string chonLoaiXeOto = ""; //car/truck/bus/motor
        int[] chonLoaiXeTimKiem_term = new int[] { };
        string chonMauBienTimKiem = "";
        string chonMauXeTimKiem = "";
        string[] chonMauXeTimKiem_term = new string[] { };
        string tencamtimkiem = "";
        int indexChonSapXep = 0;



        List<KetQuaObjectAI> dsChiTietBienSo = new List<KetQuaObjectAI>();
        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();

        private void btnRunReport_Click(object sender, EventArgs e)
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
                
                chonLoaiXeTimKiem = "";
                chonLoaiXeOto = "";
                chonMauBienTimKiem = "";
                chonLoaiXeTimKiem_term = new int[] { };

                xacNhanXoa = "false";

                dsChiTietBienSo.Clear();
                flpDoiChieu.Controls.ClearAndDispose();

                listDateTimeTimKiems.Clear();
                indexChonSapXep = cbxSapXep.SelectedIndex;
                phienTimKiem++;

                dateFrom_BS = rangeFrom;
                dateTo_BS = rangeTo;

                #region Chọn camera
                cameraFilter = cbxCamera.SelectedIndex > 0 ? cbxCamera.Text : "";
                if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                    tencamtimkiem = cbxCamera.Text;
                else
                    tencamtimkiem = "";
                #endregion

                #region Chọn Hiển thị 
                switch (cbxHienThi_BS.SelectedIndex)
                {
                    case 0:
                        chonIsDoiChieuThanhCong_BS = "";
                        break;
                    case 1:
                        chonIsDoiChieuThanhCong_BS = "true";
                        break;
                    case 2:
                        chonIsDoiChieuThanhCong_BS = "false";
                        break;
                }
                xacNhanXoa = chkXoaTam.Checked ? "true" : "false";
                chonIsDungDinhDang_BS = PlateFormatQuery;


                #endregion

                #region Chọn Biển số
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
                #endregion

                #region Chọn loại xe
                chonLoaiXe = cbxLoaiXe.SelectedIndex;

                //Tất cả
                //Xe máy
                //Ô tô
                //Xe con
                //Xe khách
                //Xe tải
                if (chonLoaiXe == 0)
                {
                    chonLoaiXeTimKiem = "";
                    chonLoaiXeOto = "";
                    chonLoaiXeTimKiem_term = new int[] { };
                }
                else if (chonLoaiXe == 1)//xe may
                {
                    chonLoaiXeTimKiem = "";
                    chonLoaiXeOto = "";
                    chonLoaiXeTimKiem_term = new int[] { -1, 0, 1 };
                }
                else if (chonLoaiXe == 2)//oto
                {
                    chonLoaiXeTimKiem = "2";
                    chonLoaiXeOto = "";
                    chonLoaiXeTimKiem_term = new int[] { };

                    chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
                }
                else if (chonLoaiXe == 3)//oto con
                {
                    chonLoaiXeTimKiem = "2";
                    chonLoaiXeOto = "car";
                    chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
                    chonLoaiXeTimKiem_term = new int[] { };
                }
                else if (chonLoaiXe == 4)//oto khach
                {
                    chonLoaiXeTimKiem = "2";
                    chonLoaiXeOto = "bus";
                    chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
                    chonLoaiXeTimKiem_term = new int[] { };
                }
                else if (chonLoaiXe == 5)//oto tai
                {
                    chonLoaiXeTimKiem = "2";
                    chonLoaiXeOto = "truck";
                    chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
                    chonLoaiXeTimKiem_term = new int[] { };
                }
                #endregion

                #region Chọn mầu xe
                if (cbxMauBien.SelectedIndex == 0)
                {
                    chonMauBienTimKiem = "";
                }
                else
                {
                    chonMauBienTimKiem = (cbxMauBien.SelectedIndex - 1).ToString();
                }

                //Tất cả
                //Đen
                //Trắng
                //Xám
                //Xanh nước biển
                //Đỏ
                //Xanh lá cây
                //Xanh lam
                //Nâu
                //Be
                //Đỏ booc-đô
                //Vàng
                //Cam
                //Tím
                //Hồng

                //mau xe cam HIK
                //Color: 0- other color, 1- white, 2- silver, 3- gray, 4- black, 5- red, 6- deep blue, 7- blue, 8- yellow, 9- green, 10- brown, 11- pink, 12- purple, 13- dark gray, 14- cyan, 0xff- unrecognized color 
                //mau xe luu string (white, silver, gray...)
                int chonMauXe = cbxMauXe.SelectedIndex;

                if (chonMauXe == 0)//tat ca
                {
                    chonMauXeTimKiem = "";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 1)//Đen
                {
                    chonMauXeTimKiem = "black";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 2)//trang
                {
                    chonMauXeTimKiem = "white";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 3)//xam
                {
                    chonMauXeTimKiem = "gray";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 4)//Xanh nước biển
                {
                    chonMauXeTimKiem = "blue";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 5)//do
                {
                    chonMauXeTimKiem = "red";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 6)//Xanh lá cây
                {
                    chonMauXeTimKiem = "green";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 7)//Xanh lam
                {
                    chonMauXeTimKiem = "cyan";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 8)//Nau
                {
                    chonMauXeTimKiem = "brown";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 9)//Be
                {
                    chonMauXeTimKiem = "beige";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 10)//Đỏ booc-đô
                {
                    chonMauXeTimKiem = "bordeaux";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 11)//vang
                {
                    chonMauXeTimKiem = "yellow";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 12)//cam
                {
                    chonMauXeTimKiem = "orange";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 13)//tim
                {
                    chonMauXeTimKiem_term = new string[] { "purple", "violet" };
                }
                else if (chonMauXe == 14)//hong
                {
                    chonMauXeTimKiem = "pink";
                    chonMauXeTimKiem_term = new string[] { };
                }
                #endregion



                dateFrom_timkiem = rangeFrom;
                dateTo_timkiem = rangeTo;

                #region Tinh toan so thang giua dieu kien tim kiem

                int soThangTimKiem = 0;
                bool isContinue = false;

                if (dateFrom_timkiem > dateTo_timkiem)
                {
                    isContinue = false;
                }
                else
                {
                    isContinue = true;
                    DateTime dateFrom1 = new DateTime(dateFrom_timkiem.Year, dateFrom_timkiem.Month, 1, 0, 0, 0);
                    DateTime dateTo1 = new DateTime(dateTo_timkiem.Year, dateTo_timkiem.Month, 1, 23, 59, 59);
                    while (dateTo1 > dateFrom1)
                    {
                        dateFrom1 = dateFrom1.AddMonths(1);
                        if (dateTo1 > dateFrom1)
                            soThangTimKiem++;
                    }
                }

                if (soThangTimKiem == 0)
                {
                    //tim trong cung 1 thang
                    ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                    timkiem.dateTimeFrom = dateFrom_timkiem;
                    timkiem.dateTimeTo = dateTo_timkiem;
                    listDateTimeTimKiems.Add(timkiem);
                }
                else if (soThangTimKiem == 1)
                {
                    //tim trong 2 thang
                    ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                    timkiem.dateTimeFrom = dateFrom_timkiem;
                    //ngay dau cua thang sau
                    DateTime ngayDauThangSau = new DateTime(dateFrom_timkiem.AddMonths(1).Year, dateFrom_timkiem.AddMonths(1).Month, 1, 23, 59, 59);
                    timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1);
                    listDateTimeTimKiems.Add(timkiem);

                    ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                    timkiem1.dateTimeTo = dateTo_timkiem;
                    //ngay dau thang
                    timkiem1.dateTimeFrom = new DateTime(dateTo_timkiem.Year, dateTo_timkiem.Month, 1, 0, 0, 0);
                    listDateTimeTimKiems.Add(timkiem1);
                }
                else if (soThangTimKiem > 1)
                {
                    //tim trong thang đầu
                    ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                    timkiem.dateTimeFrom = dateFrom_timkiem;
                    //ngay dau cua thang sau
                    DateTime ngayDauThangSau = new DateTime(dateFrom_timkiem.AddMonths(1).Year, dateFrom_timkiem.AddMonths(1).Month, 1, 23, 59, 59);
                    timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1);
                    listDateTimeTimKiems.Add(timkiem);

                    //các tháng tiếp theo
                    for (int i = 1; i < soThangTimKiem; i++)
                    {
                        ListDateTimeTimKiem timkiemNew = new ListDateTimeTimKiem();
                        timkiemNew.dateTimeFrom = new DateTime(dateFrom_timkiem.AddMonths(i).Year, dateFrom_timkiem.AddMonths(i).Month, 1, 0, 0, 0);
                        //ngay dau cua thang sau
                        DateTime ngayDauThangSauNew = new DateTime(timkiemNew.dateTimeFrom.AddMonths(1).Year, timkiemNew.dateTimeFrom.AddMonths(1).Month, 1, 23, 59, 59);
                        timkiemNew.dateTimeTo = ngayDauThangSauNew.AddDays(-1);
                        listDateTimeTimKiems.Add(timkiemNew);
                    }
                    //add them thang cuoi cung
                    ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                    timkiem1.dateTimeTo = dateTo_timkiem;
                    timkiem1.dateTimeFrom = new DateTime(dateTo_timkiem.Year, dateTo_timkiem.Month, 1, 0, 0, 0);
                    listDateTimeTimKiems.Add(timkiem1);
                }
                #endregion

                if (isContinue)
                {
                    currentPage = 1;
                    rebindGridForPageChange();
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnRunReport_Click", ex);
            }
        }

        /// <summary>Xe lặp lại (tự xóa) không được đánh dấu đúng định dạng, nên xem biển xóa tạm thì mặc định lấy mọi định dạng.</summary>
        private void chkXoaTam_CheckedChanged(object sender, EventArgs e)
        {
            cbxPlateFormat.SelectedIndex = Array.IndexOf(PlateCodes.PlateFormatChoices, chkXoaTam.Checked ? (bool?)null : true);
            btnRunReport_Click(null, null);
        }

        // vừa xóa tạm / khôi phục một ảnh: bớt một bản ghi, trang cuối có thể không còn
        private void TaiLaiSauKhiXoa()
        {
            if (currentPage > 1 && tongAnh - 1 <= (currentPage - 1) * pageRows) currentPage--;
            rebindGridForPageChange();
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

        /// <summary>Câu truy vấn theo điều kiện đang chọn trong khoảng [tu, den] (chụp giá trị lúc gọi).</summary>
        private Func<QueryContainerDescriptor<BienSoLuuES>, QueryContainer> TaoTruyVan(DateTime tu, DateTime den)
        {
            string bs = biensotimkiem, bsChu = biensotimkiem_CoKyTuChu, loaiXe = chonLoaiXeTimKiem, loaiOto = chonLoaiXeOto;
            int[] loaiXeTerm = chonLoaiXeTimKiem_term;
            string mauBien = chonMauBienTimKiem, mauXe = chonMauXeTimKiem, xoa = xacNhanXoa;
            string[] mauXeTerm = chonMauXeTimKiem_term;
            string doiChieu = chonIsDoiChieuThanhCong_BS, dungDinhDang = chonIsDungDinhDang_BS, cam = tencamtimkiem;

            return q => q.Bool(b => b.Must(
                mu => mu.Wildcard(c => c.Field(p => p.PlateNumber).Value(bs)),
                mu => mu.MatchPhrasePrefix(m => m.Field(f => f.PlateNumber).Query(bsChu)),
                mu => mu.Match(m => m.Field(f => f.VehicleType).Query(loaiXe)),
                mu => mu.Terms(m => m.Field(f => f.VehicleType).Terms(loaiXeTerm)),
                mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(loaiOto)),
                mu => mu.Match(m => m.Field(f => f.MauBien).Query(mauBien)),
                mu => mu.Match(m => m.Field(f => f.MauXe).Query(mauXe)),
                mu => mu.Terms(m => m.Field(f => f.MauXe).Terms(mauXeTerm)),
                mu => mu.Match(m => m.Field(f => f.XacNhanXoa).Query(xoa)),
                mu => mu.Match(m => m.Field(f => f.IsDoiChieuThanhCong).Query(doiChieu)),
                mu => mu.Match(m => m.Field(f => f.IsDungDinhDangBS).Query(dungDinhDang)),
                mu => mu.Match(m => m.Field(f => f.ViTri).Query(cam).Operator(Operator.And)),
                mu => mu.DateRange(r => r.Field(f => f.EventDateTime).GreaterThanOrEquals(tu).LessThanOrEquals(den).TimeZone("+07:00"))
            ));
        }

        #region Phân trnag hiển thị ảnh
        private int tongsoViPham = 0;
        private int tongAnh = 0;
        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 30;

        // Ảnh biển số của ngày đang chọn: lấy trang từ ES ở luồng nền (theo dữ liệu hiện tại), không chặn giao diện.
        PlateEventSearch anhTheoNgay;       // lần tìm của ngày đang chọn, dùng lại khi lật trang
        string khoaAnhTheoNgay = "";
        int phienTimKiem = 0;               // tăng mỗi lần bấm Tìm: bỏ lần tìm ảnh của điều kiện cũ
        int phienTaiAnh = 0;                // tăng mỗi lần tải trang ảnh: chỉ hiển thị lần tải mới nhất

        private async void rebindGridForPageChange()
        {
            try
            {
                int phien = ++phienTaiAnh;
                DateTime dtFrom = dateFrom_timkiem, dtTo = dateTo_timkiem;

                // số ảnh mỗi trang theo Tùy chọn, dùng chung cho vị trí bắt đầu và số trang;
                // tối đa 10.000 vì Elasticsearch không lấy quá số đó một lần (index.max_result_window)
                int cauHinh = AppState.configs.soKhuonMatPhanTrang;
                pageRows = cauHinh > 0 ? Math.Min(cauHinh, 10000) : 30;
                int size = pageRows;
                int offset = (currentPage - 1) * size;
                bool giamDan = indexChonSapXep == 0;
                string khoa = phienTimKiem + "|" + dtFrom.ToString("o") + "|" + dtTo.ToString("o") + "|" + giamDan;
                var truyVan = TaoTruyVan(dtFrom, dtTo);
                var search = khoa == khoaAnhTheoNgay ? anhTheoNgay : null;

                picLoadingAnh.Visible = true;
                List<IHit<BienSoLuuES>> hits = await Task.Run(() =>
                {
                    if (search == null)
                        search = new PlateEventSearch(AppState.configs.clientES, dtFrom, dtTo, truyVan, giamDan);
                    return search.GetPage(offset, size);
                });
                if (phien != phienTaiAnh || IsDisposed) return;   // đã chọn ngày/trang khác trong lúc tải
                anhTheoNgay = search;
                khoaAnhTheoNgay = khoa;
                picLoadingAnh.Visible = false;

                // số trang theo tổng hiện tại trên ES
                tongAnh = (int)Math.Min(search.Total, int.MaxValue);
                pagesCount = Math.Max(1, (int)Math.Ceiling(search.Total * 1.0 / pageRows));

                flpDoiChieu.SuspendLayout();
                flpDoiChieu.Controls.ClearAndDispose();
                flpDoiChieu.WrapContents = true;
                flpDoiChieu.AutoScroll = true;

                foreach (IHit<BienSoLuuES> item in hits)
                {

                        //add doi tuong cuoi
                        KetQuaObjectAI chiTietBienSo = new KetQuaObjectAI();

                        chiTietBienSo.IndexCam = item.Source.CamID;
                        chiTietBienSo.TenCam = TenCameraTheoCauHinh(item.Source.CamID, item.Source.ViTri);
                        chiTietBienSo.KinhDo = item.Source.KinhDo.ToString();
                        chiTietBienSo.ViDo = item.Source.ViDo.ToString();

                        chiTietBienSo.idElasticBienSo = item.Id;

                        chiTietBienSo.BienSo = item.Source.PlateNumber;
                        chiTietBienSo.EventDateTime = item.Source.EventDateTime;
                        chiTietBienSo.MaSoDiemGS = item.Source.MaSoDiemGS;

                        chiTietBienSo.IsDoiChieuOK = item.Source.IsDoiChieuThanhCong;
                        chiTietBienSo.IsDungDinhDangBS = item.Source.IsDungDinhDangBS;
                        chiTietBienSo.TenDoiTuong = item.Source.PlateNumber;
                        if (item.Source.HoTenDoiTuong != "")
                        {
                            chiTietBienSo.TenDoiTuong = item.Source.HoTenDoiTuong;
                        }

                        chiTietBienSo.FileAnhTrungKhop = "";
                        chiTietBienSo.IdDoiTuong = item.Source.IDDoiTuong;
                        chiTietBienSo.FileAnh = "";
                        if (AppState.configs.localReport)
                        {
                            chiTietBienSo.PathImageAIObj = item.Source.PathImageBienSo;
                            chiTietBienSo.PathImagePhuongTien = item.Source.PathImagePhuongTien;
                            chiTietBienSo.PathImageToanCanh = item.Source.PathImageToanCanh;
                            chiTietBienSo.PathImageToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;
                        }
                        else
                        {
                            chiTietBienSo.PathImageAIObj = ImageService.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            chiTietBienSo.PathImagePhuongTien = ImageService.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanh = ImageService.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                        }

                        


                        chiTietBienSo.MauBien = item.Source.MauBien;
                        chiTietBienSo.MauXe = item.Source.MauXe;
                        chiTietBienSo.LoaiXe = item.Source.VehicleType;
                        chiTietBienSo.LoaiXeByAI = item.Source.VehicleTypeByAI;

                        chiTietBienSo.IsMoCua = false;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
                        chiTietBienSo.DonViTruyTim = item.Source.DonVi;
                        chiTietBienSo.GhiChuBienSoDen = item.Source.GhiChuDoiTuong;

                        if (item.Source.RecPhuongTien.Length > 6 && item.Source.RecPhuongTien.Contains(";"))
                        {
                            string[] recLoaiXe_split = item.Source.RecPhuongTien.Split(';');
                            int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                            int.TryParse(recLoaiXe_split[0], out rec_x);
                            int.TryParse(recLoaiXe_split[1], out rec_y);
                            int.TryParse(recLoaiXe_split[2], out rec_w);
                            int.TryParse(recLoaiXe_split[3], out rec_h);
                            chiTietBienSo.RecPhuongTien = new Rectangle(rec_x, rec_y, rec_w, rec_h);

                        }

                        panelBienSo ucBienSoLienTuc = new panelBienSo();
                        ucBienSoLienTuc.ObjectBS = chiTietBienSo;
                        
                        flpDoiChieu.Controls.Add(ucBienSoLienTuc);
                        tileMenu.Attach(ucBienSoLienTuc, ReviewTarget.Plate(item.Id, item.Index));

                    }
                flpDoiChieu.ResumeLayout();
                refreshPagination();
            }
            catch (Exception ex)
            {
                picLoadingAnh.Visible = false;
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong rebindGridForPageChange", ex);
                MessageBox.Show(Lang.T("Không tải được ảnh biển số từ Elasticsearch: ") + UserError.Text(ex));
            }
        }

        private void pager_PageRequested(object sender, int page)
        {
            try
            {
                currentPage = Math.Max(1, Math.Min(page, pagesCount));
                rebindGridForPageChange();
                refreshPagination();
            }
            catch (Exception)
            { }
        }

        private void refreshPagination()
        {
            pager.PageSize = pageRows;
            pager.Set(tongAnh, currentPage);
            pager.Status = ReportText.T("Tìm thấy ", "Found ") + tongAnh.ToString("#,##0") + ReportText.T(" ảnh biển số", " plate images");
        }

        #endregion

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

        private void btnSave_Click(object sender, EventArgs e)
        {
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
                        btnRunReport_Click(null, null);
                        break;
                    case Keys.Control | Keys.Delete:
                        if (tileMenu.DeleteSelected()) return true;
                        break;

                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmBCBienSoAnh_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
        #region Xuất file
        private void btnExport_Click(object sender, EventArgs e) { menuExport.Show(btnExport, 0, btnExport.Height); }
        private void DropDownButton_Paint(object sender, PaintEventArgs e) { STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.DrawDropDownArrow(sender, e); }
        private void miExportExcel_Click(object sender, EventArgs e) { ExportImages(ExportFormat.Excel); }
        private void miExportPdf_Click(object sender, EventArgs e) { ExportImages(ExportFormat.Pdf); }
        private void miExportCsv_Click(object sender, EventArgs e) { ExportImages(ExportFormat.Csv); }

        /// <summary>Xuất toàn bộ kết quả của lần tìm: Excel / PDF kèm ảnh, CSV ghi đường dẫn ảnh.</summary>
        async void ExportImages(ExportFormat format)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            try
            {
                btnExport.Enabled = false;
                picLoadingAnh.Visible = true;
                // điều kiện của lần tìm gần nhất (chưa tìm thì không có gì để xuất)
                DateTime from = dateFrom_timkiem, to = dateTo_timkiem;
                bool newestFirst = indexChonSapXep == 0;
                var query = TaoTruyVan(from, to);
                PlateEventSearch source = null;
                long total = 0;
                if (phienTimKiem > 0 && from <= to)
                    await Task.Run(() =>
                    {
                        source = new PlateEventSearch(AppState.configs.clientES, from, to, query, newestFirst);
                        source.GetPage(0, 1);   // để lấy tổng số khớp
                        total = source.Total;
                    });
                await ReportExport.SaveEventList(this, format, ReportTemplate.FileName(true, "BienSo"), total,
                    limit => BuildExportTable(source, limit));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ExportImages", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
            finally
            {
                picLoadingAnh.Visible = false;
                btnExport.Enabled = true;
            }
        }

        ReportTable BuildExportTable(PlateEventSearch search, int? limit)
        {
            var rows = new List<ReportRow>();
            int max = limit ?? int.MaxValue;
            foreach (var batch in search.ReadAll(1000))
            {
                foreach (IHit<BienSoLuuES> hit in batch)
                {
                    if (rows.Count >= max) break;
                    BienSoLuuES s = hit.Source;
                    bool local = AppState.configs.localReport;
                    string plateImage = local ? s.PathImageBienSo : ImageService.ConvertPathImageToNetworkLink(s.PathImageBienSo, s.IPMay);
                    string vehicleImage = local ? s.PathImagePhuongTien : ImageService.ConvertPathImageToNetworkLink(s.PathImagePhuongTien, s.IPMay);
                    rows.Add(new ReportRow
                    {
                        [ReportField.Time] = s.EventDateTime, [ReportField.Camera] = TenCameraTheoCauHinh(s.CamID, s.ViTri), [ReportField.Plate] = s.PlateNumber,
                        [ReportField.VehicleType] = PlateCodes.VehicleTypeName(s.VehicleTypeByAI), [ReportField.PlateColor] = PlateCodes.PlateColorName(s.MauBien),
                        [ReportField.VehicleColor] = PlateCodes.VehicleColorName(s.MauXe), [ReportField.Name] = s.HoTenDoiTuong,
                        [ReportField.Case] = s.VuViec, [ReportField.ProcessingPc] = s.IPMay,
                        [ReportField.Image] = vehicleImage, [ReportField.PlateImage] = plateImage,
                    });
                }
                if (rows.Count >= max) break;
            }
            string type = ReportText.T("Biển số", "License plate");
            return ReportTemplate.Build(ReportTemplate.Title(true, type), type,
                ReportTemplate.Conditions(dateFrom_timkiem, dateTo_timkiem, type, cameraFilter),
                new[] { ReportField.Time, ReportField.Camera, ReportField.Plate, ReportField.VehicleType, ReportField.PlateColor, ReportField.VehicleColor, ReportField.Name, ReportField.Case, ReportField.ProcessingPc, ReportField.Image, ReportField.PlateImage }, rows);
        }
        #endregion

    }

}
