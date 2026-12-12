namespace STM_CanhBao.Forms.Setup.Devices
{
    partial class frmMayTinhGiamSat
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
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblSection = new System.Windows.Forms.Label();
            this.lineSection = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.numMaSo = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.txtIPMayTinh = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTenMayTinh = new System.Windows.Forms.TextBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaSo)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelBody
            //
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblSection);
            this.panelBody.Controls.Add(this.lineSection);
            this.panelBody.Controls.Add(this.label8);
            this.panelBody.Controls.Add(this.numMaSo);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.txtIPMayTinh);
            this.panelBody.Controls.Add(this.label4);
            this.panelBody.Controls.Add(this.txtTenMayTinh);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(520, 168);
            this.panelBody.TabIndex = 0;
            //
            // lblSection
            //
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblSection.Location = new System.Drawing.Point(16, 12);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(158, 17);
            this.lblSection.TabIndex = 0;
            this.lblSection.Text = "Máy tính cần giám sát";
            //
            // lineSection
            //
            this.lineSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineSection.Location = new System.Drawing.Point(180, 21);
            this.lineSection.Name = "lineSection";
            this.lineSection.Size = new System.Drawing.Size(324, 1);
            this.lineSection.TabIndex = 1;
            //
            // label8
            //
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(28, 47);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 17);
            this.label8.TabIndex = 2;
            this.label8.Text = "Mã số";
            //
            // numMaSo
            //
            this.numMaSo.Location = new System.Drawing.Point(140, 44);
            this.numMaSo.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numMaSo.Name = "numMaSo";
            this.numMaSo.Size = new System.Drawing.Size(120, 25);
            this.numMaSo.TabIndex = 3;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 17);
            this.label1.TabIndex = 4;
            this.label1.Text = "Địa chỉ IP";
            //
            // txtIPMayTinh
            //
            this.txtIPMayTinh.Location = new System.Drawing.Point(140, 82);
            this.txtIPMayTinh.MaxLength = 500;
            this.txtIPMayTinh.Name = "txtIPMayTinh";
            this.txtIPMayTinh.Size = new System.Drawing.Size(364, 25);
            this.txtIPMayTinh.TabIndex = 5;
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "Tên máy tính";
            //
            // txtTenMayTinh
            //
            this.txtTenMayTinh.Location = new System.Drawing.Point(140, 120);
            this.txtTenMayTinh.MaxLength = 500;
            this.txtTenMayTinh.Name = "txtTenMayTinh";
            this.txtTenMayTinh.Size = new System.Drawing.Size(364, 25);
            this.txtTenMayTinh.TabIndex = 7;
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 168);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(520, 48);
            this.panelFooter.TabIndex = 1;
            //
            // lineFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(520, 1);
            this.lineFooter.TabIndex = 0;
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(322, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(416, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // frmMayTinhGiamSat
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 216);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMayTinhGiamSat";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin máy tính";
            this.Load += new System.EventHandler(this.frmCustomer_Load);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaSo)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Label lineSection;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numMaSo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIPMayTinh;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTenMayTinh;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
