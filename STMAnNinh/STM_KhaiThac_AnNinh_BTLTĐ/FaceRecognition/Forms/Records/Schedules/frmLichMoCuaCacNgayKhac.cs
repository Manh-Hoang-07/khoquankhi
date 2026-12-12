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
    public partial class frmLichMoCuaCacNgayKhac : Form
    {
        public frmLichMoCuaCacNgayKhac()
        {
            InitializeComponent();
            Lang.Apply(this);
        }



        public string TieuDe
        {
            get { return this.Text; }
            set { this.Text = value; }
        }

        public bool Thu2
        {
            get { return chkThu2.Checked; }
            set {
                chkThu2.Checked = value;
                chkThu2.Enabled = false;
            }
        }
        public bool Thu3
        {
            get { return chkThu3.Checked; }
            set
            {
                chkThu3.Checked = value;
                chkThu3.Enabled = false;
            }
        }
        public bool Thu4
        {
            get { return chkThu4.Checked; }
            set
            {
                chkThu4.Checked = value;
                chkThu4.Enabled = false;
            }
        }
        public bool Thu5
        {
            get { return chkThu5.Checked; }
            set
            {
                chkThu5.Checked = value;
                chkThu5.Enabled = false;
            }
        }
        public bool Thu6
        {
            get { return chkThu6.Checked; }
            set
            {
                chkThu6.Checked = value;
                chkThu6.Enabled = false;
            }
        }
        public bool Thu7
        {
            get { return chkThu7.Checked; }
            set
            {
                chkThu7.Checked = value;
                chkThu7.Enabled = false;
            }
        }
        public bool ChuNhat
        {
            get { return chkChuNhat.Checked; }
            set
            {
                chkChuNhat.Checked = value;
                chkChuNhat.Enabled = false;
            }
        }

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
                  
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            
        }        
    }
}
