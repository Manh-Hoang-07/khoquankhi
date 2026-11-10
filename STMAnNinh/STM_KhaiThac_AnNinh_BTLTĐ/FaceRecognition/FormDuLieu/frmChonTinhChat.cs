using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmChonTinhChat : Form
    {
        public frmChonTinhChat()
        {
            InitializeComponent();
        }

        public int KhauTrang
        {
            get { return cbxKhauTrang.SelectedIndex; }
            set { cbxKhauTrang.SelectedIndex = value; }
        }
        public int RauRia
        {
            get { return cbxRauRia.SelectedIndex; }
            set { cbxRauRia.SelectedIndex = value; }
        }
        public int Kinh
        {
            get { return cbxKinh.SelectedIndex; }
            set { cbxKinh.SelectedIndex = value; }
        }
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
        
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
           
        }

    }
}
