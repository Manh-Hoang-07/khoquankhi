using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Forms.Main;

namespace STM_KhaiThac_AnNinh.Forms.Records.Alerts
{
    /// <summary>Menu chuột phải "Xử lý", "Ghi chú" trên các ô ảnh của báo cáo ảnh (menu khai báo trong Designer của form).</summary>
    internal sealed class EventTileMenu
    {
        readonly ContextMenuStrip menu;
        // ô ảnh bị hủy khi sang trang thì mục tương ứng tự được giải phóng
        readonly ConditionalWeakTable<Control, ReviewTarget> targets = new ConditionalWeakTable<Control, ReviewTarget>();

        /// <summary>saved nhận câu báo đã lưu để form hiện lên (ô ảnh không có chỗ hiện trạng thái).</summary>
        public EventTileMenu(IWin32Window owner, ContextMenuStrip menu, ToolStripItem handle, ToolStripItem note, Action<string> saved)
        {
            this.menu = menu;
            if (ReportText.En)
            {
                handle.Text = "Confirm handling";
                note.Text = "Note...";
            }
            handle.Click += (s, e) =>
            {
                ReviewTarget t = Current();
                if (t != null && EventReviewActions.Handle(owner, new[] { t }, null))
                    saved(ReportText.T("Đã lưu xử lý sự kiện", "Handling saved"));
            };
            note.Click += (s, e) =>
            {
                ReviewTarget t = Current();
                if (t != null && EventReviewActions.EditNote(owner, new[] { t }, null))
                    saved(ReportText.T("Đã lưu ghi chú", "Note saved"));
            };
        }

        /// <summary>Gắn menu cho ô ảnh và mọi control con của nó.</summary>
        public void Attach(Control tile, ReviewTarget target)
        {
            targets.Add(tile, target);
            SetMenu(tile, tile);
        }

        void SetMenu(Control control, Control tile)
        {
            control.ContextMenuStrip = menu;
            control.MouseDown += (s, e) => Select(tile);
            foreach (Control child in control.Controls) SetMenu(child, tile);
        }

        #region Xóa tạm, khôi phục

        // Bấm vào một ô ảnh để chọn (viền xanh), Ctrl+Delete để xóa tạm; đang xem danh sách xóa tạm thì chuột phải > Khôi phục.
        ScrollableControl panel;
        Control selected;
        Func<bool> viewingDeleted;
        Func<Control, ReviewTarget, bool, bool> save;
        Action reload;
        string what;

        /// <summary>what: tên loại sự kiện ghi nhật ký; save(ô ảnh, sự kiện, xóa hay khôi phục) trả về false nếu không lưu được.</summary>
        public void EnableTempDelete(ScrollableControl panel, ToolStripItem restore, string what,
            Func<bool> viewingDeleted, Func<Control, ReviewTarget, bool, bool> save, Action reload)
        {
            this.panel = panel;
            this.what = what;
            this.viewingDeleted = viewingDeleted;
            this.save = save;
            this.reload = reload;
            if (ReportText.En) restore.Text = "Restore";
            menu.Opening += (s, e) => restore.Visible = viewingDeleted();
            restore.Click += (s, e) => { if (viewingDeleted()) Change(false); };
            panel.Paint += (s, e) =>
            {
                if (selected == null || selected.IsDisposed || selected.Parent != panel) return;
                using (var pen = new Pen(Color.DodgerBlue, 3))
                    e.Graphics.DrawRectangle(pen, Rectangle.Inflate(selected.Bounds, 2, 2));
            };
            panel.Scroll += (s, e) => panel.Invalidate();
        }

        /// <summary>Ctrl+Delete: xóa tạm ô ảnh đang chọn. false = không có gì để làm (chưa chọn, đang xem danh sách xóa tạm...).</summary>
        public bool DeleteSelected()
        {
            if (panel == null || !panel.ContainsFocus || viewingDeleted() || selected == null || selected.IsDisposed) return false;
            Change(true);
            return true;
        }

        void Select(Control tile)
        {
            if (panel == null) return;
            selected = tile;
            tile.Focus();
            panel.Invalidate();
        }

        void Change(bool delete)
        {
            Control tile = selected;
            ReviewTarget target;
            if (tile == null || tile.IsDisposed || !targets.TryGetValue(tile, out target)) return;
            if (!PermissionGuard.Demand("event_report.delete")) return;

            frmQuestion frm = new frmQuestion();
            frm.Message = delete
                ? ReportText.T("Xóa tạm bản ghi này? Có thể khôi phục lại ở mục \"Xóa tạm\".", "Temporarily delete this record? It can be restored from \"Temporarily deleted\".")
                : ReportText.T("Khôi phục bản ghi này?", "Restore this record?");
            if (frm.ShowDialog() != DialogResult.OK) return;

            if (!save(tile, target, delete))
            {
                MessageBox.Show(ReportText.T("Không lưu được bản ghi. Vui lòng thử lại.", "Could not save the record. Please try again."),
                    StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ActivityLog.Record("report", delete ? "event.delete" : "event.restore",
                (delete ? "Xóa tạm 1 " : "Khôi phục 1 ") + what, permission: "event_report.delete");
            selected = null;
            reload();
        }

        #endregion

        ReviewTarget Current()
        {
            for (Control c = menu.SourceControl; c != null; c = c.Parent)
            {
                ReviewTarget t;
                if (targets.TryGetValue(c, out t)) return t;
            }
            return null;
        }
    }
}
