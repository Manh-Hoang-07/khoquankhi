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
    public partial class frmChonDiemGiamSat : Form
    {
        public frmChonDiemGiamSat()
        {
            InitializeComponent();
        }


        private string ketQuaTraVe = "BienBac";
        public string KetQuaTraVe
        {
            get { return ketQuaTraVe; }
            //set { ketQuaTraVe = value; }
        }
        private List<int> listketQuaTraVe = new List<int>();
        public List<int> ListketQuaTraVe
        {
            get { return listketQuaTraVe; }
            //set { ketQuaTraVe = value; }
        }
        public DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
        private void frmChonDiemGiamSat_Load(object sender, EventArgs e)
        {
            dataGridView.Rows.Clear();

            string[] listIDDiemGSSplit = null;
            //if (MainForm.configs.currentUser.Lever >= 1 && !MainForm.configs.currentUser.IsKhaiThacAll)
            //{
            //    listIDDiemGSSplit = MainForm.configs.currentUser.ListIDDiemGS.Split('-');
            //}

            if (diemGS_GiaoThong.Count > 0)
            {              
                int i = 0;
                foreach (DiemGiamSat diemGS in diemGS_GiaoThong)
                {      
                    bool isAddView = true;
                    if (listIDDiemGSSplit != null)
                    {
                        int count = 0;
                        for (int k = 0; k < listIDDiemGSSplit.Length; k++)
                        {
                            if (diemGS.ID.ToString() == listIDDiemGSSplit[k])
                            {
                                count = 0;
                                break;
                            }
                            else count++;
                        }
                        if (count > 0)
                            isAddView = false;
                    }
                    if (isAddView)
                    {
                        i++;
                         
                        dataGridView.Rows.Add(false, i.ToString(), diemGS.MoTaDiemGS, diemGS.MoTaHuongGS, diemGS.MaSoDiemGS.ToString(), diemGS.MaSoHuongGS.ToString());                         
                    }
                    
                }     
            }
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
            //if (e.RowIndex >= 0)
            //{
            //    if (chonGS == 0) //chọn điểm giám sát
            //    {
            //        ketQuaTraVe = dataGridView.CurrentRow.Cells["MoTaDiemGS"].Value.ToString();  
            //    }
            //    else //chon hướng GS
            //    {
            //        ketQuaTraVe = dataGridView.CurrentRow.Cells["MoTaHuongGS"].Value.ToString();               
            //    }
            //    this.DialogResult = System.Windows.Forms.DialogResult.OK;
            //    this.Close();
            //}
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChonTatCa_Click(object sender, EventArgs e)
        {
            //ketQuaTraVe = "TẤT CẢ";
            //this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                bool isCoTichChon = false;
                ketQuaTraVe = "";
                listketQuaTraVe.Clear();
                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    bool chon = Convert.ToBoolean(dataGridView.Rows[i].Cells[0].Value.ToString());
                    if(chon)
                    {
                        isCoTichChon = true;
                        int masoDiemGS = Convert.ToInt32(dataGridView.Rows[i].Cells["MaSoDiemGSColumn"].Value.ToString());
                        //int masoHuongGS = Convert.ToInt32(dataGridView.Rows[i].Cells["MaSoHuongGSColumn"].Value.ToString());
                        //MaSoViTriGS ketquatrave = new MaSoViTriGS();
                        //ketquatrave.masoDiemGS = masoDiemGS;
                        //ketquatrave.masoHuongGS = masoHuongGS;
                        listketQuaTraVe.Add(masoDiemGS);
                    }
                }
                if (isCoTichChon)
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa tích chọn vị trí giám sát" : "";
                    frm.ShowDialog();
                }    

            }
            catch { }
        }
    }
}
