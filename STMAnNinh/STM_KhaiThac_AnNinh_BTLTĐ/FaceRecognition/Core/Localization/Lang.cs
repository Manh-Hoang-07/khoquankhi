using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh
{
    /// <summary>
    /// Dịch chữ giao diện sang tiếng Anh. Bảng dịch nằm ở Core/Localization/en.tsv (mỗi dòng: tiếng Việt, tab, tiếng Anh).
    /// Chuỗi viết trong code: Lang.T("..."). Chữ đặt trong Designer / resx: Lang.Apply(this) sau InitializeComponent().
    /// Chuỗi chưa có trong bảng thì giữ nguyên tiếng Việt.
    /// </summary>
    public static class Lang
    {
        const string ResourceName = "STM_KhaiThac_AnNinh.Core.Localization.en.tsv";

        // các ô chọn mà chữ trong danh sách được code đem so với dữ liệu trong CSDL: không dịch
        static readonly HashSet<string> dataComboBoxes = new HashSet<string> { "cbxLichMoCua", "cbxNhom" };

        static Dictionary<string, string> english;

        public static string T(string vi)
        {
            if (string.IsNullOrEmpty(vi) || !ReportText.En) return vi;
            if (english == null) english = Load();

            // khoảng trắng đầu / cuối (nối chuỗi, thụt lề chữ trên nút menu) giữ nguyên
            string key = vi.Trim();
            string translated;
            if (key.Length == 0 || !english.TryGetValue(key, out translated)) return vi;
            int start = vi.IndexOf(key, StringComparison.Ordinal);
            return vi.Substring(0, start) + translated + vi.Substring(start + key.Length);
        }

        /// <summary>Dịch chữ của form / control và mọi thứ bên trong. Không đụng tới ô nhập liệu và dữ liệu trên lưới.</summary>
        public static void Apply(Control root)
        {
            if (root == null || !ReportText.En) return;

            if (root is ComboBox) { Items((ComboBox)root); return; }
            // ô chỉ đọc được dùng như nhãn (tọa độ, tên điểm giám sát) thì dịch; ô nhập liệu giữ nguyên
            var textBox = root as TextBoxBase;
            if (textBox != null) { if (textBox.ReadOnly) textBox.Text = T(textBox.Text); return; }
            if (root is DateTimePicker || root is UpDownBase) return;
            var grid = root as DataGridView;
            if (grid != null)
            {
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    column.HeaderText = T(column.HeaderText);
                    column.ToolTipText = T(column.ToolTipText);
                    var button = column as DataGridViewButtonColumn;
                    if (button != null) button.Text = T(button.Text);
                    var link = column as DataGridViewLinkColumn;
                    if (link != null) link.Text = T(link.Text);
                }
                return;
            }

            string text = root.Text;
            string translated = T(text);
            if (translated != text) root.Text = translated;

            var toolStrip = root as ToolStrip;
            if (toolStrip != null) Items(toolStrip.Items);
            if (root.ContextMenuStrip != null) Items(root.ContextMenuStrip.Items);
            foreach (Control child in root.Controls) Apply(child);
        }

        static void Items(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                item.Text = T(item.Text);
                item.ToolTipText = T(item.ToolTipText);
                var dropDown = item as ToolStripDropDownItem;
                if (dropDown != null) Items(dropDown.DropDownItems);
            }
        }

        static void Items(ComboBox comboBox)
        {
            if (dataComboBoxes.Contains(comboBox.Name) || comboBox.DataSource != null) return;
            int selected = comboBox.SelectedIndex;
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                var item = comboBox.Items[i] as string;
                if (item != null) comboBox.Items[i] = T(item);
            }
            if (selected >= 0) comboBox.SelectedIndex = selected;
        }

        static Dictionary<string, string> Load()
        {
            var map = new Dictionary<string, string>();
            using (Stream stream = typeof(Lang).Assembly.GetManifestResourceStream(ResourceName))
            using (var reader = new StreamReader(stream))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int tab = line.IndexOf('\t');
                    if (tab > 0) map[Unescape(line.Substring(0, tab))] = Unescape(line.Substring(tab + 1));
                }
            }
            return map;
        }

        static string Unescape(string value)
        {
            return value.Replace("\\n", "\n").Replace("\\\"", "\"").Replace("\\\\", "\\");
        }
    }
}
