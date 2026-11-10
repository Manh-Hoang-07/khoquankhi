namespace STM_KhaiThac_AnNinh
{
    partial class frmXoaNhomNguoiDung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmXoaNhomNguoiDung));
            this.labelMessage = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.radChuyen = new System.Windows.Forms.RadioButton();
            this.radXoa = new System.Windows.Forms.RadioButton();
            this.cbxTenNhomUser = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // labelMessage
            // 
            resources.ApplyResources(this.labelMessage, "labelMessage");
            this.labelMessage.Name = "labelMessage";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // radChuyen
            // 
            resources.ApplyResources(this.radChuyen, "radChuyen");
            this.radChuyen.Checked = true;
            this.radChuyen.Name = "radChuyen";
            this.radChuyen.TabStop = true;
            this.radChuyen.UseVisualStyleBackColor = true;
            // 
            // radXoa
            // 
            resources.ApplyResources(this.radXoa, "radXoa");
            this.radXoa.Name = "radXoa";
            this.radXoa.UseVisualStyleBackColor = true;
            // 
            // cbxTenNhomUser
            // 
            resources.ApplyResources(this.cbxTenNhomUser, "cbxTenNhomUser");
            this.cbxTenNhomUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTenNhomUser.FormattingEnabled = true;
            this.cbxTenNhomUser.Name = "cbxTenNhomUser";
            // 
            // frmXoaNhomNguoiDung
            // 
            this.AcceptButton = this.btnOK;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.cbxTenNhomUser);
            this.Controls.Add(this.radXoa);
            this.Controls.Add(this.radChuyen);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.btnOK);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmXoaNhomNguoiDung";
            this.Load += new System.EventHandler(this.frmQuestion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.RadioButton radChuyen;
        private System.Windows.Forms.RadioButton radXoa;
        private System.Windows.Forms.ComboBox cbxTenNhomUser;
    }
}