using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pg;
using STM.Shared.Security;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Integration.Vms;

namespace STM_KhaiThac_AnNinh.Controls.Vms
{
    /// <summary>
    /// Cấu hình chia sẻ sự kiện sang VMS: phần chung và REST URL / token / mã camera VMS của từng camera.
    /// Dùng chung cho form Tùy chọn của phần mềm xử lý (camera của một máy) và menu Chia sẻ dữ liệu của phần mềm khai thác (mọi máy).
    /// Nơi chứa gọi <see cref="LoadData"/>, rồi <see cref="ValidateInput"/> và <see cref="SaveChanges"/> khi bấm Lưu.
    /// </summary>
    public partial class ucVmsShare : UserControl
    {
        class RowData
        {
            public VmsShareCamera Camera;
            /// <summary>Token bản rõ lúc nạp; ô không đổi thì giữ nguyên giá trị đã mã hóa trong CSDL.</summary>
            public string Token = "";
            public bool TokenUnreadable;
        }

        class MachineItem
        {
            public int? Id;
            public string Name;
            public override string ToString() { return Name; }
        }

        VmsShareRepository repository;
        Func<Db> getVmsDb;
        int? machineId;
        bool busy;
        HashSet<string> features = new HashSet<string>();   // loại sự kiện thuộc tính năng đang bật
        string hiddenTypes = "";   // loại đang chọn nhưng bị ẩn: giữ nguyên khi lưu
        VmsShareSettings shown;   // phần chung như lúc nạp: không đổi thì không ghi, để khỏi đè lên thay đổi ở phần mềm kia

        /// <summary>Đã nạp được cấu hình (chưa nạp thì Lưu không làm gì).</summary>
        public bool Loaded { get; private set; }

        public ucVmsShare()
        {
            InitializeComponent();
            AppTheme.StyleGrid(grid);
            // StyleGrid dành cho lưới chỉ xem: mở lại phần cần để sửa và chọn nhiều dòng
            grid.ReadOnly = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.MultiSelect = true;
            foreach (DataGridViewColumn column in new DataGridViewColumn[] { colMachine, colCamera, colLast, colResult, colSent, colFailed })
                column.ReadOnly = true;
            grid.RowTemplate.Height = 32;
            // nền chọn nhạt: chữ đỏ / xanh của kết quả vẫn đọc được trên dòng đang chọn
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(205, 226, 250);
            grid.DefaultCellStyle.SelectionForeColor = AppTheme.TextMain;
            colSent.DefaultCellStyle.Alignment = colFailed.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSent.HeaderCell.Style.Alignment = colFailed.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            AppTheme.SetPlaceholder(txtSearch, T("Tìm camera...", "Find a camera..."));
            cboImageMode.SelectedIndex = 0;
            ApplyLanguage();
            cboShow.SelectedIndex = 0;
        }

        static string T(string vi, string en) { return ReportText.T(vi, en); }

        CheckBox[] TypeBoxes
        {
            get { return new[] { chkFace, chkPlateEvent, chkFireSmoke, chkWeapon, chkCrowd, chkRestrictedArea, chkFall, chkLeave, chkMaskGlasses }; }
        }

        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            chkEnabled.Text = "Share recognition events with the VMS";
            lblContentTitle.Text = "What to send";
            lblCameraTitle.Text = "Cameras and destinations";
            lblTypes.Text = "Event types:";
            chkFace.Text = "Face";
            chkPlateEvent.Text = "License plate";
            chkFireSmoke.Text = "Fire / smoke";
            chkWeapon.Text = "Weapon";
            chkCrowd.Text = "Crowd";
            chkRestrictedArea.Text = "Restricted area";
            chkFall.Text = "Fall";
            chkLeave.Text = "Left position";
            chkMaskGlasses.Text = "Mask and sunglasses";
            lblImages.Text = "Images:";
            chkFrame.Text = "Full scene";
            chkCrop.Text = "Object";
            chkPlateImage.Text = "Plate";
            lblImageMode.Text = "Send as:";
            chkSelfSigned.Text = "Accept self-signed HTTPS certificate";
            toolTip.SetToolTip(chkSelfSigned, "Turn on when the VMS on the local network uses its own certificate. Applies to VMS connections only.");
            cboImageMode.Items[0] = "Files (multipart)";
            cboImageMode.Items[1] = "Base64 (in JSON)";
            btnApply.Text = "Fill in";
            btnFindIds.Text = "Find VMS IDs";
            btnTest.Text = "Send test";
            btnRefresh.Text = "Refresh";
            cboShow.Items[0] = "All cameras";
            cboShow.Items[1] = "Sharing";
            cboShow.Items[2] = "With errors";
            cboShow.Items[3] = "No VMS ID";
            colEnabled.HeaderText = "On";
            colMachine.HeaderText = "Machine";
            colVmsId.HeaderText = "VMS ID (camera)";
            colLast.HeaderText = "Last sent";
            colResult.HeaderText = "Result";
            colSent.HeaderText = "Sent";
            colFailed.HeaderText = "Failed";
        }

