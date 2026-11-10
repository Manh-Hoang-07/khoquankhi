using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmAbout : Form
    {
        public frmAbout()
        {
            InitializeComponent();
        }

        private void frmAbout_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            lblVersion.Text = "Version " + Application.ProductVersion;
            labelInfo1.Text = StaticPool.SystemName;
            labelInfo2.Text = StaticPool.SystemDescription;

            lblLicense.Text = $"License key: {StaticPool.License}";
            //labelSystemName.Text = StaticPool.SystemName;
            //labelSystemDescription.Text = StaticPool.SystemDescription;
            labelCopyright.Text = StaticPool.copyright;
            labelBuildDate.Text = StaticPool.buildDate;
        }

    }
}