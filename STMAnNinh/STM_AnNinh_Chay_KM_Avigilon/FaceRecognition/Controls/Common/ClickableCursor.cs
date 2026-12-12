using System;
using System.Windows.Forms;

namespace STM_AnNinh.Controls.Common
{
    /// <summary>Đổi con trỏ chuột thành bàn tay khi rê vào ô sự kiện đã có ảnh (báo cho người dùng biết nhấp đúp để xem chi tiết).</summary>
    public static class ClickableCursor
    {
        /// <summary>Gắn vào ô và mọi control con. hasContent trả về true khi ô đang có ảnh để mở chi tiết.</summary>
        public static void Attach(Control root, Func<bool> hasContent)
        {
            Hook(root, hasContent);
        }

        static void Hook(Control c, Func<bool> hasContent)
        {
            c.MouseEnter += (s, e) => ((Control)s).Cursor = hasContent() ? Cursors.Hand : Cursors.Default;
            foreach (Control child in c.Controls) Hook(child, hasContent);
        }
    }
}
