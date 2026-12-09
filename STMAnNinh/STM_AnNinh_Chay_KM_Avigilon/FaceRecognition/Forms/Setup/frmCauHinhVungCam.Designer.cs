namespace STM_AnNinh.Forms.Setup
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
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.Location = new System.Drawing.Point(494, 320);
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 25);
            this.btnOK.Location = new System.Drawing.Point(409, 320);
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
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
            this.cbxThuatToanVungCam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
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
            this.numTimerVungCam.Font = new System.Drawing.Font("Segoe UI", 9.75F);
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
            // 
            // btnDNVungCam
            // 
            resources.ApplyResources(this.btnDNVungCam, "btnDNVungCam");
            this.btnDNVungCam.Name = "btnDNVungCam";
            this.btnDNVungCam.Size = new System.Drawing.Size(111, 25);
            this.btnDNVungCam.Location = new System.Drawing.Point(408, 14);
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
            this.numTGKhoaGiua2LanCBVungCam.Font = new System.Drawing.Font("Segoe UI", 9.75F);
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
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // chkDisplayMotionPolygon
            // 
            resources.ApplyResources(this.chkDisplayMotionPolygon, "chkDisplayMotionPolygon");
            this.chkDisplayMotionPolygon.Name = "chkDisplayMotionPolygon";
            this.chkDisplayMotionPolygon.UseVisualStyleBackColor = true;
            this.chkDisplayMotionPolygon.CheckedChanged += new System.EventHandler(this.chkDisplayMotionPolygon_CheckedChanged);
            // 
            // dtpTimeFrom
            // 
            resources.ApplyResources(this.dtpTimeFrom, "dtpTimeFrom");
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // labelTo
            // 
            resources.ApplyResources(this.labelTo, "labelTo");
            this.labelTo.Name = "labelTo";
            // 
            // dtpTimeTo
            // 
            resources.ApplyResources(this.dtpTimeTo, "dtpTimeTo");
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Value = new System.DateTime(2010, 8, 2, 23, 59, 59, 0);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // frmCauHinhVungCam
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dtpTimeFrom);
            this.Controls.Add(this.labelTo);
            this.Controls.Add(this.dtpTimeTo);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnDNVungCam);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numTGKhoaGiua2LanCBVungCam);
            this.Controls.Add(this.chkDisplayMotionPolygon);
            this.Controls.Add(this.cbxThuatToanVungCam);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numTimerVungCam);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhVungCam";
            this.Load += new System.EventHandler(this.frmCauHinhVungCam_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVungCam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBVungCam)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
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