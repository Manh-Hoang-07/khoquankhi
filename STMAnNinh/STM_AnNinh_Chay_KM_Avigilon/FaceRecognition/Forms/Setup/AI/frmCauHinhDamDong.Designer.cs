namespace STM_AnNinh.Forms.Setup.AI
{
    partial class frmCauHinhDamDong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCauHinhDamDong));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.numTGKhoaGiua2LanCBDamDong = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxThuatToanDamDong = new System.Windows.Forms.ComboBox();
            this.numTimerDamDong = new System.Windows.Forms.NumericUpDown();
            this.label33 = new System.Windows.Forms.Label();
            this.numGioiHanSoNguoi = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBDamDong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerDamDong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGioiHanSoNguoi)).BeginInit();
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblSection = new System.Windows.Forms.Label();
            this.lineSection = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.Location = new System.Drawing.Point(516, 11);
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Name = "btnOK";
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOK.Location = new System.Drawing.Point(422, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // numTGKhoaGiua2LanCBDamDong
            // 
            resources.ApplyResources(this.numTGKhoaGiua2LanCBDamDong, "numTGKhoaGiua2LanCBDamDong");
            this.numTGKhoaGiua2LanCBDamDong.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.numTGKhoaGiua2LanCBDamDong.Name = "numTGKhoaGiua2LanCBDamDong";
            this.numTGKhoaGiua2LanCBDamDong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTGKhoaGiua2LanCBDamDong.Location = new System.Drawing.Point(450, 104);
            this.numTGKhoaGiua2LanCBDamDong.Size = new System.Drawing.Size(80, 25);
            this.numTGKhoaGiua2LanCBDamDong.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.numTGKhoaGiua2LanCBDamDong.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 108);
            // 
            // cbxThuatToanDamDong
            // 
            resources.ApplyResources(this.cbxThuatToanDamDong, "cbxThuatToanDamDong");
            this.cbxThuatToanDamDong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxThuatToanDamDong.FormattingEnabled = true;
            this.cbxThuatToanDamDong.Items.AddRange(new object[] {
            resources.GetString("cbxThuatToanDamDong.Items"),
            resources.GetString("cbxThuatToanDamDong.Items1")});
            this.cbxThuatToanDamDong.Name = "cbxThuatToanDamDong";
            this.cbxThuatToanDamDong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxThuatToanDamDong.Location = new System.Drawing.Point(220, 136);
            this.cbxThuatToanDamDong.Size = new System.Drawing.Size(372, 25);
            // 
            // numTimerDamDong
            // 
            resources.ApplyResources(this.numTimerDamDong, "numTimerDamDong");
            this.numTimerDamDong.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTimerDamDong.Name = "numTimerDamDong";
            this.numTimerDamDong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTimerDamDong.Location = new System.Drawing.Point(450, 72);
            this.numTimerDamDong.Size = new System.Drawing.Size(80, 25);
            this.numTimerDamDong.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.numTimerDamDong.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // label33
            // 
            resources.ApplyResources(this.label33, "label33");
            this.label33.Name = "label33";
            this.label33.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(28, 76);
            // 
            // numGioiHanSoNguoi
            // 
            resources.ApplyResources(this.numGioiHanSoNguoi, "numGioiHanSoNguoi");
            this.numGioiHanSoNguoi.Name = "numGioiHanSoNguoi";
            this.numGioiHanSoNguoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numGioiHanSoNguoi.Location = new System.Drawing.Point(450, 40);
            this.numGioiHanSoNguoi.Size = new System.Drawing.Size(80, 25);
            this.numGioiHanSoNguoi.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.numGioiHanSoNguoi.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 44);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(538, 76);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 140);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(538, 108);
            //
            // panelBody
            //
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblSection);
            this.panelBody.Controls.Add(this.lineSection);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(620, 220);
            //
            // lblSection
            //
            resources.ApplyResources(this.lblSection, "lblSection");
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSection.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSection.Location = new System.Drawing.Point(16, 12);
            this.lblSection.Name = "lblSection";
            //
            // lineSection
            //
            this.lineSection.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSection.Location = new System.Drawing.Point(220, 20);
            this.lineSection.Name = "lineSection";
            this.lineSection.Size = new System.Drawing.Size(384, 1);
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 220);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(620, 48);
            //
            // lineFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(620, 1);
            // 
            // frmCauHinhDamDong
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AcceptButton = this.btnOK;
            this.ClientSize = new System.Drawing.Size(620, 268);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.panelBody.Controls.Add(this.label3);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelBody.Controls.Add(this.numTimerDamDong);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.cbxThuatToanDamDong);
            this.panelBody.Controls.Add(this.label2);
            this.panelBody.Controls.Add(this.label33);
            this.panelBody.Controls.Add(this.label5);
            this.panelBody.Controls.Add(this.numGioiHanSoNguoi);
            this.panelBody.Controls.Add(this.numTGKhoaGiua2LanCBDamDong);
            this.panelBody.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhDamDong";
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBDamDong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerDamDong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGioiHanSoNguoi)).EndInit();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panelBody, lineSection, panelFooter, lineFooter;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.NumericUpDown numTGKhoaGiua2LanCBDamDong;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxThuatToanDamDong;
        private System.Windows.Forms.NumericUpDown numTimerDamDong;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.NumericUpDown numGioiHanSoNguoi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
    }
}