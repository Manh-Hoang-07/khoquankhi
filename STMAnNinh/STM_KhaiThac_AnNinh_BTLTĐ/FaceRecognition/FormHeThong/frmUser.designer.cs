namespace STM_KhaiThac_AnNinh
{
    partial class frmUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUser));
            this.label1 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxTenNhom = new System.Windows.Forms.ComboBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkChiNhanCB = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoDoiChieuXoa = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoDoiChieuSua = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoDoiChieuXem = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chkQuanLyNhanVienXoa = new System.Windows.Forms.CheckBox();
            this.chkQuanLyNhanVienSua = new System.Windows.Forms.CheckBox();
            this.chkQuanLyNhanVienThem = new System.Windows.Forms.CheckBox();
            this.label17 = new System.Windows.Forms.Label();
            this.chkQuanLyNhanVienXem = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoAnhThumbnailXoa = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoSuKienXoa = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoSuKienSua = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoAnhThumbnailSua = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoSuKienXem = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoAnhThumbnailXem = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.chkBaoCaoWeb = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.chkQuanLyNguoiDung = new System.Windows.Forms.CheckBox();
            this.chkCauHinhHeThong = new System.Windows.Forms.CheckBox();
            this.chkBaoCaoLOG = new System.Windows.Forms.CheckBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Name = "txtName";
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Name = "txtDescription";
            // 
            // txtLogin
            // 
            resources.ApplyResources(this.txtLogin, "txtLogin");
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // txtPassword
            // 
            resources.ApplyResources(this.txtPassword, "txtPassword");
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // cbxTenNhom
            // 
            resources.ApplyResources(this.cbxTenNhom, "cbxTenNhom");
            this.cbxTenNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTenNhom.FormattingEnabled = true;
            this.cbxTenNhom.Name = "cbxTenNhom";
            this.cbxTenNhom.SelectedIndexChanged += new System.EventHandler(this.cbxTenhNhom_SelectedIndexChanged);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.chkChiNhanCB);
            this.panel1.Controls.Add(this.chkBaoCaoDoiChieuXoa);
            this.panel1.Controls.Add(this.chkBaoCaoDoiChieuSua);
            this.panel1.Controls.Add(this.chkBaoCaoDoiChieuXem);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.chkQuanLyNhanVienXoa);
            this.panel1.Controls.Add(this.chkQuanLyNhanVienSua);
            this.panel1.Controls.Add(this.chkQuanLyNhanVienThem);
            this.panel1.Controls.Add(this.label17);
            this.panel1.Controls.Add(this.chkQuanLyNhanVienXem);
            this.panel1.Controls.Add(this.chkBaoCaoAnhThumbnailXoa);
            this.panel1.Controls.Add(this.chkBaoCaoSuKienXoa);
            this.panel1.Controls.Add(this.chkBaoCaoSuKienSua);
            this.panel1.Controls.Add(this.chkBaoCaoAnhThumbnailSua);
            this.panel1.Controls.Add(this.chkBaoCaoSuKienXem);
            this.panel1.Controls.Add(this.chkBaoCaoAnhThumbnailXem);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.chkBaoCaoWeb);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.chkQuanLyNguoiDung);
            this.panel1.Controls.Add(this.chkCauHinhHeThong);
            this.panel1.Controls.Add(this.chkBaoCaoLOG);
            this.panel1.Name = "panel1";
            // 
            // chkChiNhanCB
            // 
            resources.ApplyResources(this.chkChiNhanCB, "chkChiNhanCB");
            this.chkChiNhanCB.Name = "chkChiNhanCB";
            this.chkChiNhanCB.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoDoiChieuXoa
            // 
            resources.ApplyResources(this.chkBaoCaoDoiChieuXoa, "chkBaoCaoDoiChieuXoa");
            this.chkBaoCaoDoiChieuXoa.Name = "chkBaoCaoDoiChieuXoa";
            this.chkBaoCaoDoiChieuXoa.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoDoiChieuSua
            // 
            resources.ApplyResources(this.chkBaoCaoDoiChieuSua, "chkBaoCaoDoiChieuSua");
            this.chkBaoCaoDoiChieuSua.Name = "chkBaoCaoDoiChieuSua";
            this.chkBaoCaoDoiChieuSua.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoDoiChieuXem
            // 
            resources.ApplyResources(this.chkBaoCaoDoiChieuXem, "chkBaoCaoDoiChieuXem");
            this.chkBaoCaoDoiChieuXem.Name = "chkBaoCaoDoiChieuXem";
            this.chkBaoCaoDoiChieuXem.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // chkQuanLyNhanVienXoa
            // 
            resources.ApplyResources(this.chkQuanLyNhanVienXoa, "chkQuanLyNhanVienXoa");
            this.chkQuanLyNhanVienXoa.Name = "chkQuanLyNhanVienXoa";
            this.chkQuanLyNhanVienXoa.UseVisualStyleBackColor = true;
            // 
            // chkQuanLyNhanVienSua
            // 
            resources.ApplyResources(this.chkQuanLyNhanVienSua, "chkQuanLyNhanVienSua");
            this.chkQuanLyNhanVienSua.Name = "chkQuanLyNhanVienSua";
            this.chkQuanLyNhanVienSua.UseVisualStyleBackColor = true;
            // 
            // chkQuanLyNhanVienThem
            // 
            resources.ApplyResources(this.chkQuanLyNhanVienThem, "chkQuanLyNhanVienThem");
            this.chkQuanLyNhanVienThem.Name = "chkQuanLyNhanVienThem";
            this.chkQuanLyNhanVienThem.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.Name = "label17";
            // 
            // chkQuanLyNhanVienXem
            // 
            resources.ApplyResources(this.chkQuanLyNhanVienXem, "chkQuanLyNhanVienXem");
            this.chkQuanLyNhanVienXem.Name = "chkQuanLyNhanVienXem";
            this.chkQuanLyNhanVienXem.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoAnhThumbnailXoa
            // 
            resources.ApplyResources(this.chkBaoCaoAnhThumbnailXoa, "chkBaoCaoAnhThumbnailXoa");
            this.chkBaoCaoAnhThumbnailXoa.Name = "chkBaoCaoAnhThumbnailXoa";
            this.chkBaoCaoAnhThumbnailXoa.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoSuKienXoa
            // 
            resources.ApplyResources(this.chkBaoCaoSuKienXoa, "chkBaoCaoSuKienXoa");
            this.chkBaoCaoSuKienXoa.Name = "chkBaoCaoSuKienXoa";
            this.chkBaoCaoSuKienXoa.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoSuKienSua
            // 
            resources.ApplyResources(this.chkBaoCaoSuKienSua, "chkBaoCaoSuKienSua");
            this.chkBaoCaoSuKienSua.Name = "chkBaoCaoSuKienSua";
            this.chkBaoCaoSuKienSua.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoAnhThumbnailSua
            // 
            resources.ApplyResources(this.chkBaoCaoAnhThumbnailSua, "chkBaoCaoAnhThumbnailSua");
            this.chkBaoCaoAnhThumbnailSua.Name = "chkBaoCaoAnhThumbnailSua";
            this.chkBaoCaoAnhThumbnailSua.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoSuKienXem
            // 
            resources.ApplyResources(this.chkBaoCaoSuKienXem, "chkBaoCaoSuKienXem");
            this.chkBaoCaoSuKienXem.Name = "chkBaoCaoSuKienXem";
            this.chkBaoCaoSuKienXem.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoAnhThumbnailXem
            // 
            resources.ApplyResources(this.chkBaoCaoAnhThumbnailXem, "chkBaoCaoAnhThumbnailXem");
            this.chkBaoCaoAnhThumbnailXem.Name = "chkBaoCaoAnhThumbnailXem";
            this.chkBaoCaoAnhThumbnailXem.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // chkBaoCaoWeb
            // 
            resources.ApplyResources(this.chkBaoCaoWeb, "chkBaoCaoWeb");
            this.chkBaoCaoWeb.Name = "chkBaoCaoWeb";
            this.chkBaoCaoWeb.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // chkQuanLyNguoiDung
            // 
            resources.ApplyResources(this.chkQuanLyNguoiDung, "chkQuanLyNguoiDung");
            this.chkQuanLyNguoiDung.Name = "chkQuanLyNguoiDung";
            this.chkQuanLyNguoiDung.UseVisualStyleBackColor = true;
            // 
            // chkCauHinhHeThong
            // 
            resources.ApplyResources(this.chkCauHinhHeThong, "chkCauHinhHeThong");
            this.chkCauHinhHeThong.Name = "chkCauHinhHeThong";
            this.chkCauHinhHeThong.UseVisualStyleBackColor = true;
            // 
            // chkBaoCaoLOG
            // 
            resources.ApplyResources(this.chkBaoCaoLOG, "chkBaoCaoLOG");
            this.chkBaoCaoLOG.Name = "chkBaoCaoLOG";
            this.chkBaoCaoLOG.UseVisualStyleBackColor = true;
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseDown);
            this.lblTieuDe.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseMove);
            this.lblTieuDe.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseUp);
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txtName);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.txtDescription);
            this.panel2.Controls.Add(this.cbxTenNhom);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.txtLogin);
            this.panel2.Controls.Add(this.btnCancel);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.btnOK);
            this.panel2.Controls.Add(this.txtPassword);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Name = "panel2";
            // 
            // frmUser
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmUser";
            this.ShowInTaskbar = false;
            this.Load += new System.EventHandler(this.frmUser_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxTenNhom;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkQuanLyNhanVienXoa;
        private System.Windows.Forms.CheckBox chkQuanLyNhanVienSua;
        private System.Windows.Forms.CheckBox chkQuanLyNhanVienThem;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.CheckBox chkQuanLyNhanVienXem;
        private System.Windows.Forms.CheckBox chkBaoCaoAnhThumbnailXoa;
        private System.Windows.Forms.CheckBox chkBaoCaoAnhThumbnailSua;
        private System.Windows.Forms.CheckBox chkBaoCaoAnhThumbnailXem;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox chkBaoCaoSuKienXoa;
        private System.Windows.Forms.CheckBox chkBaoCaoSuKienSua;
        private System.Windows.Forms.CheckBox chkBaoCaoSuKienXem;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox chkBaoCaoWeb;
        private System.Windows.Forms.CheckBox chkQuanLyNguoiDung;
        private System.Windows.Forms.CheckBox chkCauHinhHeThong;
        private System.Windows.Forms.CheckBox chkBaoCaoLOG;
        private System.Windows.Forms.CheckBox chkBaoCaoDoiChieuXoa;
        private System.Windows.Forms.CheckBox chkBaoCaoDoiChieuSua;
        private System.Windows.Forms.CheckBox chkBaoCaoDoiChieuXem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox chkChiNhanCB;
    }
}