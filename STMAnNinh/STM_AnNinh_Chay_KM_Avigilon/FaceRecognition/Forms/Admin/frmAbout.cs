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

            // dòng nào có key trong about.txt thì hiện (kể cả giá trị rỗng), thiếu key thì ẩn dòng đó
            lblVersion.Visible = StaticPool.coVersion;
            if (lblVersion.Visible) lblVersion.Text = "Version " + StaticPool.Version;

            labelInfo1.Visible = StaticPool.coSystemName;
            if (labelInfo1.Visible) labelInfo1.Text = StaticPool.SystemName;

            labelInfo2.Visible = StaticPool.coSystemDescription;
            if (labelInfo2.Visible) labelInfo2.Text = StaticPool.SystemDescription;

            labelCopyright.Visible = StaticPool.coCopyright;
            if (labelCopyright.Visible) labelCopyright.Text = StaticPool.copyright;

            label2.Visible = StaticPool.coMadeIn;
            if (label2.Visible) label2.Text = StaticPool.MadeIn;

            labelBuildDate.Visible = StaticPool.coBuildDate;
            if (labelBuildDate.Visible) labelBuildDate.Text = "Build Date: " + StaticPool.BuildDate;

            lblLicense.Visible = StaticPool.coLicenseInfo || StaticPool.coLicense;
            if (lblLicense.Visible)
            {
                if (StaticPool.coLicenseInfo) lblLicense.Text = StaticPool.LicenseInfo;
                else lblLicense.Text = "License key: " + StaticPool.License;
            }

            lblLicensePeriod.Visible = StaticPool.coLicensePeriod;
            if (lblLicensePeriod.Visible) lblLicensePeriod.Text = StaticPool.LicensePeriod;
        }
    }
}
