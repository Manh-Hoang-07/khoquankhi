namespace STM_KhaiThac_AnNinh
{
    partial class frmChonTinhChat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChonTinhChat));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxKhauTrang = new System.Windows.Forms.ComboBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxRauRia = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxKinh = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // cbxKhauTrang
            // 
            this.cbxKhauTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cbxKhauTrang, "cbxKhauTrang");
            this.cbxKhauTrang.FormattingEnabled = true;
            this.cbxKhauTrang.Items.AddRange(new object[] {
            resources.GetString("cbxKhauTrang.Items"),
            resources.GetString("cbxKhauTrang.Items1"),
            resources.GetString("cbxKhauTrang.Items2")});
            this.cbxKhauTrang.Name = "cbxKhauTrang";
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // cbxRauRia
            // 
            this.cbxRauRia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cbxRauRia, "cbxRauRia");
            this.cbxRauRia.FormattingEnabled = true;
            this.cbxRauRia.Items.AddRange(new object[] {
            resources.GetString("cbxRauRia.Items"),
            resources.GetString("cbxRauRia.Items1"),
            resources.GetString("cbxRauRia.Items2")});
            this.cbxRauRia.Name = "cbxRauRia";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // cbxKinh
            // 
            this.cbxKinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cbxKinh, "cbxKinh");
            this.cbxKinh.FormattingEnabled = true;
            this.cbxKinh.Items.AddRange(new object[] {
            resources.GetString("cbxKinh.Items"),
            resources.GetString("cbxKinh.Items1"),
            resources.GetString("cbxKinh.Items2"),
            resources.GetString("cbxKinh.Items3"),
            resources.GetString("cbxKinh.Items4")});
            this.cbxKinh.Name = "cbxKinh";
            // 
            // frmChonTinhChat
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbxKinh);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbxRauRia);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbxKhauTrang);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChonTinhChat";
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxKhauTrang;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxRauRia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxKinh;
    }
}