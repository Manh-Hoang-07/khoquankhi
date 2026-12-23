using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Data.Connection;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Forms.Setup.Devices
{
    /// <summary>
    /// Danh sách bộ IO (menu Khai báo &gt; Bộ IO): tìm kiếm + nút Thêm ở trên, Sửa/Xóa là icon trên từng dòng.
    /// Tủ kỹ thuật chỉ chọn các bộ IO khai báo ở đây.
    /// </summary>
    public partial class frmBoIO : Form
    {
        public bool isCoThayDoi = false;

        public frmBoIO()
        {
            InitializeComponent();
            dgv.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
            AppTheme.SetActionIcon(colSua, FontAwesome.Sharp.IconChar.PenToSquare, AppTheme.EditIcon, Lang.T("Sửa bộ IO"));
            AppTheme.SetActionIcon(colXoa, FontAwesome.Sharp.IconChar.TrashCan, AppTheme.DeleteIcon, Lang.T("Xóa bộ IO"));
            AppTheme.EnableActionColumns(dgv);
            AppTheme.SetPlaceholder(txtSearch, Lang.T("Tìm theo tên, IP, loại bộ IO..."));
            lblThongBao.MaximumSize = new Size(ClientSize.Width - 160, 0);   // thông báo dài thì xuống dòng
        }

        private void frmBoIO_Load(object sender, EventArgs e)
        {
            IoModuleService.LoadIoModules();
            HienThi();
        }

        private void HienThi()
        {
            DisplayIoModules(dgv);
            ListFilter.Apply(dgv, txtSearch.Text);
            dgv.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ListFilter.Apply(dgv, txtSearch.Text);
        }

        private void ThongBao(string text, bool loi)
        {
            AppTheme.ShowStatus(lblThongBao, text, loi);
        }

        private IoModuleObject DongHienTai(int rowIndex)
        {
            if (rowIndex < 0) return null;
            int id = Convert.ToInt32(dgv.Rows[rowIndex].Cells[colId.Index].Value);
            return IoModuleService.GetIoModule(id);
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            using (frmBoIOEdit frm = new frmBoIOEdit(null))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    isCoThayDoi = true;
                    IoModuleService.LoadIoModules();
                    HienThi();
                    ThongBao(Lang.T("Đã thêm bộ IO."), false);
                }
            }
        }

        private void SuaDong(int rowIndex)
        {
            IoModuleObject m = DongHienTai(rowIndex);
            if (m == null) return;
            using (frmBoIOEdit frm = new frmBoIOEdit(m))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    isCoThayDoi = true;
                    IoModuleService.LoadIoModules();
                    HienThi();
                    ThongBao(Lang.T("Đã lưu thay đổi."), false);
                }
            }
        }

        private void XoaDong(int rowIndex)
        {
            IoModuleObject m = DongHienTai(rowIndex);
            if (m == null) return;
            frmQuestion frm = new frmQuestion();
            frm.Message = Lang.T("Bạn muốn xóa bộ IO") + " \"" + m.ToString() + "\"?";
            if (frm.ShowDialog() != DialogResult.OK) return;

            string loi = IoModuleService.DeleteIoModule(m);
            if (loi == null)
            {
                isCoThayDoi = true;
                IoModuleService.LoadIoModules();
                HienThi();
                ThongBao(Lang.T("Đã xóa bộ IO."), false);
            }
            else
            {
                ThongBao(loi, true);
            }
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colSua.Index) SuaDong(e.RowIndex);
            else if (e.ColumnIndex == colXoa.Index) XoaDong(e.RowIndex);
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dgv.Columns[e.ColumnIndex] is DataGridViewImageColumn))
                SuaDong(e.RowIndex);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DisplayIoModules(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                Color backColor = Color.White;
                for (int i = 0; i < IoModuleService.ioModules.Count; i++)
                {
                    IoModuleObject m = IoModuleService.ioModules[i];
                    dataGridView.Rows.Add((i + 1).ToString(), m.ID.ToString(), m.Name, m.Endpoint, m.ModuleType, m.ChannelCount + " / " + m.DoCount);
                    backColor = i % 2 == 0 ? Color.Beige : Color.White;
                    dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Error while display IoModules", ex);
            }
        }
    }
}
