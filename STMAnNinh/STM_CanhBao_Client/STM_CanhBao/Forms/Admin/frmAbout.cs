using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_CanhBao.Core.Common;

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
            // dòng nào có key trong about.txt thì hiện (kể cả giá trị rỗng), thiếu key thì ẩn dòng đó
            lblVersion.Visible = StaticPool.coVersion;
            if (lblVersion.Visible) lblVersion.Text = "Version: " + StaticPool.Version;

            label1.Visible = StaticPool.coSystemName;
            if (label1.Visible) label1.Text = StaticPool.SystemName;

            label7.Visible = StaticPool.coSystemDescription;
            if (label7.Visible) label7.Text = StaticPool.SystemDescription;

            label2.Visible = StaticPool.coCopyright;
            if (label2.Visible) label2.Text = StaticPool.Copyright;

            label4.Visible = StaticPool.coBuildDate;
            if (label4.Visible) label4.Text = "Build Date: " + StaticPool.BuildDate;

            label3.Visible = StaticPool.coRights;
            if (label3.Visible) label3.Text = StaticPool.Rights;

            label5.Visible = StaticPool.coSupport;
            if (label5.Visible) label5.Text = StaticPool.Support;

            label6.Visible = StaticPool.coCompany;
            if (label6.Visible) label6.Text = StaticPool.Company;

            labelLicensePeriod.Visible = StaticPool.coLicensePeriod;
            if (labelLicensePeriod.Visible) labelLicensePeriod.Text = StaticPool.LicensePeriod;

            label8.Visible = StaticPool.coLicenseInfo || StaticPool.coLicenseKey;
            if (label8.Visible)
            {
                if (StaticPool.coLicenseInfo) label8.Text = StaticPool.LicenseInfo;
                else label8.Text = "BẢN QUYỀN: " + StaticPool.LicenseKey;
            }
        }
    }
}
