using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Forms.Records.Alerts
{
    /// <summary>Nhập ghi chú cho một hoặc nhiều sự kiện.</summary>
    public partial class EventNoteForm : Form
    {
        public EventNoteForm() : this(1)
        {
        }

        public EventNoteForm(int eventCount)
        {
            InitializeComponent();
            txtNote.MaxLength = EventReview.NoteMaxLength;
            if (ReportText.En)
            {
                Text = "Note";
                lblHint.Text = "Note";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }
            if (eventCount > 1)
                lblHint.Text = string.Format(ReportText.T("Ghi chú cho {0} sự kiện (ghi đè ghi chú cũ)", "Note for {0} events (replaces existing notes)"), eventCount);
        }

        public string Note
        {
            get { return txtNote.Text; }
            set { txtNote.Text = value; }
        }
    }
}
