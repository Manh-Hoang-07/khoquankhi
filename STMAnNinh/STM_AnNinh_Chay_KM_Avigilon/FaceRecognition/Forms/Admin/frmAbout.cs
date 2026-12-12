using System;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Admin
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

            labelCopyright.Text = StaticPool.copyright;
            labelBuildDate.Text = StaticPool.buildDate;
            labelInfo1.Text = StaticPool.SystemName;
            labelInfo2.Text = StaticPool.SystemDescription;

            lblLicense.Text = $"License key: {StaticPool.License}";
        }
    }
}
