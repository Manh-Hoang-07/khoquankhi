namespace STM_KhaiThac_AnNinh.Forms.Records.Sites
{
    partial class frmDanhSachDiemGS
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.STT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSoDiemGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenDiemGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoTaDiemGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoTaHuongGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViQuanLy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KinhDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ViDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViKhaiThac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPDIemGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPMayVMS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPMayXuLy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThuMucLuuAnh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrangThaiSuDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEdit = new System.Windows.Forms.DataGridViewImageColumn();
            this.colDelete = new System.Windows.Forms.DataGridViewImageColumn();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelToolbar.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelToolbar
            // 
            this.panelToolbar.Controls.Add(this.btnAdd);
            this.panelToolbar.Controls.Add(this.txtSearch);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1180, 56);
            this.panelToolbar.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(16, 16);
            this.txtSearch.Name = "txtSearch";
            STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtSearch, "Tìm theo mã số, tên điểm giám sát...");
            this.txtSearch.AutoSize = false;
            this.txtSearch.Size = new System.Drawing.Size(340, 25);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Location = new System.Drawing.Point(1004, 16);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Size = new System.Drawing.Size(160, 25);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Thêm điểm giám sát";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.dataGridView1);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 56);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.panelBody.Size = new System.Drawing.Size(1180, 488);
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
            this.MaSoDiemGS,
            this.TenDiemGS,
            this.MoTaDiemGS,
            this.MoTaHuongGS,
            this.DonViQuanLy,
            this.GhiChu,
            this.KinhDo,
            this.ViDo,
            this.DonViKhaiThac,
            this.IPDIemGS,
            this.IPMayVMS,
            this.IPMayXuLy,
            this.ThuMucLuuAnh,
            this.TrangThaiSuDung,
            this.colEdit,
            this.colDelete});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(16, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1148, 488);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // STT
            // 
            this.STT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.STT.HeaderText = "STT";
            this.STT.Name = "STT";
            this.STT.ReadOnly = true;
            this.STT.Width = 46;
            // 
            // ID
            // 
            this.ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Width = 50;
            // 
            // MaSoDiemGS
            // 
            this.MaSoDiemGS.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MaSoDiemGS.HeaderText = "Mã số điểm GS";
            this.MaSoDiemGS.Name = "MaSoDiemGS";
            this.MaSoDiemGS.ReadOnly = true;
            this.MaSoDiemGS.Width = 110;
            // 
            // TenDiemGS
            // 
            this.TenDiemGS.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.TenDiemGS.HeaderText = "Tên điểm GS";
            this.TenDiemGS.Name = "TenDiemGS";
            this.TenDiemGS.ReadOnly = true;
            this.TenDiemGS.Width = 200;
            // 
            // MoTaDiemGS
            // 
            this.MoTaDiemGS.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MoTaDiemGS.HeaderText = "Mô tả điểm GS";
            this.MoTaDiemGS.Name = "MoTaDiemGS";
            this.MoTaDiemGS.ReadOnly = true;
            this.MoTaDiemGS.Width = 200;
            // 
            // MoTaHuongGS
            // 
            this.MoTaHuongGS.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MoTaHuongGS.HeaderText = "Mô tả hướng GS";
            this.MoTaHuongGS.Name = "MoTaHuongGS";
            this.MoTaHuongGS.ReadOnly = true;
            this.MoTaHuongGS.Width = 160;
            // 
            // DonViQuanLy
            // 
            this.DonViQuanLy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DonViQuanLy.HeaderText = "Đơn vị quản lý";
            this.DonViQuanLy.Name = "DonViQuanLy";
            this.DonViQuanLy.ReadOnly = true;
            this.DonViQuanLy.Width = 160;
            // 
            // GhiChu
            // 
            this.GhiChu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.GhiChu.HeaderText = "Ghi chú";
            this.GhiChu.Name = "GhiChu";
            this.GhiChu.ReadOnly = true;
            this.GhiChu.Width = 140;
            // 
            // KinhDo
            // 
            this.KinhDo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.KinhDo.HeaderText = "Kinh độ";
            this.KinhDo.Name = "KinhDo";
            this.KinhDo.ReadOnly = true;
            this.KinhDo.Width = 90;
            // 
            // ViDo
            // 
            this.ViDo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ViDo.HeaderText = "Vĩ độ";
            this.ViDo.Name = "ViDo";
            this.ViDo.ReadOnly = true;
            this.ViDo.Width = 90;
            // 
            // DonViKhaiThac
            // 
            this.DonViKhaiThac.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DonViKhaiThac.HeaderText = "Đơn vị khai thác";
            this.DonViKhaiThac.Name = "DonViKhaiThac";
            this.DonViKhaiThac.ReadOnly = true;
            this.DonViKhaiThac.Width = 160;
            // 
            // IPDIemGS
            // 
            this.IPDIemGS.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.IPDIemGS.HeaderText = "IP điểm GS";
            this.IPDIemGS.Name = "IPDIemGS";
            this.IPDIemGS.ReadOnly = true;
            this.IPDIemGS.Width = 120;
            // 
            // IPMayVMS
            // 
            this.IPMayVMS.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.IPMayVMS.HeaderText = "IP máy VMS";
            this.IPMayVMS.Name = "IPMayVMS";
            this.IPMayVMS.ReadOnly = true;
            this.IPMayVMS.Width = 120;
            // 
            // IPMayXuLy
            // 
            this.IPMayXuLy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.IPMayXuLy.HeaderText = "IP máy xử lý";
            this.IPMayXuLy.Name = "IPMayXuLy";
            this.IPMayXuLy.ReadOnly = true;
            this.IPMayXuLy.Width = 120;
            // 
            // ThuMucLuuAnh
            // 
            this.ThuMucLuuAnh.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ThuMucLuuAnh.HeaderText = "Thư mục lưu ảnh";
            this.ThuMucLuuAnh.Name = "ThuMucLuuAnh";
            this.ThuMucLuuAnh.ReadOnly = true;
            this.ThuMucLuuAnh.Width = 220;
            // 
            // TrangThaiSuDung
            // 
            this.TrangThaiSuDung.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.TrangThaiSuDung.HeaderText = "Trạng thái sử dụng";
            this.TrangThaiSuDung.Name = "TrangThaiSuDung";
            this.TrangThaiSuDung.ReadOnly = true;
            this.TrangThaiSuDung.Width = 140;
            this.ID.Visible = false;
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
            this.panelFooter.Controls.Add(this.lblCount);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 544);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1180, 48);
            this.panelFooter.TabIndex = 2;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblCount.Location = new System.Drawing.Point(16, 15);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 17);
            this.lblCount.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(1064, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Đóng";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmDanhSachDiemGS
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1180, 600);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDanhSachDiemGS";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách điểm giám sát";
            this.Load += new System.EventHandler(this.frmDanhSachDiemGS_Load);
            this.panelToolbar.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn STT;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoDiemGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenDiemGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoTaDiemGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoTaHuongGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViQuanLy;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChu;
        private System.Windows.Forms.DataGridViewTextBoxColumn KinhDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ViDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViKhaiThac;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPDIemGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPMayVMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPMayXuLy;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThuMucLuuAnh;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThaiSuDung;
        private System.Windows.Forms.DataGridViewImageColumn colEdit;
        private System.Windows.Forms.DataGridViewImageColumn colDelete;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnClose;
    }
}
