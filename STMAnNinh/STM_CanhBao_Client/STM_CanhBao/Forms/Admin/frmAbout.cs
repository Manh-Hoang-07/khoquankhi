using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_CanhBao.Forms.Admin
{
    public partial class frmAbout : Form
    {
        public frmAbout()
        {
            InitializeComponent();
        }

        private void frmAbout_Load(object sender, EventArgs e)
        {
            lblVersion.Text = "Version: " + Application.ProductVersion;
            label4.Text = "Build Date: " + System.IO.File.GetLastWriteTime(System.Windows.Forms.Application.ExecutablePath).ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        }

    }
}
