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
using Microsoft.SqlServer.Management.Common;

namespace DatabaseConfig
{
    public partial class frmExecuteQuery : Form
    {
        public frmExecuteQuery()
        {
            InitializeComponent();
        }

        private Database sqlDatabase = null;
        public Database SQLDatabase
        {
            set { sqlDatabase = value; }
        }

        private void frmExecuteQuyery_Load(object sender, EventArgs e)
        {
            if (sqlDatabase != null)
                lblDatabase.Text = sqlDatabase.Name;
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            txtMessage.Text = "";
            if (txtQuery.Text != "")
            {
                try
                {
                    if (sqlDatabase != null)
                    {
                        sqlDatabase.ExecuteNonQuery(txtQuery.Text);
                        MessageBox.Show("Run query command successfull!", "Message");
                        txtMessage.Text = "Successfull!";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Run query command fail!", "Message");
                    txtMessage.Text = ex.ToString();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtQuery.Text = "";
            txtMessage.Text = "";
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            openFileDialog.Filter = "SQL scrip file|*.sql";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = openFileDialog.FileName;

                FileInfo file = new FileInfo(fileName);
                txtQuery.Text = file.OpenText().ReadToEnd();
            }
        }

        private void txtQuery_TextChanged(object sender, EventArgs e)
        {
            btnClear.Enabled = (txtQuery.Text != "" || txtMessage.Text != "");
        }
    }
}