namespace STM_KhaiThac_AnNinh.Forms.Employees
{
    partial class frmThemAnhKhuonMat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThemAnhKhuonMat));
            this.btnHuyBo = new System.Windows.Forms.Button();
            this.btnDongY = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.radChonTheoFileAnh = new System.Windows.Forms.RadioButton();
            this.btnMoFile = new System.Windows.Forms.Button();
            this.chkDatLamAnhChinh = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.picAnhKM = new System.Windows.Forms.PictureBox();
            this.picFileAnh = new System.Windows.Forms.PictureBox();
            this.lblThoiGian = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhKM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).BeginInit();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btnHuyBo
            // 
            resources.ApplyResources(this.btnHuyBo, "btnHuyBo");
            this.btnHuyBo.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuyBo.Name = "btnHuyBo";
            this.btnHuyBo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnHuyBo.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnHuyBo.UseVisualStyleBackColor = true;
            this.btnHuyBo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnHuyBo.Location = new System.Drawing.Point(570, 11);
            this.btnHuyBo.Size = new System.Drawing.Size(88, 27);
            // 
            // btnDongY
            // 
            resources.ApplyResources(this.btnDongY, "btnDongY");
            this.btnDongY.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDongY.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnDongY.UseVisualStyleBackColor = true;
            this.btnDongY.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDongY.Location = new System.Drawing.Point(476, 11);
            this.btnDongY.Size = new System.Drawing.Size(88, 27);
            this.btnDongY.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.ForeColor = System.Drawing.Color.Purple;
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            // 
            // openFileDialog
            // 
            resources.ApplyResources(this.openFileDialog, "openFileDialog");
            this.openFileDialog.Multiselect = true;
            // 
            // radChonTheoFileAnh
            // 
            resources.ApplyResources(this.radChonTheoFileAnh, "radChonTheoFileAnh");
            this.radChonTheoFileAnh.Checked = true;
            this.radChonTheoFileAnh.Name = "radChonTheoFileAnh";
            this.radChonTheoFileAnh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radChonTheoFileAnh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.radChonTheoFileAnh.TabStop = true;
            this.radChonTheoFileAnh.UseVisualStyleBackColor = true;
            // 
            // btnMoFile
            // 
            resources.ApplyResources(this.btnMoFile, "btnMoFile");
            this.btnMoFile.Size = new System.Drawing.Size(86, 25);
            this.btnMoFile.Name = "btnMoFile";
            this.btnMoFile.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnMoFile.UseVisualStyleBackColor = true;
            this.btnMoFile.Click += new System.EventHandler(this.btnMoFile_Click);
            // 
            // chkDatLamAnhChinh
            // 
            resources.ApplyResources(this.chkDatLamAnhChinh, "chkDatLamAnhChinh");
            this.chkDatLamAnhChinh.Name = "chkDatLamAnhChinh";
            this.chkDatLamAnhChinh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkDatLamAnhChinh.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Purple;
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            // 
            // picAnhKM
            // 
            resources.ApplyResources(this.picAnhKM, "picAnhKM");
            this.picAnhKM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnhKM.Name = "picAnhKM";
            this.picAnhKM.TabStop = false;
            this.picAnhKM.DoubleClick += new System.EventHandler(this.picAnhKM_DoubleClick);
            // 
            // picFileAnh
            // 
            resources.ApplyResources(this.picFileAnh, "picFileAnh");
            this.picFileAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFileAnh.Name = "picFileAnh";
            this.picFileAnh.TabStop = false;
            // 
            // lblThoiGian
            // 
            resources.ApplyResources(this.lblThoiGian, "lblThoiGian");
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 9F);
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(674, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnDongY);
            this.panelFooter.Controls.Add(this.btnHuyBo);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 494);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(674, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // frmThemAnhKhuonMat
            // 
            resources.ApplyResources(this, "$this");
            this.ClientSize = new System.Drawing.Size(674, 542);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblThoiGian);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picAnhKM);
            this.Controls.Add(this.chkDatLamAnhChinh);
            this.Controls.Add(this.btnMoFile);
            this.Controls.Add(this.radChonTheoFileAnh);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.picFileAnh);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmThemAnhKhuonMat";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picAnhKM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnHuyBo;
        private System.Windows.Forms.Button btnDongY;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.PictureBox picFileAnh;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.RadioButton radChonTheoFileAnh;
        private System.Windows.Forms.Button btnMoFile;
        private System.Windows.Forms.CheckBox chkDatLamAnhChinh;
        private System.Windows.Forms.PictureBox picAnhKM;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}