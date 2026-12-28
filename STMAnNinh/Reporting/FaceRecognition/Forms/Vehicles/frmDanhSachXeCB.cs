
using Nest;
using STM_Shared.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Controls.Dialogs;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;


namespace STM_KhaiThac_AnNinh.Forms.Vehicles
{
    public partial class frmDanhSachXeCB : Form
    {

        public bool isCoThayDoi = false;


        // display blacklist or speciallist
        private int checkStatus = 0; //0 la blacklist, 1 là speciallist
        public int CheckStatus
        {
            get { return checkStatus; }
            set { checkStatus = value; }
        }

        #region constructor
        public frmDanhSachXeCB()
        {
            InitializeComponent();
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền


            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, StaticPool.language != "en-US" ? "Sửa" : "Edit");
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, StaticPool.language != "en-US" ? "Xóa" : "Delete");
            AppTheme.EnableActionColumns(dataGridView1);
            // Danh sách chỉ hiện STT, Biển số, Loại xe, Ghi chú và các nút thao tác (ID/cột khác vẫn giữ để tra cứu).
            foreach (DataGridViewColumn c in new[] { VehicleColor, VehicleBrand, VehicleModel, VehicelGroup, OwnerCode, OwnerName, OwnerBirthday, OwnerSex, OwnerPhone, OwnerAddress, OwnerGroup, OwnerCompany, OwnerDeapartment, OwnerDetailInfo, Nhom, NgayPhatLenhTruyTim, DonViTruyTim, LyDoTruyTim, DonViCanCanhBao, BlackList, BlackListGroupName, WhiteList, WhiteListGroupName, Status, Description }) c.Visible = false;
            if (StaticPool.language == "en-US")
            {
                Text = "Vehicle / license plate list";
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtBienSo, "Search by license plate");
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtHoTen, "Search by owner name");
                btnFind.Text = "Search";
                btnAdd.Text = "Add plate";
                btnImportFromExcels.Text = "Import Excel";
                btnExcel.Text = "Export Excel";
                btnClose.Text = "Close";
                label6.Text = "Records:";
                btnFirst.Text = "« First";
                btnLast.Text = "Last »";
                PlateNumber.HeaderText = "License plate";
                VehicleType.HeaderText = "Vehicle type";
                VehicleColor.HeaderText = "Color";
                VehicleBrand.HeaderText = "Brand";
                VehicleModel.HeaderText = "Model";
                VehicelGroup.HeaderText = "Vehicle group";
                VehicleDetailInfo.HeaderText = "Note";
                OwnerName.HeaderText = "Owner name";
            }
            btnAdd.Enabled = canEdit = canDelete = true;
            AppTheme.StylePaging(toolStripPaging);
            panelFooter.Resize += (s, e) => CenterPaging();
        }

        static string CountText(int n)
        {
            return StaticPool.language == "en-US" ? "Total: " + n.ToString("n0") + " plate(s)" : "Tổng số: " + n.ToString("n0") + " biển số";
        }

        void CenterPaging()
        {
            toolStripPaging.Left = Math.Max(lblNumberRecord.Right + 16, (panelFooter.Width - toolStripPaging.Width) / 2);
            toolStripPaging.Top = (panelFooter.Height - toolStripPaging.Height) / 2;
        }


        #endregion

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmChiTietXeCB frm = new frmChiTietXeCB();
            if (checkStatus == 0)
                frm.IsXeBienSoDen = true;
            else frm.IsXeBienSoDen = false;
            Loop:
            if (frm.ShowDialog() == DialogResult.OK)
            { 
                Vehicle vehicleBlackList = VehicleService.vehicles.GetVehicleByPlateNumber(frm.PlateNumber);
       
                if (vehicleBlackList != null)
                {
                    if (vehicleBlackList.Status == 0)
                    {
                        MessageBox.Show(Lang.T("Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (vehicleBlackList.Status == 1)
                    {
                        MessageBox.Show(Lang.T("Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    goto Loop;
                }

                if (VehicleService.AddVehicle(frm.PlateNumber,
                                                frm.VehicleType,
                                                frm.VehicleColor,
                                                frm.VehicleBrand,
                                                frm.VehicleModel,
                                                frm.VehicleGroup,
                                                frm.VehicleDetailInfo,

                                                frm.OwnerCode,
                                                frm.OwnerName,
                                                frm.OwnerBirthday,
                                                frm.OwnerSex,
                                                frm.OwnerPhone,
                                                frm.OwnerAddress,
                                                frm.OwnerGroup,
                                                frm.OwnerCompany,
                                                frm.OwnerDepartment,
                                                frm.OwnerDetailInfo,

                                                frm.Nhom,
                                                frm.DatePhatLenhTruyTim,
                                                frm.DonViTruyTim,
                                                frm.LyDoTruyTim,
                                                frm.DonViCanCanhBao,

                                                frm.BlackList,
                                                frm.BlackListGroupName,
                                                frm.WhiteList,
                                                frm.WhiteListGroupName,

                                                frm.Status,
                                                frm.Description))


                
                {
                    isCoThayDoi = true;
                    btnFind_Click(null, null);

                    if (checkStatus == 0)
                    {
                        AppLog.Add(LogType.Info, LogModule.UI, "Them bien so den", data: new { plateNumber = frm.PlateNumber });
                    }
                    else AppLog.Add(LogType.Info, LogModule.UI, "Them bien so dac biet", data: new { plateNumber = frm.PlateNumber });
                }            
            }
        }

        #region FormLoad
        private int currentPage = 1;
        int pagesCount = 1;
        int pageRows = 10;
        bool canEdit, canDelete;
        bool isHienBaoCaoKhiMoLen = false;
        public Vehicle xeCanhBao = new Vehicle();
        public bool isChonXe = false;
        private void frmDanhSachXeCB_Load(object sender, EventArgs e)
        {

            btnAdd.Enabled = btnImportFromExcels.Enabled = AccessManager.currentUser.Has("employee.create");
            canEdit = AccessManager.currentUser.Has("employee.update");
            canDelete = AccessManager.currentUser.Has("employee.delete");

            panelTacVu.Enabled = true;

            pageRows = AppState.configs.soBanGhiPhanTrang;

            dataGridView1.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridView1.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang

            if (isChonXe)
            {
                panelTacVu.Enabled = false;

            }

            isHienBaoCaoKhiMoLen = true;
            btnFind_Click(null, null);


        }

        #endregion
        

        private void EditSelected()
        {
            if (dataGridView1.RowCount > 0)
            {
                string plateNumber = dataGridView1.CurrentRow.Cells["PlateNumber"].Value.ToString();
                Vehicle vehicle = VehicleService.vehicles.GetVehicleByPlateNumber(plateNumber);
                if (vehicle != null)
                {
                    frmChiTietXeCB frm = new frmChiTietXeCB();
                    frm.PlateNumber = vehicle.PlateNumber;
                    frm.VehicleType = vehicle.VehicleType;
                    frm.VehicleColor = vehicle.VehicleColor;
                    frm.VehicleBrand = vehicle.VehicleBrand;
                    frm.VehicleModel = vehicle.VehicleModel;
                    frm.VehicleGroup = vehicle.VehicleGroup;
                    frm.VehicleDetailInfo = vehicle.VehicleDetailInfo;

                    frm.OwnerCode = vehicle.OwnerCode;
                    frm.OwnerName = vehicle.OwnerName;
                    frm.OwnerPhone = vehicle.OwnerPhone;
                    frm.OwnerBirthday = vehicle.OwnerBirthday;
                    frm.OwnerSex = vehicle.OwnerSex;
                    frm.OwnerAddress = vehicle.OwnerAddress;
                    frm.OwnerGroup = vehicle.OwnerGroup;
                    frm.OwnerCompany = vehicle.OwnerCompany;
                    frm.OwnerDepartment = vehicle.OwnerDepartment;
                    frm.OwnerDetailInfo = vehicle.OwnerDetailInfo;

                    frm.Nhom = vehicle.Nhom; 
                    frm.DatePhatLenhTruyTim = vehicle.DatePhatLenhTruyTim;
                    frm.DonViTruyTim = vehicle.DonViTruyTim;
                    frm.LyDoTruyTim = vehicle.LyDoTruyTim;
                    frm.DonViCanCanhBao = vehicle.DonViCanCanhBao;

                    frm.BlackList = vehicle.BlackList;
                    frm.BlackListGroupName = vehicle.BlackListGroupName;
                    frm.WhiteList = vehicle.WhiteList;
                    frm.WhiteListGroupName = vehicle.WhiteListGroupName;

                    frm.Status = vehicle.Status;
                    frm.Description = vehicle.Description;

                    if (checkStatus == 0)
                        frm.IsXeBienSoDen = true;
                    else frm.IsXeBienSoDen = false;
                Loop:
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (frm.PlateNumber != vehicle.PlateNumber)
                        {
                            Vehicle vehicleBlackList = VehicleService.vehicles.GetVehicleByPlateNumber(frm.PlateNumber);
                            if (vehicleBlackList != null)
                            {
                                if (vehicleBlackList.Status == 0)
                                {
                                    MessageBox.Show(Lang.T("Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else if (vehicleBlackList.Status == 1)
                                {
                                    MessageBox.Show(Lang.T("Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                goto Loop;
                            }
                        }

                        if (VehicleService.EditVehicle(vehicle, frm.PlateNumber,
                                                                 frm.VehicleType,
                                                                 frm.VehicleColor,
                                                                 frm.VehicleBrand,
                                                                 frm.VehicleModel,
                                                                 frm.VehicleGroup,
                                                                 frm.VehicleDetailInfo,

                                                                 frm.OwnerCode,
                                                                 frm.OwnerName,
                                                                 frm.OwnerBirthday,
                                                                 frm.OwnerSex,
                                                                 frm.OwnerPhone,
                                                                 frm.OwnerAddress,
                                                                 frm.OwnerGroup,
                                                                 frm.OwnerCompany,
                                                                 frm.OwnerDepartment,
                                                                 frm.OwnerDetailInfo,

                                                                 frm.Nhom,
                                                                 frm.DatePhatLenhTruyTim,
                                                                 frm.DonViTruyTim,
                                                                 frm.LyDoTruyTim,
                                                                 frm.DonViCanCanhBao,

                                                                 frm.BlackList,
                                                                 frm.BlackListGroupName,
                                                                 frm.WhiteList,
                                                                 frm.WhiteListGroupName,

                                                                 frm.Status,
                                                                 frm.Description))
                        {
                            isCoThayDoi = true;
                            btnFind_Click(null, null);
                            if (checkStatus == 0)
                            {
                                AppLog.Add(LogType.Info, LogModule.UI, "Sua bien so den", data: new { plateNumber = frm.PlateNumber });
                            }
                            else AppLog.Add(LogType.Info, LogModule.UI, "Sua bien so dac biet", data: new { plateNumber = frm.PlateNumber });
                        }
                    }
                }
            }
        }

        private void btnDelete_Click_old(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount > 0)
            {
                string plateNumber = dataGridView1.CurrentRow.Cells["PlateNumber"].Value.ToString();

                Vehicle vehicle = VehicleService.vehicles.GetVehicleByPlateNumber(plateNumber);
                if (vehicle != null)
                {

                    if (MessageBox.Show(Lang.T("Bạn có thực sự muốn xóa không?"), Lang.T("Thông báo"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (VehicleService.DeleteVehicle(vehicle))
                        {
                            isCoThayDoi = true;
                            btnFind_Click(null, null);
                            if (checkStatus == 0)
                            {
                                AppLog.Add(LogType.Info, LogModule.UI, "Xoa bien so den", data: new { plateNumber = vehicle.PlateNumber });
                            }
                            else AppLog.Add(LogType.Info, LogModule.UI, "Xoa bien so dac biet", data: new { plateNumber = vehicle.PlateNumber });
                        }
                    }
                }
            }


        }
        private void DeleteSelected()
        {
            if (SilverSeaMessageBox.Show(Lang.T("Bạn có thực sự muốn xóa không?"), Lang.T("Thông báo"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dataGridView1.RowCount > 0)
                {
                    foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                    {

                        string plateNumber = row.Cells["PlateNumber"].Value.ToString();
                        Vehicle vehicle = VehicleService.vehicles.GetVehicleByPlateNumber(plateNumber);
                        if (vehicle != null)
                        {
                            if (VehicleService.DeleteVehicle(vehicle))
                            {

                            }
                        }
                    }
                }
                isCoThayDoi = true;
                btnFind_Click(null, null);

             }
               


        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string col = dataGridView1.Columns[e.ColumnIndex].Name;
            if (col != "colEdit" && col != "colDelete") return;

            dataGridView1.ClearSelection();
            dataGridView1.Rows[e.RowIndex].Selected = true;
            if (col == "colEdit" && canEdit) EditSelected();
            else if (col == "colDelete" && canDelete) DeleteSelected();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dataGridView1.Columns[e.ColumnIndex] is DataGridViewImageColumn))
            {
                EditSelected();
            }
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
                dataGridView1.CurrentCell = dataGridView1[0, e.RowIndex];
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnExcel_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            try
            {
                // xuất toàn bộ kết quả tìm kiếm, lưới chỉ chứa trang đang xem
                var table = ReportTemplate.VehicleList(currentDataTable, new Dictionary<ReportField, string>
                {
                    { ReportField.Plate, "PlateNumber" },
                    { ReportField.VehicleType, "VehicleType" },
                    { ReportField.VehicleColor, "VehicleColor" },
                    { ReportField.VehicleBrand, "VehicleBrand" },
                    { ReportField.VehicleModel, "VehicleModel" },
                    { ReportField.OwnerName, "OwnerName" },
                    { ReportField.VehicleGroup, "VehicleGroup" },
                    { ReportField.Note, "VehicleDetailInfo" }
                }, currentFilter?[0], currentFilter?[1]);
                await ReportExport.SaveEventList(this, ExportFormat.Excel,
                    StaticPool.language != "en-US" ? "DanhSachBienSo" : "LicensePlates", table.Rows.Count, _ => table);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi xuất danh sách biển số", ex);
                MessageBox.Show(UserError.Text(ex), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImportFromExcels_Click(object sender, EventArgs e)
        {
            frmImportDataBlackList frm = new frmImportDataBlackList();
            frm.ShowDialog();
            btnFind_Click(null, null);
            isCoThayDoi = true;
        }

        private int tongsoBanGhi = 0;
        private bool isStopTaiDuLieu = false;
        private string[] currentFilter = null;   // { biển số, chủ xe }
        private DataTable currentDataTable = new DataTable();

        // Display
        private void DisplayBlackLists1()
        {
            VehicleService.LoadVehicle();
            dataGridView1.Rows.Clear();
            int i = 0;
            foreach (Vehicle vehicle in VehicleService.vehicles)
            {
                if (checkStatus == vehicle.Status)
                {
                    i++;

                    string tempStrOwnerSex = "";
                    switch (vehicle.OwnerSex)
                    {
                        case 0:
                            tempStrOwnerSex = "Chưa xác định";
                            break;
                        case 1:
                            tempStrOwnerSex = "Nam";
                            break;
                        case 2:
                            tempStrOwnerSex = "Nữ";
                            break;
                        default:
                            tempStrOwnerSex = "Chưa xác định";
                            break;

                    }


                    dataGridView1.Rows.Add(i.ToString(),
                                        vehicle.ID,
                                        vehicle.PlateNumber,
                                        vehicle.VehicleType,
                                        vehicle.VehicleColor,
                                        vehicle.VehicleBrand,
                                        vehicle.VehicleModel,
                                        vehicle.VehicleGroup,
                                        vehicle.VehicleDetailInfo,

                                        vehicle.OwnerCode,
                                        vehicle.OwnerName,
                                        vehicle.OwnerBirthday.ToString("dd/MM/yyyy HH:mm:ss"),
                                        tempStrOwnerSex,
                                        vehicle.OwnerPhone,
                                        vehicle.OwnerAddress,
                                        vehicle.OwnerGroup,
                                        vehicle.OwnerCompany,
                                        vehicle.OwnerDepartment,
                                        vehicle.OwnerDetailInfo,
                                        vehicle.Nhom,
                                        vehicle.DatePhatLenhTruyTim.ToString("dd/MM/yyyy HH:mm:ss"),
                                        vehicle.DonViTruyTim,
                                        vehicle.LyDoTruyTim,
                                        vehicle.DonViCanCanhBao,

                                        vehicle.BlackList,
                                        vehicle.BlackListGroupName,
                                        vehicle.WhiteList,
                                        vehicle.WhiteListGroupName,

                                        vehicle.Status,
                                        vehicle.Description);
                }
            }
            dataGridView1.ClearSelection();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {

            try
            {
                if (isHienBaoCaoKhiMoLen)
                {
                    VehicleService.LoadVehicle();
                    dataGridView1.Rows.Clear();
                    currentDataTable.Clear();
                    string bienSoLoc = txtBienSo.Text, chuXeLoc = txtHoTen.Text;

                    currentFilter = new[] { bienSoLoc, chuXeLoc };

                    isStopTaiDuLieu = true;
                    tongsoBanGhi = 0;
                    toolStripPaging.Enabled = false;
                    toolStripPaging.Visible = false;
                    currentDataTable = new DataTable();

                    long ob = AppState.Database.Try(() => (long)AppState.configs.Repo.Reports.VehicleCount(currentFilter[0], currentFilter[1]), 0L);
                    if (ob > 0)
                    {
                        tongsoBanGhi = Convert.ToInt32(ob);
                    }

                    if (tongsoBanGhi > 0)
                    {
                        toolStripPaging.Enabled = true;
                        pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        isStopTaiDuLieu = false;
                        if (!taiDuLieuTuSQL_Worker.IsBusy)
                            taiDuLieuTuSQL_Worker.RunWorkerAsync();
                        timerTaiDuLieu.Start();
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

        private void timerTaiDuLieu_Tick(object sender, EventArgs e)
        {
            try
            {
                if (isStopTaiDuLieu)
                {
                    taiDuLieuTuSQL_Worker.CancelAsync();
                    dataGridView1.Rows.Clear();
                    currentDataTable = new DataTable();
                    picLoading.Visible = false;
                }
                else
                {
                    if (currentDataTable.Rows.Count < tongsoBanGhi)
                    {
                        picLoading.Visible = true;
                        if (!taiDuLieuTuSQL_Worker.IsBusy)
                            taiDuLieuTuSQL_Worker.RunWorkerAsync();
                    }
                    else
                    {
                        picLoading.Visible = false;
                        timerTaiDuLieu.Stop();
                    }

                    if (dataGridView1.RowCount == 0 && currentDataTable.Rows.Count >= AppState.configs.soBanGhiPhanTrang)
                    {
                        currentPage = 1;
                        refreshPagination();
                        rebindGridForPageChange();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timerTaiDuLieu_Tick", ex);
            }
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
                        currentDataTable = AppState.Database.Try(() => AppState.configs.Repo.Reports.Vehicles(currentFilter[0], currentFilter[1]), (DataTable)null);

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
                if (dataGridView1.RowCount == 0)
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

        #region update status
        private void UpdateStatus()
        {
            btnAdd.Enabled = AccessManager.currentUser.Has("employee.create");
            btnImportFromExcels.Enabled = AccessManager.currentUser.Has("employee.create");

            if (dataGridView1.RowCount > 0)
            {
                canEdit = AccessManager.currentUser.Has("employee.update");
                canDelete = AccessManager.currentUser.Has("employee.delete");
                btnExcel.Enabled = true;

            }
            else
            {
                canEdit = false;
                canDelete = false;
                btnExcel.Enabled = false;
            }
        }
        #endregion

        private void rebindGridForPageChange()
        {
            // đổ dữ liệu một lượt: tạm tắt tự co dòng/cột trong lúc thêm dòng
            dataGridView1.BulkUpdate(rebindGridForPageChangeCore);
        }

        private void rebindGridForPageChangeCore()
        {
            try
            {
                dataGridView1.Rows.Clear();
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= currentDataTable.Rows.Count)
                        break;

                    DataRow dtr = currentDataTable.Rows[i];


                    string tempStrOwnerSex = "";
                    if (!string.IsNullOrEmpty(dtr["OwnerSex"].ToString()))
                    {
                        int tempOwnerSe = Convert.ToInt16(dtr["OwnerSex"].ToString());
                        switch (tempOwnerSe)
                        {
                            case 0:
                                tempStrOwnerSex = "Chưa xác định";
                                break;
                            case 1:
                                tempStrOwnerSex = "Nam";
                                break;
                            case 2:
                                tempStrOwnerSex = "Nữ";
                                break;
                            default:
                                tempStrOwnerSex = "Chưa xác định";
                                break;

                        }
                    }

                    DateTime tempOwnerBirthday = new DateTime(1970, 1, 1);
                    if (!string.IsNullOrEmpty(dtr["OwnerBirthday"].ToString()))
                    {
                        tempOwnerBirthday = Convert.ToDateTime(dtr["OwnerBirthday"].ToString());
                    }

                    DateTime tempNgayPhatLenhTim = new DateTime(1970, 1, 1);
                    if (!string.IsNullOrEmpty(dtr["NgayPhatLenhTruyTim"].ToString()))
                    {
                        tempNgayPhatLenhTim = Convert.ToDateTime(dtr["NgayPhatLenhTruyTim"].ToString());
                    }

                    dataGridView1.Rows.Add((i + 1).ToString(),
                                            dtr["ID"].ToString(),
                                            dtr["PlateNumber"].ToString(),
                                            dtr["VehicleType"].ToString(),
                                            dtr["VehicleColor"].ToString(),
                                            dtr["VehicleBrand"].ToString(),
                                            dtr["VehicleModel"].ToString(),
                                            dtr["VehicleGroup"].ToString(),
                                            dtr["VehicleDetailInfo"].ToString(),

                                            dtr["OwnerCode"].ToString(),
                                            dtr["OwnerName"].ToString(),
                                            tempOwnerBirthday.ToString("dd/MM/yyyy"),
                                            tempStrOwnerSex,
                                            dtr["OwnerPhone"].ToString(),
                                            dtr["OwnerAddress"].ToString(),
                                            dtr["OwnerGroup"].ToString(),
                                            dtr["OwnerCompany"].ToString(),
                                            dtr["OwnerDepartment"].ToString(),
                                            dtr["OwnerDetailInfo"].ToString(),
                                            dtr["Nhom"].ToString(),
                                            tempNgayPhatLenhTim.ToString("dd/MM/yyyy HH:mm:ss"),
                                            dtr["DonViTruyTim"].ToString(),
                                            dtr["LyDoTruyTim"].ToString(),
                                            dtr["DonViCanCanhBao"].ToString(),
                                            dtr["BlackList"].ToString(),
                                            dtr["BlackListGroupName"].ToString(),
                                            dtr["WhiteList"].ToString(),
                                            dtr["WhiteListGroupName"].ToString(),

                                            dtr["Status"].ToString(),
                                            dtr["Description"].ToString());




                }
                // không tự chọn dòng đầu: chỉ tô xanh khi người dùng bấm vào dòng
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong rebindGridForPageChangeCore", ex);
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

            AppTheme.MarkCurrentPage(toolStripPaging, currentPage);
            toolStripPaging.Visible = pagesCount > 1;
            CenterPaging();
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


    }
}
