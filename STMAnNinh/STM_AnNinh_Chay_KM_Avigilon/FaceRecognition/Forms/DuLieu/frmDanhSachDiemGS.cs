using System;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.DoiTuong;

namespace STM_AnNinh.Forms.DuLieu
{
    public partial class frmDanhSachDiemGS : Form
    {
        public bool isCoThayDoi = false;

        public frmDanhSachDiemGS()
        {
            InitializeComponent();
        }

        private void frmDanhSachDiemGS_Load(object sender, EventArgs e)
        {
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = true;
            DisplayDiemGiamSat();
        }

        // Display
        private void DisplayDiemGiamSat()
        {
            DungChung.configs.LoadDiemGS();
            dataGridView1.Rows.Clear();
            int i = 0;
            foreach (DiemGS diemGiamSat in DungChung.configs.diemGSs)
            {
                i++;
                dataGridView1.Rows.Add(i.ToString(),
                    diemGiamSat.ID.ToString(),
                    diemGiamSat.MaSoDiemGS.ToString(),
                    diemGiamSat.TenDiemGS,
                    diemGiamSat.MoTaDiemGS,
                    diemGiamSat.MoTaHuongGS,
                    diemGiamSat.DonViQuanLy,
                    diemGiamSat.GhiChu,
                    diemGiamSat.KinhDo.ToString(),
                    diemGiamSat.ViDo.ToString(),
                    diemGiamSat.DonViKhaiThac,
                    diemGiamSat.IPDiemGiamSat,
                    diemGiamSat.IPMayVMS,
                    DungChung.configs.ipMayTinh,
                    diemGiamSat.ThuMucLuuAnh,
                    diemGiamSat.TrangThaiSuDung.ToString() );
            }
            if (dataGridView1.RowCount > 0)
                dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.RowCount - 1];
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmChiTietDiemGS frm = new frmChiTietDiemGS();

            Loop:
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DiemGS diemGiamSat1 = DungChung.configs.diemGSs.GetDiemGiamSatByMaSoDiemGS(frm.DiemGiamSat.MaSoDiemGS);

                if (diemGiamSat1 != null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại mã điểm giám sát này trong danh sách điểm giám sát.\nHãy nhập tên mã giám sát khác." : "This location code already exists in the location list.\nPlease enter another location code name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    goto Loop;
                }
                DiemGS diemGiamSat2 = DungChung.configs.diemGSs.GetDiemGiamSatByTenDiemGS(frm.DiemGiamSat.TenDiemGS);

                if (diemGiamSat2 != null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại tên điểm giám sát này trong danh sách điểm giám sát.\nHãy nhập tên điểm giám sát khác." : "This Location already exists in the location list.\nPlease enter another location name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    goto Loop;
                }

                if (DungChung.configs.AddDiemGS(frm.DiemGiamSat))
                {
                    isCoThayDoi = true;
                    DisplayDiemGiamSat();
                    Configuration.logger.Information("Them diem giam sat: " + frm.DiemGiamSat.TenDiemGS);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount > 0)
            {
                int _id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value.ToString());
                DiemGS diemGiamSat = DungChung.configs.diemGSs.GetDiemGiamSatByID(_id);
                if (diemGiamSat != null)
                {
                    frmChiTietDiemGS frm = new frmChiTietDiemGS();
                    frm.DiemGiamSat = diemGiamSat;
                    Loop:
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (diemGiamSat.MaSoDiemGS != frm.DiemGiamSat.MaSoDiemGS)
                        {
                            DiemGS diemGiamSat1 = DungChung.configs.diemGSs.GetDiemGiamSatByMaSoDiemGS(frm.DiemGiamSat.MaSoDiemGS);
                            if (diemGiamSat1 != null)
                            {
                                MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại tên điểm giám sát này trong danh sách điểm giám sát.\nHãy nhập tên điểm giám sát khác." : "This Location already exists in the location list.\nPlease enter another location name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                                goto Loop;
                            }
                        }

                        if (diemGiamSat.TenDiemGS != frm.DiemGiamSat.TenDiemGS)
                        {
                            DiemGS diemGiamSat2 = DungChung.configs.diemGSs.GetDiemGiamSatByTenDiemGS(frm.DiemGiamSat.TenDiemGS);

                            if (diemGiamSat2 != null)
                            {
                                MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại tên điểm giám sát này trong danh sách điểm giám sát.\nHãy nhập tên điểm giám sát khác." : "This Location already exists in the location list.\nPlease enter another location name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                                goto Loop;
                            }
                        }

                        if (DungChung.configs.EditDiemGS(diemGiamSat, frm.DiemGiamSat))
                        {
                            isCoThayDoi = true;
                            DisplayDiemGiamSat();
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount > 0)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value.ToString());

                DiemGS diemGS = DungChung.configs.diemGSs.GetDiemGiamSatByID(id);
                if (diemGS != null)
                {
                    if (MessageBox.Show(StaticPool.language != "en-US" ? "Bạn có thực sự muốn xóa không?" : "Do you really want to delete?", StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (DungChung.configs.DeleteDiemGS(diemGS))
                        {
                            isCoThayDoi = true;
                            DisplayDiemGiamSat();
                        }
                    }
                }
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                btnEdit_Click(null, null);
            }
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
                dataGridView1.CurrentCell = dataGridView1[0, e.RowIndex];
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
