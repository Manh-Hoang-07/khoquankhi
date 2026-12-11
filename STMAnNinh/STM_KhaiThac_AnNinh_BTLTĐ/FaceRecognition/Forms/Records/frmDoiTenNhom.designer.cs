namespace STM_KhaiThac_AnNinh.Forms.Records
{
    partial class frmDoiTenNhom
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDoiTenNhom));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.lblTenNhomHienTai = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.cbxNhom = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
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
            this.btnCancel.Location = new System.Drawing.Point(308, 11);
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
            this.btnOK.Location = new System.Drawing.Point(214, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblTenNhomHienTai
            // 
            resources.ApplyResources(this.lblTenNhomHienTai, "lblTenNhomHienTai");
            this.lblTenNhomHienTai.ForeColor = System.Drawing.Color.Black;
            this.lblTenNhomHienTai.Name = "lblTenNhomHienTai";
            this.lblTenNhomHienTai.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            // 
            // label18
            // 
            resources.ApplyResources(this.label18, "label18");
            this.label18.Name = "label18";
            this.label18.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label18.Location = new System.Drawing.Point(9, 49);
            // 
            // cbxNhom
            // 
            resources.ApplyResources(this.cbxNhom, "cbxNhom");
            this.cbxNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNhom.FormattingEnabled = true;
            this.cbxNhom.Name = "cbxNhom";
            this.cbxNhom.Font = new System.Drawing.Font("Segoe UI", 9F);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label18);
            this.panel1.Controls.Add(this.cbxNhom);
            this.panel1.Controls.Add(this.lblTenNhomHienTai);
            this.panel1.Name = "panel1";
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Size = new System.Drawing.Size(412, 83);
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(412, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 83);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(412, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // frmDoiTenNhom
            // 
            resources.ApplyResources(this, "$this");
            this.ClientSize = new System.Drawing.Size(412, 131);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDoiTenNhom";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTicket_FormClosing);
            this.Load += new System.EventHandler(this.frmTicket_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label lblTenNhomHienTai;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ComboBox cbxNhom;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}