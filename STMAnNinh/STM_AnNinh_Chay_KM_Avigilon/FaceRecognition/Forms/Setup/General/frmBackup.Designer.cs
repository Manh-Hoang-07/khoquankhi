namespace STM_AnNinh.Forms.Setup.General
{
    partial class frmBackup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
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
            this.tabBackups = new System.Windows.Forms.TabPage();
            this.dgvBackups = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKind = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblLast = new System.Windows.Forms.Label();
            this.lblNext = new System.Windows.Forms.Label();
            this.btnBackupNow = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.grpRestore = new System.Windows.Forms.GroupBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnRestoreSelected = new System.Windows.Forms.Button();
            this.btnRestoreFile = new System.Windows.Forms.Button();
            this.tabSettings = new System.Windows.Forms.TabPage();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.lblEnabledHint = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.lblFolder = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowseFolder = new System.Windows.Forms.Button();
            this.lblCopyFolder = new System.Windows.Forms.Label();
            this.txtCopyFolder = new System.Windows.Forms.TextBox();
            this.btnBrowseCopyFolder = new System.Windows.Forms.Button();
            this.lblCopyHint = new System.Windows.Forms.Label();
            this.lblKeepDaily = new System.Windows.Forms.Label();
            this.numKeepDaily = new System.Windows.Forms.NumericUpDown();
            this.lblKeepMonthly = new System.Windows.Forms.Label();
            this.numKeepMonthly = new System.Windows.Forms.NumericUpDown();
            this.lblKeyHint = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabMain.SuspendLayout();
            this.tabBackups.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).BeginInit();
            this.pnlSummary.SuspendLayout();
            this.grpRestore.SuspendLayout();
            this.tabSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepDaily)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepMonthly)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabBackups);
            this.tabMain.Controls.Add(this.tabSettings);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.Padding = new System.Drawing.Point(14, 6);
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(760, 466);
            this.tabMain.TabIndex = 0;
            //
            // tabBackups
            //
            this.tabBackups.BackColor = System.Drawing.Color.White;
            this.tabBackups.Controls.Add(this.dgvBackups);
            this.tabBackups.Controls.Add(this.pnlSummary);
            this.tabBackups.Controls.Add(this.grpRestore);
            this.tabBackups.Location = new System.Drawing.Point(4, 32);
            this.tabBackups.Name = "tabBackups";
            this.tabBackups.Padding = new System.Windows.Forms.Padding(10);
            this.tabBackups.Size = new System.Drawing.Size(752, 430);
            this.tabBackups.TabIndex = 0;
            this.tabBackups.Text = "Sao lưu";
            //
            // dgvBackups
            //
            this.dgvBackups.AllowUserToAddRows = false;
            this.dgvBackups.AllowUserToDeleteRows = false;
            this.dgvBackups.AllowUserToResizeRows = false;
            this.dgvBackups.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBackups.BackgroundColor = System.Drawing.Color.White;
            this.dgvBackups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBackups.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colKind,
            this.colSize,
            this.colFile});
            this.dgvBackups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBackups.Location = new System.Drawing.Point(10, 100);
            this.dgvBackups.MultiSelect = false;
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.ReadOnly = true;
            this.dgvBackups.RowHeadersVisible = false;
            this.dgvBackups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBackups.Size = new System.Drawing.Size(732, 222);
            this.dgvBackups.TabIndex = 1;
            //
            // colTime
            //
            this.colTime.FillWeight = 85F;
            this.colTime.HeaderText = "Thời gian";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            //
            // colKind
            //
            this.colKind.FillWeight = 80F;
            this.colKind.HeaderText = "Loại";
            this.colKind.Name = "colKind";
            this.colKind.ReadOnly = true;
            //
            // colSize
            //
            this.colSize.FillWeight = 60F;
            this.colSize.HeaderText = "Dung lượng";
            this.colSize.Name = "colSize";
            this.colSize.ReadOnly = true;
            //
            // colFile
            //
            this.colFile.FillWeight = 200F;
            this.colFile.HeaderText = "File";
            this.colFile.Name = "colFile";
            this.colFile.ReadOnly = true;
            //
            // pnlSummary
            //
            this.pnlSummary.Controls.Add(this.lblLast);
            this.pnlSummary.Controls.Add(this.lblNext);
            this.pnlSummary.Controls.Add(this.btnBackupNow);
            this.pnlSummary.Controls.Add(this.btnOpenFolder);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSummary.Location = new System.Drawing.Point(10, 10);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(732, 90);
            this.pnlSummary.TabIndex = 0;
            //
            // lblLast
            //
            this.lblLast.AutoSize = true;
            this.lblLast.Location = new System.Drawing.Point(3, 10);
            this.lblLast.Name = "lblLast";
            this.lblLast.Size = new System.Drawing.Size(90, 17);
            this.lblLast.TabIndex = 0;
            this.lblLast.Text = "Lần gần nhất:";
            //
            // lblNext
            //
            this.lblNext.AutoSize = true;
            this.lblNext.Location = new System.Drawing.Point(3, 42);
            this.lblNext.Name = "lblNext";
            this.lblNext.Size = new System.Drawing.Size(90, 17);
            this.lblNext.TabIndex = 1;
            this.lblNext.Text = "Lần tiếp theo:";
            //
            // btnBackupNow
            //
            this.btnBackupNow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBackupNow.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnBackupNow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackupNow.ForeColor = System.Drawing.Color.White;
            this.btnBackupNow.Location = new System.Drawing.Point(582, 4);
            this.btnBackupNow.Name = "btnBackupNow";
            this.btnBackupNow.Size = new System.Drawing.Size(150, 34);
            this.btnBackupNow.TabIndex = 2;
            this.btnBackupNow.Text = "Sao lưu ngay";
            this.btnBackupNow.UseVisualStyleBackColor = false;
            this.btnBackupNow.Click += new System.EventHandler(this.btnBackupNow_Click);
            //
            // btnOpenFolder
            //
            this.btnOpenFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenFolder.Location = new System.Drawing.Point(582, 46);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(150, 34);
            this.btnOpenFolder.TabIndex = 3;
            this.btnOpenFolder.Text = "Mở thư mục";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            //
            // grpRestore
            //
            this.grpRestore.Controls.Add(this.lblPassword);
            this.grpRestore.Controls.Add(this.txtPassword);
            this.grpRestore.Controls.Add(this.btnRestoreSelected);
            this.grpRestore.Controls.Add(this.btnRestoreFile);
            this.grpRestore.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpRestore.Location = new System.Drawing.Point(10, 322);
            this.grpRestore.Name = "grpRestore";
            this.grpRestore.Size = new System.Drawing.Size(732, 98);
            this.grpRestore.TabIndex = 2;
            this.grpRestore.TabStop = false;
            this.grpRestore.Text = "Phục hồi";
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(12, 29);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(215, 17);
            this.lblPassword.TabIndex = 0;
            this.lblPassword.Text = "Nhập mật khẩu của bạn để phục hồi";
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(15, 55);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(290, 25);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // btnRestoreSelected
            //
            this.btnRestoreSelected.Location = new System.Drawing.Point(318, 50);
            this.btnRestoreSelected.Name = "btnRestoreSelected";
            this.btnRestoreSelected.Size = new System.Drawing.Size(215, 34);
            this.btnRestoreSelected.TabIndex = 2;
            this.btnRestoreSelected.Text = "Phục hồi bản đã chọn";
            this.btnRestoreSelected.UseVisualStyleBackColor = true;
            this.btnRestoreSelected.Click += new System.EventHandler(this.btnRestoreSelected_Click);
            //
            // btnRestoreFile
            //
            this.btnRestoreFile.Location = new System.Drawing.Point(543, 50);
            this.btnRestoreFile.Name = "btnRestoreFile";
            this.btnRestoreFile.Size = new System.Drawing.Size(177, 34);
            this.btnRestoreFile.TabIndex = 3;
            this.btnRestoreFile.Text = "Phục hồi từ file...";
            this.btnRestoreFile.UseVisualStyleBackColor = true;
            this.btnRestoreFile.Click += new System.EventHandler(this.btnRestoreFile_Click);
            //
            // tabSettings
            //
            this.tabSettings.BackColor = System.Drawing.Color.White;
            this.tabSettings.Controls.Add(this.chkEnabled);
            this.tabSettings.Controls.Add(this.lblEnabledHint);
            this.tabSettings.Controls.Add(this.lblTime);
            this.tabSettings.Controls.Add(this.dtpTime);
            this.tabSettings.Controls.Add(this.lblFolder);
            this.tabSettings.Controls.Add(this.txtFolder);
            this.tabSettings.Controls.Add(this.btnBrowseFolder);
            this.tabSettings.Controls.Add(this.lblCopyFolder);
            this.tabSettings.Controls.Add(this.txtCopyFolder);
            this.tabSettings.Controls.Add(this.btnBrowseCopyFolder);
            this.tabSettings.Controls.Add(this.lblCopyHint);
            this.tabSettings.Controls.Add(this.lblKeepDaily);
            this.tabSettings.Controls.Add(this.numKeepDaily);
            this.tabSettings.Controls.Add(this.lblKeepMonthly);
            this.tabSettings.Controls.Add(this.numKeepMonthly);
            this.tabSettings.Controls.Add(this.lblKeyHint);
            this.tabSettings.Controls.Add(this.btnSave);
            this.tabSettings.Location = new System.Drawing.Point(4, 32);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Padding = new System.Windows.Forms.Padding(10);
            this.tabSettings.Size = new System.Drawing.Size(752, 430);
            this.tabSettings.TabIndex = 1;
            this.tabSettings.Text = "Cài đặt";
            //
            // chkEnabled
            //
            this.chkEnabled.AutoSize = true;
            this.chkEnabled.Location = new System.Drawing.Point(20, 20);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.Size = new System.Drawing.Size(250, 21);
            this.chkEnabled.TabIndex = 0;
            this.chkEnabled.Text = "Máy này tự động sao lưu hằng ngày";
            this.chkEnabled.UseVisualStyleBackColor = true;
            //
            // lblEnabledHint
            //
            this.lblEnabledHint.AutoSize = true;
            this.lblEnabledHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblEnabledHint.Location = new System.Drawing.Point(38, 47);
            this.lblEnabledHint.Name = "lblEnabledHint";
            this.lblEnabledHint.Size = new System.Drawing.Size(460, 17);
            this.lblEnabledHint.TabIndex = 1;
            this.lblEnabledHint.Text = "Chỉ bật trên một máy. Máy tắt đúng giờ hẹn thì chạy bù khi mở lại phần mềm.";
            //
            // lblTime
            //
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(17, 92);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(83, 17);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "Giờ sao lưu";
            //
            // dtpTime
            //
            this.dtpTime.CustomFormat = "HH:mm";
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTime.Location = new System.Drawing.Point(185, 88);
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.ShowUpDown = true;
            this.dtpTime.Size = new System.Drawing.Size(90, 25);
            this.dtpTime.TabIndex = 3;
            //
            // lblFolder
            //
            this.lblFolder.AutoSize = true;
            this.lblFolder.Location = new System.Drawing.Point(17, 135);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(85, 17);
            this.lblFolder.TabIndex = 4;
            this.lblFolder.Text = "Thư mục lưu";
            //
            // txtFolder
            //
            this.txtFolder.Location = new System.Drawing.Point(185, 131);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(450, 25);
            this.txtFolder.TabIndex = 5;
            //
            // btnBrowseFolder
            //
            this.btnBrowseFolder.Location = new System.Drawing.Point(645, 129);
            this.btnBrowseFolder.Name = "btnBrowseFolder";
            this.btnBrowseFolder.Size = new System.Drawing.Size(85, 29);
            this.btnBrowseFolder.TabIndex = 6;
            this.btnBrowseFolder.Text = "Chọn...";
            this.btnBrowseFolder.UseVisualStyleBackColor = true;
            this.btnBrowseFolder.Click += new System.EventHandler(this.btnBrowseFolder_Click);
            //
            // lblCopyFolder
            //
            this.lblCopyFolder.AutoSize = true;
            this.lblCopyFolder.Location = new System.Drawing.Point(17, 178);
            this.lblCopyFolder.Name = "lblCopyFolder";
            this.lblCopyFolder.Size = new System.Drawing.Size(105, 17);
            this.lblCopyFolder.TabIndex = 7;
            this.lblCopyFolder.Text = "Chép thêm sang";
            //
            // txtCopyFolder
            //
            this.txtCopyFolder.Location = new System.Drawing.Point(185, 174);
            this.txtCopyFolder.Name = "txtCopyFolder";
            this.txtCopyFolder.Size = new System.Drawing.Size(450, 25);
            this.txtCopyFolder.TabIndex = 8;
            //
            // btnBrowseCopyFolder
            //
            this.btnBrowseCopyFolder.Location = new System.Drawing.Point(645, 172);
            this.btnBrowseCopyFolder.Name = "btnBrowseCopyFolder";
            this.btnBrowseCopyFolder.Size = new System.Drawing.Size(85, 29);
            this.btnBrowseCopyFolder.TabIndex = 9;
            this.btnBrowseCopyFolder.Text = "Chọn...";
            this.btnBrowseCopyFolder.UseVisualStyleBackColor = true;
            this.btnBrowseCopyFolder.Click += new System.EventHandler(this.btnBrowseCopyFolder_Click);
            //
            // lblCopyHint
            //
            this.lblCopyHint.AutoSize = true;
            this.lblCopyHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblCopyHint.Location = new System.Drawing.Point(182, 205);
            this.lblCopyHint.Name = "lblCopyHint";
            this.lblCopyHint.Size = new System.Drawing.Size(330, 17);
            this.lblCopyHint.TabIndex = 10;
            this.lblCopyHint.Text = "Nên là ổ khác hoặc NAS. Để trống thì không chép.";
            //
            // lblKeepDaily
            //
            this.lblKeepDaily.AutoSize = true;
            this.lblKeepDaily.Location = new System.Drawing.Point(17, 247);
            this.lblKeepDaily.Name = "lblKeepDaily";
            this.lblKeepDaily.Size = new System.Drawing.Size(140, 17);
            this.lblKeepDaily.TabIndex = 11;
            this.lblKeepDaily.Text = "Giữ số bản hằng ngày";
            //
            // numKeepDaily
            //
            this.numKeepDaily.Location = new System.Drawing.Point(185, 243);
            this.numKeepDaily.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numKeepDaily.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKeepDaily.Name = "numKeepDaily";
            this.numKeepDaily.Size = new System.Drawing.Size(90, 25);
            this.numKeepDaily.TabIndex = 12;
            this.numKeepDaily.Value = new decimal(new int[] { 14, 0, 0, 0 });
            //
            // lblKeepMonthly
            //
            this.lblKeepMonthly.AutoSize = true;
            this.lblKeepMonthly.Location = new System.Drawing.Point(17, 289);
            this.lblKeepMonthly.Name = "lblKeepMonthly";
            this.lblKeepMonthly.Size = new System.Drawing.Size(145, 17);
            this.lblKeepMonthly.TabIndex = 13;
            this.lblKeepMonthly.Text = "Giữ số bản đầu tháng";
            //
            // numKeepMonthly
            //
            this.numKeepMonthly.Location = new System.Drawing.Point(185, 285);
            this.numKeepMonthly.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.numKeepMonthly.Name = "numKeepMonthly";
            this.numKeepMonthly.Size = new System.Drawing.Size(90, 25);
            this.numKeepMonthly.TabIndex = 14;
            this.numKeepMonthly.Value = new decimal(new int[] { 12, 0, 0, 0 });
            //
            // lblKeyHint
            //
            this.lblKeyHint.ForeColor = System.Drawing.Color.FromArgb(176, 92, 0);
            this.lblKeyHint.Location = new System.Drawing.Point(17, 322);
            this.lblKeyHint.Name = "lblKeyHint";
            this.lblKeyHint.Size = new System.Drawing.Size(713, 56);
            this.lblKeyHint.TabIndex = 15;
            this.lblKeyHint.Text = "Bản sao lưu không chứa key mã hóa. Hãy xuất key ở Cấu hình CSDL > Key mã hóa và cất riêng, nếu không khi phục hồi trên máy khác sẽ không đọc được mật khẩu camera, SMTP, Zalo. Ảnh và video cảnh báo cũng không nằm trong bản sao lưu.";
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(185, 381);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 34);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Lưu cài đặt";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // pnlBottom
            //
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Controls.Add(this.progressBar);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 466);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(760, 54);
            this.pnlBottom.TabIndex = 1;
            //
            // lblStatus
            //
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 8);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(478, 38);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(498, 18);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(130, 18);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.TabIndex = 1;
            this.progressBar.Visible = false;
            //
            // btnClose
            //
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(640, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(108, 34);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // frmBackup
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBackup";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sao lưu & phục hồi CSDL";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBackup_FormClosing);
            this.Load += new System.EventHandler(this.frmBackup_Load);
            this.tabMain.ResumeLayout(false);
            this.tabBackups.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.grpRestore.ResumeLayout(false);
            this.grpRestore.PerformLayout();
            this.tabSettings.ResumeLayout(false);
            this.tabSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepDaily)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepMonthly)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabBackups;
        private System.Windows.Forms.DataGridView dgvBackups;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKind;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFile;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.Label lblNext;
        private System.Windows.Forms.Button btnBackupNow;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.GroupBox grpRestore;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnRestoreSelected;
        private System.Windows.Forms.Button btnRestoreFile;
        private System.Windows.Forms.TabPage tabSettings;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.Label lblEnabledHint;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowseFolder;
        private System.Windows.Forms.Label lblCopyFolder;
        private System.Windows.Forms.TextBox txtCopyFolder;
        private System.Windows.Forms.Button btnBrowseCopyFolder;
        private System.Windows.Forms.Label lblCopyHint;
        private System.Windows.Forms.Label lblKeepDaily;
        private System.Windows.Forms.NumericUpDown numKeepDaily;
        private System.Windows.Forms.Label lblKeepMonthly;
        private System.Windows.Forms.NumericUpDown numKeepMonthly;
        private System.Windows.Forms.Label lblKeyHint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Button btnClose;
    }
}
