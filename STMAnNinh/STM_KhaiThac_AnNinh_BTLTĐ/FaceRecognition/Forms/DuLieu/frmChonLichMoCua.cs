using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.DoiTuong;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh.Forms.DuLieu
{
    public partial class frmChonLichMoCua : Form
    {
        public frmChonLichMoCua()
        {
            InitializeComponent();
        }

        private int idLichMoCua = -1;
        public int IDLichMoCua
        {
            get { return idLichMoCua; }
            set { idLichMoCua = value; }
        }
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < MainForm.configs.lichMoCuas.Count; i++)
            {
                cbxLichMoCua.Items.Add(MainForm.configs.lichMoCuas[i].TenLich);
            }
            
            if (idLichMoCua == -1)
            {
                cbxLichMoCua.SelectedIndex = 0;
            }
            else
            {
                LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByID(idLichMoCua);
                if (lichMoCua != null)
                {
                    cbxLichMoCua.Text = lichMoCua.TenLich;
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (cbxLichMoCua.SelectedIndex == 0)
                idLichMoCua = -1;
            else
            {
                LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByTenLich(cbxLichMoCua.Text);
                if (lichMoCua != null)
                {
                    idLichMoCua = lichMoCua.ID;
                }
                else idLichMoCua = -1;
            }
        }        
    }
}
