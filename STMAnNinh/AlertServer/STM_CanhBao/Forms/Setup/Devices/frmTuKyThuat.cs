using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Controls.Common;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Services;

namespace STM_CanhBao.Forms.Setup.Devices
{
    /// <summary>
    /// Khai báo một tủ kỹ thuật: mã tủ, vị trí, danh sách điểm báo động (chọn bộ IO có sẵn + kênh input + tên) và danh sách camera.
    /// Số điểm báo động và camera tùy ý; bộ IO khai báo riêng ở menu Khai báo &gt; Bộ IO.
    /// </summary>
    public partial class frmTuKyThuat : Form
    {
        public frmTuKyThuat()
        {
            InitializeComponent();
            // Danh sách kênh là số: phải khai kiểu, nếu không giá trị vừa chọn bị lưu thành chữ và ô hiện lại 0
            colKenh.ValueType = typeof(int);
            // kiểu dáng viết trong Designer; ở đây chỉ gán icon xóa (vẽ bằng GDI+) và đánh lại STT khi thêm/xóa dòng
            iconXoa = AppTheme.DeleteBitmap;
            colXoaBaoDong.Image = iconXoa;
            colXoaCam.Image = iconXoa;
            AppTheme.EnableActionColumns(dgvBaoDong);
            AppTheme.EnableActionColumns(dgvCam);
            dgvBaoDong.RowsAdded += (s, e) => Renumber(dgvBaoDong, colSttBD);
            dgvBaoDong.RowsRemoved += (s, e) => Renumber(dgvBaoDong, colSttBD);
            dgvCam.RowsAdded += (s, e) => Renumber(dgvCam, colSttCam);
            dgvCam.RowsRemoved += (s, e) => Renumber(dgvCam, colSttCam);
        }

        private readonly Bitmap iconXoa;

        private static void Renumber(DataGridView g, DataGridViewColumn stt)
        {
            for (int i = 0; i < g.Rows.Count; i++)
                g.Rows[i].Cells[stt.Index].Value = (i + 1).ToString();
        }

        // id
        private TuKyThuatObject tukyThuat = new TuKyThuatObject();
        public TuKyThuatObject TuKyThuat
        {
            get { return tukyThuat; }
            set { tukyThuat = value; }
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            numMaTu.Value = Math.Min(Math.Max(tukyThuat.MaTu, (int)numMaTu.Minimum), (int)numMaTu.Maximum);
            txtViTri.Text = tukyThuat.ViTri;

            // danh sách bộ IO để chọn (phải gán trước khi thêm dòng)
            colBoIO.DataSource = new List<IoModuleObject>(IoModuleService.ioModules);
            colBoIO.DisplayMember = "DisplayName";
            colBoIO.ValueMember = "ID";

            foreach (AlarmPointObject a in tukyThuat.AlarmPoints)
                AddAlarmRow(a.IoModuleID, a.Channel, a.Name);
            foreach (CabinetCameraObject c in tukyThuat.Cameras)
            {
                int i = dgvCam.Rows.Add();
                dgvCam.Rows[i].Cells[colIPCam.Index].Value = c.IP;
                dgvCam.Rows[i].Cells[colTenCam.Index].Value = c.Name;
                dgvCam.Rows[i].Cells[colXoaCam.Index].Value = iconXoa;
            }
        }

        #region Điểm báo động
        private void AddAlarmRow(int moduleId, int channel, string name)
        {
            int idx = dgvBaoDong.Rows.Add();
            DataGridViewRow row = dgvBaoDong.Rows[idx];
            row.Cells[colXoaBaoDong.Index].Value = iconXoa;
            IoModuleObject m = IoModuleService.GetIoModule(moduleId);
            if (m != null)
                row.Cells[colBoIO.Index].Value = m.ID;   // bộ IO đã bị xóa thì để trống, người dùng chọn lại
            row.Cells[colTenBaoDong.Index].Value = name;
            SetChannelItems(row, m, channel);
        }

        // Số kênh chọn được phụ thuộc bộ IO đang chọn
        private void SetChannelItems(DataGridViewRow row, IoModuleObject module, int selected)
        {
            var cell = (DataGridViewComboBoxCell)row.Cells[colKenh.Index];
            cell.Value = null;
            cell.Items.Clear();
            int n = module != null ? module.ChannelCount : 0;
            for (int i = 0; i < n; i++)
                cell.Items.Add(i);
            if (n > 0)
                cell.Value = selected >= 0 && selected < n ? selected : 0;
        }

