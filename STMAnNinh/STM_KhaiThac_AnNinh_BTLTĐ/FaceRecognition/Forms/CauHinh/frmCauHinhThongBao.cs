using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pg;
using STM_KhaiThac_AnNinh.Forms.Main;

namespace STM_KhaiThac_AnNinh.Forms.CauHinh
{
    /// <summary>
    /// Cấu hình thông báo cảnh báo (Email / Zalo / SMS): người nhận, quy tắc, kênh, máy gửi, gửi thử, nhật ký.
    /// Form này KHÔNG gửi; việc gửi do CMS-AIS (STM_AnNinh_Chay_KM_Avigilon) thực hiện trên máy được chọn ở tab "Máy gửi".
    /// "Gửi thử" chỉ xếp một dòng vào hàng đợi (tbl_notify_queue).
    /// </summary>
    public class frmCauHinhThongBao : Form
    {
        readonly Db db = MainForm.configs.db;
        readonly bool canEdit;

        DataGridView gridRecipients, gridRules, gridLog;
        CheckedListBox listRuleRecipients;
        DataTable tblRecipients, tblRules;
        int currentRuleId = -1;

        // kênh
        TextBox txtSmtpHost, txtSmtpPort, txtSmtpUser, txtSmtpPass, txtSmtpFrom, txtSmtpFromName;
        CheckBox chkSmtpSsl;
        TextBox txtZaloAppId, txtZaloSecret, txtZaloAccess, txtZaloRefresh;

        // máy gửi + gửi thử
        TextBox txtSenderMachine, txtTestMessage;
        Label lblHeartbeat;
        ComboBox cmbTestRecipient, cmbTestChannel;

        public frmCauHinhThongBao()
        {
            canEdit = MainForm.configs.currentUser.Has("system.manage");
            Text = "Thông báo cảnh báo (Email / Zalo / SMS)";
            Size = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterParent;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(BuildRecipientsTab());
            tabs.TabPages.Add(BuildRulesTab());
            tabs.TabPages.Add(BuildChannelsTab());
            tabs.TabPages.Add(BuildSenderTab());
            tabs.TabPages.Add(BuildLogTab());
            Controls.Add(tabs);
            tabs.SelectedIndexChanged += (s, e) => { if (tabs.SelectedIndex == 4) LoadLog(); };

            Load += (s, e) => LoadAll();
        }

        #region Dựng giao diện

        static Button Btn(string text, EventHandler onClick, bool enabled = true)
        {
            var b = new Button { Text = text, AutoSize = true, Enabled = enabled, Margin = new Padding(4) };
            b.Click += onClick;
            return b;
        }

        static FlowLayoutPanel Bar(params Control[] items)
        {
            var p = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
            p.Controls.AddRange(items);
            return p;
        }

