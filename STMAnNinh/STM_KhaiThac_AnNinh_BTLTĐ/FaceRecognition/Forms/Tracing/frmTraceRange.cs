using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Tracing;
using STM_KhaiThac_AnNinh.Forms.Reports.Security;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Tracing
{
    /// <summary>Chọn khoảng thời gian truy vết; <see cref="OpenTrace"/> làm trọn việc từ nút bấm trên form chi tiết.</summary>
    public partial class frmTraceRange : Form
    {
        public frmTraceRange()
        {
            InitializeComponent();
            Lang.Apply(this);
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
                MessageBox.Show(this, Lang.T("Thời gian bắt đầu phải trước thời gian kết thúc."), Lang.T("Thông báo"));
                return;
            }
            DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// Hỏi khoảng thời gian, tìm các lần xuất hiện bằng <paramref name="find"/> (chạy ở luồng nền, không được đụng tới control)
        /// rồi mở màn hình hành trình.
        /// </summary>
        public static async Task OpenTrace(Form owner, Control button, DateTime eventTime, bool isPlate, Func<DateTime, DateTime, TraceResult> find)
        {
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
                    MessageBox.Show(owner, Lang.T("Không tìm thấy lần xuất hiện nào trong khoảng thời gian đã chọn."), Lang.T("Thông báo"));
                    return;
                }
                if (result.Total > result.Items.Count)
                    MessageBox.Show(owner, string.Format(Lang.T("Chỉ hiển thị {0} lần gần nhất trên tổng số {1}."), result.Items.Count, result.Total), Lang.T("Thông báo"));

                using (var track = new frmBaoCaoVuViecTracking2 { isCoBienSo = isPlate, ListDoiTuongChonTrackings = result.Items })
                    track.ShowDialog(owner);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi khi truy vết", ex);
                if (!owner.IsDisposed) MessageBox.Show(owner, Lang.T("Không truy vết được: ") + UserError.Text(ex), Lang.T("Thông báo"));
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
