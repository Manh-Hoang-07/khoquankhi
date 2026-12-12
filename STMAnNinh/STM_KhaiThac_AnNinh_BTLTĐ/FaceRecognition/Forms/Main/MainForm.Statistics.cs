using System;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Forms.Reports.Common;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Main
{
    /// <summary>Menu "Báo cáo thống kê" (cùng báo cáo thống kê của phần mềm Avigilon): số sự kiện theo kỳ / camera / biển số, kèm biểu đồ, xuất Excel / PDF / CSV.</summary>
    public partial class MainForm
    {
        /// <summary>Hiện nút theo quyền xem báo cáo và theo việc còn loại sự kiện nào bật.</summary>
        void ApplyStatisticsPermission(Models.Users.User user)
        {
            bool show = user != null && user.Has("statistics_report.view") && ReportSource.AnyEnabled();
            ShowIf(icbBCThongKe, show);
        }

        private void icbBCThongKe_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoBieuDo = false;

            bool exist = false;
            foreach (Form frm in panelBaoCao.Controls)
            {
                if (frm is StatisticsReportForm)
                {
                    frm.Show();
                    exist = true;
                }
                else frm.Hide();
            }
            if (!exist)
            {
                var f = new StatisticsReportForm();
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                panelBaoCao.Controls.Add(f);
                f.Show();
            }
        }
    }
}
