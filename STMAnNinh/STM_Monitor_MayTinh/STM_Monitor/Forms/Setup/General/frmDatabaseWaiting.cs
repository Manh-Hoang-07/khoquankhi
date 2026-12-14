using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_Monitor.Core.Logging;
using STM_Monitor.Core.Startup;
using STM_Monitor.Core.Stores;

namespace STM_Monitor.Forms.Setup.General
{
    public enum WaitingResult { Connected, Configure, Exit }

    /// <summary>
    /// Chưa kết nối được CSDL: tự kết nối lại theo chu kỳ, kết nối được thì tự đóng.
    /// Lúc mở phần mềm nút cuối là "Thoát"; khi đang chạy là "Đóng" (phần mềm vẫn chạy).
    /// </summary>
    public partial class frmDatabaseWaiting : Form
    {
        const int RetrySeconds = 10;

        readonly DatabaseEndpoint endpoint;
        readonly bool startup;
        int secondsLeft;
        bool testing;

        public WaitingResult Result { get; private set; } = WaitingResult.Exit;

        /// <summary>Constructor cho Designer.</summary>
        public frmDatabaseWaiting() : this(new DatabaseEndpoint(), null, true) { }

        public frmDatabaseWaiting(DatabaseEndpoint endpoint, string error, bool startup)
        {
            InitializeComponent();
            this.endpoint = endpoint;
            this.startup = startup;
            lblError.Text = error ?? "";
        }

        private void frmDatabaseWaiting_Load(object sender, EventArgs e)
        {
            picWarning.Image = SystemIcons.Warning.ToBitmap();
            lblServer.Text = "Máy chủ: " + endpoint.Host + ":" + endpoint.Port + "    CSDL: " + endpoint.Name;
            toolTip.SetToolTip(lblError, lblError.Text);
            if (!startup) btnExit.Text = "Đóng";
            StartCountdown();
        }

        void StartCountdown()
        {
            secondsLeft = RetrySeconds;
            ShowCountdown();
            timerRetry.Start();
        }

        void ShowCountdown()
        {
            lblCountdown.Text = "Tự kết nối lại sau " + secondsLeft + " giây";
        }

        private void timerRetry_Tick(object sender, EventArgs e)
        {
            if (--secondsLeft > 0) ShowCountdown();
            else Retry();
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            Retry();
        }

        async void Retry()
        {
            if (testing) return;
            testing = true;
            timerRetry.Stop();
            btnRetry.Enabled = false;
            lblCountdown.Text = "Đang kết nối lại...";

            ConnectionTestResult test = await Task.Run(() => DatabaseStartup.Test(endpoint));
            testing = false;
            if (IsDisposed || !Visible) return;   // người dùng đã chọn nút khác trong lúc đang thử

            btnRetry.Enabled = true;
            if (test.Error == null)
            {
                AppLog.Add(LogType.Info, LogModule.Db, "Đã kết nối lại CSDL");
                CloseWith(WaitingResult.Connected);
                return;
            }
            lblError.Text = test.Error;
            toolTip.SetToolTip(lblError, test.Error);
            StartCountdown();
        }

        void CloseWith(WaitingResult result)
        {
            timerRetry.Stop();
            Result = result;
            Close();
        }

        private void btnConfigure_Click(object sender, EventArgs e)
        {
            CloseWith(WaitingResult.Configure);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            CloseWith(WaitingResult.Exit);
        }

        private void frmDatabaseWaiting_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerRetry.Stop();
        }
    }
}
