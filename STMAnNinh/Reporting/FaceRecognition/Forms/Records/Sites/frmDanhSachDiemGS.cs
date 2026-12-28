using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;

namespace STM_KhaiThac_AnNinh.Forms.Records.Sites
{
    /// <summary>Danh sách điểm giám sát: nút Thêm phía trên danh sách, Sửa/Xóa là icon trên từng dòng.</summary>
    public partial class frmDanhSachDiemGS : Form
    {
        public bool isCoThayDoi = false;

        static bool En { get { return StaticPool.language == "en-US"; } }
        static string T(string vi, string en) { return En ? en : vi; }

        public frmDanhSachDiemGS()
        {
            InitializeComponent();
            dataGridView1.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, T("Sửa điểm giám sát", "Edit location"));
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, T("Xóa điểm giám sát", "Delete location"));
            AppTheme.EnableActionColumns(dataGridView1);
            // Danh sách chỉ hiện STT, Mã, Tên, Trạng thái và các nút thao tác (ID/cột khác vẫn giữ trong lưới để tra cứu).
            foreach (DataGridViewColumn c in new[] { MoTaDiemGS, MoTaHuongGS, DonViQuanLy, GhiChu, KinhDo, ViDo, DonViKhaiThac, IPDIemGS, IPMayVMS, IPMayXuLy }) c.Visible = false;

