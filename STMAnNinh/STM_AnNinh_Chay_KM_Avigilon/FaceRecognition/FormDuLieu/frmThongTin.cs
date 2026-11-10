using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_AnNinh
{
    public partial class frmThongTin : Form
    {
        public frmThongTin()
        {
            InitializeComponent();
        }

        public string TieuDe
        {
            set { lblTieuDe.Text = value; }
        }

        private string thongTin = "";
        public string ThongTin
        {
            get { return thongTin; }
            set { thongTin = value; }
        }

        private int thongTinSoTien = 0;
        public int ThongTinSoTien
        {
            get { return thongTinSoTien; }
            set { thongTinSoTien = value; }
        }

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            txtThongTin.Text = thongTin;
            numThongTin.Value = thongTinSoTien;

            //if (lblTieuDe.Text.ToUpper().Contains("MỨC TIỀN"))
            //{
            //    numThongTin.Visible = true;
            //    txtThongTin.Visible = false;
            //}
            //else
            {
                numThongTin.Visible = false;
                txtThongTin.Visible = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            thongTin = txtThongTin.Text;
            thongTinSoTien = (int)numThongTin.Value;
        }

        // if a key press
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;

            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    #region ENTER: edit plate number
                    case Keys.Enter: // ấn Enter chính là kích chuột vào nút đồng ý
                        btnOK_Click(null, null);

                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        break;
                    #endregion
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        
    }
}
