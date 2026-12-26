using Microsoft.Win32;
using Nest;
using System;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using STM_KhaiThac_AnNinh.Core.Reports;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;

using STM_Shared.Reports;

using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Security
{
    public partial class frmBCAnNinhAnh : Form
    {
        string cameraFilter = "";   // tên camera của lần tìm, in ở đầu file xuất
        // khoảng thời gian đang tìm kiếm
        DateTime rangeFrom = DateTime.Now, rangeTo = DateTime.Now;
        private LoaiCanhBaoAnNinh loaiBaoCaoAnh = LoaiCanhBaoAnNinh.DamDong;
        private Size sizePanel = new Size(125, 150);
        EventTileMenu tileMenu;   // chuột phải trên ảnh: Xử lý, Ghi chú
        public frmBCAnNinhAnh()
        {
            InitializeComponent();
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.FitHeight(panelFilter, flowFilter);
            STM_KhaiThac_AnNinh.Controls.Reports.ReportUi.BindSortButton(btnSort, menuSort, cbxSapXep);
            Lang.Apply(this);
            tileMenu = new EventTileMenu(this, menuReview, cmiXacNhanXuLy, cmiGhiChu, message => pager.Status = message);
            tileMenu.EnableTempDelete(flpDoiChieu, cmiKhoiPhuc, "sự kiện an ninh", () => xacNhanXoa,
                (tile, target, delete) => EventReview.SetDeleted(target, delete, null), TaiLaiSauKhiXoa);
            if (ReportText.En) chkXoaTam.Text = "Temporarily deleted";
            if (ReportText.En) btnExport.Text = "Export file";
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu nếu không có quyền
            Text = ReportText.T("Báo cáo ảnh an ninh", "Security photo report");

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

        private void GiaoDienBaoCaoAnhThumbnailTheoOemInfor()
        {
            if (AppState.configs.oemInfo == "PMH")
            {
                /*Fix luôn chức năng biển số*/
                cbxLoaiBaoCao.SelectedIndex = 1;
                cbxLoaiBaoCao.Enabled = false;
            }
            else if (AppState.configs.oemInfo == "MOBIFONE")
            {
                /*Fix luôn chức năng khuôn mặt*/
                cbxLoaiBaoCao.SelectedIndex = 0;
                cbxLoaiBaoCao.Enabled = false;
            }
        }
        private void frmBCAnNinhAnh_Load(object sender, EventArgs e)
        {
            StaticPool.NapComboLoaiAnNinh(cbxLoaiBaoCao, TenLoaiTrongCombo);


            cbxLoaiBaoCao.SelectedIndex = 0;
            GiaoDienBaoCaoAnhThumbnailTheoOemInfor();

            cbxCamera.Items.Clear();
            cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
            foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                cbxCamera.Items.Add(cam);
            cbxCamera.SelectedIndex = 0;

            cbxCamera.SelectedIndex = 0;
            cbxSapXep.SelectedIndex = 0;

        }
        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {

            flpDoiChieu.Controls.ClearAndDispose();
            cbxCamera.Items.Clear();
            cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
            foreach (CameraItem cam in MonitorPointService.LoadCameraItems())
                cbxCamera.Items.Add(cam);
            cbxCamera.SelectedIndex = 0;

            //Cảnh báo đám đông
            //Người xâm nhập vùng cấm

            if (StaticPool.oemInfo == "BTLTD")
            {
                if (cbxLoaiBaoCao.SelectedIndex == 2)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Khói cháy" : "Fire Smoke";
                else if (cbxLoaiBaoCao.SelectedIndex == 1)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Vùng cấm (Khuôn mặt)" : "PROHIBITED ZONE";
                else if (cbxLoaiBaoCao.SelectedIndex == 0)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Đám đông" : "CROWD";
                else if (cbxLoaiBaoCao.SelectedIndex == 3)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Vùng cấm" : "PROHIBITED ZONE";
            }
            else
            {
                if (cbxLoaiBaoCao.SelectedIndex == 2)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Đám đông" : "CROWD";
                else if (cbxLoaiBaoCao.SelectedIndex == 3)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "VÙNG CẤM" : "PROHIBITED ZONE";
            }
               
        }

        DateTime dateFrom_timkiem = DateTime.Now;
        DateTime dateTo_timkiem = DateTime.Now;

        bool xacNhanXoa = false;
        string tencamtimkiem = "";
        int indexChonSapXep = 0;
        List<EventCond> commandStringDK = new List<EventCond>();



        List<KetQuaObjectAI> dsChiTietCBAnNinh = new List<KetQuaObjectAI>();
        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();



        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            // khoảng thời gian lấy từ bộ chọn thời gian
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
                loaiBaoCaoAnh = (LoaiCanhBaoAnNinh)cbxLoaiBaoCao.SelectedIndex;
                xacNhanXoa = chkXoaTam.Checked;
                flpDoiChieu.Controls.ClearAndDispose();
                indexChonSapXep = cbxSapXep.SelectedIndex;

                commandStringDK = new List<EventCond>();
                cameraFilter = cbxCamera.SelectedIndex > 0 ? cbxCamera.Text : "";
                if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                    commandStringDK.Add(new EventCond("indexCamera", "=", ((CameraItem)cbxCamera.SelectedItem).No));

                dateFrom_timkiem = time.From;
                dateTo_timkiem = time.To;
                bangTimKiem = StaticPool.BangSuKienCuaLoai(loaiBaoCaoAnh);
                pageRows = AppState.configs.soKhuonMatPhanTrang;

                int phien = ++phienTim;
                picLoadingAnh.Visible = true;
                var dieuKien = new List<EventCond>(commandStringDK); dieuKien.Add(new EventCond("XacNhanXoa", "=", xacNhanXoa));
                string bang = bangTimKiem; DateTime tu = dateFrom_timkiem, den = dateTo_timkiem;
                long tong = await Task.Run(() => AppState.configs.Repo.Reports.CountEventsMatching(bang, tu, den, dieuKien));
                if (phien != phienTim || IsDisposed) return;

                tongAnh = (int)Math.Min(tong, int.MaxValue);
                pagesCount = Math.Max(1, (int)Math.Ceiling(tongAnh * 1.0 / pageRows));
                currentPage = 1;
                await TaiTrangAnh(phien);
            }
            catch (Exception ex)
            {
                picLoadingAnh.Visible = false;
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnRunReport_Click", ex);
            }
        }

        private void chkXoaTam_CheckedChanged(object sender, EventArgs e)
        {
            btnRunReport_Click(null, null);
        }

        // vừa xóa tạm / khôi phục một ảnh: bớt một bản ghi, trang cuối có thể không còn
        private async void TaiLaiSauKhiXoa()
        {
            tongAnh = Math.Max(0, tongAnh - 1);
            pagesCount = Math.Max(1, (int)Math.Ceiling(tongAnh * 1.0 / pageRows));
            currentPage = Math.Min(currentPage, pagesCount);
            await TaiTrangAnh(++phienTim);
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





        #region Phân trang hiển thị ảnh
        private int tongAnh = 0;
        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 30;
        int phienTim = 0;                   // tăng mỗi lần tìm / đổi trang: chỉ hiển thị lần tải mới nhất
        string bangTimKiem = "";

        // Lấy đúng một trang từ CSDL (luồng nền) thay vì nạp cả đợt tìm
        private async Task TaiTrangAnh(int phien)
        {
            try
            {
                int offset = (currentPage - 1) * pageRows;
                bool giamDan = indexChonSapXep == 0;
                var dieuKien = new List<EventCond>(commandStringDK); dieuKien.Add(new EventCond("XacNhanXoa", "=", xacNhanXoa));
                string bang = bangTimKiem; DateTime tu = dateFrom_timkiem, den = dateTo_timkiem; int size = pageRows;
                picLoadingAnh.Visible = true;
                DataTable table = await Task.Run(() => AppState.configs.Repo.Reports.Events(bang, tu, den, dieuKien, null, giamDan, size, offset));
                if (phien != phienTim || IsDisposed) { if (table != null) table.Dispose(); return; }

                flpDoiChieu.SuspendLayout();
                flpDoiChieu.Controls.ClearAndDispose();
                flpDoiChieu.WrapContents = true;
                flpDoiChieu.AutoScroll = true;
                if (table != null)
                {
                    foreach (DataRow dtr in table.Rows)
                    {
    KetQuaObjectAI chiTietCBAnNinh = new KetQuaObjectAI();
                                
                                chiTietCBAnNinh.LoaiBaoCao = StaticPool.KhoaCuaLoai(loaiBaoCaoAnh);

                                chiTietCBAnNinh.IdEvent = Convert.ToInt64(dtr["ID"].ToString());
                                chiTietCBAnNinh.IndexCam = Convert.ToInt32(dtr["indexCamera"].ToString());
                                chiTietCBAnNinh.TenCam = dtr["ViTri"].ToString();
                                chiTietCBAnNinh.KinhDo = dtr["KinhDo"].ToString();
                                chiTietCBAnNinh.ViDo = dtr["ViDo"].ToString();

                                chiTietCBAnNinh.EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                                chiTietCBAnNinh.MaSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());

                                chiTietCBAnNinh.IpMayXuLy = dtr["IPMayXuLy"].ToString();
                                if (AppState.configs.localReport)
                                {

                                    chiTietCBAnNinh.PathImageAIObj = dtr["FileAnh"].ToString() + ".jpg";
                                    chiTietCBAnNinh.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                                    chiTietCBAnNinh.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString();
                                    if (loaiBaoCaoAnh == LoaiCanhBaoAnNinh.DanhNhau)
                                        chiTietCBAnNinh.PathImageAIObj = dtr["FileAnh"].ToString();
                                }
                                
                                else
                                {
                                    chiTietCBAnNinh.PathImageAIObj = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".jpg", dtr["IPMayXuLy"].ToString());
                                    chiTietCBAnNinh.PathImageToanCanh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                                    chiTietCBAnNinh.PathImageToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                                }


                                
                        panelAnNinh ucCanhBaoAnNinh = new panelAnNinh();
                        ucCanhBaoAnNinh.Size = sizePanel;
                        LoaiCanhBaoAnNinh type = loaiBaoCaoAnh;
                        ucCanhBaoAnNinh.DetailOpener = item => OpenDetail(type, item.IdEvent, bang);
                        ucCanhBaoAnNinh.ObjectAN = chiTietCBAnNinh;
                        flpDoiChieu.Controls.Add(ucCanhBaoAnNinh);
                        tileMenu.Attach(ucCanhBaoAnNinh, ReviewTarget.Row(bang, chiTietCBAnNinh.IdEvent));
                    }
                    table.Dispose();
                }
                flpDoiChieu.ResumeLayout();
                picLoadingAnh.Visible = false;
                refreshPagination();
            }
            catch (Exception ex)
            {
                picLoadingAnh.Visible = false;
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong TaiTrangAnh", ex);
                MessageBox.Show(UserError.Text(ex));
            }
        }

        void OpenDetail(LoaiCanhBaoAnNinh type, long eventId, string table)
        {
            try
            {
                frmBCAnNinh.ShowDetail(this, type, eventId, table);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong OpenDetail", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }

        private async void pager_PageRequested(object sender, int page)
        {
            currentPage = Math.Max(1, Math.Min(page, pagesCount));
            await TaiTrangAnh(++phienTim);
        }

        private void refreshPagination()
        {
            pager.PageSize = pageRows;
            pager.Set(tongAnh, currentPage);
            pager.Status = ReportText.T("Tìm thấy ", "Found ") + tongAnh.ToString("#,##0") + ReportText.T(" ảnh an ninh", " security images");
        }
        #endregion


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

        private void frmBCAnNinhAnh_FormClosing(object sender, FormClosingEventArgs e)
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
                var source = new List<EventCond>(commandStringDK);
                source.Add(new EventCond("XacNhanXoa", "=", xacNhanXoa));
                string table = bangTimKiem; DateTime from = dateFrom_timkiem, to = dateTo_timkiem;
                long total = table == "" || from > to ? 0
                    : await Task.Run(() => AppState.configs.Repo.Reports.CountEventsMatching(table, from, to, source));
                await ReportExport.SaveEventList(this, format, ReportTemplate.FileName(true, "AnNinh"), total,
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

        ReportTable BuildExportTable(List<EventCond> conds, int? limit)
        {
            DataTable data = AppState.configs.Repo.Reports.Events(bangTimKiem, dateFrom_timkiem, dateTo_timkiem, conds, null, indexChonSapXep == 0, limit);
            string alert = TenLoaiTrongCombo(loaiBaoCaoAnh);
            var rows = new List<ReportRow>();
            if (data != null)
                using (data)
                    foreach (DataRow dtr in data.Rows)
                    {
                        string lat = dtr["ViDo"].ToString(), lng = dtr["KinhDo"].ToString(), image = ExportImagePath(dtr);
                        int status = dtr["TrangThaiKiemDuyet"] == DBNull.Value ? 0 : Convert.ToInt32(dtr["TrangThaiKiemDuyet"]);
                        double confidence; double.TryParse(dtr["Confidence"].ToString(), out confidence);
                        rows.Add(new ReportRow
                        {
                            [ReportField.Time] = Convert.ToDateTime(dtr["EventDateTime"]), [ReportField.Camera] = dtr["ViTri"].ToString(),
                            [ReportField.Gps] = lat == "" && lng == "" ? "" : lat + ", " + lng,
                            [ReportField.AlertType] = alert, [ReportField.Content] = dtr["NoiDungCanhBao"].ToString(),
                            [ReportField.Confidence] = confidence.ToString("0.##"), [ReportField.Status] = frmBCAnNinh.ReviewStatusName(status),
                            [ReportField.Note] = dtr["GhiChuKiemDuyet"].ToString(), [ReportField.Handler] = dtr["NguoiKiemDuyet"].ToString(),
                            [ReportField.ProcessingPc] = dtr["IPMayXuLy"].ToString(), [ReportField.Image] = image,
                        });
                    }
            return ReportTemplate.Build(ReportTemplate.Title(true, alert), ReportText.T("An ninh", "Security"),
                ReportTemplate.Conditions(dateFrom_timkiem, dateTo_timkiem, alert, cameraFilter),
                new[] { ReportField.Time, ReportField.Camera, ReportField.Gps, ReportField.AlertType, ReportField.Content, ReportField.Confidence, ReportField.Status, ReportField.Note, ReportField.Handler, ReportField.ProcessingPc, ReportField.Image }, rows);
        }

        /// <summary>Ảnh giống ô ảnh trên màn hình (xem TaiTrangAnh và panelAnNinh).</summary>
        string ExportImagePath(DataRow dtr)
        {
            string file = dtr["FileAnh"].ToString();
            bool local = AppState.configs.localReport;
            if (!local || loaiBaoCaoAnh != LoaiCanhBaoAnNinh.DanhNhau) file += ".jpg";
            if (!local) file = ImageService.ConvertPathImageToNetworkLink(file, dtr["IPMayXuLy"].ToString());
            if (StaticPool.KhoaCuaLoai(loaiBaoCaoAnh) == "vung_cam_km" && file.Length > 4)
                file = file.Substring(0, file.Length - 4) + "KM.jpg";
            return file;
        }
        #endregion

    }

}