        #region nạp
        /// <param name="machine">Chỉ camera của máy này; null = mọi máy (hiện cột và ô lọc máy xử lý).</param>
        /// <param name="vmsDb">CSDL của VMS để dò mã camera; trả null nếu chưa cấu hình.</param>
        /// <param name="enabledTypes">Loại sự kiện (LoaiBaoCao) của các tính năng đang bật; loại khác không hiện.</param>
        public void LoadData(Db db, int? machine, Func<Db> vmsDb, IEnumerable<string> enabledTypes)
        {
            ShowFeatures(enabledTypes);
            Loaded = false;
            repository = new VmsShareRepository(db);
            getVmsDb = vmsDb;
            machineId = machine;
            colMachine.Visible = cboMachine.Visible = machine == null;
            try
            {
                if (!repository.TablesExist())
                {
                    SetEditable(false);
                    ShowStatus(T("CSDL chưa có phần chia sẻ dữ liệu. Hãy cập nhật và chạy phần mềm xử lý (CMS-AIS) bản mới trước.",
                        "The database does not support data sharing yet. Update and run the processing software (CMS-AIS) first."), true);
                    return;
                }
                ShowSettings(repository.GetSettings());
                ShowCameras(repository.GetCameras(machine));
                Loaded = true;
                SetEditable(true);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không nạp được cấu hình chia sẻ VMS", ex);
                SetEditable(false);
                ShowStatus(UserError.Text(ex), true);
            }
        }

        void ShowFeatures(IEnumerable<string> enabledTypes)
        {
            features = new HashSet<string>(enabledTypes);
            foreach (CheckBox box in TypeBoxes) box.Visible = features.Contains((string)box.Tag);
            chkPlateImage.Visible = features.Contains("bien_so");
            lblTypes.Text = features.Count > 0 ? T("Loại sự kiện:", "Event types:") : T("Không có tính năng nhận dạng nào đang bật.", "No recognition feature is on.");
            FitRows();
        }

        // số ô thay đổi theo tính năng và bề rộng: hàng cao vừa đủ
        void FitRows()
        {
            foreach (FlowLayoutPanel flow in new[] { flowTypes, flowImages })
            {
                int height = Math.Max(24, flow.GetPreferredSize(new Size(flow.Width, 0)).Height);
                if (flow.Height != height) flow.Height = height;
                flow.Parent.Height = flow.Bottom + 4;
            }
        }

        void pnlRows_Resize(object sender, EventArgs e)
        {
            FitRows();
        }

        void ShowSettings(VmsShareSettings s)
        {
            hiddenTypes = string.Join(",", (s.EventTypes ?? "").Split(',').Where(t => t != "" && !features.Contains(t)));
            chkSelfSigned.Checked = s.AcceptSelfSigned;
            chkEnabled.Checked = s.Enabled;
            foreach (CheckBox box in TypeBoxes) box.Checked = s.HasType((string)box.Tag);
            chkFrame.Checked = s.IncludeFrame;
            chkCrop.Checked = s.IncludeCrop;
            chkPlateImage.Checked = s.IncludePlate;
            cboImageMode.SelectedIndex = s.ImageMode == VmsShareSettings.Base64 ? 1 : 0;
            shown = ReadSettings();
        }

