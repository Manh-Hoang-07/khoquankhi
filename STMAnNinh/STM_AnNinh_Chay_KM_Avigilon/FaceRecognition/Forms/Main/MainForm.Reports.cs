using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Forms.Reports;
using STM_AnNinh.Models.Users;

namespace STM_AnNinh.Forms.Main
{
    /// <summary>
    /// Menu Báo cáo: menu con bên trái (dưới nút Báo cáo) và menu xổ xuống trên thanh menu, gồm
    /// Báo cáo sự kiện, Báo cáo ảnh, Báo cáo thống kê và (nếu máy có cài) mở phần mềm Khai Thác.
    /// </summary>
    public partial class MainForm
    {
        Panel panelSubMenuBaoCao;
        IconButton icbBC_SuKien, icbBC_Anh, icbBC_ThongKe, icbBC_KhaiThac;
        ToolStripMenuItem miBC_SuKien, miBC_Anh, miBC_ThongKe, miBC_KhaiThac;

        /// <summary>Tạo menu báo cáo (gọi một lần sau InitializeComponent).</summary>
        void InitReportMenu()
        {
            panelSubMenuBaoCao = new Panel
            {
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(51, 51, 51),
                Visible = false,
            };
            // panel Dock=Top xếp theo thứ tự ngược: thêm rồi đặt ngay trước nút Báo cáo để nằm ngay dưới nút
            icbBC_KhaiThac = SubMenuButton(ReportText.T("Mở phần mềm Khai Thác", "Open Khai Thac"), IconChar.UpRightFromSquare, (s, e) => OpenKhaiThac());
            icbBC_ThongKe = SubMenuButton(ReportText.T("Báo cáo thống kê", "Statistics report"), IconChar.ChartColumn, (s, e) => ShowReport(s, () => new StatisticsReportForm()));
            icbBC_Anh = SubMenuButton(ReportText.T("Báo cáo ảnh", "Image report"), IconChar.Images, (s, e) => ShowReport(s, () => new ImageReportForm()));
            icbBC_SuKien = SubMenuButton(ReportText.T("Báo cáo sự kiện", "Event report"), IconChar.ListUl, (s, e) => ShowReport(s, () => new EventReportForm()));
            panelSubMenuBaoCao.Controls.AddRange(new Control[] { icbBC_KhaiThac, icbBC_ThongKe, icbBC_Anh, icbBC_SuKien });
            panelMenu.Controls.Add(panelSubMenuBaoCao);
            panelMenu.Controls.SetChildIndex(panelSubMenuBaoCao, panelMenu.Controls.GetChildIndex(icbBaoCao));
            FitSubMenu(panelSubMenuBaoCao);

            // menu trên: Báo cáo ▸ các mục (thay cho bấm thẳng mở Khai Thác)
            msReport.Click -= msReport_Click;
            miBC_SuKien = new ToolStripMenuItem(icbBC_SuKien.Text.Trim(), null, (s, e) => ShowReport(null, () => new EventReportForm()));
            miBC_Anh = new ToolStripMenuItem(icbBC_Anh.Text.Trim(), null, (s, e) => ShowReport(null, () => new ImageReportForm()));
            miBC_ThongKe = new ToolStripMenuItem(icbBC_ThongKe.Text.Trim(), null, (s, e) => ShowReport(null, () => new StatisticsReportForm()));
            miBC_KhaiThac = new ToolStripMenuItem(icbBC_KhaiThac.Text.Trim(), null, (s, e) => OpenKhaiThac());
            msReport.DropDownItems.AddRange(new ToolStripItem[] { miBC_SuKien, miBC_Anh, miBC_ThongKe, new ToolStripSeparator(), miBC_KhaiThac });
        }

        IconButton SubMenuButton(string text, IconChar icon, EventHandler click)
        {
            var b = new IconButton
            {
                Text = "   " + text,
                Tag = text,
                Dock = DockStyle.Top,
                Size = new Size(230, 40),
                BackColor = Color.FromArgb(51, 51, 51),
                ForeColor = Color.White,
                Font = new Font("Arial", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                IconChar = icon,
                IconColor = Color.White,
                IconFont = IconFont.Auto,
                IconSize = 20,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Padding = new Padding(15, 0, 0, 0),
                UseVisualStyleBackColor = false,
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += click;
            return b;
        }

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

        void ShowReport(object sender, Func<Form> create)
        {
            try
            {
                if (sender != null) ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
                using (var f = create()) f.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Mở báo cáo: " + ex);
                MessageBox.Show(this, ex.Message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void OpenKhaiThac()
        {
            msReport_Click(null, EventArgs.Empty);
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
            bool kt = (evPerm || imgPerm || user.Has("log_report.view")) && TimPhanMemKhaiThac() != null;

            // tắt hết chức năng trong features.json thì 3 báo cáo không có loại nào để chọn nên ẩn đi
            bool any = ReportSource.AnyEnabled();
            bool ev = any && evPerm, img = any && imgPerm, st = any && user.Has("statistics_report.view");

            ShowIf(icbBC_SuKien, ev);
            ShowIf(icbBC_Anh, img);
            ShowIf(icbBC_ThongKe, st);
            ShowIf(icbBC_KhaiThac, kt);
            FitSubMenu(panelSubMenuBaoCao);

            miBC_SuKien.Visible = ev;
            miBC_Anh.Visible = img;
            miBC_ThongKe.Visible = st;
            miBC_KhaiThac.Visible = kt;
            msReport.DropDownItems[3].Visible = kt && (ev || img || st);

            msReport.Enabled = ev || img || st || kt;
            ShowIf(icbBaoCao, msReport.Enabled);
        }
    }
}
