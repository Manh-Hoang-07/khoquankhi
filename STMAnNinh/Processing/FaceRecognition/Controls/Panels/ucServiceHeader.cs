using System.ComponentModel;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Controls.Panels
{
    /// <summary>Hàng tiêu đề cột của bảng service AI (Tùy chọn > Máy chủ &amp; nhận dạng), dùng lại ở mỗi tab chức năng.</summary>
    public partial class ucServiceHeader : UserControl
    {
        public ucServiceHeader()
        {
            InitializeComponent();

            // trong Designer giữ chữ tiếng Việt đã khai báo
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && StaticPool.language == "en-US")
            {
                lblColService.Text = "Service";
                lblColIP.Text = "Server IP";
                lblColPort.Text = "Port";
                lblColKey.Text = "Activation key";
                lblColPath.Text = "Program path";
            }
        }
    }
}
