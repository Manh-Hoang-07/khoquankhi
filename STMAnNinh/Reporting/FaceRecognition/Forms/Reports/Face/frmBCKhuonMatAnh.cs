using System;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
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
using Nest;
using System.ComponentModel.Design;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;

using STM_Shared.Reports;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Face
{
    public partial class frmBCKhuonMatAnh : Form
    {
        string cameraFilter = "";   // tên camera của lần tìm, in ở đầu file xuất
        // khoảng thời gian đang tìm kiếm
        DateTime rangeFrom = DateTime.Now, rangeTo = DateTime.Now;
        EventTileMenu tileMenu;   // chuột phải trên ảnh: Xử lý, Ghi chú
        public frmBCKhuonMatAnh()
        {
            InitializeComponent();
            // y các báo cáo sự kiện (frmBCKhuonMat / frmBCBienSo / frmBCAnNinh): BuildFilterRow xếp
            // thời gian ở trên, các ô lọc + nút Tìm kiếm ở hàng dưới, Sắp xếp / Xuất file ghim mép phải.
            // FitHeight cũ để flowFilter WrapContents=true nên Xuát file / Hiện lựa chọn rớt xuống hàng 2.
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BuildFilterRow(panelFilter, time, flowFilter, btnSort, btnExport);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);
            Lang.Apply(this);
            tileMenu = new EventTileMenu(this, menuReview, cmiXacNhanXuLy, cmiGhiChu, message => pager.Status = message);
            tileMenu.EnableTempDelete(flpDoiChieu, cmiKhoiPhuc, "sự kiện khuôn mặt", () => xacNhanXoa,
                (tile, target, delete) => { idVuaDoi = target.Id; return EventReview.SetDeleted(target, delete, null); }, BoAnhVuaDoi);
            if (ReportText.En) chkXoaTam.Text = "Temporarily deleted";
            if (ReportText.En) btnExport.Text = "Export file";
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu nếu không có quyền
            ApplyLanguage();
        }

        /// <summary>Chữ tiếng Anh cho các mục đã đổi chữ trong Designer (bản tiếng Việt nằm trong Designer).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "Face photo report";
            lblTieuDe.Text = "Face photos";
            lblDailySummary.Text = "Daily summary";
        }

        // true khi nơi mở form (phân tích video) đã đặt sẵn khoảng thời gian: lần tìm đầu dùng khoảng đó thay cho bộ chọn thời gian
        bool useExternalRange = false;

        public string TenVideo
        {
            set
            {
                cbxHienThi.SelectedIndex = 3;
            }
        }

        public DateTime DateTimeFrom
        {
            set
            {
                rangeFrom = value;
                useExternalRange = true;
            }
        }

        public DateTime DateTimeTo
        {
            set
            {
                rangeTo = value;
                useExternalRange = true;
            }
        }


        public bool isTimDuLieuXuLyVideo = false;
        bool xacNhanXoa = false;

        private void frmEventList_Load(object sender, EventArgs e)
        {
            if (AppState.configs.dsNhom.Count > 0)
            {
                for (int i = 0; i < AppState.configs.dsNhom.Count; i++)
                {
                    if (AppState.configs.dsNhom[i] != "")
                        cboNhom.Items.Add(AppState.configs.dsNhom[i]);
                }
                cboNhom.Items.Insert(0, StaticPool.language != "en-US" ? "Tất cả" : "All");
            }

            pageRows = AppState.configs.soKhuonMatPhanTrang;
            refreshPagination();

            dataGridView1.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dataGridView1.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang


            foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                cbxCamera.Items.Add(cam);

            cbxHienThi.SelectedIndex = 0;
            if (isTimDuLieuXuLyVideo)
            {
                cbxHienThi.SelectedIndex = 5;
                btnRunReport_Click(null, null);
            }

            cbxCamera.SelectedIndex = 0;
 
            cbxSapXep.SelectedIndex = 0;
            cbxHienThi.SelectedIndex = 0;
            cboKhauTrang.SelectedIndex = 0;
            cboKinh.SelectedIndex = 0;
        }

        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.Columns[3].Visible = true;
            dataGridView1.Columns[4].Visible = true;
            lblTieuDe.Text = ReportText.T("Danh sách ảnh khuôn mặt", "Face photos");
        }


        #region Chọn KM từ Danh sách
        Int64 idNhanVien = -1;

        private void btnCanBo_Click(object sender, EventArgs e)
        {
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.isChonNhanVien = true;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.nhanVien != null)
                {
                    txtTenNhanVienTimKiem.Text = frm.nhanVien.HoTen + StaticPool.language != "en-US" ? "; Mã số: " : ";Code: " + frm.nhanVien.MaSoNhanVien + StaticPool.language != "en-US" ? "; Phòng ban: " : ";Department: "+ frm.nhanVien.PhongBan;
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

        bool hasSearched = false;   // đã bấm Tìm ít nhất một lần
        string printTitle1 = "";
        string printTitle2 = ""; 
        List<EventCond> commandStringDK = new List<EventCond>();
        List<TongHopTimKiemKhuonMat> dsTongHopKhuonMat = new List<TongHopTimKiemKhuonMat>();
        List<KetQuaObjectAI> dsChiTietKhuonMat = new List<KetQuaObjectAI>();

        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
        private class TongHopTimKiemKhuonMat
        {
            // Constructor
            public TongHopTimKiemKhuonMat()
            {
                stt = 0;
                eventDateTime = DateTime.Now;
                countKhuonMat = 0;
                countKhuonMatNhanVien = 0;
                countKhuonMatKhac = 0;
                tenBangEvent = "";
            }

            public int stt { get; set; }
            public DateTime eventDateTime { get; set; }
            public int countKhuonMat { get; set; }
            public int countKhuonMatNhanVien { get; set; }
            public int countKhuonMatKhac { get; set; }
            public string tenBangEvent { get; set; }
        }


        bool isCoGomNhom = false;
        DateTime dateFrom_timkiem = DateTime.Now;
        DateTime dateTo_timkiem = DateTime.Now;

        string chonIsDoiChieuThanhCong_BS = "";

        string tencamtimkiem = "";

        int indexChonSapXep = 0;

        int chonKhauTrang = 0;//0-tat ca, 1-co,2-khong
        int chonKinh = 0;//0-tat ca, 1-kinh trang,2-kinh ram,3-trang+ram, 4-Khong kinh
        private void btnRunReport_Click(object sender, EventArgs e)
        {
            // khoảng thời gian lấy từ bộ chọn thời gian; phần tìm kiếm bên dưới vẫn đọc các ô ngày/giờ cũ (đang ẩn)
            if (useExternalRange)
                useExternalRange = false;   // lần tìm tự động khi mở từ phân tích video: giữ khoảng đã đặt sẵn
            else
            {
                if (!time.IsValid)
                {
                    MessageBox.Show(ReportText.T("Thời gian bắt đầu phải trước thời gian kết thúc.", "Start time must be before end time."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                rangeFrom = time.From;
                rangeTo = time.To;
                STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.RecordReportView(this, rangeFrom, rangeTo);
            }
            try
            {
                dataGridView1.Rows.Clear();
                xacNhanXoa = chkXoaTam.Checked;
                tongsoViPham = 0;
                currentPage = 1;
                refreshPagination();

                isCoGomNhom = chkGomNhom.Checked;
                chonKhauTrang = cboKhauTrang.SelectedIndex;
                chonKinh = cboKinh.SelectedIndex;

                dsChiTietKhuonMat.Clear();
                flpDoiChieu.Controls.ClearAndDispose();
                hasSearched = true;

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();
                listDateTimeTimKiems.Clear();
                indexChonSapXep = cbxSapXep.SelectedIndex;

                commandStringDK = new List<EventCond>();
                if (txtTenNhanVienTimKiem.Text != "")
                    commandStringDK.Add(new EventCond("IDNhanVien", "=", (long)idNhanVien));

                cameraFilter = cbxCamera.SelectedIndex > 0 ? cbxCamera.Text : "";
                if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                    commandStringDK.Add(new EventCond("indexCamera", "=", ((CameraItem)cbxCamera.SelectedItem).No));

                //Tất cả khuôn mặt          
                //Đối tượng cảnh báo
                //Đối tượng không cảnh báo       

                if (cbxHienThi.SelectedIndex == 0)//Tất cả khuôn mặt
                {

                }
                else if (cbxHienThi.SelectedIndex == 1)//Đối tượng cảnh báo
                {
                    commandStringDK.Add(new EventCond("IsDoiChieuThanhCong", "=", true));
                }
                else if (cbxHienThi.SelectedIndex == 2)//Đối tượng không cảnh báo
                {
                    commandStringDK.Add(new EventCond("IsDoiChieuThanhCong", "=", false));
                }

                if (chkGomNhom.Checked)
                    commandStringDK.Add(new EventCond("CountLapLai", "<=", 1));
                #region ĐK về nhóm
                if (cboNhom.SelectedIndex > 0)//không phải tất cả
                {
                    commandStringDK.Add(new EventCond("MaKhongMoCua", "=", cboNhom.Text));
                }
                #endregion

                #region ĐK về Khẩu trang, Râu ria, Kính
                if (chonKhauTrang > 0)
                {
                    if (chonKhauTrang == 1)
                        commandStringDK.Add(new EventCond("KhauTrang", "=", "khau_trang"));
                    else if (chonKhauTrang == 2)
                        commandStringDK.Add(new EventCond("KhauTrang", "=", ""));
                }
                if (chonKinh > 0)
                {
                    if (chonKinh == 1)
                        commandStringDK.Add(new EventCond("DeoKinh", "=", "kinh"));
                    else if (chonKinh == 2)
                        commandStringDK.Add(new EventCond("DeoKinh", "=", "kinh_ram"));
                    else if (chonKinh == 3)
                        commandStringDK.Add(new EventCond("DeoKinh", "in", new[] { "kinh", "kinh_ram" }));
                    else if (chonKinh == 4)
                        commandStringDK.Add(new EventCond("DeoKinh", "=", ""));
                }
                #endregion

                dsTongHopKhuonMat.Clear();
                dataGridView1.Rows.Clear();
                picLoading.Visible = true;


                dateFrom_timkiem = rangeFrom;
                dateTo_timkiem = rangeTo;

                printTitle1 = printTitle1 = StaticPool.language != "en-US" ? "Từ " : "From " + rangeFrom.ToString("dd/MM/yyyy HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + rangeTo.ToString("dd/MM/yyyy HH:mm:ss");
                printTitle2 = "";

                #region tinh toan so thang giua dieu kien tim kiem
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
                    if (!timkiemWorker.IsBusy)
                        timkiemWorker.RunWorkerAsync();
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnRunReport_Click", ex);
            }
        }

        private void HienDanhSachKhuonMat(DataGridViewRow row)
        {
            try
            {
                pageRows = AppState.configs.soKhuonMatPhanTrang;

                if (loadKhuonMatWorker.IsBusy)
                    loadKhuonMatWorker.CancelAsync();

                picLoading2.Visible = true;

                dsChiTietKhuonMat.Clear();
                if (!loadKhuonMatWorker.IsBusy)
                    loadKhuonMatWorker.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienDanhSachKhuonMat", ex);
            }
        }
        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                HienDanhSachKhuonMat(dataGridView1.CurrentRow);
            }
        }
        
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            HienDanhSachKhuonMat(dataGridView1.CurrentRow);
        }
        
        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            HienDanhSachKhuonMat(dataGridView1.CurrentRow);
        }

        private void btnTien_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Index < dataGridView1.Rows.Count - 1)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index + 1].Selected = true;
                dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.CurrentRow.Index + 1];

                HienDanhSachKhuonMat(dataGridView1.CurrentRow);
            }
        }

        private void btnLui_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Index > 0)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index - 1].Selected = true;
                dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.CurrentRow.Index - 1];

                HienDanhSachKhuonMat(dataGridView1.CurrentRow);

            }
        }

        private void dataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            try
            {
                if (dsTongHopKhuonMat.Count > e.RowIndex)
                {
                    if (e.ColumnIndex == 0)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].stt.ToString("n0");
                    }
                    else if (e.ColumnIndex == 1)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].eventDateTime.ToString("dd/MM/yyyy");
                    }
                    else if (e.ColumnIndex == 2)
                    {
                        DateTime dtTime = dsTongHopKhuonMat[e.RowIndex].eventDateTime;
                        DateTime dtFrom = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 0, 0, 0);
                        DateTime dtTo = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 23, 59, 59);
                        if (dtFrom.Date == dateFrom_timkiem.Date)
                            dtFrom = dateFrom_timkiem;
                        if (dtTo.Date == dateTo_timkiem.Date)
                            dtTo = dateTo_timkiem;

                        e.Value = dtFrom.ToString("HH:mm:ss") + " => " + dtTo.ToString("HH:mm:ss");
                    }
                    else if (e.ColumnIndex == 3)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].countKhuonMatNhanVien.ToString("n0");
                    }
                    else if (e.ColumnIndex == 4)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].countKhuonMatKhac.ToString("n0");
                    }
                    else if (e.ColumnIndex == 5)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].countKhuonMat.ToString("n0");
                    }
                    else if (e.ColumnIndex == 6)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].eventDateTime.ToString();
                    }
                    else if (e.ColumnIndex == 7)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].tenBangEvent;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong dataGridView1_CellValueNeeded", ex);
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

        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (listDateTimeTimKiems.Count > 0)
                    {

                        for (int j = 0; j < listDateTimeTimKiems.Count; j++)
                        {
                            string bangDatabase = EventTables.Face;
                            var dieuKien = new List<EventCond>(commandStringDK);
                            dieuKien.Add(new EventCond("isXoaTam", "=", xacNhanXoa));
                            if (isCoGomNhom)
                                dieuKien.Add(new EventCond("CountLapLai", "<", 1));
                            DataTable table = AppState.configs.Repo.Reports.CountByDate(bangDatabase, listDateTimeTimKiems[j].dateTimeFrom, listDateTimeTimKiems[j].dateTimeTo, dieuKien, true);
                            if (table != null)
                            {
                                int numRows = table.Rows.Count;
                                if (numRows > 0)
                                {
                                    string lastEventDateTime = "";
                                    for (int index = 0; index < numRows; index++)
                                    {
                                        DataRow dtr = table.Rows[index];
                                        DateTime evDateTime = Convert.ToDateTime(dtr[0].ToString());
                                        bool isDoiChieuThanhCong = Convert.ToBoolean(dtr["IsDoiChieuThanhCong"].ToString());

                                        if (lastEventDateTime != evDateTime.ToString("dd/MM/yyyy"))
                                        {
                                            //them moi
                                            TongHopTimKiemKhuonMat biensobaocao = new TongHopTimKiemKhuonMat();
                                            biensobaocao.countKhuonMat = Convert.ToInt32(dtr[1].ToString());
                                            if (isDoiChieuThanhCong)
                                                biensobaocao.countKhuonMatNhanVien = Convert.ToInt32(dtr[1].ToString());
                                            else
                                                biensobaocao.countKhuonMatKhac = Convert.ToInt32(dtr[1].ToString());

                                            biensobaocao.eventDateTime = evDateTime;
                                            biensobaocao.stt = dsTongHopKhuonMat.Count + 1;
                                            if (biensobaocao.countKhuonMat > 0)
                                                dsTongHopKhuonMat.Add(biensobaocao);

                                            lastEventDateTime = evDateTime.ToString("dd/MM/yyyy");
                                        }
                                        else
                                        {
                                            dsTongHopKhuonMat[dsTongHopKhuonMat.Count - 1].countKhuonMat += Convert.ToInt32(dtr[1].ToString());
                                            //update
                                            if (isDoiChieuThanhCong)
                                            {
                                                dsTongHopKhuonMat[dsTongHopKhuonMat.Count - 1].countKhuonMatNhanVien = Convert.ToInt32(dtr[1].ToString());
                                            }
                                            else
                                                dsTongHopKhuonMat[dsTongHopKhuonMat.Count - 1].countKhuonMatKhac = Convert.ToInt32(dtr[1].ToString());
                                        }

                                    }
                                }
                                table.Dispose();
                            }
                        }


                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timkiemWorker_DoWork", ex);
                }
            }
        }

        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                dataGridView1.RowCount = dsTongHopKhuonMat.Count;
                dataGridView1.VirtualMode = true;
                picLoading.Visible = false;

                //hiện luôn ảnh của row đầu tiên
                if (dataGridView1.Rows.Count > 0 && dataGridView1.CurrentRow != null)
                {
                    HienDanhSachKhuonMat(dataGridView1.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timkiemWorker_RunWorkerCompleted", ex);
            }
        }

        private void loadKhuonMatWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    string dateTimeFull = dataGridView1.CurrentRow.Cells["dateTimeFull"].Value.ToString();

                    if (dateTimeFull != null && dateTimeFull != "")
                    {
                        DateTime dtTime = Convert.ToDateTime(dateTimeFull);
                        DateTime dtFrom = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 0, 0, 0);
                        DateTime dtTo = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 23, 59, 29);
                        if (dtFrom.Date == dateFrom_timkiem.Date)
                            dtFrom = dateFrom_timkiem;
                        if (dtTo.Date == dateTo_timkiem.Date)
                            dtTo = dateTo_timkiem;

                        var dieuKien2 = new List<EventCond>(commandStringDK);
                        dieuKien2.Add(new EventCond("isXoaTam", "=", xacNhanXoa));
                        if (isCoGomNhom)
                            dieuKien2.Add(new EventCond("CountLapLai", "<", 1));
                        DataTable table = AppState.configs.Repo.Reports.Events(EventTables.Face, dtFrom, dtTo, dieuKien2, new[] { "ID", "IPMayXuLy", "EventDateTime", "TenNhanVien", "FileAnh", "FileAnhTrungKhop", "TenCam", "MaKhongMoCua" }, indexChonSapXep == 0);
                        if (table != null)
                        {
                            int numRows = table.Rows.Count;
                            pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));
                            if (numRows > 0)
                            {
                                for (int index = 0; index < numRows; index++)
                                {
                                    DataRow dtr = table.Rows[index];
                                    //add doi tuong cuoi
                                    

                                    KetQuaObjectAI chiTietKhuonMat = new KetQuaObjectAI();
       

                                    chiTietKhuonMat.LoaiBaoCao = "khuon_mat";
                                    chiTietKhuonMat.TenCam = dtr["TenCam"].ToString();

                                    chiTietKhuonMat.EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());

                                    chiTietKhuonMat.IdEvent = Convert.ToInt64(dtr["ID"].ToString());

                                    chiTietKhuonMat.TenDoiTuong = dtr["TenNhanVien"].ToString();
                                    if (chiTietKhuonMat.TenDoiTuong != "")
                                        chiTietKhuonMat.IsDoiChieuOK = true;



                                    chiTietKhuonMat.Nhom = dtr["MaKhongMoCua"].ToString();

                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                                    if (AppState.configs.localReport)
                                    {
                                        chiTietKhuonMat.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                                        chiTietKhuonMat.FileAnh = dtr["FileAnh"].ToString();

                                        chiTietKhuonMat.PathImageAIObj = dtr["FileAnh"].ToString();
                                    }
                                    else
                                    {
                                        chiTietKhuonMat.FileAnhTrungKhop = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), ImageService.ipMayCATP);

                                        chiTietKhuonMat.FileAnh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                                        chiTietKhuonMat.PathImageAIObj = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                                    }







                                    chiTietKhuonMat.IpMayXuLy = dtr["IPMayXuLy"].ToString();




                                    dsChiTietKhuonMat.Add(chiTietKhuonMat);
                                }
                            }
                        }
                        table.Dispose();

                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong loadKhuonMatWorker_DoWork", ex);
                }
            }
        }

        private void loadKhuonMatWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                tongsoViPham = dsChiTietKhuonMat.Count;
                picLoading2.Visible = false;

                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void chkXoaTam_CheckedChanged(object sender, EventArgs e)
        {
            btnRunReport_Click(null, null);
        }

        long idVuaDoi;   // sự kiện vừa xóa tạm / khôi phục

        // bỏ ảnh đó khỏi danh sách đã tải và trừ số đếm của ngày đang xem
        private void BoAnhVuaDoi()
        {
            dsChiTietKhuonMat.RemoveAll(x => x.IdEvent == idVuaDoi);
            tongsoViPham = dsChiTietKhuonMat.Count;
            pagesCount = Math.Max(1, (int)Math.Ceiling(tongsoViPham * 1.0 / pageRows));
            currentPage = Math.Min(currentPage, pagesCount);

            var dong = dataGridView1.CurrentRow;
            if (dong != null && dong.Index < dsTongHopKhuonMat.Count)
            {
                var ngay = dsTongHopKhuonMat[dong.Index];
                ngay.countKhuonMat = Math.Max(0, ngay.countKhuonMat - 1);
                dataGridView1.InvalidateRow(dong.Index);
            }

            rebindGridForPageChange();
            refreshPagination();
        }

        #region che do phan trang
        private int tongsoViPham = 0;
        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 30;
        private void rebindGridForPageChange()
        {
            try
            {
                flpDoiChieu.Controls.ClearAndDispose();
                flpDoiChieu.WrapContents = true;
                flpDoiChieu.AutoScroll = true;
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= dsChiTietKhuonMat.Count)
                        break;

                    KetQuaObjectAI chiTietKhuonMat = dsChiTietKhuonMat[i];
                    if (chiTietKhuonMat.TenDoiTuong != "")
                    {
                        // Trường hợp khuôn mặt giống
                        if (AppState.configs.isHienKemAnhDangKy)
                        {
                            panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();

                            faceInfo.ObjectKM = chiTietKhuonMat;

                            flpDoiChieu.Controls.Add(faceInfo);
                            tileMenu.Attach(faceInfo, ReviewTarget.Row(EventTables.Face, chiTietKhuonMat.IdEvent));
                        }
                        else
                        {
                            panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();
                            faceInfo.ObjectKM = chiTietKhuonMat;

                            flpDoiChieu.Controls.Add(faceInfo);
                            tileMenu.Attach(faceInfo, ReviewTarget.Row(EventTables.Face, chiTietKhuonMat.IdEvent));
                        }
                    }
                    else
                    {
                        // Trường hợp khuôn mặt không giống
                        panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();
                        faceInfo.ObjectKM = chiTietKhuonMat;

                        faceInfo.Tag = i;



                        flpDoiChieu.Controls.Add(faceInfo);
                        tileMenu.Attach(faceInfo, ReviewTarget.Row(EventTables.Face, chiTietKhuonMat.IdEvent));
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        /// <summary>Người dùng chọn trang trên thanh phân trang: hiện ảnh của trang đó (danh sách ảnh đã tải sẵn).</summary>
        private void pager_PageRequested(object sender, int page)
        {
            try
            {
                currentPage = Math.Max(1, Math.Min(page, Math.Max(1, pagesCount)));
                rebindGridForPageChange();
                refreshPagination();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong pager_PageRequested", ex);
            }
        }

        private void refreshPagination()
        {
            pager.PageSize = Math.Max(1, pageRows);
            pager.Set(tongsoViPham, currentPage);
        }

        #endregion

        

        private void btnHienLuaChon_Click(object sender, EventArgs e)
        {
            try
            {
                string btn = StaticPool.language != "en-US" ? "Hiện lựa chọn" : "Show option";
                if (btnHienLuaChon.Text == btn)
                {
                    foreach (Control item in flpDoiChieu.Controls)
                    {
                       if (item is panelKhuonMat1Anh)
                        {
                            ((panelKhuonMat1Anh)item).HienLuaChon = true;
                            ((panelKhuonMat1Anh)item).IsChon = false;
                        }
                    }

                    btnHienLuaChon.Text = StaticPool.language != "en-US" ? "Ẩn lựa chọn" : "Hide option";
                    btnThemAnhHangLoat.Visible = true;
                }
                else
                {
                    foreach (Control item in flpDoiChieu.Controls)
                    {
                       if (item is panelKhuonMat1Anh)
                        {
                            ((panelKhuonMat1Anh)item).HienLuaChon = false;
                            ((panelKhuonMat1Anh)item).IsChon = false;
                        }
                    }

                    btnHienLuaChon.Text = StaticPool.language != "en-US" ? "Hiện lựa chọn" : "Show option";
                    btnThemAnhHangLoat.Visible = false;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnHienLuaChon_Click", ex);
            }
        }

        private void btnThemAnhHangLoat_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "Not Logged In";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (AccessManager.currentUser.Has("employee.update"))
                    {
                        string tienTo = "NV_";
                        DateTime now = DateTime.Now;
                        List<string> listFileAnhBSNhanh = new List<string>();
                        for (int i = 0; i < flpDoiChieu.Controls.Count; i++)
                        {
                            Control item = flpDoiChieu.Controls[i];
                            
                            
                            string imageFileAnhKM = "";
                            string imageFileAnhGoc = "";
                            string fileDactinh = "";
                           if (item is panelKhuonMat1Anh)
                            {
                                if (((panelKhuonMat1Anh)item).IsChon)
                                {
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg.VeHinhKM.jpg
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgDacDiemAI

                                    imageFileAnhKM = ((panelKhuonMat1Anh)item).ObjectKM.PathImageAIObj;
                                    imageFileAnhGoc = ((panelKhuonMat1Anh)item).ObjectKM.PathImageToanCanh;
                                    fileDactinh = ((panelKhuonMat1Anh)item).ObjectKM.PathAIDacTinhKM;
                                }
                            }

                            string pathFileAnh = "";
                            pathFileAnh = ImageService.CreateImageFolder_DKXeThang() + "\\" + tienTo + i.ToString() + "_" + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                            if (File.Exists(fileDactinh))
                            {
                                File.Copy(imageFileAnhGoc, pathFileAnh, true);
                                File.Copy(imageFileAnhKM, pathFileAnh + "KM.jpg", true);
                                File.Copy(fileDactinh, pathFileAnh + "DacDiemAI", true);

                                listFileAnhBSNhanh.Add(pathFileAnh);
                            }
                        }
                        frmDanhSachNguoiCB frmNV = new frmDanhSachNguoiCB();
                        frmNV.listFileAnhBoSungNhanh = listFileAnhBSNhanh;
                        frmNV.ShowDialog();
                        //loai bo cac tich chon
                        for (int i = 0; i < flpDoiChieu.Controls.Count; i++)
                        {
                            Control item = flpDoiChieu.Controls[i];

                            if (item is panelKhuonMat1Anh)
                            {
                                if (((panelKhuonMat1Anh)item).IsChon)
                                {
                                    ((panelKhuonMat1Anh)item).IsChon = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                        frm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnThemAnhHangLoat_Click", ex);
            }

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

        private void frmBCKhuonMatAnh_FormClosing(object sender, FormClosingEventArgs e)
        {
            timkiemWorker.CancelAsync();
            loadKhuonMatWorker.CancelAsync();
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
                picLoading.Visible = true;
                // điều kiện của lần tìm gần nhất (chưa tìm thì không có gì để xuất)
                var source = new List<EventCond>(commandStringDK);
                source.Add(new EventCond("isXoaTam", "=", xacNhanXoa));
                if (isCoGomNhom) source.Add(new EventCond("CountLapLai", "<", 1));
                DateTime from = dateFrom_timkiem, to = dateTo_timkiem;
                long total = !hasSearched || from > to ? 0
                    : await Task.Run(() => AppState.configs.Repo.Reports.CountEventsMatching(EventTables.Face, from, to, source));
                await ReportExport.SaveEventList(this, format, ReportTemplate.FileName(true, "KhuonMat"), total,
                    limit => BuildExportTable(source, limit));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ExportImages", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
            finally
            {
                picLoading.Visible = false;
                btnExport.Enabled = true;
            }
        }

        ReportTable BuildExportTable(List<EventCond> conds, int? limit)
        {
            DataTable data = AppState.configs.Repo.Reports.Events(EventTables.Face, dateFrom_timkiem, dateTo_timkiem, conds,
                new[] { "ID", "IPMayXuLy", "EventDateTime", "TenNhanVien", "FileAnh", "FileAnhGoc", "TenCam", "MaKhongMoCua", "BietDanh", "VuViec" }, indexChonSapXep == 0, limit);
            var rows = new List<ReportRow>();
            if (data != null)
                using (data)
                    foreach (DataRow dtr in data.Rows)
                    {
                        string ip = dtr["IPMayXuLy"].ToString();
                        Func<string, string> link = p => AppState.configs.localReport || p == "" ? p : ImageService.ConvertPathImageToNetworkLink(p, ip);
                        string image = link(dtr["FileAnh"].ToString());
                        rows.Add(new ReportRow
                        {
                            [ReportField.Time] = Convert.ToDateTime(dtr["EventDateTime"]), [ReportField.Camera] = dtr["TenCam"].ToString(),
                            [ReportField.Name] = dtr["TenNhanVien"].ToString(), [ReportField.Alias] = dtr["BietDanh"].ToString(),
                            [ReportField.Group] = dtr["MaKhongMoCua"].ToString(), [ReportField.Case] = dtr["VuViec"].ToString(),
                            [ReportField.ProcessingPc] = ip, [ReportField.Image] = image, [ReportField.PanoramaImage] = link(dtr["FileAnhGoc"].ToString() + ".VeHinhKM.jpg"),
                        });
                    }
            string type = ReportText.T("Khuôn mặt", "Face");
            return ReportTemplate.Build(ReportTemplate.Title(true, type), type,
                ReportTemplate.Conditions(dateFrom_timkiem, dateTo_timkiem, type, cameraFilter),
                new[] { ReportField.Time, ReportField.Camera, ReportField.Name, ReportField.Alias, ReportField.Group, ReportField.Case, ReportField.ProcessingPc, ReportField.Image, ReportField.PanoramaImage }, rows);
        }
        #endregion

    }

}
