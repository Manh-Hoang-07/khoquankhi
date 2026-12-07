using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using log4net;
using log4net.Config;
using log4net.Core;
using STM_CanhBao.Core;
using STM_CanhBao.Forms.Main;
using STM_CanhBao.Models.Domain;

namespace STM_CanhBao.Forms.Setup
{
    public partial class frmMayTinhGiamSats : Form
    {
        public frmMayTinhGiamSats()
        {
            InitializeComponent();
        }

        //// id diem giam sat
        //private int idTuKyThuat = 0;
        //public int IDTuKyThuat
        //{
        //    get { return idDiemGS; }
        //    set { idDiemGS = value; }
        //}
        public bool isCoThayDoi = false;
        private void frmCustomers_Load(object sender, EventArgs e)
        {
            AppState.configs.LoadMayTinhGiamSat();
            AppState.configs.DisplayMayTinhGiamSat(dataGridView);
            contextMenuStrip1.Visible = btnAdd.Visible = btnEdit.Visible = btnDelete.Visible;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmMayTinhGiamSat frm = new frmMayTinhGiamSat();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                if (AppState.configs.AddMayTinhGiamSat(frm.MayTinhGS))
                {
                    isCoThayDoi = true;
                    AppState.configs.LoadMayTinhGiamSat();
                    AppState.configs.DisplayMayTinhGiamSat(dataGridView);
 
                    btnEdit.Enabled = btnDelete.Enabled = dataGridView.RowCount > 0;
                    cmiEdit.Enabled = cmiDelete.Enabled = dataGridView.RowCount > 0;
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.RowCount > 0)
            {
                DataGridViewRow row = dataGridView.CurrentRow;
                int ID = Convert.ToInt16(row.Cells["ID"].Value.ToString());
                MayTinhObject tuKyThuat = AppState.configs.mayTinhs.GetMayTinhByID(ID);
                
                if (tuKyThuat != null)
                {
                    frmMayTinhGiamSat frm = new frmMayTinhGiamSat();
                    frm.MayTinhGS = tuKyThuat;

                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        if (AppState.configs.EditMayTinhGiamSat(tuKyThuat, frm.MayTinhGS))
                        {
                            isCoThayDoi = true;
                            AppState.configs.DisplayMayTinhGiamSat(dataGridView);

                            btnEdit.Enabled = btnDelete.Enabled = dataGridView.RowCount > 0;
                            cmiEdit.Enabled = cmiDelete.Enabled = dataGridView.RowCount > 0;
                        }                        
                    }
                }
                else MessageBox.Show("Lỗi sửa máy tính giám sát");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {            
            if (dataGridView.RowCount > 0)
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = "Bạn muốn xóa dữ liệu này?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    DataGridViewRow row = dataGridView.CurrentRow;
                    int ID = Convert.ToInt16(row.Cells["ID"].Value.ToString());
                    MayTinhObject tuKyThuat = AppState.configs.mayTinhs.GetMayTinhByID(ID);

                    if (tuKyThuat != null)
                    {
                        //logger.Info("Xoa du lieu TuKyThuat: " + tuKyThuat.MoTaDiemGS + " _ " + diemGiamSat.MoTaHuongGS + " boi : " + AppState.configs.currentUser.Name + " luc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                        if (AppState.configs.DeleteMayTinhGiamSat(tuKyThuat))
                        {
                            isCoThayDoi = true;
                            dataGridView.Rows.RemoveAt(row.Index);
                            AppState.configs.LoadMayTinhGiamSat();
                        }
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                this.dataGridView.CurrentCell = this.dataGridView[0, e.RowIndex];
            }
        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                    btnEdit_Click(null, null);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;

            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Delete:
                        btnDelete_Click(null, null);
                        break;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        
    }
}
