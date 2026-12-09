namespace STM_AnNinh.Forms.Setup
{
    partial class frmCauHinhKhoiChay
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCauHinhKhoiChay));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.numTGKhoaGiua2LanCBKhoiChay = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.numTimerKhoiChay = new System.Windows.Forms.NumericUpDown();
            this.label33 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chkChiaNhoKhungHinh = new System.Windows.Forms.CheckBox();
            this.chkRecheck = new System.Windows.Forms.CheckBox();
            this.chkGioiHan = new System.Windows.Forms.CheckBox();
            this.btnDNVungCam = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBKhoiChay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerKhoiChay)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.Location = new System.Drawing.Point(494, 320);
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 25);
            this.btnOK.Location = new System.Drawing.Point(407, 320);
            this.btnOK.UseVisualStyleBackColor = true;
            // 
            // numTGKhoaGiua2LanCBKhoiChay
            // 
            resources.ApplyResources(this.numTGKhoaGiua2LanCBKhoiChay, "numTGKhoaGiua2LanCBKhoiChay");
            this.numTGKhoaGiua2LanCBKhoiChay.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.numTGKhoaGiua2LanCBKhoiChay.Name = "numTGKhoaGiua2LanCBKhoiChay";
            this.numTGKhoaGiua2LanCBKhoiChay.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numTGKhoaGiua2LanCBKhoiChay.Value = new decimal(new int[] {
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
            // numTimerKhoiChay
            // 
            resources.ApplyResources(this.numTimerKhoiChay, "numTimerKhoiChay");
            this.numTimerKhoiChay.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTimerKhoiChay.Name = "numTimerKhoiChay";
            this.numTimerKhoiChay.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numTimerKhoiChay.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // label33
            // 
            resources.ApplyResources(this.label33, "label33");
            this.label33.Name = "label33";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // chkChiaNhoKhungHinh
            // 
            resources.ApplyResources(this.chkChiaNhoKhungHinh, "chkChiaNhoKhungHinh");
            this.chkChiaNhoKhungHinh.Name = "chkChiaNhoKhungHinh";
            this.chkChiaNhoKhungHinh.UseVisualStyleBackColor = true;
            // 
            // chkRecheck
            // 
            resources.ApplyResources(this.chkRecheck, "chkRecheck");
            this.chkRecheck.Name = "chkRecheck";
            this.chkRecheck.UseVisualStyleBackColor = true;
            // 
            // chkGioiHan
            // 
            resources.ApplyResources(this.chkGioiHan, "chkGioiHan");
            this.chkGioiHan.Name = "chkGioiHan";
            this.chkGioiHan.UseVisualStyleBackColor = true;
            this.chkGioiHan.CheckedChanged += new System.EventHandler(this.chkGioiHan_CheckedChanged);
            // 
            // btnDNVungCam
            // 
            resources.ApplyResources(this.btnDNVungCam, "btnDNVungCam");
            this.btnDNVungCam.Name = "btnDNVungCam";
            this.btnDNVungCam.UseVisualStyleBackColor = true;
            this.btnDNVungCam.Click += new System.EventHandler(this.btnDNVungCam_Click);
            // 
            // frmCauHinhKhoiChay
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.btnDNVungCam);
            this.Controls.Add(this.chkGioiHan);
            this.Controls.Add(this.chkRecheck);
            this.Controls.Add(this.chkChiaNhoKhungHinh);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numTimerKhoiChay);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numTGKhoaGiua2LanCBKhoiChay);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhKhoiChay";
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBKhoiChay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerKhoiChay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.NumericUpDown numTGKhoaGiua2LanCBKhoiChay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numTimerKhoiChay;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkChiaNhoKhungHinh;
        private System.Windows.Forms.CheckBox chkRecheck;
        private System.Windows.Forms.CheckBox chkGioiHan;
        private System.Windows.Forms.Button btnDNVungCam;
    }
}