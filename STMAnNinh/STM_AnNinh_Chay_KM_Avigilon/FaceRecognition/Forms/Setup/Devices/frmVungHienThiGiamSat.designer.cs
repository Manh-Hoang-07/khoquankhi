namespace STM_AnNinh.Forms.Setup.Devices
{
    partial class frmVungHienThiGiamSat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVungHienThiGiamSat));
            this.pnlDraw = new System.Windows.Forms.Panel();
            this.btnVeHinh = new System.Windows.Forms.Button();
            this.btnClean = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnlDraw
            // 
            resources.ApplyResources(this.pnlDraw, "pnlDraw");
            this.pnlDraw.BackColor = System.Drawing.Color.White;
            this.pnlDraw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDraw.Name = "pnlDraw";
            this.pnlDraw.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDraw_Paint);
            this.pnlDraw.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlDraw_MouseUp);
            // 
            // btnVeHinh
            // 
            resources.ApplyResources(this.btnVeHinh, "btnVeHinh");
            this.btnVeHinh.Name = "btnVeHinh";
            this.btnVeHinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnVeHinh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnVeHinh.Location = new System.Drawing.Point(258, 6);
            this.btnVeHinh.UseVisualStyleBackColor = true;
            this.btnVeHinh.Click += new System.EventHandler(this.btnVeHinh_Click);
            // 
            // btnClean
            // 
            resources.ApplyResources(this.btnClean, "btnClean");
            this.btnClean.Name = "btnClean";
            this.btnClean.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClean.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnClean.Location = new System.Drawing.Point(358, 6);
            this.btnClean.UseVisualStyleBackColor = true;
            this.btnClean.Click += new System.EventHandler(this.btnClean_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Name = "btnClose";
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.Location = new System.Drawing.Point(562, 11);
            this.btnClose.Size = new System.Drawing.Size(88, 27);
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnOK.Location = new System.Drawing.Point(468, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.Location = new System.Drawing.Point(12, 4);
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(666, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Controls.Add(this.label1);
            this.panelFooter.Controls.Add(this.btnClean);
            this.panelFooter.Controls.Add(this.btnVeHinh);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 521);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(666, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // frmVungHienThiGiamSat
            // 
            resources.ApplyResources(this, "$this");
            this.ClientSize = new System.Drawing.Size(666, 569);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlDraw);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmVungHienThiGiamSat";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmVungHienThiDeVach_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlDraw;
        private System.Windows.Forms.Button btnVeHinh;
        private System.Windows.Forms.Button btnClean;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}