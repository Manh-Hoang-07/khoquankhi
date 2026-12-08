using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Controls.Reports
{
    /// <summary>Thanh trạng thái + phân trang ở cuối form báo cáo.</summary>
    public class ReportPager : UserControl
    {
        /// <summary>Người dùng chuyển sang trang (đánh số từ 1).</summary>
        public event EventHandler<int> PageRequested;

        readonly Label lblStatus = new Label { AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        readonly Button btnFirst = ReportUi.Button("«", 34);
        readonly Button btnPrev = ReportUi.Button("‹", 34);
        readonly NumericUpDown numPage = new NumericUpDown { Width = 70, Minimum = 1, Maximum = 1, Margin = new Padding(3, 3, 3, 0) };
        readonly Label lblPages = new Label { AutoSize = true, Margin = new Padding(0, 7, 6, 0) };
        readonly Button btnNext = ReportUi.Button("›", 34);
        readonly Button btnLast = ReportUi.Button("»", 34);
        bool updating;

        public int PageSize { get; set; }
        public int Page { get; private set; }
        public long Total { get; private set; }
        public int PageCount { get { return Total <= 0 ? 1 : (int)Math.Min(int.MaxValue, (Total + PageSize - 1) / PageSize); } }

        public ReportPager(int pageSize)
        {
            PageSize = pageSize;
            Page = 1;
            Dock = DockStyle.Bottom;
            Height = 36;
            Padding = new Padding(8, 3, 8, 3);
            Font = ReportUi.NormalFont;
            BackColor = Color.FromArgb(245, 245, 245);

            var nav = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
            nav.Controls.Add(btnFirst);
            nav.Controls.Add(btnPrev);
            nav.Controls.Add(new Label { Text = ReportText.T("Trang", "Page"), AutoSize = true, Margin = new Padding(6, 7, 0, 0) });
            nav.Controls.Add(numPage);
            nav.Controls.Add(lblPages);
            nav.Controls.Add(btnNext);
            nav.Controls.Add(btnLast);
            Controls.Add(lblStatus);
            Controls.Add(nav);

            btnFirst.Click += (s, e) => Go(1);
            btnPrev.Click += (s, e) => Go(Page - 1);
            btnNext.Click += (s, e) => Go(Page + 1);
            btnLast.Click += (s, e) => Go(PageCount);
            numPage.ValueChanged += (s, e) => { if (!updating) Go((int)numPage.Value); };
            Set(0, 1);
        }

        public string Status { set { lblStatus.Text = value; } }

        /// <summary>Cập nhật tổng số và trang hiện tại (không bắn sự kiện).</summary>
        public void Set(long total, int page)
        {
            Total = total;
            Page = Math.Max(1, Math.Min(page, PageCount));
            updating = true;
            numPage.Maximum = PageCount;
            numPage.Value = Page;
            updating = false;
            lblPages.Text = "/ " + PageCount.ToString("#,##0", ReportText.Vi);
            btnFirst.Enabled = btnPrev.Enabled = Page > 1;
            btnNext.Enabled = btnLast.Enabled = Page < PageCount;
        }

        public bool NavigationEnabled
        {
            set
            {
                numPage.Enabled = value;
                if (!value) btnFirst.Enabled = btnPrev.Enabled = btnNext.Enabled = btnLast.Enabled = false;
                else Set(Total, Page);
            }
        }

        void Go(int page)
        {
            page = Math.Max(1, Math.Min(page, PageCount));
            if (page == Page) return;   // trang đang hiển thị: không tải lại
            PageRequested?.Invoke(this, page);
        }
    }
}
