namespace STM_KhaiThac_AnNinh.Forms.QuanLyNhanVien
{
    partial class frmKiemDuyetKhuonMat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKiemDuyetKhuonMat));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxLyDoSai = new System.Windows.Forms.ComboBox();
            this.radNhanDangDung = new System.Windows.Forms.RadioButton();
            this.radNhanDangSai = new System.Windows.Forms.RadioButton();
            this.radKhongNDDuoc = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // cbxLyDoSai
            // 
            resources.ApplyResources(this.cbxLyDoSai, "cbxLyDoSai");
            this.cbxLyDoSai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLyDoSai.FormattingEnabled = true;
            this.cbxLyDoSai.Items.AddRange(new object[] {
            resources.GetString("cbxLyDoSai.Items"),
            resources.GetString("cbxLyDoSai.Items1"),
            resources.GetString("cbxLyDoSai.Items2"),
            resources.GetString("cbxLyDoSai.Items3"),
            resources.GetString("cbxLyDoSai.Items4")});
            this.cbxLyDoSai.Name = "cbxLyDoSai";
            // 
            // radNhanDangDung
            // 
            resources.ApplyResources(this.radNhanDangDung, "radNhanDangDung");
            this.radNhanDangDung.Checked = true;
            this.radNhanDangDung.Name = "radNhanDangDung";
            this.radNhanDangDung.TabStop = true;
            this.radNhanDangDung.UseVisualStyleBackColor = true;
            this.radNhanDangDung.CheckedChanged += new System.EventHandler(this.radNhanDangDung_CheckedChanged);
            // 
            // radNhanDangSai
            // 
            resources.ApplyResources(this.radNhanDangSai, "radNhanDangSai");
            this.radNhanDangSai.Name = "radNhanDangSai";
            this.radNhanDangSai.UseVisualStyleBackColor = true;
            // 
            // radKhongNDDuoc
            // 
            resources.ApplyResources(this.radKhongNDDuoc, "radKhongNDDuoc");
            this.radKhongNDDuoc.Name = "radKhongNDDuoc";
            this.radKhongNDDuoc.UseVisualStyleBackColor = true;
            // 
            // frmKiemDuyetKhuonMat
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.radKhongNDDuoc);
            this.Controls.Add(this.radNhanDangSai);
            this.Controls.Add(this.radNhanDangDung);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cbxLyDoSai);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmKiemDuyetKhuonMat";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxLyDoSai;
        private System.Windows.Forms.RadioButton radNhanDangDung;
        private System.Windows.Forms.RadioButton radNhanDangSai;
        private System.Windows.Forms.RadioButton radKhongNDDuoc;
    }
}