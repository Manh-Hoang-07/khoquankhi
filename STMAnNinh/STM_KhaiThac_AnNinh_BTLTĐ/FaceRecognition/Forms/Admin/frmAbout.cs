using System;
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

            // dòng nào có key trong about.txt thì hiện (kể cả giá trị rỗng), thiếu key thì ẩn dòng đó.
            // Tọa độ theo template chuẩn: cột x=232, bắt đầu y=112, bước 23px.
            // Form 600x320; khi số dòng hiện nhiều hơn thì bước giãn co lại đều cho vừa
            // phần thân, không tràn xuống footer.
            int nextY = 112;
            const int standardStep = 23;
            int footerTop = panelFooter.Top - 8;
            int visible = 0;
            Label[] rows = { labelCopyright, label2, lblVersion, labelBuildDate, lblLicense, lblLicensePeriod, lblSupport, lblRights, lblCompany };
            foreach (Label l in rows) if (l.Visible) visible++;
            int step = standardStep;
            if (visible > 1)
            {
                int maxStep = (footerTop - nextY) / (visible - 1);
                if (maxStep < step) step = maxStep;
            }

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
                else lblLicense.Text = "BẢN QUYỀN: " + StaticPool.License;
            }

            lblLicensePeriod.Visible = StaticPool.coLicensePeriod;
            if (lblLicensePeriod.Visible) lblLicensePeriod.Text = StaticPool.LicensePeriod;

            lblSupport.Visible = StaticPool.coSupport;
            if (lblSupport.Visible) lblSupport.Text = StaticPool.Support;

            lblRights.Visible = StaticPool.coRights;
            if (lblRights.Visible) lblRights.Text = StaticPool.Rights;

            lblCompany.Visible = StaticPool.coCompany;
            if (lblCompany.Visible) lblCompany.Text = StaticPool.Company;

            // xếp theo thứ tự chuẩn; dòng ẩn không chiếm chỗ
            foreach (Label l in rows)
            {
                if (!l.Visible) continue;
                l.Location = new System.Drawing.Point(232, nextY);
                nextY += step;
            }
        }
    }
}