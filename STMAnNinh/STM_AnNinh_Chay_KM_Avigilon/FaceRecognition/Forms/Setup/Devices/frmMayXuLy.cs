using STM_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Setup.Devices
{
    /// <summary>
    /// Danh mục máy xử lý: xem trạng thái (nhịp tim), sửa tên / ghi chú / số camera tối đa,
    /// thêm / xóa máy, xem camera của từng máy và chuyển camera sang máy khác.
    /// Mọi truy vấn CSDL chạy nền; giao diện chỉ khóa nút và hiện tiến trình.
    /// </summary>
    public partial class frmMayXuLy : Form
    {
        static readonly Color MauOk = Color.SeaGreen;
        static readonly Color MauCanhBao = Color.DarkOrange;
        static readonly Color MauLoi = Color.Firebrick;
        static readonly Regex MatKhauTrongUrl = new Regex(@"(://)[^/@\s]+@", RegexOptions.Compiled);

        MachineRepository repo;
        List<MachineRecord> dsMay = new List<MachineRecord>();
        bool busy;
        bool dangNapLuoi;
        /// <summary>Tăng mỗi lần nạp camera; kết quả nạp cũ về muộn thì bỏ.</summary>
        int luotNapCamera;

        class MayItem
        {
            public MachineRecord May;
            public override string ToString()
            {
                string s = May.DisplayText + "  (" + May.CameraCount + (May.MaxCameras.HasValue ? "/" + May.MaxCameras : "") + " camera)";
                if (!May.IsActive) s += "  — ngừng sử dụng";
                return s;
            }
        }

        public frmMayXuLy()
        {
            InitializeComponent();
            dgvMay.EnableDoubleBuffer();   // cuộn bảng cho mượt
            dgvCamera.EnableDoubleBuffer();   // cuộn bảng cho mượt
            dgvMay.AutoGenerateColumns = false;
            dgvCamera.AutoGenerateColumns = false;
        }

        /// <summary>Máy xử lý của máy tính đang chạy phần mềm.</summary>
        static int? MayHienTai
        {
            get { return DatabaseBootstrap.Current != null ? DatabaseBootstrap.Current.MachineId : null; }
        }

        MachineRecord MayDangChon
        {
            get { return dgvMay.CurrentRow != null ? dgvMay.CurrentRow.DataBoundItem as MachineRecord : null; }
        }

        #region nạp dữ liệu
        private async void frmMayXuLy_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            repo = AppState.configs.Repo.Machines;
            HienChiTiet(null);
            await NapMayAsync(MayHienTai);
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            MachineRecord may = MayDangChon;
            await NapMayAsync(may != null ? may.Id : MayHienTai);
        }

        async Task NapMayAsync(int? chonId)
        {
            SetBusy(true);
            HienTrangThai("Đang đọc danh sách máy xử lý...", SystemColors.ControlText);
            List<MachineRecord> list = null;
            string loi = null;
            try
            {
                list = await Task.Run(() => repo.GetAll());
            }
            catch (Exception ex)
            {
                loi = UserError.Text(ex);
                AppLog.Add(LogType.Error, LogModule.UI, "Đọc danh sách máy xử lý lỗi", ex);
            }
            finally
            {
                SetBusy(false);
            }
            if (IsDisposed) return;

            if (list == null)
            {
                HienTrangThai("Không đọc được danh sách máy xử lý: " + loi, MauLoi);
                return;
            }

            dsMay = list;
            dangNapLuoi = true;
            try
            {
                dgvMay.DataSource = null;
                dgvMay.DataSource = list;
                int idx = chonId.HasValue ? list.FindIndex(m => m.Id == chonId.Value) : -1;
                if (idx < 0 && list.Count > 0) idx = 0;
                if (idx >= 0)
                    dgvMay.CurrentCell = dgvMay.Rows[idx].Cells[0];
            }
            finally
            {
                dangNapLuoi = false;
            }
            ChonMayThayDoi();

            int online = list.Count(m => m.IsOnline);
            HienTrangThai(list.Count + " máy xử lý, " + online + " máy đang chạy, " + list.Sum(m => m.CameraCount) + " camera đã gán.", MauOk);
        }

        void ChonMayThayDoi()
        {
            MachineRecord may = MayDangChon;
            HienChiTiet(may);
            NapMayDich(may);
            var _ = NapCameraAsync(may);
        }

        async Task NapCameraAsync(MachineRecord may)
        {
            int luot = ++luotNapCamera;
            dgvCamera.DataSource = null;
            if (may == null)
            {
                grpCamera.Text = "Camera của máy đang chọn";
                CapNhatNut();
                return;
            }
            grpCamera.Text = "Camera của máy " + may.DisplayText + " — đang đọc...";

            List<MachineCameraRow> cams = null;
            string loi = null;
            try
            {
                int id = may.Id;
                cams = await Task.Run(() => repo.GetCameras(id));
            }
            catch (Exception ex)
            {
                loi = UserError.Text(ex);
                AppLog.Add(LogType.Error, LogModule.UI, "Đọc camera của máy xử lý lỗi", ex);
            }
            if (IsDisposed || luot != luotNapCamera) return;

            if (cams == null)
            {
                grpCamera.Text = "Camera của máy " + may.DisplayText;
                HienTrangThai("Không đọc được camera của máy " + may.Id + ": " + loi, MauLoi);
                CapNhatNut();
                return;
            }
            grpCamera.Text = "Camera của máy " + may.DisplayText + " (" + cams.Count + ")";
            dgvCamera.DataSource = cams;
            dgvCamera.ClearSelection();
            CapNhatNut();
        }

        void NapMayDich(MachineRecord nguon)
        {
            object cu = cboMayDich.SelectedItem;
            int? idCu = cu is MayItem ? ((MayItem)cu).May.Id : (int?)null;

            cboMayDich.BeginUpdate();
            cboMayDich.Items.Clear();
            foreach (MachineRecord m in dsMay)
                if (nguon == null || m.Id != nguon.Id)
                    cboMayDich.Items.Add(new MayItem { May = m });
            cboMayDich.EndUpdate();

            for (int i = 0; i < cboMayDich.Items.Count; i++)
                if (((MayItem)cboMayDich.Items[i]).May.Id == idCu)
                    cboMayDich.SelectedIndex = i;
            CapNhatNut();
        }
        #endregion

        #region hiển thị
        void HienTrangThai(string text, Color color)
        {
            lblTrangThai.Text = text;
            lblTrangThai.ForeColor = color;
            toolTip.SetToolTip(lblTrangThai, text);
        }

        void SetBusy(bool value)
        {
            busy = value;
            progressBar.Visible = value;
            UseWaitCursor = value;
            btnLamMoi.Enabled = !value;
            CapNhatNut();
        }

        void HienChiTiet(MachineRecord may)
        {
            bool co = may != null;
            lblSoMayGiaTri.Text = co ? may.Id + (may.Id == MayHienTai ? "  (máy tính này)" : "") : "–";
            txtTen.Text = co ? may.Name : "";
            numMaxCam.Value = co && may.MaxCameras.HasValue ? Math.Min(numMaxCam.Maximum, Math.Max(0, may.MaxCameras.Value)) : 0;
            txtGhiChu.Text = co ? may.Note : "";
            chkHoatDong.Checked = !co || may.IsActive;
            txtTen.Enabled = numMaxCam.Enabled = txtGhiChu.Enabled = chkHoatDong.Enabled = co;
            CapNhatNut();
        }

        void CapNhatNut()
        {
            MachineRecord may = MayDangChon;
            btnThem.Enabled = !busy && repo != null;
            btnLuu.Enabled = !busy && may != null;

            string lyDoKhongXoa = null;
            if (may != null)
            {
                if (may.Id == MayHienTai) lyDoKhongXoa = "Không xóa được máy xử lý của chính máy tính này.";
                else if (may.CameraCount > 0) lyDoKhongXoa = "Máy còn " + may.CameraCount + " camera: chuyển hết camera sang máy khác trước khi xóa.";
                else if (may.IsOnline) lyDoKhongXoa = "Máy đang chạy (" + may.HostName + "): tắt phần mềm trên máy đó trước khi xóa.";
            }
            btnXoa.Enabled = !busy && may != null && lyDoKhongXoa == null;
            toolTip.SetToolTip(btnXoa, lyDoKhongXoa ?? "Xóa máy xử lý đang chọn");

            btnChuyen.Enabled = !busy && may != null && dgvCamera.SelectedRows.Count > 0 && cboMayDich.SelectedItem != null;
        }

        private void dgvMay_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNapLuoi) return;
            ChonMayThayDoi();
        }

        private void dgvCamera_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void cboMayDich_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void dgvMay_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var may = dgvMay.Rows[e.RowIndex].DataBoundItem as MachineRecord;
            if (may == null) return;

            if (!may.IsActive)
                e.CellStyle.ForeColor = SystemColors.GrayText;

            if (e.ColumnIndex == colMayTrangThai.Index)
            {
                string s = may.IsOnline ? "● Đang chạy" : (may.LastHeartbeat.HasValue ? "○ Mất kết nối" : "○ Chưa chạy");
                if (may.Id == MayHienTai) s += " (máy này)";
                e.Value = s;
                e.CellStyle.ForeColor = may.IsOnline ? MauOk : (may.LastHeartbeat.HasValue ? MauCanhBao : SystemColors.GrayText);
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colMayToiDa.Index)
            {
                e.Value = may.MaxCameras.HasValue && may.MaxCameras.Value > 0 ? may.MaxCameras.Value.ToString() : "—";
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colMaySoCamera.Index && may.MaxCameras.HasValue && may.MaxCameras.Value > 0 && may.CameraCount > may.MaxCameras.Value)
            {
                e.CellStyle.ForeColor = MauLoi;
            }
        }

        private void dgvCamera_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colCamNguon.Index && e.Value is string)
            {
                // không hiện tài khoản / mật khẩu trong đường dẫn RTSP
                e.Value = MatKhauTrongUrl.Replace((string)e.Value, "$1***@");
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colCamO.Index && e.Value == null)
            {
                e.Value = "Tự động";
                e.CellStyle.ForeColor = SystemColors.GrayText;
                e.FormattingApplied = true;
            }
        }
        #endregion

        #region thêm / sửa / xóa máy
        private async void btnThem_Click(object sender, EventArgs e)
        {
            SetBusy(true);
            HienTrangThai("Đang thêm máy xử lý...", SystemColors.ControlText);
            int? idMoi = null;
            string loi = null;
            try
            {
                idMoi = await Task.Run(() =>
                {
                    int id = repo.NextId();
                    repo.Insert(new MachineRecord { Id = id, Name = "Máy xử lý " + id, IsActive = true });
                    return id;
                });
            }
            catch (Exception ex)
            {
                loi = UserError.Text(ex);
                AppLog.Add(LogType.Error, LogModule.UI, "Thêm máy xử lý lỗi", ex);
            }
            finally
            {
                SetBusy(false);
            }
            if (IsDisposed) return;

            if (idMoi == null)
            {
                HienTrangThai("Thêm máy lỗi: " + loi, MauLoi);
                return;
            }
            AppLog.Add(LogType.Info, LogModule.UI, "Thêm máy xử lý", data: new { idMoi = idMoi });
            await NapMayAsync(idMoi);
            HienTrangThai("Đã thêm máy xử lý số " + idMoi + ". Đặt tên rồi bấm \"Lưu\".", MauOk);
            txtTen.Focus();
            txtTen.SelectAll();
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            MachineRecord may = MayDangChon;
            if (may == null) return;

            string ten = txtTen.Text.Trim();
            if (ten.Length == 0)
            {
                HienTrangThai("Nhập tên máy xử lý.", MauLoi);
                txtTen.Focus();
                return;
            }

            int toiDa = (int)numMaxCam.Value;
            if (toiDa > 0 && may.CameraCount > toiDa &&
                MessageBox.Show(this, "Máy đang có " + may.CameraCount + " camera, nhiều hơn số tối đa " + toiDa + ".\n" +
                                      "Camera vượt quá sẽ không được khởi động trên máy này. Vẫn lưu?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (!chkHoatDong.Checked && may.Id == MayHienTai &&
                MessageBox.Show(this, "Đây là máy xử lý của chính máy tính này. Đánh dấu ngừng sử dụng?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            var sua = new MachineRecord
            {
                Id = may.Id,
                Name = ten,
                Note = txtGhiChu.Text.Trim(),
                MaxCameras = toiDa > 0 ? toiDa : (int?)null,
                IsActive = chkHoatDong.Checked
            };

            if (await ChayAsync("Đang lưu máy " + may.Id + "...", () => repo.Update(sua)))
            {
                AppLog.Add(LogType.Info, LogModule.UI, "Sửa máy xử lý", data: new { mayId = may.Id, ten = ten });
                ActivityLog.Record("camera", "machine.update", "Sửa máy xử lý " + may.Id + " (" + ten + ")", target: ten, permission: "camera.manage", detail: new { id = may.Id, name = ten, maxCameras = toiDa, active = chkHoatDong.Checked });
                await NapMayAsync(may.Id);
                HienTrangThai("Đã lưu máy xử lý số " + may.Id + ".", MauOk);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            MachineRecord may = MayDangChon;
            if (may == null || !btnXoa.Enabled) return;

            if (MessageBox.Show(this, "Xóa máy xử lý " + may.DisplayText + "?", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            int id = may.Id;
            if (await ChayAsync("Đang xóa máy " + id + "...", () => repo.Delete(id)))
            {
                AppLog.Add(LogType.Info, LogModule.UI, "Xóa máy xử lý", data: new { id = id });
                ActivityLog.Record("camera", "machine.delete", "Xóa máy xử lý " + id, target: id.ToString(), permission: "camera.manage");
                await NapMayAsync(MayHienTai);
                HienTrangThai("Đã xóa máy xử lý số " + id + ".", MauOk);
            }
        }

        /// <summary>Chạy một thao tác CSDL nền; lỗi thì hiện ở dòng trạng thái. true = thành công.</summary>
        async Task<bool> ChayAsync(string dangLam, Action viec)
        {
            SetBusy(true);
            HienTrangThai(dangLam, SystemColors.ControlText);
            string loi = null;
            try
            {
                await Task.Run(viec);
            }
            catch (Exception ex)
            {
                loi = UserError.Text(ex);
                AppLog.Add(LogType.Error, LogModule.UI, "Thao tác máy xử lý lỗi", ex, new { action = dangLam });
            }
            finally
            {
                SetBusy(false);
            }
            if (IsDisposed) return false;
            if (loi != null)
            {
                HienTrangThai("Lỗi: " + loi, MauLoi);
                return false;
            }
            return true;
        }
        #endregion

        #region chuyển camera
        private async void btnChuyen_Click(object sender, EventArgs e)
        {
            MachineRecord nguon = MayDangChon;
            var dich = cboMayDich.SelectedItem as MayItem;
            if (nguon == null || dich == null) return;

            List<MachineCameraRow> cams = dgvCamera.SelectedRows.Cast<DataGridViewRow>()
                .Select(r => r.DataBoundItem as MachineCameraRow)
                .Where(c => c != null)
                .OrderBy(c => c.CameraNo)
                .ToList();
            if (cams.Count == 0) return;

            MachineRecord mayDich = dich.May;
            if (mayDich.MaxCameras.HasValue && mayDich.MaxCameras.Value > 0 && mayDich.CameraCount + cams.Count > mayDich.MaxCameras.Value)
            {
                MessageBox.Show(this, "Máy " + mayDich.DisplayText + " đã có " + mayDich.CameraCount + "/" + mayDich.MaxCameras +
                                      " camera, không nhận thêm " + cams.Count + " camera.\nTăng \"Camera tối đa\" của máy đó hoặc chọn máy khác.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ds = string.Join("\n", cams.Take(10).Select(c => "  • " + c.Id + " - " + c.Name));
            if (cams.Count > 10) ds += "\n  • ... và " + (cams.Count - 10) + " camera khác";
            string canhBao = !mayDich.IsOnline ? "\n\nLưu ý: máy đích hiện không chạy, camera sẽ không được giám sát cho tới khi máy đó chạy." : "";
            if (MessageBox.Show(this, "Chuyển " + cams.Count + " camera từ máy " + nguon.DisplayText + " sang máy " + mayDich.DisplayText + "?\n\n" + ds + canhBao,
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int idDich = mayDich.Id;
            List<int> ids = cams.Select(c => c.Id).ToList();
            if (await ChayAsync("Đang chuyển " + ids.Count + " camera...", () =>
            {
                foreach (int id in ids)
                    repo.MoveCamera(id, idDich);
            }))
            {
                AppLog.Add(LogType.Info, LogModule.UI, "Chuyển camera từ máy sang máy", data: new { ids = string.Join(",", ids), nguonId = nguon.Id, idDich = idDich });
                await NapMayAsync(nguon.Id);
                HienTrangThai("Đã chuyển " + ids.Count + " camera sang máy " + mayDich.DisplayText + ".", MauOk);
            }
        }
        #endregion
    }
}