        private void dgvBaoDong_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvBaoDong.IsCurrentCellDirty)
                dgvBaoDong.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvBaoDong_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colBoIO.Index) return;
            DataGridViewRow row = dgvBaoDong.Rows[e.RowIndex];
            object v = row.Cells[colBoIO.Index].Value;
            IoModuleObject m = v == null ? null : IoModuleService.GetIoModule(Convert.ToInt32(v));
            object old = row.Cells[colKenh.Index].Value;
            SetChannelItems(row, m, old == null ? 0 : Convert.ToInt32(old));
        }

        private void dgv_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void btnThemBaoDong_Click(object sender, EventArgs e)
        {
            if (IoModuleService.ioModules.Count == 0)
            {
                MessageBox.Show("Chưa có bộ IO nào. Khai báo bộ IO ở menu Khai báo > Bộ IO trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            AddAlarmRow(IoModuleService.ioModules[0].ID, 0, "");
            dgvBaoDong.CurrentCell = dgvBaoDong[colTenBaoDong.Index, dgvBaoDong.Rows.Count - 1];
            dgvBaoDong.BeginEdit(true);
        }

        // Biểu tượng xóa ở cuối mỗi dòng
        private void dgvBaoDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colXoaBaoDong.Index)
            {
                dgvBaoDong.Rows.RemoveAt(e.RowIndex);
                return;
            }
            // Cột chọn (Bộ IO, Kênh) không vẽ mũi tên; bấm một lần là mở danh sách luôn
            if (e.ColumnIndex == colBoIO.Index || e.ColumnIndex == colKenh.Index)
            {
                dgvBaoDong.CurrentCell = dgvBaoDong[e.ColumnIndex, e.RowIndex];
                dgvBaoDong.BeginEdit(true);
                var combo = dgvBaoDong.EditingControl as ComboBox;
                if (combo != null) combo.DroppedDown = true;
            }
        }
        #endregion

        #region Camera
        private void btnThemCam_Click(object sender, EventArgs e)
        {
            int idx = dgvCam.Rows.Add();
            dgvCam.Rows[idx].Cells[colXoaCam.Index].Value = iconXoa;
            dgvCam.CurrentCell = dgvCam[colIPCam.Index, idx];
            dgvCam.BeginEdit(true);
        }

        private void dgvCam_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colXoaCam.Index)
                dgvCam.Rows.RemoveAt(e.RowIndex);
        }
        #endregion

        private static string Text_(object v)
        {
            return v == null ? "" : v.ToString().Trim();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            dgvBaoDong.EndEdit();
            dgvCam.EndEdit();

            var alarms = new List<AlarmPointObject>();
            var seen = new HashSet<string>();
            for (int i = 0; i < dgvBaoDong.Rows.Count; i++)
            {
                DataGridViewRow row = dgvBaoDong.Rows[i];
                object mod = row.Cells[colBoIO.Index].Value;
                object ch = row.Cells[colKenh.Index].Value;
                string name = Text_(row.Cells[colTenBaoDong.Index].Value);
                if (mod == null || ch == null)
                {
                    MessageBox.Show("Dòng báo động " + (i + 1) + ": chọn bộ IO và Input IO.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (name == "")
                {
                    MessageBox.Show("Dòng báo động " + (i + 1) + ": nhập tên bộ báo động.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int modId = Convert.ToInt32(mod), chan = Convert.ToInt32(ch);
                if (!seen.Add(modId + ":" + chan))
                {
                    IoModuleObject m = IoModuleService.GetIoModule(modId);
                    MessageBox.Show("Dòng báo động " + (i + 1) + ": kênh " + chan + " của bộ IO " + (m != null ? m.ToString() : "") + " đã được dùng ở dòng khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                alarms.Add(new AlarmPointObject { IoModuleID = modId, Channel = chan, Name = name });
            }

            var cams = new List<CabinetCameraObject>();
            for (int i = 0; i < dgvCam.Rows.Count; i++)
            {
                DataGridViewRow row = dgvCam.Rows[i];
                string ip = Text_(row.Cells[colIPCam.Index].Value);
                string name = Text_(row.Cells[colTenCam.Index].Value);
                if (ip == "" && name == "") continue;   // bỏ dòng trống
                if (ip == "")
                {
                    MessageBox.Show("Dòng camera " + (i + 1) + ": nhập IP camera.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                cams.Add(new CabinetCameraObject { IP = ip, Name = name });
            }

            tukyThuat.MaTu = (int)numMaTu.Value;
            tukyThuat.ViTri = txtViTri.Text.Trim();
            tukyThuat.AlarmPoints = alarms;
            tukyThuat.Cameras = cams;

            this.DialogResult = DialogResult.OK;
        }
    }
}
