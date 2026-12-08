namespace STM_AnNinh.Forms.Admin
{
    partial class frmXoaNhomNguoiDung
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
            this.labelMessage = new System.Windows.Forms.Label();
            this.radChuyen = new System.Windows.Forms.RadioButton();
            this.radXoa = new System.Windows.Forms.RadioButton();
            this.cbxTenNhomUser = new STM_AnNinh.Controls.AppComboBox();
            this.btnCancel = new STM_AnNinh.Controls.AppButton();
            this.btnOK = new STM_AnNinh.Controls.AppButton();
            this.SuspendLayout();
            // 
            // labelMessage
            // 
            this.labelMessage.AutoSize = true;
            this.labelMessage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelMessage.Location = new System.Drawing.Point(20, 20);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(0, 17);
            this.labelMessage.TabIndex = 0;
            // 
            // radChuyen
            // 
            this.radChuyen.AutoSize = true;
            this.radChuyen.Checked = true;
            this.radChuyen.Location = new System.Drawing.Point(20, 56);
            this.radChuyen.Name = "radChuyen";
            this.radChuyen.TabIndex = 1;
            this.radChuyen.TabStop = true;
            this.radChuyen.Text = "Chuyển toàn bộ tài khoản đang có vai trò này sang vai trò";
            // 
            // cbxTenNhomUser
            // 
            this.cbxTenNhomUser.Location = new System.Drawing.Point(40, 88);
            this.cbxTenNhomUser.Name = "cbxTenNhomUser";
            this.cbxTenNhomUser.Size = new System.Drawing.Size(460, 34);
            this.cbxTenNhomUser.TabIndex = 2;
            // 
            // radXoa
            // 
            this.radXoa.AutoSize = true;
            this.radXoa.Location = new System.Drawing.Point(20, 140);
            this.radXoa.Name = "radXoa";
            this.radXoa.TabIndex = 3;
            this.radXoa.Text = "Xóa toàn bộ tài khoản đang có vai trò này";
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(320, 192);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(90, 34);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "Đồng ý";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.ButtonStyle = STM_AnNinh.Controls.AppButtonStyle.Secondary;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(416, 192);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 34);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Hủy";
            // 
            // frmXoaNhomNguoiDung
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(526, 246);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.radChuyen);
            this.Controls.Add(this.cbxTenNhomUser);
            this.Controls.Add(this.radXoa);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmXoaNhomNguoiDung";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xóa vai trò";
            this.Load += new System.EventHandler(this.frmQuestion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.RadioButton radChuyen;
        private System.Windows.Forms.RadioButton radXoa;
        private STM_AnNinh.Controls.AppComboBox cbxTenNhomUser;
        private STM_AnNinh.Controls.AppButton btnCancel;
        private STM_AnNinh.Controls.AppButton btnOK;
    }
}
