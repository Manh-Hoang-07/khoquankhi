using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_CanhBao.Core;
using STM_CanhBao.Forms.Main;
using STM_CanhBao.Models.Domain;

namespace STM_CanhBao.Forms.Setup
{
    /// <summary>
    /// Danh sách bộ IO (menu Khai báo &gt; Bộ IO): mỗi dòng có biểu tượng Sửa và Xóa, nút "+ Thêm mới" ở trên.
    /// Tủ kỹ thuật chỉ chọn các bộ IO khai báo ở đây.
    /// </summary>
    public partial class frmBoIO : Form
    {
        public bool isCoThayDoi = false;
        Bitmap iconSua = RowIcons.Edit(Color.FromArgb(70, 80, 95));
        Bitmap iconXoa = RowIcons.Delete(Color.FromArgb(180, 35, 24));

        public frmBoIO()
        {
            InitializeComponent();
            colSua.DefaultCellStyle.NullValue = null;
            colXoa.DefaultCellStyle.NullValue = null;
            colSua.Image = iconSua;
            colXoa.Image = iconXoa;
            lblThongBao.MaximumSize = new Size(720, 0);   // thông báo dài thì xuống dòng
        }

        private void frmBoIO_Load(object sender, EventArgs e)
        {
            AppState.configs.LoadIoModules();
            HienThi();
        }

        private void HienThi()
        {
            AppState.configs.DisplayIoModules(dgv);
            foreach (DataGridViewRow row in dgv.Rows)
            {
                row.Cells[colSua.Index].Value = iconSua;
                row.Cells[colXoa.Index].Value = iconXoa;
                row.Cells[colSua.Index].ToolTipText = "Sửa";
                row.Cells[colXoa.Index].ToolTipText = "Xóa";
            }
        }

        private void ThongBao(string text, bool loi)
        {
            lblThongBao.ForeColor = loi ? Color.Firebrick : Color.SeaGreen;
            lblThongBao.Text = text;
        }

        private IoModuleObject DongHienTai(int rowIndex)
        {
            if (rowIndex < 0) return null;
            int id = Convert.ToInt32(dgv.Rows[rowIndex].Cells[colId.Index].Value);
            return AppState.configs.GetIoModule(id);
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            using (frmBoIOEdit frm = new frmBoIOEdit(null))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    isCoThayDoi = true;
                    AppState.configs.LoadIoModules();
                    HienThi();
                    ThongBao("Đã thêm bộ IO.", false);
                }
            }
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            IoModuleObject m = DongHienTai(e.RowIndex);
            if (m == null) return;

            if (e.ColumnIndex == colSua.Index)
            {
                using (frmBoIOEdit frm = new frmBoIOEdit(m))
                {
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        isCoThayDoi = true;
                        AppState.configs.LoadIoModules();
                        HienThi();
                        ThongBao("Đã lưu thay đổi.", false);
                    }
                }
            }
            else if (e.ColumnIndex == colXoa.Index)
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = "Bạn muốn xóa bộ IO \"" + m.ToString() + "\"?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string loi = AppState.configs.DeleteIoModule(m);
                    if (loi == null)
                    {
                        isCoThayDoi = true;
                        AppState.configs.LoadIoModules();
                        HienThi();
                        ThongBao("Đã xóa bộ IO.", false);
                    }
                    else
                    {
                        ThongBao(loi, true);
                    }
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