        void ShowCameras(List<VmsShareCamera> cameras)
        {
            grid.Rows.Clear();
            int unreadable = 0;
            foreach (VmsShareCamera c in cameras)
            {
                var data = new RowData { Camera = c };
                try { data.Token = DbSecrets.Reveal(c.AuthToken) ?? ""; }
                catch (SecretKeyException) { data.TokenUnreadable = true; unreadable++; }
                int i = grid.Rows.Add(c.Enabled, c.MachineName, GridName(c), c.RestUrl ?? "", data.Token, c.VmsCameraId ?? "");
                grid.Rows[i].Tag = data;
                ShowResult(grid.Rows[i], c);
            }
            grid.ClearSelection();

            cboMachine.Items.Clear();
            cboMachine.Items.Add(new MachineItem { Name = T("Tất cả máy xử lý", "All machines") });
            foreach (var m in cameras.GroupBy(c => c.MachineId))
                cboMachine.Items.Add(new MachineItem { Id = m.Key, Name = m.Key + " - " + m.First().MachineName });
            cboMachine.SelectedIndex = 0;

            if (unreadable > 0)
                ShowStatus(string.Format(T("{0} camera có token không đọc được (khác master.key): hãy nhập lại, nếu không token cũ được giữ nguyên.",
                    "{0} cameras have unreadable tokens (different master.key): enter them again, otherwise the old ones are kept."), unreadable), true);
            else
                ShowHint();
            UpdateSummary();
        }

        // số thứ tự như trên phần mềm xử lý: nhiều camera có thể trùng tên
        static string GridName(VmsShareCamera c)
        {
            return c.CameraNo + ". " + c.DisplayName + (c.CameraOn ? "" : T(" - đang tắt", " - off"));
        }

        void ShowResult(DataGridViewRow row, VmsShareCamera c)
        {
            row.Cells[colCamera.Index].Value = row.Cells[colCamera.Index].ToolTipText = GridName(c);
            ((RowData)row.Tag).Camera.CameraOn = c.CameraOn;
            row.Cells[colLast.Index].Value = c.LastSentAt.HasValue ? c.LastSentAt.Value.ToString("HH:mm:ss dd/MM") : "";
            bool ok = c.LastStatus == "ok";
            string text = c.LastStatus == null ? "" : ok ? T("● Thành công", "● OK") : "● " + c.LastError;
            DataGridViewCell cell = row.Cells[colResult.Index];
            cell.Value = cell.ToolTipText = text;
            cell.Style.ForeColor = cell.Style.SelectionForeColor = ok ? AppTheme.Success : AppTheme.Error;
            row.Cells[colSent.Index].Value = c.SentCount.ToString("N0");
            row.Cells[colFailed.Index].Value = c.FailedCount.ToString("N0");
            ((RowData)row.Tag).Camera.LastStatus = c.LastStatus;
            ((RowData)row.Tag).Camera.LastError = c.LastError;
        }

        void SetEditable(bool value)
        {
            pnlHeader.Enabled = pnlContent.Enabled = pnlCameras.Enabled = pnlQuick.Enabled = grid.Enabled = value;
        }

