namespace STM_Monitor.Forms.Setup.General
{
    partial class frmDatabaseWaiting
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
            this.components = new System.ComponentModel.Container();
            this.picWarning = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnConfigure = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.timerRetry = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picWarning)).BeginInit();
            this.SuspendLayout();
            //
            // picWarning
            //
            this.picWarning.Location = new System.Drawing.Point(18, 18);
            this.picWarning.Name = "picWarning";
            this.picWarning.Size = new System.Drawing.Size(48, 48);
            this.picWarning.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picWarning.TabIndex = 0;
            this.picWarning.TabStop = false;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTitle.Location = new System.Drawing.Point(78, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(296, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Chưa kết nối được cơ sở dữ liệu";
            //
            // lblServer
            //
            this.lblServer.AutoEllipsis = true;
            this.lblServer.Location = new System.Drawing.Point(80, 46);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(468, 20);
            this.lblServer.TabIndex = 2;
            this.lblServer.Text = "Máy chủ: localhost:5432    CSDL: dbstmanninh";
            //
            // lblError
            //
            this.lblError.AutoEllipsis = true;
            this.lblError.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblError.Location = new System.Drawing.Point(80, 68);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(468, 48);
            this.lblError.TabIndex = 3;
            this.lblError.Text = "Lý do lỗi";
            //
            // lblCountdown
            //
            this.lblCountdown.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCountdown.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblCountdown.Location = new System.Drawing.Point(80, 124);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(468, 22);
            this.lblCountdown.TabIndex = 4;
            this.lblCountdown.Text = "Tự kết nối lại sau 10 giây";
            //
            // btnRetry
            //
            this.btnRetry.Location = new System.Drawing.Point(132, 166);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(140, 30);
            this.btnRetry.TabIndex = 5;
            this.btnRetry.Text = "Kết nối lại ngay";
            this.btnRetry.UseVisualStyleBackColor = true;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            //
            // btnConfigure
            //
            this.btnConfigure.Location = new System.Drawing.Point(278, 166);
            this.btnConfigure.Name = "btnConfigure";
            this.btnConfigure.Size = new System.Drawing.Size(140, 30);
            this.btnConfigure.TabIndex = 6;
            this.btnConfigure.Text = "Cấu hình CSDL...";
            this.btnConfigure.UseVisualStyleBackColor = true;
            this.btnConfigure.Click += new System.EventHandler(this.btnConfigure_Click);
            //
            // btnExit
            //
            this.btnExit.Location = new System.Drawing.Point(424, 166);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(124, 30);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // timerRetry
            //
            this.timerRetry.Interval = 1000;
            this.timerRetry.Tick += new System.EventHandler(this.timerRetry_Tick);
            //
            // frmDatabaseWaiting
            //
            this.AcceptButton = this.btnRetry;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ControlBox = false;
            this.Controls.Add(this.picWarning);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblServer);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblCountdown);
            this.Controls.Add(this.btnRetry);
            this.Controls.Add(this.btnConfigure);
            this.Controls.Add(this.btnExit);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDatabaseWaiting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đang chờ kết nối cơ sở dữ liệu";
            this.TopMost = true;
            // đặt sau Text: ControlBox = false, chưa có Text thì chưa có thanh tiêu đề nên tính sai chiều cao
            this.ClientSize = new System.Drawing.Size(564, 214);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmDatabaseWaiting_FormClosing);
            this.Load += new System.EventHandler(this.frmDatabaseWaiting_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picWarning)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picWarning;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnConfigure;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Timer timerRetry;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
