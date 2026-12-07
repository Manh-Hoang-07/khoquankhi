namespace STM_KhaiThac_AnNinh.Forms.HeThong
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.labelSystemDescription = new System.Windows.Forms.Label();
            this.labelSystemName = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelLogin = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.iconPicKeyBoard = new FontAwesome.Sharp.IconPictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.iconPictureBox3 = new FontAwesome.Sharp.IconPictureBox();
            this.iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            this.checkRememberLogin = new RJCodeAdvance.RJControls.RJToggleButton();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new RJCodeAdvance.RJControls.RJButton();
            this.iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.btnClose = new FontAwesome.Sharp.IconButton();
            this.iconDropDownButton1 = new FontAwesome.Sharp.IconDropDownButton();
            this.miniToolStrip = new System.Windows.Forms.MenuStrip();
            this.panel2.SuspendLayout();
            this.panelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPicKeyBoard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelSystemDescription
            // 
            resources.ApplyResources(this.labelSystemDescription, "labelSystemDescription");
            this.labelSystemDescription.BackColor = System.Drawing.Color.Transparent;
            this.labelSystemDescription.ForeColor = System.Drawing.Color.White;
            this.labelSystemDescription.Name = "labelSystemDescription";
            // 
            // labelSystemName
            // 
            resources.ApplyResources(this.labelSystemName, "labelSystemName");
            this.labelSystemName.BackColor = System.Drawing.Color.Transparent;
            this.labelSystemName.ForeColor = System.Drawing.Color.Red;
            this.labelSystemName.Name = "labelSystemName";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackgroundImage = global::STM_KhaiThac_AnNinh.Properties.Resources.LoginPageImage;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.panelLogin);
            this.panel2.Controls.Add(this.labelSystemName);
            this.panel2.Controls.Add(this.labelSystemDescription);
            this.panel2.Name = "panel2";
            // 
            // panelLogin
            // 
            resources.ApplyResources(this.panelLogin, "panelLogin");
            this.panelLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.panelLogin.Controls.Add(this.label2);
            this.panelLogin.Controls.Add(this.iconPicKeyBoard);
            this.panelLogin.Controls.Add(this.label1);
            this.panelLogin.Controls.Add(this.iconPictureBox3);
            this.panelLogin.Controls.Add(this.iconPictureBox2);
            this.panelLogin.Controls.Add(this.checkRememberLogin);
            this.panelLogin.Controls.Add(this.txtPassword);
            this.panelLogin.Controls.Add(this.btnLogin);
            this.panelLogin.Controls.Add(this.iconPictureBox1);
            this.panelLogin.Controls.Add(this.txtLogin);
            this.panelLogin.Controls.Add(this.btnClose);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            // 
            // iconPicKeyBoard
            // 
            resources.ApplyResources(this.iconPicKeyBoard, "iconPicKeyBoard");
            this.iconPicKeyBoard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.iconPicKeyBoard.IconChar = FontAwesome.Sharp.IconChar.Keyboard;
            this.iconPicKeyBoard.IconColor = System.Drawing.Color.White;
            this.iconPicKeyBoard.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPicKeyBoard.IconSize = 40;
            this.iconPicKeyBoard.Name = "iconPicKeyBoard";
            this.iconPicKeyBoard.TabStop = false;
            this.iconPicKeyBoard.Click += new System.EventHandler(this.iconPicKeyBoard_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // iconPictureBox3
            // 
            resources.ApplyResources(this.iconPictureBox3, "iconPictureBox3");
            this.iconPictureBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.iconPictureBox3.IconChar = FontAwesome.Sharp.IconChar.Key;
            this.iconPictureBox3.IconColor = System.Drawing.Color.White;
            this.iconPictureBox3.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconPictureBox3.Name = "iconPictureBox3";
            this.iconPictureBox3.TabStop = false;
            // 
            // iconPictureBox2
            // 
            resources.ApplyResources(this.iconPictureBox2, "iconPictureBox2");
            this.iconPictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.User;
            this.iconPictureBox2.IconColor = System.Drawing.Color.White;
            this.iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconPictureBox2.Name = "iconPictureBox2";
            this.iconPictureBox2.TabStop = false;
            // 
            // checkRememberLogin
            // 
            resources.ApplyResources(this.checkRememberLogin, "checkRememberLogin");
            this.checkRememberLogin.Name = "checkRememberLogin";
            this.checkRememberLogin.OffBackColor = System.Drawing.Color.Gray;
            this.checkRememberLogin.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.checkRememberLogin.OnBackColor = System.Drawing.Color.Orange;
            this.checkRememberLogin.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.checkRememberLogin.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            resources.ApplyResources(this.txtPassword, "txtPassword");
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            resources.ApplyResources(this.btnLogin, "btnLogin");
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnLogin.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnLogin.BorderColor = System.Drawing.Color.White;
            this.btnLogin.BorderRadius = 20;
            this.btnLogin.BorderSize = 1;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.TextColor = System.Drawing.Color.White;
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // iconPictureBox1
            // 
            resources.ApplyResources(this.iconPictureBox1, "iconPictureBox1");
            this.iconPictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.iconPictureBox1.BackgroundImage = global::STM_KhaiThac_AnNinh.Properties.Resources.loginpng;
            this.iconPictureBox1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconPictureBox1.IconColor = System.Drawing.SystemColors.ControlText;
            this.iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox1.IconSize = 107;
            this.iconPictureBox1.Name = "iconPictureBox1";
            this.iconPictureBox1.TabStop = false;
            // 
            // txtLogin
            // 
            resources.ApplyResources(this.txtLogin, "txtLogin");
            this.txtLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.TextChanged += new System.EventHandler(this.txtUserName_TextChanged);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.X;
            this.btnClose.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 10;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // iconDropDownButton1
            // 
            resources.ApplyResources(this.iconDropDownButton1, "iconDropDownButton1");
            this.iconDropDownButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconDropDownButton1.IconColor = System.Drawing.Color.Black;
            this.iconDropDownButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconDropDownButton1.Name = "iconDropDownButton1";
            // 
            // miniToolStrip
            // 
            resources.ApplyResources(this.miniToolStrip, "miniToolStrip");
            this.miniToolStrip.AccessibleRole = System.Windows.Forms.AccessibleRole.ComboBox;
            this.miniToolStrip.Name = "miniToolStrip";
            // 
            // frmLogin
            // 
            this.AcceptButton = this.btnLogin;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.panel2);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLogin";
            this.ShowInTaskbar = false;
            this.Load += new System.EventHandler(this.frmLogin_Load);
            this.panel2.ResumeLayout(false);
            this.panelLogin.ResumeLayout(false);
            this.panelLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPicKeyBoard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label labelSystemDescription;
        private System.Windows.Forms.Label labelSystemName;
        private System.Windows.Forms.Panel panel2;
        private FontAwesome.Sharp.IconDropDownButton iconDropDownButton1;
        private System.Windows.Forms.MenuStrip miniToolStrip;
        private FontAwesome.Sharp.IconButton btnClose;
        private System.Windows.Forms.TextBox txtLogin;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private RJCodeAdvance.RJControls.RJButton btnLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private RJCodeAdvance.RJControls.RJToggleButton checkRememberLogin;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox3;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconPictureBox iconPicKeyBoard;
        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Label label2;
    }
}