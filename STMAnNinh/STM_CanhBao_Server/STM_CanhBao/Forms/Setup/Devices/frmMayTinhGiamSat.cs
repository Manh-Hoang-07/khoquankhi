using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_CanhBao.Models.Domain;

namespace STM_CanhBao.Forms.Setup.Devices
{
    public partial class frmMayTinhGiamSat : Form
    {
        public frmMayTinhGiamSat()
        {
            InitializeComponent();
        }

        // id
        private MayTinhObject mayTinhGS = new MayTinhObject();
        public MayTinhObject MayTinhGS
        {
            get { return mayTinhGS; }
            set { mayTinhGS = value; }
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            numMaSo.Value = mayTinhGS.MaSo;
            txtTenMayTinh.Text = mayTinhGS.TenMayTinh;
            txtIPMayTinh.Text = mayTinhGS.IPMayTinh;         
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            mayTinhGS.MaSo = (int)numMaSo.Value;
            mayTinhGS.TenMayTinh = txtTenMayTinh.Text;
            mayTinhGS.IPMayTinh = txtIPMayTinh.Text;
            
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
