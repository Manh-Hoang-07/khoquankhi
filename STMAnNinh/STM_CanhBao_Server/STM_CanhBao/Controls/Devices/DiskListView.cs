using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Core.Common;

namespace STM_CanhBao.Controls.Devices
{
    /// <summary>Vẽ danh sách ổ đĩa của một máy vào khung đã đặt trong Designer (mỗi ổ một dòng).</summary>
    static class DiskListView
    {
        public static void Show(FlowLayoutPanel panel, List<DiskLine> lines)
        {
            if (panel.IsDisposed) return;
            if (panel.InvokeRequired)
            {
                panel.BeginInvoke(new Action(() => Show(panel, lines)));
                return;
            }
            string key = string.Join("\n", lines.Select(l => l.text + l.warning));
            if (key == panel.Tag as string) return;   // không đổi thì không vẽ lại
            panel.Tag = key;

            panel.SuspendLayout();
            foreach (Control c in panel.Controls.Cast<Control>().ToList())
                c.Dispose();
            foreach (DiskLine line in lines)
            {
                panel.Controls.Add(new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,   // dòng dài: rê chuột để xem đủ
                    Size = new Size(panel.Width - SystemInformation.VerticalScrollBarWidth - 2, panel.Font.Height + 1),
                    Margin = new Padding(0),
                    ForeColor = line.warning ? Color.Red : Color.Black,
                    Text = line.text
                });
            }
            panel.ResumeLayout(true);
            FitHeight(panel, lines.Count);
        }

        // Khung cao vừa đủ số ổ (không thấp hơn MinimumSize đặt trong Designer); các dòng bên dưới và ô máy dời theo.
        static void FitHeight(FlowLayoutPanel panel, int count)
        {
            int height = Math.Max(panel.MinimumSize.Height, count * (panel.Font.Height + 1) + 2);
            int delta = height - panel.Height;
            if (delta == 0 || panel.Parent == null) return;

            int oldBottom = panel.Bottom;
            foreach (Control c in panel.Parent.Controls)
                if (c != panel && c.Top >= oldBottom) c.Top += delta;
            panel.Height = height;
            panel.Parent.Height += delta;
        }

        /// <summary>Danh sách ổ để hiển thị; máy chạy phần mềm giám sát bản cũ không gửi danh sách thì dùng 2 dòng ổ C, D.</summary>
        public static List<DiskLine> Lines(List<DiskLine> disks, string ssd, string data)
        {
            if (disks != null && disks.Count > 0) return disks;
            return new List<DiskLine> { new DiskLine { text = ssd }, new DiskLine { text = data } };
        }
    }
}
