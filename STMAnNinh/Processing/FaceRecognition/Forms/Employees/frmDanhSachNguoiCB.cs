using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SilverSea.Video.Tools;
using SilverSea.Untilities;
using STM_Shared.Reports;

using Newtonsoft.Json;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using FontAwesome.Sharp;
using STM_AnNinh.Core;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Schedules;
using STM_AnNinh.Forms.Records.Sites;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Employees
{
    public partial class frmDanhSachNguoiCB : Form
    {
        private string printTitle1 = "";
        private string printTitle2 = "";

        public bool isCoThayDoi = false;

        #region constructor
        public frmDanhSachNguoiCB()
        {
            InitializeComponent();
            dataGridView.EnableDoubleBuffer();   // cuộn bảng cho mượt

            bool en = StaticPool.language == "en-US";
            AppTheme.StyleGrid(dataGridView);
            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, en ? "Edit" : "Sửa");
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, en ? "Delete" : "Xóa");
            AppTheme.EnableActionColumns(dataGridView);
            dataGridView.CurrentCellChanged += dataGridView_CurrentCellChanged;
            if (en)
            {
                Text = "Watchlist faces";
                lblTieuDe.Text = "Search filters";
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtHoTen, "Full name");
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtNamSinh, "Year of birth");
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtBietDanh, "Alias");
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtVuViec, "Case");
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtDonViCanCanhBao, "Alert unit");
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtDiaChi, "Address");
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtGhiChu, "Note");
                btnFind.Text = "Search";
                label4.Text = "Face image";
                btnAdd.Text = "Add face";
                btnDoiTenNhom.Text = "Change group";
                btnExcel.Text = "Export Excel";
                btnClose.Text = "Close";
                label6.Text = "Records:";
                btnFirst.Text = "« First";
                btnLast.Text = "Last »";
                SttColumn.HeaderText = "No.";
                HoTenColumn.HeaderText = "Full name";
                NamSinhColumn.HeaderText = "Year of birth";
                BietDanhColumn.HeaderText = "Alias";
                VuViecColumn.HeaderText = "Case";
                DonViCanCanhBaoColumn.HeaderText = "Alert unit";
                GhiChuColumn.HeaderText = "Note";
                colAnh.HeaderText = "Image";
                NhomColumn.HeaderText = "Group name";
            }
            AppTheme.StylePaging(toolStripPaging);
        }

        #endregion

        #region form load
        private int currentPage = 1;
        int pagesCount = 1;
        int pageRows = 10;
        bool isHienBaoCaoKhiMoLen = false;
        public string fileAnhBoSungNhanh = "";
        public List<string> listFileAnhBoSungNhanh = new List<string>();
        public NhanVien nhanVien = new NhanVien();
        public bool isChonNhanVien = false;
        private void frmRegisterMonthlyTickets_Load(object sender, EventArgs e)
        {
            btnAdd.Enabled = btnImportFromExcels.Enabled = AccessManager.currentUser.Has("employee.create");
            btnEdit.Enabled = btnDoiTenNhom.Enabled = AccessManager.currentUser.Has("employee.update");
            btnDelete.Enabled = AccessManager.currentUser.Has("employee.delete");

            panelTacVu.Enabled = true;

            pageRows = AppState.configs.soBanGhiPhanTrang;

            dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            cbxPhongBan.Items.Add(StaticPool.language != "en-US" ? "TẤT CẢ" : "---ALL---");
            if (AppState.configs.dsPhongBan.Count > 0)
            {
                for (int i = 0; i < AppState.configs.dsPhongBan.Count; i++)
                {
                    if (AppState.configs.dsPhongBan[i] != "")
                        cbxPhongBan.Items.Add(AppState.configs.dsPhongBan[i]);
                }
            }

            cbxNhom.Items.Add(StaticPool.language != "en-US" ? "Tất cả nhóm" : "All groups");
            if (AppState.configs.dsNhom.Count > 0)
            {
                for (int i = 0; i < AppState.configs.dsNhom.Count; i++)
                {
                    if (AppState.configs.dsNhom[i] != "")
                        cbxNhom.Items.Add(AppState.configs.dsNhom[i]);
                }
            }
            cbxNhom.SelectedIndex = 0;

            if (AppState.configs.soBanGhiPhanTrang >= 10000000)
            {
                toolStripPaging.Visible = false;
                cbxPhongBan.SelectedIndex = 1;
            }
            else cbxPhongBan.SelectedIndex = 0;

            cbxChucVu.Items.Add(StaticPool.language != "en-US" ? "TẤT CẢ" : "---ALL---");
            if (AppState.configs.dsChucVu.Count > 0)
            {
                for (int i = 0; i < AppState.configs.dsChucVu.Count; i++)
                {
                    if (AppState.configs.dsChucVu[i] != "")
                        cbxChucVu.Items.Add(AppState.configs.dsChucVu[i]);
                }
            }
            cbxChucVu.SelectedIndex = 0;

            if (isChonNhanVien)
            {
                panelTacVu.Visible = false;
                lblChonMatThe.Visible = true;
                lblChonMatThe.Text = StaticPool.language != "en-US" ? "Nhấp đúp để chọn đối tượng" : "Double-click to select a face";
                colEdit.Visible = colDelete.Visible = false;
            }

            isHienBaoCaoKhiMoLen = true;

            btnFind_Click(null, null);
        }
        #endregion

        #region add
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (AccessManager.currentUser.Has("employee.create"))
            {
                frmChiTietNguoiCB frm = new frmChiTietNguoiCB();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (EmployeeService.AddNhanVien(frm.ThongTinNhanVien))
                    {
                        hienNhanVienMoiThem(frm.ThongTinNhanVien);
                        isCoThayDoi = true;
                    }
                }
            }
        }
        #endregion

        #region edit
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("employee.update"))
                {
                    if (dataGridView.RowCount > 0)
                    {
                        NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(Convert.ToInt32(dataGridView.CurrentRow.Cells["IDColumn"].Value.ToString()));
                        if (nhanVien != null)
                        {
                            frmChiTietNguoiCB frm = new frmChiTietNguoiCB();
                            frm.ThongTinNhanVien = nhanVien;
                            frm.listFileAnhBoSungNhanh = listFileAnhBoSungNhanh;
                            frm.fileAnhBoSungNhanh = fileAnhBoSungNhanh;

                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                if (EmployeeService.EditNhanVien(frm.ThongTinNhanVien))
                                {
                                    hienNhanVienSua(frm.ThongTinNhanVien, dataGridView.CurrentRow);
                                    isCoThayDoi = true;
                                }
                            }
                        }
                        else
                            MessageBox.Show("a");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }
        #endregion

        #region delete
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (AccessManager.currentUser.Has("employee.delete"))
            {
                if (dataGridView.RowCount > 0)
                {
                    string thongBao = StaticPool.language != "en-US" ? "Bạn có chắc xoá thông tin này?" : "Are you sure to delete this face?";
                    if (dataGridView.SelectedRows.Count > 1)
                        thongBao = StaticPool.language != "en-US" ? "Bạn có chắc xoá thông tin của " + dataGridView.SelectedRows.Count + " đối tượng này?" : "Are you sure to delete these " + dataGridView.SelectedRows.Count + " faces?";
                    frmQuestion frmQ = new frmQuestion();
                    frmQ.Message = thongBao;
                    if (frmQ.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(Convert.ToInt32(row.Cells["IDColumn"].Value.ToString()));
                    
                            if (nhanVien != null)
                            {
                                if (EmployeeService.DeleteNhanVien(nhanVien))
                                {
                                    dataGridView.Rows.RemoveAt(row.Index);
                                    picAnhKM.Image = null;
                                    isCoThayDoi = true;
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region close
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region data grid view event

        // Chỉ nạp ảnh của dòng đang chọn; các dòng khác để ô trống. Ảnh vừa 56x56, giữ nguyên trong ô.
        void NapAnhKhuonMat(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridView.RowCount) return;
            DataGridViewRow row = dataGridView.Rows[rowIndex];
            object path = row.Cells["FileAnhChinhColumn"].Value;
            if (path == null || path == DBNull.Value || string.IsNullOrWhiteSpace(path.ToString())) return;
            Image anh = null;
            try { anh = STM_AnNinh.Core.Reports.ReportImages.LoadThumbnail(path.ToString(), 56, 56); }
            catch { anh = null; }
            row.Cells["colAnh"].Value = anh;
        }

        private void dataGridView_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null) NapAnhKhuonMat(dataGridView.CurrentRow.Index);
        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dataGridView.Columns[e.ColumnIndex] is DataGridViewImageColumn))
            {
                if (isChonNhanVien)
                {
                    int idTheVip = Convert.ToInt32(dataGridView.CurrentRow.Cells["IDColumn"].Value.ToString());
                    nhanVien = EmployeeService.nhanViens.GetNhanVienByID(idTheVip);
                    if (nhanVien != null)
                        this.DialogResult = DialogResult.OK;
                }
                else
                    btnEdit_Click(null, null);
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                string col = e.ColumnIndex >= 0 ? dataGridView.Columns[e.ColumnIndex].Name : "";
                if (col == "colEdit" || col == "colDelete")
                {
                    dataGridView.ClearSelection();
                    dataGridView.Rows[e.RowIndex].Selected = true;
                    dataGridView.CurrentCell = dataGridView[0, e.RowIndex];
                    UpdateStatus();
                    if (col == "colEdit" && btnEdit.Enabled) btnEdit_Click(null, null);
                    else if (col == "colDelete" && btnDelete.Enabled) btnDelete_Click(null, null);
                    return;
                }
                UpdateStatus();
            }
        }
        #endregion

        #region update status
        private void UpdateStatus()
        {
            btnAdd.Enabled = AccessManager.currentUser.Has("employee.create");
            btnImportFromExcels.Enabled = AccessManager.currentUser.Has("employee.create");

            if (dataGridView.RowCount > 0)
            {
                btnEdit.Enabled = btnDoiTenNhom.Enabled = AccessManager.currentUser.Has("employee.update");
                btnDelete.Enabled = AccessManager.currentUser.Has("employee.delete");
                btnExcel.Enabled = true;
                if (dataGridView.CurrentRow != null)
                {
                    string path = "";
                        path = dataGridView.CurrentRow.Cells["FileAnhChinhColumn"].Value.ToString();
                    ImageService.LoadAnh(path, picAnhKM);
                }
                else
                    picAnhKM.Image = null;
            }
            else
            {
                btnEdit.Enabled = btnDoiTenNhom.Enabled = false;
                btnDelete.Enabled = false;
                btnExcel.Enabled = false;
                picAnhKM.Image = null;
            }
        }
        #endregion

        #region import from excels
        private void btnImportFromExcels_Click(object sender, EventArgs e)
        {
            ////frmImportDSNV frm = new frmImportDSNV();
            ////frm.isDSNhanVien = true;
        }
        #endregion

        #region export to excels
        private async void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentFilter == null) return;
                // tìm lại lúc xuất: lưới chỉ chứa trang đang xem, currentDataTable không theo các lần thêm / sửa / xóa
                DataTable data = AppState.Database.Try(() => AppState.configs.Repo.Employees.Search(currentFilter), (DataTable)null);
                if (data == null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Không đọc được dữ liệu để xuất." : "Could not read the data to export.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var table = ReportTemplate.WatchlistFaces(data, new Dictionary<ReportField, string>
                {
                    { ReportField.Name, "full_name" },
                    { ReportField.BirthYear, "birth_year" },
                    { ReportField.Alias, "alias" },
                    { ReportField.Group, "group_name" },
                    { ReportField.Case, "case_name" },
                    { ReportField.AlertUnit, "alert_unit" },
                    { ReportField.Note, "note" }
                }, new Dictionary<ReportField, string>
                {
                    { ReportField.Name, currentFilter.FullName },
                    { ReportField.BirthYear, currentFilter.BirthYear },
                    { ReportField.Alias, currentFilter.Alias },
                    { ReportField.Group, currentFilter.Group },
                    { ReportField.Case, currentFilter.CaseName },
                    { ReportField.AlertUnit, currentFilter.AlertUnit },
                    { ReportField.Note, currentFilter.Note }
                });
                await ReportExport.SaveEventList(this, ExportFormat.Excel,
                    StaticPool.language != "en-US" ? "DanhSachKhuonMat" : "WatchlistFaces", table.Rows.Count, _ => table);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi xuất danh sách khuôn mặt", ex);
                MessageBox.Show(UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region print preview
        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                PrintDGV.PrintTitle = StaticPool.language != "en-US" ? "DANH SÁCH QUẢN LÝ ĐỐI TƯỢNG" : "WATCHLIST";
                PrintDGV.PrintTitleDetail1 = printTitle1;
                PrintDGV.PrintTitleDetail2 = printTitle2;
                PrintDGV.CompanyAddress = AppState.configs.companyAddressReport;
                PrintDGV.CompanyName = AppState.configs.companyNameReport;
                PrintDGV.IsLandscape = true;
                PrintDGV.FitToPageWidth = true;
                PrintDGV.HeaderHeight = 50;
                PrintDGV.DisplayPrintOption = true;
                PrintDGV.PrintDateTime = true;
                PrintDGV.PrintNotice = true;
                PrintDGV.Print(dataGridView);
            }
        }
        #endregion

        #region form closing
        private void frmRegisterMonthlyTickets_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
        #endregion

        private int tongsoBanGhi = 0;
        private EmployeeFilter currentFilter = null;
        private DataTable currentDataTable = new DataTable();
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {           
                if (isHienBaoCaoKhiMoLen)
                {
                    dataGridView.Rows.Clear();
                    picAnhKM.Image = null;
                    currentDataTable.Clear();
                    var filter = new EmployeeFilter();
                    #region bộ lọc
                    if (cbxNhom.SelectedIndex > 0) filter.Group = cbxNhom.Text;
                    filter.FullName = txtHoTen.Text;
                    filter.BirthYear = txtNamSinh.Text;
                    filter.Status = 0;   // 0 tất cả (1 bình thường, 2 bị khóa)
                    #endregion

                    currentFilter = filter;

                    tongsoBanGhi = 0;
                    toolStripPaging.Enabled = false;
                    currentDataTable = new DataTable();

                    tongsoBanGhi = AppState.Database.Try(() => AppState.configs.Repo.Employees.Count(currentFilter), 0);

                    if (tongsoBanGhi > 0)
                    {
                        toolStripPaging.Enabled = true;
                        pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));

                        currentDataTable = AppState.Database.Try(() => AppState.configs.Repo.Employees.Search(currentFilter), (DataTable)null);
                        if (currentDataTable == null)
                            currentDataTable = new DataTable();

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (tongsoBanGhi > 0)
                        {
                            pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        }
                        UiHelper.SetControlPropertyValue(lblNumberRecord, "Text", tongsoBanGhi.ToString("n0"));

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (dataGridView.RowCount == 0)
                        {
                            currentPage = 1;
                            refreshPagination();
                            rebindGridForPageChange();
                        }
                        picLoading.Visible = false;
                    }

                    lblNumberRecord.Text = tongsoBanGhi.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnFind_Click", ex);
            }
        }

        private void hienNhanVienMoiThem(NhanVien nhanVien)
        {
            try
            {
                string trangThai = "";
                if (nhanVien.IsKhoaNhanVien)
                    trangThai = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";

                string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                if (nhanVien.GioiTinh == 0)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Chưa xác định" : "None";
                }
                else if (nhanVien.GioiTinh == 1)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                }
                else if (nhanVien.GioiTinh == 2)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                }

                string lichMoCuaString = StaticPool.language != "en-US" ? "Lịch chung" : "Common";
                if (nhanVien.IDLichMoCua == -1)
                    lichMoCuaString = StaticPool.language != "en-US" ? "Lịch chung" : "Common";
                else
                {
                    LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByID(nhanVien.IDLichMoCua);
                    if (lichMoCua != null)
                    {
                        lichMoCuaString = lichMoCua.TenLich;
                    }
                }

                dataGridView.Rows.Add(dataGridView.RowCount + 1, nhanVien.ID, null, nhanVien.HoTen, nhanVien.BienSo, nhanVien.NamSinh, nhanVien.BietDanh, nhanVien.VuViec, nhanVien.DonViCanCanhBao, nhanVien.DienThoai, nhanVien.MaSoNhanVien, gioiTinh, nhanVien.ChucVu, nhanVien.PhongBan, lichMoCuaString, nhanVien.DiaChi, trangThai, nhanVien.ADAcount, nhanVien.GhiChu, nhanVien.FileAnhKhuonMatChinh, nhanVien.Nhom);
                NapAnhKhuonMat(dataGridView.RowCount - 1);

                if (trangThai != "")
                    dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.DarkGray;

                dataGridView.CurrentCell = dataGridView[0, dataGridView.RowCount - 1];
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong hienNhanVienMoiThem", ex);
            }
        }

        private void hienNhanVienSua(NhanVien nhanVien, DataGridViewRow row)
        {
            try
            {
                string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                if (nhanVien.GioiTinh == 0)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Chưa xác định" : "None";
                }
                else if (nhanVien.GioiTinh == 1)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                }
                else if (nhanVien.GioiTinh == 2)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                }

                row.Cells["HoTenColumn"].Value = nhanVien.HoTen;
                row.Cells["BienSoColumn"].Value = nhanVien.BienSo;
                row.Cells["DienThoaiColumn"].Value = nhanVien.DienThoai;
                row.Cells["MaSoNhanVienColumn"].Value = nhanVien.MaSoNhanVien;
                row.Cells["GioiTinhColumn"].Value = gioiTinh;
                row.Cells["ChucVuColumn"].Value = nhanVien.ChucVu;
                row.Cells["PhongBanColumn"].Value = nhanVien.PhongBan;
                row.Cells["DiaChiColumn"].Value = nhanVien.DiaChi;
                row.Cells["NhomColumn"].Value = nhanVien.Nhom;
                row.Cells["NamSinhColumn"].Value = nhanVien.NamSinh;
                row.Cells["BietDanhColumn"].Value = nhanVien.BietDanh;
                row.Cells["VuViecColumn"].Value = nhanVien.VuViec;
                row.Cells["DonViCanCanhBaoColumn"].Value = nhanVien.DonViCanCanhBao;

                if (nhanVien.IsKhoaNhanVien)
                {
                    row.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";
                }
                else
                {
                    row.Cells["TrangThaiColumn"].Value = "";
                }
                row.Cells["ADAcountColumn"].Value = nhanVien.ADAcount;
                row.Cells["GhiChuColumn"].Value = nhanVien.GhiChu;
                row.Cells["FileAnhChinhColumn"].Value = nhanVien.FileAnhKhuonMatChinh;
                NapAnhKhuonMat(row.Index);

                if (nhanVien.IsKhoaNhanVien)
                    row.DefaultCellStyle.BackColor = Color.DarkGray;

                if (nhanVien.IDLichMoCua == -1)
                    row.Cells["LichMoCuaColumn"].Value = StaticPool.language != "en-US" ? "Lịch chung" : "Common";
                else
                {
                    LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByID(nhanVien.IDLichMoCua);
                    if (lichMoCua != null)
                    {
                        row.Cells["LichMoCuaColumn"].Value = lichMoCua.TenLich;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong hienNhanVienSua", ex);
            }
        }

        private void cbxPhongBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnFind_Click(null, null);
        }

        private void cbxChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnFind_Click(null, null);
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
                    if (i >= currentDataTable.Rows.Count)
                        break;

                    DataRow dtr = currentDataTable.Rows[i];
                    string trangThai = "";
                    if (Convert.ToBoolean(dtr["is_locked"].ToString()))
                        trangThai = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";
                    string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                    if (Convert.ToInt16(dtr["gender"].ToString()) == 0)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Chưa xác định" : "None";
                    }
                    else if(Convert.ToInt16(dtr["gender"].ToString()) == 1)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                    }
                    else if (Convert.ToInt16(dtr["gender"].ToString()) == 2)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                    }

                    string lichMoCuaString = "Lịch chung";
                    if (dtr["door_schedule_id"].ToString() != "-1")
                    {
                        LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByID(Convert.ToInt32(dtr["door_schedule_id"].ToString()));
                        if (lichMoCua != null)
                            lichMoCuaString = lichMoCua.TenLich;
                    }
                    string namSinh = dtr["birth_year"].ToString();
                    string bietDanh = dtr["alias"].ToString();
                    string vuViec = dtr["case_name"].ToString();
                    string donViCanCanhBao = dtr["alert_unit"].ToString();
                    string tenNhom = dtr["group_name"].ToString();
                    dataGridView.Rows.Add((i+1).ToString(), dtr["id"].ToString(), null, dtr["full_name"].ToString(), dtr["plate_number"].ToString(), namSinh, bietDanh, vuViec, donViCanCanhBao, dtr["phone"].ToString(), dtr["employee_code"].ToString(), gioiTinh, dtr["position"].ToString(), dtr["department"].ToString(), lichMoCuaString, dtr["address"].ToString(), trangThai, dtr["ad_account"].ToString(), dtr["note"].ToString(), dtr["main_face_image_file"].ToString(), tenNhom);
                    NapAnhKhuonMat(dataGridView.RowCount - 1);

                    if (Convert.ToBoolean(dtr["is_locked"].ToString()))
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.DarkGray;
                }
                dataGridView.CurrentCell = null;   // không tô xanh dòng đầu sau khi nạp
                dataGridView.ClearSelection();
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong rebindGridForPageChange", ex);
            }
        }

        //Method that handles the pagination button clicks
        private void ToolStripButtonClick(object sender, EventArgs e)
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

            AppTheme.MarkCurrentPage(toolStripPaging, currentPage);
            toolStripPaging.Visible = pagesCount > 1 && AppState.configs.soBanGhiPhanTrang < 10000000;
        }

        private void timerTaiDuLieu_Tick(object sender, EventArgs e)
        {
        }

        private void taiDuLieuTuSQL_Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    if (currentFilter != null)
                    {
                        currentDataTable = AppState.Database.Try(() => AppState.configs.Repo.Employees.Search(currentFilter), (DataTable)null);
                        if (currentDataTable == null)
                            currentDataTable = new DataTable();

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (tongsoBanGhi > 0)
                        {
                            pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        }
                        UiHelper.SetControlPropertyValue(lblNumberRecord, "Text", tongsoBanGhi.ToString("n0"));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void taiDuLieuTuSQL_Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                tongsoBanGhi = currentDataTable.Rows.Count;
                if (dataGridView.RowCount == 0)
                {
                    currentPage = 1;
                    refreshPagination();
                    rebindGridForPageChange();
                }
                picLoading.Visible = false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong taiDuLieuTuSQL_Worker_RunWorkerCompleted", ex);
            }
        }

        private void lblTieuDe_DoubleClick(object sender, EventArgs e)
        {
            if(AppState.configs.ipMayTinh == Configuration.IPMayChu)
                btnDongBoElastic.Visible = !btnDongBoElastic.Visible;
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
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnKhoaNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("employee.update"))
                {
                    string tieuDe = (StaticPool.language != "en-US" ? "MỞ/KHOÁ THÔNG TIN " : "LOCK/UNLOCK ") + dataGridView.CurrentRow.Cells["HoTenColumn"].Value.ToString();
                    if (dataGridView.SelectedRows.Count > 1)
                    {
                        tieuDe = StaticPool.language != "en-US" ? "MỞ/KHOÁ THÔNG TIN HÀNG LOẠT" : "LOCK/UNLOCK ALL";
                    }

                    int soNhanVienThayDoi = 0;
                    frmMoKhoaNhanVien frm = new frmMoKhoaNhanVien();
                    frm.DatTieuDe = tieuDe;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(Convert.ToInt32(dtr.Cells["IDColumn"].Value.ToString()));

                            nhanVien.IsKhoaNhanVien = frm.IsKhoaNhanVien;
                            if (EmployeeService.EditNhanVien(nhanVien))
                            {
                                if (nhanVien.IsKhoaNhanVien)
                                {
                                    dtr.DefaultCellStyle.BackColor = Color.DarkGray;
                                    dtr.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";
                                }
                                else
                                {
                                    dtr.DefaultCellStyle.BackColor = Color.White;
                                    dtr.Cells["TrangThaiColumn"].Value = "";
                                }
                            }
                            soNhanVienThayDoi++;
                        }
                        isCoThayDoi = true;

                        if (soNhanVienThayDoi > 1)
                        {
                            frmMessage frmM = new frmMessage();
                            frmM.Message = StaticPool.language != "en-US" ? "BẠN VỪA THAY ĐỔI TRẠNG THÁI CHO " + soNhanVienThayDoi.ToString("n0") + " ĐỐI TƯỢNG." : "YOU HAVE CHANGED THE STATUS FOR " + soNhanVienThayDoi.ToString("n0") + " OBJECTS.";
                            frmM.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnKhoaNhanVien_Click", ex);
            }
        }

        private void btnGioiHanMoCua_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("employee.update"))
                {
                    string tieuDe = StaticPool.language != "en-US" ? "GIỚI HẠN MỞ CỬA ĐỐI TƯỢNG " : "Opening Limit of " + dataGridView.CurrentRow.Cells["HoTenColumn"].Value.ToString();
                    if (dataGridView.SelectedRows.Count > 1)
                    {
                        tieuDe = StaticPool.language != "en-US" ? "GIỚI HẠN MỞ CỬA ĐỐI TƯỢNG HÀNG LOẠT" : "Opening Time Limit for All Objects";
                    }

                    int soNhanVienThayDoi = 0;
                    frmChonCamMoCua frm = new frmChonCamMoCua();
                    frm.HienTatCaCamera = true;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(Convert.ToInt32(dtr.Cells["IDColumn"].Value.ToString()));
                           
                            if (frm.IsTatCaCamera)
                            {
                                nhanVien.IsGioiHanMoCua = false;
                                nhanVien.ListIndexCameraMoCua = "";
                            }
                            else
                            {
                                nhanVien.ListIndexCameraMoCua = frm.ListIndexCameraMoCua;
                                nhanVien.IsGioiHanMoCua = true;                                
                            }

                            if (EmployeeService.EditNhanVien(nhanVien))
                            {
                                if (nhanVien.IsKhoaNhanVien)
                                    dtr.DefaultCellStyle.BackColor = Color.DarkGray;
                                else
                                    dtr.DefaultCellStyle.BackColor = Color.White;
                            }
                            soNhanVienThayDoi++;
                        }
                        isCoThayDoi = true;

                        if (soNhanVienThayDoi > 1)
                        {
                            frmMessage frmM = new frmMessage();
                            frmM.Message = StaticPool.language != "en-US" ? "BẠN VỪA GIỚI HẠN MỞ CỬA CHO " + soNhanVienThayDoi.ToString("n0") + " ĐỐI TƯỢNG." : "YOU HAVE JUST LIMITED THE OPEN DOOR TO " + soNhanVienThayDoi.ToString("n0") + " OBJECTS.";
                            frmM.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnGioiHanMoCua_Click", ex);
            }
        }

        private void btnChonLichMoCua_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("employee.update"))
                {
                    frmChonLichMoCua frm = new frmChonLichMoCua();

                    string tieuDe = "CHỌN LỊCH MỞ CỬA ĐỐI TƯỢNG " + dataGridView.CurrentRow.Cells["HoTenColumn"].Value.ToString();
                    if (dataGridView.SelectedRows.Count > 1)
                    {
                        tieuDe = "CHỌN LỊCH MỞ CỬA ĐỐI TƯỢNG HÀNG LOẠT";
                    }
                    else
                    {
                        if (dataGridView.CurrentRow.Cells["LichMoCuaColumn"].Value.ToString() != "Lịch chung")
                        {
                            LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByTenLich(dataGridView.CurrentRow.Cells["LichMoCuaColumn"].Value.ToString());
                            if (lichMoCua != null)
                                frm.IDLichMoCua = lichMoCua.ID;
                        }
                    }
                    int soNhanVienThayDoi = 0;
                   
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(Convert.ToInt32(dtr.Cells["IDColumn"].Value.ToString()));

                            nhanVien.IDLichMoCua = frm.IDLichMoCua;

                            if (EmployeeService.EditNhanVien(nhanVien))
                            {
                                if (nhanVien.IDLichMoCua == -1)
                                    dtr.Cells["LichMoCuaColumn"].Value = "Lịch chung";
                                else
                                {
                                    LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByID(nhanVien.IDLichMoCua);
                                    if (lichMoCua != null)
                                    {
                                        dtr.Cells["LichMoCuaColumn"].Value = lichMoCua.TenLich;
                                    }
                                }
                            }
                            soNhanVienThayDoi++;
                        }
                        isCoThayDoi = true;

                        if (soNhanVienThayDoi > 1)
                        {
                            frmMessage frmM = new frmMessage();
                            frmM.Message = "BẠN VỪA LỊCH MỞ CỬA CHO " + soNhanVienThayDoi.ToString("n0") + " ĐỐI TƯỢNG.";
                            frmM.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnChonLichMoCua_Click", ex);
            }
        }

        private void label4_DoubleClick(object sender, EventArgs e)
        {
            btnCopyAnhDangKyC.Visible = !btnCopyAnhDangKyC.Visible;
            btnCopyAnhDangKyE.Visible = !btnCopyAnhDangKyE.Visible;
        }

        private void btnCopyAnhDangKy_Click(object sender, EventArgs e)
        {
            copyAnh("C");
        }

        private void btnCopyAnhDangKyE_Click(object sender, EventArgs e)
        {
            copyAnh("E");
        }

        private void copyAnh(string tenOCung)
        {
            try
            {
                if (AccessManager.Can("report.export"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn muốn copy ảnh đăng ký sang ổ " + tenOCung + " của các đối tượng vừa chọn" : "Do you want to copy the registration image to drive " + tenOCung + " of the objects you just selected";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            Int64 idNhanVien = Convert.ToInt64(dtr.Cells["IDColumn"].Value.ToString());
                            NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(idNhanVien);
                            if (nhanVien != null)
                            {
                                for (int j = 0; j < nhanVien.ThongTinKhuonMat.Count; j++)
                                {
                                    string fileGoc = nhanVien.ThongTinKhuonMat[j].fileAnh;
                                    if (fileGoc != "")
                                    {
                                        string fileMoi = tenOCung + fileGoc.Substring(1);

                                        //D:\DuLieuAnh\AnhDangKy\2019_Thang_07\19_07_2019\KM_14_44_29_PM_KhuonMat.jpg
                                        if (!fileMoi.Contains("AnhDangKy"))
                                        {
                                            int indexThang = fileMoi.IndexOf("_Thang_");
                                            fileMoi = fileMoi.Substring(0, indexThang - 4) + "AnhDangKy" + fileMoi.Substring(indexThang - 5);
                                        }
                                        //tạo thư mục
                                        Directory.CreateDirectory(Path.GetDirectoryName(fileMoi));

                                        if (File.Exists(fileGoc))
                                            File.Copy(fileGoc, fileMoi, true);
                                        if (File.Exists(fileGoc + "KM.jpg"))
                                            File.Copy(fileGoc + "KM.jpg", fileMoi + "KM.jpg", true);
                                        if (File.Exists(fileGoc + "DacDiem"))
                                            File.Copy(fileGoc + "DacDiem", fileMoi + "DacDiem", true);

                                        nhanVien.ThongTinKhuonMat[j].fileAnh = fileMoi;
                                    }
                                }

                                string fileAnhKMChinhMoi = tenOCung + nhanVien.FileAnhKhuonMatChinh.Substring(1);
                                if (fileAnhKMChinhMoi != "" && !fileAnhKMChinhMoi.Contains("AnhDangKy"))
                                {
                                    int indexThang = fileAnhKMChinhMoi.IndexOf("_Thang_");
                                    fileAnhKMChinhMoi = fileAnhKMChinhMoi.Substring(0, indexThang - 4) + "AnhDangKy" + fileAnhKMChinhMoi.Substring(indexThang - 5);
                                }
                                string stringUpdate = JsonConvert.SerializeObject(nhanVien.ThongTinKhuonMat, Formatting.Indented);
                                AppState.Database.Try(() => AppState.configs.Repo.Employees.SetFaceInfo(nhanVien.ID, stringUpdate, fileAnhKMChinhMoi));
                            }
                        }
                        frmMessage frmM = new frmMessage();
                        frmM.Message = StaticPool.language != "en-US" ? "Đã xong" : "Done";
                        frmM.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    DialogResult result = fbd.ShowDialog();

                    if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                    {
                        string folderChonLuu = fbd.SelectedPath;

                        if (AccessManager.Can("report.export"))
                        {
                            frmQuestion frm = new frmQuestion();
                            frm.Message = StaticPool.language != "en-US" ? "Bạn muốn copy ảnh đăng ký của các đối tượng vừa chọn" : "Do you want to copy the registration images of the objects you just selected?";
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                                {
                                    string soThuTu = dtr.Cells["SttColumn"].Value.ToString();
                                    Int64 idNhanVien = Convert.ToInt64(dtr.Cells["IDColumn"].Value.ToString());
                                    NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(idNhanVien);
                                    if (nhanVien != null)
                                    {
                                        for (int j = 0; j < nhanVien.ThongTinKhuonMat.Count; j++)
                                        {
                                            string fileGoc = nhanVien.ThongTinKhuonMat[j].fileAnh;
                                            if (fileGoc != "")
                                            {
                                                string fileMoi = folderChonLuu + "\\" + soThuTu + "\\" + (j+1).ToString() + ".jpg";

                                                ////D:\DuLieuAnh\AnhDangKy\2019_Thang_07\19_07_2019\KM_14_44_29_PM_KhuonMat.jpg
                                                //tạo thư mục
                                                Directory.CreateDirectory(Path.GetDirectoryName(fileMoi));

                                                if (File.Exists(fileGoc))
                                                    File.Copy(fileGoc, fileMoi, true);

                                                nhanVien.ThongTinKhuonMat[j].fileAnh = fileMoi;
                                            }
                                        }

                                        ////MessageBox.Show("chinh: " + fileAnhKMChinhMoi);
                                    }
                                }
                                frmMessage frmM = new frmMessage();
                                frmM.Message = StaticPool.language != "en-US" ? "Đã xong" : "Done";
                                frmM.ShowDialog();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnDongBoElastic_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm2 = new frmQuestion();
                frm2.Message = StaticPool.language != "en-US" ? "Chức năng này chỉ chạy đúng trên máy xử lý AI Khuôn Mặt, các máy Client sẽ gây ra lỗi ?" : "This function only runs properly on AI Face processing machines, Client machines will cause errors";
                if (frm2.ShowDialog() == DialogResult.OK)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đồng bộ dữ liệu vào database ElasticSearch ?" : "Do you want to synchronize data into the ElasticSearch database?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        picLoading.Visible = true;
                        //xoa bang tbldoituong trong elastic
                        if (EmployeeService.XoaAllFaceDangKyElastic())
                        {
                            Task.Run(() => DongBoDuLieuDoiTuongVaoElastic());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnDongBoElastic_Click", ex);
            }
        }

        private void DongBoDuLieuDoiTuongVaoElastic()
        {
            try
            {
                int countNhanVien = 0;
                int countFileAnh = 0;
                DataTable dt = AppState.Database.Try(() => AppState.configs.Repo.Employees.GetFaceInfoForSync(), (DataTable)null);
                if(dt != null && dt.Rows.Count > 0)
                {
                    countNhanVien = dt.Rows.Count;
                    foreach (DataRow dtr in dt.Rows)
                    {
                        string iddoituong = dtr["id"].ToString();
                        string tendoituong = dtr["full_name"].ToString();
                        string thongtinkhuonmat = dtr["face_info_json"].ToString();
                        if(thongtinkhuonmat != "")
                        {
                            List<JsonAnhKhuonMat> listTTKMs = JsonConvert.DeserializeObject<List<JsonAnhKhuonMat>>(thongtinkhuonmat);
                            for (int i = 0; i < listTTKMs.Count; i++)
                            {
                                string fileanh = listTTKMs[i].fileAnh;
                                if (fileanh != "" && File.Exists(fileanh + "DacDiemAI"))
                                {
                                    AppLog.Add(LogType.Info, LogModule.UI, "Dongbo ES: DacDiemAI", data: new { fileanh = fileanh });
                                    countFileAnh++;
                                    EmployeeService.ThemDuLieuDoiTuongVaoElastic(fileanh, iddoituong, tendoituong);
                                }
                            }
                        }
                    }         
                }
                UiHelper.SetControlPropertyValue(picLoading, "Visible", false);
                UiHelper.SetControlPropertyValue(lblTieuDe, "Text", StaticPool.language != "en-US" ? "Quản lý danh sách đối tượng (đồng bộ " : "Done: " + countNhanVien.ToString() + StaticPool.language != "en-US" ? " đối tượng và " : "objects and " + countFileAnh.ToString() + StaticPool.language != "en-US" ? " file ảnh)" : " face images)");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DongBoDuLieuDoiTuongVaoElastic", ex);
            }
        }

        private void btnDoiTenNhom_Click(object sender, EventArgs e)
        {
            try
            {
                if (!AccessManager.currentUser.Has("employee.update")) return;
                bool en = StaticPool.language == "en-US";
                var rows = dataGridView.SelectedRows.Cast<DataGridViewRow>().ToList();
                if (rows.Count == 0)
                {
                    frmMessage frmChon = new frmMessage();
                    frmChon.Message = en ? "Select the rows first (hold Ctrl or Shift to select several)" : "Chọn đối tượng trước (giữ Ctrl hoặc Shift để chọn nhiều)";
                    frmChon.ShowDialog();
                    return;
                }

                bool many = rows.Count > 1;
                frmDoiTenNhom frm = new frmDoiTenNhom();
                frm.DatTieuDe = many
                    ? (en ? "CHANGE GROUP OF " + rows.Count + " PEOPLE" : "ĐỔI NHÓM CỦA " + rows.Count + " ĐỐI TƯỢNG")
                    : (en ? "CHANGE GROUP: " : "ĐỔI NHÓM CỦA ") + rows[0].Cells["HoTenColumn"].Value;
                frm.TenNhomCu = many ? "" : Convert.ToString(rows[0].Cells["NhomColumn"].Value);
                if (frm.ShowDialog() != DialogResult.OK || frm.TenNhomMoi == "") return;

                int done = 0;
                foreach (DataGridViewRow row in rows)
                {
                    int id = Convert.ToInt32(row.Cells["IDColumn"].Value);
                    NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(id)
                        ?? new NhanVien { ID = id, HoTen = Convert.ToString(row.Cells["HoTenColumn"].Value) };
                    nhanVien.Nhom = frm.TenNhomMoi;
                    if (!EmployeeService.EditNhomNhanVien(nhanVien)) continue;
                    row.Cells["NhomColumn"].Value = frm.TenNhomMoi;
                    done++;
                }
                if (done > 0)
                    AppState.configs.UpdateCapNhapThongTin();

                frmMessage frmM = new frmMessage();
                frmM.Message = done == rows.Count ? (en ? "Done" : "Đã xong")
                    : (en ? "Updated " + done + "/" + rows.Count : "Chỉ cập nhật được " + done + "/" + rows.Count);
                frmM.ShowDialog();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnDoiTenNhom_Click", ex);
            }
        }
    }
}