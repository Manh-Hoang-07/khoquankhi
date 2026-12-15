using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Forms.Reports.Common;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Main
{
    /// <summary>
    /// Menu Báo cáo: menu con bên trái (dưới nút Báo cáo) và menu xổ xuống trên thanh menu, gồm
    /// Báo cáo sự kiện, Báo cáo ảnh, Báo cáo thống kê và (nếu máy có cài) mở phần mềm Khai Thác.
    /// </summary>
    public partial class MainForm
    {
        /// <summary>Cập nhật nhãn menu báo cáo đã khai báo trong WinForms Designer.</summary>
        void UpdateReportMenuText()
        {
            string eventText = ReportText.T("Báo cáo sự kiện", "Event report");
            string imageText = ReportText.T("Báo cáo ảnh", "Image report");
            string statsText = ReportText.T("Báo cáo thống kê", "Statistics report");
            icbBC_SuKien.Text = "   " + eventText;
            icbBC_SuKien.Tag = eventText;
            miBC_SuKien.Text = eventText;
            icbBC_Anh.Text = "   " + imageText;
            icbBC_Anh.Tag = imageText;
            miBC_Anh.Text = imageText;
            icbBC_ThongKe.Text = "   " + statsText;
            icbBC_ThongKe.Tag = statsText;
            miBC_ThongKe.Text = statsText;
            string logText = ReportText.T("Nhật ký hoạt động", "Activity log");
            icbBC_NhatKy.Text = "   " + logText;
            icbBC_NhatKy.Tag = logText;
            miBC_NhatKy.Text = logText;
        }

        private void icbBC_SuKien_Click(object sender, EventArgs e) => ShowReport(sender, () => new EventReportForm());
        private void icbBC_Anh_Click(object sender, EventArgs e) => ShowReport(sender, () => new ImageReportForm());
        private void icbBC_ThongKe_Click(object sender, EventArgs e) => ShowReport(sender, () => new StatisticsReportForm());
        private void miBC_SuKien_Click(object sender, EventArgs e) => ShowReport(null, () => new EventReportForm());
        private void miBC_Anh_Click(object sender, EventArgs e) => ShowReport(null, () => new ImageReportForm());
        private void miBC_ThongKe_Click(object sender, EventArgs e) => ShowReport(null, () => new StatisticsReportForm());
        private void icbBC_NhatKy_Click(object sender, EventArgs e) => ShowReport(sender, () => new ActivityLogReportForm());
        private void miBC_NhatKy_Click(object sender, EventArgs e) => ShowReport(null, () => new ActivityLogReportForm());

        void ToggleReportMenu(object sender)
        {
            Reset();
            showSubMenu(panelSubMenuBaoCao);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);
            if (sender is IconButton)
            {
                DefaultColorForPrevButton();
                currentBtn = (IconButton)sender;
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = currentBtn.IconColor;
                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }

        Form currentReport;

        /// <summary>Hiện báo cáo ngay trong cửa sổ chính (không mở cửa sổ mới).</summary>
        void ShowReport(object sender, Func<Form> create)
        {
            try
            {
                CloseReport();
                if (sender != null) ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
                var f = create();
                currentReport = f;
                f.WindowState = FormWindowState.Normal;
                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None;
                f.Dock = DockStyle.Fill;
                f.FormClosed += (s, e) => { if (currentReport == f) { currentReport = null; panelReportHost.Visible = false; HighlightHome(); } f.Dispose(); };
                panelReportHost.Controls.Add(f);
                f.BringToFront();
                panelReportHost.Visible = true;
                panelReportHost.BringToFront();
                f.Show();
                labelTitleChildForm.Text = f.Text;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Mở báo cáo", ex);
                MessageBox.Show(this, ex.Message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void CloseReport()
        {
            if (currentReport != null && !currentReport.IsDisposed) currentReport.Close();
            currentReport = null;
            panelReportHost.Visible = false;
        }

        /// <summary>Menu Trang chủ: đóng báo cáo đang mở, quay về lưới camera.</summary>
        void icbTrangChu_Click(object sender, EventArgs e)
        {
            hideSubMenu();
            CloseReport();
            HighlightHome();
        }

        void HighlightHome()
        {
            ActivateMenuButton(icbTrangChu, StaticPool.SilverSeaColors.Color_MenuActive);
        }

        /// <summary>Hiện từng báo cáo theo quyền; user null = chưa đăng nhập.</summary>
        void ApplyReportPermissions(User user)
        {
            if (user == null)
            {
                msReport.Enabled = false;
                icbBaoCao.Enabled = false;
                if (panelSubMenuBaoCao != null) panelSubMenuBaoCao.Visible = false;
                return;
            }
            bool evPerm = user.Has("event_report.view"), imgPerm = user.Has("thumbnail_report.view");

            // tắt hết chức năng trong features.json thì 3 báo cáo không có loại nào để chọn nên ẩn đi
            bool any = ReportSource.AnyEnabled();
            bool ev = any && evPerm, img = any && imgPerm, st = any && user.Has("statistics_report.view");

            ShowIf(icbBC_SuKien, ev);
            ShowIf(icbBC_Anh, img);
            ShowIf(icbBC_ThongKe, st);
            bool lg = user.Has("system_log.view");   // nhật ký hoạt động không phụ thuộc chức năng AI đang bật
            ShowIf(icbBC_NhatKy, lg);
            FitSubMenu(panelSubMenuBaoCao);

            miBC_SuKien.Visible = ev;
            miBC_Anh.Visible = img;
            miBC_ThongKe.Visible = st;
            miBC_NhatKy.Visible = lg;

            msReport.Enabled = ev || img || st || lg;
            ShowIf(icbBaoCao, msReport.Enabled);
        }
    }
}
