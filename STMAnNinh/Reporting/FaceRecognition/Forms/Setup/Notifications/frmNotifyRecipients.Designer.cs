namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    partial class frmNotifyRecipients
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
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnTestEmail = new System.Windows.Forms.Button();
            this.btnTestZalo = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
            this.gridRecipients = new System.Windows.Forms.DataGridView();
            this.colStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZalo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChannels = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlertTypes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colEdit = new System.Windows.Forms.DataGridViewImageColumn();
            this.colDelete = new System.Windows.Forms.DataGridViewImageColumn();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelToolbar.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecipients)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelToolbar
            //
            this.panelToolbar.Controls.Add(this.btnAdd);
            this.panelToolbar.Controls.Add(this.btnTestZalo);
            this.panelToolbar.Controls.Add(this.btnTestEmail);
            this.panelToolbar.Controls.Add(this.txtSearch);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1000, 56);
            this.panelToolbar.TabIndex = 1;
            //
            // txtSearch
            //
            this.txtSearch.AutoSize = false;
            this.txtSearch.Location = new System.Drawing.Point(16, 16);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(280, 25);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // btnTestEmail
            //
            this.btnTestEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestEmail.Location = new System.Drawing.Point(504, 16);
            this.btnTestEmail.Name = "btnTestEmail";
            this.btnTestEmail.Size = new System.Drawing.Size(150, 25);
            this.btnTestEmail.TabIndex = 1;
            this.btnTestEmail.Text = "Thử gửi Email";
            this.btnTestEmail.UseVisualStyleBackColor = true;
            this.btnTestEmail.Click += new System.EventHandler(this.btnTestEmail_Click);
            //
            // btnTestZalo
            //
            this.btnTestZalo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestZalo.Location = new System.Drawing.Point(666, 16);
            this.btnTestZalo.Name = "btnTestZalo";
            this.btnTestZalo.Size = new System.Drawing.Size(150, 25);
            this.btnTestZalo.TabIndex = 2;
            this.btnTestZalo.Text = "Thử gửi Zalo";
            this.btnTestZalo.UseVisualStyleBackColor = true;
            this.btnTestZalo.Click += new System.EventHandler(this.btnTestZalo_Click);
            //
            // btnAdd
            //
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Location = new System.Drawing.Point(828, 16);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(156, 25);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Thêm người nhận";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // panelBody
            //
            this.panelBody.Controls.Add(this.gridRecipients);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 56);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.panelBody.Size = new System.Drawing.Size(1000, 456);
            this.panelBody.TabIndex = 0;
            //
            // gridRecipients
            //
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.gridRecipients.ColumnHeadersDefaultCellStyle = headerStyle;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.gridRecipients.AlternatingRowsDefaultCellStyle = altRowStyle;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            cellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.gridRecipients.DefaultCellStyle = cellStyle;
            this.gridRecipients.AllowUserToAddRows = false;
            this.gridRecipients.AllowUserToDeleteRows = false;
            this.gridRecipients.AllowUserToResizeRows = false;
            this.gridRecipients.AutoGenerateColumns = false;
            this.gridRecipients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.gridRecipients.BackgroundColor = System.Drawing.Color.White;
            this.gridRecipients.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridRecipients.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridRecipients.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridRecipients.ColumnHeadersHeight = 36;
            this.gridRecipients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridRecipients.EnableHeadersVisualStyles = false;
            this.gridRecipients.GridColor = System.Drawing.Color.FromArgb(225, 225, 225);
            this.gridRecipients.MultiSelect = false;
            this.gridRecipients.ReadOnly = true;
            this.gridRecipients.RowHeadersVisible = false;
            this.gridRecipients.RowTemplate.Height = 36;
            this.gridRecipients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRecipients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStt, this.colId, this.colName, this.colUnit, this.colPhone, this.colZalo, this.colEmail, this.colChannels, this.colAlertTypes, this.colActive, this.colEdit, this.colDelete});
            this.gridRecipients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRecipients.Location = new System.Drawing.Point(16, 0);
            this.gridRecipients.Name = "gridRecipients";
            this.gridRecipients.Size = new System.Drawing.Size(968, 456);
            this.gridRecipients.TabIndex = 0;
            this.gridRecipients.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridRecipients_CellClick);
            this.gridRecipients.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridRecipients_CellDoubleClick);
            this.gridRecipients.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.gridRecipients_CellFormatting);
            //
            // colStt
            //
            this.colStt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colStt.HeaderText = "STT";
            this.colStt.Name = "colStt";
            this.colStt.Width = 46;
            //
            // colId
            //
            this.colId.DataPropertyName = "id";
            this.colId.HeaderText = "Mã";
            this.colId.Name = "colId";
            this.colId.Visible = false;
            //
            // colName
            //
            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colName.DataPropertyName = "full_name";
            this.colName.FillWeight = 120F;
            this.colName.HeaderText = "Họ tên";
            this.colName.Name = "colName";
            //
            // colUnit
            //
            this.colUnit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colUnit.DataPropertyName = "unit";
            this.colUnit.HeaderText = "Đơn vị";
            this.colUnit.Name = "colUnit";
            //
            // colPhone
            //
            this.colPhone.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPhone.DataPropertyName = "phone";
            this.colPhone.FillWeight = 70F;
            this.colPhone.HeaderText = "Điện thoại";
            this.colPhone.Name = "colPhone";
            //
            // colZalo
            //
            this.colZalo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colZalo.DataPropertyName = "zalo_user_id";
            this.colZalo.FillWeight = 80F;
            this.colZalo.HeaderText = "Zalo user id";
            this.colZalo.Name = "colZalo";
            //
            // colEmail
            //
            this.colEmail.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colEmail.DataPropertyName = "email";
            this.colEmail.FillWeight = 110F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            //
            // colChannels
            //
            this.colChannels.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colChannels.DataPropertyName = "channel_summary";
            this.colChannels.HeaderText = "Kênh nhận";
            this.colChannels.Name = "colChannels";
            this.colChannels.Width = 140;
            //
            // colAlertTypes
            //
            this.colAlertTypes.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colAlertTypes.DataPropertyName = "alert_summary";
            this.colAlertTypes.HeaderText = "Nhận cảnh báo";
            this.colAlertTypes.Name = "colAlertTypes";
            this.colAlertTypes.Width = 120;
            //
            // colActive
            //
            this.colActive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colActive.DataPropertyName = "is_active";
            this.colActive.HeaderText = "Hoạt động";
            this.colActive.Name = "colActive";
            this.colActive.Width = 90;
            //
            // colEdit
            //
            this.colEdit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colEdit.HeaderText = "";
            this.colEdit.MinimumWidth = 40;
            this.colEdit.Name = "colEdit";
            this.colEdit.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colEdit.ToolTipText = "Sửa";
            this.colEdit.Width = 40;
            //
            // colDelete
            //
            this.colDelete.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDelete.HeaderText = "";
            this.colDelete.MinimumWidth = 40;
            this.colDelete.Name = "colDelete";
            this.colDelete.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colDelete.ToolTipText = "Xóa";
            this.colDelete.Width = 40;
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Controls.Add(this.lblCount);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 512);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1000, 48);
            this.panelFooter.TabIndex = 2;
            //
            // lineFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(1000, 1);
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.lblCount.Location = new System.Drawing.Point(16, 15);
            this.lblCount.Name = "lblCount";
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(884, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // frmNotifyRecipients
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1000, 560);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelToolbar);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.MinimumSize = new System.Drawing.Size(900, 400);
            this.Name = "frmNotifyRecipients";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Người nhận cảnh báo";
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.panelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRecipients)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnTestEmail;
        private System.Windows.Forms.Button btnTestZalo;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.DataGridView gridRecipients;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZalo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChannels;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlertTypes;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colActive;
        private System.Windows.Forms.DataGridViewImageColumn colEdit;
        private System.Windows.Forms.DataGridViewImageColumn colDelete;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnClose;
    }
}