namespace STM_KhaiThac_AnNinh.Forms.Records.Sites
{
    partial class frmDoiTenNhom
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.lblTenNhomHienTai = new System.Windows.Forms.Label();
            this.lblKeyHienTai = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.cbxNhom = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblKeyHienTai
            // 
            this.lblKeyHienTai.AutoSize = true;
            this.lblKeyHienTai.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKeyHienTai.Location = new System.Drawing.Point(20, 25);
            this.lblKeyHienTai.Name = "lblKeyHienTai";
            this.lblKeyHienTai.TabIndex = 0;
            this.lblKeyHienTai.Text = "Nhóm hiện tại";
            // 
            // lblTenNhomHienTai
            // 
            this.lblTenNhomHienTai.AutoEllipsis = true;
            this.lblTenNhomHienTai.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTenNhomHienTai.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTenNhomHienTai.Location = new System.Drawing.Point(132, 21);
            this.lblTenNhomHienTai.Name = "lblTenNhomHienTai";
            this.lblTenNhomHienTai.Size = new System.Drawing.Size(268, 24);
            this.lblTenNhomHienTai.TabIndex = 1;
            this.lblTenNhomHienTai.Text = "Tên nhóm hiện tại";
            this.lblTenNhomHienTai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label18.Location = new System.Drawing.Point(20, 67);
            this.label18.Name = "label18";
            this.label18.TabIndex = 2;
            this.label18.Text = "Nhóm mới";
            // 
            // cbxNhom
            // 
            this.cbxNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNhom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxNhom.FormattingEnabled = true;
            this.cbxNhom.Location = new System.Drawing.Point(132, 63);
            this.cbxNhom.Name = "cbxNhom";
            this.cbxNhom.Size = new System.Drawing.Size(268, 25);
            this.cbxNhom.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblKeyHienTai);
            this.panel1.Controls.Add(this.lblTenNhomHienTai);
            this.panel1.Controls.Add(this.label18);
            this.panel1.Controls.Add(this.cbxNhom);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Name = "panel1";
            this.panel1.TabIndex = 0;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(420, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // btnOK
            // 
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOK.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(212, 12);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(96, 32);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "Đồng ý";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnCancel.Location = new System.Drawing.Point(314, 12);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 32);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Hủy bỏ";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 110);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(420, 56);
            this.panelFooter.TabIndex = 1;
            // 
            // frmDoiTenNhom
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(420, 166);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDoiTenNhom";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đổi tên nhóm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTicket_FormClosing);
            this.Load += new System.EventHandler(this.frmTicket_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label lblTenNhomHienTai;
        private System.Windows.Forms.Label lblKeyHienTai;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ComboBox cbxNhom;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Panel panelFooter;
    }
}
