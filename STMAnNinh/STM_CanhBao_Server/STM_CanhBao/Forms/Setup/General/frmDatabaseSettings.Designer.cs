namespace STM_CanhBao.Forms.Setup.General
{
    partial class frmDatabaseSettings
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
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnTestMqtt = new System.Windows.Forms.Button();
            this.grpMqtt = new System.Windows.Forms.GroupBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.grpDatabase = new System.Windows.Forms.GroupBox();
            this.components = new System.ComponentModel.Container();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabDatabase = new System.Windows.Forms.TabPage();
            this.tabMqtt = new System.Windows.Forms.TabPage();
            this.lblMqttHost = new System.Windows.Forms.Label();
            this.txtMqttHost = new System.Windows.Forms.TextBox();
            this.lblMqttPort = new System.Windows.Forms.Label();
            this.numMqttPort = new System.Windows.Forms.NumericUpDown();
            this.lblMqttUser = new System.Windows.Forms.Label();
            this.txtMqttUser = new System.Windows.Forms.TextBox();
            this.lblMqttPassword = new System.Windows.Forms.Label();
            this.txtMqttPassword = new System.Windows.Forms.TextBox();
            this.chkMqttTls = new System.Windows.Forms.CheckBox();
            this.lblHost = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPasswordHint = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.tabs.SuspendLayout();
            this.tabDatabase.SuspendLayout();
            this.tabMqtt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMqttPort)).BeginInit();
            this.SuspendLayout();
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.Controls.Add(this.pnlFooter);
            // 
            // pnlFooter
            // 
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 310);
            this.pnlFooter.Size = new System.Drawing.Size(664, 48);
            this.grpMqtt.Controls.Add(this.btnTestMqtt);
            // 
            // btnTestMqtt
            // 
            this.btnTestMqtt.Name = "btnTestMqtt";
            this.btnTestMqtt.Location = new System.Drawing.Point(140, 170);
            this.btnTestMqtt.Size = new System.Drawing.Size(160, 25);
            this.btnTestMqtt.Text = "Kiểm tra kết nối";
            this.btnTestMqtt.UseVisualStyleBackColor = true;
            this.btnTestMqtt.Click += new System.EventHandler(this.btnTest_Click);
            this.grpMqtt.Controls.Add(this.chkMqttTls);
            this.grpMqtt.Controls.Add(this.txtMqttPassword);
            this.grpMqtt.Controls.Add(this.lblMqttPassword);
            this.grpMqtt.Controls.Add(this.txtMqttUser);
            this.grpMqtt.Controls.Add(this.lblMqttUser);
            this.grpMqtt.Controls.Add(this.numMqttPort);
            this.grpMqtt.Controls.Add(this.lblMqttPort);
            this.grpMqtt.Controls.Add(this.txtMqttHost);
            this.grpMqtt.Controls.Add(this.lblMqttHost);
            this.tabMqtt.Controls.Add(this.grpMqtt);
            // 
            // grpMqtt
            // 
            this.grpMqtt.Name = "grpMqtt";
            this.grpMqtt.Location = new System.Drawing.Point(11, 8);
            this.grpMqtt.Size = new System.Drawing.Size(610, 206);
            this.grpMqtt.TabStop = false;
            this.grpMqtt.Text = "Máy chủ sự kiện thời gian thực (MQTT)";
            this.grpDatabase.Controls.Add(this.chkShowPassword);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(410, 123);
            this.chkShowPassword.TabIndex = 11;
            this.chkShowPassword.Text = "Hiện mật khẩu";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            this.grpDatabase.Controls.Add(this.btnTest);
            this.grpDatabase.Controls.Add(this.lblPasswordHint);
            this.grpDatabase.Controls.Add(this.txtPassword);
            this.grpDatabase.Controls.Add(this.lblPassword);
            this.grpDatabase.Controls.Add(this.txtUsername);
            this.grpDatabase.Controls.Add(this.lblUsername);
            this.grpDatabase.Controls.Add(this.txtDatabase);
            this.grpDatabase.Controls.Add(this.lblDatabase);
            this.grpDatabase.Controls.Add(this.numPort);
            this.grpDatabase.Controls.Add(this.lblPort);
            this.grpDatabase.Controls.Add(this.txtHost);
            this.grpDatabase.Controls.Add(this.lblHost);
            this.tabDatabase.Controls.Add(this.grpDatabase);
            // 
            // grpDatabase
            // 
            this.grpDatabase.Name = "grpDatabase";
            this.grpDatabase.Location = new System.Drawing.Point(11, 8);
            this.grpDatabase.Size = new System.Drawing.Size(610, 206);
            this.grpDatabase.TabStop = false;
            this.grpDatabase.Text = "Máy chủ PostgreSQL";
            //
            // tabs
            //
            this.tabs.Controls.Add(this.tabDatabase);
            this.tabs.Controls.Add(this.tabMqtt);
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(640, 250);
            this.tabs.TabIndex = 0;
            //
            // tabDatabase
            //
            this.tabDatabase.Location = new System.Drawing.Point(4, 24);
            this.tabDatabase.Name = "tabDatabase";
            this.tabDatabase.BackColor = System.Drawing.Color.White;
            this.tabDatabase.Size = new System.Drawing.Size(456, 208);
            this.tabDatabase.Text = "Kết nối CSDL";
            this.tabDatabase.UseVisualStyleBackColor = true;
            //
            // tabMqtt
            //
            this.tabMqtt.Location = new System.Drawing.Point(4, 24);
            this.tabMqtt.Name = "tabMqtt";
            this.tabMqtt.BackColor = System.Drawing.Color.White;
            this.tabMqtt.Size = new System.Drawing.Size(456, 208);
            this.tabMqtt.Text = "MQTT";
            this.tabMqtt.UseVisualStyleBackColor = true;
            //
            // lblMqttHost
            //
            this.lblMqttHost.AutoSize = true;
            this.lblMqttHost.Location = new System.Drawing.Point(16, 25);
            this.lblMqttHost.Name = "lblMqttHost";
            this.lblMqttHost.Text = "Máy chủ:";
            //
            // txtMqttHost
            //
            this.txtMqttHost.Location = new System.Drawing.Point(140, 22);
            this.txtMqttHost.Name = "txtMqttHost";
            this.txtMqttHost.Size = new System.Drawing.Size(250, 23);

            //
            // lblMqttPort
            //
            this.lblMqttPort.AutoSize = true;
            this.lblMqttPort.Location = new System.Drawing.Point(410, 25);
            this.lblMqttPort.Name = "lblMqttPort";
            this.lblMqttPort.Text = "Cổng:";
            //
            // numMqttPort
            //
            this.numMqttPort.Location = new System.Drawing.Point(526, 22);
            this.numMqttPort.Name = "numMqttPort";
            this.numMqttPort.Size = new System.Drawing.Size(70, 23);
            this.numMqttPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numMqttPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMqttPort.Value = new decimal(new int[] { 1883, 0, 0, 0 });
            //
            // lblMqttUser
            //
            this.lblMqttUser.AutoSize = true;
            this.lblMqttUser.Location = new System.Drawing.Point(16, 58);
            this.lblMqttUser.Name = "lblMqttUser";
            this.lblMqttUser.Text = "Tài khoản:";
            //
            // txtMqttUser
            //
            this.txtMqttUser.Location = new System.Drawing.Point(140, 55);
            this.txtMqttUser.Name = "txtMqttUser";
            this.txtMqttUser.Size = new System.Drawing.Size(250, 23);

            //
            // lblMqttPassword
            //
            this.lblMqttPassword.AutoSize = true;
            this.lblMqttPassword.Location = new System.Drawing.Point(16, 91);
            this.lblMqttPassword.Name = "lblMqttPassword";
            this.lblMqttPassword.Text = "Mật khẩu:";
            //
            // txtMqttPassword
            //
            this.txtMqttPassword.Location = new System.Drawing.Point(140, 88);
            this.txtMqttPassword.Name = "txtMqttPassword";
            this.txtMqttPassword.Size = new System.Drawing.Size(250, 23);
            this.txtMqttPassword.UseSystemPasswordChar = true;
            //
            // chkMqttTls
            //
            this.chkMqttTls.AutoSize = true;
            this.chkMqttTls.Location = new System.Drawing.Point(140, 123);
            this.chkMqttTls.Name = "chkMqttTls";
            this.chkMqttTls.Text = "Kết nối mã hóa TLS";
            this.chkMqttTls.UseVisualStyleBackColor = true;
            //
            // lblHost
            //
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(16, 25);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(53, 15);
            this.lblHost.TabIndex = 0;
            this.lblHost.Text = "Máy chủ:";
            //
            // txtHost
            //
            this.txtHost.Location = new System.Drawing.Point(140, 22);
            this.txtHost.Name = "txtHost";
            this.txtHost.Size = new System.Drawing.Size(250, 23);
            this.txtHost.TabIndex = 1;
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(410, 25);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(34, 15);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "Cổng:";
            //
            // numPort
            //
            this.numPort.Location = new System.Drawing.Point(526, 22);
            this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(70, 23);
            this.numPort.TabIndex = 3;
            this.numPort.Value = new decimal(new int[] { 5432, 0, 0, 0 });
            //
            // lblDatabase
            //
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(16, 58);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(55, 15);
            this.lblDatabase.TabIndex = 4;
            this.lblDatabase.Text = "Tên CSDL:";
            //
            // txtDatabase
            //
            this.txtDatabase.Location = new System.Drawing.Point(140, 55);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(250, 23);
            this.txtDatabase.TabIndex = 5;
            //
            // lblUsername
            //
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(16, 91);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(57, 15);
            this.lblUsername.TabIndex = 6;
            this.lblUsername.Text = "Tài khoản:";
            //
            // txtUsername
            //
            this.txtUsername.Location = new System.Drawing.Point(140, 88);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(250, 23);
            this.txtUsername.TabIndex = 7;
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(16, 124);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(57, 15);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "Mật khẩu:";
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(140, 121);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 23);
            this.txtPassword.TabIndex = 9;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // lblPasswordHint
            //
            this.lblPasswordHint.AutoSize = true;
            this.lblPasswordHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblPasswordHint.Location = new System.Drawing.Point(137, 148);
            this.lblPasswordHint.Name = "lblPasswordHint";
            this.lblPasswordHint.Size = new System.Drawing.Size(207, 15);
            this.lblPasswordHint.TabIndex = 10;
            this.lblPasswordHint.Text = "Để trống để giữ mật khẩu đã lưu";
            this.lblPasswordHint.Visible = false;
            //
            // lblStatus
            //
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Location = new System.Drawing.Point(16, 266);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(634, 40);
            this.lblStatus.TabIndex = 11;
            //
            // btnTest
            //
            this.btnTest.Location = new System.Drawing.Point(140, 170);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(160, 25);
            this.btnTest.TabIndex = 12;
            this.btnTest.Text = "Kiểm tra kết nối";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(466, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 27);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(560, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // frmDatabaseSettings
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(664, 358);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDatabaseSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cấu hình cơ sở dữ liệu";
            this.Load += new System.EventHandler(this.frmDatabaseSettings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.tabs.ResumeLayout(false);
            this.tabDatabase.ResumeLayout(false);
            this.tabDatabase.PerformLayout();
            this.tabMqtt.ResumeLayout(false);
            this.tabMqtt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMqttPort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabDatabase;
        private System.Windows.Forms.TabPage tabMqtt;
        private System.Windows.Forms.Label lblMqttHost;
        private System.Windows.Forms.TextBox txtMqttHost;
        private System.Windows.Forms.Label lblMqttPort;
        private System.Windows.Forms.NumericUpDown numMqttPort;
        private System.Windows.Forms.Label lblMqttUser;
        private System.Windows.Forms.TextBox txtMqttUser;
        private System.Windows.Forms.Label lblMqttPassword;
        private System.Windows.Forms.TextBox txtMqttPassword;
        private System.Windows.Forms.CheckBox chkMqttTls;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPasswordHint;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.GroupBox grpDatabase;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.GroupBox grpMqtt;
        private System.Windows.Forms.Button btnTestMqtt;
        private System.Windows.Forms.Panel pnlFooter;
    }
}
