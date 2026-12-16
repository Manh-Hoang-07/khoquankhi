namespace STM_AnNinh.Forms.Setup.General
{
    partial class frmBackup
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
            this.tabMain = new System.Windows.Forms.TabControl();
            this.grpPgTools = new System.Windows.Forms.GroupBox();
            this.lblPgTools = new System.Windows.Forms.Label();
            this.txtPgTools = new System.Windows.Forms.TextBox();
            this.btnBrowsePgTools = new System.Windows.Forms.Button();
            this.lblPgToolsHint = new System.Windows.Forms.Label();
            this.grpPgTools.SuspendLayout();
            this.tabBackups = new System.Windows.Forms.TabPage();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.lblLastCaption = new System.Windows.Forms.Label();
            this.lblLast = new System.Windows.Forms.Label();
            this.lblNextCaption = new System.Windows.Forms.Label();
            this.lblNext = new System.Windows.Forms.Label();
            this.btnBackupNow = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvBackups = new System.Windows.Forms.DataGridView();
            this.grpRestore = new System.Windows.Forms.GroupBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnRestoreSelected = new System.Windows.Forms.Button();
            this.btnRestoreFile = new System.Windows.Forms.Button();
            this.tabSettings = new System.Windows.Forms.TabPage();
            this.grpSchedule = new System.Windows.Forms.GroupBox();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.lblEnabledHint = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.grpStorage = new System.Windows.Forms.GroupBox();
            this.lblFolder = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowseFolder = new System.Windows.Forms.Button();
            this.lblCopyFolder = new System.Windows.Forms.Label();
            this.txtCopyFolder = new System.Windows.Forms.TextBox();
            this.btnBrowseCopyFolder = new System.Windows.Forms.Button();
            this.lblCopyHint = new System.Windows.Forms.Label();
            this.grpKeep = new System.Windows.Forms.GroupBox();
            this.lblKeepDaily = new System.Windows.Forms.Label();
            this.numKeepDaily = new System.Windows.Forms.NumericUpDown();
            this.lblKeepMonthly = new System.Windows.Forms.Label();
            this.numKeepMonthly = new System.Windows.Forms.NumericUpDown();
            this.lblKeyHint = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKind = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMain.SuspendLayout();
            this.tabBackups.SuspendLayout();
            this.grpStatus.SuspendLayout();
            this.grpList.SuspendLayout();
            this.grpRestore.SuspendLayout();
            this.tabSettings.SuspendLayout();
            this.grpSchedule.SuspendLayout();
            this.grpStorage.SuspendLayout();
            this.grpKeep.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepDaily)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepMonthly)).BeginInit();
            this.SuspendLayout();
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabBackups);
            this.tabMain.Controls.Add(this.tabSettings);
            this.tabMain.Location = new System.Drawing.Point(12, 12);
            this.tabMain.Name = "tabMain";
            this.tabMain.Size = new System.Drawing.Size(640, 550);
            this.tabMain.SelectedIndex = 0;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            //
            // tabBackups
            //
            this.tabBackups.Controls.Add(this.grpStatus);
            this.tabBackups.Controls.Add(this.grpList);
            this.tabBackups.Controls.Add(this.grpRestore);
            this.tabBackups.Location = new System.Drawing.Point(4, 24);
            this.tabBackups.Name = "tabBackups";
            this.tabBackups.Size = new System.Drawing.Size(632, 430);
            this.tabBackups.Text = "Sao lưu";
            this.tabBackups.BackColor = System.Drawing.Color.White;
            this.tabBackups.Padding = new System.Windows.Forms.Padding(8);
            //
            // grpStatus
            //
            this.grpStatus.Controls.Add(this.lblLastCaption);
            this.grpStatus.Controls.Add(this.lblLast);
            this.grpStatus.Controls.Add(this.lblNextCaption);
            this.grpStatus.Controls.Add(this.lblNext);
            this.grpStatus.Controls.Add(this.btnBackupNow);
            this.grpStatus.Controls.Add(this.btnOpenFolder);
            this.grpStatus.Location = new System.Drawing.Point(11, 8);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(610, 114);
            this.grpStatus.Text = "Tình trạng";
            this.grpStatus.TabStop = false;
            //
            // lblLastCaption
            //
            this.lblLastCaption.Location = new System.Drawing.Point(16, 24);
            this.lblLastCaption.Name = "lblLastCaption";
            this.lblLastCaption.Size = new System.Drawing.Size(90, 15);
            this.lblLastCaption.Text = "Lần gần nhất:";
            this.lblLastCaption.AutoSize = true;
            //
            // lblLast
            //
            this.lblLast.Location = new System.Drawing.Point(140, 24);
            this.lblLast.Name = "lblLast";
            this.lblLast.Size = new System.Drawing.Size(456, 18);
            this.lblLast.AutoEllipsis = true;
            //
            // lblNextCaption
            //
            this.lblNextCaption.Location = new System.Drawing.Point(16, 49);
            this.lblNextCaption.Name = "lblNextCaption";
            this.lblNextCaption.Size = new System.Drawing.Size(90, 15);
            this.lblNextCaption.Text = "Lần tiếp theo:";
            this.lblNextCaption.AutoSize = true;
            //
            // lblNext
            //
            this.lblNext.Location = new System.Drawing.Point(140, 49);
            this.lblNext.Name = "lblNext";
            this.lblNext.Size = new System.Drawing.Size(456, 18);
            this.lblNext.AutoEllipsis = true;
            //
            // btnBackupNow
            //
            this.btnBackupNow.Location = new System.Drawing.Point(140, 76);
            this.btnBackupNow.Name = "btnBackupNow";
            this.btnBackupNow.Size = new System.Drawing.Size(160, 25);
            this.btnBackupNow.Text = "Sao lưu ngay";
            this.btnBackupNow.UseVisualStyleBackColor = true;
            this.btnBackupNow.Click += new System.EventHandler(this.btnBackupNow_Click);
            //
            // btnOpenFolder
            //
            this.btnOpenFolder.Location = new System.Drawing.Point(306, 76);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(160, 25);
            this.btnOpenFolder.Text = "Mở thư mục";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            //
            // grpList
            //
            this.grpList.Controls.Add(this.dgvBackups);
            this.grpList.Location = new System.Drawing.Point(11, 128);
            this.grpList.Name = "grpList";
            this.grpList.Size = new System.Drawing.Size(610, 282);
            this.grpList.Text = "Các bản sao lưu";
            this.grpList.TabStop = false;
            //
            // dgvBackups
            //
            this.dgvBackups.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colKind,
            this.colSize,
            this.colFile});
            this.dgvBackups.Location = new System.Drawing.Point(16, 24);
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.Size = new System.Drawing.Size(580, 246);
            this.dgvBackups.AllowUserToAddRows = false;
            this.dgvBackups.AllowUserToDeleteRows = false;
            this.dgvBackups.AllowUserToResizeRows = false;
            this.dgvBackups.BackgroundColor = System.Drawing.Color.White;
            this.dgvBackups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBackups.MultiSelect = false;
            this.dgvBackups.ReadOnly = true;
            this.dgvBackups.RowHeadersVisible = false;
            this.dgvBackups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            //
            // grpRestore
            //
            this.grpRestore.Controls.Add(this.lblPassword);
            this.grpRestore.Controls.Add(this.txtPassword);
            this.grpRestore.Controls.Add(this.btnRestoreSelected);
            this.grpRestore.Controls.Add(this.btnRestoreFile);
            this.grpRestore.Location = new System.Drawing.Point(11, 416);
            this.grpRestore.Name = "grpRestore";
            this.grpRestore.Size = new System.Drawing.Size(610, 98);
            this.grpRestore.Text = "Phục hồi";
            this.grpRestore.TabStop = false;
            //
            // lblPassword
            //
            this.lblPassword.Location = new System.Drawing.Point(16, 28);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(90, 15);
            this.lblPassword.Text = "Mật khẩu của bạn:";
            this.lblPassword.AutoSize = true;
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(140, 24);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 25);
            this.txtPassword.AutoSize = false;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // btnRestoreSelected
            //
            this.btnRestoreSelected.Location = new System.Drawing.Point(140, 59);
            this.btnRestoreSelected.Name = "btnRestoreSelected";
            this.btnRestoreSelected.Size = new System.Drawing.Size(180, 25);
            this.btnRestoreSelected.Text = "Phục hồi bản đã chọn";
            this.btnRestoreSelected.UseVisualStyleBackColor = true;
            this.btnRestoreSelected.Click += new System.EventHandler(this.btnRestoreSelected_Click);
            //
            // btnRestoreFile
            //
            this.btnRestoreFile.Location = new System.Drawing.Point(326, 59);
            this.btnRestoreFile.Name = "btnRestoreFile";
            this.btnRestoreFile.Size = new System.Drawing.Size(160, 25);
            this.btnRestoreFile.Text = "Phục hồi từ file...";
            this.btnRestoreFile.UseVisualStyleBackColor = true;
            this.btnRestoreFile.Click += new System.EventHandler(this.btnRestoreFile_Click);
            //
            // tabSettings
            //
            this.tabSettings.Controls.Add(this.grpSchedule);
            this.tabSettings.Controls.Add(this.grpStorage);
            this.tabSettings.Controls.Add(this.grpKeep);
            this.tabSettings.Controls.Add(this.grpPgTools);
            this.tabSettings.Controls.Add(this.lblKeyHint);
            this.tabSettings.Location = new System.Drawing.Point(4, 24);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Size = new System.Drawing.Size(632, 430);
            this.tabSettings.Text = "Cài đặt";
            this.tabSettings.BackColor = System.Drawing.Color.White;
            this.tabSettings.Padding = new System.Windows.Forms.Padding(8);
            //
            // grpSchedule
            //
            this.grpSchedule.Controls.Add(this.chkEnabled);
            this.grpSchedule.Controls.Add(this.lblEnabledHint);
            this.grpSchedule.Controls.Add(this.lblTime);
            this.grpSchedule.Controls.Add(this.dtpTime);
            this.grpSchedule.Location = new System.Drawing.Point(11, 8);
            this.grpSchedule.Name = "grpSchedule";
            this.grpSchedule.Size = new System.Drawing.Size(610, 114);
            this.grpSchedule.Text = "Lịch sao lưu";
            this.grpSchedule.TabStop = false;
            //
            // chkEnabled
            //
            this.chkEnabled.Location = new System.Drawing.Point(140, 23);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.Size = new System.Drawing.Size(230, 19);
            this.chkEnabled.Text = "Máy này tự động sao lưu hằng ngày";
            this.chkEnabled.AutoSize = true;
            this.chkEnabled.UseVisualStyleBackColor = true;
            //
            // lblEnabledHint
            //
            this.lblEnabledHint.Location = new System.Drawing.Point(140, 48);
            this.lblEnabledHint.Name = "lblEnabledHint";
            this.lblEnabledHint.Size = new System.Drawing.Size(90, 15);
            this.lblEnabledHint.Text = "Chỉ bật trên một máy. Lỡ giờ hẹn thì chạy bù khi mở lại phần mềm.";
            this.lblEnabledHint.AutoSize = true;
            this.lblEnabledHint.ForeColor = System.Drawing.Color.DimGray;
            //
            // lblTime
            //
            this.lblTime.Location = new System.Drawing.Point(16, 79);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(90, 15);
            this.lblTime.Text = "Giờ sao lưu:";
            this.lblTime.AutoSize = true;
            //
            // dtpTime
            //
            this.dtpTime.Location = new System.Drawing.Point(140, 75);
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.Size = new System.Drawing.Size(80, 24);
            this.dtpTime.CustomFormat = "HH:mm";
            this.dtpTime.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTime.ShowUpDown = true;
            //
            // grpStorage
            //
            this.grpStorage.Controls.Add(this.lblFolder);
            this.grpStorage.Controls.Add(this.txtFolder);
            this.grpStorage.Controls.Add(this.btnBrowseFolder);
            this.grpStorage.Controls.Add(this.lblCopyFolder);
            this.grpStorage.Controls.Add(this.txtCopyFolder);
            this.grpStorage.Controls.Add(this.btnBrowseCopyFolder);
            this.grpStorage.Controls.Add(this.lblCopyHint);
            this.grpStorage.Location = new System.Drawing.Point(11, 128);
            this.grpStorage.Name = "grpStorage";
            this.grpStorage.Size = new System.Drawing.Size(610, 116);
            this.grpStorage.Text = "Nơi lưu";
            this.grpStorage.TabStop = false;
            //
            // lblFolder
            //
            this.lblFolder.Location = new System.Drawing.Point(16, 27);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(90, 15);
            this.lblFolder.Text = "Thư mục lưu:";
            this.lblFolder.AutoSize = true;
            //
            // txtFolder
            //
            this.txtFolder.Location = new System.Drawing.Point(140, 24);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(370, 25);
            this.txtFolder.AutoSize = false;
            this.txtFolder.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            //
            // btnBrowseFolder
            //
            this.btnBrowseFolder.Location = new System.Drawing.Point(516, 24);
            this.btnBrowseFolder.Name = "btnBrowseFolder";
            this.btnBrowseFolder.Size = new System.Drawing.Size(80, 25);
            this.btnBrowseFolder.Text = "Chọn...";
            this.btnBrowseFolder.UseVisualStyleBackColor = true;
            this.btnBrowseFolder.Click += new System.EventHandler(this.btnBrowseFolder_Click);
            //
            // lblCopyFolder
            //
            this.lblCopyFolder.Location = new System.Drawing.Point(16, 60);
            this.lblCopyFolder.Name = "lblCopyFolder";
            this.lblCopyFolder.Size = new System.Drawing.Size(90, 15);
            this.lblCopyFolder.Text = "Chép thêm sang:";
            this.lblCopyFolder.AutoSize = true;
            //
            // txtCopyFolder
            //
            this.txtCopyFolder.Location = new System.Drawing.Point(140, 57);
            this.txtCopyFolder.Name = "txtCopyFolder";
            this.txtCopyFolder.Size = new System.Drawing.Size(370, 25);
            this.txtCopyFolder.AutoSize = false;
            this.txtCopyFolder.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            //
            // btnBrowseCopyFolder
            //
            this.btnBrowseCopyFolder.Location = new System.Drawing.Point(516, 57);
            this.btnBrowseCopyFolder.Name = "btnBrowseCopyFolder";
            this.btnBrowseCopyFolder.Size = new System.Drawing.Size(80, 25);
            this.btnBrowseCopyFolder.Text = "Chọn...";
            this.btnBrowseCopyFolder.UseVisualStyleBackColor = true;
            this.btnBrowseCopyFolder.Click += new System.EventHandler(this.btnBrowseCopyFolder_Click);
            //
            // lblCopyHint
            //
            this.lblCopyHint.Location = new System.Drawing.Point(140, 88);
            this.lblCopyHint.Name = "lblCopyHint";
            this.lblCopyHint.Size = new System.Drawing.Size(90, 15);
            this.lblCopyHint.Text = "Nên là ổ khác hoặc NAS. Để trống thì không chép.";
            this.lblCopyHint.AutoSize = true;
            this.lblCopyHint.ForeColor = System.Drawing.Color.DimGray;
            //
            // grpKeep
            //
            this.grpKeep.Controls.Add(this.lblKeepDaily);
            this.grpKeep.Controls.Add(this.numKeepDaily);
            this.grpKeep.Controls.Add(this.lblKeepMonthly);
            this.grpKeep.Controls.Add(this.numKeepMonthly);
            this.grpKeep.Location = new System.Drawing.Point(11, 250);
            this.grpKeep.Name = "grpKeep";
            this.grpKeep.Size = new System.Drawing.Size(610, 94);
            this.grpKeep.Text = "Giữ bản sao lưu tự động";
            this.grpKeep.TabStop = false;
            //
            // lblKeepDaily
            //
            this.lblKeepDaily.Location = new System.Drawing.Point(16, 27);
            this.lblKeepDaily.Name = "lblKeepDaily";
            this.lblKeepDaily.Size = new System.Drawing.Size(90, 15);
            this.lblKeepDaily.Text = "Bản hằng ngày:";
            this.lblKeepDaily.AutoSize = true;
            //
            // numKeepDaily
            //
            this.numKeepDaily.Location = new System.Drawing.Point(140, 24);
            this.numKeepDaily.Name = "numKeepDaily";
            this.numKeepDaily.Size = new System.Drawing.Size(80, 24);
            this.numKeepDaily.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numKeepDaily.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numKeepDaily.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKeepDaily.Value = new decimal(new int[] { 14, 0, 0, 0 });
            //
            // lblKeepMonthly
            //
            this.lblKeepMonthly.Location = new System.Drawing.Point(16, 60);
            this.lblKeepMonthly.Name = "lblKeepMonthly";
            this.lblKeepMonthly.Size = new System.Drawing.Size(90, 15);
            this.lblKeepMonthly.Text = "Bản đầu tháng:";
            this.lblKeepMonthly.AutoSize = true;
            //
            // numKeepMonthly
            //
            this.numKeepMonthly.Location = new System.Drawing.Point(140, 57);
            this.numKeepMonthly.Name = "numKeepMonthly";
            this.numKeepMonthly.Size = new System.Drawing.Size(80, 24);
            this.numKeepMonthly.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numKeepMonthly.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.numKeepMonthly.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numKeepMonthly.Value = new decimal(new int[] { 12, 0, 0, 0 });
            //
            // grpPgTools
            //
            this.grpPgTools.Controls.Add(this.lblPgTools);
            this.grpPgTools.Controls.Add(this.txtPgTools);
            this.grpPgTools.Controls.Add(this.btnBrowsePgTools);
            this.grpPgTools.Controls.Add(this.lblPgToolsHint);
            this.grpPgTools.Location = new System.Drawing.Point(11, 350);
            this.grpPgTools.Size = new System.Drawing.Size(610, 86);
            this.grpPgTools.Name = "grpPgTools";
            this.grpPgTools.TabStop = false;
            this.grpPgTools.Text = "Công cụ PostgreSQL";
            //
            // lblPgTools
            //
            this.lblPgTools.Location = new System.Drawing.Point(16, 27);
            this.lblPgTools.Size = new System.Drawing.Size(90, 15);
            this.lblPgTools.AutoSize = true;
            this.lblPgTools.Name = "lblPgTools";
            this.lblPgTools.Text = "Thư mục công cụ:";
            //
            // txtPgTools
            //
            this.txtPgTools.AutoSize = false;
            this.txtPgTools.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPgTools.Location = new System.Drawing.Point(140, 24);
            this.txtPgTools.Size = new System.Drawing.Size(370, 25);
            this.txtPgTools.Name = "txtPgTools";
            //
            // btnBrowsePgTools
            //
            this.btnBrowsePgTools.Location = new System.Drawing.Point(516, 24);
            this.btnBrowsePgTools.Size = new System.Drawing.Size(80, 25);
            this.btnBrowsePgTools.Name = "btnBrowsePgTools";
            this.btnBrowsePgTools.Text = "Chọn...";
            this.btnBrowsePgTools.UseVisualStyleBackColor = true;
            this.btnBrowsePgTools.Click += new System.EventHandler(this.btnBrowsePgTools_Click);
            //
            // lblPgToolsHint
            //
            this.lblPgToolsHint.Location = new System.Drawing.Point(140, 55);
            this.lblPgToolsHint.Size = new System.Drawing.Size(90, 15);
            this.lblPgToolsHint.AutoSize = true;
            this.lblPgToolsHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblPgToolsHint.Name = "lblPgToolsHint";
            this.lblPgToolsHint.Text = "Để trống: dùng bản PostgreSQL mới nhất cài trên máy này.";
            //
            // lblKeyHint
            //
            this.lblKeyHint.Location = new System.Drawing.Point(11, 446);
            this.lblKeyHint.Name = "lblKeyHint";
            this.lblKeyHint.Size = new System.Drawing.Size(610, 50);
            this.lblKeyHint.Text = "Bản sao lưu không chứa key mã hóa. Hãy cất riêng file key\\master.key trong thư mục phần mềm, nếu không khi phục hồi trên máy khác sẽ không đọc được mật khẩu camera, SMTP, Zalo. Ảnh và video cảnh báo cũng không nằm trong bản sao lưu.";
            this.lblKeyHint.ForeColor = System.Drawing.Color.DimGray;
            //
            // panelFooter
            //
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Controls.Add(this.progressBar);
            this.panelFooter.Controls.Add(this.lblStatus);
            this.panelFooter.Location = new System.Drawing.Point(0, 574);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(664, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            //
            // lineFooter
            //
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(664, 1);
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(466, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 27);
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnClose
            //
            this.btnClose.Location = new System.Drawing.Point(560, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 27);
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            //
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(16, 8);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(430, 12);
            this.progressBar.MarqueeAnimationSpeed = 30;
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.Visible = false;
            //
            // lblStatus
            //
            this.lblStatus.Location = new System.Drawing.Point(16, 23);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(440, 18);
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            //
            // colTime
            //
            this.colTime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTime.FillWeight = 85F;
            this.colTime.HeaderText = "Thời gian";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            //
            // colKind
            //
            this.colKind.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colKind.FillWeight = 85F;
            this.colKind.HeaderText = "Loại";
            this.colKind.Name = "colKind";
            this.colKind.ReadOnly = true;
            //
            // colSize
            //
            this.colSize.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSize.FillWeight = 88F;
            this.colSize.HeaderText = "Dung lượng";
            this.colSize.Name = "colSize";
            this.colSize.ReadOnly = true;
            //
            // colFile
            //
            this.colFile.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colFile.FillWeight = 188F;
            this.colFile.HeaderText = "File";
            this.colFile.Name = "colFile";
            this.colFile.ReadOnly = true;
            //
            // frmBackup
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(664, 622);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBackup";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sao lưu & phục hồi CSDL";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBackup_FormClosing);
            this.Load += new System.EventHandler(this.frmBackup_Load);
            this.tabMain.ResumeLayout(false);
            this.tabBackups.ResumeLayout(false);
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.grpList.ResumeLayout(false);
            this.grpList.PerformLayout();
            this.grpRestore.ResumeLayout(false);
            this.grpRestore.PerformLayout();
            this.tabSettings.ResumeLayout(false);
            this.tabSettings.PerformLayout();
            this.grpSchedule.ResumeLayout(false);
            this.grpSchedule.PerformLayout();
            this.grpStorage.ResumeLayout(false);
            this.grpStorage.PerformLayout();
            this.grpKeep.ResumeLayout(false);
            this.grpKeep.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepDaily)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepMonthly)).EndInit();
            this.grpPgTools.ResumeLayout(false);
            this.grpPgTools.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.GroupBox grpPgTools;
        private System.Windows.Forms.Label lblPgTools;
        private System.Windows.Forms.TextBox txtPgTools;
        private System.Windows.Forms.Button btnBrowsePgTools;
        private System.Windows.Forms.Label lblPgToolsHint;
        private System.Windows.Forms.TabPage tabBackups;
        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.Label lblLastCaption;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.Label lblNextCaption;
        private System.Windows.Forms.Label lblNext;
        private System.Windows.Forms.Button btnBackupNow;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvBackups;
        private System.Windows.Forms.GroupBox grpRestore;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnRestoreSelected;
        private System.Windows.Forms.Button btnRestoreFile;
        private System.Windows.Forms.TabPage tabSettings;
        private System.Windows.Forms.GroupBox grpSchedule;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.Label lblEnabledHint;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.GroupBox grpStorage;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowseFolder;
        private System.Windows.Forms.Label lblCopyFolder;
        private System.Windows.Forms.TextBox txtCopyFolder;
        private System.Windows.Forms.Button btnBrowseCopyFolder;
        private System.Windows.Forms.Label lblCopyHint;
        private System.Windows.Forms.GroupBox grpKeep;
        private System.Windows.Forms.Label lblKeepDaily;
        private System.Windows.Forms.NumericUpDown numKeepDaily;
        private System.Windows.Forms.Label lblKeepMonthly;
        private System.Windows.Forms.NumericUpDown numKeepMonthly;
        private System.Windows.Forms.Label lblKeyHint;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKind;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFile;
    }
}
