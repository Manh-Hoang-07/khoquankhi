using STM_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;

namespace STM_AnNinh.Forms.Setup.General
{
    public partial class frmDuLieuHeThong : Form
    {
        public bool isCoThayDoi = false;
        // nhóm bị đổi tên trong lần mở này (tên cũ, tên mới): hỏi chuyển dữ liệu đã lưu khi bấm Lưu
        readonly List<KeyValuePair<string, string>> renamedGroups = new List<KeyValuePair<string, string>>();

        public frmDuLieuHeThong()
        {
            InitializeComponent();
            dgvNhom.EnableDoubleBuffer();   // cuộn bảng cho mượt
            dgvGhiChu.EnableDoubleBuffer();   // cuộn bảng cho mượt
            bool en = StaticPool.language == "en-US";

            if (en)
            {
                Text = "System data";
                tabNhom.Text = "Groups";
                tabGhiChu.Text = "Alert handling notes";
                lblNhom.Text = "Watchlist groups used when registering faces";
                btnThemNhom.Text = "Add group";
                lblGhiChu.Text = "Quick notes to choose when handling an alert";
                btnThemGhiChu.Text = "Add note";
                dgvNhomStt.HeaderText = dgvGhiChuStt.HeaderText = "No.";
                dgvNhomName.HeaderText = "Group name";
                dgvGhiChuName.HeaderText = "Alert handling note";
                btnSave.Text = "Save";
                btnClose.Text = "Close";
            }

            foreach (var g in new[] { dgvNhom, dgvGhiChu })
            {
                AppTheme.StyleGrid(g);
                g.ColumnHeadersDefaultCellStyle.Font = AppTheme.BaseFont;   // tiêu đề cột chữ thường như các form danh sách khác
                AppTheme.EnableActionColumns(g);
                // StyleGrid chia đều bề rộng cột: đặt lại cột STT và 2 cột icon như trong Designer
                g.Columns[0].Width = 60;
                g.Columns[2].Width = g.Columns[3].Width = 40;
            }
            AppTheme.SetActionIcon(dgvNhomEdit, FontAwesome.Sharp.IconChar.PenToSquare, AppTheme.EditIcon, en ? "Edit group" : "Sửa nhóm");
            AppTheme.SetActionIcon(dgvNhomDelete, FontAwesome.Sharp.IconChar.TrashCan, AppTheme.DeleteIcon, en ? "Delete group" : "Xóa nhóm");
            AppTheme.SetActionIcon(dgvGhiChuEdit, FontAwesome.Sharp.IconChar.PenToSquare, AppTheme.EditIcon, en ? "Edit note" : "Sửa ghi chú");
            AppTheme.SetActionIcon(dgvGhiChuDelete, FontAwesome.Sharp.IconChar.TrashCan, AppTheme.DeleteIcon, en ? "Delete note" : "Xóa ghi chú");
            tabControl1.SelectedIndexChanged += (s, e) => UpdateCount();
        }

        static bool CanEdit { get { return AccessManager.Can("system_data.manage"); } }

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
                tabControl1.TabPages.Remove(tabNhom);

            UpdateCount();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            AppState.configs.dsNhom = GridItems(dgvNhom);
            AppState.configs.dsGhiChuXuLyCanhBao = GridItems(dgvGhiChu);
            AppState.configs.UpdateOption();
            ActivityLog.Record("data", "lists.update", "Cập nhật danh mục nhóm, ghi chú xử lý cảnh báo", permission: "system_data.manage", detail: new { groups = AppState.configs.dsNhom.Count, notes = AppState.configs.dsGhiChuXuLyCanhBao.Count });
            ApplyGroupRenames();
        }

