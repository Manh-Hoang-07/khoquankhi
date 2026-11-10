using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace STM_AnNinh
{
    public partial class frmDoiTenNhom : Form
    {     
        public string DatTieuDe
        {
            set
            {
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
        }

        // form load
        private void frmTicket_Load(object sender, EventArgs e)
        {
            if (MainForm.configs.dsNhom.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                {
                    if (MainForm.configs.dsNhom[i] != "")
                        cbxNhom.Items.Add(MainForm.configs.dsNhom[i]);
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