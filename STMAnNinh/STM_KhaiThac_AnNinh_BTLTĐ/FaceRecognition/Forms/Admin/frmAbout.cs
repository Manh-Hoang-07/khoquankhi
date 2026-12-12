using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    public partial class frmAbout : Form
    {
        public frmAbout()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        private void frmAbout_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            lblVersion.Text = "Version " + Application.ProductVersion;
            labelInfo1.Text = StaticPool.SystemName;
            labelInfo2.Text = StaticPool.SystemDescription;

            lblLicense.Text = $"License key: {StaticPool.License}";
            labelCopyright.Text = StaticPool.copyright;
            labelBuildDate.Text = StaticPool.buildDate;
        }

    }
}