        /// <summary>Chuyển người đã lưu theo tên nhóm cũ sang tên mới (hỏi từng nhóm).</summary>
        void ApplyGroupRenames()
        {
            bool en = StaticPool.language == "en-US";
            bool changed = false;
            foreach (var r in renamedGroups)
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = en
                    ? "Do you want to change saved group data from \"" + r.Key + "\" to \"" + r.Value + "\"?"
                    : "Bạn có muốn chuyển dữ liệu Nhóm đã lưu với tên \"" + r.Key + "\" sang tên mới \"" + r.Value + "\"?";
                if (frm.ShowDialog() == DialogResult.OK)
                    changed |= AppState.Database.Try(() => { AppState.configs.Repo.Employees.RenameValue("group_name", r.Key, r.Value); return true; });
            }
            renamedGroups.Clear();
            // nhận dạng đang chạy đọc nhóm từ danh sách người đã nạp: nạp lại và báo các máy khác
            if (changed)
            {
                EmployeeService.LoadNhanviens();
                AppState.configs.UpdateCapNhapThongTin();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

        /// <summary>Vị trí dòng có tên trùng (không phân biệt hoa thường); -1 nếu không có.</summary>
        static int FindRow(DataGridView g, string name)
        {
            for (int i = 0; i < g.Rows.Count; i++)
                if (string.Equals(Convert.ToString(g.Rows[i].Cells[1].Value), name, StringComparison.CurrentCultureIgnoreCase)) return i;
            return -1;
        }

        void UpdateCount()
        {
            bool en = StaticPool.language == "en-US";
            if (tabControl1.SelectedTab == tabNhom)
                lblCount.Text = en ? "Total: " + dgvNhom.Rows.Count + " group(s)" : "Tổng số: " + dgvNhom.Rows.Count + " nhóm";
            else if (tabControl1.SelectedTab == tabGhiChu)
                lblCount.Text = en ? "Total: " + dgvGhiChu.Rows.Count + " note(s)" : "Tổng số: " + dgvGhiChu.Rows.Count + " ghi chú";
            else lblCount.Text = "";
        }

        void ListGrid_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            var g = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Left) g.CurrentCell = g[1, e.RowIndex];
        }

        void ListGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var g = (DataGridView)sender;
            if (!CanEdit || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (g.Columns[e.ColumnIndex] == dgvNhomEdit || g.Columns[e.ColumnIndex] == dgvGhiChuEdit) EditItem(g, e.RowIndex);
            else if (g.Columns[e.ColumnIndex] == dgvNhomDelete || g.Columns[e.ColumnIndex] == dgvGhiChuDelete) DeleteItem(g, e.RowIndex);
        }

        void ListGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var g = (DataGridView)sender;
            if (CanEdit && e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(g.Columns[e.ColumnIndex] is DataGridViewImageColumn)) EditItem(g, e.RowIndex);
        }

        #endregion

        #region thêm / sửa / xóa

        private void btnThemNhom_Click(object sender, EventArgs e) { AddItem(dgvNhom); }

        private void btnThemGhiChu_Click(object sender, EventArgs e) { AddItem(dgvGhiChu); }

        /// <summary>Hộp nhập tên cho lưới tương ứng; null nếu người dùng bỏ qua.</summary>
        string AskName(DataGridView g, string current)
        {
            bool en = StaticPool.language == "en-US";
            frmThongTin frm = new frmThongTin();
            frm.TieuDe = g == dgvNhom ? (en ? "Group name" : "Tên nhóm")
                : (en ? "Note name" : "Tên ghi chú xử lý cảnh báo");
            if (current != null) frm.ThongTin = current;
            return frm.ShowDialog() == DialogResult.OK ? frm.ThongTin : null;
        }

        void ShowDuplicate(DataGridView g)
        {
            bool en = StaticPool.language == "en-US";
            frmMessage frm = new frmMessage();
            frm.Message = g == dgvNhom ? (en ? "This group name already exists" : "Đã có tên nhóm này")
                : (en ? "This note already exists" : "Đã có tên ghi chú này");
            frm.ShowDialog();
        }

        void AddItem(DataGridView g)
        {
            try
            {
                string name = AskName(g, null);
                if (name == null) return;
                if (FindRow(g, name) >= 0) { ShowDuplicate(g); return; }

                var items = GridItems(g);
                items.Add(name);
                FillGrid(g, items);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong AddItem", ex);
            }
        }

        void EditItem(DataGridView g, int row)
        {
            try
            {
                var items = GridItems(g);
                string name = AskName(g, items[row]);
                if (name == null || name == items[row]) return;
                int found = FindRow(g, name);
                if (found >= 0 && found != row) { ShowDuplicate(g); return; }

                if (g == dgvNhom) renamedGroups.Add(new KeyValuePair<string, string>(items[row], name));
                items[row] = name;
                FillGrid(g, items);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong EditItem", ex);
            }
        }

        void DeleteItem(DataGridView g, int row)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                if (frm.ShowDialog() != DialogResult.OK) return;

                var items = GridItems(g);
                items.RemoveAt(row);
                FillGrid(g, items);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DeleteItem", ex);
            }
        }

        #endregion
    }
}
