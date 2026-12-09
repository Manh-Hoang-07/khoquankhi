namespace STM_KhaiThac_AnNinh.Forms.Records
{
    partial class frmChonDiemGiamSat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChonDiemGiamSat));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.ChonColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Stt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoTaDiemGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoTaHuongGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSoDiemGSColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSoHuongGSColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTenDanhSach = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnChonTatCa = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ChonColumn,
            this.Stt,
            this.MoTaDiemGS,
            this.MoTaHuongGS,
            this.MaSoDiemGSColumn,
            this.MaSoHuongGSColumn});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridView.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseDown);
            // 
            // ChonColumn
            // 
            resources.ApplyResources(this.ChonColumn, "ChonColumn");
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Stt
            // 
            resources.ApplyResources(this.Stt, "Stt");
            this.Stt.Name = "Stt";
            this.Stt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // MoTaDiemGS
            // 
            this.MoTaDiemGS.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(this.MoTaDiemGS, "MoTaDiemGS");
            this.MoTaDiemGS.Name = "MoTaDiemGS";
            this.MoTaDiemGS.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // MoTaHuongGS
            // 
            resources.ApplyResources(this.MoTaHuongGS, "MoTaHuongGS");
            this.MoTaHuongGS.Name = "MoTaHuongGS";
            this.MoTaHuongGS.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // MaSoDiemGSColumn
            // 
            resources.ApplyResources(this.MaSoDiemGSColumn, "MaSoDiemGSColumn");
            this.MaSoDiemGSColumn.Name = "MaSoDiemGSColumn";
            // 
            // MaSoHuongGSColumn
            // 
            resources.ApplyResources(this.MaSoHuongGSColumn, "MaSoHuongGSColumn");
            this.MaSoHuongGSColumn.Name = "MaSoHuongGSColumn";
            // 
            // lblTenDanhSach
            // 
            resources.ApplyResources(this.lblTenDanhSach, "lblTenDanhSach");
            this.lblTenDanhSach.BackColor = System.Drawing.Color.Transparent;
            this.lblTenDanhSach.ForeColor = System.Drawing.Color.Red;
            this.lblTenDanhSach.Name = "lblTenDanhSach";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCancel.Image = null;
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Location = new System.Drawing.Point(885, 11);
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnChonTatCa
            // 
            resources.ApplyResources(this.btnChonTatCa, "btnChonTatCa");
            this.btnChonTatCa.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnChonTatCa.Name = "btnChonTatCa";
            this.btnChonTatCa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnChonTatCa.Location = new System.Drawing.Point(648, 10);
            this.btnChonTatCa.Size = new System.Drawing.Size(136, 27);
            this.btnChonTatCa.UseVisualStyleBackColor = true;
            this.btnChonTatCa.Click += new System.EventHandler(this.btnChonTatCa_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnOK.Image = null;
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnOK.Location = new System.Drawing.Point(791, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(989, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Controls.Add(this.btnChonTatCa);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 584);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(989, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // frmChonDiemGiamSat
            // 
            resources.ApplyResources(this, "$this");
            this.ClientSize = new System.Drawing.Size(989, 632);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblTenDanhSach);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChonDiemGiamSat";
            this.Load += new System.EventHandler(this.frmChonDiemGiamSat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Label lblTenDanhSach;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnChonTatCa;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ChonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Stt;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoTaDiemGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoTaHuongGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoDiemGSColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoHuongGSColumn;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}