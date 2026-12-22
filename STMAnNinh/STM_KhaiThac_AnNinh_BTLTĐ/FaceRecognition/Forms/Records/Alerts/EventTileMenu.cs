using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Reports;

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
            SetMenu(tile);
        }

        void SetMenu(Control control)
        {
            control.ContextMenuStrip = menu;
            foreach (Control child in control.Controls) SetMenu(child);
        }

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
