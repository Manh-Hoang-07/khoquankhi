namespace STM_AnNinh.Forms.Setup
{
    partial class frmCauHinhRoiViTri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCauHinhRoiViTri));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.numTimerVungCam = new System.Windows.Forms.NumericUpDown();
            this.label32 = new System.Windows.Forms.Label();
            this.btnDNVungCam = new System.Windows.Forms.Button();
            this.chkDisplayMotionPolygon = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numTGKhoaGiua2LanCBDanhNhau = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVungCam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBDanhNhau)).BeginInit();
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
            this.btnOK.Location = new System.Drawing.Point(409, 320);
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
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
            this.btnDNVungCam.Size = new System.Drawing.Size(84, 25);
            this.btnDNVungCam.Location = new System.Drawing.Point(218, 14);
            this.btnDNVungCam.UseVisualStyleBackColor = true;
            this.btnDNVungCam.Click += new System.EventHandler(this.btnDNVungCam_Click);
            // 
            // chkDisplayMotionPolygon
            // 
            resources.ApplyResources(this.chkDisplayMotionPolygon, "chkDisplayMotionPolygon");
            this.chkDisplayMotionPolygon.Name = "chkDisplayMotionPolygon";
            this.chkDisplayMotionPolygon.UseVisualStyleBackColor = true;
            this.chkDisplayMotionPolygon.CheckedChanged += new System.EventHandler(this.chkDisplayMotionPolygon_CheckedChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // numTGKhoaGiua2LanCBDanhNhau
            // 
            resources.ApplyResources(this.numTGKhoaGiua2LanCBDanhNhau, "numTGKhoaGiua2LanCBDanhNhau");
            this.numTGKhoaGiua2LanCBDanhNhau.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.numTGKhoaGiua2LanCBDanhNhau.Name = "numTGKhoaGiua2LanCBDanhNhau";
            this.numTGKhoaGiua2LanCBDanhNhau.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numTGKhoaGiua2LanCBDanhNhau.Value = new decimal(new int[] {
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
            // frmCauHinhRoiViTri
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numTGKhoaGiua2LanCBDanhNhau);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnDNVungCam);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.chkDisplayMotionPolygon);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.numTimerVungCam);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhRoiViTri";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmCauHinhVungCam_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVungCam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBDanhNhau)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numTimerVungCam;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Button btnDNVungCam;
        private System.Windows.Forms.CheckBox chkDisplayMotionPolygon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numTGKhoaGiua2LanCBDanhNhau;
        private System.Windows.Forms.Label label2;
    }
}