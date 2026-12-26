namespace STM_AnNinh.Controls.Panels
{
    partial class ucFaceTCB_CXD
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucFaceTCB_CXD));
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblDatetime = new System.Windows.Forms.Label();
            this.picAnhHienTai = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhHienTai)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHoTen
            // 
            resources.ApplyResources(this.lblHoTen, "lblHoTen");
            this.lblHoTen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.lblHoTen.ForeColor = System.Drawing.Color.White;
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            // 
            // lblDatetime
            // 
            resources.ApplyResources(this.lblDatetime, "lblDatetime");
            this.lblDatetime.BackColor = System.Drawing.Color.Transparent;
            this.lblDatetime.ForeColor = System.Drawing.Color.DimGray;
            this.lblDatetime.Name = "lblDatetime";
            this.lblDatetime.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            // 
            // picAnhHienTai
            // 
            resources.ApplyResources(this.picAnhHienTai, "picAnhHienTai");
            this.picAnhHienTai.BackColor = System.Drawing.Color.White;
            this.picAnhHienTai.Name = "picAnhHienTai";
            this.picAnhHienTai.TabStop = false;
            this.picAnhHienTai.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            // 
            // ucFaceTCB_CXD
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.picAnhHienTai);
            this.Controls.Add(this.lblDatetime);
            this.Controls.Add(this.lblHoTen);
            this.DoubleBuffered = true;
            this.Name = "ucFaceTCB_CXD";
            this.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            ((System.ComponentModel.ISupportInitialize)(this.picAnhHienTai)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox picAnhHienTai;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblDatetime;
    }
}
