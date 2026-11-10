namespace STM_CanhBao
{
    partial class frmTuKyThuats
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTuKyThuats));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cmiDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiClose = new System.Windows.Forms.ToolStripMenuItem();
            this.btnDelete = new System.Windows.Forms.Button();
            this.cmiEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.Stt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LoaiGiamSat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LoiGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoTaDiemGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSoHuongGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoTaHuongGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Baodong3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Baodong4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Baodong5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThanhPhoTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViQuanLy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPCamBS4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPCamBS5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPCamBS6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(152, 6);
            // 
            // cmiDelete
            // 
            this.cmiDelete.Enabled = false;
            this.cmiDelete.Name = "cmiDelete";
            this.cmiDelete.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.cmiDelete.Size = new System.Drawing.Size(155, 22);
            this.cmiDelete.Text = "Xóa";
            this.cmiDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // cmiClose
            // 
            this.cmiClose.Name = "cmiClose";
            this.cmiClose.Size = new System.Drawing.Size(155, 22);
            this.cmiClose.Text = "Đóng";
            this.cmiClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnDelete.Location = new System.Drawing.Point(185, 689);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(79, 36);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // cmiEdit
            // 
            this.cmiEdit.Enabled = false;
            this.cmiEdit.Name = "cmiEdit";
            this.cmiEdit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.cmiEdit.Size = new System.Drawing.Size(155, 22);
            this.cmiEdit.Text = "Sửa";
            this.cmiEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeight = 50;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Stt,
            this.ID,
            this.LoaiGiamSat,
            this.LoiGS,
            this.MoTaDiemGS,
            this.MaSoHuongGS,
            this.MoTaHuongGS,
            this.Baodong3,
            this.Baodong4,
            this.Baodong5,
            this.ThanhPhoTinh,
            this.DonViQuanLy,
            this.GhiChu,
            this.IPCamBS4,
            this.IPCamBS5,
            this.IPCamBS6});
            this.dataGridView.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.Location = new System.Drawing.Point(12, 39);
            this.dataGridView.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowHeadersWidth = 50;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(1539, 642);
            this.dataGridView.TabIndex = 7;
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridView.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseDown);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmiAdd,
            this.cmiEdit,
            this.cmiDelete,
            this.toolStripSeparator1,
            this.cmiClose});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(156, 98);
            // 
            // cmiAdd
            // 
            this.cmiAdd.Name = "cmiAdd";
            this.cmiAdd.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.cmiAdd.Size = new System.Drawing.Size(155, 22);
            this.cmiAdd.Text = "Thêm";
            this.cmiAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnAdd.Location = new System.Drawing.Point(13, 689);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(79, 36);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEdit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnEdit.Location = new System.Drawing.Point(99, 689);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(79, 36);
            this.btnEdit.TabIndex = 9;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnClose
            // 
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(1472, 689);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(79, 28);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label9.Dock = System.Windows.Forms.DockStyle.Top;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(0, 0);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(1564, 31);
            this.label9.TabIndex = 149;
            this.label9.Text = "DANH SÁCH TỦ KỸ THUẬT";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Stt
            // 
            this.Stt.HeaderText = "Stt";
            this.Stt.Name = "Stt";
            this.Stt.ReadOnly = true;
            this.Stt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Stt.Width = 80;
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Visible = false;
            // 
            // LoaiGiamSat
            // 
            this.LoaiGiamSat.FillWeight = 150F;
            this.LoaiGiamSat.HeaderText = "Loại Tủ";
            this.LoaiGiamSat.Name = "LoaiGiamSat";
            this.LoaiGiamSat.ReadOnly = true;
            this.LoaiGiamSat.Width = 150;
            // 
            // LoiGS
            // 
            this.LoiGS.HeaderText = "Vị Trí";
            this.LoiGS.Name = "LoiGS";
            this.LoiGS.ReadOnly = true;
            this.LoiGS.Width = 300;
            // 
            // MoTaDiemGS
            // 
            this.MoTaDiemGS.HeaderText = "IP Adam";
            this.MoTaDiemGS.Name = "MoTaDiemGS";
            this.MoTaDiemGS.ReadOnly = true;
            this.MoTaDiemGS.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // MaSoHuongGS
            // 
            this.MaSoHuongGS.HeaderText = "Bộ báo động 1";
            this.MaSoHuongGS.Name = "MaSoHuongGS";
            this.MaSoHuongGS.ReadOnly = true;
            this.MaSoHuongGS.Width = 200;
            // 
            // MoTaHuongGS
            // 
            this.MoTaHuongGS.HeaderText = "Bộ báo động 2";
            this.MoTaHuongGS.Name = "MoTaHuongGS";
            this.MoTaHuongGS.ReadOnly = true;
            this.MoTaHuongGS.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MoTaHuongGS.Width = 200;
            // 
            // Baodong3
            // 
            this.Baodong3.HeaderText = "Bộ báo động 3";
            this.Baodong3.Name = "Baodong3";
            this.Baodong3.ReadOnly = true;
            this.Baodong3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Baodong3.Width = 200;
            // 
            // Baodong4
            // 
            this.Baodong4.HeaderText = "Bộ báo động 4";
            this.Baodong4.Name = "Baodong4";
            this.Baodong4.ReadOnly = true;
            this.Baodong4.Width = 200;
            // 
            // Baodong5
            // 
            this.Baodong5.HeaderText = "Bộ báo động 5";
            this.Baodong5.Name = "Baodong5";
            this.Baodong5.ReadOnly = true;
            this.Baodong5.Width = 200;
            // 
            // ThanhPhoTinh
            // 
            this.ThanhPhoTinh.HeaderText = "Cam 1";
            this.ThanhPhoTinh.Name = "ThanhPhoTinh";
            this.ThanhPhoTinh.ReadOnly = true;
            this.ThanhPhoTinh.Width = 150;
            // 
            // DonViQuanLy
            // 
            this.DonViQuanLy.HeaderText = "Cam 2";
            this.DonViQuanLy.Name = "DonViQuanLy";
            this.DonViQuanLy.ReadOnly = true;
            this.DonViQuanLy.Width = 150;
            // 
            // GhiChu
            // 
            this.GhiChu.HeaderText = "Cam 3";
            this.GhiChu.Name = "GhiChu";
            this.GhiChu.ReadOnly = true;
            this.GhiChu.Width = 150;
            // 
            // IPCamBS4
            // 
            this.IPCamBS4.HeaderText = "Cam 4";
            this.IPCamBS4.Name = "IPCamBS4";
            this.IPCamBS4.ReadOnly = true;
            this.IPCamBS4.Width = 150;
            // 
            // IPCamBS5
            // 
            this.IPCamBS5.HeaderText = "Cam 5";
            this.IPCamBS5.Name = "IPCamBS5";
            this.IPCamBS5.ReadOnly = true;
            this.IPCamBS5.Width = 150;
            // 
            // IPCamBS6
            // 
            this.IPCamBS6.HeaderText = "Cam 6";
            this.IPCamBS6.Name = "IPCamBS6";
            this.IPCamBS6.ReadOnly = true;
            this.IPCamBS6.Width = 150;
            // 
            // frmTuKyThuats
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1564, 730);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTuKyThuats";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh Sách Tủ Kỹ Thuật";
            this.Load += new System.EventHandler(this.frmCustomers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem cmiDelete;
        private System.Windows.Forms.ToolStripMenuItem cmiClose;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ToolStripMenuItem cmiEdit;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cmiAdd;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Stt;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoaiGiamSat;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoiGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoTaDiemGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoHuongGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoTaHuongGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn Baodong3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Baodong4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Baodong5;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThanhPhoTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViQuanLy;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChu;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPCamBS4;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPCamBS5;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPCamBS6;
    }
}