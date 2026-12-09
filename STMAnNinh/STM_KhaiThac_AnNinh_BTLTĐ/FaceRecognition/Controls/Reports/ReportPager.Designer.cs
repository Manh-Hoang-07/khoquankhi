namespace STM_KhaiThac_AnNinh.Controls.Reports
{
    partial class ReportPager
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.lblStatus = new System.Windows.Forms.Label();
            this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.numPage = new System.Windows.Forms.NumericUpDown();
            this.lblPages = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.flowNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(500, 30);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowNav
            // 
            this.flowNav.AutoSize = true;
            this.flowNav.Controls.Add(this.btnFirst);
            this.flowNav.Controls.Add(this.btnPrev);
            this.flowNav.Controls.Add(this.lblPage);
            this.flowNav.Controls.Add(this.numPage);
            this.flowNav.Controls.Add(this.lblPages);
            this.flowNav.Controls.Add(this.btnNext);
            this.flowNav.Controls.Add(this.btnLast);
            this.flowNav.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowNav.Location = new System.Drawing.Point(300, 3);
            this.flowNav.Name = "flowNav";
            this.flowNav.Size = new System.Drawing.Size(330, 30);
            this.flowNav.TabIndex = 1;
            this.flowNav.WrapContents = false;
            // 
            // btnFirst
            // 
            this.btnFirst.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(34, 25);
            this.btnFirst.TabIndex = 0;
            this.btnFirst.Text = "«";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnPrev
            // 
            this.btnPrev.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(34, 25);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "‹";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // lblPage
            // 
            this.lblPage.AutoSize = true;
            this.lblPage.Margin = new System.Windows.Forms.Padding(6, 7, 0, 0);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(34, 15);
            this.lblPage.TabIndex = 2;
            this.lblPage.Text = "Trang";
            // 
            // numPage
            // 
            this.numPage.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.numPage.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPage.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPage.Name = "numPage";
            this.numPage.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPage.Size = new System.Drawing.Size(70, 23);
            this.numPage.TabIndex = 3;
            this.numPage.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPage.ValueChanged += new System.EventHandler(this.numPage_ValueChanged);
            // 
            // lblPages
            // 
            this.lblPages.AutoSize = true;
            this.lblPages.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblPages.Name = "lblPages";
            this.lblPages.Size = new System.Drawing.Size(0, 15);
            this.lblPages.TabIndex = 4;
            // 
            // btnNext
            // 
            this.btnNext.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(34, 25);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "›";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnLast
            // 
            this.btnLast.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(34, 25);
            this.btnLast.TabIndex = 6;
            this.btnLast.Text = "»";
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // ReportPager
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.flowNav);
            this.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "ReportPager";
            this.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.Size = new System.Drawing.Size(640, 36);
            this.flowNav.ResumeLayout(false);
            this.flowNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel flowNav;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.NumericUpDown numPage;
        private System.Windows.Forms.Label lblPages;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnLast;
    }
}