        void ShowStatus(string text, bool error)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = error ? AppTheme.Error : AppTheme.TextMuted;
        }

        void ShowHint()
        {
            ShowStatus(T("Nhấp đúp vào REST URL, Token hoặc VMS ID để sửa. Giữ Ctrl hoặc Shift để chọn nhiều camera.",
                "Double-click a REST URL, token or VMS ID to edit it. Hold Ctrl or Shift to select several cameras."), false);
        }

        /// <summary>Tình trạng chung ở góc phải: đang gửi hay không, bao nhiêu camera lỗi hoặc thiếu VMS ID.</summary>
        void UpdateSummary()
        {
            List<DataGridViewRow> on = grid.Rows.Cast<DataGridViewRow>().Where(IsOn).ToList();
            int errors = on.Count(HasError), noId = on.Count(r => Text(r, colVmsId) == ""),
                cameraOff = on.Count(r => r.Tag is RowData && !((RowData)r.Tag).Camera.CameraOn);
            if (!chkEnabled.Checked)
            {
                lblSummary.Text = T("Đang tắt: không gửi sự kiện nào", "Off: no events are sent");
                lblSummary.ForeColor = AppTheme.TextMuted;
                return;
            }
            lblSummary.Text = string.Format(T("Bật {0}/{1} camera", "{0}/{1} cameras on"), on.Count, grid.Rows.Count) +
                (errors > 0 ? string.Format(T("   •   {0} đang lỗi", "   •   {0} failing"), errors) : "") +
                (noId > 0 ? string.Format(T("   •   {0} thiếu VMS ID", "   •   {0} without VMS ID"), noId) : "") +
                (cameraOff > 0 ? string.Format(T("   •   {0} camera đang tắt", "   •   {0} switched off"), cameraOff) : "");
            lblSummary.ForeColor = errors > 0 ? AppTheme.Error : noId > 0 || cameraOff > 0 || on.Count == 0 ? Warning : AppTheme.Success;
        }

        static readonly Color Warning = Color.FromArgb(181, 98, 0);

        static bool HasError(DataGridViewRow row)
        {
            var data = row.Tag as RowData;   // null: dòng đang được thêm vào lưới
            return data != null && data.Camera.LastStatus == "error";
        }
        #endregion

        #region lưu
        static string Text(DataGridViewRow row, DataGridViewColumn column)
        {
            return Convert.ToString(row.Cells[column.Index].Value).Trim();
        }

        bool IsOn(DataGridViewRow row)
        {
            return Convert.ToBoolean(row.Cells[colEnabled.Index].Value);
        }

        /// <summary>Kiểm tra dữ liệu nhập; sai thì báo và trả false.</summary>
        public bool ValidateInput()
        {
            if (!Loaded) return true;
            grid.EndEdit();
            foreach (DataGridViewRow row in grid.Rows)
            {
                string url = Text(row, colUrl);
                string error = null;
                if (url == "" && IsOn(row)) error = T("Camera đang bật chia sẻ nhưng chưa có REST URL: ", "Sharing is on but there is no REST URL: ");
                else if (url != "" && !VmsWebhookClient.IsValidUrl(url)) error = T("REST URL phải bắt đầu bằng http:// hoặc https://: ", "The REST URL must start with http:// or https://: ");
                if (error == null) continue;

                if (!row.Visible)
                {
                    cboMachine.SelectedIndex = cboShow.SelectedIndex = 0;
                    txtSearch.Clear();
                }
                grid.CurrentCell = row.Cells[colUrl.Index];
                MessageBox.Show(FindForm(), error + Text(row, colCamera), T("Chia sẻ dữ liệu VMS", "VMS data sharing"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        VmsShareSettings ReadSettings()
        {
            return new VmsShareSettings
            {
                Enabled = chkEnabled.Checked,
                EventTypes = string.Join(",", TypeBoxes.Where(b => b.Checked && features.Contains((string)b.Tag)).Select(b => (string)b.Tag)
                    .Concat(hiddenTypes.Split(',').Where(t => t != ""))),
                ImageMode = cboImageMode.SelectedIndex == 1 ? VmsShareSettings.Base64 : VmsShareSettings.Multipart,
                IncludeFrame = chkFrame.Checked,
                IncludeCrop = chkCrop.Checked,
                IncludePlate = chkPlateImage.Checked,
                AcceptSelfSigned = chkSelfSigned.Checked,
            };
        }

        /// <summary>Có thay đổi chưa lưu.</summary>
        public bool HasChanges
        {
            get
            {
                if (!Loaded) return false;
                grid.EndEdit();
                return !ReadSettings().SameAs(shown) || grid.Rows.Cast<DataGridViewRow>().Any(RowChanged);
            }
        }

        bool RowChanged(DataGridViewRow row)
        {
            var data = (RowData)row.Tag;
            return IsOn(row) != data.Camera.Enabled || Text(row, colUrl) != (data.Camera.RestUrl ?? "") ||
                   Text(row, colVmsId) != (data.Camera.VmsCameraId ?? "") || Text(row, colToken) != data.Token;
        }

        /// <summary>Ghi phần chung và các camera đã sửa; trả số camera đã sửa. Lỗi được ném lên.</summary>
        /// <param name="settingsChanged">Phần chung có thay đổi.</param>
        public int SaveChanges(out bool settingsChanged)
        {
            settingsChanged = false;
            if (!Loaded) return 0;
            grid.EndEdit();
            VmsShareSettings settings = ReadSettings();
            settingsChanged = !settings.SameAs(shown);

            var changed = new List<VmsShareCamera>();
            foreach (DataGridViewRow row in grid.Rows)
            {
                var data = (RowData)row.Tag;
                VmsShareCamera old = data.Camera;
                bool on = IsOn(row);
                string url = Text(row, colUrl), token = Text(row, colToken), id = Text(row, colVmsId);
                bool tokenChanged = token != data.Token;
                if (!RowChanged(row)) continue;
                changed.Add(new VmsShareCamera
                {
                    CameraId = old.CameraId,
                    Enabled = on,
                    RestUrl = url == "" ? null : url,
                    VmsCameraId = id == "" ? null : id,
                    AuthToken = !tokenChanged ? old.AuthToken : token == "" ? null : DbSecrets.Protect(token),
                });
            }
            if (!settingsChanged && changed.Count == 0) return 0;
            repository.Save(settingsChanged ? settings : null, changed);
            shown = settings;

            Dictionary<int, VmsShareCamera> saved = changed.ToDictionary(c => c.CameraId);
            foreach (DataGridViewRow row in grid.Rows)
            {
                var data = (RowData)row.Tag;
                VmsShareCamera now;
                if (!saved.TryGetValue(data.Camera.CameraId, out now)) continue;
                data.Camera.Enabled = now.Enabled;
                data.Camera.RestUrl = now.RestUrl;
                data.Camera.VmsCameraId = now.VmsCameraId;
                data.Camera.AuthToken = now.AuthToken;
                data.Token = Text(row, colToken);
            }
            return changed.Count;
        }
        #endregion

        #region nút
        List<DataGridViewRow> SelectedRows()
        {
            return grid.SelectedRows.Cast<DataGridViewRow>().Where(r => r.Visible).ToList();
        }

        void btnApply_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim(), token = txtToken.Text.Trim();
            List<DataGridViewRow> rows = SelectedRows();
            if (!VmsWebhookClient.IsValidUrl(url))
            {
                ShowStatus(T("Nhập REST URL bắt đầu bằng http:// hoặc https://.", "Enter a REST URL starting with http:// or https://."), true);
                txtUrl.Focus();
                return;
            }
            if (rows.Count == 0)
            {
                ShowStatus(T("Chọn các camera cần điền trong danh sách.", "Select the cameras in the list first."), true);
                return;
            }
            foreach (DataGridViewRow row in rows)
            {
                row.Cells[colUrl.Index].Value = url;
                if (token != "") row.Cells[colToken.Index].Value = token;
                row.Cells[colEnabled.Index].Value = true;
            }
            ShowStatus(string.Format(T("Đã điền cho {0} camera, bấm Lưu để ghi lại.", "Filled in {0} cameras. Click Save to keep the changes."), rows.Count), false);
        }

        async void btnFindIds_Click(object sender, EventArgs e)
        {
            if (busy) return;
            grid.EndEdit();
            List<VmsShareCamera> cameras = grid.Rows.Cast<DataGridViewRow>().Where(r => r.Visible).Select(r => ((RowData)r.Tag).Camera).ToList();
            Db vms;
            try { vms = getVmsDb != null ? getVmsDb() : null; }
            catch (Exception ex) { ShowStatus(UserError.Text(ex), true); return; }
            if (vms == null)
            {
                ShowStatus(T("Chưa cấu hình CSDL ghi hình VMS (Cấu hình CSDL, tab VMS), nên phải nhập mã camera bằng tay.",
                    "The VMS database is not configured (Database settings, VMS tab), so camera IDs must be typed in."), true);
                return;
            }
            SetBusy(true, T("Đang dò mã camera trên VMS...", "Looking up cameras on the VMS..."));
            try
            {
                Dictionary<int, string> ids = await Task.Run(() => VmsShareRepository.FindVmsCameraIds(vms, cameras));
                if (IsDisposed) return;
                foreach (DataGridViewRow row in grid.Rows)
                {
                    string id;
                    if (row.Visible && ids.TryGetValue(((RowData)row.Tag).Camera.CameraId, out id)) row.Cells[colVmsId.Index].Value = id;
                }
                int missing = cameras.Count - ids.Count;
                ShowStatus(string.Format(T("Tìm được mã của {0} camera", "Found the IDs of {0} cameras"), ids.Count) +
                    (missing > 0 ? string.Format(T(", {0} camera không khớp IP hoặc tên trên VMS (nhập tay).", "; {0} cameras match no IP or name on the VMS (type them in)."), missing) : "."), missing > 0);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.UI, "Không dò được mã camera trên VMS", ex);
                if (!IsDisposed) ShowStatus(UserError.Text(ex), true);
            }
            finally
            {
                if (!IsDisposed) SetBusy(false, null);
            }
        }

        async void btnTest_Click(object sender, EventArgs e)
        {
            if (busy) return;
            grid.EndEdit();
            DataGridViewRow row = grid.CurrentRow;
            if (row == null || !row.Visible)
            {
                ShowStatus(T("Chọn một camera trong danh sách để gửi thử.", "Select a camera in the list first."), true);
                return;
            }
            string url = Text(row, colUrl), token = Text(row, colToken), name = ((RowData)row.Tag).Camera.DisplayName, id = Text(row, colVmsId);
            if (!VmsWebhookClient.IsValidUrl(url))
            {
                ShowStatus(T("Camera này chưa có REST URL hợp lệ.", "This camera has no valid REST URL."), true);
                return;
            }
            if (MessageBox.Show(FindForm(), string.Format(T("Gửi một sự kiện \"Kiểm tra kết nối\" của camera {0} tới:\n{1}\n\nSự kiện này sẽ được lưu thật trên VMS. Tiếp tục?",
                    "Send a connection test event for camera {0} to:\n{1}\n\nThe event will really be stored on the VMS. Continue?"), name, url),
                    btnTest.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int cameraId = ((RowData)row.Tag).Camera.CameraId;
            bool acceptSelfSigned = chkSelfSigned.Checked;
            SetBusy(true, T("Đang gửi thử...", "Sending..."));
            try
            {
                VmsSendResult result = await Task.Run(() => VmsWebhookClient.SendAsync(url, token, VmsWebhookClient.BuildTest(cameraId, id, name), null, false, acceptSelfSigned));
                if (IsDisposed) return;
                ShowStatus(result.Ok ? T("VMS đã nhận sự kiện thử của camera ", "The VMS accepted the test event of camera ") + name
                    : T("Gửi thử không thành công: ", "Test failed: ") + result.Error, !result.Ok);
            }
            finally
            {
                if (!IsDisposed) SetBusy(false, null);
            }
        }

        // chỉ cập nhật các cột kết quả, không đụng tới ô đang sửa
        async void btnRefresh_Click(object sender, EventArgs e)
        {
            if (busy) return;
            SetBusy(true, T("Đang cập nhật...", "Refreshing..."));
            try
            {
                Dictionary<int, VmsShareCamera> cameras = await Task.Run(() => repository.GetCameras(machineId).ToDictionary(c => c.CameraId));
                if (IsDisposed) return;
                foreach (DataGridViewRow row in grid.Rows)
                {
                    VmsShareCamera c;
                    if (cameras.TryGetValue(((RowData)row.Tag).Camera.CameraId, out c)) ShowResult(row, c);
                }
                UpdateSummary();
                ShowStatus(T("Đã cập nhật kết quả gửi lúc ", "Results refreshed at ") + DateTime.Now.ToString("HH:mm:ss"), false);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) ShowStatus(UserError.Text(ex), true);
            }
            finally
            {
                if (!IsDisposed) SetBusy(false, null);
            }
        }

        void Filter_Changed(object sender, EventArgs e)
        {
            var machine = cboMachine.SelectedItem as MachineItem;
            string search = txtSearch.Text.Trim();
            grid.EndEdit();
            grid.CurrentCell = null;   // không ẩn được dòng chứa ô hiện tại
            grid.ClearSelection();
            foreach (DataGridViewRow row in grid.Rows)
                row.Visible = (machine == null || machine.Id == null || ((RowData)row.Tag).Camera.MachineId == machine.Id) &&
                              Text(row, colCamera).IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0 && MatchesShow(row);
        }

        bool MatchesShow(DataGridViewRow row)
        {
            switch (cboShow.SelectedIndex)
            {
                case 1: return IsOn(row);
                case 2: return IsOn(row) && HasError(row);
                case 3: return IsOn(row) && Text(row, colVmsId) == "";
                default: return true;
            }
        }

        void chkEnabled_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSummary();
        }

        void SetBusy(bool value, string status)
        {
            busy = value;
            btnFindIds.Enabled = btnTest.Enabled = btnRefresh.Enabled = !value;
            btnApply.Enabled = !value && SelectedRows().Count > 0;
            UseWaitCursor = value;
            if (status != null) ShowStatus(status, false);
        }
        #endregion

        #region lưới
        void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var data = grid.Rows[e.RowIndex].Tag as RowData;
            if (data == null) return;
            string value = Convert.ToString(e.Value);
            bool on = IsOn(grid.Rows[e.RowIndex]);
            if (!on) e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = AppTheme.TextMuted;   // camera tắt: chữ mờ
            if (e.ColumnIndex == colToken.Index)
            {
                if (value != "") e.Value = "••••••";
                else if (data.TokenUnreadable) { e.Value = T("(không đọc được)", "(unreadable)"); e.CellStyle.ForeColor = AppTheme.Error; }
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colVmsId.Index && value == "" && on)
            {
                // chưa có mã VMS: sự kiện mang id camera của hệ thống này, VMS có thể không biết là camera nào
                e.Value = T("Chưa có, gửi ID ", "None, sending ") + data.Camera.CameraId;
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = Warning;
                e.FormattingApplied = true;
            }
        }

        void grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || grid.Rows[e.RowIndex].Tag == null) return;
            if (e.ColumnIndex == colEnabled.Index) grid.InvalidateRow(e.RowIndex);
            if (e.ColumnIndex == colEnabled.Index || e.ColumnIndex == colVmsId.Index) UpdateSummary();
        }

        // số camera sẽ được điền nhanh; chọn một camera lỗi thì hiện đủ nội dung lỗi (cột Kết quả hay bị cắt)
        void grid_SelectionChanged(object sender, EventArgs e)
        {
            List<DataGridViewRow> rows = SelectedRows();
            lblQuick.Text = rows.Count == 0 ? T("Chọn camera để điền nhanh:", "Select cameras to fill in:")
                : string.Format(T("Điền nhanh cho {0} camera đã chọn:", "Fill in {0} selected cameras:"), rows.Count);
            btnApply.Enabled = !busy && rows.Count > 0;
            if (rows.Count == 1 && HasError(rows[0])) ShowStatus(Text(rows[0], colCamera) + ": " + ((RowData)rows[0].Tag).Camera.LastError, true);
            else if (rows.Count > 0) ShowHint();
        }

        // ô tích có hiệu lực ngay, không phải rời ô
        void grid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (grid.CurrentCell is DataGridViewCheckBoxCell && grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        // ô nhập dùng chung cho mọi cột: bật / tắt che chữ theo cột; giá trị thật thay cho chữ hiển thị
        void grid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            var box = e.Control as TextBox;
            if (box == null || grid.CurrentCell == null) return;
            box.UseSystemPasswordChar = grid.CurrentCell.ColumnIndex == colToken.Index;
            string value = Convert.ToString(grid.CurrentCell.Value);
            if (box.Text == value) return;
            box.Text = value;
            box.SelectAll();
        }
        #endregion
    }
}
