namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    partial class frmAbout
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
            this.labelCopyright = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.labelBuildDate = new System.Windows.Forms.Label();
            this.lblLicense = new System.Windows.Forms.Label();
            this.lblLicensePeriod = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelInfo1 = new System.Windows.Forms.Label();
            this.labelInfo2 = new System.Windows.Forms.Label();
            this.panelFooter.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelCopyright
            // 
            this.labelCopyright.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelCopyright.Location = new System.Drawing.Point(12, 104);
            this.labelCopyright.Size = new System.Drawing.Size(456, 20);
            this.labelCopyright.TabIndex = 0;
            this.labelCopyright.Text = "";
            this.labelCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelCopyright.Name = "labelCopyright";
            // 
            // lblVersion
            // 
            this.lblVersion.Location = new System.Drawing.Point(12, 130);
            this.lblVersion.Size = new System.Drawing.Size(456, 20);
            this.lblVersion.TabIndex = 1;
            this.lblVersion.Text = "";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblVersion.Name = "lblVersion";
            // 
            // labelBuildDate
            // 
            this.labelBuildDate.Location = new System.Drawing.Point(12, 154);
            this.labelBuildDate.Size = new System.Drawing.Size(456, 20);
            this.labelBuildDate.TabIndex = 2;
            this.labelBuildDate.Text = "";
            this.labelBuildDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelBuildDate.Name = "labelBuildDate";
            // 
            // lblLicense
            // 
            this.lblLicense.Location = new System.Drawing.Point(12, 178);
            this.lblLicense.Size = new System.Drawing.Size(456, 20);
            this.lblLicense.TabIndex = 3;
            this.lblLicense.Text = "";
            this.lblLicense.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLicense.Name = "lblLicense";
            //
            // lblLicensePeriod
            //
            this.lblLicensePeriod.Location = new System.Drawing.Point(12, 202);
            this.lblLicensePeriod.Size = new System.Drawing.Size(456, 20);
            this.lblLicensePeriod.TabIndex = 4;
            this.lblLicensePeriod.Text = "";
            this.lblLicensePeriod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLicensePeriod.Name = "lblLicensePeriod";
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Size = new System.Drawing.Size(480, 50);
            this.panelFooter.TabIndex = 4;
            this.panelFooter.Name = "panelFooter";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(380, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 28);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "Đóng";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Name = "btnOK";
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.labelInfo1);
            this.panelHeader.Controls.Add(this.labelInfo2);
            this.panelHeader.BackColor = System.Drawing.SystemColors.Control;
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Size = new System.Drawing.Size(480, 86);
            this.panelHeader.TabIndex = 5;
            this.panelHeader.Name = "panelHeader";
            // 
            // labelInfo1
            // 
            this.labelInfo1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.labelInfo1.ForeColor = System.Drawing.Color.Red;
            this.labelInfo1.Location = new System.Drawing.Point(0, 8);
            this.labelInfo1.Size = new System.Drawing.Size(480, 42);
            this.labelInfo1.TabIndex = 0;
            this.labelInfo1.Text = "";
            this.labelInfo1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelInfo1.Name = "labelInfo1";
            // 
            // labelInfo2
            // 
            this.labelInfo2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.labelInfo2.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.labelInfo2.Location = new System.Drawing.Point(0, 54);
            this.labelInfo2.Size = new System.Drawing.Size(480, 22);
            this.labelInfo2.TabIndex = 1;
            this.labelInfo2.Text = "";
            this.labelInfo2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelInfo2.Name = "labelInfo2";
            // 
            // frmAbout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 292);
            this.Controls.Add(this.labelCopyright);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.labelBuildDate);
            this.Controls.Add(this.lblLicense);
            this.Controls.Add(this.lblLicensePeriod);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giới thiệu";
            this.AcceptButton = this.btnOK;
            this.Name = "frmAbout";
            this.Load += new System.EventHandler(this.frmAbout_Load);
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCopyright;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label labelBuildDate;
        private System.Windows.Forms.Label lblLicense;
        private System.Windows.Forms.Label lblLicensePeriod;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelInfo1;
        private System.Windows.Forms.Label labelInfo2;
    }
}
