namespace STM_AnNinh.Forms.Setup.AI
{
    partial class frmCauHinhVuKhi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCauHinhVuKhi));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.numTGKhoaGiua2LanCBVuKhi = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxThuatToanVuKhi = new System.Windows.Forms.ComboBox();
            this.numTimerVuKhi = new System.Windows.Forms.NumericUpDown();
            this.label33 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBVuKhi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVuKhi)).BeginInit();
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
            // numTGKhoaGiua2LanCBVuKhi
            // 
            resources.ApplyResources(this.numTGKhoaGiua2LanCBVuKhi, "numTGKhoaGiua2LanCBVuKhi");
            this.numTGKhoaGiua2LanCBVuKhi.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.numTGKhoaGiua2LanCBVuKhi.Name = "numTGKhoaGiua2LanCBVuKhi";
            this.numTGKhoaGiua2LanCBVuKhi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTGKhoaGiua2LanCBVuKhi.Location = new System.Drawing.Point(450, 72);
            this.numTGKhoaGiua2LanCBVuKhi.Size = new System.Drawing.Size(80, 25);
            this.numTGKhoaGiua2LanCBVuKhi.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.numTGKhoaGiua2LanCBVuKhi.Value = new decimal(new int[] {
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
            this.label2.Location = new System.Drawing.Point(28, 76);
            // 
            // cbxThuatToanVuKhi
            // 
            resources.ApplyResources(this.cbxThuatToanVuKhi, "cbxThuatToanVuKhi");
            this.cbxThuatToanVuKhi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxThuatToanVuKhi.FormattingEnabled = true;
            this.cbxThuatToanVuKhi.Items.AddRange(new object[] {
            resources.GetString("cbxThuatToanVuKhi.Items"),
            resources.GetString("cbxThuatToanVuKhi.Items1")});
            this.cbxThuatToanVuKhi.Name = "cbxThuatToanVuKhi";
            this.cbxThuatToanVuKhi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxThuatToanVuKhi.Location = new System.Drawing.Point(220, 104);
            this.cbxThuatToanVuKhi.Size = new System.Drawing.Size(372, 25);
            // 
            // numTimerVuKhi
            // 
            resources.ApplyResources(this.numTimerVuKhi, "numTimerVuKhi");
            this.numTimerVuKhi.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTimerVuKhi.Name = "numTimerVuKhi";
            this.numTimerVuKhi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTimerVuKhi.Location = new System.Drawing.Point(450, 40);
            this.numTimerVuKhi.Size = new System.Drawing.Size(80, 25);
            this.numTimerVuKhi.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.numTimerVuKhi.Value = new decimal(new int[] {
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
            this.label33.Location = new System.Drawing.Point(28, 44);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(538, 44);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 108);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(538, 76);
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
            // frmCauHinhVuKhi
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
            this.panelBody.Controls.Add(this.label33);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelBody.Controls.Add(this.cbxThuatToanVuKhi);
            this.panelBody.Controls.Add(this.label2);
            this.panelBody.Controls.Add(this.label4);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.numTimerVuKhi);
            this.panelBody.Controls.Add(this.numTGKhoaGiua2LanCBVuKhi);
            this.panelBody.Controls.Add(this.label5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhVuKhi";
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBVuKhi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVuKhi)).EndInit();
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
        private System.Windows.Forms.NumericUpDown numTGKhoaGiua2LanCBVuKhi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxThuatToanVuKhi;
        private System.Windows.Forms.NumericUpDown numTimerVuKhi;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
    }
}