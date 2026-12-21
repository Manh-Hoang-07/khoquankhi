using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Help
{
    /// <summary>
    /// Hướng dẫn sử dụng: mục lục bên trái, nội dung HTML bên phải.
    /// Nội dung nằm ở thư mục Help\&lt;ngôn ngữ&gt; cạnh file chạy; mỗi thư mục có toc.txt
    /// (mỗi dòng: cấp|tên file|tiêu đề). Chưa có bản dịch thì dùng bản tiếng Việt.
    /// </summary>
    public partial class HelpForm : Form
    {
        private const string DefaultLanguage = "vi";
        private string helpFolder;

        public HelpForm()
        {
            InitializeComponent();
            Text = StaticPool.language == "en-US" ? "User guide" : "Hướng dẫn sử dụng";
        }

        /// <summary>Mở hướng dẫn, tùy chọn nhảy tới một trang (ví dụ "tuy-chon.html").</summary>
        public string StartPage { get; set; }

        private void HelpForm_Load(object sender, EventArgs e)
        {
            helpFolder = FindHelpFolder();
            if (helpFolder == null)
            {
                MessageBox.Show(StaticPool.language == "en-US"
                    ? "The user guide files were not found."
                    : "Không tìm thấy tệp hướng dẫn sử dụng.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            LoadToc();
            SelectStartTopic();
        }

        // Help\<ngôn ngữ>, không có thì Help\vi
        private string FindHelpFolder()
        {
            string root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Help");
            foreach (string lang in new[] { StaticPool.language, DefaultLanguage })
            {
                if (string.IsNullOrEmpty(lang)) continue;
                string folder = Path.Combine(root, lang);
                if (File.Exists(Path.Combine(folder, "toc.txt"))) return folder;
            }
            return null;
        }

        private void LoadToc()
        {
            tvTopics.BeginUpdate();
            tvTopics.Nodes.Clear();
            var parents = new Dictionary<int, TreeNode>();

            foreach (string line in File.ReadAllLines(Path.Combine(helpFolder, "toc.txt"), System.Text.Encoding.UTF8))
            {
                string[] parts = line.Split('|');
                int level;
                if (parts.Length < 3 || !int.TryParse(parts[0], out level)) continue;

                var node = new TreeNode(parts[2].Trim()) { Tag = parts[1].Trim() };
                if (level > 0 && parents.ContainsKey(level - 1)) parents[level - 1].Nodes.Add(node);
                else tvTopics.Nodes.Add(node);
                parents[level] = node;
            }

            tvTopics.ExpandAll();
            tvTopics.EndUpdate();
        }

        private void SelectStartTopic()
        {
            TreeNode target = FindNode(tvTopics.Nodes, StartPage);
            if (target == null && tvTopics.Nodes.Count > 0) target = tvTopics.Nodes[0];
            if (target != null) tvTopics.SelectedNode = target;
        }

        private static TreeNode FindNode(TreeNodeCollection nodes, string page)
        {
            if (string.IsNullOrEmpty(page)) return null;
            foreach (TreeNode node in nodes)
            {
                if (string.Equals(node.Tag as string, page, StringComparison.OrdinalIgnoreCase)) return node;
                TreeNode child = FindNode(node.Nodes, page);
                if (child != null) return child;
            }
            return null;
        }

        private void tvTopics_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string page = e.Node.Tag as string;
            if (string.IsNullOrEmpty(page)) return;
            string path = Path.Combine(helpFolder, page);
            if (File.Exists(path)) wbContent.Navigate(path);
        }
    }
}
