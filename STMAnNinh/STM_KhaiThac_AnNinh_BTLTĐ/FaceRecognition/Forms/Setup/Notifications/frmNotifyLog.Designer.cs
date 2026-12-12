namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    partial class frmNotifyLog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpSender = new System.Windows.Forms.GroupBox();
            this.lblSender = new System.Windows.Forms.Label();
            this.txtSenderMachine = new System.Windows.Forms.TextBox();
            this.btnUseThisMachine = new System.Windows.Forms.Button();
            this.btnSaveSender = new System.Windows.Forms.Button();
            this.lblHeartbeatCaption = new System.Windows.Forms.Label();
            this.lblHeartbeat = new System.Windows.Forms.Label();
            this.lblSenderNote = new System.Windows.Forms.Label();
            this.pnlBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnRetry = new System.Windows.Forms.Button();
            this.gridLog = new System.Windows.Forms.DataGridView();
            this.colLogId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChannel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecipient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttempts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colError = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpSender.SuspendLayout();
            this.pnlBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLog)).BeginInit();
            this.SuspendLayout();
            //
            // grpSender
            //
            this.grpSender.Controls.Add(this.lblSender);
            this.grpSender.Controls.Add(this.txtSenderMachine);
            this.grpSender.Controls.Add(this.btnUseThisMachine);
            this.grpSender.Controls.Add(this.btnSaveSender);
            this.grpSender.Controls.Add(this.lblHeartbeatCaption);
            this.grpSender.Controls.Add(this.lblHeartbeat);
            this.grpSender.Controls.Add(this.lblSenderNote);
            this.grpSender.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSender.Name = "grpSender";
            this.grpSender.Size = new System.Drawing.Size(1000, 96);
            this.grpSender.TabStop = false;
            this.grpSender.Text = "Máy gửi";
            //
            this.lblSender.AutoSize = true;
            this.lblSender.Location = new System.Drawing.Point(16, 30);
            this.lblSender.Name = "lblSender";
            this.lblSender.Text = "Máy được phép gửi";
            this.txtSenderMachine.Location = new System.Drawing.Point(150, 26);
            this.txtSenderMachine.Name = "txtSenderMachine";
            this.txtSenderMachine.Size = new System.Drawing.Size(200, 23);
            this.btnUseThisMachine.AutoSize = true;
            this.btnUseThisMachine.Location = new System.Drawing.Point(360, 24);
            this.btnUseThisMachine.Name = "btnUseThisMachine";
            this.btnUseThisMachine.Text = "Dùng máy này";
            this.btnUseThisMachine.UseVisualStyleBackColor = true;
            this.btnUseThisMachine.Click += new System.EventHandler(this.btnUseThisMachine_Click);
            this.btnSaveSender.AutoSize = true;
            this.btnSaveSender.Location = new System.Drawing.Point(470, 24);
            this.btnSaveSender.Name = "btnSaveSender";
            this.btnSaveSender.Text = "Lưu";
            this.btnSaveSender.UseVisualStyleBackColor = true;
            this.btnSaveSender.Click += new System.EventHandler(this.btnSaveSender_Click);
            //
            this.lblHeartbeatCaption.AutoSize = true;
            this.lblHeartbeatCaption.Location = new System.Drawing.Point(600, 30);
            this.lblHeartbeatCaption.Name = "lblHeartbeatCaption";
            this.lblHeartbeatCaption.Text = "Lần hoạt động cuối:";
            this.lblHeartbeat.AutoSize = true;
            this.lblHeartbeat.Location = new System.Drawing.Point(730, 30);
            this.lblHeartbeat.Name = "lblHeartbeat";
            //
            this.lblSenderNote.AutoSize = true;
            this.lblSenderNote.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSenderNote.Location = new System.Drawing.Point(16, 64);
            this.lblSenderNote.Name = "lblSenderNote";
            this.lblSenderNote.Text = "Tên máy chạy CMS-AIS (và giữ token / modem). Chỉ máy này gửi tin; để trống thì không máy nào gửi.";
            //
            // pnlBar
            //
            this.pnlBar.AutoSize = true;
            this.pnlBar.Controls.Add(this.btnRefresh);
            this.pnlBar.Controls.Add(this.btnRetry);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.Padding = new System.Windows.Forms.Padding(8, 6, 8, 2);
            this.pnlBar.TabIndex = 1;
            //
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.MinimumSize = new System.Drawing.Size(90, 30);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            this.btnRetry.AutoSize = true;
            this.btnRetry.MinimumSize = new System.Drawing.Size(90, 30);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Text = "Gửi lại dòng thất bại đã chọn";
            this.btnRetry.UseVisualStyleBackColor = true;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            //
            // gridLog
            //
            this.gridLog.AutoGenerateColumns = false;
            this.gridLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLogId, this.colCreated, this.colSource, this.colChannel, this.colRecipient, this.colTo, this.colSubject, this.colStatus, this.colAttempts, this.colSent, this.colError});
            this.gridLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLog.Name = "gridLog";
            this.gridLog.ReadOnly = true;
            this.gridLog.TabIndex = 2;
            //
            this.colLogId.DataPropertyName = "id";
            this.colLogId.HeaderText = "Mã";
            this.colLogId.Name = "colLogId";
            this.colLogId.Visible = false;
            this.colCreated.DataPropertyName = "created_at";
            this.colCreated.DefaultCellStyle.Format = "HH:mm:ss dd/MM/yyyy";
            this.colCreated.HeaderText = "Thời gian";
            this.colCreated.Name = "colCreated";
            this.colCreated.Width = 150;
            this.colSource.DataPropertyName = "source";
            this.colSource.HeaderText = "Nguồn";
            this.colSource.Name = "colSource";
            this.colSource.Width = 110;
            this.colChannel.DataPropertyName = "channel";
            this.colChannel.HeaderText = "Kênh";
            this.colChannel.Name = "colChannel";
            this.colChannel.Width = 70;
            this.colRecipient.DataPropertyName = "full_name";
            this.colRecipient.HeaderText = "Người nhận";
            this.colRecipient.Name = "colRecipient";
            this.colRecipient.Width = 150;
            this.colTo.DataPropertyName = "to_address";
            this.colTo.HeaderText = "Địa chỉ";
            this.colTo.Name = "colTo";
            this.colTo.Width = 160;
            this.colSubject.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSubject.DataPropertyName = "subject";
            this.colSubject.HeaderText = "Tiêu đề";
            this.colSubject.Name = "colSubject";
            this.colStatus.DataPropertyName = "status";
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.Name = "colStatus";
            this.colStatus.Width = 90;
            this.colAttempts.DataPropertyName = "attempts";
            this.colAttempts.HeaderText = "Lần";
            this.colAttempts.Name = "colAttempts";
            this.colAttempts.Width = 50;
            this.colSent.DataPropertyName = "sent_at";
            this.colSent.DefaultCellStyle.Format = "HH:mm:ss dd/MM/yyyy";
            this.colSent.HeaderText = "Đã gửi lúc";
            this.colSent.Name = "colSent";
            this.colSent.Width = 150;
            this.colError.DataPropertyName = "last_error";
            this.colError.HeaderText = "Lỗi";
            this.colError.Name = "colError";
            this.colError.Width = 220;
            //
            // frmNotifyLog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 560);
            this.Controls.Add(this.gridLog);
            this.Controls.Add(this.pnlBar);
            this.Controls.Add(this.grpSender);
            this.MinimumSize = new System.Drawing.Size(800, 400);
            this.Name = "frmNotifyLog";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhật ký gửi thông báo";
            this.grpSender.ResumeLayout(false);
            this.grpSender.PerformLayout();
            this.pnlBar.ResumeLayout(false);
            this.pnlBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpSender;
        private System.Windows.Forms.Label lblSender, lblHeartbeatCaption, lblHeartbeat, lblSenderNote;
        private System.Windows.Forms.TextBox txtSenderMachine;
        private System.Windows.Forms.Button btnUseThisMachine, btnSaveSender, btnRefresh, btnRetry;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.DataGridView gridLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogId, colCreated, colSource, colChannel, colRecipient, colTo, colSubject, colStatus, colAttempts, colSent, colError;
    }
}
