using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Records.Sites
{
    public partial class frmChonDiemGiamSat : Form
    {
        public frmChonDiemGiamSat()
        {
            InitializeComponent();
            dataGridView.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
        }


        private string ketQuaTraVe = "BienBac";
        public string KetQuaTraVe
        {
            get { return ketQuaTraVe; }
        }
        private List<int> listketQuaTraVe = new List<int>();
        public List<int> ListketQuaTraVe
        {
            get { return listketQuaTraVe; }
        }
        public DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
        private void frmChonDiemGiamSat_Load(object sender, EventArgs e)
        {
            dataGridView.Rows.Clear();

            string[] listIDDiemGSSplit = null;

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
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChonTatCa_Click(object sender, EventArgs e)
        {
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
