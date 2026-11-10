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

namespace STM_CanhBao
{
    public partial class frmTuKyThuats : Form
    {
        public frmTuKyThuats()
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
            MainForm.configs.LoadTuKyThuat();
            MainForm.configs.DisplayTuKyThuat(dataGridView);
            contextMenuStrip1.Visible = btnAdd.Visible = btnEdit.Visible = btnDelete.Visible;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmTuKyThuat frm = new frmTuKyThuat();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                if (MainForm.configs.AddTuKyThuat(frm.TuKyThuat))
                {
                    isCoThayDoi = true;
                    MainForm.configs.LoadTuKyThuat();
                    MainForm.configs.DisplayTuKyThuat(dataGridView);
 
                    btnEdit.Enabled = btnDelete.Enabled = dataGridView.RowCount > 0;
                    cmiEdit.Enabled = cmiDelete.Enabled = dataGridView.RowCount > 0;
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView.RowCount > 0)
                {
                    DataGridViewRow row = dataGridView.CurrentRow;
                    int ID = Convert.ToInt16(row.Cells["ID"].Value.ToString());
                    TuKyThuatObject tuKyThuat = MainForm.configs.tuKyThuats.GetTuKyThuatByID(ID);

                    if (tuKyThuat != null)
                    {
                        frmTuKyThuat frm = new frmTuKyThuat();
                        frm.TuKyThuat = tuKyThuat;

                        if (frm.ShowDialog(this) == DialogResult.OK)
                        {
                            if (MainForm.configs.EditTuKyThuat(tuKyThuat, frm.TuKyThuat))
                            {
                                isCoThayDoi = true;
                                MainForm.configs.DisplayTuKyThuat(dataGridView);

                                btnEdit.Enabled = btnDelete.Enabled = dataGridView.RowCount > 0;
                                cmiEdit.Enabled = cmiDelete.Enabled = dataGridView.RowCount > 0;
                            }
                        }
                    }
                    else MessageBox.Show("Lỗi sửa tủ kỹ thuật");
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }
           
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView.RowCount > 0)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = "Bạn muốn xóa dữ liệu này?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        DataGridViewRow row = dataGridView.CurrentRow;
                        int ID = Convert.ToInt16(row.Cells["ID"].Value.ToString());
                        TuKyThuatObject tuKyThuat = MainForm.configs.tuKyThuats.GetTuKyThuatByID(ID);

                        if (tuKyThuat != null)
                        {
                            //logger.Info("Xoa du lieu TuKyThuat: " + tuKyThuat.MoTaDiemGS + " _ " + diemGiamSat.MoTaHuongGS + " boi : " + MainForm.configs.currentUser.Name + " luc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                            if (MainForm.configs.DeleteTuKyThuat(tuKyThuat))
                            {
                                isCoThayDoi = true;
                                dataGridView.Rows.RemoveAt(row.Index);
                                MainForm.configs.LoadTuKyThuat();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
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
