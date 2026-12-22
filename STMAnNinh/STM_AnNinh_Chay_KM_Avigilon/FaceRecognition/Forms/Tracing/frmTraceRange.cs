using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Maps;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Tracing;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Tracing
{
    /// <summary>Chọn khoảng thời gian truy vết; <see cref="OpenTrace"/> làm trọn việc từ nút bấm trên form chi tiết.</summary>
    public partial class frmTraceRange : Form
    {
        public frmTraceRange()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "Trace";
            lblFrom.Text = "From:";
            lblTo.Text = "To:";
            btnOK.Text = "Trace";
            btnCancel.Text = "Cancel";
        }

        public DateTime From { get { return dtpFrom.Value; } }
        public DateTime To { get { return dtpTo.Value; } }

        /// <summary>Mặc định 7 ngày trước sự kiện (hoặc trước hiện tại nếu sự kiện mới hơn) đến hiện tại, để luôn gồm sự kiện đang xem.</summary>
        void SetDefaultRange(DateTime eventTime)
        {
            DateTime now = DateTime.Now;
            DateTime anchor = eventTime < now && eventTime > dtpFrom.MinDate.AddDays(7) ? eventTime : now;
            dtpTo.Value = now;
            dtpFrom.Value = anchor.Date.AddDays(-7);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (From >= To)
            {
                Message(this, ReportText.T("Thời gian bắt đầu phải trước thời gian kết thúc.", "The start time must be before the end time."));
                return;
            }
            DialogResult = DialogResult.OK;
        }

        static void Message(IWin32Window owner, string text)
        {
            MessageBox.Show(owner, text, ReportText.T("Thông báo", "Message"));
        }

        /// <summary>
        /// Hỏi khoảng thời gian, tìm các lần xuất hiện bằng <paramref name="find"/> (chạy ở luồng nền, không được đụng tới control)
        /// rồi mở màn hình hành trình. <paramref name="subject"/> là biển số hoặc tên người, hiện trên tiêu đề.
        /// </summary>
        public static async Task OpenTrace(Form owner, Control button, DateTime eventTime, string subject, Func<DateTime, DateTime, TraceResult> find)
        {
            if (MapView.UseOffline && !MapView.IsConfigured)
            {
                Message(owner, ReportText.T("Chưa cấu hình máy chủ bản đồ trong Tùy chọn nên không vẽ được hành trình.",
                                            "No map server is configured in Options, so the journey cannot be drawn."));
                return;
            }

            DateTime from, to;
            using (var range = new frmTraceRange())
            {
                range.SetDefaultRange(eventTime);
                if (range.ShowDialog(owner) != DialogResult.OK) return;
                from = range.From;
                to = range.To;
            }

            button.Enabled = false;
            owner.UseWaitCursor = true;
            try
            {
                TraceResult result = await Task.Run(() => find(from, to));
                if (owner.IsDisposed) return;
                owner.UseWaitCursor = false;

                if (result.Items.Count == 0)
                {
                    Message(owner, ReportText.T("Không tìm thấy lần xuất hiện nào trong khoảng thời gian đã chọn.",
                                                "No appearances found in the selected time range."));
                    return;
                }
                if (result.Total > result.Items.Count)
                    Message(owner, string.Format(ReportText.T("Chỉ hiển thị {0} lần gần nhất trên tổng số {1}.",
                                                              "Showing only the {0} most recent of {1} appearances."), result.Items.Count, result.Total));

                using (var journey = new frmJourney(result.Items, subject))
                    journey.ShowDialog(owner);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi khi truy vết", ex);
                if (!owner.IsDisposed) Message(owner, ReportText.T("Không truy vết được: ", "Trace failed: ") + UserError.Text(ex));
            }
            finally
            {
                if (!owner.IsDisposed)
                {
                    owner.UseWaitCursor = false;
                    button.Enabled = true;
                }
            }
        }
    }
}
