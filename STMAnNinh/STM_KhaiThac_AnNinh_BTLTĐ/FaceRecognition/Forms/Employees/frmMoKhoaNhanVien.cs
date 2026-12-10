using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SilverSea.AccessControl;

namespace STM_KhaiThac_AnNinh.Forms.Employees
{
    public partial class frmMoKhoaNhanVien : Form
    {
        public bool IsKhoaNhanVien
        {
            get { return radKhoaTheThang.Checked; }
        }
        public string DatTieuDe
        {
            set
            {
                this.Text = value;
            }
        }

        public frmMoKhoaNhanVien()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        // form load
        private void frmTicket_Load(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
          
        }



        private void frmTicket_FormClosing(object sender, FormClosingEventArgs e)
        {

        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}