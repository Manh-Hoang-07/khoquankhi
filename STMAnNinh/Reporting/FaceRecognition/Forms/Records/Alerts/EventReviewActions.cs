using System;
using System.Collections.Generic;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Records.Alerts
{
    /// <summary>Hai thao tác "Xử lý" và "Ghi chú" dùng chung cho các báo cáo sự kiện, báo cáo ảnh và form chi tiết.</summary>
    internal static class EventReviewActions
    {
        /// <summary>Chọn nội dung xử lý rồi lưu cho các sự kiện. saved được gọi với từng sự kiện lưu được.</summary>
        public static bool Handle(IWin32Window owner, IList<ReviewTarget> targets, Action<ReviewTarget, ReviewState> saved)
        {
            if (targets.Count == 0 || !Allowed(owner)) return false;
            string choice;
            using (var dlg = new frmXacNhanXuLyCanhBao())
            {
                if (dlg.ShowDialog(owner) != DialogResult.OK) return false;
                choice = dlg.LyDo;
            }
            if (string.IsNullOrEmpty(choice)) return false;

            bool skip = choice == "Bỏ qua" || choice == "Skip";
            var state = new ReviewState { Status = skip ? 2 : 1, Reviewer = AccessManager.currentUser.Name, Note = skip ? null : choice };
            int failed = 0;
            foreach (var t in targets)
            {
                if (!EventReview.Review(t, state)) failed++;
                else if (saved != null) saved(t, state);
            }
            return Finish(owner, failed, targets.Count);
        }

        /// <summary>Nhập ghi chú; một sự kiện thì hiện sẵn ghi chú đang có.</summary>
        public static bool EditNote(IWin32Window owner, IList<ReviewTarget> targets, Action<ReviewTarget, string> saved)
        {
            if (targets.Count == 0 || !Allowed(owner)) return false;
            string current = "";
            if (targets.Count == 1)
            {
                var state = EventReview.Load(targets[0]);
                if (state == null)
                {
                    Warn(owner, ReportText.T("Không đọc được sự kiện này.", "Could not read this event."));
                    return false;
                }
                current = state.Note ?? "";
            }

            string note;
            using (var dlg = new EventNoteForm(targets.Count))
            {
                dlg.Note = current;
                if (dlg.ShowDialog(owner) != DialogResult.OK) return false;
                note = dlg.Note.Trim();
            }

            int failed = 0;
            foreach (var t in targets)
            {
                if (!EventReview.SaveNote(t, note)) failed++;
                else if (saved != null) saved(t, note);
            }
            return Finish(owner, failed, targets.Count);
        }

        static bool Allowed(IWin32Window owner)
        {
            if (AccessManager.currentUser != null && AccessManager.currentUser.Has("event_report.update")) return true;
            Warn(owner, ReportText.T("Tài khoản của bạn không được quyền thao tác này", "Your account is not authorized to do this"));
            return false;
        }

        /// <summary>Báo số sự kiện không lưu được; trả về true nếu có ít nhất một sự kiện đã lưu.</summary>
        static bool Finish(IWin32Window owner, int failed, int total)
        {
            if (failed > 0)
                Warn(owner, string.Format(ReportText.T("Không lưu được {0}/{1} sự kiện.", "Could not save {0}/{1} events."), failed, total));
            return failed < total;
        }

        static void Warn(IWin32Window owner, string message)
        {
            MessageBox.Show(owner, message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
