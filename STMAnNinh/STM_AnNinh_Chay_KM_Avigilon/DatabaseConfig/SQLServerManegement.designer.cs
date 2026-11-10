namespace DatabaseConfig
{
    partial class SQLServerManegement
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SQLServerManegement));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblSQLServer = new System.Windows.Forms.Label();
            this.treeView = new System.Windows.Forms.TreeView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miAttach = new System.Windows.Forms.ToolStripMenuItem();
            this.miDetach = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.miBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.miRestore = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.miDeleteDatabase = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.miExecuteQuery = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.miCreateNewLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.miDeleteLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnDeleteDatabase = new System.Windows.Forms.Button();
            this.labelPercent = new System.Windows.Forms.Label();
            this.btnDeleteLogin = new System.Windows.Forms.Button();
            this.btnCreateNewLogin = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnDetach = new System.Windows.Forms.Button();
            this.btnAttach = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.lblSQLServer);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(927, 68);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DatabaseConfig.Properties.Resources.database;
            this.pictureBox1.Location = new System.Drawing.Point(13, 6);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(66, 58);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // lblSQLServer
            // 
            this.lblSQLServer.AutoSize = true;
            this.lblSQLServer.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSQLServer.Location = new System.Drawing.Point(94, 21);
            this.lblSQLServer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSQLServer.Name = "lblSQLServer";
            this.lblSQLServer.Size = new System.Drawing.Size(132, 25);
            this.lblSQLServer.TabIndex = 0;
            this.lblSQLServer.Text = "SQL Server";
            // 
            // treeView
            // 
            this.treeView.ContextMenuStrip = this.contextMenuStrip1;
            this.treeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeView.ImageIndex = 0;
            this.treeView.ImageList = this.imageList1;
            this.treeView.Location = new System.Drawing.Point(0, 68);
            this.treeView.Margin = new System.Windows.Forms.Padding(4);
            this.treeView.Name = "treeView";
            this.treeView.SelectedImageIndex = 0;
            this.treeView.Size = new System.Drawing.Size(927, 418);
            this.treeView.TabIndex = 1;
            this.treeView.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView_NodeMouseClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miAttach,
            this.miDetach,
            this.toolStripSeparator3,
            this.miBackup,
            this.miRestore,
            this.toolStripSeparator2,
            this.miDeleteDatabase,
            this.toolStripSeparator1,
            this.miExecuteQuery,
            this.toolStripSeparator4,
            this.miCreateNewLogin,
            this.miDeleteLogin});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(177, 204);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // miAttach
            // 
            this.miAttach.Name = "miAttach";
            this.miAttach.Size = new System.Drawing.Size(176, 22);
            this.miAttach.Text = "Attach Database ...";
            this.miAttach.Click += new System.EventHandler(this.btnAttach_Click);
            // 
            // miDetach
            // 
            this.miDetach.Name = "miDetach";
            this.miDetach.Size = new System.Drawing.Size(176, 22);
            this.miDetach.Text = "Detach Database";
            this.miDetach.Click += new System.EventHandler(this.btnDetach_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(173, 6);
            // 
            // miBackup
            // 
            this.miBackup.Name = "miBackup";
            this.miBackup.Size = new System.Drawing.Size(176, 22);
            this.miBackup.Text = "Backup Database ...";
            this.miBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // miRestore
            // 
            this.miRestore.Name = "miRestore";
            this.miRestore.Size = new System.Drawing.Size(176, 22);
            this.miRestore.Text = "Restore Database ...";
            this.miRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(173, 6);
            // 
            // miDeleteDatabase
            // 
            this.miDeleteDatabase.Name = "miDeleteDatabase";
            this.miDeleteDatabase.Size = new System.Drawing.Size(176, 22);
            this.miDeleteDatabase.Text = "Delete Database";
            this.miDeleteDatabase.Click += new System.EventHandler(this.btnDeleteDB_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(173, 6);
            // 
            // miExecuteQuery
            // 
            this.miExecuteQuery.Name = "miExecuteQuery";
            this.miExecuteQuery.Size = new System.Drawing.Size(176, 22);
            this.miExecuteQuery.Text = "Execute Query";
            this.miExecuteQuery.Click += new System.EventHandler(this.miExecuteQuery_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(173, 6);
            // 
            // miCreateNewLogin
            // 
            this.miCreateNewLogin.Name = "miCreateNewLogin";
            this.miCreateNewLogin.Size = new System.Drawing.Size(176, 22);
            this.miCreateNewLogin.Text = "Create new Login";
            this.miCreateNewLogin.Click += new System.EventHandler(this.btnCreateNewLogin_Click);
            // 
            // miDeleteLogin
            // 
            this.miDeleteLogin.Name = "miDeleteLogin";
            this.miDeleteLogin.Size = new System.Drawing.Size(176, 22);
            this.miDeleteLogin.Text = "Delete Login";
            this.miDeleteLogin.Click += new System.EventHandler(this.btnDeleteLogin_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "sql.ICO");
            this.imageList1.Images.SetKeyName(1, "folder.png");
            this.imageList1.Images.SetKeyName(2, "4577.ico");
            this.imageList1.Images.SetKeyName(3, "folder.png");
            this.imageList1.Images.SetKeyName(4, "users.ico");
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.btnDeleteDatabase);
            this.panel2.Controls.Add(this.labelPercent);
            this.panel2.Controls.Add(this.btnDeleteLogin);
            this.panel2.Controls.Add(this.btnCreateNewLogin);
            this.panel2.Controls.Add(this.btnRestore);
            this.panel2.Controls.Add(this.btnBackup);
            this.panel2.Controls.Add(this.btnDetach);
            this.panel2.Controls.Add(this.btnAttach);
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 486);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(927, 54);
            this.panel2.TabIndex = 2;
            // 
            // btnDeleteDatabase
            // 
            this.btnDeleteDatabase.Enabled = false;
            this.btnDeleteDatabase.Location = new System.Drawing.Point(416, 13);
            this.btnDeleteDatabase.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteDatabase.Name = "btnDeleteDatabase";
            this.btnDeleteDatabase.Size = new System.Drawing.Size(94, 28);
            this.btnDeleteDatabase.TabIndex = 4;
            this.btnDeleteDatabase.Text = "Delete DB";
            this.btnDeleteDatabase.UseVisualStyleBackColor = true;
            this.btnDeleteDatabase.Click += new System.EventHandler(this.btnDeleteDB_Click);
            // 
            // labelPercent
            // 
            this.labelPercent.AutoSize = true;
            this.labelPercent.Location = new System.Drawing.Point(718, 19);
            this.labelPercent.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPercent.Name = "labelPercent";
            this.labelPercent.Size = new System.Drawing.Size(57, 15);
            this.labelPercent.TabIndex = 7;
            this.labelPercent.Text = "PERCENT";
            // 
            // btnDeleteLogin
            // 
            this.btnDeleteLogin.Enabled = false;
            this.btnDeleteLogin.Location = new System.Drawing.Point(617, 13);
            this.btnDeleteLogin.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteLogin.Name = "btnDeleteLogin";
            this.btnDeleteLogin.Size = new System.Drawing.Size(94, 28);
            this.btnDeleteLogin.TabIndex = 6;
            this.btnDeleteLogin.Text = "Delete Login";
            this.btnDeleteLogin.UseVisualStyleBackColor = true;
            this.btnDeleteLogin.Visible = false;
            this.btnDeleteLogin.Click += new System.EventHandler(this.btnDeleteLogin_Click);
            // 
            // btnCreateNewLogin
            // 
            this.btnCreateNewLogin.Enabled = false;
            this.btnCreateNewLogin.Location = new System.Drawing.Point(517, 13);
            this.btnCreateNewLogin.Margin = new System.Windows.Forms.Padding(4);
            this.btnCreateNewLogin.Name = "btnCreateNewLogin";
            this.btnCreateNewLogin.Size = new System.Drawing.Size(94, 28);
            this.btnCreateNewLogin.TabIndex = 5;
            this.btnCreateNewLogin.Text = "Create Login";
            this.btnCreateNewLogin.UseVisualStyleBackColor = true;
            this.btnCreateNewLogin.Visible = false;
            this.btnCreateNewLogin.Click += new System.EventHandler(this.btnCreateNewLogin_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.Enabled = false;
            this.btnRestore.Location = new System.Drawing.Point(315, 13);
            this.btnRestore.Margin = new System.Windows.Forms.Padding(4);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(94, 28);
            this.btnRestore.TabIndex = 3;
            this.btnRestore.Text = "Restore ...";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnBackup
            // 
            this.btnBackup.Enabled = false;
            this.btnBackup.Location = new System.Drawing.Point(214, 13);
            this.btnBackup.Margin = new System.Windows.Forms.Padding(4);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(94, 28);
            this.btnBackup.TabIndex = 2;
            this.btnBackup.Text = "Backup ...";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // btnDetach
            // 
            this.btnDetach.Enabled = false;
            this.btnDetach.Location = new System.Drawing.Point(115, 13);
            this.btnDetach.Margin = new System.Windows.Forms.Padding(4);
            this.btnDetach.Name = "btnDetach";
            this.btnDetach.Size = new System.Drawing.Size(94, 28);
            this.btnDetach.TabIndex = 1;
            this.btnDetach.Text = "Detach DB";
            this.btnDetach.UseVisualStyleBackColor = true;
            this.btnDetach.Click += new System.EventHandler(this.btnDetach_Click);
            // 
            // btnAttach
            // 
            this.btnAttach.Location = new System.Drawing.Point(14, 13);
            this.btnAttach.Margin = new System.Windows.Forms.Padding(4);
            this.btnAttach.Name = "btnAttach";
            this.btnAttach.Size = new System.Drawing.Size(94, 28);
            this.btnAttach.TabIndex = 0;
            this.btnAttach.Text = "Attach ...";
            this.btnAttach.UseVisualStyleBackColor = true;
            this.btnAttach.Click += new System.EventHandler(this.btnAttach_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(820, 11);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(94, 28);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Đóng";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "SQL Database File|*.mdf";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "Backup File|*.bak";
            // 
            // SQLServerManegement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.ClientSize = new System.Drawing.Size(927, 540);
            this.Controls.Add(this.treeView);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SQLServerManegement";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SQL Server Manegement";
            this.Load += new System.EventHandler(this.SQLServerManegement_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSQLServer;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TreeView treeView;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnDetach;
        private System.Windows.Forms.Button btnAttach;
        private System.Windows.Forms.Button btnDeleteLogin;
        private System.Windows.Forms.Button btnCreateNewLogin;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miAttach;
        private System.Windows.Forms.ToolStripMenuItem miDetach;
        private System.Windows.Forms.ToolStripMenuItem miBackup;
        private System.Windows.Forms.ToolStripMenuItem miRestore;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem miCreateNewLogin;
        private System.Windows.Forms.ToolStripMenuItem miDeleteLogin;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.Label labelPercent;
        private System.Windows.Forms.Button btnDeleteDatabase;
        private System.Windows.Forms.ToolStripMenuItem miDeleteDatabase;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem miExecuteQuery;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    }
}