
using System;
using System.Windows.Forms;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using Nest;
using STM_Shared.Reports;
using FontAwesome.Sharp;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
namespace STM_AnNinh.Forms.Vehicles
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
            dataGridView1.EnableDoubleBuffer();   // cuộn bảng cho mượt

            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, StaticPool.language != "en-US" ? "Sửa" : "Edit");
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, StaticPool.language != "en-US" ? "Xóa" : "Delete");
            AppTheme.EnableActionColumns(dataGridView1);
            if (StaticPool.language == "en-US")
            {
                Text = "Vehicle / license plate list";
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtBienSo, "Search by license plate");
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtHoTen, "Search by owner name");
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
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = true;
            AppTheme.StylePaging(toolStripPaging);
            panelFooter.Resize += (s, e) => CenterPaging();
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
                        MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác." : "This license plate already exists on the black vehicle list.\nPlease enter another license plate.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (vehicleBlackList.Status == 1)
                    {
                        MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác." : "This license plate already exists in the special vehicle list.\nPlease enter another license plate.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    goto Loop;
                }            

                if (VehicleService.AddVehicle(frm.PlateNumber,
                                                frm.VehicleType,
                                                frm.VehicleColor ,
                                                frm.VehicleBrand ,
                                                frm.VehicleModel ,
                                                frm.VehicleGroup ,
                                                frm.VehicleDetailInfo ,

                                                frm.OwnerCode,
                                                frm.OwnerName ,
                                                frm.OwnerBirthday,
                                                frm.OwnerSex,
                                                frm.OwnerPhone,
                                                frm.OwnerAddress ,
                                                frm.OwnerGroup,
                                                frm.OwnerCompany ,
                                                frm.OwnerDepartment,
                                                frm.OwnerDetailInfo ,

                                                frm.Nhom,
                                                frm.DatePhatLenhTim ,
                                                frm.DonViTruyTim,
                                                frm.LyDoTruyTim ,
                                                frm.DonViCanCanhBao,

                                                frm.BlackList,
                                                frm.BlackListGroupName ,
                                                frm.WhiteList ,
                                                frm.WhiteListGroupName ,

                                                frm.Status,
                                                frm.Description  ))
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
        private int CurrentPage = 1;
        int PagesCount = 1;
        int pageRows = 10;
        bool isHienBaoCaoKhiMoLen = false;
        public Vehicle xeCanhBao = new Vehicle();
        public bool isChonXe = false;
        private void frmDanhSachXeCB_Load(object sender, EventArgs e)
        {            
             btnAdd.Enabled = btnImportFromExcels.Enabled = AccessManager.currentUser.Has("employee.create");
            btnEdit.Enabled = btnDoiTenNhom.Enabled = AccessManager.currentUser.Has("employee.update");
            btnDelete.Enabled = AccessManager.currentUser.Has("employee.delete");

            panelTacVu.Enabled = true;

            pageRows = AppState.configs.soBanGhiPhanTrang;

            dataGridView1.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            if (isChonXe)
            {
                panelTacVu.Enabled = false;
            }

            isHienBaoCaoKhiMoLen = true;
            btnFind_Click(null, null);
        }

        #endregion

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount > 0)
            {
                string plateNumber = dataGridView1.CurrentRow.Cells["PlateNumber"].Value.ToString();
                Vehicle vehicle = VehicleService.vehicles.GetVehicleByPlateNumber(plateNumber);
                if (vehicle != null)
                {
                    frmChiTietXeCB frm = new frmChiTietXeCB();

                    frm.PlateNumber= vehicle.PlateNumber;
                    frm.VehicleType= vehicle.VehicleType;
                    frm.VehicleColor = vehicle.VehicleColor;
                    frm.VehicleBrand = vehicle.VehicleBrand;
                    frm.VehicleModel = vehicle.VehicleModel;
                    frm.VehicleGroup = vehicle.VehicleGroup;
                    frm.VehicleDetailInfo = vehicle.VehicleDetailInfo;

                    frm.OwnerCode= vehicle.OwnerCode;
                    frm.OwnerName = vehicle.OwnerName;
                    frm.OwnerPhone= vehicle.OwnerPhone;
                    frm.OwnerBirthday = vehicle.OwnerBirthday;
                    frm.OwnerSex = vehicle.OwnerSex;
                    frm.OwnerAddress = vehicle.OwnerAddress;
                    frm.OwnerGroup= vehicle.OwnerGroup;
                    frm.OwnerCompany = vehicle.OwnerCompany;
                    frm.OwnerDepartment= vehicle.OwnerDepartment;
                    frm.OwnerDetailInfo = vehicle.OwnerDetailInfo;
                    frm.Nhom = vehicle.Nhom;
                    frm.DatePhatLenhTim = vehicle.DatePhatLenhTruyTim;
                    frm.DonViTruyTim= vehicle.DonViTruyTim;
                    frm.LyDoTruyTim = vehicle.LyDoTruyTim;
                    frm.DonViCanCanhBao = vehicle.DonViCanCanhBao;

                    frm.BlackList= vehicle.BlackList;
                    frm.BlackListGroupName = vehicle.BlackListGroupName;
                    frm.WhiteList = vehicle.WhiteList;
                    frm.WhiteListGroupName = vehicle.WhiteListGroupName;

                    frm.Status= vehicle.Status;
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
                                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác." : "This license plate already exists on the black vehicle list.\nPlease enter another license plate.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else if (vehicleBlackList.Status == 1)
                                {
                                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác." : "This license plate already exists in the special vehicle list.\nPlease enter another license plate.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                                                                frm.DatePhatLenhTim,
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
                    if (MessageBox.Show(StaticPool.language != "en-US" ? "Bạn có thực sự muốn xóa không?" : "Do you really want to delete?", StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(StaticPool.language != "en-US" ? "Bạn có thực sự muốn xóa không?" : "Do you really want to delete?", StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                                System.Threading.Thread.Sleep(1);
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
            if (col == "colEdit" && btnEdit.Enabled) btnEdit_Click(null, null);
            else if (col == "colDelete" && btnDelete.Enabled) btnDelete_Click(null, null);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dataGridView1.Columns[e.ColumnIndex] is DataGridViewImageColumn))
            {
                btnEdit_Click(null, null);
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
            try
            {
                // xuất toàn bộ kết quả tìm kiếm, lưới chỉ chứa trang đang xem
                var table = ReportTemplate.VehicleList(currentDataTable, new Dictionary<ReportField, string>
                {
                    { ReportField.Plate, "plate_number" },
                    { ReportField.VehicleType, "vehicle_type" },
                    { ReportField.VehicleColor, "vehicle_color" },
                    { ReportField.VehicleBrand, "vehicle_brand" },
                    { ReportField.VehicleModel, "vehicle_model" },
                    { ReportField.OwnerName, "owner_name" },
                    { ReportField.VehicleGroup, "vehicle_group" },
                    { ReportField.Note, "vehicle_detail_info" }
                }, currentPlate, currentOwner);
                await ReportExport.SaveEventList(this, ExportFormat.Excel,
                    StaticPool.language != "en-US" ? "DanhSachBienSo" : "LicensePlates", table.Rows.Count, _ => table);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi xuất danh sách biển số", ex);
                MessageBox.Show(UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImportFromExcels_Click(object sender, EventArgs e)
        {
            frmImportDataDSXe frm = new frmImportDataDSXe();
            frm.ShowDialog();
            btnFind_Click(null, null);
            isCoThayDoi = true;
        }

        private int tongsoBanGhi = 0;
        private bool isStopTaiDuLieu = false;
        private string currentPlate = "";
        private string currentOwner = "";
        private bool hasFilter = false;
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
                            tempStrOwnerSex = StaticPool.language != "en-US" ? "Chưa xác định" : "";
                            break;
                        case 1:
                            tempStrOwnerSex = StaticPool.language != "en-US" ? "Nam" : "Male";
                            break;
                        case 2:
                            tempStrOwnerSex = StaticPool.language != "en-US" ? "Nữ" : "Female";
                            break;
                        default:
                            tempStrOwnerSex = StaticPool.language != "en-US" ? "Chưa xác định" : "";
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
            dataGridView1.CurrentCell = null;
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
                    currentPlate = txtBienSo.Text;
                    currentOwner = txtHoTen.Text;
                    hasFilter = true;

                    isStopTaiDuLieu = true;
                    tongsoBanGhi = 0;
                    toolStripPaging.Enabled = false;
                    currentDataTable = new DataTable();

                    tongsoBanGhi = AppState.Database.Try(() => AppState.configs.Repo.Vehicles.Count(currentPlate, currentOwner), 0);

                    if (tongsoBanGhi > 0)
                    {
                        toolStripPaging.Enabled = true;
                        PagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        isStopTaiDuLieu = false;
                        if (!taiDuLieuTuSQL_Worker.IsBusy)
                            taiDuLieuTuSQL_Worker.RunWorkerAsync();
                        timerTaiDuLieu.Start();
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
                        CurrentPage = 1;
                        RefreshPagination();
                        RebindGridForPageChange();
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
                    if (hasFilter)
                    {
                        currentDataTable = AppState.Database.Try(() => AppState.configs.Repo.Vehicles.Search(currentPlate, currentOwner), (DataTable)null);

                        if (currentDataTable == null)
                            currentDataTable = new DataTable();

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (tongsoBanGhi > 0)
                        {
                            PagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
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
                if (dataGridView1.RowCount == 0)
                {
                    CurrentPage = 1;
                    RefreshPagination();
                    RebindGridForPageChange();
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
                btnEdit.Enabled = btnDoiTenNhom.Enabled = AccessManager.currentUser.Has("employee.update");
                btnDelete.Enabled = AccessManager.currentUser.Has("employee.delete");
                btnExcel.Enabled = true;
            }
            else
            {
                btnEdit.Enabled = btnDoiTenNhom.Enabled = false;
                btnDelete.Enabled = false;
                btnExcel.Enabled = false;
            }
        }
        #endregion

        private void RebindGridForPageChange()
        {
            try
            {
                dataGridView1.Rows.Clear();
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (CurrentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= currentDataTable.Rows.Count)
                        break;

                    DataRow dtr = currentDataTable.Rows[i];

                    string tempStrOwnerSex = "";
                    if (!string.IsNullOrEmpty(dtr["owner_gender"].ToString()))
                    {
                        int tempOwnerSe = Convert.ToInt16(dtr["owner_gender"].ToString());
                        switch (tempOwnerSe)
                        {
                            case 0:
                                tempStrOwnerSex = StaticPool.language != "en-US" ? "Chưa xác định" : "";
                                break;
                            case 1:
                                tempStrOwnerSex = StaticPool.language != "en-US" ? "Nam" : "Male";
                                break;
                            case 2:
                                tempStrOwnerSex = StaticPool.language != "en-US" ? "Nữ" : "Female";
                                break;
                            default:
                                tempStrOwnerSex = StaticPool.language != "en-US" ? "Chưa xác định" : "";
                                break;
                        }
                    }

                    DateTime tempOwnerBirthday = new DateTime(1970, 1, 1);
                    if (!string.IsNullOrEmpty(dtr["owner_birthday"].ToString()))
                    {
                        tempOwnerBirthday = Convert.ToDateTime(dtr["owner_birthday"].ToString());
                    }

                    DateTime tempNgayPhatLenhTruyTim = new DateTime(1970, 1, 1);
                    if (!string.IsNullOrEmpty(dtr["wanted_order_date"].ToString()))
                    {
                        tempNgayPhatLenhTruyTim = Convert.ToDateTime(dtr["wanted_order_date"].ToString());
                    }

                    dataGridView1.Rows.Add((i + 1).ToString(),
                                            dtr["id"].ToString(),
                                            dtr["plate_number"].ToString(),
                                            dtr["vehicle_type"].ToString(),
                                            dtr["vehicle_color"].ToString(),
                                            dtr["vehicle_brand"].ToString(),
                                            dtr["vehicle_model"].ToString(),
                                            dtr["vehicle_group"].ToString(),
                                            dtr["vehicle_detail_info"].ToString(),

                                            dtr["owner_code"].ToString(),
                                            dtr["owner_name"].ToString(),
                                            tempOwnerBirthday.ToString("dd/MM/yyyy"),
                                            tempStrOwnerSex,
                                            dtr["owner_phone"].ToString(),
                                            dtr["owner_address"].ToString(),
                                            dtr["owner_group"].ToString(),
                                            dtr["owner_company"].ToString(),
                                            dtr["owner_department"].ToString(),
                                            dtr["owner_detail_info"].ToString(),

                                            dtr["group_name"].ToString(),
                                            tempNgayPhatLenhTruyTim.ToString("dd/MM/yyyy HH:mm:ss"),
                                            dtr["wanted_unit"].ToString(),
                                            dtr["wanted_reason"].ToString(),
                                            dtr["alert_unit"].ToString(),

                                            dtr["is_blacklist"].ToString(),
                                            dtr["blacklist_group_name"].ToString(),
                                            dtr["is_whitelist"].ToString(),
                                            dtr["whitelist_group_name"].ToString(),

                                            dtr["status"].ToString(),
                                            dtr["description"].ToString());
                }
                dataGridView1.CurrentCell = null;   // không tô xanh dòng đầu sau khi nạp
                dataGridView1.ClearSelection();
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong RebindGridForPageChange", ex);
            }
        }

        private void RefreshPagination()
        {
            ToolStripButton[] items = new ToolStripButton[] { toolStripButton1, toolStripButton2, toolStripButton3, toolStripButton4, toolStripButton5 };

            //pageStartIndex contains the first button number of pagination.
            int pageStartIndex = 1;

            if (PagesCount > 5 && CurrentPage > 2)
                pageStartIndex = CurrentPage - 2;

            if (PagesCount > 5 && CurrentPage > PagesCount - 2)
                pageStartIndex = PagesCount - 4;

            for (int i = pageStartIndex; i < pageStartIndex + 5; i++)
            {
                if (i > PagesCount)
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
            if (CurrentPage == 1)
                btnBackward.Enabled = btnFirst.Enabled = false;
            else
                btnBackward.Enabled = btnFirst.Enabled = true;

            if (CurrentPage == PagesCount)
                btnForward.Enabled = btnLast.Enabled = false;
            else
                btnForward.Enabled = btnLast.Enabled = true;

            AppTheme.MarkCurrentPage(toolStripPaging, CurrentPage);
            toolStripPaging.Visible = PagesCount > 1;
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
                    CurrentPage--;
                else if (ToolStripButton == btnForward)
                    CurrentPage++;
                else if (ToolStripButton == btnLast)
                    CurrentPage = PagesCount;
                else if (ToolStripButton == btnFirst)
                    CurrentPage = 1;
                else
                    CurrentPage = Convert.ToInt32(ToolStripButton.Text, CultureInfo.InvariantCulture);

                if (CurrentPage < 1)
                    CurrentPage = 1;
                else if (CurrentPage > PagesCount)
                    CurrentPage = PagesCount;

                //Rebind the Datagridview with the data.
                RebindGridForPageChange();

                //Change the pagiantions buttons according to page number
                RefreshPagination();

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
