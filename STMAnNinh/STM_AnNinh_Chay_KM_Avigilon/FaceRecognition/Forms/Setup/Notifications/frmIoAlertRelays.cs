using STM_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Integration.Io;
using STM_AnNinh.Integration.Notify;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Forms.Setup.Notifications
{
    /// <summary>
    /// Gán kênh ra bộ IO cho từng loại cảnh báo (tbl_io_alert_relays, dùng chung toàn hệ thống): bộ IO (tbl_io_modules),
    /// kênh ra (relay) và số giây kêu. Nhiều loại có thể dùng chung một relay. Việc phát cảnh báo do máy gửi thông báo làm
    /// (NotifyService / IoModuleChannel); nút "Thử bộ IO" bật ngay từ máy này.
    /// </summary>
    public partial class frmIoAlertRelays : Form
    {
        const string NoDevice = "(không bật bộ IO)";
        const int TestSeconds = 3;

        List<IoModuleSpec> modules = new List<IoModuleSpec>();
        readonly Dictionary<string, IoModuleSpec> moduleByText = new Dictionary<string, IoModuleSpec>();
        bool loading;

        public frmIoAlertRelays()
        {
            InitializeComponent();
            gridRelays.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Load += (s, e) => LoadRows();
            Load += (s, e) => btnSave.Enabled = AccessManager.Can("camera.manage");
        }

        static string ModuleText(IoModuleSpec m)
        {
            return "#" + m.Id + " " + IoAlertRelayDriver.Ten(m);
        }

        static string OutputText(int ch) { return "DO" + ch; }

        /// <summary>Relay của các loại cảnh báo đang tắt (không hiện trên lưới): giữ nguyên khi lưu, bật lại tính năng thì còn cấu hình cũ.</summary>
        List<IoAlertRelay> hiddenRelays = new List<IoAlertRelay>();

        /// <summary>Các loại cảnh báo đang bật (như báo cáo): mã dùng trong hàng đợi thông báo + tên hiển thị.</summary>
        static IEnumerable<KeyValuePair<string, string>> AlertTypes()
        {
            if (ReportSource.Face.Enabled)
                yield return new KeyValuePair<string, string>(NotifyQueue.TypeFace, ReportSource.Face.Name);
            if (ReportSource.Plate.Enabled)
                yield return new KeyValuePair<string, string>(NotifyQueue.TypePlate, ReportSource.Plate.Name);
            foreach (ReportSource s in ReportSource.EnabledAiTypes())
                yield return new KeyValuePair<string, string>(s.AiType.ToString(), s.Name);
        }

        void LoadRows()
        {
            loading = true;
            try
            {
                var db = AppState.configs.db;
                modules = IoModuleStore.LoadModules(db);
                Dictionary<string, IoAlertRelay> map = IoModuleStore.LoadRelays(db);

                moduleByText.Clear();
                colDevice.Items.Clear();
                colDevice.Items.Add(NoDevice);
                foreach (IoModuleSpec m in modules)
                {
                    string t = ModuleText(m);
                    moduleByText[t] = m;
                    colDevice.Items.Add(t);
                }

                gridRelays.Rows.Clear();
                List<KeyValuePair<string, string>> types = AlertTypes().ToList();
                hiddenRelays = map.Values.Where(r => !types.Any(t => string.Equals(t.Key, r.AlertType, StringComparison.OrdinalIgnoreCase))).ToList();
                foreach (KeyValuePair<string, string> t in types)
                {
                    IoAlertRelay r;
                    IoModuleSpec m = map.TryGetValue(t.Key, out r) ? modules.FirstOrDefault(x => x.Id == r.IoModuleId) : null;
                    int idx = gridRelays.Rows.Add(t.Key, t.Value, m != null ? ModuleText(m) : NoDevice, null, (m != null ? r.SecondsClamped : 10).ToString());
                    DataGridViewRow row = gridRelays.Rows[idx];
                    row.Tag = t.Key;
                    FillOutputs(row, m, m != null ? r.OutputChannel : 0);
                }

                if (modules.Count == 0)
                    lblHint.Text = "Chưa có bộ IO nào. Khai báo bộ IO ở phần mềm CMS-AIS_TT_ThietBi (Khai báo → Bộ IO) rồi mở lại form này.";
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không đọc được cấu hình cảnh báo qua bộ IO", ex);
                MessageBox.Show(this, "Không đọc được cấu hình cảnh báo qua bộ IO: " + UserError.Text(ex), "Cảnh báo qua bộ IO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                loading = false;
            }
        }

        /// <summary>Danh sách kênh ra của bộ IO đang chọn ở dòng (theo số kênh ra khai báo của bộ IO đó).</summary>
        void FillOutputs(DataGridViewRow row, IoModuleSpec m, int selected)
        {
            var cell = (DataGridViewComboBoxCell)row.Cells[colOutput.Index];
            cell.Items.Clear();
            int n = m != null ? m.DoCount : 0;
            for (int i = 0; i < n; i++) cell.Items.Add(OutputText(i));
            cell.Value = n > 0 ? OutputText(Math.Max(0, Math.Min(n - 1, selected))) : null;
        }

        IoModuleSpec RowModule(DataGridViewRow row)
        {
            IoModuleSpec m;
            return moduleByText.TryGetValue(Convert.ToString(row.Cells[colDevice.Index].Value) ?? "", out m) ? m : null;
        }

        private void gridRelays_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // combo: áp dụng ngay khi chọn để cập nhật danh sách kênh ra
            if (gridRelays.IsCurrentCellDirty && gridRelays.CurrentCell is DataGridViewComboBoxCell)
                gridRelays.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void gridRelays_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loading || e.RowIndex < 0 || e.ColumnIndex != colDevice.Index) return;
            DataGridViewRow row = gridRelays.Rows[e.RowIndex];
            FillOutputs(row, RowModule(row), 0);
        }

        /// <summary>Đọc một dòng; null nếu loại đó không gửi qua bộ IO. Ném UserMessageException nếu dữ liệu sai.</summary>
        IoAlertRelay ReadRow(DataGridViewRow row)
        {
            IoModuleSpec m = RowModule(row);
            if (m == null) return null;
            string name = Convert.ToString(row.Cells[colTypeName.Index].Value);

            if (m.DoCount < 1)
                throw new UserMessageException("Bộ IO " + IoAlertRelayDriver.Ten(m) + " không có kênh ra (khai báo số kênh ra ở CMS-AIS_TT_ThietBi).");
            string o = Convert.ToString(row.Cells[colOutput.Index].Value) ?? "";
            int output;
            if (!o.StartsWith("DO") || !int.TryParse(o.Substring(2), out output) || output < 0 || output >= m.DoCount)
                throw new UserMessageException("Chọn kênh ra cho \"" + name + "\".");

            int seconds;
            if (!int.TryParse(Convert.ToString(row.Cells[colSeconds.Index].Value), out seconds) || seconds < 1 || seconds > 600)
                throw new UserMessageException("Thời gian kêu của \"" + name + "\" phải từ 1 đến 600 giây.");

            return new IoAlertRelay { AlertType = (string)row.Tag, IoModuleId = m.Id, OutputChannel = output, Seconds = seconds };
        }

        private void gridRelays_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colTest.Index) return;
            gridRelays.EndEdit();
            try
            {
                IoAlertRelay r = ReadRow(gridRelays.Rows[e.RowIndex]);
                if (r == null)
                {
                    MessageBox.Show(this, "Hãy chọn bộ IO cho loại cảnh báo này trước.", "Thử bộ IO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                IoModuleSpec m = modules.First(x => x.Id == r.IoModuleId);
                Cursor = Cursors.WaitCursor;
                try { IoAlertRelayDriver.Trigger(m, r.OutputChannel, TestSeconds); }
                finally { Cursor = Cursors.Default; }
                MessageBox.Show(this, "Đã bật kênh ra DO" + r.OutputChannel + " của " + IoAlertRelayDriver.Ten(m) + " trong " + TestSeconds + " giây.",
                    "Thử bộ IO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, UserError.Text(ex), "Thử bộ IO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            gridRelays.EndEdit();
            try
            {
                var list = new List<IoAlertRelay>(hiddenRelays);
                foreach (DataGridViewRow row in gridRelays.Rows)
                {
                    IoAlertRelay r = ReadRow(row);
                    if (r != null) list.Add(r);
                }
                IoModuleStore.SaveRelays(AppState.configs.db, list);
                STM_AnNinh.Core.Logging.ActivityLog.Record("config", "notify.io.update", "Cập nhật cấu hình cảnh báo qua bộ IO", permission: "notify.manage");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (UserMessageException ex)
            {
                MessageBox.Show(this, UserError.Text(ex), "Cảnh báo qua bộ IO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không lưu được cấu hình cảnh báo qua bộ IO", ex);
                MessageBox.Show(this, "Không lưu được: " + UserError.Text(ex), "Cảnh báo qua bộ IO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridRelays_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // giá trị cũ không còn trong danh sách chọn: bỏ qua, người dùng chọn lại
            e.ThrowException = false;
        }
    }
}
