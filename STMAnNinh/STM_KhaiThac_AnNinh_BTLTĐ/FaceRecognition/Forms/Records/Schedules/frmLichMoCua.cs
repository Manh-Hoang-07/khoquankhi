using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh.Forms.Records.Schedules
{
    public partial class frmLichMoCua : Form
    {
        public frmLichMoCua()
        {
            InitializeComponent();
            Lang.Apply(this);
        }



        private DateTime ngayGioFrom = DateTime.Now;
        public DateTime NgayGioFrom
        {
            get { return ngayGioFrom; }
            set { ngayGioFrom = value; }
        }

        private DateTime ngayGioTo = DateTime.Now;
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
