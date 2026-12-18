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

namespace STM_KhaiThac_AnNinh.Forms.Setup.General
{
    /// <summary>
    /// Tài liệu API của web báo cáo (Swagger UI ở /api-docs), mở trong trình duyệt nhúng.
    /// Chưa đăng nhập thì chính trang web yêu cầu đăng nhập (tài khoản web), xong tự quay lại trang tài liệu.
    /// </summary>
    public partial class frmApiDocs : Form
    {
        const string DocsPath = "/api-docs";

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
            txtAddress.Text = AppState.configs.webUrl ?? "";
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
            if (browser != null) browser.SendToBack();
            lblStatus.BringToFront();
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
                ShowStatus(Lang.T("Nhập địa chỉ web báo cáo, ví dụ https://máy:5100, rồi bấm Mở."));
                return;
            }
            txtAddress.Text = root;
            if (root != AppState.configs.webUrl)
            {
                AppState.configs.webUrl = root;
                AppState.configs.SaveAppSettingFile();
            }

            // web thường dùng chứng chỉ tự ký: chỉ chấp nhận cho đúng máy đã nhập
            browser.RequestHandler = new TrustHostHandler(new Uri(root).Host);
            lblStatus.Text = "";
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
