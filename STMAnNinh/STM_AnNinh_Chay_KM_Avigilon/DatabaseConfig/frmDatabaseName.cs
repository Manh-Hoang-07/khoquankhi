using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DatabaseConfig
{
    public partial class frmDatabaseName : Form
    {
        public frmDatabaseName()
        {
            InitializeComponent();
        }

        private string databaseName = "";
        public string DatabaseName
        {
            get { return databaseName; }
            set { databaseName = value; }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            databaseName = txtDatabaseName.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtDatabaseName_TextChanged(object sender, EventArgs e)
        {
            btnOK.Enabled = (txtDatabaseName.Text != "");
        }

        private void frmDatabaseName_Load(object sender, EventArgs e)
        {
            txtDatabaseName.Text = databaseName;
        }
    }
}