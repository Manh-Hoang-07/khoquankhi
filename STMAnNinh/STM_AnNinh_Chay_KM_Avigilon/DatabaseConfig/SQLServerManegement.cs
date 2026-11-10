using System;
using System.Collections.Specialized;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using Microsoft.SqlServer.Management.Smo;
//using Microsoft.SqlServer.Management.Common;

namespace DatabaseConfig
{
    public partial class SQLServerManegement : Form
    {
        public SQLServerManegement()
        {
            InitializeComponent();
        }

        private Server sqlServer = null;
        public Server SQLServer
        {
            set { sqlServer = value; }
        }

        private void SQLServerManegement_Load(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                lblSQLServer.Text = sqlServer.Name + "( " + sqlServer.Information.VersionString + " )";

                BuidSQLServerTreeView(sqlServer);
            }
        }

        private void BuidSQLServerTreeView(Server sqlServer)
        {
            treeView.Nodes.Clear();
            // create server node
            TreeNode serverNode = new TreeNode(sqlServer.Name, 0, 0);
            treeView.Nodes.Add(serverNode);
            // create database node
            TreeNode databaseFolderNode = new TreeNode("Databases", 1, 1);
            treeView.Nodes.Add(databaseFolderNode);
            foreach (Database database in sqlServer.Databases)
            {
                TreeNode databaseNode = new TreeNode(database.Name, 2, 2);
                databaseFolderNode.Nodes.Add(databaseNode);
            }
            databaseFolderNode.Expand();
            // create login node
            //TreeNode loginFolderNode = new TreeNode("Logins", 3, 3);
            //treeView.Nodes.Add(loginFolderNode);
            //foreach (Login login in sqlServer.Logins)
            //{
            //    TreeNode loginNode = new TreeNode(login.Name, 4, 4);
            //    loginFolderNode.Nodes.Add(loginNode);
            //}
            //loginFolderNode.Expand();
        }

