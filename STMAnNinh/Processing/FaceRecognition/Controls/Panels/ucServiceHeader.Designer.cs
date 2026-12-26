namespace STM_AnNinh.Controls.Panels
{
    partial class ucServiceHeader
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
            this.lblColService = new System.Windows.Forms.Label();
            this.lblColIP = new System.Windows.Forms.Label();
            this.lblColPort = new System.Windows.Forms.Label();
            this.lblColKey = new System.Windows.Forms.Label();
            this.lblColPath = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblColService
            //
            this.lblColService.AutoSize = true;
            this.lblColService.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblColService.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblColService.Location = new System.Drawing.Point(8, 6);
            this.lblColService.Name = "lblColService";
            this.lblColService.Text = "Service";
            //
            // lblColIP
            //
            this.lblColIP.AutoSize = true;
            this.lblColIP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblColIP.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblColIP.Location = new System.Drawing.Point(196, 6);
            this.lblColIP.Name = "lblColIP";
            this.lblColIP.Text = "IP máy chủ";
            //
            // lblColPort
            //
            this.lblColPort.AutoSize = true;
            this.lblColPort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblColPort.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblColPort.Location = new System.Drawing.Point(344, 6);
            this.lblColPort.Name = "lblColPort";
            this.lblColPort.Text = "Cổng";
            //
            // lblColKey
            //
            this.lblColKey.AutoSize = true;
            this.lblColKey.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblColKey.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblColKey.Location = new System.Drawing.Point(430, 6);
            this.lblColKey.Name = "lblColKey";
            this.lblColKey.Text = "Khóa kích hoạt";
            //
            // lblColPath
            //
            this.lblColPath.AutoSize = true;
            this.lblColPath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblColPath.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblColPath.Location = new System.Drawing.Point(626, 6);
            this.lblColPath.Name = "lblColPath";
            this.lblColPath.Text = "Đường dẫn chương trình";
            //
            // ucServiceHeader
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(235, 241, 250);
            this.Controls.Add(this.lblColService);
            this.Controls.Add(this.lblColIP);
            this.Controls.Add(this.lblColPort);
            this.Controls.Add(this.lblColKey);
            this.Controls.Add(this.lblColPath);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ucServiceHeader";
            this.Size = new System.Drawing.Size(949, 30);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblColService;
        private System.Windows.Forms.Label lblColIP;
        private System.Windows.Forms.Label lblColPort;
        private System.Windows.Forms.Label lblColKey;
        private System.Windows.Forms.Label lblColPath;
    }
}
