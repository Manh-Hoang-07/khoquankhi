namespace STM_AnNinh.Forms.Setup.Notifications
{
    partial class frmIoAlertRelays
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.gridRelays = new System.Windows.Forms.DataGridView();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDevice = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colOutput = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colSeconds = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTest = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRelays)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelTop
            //
            this.panelTop.Controls.Add(this.lblHint);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.panelTop.Size = new System.Drawing.Size(760, 64);
            this.panelTop.TabIndex = 1;
            //
            // lblHint
            //
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.lblHint.Location = new System.Drawing.Point(16, 12);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(728, 44);
            this.lblHint.Text = "Chọn bộ IO và kênh ra (relay) cho từng loại cảnh báo đang bật để bật thiết bị cảnh báo qua bộ IO. Để \"(không bật bộ IO)\" thì loại đó không phát cảnh báo. " +
    "Bộ IO khai báo ở phần mềm CMS-AIS_TT_ThietBi (Khai báo → Bộ IO).";
            //
            // panelBody
            //
            this.panelBody.Controls.Add(this.gridRelays);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 64);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.panelBody.Size = new System.Drawing.Size(760, 368);
            this.panelBody.TabIndex = 0;
            //
            // gridRelays
            //
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.gridRelays.ColumnHeadersDefaultCellStyle = headerStyle;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.gridRelays.AlternatingRowsDefaultCellStyle = altRowStyle;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(214, 230, 248);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.gridRelays.DefaultCellStyle = cellStyle;
            this.gridRelays.AllowUserToAddRows = false;
            this.gridRelays.AllowUserToDeleteRows = false;
            this.gridRelays.AllowUserToResizeRows = false;
            this.gridRelays.AutoGenerateColumns = false;
            this.gridRelays.BackgroundColor = System.Drawing.Color.White;
            this.gridRelays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridRelays.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridRelays.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridRelays.ColumnHeadersHeight = 36;
            this.gridRelays.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridRelays.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.gridRelays.EnableHeadersVisualStyles = false;
            this.gridRelays.GridColor = System.Drawing.Color.FromArgb(225, 225, 225);
            this.gridRelays.MultiSelect = false;
            this.gridRelays.RowHeadersVisible = false;
            this.gridRelays.RowTemplate.Height = 34;
            this.gridRelays.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridRelays.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colType, this.colTypeName, this.colDevice, this.colOutput, this.colSeconds, this.colTest});
            this.gridRelays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRelays.Location = new System.Drawing.Point(16, 0);
            this.gridRelays.Name = "gridRelays";
            this.gridRelays.Size = new System.Drawing.Size(728, 368);
            this.gridRelays.TabIndex = 0;
            this.gridRelays.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridRelays_CellContentClick);
            this.gridRelays.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.gridRelays_DataError);
            this.gridRelays.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridRelays_CellValueChanged);
            this.gridRelays.CurrentCellDirtyStateChanged += new System.EventHandler(this.gridRelays_CurrentCellDirtyStateChanged);
            //
            // colType
            //
            this.colType.HeaderText = "Mã loại";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            this.colType.Visible = false;
            //
            // colTypeName
            //
            this.colTypeName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTypeName.HeaderText = "Loại cảnh báo";
            this.colTypeName.Name = "colTypeName";
            this.colTypeName.ReadOnly = true;
            //
            // colDevice
            //
            this.colDevice.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colDevice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDevice.HeaderText = "Bộ IO";
            this.colDevice.Name = "colDevice";
            this.colDevice.Width = 230;
            //
            // colOutput
            //
            this.colOutput.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colOutput.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colOutput.HeaderText = "Kênh ra";
            this.colOutput.Name = "colOutput";
            this.colOutput.Width = 90;
            //
            // colSeconds
            //
            this.colSeconds.HeaderText = "Kêu (giây)";
            this.colSeconds.Name = "colSeconds";
            this.colSeconds.Width = 90;
            //
            // colTest
            //
            this.colTest.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.colTest.HeaderText = "";
            this.colTest.Name = "colTest";
            this.colTest.Text = "Thử bộ IO";
            this.colTest.UseColumnTextForButtonValue = true;
            this.colTest.Width = 90;
            //
            // panelFooter
            //
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 432);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(760, 48);
            this.panelFooter.TabIndex = 2;
            //
            // lineFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(760, 1);
            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(532, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 27);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(644, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // frmIoAlertRelays
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(760, 480);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(640, 360);
            this.Name = "frmIoAlertRelays";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cảnh báo qua bộ IO";
            this.panelTop.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRelays)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.DataGridView gridRelays;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeName;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDevice;
        private System.Windows.Forms.DataGridViewComboBoxColumn colOutput;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSeconds;
        private System.Windows.Forms.DataGridViewButtonColumn colTest;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}
