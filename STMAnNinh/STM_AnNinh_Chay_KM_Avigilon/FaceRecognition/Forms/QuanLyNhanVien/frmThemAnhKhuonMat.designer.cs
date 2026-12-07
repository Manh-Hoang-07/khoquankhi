namespace STM_AnNinh.Forms.QuanLyNhanVien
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
            this.lblSizeAnh = new System.Windows.Forms.Label();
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
            this.SuspendLayout();
            // 
            // btnHuyBo
            // 
            resources.ApplyResources(this.btnHuyBo, "btnHuyBo");
            this.btnHuyBo.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuyBo.Name = "btnHuyBo";
            this.btnHuyBo.UseVisualStyleBackColor = true;
            // 
            // btnDongY
            // 
            resources.ApplyResources(this.btnDongY, "btnDongY");
            this.btnDongY.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.UseVisualStyleBackColor = true;
            this.btnDongY.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.ForeColor = System.Drawing.Color.Purple;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // lblSizeAnh
            // 
            resources.ApplyResources(this.lblSizeAnh, "lblSizeAnh");
            this.lblSizeAnh.Name = "lblSizeAnh";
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
            this.radChonTheoFileAnh.TabStop = true;
            this.radChonTheoFileAnh.UseVisualStyleBackColor = true;
            // 
            // btnMoFile
            // 
            resources.ApplyResources(this.btnMoFile, "btnMoFile");
            this.btnMoFile.Name = "btnMoFile";
            this.btnMoFile.UseVisualStyleBackColor = true;
            this.btnMoFile.Click += new System.EventHandler(this.btnMoFile_Click);
            // 
            // chkDatLamAnhChinh
            // 
            resources.ApplyResources(this.chkDatLamAnhChinh, "chkDatLamAnhChinh");
            this.chkDatLamAnhChinh.Name = "chkDatLamAnhChinh";
            this.chkDatLamAnhChinh.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Purple;
            this.label1.Name = "label1";
            this.label1.Click += new System.EventHandler(this.label1_Click);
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
            // 
            // frmThemAnhKhuonMat
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblThoiGian);
            this.Controls.Add(this.btnHuyBo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picAnhKM);
            this.Controls.Add(this.chkDatLamAnhChinh);
            this.Controls.Add(this.btnMoFile);
            this.Controls.Add(this.radChonTheoFileAnh);
            this.Controls.Add(this.lblSizeAnh);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.btnDongY);
            this.Controls.Add(this.picFileAnh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmThemAnhKhuonMat";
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
        private System.Windows.Forms.Label lblSizeAnh;
        private System.Windows.Forms.PictureBox picFileAnh;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.RadioButton radChonTheoFileAnh;
        private System.Windows.Forms.Button btnMoFile;
        private System.Windows.Forms.CheckBox chkDatLamAnhChinh;
        private System.Windows.Forms.PictureBox picAnhKM;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblThoiGian;
    }
}