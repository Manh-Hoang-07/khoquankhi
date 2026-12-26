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
            string key = panel.Width + "\n" + string.Join("\n", lines.Select(l => l.text + l.warning));
            if (key == panel.Tag as string) return;   // không đổi thì không vẽ lại
            panel.Tag = key;

            panel.SuspendLayout();
            foreach (Control c in panel.Controls.Cast<Control>().ToList())
                c.Dispose();
            int rowHeight = panel.Font.Height + 1;
            int nameWidth = panel.MinimumSize.Width * 94 / 252;   // cùng cột với các nhãn đặt trong Designer
            foreach (DiskLine line in lines)
            {
                CardText.Disk(line.text, out string name, out string value);
                Color color = line.warning ? Color.Red : Color.Black;
                var row = new Panel { Size = new Size(panel.Width - 2, rowHeight), Margin = new Padding(0) };
                row.Controls.Add(Cell(name, 0, nameWidth, rowHeight, color));
                row.Controls.Add(Cell(value, nameWidth, row.Width - nameWidth, rowHeight, color));
                panel.Controls.Add(row);
            }
            panel.ResumeLayout(true);
            FitHeight(panel, lines.Count);
        }

        static Label Cell(string text, int left, int width, int height, Color color)
        {
            return new Label
            {
                AutoSize = false,
                AutoEllipsis = true,   // dòng dài: rê chuột để xem đủ
                UseMnemonic = false,
                Location = new Point(left, 0),
                Size = new Size(width, height),
                ForeColor = color,
                Text = text
            };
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

    /// <summary>Tách một dòng trạng thái thành phần nhãn và phần giá trị; không có giá trị thì "-".</summary>
    static class CardText
    {
        public const string Empty = "-";

        // "CPU - 91%" → "91%"; "CPU ..." → "-"
        public static string Value(string line)
        {
            int i = (line ?? "").IndexOf(" - ", StringComparison.Ordinal);
            string value = i < 0 ? "" : line.Substring(i + 3).Trim();
            return value.Length > 0 ? value : Empty;
        }

        // "<tên> đang chạy" / "<tên> đang dừng"; chỉ có tên thì trạng thái là "-"
        public static void Software(string line, out string name, out string status)
        {
            name = (line ?? "").Trim();
            status = Empty;
            foreach (string s in new[] { "đang chạy", "đang dừng" })
            {
                if (!name.EndsWith(s, StringComparison.Ordinal)) continue;
                status = s;
                name = name.Substring(0, name.Length - s.Length).Trim();
                break;
            }
            if (name.Length == 0) name = Empty;
        }

        // "C: 10/20 GB", "Đĩa 0 (D: E:): Tốt - model", "SSD (C) - 10/20 GB", "DATA (D) ..."
        public static void Disk(string line, out string name, out string value)
        {
            string text = (line ?? "").TrimStart();
            int cut = -1, skip = 0;
            if (text.EndsWith("...", StringComparison.Ordinal))
                text = text.TrimEnd('.', ' ');
            else if (text.Length >= 2 && text[1] == ':')
                cut = 2;
            else if (text.StartsWith("SSD ", StringComparison.Ordinal) || text.StartsWith("DATA ", StringComparison.Ordinal))
            {
                cut = text.IndexOf(" - ", StringComparison.Ordinal);
                skip = 3;
            }
            else
            {
                int bracket = text.IndexOf("): ", StringComparison.Ordinal);
                cut = bracket >= 0 ? bracket + 1 : text.IndexOf(": ", StringComparison.Ordinal);
                skip = 2;
            }

            name = cut < 0 ? text : text.Substring(0, cut);
            value = cut < 0 ? "" : text.Substring(cut + skip).Trim();
            if (name.Length == 0) name = Empty;
            if (value.Length == 0) value = Empty;
        }
    }
}
