using System;
using System.Drawing;
using System.Windows.Forms;
using Pg;
using STM_KhaiThac_AnNinh.Core;

namespace STM_KhaiThac_AnNinh.Forms.Setup
{
    /// <summary>
    /// Cấu hình kết nối CSDL PostgreSQL (máy chủ[:cổng], tên CSDL, tài khoản, mật khẩu), có kiểm tra kết nối trước khi lưu.
    /// Hiện khi khởi động không kết nối được; ghi vào configFile\connections.json (tài khoản/mật khẩu được mã hóa như trước).
    /// </summary>
    public partial class frmCauHinhPostgreSQL : Form
    {
        public frmCauHinhPostgreSQL()
        {
            InitializeComponent();
            Lang.Apply(this);

            txtServer.Text = Configuration.databaseServerName;
            txtDatabase.Text = Configuration.databaseName;
            txtUser.Text = Configuration.databaseUserName;
            txtPassword.Text = Configuration.databasePassword;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            KiemTra();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Luu();
        }

        PgOptions Options()
        {
            return new PgOptions
            {
                Host = txtServer.Text.Trim(),
                Database = txtDatabase.Text.Trim(),
                Username = txtUser.Text.Trim(),
                Password = txtPassword.Text,
                ConnectTimeoutSeconds = 5,
                ApplicationName = "STM-KhaiThac-Config"
            };
        }

        bool Nhap()
        {
            if (txtServer.Text.Trim() == "" || txtDatabase.Text.Trim() == "" || txtUser.Text.Trim() == "")
            {
                lblKetQua.ForeColor = Color.Firebrick;
                lblKetQua.Text = Lang.T("Hãy nhập máy chủ, tên CSDL và tài khoản.");
                return false;
            }
            return true;
        }

        bool KiemTra()
        {
            if (!Nhap()) return false;
            string loi;
            Cursor = Cursors.WaitCursor;
            try { return Report(new Db(Options()).Ping(out loi), loi); }
            finally { Cursor = Cursors.Default; }
        }

        bool Report(bool ok, string loi)
        {
            lblKetQua.ForeColor = ok ? Color.ForestGreen : Color.Firebrick;
            lblKetQua.Text = ok ? Lang.T("Kết nối thành công.") : Lang.T("Không kết nối được: ") + loi;
            return ok;
        }

        void Luu()
        {
            if (!KiemTra()) return;   // chỉ lưu cấu hình đã kết nối được
            try
            {
                Configuration.databaseServerName = txtServer.Text.Trim();
                Configuration.databaseName = txtDatabase.Text.Trim();
                Configuration.databaseUserName = txtUser.Text.Trim();
                Configuration.databasePassword = txtPassword.Text;
                Configuration.SaveDatabaseConnection();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Không ghi được cấu hình CSDL: " + ex);
                lblKetQua.ForeColor = Color.Firebrick;
                lblKetQua.Text = Lang.T("Không ghi được file cấu hình: ") + ex.Message;
            }
        }
    }
}
