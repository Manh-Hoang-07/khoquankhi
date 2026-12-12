using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SilverSea.AccessControl;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Records.Sites
{
    public partial class frmDoiTenNhom : Form
    {     
        public string DatTieuDe
        {
            set
            {
                this.Text = value;
            }
        }
        public string TenNhomCu
        {
            set
            {
                lblTenNhomHienTai.Text = value;
            }
        }
        private string tenNhomMoi = "";
        public string TenNhomMoi
        {
            get { return tenNhomMoi; }
            set
            {
                tenNhomMoi = value;
            }
        }



        public frmDoiTenNhom()
        {
            InitializeComponent();
            Lang.Apply(this);


        }


        // form load
        private void frmTicket_Load(object sender, EventArgs e)
        {
            if (AppState.configs.dsNhom.Count > 0)
            {
                for (int i = 0; i < AppState.configs.dsNhom.Count; i++)
                {
                    if (AppState.configs.dsNhom[i] != "")
                        cbxNhom.Items.Add(AppState.configs.dsNhom[i]);
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            tenNhomMoi = cbxNhom.Text;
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