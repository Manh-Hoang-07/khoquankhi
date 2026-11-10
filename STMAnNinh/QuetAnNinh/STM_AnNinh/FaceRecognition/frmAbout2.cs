using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace STM_AnNinh
{
    public partial class frmAbout2 : Form
    {
        public frmAbout2()
        {
            InitializeComponent();
        }

        private void frmAbout_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            lblVersion.Text = "Version " + Application.ProductVersion;
            //if (File.Exists("key.lic"))
            //{
            //    string license = File.ReadAllText("key.lic");
            //    if (license != "" && license.Length > 10)
            //        lblKey.Text = license;
            //}
            //labelSystemName.Text = StaticPool.SystemName;
            //labelSystemDescription.Text = StaticPool.SystemDescription;
            labelCopyright.Text = StaticPool.copyright;
            labelBuildDate.Text = StaticPool.buildDate;
            labelInfo1.Text = StaticPool.SystemName;
            labelInfo2.Text = StaticPool.SystemDescription;

            lblLicense.Text = $"License key: {StaticPool.License}";
        }

    }
}