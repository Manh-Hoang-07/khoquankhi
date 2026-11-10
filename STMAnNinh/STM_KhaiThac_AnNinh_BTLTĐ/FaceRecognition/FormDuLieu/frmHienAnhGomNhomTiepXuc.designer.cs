namespace STM_KhaiThac_AnNinh
{
    partial class frmHienAnhGomNhomTiepXuc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHienAnhGomNhomTiepXuc));
            this.label5 = new System.Windows.Forms.Label();
            this.flpTiepXucGan = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Name = "label5";
            // 
            // flpTiepXucGan
            // 
            resources.ApplyResources(this.flpTiepXucGan, "flpTiepXucGan");
            this.flpTiepXucGan.BackColor = System.Drawing.Color.Snow;
            this.flpTiepXucGan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpTiepXucGan.Name = "flpTiepXucGan";
            // 
            // frmHienAnhGomNhomTiepXuc
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flpTiepXucGan);
            this.Controls.Add(this.label5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmHienAnhGomNhomTiepXuc";
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.FlowLayoutPanel flpTiepXucGan;
    }
}