        private void treeView_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            treeView.SelectedNode = e.Node;
            UpdateState();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            UpdateState();
        }

        private void UpdateState()
        {
            btnAttach.Enabled = false;
            btnDetach.Enabled = false;
            btnBackup.Enabled = false;
            btnRestore.Enabled = false;
            btnDeleteDatabase.Enabled = false;
            btnCreateNewLogin.Enabled = false;
            btnDeleteLogin.Enabled = false;

            miAttach.Enabled = false;
            miDetach.Enabled = false;
            miBackup.Enabled = false;
            miRestore.Enabled = false;
            miDeleteDatabase.Enabled = false;
            miCreateNewLogin.Enabled = false;
            miDeleteLogin.Enabled = false;
            miExecuteQuery.Enabled = false;
            //
            TreeNode currentNode = treeView.SelectedNode;
            switch (currentNode.ImageIndex)
            {
                case 0:
                    {
                        btnAttach.Enabled = true;
                        btnRestore.Enabled = true;
                        btnCreateNewLogin.Enabled = true;
                        miAttach.Enabled = true;
                        miRestore.Enabled = true;
                        miCreateNewLogin.Enabled = true;
                        break;
                    }
                case 1:
                    {
                        btnAttach.Enabled = true;
                        btnRestore.Enabled = true;
                        miAttach.Enabled = true;
                        miRestore.Enabled = true;
                        break;
                    }
                case 2:
                    {
                        btnDetach.Enabled = true;
                        btnBackup.Enabled = true;
                        btnDeleteDatabase.Enabled = true;
                        miDetach.Enabled = true;
                        miBackup.Enabled = true;
                        miDeleteDatabase.Enabled = true;
                        miExecuteQuery.Enabled = true;
                        break;
                    }
                case 3:
                    {
                        btnCreateNewLogin.Enabled = true;
                        miCreateNewLogin.Enabled = true;
                        break;
                    }
                case 4:
                    {
                        btnDeleteLogin.Enabled = true;
                        miDeleteLogin.Enabled = true;
                        break;
                    }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                openFileDialog.Filter = "Database File|*.mdf";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = openFileDialog.FileName;
                    string logfile = fileName.Substring(0, fileName.LastIndexOf(@".")) + "_log.LDF";
                    try
                    {
                        // Get Database name
                        string databaseName = fileName.Substring(fileName.LastIndexOf(@"\") + 1);
                        databaseName = databaseName.Remove(databaseName.LastIndexOf("."));

                        if (MessageBox.Show("Bạn có muốn đặt lại tên Cơ sở Dữ liệu không ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            frmDatabaseName frm = new frmDatabaseName();
                            frm.DatabaseName = databaseName;
                            if (frm.ShowDialog() == DialogResult.OK)
                                databaseName = frm.DatabaseName;
                        }

                        // Attach database
                        if (!sqlServer.Databases.Contains(databaseName))
                        {
                            StringCollection stringCollection = new StringCollection();
                            stringCollection.Add(fileName);
                            stringCollection.Add(logfile);
                            sqlServer.AttachDatabase(databaseName, stringCollection, AttachOptions.RebuildLog);
                            MessageBox.Show("Đã Attach Cơ sở dữ liệu '" + databaseName + "' vào SQL Server ' " + sqlServer.Name + " '.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            BuidSQLServerTreeView(sqlServer);
                        }
                        else
                        {
                            MessageBox.Show("Đã tồn tại Cơ sở dữ liệu '" + databaseName + "' trong SQL Server '" + sqlServer.Name + "'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fail to attach database!" + "\n" + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void btnDetach_Click(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                try
                {
                    string databaseName = treeView.SelectedNode.Text;

                    if (sqlServer.Databases.Contains(databaseName))
                    {
                        if (MessageBox.Show("Bạn có muốn Detach Cơ sở dữ liệu " + databaseName + " ra khỏi SQL Server không ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            sqlServer.DetachDatabase(databaseName, true);
                            MessageBox.Show("Đã Detach Cơ sở dữ liệu '" + databaseName + "' trong SQL Server ' " + sqlServer.Name + " '.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            BuidSQLServerTreeView(sqlServer);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fail to detach database!" + "\n" + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                try
                {
                    string databaseName = treeView.SelectedNode.Text;

                    if (sqlServer.Databases.Contains(databaseName))
                    {
                        saveFileDialog.FileName = databaseName + ".bak";
                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            Backup backup = new Backup();
                            backup.Initialize = true;
                            backup.Action = BackupActionType.Database;
                            backup.Devices.AddDevice(saveFileDialog.FileName, DeviceType.File);
                            backup.Database = databaseName;
                            backup.PercentComplete += new PercentCompleteEventHandler(backup_PercentComplete);
                            backup.SqlBackup(sqlServer);
                            MessageBox.Show("Đã Backup Cơ sở dữ liệu '" + databaseName + "' trong SQL Server ' " + sqlServer.Name + " '.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            labelPercent.Text = "";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fail to backup database!" + "\n" + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void backup_PercentComplete(object sender, PercentCompleteEventArgs e)
        {
            labelPercent.Text = e.Percent + "%";
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                try
                {
                    openFileDialog.Filter = "Backup File|*.bak";
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string fileName = openFileDialog.FileName;

                        // Get Database name
                        string databaseName = fileName.Substring(fileName.LastIndexOf(@"\") + 1);
                        databaseName = databaseName.Remove(databaseName.LastIndexOf("."));
                        if (MessageBox.Show("Bạn có muốn đặt lại tên Cơ sở Dữ liệu không ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            frmDatabaseName frm = new frmDatabaseName();
                            frm.DatabaseName = databaseName;
                            if (frm.ShowDialog() == DialogResult.OK)
                                databaseName = frm.DatabaseName;
                        }

                        Database currentDatabase = sqlServer.Databases[databaseName];
                        if (currentDatabase != null)
                            sqlServer.KillAllProcesses(databaseName);

                        // Restore database
                        string dataFileLocation = fileName.Substring(0, fileName.LastIndexOf(@"\") + 1) + databaseName + ".mdf";
                        string logFileLocation = fileName.Substring(0, fileName.LastIndexOf(@"\") + 1) + databaseName + "_log.ldf";

                        //
                        Restore restore = new Restore();
                        restore.ReplaceDatabase = true;
                        restore.Action = RestoreActionType.Database;
                        restore.Devices.AddDevice(openFileDialog.FileName, DeviceType.File);
                        restore.Database = databaseName;
                        restore.RelocateFiles.Add(new RelocateFile(databaseName, dataFileLocation));
                        restore.RelocateFiles.Add(new RelocateFile(databaseName + "_log", logFileLocation));
                        restore.PercentCompleteNotification = 10;
                        restore.PercentComplete += new PercentCompleteEventHandler(restore_PercentComplete);
                        restore.SqlRestore(sqlServer);
                        MessageBox.Show("Đã Restore Cơ sở dữ liệu '" + databaseName + "' vào trong SQL Server ' " + sqlServer.Name + " '.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        currentDatabase = sqlServer.Databases[databaseName];
                        if(currentDatabase != null)
                            currentDatabase.SetOnline();
                        BuidSQLServerTreeView(sqlServer);
                        labelPercent.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fail to restore database!" + "\n" + ex.ToString());
                }
            }
        }

        private void restore_PercentComplete(object sender, PercentCompleteEventArgs e)
        {
            labelPercent.Text = e.Percent + "%";
        }

        private void btnCreateNewLogin_Click(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                try
                {
                    frmNewLogin frm = new frmNewLogin();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (!sqlServer.Logins.Contains(frm.Login))
                        {
                            Login login = new Login(sqlServer, frm.Login);
                            login.LoginType = LoginType.SqlLogin;
                            login.Create(frm.Password);
                            login.AddToRole("sysadmin");
                            MessageBox.Show("Đã tạo Login '" + login.Name + "' trong SQL Server ' " + sqlServer.Name + " '.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            BuidSQLServerTreeView(sqlServer);
                        }
                        else
                            MessageBox.Show("Đã tồn tại Login '" + frm.Login + "' trong SQL Server '" + sqlServer.Name + "'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fail to create new login!" + "\n" + ex.ToString());
                }
            }
        }

        private void btnDeleteLogin_Click(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                try
                {
                    string loginName = treeView.SelectedNode.Text;
                    sqlServer.Logins[loginName].Drop();
                    MessageBox.Show("Đã xóa Login '" + loginName + "' trong SQL Server ' " + sqlServer.Name + " '.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BuidSQLServerTreeView(sqlServer);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fail to delete login!" + "\n" + ex.ToString());
                }
            }
        }

        private void btnDeleteDB_Click(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                try
                {
                    string databaseName = treeView.SelectedNode.Text;
                    if (sqlServer.Databases.Contains(databaseName))
                    {
                        sqlServer.KillAllProcesses(databaseName);
                        sqlServer.KillDatabase(databaseName);
                    }
                    MessageBox.Show("Đã xóa Cơ sở dữ liệu '" + databaseName + "' trong SQL Server ' " + sqlServer.Name + " '.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BuidSQLServerTreeView(sqlServer);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fail to delete database!" + "\n" + ex.ToString());
                }
            }
        }

        private void miExecuteQuery_Click(object sender, EventArgs e)
        {
            if (sqlServer != null)
            {
                string databaseName = treeView.SelectedNode.Text;
                Database database = sqlServer.Databases[databaseName];
                if (databaseName != null)
                {
                    frmExecuteQuery frm = new frmExecuteQuery();
                    frm.SQLDatabase = database;
                    frm.ShowDialog();
                }
            }
        }
    }
}