using System;
using System.Diagnostics;
using System.Windows.Forms;
using CefSharp;
using CefSharp.Handler;
using CefSharp.WinForms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Maps;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Forms.Setup.General
{
    /// <summary>
    /// Tài liệu API của web báo cáo (Swagger UI ở /api-docs), mở trong trình duyệt nhúng.
    /// Trang tài liệu công khai, không cần đăng nhập.
    /// </summary>
    public partial class frmApiDocs : Form
    {
        const string DocsPath = "/api-docs";

        const int DefaultWebPort = 5100;

        ChromiumWebBrowser browser;
        string defaultUrl = "";

        public frmApiDocs()
        {
            InitializeComponent();
            Lang.Apply(this);
            Text = Lang.T("Tài liệu API");
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            defaultUrl = DefaultWebUrl();
            string saved = AppState.configs.webUrl;
            txtAddress.Text = string.IsNullOrWhiteSpace(saved) ? defaultUrl : saved;
            if (!MapWarmup.InitializeCef())
            {
                lblStatus.Text = Lang.T("Không khởi tạo được trình duyệt nhúng.");
                return;
            }
            browser = new ChromiumWebBrowser { Dock = DockStyle.Fill };
            Controls.Add(browser);
            browser.BringToFront();
            browser.LoadError += Browser_LoadError;
            Open();
        }

        // trang tải được thì che nhãn trạng thái; không thì hiện nhãn (nhãn nằm dưới trình duyệt nên đưa trình duyệt xuống)
        void Browser_LoadError(object sender, LoadErrorEventArgs e)
        {
            if (e.ErrorCode == CefErrorCode.Aborted || !e.Frame.IsMain || IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)(() => ShowStatus(Lang.T("Không mở được trang") + ": " + e.ErrorText)));
        }

        void ShowStatus(string text)
        {
            lblStatus.Text = text;
            panelTop.Visible = true;   // không mở được: hiện ô địa chỉ để sửa
            if (browser != null) browser.SendToBack();
            lblStatus.BringToFront();
        }

        // web chạy cùng máy chủ với máy ảnh (hoặc CSDL), cổng 5100 như WebAnNinh mặc định; sửa tay ở ô địa chỉ nếu khác
        static string DefaultWebUrl()
        {
            string error;
            AppConnections c = ConnectionStore.Load(out error);
            string host = c != null && c.ImageServer != null ? (c.ImageServer.Host ?? "").Trim() : "";
            if (host == "" && c != null && c.Database != null) host = (c.Database.Host ?? "").Trim();
            if (host == "") host = "localhost";
            return "https://" + host + ":" + DefaultWebPort;
        }

        // chuẩn hóa địa chỉ nhập tay: thêm https:// nếu thiếu, bỏ đường dẫn phía sau; null nếu không hợp lệ
        static string Normalize(string input)
        {
            string text = (input ?? "").Trim();
            if (text == "") return null;
            if (text.IndexOf("://", StringComparison.Ordinal) < 0) text = "https://" + text;
            Uri uri;
            if (!Uri.TryCreate(text, UriKind.Absolute, out uri) || (uri.Scheme != "http" && uri.Scheme != "https")) return null;
            return uri.GetLeftPart(UriPartial.Authority);
        }

        void Open()
        {
            string root = Normalize(txtAddress.Text);
            if (root == null)
            {
                ShowStatus(Lang.T("Nhập địa chỉ web báo cáo, rồi bấm Mở."));
                return;
            }
            txtAddress.Text = root;
            if (root != defaultUrl && root != AppState.configs.webUrl)   // chỉ lưu khi người dùng đổi khác địa chỉ mặc định
            {
                AppState.configs.webUrl = root;
                AppState.configs.SaveAppSettingFile();
            }

            // web thường dùng chứng chỉ tự ký: chỉ chấp nhận cho đúng máy đã nhập
            browser.RequestHandler = new TrustHostHandler(new Uri(root).Host);
            lblStatus.Text = "";
            panelTop.Visible = false;
            lblStatus.SendToBack();
            browser.BringToFront();
            browser.Load(root + DocsPath);
        }

        void btnGo_Click(object sender, EventArgs e) { if (browser != null) Open(); }

        void btnReload_Click(object sender, EventArgs e) { if (browser != null) Open(); }

        void txtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (browser != null) Open();
        }

        void btnOpenExternal_Click(object sender, EventArgs e)
        {
            string root = Normalize(txtAddress.Text);
            if (root == null) return;
            try { Process.Start(root + DocsPath); }
            catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.UI, "Không mở được trình duyệt ngoài", ex); }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (browser != null) { browser.Dispose(); browser = null; }
        }

        class TrustHostHandler : RequestHandler
        {
            readonly string host;
            public TrustHostHandler(string host) { this.host = host; }

            protected override bool OnCertificateError(IWebBrowser chromiumWebBrowser, IBrowser browser, CefErrorCode errorCode, string requestUrl, ISslInfo sslInfo, IRequestCallback callback)
            {
                if (callback == null) return false;
                Uri uri;
                bool trusted = Uri.TryCreate(requestUrl, UriKind.Absolute, out uri) && string.Equals(uri.Host, host, StringComparison.OrdinalIgnoreCase);
                callback.Continue(trusted);
                return true;
            }
        }
    }
}
