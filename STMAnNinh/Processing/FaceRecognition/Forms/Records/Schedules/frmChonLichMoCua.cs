using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Services;

namespace STM_AnNinh.Forms.Records.Schedules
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
            for (int i = 0; i < DoorScheduleService.lichMoCuas.Count; i++)
            {
                cbxLichMoCua.Items.Add(DoorScheduleService.lichMoCuas[i].TenLich);
            }
            
            if (idLichMoCua == -1)
            {
                cbxLichMoCua.SelectedIndex = 0;
            }
            else
            {
                LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByID(idLichMoCua);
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
                LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByTenLich(cbxLichMoCua.Text);
                if (lichMoCua != null)
                {
                    idLichMoCua = lichMoCua.ID;
                }
                else idLichMoCua = -1;
            }
        }        
    }
}
