using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Pg;
using STM.Shared.Security;
using RestSharp;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Integration.Elastic;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Forms.Setup.General
{
    /// <summary>
    /// Cấu hình các kết nối trong %ProgramData%\Silver Sea Software\CMS-AIS_Reporting\connections.json: CSDL PostgreSQL chính, VMS (xem video), Elasticsearch, máy chủ ảnh.
    /// Mở từ menu Hệ thống > Cấu hình CSDL, hoặc khi khởi động không kết nối được CSDL. Form chỉ ghi file; người gọi áp dụng.
    /// </summary>
    public partial class frmCauHinhPostgreSQL : Form
    {
        readonly bool running;          // mở khi phần mềm đang chạy (không bắt kiểm tra CSDL nếu không đổi)
        AppConnections original;        // nội dung file lúc mở form

        /// <summary>Đã đổi máy chủ / CSDL / tài khoản của CSDL chính (cần khởi động lại).</summary>
        public bool DatabaseChanged { get; private set; }
        /// <summary>Đã đổi máy chủ / tài khoản MQTT.</summary>
        public bool MqttChanged { get; private set; }
        /// <summary>Cấu hình vừa lưu.</summary>
        public AppConnections Saved { get; private set; }

        public frmCauHinhPostgreSQL() : this(false) { }

        public frmCauHinhPostgreSQL(bool running)
        {
            this.running = running;
            InitializeComponent();
            Lang.Apply(this);
        }

        private void frmCauHinhPostgreSQL_Load(object sender, EventArgs e)
        {
            string error;
            // máy mới cài: địa chỉ để trống cho người cài tự nhập (cổng và tên CSDL giữ mặc định)
            original = ConnectionStore.Load(out error) ?? new AppConnections { ImageServer = new ServerEndpoint { Host = "", Port = 85 } };
            if (error != null)
            {
                Show(error, false);
                btnSave.Enabled = false;   // không ghi đè file đang lỗi
            }
            Fill(original);
        }

        void Fill(AppConnections c)
        {
            DatabaseEndpoint d = c.Database ?? new DatabaseEndpoint { Host = "", Name = Configuration.databaseName };
            txtServer.Text = d.Host;
            SetPort(numPort, d.Port);
            txtDatabase.Text = d.Name;
            txtUser.Text = d.Username;
            txtPassword.Text = ConnectionSecret.Unprotect(d.Password);

            VmsConnection vms = c.Vms ?? new VmsConnection();
            DatabaseEndpoint v = vms.Database ?? new DatabaseEndpoint { Host = "" };
            txtVmsDbHost.Text = v.Host;
            SetPort(numVmsDbPort, v.Port);
            txtVmsDbName.Text = v.Name;
            txtVmsDbUser.Text = v.Username;
            txtVmsDbPassword.Text = ConnectionSecret.Unprotect(v.Password);

            VmsServer s = vms.Server ?? new VmsServer();
            txtVmsHost.Text = s.Host;
            SetPort(numVmsApiPort, s.ApiPort);
            SetPort(numVmsRecordPort, s.RecordPort);
            txtVmsUser.Text = s.Username;
            numVmsSecondsBefore.Value = Math.Max(numVmsSecondsBefore.Minimum, Math.Min(numVmsSecondsBefore.Maximum, s.SecondsBefore));
            numVmsSecondsAfter.Value = Math.Max(numVmsSecondsAfter.Minimum, Math.Min(numVmsSecondsAfter.Maximum, s.SecondsAfter));
            txtVmsPassword.Text = ConnectionSecret.Unprotect(s.Password);

            ElasticsearchConnection es = c.Elasticsearch ?? new ElasticsearchConnection { Uri = "" };
            txtElasticUri.Text = es.Uri;
            txtElasticUser.Text = es.Username;
            txtElasticPassword.Text = ConnectionSecret.Unprotect(es.Password);
            txtElasticFingerprint.Text = es.CertificateFingerprint;

            ServerEndpoint image = c.ImageServer ?? new ServerEndpoint { Host = "", Port = 85 };
            txtImageHost.Text = image.Host;
            SetPort(numImagePort, image.Port);

            MqttEndpoint mqtt = c.Mqtt ?? new MqttEndpoint();
            txtMqttHost.Text = mqtt.Host;
            SetPort(numMqttPort, mqtt.Port);
            txtMqttUser.Text = mqtt.Username;
            txtMqttPassword.Text = ConnectionSecret.Unprotect(mqtt.Password);
            chkMqttTls.Checked = mqtt.UseTls;
        }

        MqttEndpoint ReadMqtt()
        {
            if (original.Mqtt == null && txtMqttHost.Text.Trim() == "") return null;
            return new MqttEndpoint
            {
                Host = txtMqttHost.Text.Trim(),
                Port = (int)numMqttPort.Value,
                Username = txtMqttUser.Text.Trim(),
                Password = ConnectionSecret.Protect(txtMqttPassword.Text),
                UseTls = chkMqttTls.Checked,
            };
        }

        bool IsMqttChanged(MqttEndpoint m)
        {
            MqttEndpoint old = original.Mqtt;
            if (m == null || old == null) return m != old;
            return m.Host != old.Host || m.Port != old.Port || m.Username != old.Username || m.UseTls != old.UseTls
                || txtMqttPassword.Text != ConnectionSecret.Unprotect(old.Password);
        }

        static void SetPort(NumericUpDown box, int port)
        {
            if (port >= box.Minimum && port <= box.Maximum) box.Value = port;
        }

        #region đọc giá trị trên form
        DatabaseEndpoint ReadDatabase()
        {
            var d = new DatabaseEndpoint
            {
                Host = txtServer.Text.Trim(),
                Port = (int)numPort.Value,
                Name = txtDatabase.Text.Trim(),
                Username = txtUser.Text.Trim(),
                Password = ConnectionSecret.Protect(txtPassword.Text),
                PoolMax = 50,
                ConnectTimeoutSeconds = 15,
                CommandTimeoutSeconds = 60,
            };
            DatabaseEndpoint old = original.Database;
            if (old != null)   // giữ các thông số chỉ sửa trong file
            {
                d.PoolMax = old.PoolMax;
                d.ConnectTimeoutSeconds = old.ConnectTimeoutSeconds;
                d.CommandTimeoutSeconds = old.CommandTimeoutSeconds;
            }
            return d;
        }

        DatabaseEndpoint ReadVmsDatabase()
        {
            if (txtVmsDbHost.Text.Trim() == "" || txtVmsDbName.Text.Trim() == "") return null;
            return new DatabaseEndpoint
            {
                Host = txtVmsDbHost.Text.Trim(),
                Port = (int)numVmsDbPort.Value,
                Name = txtVmsDbName.Text.Trim(),
                Username = txtVmsDbUser.Text.Trim(),
                Password = ConnectionSecret.Protect(txtVmsDbPassword.Text),
            };
        }

        VmsServer ReadVmsServer()
        {
            return new VmsServer
            {
                Host = txtVmsHost.Text.Trim(),
                ApiPort = (int)numVmsApiPort.Value,
                RecordPort = (int)numVmsRecordPort.Value,
                Username = txtVmsUser.Text.Trim(),
                SecondsBefore = (int)numVmsSecondsBefore.Value,
                SecondsAfter = (int)numVmsSecondsAfter.Value,
                Password = ConnectionSecret.Protect(txtVmsPassword.Text),
            };
        }

        ElasticsearchConnection ReadElasticsearch()
        {
            if (txtElasticUri.Text.Trim() == "") return null;
            return new ElasticsearchConnection
            {
                Uri = txtElasticUri.Text.Trim(),
                Username = txtElasticUser.Text.Trim(),
                Password = ConnectionSecret.Protect(txtElasticPassword.Text),
                CertificateFingerprint = txtElasticFingerprint.Text.Trim(),
            };
        }

        AppConnections ReadForm()
        {
            return new AppConnections
            {
                Database = ReadDatabase(),
                Vms = new VmsConnection { Database = ReadVmsDatabase(), Server = ReadVmsServer() },
                Elasticsearch = ReadElasticsearch(),
                ImageServer = new ServerEndpoint { Host = txtImageHost.Text.Trim(), Port = (int)numImagePort.Value },
                Mqtt = ReadMqtt(),
            };
        }

        bool IsDatabaseChanged(DatabaseEndpoint d)
        {
            DatabaseEndpoint old = original.Database;
            return old == null || d.Host != old.Host || d.Port != old.Port || d.Name != old.Name || d.Username != old.Username
                || txtPassword.Text != ConnectionSecret.Unprotect(old.Password);
        }
        #endregion

        #region kiểm tra kết nối (tab đang mở)
        private async void btnTest_Click(object sender, EventArgs e)
        {
            var tests = new List<Func<string>>();
            if (tabs.SelectedTab == tabMqtt)
            {
                string host = txtMqttHost.Text.Trim(), user = txtMqttUser.Text.Trim(), password = txtMqttPassword.Text;
                int port = (int)numMqttPort.Value;
                bool tls = chkMqttTls.Checked;
                if (host != "") tests.Add(() => Result("MQTT", STM_KhaiThac_AnNinh.Integration.Mqtt.MqttClient_Publisher.TestConnectionAsync(host, port, user, password, tls).GetAwaiter().GetResult()));
            }
            else if (tabs.SelectedTab == tabDatabase)
            {
                DatabaseEndpoint d = ReadDatabase();
                tests.Add(() => TestDatabase("CSDL", d));
            }
            else if (tabs.SelectedTab == tabVms)
            {
                DatabaseEndpoint d = ReadVmsDatabase();
                VmsServer s = ReadVmsServer();
                if (d != null) tests.Add(() => TestDatabase(Lang.T("CSDL ghi hình"), d));
                if (s.Host != "") tests.Add(() => TestVmsServer(s));
            }
            else if (tabs.SelectedTab == tabElastic)
            {
                ElasticsearchConnection es = ReadElasticsearch();
                if (es != null) tests.Add(() => TestElasticsearch(es));
            }
            else
            {
                string host = txtImageHost.Text.Trim();
                int port = (int)numImagePort.Value;
                if (host != "") tests.Add(() => TestImageServer(host, port));
            }
            if (tests.Count == 0)
            {
                Show(Lang.T("Chưa nhập thông tin để kiểm tra."), false);
                return;
            }

            SetBusy(true);
            var lines = new List<string>();
            bool ok = true;
            foreach (Func<string> test in tests)
            {
                string line = await Task.Run(test);
                ok &= line.EndsWith(Lang.T("Kết nối thành công."));
                lines.Add(line);
            }
            if (IsDisposed) return;
            SetBusy(false);
            Show(string.Join(Environment.NewLine, lines), ok);
        }

        static string Result(string name, string error)
        {
            return name + ": " + (error == null ? Lang.T("Kết nối thành công.") : Lang.T("Không kết nối được: ") + error);
        }

        static string TestDatabase(string name, DatabaseEndpoint d)
        {
            return Result(name, PingDatabase(d));
        }

        // null = kết nối được
        static string PingDatabase(DatabaseEndpoint d)
        {
            try
            {
                PgOptions o = ConnectionStore.ToPgOptions(d, "STM-KhaiThac-Config");
                string error;
                return new Db(o).Ping(out error) ? null : error;
            }
            catch (Exception ex)
            {
                return UserError.Text(ex);
            }
        }

        static string TestVmsServer(VmsServer s)
        {
            try
            {
                var client = new RestClient("http://" + s.Host + ":" + s.ApiPort) { Timeout = 5000 };
                var request = new RestRequest("/vms/get_token", Method.POST);
                request.AddParameter("application/json",
                    JsonConvert.SerializeObject(new { username = s.Username, password = ConnectionSecret.Unprotect(s.Password) }), ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                string error = response.StatusCode == HttpStatusCode.OK && !string.IsNullOrEmpty(response.Content)
                    ? CheckVmsToken(response.Content) : UserError.Http((int)response.StatusCode);
                return Result(Lang.T("Máy VMS"), error);
            }
            catch (Exception ex)
            {
                return Result(Lang.T("Máy VMS"), UserError.Text(ex));
            }
        }

        // máy VMS có thể trả 200 kèm lỗi (sai mật khẩu): như lúc xem video, chỉ coi là được khi có token; null = được
        static string CheckVmsToken(string content)
        {
            var json = Newtonsoft.Json.Linq.JObject.Parse(content);
            var data = json["data"] as Newtonsoft.Json.Linq.JObject;
            if (data != null && !string.IsNullOrEmpty((string)data["token"])) return null;
            return ReportText.T("Máy VMS từ chối đăng nhập, kiểm tra tài khoản và mật khẩu.", "The VMS server rejected the sign-in. Check the user name and password.");
        }

        static string TestElasticsearch(ElasticsearchConnection es)
        {
            try
            {
                Uri uri;
                if (!Uri.TryCreate(es.Uri, UriKind.Absolute, out uri)) return Result("ElasticSearch", Lang.T("Địa chỉ không hợp lệ."));
                var response = ElasticConnection.CreateElasticClient(es, uri).Ping(p => p.RequestConfiguration(r => r.RequestTimeout(TimeSpan.FromSeconds(5))));
                string error = null;
                if (!response.IsValid)
                    error = response.ApiCall.HttpStatusCode == null && response.OriginalException != null
                        ? UserError.Text(response.OriginalException) : UserError.Http(response.ApiCall.HttpStatusCode);
                return Result("ElasticSearch", error);
            }
            catch (Exception ex)
            {
                return Result("ElasticSearch", UserError.Text(ex));
            }
        }

        // máy chủ ảnh: web trả lời bất kỳ mã nào (kể cả 403/404 ở trang gốc) là thông
        static string TestImageServer(string host, int port)
        {
            string name = Lang.T("Máy chủ ảnh");
            try
            {
                var request = (HttpWebRequest)WebRequest.Create("http://" + host + ":" + port + "/");
                request.Timeout = 5000;
                using (request.GetResponse()) { }
                return Result(name, null);
            }
            catch (WebException ex)
            {
                return Result(name, ex.Response != null ? null : UserError.Text(ex));
            }
            catch (Exception ex)
            {
                return Result(name, UserError.Text(ex));
            }
        }

        void SetBusy(bool busy)
        {
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            btnTest.Enabled = btnTestVms.Enabled = btnTestLuuTruAnh.Enabled = btnTestElastic.Enabled = btnTestMqtt.Enabled = btnSave.Enabled = !busy;
            if (busy) Show(Lang.T("Đang kiểm tra..."), true);
        }

        void Show(string text, bool ok)
        {
            lblKetQua.ForeColor = ok ? Color.ForestGreen : Color.Firebrick;
            lblKetQua.Text = text;
        }
        #endregion

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (txtServer.Text.Trim() == "" || txtDatabase.Text.Trim() == "" || txtUser.Text.Trim() == "")
            {
                tabs.SelectedTab = tabDatabase;
                Show(Lang.T("Hãy nhập máy chủ, tên CSDL và tài khoản."), false);
                return;
            }
            Uri uri;
            if (txtElasticUri.Text.Trim() != "" && !Uri.TryCreate(txtElasticUri.Text.Trim(), UriKind.Absolute, out uri))
            {
                tabs.SelectedTab = tabElastic;
                Show("ElasticSearch: " + Lang.T("Địa chỉ không hợp lệ."), false);
                return;
            }

            if (txtImageHost.Text.Trim() == "")
            {
                tabs.SelectedTab = tabLuuTruAnh;
                Show(Lang.T("Hãy nhập địa chỉ máy chủ ảnh."), false);
                return;
            }

            AppConnections c = ReadForm();
            bool changed = IsDatabaseChanged(c.Database);

            // CSDL chính chỉ được lưu khi kết nối được (lúc khởi động hoặc khi có thay đổi)
            if (!running || changed)
            {
                SetBusy(true);
                string error = await Task.Run(() => PingDatabase(c.Database));
                if (IsDisposed) return;
                SetBusy(false);
                if (error != null)
                {
                    tabs.SelectedTab = tabDatabase;
                    Show(Lang.T("Không kết nối được: ") + error, false);
                    return;
                }
            }

            try
            {
                ConnectionStore.Save(c);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không ghi được cấu hình CSDL", ex);
                Show(Lang.T("Không ghi được file cấu hình. Chi tiết xem trong nhật ký phần mềm."), false);
                return;
            }
            Saved = c;
            MqttChanged = IsMqttChanged(c.Mqtt);
            DatabaseChanged = changed;
            STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.Record("config", "system.connection.update", "Lưu cấu hình kết nối CSDL", permission: "system.connection", detail: new { databaseChanged = changed });
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
