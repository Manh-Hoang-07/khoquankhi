using STM_KhaiThac_AnNinh.Forms.Records.Sites;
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
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;

namespace STM_KhaiThac_AnNinh.Forms.Employees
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
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền

            bool en = StaticPool.language == "en-US";
            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, en ? "Edit" : "Sửa");
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, en ? "Delete" : "Xóa");
            AppTheme.EnableActionColumns(dataGridView);
            // Danh sách chỉ hiện STT, Ảnh, Vụ việc, Tên nhóm, Ghi chú và các nút thao tác (cột khác vẫn giữ để tra cứu).
            foreach (DataGridViewColumn c in new[] { HoTenColumn, BienSoColumn, NamSinhColumn, BietDanhColumn, DonViCanCanhBaoColumn, DienThoaiColumn, MaSoNhanVienColumn, GioiTinhColumn, ChucVuColumn, PhongBanColumn, LichMoCuaColumn, DiaChiColumn, TrangThaiColumn, ADAcountColumn }) c.Visible = false;
            colAnh.Visible = true;
            dataGridView.CurrentCellChanged += dataGridView_CurrentCellChanged;
            AppTheme.StylePaging(toolStripPaging);
            if (en)
            {
                Text = "Watchlist faces";
                lblTieuDe.Text = "Search filters";
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtHoTen, "Full name");
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtNamSinh, "Year of birth");
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtBietDanh, "Alias");
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtVuViec, "Case");
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtDonViCanCanhBao, "Alert unit");
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtDiaChi, "Address");
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtGhiChu, "Note");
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

        }

        #endregion

        #region form load
        private int currentPage = 1;
        int pagesCount = 1;
        int pageRows = 10;
        bool canEdit, canDelete;
        bool isHienBaoCaoKhiMoLen = false;
        public string fileAnhBoSungNhanh = "";
        public List<string> listFileAnhBoSungNhanh = new List<string>();
        public NhanVien nhanVien = new NhanVien();
        public bool isChonNhanVien = false;
        private void frmRegisterMonthlyTickets_Load(object sender, EventArgs e)
        {
            btnAdd.Enabled = AccessManager.currentUser.Has("employee.create");
            canEdit = AccessManager.currentUser.Has("employee.update");
            canDelete = AccessManager.currentUser.Has("employee.delete");
            btnDoiTenNhom.Enabled = canEdit;

            panelTacVu.Enabled = true;

            pageRows = AppState.configs.soBanGhiPhanTrang;

            dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang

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
            }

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
        private void EditSelected()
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
        private void DeleteSelected()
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
            try { anh = STM_KhaiThac_AnNinh.Core.Reports.ReportImages.LoadThumbnail(path.ToString(), 56, 56); }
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
                    EditSelected();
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
                    if (col == "colEdit" && canEdit) EditSelected();
                    else if (col == "colDelete" && canDelete) DeleteSelected();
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

            if (dataGridView.RowCount > 0)
            {
                canEdit = AccessManager.currentUser.Has("employee.update");
                canDelete = AccessManager.currentUser.Has("employee.delete");
                btnExcel.Enabled = true;
                btnDoiTenNhom.Enabled = canEdit;
                if (dataGridView.CurrentRow != null)
                {
                    string path = "";
                        path = dataGridView.CurrentRow.Cells["FileAnhChinhColumn"].Value.ToString();
                    ImageService.LoadAnh(path, picAnhKM, Configuration.IPMayChu);
                }
                else
                    picAnhKM.Image = null;
            }
            else
            {
                canEdit = false;
                canDelete = false;
                btnExcel.Enabled = false;
                btnDoiTenNhom.Enabled = false;
                picAnhKM.Image = null;
            }
        }
        #endregion




        #region import from excels
        #endregion

        #region export to excels
        private async void btnExcel_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            try
            {
                if (currentFilter == null) return;
                // tìm lại lúc xuất: lưới chỉ chứa trang đang xem, currentDataTable không theo các lần thêm / sửa / xóa
                DataTable data = AppState.Database.Try(() => AppState.configs.Repo.Reports.Employees(currentFilter), (DataTable)null);
                if (data == null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Không đọc được dữ liệu để xuất." : "Could not read the data to export.", Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var table = ReportTemplate.WatchlistFaces(data, new Dictionary<ReportField, string>
                {
                    { ReportField.Name, "HoTen" },
                    { ReportField.BirthYear, "NamSinh" },
                    { ReportField.Alias, "BietDanh" },
                    { ReportField.Group, "Nhom" },
                    { ReportField.Case, "VuViec" },
                    { ReportField.AlertUnit, "DonViCanCanhBao" },
                    { ReportField.Note, "GhiChu" }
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
                MessageBox.Show(UserError.Text(ex), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region print preview
        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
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
        private bool isStopTaiDuLieu = false;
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
                    #region commandDK
                    if (cbxNhom.SelectedIndex > 0)
                    {
                        filter.Group = cbxNhom.Text;
                    }

                    if (txtHoTen.Text != "")
                    {
                        filter.FullName = txtHoTen.Text;
                    }
                    if (txtNamSinh.Text != "")
                    {
                        filter.BirthYear = txtNamSinh.Text;
                    }
                    if (txtBietDanh.Text != "")
                    {
                        filter.Alias = txtBietDanh.Text;
                    }
                    if (txtVuViec.Text != "")
                    {
                        filter.CaseName = txtVuViec.Text;
                    }
                    if (txtDonViCanCanhBao.Text != "")
                    {
                        filter.AlertUnit = txtDonViCanCanhBao.Text;
                    }
                    if (txtGhiChu.Text != "")
                    {
                        filter.Note = txtGhiChu.Text;
                    }




                    filter.Status = 0;   // 0 tất cả (1 bình thường, 2 bị khóa)

                    if (txtDiaChi.Text != "")
                    {
                        filter.Address = txtDiaChi.Text;
                    }

                    
                    #endregion

                    currentFilter = filter;

                    isStopTaiDuLieu = true;
                    tongsoBanGhi = 0;
                    toolStripPaging.Enabled = false;
                    toolStripPaging.Visible = false;
                    currentDataTable = new DataTable();

                    long ob = AppState.Database.Try(() => (long)AppState.configs.Repo.Reports.EmployeeCount(currentFilter), 0L);
                    if (ob > 0)
                    {
                        tongsoBanGhi = Convert.ToInt32(ob);
                    }

                    if (tongsoBanGhi > 0)
                    {
                        toolStripPaging.Enabled = true;
                        pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        isStopTaiDuLieu = false;

                        currentDataTable = AppState.Database.Try(() => AppState.configs.Repo.Reports.Employees(currentFilter), (DataTable)null);

                        if (currentDataTable == null)
                            currentDataTable = new DataTable();

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (tongsoBanGhi > 0)
                        {
                            pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        }
                        UiHelper.SetControlPropertyValue(lblNumberRecord, "Text", CountText(tongsoBanGhi));

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (dataGridView.RowCount == 0)
                        {
                            currentPage = 1;
                            refreshPagination();
                            rebindGridForPageChange();
                        }
                        picLoading.Visible = false;
                    }

                    lblNumberRecord.Text = CountText(tongsoBanGhi);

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
                    if (i >= currentDataTable.Rows.Count)
                        break;

                    DataRow dtr = currentDataTable.Rows[i];
                    string trangThai = "";
                    if (Convert.ToBoolean(dtr["IsKhoaNhanVien"].ToString()))
                        trangThai = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";
                    string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                    if (Convert.ToInt16(dtr["GioiTinh"].ToString()) == 0)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Chưa xác định" : "None";
                    }
                    else if (Convert.ToInt16(dtr["GioiTinh"].ToString()) == 1)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                    }
                    else if (Convert.ToInt16(dtr["GioiTinh"].ToString()) == 2)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                    }

                    string lichMoCuaString = StaticPool.language != "en-US" ? "Lịch chung" : "Common";
                    if (dtr["IDLichMoCua"].ToString() != "-1")
                    {
                        LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByID(Convert.ToInt32(dtr["IDLichMoCua"].ToString()));
                        if (lichMoCua != null)
                            lichMoCuaString = lichMoCua.TenLich;
                    }
                    string namSinh = dtr["NamSinh"].ToString();
                    string bietDanh = dtr["BietDanh"].ToString();
                    string vuViec = dtr["VuViec"].ToString();
                    string donViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                    string tenNhom = dtr["Nhom"].ToString();
                    dataGridView.Rows.Add((i + 1).ToString(), dtr["ID"].ToString(), null, dtr["HoTen"].ToString(), dtr["BienSo"].ToString(), namSinh, bietDanh, vuViec, donViCanCanhBao, dtr["DienThoai"].ToString(), dtr["MaSoNhanVien"].ToString(), gioiTinh, dtr["ChucVu"].ToString(), dtr["PhongBan"].ToString(), lichMoCuaString, dtr["DiaChi"].ToString(), trangThai, dtr["ADAcount"].ToString(), dtr["GhiChu"].ToString(), dtr["FileAnhKhuonMatChinh"].ToString(), tenNhom);
                    NapAnhKhuonMat(dataGridView.RowCount - 1);

                    if (Convert.ToBoolean(dtr["IsKhoaNhanVien"].ToString()))
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.DarkGray;

                }
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong rebindGridForPageChangeCore", ex);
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

        static string CountText(int n)
        {
            return StaticPool.language == "en-US" ? "Total: " + n.ToString("n0") + " record(s)" : "Tổng số: " + n.ToString("n0") + " đối tượng";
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
                        currentDataTable = AppState.Database.Try(() => AppState.configs.Repo.Reports.Employees(currentFilter), (DataTable)null);

                        if (currentDataTable == null)
                            currentDataTable = new DataTable();

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (tongsoBanGhi > 0)
                        {
                            pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        }
                        UiHelper.SetControlPropertyValue(lblNumberRecord, "Text", CountText(tongsoBanGhi));
                        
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
                if (AccessManager.currentUser.Has("report.export"))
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

        private void DongBoDuLieuDoiTuongVaoElastic()
        {
            try
            {
                int countNhanVien = 0;
                int countFileAnh = 0;
                DataTable dt = AppState.Database.Try(() => AppState.configs.Repo.Reports.EmployeeFaceInfo(), (DataTable)null);
                if(dt != null && dt.Rows.Count > 0)
                {
                    countNhanVien = dt.Rows.Count;
                    foreach (DataRow dtr in dt.Rows)
                    {
                        string iddoituong = dtr["ID"].ToString();
                        string tendoituong = dtr["HoTen"].ToString();
                        string thongtinkhuonmat = dtr["ThongTinKhuonMat"].ToString();
                        if(thongtinkhuonmat != "")
                        {
                            List<JsonAnhKhuonMat> listTTKMs = JsonConvert.DeserializeObject<List<JsonAnhKhuonMat>>(thongtinkhuonmat);
                            for (int i = 0; i < listTTKMs.Count; i++)
                            {
                                string fileanh = listTTKMs[i].fileAnh;
                                if (fileanh != "" && File.Exists(fileanh + "DacDiemAI"))
                                {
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
                {
                    AppState.configs.UpdateCapNhapThongTin();
                    AppState.configs.isGuiLenhCapNhatThongTin = true;
                }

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