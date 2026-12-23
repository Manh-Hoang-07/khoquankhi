using STM_KhaiThac_AnNinh.Core.Ui;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Forms.Setup.General
{
    public partial class frmDuLieuHeThong : Form
    {
        List<SuaTenThongTin> listSuaNhom = new List<SuaTenThongTin>();
        public bool isCoThayDoi = false;

        public frmDuLieuHeThong()
        {
            InitializeComponent();
            dgvNhom.EnableDoubleBuffer();   // cuộn bảng cho mượt
            dgvGhiChu.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);

            if (StaticPool.language == "en-US")
            {
                Text = "System data";
                tabPage2.Text = "Groups";
                tabPage6.Text = "Alert handling notes";
                label9.Text = "Watchlist groups used when registering faces";
                label13.Text = "Quick notes to choose when handling an alert";
                btnThemNhom.Text = "Add group";
                btnThemGhiChu.Text = "Add note";
                dgvNhomStt.HeaderText = dgvGhiChuStt.HeaderText = "No.";
                dgvNhomName.HeaderText = "Group name";
                dgvGhiChuName.HeaderText = "Alert handling note";
                btnSave.Text = "Save";
                btnClose.Text = "Close";
            }

            bool en = StaticPool.language == "en-US";
            foreach (var g in new[] { dgvNhom, dgvGhiChu })
            {
                AppTheme.StyleGrid(g);
                g.ColumnHeadersDefaultCellStyle.Font = AppTheme.BaseFont;   // tiêu đề cột chữ thường như các form danh sách khác
                AppTheme.EnableActionColumns(g);
            }
            AppTheme.SetActionIcon(dgvNhomEdit, FontAwesome.Sharp.IconChar.PenToSquare, AppTheme.EditIcon, en ? "Edit group" : "Sửa nhóm");
            AppTheme.SetActionIcon(dgvNhomDelete, FontAwesome.Sharp.IconChar.TrashCan, AppTheme.DeleteIcon, en ? "Delete group" : "Xóa nhóm");
            AppTheme.SetActionIcon(dgvGhiChuEdit, FontAwesome.Sharp.IconChar.PenToSquare, AppTheme.EditIcon, en ? "Edit note" : "Sửa ghi chú");
            AppTheme.SetActionIcon(dgvGhiChuDelete, FontAwesome.Sharp.IconChar.TrashCan, AppTheme.DeleteIcon, en ? "Delete note" : "Xóa ghi chú");
            tabControl1.SelectedIndexChanged += (s, e) => UpdateCount();
        }

        #region lưới danh sách Nhóm / Ghi chú (một cột tên + icon Sửa / Xóa)

        /// <summary>Các tên đang có trong lưới, theo thứ tự hiển thị.</summary>
        static List<string> GridItems(DataGridView g)
        {
            return g.Rows.Cast<DataGridViewRow>().Select(r => Convert.ToString(r.Cells[1].Value)).ToList();
        }

        /// <summary>Nạp lại lưới; không tự chọn dòng nào (chỉ tô xanh khi người dùng bấm vào).</summary>
        void FillGrid(DataGridView g, IEnumerable<string> items)
        {
            g.Rows.Clear();
            int i = 0;
            foreach (string item in items) g.Rows.Add((++i).ToString(), item);
            g.ClearSelection();
            g.CurrentCell = null;
            UpdateCount();
        }

        /// <summary>Vị trí dòng có tên trùng (không phân biệt hoa thường, như ListBox.FindStringExact); -1 nếu không có.</summary>
        static int FindRow(DataGridView g, string name)
        {
            for (int i = 0; i < g.Rows.Count; i++)
                if (string.Equals(Convert.ToString(g.Rows[i].Cells[1].Value), name, StringComparison.CurrentCultureIgnoreCase)) return i;
            return -1;
        }

        static int CurrentRowIndex(DataGridView g)
        {
            return g.CurrentRow != null ? g.CurrentRow.Index : -1;
        }

        void UpdateCount()
        {
            bool en = StaticPool.language == "en-US";
            if (tabControl1.SelectedTab == tabPage2)
                lblCount.Text = en ? "Total: " + dgvNhom.Rows.Count + " group(s)" : "Tổng số: " + dgvNhom.Rows.Count + " nhóm";
            else if (tabControl1.SelectedTab == tabPage6)
                lblCount.Text = en ? "Total: " + dgvGhiChu.Rows.Count + " note(s)" : "Tổng số: " + dgvGhiChu.Rows.Count + " ghi chú";
            else lblCount.Text = "";
        }

        void ListGrid_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            var g = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Left) g.CurrentCell = g[1, e.RowIndex];
        }

        void dgvNhom_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!CanEdit || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvNhom.Columns[e.ColumnIndex] == dgvNhomEdit) btnSuaNhom_Click(sender, e);
            else if (dgvNhom.Columns[e.ColumnIndex] == dgvNhomDelete) btnXoaNhom_Click(sender, e);
        }

        void dgvNhom_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (CanEdit && e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dgvNhom.Columns[e.ColumnIndex] is DataGridViewImageColumn)) btnSuaNhom_Click(sender, e);
        }

        void dgvGhiChu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!CanEdit || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvGhiChu.Columns[e.ColumnIndex] == dgvGhiChuEdit) btnSuaGhiChu_Click(sender, e);
            else if (dgvGhiChu.Columns[e.ColumnIndex] == dgvGhiChuDelete) btnXoaGhiChu_Click(sender, e);
        }

        void dgvGhiChu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (CanEdit && e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dgvGhiChu.Columns[e.ColumnIndex] is DataGridViewImageColumn)) btnSuaGhiChu_Click(sender, e);
        }

        #endregion

        static bool CanEdit { get { return PermissionGuard.Has(PermissionGuard.SystemDataManage); } }

        private void frmDuLieuHeThong_Load(object sender, EventArgs e)
        {
            // không có quyền thì chỉ xem
            if (!CanEdit)
            {
                btnThemNhom.Enabled = btnThemGhiChu.Enabled = btnSave.Enabled = false;
                dgvNhomEdit.Visible = dgvNhomDelete.Visible = dgvGhiChuEdit.Visible = dgvGhiChuDelete.Visible = false;
            }

            FillGrid(dgvNhom, AppState.configs.dsNhom);
            FillGrid(dgvGhiChu, AppState.configs.dsGhiChuXuLyCanhBao);

            // Danh sách Nhóm chỉ dùng cho nhận dạng khuôn mặt: ẩn tab khi tắt khuôn mặt (danh sách vẫn được giữ và lưu như cũ)
            if (!StaticPool.isCoKhuonMat)
                tabControl1.TabPages.Remove(tabPage2);

            UpdateCount();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            AppState.configs.dsNhom = GridItems(dgvNhom);
            AppState.configs.dsGhiChuXuLyCanhBao = GridItems(dgvGhiChu);

            AppState.configs.UpdateOption();
            STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.Record("data", "lists.update", "Cập nhật danh mục nhóm, ghi chú xử lý cảnh báo", permission: "system_data.manage");

            if (listSuaNhom.Count > 0)
            {
                for (int i = 0; i < listSuaNhom.Count; i++)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có muốn chuyển dữ liệu Nhóm đã lưu với tên " : "Do you want to change saved Group data with name" + listSuaNhom[i].tenCu + StaticPool.language != "en-US" ? " sang tên mới " : " to the new name " + listSuaNhom[i].tenMoi;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        AppState.Database.Try(() => AppState.configs.Repo.Employees.RenameValue("group_name", listSuaNhom[i].tenCu, listSuaNhom[i].tenMoi));
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThemNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên nhóm" : "Group name";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (FindRow(dgvNhom, frm.ThongTin) == -1) //them mới
                    {
                        var items = GridItems(dgvNhom);
                        items.Add(frm.ThongTin);
                        FillGrid(dgvNhom, items);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên nhóm này" : "This group name already exists";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnThemNhom_Click", ex);
            }
        }

        private void btnSuaNhom_Click(object sender, EventArgs e)
        {
            try
            {
                int row = CurrentRowIndex(dgvNhom);
                if (row < 0) return;
                string tenCu = Convert.ToString(dgvNhom.Rows[row].Cells[1].Value);

                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên nhóm" : "Group name";
                frm.ThongTin = tenCu;

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (FindRow(dgvNhom, frm.ThongTin) == -1) //sửa tên
                    {
                        SuaTenThongTin suaTenThongTin = new SuaTenThongTin();
                        suaTenThongTin.tenCu = tenCu;
                        suaTenThongTin.tenMoi = frm.ThongTin;
                        listSuaNhom.Add(suaTenThongTin);

                        var items = GridItems(dgvNhom);
                        items[row] = frm.ThongTin;
                        FillGrid(dgvNhom, items);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên nhóm này" : "This group name already exists";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnSuaNhom_Click", ex);
            }
        }

        private void btnXoaNhom_Click(object sender, EventArgs e)
        {
            try
            {
                int row = CurrentRowIndex(dgvNhom);
                if (row < 0) return;
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    var items = GridItems(dgvNhom);
                    items.RemoveAt(row);
                    FillGrid(dgvNhom, items);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXoaNhom_Click", ex);
            }
        }

        private void btnThemGhiChu_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên ghi chú xử lý cảnh báo" : "Note name";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (FindRow(dgvGhiChu, frm.ThongTin) == -1) //them mới
                    {
                        var items = GridItems(dgvGhiChu);
                        items.Add(frm.ThongTin);
                        FillGrid(dgvGhiChu, items);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên ghi chú này" : "This note already has a name";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnThemGhiChu_Click", ex);
            }
        }

        private void btnSuaGhiChu_Click(object sender, EventArgs e)
        {
            try
            {
                int row = CurrentRowIndex(dgvGhiChu);
                if (row < 0) return;
                string tenCu = Convert.ToString(dgvGhiChu.Rows[row].Cells[1].Value);

                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên ghi chú xử lý cảnh báo" : "Note name";
                frm.ThongTin = tenCu;

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (FindRow(dgvGhiChu, frm.ThongTin) == -1) //sửa tên
                    {
                        var items = GridItems(dgvGhiChu);
                        items[row] = frm.ThongTin;
                        FillGrid(dgvGhiChu, items);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên ghi chú này" : "This note already has a name";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnSuaGhiChu_Click", ex);
            }
        }

        private void btnXoaGhiChu_Click(object sender, EventArgs e)
        {
            try
            {
                int row = CurrentRowIndex(dgvGhiChu);
                if (row < 0) return;
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    var items = GridItems(dgvGhiChu);
                    items.RemoveAt(row);
                    FillGrid(dgvGhiChu, items);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXoaGhiChu_Click", ex);
            }
        }

        ///////////////////////////////////////////////////////////////
        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
