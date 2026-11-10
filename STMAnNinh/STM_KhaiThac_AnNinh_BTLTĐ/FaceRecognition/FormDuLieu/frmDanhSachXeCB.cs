
using Nest;
using SilverSea.Untilities;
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


namespace STM_KhaiThac_AnNinh
{
    public partial class frmDanhSachXeCB : Form
    {

        private string printTitle1 = "";
        private string printTitle2 = "";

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


            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = true;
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
                Vehicle vehicleBlackList = MainForm.configs.vehicles.GetVehicleByPlateNumber(frm.PlateNumber);
       
                if (vehicleBlackList != null)
                {
                    if (vehicleBlackList.Status == 0)
                    {
                        MessageBox.Show("Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (vehicleBlackList.Status == 1)
                    {
                        MessageBox.Show("Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    goto Loop;
                }

                if (MainForm.configs.AddVehicle(frm.PlateNumber,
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
                        Configuration.logger.Information("Them bien so den: " + frm.PlateNumber);
                    }
                    else Configuration.logger.Information("Them bien so dac biet: " + frm.PlateNumber);
                }            
            }
        }

        #region FormLoad
        private int currentPage = 1;
        int pagesCount = 1;
        int pageRows = 10;
        bool isHienBaoCaoKhiMoLen = false;
        public Vehicle xeCanhBao = new Vehicle();
        public bool isChonXe = false;
        private void frmDanhSachXeCB_Load(object sender, EventArgs e)
        {
            //if (checkStatus == 0)
            //{
            //    this.Text = "Danh sách xe Đen";
            //    this.BackColor = Color.DarkGray;                
            //    DisplayBlackLists();
            //}
            //else
            //{
            //    this.Text = "Danh sách xe Đặc Biệt";
            //    this.BackColor = Color.LightPink;
            //    dataGridView1.Columns["NgayPhatLenhTim"].Visible = false;
            //    dataGridView1.Columns["DonViTruyTim"].Visible = false;
            //    DisplayBlackLists();
            //}

            btnAdd.Enabled = btnImportFromExcels.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True");
            btnEdit.Enabled = btnDoiTenNhom.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True");
            btnDelete.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Xoa=True");

            panelTacVu.Enabled = true;

            pageRows = MainForm.configs.soBanGhiPhanTrang;

            dataGridView1.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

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
                Vehicle vehicle = MainForm.configs.vehicles.GetVehicleByPlateNumber(plateNumber);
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
                            Vehicle vehicleBlackList = MainForm.configs.vehicles.GetVehicleByPlateNumber(frm.PlateNumber);
                            if (vehicleBlackList != null)
                            {
                                if (vehicleBlackList.Status == 0)
                                {
                                    MessageBox.Show("Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else if (vehicleBlackList.Status == 1)
                                {
                                    MessageBox.Show("Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                goto Loop;
                            }
                        }

                        if (MainForm.configs.EditVehicle(vehicle, frm.PlateNumber,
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
                                Configuration.logger.Information("Sua bien so den: " + frm.PlateNumber);
                            }
                            else Configuration.logger.Information("Sua bien so dac biet: " + frm.PlateNumber);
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

                Vehicle vehicle = MainForm.configs.vehicles.GetVehicleByPlateNumber(plateNumber);
                if (vehicle != null)
                {

                    if (MessageBox.Show("Bạn có thực sự muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (MainForm.configs.DeleteVehicle(vehicle))
                        {
                            isCoThayDoi = true;
                            btnFind_Click(null, null);
                            if (checkStatus == 0)
                            {
                                Configuration.logger.Information("Xoa bien so den: " + vehicle.PlateNumber);
                            }
                            else Configuration.logger.Information("Xoa bien so dac biet: " + vehicle.PlateNumber);
                        }
                    }
                }
            }


        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (SilverSeaMessageBox.Show("Bạn có thực sự muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dataGridView1.RowCount > 0)
                {
                    foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                    {

                        string plateNumber = row.Cells["PlateNumber"].Value.ToString();
                        Vehicle vehicle = MainForm.configs.vehicles.GetVehicleByPlateNumber(plateNumber);
                        if (vehicle != null)
                        {
                            if (MainForm.configs.DeleteVehicle(vehicle))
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
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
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

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                ExportDGV.PrintTitle = lblTieuDe.Text;
                ExportDGV.PrintTitleDetail1 = printTitle1;
                ExportDGV.PrintTitleDetail2 = printTitle2;
                ExportDGV.CompanyName = MainForm.configs.companyName;
                ExportDGV.CompanyAddress = MainForm.configs.companyAddress;
                ExportDGV.IsLanscape = true;
                ExportDGV.FastExport = false;
                ExportDGV.HeaderHeight = 30;
                ExportDGV.DisplayPrintOption = true;
                ExportDGV.PrintDateTime = false;
                ExportDGV.PrintNotice = false;
                ExportDGV.FitToPageWidth = false;
                ExportDGV.Export(dataGridView1);
            }
        }

        private void btnImportFromExcels_Click(object sender, EventArgs e)
        {
            //frmImportDSNV frm = new frmImportDSNV();
            frmImportDataBlackList frm = new frmImportDataBlackList();
            //frm.isDSNhanVien = true;
            frm.ShowDialog();
            //btnFind_Click(null, null);
            btnFind_Click(null, null);
            isCoThayDoi = true;
        }

        private int tongsoBanGhi = 0;
        private bool isStopTaiDuLieu = false;
        private string currentCommand = "";
        private DataTable currentDataTable = new DataTable();

        // Display
        private void DisplayBlackLists1()
        {
            MainForm.configs.LoadVehicle();
            dataGridView1.Rows.Clear();
            int i = 0;
            foreach (Vehicle vehicle in MainForm.configs.vehicles)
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
            if (dataGridView1.RowCount > 0)
                dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.RowCount - 1];
            //btnEdit.Enabled = btnDelete.Enabled = (dataGridView1.RowCount > 0);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {

            try
            {
                if (isHienBaoCaoKhiMoLen)
                {
                    MainForm.configs.LoadVehicle();
                    dataGridView1.Rows.Clear();
                    currentDataTable.Clear();
                    string commandDK = "";
                    #region commandDK

                    if (txtBienSo.Text != "")
                    {
                        commandDK += " and PlateNumber like N'%" + txtBienSo.Text + "%'";
                    }

                    if (txtHoTen.Text != "")
                    {
                        commandDK += " and OwnerName like N'%" + txtHoTen.Text + "%'";
                    }

                    #endregion

                    currentCommand = "select * from tblVehicle where Status = 0 " + commandDK + " order by ID";

                    isStopTaiDuLieu = true;
                    tongsoBanGhi = 0;
                    toolStripPaging.Enabled = false;
                    currentDataTable = new DataTable();

                    //lay gia tri cua tong;
                    object ob = MainForm.configs.GetValue("Select count(ID) from tblVehicle where Status = 0" + commandDK + "");
                    if (ob != null)
                    {
                        tongsoBanGhi = Convert.ToInt32(ob.ToString());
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

                    lblNumberRecord.Text = tongsoBanGhi.ToString();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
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

                    if (dataGridView1.RowCount == 0 && currentDataTable.Rows.Count >= MainForm.configs.soBanGhiPhanTrang)
                    {
                        currentPage = 1;
                        refreshPagination();
                        rebindGridForPageChange();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void taiDuLieuTuSQL_Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    if (currentCommand != "")
                    {
                        currentDataTable = MainForm.configs.GetTable(currentCommand);

                        if (currentDataTable == null)
                            currentDataTable = new DataTable();

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (tongsoBanGhi > 0)
                        {
                            pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        }
                        MainForm.configs.SetControlPropertyValue(lblNumberRecord, "Text", tongsoBanGhi.ToString("n0"));

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
            }
        }

        #region update status
        private void UpdateStatus()
        {
            btnAdd.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True");
            btnImportFromExcels.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True");

            if (dataGridView1.RowCount > 0)
            {
                btnEdit.Enabled = btnDoiTenNhom.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True");
                btnDelete.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Xoa=True");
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

        private void rebindGridForPageChange()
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



                    //if (Convert.ToBoolean(dtr["IsKhoaNhanVien"].ToString()))
                    //    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.DarkGray;

                }
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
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

            for (int i = 0; i < toolStripPaging.Items.Count; i++)
            {
                if (toolStripPaging.Items[i].Text == currentPage.ToString())
                    toolStripPaging.Items[i].BackColor = Color.Green;
                else
                    toolStripPaging.Items[i].BackColor = Color.White;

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
