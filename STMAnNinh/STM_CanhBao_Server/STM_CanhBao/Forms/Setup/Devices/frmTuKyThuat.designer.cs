namespace STM_CanhBao.Forms.Setup.Devices
{
    partial class frmTuKyThuat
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
            System.Windows.Forms.DataGridViewCellStyle dgvBaoDongAlt = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvBaoDongHead = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvBaoDongCell = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvCamAlt = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvCamHead = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvCamCell = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colSttBDStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colXoaBaoDongStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colSttCamStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colXoaCamStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lineThongTin = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.numMaTu = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.txtViTri = new System.Windows.Forms.TextBox();
            this.lblBaoDong = new System.Windows.Forms.Label();
            this.lineBaoDong = new System.Windows.Forms.Label();
            this.btnThemBaoDong = new System.Windows.Forms.Button();
            this.dgvBaoDong = new System.Windows.Forms.DataGridView();
            this.colSttBD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBoIO = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colKenh = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colTenBaoDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colXoaBaoDong = new System.Windows.Forms.DataGridViewImageColumn();
            this.lblCamera = new System.Windows.Forms.Label();
            this.lineCamera = new System.Windows.Forms.Label();
            this.btnThemCam = new System.Windows.Forms.Button();
            this.dgvCam = new System.Windows.Forms.DataGridView();
            this.colSttCam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIPCam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenCam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colXoaCam = new System.Windows.Forms.DataGridViewImageColumn();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaTu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoDong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCam)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblThongTin);
            this.panelBody.Controls.Add(this.lineThongTin);
            this.panelBody.Controls.Add(this.label8);
            this.panelBody.Controls.Add(this.numMaTu);
            this.panelBody.Controls.Add(this.label4);
            this.panelBody.Controls.Add(this.txtViTri);
            this.panelBody.Controls.Add(this.lblBaoDong);
            this.panelBody.Controls.Add(this.lineBaoDong);
            this.panelBody.Controls.Add(this.btnThemBaoDong);
            this.panelBody.Controls.Add(this.dgvBaoDong);
            this.panelBody.Controls.Add(this.lblCamera);
            this.panelBody.Controls.Add(this.lineCamera);
            this.panelBody.Controls.Add(this.btnThemCam);
            this.panelBody.Controls.Add(this.dgvCam);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(760, 564);
            this.panelBody.TabIndex = 0;
            // 
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblThongTin.Location = new System.Drawing.Point(16, 12);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(150, 17);
            this.lblThongTin.Text = "Thông tin tủ kỹ thuật";
            // 
            // lineThongTin
            // 
            this.lineThongTin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineThongTin.Location = new System.Drawing.Point(174, 21);
            this.lineThongTin.Name = "lineThongTin";
            this.lineThongTin.Size = new System.Drawing.Size(570, 1);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(28, 47);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(42, 17);
            this.label8.Text = "Mã tủ";
            // 
            // numMaTu
            // 
            this.numMaTu.Location = new System.Drawing.Point(140, 44);
            this.numMaTu.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numMaTu.Name = "numMaTu";
            this.numMaTu.Size = new System.Drawing.Size(100, 25);
            this.numMaTu.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 17);
            this.label4.Text = "Vị trí";
            // 
            // txtViTri
            // 
            this.txtViTri.Location = new System.Drawing.Point(140, 82);
            this.txtViTri.MaxLength = 200;
            this.txtViTri.Name = "txtViTri";
            this.txtViTri.Size = new System.Drawing.Size(604, 25);
            this.txtViTri.TabIndex = 1;
            // 
            // lblBaoDong
            // 
            this.lblBaoDong.AutoSize = true;
            this.lblBaoDong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBaoDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblBaoDong.Location = new System.Drawing.Point(16, 130);
            this.lblBaoDong.Name = "lblBaoDong";
            this.lblBaoDong.Size = new System.Drawing.Size(215, 17);
            this.lblBaoDong.Text = "Điểm báo động (thiết bị ADAM)";
            // 
            // lineBaoDong
            // 
            this.lineBaoDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineBaoDong.Location = new System.Drawing.Point(239, 139);
            this.lineBaoDong.Name = "lineBaoDong";
            this.lineBaoDong.Size = new System.Drawing.Size(333, 1);
            // 
            // btnThemBaoDong
            // 
            this.btnThemBaoDong.Location = new System.Drawing.Point(584, 125);
            this.btnThemBaoDong.Name = "btnThemBaoDong";
            this.btnThemBaoDong.Size = new System.Drawing.Size(160, 27);
            this.btnThemBaoDong.TabIndex = 2;
            this.btnThemBaoDong.Text = "Thêm báo động";
            this.btnThemBaoDong.UseVisualStyleBackColor = true;
            this.btnThemBaoDong.Click += new System.EventHandler(this.btnThemBaoDong_Click);
            // 
            // dgvBaoDong
            // 
            this.dgvBaoDong.AllowUserToAddRows = false;
            this.dgvBaoDong.AllowUserToDeleteRows = false;
            this.dgvBaoDong.AllowUserToResizeRows = false;
            dgvBaoDongAlt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            dgvBaoDongAlt.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(252)))));
            dgvBaoDongAlt.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.dgvBaoDong.AlternatingRowsDefaultCellStyle = dgvBaoDongAlt;
            this.dgvBaoDong.BackgroundColor = System.Drawing.Color.White;
            this.dgvBaoDong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvBaoDong.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBaoDong.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvBaoDongHead.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvBaoDongHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            dgvBaoDongHead.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dgvBaoDongHead.ForeColor = System.Drawing.Color.White;
            dgvBaoDongHead.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dgvBaoDongHead.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            dgvBaoDongHead.SelectionForeColor = System.Drawing.Color.White;
            this.dgvBaoDong.ColumnHeadersDefaultCellStyle = dgvBaoDongHead;
            this.dgvBaoDong.ColumnHeadersHeight = 34;
            this.dgvBaoDong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBaoDong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSttBD,
            this.colBoIO,
            this.colKenh,
            this.colTenBaoDong,
            this.colXoaBaoDong});
            dgvBaoDongCell.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvBaoDongCell.BackColor = System.Drawing.Color.White;
            dgvBaoDongCell.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvBaoDongCell.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            dgvBaoDongCell.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dgvBaoDongCell.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(252)))));
            dgvBaoDongCell.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            dgvBaoDongCell.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBaoDong.DefaultCellStyle = dgvBaoDongCell;
            this.dgvBaoDong.EnableHeadersVisualStyles = false;
            this.dgvBaoDong.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.dgvBaoDong.Location = new System.Drawing.Point(16, 162);
            this.dgvBaoDong.MultiSelect = false;
            this.dgvBaoDong.Name = "dgvBaoDong";
            this.dgvBaoDong.RowHeadersVisible = false;
            this.dgvBaoDong.RowTemplate.Height = 32;
            this.dgvBaoDong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBaoDong.Size = new System.Drawing.Size(728, 186);
            this.dgvBaoDong.TabIndex = 3;
            this.dgvBaoDong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBaoDong_CellClick);
            this.dgvBaoDong.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBaoDong_CellValueChanged);
            this.dgvBaoDong.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvBaoDong_CurrentCellDirtyStateChanged);
            this.dgvBaoDong.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_DataError);
            // 
            // colSttBD
            // 
            colSttBDStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colSttBDStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.colSttBD.DefaultCellStyle = colSttBDStyle;
            this.colSttBD.HeaderText = "STT";
            this.colSttBD.Name = "colSttBD";
            this.colSttBD.ReadOnly = true;
            this.colSttBD.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSttBD.Width = 50;
            // 
            // colBoIO
            // 
            this.colBoIO.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.colBoIO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colBoIO.HeaderText = "Bộ IO";
            this.colBoIO.Name = "colBoIO";
            this.colBoIO.Width = 260;
            // 
            // colKenh
            // 
            this.colKenh.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.colKenh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colKenh.HeaderText = "Kênh input";
            this.colKenh.Name = "colKenh";
            this.colKenh.Width = 110;
            // 
            // colTenBaoDong
            // 
            this.colTenBaoDong.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTenBaoDong.HeaderText = "Tên bộ báo động";
            this.colTenBaoDong.MaxInputLength = 200;
            this.colTenBaoDong.Name = "colTenBaoDong";
            // 
            // colXoaBaoDong
            // 
            colXoaBaoDongStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colXoaBaoDongStyle.NullValue = null;
            colXoaBaoDongStyle.Padding = new System.Windows.Forms.Padding(0);
            this.colXoaBaoDong.DefaultCellStyle = colXoaBaoDongStyle;
            this.colXoaBaoDong.HeaderText = "";
            this.colXoaBaoDong.Name = "colXoaBaoDong";
            this.colXoaBaoDong.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colXoaBaoDong.ToolTipText = "Xóa dòng";
            this.colXoaBaoDong.Width = 40;
            // 
            // lblCamera
            // 
            this.lblCamera.AutoSize = true;
            this.lblCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCamera.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblCamera.Location = new System.Drawing.Point(16, 368);
            this.lblCamera.Name = "lblCamera";
            this.lblCamera.Size = new System.Drawing.Size(58, 17);
            this.lblCamera.Text = "Camera";
            // 
            // lineCamera
            // 
            this.lineCamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineCamera.Location = new System.Drawing.Point(82, 377);
            this.lineCamera.Name = "lineCamera";
            this.lineCamera.Size = new System.Drawing.Size(490, 1);
            // 
            // btnThemCam
            // 
            this.btnThemCam.Location = new System.Drawing.Point(584, 363);
            this.btnThemCam.Name = "btnThemCam";
            this.btnThemCam.Size = new System.Drawing.Size(160, 27);
            this.btnThemCam.TabIndex = 4;
            this.btnThemCam.Text = "Thêm camera";
            this.btnThemCam.UseVisualStyleBackColor = true;
            this.btnThemCam.Click += new System.EventHandler(this.btnThemCam_Click);
            // 
            // dgvCam
            // 
            this.dgvCam.AllowUserToAddRows = false;
            this.dgvCam.AllowUserToDeleteRows = false;
            this.dgvCam.AllowUserToResizeRows = false;
            dgvCamAlt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            dgvCamAlt.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(252)))));
            dgvCamAlt.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.dgvCam.AlternatingRowsDefaultCellStyle = dgvCamAlt;
            this.dgvCam.BackgroundColor = System.Drawing.Color.White;
            this.dgvCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCam.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCam.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvCamHead.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvCamHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            dgvCamHead.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dgvCamHead.ForeColor = System.Drawing.Color.White;
            dgvCamHead.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dgvCamHead.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            dgvCamHead.SelectionForeColor = System.Drawing.Color.White;
            this.dgvCam.ColumnHeadersDefaultCellStyle = dgvCamHead;
            this.dgvCam.ColumnHeadersHeight = 34;
            this.dgvCam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCam.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSttCam,
            this.colIPCam,
            this.colTenCam,
            this.colXoaCam});
            dgvCamCell.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvCamCell.BackColor = System.Drawing.Color.White;
            dgvCamCell.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvCamCell.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            dgvCamCell.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dgvCamCell.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(252)))));
            dgvCamCell.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            dgvCamCell.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCam.DefaultCellStyle = dgvCamCell;
            this.dgvCam.EnableHeadersVisualStyles = false;
            this.dgvCam.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.dgvCam.Location = new System.Drawing.Point(16, 400);
            this.dgvCam.MultiSelect = false;
            this.dgvCam.Name = "dgvCam";
            this.dgvCam.RowHeadersVisible = false;
            this.dgvCam.RowTemplate.Height = 32;
            this.dgvCam.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCam.Size = new System.Drawing.Size(728, 148);
            this.dgvCam.TabIndex = 5;
            this.dgvCam.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCam_CellClick);
            // 
            // colSttCam
            // 
            colSttCamStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colSttCamStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.colSttCam.DefaultCellStyle = colSttCamStyle;
            this.colSttCam.HeaderText = "STT";
            this.colSttCam.Name = "colSttCam";
            this.colSttCam.ReadOnly = true;
            this.colSttCam.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSttCam.Width = 50;
            // 
            // colIPCam
            // 
            this.colIPCam.HeaderText = "IP camera";
            this.colIPCam.MaxInputLength = 50;
            this.colIPCam.Name = "colIPCam";
            this.colIPCam.Width = 200;
            // 
            // colTenCam
            // 
            this.colTenCam.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTenCam.HeaderText = "Tên camera";
            this.colTenCam.MaxInputLength = 200;
            this.colTenCam.Name = "colTenCam";
            // 
            // colXoaCam
            // 
            colXoaCamStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colXoaCamStyle.NullValue = null;
            colXoaCamStyle.Padding = new System.Windows.Forms.Padding(0);
            this.colXoaCam.DefaultCellStyle = colXoaCamStyle;
            this.colXoaCam.HeaderText = "";
            this.colXoaCam.Name = "colXoaCam";
            this.colXoaCam.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colXoaCam.ToolTipText = "Xóa dòng";
            this.colXoaCam.Width = 40;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 564);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(760, 48);
            this.panelFooter.TabIndex = 1;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(760, 1);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(562, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(656, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // frmTuKyThuat
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(760, 612);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTuKyThuat";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin tủ kỹ thuật";
            this.Load += new System.EventHandler(this.frmCustomer_Load);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaTu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoDong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCam)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lineThongTin;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numMaTu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtViTri;
        private System.Windows.Forms.Label lblBaoDong;
        private System.Windows.Forms.Label lineBaoDong;
        private System.Windows.Forms.Button btnThemBaoDong;
        private System.Windows.Forms.DataGridView dgvBaoDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSttBD;
        private System.Windows.Forms.DataGridViewComboBoxColumn colBoIO;
        private System.Windows.Forms.DataGridViewComboBoxColumn colKenh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenBaoDong;
        private System.Windows.Forms.DataGridViewImageColumn colXoaBaoDong;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.Label lineCamera;
        private System.Windows.Forms.Button btnThemCam;
        private System.Windows.Forms.DataGridView dgvCam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSttCam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIPCam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenCam;
        private System.Windows.Forms.DataGridViewImageColumn colXoaCam;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
