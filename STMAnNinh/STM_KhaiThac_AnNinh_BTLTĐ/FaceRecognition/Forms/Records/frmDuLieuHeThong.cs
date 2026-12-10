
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
using STM_KhaiThac_AnNinh.Controls;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models;
using STM_KhaiThac_AnNinh.Models.Domain;

namespace STM_KhaiThac_AnNinh.Forms.Records
{
    public partial class frmDuLieuHeThong : Form
    {
        List<SuaTenThongTin> listSuaPhongBan = new List<SuaTenThongTin>();
        List<SuaTenThongTin> listSuaChucVu = new List<SuaTenThongTin>();
        List<SuaTenThongTin> listSuaNhom = new List<SuaTenThongTin>();
        public bool isCoThayDoi = false;

        public frmDuLieuHeThong()
        {
            InitializeComponent();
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
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvNhom.Columns[e.ColumnIndex] == dgvNhomEdit) btnSuaNhom_Click(sender, e);
            else if (dgvNhom.Columns[e.ColumnIndex] == dgvNhomDelete) btnXoaNhom_Click(sender, e);
        }

        void dgvNhom_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dgvNhom.Columns[e.ColumnIndex] is DataGridViewImageColumn)) btnSuaNhom_Click(sender, e);
        }

        void dgvGhiChu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvGhiChu.Columns[e.ColumnIndex] == dgvGhiChuEdit) btnSuaGhiChu_Click(sender, e);
            else if (dgvGhiChu.Columns[e.ColumnIndex] == dgvGhiChuDelete) btnXoaGhiChu_Click(sender, e);
        }

        void dgvGhiChu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dgvGhiChu.Columns[e.ColumnIndex] is DataGridViewImageColumn)) btnSuaGhiChu_Click(sender, e);
        }

        #endregion

        private void frmDuLieuHeThong_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < AppState.configs.dsPhongBan.Count; i++)
            {
                listPhongBan.Items.Add(AppState.configs.dsPhongBan[i]);
            }

            for (int i = 0; i < AppState.configs.dsChucVu.Count; i++)
            {
                listChucVu.Items.Add(AppState.configs.dsChucVu[i]);
            }
            FillGrid(dgvNhom, AppState.configs.dsNhom);
            for (int i = 0; i < AppState.configs.dsDiaDiem.Count; i++)
            {
                listDiaDiem.Items.Add(AppState.configs.dsDiaDiem[i]);
            }
            FillGrid(dgvGhiChu, AppState.configs.dsGhiChuXuLyCanhBao);

            // Danh sách Nhóm chỉ dùng cho nhận dạng khuôn mặt: ẩn tab khi tắt khuôn mặt (danh sách vẫn được giữ và lưu như cũ)
            if (!StaticPool.isCoKhuonMat)
                tabControl1.TabPages.Remove(tabPage2);

            #region load lịch mở cửa
            DataTable dt = AppState.configs.Try(() => AppState.configs.Repo.Schedules.GetAllTable(), (DataTable)null);
            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dtr = dt.Rows[i];
                    string trangThai = "";
                    if (Convert.ToBoolean(dtr["is_active"].ToString()))
                    {
                        trangThai = StaticPool.language != "en-US" ? "Kích hoạt" : "Actived";
                    }
                    dataGridViewLichMoCua.Rows.Add(i + 1, dtr["id"].ToString(), dtr["name"].ToString(), trangThai);
                }
            }
            #endregion

            // Xóa theo tên tab (không theo chỉ số, vì tab Nhóm có thể đã bị ẩn ở trên)
            tabControl1.TabPages.Remove(tabPage3);
            tabControl1.TabPages.Remove(tabPage4);
            tabControl1.TabPages.Remove(tabPage5);

            // Ẩn tab Danh sách Địa điểm (danh sách vẫn được giữ và lưu như cũ)
            tabControl1.TabPages.Remove(tabPage1);
            UpdateCount();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            AppState.configs.dsPhongBan = listPhongBan.Items.Cast<String>().ToList();
            AppState.configs.dsChucVu = listChucVu.Items.Cast<String>().ToList();
            AppState.configs.dsNhom = GridItems(dgvNhom);
            AppState.configs.dsDiaDiem = listDiaDiem.Items.Cast<String>().ToList();
            AppState.configs.dsGhiChuXuLyCanhBao = GridItems(dgvGhiChu);

            AppState.configs.UpdateOption();

            if (listSuaPhongBan.Count > 0)
            {
                for (int i = 0; i < listSuaPhongBan.Count; i++)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có muốn chuyển dữ liệu Phòng Ban đã lưu với tên " : "Do you want to change saved Department data with the name " + listSuaPhongBan[i].tenCu + StaticPool.language != "en-US" ? " sang tên mới " : " to the new name " + listSuaPhongBan[i].tenMoi;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        AppState.configs.Try(() => AppState.configs.Repo.Employees.RenameValue("department", listSuaPhongBan[i].tenCu, listSuaPhongBan[i].tenMoi));
                    }
                }
            }
            if (listSuaChucVu.Count > 0)
            {
                for (int i = 0; i < listSuaChucVu.Count; i++)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có muốn chuyển dữ liệu Chức Vụ đã lưu với tên " : "Do you want to change saved Position data with name " + listSuaChucVu[i].tenCu + StaticPool.language != "en-US" ? " sang tên mới " : " to the new name " + listSuaChucVu[i].tenMoi;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        AppState.configs.Try(() => AppState.configs.Repo.Employees.RenameValue("position", listSuaChucVu[i].tenCu, listSuaChucVu[i].tenMoi));
                    }
                }
            }
            if (listSuaNhom.Count > 0)
            {
                for (int i = 0; i < listSuaNhom.Count; i++)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có muốn chuyển dữ liệu Nhóm đã lưu với tên " : "Do you want to change saved Group data with name" + listSuaNhom[i].tenCu + StaticPool.language != "en-US" ? " sang tên mới " : " to the new name " + listSuaNhom[i].tenMoi;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        AppState.configs.Try(() => AppState.configs.Repo.Employees.RenameValue("group_name", listSuaNhom[i].tenCu, listSuaNhom[i].tenMoi));
                    }
                }
            }


            // Tab Lịch mở cửa đã bị ẩn nên không còn kiểm tra lịch khi lưu.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThemPhongBan_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên phòng ban" : "Department name";

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    int index = listPhongBan.FindStringExact(frm.ThongTin);
                    if (index == -1) //them mới
                    {
                        listPhongBan.Items.Add(frm.ThongTin);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên phòng ban này" : "This department name already exists";

                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaPhongBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (listPhongBan.Items.Count > 0 && listPhongBan.SelectedItem != null)
                {
                    frmThongTin frm = new frmThongTin();
                    frm.TieuDe = StaticPool.language != "en-US" ? "Tên phòng ban" : "Department name";

                    frm.ThongTin = listPhongBan.SelectedItem.ToString();

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        int index = listPhongBan.FindStringExact(frm.ThongTin);
                        if (index == -1) //sửa tên
                        {
                            SuaTenThongTin suaTenThongTin = new SuaTenThongTin();
                            suaTenThongTin.tenCu = listPhongBan.SelectedItem.ToString();
                            suaTenThongTin.tenMoi = frm.ThongTin;
                            listSuaPhongBan.Add(suaTenThongTin);

                            listPhongBan.Items[listPhongBan.SelectedIndex] = frm.ThongTin;

                        }
                        else
                        {
                            frmMessage frm2 = new frmMessage();
                            frm2.Message = StaticPool.language != "en-US" ? "Đã có tên phòng ban này" : "This department name already exists";
                            frm2.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaPhongBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (listPhongBan.Items.Count > 1 && listPhongBan.SelectedItem != null)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        listPhongBan.Items.RemoveAt(listPhongBan.SelectedIndex);
                    }
                }
                else
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Phải có tối thiểu 1 phòng ban" : "Must have at least 1 department";

                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnThemChucVu_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên chức vụ" : "Position name";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Find the string in ListBox2.
                    int index = listChucVu.FindStringExact(frm.ThongTin);
                    if (index == -1) //them mới
                    {
                        listChucVu.Items.Add(frm.ThongTin);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên chức vụ này" : "This position name already exists";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaChucVu_Click(object sender, EventArgs e)
        {
            try
            {
                if (listChucVu.Items.Count > 0 && listChucVu.SelectedItem != null)
                {
                    frmThongTin frm = new frmThongTin();
                    frm.TieuDe = StaticPool.language != "en-US" ? "Tên chức vụ" : "Position name";
                    frm.ThongTin = listChucVu.SelectedItem.ToString();

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        int index = listChucVu.FindStringExact(frm.ThongTin);
                        if (index == -1) //sửa tên
                        {
                            SuaTenThongTin suaTenThongTin = new SuaTenThongTin();
                            suaTenThongTin.tenCu = listChucVu.SelectedItem.ToString();
                            suaTenThongTin.tenMoi = frm.ThongTin;
                            listSuaChucVu.Add(suaTenThongTin);

                            listChucVu.Items[listChucVu.SelectedIndex] = frm.ThongTin;
                        }
                        else
                        {
                            frmMessage frm2 = new frmMessage();
                            frm2.Message = StaticPool.language != "en-US" ? "Đã có tên chức vụ này" : "This position name already exists";
                            frm2.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaChucVu_Click(object sender, EventArgs e)
        {
            try
            {
                if (listChucVu.Items.Count > 1 && listChucVu.SelectedItem != null)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        listChucVu.Items.RemoveAt(listChucVu.SelectedIndex);
                    }
                }
                else
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Phải có tối thiểu 1 chức vụ" : "Must have at least 1 position";
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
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
                Configuration.logger.Error(ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnThemDiaDiem_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên địa điêm" : "Location";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Find the string in ListBox2.
                    int index = listDiaDiem.FindStringExact(frm.ThongTin);
                    if (index == -1) //them mới
                    {
                        listDiaDiem.Items.Add(frm.ThongTin);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên địa điểm này" : "This location name already exists";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaDiaDiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listDiaDiem.Items.Count > 0 && listDiaDiem.SelectedItem != null)
                {
                    frmThongTin frm = new frmThongTin();
                    frm.TieuDe = StaticPool.language != "en-US" ? "Tên địa điêm" : "Location";
                    frm.ThongTin = listDiaDiem.SelectedItem.ToString();

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        int index = listDiaDiem.FindStringExact(frm.ThongTin);
                        if (index == -1) //sửa tên
                        {
                            listDiaDiem.Items[listDiaDiem.SelectedIndex] = frm.ThongTin;
                        }
                        else
                        {
                            frmMessage frm2 = new frmMessage();
                            frm2.Message = StaticPool.language != "en-US" ? "Đã có tên địa điểm này" : "This location name already exists";
                            frm2.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaDiaDiem_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    listDiaDiem.Items.RemoveAt(listDiaDiem.SelectedIndex);
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
            }
        }

        ///////////////////////////////////////////////////////////////
        private void btnThemLich_Click(object sender, EventArgs e)
        {
            try
            {
                resetLichMoCua();
                lblThemMoi.Visible = true;
                lblThemMoi.Text = StaticPool.language != "en-US" ? "Lưu mới" : "Add";
                panelLichMoCua.Enabled = true;
                btnLuu.Text = StaticPool.language != "en-US" ? "Lưu mới" : "Add";
                if (dataGridViewLichMoCua.RowCount == 0)
                {
                    chkActive.Checked = true;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        string tenLichSua = "";
        private void btnSuaLich_Click(object sender, EventArgs e)
        {
            try
            {
                resetLichMoCua();

                lblThemMoi.Visible = true;
                lblThemMoi.Text = StaticPool.language != "en-US" ? "Sửa lịch" : "Save";
                panelLichMoCua.Enabled = true;
                btnLuu.Text = StaticPool.language != "en-US" ? "Lưu sửa" : "Save";
                if (dataGridViewLichMoCua.RowCount == 0)
                {
                    chkActive.Checked = true;
                }

                Int64 idEvent = Convert.ToInt64(dataGridViewLichMoCua.CurrentRow.Cells["IDColumn"].Value.ToString());
                DataTable dt = AppState.configs.Try(() => AppState.configs.Repo.Schedules.GetTableById(idEvent), (DataTable)null);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    txtTenLich.Text = dtr["name"].ToString();
                    tenLichSua = dtr["name"].ToString();
                    chkActive.Checked = Convert.ToBoolean(dtr["is_active"].ToString());
                    #region lịch thứ 2
                    string thu2SQL = dtr["monday_schedule"].ToString();
                    if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu2SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT2.Rows.Add(dataGridViewT2.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 3
                    string thu3SQL = dtr["tuesday_schedule"].ToString();
                    if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu3SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT3.Rows.Add(dataGridViewT3.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 4
                    string thu4SQL = dtr["wednesday_schedule"].ToString();
                    if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu4SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT4.Rows.Add(dataGridViewT4.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 5
                    string thu5SQL = dtr["thursday_schedule"].ToString();
                    if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu5SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT5.Rows.Add(dataGridViewT5.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 6
                    string thu6SQL = dtr["friday_schedule"].ToString();
                    if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu6SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT6.Rows.Add(dataGridViewT6.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 7
                    string thu7SQL = dtr["saturday_schedule"].ToString();
                    if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu7SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT7.Rows.Add(dataGridViewT7.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch chủ nhật
                    string chuNhatSQL = dtr["sunday_schedule"].ToString();
                    if (chuNhatSQL != "" && chuNhatSQL.Contains("[") && chuNhatSQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(chuNhatSQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewCN.Rows.Add(dataGridViewCN.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaLich_Click(object sender, EventArgs e)
        {
            try
            {
                Int64 idEvent = Convert.ToInt64(dataGridViewLichMoCua.CurrentRow.Cells["IDColumn"].Value.ToString());
                int countNhanVien = 0;
                for (int i = 0; i < AppState.configs.nhanViens.Count; i++)
                {
                    if (AppState.configs.nhanViens[i].IDLichMoCua == idEvent)
                        countNhanVien++;
                }
                frmQuestion frm = new frmQuestion();
                if (countNhanVien == 0)
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá Lịch này không?" : "Are you sure you want to delete this information?";
                else
                    frm.Message = StaticPool.language != "en-US" ? "Đang có " + countNhanVien.ToString() + " nhân viên sử dụng lịch này. Nếu xoá, lịch mở cửa của các nhân viên này sẽ được chuyển sang Lịch chung. Bạn có chắc muốn xoá không?" : "There are " + countNhanVien.ToString() + " employees using this calendar. If deleted, the opening schedules of these employees will be transferred to the General Calendar. Are you sure you want to delete?";

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string tenLich = dataGridViewLichMoCua.CurrentRow.Cells["TenLichColumn"].Value.ToString();
                    if (AppState.configs.Try(() => AppState.configs.Repo.Schedules.Delete(idEvent)))
                    {
                        string mota = StaticPool.language != "en-US" ? "Xoá lịch mở cửa : " : "Delete schedule: " + tenLich + "; " + AppState.configs.currentUser.Name;
                        AppState.configs.GhiLog(mota);

                        dataGridViewLichMoCua.Rows.RemoveAt(dataGridViewLichMoCua.CurrentRow.Index);
                        for (int i = 0; i < AppState.configs.nhanViens.Count; i++)
                        {
                            if (AppState.configs.nhanViens[i].IDLichMoCua == idEvent)
                            {
                                AppState.configs.nhanViens[i].IDLichMoCua = -1;
                                AppState.configs.EditNhanVien(AppState.configs.nhanViens[i]);
                            }
                        }
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Có lỗi" : "Error";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridViewLichMoCua_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSuaLich_Click(null, null);
        }

        private void resetLichMoCua()
        {
            try
            {
                tenLichSua = "";
                lblThemMoi.Visible = false;

                txtTenLich.Text = "";
                chkActive.Checked = false;
                dataGridViewT2.Rows.Clear();
                dataGridViewT3.Rows.Clear();
                dataGridViewT4.Rows.Clear();
                dataGridViewT5.Rows.Clear();
                dataGridViewT6.Rows.Clear();
                dataGridViewT7.Rows.Clear();
                dataGridViewCN.Rows.Clear();
                tabControl2.SelectedIndex = 0;
                panelLichMoCua.Enabled = false;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                //lưu mới
                if (txtTenLich.Text != "")
                {
                    #region thu2
                    string thu2 = "";
                    if (dataGridViewT2.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT2.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT2.Rows[i].Cells["dateTimeFromThu2Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT2.Rows[i].Cells["dateTimeToThu2Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu2 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu3
                    string thu3 = "";
                    if (dataGridViewT3.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT3.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT3.Rows[i].Cells["dateTimeFromThu3Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT3.Rows[i].Cells["dateTimeToThu3Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu3 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu4
                    string thu4 = "";
                    if (dataGridViewT4.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT4.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT4.Rows[i].Cells["dateTimeFromThu4Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT4.Rows[i].Cells["dateTimeToThu4Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu4 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu5
                    string thu5 = "";
                    if (dataGridViewT5.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT5.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT5.Rows[i].Cells["dateTimeFromThu5Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT5.Rows[i].Cells["dateTimeToThu5Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu5 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu6
                    string thu6 = "";
                    if (dataGridViewT6.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT6.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT6.Rows[i].Cells["dateTimeFromThu6Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT6.Rows[i].Cells["dateTimeToThu6Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu6 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu7
                    string thu7 = "";
                    if (dataGridViewT7.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT7.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT7.Rows[i].Cells["dateTimeFromThu7Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT7.Rows[i].Cells["dateTimeToThu7Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu7 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region chunhat
                    string chuNhat = "";
                    if (dataGridViewCN.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewCN.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewCN.Rows[i].Cells["dateTimeFromCNColumn"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewCN.Rows[i].Cells["dateTimeToCNColumn"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        chuNhat = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion

                    if (chkActive.Checked)
                    {
                        //reset tất cả lịch active bằng lịch active mới
                        AppState.configs.Try(() => { AppState.configs.Repo.Schedules.DeactivateAll(); return true; });
                        //xoá hết trạng thái kích hoạt
                        for (int i = 0; i < dataGridViewLichMoCua.Rows.Count; i++)
                        {
                            dataGridViewLichMoCua.Rows[i].Cells["TrangThaiColumn"].Value = "";
                        }
                    }
                    string trangThai = "";
                    if (chkActive.Checked)
                        trangThai = StaticPool.language != "en-US" ? "Kích hoạt" : "Actived";

                    string nameBtn = StaticPool.language != "en-US" ? "Lưu mới" : "Add";
                    if (btnLuu.Text == nameBtn)
                    {
                        //kiểm tra tên lịch với các tên lịch đã lưu
                        LichMoCua lichMoCua = AppState.configs.lichMoCuas.GetLichMoCuaByTenLich(txtTenLich.Text);
                        if (lichMoCua != null)
                        {
                            frmMessage frm = new frmMessage();
                            frm.Message = StaticPool.language != "en-US" ? "Đã có lịch mở cửa sử dụng tên này" : "Exist name";
                            frm.ShowDialog(this);
                            return;
                        }

                        //lưu mới
                        object ob = AppState.configs.Try(() => (object)AppState.configs.Repo.Schedules.Insert(new DoorScheduleRecord { Name = txtTenLich.Text, CreatedAt = AppState.configs.ServerTimeNow, CreatedBy = AppState.configs.currentUser.Name, IsActive = chkActive.Checked, MondaySchedule = thu2, TuesdaySchedule = thu3, WednesdaySchedule = thu4, ThursdaySchedule = thu5, FridaySchedule = thu6, SaturdaySchedule = thu7, SundaySchedule = chuNhat, Note = "" }), (object)null);
                        if (ob != null)
                        {
                            string mota = StaticPool.language != "en-US" ? "Thêm lịch mở cửa mới : " : "Add new schedule: " + txtTenLich.Text + "; " + AppState.configs.currentUser.Name;
                            AppState.configs.GhiLog(mota);


                            dataGridViewLichMoCua.Rows.Add(dataGridViewLichMoCua.RowCount + 1, ob.ToString(), txtTenLich.Text, trangThai);
                            dataGridViewLichMoCua.CurrentCell = dataGridViewLichMoCua[0, dataGridViewLichMoCua.RowCount - 1];
                            resetLichMoCua();
                        }
                    }
                    else
                    {
                        if (txtTenLich.Text != tenLichSua)
                        {
                            LichMoCua lichMoCua = AppState.configs.lichMoCuas.GetLichMoCuaByTenLich(txtTenLich.Text);
                            if (lichMoCua != null)
                            {
                                frmMessage frm = new frmMessage();
                                frm.Message = StaticPool.language != "en-US" ? "Đã có lịch mở cửa sử dụng tên này" : "Exist name";
                                frm.ShowDialog(this);
                                return;
                            }
                        }

                        //lưu sửa
                        Int64 idEvent = Convert.ToInt64(dataGridViewLichMoCua.CurrentRow.Cells["IDColumn"].Value.ToString());
                        if (AppState.configs.Try(() => { var lich = AppState.configs.Repo.Schedules.Get(idEvent); if (lich == null) return false; lich.Name = txtTenLich.Text; lich.CreatedAt = AppState.configs.ServerTimeNow; lich.CreatedBy = AppState.configs.currentUser.Name; lich.IsActive = chkActive.Checked; lich.MondaySchedule = thu2; lich.TuesdaySchedule = thu3; lich.WednesdaySchedule = thu4; lich.ThursdaySchedule = thu5; lich.FridaySchedule = thu6; lich.SaturdaySchedule = thu7; lich.SundaySchedule = chuNhat; return AppState.configs.Repo.Schedules.Update(lich); }))
                        {
                            string mota = StaticPool.language != "en-US" ? "Sửa lịch mở cửa: " : "Update schedule: " + txtTenLich.Text + "; " + AppState.configs.currentUser.Name;
                            AppState.configs.GhiLog(mota);

                            dataGridViewLichMoCua.CurrentRow.Cells["TenLichColumn"].Value = txtTenLich.Text;
                            dataGridViewLichMoCua.CurrentRow.Cells["TrangThaiColumn"].Value = trangThai;
                            resetLichMoCua();
                        }
                    }

                    isCoThayDoi = true;
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa có tên lịch" : "No schedule name yet";

                    frm.ShowDialog(this);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            resetLichMoCua();
        }

        //////////////////////////////////////////////////////////////

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                frmLichMoCua frm = new frmLichMoCua();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                    switch (tabControl2.SelectedTab.Name)
                    {
                        case "tabThu2":
                            dataGridViewT2.Rows.Add(dataGridViewT2.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu3":
                            dataGridViewT3.Rows.Add(dataGridViewT3.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu4":
                            dataGridViewT4.Rows.Add(dataGridViewT4.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu5":
                            dataGridViewT5.Rows.Add(dataGridViewT5.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu6":
                            dataGridViewT6.Rows.Add(dataGridViewT6.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu7":
                            dataGridViewT7.Rows.Add(dataGridViewT7.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabChuNhat":
                            dataGridViewCN.Rows.Add(dataGridViewCN.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                frmLichMoCua frm = new frmLichMoCua();
                switch (tabControl2.SelectedTab.Name)
                {
                    case "tabThu2":
                        if (dataGridViewT2.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT2.CurrentRow.Cells["dateTimeFromThu2Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT2.CurrentRow.Cells["dateTimeToThu2Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT2.CurrentRow.Cells["LichThu2Column"].Value = lichMoCua;
                                dataGridViewT2.CurrentRow.Cells["dateTimeFromThu2Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT2.CurrentRow.Cells["dateTimeToThu2Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu3":
                        if (dataGridViewT3.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT3.CurrentRow.Cells["dateTimeFromThu3Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT3.CurrentRow.Cells["dateTimeToThu3Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT3.CurrentRow.Cells["LichThu3Column"].Value = lichMoCua;
                                dataGridViewT3.CurrentRow.Cells["dateTimeFromThu3Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT3.CurrentRow.Cells["dateTimeToThu3Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu4":
                        if (dataGridViewT4.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT4.CurrentRow.Cells["dateTimeFromThu4Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT4.CurrentRow.Cells["dateTimeToThu4Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT4.CurrentRow.Cells["LichThu4Column"].Value = lichMoCua;
                                dataGridViewT4.CurrentRow.Cells["dateTimeFromThu4Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT4.CurrentRow.Cells["dateTimeToThu4Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu5":
                        if (dataGridViewT5.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT5.CurrentRow.Cells["dateTimeFromThu5Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT5.CurrentRow.Cells["dateTimeToThu5Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT5.CurrentRow.Cells["LichThu5Column"].Value = lichMoCua;
                                dataGridViewT5.CurrentRow.Cells["dateTimeFromThu5Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT5.CurrentRow.Cells["dateTimeToThu5Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu6":
                        if (dataGridViewT6.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT6.CurrentRow.Cells["dateTimeFromThu6Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT6.CurrentRow.Cells["dateTimeToThu6Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT6.CurrentRow.Cells["LichThu6Column"].Value = lichMoCua;
                                dataGridViewT6.CurrentRow.Cells["dateTimeFromThu6Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT6.CurrentRow.Cells["dateTimeToThu6Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu7":
                        if (dataGridViewT7.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT7.CurrentRow.Cells["dateTimeFromThu7Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT7.CurrentRow.Cells["dateTimeToThu7Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT7.CurrentRow.Cells["LichThu7Column"].Value = lichMoCua;
                                dataGridViewT7.CurrentRow.Cells["dateTimeFromThu7Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT7.CurrentRow.Cells["dateTimeToThu7Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabChuNhat":
                        if (dataGridViewCN.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewCN.CurrentRow.Cells["dateTimeFromThuCNColumn"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewCN.CurrentRow.Cells["dateTimeToThuCNColumn"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewCN.CurrentRow.Cells["LichCNColumn"].Value = lichMoCua;
                                dataGridViewCN.CurrentRow.Cells["dateTimeFromCNColumn"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewCN.CurrentRow.Cells["dateTimeToCNColumn"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;

                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                switch (tabControl2.SelectedTab.Name)
                {
                    case "tabThu2":
                        dataGridViewT2.Rows.RemoveAt(dataGridViewT2.CurrentRow.Index);
                        break;
                    case "tabThu3":
                        dataGridViewT3.Rows.RemoveAt(dataGridViewT3.CurrentRow.Index);
                        break;
                    case "tabThu4":
                        dataGridViewT4.Rows.RemoveAt(dataGridViewT4.CurrentRow.Index);
                        break;
                    case "tabThu5":
                        dataGridViewT5.Rows.RemoveAt(dataGridViewT5.CurrentRow.Index);
                        break;
                    case "tabThu6":
                        dataGridViewT6.Rows.RemoveAt(dataGridViewT6.CurrentRow.Index);
                        break;
                    case "tabThu7":
                        dataGridViewT7.Rows.RemoveAt(dataGridViewT7.CurrentRow.Index);
                        break;
                    case "tabChuNhat":
                        dataGridViewCN.Rows.RemoveAt(dataGridViewCN.CurrentRow.Index);
                        break;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnApDungChoNgayKhac_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frmLichMoCuaCacNgayKhac frm2 = new frmLichMoCuaCacNgayKhac();
                List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                switch (tabControl2.SelectedTab.Name)
                {
                    case "tabThu2":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 2 cho các ngày khác ?" : "Do you want to reserve Monday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 2 CHO NGÀY KHÁC" : "APPLY MONDAY FOR ANOTHER DAY";
                        frm2.Thu2 = true;
                        for (int i = 0; i < dataGridViewT2.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT2.Rows[i].Cells["dateTimeFromThu2Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT2.Rows[i].Cells["dateTimeToThu2Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu3":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 3 cho các ngày khác ?" : "Do you want to reserve Tuesday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 3 CHO NGÀY KHÁC" : "APPLY TUESDAY FOR ANOTHER DAY";
                        frm2.Thu3 = true;
                        for (int i = 0; i < dataGridViewT3.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT3.Rows[i].Cells["dateTimeFromThu3Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT3.Rows[i].Cells["dateTimeToThu3Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu4":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 4 cho các ngày khác ?" : "Do you want to reserve Wednesday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 4 CHO NGÀY KHÁC" : "APPLY WEDNESDAY FOR ANOTHER DAY";
                        frm2.Thu4 = true;
                        for (int i = 0; i < dataGridViewT4.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT4.Rows[i].Cells["dateTimeFromThu4Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT4.Rows[i].Cells["dateTimeToThu4Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu5":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 5 cho các ngày khác ?" : "Do you want to reserve Thursday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 5 CHO NGÀY KHÁC" : "APPLY THURSDAY FOR ANOTHER DAY";
                        frm2.Thu5 = true;
                        for (int i = 0; i < dataGridViewT5.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT5.Rows[i].Cells["dateTimeFromThu5Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT5.Rows[i].Cells["dateTimeToThu5Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu6":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 6 cho các ngày khác ?" : "Do you want to reserve Friday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 6 CHO NGÀY KHÁC" : "APPLY FRIDAY FOR ANOTHER DAY";
                        frm2.Thu6 = true;
                        for (int i = 0; i < dataGridViewT6.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT6.Rows[i].Cells["dateTimeFromThu6Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT6.Rows[i].Cells["dateTimeToThu6Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu7":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 7 cho các ngày khác ?" : "Do you want to reserve Saturday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 7 CHO NGÀY KHÁC" : "APPLY SATURDAY FOR ANOTHER DAY";
                        frm2.Thu7 = true;
                        for (int i = 0; i < dataGridViewT7.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT7.Rows[i].Cells["dateTimeFromThu7Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT7.Rows[i].Cells["dateTimeToThu7Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabChuNhat":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày chủ nhật cho các ngày khác ?" : "Do you want to reserve Sunday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH CHỦ NHẬT CHO NGÀY KHÁC" : "APPLY SUNDAY FOR ANOTHER DAY";
                        frm2.ChuNhat = true;
                        for (int i = 0; i < dataGridViewCN.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewCN.Rows[i].Cells["dateTimeFromCNColumn"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewCN.Rows[i].Cells["dateTimeToCNColumn"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                }

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (listLichMoCua.Count > 0 && frm2.ShowDialog() == DialogResult.OK)
                    {
                        if (frm2.Thu2 && !frm2.TieuDe.Contains("THỨ 2") && !frm2.TieuDe.Contains("MONDAY"))
                        {
                            dataGridViewT2.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT2.Rows.Add(dataGridViewT2.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu3 && !frm2.TieuDe.Contains("THỨ 3") && !frm2.TieuDe.Contains("TUESDAY"))
                        {
                            dataGridViewT3.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT3.Rows.Add(dataGridViewT3.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu4 && !frm2.TieuDe.Contains("THỨ 4") && !frm2.TieuDe.Contains("WEDNESDAY"))
                        {
                            dataGridViewT4.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT4.Rows.Add(dataGridViewT4.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu5 && !frm2.TieuDe.Contains("THỨ 5") && !frm2.TieuDe.Contains("THURSDAY"))
                        {
                            dataGridViewT5.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT5.Rows.Add(dataGridViewT5.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu6 && !frm2.TieuDe.Contains("THỨ 6") && !frm2.TieuDe.Contains("FRIDAY"))
                        {
                            dataGridViewT6.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT6.Rows.Add(dataGridViewT6.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu7 && !frm2.TieuDe.Contains("THỨ 7") & !frm2.TieuDe.Contains("SATURDAY"))
                        {
                            dataGridViewT7.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT7.Rows.Add(dataGridViewT7.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.ChuNhat && !frm2.TieuDe.Contains("CHỦ NHẬT") && !frm2.TieuDe.Contains("SUNDAY"))
                        {
                            dataGridViewCN.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewCN.Rows.Add(dataGridViewCN.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridViewT2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua_Click(null, null);
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
