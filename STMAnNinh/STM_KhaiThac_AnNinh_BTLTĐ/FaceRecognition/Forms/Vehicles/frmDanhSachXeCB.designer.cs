namespace STM_KhaiThac_AnNinh.Forms.Vehicles
{
    partial class frmDanhSachXeCB
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.panelTacVu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnImportFromExcels = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDoiTenNhom = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.STT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PlateNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VehicleType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VehicleColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VehicleBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VehicleModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VehicelGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VehicleDetailInfo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerBirthday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerSex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerCompany = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerDeapartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerDetailInfo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nhom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayPhatLenhTruyTim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViTruyTim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LyDoTruyTim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViCanCanhBao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BlackList = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BlackListGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WhiteList = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WhiteListGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEdit = new System.Windows.Forms.DataGridViewImageColumn();
            this.colDelete = new System.Windows.Forms.DataGridViewImageColumn();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.lblNumberRecord = new System.Windows.Forms.Label();
            this.toolStripPaging = new System.Windows.Forms.ToolStrip();
            this.btnFirst = new System.Windows.Forms.ToolStripButton();
            this.btnBackward = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.btnForward = new System.Windows.Forms.ToolStripButton();
            this.btnLast = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.Button();
            this.timerTaiDuLieu = new System.Windows.Forms.Timer(this.components);
            this.taiDuLieuTuSQL_Worker = new System.ComponentModel.BackgroundWorker();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.panelToolbar.SuspendLayout();
            this.panelTacVu.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.toolStripPaging.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelToolbar
            // 
            this.panelToolbar.Controls.Add(this.panelTacVu);
            this.panelToolbar.Controls.Add(this.btnFind);
            this.panelToolbar.Controls.Add(this.txtHoTen);
            this.panelToolbar.Controls.Add(this.txtBienSo);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1280, 56);
            this.panelToolbar.TabIndex = 0;
            // 
            // txtBienSo
            // 
            this.txtBienSo.Location = new System.Drawing.Point(16, 16);
            this.txtBienSo.Name = "txtBienSo";
            STM_KhaiThac_AnNinh.Controls.AppTheme.SetPlaceholder(this.txtBienSo, "Tìm theo biển số");
            this.txtBienSo.AutoSize = false;
            this.txtBienSo.Size = new System.Drawing.Size(230, 25);
            this.txtBienSo.TabIndex = 0;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(258, 16);
            this.txtHoTen.Name = "txtHoTen";
            STM_KhaiThac_AnNinh.Controls.AppTheme.SetPlaceholder(this.txtHoTen, "Tìm theo tên chủ xe");
            this.txtHoTen.AutoSize = false;
            this.txtHoTen.Size = new System.Drawing.Size(230, 25);
            this.txtHoTen.TabIndex = 1;
            // 
            // btnFind
            // 
            this.btnFind.Location = new System.Drawing.Point(500, 16);
            this.btnFind.Name = "btnFind";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Size = new System.Drawing.Size(120, 25);
            this.btnFind.TabIndex = 2;
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // panelTacVu
            // 
            // xếp từ phải sang trái: nút bị ẩn theo quyền không để lại khoảng trống
            this.panelTacVu.Controls.Add(this.btnAdd);
            this.panelTacVu.Controls.Add(this.btnExcel);
            this.panelTacVu.Controls.Add(this.btnImportFromExcels);
            this.panelTacVu.Controls.Add(this.btnEdit);
            this.panelTacVu.Controls.Add(this.btnDelete);
            this.panelTacVu.Controls.Add(this.btnDoiTenNhom);
            this.panelTacVu.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelTacVu.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelTacVu.WrapContents = false;
            this.panelTacVu.Location = new System.Drawing.Point(800, 0);
            this.panelTacVu.Name = "panelTacVu";
            this.panelTacVu.Padding = new System.Windows.Forms.Padding(0, 16, 16, 0);
            this.panelTacVu.Size = new System.Drawing.Size(480, 56);
            this.panelTacVu.TabIndex = 3;
            // 
            // btnImportFromExcels
            // 
            this.btnImportFromExcels.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnImportFromExcels.Name = "btnImportFromExcels";
            this.btnImportFromExcels.UseVisualStyleBackColor = true;
            this.btnImportFromExcels.Size = new System.Drawing.Size(140, 25);
            this.btnImportFromExcels.TabIndex = 0;
            this.btnImportFromExcels.Text = "Nhập từ Excel";
            this.btnImportFromExcels.Click += new System.EventHandler(this.btnImportFromExcels_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Size = new System.Drawing.Size(130, 25);
            this.btnExcel.TabIndex = 1;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Size = new System.Drawing.Size(150, 25);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Thêm biển số";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit (ẩn: thao tác Sửa/Xóa nằm ở icon trên từng dòng; giữ nút để dùng chung logic và cờ quyền)
            // 
            this.btnEdit.Location = new System.Drawing.Point(0, -1);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Size = new System.Drawing.Size(40, 25);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.Visible = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(0, -1);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Size = new System.Drawing.Size(40, 25);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnDoiTenNhom
            // 
            this.btnDoiTenNhom.Location = new System.Drawing.Point(0, -1);
            this.btnDoiTenNhom.Name = "btnDoiTenNhom";
            this.btnDoiTenNhom.UseVisualStyleBackColor = true;
            this.btnDoiTenNhom.Size = new System.Drawing.Size(40, 25);
            this.btnDoiTenNhom.TabIndex = 5;
            this.btnDoiTenNhom.Text = "Đổi tên nhóm";
            this.btnDoiTenNhom.Visible = false;
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.picLoading);
            this.panelBody.Controls.Add(this.dataGridView1);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 56);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.panelBody.Size = new System.Drawing.Size(1280, 606);
            this.panelBody.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = headerStyle;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.dataGridView1.AlternatingRowsDefaultCellStyle = altRowStyle;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            cellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.DefaultCellStyle = cellStyle;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView1.ColumnHeadersHeight = 36;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 36;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STT,
            this.ID,
            this.PlateNumber,
            this.VehicleType,
            this.VehicleColor,
            this.VehicleBrand,
            this.VehicleModel,
            this.VehicelGroup,
            this.VehicleDetailInfo,
            this.OwnerCode,
            this.OwnerName,
            this.OwnerBirthday,
            this.OwnerSex,
            this.OwnerPhone,
            this.OwnerAddress,
            this.OwnerGroup,
            this.OwnerCompany,
            this.OwnerDeapartment,
            this.OwnerDetailInfo,
            this.Nhom,
            this.NgayPhatLenhTruyTim,
            this.DonViTruyTim,
            this.LyDoTruyTim,
            this.DonViCanCanhBao,
            this.BlackList,
            this.BlackListGroupName,
            this.WhiteList,
            this.WhiteListGroupName,
            this.Status,
            this.Description,
            this.colEdit,
            this.colDelete});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(16, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1248, 606);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDown);
            // 
            // STT
            // 
            this.STT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.STT.HeaderText = "STT";
            this.STT.Name = "STT";
            this.STT.ReadOnly = true;
            this.STT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.STT.Width = 50;
            // 
            // ID
            // 
            this.ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ID.Visible = false;
            this.ID.Width = 50;
            // 
            // PlateNumber
            // 
            this.PlateNumber.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.PlateNumber.HeaderText = "Biển số";
            this.PlateNumber.Name = "PlateNumber";
            this.PlateNumber.ReadOnly = true;
            this.PlateNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PlateNumber.Width = 130;
            // 
            // VehicleType
            // 
            this.VehicleType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.VehicleType.HeaderText = "Loại xe";
            this.VehicleType.Name = "VehicleType";
            this.VehicleType.ReadOnly = true;
            this.VehicleType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VehicleType.Width = 130;
            // 
            // VehicleColor
            // 
            this.VehicleColor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.VehicleColor.HeaderText = "Màu xe";
            this.VehicleColor.Name = "VehicleColor";
            this.VehicleColor.ReadOnly = true;
            this.VehicleColor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VehicleColor.Width = 110;
            // 
            // VehicleBrand
            // 
            this.VehicleBrand.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.VehicleBrand.HeaderText = "Nhãn hiệu xe";
            this.VehicleBrand.Name = "VehicleBrand";
            this.VehicleBrand.ReadOnly = true;
            this.VehicleBrand.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VehicleBrand.Width = 140;
            // 
            // VehicleModel
            // 
            this.VehicleModel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.VehicleModel.HeaderText = "Mã xe";
            this.VehicleModel.Name = "VehicleModel";
            this.VehicleModel.ReadOnly = true;
            this.VehicleModel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VehicleModel.Width = 120;
            // 
            // VehicelGroup
            // 
            this.VehicelGroup.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.VehicelGroup.HeaderText = "Nhóm xe";
            this.VehicelGroup.Name = "VehicelGroup";
            this.VehicelGroup.ReadOnly = true;
            this.VehicelGroup.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VehicelGroup.Width = 140;
            // 
            // VehicleDetailInfo
            // 
            this.VehicleDetailInfo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.VehicleDetailInfo.MinimumWidth = 120;
            this.VehicleDetailInfo.HeaderText = "Ghi chú";
            this.VehicleDetailInfo.Name = "VehicleDetailInfo";
            this.VehicleDetailInfo.ReadOnly = true;
            this.VehicleDetailInfo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VehicleDetailInfo.Width = 200;
            // 
            // OwnerCode
            // 
            this.OwnerCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerCode.HeaderText = "Định danh chủ xe";
            this.OwnerCode.Name = "OwnerCode";
            this.OwnerCode.ReadOnly = true;
            this.OwnerCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerCode.Visible = false;
            this.OwnerCode.Width = 200;
            // 
            // OwnerName
            // 
            this.OwnerName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerName.HeaderText = "Tên chủ xe";
            this.OwnerName.Name = "OwnerName";
            this.OwnerName.ReadOnly = true;
            this.OwnerName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerName.Width = 220;
            // 
            // OwnerBirthday
            // 
            this.OwnerBirthday.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerBirthday.HeaderText = "Ngày sinh";
            this.OwnerBirthday.Name = "OwnerBirthday";
            this.OwnerBirthday.ReadOnly = true;
            this.OwnerBirthday.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerBirthday.Visible = false;
            this.OwnerBirthday.Width = 110;
            // 
            // OwnerSex
            // 
            this.OwnerSex.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerSex.HeaderText = "Giới tính";
            this.OwnerSex.Name = "OwnerSex";
            this.OwnerSex.ReadOnly = true;
            this.OwnerSex.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerSex.Visible = false;
            this.OwnerSex.Width = 90;
            // 
            // OwnerPhone
            // 
            this.OwnerPhone.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerPhone.HeaderText = "Số điện thoại";
            this.OwnerPhone.Name = "OwnerPhone";
            this.OwnerPhone.ReadOnly = true;
            this.OwnerPhone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerPhone.Visible = false;
            this.OwnerPhone.Width = 140;
            // 
            // OwnerAddress
            // 
            this.OwnerAddress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerAddress.HeaderText = "Địa chỉ";
            this.OwnerAddress.Name = "OwnerAddress";
            this.OwnerAddress.ReadOnly = true;
            this.OwnerAddress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerAddress.Visible = false;
            this.OwnerAddress.Width = 200;
            // 
            // OwnerGroup
            // 
            this.OwnerGroup.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerGroup.HeaderText = "Nhóm chủ phương tiện";
            this.OwnerGroup.Name = "OwnerGroup";
            this.OwnerGroup.ReadOnly = true;
            this.OwnerGroup.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerGroup.Visible = false;
            this.OwnerGroup.Width = 200;
            // 
            // OwnerCompany
            // 
            this.OwnerCompany.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerCompany.HeaderText = "Đơn vị công tác";
            this.OwnerCompany.Name = "OwnerCompany";
            this.OwnerCompany.ReadOnly = true;
            this.OwnerCompany.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerCompany.Visible = false;
            this.OwnerCompany.Width = 200;
            // 
            // OwnerDeapartment
            // 
            this.OwnerDeapartment.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerDeapartment.HeaderText = "Phòng / bộ phận";
            this.OwnerDeapartment.Name = "OwnerDeapartment";
            this.OwnerDeapartment.ReadOnly = true;
            this.OwnerDeapartment.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerDeapartment.Visible = false;
            this.OwnerDeapartment.Width = 200;
            // 
            // OwnerDetailInfo
            // 
            this.OwnerDetailInfo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OwnerDetailInfo.HeaderText = "Thông tin chi tiết chủ xe";
            this.OwnerDetailInfo.Name = "OwnerDetailInfo";
            this.OwnerDetailInfo.ReadOnly = true;
            this.OwnerDetailInfo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OwnerDetailInfo.Visible = false;
            this.OwnerDetailInfo.Width = 240;
            // 
            // Nhom
            // 
            this.Nhom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Nhom.HeaderText = "Nhóm";
            this.Nhom.Name = "Nhom";
            this.Nhom.ReadOnly = true;
            this.Nhom.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Nhom.Visible = false;
            this.Nhom.Width = 100;
            // 
            // NgayPhatLenhTruyTim
            // 
            this.NgayPhatLenhTruyTim.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.NgayPhatLenhTruyTim.HeaderText = "Ngày phát lệnh truy tìm";
            this.NgayPhatLenhTruyTim.Name = "NgayPhatLenhTruyTim";
            this.NgayPhatLenhTruyTim.ReadOnly = true;
            this.NgayPhatLenhTruyTim.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NgayPhatLenhTruyTim.Visible = false;
            this.NgayPhatLenhTruyTim.Width = 180;
            // 
            // DonViTruyTim
            // 
            this.DonViTruyTim.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DonViTruyTim.HeaderText = "Đơn vị truy tìm";
            this.DonViTruyTim.Name = "DonViTruyTim";
            this.DonViTruyTim.ReadOnly = true;
            this.DonViTruyTim.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DonViTruyTim.Visible = false;
            this.DonViTruyTim.Width = 200;
            // 
            // LyDoTruyTim
            // 
            this.LyDoTruyTim.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.LyDoTruyTim.HeaderText = "Lý do truy tìm";
            this.LyDoTruyTim.Name = "LyDoTruyTim";
            this.LyDoTruyTim.ReadOnly = true;
            this.LyDoTruyTim.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.LyDoTruyTim.Visible = false;
            this.LyDoTruyTim.Width = 200;
            // 
            // DonViCanCanhBao
            // 
            this.DonViCanCanhBao.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DonViCanCanhBao.HeaderText = "Đơn vị cần cảnh báo";
            this.DonViCanCanhBao.Name = "DonViCanCanhBao";
            this.DonViCanCanhBao.ReadOnly = true;
            this.DonViCanCanhBao.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DonViCanCanhBao.Visible = false;
            this.DonViCanCanhBao.Width = 200;
            // 
            // BlackList
            // 
            this.BlackList.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.BlackList.HeaderText = "Danh sách đen";
            this.BlackList.Name = "BlackList";
            this.BlackList.ReadOnly = true;
            this.BlackList.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.BlackList.Visible = false;
            this.BlackList.Width = 100;
            // 
            // BlackListGroupName
            // 
            this.BlackListGroupName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.BlackListGroupName.HeaderText = "Tên nhóm danh sách đen";
            this.BlackListGroupName.Name = "BlackListGroupName";
            this.BlackListGroupName.ReadOnly = true;
            this.BlackListGroupName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.BlackListGroupName.Visible = false;
            this.BlackListGroupName.Width = 200;
            // 
            // WhiteList
            // 
            this.WhiteList.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.WhiteList.HeaderText = "Danh sách trắng";
            this.WhiteList.Name = "WhiteList";
            this.WhiteList.ReadOnly = true;
            this.WhiteList.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.WhiteList.Visible = false;
            this.WhiteList.Width = 100;
            // 
            // WhiteListGroupName
            // 
            this.WhiteListGroupName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.WhiteListGroupName.HeaderText = "Tên nhóm danh sách trắng";
            this.WhiteListGroupName.Name = "WhiteListGroupName";
            this.WhiteListGroupName.ReadOnly = true;
            this.WhiteListGroupName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.WhiteListGroupName.Visible = false;
            this.WhiteListGroupName.Width = 200;
            // 
            // Status
            // 
            this.Status.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Status.HeaderText = "Trạng thái";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            this.Status.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Status.Visible = false;
            this.Status.Width = 110;
            // 
            // Description
            // 
            this.Description.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Description.HeaderText = "Mô tả";
            this.Description.Name = "Description";
            this.Description.ReadOnly = true;
            this.Description.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Description.Visible = false;
            this.Description.Width = 240;
            // 
            // colEdit
            // 
            this.colEdit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colEdit.HeaderText = "";
            this.colEdit.MinimumWidth = 40;
            this.colEdit.Name = "colEdit";
            this.colEdit.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colEdit.ToolTipText = "Sửa";
            this.colEdit.Width = 40;
            // 
            // colDelete
            // 
            this.colDelete.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDelete.HeaderText = "";
            this.colDelete.MinimumWidth = 40;
            this.colDelete.Name = "colDelete";
            this.colDelete.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colDelete.ToolTipText = "Xóa";
            this.colDelete.Width = 40;
            // 
            // picLoading
            // 
            this.picLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Location = new System.Drawing.Point(560, 220);
            this.picLoading.Name = "picLoading";
            this.picLoading.Size = new System.Drawing.Size(120, 120);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading.TabIndex = 1;
            this.picLoading.TabStop = false;
            this.picLoading.Visible = false;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(100, 1);
            this.lineFooter.TabIndex = 99;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Controls.Add(this.toolStripPaging);
            this.panelFooter.Controls.Add(this.lblNumberRecord);
            this.panelFooter.Controls.Add(this.label6);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 664);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1280, 48);
            this.panelFooter.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label6.Location = new System.Drawing.Point(16, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 17);
            this.label6.TabIndex = 0;
            this.label6.Text = "Số bản ghi:";
            this.label6.Visible = false;
            // 
            // lblNumberRecord
            // 
            this.lblNumberRecord.AutoSize = true;
            this.lblNumberRecord.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblNumberRecord.Location = new System.Drawing.Point(16, 20);
            this.lblNumberRecord.Name = "lblNumberRecord";
            this.lblNumberRecord.Size = new System.Drawing.Size(15, 17);
            this.lblNumberRecord.TabIndex = 1;
            this.lblNumberRecord.Text = "";
            // 
            // toolStripPaging
            // 
            this.toolStripPaging.BackColor = System.Drawing.Color.Transparent;
            this.toolStripPaging.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStripPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripPaging.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStripPaging.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnFirst,
            this.btnBackward,
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripButton3,
            this.toolStripButton4,
            this.toolStripButton5,
            this.btnForward,
            this.btnLast});
            this.toolStripPaging.Location = new System.Drawing.Point(430, 12);
            this.toolStripPaging.Visible = false;
            this.toolStripPaging.Name = "toolStripPaging";
            this.toolStripPaging.Size = new System.Drawing.Size(420, 34);
            this.toolStripPaging.TabIndex = 2;
            // 
            // btnFirst
            // 
            this.btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnFirst.Text = "« Đầu";
            this.btnFirst.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnBackward
            // 
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnBackward.Text = "‹";
            this.btnBackward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton1.Text = "1";
            this.toolStripButton1.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton2.Text = "2";
            this.toolStripButton2.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton3.Text = "3";
            this.toolStripButton3.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton4.Text = "4";
            this.toolStripButton4.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton5.Text = "5";
            this.toolStripButton5.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnForward
            // 
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.Name = "btnForward";
            this.btnForward.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnForward.Text = "›";
            this.btnForward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnLast
            // 
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.Name = "btnLast";
            this.btnLast.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnLast.Text = "Cuối »";
            this.btnLast.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(1164, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Đóng";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // timerTaiDuLieu
            // 
            this.timerTaiDuLieu.Interval = 1000;
            this.timerTaiDuLieu.Tick += new System.EventHandler(this.timerTaiDuLieu_Tick);
            // 
            // taiDuLieuTuSQL_Worker
            // 
            this.taiDuLieuTuSQL_Worker.WorkerSupportsCancellation = true;
            this.taiDuLieuTuSQL_Worker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.taiDuLieuTuSQL_Worker_DoWork);
            this.taiDuLieuTuSQL_Worker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.taiDuLieuTuSQL_Worker_RunWorkerCompleted);
            // 
            // frmDanhSachXeCB
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDanhSachXeCB";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách phương tiện / biển số xe";
            this.Load += new System.EventHandler(this.frmDanhSachXeCB_Load);
            this.panelToolbar.ResumeLayout(false);
            this.panelTacVu.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.FlowLayoutPanel panelTacVu;
        private System.Windows.Forms.Button btnImportFromExcels;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDoiTenNhom;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn STT;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PlateNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn VehicleType;
        private System.Windows.Forms.DataGridViewTextBoxColumn VehicleColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn VehicleBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn VehicleModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn VehicelGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn VehicleDetailInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerBirthday;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerSex;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerCompany;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerDeapartment;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerDetailInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nhom;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayPhatLenhTruyTim;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViTruyTim;
        private System.Windows.Forms.DataGridViewTextBoxColumn LyDoTruyTim;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViCanCanhBao;
        private System.Windows.Forms.DataGridViewTextBoxColumn BlackList;
        private System.Windows.Forms.DataGridViewTextBoxColumn BlackListGroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn WhiteList;
        private System.Windows.Forms.DataGridViewTextBoxColumn WhiteListGroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private System.Windows.Forms.DataGridViewImageColumn colEdit;
        private System.Windows.Forms.DataGridViewImageColumn colDelete;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblNumberRecord;
        private System.Windows.Forms.ToolStrip toolStripPaging;
        private System.Windows.Forms.ToolStripButton btnFirst;
        private System.Windows.Forms.ToolStripButton btnBackward;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
        private System.Windows.Forms.ToolStripButton btnForward;
        private System.Windows.Forms.ToolStripButton btnLast;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Timer timerTaiDuLieu;
        private System.ComponentModel.BackgroundWorker taiDuLieuTuSQL_Worker;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    }
}
