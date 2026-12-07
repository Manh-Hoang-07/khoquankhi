namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    partial class frmBCLogHeThong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCLogHeThong));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.STT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayGio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateTime1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KhoiLuongHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panelThangNam = new System.Windows.Forms.Panel();
            this.cbxQuy = new System.Windows.Forms.ComboBox();
            this.labelQuy = new System.Windows.Forms.Label();
            this.cbxYear = new System.Windows.Forms.ComboBox();
            this.cbxMonth = new System.Windows.Forms.ComboBox();
            this.labelYear = new System.Windows.Forms.Label();
            this.labelMonth = new System.Windows.Forms.Label();
            this.cbxBaoCao = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.btnXuatExcell = new System.Windows.Forms.Button();
            this.panelNgay = new System.Windows.Forms.Panel();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panel3.SuspendLayout();
            this.panelThangNam.SuspendLayout();
            this.panelNgay.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STT,
            this.NgayGio,
            this.DateTime1,
            this.KhoiLuongHang,
            this.GhiChu});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // STT
            // 
            resources.ApplyResources(this.STT, "STT");
            this.STT.Name = "STT";
            this.STT.ReadOnly = true;
            this.STT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // NgayGio
            // 
            resources.ApplyResources(this.NgayGio, "NgayGio");
            this.NgayGio.Name = "NgayGio";
            this.NgayGio.ReadOnly = true;
            // 
            // DateTime1
            // 
            resources.ApplyResources(this.DateTime1, "DateTime1");
            this.DateTime1.Name = "DateTime1";
            this.DateTime1.ReadOnly = true;
            this.DateTime1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // KhoiLuongHang
            // 
            resources.ApplyResources(this.KhoiLuongHang, "KhoiLuongHang");
            this.KhoiLuongHang.Name = "KhoiLuongHang";
            this.KhoiLuongHang.ReadOnly = true;
            // 
            // GhiChu
            // 
            this.GhiChu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(this.GhiChu, "GhiChu");
            this.GhiChu.Name = "GhiChu";
            this.GhiChu.ReadOnly = true;
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.panelThangNam);
            this.panel3.Controls.Add(this.cbxBaoCao);
            this.panel3.Controls.Add(this.label14);
            this.panel3.Controls.Add(this.btnXuatExcell);
            this.panel3.Controls.Add(this.panelNgay);
            this.panel3.Controls.Add(this.label36);
            this.panel3.Controls.Add(this.btnFind);
            this.panel3.Name = "panel3";
            // 
            // panelThangNam
            // 
            resources.ApplyResources(this.panelThangNam, "panelThangNam");
            this.panelThangNam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelThangNam.Controls.Add(this.cbxQuy);
            this.panelThangNam.Controls.Add(this.labelQuy);
            this.panelThangNam.Controls.Add(this.cbxYear);
            this.panelThangNam.Controls.Add(this.cbxMonth);
            this.panelThangNam.Controls.Add(this.labelYear);
            this.panelThangNam.Controls.Add(this.labelMonth);
            this.panelThangNam.Name = "panelThangNam";
            // 
            // cbxQuy
            // 
            resources.ApplyResources(this.cbxQuy, "cbxQuy");
            this.cbxQuy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxQuy.FormattingEnabled = true;
            this.cbxQuy.Items.AddRange(new object[] {
            resources.GetString("cbxQuy.Items"),
            resources.GetString("cbxQuy.Items1"),
            resources.GetString("cbxQuy.Items2"),
            resources.GetString("cbxQuy.Items3")});
            this.cbxQuy.Name = "cbxQuy";
            // 
            // labelQuy
            // 
            resources.ApplyResources(this.labelQuy, "labelQuy");
            this.labelQuy.Name = "labelQuy";
            // 
            // cbxYear
            // 
            resources.ApplyResources(this.cbxYear, "cbxYear");
            this.cbxYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxYear.FormattingEnabled = true;
            this.cbxYear.Name = "cbxYear";
            // 
            // cbxMonth
            // 
            resources.ApplyResources(this.cbxMonth, "cbxMonth");
            this.cbxMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMonth.FormattingEnabled = true;
            this.cbxMonth.Items.AddRange(new object[] {
            resources.GetString("cbxMonth.Items"),
            resources.GetString("cbxMonth.Items1"),
            resources.GetString("cbxMonth.Items2"),
            resources.GetString("cbxMonth.Items3"),
            resources.GetString("cbxMonth.Items4"),
            resources.GetString("cbxMonth.Items5"),
            resources.GetString("cbxMonth.Items6"),
            resources.GetString("cbxMonth.Items7"),
            resources.GetString("cbxMonth.Items8"),
            resources.GetString("cbxMonth.Items9"),
            resources.GetString("cbxMonth.Items10"),
            resources.GetString("cbxMonth.Items11")});
            this.cbxMonth.Name = "cbxMonth";
            // 
            // labelYear
            // 
            resources.ApplyResources(this.labelYear, "labelYear");
            this.labelYear.Name = "labelYear";
            // 
            // labelMonth
            // 
            resources.ApplyResources(this.labelMonth, "labelMonth");
            this.labelMonth.Name = "labelMonth";
            // 
            // cbxBaoCao
            // 
            resources.ApplyResources(this.cbxBaoCao, "cbxBaoCao");
            this.cbxBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxBaoCao.FormattingEnabled = true;
            this.cbxBaoCao.Items.AddRange(new object[] {
            resources.GetString("cbxBaoCao.Items"),
            resources.GetString("cbxBaoCao.Items1"),
            resources.GetString("cbxBaoCao.Items2")});
            this.cbxBaoCao.Name = "cbxBaoCao";
            this.cbxBaoCao.SelectedIndexChanged += new System.EventHandler(this.cbxBaoCao_SelectedIndexChanged);
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // btnXuatExcell
            // 
            resources.ApplyResources(this.btnXuatExcell, "btnXuatExcell");
            this.btnXuatExcell.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.excell;
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.UseVisualStyleBackColor = true;
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            // 
            // panelNgay
            // 
            resources.ApplyResources(this.panelNgay, "panelNgay");
            this.panelNgay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelNgay.Controls.Add(this.dtpTimeTo);
            this.panelNgay.Controls.Add(this.dtpTimeFrom);
            this.panelNgay.Controls.Add(this.dtpDateFrom);
            this.panelNgay.Controls.Add(this.dtpDateTo);
            this.panelNgay.Controls.Add(this.label20);
            this.panelNgay.Controls.Add(this.label21);
            this.panelNgay.Name = "panelNgay";
            // 
            // dtpTimeTo
            // 
            resources.ApplyResources(this.dtpTimeTo, "dtpTimeTo");
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Value = new System.DateTime(2011, 12, 31, 23, 59, 59, 0);
            // 
            // dtpTimeFrom
            // 
            resources.ApplyResources(this.dtpTimeFrom, "dtpTimeFrom");
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // dtpDateFrom
            // 
            resources.ApplyResources(this.dtpDateFrom, "dtpDateFrom");
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Name = "dtpDateFrom";
            // 
            // dtpDateTo
            // 
            resources.ApplyResources(this.dtpDateTo, "dtpDateTo");
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Name = "dtpDateTo";
            // 
            // label20
            // 
            resources.ApplyResources(this.label20, "label20");
            this.label20.ForeColor = System.Drawing.Color.Black;
            this.label20.Name = "label20";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.ForeColor = System.Drawing.Color.Black;
            this.label21.Name = "label21";
            // 
            // label36
            // 
            resources.ApplyResources(this.label36, "label36");
            this.label36.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label36.ForeColor = System.Drawing.Color.White;
            this.label36.Name = "label36";
            // 
            // btnFind
            // 
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.Name = "btnFind";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // frmBCLogHeThong
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.dataGridView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCLogHeThong";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmBaoCaoLog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panelThangNam.ResumeLayout(false);
            this.panelThangNam.PerformLayout();
            this.panelNgay.ResumeLayout(false);
            this.panelNgay.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panelThangNam;
        private System.Windows.Forms.ComboBox cbxQuy;
        private System.Windows.Forms.Label labelQuy;
        private System.Windows.Forms.ComboBox cbxYear;
        private System.Windows.Forms.ComboBox cbxMonth;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.Label labelMonth;
        private System.Windows.Forms.ComboBox cbxBaoCao;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnXuatExcell;
        private System.Windows.Forms.Panel panelNgay;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.DataGridViewTextBoxColumn STT;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayGio;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateTime1;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhoiLuongHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChu;
    }
}