using System;
using System.Windows.Forms;

namespace STM_AnNinh.Forms.Records.Schedules
{
    public partial class frmLichMoCua : Form
    {
        private DateTime ngayGioFrom = DateTime.Now;
        private DateTime ngayGioTo = DateTime.Now;

        public frmLichMoCua()
        {
            InitializeComponent();
        }



        public DateTime NgayGioFrom
        {
            get { return ngayGioFrom; }
            set { ngayGioFrom = value; }
        }

        public DateTime NgayGioTo
        {
            get { return ngayGioTo; }
            set { ngayGioTo = value; }
        }

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            dtpTimeFrom.Value = ngayGioFrom;
            dtpTimeTo.Value = ngayGioTo;           
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            ngayGioFrom = dtpTimeFrom.Value;
            ngayGioTo = dtpTimeTo.Value;
        }        
    }
}
