using System;
using System.Windows.Forms;
using CefSharp;
using CefSharp.Handler;
using CefSharp.WinForms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Maps;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Forms.Setup.General
{
    /// <summary>
    /// Tài liệu API của web báo cáo (Swagger UI ở /api-docs), mở trong trình duyệt nhúng. Trang công khai, không cần đăng nhập.
    /// Địa chỉ web: WebUrl trong configFile/appsettings.json nếu có, không thì máy chủ ảnh (hoặc CSDL) ở Cấu hình CSDL, cổng 5100.
    /// </summary>
    public partial class frmApiDocs : Form
    {
        const string DocsPath = "/api-docs";
        const int DefaultWebPort = 5100;

        ChromiumWebBrowser browser;

        public frmApiDocs()
        {
            InitializeComponent();
            Lang.Apply(this);
            Text = Lang.T("Tài liệu API");
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!MapWarmup.InitializeCef())
            {
                lblStatus.Text = Lang.T("Không khởi tạo được trình duyệt nhúng.");
                return;
            }

            string root = WebRoot();
            browser = new ChromiumWebBrowser { Dock = DockStyle.Fill };
            Controls.Add(browser);
            browser.BringToFront();
            browser.LoadError += Browser_LoadError;
            // web thường dùng chứng chỉ tự ký: chỉ chấp nhận cho đúng máy này
            browser.RequestHandler = new TrustHostHandler(new Uri(root).Host);
            browser.Load(root + DocsPath);
        }

        // không mở được thì hiện lý do (nhãn nằm dưới trình duyệt nên đưa trình duyệt xuống)
        void Browser_LoadError(object sender, LoadErrorEventArgs e)
        {
            if (e.ErrorCode == CefErrorCode.Aborted || !e.Frame.IsMain || IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)(() =>
            {
                lblStatus.Text = Lang.T("Không mở được trang") + ": " + e.FailedUrl + "\r\n" + e.ErrorText;
                if (browser != null) browser.SendToBack();
                lblStatus.BringToFront();
            }));
        }

        // WebUrl đã cấu hình; không có thì https://<máy chủ ảnh hoặc CSDL>:5100 (cổng mặc định của WebAnNinh)
        static string WebRoot()
        {
            Uri uri;
            string saved = (AppState.configs.webUrl ?? "").Trim();
            if (saved != "")
            {
                if (saved.IndexOf("://", StringComparison.Ordinal) < 0) saved = "https://" + saved;
                if (Uri.TryCreate(saved, UriKind.Absolute, out uri) && (uri.Scheme == "http" || uri.Scheme == "https"))
                    return uri.GetLeftPart(UriPartial.Authority);
            }

            string error;
            AppConnections c = ConnectionStore.Load(out error);
            string host = c != null && c.ImageServer != null ? (c.ImageServer.Host ?? "").Trim() : "";
            if (host == "" && c != null && c.Database != null) host = (c.Database.Host ?? "").Trim();
            if (host == "") host = "localhost";
            return "https://" + host + ":" + DefaultWebPort;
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
