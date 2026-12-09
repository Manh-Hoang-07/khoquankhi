using System;
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Forms.Reports;

namespace STM_KhaiThac_AnNinh.Forms.Main
{
    /// <summary>Menu "Báo cáo thống kê" (cùng báo cáo thống kê của phần mềm Avigilon): số sự kiện theo kỳ / camera / biển số, kèm biểu đồ, xuất Excel / PDF / CSV.</summary>
    public partial class MainForm
    {
        IconButton icbBCThongKe;

        /// <summary>Tạo nút báo cáo thống kê trong menu con Báo cáo (gọi một lần sau InitializeComponent).</summary>
        void InitStatisticsMenu()
        {
            // theo kiểu của các nút menu con hiện có (lấy mẫu từ nút báo cáo biển số)
            icbBCThongKe = new IconButton
            {
                Name = "icbBCThongKe",
                Text = StaticPool.language != "en-US" ? "   Báo cáo thống kê" : "   Statistics report",
                Tag = "Statistics report",
                Dock = icbBSAnh.Dock,
                Size = icbBSAnh.Size,
                BackColor = icbBSAnh.BackColor,
                ForeColor = Color.White,
                Font = icbBSAnh.Font,
                FlatStyle = icbBSAnh.FlatStyle,
                IconChar = IconChar.ChartColumn,
                IconColor = Color.White,
                IconFont = IconFont.Auto,
                IconSize = 20,
                ImageAlign = icbBSAnh.ImageAlign,
                TextAlign = icbBSAnh.TextAlign,
                TextImageRelation = icbBSAnh.TextImageRelation,
                Padding = icbBSAnh.Padding,
                UseVisualStyleBackColor = false,
                Visible = false,
            };
            icbBCThongKe.FlatAppearance.BorderSize = 0;
            icbBCThongKe.Click += icbBCThongKe_Click;
            panelSubMenuBaoCao.Controls.Add(icbBCThongKe);
            panelSubMenuBaoCao.Controls.SetChildIndex(icbBCThongKe, 0);   // dưới cùng của nhóm
        }

        /// <summary>Hiện nút theo quyền xem báo cáo và theo việc còn loại sự kiện nào bật.</summary>
        void ApplyStatisticsPermission(Models.Users.User user)
        {
            bool show = user != null && user.Has("event_report.view") && ReportSource.AnyEnabled();
            ShowIf(icbBCThongKe, show);
        }

        private void icbBCThongKe_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.isDangChayBaoCaoCapNhat = false;
            AppState.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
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
