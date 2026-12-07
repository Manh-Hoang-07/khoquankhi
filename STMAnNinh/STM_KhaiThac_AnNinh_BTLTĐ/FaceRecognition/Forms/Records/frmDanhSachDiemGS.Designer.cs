namespace STM_KhaiThac_AnNinh.Forms.Records
{
    partial class frmDanhSachDiemGS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDanhSachDiemGS));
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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
            this.TrangThaiSuDung});
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // STT
            // 
            resources.ApplyResources(this.STT, "STT");
            this.STT.Name = "STT";
            this.STT.ReadOnly = true;
            // 
            // ID
            // 
            resources.ApplyResources(this.ID, "ID");
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            // 
            // MaSoDiemGS
            // 
            resources.ApplyResources(this.MaSoDiemGS, "MaSoDiemGS");
            this.MaSoDiemGS.Name = "MaSoDiemGS";
            this.MaSoDiemGS.ReadOnly = true;
            // 
            // TenDiemGS
            // 
            resources.ApplyResources(this.TenDiemGS, "TenDiemGS");
            this.TenDiemGS.Name = "TenDiemGS";
            this.TenDiemGS.ReadOnly = true;
            // 
            // MoTaDiemGS
            // 
            resources.ApplyResources(this.MoTaDiemGS, "MoTaDiemGS");
            this.MoTaDiemGS.Name = "MoTaDiemGS";
            this.MoTaDiemGS.ReadOnly = true;
            // 
            // MoTaHuongGS
            // 
            this.MoTaHuongGS.FillWeight = 150F;
            resources.ApplyResources(this.MoTaHuongGS, "MoTaHuongGS");
            this.MoTaHuongGS.Name = "MoTaHuongGS";
            this.MoTaHuongGS.ReadOnly = true;
            // 
            // DonViQuanLy
            // 
            this.DonViQuanLy.FillWeight = 150F;
            resources.ApplyResources(this.DonViQuanLy, "DonViQuanLy");
            this.DonViQuanLy.Name = "DonViQuanLy";
            this.DonViQuanLy.ReadOnly = true;
            // 
            // GhiChu
            // 
            resources.ApplyResources(this.GhiChu, "GhiChu");
            this.GhiChu.Name = "GhiChu";
            this.GhiChu.ReadOnly = true;
            // 
            // KinhDo
            // 
            resources.ApplyResources(this.KinhDo, "KinhDo");
            this.KinhDo.Name = "KinhDo";
            this.KinhDo.ReadOnly = true;
            // 
            // ViDo
            // 
            resources.ApplyResources(this.ViDo, "ViDo");
            this.ViDo.Name = "ViDo";
            this.ViDo.ReadOnly = true;
            // 
            // DonViKhaiThac
            // 
            this.DonViKhaiThac.FillWeight = 150F;
            resources.ApplyResources(this.DonViKhaiThac, "DonViKhaiThac");
            this.DonViKhaiThac.Name = "DonViKhaiThac";
            this.DonViKhaiThac.ReadOnly = true;
            // 
            // IPDIemGS
            // 
            resources.ApplyResources(this.IPDIemGS, "IPDIemGS");
            this.IPDIemGS.Name = "IPDIemGS";
            this.IPDIemGS.ReadOnly = true;
            // 
            // IPMayVMS
            // 
            resources.ApplyResources(this.IPMayVMS, "IPMayVMS");
            this.IPMayVMS.Name = "IPMayVMS";
            this.IPMayVMS.ReadOnly = true;
            // 
            // IPMayXuLy
            // 
            resources.ApplyResources(this.IPMayXuLy, "IPMayXuLy");
            this.IPMayXuLy.Name = "IPMayXuLy";
            this.IPMayXuLy.ReadOnly = true;
            // 
            // ThuMucLuuAnh
            // 
            this.ThuMucLuuAnh.FillWeight = 150F;
            resources.ApplyResources(this.ThuMucLuuAnh, "ThuMucLuuAnh");
            this.ThuMucLuuAnh.Name = "ThuMucLuuAnh";
            this.ThuMucLuuAnh.ReadOnly = true;
            // 
            // TrangThaiSuDung
            // 
            this.TrangThaiSuDung.FillWeight = 150F;
            resources.ApplyResources(this.TrangThaiSuDung, "TrangThaiSuDung");
            this.TrangThaiSuDung.Name = "TrangThaiSuDung";
            this.TrangThaiSuDung.ReadOnly = true;
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            resources.ApplyResources(this.btnAdd, "btnAdd");
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            resources.ApplyResources(this.btnEdit, "btnEdit");
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnEdit);
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Name = "panel1";
            // 
            // frmDanhSachDiemGS
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmDanhSachDiemGS";
            this.Load += new System.EventHandler(this.frmDanhSachDiemGS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Panel panel1;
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
    }
}