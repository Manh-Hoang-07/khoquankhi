namespace STM_CanhBao.Forms.Setup
{
    partial class frmTuKyThuat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTuKyThuat));
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.numMaTu = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.txtViTri = new System.Windows.Forms.TextBox();
            this.gbBaoDong = new System.Windows.Forms.GroupBox();
            this.btnThemBaoDong = new System.Windows.Forms.Button();
            this.dgvBaoDong = new System.Windows.Forms.DataGridView();
            this.colSttBD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBoIO = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colKenh = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colTenBaoDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colXoaBaoDong = new System.Windows.Forms.DataGridViewImageColumn();
            this.colSttCam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbCamera = new System.Windows.Forms.GroupBox();
            this.btnThemCam = new System.Windows.Forms.Button();
            this.dgvCam = new System.Windows.Forms.DataGridView();
            this.colIPCam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenCam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colXoaCam = new System.Windows.Forms.DataGridViewImageColumn();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMaTu)).BeginInit();
            this.gbBaoDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoDong)).BeginInit();
            this.gbCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCam)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(700, 45);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "TỦ KỸ THUẬT";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 63);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 20);
            this.label8.TabIndex = 1;
            this.label8.Text = "Mã tủ";
            // 
            // numMaTu
            // 
            this.numMaTu.Location = new System.Drawing.Point(100, 60);
            this.numMaTu.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numMaTu.Name = "numMaTu";
            this.numMaTu.Size = new System.Drawing.Size(90, 26);
            this.numMaTu.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Vị trí";
            // 
            // txtViTri
            // 
            this.txtViTri.Location = new System.Drawing.Point(100, 94);
            this.txtViTri.MaxLength = 200;
            this.txtViTri.Name = "txtViTri";
            this.txtViTri.Size = new System.Drawing.Size(580, 26);
            this.txtViTri.TabIndex = 4;
            // 
            // gbBaoDong
            // 
            this.gbBaoDong.Controls.Add(this.btnThemBaoDong);
            this.gbBaoDong.Controls.Add(this.dgvBaoDong);
            this.gbBaoDong.ForeColor = System.Drawing.Color.Purple;
            this.gbBaoDong.Location = new System.Drawing.Point(12, 130);
            this.gbBaoDong.Name = "gbBaoDong";
            this.gbBaoDong.Size = new System.Drawing.Size(676, 280);
            this.gbBaoDong.TabIndex = 5;
            this.gbBaoDong.TabStop = false;
            this.gbBaoDong.Text = "Thiết bị ADAM / Báo động";
            // 
            // btnThemBaoDong
            // 
            this.btnThemBaoDong.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnThemBaoDong.Location = new System.Drawing.Point(10, 206);
            this.btnThemBaoDong.Name = "btnThemBaoDong";
            this.btnThemBaoDong.Size = new System.Drawing.Size(170, 33);
            this.btnThemBaoDong.TabIndex = 1;
            this.btnThemBaoDong.Text = "+ Thêm báo động";
            this.btnThemBaoDong.UseVisualStyleBackColor = true;
            this.btnThemBaoDong.Click += new System.EventHandler(this.btnThemBaoDong_Click);
            // 
            // dgvBaoDong
            // 
            this.dgvBaoDong.AllowUserToAddRows = false;
            this.dgvBaoDong.AllowUserToDeleteRows = false;
            this.dgvBaoDong.AllowUserToResizeRows = false;
            this.dgvBaoDong.BackgroundColor = System.Drawing.Color.White;
            this.dgvBaoDong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaoDong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSttBD,
            this.colBoIO,
            this.colKenh,
            this.colTenBaoDong,
            this.colXoaBaoDong});
            this.dgvBaoDong.Location = new System.Drawing.Point(10, 28);
            this.dgvBaoDong.MultiSelect = false;
            this.dgvBaoDong.Name = "dgvBaoDong";
            this.dgvBaoDong.RowHeadersVisible = false;
            this.dgvBaoDong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBaoDong.Size = new System.Drawing.Size(656, 168);
            this.dgvBaoDong.TabIndex = 0;
            this.dgvBaoDong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBaoDong_CellClick);
            this.dgvBaoDong.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBaoDong_CellValueChanged);
            this.dgvBaoDong.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvBaoDong_CurrentCellDirtyStateChanged);
            this.dgvBaoDong.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_DataError);
            // 
            // colSttBD
            // 
            this.colSttBD.HeaderText = "STT";
            this.colSttBD.Name = "colSttBD";
            this.colSttBD.ReadOnly = true;
            this.colSttBD.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSttBD.Width = 50;
            // 
            // colBoIO
            // 
            this.colBoIO.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colBoIO.HeaderText = "Bộ IO (chọn từ danh sách)";
            this.colBoIO.Name = "colBoIO";
            this.colBoIO.Width = 260;
            // 
            // colKenh
            // 
            this.colKenh.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colKenh.HeaderText = "Input IO";
            this.colKenh.Name = "colKenh";
            this.colKenh.Width = 90;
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
            this.colXoaBaoDong.HeaderText = "";
            this.colXoaBaoDong.Name = "colXoaBaoDong";
            this.colXoaBaoDong.ToolTipText = "Xóa dòng";
            this.colXoaBaoDong.Width = 46;
            // 
            // colSttCam
            // 
            this.colSttCam.HeaderText = "STT";
            this.colSttCam.Name = "colSttCam";
            this.colSttCam.ReadOnly = true;
            this.colSttCam.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSttCam.Width = 50;
            // 
            // gbCamera
            // 
            this.gbCamera.Controls.Add(this.btnThemCam);
            this.gbCamera.Controls.Add(this.dgvCam);
            this.gbCamera.ForeColor = System.Drawing.Color.Purple;
            this.gbCamera.Location = new System.Drawing.Point(12, 420);
            this.gbCamera.Name = "gbCamera";
            this.gbCamera.Size = new System.Drawing.Size(676, 220);
            this.gbCamera.TabIndex = 6;
            this.gbCamera.TabStop = false;
            this.gbCamera.Text = "Danh sách camera";
            // 
            // btnThemCam
            // 
            this.btnThemCam.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnThemCam.Location = new System.Drawing.Point(10, 174);
            this.btnThemCam.Name = "btnThemCam";
            this.btnThemCam.Size = new System.Drawing.Size(170, 33);
            this.btnThemCam.TabIndex = 1;
            this.btnThemCam.Text = "+ Thêm camera";
            this.btnThemCam.UseVisualStyleBackColor = true;
            this.btnThemCam.Click += new System.EventHandler(this.btnThemCam_Click);
            // 
            // dgvCam
            // 
            this.dgvCam.AllowUserToAddRows = false;
            this.dgvCam.AllowUserToDeleteRows = false;
            this.dgvCam.AllowUserToResizeRows = false;
            this.dgvCam.BackgroundColor = System.Drawing.Color.White;
            this.dgvCam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCam.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSttCam,
            this.colIPCam,
            this.colTenCam,
            this.colXoaCam});
            this.dgvCam.Location = new System.Drawing.Point(10, 28);
            this.dgvCam.MultiSelect = false;
            this.dgvCam.Name = "dgvCam";
            this.dgvCam.RowHeadersVisible = false;
            this.dgvCam.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCam.Size = new System.Drawing.Size(656, 136);
            this.dgvCam.TabIndex = 0;
            this.dgvCam.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCam_CellClick);
            // 
            // colIPCam
            // 
            this.colIPCam.HeaderText = "IP Cam";
            this.colIPCam.MaxInputLength = 50;
            this.colIPCam.Name = "colIPCam";
            this.colIPCam.Width = 200;
            // 
            // colTenCam
            // 
            this.colTenCam.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTenCam.HeaderText = "Tên cam";
            this.colTenCam.MaxInputLength = 200;
            this.colTenCam.Name = "colTenCam";
            // 
            // colXoaCam
            // 
            this.colXoaCam.HeaderText = "";
            this.colXoaCam.Name = "colXoaCam";
            this.colXoaCam.ToolTipText = "Xóa dòng";
            this.colXoaCam.Width = 46;
            // 
            // btnOK
            // 
            this.btnOK.Image = ((System.Drawing.Image)(resources.GetObject("btnOK.Image")));
            this.btnOK.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnOK.Location = new System.Drawing.Point(480, 652);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 35);
            this.btnOK.TabIndex = 7;
            this.btnOK.Text = "Đồng ý";
            this.btnOK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCancel.Location = new System.Drawing.Point(588, 652);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Hủy bỏ";
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // frmTuKyThuat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(700, 700);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.gbCamera);
            this.Controls.Add(this.gbBaoDong);
            this.Controls.Add(this.txtViTri);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numMaTu);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTuKyThuat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tủ Kỹ Thuật";
            this.Load += new System.EventHandler(this.frmCustomer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numMaTu)).EndInit();
            this.gbBaoDong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoDong)).EndInit();
            this.gbCamera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCam)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numMaTu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtViTri;
        private System.Windows.Forms.GroupBox gbBaoDong;
        private System.Windows.Forms.Button btnThemBaoDong;
        private System.Windows.Forms.DataGridView dgvBaoDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSttBD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSttCam;
        private System.Windows.Forms.DataGridViewComboBoxColumn colBoIO;
        private System.Windows.Forms.DataGridViewComboBoxColumn colKenh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenBaoDong;
        private System.Windows.Forms.DataGridViewImageColumn colXoaBaoDong;
        private System.Windows.Forms.GroupBox gbCamera;
        private System.Windows.Forms.Button btnThemCam;
        private System.Windows.Forms.DataGridView dgvCam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIPCam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenCam;
        private System.Windows.Forms.DataGridViewImageColumn colXoaCam;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
