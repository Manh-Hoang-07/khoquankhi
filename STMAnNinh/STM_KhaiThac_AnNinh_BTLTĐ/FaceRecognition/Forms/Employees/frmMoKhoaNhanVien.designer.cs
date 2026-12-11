namespace STM_KhaiThac_AnNinh.Forms.Employees
{
    partial class frmMoKhoaNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMoKhoaNhanVien));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.radMoThe = new System.Windows.Forms.RadioButton();
            this.radKhoaTheThang = new System.Windows.Forms.RadioButton();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Image = null;
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Location = new System.Drawing.Point(291, 11);
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Image = null;
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnOK.Location = new System.Drawing.Point(197, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // radMoThe
            // 
            resources.ApplyResources(this.radMoThe, "radMoThe");
            this.radMoThe.Name = "radMoThe";
            this.radMoThe.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.radMoThe.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.radMoThe.Location = new System.Drawing.Point(104, 17);
            this.radMoThe.UseVisualStyleBackColor = true;
            // 
            // radKhoaTheThang
            // 
            resources.ApplyResources(this.radKhoaTheThang, "radKhoaTheThang");
            this.radKhoaTheThang.Checked = true;
            this.radKhoaTheThang.Name = "radKhoaTheThang";
            this.radKhoaTheThang.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.radKhoaTheThang.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.radKhoaTheThang.Location = new System.Drawing.Point(104, 48);
            this.radKhoaTheThang.TabStop = true;
            this.radKhoaTheThang.UseVisualStyleBackColor = true;
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(395, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 87);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(395, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // frmMoKhoaNhanVien
            // 
            resources.ApplyResources(this, "$this");
            this.ClientSize = new System.Drawing.Size(395, 135);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.radKhoaTheThang);
            this.Controls.Add(this.radMoThe);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMoKhoaNhanVien";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTicket_FormClosing);
            this.Load += new System.EventHandler(this.frmTicket_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.RadioButton radMoThe;
        private System.Windows.Forms.RadioButton radKhoaTheThang;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}