            if (En)
            {
                Text = "Monitoring locations";
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtSearch, "Search by code or name...");
                btnAdd.Text = "Add location";
                btnClose.Text = "Close";
                MaSoDiemGS.HeaderText = "Location code";
                TenDiemGS.HeaderText = "Location name";
                MoTaDiemGS.HeaderText = "Location description";
                MoTaHuongGS.HeaderText = "Direction";
                DonViQuanLy.HeaderText = "Managing unit";
                GhiChu.HeaderText = "Note";
                KinhDo.HeaderText = "Longitude";
                ViDo.HeaderText = "Latitude";
                DonViKhaiThac.HeaderText = "Operating unit";
                IPDIemGS.HeaderText = "Location IP";
                IPMayVMS.HeaderText = "VMS IP";
                IPMayXuLy.HeaderText = "Processor IP";
                TrangThaiSuDung.HeaderText = "Status";
            }
        }

        static bool CanEdit { get { return PermissionGuard.Has(PermissionGuard.CheckpointManage); } }

        private void frmDanhSachDiemGS_Load(object sender, EventArgs e)
        {
            btnAdd.Visible = CanEdit;
            colEdit.Visible = colDelete.Visible = CanEdit;
            DisplayDiemGiamSat(true);
        }

        // Display (reload = nạp lại từ DB; ngược lại chỉ lọc lại danh sách đang có)
        private void DisplayDiemGiamSat(bool reload)
        {
            if (reload) MonitorPointService.LoadDiemGS();
            string kw = (txtSearch.Text ?? "").Trim().ToLowerInvariant();

            dataGridView1.SuspendLayout();
            dataGridView1.Rows.Clear();
            int i = 0;
            foreach (DiemGS d in MonitorPointService.diemGSs)
            {
                if (kw.Length > 0 &&
                    d.MaSoDiemGS.ToString().ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) < 0 &&
                    (d.TenDiemGS ?? "").ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) < 0 &&
                    (d.MoTaDiemGS ?? "").ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) < 0) continue;

                i++;
                dataGridView1.Rows.Add(i.ToString(),
                    d.ID.ToString(),
                    d.MaSoDiemGS.ToString(),
                    d.TenDiemGS,
                    d.MoTaDiemGS,
                    d.MoTaHuongGS,
                    d.DonViQuanLy,
                    d.GhiChu,
                    STM_KhaiThac_AnNinh.Core.Maps.MapView.FormatCoordinate(d.KinhDo),
                    STM_KhaiThac_AnNinh.Core.Maps.MapView.FormatCoordinate(d.ViDo),
                    d.DonViKhaiThac,
                    d.IPDiemGiamSat,
                    d.IPMayVMS,
                    d.IPMayXuLy,
                    TrangThaiText(d.TrangThaiSuDung));
            }
            dataGridView1.ResumeLayout();
            if (dataGridView1.RowCount > 0) dataGridView1.ClearSelection();
            lblCount.Text = En ? "Total: " + i + " location(s)" : "Tổng số: " + i + " điểm giám sát";
        }

        // 0 chưa xác định, 1 sử dụng (đang hoạt động), 2 không sử dụng
        static string TrangThaiText(int trangThai)
        {
            switch (trangThai)
            {
                case 1: return T("Hoạt động", "Active");
                case 2: return T("Không hoạt động", "Inactive");
                default: return T("Chưa xác định", "Undefined");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { DisplayDiemGiamSat(false); }

        static void Warn(string vi, string en)
        {
            MessageBox.Show(StaticPool.language != "en-US" ? vi : en, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (frmChiTietDiemGS frm = new frmChiTietDiemGS())
            {
                while (frm.ShowDialog(this) == DialogResult.OK)
                {
                    if (MonitorPointService.diemGSs.GetDiemGiamSatByMaSoDiemGS(frm.DiemGiamSat.MaSoDiemGS) != null)
                    {
                        Warn(Lang.T("Đã tồn tại mã điểm giám sát này trong danh sách điểm giám sát.\nHãy nhập mã điểm giám sát khác."),
                             "This location code already exists in the location list.\nPlease enter another location code.");
                        continue;
                    }
                    if (MonitorPointService.diemGSs.GetDiemGiamSatByTenDiemGS(frm.DiemGiamSat.TenDiemGS) != null)
                    {
                        Warn(Lang.T("Đã tồn tại tên điểm giám sát này trong danh sách điểm giám sát.\nHãy nhập tên điểm giám sát khác."),
                             "This location already exists in the location list.\nPlease enter another location name.");
                        continue;
                    }

                    if (MonitorPointService.AddDiemGS(frm.DiemGiamSat))
                    {
                        isCoThayDoi = true;
                        DisplayDiemGiamSat(true);
                        AppLog.Add(LogType.Info, LogModule.UI, "Them diem giam sat", data: new { tenDiemGS = frm.DiemGiamSat.TenDiemGS });
                    }
                    break;
                }
            }
        }

        private DiemGS DiemGSAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridView1.RowCount) return null;
            int id = Convert.ToInt32(dataGridView1.Rows[rowIndex].Cells["ID"].Value);
            return MonitorPointService.diemGSs.GetDiemGiamSatByID(id);
        }

        private void EditAt(int rowIndex)
        {
            if (!CanEdit) return;
            DiemGS diemGiamSat = DiemGSAt(rowIndex);
            if (diemGiamSat == null) return;

            using (frmChiTietDiemGS frm = new frmChiTietDiemGS())
            {
                frm.DiemGiamSat = diemGiamSat;
                while (frm.ShowDialog(this) == DialogResult.OK)
                {
                    if (diemGiamSat.MaSoDiemGS != frm.DiemGiamSat.MaSoDiemGS &&
                        MonitorPointService.diemGSs.GetDiemGiamSatByMaSoDiemGS(frm.DiemGiamSat.MaSoDiemGS) != null)
                    {
                        Warn(Lang.T("Đã tồn tại mã điểm giám sát này trong danh sách điểm giám sát.\nHãy nhập mã điểm giám sát khác."),
                             "This location code already exists in the location list.\nPlease enter another location code.");
                        continue;
                    }
                    if (diemGiamSat.TenDiemGS != frm.DiemGiamSat.TenDiemGS &&
                        MonitorPointService.diemGSs.GetDiemGiamSatByTenDiemGS(frm.DiemGiamSat.TenDiemGS) != null)
                    {
                        Warn(Lang.T("Đã tồn tại tên điểm giám sát này trong danh sách điểm giám sát.\nHãy nhập tên điểm giám sát khác."),
                             "This location already exists in the location list.\nPlease enter another location name.");
                        continue;
                    }

                    if (MonitorPointService.EditDiemGS(diemGiamSat, frm.DiemGiamSat))
                    {
                        isCoThayDoi = true;
                        DisplayDiemGiamSat(true);
                    }
                    break;
                }
            }
        }

        private void DeleteAt(int rowIndex)
        {
            DiemGS diemGS = DiemGSAt(rowIndex);
            if (diemGS == null) return;

            if (MessageBox.Show(StaticPool.language != "en-US" ? "Bạn có thực sự muốn xóa không?" : "Do you really want to delete?", StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes
                && MonitorPointService.DeleteDiemGS(diemGS))
            {
                isCoThayDoi = true;
                DisplayDiemGiamSat(true);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string col = dataGridView1.Columns[e.ColumnIndex].Name;
            if (col == "colEdit") EditAt(e.RowIndex);
            else if (col == "colDelete") DeleteAt(e.RowIndex);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dataGridView1.Columns[e.ColumnIndex] is DataGridViewImageColumn))
                EditAt(e.RowIndex);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
