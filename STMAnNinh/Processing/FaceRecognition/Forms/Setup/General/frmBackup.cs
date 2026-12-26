using STM_AnNinh.Core.Ui;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Core.Backup;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;

namespace STM_AnNinh.Forms.Setup.General
{
    public partial class frmBackup : Form
    {
        const string BackupPermission = "system.backup";
        const string RestorePermission = "system.restore";

        BackupSettings settings;
        bool busy;

        public frmBackup()
        {
            InitializeComponent();
            dgvBackups.EnableDoubleBuffer();   // cuộn bảng cho mượt
            AppTheme.StyleGrid(dgvBackups);
            dgvBackups.ColumnHeadersDefaultCellStyle.Font = AppTheme.BaseFont;
            dgvBackups.ColumnHeadersHeight = 28;
            dgvBackups.RowTemplate.Height = 26;
        }

        ConnectionConfig Config
        {
            get { return DatabaseBootstrap.Current; }
        }

        void frmBackup_Load(object sender, EventArgs e)
        {
            try
            {
                settings = BackupSettings.Load();
            }
            catch (Exception ex)
            {
                settings = new BackupSettings();
                AppLog.Add(LogType.Error, LogModule.UI, "Không đọc được cấu hình sao lưu", ex, new { file = BackupSettings.FilePath });
                MessageBox.Show(this, "Không đọc được cấu hình sao lưu. Chi tiết xem trong nhật ký phần mềm.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            chkEnabled.Checked = settings.Enabled;
            dtpTime.Value = DateTime.Today.AddHours(settings.Hour).AddMinutes(settings.Minute);
            txtFolder.Text = settings.Folder;
            txtCopyFolder.Text = settings.CopyFolder;
            txtPgTools.Text = settings.PgToolsFolder;
            numKeepDaily.Value = Math.Min(numKeepDaily.Maximum, Math.Max(numKeepDaily.Minimum, settings.KeepDaily));
            numKeepMonthly.Value = Math.Min(numKeepMonthly.Maximum, Math.Max(numKeepMonthly.Minimum, settings.KeepMonthly));
            grpRestore.Visible = AccessManager.Can(RestorePermission);
            if (string.IsNullOrWhiteSpace(settings.Folder)) tabMain.SelectedTab = tabSettings;
            RefreshList();
        }

        void RefreshList()
        {
            dgvBackups.Rows.Clear();
            try
            {
                var files = BackupService.List(settings.Folder, Config.Database);
                foreach (BackupFile f in files)
                {
                    int i = dgvBackups.Rows.Add(f.At.ToString("dd/MM/yyyy HH:mm"), KindName(f.Kind), SizeText(f.Size), Path.GetFileName(f.Path));
                    dgvBackups.Rows[i].Tag = f;
                }
                BackupFile last = files.FirstOrDefault();
                lblLast.Text = (last == null ? "chưa có" : last.At.ToString("dd/MM/yyyy HH:mm") + "  (" + SizeText(last.Size) + ")");
            }
            catch (Exception ex)
            {
                lblLast.Text = "không đọc được thư mục";
                ShowError("Không đọc được thư mục sao lưu", ex);
            }

            if (!settings.Enabled)
                lblNext.Text = "máy này chưa bật sao lưu tự động";
            else
                lblNext.Text = BackupScheduler.LastSlot(DateTime.Now, settings).AddDays(1).ToString("dd/MM/yyyy HH:mm");
        }

        static string KindName(BackupKind kind)
        {
            switch (kind)
            {
                case BackupKind.Auto: return "Tự động";
                case BackupKind.Manual: return "Thủ công";
                default: return "Trước khi phục hồi";
            }
        }

        static string SizeText(long bytes)
        {
            return bytes >= 1L << 30 ? (bytes / (double)(1L << 30)).ToString("0.0") + " GB" : (bytes / (double)(1L << 20)).ToString("0.0") + " MB";
        }

        void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSave.Visible = tabMain.SelectedTab == tabSettings;
        }

        void btnSave_Click(object sender, EventArgs e)
        {
            if (!AccessManager.Can(BackupPermission)) return;
            var edited = new BackupSettings
            {
                Enabled = chkEnabled.Checked,
                Hour = dtpTime.Value.Hour,
                Minute = dtpTime.Value.Minute,
                Folder = txtFolder.Text.Trim(),
                CopyFolder = txtCopyFolder.Text.Trim(),
                KeepDaily = (int)numKeepDaily.Value,
                KeepMonthly = (int)numKeepMonthly.Value,
                PgToolsFolder = txtPgTools.Text.Trim(),
            };
            try
            {
                if (edited.Folder.Length == 0)
                    throw new UserMessageException("Chưa chọn thư mục lưu.");
                if (!Path.IsPathRooted(edited.Folder) || (edited.CopyFolder.Length > 0 && !Path.IsPathRooted(edited.CopyFolder)))
                    throw new UserMessageException("Thư mục phải là đường dẫn đầy đủ, ví dụ D:\\SaoLuuCSDL hoặc \\\\NAS\\SaoLuu.");
                if (edited.CopyFolder.Length > 0 && string.Equals(Path.GetFullPath(edited.CopyFolder).TrimEnd('\\'), Path.GetFullPath(edited.Folder).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                    throw new UserMessageException("Nơi chép thêm đang trùng với thư mục lưu.");
                Directory.CreateDirectory(edited.Folder);
                if (edited.Enabled || edited.PgToolsFolder.Length > 0)
                    foreach (string tool in new[] { "pg_dump.exe", "pg_restore.exe", "psql.exe" })
                        PgTools.Find(tool, edited.PgToolsFolder);
                edited.Save();
            }
            catch (Exception ex)
            {
                ShowError("Chưa lưu được cài đặt", ex);
                return;
            }

            ActivityLog.Record("system", "system.backup", "Đổi cài đặt sao lưu CSDL", permission: BackupPermission,
                detail: ActivityLog.Diff(settings, edited));
            settings = edited;
            BackupScheduler.Reset();
            lblStatus.Text = "Đã lưu cài đặt.";
            RefreshList();
            tabMain.SelectedTab = tabBackups;
        }

        async void btnBackupNow_Click(object sender, EventArgs e)
        {
            if (busy || !AccessManager.Can(BackupPermission)) return;
            SetBusy(true, "Đang sao lưu...");
            try
            {
                string warning = null;
                BackupFile file = await Task.Run(() => BackupService.Create(Config, settings, BackupKind.Manual, out warning));
                ActivityLog.Record("system", "system.backup", "Sao lưu CSDL thủ công", target: file.Path, permission: BackupPermission,
                    detail: new { size = file.Size, warning });
                SetBusy(false, "Đã sao lưu xong.");
                if (warning != null)
                    MessageBox.Show(this, "Đã sao lưu, nhưng:\r\n" + warning, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SetBusy(false, "");
                ActivityLog.Record("system", "system.backup", "Sao lưu CSDL thủ công lỗi", permission: BackupPermission,
                    result: ActivityLog.Fail, detail: new { error = ex.Message });
                ShowError("Sao lưu không thành công", ex);
            }
            RefreshList();
        }

        void btnRestoreSelected_Click(object sender, EventArgs e)
        {
            var file = dgvBackups.CurrentRow == null ? null : dgvBackups.CurrentRow.Tag as BackupFile;
            if (file == null)
            {
                MessageBox.Show(this, "Hãy chọn một bản sao lưu trong danh sách.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Restore(file.Path);
        }

        void btnRestoreFile_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "Bản sao lưu CSDL (*.dump)|*.dump" })
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    Restore(dialog.FileName);
        }

        async void Restore(string path)
        {
            if (busy) return;
            if (!AccessManager.Can(RestorePermission))
            {
                ActivityLog.Record("system", "system.restore", "Phục hồi CSDL bị từ chối: không có quyền", target: path,
                    permission: RestorePermission, result: ActivityLog.Denied);
                return;
            }
            if (!AccessManager.CheckPassword(AccessManager.currentUser, txtPassword.Text))
            {
                MessageBox.Show(this, "Mật khẩu không đúng.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            string question = "Toàn bộ dữ liệu của CSDL \"" + Config.Database + "\" sẽ được thay bằng dữ liệu trong:\r\n\r\n" + path +
                "\r\n\r\nMọi phần mềm đang dùng CSDL này sẽ bị ngắt kết nối trong lúc chuyển. Dữ liệu phát sinh sau bản sao lưu sẽ không còn trong CSDL mới." +
                "\r\nCSDL hiện tại được giữ lại dưới tên khác.\r\n\r\nTiếp tục?";
            if (MessageBox.Show(this, question, "Phục hồi CSDL", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            txtPassword.Clear();
            SetBusy(true, "Đang phục hồi...");
            var progress = new Progress<string>(m => { if (busy) lblStatus.Text = m; });
            try
            {
                RestoreResult result = await Task.Run(() => RestoreService.Restore(Config, settings, path, ((IProgress<string>)progress).Report));
                ActivityLog.Record("system", "system.restore", "Phục hồi CSDL", target: path, permission: RestorePermission,
                    detail: new { previousDatabase = result.PreviousDatabase, safetyBackup = result.SafetyBackup });
                SetBusy(false, "Đã phục hồi xong.");
                MessageBox.Show(this, "Đã phục hồi xong.\r\n\r\nCSDL trước đó được giữ lại với tên:\r\n" + result.PreviousDatabase +
                    "\r\nXóa nó khi không còn cần để giải phóng dung lượng.\r\n\r\nPhần mềm sẽ khởi động lại. Các phần mềm khác nên được mở lại.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                StaticPool.isRestartAppByError = true;
                Application.Restart();
            }
            catch (Exception ex)
            {
                SetBusy(false, "");
                ActivityLog.Record("system", "system.restore", "Phục hồi CSDL lỗi", target: path, permission: RestorePermission,
                    result: ActivityLog.Fail, detail: new { error = ex.Message });
                ShowError("Phục hồi không thành công", ex);
                RefreshList();
            }
        }

        void btnOpenFolder_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(settings.Folder))
                Process.Start("explorer.exe", "\"" + settings.Folder + "\"");
        }

        void btnBrowseFolder_Click(object sender, EventArgs e)
        {
            Browse(txtFolder);
        }

        void btnBrowseCopyFolder_Click(object sender, EventArgs e)
        {
            Browse(txtCopyFolder);
        }

        void btnBrowsePgTools_Click(object sender, EventArgs e)
        {
            Browse(txtPgTools);
        }

        void Browse(TextBox target)
        {
            using (var dialog = new FolderBrowserDialog { SelectedPath = target.Text })
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    target.Text = dialog.SelectedPath;
        }

        void SetBusy(bool value, string status)
        {
            busy = value;
            lblStatus.Text = status;
            progressBar.Visible = value;
            tabMain.Enabled = !value;
            btnClose.Enabled = !value;
        }

        void frmBackup_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (busy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        }

        void ShowError(string what, Exception ex)
        {
            AppLog.Add(LogType.Error, LogModule.UI, what, ex);
            MessageBox.Show(this, what + ":\r\n" + UserError.Text(ex), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
