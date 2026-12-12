namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    partial class frmRole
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
            this.lblSectionRole = new System.Windows.Forms.Label();
            this.lineSectionRole = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRoleName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lineSectionPermission = new System.Windows.Forms.Panel();
            this.dgvPermissions = new STM_KhaiThac_AnNinh.Controls.Common.PermissionMatrix();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.label1Star = new System.Windows.Forms.Label();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSectionRole
            // 
            this.lblSectionRole.AutoSize = true;
            this.lblSectionRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionRole.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSectionRole.Location = new System.Drawing.Point(16, 12);
            this.lblSectionRole.Name = "lblSectionRole";
            this.lblSectionRole.Size = new System.Drawing.Size(0, 15);
            this.lblSectionRole.Text = "Thông tin vai trò";
            // 
            // lineSectionRole
            // 
            this.lineSectionRole.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionRole.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionRole.Location = new System.Drawing.Point(126, 20);
            this.lineSectionRole.Name = "lineSectionRole";
            this.lineSectionRole.Size = new System.Drawing.Size(478, 1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label1.Location = new System.Drawing.Point(28, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 15);
            this.label1.Text = "Tên vai trò";
            // 
            // txtRoleName
            // 
            this.txtRoleName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRoleName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoleName.Location = new System.Drawing.Point(160, 42);
            this.txtRoleName.Name = "txtRoleName";
            this.txtRoleName.AutoSize = false;
            this.txtRoleName.Size = new System.Drawing.Size(444, 25);
            this.txtRoleName.TabIndex = 0;
            this.txtRoleName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label5.Location = new System.Drawing.Point(28, 85);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 15);
            this.label5.Text = "Mô tả";
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDescription.Location = new System.Drawing.Point(160, 80);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.AutoSize = false;
            this.txtDescription.Size = new System.Drawing.Size(444, 25);
            this.txtDescription.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label2.Location = new System.Drawing.Point(16, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 15);
            this.label2.Text = "Quyền của vai trò";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.lblHint.Location = new System.Drawing.Point(127, 124);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(0, 15);
            this.lblHint.Text = "tick Thêm / Sửa / Xóa sẽ tự tick Xem";
            // 
            // lineSectionPermission
            // 
            this.lineSectionPermission.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionPermission.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionPermission.Location = new System.Drawing.Point(337, 132);
            this.lineSectionPermission.Name = "lineSectionPermission";
            this.lineSectionPermission.Size = new System.Drawing.Size(267, 1);
            // 
            // dgvPermissions
            // 
            this.dgvPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPermissions.Location = new System.Drawing.Point(28, 152);
            this.dgvPermissions.Size = new System.Drawing.Size(576, 344);
            this.dgvPermissions.TabIndex = 2;
            this.dgvPermissions.Name = "dgvPermissions";
            // 
            // label1Star
            // 
            this.label1Star.AutoSize = true;
            this.label1Star.BackColor = System.Drawing.Color.Transparent;
            this.label1Star.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.label1Star.Location = new System.Drawing.Point(90, 47);
            this.label1Star.Name = "label1Star";
            this.label1Star.Size = new System.Drawing.Size(10, 21);
            this.label1Star.TabIndex = 98;
            this.label1Star.Text = "*";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 512);
            this.panelFooter.Size = new System.Drawing.Size(620, 48);
            this.panelFooter.Name = "panelFooter";
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Size = new System.Drawing.Size(620, 1);
            this.lineFooter.Name = "lineFooter";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(422, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(516, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblSectionRole);
            this.panelBody.Controls.Add(this.lineSectionRole);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.txtRoleName);
            this.panelBody.Controls.Add(this.label5);
            this.panelBody.Controls.Add(this.txtDescription);
            this.panelBody.Controls.Add(this.label2);
            this.panelBody.Controls.Add(this.lblHint);
            this.panelBody.Controls.Add(this.lineSectionPermission);
            this.panelBody.Controls.Add(this.dgvPermissions);
            this.panelBody.Controls.Add(this.label1Star);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Size = new System.Drawing.Size(620, 512);
            this.panelBody.Name = "panelBody";
            //
            // frmRole
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(620, 560);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);

            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRole";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin vai trò";
            this.Load += new System.EventHandler(this.frmRole_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).EndInit();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblSectionRole;
        private System.Windows.Forms.Panel lineSectionRole;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRoleName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel lineSectionPermission;
        private STM_KhaiThac_AnNinh.Controls.Common.PermissionMatrix dgvPermissions;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label label1Star;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelBody;
    }
}
