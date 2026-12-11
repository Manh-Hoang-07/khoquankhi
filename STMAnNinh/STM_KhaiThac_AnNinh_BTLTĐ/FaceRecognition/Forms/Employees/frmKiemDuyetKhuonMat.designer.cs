namespace STM_KhaiThac_AnNinh.Forms.Employees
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
            this.label9 = new System.Windows.Forms.Label();
            this.cbxLyDoSai = new System.Windows.Forms.ComboBox();
            this.radNhanDangDung = new System.Windows.Forms.RadioButton();
            this.radNhanDangSai = new System.Windows.Forms.RadioButton();
            this.radKhongNDDuoc = new System.Windows.Forms.RadioButton();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Location = new System.Drawing.Point(492, 11);
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Name = "btnOK";
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnOK.Location = new System.Drawing.Point(398, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            this.label9.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label9.Location = new System.Drawing.Point(60, 116);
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
            this.cbxLyDoSai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxLyDoSai.Location = new System.Drawing.Point(128, 114);
            // 
            // radNhanDangDung
            // 
            resources.ApplyResources(this.radNhanDangDung, "radNhanDangDung");
            this.radNhanDangDung.Checked = true;
            this.radNhanDangDung.Name = "radNhanDangDung";
            this.radNhanDangDung.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.radNhanDangDung.Location = new System.Drawing.Point(50, 21);
            this.radNhanDangDung.TabStop = true;
            this.radNhanDangDung.UseVisualStyleBackColor = true;
            this.radNhanDangDung.CheckedChanged += new System.EventHandler(this.radNhanDangDung_CheckedChanged);
            // 
            // radNhanDangSai
            // 
            resources.ApplyResources(this.radNhanDangSai, "radNhanDangSai");
            this.radNhanDangSai.Name = "radNhanDangSai";
            this.radNhanDangSai.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.radNhanDangSai.Location = new System.Drawing.Point(50, 49);
            this.radNhanDangSai.UseVisualStyleBackColor = true;
            // 
            // radKhongNDDuoc
            // 
            resources.ApplyResources(this.radKhongNDDuoc, "radKhongNDDuoc");
            this.radKhongNDDuoc.Name = "radKhongNDDuoc";
            this.radKhongNDDuoc.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.radKhongNDDuoc.Location = new System.Drawing.Point(50, 77);
            this.radKhongNDDuoc.UseVisualStyleBackColor = true;
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(596, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 158);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(596, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // frmKiemDuyetKhuonMat
            // 
            resources.ApplyResources(this, "$this");
            this.ClientSize = new System.Drawing.Size(596, 206);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.radKhongNDDuoc);
            this.Controls.Add(this.radNhanDangSai);
            this.Controls.Add(this.radNhanDangDung);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cbxLyDoSai);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmKiemDuyetKhuonMat";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxLyDoSai;
        private System.Windows.Forms.RadioButton radNhanDangDung;
        private System.Windows.Forms.RadioButton radNhanDangSai;
        private System.Windows.Forms.RadioButton radKhongNDDuoc;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}