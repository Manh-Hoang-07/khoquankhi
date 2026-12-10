using System;
using System.Drawing;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Controls.Reports
{
    /// <summary>Thanh trạng thái + phân trang ở cuối form báo cáo.</summary>
    public partial class ReportPager : UserControl
    {
        /// <summary>Người dùng chuyển sang trang (đánh số từ 1).</summary>
        public event EventHandler<int> PageRequested;

        bool updating;

        public int PageSize { get; set; }
        public int Page { get; private set; }
        public long Total { get; private set; }
        public int PageCount { get { return Total <= 0 ? 1 : (int)Math.Min(int.MaxValue, (Total + PageSize - 1) / PageSize); } }

        public ReportPager() : this(100)
        {
        }

        public ReportPager(int pageSize)
        {
            InitializeComponent();
            Lang.Apply(this);
            PageSize = pageSize;
            Page = 1;
            if (ReportText.En) lblPage.Text = "Page";
            Set(0, 1);
        }

        void btnFirst_Click(object sender, EventArgs e) { Go(1); }
        void btnPrev_Click(object sender, EventArgs e) { Go(Page - 1); }
        void btnNext_Click(object sender, EventArgs e) { Go(Page + 1); }
        void btnLast_Click(object sender, EventArgs e) { Go(PageCount); }
        void numPage_ValueChanged(object sender, EventArgs e) { if (!updating) Go((int)numPage.Value); }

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
