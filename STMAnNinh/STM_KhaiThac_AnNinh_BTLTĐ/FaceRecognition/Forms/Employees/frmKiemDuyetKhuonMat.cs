using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh.Forms.Employees
{
    public partial class frmKiemDuyetKhuonMat : Form
    {
        public frmKiemDuyetKhuonMat()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        private int kiemDuyetKM = 0;
        public int KiemDuyetKM
        {
            get { return kiemDuyetKM; }
            set { kiemDuyetKM = value; }
        }
   
        public string LyDoKiemDuyet
        {
            get { return cbxLyDoSai.Text; }
            set { cbxLyDoSai.Text = value; }
        }
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            if (kiemDuyetKM <= 1)
            {
                radNhanDangDung.Checked = true;
                radNhanDangSai.Checked = false;
                radKhongNDDuoc.Checked = false;
                label9.Visible = cbxLyDoSai.Visible = false;
            }
            else if (kiemDuyetKM == 2)
            {
                radNhanDangDung.Checked = false;
                radNhanDangSai.Checked = true;
                radKhongNDDuoc.Checked = false;
                label9.Visible = cbxLyDoSai.Visible = true;
            }
            else if (kiemDuyetKM == 3)
            {
                radNhanDangDung.Checked = false;
                radNhanDangSai.Checked = false;
                radKhongNDDuoc.Checked = true;
                label9.Visible = cbxLyDoSai.Visible = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (radNhanDangDung.Checked)
                kiemDuyetKM = 1;
            else if (radNhanDangSai.Checked)
                kiemDuyetKM = 2;
            else if (radKhongNDDuoc.Checked)
                kiemDuyetKM = 3;

            this.DialogResult = DialogResult.OK;
        }

        private void radNhanDangDung_CheckedChanged(object sender, EventArgs e)
        {
            if (radNhanDangDung.Checked)
            {
                label9.Visible = cbxLyDoSai.Visible = false;
            }
            else
            {
                label9.Visible = cbxLyDoSai.Visible = true;
            }
        }
    }
}
