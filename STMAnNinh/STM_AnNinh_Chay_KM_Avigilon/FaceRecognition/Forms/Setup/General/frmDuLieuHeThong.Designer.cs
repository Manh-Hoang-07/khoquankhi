namespace STM_AnNinh.Forms.Setup.General
{
    partial class frmDuLieuHeThong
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
            this.tabNhom = new System.Windows.Forms.TabPage();
            this.panelNhom = new System.Windows.Forms.Panel();
            this.lblNhom = new System.Windows.Forms.Label();
            this.btnThemNhom = new System.Windows.Forms.Button();
            this.dgvNhom = new System.Windows.Forms.DataGridView();
            this.dgvNhomStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvNhomName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvNhomEdit = new System.Windows.Forms.DataGridViewImageColumn();
            this.dgvNhomDelete = new System.Windows.Forms.DataGridViewImageColumn();
            this.tabGhiChu = new System.Windows.Forms.TabPage();
            this.panelGhiChu = new System.Windows.Forms.Panel();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.btnThemGhiChu = new System.Windows.Forms.Button();
            this.dgvGhiChu = new System.Windows.Forms.DataGridView();
            this.dgvGhiChuStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvGhiChuName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvGhiChuEdit = new System.Windows.Forms.DataGridViewImageColumn();
            this.dgvGhiChuDelete = new System.Windows.Forms.DataGridViewImageColumn();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabNhom.SuspendLayout();
            this.panelNhom.SuspendLayout();
            this.tabGhiChu.SuspendLayout();
            this.panelGhiChu.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGhiChu)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabNhom);
            this.tabControl1.Controls.Add(this.tabGhiChu);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabControl1.Location = new System.Drawing.Point(16, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(728, 500);
            this.tabControl1.TabIndex = 0;
            // 
            // tabNhom
            // 
            this.tabNhom.BackColor = System.Drawing.Color.White;
            this.tabNhom.Controls.Add(this.panelNhom);
            this.tabNhom.Location = new System.Drawing.Point(4, 26);
            this.tabNhom.Name = "tabNhom";
            this.tabNhom.Padding = new System.Windows.Forms.Padding(8);
            this.tabNhom.Size = new System.Drawing.Size(720, 454);
            this.tabNhom.TabIndex = 0;
            this.tabNhom.Text = "Danh sách nhóm";
            // 
            // panelNhom
            // 
            this.panelNhom.BackColor = System.Drawing.Color.White;
            this.panelNhom.Controls.Add(this.dgvNhom);
            this.panelNhom.Controls.Add(this.btnThemNhom);
            this.panelNhom.Controls.Add(this.lblNhom);
            this.panelNhom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNhom.Location = new System.Drawing.Point(8, 8);
            this.panelNhom.Name = "panelNhom";
            this.panelNhom.Size = new System.Drawing.Size(704, 438);
            this.panelNhom.TabIndex = 0;
            // 
            // lblNhom
            // 
            this.lblNhom.AutoSize = true;
            this.lblNhom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNhom.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblNhom.Location = new System.Drawing.Point(0, 12);
            this.lblNhom.Name = "lblNhom";
            this.lblNhom.Size = new System.Drawing.Size(300, 15);
            this.lblNhom.TabIndex = 0;
            this.lblNhom.Text = "Nhóm đối tượng dùng khi khai báo khuôn mặt cảnh báo";
            // 
            // btnThemNhom
            // 
            this.btnThemNhom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemNhom.Location = new System.Drawing.Point(564, 8);
            this.btnThemNhom.Name = "btnThemNhom";
            this.btnThemNhom.Size = new System.Drawing.Size(140, 25);
            this.btnThemNhom.TabIndex = 1;
            this.btnThemNhom.Text = "Thêm nhóm";
            this.btnThemNhom.UseVisualStyleBackColor = true;
            this.btnThemNhom.Click += new System.EventHandler(this.btnThemNhom_Click);
            // 
            // dgvNhom
            // 
            this.dgvNhom.AllowUserToAddRows = false;
            this.dgvNhom.AllowUserToDeleteRows = false;
            this.dgvNhom.AllowUserToResizeRows = false;
            this.dgvNhom.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNhom.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNhom.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvNhom.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvNhom.ColumnHeadersHeight = 32;
            this.dgvNhom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvNhom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvNhomStt,
            this.dgvNhomName,
            this.dgvNhomEdit,
            this.dgvNhomDelete});
            this.dgvNhom.EnableHeadersVisualStyles = false;
            this.dgvNhom.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dgvNhom.Location = new System.Drawing.Point(0, 48);
            this.dgvNhom.MultiSelect = false;
            this.dgvNhom.Name = "dgvNhom";
            this.dgvNhom.ReadOnly = true;
            this.dgvNhom.RowHeadersVisible = false;
            this.dgvNhom.RowTemplate.Height = 36;
            this.dgvNhom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhom.Size = new System.Drawing.Size(704, 390);
            this.dgvNhom.TabIndex = 2;
            this.dgvNhom.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ListGrid_CellClick);
            this.dgvNhom.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ListGrid_CellDoubleClick);
            this.dgvNhom.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.ListGrid_CellMouseDown);
            // 
            // dgvNhomStt
            // 
            this.dgvNhomStt.HeaderText = "STT";
            this.dgvNhomStt.Name = "dgvNhomStt";
            this.dgvNhomStt.ReadOnly = true;
            this.dgvNhomStt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvNhomStt.Width = 60;
            // 
            // dgvNhomName
            // 
            this.dgvNhomName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvNhomName.HeaderText = "Tên nhóm";
            this.dgvNhomName.Name = "dgvNhomName";
            this.dgvNhomName.ReadOnly = true;
            this.dgvNhomName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvNhomEdit
            // 
            this.dgvNhomEdit.HeaderText = "";
            this.dgvNhomEdit.Name = "dgvNhomEdit";
            this.dgvNhomEdit.ReadOnly = true;
            this.dgvNhomEdit.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNhomEdit.Width = 40;
            // 
            // dgvNhomDelete
            // 
            this.dgvNhomDelete.HeaderText = "";
            this.dgvNhomDelete.Name = "dgvNhomDelete";
            this.dgvNhomDelete.ReadOnly = true;
            this.dgvNhomDelete.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNhomDelete.Width = 40;
            // 
            // tabGhiChu
            // 
            this.tabGhiChu.BackColor = System.Drawing.Color.White;
            this.tabGhiChu.Controls.Add(this.panelGhiChu);
            this.tabGhiChu.Location = new System.Drawing.Point(4, 26);
            this.tabGhiChu.Name = "tabGhiChu";
            this.tabGhiChu.Padding = new System.Windows.Forms.Padding(8);
            this.tabGhiChu.Size = new System.Drawing.Size(720, 454);
            this.tabGhiChu.TabIndex = 1;
            this.tabGhiChu.Text = "Ghi chú xử lý cảnh báo";
            // 
            // panelGhiChu
            // 
            this.panelGhiChu.BackColor = System.Drawing.Color.White;
            this.panelGhiChu.Controls.Add(this.dgvGhiChu);
            this.panelGhiChu.Controls.Add(this.btnThemGhiChu);
            this.panelGhiChu.Controls.Add(this.lblGhiChu);
            this.panelGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGhiChu.Location = new System.Drawing.Point(8, 8);
            this.panelGhiChu.Name = "panelGhiChu";
            this.panelGhiChu.Size = new System.Drawing.Size(704, 438);
            this.panelGhiChu.TabIndex = 0;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblGhiChu.Location = new System.Drawing.Point(0, 12);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(300, 15);
            this.lblGhiChu.TabIndex = 0;
            this.lblGhiChu.Text = "Các ghi chú chọn nhanh khi xử lý cảnh báo";
            // 
            // btnThemGhiChu
            // 
            this.btnThemGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemGhiChu.Location = new System.Drawing.Point(564, 8);
            this.btnThemGhiChu.Name = "btnThemGhiChu";
            this.btnThemGhiChu.Size = new System.Drawing.Size(140, 25);
            this.btnThemGhiChu.TabIndex = 1;
            this.btnThemGhiChu.Text = "Thêm ghi chú";
            this.btnThemGhiChu.UseVisualStyleBackColor = true;
            this.btnThemGhiChu.Click += new System.EventHandler(this.btnThemGhiChu_Click);
            // 
            // dgvGhiChu
            // 
            this.dgvGhiChu.AllowUserToAddRows = false;
            this.dgvGhiChu.AllowUserToDeleteRows = false;
            this.dgvGhiChu.AllowUserToResizeRows = false;
            this.dgvGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGhiChu.BackgroundColor = System.Drawing.Color.White;
            this.dgvGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGhiChu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvGhiChu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvGhiChu.ColumnHeadersHeight = 32;
            this.dgvGhiChu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvGhiChu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvGhiChuStt,
            this.dgvGhiChuName,
            this.dgvGhiChuEdit,
            this.dgvGhiChuDelete});
            this.dgvGhiChu.EnableHeadersVisualStyles = false;
            this.dgvGhiChu.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dgvGhiChu.Location = new System.Drawing.Point(0, 48);
            this.dgvGhiChu.MultiSelect = false;
            this.dgvGhiChu.Name = "dgvGhiChu";
            this.dgvGhiChu.ReadOnly = true;
            this.dgvGhiChu.RowHeadersVisible = false;
            this.dgvGhiChu.RowTemplate.Height = 36;
            this.dgvGhiChu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGhiChu.Size = new System.Drawing.Size(704, 390);
            this.dgvGhiChu.TabIndex = 2;
            this.dgvGhiChu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ListGrid_CellClick);
            this.dgvGhiChu.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ListGrid_CellDoubleClick);
            this.dgvGhiChu.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.ListGrid_CellMouseDown);
            // 
            // dgvGhiChuStt
            // 
            this.dgvGhiChuStt.HeaderText = "STT";
            this.dgvGhiChuStt.Name = "dgvGhiChuStt";
            this.dgvGhiChuStt.ReadOnly = true;
            this.dgvGhiChuStt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvGhiChuStt.Width = 60;
            // 
            // dgvGhiChuName
            // 
            this.dgvGhiChuName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvGhiChuName.HeaderText = "Ghi chú xử lý cảnh báo";
            this.dgvGhiChuName.Name = "dgvGhiChuName";
            this.dgvGhiChuName.ReadOnly = true;
            this.dgvGhiChuName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvGhiChuEdit
            // 
            this.dgvGhiChuEdit.HeaderText = "";
            this.dgvGhiChuEdit.Name = "dgvGhiChuEdit";
            this.dgvGhiChuEdit.ReadOnly = true;
            this.dgvGhiChuEdit.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGhiChuEdit.Width = 40;
            // 
            // dgvGhiChuDelete
            // 
            this.dgvGhiChuDelete.HeaderText = "";
            this.dgvGhiChuDelete.Name = "dgvGhiChuDelete";
            this.dgvGhiChuDelete.ReadOnly = true;
            this.dgvGhiChuDelete.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGhiChuDelete.Width = 40;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.lblCount);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(16, 512);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(728, 48);
            this.panelFooter.TabIndex = 1;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(728, 1);
            this.lineFooter.TabIndex = 3;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblCount.Location = new System.Drawing.Point(16, 15);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 15);
            this.lblCount.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(520, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 27);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnClose.Location = new System.Drawing.Point(628, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmDuLieuHeThong
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDuLieuHeThong";
            this.Padding = new System.Windows.Forms.Padding(16, 12, 16, 0);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Dữ liệu hệ thống";
            this.Load += new System.EventHandler(this.frmDuLieuHeThong_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabNhom.ResumeLayout(false);
            this.panelNhom.ResumeLayout(false);
            this.panelNhom.PerformLayout();
            this.tabGhiChu.ResumeLayout(false);
            this.panelGhiChu.ResumeLayout(false);
            this.panelGhiChu.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGhiChu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tabNhom;
        private System.Windows.Forms.Panel panelNhom;
        private System.Windows.Forms.Label lblNhom;
        private System.Windows.Forms.Button btnThemNhom;
        private System.Windows.Forms.DataGridView dgvNhom;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvNhomStt;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvNhomName;
        private System.Windows.Forms.DataGridViewImageColumn dgvNhomEdit;
        private System.Windows.Forms.DataGridViewImageColumn dgvNhomDelete;
        private System.Windows.Forms.TabPage tabGhiChu;
        private System.Windows.Forms.Panel panelGhiChu;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Button btnThemGhiChu;
        private System.Windows.Forms.DataGridView dgvGhiChu;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvGhiChuStt;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvGhiChuName;
        private System.Windows.Forms.DataGridViewImageColumn dgvGhiChuEdit;
        private System.Windows.Forms.DataGridViewImageColumn dgvGhiChuDelete;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}
