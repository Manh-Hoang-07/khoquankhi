namespace STM_AnNinh.Forms.Setup.AI
{
    partial class frmCauHinhVungCam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCauHinhVungCam));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxThuatToanVungCam = new System.Windows.Forms.ComboBox();
            this.numTimerVungCam = new System.Windows.Forms.NumericUpDown();
            this.label32 = new System.Windows.Forms.Label();
            this.btnDNVungCam = new System.Windows.Forms.Button();
            this.numTGKhoaGiua2LanCBVungCam = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chkDisplayMotionPolygon = new System.Windows.Forms.CheckBox();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.labelTo = new System.Windows.Forms.Label();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVungCam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBVungCam)).BeginInit();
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
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this.btnCancel, "btnCancel");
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
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOK.Location = new System.Drawing.Point(422, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(28, 44);
            // 
            // cbxThuatToanVungCam
            // 
            this.cbxThuatToanVungCam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cbxThuatToanVungCam, "cbxThuatToanVungCam");
            this.cbxThuatToanVungCam.FormattingEnabled = true;
            this.cbxThuatToanVungCam.Items.AddRange(new object[] {
            resources.GetString("cbxThuatToanVungCam.Items"),
            resources.GetString("cbxThuatToanVungCam.Items1"),
            resources.GetString("cbxThuatToanVungCam.Items2")});
            this.cbxThuatToanVungCam.Name = "cbxThuatToanVungCam";
            this.cbxThuatToanVungCam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxThuatToanVungCam.Location = new System.Drawing.Point(220, 104);
            this.cbxThuatToanVungCam.Size = new System.Drawing.Size(372, 25);
            // 
            // numTimerVungCam
            // 
            resources.ApplyResources(this.numTimerVungCam, "numTimerVungCam");
            this.numTimerVungCam.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTimerVungCam.Name = "numTimerVungCam";
            this.numTimerVungCam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTimerVungCam.Location = new System.Drawing.Point(450, 40);
            this.numTimerVungCam.Size = new System.Drawing.Size(80, 25);
            this.numTimerVungCam.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.numTimerVungCam.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // label32
            // 
            resources.ApplyResources(this.label32, "label32");
            this.label32.Name = "label32";
            this.label32.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(538, 44);
            // 
            // btnDNVungCam
            // 
            resources.ApplyResources(this.btnDNVungCam, "btnDNVungCam");
            this.btnDNVungCam.Name = "btnDNVungCam";
            this.btnDNVungCam.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnDNVungCam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDNVungCam.Location = new System.Drawing.Point(450, 168);
            this.btnDNVungCam.Size = new System.Drawing.Size(142, 27);
            this.btnDNVungCam.UseVisualStyleBackColor = true;
            this.btnDNVungCam.Click += new System.EventHandler(this.btnDNVungCam_Click);
            // 
            // numTGKhoaGiua2LanCBVungCam
            // 
            resources.ApplyResources(this.numTGKhoaGiua2LanCBVungCam, "numTGKhoaGiua2LanCBVungCam");
            this.numTGKhoaGiua2LanCBVungCam.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.numTGKhoaGiua2LanCBVungCam.Name = "numTGKhoaGiua2LanCBVungCam";
            this.numTGKhoaGiua2LanCBVungCam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTGKhoaGiua2LanCBVungCam.Location = new System.Drawing.Point(450, 72);
            this.numTGKhoaGiua2LanCBVungCam.Size = new System.Drawing.Size(80, 25);
            this.numTGKhoaGiua2LanCBVungCam.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.numTGKhoaGiua2LanCBVungCam.Value = new decimal(new int[] {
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
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 108);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(538, 76);
            // 
            // chkDisplayMotionPolygon
            // 
            resources.ApplyResources(this.chkDisplayMotionPolygon, "chkDisplayMotionPolygon");
            this.chkDisplayMotionPolygon.Name = "chkDisplayMotionPolygon";
            this.chkDisplayMotionPolygon.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkDisplayMotionPolygon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDisplayMotionPolygon.AutoSize = true;
            this.chkDisplayMotionPolygon.Location = new System.Drawing.Point(28, 172);
            this.chkDisplayMotionPolygon.UseVisualStyleBackColor = true;
            this.chkDisplayMotionPolygon.CheckedChanged += new System.EventHandler(this.chkDisplayMotionPolygon_CheckedChanged);
            // 
            // dtpTimeFrom
            // 
            resources.ApplyResources(this.dtpTimeFrom, "dtpTimeFrom");
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTimeFrom.Location = new System.Drawing.Point(320, 136);
            this.dtpTimeFrom.Size = new System.Drawing.Size(96, 25);
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // labelTo
            // 
            resources.ApplyResources(this.labelTo, "labelTo");
            this.labelTo.Name = "labelTo";
            this.labelTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelTo.AutoSize = true;
            this.labelTo.Location = new System.Drawing.Point(422, 140);
            // 
            // dtpTimeTo
            // 
            resources.ApplyResources(this.dtpTimeTo, "dtpTimeTo");
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTimeTo.Location = new System.Drawing.Point(450, 136);
            this.dtpTimeTo.Size = new System.Drawing.Size(96, 25);
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Value = new System.DateTime(2010, 8, 2, 23, 59, 59, 0);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 140);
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
            // frmCauHinhVungCam
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(620, 268);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.dtpTimeFrom);
            this.panelBody.Controls.Add(this.labelTo);
            this.panelBody.Controls.Add(this.dtpTimeTo);
            this.panelBody.Controls.Add(this.label9);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelBody.Controls.Add(this.btnDNVungCam);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelBody.Controls.Add(this.label2);
            this.panelBody.Controls.Add(this.numTGKhoaGiua2LanCBVungCam);
            this.panelBody.Controls.Add(this.chkDisplayMotionPolygon);
            this.panelBody.Controls.Add(this.cbxThuatToanVungCam);
            this.panelBody.Controls.Add(this.label32);
            this.panelBody.Controls.Add(this.label4);
            this.panelBody.Controls.Add(this.label3);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.numTimerVungCam);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhVungCam";
            this.Load += new System.EventHandler(this.frmCauHinhVungCam_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVungCam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBVungCam)).EndInit();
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
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxThuatToanVungCam;
        private System.Windows.Forms.NumericUpDown numTimerVungCam;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Button btnDNVungCam;
        private System.Windows.Forms.NumericUpDown numTGKhoaGiua2LanCBVungCam;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkDisplayMotionPolygon;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.Label label4;
    }
}