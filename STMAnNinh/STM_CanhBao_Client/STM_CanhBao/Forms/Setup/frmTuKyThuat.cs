using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_CanhBao.Core;
using STM_CanhBao.Models.Domain;

namespace STM_CanhBao.Forms.Setup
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
            // biểu tượng xóa trên mỗi dòng (vẽ bằng GDI+), không hiện dấu X đỏ khi ô trống
            iconXoa = RowIcons.Delete(Color.FromArgb(180, 35, 24));
            colXoaBaoDong.DefaultCellStyle.NullValue = null;
            colXoaCam.DefaultCellStyle.NullValue = null;
            colXoaBaoDong.Image = iconXoa;
            colXoaCam.Image = iconXoa;

            StyleGrid(dgvBaoDong);
            StyleGrid(dgvCam);
            colSttBD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSttCam.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSttBD.DefaultCellStyle.ForeColor = Color.FromArgb(108, 117, 125);
            colSttCam.DefaultCellStyle.ForeColor = Color.FromArgb(108, 117, 125);
            dgvBaoDong.RowsAdded += (s, e) => Renumber(dgvBaoDong, colSttBD);
            dgvBaoDong.RowsRemoved += (s, e) => Renumber(dgvBaoDong, colSttBD);
            dgvCam.RowsAdded += (s, e) => Renumber(dgvCam, colSttCam);
            dgvCam.RowsRemoved += (s, e) => Renumber(dgvCam, colSttCam);
            StyleButton(btnThemBaoDong, false);
            StyleButton(btnThemCam, false);
            btnOK.Image = null;
            btnCancel.Image = null;
            StyleButton(btnOK, true);
            StyleButton(btnCancel, false);
            colXoaBaoDong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colXoaCam.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colXoaBaoDong.DefaultCellStyle.Padding = Padding.Empty;
            colXoaCam.DefaultCellStyle.Padding = Padding.Empty;
            foreach (GroupBox gb in new[] { gbBaoDong, gbCamera })
                gb.ForeColor = Color.FromArgb(2, 68, 141);
        }

        private readonly Bitmap iconXoa;

        // Giao diện lưới phẳng, thoáng: chỉ kẻ ngang, tiêu đề xám nhạt, chọn dòng màu xanh nhạt
        private static void StyleGrid(DataGridView g)
        {
            Color ink = Color.FromArgb(33, 37, 41);
            g.BorderStyle = BorderStyle.FixedSingle;
            g.BackgroundColor = Color.White;
            g.GridColor = Color.FromArgb(230, 232, 236);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 243, 246);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(73, 80, 87);
            g.ColumnHeadersDefaultCellStyle.Font = new Font(g.Font, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 243, 246);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(73, 80, 87);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 34;
            g.RowTemplate.Height = 32;
            g.RowHeadersVisible = false;
            g.DefaultCellStyle.ForeColor = ink;
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 235, 252);
            g.DefaultCellStyle.SelectionForeColor = ink;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 252);
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 235, 252);
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = ink;
        }

        private static void Renumber(DataGridView g, DataGridViewColumn stt)
        {
            for (int i = 0; i < g.Rows.Count; i++)
                g.Rows[i].Cells[stt.Index].Value = (i + 1).ToString();
        }

        private static void StyleButton(Button b, bool primary)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 1;
            if (primary)
            {
                b.BackColor = Color.FromArgb(2, 68, 141);
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = Color.FromArgb(2, 68, 141);
            }
            else
            {
                b.BackColor = Color.White;
                b.ForeColor = Color.FromArgb(2, 68, 141);
                b.FlatAppearance.BorderColor = Color.FromArgb(160, 175, 200);
            }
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
            colBoIO.DataSource = new List<IoModuleObject>(AppState.configs.ioModules);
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
            IoModuleObject m = AppState.configs.GetIoModule(moduleId);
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
            IoModuleObject m = v == null ? null : AppState.configs.GetIoModule(Convert.ToInt32(v));
            object old = row.Cells[colKenh.Index].Value;
            SetChannelItems(row, m, old == null ? 0 : Convert.ToInt32(old));
        }

        private void dgv_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void btnThemBaoDong_Click(object sender, EventArgs e)
        {
            if (AppState.configs.ioModules.Count == 0)
            {
                MessageBox.Show("Chưa có bộ IO nào. Khai báo bộ IO ở menu Khai báo > Bộ IO trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            AddAlarmRow(AppState.configs.ioModules[0].ID, 0, "");
            dgvBaoDong.CurrentCell = dgvBaoDong[colTenBaoDong.Index, dgvBaoDong.Rows.Count - 1];
            dgvBaoDong.BeginEdit(true);
        }

        // Biểu tượng xóa ở cuối mỗi dòng
        private void dgvBaoDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colXoaBaoDong.Index)
                dgvBaoDong.Rows.RemoveAt(e.RowIndex);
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
                    IoModuleObject m = AppState.configs.GetIoModule(modId);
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
