namespace STM_AnNinh.Forms.Admin
{
    partial class frmUsers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUsers));
            this.dataGridViewUser = new System.Windows.Forms.DataGridView();
            this.Stt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Logins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Level = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnXoaUser = new System.Windows.Forms.Button();
            this.btnSuaUser = new System.Windows.Forms.Button();
            this.btnThemUser = new System.Windows.Forms.Button();
            this.btnXoaNhomUser = new System.Windows.Forms.Button();
            this.btnSuaNhomUser = new System.Windows.Forms.Button();
            this.btnThemNhomUser = new System.Windows.Forms.Button();
            this.dataGridViewNhomUser = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenNhomUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUser)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNhomUser)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewUser
            // 
            resources.ApplyResources(this.dataGridViewUser, "dataGridViewUser");
            this.dataGridViewUser.AllowUserToAddRows = false;
            this.dataGridViewUser.AllowUserToDeleteRows = false;
            this.dataGridViewUser.AllowUserToResizeRows = false;
            this.dataGridViewUser.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewUser.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Stt,
            this.UserName,
            this.Logins,
            this.Level,
            this.Description});
            this.dataGridViewUser.EnableHeadersVisualStyles = false;
            this.dataGridViewUser.MultiSelect = false;
            this.dataGridViewUser.Name = "dataGridViewUser";
            this.dataGridViewUser.ReadOnly = true;
            this.dataGridViewUser.RowHeadersVisible = false;
            this.dataGridViewUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewUser.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewUser_CellContentClick);
            this.dataGridViewUser.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridViewUser.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseDown);
            // 
            // Stt
            // 
            resources.ApplyResources(this.Stt, "Stt");
            this.Stt.Name = "Stt";
            this.Stt.ReadOnly = true;
            this.Stt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // UserName
            // 
            resources.ApplyResources(this.UserName, "UserName");
            this.UserName.Name = "UserName";
            this.UserName.ReadOnly = true;
            this.UserName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Logins
            // 
            resources.ApplyResources(this.Logins, "Logins");
            this.Logins.Name = "Logins";
            this.Logins.ReadOnly = true;
            this.Logins.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Level
            // 
            resources.ApplyResources(this.Level, "Level");
            this.Level.Name = "Level";
            this.Level.ReadOnly = true;
            // 
            // Description
            // 
            this.Description.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(this.Description, "Description");
            this.Description.Name = "Description";
            this.Description.ReadOnly = true;
            this.Description.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Purple;
            this.label4.Name = "label4";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.Location = new System.Drawing.Point(905, 456);
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnXoaUser
            // 
            resources.ApplyResources(this.btnXoaUser, "btnXoaUser");
            this.btnXoaUser.Name = "btnXoaUser";
            this.btnXoaUser.Size = new System.Drawing.Size(96, 25);
            this.btnXoaUser.Location = new System.Drawing.Point(529, 456);
            this.btnXoaUser.UseVisualStyleBackColor = true;
            this.btnXoaUser.Click += new System.EventHandler(this.btnXoaUser_Click);
            // 
            // btnSuaUser
            // 
            resources.ApplyResources(this.btnSuaUser, "btnSuaUser");
            this.btnSuaUser.Name = "btnSuaUser";
            this.btnSuaUser.Size = new System.Drawing.Size(90, 25);
            this.btnSuaUser.Location = new System.Drawing.Point(433, 456);
            this.btnSuaUser.UseVisualStyleBackColor = true;
            this.btnSuaUser.Click += new System.EventHandler(this.btnSuaUser_Click);
            // 
            // btnThemUser
            // 
            resources.ApplyResources(this.btnThemUser, "btnThemUser");
            this.btnThemUser.Name = "btnThemUser";
            this.btnThemUser.Size = new System.Drawing.Size(90, 25);
            this.btnThemUser.Location = new System.Drawing.Point(335, 456);
            this.btnThemUser.UseVisualStyleBackColor = true;
            this.btnThemUser.Click += new System.EventHandler(this.btnThemUser_Click);
            // 
            // btnXoaNhomUser
            // 
            resources.ApplyResources(this.btnXoaNhomUser, "btnXoaNhomUser");
            this.btnXoaNhomUser.Name = "btnXoaNhomUser";
            this.btnXoaNhomUser.Size = new System.Drawing.Size(108, 25);
            this.btnXoaNhomUser.Location = new System.Drawing.Point(205, 456);
            this.btnXoaNhomUser.UseVisualStyleBackColor = true;
            this.btnXoaNhomUser.Click += new System.EventHandler(this.btnXoaNhomUser_Click);
            // 
            // btnSuaNhomUser
            // 
            resources.ApplyResources(this.btnSuaNhomUser, "btnSuaNhomUser");
            this.btnSuaNhomUser.Name = "btnSuaNhomUser";
            this.btnSuaNhomUser.Size = new System.Drawing.Size(93, 25);
            this.btnSuaNhomUser.Location = new System.Drawing.Point(106, 456);
            this.btnSuaNhomUser.UseVisualStyleBackColor = true;
            this.btnSuaNhomUser.Click += new System.EventHandler(this.btnSuaNhomUser_Click);
            // 
            // btnThemNhomUser
            // 
            resources.ApplyResources(this.btnThemNhomUser, "btnThemNhomUser");
            this.btnThemNhomUser.Name = "btnThemNhomUser";
            this.btnThemNhomUser.Size = new System.Drawing.Size(93, 25);
            this.btnThemNhomUser.Location = new System.Drawing.Point(8, 456);
            this.btnThemNhomUser.UseVisualStyleBackColor = true;
            this.btnThemNhomUser.Click += new System.EventHandler(this.btnThemNhomUser_Click);
            // 
            // dataGridViewNhomUser
            // 
            resources.ApplyResources(this.dataGridViewNhomUser, "dataGridViewNhomUser");
            this.dataGridViewNhomUser.AllowUserToAddRows = false;
            this.dataGridViewNhomUser.AllowUserToDeleteRows = false;
            this.dataGridViewNhomUser.AllowUserToResizeRows = false;
            this.dataGridViewNhomUser.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewNhomUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewNhomUser.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.TenNhomUser,
            this.dataGridViewTextBoxColumn5});
            this.dataGridViewNhomUser.EnableHeadersVisualStyles = false;
            this.dataGridViewNhomUser.MultiSelect = false;
            this.dataGridViewNhomUser.Name = "dataGridViewNhomUser";
            this.dataGridViewNhomUser.ReadOnly = true;
            this.dataGridViewNhomUser.RowHeadersVisible = false;
            this.dataGridViewNhomUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewNhomUser.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewNhomUser_CellClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TenNhomUser
            // 
            this.TenNhomUser.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(this.TenNhomUser, "TenNhomUser");
            this.TenNhomUser.Name = "TenNhomUser";
            this.TenNhomUser.ReadOnly = true;
            this.TenNhomUser.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(this.dataGridViewTextBoxColumn5, "dataGridViewTextBoxColumn5");
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Purple;
            this.label1.Name = "label1";
            // 
            // frmUsers
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnThemUser);
            this.Controls.Add(this.btnSuaUser);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dataGridViewUser);
            this.Controls.Add(this.btnSuaNhomUser);
            this.Controls.Add(this.btnXoaUser);
            this.Controls.Add(this.btnThemNhomUser);
            this.Controls.Add(this.btnXoaNhomUser);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dataGridViewNhomUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmUsers";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmUsers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUser)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNhomUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewUser;
        private System.Windows.Forms.Button btnThemUser;
        private System.Windows.Forms.Button btnSuaUser;
        private System.Windows.Forms.Button btnXoaUser;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnXoaNhomUser;
        private System.Windows.Forms.Button btnSuaNhomUser;
        private System.Windows.Forms.Button btnThemNhomUser;
        private System.Windows.Forms.DataGridView dataGridViewNhomUser;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenNhomUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Stt;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Logins;
        private System.Windows.Forms.DataGridViewTextBoxColumn Level;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
    }
}