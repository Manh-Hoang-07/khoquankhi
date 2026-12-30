namespace STM_KhaiThac_AnNinh.Forms.Setup.General
{
    partial class frmCauHinhPostgreSQL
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
            this.btnTestMqtt = new System.Windows.Forms.Button();
            this.lblMqttPort = new System.Windows.Forms.Label();
            this.grpMqtt = new System.Windows.Forms.GroupBox();
            this.btnTestVms = new System.Windows.Forms.Button();
            this.lblVmsDbPort = new System.Windows.Forms.Label();
            this.btnTestLuuTruAnh = new System.Windows.Forms.Button();
            this.btnTestElastic = new System.Windows.Forms.Button();
            this.lblImagePort = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.grpDatabase = new System.Windows.Forms.GroupBox();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabDatabase = new System.Windows.Forms.TabPage();
            this.lblServer = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.tabVms = new System.Windows.Forms.TabPage();
            this.grpVmsDatabase = new System.Windows.Forms.GroupBox();
            this.lblVmsDbHost = new System.Windows.Forms.Label();
            this.txtVmsDbHost = new System.Windows.Forms.TextBox();
            this.numVmsDbPort = new System.Windows.Forms.NumericUpDown();
            this.lblVmsDbName = new System.Windows.Forms.Label();
            this.txtVmsDbName = new System.Windows.Forms.TextBox();
            this.lblVmsDbUser = new System.Windows.Forms.Label();
            this.txtVmsDbUser = new System.Windows.Forms.TextBox();
            this.lblVmsDbPassword = new System.Windows.Forms.Label();
            this.txtVmsDbPassword = new System.Windows.Forms.TextBox();
            this.grpVmsServer = new System.Windows.Forms.GroupBox();
            this.lblVmsHost = new System.Windows.Forms.Label();
            this.txtVmsHost = new System.Windows.Forms.TextBox();
            this.lblVmsPorts = new System.Windows.Forms.Label();
            this.numVmsApiPort = new System.Windows.Forms.NumericUpDown();
            this.numVmsRecordPort = new System.Windows.Forms.NumericUpDown();
            this.lblVmsUser = new System.Windows.Forms.Label();
            this.txtVmsUser = new System.Windows.Forms.TextBox();
            this.lblVmsPassword = new System.Windows.Forms.Label();
            this.txtVmsPassword = new System.Windows.Forms.TextBox();
            this.lblVmsSeconds = new System.Windows.Forms.Label();
            this.numVmsSecondsBefore = new System.Windows.Forms.NumericUpDown();
            this.numVmsSecondsAfter = new System.Windows.Forms.NumericUpDown();
            this.tabLuuTruAnh = new System.Windows.Forms.TabPage();
            this.tabElastic = new System.Windows.Forms.TabPage();
            this.grpElastic = new System.Windows.Forms.GroupBox();
            this.lblElasticUri = new System.Windows.Forms.Label();
            this.txtElasticUri = new System.Windows.Forms.TextBox();
            this.lblElasticUser = new System.Windows.Forms.Label();
            this.txtElasticUser = new System.Windows.Forms.TextBox();
            this.lblElasticPassword = new System.Windows.Forms.Label();
            this.txtElasticPassword = new System.Windows.Forms.TextBox();
            this.lblElasticFingerprint = new System.Windows.Forms.Label();
            this.txtElasticFingerprint = new System.Windows.Forms.TextBox();
            this.grpImage = new System.Windows.Forms.GroupBox();
            this.lblImageHost = new System.Windows.Forms.Label();
            this.txtImageHost = new System.Windows.Forms.TextBox();
            this.numImagePort = new System.Windows.Forms.NumericUpDown();
            this.tabMqtt = new System.Windows.Forms.TabPage();
            this.lblMqttHost = new System.Windows.Forms.Label();
            this.txtMqttHost = new System.Windows.Forms.TextBox();
            this.numMqttPort = new System.Windows.Forms.NumericUpDown();
            this.lblMqttUser = new System.Windows.Forms.Label();
            this.txtMqttUser = new System.Windows.Forms.TextBox();
            this.lblMqttPassword = new System.Windows.Forms.Label();
            this.txtMqttPassword = new System.Windows.Forms.TextBox();
            this.chkMqttTls = new System.Windows.Forms.CheckBox();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabs.SuspendLayout();
            this.tabDatabase.SuspendLayout();
            this.tabVms.SuspendLayout();
            this.grpVmsDatabase.SuspendLayout();
            this.grpVmsServer.SuspendLayout();
            this.tabLuuTruAnh.SuspendLayout();
            this.tabElastic.SuspendLayout();
            this.grpElastic.SuspendLayout();
            this.grpImage.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsDbPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsApiPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsRecordPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsSecondsBefore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsSecondsAfter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImagePort)).BeginInit();
            this.SuspendLayout();
            this.grpMqtt.Controls.Add(this.btnTestMqtt);
            // 
            // btnTestMqtt
            // 
            this.btnTestMqtt.Name = "btnTestMqtt";
            this.btnTestMqtt.Location = new System.Drawing.Point(140, 157);
            this.btnTestMqtt.Size = new System.Drawing.Size(160, 25);
            this.btnTestMqtt.Text = "Kiểm tra kết nối";
            this.btnTestMqtt.UseVisualStyleBackColor = true;
            this.btnTestMqtt.Click += new System.EventHandler(this.btnTest_Click);
            this.grpMqtt.Controls.Add(this.lblMqttPort);
            // 
            // lblMqttPort
            // 
            this.lblMqttPort.Name = "lblMqttPort";
            this.lblMqttPort.AutoSize = true;
            this.lblMqttPort.Location = new System.Drawing.Point(410, 25);
            this.lblMqttPort.Text = "Cổng:";
            this.grpMqtt.Controls.Add(this.chkMqttTls);
            this.grpMqtt.Controls.Add(this.txtMqttPassword);
            this.grpMqtt.Controls.Add(this.lblMqttPassword);
            this.grpMqtt.Controls.Add(this.txtMqttUser);
            this.grpMqtt.Controls.Add(this.lblMqttUser);
            this.grpMqtt.Controls.Add(this.numMqttPort);
            this.grpMqtt.Controls.Add(this.txtMqttHost);
            this.grpMqtt.Controls.Add(this.lblMqttHost);
            this.tabMqtt.Controls.Add(this.grpMqtt);
            // 
            // grpMqtt
            // 
            this.grpMqtt.Name = "grpMqtt";
            this.grpMqtt.Location = new System.Drawing.Point(11, 8);
            this.grpMqtt.Size = new System.Drawing.Size(610, 192);
            this.grpMqtt.TabStop = false;
            this.grpMqtt.Text = "Máy chủ sự kiện thời gian thực (MQTT)";
            this.tabVms.Controls.Add(this.btnTestVms);
            // 
            // btnTestVms
            // 
            this.btnTestVms.Name = "btnTestVms";
            this.btnTestVms.Location = new System.Drawing.Point(151, 369);
            this.btnTestVms.Size = new System.Drawing.Size(160, 25);
            this.btnTestVms.Text = "Kiểm tra kết nối";
            this.btnTestVms.UseVisualStyleBackColor = true;
            this.btnTestVms.Click += new System.EventHandler(this.btnTest_Click);
            this.grpVmsDatabase.Controls.Add(this.lblVmsDbPort);
            // 
            // lblVmsDbPort
            // 
            this.lblVmsDbPort.Name = "lblVmsDbPort";
            this.lblVmsDbPort.AutoSize = true;
            this.lblVmsDbPort.Location = new System.Drawing.Point(410, 25);
            this.lblVmsDbPort.Text = "Cổng:";
            this.tabLuuTruAnh.Controls.Add(this.btnTestLuuTruAnh);
            // 
            // btnTestServers
            // 
            this.btnTestLuuTruAnh.Name = "btnTestLuuTruAnh";
            this.btnTestLuuTruAnh.Location = new System.Drawing.Point(180, 72);
            this.btnTestLuuTruAnh.Size = new System.Drawing.Size(160, 25);
            this.btnTestLuuTruAnh.Text = "Kiểm tra kết nối";
            this.btnTestLuuTruAnh.UseVisualStyleBackColor = true;
            this.btnTestLuuTruAnh.Click += new System.EventHandler(this.btnTest_Click);
            this.tabElastic.Controls.Add(this.btnTestElastic);
            this.btnTestElastic.Name = "btnTestElastic";
            this.btnTestElastic.Location = new System.Drawing.Point(180, 240);
            this.btnTestElastic.Size = new System.Drawing.Size(160, 25);
            this.btnTestElastic.Text = "Kiểm tra kết nối";
            this.btnTestElastic.UseVisualStyleBackColor = true;
            this.btnTestElastic.Click += new System.EventHandler(this.btnTest_Click);
            this.grpImage.Controls.Add(this.lblImagePort);
            // 
            // lblImagePort
            // 
            this.lblImagePort.Name = "lblImagePort";
            this.lblImagePort.AutoSize = true;
            this.lblImagePort.Location = new System.Drawing.Point(410, 25);
            this.lblImagePort.Text = "Cổng:";
            this.grpDatabase.Controls.Add(this.lblPort);
            // 
            // lblPort
            // 
            this.lblPort.Name = "lblPort";
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(410, 25);
            this.lblPort.Text = "Cổng:";
            this.grpDatabase.Controls.Add(this.btnTest);
            this.grpDatabase.Controls.Add(this.txtPassword);
            this.grpDatabase.Controls.Add(this.lblPassword);
            this.grpDatabase.Controls.Add(this.txtUser);
            this.grpDatabase.Controls.Add(this.lblUser);
            this.grpDatabase.Controls.Add(this.txtDatabase);
            this.grpDatabase.Controls.Add(this.lblDatabase);
            this.grpDatabase.Controls.Add(this.numPort);
            this.grpDatabase.Controls.Add(this.txtServer);
            this.grpDatabase.Controls.Add(this.lblServer);
            this.tabDatabase.Controls.Add(this.grpDatabase);
            // 
            // grpDatabase
            // 
            this.grpDatabase.Name = "grpDatabase";
            this.grpDatabase.Location = new System.Drawing.Point(11, 8);
            this.grpDatabase.Size = new System.Drawing.Size(610, 192);
            this.grpDatabase.TabStop = false;
            this.grpDatabase.Text = "Máy chủ PostgreSQL";
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabDatabase);
            this.tabs.Controls.Add(this.tabLuuTruAnh);
            this.tabs.Controls.Add(this.tabElastic);
            this.tabs.Controls.Add(this.tabVms);
            this.tabs.Controls.Add(this.tabMqtt);
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(640, 430);
            this.tabs.TabIndex = 0;
            // 
            // tabDatabase
            // 
            this.tabDatabase.BackColor = System.Drawing.Color.White;
            this.tabDatabase.Location = new System.Drawing.Point(4, 24);
            this.tabDatabase.Name = "tabDatabase";
            this.tabDatabase.Padding = new System.Windows.Forms.Padding(3);
            this.tabDatabase.Size = new System.Drawing.Size(532, 332);
            this.tabDatabase.TabIndex = 1;
            this.tabDatabase.Text = "Kết nối CSDL";
            // 
            // lblServer
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.Location = new System.Drawing.Point(16, 25);
            this.lblServer.Name = "lblServer";
            this.lblServer.TabIndex = 2;
            this.lblServer.Text = "Máy chủ:";
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(140, 22);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(250, 23);
            this.txtServer.TabIndex = 3;
            // 
            // numPort
            // 
            this.numPort.Location = new System.Drawing.Point(526, 22);
            this.numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(70, 23);
            this.numPort.TabIndex = 4;
            this.numPort.Value = new decimal(new int[] {
            5432,
            0,
            0,
            0});
            // 
            // lblDatabase
            // 
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(16, 58);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.TabIndex = 5;
            this.lblDatabase.Text = "Tên CSDL:";
            // 
            // txtDatabase
            // 
            this.txtDatabase.Location = new System.Drawing.Point(140, 55);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(250, 23);
            this.txtDatabase.TabIndex = 6;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(16, 91);
            this.lblUser.Name = "lblUser";
            this.lblUser.TabIndex = 7;
            this.lblUser.Text = "Tài khoản:";
            // 
            // txtUser
            // 
            this.txtUser.Location = new System.Drawing.Point(140, 88);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(250, 23);
            this.txtUser.TabIndex = 8;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(16, 124);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 9;
            this.lblPassword.Text = "Mật khẩu:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(140, 121);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 23);
            this.txtPassword.TabIndex = 10;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // tabVms
            // 
            this.tabVms.Controls.Add(this.grpVmsDatabase);
            this.tabVms.Controls.Add(this.grpVmsServer);
            this.tabVms.BackColor = System.Drawing.Color.White;
            this.tabVms.Location = new System.Drawing.Point(4, 24);
            this.tabVms.Name = "tabVms";
            this.tabVms.Padding = new System.Windows.Forms.Padding(3);
            this.tabVms.Size = new System.Drawing.Size(532, 332);
            this.tabVms.TabIndex = 11;
            this.tabVms.Text = "VMS (xem video)";
            // 
            // grpVmsDatabase
            // 
            this.grpVmsDatabase.Controls.Add(this.lblVmsDbHost);
            this.grpVmsDatabase.Controls.Add(this.txtVmsDbHost);
            this.grpVmsDatabase.Controls.Add(this.numVmsDbPort);
            this.grpVmsDatabase.Controls.Add(this.lblVmsDbName);
            this.grpVmsDatabase.Controls.Add(this.txtVmsDbName);
            this.grpVmsDatabase.Controls.Add(this.lblVmsDbUser);
            this.grpVmsDatabase.Controls.Add(this.txtVmsDbUser);
            this.grpVmsDatabase.Controls.Add(this.lblVmsDbPassword);
            this.grpVmsDatabase.Controls.Add(this.txtVmsDbPassword);
            this.grpVmsDatabase.Location = new System.Drawing.Point(11, 8);
            this.grpVmsDatabase.Name = "grpVmsDatabase";
            this.grpVmsDatabase.Size = new System.Drawing.Size(610, 158);
            this.grpVmsDatabase.TabIndex = 12;
            this.grpVmsDatabase.TabStop = false;
            this.grpVmsDatabase.Text = "CSDL ghi hình VMS (PostgreSQL)";
            // 
            // lblVmsDbHost
            // 
            this.lblVmsDbHost.AutoSize = true;
            this.lblVmsDbHost.Location = new System.Drawing.Point(16, 25);
            this.lblVmsDbHost.Name = "lblVmsDbHost";
            this.lblVmsDbHost.TabIndex = 13;
            this.lblVmsDbHost.Text = "Máy chủ:";
            // 
            // txtVmsDbHost
            // 
            this.txtVmsDbHost.Location = new System.Drawing.Point(140, 22);
            this.txtVmsDbHost.Name = "txtVmsDbHost";
            this.txtVmsDbHost.Size = new System.Drawing.Size(250, 23);
            this.txtVmsDbHost.TabIndex = 14;
            // 
            // numVmsDbPort
            // 
            this.numVmsDbPort.Location = new System.Drawing.Point(526, 22);
            this.numVmsDbPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numVmsDbPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numVmsDbPort.Name = "numVmsDbPort";
            this.numVmsDbPort.Size = new System.Drawing.Size(70, 23);
            this.numVmsDbPort.TabIndex = 15;
            this.numVmsDbPort.Value = new decimal(new int[] {
            5432,
            0,
            0,
            0});
            // 
            // lblVmsDbName
            // 
            this.lblVmsDbName.AutoSize = true;
            this.lblVmsDbName.Location = new System.Drawing.Point(16, 58);
            this.lblVmsDbName.Name = "lblVmsDbName";
            this.lblVmsDbName.TabIndex = 16;
            this.lblVmsDbName.Text = "Tên CSDL:";
            // 
            // txtVmsDbName
            // 
            this.txtVmsDbName.Location = new System.Drawing.Point(140, 55);
            this.txtVmsDbName.Name = "txtVmsDbName";
            this.txtVmsDbName.Size = new System.Drawing.Size(250, 23);
            this.txtVmsDbName.TabIndex = 17;
            // 
            // lblVmsDbUser
            // 
            this.lblVmsDbUser.AutoSize = true;
            this.lblVmsDbUser.Location = new System.Drawing.Point(16, 91);
            this.lblVmsDbUser.Name = "lblVmsDbUser";
            this.lblVmsDbUser.TabIndex = 18;
            this.lblVmsDbUser.Text = "Tài khoản:";
            // 
            // txtVmsDbUser
            // 
            this.txtVmsDbUser.Location = new System.Drawing.Point(140, 88);
            this.txtVmsDbUser.Name = "txtVmsDbUser";
            this.txtVmsDbUser.Size = new System.Drawing.Size(250, 23);
            this.txtVmsDbUser.TabIndex = 19;
            // 
            // lblVmsDbPassword
            // 
            this.lblVmsDbPassword.AutoSize = true;
            this.lblVmsDbPassword.Location = new System.Drawing.Point(16, 124);
            this.lblVmsDbPassword.Name = "lblVmsDbPassword";
            this.lblVmsDbPassword.TabIndex = 20;
            this.lblVmsDbPassword.Text = "Mật khẩu:";
            // 
            // txtVmsDbPassword
            // 
            this.txtVmsDbPassword.Location = new System.Drawing.Point(140, 121);
            this.txtVmsDbPassword.Name = "txtVmsDbPassword";
            this.txtVmsDbPassword.Size = new System.Drawing.Size(250, 23);
            this.txtVmsDbPassword.TabIndex = 21;
            this.txtVmsDbPassword.UseSystemPasswordChar = true;
            // 
            // grpVmsServer
            // 
            this.grpVmsServer.Controls.Add(this.lblVmsHost);
            this.grpVmsServer.Controls.Add(this.txtVmsHost);
            this.grpVmsServer.Controls.Add(this.lblVmsPorts);
            this.grpVmsServer.Controls.Add(this.numVmsApiPort);
            this.grpVmsServer.Controls.Add(this.numVmsRecordPort);
            this.grpVmsServer.Controls.Add(this.lblVmsUser);
            this.grpVmsServer.Controls.Add(this.txtVmsUser);
            this.grpVmsServer.Controls.Add(this.lblVmsPassword);
            this.grpVmsServer.Controls.Add(this.txtVmsPassword);
            this.grpVmsServer.Controls.Add(this.lblVmsSeconds);
            this.grpVmsServer.Controls.Add(this.numVmsSecondsBefore);
            this.grpVmsServer.Controls.Add(this.numVmsSecondsAfter);
            this.grpVmsServer.Location = new System.Drawing.Point(11, 172);
            this.grpVmsServer.Name = "grpVmsServer";
            this.grpVmsServer.Size = new System.Drawing.Size(610, 190);
            this.grpVmsServer.TabIndex = 22;
            this.grpVmsServer.TabStop = false;
            this.grpVmsServer.Text = "Máy ghi hình VMS";
            // 
            // lblVmsHost
            // 
            this.lblVmsHost.AutoSize = true;
            this.lblVmsHost.Location = new System.Drawing.Point(16, 25);
            this.lblVmsHost.Name = "lblVmsHost";
            this.lblVmsHost.TabIndex = 23;
            this.lblVmsHost.Text = "Địa chỉ mặc định:";
            // 
            // txtVmsHost
            // 
            this.txtVmsHost.Location = new System.Drawing.Point(140, 22);
            this.txtVmsHost.Name = "txtVmsHost";
            this.txtVmsHost.Size = new System.Drawing.Size(250, 23);
            this.txtVmsHost.TabIndex = 24;
            // 
            // lblVmsPorts
            // 
            this.lblVmsPorts.AutoSize = true;
            this.lblVmsPorts.Location = new System.Drawing.Point(16, 58);
            this.lblVmsPorts.Name = "lblVmsPorts";
            this.lblVmsPorts.TabIndex = 25;
            this.lblVmsPorts.Text = "Cổng API, cổng file:";
            // 
            // numVmsApiPort
            // 
            this.numVmsApiPort.Location = new System.Drawing.Point(140, 55);
            this.numVmsApiPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numVmsApiPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numVmsApiPort.Name = "numVmsApiPort";
            this.numVmsApiPort.Size = new System.Drawing.Size(70, 23);
            this.numVmsApiPort.TabIndex = 26;
            this.numVmsApiPort.Value = new decimal(new int[] {
            10243,
            0,
            0,
            0});
            // 
            // numVmsRecordPort
            // 
            this.numVmsRecordPort.Location = new System.Drawing.Point(220, 55);
            this.numVmsRecordPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numVmsRecordPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numVmsRecordPort.Name = "numVmsRecordPort";
            this.numVmsRecordPort.Size = new System.Drawing.Size(70, 23);
            this.numVmsRecordPort.TabIndex = 27;
            this.numVmsRecordPort.Value = new decimal(new int[] {
            10248,
            0,
            0,
            0});
            // 
            // lblVmsUser
            // 
            this.lblVmsUser.AutoSize = true;
            this.lblVmsUser.Location = new System.Drawing.Point(16, 91);
            this.lblVmsUser.Name = "lblVmsUser";
            this.lblVmsUser.TabIndex = 28;
            this.lblVmsUser.Text = "Tài khoản:";
            // 
            // txtVmsUser
            // 
            this.txtVmsUser.Location = new System.Drawing.Point(140, 88);
            this.txtVmsUser.Name = "txtVmsUser";
            this.txtVmsUser.Size = new System.Drawing.Size(250, 23);
            this.txtVmsUser.TabIndex = 29;
            // 
            // lblVmsPassword
            // 
            this.lblVmsPassword.AutoSize = true;
            this.lblVmsPassword.Location = new System.Drawing.Point(16, 124);
            this.lblVmsPassword.Name = "lblVmsPassword";
            this.lblVmsPassword.TabIndex = 30;
            this.lblVmsPassword.Text = "Mật khẩu:";
            // 
            // txtVmsPassword
            // 
            this.txtVmsPassword.Location = new System.Drawing.Point(140, 121);
            this.txtVmsPassword.Name = "txtVmsPassword";
            this.txtVmsPassword.Size = new System.Drawing.Size(250, 23);
            this.txtVmsPassword.TabIndex = 31;
            this.txtVmsPassword.UseSystemPasswordChar = true;
            // 
            // lblVmsSeconds
            // 
            this.lblVmsSeconds.AutoSize = true;
            this.lblVmsSeconds.Location = new System.Drawing.Point(16, 157);
            this.lblVmsSeconds.Name = "lblVmsSeconds";
            this.lblVmsSeconds.TabIndex = 32;
            this.lblVmsSeconds.Text = "Phát trước, sau (giây):";
            // 
            // numVmsSecondsBefore
            // 
            this.numVmsSecondsBefore.Location = new System.Drawing.Point(140, 154);
            this.numVmsSecondsBefore.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numVmsSecondsBefore.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numVmsSecondsBefore.Name = "numVmsSecondsBefore";
            this.numVmsSecondsBefore.Size = new System.Drawing.Size(70, 23);
            this.numVmsSecondsBefore.TabIndex = 33;
            this.numVmsSecondsBefore.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // numVmsSecondsAfter
            // 
            this.numVmsSecondsAfter.Location = new System.Drawing.Point(220, 154);
            this.numVmsSecondsAfter.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numVmsSecondsAfter.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numVmsSecondsAfter.Name = "numVmsSecondsAfter";
            this.numVmsSecondsAfter.Size = new System.Drawing.Size(70, 23);
            this.numVmsSecondsAfter.TabIndex = 34;
            this.numVmsSecondsAfter.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // tabServers
            // 
            this.tabLuuTruAnh.Controls.Add(this.grpImage);
            this.tabLuuTruAnh.BackColor = System.Drawing.Color.White;
            this.tabLuuTruAnh.Location = new System.Drawing.Point(4, 24);
            this.tabLuuTruAnh.Name = "tabLuuTruAnh";
            this.tabLuuTruAnh.Padding = new System.Windows.Forms.Padding(3);
            this.tabLuuTruAnh.Size = new System.Drawing.Size(532, 332);
            this.tabLuuTruAnh.TabIndex = 32;
            this.tabLuuTruAnh.Text = "Lưu trữ ảnh";
            this.tabElastic.Controls.Add(this.grpElastic);
            this.tabElastic.BackColor = System.Drawing.Color.White;
            this.tabElastic.Location = new System.Drawing.Point(4, 24);
            this.tabElastic.Name = "tabElastic";
            this.tabElastic.Padding = new System.Windows.Forms.Padding(3);
            this.tabElastic.Size = new System.Drawing.Size(532, 332);
            this.tabElastic.TabIndex = 33;
            this.tabElastic.Text = "ElasticSearch";
            // 
            // grpElastic
            // 
            this.grpElastic.Controls.Add(this.lblElasticUri);
            this.grpElastic.Controls.Add(this.txtElasticUri);
            this.grpElastic.Controls.Add(this.lblElasticUser);
            this.grpElastic.Controls.Add(this.txtElasticUser);
            this.grpElastic.Controls.Add(this.lblElasticPassword);
            this.grpElastic.Controls.Add(this.txtElasticPassword);
            this.grpElastic.Controls.Add(this.lblElasticFingerprint);
            this.grpElastic.Controls.Add(this.txtElasticFingerprint);
            this.grpElastic.Location = new System.Drawing.Point(11, 8);
            this.grpElastic.Name = "grpElastic";
            this.grpElastic.Size = new System.Drawing.Size(610, 158);
            this.grpElastic.TabIndex = 33;
            this.grpElastic.TabStop = false;
            this.grpElastic.Text = "ElasticSearch";
            // 
            // lblElasticUri
            // 
            this.lblElasticUri.AutoSize = true;
            this.lblElasticUri.Location = new System.Drawing.Point(16, 25);
            this.lblElasticUri.Name = "lblElasticUri";
            this.lblElasticUri.TabIndex = 34;
            this.lblElasticUri.Text = "Địa chỉ (http://máy:cổng):";
            // 
            // txtElasticUri
            // 
            this.txtElasticUri.Location = new System.Drawing.Point(180, 22);
            this.txtElasticUri.Name = "txtElasticUri";
            this.txtElasticUri.Size = new System.Drawing.Size(416, 23);
            this.txtElasticUri.TabIndex = 35;
            // 
            // lblElasticUser
            // 
            this.lblElasticUser.AutoSize = true;
            this.lblElasticUser.Location = new System.Drawing.Point(16, 58);
            this.lblElasticUser.Name = "lblElasticUser";
            this.lblElasticUser.TabIndex = 36;
            this.lblElasticUser.Text = "Tài khoản:";
            // 
            // txtElasticUser
            // 
            this.txtElasticUser.Location = new System.Drawing.Point(180, 55);
            this.txtElasticUser.Name = "txtElasticUser";
            this.txtElasticUser.Size = new System.Drawing.Size(416, 23);
            this.txtElasticUser.TabIndex = 37;
            // 
            // lblElasticPassword
            // 
            this.lblElasticPassword.AutoSize = true;
            this.lblElasticPassword.Location = new System.Drawing.Point(16, 91);
            this.lblElasticPassword.Name = "lblElasticPassword";
            this.lblElasticPassword.TabIndex = 38;
            this.lblElasticPassword.Text = "Mật khẩu:";
            // 
            // txtElasticPassword
            // 
            this.txtElasticPassword.Location = new System.Drawing.Point(180, 88);
            this.txtElasticPassword.Name = "txtElasticPassword";
            this.txtElasticPassword.Size = new System.Drawing.Size(416, 23);
            this.txtElasticPassword.TabIndex = 39;
            this.txtElasticPassword.UseSystemPasswordChar = true;
            // 
            // lblElasticFingerprint
            // 
            this.lblElasticFingerprint.AutoSize = true;
            this.lblElasticFingerprint.Location = new System.Drawing.Point(16, 124);
            this.lblElasticFingerprint.Name = "lblElasticFingerprint";
            this.lblElasticFingerprint.TabIndex = 40;
            this.lblElasticFingerprint.Text = "Vân tay chứng chỉ (https):";
            // 
            // txtElasticFingerprint
            // 
            this.txtElasticFingerprint.Location = new System.Drawing.Point(180, 121);
            this.txtElasticFingerprint.Name = "txtElasticFingerprint";
            this.txtElasticFingerprint.Size = new System.Drawing.Size(416, 23);
            this.txtElasticFingerprint.TabIndex = 41;
            // 
            // grpImage
            // 
            this.grpImage.Controls.Add(this.lblImageHost);
            this.grpImage.Controls.Add(this.txtImageHost);
            this.grpImage.Controls.Add(this.numImagePort);
            this.grpImage.Location = new System.Drawing.Point(11, 8);
            this.grpImage.Name = "grpImage";
            this.grpImage.Size = new System.Drawing.Size(610, 58);
            this.grpImage.TabIndex = 42;
            this.grpImage.TabStop = false;
            this.grpImage.Text = "Máy chủ ảnh";
            // 
            // lblImageHost
            // 
            this.lblImageHost.AutoSize = true;
            this.lblImageHost.Location = new System.Drawing.Point(16, 25);
            this.lblImageHost.Name = "lblImageHost";
            this.lblImageHost.TabIndex = 43;
            this.lblImageHost.Text = "Địa chỉ:";
            // 
            // txtImageHost
            // 
            this.txtImageHost.Location = new System.Drawing.Point(180, 22);
            this.txtImageHost.Name = "txtImageHost";
            this.txtImageHost.Size = new System.Drawing.Size(210, 23);
            this.txtImageHost.TabIndex = 44;
            // 
            // numImagePort
            // 
            this.numImagePort.Location = new System.Drawing.Point(526, 22);
            this.numImagePort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numImagePort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numImagePort.Name = "numImagePort";
            this.numImagePort.Size = new System.Drawing.Size(70, 23);
            this.numImagePort.TabIndex = 45;
            this.numImagePort.Value = new decimal(new int[] {
            85,
            0,
            0,
            0});
            // 
            // tabMqtt
            // 
            this.tabMqtt.BackColor = System.Drawing.Color.White;
            this.tabMqtt.Location = new System.Drawing.Point(4, 24);
            this.tabMqtt.Name = "tabMqtt";
            this.tabMqtt.Padding = new System.Windows.Forms.Padding(3);
            this.tabMqtt.Size = new System.Drawing.Size(532, 332);
            this.tabMqtt.Text = "MQTT";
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
            // lblKetQua
            // 
            this.lblKetQua.AutoEllipsis = true;
            this.lblKetQua.Location = new System.Drawing.Point(16, 446);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(634, 44);
            this.lblKetQua.TabIndex = 46;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 492);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(664, 48);
            this.pnlFooter.TabIndex = 47;
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(140, 157);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(160, 25);
            this.btnTest.TabIndex = 48;
            this.btnTest.Text = "Kiểm tra kết nối";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(466, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 27);
            this.btnSave.TabIndex = 49;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(560, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 50;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // frmCauHinhPostgreSQL
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(664, 540);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhPostgreSQL";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cấu hình cơ sở dữ liệu";
            this.Load += new System.EventHandler(this.frmCauHinhPostgreSQL_Load);
            this.tabs.ResumeLayout(false);
            this.tabDatabase.ResumeLayout(false);
            this.tabDatabase.PerformLayout();
            this.tabVms.ResumeLayout(false);
            this.tabVms.PerformLayout();
            this.grpVmsDatabase.ResumeLayout(false);
            this.grpVmsDatabase.PerformLayout();
            this.grpVmsServer.ResumeLayout(false);
            this.grpVmsServer.PerformLayout();
            this.tabLuuTruAnh.ResumeLayout(false);
            this.tabLuuTruAnh.PerformLayout();
            this.tabElastic.ResumeLayout(false);
            this.tabElastic.PerformLayout();
            this.grpElastic.ResumeLayout(false);
            this.grpElastic.PerformLayout();
            this.grpImage.ResumeLayout(false);
            this.grpImage.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsDbPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsApiPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsRecordPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsSecondsBefore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVmsSecondsAfter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImagePort)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabDatabase;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TabPage tabVms;
        private System.Windows.Forms.GroupBox grpVmsDatabase;
        private System.Windows.Forms.Label lblVmsDbHost;
        private System.Windows.Forms.TextBox txtVmsDbHost;
        private System.Windows.Forms.NumericUpDown numVmsDbPort;
        private System.Windows.Forms.Label lblVmsDbName;
        private System.Windows.Forms.TextBox txtVmsDbName;
        private System.Windows.Forms.Label lblVmsDbUser;
        private System.Windows.Forms.TextBox txtVmsDbUser;
        private System.Windows.Forms.Label lblVmsDbPassword;
        private System.Windows.Forms.TextBox txtVmsDbPassword;
        private System.Windows.Forms.GroupBox grpVmsServer;
        private System.Windows.Forms.Label lblVmsHost;
        private System.Windows.Forms.TextBox txtVmsHost;
        private System.Windows.Forms.Label lblVmsPorts;
        private System.Windows.Forms.NumericUpDown numVmsApiPort;
        private System.Windows.Forms.NumericUpDown numVmsRecordPort;
        private System.Windows.Forms.Label lblVmsUser;
        private System.Windows.Forms.TextBox txtVmsUser;
        private System.Windows.Forms.Label lblVmsPassword;
        private System.Windows.Forms.TextBox txtVmsPassword;
        private System.Windows.Forms.Label lblVmsSeconds;
        private System.Windows.Forms.NumericUpDown numVmsSecondsBefore;
        private System.Windows.Forms.NumericUpDown numVmsSecondsAfter;
        private System.Windows.Forms.TabPage tabLuuTruAnh;
        private System.Windows.Forms.TabPage tabElastic;
        private System.Windows.Forms.GroupBox grpElastic;
        private System.Windows.Forms.Label lblElasticUri;
        private System.Windows.Forms.TextBox txtElasticUri;
        private System.Windows.Forms.Label lblElasticUser;
        private System.Windows.Forms.TextBox txtElasticUser;
        private System.Windows.Forms.Label lblElasticPassword;
        private System.Windows.Forms.TextBox txtElasticPassword;
        private System.Windows.Forms.Label lblElasticFingerprint;
        private System.Windows.Forms.TextBox txtElasticFingerprint;
        private System.Windows.Forms.GroupBox grpImage;
        private System.Windows.Forms.Label lblImageHost;
        private System.Windows.Forms.TextBox txtImageHost;
        private System.Windows.Forms.NumericUpDown numImagePort;
        private System.Windows.Forms.TabPage tabMqtt;
        private System.Windows.Forms.Label lblMqttHost;
        private System.Windows.Forms.TextBox txtMqttHost;
        private System.Windows.Forms.NumericUpDown numMqttPort;
        private System.Windows.Forms.Label lblMqttUser;
        private System.Windows.Forms.TextBox txtMqttUser;
        private System.Windows.Forms.Label lblMqttPassword;
        private System.Windows.Forms.TextBox txtMqttPassword;
        private System.Windows.Forms.CheckBox chkMqttTls;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpDatabase;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblImagePort;
        private System.Windows.Forms.Button btnTestLuuTruAnh;
        private System.Windows.Forms.Button btnTestElastic;
        private System.Windows.Forms.Label lblVmsDbPort;
        private System.Windows.Forms.Button btnTestVms;
        private System.Windows.Forms.GroupBox grpMqtt;
        private System.Windows.Forms.Label lblMqttPort;
        private System.Windows.Forms.Button btnTestMqtt;
    }
}