        static DataGridView Grid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = SystemColors.Window
            };
        }

        TabPage BuildRecipientsTab()
        {
            var page = new TabPage("Người nhận");
            gridRecipients = Grid();
            page.Controls.Add(gridRecipients);
            page.Controls.Add(Bar(
                Btn("Thêm", (s, e) => { if (tblRecipients != null) tblRecipients.Rows.Add(DBNull.Value, "", "", "", "", "", "", true); }, canEdit),
                Btn("Xóa dòng chọn", (s, e) => { foreach (DataGridViewRow r in gridRecipients.SelectedRows) gridRecipients.Rows.Remove(r); }, canEdit),
                Btn("Lưu", (s, e) => Guard(SaveRecipients), canEdit),
                new Label { Text = "Zalo user id: lấy từ webhook/danh sách người quan tâm Official Account; người nhận phải đã quan tâm OA.", AutoSize = true, Padding = new Padding(8, 8, 0, 0) }));
            return page;
        }

        TabPage BuildRulesTab()
        {
            var page = new TabPage("Quy tắc");
            gridRules = Grid();
            gridRules.Dock = DockStyle.Top;
            gridRules.Height = 240;
            gridRules.SelectionChanged += (s, e) => LoadRuleRecipients();
            listRuleRecipients = new CheckedListBox { Dock = DockStyle.Fill, CheckOnClick = true };
            var help = new Label
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(6),
                Text = "Nguồn: event (sự kiện AI, loại: 1 cháy/khói, 2 đám đông, 3 vùng cấm, 4 đánh nhau, 5 ngã, 6 vũ khí, 7 camera bị che), computer_alert, cabinet_alert. " +
                       "Trống = tất cả loại / camera. Kênh: email,zalo,sms. Khung giờ dạng HH:mm (trống = cả ngày). Người nhận của quy tắc chọn ở danh sách dưới rồi bấm Lưu."
            };
            page.Controls.Add(listRuleRecipients);
            page.Controls.Add(help);
            page.Controls.Add(Bar(
                Btn("Thêm quy tắc", (s, e) => { if (tblRules != null) tblRules.Rows.Add(DBNull.Value, "Quy tắc mới", "event", DBNull.Value, DBNull.Value, "email,zalo", 300, "", "", true, true); }, canEdit),
                Btn("Xóa dòng chọn", (s, e) => { foreach (DataGridViewRow r in gridRules.SelectedRows) gridRules.Rows.Remove(r); }, canEdit),
                Btn("Lưu", (s, e) => Guard(SaveRules), canEdit)));
            page.Controls.Add(gridRules);
            return page;
        }

        TabPage BuildChannelsTab()
        {
            var page = new TabPage("Kênh");
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true, Padding = new Padding(8) };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Action<string> header = t => { var l = new Label { Text = t, Font = new Font(Font, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 10, 0, 4) }; table.Controls.Add(l); table.SetColumnSpan(l, 2); };
            Func<string, bool, TextBox> row = (label, secret) =>
            {
                table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 0, 0) });
                var t = new TextBox { Width = 420, UseSystemPasswordChar = secret, Enabled = canEdit };
                table.Controls.Add(t);
                return t;
            };

            header("Email (SMTP)");
            txtSmtpHost = row("Máy chủ SMTP", false);
            txtSmtpPort = row("Cổng", false);
            table.Controls.Add(new Label { Text = "SSL/TLS", AutoSize = true });
            chkSmtpSsl = new CheckBox { Checked = true, Enabled = canEdit }; table.Controls.Add(chkSmtpSsl);
            txtSmtpUser = row("Tài khoản", false);
            txtSmtpPass = row("Mật khẩu (gmail: mật khẩu ứng dụng)", true);
            txtSmtpFrom = row("Địa chỉ gửi (From)", false);
            txtSmtpFromName = row("Tên hiển thị", false);

            header("Zalo Official Account");
            txtZaloAppId = row("App ID", false);
            txtZaloSecret = row("Secret key", true);
            txtZaloAccess = row("Access token", true);
            txtZaloRefresh = row("Refresh token", true);
            var note = new Label { Text = "Chỉ cần nhập refresh token ban đầu; CMS-AIS tự làm mới access token và ghi lại vào CSDL. Không dùng chung refresh token này ở nơi khác.", AutoSize = true, MaximumSize = new Size(560, 0) };
            table.Controls.Add(note); table.SetColumnSpan(note, 2);

            header("SMS (modem GSM)");
            var sms = new Label { Text = "Chưa cài đặt, sẽ làm sau.", AutoSize = true }; table.Controls.Add(sms); table.SetColumnSpan(sms, 2);

            var save = Btn("Lưu cấu hình kênh", (s, e) => Guard(SaveChannels), canEdit);
            table.Controls.Add(save); table.SetColumnSpan(save, 2);
            page.Controls.Add(table);
            return page;
        }

        TabPage BuildSenderTab()
        {
            var page = new TabPage("Máy gửi & gửi thử");
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true, Padding = new Padding(8) };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            table.Controls.Add(new Label { Text = "Máy được phép gửi", AutoSize = true, Margin = new Padding(0, 6, 0, 0) });
            var p1 = new FlowLayoutPanel { AutoSize = true };
            txtSenderMachine = new TextBox { Width = 220, Enabled = canEdit };
            p1.Controls.Add(txtSenderMachine);
            p1.Controls.Add(Btn("Dùng máy này", (s, e) => txtSenderMachine.Text = Environment.MachineName, canEdit));
            p1.Controls.Add(Btn("Lưu", (s, e) => Guard(SaveSender), canEdit));
            table.Controls.Add(p1);

            table.Controls.Add(new Label { Text = "Tên máy chạy CMS-AIS (và giữ modem/token). Chỉ máy này gửi tin; để trống thì không máy nào gửi.", AutoSize = true, MaximumSize = new Size(560, 0) });
            table.SetColumnSpan(table.Controls[table.Controls.Count - 1], 2);
            table.Controls.Add(new Label { Text = "Lần hoạt động cuối", AutoSize = true });
            lblHeartbeat = new Label { AutoSize = true }; table.Controls.Add(lblHeartbeat);

            var h = new Label { Text = "Gửi thử", Font = new Font(Font, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 14, 0, 4) };
            table.Controls.Add(h); table.SetColumnSpan(h, 2);
            table.Controls.Add(new Label { Text = "Người nhận", AutoSize = true });
            cmbTestRecipient = new ComboBox { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList }; table.Controls.Add(cmbTestRecipient);
            table.Controls.Add(new Label { Text = "Kênh", AutoSize = true });
            cmbTestChannel = new ComboBox { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTestChannel.Items.AddRange(new object[] { "email", "zalo", "sms" }); cmbTestChannel.SelectedIndex = 0; table.Controls.Add(cmbTestChannel);
            table.Controls.Add(new Label { Text = "Nội dung", AutoSize = true });
            txtTestMessage = new TextBox { Width = 420, Text = "Tin nhan thu tu CMS-AIS" }; table.Controls.Add(txtTestMessage);
            var send = Btn("Xếp vào hàng đợi", (s, e) => Guard(QueueTest), canEdit); table.Controls.Add(send); table.SetColumnSpan(send, 2);
            table.Controls.Add(new Label { Text = "Kết quả xem ở tab Nhật ký (máy gửi sẽ gửi trong vài giây).", AutoSize = true }); table.SetColumnSpan(table.Controls[table.Controls.Count - 1], 2);
            page.Controls.Add(table);
            return page;
        }

        TabPage BuildLogTab()
        {
            var page = new TabPage("Nhật ký");
            gridLog = Grid(); gridLog.ReadOnly = true;
            page.Controls.Add(gridLog);
            page.Controls.Add(Bar(
                Btn("Làm mới", (s, e) => LoadLog()),
                Btn("Gửi lại dòng thất bại đã chọn", (s, e) => Guard(RetrySelected), canEdit)));
            return page;
        }

        #endregion

        #region Dữ liệu

        void Guard(Action a)
        {
            try { a(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        void EnsureSchema()
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("Migrations.V002__thong_bao.sql"))
            using (var r = new StreamReader(s)) db.Execute(r.ReadToEnd());   // idempotent
        }

        void LoadAll()
        {
            Guard(() =>
            {
                EnsureSchema();
                LoadRecipients();
                LoadRules();
                LoadChannels();
                LoadSender();
            });
        }

        void LoadRecipients()
        {
            tblRecipients = db.GetTable("select id, full_name, unit, phone, zalo_user_id, email, note, is_active from tbl_notify_recipients order by id");
            gridRecipients.DataSource = tblRecipients;
            Caption(gridRecipients, "id", "Mã", true); Caption(gridRecipients, "full_name", "Họ tên"); Caption(gridRecipients, "unit", "Đơn vị");
            Caption(gridRecipients, "phone", "Điện thoại"); Caption(gridRecipients, "zalo_user_id", "Zalo user id"); Caption(gridRecipients, "email", "Email");
            Caption(gridRecipients, "note", "Ghi chú"); Caption(gridRecipients, "is_active", "Hoạt động");
            gridRecipients.ReadOnly = !canEdit;

            cmbTestRecipient.Items.Clear();
            foreach (DataRow r in tblRecipients.Rows) cmbTestRecipient.Items.Add(new Item((int)r["id"], r["full_name"] + " (" + r["email"] + " / " + r["zalo_user_id"] + ")"));
            if (cmbTestRecipient.Items.Count > 0) cmbTestRecipient.SelectedIndex = 0;
        }

        void LoadRules()
        {
            tblRules = db.GetTable(@"select id, name, source, event_type, camera_index, channels, min_interval_seconds,
                                            to_char(active_from, 'HH24:MI') as active_from, to_char(active_to, 'HH24:MI') as active_to, include_image, is_active
                                     from tbl_notify_rules order by id");
            gridRules.DataSource = tblRules;
            Caption(gridRules, "id", "Mã", true); Caption(gridRules, "name", "Tên"); Caption(gridRules, "source", "Nguồn"); Caption(gridRules, "event_type", "Loại SK");
            Caption(gridRules, "camera_index", "Camera"); Caption(gridRules, "channels", "Kênh"); Caption(gridRules, "min_interval_seconds", "Chặn lặp (giây)");
            Caption(gridRules, "active_from", "Từ giờ"); Caption(gridRules, "active_to", "Đến giờ"); Caption(gridRules, "include_image", "Kèm ảnh"); Caption(gridRules, "is_active", "Hoạt động");
            gridRules.ReadOnly = !canEdit;
        }

        static void Caption(DataGridView g, string col, string text, bool readOnly = false)
        {
            if (!g.Columns.Contains(col)) return;
            g.Columns[col].HeaderText = text;
            if (readOnly) g.Columns[col].ReadOnly = true;
        }

        class Item
        {
            public int Id; public string Text;
            public Item(int id, string text) { Id = id; Text = text; }
            public override string ToString() { return Text; }
        }

        void SaveRecipients()
        {
            gridRecipients.EndEdit();
            db.InTransaction(tx =>
            {
                foreach (DataRow r in tblRecipients.Rows)
                {
                    if (r.RowState == DataRowState.Deleted)
                    {
                        object id = r["id", DataRowVersion.Original];
                        if (!(id is DBNull)) tx.Execute("delete from tbl_notify_recipients where id = @id", new { id = (int)id });
                        continue;
                    }
                    if (r.RowState != DataRowState.Added && r.RowState != DataRowState.Modified) continue;
                    var p = new
                    {
                        full_name = S(r["full_name"]) ?? "",
                        unit = S(r["unit"]),
                        phone = S(r["phone"]),
                        zalo = S(r["zalo_user_id"]),
                        email = S(r["email"]),
                        note = S(r["note"]),
                        active = r["is_active"] is DBNull ? true : (bool)r["is_active"],
                        id = r["id"] is DBNull ? 0 : (int)r["id"]
                    };
                    if (r["id"] is DBNull)
                        tx.Execute("insert into tbl_notify_recipients (full_name, unit, phone, zalo_user_id, email, note, is_active) values (@full_name, @unit, @phone, @zalo, @email, @note, @active)", p);
                    else
                        tx.Execute("update tbl_notify_recipients set full_name=@full_name, unit=@unit, phone=@phone, zalo_user_id=@zalo, email=@email, note=@note, is_active=@active where id=@id", p);
                }
            });
            LoadRecipients();
            MessageBox.Show("Đã lưu người nhận.");
        }

        static string S(object o) { return o == null || o is DBNull || string.IsNullOrWhiteSpace(o.ToString()) ? null : o.ToString().Trim(); }
        static int? I(object o) { int v; return o == null || o is DBNull || !int.TryParse(o.ToString(), out v) ? (int?)null : v; }

        void SaveRules()
        {
            gridRules.EndEdit();
            SaveRuleRecipients();
            db.InTransaction(tx =>
            {
                foreach (DataRow r in tblRules.Rows)
                {
                    if (r.RowState == DataRowState.Deleted)
                    {
                        object id = r["id", DataRowVersion.Original];
                        if (!(id is DBNull)) tx.Execute("delete from tbl_notify_rules where id = @id", new { id = (int)id });
                        continue;
                    }
                    if (r.RowState != DataRowState.Added && r.RowState != DataRowState.Modified) continue;
                    var p = new
                    {
                        name = S(r["name"]) ?? "Quy tắc",
                        source = S(r["source"]) ?? "event",
                        et = (short?)I(r["event_type"]),
                        cam = I(r["camera_index"]),
                        channels = S(r["channels"]) ?? "email",
                        secs = I(r["min_interval_seconds"]) ?? 300,
                        af = Time(r["active_from"]),
                        at = Time(r["active_to"]),
                        img = r["include_image"] is DBNull ? true : (bool)r["include_image"],
                        active = r["is_active"] is DBNull ? true : (bool)r["is_active"],
                        id = r["id"] is DBNull ? 0 : (int)r["id"]
                    };
                    if (r["id"] is DBNull)
                        tx.Execute(@"insert into tbl_notify_rules (name, source, event_type, camera_index, channels, min_interval_seconds, active_from, active_to, include_image, is_active)
                                     values (@name, @source, @et, @cam, @channels, @secs, @af, @at, @img, @active)", p);
                    else
                        tx.Execute(@"update tbl_notify_rules set name=@name, source=@source, event_type=@et, camera_index=@cam, channels=@channels, min_interval_seconds=@secs,
                                     active_from=@af, active_to=@at, include_image=@img, is_active=@active where id=@id", p);
                }
            });
            currentRuleId = -1;
            LoadRules();
            MessageBox.Show("Đã lưu quy tắc.");
        }

        static TimeSpan? Time(object o)
        {
            string s = S(o);
            if (s == null) return null;
            TimeSpan t;
            if (!TimeSpan.TryParse(s, out t)) throw new Exception("Giờ không hợp lệ: " + s + " (dạng HH:mm)");
            return t;
        }

        // Người nhận của quy tắc đang chọn
        void LoadRuleRecipients()
        {
            SaveRuleRecipientsIfAny();
            listRuleRecipients.Items.Clear();
            currentRuleId = -1;
            if (gridRules.CurrentRow == null) return;
            var row = (gridRules.CurrentRow.DataBoundItem as DataRowView);
            if (row == null || row.Row["id"] is DBNull) return;
            currentRuleId = (int)row.Row["id"];
            var selected = new HashSet<int>(db.Query<int>("select recipient_id from tbl_notify_rule_recipients where rule_id = @id", new { id = currentRuleId }));
            foreach (var r in db.Query<RecipientName>("select id, full_name from tbl_notify_recipients order by full_name"))
                listRuleRecipients.Items.Add(new Item(r.Id, r.FullName), selected.Contains(r.Id));
        }

        class RecipientName { public int Id { get; set; } public string FullName { get; set; } }

        void SaveRuleRecipientsIfAny() { /* chỉ lưu khi bấm "Lưu" */ }

        void SaveRuleRecipients()
        {
            if (currentRuleId < 0) return;
            int rule = currentRuleId;
            db.InTransaction(tx =>
            {
                tx.Execute("delete from tbl_notify_rule_recipients where rule_id = @rule", new { rule });
                foreach (Item it in listRuleRecipients.CheckedItems)
                    tx.Execute("insert into tbl_notify_rule_recipients (rule_id, recipient_id) values (@rule, @rid)", new { rule, rid = it.Id });
            });
        }

        void LoadChannels()
        {
            JObject mail = Cfg("email"), zalo = Cfg("zalo");
            txtSmtpHost.Text = (string)mail["host"]; txtSmtpPort.Text = (string)mail["port"] ?? "587";
            chkSmtpSsl.Checked = mail["ssl"] == null || (bool)mail["ssl"];
            txtSmtpUser.Text = (string)mail["user"]; txtSmtpPass.Text = (string)mail["password"];
            txtSmtpFrom.Text = (string)mail["from"]; txtSmtpFromName.Text = (string)mail["from_name"];
            txtZaloAppId.Text = (string)zalo["app_id"]; txtZaloSecret.Text = (string)zalo["secret_key"];
            txtZaloAccess.Text = (string)zalo["access_token"]; txtZaloRefresh.Text = (string)zalo["refresh_token"];
        }

        JObject Cfg(string channel)
        {
            string json = db.Scalar<string>("select config_json from tbl_notify_channel_config where channel = @channel", new { channel });
            try { return string.IsNullOrWhiteSpace(json) ? new JObject() : JObject.Parse(json); } catch (Exception) { return new JObject(); }
        }

        void SaveCfg(string channel, JObject c)
        {
            db.Execute(@"insert into tbl_notify_channel_config (channel, config_json, updated_at) values (@channel, @json, now())
                         on conflict (channel) do update set config_json = excluded.config_json, updated_at = now()",
                new { channel, json = c.ToString(Formatting.None) });
        }

        void SaveChannels()
        {
            int port;
            if (!int.TryParse(txtSmtpPort.Text, out port)) throw new Exception("Cổng SMTP không hợp lệ.");
            var mail = new JObject
            {
                ["host"] = txtSmtpHost.Text.Trim(), ["port"] = port, ["ssl"] = chkSmtpSsl.Checked, ["user"] = txtSmtpUser.Text.Trim(),
                ["password"] = txtSmtpPass.Text, ["from"] = txtSmtpFrom.Text.Trim(), ["from_name"] = txtSmtpFromName.Text.Trim()
            };
            SaveCfg("email", mail);

            JObject old = Cfg("zalo");
            var zalo = new JObject
            {
                ["app_id"] = txtZaloAppId.Text.Trim(), ["secret_key"] = txtZaloSecret.Text.Trim(),
                ["access_token"] = txtZaloAccess.Text.Trim(), ["refresh_token"] = txtZaloRefresh.Text.Trim(),
                ["expires_at"] = old["expires_at"]
            };
            // Access token nhập tay: coi là còn hạn tới 24 giờ; CMS-AIS làm mới khi sắp hết.
            if ((string)old["access_token"] != (string)zalo["access_token"])
                zalo["expires_at"] = DateTime.UtcNow.AddHours(24).ToString("o");
            SaveCfg("zalo", zalo);
            MessageBox.Show("Đã lưu cấu hình kênh.");
        }

        void LoadSender()
        {
            var s = db.GetTable("select sender_machine, sender_heartbeat from tbl_notify_settings where id = 0");
            if (s.Rows.Count == 0) return;
            txtSenderMachine.Text = S(s.Rows[0]["sender_machine"]) ?? "";
            lblHeartbeat.Text = s.Rows[0]["sender_heartbeat"] is DBNull ? "(chưa có)" : ((DateTime)s.Rows[0]["sender_heartbeat"]).ToString("HH:mm:ss dd/MM/yyyy");
        }

        void SaveSender()
        {
            db.Execute("update tbl_notify_settings set sender_machine = @m where id = 0", new { m = S(txtSenderMachine.Text) });
            MessageBox.Show("Đã lưu máy gửi.");
        }

        void QueueTest()
        {
            var rec = cmbTestRecipient.SelectedItem as Item;
            if (rec == null) throw new Exception("Chọn người nhận (cần thêm người nhận trước).");
            string ch = (string)cmbTestChannel.SelectedItem;
            int n = db.Execute(@"insert into tbl_notify_queue (source, channel, recipient_id, to_address, subject, body)
                                 select 'manual', @ch, r.id, case @ch when 'email' then r.email when 'zalo' then r.zalo_user_id else r.phone end, 'THU NGHIEM CMS-AIS', @msg
                                 from tbl_notify_recipients r
                                 where r.id = @id and coalesce(case @ch when 'email' then r.email when 'zalo' then r.zalo_user_id else r.phone end, '') <> ''",
                new { ch, id = rec.Id, msg = txtTestMessage.Text });
            MessageBox.Show(n > 0 ? "Đã xếp vào hàng đợi. Xem kết quả ở tab Nhật ký." : "Người nhận chưa có thông tin cho kênh này.");
        }

        void LoadLog()
        {
            Guard(() =>
            {
                gridLog.DataSource = db.GetTable(@"select q.id, q.created_at, q.source, q.channel, r.full_name, q.to_address, q.subject,
                                                          case q.status when 0 then 'Chờ' when 1 then 'Đang gửi' when 2 then 'Đã gửi' else 'Thất bại' end as status,
                                                          q.attempts, q.sent_at, q.last_error
                                                   from tbl_notify_queue q left join tbl_notify_recipients r on r.id = q.recipient_id
                                                   order by q.id desc limit 300");
                LoadSender();
            });
        }

        void RetrySelected()
        {
            foreach (DataGridViewRow r in gridLog.SelectedRows)
            {
                long id = Convert.ToInt64(r.Cells["id"].Value);
                db.Execute("update tbl_notify_queue set status = 0, attempts = 0, next_attempt_at = now(), last_error = null where id = @id and status = 3", new { id });
            }
            LoadLog();
        }

        #endregion
    }
}
